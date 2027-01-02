using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Swarm
{
    // ROLLER-1 (roller.on): the list of machines stays here (who lives, where, what it is after, who leaves, who came with a raid): the visit, the search,
    // the sight, the sounds and the raids read only that. Another body moves, draws and hurts: Coder 3's roller, joined by GE.Survival.Rollers through
    // Mover. Mover null = the small machines, as before.
    public sealed partial class SwarmRig
    {
        /// <summary>The switch roller.on</summary>
        public static bool RollerOn { get; set; }
        /// <summary>raid.roller_part: with roller.on, this share of a raid's machines comes, and of its most alive (the director, 2 Jan: half as many rollers)</summary>
        public static float RaidPart { get; set; } = 0.5f;
        /// <summary>How many of n a raid may bring now: n itself with roller.on off; else the share, rounded up, never 0 of some</summary>
        public static int RaidCount(int n) => !RollerOn || n <= 0 ? n : Mathf.Max(1, Mathf.CeilToInt(n * RaidPart - 1e-4f));
        /// <summary>Set once by the rollers' own assembly: gives this rig its Mover</summary>
        public static System.Action<SwarmRig> MakeRollers { get; set; }
        /// <summary>Moves every living one this step and writes Pos, Vel and the yaw back; null = today's legs</summary>
        [System.NonSerialized] public System.Action<float> Mover;
        /// <summary>One is thrown (the sleeper's blast): which, the way, how far, m</summary>
        [System.NonSerialized] public System.Action<int, Vector3, float> Flung;
        /// <summary>One is struck by harm that did not meet its drawn body: which, the harm, where, the weak point</summary>
        [System.NonSerialized] public System.Action<int, float, Vector3, bool> Struck;
        bool boxesOff;

        void RollerTick() { if (RollerOn && Mover == null) MakeRollers?.Invoke(this); }
        void BoxesOff() { if (boxesOff) return; boxesOff = true; foreach (var b in pool) { b.K = -1; b.gameObject.SetActive(false); } CollidersOn = 0; }
        public void SetYaw(int k, float deg) => yaw[k] = deg;
        /// <summary>It was shot dead: counted, its drop laid, no small machine's corpse</summary>
        public void DieRolling(int k) { if (!IsAlive(k)) return; Kills++; Kill(k); }

        /// <summary>The next point on agent k's way, by the same maps the small machines walk by. him: where its prey stands. far: how far ahead along the map, m.
        /// dir: the way there. True: the point is the goal itself</summary>
        public bool NextWay(int k, Vector3 him, float far, out Vector3 at, out Vector2 dir)
        {
            var p = Pos[k]; bool hunts = Doing[k] == Mode.Chase, own = !hunts && HasRunTo[k] != 0; var tgt = hunts ? him : own ? RunTo[k] : Target; at = tgt;
            var to = tgt - p; to.y = 0f; float dist = to.magnitude; dir = new Vector2(to.x, to.z) / Mathf.Max(0.01f, dist); if (dist < 0.05f || !InWindow(p)) return true;
            if (own && (Leaving[k] || OwnLine(k, p, tgt, to, dist)) || dist < 6f && Mathf.Abs(tgt.y - p.y) < 1f && LineOpen(p, tgt)) return true;
            if (hunts && !FollowPlayer && LastWay(p, tgt, dist, out var last)) { dir = last; at = p + new Vector3(last.x, 0f, last.y); return false; }
            var fl = hunts && !FollowPlayer ? toPlayer : main; if (!fl.Ready) return true; int c = Idx(p);
            if (fl.Cost[c] == int.MaxValue) { if (!FineDir(p, fineOut, out var f)) f = Escape(fl, p); if (f == Vector2.zero) { stuck++; at = p; dir = f; return false; } dir = f; at = p + new Vector3(f.x, 0f, f.y); return false; }
            dir = fl.Dir[c]; var q = p; bool thru = false; at = p;
            for (float m = 0f; m < far; m += fc)
            {   // along the map to the last point it can go to in a straight line; through a wall the map leads through: to behind it
                var d = fl.Dir[Idx(q)]; if (d == Vector2.zero) { if (!thru && LineOpen(p, tgt)) at = tgt; break; } q += new Vector3(d.x, 0f, d.y) * fc; if (!InWindow(q)) break;
                if (wall[Idx(q)] != 0) thru = true; else if (!thru && m > 0f && !LineOpen(p, q)) break; at = q;
            }
            return false;
        }
        /// <summary>The built piece right ahead of it on that way, too high to roll over, within `reach` of its middle; null = none</summary>
        public IBreakCell WoodAhead(int k, Vector2 dir, float over, float reach, out Vector3 at)
        {
            at = default; var p = Pos[k]; if (dir == Vector2.zero || !InWindow(p)) return null; var mouth = p + Vector3.up * 0.45f;
            for (float m = fc * 0.45f; m <= reach + 0.3f; m += fc * 0.45f)
            {
                var a = p + new Vector3(dir.x, 0f, dir.y) * m; if (!InWindow(a)) return null; int c = Idx(a); if (wall[c] == 0 || wallTop[c] - p.y <= over) continue;
                foreach (int i in new[] { wallLow[c], wallId[c] }) { var w = wallCells[i]; if (w == null || !w.Blocking) continue; at = w.Bounds.ClosestPoint(mouth); var d = at - p; d.y = 0f; if (d.magnitude < reach && at.y - p.y < 1f) return w; }
            }
            return null;
        }
    }
}
