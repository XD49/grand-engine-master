using GE.Survival.One;
using GE.Survival.Weather;
using UnityEngine;

namespace GE.Survival.WeatherLook
{
    // SNOW-LADDER (the Lead 12-13): one 0..1 intensity from the snowfall and the wind (Value) drives the falling snow together:
    //  (a) the scene's falling flakes (SnowRig's system, its look and motion kept) rise in count; wind streaks fade in on top from
    //      streaksFrom and grow far more than linear; (b) the streaks travel with the wind (near-horizontal in a blizzard) and
    //      (e) stretch with their speed; (c) a near layer of bigger fast flakes crosses the view from nearFrom; (d) gusts pulse the
    //      counts, the speed and the angle over seconds; (f) with no weather sim live, the view distance follows the intensity.
    //  (g) Ground-blown snow follows the WIND alone: low sheets sliding over loose snow, then snow lifted into the air off drift
    //      crests and edges, streaming toward where the drift wind blows. Look only: it moves no snow (the drift sim does that).
    //  (h) No wind sound exists yet: Value is the hook.
    // Runs after DayLook (6000, which greys the flakes by day); edits neither SnowRig nor OneRig.
    [DefaultExecutionOrder(6100)]
    public sealed class SnowIntensity : MonoBehaviour
    {
        public SnowIntensitySettings Settings;
        // stills tools: hold the snowfall at this (cm/h), -1 = the weather's own
        public static float ForceFallCmH = -1f;
        // the cost table's switches
        public bool FlakesOn = true, StreaksOn = true, NearOn = true, BlowOn = true, FogOn = true;
        public float Value { get; private set; }
        public float Raw { get; private set; }
        public float Sheet { get; private set; }
        public float Lift { get; private set; }
        public float Gust { get; private set; }
        public int AliveFlakes => flakes ? flakes.particleCount : 0;
        public int AliveStreaks => streaks ? streaks.particleCount : 0;
        public int AliveNear => near ? near.particleCount : 0;
        public int AliveBlow => blow ? blow.particleCount : 0;
        public int Alive => AliveFlakes + AliveStreaks + AliveNear + AliveBlow;
        public float FogEnd { get; private set; }

        OneRig rig; DayLook day; ParticleSystem flakes, streaks, near, blow; ParticleSystemRenderer flakesR, streaksR, nearR, blowR;
        Material puffMat; Texture2D puffTex; bool started; float sheetAcc, liftAcc;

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
        // jump to the weather's intensity now (stills)
        public void Snap() { Value = Raw; }

        void LateUpdate()
        {
            if (!rig) rig = GetComponent<OneRig>(); if (!day) day = GetComponent<DayLook>();
            var s = Settings; if (!s || !rig || !rig.Snow || rig.Snow.Weather == null || rig.Valley == null || !rig.Valley.Ready) return;
            var cam = rig.Valley.Camera ? rig.Valley.Camera.Cam : null; if (!cam) return;
            var w = rig.Snow.Weather; float dt = Time.deltaTime, t = Time.time;
            float fall = ForceFallCmH >= 0f ? ForceFallCmH : w.FallCmPerHour, wind = w.WindMs;
            Raw = IntensityOf(s, fall, wind);
            Value = !started ? Raw : Mathf.Lerp(Value, Raw, s.easeS > 0f ? 1f - Mathf.Exp(-dt / s.easeS) : 1f); started = true;
            float v = Value;

            // (d) gusts: a slow pulse, sharpened, scaled by the intensity
            float gn = Mathf.PerlinNoise(t / Mathf.Max(0.2f, s.gustPeriodS), 0.17f) * 2f - 1f; gn = Mathf.Sign(gn) * Mathf.Pow(Mathf.Abs(gn), 0.7f);
            Gust = gn * v; float countMul = 1f + s.gustCount * Gust, speedMul = 1f + s.gustSpeed * Gust;
            float yaw = s.gustYawDeg * v * (Mathf.PerlinNoise(t / Mathf.Max(0.2f, s.gustPeriodS) * 0.7f, 3.1f) * 2f - 1f);
            var tw = rig.Snow.WindToward; var dir = Quaternion.Euler(0f, yaw, 0f) * new Vector3(tw.x, 0f, tw.y);
            float gWind = wind * speedMul; var wind3 = dir * (gWind * s.carry);

            // (a) the scene's flakes: only the count (their look, box and motion stay SnowRig's)
            if (!flakes) foreach (var ps in rig.Snow.GetComponentsInChildren<ParticleSystem>(true)) if (ps.name == "Falling snow") { flakes = ps; flakesR = ps.GetComponent<ParticleSystemRenderer>(); break; }
            if (!flakes || !flakesR || !flakesR.sharedMaterial) return;
            if (FlakesOn) { var m = flakes.main; if (m.maxParticles < s.flakesCap) m.maxParticles = s.flakesCap; var em = flakes.emission; em.rateOverTime = w.Flakes > 0f || fall > 0f ? Mathf.Lerp(s.flakesLow, s.flakesHigh, v) * countMul : 0f; }
            var col = flakes.main.startColor.color; // DayLook has greyed it by day

            // (a, b, e) wind streaks on top
            if (!streaks) streaks = Make("Wind streaks (snow ladder)", 60000, flakesR.sharedMaterial, out streaksR);
            float sk = StreaksOn ? Mathf.Pow(Mathf.InverseLerp(s.streaksFrom, 1f, v), s.streaksPow) * (s.streaksFrom >= 1f ? 0f : 1f) : 0f;
            {
                var em = streaks.emission; em.rateOverTime = s.streaksHigh * sk * countMul;
                var m = streaks.main; m.startLifetime = new ParticleSystem.MinMaxCurve(s.streakLife.x, s.streakLife.y);
                m.startSize = new ParticleSystem.MinMaxCurve(s.streakSize.x, s.streakSize.y); m.startColor = new Color(col.r, col.g, col.b, s.streakAlpha);
                var sh = streaks.shape; sh.scale = s.streakBox;
                streaks.transform.position = cam.transform.position + Vector3.up * 1.5f - wind3 * 0.8f;
                var vel = streaks.velocityOverLifetime;
                vel.x = new ParticleSystem.MinMaxCurve(wind3.x * 0.85f - 0.6f, wind3.x * 1.15f + 0.6f); vel.z = new ParticleSystem.MinMaxCurve(wind3.z * 0.85f - 0.6f, wind3.z * 1.15f + 0.6f);
                vel.y = new ParticleSystem.MinMaxCurve(-s.fallMs.y, gWind > 4f ? 0.4f : -s.fallMs.x * 0.5f);
                streaksR.velocityScale = s.streakStretch; streaksR.maxParticleSize = s.streakMaxScreen;
            }

            // (c) the near layer
            if (!near) near = Make("Near flakes (snow ladder)", 4000, flakesR.sharedMaterial, out nearR);
            float nk = NearOn ? Mathf.Pow(Mathf.InverseLerp(s.nearFrom, 1f, v), 1.5f) * (s.nearFrom >= 1f ? 0f : 1f) : 0f;
            {
                var em = near.emission; em.rateOverTime = s.nearHigh * nk * countMul;
                var m = near.main; m.startLifetime = new ParticleSystem.MinMaxCurve(0.5f, 0.9f);
                m.startSize = new ParticleSystem.MinMaxCurve(s.nearSize.x, s.nearSize.y); m.startColor = new Color(col.r, col.g, col.b, Mathf.Min(1f, s.streakAlpha + 0.15f));
                var sh = near.shape; sh.scale = s.nearBox;
                var nv = wind3 * s.nearSpeed; var fw = cam.transform.forward; fw.y = 0f; fw = fw.sqrMagnitude > 1e-4f ? fw.normalized : Vector3.forward;
                near.transform.position = cam.transform.position + fw * s.nearAhead - nv * 0.35f;
                near.transform.rotation = Quaternion.LookRotation(fw);
                var vel = near.velocityOverLifetime;
                vel.x = new ParticleSystem.MinMaxCurve(nv.x * 0.85f - 0.8f, nv.x * 1.15f + 0.8f); vel.z = new ParticleSystem.MinMaxCurve(nv.z * 0.85f - 0.8f, nv.z * 1.15f + 0.8f);
                vel.y = new ParticleSystem.MinMaxCurve(-2.2f, 0.6f);
                nearR.velocityScale = s.streakStretch * 0.6f; nearR.maxParticleSize = s.nearMaxScreen;
            }

            // (g) ground-blown snow, the wind alone
            Sheet = BlowOn ? Mathf.InverseLerp(s.blowFromMs, s.sheetFullMs, gWind) : 0f;
            Lift = BlowOn ? Mathf.InverseLerp(s.liftFromMs, s.liftFullMs, gWind) : 0f;
            Blow(s, cam, dir, gWind, dt, countMul, col);

            // (f) the view distance from the intensity, while no sim drives the scene
            if (FogOn && WeatherSim.Live == null)
            {
                float d = day ? day.Day : Mathf.Clamp01(rig.Clock != null ? rig.Clock.Light : 0f);
                float camD = Vector3.Distance(cam.transform.position, rig.Valley.Player.transform.position);
                float nEnd = Sample(s.nightFogM, v), dEnd = camD + Sample(s.daySightM, v);
                FogEnd = Mathf.Lerp(nEnd, dEnd, d); float st = Mathf.Lerp(FogEnd * s.fogStartShare, Mathf.Lerp(s.dayFogStartM.x, s.dayFogStartM.y, v), d);
                RenderSettings.fogStartDistance = Mathf.Min(st, FogEnd - 1f); RenderSettings.fogEndDistance = FogEnd;
                cam.farClipPlane = Mathf.Max(FogEnd + 5f, 30f);
            }
            else FogEnd = RenderSettings.fogEndDistance;
        }

        void Blow(SnowIntensitySettings s, Camera cam, Vector3 dir, float gWind, float dt, float countMul, Color flakeCol)
        {
            var data = rig.Snow.Field != null ? rig.Snow.Field.Data : null;
            if (!blow) { blow = Make("Ground-blown snow (snow ladder)", 6000, null, out blowR); MakePuff(); blowR.sharedMaterial = puffMat; }
            if (data == null || (Sheet <= 0f && Lift <= 0f)) { sheetAcc = liftAcc = 0f; return; }
            sheetAcc += s.sheetRate * Sheet * countMul * dt; liftAcc += s.liftRate * Lift * countMul * dt;
            int nS = (int)sheetAcc, nL = (int)liftAcc; sheetAcc -= nS; liftAcc -= nL;
            nS = Mathf.Min(nS, 300); nL = Mathf.Min(nL, 300);
            float dk = day ? day.Day : 0f;
            // puffs read brighter than the air: by day near white over the white ground, at night a pale haze of the air
            var air = RenderSettings.fogColor; var c = Color.Lerp(new Color(Mathf.Min(1f, air.r * 1.6f + 0.05f), Mathf.Min(1f, air.g * 1.6f + 0.05f), Mathf.Min(1f, air.b * 1.6f + 0.05f)), new Color(0.97f, 0.98f, 1f), dk);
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
                ep.rotation = Random.Range(0f, 360f);
                blow.Emit(ep, 1);
            }
        }

        ParticleSystem Make(string name, int cap, Material mat, out ParticleSystemRenderer r)
        {
            var g = new GameObject(name); g.transform.SetParent(transform, false);
            var ps = g.AddComponent<ParticleSystem>(); ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var m = ps.main; m.loop = true; m.playOnAwake = false; m.simulationSpace = ParticleSystemSimulationSpace.World; m.startSpeed = 0f; m.maxParticles = cap;
            var em = ps.emission; em.rateOverTime = 0f;
            var sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Box;
            r = g.GetComponent<ParticleSystemRenderer>(); r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false;
            if (mat)
            {
                var vel = ps.velocityOverLifetime; vel.enabled = true; vel.space = ParticleSystemSimulationSpace.World;
                r.renderMode = ParticleSystemRenderMode.Stretch; r.lengthScale = 1f; r.sharedMaterial = mat;
            }
            else
            {
                sh.enabled = false;
                // a puff grows and fades in and out over its life; a slow wobble so sheets do not slide as rigid cards
                var sz = ps.sizeOverLifetime; sz.enabled = true; sz.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 0.6f, 1f, 2.2f));
                var cl = ps.colorOverLifetime; cl.enabled = true; var gr = new Gradient();
                gr.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) }, new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.25f), new GradientAlphaKey(0.8f, 0.6f), new GradientAlphaKey(0f, 1f) });
                cl.color = gr;
                var nz = ps.noise; nz.enabled = true; nz.strength = 0.5f; nz.frequency = 0.4f; nz.quality = ParticleSystemNoiseQuality.Low; nz.scrollSpeed = 0.3f;
                r.renderMode = ParticleSystemRenderMode.Billboard; r.maxParticleSize = 0.6f;
            }
            ps.Play();
            return ps;
        }

        void MakePuff()
        {
            const int n = 32; puffTex = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            for (int y = 0; y < n; y++) for (int x = 0; x < n; x++)
            {
                float dx = (x + 0.5f) / n * 2f - 1f, dy = (y + 0.5f) / n * 2f - 1f, d = Mathf.Sqrt(dx * dx + dy * dy);
                float a = Mathf.Clamp01(1f - d); a = a * a * (0.75f + 0.25f * Mathf.PerlinNoise(x * 0.31f, y * 0.31f));
                puffTex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
            puffTex.Apply();
            puffMat = new Material(flakesR.sharedMaterial) { name = "Ground-blown snow (snow ladder)" };
            puffMat.SetTexture("_BaseMap", puffTex); puffMat.mainTexture = puffTex;
        }

        void OnDestroy() { if (puffMat) Destroy(puffMat); if (puffTex) Destroy(puffTex); }
    }
}
