using UnityEngine;

namespace GE.Survival.Swarm
{
    // ICE-BLUE (29 Dec): every glow on a machine asks here for its colour. The switch enemy.ice_blue_glow OFF (default): the colour comes back
    // untouched, as before. ON: one ice blue hue at the same brightness (luminance). Colour only: no light's strength, range or heat is touched.
    // A new machine opts in by asking Hdr or Lamp for its own colour; nothing here knows a machine by name.
    public static class SwarmGlow
    {
        public static bool IceBlue;
        /// <summary>the one hue, linear light (a start value; the director's eye decides)</summary>
        public static readonly Color Ice = new Color(0.25f, 0.65f, 1f);
        public static float Bright(Color linear) => 0.2126f * linear.r + 0.7152f * linear.g + 0.0722f * linear.b;
        static Color Blue(float y, float a) { float k = y / Bright(Ice); return new Color(Ice.r * k, Ice.g * k, Ice.b * k, a); }
        // ---- the ring (the director, 29 Dec: a white middle, a blue ring, a blue glow round it) ----
        // The screen turns a strong glow white whatever its hue, so the ball itself only shows blue far off in fog. The ring and the glow are kept
        // dark enough to stay blue. A glowing ball opts in by asking Ring every frame; with the switch off nothing is asked and nothing is made.
        public static float RingShare = 0.35f, GlowSize = 3f, GlowStrength = 3f, RingBright = 0.45f;
        // up close (home, 30 Dec: "like the waking sleeper"): a soft ring as bright as the glow beside it, and a narrower glow, so the head stays visible. 0 m = never
        public static float NearM = 3f, NearSize = 1.7f, NearBright = 1.8f;
        /// <summary>1 = quite close to the camera, 0 = far off (from three times NearM)</summary>
        public static float Near(float d) { if (NearM <= 0f) return 0f; float x = Mathf.Clamp01((d - NearM) / (2f * NearM)); return 1f - x * x * (3f - 2f * x); }
        public static float Reach(float d) => Mathf.Lerp(GlowSize, NearSize, Near(d));
        public static Color RingColor => new Color(Ice.r * RingBright, Ice.g * RingBright, Ice.b * RingBright, 1f);
        /// <summary>ball: the matrix the glowing unit sphere is drawn with; strength 0..1; front: it looks along its z axis and is not seen from behind</summary>
        public static void Ring(in Matrix4x4 ball, float strength = 1f, bool front = true) { if (IceBlue && strength > 0.01f) SwarmGlowDraw.Add(ball, null, new Vector4(Mathf.Clamp01(strength), front ? 1f : 0f, GlowSize, GlowStrength), new Vector4(RingColor.r, RingColor.g, RingColor.b, RingShare)); }
        /// <summary>a small thing that only glows softly in its own colour: no ring; size: how far the glow reaches, in ball radii</summary>
        public static void Soft(Transform ball, Color hue, float size, float strength) { if (IceBlue && strength > 0.01f) SwarmGlowDraw.Add(ball.localToWorldMatrix, ball, new Vector4(1f, 0f, size, strength), new Vector4(hue.r * RingBright, hue.g * RingBright, hue.b * RingBright, 0f)); }
        /// <summary>what the ring and glow make of the light behind them (linear, before exposure), r ball radii from the middle, t the share of light the air lets through: the shader's own sum (SwarmGlowRing.shader; change both)</summary>
        public static Color OverAt(float r, float t, Color under, Color fog, float strength = 1f, float d = 1e9f)
        {
            float size = Reach(d), near = Near(d), ring = r > 1f - RingShare && r <= 1f ? strength * Mathf.Clamp01(t * 12f) : 0f, h = Mathf.Clamp01((size - r) / Mathf.Max(0.01f, size - 1f)), g = h; g = r > 1f ? g * g * GlowStrength * strength * Mathf.Sqrt(t) : 0f;
            float S(float a, float b) { float x = Mathf.Clamp01((r - a) / (b - a)); return x * x * (3f - 2f * x); }
            float over = (r < 1f ? S(1f - RingShare * 1.4f, 1f - RingShare * 0.6f) : 1f - S(1f, 1.25f)) * strength; h = (r < 1f ? over : h * h * strength) * NearBright * Mathf.Sqrt(t);
            var c = RingColor; return Color.Lerp((c * Mathf.Min(1f, 2f * Mathf.Sqrt(t)) + fog * (1f - t)) * ring + c * g + under * (1f - ring), c * h + fog * ((1f - t) * over) + under * (1f - over), near);
        }
        /// <summary>a glow already in linear light (an emission colour, a vertex colour); may go over 1</summary>
        public static Color Hdr(Color was) => IceBlue ? Blue(Bright(was), was.a) : was;
        /// <summary>a plain colour as picked in the editor (a lamp's colour, a base colour); stays within 1, paler where the full hue would be darker than it was</summary>
        public static Color Lamp(Color was)
        {
            if (!IceBlue) return was; float y = Bright(was.linear); var c = Blue(y, was.a); float m = c.maxColorComponent;
            if (m > 1f) { float t = (1f - y) / (m - y); c = new Color(y + (c.r - y) * t, y + (c.g - y) * t, y + (c.b - y) * t, was.a); }
            return c.gamma;
        }
    }
}
