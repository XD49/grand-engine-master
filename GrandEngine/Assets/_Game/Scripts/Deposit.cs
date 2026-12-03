using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // An ore vein: one ore type, infinite, with a rate. Small 2x2 starter veins are slow;
    // big 3x3 veins far out are fast and take the big drill. Expansion is about rate, not running dry.
    public class Deposit : MonoBehaviour
    {
        public static readonly List<Deposit> All = new List<Deposit>();
        public Vector2Int origin;
        public int size = 2;
        public OreType type;
        public float rate = 1f; // drill speed multiplier from the vein itself
        public Drill drill;
        // v8: which ring the vein sits in (0 starter, 1 big, 2 far: powered only at later stages). Richer rings surge bigger.
        public int ring;
        public const float RichPerRing = 0.4f;
        public float Rich => Mathf.Pow(1f + RichPerRing, ring) * Pacing.Richness;
        public string RingName => ring == 0 ? "" : ring == 1 ? ", rich vein" : ", deep vein";

        // R3 frozen ore (ld-court-r3): ring 0 repeats on each sealed face (N, E, W), frozen under a frost crust until that face opens
        public int frozenFace = -1;
        public bool Frozen => frozenFace >= 0 && !Fight.Open[frozenFace];
        GameObject frost;
        // Art's ore patch model (v08) brings its own Frost node: it replaces the Crust/Ice boxes and hides when the face opens
        public void UseModelFrost(GameObject f)
        {
            if (frost) Destroy(frost);
            frost = frozenFace >= 0 ? f : null; // an open-face pair just hides it (no thaw event)
            if (f) f.SetActive(Frozen);
        }
        public void Freeze(int face)
        {
            frozenFace = face;
            if (frost) Destroy(frost);
            frost = new GameObject("Frost"); frost.transform.SetParent(transform, false);
            Prim.Box("Crust", frost.transform, new Vector3(size + 0.3f, 0.32f, size + 0.3f), Vector3.zero, new Color(0.7f, 0.82f, 0.92f), false);
            for (int i = 0; i < size * 3; i++)
            {
                float h = size * 0.45f, s = Random.Range(0.12f, 0.22f);
                var c = Prim.Box("Ice", frost.transform, new Vector3(s, Random.Range(0.35f, 0.8f), s), new Vector3(Random.Range(-h, h), 0.3f, Random.Range(-h, h)), new Color(0.82f, 0.92f, 1f), false);
                c.transform.localRotation = Quaternion.Euler(Random.Range(-25f, 25f), Random.Range(0f, 360f), Random.Range(-25f, 25f));
            }
        }
        void Update()
        {
            if (frost && !Frozen) { if (frost.transform.parent == transform) Destroy(frost); else frost.SetActive(false); frost = null; Telemetry.Log("ore_thaw", "type", type.ToString(), "face", Fight.SideName(frozenFace), "x", origin.x, "y", origin.y); }
        }
        public Vector3 Centre => new Vector3(origin.x + (size - 1) * 0.5f, 0, origin.y + (size - 1) * 0.5f);
        public bool Big => size >= 3;
        public float OmenRate => type == OreType.Copper ? Omens.CopperMult : type == OreType.Aurite ? Omens.AuriteMult : 1f;
        public float PerMinute(float drillMult) => 60f / Tune.DrillInterval * rate * drillMult * OmenRate;

        public static Deposit Make(Vector2Int origin, int size, OreType type, float rate, Transform parent)
        {
            var root = new GameObject($"Vein_{type}_{size}x{size}");
            root.transform.SetParent(parent, false);
            var d = root.AddComponent<Deposit>();
            d.origin = origin; d.size = size; d.type = type; d.rate = rate;
            root.transform.position = d.Centre;
            float bh = Layout.PatchBlob ? 0.06f : 0.5f; // patch_look 1: a flush base, the blob is the ground stain
            Prim.Box("Base", root.transform, new Vector3(size - 0.05f, bh, size - 0.05f), Vector3.zero, Layout.PatchBlob ? new Color(0.2f, 0.18f, 0.16f) : new Color(0.32f, 0.27f, 0.23f));
            int n = size * size * 2 + 2;
            for (int i = 0; i < n; i++)
            {
                float h = size * 0.42f;
                var p = new Vector3(Random.Range(-h, h), bh, Random.Range(-h, h));
                var b = Prim.Box("Bit", root.transform, Vector3.one * Random.Range(0.2f, 0.32f + 0.06f * size), p, Ore.Color(type), false);
                b.transform.localRotation = Random.rotation;
            }
            for (int x = 0; x < size; x++) for (int y = 0; y < size; y++) Grid.deposits[origin + new Vector2Int(x, y)] = d;
            All.Add(d);
            return d;
        }

        void OnDestroy() => All.Remove(this);

        // the hint: a frozen vein in reach (Nearest skips them, so the player saw no hint at all)
        public static Deposit NearestFrozen(Vector3 p, float range)
        {
            foreach (var d in All)
            {
                if (!d.Frozen) continue;
                var v = d.Centre - p; v.y = 0; float r = range + (d.size - 2) * 0.5f;
                if (v.sqrMagnitude < r * r) return d;
            }
            return null;
        }
        public static Deposit Nearest(Vector3 p, float range)
        {
            Deposit best = null;
            float bd = float.MaxValue;
            foreach (var d in All)
            {
                if (d.Frozen) continue; // R3: frozen ore can't be mined by hand
                var v = d.Centre - p; v.y = 0;
                float r = range + (d.size - 2) * 0.5f;
                if (v.sqrMagnitude < r * r && v.sqrMagnitude < bd) { bd = v.sqrMagnitude; best = d; }
            }
            return best;
        }
    }

    // ----- Factory buildings -----

    // Factorio-style belt: items queue along the tile with a fixed gap and compress when blocked.
    // A belt fed only from one side (nothing behind it) is a corner: items follow the curve.
    public class BeltTile : Building
    {
        public const float Gap = 0.34f;
        // Rebuild day 1: belts must carry the same whatever the tick rate. An item that crosses into the next tile keeps the
        // part of its step past the edge (Carry), and a new item lands where it would have been had it entered the moment the
        // gap opened, so spacing is exactly Gap instead of rounding up to whole ticks (at 20 Hz that rounding cost ~10%).
        static float Carry;
        static float StepNow => Tune.BeltSpeed * Omens.BeltMult * Tech.BeltMult * Sim.Dt;
        public class Item { public OreType t; public float pos; public GameObject vis; public int fromSide; }
        public readonly List<Item> items = new List<Item>(); // index 0 = furthest along
        public float stalled;
        public static bool MachineWarned;
        public bool FeedsMachine { get { var b = Grid.At(Front); return b != null && !b.wrecked && !IsBeltLike(b); } }
        Transform corner;

        public static BeltTile Make(Vector2Int t, int dir)
        {
            var root = new GameObject("Belt");
            root.transform.position = Grid.ToWorld(t);
            root.transform.rotation = Grid.Rot(dir);
            var b = root.AddComponent<BeltTile>();
            b.kind = BKind.Belt; b.origin = t; b.dir = dir;
            Prim.Box("Track", root.transform, new Vector3(0.92f, 0.12f, 1f), Vector3.zero, new Color(0.2f, 0.42f, 0.46f), false);
            var top = new Color(1f, 0.85f, 0.3f);
            var c1 = Prim.Box("Chev", root.transform, new Vector3(0.06f, 0.03f, 0.45f), new Vector3(-0.15f, 0.12f, 0.1f), top, false);
            c1.transform.localRotation = Quaternion.Euler(0, 45, 0);
            var c2 = Prim.Box("Chev", root.transform, new Vector3(0.06f, 0.03f, 0.45f), new Vector3(0.15f, 0.12f, 0.1f), top, false);
            c2.transform.localRotation = Quaternion.Euler(0, -45, 0);
            b.corner = Prim.Box("Corner", root.transform, new Vector3(0.5f, 0.13f, 0.4f), Vector3.zero, new Color(0.2f, 0.42f, 0.46f), false).transform;
            b.corner.gameObject.SetActive(false);
            Grid.Register(b);
            return b;
        }

        Vector2Int Back => origin - Grid.Dirs[dir];

        static bool FeedsInto(Vector2Int from, Vector2Int to)
        {
            var b = Grid.At(from);
            if (b == null || b is EngineCore) return false;
            return b.OutputsTo(to);
        }

        // -1: straight belt. 1 or 3: a corner fed from the right (1) or left (3) side.
        public int CornerSide
        {
            get
            {
                if (FeedsInto(Back, origin)) return -1;
                bool r = FeedsInto(origin + Grid.Dirs[(dir + 1) % 4], origin);
                bool l = FeedsInto(origin + Grid.Dirs[(dir + 3) % 4], origin);
                if (r ^ l) return r ? 1 : 3;
                return -1;
            }
        }

        public override bool OutputsTo(Vector2Int t) => t == Front;

        public override bool CanTake(OreType t, Vector2Int from)
        {
            if (from == Front) return false;
            float entry = EntryFor(from);
            foreach (var it in items) if (Mathf.Abs(it.pos - entry) < Gap) return false;
            return true;
        }

        float EntryFor(Vector2Int from)
        {
            if (from == Back) return 0f;
            int side = from == origin + Grid.Dirs[(dir + 1) % 4] ? 1 : 3;
            return CornerSide == side ? 0f : 0.5f; // corners take the whole curve, side-loads land mid-tile
        }

        public override void Take(OreType t, Vector2Int from)
        {
            float entry = EntryFor(from);
            int side = from == Back ? 0 : (from == origin + Grid.Dirs[(dir + 1) % 4] ? 1 : 3);
            float step = StepNow, pos = entry + Mathf.Min(Carry, step), ahead = float.MaxValue;
            Carry = 0f;
            foreach (var x in items) if (x.pos >= entry && x.pos < ahead) ahead = x.pos;
            if (ahead < float.MaxValue) pos = Mathf.Min(Mathf.Max(pos, entry + Mathf.Clamp(ahead - entry - Gap, 0f, step)), ahead - Gap);
            pos = Mathf.Max(pos, entry);
            var it = new Item { t = t, pos = pos, vis = ItemVis(t, null), fromSide = entry == 0f ? side : 0 };
            int i = 0;
            while (i < items.Count && items[i].pos > entry) i++;
            items.Insert(i, it);
            Place(it);
        }

        public override void Tick(float dt)
        {
            float step = Tune.BeltSpeed * Omens.BeltMult * Tech.BeltMult * dt;
            bool blocked = false;
            for (int i = 0; i < items.Count; i++)
            {
                var it = items[i];
                float max = i == 0 ? 1f : items[i - 1].pos - Gap;
                float raw = it.pos + step;
                it.pos = Mathf.Min(raw, Mathf.Max(max, it.pos));
                if (i == 0 && it.pos >= 1f)
                {
                    Carry = Mathf.Max(0f, raw - 1f);
                    bool moved = PushBelt(it.t, origin, Front);
                    Carry = 0f; // used up by a belt's Take; dropped if the next piece is a splitter or crossing
                    if (moved) { Destroy(it.vis); items.RemoveAt(0); i--; continue; }
                    blocked = true;
                    if (!MachineWarned && stalled > 1.5f && FeedsMachine) { MachineWarned = true; EngineCore.I?.Flash?.Invoke("BELTS CAN'T FEED MACHINES: PUT AN INSERTER BETWEEN", new Color(1f, 0.75f, 0.3f)); Telemetry.Log("hint_inserter"); }
                }
                Place(it);
            }
            stalled = blocked ? stalled + dt : 0;
            int cs = CornerSide;
            corner.gameObject.SetActive(cs > 0);
            if (cs > 0) corner.localPosition = new Vector3(cs == 1 ? 0.3f : -0.3f, 0, 0);
        }

        void Place(Item it)
        {
            var f = Grid.Dirs[dir];
            var fw = new Vector3(f.x, 0, f.y);
            Vector3 p;
            if (it.fromSide != 0 && it.pos < 0.5f)
            {
                var s = Grid.Dirs[(dir + it.fromSide) % 4];
                var sw = new Vector3(s.x, 0, s.y);
                p = Vector3.Lerp(sw * 0.5f, Vector3.zero, it.pos * 2f);
            }
            else p = fw * (it.pos - 0.5f);
            it.vis.transform.position = Grid.ToWorld(origin) + p + Vector3.up * 0.28f;
        }

        public OreType TakeFront()
        {
            var it = items[0];
            items.RemoveAt(0);
            Destroy(it.vis);
            return it.t;
        }

        public override List<OreType> Drain()
        {
            var l = new List<OreType>();
            foreach (var it in items) { l.Add(it.t); if (it.vis) Destroy(it.vis); }
            items.Clear();
            return l;
        }

        public override void OnWreck() => Drain();
        void OnDestroy() { foreach (var it in items) if (it.vis) Destroy(it.vis); }
    }

    // Factorio-style splitter, 2 tiles wide. Items from either input alternate between the two outputs.
    // Set a filter (click): that ore goes out the left side, everything else out the right.
    public class Splitter : Building
    {
        readonly Queue<OreType> buf = new Queue<OreType>();
        public int filter = -1; // -1 none, else index into Ore.All
        int next;
        Renderer flag;

        Vector2Int Right => Grid.Dirs[(dir + 1) % 4];
        Vector2Int LeftOut => origin + Grid.Dirs[dir];
        Vector2Int RightOut => origin + Right + Grid.Dirs[dir];

        public static Splitter Make(Vector2Int t, int dir)
        {
            var root = new GameObject("Splitter");
            var s = root.AddComponent<Splitter>();
            s.kind = BKind.Splitter; s.origin = t; s.dir = dir;
            var r = Grid.Dirs[(dir + 1) % 4];
            s.foot = new[] { t, t + r };
            root.transform.position = Grid.ToWorld(t) + new Vector3(r.x, 0, r.y) * 0.5f;
            root.transform.rotation = Grid.Rot(dir);
            Prim.Box("Track", root.transform, new Vector3(1.9f, 0.12f, 1f), Vector3.zero, new Color(0.2f, 0.42f, 0.46f), false);
            Prim.Box("Body", root.transform, new Vector3(1.9f, 0.5f, 0.35f), Vector3.zero, new Color(0.45f, 0.4f, 0.3f));
            s.flag = Prim.Box("Filter", root.transform, new Vector3(0.36f, 0.2f, 0.36f), new Vector3(-0.5f, 0.5f, 0), Color.white, false).GetComponent<Renderer>();
            s.Refresh();
            Grid.Register(s);
            return s;
        }

        public string FilterName => filter < 0 ? "no filter (alternates)" : Ore.Name(Ore.All[filter]) + " left, rest right";
        public override bool OutputsTo(Vector2Int t) => t == LeftOut || t == RightOut;

        public override bool CanTake(OreType t, Vector2Int from)
        {
            var back = -Grid.Dirs[dir];
            return buf.Count < 2 && (from == origin + back || from == origin + Right + back);
        }

        public override void Take(OreType t, Vector2Int from) => buf.Enqueue(t);

        public override void Tick(float dt)
        {
            if (buf.Count == 0) return;
            var t = buf.Peek();
            bool ok;
            if (filter >= 0)
                ok = Ore.All[filter] == t ? PushBelt(t, origin, LeftOut) : PushBelt(t, origin + Right, RightOut);
            else
            {
                ok = next == 0 ? PushBelt(t, origin, LeftOut) || PushBelt(t, origin + Right, RightOut)
                               : PushBelt(t, origin + Right, RightOut) || PushBelt(t, origin, LeftOut);
                if (ok) next ^= 1;
            }
            if (ok) buf.Dequeue();
        }

        public override void Click() { filter = filter >= Ore.All.Length - 1 ? -1 : filter + 1; Refresh(); }

        void Refresh()
        {
            if (flag) flag.sharedMaterial = Prim.Mat(filter < 0 ? new Color(0.5f, 0.5f, 0.5f) : Ore.Color(Ore.All[filter]));
        }

        public override List<OreType> Drain() { var l = new List<OreType>(buf); buf.Clear(); return l; }
        public override void OnWreck() => buf.Clear();
    }

    // Base for machines that take items in and work on them.
    public abstract class Machine : Building
    {
        protected Material glowMat;

        protected void Body(string name, Color c, float h)
        {
            var root = transform;
            Prim.Box(name, root, new Vector3(0.94f, h, 0.94f), Vector3.zero, c);
            Prim.Box("Out", root, new Vector3(0.4f, 0.25f, 0.12f), new Vector3(0, 0.1f, 0.47f), new Color(1f, 0.42f, 0.1f), false);
            var g = Prim.Box("Window", root, new Vector3(0.5f, 0.25f, 0.04f), new Vector3(0, h * 0.5f, -0.48f), Color.black, false);
            glowMat = Prim.Emissive(new Color(0.1f, 0.05f, 0.02f));
            g.GetComponent<Renderer>().sharedMaterial = glowMat;
        }

        protected void Glow(bool on, Color c) => glowMat.SetColor("_EmissionColor", on ? c * 2f : Color.black);
    }

    // Raw ore in from any side but the front, processed ore out of the front.
    public class Smelter : Machine
    {
        readonly Queue<OreType> input = new Queue<OreType>();
        OreType? output;
        float t;

        public static Smelter Make(Vector2Int tile, int dir)
        {
            var root = new GameObject("Smelter");
            root.transform.position = Grid.ToWorld(tile);
            root.transform.rotation = Grid.Rot(dir);
            var s = root.AddComponent<Smelter>();
            s.kind = BKind.Smelter; s.origin = tile; s.dir = dir;
            s.Body("Furnace", new Color(0.35f, 0.25f, 0.22f), 1.1f);
            Grid.Register(s);
            return s;
        }

        public override bool OutputsTo(Vector2Int to) => to == Front;
        public override bool CanTake(OreType ore, Vector2Int from) => Ore.Raw(ore) && from != Front && input.Count < 2;
        public override bool AltInfo(out string name, out int n, out int cap) { name = "ore"; n = input.Count; cap = 2; return true; }
        public override int RawState { get { int b = BaseState; return b > 0 ? b : output != null ? 5 : input.Count == 0 ? 4 : 0; } }
        public override void Take(OreType ore, Vector2Int from) => input.Enqueue(ore);

        public override void Tick(float dt)
        {
            if (output != null && PushBelt(output.Value, origin, Front)) output = null;
            bool working = output == null && input.Count > 0;
            if (working)
            {
                t += dt;
                if (t >= Tune.SmeltTime) { t = 0; output = Ore.Process(input.Dequeue()); }
            }
            Glow(working, new Color(1f, 0.4f, 0.08f));
        }

        public override List<OreType> Drain()
        {
            var l = new List<OreType>(input); input.Clear();
            if (output != null) { l.Add(output.Value); output = null; }
            return l;
        }
        public override void OnWreck() { input.Clear(); output = null; }
    }

    // Processed ore in, one-use catalysts out. The engineer collects them by hand.
    // v6.4 charge forge (late tech): 1 lens + 2 cut aurite make one charge, slowly. The one way to earn charges on purpose.
    public class Forge : Machine
    {
        int stock, lens, cut;
        public int Catalysts => stock;
        float t;
        readonly List<GameObject> shown = new List<GameObject>();

        public static Forge Make(Vector2Int tile, int dir)
        {
            var root = new GameObject("Forge");
            root.transform.position = Grid.ToWorld(tile);
            root.transform.rotation = Grid.Rot(dir);
            var f = root.AddComponent<Forge>();
            f.kind = BKind.Forge; f.origin = tile; f.dir = dir;
            f.Body("Forge", new Color(0.3f, 0.22f, 0.4f), 1.3f);
            Grid.Register(f);
            return f;
        }

        public override bool CanTake(OreType ore, Vector2Int from) => stock < 3 && ((ore == OreType.Lens && lens < 1) || (ore == OreType.AuriteCut && cut < 2));
        public override bool AltInfo(out string name, out int n, out int cap) { name = "charges"; n = stock; cap = 3; return true; }
        public override int RawState { get { int b = BaseState; return b > 0 ? b : stock >= 3 ? 5 : lens < 1 || cut < 2 ? 4 : 0; } }
        public override void Take(OreType ore, Vector2Int from) { if (ore == OreType.Lens) lens++; else cut++; }
        public float Progress => t / Tune.ForgeTime;
        public string Info => $"Charge forge: lens {lens}/1, cut aurite {cut}/2   {Mathf.RoundToInt(Progress * 100)}%   charges waiting {stock}";

        public override void Tick(float dt)
        {
            bool working = lens >= 1 && cut >= 2 && stock < 3;
            if (working)
            {
                t += dt;
                if (t >= Tune.ForgeTime) { t = 0; lens = 0; cut = 0; stock++; Show(); }
            }
            Glow(working, new Color(0.7f, 0.3f, 1f));
        }

        public int Collect() { int n = stock; stock = 0; Show(); return n; }

        void Show()
        {
            foreach (var g in shown) Destroy(g);
            shown.Clear();
            for (int i = 0; i < stock; i++)
                shown.Add(Prim.Shape(PrimitiveType.Sphere, "Charge", transform, Vector3.one * 0.22f, new Vector3(-0.25f + 0.25f * i, 1.45f, 0), new Color(0.75f, 0.35f, 1f)));
        }

        public override void OnWreck() { stock = 0; lens = 0; cut = 0; Show(); }
    }
    public class Drill : Building
    {
        public Deposit deposit;
        public readonly Queue<OreType> buffer = new Queue<OreType>();
        float t;
        int rr;
        Transform head;
        public int charges; GameObject orb;
        // v8: each drill clinks in its own note (a pentatonic scale, so the floor sounds musical)
        static readonly float[] Scale = { 1f, 1.125f, 1.25f, 1.5f, 1.667f, 2f, 2.25f, 2.5f };
        public float Note => Scale[Mathf.Abs(origin.x * 7 + origin.y * 13) % Scale.Length];

        // v6.4: now and then a drill turns up a charge. It waits on top of the drill until you take it (E).
        void FoundCharge()
        {
            charges++;
            if (!orb) orb = Prim.Shape(PrimitiveType.Sphere, "Charge", transform, Vector3.one * 0.45f, new Vector3(0, 0.6f + 0.7f * size.x + 0.6f, 0), new Color(0.8f, 0.35f, 1f));
            EngineCore.I?.Flash?.Invoke("A DRILL FOUND A CHARGE", new Color(0.8f, 0.45f, 1f));
            Telemetry.Log("charge_found", "source", "drill", "vein", deposit.type.ToString());
        }

        public int TakeCharges() { int n = charges; charges = 0; if (orb) Destroy(orb); orb = null; return n; }

        public override bool AltInfo(out string name, out int n, out int cap) { name = deposit ? Ore.Name(deposit.type).ToLower() : "ore"; n = buffer.Count; cap = 6; return true; }
        public override int RawState { get { int b = BaseState; return b > 0 ? b : buffer.Count >= 6 ? 5 : 0; } }
        public float Mult => (kind == BKind.BigDrill ? Tune.BigDrillMult : 1f) * Tech.DrillMult; // v7.4: crude drills mine at half speed until researched
        public float Interval => Tune.DrillInterval / (deposit.rate * Mult * deposit.OmenRate);

        public static Drill Place(Deposit d)
        {
            var root = new GameObject(d.Big ? "BigDrill" : "Drill");
            root.transform.position = d.Centre + Vector3.up * 0.5f;
            var dr = root.AddComponent<Drill>();
            dr.kind = d.Big ? BKind.BigDrill : BKind.Drill; dr.origin = d.origin; dr.size = new Vector2Int(d.size, d.size); dr.deposit = d;
            d.drill = dr;
            float s = d.size;
            Prim.Box("Frame", root.transform, new Vector3(s - 0.2f, 0.4f, s - 0.2f), Vector3.zero, new Color(0.38f, 0.4f, 0.44f));
            Prim.Box("Tower", root.transform, new Vector3(s * 0.45f, 0.7f * s, s * 0.45f), new Vector3(0, 0.4f, 0), new Color(0.45f, 0.47f, 0.5f));
            dr.head = Prim.Shape(PrimitiveType.Cylinder, "Head", root.transform, new Vector3(s * 0.3f, 0.15f, s * 0.3f), new Vector3(0, 0.4f + 0.7f * s + 0.15f, 0), Ore.Color(d.type)).transform;
            Grid.Register(dr);
            return dr;
        }

        public override void Tick(float dt)
        {
            if (buffer.Count < 6)
            {
                head.Rotate(0, 360f * dt * Mult, 0);
                t += dt;
                if (t >= Interval) { t = 0; int n = Surges.Strike(this); for (int i = 0; i < n; i++) buffer.Enqueue(deposit.type); if (Random.value < Tune.ChargeDrillOdds) FoundCharge(); } // v8: every output is a strike
            }
            // v6.6: ore stays in the drill's buffer. Take it by hand or put an inserter on it.
        }

        // Round-robin over the tiles around the footprint.
        void Output()
        {
            int n = size.x, total = 4 * n;
            for (int k = 0; k < total; k++)
            {
                int i = (rr + k) % total, side = i / n, j = i % n;
                Vector2Int inside, step;
                switch (side)
                {
                    case 0: inside = origin + new Vector2Int(j, n - 1); step = Vector2Int.up; break;
                    case 1: inside = origin + new Vector2Int(n - 1, j); step = Vector2Int.right; break;
                    case 2: inside = origin + new Vector2Int(j, 0); step = Vector2Int.down; break;
                    default: inside = origin + new Vector2Int(0, j); step = Vector2Int.left; break;
                }
                if (PushBelt(buffer.Peek(), inside, inside + step)) { buffer.Dequeue(); rr = i + 1; return; }
            }
        }

        public override List<OreType> Drain() { var l = new List<OreType>(buffer); buffer.Clear(); return l; }
        public override void OnWreck() { buffer.Clear(); TakeCharges(); }
    }
}
