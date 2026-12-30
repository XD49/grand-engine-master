using GE.Survival.Core;
using UnityEngine;
using UnityEngine.UI;

namespace GE.Survival.FireScene
{
    // BURN-SIGN-1 (the director 30 Dec: "it just need to show clearly when we are hurt so the player know that they need to move away").
    // NightHealth's burn rule tells this each frame whether he burns now; no damage is changed and nothing warns before it hurts. While he burns:
    // the screen's rim goes red, fading inward into a soft dark shade, and beats, so that it reads on walls that are orange from the fire too; a flare and a grunt at
    // the first tick, a grunt now and then. Embers: the same, weaker. Behind fire.burn_signs, OFF: nothing is made.
    public sealed class BurnSigns : MonoBehaviour
    {
        public static bool On;
        public static BurnSigns I { get; private set; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Clear() => I = null;

        const float Flame = 1f, Ember = 0.5f; // how strong the edge is
        const float BeatS = 0.55f; // one beat, s
        public static float DarkShare => I ? 1f - Mathf.Clamp01(I.Edge / Flame) : 1f;

        public float Edge { get; private set; }      // 0 .. 1, as shown
        public float Beat { get; private set; }      // 1 at the thump, down to 0 before the next
        public int FirstTicks { get; private set; }  // how often the first-tick sound came
        public int Grunts { get; private set; }

        float want, gruntT, beatT, lastBurnT = -9f; int toldAt = -1; bool ember; Canvas canvas; RawImage ring; Texture2D ringTex;

        public static void Tell(bool burns, bool embersOnly)
        {
            if (!I) I = new GameObject("Burn signs (BURN-SIGN-1)").AddComponent<BurnSigns>();
            I.Hear(burns, embersOnly);
        }
        void Hear(bool burns, bool embersOnly)
        {
            toldAt = Time.frameCount; want = 0f; if (!burns) return;
            ember = embersOnly; want = ember ? Ember : Flame;
            if (Edge <= 0f) beatT = Time.time; // the first thump comes with the hurt
            if (Time.time - lastBurnT > 1f) { FirstTicks++; Sfx.Play2D("wood_catch_fire", ember ? 0.25f : 0.6f, 1.15f); Grunt(); }
            else if (Time.time >= gruntT) Grunt();
            lastBurnT = Time.time;
        }
        void Grunt() { Grunts++; Sfx.Play2D("fall_grunt_hurt_light", ember ? 0.35f : 0.8f); gruntT = Time.time + (ember ? 4f : 2f); }

        void LateUpdate()
        {
            if (toldAt < Time.frameCount - 1 || !On) want = 0f; // the rule is silent (the scene is made anew): it goes out
            Edge = Mathf.MoveTowards(Edge, want, Time.deltaTime / (want > Edge ? 0.12f : 0.35f)); Beat = Mathf.Pow(1f - Mathf.Repeat(Time.time - beatT, BeatS) / BeatS, 2f);
            if (Edge > 0f && !canvas) Make(); if (!canvas) return;
            bool on = Edge > 0f; if (canvas.enabled != on) canvas.enabled = on; if (!on) return;
            ring.color = new Color(1f, 1f, 1f, Edge * (0.85f + 0.15f * Beat));
            float size = 0.96f + 0.04f * Beat; ring.uvRect = new Rect(0.5f - size * 0.5f, 0.5f - size * 0.5f, size, size); // it closes in at each thump
        }

        const float Reach = 0.12f; // how far in it comes at a thump, share of the screen's width and height
        static float Red(float d) => Mathf.Pow(Mathf.Clamp01(1f - d / (Reach * 0.85f)), 1.5f);
        static float Dark(float d) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(Reach, Reach * 0.4f, d));
        static float Both(float a, float b) => 1f - (1f - a) * (1f - b);
        // how much it covers the screen there, 0 .. 1 (x, y: shares of the screen)
        public float At(float x, float y) { if (!canvas || !canvas.enabled) return 0f; var r = ring.uvRect; return ring.color.a * ringTex.GetPixelBilinear(r.x + x * r.width, r.y + y * r.height).a; }

        // under the HUD (sort 40), over the frost
        void Make()
        {
            canvas = new GameObject("Burn edge (under the HUD)").AddComponent<Canvas>(); canvas.transform.SetParent(transform, false); canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = ColdBody.FrostOrder + 1;
            const int w = 512, h = 288; ringTex = new Texture2D(w, h, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, name = "burn edge" };
            for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
                {
                    float dx = Mathf.Min(x, w - 1 - x) / (w - 1f), dy = Mathf.Min(y, h - 1 - y) / (h - 1f); // in from the side and from the top or bottom, shares of the screen
                    float red = 0.85f * Both(Red(dx), Red(dy)), dark = 0.4f * Both(Dark(dx), Dark(dy)), a = red + dark * (1f - red), c = a > 0f ? red / a : 0f;
                    ringTex.SetPixel(x, y, new Color(0.75f * c, 0.02f * c, 0.01f * c, a)); // red over a soft shade; both fade inward, no line anywhere
                }
            ringTex.Apply(); ring = new GameObject("ring").AddComponent<RawImage>(); ring.raycastTarget = false; ring.texture = ringTex;
            var t = ring.rectTransform; t.SetParent(canvas.transform, false); t.anchorMin = Vector2.zero; t.anchorMax = Vector2.one; t.offsetMin = t.offsetMax = Vector2.zero;
        }
        void OnDestroy() { if (ringTex) Destroy(ringTex); if (I == this) I = null; }
    }
}
