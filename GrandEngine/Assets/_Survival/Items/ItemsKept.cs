using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Kept;
using UnityEngine;

namespace GE.Survival.Items
{
    // KEPT-1: the picked-up items as the store's first user, in SHADOW (switch kept.store, off: none of this runs, no id is made).
    // With it on, every placed thing carries its grown id (worked out on the placer's own thread), a taken thing becomes a "gone" row,
    // an old list read from a page becomes rows that wait for their pair, and at every save the store is compared with today's list
    // (ItemsKeep.cs). The game still makes and hides things by today's list only.

    // The grown ids of the items, on the placer's thread. An id needs every equal thing born in the same 0.25 m cell, and a member can
    // lie outside the 64 m placement cell that makes it, so the things born in one cell's square come from that cell and the cells
    // round it. Both are kept per cell (pure: the same for the same seed whatever was asked first).
    public sealed class ItemIds
    {
        public static readonly uint Layer = KeptId.Name("items");
        public const int Margin = 2; // 0.25 m cells round a square that get ids too: the pairing looks 5 cm past the edge

        public sealed class Born
        {
            public readonly List<GrownThing> Things = new List<GrownThing>();
            // the thing's own name today (placement cell, kind, spot, member) -> its id
            public readonly Dictionary<(int, int, uint, int, int), ulong> ByOwner = new Dictionary<(int, int, uint, int, int), ulong>();
        }

        readonly ItemPlacer placer; readonly uint[] kinds; readonly int per, reach;
        readonly Dictionary<(int, int), List<PlacedItem>> cells = new Dictionary<(int, int), List<PlacedItem>>();
        readonly Dictionary<(int, int), Born> born = new Dictionary<(int, int), Born>();
        public bool Ok { get; }
        public int CellsMade { get; private set; }
        // the cost, counted on the worker thread: the ids of a cell's things (the 3 x 3 cells round it are placed for them), beside the placing today's build does anyway
        public static long WorkerTicks, PlacerTicks; public static int WorkerCells;

        public ItemIds(ItemPlacer p)
        {
            placer = p; var t = p.Table; kinds = new uint[t.rows.Count]; float far = 0f;
            for (int r = 0; r < kinds.Length; r++)
            {
                var row = t.rows[r]; kinds[r] = KeptId.Name(row.id);
                far = Mathf.Max(far, row.TreeRow ? Mathf.Max(Mathf.Abs(row.minM), Mathf.Abs(row.maxM)) : row.patchR);
            }
            float n = t.cellM / KeptId.CellM; per = Mathf.RoundToInt(n);
            Ok = per > 0 && Mathf.Abs(n - per) < 1e-4f; // the placement cell is a whole number of 0.25 m cells
            reach = Mathf.Max(1, Mathf.CeilToInt((far + (Margin + 1) * KeptId.CellM) / t.cellM));
        }
        public uint KindOf(int row) => kinds[row];
        static int Div(int a, int b) => a >= 0 ? a / b : -((-a + b - 1) / b);
        // the placement-size square a spot lies in
        public void SquareOf(float x, float z, out int sx, out int sz) { sx = Div(KeptId.CellOf(x), per); sz = Div(KeptId.CellOf(z), per); }
        public static int Square(float v, float cellM) => Div(KeptId.CellOf(v), Mathf.RoundToInt(cellM / KeptId.CellM));

        List<PlacedItem> Raw(int cx, int cz)
        {
            if (cells.TryGetValue((cx, cz), out var l)) return l;
            if (cells.Count > 600) cells.Clear(); // pure per cell: forgetting only costs a remake
            cells[(cx, cz)] = l = placer.Cell(cx, cz); CellsMade++; return l;
        }

        // every thing born in this square (and Margin cells round it), with its id
        public Born BornIn(int sx, int sz)
        {
            if (born.TryGetValue((sx, sz), out var b)) return b;
            if (born.Count > 400) born.Clear();
            b = new Born(); var owner = new List<(int, int, uint, int, int)>();
            int x0 = sx * per - Margin, x1 = (sx + 1) * per + Margin, z0 = sz * per - Margin, z1 = (sz + 1) * per + Margin;
            // always in the same order (z, then x, then the placer's own), so things equal in every number get the same rank from every square
            for (int cz = sz - reach; cz <= sz + reach; cz++) for (int cx = sx - reach; cx <= sx + reach; cx++)
                foreach (var it in Raw(cx, cz))
                {
                    int qx = KeptId.CellOf(it.At.x), qz = KeptId.CellOf(it.At.z); if (qx < x0 || qx >= x1 || qz < z0 || qz >= z1) continue;
                    b.Things.Add(new GrownThing { Kind = kinds[it.Row], X = it.At.x, Y = it.At.y, Z = it.At.z });
                    owner.Add((it.Cx, it.Cz, kinds[it.Row], it.K, it.Member));
                }
            KeptPair.Ids(Layer, b.Things);
            for (int k = 0; k < owner.Count; k++) b.ByOwner[owner[k]] = b.Things[k].Id;
            born[(sx, sz)] = b; return b;
        }

        // a placement cell's things, each with its id, and what is born in the cell's own square
        public List<PlacedItem> Cell(int cx, int cz, out Born here)
        {
            long w0 = System.Diagnostics.Stopwatch.GetTimestamp(); var raw = Raw(cx, cz); long w1 = System.Diagnostics.Stopwatch.GetTimestamp(); here = BornIn(cx, cz); var items = new List<PlacedItem>(raw.Count);
            foreach (var it0 in raw)
            {
                var it = it0; SquareOf(it.At.x, it.At.z, out int sx, out int sz);
                var b = sx == cx && sz == cz ? here : BornIn(sx, sz);
                b.ByOwner.TryGetValue((it.Cx, it.Cz, kinds[it.Row], it.K, it.Member), out it.Grown);
                items.Add(it);
            }
            System.Threading.Interlocked.Add(ref WorkerTicks, System.Diagnostics.Stopwatch.GetTimestamp() - w1); System.Threading.Interlocked.Add(ref PlacerTicks, w1 - w0); System.Threading.Interlocked.Increment(ref WorkerCells);
            return items;
        }
    }

    public struct KeptDiff
    {
        public int Rows, Listed, Same, OnlyList, OnlyStore, IdWrong; // rows of the items in the store, things on today's list, and the three kinds of difference
        public int Far;            // rows from the save whose page has not come in since: today's list does not hold them yet, not compared
        public int ByHand;         // listed things that were laid by hand (not seed-grown): no row in this piece
        public int NoLongerGrows;  // listed things whose row was dropped: nothing of that kind grows within 5 cm of the spot now
        public int Waiting;        // rows not paired yet (their cell is not made, their kind is hidden, or their thing is not in this build's table)
        public int Laid, LaidSame, LaidPaired, LaidLate, LaidEnded; // KEPT-2: things laid by hand that lie; with their row; that took a row from the save (5 cm); that got a row late; rows whose thing is no more
        public string First;
        public int Differences => OnlyList + OnlyStore + IdWrong;
        public override string ToString() => $"store rows {Rows}, today's list {Listed}: same {Same}, only on the list {OnlyList}, only in the store {OnlyStore}, wrong id {IdWrong}; not compared: far {Far}, laid by hand {ByHand}, no longer grows {NoLongerGrows}; waiting for a pair {Waiting}{(Laid + LaidEnded > 0 ? $"; laid things {Laid}: with their row {LaidSame}, row from the save {LaidPaired}, row late {LaidLate}; rows ended {LaidEnded}" : "")}";
    }

    public sealed partial class ItemsRig
    {
        const int ByHandCell = -999999; // SetByHand's cell: a thing the seed did not lay
        readonly Dictionary<Vector2Int, ItemIds.Born> keptBorn = new Dictionary<Vector2Int, ItemIds.Born>();
        readonly HashSet<(uint, int, int)> keptDropped = new HashSet<(uint, int, int)>();
        readonly List<Rect> keptPagesIn = new List<Rect>();
        readonly List<KeptRow> keptBuf = new List<KeptRow>();
        HashSet<uint> keptHidden; bool keptDirty, keptLoadedHooked;
        public KeptDiff KeptLast; public int KeptCompares, KeptDiffSaves; // the last compare, how many were made, how many found a difference
        public int KeptPairedNewId, KeptDroppedRows;
        public double KeptMs, KeptCompareMs; // the store's cost on the main thread so far: pairing, rows, pages in / the compares at a save
        static double KeptSince(long t0) => (System.Diagnostics.Stopwatch.GetTimestamp() - t0) * 1000.0 / System.Diagnostics.Stopwatch.Frequency;

        static (uint, int, int) KeptKey(uint kind, float x, float z) => (kind & 0xFFFFFF, System.BitConverter.SingleToInt32Bits(x), System.BitConverter.SingleToInt32Bits(z));
        double KeptNow => T != null && T.Ground != null ? T.Ground.PlayTime : 0.0;
        // the store of this land (null: the switch is off)
        public KeptStore KeptStoreNow
        {
            get
            {
                if (!KeptWorld.On || T == null) return null;
                if (!keptLoadedHooked) { KeptWorld.Loaded += KeptOnLoaded; keptLoadedHooked = true; }
                return KeptWorld.For("seed " + T.Seed);
            }
        }
        void KeptUnhook() { if (keptLoadedHooked) { KeptWorld.Loaded -= KeptOnLoaded; keptLoadedHooked = false; } }

        // ---- the worker's cell arrives / a cell is dropped / every cell is dropped ----
        void KeptCellIn(Vector2Int cell, ItemIds.Born b) { if (b == null) return; keptBorn[cell] = b; KeptPairCell(cell, b); }
        void KeptCellOut(Vector2Int cell) => keptBorn.Remove(cell);
        void KeptCleared() { keptBorn.Clear(); keptHidden = null; }
        void KeptPairCell(Vector2Int cell, ItemIds.Born b)
        {
            var s = KeptStoreNow; if (s == null) return; long t0 = System.Diagnostics.Stopwatch.GetTimestamp();
            if (keptHidden == null) { keptHidden = new HashSet<uint>(); foreach (string id in hidden) keptHidden.Add(KeptId.Name(id)); }
            float cm = Table.cellM; keptBuf.Clear();
            var res = KeptPair.Pair(s, ItemIds.Layer, cell.x * cm, cell.y * cm, (cell.x + 1) * cm, (cell.y + 1) * cm, b.Things, keptHidden.Count > 0 ? k => keptHidden.Contains(k) : (System.Func<uint, bool>)null, keptBuf);
            foreach (var r in keptBuf) keptDropped.Add(KeptKey(r.Kind, r.BornX, r.BornZ));
            KeptPairedNewId += res.NewId; KeptDroppedRows += res.Dropped; KeptMs += KeptSince(t0);
        }
        void KeptTick()
        {
            if (KeptWorld.On) KeptWorld.Now = KeptNow;
            if (!keptDirty) return; keptDirty = false;
            foreach (var kv in keptBorn) KeptPairCell(kv.Key, kv.Value);
        }

        // ---- a thing is made / taken ----
        static void KeptStamp(GameObject go, PlacedItem it) { var th = go.GetComponent<ItemThing>(); if (th) { th.Grown = it.Grown; th.BornY = it.At.y; } }
        void KeptTaken(ItemThing t)
        {
            var s = KeptStoreNow; if (s == null || t.Grown == 0) return; // laid by hand with kept.made off: no row
            if (KeptId.IsMade(t.Grown)) { s.End(t.Grown, KeptNow); KeptLaidEnded++; return; } // KEPT-2: a laid thing taken: into the pack, its row ends
            long t0 = System.Diagnostics.Stopwatch.GetTimestamp(); s.MarkGone(t.Grown, ItemIds.Layer, KeptId.Name(t.Id), t.At.x, t.BornY, t.At.y, KeptNow); KeptMs += KeptSince(t0);
        }

        // ---- today's list comes in with a page / a load ----
        void KeptEnsure(KeptStore s, TakenThing t)
        {
            if (t.Cx == ByHandCell) return;
            bool known = idOfHash.TryGetValue(t.IdHash, out var id); uint kind = known ? KeptId.Name(id) : (uint)t.IdHash;
            if (keptDropped.Contains(KeptKey(kind, t.X, t.Z))) return;
            keptBuf.Clear(); s.BornAt(t.X, t.Z, keptBuf);
            foreach (var r in keptBuf) if (r.Layer == ItemIds.Layer && r.Is(KeptState.Gone) && (r.Kind & 0xFFFFFF) == (kind & 0xFFFFFF)) return;
            var row = s.AddWaiting(ItemIds.Layer, kind, known ? KeptState.Gone : KeptState.Gone | KeptState.Kind24, t.X, float.NaN, t.Z, KeptNow); row.Count = 0;
            keptDirty = true;
        }
        void KeptPageIn(float[] a, Rect page)
        {
            var s = KeptStoreNow; if (s == null) return;
            long t0 = System.Diagnostics.Stopwatch.GetTimestamp(); foreach (var t in Decode(a)) KeptEnsure(s, t);
            keptPagesIn.Add(page); KeptSeen(s, page); KeptMs += KeptSince(t0);
        }
        // the rows born on a page that has come in are on today's list from now on (or they are a difference)
        void KeptSeen(KeptStore s, Rect page)
        {
            keptBuf.Clear(); s.BornInRect(page.xMin, page.yMin, page.xMax, page.yMax, keptBuf);
            foreach (var r in keptBuf) r.FromFile = false;
        }
        // KEPT-SEED-1 (joint-15): another seed in the same Play: the old land's dropped rows and pages are not this land's
        void KeptNewSeed() { keptDropped.Clear(); keptPagesIn.Clear(); }
        public int KeptDroppedKeys => keptDropped.Count; public int KeptPagesKept => keptPagesIn.Count; // for the checks
        /// <summary>For the checks: what pairing a cell and a page coming in leave behind, without a land</summary>
        public void KeptRememberForCheck(uint kind, float x, float z, Rect page) { keptDropped.Add(KeptKey(kind, x, z)); keptPagesIn.Add(page); }
        void KeptReloading()
        {
            var s = KeptStoreNow; if (s == null) return;
            s.RemoveLayer(ItemIds.Layer); keptDropped.Clear(); keptPagesIn.Clear();
        }
        // the save's things section replaced the store's rows: put back what the pages gave since the load began
        void KeptOnLoaded()
        {
            if (!this) return; var s = KeptStoreNow; if (s == null) return;
            if (idOfHash.Count == 0 && Table != null) foreach (var r in Table.rows) idOfHash[IdHash(r.id)] = r.id;
            foreach (var t in takenAt.Values) KeptEnsure(s, t);
            foreach (var page in keptPagesIn) KeptSeen(s, page);
            keptDirty = true;
        }

        // ---- KEPT-2 (switch kept.made): a thing laid by hand is a MADE thing: a made id and a row, from the maker of the moment ----
        public int KeptLaidMade, KeptLaidEnded;
        void KeptLaid(ItemThing th, float y, float yaw)
        {
            var s = KeptWorld.MadeOn ? KeptStoreNow : null; if (s == null || !th) return;
            var row = s.Make(KeptWorld.MakerNow, KeptId.Name(th.Id), th.At.x, y, th.At.y, yaw, 1, KeptNow); row.SetPart(KeptRow.PartLaid, th.Member);
            th.Grown = row.Id; th.BornY = y; KeptLaidMade++;
        }
        void KeptUnlaid(ItemThing th) { var s = KeptWorld.MadeOn ? KeptStoreNow : null; if (s != null && th && KeptId.IsMade(th.Grown) && s.End(th.Grown, KeptNow)) KeptLaidEnded++; }
        // the laid things that lie against their rows. A thing without a row (laid before the switch, or the rows came from a save)
        // takes the free row of its kind within 5 cm, or a new one; a row without a thing ends (today a load does not lay the save's
        // things again: the host lays its own set)
        void KeptLaidLook(ref KeptDiff d)
        {
            var s = KeptWorld.MadeOn ? KeptStoreNow : null; if (s == null) return;
            var claimed = new HashSet<ulong>(); var late = new List<ItemThing>();
            foreach (var th in ByHand)
            {
                if (!th) continue; d.Laid++;
                if (KeptId.IsMade(th.Grown) && s.TryGet(th.Grown, out var row) && row.Has(KeptRow.PartLaid) && claimed.Add(row.Id)) d.LaidSame++; else late.Add(th);
            }
            foreach (var th in late)
            {
                uint kind = KeptId.Name(th.Id); KeptRow best = null; float bestD = KeptPair.PairM * KeptPair.PairM;
                keptBuf.Clear(); s.InRect(th.At.x - KeptPair.PairM, th.At.y - KeptPair.PairM, th.At.x + KeptPair.PairM, th.At.y + KeptPair.PairM, keptBuf);
                foreach (var r in keptBuf) { if (!r.Has(KeptRow.PartLaid) || r.Kind != kind || claimed.Contains(r.Id)) continue; float dd = (r.X - th.At.x) * (r.X - th.At.x) + (r.Z - th.At.y) * (r.Z - th.At.y); if (dd <= bestD) { bestD = dd; best = r; } }
                if (best != null) { th.Grown = best.Id; claimed.Add(best.Id); d.LaidPaired++; }
                else { var p = th.transform.position; var row = s.Make(KeptId.WorldMaker, kind, th.At.x, p.y, th.At.y, th.transform.eulerAngles.y, 1, KeptNow); row.SetPart(KeptRow.PartLaid, th.Member); th.Grown = row.Id; claimed.Add(row.Id); d.LaidLate++; }
            }
            var gone = new List<ulong>(); foreach (var r in s.Rows) if (r.Has(KeptRow.PartLaid) && !claimed.Contains(r.Id)) gone.Add(r.Id);
            foreach (ulong id in gone) { s.End(id, KeptNow); d.LaidEnded++; }
        }

        // ---- the compare (at every save, and when a check asks) ----
        void KeptOnSaving()
        {
            if (KeptStoreNow == null) return;
            long t0 = System.Diagnostics.Stopwatch.GetTimestamp(); KeptTick(); KeptLast = KeptCompare(); KeptCompares++; KeptCompareMs += KeptSince(t0);
            if (KeptLast.Differences > 0) { KeptDiffSaves++; Debug.LogWarning($"KEPT items: the store and today's list differ: {KeptLast}; first: {KeptLast.First}"); }
        }
        public KeptDiff KeptCompare()
        {
            var d = new KeptDiff(); var s = KeptStoreNow; if (s == null) return d;
            var by = new Dictionary<(uint, int, int), List<KeptRow>>();
            foreach (var r in s.Rows)
            {
                if (!r.Grown || r.Layer != ItemIds.Layer || !r.Is(KeptState.Gone)) continue;
                d.Rows++; if (!r.Paired) d.Waiting++;
                var k = KeptKey(r.Kind, r.BornX, r.BornZ); if (!by.TryGetValue(k, out var l)) by[k] = l = new List<KeptRow>(); l.Add(r);
            }
            float cm = Table.cellM;
            foreach (var t in takenAt.Values)
            {
                if (t.Cx == ByHandCell) { d.ByHand++; continue; }
                d.Listed++;
                var k = KeptKey((uint)t.IdHash, t.X, t.Z);
                if (!by.TryGetValue(k, out var l) || l.Count == 0)
                {
                    if (keptDropped.Contains(k)) d.NoLongerGrows++;
                    else { d.OnlyList++; d.First ??= $"on the list only: {(idOfHash.TryGetValue(t.IdHash, out var n) ? n : "?" + t.IdHash)} at {t.X:0.00}, {t.Z:0.00}"; }
                    continue;
                }
                var row = l[l.Count - 1]; l.RemoveAt(l.Count - 1); d.Same++;
                // the row's id against the thing today's key names, where the cell is made
                var cell = new Vector2Int(ItemIds.Square(t.X, cm), ItemIds.Square(t.Z, cm));
                if (row.Paired && keptBorn.TryGetValue(cell, out var b) && KeptKindOf(t.IdHash, out uint kind) && b.ByOwner.TryGetValue((t.Cx, t.Cz, kind, t.K, t.Member), out ulong id) && id != row.Id && !KeptTwin(b, row, id))
                { d.IdWrong++; d.Same--; d.First ??= $"wrong id: {t.Cx}:{t.Cz} spot {t.K}.{t.Member} at {t.X:0.00}, {t.Z:0.00} is {id:X16}, its row holds {row.Id:X16}"; }
            }
            foreach (var l in by.Values) foreach (var r in l)
            {
                if (r.FromFile && !(T.Ground != null && T.Ground.Contains(r.BornX, r.BornZ))) d.Far++; // its page is not in: today's list cannot hold it yet
                else { d.OnlyStore++; d.First ??= $"in the store only: kind {r.Kind:X8} at {r.BornX:0.00}, {r.BornZ:0.00}, id {r.Id:X16}"; }
            }
            KeptLaidLook(ref d);
            return d;
        }
        bool KeptKindOf(int hash, out uint kind) { kind = 0; if (!idOfHash.TryGetValue(hash, out var id)) { if (idOfHash.Count == 0 && Table != null) foreach (var r in Table.rows) idOfHash[IdHash(r.id)] = r.id; if (!idOfHash.TryGetValue(hash, out id)) return false; } kind = KeptId.Name(id); return true; }
        // two things equal in every number (kind and exact birth place) may hold each other's id: which is which cannot be seen
        static bool KeptTwin(ItemIds.Born b, KeptRow row, ulong id)
        {
            foreach (var t in b.Things) if (t.Id == id) return t.Kind == row.Kind && t.X == row.BornX && t.Z == row.BornZ;
            return false;
        }
    }
}
