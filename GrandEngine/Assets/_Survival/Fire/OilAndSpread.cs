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
        public bool Sputtered; // FIRE-PLAY-2: on snow, the flame went out with the top oil gone; the soaked oil stays and will not take a flame
        public float Kw, BurnedL;

        public OilSpill(BurnSettings s, Vector2 at, float litres, bool onSnow, bool onWater = false)
        { At = at; OnSnow = onSnow; OnWater = onWater; Pour(s, litres); }

        public float Litres => TopL + SoakedL;
        public float Radius => Mathf.Sqrt(AreaM2 / Mathf.PI);
        public bool Covers(Vector2 p) => Vector2.Distance(p, At) <= Radius;

        public void Pour(BurnSettings s, float litres) { TopL += Mathf.Max(0f, litres); AreaM2 = Mathf.Max(AreaM2, Litres * s.oilM2PerL); if (litres > 0f) Sputtered = false; }

        public bool LightByFlame() { if (Litres <= 0f || Sputtered) return false; Lit = true; return true; }

        // A spark lights only oil lying on top (soaked oil needs a flame)
        public bool LightBySpark(BurnSettings s) { if (TopL < s.sparkMinL) return false; Lit = true; return true; }

        public void Step(BurnSettings s, float dt)
        {
            if (OnSnow && !OnWater && TopL > 0f) { float soak = TopL * Mathf.Min(1f, s.oilSoakPerS * dt); TopL -= soak; SoakedL += soak; }
            Kw = 0f;
            if (!Lit) return;
            float snow = OnSnow && !OnWater ? s.oilSnowBurnShare : 1f; // FIRE-PLAY-2: meltwater under it; it keeps soaking in while it burns (the flame melts the snow)
            if (OnSnow && !OnWater && TopL <= 1e-4f) { Lit = false; Sputtered = true; return; } // the top oil gone: the soaked oil sputters out in the wet
            float top = Mathf.Min(TopL, s.oilBurnLpsPerM2 * snow * AreaM2 * dt);
            float wick = Mathf.Min(SoakedL, s.oilBurnLpsPerM2 * snow * s.soakedBurnShare * AreaM2 * dt);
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
        // FIRE-PLAY-1b (director 12-11: "if the twig is going to catch fire and be put out by the wind right away, it should never
        // catch fire in the first place"): catching by spread and staying alight are ONE test with the same inputs. The heat that
        // HOLDS at a spot is what reaches it from the fires near by less what the wind there carries away (the same kW per m/s a
        // fire loses); a burning side fire counts that same held heat as its Burn.NearKw in its keep-alight test. So a piece that
        // catches from a neighbour stays alight while the neighbour holds, and one the wind would put out never catches (it dries).
        public static float HeldKw(BurnSettings s, float reachingKw, float windMs) => Mathf.Max(0f, reachingKw - s.windLossKwPerMs * Mathf.Max(0f, windMs));
        public static bool CatchesFrom(BurnSettings s, float heldKw, in FuelPiece p)
        {
            if (p.Wet > s.burnWet && p.OilL <= 0f) return false;
            return heldKw >= s.igniteKwPerCm * Mathf.Max(0.05f, p.Cm) * (p.OilL > 0f ? 0.25f : 1f);
        }
        public static bool Catches(BurnSettings s, float sourceKw, float distance, in FuelPiece p, float windMs = 0f) => CatchesFrom(s, HeldKw(s, Reaching(s, sourceKw, distance), windMs), p);

        // A bullet never lights oil by itself. A shot that strikes metal or stone may throw a spark (roll01 = the caller's random 0..1).
        public static bool ShotSparks(BurnSettings s, Surface hit, float roll01)
        {
            float chance = hit == Surface.Metal ? s.sparkMetal : hit == Surface.Stone ? s.sparkStone : 0f;
            return roll01 < chance;
        }
    }
}
