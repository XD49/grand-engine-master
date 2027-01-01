using System.Collections.Generic;
using GE.Survival.Dig2;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Inventory;
using GE.Survival.Move;
using UnityEngine;

namespace GE.Survival.Loop
{
    // HAUL-WEIGHT-1 (the director, 29 Dec): "it should be the same system... we count by weight... hauling is also all link to
    // weight and speed". This is LoopHaul with HaulRules.byWeight on; with it off nothing here runs.
    //   ONE RULE: what he holds, wears on his back, drags and pulls is summed as kg on the walker, each way with its own share,
    //     and the Move rules' one load curve turns the sum into his speed.
    //   KEYS: F takes (a piece, the rope, a piece off the sledge). Q puts down (a piece, the rope, a piece on the sledge).
    //     Held, each does it for all. No new key.
    //   THE SLEDGE'S LOAD is data: the same piece objects, out of the fire rig's list, with no body; drawn in the wood's one batch.
    public sealed partial class LoopHaul
    {
        public HaulRules Rules => HaulRules.Live;
        /// <summary>The switch is on and has been taken up</summary>
        public bool On { get; private set; }
        public WoodFireRig Fire => rig;
        /// <summary>The height a thing lies at: the floor or the ground there, not more than 0.6 m from the height asked</summary>
        public float GroundAt(Vector3 p, float y)
        {
            float g = one.Valley.Ground.SurfaceHeight(p.x, p.z);
            return y - g > 0.6f ? y : g;
        }
        public float DragKgNow { get; private set; }
        public float PackKg { get; private set; }
        readonly object dragKey = new object();
        readonly object packKey = new object();
        readonly List<WoodPiece> toHand = new List<WoodPiece>();
        int toHandTries;
        CarrySettings carry;
        MoveSettings curveOn;
        Vector2[] curveWas;
        float packT;
        float loadKg;

        void ByWeight()
        {
            if (Rules.byWeight != On)
            {
                if (On) SwitchOff();
                else SwitchOn();
            }
            if (!On) return;
            rig.W.WoodKgM3 = Rules.woodKgM3;
            rig.W.RockKgM3 = Rules.rockKgM3;
            rig.W.OreKgM3 = Rules.oreKgM3;
            rig.W.MetalKgM3 = Rules.metalKgM3;
            rig.W.PlankKgM3 = Rules.plankKgM3;
            rig.W.PlateKgM3 = Rules.plateKgM3;
            CurveOn();
            var walker = one.Valley.Player;
            DragKgNow = 0f;
            if (rig.Dragged != null)
            {
                var p = rig.Dragged;
                var way = walker.FlatVelocity;
                way.y = 0f;
                float slope = way.sqrMagnitude > 0.01f ? SlopeDegAlong(p.Mid, way) : 0f;
                DragKgNow = HaulRules.Pulled(ArmfulSettings.KgOf(p), Rules.dragShare, Rules.dragLoose, LooseUnder(p.Mid), slope);
            }
            walker.SetLoad(dragKey, DragKgNow);
            packT -= Time.deltaTime;
            if (packT <= 0f && inv && inv.Inv != null)
            {
                packT = 0.25f;
                if (!carry) carry = Resources.Load<CarrySettings>("CarrySettings");
                PackKg = carry ? carry.Weigh(inv.Inv) : 0f;
                if (carry && inv.Worn?.Gear != null) PackKg += inv.Worn.Gear.Kg(carry.KgOf); // gear.worn_weighs, 0: worn things weigh nothing
                walker.SetLoad(packKey, PackKg * Rules.packShare);
            }
            Redraw();
            IntoHand();
            Rocks();
            Park();
        }
        void SwitchOn()
        {
            On = true;
            rig.OneRule = true;
            ArmfulSettings.StoneCost = StoneCost;
            packT = 0f;
            if (TheSledge != null)
            {   // a sledge loaded the old way: its pieces are laid on it again
                var was = new List<WoodPiece>(TheSledge.Load);
                TheSledge.Load.Clear();
                foreach (var t in TheSledge.Shown) if (t) Destroy(t.gameObject);
                TheSledge.Shown.Clear();
                ForgetLoad();
                foreach (var p in was) if (!Stow(p)) Beside(p, 0);
            }
            Debug.Log("HAUL by weight: on");
        }
        void SwitchOff()
        {
            if (!On) return;
            On = false;
            toHand.Clear();
            // the scene itself is closing: nothing can be laid down in it any more
            bool closing = !gameObject.scene.isLoaded;
            if (!closing) WakeAll();
            HooksOff();
            if (ArmfulSettings.StoneCost == StoneCost) ArmfulSettings.StoneCost = null;
            if (curveOn && curveWas != null) curveOn.windLoad.load = curveWas;
            curveOn = null;
            curveWas = null;
            if (!rig || rig.W == null) return;
            rig.OneRule = false;
            rig.W.WoodKgM3 = GE.Survival.Fire.Materials.KgM3("wood", 500f); // ONE-WEIGHT-1: back to the table's wood
            if (one == null || one.Valley == null || !one.Valley.Player) return;
            if (TheSledge != null && !closing) for (int i = 0; TheSledge.Load.Count > 0; i++) Unload(i);
            one.Valley.Player.SetLoad(dragKey, 0f);
            one.Valley.Player.SetLoad(packKey, 0f);
            Debug.Log("HAUL by weight: off");
        }
        // the Move rules' own curve, carried on past 50 kg while the switch is on (given back at the end: the asset is never changed for good)
        Vector2 curveFar;
        void CurveOn()
        {
            var b = one.Valley.Player.GetComponent<MoveBody>();
            var s = b ? b.Settings : null;
            if (!s) return;
            var far = new Vector2(Rules.speedAt100, Rules.speedAt200);
            if (s == curveOn && far == curveFar) return;
            if (curveOn && curveWas != null) curveOn.windLoad.load = curveWas;
            curveOn = s;
            curveWas = s.windLoad.load;
            curveFar = far;
            s.windLoad.load = Rules.Carried(curveWas);
        }
        // the arms' room in points, by weight: the full arms are the hands' kg
        int StoneCost(WoodPiece p)
        {
            float kg = ArmfulSettings.KgOf(p);
            return Mathf.Max(1, Mathf.CeilToInt(ArmfulSettings.Live.budget * kg / Mathf.Max(1f, Rules.handsKg) - 0.01f));
        }

        // ---------------- the load on the sledge ----------------
        const float DeckW = 0.7f;
        const float DeckL = 1.9f;
        const float DeckY = 0.24f;
        const float HighestM = 0.95f;
        const float LongestM = 2.6f;
        const int Cols = 14;
        const int Rows = 19;
        readonly float[,] high = new float[Cols, Rows];
        readonly List<int> loadSlots = new List<int>();
        object drawnBy;
        Matrix4x4 drawnAt;
        bool loadChanged;
        float loadTop;

        /// <summary>Why this piece cannot go on the sledge; empty: it can</summary>
        public string WhyNotOn(WoodPiece p)
        {
            if (p.AnyHot) return "a burning piece never goes on the sledge";
            if (p.AllAsh) return "ash";
            if (p.Len > LongestM) return "too long for the sledge: cut it first";
            if (loadKg + ArmfulSettings.KgOf(p) > Rules.sledgeKg + 0.01f) return $"the sledge holds {HaulRules.Kg(Rules.sledgeKg)}";
            return "";
        }
        /// <summary>A piece from his hands (or the drag, or the ground) onto the sledge; why: said when it does not go</summary>
        public bool LoadPiece(WoodPiece p, out string why)
        {
            why = WhyNotOn(p);
            if (why == "" && !Room(p, out _, out _)) why = "no more room on the sledge";
            if (why != "")
            {
                craft?.Note(why);
                return false;
            }
            rig.LeaveHands(p);
            rig.DropBody(p);
            rig.W.Pieces.Remove(p);
            p.Held = false;
            p.Carried = false;
            Stow(p);
            // the hands' own put_down sound tells of it (LoopFeedback)
            return true;
        }
        // the lowest place on the load where its width and length fit, nearest the middle: a small height map of the deck
        bool Room(WoodPiece p, out int col, out int row)
        {
            float r = WoodFireRig.VisR(p);
            int w = Mathf.Clamp(Mathf.CeilToInt(2f * r / DeckW * Cols - 0.2f), 1, Cols);
            int l = Mathf.Clamp(Mathf.CeilToInt(p.Len / DeckL * Rows - 0.2f), 1, Rows);
            float best = float.MaxValue;
            col = row = 0;
            for (int c = 0; c + w <= Cols; c++)
                for (int z = 0; z + l <= Rows; z++)
                {
                    float h = Under(c, z, w, l);
                    float off = Mathf.Abs(c + w * 0.5f - Cols * 0.5f) / Cols + Mathf.Abs(z + l * 0.5f - Rows * 0.5f) / Rows;
                    float cost = h + off * 0.02f;
                    if (cost >= best) continue;
                    best = cost;
                    col = c;
                    row = z;
                }
            return Under(col, row, w, l) + 2f * r <= HighestM;
        }
        float Under(int col, int row, int w, int l)
        {
            float h = 0f;
            for (int c = col; c < col + w; c++)
                for (int z = row; z < row + l; z++)
                    h = Mathf.Max(h, high[c, z]);
            return h;
        }
        bool Stow(WoodPiece p)
        {
            if (!Room(p, out int col, out int row)) return false;
            float r = WoodFireRig.VisR(p);
            int w = Mathf.Clamp(Mathf.CeilToInt(2f * r / DeckW * Cols - 0.2f), 1, Cols);
            int l = Mathf.Clamp(Mathf.CeilToInt(p.Len / DeckL * Rows - 0.2f), 1, Rows);
            float h = Under(col, row, w, l);
            for (int c = col; c < col + w; c++)
                for (int z = row; z < row + l; z++)
                    high[c, z] = h + 2f * r * 0.92f;
            // its place is kept in the piece itself, measured on the sledge
            var mid = new Vector3(((col + w * 0.5f) / Cols - 0.5f) * DeckW, DeckY + h + r, ((row + l * 0.5f) / Rows - 0.5f) * DeckL);
            p.A = mid - Vector3.forward * (p.Len * 0.5f);
            p.B = mid + Vector3.forward * (p.Len * 0.5f);
            p.Layout();
            TheSledge.Load.Add(p);
            loadKg += ArmfulSettings.KgOf(p);
            loadTop = Mathf.Max(loadTop, h + 2f * r);
            loadChanged = true;
            return true;
        }
        // the load laid afresh, in the order it went on (after a piece was taken off)
        void Restow()
        {
            var all = new List<WoodPiece>(TheSledge.Load);
            TheSledge.Load.Clear();
            System.Array.Clear(high, 0, high.Length);
            loadKg = 0f;
            loadTop = 0f;
            foreach (var p in all) if (!Stow(p)) Beside(p, 0);
            loadChanged = true;
        }
        /// <summary>Crafting took pieces from the load: what is left is laid afresh</summary>
        public void LoadTaken()
        {
            if (On && TheSledge != null) Restow();
        }
        void ForgetLoad()
        {
            FreeLoadSlots();
            System.Array.Clear(high, 0, high.Length);
            loadKg = 0f;
            loadTop = 0f;
            loadChanged = true;
        }
        /// <summary>The top piece off the sledge, on the snow beside it on his side; n: the how-manieth in one go (they are laid out)</summary>
        public WoodPiece Unload(int n)
        {
            var s = TheSledge;
            if (s == null || s.Load.Count == 0) return null;
            var p = s.Load[s.Load.Count - 1];
            s.Load.RemoveAt(s.Load.Count - 1);
            Restow();
            Beside(p, n);
            return p;
        }
        void Beside(WoodPiece p, int n)
        {
            var s = TheSledge;
            var turn = Quaternion.Euler(0f, s.Yaw, 0f);
            var side = turn * Vector3.right;
            if (Vector3.Dot(side, Flat(one.Valley.Player.transform.position - s.At)) < 0f) side = -side;
            float r = WoodFireRig.VisR(p);
            int across = p.Len > 1f ? 1 : 3;
            var at = s.At + side * (0.55f + r + 0.3f * (n / across % 4)) + turn * Vector3.forward * (across == 1 ? 0f : (n % across - 1) * 0.65f);
            at.y = one.Valley.Ground.SurfaceHeight(at.x, at.z);
            rig.W.Moved(p);
            rig.W.Pieces.Add(p);
            rig.PlaceAt(p, at, turn * Vector3.forward);
        }
        void FreeLoadSlots()
        {
            loadSlots.Clear();
            foreach (var (at, n) in loadTaken) if (rig && rig.DrawKey != null && rig.DrawKey == drawnBy) rig.GiveSlots(at, n);
            loadTaken.Clear();
        }
        readonly List<(int at, int n)> loadTaken = new List<(int, int)>();
        // the load drawn where the sledge is now: written only when it moved or changed
        void DrawLoad()
        {
            var s = TheSledge;
            if (!rig.CanDrawData) return;
            if (s == null || !s.Root)
            {
                if (loadTaken.Count > 0) FreeLoadSlots();
                return;
            }
            var m = s.Root.localToWorldMatrix;
            if (!loadChanged && m == drawnAt) return;
            if (loadChanged)
            {
                FreeLoadSlots();
                foreach (var p in s.Load)
                {
                    int at = rig.TakeSlots(p);
                    loadSlots.Add(at);
                    loadTaken.Add((at, rig.SlotsOf(p)));
                }
            }
            loadChanged = false;
            drawnAt = m;
            for (int i = 0; i < s.Load.Count; i++) rig.DrawPiece(loadSlots[i], s.Load[i], m);
            rig.DrawNow();
        }
        // the batch was made anew (the ground was rebuilt): every slot is asked for again
        void Redraw()
        {
            if (rig.DrawKey == drawnBy) return;
            loadTaken.Clear();
            loadSlots.Clear();
            loadChanged = true;
            drawnBy = rig.DrawKey;
            RedrawParked();
        }
        void LateUpdate()
        {
            if (On && rig && rig.Ready) DrawLoad();
        }

        // ---------------- the keys at the sledge ----------------
        Bounds LoadBox(float pad)
        {
            float top = Mathf.Max(0.34f, DeckY + loadTop);
            var box = new Bounds(new Vector3(0f, top * 0.5f, 0f), new Vector3(0.7f, top, 2.06f));
            box.Expand(pad * 2f);
            return box;
        }
        /// <summary>The crosshair is on the sledge or its load and he stands in reach; far: how far along the ray; front: he stands at its rope end</summary>
        public bool OnSledge(float pad, out float far, out bool front)
        {
            far = 0f;
            front = false;
            var s = TheSledge;
            if (s == null || !s.Root) return false;
            var me = Flat(one.Valley.Player.transform.position);
            if (Vector3.Distance(me, Flat(s.At)) > settings.sledgeReachM) return false;
            var cam = one.Valley.Camera ? one.Valley.Camera.Cam : Camera.main;
            if (!cam) return false;
            var ray = new Ray(cam.transform.position, cam.transform.forward);
            var on = new Ray(s.Root.InverseTransformPoint(ray.origin), s.Root.InverseTransformDirection(ray.direction));
            if (!LoadBox(pad).IntersectRay(on, out far)) return false;
            front = Vector3.Distance(me, Flat(s.Front.position)) < Vector3.Distance(me, Flat(s.At - (s.Front.position - s.At)));
            return true;
        }
        // F means the sledge: the crosshair is on it and no loose piece lies nearer on the same line
        bool TakesFromSledge(out bool front)
        {
            if (!OnSledge(0.05f, out float far, out front)) return false;
            if (rig.Aimed == null || !rig.AimedDirect) return true;
            var cam = one.Valley.Camera.Cam.transform;
            return far < Vector3.Dot(rig.AimPoint - cam.position, cam.forward);
        }
        WoodPiece InHands => rig.Dragged ?? rig.Live ?? (rig.Hands.Count > 0 ? rig.Hands[rig.Hands.Count - 1] : null);
        // F tapped
        bool TakeKey()
        {
            var s = TheSledge;
            if (s == null) return false;
            if (s.Roped)
            {
                craft?.Note("Q lets the rope go");
                return true;
            }
            if (!TakesFromSledge(out bool front)) return false;
            if (!front && s.Load.Count > 0)
            {
                var p = Unload(0);
                toHand.Clear();
                toHand.Add(p);
                toHandTries = 0;
                return true;
            }
            if (InHands != null)
            {
                craft?.Note("Q puts it on the sledge; the rope needs empty hands");
                return true;
            }
            s.Roped = true;
            ropedAt = Time.time;
            return true;
        }
        float ropedAt = -100f;
        /// <summary>F held: at the sledge all of it comes off beside it; at a rock or an ore lump the arms are filled with the like round it</summary>
        public bool HoldTakeKey()
        {
            if (!On) return false;
            var s = TheSledge;
            if (s != null && !s.Roped && TakesFromSledge(out bool front) && !front && s.Load.Count > 0)
            {
                int n = s.Load.Count;
                for (int i = 0; i < n; i++) Unload(i);
                LoopSound.Play(LoopSound.PutDown, s.At);
                return true;
            }
            var a = rig.Aimed;
            if (a == null || !a.Stone || rig.Dragged != null || Roped) return false;
            var me = Flat(one.Valley.Player.transform.position);
            toHand.Clear();
            toHandTries = 0;
            toHand.Add(a);
            foreach (var p in rig.W.Pieces)
                if (p != a && p.Kind == a.Kind && !p.Held && !p.Carried && Vector3.Distance(me, Flat(p.Mid)) <= settings.gatherReachM) toHand.Add(p);
            return true;
        }
        /// <summary>Q tapped: the piece in the hands onto the sledge he looks at, or the rope let go. False: Q sets down as ever</summary>
        public bool PutKey()
        {
            if (!On || TheSledge == null) return false;
            var p = InHands;
            if (p != null)
            {
                if (!OnSledge(0.3f, out _, out _)) return false;
                LoadPiece(p, out _);
                return true;
            }
            if (!Roped) return false;
            TheSledge.Roped = false;
            return true;
        }
        /// <summary>Q held: all he carries onto the sledge he looks at</summary>
        public bool HoldPutKey()
        {
            if (!On || TheSledge == null || InHands == null || !OnSledge(0.3f, out _, out _)) return false;
            for (int i = 0; i < 60 && InHands != null; i++)
                if (!LoadPiece(InHands, out _)) break;
            return true;
        }
        // pieces on their way into the hands: each needs a frame for the hold rig to know it
        void IntoHand()
        {
            if (toHand.Count == 0) return;
            var p = toHand[0];
            bool lies = !p.Held && rig.W.Pieces.Contains(p);
            if (!lies || !rig.CanTake(p, out _) || rig.DragOnly(p) || ++toHandTries > 20)
            {
                // the arms are full, or it is a piece to drag: what is left stays where it lies
                toHand.Clear();
                return;
            }
            if (rig.TwinOf(p) == null) return;
            if (rig.TakeIntoHand(p)) toHand.RemoveAt(0);
            else toHand.Clear();
            toHandTries = 0;
        }

        // ---------------- the words ----------------
        /// <summary>The next press at the sledge, for the prompt</summary>
        public bool SledgeWord(out string key, out string word, out Vector3 at)
        {
            key = word = null;
            at = default;
            var s = TheSledge;
            if (!On || s == null || !s.Root) return false;
            at = s.At + Vector3.up * (DeckY + loadTop * 0.5f);
            var p = InHands;
            if (p != null)
            {
                if (!OnSledge(0.3f, out _, out _)) return false;
                word = WhyNotOn(p);
                if (word != "") return true;
                key = "Q";
                word = rig.Hands.Count > 1 ? "put it on the sledge, hold for all" : "put it on the sledge";
                return true;
            }
            if (s.Roped)
            {
                if (Time.time - ropedAt > 4f) return false;
                key = "Q";
                word = "let the rope go";
                return true;
            }
            if (!TakesFromSledge(out bool front)) return false;
            key = "F";
            word = front || s.Load.Count == 0 ? "take the rope" : s.Load.Count > 1 ? "take one off, hold for all" : "take it off";
            return true;
        }
        /// <summary>A piece's name where it is counted: "we call it log and how many kg each have"</summary>
        public string CountName(WoodPiece p)
        {
            if (p.Kind == "trunk" || p.Kind == "round") return p.Len > LongestM ? "tree" : "log";
            return WoodFire.NameOf(p.Kind);
        }
        float wordsT;
        string words = "";
        Vector3 wordsAt;
        bool wordsCarried;
        readonly List<(string name, int n)> kinds = new List<(string, int)>();
        readonly List<(string name, int n)> counted = new List<(string, int)>();
        float bulkKg;
        /// <summary>"5 logs · 35 kg" of what he looks at or carries; empty: nothing to count. at: the place it speaks of</summary>
        public string LoadWords(out Vector3 at, out bool carried)
        {
            if (On && Time.time >= wordsT)
            {
                wordsT = Time.time + 0.2f;
                words = Count(out wordsAt);
            }
            at = wordsAt;
            carried = wordsCarried;
            return On ? words : "";
        }
        string Count(out Vector3 at)
        {
            kinds.Clear();
            counted.Clear();
            bulkKg = 0f;
            wordsCarried = false;
            var s = TheSledge;
            var me = one.Valley.Player.transform.position;
            at = me + Vector3.up;
            if (s != null && s.Root && s.Load.Count > 0 && (s.Roped || OnSledge(0.3f, out _, out _)))
            {
                at = s.At + Vector3.up * (DeckY + loadTop);
                wordsCarried = s.Roped;
                foreach (var p in s.Load) One(p);
                return HaulRules.Words(kinds, bulkKg, counted);
            }
            if (InHands != null)
            {
                wordsCarried = true;
                foreach (var p in rig.Hands) One(p);
                if (rig.Dragged != null) One(rig.Dragged);
                return HaulRules.Words(kinds, bulkKg, counted);
            }
            var a = rig.Aimed;
            if (a == null || a.AnyHot || a.AllAsh) return "";
            at = a.Mid;
            foreach (var p in rig.W.Pieces)
            {
                if (p.Held || p.Carried || p.Fixed || p.AnyHot || p.AllAsh) continue;
                if (p != a && (p.Mid - a.Mid).sqrMagnitude > 1.5f * 1.5f) continue;
                One(p);
            }
            return HaulRules.Words(kinds, bulkKg, counted);
        }
        LoopWood bundles;
        void One(WoodPiece p)
        {
            int n = 1;
            if (p.Kind == "stick")
            {
                if (!bundles) bundles = GetComponent<LoopWood>();
                if (bundles) n = Mathf.Max(1, bundles.BundleOf(p));
            }
            string name = CountName(p);
            bool bulk = HaulStock.Material(p) != null;
            if (bulk) bulkKg += ArmfulSettings.KgOf(p);
            var list = bulk ? kinds : counted;
            int i = list.FindIndex(k => k.name == name);
            if (i < 0) list.Add((name, n));
            else list[i] = (name, list[i].n + n);
        }

        // ---------------- the axe on a rock ----------------
        Dig2Rig dig;
        System.Func<Vector3, bool> hitWas;
        System.Func<Vector3, bool> hitMine;
        System.Func<Vector3?> targetWas;
        System.Func<Vector3?> targetMine;
        // last in the frame, so the axe asks here first; the wood's and the enemies' own rule answers wherever no rock is aimed at
        void Rocks()
        {
            if (HaulSource.All.Count == 0) return;
            if (!dig) dig = FindAnyObjectByType<Dig2Rig>();
            if (!dig) return;
            if (hitMine == null)
            {
                hitMine = at => HaulSource.Aimed(one, out var rock, out var on) ? rock.Strike(on, rig, one.Valley.Player.transform.position) : hitWas != null && hitWas(at);
                targetMine = () => HaulSource.Aimed(one, out _, out var on) ? on : targetWas?.Invoke();
            }
            if (dig.AxeHit != hitMine)
            {
                hitWas = dig.AxeHit;
                dig.AxeHit = hitMine;
            }
            if (dig.AxeTarget != targetMine)
            {
                targetWas = dig.AxeTarget;
                dig.AxeTarget = targetMine;
            }
        }
        void HooksOff()
        {
            if (!dig) return;
            if (dig.AxeHit == hitMine) dig.AxeHit = hitWas;
            if (dig.AxeTarget == targetMine) dig.AxeTarget = targetWas;
        }
    }
}
