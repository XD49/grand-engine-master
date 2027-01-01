using System.Collections.Generic;
using GE.Survival.Dig2;
using GE.Survival.Fire;
using GE.Survival.One;
using GE.Survival.Snow;
using UnityEngine;

namespace GE.Survival.FireScene
{
    // NIGHT-1 (director 12-13): the first night, one scene, 20 min of day + 10 of night. The start: not dressed, ONE small dying fire
    // (a branch in embers) with one stick in it to take out as a torch; the start kit (NightSettings: the axe and one match); nothing
    // else. The dead forest stands about 40 m upwind, with thin snags on the way out; deadfall lies under every tree and comes back.
    // The lighthouse 70 m off is the way back. Two-stage cold (warmth, then health) on ColdBody from the asset.
    // Death (placeholder, HARD-1 wake 12-13): the start state again: warmth full, the camp fire at least the dying start fire, the wood as it lies; the time goes on.
    // R (OneRig's start over) lays the same scene again from the same seed.
    // Until Coder 3's tool bar lands, the kit is enforced here: a tool not in the kit falls back to the axe.
    [DefaultExecutionOrder(150)] // HARD-1: after the snow rig (100), so the night's short sight wins over the weather's fog
    public sealed class NightScene : MonoBehaviour, ITonightWeather, GE.Survival.Core.ITonightAtPlace
    {
        public NightSettings settings;
        public bool Done { get; private set; }
        public Vector3 Camp { get; private set; }
        public Vector3 Upwind { get; private set; }
        public Vector3 LighthouseAt { get; private set; }
        public Deadfall Fall { get; private set; }
        public WoodPiece Torch { get; private set; }
        public WoodPiece EmberBed { get; private set; }
        public NightLighthouse House { get; private set; }
        public readonly List<WoodAxe.Standing> Snags = new List<WoodAxe.Standing>(), Stand = new List<WoodAxe.Standing>();
        public int Restarts { get; private set; }
        public void Relay() => laidFor = null; // lay the start again next frame (the gate; R does it through the valley rebuild)
        public bool Has(string tool) => settings && settings.startKit.Contains(tool);

        OneRig one; WoodFireRig rig; WoodAxe axe; ColdBody body; LookTest look; WoodFire laidFor; bool kitSeen;

        void Start()
        {
            one = FindAnyObjectByType<OneRig>(); rig = GetComponent<WoodFireRig>(); body = GetComponent<ColdBody>();
            if (rig) { rig.fireStaysPut = true; rig.Tonight = this; } // NIGHT1-FIX-2 (2): burning wood stays in the camp
            if (!settings) { Debug.LogError("NIGHT-1: NightSettings missing"); enabled = false; return; }
            if (body) { body.Cold = settings.cold; body.WakeCamp = WakeCamp; body.LoseCarried = settings.freeDay && settings.deathLosesCarried; body.WakeAt = () => (StartAt, StartYaw); body.Woke = Woke; }
            look = FindAnyObjectByType<LookTest>(); if (!look) look = new GameObject("Look test (L)").AddComponent<LookTest>();
            if (!GetComponent<FireLampShadows>()) gameObject.AddComponent<FireLampShadows>();
            if (!GetComponent<NightHealth>()) gameObject.AddComponent<NightHealth>();
        }

        void Update()
        {
            if (!one || !one.Ready || !rig || !rig.Ready || rig.W == null) return;
            if (!axe) { axe = GetComponent<WoodAxe>(); if (!axe) return; axe.poles = axe.snags = axe.thick = Vector3.zero; axe.Built = PlantForest; }
            // the rig laid its own default camp (first frame, or R rebuilt the valley): lay the night's start over it
            if (laidFor != rig.W) Lay();
            Kit();
            Gusts();
            if (startKw < 0f && Time.time - laidAt > 1f) startKw = CampKw();
            if (House && one.Clock != null) House.Dark = 1f - one.Clock.Light;
            if (Fall != null && one.Clock != null)
            {
                var ds = one.DaySettings.clock; float t1 = one.Clock.T; float gameDt = Fall.TakeLoaded() || lastT < 0f ? 0f : Mathf.Repeat(t1 - lastT, DayClock.CycleS(ds)); lastT = t1;
                var cam = one.Valley.Camera ? one.Valley.Camera.Cam : null;
                Fall.Tick(gameDt, DayClock.CycleS(ds), one.Snow.Weather.WindMs, one.Snow.WindToward, one.Valley.Player.transform.position, cam);
            }
        }
        float lastT = -1f;

        // the dying fire: one branch burnt down to embers, one stick lying in it with its inner end burning (the torch)
        void DyingFire()
        {
            var side = Vector3.Cross(Vector3.up, Upwind);
            EmberBed = Make("stick", Camp, side, 0.03f, 4f, 1f); // WOOD-4: a stick, the old branch's 4 cm x 1 m (its burn unchanged)
            for (int i = 0; i < EmberBed.S.Length; i++)
            {
                var s = EmberBed.S[i]; s.Kg *= settings.emberKgShare; s.Water = 0f; s.S = SegState.Ember; s.Heat = settings.emberHeat; s.Charred = true; EmberBed.S[i] = s;
            }
            float len = 0.7f; foreach (var kd in WoodFire.Kinds) if (kd.kind == settings.torchKind) len = kd.len;
            var dir = (Upwind * 0.8f + side * 0.6f).normalized;
            Torch = Make(settings.torchKind, Camp - dir * (len * 0.5f - 0.08f), dir, 0.06f, settings.torchCm);
            rig.W.Light(Torch, Camp, false);
        }
        float startKw = -1f, laidAt;
        public float StartKw => startKw;
        public float CampKw() { float k = 0f; foreach (var gr in rig.W.Groups) if (!gr.Held && Vector2.Distance(new Vector2(gr.At.x, gr.At.z), new Vector2(Camp.x, Camp.z)) < 1.6f) k += gr.Kw; return k; }

        void Lay()
        {
            var snow = one.Snow; var g = one.Valley.Ground;
            snow.SetWeatherNow(WeatherKind.Calm); snow.Weather.WindAdd = settings.startWindMs;
            var t2 = snow.WindToward; var toward = new Vector3(t2.x, 0f, t2.y).normalized; Upwind = -toward;
            // the player faces upwind (toward the forest), the camp laid ahead of them by the rig
            var p = one.Valley.Player.transform; one.Move.Place(p.position, Mathf.Atan2(Upwind.x, Upwind.z) * Mathf.Rad2Deg);
            StartAt = p.position; StartYaw = Mathf.Atan2(Upwind.x, Upwind.z) * Mathf.Rad2Deg;
            if (one.Valley.Camera) one.Valley.Camera.Yaw = Mathf.Atan2(Upwind.x, Upwind.z) * Mathf.Rad2Deg;
            rig.Setup(); laidFor = rig.W; lastT = -1f;
            // HARD-1: the rig's Setup sets its own calm + wind (0 here): the night's weather goes on after it (the 1 m/s bug, 12-13)
            Weather(snow);
            Camp = rig.CampAt;
            FreshLayer(g as GE.Survival.Core.GroundData);
            // nothing of the rig's own camp: no tinder lay, no store, no trunk, no board
            rig.W.Pieces.Clear(); rig.W.Roofs.Clear();
            foreach (var t in rig.GetComponentsInChildren<Transform>(true)) if (t && t.name == "Dry board (placeholder roof)") Destroy(t.gameObject);
            DyingFire();
            rig.Matches = settings.startMatches; startKw = -1f; laidAt = Time.time;
            // the clock: just after dawn
            one.Clock.Set(settings.startMinAfterDawn * 60f);
            // the lighthouse
            var lh = Quaternion.Euler(0f, settings.lighthouseDeg, 0f) * Upwind;
            LighthouseAt = Camp + lh * settings.lighthouseM; LighthouseAt = new Vector3(LighthouseAt.x, g.SurfaceHeight(LighthouseAt.x, LighthouseAt.z), LighthouseAt.z);
            // the lighthouse: its own object (the L look's lighthouse stays off here)
            if (look) { look.Lighthouse = false; look.KeysNeedAlt = true; }
            one.DebugKeysNeedAlt = true; // NIGHT-1 play (Lead 12-13): 5 = the axe only, L = the lean-to ghost only; weather / wind / look test with Alt
            if (!House) House = new GameObject("Lighthouse (NIGHT-1)").AddComponent<NightLighthouse>(); else foreach (Transform c in House.transform) Destroy(c.gameObject);
            House.Build(LighthouseAt);
            if (body) { body.Warmth = 100f; body.Health = 100f; }
            if (Done) Restarts++;
            Done = true;
            if (GE.Survival.Core.OldHud.Tests) rig.Say(settings.startMatches > 0 ? $"(test caption) a dying fire, an axe and {settings.startMatches} match{(settings.startMatches == 1 ? "" : "es")}; the dead wood stands upwind" : "(test caption) a dying fire and an axe: no matches, keep it alive; the dead wood stands upwind");
            Debug.Log($"NIGHT-1 laid: camp {Camp}, upwind {Upwind}, lighthouse {LighthouseAt}, snags {Snags.Count}, stand {Stand.Count}, deadfall trees {(Fall != null ? Fall.Trees.Count : 0)}");
        }

        // HARD-1 (director 12-13): wind, snowfall and short sight from the first second; colder air; the wind strips the fire's warmth
        void Weather(SnowRig snow)
        {
            if (settings.hardWeather) { snow.SetWeatherNow(settings.startWeather); snow.Weather.WindAdd = settings.startWindMs; snow.Weather.FallSet = -1f; one.AirShiftC = settings.airShiftC; }
            else { snow.SetWeatherNow(settings.mild.kind); MildWeather(snow); }
            var si = FindAnyObjectByType<GE.Survival.WeatherLook.SnowIntensity>(); if (si) { si.NearOn = settings.hardWeather || settings.mild.nearSnow; si.FogValue = settings.hardWeather || settings.mild.fogFallCmH <= 0f || !si.Settings ? -1f : GE.Survival.WeatherLook.SnowIntensity.IntensityOf(si.Settings, settings.mild.fogFallCmH, settings.mild.fogWindMs); }
            rig.FireWindStripPerMs = settings.fireWindStripPerMs; rig.FireWindKeepMin = settings.fireWindKeepMin;
            // C10: the feet make the track (no body-wide trench)
            if (settings.footPrints)
            {
                var cm = FindAnyObjectByType<ColdMannequin>(); if (cm) cm.FootPrints = true;
                if (one.Move && one.Move.PlayerBody) one.Move.PlayerBody.FootPrintsOnly = true;
                if (cm && cm.Rig && cm.Rig.Body) cm.Rig.Body.PrintMinLooseM = settings.printMinLooseM;
            }
        }
        // Lead 12-13: a thin fresh loose layer over the crust (the falling snow's), from the melt ring out, so the feet print from
        // the first steps out of the fire. Topped up to freshLooseM (a point already deeper keeps its snow), written straight into
        // the loose layer, then one region mark (one chunk rebuild, not a CellChanged storm).
        void FreshLayer(GE.Survival.Core.GroundData g)
        {
            if (settings.freshLooseM <= 0f || g == null) return;
            float c = g.Cell, r0 = settings.freshFromM, r1 = settings.freshToM;
            int i0 = Mathf.FloorToInt((Camp.x - r1 - g.Origin.x) / c), i1 = Mathf.CeilToInt((Camp.x + r1 - g.Origin.x) / c);
            int j0 = Mathf.FloorToInt((Camp.z - r1 - g.Origin.y) / c), j1 = Mathf.CeilToInt((Camp.z + r1 - g.Origin.y) / c);
            int added = 0;
            for (int j = Mathf.Max(0, j0); j <= Mathf.Min(g.Nz - 1, j1); j++) for (int i = Mathf.Max(0, i0); i <= Mathf.Min(g.Nx - 1, i1); i++)
            {
                float dx = g.Origin.x + i * c - Camp.x, dz = g.Origin.y + j * c - Camp.z, d = Mathf.Sqrt(dx * dx + dz * dz);
                if (d < r0 || d > r1) continue;
                float want = settings.freshLooseM * Mathf.Clamp01((d - r0) / Mathf.Max(0.01f, settings.freshFadeM)) - g.LooseAt(i, j); if (want <= 0.001f) continue;
                g.LooseLayer[j * g.Nx + i] += want; added++;
            }
            if (added > 0) g.MarkSnowChanged(i0, j0, i1, j1);
            FreshPoints = added;
        }
        public int FreshPoints { get; private set; }
        public NightSettings Settings => settings;
        // COLD-ZERO-1: the starter area's fixed weather: its wind and snowfall on the weather kind, its own air by day and night
        float windAddLast; // WARMTH-SWING-1: the wind add this scene wrote last
        void MildWeather(SnowRig snow)
        {
            var m = settings.mild;
            var kindNow = m.kind; float windNow = m.windMs;
            if (settings.freeDay && one.Clock != null)
            {
                // FREE-DAY-1: day = the mild weather; dusk = calm and clear a few minutes; night = the night weather, its wind rising
                bool night = one.Clock.Night; if (night && !wasNight) nightFrom = Time.time; wasNight = night;
                float into = Time.time - nightFrom;
                if (night && into < settings.duskCalmMin * 60f) { kindNow = settings.duskKind; windNow = settings.duskWindMs; Phase = "dusk"; }
                else if (night) { kindNow = settings.nightKind; windNow = Mathf.Lerp(settings.duskWindMs, settings.nightWindMs, Mathf.Clamp01((into - settings.duskCalmMin * 60f) / Mathf.Max(1f, settings.windRiseS))); Phase = "night"; }
                else Phase = "day";
                one.PhaseWord = Phase;
                // the night look's blizzard (fog in, streaks thick) comes with the wind
                GE.Survival.FireScene.LookTest.BlizzardShare = Phase == "night" && kindNow == WeatherKind.Blizzard ? Mathf.Clamp01((into - settings.duskCalmMin * 60f) / Mathf.Max(1f, settings.windRiseS)) : 0f;
                if (snow.Weather.Kind != kindNow && (snow.Weather.Kind == m.kind || snow.Weather.Kind == settings.duskKind || snow.Weather.Kind == settings.nightKind)) snow.Weather.Set(snow.Settings.weather, kindNow);
            }
            // a debug weather key (Alt) or a gate changed the kind: that weather's own snowfall, its wind as set, the area's air kept
            if (snow.Weather.Kind != kindNow) { snow.Weather.FallSet = -1f; return; }
            GE.Survival.Core.PlaceWind.Night(settings.freeDay && Phase == "night" ? Mathf.Clamp01((Time.time - nightFrom - settings.duskCalmMin * 60f) / Mathf.Max(1f, settings.windRiseS)) : 0f, settings.nightWindMs); // WIND BY PLACE: how far the night's wind has climbed, for the places with a night wind of their own; changes nothing here
            var p = snow.Settings.weather.Get(kindNow);
            snow.Weather.WindAdd = windAddLast = windNow - (snow.Weather.WindMs - windAddLast) + (m.gustMs > 0f ? GustNow(m.gustMs, m.gustPeriodS) : 0f); /* WARMTH-SWING-1 (Lead's grant 12-28): the weather's wind BEFORE its add is its wind less the add this scene wrote last (the one its last step used). The add read back from the weather was wrong: the snow rig sets it to 0 after each step (StarterMild), so the wind stood one frame on the wanted wind and the next on the kind's own (blizzard 15 m/s) */ // PLAY-FIX-1 (3), the Lead's grant: on the weather's wind as it is blended this frame (was p.windMs, the kind's own: through the 6 s blend from dusk's clear to the night's blizzard the open wind stood near -14 m/s)
            snow.Weather.FallSet = kindNow == m.kind ? m.fallCmH : kindNow == settings.nightKind ? settings.nightFallCmH : 0f; // dusk: none
            if (one.Clock == null) { one.AirShiftC = m.dayAirC + ColdShiftC - p.airC; return; }
            // the air the rig will give (the weather's air + the clock's cooling) moved onto the area's own day/night air
            float want = AreaAirC(m, one.Clock.S, one.Clock.T, out float nightC); if (m.flatAir && m.nightArc) NightAirNow = nightC;
            want += ColdShiftC; // FROZEN-1: the whole world colder, day and night
            one.AirShiftC = want - (snow.Weather.AirC + DayClock.Offset(snow.Settings.weather.calm.airC, one.Clock.Air, snow.Weather.NightSwing)); // PLAY-FIX-1 (3): the blended air and night swing of this frame (was p.airC, p.nightSwing: the air stood about 6 C too cold through the blend)
        }
        // the area's own air at a time on the clock, before the cold shift (SHEET-LOAD-1: taken out of MildWeather as it was, so the balance check asks the same rule)
        public static float AreaAirC(AreaWeather m, DayClockSettings cs, float t, out float nightC)
        {
            nightC = m.nightAirC;
            if (m.flatAir && m.nightArc) { float tn = Mathf.Repeat(t, DayClock.CycleS(cs)) - DayClock.DayS(cs); float arc = tn < 0f ? 0f : Mathf.Clamp01(tn / Mathf.Max(1f, DayClock.NightS(cs) - DayClock.TurnS(cs))); nightC = Mathf.Lerp(m.nightDuskC, m.nightDawnC, 1f - Mathf.Pow(1f - arc, Mathf.Max(1f, m.nightArcPow))); } // WIND-1 night arc: the coldest at the dawn turn's start
            return Mathf.Lerp(nightC, m.dayAirC, m.flatAir ? DayClock.Daylight(cs, t) : DayClock.Warmth(cs, t));
        }
        // FIRE-WORDS-1 (Lead 12-26, read only): MildWeather's rule asked ahead, for the fire's words. The same numbers from the same settings; it changes no
        // weather. If MildWeather's rule changes, this changes with it (NightAheadTests, and the walk lays it beside the weather that came).
        // Left out: the 6 s blend from one kind of weather to the next. False: weather set by hand, or HARD-1's
        public bool Ahead(float inS, out float windMs, out float fallCmH)
        {
            windMs = fallCmH = 0f; if (!settings || settings.hardWeather || !one || one.Snow == null || one.Snow.Weather == null) return false;
            var c = one.Clock; float T = c != null ? c.T : 0f, scale = c == null || c.Paused ? 0f : one.Snow.TimeScale, into = Time.time - nightFrom;
            RuleAt(settings, c?.S, T, scale, wasNight, into, 0f, out var now, out _, out _); if (one.Snow.Weather.Kind != now) return false;
            RuleAt(settings, c?.S, T, scale, wasNight, into, inS, out _, out windMs, out fallCmH);
            float gust = settings.mild.gustMs; if (gust > 0f) windMs += GustNow(gust, settings.mild.gustPeriodS, inS); return true;
        }
        // WIND BY PLACE: how far the night's wind has climbed inS from now, by the same rule (read from its wind, not a second copy of it)
        float ClimbAhead(float inS)
        {
            if (!settings || !one || one.Snow == null) return 0f; var c = one.Clock;
            RuleAt(settings, c?.S, c != null ? c.T : 0f, c == null || c.Paused ? 0f : one.Snow.TimeScale, wasNight, Time.time - nightFrom, inS, out var kind, out float ms, out _);
            return kind == settings.nightKind ? Mathf.Clamp01((ms - settings.duskWindMs) / Mathf.Max(0.01f, settings.nightWindMs - settings.duskWindMs)) : 0f;
        }
        // the same weather ahead as Ahead, with the night wind of the place asked for
        public bool AheadAt(Vector3 place, float inS, out float windMs, out float fallCmH)
        {
            if (!Ahead(inS, out windMs, out fallCmH)) return false; windMs = GE.Survival.Core.PlaceWind.At(place, windMs, ClimbAhead(inS), settings.nightWindMs); return true;
        }
        public float NightMsAt(Vector3 place) => !settings ? 0f : GE.Survival.Core.PlaceWind.On ? GE.Survival.Core.PlaceWind.NightAt(place, settings.nightWindMs) : settings.nightWindMs;
        // clockT: the clock now; scale: clock seconds a second (0 = paused); night, into: it is night now, and for how long, s; inS: this far ahead, s
        public static void RuleAt(NightSettings st, DayClockSettings cs, float clockT, float scale, bool night, float into, float inS, out WeatherKind kind, out float windMs, out float fallCmH)
        {
            var m = st.mild; kind = m.kind; windMs = m.windMs; float go = inS * scale;
            if (st.freeDay && cs != null && DayClock.IsNight(cs, clockT + go))
            {
                float since = Mathf.Repeat(clockT + go - (DayClock.DayS(cs) - DayClock.TurnS(cs) * 0.5f), DayClock.CycleS(cs)); // the clock's night begins in the middle of the evening turn
                float n = night && since >= go ? into + inS : since / Mathf.Max(0.01f, scale), dusk = st.duskCalmMin * 60f; // this night goes on, or one still to come
                if (n < dusk) { kind = st.duskKind; windMs = st.duskWindMs; }
                else { kind = st.nightKind; windMs = Mathf.Lerp(st.duskWindMs, st.nightWindMs, Mathf.Clamp01((n - dusk) / Mathf.Max(1f, st.windRiseS))); }
            }
            fallCmH = kind == m.kind ? m.fallCmH : kind == st.nightKind ? st.nightFallCmH : 0f;
        }
        bool wasNight; float nightFrom = -9999f;
        public event System.Action Respawned; // FREE-DAY-1: after a death, once he wakes at the first camp
        public string Phase { get; private set; } = "day";
        public static float ColdShiftC; // FROZEN-1 (Camp/FrozenDead sets it): added to the area air, day and night, deg C
        public float NightAirNow { get; private set; } // WIND-1: the night arc's air now (for gates and the play log)
        static float GustNow(float gustMs, float periodS, float inS = 0f)
        {
            float t = (Time.time + inS) / Mathf.Max(0.5f, periodS);
            float n = Mathf.PerlinNoise(t, 3.7f) * 0.7f + Mathf.PerlinNoise(t * 3.1f, 9.2f) * 0.3f;
            return gustMs * (n * 2f - 1f) * 1.4f;
        }
        void Gusts()
        {
            if (!settings.hardWeather) { if (one.Snow.Weather != null) MildWeather(one.Snow); return; }
            var w = one.Snow.Weather; if (w == null || settings.gustMs <= 0f) return;
            float t = Time.time / Mathf.Max(0.5f, settings.gustPeriodS);
            float n = Mathf.PerlinNoise(t, 3.7f) * 0.7f + Mathf.PerlinNoise(t * 3.1f, 9.2f) * 0.3f;
            w.WindAdd = Mathf.Max(0f, settings.startWindMs + settings.gustMs * (n * 2f - 1f) * 1.4f);
        }
        void LateUpdate()
        {
            // HARD-1: short sight (the snow rig writes the weather's fog in its Update; this runs after it)
            if (settings && settings.fog.y > 0f && RenderSettings.fog) { RenderSettings.fogStartDistance = settings.fog.x; RenderSettings.fogEndDistance = Mathf.Max(settings.fog.x + 1f, settings.fog.y); }
        }

        WoodPiece Make(string kind, Vector3 at, Vector3 dir, float up, float cm = 0f, float lenM = 0f)
        {
            float len = 0.5f, kcm = 2f; foreach (var kd in WoodFire.Kinds) if (kd.kind == kind) { len = kd.len; kcm = kd.cm; }
            if (lenM > 0f) len = lenM;
            var d = dir.normalized * (len * 0.5f); var pc = rig.W.MakeOf(kind, cm > 0f ? cm : kcm, len, settings.deadfall.wet, at - d, at + d); rig.W.Pieces.Add(pc);
            rig.PlaceAt(pc, at + Vector3.up * up, dir); return pc;
        }

        // WoodAxe built its (empty) rings: the night's own stand and the deadfall under it
        void PlantForest()
        {
            if (!rig || rig.W == null) return;
            var g = one.Valley.Ground; var rng = new System.Random(settings.seed * 31 + 7);
            var camp = rig.CampAt; var up = Upwind.sqrMagnitude > 0.5f ? Upwind : -new Vector3(one.Snow.WindToward.x, 0f, one.Snow.WindToward.y).normalized;
            Snags.Clear(); Stand.Clear();
            Fall?.Unhook(); Fall = new Deadfall(settings.deadfall, rig, g, settings.seed);
            bool Dry(float x, float z) { g.Nearest(x, z, out int i, out int j); return g.WaterAt(i, j) <= GE.Survival.Core.GroundData.NoWater * 0.5f && g.IceAt(i, j) <= 0f && g.Kind(x, z) != GE.Survival.Core.GroundKind.Ice; }
            // FAST-1 (director 12-17: trees grew on the frozen plain): none on water or ice, nor within 2 m of it
            bool Inside(Vector3 at) => at.x > g.Origin.x + 6f && at.z > g.Origin.y + 6f && at.x < g.Origin.x + g.Nx * g.Cell - 6f && at.z < g.Origin.y + g.Nz * g.Cell - 6f
                && Dry(at.x, at.z) && Dry(at.x + 2f, at.z) && Dry(at.x - 2f, at.z) && Dry(at.x, at.z + 2f) && Dry(at.x, at.z - 2f);
            for (int i = 0; i < settings.snagM.Length; i++)
            {
                var d = Quaternion.Euler(0f, (i % 2 == 0 ? 1f : -1f) * settings.snagSpreadDeg * (0.5f + 0.5f * (float)rng.NextDouble()), 0f) * up;
                var at = camp + d * settings.snagM[i]; if (!Inside(at)) continue; at.y = g.SurfaceHeight(at.x, at.z);
                var t = axe.PlantAt(at, settings.snagCm, settings.snagTopCm, settings.snagH, "snag"); Snags.Add(t); Fall.Add(t, true);
            }
            for (int n = 0, tries = 0; n < settings.standTrees && tries < 600; tries++)
            {
                float a = ((float)rng.NextDouble() - 0.5f) * settings.forestArcDeg, rr = settings.forestM + (float)rng.NextDouble() * settings.forestDepthM;
                var at = camp + Quaternion.Euler(0f, a, 0f) * up * rr; if (!Inside(at)) continue;
                bool clear = true; foreach (var s in Stand) if (Vector2.Distance(new Vector2(s.At.x, s.At.z), new Vector2(at.x, at.z)) < 3f) { clear = false; break; }
                if (!clear) continue;
                at.y = g.SurfaceHeight(at.x, at.z); float k = (float)rng.NextDouble();
                var t = axe.PlantAt(at, Mathf.Lerp(settings.standButtCm.x, settings.standButtCm.y, k), Mathf.Lerp(settings.standTopCm.x, settings.standTopCm.y, k), Mathf.Lerp(settings.standH.x, settings.standH.y, (float)rng.NextDouble()), "dead tree");
                Stand.Add(t); Fall.Add(t, false); n++;
            }
        }

        // the kit until the tool bar: a tool not in the kit falls back to the axe
        void Kit()
        {
            var dig = one.Dig; if (!dig) return;
            string id = dig.Tool == Dig2Tool.Shovel ? "shovel" : dig.Tool == Dig2Tool.Pick ? "pick" : dig.Tool == Dig2Tool.Axe ? "axe" : "level";
            // said only when the player picked it (the rig's own default tool at the start is swapped quietly)
            if (!Has(id)) { dig.SelectTool(Dig2Tool.Axe); if (id != "axe" && kitSeen) rig.Say($"no {id}: you have {string.Join(", ", settings.startKit)}"); }
            kitSeen = true;
        }

        // the placeholder death wakes you at the nearest fire still going (a hot piece with another hot one beside it: a dropped torch
        // alone is not a camp fire), else at the first camp
        Vector3 WakeCamp() { var f = Fire(one.Valley.Player.transform.position); return f ?? Camp; }
        public Vector3? Fire(Vector3 from)
        {
            Vector3? best = null; float bd = float.MaxValue; var ps = rig.W.Pieces;
            for (int i = 0; i < ps.Count; i++)
            {
                var p = ps[i]; if (p.Held || !p.AnyHot) continue;
                bool pair = false; for (int j = 0; j < ps.Count && !pair; j++) if (j != i && !ps[j].Held && ps[j].AnyHot && Vector3.Distance(ps[j].Mid, p.Mid) < 0.8f) pair = true;
                if (!pair) continue;
                float d = Vector3.Distance(p.Mid, from); if (d < bd) { bd = d; best = p.Mid; }
            }
            return best;
        }
        // NIGHT1-FIX-2 (3) wake (director 12-13): you wake at the start place, warmth and health full; what you carried lies where you
        // fell; the world goes on (the clock runs, the wood stays). The camp fire is left as it is while anything there still burns
        // or glows; only a dead camp gets the starter fire laid again at the same place. Matches at least the start kit.
        public Vector3 StartAt { get; private set; }
        public float StartYaw { get; private set; }
        bool CampDead()
        {
            if (CampKw() > 0.05f) return false;
            foreach (var p in rig.W.Pieces) if (!p.Held && p.AnyHot && Vector2.Distance(new Vector2(p.Mid.x, p.Mid.z), new Vector2(Camp.x, Camp.z)) < 1.6f) return false;
            return true;
        }
        void Woke()
        {
            if (body) { body.Warmth = 100f; body.Health = 100f; }
            bool laid = CampDead();
            if (laid) DyingFire();
            rig.Matches = Mathf.Max(rig.Matches, settings.startMatches);
            if (settings.freeDay && one.Clock != null)
            {
                // FREE-DAY-1: you wake at the first camp in the morning; what you carried is gone
                one.Clock.Set(DayClock.StartT(one.Clock.S)); wasNight = false; Phase = "day";
                if (one.Snow != null && one.Snow.Weather != null) one.Snow.SetWeatherNow(settings.mild.kind);
                GE.Survival.Core.Sfx.Play("cold_breath", StartAt + Vector3.up * 1.5f, 1f);
                var why = body ? body.Cause : null; // SIEGE-DEATH (Lead 12-20): the wake line follows the real cause; the cause was said when he fell
                rig.Say(string.IsNullOrEmpty(why) || why.StartsWith("you froze") ? "you froze. you wake at the first camp, in the morning" : "you wake at the first camp, in the morning", 6f);
                Respawned?.Invoke(); // FREE-DAY-1: the Loop inventory (CampRig hooks it) loses everything carried and gives matchesOnRespawn
                return;
            }
            rig.Say(laid ? "you wake where you started: the camp was dead, its embers laid again" : "you wake where you started; the fire is as you left it");
        }
    }
}
