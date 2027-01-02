using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.Loop.Grid;
using GE.Survival.FireScene;
using GE.Survival.One;
using UnityEngine;
using UnityEngine.InputSystem;
using Bag = GE.Survival.Inventory.Inventory;

[assembly: SheetRowsFrom(typeof(GE.Survival.Loop.StorageSheetRows))]

namespace GE.Survival.Loop
{
    // FOREST-ITEMS-A 3: the storage box. A piece that stands in the world and holds things in places, as the pack does. The bench counts and
    // takes what is in a box within its reach (Core.BenchMakes.Stores). Behind gear.storage_box, OFF: this object does not exist.
    // The hammer will set it down (StorageBoxes.Build, the office's build system); until then Ctrl + Page Down does, for tests, free.
    // F with a place of the bar chosen puts that whole place in; F with nothing in hand takes the last kind out. Its window is the office's.
    public sealed class StorageSettings
    {
        public static readonly StorageSettings Live = new StorageSettings();
        // stand-ins for the director to tune
        public float slots = 12f, benchReachM = 5f, handReachM = 2.4f;
        public Vector3 size = new Vector3(1.1f, 0.7f, 0.65f);
    }

    static class StorageSheetRows
    {
        static void Rows()
        {
            SheetRows.SwStatic("gear.storage_box", () => StorageBoxes.SwitchOn, v => StorageBoxes.SwitchOn = v); // off: no box can be set down
            SheetRows.Where<StorageSettings>(() => new[] { StorageSettings.Live });
            SheetRows.H<StorageSettings>("box.slots", s => s.slots, (s, v) => s.slots = v);
            SheetRows.H<StorageSettings>("box.bench_reach_m", s => s.benchReachM, (s, v) => s.benchReachM = v);
            SheetRows.H<StorageSettings>("box.hand_reach_m", s => s.handReachM, (s, v) => s.handReachM = v);
        }
    }

    public sealed class StorageBox
    {
        public Transform Root;
        public Bag Inside;
        /// <summary>C3: its lasting id (where it was set, cm); what was paid for it (to give back), and the paid kg when that is gone (after a load)</summary>
        public string Key; public List<object> Paid; public float PaidKg;
        public Vector3 At => Root.position;
    }

    [DefaultExecutionOrder(8900)] // before LoopInventory (9000), so an F used here is marked before the pack looks
    public sealed class StorageBoxes : MonoBehaviour, BenchMakes.IStore, IBuildExtraAt
    {
        /// <summary>gear.storage_box</summary>
        public static bool SwitchOn;
        public static StorageBoxes I { get; private set; }
        public readonly List<StorageBox> All = new List<StorageBox>();
        public StorageBox Aimed { get; private set; }

        LoopInventory inv;
        WoodFireRig fire;
        OneRig one;
        Material wood;
        float settleAt;
        /// <summary>JOINT-16 (Fable's reading, the Lead 1 Jan): something solid he can stand on (a stone block, a floor) lies right under the box,
        /// above the snow: it does not come down; taken away, it settles as before</summary>
        public static bool GateOldSettle; // a check sets it to see today's rule (the box comes down whatever lies under it)
        bool OnSolid(StorageBox b, float snowY)
        {
            if (GateOldSettle) return false;
            var pl = one.Valley.Player ? one.Valley.Player.transform : null;
            return SolidTop.Find(b.At, b.At.y + 0.1f, snowY, out float top, b.Root, pl) && top >= b.At.y - 0.1f; // the one rule (Core SolidTop)
        }

        public static void Begin(GameObject on)
        {
            if (SwitchOn && !on.GetComponent<StorageBoxes>()) on.AddComponent<StorageBoxes>();
        }

        void Awake()
        {
            I = this;
            inv = GetComponent<LoopInventory>();
            fire = GetComponent<WoodFireRig>();
            BenchMakes.Stores.Add(this);
            StandSave.Boxes(this); // PACK-SAVE-1: the boxes' block of the save (save.carried off: nothing)
            FKey.CrossHas.Add(OnCross);
            if (!BuildExtras.All.Contains(this)) BuildExtras.All.Add(this); // C3: the hammer offers the box (the builder reads the list only with grid.frame on)
            FPick.Register(this, Offers);
            FPick.Lays["box"] = Lay;
        }
        void OnDestroy()
        {
            BenchMakes.Stores.Remove(this);
            FKey.CrossHas.Remove(OnCross);
            BuildExtras.All.Remove(this); UnhookSave();
            foreach (var b in All) if (b.Root) Destroy(b.Root.gameObject);
            if (wood) Destroy(wood);
            if (I == this) I = null;
        }

        // ---------------- the bench's question (moves to the office's Inventory/Make: IWorldNear.LyingNear and TakeLying) ----------------
        public int Count(string id, Vector3 at)
        {
            int n = 0;
            foreach (var b in All) if (Near(b, at)) n += b.Inside.CountOf(id);
            return n;
        }
        public bool TakeOne(string id, Vector3 at)
        {
            foreach (var b in All)
            {
                if (!Near(b, at)) continue;
                int i = LastOf(b.Inside, id);
                if (i >= 0) { b.Inside.TakeFrom(i); return true; }
            }
            return false;
        }
        static bool Near(StorageBox b, Vector3 at) => b.Root && Flat(b.At - at).magnitude <= StorageSettings.Live.benchReachM;
        static int LastOf(Bag bag, string id)
        {
            for (int i = bag.Size - 1; i >= 0; i--) if (!bag.Slots[i].Empty && (id == null || bag.Slots[i].Id == id)) return i;
            return -1;
        }

        // ---------------- in the world ----------------
        /// <summary>A box set down with its foot at this point: the hammer's call</summary>
        public StorageBox Build(Vector3 foot, float yaw)
        {
            var z = StorageSettings.Live.size;
            var root = new GameObject("Storage box").transform;
            root.SetPositionAndRotation(foot, Quaternion.Euler(0f, yaw, 0f));
            var hard = root.gameObject.AddComponent<BoxCollider>();
            hard.size = z;
            hard.center = Vector3.up * z.y * 0.5f;
            if (!wood)
            {
                wood = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "storage box planks" };
                wood.SetColor("_BaseColor", new Color(0.25f, 0.2f, 0.15f));
                wood.SetFloat("_Smoothness", 0.1f);
            }
            // grey stand-in until Art has a model: three planks a side, a lid that stands over them, two battens
            for (int k = 0; k < 3; k++)
            {
                float h = z.y * 0.28f, y = z.y * (0.16f + 0.3f * k);
                foreach (int s in new[] { -1, 1 })
                {
                    Plank(root, new Vector3(0f, y, s * (z.z * 0.5f - 0.02f)), new Vector3(z.x, h, 0.04f));
                    Plank(root, new Vector3(s * (z.x * 0.5f - 0.02f), y, 0f), new Vector3(0.04f, h, z.z - 0.08f));
                }
            }
            for (int k = -1; k <= 1; k++) Plank(root, new Vector3(0f, z.y - 0.02f, k * z.z * 0.34f), new Vector3(z.x + 0.06f, 0.04f, z.z * 0.32f));
            foreach (int s in new[] { -1, 1 }) Plank(root, new Vector3(s * z.x * 0.32f, z.y + 0.01f, 0f), new Vector3(0.09f, 0.03f, z.z + 0.02f));
            var made = new StorageBox { Key = KeyOf(foot), Root = root, Inside = new Bag(Mathf.Max(1, Mathf.RoundToInt(StorageSettings.Live.slots)), 0) { StackOf = inv.Inv.StackOf } };
            All.Add(made);
            return made;
        }
        // ---------------- C3 (approved 31 Dec): the box is a piece of the hammer ----------------
        // With gear.storage_box and grid.frame on the build menu lists "Storage box" (Loop/BuildExtras.cs: the builder does the menu, the aim,
        // the turn, the ghost and the mouse; this file the rest), as the work bench. It costs its row of pieces.csv (storage_box), paid as the
        // builder pays (BuildPay: the pack first, then what lies within grid.near_m). It stands free where he aims: ground or a floor, turned by R.
        // The hammer's right-click hold takes it down and gives back what was paid; a box that holds anything refuses, with words.
        // Co-op: whoever holds the hammer pays; each box has a lasting id (where it was set); what is inside is world state, saved with it.
        // SAVED with the land page under it (GroundData.Page.Extra "box:<id>" and "boxin:<id>:<place>:<thing>", and "boxst:..." for a thing with a state of its own), as the bench; a page that
        // leaves the window takes its boxes out of the scene and brings them back. On fixed ground it is not saved.
        public const string BoxId = "storage_box"; public const int BoxSaveVersion = 1;
        public int BoxSets { get; private set; } public int BoxBacks { get; private set; } public int BoxLoads { get; private set; }
        string IBuildExtra.Id => BoxId;
        string IBuildExtra.Name => "Storage box";
        string IBuildExtra.Cost => BuildPay.Line(BoxId);
        bool IBuildExtra.Ok(out string why) { why = "aim at the ground or a floor"; return false; }
        void IBuildExtra.Set(out string why) { why = "aim at the ground or a floor"; }
        bool IBuildExtra.Back(out string why) { why = ""; return false; }
        Vector3 IBuildExtraAt.Size => StorageSettings.Live.size;
        readonly Collider[] boxHits = new Collider[16];
        public bool OkAt(Vector3 foot, float yaw, out string why)
        {
            why = "";
            if (!inv || inv.Inv == null || !one || one.Valley == null || one.Valley.Ground == null) { why = "not in this world yet"; return false; }
            var z = StorageSettings.Live.size; var rot = Quaternion.Euler(0f, yaw, 0f); float lo = float.MaxValue, hi = float.MinValue; var g = one.Valley.Ground;
            foreach (float x in new[] { -z.x * 0.5f, z.x * 0.5f }) foreach (float d in new[] { -z.z * 0.5f, z.z * 0.5f })
            { var q = foot + rot * new Vector3(x, 0f, d); float y = g.Contains(q.x, q.z) ? g.SurfaceHeight(q.x, q.z) : foot.y; lo = Mathf.Min(lo, y); hi = Mathf.Max(hi, y); }
            if (hi - lo > 0.3f && Mathf.Abs(foot.y - hi) < 0.5f) { why = "the ground is too steep here"; return false; }
            int n = Physics.OverlapBoxNonAlloc(foot + Vector3.up * (0.05f + (z.y - 0.05f) * 0.5f), new Vector3(z.x * 0.5f, (z.y - 0.05f) * 0.5f, z.z * 0.5f), boxHits, rot, ~0, QueryTriggerInteraction.Ignore);
            var pl = one.Valley.Player.transform;
            for (int i = 0; i < n; i++) { var c = boxHits[i]; if (!c) continue; if (c.transform.IsChildOf(pl)) { why = "step aside: you stand where it goes"; return false; } why = "something is in the way"; return false; }
            return BuildPay.Can(BoxId, out why);
        }
        public void SetAt(Vector3 foot, float yaw, out string why)
        {
            if (!OkAt(foot, yaw, out why)) return;
            var took = new List<object>(); if (!BuildPay.Take(BoxId, out why, took)) return;
            var b = Build(foot, yaw); b.Paid = took; b.PaidKg = PaidKgOf(took); BoxSets++; why = ""; // co-op: whoever holds the hammer paid
        }
        public bool BackAt(Collider aimed, out string why)
        {
            why = ""; if (!aimed) return false;
            StorageBox b = null; foreach (var x in All) if (x.Root && aimed.transform.IsChildOf(x.Root)) { b = x; break; }
            if (b == null) return false;
            if (LastOf(b.Inside, null) >= 0) { why = "it holds things: empty it first (F takes them out)"; return true; }
            GiveBack(b); var at = b.At; All.Remove(b); Destroy(b.Root.gameObject); BuildExtras.SayGone(BoxId, at); BoxBacks++; return true;
        }
        static float PaidKgOf(List<object> l) { float kg = 0f; foreach (var c in BuildPay.CostOf(BoxId)) kg += c.Kg; return kg; }
        // what it cost goes back as the builder gives back a rest: weight of the material laid loose beside the box (HaulStock), and where
        // nothing can be laid, the smallest things of that material into the pack; a part by count goes into the pack
        void GiveBack(StorageBox b)
        {
            var at = b.At + b.Root.right * (StorageSettings.Live.size.x * 0.5f + 0.5f); at.y = one.Valley.Ground.SurfaceHeight(at.x, at.z) + 0.15f;
            foreach (var c in BuildPay.CostOf(BoxId))
            {
                if (c.Kg <= 0f) { for (int i = 0; i < c.Count; i++) if (inv.Inv.Add(c.Id, null) < 0) break; continue; }
                float n0 = HaulStock.KgNear(c.Id, at, 2f); HaulStock.Put(c.Id, c.Kg, at);
                if (HaulStock.KgNear(c.Id, at, 2f) - n0 > c.Kg - 0.05f) continue;
                string small = null; float sk = 0f; var t = TableReader.Get("things");
                if (t != null) foreach (var r in t.Rows) if (r.Has("material") && r.Text("material") == c.Id) { float k = r.Number("kg"); if (k > 0f && (small == null || k < sk)) { small = r.Id; sk = k; } }
                if (small == null) { if (t != null && t[c.Id] != null) { small = c.Id; sk = Mathf.Max(0.01f, t[c.Id].Number("kg")); } else continue; }
                for (int i = 0, n = Mathf.FloorToInt(c.Kg / sk + 1e-3f); i < n; i++) if (inv.Inv.Add(small, null) < 0) break;
            }
        }

        // ---------------- the save, as the bench's: with the land page under it ----------------
        GroundData saveData; readonly List<(string key, Vector3 at, float yaw, float paidKg, List<(int slot, string id, float[] things)> inside, Dictionary<(int place, int i), (string words, float[] n)> states)> kept = new List<(string, Vector3, float, float, List<(int, string, float[])>, Dictionary<(int, int), (string, float[])>)>();
        bool Stands(string key) { foreach (var b in All) if (b.Root && (b.Key == key || KeyOf(b.At) == key)) return true; return false; }
        static string KeyOf(Vector3 foot) => $"{Mathf.RoundToInt(foot.x * 100f)}_{Mathf.RoundToInt(foot.z * 100f)}";
        void SaveTick()
        {
            var g = GridBuild.FrameOn && one && one.Valley is IWindowSave ws && ws.Windowed ? one.Valley.Ground : null;
            if (g != saveData) { UnhookSave(); saveData = g; if (g != null) { g.PageExported += OnPageOut; g.PageImported += OnPageIn; g.Reloading += OnReloading; } }
            for (int i = kept.Count - 1; i >= 0; i--)
            {
                var k = kept[i]; kept.RemoveAt(i);
                if (Stands(k.key)) continue; // JOINT-16 (pack save a1: one box saved, two after a load, four after two): with save.carried on the save's
                                             // own block (StandSave) has set this box already, without a key; the page must not set it a second time
                var b = Build(k.at, k.yaw); b.Key = k.key; b.PaidKg = k.paidKg; BoxLoads++;
                foreach (var s in k.inside) Restore(b, s.slot, s.id, s.things, k.states);
                BuildExtras.SayPlaced(BoxId, b.At, k.yaw);
            }
        }
        void UnhookSave() { if (saveData != null) { saveData.PageExported -= OnPageOut; saveData.PageImported -= OnPageIn; saveData.Reloading -= OnReloading; } saveData = null; }
        static void ClearBoxes(GroundData.Page page)
        {
            if (page.Extra == null) return; var gone = new List<string>();
            foreach (var kv in page.Extra) if (kv.Key.StartsWith("box:") || kv.Key.StartsWith("boxin:") || ThingState.IsPlaceKey(kv.Key)) gone.Add(kv.Key);
            foreach (var k in gone) page.Extra.Remove(k);
        }
        void OnPageOut(GroundData.Page page, int i0, int j0)
        {
            var g = saveData; if (g == null) return;
            var c = new Vector3(g.Origin.x + i0 * g.Cell, 0f, g.Origin.y + j0 * g.Cell); float x1 = c.x + page.W * g.Cell, z1 = c.z + page.H * g.Cell;
            if (g.SaveExport) ClearBoxes(page); // a save reads the page: a copy; boxes an older save left here go
            for (int i = All.Count - 1; i >= 0; i--)
            {
                var b = All[i]; if (!b.Root) continue; var at = b.At; if (at.x < c.x || at.x >= x1 || at.z < c.z || at.z >= z1) continue;
                b.Key ??= KeyOf(at); var ex = page.Extra ??= new Dictionary<string, float[]>();
                ex["box:" + b.Key] = new[] { BoxSaveVersion, at.x - c.x, at.y, at.z - c.z, b.Root.eulerAngles.y, b.PaidKg > 0f ? b.PaidKg : PaidKgOf(null) };
                for (int s = 0; s < b.Inside.Size; s++)
                {
                    var sl = b.Inside.Slots[s]; if (sl.Empty) continue; var f = new List<float> { sl.Things.Count };
                    foreach (var t in sl.Things) { if (t is WoodPiece w) { f.Add(w.Cm); f.Add(w.Len); f.Add(w.Wet); } else { f.Add(-1f); f.Add(0f); f.Add(0f); } }
                    ex[$"boxin:{b.Key}:{s}:{sl.Id}"] = f.ToArray();
                    ThingState.PlaceOut(ex, b.Key, s, sl, g.PlayTime); // a hot thing's heat, a tool's uses, what a device or a gun holds: beside the names, only where there is any
                }
                page.Changed = true;
                if (g.SaveExport) continue;
                All.RemoveAt(i); BuildExtras.SayGone(BoxId, at); Destroy(b.Root.gameObject); // the page leaves the window: the box goes with it
            }
        }
        void OnPageIn(GroundData.Page page, int i0, int j0)
        {
            var g = saveData; if (g == null || page.Extra == null) return;
            var c = new Vector3(g.Origin.x + i0 * g.Cell, 0f, g.Origin.y + j0 * g.Cell);
            foreach (var kv in page.Extra)
            {
                if (!kv.Key.StartsWith("box:")) continue; var a = kv.Value; string key = kv.Key.Substring(4);
                if (a == null || a.Length < 6 || Mathf.RoundToInt(a[0]) != BoxSaveVersion) { Debug.LogWarning("STORAGE box in the save not set: written by another version"); continue; }
                if (Stands(key)) continue;
                var inside = new List<(int, string, float[])>();
                foreach (var kv2 in page.Extra)
                {
                    if (!kv2.Key.StartsWith("boxin:" + key + ":")) continue; var rest = kv2.Key.Substring(6 + key.Length + 1); int cut = rest.IndexOf(':');
                    if (cut > 0 && int.TryParse(rest.Substring(0, cut), out int slot)) inside.Add((slot, rest.Substring(cut + 1), kv2.Value));
                }
                kept.Add((key, new Vector3(c.x + a[1], a[2], c.z + a[3]), a[4], a[5], inside, ThingState.BoxIn(page.Extra, key)));
            }
            ClearBoxes(page);
        }
        // a load is about to replace the whole window: the boxes that stand go, the save's come with their pages
        void OnReloading() { foreach (var b in All) if (b.Root) Destroy(b.Root.gameObject); All.Clear(); kept.Clear(); }
        void Restore(StorageBox b, int slot, string id, float[] f, Dictionary<(int place, int i), (string words, float[] n)> states)
        {
            if (f == null || f.Length < 1 || slot < 0 || slot >= b.Inside.Size) return; int n = Mathf.RoundToInt(f[0]);
            for (int i = 0; i < n; i++)
            {
                int o = 1 + i * 3; object t = null;
                if (o + 2 < f.Length && f[o] > 0f && fire && fire.W != null) { var at = b.At; var w = fire.W.MakeOf(id == "kindling" ? "twig" : id, f[o], f[o + 1], f[o + 2], at, at + Vector3.right * f[o + 1]); fire.W.Pieces.Remove(w); t = OneStick.Of(fire.W, w); } // WOOD-SPLIT-1: an old save's odd stick
                else t = states != null && states.TryGetValue((slot, i), out var st) ? ThingState.In(id, st.words, st.n, one.Valley.Ground.PlayTime) : id;
                var sl = b.Inside.Slots[slot]; // JOINT-16: back into the place it was saved in (the save names it); Add closed the places up
                if (sl.Empty || (sl.Id == id && sl.Count < b.Inside.StackOf(id))) { if (sl.Empty) { sl.Id = id; sl.Things.Clear(); } sl.Things.Add(t); } else b.Inside.Add(id, t);
            }
        }

        void Plank(Transform root, Vector3 at, Vector3 size)
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Destroy(g.GetComponent<Collider>());
            g.name = "Plank";
            g.transform.SetParent(root, false);
            g.transform.localPosition = at;
            g.transform.localScale = size;
            g.GetComponent<Renderer>().sharedMaterial = wood;
        }

        // LOOK-AT-1: what F could do here now (Core/FPick)
        void Offers(List<FPick.Offer> to)
        {
            if (Aimed != null && Aimed.Root && !inv.PackShown) to.Add(new FPick.Offer { Kind = "box", What = Aimed, Root = Aimed.Root });
        }
        // one with a thing in it, for the check
        FPick.Laid Lay(Vector3 at)
        {
            var b = Build(at, 0f);
            b.Inside.Add("cobble", "cobble");
            return new FPick.Laid
            {
                What = b,
                LookAt = () => b.At + Vector3.up * StorageSettings.Live.size.y * 0.5f,
                State = () => b.Inside.Total.ToString(),
                Away = () =>
                {
                    All.Remove(b);
                    if (b.Root) Destroy(b.Root.gameObject);
                }
            };
        }

        bool OnCross(Ray ray, float pad) => Aimed != null && FKey.Passes(ray, Aimed.At + Vector3.up * 0.35f, 0.55f + pad);

        void Update()
        {
            if (!inv || inv.Inv == null) return;
            if (!one) one = FindAnyObjectByType<OneRig>();
            if (!one || one.Valley == null || !one.Valley.Player || one.Valley.Ground == null) return;
            SaveTick();
            var kb = Keyboard.current;
            var me = one.Valley.Player.transform;
            var ground = one.Valley.Ground;
            if (kb != null && kb.ctrlKey.isPressed && kb.pageDownKey.wasPressedThisFrame) // for tests, until the hammer sets it down
            {
                var at = me.position + me.forward * 1.5f;
                at.y = ground.SurfaceHeight(at.x, at.z);
                Build(at, me.eulerAngles.y);
            }
            if (Time.time >= settleAt) // it comes down with the snow under it
            {
                settleAt = Time.time + 1f;
                foreach (var b in All)
                {
                    float y = ground.SurfaceHeight(b.At.x, b.At.z);
                    if (y < b.At.y - 0.02f && !OnSolid(b, y)) b.Root.position = new Vector3(b.At.x, y, b.At.z); // JOINT-16: not while it stands on a block or a floor
                }
            }
            Aim(me);
            if (Aimed == null || inv.PackShown) return;
            var box = FPick.On ? FPick.Wins(this) ? FPick.What as StorageBox : null : Aimed;
            if (FKey.CoreOwns) { Say(FKey.CoreWord); return; }
            if (box == null) return; // another thing has the outline
            bool holds = inv.Inv.Selected >= 0 && !inv.Inv.Slots[inv.Inv.Selected].Empty;
            if (FPick.Down(this))
            {
                FKey.Acted();
                WillAct.Did(WillAct.Key.F, this, box);
                if (holds) PutIn(box, inv.Inv.Selected);
                else TakeOut(box);
                return;
            }
            string what = holds ? $"F: put in the {inv.ShownName(inv.Inv.Slots[inv.Inv.Selected].Id)}" : LastOf(box.Inside, null) is int i && i >= 0 ? $"F: take the {inv.ShownName(box.Inside.Slots[i].Id)}" : "empty";
            Say($"storage box: {Holds(box)}{what}");
        }

        string Holds(StorageBox b)
        {
            var seen = new List<string>();
            foreach (var s in b.Inside.Slots)
            {
                if (s.Empty) continue;
                string one1 = $"{b.Inside.CountOf(s.Id)} {inv.ShownName(s.Id)}";
                if (!seen.Contains(one1)) seen.Add(one1);
            }
            return seen.Count == 0 ? "" : string.Join(", ", seen) + ".  ";
        }

        void Aim(Transform me)
        {
            Aimed = null;
            var cam = one.Valley.Camera ? one.Valley.Camera.Cam : Camera.main;
            if (!cam) return;
            float best = 25f; // deg, flat: the camera looks over his shoulder, so a box at his feet is under its line
            foreach (var b in All)
            {
                if (!b.Root || Flat(b.At - me.position).magnitude > StorageSettings.Live.handReachM) continue;
                float off = Vector3.Angle(Flat(cam.transform.forward), Flat(b.At - cam.transform.position));
                if (off < best) { best = off; Aimed = b; }
            }
        }

        /// <summary>All of a place of the pack into the box; what does not fit stays. The number moved</summary>
        public int PutIn(StorageBox b, int slot) => Move(inv.Inv, slot, b.Inside, "the box is full");
        /// <summary>The last place of the box into the pack</summary>
        public int TakeOut(StorageBox b)
        {
            int i = LastOf(b.Inside, null);
            return i < 0 ? 0 : Move(b.Inside, i, inv.Inv, "no room in the pack");
        }
        int Move(Bag from, int slot, Bag to, string full)
        {
            int n = 0;
            string id = from.Slots[slot].Id;
            while (!from.Slots[slot].Empty && (to.HasRoom(id) || to == inv.Inv && from.Slots[slot].Things[from.Slots[slot].Count - 1] is WoodPiece w && LogSplitRules.NoLogInPack && LogSplitRules.IsLog(w))) { var t = from.TakeFrom(slot); n++; if (to == inv.Inv && inv.LaidNotPacked(t)) continue; /* WOOD-SPLIT-1 */ to.Add(id, t); }
            if (n == 0) Say(full, 2f);
            return n;
        }

        void Say(string s, float sec = 0.3f) { if (fire) fire.Say(s, sec); }
        static Vector3 Flat(Vector3 v) { v.y = 0f; return v; }
    }
}
