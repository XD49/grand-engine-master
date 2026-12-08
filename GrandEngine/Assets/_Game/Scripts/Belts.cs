using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // Rebuild step 1, days 4-6: belt lines. M1 v2 C1-3 part 2: two lanes.
    // Belt tiles that feed straight on (or into a corner fed only from them, or an underground entry into its exit) join into
    // one BeltLine. A line has two lanes, left (0) and right (1) of travel. A lane keeps its items as a gap list: item 0 is the
    // furthest along, gap[0] is its distance to the lane's end and gap[i] the distance to the item ahead. On a curve the inner lane
    // is shorter than the outer one (knobs belt_curve_inner / belt_curve_outer, in tiles); an underground entry's lane runs on
    // under the ground to its exit.
    // Moving is Factorio's rule: every item behind the first one that can move moves with it, so a tick changes one gap per
    // moving run, not one per item; a packed, blocked lane costs nothing but one try at its end (BeltLine.Touched counts).
    // Lines are rebuilt from the grid whenever a building is placed, removed, turned, wrecked or repaired (Belts.Dirty); items
    // keep their place and lane on the ground across a rebuild, so joining and cutting lines moves nothing.
    public class BeltLine
    {
        public int id;
        public readonly List<BeltTile> tiles = new List<BeltTile>(); // from the head (back) to the end (front)
        public readonly BeltLane[] lanes;
        public float stalled;
        public bool asleep; // day 8: empty, or backed up for 2 s with nothing moving; any change to it or around its end wakes it
        public readonly List<Building> watchers = new List<Building>(); // everything beside its tiles (not its own tiles)
        public static int Touched; // tests: gaps changed by the line ticks (the cost per moving run)
        public BeltLine() { lanes = new[] { new BeltLane(this, 0), new BeltLane(this, 1) }; }
        public int Length => tiles.Count;
        public void Wake() => asleep = false;
        internal void Changed() { asleep = false; Belts.Woke(this); } // C1-3 review: at most one wake of the watchers per step (Belts.Woke)
        internal int wokeAt; internal bool again; // the Belts.Stamp of its last wake; changed again after it in the same step
        public BeltTile End => tiles[tiles.Count - 1];
        public int Count => lanes[0].Count + lanes[1].Count;
        public Vector2Int lo, hi; // C1-3 part 3: the tiles' box (ItemDraw skips lines away from the view)
        internal void Measure()
        {
            lo = hi = tiles[0].origin;
            foreach (var c in tiles) { lo = Vector2Int.Min(lo, c.origin); hi = Vector2Int.Max(hi, c.origin); }
        }

        public void Tick(float dt)
        {
            if (dt > 0f) BeltTile.TickDt = dt;
            float step = BeltTile.Speed * dt;
            bool blocked = false, any = false;
            lanes[0].Tick(step, ref blocked, ref any);
            lanes[1].Tick(step, ref blocked, ref any);
            stalled = blocked ? stalled + dt : 0f;
            if (blocked && !BeltTile.MachineWarned && stalled > 1.5f && End.FeedsMachine)
            {
                BeltTile.MachineWarned = true;
                EngineCore.I?.Flash?.Invoke("BELTS CAN'T FEED MACHINES: PUT AN INSERTER BETWEEN", new Color(1f, 0.75f, 0.3f));
                Telemetry.Log("hint_inserter");
            }
            if (any) Belts.Woke(this);
            // day 8: an empty line, or one backed up past the hint and the engineer's jam check, sleeps until something changes
            if (Count == 0 || (blocked && !any && stalled > 2f && !(Grid.At(End.Front) is ComboArm))) asleep = Building.SleepOn;
        }
    }

    // M1 v2 C1-3 part 2: one lane of a belt line (see BeltLine).
    public sealed class BeltLane
    {
        public readonly BeltLine line;
        public readonly int side;                                      // 0 left, 1 right (of travel)
        public readonly HeadList<OreType> t = new HeadList<OreType>(); // items, the furthest along first
        public readonly HeadList<float> gap = new HeadList<float>();   // gap[0]: to the lane's end; gap[i]: to item i-1
        public float[] start = new float[1];                           // start[k]: where tile k begins on this lane; start[n] = Len
        public float Len;
        float sum;  // the gaps added up: the last item sits at Len - sum (so a feed at the head looks from the back)
        int packed; // the first `packed` items are known to sit still and packed (item 0 at the end, the rest one gap apart)
        // the last tick's moves, for drawing between ticks: items from segS[k] on moved segM[k] further (added up)
        int[] segS = new int[8]; float[] segM = new float[8]; int segN;
        public BeltLane(BeltLine l, int s) { line = l; side = s; }
        public int Count => t.Count;

        public static float CurveLen(bool inner) => inner ? kInner.V : kOuter.V;
        static readonly KnobF kInner = new KnobF("belt_curve_inner", 0.39f), kOuter = new KnobF("belt_curve_outer", 1.18f); // quarter circles of 0.25 / 0.75 tiles

        // this lane's length on each tile (built with the line)
        internal void Measure()
        {
            int n = line.tiles.Count;
            if (start.Length != n + 1) start = new float[n + 1];
            float p = 0f;
            for (int k = 0; k < n; k++) { start[k] = p; p += line.tiles[k].LaneLen(side); }
            start[n] = Len = p;
        }
        public float TileLen(int k) => start[k + 1] - start[k];
        // the tile under lane position p, searched from `k` (positions mostly come in order)
        public int TileAt(float p, int k)
        {
            int n = line.tiles.Count;
            k = Mathf.Clamp(k, 0, n - 1);
            while (k > 0 && p < start[k]) k--;
            while (k < n - 1 && p >= start[k + 1]) k++;
            return k;
        }

        // where item i sits along the lane (0 = the head tile's back edge, Len = the end)
        public float PosOf(int i) { float p = Len; for (int k = 0; k <= i; k++) p -= gap[k]; return p; }

        // how far item i moved in the last tick
        public float Moved(int i) { float m = 0f; for (int k = 0; k < segN && segS[k] <= i; k++) m += segM[k]; return m; }
        // day 7: where item k (at lane position p) is drawn `alpha` (0..1) of the way from the last tick to the next
        public float DrawPos(int k, float p, float alpha) => p - Moved(k) * (1f - alpha);
        void Seg(int i, float m)
        {
            if (segN > 0 && segS[segN - 1] == i) { segM[segN - 1] += m; return; }
            if (segN == segS.Length) { System.Array.Resize(ref segS, segN * 2); System.Array.Resize(ref segM, segN * 2); }
            segS[segN] = i; segM[segN] = m; segN++;
        }
        // a rebuild hands each item its own last move back
        internal void SetMoves(List<float> mv) { segN = 0; float prev = 0f; for (int i = 0; i < mv.Count; i++) if (mv[i] != prev) { Seg(i, mv[i] - prev); prev = mv[i]; } }
        void Removed(int i) { for (int k = 0; k < segN; k++) if (segS[k] > i) segS[k]--; if (packed > i) packed = i; }
        void Inserted(int i) { for (int k = 0; k < segN; k++) if (segS[k] >= i) segS[k]++; if (packed > i) packed = i; }

        // items on tile `index`: lane indices [from, to) (walked from the nearer end)
        public void Range(int index, out int from, out int to)
        {
            int n = t.Count, k, ti; from = to = 0;
            if (n == 0) return;
            if (start[index] < Len * 0.5f)
            {
                float q = Len - sum; k = n - 1; ti = 0;
                while (k >= 0) { ti = TileAt(q, ti); if (ti >= index) break; q += gap[k]; k--; }
                to = k + 1;
                while (k >= 0) { ti = TileAt(q, ti); if (ti != index) break; q += gap[k]; k--; }
                from = k + 1;
                return;
            }
            float p = Len; k = 0; ti = line.tiles.Count - 1;
            while (k < n) { p -= gap[k]; ti = TileAt(p, ti); if (ti <= index) break; k++; }
            from = k;
            while (k < n && ti == index) { k++; if (k < n) { p -= gap[k]; ti = TileAt(p, ti); } }
            to = k;
        }
        public int CountOn(int index) { Range(index, out int a, out int b); return b - a; }

        public OreType RemoveAt(int i)
        {
            var o = t[i];
            if (i + 1 < t.Count) gap[i + 1] += gap[i]; else sum -= gap[i];
            t.RemoveAt(i); gap.RemoveAt(i);
            if (t.Count == 0) sum = 0f;
            Removed(i);
            line.Changed();
            return o;
        }

        // the last item at or past lane position `at` (-1: none) and where it is, walked from the nearer end
        int Ahead(float at, out float ahead)
        {
            int n = t.Count; ahead = float.MaxValue;
            if (n == 0) return -1;
            if (at >= Len * 0.5f)
            {
                float p = Len; int idx = -1;
                for (int k = 0; k < n; k++) { p -= gap[k]; if (p >= at) { ahead = p; idx = k; } else break; }
                return idx;
            }
            float q = Len - sum;
            for (int k = n - 1; k >= 0; k--) { if (q >= at) { ahead = q; return k; } q += gap[k]; }
            return -1;
        }

        // nothing within one gap of `at` (a lane position)
        public bool RoomAt(float at)
        {
            float g = BeltTile.Gap - 1e-5f;
            int i = Ahead(at, out float ahead);
            if (i >= 0 && ahead - at < g) return false;
            if (i + 1 < t.Count && at - ((i >= 0 ? ahead : Len) - gap[i + 1]) < g) return false;
            return true;
        }

        // a new item enters at lane position `at` (day 1 rule: it lands where it would be had it entered the moment the gap
        // opened, so a full lane's spacing is exactly Gap whatever the tick rate)
        public void Insert(OreType o, float at, float carry, float step)
        {
            float g = BeltTile.Gap, pos = at + Mathf.Min(carry, step);
            int idx = Ahead(at, out float ahead);
            if (idx >= 0) pos = Mathf.Min(Mathf.Max(pos, at + Mathf.Clamp(ahead - at - g, 0f, step)), ahead - g);
            pos = Mathf.Max(pos, at);
            float gg = (idx < 0 ? Len : ahead) - pos;
            int at2 = idx + 1;
            if (at2 < t.Count) gap[at2] -= gg; else sum += gg;
            t.Insert(at2, o); gap.Insert(at2, gg);
            Inserted(at2);
            line.Changed();
        }

        // a rebuild puts the items back, furthest along first
        internal void Add(OreType o, float g) { t.Add(o); gap.Add(g); sum += g; }

        // Factorio's move: the first item that can move moves, and every item behind it with it (one gap changes); when it
        // closes up on the item ahead (or reaches the end and can't be handed on) the rest of the step goes to the next run
        // behind. A packed lane jumps straight past its packed front (`packed`), so a backed-up lane costs one try at its end.
        internal void Tick(float step, ref bool blocked, ref bool any)
        {
            segN = 0;
            if (t.Count == 0) { packed = 0; return; }
            float g = BeltTile.Gap, rem = step;
            int a = 0;
            while (rem > 0f && a < t.Count)
            {
                if (a == 0)
                {
                    if (gap[0] > 0f)
                    {
                        float m = Mathf.Min(rem, gap[0]);
                        gap[0] = m >= gap[0] ? 0f : gap[0] - m;
                        sum -= m; Seg(0, m); rem -= m; packed = 0; any = true; BeltLine.Touched++;
                        if (rem <= 0f) break;
                    }
                    // at the end: hand it on, with the part of the step past the edge and its lane
                    BeltTile.Carry = rem; BeltTile.LaneIn = side;
                    var e = line.End;
                    bool pushed = e.HandsOn && Building.PushBeltFrom(t[0], e.origin, e.Front);
                    BeltTile.Carry = 0f; BeltTile.LaneIn = -1;
                    if (pushed)
                    {
                        t.RemoveAt(0); gap.RemoveAt(0); Removed(0); // its gap was 0: the next one's gap to it is now its gap to the end
                        if (t.Count == 0) sum = 0f;
                        packed = 0; any = true; BeltLine.Touched++;
                        continue;
                    }
                    blocked = true;
                    if (packed < 1) packed = 1;
                    a = packed;
                    continue;
                }
                float free = gap[a] - g;
                if (free > 1e-5f)
                {
                    float m = Mathf.Min(rem, free);
                    gap[a] = m >= free ? g : gap[a] - m;
                    sum -= m; Seg(a, m); rem -= m; any = true; BeltLine.Touched++;
                    if (rem <= 0f) break;
                }
                else { sum += g - gap[a]; gap[a] = g; }
                a++; packed = a; // it closed up: packed behind a still front
            }
        }
    }

    // M1 v2 C1-3: a list that drops its first item by moving a head index (no shift), for the belt lines' items. Adds go at the
    // tail; when the tail meets the array's end it slides back to 0 if at most half is in use, else it doubles, so a steady flow
    // (one in at the tail, one out at the head each step) costs no copying per item and no memory once it has grown.
    public sealed class HeadList<T>
    {
        T[] a = new T[8]; int head, n;
        public int Count => n;
        public int Capacity => a.Length; // tests
        public T this[int i] { get => a[head + i]; set => a[head + i] = value; }
        public void Add(T x) { Room(); a[head + n] = x; n++; }
        public void Insert(int i, T x)
        {
            if (i == 0 && head > 0) { head--; a[head] = x; n++; return; }
            Room();
            System.Array.Copy(a, head + i, a, head + i + 1, n - i);
            a[head + i] = x; n++;
        }
        public void RemoveAt(int i)
        {
            if (i == 0) { head++; n--; if (n == 0) head = 0; return; }
            System.Array.Copy(a, head + i + 1, a, head + i, n - i - 1);
            n--;
        }
        public void Clear() { head = n = 0; }
        void Room()
        {
            if (head + n < a.Length) return;
            if (head > 0 && n <= a.Length / 2) { System.Array.Copy(a, head, a, 0, n); head = 0; return; }
            var b = new T[a.Length * 2]; System.Array.Copy(a, head, b, 0, n); a = b; head = 0;
        }
    }

    public static class Belts
    {
        public static readonly List<BeltLine> Lines = new List<BeltLine>();
        static bool dirty = true, full = true;
        static int nextId;
        public static int Rebuilds { get; private set; }
        // C1-3 part 3: what the last rebuild did (tests, the stress panel): belt tiles chained again, whether it was the whole map
        public static int LastRebuildTiles { get; private set; }
        public static bool LastWasFull { get; private set; }
        public static int Fallbacks { get; private set; } // local rebuilds that met a join they could not see and did the whole map
        static readonly List<Building> pend = new List<Building>();
        static readonly HashSet<Building> watchSet = new HashSet<Building>();
        public static int Spilled { get; private set; } // C1-3 review: items a rebuild found no room for (lost)

        // C1-3 review: a line that changed wakes its watchers once per step (the first change), and once more at the step's end
        // (Flush) if it changed again after that, for a watcher that ticked and slept in between; a busy line costs at most two
        // wakes a step, not one per item
        public static int Stamp = 1;
        public static int WatcherWakes; // tests
        static readonly List<BeltLine> woken = new List<BeltLine>();
        internal static void Woke(BeltLine l)
        {
            if (l.wokeAt == Stamp) { l.again = true; return; }
            l.wokeAt = Stamp; l.again = false; woken.Add(l);
            WakeWatchers(l);
        }
        static void WakeWatchers(BeltLine l) { var w = l.watchers; for (int i = 0; i < w.Count; i++) w[i].Wake(); WatcherWakes++; }
        public static void Flush()
        {
            for (int i = 0; i < woken.Count; i++) if (woken[i].again) WakeWatchers(woken[i]);
            woken.Clear(); Stamp++;
        }

        // the whole map (a new world, the tests); Dirty(b) is the usual way
        public static void Dirty() { dirty = true; full = true; pend.Clear(); BeltDraw.MarkAll(); }
        // C1-3 part 3: b was placed, removed, turned, wrecked or repaired: only the lines round it are rebuilt
        public static void Dirty(Building b)
        {
            dirty = true;
            BeltDraw.Mark(b);
            if (!full && b != null) pend.Add(b);
        }
        public static void Reset() { Lines.Clear(); woken.Clear(); Spilled = 0; dirty = true; full = true; pend.Clear(); nextId = 0; BeltTile.LaneIn = -1; BeltTile.Carry = 0f; BeltDraw.MarkAll(); }
        public static void Ensure()
        {
            if (!dirty) return;
            if (full || !RebuildLocal()) Rebuild();
        }

        // n joins after a: a feeds n's back, or n is a corner fed only from a's side; an underground entry joins its exit only,
        // and an exit joins nothing but its entry (C1-3 part 2)
        static bool Joins(BeltTile a, BeltTile n)
        {
            if (a is UndergroundBelt ua && !ua.exit) return ua.pair == n;
            if (n is UndergroundBelt un && un.exit) return false;
            return n.origin - Grid.Dirs[n.dir] == a.origin || (n.curve > 0 && n.origin + Grid.Dirs[(n.dir + n.curve) % 4] == a.origin);
        }
        static BeltTile NextOf(BeltTile a) => a is UndergroundBelt ua && !ua.exit ? ua.pair : Grid.At(a.Front) as BeltTile;
        static bool Usable(BeltTile t) => t != null && !t.wrecked && Building.Live(t) && Grid.At(t.origin) == t;

        // every item of line l, by the tile and lane it is on now (how far across the tile, on its lane)
        // SAVE-1: every belt item as (tile, side, share of the tile, distance into it, ore), lines left as they are
        public static List<(BeltTile tile, float f, float d, int side, OreType o)> Peek()
        {
            Ensure();
            var held = new Dictionary<BeltTile, List<(float f, float d, int side, OreType o, float mv)>>();
            foreach (var l in Lines) Hold(l, held, false);
            var outL = new List<(BeltTile, float, float, int, OreType)>();
            foreach (var kv in held) foreach (var it in kv.Value) outL.Add((kv.Key, it.f, it.d, it.side, it.o));
            return outL;
        }
        // SAVE-1: items to put back on at the next full rebuild (a loaded world)
        public static readonly List<(BeltTile tile, float f, float d, int side, OreType o)> Restore = new List<(BeltTile, float, float, int, OreType)>();
        static void Hold(BeltLine l, Dictionary<BeltTile, List<(float f, float d, int side, OreType o, float mv)>> held, bool detach = true)
        {
            foreach (var ln in l.lanes)
            {
                float p = ln.Len; int ti = l.Length - 1;
                for (int k = 0; k < ln.t.Count; k++)
                {
                    p -= ln.gap[k];
                    ti = ln.TileAt(p, ti);
                    var tile = l.tiles[ti];
                    if (!held.TryGetValue(tile, out var list)) held[tile] = list = new List<(float f, float d, int side, OreType o, float mv)>();
                    list.Add(((p - ln.start[ti]) / Mathf.Max(1e-6f, ln.TileLen(ti)), p - ln.start[ti], ln.side, ln.t[k], ln.Moved(k)));
                }
            }
            if (detach) foreach (var tile in l.tiles) if (tile.line == l) tile.line = null; // C1-3 part 3: a removed tile too (else it keeps a dead line)
        }

        // chain `tiles` (in Grid order) into new lines: from every head, then whatever is left is a loop (start it anywhere)
        static void Build(List<BeltTile> tiles, HashSet<BeltTile> inSet, Dictionary<BeltTile, List<(float f, float d, int side, OreType o, float mv)>> held)
        {
            UndergroundBelt.PairAll(tiles);
            foreach (var bt in tiles) bt.curve = bt is UndergroundBelt ? -1 : bt.CornerSide;
            var next = new Dictionary<BeltTile, BeltTile>();
            var hasPrev = new HashSet<BeltTile>();
            foreach (var a in tiles)
            {
                var n = NextOf(a);
                if (n != null && n != a && !n.wrecked && (inSet == null || inSet.Contains(n)) && Joins(a, n)) { next[a] = n; hasPrev.Add(n); }
            }
            var items = new List<(float at, OreType o, float mv)>();
            var mvs = new List<float>();
            var made = new List<BeltLine>();
            void Chain(BeltTile head)
            {
                var l = new BeltLine { id = ++nextId };
                for (var c = head; c != null && c.line == null; c = next.TryGetValue(c, out var nx) ? nx : null) { c.line = l; c.index = l.tiles.Count; l.tiles.Add(c); }
                foreach (var ln in l.lanes)
                {
                    ln.Measure();
                    // items back on, furthest along first
                    items.Clear(); mvs.Clear();
                    foreach (var c in l.tiles)
                        if (held.TryGetValue(c, out var hl))
                            foreach (var kv in hl)
                                if (kv.side == ln.side) // C1-3 review: on an underground piece an item keeps its distance in tiles (its run may change), elsewhere its share of the tile
                                    items.Add((ln.start[c.index] + (c is UndergroundBelt ? Mathf.Clamp(kv.d, 0f, ln.TileLen(c.index)) : Mathf.Clamp01(kv.f) * ln.TileLen(c.index)), kv.o, kv.mv));
                    items.Sort((x, y) => y.at.CompareTo(x.at));
                    float ahead = ln.Len; bool first = true;
                    foreach (var kv in items)
                    {
                        // C1-3 review: never more than fits (a shorter curve or underground run): an item too close is pushed back,
                        // one with no room left on the lane is lost (counted in Spilled)
                        float lim = first ? ln.Len : ahead - BeltTile.Gap, at = kv.at > lim + 1e-4f ? lim : kv.at;
                        if (at < -1e-4f) { Spilled++; continue; }
                        at = Mathf.Max(at, 0f);
                        ln.Add(kv.o, ahead - at); mvs.Add(Mathf.Min(kv.mv, at)); ahead = at; first = false;
                    }
                    ln.SetMoves(mvs);
                }
                l.Measure();
                Lines.Add(l); made.Add(l);
            }
            foreach (var bt in tiles) if (!hasPrev.Contains(bt) && bt.line == null) Chain(bt);
            foreach (var bt in tiles) if (bt.line == null) Chain(bt);

            // day 8: only a line's end tile ticks (it moves the line); the line wakes everything beside it when it changes
            foreach (var l in made)
            {
                watchSet.Clear(); // C1-3 review: a set beside the list (the list keeps Grid order for determinism)
                foreach (var c in l.tiles)
                {
                    c.asleep = c != l.End;
                    for (int d = 0; d < 4; d++)
                    {
                        var n = Grid.At(c.origin + Grid.Dirs[d]);
                        if (n == null || (n is BeltTile nb && nb.line == l) || !watchSet.Add(n)) continue;
                        l.watchers.Add(n);
                    }
                }
            }
            LastRebuildTiles = tiles.Count;
        }

        // the whole map
        static void Rebuild()
        {
            dirty = false; full = false; pend.Clear(); Rebuilds++; LastWasFull = true; BeltDraw.MarkAll(); // any curve may have changed
            var held = new Dictionary<BeltTile, List<(float f, float d, int side, OreType o, float mv)>>();
            foreach (var l in Lines) Hold(l, held);
            foreach (var r in Restore) { if (!held.TryGetValue(r.tile, out var hl)) held[r.tile] = hl = new List<(float f, float d, int side, OreType o, float mv)>(); hl.Add((r.f, r.d, r.side, r.o, 0f)); }
            Restore.Clear();
            Lines.Clear();
            // the tiles, in Grid order (so the result never depends on hash order)
            var all = new List<BeltTile>();
            foreach (var b in Grid.all) if (b is BeltTile bt && !bt.wrecked) { all.Add(bt); bt.line = null; }
            Build(all, null, held);
        }

        // C1-3 part 3: only the lines round the buildings that changed. The area is each one's tiles and the ring round them (a
        // corner or a feed changes with its neighbours), plus every underground piece within reach along the four ways (pairs).
        // Every line with a tile in that area is taken apart and chained again with the area's own belts; the rest of the map
        // keeps its lines untouched. A join the area can't see (a belt outside it that would now join in) falls back to the
        // whole map (counted in Fallbacks; the tests check it never happens in the usual cases).
        static readonly HashSet<BeltLine> hitLines = new HashSet<BeltLine>();
        static readonly HashSet<BeltTile> hitSet = new HashSet<BeltTile>();
        static readonly List<BeltTile> hit = new List<BeltTile>();
        static bool RebuildLocal()
        {
            hitLines.Clear(); hitSet.Clear(); hit.Clear();
            int reach = UndergroundBelt.MaxGap + 1;
            foreach (var b in pend)
            {
                if (b is BeltTile ob && ob.line != null) HitLine(ob.line); // a removed or wrecked belt: its old line
                foreach (var f in b.Tiles())
                {
                    for (int dx = -1; dx <= 1; dx++)
                        for (int dy = -1; dy <= 1; dy++)
                            if (Grid.At(f + new Vector2Int(dx, dy)) is BeltTile bt) Hit(bt);
                    for (int d = 0; d < 4; d++)
                        for (int k = 2; k <= reach; k++)
                            if (Grid.At(f + Grid.Dirs[d] * k) is UndergroundBelt u) Hit(u);
                }
            }
            pend.Clear();
            // the area's edge: a belt outside it that now joins in or out, or an underground partner outside it: whole map
            // (the area's own pairs and corners first: a join depends on them)
            UndergroundBelt.PairAll(hit);
            foreach (var bt in hit) bt.curve = bt is UndergroundBelt ? -1 : bt.CornerSide;
            foreach (var n in hit)
            {
                for (int d = 0; d < 4; d++)
                    if (Grid.At(n.origin + Grid.Dirs[d]) is BeltTile p && !hitSet.Contains(p) && Usable(p)
                        && ((NextOf(p) == n && Joins(p, n)) || (NextOf(n) == p && Joins(n, p)))) { Fallbacks++; return false; }
                if (n is UndergroundBelt u)
                    for (int k = 1; k <= reach; k++)
                    {
                        var o = Grid.At(u.origin + Grid.Dirs[u.dir] * (u.exit ? -k : k)) as UndergroundBelt;
                        if (o != null && o.dir == u.dir && !hitSet.Contains(o) && Usable(o)) { Fallbacks++; return false; }
                    }
            }
            dirty = false; Rebuilds++; LastWasFull = false;
            var held = new Dictionary<BeltTile, List<(float f, float d, int side, OreType o, float mv)>>();
            foreach (var l in hitLines) Hold(l, held);
            Lines.RemoveAll(l => hitLines.Contains(l));
            foreach (var t in hit) { t.line = null; BeltDraw.Mark(t); }
            hit.Sort((a, b) => a.seq.CompareTo(b.seq)); // Grid order, as the whole-map rebuild
            Build(hit, hitSet, held);
            return true;
        }
        static void Hit(BeltTile t)
        {
            if (t.line != null) HitLine(t.line);
            if (Usable(t) && hitSet.Add(t)) hit.Add(t);
        }
        static void HitLine(BeltLine l) { if (hitLines.Add(l)) foreach (var c in l.tiles) Hit(c); }
    }

    // Day 7: belt and crossing items, read from the lines every frame and drawn as one instanced draw per ore type (no GameObject per
    // item). Each item is drawn Sim.Alpha of the way through its last tick's move, so it glides at any frame rate and sim rate.
    public static class ItemDraw
    {
        const int Chunk = 1023;
        static Mesh mesh;
        // brief 7 speed: arrays by ore type (no dictionary lookups per item) and min/max corners in place of Bounds.Encapsulate
        static readonly int Types = System.Enum.GetValues(typeof(OreType)).Length;
        static readonly Material[] mats = new Material[Types];
        static readonly List<Matrix4x4>[] batch = NewBatch();
        static readonly Vector3[] lo = new Vector3[Types], hi = new Vector3[Types];
        static List<Matrix4x4>[] NewBatch() { var b = new List<Matrix4x4>[Types]; for (int i = 0; i < Types; i++) b[i] = new List<Matrix4x4>(); return b; }
        const float Size = 0.3f;
        public static int LastItems { get; private set; } // drawn (not hidden under the ground), both tiers
        // C1-3 part 3: three distance tiers round the player (ViewCull): near (item_near_m) a cube with a shadow, mid a flat square
        // with no shadow, far (past the fog, ViewCull.Far) not drawn; a line whose box is out of view or past the fog is skipped
        static readonly List<Matrix4x4>[] mid = NewBatch();
        static readonly Vector3[] loM = new Vector3[Types], hiM = new Vector3[Types];
        static Mesh quad;
        static readonly KnobF kNear = new KnobF("item_near_m", 30f); // PF-7 item 5: 20 -> 30
        static float near2, far2;
        static bool upright; static Matrix4x4 upRS; // PF-7 item 5: third person's mid tier: the quad stood up, turned to the camera's yaw
        public static int LastMid { get; private set; }
        public static int LastSkippedLines { get; private set; }
        public static int LastDraws { get; private set; }

        static Material MatFor(OreType t)
        {
            var m = mats[(int)t];
            if (m) return m;
            m = new Material(Prim.Lit) { color = Ore.Color(t), enableInstancing = true, name = "Item_" + t };
            m.SetFloat("_Smoothness", 0.3f);
            m.SetFloat("_Metallic", 0f);
            return mats[(int)t] = m;
        }

        static void Put(OreType t, Vector3 p)
        {
            int i = (int)t;
            var l = batch[i]; var a = lo; var z = hi;
            if (ViewCull.On)
            {
                float dx = p.x - ViewCull.Focus.x, dz = p.z - ViewCull.Focus.z, d2 = dx * dx + dz * dz;
                if (d2 > far2) return; // far: in the fog, not drawn
                if (d2 > near2) // mid: build view a flat square on the item's top; PF-7 item 5: third person one upright quad facing the camera (yaw)
                {
                    l = mid[i]; a = loM; z = hiM;
                    if (upright) { if (l.Count == 0) { a[i] = p; z[i] = p; } else { a[i] = Vector3.Min(a[i], p); z[i] = Vector3.Max(z[i], p); } var u = upRS; u.m03 = p.x; u.m13 = p.y; u.m23 = p.z; l.Add(u); return; }
                    p.y += Size * 0.5f;
                }
            }
            if (l.Count == 0) { a[i] = p; z[i] = p; } else { a[i] = Vector3.Min(a[i], p); z[i] = Vector3.Max(z[i], p); }
            // = Matrix4x4.TRS(p, Quaternion.identity, Vector3.one * Size), built directly
            var m = new Matrix4x4();
            m.m00 = Size; m.m11 = Size; m.m22 = Size; m.m33 = 1f;
            m.m03 = p.x; m.m13 = p.y; m.m23 = p.z;
            l.Add(m);
        }

        // fills the per-ore lists (also used by the tests: no rendering)
        public static void Collect(float alpha)
        {
            for (int i = 0; i < Types; i++) { batch[i].Clear(); mid[i].Clear(); }
            float nm = kNear.V; near2 = nm * nm; far2 = ViewCull.Far * ViewCull.Far; // MaxValue squared is +inf: all near when off
            var cam = Camera.main; upright = IsoCamera.Third && cam;
            if (upright) { var f = cam.transform.forward; upRS = Matrix4x4.TRS(Vector3.zero, Quaternion.Euler(0f, Mathf.Atan2(-f.x, -f.z) * Mathf.Rad2Deg, 0f) * Quaternion.Euler(90f, 0f, 0f), Vector3.one * Size); }
            int skipped = 0;
            Belts.Ensure(); // lines are rebuilt here after any removal or wreck, so every tile in them is a live building
            foreach (var l in Belts.Lines)
            {
                if (!ViewCull.SeesBox(l.lo, l.hi, 1f)) { skipped++; continue; } // C1-3 part 3: out of view or past the fog
                foreach (var ln in l.lanes) // C1-3 part 2: each lane, each item on its tile's lane (hidden under the ground: not drawn)
                {
                    float p = ln.Len; int ti = l.Length - 1;
                    for (int k = 0; k < ln.t.Count; k++)
                    {
                        p -= ln.gap[k];
                        float d = Mathf.Max(0f, ln.DrawPos(k, p, alpha));
                        ti = ln.TileAt(d, ti);
                        var tile = l.tiles[ti];
                        if (tile != null && tile.Where((d - ln.start[ti]) / ln.TileLen(ti), ln.side, out var at)) Put(ln.t[k], at);
                    }
                }
            }
            int n = 0, m = 0; for (int i = 0; i < Types; i++) { n += batch[i].Count; m += mid[i].Count; }
            LastItems = n + m; LastMid = m; LastSkippedLines = skipped;
        }

        // both drawn tiers (near + mid)
        public static int Count(OreType t) => batch[(int)t].Count + mid[(int)t].Count;
        public static int CountMid(OreType t) => mid[(int)t].Count;

        static Mesh Quad()
        {
            if (quad) return quad;
            quad = new Mesh { name = "ItemTop" };
            quad.vertices = new[] { new Vector3(-0.5f, 0f, -0.5f), new Vector3(-0.5f, 0f, 0.5f), new Vector3(0.5f, 0f, 0.5f), new Vector3(0.5f, 0f, -0.5f) };
            quad.normals = new[] { Vector3.up, Vector3.up, Vector3.up, Vector3.up };
            quad.triangles = new[] { 0, 1, 2, 0, 2, 3 }; // clockwise seen from above: faces up
            quad.RecalculateBounds();
            return quad;
        }

        static void Submit(List<Matrix4x4> l, Mesh me, Material mat, bool shadow, Vector3 a, Vector3 z, ref int draws)
        {
            if (l.Count == 0) return;
            var bb = new Bounds((a + z) * 0.5f, z - a + Vector3.one * (Size + 1f)); // as before: item boxes, grown by 1
            var rp = new RenderParams(mat)
            {
                shadowCastingMode = shadow ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off,
                receiveShadows = true,
                worldBounds = bb,
            };
            for (int s = 0; s < l.Count; s += Chunk) { Graphics.RenderMeshInstanced(rp, me, 0, l, Mathf.Min(Chunk, l.Count - s), s); draws++; }
        }

        public static void DrawAll()
        {
            Collect(Mathf.Clamp01(Sim.Alpha));
            if (!mesh)
            {
                var g = GameObject.CreatePrimitive(PrimitiveType.Cube);
                mesh = g.GetComponent<MeshFilter>().sharedMesh;
                Prim.Kill(g);
            }
            int draws = 0;
            for (int i = 0; i < Types; i++)
            {
                Submit(batch[i], mesh, MatFor((OreType)i), true, lo[i], hi[i], ref draws);
                Submit(mid[i], Quad(), MatFor((OreType)i), false, loM[i], hiM[i], ref draws);
            }
            LastDraws = draws;
        }
    }

    // ---------- day 4-6 views ----------

    public class SplitterView : View
    {
        Renderer flag;
        int seen = -1;
        protected override void Build()
        {
            Prim.Box("Track", transform, new Vector3(1.9f, 0.12f, 1f), Vector3.zero, new Color(0.2f, 0.42f, 0.46f), false);
            Prim.Box("Body", transform, new Vector3(1.9f, 0.5f, 0.35f), Vector3.zero, new Color(0.45f, 0.4f, 0.3f));
            flag = Prim.Box("Filter", transform, new Vector3(0.36f, 0.2f, 0.36f), new Vector3(-0.5f, 0.5f, 0), Color.white, false).GetComponent<Renderer>();
        }
        protected override void Draw(float dt)
        {
            var s = (Splitter)b;
            if (s.FilterVersion == seen) return;
            seen = s.FilterVersion;
            flag.sharedMaterial = Prim.Mat(s.filter < 0 ? new Color(0.5f, 0.5f, 0.5f) : Ore.Color(Ore.Goods[s.filter]));
        }
    }

    public class ComboArmView : View
    {
        readonly List<GameObject> vis = new List<GameObject>();
        Material lamp;
        Transform swing;
        int seen = -1, seenKicks;
        float kick;
        ComboArm A => (ComboArm)b;
        protected override void Build()
        {
            Prim.Box("Base", transform, new Vector3(0.9f, 0.4f, 0.9f), Vector3.zero, new Color(0.3f, 0.32f, 0.36f));
            swing = new GameObject("Swing").transform;
            swing.SetParent(transform, false);
            swing.localPosition = new Vector3(0, 0.45f, 0);
            Prim.Box("Boom", swing, new Vector3(0.18f, 0.18f, 0.9f), new Vector3(0, 0.15f, 0.3f), new Color(0.91f, 0.54f, 0.11f), false);
            var l = Prim.Box("Lamp", transform, new Vector3(0.25f, 0.12f, 0.25f), new Vector3(0, 0.25f, -0.3f), Color.black, false);
            lamp = Prim.Emissive(new Color(0.1f, 0.1f, 0.1f));
            l.GetComponent<Renderer>().sharedMaterial = lamp;
            seenKicks = A.Kicks;
        }
        protected override void Draw(float dt)
        {
            var a = A;
            if (a.Version != seen)
            {
                seen = a.Version;
                Remake(vis, transform, a.held, i => new Vector3(-0.25f + i * 0.25f, 0.3f, -0.05f), 0.2f, "ArmItem");
            }
            if (a.Kicks != seenKicks) { seenKicks = a.Kicks; kick = 1f; } // an unload swings the boom
            kick = Mathf.MoveTowards(kick, 0, dt * 2f);
            swing.localRotation = Quaternion.Euler(-35f * kick, 0, 0);
            bool rdy = a.Ready;
            lamp.SetColor("_EmissionColor", rdy ? new Color(0.3f, 1f, 0.45f) * (1.5f + Mathf.Sin(Time.time * 8f)) : a.held.Count > 0 ? new Color(1f, 0.6f, 0.2f) * 0.8f : Color.black);
        }
    }
}
