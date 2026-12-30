using GE.Survival.One;
using GE.Survival.Weather;
using UnityEngine;

namespace GE.Survival.WeatherLook
{
    // SNOW-LADDER (the Lead 12-13): one 0..1 intensity from the snowfall and the wind (Value) drives the falling snow, built
    // ENTIRELY from the Cold1 wind streaks (SnowStreaks; the director 12-13: "develop from the wind streak, not the flakes"):
    //  (a) the scene's big flakes (SnowRig) are hidden: their code and the sim's snowfall stay, only the visual goes;
    //  (b) the streaks: at intensity 0 exactly the Cold1 look (rate, size, stretch, box, motion); rising = denser, longer,
    //      faster with the wind (near-horizontal in a blizzard), and from sightFrom the box closes in to the visible range;
    //  (c) a near layer of the same streaks crosses the view from nearFrom; (d) gusts pulse the counts, the speed and the angle;
    //  (e) light: lit only by the local lights at night (dark where nothing lights them), shaded in the air colour by day;
    //  (f) with no weather sim live, the view distance follows the intensity.
    //  (g) Ground-blown snow follows the WIND alone, in the same streak look: low sheets sliding over loose snow, then snow lifted
    //      off drift crests and edges, streaming toward where the drift wind blows. Look only: it moves no snow.
    //  (h) No wind sound exists yet: Value is the hook.
    // Runs after DayLook (6000) and LookTest; edits neither SnowRig nor OneRig.
    [DefaultExecutionOrder(6100)]
    public sealed class SnowIntensity : MonoBehaviour
    {
        public SnowIntensitySettings Settings;
        // stills tools: hold the snowfall at this (cm/h), -1 = the weather's own
        public static float ForceFallCmH = -1f;
        // the look test (L) draws its own streaks and grade while on: the ladder goes quiet (no double snow, no fog fight)
        public static bool YieldToLookTest;
        // NIGHT-BLEND-1: the look test's share of the night (0..1); the ladder's flakes thin by it while the night streaks come in
        public static float YieldShare;
        public static bool LampBeam; // the head light is on (ToolBar): under the look test the ladder snow stays, drawn by the lights alone (no sky term)
        // the cost table's switches
        public bool StreaksOn = true, NearOn = true, BlowOn = true, FogOn = true;
        public float Value { get; private set; }
        // COLD-ZERO-1 (additive): the fog's intensity when another system fixes it (0..1; under 0 = Value, as before)
        [System.NonSerialized] public float FogValue = -1f;
        public float Raw { get; private set; }
        public float Sheet { get; private set; }
        public float Lift { get; private set; }
        public float Gust { get; private set; }
        public int AliveStreaks => streaks ? streaks.Ps.particleCount : 0;
        public int AliveNear => near ? near.Ps.particleCount : 0;
        public int AliveBlow => blow ? blow.Ps.particleCount : 0;
        public int Alive => AliveStreaks + AliveNear + AliveBlow;
        public SnowStreaks Streaks => streaks;
        public float FogEnd { get; private set; }

        OneRig rig; DayLook day; SnowStreaks streaks, near, blow, soft; Renderer flakesR; Texture2D dot; bool started, hid; float sheetAcc, liftAcc;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            var r = Object.FindAnyObjectByType<OneRig>(); if (!r || r.GetComponent<SnowIntensity>()) return;
            var s = Resources.Load<SnowIntensitySettings>("SnowIntensity"); if (!s) return;
            r.gameObject.AddComponent<SnowIntensity>().Settings = s;
        }

        // the intensity the weather asks for now (no easing)
        public static float IntensityOf(SnowIntensitySettings s, float fallCmH, float windMs)
        {
            float lo = Mathf.Log(Mathf.Max(1e-3f, s.fallLowCmH)), hi = Mathf.Log(Mathf.Max(s.fallLowCmH * 1.01f, s.fallHighCmH));
            float f = Mathf.InverseLerp(lo, hi, Mathf.Log(Mathf.Max(1e-3f, fallCmH)));
            float w = Mathf.InverseLerp(s.windLowMs, s.windHighMs, windMs);
            return Mathf.Clamp01(s.fallShare * f + (1f - s.fallShare) * w);
        }
        public static float Sample(float[] a, float t)
        {
            if (a == null || a.Length == 0) return 0f; if (a.Length == 1) return a[0];
            float x = Mathf.Clamp01(t) * (a.Length - 1); int i = Mathf.Min(a.Length - 2, (int)x); return Mathf.Lerp(a[i], a[i + 1], x - i);
        }
        float goodFall, goodWind;
        // SNOW-NAN-1: the number itself while it is one, else the last good one
        public static float Sure(float v, ref float good) { if (float.IsNaN(v) || float.IsInfinity(v)) return good; good = v; return v; }
        // jump to the weather's intensity now (stills)
        public void Snap() { Value = Raw; }

        void LateUpdate()
        {
            if (!rig) rig = GetComponent<OneRig>(); if (!day) day = GetComponent<DayLook>();
            var s = Settings; if (!s || !rig || !rig.Snow || rig.Snow.Weather == null || rig.Valley == null || !rig.Valley.Ready) return;
            var cam = rig.Valley.Camera ? rig.Valley.Camera.Cam : null; if (!cam) return;
            var w = rig.Snow.Weather; float dt = Time.deltaTime, t = Time.time;
            float fall = ForceFallCmH >= 0f ? ForceFallCmH : w.FallCmPerHour, wind = w.WindMs;
            fall = Sure(fall, ref goodFall); wind = Sure(wind, ref goodWind); // SNOW-NAN-1: a number that is no number never reaches the flakes, and Value never stays stuck on one
            Raw = IntensityOf(s, fall, wind);
            Value = !started ? Raw : Mathf.Lerp(Value, Raw, s.easeS > 0f ? 1f - Mathf.Exp(-dt / s.easeS) : 1f); started = true;
            float v = Value;
            float fv = FogValue >= 0f ? FogValue : v;
            NightHaze(s, cam, fv);
            bool beamOnly = YieldToLookTest && LampBeam; // the look test's night with the lamp on: ladder flakes show only where a light falls
            if (YieldToLookTest && !beamOnly) { Quiet(); return; }

            // (d) gusts: a slow pulse, sharpened, scaled by the intensity
            float gn = Mathf.PerlinNoise(t / Mathf.Max(0.2f, s.gustPeriodS), 0.17f) * 2f - 1f; gn = Mathf.Sign(gn) * Mathf.Pow(Mathf.Abs(gn), 0.7f);
            Gust = gn * v; float countMul = (1f + s.gustCount * Gust) * (YieldToLookTest ? 1f : 1f - Mathf.Clamp01(YieldShare)), speedMul = 1f + s.gustSpeed * Gust;
            float yaw = s.gustYawDeg * v * (Mathf.PerlinNoise(t / Mathf.Max(0.2f, s.gustPeriodS) * 0.7f, 3.1f) * 2f - 1f);
            var tw = rig.Snow.WindToward; var dir = Quaternion.Euler(0f, yaw, 0f) * new Vector3(tw.x, 0f, tw.y);
            float gWind = wind * speedMul; var wind3 = dir * (gWind * s.carry);

            // (a) the scene's big flakes: hidden (the sim's snowfall number and SnowRig's code stay)
            if (!flakesR) { var fl = rig.Snow.transform.Find("Falling snow"); if (!fl) foreach (var ps in rig.Snow.GetComponentsInChildren<ParticleSystem>(true)) if (ps.name == "Falling snow") { fl = ps.transform; break; } flakesR = fl ? fl.GetComponent<Renderer>() : null; }
            if (flakesR && s.hideSceneFlakes && !beamOnly) { flakesR.enabled = false; hid = true; }
            else if (beamOnly && flakesR && hid) { flakesR.enabled = true; hid = false; } // the look test decides the scene's flakes
            float dk = day ? day.Day : 0f; bool lit = true;
            // the white veil (the director 12-13): the mass of flakes washes the distance toward the flake colour, stronger up the ladder
            if (s.veilWhite > 0f && dk > 0f && !beamOnly)
            {
                var fc = FlakeColour(s, dk); var fog = Color.Lerp(RenderSettings.fogColor, fc, s.veilWhite * v * dk); fog.a = 1f;
                RenderSettings.fogColor = fog; if (cam.clearFlags == CameraClearFlags.SolidColor) cam.backgroundColor = fog;
            }
            var look = SkyLook(s, dk); if (beamOnly) look.Sky = 0f; // lit by the lamp (and the fire) only: dark air elsewhere keeps the approved night

            // (b) the streaks: the Cold1 look at 0, growing
            if (!dot) dot = SnowStreaks.MakeDot();
            if (!streaks) streaks = SnowStreaks.Make(transform, "Wind streaks (snow ladder)", 60000, s.streakLife, s.streakSize, s.streakAlpha, s.streakBox, s.streakStretch, s.streakMaxScreen.x, dot); if (!streaks.Ps.isPlaying) streaks.Ps.Play();
            float fit = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(s.sightFrom, 1f, v)); float sightW = Mathf.Max(8f, (FogEnd > 0f ? FogEnd : 40f) * s.sightBoxMul);
            {
                var ps = streaks.Ps; var em = ps.emission; em.rateOverTime = StreaksOn && (w.Flakes > 0f || fall > 0f) ? Mathf.Lerp(s.streakRateLow, s.streakRateHigh, Mathf.Pow(v, s.streakRatePow)) * countMul : 0f;
                var m = ps.main; m.startLifetime = new ParticleSystem.MinMaxCurve(s.streakLife.x, s.streakLife.y);
                var sz = Vector2.Lerp(s.streakSize, s.streakSizeHigh, v); m.startSize = new ParticleSystem.MinMaxCurve(sz.x, sz.y); m.startColor = new Color(0.95f, 0.97f, 1f, s.streakAlpha);
                var sh = ps.shape; float sw = Mathf.Lerp(s.streakBox.x, Mathf.Min(s.streakBox.x, sightW), fit); sh.scale = new Vector3(sw, s.streakBox.y, sw);
                // the Cold1 box: from 5.5 m under the eye to 8.5 m over it, set back upwind by the drift in half a life
                ps.transform.position = cam.transform.position + Vector3.up * 1.5f - wind3 * 0.8f;
                var vel = ps.velocityOverLifetime;
                float sp = 0.6f + s.spread * gWind; // each streak its own drift: no single vanishing point
                vel.x = new ParticleSystem.MinMaxCurve(wind3.x - sp, wind3.x + sp); vel.z = new ParticleSystem.MinMaxCurve(wind3.z - sp, wind3.z + sp);
                vel.y = new ParticleSystem.MinMaxCurve(-1.6f - s.spread * gWind * 0.5f, gWind > 4f ? 0.4f + s.spread * gWind * 0.3f : -0.7f);
                float vMax = Mathf.Max(1f, gWind * s.carry * (1f + s.spread) + 1.6f); // the length cap: velocityScale x speed <= streakMaxLenM
                streaks.R.velocityScale = Mathf.Min(Mathf.Lerp(s.streakStretch, s.streakStretchHigh, v), s.streakMaxLenM / vMax); streaks.R.maxParticleSize = Mathf.Lerp(s.streakMaxScreen.x, s.streakMaxScreen.y, v); streaks.R.minParticleSize = Mathf.Min(streaks.R.maxParticleSize, Mathf.Lerp(s.minScreenDayNight.y, s.minScreenDayNight.x, dk));
                streaks.Light(lit, s.gain, s.forward, s.colour, look);
            }

            // (c) the near layer: the same streaks, nearer and faster
            if (!near) near = SnowStreaks.Make(transform, "Near streaks (snow ladder)", 8000, new Vector2(0.5f, 0.9f), s.nearSize, s.streakAlpha, s.nearBox, s.streakStretchHigh, s.nearMaxScreen, dot); if (!near.Ps.isPlaying) near.Ps.Play();
            float nk = NearOn ? Mathf.Pow(Mathf.InverseLerp(s.nearFrom, 1f, v), 1.5f) * (s.nearFrom >= 1f ? 0f : 1f) : 0f;
            float nDark = NearOn ? s.nearDarkRate * (1f - dk) + s.nearDayRate * dk : 0f; // + by day: some always cross the body // LOOK-D: snow close by for the lights to show, at night
            {
                var ps = near.Ps; var em = ps.emission; em.rateOverTime = w.Flakes > 0f || fall > 0f ? (s.nearHigh * nk + nDark) * countMul : 0f;
                var m = ps.main; m.startSize = new ParticleSystem.MinMaxCurve(s.nearSize.x, s.nearSize.y);
                var sh = ps.shape; sh.scale = s.nearBox;
                var nv = wind3 * s.nearSpeed; var fw = cam.transform.forward; fw.y = 0f; fw = fw.sqrMagnitude > 1e-4f ? fw.normalized : Vector3.forward;
                ps.transform.position = cam.transform.position + fw * s.nearAhead - nv * 0.35f;
                ps.transform.rotation = Quaternion.LookRotation(fw);
                var vel = ps.velocityOverLifetime;
                // near pieces cross the view sideways (+- nearCross of their speed along the camera's right)
                var rt = Vector3.Cross(Vector3.up, fw); float cr = s.nearCross * nv.magnitude + 0.8f;
                var lo = nv * 0.85f - new Vector3(Mathf.Abs(rt.x), 0f, Mathf.Abs(rt.z)) * cr; var hi = nv * 1.15f + new Vector3(Mathf.Abs(rt.x), 0f, Mathf.Abs(rt.z)) * cr;
                vel.x = new ParticleSystem.MinMaxCurve(Mathf.Min(lo.x, hi.x) - 0.3f, Mathf.Max(lo.x, hi.x) + 0.3f); vel.z = new ParticleSystem.MinMaxCurve(Mathf.Min(lo.z, hi.z) - 0.3f, Mathf.Max(lo.z, hi.z) + 0.3f);
                vel.y = new ParticleSystem.MinMaxCurve(-2.2f, 0.6f);
                near.R.velocityScale = Mathf.Min(s.streakStretchHigh, s.streakMaxLenM / Mathf.Max(1f, nv.magnitude * (1f + s.nearCross) + 2.2f)); near.R.maxParticleSize = s.nearMaxScreen; near.R.minParticleSize = Mathf.Min(s.nearMaxScreen, Mathf.Lerp(s.minScreenDayNight.y, s.minScreenDayNight.x, dk));
                near.Light(lit, s.gain, s.forward, s.colour, look);
            }

            // (c2) near soft flakes: a few large, out of focus, just in front of the lens (the director 12-13)
            if (!soft) soft = SnowStreaks.Make(transform, "Near soft flakes (snow ladder)", 1500, new Vector2(0.4f, 0.8f), s.softSize, s.softAlpha, s.softBox, 0.01f, s.softMaxScreen, dot); if (!soft.Ps.isPlaying) soft.Ps.Play();
            {
                var ps = soft.Ps; var em = ps.emission; em.rateOverTime = NearOn && (w.Flakes > 0f || fall > 0f) ? Mathf.Lerp(s.softRate.x, s.softRate.y, v) * countMul : 0f;
                var m = ps.main; m.startSize = new ParticleSystem.MinMaxCurve(s.softSize.x, s.softSize.y); m.startColor = new Color(0.95f, 0.97f, 1f, s.softAlpha);
                var sh = ps.shape; sh.scale = s.softBox;
                var fw = cam.transform.forward; fw.y = 0f; fw = fw.sqrMagnitude > 1e-4f ? fw.normalized : Vector3.forward;
                ps.transform.position = cam.transform.position + fw * s.softAhead; ps.transform.rotation = Quaternion.LookRotation(fw);
                var vel = ps.velocityOverLifetime; var sv = wind3 * 0.6f;
                vel.x = new ParticleSystem.MinMaxCurve(sv.x - 1f, sv.x + 1f); vel.z = new ParticleSystem.MinMaxCurve(sv.z - 1f, sv.z + 1f); vel.y = new ParticleSystem.MinMaxCurve(-1.2f, 0.2f);
                soft.R.velocityScale = 0.01f; soft.R.maxParticleSize = s.softMaxScreen; soft.R.minParticleSize = 0f;
                var sl = look; sl.Hard = 0f; sl.NearFade = new Vector2(0.25f, 0.6f);
                soft.Light(lit, s.gain, s.forward, s.colour, sl);
            }

            // (g) ground-blown snow, the wind alone
            Sheet = BlowOn ? Mathf.InverseLerp(s.blowFromMs, s.sheetFullMs, gWind) : 0f;
            Lift = BlowOn ? Mathf.InverseLerp(s.liftFromMs, s.liftFullMs, gWind) : 0f;
            Blow(s, cam, dir, gWind, dt, countMul, look);

            // (f) the view distance from the intensity, while no sim drives the scene
            if (FogOn && WeatherSim.Live == null && !beamOnly)
            {
                float d = day ? day.Day : Mathf.Clamp01(rig.Clock != null ? rig.Clock.Light : 0f);
                float camD = Vector3.Distance(cam.transform.position, rig.Valley.Player.transform.position);
                float nEnd = Sample(s.nightFogM, fv), dEnd = camD + Sample(s.daySightM, fv);
                FogEnd = Mathf.Lerp(nEnd, dEnd, d); float st = Mathf.Lerp(FogEnd * s.fogStartShare, Mathf.Lerp(s.dayFogStartM.x, s.dayFogStartM.y, fv), d);
                RenderSettings.fogStartDistance = Mathf.Min(st, FogEnd - 1f); RenderSettings.fogEndDistance = FogEnd;
                cam.farClipPlane = Mathf.Max(FogEnd + 5f, 30f, GE.Survival.Core.ViewOptions.FarClipMinM);
            }
            else FogEnd = RenderSettings.fogEndDistance;
            // fog on the body (the director 12-13): by day the linear fog already holds bodyFog at the camera-to-body distance (the end, the far sight, unchanged)
            if (RenderSettings.fogMode == FogMode.Linear && dk > 0f && (s.bodyFog.x > 0f || s.bodyFog.y > 0f))
            {
                float camB = Vector3.Distance(cam.transform.position, rig.Valley.Player.transform.position), end = RenderSettings.fogEndDistance;
                float b = Mathf.Clamp(Mathf.Lerp(s.bodyFog.x, s.bodyFog.y, v), 0f, 0.9f), want = end - (end - camB) / (1f - b);
                RenderSettings.fogStartDistance = Mathf.Lerp(RenderSettings.fogStartDistance, Mathf.Min(RenderSettings.fogStartDistance, want), dk);
            }
        }

        // LOOK-D (the director 12-13): a flake is the lit ground snow's colour: albedo x (ambient + the sun on flat ground), never under the air
        // BODY FOG at night (the director 12-13): exp2 cannot hold a near base, so a flat veil of the fog colour tops it up to bodyFogNight at the body
        MeshRenderer haze; Material hazeMat; public float HazeAlpha { get; private set; }
        void NightHaze(SnowIntensitySettings s, Camera cam, float v)
        {
            float dk = day ? day.Day : 0f, nightW = 1f - dk; float a = 0f;
            if (nightW > 0f && RenderSettings.fog && RenderSettings.fogMode != FogMode.Linear && (s.bodyFogNight.x > 0f || s.bodyFogNight.y > 0f))
            {
                float camB = Vector3.Distance(cam.transform.position, rig.Valley.Player.transform.position), dd = RenderSettings.fogDensity * camB;
                float have = RenderSettings.fogMode == FogMode.ExponentialSquared ? 1f - Mathf.Exp(-dd * dd) : 1f - Mathf.Exp(-dd);
                float b = Mathf.Lerp(s.bodyFogNight.x, s.bodyFogNight.y, v); a = Mathf.Clamp01((b - have) / Mathf.Max(0.01f, 1f - have)) * nightW;
            }
            HazeAlpha = a;
            if (a <= 0f) { if (haze) haze.enabled = false; return; }
            if (!haze)
            {
                var sh = Shader.Find("GE/Survival/NearHaze"); if (!sh) return;
                hazeMat = new Material(sh) { name = "Near haze (body fog)" };
                var go = new GameObject("Near haze (body fog)"); go.transform.SetParent(cam.transform, false); go.transform.localPosition = Vector3.forward * (cam.nearClipPlane + 0.05f);
                var m = new Mesh { name = "Haze quad" }; m.vertices = new[] { new Vector3(-1, -1), new Vector3(1, -1), new Vector3(1, 1), new Vector3(-1, 1) }; m.triangles = new[] { 0, 2, 1, 0, 3, 2 }; m.bounds = new Bounds(Vector3.zero, Vector3.one * 1e5f);
                go.AddComponent<MeshFilter>().sharedMesh = m; haze = go.AddComponent<MeshRenderer>(); haze.sharedMaterial = hazeMat;
                haze.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; haze.receiveShadows = false;
            }
            var c = RenderSettings.fogColor; c.a = a; hazeMat.SetColor("_Color", c); haze.enabled = true;
        }
        public static float Luma(Color c) => c.r * 0.2126f + c.g * 0.7152f + c.b * 0.0722f;
        public static Color GroundSnow(SnowIntensitySettings s)
        {
            var sun = RenderSettings.sun; Color l = RenderSettings.ambientLight;
            if (sun && sun.isActiveAndEnabled) l += sun.color * sun.intensity * Mathf.Max(0f, Vector3.Dot(-sun.transform.forward, Vector3.up));
            return l * s.snowAlbedo;
        }
        public static Color FlakeColour(SnowIntensitySettings s, float dk)
        {
            var c = GroundSnow(s); // a flake in the air is lit from all sides (sky dome + snow bounce), the ground from above only
            var a = RenderSettings.fogColor * Mathf.Lerp(1f, s.flakeOverGround, dk); // by day over the air: the computed lit ground (0.51) sits under the air (0.70), so the air is the base
            return new Color(Mathf.Min(1.5f, Mathf.Max(c.r, a.r)), Mathf.Min(1.5f, Mathf.Max(c.g, a.g)), Mathf.Min(1.5f, Mathf.Max(c.b, a.b)), 1f);
        }
        public static float AirLuma => RenderSettings.fogColor.r * 0.2126f + RenderSettings.fogColor.g * 0.7152f + RenderSettings.fogColor.b * 0.0722f;
        public static SnowStreaks.Look SkyLook(SnowIntensitySettings s, float dk)
        {
            return new SnowStreaks.Look {
                Sky = s.skyAlpha, SkyShade = 1f, SkyColor = FlakeColour(s, dk),
                Hard = Mathf.Lerp(s.hardDayNight.y, s.hardDayNight.x, dk), LitK = s.litK, LitMax = s.litMax, NearFade = s.nearFadeM };
        }

        void Blow(SnowIntensitySettings s, Camera cam, Vector3 dir, float gWind, float dt, float countMul, SnowStreaks.Look look)
        {
            var data = rig.Snow.Field != null ? rig.Snow.Field.Data : null;
            if (!blow)
            {
                blow = SnowStreaks.Make(transform, "Ground-blown snow (snow ladder)", 20000, s.sheetLife, s.sheetSize, s.sheetAlpha, Vector3.one, s.streakStretchHigh, s.streakMaxScreen.y, dot);
                var sh = blow.Ps.shape; sh.enabled = false; var vel = blow.Ps.velocityOverLifetime; vel.enabled = false; blow.Ps.Play();
            }
            blow.R.velocityScale = s.streakStretchHigh; blow.Light(true, s.gain, s.forward, s.colour, look);
            if (data == null || (Sheet <= 0f && Lift <= 0f)) { sheetAcc = liftAcc = 0f; return; }
            sheetAcc += s.sheetRate * Sheet * countMul * dt; liftAcc += s.liftRate * Lift * countMul * dt;
            int nS = (int)sheetAcc, nL = (int)liftAcc; sheetAcc -= nS; liftAcc -= nL;
            nS = Mathf.Min(nS, 600); nL = Mathf.Min(nL, 600);
            var c = new Color(0.95f, 0.97f, 1f); // the streak colour: the light (night) or the air (day) does the rest
            var cp = cam.transform.position; var drift = dir * (gWind * s.blowCarry);
            var centre = cp - drift * 1.2f; // set upwind by their drift, so the view is full
            Emit(s, data, centre, dir, drift, gWind, nS, false, c, cp);
            Emit(s, data, centre, dir, drift, gWind, nL, true, c, cp);
        }

        void Emit(SnowIntensitySettings s, GE.Survival.Core.GroundData data, Vector3 centre, Vector3 dir, Vector3 drift, float gWind, int n, bool lift, Color c, Vector3 cp)
        {
            int tries = n * 3;
            for (int k = 0; k < tries && n > 0; k++)
            {
                var rnd = Random.insideUnitCircle * s.blowRadiusM; float x = centre.x + rnd.x, z = centre.z + rnd.y;
                data.Nearest(x, z, out int i, out int j); if (!data.InRange(i, j)) continue;
                if (data.LooseAt(i, j) < s.looseMinM) continue;                // no blow off ice, a melted pit, bare or packed ground
                float y = data.SurfaceAt(i, j);
                float crest = 0f;
                {
                    data.Nearest(x + dir.x * 1.5f, z + dir.z * 1.5f, out int i2, out int j2);
                    if (data.InRange(i2, j2)) crest = Mathf.Clamp01((y - data.SurfaceAt(i2, j2)) / Mathf.Max(1e-3f, s.crestDropM));
                }
                if (lift && crest < 1f && Random.value > 0.3f + 0.7f * crest) continue; // lifted snow comes mostly off crests and edges
                var p = new Vector3(x, y, z);
                if ((p - cp).sqrMagnitude < s.roofCheckM * s.roofCheckM && Physics.Raycast(p + Vector3.up * 0.3f, Vector3.up, s.roofRayM, ~0, QueryTriggerInteraction.Ignore)) continue; // under a roof
                n--;
                var ep = new ParticleSystem.EmitParams { applyShapeToPosition = false };
                if (!lift)
                {
                    ep.position = p + Vector3.up * Random.Range(0.02f, 0.25f);
                    ep.velocity = drift * Random.Range(0.7f, 1.1f) + Vector3.up * Random.Range(-0.05f, 0.15f);
                    ep.startSize = Random.Range(s.sheetSize.x, s.sheetSize.y); ep.startLifetime = Random.Range(s.sheetLife.x, s.sheetLife.y);
                    ep.startColor = new Color(c.r, c.g, c.b, s.sheetAlpha);
                }
                else
                {
                    ep.position = p + Vector3.up * Random.Range(0.1f, 0.5f);
                    ep.velocity = drift * Random.Range(0.8f, 1.15f) + Vector3.up * (gWind * Random.Range(s.liftRise.x, s.liftRise.y) * (0.5f + crest));
                    ep.startSize = Random.Range(s.liftSize.x, s.liftSize.y); ep.startLifetime = Random.Range(s.liftLife.x, s.liftLife.y);
                    ep.startColor = new Color(c.r, c.g, c.b, s.liftAlpha);
                }
                blow.Ps.Emit(ep, 1);
            }
        }

        void Quiet()
        {
            foreach (var x in new[] { streaks, near, soft }) if (x) { var em = x.Ps.emission; em.rateOverTime = 0f; }
            if (flakesR && hid) flakesR.enabled = true; hid = false; // L decides the scene's flakes itself
        }
        void OnDisable() { Quiet(); }
        void OnDestroy() { if (dot) Destroy(dot); }
    }
}
