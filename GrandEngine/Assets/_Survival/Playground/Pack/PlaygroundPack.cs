using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using GE.Survival.AnimMix;
using GE.Survival.Core;
using GE.Survival.Inventory;
using GE.Survival.Loop;
using UnityEngine;
using UnityEngine.InputSystem;
using Inv = GE.Survival.Inventory.Inventory;

namespace GE.Survival.Playground
{
    // PLAY-INV-1 (Lead 12-23): the pack in the playground: the game's inventory data and numbers, the game's keys, and the one way a thing
    // is taken up or put down here. Tab opens it; 1 to 0 pick the bar's place; F takes the nearest thing, F held all of that kind in reach;
    // Q puts one of the picked place down. Other parts tell it their kinds (Know) and lay their things (Lay); they read Inv and Take.
    // Order -50: it reads the keys before the walker's input and the host, so the press that opens or closes it does nothing else.
    [DefaultExecutionOrder(-50)]
    public sealed class PlaygroundPack : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            var h = FindAnyObjectByType<PlaygroundHost>();
            if (h && !h.GetComponent<PlaygroundPack>()) h.gameObject.AddComponent<PlaygroundPack>();
        }

        /// <summary>A kind of thing the pack can hold</summary>
        public sealed class Kind
        {
            public string Id, Name;
            /// <summary>One place holds this many</summary>
            public int Stack;
            /// <summary>He carries at most this many (0: as many as fit)</summary>
            public Func<int> Most;
            /// <summary>Its body, standing on the point given; no colliders</summary>
            public Func<GameObject> Look;
            /// <summary>Its picture in the pack, white on clear; none: its name</summary>
            public Texture Icon;
        }
        /// <summary>Something on the ground that F takes: one thing, or a dropped stack</summary>
        public sealed class Lying
        {
            public string Id;
            public List<object> Things = new List<object>();
            public GameObject Go;
            /// <summary>Not there: it cannot be taken now (a test place that fills up again)</summary>
            public bool There = true;
            /// <summary>All of it was taken. Set: the owner sees to its body; not set: it is gone for good</summary>
            public Action<Lying> Taken;
            public Vector3 At => Go.transform.position;
        }

        public PlaygroundHost Host { get; private set; }
        public Inv Inv { get; private set; }
        public InventoryView View { get; private set; }
        public LoopSettings Numbers { get; private set; }
        public readonly Dictionary<string, Kind> Kinds = new Dictionary<string, Kind>();
        public readonly List<Lying> OnGround = new List<Lying>();
        public CarrySettings Carry { get; private set; }
        /// <summary>The limit and what being over it does: the asset's, or what the test panel's row says (kept through a Play restart)</summary>
        public float LimitKg { get; private set; }
        public OverLimit Over { get; private set; }
        /// <summary>F held takes everything in reach, small things first; else all of the nearest kind</summary>
        public bool HoldAll { get; private set; }
        // a limit pulled over the top takes the top with it
        float TopKg => Mathf.Max(Carry.topKg, LimitKg);
        /// <summary>What he carries in the pack and on the bar, kg</summary>
        public float Kg { get; private set; }
        public bool TooHeavy => On && Kg > LimitKg + 0.001f;
        /// <summary>What the weight does to him now</summary>
        public OverLimit Rule => TooHeavy ? Over : OverLimit.Nothing;
        /// <summary>The switch in the test panel, kept through a Play restart</summary>
        public bool On { get; private set; } = true;
        public bool Open => View && View.Open;
        public string Note { get; private set; } = "";
        public string Hint { get; private set; } = "";

        const float NoteS = 2.5f, ReachUpM = 1.6f, DropM = 0.8f;
        float noteT, fDownAt = -1f;
        bool fDone, giveBack;
        int dropped;
        PlaygroundFreeClimb climb;
        PackLoad load;
        Transform ground;
        readonly List<Material> mats = new List<Material>();
        Material bundleMat;
        Font font;
        GUIStyle style, toggle;

        // ---- the switch, kept ----
        static string UsePath
        {
            get
            {
                string own = Environment.GetEnvironmentVariable("PLAYGROUND_PACK_FILE");
                if (!string.IsNullOrEmpty(own)) return own;
                return Application.isBatchMode ? null : Path.Combine(Path.GetDirectoryName(Application.dataPath), "UserSettings", "PlaygroundPack.txt");
            }
        }
        public void Switch(bool on)
        {
            if (on == On) return;
            Turn(on);
            Keep();
        }
        /// <summary>Off for this Play and not kept: the world's own pack is in the scene (ONE-1). May be asked before this one wakes</summary>
        public void StandDown()
        {
            if (stoodDown) return;
            stoodDown = true;
            wasOn = On;
            if (On) Turn(false);
        }
        bool stoodDown, wasOn;
        void Turn(bool on)
        {
            On = on;
            if (!on && View) Close();
            fDownAt = -1f;
            Hint = "";
            if (ground) ground.gameObject.SetActive(on);
        }
        /// <summary>The test panel's row: another limit, another rule</summary>
        public void SetCarry(float limitKg, OverLimit over)
        {
            if (Mathf.Approximately(limitKg, LimitKg) && over == Over) return;
            LimitKg = limitKg;
            Over = over;
            Keep();
        }
        public void SetHoldAll(bool all)
        {
            if (all == HoldAll) return;
            HoldAll = all;
            Keep();
        }
        // a limit or a rule is kept only while it is not the asset's: new numbers from Systems are never hidden by an old file
        void Keep()
        {
            if (UsePath == null) return;
            string s = (stoodDown ? wasOn : On) ? "on=1" : "on=0";
            if (!Mathf.Approximately(LimitKg, Carry.limitKg)) s += "\nlimit=" + LimitKg.ToString("R", CultureInfo.InvariantCulture);
            if (Over != Carry.over) s += "\nover=" + (int)Over;
            if (HoldAll != Carry.holdTakesAll) s += "\nhold=" + (HoldAll ? 1 : 0);
            Directory.CreateDirectory(Path.GetDirectoryName(UsePath));
            File.WriteAllText(UsePath, s);
        }
        void Recall()
        {
            LimitKg = Carry.limitKg;
            Over = Carry.over;
            HoldAll = Carry.holdTakesAll;
            if (UsePath == null || !File.Exists(UsePath)) return;
            foreach (var line in File.ReadAllLines(UsePath))
            {
                string v = line.Substring(line.IndexOf('=') + 1).Trim();
                if (line.StartsWith("on=")) On = v != "0";
                else if (line.StartsWith("limit=") && float.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out float kg)) LimitKg = kg;
                else if (line.StartsWith("hold=")) HoldAll = v != "0";
                else if (line.StartsWith("over=") && int.TryParse(v, out int o)) Over = (OverLimit)Mathf.Clamp(o, 0, 3);
            }
        }

        void Awake()
        {
            Host = GetComponent<PlaygroundHost>();
            var refs = Resources.Load<PlaygroundPackRefs>("PlaygroundPackRefs");
            Numbers = refs ? refs.loop : null;
            Carry = refs ? refs.carry : null;
            if (!Numbers || !Carry)
            {
                Debug.LogError("PLAY-INV-1: no game numbers (Resources/PlaygroundPackRefs)");
                enabled = false;
                return;
            }
            // the world's rigs stand here: the pack screen, the bar and the keys are the world's (PlaygroundWorld), this one makes nothing
            if (FindAnyObjectByType<PlaygroundWorld>()) StandDown();
            Recall();
            if (stoodDown)
            {
                wasOn = On;
                On = false;
                return;
            }
            load = new PackLoad { Pack = this };
            Inv = new Inv(Numbers.barSlots, Carry.packPlaces) { StackOf = StackOf };
            // nothing in the hand, as the game begins
            Inv.Selected = -1;
            font = Resources.Load<Font>("Food/B612-Bold");
            // in the one HUD; its own canvas only where that has no look
            var hud = GE.Survival.Hud.GameHud.Get();
            if (hud) View = hud.ShowPack(Inv);
            else
            {
                View = gameObject.AddComponent<InventoryView>();
                View.Begin(Inv, font);
            }
            View.NameOf = NameOf;
            View.IconOf = id => Kinds.TryGetValue(id, out var k) ? k.Icon : null;
            View.Dropped += DropFrom;
            View.Refused += Say;
        }
        void OnDestroy()
        {
            foreach (var m in mats) Destroy(m);
        }

        // ---- kinds ----
        int StackOf(string id) => Carry.StackOf(id) > 0 ? Carry.StackOf(id) : Kinds.TryGetValue(id, out var k) && k.Stack > 0 ? k.Stack : Numbers.stackOther;
        public string NameOf(string id) => Kinds.TryGetValue(id, out var k) ? k.Name : id;
        string Many(string id, int n) => n > 1 ? $"{NameOf(id)} x{n}" : NameOf(id);
        public void Know(Kind k) => Kinds[k.Id] = k;

        // ---- in and out: every part of the playground goes through these ----
        /// <summary>One more of this kind goes in; if not, why</summary>
        public bool Fits(string id, out string why)
        {
            why = "";
            if (Kinds.TryGetValue(id, out var k) && k.Most != null && Inv.CountOf(id) >= k.Most()) why = $"he carries {k.Most()} at most: {NameOf(id)}";
            else if (!Inv.HasRoom(id)) why = "the pack is full";
            else if (Over == OverLimit.Slow && Carry.Weigh(Inv) + Carry.KgOf(id) > TopKg) why = $"too heavy: nothing more over {TopKg:0} kg";
            return why == "";
        }
        public bool Add(string id, object thing, out string why)
        {
            if (!Fits(id, out why)) return false;
            Inv.Add(id, thing);
            return true;
        }
        /// <summary>One of a kind comes out: of the place in his hand, else of the first that has it; null: none</summary>
        public object Take(string id)
        {
            if (InHand == id) return Inv.TakeFrom(Inv.Selected);
            for (int i = 0; i < Inv.Size; i++)
                if (Inv.Slots[i].Id == id) return Inv.TakeFrom(i);
            return null;
        }
        /// <summary>The kind in the bar's picked place; null: nothing</summary>
        public string InHand => Inv.Selected < 0 || Inv.SelectedSlot.Empty ? null : Inv.SelectedSlot.Id;
        /// <summary>Everything out and away (a new life)</summary>
        public void Empty()
        {
            Inv.Clear();
            Inv.Selected = -1;
        }

        // ---- on the ground ----
        /// <summary>A thing lies there now, with its kind's body or the one given</summary>
        public Lying Lay(string id, object thing, Vector3 at, GameObject body = null)
        {
            var l = new Lying { Id = id, Go = body ? body : BodyOf(id) };
            l.Things.Add(thing);
            l.Go.transform.position = at;
            OnGround.Add(l);
            return l;
        }
        /// <summary>Its owner takes it away (a part switched off)</summary>
        public void Forget(Lying l) => OnGround.Remove(l);
        GameObject BodyOf(string id)
        {
            var go = Kinds.TryGetValue(id, out var k) && k.Look != null ? k.Look() : Bundle();
            go.transform.SetParent(ground, true);
            return go;
        }
        // the game's own dropped bundle (LoopInventory.MakeBundle): a grey box
        GameObject Bundle()
        {
            if (!bundleMat) bundleMat = Mat("bundle (grey)", new Color(0.22f, 0.22f, 0.24f));
            return Body("dropped bundle", PrimitiveType.Cube, new Vector3(0f, 0.12f, 0f), new Vector3(0.4f, 0.24f, 0.3f), Quaternion.identity, bundleMat);
        }
        Material Mat(string n, Color c)
        {
            var m = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = n };
            m.SetColor("_BaseColor", c);
            m.SetFloat("_Smoothness", 0.1f);
            mats.Add(m);
            return m;
        }
        static GameObject Body(string n, PrimitiveType type, Vector3 up, Vector3 size, Quaternion turn, Material m)
        {
            var root = new GameObject(n);
            var go = GameObject.CreatePrimitive(type);
            DestroyImmediate(go.GetComponent<Collider>());
            go.transform.SetParent(root.transform, false);
            go.transform.localPosition = up;
            go.transform.localScale = size;
            go.transform.localRotation = turn;
            go.GetComponent<Renderer>().sharedMaterial = m;
            return root;
        }

        Vector3 Feet => Host.Player.transform.position;
        bool InReach(Lying l, out float d)
        {
            var v = l.At - Feet;
            d = new Vector2(v.x, v.z).magnitude;
            return l.There && d <= Numbers.gatherReachM && Mathf.Abs(v.y) <= ReachUpM;
        }
        /// <summary>Another taker answers F here too (the hauling yard): F with none of the pack's things in reach, or Q with nothing of it in the hand, says nothing</summary>
        public bool Quiet;
        /// <summary>What F would take: the nearest thing in reach</summary>
        public Lying Nearest()
        {
            Lying best = null;
            float bd = float.MaxValue;
            foreach (var l in OnGround)
            {
                if (!InReach(l, out float d) || d >= bd) continue;
                bd = d;
                best = l;
            }
            return best;
        }
        // all of it that fits; what does not fit stays where it lies
        int TakeUp(Lying l, out string why, bool toLimit = false)
        {
            int n = 0;
            why = "";
            while (l.Things.Count > 0 && Room(l.Id, toLimit, ref why) && Add(l.Id, l.Things[l.Things.Count - 1], out why))
            {
                l.Things.RemoveAt(l.Things.Count - 1);
                n++;
            }
            if (l.Things.Count > 0) return n;
            if (l.Taken != null)
            {
                l.There = false;
                l.Taken(l);
                return n;
            }
            OnGround.Remove(l);
            Destroy(l.Go);
            return n;
        }
        // Slow only: F held stops at the limit, a tap goes over it
        bool Room(string id, bool toLimit, ref string why)
        {
            if (!toLimit || Over != OverLimit.Slow || Carry.Weigh(Inv) + Carry.KgOf(id) <= LimitKg + 0.001f) return true;
            why = $"stopped at {LimitKg:0} kg, a tap of F takes one more";
            return false;
        }
        void TakeNearest()
        {
            var l = Nearest();
            if (l == null)
            {
                if (!Quiet) Say("nothing there to take");
                return;
            }
            int n = TakeUp(l, out string why);
            Say(n > 0 ? $"took {Many(l.Id, n)} ({Inv.CountOf(l.Id)}){(why != "" ? ": " + why : "")}" : why);
        }
        void TakeAll()
        {
            var first = Nearest();
            if (first == null)
            {
                if (!Quiet) Say("nothing there to take");
                return;
            }
            if (HoldAll)
            {
                TakeEverything();
                return;
            }
            string id = first.Id, why = "";
            int n = 0;
            foreach (var l in OnGround.FindAll(x => x.Id == id && InReach(x, out _)))
            {
                n += TakeUp(l, out why, true);
                if (why != "") break;
            }
            Say(n > 0 ? $"took {Many(id, n)} ({Inv.CountOf(id)}){(why != "" ? ": " + why : "")}" : why);
        }

        // F held, the other way: everything in reach, light before heavy, metal and stone last. A kind that does not fit is left, the next is tried
        void TakeEverything()
        {
            var near = OnGround.FindAll(x => InReach(x, out _));
            near.Sort((a, b) =>
            {
                int c = Carry.takeLast.IndexOf(a.Id).CompareTo(Carry.takeLast.IndexOf(b.Id));
                if (c == 0) c = Carry.KgOf(a.Id).CompareTo(Carry.KgOf(b.Id));
                return c != 0 ? c : string.CompareOrdinal(a.Id, b.Id);
            });
            int n = 0;
            string left = "", what = "";
            var refused = new HashSet<string>();
            foreach (var l in near)
            {
                if (refused.Contains(l.Id)) continue;
                int k = TakeUp(l, out string why, true);
                if (k > 0) what = Many(l.Id, k);
                n += k;
                if (why == "") continue;
                refused.Add(l.Id);
                left = why;
            }
            string end = left != "" ? ": " + left : "";
            Say(n == 0 ? left : n == 1 ? $"took {what}{end}" : $"took {n} things{end}");
        }

        // in front of him on whatever is there; off a wall: behind him, down at its foot
        Vector3 DropAt()
        {
            var dir = Host.Player.transform.forward;
            dir.y = 0f;
            if (climb && climb.Climb && climb.Climb.OnWall) dir = -dir;
            // the next one lies beside the last
            dir = Quaternion.Euler(0f, (dropped++ % 5 - 2) * 18f, 0f) * dir.normalized;
            var chest = Feet + Vector3.up;
            float far = DropM;
            if (Hit(chest, dir, DropM + 0.25f, out var h)) far = Mathf.Max(0f, h.distance - 0.25f);
            var from = chest + dir * far;
            if (!Hit(from, Vector3.down, 100f, out h)) return Feet;
            var at = h.point;
            if (h.collider.GetComponentInParent<GroundChunks>()) at.y = Host.Ground.SurfaceHeight(at.x, at.z);
            return at;
        }
        bool Hit(Vector3 from, Vector3 dir, float len, out RaycastHit best)
        {
            best = default;
            float d = float.MaxValue;
            foreach (var h in Physics.RaycastAll(from, dir, len, ~0, QueryTriggerInteraction.Ignore))
            {
                if (h.distance >= d || h.collider.transform.IsChildOf(Host.Player.transform)) continue;
                d = h.distance;
                best = h;
            }
            return d < float.MaxValue;
        }
        void PutDown()
        {
            string id = InHand;
            if (id == null)
            {
                if (!Quiet) Say(Inv.Selected < 0 ? "nothing in the hand: 1 to 0 pick a place" : "that place is empty");
                return;
            }
            Lay(id, Inv.TakeFrom(Inv.Selected), DropAt());
            Say($"put down {NameOf(id)} ({Inv.CountOf(id)} left)");
        }
        void DropFrom(int place, int n)
        {
            string id = Inv.Slots[place].Id;
            var l = new Lying { Id = id };
            for (int k = 0; k < n; k++)
            {
                var t = Inv.TakeFrom(place);
                if (t != null) l.Things.Add(t);
            }
            if (l.Things.Count == 0) return;
            l.Go = l.Things.Count == 1 ? BodyOf(id) : Bundle();
            l.Go.transform.SetParent(ground, true);
            l.Go.transform.position = DropAt();
            OnGround.Add(l);
            Say($"dropped {Many(id, l.Things.Count)}");
        }

        void Say(string s)
        {
            Note = s;
            noteT = NoteS;
        }

        // ---- things to try it with, on the side of the start where nothing else stands ----
        void TestThings()
        {
            ground = new GameObject("Things on the ground (PLAY-INV-1)").transform;
            ground.SetParent(transform, false);
            var wood = Mat("stick", new Color(0.36f, 0.25f, 0.15f));
            var thin = Mat("kindling", new Color(0.5f, 0.38f, 0.22f));
            var stone = Mat("cobble", new Color(0.36f, 0.37f, 0.39f));
            var block = Mat("stone block", new Color(0.3f, 0.31f, 0.33f));
            var iron = Mat("metal", new Color(0.16f, 0.17f, 0.19f));
            var flat = Quaternion.Euler(0f, 0f, 90f);
            Know(new Kind { Id = "stick", Name = "stick", Stack = LoopInventory.WoodRules ? Numbers.stackStickBuild : Numbers.stackStick, Look = () => Body("stick", PrimitiveType.Cylinder, new Vector3(0f, 0.03f, 0f), new Vector3(0.06f, 0.4f, 0.06f), flat, wood) });
            Know(new Kind { Id = "kindling", Name = "kindling", Stack = Numbers.stackKindling, Look = () => Body("kindling", PrimitiveType.Cylinder, new Vector3(0f, 0.015f, 0f), new Vector3(0.03f, 0.15f, 0.03f), flat, thin) });
            Know(new Kind { Id = "cobble", Name = "cobble", Stack = Numbers.stackOther, Look = () => Body("cobble", PrimitiveType.Sphere, new Vector3(0f, 0.06f, 0f), new Vector3(0.2f, 0.14f, 0.16f), Quaternion.identity, stone) });
            Know(new Kind { Id = "stone", Name = "stone block", Stack = Numbers.stackOther, Look = () => Body("stone block", PrimitiveType.Cube, new Vector3(0f, 0.09f, 0f), new Vector3(0.21f, 0.18f, 0.26f), Quaternion.identity, block) });
            Know(new Kind { Id = "metal", Name = "metal", Stack = Numbers.stackOther, Look = () => Body("metal", PrimitiveType.Cube, new Vector3(0f, 0.03f, 0f), new Vector3(0.2f, 0.06f, 0.28f), Quaternion.identity, iron) });
            int lane = Mathf.Max(0, Host.Course.Lanes.FindIndex(l => l.Name == PlaygroundHost.FirstLane));
            float x = Host.Course.Lanes[lane].X + TestX;
            void Patch(string id, int n, float z, float turn = 47f)
            {
                for (int k = 0; k < n; k++)
                {
                    var at = new Vector3(x - 0.24f * (k % 5), 0f, z - 0.32f * (k / 5));
                    at.y = Host.Course.Data.SurfaceHeight(at.x, at.z);
                    Lay(id, new object(), at).Go.transform.rotation = Quaternion.Euler(0f, k * turn, 0f);
                }
            }
            Patch("stick", 15, StickZ);
            Patch("kindling", 10, KindlingZ);
            Patch("cobble", 8, CobbleZ);
            // the heavy ones, to try the limit (not in the game yet: Systems' table has them)
            Patch("stone", 15, StoneZ, 0f);
            Patch("metal", 15, MetalZ, 0f);
            ground.gameObject.SetActive(On);
        }
        /// <summary>From the start lane: the test things, to his left, in the strip between the lane and the gap blocks (those begin at -2.5)</summary>
        public const float TestX = -1.1f, StickZ = -4f, KindlingZ = -8.5f, CobbleZ = -13f, StoneZ = -16f, MetalZ = -19.5f;

        // ---- open, close, keys ----
        void OpenUp()
        {
            fDownAt = -1f;
            // the test panel and the pack do not stand on the screen together
            Host.ShowReadout = false;
            // he stands, or hangs, as he is: no walk, look, aim or climb key reaches him (this frees the cursor too)
            Host.Player.Move = Vector2.zero;
            Host.Player.Sprint = false;
            Host.Input.enabled = false;
            View.Show(true);
        }
        public void Close()
        {
            if (!Open) return;
            View.Show(false);
            // his keys come back a frame later: the walker's input would read the same Esc and free the mouse
            giveBack = true;
        }
        void GiveBack()
        {
            giveBack = false;
            Host.Input.enabled = true;
            if (Application.isBatchMode) return;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        void Update()
        {
            // stood down before it woke: it has no pack
            if (!View || !Host || !Host.Ready || !Host.Player) return;
            if (!climb) climb = GetComponent<PlaygroundFreeClimb>();
            if (!ground) TestThings();
            if (giveBack) GiveBack();
            Host.DigitsTaken = On;
            // after a click or a key of the last frame, and before the walker takes this frame's step
            Kg = Carry.Weigh(Inv);
            load.Before(Host.Player);
            Burden();
            View.Aside = $"{Kg:0.0} / {LimitKg:0} kg";
            View.AsideLoud = TooHeavy;
            View.LiftPx = Host.ShowReadout ? 106f : 0f;
            View.Visible(On);
            if (noteT > 0f && (noteT -= Time.unscaledDeltaTime) <= 0f) Note = "";
            var kb = Keyboard.current;
            if (!On || kb == null) return;
            if (Open)
            {
                OpenKeys(kb);
                return;
            }
            var l = Host.Input.enabled ? Nearest() : null;
            Hint = l == null ? "" : $"F  take {Many(l.Id, l.Things.Count)}      hold F  all in reach";
            if (!Host.Input.enabled) return;
            if (kb.tabKey.wasPressedThisFrame)
            {
                OpenUp();
                return;
            }
            if (!Host.ShowReadout) Digits(kb);
            HandKeys(kb);
        }
        // over the limit: no jump and no dodge, and the climb costs more. Set anew each frame, before the climb driver reads Space and Left Ctrl
        float diveWas = -1f;
        int refusedWas;
        bool jumpAsked;
        void Burden()
        {
            bool slow = Rule == OverLimit.Slow;
            var free = climb ? climb.Climb : null;
            if (free)
            {
                free.NoRest = slow || Rule == OverLimit.NoRunNoRest;
                free.NoJump = slow;
                free.CostTimes = slow ? Carry.climbTimes : 1f;
            }
            var act = Host.Climber ? Host.Climber.Act : null;
            if (!act) return;
            if (jumpAsked && Standing(free)) Say("too heavy to jump");
            jumpAsked = false;
            if (!slow) return;
            var kb = Keyboard.current;
            // the body takes the flag back at the end of every frame
            if (Host.Player.Grounded) act.NoJump = true;
            jumpAsked = kb != null && kb.spaceKey.wasPressedThisFrame && Host.Input.enabled && Standing(free);
            // a dodge he cannot pay: the walker's own 'he cannot', a stumble and a breath
            refusedWas = act.Refusals;
            diveWas = act.settings.diveStamina;
            act.settings.diveStamina = float.MaxValue;
        }
        bool Standing(FreeClimber free) => Host.Player.Grounded && !Host.Climber.Mix.Climbing && !Host.Climber.Mix.ClimbExiting && !(free && free.OnWall);
        void LateUpdate()
        {
            if (diveWas < 0f) return;
            var act = Host.Climber.Act;
            act.settings.diveStamina = diveWas;
            diveWas = -1f;
            if (act.Refusals > refusedWas) Say("too heavy to dodge");
        }
        void OpenKeys(Keyboard kb)
        {
            Hint = "";
            if (kb.tabKey.wasPressedThisFrame || kb.escapeKey.wasPressedThisFrame || kb.backquoteKey.wasPressedThisFrame)
            {
                Close();
                // the host does not hear its key while his keys are off
                if (kb.backquoteKey.wasPressedThisFrame) Host.ShowReadout = true;
                return;
            }
            Digits(kb);
            var ms = Mouse.current;
            if (ms == null) return;
            if (GE.Survival.Hud.HudBatteries.Over(ms.position.ReadValue())) return;
            if (ms.leftButton.wasPressedThisFrame) View.Press(ms.position.ReadValue(), false);
            else if (ms.rightButton.wasPressedThisFrame) View.Press(ms.position.ReadValue(), true);
        }
        void Digits(Keyboard kb)
        {
            for (int i = 0; i < Mathf.Min(10, Inv.BarSlots); i++)
            {
                if (!kb[i == 9 ? Key.Digit0 : Key.Digit1 + i].wasPressedThisFrame) continue;
                // the same key again: the hands are empty, as in the game
                Inv.Selected = Inv.Selected == i ? -1 : i;
                Say(Inv.Selected < 0 ? "hands empty" : InHand == null ? $"place {i + 1} is empty" : $"{NameOf(InHand)} in the hand ({Inv.SelectedSlot.Count})");
            }
        }
        void HandKeys(Keyboard kb)
        {
            bool wall = climb && climb.Climb && climb.Climb.OnWall;
            if (kb.fKey.wasPressedThisFrame)
            {
                fDownAt = Time.time;
                fDone = false;
            }
            if (kb.qKey.wasPressedThisFrame)
            {
                if (wall) Say("both hands are on the wall");
                else PutDown();
            }
            if (fDownAt < 0f) return;
            if (kb.fKey.isPressed)
            {
                if (fDone || Time.time - fDownAt < Numbers.holdFS) return;
                fDone = true;
                if (!wall) TakeAll();
                return;
            }
            fDownAt = -1f;
            if (wall) Say("both hands are on the wall");
            else if (!fDone) TakeNearest();
        }

        // ---- the hint, the note, the switch ----
        void OnGUI()
        {
            if (!Host || !Host.Ready || Inv == null) return;
            if (Host.ShowReadout && Cursor.lockState != CursorLockMode.Locked)
            {
                toggle ??= new GUIStyle(GUI.skin.toggle) { fontStyle = FontStyle.Bold, fontSize = 14 };
                GUI.Box(new Rect(420f, 188f, 250f, 28f), "");
                Switch(GUI.Toggle(new Rect(430f, 192f, 235f, 22f), On, " PACK (Tab, 1 to 0, F, Q)", toggle));
            }
            if (Host.ShowReadout && Cursor.lockState != CursorLockMode.Locked)
            {
                // right of the switch: the limit and its rule, live
                GUI.Box(new Rect(680f, 188f, 560f, 28f), "");
                GUI.Label(new Rect(690f, 192f, 150f, 22f), $"carry limit {LimitKg:0} kg");
                float kg = Mathf.Round(GUI.HorizontalSlider(new Rect(840f, 198f, 150f, 16f), LimitKg, 5f, 800f));
                // the slider rounds: it speaks only when it was moved
                if (Mathf.Abs(kg - LimitKg) < 0.51f) kg = LimitKg;
                var over = Over;
                if (GUI.Button(new Rect(1000f, 191f, 232f, 22f), "over it: " + Rules[(int)Over])) over = (OverLimit)(((int)Over + 1) % 4);
                SetCarry(kg, over);
                // what F held does, under it
                GUI.Box(new Rect(680f, 218f, 560f, 28f), "");
                if (GUI.Button(new Rect(690f, 221f, 542f, 22f), "F held takes: " + (HoldAll ? "everything in reach, small things first" : "all of the nearest kind"))) SetHoldAll(!HoldAll);
            }
            if (!On || OldHud.Off || Event.current.type != EventType.Repaint) return;
            float u = Screen.height / 1080f;
            if (Hint != "") Line(Hint, 760f, 22f, u, 1f);
            if (TooHeavy) Line(HeavyLine, 934f - View.LiftPx / u, 20f, u, 1f, heavy);
            if (Note != "") Line(Note, Open ? 900f : 728f, 20f, u, Mathf.Clamp01(noteT / 0.3f));
        }
        public string HeavyLine => $"too heavy: {Kg:0.0} / {LimitKg:0} kg      {Rules[(int)Over]}";
        static readonly string[] Rules = { "nothing happens", "no run", "no run, no stamina back", "slow: no run, jump or dodge" };
        static readonly Color ink = new Color(0.89f, 0.92f, 0.94f), heavy = new Color(0.91f, 0.54f, 0.16f);
        void Line(string s, float y, float px, float u, float a) => Line(s, y, px, u, a, ink);
        void Line(string s, float y, float px, float u, float a, Color c)
        {
            style ??= new GUIStyle { alignment = TextAnchor.MiddleCenter, wordWrap = false, font = font };
            style.fontSize = Mathf.Max(8, Mathf.RoundToInt(px * u));
            var r = new Rect(0f, y * u - 20f, Screen.width, 40f);
            style.normal.textColor = new Color(0.02f, 0.02f, 0.03f, 0.45f * a);
            foreach (var o in new[] { new Vector2(1.5f, 0f), new Vector2(-1.5f, 0f), new Vector2(0f, 1.5f), new Vector2(0f, -1.5f), new Vector2(1f, 1f), new Vector2(-1f, -1f) })
                GUI.Label(new Rect(r.x + o.x, r.y + o.y, r.width, r.height), s, style);
            style.normal.textColor = new Color(c.r, c.g, c.b, a);
            GUI.Label(r, s, style);
        }
    }
}
