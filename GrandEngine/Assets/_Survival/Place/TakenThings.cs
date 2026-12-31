using System.Collections.Generic;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Place
{
    /// <summary>
    /// What he took from the ground and when, saved with the world: one list for everything that comes back (bushes, sticks, rocks). Whose switch is on calls it; with no caller nothing is hooked and not one byte is saved.
    ///   TakenThings.Use(ground)                        at the start, as soon as the ground stands (before a load reads its pages). Again with the same ground: nothing happens. Another ground is another world: the list starts empty. A new game on the same ground: Use(null), then Use(ground)
    ///   TakenThings.Take(kind, id, x, z)               he took it (or picked it empty), now. x, z: where it lies by the seed
    ///   TakenThings.IsGone(kind, id, backDays, dayS)   ask when it is about to be laid. True: leave it out (or stand the bush there empty). False: it lies there; when it was taken long enough ago its entry is gone with this answer. backDays 0: never comes back
    ///   TakenThings.DaysLeft(kind, id, backDays, dayS) the same as a number, changes nothing: 0 = it is there
    /// kind: the thing's name (berry_bush). id: its number by the seed, the same on every machine and after every load: the spot's Id, or TakenThings.Id(cellX, cellZ, n) for a thing of a cell. back_days is asked, not saved, so a new number counts for old saves too.
    /// Kept in the ground's own pages (Page.Extra), like Items/ItemsKeep: an older save has no such entry and loads as it did, an older build carries the entry along unread.
    /// </summary>
    public static class TakenThings
    {
        public const string PageKey = "taken"; const int Per = 9; const double Big = 4096.0; const ulong Low16 = 0xFFFF;
        struct Gone { public int Kind; public ulong Id; public float X, Z; public double AtS; }
        static readonly Dictionary<(int, ulong), Gone> list = new Dictionary<(int, ulong), Gone>(); static GroundData ground;
        public static int Count => list.Count; public static bool InUse => ground != null;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() => Use(null);

        /// <summary>A number for the n-th thing of a cell. Cells to 8 million either way, n to 65,535</summary>
        public static ulong Id(int cellX, int cellZ, int n) => (ulong)(uint)(cellX & 0xFFFFFF) << 40 | (ulong)(uint)(cellZ & 0xFFFFFF) << 16 | (ulong)(uint)n & Low16;
        static int Kind(string s) { unchecked { uint h = 2166136261u; foreach (char c in s) h = (h ^ c) * 16777619u; return (int)(h & 0xFFFFFF); } } // 24 bits: exact in a float

        public static void Use(GroundData g)
        {
            if (g == ground) return; if (ground != null) { ground.PageExported -= Out; ground.PageImported -= In; ground.Reloading -= list.Clear; }
            list.Clear(); ground = g; if (g != null) { g.PageExported += Out; g.PageImported += In; g.Reloading += list.Clear; }
        }
        public static void Take(string kind, ulong id, float x, float z) { if (ground == null) { Debug.LogError($"TAKEN: {kind} {id} is not kept, nobody called TakenThings.Use"); return; } int k = Kind(kind); list[(k, id)] = new Gone { Kind = k, Id = id, X = x, Z = z, AtS = ground.PlayTime }; }
        public static double DaysLeft(string kind, ulong id, float backDays, float dayS)
        {
            if (!list.TryGetValue((Kind(kind), id), out var t)) return 0.0; if (backDays <= 0f) return double.PositiveInfinity;
            return System.Math.Max(0.0, backDays - (ground.PlayTime - t.AtS) / Mathf.Max(1f, dayS));
        }
        public static bool IsGone(string kind, ulong id, float backDays, float dayS) { if (DaysLeft(kind, id, backDays, dayS) > 0.0) return true; list.Remove((Kind(kind), id)); return false; }

        /// <summary>When it was taken, in the ground's play seconds; false: it is not in the list</summary>
        public static bool TakenAt(string kind, ulong id, out double atS) { bool on = list.TryGetValue((Kind(kind), id), out var t); atS = t.AtS; return on; }

        static void Out(GroundData.Page page, int i0, int j0)
        {
            if (list.Count == 0) return; float x0 = ground.Origin.x + i0 * ground.Cell, z0 = ground.Origin.y + j0 * ground.Cell, x1 = x0 + page.W * ground.Cell, z1 = z0 + page.H * ground.Cell; List<float> a = null;
            foreach (var t in list.Values)
            {
                if (t.X < x0 || t.X >= x1 || t.Z < z0 || t.Z >= z1) continue; double hi = System.Math.Floor(t.AtS / Big); a ??= new List<float>();
                a.Add(t.Kind); for (int k = 48; k >= 0; k -= 16) a.Add(t.Id >> k & Low16); a.Add(t.X); a.Add(t.Z); a.Add((float)hi); a.Add((float)(t.AtS - hi * Big)); // the time in two parts: exact to a millisecond after any length of play
            }
            if (a == null) return; (page.Extra ??= new Dictionary<string, float[]>())[PageKey] = a.ToArray(); page.Changed = true;
        }
        static void In(GroundData.Page page, int i0, int j0)
        {
            if (page.Extra == null || !page.Extra.TryGetValue(PageKey, out var a)) return;
            for (int k = 0; k + Per <= a.Length; k += Per)
            {
                var t = new Gone { Kind = (int)a[k], X = a[k + 5], Z = a[k + 6], AtS = a[k + 7] * Big + a[k + 8] }; for (int q = 1; q <= 4; q++) t.Id = t.Id << 16 | (ulong)a[k + q];
                if (!list.TryGetValue((t.Kind, t.Id), out var had) || had.AtS < t.AtS) list[(t.Kind, t.Id)] = t; // an old page never overwrites a later taking
            }
        }
    }
}
