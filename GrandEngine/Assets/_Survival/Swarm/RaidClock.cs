using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Swarm
{
    // WATCH-PLAY-1 step 2 (Lead 12-24, Systems' build order): the Watcher's raid has its own clock, outside the sleeper, so the fire going
    // out does not stop it. The gaze calls Begin on "found" and End on "free" (or his death). It works only with SwarmSleeper.WatcherRaid on.
    // The machines it sent leave when he is free: SwarmLeave. The chase waves after the table are not here.
    [System.Serializable]
    public sealed class RaidClockSettings
    {
        [Tooltip("Seconds after found, each wave (Systems' table)")] public float[] atS = { 0f, 22f, 42f, 60f, 75f, 86f, 96f, 103f, 108f };
        [Tooltip("Machines, each wave (Systems' table)")] public int[] machines = { 2, 3, 5, 8, 10, 12, 13, 15, 16 };
        [Tooltip("A wall breaker comes with this wave (0 = none); at most the sleeper's own number alive")] public int breakerWave = 8;
        [Tooltip("At most this many alive at once: a late wave may be smaller")] public int maxAlive = 40;
        [Tooltip("1 = the table; 2 = twice as fast / as big")] public float speed = 1f, size = 1f;
        [Tooltip("Leftover machines leave after, s, with no player and no standing wall in their reach")] [Range(10f, 300f)] public float leaveAfterS = 90f;
        [Tooltip("One that leaves is taken away this far from him if it is not in his picture, m; in his picture only this far, m")] public float goneM = 40f, farM = 150f;
    }

    public sealed class RaidClock : MonoBehaviour
    {
        public static RaidClock I { get; private set; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() { I = null; plain = null; DiedInRaid = null; OnMade = OnPlain = null; }
        // SHEET-LOAD-1: told of its numbers, and of the ones for a raid with no sleeper, as they are made (none listening: as before)
        public static event System.Action<object> OnMade, OnPlain; public static SleeperSettings Plain => plain;
        static SleeperSettings PlainNow() { if (plain == null) { plain = new SleeperSettings(); OnPlain?.Invoke(plain); } return plain; }
        // made on the swarm's own object the first time (a sleeper that arms does it); null while the scene has no swarm
        public static RaidClock Ensure()
        {
            if (I) return I; var rig = SwarmRig.I; if (!rig) return null;
            I = rig.gameObject.AddComponent<RaidClock>(); rig.gameObject.AddComponent<SwarmLeave>(); OnMade?.Invoke(I.settings); return I;
        }
        void OnDestroy() { if (I == this) I = null; }

        public RaidClockSettings settings = new RaidClockSettings();
        public static event System.Action DiedInRaid; // he died while it ran: the clock has ended, the call is over (the gaze lets him go)
        GE.Survival.FireScene.ColdBody body; float lookT = -9f;
        bool Dead { get { if (!body && Time.time - lookT > 1f) { lookT = Time.time; body = FindAnyObjectByType<GE.Survival.FireScene.ColdBody>(); } return body && body.Dying; } }
        public bool Running { get; private set; }
        public int Wave { get; private set; }              // waves sent so far
        public int Waves => Mathf.Min(settings.atS.Length, settings.machines.Length);
        public float NextWaveS => Wave >= Waves ? -1f : Mathf.Max(0f, (settings.atS[Wave] - t) / Speed) + Mathf.Max(0f, holdUntil - Time.time); // -1 = none left
        public SwarmSleeper Source { get; private set; }   // null = the raid is round CalledAt
        public Vector3 CalledAt { get; private set; }
        public int Sent { get; private set; }              // machines sent
        public int Breakers { get; private set; }
        public readonly List<float> WaveTimes = new List<float>(); public readonly List<int> WaveSizes = new List<int>(); // read-outs (gates)
        float t, holdUntil = -99f; float Speed => Mathf.Max(0.05f, settings.speed);
        readonly Dictionary<SwarmSleeper, (float t, int wave)> been = new Dictionary<SwarmSleeper, (float t, int wave)>(); // how far each sleeper's raid got
        static SleeperSettings plain; // the spawn ring and the group shapes where there is no sleeper

        // on "found". Once for each sleeper (SYS-WATCH-1): one that called before goes on where it stopped, also when another called in between; a place with no sleeper starts from the first wave
        public void Begin(SwarmSleeper source, Vector3 calledAt)
        {
            if (!SwarmSleeper.WatcherRaid) { Debug.Log("RAIDCLOCK not started: the switch (SwarmSleeper.WatcherRaid) is off"); return; }
            if (Dead) { Debug.Log("RAIDCLOCK not started: he is dead"); return; }
            if (Running && source == Source) return;
            if (!source || source != Source)
            {
                if (Source) been[Source] = (t, Wave);
                Zero(); if (source && been.TryGetValue(source, out var at)) (t, Wave) = at;
            }
            Source = source; CalledAt = calledAt; Running = true;
            if (source && SwarmRig.I) SwarmRig.I.SiteFinish(); // MAP-READ-1: a map still being read is needed now: no wave on the map of another place
            if (source && SwarmRig.I && SwarmSleeper.MapStays && SwarmRig.I.SiteStale(source.transform.position, false)) SwarmRig.I.SetSite(source.transform.position); // SLEEPER-MAP-1: the land slid under the map that stayed: read it again, as each find did before
            if (!source) { var rig = SwarmRig.I; if (rig) { rig.SetSite(calledAt); rig.FollowPlayer = true; } } // no fire to run at: they come for him
            Debug.Log($"RAIDCLOCK begins at {(source ? source.name : calledAt.ToString())}, wave {Wave + 1} next in {NextWaveS:0.0} s");
        }
        // on "free": no new wave; the living machines hunt what is near, and leave when nothing is (SwarmLeave)
        public void End() { if (!Running) return; Running = false; if (!Source && SwarmRig.I) SwarmRig.I.FollowPlayer = false; /* they go for where he was last, not for him */ Debug.Log($"RAIDCLOCK ends after wave {Wave}: {Sent} sent"); }
        // no wave for this long, and the table waits with it. Counts also while the clock stands
        public void Hold(float seconds) { holdUntil = Mathf.Max(holdUntil, Time.time + seconds); }
        public void Forget(SwarmSleeper s) { been.Remove(s); if (Source == s) { Running = false; Source = null; Zero(); holdUntil = -99f; } } // gates: the sleeper is frozen again
        void Zero() { t = 0f; Wave = 0; Sent = 0; Breakers = 0; WaveTimes.Clear(); WaveSizes.Clear(); }

        void Update()
        {
            if (!Running) return; if (!SwarmSleeper.WatcherRaid) { End(); return; }
            if (Dead) { Debug.Log("RAIDCLOCK he died: he is free"); End(); DiedInRaid?.Invoke(); return; }
            var rig = SwarmRig.I; if (!rig || rig.Host == null || !rig.Host.Ready || !rig.Host.Player) return;
            if (Time.time < holdUntil || Wave >= Waves) return;
            if (t < settings.atS[Wave]) t += Time.deltaTime * Speed;
            if (t < settings.atS[Wave] || !rig.FlowReady) return; // the way map is made anew when the swarm's place changes: a few frames
            Send(rig, rig.Host.Player.transform.position);
        }
        /// <summary>How many machines wave i (from 0) wants now, and the most alive at once: the rows, and with roller.on the rollers' share of them</summary>
        public int Want(int i) => SwarmRig.RaidCount(Mathf.RoundToInt(settings.machines[i] * settings.size));
        public int MostAlive => SwarmRig.RaidCount(settings.maxAlive);
        void Send(SwarmRig rig, Vector3 him)
        {
            var S = Source ? Source.settings : PlainNow(); var centre = Source ? Source.transform.position : CalledAt; var goal = Source ? Source.FireSpot : him;
            int want = Want(Wave), n = Mathf.Min(want, MostAlive - rig.Alive), made = 0;
            Wave++;
            rig.RaidSpawn = true; if (n > 0) made = SwarmWaves.Send(rig, S, centre, goal, n, him, Wave, SwarmSleeper.CueAt);
            rig.RaidSpawn = false; Sent += made; WaveTimes.Add(Time.time); WaveSizes.Add(made); bool br = false;
            if (Wave == settings.breakerWave && SwarmBreaker.All.Count < S.breakersMax)
            {
                var p = SwarmWaves.Spot(rig, S, centre, Random.value * 360f, 8f, him);
                if (p != null) { SwarmBreaker.Make(p.Value, him - p.Value).FromRaid = true; Breakers++; br = true; }
            }
            Debug.Log($"RAIDCLOCK wave {Wave} of {Waves}: {made} of {want} machines{(br ? " and a wall breaker" : "")}, alive {rig.Alive}");
        }
    }

    // a wave and its places, the same for the sleeper's own waves and the raid clock's
    public static class SwarmWaves
    {
        // split into groups of at most groupMax, shared round up to sidesMax sides (a big wave comes from several sides at once); clumps and lines by turns
        public static int Send(SwarmRig rig, SleeperSettings S, Vector3 centre, Vector3 goal, int n, Vector3 player, int turn, System.Action<Vector3> cue)
        {
            int groups = Mathf.Max(1, Mathf.CeilToInt(n / (float)Mathf.Max(1, S.groupMax))), sides = Mathf.Clamp(groups, 1, Mathf.Max(1, S.sidesMax));
            float a0 = Random.value * 360f; int made = 0, left = n;
            for (int gi = 0; gi < groups; gi++)
            {
                int size = Mathf.CeilToInt(left / (float)(groups - gi)); left -= size;
                float side = a0 + (gi % sides) * 360f / sides + Random.Range(-18f, 18f), extra = (gi / sides) * 7f; // more groups on one side come from further back
                var p = Spot(rig, S, centre, side, extra, player); if (p == null) continue;
                made += rig.SpawnGroup(p.Value, goal - p.Value, size, (turn + gi) % 3 == 0 ? SwarmRig.Shape.Line : SwarmRig.Shape.Clump);
                if (gi == 0) cue?.Invoke(p.Value);
            }
            return made;
        }
        // an open reachable spot spawnM out round the centre near this bearing, not near the player
        public static Vector3? Spot(SwarmRig rig, SleeperSettings S, Vector3 centre, float bearingDeg, float extraM, Vector3 player)
        {
            var g = rig.Host.Ground;
            for (int tries = 0; tries < 16; tries++)
            {
                float a = (bearingDeg + (tries == 0 ? 0f : Random.Range(-40f, 40f) * (1f + tries / 8f))) * Mathf.Deg2Rad, r = Random.Range(S.spawnM.x, S.spawnM.y) + extraM;
                var p = centre + new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * r;
                if (!g.Contains(p.x, p.z) || !rig.Reachable(p)) continue;
                var dp = p - player; dp.y = 0f; if (dp.magnitude < S.notNearPlayerM) continue;
                p.y = g.SurfaceHeight(p.x, p.z); return p;
            }
            return null;
        }
    }
}
