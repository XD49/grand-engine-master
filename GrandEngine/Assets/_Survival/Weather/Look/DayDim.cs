using UnityEngine;

namespace GE.Survival.WeatherLook
{
    [System.Serializable] public sealed class DayDimSettings { public float x = 0.8f; public float blizzard = 0.5f; }

    // DAY-DIM-1 (director 12-30: "maybe the day time need to be a bit darker, so the loot and enemy light become the brightest things").
    // One number for the whole game's day: how bright snow and fog look on the screen, as a share of today's. DayLook lays it on the sun, the
    // ambient light, the fog, the snow's air colour and the falling flakes together, so they keep their ratios and meet with no band. What shines
    // by itself (beams, words, eyes, fire) is not touched. Share of the day only: none at night or in the clear weather's own look; a blizzard takes the row look.day_dim_blizzard's share of it (0 = none, 1 = as the calm day), so it does not stand out white over a dimmed day;
    // it comes and goes with the daylight the clock already gives. Behind look.day_dim, off: Now and Light are exactly 1 and nothing is written.
    public static class DayDim
    {
        public static bool On;
        public static readonly DayDimSettings S = new DayDimSettings();
        /// <summary>this frame's scale on colours as the screen shows them (fog, ambient colour, flakes); 1 = today</summary>
        public static float Now { get; private set; } = 1f;
        /// <summary>the same step in amounts of light (a lamp's intensity, a colour handed to a shader as it is); 1 = today</summary>
        public static float Light { get; private set; } = 1f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Fresh() => None();
        public static void None() { Now = 1f; Light = 1f; }
        /// <summary>dayShare: 1 = full white day, 0 = night. air: the day's air before the scale, it fixes how a screen step becomes a light step</summary>
        public static void Set(float dayShare, Color air)
        {
            if (!On) { None(); return; }
            Now = Mathf.Lerp(1f, Mathf.Clamp(S.x, 0.3f, 1f), Mathf.Clamp01(dayShare)); float g = Mathf.Max(0.05f, air.grayscale);
            Light = Mathf.GammaToLinearSpace(g * Now) / Mathf.GammaToLinearSpace(g);
        }
        public static Color Dim(Color c) => new Color(c.r * Now, c.g * Now, c.b * Now, c.a);
    }
}
