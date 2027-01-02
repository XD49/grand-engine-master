using System;
using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Shepherd
{
    // THE SHIELD FLOWS (ROLLER-FEEL-1, the director 2 Jan 2027: "I think shield need to move around like fluid .. still want it to be shield shape"). With the row roller.ball; without it the wall stands as before.
    // The seven rules of GuardWall.cs stay. New: the shield is a bow round the Shepherd, and it goes round it toward the threat, as fast as guard.flow_deg_s, never faster: who runs round it quicker than that still flanks it.
    // The low ones ROLL along the bow, each on its own: the leading edge goes first and the others follow, never nearer than they touch, never so far that one above falls through.
    // Every higher one lies on the two under it, wherever those are just now: so each touches what bears it and nothing hangs in the air. A hole is filled by the last one, which jumps over.
    public sealed partial class GuardWall
    {
        /// <summary>The height of the ground at a place (the game gives it); null = level</summary>
        public Func<Vector3, float> Ground; /// <summary>Where this player is, if the squad sees them now</summary>
        public Func<int, Vector3?> Sees;
        readonly Dictionary<int, float> bow = new Dictionary<int, float>(); readonly List<Roller> low = new List<Roller>(), high = new List<Roller>(); readonly List<int> off = new List<int>(); float yaw, spin, mid, swayT; int facing = -1; Vector3 facedAt;
        /// <summary>Degrees a second it goes round now</summary>
        public float FlowDegS => spin;

        void Flow(float dt, Vector3 shepherd, int wallMost, List<Roller> rollers, IReadOnlyList<Seen> players, IReadOnlyList<OpenSide> open)
        {
            hold -= dt; swayT += dt; bool some = now.Count > 0 || rollers.Exists(r => r.State == RollerState.ToWall); if (old.Count > 0) { fell.Clear(); old.Clear(fell); Free(rollers); }
            if (Side(shepherd, out _, out int who, out var from)) { facing = who; facedAt = from; } if (facing >= 0 && Sees?.Invoke(facing) is Vector3 him) facedAt = him; // it goes with the one who shoots, as long as somebody sees them; else it looks to where the last shots came from
            float want = Flat.Yaw(Before(Flat.Dir(shepherd, facedAt), open));
            if (!some) { yaw = want; spin = mid = 0f; bow.Clear(); }
            float sway = n.guardSwayDeg * Mathf.Sin(swayT * 1.7f), err = Mathf.DeltaAngle(yaw, want + sway); spin = Mathf.MoveTowards(spin, Mathf.Clamp(err * 2.2f, -n.guardFlowDegS, n.guardFlowDegS), n.guardFlowDegS * 2.5f * dt); yaw += spin * dt; Eye = Way(yaw); Foot = On(shepherd + Eye * n.guardFrontM, shepherd);
            if (hold <= 0f) { ComeApart(dt, rollers); Seats(dt, shepherd, rollers); return; } apart = 0f; Call(wallMost, shepherd, rollers, players);

            // they gather at the ends of the bow, the nearer end each, and jump from there
            waiting.Clear(); joined.Clear(); float half = low.Count * 0.5f * StepDeg; int left = 0, right = 0;
            foreach (var r in rollers) if (r.State == RollerState.ToWall) { float side = Mathf.DeltaAngle(yaw, Flat.Yaw(Flat.Dir(shepherd, r.At))) >= 0f ? 1f : -1f; int k = side > 0f ? right++ : left++; r.Goal = On(shepherd + Way(yaw + side * (half + 14f + 17f * k)) * (n.guardFrontM + 0.3f), shepherd); if (Flat.Dist(r.At, r.Goal) <= n.guardArriveM && !r.Busy) waiting.Add(r.Id); }
            now.Step(dt, waiting, n.guardJoinS, joined); foreach (var id in joined) { Set(rollers, id, RollerState.InWall); stood = true; }
            Seats(dt, shepherd, rollers);
        }
        float StepDeg => 2f * Mathf.Asin(Mathf.Clamp01(0.5f * n.pileUnitM / Mathf.Max(0.5f, n.guardFrontM))) * Mathf.Rad2Deg; // one roller's width on the bow
        static Vector3 Way(float deg) => new Vector3(Mathf.Sin(deg * Mathf.Deg2Rad), 0f, Mathf.Cos(deg * Mathf.Deg2Rad));
        Vector3 On(Vector3 p, Vector3 shepherd) { p.y = Ground != null ? Ground(p) : shepherd.y; return p; }

        void Seats(float dt, Vector3 shepherd, List<Roller> rollers)
        {
            low.Clear(); high.Clear(); off.Clear(); foreach (var r in rollers) if (r.State == RollerState.InWall && now.SeatOf(r.Id, out int l, out int at)) { r.Layer = l; r.Seat = at; (l == 0 ? low : high).Add(r); }
            foreach (int id in bow.Keys) if (!low.Exists(r => r.Id == id)) off.Add(id); foreach (int id in off) bow.Remove(id); if (low.Count == 0) return;
            low.Sort((a, b) => a.Seat.CompareTo(b.Seat)); high.Sort((a, b) => a.Layer != b.Layer ? a.Layer.CompareTo(b.Layer) : a.Seat.CompareTo(b.Seat)); float step = StepDeg, middle = (low[0].Seat + low[low.Count - 1].Seat) * 0.5f; mid = low.Count == 1 ? middle : Mathf.MoveTowards(mid, middle, 1.2f * dt); // it grows: the others make room
            for (int i = 0; i < low.Count; i++)
            {
                var r = low[i]; float ideal = yaw + (r.Seat - mid) * step; if (!bow.TryGetValue(r.Id, out float a)) { bow[r.Id] = i > 0 && low[i - 1].Seat == r.Seat - 1 ? bow[low[i - 1].Id] + step : ideal; continue; }
                int after = spin >= 0f ? low.Count - 1 - i : i; bow[r.Id] = a + Mathf.DeltaAngle(a, ideal) * (1f - Mathf.Exp(-dt / (0.06f + 0.05f * after)));
            }
            for (int turn = 0; turn < 12; turn++) for (int i = 1; i < low.Count; i++)
                { if (low[i].Seat != low[i - 1].Seat + 1) continue; int p = low[i - 1].Id, q = low[i].Id; float gap = bow[q] - bow[p], keep = Mathf.Clamp(gap, step, step * 1.07f) - gap; if (Mathf.Abs(keep) < 1e-4f) continue; bow[p] -= keep * 0.5f; bow[q] += keep * 0.5f; }
            bool lead = spin >= 0f; for (int k = 1; k < low.Count; k++) { int i = lead ? low.Count - 1 - k : k, j = lead ? i + 1 : i - 1; if (Mathf.Abs(low[i].Seat - low[j].Seat) != 1) continue; float gap = (bow[low[i].Id] - bow[low[j].Id]) * (lead ? -1f : 1f); if (gap < step) bow[low[i].Id] += (gap - step) * (lead ? 1f : -1f); } // last word: no two in one another
            foreach (var r in low) { r.Look = Way(bow[r.Id]); r.Goal = On(shepherd + r.Look * n.guardFrontM, shepherd); }
            foreach (var r in high)
            {
                Roller a = Under(r.Layer - 1, r.Seat), b = Under(r.Layer - 1, r.Seat + 1); if (a == null || b == null) { r.Look = Eye; continue; } var p = (a.Goal + b.Goal) * 0.5f; p.y = Mathf.Max(Rest(a.Goal, p), Rest(b.Goal, p)); r.Goal = p; r.Look = (a.Look + b.Look).normalized;
            }
        }
        Roller Under(int layer, int seat) { foreach (var r in layer == 0 ? low : high) if (r.Layer == layer && r.Seat == seat) return r; return null; }
        float Rest(Vector3 under, Vector3 p) { float f = Flat.Dist(under, p); return under.y + Mathf.Sqrt(Mathf.Max(0.04f, n.pileUnitM * n.pileUnitM - f * f)); }
    }
}
