using UnityEngine;

namespace GE.Survival.Fire
{
    public enum Surface : byte { Snow = 0, Ice = 1, Ground = 2, Wood = 3, Stone = 4, Metal = 5, Flesh = 6, Oil = 7 }

    // Rule 7: a liquid fuel on the ground. It spreads, floats on water, soaks into snow; lights from a flame,
    // or from a spark while some of it is still on top. Pure: the scene places it and asks it.
    public sealed class OilSpill
    {
        public Vector2 At;
        public float TopL, SoakedL, AreaM2; // on top, soaked into the snow, spread area
        public bool OnSnow, OnWater, Lit;
        public float Kw, BurnedL;

        public OilSpill(BurnSettings s, Vector2 at, float litres, bool onSnow, bool onWater = false)
        { At = at; OnSnow = onSnow; OnWater = onWater; Pour(s, litres); }

        public float Litres => TopL + SoakedL;
        public float Radius => Mathf.Sqrt(AreaM2 / Mathf.PI);
        public bool Covers(Vector2 p) => Vector2.Distance(p, At) <= Radius;

        public void Pour(BurnSettings s, float litres) { TopL += Mathf.Max(0f, litres); AreaM2 = Mathf.Max(AreaM2, Litres * s.oilM2PerL); }

        public bool LightByFlame() { if (Litres <= 0f) return false; Lit = true; return true; }

        // A spark lights only oil lying on top (soaked oil needs a flame)
        public bool LightBySpark(BurnSettings s) { if (TopL < s.sparkMinL) return false; Lit = true; return true; }

        public void Step(BurnSettings s, float dt)
        {
            if (!Lit && OnSnow && !OnWater && TopL > 0f) { float soak = TopL * Mathf.Min(1f, s.oilSoakPerS * dt); TopL -= soak; SoakedL += soak; }
            Kw = 0f;
            if (!Lit) return;
            float top = Mathf.Min(TopL, s.oilBurnLpsPerM2 * AreaM2 * dt);
            float wick = Mathf.Min(SoakedL, s.oilBurnLpsPerM2 * s.soakedBurnShare * AreaM2 * dt);
            TopL -= top; SoakedL -= wick; BurnedL += top + wick;
            Kw = (top + wick) * s.oilKjPerL / dt;
            if (Litres <= 1e-4f) { TopL = SoakedL = 0f; Lit = false; Kw = 0f; }
        }
    }

    // Rule 6 and the shot rule of 7
    public static class Spread
    {
        // The share of a fire's output that reaches a neighbour at distance d
        public static float Reaching(BurnSettings s, float kw, float d) => kw / (1f + (d / Mathf.Max(0.01f, s.spreadHalfM)) * (d / Mathf.Max(0.01f, s.spreadHalfM)));

        // A neighbour catches only when it is dry (or oiled) and enough of the fire reaches it for its thickness
        public static bool Catches(BurnSettings s, float sourceKw, float distance, in FuelPiece p)
        {
            if (p.Wet > s.burnWet && p.OilL <= 0f) return false;
            return Reaching(s, sourceKw, distance) >= s.igniteKwPerCm * Mathf.Max(0.05f, p.Cm) * (p.OilL > 0f ? 0.25f : 1f);
        }

        // A bullet never lights oil by itself. A shot that strikes metal or stone may throw a spark (roll01 = the caller's random 0..1).
        public static bool ShotSparks(BurnSettings s, Surface hit, float roll01)
        {
            float chance = hit == Surface.Metal ? s.sparkMetal : hit == Surface.Stone ? s.sparkStone : 0f;
            return roll01 < chance;
        }
    }
}
