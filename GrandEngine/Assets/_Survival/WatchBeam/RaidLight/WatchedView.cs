using GE.Survival.Camp;
using GE.Survival.One;
using GE.Survival.Swarm;
using GE.Survival.Terrain;
using GE.Survival.WatchGaze;
using GE.Survival.WeatherLook;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GE.Survival.WatchBeam.RaidLight
{
    // RAID-LIGHT-1, a try (director 12-24: "reduce the visibility only when we are being watched, so we dont see where enemy spawn").
    // While the gaze is Locked on him the world's own fog comes in to viewM and the world's own snow thickens; lost, it opens again, slower.
    // Only the picture: the weather, the cold and the machines' own senses are as they were. The waves' ring moves out behind it.
    // By night the world's fog is nearer than this already: nothing changes then. OFF by default.
    [DefaultExecutionOrder(6950)] // after every fog writer (6100, 6150, 6200) and the gaze (6900), before what reads the fog for the light and the Watcher (7000, 7100)
    public sealed class WatchedView : MonoBehaviour
    {
        [Tooltip("THE switch of the try")] public bool on = false;
        [Tooltip("Nothing is seen further than this while he is watched, m")] [Range(20f, 150f)] public float viewM = 60f;
        [Tooltip("The fog starts at this share of it")] [Range(0f, 0.9f)] public float clearShare = 0.25f;
        [Tooltip("Closes in over this, s; opens over this, s")] public float closeS = 4f, openS = 12f;
        [Tooltip("The snow in the air goes to that of this snowfall, cm an hour (the look only; under 0 = as it is)")] public float snowCmH = 4f;
        [Tooltip("The waves' ring while the raid is on, m from the sleeper")] public bool moveRing = true; public Vector2 ringM = new Vector2(70f, 90f);

        public static WatchedView I { get; private set; } static bool hooked;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() { I = null; hooked = false; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)] static void Install() { if (!hooked) { hooked = true; SceneManager.sceneLoaded += Loaded; } Attach(); }
        static void Loaded(Scene s, LoadSceneMode m) => Attach();
        static void Attach() { if (!I && GazeRig.SwitchedOn) I = new GameObject("The view closes in while watched (RAID-LIGHT-1, a try)").AddComponent<WatchedView>(); }

        public float Share { get; private set; } // 0 open .. 1 closed in
        DayFog fog; FarLand far; OneRig one; bool snowing; SwarmSleeper ringOf; Vector2 ringWas; SwarmRig mapOf; float mapWas;
        void LateUpdate()
        {
            var g = GazeRig.I; bool seen = on && g && g.Ready && g.State == GazeState.Locked;
            Share = Mathf.MoveTowards(Share, seen ? 1f : 0f, Time.deltaTime / Mathf.Max(0.05f, seen ? closeS : openS));
            Ring(); Snow();
            if (Share <= 0f || !RenderSettings.fog || RenderSettings.fogMode != FogMode.Linear) return;
            if (!fog) fog = FindAnyObjectByType<DayFog>(); if (!fog || !fog.On) return; // the day fog writes both ends anew every frame; without it this would add up
            float k = Mathf.SmoothStep(0f, 1f, Share), s0 = RenderSettings.fogStartDistance, e0 = RenderSettings.fogEndDistance; if (e0 <= viewM) return;
            // even in how thick the air is (one over the distance), so it closes at a steady pace instead of all at the end
            float e = 1f / Mathf.Lerp(1f / e0, 1f / viewM, k), s = 1f / Mathf.Lerp(1f / Mathf.Max(1f, s0), 1f / Mathf.Max(1f, viewM * clearShare), k);
            RenderSettings.fogStartDistance = Mathf.Min(s, e - 1f); RenderSettings.fogEndDistance = e;
            if (!far) far = FindAnyObjectByType<FarLand>(); if (far) far.SetFogMax(Mathf.Lerp(far.FogMax < 0f ? 1f : far.FogMax, 1f, k)); // its own haze cap would leave the peaks standing in the fog
        }
        void Snow()
        {
            if (Share <= 0f || snowCmH < 0f) { if (snowing) { SnowIntensity.ForceFallCmH = -1f; snowing = false; } return; }
            if (!one) one = FindAnyObjectByType<OneRig>(); var w = one && one.Snow ? one.Snow.Weather : null; if (w == null || (!snowing && SnowIntensity.ForceFallCmH >= 0f)) return;
            snowing = true; SnowIntensity.ForceFallCmH = Mathf.Lerp(w.FallCmPerHour, Mathf.Max(w.FallCmPerHour, snowCmH), Share);
        }
        // the swarm's way map (128 m wide) ends 64 m from the sleeper: a ring further out finds no place and the wave is empty, so the map grows with it
        void Ring()
        {
            var rc = RaidClock.I; var rig = SwarmRig.I; bool want = on && moveRing && rc && rc.Running && rc.Source && rig;
            // the map changes only while no pile stands on it (a pile keeps cells of it): until then the ring stays as it was too
            if (want && ringOf != rc.Source && rig.Piles == 0)
            {
                RingBack(); ringOf = rc.Source; ringWas = ringOf.settings.spawnM; mapOf = rig; mapWas = rig.settings.windowM;
                ringOf.settings.spawnM = ringM; rig.settings.windowM = Mathf.Max(mapWas, 2f * (ringM.y + 10f)); if (rig.settings.windowM > mapWas) rig.SetSite(rig.Site);
            }
            else if (want && ringOf == rc.Source) ringOf.settings.spawnM = ringM; // live
            else if (!want && (ringOf || mapOf) && (!mapOf || mapOf.Piles == 0)) RingBack();
        }
        void RingBack()
        {
            if (ringOf) ringOf.settings.spawnM = ringWas; if (mapOf && mapOf.settings.windowM != mapWas) { mapOf.settings.windowM = mapWas; mapOf.SetSite(mapOf.Site); } ringOf = null; mapOf = null;
        }
        void OnDisable() { RingBack(); if (snowing) SnowIntensity.ForceFallCmH = -1f; snowing = false; Share = 0f; }
        void OnDestroy() { if (I == this) I = null; }
    }
}
