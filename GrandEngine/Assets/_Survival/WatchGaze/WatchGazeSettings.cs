using UnityEngine;

namespace GE.Survival.WatchGaze
{
    // WATCH-GAZE (Lead 12-24, Systems' SYS-WATCH-1 v6): the Watcher's gaze. ONE switch, off: nothing is made, the world is as before.
    // Every number is a start value (Systems' v6); the balance is the director's.
    [CreateAssetMenu(menuName = "GE/Watch gaze settings")]
    public sealed class WatchGazeSettings : ScriptableObject
    {
        [Tooltip("The switch (watcherRaid). Off = nothing is made")] public bool on = false;
        [Header("The gaze")]
        [Tooltip("Crouching: the two points of him the eye must see, m over his feet (standing they are 1.6 and 0.9)")] public float crouchHeadM = 1.1f, crouchBodyM = 0.6f;
        [Tooltip("Turn speed, degrees a second")] [Range(5f, 60f)] public float turnDegS = 15f;
        [Tooltip("Settle time on the called place, s")] [Range(0f, 15f)] public float settleS = 5f;
        [Tooltip("SYS-WATCH-1 (director approved, Lead 12-24): \"found\" comes about this long after the call, s. The hold on the called place is stretched to reach it; 0 = turn and settle only")] [Range(0f, 20f)] public float foundAfterS = 10f;
        [Tooltip("Light width when locked, m (decided: the 6 m pool)")] [Range(6f, 120f)] public float lockedWidthM = 12f;
        [Tooltip("Light width when searching, m (decided; the crash world takes its own approved ribbon's)")] [Range(12f, 240f)] public float searchWidthM = 160f;
        [Tooltip("Seconds to narrow onto him / to open again")] [Range(0.05f, 5f)] public float narrowS = 1f;
        [Tooltip("Follow speed, m a second")] [Range(1f, 5f)] public float followMs = 2.3f;
        [Tooltip("Stays on the lost spot, s (proposal)")] [Range(0f, 15f)] public float lostStayS = 5f;
        [Tooltip("Search reach round the lost spot, m")] [Range(20f, 200f)] public float searchReachM = 80f;
        [Tooltip("Search speed, m a second")] [Range(2f, 40f)] public float searchMs = 10f;
        [Tooltip("In the open in the search light before it locks on again, s")] [Range(0f, 10f)] public float relockS = 3f;
        [Tooltip("Sight checks a second")] [Range(1f, 30f)] public float sightHz = 4f;
        [Header("Wanted (0 = free)")]
        [Range(10f, 100f)] public float wantedFound = 60f;
        [Tooltip("Rise, seen well, each s")] [Range(0f, 3f)] public float riseWell = 0.4f;
        [Tooltip("Fall, seen poorly, each s")] [Range(0f, 5f)] public float fallPoor = 1f;
        [Tooltip("Fall, not seen, each s")] [Range(0f, 10f)] public float fallNot = 2f;
        [Tooltip("A new lock adds (proposal)")] [Range(0f, 40f)] public float lockAdds = 10f;
        [Header("Flash")]
        [Tooltip("Eye blind, s")] [Range(2f, 30f)] public float blindS = 10f;
        [Tooltip("Rest: it cannot be blinded again for, s")] [Range(0f, 60f)] public float blindRestS = 20f;
        [Tooltip("Blind: the light keeps this share of its strength and drifts this fast, m a second")] [Range(0f, 1f)] public float blindPale = 0.35f;
        [Range(0f, 20f)] public float blindDriftMs = 4f;
        [Header("A field with no Watcher (the siege): a bare eye point, no body")]
        [Tooltip("The eye: this far from the start / this high above it, m; from this side, degrees from north")] public float fieldEyeAwayM = 2200f;
        public float fieldEyeUpM = 1000f, fieldEyeYawDeg = 270f;
        [Tooltip("Its own slow search there: swings this far to each side, degrees / one swing there and back, s")] public float fieldSweepDeg = 3f;
        public float fieldSweepS = 50f;
        [Header("Test only")]
        [Tooltip("Insert: call it to where he stands. Delete: a flash. Page Down: let him go")] public bool testKeys = true;
        [Tooltip("One line: the state, wanted, how well he is seen")] public bool readout = true;
        [Tooltip("The raid clock (the raider coder's RaidClock): found starts Systems' nine waves, free ends them, a flash holds them; a beat itself makes no machines (SwarmSleeper.WatcherRaid). On a field with sleepers (the siege)")] public bool raidOnField = true;
        [Tooltip("The same in the crash world, where there is no sleeper: the waves come round the place it was called to. OFF: never run there, and the crash night has its own rules")] public bool raidInCrash = false;
        [Tooltip("SLEEPER-1 (Lead 12-24): in the crash world a sleeper that calls the Watcher starts the raid clock there (the Watcher's raid: the core is silent, no 150 m escape). raidInCrash stays for a call with no sleeper")] public bool raidAtSleepers = true;
    }
}
