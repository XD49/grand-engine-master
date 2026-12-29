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
        public static Color RingColor => new Color(Ice.r * RingBright, Ice.g * RingBright, Ice.b * RingBright, 1f);
        /// <summary>ball: the matrix the glowing unit sphere is drawn with; strength 0..1; front: it looks along its z axis and is not seen from behind</summary>
        public static void Ring(in Matrix4x4 ball, float strength = 1f, bool front = true) { if (IceBlue && strength > 0.01f) SwarmGlowDraw.Add(ball, null, new Vector4(Mathf.Clamp01(strength), front ? 1f : 0f, GlowSize, GlowStrength), new Vector4(RingColor.r, RingColor.g, RingColor.b, RingShare)); }
        /// <summary>a small thing that only glows softly in its own colour: no ring; size: how far the glow reaches, in ball radii</summary>
        public static void Soft(Transform ball, Color hue, float size, float strength) { if (IceBlue && strength > 0.01f) SwarmGlowDraw.Add(ball.localToWorldMatrix, ball, new Vector4(1f, 0f, size, strength), new Vector4(hue.r * RingBright, hue.g * RingBright, hue.b * RingBright, 0f)); }
        /// <summary>what the ring and glow make of the light behind them (linear, before exposure), r ball radii from the middle, t the share of light the air lets through: the shader's own sum (SwarmGlowRing.shader; change both)</summary>
        public static Color OverAt(float r, float t, Color under, Color fog, float strength = 1f)
        {
            float ring = r > 1f - RingShare && r <= 1f ? strength * Mathf.Clamp01(t * 12f) : 0f, g = Mathf.Clamp01((GlowSize - r) / Mathf.Max(0.01f, GlowSize - 1f)); g = r > 1f ? g * g * GlowStrength * strength * Mathf.Sqrt(t) : 0f;
            var c = RingColor; return (c * Mathf.Min(1f, 2f * Mathf.Sqrt(t)) + fog * (1f - t)) * ring + c * g + under * (1f - ring);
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
