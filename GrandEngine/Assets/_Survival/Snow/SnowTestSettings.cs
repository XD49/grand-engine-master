using GE.Survival.Core;
using System;
using UnityEngine;

namespace GE.Survival.Snow
{
    // Every tunable of the S0-SNOW test in one asset. Change it in the Inspector while playing: everything reads it every frame.
    [CreateAssetMenu(menuName = "Survival/Snow Test Settings", fileName = "SnowTestSettings")]
    public sealed class SnowTestSettings : ScriptableObject
    {
        [Tooltip("Game seconds per real second for the snow, the weather and the fire (T cycles 1, 10, 60)")] [Min(0f)] public float timeScale = 1f;
        public WeatherSettings weather = new WeatherSettings();
        public DriftSettings drift = new DriftSettings();
        public ValleyDriftSettings valley = new ValleyDriftSettings(); // WORLD-DRIFT SEAM
        public TrackSettings tracks = new TrackSettings();
        public FireSettings fire = new FireSettings();
        public FeltSettings felt = new FeltSettings();
        public ShovelSettings shovel = new ShovelSettings();
        public WallSettings wall = new WallSettings();
        public SnowHudSettings hud = new SnowHudSettings();
        [Tooltip("Grey material for the wall and the fire's logs (URP Lit)")] public Material propMaterial;
        [Tooltip("Falling snow (URP Particles/Unlit)")] public Material flakeMaterial;
    }

    public enum WeatherKind { Calm = 0, Snowfall = 1, Blizzard = 2, Clear = 3 }

    [Serializable]
    public sealed class WeatherPreset
    {
        public string name;
        [Tooltip("Air temperature on the valley floor, deg C")] public float airC;
        [Tooltip("Wind speed in the open on the valley floor, m/s")] public float windMs;
        [Tooltip("New snow, cm per hour of game time")] public float fallCmPerHour;
        [Tooltip("Fog clear to / full at, m")] public Vector2 fog;
        [Tooltip("Falling flakes per second")] public float flakes;
        [Tooltip("S0-SNOW-MERGE CLEAR: the day clock's night cooling x this (cloud holds the heat in; a clear sky lets it go). Survival_One only")] public float nightSwing = 1f;
        [Tooltip("S0-SNOW-MERGE CLEAR: share of the clear-sky look (moving sun, blue sky, stars). Survival_One only")] [Range(0f, 1f)] public float clearSky;
        public WeatherPreset(string n, float air, float wind, float fall, Vector2 fog, float flakes, float swing = 1f, float clear = 0f) { name = n; airC = air; windMs = wind; fallCmPerHour = fall; this.fog = fog; this.flakes = flakes; nightSwing = swing; clearSky = clear; }
    }

    [Serializable]
    public sealed class WeatherSettings
    {
        public WeatherKind start = WeatherKind.Snowfall;
        [Tooltip("Real seconds to blend from one weather to the next")] public float blendSeconds = 6f;
        [Tooltip("The wind blows TOWARD this compass yaw, deg (0 = +z, up the valley; 90 = +x)")] public float windTowardDeg = 90f;
        public WeatherPreset calm = new WeatherPreset("calm", -12f, 1f, 0f, new Vector2(11f, 77f), 0f);
        public WeatherPreset snowfall = new WeatherPreset("snowfall", -15f, 5f, 3f, new Vector2(6f, 45f), 900f);
        public WeatherPreset blizzard = new WeatherPreset("blizzard", -22f, 15f, 8f, new Vector2(1f, 14f), 3500f);
        [Tooltip("S0-SNOW-MERGE (director 2026-12-11): rare, the coldest weather, no snowfall, almost no wind, the fog far back (Survival_One key 8)")]
        public WeatherPreset clear = new WeatherPreset("clear", -24f, 0.5f, 0f, new Vector2(80f, 650f), 0f, 1.5f, 1f);
        public WeatherPreset Get(WeatherKind k) => k == WeatherKind.Calm ? calm : k == WeatherKind.Snowfall ? snowfall : k == WeatherKind.Clear ? clear : blizzard;
    }

    [Serializable]
    public sealed class DriftSettings
    {
        [Tooltip("Drift grid: this many ground cells per side make one drift cell (2 = 1 m at 0.5 m cells)")] [Range(1, 4)] public int cellsPerDrift = 2;
        [Tooltip("Drift steps per real second (each step covers timeScale x its real time)")] [Range(1f, 30f)] public float stepsPerSecond = 6f;
        [Tooltip("Wind under this speed moves no snow, m/s")] public float thresholdMs = DriftParams.Default.thresholdMs;
        [Tooltip("Snow the wind can carry: depth-m x m per s, per (m/s over the threshold) cubed")] public float carryPerMs3 = DriftParams.Default.carryPerMs3;
        [Tooltip("Upwind reach that can shelter a cell, m")] public float shelterReach = DriftParams.Default.shelterReach;
        [Tooltip("Upwind horizon angle at which a cell is fully sheltered, deg")] public float shelterFullDeg = DriftParams.Default.shelterFullDeg;
        [Tooltip("Wind speeds up on slopes facing it: share per unit rise/run")] public float windwardBoost = DriftParams.Default.windwardBoost;
        [Tooltip("Snow slides when its surface is steeper than this, deg (S0-DIG: 40 refills pits)")] public float reposeDeg = DriftParams.Default.reposeDeg;
        [Tooltip("Falling snow lands only where the ground is under this slope, deg")] public float fallHoldDeg = DriftParams.Default.fallHoldDeg;
        [Tooltip("Share of the snow blown at the wall that stops in front of it; the rest goes over and drops in the lee")] public float wallStayShare = DriftParams.Default.wallStayShare;
        [Tooltip("Ground chunks rebuilt per frame at most, nearest the player first (the rest wait; a chunk rebuild costs a few ms)")] [Min(1)] public int chunksPerFrame = 2;
        [Tooltip("A drift cell's change is redrawn only once it adds up to this, m (the layer itself is always current)")] public float writeStep = 0.01f;
        [Tooltip("S0-SNOW-MERGE: the drift runs on a window this far around the player, m (0 = the whole valley, as Survival_Snow)")] [Min(0f)] public float windowRadius = 0f;
        [Tooltip("S0-SNOW-MERGE: drift cells outside the window looked at per frame to catch up with the snowfall")] [Min(0)] public int catchUpCellsPerFrame = 256;
        [Tooltip("S0-SNOW-MERGE: snow blown over the window's open edges is taken from / given to this far of snow beyond the edge, m")] [Min(1f)] public float edgeBandM = 60f;
        [Tooltip("S0-SNOW-MERGE: spread each drift step over frames, at most this many ms of it a frame (0 = the whole step at once, as Survival_Snow)")] [Min(0f)] public float sliceBudgetMs = 0f;
    }

    [Serializable]
    public sealed class TrackSettings
    {
        [Tooltip("One footprint every this many m walked")] public float strideM = 0.75f;
        [Tooltip("Footprints sit this far left/right of the path, m")] public float sideM = 0.16f;
        [Tooltip("Footprint radius, m")] public float radiusM = 0.24f;
        [Tooltip("Share of the snow depth left under a footprint")] [Range(0f, 1f)] public float keepShare = 0.4f;
        [Tooltip("A footprint never presses deeper than this, m")] public float maxPressM = 0.45f;
        [Tooltip("New snow fills a track this many times faster than it lands on open snow")] public float fillFactor = 3f;
    }

    [Serializable]
    public sealed class FireSettings
    {
        [Tooltip("Melt ring radius when lit, m")] public float startRadius = 0.7f;
        [Tooltip("The ring grows by this x sqrt(burn minutes), m")] public float growth = 0.5f;
        public float maxRadius = 3.5f;
        [Tooltip("Snow melted inside the ring per game minute, m")] public float meltPerMinute = 0.12f;
        [Tooltip("Heat felt at 1 m from the fire, deg C")] public float heatAt1m = 30f;
        [Tooltip("No heat felt beyond this, m")] public float heatReach = 7f;
        [Tooltip("Heat share left when rock or the wall stands between you and the fire")] [Range(0f, 1f)] public float blockedShare = 0.25f;
    }

    [Serializable]
    public sealed class FeltSettings
    {
        [Tooltip("Air cools this much per m above the valley floor, deg C (a game number; COLD-H 12-16: 0.06 = 6 C per 100 m, the scale the director agreed)")] public float coolPerM = 0.06f;
        [Tooltip("Wind grows this share per 10 m above the floor (COLD-H: 0.033 = double at 300 m)")] public float windPer10m = 0.033f;
        [Tooltip("COLD-H: the wind's growth with height stops at this many times the floor wind (0 or less = no cap)")] public float windMaxGain = 2f;
        [Tooltip("WIND-HEIGHT-1 (SYS-COLD-GATE-1 v2): above this height over the cold floor (the crash) the wind gets stronger, m")] public float windUpFromM = 20f;
        [Tooltip("WIND-HEIGHT-1: ... by this much for every m higher, m/s")] public float windUpPerM = 0.05f;
        [Tooltip("WIND-HEIGHT-1: ... until it is this much stronger, m/s; flat above (20 m + 1.5 / 0.05 = 50 m). 0 = off")] public float windUpMaxMs = 1.5f;
        [Tooltip("WIND-HEIGHT-1: made clothes keep out a wind up to this, m/s (no wind chill under it)")] public float keepMadeMs = 2f;
        [Tooltip("WIND-HEIGHT-1: the flight suit keeps out a wind up to this, m/s")] public float keepSuitMs = 4f;
        [Tooltip("WIND-HEIGHT-1: above what the clothes keep out the wind chill comes in evenly over this many m/s (1 = whole at 3 m/s in made clothes)")] public float keepOverMs = 1f;
        [Tooltip("Valley floor height, m")] public float floorY = 0f;
        [Tooltip("Rays cast upwind for shelter")] [Range(1, 9)] public int rays = 5;
        [Tooltip("Their spread, deg")] public float raySpreadDeg = 40f;
        [Tooltip("How far a shelter ray looks, m")] public float rayReach = 24f;
        [Tooltip("A body's shelter rays: low and high height over the feet, m (x the body's height / 1.8 m); the low one counts 0.6")] public float bodyRayLowM = 0.5f, bodyRayHighM = 1.3f;
        [Tooltip("FIRESHELTER: a campfire's shelter rays, low and high over the fire's ground, m: a knee-high wall shelters a fire")] public float fireRayLowM = 0.25f, fireRayHighM = 0.65f;
        [Tooltip("Full shelter takes this share of the wind away")] [Range(0f, 1f)] public float shelterCut = 0.85f;
        [Tooltip("Shown as rising / falling when it moves faster than this, deg per real s")] public float trendPerSecond = 0.05f;
    }

    [Serializable]
    public sealed class ShovelSettings
    {
        [Tooltip("Cleared radius at your feet, m")] public float radius = 0.6f;
        [Tooltip("The pile goes this far to your right, m")] public float pileDistance = 1.4f;
        public float pileRadius = 0.8f;
        [Tooltip("Real seconds between scoops while Q is held")] public float scoopSeconds = 0.35f;
        [Tooltip("Share of the snow under the blade taken in one scoop")] [Range(0.1f, 1f)] public float scoopShare = 0.6f;
    }

    [Serializable]
    public sealed class WallSettings
    {
        public float length = 6f;
        public float height = 2.2f;
        public float thickness = 0.3f;
        [Tooltip("Placed this far up the valley from the start, across the wind")] public float ahead = 14f;
    }
}
