using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // WX-0 (Coder 3, stills only): three looks behind ONE knob, ring1_weather_look.
    //   0 = today's dusk, untouched (also the "night" state);  1 = white day;  2 = blizzard.
    // White day: fog, sky and snow one dirty grey-white (ring1_wx_air_*), sight ring1_wx_day_sight_m, a weak flat sun, no shadows.
    // Blizzard: the same colours pulled in to ring1_wx_bliz_sight_m, many fast slanted grey streaks, a whiter haze at the screen edges.
    // It edits nobody's file: it makes itself, runs after the camera, the mood, LookV2 and the terrain scene each frame, and only
    // overrides while the knob is 1 or 2. The snow ground goes to the air's colour by one shader global (_GE_Wx: rgb, amount).
    [DefaultExecutionOrder(30000)]
    public class WeatherLook : MonoBehaviour
    {
        public static WeatherLook I;
        public static int State => Mathf.Clamp(Knobs.GetI("ring1_weather_look", 0), 0, 2);
        static float K(string k, float d) => Knobs.Get("ring1_wx_" + k, d);
        static readonly int idWx = Shader.PropertyToID("_GE_Wx"), idExpFog = Shader.PropertyToID("_ExpFog"), idFlake = Shader.PropertyToID("_ExpFlake");
        public static Color Air(int state) => new Color(K("air_r", 0.8f), K("air_g", 0.82f), K("air_b", 0.84f)) * (state == 2 ? K("bliz_bright", 1.04f) : 1f);
        public float Sight; // the stills tool reads it

        class Flakes { public ParticleSystem ps; public ParticleSystemRenderer r; public int max; public float rate, life, fall, wx, wz, size0, size1, vscale, maxScreen; public Color col; public ParticleSystemRenderMode mode; public Vector3 lastBase; }
        readonly List<Flakes> flakes = new List<Flakes>(); float nextFind; int was = -1;
        Light sun; LightShadows sunShadows; Color amb0; Transform haze; Material hazeMat;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Init() { if (!I) Make(); }
        public static WeatherLook Make()
        {
            var go = new GameObject("WeatherLook"); if (Application.isPlaying) DontDestroyOnLoad(go);
            I = go.AddComponent<WeatherLook>(); return I;
        }
        void OnDestroy() { if (I == this) { I = null; Shader.SetGlobalVector(idWx, Vector4.zero); } }
        void LateUpdate() => Step(Camera.main, Time.unscaledTime);

        public void Step(Camera cam, float now)
        {
            int st = cam ? State : 0;
            if (st != was) Change(st);
            if (st == 0) return;
            var air = Air(st); bool bl = st == 2;
            // the air: fog, sky and clear colour are one
            float sight = Mathf.Max(3f, bl ? K("bliz_sight_m", 15f) : K("day_sight_m", 90f)), start = Mathf.Min(sight - 1f, bl ? K("bliz_start_m", 0.5f) : K("day_start_m", 3f));
            var ef = Shader.GetGlobalVector(idExpFog); float baseEnd = Mathf.Max(1f, Knobs.Get("explore_fog_end_m", 80f));
            bool terrain = Explore.Ring1Terrain.I && Explore.Ring1Terrain.I.Ready;
            if (terrain) sight *= Mathf.Lerp(1f, Mathf.Max(1f, RenderSettings.fogEndDistance / baseEnd), bl ? K("bliz_high", 0.3f) : 1f); // the explore world's thinner fog up high
            RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Linear; RenderSettings.fogColor = air;
            RenderSettings.fogStartDistance = start; RenderSettings.fogEndDistance = sight; Sight = sight;
            cam.backgroundColor = air; cam.clearFlags = CameraClearFlags.SolidColor; if (!terrain) cam.farClipPlane = sight + 5f;
            if (terrain) Shader.SetGlobalVector(idExpFog, new Vector4(start, sight, ef.z, ef.w));
            // light: a weak flat sun, no shadows; the ambient carries the picture
            if (!sun) foreach (var l in FindObjectsByType<Light>(FindObjectsSortMode.None)) if (l.type == LightType.Directional) { sun = l; sunShadows = l.shadows; break; }
            if (sun) { sun.intensity = bl ? K("bliz_sun", 0.1f) : K("day_sun", 0.25f); sun.color = Color.white; sun.shadows = LightShadows.None; }
            RenderSettings.ambientLight = air * (bl ? K("bliz_ambient", 0.6f) : K("day_ambient", 0.5f));
            Shader.SetGlobalVector(idWx, new Vector4(air.r, air.g, air.b, Mathf.Clamp01(K("ground", 0.9f))));
            // the flakes
            if (now >= nextFind || now < nextFind - 2f) { nextFind = now + 1f; Find(); }
            foreach (var f in flakes) if (f.ps) Apply(f, bl);
            if (terrain) { var fk = Shader.GetGlobalVector(idFlake); fk.y = 1f; Shader.SetGlobalVector(idFlake, fk); } // the flake's own grey, not dimmed again
            Haze(cam, bl ? K("bliz_edge", 0.55f) : 0f, air);
            refill = false;
        }

        void Change(int st)
        {
            if (was <= 0 && st > 0) amb0 = RenderSettings.ambientLight;
            if (st == 0)
            {
                Shader.SetGlobalVector(idWx, Vector4.zero);
                if (sun) sun.shadows = sunShadows;
                if (was > 0) RenderSettings.ambientLight = amb0;
                foreach (var f in flakes) if (f.ps) Restore(f);
                if (haze) haze.gameObject.SetActive(false);
                if (Explore.Ring1Terrain.I && Explore.Ring1Terrain.I.Bench) foreach (var l in FindObjectsByType<Light>(FindObjectsSortMode.None)) if (l.type == LightType.Directional) { l.intensity = Knobs.Get("explore_sun", 0.35f); l.color = new Color(0.62f, 0.72f, 1f); }
            }
            was = st; nextFind = 0f; refill = true;
        }
        bool refill;

        void Find()
        {
            foreach (var ps in FindObjectsByType<ParticleSystem>(FindObjectsSortMode.None))
            {
                if (!ps.name.StartsWith("Snow") || flakes.Exists(x => x.ps == ps)) continue;
                var m = ps.main; var v = ps.velocityOverLifetime; var r = ps.GetComponent<ParticleSystemRenderer>();
                flakes.Add(new Flakes { ps = ps, r = r, max = m.maxParticles, rate = ps.emission.rateOverTime.constant, life = m.startLifetime.constant, fall = Mathf.Max(0.1f, -(v.y.mode == ParticleSystemCurveMode.TwoConstants ? (v.y.constantMin + v.y.constantMax) * 0.5f : v.y.constant)),
                    wx = v.x.mode == ParticleSystemCurveMode.TwoConstants ? (v.x.constantMin + v.x.constantMax) * 0.5f : v.x.constant, wz = v.z.mode == ParticleSystemCurveMode.TwoConstants ? (v.z.constantMin + v.z.constantMax) * 0.5f : v.z.constant,
                    size0 = m.startSize.mode == ParticleSystemCurveMode.TwoConstants ? m.startSize.constantMin : m.startSize.constant, size1 = m.startSize.mode == ParticleSystemCurveMode.TwoConstants ? m.startSize.constantMax : m.startSize.constant,
                    col = m.startColor.color, mode = r.renderMode, vscale = r.velocityScale, maxScreen = r.maxParticleSize });
            }
            flakes.RemoveAll(x => !x.ps);
        }

        void Apply(Flakes f, bool bl)
        {
            var m = f.ps.main; var em = f.ps.emission; var v = f.ps.velocityOverLifetime;
            float mult = Mathf.Max(0.1f, bl ? K("bliz_snow_mult", 9f) : K("day_snow_mult", 1.3f)), fall = f.fall * (bl ? K("bliz_fall_mult", 2.2f) : 1f);
            var w0 = new Vector2(f.wx, f.wz); var wd = w0.sqrMagnitude > 1e-4f ? w0.normalized : Vector2.right; var w = bl ? wd * K("bliz_wind_ms", 14f) : w0;
            float life = f.life * f.fall / fall;
            m.maxParticles = Mathf.Min(60000, Mathf.CeilToInt(f.max * mult)); em.rateOverTime = f.rate * mult * fall / f.fall; m.startLifetime = life;
            v.x = new ParticleSystem.MinMaxCurve(w.x * 0.8f, w.x * 1.2f); v.y = new ParticleSystem.MinMaxCurve(-fall * 1.15f, -fall * 0.85f); v.z = new ParticleSystem.MinMaxCurve(w.y * 0.8f, w.y * 1.2f);
            float g = bl ? K("bliz_flake_grey", 0.5f) : K("day_flake_grey", 0.5f), a = bl ? K("bliz_flake_alpha", 0.7f) : K("day_flake_alpha", 0.7f), sz = bl ? K("bliz_flake_size", 1.5f) : K("day_flake_size", 1f);
            m.startColor = new Color(g, g * 1.02f, g * 1.05f, a); m.startSize = new ParticleSystem.MinMaxCurve(f.size0 * sz, f.size1 * sz);
            if (f.r) { f.r.renderMode = ParticleSystemRenderMode.Stretch; f.r.lengthScale = 1f; f.r.velocityScale = bl ? K("bliz_streak", 0.014f) : K("day_streak", 0.02f); f.r.cameraVelocityScale = 0f; f.r.maxParticleSize = bl ? K("bliz_flake_max_screen", 0.02f) : K("day_flake_max_screen", 0.008f); }
            // upwind, so the faster wind still lands the flakes round the view (the owner placed it for its own wind this frame)
            var t = f.ps.transform; var shift = new Vector3(w.x - f.wx, 0f, w.y - f.wz) * life * 0.5f;
            if ((t.position - f.lastBase).sqrMagnitude > 1e-6f || refill) { t.position -= shift; f.lastBase = t.position; }
            if (refill) { f.ps.Clear(true); f.ps.Simulate(life, true, true, false); f.ps.Play(); }
        }

        void Restore(Flakes f)
        {
            var m = f.ps.main; var em = f.ps.emission; var v = f.ps.velocityOverLifetime;
            m.maxParticles = f.max; em.rateOverTime = f.rate; m.startLifetime = f.life; m.startColor = f.col; m.startSize = new ParticleSystem.MinMaxCurve(f.size0, f.size1);
            v.x = new ParticleSystem.MinMaxCurve(f.wx * 0.8f, f.wx * 1.2f); v.y = new ParticleSystem.MinMaxCurve(-f.fall * 1.15f, -f.fall * 0.85f); v.z = new ParticleSystem.MinMaxCurve(f.wz * 0.8f, f.wz * 1.2f);
            if (f.r) { f.r.renderMode = f.mode; f.r.velocityScale = f.vscale; f.r.maxParticleSize = f.maxScreen; }
            f.ps.Clear(true); f.ps.Simulate(f.life, true, true, false); f.ps.Play();
        }

        // the blizzard's whiter screen edges: a quad just past the near plane, clear in the middle
        void Haze(Camera cam, float k, Color air)
        {
            if (k <= 0f || cam.orthographic) { if (haze) haze.gameObject.SetActive(false); return; }
            if (!haze)
            {
                var go = GameObject.CreatePrimitive(PrimitiveType.Quad); go.name = "Blizzard edge haze"; var c = go.GetComponent<Collider>(); if (c) Destroy(c);
                go.transform.SetParent(transform, false); haze = go.transform;
                const int n = 64; var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
                for (int y = 0; y < n; y++) for (int x = 0; x < n; x++) { float dx = (x + 0.5f) / n * 2f - 1f, dy = (y + 0.5f) / n * 2f - 1f; float d = Mathf.Sqrt(dx * dx * 0.8f + dy * dy); tex.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.45f, 1.15f, d)))); }
                tex.Apply();
                hazeMat = new Material(Shader.Find("Sprites/Default")) { mainTexture = tex, renderQueue = 3900 };
                var r = go.GetComponent<MeshRenderer>(); r.sharedMaterial = hazeMat; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false;
            }
            haze.gameObject.SetActive(true); Place(cam);
            hazeMat.color = new Color(Mathf.Min(1f, air.r * 1.08f), Mathf.Min(1f, air.g * 1.08f), Mathf.Min(1f, air.b * 1.08f), k);
        }
        // sized to the camera that is about to draw (a still's render target has its own shape)
        void Place(Camera cam)
        {
            float d0 = cam.nearClipPlane + 0.05f, h = 2f * d0 * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad);
            haze.SetPositionAndRotation(cam.transform.position + cam.transform.forward * d0, cam.transform.rotation); haze.localScale = new Vector3(h * cam.aspect, h, 1f);
        }
        void OnEnable() { UnityEngine.Rendering.RenderPipelineManager.beginCameraRendering += Begin; }
        void OnDisable() { UnityEngine.Rendering.RenderPipelineManager.beginCameraRendering -= Begin; }
        void Begin(UnityEngine.Rendering.ScriptableRenderContext ctx, Camera cam) { if (haze && haze.gameObject.activeSelf && cam && cam.cameraType == CameraType.Game && !cam.orthographic) Place(cam); }
    }
}
