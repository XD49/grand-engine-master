using GE.Survival.FireScene;
using GE.Survival.One;
using GE.Survival.Snow;
using GE.Survival.Terrain;
using UnityEngine;

namespace GE.Survival.Weather
{
    // WEATHER-WORLD-1 (Lead 12-29), switch world.weather, OFF: with it off nothing here is made and every reader gets today's values.
    // So far it carries the living wind (LivingWind.cs has the rule): it hands the snow rig the live direction at a place and the live strength, and
    // the snow grid how much of the drifts' shelter still counts while the wind is turned. The weather by biome comes into this same component.
    [DefaultExecutionOrder(-50)] // before the snow rig's own Update reads the hooks
    public sealed class WorldWeather : MonoBehaviour
    {
        public static bool On; public static readonly LivingWindSettings Wind = new LivingWindSettings();
        public static WorldWeather I { get; private set; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Make() { if (On && !I && FindAnyObjectByType<OneRig>()) I = new GameObject("World weather").AddComponent<WorldWeather>(); }

        // the hooks are given this long after the world stands: what is laid at a start is laid on the home wind
        public const float SettleS = 20f;
        OneRig one; WoodFireRig fire; SnowRig given; GridWoodSnow grid; bool wasNight; float awakeS, lastT = float.NaN;
        public int Seed { get; private set; } = 1; public int Night { get; private set; } = -1; public float IntoS { get; private set; } public float NightLenS { get; private set; } public bool Live => given;
        double clock; int nights;

        void Update()
        {
            if (!one) one = FindAnyObjectByType<OneRig>(); if (!one || !one.Ready || one.Clock == null || !one.Snow) { Take(); return; }
            var c = one.Clock; Seed = one.Valley is TerrainOne t ? t.Seed : 1; float dt = float.IsNaN(lastT) ? 0f : Mathf.Repeat(c.T - lastT, DayClock.CycleS(c.S)); lastT = c.T;
            clock += Time.deltaTime; awakeS += Mathf.Max(Time.deltaTime, Mathf.Min(dt, 60f)); // the clock run fast (the time keys) brings the turns sooner; the slow swing keeps real seconds
            NightLenS = DayClock.NightS(c.S); IntoS = c.T - DayClock.DayS(c.S); bool night = IntoS >= 0f; if (night && !wasNight) nights++; wasNight = night; Night = night ? nights - 1 : -1;
            if (awakeS < SettleS) { Take(); return; }
            if (given != one.Snow) { Take(); given = one.Snow; given.LiveOffset = OffsetAt; given.LiveStrength = StrengthHere; } // the office's one wind call (FireWind.Source) is given the same two here when it arrives
            if (!fire) fire = FindAnyObjectByType<WoodFireRig>(); var g = fire && fire.W != null ? fire.W.Snow as GridWoodSnow : null;
            if (g != grid) { if (grid != null) { grid.DriftShare = null; grid.RayHome = null; } grid = g; } if (grid != null) { grid.DriftShare = DriftShareAt; grid.RayHome = given.FireShelterHomeAt; }
        }
        void Take() { if (given) { given.LiveOffset = null; given.LiveStrength = null; } given = null; if (grid != null) { grid.DriftShare = null; grid.RayHome = null; } grid = null; }
        void OnDestroy() { Take(); if (I == this) I = null; }

        public float OffsetAt(Vector3 at) => LivingWind.OffsetDeg(Wind, Seed, clock, at.x, at.z, Night, IntoS, NightLenS, awakeS);
        public float StrengthAt(Vector3 at) => LivingWind.Strength(Wind, Seed, at.x, at.z, Night, IntoS, NightLenS, awakeS);
        float StrengthHere() => one && one.Valley != null && one.Valley.Player ? StrengthAt(one.Valley.Player.transform.position) : 1f;
        // a drift was laid by the home wind: it shelters in full while the wind comes from there, and no more once the wind has gone round it
        float DriftShareAt(Vector2 xz) => 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(Wind.driftFullDeg, Mathf.Max(Wind.driftFullDeg + 1f, Wind.driftNoneDeg), Mathf.Abs(Mathf.DeltaAngle(0f, OffsetAt(new Vector3(xz.x, 0f, xz.y))))));
    }
}
