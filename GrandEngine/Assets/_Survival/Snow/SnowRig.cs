using System.Collections.Generic;
using GE.Survival.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace GE.Survival.Snow
{
    // The S0-SNOW scene root, next to a SurvivalValley. It keeps the snow layer live (drift, tracks, the fire's melt, the shovel), runs
    // the weather and shows the one cold number. Everything it makes hangs under it; nothing is static, so Play twice is the same.
    // Keys: 1 calm, 2 snowfall, 3 blizzard; [ and ] turn the wind 45 deg; T time x1 / x10 / x60; Q (hold) shovel;
    // F light the fire in front of you (moves it); R fresh snow; H hide the help.
    [DefaultExecutionOrder(100)] // after the valley's look, so the weather's fog wins
    public sealed class SnowRig : MonoBehaviour, IEnvSource
    {
        [SerializeField] SnowTestSettings settings;
        [SerializeField] SurvivalValley valley;
#if UNITY_EDITOR
        public void EditorSet(SnowTestSettings s, SurvivalValley v) { settings = s; valley = v; } // the scene maker only
#endif
        public SnowTestSettings Settings => settings;
        public SurvivalValley Valley => valley;
        // TERRAIN-1b: the ground's owner; the scene's SurvivalValley unless UseHost gave another (TerrainOne)
        IGroundHost host;
        [SerializeField] MonoBehaviour hostRef; // a scene's host (TerrainOne), set by its scene maker
#if UNITY_EDITOR
        public void EditorSetHost(MonoBehaviour h, SnowTestSettings s) { hostRef = h; settings = s; }
#endif
        public IGroundHost Host => host ?? (hostRef as IGroundHost) ?? (valley ? valley : null);
        public void UseHost(IGroundHost h) { host = h; }
        // TERRAIN-1b: a rig added at run time (no scene maker): its settings and its ground's owner, before its Start
        public void Setup(SnowTestSettings s, IGroundHost h) { settings = s; host = h; }
        public SnowField Field { get; private set; }
        public WeatherState Weather { get; private set; }
        public Felt.Reading Now { get; private set; }
        public float Trend { get; private set; }            // deg per real s, smoothed
        public Vector3 FirePos { get; private set; }
        public bool FireLit { get; private set; }
        public float BurnSeconds { get; private set; }      // game seconds
        public float GameSeconds { get; private set; }
        public float LastStepMs { get; private set; }
        public float WorstStepMs { get; private set; }
        // S0-SNOW-MERGE: with drift.sliceBudgetMs > 0 a step is spread over frames; these are the drift's ms in ONE frame
        public float FrameDriftMs { get; private set; }
        public float WorstFrameDriftMs { get; private set; }
        public int StepsDone { get; private set; }
        public int Footprints { get; private set; }
        public BoxCollider WallCollider { get; private set; }
        public bool InputOn = true;                           // the play check turns the keys off
        public bool OwnTracks = true;                         // S0-SNOW-MERGE: Survival_One leaves the footprints to Move's packing
        public bool OwnWall = true;                           // S0-SNOW-MERGE: Survival_One has no test wall unless asked
        public bool OwnFire = true;                           // S0-FIRE stage 2: Survival_Fire's fires are the fire rules' own, not this test fire
        // S0-FIRE stage 2: more heat at a chest point (deg C felt), from fires this rig does not own; "feels like" adds it
        public System.Func<Vector3, float> ExtraHeat;
        // S0-SNOW-MERGE last stage: Survival_One's day and night clock moves the air by this much (deg C, added to the weather's air;
        // "feels like" reads it) and adds a line to the info text
        public float AirOffsetC; public string ExtraInfo = "";
        // FIRE2-GATE (opt-in): false = the top-right box shows only ExtraInfo (the clock), the weather/snow/load rows are debug; true = as before
        public bool InfoRowsShown = true;
        public float AirC => Weather.AirC + AirOffsetC;
        // the keys change these copies, not the asset; an Inspector edit of the asset still comes through
        public float TimeScale, WindDeg; float seenTime = float.NaN, seenWind = float.NaN;

        GroundData bound; Transform root, fireGo; Light fireLight; ParticleSystem flakes; ParticleSystem.EmissionModule flakeEm;
        ParticleSystem.VelocityOverLifetimeModule flakeVel; Material flakeMat; Texture2D flakeTex;
        Text big, signs, info, help; Canvas hud; float stepAcc, walked, scoopAt, smoothFelt = float.NaN; int foot; Vector3 lastPos;
        readonly TimeAverage avgFelt = new TimeAverage(3f), avgOpen = new TimeAverage(3f), avgHere = new TimeAverage(3f); int shownFelt = int.MinValue;
        public float ShownFeltC => smoothFelt; public float ShownOpenMs => avgOpen.Value; public float ShownHereMs => avgHere.Value; // the HUD's averages (SNOW-UI-1)
        public string HudBig => big ? big.text : ""; public string HudSigns => signs ? signs.text : ""; public string HudInfo => info ? info.text : "";

        // WEATHER-WORLD-1, the living wind: WindDeg is the HOME direction (the land's; drifts, banks and all that is laid follow it, and it is what is saved).
        // LiveOffset (deg added at a place) and LiveStrength (x the wind) are set by WorldWeather only while the world stands and is played; null = as before,
        // so whatever is laid at a start still reads the home direction. WindToward is the one live value: at the player; WindTowardAt: at any place
        public System.Func<Vector3, float> LiveOffset; public System.Func<float> LiveStrength; public float LiveShare { get; private set; } = 1f; // LiveShare: what the wind's strength was multiplied with last
        public float WindHeard = 1f; // x the wind that is heard here (WEATHER-WORLD-1: less among trees); LoopSfx reads it
        public Vector2 HomeToward => WeatherState.Toward(WindDeg);
        public float LiveDeg => LiveOffset == null || Host == null || !Host.Player ? WindDeg : Mathf.Repeat(WindDeg + LiveOffset(Host.Player.transform.position), 360f);
        public Vector2 WindToward => LiveOffset == null ? HomeToward : WeatherState.Toward(LiveDeg);
        public Vector2 WindTowardAt(Vector3 at) => LiveOffset == null ? HomeToward : WeatherState.Toward(WindDeg + LiveOffset(at));
        // S0-SNOW-MERGE: Survival_One's rig owns the keys and writes its own help line here
        public bool HelpReady => help;
        // LIFE-BAR-1: the key-hint line's bottom, in screen px above the screen's bottom (its own 14 canvas px when 0); grows upward
        public void LiftHelp(float px) { if (!help || !hud) return; float s = Mathf.Max(0.01f, hud.scaleFactor); help.rectTransform.anchoredPosition = new Vector2(16f, px > 0f ? px / s : 14f); }
        public void SetHelp(string text) { if (help) help.text = text; }
        public bool HelpShown { get => help && help.enabled; set { if (help) help.enabled = value; } }

        void Start()
        {
            if (!settings || Host == null) { Debug.LogError("SnowRig: needs its settings and the valley"); enabled = false; return; }
            root = new GameObject("Snow").transform; root.SetParent(transform, false);
            Weather = new WeatherState(settings.weather, settings.weather.start);
            TimeScale = seenTime = settings.timeScale; WindDeg = seenWind = settings.weather.windTowardDeg;
            MakeFlakes(); MakeHud();
        }

        void OnEnable() { WalkerEnv.Add(this); }
        void OnDisable() { WalkerEnv.Remove(this); }
        void OnDestroy()
        {
            if (flakeMat) Destroy(flakeMat); if (flakeTex) Destroy(flakeTex);
        }

        // (re)bind to the valley's ground: fresh snow from the generator, the wall, the fire
        void Bind()
        {
            bound = Host.Ground;
            bound.ClearEdits();
            Field?.Detach(); Coarse?.Detach();
            if (shiftsFrom != null) shiftsFrom.WindowMoved -= OnWindowMoved;
            shiftsFrom = Host; shiftsFrom.WindowMoved += OnWindowMoved;
            Field = new SnowField(bound, settings.drift.cellsPerDrift, settings.drift.windowRadius);
            Field.SetFocus(Host.Player.transform.position);
            var vs = settings.valley; Coarse = vs != null && vs.on && !Field.WholeGrid ? new ValleyDrift(Field, vs.cell) { Calm = vs.calm, CalmFlatDeg = vs.calmFlatDeg, CalmSteepDeg = vs.calmSteepDeg } : null;
            Field.BandM = Coarse != null ? vs.bandM : 0f;
            if (OwnWall) PlaceWall();
            var s = Host.StartPoint;
            if (OwnFire) PlaceFire(new Vector3(s.x + 4f, 0f, s.z + 6f)); else { FireLit = false; if (fireGo) fireGo.gameObject.SetActive(false); }
            lastPos = Host.Player.transform.position; walked = 0f; Footprints = 0; GameSeconds = 0f;
            Field.WriteAll(0.001f);
        }
        // TERRAIN-1b: the window moved (ONE-WORLD-1 1b: nothing in the world moves; the field and the coarse drift follow the
        // ground's own Shifted). Counted for the gates.
        IGroundHost shiftsFrom;
        public int WorldShifts { get; private set; }
        void OnWindowMoved() => WorldShifts++;
        public ValleyDrift Coarse { get; private set; } // WORLD-DRIFT SEAM: the coarse drift outside the window (null = off)
        public void SetWeatherNow(WeatherKind k) => Weather.Force(settings.weather, k);
        // START-1 (director 12-14: "can we have similar weather for the starter area we have?"): on the window host the weather
        // starts as Night1's mild starter day (NightSettings.mild, copied: snowfall kind, 2 m/s wind, 0.2 cm/h). While the kind
        // is snowfall those numbers hold; 7 / 9 (calm, blizzard) give that weather's own
        public const float MildWindMs = 2f, MildFallCmH = 0.2f;
        bool mildSet;
        void StarterMild()
        {
            if (!(Host is IWindowSave) || Weather == null) return;
            if (!mildSet) { mildSet = true; SetWeatherNow(WeatherKind.Snowfall); }
            if (Weather.Kind == WeatherKind.Snowfall) { Weather.WindAdd = MildWindMs - settings.weather.Get(WeatherKind.Snowfall).windMs; Weather.FallSet = MildFallCmH; }
            else { Weather.WindAdd = 0f; Weather.FallSet = -1f; }
        }
        public void ResetWorst() { WorstStepMs = 0f; WorstFrameDriftMs = 0f; }
        public void FreshSnow() { if (Host.Ready) Bind(); }

        void Update()
        {
            if (Host == null || !Host.Ready || Host.Ground == null) return;
            if (bound != Host.Ground) Bind();
            float rdt = Time.deltaTime;
            if (InputOn) Keys(rdt);
            if (settings.timeScale != seenTime) TimeScale = seenTime = settings.timeScale;
            if (settings.weather.windTowardDeg != seenWind) WindDeg = seenWind = settings.weather.windTowardDeg;
            Weather.Update(settings.weather, rdt);
            StarterMild(); LiveShare = LiveStrength == null ? 1f : Mathf.Max(0.05f, LiveStrength()); if (LiveStrength != null) Weather.WindMs *= LiveShare;
            float gdt = rdt * TimeScale; GameSeconds += gdt;

            // the drift, a few steps a second
            FrameDriftMs = 0f;
            stepAcc += rdt; float interval = 1f / Mathf.Max(1f, settings.drift.stepsPerSecond);
            if (settings.drift.sliceBudgetMs > 0f) SlicedDrift(gdt, interval);
            else if (stepAcc >= interval) { StepSnow(stepAcc * TimeScale); stepAcc = 0f; }

            if (OwnTracks) Tracks();
            // S0-SNOW-MERGE: the drift window follows the player; far snow catches up slowly (the layer is written directly)
            Field.SetFocus(Host.Player.transform.position);
            Host.Chunks.MaxRebuildsPerFrame = settings.drift.chunksPerFrame; Host.Chunks.Focus = Host.Player.transform.position;
            if (!Field.WholeGrid)
            {
                sw.Restart(); Field.CatchUpSome(settings.drift.catchUpCellsPerFrame, settings.drift.writeStep);
                if (Coarse != null) Coarse.Tick(ValleyDrift.Params(settings.drift, settings.valley), gdt, GateRun.Deterministic ? float.MaxValue : settings.valley.budgetMs, settings.valley.maxPassGameS, HomeToward, Weather.WindMs, settings.valley.minPassGameS);
                FrameDriftMs += (float)sw.Elapsed.TotalMilliseconds; WorstFrameDriftMs = Mathf.Max(WorstFrameDriftMs, FrameDriftMs);
            }

            // the number at the player's chest
            var p = Host.Player.transform.position;
            // ENV-ALL: the player's reading is the one WalkerEnv fed it (the same rule as every walker); read it here only if not fed
            if (nowFrame < Time.frameCount - 1 || !Host.Player.isActiveAndEnabled) Now = ReadingAt(p);
            // SNOW-UI-1: the HUD shows a few seconds' average, not the raw number every frame
            float now = Time.unscaledTime; avgFelt.Window = avgOpen.Window = avgHere.Window = settings.hud.averageSeconds;
            float prev = float.IsNaN(smoothFelt) ? Now.FeltC : smoothFelt;
            smoothFelt = avgFelt.Add(now, Now.FeltC, rdt); avgOpen.Add(now, Now.OpenWindMs, rdt); avgHere.Add(now, Now.WindMs, rdt);
            if (rdt > 0f) Trend = Mathf.Lerp(Trend, (smoothFelt - prev) / rdt, 1f - Mathf.Exp(-rdt / 0.8f));
            Hud();
        }

        // one drift step of `gameDt` seconds, plus the fire's melt over the same time
        public void StepSnow(float gameDt)
        {
            if (gameDt <= 0f || Field == null) return;
            float t0 = Time.realtimeSinceStartup;
            Field.Step(settings.drift, settings.tracks, gameDt, HomeToward, Weather.WindMs, Weather.FallCmPerHour / 100f / 3600f, settings.drift.writeStep);
            if (FireLit)
            {
                BurnSeconds += gameDt; float r = Felt.MeltRadius(settings.fire, BurnSeconds);
                Field.Melt(FirePos.x, FirePos.z, r, settings.fire.meltPerMinute / 60f * gameDt);
                Field.WriteAround(FirePos.x, FirePos.z, r);
            }
            LastStepMs = (Time.realtimeSinceStartup - t0) * 1000f; WorstStepMs = Mathf.Max(WorstStepMs, LastStepMs); StepsDone++;
            FrameDriftMs = LastStepMs; WorstFrameDriftMs = Mathf.Max(WorstFrameDriftMs, LastStepMs);
        }

        // S0-SNOW-MERGE: one drift step spread over frames, at most sliceBudgetMs of it a frame. A new step starts once the last is
        // done and the interval has passed; it covers all the game time since the last one began (a dropped step's time included).
        float gameAcc, stepMsAcc; readonly System.Diagnostics.Stopwatch sw = new System.Diagnostics.Stopwatch();
        void SlicedDrift(float gdt, float interval)
        {
            gameAcc += gdt;
            if (!Field.Stepping && stepAcc >= interval)
            {
                float g = gameAcc + Field.TakeAbortedDt(); gameAcc = 0f; stepAcc = 0f; stepMsAcc = 0f;
                if (g > 0f) Field.BeginStep(settings.drift, g, HomeToward, Weather.WindMs, Weather.FallCmPerHour / 100f / 3600f, settings.drift.writeStep);
            }
            if (!Field.Stepping) return;
            sw.Restart(); double budget = GateRun.Deterministic ? double.MaxValue : settings.drift.sliceBudgetMs; bool done = false;
            while (!done && sw.Elapsed.TotalMilliseconds < budget) done = Field.WorkStep(2);
            float ms = (float)sw.Elapsed.TotalMilliseconds;
            if (done) ms += FireMelt(Field.StepDt);
            FrameDriftMs = ms; WorstFrameDriftMs = Mathf.Max(WorstFrameDriftMs, ms); stepMsAcc += ms;
            if (done) { LastStepMs = stepMsAcc; WorstStepMs = Mathf.Max(WorstStepMs, LastStepMs); StepsDone++; }
        }
        float FireMelt(float gameDt)
        {
            if (!FireLit) return 0f;
            float t0 = Time.realtimeSinceStartup;
            BurnSeconds += gameDt; float r = Felt.MeltRadius(settings.fire, BurnSeconds);
            Field.Melt(FirePos.x, FirePos.z, r, settings.fire.meltPerMinute / 60f * gameDt);
            return (Time.realtimeSinceStartup - t0) * 1000f;
        }

        // ---- feet ----
        void Tracks()
        {
            var w = Host.Player; var p = w.transform.position; var d = p - lastPos; d.y = 0f; lastPos = p;
            if (d.magnitude > 3f) return; // a teleport
            walked += d.magnitude;
            var t = settings.tracks;
            if (walked < t.strideM || d.sqrMagnitude < 1e-8f) return;
            walked -= t.strideM; foot ^= 1;
            var right = Vector3.Cross(Vector3.up, d.normalized);
            var at = p + right * (foot == 0 ? t.sideM : -t.sideM);
            Footprint(at);
        }
        public void Footprint(Vector3 at)
        {
            if (Field.Press(settings.tracks, at.x, at.z) > 0f) Footprints++;
            Field.WriteAround(at.x, at.z, settings.tracks.radiusM);
        }

        // ---- the shovel: clear where you stand, heap it to your right ----
        public void Scoop()
        {
            var w = Host.Player.transform; var s = settings.shovel;
            float vol = Field.Scoop(w.position.x, w.position.z, s.radius, s.scoopShare);
            var pile = w.position + w.right * s.pileDistance;
            Field.Pile(pile.x, pile.z, s.pileRadius, vol);
            Field.WriteAround(w.position.x, w.position.z, s.radius); Field.WriteAround(pile.x, pile.z, s.pileRadius);
        }

        // ---- the fire ----
        public void PlaceFire(Vector3 at)
        {
            if (!fireGo) MakeFire();
            at.y = bound.GroundHeight(at.x, at.z);
            FirePos = at; FireLit = true; BurnSeconds = 0f; fireGo.position = at;
        }
        void MakeFire()
        {
            fireGo = new GameObject("Fire").transform; fireGo.SetParent(root, false);
            for (int k = 0; k < 3; k++)
            {
                var log = GameObject.CreatePrimitive(PrimitiveType.Cylinder); log.name = "Log"; Destroy(log.GetComponent<Collider>());
                log.transform.SetParent(fireGo, false); log.transform.localScale = new Vector3(0.12f, 0.45f, 0.12f);
                log.transform.localRotation = Quaternion.Euler(70f, k * 120f, 0f); log.transform.localPosition = new Vector3(0f, 0.18f, 0f);
                if (settings.propMaterial) log.GetComponent<Renderer>().sharedMaterial = settings.propMaterial;
            }
            fireLight = new GameObject("Fire light").AddComponent<Light>(); fireLight.transform.SetParent(fireGo, false);
            fireLight.transform.localPosition = new Vector3(0f, 0.6f, 0f); fireLight.type = LightType.Point; fireLight.range = 9f;
            fireLight.color = new Color(1f, 0.93f, 0.85f); fireLight.shadows = LightShadows.None;
        }

        // ---- the test wall, across the wind, up the valley from the start ----
        void PlaceWall()
        {
            var w = settings.wall; var s = Host.StartPoint;
            var c = new Vector3(s.x, 0f, s.z + w.ahead); float yaw = WindDeg;
            var rot = Quaternion.Euler(0f, yaw, 0f); float lo = float.MaxValue, top = bound.GroundHeight(c.x, c.z) + w.height;
            for (float t = -0.5f; t <= 0.5f; t += 0.1f) { var q = c + rot * new Vector3(t * w.length, 0f, 0f); lo = Mathf.Min(lo, bound.GroundHeight(q.x, q.z)); }
            lo -= 0.3f;
            var wall = WallCollider ? WallCollider.gameObject : GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.name = "Test wall"; wall.transform.SetParent(root, false);
            wall.transform.SetPositionAndRotation(new Vector3(c.x, (lo + top) * 0.5f, c.z), rot);
            wall.transform.localScale = new Vector3(w.length, top - lo, w.thickness);
            if (settings.propMaterial) wall.GetComponent<Renderer>().sharedMaterial = settings.propMaterial;
            WallCollider = wall.GetComponent<BoxCollider>();
            Field.SetWall(c, yaw, w.length, w.thickness, top);
        }

        // ---- the cold ----
        public Felt.Reading ReadingAt(Vector3 feet) => ReadingAt(feet, 1f);
        // `tall` = the body's height / 1.8 m: a short body's shelter rays and chest sit lower (its own wind profile, same rule)
        public Felt.Reading ReadingAt(Vector3 feet, float tall) => Felt.At(settings.felt, AirC, Weather.WindMs, feet.y, ShelterAt(feet, tall), HeatAt(feet + Vector3.up * (1.2f * tall)), ColdFloorY);
        // CAP-A: the host's cold floor (the river net's start ground), else NaN = the settings' floorY
        public float ColdFloorY => Host is IColdFloor c ? c.ColdFloorY : float.NaN;

        // ENV-ALL: what the air, the wind and the heat are at any walker on this valley's ground (IEnvSource)
        int nowFrame = -10;
        public void Read(Walker w, Vector3 feet, ref EnvReading e)
        {
            if (Weather == null || bound == null || Host == null || !ReferenceEquals(w.Ground, bound)) return;
            float tall = w.Settings != null && w.Settings.height > 0.1f ? w.Settings.height / 1.8f : 1f;
            var r = ReadingAt(feet, tall);
            if (w.Settings != null && w.Wet > 0f) { r.WetC = w.Wet * w.Settings.wetChillC; r.FeltC -= r.WetC; } // ICE-WET-1
            if (ClothesC != 0f && w == Host.Player) { r.ClothesC = ClothesC; r.FeltC += ClothesC; } // FROZEN-1
            e.Fed = true; e.WetC = r.WetC; e.Wind = WindTowardAt(feet) * r.WindMs; e.WindMs = r.WindMs; e.OpenWindMs = r.OpenWindMs; e.Shelter = r.Shelter;
            e.AirC = r.AirC; e.ChillC = r.ChillC; e.HeatC = r.HeatC; e.FeltC = r.FeltC;
            if (w == Host.Player) { Now = r; nowFrame = Time.frameCount; }
        }

        // 0..1: how much of the wind is blocked upwind of a body standing here (rays against the ground and the wall)
        // FIRESHELTER: the one-point form is the FIRE's (its only caller): rays at campfire height, so a knee-high wall shelters it.
        public float ShelterAt(Vector3 fireGround) => FireShelterAt(fireGround);
        public float FireShelterAt(Vector3 fireGround) => WithStand(fireGround, Rays(settings.felt, bound, fireGround, WindTowardAt(fireGround), settings.felt.fireRayLowM, settings.felt.fireRayHighM, WallCollider, ExtraWalls, ExtraShare));
        // WEATHER-WORLD-1: the same rays against the home wind, whatever the live wind does (the fire's words count with it)
        public float FireShelterHomeAt(Vector3 fireGround) => WithStand(fireGround, Rays(settings.felt, bound, fireGround, HomeToward, settings.felt.fireRayLowM, settings.felt.fireRayHighM, WallCollider, ExtraWalls, ExtraShare));
        // a body: rays at its knee and chest (x tall = its height / 1.8 m), as the felt cold has always read them
        public float ShelterAt(Vector3 feet, float tall) => WithStand(feet, Rays(settings.felt, bound, feet, WindTowardAt(feet), settings.felt.bodyRayLowM * tall, settings.felt.bodyRayHighM * tall, WallCollider, ExtraWalls, ExtraShare));
        // LAND-12K-1: the shelter a stand of trees gives at a place (0..1; null = none). The better of it and the rays counts; the cold's and the fire's own rules are as they were
        public System.Func<Vector3, float> StandShelter;
        float WithStand(Vector3 at, float rays) => StandShelter == null ? rays : Mathf.Max(rays, Mathf.Clamp01(StandShelter(at)));
        // LEAN-TO 1 (Coder 4, the Lead's OK 12-13): more walls the shelter rays meet (a built lean-to's back wall); the owner adds
        // and removes its own colliders
        public readonly List<Collider> ExtraWalls = new List<Collider>();
        // the share of the wind each extra wall stops (0..1; missing = 1): a porous wall (a lattice with some snow on it) shelters less
        public readonly Dictionary<Collider, float> ExtraShare = new Dictionary<Collider, float>();

        // the shelter rule (pure; tested): a fan of rays upwind at two heights; a ray that meets the ground (snow) or the wall
        // close by shelters more; the high ray counts fully, the low one 0.6
        public static float Rays(FeltSettings f, GroundData g, Vector3 at, Vector2 windToward, float lowH, float highH, Collider wall) => Rays(f, g, at, windToward, lowH, highH, wall, null, null);
        public static float Rays(FeltSettings f, GroundData g, Vector3 at, Vector2 windToward, float lowH, float highH, Collider wall, List<Collider> extra, Dictionary<Collider, float> share)
        {
            if (g == null) return 0f;
            var back = new Vector3(-windToward.x, 0f, -windToward.y); float sum = 0f; int n = Mathf.Max(1, f.rays);
            for (int r = 0; r < n; r++)
            {
                float a = n == 1 ? 0f : Mathf.Lerp(-f.raySpreadDeg, f.raySpreadDeg, r / (float)(n - 1));
                var dir = Quaternion.Euler(0f, a, 0f) * back;
                float best = 0f;
                for (int hi = 0; hi < 2; hi++)
                {
                    var o = at + Vector3.up * (hi == 0 ? lowH : highH); float hit = -1f;
                    for (float d = 0.5f; d <= f.rayReach; d += 0.5f)
                    {
                        var q = o + dir * d; if (!g.Contains(q.x, q.z)) break;
                        if (g.SurfaceHeight(q.x, q.z) > q.y) { hit = d; break; }
                    }
                    if (wall && wall.Raycast(new Ray(o, dir), out var rh, f.rayReach) && (hit < 0f || rh.distance < hit)) hit = rh.distance;
                    float hw = hi == 1 ? 1f : 0.6f;
                    if (hit >= 0f) best = Mathf.Max(best, Mathf.Sqrt(Mathf.Max(0f, 1f - hit / f.rayReach)) * hw);
                    // LEAN-TO 1: an extra wall counts at its share (the first one the ray meets, if nearer than the ground or the wall)
                    if (extra != null)
                    {
                        float near = hit >= 0f ? hit : float.MaxValue, sv = 0f;
                        foreach (var x in extra) if (x && x.enabled && x.Raycast(new Ray(o, dir), out var rx, f.rayReach) && rx.distance < near) { near = rx.distance; sv = share != null && share.TryGetValue(x, out var w) ? Mathf.Clamp01(w) : 1f; }
                        if (sv > 0f) best = Mathf.Max(best, Mathf.Sqrt(Mathf.Max(0f, 1f - near / f.rayReach)) * hw * sv);
                    }
                }
                sum += best;
            }
            return Mathf.Clamp01(sum / n);
        }

        public float HeatAt(Vector3 chest)
        {
            float extra = ExtraHeat != null ? ExtraHeat(chest) : 0f;
            return extra + OwnHeatAt(chest);
        }
        float OwnHeatAt(Vector3 chest)
        {
            if (!FireLit) return 0f;
            var src = FirePos + Vector3.up * 0.5f; float d = Vector3.Distance(src, chest);
            float h = Felt.FireHeat(settings.fire, d); if (h <= 0f) return 0f;
            bool blocked = false; var dir = (chest - src).normalized;
            for (float s = 0.5f; s < d; s += 0.4f) { var q = src + dir * s; if (bound.SurfaceHeight(q.x, q.z) > q.y + 0.05f) { blocked = true; break; } }
            if (!blocked && WallCollider && WallCollider.Raycast(new Ray(src, dir), out _, d)) blocked = true;
            return blocked ? h * settings.fire.blockedShare : h;
        }

        // ---- keys ----
        void Keys(float rdt)
        {
            var kb = Keyboard.current; if (kb == null) return;
            // KEYS-1 (Survival_Terrain1b): on the window host the dig tools own 1-5, so the weather is 7 / 8 / 9 there
            bool win = Host is IWindowSave;
            if ((win ? kb.digit7Key : kb.digit1Key).wasPressedThisFrame) Weather.Set(settings.weather, WeatherKind.Calm);
            if ((win ? kb.digit8Key : kb.digit2Key).wasPressedThisFrame) Weather.Set(settings.weather, WeatherKind.Snowfall);
            if ((win ? kb.digit9Key : kb.digit3Key).wasPressedThisFrame) Weather.Set(settings.weather, WeatherKind.Blizzard);
            if (kb.leftBracketKey.wasPressedThisFrame) WindDeg = Mathf.Repeat(WindDeg - 45f, 360f);
            if (kb.rightBracketKey.wasPressedThisFrame) WindDeg = Mathf.Repeat(WindDeg + 45f, 360f);
            if (kb.tKey.wasPressedThisFrame) TimeScale = TimeScale < 5f ? 10f : TimeScale < 30f ? 60f : 1f;
            if (kb.rKey.wasPressedThisFrame) FreshSnow();
            if (kb.hKey.wasPressedThisFrame && help) { help.enabled = !help.enabled; ViewOptions.HelpShown = help.enabled; }
            if (kb.fKey.wasPressedThisFrame) { var w = Host.Player.transform; PlaceFire(w.position + w.forward * 1.8f); }
            if (kb.qKey.isPressed) { scoopAt -= rdt; if (scoopAt <= 0f) { Scoop(); scoopAt = settings.shovel.scoopSeconds; } } else scoopAt = 0f;
        }

        // ---- falling snow (the old game's flakes, by value), the weather's fog ----
        void MakeFlakes()
        {
            var g = new GameObject("Falling snow"); g.transform.SetParent(root, false);
            flakes = g.AddComponent<ParticleSystem>(); flakes.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = flakes.main; main.loop = true; main.playOnAwake = false; main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.startLifetime = 6f; main.startSpeed = 0f; main.maxParticles = 8000;
            main.startSize = new ParticleSystem.MinMaxCurve(0.07f, 0.14f); main.startColor = new Color(0.92f, 0.94f, 1f, 0.85f);
            flakeEm = flakes.emission; var sh = flakes.shape; sh.shapeType = ParticleSystemShapeType.Box; sh.scale = new Vector3(40f, 1f, 40f);
            flakeVel = flakes.velocityOverLifetime; flakeVel.enabled = true; flakeVel.space = ParticleSystemSimulationSpace.World;
            var r = g.GetComponent<ParticleSystemRenderer>(); r.renderMode = ParticleSystemRenderMode.Stretch; r.velocityScale = 0.05f; r.lengthScale = 1f;
            flakeTex = new Texture2D(16, 16, TextureFormat.RGBA32, false);
            for (int y = 0; y < 16; y++) for (int x = 0; x < 16; x++) { float d = new Vector2(x - 7.5f, y - 7.5f).magnitude / 7.5f; flakeTex.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(1f - d * d))); }
            flakeTex.Apply();
            flakeMat = settings.flakeMaterial ? new Material(settings.flakeMaterial) : new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit"));
            flakeMat.SetTexture("_BaseMap", flakeTex); flakeMat.mainTexture = flakeTex; r.sharedMaterial = flakeMat;
            flakes.Play();
        }

        void LateUpdate() { using (pLate.Auto()) LateBody(); }
        static readonly Unity.Profiling.ProfilerMarker pLate = new("GE.SnowRig.Late");
        void LateBody()
        {
            if (Weather == null || Host == null || !Host.Ready) return;
            // SCALE-1: a fog distance picked on a key (Survival_Terrain1b's F8) wins over the weather's
            var fog = GE.Survival.Core.ViewOptions.FogEndM > 0f ? new Vector2(GE.Survival.Core.ViewOptions.FogStartM >= 0f ? GE.Survival.Core.ViewOptions.FogStartM : GE.Survival.Core.ViewOptions.FogEndM * 0.15f, GE.Survival.Core.ViewOptions.FogEndM) : Weather.Fog;
            RenderSettings.fogStartDistance = fog.x; RenderSettings.fogEndDistance = Mathf.Max(fog.x + 1f, fog.y);
            var cam = Host.Camera ? Host.Camera.Cam : null;
            if (cam) cam.farClipPlane = Mathf.Max(RenderSettings.fogEndDistance + 5f, 30f, GE.Survival.Core.ViewOptions.FarClipMinM);
            if (hud && cam && hud.worldCamera != cam) hud.worldCamera = cam; // the HUD draws with the view camera (and into the stills)
            if (flakes)
            {
                var p = cam ? cam.transform.position : Host.Player.transform.position;
                var wind = WindToward * Weather.WindMs * 0.8f;
                flakes.transform.position = p + Vector3.up * 8f - new Vector3(wind.x, 0f, wind.y) * 2.5f;
                flakeEm.rateOverTime = Weather.Flakes * GE.Survival.Core.ViewOptions.FlakeMul; // SCALE-1: F9 off / light / the weather's
                flakeVel.x = new ParticleSystem.MinMaxCurve(wind.x - 0.4f, wind.x + 0.4f); flakeVel.z = new ParticleSystem.MinMaxCurve(wind.y - 0.4f, wind.y + 0.4f);
                flakeVel.y = new ParticleSystem.MinMaxCurve(-1.9f, -1.3f);
            }
            if (fireLight) fireLight.intensity = FireLit ? 2.2f + 0.35f * Mathf.PerlinNoise(Time.time * 6f, 0.3f) : 0f;
        }

        // ---- the screen: one number, its signs, the state ----
        void MakeHud()
        {
            hud = new GameObject("Snow HUD").AddComponent<Canvas>(); hud.transform.SetParent(root, false);
            hud.renderMode = RenderMode.ScreenSpaceCamera; hud.planeDistance = 0.5f; var cv = hud;
            var sc = cv.gameObject.AddComponent<CanvasScaler>(); sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; sc.referenceResolution = new Vector2(1280f, 720f);
            var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            big = Label(cv.transform, font, 40, TextAnchor.UpperCenter, new Vector2(0.5f, 1f), new Vector2(0f, -18f), new Vector2(600f, 60f)); big.supportRichText = true;
            signs = Label(cv.transform, font, 20, TextAnchor.UpperCenter, new Vector2(0.5f, 1f), new Vector2(0f, -70f), new Vector2(700f, 30f));
            info = Label(cv.transform, font, 16, TextAnchor.UpperRight, new Vector2(1f, 1f), new Vector2(-16f, -14f), new Vector2(520f, 84f)); // MOVE-LOAD: a third line, the move factors
            help = Label(cv.transform, font, 15, TextAnchor.LowerLeft, new Vector2(0f, 0f), new Vector2(16f, 14f), new Vector2(760f, 60f));
            help.text = Host is IWindowSave
                ? "WASD walk  Shift sprint  mouse look  |  7 calm  8 snowfall  9 blizzard  [ ] turn wind  T time x1/x10/x60\nQ shovel (hold)  F light the fire here  R fresh snow  H hide the help"
                : "WASD walk  Shift sprint  mouse look  |  1 calm  2 snowfall  3 blizzard  [ ] turn wind  T time x1/x10/x60\nQ shovel (hold)  F light the fire here  R fresh snow  H hide this";
        }
        Text Label(Transform parent, Font font, int size, TextAnchor anchor, Vector2 pivot, Vector2 pos, Vector2 box)
        {
            var go = new GameObject("Label"); go.transform.SetParent(parent, false);
            var t = go.AddComponent<Text>(); t.font = font; t.fontSize = size; t.alignment = anchor; t.color = new Color(0.94f, 0.95f, 0.97f);
            t.horizontalOverflow = HorizontalWrapMode.Overflow; t.verticalOverflow = VerticalWrapMode.Overflow;
            go.AddComponent<Shadow>().effectColor = new Color(0f, 0f, 0f, 0.6f);
            var rt = t.rectTransform; rt.anchorMin = rt.anchorMax = pivot; rt.pivot = pivot; rt.anchoredPosition = pos; rt.sizeDelta = box;
            return t;
        }
        static string Deg(float c) => (c < -0.5f ? "−" : "") + Mathf.Abs(Mathf.RoundToInt(c)) + "°";
        // PERF-1 (e): each line is rebuilt only when something it shows has changed (it allocated ~62 KB a frame). The keys are
        // conservative: a number shown rounded to whole units keys on floor(x * 2), which steps at every point where any
        // rounding could flip, so the text is always what the old code would have written this frame.
        (int, int, bool, int, int, bool, string, string) bigKey; (int, int, int, int) signsKey; (int, bool, int, int, string, float, int, int, string, bool) infoKey;
        bool hudBuilt; static int K2(float x) => Mathf.FloorToInt(x * 2f);
        // WIND-1 (Lead 12-18): the HUD line names the body's shelter in a wind (set by the camp's WindShelter; off = as before)
        public static bool ShelterWord;
        public static float ClothesC; // FROZEN-1: worn clothes, deg C on the player's feels-like (Camp/FrozenDead sets it)
        string Word(float openMs, float shelter) => !ShelterWord || openMs < settings.hud.calmMs ? null : shelter >= 0.5f ? "sheltered" : "in the wind";
        void Hud()
        {
            if (!big) return;
            // HUD-1 step 2: the one HUD draws the player's things; F3's rows and H's help still show
            bool old = !GE.Survival.Core.OldHud.Off;
            big.enabled = signs.enabled = info.enabled = old || InfoRowsShown && GE.Survival.Core.OldHud.Tests;
            help.enabled = old || GE.Survival.Core.OldHud.Help;
            hud.enabled = big.enabled || help.enabled;
            var r = Now; float tr = Trend, th = settings.felt.trendPerSecond; var hs = settings.hud;
            // SNOW-UI-1: the shown number is the few seconds' average, held against flicker at the half degree
            shownFelt = shownFelt == int.MinValue ? Mathf.RoundToInt(smoothFelt) : SnowHud.Hold(shownFelt, smoothFelt, hs.holdBand);
            var cam = Host.Camera ? Host.Camera.Cam : null; float view = cam ? cam.transform.eulerAngles.y : Host.Player.transform.eulerAngles.y;
            float open = avgOpen.Value, here = avgHere.Value; string from = hs.showWind ? SnowHud.From(LiveDeg, view) : null; // From returns literals
            var bk = (shownFelt, tr > th ? 1 : tr < -th ? -1 : 0, hs.showWind, open < hs.calmMs ? int.MinValue : K2(open), K2(here),
                      open - here >= Mathf.Max(hs.shelterShowMs, hs.shelterShowShare * open), from, Word(open, r.Shelter));
            if (!hudBuilt || !bk.Equals(bigKey))
            {
                bigKey = bk;
                string wind = hs.showWind ? "   <size=20>" + SnowHud.Wind(hs, open, here, from) + (bk.Item8 != null ? "  ·  " + bk.Item8 : "") + "</size>" : "";
                big.text = "feels like " + Deg(shownFelt) + (tr > th ? "  ↑" : tr < -th ? "  ↓" : "") + wind;
            }
            var sk = (r.ChillC > 1f ? K2(r.ChillC) : int.MinValue, r.HeatC > 0.5f ? K2(r.HeatC) : int.MinValue, r.WetC >= 0.5f ? K2(r.WetC) : int.MinValue, r.ClothesC > 0.5f ? K2(r.ClothesC) : int.MinValue);
            if (!hudBuilt || !sk.Equals(signsKey))
            {
                signsKey = sk;
                var s = new System.Text.StringBuilder();
                // ° is only ever a temperature now; the wind's way is said in words, and shelter shows as wind before -> after
                if (r.ChillC > 1f) s.Append("wind chill −").Append(Mathf.RoundToInt(r.ChillC)).Append("°   ");
                if (r.HeatC > 0.5f) s.Append("fire +").Append(Mathf.RoundToInt(r.HeatC)).Append("°   ");
                if (r.ClothesC > 0.5f) s.Append("clothes +").Append(Mathf.RoundToInt(r.ClothesC)).Append("°   "); // FROZEN-1
                if (r.WetC >= 0.5f) s.Append("wet −").Append(Mathf.RoundToInt(r.WetC)).Append("°   "); // ICE-WET-1: a plain hint
                signs.text = s.ToString();
            }
            var pl = Host.Player; float wms = Weather.WindMs;
            var ik = ((int)Weather.Kind, Mathf.Abs(Weather.WindAdd) < 0.05f, K2(wms) * 4 + (wms >= 8f ? 3 : wms >= 4f ? 2 : wms >= 1.5f ? 1 : 0), K2(r.AirC), ExtraInfo,
                      TimeScale, K2(pl.SnowHere * 100f), pl.CrustHere >= 0.01f ? K2(pl.CrustHere * 100f) : int.MinValue, pl.MoveNote, InfoRowsShown);
            if (!hudBuilt || !ik.Equals(infoKey))
            {
                infoKey = ik;
                if (!InfoRowsShown) info.text = ExtraInfo ?? "";
                else info.text = $"{WeatherLabel()}  air {Deg(r.AirC)}" + (string.IsNullOrEmpty(ExtraInfo) ? "" : "   " + ExtraInfo) + $"\ntime x{TimeScale:0}   snow here {pl.SnowHere * 100f:0} cm"
                    + (pl.CrustHere >= 0.01f ? $" on {pl.CrustHere * 100f:0} cm crust" : "")
                    + (string.IsNullOrEmpty(pl.MoveNote) ? "" : "\n" + pl.MoveNote); // MOVE-LOAD: why you are slow, its own line
            }
            hudBuilt = true;
        }

        // S0-FIRE JOB 3: the weather line tells the truth. A scene can add wind on top of the preset (Survival_Fire's rising wind),
        // so a "calm" preset with 6 m/s added is not called calm: the name follows the wind blowing now, and the wind is said in m/s.
        public string WeatherLabel()
        {
            var k = Weather.Kind; string name = k.ToString().ToLower();
            if (Mathf.Abs(Weather.WindAdd) < 0.05f) return name;
            float w = Weather.WindMs;
            if (k == WeatherKind.Calm || k == WeatherKind.Clear) name = w >= 8f ? "strong wind" : w >= 4f ? "windy" : w >= 1.5f ? "light wind" : name;
            return $"{name}, wind {w:0} m/s";
        }
    }
}
