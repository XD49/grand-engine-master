using System;
using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Place
{
    public sealed class Placed
    {
        public PlaceRule Rule; public readonly List<Vector2> At = new List<Vector2>(); public readonly List<string> Dropped = new List<string>(); // the wishes given up, in order
        public readonly List<PlaceSpot> Spots = new List<PlaceSpot>(); // At with their numbers
        public int MustsAsked, WaysAsked; public bool KeyShort => At.Count < Rule.Key;
        internal Vector2[] All; internal int[] Order; internal sbyte[] Ok; internal Func<Vector2, bool> Must; // every spot of the row: a place that comes back is taken from the rest, in the same order
        internal bool Passes(int k) { if (Ok[k] == 0) { MustsAsked++; Ok[k] = (sbyte)(Must(All[k]) ? 1 : -1); } return Ok[k] > 0; }

        /// <summary>See Places.NextSpare. The musts and the spacing hold, the wishes are not asked</summary>
        public bool NextSpare(Vector2 him, float notNearM, ICollection<int> used, out PlaceSpot spot)
        {
            spot = default; float apart = Rule.ApartM * Rule.ApartM, near = notNearM * notNearM;
            foreach (int k in Order)
            {
                var p = All[k]; if (Ok[k] < 0 || (p - him).sqrMagnitude < near) continue; bool free = true;
                foreach (int u in used) if (u == k || u >= 0 && u < All.Length && (All[u] - p).sqrMagnitude < apart) { free = false; break; }
                if (free && Passes(k)) { spot = new PlaceSpot { Row = Rule.Id, Id = k, At = p }; return true; }
            }
            return false;
        }
    }

    /// <summary>The choice alone: spots and ranks from the seed, the row's musts, its spacing, its wishes. Knows no land: the caller answers must (the whole of it for one spot) and way (steepest step of the straight way from the row's point; may stop at the first over the given degrees)</summary>
    public static class PlaceChooser
    {
        // 0 to 1 from whole numbers. A row is known by its id, never by its line, so another row or another order changes no place
        static uint Mix(uint h, uint q) { unchecked { h = (h ^ q) * 16777619u; h ^= h >> 13; h *= 1540483477u; h ^= h >> 15; return h; } }
        static uint Salt(string id) { uint h = 2166136261u; foreach (char c in id) h = Mix(h, c); return h; }
        static float H01(int seed, uint row, int k, uint draw) => (Mix(Mix(Mix(Mix(2166136261u, unchecked((uint)seed)), row), (uint)k), draw) >> 8) / 16777216f;

        public static Vector2 Spot(PlaceRule r, int seed, Vector2 from, int k)
        {
            uint s = Salt(r.Id); float a = H01(seed, s, k, 1) * 2f * Mathf.PI, d = Mathf.Sqrt(Mathf.Lerp(r.FromMinM * r.FromMinM, r.FromMaxM * r.FromMaxM, H01(seed, s, k, 2)));
            return new Vector2(from.x + Mathf.Sin(a) * d, from.y + Mathf.Cos(a) * d);
        }

        public static Placed Choose(PlaceRule r, int seed, Vector2 from, Func<Vector2, bool> must, Func<Vector2, float, float> way)
        {
            int n = r.Tries; uint salt = Salt(r.Id); var at = new Vector2[n]; var rank = new float[n]; var order = new int[n];
            for (int k = 0; k < n; k++) { at[k] = Spot(r, seed, from, k); rank[k] = H01(seed, salt, k, 3); order[k] = k; }
            Array.Sort(order, (a, b) => rank[a] != rank[b] ? rank[a].CompareTo(rank[b]) : a.CompareTo(b));
            var ok = new sbyte[n]; var res = new Placed { Rule = r, All = at, Order = order, Ok = ok, Must = must }; var ways = new float[n]; for (int k = 0; k < n; k++) ways[k] = -1f; int bestDrop = 0;
            for (int drop = 0; drop <= r.Wishes.Count; drop++) // all wishes, then without the first, and so on; never without a must
            {
                var won = new List<Vector2>(); var ids = new List<int>();
                foreach (int k in order)
                {
                    if (won.Count >= r.Count) break; if (ok[k] < 0) continue; var p = at[k]; bool free = true;
                    foreach (var w in won) if ((p - w).sqrMagnitude < r.ApartM * r.ApartM) { free = false; break; }
                    for (int i = drop; free && i < r.Wishes.Count; i++) if (r.Wishes[i].Kind == "turn") foreach (var w in won) if (Vector2.Angle(p - from, w - from) < r.Wishes[i].Value) { free = false; break; }
                    if (!free) continue;
                    if (!res.Passes(k)) continue;
                    for (int i = drop; free && i < r.Wishes.Count; i++) if (r.Wishes[i].Kind == "way") { if (ways[k] < 0f) { res.WaysAsked++; ways[k] = way(p, r.Wishes[i].Value); } if (ways[k] > r.Wishes[i].Value) free = false; }
                    if (free) { won.Add(p); ids.Add(k); }
                }
                if (drop == 0 || won.Count > res.At.Count) { res.At.Clear(); res.At.AddRange(won); res.Spots.Clear(); foreach (int k in ids) res.Spots.Add(new PlaceSpot { Row = r.Id, Id = k, At = at[k] }); bestDrop = drop; } // a wish is given up only when that places more
                if (res.At.Count >= r.Count) break;
            }
            for (int i = 0; i < bestDrop; i++) res.Dropped.Add(r.Wishes[i].Word); return res;
        }
    }
}
