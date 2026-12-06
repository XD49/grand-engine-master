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
    // Rebuild day 2: sim data only; RackView draws it. Every change bumps Version.
    public class Rack : Building
    {
        public static readonly List<Rack> All = new List<Rack>();
        public readonly List<OreType> items = new List<OreType>();
        public int Version { get; private set; }

        public static Rack Make(Vector2Int tile)
        {
            var r = new Rack { kind = BKind.Rack, origin = tile, dir = 0 };
            Grid.Register(r);
            All.Add(r);
            Views.Spawn<RackView>(r, "StokingRack", Grid.ToWorld(tile));
            return r;
        }

        public override bool CanRotate => false;
        public override bool CanTake(OreType t, Vector2Int from) => !Ore.Part(t) && items.Count < Tune.RackSlots;
        public override void Take(OreType t, Vector2Int from) { items.Add(t); Version++; Touch(); }

        public OreType TakeAt(int i) { var t = items[i]; items.RemoveAt(i); Version++; Touch(); return t; }

        public override List<OreType> Drain() { var l = new List<OreType>(items); items.Clear(); Version++; return l; }
        public override void OnWreck() => Drain();
        protected internal override void Removed() => All.Remove(this);
    }

    // Combo arm: sits against an engine side. It catches belt items that keep a known 3-item combo possible
    // (slowly: one every few seconds) and passes everything else into the engine as plain fuel. Q fires a loaded arm.
    public class ComboArm : Building
    {
        public static readonly List<ComboArm> All = new List<ComboArm>();
        public readonly List<OreType> held = new List<OreType>();
        float lastCatch = -99f;
        // rebuild days 4-6: sim data only; ComboArmView draws the base, the boom (it swings on every unload), the lamp and the held items
        public int Version { get; private set; }
        public int Kicks { get; private set; }

        public bool Ready => held.Count == 3 && Combo.Find(held, 3, true, true) != null;
        public ComboDef Loaded => held.Count == 3 ? Combo.Find(held, 3, true, true) : null;

        public static ComboArm Make(Vector2Int tile)
        {
            int dir = Zone.FacingEngine(tile);
            var a = new ComboArm { kind = BKind.Arm, origin = tile, dir = dir };
            Grid.Register(a);
            All.Add(a);
            Views.Spawn<ComboArmView>(a, "ComboArm", Grid.ToWorld(tile), Grid.Rot(dir));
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
            if (Useful(t)) { held.Add(t); lastCatch = Sim.Time; Version++; } // sim time (rebuild day 1)
            else EngineCore.I.AddFuel(t);
            Touch();
        }

        public static ComboArm NextReady() { foreach (var a in All) if (!a.wrecked && a.Ready) return a; return null; }

        public List<OreType> Unload() { var l = new List<OreType>(held); held.Clear(); lastCatch = Sim.Time; Version++; Kicks++; Touch(); return l; }

        public override List<OreType> Drain() { var l = new List<OreType>(held); held.Clear(); Version++; return l; }
        public override void OnWreck() => Drain();
        protected internal override void Removed() => All.Remove(this);
    }

    // v7.1 chest: storage for the hand stage and for building a bus. Inserters put in and take out; E stores what you carry.
    public class Chest : Building
    {
        public static readonly List<Chest> All = new List<Chest>();
        public const int Cap = 400;
        public override bool AltInfo(out string name, out int n, out int cap) { name = "chest"; n = items.Count; cap = Cap; return true; }
        public readonly List<OreType> items = new List<OreType>();
        public int Version { get; private set; } // rebuild day 2: sim data only; ChestView draws it

        public static Chest Make(Vector2Int tile)
        {
            var c = new Chest { kind = BKind.Chest, origin = tile, dir = 0 };
            Grid.Register(c);
            All.Add(c);
            Views.Spawn<ChestView>(c, "Chest", Grid.ToWorld(tile));
            return c;
        }

        public override bool CanRotate => false;
        // v7.2: a filter (none lit = anything) and a limit, set in the chest window
        public readonly bool[] Filter = new bool[Ore.All.Length];
        int limit = Cap;
        public int Limit { get => limit; set { limit = value; Touch(); } } // day 8: a new limit can wake the inserters around
        public bool Filtered { get { foreach (var f in Filter) if (f) return true; return false; } }
        public bool Accepts(OreType t) => items.Count < Limit && (!Filtered || Filter[(int)t]);
        public override bool CanTake(OreType t, Vector2Int from) => Accepts(t);
        public override void Take(OreType t, Vector2Int from) { items.Add(t); Version++; Touch(); }
        public OreType TakeAt(int i) { var t = items[i]; items.RemoveAt(i); Version++; Touch(); return t; }
        public OreType Steal() => TakeAt(items.Count - 1); // plain-data base: host call, a raider grabs the top item (Version++ and Touch() via TakeAt)
        public int CountOf(OreType t) { int n = 0; foreach (var x in items) if (x == t) n++; return n; }

        public override List<OreType> Drain() { var l = new List<OreType>(items); items.Clear(); Version++; return l; }
        public override void OnWreck() { }
        protected internal override void Removed() => All.Remove(this);
    }

    // Belt crossing: two belts cross here; each item carries straight on. Made by drawing a belt across another.
    public class Crossing : Building
    {
        // rebuild days 4-6: sim data only; CrossingView draws the tracks and ItemDraw the two lanes' items
        public static readonly List<Crossing> All = new List<Crossing>(); // brief 7: for ItemDraw
        protected internal override void Removed() => All.Remove(this);
        class Lane { public OreType t; public float p, lp; public int outDir, lane; public bool busy; } // lp: p before the last tick (day 7 drawing); lane: the belt lane it came on (C1-3)
        readonly Lane[] lanes = { new Lane(), new Lane() }; // 0: north-south, 1: east-west

        public static Crossing Make(Vector2Int tile)
        {
            var c = new Crossing { kind = BKind.Belt, origin = tile };
            Grid.Register(c);
            All.Add(c); // brief 7: ItemDraw walks this list, not the whole grid, each frame
            Views.Spawn<CrossingView>(c, "BeltCrossing", Grid.ToWorld(tile));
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
            l.busy = true; l.t = t; l.p = 0; l.lp = 0; l.outDir = i; l.lane = BeltTile.LaneIn >= 0 ? BeltTile.LaneIn : 1;
            Touch();
        }

        // for ItemDraw: lane j's item and where it is drawn
        public bool LaneItem(int j, float alpha, out OreType t, out Vector3 at)
        {
            var l = lanes[j]; t = l.t; at = default;
            if (!l.busy) return false;
            var d = Grid.Dirs[l.outDir];
            at = Grid.ToWorld(origin) + new Vector3(d.x, 0, d.y) * (Mathf.Lerp(l.lp, l.p, alpha) - 0.5f) + Vector3.up * (l.outDir % 2 == 1 ? 0.34f : 0.26f);
            return true;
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
                l.lp = l.p;
                float next = Mathf.Min(1f, l.p + BeltTile.Speed * dt); // C1-3: the belt's lane speed knob (belt_speed x Tech.BeltMult)
                if (l.p <= Hold && next > Hold && InMiddle(other)) { l.p = Hold; continue; } // wait for the gap
                if (l.p <= Hold && next > Hold) turn = 1 - i; // we went first; the other lane goes first next time
                l.p = next;
                if (l.p >= 1f) { BeltTile.LaneIn = l.lane; bool ok = PushBelt(l.t, origin, origin + Grid.Dirs[l.outDir]); BeltTile.LaneIn = -1; if (ok) { l.busy = false; Touch(); continue; } } // on the lane it came on
            }
            // day 8: sleep when empty, or when every item sits at its exit with nowhere to go
            bool idle = true;
            foreach (var l in lanes) if (l.busy && (l.p < 1f || l.lp < 1f)) idle = false;
            if (idle) Sleep();
        }

        public override List<OreType> Drain()
        {
            var r = new List<OreType>();
            foreach (var l in lanes) if (l.busy) { r.Add(l.t); l.busy = false; }
            return r;
        }
        public override void OnWreck() => Drain();
    }

    // Inserter: grabs one item from the belt (or rack) behind it and drops it into whatever is in front.
    // Lets one belt run past several racks and arms without ending at each one.
    // Rebuild day 2: sim data only (hand, timer, filter); InserterView draws the boom, the held item and the filter tag.
    public class Inserter : Building
    {
        protected OreType? hand;
        // M1 v2 C1-4: one pick-and-drop takes Cycle seconds (the burner arm has its own)
        protected virtual float Cycle => Tune.InserterTime / Tech.InserterMult;
        // the burner arm: the coal in its hand becomes its fuel
        protected bool EatHeldCoal() { if (hand != OreType.Coal) return false; hand = null; t = 0; return true; }
        float t;
        public OreType? Hand => hand;
        public int FilterVersion { get; private set; }

        public static Inserter Make(Vector2Int tile, int dir)
        {
            var s = new Inserter { kind = BKind.Inserter, origin = tile, dir = dir };
            Grid.Register(s);
            Views.Spawn<InserterView>(s, "Inserter", Grid.ToWorld(tile), Grid.Rot(dir));
            return s;
        }

        Vector2Int Back => origin - Grid.Dirs[dir];
        static string Short(Building b) => b == null ? "ground" : b is EngineDock ? "tray" : b is BeltTile ? "belt" : b is Chest ? "chest" : b is Drill ? "drill" : b.kind.ToString().ToLower();
        public override string AltRoute => (hand != null ? Ore.Name(hand.Value).ToLower() : Short(Grid.At(Back))) + " \u2192 " + Short(Grid.At(Front));
        public override int RawState { get { int b = BaseState; return b > 0 ? b : hand == null ? 4 : 0; } }
        public override bool CanRotate => true;
        public override bool OutputsTo(Vector2Int to) => to == Front;

        // v7.2 filter inserter: lit kinds only (none lit = anything). A coloured tag shows the first one.
        public readonly bool[] Filter = new bool[Ore.All.Length];
        public bool Filtered { get { foreach (var f in Filter) if (f) return true; return false; } }
        bool Pass(OreType x) => !Filtered || Filter[(int)x];
        public void SetFilter(OreType x, bool on)
        {
            if (Filter[(int)x] == on) return;
            Filter[(int)x] = on;
            FilterVersion++;
            Touch();
        }

        [System.NonSerialized] Building pickFront; [System.NonSerialized] System.Func<OreType, bool> pickOk;
        public override void Tick(float dt)
        {
            var front = Grid.At(Front);
            if (hand == null)
            {
                t += dt;
                if (t < Cycle * 0.5f) return;
                if (front == null || front.wrecked) { Nap(front); return; }
                var back = Grid.At(Back);
                if (back is BeltTile b && !b.wrecked)
                {
                    // take the item furthest along (on that tile of the line) that the front can accept
                    int n = b.Count;
                    for (int i = 0; i < n; i++)
                    {
                        var o = b.TypeAt(i, origin); // C1-3 part 2: the lane nearest the inserter first
                        if (!Pass(o) || !front.CanTake(o, origin)) continue;
                        hand = b.TakeAt(i, origin); break;
                    }
                }
                else if (back is Rack r && !r.wrecked)
                {
                    for (int i = 0; i < r.items.Count; i++) if (Pass(r.items[i]) && front.CanTake(r.items[i], origin)) { hand = r.TakeAt(i); break; }
                }
                else if (back is Drill d && !d.wrecked && d.buffer.Count > 0 && Pass(d.buffer.Peek()) && front.CanTake(d.buffer.Peek(), origin)) hand = d.buffer.Dequeue();
                else if (back is Smelter sm && !sm.wrecked && sm.outN > 0 && Pass(sm.outType.Value) && front.CanTake(sm.outType.Value, origin)) { if (sm.TakeOne(2, out var so)) hand = so; } // M1 v2: from the output slot
                else if (back is BurnerDrill bd && !bd.wrecked && bd.outN > 0 && Pass(bd.outType.Value) && front.CanTake(bd.outType.Value, origin)) { if (bd.TakeOne(1, out var bo)) hand = bo; } // M1 v2 C1-2: its held ore
                else if (back is Chest ch && !ch.wrecked)
                {
                    for (int i = 0; i < ch.items.Count; i++) if (Pass(ch.items[i]) && front.CanTake(ch.items[i], origin)) { hand = ch.TakeAt(i); break; }
                }
                else if (back is Lab lb && !lb.wrecked && front is Lab)
                {
                    // v7.5: lab to lab only (an inserter never empties a lab onto a belt), like Factorio
                    for (int i = 0; i < lb.items.Count; i++) if (Pass(lb.items[i]) && front.CanTake(lb.items[i], origin)) { hand = lb.TakeAt(i); break; }
                }
                else if (back is EngineDock dock && dock.Count > 0)
                {
                    // day 9: through the engine dock (P2 bar shelf: only from the zone of the shelf tile it faces away from)
                    // brief 7 GC: a lambda over the local `front` made C# allocate a closure at the top of every Tick, even when this
                    // branch never ran; the test now lives in a field-backed delegate made once per inserter
                    pickFront = front;
                    pickOk ??= o => Pass(o) && pickFront.CanTake(o, origin);
                    bool got = dock.PickFor(origin, pickOk, out var bar);
                    pickFront = null;
                    if (got) hand = bar;
                }
                if (hand != null) t = 0; else Nap(front);
            }
            else
            {
                t += dt;
                if (t >= Cycle * 0.5f) { if (Push(hand.Value, origin, Front)) { hand = null; t = 0; } else Nap(front); }
            }
        }

        // day 8: nothing to pick or nowhere to put it: sleep until the back or the front changes. Not beside the engine (its
        // trays and shelf change with every burn) or feeding a combo arm (what it catches changes with time).
        void Nap(Building front)
        {
            var back = Grid.At(Back);
            if (front is EngineDock || back is EngineDock || front is ComboArm) return;
            Sleep();
        }

        public override List<OreType> Drain() { var l = new List<OreType>(); if (hand != null) l.Add(hand.Value); hand = null; return l; }
        public override void OnWreck() => Drain();
    }
}
