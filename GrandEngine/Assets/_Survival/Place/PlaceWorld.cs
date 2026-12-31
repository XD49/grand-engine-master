using System;
using System.Collections.Generic;
using GE.Survival.Terrain;
using UnityEngine;

namespace GE.Survival.Place
{
    /// <summary>What the land says of a spot. The same answers as today's sleeper search gives, asked the cheap way</summary>
    public static class LandAsk
    {
        // no water nearer than m. Info's distance, but Info (the dear question) only when there is water within m + 4 and none found within m: the land finds some water only when it is asked
        // further than that water lies (measured 31 Dec: water at 13 m not found by a question to 25 m, found by one to 27 m), so the short question alone is not enough
        public static bool Dry(TerrainGen g, float x, float z, float m)
        {
            var v = g.Valley; if (v == null) return g.Info(x, z, m + 4f).WaterDist > m;
            if (!v.WaterWithin(x, z, m + 4f)) return true; if (v.WaterWithin(x, z, m)) return false; return g.Info(x, z, m + 4f).WaterDist > m;
        }
        // the steepest 1 m step along 36 rays, stopped at the first over the limit
        public static bool Flat(TerrainGen g, float x, float z, float reachM, float deg)
        {
            float h00 = g.Height(x, z);
            for (int a = 0; a < 36; a++)
            {
                float rad = a * 10f * Mathf.Deg2Rad, sx = Mathf.Sin(rad), sz = Mathf.Cos(rad), h0 = h00;
                for (float d = 1f; d <= reachM; d += 1f) { float h = g.Height(x + sx * d, z + sz * d); if (Mathf.Atan(Mathf.Abs(h - h0)) * Mathf.Rad2Deg > deg) return false; h0 = h; }
            }
            return true;
        }
        // the Level Designer's slope (tools/level/ld_gen8/forest_marks.py): between a net cell's two neighbours each way, then the mean over a square overM wide (40 m: 5 x 5 cells)
        const float CellM = Land12k.WorldM / 1224f;
        public static float MeanDeg(TerrainGen g, float x, float z, float overM)
        {
            int c = Mathf.Max(0, Mathf.RoundToInt(overM * 0.5f / CellM)), n = 2 * c + 3; var h = new float[n, n]; for (int j = 0; j < n; j++) for (int i = 0; i < n; i++) h[j, i] = g.Height(x + (i - c - 1) * CellM, z + (j - c - 1) * CellM);
            float sum = 0f; for (int j = 1; j < n - 1; j++) for (int i = 1; i < n - 1; i++) { float gx = (h[j, i + 1] - h[j, i - 1]) / (2f * CellM), gz = (h[j + 1, i] - h[j - 1, i]) / (2f * CellM); sum += Mathf.Atan(Mathf.Sqrt(gx * gx + gz * gz)) * Mathf.Rad2Deg; }
            return sum / ((n - 2) * (n - 2));
        }
        /// <summary>The row's steepness rule, by either measure</summary>
        public static bool Level(TerrainGen g, PlaceRule r, float x, float z) => r.SlopeMeanM <= 0f ? Flat(g, x, z, r.SlopeReachM, r.SlopeDeg) : MeanDeg(g, x, z, r.SlopeMeanM) <= r.SlopeDeg && (r.StepDeg <= 0f || Flat(g, x, z, r.SlopeReachM, r.StepDeg));
        // the steepest 2 m step of the straight way, stopped at the first over the given degrees
        public static float WayDeg(TerrainGen g, Vector2 a, Vector2 b, float stopOver)
        {
            float len = (b - a).magnitude, worst = 0f; int n = Mathf.Max(1, Mathf.CeilToInt(len / 2f)); float h0 = g.Height(a.x, a.y);
            for (int i = 1; i <= n; i++) { float h = g.Height(Mathf.Lerp(a.x, b.x, i / (float)n), Mathf.Lerp(a.y, b.y, i / (float)n)); worst = Mathf.Max(worst, Mathf.Atan(Mathf.Abs(h - h0) / (len / n)) * Mathf.Rad2Deg); h0 = h; if (worst > stopOver) return worst; }
            return worst;
        }
    }

    /// <summary>One world to place in: the seed, its land, the points and the eyes the rows may name</summary>
    public sealed class PlaceWorld
    {
        public int Seed; public TerrainGen Land; public readonly Dictionary<string, Vector2> Points = new Dictionary<string, Vector2>(); public readonly Dictionary<string, Func<float, float, bool>> Eyes = new Dictionary<string, Func<float, float, bool>>(), Grounds = new Dictionary<string, Func<float, float, bool>>(); // Grounds: is this spot that ground
        readonly Dictionary<string, Placed> done = new Dictionary<string, Placed>(); // a row is worked out once, and the rows it leans on before it: who asks first changes nothing

        public bool Must(PlaceRule r, Vector2 p, Func<float, float, bool> eye)
        {
            var g = Land; // the cheapest question first
            if (g.WaterLevel(p.x, p.y) > g.Height(p.x, p.y) || r.SlopeMeanM <= 0f && g.SlopeDeg(p.x, p.y) > r.SlopeDeg) return false;
            return LandAsk.Dry(g, p.x, p.y, r.WaterM) && LandAsk.Level(g, r, p.x, p.y) && (eye == null || eye(p.x, p.y));
        }
        // the middles of the land's cells he can reach on foot (LandTiers); none on a land without them
        List<(int, Vector2)> OnFoot()
        {
            var l = new List<(int, Vector2)>(); var t = Land.Valley?.Tiers; if (t == null) return l; var n = t.Net;
            for (int i = 0; i < t.N * t.N; i++) if (t.WayOf(i) == 1) l.Add((i, new Vector2(n.X(i) - n.StartX, n.Z(i) - n.StartZ)));
            return l;
        }
        /// <summary>null and why, when the row names a point or an eye this world does not have</summary>
        public Placed Place(PlaceRule r, out string why)
        {
            why = null; if (done.TryGetValue(r.Id, out var had) && had.Rule == r) return had; Func<float, float, bool> eye = null, ground = null; var from = new List<Vector2>(); var off = new List<Vector2>();
            Placed Row(PlaceRule q, out string no) { var p = Place(q, out no); if (p == null) no = $"{r.Id} leans on {no}"; return p; }
            var round = r.Above?.Find(q => q.Id == r.From); if (Points.TryGetValue(r.From, out var point)) from.Add(point); else if (round != null) { var p = Row(round, out why); if (p == null) return null; from.AddRange(p.At); }
            else { why = $"{r.Id}: there is no point \"{r.From}\" in this world, and no row above it of that name"; return null; }
            if (r.SeenBy.Length > 0 && !Eyes.TryGetValue(r.SeenBy, out eye)) { why = $"{r.Id}: there is no eye \"{r.SeenBy}\" in this world"; return null; }
            if (r.Ground.Length > 0 && !Grounds.TryGetValue(r.Ground, out ground)) { why = $"{r.Id}: this world does not know the ground \"{r.Ground}\""; return null; }
            if (r.ClearM > 0f && r.Above != null) foreach (var q in r.Above) { var p = Row(q, out why); if (p == null) return null; off.AddRange(p.At); }
            float share = 1f; if (r.PerKm2 > 0f && ground != null && from.Count > 0) { int n = 0; for (int k = 0; k < r.Tries; k++) { var p = PlaceChooser.Spot(r, Seed, from, k); if (ground(p.x, p.y)) n++; } share = n / (float)r.Tries; }
            bool Clear(Vector2 p) { foreach (var q in off) if ((q - p).sqrMagnitude < r.ClearM * r.ClearM) return false; return true; }
            var res = done[r.Id] = PlaceChooser.Choose(r, Seed, from, PlaceChooser.HowMany(r, share), p => Clear(p) && (ground == null || ground(p.x, p.y)) && Must(r, p, eye), (a, p, over) => LandAsk.WayDeg(Land, a, p, over));
            if (res.At.Count < res.Wanted && r.BeyondM > 0f)
            {
                PlaceChooser.Beyond(res, PlaceChooser.NearestFirst(OnFoot(), from, r.FromMinM, r.BeyondM), p => Clear(p) && Must(r, p, eye)); string far = "";
                for (int i = res.At.Count - res.Outside; i < res.At.Count; i++) { float d = float.MaxValue; foreach (var f in from) d = Mathf.Min(d, (res.At[i] - f).magnitude); far += $" {d:0} m;"; }
                Debug.Log($"PLACE-1 seed {Seed} {r.Id}: its ground ({r.Ground}) gave {res.At.Count - res.Outside} of {res.Wanted}, {res.Outside} found outside it, from {r.From}:{(far.Length > 0 ? far : " none")}{(res.At.Count < res.Wanted ? $" STILL SHORT within {r.BeyondM:0} m" : "")}");
            }
            return res;
        }
    }
}
