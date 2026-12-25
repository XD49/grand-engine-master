using System.Collections.Generic;
using GE.Survival.Swarm;
using UnityEngine;

namespace GE.Survival.WatchGaze
{
    // WATCH-GAZE step 2 (Lead 12-24; Systems' build order): a core's beat calls the gaze. Only while he is free: a beat while he is
    // found, or while the gaze is already coming, does nothing. The fire out before the gaze has settled: the call is taken back.
    // After "found" the fire no longer matters. A carried or dropped core is silent.
    // It listens to SwarmSleeper.Beat (the raider coder's hook). Any other pulse source (a test key) calls Beat() itself.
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
        System.Func<bool> lit; bool mine, hooked, hooked2; float calledT = -1f;

        // a beat at a place. stillLit: asked each frame until the gaze settles; false = the call is taken back (null: never)
        public bool Beat(Vector3 at, System.Func<bool> stillLit = null, SwarmSleeper source = null)
        {
            Beats++;
            if (Dead) { Unheard++; return false; } // the eye does not find a dead man (the raid clock refuses to start while he lies dead)
            if (!Gaze || !Gaze.Ready || !Gaze.Free || !Gaze.Call(at)) { Unheard++; return false; }
            Taken++; mine = true; lit = stillLit; Source = source; CalledAt = at; calledT = Time.time; FoundAfterS = -1f;
            Debug.Log($"WATCHGAZE a beat at ({at.x:0},{at.z:0}) calls the gaze"); return true;
        }
        // ---- the raid clock (Swarm/RaidClock, the raider coder's): found starts it, free ends it, a flash holds it ----
        public bool RaidOn => Gaze && Gaze.Ready && Gaze.S && (Gaze.Host is FieldGazeHost ? Gaze.S.raidOnField : Gaze.S.raidInCrash || (Gaze.S.raidAtSleepers && SwarmSleeper.All.Count > 0));
        bool raidWas;
        void Raid()
        {
            bool on = RaidOn; if (on) SwarmSleeper.WatcherRaid = true; else if (raidWas) { SwarmSleeper.WatcherRaid = false; if (RaidClock.I) RaidClock.I.End(); } // the switch goes off at each Play: set each frame
            raidWas = on;
        }
        void OnSleeperBeat(SwarmSleeper s, Vector3 at, bool fireLit) { if (!s || s.Taken || s.Dropped) { Silent++; return; } var src = s; Beat(s.transform.position, () => src && src.FireLit, s); }
        void OnEnable() { SwarmSleeper.Beat += OnSleeperBeat; SwarmSleeper.Blasted += OnBlast; RaidClock.DiedInRaid += OnDied; }
        // the raid's other ends (raider coder, d0a910593): the core's last blast blinds the eye free; his death lets him go
        void OnBlast(SwarmSleeper s) { if (RaidOn && Gaze) Gaze.Blind(true); }
        void OnDied() { if (Gaze) Gaze.LetGo(); }
        GE.Survival.FireScene.ColdBody body; float bodyT = -9f; bool Dead { get { if (!body && Time.time - bodyT > 1f) { bodyT = Time.time; body = FindAnyObjectByType<GE.Survival.FireScene.ColdBody>(); } return body && body.Dying; } }
        void OnDisable() { SwarmSleeper.Beat -= OnSleeperBeat; SwarmSleeper.Blasted -= OnBlast; RaidClock.DiedInRaid -= OnDied; if (raidWas) { SwarmSleeper.WatcherRaid = false; if (RaidClock.I) RaidClock.I.End(); } }
        void Update()
        {
            if (!Gaze) return; Raid();
            if (!hooked)
            {
                hooked = true;
                Gaze.OnFound += at => { if (RaidOn && (Source || Gaze.Host is FieldGazeHost || Gaze.S.raidInCrash)) { // SLEEPER-1: in the crash world a raid needs a sleeper that called, unless raidInCrash is on
                    var c = RaidClock.Ensure(); if (c) c.Begin(Source, Source ? Source.transform.position : at); } };
                Gaze.OnFreed += () => { if (RaidClock.I) RaidClock.I.End(); };
                Gaze.OnBlinded += () => { if (RaidOn && RaidClock.I) RaidClock.I.Hold(Gaze.S.blindS); };
            }
            if (!hooked2) { hooked2 = true; Gaze.OnFound += _ => { if (calledT >= 0f) { FoundAfterS = Time.time - calledT; calledT = -1f; Debug.Log($"WATCHGAZE found {FoundAfterS:0.0} s after the beat"); } }; }
            if (!mine) return;
            if (Gaze.State != GazeState.Turning && Gaze.State != GazeState.Holding) { mine = false; return; }
            if (lit != null && !lit()) { mine = false; calledT = -1f; if (Gaze.CallOff()) { TakenBack++; Debug.Log("WATCHGAZE the fire went out before it settled: the call is taken back"); } }
        }
    }
}
