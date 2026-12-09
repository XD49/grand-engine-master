using UnityEngine;

namespace GrandEngine
{
    // WX-1 (Coder 3): the ONE owner of the weather's look. Behind ring1_weather_on (Weather.On); off, it does nothing.
    // Each frame, after the camera, the mood and LookV2 have set today's dusk, it reads what they set ("today"), weighs the
    // weather states (Weather.Weights: the clock's daylight and STORM-1's eased storm look) and blends each state's row of
    // numbers over it. A blank cell is "today", so the night row (empty) leaves the dusk exactly as it is.
    // What it sets: fog colour and distances, the sky (DuskSky's overhead x), the sun (strength, colour, shadow strength), the
    // ambient, how much pale snow ground takes the air colour (shader global _GE_Wx), the snowfall (rate, fall, wind, colour, size,
    // streak), the blizzard's whiter screen edges, and WindSound for the wind loop.
    // While the weather is on, IsoCamera.Fog and Ring1Mood leave the storm look to this (one guarded line each).
    [DefaultExecutionOrder(30000)]
    public class WeatherLook : MonoBehaviour
    {
        public static WeatherLook I;
        static readonly int idWx = Shader.PropertyToID("_GE_Wx");
        // read by others (a frame late is fine): the flake colour for Ring1Mood's far-flake fade, the wind loop's level
        public static float WindSound;
        static Color flake; static bool flakeOn;
        public static Color Flake(Color today) => flakeOn && Weather.On ? flake : today;

        public float Storm, Day, SightBeyond; public Color Air; // tests and the stills tool read these
        readonly float[] w = new float[4];
        Light sun; float shadow0 = -1f; ParticleSystem snow; int max0; bool wasOn; Transform haze; Material hazeMat;
        public WeatherLights Lights; public Vector2 Wind; // part 2: smoke by day, the day glow; the blended wind the smoke leans in

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Init() { if (!I) Make(); }
        public static WeatherLook Make()
        {
            var go = new GameObject("WeatherLook"); if (Application.isPlaying) DontDestroyOnLoad(go);
            I = go.AddComponent<WeatherLook>(); return I;
        }
        void OnDestroy() { if (I == this) { I = null; Off(); } }
        void LateUpdate() => Step(Camera.main, Time.deltaTime);

        static float K(Weather.C c, int s, float today) => Weather.Or(Weather.Cell(s, c), today);
        float Mx(Weather.C c, float today) => Weather.Mix(c, w, today);

        public void Step(Camera cam, float dt)
        {
            if (!Weather.On || !cam) { if (wasOn) Off(); return; }
            wasOn = true;
            // the weights: daylight from the clock (already eased), the storm eased like STORM-1's view
            Day = Weather.Light;
            Storm = Mathf.MoveTowards(Storm, GrandEngine.Storm.Look, dt / Mathf.Max(0.1f, Knobs.Get("ring1_storm_ease_s", 8f)));
            Weather.Weights(Day, Storm, w);

            // the air: one colour for fog, sky and the far snow
            Color fog0 = RenderSettings.fogColor, air = Color.black;
            for (int s = 0; s < 4; s++)
            {
                if (w[s] <= 0f) continue;
                var c = new Color(K(Weather.C.air_r, s, fog0.r), K(Weather.C.air_g, s, fog0.g), K(Weather.C.air_b, s, fog0.b)) * K(Weather.C.air_mult, s, 1f);
                air += c * w[s];
            }
            air.a = 1f; Air = air;
            RenderSettings.fogColor = cam.backgroundColor = air;
            var sky = RenderSettings.skybox;
            if (sky && sky.HasProperty("_Top")) sky.SetFloat("_Top", Mathf.Clamp01(Mx(Weather.C.sky_top, sky.GetFloat("_Top"))));
            // the distances (third person only: the build view keeps its own fog)
            var en = Engineer.I;
            if (IsoCamera.Third && RenderSettings.fog)
            {
                float d = en ? Vector3.Distance(cam.transform.position, en.transform.position) : 0f;
                float s0 = RenderSettings.fogStartDistance, e0 = RenderSettings.fogEndDistance;
                SightBeyond = Mathf.Max(1f, Mx(Weather.C.sight_m, Mathf.Max(1f, e0 - d)));
                float e = d + SightBeyond, st = Mathf.Clamp(Mx(Weather.C.start_m, s0), 0f, e - 1f);
                RenderSettings.fogStartDistance = st; RenderSettings.fogEndDistance = e;
                cam.farClipPlane = Mathf.Max(cam.farClipPlane, e + 5f);
            }
            // the light
            if (!sun) foreach (var l in FindObjectsByType<Light>(FindObjectsSortMode.None)) if (l.type == LightType.Directional) { sun = l; shadow0 = l.shadowStrength; break; }
            if (sun)
            {
                float i0 = sun.intensity; var c0 = sun.color;
                sun.intensity = Mathf.Max(0f, Mx(Weather.C.sun, i0));
                sun.color = new Color(Mx(Weather.C.sun_r, c0.r), Mx(Weather.C.sun_g, c0.g), Mx(Weather.C.sun_b, c0.b));
                sun.shadowStrength = Mathf.Clamp01(Mx(Weather.C.shadow, shadow0));
            }
            Color amb0 = RenderSettings.ambientLight, amb = Color.black;
            for (int s = 0; s < 4; s++)
            {
                if (w[s] <= 0f) continue;
                float a = Weather.Cell(s, Weather.C.ambient);
                amb += (float.IsNaN(a) ? amb0 : AirOf(s, fog0) * a) * w[s];
            }
            amb.a = 1f; RenderSettings.ambientLight = amb;
            Shader.SetGlobalVector(idWx, new Vector4(air.r, air.g, air.b, Mathf.Clamp01(Mx(Weather.C.ground, 0f))));
            // the snow
            Snow();
            // the whiter screen edges, and the wind loop's level
            Haze(cam, Mathf.Clamp01(Mx(Weather.C.edge, 0f)), air);
            WindSound = Mathf.Clamp01(Mx(Weather.C.wind_sound, 0f));
            // smoke by day, fire by night; small lights glow brighter by day
            (Lights ??= new WeatherLights(transform)).Step(Mx(Weather.C.smoke, 0f), Mx(Weather.C.glow, 1f), Wind, dt);
        }
        static Color AirOf(int s, Color fog0) =>
            new Color(K(Weather.C.air_r, s, fog0.r), K(Weather.C.air_g, s, fog0.g), K(Weather.C.air_b, s, fog0.b)) * K(Weather.C.air_mult, s, 1f);

        // Ring1Mood's snow, as it set it this frame (today), changed by the blended rows
        void Snow()
        {
            if (!snow && Ring1Mood.I) { var t = Ring1Mood.I.transform.Find("Snow"); if (t) { snow = t.GetComponent<ParticleSystem>(); max0 = snow ? snow.main.maxParticles : 0; } }
            flakeOn = false; Wind = new Vector2(Knobs.Get("snow_wind_x_ms", 1.2f), Knobs.Get("snow_wind_z_ms", 0.4f));
            if (!snow || !snow.isPlaying) return;
            var m = snow.main; var em = snow.emission; var v = snow.velocityOverLifetime; var r = snow.GetComponent<ParticleSystemRenderer>();
            float rate0 = em.rateOverTime.constant, fall0 = Mathf.Max(0.1f, -(v.y.constantMin + v.y.constantMax) * 0.5f);
            var w0 = new Vector2((v.x.constantMin + v.x.constantMax) * 0.5f, (v.z.constantMin + v.z.constantMax) * 0.5f);
            var dir = w0.sqrMagnitude > 1e-4f ? w0.normalized : Vector2.right;
            Color c0 = m.startColor.color; float lo0 = m.startSize.constantMin, hi0 = m.startSize.constantMax;
            float mult = Mathf.Max(0.05f, Mx(Weather.C.snow_mult, 1f)), fall = fall0 * Mathf.Max(0.1f, Mx(Weather.C.fall_mult, 1f));
            Vector2 wind = Vector2.zero; Color col = Color.clear;
            for (int s = 0; s < 4; s++)
            {
                if (w[s] <= 0f) continue;
                float ws = Weather.Cell(s, Weather.C.wind_ms); wind += (float.IsNaN(ws) ? w0 : dir * ws) * w[s];
                float g = Weather.Cell(s, Weather.C.flake_grey);
                var cs = float.IsNaN(g) ? c0 : new Color(g, g * 1.02f, g * 1.05f, c0.a); cs.a = K(Weather.C.flake_alpha, s, c0.a);
                col += cs * w[s];
            }
            float size = Mathf.Max(0.05f, Mx(Weather.C.flake_size, 1f));
            m.maxParticles = Mathf.Min(60000, Mathf.CeilToInt(max0 * Mathf.Max(1f, mult * fall / fall0)));
            em.rateOverTime = rate0 * mult * fall / fall0; // the same depth of snow in the air at a faster fall, times the row
            float life = m.startLifetime.constant * fall0 / fall; m.startLifetime = life;
            v.x = new ParticleSystem.MinMaxCurve(wind.x * 0.8f, wind.x * 1.2f); v.y = new ParticleSystem.MinMaxCurve(-fall * 1.15f, -fall * 0.85f); v.z = new ParticleSystem.MinMaxCurve(wind.y * 0.8f, wind.y * 1.2f);
            m.startColor = col; flake = col; flakeOn = true; Wind = wind;
            m.startSize = new ParticleSystem.MinMaxCurve(lo0 * size, hi0 * size);
            if (r) { r.velocityScale = Mathf.Max(0f, Mx(Weather.C.streak, r.velocityScale)); r.maxParticleSize = Mathf.Max(0.001f, Mx(Weather.C.flake_max_screen, r.maxParticleSize)); }
            // upwind: Ring1Mood placed the box for its own wind and fall this frame; move it for ours, so the flakes still land round the view
            float h = Knobs.Get("snow_height_m", 10f); var t2 = snow.transform;
            var shift = new Vector3(w0.x * h / fall0 - wind.x * h / fall, 0f, w0.y * h / fall0 - wind.y * h / fall) * 0.5f;
            t2.position += shift;
        }

        void Off()
        {
            wasOn = false; flakeOn = false; WindSound = 0f; Storm = 0f;
            Shader.SetGlobalVector(idWx, Vector4.zero);
            if (sun && shadow0 >= 0f) sun.shadowStrength = shadow0;
            if (snow) { var m = snow.main; if (max0 > 0) m.maxParticles = max0; }
            if (haze) haze.gameObject.SetActive(false);
            Lights?.Off();
            // everything else (fog, sky, sun, ambient, the snow's numbers) its owners set again every frame
        }

        // the blizzard's whiter screen edges: a quad just past the near plane, clear in the middle and kept off the bottom
        // (WX-0: a round haze washed out the player's legs)
        void Haze(Camera cam, float k, Color air)
        {
            if (k <= 0.001f || cam.orthographic) { if (haze) haze.gameObject.SetActive(false); return; }
            if (!haze)
            {
                var go = GameObject.CreatePrimitive(PrimitiveType.Quad); go.name = "Weather edge haze"; var c = go.GetComponent<Collider>(); if (c) { if (Application.isPlaying) Destroy(c); else DestroyImmediate(c); }
                go.transform.SetParent(transform, false); haze = go.transform;
                const int n = 64; var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
                float low = Mathf.Clamp01(Knobs.Get("ring1_wx_edge_low", 0.35f));
                for (int y = 0; y < n; y++) for (int x = 0; x < n; x++)
                {
                    float dx = (x + 0.5f) / n * 2f - 1f, dy = (y + 0.5f) / n * 2f - 1f; if (dy < 0f) dy *= low;
                    float d = Mathf.Sqrt(dx * dx * 0.8f + dy * dy); tex.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.45f, 1.15f, d))));
                }
                tex.Apply();
                hazeMat = new Material(Shader.Find("Sprites/Default")) { mainTexture = tex, renderQueue = 3900 };
                var r = go.GetComponent<MeshRenderer>(); r.sharedMaterial = hazeMat; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false;
            }
            haze.gameObject.SetActive(true); Place(cam);
            hazeMat.color = new Color(Mathf.Min(1f, air.r * 1.08f), Mathf.Min(1f, air.g * 1.08f), Mathf.Min(1f, air.b * 1.08f), k);
        }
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
