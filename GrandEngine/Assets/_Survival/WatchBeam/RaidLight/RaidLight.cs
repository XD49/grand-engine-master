using GE.Survival.Swarm;
using GE.Survival.WatchGaze;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GE.Survival.WatchBeam.RaidLight
{
    // RAID-LIGHT-1 (director 12-24: "the enemy should follow the watcher spotlight .. and the raid spawn should follow the spotlight";
    // the Lead's order and rulings 12-25). The fire comes first: while he is at the sleeper the raid is as it was. Once the core is taken,
    // or he is more than fromM from the sleeper, the raid's machines and wall breakers head for the spot of the Watcher's light (on him,
    // where it lost him, or searching), and new waves come from the sleeper's edge on the side of the light. The swarm's way map (128 m
    // wide) moves along. The rule that a machine goes for him within the swarm's own reach is not touched. follow off = nothing happens.
    [DefaultExecutionOrder(6950)] // after the gaze has moved the light (6900); the swarm reads it in its next frame
    public sealed class RaidLight : MonoBehaviour
    {
        [Tooltip("THE switch: off = the raid as it was")] public bool follow = true;
        [Tooltip("The second switch: new waves come from round the light, not from the sleeper's edge on its side")] public bool spawnAtLight = false;
        [Tooltip("The light pulls the raid once he is more than this from the sleeper, m (or the core is taken). It lets go 5 m nearer")] [Range(5f, 80f)] public float fromM = 30f;
        [Tooltip("The way map moves when the light is this far from its middle, m")] [Range(8f, 48f)] public float recentreM = 24f;
        const float RingMaxM = 90f; // the light further from the sleeper than this: the ring slides after it, or its spots are off the way map and the wave is empty

        public static RaidLight I { get; private set; } static bool hooked;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() { I = null; hooked = false; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)] static void Install() { if (!hooked) { hooked = true; SceneManager.sceneLoaded += Loaded; } Attach(); }
        static void Loaded(Scene s, LoadSceneMode m) => Attach();
        static void Attach() { if (!I && GazeRig.SwitchedOn) I = new GameObject("Raid follows the light (RAID-LIGHT-1)").AddComponent<RaidLight>(); }
        void OnEnable() { RaidClock.Side = Where; }
        void OnDisable() { if (RaidClock.Side == Where) RaidClock.Side = null; LetGo(); }
        void OnDestroy() { if (I == this) I = null; }

        public Vector3? Spot { get; private set; }  // where the raid goes now; null = the raid is as it was
        public int Recentres { get; private set; }  // read-outs
        bool away, homeDue; // homeDue: the map is still to go back to the sleeper (a pile stands on it)

        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
        // the light's spot while it is on him, on the spot where it lost him, or searching. Blinded: the last spot it had
        Vector3? Light()
        {
            var g = GazeRig.I; if (!g || !g.Ready || !g.Found) return null;
            switch (g.State) { case GazeState.Locked: case GazeState.Lost: case GazeState.Searching: return g.LandAt; case GazeState.Blind: return Spot ?? g.LostAt; default: return null; }
        }
        void Update()
        {
            var rc = RaidClock.I; var rig = SwarmRig.I; bool on = follow && rc && rc.Running && rc.Source && rig && rig.Host != null && rig.Host.Player;
            if (on)
            {
                float d = Flat(rig.Host.Player.transform.position - rc.Source.transform.position).magnitude; away = d > (away ? fromM - 5f : fromM);
                on = away || rc.Source.Taken || rc.Source.Dropped;
            }
            else away = false;
            if (homeDue && Spot == null) Home();
            var at = on ? Light() : null;
            if (at == null) { LetGo(); return; }
            if (Spot == null) Debug.Log($"RAIDLIGHT the raid follows the light, {Flat(at.Value - rc.Source.transform.position).magnitude:0} m from the sleeper");
            Spot = at; homeDue = false; var off = Flat(at.Value - rig.Site);
            if (off.sqrMagnitude > recentreM * recentreM && rig.Piles == 0) { rig.SetSite(at.Value); Recentres++; } // a pile keeps cells of this map: it waits until none stands
            rig.FollowPlayer = false; rig.Target = at.Value;
            foreach (var b in SwarmBreaker.All) if (b && b.FromRaid && b.Now != SwarmBreaker.State.Dead) b.LeaveTo = at;
        }
        // back to the raid as it was: the sleeper's own goal and map
        void LetGo()
        {
            if (Spot == null) return; Spot = null; foreach (var b in SwarmBreaker.All) if (b) b.LeaveTo = null;
            var rc = RaidClock.I; var rig = SwarmRig.I; if (!rc || !rc.Source || !rig) return;
            rig.Target = rc.Source.FireSpot; homeDue = true; Home();
            Debug.Log("RAIDLIGHT the raid is the fire's again");
        }
        void Home() // the map back to the sleeper; a pile keeps cells of this map, so it waits until none stands
        {
            var rc = RaidClock.I; var rig = SwarmRig.I; if (!rc || !rc.Source || !rig) { homeDue = false; return; }
            if (rig.Piles > 0) return; homeDue = false; if (Flat(rig.Site - rc.Source.transform.position).sqrMagnitude > 1f) rig.SetSite(rc.Source.transform.position);
        }
        // the raid clock asks at each wave
        (Vector3, Vector3, float?)? Where(SwarmSleeper s)
        {
            if (Spot == null) return null; var at = Spot.Value; if (spawnAtLight) return (at, at, null);
            var d = Flat(at - s.transform.position); float m = d.magnitude; if (m < 1f) return null; d /= m;
            var c = s.transform.position; if (m > RingMaxM) c = at - d * RingMaxM; c.y = at.y;
            return (c, at, Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg);
        }
    }
}
