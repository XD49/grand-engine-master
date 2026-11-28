using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // A 2x2 ore deposit with a finite amount. Starter veins are small and run dry; big veins are far out.
    public class Deposit : MonoBehaviour
    {
        public static readonly List<Deposit> All = new List<Deposit>();
        public Vector2Int origin;
        public float richness = 1f;
        public int amount, startAmount;
        public Drill drill;
        Transform bits;

        public Vector3 Centre => new Vector3(origin.x + 0.5f, 0, origin.y + 0.5f);
        public bool Empty => amount <= 0;

        public static Deposit Make(Vector2Int origin, float richness, int amount, Transform parent)
        {
            var root = new GameObject("OreDeposit");
            root.transform.SetParent(parent, false);
            var d = root.AddComponent<Deposit>();
            d.origin = origin;
            d.richness = richness;
            d.amount = d.startAmount = amount;
            root.transform.position = d.Centre;
            float big = Mathf.Clamp01(amount / 600f);
            Prim.Box("Base", root.transform, new Vector3(2f, 0.6f, 2f), Vector3.zero, new Color(0.32f, 0.27f, 0.23f));
            d.bits = new GameObject("Bits").transform;
            d.bits.SetParent(root.transform, false);
            int n = 3 + Mathf.RoundToInt(richness * 2 + big * 6);
            for (int i = 0; i < n; i++)
            {
                var t = Ore.Roll(richness * 1.5f);
                var p = new Vector3(Random.Range(-0.75f, 0.75f), 0.6f, Random.Range(-0.75f, 0.75f));
                var b = Prim.Box("Bit", d.bits, Vector3.one * Random.Range(0.18f, 0.3f + 0.15f * big), p, Ore.Color(t), false);
                b.transform.localRotation = Random.rotation;
            }
            for (int x = 0; x < 2; x++) for (int y = 0; y < 2; y++) Grid.deposits[origin + new Vector2Int(x, y)] = d;
            All.Add(d);
            return d;
        }

        void OnDestroy() => All.Remove(this);

        // Take one ore out; false if the vein is dry.
        public bool Mine(out OreType t)
        {
            t = OreType.Iron;
            if (amount <= 0) return false;
            amount--;
            t = Ore.Roll(richness);
            bits.localScale = new Vector3(1f, Mathf.Lerp(0.2f, 1f, amount / (float)startAmount), 1f);
            if (amount <= 0) bits.gameObject.SetActive(false);
            return true;
        }

        public void Crater(float keep)
        {
            amount = Mathf.RoundToInt(amount * keep);
            if (amount <= 0) bits.gameObject.SetActive(false);
        }

        public static Deposit Nearest(Vector3 p, float range)
        {
            Deposit best = null;
            float bd = range * range;
            foreach (var d in All)
            {
                var v = d.Centre - p; v.y = 0;
                if (v.sqrMagnitude < bd) { bd = v.sqrMagnitude; best = d; }
            }
            return best;
        }
    }

    // ----- Factory buildings -----

    // One item per tile. If the next tile can't take it, the belt stops (no spills).
    public class BeltTile : Building
    {
        [System.NonSerialized] public OreType? item;
        protected float prog;
        protected GameObject vis;
        public float stalled;

        public static T Make<T>(BKind k, Vector2Int t, int dir, Color top) where T : BeltTile
        {
            var root = new GameObject(k.ToString());
            root.transform.position = Grid.ToWorld(t);
            root.transform.rotation = Grid.Rot(dir);
            var b = root.AddComponent<T>();
            b.kind = k; b.origin = t; b.dir = dir;
            Prim.Box("Track", root.transform, new Vector3(0.92f, 0.12f, 1f), Vector3.zero, new Color(0.2f, 0.42f, 0.46f), false);
            var c1 = Prim.Box("Chev", root.transform, new Vector3(0.06f, 0.03f, 0.45f), new Vector3(-0.15f, 0.12f, 0.1f), top, false);
            c1.transform.localRotation = Quaternion.Euler(0, 45, 0);
            var c2 = Prim.Box("Chev", root.transform, new Vector3(0.06f, 0.03f, 0.45f), new Vector3(0.15f, 0.12f, 0.1f), top, false);
            c2.transform.localRotation = Quaternion.Euler(0, -45, 0);
            Grid.Register(b);
            return b;
        }

        public override bool CanTake(OreType t, Vector2Int from) => item == null && from != Front;

        public override void Take(OreType t, Vector2Int from)
        {
            item = t;
            prog = from == origin - Grid.Dirs[dir] ? 0f : 0.5f; // side-loading lands mid-tile
            vis = ItemVis(t, null);
            Place();
        }

        public override void Tick(float dt)
        {
            if (item == null) { stalled = 0; return; }
            prog += Tune.BeltSpeed * Omens.BeltMult * dt;
            if (prog >= 1f)
            {
                prog = 1f;
                if (Handoff()) { Clear(); return; }
                stalled += dt;
            }
            Place();
        }

        protected virtual bool Handoff() => Push(item.Value, origin, Front);

        void Place()
        {
            if (vis == null) return;
            var d = Grid.Dirs[dir];
            vis.transform.position = Grid.ToWorld(origin) + new Vector3(d.x, 0, d.y) * (prog - 0.5f) + Vector3.up * 0.28f;
        }

        public OreType TakeOff()
        {
            var t = item.Value;
            Clear();
            return t;
        }

        protected void Clear()
        {
            item = null;
            prog = 0;
            stalled = 0;
            if (vis) Destroy(vis);
        }

        public override void OnWreck() { if (item != null) Clear(); }
        void OnDestroy() { if (vis) Destroy(vis); }
    }

    // Filter: matching items go straight on, everything else turns right. Click to change the filter.
    public class Sorter : BeltTile
    {
        public int filter; // index into Ore.All, or 6 = any processed
        Renderer flag;

        public static Sorter MakeSorter(Vector2Int t, int dir)
        {
            var s = Make<Sorter>(BKind.Sorter, t, dir, new Color(0.9f, 0.9f, 0.9f));
            var post = Prim.Box("Post", s.transform, new Vector3(0.2f, 0.7f, 0.2f), new Vector3(0.38f, 0, -0.38f), new Color(0.3f, 0.3f, 0.33f), false);
            s.flag = Prim.Box("Flag", s.transform, new Vector3(0.36f, 0.26f, 0.06f), new Vector3(0.38f, 0.7f, -0.38f), Color.white, false).GetComponent<Renderer>();
            Prim.Box("RightArrow", s.transform, new Vector3(0.35f, 0.04f, 0.08f), new Vector3(0.3f, 0.12f, 0f), new Color(1f, 0.85f, 0.3f), false);
            s.Refresh();
            return s;
        }

        public bool Matches(OreType t) => filter == 6 ? Ore.Processed(t) : Ore.All[filter] == t;
        public string FilterName => filter == 6 ? "Any processed" : Ore.Name(Ore.All[filter]);

        public override bool CanTake(OreType t, Vector2Int from) => item == null && from == origin - Grid.Dirs[dir];

        protected override bool Handoff()
        {
            var t = item.Value;
            if (Matches(t)) return Push(t, origin, Front);
            return Push(t, origin, origin + Grid.Dirs[(dir + 1) % 4]);
        }

        public override void Click() { filter = (filter + 1) % 7; Refresh(); }

        void Refresh()
        {
            if (flag) flag.sharedMaterial = Prim.Mat(filter == 6 ? new Color(1f, 0.85f, 0.3f) : Ore.Color(Ore.All[filter]));
        }
    }

    // Base for machines that take items in and work on them.
    public abstract class Machine : Building
    {
        protected Renderer glow;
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

        public override bool CanTake(OreType ore, Vector2Int from) => !Ore.Processed(ore) && from != Front && input.Count < 2;
        public override void Take(OreType ore, Vector2Int from) => input.Enqueue(ore);

        public override void Tick(float dt)
        {
            if (output != null && Push(output.Value, origin, Front)) output = null;
            bool working = output == null && input.Count > 0;
            if (working)
            {
                t += dt;
                if (t >= Tune.SmeltTime) { t = 0; output = Ore.Process(input.Dequeue()); }
            }
            Glow(working, new Color(1f, 0.4f, 0.08f));
        }
    }

    // Processed ore in, one-use catalysts out. The engineer collects them by hand.
    public class Forge : Machine
    {
        int stock, fed;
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

        public override bool CanTake(OreType ore, Vector2Int from) => Ore.Processed(ore) && fed < Tune.ForgeInput && stock < 3;
        public override void Take(OreType ore, Vector2Int from) => fed++;

        public override void Tick(float dt)
        {
            bool working = fed >= Tune.ForgeInput && stock < 3;
            if (working)
            {
                t += dt;
                if (t >= Tune.ForgeTime) { t = 0; fed = 0; stock++; Show(); }
            }
            Glow(working, new Color(0.7f, 0.3f, 1f));
        }

        public int Collect() { int n = stock; stock = 0; Show(); return n; }

        void Show()
        {
            foreach (var g in shown) Destroy(g);
            shown.Clear();
            for (int i = 0; i < stock; i++)
                shown.Add(Prim.Shape(PrimitiveType.Sphere, "Catalyst", transform, Vector3.one * 0.22f, new Vector3(-0.25f + 0.25f * i, 1.45f, 0), new Color(0.75f, 0.35f, 1f)));
        }

        public override void OnWreck() { stock = 0; fed = 0; Show(); }
    }

    // 2x2 drill on a deposit. Pushes ore onto any neighbouring belt or machine; holds a few if blocked.
    public class Drill : Building
    {
        public Deposit deposit;
        public readonly Queue<OreType> buffer = new Queue<OreType>();
        float t;
        int rr;
        Transform head;

        public bool Dry => deposit.Empty && buffer.Count == 0;

        public static Drill Place(Deposit d)
        {
            var root = new GameObject("Drill");
            root.transform.position = d.Centre + Vector3.up * 0.6f;
            var dr = root.AddComponent<Drill>();
            dr.kind = BKind.Drill; dr.origin = d.origin; dr.size = new Vector2Int(2, 2); dr.deposit = d;
            d.drill = dr;
            Prim.Box("Frame", root.transform, new Vector3(1.8f, 0.4f, 1.8f), Vector3.zero, new Color(0.38f, 0.4f, 0.44f));
            Prim.Box("Tower", root.transform, new Vector3(0.9f, 1.3f, 0.9f), new Vector3(0, 0.4f, 0), new Color(0.45f, 0.47f, 0.5f));
            dr.head = Prim.Shape(PrimitiveType.Cylinder, "Head", root.transform, new Vector3(0.6f, 0.15f, 0.6f), new Vector3(0, 1.85f, 0), new Color(1f, 0.42f, 0.1f)).transform;
            Grid.Register(dr);
            return dr;
        }

        public override void Tick(float dt)
        {
            if (buffer.Count < 6 && !deposit.Empty)
            {
                head.Rotate(0, 360f * dt, 0);
                t += dt;
                if (t >= Tune.DrillInterval && deposit.Mine(out var ore)) { t = 0; buffer.Enqueue(ore); }
            }
            if (buffer.Count > 0) Output();
        }

        // Round-robin over the 8 tiles around the 2x2 footprint.
        void Output()
        {
            for (int k = 0; k < 8; k++)
            {
                int i = (rr + k) % 8;
                Vector2Int inside, outside;
                switch (i / 2)
                {
                    case 0: inside = origin + new Vector2Int(i % 2, 1); outside = inside + Vector2Int.up; break;
                    case 1: inside = origin + new Vector2Int(1, i % 2); outside = inside + Vector2Int.right; break;
                    case 2: inside = origin + new Vector2Int(i % 2, 0); outside = inside + Vector2Int.down; break;
                    default: inside = origin + new Vector2Int(0, i % 2); outside = inside + Vector2Int.left; break;
                }
                if (Push(buffer.Peek(), inside, outside)) { buffer.Dequeue(); rr = i + 1; return; }
            }
        }

        public override void OnWreck() => buffer.Clear();
    }
}
