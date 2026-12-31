using GE.Survival.One;
using GE.Survival.Terrain;
using UnityEngine;

namespace GE.Survival.Camp
{
    // FOG-DAY 2 (director 12-17). The day's sight in two parts:
    //   the NEAR FADE (from fogClearM (0: at the eye) a light low start, fogLowShare at fogLowM, so the body keeps a light fog; then a
    //   smooth curve: half at fogHalfM, 90 % at fogNinetyM, tailFog by fogKneeM): a veil drawn from
    //   the depth texture over the opaque scene (DayFogVeil);
    //   the TAIL: past the knee the veil holds tailFog (98 %): shapes you are not sure of, out to the tail end, where Unity's own
    //   linear fog (start the knee, end the tail end) takes the rest. The tail end drifts all the time between tailNearM and tailFarM:
    //   a slow noise field the wind carries over the player (banks arrive from windward).
    //   A LIFT, about liftsPerDay a game day for liftS: the tail runs out past the far land and the peaks show faintly (liftHaze).
    //   WEATHER pulls the whole curve in: the weather's own day sight (DayLook / the snow ladder) against weatherRefSightM; at
    //   weatherWorstSightM the curve is worstScale and there is no tail. NIGHT: the veil fades out with the night look (LookTest),
    //   whose own fog is unchanged. F8's Night1 step: plain 4-38 m, no veil.
    // Runs after the weather's day look (6000, 6100) and before the night look (6200), which blends from what this writes.
    [DefaultExecutionOrder(6150)]
    public sealed class DayFog : MonoBehaviour
    {
        public static float ForceDrift = -1f, ForceLift = -1f;   // gates: 0..1 (-1 = live)
        public float Drift { get; private set; }                  // 0 = the tail at tailNearM, 1 = at tailFarM
        public float Lift { get; private set; }
        public float Scale { get; private set; } = 1f;           // the weather's pull (1 = the set curve)
        public float TailShare { get; private set; } = 1f;       // 0 = no tail (the worst blizzard)
        public float TailEndM { get; private set; }
        public float NightW { get; private set; }
        public Vector4 Points { get; private set; }               // clear, half, ninety, knee, m (scaled)
        public float Cap { get; private set; }
        public bool On { get; private set; }
        public float LiftAtS { get; private set; } = -1f;         // this game day's lift start (clock seconds into the cycle)

        static readonly int idBareDay = Shader.PropertyToID("_GE_BareDay"), idVD = Shader.PropertyToID("_GE_VeilD"), idVV = Shader.PropertyToID("_GE_VeilV"),
            idVM = Shader.PropertyToID("_GE_VeilM"), idVC = Shader.PropertyToID("_GE_VeilC"), idVL = Shader.PropertyToID("_GE_VeilLow");
        FarLand far; TerrainOne T; OneRig one; Material mat; MeshRenderer mr; Vector2 windOff; int liftDay = int.MinValue, dayCount; float lastClockT = -1f;

        void LateUpdate()
        {
            if (!T) { T = FindAnyObjectByType<TerrainOne>(); one = FindAnyObjectByType<OneRig>(); }
            var s = T ? T.Settings : null;
            if (!T || !T.Ready || s == null || !s.dayFogOn || !T.DayFogSet || !RenderSettings.fog) { Veil(false); On = false; return; }
            if (T.FogStepNow != 0) { RenderSettings.fogMode = FogMode.Linear; RenderSettings.fogStartDistance = s.stepFogM.x; RenderSettings.fogEndDistance = Mathf.Max(s.stepFogM.x + 1f, s.stepFogM.y); Veil(false); On = false; return; } // F8: the plain step (Night1's 4-38 m unless set)
            On = true; float dt = Time.deltaTime;

            // the weather's pull: its own day sight (written this frame by the day look or the snow ladder)
            float sight = WeatherSight(s);
            float w = sight < 0f ? 1f : Mathf.Clamp01(Mathf.InverseLerp(s.weatherWorstSightM, s.weatherRefSightM, sight));
            Scale = Mathf.Lerp(s.worstScale, 1f, w); TailShare = w;

            // the drift: a slow noise field the wind moves over the player, plus its own slow change
            var wind = one && one.Snow ? one.Snow.WindToward * (one.Snow.Weather != null ? one.Snow.Weather.WindMs : 0f) : Vector2.zero;
            windOff += wind * dt;
            var p = one && one.Valley != null && one.Valley.Player ? one.Valley.Player.transform.position : Vector3.zero;
            float L = Mathf.Max(10f, s.tailDriftM), tt = Time.time / Mathf.Max(1f, s.tailDriftS);
            float n = Mathf.PerlinNoise((p.x - windOff.x) / L + 17.3f + tt * 0.37f, (p.z - windOff.y) / L + 5.1f + tt * 0.21f);
            n = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.3f, 0.7f, n)); // Perlin sits round 0.5: spread it over the range
            Drift = ForceDrift >= 0f ? Mathf.Clamp01(ForceDrift) : n;

            // the lift: one window a game day, at a time the day's number picks, by full day only
            Lift = ForceLift >= 0f ? Mathf.Clamp01(ForceLift) : LiftNow(s);

            NightW = FireScene.LookTest.I ? Mathf.Clamp01(FireScene.LookTest.I.Weight) : 0f;
            float k = Scale * (s.startSiteOn ? Mathf.Max(1f, s.siteSightMul) : 1f); // PULL-1 new site: a thin haze growing with distance, no close fog
            bool rows = Rows(s, dt, out var nf); if (rows) { k = nf.x / Mathf.Max(1f, s.fogKneeM); Lift *= 1f - Shut; }
            Points = new Vector4(s.fogClearM * k, s.fogHalfM * k, s.fogNinetyM * k, s.fogKneeM * k);
            LowM = Mathf.Max(Points.x + 0.1f, s.fogLowM * k); LowShare = Mathf.Clamp(s.fogLowShare, 0f, 0.45f);
            float tail = Mathf.Lerp(s.tailNearM, s.tailFarM, Drift) * k;
            tail = Mathf.Lerp(Points.w + 1f, tail, TailShare);                                     // no tail in the worst
            TailEndM = Mathf.Lerp(tail, Mathf.Max(tail, (T.Settings.farRadius + 500f) * 3f), Lift * Lift);
            if (rows) TailEndM = Mathf.Lerp(nf.y, Mathf.Max(nf.y, (T.Settings.farRadius + 500f) * 3f), Lift * Lift);
            Cap = Mathf.Lerp(s.tailFog, s.liftHaze, Lift);

            // Unity's own fog: the tail (from the knee to the tail end); toward the night, toward the near fade's linear match, so the
            // night look's blend starts from a sight like the veil's (no brighter gap at dusk)
            float st = Mathf.Lerp(Points.w, Points.x + (Points.y - Points.x) * 0.2f, NightW), en = Mathf.Lerp(TailEndM, Points.z * 1.08f, NightW);
            if (rows) { st = Mathf.Lerp(nf.x, st, Shut); en = Mathf.Lerp(TailEndM, en, Shut); } // an open day keeps its far haze into the dusk, as before; a shut one closes to the near fade's match
            else if (s.startSiteOn) { st = Mathf.Max(st, s.siteHazeM.x); en = Mathf.Max(en, s.siteHazeM.y); } // PULL-1: the far ridges tint toward the sky, layered by distance, never gone
            float shut = T.Settings.farRadius * s.farFogShut; en = Mathf.Min(en, shut); st = Mathf.Min(st, en * 0.6f); // FAR-1 (director 12-18): the haze closes before the far land's edge: nothing pops in
            RenderSettings.fogMode = FogMode.Linear; RenderSettings.fogStartDistance = st; RenderSettings.fogEndDistance = Mathf.Max(st + 1f, en);
            var cam = Camera.main; if (cam) cam.farClipPlane = Mathf.Max(cam.farClipPlane, RenderSettings.fogEndDistance + 5f);
            // the curve's slopes: the low start's own at fogLowM (no kink), the mean of the two sides' at half and ninety, flat at the knee
            float s0 = LowShare / Mathf.Max(0.01f, LowM - Points.x), s1 = (0.5f - LowShare) / Mathf.Max(0.01f, Points.y - LowM),
                  s2 = 0.4f / Mathf.Max(0.01f, Points.z - Points.y), s3 = (Cap - 0.9f) / Mathf.Max(0.01f, Points.w - Points.z);
            Slopes = new Vector3(Mathf.Min(s0, 3f * s1), 0.5f * (s1 + s2), Mathf.Min(0.5f * (s2 + s3), 3f * Mathf.Max(0f, s3)));
            Veil(true);
            // the far land: its own fog share falls with the lift, so the peaks show through the veil's liftHaze alone
            if (!far) far = FindAnyObjectByType<FarLand>();
            if (far) far.SetFogMax(Mathf.Lerp(Mathf.Lerp(T.Settings.shape.valley.farHazeMax, 1f, rows ? Shut : 0f), 0f, Lift));
        }

        // LAND-12K-1: on the 12 km land the biome he stands in and the weather give the near and far distance (Tables/biome_fog.csv), and the start site's own multiple is not used.
        // A change of biome or weather comes over a few seconds. A heavier snowfall than the start's still pulls it in; a blizzard has its own row
        public float Shut { get; private set; } // 1 = a shut-in day (near under 75 m), 0 = an open one
        Vector2 rowNow; float rowNext; Vector2 rowWant; TerrainGen rowGen; bool rowOk;
        bool Rows(TerrainSettings s, float dt, out Vector2 nf)
        {
            nf = rowNow; var v = T.Gen?.Valley; if (v == null || v.Tiers == null || !one || !one.Snow || one.Snow.Weather == null) { Shut = 0f; rowGen = null; return false; }
            var kind = one.Snow.Weather.Kind; bool fresh = rowGen != T.Gen; if (fresh) { rowGen = T.Gen; rowNext = 0f; rowOk = false; }
            if (Time.time >= rowNext) { rowNext = Time.time + 0.25f; var w = T.WorldPos(T.Player.transform.position); if (BiomeFog.Of(LandBiome.At(v, w.x, w.z), (int)kind, out var got)) { rowWant = got; if (!rowOk) rowNow = got; rowOk = true; } }
            if (!rowOk) { Shut = 0f; return false; }
            var to = rowWant * (kind == GE.Survival.Snow.WeatherKind.Blizzard ? 1f : Scale); float e = 1f - Mathf.Exp(-dt / 3f); rowNow = new Vector2(Mathf.Lerp(rowNow.x, to.x, e), Mathf.Lerp(rowNow.y, to.y, e)); nf = rowNow;
            Shut = Mathf.Clamp01(Mathf.InverseLerp(150f, 75f, nf.x)); return true;
        }

        float WeatherSight(TerrainSettings s)
        {
            var dl = one ? one.GetComponent<WeatherLook.DayLook>() : null;
            if (dl && dl.isActiveAndEnabled && dl.SightM >= 0f) return dl.SightM;
            var si = one ? one.GetComponent<WeatherLook.SnowIntensity>() : null;
            if (si && si.isActiveAndEnabled && si.Settings) return WeatherLook.SnowIntensity.Sample(si.Settings.daySightM, si.FogValue >= 0f ? si.FogValue : si.Value);
            return -1f;
        }

        float LiftNow(TerrainSettings s)
        {
            if (one == null || one.Clock == null || s.liftsPerDay <= 0f || s.liftS <= 0f) return 0f;
            var c = one.Clock; float cyc = DayClock.CycleS(c.S), day = DayClock.DayS(c.S);
            float ct = Mathf.Repeat(c.T, cyc); if (lastClockT >= 0f && ct < lastClockT - cyc * 0.5f) dayCount++; lastClockT = ct; // a new day: the clock rolled over
            int dayN = dayCount;
            if (dayN != liftDay)
            {
                liftDay = dayN; var r = new System.Random(dayN * 7919 + (T ? T.Seed : 0));
                LiftAtS = r.NextDouble() < Mathf.Clamp01(s.liftsPerDay) ? Mathf.Lerp(0.2f, 0.75f, (float)r.NextDouble()) * day : -1f;
            }
            if (LiftAtS < 0f) return 0f;
            float t = Mathf.Repeat(c.T, cyc) - LiftAtS, ramp = Mathf.Clamp(s.liftRampS, 0.1f, s.liftS * 0.5f);
            if (t < 0f || t > s.liftS) return 0f;
            return Mathf.SmoothStep(0f, 1f, Mathf.Min(t / ramp, (s.liftS - t) / ramp));
        }

        void Veil(bool on)
        {
            var cam = Camera.main;
            Shader.SetGlobalFloat(idBareDay, on && T && T.Settings ? T.Settings.bareDayShare * (1f - NightW) : 0f);
            Shader.SetGlobalVector(idVC, on && cam ? new Vector4(RenderSettings.fogColor.r, RenderSettings.fogColor.g, RenderSettings.fogColor.b, 1f - NightW) : Vector4.zero); // DAY-VEIL: particles (GE/ParticleVeil)
            if (!on || !cam) { if (mr) mr.enabled = false; if (far && T && T.Settings) far.SetFogMax(T.Settings.shape.valley.farHazeMax); return; }
            if (!mr)
            {
                var sh = Shader.Find("GE/DayFogVeil"); if (!sh) { Debug.LogError("FOG: GE/DayFogVeil shader missing"); enabled = false; return; }
                mat = new Material(sh) { name = "day fog veil" };
                var go = new GameObject("day fog veil"); go.layer = cam.gameObject.layer;
                var mf = go.AddComponent<MeshFilter>(); var m = new Mesh { name = "day fog veil" };
                m.vertices = new[] { new Vector3(-1f, -1f, 0f), new Vector3(-1f, 1f, 0f), new Vector3(1f, 1f, 0f), new Vector3(1f, -1f, 0f) };
                m.triangles = new[] { 0, 1, 2, 0, 2, 3 }; m.bounds = new Bounds(Vector3.zero, Vector3.one * 1e6f); mf.sharedMesh = m;
                mr = go.AddComponent<MeshRenderer>(); mr.sharedMaterial = mat; mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; mr.receiveShadows = false;
            }
            if (mr.transform.parent != cam.transform) { mr.transform.SetParent(cam.transform, false); mr.transform.localPosition = Vector3.forward; }
            mr.enabled = true;
            var fc = RenderSettings.fogColor; mat.SetVector("_VeilCol", new Vector4(fc.r, fc.g, fc.b, 1f - NightW));
            mat.SetVector("_VeilD", new Vector4(LowM, Points.y, Points.z, Points.w)); mat.SetFloat("_VeilCap", Cap);
            Shader.SetGlobalVector(idVL, T.Settings.startSiteOn ? new Vector4(T.Gen.Height(T.ZeroSite.x, T.ZeroSite.z) + T.Settings.siteFogFloorM, Mathf.Max(1f, T.Settings.siteFogThinM), 1f, T.Settings.siteRidgeVeil) : Vector4.zero); /* GE/BoxSteam pales with height as the land does */ mat.SetVector("_VeilH", T.Settings.startSiteOn ? new Vector4(T.Gen.Height(T.ZeroSite.x, T.ZeroSite.z) + T.Settings.siteFogFloorM, Mathf.Max(1f, T.Settings.siteFogThinM), 1f, T.Settings.siteSkyVeil) : Vector4.zero); mat.SetFloat("_VeilRidge", T.Settings.startSiteOn ? T.Settings.siteRidgeVeil : 0f); // PULL-1: the low fog (new site only)
            mat.SetVector("_VeilV", new Vector4(LowShare, Cap, Points.x, 0f)); mat.SetVector("_VeilM", new Vector4(Slopes.x, Slopes.y, Slopes.z, 0f));
            Shader.SetGlobalVector(idVD, new Vector4(LowM, Points.y, Points.z, Points.w)); Shader.SetGlobalVector(idVV, new Vector4(LowShare, Cap, Points.x, 0f));
            Shader.SetGlobalVector(idVM, new Vector4(Slopes.x, Slopes.y, Slopes.z, 0f));
        }

        // the fog share at a distance as drawn (the veil, then Unity's linear fog), for the gate
        public float ShareAt(float d)
        {
            float v = Mathf.Min(VeilShare(d), Cap) * (1f - NightW);
            float st = RenderSettings.fogStartDistance, en = RenderSettings.fogEndDistance, b = Mathf.Clamp01((d - st) / Mathf.Max(0.01f, en - st));
            return 1f - (1f - v) * (1f - b);
        }
        public float LowM { get; private set; }
        public float LowShare { get; private set; }
        public Vector3 Slopes { get; private set; }
        static float H(float d, float xa, float xb, float va, float vb, float ma, float mb) // as the shader's
        {
            float h = Mathf.Max(0.01f, xb - xa), t = Mathf.Clamp01((d - xa) / h), t2 = t * t, t3 = t2 * t;
            return (2 * t3 - 3 * t2 + 1) * va + (t3 - 2 * t2 + t) * h * ma + (-2 * t3 + 3 * t2) * vb + (t3 - t2) * h * mb;
        }
        float VeilShare(float d)
        {
            var D = Points;
            if (d <= D.x) return 0f;
            if (d <= LowM) return LowShare * (d - D.x) / Mathf.Max(0.01f, LowM - D.x);
            if (d <= D.y) return H(d, LowM, D.y, LowShare, 0.5f, Slopes.x, Slopes.y);
            if (d <= D.z) return H(d, D.y, D.z, 0.5f, 0.9f, Slopes.y, Slopes.z);
            if (d <= D.w) return H(d, D.z, D.w, 0.9f, Cap, Slopes.z, 0f);
            return Cap;
        }
        void OnDisable() { Shader.SetGlobalFloat(idBareDay, 0f); Shader.SetGlobalVector(idVC, Vector4.zero); }
        void OnDestroy() { if (mat) Destroy(mat); if (mr) Destroy(mr.gameObject); }
    }
}
