using UnityEngine;

namespace GE.Survival.CrashWatch
{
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
        [Tooltip("Hull parts sink this far into the snow, m")] public float hullSinkM = 0.25f;

        [Header("The Watcher (Art grey box Watcher_v04)")]
        public bool watcherOn = true;
        [Tooltip("The seated figure, feet to head top, m (try 300, 600, 1000)")] [Range(100f, 1200f)] public float heightM = 300f;
        [Tooltip("The highest ground within this far of the spawn is its mountain, m")] public float searchRadiusM = 4000f;
        [Tooltip("Its seat lies this share of its height below the peak (the concept: 0.965, the head just clears the top)")] [Range(0.2f, 1.2f)] public float seatDrop = 0.965f;
        [Tooltip("Also show the concept's own mountain (Art's stand-in seat and backrest), scaled with the figure")] public bool artSeat = false;
        [Tooltip("My own coarse far land out to the mountain (the game's far land stops at 1 km): cell size, m")] public float farCellM = 64f;
        [Tooltip("The camera's far clip while this is on, m")] public float farClipM = 7000f;
        [Tooltip("How much of the body cuts through the air on a clear day / a fog day / at night (0 = the fog's own rule: gone)")] [Range(0f, 1f)] public float bodyShowClear = 1f;
        [Range(0f, 1f)] public float bodyShowFog = 0.3f;
        [Range(0f, 1f)] public float bodyShowNight = 0.1f;
        [Tooltip("My far land shows this share of the body's share")] [Range(0f, 1f)] public float landShowMul = 0.6f;
        [Tooltip("On a clear day far things still fade into the air over this distance, m")] public float aerialM = 9000f;
        public Color bodyColour = new Color(0.34f, 0.35f, 0.37f), haloColour = new Color(0.5f, 0.51f, 0.53f);
        [Header("The eye")]
        public Color eyeColour = new Color(0.86f, 0.93f, 1f);
        [Tooltip("The glow is this many eye widths across")] public float eyeGlowMul = 6f;
        [Tooltip("The glow is never smaller than this on screen, degrees")] public float eyeMinDeg = 0.35f;
        [Tooltip("Glow strength by day / at night")] public float eyeDay = 0.55f, eyeNight = 1f;
    }
}
