using System;
using System.Collections.Generic;

namespace GE.Survival.Kept
{
    // KEPT-1 (design section 3): the one store. A row only for a thing that differs from what the seed grows; an untouched world holds
    // nothing. Rows by id, an index by the 32 m page of where a thing is, a second one by where a grown thing was born (pairing
    // looks there), and each maker's counter, which only goes up and is saved.
    public sealed class KeptStore
    {
        public const float PageM = 32f;
        readonly Dictionary<ulong, KeptRow> rows = new Dictionary<ulong, KeptRow>();
        readonly Dictionary<long, HashSet<ulong>> byPlace = new Dictionary<long, HashSet<ulong>>(), byBirth = new Dictionary<long, HashSet<ulong>>();
        readonly SortedDictionary<int, ulong> counters = new SortedDictionary<int, ulong>();
        ulong waiting;

        public int Count => rows.Count;
        public IEnumerable<KeptRow> Rows => rows.Values;
        public IEnumerable<KeyValuePair<int, ulong>> Counters => counters;
        public long IdsMade { get; private set; } // made ids given out by this store since it was made (the switch's off proof reads it)

        public static int PageOf(float v) => (int)Math.Floor(v / (double)PageM);
        static long Key(int px, int pz) => ((long)px << 32) ^ (uint)pz;
        static long Key(float x, float z) => Key(PageOf(x), PageOf(z));

        void Index(KeptRow r)
        {
            if (!r.Is(KeptState.Held)) Set(byPlace, Key(r.X, r.Z)).Add(r.Id);
            if (r.Grown) Set(byBirth, Key(r.BornX, r.BornZ)).Add(r.Id);
        }
        void Unindex(KeptRow r)
        {
            if (!r.Is(KeptState.Held)) Drop(byPlace, Key(r.X, r.Z), r.Id);
            if (r.Grown) Drop(byBirth, Key(r.BornX, r.BornZ), r.Id);
        }
        static HashSet<ulong> Set(Dictionary<long, HashSet<ulong>> d, long k) { if (!d.TryGetValue(k, out var s)) d[k] = s = new HashSet<ulong>(); return s; }
        static void Drop(Dictionary<long, HashSet<ulong>> d, long k, ulong id) { if (d.TryGetValue(k, out var s)) { s.Remove(id); if (s.Count == 0) d.Remove(k); } }

        // ---- ids ----
        public ulong NewId(int maker)
        {
            if (maker < 0 || maker > KeptId.LastMaker) throw new ArgumentOutOfRangeException(nameof(maker));
            counters.TryGetValue(maker, out ulong c); c++;
            if (c > KeptId.LastCounter) throw new InvalidOperationException($"KEPT: maker {maker} has no ids left");
            counters[maker] = c; IdsMade++;
            return KeptId.Made(maker, c);
        }
        public ulong CounterOf(int maker) { counters.TryGetValue(maker, out ulong c); return c; }
        // a load: a maker's counter never goes back
        public void RaiseCounter(int maker, ulong atLeast) { if (CounterOf(maker) < atLeast) counters[maker] = atLeast; }
        ulong NewWaiting() { ulong id; do id = KeptId.Made(KeptId.WaitingMaker, ++waiting); while (rows.ContainsKey(id)); return id; }
        // a row that waits for its pair (read from a save): it gets a number to stand on and goes in
        public void AddWaiting(KeptRow r) { r.Id = NewWaiting(); r.Paired = false; Add(r); }

        // ---- rows ----
        public bool TryGet(ulong id, out KeptRow row) => rows.TryGetValue(id, out row);
        public KeptRow Get(ulong id) => rows.TryGetValue(id, out var r) ? r : null;

        public void Add(KeptRow r)
        {
            if (r.Id == 0) throw new ArgumentException("KEPT: a row needs an id");
            if (rows.ContainsKey(r.Id)) throw new InvalidOperationException($"KEPT: id {r.Id:X16} is in the store already");
            rows[r.Id] = r; Index(r);
        }

        // a thing somebody made: a new id from that maker's counter
        public KeptRow Make(int maker, uint kind, float x, float y, float z, float turn, int count, double asOf)
        {
            var r = new KeptRow { Id = NewId(maker), Kind = kind, X = x, Y = y, Z = z, Turn = turn, Count = count, AsOf = asOf };
            Add(r); return r;
        }

        // the row of a grown thing whose id the caller has just worked out from the thing itself (made at its birth place if there is none)
        public KeptRow Touch(ulong grownId, uint layer, uint kind, float bornX, float bornY, float bornZ, int count, double asOf)
        {
            if (grownId == 0 || KeptId.IsMade(grownId)) throw new ArgumentException("KEPT: not a grown id");
            if (rows.TryGetValue(grownId, out var r))
            {
                if (r.Paired) return r;
                // a row read from a save holds this id and is not paired yet: it is this thing's if kind and birth place agree
                double dx = r.BornX - bornX, dz = r.BornZ - bornZ;
                if (r.Layer == layer && r.Kind == kind && dx * dx + dz * dz <= KeptPair.PairM * KeptPair.PairM) { r.Paired = true; return r; }
                Rekey(r, NewWaiting()); // another thing's row: it waits for its own pair
            }
            r = new KeptRow { Id = grownId, Layer = layer, Kind = kind, State = KeptState.Born, X = bornX, Y = bornY, Z = bornZ, BornX = bornX, BornY = bornY, BornZ = bornZ, Count = count, AsOf = asOf, Paired = true };
            Add(r); return r;
        }
        public KeptRow MarkGone(ulong grownId, uint layer, uint kind, float bornX, float bornY, float bornZ, double asOf)
        {
            var r = Touch(grownId, layer, kind, bornX, bornY, bornZ, 0, asOf);
            r.State |= KeptState.Gone; r.AsOf = asOf; return r;
        }
        // a grown row that is known by kind and birth place only (an old list, a save): it waits for its pair
        public KeptRow AddWaiting(uint layer, uint kind, KeptState state, float bornX, float bornY, float bornZ, double asOf)
        {
            var r = new KeptRow { Id = NewWaiting(), Layer = layer, Kind = kind, State = state | KeptState.Born, X = bornX, Y = bornY, Z = bornZ, BornX = bornX, BornY = bornY, BornZ = bornZ, AsOf = asOf };
            Add(r); return r;
        }

        // the thing is no more. A made thing's row ends; a grown thing keeps a "gone" row, or the seed would lay it again
        public bool End(ulong id, double asOf)
        {
            if (!rows.TryGetValue(id, out var r)) return false;
            if (!r.Grown) { Remove(id); return true; }
            Unindex(r); r.State = (r.State | KeptState.Gone) & ~KeptState.Held; r.X = r.BornX; r.Y = r.BornY; r.Z = r.BornZ; r.Count = 0; r.AsOf = asOf; Index(r);
            return true;
        }
        public bool Remove(ulong id) { if (!rows.TryGetValue(id, out var r)) return false; Unindex(r); rows.Remove(id); return true; }

        // a thing moves: the id never changes, the place and the page index do
        public void Move(ulong id, float x, float y, float z, float turn, double asOf)
        {
            var r = Need(id); Unindex(r); r.State &= ~KeptState.Held; r.Holder = 0; r.Slot = 0; r.X = x; r.Y = y; r.Z = z; r.Turn = turn; r.AsOf = asOf; Index(r);
        }
        public void Hold(ulong id, ulong holder, int slot, double asOf)
        {
            var r = Need(id); Unindex(r); r.State |= KeptState.Held; r.Holder = holder; r.Slot = slot; r.AsOf = asOf; Index(r);
        }

        // a pile splits: the part left keeps the id, the part taken gets a new made id
        public KeptRow Split(ulong id, int take, int maker, double asOf)
        {
            var r = Need(id);
            if (take <= 0 || take >= r.Count) throw new ArgumentOutOfRangeException(nameof(take), $"KEPT: cannot take {take} of {r.Count}");
            var t = r.Clone(); t.Id = NewId(maker); t.Count = take; t.AsOf = asOf; t.Layer = 0; t.State &= ~KeptState.Born; t.Paired = false; t.FromFile = false;
            r.Count -= take; r.AsOf = asOf; Add(t); return t;
        }
        // piles join: the one joined into keeps its id, the other row ends
        public void Join(ulong into, ulong other, double asOf)
        {
            if (into == other) throw new ArgumentException("KEPT: a pile cannot join itself");
            var a = Need(into); var b = Need(other);
            if (a.Kind != b.Kind) throw new InvalidOperationException("KEPT: only equal things join");
            a.Count += b.Count; a.AsOf = asOf; End(other, asOf);
        }
        // a thing becomes other things (tree to trunk, log to halves): the old id ends, the new things get made ids, at its place
        public List<KeptRow> Become(ulong id, int maker, IReadOnlyList<uint> kinds, double asOf)
        {
            var r = Need(id); float x = r.X, y = r.Y, z = r.Z, turn = r.Turn; var made = new List<KeptRow>();
            End(id, asOf);
            foreach (uint k in kinds) made.Add(Make(maker, k, x, y, z, turn, 1, asOf));
            return made;
        }

        public void Rekey(KeptRow r, ulong id)
        {
            if (r.Id == id) return;
            if (rows.TryGetValue(id, out var there) && there != r)
            {
                if (there.Paired || !there.Grown) throw new InvalidOperationException($"KEPT: id {id:X16} belongs to another thing");
                Rekey(there, NewWaiting()); // a stale id from a save: that row waits for its own pair
            }
            Unindex(r); rows.Remove(r.Id); r.Id = id; rows[id] = r; Index(r);
        }
        // a changed grown row whose thing no longer grows: it stands by itself from now on, as a made thing of the world
        public void CutLoose(KeptRow r)
        {
            ulong id = NewId(KeptId.WorldMaker);
            Unindex(r); rows.Remove(r.Id); r.Id = id; r.State &= ~KeptState.Born; r.Layer = 0; r.Paired = false; rows[id] = r; Index(r);
        }
        KeptRow Need(ulong id) => rows.TryGetValue(id, out var r) ? r : throw new KeyNotFoundException($"KEPT: no row {id:X16}");

        // ---- by place ----
        public void InPage(int px, int pz, List<KeptRow> into) { if (byPlace.TryGetValue(Key(px, pz), out var s)) foreach (ulong id in s) into.Add(rows[id]); }
        public void InRect(float xMin, float zMin, float xMax, float zMax, List<KeptRow> into) => Rect(byPlace, false, xMin, zMin, xMax, zMax, into);
        // grown rows by where they were born (x and z from min, below max)
        public void BornInRect(float xMin, float zMin, float xMax, float zMax, List<KeptRow> into) => Rect(byBirth, true, xMin, zMin, xMax, zMax, into);
        void Rect(Dictionary<long, HashSet<ulong>> index, bool birth, float xMin, float zMin, float xMax, float zMax, List<KeptRow> into)
        {
            for (int pz = PageOf(zMin); pz <= PageOf(zMax); pz++) for (int px = PageOf(xMin); px <= PageOf(xMax); px++)
            {
                if (!index.TryGetValue(Key(px, pz), out var s)) continue;
                foreach (ulong id in s)
                {
                    var r = rows[id]; float x = birth ? r.BornX : r.X, z = birth ? r.BornZ : r.Z;
                    if (x >= xMin && x < xMax && z >= zMin && z < zMax) into.Add(r);
                }
            }
        }

        // grown rows born at exactly this spot
        public void BornAt(float x, float z, List<KeptRow> into)
        {
            if (!byBirth.TryGetValue(Key(x, z), out var s)) return;
            foreach (ulong id in s) { var r = rows[id]; if (r.BornX == x && r.BornZ == z) into.Add(r); }
        }

        public void Clear() { rows.Clear(); byPlace.Clear(); byBirth.Clear(); } // the counters stay: an id is never given out twice
        public int RemoveLayer(uint layer)
        {
            var go = new List<ulong>(); foreach (var r in rows.Values) if (r.Grown && r.Layer == layer) go.Add(r.Id);
            foreach (ulong id in go) Remove(id); return go.Count;
        }
    }
}
