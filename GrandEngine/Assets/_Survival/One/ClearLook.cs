using System;
using UnityEngine;

namespace GE.Survival.One
{
    // S0-SNOW-MERGE, the CLEAR weather (director, 2026-12-11): the one deliberate exception to the washed-out look, because it is rare.
    // A real deep blue sky by day; at sunrise and sunset warm orange sun on the lit snow and deep blue shadow on everything it has not
    // reached; a dark night with stars. The sun moves with the day clock: up at the middle of the dawn turn, down at the middle of the
    // evening turn, low all day (a winter sun), so the orange shows for about two minutes after sunrise and before sunset.
    // Display and light only. The other weathers keep the washed-out rows exactly as they are; OneRig blends the two by the
    // weather's clear share (WeatherState.ClearSky), so pressing 8 eases into it like any weather change.
    [Serializable]
    public sealed class ClearLookSettings
    {
        [Tooltip("The sky material (GE/Survival/ClearSky)")] public Material sky;
        [Tooltip("The sun's highest point at noon, deg above the horizon (a low winter sun = long shadows)")] [Range(5f, 70f)] public float sunNoonDeg = 22f;
        [Tooltip("The sun's lowest point at midnight, deg below the horizon")] [Range(5f, 60f)] public float sunMidnightDeg = 30f;
        [Tooltip("Compass yaw the sun rises at, deg (0 = +z up the valley, 90 = +x)")] public float riseYaw = 120f;
        [Tooltip("Compass yaw the sun sets at, deg (through 180 at noon)")] public float setYaw = 240f;
        [Tooltip("Under this sun height the light is orange, deg")] [Range(1f, 20f)] public float goldenDeg = 10.5f;

        [Header("Noon")]
        public Color noonZenith = new Color(0.05f, 0.22f, 0.58f);
        public Color noonHorizon = new Color(0.52f, 0.67f, 0.86f);
        [Tooltip("The air colour far terrain fades into")] public Color noonFog = new Color(0.62f, 0.73f, 0.88f);
        public Color noonSun = new Color(1f, 0.97f, 0.92f);
        public float noonSunIntensity = 1.15f;
        [Tooltip("Shadow fill: soft grey-blue sky light (director 12-11: 'soften the shadow blue a bit', was 0.36 0.46 0.68)")] public Color noonAmbient = new Color(0.47f, 0.52f, 0.62f);

        [Header("First and last light (the sun under goldenDeg)")]
        public Color goldZenith = new Color(0.09f, 0.2f, 0.44f);
        public Color goldHorizon = new Color(0.9f, 0.64f, 0.46f);
        public Color goldFog = new Color(0.42f, 0.47f, 0.64f);
        public Color goldSun = new Color(1f, 0.66f, 0.3f);
        public float goldSunIntensity = 1.7f;
        [Tooltip("Cool grey-blue shadow against the orange (softened 12-11, was 0.3 0.4 0.68)")] public Color goldAmbient = new Color(0.42f, 0.47f, 0.6f);

        [Header("Clear night")]
        public Color nightZenith = new Color(0.004f, 0.008f, 0.022f);
        public Color nightHorizon = new Color(0.02f, 0.03f, 0.06f);
        public Color nightAmbient = new Color(0.035f, 0.045f, 0.08f);
        [Tooltip("Starlight on the snow: a faint cold light from high up")] public Color moonColor = new Color(0.55f, 0.65f, 1f);
        public float moonIntensity = 0.12f;
        public Vector2 moonAngles = new Vector2(55f, 200f);
        [Range(0f, 1f)] public float stars = 1f;

        [Header("Shadows (CLEAR only; the other weathers keep the pipeline's own)")]
        [Tooltip("How far cast shadows reach in CLEAR, m (the pipeline's own is 50 m). 0 = leave it")] [Range(0f, 400f)] public float shadowDistance = 150f;
    }

    public struct ClearLight
    {
        public Color Zenith, Horizon, Fog, Ambient, SunColor; public float SunIntensity, Stars, SunDeg; public Quaternion SunRotation; public Vector3 TowardSun;
    }

    public static class ClearLook
    {
        // the sun's height at clock time t, deg: up at the middle of the dawn turn, down at the middle of the evening turn, a sine arc
        // over the day and under the horizon through the night
        public static float SunDeg(DayClockSettings s, ClearLookSettings c, float t)
        {
            float cyc = DayClock.CycleS(s), turn = DayClock.TurnS(s), up = DayClock.DayS(s);  // sun up from -turn/2 to day - turn/2
            float u = Mathf.Repeat(t + turn * 0.5f, cyc);
            if (u < up) return c.sunNoonDeg * Mathf.Sin(Mathf.PI * u / up);
            return -c.sunMidnightDeg * Mathf.Sin(Mathf.PI * (u - up) / (cyc - up));
        }
        // the sun's compass yaw: riseYaw at sunrise -> setYaw at sunset (and on round under the horizon)
        public static float SunYaw(DayClockSettings s, ClearLookSettings c, float t)
        {
            float cyc = DayClock.CycleS(s), turn = DayClock.TurnS(s), up = DayClock.DayS(s);
            float u = Mathf.Repeat(t + turn * 0.5f, cyc);
            float span = Mathf.DeltaAngle(c.riseYaw, c.setYaw); if (span <= 0f) span += 360f;
            if (u < up) return c.riseYaw + span * u / up;
            return c.setYaw + (360f - span) * (u - up) / (cyc - up);
        }
        // how coloured a colour is, 0 (grey) .. 1 (pure hue): (max - min) / max
        public static float Saturation(Color c) { float mx = Mathf.Max(c.r, Mathf.Max(c.g, c.b)), mn = Mathf.Min(c.r, Mathf.Min(c.g, c.b)); return mx <= 0f ? 0f : (mx - mn) / mx; }

        // the CLEAR shadow distance blended in by the clear share, and the four cascade splits re-cut so the near cascades keep
        // their size in metres (the player's own shadow stays as sharp as at the base distance); the far cascade takes the rest
        public static float ShadowDistance(ClearLookSettings c, float baseDist, float clear) =>
            c.shadowDistance <= 0f ? baseDist : Mathf.Lerp(baseDist, Mathf.Max(baseDist, c.shadowDistance), Mathf.Clamp01(clear));
        public static Vector3 Cascade4(Vector3 baseSplit, float baseDist, float dist)
        {
            if (dist <= baseDist + 0.01f) return baseSplit;
            float k = baseDist / dist; return new Vector3(baseSplit.x * k, baseSplit.y * k, baseSplit.z * k);
        }

        // orange share 0..1: 1 with the sun just over the horizon, 0 above goldenDeg
        public static float Golden(ClearLookSettings c, float sunDeg) => sunDeg < -1f ? 0f : 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(1.5f, c.goldenDeg, sunDeg));

        public static ClearLight At(DayClockSettings s, ClearLookSettings c, float t)
        {
            var o = new ClearLight(); float e = SunDeg(s, c, t), yaw = SunYaw(s, c, t); o.SunDeg = e;
            float g = Golden(c, e), day = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-6f, 3f, e));
            float sunUp = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-1f, 2.5f, e)), moon = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-2f, -8f, e));
            o.Zenith = Color.Lerp(c.nightZenith, Color.Lerp(c.noonZenith, c.goldZenith, g), day);
            o.Horizon = Color.Lerp(c.nightHorizon, Color.Lerp(c.noonHorizon, c.goldHorizon, g), day);
            o.Fog = Color.Lerp(c.nightHorizon, Color.Lerp(c.noonFog, c.goldFog, g), day);
            o.Ambient = Color.Lerp(c.nightAmbient, Color.Lerp(c.noonAmbient, c.goldAmbient, g), day);
            o.Stars = c.stars * moon;
            float r = yaw * Mathf.Deg2Rad, el = Mathf.Max(e, -10f) * Mathf.Deg2Rad;
            o.TowardSun = new Vector3(Mathf.Sin(r) * Mathf.Cos(el), Mathf.Sin(el), Mathf.Cos(r) * Mathf.Cos(el));
            if (e > -2f)
            {   // the sun lights the world (its light points away from it)
                o.SunColor = Color.Lerp(c.noonSun, c.goldSun, g); o.SunIntensity = sunUp * Mathf.Lerp(c.noonSunIntensity, c.goldSunIntensity, g);
                o.SunRotation = Quaternion.LookRotation(-new Vector3(o.TowardSun.x, Mathf.Max(o.TowardSun.y, 0.02f), o.TowardSun.z));
            }
            else
            {   // the night's faint cold light from high up
                o.SunColor = c.moonColor; o.SunIntensity = c.moonIntensity * moon;
                o.SunRotation = Quaternion.Euler(c.moonAngles.x, c.moonAngles.y, 0f);
            }
            return o;
        }
    }
}
