using UnityEngine;

namespace GE.Survival.CrashWatch
{
    // The look defaults below are the director's own panel values of 12-20 ("as placeholder").
    // WORLD-CW-1 (Lead 12-20): a first crash site and a first Watcher in the one world, behind ONE switch (on). Off = nothing
    // is made, nothing is changed. The asset lives in CrashWatch/Resources/CrashWatch/CrashWatchSettings.asset.
    public sealed class CrashWatchSettings : ScriptableObject
    {
        [Tooltip("THE switch. Off (default): the world is as before, nothing of this is made")] public bool on = false;

        [Header("The start")]
        [Tooltip("The clock at the start, 24 h face (20 = fully dark). Only with the switch on")] [Range(0f, 24f)] public float startHour = 20f;

        [Header("The crash site (LD grey box CrashSite_v02)")]
        public bool crashOn = true;
        [Tooltip("The site's turn about the spawn, degrees. -1 = try every 15 degrees and take the flattest")] public float crashYawDeg = -1f;
        [Tooltip("How many of the model's fire points burn (PT_Fire_01..08)")] [Range(0, 8)] public int fires = 8;
        [Tooltip("WORLD-CW-6: how many of them are big log fires that last to the morning (the first one, the last one and others spread between)")] [Range(0, 8)] public int bigFires = 3;
        [Tooltip("WORLD-CW-6: the other fires are thinner wood. Each one's flames die at about this clock hour (in order along the fire points; reused if there are more fires than hours). Wind burns wood faster, so a windy night is earlier")] public float[] smallOutHours = { 22f, 23.5f, 1f, 2.5f, 4.5f };
        [Tooltip("WORLD-CW-6: a trim on those hours (1 = the wood fire's own burn rule; above 1 = thicker wood, later)")] [Range(0.5f, 2f)] public float smallBurnTrim = 1f;
        [Tooltip("Hull parts sink this far into the snow, m")] public float hullSinkM = 0.25f;
        [Tooltip("WORLD-CW-6: the hull parts stop the wind for the game's own shelter rays (as a built wall does: SnowRig.ExtraWalls, share 1)")] public bool hullShelter = true;

        [Header("WORLD-CW-11: the hull night (director 12-22: the hull + fire night asks for 5-6 wood trips)")]
        [Tooltip("On: a small fire of thin wreck wood burns in the hull's nose, a pile of the same wood lies a short walk off, and no log fire or loose dead wood lies near the hull")] public bool hullNight = true;
        [Tooltip("The wreck wood: thickness cm / length m. Over the one-hand length (1 m) it is hauled one piece a trip")] public float wreckWoodCm = 1.8f;
        public float wreckWoodLenM = 1.1f;
        [Tooltip("How many pieces burn at the hull-side fire at the start")] [Range(1, 6)] public int hullFireLit = 2;
        [Tooltip("How many cold pieces lie in the pile")] [Range(0, 30)] public int pilePieces = 8;
        [Tooltip("The pile lies at the site's fire point nearest the hull fire if that is within this, m; else this far from it towards that point")] public float pileMaxM = 7.5f;
        [Tooltip("The pile never lies nearer the hull fire than this, m (outside the fire's warm pool: the walk for a piece is a walk in the cold; seed 3 had it at 4.1 m, in the warmth)")] public float pileMinM = 6f;
        [Tooltip("WORLD-CW-12: the hull fire lies only where the floor under it (0.5 m round) and the step down to his place are within this, m; if no such spot, the most level one")] public float fireFloorTiltM = 0.04f;
        [Tooltip("WORLD-CW-12: his way out of the hull (the straight line from his place toward the pile) passes at least this far from the hull fire's middle, m: the fire never lies between him and the way out")] public float fireClearOfWayM = 1.1f;
        [Tooltip("The axe (story v5, director 12-19): the Loop's own axe lies on the snow within this of where he wakes, in his first view; 0 = no axe laid, m")] public float axeWithinM = 3f;
        [Tooltip("The site's own fires within this of the hull fire are not laid (no logs to carry over), m")] public float noLogsWithinM = 30f;
        [Tooltip("The world's loose dead wood within this of the hull fire is taken away as it appears (never wood he has touched), m")] public float noLooseWoodM = 25f;
        [Tooltip("WORLD-CW-13a: no tree he can fell stands within this of the wake spot, any crash fire point or the hull fire, m; a charred stump, snag or flattened trunk stands in its place (0 = off). 90 m: in the evening's cold (about -15 felt) a run there and back with the felling costs the whole warmth bar")] public float noTreeM = 90f;
        [Tooltip("WORLD-CW-13a: within this of the line from the wake spot to the hull fire only low stumps stand (the clear sight line to the nose), m")] public float sightLineM = 6f;

        [Header("The Watcher (Art grey box Watcher_v04)")]
        public bool watcherOn = true;
        [Tooltip("The seated figure, feet to head top, m (try 300, 600, 1000)")] [Range(100f, 1200f)] public float heightM = 1000f;
        [Tooltip("The highest ground within this far of the spawn is its mountain, m")] public float searchRadiusM = 4000f;
        [Tooltip("Its seat lies this share of its height below the peak (the concept: 0.965, the head just clears the top)")] [Range(0.2f, 1.2f)] public float seatDrop = 0.965f;
        [Tooltip("Also show the concept's own mountain (Art's stand-in seat and backrest), scaled with the figure")] public bool artSeat = false;
        [Tooltip("My own coarse far land out to the mountain (the game's far land stops at 1 km): cell size, m")] public float farCellM = 64f;
        [Tooltip("The camera's far clip while this is on, m")] public float farClipM = 7000f;
        [Tooltip("The body obeys the world's own fog (it is hidden by the weather). This is an EXTRA share that cuts through it by day / at night: 0 = the fog's own rule")] [Range(0f, 1f)] public float bodyShowFog = 0.01f;
        [Range(0f, 1f)] public float bodyShowNight = 0f;
        [Tooltip("My far land shows this share of the body's extra share")] [Range(0f, 1f)] public float landShowMul = 0.6f;
        public Color bodyColour = new Color(0.34f, 0.35f, 0.37f), haloColour = new Color(0.5f, 0.51f, 0.53f);
        [Header("The eye")]
        public Color eyeColour = new Color(0.86f, 0.93f, 1f);
        [Tooltip("The glow is this many eye widths across")] public float eyeGlowMul = 6f;
        [Tooltip("The glow is never smaller than this on screen, degrees")] public float eyeMinDeg = 0.35f;
        [Tooltip("Glow strength by day / at night")] public float eyeDay = 0.3f, eyeNight = 0.65f;
        [Header("The gaze beam (always seen; one ribbon, no light)")]
        public bool beamOn = true;
        public Color beamColour = new Color(0.86f, 0.93f, 1f);
        [Tooltip("The shaft runs from the eye to where it meets the ground; never longer than this, m")] public float beamLengthM = 6000f;
        [Tooltip("The glow where it lands: strength against the beam (0 = none) / size against the end width")] [Range(0f, 3f)] public float beamLandGlow = 1f;
        public float beamLandSizeMul = 2.2f;
        [Tooltip("Width at the eye / at its far end, m")] public float beamWidthM = 80f;
        public float beamEndWidthM = 160f;
        [Tooltip("Never thinner than this on screen, degrees")] public float beamMinDeg = 0.12f;
        [Tooltip("Brightness by day / at night")] [Range(0f, 2f)] public float beamDay = 0.25f;
        [Range(0f, 2f)] public float beamNight = 0.1f;
        [Tooltip("The search: it swings this far to each side of the line to the spawn, degrees")] public float beamSweepDeg = 38f;
        [Tooltip("One full swing there and back, s")] public float beamSweepS = 50f;
        [Tooltip("Its reach along the ground swings by this share, slower than the side swing")] [Range(0f, 0.6f)] public float beamReachSwing = 0.3f;
    }
}
