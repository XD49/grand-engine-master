using UnityEngine;

namespace GE.Survival.WatchBeam
{
    // WATCH-BEAM-1 (Lead 12-23): the Watcher's gaze lights what it lands on. ONE switch, off: nothing is made.
    [CreateAssetMenu(menuName = "GE/Watch beam settings")]
    public sealed class WatchBeamSettings : ScriptableObject
    {
        [Tooltip("The switch. Off = nothing is made, the world is as before")] public bool on = false;
        [Header("The pool")]
        [Tooltip("The light's width where it lands, across the beam, m (Systems' held light: 50; the search beam's ribbon today: 160)")] [Range(10f, 200f)] public float widthM = 50f;
        public Color colour = new Color(1f, 0.62f, 0.2f);
        [Tooltip("The soft edge, share of the half width")] [Range(0.02f, 1f)] public float edge = 0.3f;
        [Tooltip("By day: how far the snow turns to the colour (0 none, 1 whole)")] [Range(0f, 1f)] public float dayTint = 0.75f;
        [Tooltip("By day: the snow round the pool darker by this share / the dark ring's outer edge, in half widths")] [Range(0f, 0.8f)] public float daySurround = 0.35f;
        [Range(1.1f, 4f)] public float surroundReach = 1.7f;
        [Tooltip("By day: light put on what is darker than snow (him, rock, trees)")] [Range(0f, 1f)] public float dayLift = 0.45f;
        [Tooltip("At night: the light on what the eye sees. It ADDS (night ground is drawn near black, nothing to brighten)")] [Range(0f, 2f)] public float nightLight = 0.5f;
        [Tooltip("Faces turned from the eye keep this share of the light")] [Range(0f, 1f)] public float backShare = 0.25f;
        [Header("Fog")]
        [Tooltip("The share of the pool that cuts through the fog, by day / at night. A blizzard takes this away")] [Range(0f, 1f)] public float cutDay = 0.6f;
        [Range(0f, 1f)] public float cutNight = 0.6f;
        [Header("The lit air")]
        [Tooltip("The air in the light glows: by day / at night / in a blizzard, when he looks through the whole width of it")] [Range(0f, 1f)] public float airDay = 0.1f;
        [Range(0f, 1f)] public float airNight = 0.12f, airBlizzard = 0.55f;
        [Tooltip("How far up the beam the air glows, m")] [Range(10f, 600f)] public float airUpM = 200f;
        [Header("The old landing glow (CrashWatch)")]
        [Tooltip("Its strength kept while this is on (its own slider's value x this)")] [Range(0f, 1f)] public float oldGlowKeep = 0.15f;
        [Tooltip("The drawn ribbon narrows to the pool's width where it lands")] public bool ribbonFits = false;
    }
}
