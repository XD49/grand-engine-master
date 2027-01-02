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
        public static bool Path, Twilight, Moon, Overcast, Haze, Colour, Orbit, DuskSight;
        public static bool Any => Path || Twilight || Moon || Overcast || Haze || Colour || Orbit;
        public static bool AirNeeded => Twilight || Overcast || Haze;
        /// <summary>A soft cast shadow falls by day (the ground's blue shade is needed)</summary>
        public static bool SoftShadow => Overcast || Haze;   // the glow in the sky is drawn by the air layer
        public static void AllOff() { Path = Twilight = Moon = Overcast = Haze = Colour = Orbit = DuskSight = false; }

        // ---------------- the rows (one place) ----------------
        public static float OrbitNoonDeg = 28f;                  // SUN-ORBIT-1: the ORBIT's noon height (the director's pick of 12 / 20 / 28, 3 Jan: shadows 1.9 trunk heights long at noon, they read as a clock hand)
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

        // ---------------- SUN-ORBIT-1 (look.sun_orbit, the director 2 Jan: "can we make sure the sun orbit on a smooth and easy to understand curves ... the speed of the
        // shadow should equal real orbit.. include sunset and sunrise... this means we can look at the sun and tell directions and tell times") ----------------
        // ONE sun on ONE circle at ONE even speed (the real sun crosses the sky at an even 15 deg an hour: a shadow is a clock hand). The light's direction is that sun's
        // and nothing else's while it is up; at the horizon only its STRENGTH goes to nothing. The night's light is a moon on its own circle, and it comes in from
        // nothing after the sun is down: there is always a moment with no direct light between them, so a live shadow never turns to another light.
        // World state: made from the world's clock alone. Co-op: one sun for every player. The clock, "night" for the rules, cold and fire are not touched.
        public static float OrbitHalfArc = 90f;                  // how far each side of south the sun comes up and goes down: 90 = up in the east, down in the west (range 30-90; a real 12 deg winter sun does about 45: south-east to south-west)
        public static float OrbitMoonPeak = 50f;                 // the moon's height in the south at midnight (range 20-70; a real winter full moon rides high); it comes up in the east as the sun goes down in the west
        public static float DuskBeforeS = 150f, DuskAfterS = 150f; // the sky's light eases down from this long BEFORE sunset to this long AFTER it, seconds (range 60-300 each; the game's own: about 60 and 14). Dawn is the mirror. Real: the sky stays light a good while after the sun is down, longest in the far north
        public static float NightFloor = 0.03f;                  // the darkest night's sky light (range 0.012-0.08; the game's own 0.012 is near black). Real: a snow field at night is never black, snow throws back what little sky light there is
        public static float SunFadeDeg = 3f;                     // the sun's light is nothing on the horizon and whole at this height (range 1-8; through far more air a low sun is weak)
        public static Vector2 SunShadowDeg = new Vector2(0.3f, 2f), MoonShadowDeg = new Vector2(2f, 8f); // a shadow begins at the first height and is whole at the second
        public static float MoonFadeDeg = 6f;                    // the moon's light is nothing on the horizon and whole at this height
        public static float WarmFullDeg = 4f, WarmGoneDeg = 10f; // golden hour: the warm sun, the cream on snow and the warm glow are whole under the first height and at their noon share over the second (ranges 2-8, 6-20)
        public static float WarmNoon = 0.35f;                    // how much of that warmth a high sun keeps (range 0-1; 1 = as before the orbit: warm all day)
        public static float RefEaseS = 6f;                       // how fast the look follows the game's own day and night rows when the weather changes them, seconds
        /// <summary>The look's own daylight now, 0..1 (the clock's is not touched)</summary>
        public static float OrbitLight { get; private set; } = 1f;
        /// <summary>deg/s: how fast the body that lights now moves on its circle (the bench proves the light never turns faster)</summary>
        public static float OrbitSpeedNow { get; private set; }
        public static bool OrbitMoonNow { get; private set; }
        /// <summary>The fog distances as DRAWN now (the rules' own numbers in RenderSettings are not touched)</summary>
        public static float DrawnFogStart { get; private set; }
        public static float DrawnFogEnd => easeOn ? easeEn : RenderSettings.fogEndDistance;
        public static float DrawnFogEndLast { get; private set; } = -1f;   // the bench: what the last game camera really drew with
        struct Ref { public Color amb, fog, sunCol; public float sunI, shadow, st, en; public bool ok; }
        static Ref refD, refN; static bool easeOn; static float easeSt, easeEn; static int refFrame = -1;

        /// <summary>A body on the circle through (180 - half, 0), (180, peak), (180 + half, 0), at an even speed: x 0..1 across its time up, y 0..1 across its time down</summary>
        public static Vector3 Circle(float half, float peak, bool up, float x, float upS, float downS, out float degPerS)
        {
            Vector3 r = WorldCompass.Toward(180f - half, 0f), p = WorldCompass.Toward(180f, Mathf.Clamp(peak, 1f, 89f)), e = WorldCompass.Toward(180f + half, 0f);
            Vector3 n = Vector3.Cross(p - r, e - r).normalized, c = n * Vector3.Dot(n, r), u0 = r - c, v0 = Vector3.Cross(n, u0);
            float ap = Mathf.Atan2(Vector3.Dot(v0, p - c), Vector3.Dot(u0, p - c)); if (ap < 0f) { v0 = -v0; ap = -ap; }
            float all = 2f * ap, th = up ? all * x : all + (2f * Mathf.PI - all) * x;
            degPerS = u0.magnitude * (up ? all / Mathf.Max(1f, upS) : (2f * Mathf.PI - all) / Mathf.Max(1f, downS)) * Mathf.Rad2Deg;
            return (c + u0 * Mathf.Cos(th) + v0 * Mathf.Sin(th)).normalized;
        }
        /// <summary>The orbit's sun and moon at clock time t (toward each), and the look's daylight. Sunrise is the middle of the dawn turn, sunset the middle of the evening turn: as the clock's "night"</summary>
        public static void OrbitAt(DayClockSettings s, float t, out Vector3 toSun, out Vector3 toMoon, out float sunSpeed, out float moonSpeed, out float light)
        {
            float cyc = DayClock.CycleS(s), turn = DayClock.TurnS(s), up = DayClock.DayS(s), down = cyc - up, u = Mathf.Repeat(t + turn * 0.5f, cyc);
            bool day = u < up; float x = day ? u / up : (u - up) / down;
            toSun = Circle(OrbitHalfArc, OrbitNoonDeg, day, x, up, down, out sunSpeed); toMoon = Circle(90f, OrbitMoonPeak, !day, x, down, up, out moonSpeed);
            float b = Mathf.Max(1f, DuskBeforeS), a = Mathf.Max(1f, DuskAfterS);
            if (u <= up * 0.5f) light = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-a, b, u));
            else if (u <= up + down * 0.5f) light = 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(up - b, up + a, u));
            else light = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-a, b, u - cyc));
        }
        static Color Pos(Color c) => new Color(Mathf.Clamp(c.r, 0f, 4f), Mathf.Clamp(c.g, 0f, 4f), Mathf.Clamp(c.b, 0f, 4f), 1f);
        static void Follow(ref Ref r, Ref live, float k)
        {
            if (!r.ok) { r = live; r.ok = true; return; }
            r.amb = Color.Lerp(r.amb, live.amb, k); r.fog = Color.Lerp(r.fog, live.fog, k); r.sunCol = Color.Lerp(r.sunCol, live.sunCol, k);
            r.sunI = Mathf.Lerp(r.sunI, live.sunI, k); r.shadow = Mathf.Lerp(r.shadow, live.shadow, k); r.st = Mathf.Lerp(r.st, live.st, k); r.en = Mathf.Lerp(r.en, live.en, k);
        }
        // The game mixes a night row and a day row by the clock's daylight d (OneRig, then the weather's DayLook on top by day). The look mixes the same two rows by ITS
        // daylight L. Both rows are read from what the game wrote when they stood whole: the NIGHT at d = 0 (in the night's weather, eased), the DAY at d = 1 in the
        // day's weather (it holds the weather's grey and the day dim; the rig's plain day until one was seen). Between the two the last whole row is held.
        static float nSt, nEn; static bool nOk;
        static void Refs(Light sun, float d, float clear)
        {
            if (refFrame == Time.frameCount) return; refFrame = Time.frameCount;
            var v = new Ref { amb = RenderSettings.ambientLight, fog = RenderSettings.fogColor, sunCol = sun.color, sunI = sun.intensity, shadow = sun.shadowStrength, st = RenderSettings.fogStartDistance, en = RenderSettings.fogEndDistance, ok = true };
            float k = RefEaseS > 0f ? 1f - Mathf.Exp(-Mathf.Min(Time.deltaTime, 0.25f) / RefEaseS) : 1f;
            if (d >= 0.999f && clear < 0.01f) Follow(ref refD, v, k);
            if (d <= 0.001f) Follow(ref refN, v, k);   // the night as the game shows it (more than the rig's row: the night's own darkening comes on top), in the night's weather
            // the weather's own sight (what the fog is at night): the game draws Lerp(own, day sight, d (1 - clear)); worked back where the day's share is small enough to trust
            float share = d * (1f - clear);
            if (share < 0.7f)
            {
                float den = refD.ok ? refD.en : v.en, dst = refD.ok ? refD.st : v.st, en0 = Mathf.Clamp((v.en - den * share) / (1f - share), 2f, 5000f), st0 = Mathf.Clamp((v.st - dst * share) / (1f - share), 0f, en0 - 1f);
                if (!nOk) { nEn = en0; nSt = st0; nOk = true; } else { nEn = Mathf.Lerp(nEn, en0, k); nSt = Mathf.Lerp(nSt, st0, k); }
            }
        }
        static float baseShadow, sunK;
        static void OrbitFrame(OneRig rig, Light sun, float d, Vector3 toSun, Vector3 toMoon, float sunSpeed, float moonSpeed, float L)
        {
            float clear = rig.Snow && rig.Snow.Weather != null ? Mathf.Clamp01(rig.Snow.Weather.ClearSky) : 0f;
            Refs(sun, d, clear); OrbitLight = L;
            var ds = rig.DaySettings; if (!ds) return; var dl = ds.look; var cs = rig.Clock.S;
            var N = refN.ok ? refN : new Ref { fog = RenderSettings.fogColor, amb = RenderSettings.ambientLight, sunCol = sun.color, sunI = sun.intensity, shadow = sun.shadowStrength };
            var D = refD.ok ? refD : new Ref { fog = Pos(dl.dayAir), amb = Pos(dl.dayAir * dl.dayAmbient), sunCol = dl.daySunColor, sunI = dl.daySun, st = 3f, en = 206f };
            ClearLight cN = default, cD = default;
            if (clear > 0.001f)
            {   // the CLEAR weather's look goes by the clock too: its deep night and its noon, mixed by the look's daylight like the rest
                float up = DayClock.DayS(cs), cyc = DayClock.CycleS(cs), turn = DayClock.TurnS(cs);
                cN = ClearLook.At(cs, ds.clear, up + (cyc - up) * 0.5f - turn * 0.5f); cD = ClearLook.At(cs, ds.clear, up * 0.5f - turn * 0.5f);
                D.fog = Color.Lerp(D.fog, cD.Fog, clear); D.amb = Color.Lerp(D.amb, cD.Ambient, clear); D.sunCol = Color.Lerp(D.sunCol, cD.SunColor, clear); D.sunI = Mathf.Lerp(D.sunI, cD.SunIntensity, clear);
            }
            float sd = Mathf.Asin(Mathf.Clamp(toSun.y, -1f, 1f)) * Mathf.Rad2Deg, md = Mathf.Asin(Mathf.Clamp(toMoon.y, -1f, 1f)) * Mathf.Rad2Deg;
            // ---- the one light
            bool moon = sd <= 0f; OrbitMoonNow = moon; OrbitSpeedNow = moon ? moonSpeed : sunSpeed;
            if (!moon)
            {
                float yaw = WorldCompass.YawOf(toSun); sunK = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0f, Mathf.Max(0.1f, SunFadeDeg), sd));
                sun.transform.rotation = Quaternion.LookRotation(-WorldCompass.Toward(yaw, Mathf.Max(sd, 1.5f)));   // never flatter than 1.5 deg (a light in the ground plane lights nothing); under that the shadow is at nothing already
                baseShadow = Mathf.Lerp(Mathf.Max(Haze ? HazeShadow : 0f, Overcast ? OvercastShadow : 0f), 1f, clear);
                sun.intensity = D.sunI * sunK; sun.color = D.sunCol;
                sun.shadowStrength = baseShadow * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(SunShadowDeg.x, SunShadowDeg.y, sd));
            }
            else
            {
                float yaw = WorldCompass.YawOf(toMoon), mk = md <= 0f ? 0f : Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0f, Mathf.Max(0.1f, MoonFadeDeg), md)) * (1f - L) * (1f - L); sunK = 0f;   // moonlight shows as the sky darkens, not in a bright dusk
                sun.transform.rotation = Quaternion.LookRotation(-WorldCompass.Toward(yaw, Mathf.Max(md, 3f)));
                sun.intensity = N.sunI * mk; sun.color = N.sunCol;
                sun.shadowStrength = N.shadow * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(MoonShadowDeg.x, MoonShadowDeg.y, md));
            }
            // ---- the sky's light and the air's colour. Where the clock and the look agree that it is whole day or whole night, the game's own stands (w eases into it)
            float w = d >= 0.999f ? Mathf.SmoothStep(0f, 1f, (1f - L) * 10f) : d <= 0.001f ? Mathf.SmoothStep(0f, 1f, L * 10f) : 1f; if (!refN.ok) w = 0f; easeOn = false;   // no night seen yet: the game's own dusk stands
            var amb = RenderSettings.ambientLight; var fog0 = RenderSettings.fogColor; var fog = fog0;
            if (w > 0f)
            {
                amb = Color.Lerp(amb, Color.Lerp(N.amb, D.amb, L), w); fog = Color.Lerp(fog0, Color.Lerp(N.fog, D.fog, L), w); fog.a = 1f;
                if (DuskSight && nOk)
                {   // only what is DRAWN (CameraBegin): the rules (the patrol's sight, the searcher) read the game's own distance, which is not touched
                    float share = L * (1f - clear);
                    easeSt = Mathf.Lerp(RenderSettings.fogStartDistance, Mathf.Lerp(nSt, D.st, share), w); easeEn = Mathf.Max(easeSt + 1f, Mathf.Lerp(RenderSettings.fogEndDistance, Mathf.Lerp(nEn, D.en, share), w)); easeOn = true;
                }
                var sky = RenderSettings.skybox;
                if (clear > 0.001f && sky && sky.HasProperty("_Zenith") && sky.name.StartsWith("Clear sky (runtime)"))
                {   // the CLEAR sky (the rig's own runtime copy, never the asset): its colours by the look's daylight, its sun where the orbit's sun is
                    sky.SetColor("_Zenith", Color.Lerp(sky.GetColor("_Zenith"), Color.Lerp(fog, Color.Lerp(cN.Zenith, cD.Zenith, L), clear), w)); sky.SetColor("_Horizon", Color.Lerp(sky.GetColor("_Horizon"), Color.Lerp(fog, Color.Lerp(cN.Horizon, cD.Horizon, L), clear), w)); sky.SetColor("_Below", fog);
                    sky.SetVector("_SunDir", toSun); sky.SetColor("_SunColor", cD.SunColor * Mathf.Clamp01(cD.SunIntensity) * sunK * clear); sky.SetFloat("_Stars", Mathf.Lerp(sky.GetFloat("_Stars"), cN.Stars * (1f - L) * (1f - L) * clear, w));
                }
            }
            float top = amb.maxColorComponent; if (top < NightFloor && top > 1e-5f) amb *= NightFloor / top; else if (top <= 1e-5f) amb = new Color(NightFloor * 0.8f, NightFloor * 0.9f, NightFloor);
            RenderSettings.ambientLight = amb;
            if (fog != fog0)
            {
                RenderSettings.fogColor = fog;
                foreach (var cam in Camera.allCameras) if (cam.cameraType == CameraType.Game && cam.clearFlags == CameraClearFlags.SolidColor) cam.backgroundColor = fog;
                Color a = fog.linear, b = fog0.linear; var wx = Shader.GetGlobalVector(idWx);   // the snow's day air colour goes with the fog
                Shader.SetGlobalVector(idWx, new Vector4(wx.x * (b.r > 1e-4f ? a.r / b.r : 1f), wx.y * (b.g > 1e-4f ? a.g / b.g : 1f), wx.z * (b.b > 1e-4f ? a.b / b.b : 1f), wx.w));
            }
            DrawnFogStart = easeOn ? easeSt : RenderSettings.fogStartDistance;
        }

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
            var sun = rig.Sun; var toSun = WorldCompass.Toward(sy, sd); Vector3 toMoonO = Vector3.up; float sunSp = 0f, moonSp = 0f, L = d; bool orbit = Orbit;
            if (orbit)
            {
                OrbitAt(s, t, out toSun, out toMoonO, out sunSp, out moonSp, out L);
                sy = WorldCompass.YawOf(toSun); sd = Mathf.Asin(Mathf.Clamp(toSun.y, -1f, 1f)) * Mathf.Rad2Deg; my = WorldCompass.YawOf(toMoonO); md = Mathf.Asin(Mathf.Clamp(toMoonO.y, -1f, 1f)) * Mathf.Rad2Deg;
            }
            else { easeOn = false; refD.ok = refN.ok = false; nOk = false; OrbitLight = d; }
            SunYawNow = sy; SunDegNow = sd; MoonYawNow = my; MoonDegNow = md;
            Vector3 toward = sun ? -sun.transform.forward : Vector3.up;   // the game's own (one fixed direction in every weather but CLEAR)
            bool path = Path || Haze; // the hazy sun brings the path with it (one switch for the director)
            if (orbit && sun)
            {
                OrbitFrame(rig, sun, d, toSun, toMoonO, sunSp, moonSp, L); toward = -sun.transform.forward;
                if (sd > 0f && RenderSettings.skybox && RenderSettings.skybox.HasProperty("_SunDir")) RenderSettings.skybox.SetVector("_SunDir", toSun);
            }
            else if (sun && (path || Moon))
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
            float over = Overcast ? (orbit ? 1f : d) * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-1f, 4f, sd)) : 0f;
            if (over > 0f && sun) { if (!orbit) sun.shadowStrength = Mathf.Max(sun.shadowStrength, OvercastShadow * over); sun.color = Color.Lerp(sun.color, sun.color * OvercastSun, over); }

            // THE HAZY SUN: shadows at part strength, the sun's light warm (warmer the lower it stands: more air on the way takes the blue out)
            // (with the orbit: the glow stays until the sun is 3 deg under, and the warmth is tied to how LOW the sun stands: golden hour is an hour, not the day)
            float hz = Haze ? (orbit ? Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-3f, 1f, sd)) : d * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-1f, 3f, sd))) : 0f; HazeNow = hz;
            float gold = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(WarmGoneDeg, WarmFullDeg, sd)), warmth = orbit ? Mathf.Lerp(WarmNoon, 1f, gold) : 1f;
            var hazeSun = orbit ? Color.Lerp(Color.white, Color.Lerp(HazeSunHigh, HazeSunLow, gold), warmth) : Color.Lerp(HazeSunLow, HazeSunHigh, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(1f, 11f, sd)));
            // (the light itself takes only a third of that warmth: the Lead saw his grey body turn beige with his back to the sun. The cream is laid on the snow the sun strikes, in the ground's shader)
            if (hz > 0f && sun)
            {
                if (!orbit) sun.shadowStrength = Mathf.Max(sun.shadowStrength, HazeShadow * hz); sun.color = Color.Lerp(sun.color, sun.color * Color.Lerp(Color.white, hazeSun, 0.3f), hz);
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
                float wa = !Colour ? 0f : orbit ? sunK * warmth * Mathf.Lerp(0.35f, 1f, Mathf.Clamp01(baseShadow * 2f)) : d * Mathf.Lerp(0.35f, 1f, sun ? Mathf.Clamp01(sun.shadowStrength * 2f) : 0f);
                Shader.SetGlobalVector(idWarm, new Vector4(warm.r, warm.g, warm.b, wa));
                Shader.SetGlobalVector(idSoft, new Vector4(HazeSoftUrp ? 0f : HazeSoft * hz, HazeSoftMaxM, 0f, 0f));
                if (Colour) hazeSun *= orbit ? Color.Lerp(Color.white, warm, warmth) : warm;   // and the glow in the fog carries the same cream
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
            float fogEnd = Mathf.Max(20f, DrawnFogEnd);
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
                        rays.sun = new Vector4(vp.x, vp.y, 1f / Mathf.Max(20f, DrawnFogEnd), cam.aspect); rays.round = HazeRayRound; rays.source = HazeRaySource;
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
            bool ease = Orbit && DuskSight && easeOn, vis = Haze && HazeVisibility != 1f;
            if (cam.cameraType == CameraType.Game && !stretched) DrawnFogEndLast = RenderSettings.fogEndDistance;
            if ((!ease && !vis) || stretched || cam.cameraType != CameraType.Game) return;
            start0 = RenderSettings.fogStartDistance; end0 = RenderSettings.fogEndDistance; far0 = cam.farClipPlane; stretched = true;
            float st = ease ? easeSt : start0, en = ease ? easeEn : end0; if (vis) { st *= HazeVisibility; en *= HazeVisibility; }
            RenderSettings.fogStartDistance = st; RenderSettings.fogEndDistance = en; cam.farClipPlane = Mathf.Max(far0, en + 5f); DrawnFogEndLast = en;
            Shader.SetGlobalVector(idHaze2, new Vector4(HazeDisc, HazeShaftMode == 1 ? HazeShaft : 0f, 1f / Mathf.Max(20f, en), HazeCool));
        }
        public static void CameraEnd(Camera cam)
        {
            if (!stretched) return; stretched = false;
            RenderSettings.fogStartDistance = start0; RenderSettings.fogEndDistance = end0; if (cam) cam.farClipPlane = far0;
        }

        public static void Release()
        {
            SoftBack(); easeOn = false; refD.ok = refN.ok = false; nOk = false;
            foreach (int id in new[] { idGlow, idGlow2, idGlowCol, idBandCol, idHaze, idHaze2, idHazeCol, idHazeCool, idWarm, idSoft, idHaze3 }) Shader.SetGlobalVector(id, Vector4.zero); HazeNow = 0f;
            Shader.SetGlobalVector(idSunTo, new Vector4(0f, 1f, 0f, 0f)); TwilightNow = 0f;
        }
    }
}
