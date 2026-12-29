using System;
using UnityEngine;

namespace GE.Survival.Weather
{
    // WEATHER-WORLD-1, the living wind (director 29 Dec: "most of the time it blew to the direction that looks right. But then other times it switch up
    // sometimes too... I would want wind to feel dynamic and alive"). Every number is a row he tunes in play (numbers.csv, wind.*).
    [Serializable]
    public sealed class LivingWindSettings
    {
        [Tooltip("The wind wanders at most this far either side of its home direction, deg")] public float swingDeg = 25f;
        [Tooltip("One wander out and back takes about this long, s")] public float swingS = 60f;
        [Tooltip("Places this far apart do not swing together, m")] public float placeM = 100f;
        [Tooltip("Times a night it turns right round (0 = never)")] public float turnsNight = 3f;
        [Tooltip("A turn-round lasts from this .. to this, s")] public float turnMinS = 10f, turnMaxS = 30f;
        [Tooltip("How far round it goes, deg")] public float turnDeg = 180f;
        [Tooltip("The swing over to the other side, and back, takes this long, s")] public float turnOverS = 3f;
        [Tooltip("The lull before a turn-round lasts from this .. to this, s")] public float lullMinS = 3f, lullMaxS = 5f;
        [Tooltip("The wind's strength left in the lull, share")] public float lullShare = 0.25f;
        [Tooltip("No turn-round in the first minutes after he wakes")] public float turnNotFirstMin = 5f;
        [Tooltip("A turn-round reaches places up to this much sooner or later, s")] public float turnSpreadS = 2f;
        [Tooltip("A drift shelters in full while the wind is at most this far off home; past the second it shelters nothing, deg")] public float driftFullDeg = 45f, driftNoneDeg = 110f;
    }

    // Pure and seeded: the same seed, time and place give the same wind, on any frame rate. No state, nothing to save but the clock.
    public static class LivingWind
    {
        public struct Turn { public bool Any; public float LullFrom, From, To, Sign; } // s into the night

        // degrees to add to the home direction. t: the weather's clock, s; night: which night (-1 = day), into: s since it began, nightS: its length; awake: s since he woke
        public static float OffsetDeg(LivingWindSettings s, int seed, double t, float x, float z, int night, float into, float nightS, float awakeS)
        {
            float d = SwingDeg(s, seed, t, x, z); var e = Near(s, seed, night, into, nightS, awakeS); if (!e.Any) return d;
            return d + e.Sign * s.turnDeg * Share(s, e, into + Late(s, seed, x, z));
        }
        // x the wind's strength: 1, less in the lull before a turn-round
        public static float Strength(LivingWindSettings s, int seed, float x, float z, int night, float into, float nightS, float awakeS)
        {
            var e = Near(s, seed, night, into, nightS, awakeS); if (!e.Any) return 1f; float n = into + Late(s, seed, x, z), over = Mathf.Max(0.1f, s.turnOverS);
            if (n <= e.LullFrom || n >= e.From + over) return 1f;
            float down = Mathf.SmoothStep(0f, 1f, n - e.LullFrom), up = Mathf.SmoothStep(0f, 1f, (n - e.From) / over); // it drops in a second, and fills again as it comes round
            return Mathf.Lerp(1f, s.lullShare, down * (1f - up));
        }
        public static float SwingDeg(LivingWindSettings s, int seed, double t, float x, float z)
        {
            float L = Mathf.Max(1f, s.placeM); double q = t / Math.Max(1.0, s.swingS * 0.25);
            return s.swingDeg * Mathf.Clamp(2f * Noise3(seed, q, x / L, z / L), -1f, 1f); // smooth noise seldom reaches its ends: x 2, held at the limit
        }
        // the k-th turn-round of a night: the night in equal parts, one turn in each, never over a part's edge
        public static Turn TurnOf(LivingWindSettings s, int seed, int night, int k, float nightS)
        {
            int n = Mathf.RoundToInt(s.turnsNight); if (night < 0 || k < 0 || k >= n || nightS <= 0f) return default;
            float part = nightS / n, len = Mathf.Lerp(s.turnMinS, s.turnMaxS, H01(seed, night, k, 1)), lull = Mathf.Lerp(s.lullMinS, s.lullMaxS, H01(seed, night, k, 2));
            float whole = lull + len + 2f * s.turnOverS + 2f * s.turnSpreadS; if (whole > part) return default; // a night too short for so many
            float at = k * part + s.turnSpreadS + H01(seed, night, k, 3) * (part - whole);
            return new Turn { Any = true, LullFrom = at, From = at + lull, To = at + lull + len + 2f * s.turnOverS, Sign = H01(seed, night, k, 4) < 0.5f ? -1f : 1f };
        }
        static Turn Near(LivingWindSettings s, int seed, int night, float into, float nightS, float awakeS)
        {
            int n = Mathf.RoundToInt(s.turnsNight); if (night < 0 || n <= 0 || nightS <= 0f || into < 0f || into >= nightS) return default;
            var e = TurnOf(s, seed, night, Mathf.Clamp((int)(into / (nightS / n)), 0, n - 1), nightS);
            // the lull's own moment decides, so a turn is never cut into half way by the first minutes running out
            return e.Any && awakeS - (into - e.LullFrom) >= s.turnNotFirstMin * 60f ? e : default;
        }
        static float Share(LivingWindSettings s, in Turn e, float n)
        {
            float over = Mathf.Max(0.1f, s.turnOverS); if (n <= e.From || n >= e.To) return 0f;
            return Mathf.SmoothStep(0f, 1f, (n - e.From) / over) * Mathf.SmoothStep(0f, 1f, (e.To - n) / over);
        }
        static float Late(LivingWindSettings s, int seed, float x, float z) { float L = Mathf.Max(1f, s.placeM); return s.turnSpreadS * Mathf.Clamp(1.5f * Noise3(seed + 77, 0.5, x / L, z / L), -1f, 1f); }

        // smooth value noise over time and place, -1 .. 1
        static float Noise3(int seed, double t, float x, float z)
        {
            double tf = Math.Floor(t); int a = (int)tf, b = Mathf.FloorToInt(x), c = Mathf.FloorToInt(z); float u = F((float)(t - tf)), v = F(x - b), w = F(z - c), sum = 0f;
            for (int i = 0; i < 2; i++) for (int j = 0; j < 2; j++) for (int k = 0; k < 2; k++)
                sum += (i == 0 ? 1f - u : u) * (j == 0 ? 1f - v : v) * (k == 0 ? 1f - w : w) * (H01(seed, a + i, b + j, c + k) * 2f - 1f);
            return sum;
        }
        static float F(float q) => q * q * (3f - 2f * q);
        static float H01(int seed, int a, int b, int c)
        {
            unchecked
            {
                uint h = (uint)seed * 374761393u + (uint)a * 668265263u + (uint)b * 2246822519u + (uint)c * 3266489917u;
                h = (h ^ (h >> 15)) * 2246822519u; h = (h ^ (h >> 13)) * 3266489917u; h ^= h >> 16; return (h >> 8) / (float)(1 << 24);
            }
        }
    }
}
