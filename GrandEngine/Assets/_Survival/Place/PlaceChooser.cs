using System;
using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Place
{
    public sealed class Placed
    {
        public PlaceRule Rule; public readonly List<Vector2> At = new List<Vector2>(); public readonly List<string> Dropped = new List<string>(); // the wishes given up, in order
        public readonly List<PlaceSpot> Spots = new List<PlaceSpot>(); // At with their numbers
        public int Wanted, MustsAsked, WaysAsked, Outside; /* how many of At (the last ones) came from outside the row's ground */ public bool KeyShort => At.Count < Rule.Key;
        internal Vector2[] All; internal int[] Order; internal sbyte[] Ok; internal Func<Vector2, bool> Must; // every spot of the row: a place that comes back is taken from the rest, in the same order
        internal int Seed; internal PlaceSpot SpotOf(int k) => new PlaceSpot { Row = Rule.Id, Id = k, At = All[k], TurnDeg = PlaceChooser.Turn(Rule, Seed, k) };
        internal void Add(Vector2 p) // a place that is none of the seed's spots: it gets the next number, and stands last in the list
        {
            int k = All.Length; Array.Resize(ref All, k + 1); Array.Resize(ref Ok, k + 1); Array.Resize(ref Order, k + 1); All[k] = p; Ok[k] = 1; Order[k] = k; At.Add(p); Spots.Add(SpotOf(k)); Outside++;
        }
        internal bool Passes(int k) { if (Ok[k] == 0) { MustsAsked++; Ok[k] = (sbyte)(Must(All[k]) ? 1 : -1); } return Ok[k] > 0; }

        /// <summary>See Places.NextSpare. The musts and the spacing hold, the wishes are not asked</summary>
        public bool NextSpare(Vector2 him, float notNearM, ICollection<int> used, out PlaceSpot spot)
        {
            spot = default; float apart = Rule.ApartM * Rule.ApartM, near = notNearM * notNearM;
            foreach (int k in Order)
            {
                var p = All[k]; if (Ok[k] < 0 || (p - him).sqrMagnitude < near) continue; bool free = true;
                foreach (int u in used) if (u == k || u >= 0 && u < All.Length && (All[u] - p).sqrMagnitude < apart) { free = false; break; }
                if (free && Passes(k)) { spot = SpotOf(k); return true; }
            }
            return false;
        }
        /// <summary>See Places.Next. The musts hold; the spacing is asked of used, the wishes are not asked</summary>
        public bool Next(ref int from, IReadOnlyList<Vector2> used, Vector2? him, float awayM, float apartM, out Vector2 at)
        {
            float apart = Mathf.Max(Rule.ApartM, apartM); apart *= apart;
            for (int i = Mathf.Max(0, from); i < Order.Length; i++)
            {
                int k = Order[i]; var p = All[k]; if (Ok[k] < 0 || him.HasValue && (p - him.Value).sqrMagnitude < awayM * awayM) continue; bool free = true;
                for (int u = 0; free && u < used.Count; u++) free = (used[u] - p).sqrMagnitude >= apart;
                if (free && Passes(k)) { at = p; from = i + 1; return true; }
            }
            at = default; return false;
        }
    }

    /// <summary>The choice alone: spots and ranks from the seed, the row's musts, its spacing, its wishes. Knows no land: the caller answers must (the whole of it for one spot) and way (steepest step of the straight way from the row's point; may stop at the first over the given degrees)</summary>
    public static class PlaceChooser
    {
        // 0 to 1 from whole numbers. A row is known by its id, never by its line, so another row or another order changes no place
        static uint Mix(uint h, uint q) { unchecked { h = (h ^ q) * 16777619u; h ^= h >> 13; h *= 1540483477u; h ^= h >> 15; return h; } }
        internal static uint Salt(string id) { uint h = 2166136261u; foreach (char c in id) h = Mix(h, c); return h; }
        internal static float H01(int seed, uint row, int x, int z, uint draw) => (Mix(Mix(Mix(Mix(Mix(2166136261u, unchecked((uint)seed)), row), unchecked((uint)x)), unchecked((uint)z)), draw) >> 8) / 16777216f;
        static float H01(int seed, uint row, int k, uint draw) => (Mix(Mix(Mix(Mix(2166136261u, unchecked((uint)seed)), row), (uint)k), draw) >> 8) / 16777216f;

        public static float Turn(PlaceRule r, int seed, int k) => H01(seed, Salt(r.Id), k, 4) * 360f;
        /// <summary>Spot k of a row whose ring lies round several points: they take turns</summary>
        public static Vector2 Spot(PlaceRule r, int seed, IReadOnlyList<Vector2> from, int k) => Spot(r, seed, from[k % from.Count], k);
        /// <summary>How many places the row gets: count, or for a row with a rate that many for each km2 of its ground in the ring (share: how much of the ring is that ground), never under key, never over count</summary>
        public static int HowMany(PlaceRule r, float share) => r.PerKm2 <= 0f ? r.Count : Mathf.Clamp(Mathf.RoundToInt(r.PerKm2 * share * Mathf.PI * (r.FromMaxM * r.FromMaxM - r.FromMinM * r.FromMinM) * 1e-6f), r.Key, r.Count);

        public static Vector2 Spot(PlaceRule r, int seed, Vector2 from, int k)
        {
            uint s = Salt(r.Id); float a = H01(seed, s, k, 1) * 2f * Mathf.PI, d = Mathf.Sqrt(Mathf.Lerp(r.FromMinM * r.FromMinM, r.FromMaxM * r.FromMaxM, H01(seed, s, k, 2)));
            return new Vector2(from.x + Mathf.Sin(a) * d, from.y + Mathf.Cos(a) * d);
        }

        /// <summary>The cells between min and max from the nearest of the points, the nearest first, equally near ones by their number: the same order on every machine</summary>
        public static List<Vector2> NearestFirst(List<(int Cell, Vector2 At)> cells, IReadOnlyList<Vector2> from, float minM, float maxM)
        {
            var l = new List<(double D, int Cell, Vector2 At)>();
            foreach (var c in cells) { double d = double.MaxValue; foreach (var f in from) { double x = (double)c.At.x - f.x, z = (double)c.At.y - f.y; d = Math.Min(d, x * x + z * z); } if (d >= (double)minM * minM && d <= (double)maxM * maxM) l.Add((d, c.Cell, c.At)); }
            l.Sort((a, b) => a.D != b.D ? a.D.CompareTo(b.D) : a.Cell.CompareTo(b.Cell)); return l.ConvertAll(c => c.At);
        }
        /// <summary>Outside a row's ground (beyond_m): the first of the cells that pass, until as many stand as wanted. The spacing is asked, the wishes are not</summary>
        public static void Beyond(Placed res, List<Vector2> nearestFirst, Func<Vector2, bool> must)
        {
            float apart = res.Rule.ApartM * res.Rule.ApartM;
            foreach (var p in nearestFirst)
            {
                if (res.At.Count >= res.Wanted) return; bool free = true; foreach (var w in res.At) if ((p - w).sqrMagnitude < apart) { free = false; break; }
                if (free && must(p)) res.Add(p);
            }
        }

        public static Placed Choose(PlaceRule r, int seed, Vector2 from, Func<Vector2, bool> must, Func<Vector2, float, float> way) => Choose(r, seed, new[] { from }, r.Count, must, (_, p, over) => way(p, over));
        /// <summary>from: the points the ring lies round, one or more; count: how many are wanted (HowMany)</summary>
        public static Placed Choose(PlaceRule r, int seed, IReadOnlyList<Vector2> from, int count, Func<Vector2, bool> must, Func<Vector2, Vector2, float, float> way)
        {
            if (from.Count == 0) return new Placed { Rule = r, Seed = seed, Wanted = count, All = new Vector2[0], Order = new int[0], Ok = new sbyte[0], Must = must };
            int n = r.Tries; uint salt = Salt(r.Id); var at = new Vector2[n]; var rank = new float[n]; var order = new int[n];
            for (int k = 0; k < n; k++) { at[k] = Spot(r, seed, from, k); rank[k] = H01(seed, salt, k, 3); order[k] = k; }
            Array.Sort(order, (a, b) => rank[a] != rank[b] ? rank[a].CompareTo(rank[b]) : a.CompareTo(b));
            var ok = new sbyte[n]; var res = new Placed { Rule = r, Seed = seed, Wanted = count, All = at, Order = order, Ok = ok, Must = must }; var ways = new float[n]; for (int k = 0; k < n; k++) ways[k] = -1f; int bestDrop = 0;
            for (int drop = 0; drop <= r.Wishes.Count; drop++) // all wishes, then without the first, and so on; never without a must
            {
                var won = new List<Vector2>(); var ids = new List<int>();
                foreach (int k in order)
                {
                    if (won.Count >= count) break; if (ok[k] < 0) continue; var p = at[k]; bool free = true;
                    foreach (var w in won) if ((p - w).sqrMagnitude < r.ApartM * r.ApartM) { free = false; break; }
                    for (int i = drop; free && i < r.Wishes.Count; i++) if (r.Wishes[i].Kind == "turn") foreach (var w in won) if (Vector2.Angle(p - from[k % from.Count], w - from[k % from.Count]) < r.Wishes[i].Value) { free = false; break; }
                    if (!free) continue;
                    if (!res.Passes(k)) continue;
                    for (int i = drop; free && i < r.Wishes.Count; i++) if (r.Wishes[i].Kind == "way") { if (ways[k] < 0f) { res.WaysAsked++; ways[k] = way(from[k % from.Count], p, r.Wishes[i].Value); } if (ways[k] > r.Wishes[i].Value) free = false; }
                    if (free) { won.Add(p); ids.Add(k); }
                }
                if (drop == 0 || won.Count > res.At.Count) { res.At.Clear(); res.At.AddRange(won); res.Spots.Clear(); foreach (int k in ids) res.Spots.Add(res.SpotOf(k)); bestDrop = drop; } // a wish is given up only when that places more
                if (res.At.Count >= count) break;
            }
            for (int i = 0; i < bestDrop; i++) res.Dropped.Add(r.Wishes[i].Word); return res;
        }
    }
}
