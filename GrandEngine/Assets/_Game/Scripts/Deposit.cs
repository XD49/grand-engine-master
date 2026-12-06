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
        // Rebuild day 3: the vein is sim data; DepositView draws the base, the ore bits and the frost.
        public int frozenFace = -1;
        public bool Frozen => frozenFace >= 0 && EngineCore.SmelterOn && !Fight.Open[frozenFace]; // M1 v2 C1-2: no sealed faces at engine_smelter_on 0
        bool thawLogged;
        DepositView view;
        // Art's ore patch model (v08) brings its own Frost node: it replaces the Crust/Ice boxes and hides when the face opens
        public void UseModelFrost(GameObject f) { if (view) view.UseModelFrost(f); }
        public void Freeze(int face)
        {
            frozenFace = face; thawLogged = false;
            if (view) view.MakeCrust(); // now, so the crust's random shapes come in the same order as before
        }
        // Sim.Step: a frozen vein thaws when its face opens (once)
        public static void TickAll()
        {
            foreach (var d in All)
                if (d && d.frozenFace >= 0 && !d.thawLogged && !d.Frozen)
                {
                    d.thawLogged = true;
                    Telemetry.Log("ore_thaw", "type", d.type.ToString(), "face", Fight.SideName(d.frozenFace), "x", d.origin.x, "y", d.origin.y);
                }
        }
        public Vector3 Centre => new Vector3(origin.x + (size - 1) * 0.5f, 0, origin.y + (size - 1) * 0.5f);
        public bool Big => size >= 3;
        public float PerMinute(float drillMult) => 60f / Tune.DrillInterval * rate * drillMult;

        public static Deposit Make(Vector2Int origin, int size, OreType type, float rate, Transform parent)
        {
            var root = new GameObject($"Vein_{type}_{size}x{size}");
            root.transform.SetParent(parent, false);
            var d = root.AddComponent<Deposit>();
            d.origin = origin; d.size = size; d.type = type; d.rate = rate;
            root.transform.position = d.Centre;
            d.view = root.AddComponent<DepositView>(); d.view.Init(d);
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

    // Factorio-style belt: items queue along the belt with a fixed gap and compress when blocked.
    // A belt fed only from one side (nothing behind it) is a corner: items follow the curve.
    // Rebuild days 4-6: a BeltTile is a handle on its BeltLine (Belts.cs), which holds and moves the items; BeltView draws the track.
    public class BeltTile : Building
    {
        public const float Gap = 0.34f;
        // Rebuild day 1: an item that crosses into the next piece keeps the part of its step past the edge (Carry). Inside a line
        // there are no edges any more; Carry is still used where a line hands an item to another line, a splitter or a crossing.
        public static float Carry;
        public static float Speed => Tune.BeltSpeed * Tech.BeltMult;
        // one tick's step: the dt the lines last ticked with (Sim.Dt until the first tick), so feeding matches the tick rate
        public static float TickDt = -1f;
        static float StepNow => Speed * (TickDt > 0f ? TickDt : Sim.Dt);
        public class Item { public OreType t; public float pos; } // a copy for readers (pos is on this tile, 0..1)
        [System.NonSerialized] public BeltLine line;
        [System.NonSerialized] public int index;      // which tile of its line, from the head
        [System.NonSerialized] public int curve = -1; // CornerSide when the lines were last built (what BeltView draws)
        public static bool MachineWarned;
        public bool FeedsMachine { get { var b = Grid.At(Front); return b != null && !b.wrecked && !IsBeltLike(b); } }
        BeltLine L { get { Belts.Ensure(); return line; } }
        public float stalled => L != null ? L.stalled : 0f;

        public static BeltTile Make(Vector2Int t, int dir)
        {
            var b = new BeltTile { kind = BKind.Belt, origin = t, dir = dir };
            Grid.Register(b);
            Views.Spawn<BeltView>(b, "Belt", Grid.ToWorld(t), Grid.Rot(dir));
            return b;
        }

        Vector2Int Back => origin - Grid.Dirs[dir];

        static bool FeedsInto(Vector2Int from, Vector2Int to)
        {
            var b = Grid.At(from);
            if (b == null || b is EngineDock) return false;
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

        // ---- the items on this tile (front first)
        public int Count { get { var l = L; if (l == null) return 0; l.Range(index, out int a, out int b); return b - a; } }
        public OreType TypeAt(int j) { var l = L; l.Range(index, out int a, out _); return l.t[a + j]; }
        public OreType TakeAt(int j) { var l = L; l.Range(index, out int a, out _); return l.RemoveAt(a + j); }
        public OreType TakeFront() => TakeAt(0);
        public IReadOnlyList<Item> items
        {
            get
            {
                var r = new List<Item>(); var l = L; if (l == null) return r;
                l.Range(index, out int a, out int b);
                for (int k = a; k < b; k++) r.Add(new Item { t = l.t[k], pos = l.PosOf(k) - index });
                return r;
            }
        }

        public override bool CanTake(OreType t, Vector2Int from)
        {
            if (from == Front || wrecked) return false;
            var l = L; if (l == null) return false;
            return l.RoomAt(index + EntryFor(from));
        }

        float EntryFor(Vector2Int from)
        {
            if (from == Back) return 0f;
            int side = from == origin + Grid.Dirs[(dir + 1) % 4] ? 1 : 3;
            return curve == side ? 0f : 0.5f; // corners take the whole curve, side-loads land mid-tile
        }

        public override void Take(OreType t, Vector2Int from)
        {
            var l = L;
            l.Insert(t, index + EntryFor(from), Carry, StepNow);
            Carry = 0f;
        }

        // the line moves once a tick, when its end tile ticks
        public override void Tick(float dt)
        {
            var l = L;
            if (l != null && l.End == this && (!l.asleep || !SleepOn)) l.Tick(dt);
        }

        // where an item `pos` (0..1) along this tile is drawn
        public Vector3 ItemPos(float pos)
        {
            var f = Grid.Dirs[dir];
            Vector3 p;
            if (curve > 0 && pos < 0.5f)
            {
                var s = Grid.Dirs[(dir + curve) % 4];
                p = Vector3.Lerp(new Vector3(s.x, 0, s.y) * 0.5f, Vector3.zero, pos * 2f);
            }
            else p = new Vector3(f.x, 0, f.y) * (pos - 0.5f);
            return Grid.ToWorld(origin) + p + Vector3.up * 0.28f;
        }

        public override List<OreType> Drain()
        {
            var r = new List<OreType>(); var l = L; if (l == null) return r;
            l.Range(index, out int a, out int b);
            for (int k = b - 1; k >= a; k--) r.Insert(0, l.RemoveAt(k));
            return r;
        }

        public override void OnWreck() => Drain();
        public override void Wake() { if (line != null) line.Wake(); } // day 8: a belt tile wakes its line (only the end tile ticks)
    }

    // Factorio-style splitter, 2 tiles wide. Items from either input alternate between the two outputs.
    // Set a filter (click): that ore goes out the left side, everything else out the right.
    // Rebuild days 4-6: sim data only; SplitterView draws it.
    public class Splitter : Building
    {
        readonly Queue<OreType> buf = new Queue<OreType>();
        public int filter = -1; // -1 none, else index into Ore.All
        public int FilterVersion { get; private set; }
        int next;

        Vector2Int Right => Grid.Dirs[(dir + 1) % 4];
        Vector2Int LeftOut => origin + Grid.Dirs[dir];
        Vector2Int RightOut => origin + Right + Grid.Dirs[dir];

        public static Splitter Make(Vector2Int t, int dir)
        {
            var s = new Splitter { kind = BKind.Splitter, origin = t, dir = dir };
            var r = Grid.Dirs[(dir + 1) % 4];
            s.foot = new[] { t, t + r };
            Grid.Register(s);
            Views.Spawn<SplitterView>(s, "Splitter", Grid.ToWorld(t) + new Vector3(r.x, 0, r.y) * 0.5f, Grid.Rot(dir));
            return s;
        }

        public string FilterName => filter < 0 ? "no filter (alternates)" : Ore.Name(Ore.All[filter]) + " left, rest right";
        public override bool OutputsTo(Vector2Int t) => t == LeftOut || t == RightOut;

        public override bool CanTake(OreType t, Vector2Int from)
        {
            var back = -Grid.Dirs[dir];
            return buf.Count < 2 && (from == origin + back || from == origin + Right + back);
        }

        public override void Take(OreType t, Vector2Int from) { buf.Enqueue(t); Touch(); }

        public override void Tick(float dt)
        {
            if (buf.Count == 0) { Sleep(); return; }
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
            if (ok) { buf.Dequeue(); Touch(); } else Sleep();
        }

        public override void Click() { filter = filter >= Ore.All.Length - 1 ? -1 : filter + 1; FilterVersion++; Touch(); }

        public override List<OreType> Drain() { var l = new List<OreType>(buf); buf.Clear(); return l; }
        public override void OnWreck() => buf.Clear();
    }

    // Base for machines that take items in and work on them.
    // Rebuild day 3: machines are sim data; MachineView (and one view per kind) draws the body and the glowing window.
    public abstract class Machine : Building
    {
        public bool Running { get; protected set; } // the window glows while it works (Lab.Working is the lab count)
    }

    // Raw ore in from any side but the front, processed ore out of the front.
    // M1 v2 C1-1 (Lead - M1 v2 jobs): the stone smelter, Factorio's stone furnace. Built by hand from 5 stone, placed anywhere,
    // any number. Coal is its fuel (smelter_coal_s of burning per coal); one ore kind at a time in the ore slot; iron ore -> iron
    // bar, copper ore -> copper bar, stone -> brick, smelter_time_s each. Inserters feed it (smelter_auto_ore / _fuel at most, like
    // Factorio's two crafts) and take from its output; the window puts and takes by hand; a belt at its front still gets the output.
    public class Smelter : Machine
    {
        public OreType? oreType; public int oreN;   // the ore slot (one kind at a time)
        public int fuelN;                            // coal waiting
        public OreType? outType; public int outN;   // the output slot
        float t, burn;                               // smelt progress (s); seconds left on the coal now burning
        public float Progress => oreN > 0 ? Mathf.Clamp01(t / SmeltS) : 0f;
        public float BurnLeft => CoalS > 0f ? Mathf.Clamp01(burn / CoalS) : 0f;
        public OreType? Making => oreN > 0 ? Product(oreType.Value) : (OreType?)null; // the world icon

        // M1 v2 C1-3: cached, read again only after a Knobs.Reload / Set
        static readonly KnobF kSmelt = new KnobF("smelter_time_s", 3.2f), kCoal = new KnobF("smelter_coal_s", 44.4f), kAutoOre = new KnobF("smelter_auto_ore", 2),
            kAutoFuel = new KnobF("smelter_auto_fuel", 2), kOreCap = new KnobF("smelter_ore_cap", 50), kFuelCap = new KnobF("smelter_fuel_cap", 50), kOutCap = new KnobF("smelter_out_cap", 100);
        static float SmeltS => kSmelt.V;
        static float CoalS => kCoal.V; // Factorio: 90 kW furnace, 4 MJ coal
        static int AutoOre => kAutoOre.I;
        static int AutoFuel => kAutoFuel.I;
        static int OreCap => kOreCap.I;
        static int FuelCap => kFuelCap.I;
        static int OutCap => kOutCap.I;

        public static readonly OreType[] OreTakes = { OreType.Iron, OreType.Copper, OreType.Stone }; // the window's ghost icons
        public static bool Smeltable(OreType t) => t == OreType.Iron || t == OreType.Copper || t == OreType.Stone || t == OreType.Aurite;
        public static OreType Product(OreType t) => t == OreType.Stone ? OreType.Brick : Ore.Process(t);

        public static Smelter Make(Vector2Int tile, int dir)
        {
            var s = new Smelter { kind = BKind.Smelter, origin = tile, dir = dir };
            Grid.Register(s);
            Views.Spawn<SmelterView>(s, "Smelter", Grid.ToWorld(tile), Grid.Rot(dir));
            return s;
        }

        // auto = an inserter or a belt (Factorio: it only tops up a few crafts); by hand the slot takes a stack
        public bool Accepts(OreType o, bool auto)
        {
            if (o == OreType.Coal) return fuelN < (auto ? AutoFuel : FuelCap);
            if (!Smeltable(o)) return false;
            if (oreN > 0 && oreType != o) return false;
            return oreN < (auto ? AutoOre : OreCap);
        }
        public override bool OutputsTo(Vector2Int to) => to == Front;
        public override bool CanTake(OreType ore, Vector2Int from) => from != Front && Accepts(ore, true);
        public override bool AltInfo(out string name, out int n, out int cap) { name = oreType.HasValue ? Ore.Name(oreType.Value).ToLower() : "ore"; n = oreN; cap = AutoOre; return true; }
        public override int RawState { get { int b = BaseState; return b > 0 ? b : outN > 0 && !CanOut ? 5 : oreN == 0 || fuelN == 0 && burn <= 0f ? 4 : 0; } }
        public override void Take(OreType ore, Vector2Int from)
        {
            if (ore == OreType.Coal) fuelN++;
            else { oreType = ore; oreN++; }
            Touch();
        }
        bool CanOut => outN == 0 || oreN > 0 && outType == Product(oreType.Value) && outN < OutCap;

        // window takes: slot 0 ore, 1 fuel, 2 output
        public bool TakeOne(int slot, out OreType o)
        {
            o = default;
            if (slot == 0 && oreN > 0) { o = oreType.Value; if (--oreN == 0) { oreType = null; t = 0f; } }
            else if (slot == 1 && fuelN > 0) { o = OreType.Coal; fuelN--; }
            else if (slot == 2 && outN > 0) { o = outType.Value; if (--outN == 0) outType = null; }
            else return false;
            Touch(); return true;
        }
        public OreType? PeekSlot(int slot) => slot == 0 ? (oreN > 0 ? oreType : null) : slot == 1 ? (fuelN > 0 ? OreType.Coal : (OreType?)null) : (outN > 0 ? outType : null);

        public override void Tick(float dt)
        {
            if (outN > 0 && PushBelt(outType.Value, origin, Front)) { if (--outN == 0) outType = null; Touch(); }
            bool working = oreN > 0 && CanOut && (burn > 0f || fuelN > 0);
            if (working)
            {
                if (burn <= 0f) { fuelN--; burn += CoalS; }
                burn -= dt; t += dt;
                if (t >= SmeltS)
                {
                    t -= SmeltS;
                    outType = Product(oreType.Value); outN++;
                    if (--oreN == 0) { oreType = null; t = 0f; }
                    Touch();
                }
            }
            Running = working;
            if (!working) Sleep(); // output full, no ore, or no coal: an inserter's Take or a window take wakes it (Touch)
        }

        public override List<OreType> Drain()
        {
            var l = new List<OreType>();
            for (int i = 0; i < oreN; i++) l.Add(oreType.Value);
            for (int i = 0; i < fuelN; i++) l.Add(OreType.Coal);
            for (int i = 0; i < outN; i++) l.Add(outType.Value);
            oreN = fuelN = outN = 0; oreType = outType = null; t = burn = 0f;
            return l;
        }
        public override void OnWreck() { oreN = fuelN = outN = 0; oreType = outType = null; t = burn = 0f; }
    }

    // Processed ore in, one-use catalysts out. The engineer collects them by hand.
    // v6.4 charge forge (late tech): 1 lens + 2 cut aurite make one charge, slowly. The one way to earn charges on purpose.
    public class Forge : Machine
    {
        int stock, lens, cut;
        public int Catalysts => stock;
        float t;

        public static Forge Make(Vector2Int tile, int dir)
        {
            var f = new Forge { kind = BKind.Forge, origin = tile, dir = dir };
            Grid.Register(f);
            Views.Spawn<ForgeView>(f, "Forge", Grid.ToWorld(tile), Grid.Rot(dir));
            return f;
        }

        public override bool CanTake(OreType ore, Vector2Int from) => stock < 3 && ((ore == OreType.Lens && lens < 1) || (ore == OreType.AuriteCut && cut < 2));
        public override bool AltInfo(out string name, out int n, out int cap) { name = "charges"; n = stock; cap = 3; return true; }
        public override int RawState { get { int b = BaseState; return b > 0 ? b : stock >= 3 ? 5 : lens < 1 || cut < 2 ? 4 : 0; } }
        public override void Take(OreType ore, Vector2Int from) { if (ore == OreType.Lens) lens++; else cut++; Touch(); }
        public float Progress => t / Tune.ForgeTime;
        public string Info => $"Charge forge: lens {lens}/1, cut aurite {cut}/2   {Mathf.RoundToInt(Progress * 100)}%   charges waiting {stock}";

        public override void Tick(float dt)
        {
            bool working = lens >= 1 && cut >= 2 && stock < 3;
            if (working)
            {
                t += dt;
                if (t >= Tune.ForgeTime) { t = 0; lens = 0; cut = 0; stock++; Touch(); }
            }
            Running = working;
            if (!working) Sleep();
        }

        public int Collect() { int n = stock; stock = 0; Touch(); return n; }

        public override void OnWreck() { stock = 0; lens = 0; cut = 0; }
    }
    // Day 8: the drill's buffer. Same calls as a Queue; taking from it wakes the drill and its neighbours.
    public sealed class OreQueue : IEnumerable<OreType>
    {
        readonly Queue<OreType> q = new Queue<OreType>();
        readonly Building owner;
        public OreQueue(Building o) { owner = o; }
        public int Count => q.Count;
        public OreType Peek() => q.Peek();
        public void Enqueue(OreType t) { q.Enqueue(t); owner.Touch(); }
        public OreType Dequeue() { var t = q.Dequeue(); owner.Touch(); return t; }
        public void Clear() { q.Clear(); owner.Touch(); }
        public Queue<OreType>.Enumerator GetEnumerator() => q.GetEnumerator();
        IEnumerator<OreType> IEnumerable<OreType>.GetEnumerator() => q.GetEnumerator();
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => q.GetEnumerator();
    }

    public class Drill : Building
    {
        public Deposit deposit;
        OreQueue q;
        public OreQueue buffer => q ?? (q = new OreQueue(this)); // day 8: taking from it wakes the drill
        float t;
        int rr;
        public int charges;
        public bool Spinning { get; private set; } // rebuild day 3: DrillView spins the head and shows the charge orb
        [System.NonSerialized] public int StrikeNo, TwinNo; // day 14: strikes so far (and how many were twins); DrillView pops and klinks on a change
        // v8: each drill clinks in its own note (a pentatonic scale, so the floor sounds musical)
        static readonly float[] Scale = { 1f, 1.125f, 1.25f, 1.5f, 1.667f, 2f, 2.25f, 2.5f };
        public float Note => Scale[Mathf.Abs(origin.x * 7 + origin.y * 13) % Scale.Length];

        // v6.4: now and then a drill turns up a charge. It waits on top of the drill until you take it (E).
        void FoundCharge()
        {
            charges++;
            EngineCore.I?.Flash?.Invoke("A DRILL FOUND A CHARGE", new Color(0.8f, 0.45f, 1f));
            Telemetry.Log("charge_found", "source", "drill", "vein", deposit.type.ToString());
        }

        public int TakeCharges() { int n = charges; charges = 0; return n; }
        public OreType Steal() => buffer.Dequeue(); // plain-data base: host call, a raider grabs from the buffer (OreQueue.Dequeue does Touch(); DrillView reads the count, a Drill has no Version)
        protected internal override void Removed() { if (deposit != null && deposit.drill == this) deposit.drill = null; } // plain-data base: the vein is free again (was Unity-null after Destroy)

        public override bool AltInfo(out string name, out int n, out int cap) { name = deposit ? Ore.Name(deposit.type).ToLower() : "ore"; n = buffer.Count; cap = 6; return true; }
        public override int RawState { get { int b = BaseState; return b > 0 ? b : buffer.Count >= 6 ? 5 : 0; } }
        public float Mult => (kind == BKind.BigDrill ? Tune.BigDrillMult : 1f) * Tech.DrillMult; // v7.4: crude drills mine at half speed until researched
        public float Interval => Tune.DrillInterval / (deposit.rate * Mult);

        public static Drill Place(Deposit d)
        {
            var dr = new Drill { kind = d.Big ? BKind.BigDrill : BKind.Drill, origin = d.origin, size = new Vector2Int(d.size, d.size), deposit = d };
            d.drill = dr;
            Grid.Register(dr);
            Views.Spawn<DrillView>(dr, d.Big ? "BigDrill" : "Drill", d.Centre + Vector3.up * 0.5f);
            return dr;
        }

        public override void Tick(float dt)
        {
            Spinning = buffer.Count < 6 && dt > 0f;
            if (buffer.Count >= 6) { Sleep(); return; } // day 8: full, until someone takes from it
            if (buffer.Count < 6)
            {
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
