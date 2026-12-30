using System;
using System.Collections.Generic;
using GE.Survival.Terrain;
using UnityEngine;

namespace GE.Survival.Place
{
    /// <summary>What the land says of a spot. The same answers as today's sleeper search gives, asked the cheap way</summary>
    public static class LandAsk
    {
        // no water nearer than m. Info's distance, but Info (the dear question) only when there is water within m + 4 and none found within m: a reach is searched in rings of 2 m,
        // so water that begins less than 2 m inside a reach can be stepped over by the short question alone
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
        public int Seed; public TerrainGen Land; public readonly Dictionary<string, Vector2> Points = new Dictionary<string, Vector2>(); public readonly Dictionary<string, Func<float, float, bool>> Eyes = new Dictionary<string, Func<float, float, bool>>();

        public bool Must(PlaceRule r, Vector2 p, Func<float, float, bool> eye)
        {
            var g = Land; // the cheapest question first
            if (g.WaterLevel(p.x, p.y) > g.Height(p.x, p.y) || g.SlopeDeg(p.x, p.y) > r.SlopeDeg) return false;
            return LandAsk.Dry(g, p.x, p.y, r.WaterM) && LandAsk.Flat(g, p.x, p.y, r.SlopeReachM, r.SlopeDeg) && (eye == null || eye(p.x, p.y));
        }
        /// <summary>null and why, when the row names a point or an eye this world does not have</summary>
        public Placed Place(PlaceRule r, out string why)
        {
            why = null; Func<float, float, bool> eye = null;
            if (!Points.TryGetValue(r.From, out var from)) { why = $"{r.Id}: there is no point \"{r.From}\" in this world"; return null; }
            if (r.SeenBy.Length > 0 && !Eyes.TryGetValue(r.SeenBy, out eye)) { why = $"{r.Id}: there is no eye \"{r.SeenBy}\" in this world"; return null; }
            return PlaceChooser.Choose(r, Seed, from, p => Must(r, p, eye), (p, over) => LandAsk.WayDeg(Land, from, p, over));
        }
    }
}
