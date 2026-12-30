using GE.Survival.Core;
using GE.Survival.One;
using UnityEngine;
using UnityEngine.UI;

namespace GE.Survival.FireScene
{
    public sealed class BurnSignsSettings
    {
        public float nearM = 0.6f; // the faint edge comes when the feet are this near a flame that can hurt, m (the burn itself starts at NightSettings.fireBurnTouchM)
    }

    // BURN-SIGN-1 (the director 30 Dec: he must know he is burning). NightHealth's burn rule tells this each frame how near the flames are and
    // whether he burns now; nothing is worked out again here and no damage is changed. Near: a faint orange edge, stronger on the fire's side.
    // Burning: the edge strong, the words (WorldHud shows them on its line), a grunt and flare at the first tick, then a crackle at his ears
    // with a grunt now and then. Embers: the same, weaker. Behind fire.burn_signs, OFF: nothing is made.
    public sealed class BurnSigns : MonoBehaviour
    {
        public static bool On; public static readonly BurnSignsSettings S = new BurnSignsSettings();
        public static BurnSigns I { get; private set; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Clear() => I = null;

        public const string Say = "burning: step out of the fire";
        const float Flame = 0.85f, Ember = 0.45f, NearFlame = 0.32f, NearEmber = 0.16f; // how strong the edge is
        const float WordsStayS = 0.3f;  // so they do not blink when a flame licks
        public static string Words => I && Time.time < I.wordsT ? Say : "";
        public static float DarkShare => I ? 1f - Mathf.Clamp01(I.Edge / Flame) : 1f;

        public float Edge { get; private set; }      // 0 .. 1, as shown
        public float Side { get; private set; }      // -1 the fire is to his left, 1 to his right, 0 ahead, behind or underfoot
        public float Crackle { get; private set; }   // the loop's volume now
        public int FirstTicks { get; private set; }  // how often the first-tick sound came
        public int Grunts { get; private set; }

        float want, wantSide, wantCrackle, wordsT = -9f, gruntT, lastBurnT = -9f; int toldAt = -1; bool ember;
        Canvas canvas; RawImage ring, left, right, patch; Texture2D ringTex, sideTex, patchTex; AudioSource loop;

        public static void Tell(NightHealth h, NightSettings st, OneRig one, ColdBody body)
        {
            if (!I) I = new GameObject("Burn signs (BURN-SIGN-1)").AddComponent<BurnSigns>();
            I.Hear(h, st, one, body);
        }
        void Hear(NightHealth h, NightSettings st, OneRig one, ColdBody body)
        {
            toldAt = Time.frameCount; want = wantCrackle = 0f; wantSide = 0f; if (body.Dying) { wordsT = -9f; return; }
            bool burns = h.BurnPerS > 0f, flame = NightHealth.Rate(st, h.InFire, h.UnderKw) > 0f;
            // near a flame he would burn in, by the rule's own strength: one thin stick alone never hurts, so it gives no sign
            bool near = h.FlameGap <= S.nearM && NightHealth.Rate(st, true, h.UnderKw) > 0f, nearEmber = h.EmberGap <= S.nearM && st.emberBurnHpPerS > 0f;
            ember = burns && !flame; want = flame ? Flame : near ? Mathf.Max(NearFlame, burns ? Ember : 0f) : burns ? Ember : nearEmber ? NearEmber : 0f; if (want <= 0f) return;
            var cam = one.Valley.Camera ? one.Valley.Camera.transform : one.Valley.Player.transform; var at = one.Valley.Player.transform.position;
            var to = (flame || near ? h.FlameSpot : h.EmberSpot) - new Vector2(at.x, at.z); var r = new Vector2(cam.right.x, cam.right.z);
            wantSide = to.magnitude > 0.1f && r.sqrMagnitude > 1e-4f ? Vector2.Dot(to.normalized, r.normalized) : 0f;
            if (!burns) return;
            wordsT = Time.time + WordsStayS; wantCrackle = ember ? 0.3f : 0.75f;
            if (Time.time - lastBurnT > 1f) { FirstTicks++; Sfx.Play2D("wood_catch_fire", ember ? 0.25f : 0.6f, 1.15f); Grunt(); }
            else if (Time.time >= gruntT) Grunt();
            lastBurnT = Time.time;
        }
        void Grunt() { Grunts++; Sfx.Play2D("fall_grunt_hurt_light", ember ? 0.35f : 0.8f); gruntT = Time.time + (ember ? 4f : 2f); }

        void LateUpdate()
        {
            if (toldAt < Time.frameCount - 1 || !On) { want = wantCrackle = 0f; wordsT = Mathf.Min(wordsT, Time.time); } // the rule is silent (the scene is made anew): all goes out
            float dt = Time.deltaTime; Edge = Mathf.MoveTowards(Edge, want, dt / (want > Edge ? 0.2f : 0.45f)); Side = Mathf.MoveTowards(Side, want > 0f ? wantSide : Side, dt * 5f);
            Crackle = Mathf.MoveTowards(Crackle, wantCrackle, dt * 2.5f);
            if (Crackle > 0f || loop) { if (!loop) loop = Sfx.Loop("fire_small_loop", "his clothes burn", false); if (loop) { loop.pitch = 1.2f; Sfx.SetLoop(loop, Crackle, Vector3.zero); } }
            if (Edge > 0f && !canvas) Make(); if (!canvas) return;
            bool on = Edge > 0.001f; if (canvas.enabled != on) canvas.enabled = on; if (!on) return;
            float a = Edge * (Edge > NearFlame + 0.02f ? 0.86f + 0.14f * Mathf.PerlinNoise(Time.time * 7f, 0.5f) : 1f);
            Tint(ring, a * (1f - 0.65f * Mathf.Abs(Side))); Tint(left, a * Mathf.Max(0f, -Side)); Tint(right, a * Mathf.Max(0f, Side));
            patch.color = new Color(0f, 0f, 0f, Words != "" ? 0.72f : 0f); // amber words on a wall lit by fire could not be read
        }
        static void Tint(RawImage i, float a) => i.color = new Color(1f, 0.42f, 0.07f, a);

        // under the HUD (sort 40), over the frost
        void Make()
        {
            canvas = new GameObject("Burn edge (under the HUD)").AddComponent<Canvas>(); canvas.transform.SetParent(transform, false); canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = ColdBody.FrostOrder + 1;
            ringTex = Tex(128, 72, (x, y) => { float ex = (x - 0.5f) * 2f, ey = (y - 0.5f) * 2f; return Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.55f, 1.2f, Mathf.Sqrt(ex * ex * 0.75f + ey * ey * 0.75f))); });
            sideTex = Tex(128, 4, (x, y) => Mathf.Pow(Mathf.InverseLerp(0.68f, 1f, x), 1.6f)); // strong at the right rim
            ring = Img("ring", ringTex, false); left = Img("left", sideTex, true); right = Img("right", sideTex, false);
            // a soft dark patch behind the HUD's message line (it stands 0.09 to 0.125 of the height up)
            patchTex = Tex(64, 16, (x, y) => Mathf.SmoothStep(0f, 1f, Mathf.Min(x, 1f - x) * 5f) * Mathf.SmoothStep(0f, 1f, Mathf.Min(y, 1f - y) * 3f));
            patch = Img("behind the words", patchTex, false); patch.rectTransform.anchorMin = new Vector2(0.38f, 0.075f); patch.rectTransform.anchorMax = new Vector2(0.62f, 0.14f);
        }
        static Texture2D Tex(int w, int h, System.Func<float, float, float> alpha)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, name = "burn edge" };
            for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) t.SetPixel(x, y, new Color(1f, 1f, 1f, alpha(x / (w - 1f), y / (h - 1f)))); t.Apply(); return t;
        }
        RawImage Img(string n, Texture2D tex, bool flip)
        {
            var i = new GameObject(n).AddComponent<RawImage>(); var t = i.rectTransform; t.SetParent(canvas.transform, false); t.anchorMin = Vector2.zero; t.anchorMax = Vector2.one; t.offsetMin = t.offsetMax = Vector2.zero;
            i.raycastTarget = false; i.texture = tex; if (flip) i.uvRect = new Rect(1f, 0f, -1f, 1f); return i;
        }
        void OnDestroy() { if (loop) Sfx.SetLoop(loop, 0f, Vector3.zero); if (ringTex) Destroy(ringTex); if (sideTex) Destroy(sideTex); if (patchTex) Destroy(patchTex); if (I == this) I = null; }
    }
}
