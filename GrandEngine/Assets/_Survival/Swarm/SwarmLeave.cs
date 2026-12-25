using System.Collections.Generic;
using GE.Survival.FireScene;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Swarm
{
    // SYS-WATCH-1: the machines that leave. Only those the raid clock sent (never a patrol, never the first raid's own waves), and only
    // while the clock stands (he is free, or dead).
    //   holds one: a living player, or a standing wall, within nearM of it (nearM = SwarmLife's reach). With neither for leaveAfterS it goes.
    //   it goes: back to the place it came from, and on, away from the raid's place. Rock in the way: it tries round to the side.
    //   he comes near again: it hunts him, and its time starts anew.
    //   gone: taken away once goneM from every player and not in his picture (or farM away). Never in front of his eyes
    // The wild sleeper had no rule: this is the proposed one, the same as at home (there is only more to hold them there: walls).
    [DefaultExecutionOrder(50)] // after SwarmLife has given the roles, before the next move
    public sealed class SwarmLeave : MonoBehaviour
    {
        public int Going { get; private set; }     // read-outs (gates): on their way now; taken away; turned back to him
        public int Gone { get; private set; } public Vector3 LastGone { get; private set; } public int TurnedBack { get; private set; }
        SwarmRig rig; ColdBody body; Camera cam; float lookT = -9f; readonly Plane[] planes = new Plane[6];
        readonly float[] quietT = new float[SwarmRig.Max], checkT = new float[SwarmRig.Max], stepT = new float[SwarmRig.Max], sideT = new float[SwarmRig.Max];
        readonly int[] gen = new int[SwarmRig.Max]; readonly Vector3[] stepAt = new Vector3[SwarmRig.Max], side = new Vector3[SwarmRig.Max]; readonly bool[] home = new bool[SwarmRig.Max];
        sealed class Big { public float Quiet; public bool Home; }
        readonly Dictionary<SwarmBreaker, Big> bigs = new Dictionary<SwarmBreaker, Big>();

        void LateUpdate()
        {
            var clock = RaidClock.I; if (!clock) return; if (!rig) rig = GetComponent<SwarmRig>(); if (!rig || rig.Host == null || !rig.Host.Ready || !rig.Host.Player) return;
            if (!body && Time.time - lookT > 1f) { lookT = Time.time; body = FindAnyObjectByType<ColdBody>(); }
            var S = clock.settings; float now = Time.time; bool off = !SwarmSleeper.WatcherRaid || clock.Running; Going = 0;
            float near = SwarmLife.I ? SwarmLife.I.settings.reachM : 25f; var centre = clock.Source ? clock.Source.transform.position : clock.CalledAt; bool planesSet = false;
            for (int k = 0; k < rig.Count; k++)
            {
                if (!rig.IsAlive(k) || !rig.FromRaid[k]) continue;
                if (gen[k] != rig.Gen[k]) { gen[k] = rig.Gen[k]; quietT[k] = now; checkT[k] = 0f; rig.Leaving[k] = false; home[k] = false; }
                if (off) { quietT[k] = now; rig.Leaving[k] = false; home[k] = false; continue; }
                var p = rig.Pos[k];
                if (now >= checkT[k])
                {   // four looks a second each, not all in one frame
                    checkT[k] = now + 0.25f + (k % 9) * 0.01f;
                    if (Held(p, near)) { quietT[k] = now; if (rig.Leaving[k]) { rig.Leaving[k] = false; home[k] = false; TurnedBack++; } }
                    else if (!rig.Leaving[k] && now - quietT[k] >= S.leaveAfterS) { rig.Leaving[k] = true; home[k] = false; stepT[k] = now; stepAt[k] = p; sideT[k] = 0f; }
                }
                if (!rig.Leaving[k]) continue; Going++;
                if (rig.Doing[k] != SwarmRig.Mode.Run) continue; // it still has a stick in its jaws, or hunts: that first
                var go = WayOut(p, rig.Born[k], centre, ref home[k]);
                if (now - stepT[k] > 1.5f)
                {   // no way on: round to the side for a while, the other side the next time
                    var m = p - stepAt[k]; m.y = 0f; if (m.magnitude < 0.6f && now >= sideT[k]) { sideT[k] = now + 3f; var d = go - p; d.y = 0f; side[k] = Quaternion.Euler(0f, (Random.value < 0.5f ? -1f : 1f) * Random.Range(60f, 120f), 0f) * d.normalized; }
                    stepT[k] = now; stepAt[k] = p;
                }
                rig.RunTo[k] = now < sideT[k] ? p + side[k] * 10f : go; rig.HasRunTo[k] = 1;
                if (Away(p, 1.5f, S, ref planesSet)) { LastGone = p; rig.Remove(k); Gone++; Going--; }
            }
            if (off && bigs.Count > 0) { foreach (var b in bigs.Keys) if (b) b.LeaveTo = null; bigs.Clear(); } // with them the dead ones
            for (int i = SwarmBreaker.All.Count - 1; i >= 0; i--)
            {
                var b = SwarmBreaker.All[i]; if (!b || !b.FromRaid || b.Now == SwarmBreaker.State.Dead || off) continue;
                if (!bigs.TryGetValue(b, out var g)) bigs[b] = g = new Big { Quiet = now }; var p = b.transform.position;
                if (Held(p, near)) { g.Quiet = now; if (b.LeaveTo != null) { TurnedBack++; b.LeaveTo = null; g.Home = false; } continue; }
                if (now - g.Quiet < S.leaveAfterS) continue;
                b.LeaveTo = WayOut(p, b.Born, centre, ref g.Home); Going++;
                if (Away(p, 3f, S, ref planesSet)) { LastGone = p; bigs.Remove(b); Gone++; Going--; Destroy(b.gameObject); }
            }
        }
        // to where it came from; there, on, straight away from the raid's place
        static Vector3 WayOut(Vector3 p, Vector3 born, Vector3 centre, ref bool home)
        {
            var d = born - p; d.y = 0f; if (!home && d.magnitude > 3f) return born; home = true;
            var o = p - centre; o.y = 0f; return p + (o.sqrMagnitude > 0.01f ? o.normalized : Vector3.forward) * 30f;
        }
        bool Held(Vector3 p, float near)
        {
            float r2 = near * near; var me = rig.Host.Player.transform; bool dead = body && body.Dying; // the dead one holds none; another player still does
            if (SwarmLife.Players.Count == 0) { if (!dead && Flat(me.position, p) <= r2) return true; } else foreach (var t in SwarmLife.Players) if (t && !(dead && t == me) && Flat(t.position, p) <= r2) return true;
            var all = BreakCells.All; for (int i = 0; i < all.Count; i++) { var c = all[i]; if (c != null && c.Blocking && Flat(c.Bounds.ClosestPoint(p), p) <= r2) return true; }
            return false;
        }
        bool Away(Vector3 p, float size, RaidClockSettings S, ref bool planesSet)
        {
            float d2 = float.MaxValue; if (SwarmLife.Players.Count == 0) d2 = Flat(rig.Host.Player.transform.position, p); else foreach (var t in SwarmLife.Players) if (t) d2 = Mathf.Min(d2, Flat(t.position, p));
            if (d2 < S.goneM * S.goneM) return false; if (d2 >= S.farM * S.farM) return true;
            if (!cam) cam = Camera.main; if (!cam) return true;
            if (!planesSet) { GeometryUtility.CalculateFrustumPlanes(cam, planes); planesSet = true; }
            return !GeometryUtility.TestPlanesAABB(planes, new Bounds(p + Vector3.up * size * 0.5f, Vector3.one * (size + 2f)));
        }
        static float Flat(Vector3 a, Vector3 b) { float x = a.x - b.x, z = a.z - b.z; return x * x + z * z; }
    }
}
