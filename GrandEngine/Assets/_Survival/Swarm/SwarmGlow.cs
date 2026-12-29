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
