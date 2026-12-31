using GE.Survival.One;
using GE.Survival.Snow;
using GE.Survival.Weather;
using UnityEngine;

namespace GE.Survival.WeatherLook
{
    // WX-DAY (the WX-0 port, the Lead 12-13): the director's white day (the old game's WX-0 sheet) on the survival scenes.
    // Runs after OneRig (5000), which has set the day air, sun and ambient this frame, and after SnowRig's fog. By daylight it:
    //  - pulls the fog in to start 3 m from the camera and end the day sight past the player (the sim's DaySightM: 300 m on the
    //    calmest thin cloud, 90 m an ordinary day, 60 overcast, 35 a front's peak, 15 a blizzard; fog always);
    //  - lets flat open snow take the air colour (GroundVertexLit's _GE_Wx), so the ground meets the fog with no band;
    //  - greys the flakes so they show on white; in a blizzard whitens the air a touch and hazes the screen edges.
    // At night (daylight 0) it changes nothing: the night stays as the scenes have it. Edits neither OneRig nor SnowRig.
    [DefaultExecutionOrder(6000)]
    public sealed class DayLook : MonoBehaviour
    {
        static readonly int idWx = Shader.PropertyToID("_GE_Wx"), idWxPk = Shader.PropertyToID("_GE_WxPk");
        public DayLookSettings Settings;
        OneRig rig; ParticleSystem flakes; Color flake0; bool flakeKept;
        Transform haze; Material hazeMat;
        // read by tests and the stills tools
        public float Day { get; private set; }
        public float Blizzard { get; private set; }
        public float SightM { get; private set; } = -1f;
        public float FogStart { get; private set; }
        public float FogEnd { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            var r = Object.FindAnyObjectByType<OneRig>(); if (!r || r.GetComponent<DayLook>()) return;
            var s = Resources.Load<DayLookSettings>("DayLook"); if (!s) return;
            r.gameObject.AddComponent<DayLook>().Settings = s;
        }

        void LateUpdate()
        {
            if (!rig) rig = GetComponent<OneRig>();
            var s = Settings; if (!s || !rig || rig.Clock == null || !rig.Snow || rig.Snow.Weather == null || rig.Valley == null || !rig.Valley.Ready) { Off(); return; }
            var cam = rig.Valley.Camera ? rig.Valley.Camera.Cam : null; if (!cam) { Off(); return; }
            var w = rig.Snow.Weather; float dt = Time.deltaTime, k = s.easeS > 0f ? 1f - Mathf.Exp(-dt / s.easeS) : 1f;
            Day = Mathf.Clamp01(rig.Clock.Light) * (1f - Mathf.Clamp01(w.ClearSky)); // a clear sky (rare) keeps its own look
            var sim = WeatherSim.Live;
            float sight = sim != null ? sim.DaySightM : w.Kind == WeatherKind.Blizzard ? s.blizzardSightM : w.Kind == WeatherKind.Snowfall ? s.snowfallSightM : w.Kind == WeatherKind.Clear ? s.clearSightM : s.calmSightM;
            float bliz = sim != null ? sim.DayBlizzard : w.Kind == WeatherKind.Blizzard ? 1f : 0f;
            SightM = SightM < 0f ? sight : Mathf.Lerp(SightM, sight, k); Blizzard = Mathf.Lerp(Blizzard, bliz, k);
            float d = Day;

            // the fog: SnowRig set the weather's own this frame (kept at night); by day 3 m to the sight past the player
            float camD = Vector3.Distance(cam.transform.position, rig.Valley.Player.transform.position);
            float st0 = RenderSettings.fogStartDistance, en0 = RenderSettings.fogEndDistance;
            float dayEnd = camD + SightM, dayStart = Mathf.Min(Mathf.Lerp(sim != null ? sim.Profile.dayFogStartM : s.fogStartM, sim != null ? sim.Profile.dayFogStartBlizzardM : s.fogStartBlizzardM, Blizzard), dayEnd - 1f);
            FogStart = Mathf.Lerp(st0, dayStart, d); FogEnd = Mathf.Max(FogStart + 1f, Mathf.Lerp(en0, dayEnd, d));
            RenderSettings.fogStartDistance = FogStart; RenderSettings.fogEndDistance = FogEnd;
            cam.farClipPlane = Mathf.Max(cam.farClipPlane, FogEnd + 5f);

            // the air: OneRig's (day air by day); a blizzard by day a touch whiter
            // ... and the day grey (one knob): the air toward a cool mid grey, the ground a touch under the air and less tied to it
            float gk = Mathf.Clamp01(s.dayGrey) * d;
            var air = Color.Lerp(RenderSettings.fogColor, s.greyAir, gk) * Mathf.Lerp(1f, s.blizzardAirMult, Blizzard * d); air.a = 1f;
            // DAY-DIM-1 (look.day_dim, off): the calm day a little darker, all its parts by one scale; off, no line below writes anything new
            DayDim.Set(rig.LitFrame == Time.frameCount ? d * (1f - Mathf.Clamp01(Blizzard) * (1f - Mathf.Clamp01(DayDim.S.blizzard))) : 0f, air);
            if (DayDim.Now < 1f) { air = DayDim.Dim(air); RenderSettings.ambientLight = DayDim.Dim(RenderSettings.ambientLight); if (rig.Sun) rig.Sun.intensity *= DayDim.Light; }
            RenderSettings.fogColor = air; if (cam.clearFlags == CameraClearFlags.SolidColor) cam.backgroundColor = air;
            float shade = Mathf.Lerp(1f, s.greyGroundShade, gk);
            Shader.SetGlobalVector(idWxPk, new Vector4(s.packedKeepDay, s.packedFeatherDay, 0f, 0f));
            if (DayDim.Now < 1f) shade *= DayDim.Light / DayDim.Now; // the shader takes this colour as an amount of light, not as a screen colour
            Shader.SetGlobalVector(idWx, new Vector4(air.r * shade, air.g * shade, air.b * shade, Mathf.Lerp(s.groundToAir, s.greyGroundToAir, gk) * d));

            // the flakes: grey by day so they show on white
            if (!flakes) foreach (var ps in rig.Snow.GetComponentsInChildren<ParticleSystem>(true)) if (ps.name == "Falling snow") { flakes = ps; break; }
            if (flakes)
            {
                var m = flakes.main; if (!flakeKept) { flake0 = m.startColor.color; flakeKept = true; }
                var g = new Color(s.flakeGrey, s.flakeGrey * 1.02f, s.flakeGrey * 1.05f, s.flakeAlpha); if (DayDim.Now < 1f) g = DayDim.Dim(g);
                m.startColor = Color.Lerp(flake0, g, d);
            }
            Haze(cam, s.blizzardEdge * Blizzard * d, air, s.edgeLow);
        }

        void Off()
        {
            DayDim.None();
            Shader.SetGlobalVector(idWx, Vector4.zero);
            if (flakes && flakeKept) { var m = flakes.main; m.startColor = flake0; }
            if (haze) haze.gameObject.SetActive(false);
        }
        void OnDisable() { Off(); UnityEngine.Rendering.RenderPipelineManager.beginCameraRendering -= Begin; }
        void OnEnable() { UnityEngine.Rendering.RenderPipelineManager.beginCameraRendering += Begin; }
        void OnDestroy() { if (hazeMat) Destroy(hazeMat); }

        // the blizzard's whiter screen edges (the old WeatherLook's): a quad just past the near plane, clear in the middle, kept off the bottom
        void Haze(Camera cam, float k, Color air, float low)
        {
            if (k <= 0.001f || cam.orthographic) { if (haze) haze.gameObject.SetActive(false); return; }
            if (!haze)
            {
                var go = GameObject.CreatePrimitive(PrimitiveType.Quad); go.name = "Day edge haze"; var c = go.GetComponent<Collider>(); if (c) Destroy(c);
                go.transform.SetParent(transform, false); haze = go.transform;
                const int n = 64; var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
                for (int y = 0; y < n; y++) for (int x = 0; x < n; x++)
                {
                    float dx = (x + 0.5f) / n * 2f - 1f, dy = (y + 0.5f) / n * 2f - 1f; if (dy < 0f) dy *= low;
                    float dd = Mathf.Sqrt(dx * dx * 0.8f + dy * dy); tex.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.45f, 1.15f, dd))));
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
        void Begin(UnityEngine.Rendering.ScriptableRenderContext ctx, Camera cam) { if (haze && haze.gameObject.activeSelf && cam && cam.cameraType == CameraType.Game && !cam.orthographic) Place(cam); }
    }
}
