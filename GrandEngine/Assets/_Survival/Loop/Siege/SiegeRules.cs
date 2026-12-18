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
        SwarmHost host; OneRig one; ColdBody cb; LoopInventory inv; bool placed;

        void Update()
        {
            if (!host) { host = FindAnyObjectByType<SwarmHost>(); one = FindAnyObjectByType<OneRig>(); cb = FindAnyObjectByType<ColdBody>(); inv = FindAnyObjectByType<LoopInventory>(); }
            if (!host || !host.Ready || !host.Player || one == null || one.Move == null) return;
            if (!placed)
            {
                placed = true; var p = start; p.y = host.Ground.SurfaceHeight(p.x, p.z); StartAt = p;
                host.Player.Place(p, startYaw); if (host.Camera) host.Camera.ResetView(startYaw); // not MoveRig.Place: its body is not up on the first frames
                if (cb) cb.WakeAt = () => (StartAt, startYaw); // death = wake at the start
                Debug.Log($"SIEGE start {p}: sleeper A (bank) {Flat(p - A.transform.position):0} m, sleeper B (open) {Flat(p - B.transform.position):0} m");
            }
            foreach (var s in new[] { A, B })
            {
                if (!s) continue;
                if (s.GiveCore == null && inv && inv.Inv != null) s.GiveCore = () => inv.Inv.Add("core", null) >= 0;
                // the lit one owns the swarm: its face is warm (or it has thawed some) and it is ahead of the one that owns it now
                bool warm = s.FaceC > s.settings.stallC || s.Thaw > 0f;
                if (warm && s != Lit && (!Lit || s.Thaw > Lit.Thaw + 0.01f || (Lit.FaceC <= Lit.settings.stallC && Lit.Thaw <= 0f))) { Lit = s; Switches++; s.Arm(); Debug.Log($"SIEGE the swarm now answers {s.name} (face {s.FaceC:0} C)"); }
            }
        }
        static float Flat(Vector3 v) { v.y = 0f; return v.magnitude; }
    }
}
