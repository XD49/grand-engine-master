using UnityEngine;

namespace GE.Survival.FireScene
{
    // The firelight on the foot of a fire's smoke and steam at night (NIGHT-GLOW), as sums alone: FireView.Honest draws with them.
    // SMOKE-COLOUR-1 (fire.smoke_keeps_hue, OFF): each colour was cut at 1 by itself, so over about 11 kW the red stood still while the
    // green rose, and the orange foot turned yellow-green. On, all three come down together. Where nothing passes 1 it is the same as before
    public static class SmokeLight
    {
        public static bool KeepsHue;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Fresh() => KeepsHue = false;

        static readonly Color Fire = new Color(1f, 0.55f, 0.25f);
        static readonly float[] keyAt = new float[5];

        /// <summary>The smoke's own colour b with this much firelight on it</summary>
        public static Color Lit(Color b, float fire)
        {
            float r = b.r + Fire.r * fire;
            float g = b.g + Fire.g * fire;
            float bl = b.b + Fire.b * fire;
            float most = Mathf.Max(r, Mathf.Max(g, bl));
            if (KeepsHue && most > 1f) return new Color(r / most, g / most, bl / most, b.a);
            return new Color(Mathf.Min(1f, r), Mathf.Min(1f, g), Mathf.Min(1f, bl), b.a);
        }

        static void Times(float t0)
        {
            keyAt[0] = 0f;
            keyAt[1] = t0;
            keyAt[2] = 2f * t0;
            keyAt[3] = 4f * t0;
            keyAt[4] = 1f;
        }

        // how much of the firelight is left at key n
        static float Left(int n, float t0)
        {
            float u = keyAt[n] / t0;
            return 1f / (1f + u * u);
        }

        /// <summary>The colour a puff starts with. The keys are shares of it and cannot pass 1. With the hue kept, green and blue may be
        /// a little higher further up while the red is still at 1, so it takes the most of all the keys; at a small fire that is the first</summary>
        public static Color Head(Color b, float fire, float t0)
        {
            var c = Lit(b, fire);
            if (!KeepsHue) return c;
            Times(t0);
            for (int n = 1; n < 5; n++)
            {
                var k = Lit(b, fire * Left(n, t0));
                c.r = Mathf.Max(c.r, k.r);
                c.g = Mathf.Max(c.g, k.g);
                c.b = Mathf.Max(c.b, k.b);
            }
            return c;
        }

        /// <summary>Its colour as it rises, as shares of the start colour</summary>
        public static void Keys(GradientColorKey[] k, Color b, Color top, float fire, float t0)
        {
            Times(t0);
            for (int n = 0; n < 5; n++)
            {
                var c = Lit(new Color(b.r, b.g, b.b), fire * Left(n, t0));
                k[n] = new GradientColorKey(new Color(top.r > 1e-4f ? c.r / top.r : 1f, top.g > 1e-4f ? c.g / top.g : 1f, top.b > 1e-4f ? c.b / top.b : 1f), keyAt[n]);
            }
        }
    }
}
