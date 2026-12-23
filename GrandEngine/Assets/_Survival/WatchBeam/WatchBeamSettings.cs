using UnityEngine;

namespace GE.Survival.WatchBeam
{
    // WATCH-BEAM-1 (Lead 12-23): the Watcher's gaze lights what it lands on. ONE switch, off: nothing is made.
    public enum BeamColour { White, Yellow, Orange, Blue }
    [CreateAssetMenu(menuName = "GE/Watch beam settings")]
    public sealed class WatchBeamSettings : ScriptableObject
    {
        [Tooltip("The switch. Off = nothing is made, the world is as before")] public bool on = false;
        [Header("The pool")]
        [Tooltip("The pool's radius on the ground, m (the director 12-23: about 6). The same however far the eye is: the cone's angle follows the distance")] [Range(1f, 60f)] public float radiusM = 6f;
        [Tooltip("TEST: the pool lands on him and stays on him (until the following gaze exists)")] public bool onHim = false;
        [Tooltip("The colour's switch")] public BeamColour pick = BeamColour.Yellow;
        // linear values, as the shader takes them
        [Tooltip("White: the Watcher's own eye today (CrashWatchSettings.eyeColour)")] public Color white = new Color(0.86f, 0.93f, 1f);
        public Color yellow = new Color(1f, 0.62f, 0.2f);
        [Tooltip("Orange: the machines' eyes. Swarm/SwarmRig.cs, eyeMat's glow (2.4, 0.8, 0.22), brought down to 1")] public Color orange = new Color(1f, 0.3333f, 0.0917f);
        public Color blue = new Color(0.22f, 0.5f, 1f);
        public Color Colour => pick == BeamColour.White ? white : pick == BeamColour.Orange ? orange : pick == BeamColour.Blue ? blue : yellow;
        [Tooltip("The soft edge, share of the half width")] [Range(0.02f, 1f)] public float edge = 0.3f;
        [Tooltip("By day: how far the snow turns to the colour (0 none, 1 whole)")] [Range(0f, 1f)] public float dayTint = 0.75f;
        [Tooltip("By day: the snow round the pool darker by this share / the dark ring's outer edge, in half widths")] [Range(0f, 0.8f)] public float daySurround = 0.35f;
        [Range(1.1f, 4f)] public float surroundReach = 1.7f;
        [Tooltip("By day: the pool's own brightness (1 = the snow's, before it turns amber)")] [Range(0.5f, 2f)] public float dayGain = 1.2f;
        [Tooltip("By day: light put on what is darker than snow (him, rock, trees)")] [Range(0f, 1f)] public float dayLift = 0.45f;
        [Tooltip("At night: the light on what the eye sees. It ADDS (night ground is drawn near black, nothing to brighten)")] [Range(0f, 2f)] public float nightLight = 0.5f;
        [Tooltip("Faces turned from the eye keep this share of the light")] [Range(0f, 1f)] public float backShare = 0.25f;
        [Header("The day dims while he is found (the director 12-23: agree with A)")]
        [Tooltip("While the gaze is on him the whole view darkens by this share; the pool does not")] [Range(0f, 0.9f)] public float foundDim = 0.45f;
        [Tooltip("Seconds to darken / to come back")] [Range(0.05f, 10f)] public float foundInS = 0.8f;
        [Range(0.05f, 10f)] public float foundOutS = 2.5f;
        [Header("Fog")]
        [Tooltip("The share of the pool that cuts through the fog, by day / at night. A blizzard takes this away")] [Range(0f, 1f)] public float cutDay = 0.6f;
        [Range(0f, 1f)] public float cutNight = 0.6f;
        [Header("The lit air")]
        [Tooltip("The air in the light glows: by day / at night / in a blizzard, when he looks through the whole width of it")] [Range(0f, 1f)] public float airDay = 0.1f;
        [Range(0f, 1f)] public float airNight = 0.12f, airBlizzard = 0.55f;
        [Tooltip("The SHAFT: the same air seen from outside, from 60 m off and more (nearer than 15 m it is the line above). It carries the light where the small pool is too flat to see. By day / at night; a blizzard keeps its own")] [Range(0f, 1f)] public float shaftDay = 0.6f;
        [Range(0f, 1f)] public float shaftNight = 0.5f;
        [Tooltip("The shaft is never thinner than this on screen, degrees (12 m is 0.7 degrees at 1000 m)")] [Range(0f, 3f)] public float shaftMinDeg = 1.2f;
        [Tooltip("How far up the beam the air glows, m (it thins out from a third of this)")] [Range(10f, 2000f)] public float airUpM = 800f;
        [Header("The search beam's old look (CrashWatch, its Play copy only)")]
        [Tooltip("Its strength kept while this is on (its own slider's value x this)")] [Range(0f, 1f)] public float oldGlowKeep = 0.15f;
        [Tooltip("The search ribbon narrows to the pool's width where it lands (it is away while the test switch is on)")] public bool ribbonFits = true;
        [Tooltip("The search ribbon takes the shaft's colour while they share a line")] public bool ribbonTint = true;
    }
}
