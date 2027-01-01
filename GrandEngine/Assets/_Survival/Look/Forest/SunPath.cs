using GE.Survival.One;
using UnityEngine;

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
        public static bool Path, Twilight, Moon, Overcast;
        public static bool Any => Path || Twilight || Moon || Overcast;
        public static bool AirNeeded => Twilight || Overcast;   // the glow in the sky is drawn by the air layer
        public static void AllOff() { Path = Twilight = Moon = Overcast = false; }

        // ---------------- the rows (one place) ----------------
        public static float NoonDeg = 12f;                       // the sun's height at noon (a far-north midwinter sun; the CLEAR look's own 22 is not touched)
        public static float RiseYaw = 135f, SetYaw = 225f;       // rises south-east, through south (180) at noon, sets south-west
        public static float TwilightS = 90f;                     // look.twilight: the sun stays under the horizon this long at EACH end of the clock's day, seconds
        public static float MoonPeakDeg = 50f, MoonRiseYaw = 45f, MoonSetYaw = 315f; // the winter full moon rides high: up in the north-east as the sun sets south-west, through south, down in the north-west
        public static float OvercastShadow = 0.4f;               // look.day_overcast: how much of a cast shadow a thin overcast lets through (0 = the white day's none)
        public static Color OvercastSun = new Color(1f, 0.965f, 0.90f), BlueHour = new Color(0.74f, 0.82f, 1f), Band = new Color(1f, 0.62f, 0.38f);

        /// <summary>What the path says now (the bench writes it on every still)</summary>
        public static float SunYawNow { get; private set; }
        public static float SunDegNow { get; private set; }
        public static float MoonYawNow { get; private set; }
        public static float MoonDegNow { get; private set; }
        public static float TwilightNow { get; private set; }
        /// <summary>Toward the body that lights the world now (sun by day, moon by night), world</summary>
        public static Vector3 TowardLight { get; private set; } = Vector3.up;

        static readonly int idSunTo = Shader.PropertyToID("_GE_SunTo"), idGlow = Shader.PropertyToID("_GEF_SunGlow"), idGlow2 = Shader.PropertyToID("_GEF_SunGlow2"), idGlowCol = Shader.PropertyToID("_GEF_SunGlowCol"),
            idBandCol = Shader.PropertyToID("_GEF_SunBandCol"), idWx = Shader.PropertyToID("_GE_Wx");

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
            if (sun && (Path || Moon))
            {
                Quaternion own = sun.transform.rotation, rot = own; float k = 1f;
                if (Path && sd > 0f)
                {   // the sun is up: it stands where the path says. Never flatter than 1.5 deg (a light lying in the ground plane lights nothing and its shadows run for ever)
                    rot = Quaternion.LookRotation(-WorldCompass.Toward(sy, Mathf.Max(sd, 1.5f)));
                    if (!Moon) rot = Quaternion.Slerp(own, rot, d);            // without the moon's own path the night keeps the game's direction: the light swings over in the turn
                    k = Mathf.SmoothStep(0.25f, 1f, Mathf.InverseLerp(0f, 5f, sd)); // a sun on the horizon shines through far more air: weaker
                }
                else if (Path && Twilight && d > 0.5f) k = 0f;                  // blue hour: the sun is down while the clock still says day: no direct light, the sky alone lights
                if (Moon && md > 0f && sd <= 0f)
                {
                    rot = Quaternion.LookRotation(-WorldCompass.Toward(my, Mathf.Max(md, 3f)));
                    k = Mathf.Lerp(0.3f, 1f, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0f, 12f, md)));
                }
                sun.transform.rotation = rot; sun.intensity *= k; toward = -sun.transform.forward;
                if (Path && sd > 0f && RenderSettings.skybox && RenderSettings.skybox.HasProperty("_SunDir")) RenderSettings.skybox.SetVector("_SunDir", toSun); // the CLEAR look's sky disc follows
            }
            TowardLight = toward;
            Shader.SetGlobalVector(idSunTo, new Vector4(toward.x, toward.y, toward.z, sd));

            // BRIGHT OVERCAST: the cloud is thin enough to show where the sun stands: a pale bright patch there, a soft long shadow from every trunk, the lit side a touch warm
            float over = Overcast ? d * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-1f, 4f, sd)) : 0f;
            if (over > 0f && sun) { sun.shadowStrength = Mathf.Max(sun.shadowStrength, OvercastShadow * over); sun.color = Color.Lerp(sun.color, sun.color * OvercastSun, over); }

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
        }

        public static void Release()
        {
            foreach (int id in new[] { idGlow, idGlow2, idGlowCol, idBandCol }) Shader.SetGlobalVector(id, Vector4.zero);
            Shader.SetGlobalVector(idSunTo, new Vector4(0f, 1f, 0f, 0f)); TwilightNow = 0f;
        }
    }
}
