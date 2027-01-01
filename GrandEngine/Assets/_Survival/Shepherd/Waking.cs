using System;
using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Shepherd
{
    // WAKING ROLLERS OUT OF PLAIN SNOW, for whoever wakes them: a Shepherd's blow today, a fire that thaws a sleeper later (the director, 2 Jan).
    // A caller has its own Waking with its own id and its own rollers. Call() picks a place and the snow there swells; Step() lets them come up.
    // World state: the same seed, id and order of calls wake the same rollers at the same places on every machine.
    public sealed class Waking
    {
        readonly int id, seed; readonly ShepherdNumbers n; readonly EnemyKind kind; readonly RiseGround rise; readonly Func<Vector3, Vector3, bool> way; readonly Action<PatrolEventKind, Vector3, int, float> say; readonly Dictionary<int, Vector3> from = new Dictionary<int, Vector3>(); int made, picks;
        public readonly List<Roller> Rollers;
        /// <summary>callerId: unique among all who wake (roller ids are callerId * 4096 and up). wayFree: nothing built between two places. told: Woke, Moved, Burst, Stood, FellBack with the place, the roller and how long ago in this step</summary>
        public Waking(int callerId, int worldSeed, ShepherdNumbers numbers, EnemyKind roller, RiseGround riseGround, List<Roller> rollers, Func<Vector3, Vector3, bool> wayFree, Action<PatrolEventKind, Vector3, int, float> told)
        { id = callerId; seed = worldSeed; n = numbers; kind = roller; rise = riseGround; Rollers = rollers; way = wayFree; say = told; }

        /// <summary>One more, above ground or still under it</summary>
        public Roller Add(Vector3 at, bool woken)
        {
            int k = id * 4096 + ++made; var r = new Roller { Id = k, At = at, Goal = at, Face = Flat.Dir(at, at), Woken = woken, Life = new EnemyLife(kind, k, seed), State = woken ? RollerState.Bulging : RollerState.Free, RiseLeft = woken ? n.riseBulgeS : 0f };
            Rollers.Add(r); return r;
        }
        /// <summary>Wake one within rise.far_m of a place. others: rollers elsewhere that count in the same cap. False: enough are awake, or there is no good ground</summary>
        public bool Call(Vector3 near, IReadOnlyList<Seen> players, int cap, int others = 0, float late = 0f)
        {
            if (Rollers.Count + others >= cap || !rise.Pick(id, ++picks, near, players, Rollers, null, way, out var at)) return false;
            var r = Add(at, true); from[r.Id] = near; r.RiseLeft -= late; say?.Invoke(PatrolEventKind.Woke, at, r.Id, late); return true;
        }
        /// <summary>Those under the snow come up. Somebody stands on one: it swells elsewhere</summary>
        public void Step(float dt, IReadOnlyList<Seen> players)
        {
            for (int i = 0; i < Rollers.Count; i++)
            {
                var r = Rollers[i]; if (!r.Under) continue; r.RiseLeft -= dt;
                if (r.State == RollerState.Bulging && r.RiseLeft <= 0f)
                {
                    if (!rise.StillClear(r.At, players))
                    {
                        if (rise.Pick(id, ++picks, from.TryGetValue(r.Id, out var f) ? f : r.At, players, Rollers, r, way, out var to)) { r.At = r.Goal = to; r.RiseLeft = n.riseBulgeS; say?.Invoke(PatrolEventKind.Moved, to, r.Id, 0f); }
                        else { Rollers.RemoveAt(i--); from.Remove(r.Id); say?.Invoke(PatrolEventKind.FellBack, r.At, r.Id, 0f); }
                        continue;
                    }
                    from.Remove(r.Id); say?.Invoke(PatrolEventKind.Burst, r.At, r.Id, -r.RiseLeft); r.State = RollerState.Rising; r.RiseLeft += n.riseRiseS;
                }
                if (r.State == RollerState.Rising && r.RiseLeft <= 0f) { r.State = RollerState.Free; say?.Invoke(PatrolEventKind.Stood, r.At, r.Id, -r.RiseLeft); }
            }
        }
        /// <summary>Who woke them is gone: those still under the snow never come up</summary>
        public void Stop() { for (int i = Rollers.Count - 1; i >= 0; i--) if (Rollers[i].Under) { var r = Rollers[i]; Rollers.RemoveAt(i); say?.Invoke(PatrolEventKind.FellBack, r.At, r.Id, 0f); } from.Clear(); }
    }
}
