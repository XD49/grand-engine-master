using UnityEngine;
using GE.Survival.Fire;

namespace GE.Survival.FireScene
{
    // FIRE-VIEW-W (Coder 4, 12-12): hands a wood fire's burning segments to its FireView as flame feet (world). A segment belongs
    // to the fire when it burns, is held the same way, and lies within the fire's reach of its middle (the model's own grouping
    // is by gap; this only has to find the same segments again).
    public static class WoodFlames
    {
        // FIRE-VIEW-W 2 (Lead 12-12): burning wood is dark char with an orange-red glow, brightest where it touches other burning wood
        // (the heat it takes from other pieces), never yellow-white; by day the glow is turned down so the wood still reads as wood.
        // Embers a deeper red that breathes with their heat. col comes in as the rig's wood/char/ash colour (charred when burning).
        static readonly Color Burning = new Color(1f, 0.3f, 0.06f), EmberC = new Color(0.85f, 0.13f, 0.025f), Heating = new Color(0.8f, 0.2f, 0.03f);
        // SNOW-SMOTHER (director 12-13: "the glow shone through the snow"): the share of a segment under the snow shows no glow
        public static float Hidden(in WoodSeg s) => s.Buried ? 1f : Mathf.Clamp01(s.Cover);
        // the share of a fire's output that is not under the snow (its glow and light are scaled by it; 0 = all buried: no view)
        public static float Visible(WoodFire w, WoodGroup g)
        {
            float all = 0f, seen = 0f;
            foreach (var p in w.Pieces)
            {
                if (p.Held != g.Held) continue;
                foreach (var s in p.S)
                {
                    if (s.Kw <= 0f) continue; var d = s.At - g.At; if (new Vector2(d.x, d.z).magnitude > g.Radius + 0.3f || Mathf.Abs(d.y) > 1.5f) continue;
                    all += s.Kw; seen += s.Kw * (1f - Hidden(s));
                }
            }
            return all > 0f ? seen / all : 1f;
        }
        public static Color Glow(in WoodSeg s, float flick, ref Color col)
        {
            float day = Mathf.Lerp(1f, 0.5f, FireView.Dayness()) * (1f - Hidden(s));
            switch (s.S)
            {
                case SegState.Burning: { float touch = Mathf.Clamp01(s.QOther / 1.5f); col *= 0.6f; return Burning * (0.22f + 0.55f * touch) * flick * day; }
                case SegState.Ember: return EmberC * (0.3f + 0.9f * Mathf.Clamp01(s.Heat)) * flick * day;
                case SegState.Cold: return s.Heat > 0.6f ? Heating * (s.Heat - 0.6f) * 1.5f * day : Color.black;
                default: return Color.black;
            }
        }

        public static void FeetOf(WoodFire w, WoodGroup g, FireView v)
        {
            v.OnWood = true; v.Feet.Clear();
            v.PoolM = g.Held || !w.Set.warmPool ? -1f : w.WarmEdgeM(g); // PLAY-FIX 12-19: the warm edge, for gates
            foreach (var p in w.Pieces)
            {
                if (p.Held != g.Held) continue;
                float segLen = p.Len / p.S.Length; var axis = p.B - p.A;
                for (int i = 0; i < p.S.Length; i++)
                {
                    var s = p.S[i]; if (s.S != SegState.Burning) continue;
                    float len = segLen; TorchHook.Flame(p, i, ref s.At, ref len); // TORCH-1: s is a copy of the part (WoodSeg is a struct) and len this part's own, so nothing carries over
                    var d = s.At - g.At; if (new Vector2(d.x, d.z).magnitude > g.Radius + 0.3f || Mathf.Abs(d.y) > 1.5f) continue;
                    v.Feet.Add(new FireView.Foot { At = s.At, Axis = axis, Kw = s.Kw, R = WoodFireRig.VisR(p, i), Len = len });
                }
            }
        }
    }
}
