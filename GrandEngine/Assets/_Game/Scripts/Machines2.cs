using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // v6.2 machines around the engine: the stoking rack (your hand of cards during a burn),
    // the combo arm (a slow helper you fire with Q), the belt crossing and the inserter.

    // Engine zone helpers. The engine covers tiles -3..3; ring 4 touches it, ring 5 is one tile out.
    public static class Zone
    {
        public static int Ring(Vector2Int t) => Mathf.Max(Mathf.Abs(t.x), Mathf.Abs(t.y));
        static int T => EngineCore.R + 1; // the ring of tiles touching the engine
        public static bool NearEngine(Vector2Int t) => Ring(t) >= T && Ring(t) <= T + 1;
        // Arm slots: touching an engine side, not a corner.
        public static bool ArmSlot(Vector2Int t) => Ring(t) == T && !(Mathf.Abs(t.x) == T && Mathf.Abs(t.y) == T);
        public static int FacingEngine(Vector2Int t) => t.y == T ? 2 : t.y == -T ? 0 : t.x == T ? 3 : 1;
    }

    // Stoking rack: belts (or inserters) fill it; during a burn its items are cards in your hand.
    public class Rack : Building
    {
        public static readonly List<Rack> All = new List<Rack>();
        public readonly List<OreType> items = new List<OreType>();
        readonly List<GameObject> vis = new List<GameObject>();
        Transform root;

        public static Rack Make(Vector2Int tile)
        {
            var go = new GameObject("StokingRack");
            go.transform.position = Grid.ToWorld(tile);
            var r = go.AddComponent<Rack>();
            r.kind = BKind.Rack; r.origin = tile; r.dir = 0; r.root = go.transform;
            Prim.Box("Shelf", go.transform, new Vector3(0.94f, 0.35f, 0.94f), new Vector3(0, 0.05f, 0), new Color(0.42f, 0.3f, 0.2f));
            Prim.Box("Lip", go.transform, new Vector3(0.94f, 0.12f, 0.08f), new Vector3(0, 0.28f, 0.44f), new Color(0.91f, 0.54f, 0.11f), false);
            Prim.Box("Lip", go.transform, new Vector3(0.94f, 0.12f, 0.08f), new Vector3(0, 0.28f, -0.44f), new Color(0.91f, 0.54f, 0.11f), false);
            Grid.Register(r);
            All.Add(r);
            return r;
        }

        public override bool CanRotate => false;
        public override bool CanTake(OreType t, Vector2Int from) => !Ore.Part(t) && items.Count < Tune.RackSlots;
        public override void Take(OreType t, Vector2Int from) { items.Add(t); Refresh(); }

        public OreType TakeAt(int i) { var t = items[i]; items.RemoveAt(i); Refresh(); return t; }

        void Refresh()
        {
            foreach (var g in vis) Destroy(g);
            vis.Clear();
            for (int i = 0; i < items.Count; i++)
            {
                var g = Prim.Shape(PrimitiveType.Cube, "RackItem", root, Vector3.one * 0.18f, new Vector3(-0.3f + (i % 4) * 0.2f, 0.33f, i < 4 ? 0.15f : -0.15f), Ore.Color(items[i]));
                vis.Add(g);
            }
        }

        public override List<OreType> Drain() { var l = new List<OreType>(items); items.Clear(); Refresh(); return l; }
        public override void OnWreck() => Drain();
        void OnDestroy() => All.Remove(this);
    }

    // Combo arm: sits against an engine side. It catches belt items that keep a known 3-item combo possible
    // (slowly: one every few seconds) and passes everything else into the engine as plain fuel. Q fires a loaded arm.
    public class ComboArm : Building
    {
        public static readonly List<ComboArm> All = new List<ComboArm>();
        public readonly List<OreType> held = new List<OreType>();
        float lastCatch = -99f;
        readonly List<GameObject> vis = new List<GameObject>();
        Material lamp;
        Transform swing;

        public bool Ready => held.Count == 3 && Combo.Find(held, 3, true, true) != null;
        public ComboDef Loaded => held.Count == 3 ? Combo.Find(held, 3, true, true) : null;

        public static ComboArm Make(Vector2Int tile)
        {
            int dir = Zone.FacingEngine(tile);
            var go = new GameObject("ComboArm");
            go.transform.position = Grid.ToWorld(tile);
            go.transform.rotation = Grid.Rot(dir);
            var a = go.AddComponent<ComboArm>();
            a.kind = BKind.Arm; a.origin = tile; a.dir = dir;
            Prim.Box("Base", go.transform, new Vector3(0.9f, 0.4f, 0.9f), Vector3.zero, new Color(0.3f, 0.32f, 0.36f));
            a.swing = new GameObject("Swing").transform;
            a.swing.SetParent(go.transform, false);
            a.swing.localPosition = new Vector3(0, 0.45f, 0);
            Prim.Box("Boom", a.swing, new Vector3(0.18f, 0.18f, 0.9f), new Vector3(0, 0.15f, 0.3f), new Color(0.91f, 0.54f, 0.11f), false);
            var l = Prim.Box("Lamp", go.transform, new Vector3(0.25f, 0.12f, 0.25f), new Vector3(0, 0.25f, -0.3f), Color.black, false);
            a.lamp = Prim.Emissive(new Color(0.1f, 0.1f, 0.1f));
            l.GetComponent<Renderer>().sharedMaterial = a.lamp;
            Grid.Register(a);
            All.Add(a);
            return a;
        }

        public override bool CanRotate => false;
        bool Useful(OreType t)
        {
            if (Ore.Part(t) || held.Count >= 3 || Sim.Time - lastCatch < Tune.ArmCatchTime / Tech.ArmMult) return false;
            held.Add(t);
            bool ok = Combo.CanComplete(held);
            held.RemoveAt(held.Count - 1);
            return ok;
        }

        public override bool CanTake(OreType t, Vector2Int from)
        {
            if (from == Front) return false;
            var e = EngineCore.I;
            return Useful(t) || (e && e.BeltRoom);
        }

        public override void Take(OreType t, Vector2Int from)
        {
            if (Useful(t)) { held.Add(t); lastCatch = Sim.Time; Refresh(); } // sim time (rebuild day 1)
            else EngineCore.I.AddFuel(t);
        }

        public static ComboArm NextReady() { foreach (var a in All) if (!a.wrecked && a.Ready) return a; return null; }

        public List<OreType> Unload() { var l = new List<OreType>(held); held.Clear(); lastCatch = Sim.Time; Refresh(); swingKick = 1f; return l; }
        float swingKick;

        void Refresh()
        {
            foreach (var g in vis) Destroy(g);
            vis.Clear();
            for (int i = 0; i < held.Count; i++)
                vis.Add(Prim.Shape(PrimitiveType.Cube, "ArmItem", transform, Vector3.one * 0.2f, new Vector3(-0.25f + i * 0.25f, 0.3f, -0.05f), Ore.Color(held[i])));
        }

        public override void Tick(float dt)
        {
            swingKick = Mathf.MoveTowards(swingKick, 0, dt * 2f);
            swing.localRotation = Quaternion.Euler(-35f * swingKick, 0, 0);
            bool rdy = Ready;
            lamp.SetColor("_EmissionColor", rdy ? new Color(0.3f, 1f, 0.45f) * (1.5f + Mathf.Sin(Time.time * 8f)) : held.Count > 0 ? new Color(1f, 0.6f, 0.2f) * 0.8f : Color.black);
        }

        public override List<OreType> Drain() { var l = new List<OreType>(held); held.Clear(); Refresh(); return l; }
        public override void OnWreck() => Drain();
        void OnDestroy() => All.Remove(this);
    }

    // v7.1 chest: storage for the hand stage and for building a bus. Inserters put in and take out; E stores what you carry.
    public class Chest : Building
    {
        public static readonly List<Chest> All = new List<Chest>();
        public const int Cap = 400;
        public override bool AltInfo(out string name, out int n, out int cap) { name = "chest"; n = items.Count; cap = Cap; return true; }
        public readonly List<OreType> items = new List<OreType>();
        readonly List<GameObject> vis = new List<GameObject>();

        public static Chest Make(Vector2Int tile)
        {
            var go = new GameObject("Chest");
            go.transform.position = Grid.ToWorld(tile);
            var c = go.AddComponent<Chest>();
            c.kind = BKind.Chest; c.origin = tile; c.dir = 0;
            Prim.Box("Box", go.transform, new Vector3(0.86f, 0.6f, 0.86f), new Vector3(0, 0.3f, 0), new Color(0.45f, 0.32f, 0.2f));
            Prim.Box("Band", go.transform, new Vector3(0.9f, 0.08f, 0.9f), new Vector3(0, 0.45f, 0), new Color(0.35f, 0.36f, 0.4f), false);
            Grid.Register(c);
            All.Add(c);
            return c;
        }

        public override bool CanRotate => false;
        // v7.2: a filter (none lit = anything) and a limit, set in the chest window
        public readonly bool[] Filter = new bool[Ore.All.Length];
        public int Limit = Cap;
        public bool Filtered { get { foreach (var f in Filter) if (f) return true; return false; } }
        public bool Accepts(OreType t) => items.Count < Limit && (!Filtered || Filter[(int)t]);
        public override bool CanTake(OreType t, Vector2Int from) => Accepts(t);
        public override void Take(OreType t, Vector2Int from) { items.Add(t); Refresh(); }
        public OreType TakeAt(int i) { var t = items[i]; items.RemoveAt(i); Refresh(); return t; }
        public int CountOf(OreType t) { int n = 0; foreach (var x in items) if (x == t) n++; return n; }

        // the top shows up to 4 of the kinds inside
        void Refresh()
        {
            foreach (var g in vis) Destroy(g);
            vis.Clear();
            var kinds = new List<OreType>();
            foreach (var x in items) if (!kinds.Contains(x)) { kinds.Add(x); if (kinds.Count == 4) break; }
            for (int i = 0; i < kinds.Count; i++)
                vis.Add(Prim.Shape(PrimitiveType.Cube, "ChestItem", transform, Vector3.one * 0.2f, new Vector3(-0.2f + (i % 2) * 0.4f, 0.62f, i < 2 ? 0.2f : -0.2f), Ore.Color(kinds[i])));
        }

        public override List<OreType> Drain() { var l = new List<OreType>(items); items.Clear(); Refresh(); return l; }
        public override void OnWreck() { }
        void OnDestroy() => All.Remove(this);
    }

    // Belt crossing: two belts cross here; each item carries straight on. Made by drawing a belt across another.
    public class Crossing : Building
    {
        class Lane { public OreType t; public float p; public int outDir; public GameObject vis; public bool busy; }
        readonly Lane[] lanes = { new Lane(), new Lane() }; // 0: north-south, 1: east-west

        public static Crossing Make(Vector2Int tile)
        {
            var go = new GameObject("BeltCrossing");
            go.transform.position = Grid.ToWorld(tile);
            var c = go.AddComponent<Crossing>();
            c.kind = BKind.Belt; c.origin = tile;
            Prim.Box("TrackNS", go.transform, new Vector3(0.6f, 0.1f, 1f), Vector3.zero, new Color(0.2f, 0.42f, 0.46f), false);
            Prim.Box("TrackEW", go.transform, new Vector3(1f, 0.16f, 0.6f), Vector3.zero, new Color(0.16f, 0.34f, 0.38f), false);
            Prim.Box("Hub", go.transform, new Vector3(0.3f, 0.2f, 0.3f), Vector3.zero, new Color(1f, 0.85f, 0.3f), false);
            Grid.Register(c);
            return c;
        }

        public override bool CanRotate => false;

        static int DirOf(Vector2Int d) => System.Array.IndexOf(Grid.Dirs, d);

        public override bool OutputsTo(Vector2Int t)
        {
            var d = t - origin;
            int i = DirOf(d);
            if (i < 0) return false;
            var src = Grid.At(origin - d);
            if (src == null || src == this) return false;
            if (src is Crossing) return true;
            return src.OutputsTo(origin);
        }

        public override bool CanTake(OreType t, Vector2Int from)
        {
            int i = DirOf(origin - from);
            if (i < 0) return false;
            return !lanes[i % 2].busy;
        }

        public override void Take(OreType t, Vector2Int from)
        {
            int i = DirOf(origin - from);
            var l = lanes[i % 2];
            l.busy = true; l.t = t; l.p = 0; l.outDir = i;
            l.vis = ItemVis(t, null);
            Place(l);
        }

        void Place(Lane l)
        {
            var d = Grid.Dirs[l.outDir];
            l.vis.transform.position = Grid.ToWorld(origin) + new Vector3(d.x, 0, d.y) * (l.p - 0.5f) + Vector3.up * (l.outDir % 2 == 1 ? 0.34f : 0.26f);
        }

        // Traffic: the middle of the crossing fits one item. An item waits at the edge (Hold) while the
        // other lane's item is in the middle; when both arrive together they take turns.
        const float Hold = 0.3f, Clear = 0.72f;
        int turn;
        static bool InMiddle(Lane l) => l.busy && l.p > Hold && l.p < Clear;

        public override void Tick(float dt)
        {
            for (int k = 0; k < 2; k++)
            {
                int i = (turn + k) % 2;
                var l = lanes[i]; var other = lanes[1 - i];
                if (!l.busy) continue;
                float next = Mathf.Min(1f, l.p + Tune.BeltSpeed * 0.8f * Omens.BeltMult * Tech.BeltMult * dt);
                if (l.p <= Hold && next > Hold && InMiddle(other)) { l.p = Hold; Place(l); continue; } // wait for the gap
                if (l.p <= Hold && next > Hold) turn = 1 - i; // we went first; the other lane goes first next time
                l.p = next;
                if (l.p >= 1f && PushBelt(l.t, origin, origin + Grid.Dirs[l.outDir])) { Destroy(l.vis); l.busy = false; continue; }
                Place(l);
            }
        }

        public override List<OreType> Drain()
        {
            var r = new List<OreType>();
            foreach (var l in lanes) if (l.busy) { r.Add(l.t); Destroy(l.vis); l.busy = false; }
            return r;
        }
        public override void OnWreck() => Drain();
        void OnDestroy() { foreach (var l in lanes) if (l.vis) Destroy(l.vis); }
    }

    // Inserter: grabs one item from the belt (or rack) behind it and drops it into whatever is in front.
    // Lets one belt run past several racks and arms without ending at each one.
    public class Inserter : Building
    {
        OreType? hand;
        float t;
        Transform boom;
        GameObject handVis;

        public static Inserter Make(Vector2Int tile, int dir)
        {
            var go = new GameObject("Inserter");
            go.transform.position = Grid.ToWorld(tile);
            go.transform.rotation = Grid.Rot(dir);
            var s = go.AddComponent<Inserter>();
            s.kind = BKind.Inserter; s.origin = tile; s.dir = dir;
            Prim.Box("Base", go.transform, new Vector3(0.6f, 0.2f, 0.6f), Vector3.zero, new Color(0.3f, 0.3f, 0.33f));
            s.boom = new GameObject("Boom").transform;
            s.boom.SetParent(go.transform, false);
            s.boom.localPosition = new Vector3(0, 0.3f, 0);
            Prim.Box("Arm", s.boom, new Vector3(0.12f, 0.12f, 0.7f), new Vector3(0, 0, 0.3f), new Color(0.95f, 0.8f, 0.2f), false);
            Grid.Register(s);
            return s;
        }

        Vector2Int Back => origin - Grid.Dirs[dir];
        static string Short(Building b) => b == null ? "ground" : b is EngineCore ? "tray" : b is BeltTile ? "belt" : b is Chest ? "chest" : b is Drill ? "drill" : b.kind.ToString().ToLower();
        public override string AltRoute => (hand != null ? Ore.Name(hand.Value).ToLower() : Short(Grid.At(Back))) + " \u2192 " + Short(Grid.At(Front));
        public override int RawState { get { int b = BaseState; return b > 0 ? b : hand == null ? 4 : 0; } }
        public override bool CanRotate => true;
        public override bool OutputsTo(Vector2Int to) => to == Front;

        // v7.2 filter inserter: lit kinds only (none lit = anything). A coloured tag shows the first one.
        public readonly bool[] Filter = new bool[Ore.All.Length];
        public bool Filtered { get { foreach (var f in Filter) if (f) return true; return false; } }
        bool Pass(OreType x) => !Filtered || Filter[(int)x];
        GameObject filterTag;
        public void SetFilter(OreType x, bool on)
        {
            if (Filter[(int)x] == on) return;
            Filter[(int)x] = on;
            if (filterTag) Destroy(filterTag);
            for (int i = 0; i < Filter.Length; i++) if (Filter[i]) { filterTag = Prim.Box("FilterTag", transform, new Vector3(0.36f, 0.1f, 0.36f), new Vector3(0, 0.25f, 0), Ore.Color((OreType)i), false); break; }
        }

        public override void Tick(float dt)
        {
            var front = Grid.At(Front);
            if (hand == null)
            {
                boom.localRotation = Quaternion.Slerp(boom.localRotation, Quaternion.Euler(0, 180, 0), 1f - Mathf.Exp(-10f * dt));
                t += dt;
                if (t < Tune.InserterTime / Tech.InserterMult * 0.5f || front == null || front.wrecked) return;
                var back = Grid.At(Back);
                if (back is BeltTile b && !b.wrecked && b.items.Count > 0)
                {
                    // take the item furthest along that the front can accept
                    for (int i = 0; i < b.items.Count; i++)
                    {
                        var it = b.items[i];
                        if (!Pass(it.t) || !front.CanTake(it.t, origin)) continue;
                        hand = it.t; b.items.RemoveAt(i); Destroy(it.vis); break;
                    }
                }
                else if (back is Rack r && !r.wrecked)
                {
                    for (int i = 0; i < r.items.Count; i++) if (Pass(r.items[i]) && front.CanTake(r.items[i], origin)) { hand = r.TakeAt(i); break; }
                }
                else if (back is Drill d && !d.wrecked && d.buffer.Count > 0 && Pass(d.buffer.Peek()) && front.CanTake(d.buffer.Peek(), origin)) hand = d.buffer.Dequeue();
                else if (back is Chest ch && !ch.wrecked)
                {
                    for (int i = 0; i < ch.items.Count; i++) if (Pass(ch.items[i]) && front.CanTake(ch.items[i], origin)) { hand = ch.TakeAt(i); break; }
                }
                else if (back is Lab lb && !lb.wrecked && front is Lab)
                {
                    // v7.5: lab to lab only (an inserter never empties a lab onto a belt), like Factorio
                    for (int i = 0; i < lb.items.Count; i++) if (Pass(lb.items[i]) && front.CanTake(lb.items[i], origin)) { hand = lb.TakeAt(i); break; }
                }
                else if (back is EngineCore ec && ec.output.Count > 0 && ec.OutputOpen(origin))
                {
                    // P2 bar shelf: only from the zone of the shelf tile it faces away from
                    int zone = -1; var zs = Layout.TraysOn && Layout.ShelfPick(origin, out zone) && zone >= 0 ? ec.ShelfZones() : null;
                    for (int i = 0; i < ec.output.Count; i++) if ((zs == null || zs[i] == zone) && Pass(ec.output[i]) && front.CanTake(ec.output[i], origin)) { hand = ec.output[i]; ec.output.RemoveAt(i); break; }
                }
                if (hand != null) { t = 0; handVis = ItemVis(hand.Value, boom); handVis.transform.localPosition = new Vector3(0, 0.12f, 0.6f); handVis.transform.localScale = Vector3.one * 0.25f; }
            }
            else
            {
                boom.localRotation = Quaternion.Slerp(boom.localRotation, Quaternion.identity, 1f - Mathf.Exp(-10f * dt));
                t += dt;
                if (t >= Tune.InserterTime / Tech.InserterMult * 0.5f && Push(hand.Value, origin, Front)) { hand = null; t = 0; if (handVis) Destroy(handVis); }
            }
        }

        public override List<OreType> Drain() { var l = new List<OreType>(); if (hand != null) l.Add(hand.Value); hand = null; if (handVis) Destroy(handVis); return l; }
        public override void OnWreck() => Drain();
    }
}
