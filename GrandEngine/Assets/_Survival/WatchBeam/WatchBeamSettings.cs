using UnityEngine;

namespace GE.Survival.WatchBeam
{
    // WATCH-BEAM-1 (Lead 12-23): the Watcher's gaze lights what it lands on. ONE switch, off: nothing is made.
    [CreateAssetMenu(menuName = "GE/Watch beam settings")]
    public sealed class WatchBeamSettings : ScriptableObject
    {
        [Tooltip("The switch. Off = nothing is made, the world is as before")] public bool on = false;
        [Header("The pool")]
        [Tooltip("The pool's radius on the ground, m (the director 12-23: about 6). The same however far the eye is: the cone's angle follows the distance")] [Range(1f, 60f)] public float radiusM = 6f;
        [Tooltip("LOCKED ON: the light is on him and stays on him (the panel's button, until the game itself locks on)")] public bool onHim = false;
        // the director, 12-24: "I like the light white only. Confirm." Searching and locked. Linear, as the shader takes it
        [Tooltip("White: the Watcher's own search light (CrashWatchSettings)")] public Color white = new Color(0.86f, 0.93f, 1f);
        [Tooltip("Lit strength inside the pool, on all that is in it: him, snow, trees, crates, machines. 1 = the first look (12-24 morning)")] [Range(0f, 6f)] public float litInside = 4f;
        [Tooltip("What each step of it adds, by day / at night (linear light on white snow)")] [Range(0f, 2f)] public float litDay = 0.35f; [Range(0f, 2f)] public float litNight = 0.25f;
        [Tooltip("The soft edge, share of the half width")] [Range(0.02f, 1f)] public float edge = 0.45f;
        [Tooltip("The bright middle: the light has fallen to a third at this share of the half width")] [Range(0.1f, 2f)] public float core = 0.55f;
        [Tooltip("The light left near the rim, share of the middle's")] [Range(0f, 1f)] public float rim = 0.22f;
        [Tooltip("How strongly slopes, bumps, prints and bodies turn light and dark by how they face the eye (0 = flat paint; shadows stay)")] [Range(0f, 1f)] public float relief = 1f;
        [Tooltip("By day: how far the snow turns to the colour (0 none, 1 whole)")] [Range(0f, 1f)] public float dayTint = 0.75f;
        [Tooltip("By day: the snow round the pool darker by this share / the dark ring's outer edge, in half widths")] [Range(0f, 0.8f)] public float daySurround = 0.1f;
        [Range(1.1f, 4f)] public float surroundReach = 1.7f;
        [Tooltip("By day: the pool's own brightness (1 = the snow's, before the light's colour)")] [Range(0.5f, 2f)] public float dayGain = 1.7f;
        [Tooltip("By day: light put on what is darker than snow (him, rock, trees)")] [Range(0f, 1f)] public float dayLift = 0.45f;
        [Tooltip("At night: the light on what the eye sees. It ADDS (night ground is drawn near black, nothing to brighten)")] [Range(0f, 2f)] public float nightLight = 0.5f;
        [Tooltip("By day: shadows and far sides inside the pool are darker than the dimmed world by this share")] [Range(0f, 0.8f)] public float shadowDark = 0.3f;
        [Tooltip("The soft edge of a shadow, m")] [Range(0f, 0.3f)] public float shadowSoftM = 0.04f;
        [Tooltip("The shadow picture's size, pixels each way, over a 15 m square (2048 = 7 mm a pixel, 1024 = 15, 512 = 29, 256 = 59). The soft edge is never narrower than one and a half of its pixels")] public int shadowPx = 1024;
        [Tooltip("ON: footprint walls and his body are lit smoothly. OFF: exactly as the director approved it on 12-24 (flat triangles in the prints, ragged patches on him); his call")] public bool smooth = true;
        [Tooltip("Only with the line above ON. OFF: the footprints alone are smoothed; he, the machines and all else are lit exactly as approved on 12-24")] public bool smoothBody = true;
        [Header("The day dims while he is found (the director 12-23: agree with A)")]
        [Tooltip("While the gaze is on him the whole view darkens by this share; the pool does not")] [Range(0f, 0.9f)] public float foundDim = 0.45f;
        [Tooltip("Seconds to darken / to come back")] [Range(0.05f, 10f)] public float foundInS = 0.8f;
        [Range(0.05f, 10f)] public float foundOutS = 2.5f;
        [Header("Fog")]
        [Tooltip("The share of the pool that cuts through the fog, by day / at night. A blizzard takes this away")] [Range(0f, 1f)] public float cutDay = 0.6f;
        [Range(0f, 1f)] public float cutNight = 0.6f;
        [Header("The lit air")]
        [Tooltip("The air in the light glows: by day / at night / in a blizzard, when he looks through the whole width of it")] [Range(0f, 1f)] public float airDay = 0.03f;
        [Range(0f, 1f)] public float airNight = 0.12f, airBlizzard = 0.55f;
        [Tooltip("The same in a blizzard from near or inside the light (the line above is from afar)")] [Range(0f, 1f)] public float airBlizzardNear = 0.12f;
        [Tooltip("The SHAFT: the same air seen from outside, from 60 m off and more (nearer than 15 m it is the line above). It carries the light where the small pool is too flat to see. By day / at night; a blizzard keeps its own")] [Range(0f, 1f)] public float shaftDay = 0.6f;
        [Range(0f, 1f)] public float shaftNight = 0.5f;
        [Tooltip("The shaft is never thinner than this on screen, degrees (12 m is 0.7 degrees at 1000 m)")] [Range(0f, 3f)] public float shaftMinDeg = 1.8f;
        [Tooltip("The shaft is this much brighter from 900 m and more, by day / at night (none nearer than 150 m)")] [Range(1f, 5f)] public float farDay = 1.5f;
        [Range(1f, 5f)] public float farNight = 2f;
        [Tooltip("How far up the beam the air glows, m (it thins out from a third of this)")] [Range(10f, 2000f)] public float airUpM = 2500f;
        [Header("Lock-on (the director 12-23): while the Watcher searches nothing here is drawn or changed; the light is only for the lock")]
        [Tooltip("Seconds for the light to narrow from the search's landing onto him, while the search ribbon fades / to fade away on release")] [Range(0.05f, 5f)] public float lockInS = 1f;
        [Range(0.05f, 5f)] public float lockOutS = 1f;
        [Header("Something between him and the eye (a wall, a roof, rock, a hill): the lock light goes out")]
        public bool blocker = true;
        [Tooltip("Seconds for the light to go out / to come back")] [Range(0.05f, 5f)] public float blockS = 0.4f;
        [Tooltip("Under a roof this near over his head the view does not dim, m")] [Range(1f, 100f)] public float roofM = 30f;
        [Header("TEST, off: it locks on by itself when he stands in the search light, and lets go when he gets out of the pool")]
        public bool autoLock = false;
        [Tooltip("Seconds he must be in the search light. The search sweeps over him fast (about a second a pass near the crash site): long times never lock")] [Range(0f, 10f)] public float autoInS = 0.3f;
        [Tooltip("In the search light = this near the middle of its beam, share of its half width (its edge is too faint to see)")] [Range(0.1f, 1f)] public float autoShare = 0.7f;
        [Tooltip("Seconds he must be outside the pool before it lets go")] [Range(0f, 20f)] public float autoOutS = 3f;
        [Tooltip("Self-lock only: how fast the light can follow him, m/s (on hard ground he walks 2.6 and sprints 4.6; in deep snow 1.8 and 2.8). It stops while a hill hides him from the eye")] [Range(1f, 5f)] public float followMps = 2.3f; // Systems, WATCH-PLAY-1 build order
    }
}
