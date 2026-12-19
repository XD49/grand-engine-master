using GE.Survival.Core;
using GE.Survival.FireScene;
using GE.Survival.One;
using GE.Survival.Swarm;
using UnityEngine;

namespace GE.Survival.Loop.Siege
{
    // SIEGE-JOIN (Lead 12-19, JOB 3): Survival_SiegePlay's own rules, on Coder 4's swarm field.
    //   two sleepers, each with its own unlit fire and log pile: A with its back to the plateau's rock face, B on the open flat 60 m off.
    //   His start is about the same distance from both. Only the lit one pulses (a sleeper thaws only by the fire at its own face);
    //   the one whose face warms owns the swarm (its flow window and target), so the waves come at the lit one only.
    //   The core goes into the pack (the "core" row). Death = wake at the start; what he dropped stays where he fell.
    [DefaultExecutionOrder(-200)]
    public sealed class SiegeRules : MonoBehaviour
    {
        public Vector3 start = new Vector3(-18f, 0f, -4f); public float startYaw = 60f;
        public SwarmSleeper A, B;
        public SwarmSleeper Lit { get; private set; }
        public int Switches { get; private set; }
        public Vector3 StartAt { get; private set; }
        SwarmHost host; OneRig one; ColdBody cb; LoopInventory inv; SwarmLife life; bool placed; int deaths = -1; float lostUntil = -1f;
        public int LostAfterWake { get; private set; }

        void Update()
        {
            if (!host) { host = FindAnyObjectByType<SwarmHost>(); one = FindAnyObjectByType<OneRig>(); cb = FindAnyObjectByType<ColdBody>(); inv = FindAnyObjectByType<LoopInventory>(); life = FindAnyObjectByType<SwarmLife>(); }
            if (!host || !host.Ready || !host.Player || one == null || one.Move == null) return;
            if (!placed)
            {
                placed = true; var p = start; p.y = host.Ground.SurfaceHeight(p.x, p.z); StartAt = p;
                host.Player.Place(p, startYaw); if (host.Camera) host.Camera.ResetView(startYaw); // not MoveRig.Place: its body is not up on the first frames
                if (cb) cb.WakeAt = () => (StartAt, startYaw); // death = wake at the start
                Debug.Log($"SIEGE start {p}: sleeper A (bank) {Flat(p - A.transform.position):0} m, sleeper B (open) {Flat(p - B.transform.position):0} m");
            }
            // death = wake at the start: the swarm loses him there for its chase memory and a little more (else the chasers follow him
            // the 35 m and tear him down again as he wakes: a death loop). Only while no core is carried.
            if (false && cb && life) // SWARM-1d fix 51fb34c1 (Coder 4) loses him on a fall itself: this stays off
            {
                if (deaths < 0) deaths = cb.Deaths;
                bool carried = (A && A.Taken && !A.Escaped) || (B && B.Taken && !B.Escaped);
                if (cb.Deaths != deaths) { deaths = cb.Deaths; if (!carried) { lostUntil = Time.time + life.settings.chaseS + 2f; life.Lost = true; LostAfterWake++; Debug.Log("SIEGE woke at the start: the swarm loses him for " + (life.settings.chaseS + 2f).ToString("0") + " s"); } }
                if (lostUntil > 0f && Time.time > lostUntil) { lostUntil = -1f; if (!carried && !(A && A.Escaped) && !(B && B.Escaped)) life.Lost = false; }
            }
            foreach (var s in new[] { A, B })
            {
                if (!s) continue;
                if (s.GiveCore == null && inv && inv.Inv != null) s.GiveCore = () => inv.Inv.Add("core", "core") >= 0;
                // CORE-DROP (f027c1c4): the core fell with him: its pack row goes (exactly one core: ice, back/pack, or snow)
                if (s.LoseCore == null && inv && inv.Inv != null) s.LoseCore = () => { while (inv.Inv.CountOf("core") > 0 && inv.TakeOne("core") != null) { } };
                // SWARM-1d: the sleepers pick their leader themselves (SwarmSleeper.All: the most thawed leads); this only watches it
                if (s.Leads && s != Lit && (s.Thaw > 0f || s.Taken)) { Lit = s; Switches++; Debug.Log($"SIEGE the swarm now answers {s.name} (face {s.FaceC:0} C)"); }
            }
        }
        static float Flat(Vector3 v) { v.y = 0f; return v.magnitude; }
    }
}
