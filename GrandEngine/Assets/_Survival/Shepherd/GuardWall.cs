using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Shepherd
{
    // THE GUARD WALL (the director 1 Jan: "Yes the swarm build this wall with rules above"). His seven rules, and where each one lives:
    //   1 it faces only the side the shots come from, so flanking works        Side, guard.turn_deg
    //   2 one roller at a time, like any pile: a fast first burst still lands   Pile.Step, guard.join_s
    //   3 they sit still, eye turned out; a killed low one drops those above    Eye, Lost
    //   4 only part of the swarm goes, the rest keep attacking                  the tier's wall, guard.keep_attacking
    //   5 the Shepherd's fire stays visible above it                            the wall is never higher than the tier's number gives
    //   6 the Shepherd goes on hammering behind it                              nothing here touches the blows
    //   7 only rollers near the Shepherd; those near a player never turn back   guard.near_m, guard.player_m
    // And since 2 Jan (the director: an open side "stay open but the roller must try to protect it"): once a body plate is off, the wall stands before that hole, as
    // near to the line of the shots as guard.open_deg allows; of two holes before the one the shots come nearest to. It goes up the moment the plate goes.
    // World state. In co-op it faces the player who did the Shepherd the most harm in the last guard.side_s seconds.
    public sealed partial class GuardWall
    {
        struct Harm { public int Player; public float Dmg, T; public Vector3 From; }
        readonly List<Harm> harm = new List<Harm>(); readonly ShepherdNumbers n; float clock, hold, again, apart, turn; bool stood;
        Pile now = new Pile(), old = new Pile(); // old: the wall as it stood before he moved round; it goes over one by one
        readonly List<int> waiting = new List<int>(), joined = new List<int>(), fell = new List<int>();
        public GuardWall(ShepherdNumbers numbers) { n = numbers; }

        public bool Up { get; private set; }
        /// <summary>Towards the shots, flat: the eyes look this way</summary>
        public Vector3 Eye { get; private set; }
        public Vector3 Foot { get; private set; }
        public int Count => now.Count; public int OldCount => old.Count; public float Height => now.Height(n);
        /// <summary>Shots at the Shepherd came from another side and the old wall is still going over</summary>
        public bool Turning => old.Count > 0;

        /// <summary>A round met the Shepherd, plate or body: the first one starts the wall</summary>
        public void ShotAtShepherd(int player, Vector3 from, float dmg, bool opened = false) { if (opened) again = 0f; harm.Add(new Harm { Player = player, Dmg = dmg, T = clock, From = from }); if (Up || again <= 0f) { Up = true; hold = n.guardHoldS; } }
        /// <summary>A round met the wall itself: it holds on</summary>
        public void ShotAtWall() { if (Up) hold = n.guardHoldS; }

        bool Side(Vector3 shepherd, out Vector3 dir) => Side(shepherd, out dir, out _, out _);
        bool Side(Vector3 shepherd, out Vector3 dir, out int best, out Vector3 from)
        {
            best = -1; from = default; dir = Eye; harm.RemoveAll(h => clock - h.T > n.guardSideS); if (harm.Count == 0) return false;
            float most = -1f;
            foreach (var a in harm)
            {
                float sum = 0f; foreach (var b in harm) if (b.Player == a.Player) sum += b.Dmg;
                if (sum > most || (sum == most && a.Player <= best)) { most = sum; best = a.Player; from = a.From; } // the player's newest place wins: later ones come later in the list
            }
            dir = Flat.Dir(shepherd, from); return true;
        }

        /// <summary>wallMost: the tier's number. canOrder: it lives and the part that holds the wall is whole (enemy_parts.csv, the job wall)</summary>
        public void Step(float dt, Vector3 shepherd, bool canOrder, int wallMost, List<Roller> rollers, IReadOnlyList<Seen> players, IReadOnlyList<OpenSide> open = null)
        {
            clock += dt; if (again > 0f) again -= dt;
            if (!Up) { harm.RemoveAll(h => clock - h.T > n.guardSideS); return; }
            if (!canOrder) { Break(rollers); return; }
            if (n.rollerBall > 0.5f) { Flow(dt, shepherd, wallMost, rollers, players, open); return; }
            hold -= dt; bool some = now.Count + old.Count > 0 || rollers.Exists(r => r.State == RollerState.ToWall);
            if (Side(shepherd, out var dir)) dir = Before(dir, open); else dir = Eye;
            if (harm.Count > 0 && (!some || Vector3.Angle(dir, Eye) > n.guardTurnDeg))
            {
                if (now.Count > 0) { old.Clear(fell); Free(rollers); (old, now) = (now, new Pile()); turn = 0f; } // what stands goes over one by one; a wall still going over from before is let go
                Eye = dir; Foot = shepherd + dir * n.guardFrontM;
            }
            if (hold <= 0f) { ComeApart(dt, rollers); return; }
            apart = 0f;

            // he moved round: one each join leaves the old wall from its top and rolls to the new one
            if (old.Count > 0) for (turn += dt; turn >= n.guardJoinS && old.Count > 0; turn -= Mathf.Max(n.guardJoinS, 1e-3f)) Set(rollers, old.TakeLast(), RollerState.ToWall);

            Call(wallMost, shepherd, rollers, players);

            waiting.Clear(); joined.Clear();
            foreach (var r in rollers) if (r.State == RollerState.ToWall) { r.Goal = Foot; if (Flat.Dist(r.At, Foot) <= n.guardArriveM) waiting.Add(r.Id); }
            now.Step(dt, waiting, n.guardJoinS, joined); foreach (var id in joined) { Set(rollers, id, RollerState.InWall); stood = true; }
            Vector3 along = new Vector3(Eye.z, 0f, -Eye.x);
            foreach (var r in rollers) if (r.State == RollerState.InWall && now.PlaceOf(r.Id, n, out float a, out float up)) r.Goal = Foot + along * a + Vector3.up * up;
        }

        void Call(int wallMost, Vector3 shepherd, List<Roller> rollers, IReadOnlyList<Seen> players)
        {
            // who goes: near the Shepherd, not near a player, free; the nearest to the wall first; and some always keep attacking
            int inWall = now.Count + old.Count, attack = 0;
            foreach (var r in rollers)
            {
                if (r.State == RollerState.ToWall) { if (NearPlayer(r, players)) { r.State = RollerState.Free; attack++; } else inWall++; }
                else if (r.State != RollerState.InWall) attack++;
            }
            while (inWall < wallMost && attack > n.guardKeepAttacking)
            {
                Roller best = null; float bd = float.PositiveInfinity;
                foreach (var r in rollers)
                {
                    if (r.State != RollerState.Free || r.Busy || r.ScatterS > 0f || Flat.Dist(r.At, shepherd) > n.guardNearM || NearPlayer(r, players)) continue;
                    float d = Flat.Dist(r.At, Foot); if (d < bd) { bd = d; best = r; }
                }
                if (best == null) break; best.State = RollerState.ToWall; inWall++; attack--;
            }
        }

        // before the hole nearest to the shots, turned towards them as far as it still covers the hole
        Vector3 Before(Vector3 shots, IReadOnlyList<OpenSide> open)
        {
            if (open == null || open.Count == 0) return shots; var way = open[0].Way; foreach (var o in open) if (Vector3.Angle(o.Way, shots) < Vector3.Angle(way, shots)) way = o.Way;
            return Flat.Toward(way, shots, n.guardOpenDeg);
        }

        bool NearPlayer(Roller r, IReadOnlyList<Seen> players) { if (players != null) foreach (var p in players) if (Flat.Dist(r.At, p.At) < n.guardPlayerM) return true; return false; }
        static void Set(List<Roller> rollers, int id, RollerState s) { foreach (var r in rollers) if (r.Id == id) { r.State = s; return; } }
        void Free(List<Roller> rollers) { foreach (var id in fell) Set(rollers, id, RollerState.Free); fell.Clear(); }

        // no shot for guard.hold_s: from the top, one each join, back to the attack; then no new wall for guard.again_s
        void ComeApart(float dt, List<Roller> rollers)
        {
            foreach (var r in rollers) if (r.State == RollerState.ToWall) r.State = RollerState.Free;
            for (apart += dt; apart >= n.guardJoinS && now.Count + old.Count > 0; apart -= Mathf.Max(n.guardJoinS, 1e-3f)) Set(rollers, old.Count > 0 ? old.TakeLast() : now.TakeLast(), RollerState.Free);
            if (now.Count + old.Count == 0) { Up = false; apart = 0f; if (stood) again = n.guardAgainS; stood = false; }
        }

        /// <summary>A roller of the wall is dead: those above it drop, are free, and must join again</summary>
        public int Lost(int id, List<Roller> rollers)
        {
            fell.Clear(); now.Remove(id, fell); old.Remove(id, fell); int c = fell.Count; Free(rollers); return c;
        }
        /// <summary>Its orders are gone (dead, or the part with the job wall is broken): the whole wall comes apart at once</summary>
        public void Break(List<Roller> rollers)
        {
            fell.Clear(); now.Clear(fell); old.Clear(fell); Free(rollers); foreach (var r in rollers) if (r.State == RollerState.ToWall) r.State = RollerState.Free;
            Up = false; stood = false; apart = turn = 0f; again = n.guardAgainS;
        }
    }
}
