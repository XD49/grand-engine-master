using GE.Survival.One;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

namespace GE.Survival.Look.Forest
{
    // DAY-LOOK-1 (Coder 7, 1 Jan 2027, the director: "we have to have consistent sun direction too ... according to real world directions").
    // THE ONE COMPASS RULE of the look: 0 = north = +z, 90 = east = +x, 180 = south = -z, 270 = west = -x. Height in degrees over the horizon.
    // The sun, the moon, the sky's glow, the shafts and the snow's shade read a direction made HERE and nowhere else.
    // (The wind rows and the crash site's wind frame keep their own numbers; how they sit on this compass is in reports/lead/day-look-1/README.md.)
    public static class WorldCompass
    {
        /// <summary>The unit direction TOWARD a point of the sky at this compass yaw and height</summary>
        public static Vector3 Toward(float yawDeg, float heightDeg)
        {
            float r = yawDeg * Mathf.Deg2Rad, e = heightDeg * Mathf.Deg2Rad;
            return new Vector3(Mathf.Sin(r) * Mathf.Cos(e), Mathf.Sin(e), Mathf.Cos(r) * Mathf.Cos(e));
        }
        /// <summary>The compass yaw of a world direction (its flat part), 0..360</summary>
        public static float YawOf(Vector3 dir) => Mathf.Repeat(Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg, 360f);
        public static float YawOf(Vector2 xz) => Mathf.Repeat(Mathf.Atan2(xz.x, xz.y) * Mathf.Rad2Deg, 360f);
    }

    // The day's levers, each a switch that is OFF (my-switches rows look.sun_path, look.twilight, look.moon_path, look.day_overcast). With all off nothing here runs and
    // the game's own light stands (OneRig.ApplyLight writes the sun, the fog and the ambient every frame; this class writes AFTER it, so off = the game's own the next frame).
    // World state: everything is made from the world's one clock (rig.Clock); nothing knows a camera or a player. Co-op: every player sees the same sun.
    // NOT a second clock and not a change to the clock: day length, daylight for play (cold, enemies) stay exactly the clock's.
    public static class SunPath
    {
        public static bool Path, Twilight, Moon, Overcast, Haze, Colour;
        public static bool Any => Path || Twilight || Moon || Overcast || Haze || Colour;
        public static bool AirNeeded => Twilight || Overcast || Haze;
        /// <summary>A soft cast shadow falls by day (the ground's blue shade is needed)</summary>
        public static bool SoftShadow => Overcast || Haze;   // the glow in the sky is drawn by the air layer
        public static void AllOff() { Path = Twilight = Moon = Overcast = Haze = Colour = false; }

        // ---------------- the rows (one place) ----------------
        public static float NoonDeg = 12f;                       // the sun's height at noon (a far-north midwinter sun; the CLEAR look's own 22 is not touched)
        public static float RiseYaw = 135f, SetYaw = 225f;       // rises south-east, through south (180) at noon, sets south-west
        public static float TwilightS = 90f;                     // look.twilight: the sun stays under the horizon this long at EACH end of the clock's day, seconds
        public static float MoonPeakDeg = 50f, MoonRiseYaw = 45f, MoonSetYaw = 315f; // the winter full moon rides high: up in the north-east as the sun sets south-west, through south, down in the north-west
        public static float OvercastShadow = 0.4f;               // look.day_overcast: how much of a cast shadow a thin overcast lets through (0 = the white day's none)
        public static Color OvercastSun = new Color(1f, 0.965f, 0.90f), BlueHour = new Color(0.74f, 0.82f, 1f), Band = new Color(1f, 0.62f, 0.38f);

        // look.day_haze (the director, 1 Jan: "the day is not clear but we can see the sun ... God ray effect ... combine the low visibility with this"): the approved foggy
        // day with a low sun standing IN the fog: a pale disc and a wide glow, shafts from the trunks, long soft blue shadows. It brings the sun's path with it.
        public static float HazeShadow = 0.5f;                   // the strength of a cast shadow by day under the hazy sun (the white day's own row is 0)
        public static float HazeVisibility = 1f;                 // 1 = the approved fog distances untouched. The bench's "how much can we combine" sheet sets 2, 4, 12
        public static float HazeGlow = 1f, HazeDisc = 1f, HazeShaft = 0.85f, HazeCool = 0.30f; // the glow round the sun, the disc, how dark a shaft, how much cooler the air away from the sun
        public static Color HazeSunHigh = new Color(1f, 0.95f, 0.84f), HazeSunLow = new Color(1f, 0.78f, 0.55f), HazeAway = new Color(0.80f, 0.88f, 1.0f); // the sun's light through fog at noon, on the horizon; the air on the far side
        // look.day_colour (the director, 1 Jan: "the wash out is too prominent. It need to tone down ... more color now. But not too much"): see ForestLook.Coloured for the grade's share
        public static Color ColourAir = new Color(0.93f, 0.975f, 1.05f), ColourSun = new Color(1f, 0.94f, 0.82f); // the air and the shade a touch blue, the sun's light a touch warm
        public static float ColourSaturation = 22f, ColourContrast = 8f;   // the grade: URP colour adjustments, -100..100 (step 1)
        public static int ColourStep = 2;                        // 1 = a first step, 2 = about double (the director picks)
        public static Color ColourWarm1 = new Color(1.10f, 1.02f, 0.86f), ColourWarm2 = new Color(1.19f, 1.04f, 0.72f); // what the sun's light does to snow it strikes: a faint cream (the shade is blue already)
        public static float ColourSaturation2 = 40f;
        // the hazy sun, second pass (the Lead, 1 Jan): rays, soft shadow edges, the ridge
        public static int HazeShaftMode = 2;                     // 0 = no shafts, 1 = the 20 step march in the air layer, 2 = the smeared half-size picture (a soft bloom round the sun; it does not fan behind upright trunks. The director, 1 Jan: "ray on. I like this one", so 2 is the default)
        public static float HazeRay = 1.0f, HazeRayRound = 1.1f, HazeRaySource = 0.4f; // mode 2: how bright the rays, how far round the sun's place the fog is their source (screen heights)
        public static int HazeRayDiv = 2;                        // mode 2: the rays' picture is the screen's size over this
        public static float HazeSoft = 0.0125f, HazeSoftMaxM = 0.5f; // the sun in fog is a wide lamp: a shadow's edge is this wide per metre from the thing that casts it (0 = the rig's own edge), and never wider than this
        public static bool HazeSoftUrp;                          // the bench: URP's own soft shadow at its widest instead (one fixed blur)
        public static float SunSeenNow { get; private set; } = 1f;

        /// <summary>What the path says now (the bench writes it on every still)</summary>
        public static float SunYawNow { get; private set; }
        public static float SunDegNow { get; private set; }
        public static float MoonYawNow { get; private set; }
        public static float MoonDegNow { get; private set; }
        public static float TwilightNow { get; private set; }
        /// <summary>Toward the body that lights the world now (sun by day, moon by night), world</summary>
        public static Vector3 TowardLight { get; private set; } = Vector3.up;

        static readonly int idSunTo = Shader.PropertyToID("_GE_SunTo"), idGlow = Shader.PropertyToID("_GEF_SunGlow"), idGlow2 = Shader.PropertyToID("_GEF_SunGlow2"), idGlowCol = Shader.PropertyToID("_GEF_SunGlowCol"),
            idBandCol = Shader.PropertyToID("_GEF_SunBandCol"), idWx = Shader.PropertyToID("_GE_Wx"),
            idHaze = Shader.PropertyToID("_GEF_Haze"), idHaze2 = Shader.PropertyToID("_GEF_Haze2"), idHazeCol = Shader.PropertyToID("_GEF_HazeCol"), idHazeCool = Shader.PropertyToID("_GEF_HazeCool");
        /// <summary>How strongly the hazy sun shows now, 0..1 (0 at night and with the switch off)</summary>
        public static float HazeNow { get; private set; }

        /// <summary>The sun at clock time t: compass yaw and height, deg. Up from the middle of the dawn turn to the middle of the evening turn (as the CLEAR look's sun);
        /// with `twilightS` it comes up that much later and goes down that much earlier, and sinks at most 18 deg under the horizon in the night.</summary>
        public static void SunAt(DayClockSettings s, float t, float twilightS, out float yaw, out float deg)
        {
            float cyc = DayClock.CycleS(s), turn = DayClock.TurnS(s), up = DayClock.DayS(s), u = Mathf.Repeat(t + turn * 0.5f, cyc);
            float a = Mathf.Clamp(twilightS, 0f, up * 0.3f), b = up - a, span = Mathf.DeltaAngle(RiseYaw, SetYaw); if (span <= 0f) span += 360f;
            if (u >= a && u <= b) { float x = (u - a) / (b - a); yaw = RiseYaw + span * x; deg = NoonDeg * Mathf.Sin(Mathf.PI * x); return; }
            // under the horizon: on round through the north; it sinks 1 deg per 15 s of the clock at first (6 deg = the end of the blue hour at 90 s), 18 at most
            float since = u > b ? u - b : u + cyc - b, night = cyc - (b - a), y = since / night;
            yaw = Mathf.Repeat(SetYaw + (360f - span) * y, 360f); deg = -Mathf.Min(18f, Mathf.Min(since, night - since) / 15f);
        }
        /// <summary>The moon at clock time t: up exactly while the sun (without twilight) is down</summary>
        public static void MoonAt(DayClockSettings s, float t, out float yaw, out float deg)
        {
            float cyc = DayClock.CycleS(s), turn = DayClock.TurnS(s), up = DayClock.DayS(s), u = Mathf.Repeat(t + turn * 0.5f, cyc);
            float span = Mathf.DeltaAngle(MoonRiseYaw, MoonSetYaw); if (span <= 0f) span += 360f;
            if (u < up) { float x0 = u / up; yaw = Mathf.Repeat(MoonSetYaw + (360f - span) * x0, 360f); deg = -MoonPeakDeg * Mathf.Sin(Mathf.PI * x0); return; }
            float x = (u - up) / (cyc - up); yaw = Mathf.Repeat(MoonRiseYaw + span * x, 360f); deg = MoonPeakDeg * Mathf.Sin(Mathf.PI * x);
        }

        /// <summary>Once a frame from ForestLook, AFTER the rig's own light (OneRig 5000) and the weather's day look (DayLook 6000)</summary>
        public static void Frame(OneRig rig)
        {
            if (!Any || !rig || rig.Clock == null) { Release(); return; }
            var s = rig.Clock.S; float t = rig.Clock.T, d = rig.Clock.Light;
            SunAt(s, t, Twilight ? TwilightS : 0f, out float sy, out float sd); MoonAt(s, t, out float my, out float md);
            SunYawNow = sy; SunDegNow = sd; MoonYawNow = my; MoonDegNow = md;
            var sun = rig.Sun; var toSun = WorldCompass.Toward(sy, sd);
            Vector3 toward = sun ? -sun.transform.forward : Vector3.up;   // the game's own (one fixed direction in every weather but CLEAR)
            bool path = Path || Haze; // the hazy sun brings the path with it (one switch for the director)
            if (sun && (path || Moon))
            {
                Quaternion own = sun.transform.rotation, rot = own; float k = 1f;
                if (path && sd > 0f)
                {   // the sun is up: it stands where the path says. Never flatter than 1.5 deg (a light lying in the ground plane lights nothing and its shadows run for ever)
                    rot = Quaternion.LookRotation(-WorldCompass.Toward(sy, Mathf.Max(sd, 1.5f)));
                    if (!Moon) rot = Quaternion.Slerp(own, rot, d);            // without the moon's own path the night keeps the game's direction: the light swings over in the turn
                    k = Mathf.SmoothStep(0.25f, 1f, Mathf.InverseLerp(0f, 5f, sd)); // a sun on the horizon shines through far more air: weaker
                }
                else if (path && Twilight && d > 0.5f) k = 0f;                  // blue hour: the sun is down while the clock still says day: no direct light, the sky alone lights
                if (Moon && md > 0f && sd <= 0f)
                {
                    rot = Quaternion.LookRotation(-WorldCompass.Toward(my, Mathf.Max(md, 3f)));
                    k = Mathf.Lerp(0.3f, 1f, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0f, 12f, md)));
                }
                sun.transform.rotation = rot; sun.intensity *= k; toward = -sun.transform.forward;
                if (path && sd > 0f && RenderSettings.skybox && RenderSettings.skybox.HasProperty("_SunDir")) RenderSettings.skybox.SetVector("_SunDir", toSun); // the CLEAR look's sky disc follows
            }
            TowardLight = toward;
            Shader.SetGlobalVector(idSunTo, new Vector4(toward.x, toward.y, toward.z, sd));

            // BRIGHT OVERCAST: the cloud is thin enough to show where the sun stands: a pale bright patch there, a soft long shadow from every trunk, the lit side a touch warm
            float over = Overcast ? d * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-1f, 4f, sd)) : 0f;
            if (over > 0f && sun) { sun.shadowStrength = Mathf.Max(sun.shadowStrength, OvercastShadow * over); sun.color = Color.Lerp(sun.color, sun.color * OvercastSun, over); }

            // THE HAZY SUN: shadows at part strength, the sun's light warm (warmer the lower it stands: more air on the way takes the blue out)
            float hz = Haze ? d * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-1f, 3f, sd)) : 0f; HazeNow = hz;
            var hazeSun = Color.Lerp(HazeSunLow, HazeSunHigh, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(1f, 11f, sd)));
            // (the light itself takes only a third of that warmth: the Lead saw his grey body turn beige with his back to the sun. The cream is laid on the snow the sun strikes, in the ground's shader)
            if (hz > 0f && sun)
            {
                sun.shadowStrength = Mathf.Max(sun.shadowStrength, HazeShadow * hz); sun.color = Color.Lerp(sun.color, sun.color * Color.Lerp(Color.white, hazeSun, 0.3f), hz);
                if (HazeSoftUrp) { if (!urpSoft) shadows0 = sun.shadows; softSun = sun; sun.shadows = LightShadows.Soft; var ad = sun.GetUniversalAdditionalLightData(); if (ad) ad.softShadowQuality = SoftShadowQuality.High; urpSoft = true; }
            }
            if (urpSoft && !(HazeSoftUrp && hz > 0f)) SoftBack();
            // MORE COLOUR: the air and the shade a touch blue, the sun's light a touch warm (the grade's share is ForestLook.Coloured)
            if (Colour)
            {
                var fog = RenderSettings.fogColor * ColourAir; fog.a = 1f; RenderSettings.fogColor = fog; RenderSettings.ambientLight *= ColourAir;
                foreach (var cam in Camera.allCameras) if (cam.cameraType == CameraType.Game && cam.clearFlags == CameraClearFlags.SolidColor) cam.backgroundColor = fog;
                var wx = Shader.GetGlobalVector(idWx); var lin = ColourAir.linear; Shader.SetGlobalVector(idWx, new Vector4(wx.x * lin.r, wx.y * lin.g, wx.z * lin.b, wx.w));
            }

            var warm = ColourStep >= 2 ? ColourWarm2 : ColourWarm1;
            {   // the cream on sunlit snow: full with a sun that casts (the hazy sun, a clear day), a third on the white day (its sun is only a tone in the cloud)
                float wa = Colour ? d * Mathf.Lerp(0.35f, 1f, sun ? Mathf.Clamp01(sun.shadowStrength * 2f) : 0f) : 0f;
                Shader.SetGlobalVector(idWarm, new Vector4(warm.r, warm.g, warm.b, wa));
                Shader.SetGlobalVector(idSoft, new Vector4(HazeSoftUrp ? 0f : HazeSoft * hz, HazeSoftMaxM, 0f, 0f));
                if (Colour) hazeSun *= warm;   // and the glow in the fog carries the same cream
            }
            // TWILIGHT, the blue hour: the sun is under the horizon, the whole sky is the lamp and it is blue; a warm band lies on the horizon where the sun went
            float tw = Twilight ? d * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(1.5f, -3f, sd)) * (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-7f, -12f, sd))) : 0f;
            TwilightNow = tw;
            if (tw > 0f)
            {
                var tint = Color.Lerp(Color.white, BlueHour, tw);
                var fog = RenderSettings.fogColor * tint; fog.a = 1f; RenderSettings.fogColor = fog; RenderSettings.ambientLight *= tint;
                foreach (var cam in Camera.allCameras) if (cam.cameraType == CameraType.Game && cam.clearFlags == CameraClearFlags.SolidColor) cam.backgroundColor = fog;
                var wx = Shader.GetGlobalVector(idWx); var lin = ((Color)tint).linear; Shader.SetGlobalVector(idWx, new Vector4(wx.x * lin.r, wx.y * lin.g, wx.z * lin.b, wx.w)); // the snow's day air colour goes with the fog (DayLook wrote it this frame)
            }
            // what the air layer draws in the sky: xyz toward the sun, w the patch's strength; 2: x its tightness, y 1 / fog end, z the horizon band's strength
            float fogEnd = Mathf.Max(20f, RenderSettings.fogEndDistance);
            Shader.SetGlobalVector(idGlow, new Vector4(toSun.x, toSun.y, toSun.z, over * 0.55f));
            Shader.SetGlobalVector(idGlow2, new Vector4(5f, 1f / fogEnd, tw * 0.32f, 0f));
            Shader.SetGlobalVector(idGlowCol, (Vector4)(RenderSettings.fogColor.linear * ((Color)OvercastSun).linear));
            Shader.SetGlobalVector(idBandCol, (Vector4)(Band.linear * RenderSettings.fogColor.linear.maxColorComponent * 1.6f));
            // the hazy sun in the air layer: xyz toward the sun, w how strongly; 2: x the disc, y the shafts, z 1 / fog end (written per camera), w the cool far side
            float top = RenderSettings.fogColor.linear.maxColorComponent;
            Shader.SetGlobalVector(idHaze, new Vector4(toSun.x, toSun.y, toSun.z, hz * HazeGlow));
            Shader.SetGlobalVector(idHaze2, new Vector4(HazeDisc, HazeShaftMode == 1 ? HazeShaft : 0f, 1f / fogEnd, HazeCool));
            Shader.SetGlobalVector(idHazeCol, (Vector4)(hazeSun.linear * top));
            Shader.SetGlobalVector(idHazeCool, (Vector4)(RenderSettings.fogColor.linear * HazeAway.linear));
        }

        // VISIBILITY (only the bench's sheet moves it from 1): the fog's distances are stretched for ONE camera's draw and put back right after it, so the game's own
        // fog rows, the weather's day look and anything that reads the fog between frames never see the stretched numbers.
        static float start0, end0, far0; static bool stretched, urpSoft; static LightShadows shadows0; static Light softSun;
        static void SoftBack() { if (urpSoft && softSun) { var ad = softSun.GetUniversalAdditionalLightData(); if (ad) ad.softShadowQuality = SoftShadowQuality.UsePipelineSettings; softSun.shadows = shadows0; } urpSoft = false; }
        static readonly int idWarm = Shader.PropertyToID("_GEF_Warm"), idSoft = Shader.PropertyToID("_GEF_Soft"), idHaze3 = Shader.PropertyToID("_GEF_Haze3"), idRaySun = Shader.PropertyToID("_GEF_RaySun"), idRayPrm = Shader.PropertyToID("_GEF_RayPrm"), idRayTex = Shader.PropertyToID("_GEF_ShaftTex");
        static RayPass rays; static Material rayMat; static float seen = 1f; static int seenFrame = -1; static Vector3 seenAt;
        static readonly float[] ridgeM = { 15f, 30f, 50f, 80f, 120f, 180f, 260f, 380f, 550f, 800f };

        /// <summary>Per camera, from ForestLook: is the sun hidden by the land from here (then no disc, no rays, a weaker glow), and the rays' own small pass</summary>
        public static void CameraHaze(Camera cam, System.Func<float, float, float> landHeight)
        {
            if (HazeNow <= 0f) { Shader.SetGlobalVector(idHaze3, Vector4.zero); return; }
            var at = cam.transform.position; var toSun = WorldCompass.Toward(SunYawNow, SunDegNow);
            if (cam.cameraType == CameraType.Game && seenFrame != Time.frameCount)
            {   // THE RIDGE: the land's skyline toward the sun, read at ten distances. A sun 12 deg up is hidden by any hill taller than a fifth of its distance
                seenFrame = Time.frameCount; float sky = -90f; var flat = new Vector2(toSun.x, toSun.z).normalized;
                if (landHeight != null) foreach (float r in ridgeM) sky = Mathf.Max(sky, Mathf.Atan2(landHeight(at.x + flat.x * r, at.z + flat.y * r) - at.y, r) * Mathf.Rad2Deg);
                float want = landHeight == null ? 1f : Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(sky - 0.5f, sky + 2f, SunDegNow));
                bool jump = (at - seenAt).sqrMagnitude > 9f; seenAt = at;   // a cut (the bench, a respawn): no fade
                seen = !jump && Application.isPlaying && Time.deltaTime > 0f ? Mathf.MoveTowards(seen, want, Time.deltaTime * 1.2f) : want; SunSeenNow = seen;
            }
            float ray = 0f;
            if (HazeShaftMode == 2 && seen > 0.01f && Vector3.Dot(cam.transform.forward, toSun) > 0.05f)
            {
                var vp = cam.WorldToViewportPoint(at + toSun * 1000f); float off = Mathf.Max(Mathf.Abs(vp.x - 0.5f), Mathf.Abs(vp.y - 0.5f)) - 0.5f;
                ray = HazeRay * seen * HazeNow * Mathf.Clamp01(1f - off / 0.45f);       // the rays fade as the sun's place leaves the screen
                if (ray > 0f)
                {
                    if (!rayMat) { var sh = Resources.Load<Shader>("ForestSunShaft"); if (sh) rayMat = new Material(sh) { hideFlags = HideFlags.HideAndDontSave }; }
                    var ad = cam.GetUniversalAdditionalCameraData();
                    if (rayMat && ad && ad.scriptableRenderer != null)
                    {
                        rays ??= new RayPass(); rays.mat = rayMat; rays.div = Mathf.Max(1, HazeRayDiv);
                        rays.sun = new Vector4(vp.x, vp.y, 1f / Mathf.Max(20f, RenderSettings.fogEndDistance), cam.aspect); rays.round = HazeRayRound; rays.source = HazeRaySource;
                        ad.scriptableRenderer.EnqueuePass(rays);
                    }
                    else ray = 0f;
                }
            }
            Shader.SetGlobalVector(idHaze3, new Vector4(seen, ray, 0f, 0f));
        }

        sealed class RayPass : ScriptableRenderPass
        {
            public Material mat; public Vector4 sun; public float round, source; public int div = 2;
            sealed class D { public Material mat; public TextureHandle src; public int pass; public Vector4 sun, prm; }
            public RayPass() { renderPassEvent = RenderPassEvent.BeforeRenderingTransparents; ConfigureInput(ScriptableRenderPassInput.Depth); }
            public override void RecordRenderGraph(RenderGraph rg, ContextContainer frame)
            {
                var res = frame.Get<UniversalResourceData>(); var cd = frame.Get<UniversalCameraData>(); if (!mat || !res.cameraDepthTexture.IsValid()) return;
                var desc = new TextureDesc(Mathf.Max(8, cd.cameraTargetDescriptor.width / div), Mathf.Max(8, cd.cameraTargetDescriptor.height / div))
                    { format = GraphicsFormat.R8_UNorm, filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, clearBuffer = false, name = "GEF sun rays" };
                TextureHandle a = rg.CreateTexture(desc), b = rg.CreateTexture(desc);
                Step(rg, res.cameraDepthTexture, a, 0, 0f, false); Step(rg, a, b, 1, 1f, false); Step(rg, b, a, 1, 1f / 8f, false); Step(rg, a, b, 1, 1f / 64f, true);
            }
            void Step(RenderGraph rg, TextureHandle src, TextureHandle dst, int pass, float span, bool last)
            {
                using var bld = rg.AddRasterRenderPass<D>("GEF sun rays " + pass, out var d);
                d.mat = mat; d.src = src; d.pass = pass; d.sun = sun; d.prm = new Vector4(round, span, source, 0f);
                bld.UseTexture(src); bld.SetRenderAttachment(dst, 0); bld.AllowGlobalStateModification(true); if (last) bld.SetGlobalTextureAfterPass(dst, idRayTex);
                bld.SetRenderFunc((D x, RasterGraphContext c) =>
                {
                    c.cmd.SetGlobalVector(idRaySun, x.sun); c.cmd.SetGlobalVector(idRayPrm, x.prm);
                    Blitter.BlitTexture(c.cmd, x.src, new Vector4(1f, 1f, 0f, 0f), x.mat, x.pass);
                });
            }
        }
        public static void CameraBegin(Camera cam)
        {
            if (!Haze || HazeVisibility == 1f || stretched || cam.cameraType != CameraType.Game) return;
            start0 = RenderSettings.fogStartDistance; end0 = RenderSettings.fogEndDistance; far0 = cam.farClipPlane; stretched = true;
            RenderSettings.fogStartDistance = start0 * HazeVisibility; RenderSettings.fogEndDistance = end0 * HazeVisibility; cam.farClipPlane = Mathf.Max(far0, end0 * HazeVisibility + 5f);
            Shader.SetGlobalVector(idHaze2, new Vector4(HazeDisc, HazeShaftMode == 1 ? HazeShaft : 0f, 1f / Mathf.Max(20f, end0 * HazeVisibility), HazeCool));
        }
        public static void CameraEnd(Camera cam)
        {
            if (!stretched) return; stretched = false;
            RenderSettings.fogStartDistance = start0; RenderSettings.fogEndDistance = end0; if (cam) cam.farClipPlane = far0;
        }

        public static void Release()
        {
            SoftBack();
            foreach (int id in new[] { idGlow, idGlow2, idGlowCol, idBandCol, idHaze, idHaze2, idHazeCol, idHazeCool, idWarm, idSoft, idHaze3 }) Shader.SetGlobalVector(id, Vector4.zero); HazeNow = 0f;
            Shader.SetGlobalVector(idSunTo, new Vector4(0f, 1f, 0f, 0f)); TwilightNow = 0f;
        }
    }
}
