using System;
using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Place
{
    public sealed class Placed
    {
        public PlaceRule Rule; public readonly List<Vector2> At = new List<Vector2>(); public readonly List<string> Dropped = new List<string>(); // the wishes given up, in order
        public int MustsAsked, WaysAsked; public bool KeyShort => At.Count < Rule.Key;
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
            var res = new Placed { Rule = r }; var ok = new sbyte[n]; var ways = new float[n]; for (int k = 0; k < n; k++) ways[k] = -1f; int bestDrop = 0;
            for (int drop = 0; drop <= r.Wishes.Count; drop++) // all wishes, then without the first, and so on; never without a must
            {
                var won = new List<Vector2>();
                foreach (int k in order)
                {
                    if (won.Count >= r.Count) break; if (ok[k] < 0) continue; var p = at[k]; bool free = true;
                    foreach (var w in won) if ((p - w).sqrMagnitude < r.ApartM * r.ApartM) { free = false; break; }
                    for (int i = drop; free && i < r.Wishes.Count; i++) if (r.Wishes[i].Kind == "turn") foreach (var w in won) if (Vector2.Angle(p - from, w - from) < r.Wishes[i].Value) { free = false; break; }
                    if (!free) continue;
                    if (ok[k] == 0) { res.MustsAsked++; ok[k] = (sbyte)(must(p) ? 1 : -1); if (ok[k] < 0) continue; }
                    for (int i = drop; free && i < r.Wishes.Count; i++) if (r.Wishes[i].Kind == "way") { if (ways[k] < 0f) { res.WaysAsked++; ways[k] = way(p, r.Wishes[i].Value); } if (ways[k] > r.Wishes[i].Value) free = false; }
                    if (free) won.Add(p);
                }
                if (drop == 0 || won.Count > res.At.Count) { res.At.Clear(); res.At.AddRange(won); bestDrop = drop; } // a wish is given up only when that places more
                if (res.At.Count >= r.Count) break;
            }
            for (int i = 0; i < bestDrop; i++) res.Dropped.Add(r.Wishes[i].Word); return res;
        }
    }
}
