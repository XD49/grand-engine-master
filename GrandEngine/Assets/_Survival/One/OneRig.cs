using GE.Survival.Core;
using GE.Survival.Dig2;
using GE.Survival.Move;
using GE.Survival.Snow;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace GE.Survival.One
{
    // S0-SNOW-MERGE step 1: the scene Survival_One. One fixed valley, ONE ground grid with one snow layer, and the three tested
    // rigs on it at once: Move (the walk, the body, packing and the footprints), Dig (shovel, pick, raise, level - on the grid
    // itself) and Snow (weather, snowfall, the drift in a window round the player, the fire, the feels-like HUD).
    // This rig adds no rules. It only switches the three rigs into their one-scene modes and owns the keys:
    //   WASD + mouse, Shift run (the walker)     1-4 dig tools, G sizes, T level mode, B brush, E stake, mouse (Dig)
    //   5 calm  6 snowfall  7 blizzard           [ ] turn the wind 45 deg        Y time x1 / x10 / x60
    //   F light the fire in front of you         R start over (a fresh valley)   H hide the help
    //   N clock +3 min  Shift+N to the next dusk/dawn  P pause the clock
    // The last stage: a 30-minute day and night (DayClock): white day -> dark night light, the air cooling into the night and
    // feeding "feels like" (display only).
    [DefaultExecutionOrder(5000)] // after the valley's look and the snow's fog each frame: the day light goes on top
    public sealed class OneRig : MonoBehaviour
    {
        [SerializeField] SurvivalValley valley;
        [Tooltip("TERRAIN-1b: any other ground host (TerrainOne's window) when there is no fixed valley")] [SerializeField] MonoBehaviour hostRef;
        [SerializeField] MoveRig move;
        [SerializeField] Dig2Rig dig;
        [SerializeField] SnowRig snow;
        [SerializeField] OneDaySettings day;
        public void EditorSet(SurvivalValley v, MoveRig m, Dig2Rig d, SnowRig s, OneDaySettings ds) { valley = v; move = m; dig = d; snow = s; day = ds; } // the scene maker only
        // TERRAIN-1b: the same on any other ground host (TerrainOne's window); the scene maker only
        public void EditorSetHost(MonoBehaviour h, MoveRig m, Dig2Rig d, SnowRig s, OneDaySettings ds) { valley = null; hostRef = h; move = m; dig = d; snow = s; day = ds; }
        public OneDaySettings DaySettings => day;
        public DayClock Clock { get; private set; }
        public static System.Func<bool> RestartHook; // ONE-WORLD-1 (Lead 12-25): the sleeper world loads its scene again on Alt+R and answers true; null or false = this rig's own start-over, as before
        public static bool PKeyTaken; // PAUSE-1: the Camp's play pause owns P in a human play

        // TERRAIN-1b: the ground host the rigs stand on: the one fixed valley, or another host (the window that follows the player)
        public IGroundHost Valley => valley ? valley : (hostRef ? hostRef as IGroundHost : null);
        // the fixed valley only (its settings, input, rebuild); null on any other host
        public SurvivalValley FixedValley => valley;
        // the host's own object (its components: the look, the prints)
        public Component HostObject => valley ? (Component)valley : hostRef;
        public MoveRig Move => move;
        public Dig2Rig Dig => dig;
        public SnowRig Snow => snow;
        [System.NonSerialized] public float AirShiftC;
        [System.NonSerialized] public string PhaseWord; // FREE-DAY-1: the clock label's word (NightScene: "day" / "dusk" / "night"); null = day/night by the clock
        bool sunKept; Quaternion keptSun; // HARD-1: a scene's colder (or warmer) air on top of the clock's, deg C (Night1)
        public bool InputOn = true;      // the play check turns the keys off
        public bool ShowHelp = true;
        [Tooltip("NIGHT-1 play (Lead 12-13): the weather keys (5-8) and the wind keys ([ ]) need Alt held, so 5 only picks the axe")] public bool DebugKeysNeedAlt;
        public bool OwnFireKey = true;   // S0-FIRE stage 2: Survival_Fire's rig takes F
        public bool Ready => Valley != null && Valley.Ready && move && move.Ready && dig && dig.Ready && snow && snow.Field != null;

        public const string Help =
            "WASD walk  Shift run  mouse look   |   1 shovel  2 pick  3 raise  4 level  (click = swing; T stake / first hit, E stake, B big brush, G sizes)\n" +
            "5 calm  6 snowfall  7 blizzard  8 clear   [ ] turn the wind   Y time x1/x10/x60   F fire here   R start over   H hide this\n" +
            "N clock +3 min   Shift+N to the next dusk / dawn   P pause the clock   F5 save  F9 load (debug)";
        bool helpSet; float[] times = { 1f, 10f, 60f };

        void Awake()
        {
            // the one-scene modes (also saved in the scene; set here so no rig ever starts in its old mode)
            if (move) move.OneScene = true;
            if (dig) { dig.OneGrid = true; dig.ShowHelp = false; }
            if (snow) { snow.InputOn = false; snow.OwnTracks = false; snow.OwnWall = false; }
            if (day) Clock = new DayClock(day.clock);
        }

        void Update()
        {
            var h = Valley; if (h == null || !h.Ready) return;
            if (!helpSet && snow && snow.HelpReady) { snow.SetHelp(Help); snow.HelpShown = ShowHelp; helpSet = true; }
            if (InputOn) Keys();
            Tick(Time.deltaTime);
        }

        // ---- the day and night ----
        // the clock runs at the snow's time scale (Y); the air it gives replaces the calm weather's air, the weather's own chill on top
        void Tick(float rdt)
        {
            if (Clock == null || !snow || snow.Weather == null) return;
            Clock.S = day.clock;
            float t0 = Clock.T; Clock.Advance(rdt * snow.TimeScale); float cyc = DayClock.CycleS(Clock.S);
            GE.Survival.Core.SnowSoot.Tick(Valley.Player.transform.position, Mathf.Repeat(Clock.T - t0, cyc) / cyc, snow.Weather.Kind == GE.Survival.Snow.WeatherKind.Blizzard); // SOOT-1: new snow covers it by the game's own days
            snow.AirOffsetC = DayClock.Offset(snow.Settings.weather.calm.airC, Clock.Air, snow.Weather.NightSwing) + AirShiftC;
            snow.ExtraInfo = $"{Clock.Face} {(PhaseWord ?? (Clock.Night ? "night" : "day"))}{(Clock.Paused ? "  (clock paused)" : "")}" + (Time.unscaledTime < sayUntil ? "   " + LastSay : "");
        }

        SurvivalLook look;
        void LateUpdate()
        {
            var h = Valley; if (Clock == null || h == null || !h.Ready) return;
            if (!look) look = HostObject.GetComponentInChildren<SurvivalLook>();
            if (!look || look.Settings == null) return;
            ApplyLight(Clock.Light, snow ? snow.Weather.ClearSky : 0f);
        }

        // the washed-out rows (all weathers but CLEAR): the dusk row (the trunk's night) blended to the white day row by daylight;
        // CLEAR's own look (ClearLook: blue sky, moving sun, orange first and last light, stars) blended over it by the weather's clear share
        public void ApplyLight(float daylight, float clear = 0f)
        {
            var dl = day.look; float d = Mathf.Clamp01(daylight), n = 1f - d;
            float dark = Mathf.Lerp(1f, dl.nightDarken, n);
            var air = Color.Lerp(dl.nightAir * dark, dl.dayAir, d); air.a = 1f;
            var amb = Color.Lerp(dl.nightAir * dl.nightAmbient * dark, dl.dayAir * dl.dayAmbient, d);
            var sunCol = Color.Lerp(dl.nightSunColor, dl.daySunColor, d); float sunI = Mathf.Lerp(dl.nightSun * dark, dl.daySun, d);
            float shadow = Mathf.Lerp(dl.nightShadow, dl.dayShadow, d);
            // the valley look's sun, taken once: Move's review light (on from the start) turns the look's sun with the camera, so
            // reading it each frame made the dusk shadows turn with the view (HARD-1 C11)
            if (!sunKept && look.Sun) { keptSun = look.Sun.transform.rotation; sunKept = true; }
            Quaternion sunRot = sunKept ? keptSun : Quaternion.identity;
            float c = Mathf.Clamp01(clear); Color fog = air;
            if (c > 0.001f)
            {
                var cl = ClearLook.At(day.clock, day.clear, Clock.T); LastClear = cl;
                fog = Color.Lerp(air, cl.Fog, c); amb = Color.Lerp(amb, cl.Ambient, c);
                sunCol = Color.Lerp(sunCol, cl.SunColor, c); sunI = Mathf.Lerp(sunI, cl.SunIntensity, c); shadow = Mathf.Lerp(shadow, 1f, c);
                sunRot = Quaternion.Slerp(sunRot, cl.SunRotation, c);
                if (!skyInst && day.clear.sky) skyInst = new Material(day.clear.sky) { name = "Clear sky (runtime)" };   // never write the asset
                var m = skyInst;
                if (m)
                {
                    m.SetColor("_Zenith", Color.Lerp(air, cl.Zenith, c)); m.SetColor("_Horizon", Color.Lerp(air, cl.Horizon, c)); m.SetColor("_Below", fog);
                    m.SetVector("_SunDir", cl.TowardSun); m.SetColor("_SunColor", cl.SunColor * Mathf.Clamp01(cl.SunIntensity) * c); m.SetFloat("_Stars", cl.Stars * c);
                    RenderSettings.skybox = m;
                    if (look.Cam) look.Cam.clearFlags = CameraClearFlags.Skybox;
                }
            }
            else if (look.Cam) { look.Cam.clearFlags = CameraClearFlags.SolidColor; RenderSettings.skybox = null; }
            ClearShadows(c);
            fog.a = 1f; RenderSettings.fogColor = fog; RenderSettings.ambientLight = amb;
            if (look.Cam) look.Cam.backgroundColor = fog;
            if (look.Sun) { look.Sun.color = sunCol; look.Sun.intensity = sunI; look.Sun.shadowStrength = shadow; look.Sun.transform.rotation = sunRot; }
            LastAir = fog; LitFrame = Time.frameCount;
        }
        public ClearLight LastClear { get; private set; }
        Material skyInst;
        void OnDestroy() { if (skyInst) Destroy(skyInst); RestoreShadows(); }
        void OnDisable() => RestoreShadows();

        // CLEAR only: cast shadows reach further (ClearLookSettings.shadowDistance) so the long low-sun shadows do not stop at the
        // pipeline's 50 m. The pipeline asset is shared, so its own values are kept and put back the moment CLEAR goes or the rig ends.
        UniversalRenderPipelineAsset urp; float baseShadowDist; Vector3 baseSplit; bool shadowsTaken;
        public float ShadowDistanceNow => urp ? urp.shadowDistance : QualitySettings.shadowDistance;
        void ClearShadows(float clear)
        {
            if (!shadowsTaken)
            {
                urp = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset; if (!urp) return;
                baseShadowDist = urp.shadowDistance; baseSplit = urp.cascade4Split; shadowsTaken = true;
            }
            if (!urp) return;
            float d = ClearLook.ShadowDistance(day.clear, baseShadowDist, clear);
            if (Mathf.Abs(urp.shadowDistance - d) > 0.05f) { urp.shadowDistance = d; urp.cascade4Split = ClearLook.Cascade4(baseSplit, baseShadowDist, d); }
        }
        void RestoreShadows()
        {
            if (!shadowsTaken || !urp) return;
            urp.shadowDistance = baseShadowDist; urp.cascade4Split = baseSplit; shadowsTaken = false;
        }
        public Color LastAir { get; private set; }
        public int LitFrame { get; private set; } = -1; // the frame ApplyLight last set the light whole (DAY-DIM-1 scales it once, never twice)
        public Light Sun => look ? look.Sun : null;


        void Keys()
        {
            var kb = Keyboard.current; if (kb == null || !snow || snow.Weather == null) return;
            var ws = snow.Settings.weather;
            GE.Survival.Core.ViewOptions.DebugKeysNeedAlt = DebugKeysNeedAlt; bool dbg = GE.Survival.Core.ViewOptions.DebugOk(kb);
            if (dbg && kb.digit5Key.wasPressedThisFrame) snow.Weather.Set(ws, WeatherKind.Calm);
            if (dbg && kb.digit6Key.wasPressedThisFrame) snow.Weather.Set(ws, WeatherKind.Snowfall);
            if (dbg && kb.digit7Key.wasPressedThisFrame) snow.Weather.Set(ws, WeatherKind.Blizzard);
            if (dbg && kb.digit8Key.wasPressedThisFrame) snow.Weather.Set(ws, WeatherKind.Clear);
            if (dbg && kb.leftBracketKey.wasPressedThisFrame) TurnWind(-45f);
            if (dbg && kb.rightBracketKey.wasPressedThisFrame) TurnWind(45f);
            if (dbg && kb.yKey.wasPressedThisFrame) NextTime(); // KEYS-2 (Lead 12-18): the bare debug keys need Alt in play (the key 9 lesson)
            if (OwnFireKey && kb.fKey.wasPressedThisFrame) { var w = Valley.Player.transform; snow.PlaceFire(w.position + w.forward * 1.8f); }
            if (dbg && kb.rKey.wasPressedThisFrame) { if (RestartHook == null || !RestartHook()) StartOver(); }
            if (GE.Survival.Core.OldHud.Tests && kb.hKey.wasPressedThisFrame) { ShowHelp = !ShowHelp; snow.HelpShown = ShowHelp; }
            if (Clock != null)
            {
                bool shift = kb.leftShiftKey.isPressed || kb.rightShiftKey.isPressed;
                if (dbg && kb.nKey.wasPressedThisFrame) { if (shift) Clock.JumpToNextTurn(); else Clock.Jump(day.clock.jumpMin * 60f); }
                if (dbg && kb.pKey.wasPressedThisFrame && !PKeyTaken) Clock.Paused = !Clock.Paused;
            }
            if (Valley is IWindowSave hw) hw.SaveKeysTaken = true; // F5 saves here: the terrain's own F5 (a new seed) stays off
            if (dbg && kb.f5Key.wasPressedThisFrame) Say(SaveDebug(OneSave.Path));
            if (dbg && kb.f9Key.wasPressedThisFrame) Say(LoadDebug(OneSave.Path));
        }

        // ---- the debug save (F5 / F9): the grid's changes + the snow layer + where things are; see OneSave ----
        public string LastSay { get; private set; } = ""; float sayUntil;
        void Say(string m) { LastSay = m; sayUntil = Time.unscaledTime + 4f; Debug.Log("ONE " + m); }
        /// <summary>BUILD-1 (home's yes of 30 Dec): the fixed-ground debug save was written to, or read from, this path. The builder listens (Loop/Grid/GridSave.cs) and does nothing while grid.frame is off</summary>
        public static event System.Action<string> DebugSaved, DebugLoaded;
        public string SaveDebug(string path)
        {
            var w = Valley.Player.transform;
            var r = new OneSave.Rest { Player = w.position, Yaw = Valley.Player.Yaw, Weather = (int)snow.Weather.Kind, WindDeg = snow.WindDeg, TimeScale = snow.TimeScale,
                FireLit = snow.FireLit, FirePos = snow.FirePos, ClockT = Clock != null ? Clock.T : 0f, ClockPaused = Clock != null && Clock.Paused };
            if (Valley is IWindowSave ws && ws.Windowed)
            {
                float t0 = Time.realtimeSinceStartup; int pages = 0;
                try { OneSave.WriteSafe(path, f => pages = OneSave.WriteWorld(f, ws, r)); } catch (System.Exception e) { return NotSaved(e); } // SAVE-SAFE-1
                LastSaveMs = (Time.realtimeSinceStartup - t0) * 1000f; LastSavePages = pages;
                return $"saved (debug, world): {new System.IO.FileInfo(path).Length / 1024} KB, {pages} pages";
            }
            try { OneSave.WriteSafe(path, f => OneSave.Write(f, Valley.Ground, r)); } catch (System.Exception e) { return NotSaved(e); } DebugSaved?.Invoke(path); // SAVE-SAFE-1
            return $"saved (debug): {new System.IO.FileInfo(path).Length / 1024} KB";
        }
        string NotSaved(System.Exception e) { Debug.LogWarning("ONE save failed: " + e); return $"NOT saved ({e.GetType().Name}: {e.Message}); the last save is kept"; } // SAVE-SAFE-1
        public float LastSaveMs { get; private set; }
        public float LastLoadMs { get; private set; }
        public int LastSavePages { get; private set; }
        public string LoadDebug(string path)
        {
            if (!System.IO.File.Exists(path)) return "no debug save yet (F5)";
            OneSave.Rest r; string why;
            if (Valley is IWindowSave ws && ws.Windowed)
            {
                // TERRAIN-1b step 4: the window jumps back where it stood (its pages carry the snow clocks, prints and wood)
                float t0 = Time.realtimeSinceStartup;
                using (var f = System.IO.File.OpenRead(path)) r = OneSave.ReadWorld(f, ws, out why);
                if (r == null) return "not loaded: " + why;
                move.Place(r.Player, r.Yaw);
                Valley.Chunks.Focus = Valley.Player.transform.position; Valley.Chunks.UpdateRing(true); Physics.SyncTransforms();
                LastLoadMs = (Time.realtimeSinceStartup - t0) * 1000f;
            }
            else
            {
                using (var f = System.IO.File.OpenRead(path)) r = OneSave.Read(f, Valley.Ground, out why);
                if (r == null) return "not loaded: " + why;
                snow.Field.ResetClocks();
                move.Place(r.Player, r.Yaw); DebugLoaded?.Invoke(path);
            }
            snow.SetWeatherNow((WeatherKind)r.Weather); snow.WindDeg = r.WindDeg; snow.TimeScale = r.TimeScale;
            if (r.FireLit && snow.OwnFire) snow.PlaceFire(r.FirePos);
            if (Clock != null) { Clock.Set(r.ClockT); Clock.Paused = r.ClockPaused; }
            return "loaded (debug save)";
        }

        public void TurnWind(float deg) => snow.WindDeg = Mathf.Repeat(snow.WindDeg + deg, 360f);
        public void NextTime()
        {
            int k = 0; for (int n = 0; n < times.Length; n++) if (snow.TimeScale >= times[n] - 0.01f) k = n;
            snow.TimeScale = times[(k + 1) % times.Length];
        }
        public void SetWeatherNow(WeatherKind k) => snow.SetWeatherNow(k);

        // a fresh valley: every rig binds to the new grid (Dig clears its swings and the stake, Snow its field, Move its prints)
        public void StartOver()
        {
            if (dig) dig.StartOver(); else if (valley) valley.Rebuild();
            helpSet = false;
            Clock?.Restart();
        }
    }
}
