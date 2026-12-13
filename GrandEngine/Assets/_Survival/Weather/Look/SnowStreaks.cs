using UnityEngine;
using UnityEngine.Rendering;

namespace GE.Survival.WeatherLook
{
    // SNOW-STREAKS (the Lead 12-13, the director: "develop from the wind streak, not the flakes"): the wind streaks of the Cold1
    // night look (LookTest pass 1 + 2), lifted out of the L test so the look test and the snow ladder draw the SAME particles:
    // the same 16 px soft dot, the same stretched billboards, and the same two materials:
    //   Lit   = GE/Survival/LitAir mode 0: lit ONLY by the local lights (fire, head light, flashlight, lighthouse), no moon,
    //           no ambient, so a streak is dark where nothing lights it; _Day adds the day term (the air colour x a shade).
    //   Plain = URP Particles/Simple Lit with the near-camera fade (pass 1, kept for the cost table).
    // This builds and owns the system only; whoever uses it drives the rate, the box and the velocity each frame. No grade,
    // ambient, moon or volume side effects.
    public sealed class SnowStreaks : MonoBehaviour
    {
        public ParticleSystem Ps { get; private set; }
        public ParticleSystemRenderer R { get; private set; }
        public Material Lit { get; private set; }
        public Material Plain { get; private set; }
        bool ownDot; Texture2D dot;

        static readonly int GainId = Shader.PropertyToID("_Gain"), ForwardId = Shader.PropertyToID("_Forward"), ColourId = Shader.PropertyToID("_Colour"),
            DayId = Shader.PropertyToID("_Day"), DayShadeId = Shader.PropertyToID("_DayShade"), DayAlphaId = Shader.PropertyToID("_DayAlpha"),
            SkyId = Shader.PropertyToID("_Sky"), SkyShadeId = Shader.PropertyToID("_SkyShade"), HardId = Shader.PropertyToID("_Hard"),
            LitKId = Shader.PropertyToID("_LitK"), LitMaxId = Shader.PropertyToID("_LitMax"), NearFadeId = Shader.PropertyToID("_NearFade"), SkyColorId = Shader.PropertyToID("_SkyColor"), BacklitId = Shader.PropertyToID("_SkyBacklit");

        // LOOK-D streak fix: the sky term and the rest (LitAir's header); default = the old look
        public struct Look { public float Sky, SkyShade, Hard, LitK, LitMax; public Vector2 NearFade; public Color SkyColor; public float Backlit; }

        // the 16 px soft dot the Cold1 streaks use
        public static Texture2D MakeDot()
        {
            var t = new Texture2D(16, 16, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            for (int y = 0; y < 16; y++) for (int x = 0; x < 16; x++) { float d = new Vector2(x - 7.5f, y - 7.5f).magnitude / 7.5f; t.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(1f - d * d))); }
            t.Apply(); return t;
        }

        // the Cold1 system: a world-space box of stretched dots; dot = null makes its own
        public static SnowStreaks Make(Transform parent, string name, int cap, Vector2 life, Vector2 size, float alpha, Vector3 box, float stretch, float maxScreen, Texture2D dot = null)
        {
            var g = new GameObject(name); g.transform.SetParent(parent, false);
            var s = g.AddComponent<SnowStreaks>();
            s.ownDot = dot == null; s.dot = dot ? dot : MakeDot();
            var ps = g.AddComponent<ParticleSystem>(); ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main; main.loop = true; main.playOnAwake = false; main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.startLifetime = new ParticleSystem.MinMaxCurve(life.x, life.y); main.startSpeed = 0f; main.maxParticles = cap;
            main.startSize = new ParticleSystem.MinMaxCurve(size.x, size.y); main.startColor = new Color(0.95f, 0.97f, 1f, alpha);
            var sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Box; sh.scale = box;
            var vel = ps.velocityOverLifetime; vel.enabled = true; vel.space = ParticleSystemSimulationSpace.World;
            var r = g.GetComponent<ParticleSystemRenderer>(); r.renderMode = ParticleSystemRenderMode.Stretch; r.velocityScale = stretch; r.lengthScale = 1f; r.maxParticleSize = maxScreen;
            r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false;
            // pass 1: lit by every light (Forward+), faded out within 1.2-3.5 m of the camera (a streak at the lens is a huge smear)
            var plain = new Material(Shader.Find("Universal Render Pipeline/Particles/Simple Lit")) { name = name + " (plain)" };
            plain.SetFloat("_Surface", 1f); plain.SetFloat("_Blend", 0f); plain.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha); plain.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            plain.SetFloat("_ZWrite", 0f); plain.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); plain.renderQueue = (int)RenderQueue.Transparent;
            plain.SetFloat("_CameraFadingEnabled", 1f); plain.EnableKeyword("_FADING_ON"); plain.SetFloat("_CameraNearFadeDistance", 1.2f); plain.SetFloat("_CameraFarFadeDistance", 3.5f);
            plain.SetVector("_CameraFadeParams", new Vector4(1.2f, 1f / (3.5f - 1.2f), 0f, 0f));
            plain.SetTexture("_BaseMap", s.dot); plain.mainTexture = s.dot;
            // pass 2: lit ONLY by the local lights; premultiplied, so at _Day 0 it is the additive night look exactly
            Material lit = null; var la = Shader.Find("GE/Survival/LitAir");
            if (la)
            {
                lit = new Material(la) { name = name + " (lit)", renderQueue = (int)RenderQueue.Transparent };
                lit.SetFloat("_Mode", 0f); lit.SetFloat("_SrcBlend", (float)BlendMode.One); lit.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            }
            s.Ps = ps; s.R = r; s.Plain = plain; s.Lit = lit; r.sharedMaterial = lit ? lit : plain;
            return s;
        }

        // the lit material's knobs (the Cold1 look: gain 2.2, forward 3, colour 0.3); day 0..1 adds the day term
        public void Light(bool lit, float gain, float forward, float colour, float day, float dayShade, float dayAlpha)
        {
            var want = lit && Lit ? Lit : Plain; if (R && R.sharedMaterial != want) R.sharedMaterial = want;
            if (!Lit) return;
            Lit.SetFloat(GainId, gain); Lit.SetFloat(ForwardId, forward); Lit.SetFloat(ColourId, colour);
            Lit.SetFloat(DayId, day); Lit.SetFloat(DayShadeId, dayShade); Lit.SetFloat(DayAlphaId, dayAlpha);
        }

        // the LOOK-D sky term in place of the day term (_Day 0)
        public void Light(bool lit, float gain, float forward, float colour, Look k)
        {
            Light(lit, gain, forward, colour, 0f, 1f, 0f); if (!Lit) return;
            Lit.SetFloat(SkyId, k.Sky); Lit.SetFloat(SkyShadeId, k.SkyShade); Lit.SetFloat(HardId, k.Hard);
            Lit.SetFloat(LitKId, k.LitK); Lit.SetFloat(LitMaxId, k.LitMax); Lit.SetVector(NearFadeId, new Vector4(k.NearFade.x, k.NearFade.y, 0f, 0f)); Lit.SetColor(SkyColorId, k.SkyColor); Lit.SetFloat(BacklitId, k.Backlit);
        }

        void OnDestroy() { if (Lit) Destroy(Lit); if (Plain) Destroy(Plain); if (ownDot && dot) Destroy(dot); }
    }
}
