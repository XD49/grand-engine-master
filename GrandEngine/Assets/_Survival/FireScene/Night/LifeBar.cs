using UnityEngine;

namespace GE.Survival.FireScene
{
    // LIFE-BAR-1 (director 12-14, "Life bar lets try with small first"): the approved ice life bar v05 (ArtSource/Board/Cold/
    // life_bar_v05/HANDOFF.md, textures from there, @2x). It only draws what the two bars showed: red = health from the left; ice
    // over the bar from the left = warmth lost (warmth 100 = no ice, warmth 0 = all of it with the ice cap). No rule reads it.
    // Units are the hand-off's px at 1080p (housing 358 x 24); `scale` 1 = small: the housing 328 x 22 px at 720p, by screen height.
    // Drawn in OnGUI (Repaint): housing, back wall, red, inner shadow, frost on the red, the bare back's frost (between the red's end
    // and the cold front), the slot's ragged front, rim crust + spikes revealed to the front (a hard cut, the strip fixed in place),
    // front needles, the ice cap (cold 100 %, pulsing ~0.5 Hz) and melt drips (warming). The front slides, never jumps.
    public sealed class LifeBar
    {
        Texture2D housing, back, shadow, tile, slotFront, rimTop, rimBottom, needles, cap, drips, white; bool loaded;
        float shownCold = -1f, shownLife = -1f, dripsUntil, fullFor;
        static readonly Color Red = new Color(138f / 255f, 40f / 255f, 34f / 255f), Ice = new Color(222f / 255f, 232f / 255f, 242f / 255f);
        public const float W = 358f, H = 24f, Slot = 340f, Spike = 8f; // housing, slot length, spikes above / below
        public float Unit { get; private set; }   // screen px per hand-off px
        public Rect Housing { get; private set; } // where the housing was drawn (screen)
        public bool Loaded => loaded && housing;

        void Load()
        {
            loaded = true;
            Texture2D L(string n) { var t = Resources.Load<Texture2D>("LifeBar/lb_" + n); if (!t) Debug.LogWarning("LIFE-BAR missing texture lb_" + n); return t; }
            housing = L("housing"); back = L("backwall"); shadow = L("inner_shadow"); tile = L("frost_tile"); slotFront = L("slot_front");
            rimTop = L("rim_top"); rimBottom = L("rim_bottom"); needles = L("front_needles"); cap = L("ice_cap"); drips = L("drips");
            white = Texture2D.whiteTexture;
        }
        public static float UnitFor(float scale) => Screen.height * (22f / 24f) / 720f * Mathf.Max(0.1f, scale);

        // x, bottom: the screen px the bar's left end and its lowest spike sit at. life, warmth: 0..1. fade: the hand-off's fade out
        // (3 s full and warm, then 1 s) on or off. Call once per Repaint.
        public void Draw(float x, float bottom, float scale, float life, float warmth, bool fade)
        {
            if (!loaded) Load(); if (!housing) return;
            float u = Unit = UnitFor(scale), dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            float cold = Mathf.Clamp01(1f - warmth), lf = Mathf.Clamp01(life);
            if (shownCold < 0f) { shownCold = cold; shownLife = lf; }
            if (cold < shownCold - 0.002f) dripsUntil = Time.unscaledTime + 1f; // warming: drips under the front until a second after it stops
            float k = 1f - Mathf.Exp(-dt / 0.12f);
            shownCold = Mathf.Abs(cold - shownCold) < 0.0005f ? cold : Mathf.Lerp(shownCold, cold, k);
            shownLife = Mathf.Abs(lf - shownLife) < 0.0005f ? lf : Mathf.Lerp(shownLife, lf, k);
            float c = shownCold, l = shownLife;
            fullFor = l >= 0.999f && c <= 0.001f ? fullFor + dt : 0f;
            float a = fade ? Mathf.Clamp01(1f - (fullFor - 3f)) : 1f; if (a <= 0f) { Housing = Rect.zero; return; }

            float hx = x, hy = bottom - (Spike + H) * u; Housing = new Rect(hx, hy, W * u, H * u);
            var old = GUI.color;
            void T(Texture2D t, float px, float py, float pw, float ph, Color col, Rect? uv = null)
            {
                if (!t || pw <= 0f || ph <= 0f) return; col.a *= a; GUI.color = col; var r = new Rect(hx + px * u, hy + py * u, pw * u, ph * u);
                if (uv.HasValue) GUI.DrawTextureWithTexCoords(r, t, uv.Value); else GUI.DrawTexture(r, t);
            }
            const float sx = 9f, sy = 6f, sh = 12f, tw = 68f;
            T(housing, 0f, 0f, W, H, Color.white);
            T(back, sx, sy, Slot, sh, Color.white);
            T(white, sx, sy, Slot * l, sh, Red);
            T(shadow, sx, sy, Slot, sh, Color.white);
            // frost on the red, only where red and cold both are
            float fr = Slot * Mathf.Min(l, c); T(tile, sx, sy, fr, sh, new Color(1f, 1f, 1f, 122f / 255f), new Rect(0f, 0f, fr / tw, 1f));
            // the bare back between the red's end and the cold front: a flat ice layer, then the frost tile
            if (c > l)
            {
                float b0 = Slot * l, bw = Slot * (c - l);
                T(white, sx + b0, sy, bw, sh, new Color(Ice.r, Ice.g, Ice.b, 102f / 255f));
                T(tile, sx + b0, sy, bw, sh, new Color(1f, 1f, 1f, 163f / 255f), new Rect(b0 / tw, 0f, bw / tw, 1f));
            }
            if (c > 0.001f && c < 0.999f) T(slotFront, sx + Slot * c, sy, 8f, sh, Color.white);
            // the rims: crust + spikes over the housing, revealed from the left to the front
            T(rimTop, 0f, -Spike, W * c, 16f, Color.white, new Rect(0f, 0f, c, 1f));
            T(rimBottom, 0f, 16f, W * c, 16f, Color.white, new Rect(0f, 0f, c, 1f));
            if (c > 0.001f && c < 0.999f)
            {
                T(needles, W * c - 1f, -5f, 12f, 6f, Color.white);
                T(needles, W * c - 1f, 23f, 12f, 6f, Color.white, new Rect(0f, 1f, 1f, -1f));
            }
            if (c >= 0.999f) { float p = 0.85f + 0.15f * (0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * Mathf.PI)); T(cap, 349f, -3f, 20f, 30f, new Color(p, p, p, p)); }
            if (Time.unscaledTime < dripsUntil && c > 0.02f) T(drips, W * c - 16f, 25f, 16f, 10f, new Color(1f, 1f, 1f, Mathf.Clamp01(dripsUntil - Time.unscaledTime) * 170f / 255f));
            GUI.color = old;
        }
    }
}
