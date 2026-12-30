using System;
using System.Collections.Generic;

namespace GE.Survival.Kept
{
    // a thing the seed grows, as the id maker sees it: its kind and its exact birth place. Id is filled by KeptPair.Ids.
    public struct GrownThing { public ulong Id; public uint Kind; public float X, Y, Z; }

    // KEPT-1 (design section 2): the rank that tells equal things in one 0.25 m cell apart, and the pairing of the store's grown rows
    // with the things this PC grows. The id is the quick key, the birth place is the check.
    public static class KeptPair
    {
        public const float PairM = 0.05f; // a row and its thing may lie this far apart (another PC's rounding, a later update)

        // Fills Id for every thing. The rank counts the EQUAL things (same kind) born in the same 0.25 m cell, in the order of their
        // exact birth place: x, then z, then height. The list must hold every thing born in the cells that matter (a cell that is only
        // partly in the list gets ranks that mean nothing: the caller throws those things away). The order of the list does not matter.
        public static void Ids(uint layer, IList<GrownThing> things)
        {
            int n = things.Count; var order = new int[n]; for (int k = 0; k < n; k++) order[k] = k;
            Array.Sort(order, (a, b) =>
            {
                var p = things[a]; var q = things[b]; int c = p.Kind.CompareTo(q.Kind); if (c != 0) return c;
                c = KeptId.CellOf(p.X).CompareTo(KeptId.CellOf(q.X)); if (c != 0) return c;
                c = KeptId.CellOf(p.Z).CompareTo(KeptId.CellOf(q.Z)); if (c != 0) return c;
                c = p.X.CompareTo(q.X); if (c != 0) return c; c = p.Z.CompareTo(q.Z); if (c != 0) return c; c = p.Y.CompareTo(q.Y); if (c != 0) return c;
                return a.CompareTo(b); // the same in every number: which is which cannot be seen
            });
            int rank = 0;
            for (int k = 0; k < n; k++)
            {
                var t = things[order[k]]; int cx = KeptId.CellOf(t.X), cz = KeptId.CellOf(t.Z);
                if (k > 0) { var was = things[order[k - 1]]; rank = was.Kind == t.Kind && KeptId.CellOf(was.X) == cx && KeptId.CellOf(was.Z) == cz ? rank + 1 : 0; }
                t.Id = KeptId.Grown(layer, t.Kind, cx, cz, rank); things[order[k]] = t;
            }
        }

        public struct Result { public int Rows, Paired, NewId, Dropped, CutLoose; }

        // Pairs the waiting grown rows of one layer born inside the rectangle with the things grown there, one to one, each row with
        // the nearest free thing of its kind in its own 0.25 m cell and the 8 around it, within PairM. `things`: every thing born in
        // the rectangle and at least PairM round it, with its id. A paired row takes the id this PC works out. A row with no thing:
        // a taken one is dropped (the thing no longer grows; `dropped` gets it), a changed one stands by itself from now on.
        // skip: kinds this PC does not grow right now (hidden by the scene): their rows wait.
        public static Result Pair(KeptStore store, uint layer, float xMin, float zMin, float xMax, float zMax, IReadOnlyList<GrownThing> things, Func<uint, bool> skip = null, List<KeptRow> dropped = null)
        {
            var res = new Result(); var all = new List<KeptRow>(); store.BornInRect(xMin, zMin, xMax, zMax, all);
            var rows = new List<KeptRow>();
            foreach (var r in all) if (r.Layer == layer && !r.Paired && !r.Is(KeptState.Kind24) && (skip == null || !skip(r.Kind))) rows.Add(r);
            res.Rows = rows.Count; if (rows.Count == 0) return res;
            // the free things, by kind and cell
            var free = new Dictionary<(uint, int, int), List<int>>();
            for (int k = 0; k < things.Count; k++)
            {
                var t = things[k]; if (store.TryGet(t.Id, out var has) && has.Paired && has.Layer == layer) continue; // its row is there already
                var key = (t.Kind, KeptId.CellOf(t.X), KeptId.CellOf(t.Z)); if (!free.TryGetValue(key, out var l)) free[key] = l = new List<int>(); l.Add(k);
            }
            var cand = new List<(float d, int row, int thing)>();
            for (int i = 0; i < rows.Count; i++)
            {
                var r = rows[i]; int cx = KeptId.CellOf(r.BornX), cz = KeptId.CellOf(r.BornZ);
                for (int dz = -1; dz <= 1; dz++) for (int dx = -1; dx <= 1; dx++)
                {
                    if (!free.TryGetValue((r.Kind, cx + dx, cz + dz), out var l)) continue;
                    foreach (int k in l)
                    {
                        var t = things[k]; float ax = t.X - r.BornX, az = t.Z - r.BornZ, ay = float.IsNaN(r.BornY) ? 0f : t.Y - r.BornY;
                        float d = (float)Math.Sqrt((double)ax * ax + (double)az * az + (double)ay * ay);
                        if (d <= PairM) cand.Add((d, i, k));
                    }
                }
            }
            cand.Sort((a, b) =>
            {
                int c = a.d.CompareTo(b.d); if (c != 0) return c;
                c = Order(rows[a.row], rows[b.row]); if (c != 0) return c;
                return things[a.thing].Id.CompareTo(things[b.thing].Id);
            });
            var rowDone = new bool[rows.Count]; var thingDone = new HashSet<int>(); var pairs = new List<(KeptRow, GrownThing)>();
            foreach (var c in cand)
            {
                if (rowDone[c.row] || !thingDone.Add(c.thing)) continue;
                rowDone[c.row] = true; pairs.Add((rows[c.row], things[c.thing]));
            }
            // all at once: first every paired row lets go of its old id, then each takes its own (two rows may swap)
            foreach (var (r, t) in pairs) if (r.Id != t.Id) { res.NewId++; store.Rekey(r, Parked(store, r)); }
            foreach (var (r, t) in pairs)
            {
                store.Rekey(r, t.Id); r.Paired = true; res.Paired++;
                if (float.IsNaN(r.BornY)) { r.BornY = t.Y; if (float.IsNaN(r.Y)) r.Y = t.Y; }
            }
            for (int i = 0; i < rows.Count; i++)
            {
                if (rowDone[i]) continue; var r = rows[i];
                if ((r.State & ~KeptState.Born) == KeptState.Gone) { store.Remove(r.Id); res.Dropped++; dropped?.Add(r); }
                else { store.CutLoose(r); res.CutLoose++; }
            }
            return res;
        }
        // a free id to stand on for a moment
        static ulong Parked(KeptStore store, KeptRow r) { ulong id = KeptId.Made(KeptId.WaitingMaker, KeptId.LastCounter); while (store.TryGet(id, out _)) id--; return id; }
        static int Order(KeptRow a, KeptRow b)
        {
            int c = a.BornX.CompareTo(b.BornX); if (c != 0) return c; c = a.BornZ.CompareTo(b.BornZ); if (c != 0) return c;
            return a.BornY.CompareTo(b.BornY);
        }
    }
}
