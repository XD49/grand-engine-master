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
        public int Version { get; protected set; } // rebuild day 2: sim data only; ChestView draws it (INV-1b: protected, the hopper bumps it on a pour)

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

    // Inserter: grabs one item from the belt (or rack) behind it and drops it into whatever is in front.
    // Lets one belt run past several racks and arms without ending at each one.
    // Rebuild day 2: sim data only (hand, timer, filter); InserterView draws the boom, the held item and the filter tag.
    public class Inserter : Building
    {
        protected internal OreType? hand; // SAVE-1 reads and sets it
        // M1 v2 C1-4: one pick-and-drop takes Cycle seconds (the burner arm has its own)
        protected virtual float Cycle => Tune.InserterTime / Tech.InserterMult / (kind == BKind.Arm ? Mathf.Max(0.1f, kFast.V) : 1f);
        static readonly KnobF kFast = new KnobF("fast_arm_speed", 2.77f); // C1-5: the fast arm (BKind.Arm)
        public float CycleS => Cycle;
        // the burner arm: the coal in its hand becomes its fuel
        protected bool EatHeldCoal() { if (hand != OreType.Coal) return false; hand = null; t = 0; return true; }
        internal float t; // SAVE-1
        public OreType? Hand => hand;
        public int FilterVersion { get; private set; }

        public static Inserter Make(Vector2Int tile, int dir)
        {
            var s = new Inserter { kind = BKind.Inserter, origin = tile, dir = dir };
            Grid.Register(s);
            Views.Spawn<InserterView>(s, "Inserter", Grid.ToWorld(tile), Grid.Rot(dir));
            return s;
        }
        // PF-7 item 1: the long arm, an Inserter of kind LongArm (reach 2, the arm's speed, heat-fed)
        public static Inserter MakeLong(Vector2Int tile, int dir)
        {
            var s = new Inserter { kind = BKind.LongArm, origin = tile, dir = dir };
            Grid.Register(s);
            Views.Spawn<InserterView>(s, "LongArm", Grid.ToWorld(tile), Grid.Rot(dir));
            return s;
        }
        // C1-5: the fast arm, an Inserter of kind Arm (Factorio's fast inserter)
        public static Inserter MakeFast(Vector2Int tile, int dir)
        {
            var s = new Inserter { kind = BKind.Arm, origin = tile, dir = dir };
            Grid.Register(s);
            Views.Spawn<InserterView>(s, "FastArm", Grid.ToWorld(tile), Grid.Rot(dir));
            return s;
        }

        // PF-7 item 1: the long arm reaches two tiles each way (Factorio's long-handed inserter); From = the tile it reaches over
        protected int Reach => kind == BKind.LongArm ? 2 : 1;
        protected Vector2Int Back => origin - Grid.Dirs[dir] * Reach;
        protected Vector2Int Far => origin + Grid.Dirs[dir] * Reach;
        Vector2Int BackFrom => Back + Grid.Dirs[dir];
        Vector2Int FarFrom => Far - Grid.Dirs[dir];
        static string Short(Building b) => b == null ? "ground" : b is EngineDock ? "tray" : b is BeltTile ? "belt" : b is Chest ? "chest" : b is Drill ? "drill" : b.kind.ToString().ToLower();
        public override string AltRoute => (hand != null ? Ore.Name(hand.Value).ToLower() : Short(Grid.At(Back))) + " \u2192 " + Short(Grid.At(Far));
        public override int RawState { get { int b = BaseState; return b > 0 ? b : hand == null ? 4 : 0; } }
        public override bool CanRotate => true;
        public override bool OutputsTo(Vector2Int to) => to == Far;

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
            var front = Grid.At(Far);
            if (hand == null)
            {
                t += dt;
                if (t < Cycle * 0.5f) return;
                if (front == null || front.wrecked) { Nap(front); return; }
                pickFront = front;
                pickOk ??= o => Pass(o) && pickFront.CanTake(o, FarFrom);
                hand = PickBack(pickOk, front);
                pickFront = null;
                if (hand != null) t = 0; else Nap(front);
            }
            else
            {
                t += dt;
                if (t >= Cycle * 0.5f) { if (Push(hand.Value, FarFrom, Far)) { hand = null; t = 0; } else Nap(front); }
            }
        }

        // PF-3: take one item that ok() accepts from whatever is behind (belt, rack, drill, smelter output, burner drill's held
        // stack, chest, lab to lab, the engine dock); null = nothing there. The burner arm also uses it to reach for its own coal.
        [System.NonSerialized] bool farNext; // PF-4 item 3: the last belt pick was from the near lane
        protected OreType? PickBack(System.Func<OreType, bool> ok, Building front)
        {
            var back = Grid.At(Back);
            if (back == null || back.wrecked) return null;
            if (back is BeltTile b)
            {
                // take the item furthest along (on that tile of the line) that ok() accepts. C1-3 part 2: the lane nearest the arm
                // first. PF-4 item 3: after a near-lane pick the far lane goes first, so a busy near lane never starves the far one
                // (the director's copper on the far lane was never picked); with only one lane holding what it wants, that lane.
                var at = BackFrom; int n = b.Count, nn = b.NearCount(at);
                for (int k = 0; k < n; k++)
                {
                    int i = farNext ? (k + nn) % n : k;
                    var o = b.TypeAt(i, at);
                    if (ok(o)) { farNext = i < nn; return b.TakeAt(i, at); }
                }
                return null;
            }
            if (back is Rack r) { for (int i = 0; i < r.items.Count; i++) if (ok(r.items[i])) return r.TakeAt(i); return null; }
            if (back is Drill d) return d.buffer.Count > 0 && ok(d.buffer.Peek()) ? d.buffer.Dequeue() : (OreType?)null;
            if (back is Smelter sm) return sm.outN > 0 && ok(sm.outType.Value) && sm.TakeOne(2, out var so) ? so : (OreType?)null; // M1 v2: from the output slot
            if (back is Assembler fa) return fa.Product is OreType fo && ok(fo) && fa.TakeOut(out var fp) ? fp : (OreType?)null; // PF-6 A0: the Fitter's output slot
            if (back is BurnerDrill bd) return bd.outN > 0 && ok(bd.outType.Value) && bd.TakeOne(1, out var bo) ? bo : (OreType?)null; // M1 v2 C1-2: its held ore (any of its 4 tiles)
            if (back is Chest ch) { for (int i = 0; i < ch.items.Count; i++) if (ok(ch.items[i])) return ch.TakeAt(i); return null; }
            if (back is Lab lb)
            {
                // v7.5: lab to lab only (an inserter never empties a lab onto a belt), like Factorio
                if (!(front is Lab)) return null;
                for (int i = 0; i < lb.items.Count; i++) if (ok(lb.items[i])) return lb.TakeAt(i);
                return null;
            }
            // day 9: through the engine dock (P2 bar shelf: only from the zone of the shelf tile it faces away from)
            if (back is EngineDock dock && dock.Count > 0 && dock.PickFor(BackFrom, ok, out var bar)) return bar;
            return null;
        }

        // day 8: nothing to pick or nowhere to put it: sleep until the back or the front changes. Not beside the engine (its
        // trays and shelf change with every burn) or feeding a combo arm (what it catches changes with time).
        void Nap(Building front)
        {
            var back = Grid.At(Back);
            if (front is EngineDock || back is EngineDock || front is ComboArm || Reach > 1) return; // PF-7: a long arm is not woken by its far tiles
            Sleep();
        }

        public override List<OreType> Drain() { var l = new List<OreType>(); if (hand != null) l.Add(hand.Value); hand = null; return l; }
        public override void OnWreck() => Drain();
    }
}
