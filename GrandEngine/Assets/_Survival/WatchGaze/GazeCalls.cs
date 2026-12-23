using System.Collections.Generic;
using GE.Survival.Swarm;
using UnityEngine;

namespace GE.Survival.WatchGaze
{
    // WATCH-GAZE step 2 (Lead 12-24; Systems' build order): a core's beat calls the gaze. Only while he is free: a beat while he is
    // found, or while the gaze is already coming, does nothing. The fire out before the gaze has settled: the call is taken back.
    // After "found" the fire no longer matters. A carried or dropped core is silent.
    // It reads the sleepers' public beat counter each frame (Swarm/ has no beat event yet; no edit there). Any other pulse source
    // (a test key, a core in another scene) calls Beat() itself.
    public sealed class GazeCalls : MonoBehaviour
    {
        public GazeRig Gaze;
        public int Beats { get; private set; }      // every beat heard
        public int Taken { get; private set; }      // beats that called the gaze
        public int Unheard { get; private set; }    // beats that did nothing (he is found, or it is already coming, or blind)
        public int Silent { get; private set; }     // beats of a carried or dropped core
        public int TakenBack { get; private set; }  // calls taken back: the fire went out before it settled
        public float FoundAfterS { get; private set; } = -1f; // the last call: seconds from the beat to "found"
        public Vector3 CalledAt { get; private set; }
        public SwarmSleeper Source { get; private set; }
        System.Func<bool> lit; bool mine, hooked; float calledT = -1f;
        readonly Dictionary<SwarmSleeper, int> seen = new Dictionary<SwarmSleeper, int>();

        // a beat at a place. stillLit: asked each frame until the gaze settles; false = the call is taken back (null: never)
        public bool Beat(Vector3 at, System.Func<bool> stillLit = null, SwarmSleeper source = null)
        {
            Beats++;
            if (!Gaze || !Gaze.Ready || !Gaze.Free || !Gaze.Call(at)) { Unheard++; return false; }
            Taken++; mine = true; lit = stillLit; Source = source; CalledAt = at; calledT = Time.time; FoundAfterS = -1f;
            Debug.Log($"WATCHGAZE a beat at ({at.x:0},{at.z:0}) calls the gaze"); return true;
        }
        void Update()
        {
            if (!Gaze) return;
            if (!hooked) { hooked = true; Gaze.OnFound += _ => { if (calledT >= 0f) { FoundAfterS = Time.time - calledT; calledT = -1f; Debug.Log($"WATCHGAZE found {FoundAfterS:0.0} s after the beat"); } }; }
            foreach (var s in SwarmSleeper.All)
            {
                if (!s) continue; if (!seen.TryGetValue(s, out int n)) { seen[s] = s.Pulses; continue; }
                if (s.Pulses == n) continue; seen[s] = s.Pulses; if (s.Pulses < n) continue; // frozen again
                if (s.Taken || s.Dropped) { Silent++; continue; }
                var src = s; Beat(s.transform.position, () => src && src.FireLit, s);
            }
            if (!mine) return;
            if (Gaze.State != GazeState.Turning && Gaze.State != GazeState.Holding) { mine = false; return; }
            if (lit != null && !lit()) { mine = false; calledT = -1f; if (Gaze.CallOff()) { TakenBack++; Debug.Log("WATCHGAZE the fire went out before it settled: the call is taken back"); } }
        }
    }
}
