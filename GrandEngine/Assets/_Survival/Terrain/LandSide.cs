using UnityEngine;

namespace GE.Survival.Terrain
{
    // Which way the land side lies from the start, picked from the dry, walkable run out per bearing (reach, clockwise from north). The wind blows FROM it.
    // One pick for all who ask (Camp/CampRig turns the snow's wind by it, CrashWatch/CrashLayout lays the crash by it): two copies could disagree.
    public static class LandSide
    {
        /// <summary>The index of the best bearing. Today's land: the first of the best, as ever. The 12 km land (Lead 29 Dec): its level start circle lets
        /// many bearings reach the full look out, so among equal bests the one whose wind lies closest to the seed's own regional wind.</summary>
        public static int Best(TerrainGen g, float[] reach) => BySeedWind(g) ? Mathf.RoundToInt(Mathf.Repeat(g.Valley.RegionalWindDeg + 180f, 360f) * reach.Length / 360f) % reach.Length : g != null && g.Valley != null && g.Valley.S.land12k ? Best(reach, g.Valley.RegionalWindDeg) : Best(reach);
        /// <summary>WEATHER-WORLD-1, one wind for everything (Lead 31 Dec): the wind of the camp and the crash is the seed's own, to the nearest bearing, whatever the walk out is like.
        /// Off, today's pick. Set by the switch world.weather alone, never reset as Play starts (the switches are read before that); a gate puts it back itself.</summary>
        public static bool SeedWind;
        public static bool BySeedWind(TerrainGen g) => (SeedWind || LandGeo.RowWindToward() >= 0f /* land.start_low: its row's wind is the whole land's, the camp's and the crash's too */) && g != null && g.Valley != null && g.Valley.S.land12k;
        static float Score(float[] reach, int b) { int nb = reach.Length; return reach[b] * 2f + reach[(b + 1) % nb] + reach[(b + nb - 1) % nb]; }
        static int Best(float[] reach) { int best = 0; float bs = -1f; for (int b = 0; b < reach.Length; b++) { float s = Score(reach, b); if (s > bs) { bs = s; best = b; } } return best; }
        static int Best(float[] reach, float windTowardDeg)
        {
            float top = Score(reach, Best(reach)); int best = 0; float off = float.MaxValue;
            for (int b = 0; b < reach.Length; b++) { if (Score(reach, b) < top) continue; float d = Mathf.Abs(Mathf.DeltaAngle(b * 360f / reach.Length + 180f, windTowardDeg)); if (d < off) { off = d; best = b; } }
            return best;
        }
        /// <summary>How many bearings share the best score (for the log and the gate)</summary>
        public static int Tied(float[] reach) { float top = Score(reach, Best(reach)); int n = 0; for (int b = 0; b < reach.Length; b++) if (Score(reach, b) >= top) n++; return n; }
    }
}
