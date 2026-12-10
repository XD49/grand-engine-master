using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Move
{
    // The movement rules as pure functions (all tested). Speed shares multiply: ground x slope x exhausted.
    public static class MoveRules
    {
        public struct Terms
        {
            public float Speed;    // share of the mover's walk speed
            public float Effort;   // 1 = a firm walk
            public float Plough;   // S0-MOVE-4: 0 stepping over the snow .. 1 pushing through it (ANIM's gait band)
            public bool CanRun;
            public bool Ice;       // slow to start, stop and turn
            public bool Deep;      // pushing through snow (slow to get going)
        }

        // snow: one curve for every mover, by loose depth against the leg
        public static void SnowCurve(SnowPoint[] curve, float ratio, out float speed, out float effort)
        {
            if (curve == null || curve.Length == 0) { speed = 1f; effort = 1f; return; }
            if (ratio <= curve[0].ratio) { speed = curve[0].speed; effort = curve[0].effort; return; }
            for (int k = 1; k < curve.Length; k++)
            {
                if (ratio > curve[k].ratio) continue;
                float t = Mathf.InverseLerp(curve[k - 1].ratio, curve[k].ratio, ratio);
                speed = Mathf.Lerp(curve[k - 1].speed, curve[k].speed, t); effort = Mathf.Lerp(curve[k - 1].effort, curve[k].effort, t); return;
            }
            var last = curve[curve.Length - 1]; speed = last.speed; effort = last.effort;
        }

        // what the ground under the feet gives: loose snow depth (packed snow counts as firm), the ground kind under it
        // S0-MOVE-3: the ground pressure of a load, kPa, and the share of the loose snow it sinks through (1 when no mass is set)
        public static float KPa(MoverSpec m) => m.massKg > 0f && m.contactM2 > 0f ? m.massKg * 9.81f / m.contactM2 / 1000f : float.PositiveInfinity;
        public static float SinkShare(BearingRules b, MoverSpec m)
        {
            float p = KPa(m); if (float.IsPositiveInfinity(p) || b == null || b.sinkByKPa == null || b.sinkByKPa.length == 0) return 1f;
            return Mathf.Clamp01(b.sinkByKPa.Evaluate(p));
        }

        public static Terms Ground(GroundRules g, MoverSpec m, float looseDepth, GroundKind kind)
        {
            var t = new Terms { CanRun = true };
            float ratio = Mathf.Max(0f, looseDepth) / Mathf.Max(0.05f, m.leg);
            if (looseDepth < g.bareUnder && kind == GroundKind.Ice) { t.Speed = 1f; t.Effort = 1f; t.Ice = true; return t; }
            SnowCurve(g.snow, ratio, out t.Speed, out t.Effort);
            // S0-MOVE-4: the plough. Between stepping over the snow and pushing through it (the depth/leg band where ANIM's
            // bodies change gait) the legs add drag of their own; walkers only (a load with mass rides or rolls)
            t.Plough = m.massKg > 0f ? 0f : Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(g.ploughFrom, Mathf.Max(g.ploughFrom + 0.01f, g.ploughFull), ratio));
            t.Speed *= Mathf.Lerp(1f, g.ploughSpeed, t.Plough); t.Effort *= Mathf.Lerp(1f, g.ploughEffort, t.Plough);
            if (looseDepth < g.bareUnder)
            {
                if (kind == GroundKind.Rock) { t.Speed = g.rockSpeed; t.Effort = g.rockEffort; }
                else if (kind == GroundKind.Rubble) { t.Speed = g.rubbleSpeed; t.Effort = g.rubbleEffort; }
            }
            t.CanRun = ratio < g.runMaxRatio; t.Deep = ratio >= g.runMaxRatio * 0.5f;
            return t;
        }

        // the slope along the way you go: + uphill. Returns the speed share and effort multiplier; refused = no way up here.
        public static void Slope(SlopeRules s, MoverSpec m, float alongDeg, out float speed, out float effortMul, out bool refused, out bool scramble)
        {
            refused = false; scramble = false;
            float g = Mathf.Tan(Mathf.Clamp(alongDeg, -80f, 80f) * Mathf.Deg2Rad);
            if (alongDeg >= 0f)
            {
                float tob = Mathf.Exp(-s.toblerK * Mathf.Abs(g + 0.05f)) / Mathf.Exp(-s.toblerK * 0.05f);
                speed = Mathf.Min(1f, Mathf.Pow(Mathf.Min(1f, tob), m.slopeLossMul));
                effortMul = 1f + s.upEffortPerGrade * g;
                if (alongDeg >= m.refuseUpDeg) { refused = true; speed = 0f; }
                else if (alongDeg >= s.scrambleFromDeg) { scramble = true; speed = Mathf.Min(speed, s.scrambleSpeed); effortMul *= s.scrambleEffortMul; }
            }
            else
            {
                speed = 1f + s.downBonus * Mathf.Clamp01(-alongDeg / 6f);
                effortMul = s.downEffort;
            }
        }

        // the slope you slide on (any direction): from this fall angle on you slide, by ground kind; deep loose snow holds you longer
        public static float SlideFrom(SlopeRules s, GroundKind kind, float looseDepth, float bareUnder)
        {
            if (looseDepth < bareUnder)
            {
                if (kind == GroundKind.Ice) return s.slideIceDeg;
                if (kind == GroundKind.Rock) return s.slideRockDeg;
                if (kind == GroundKind.Rubble) return s.slideRubbleDeg;
            }
            return s.slideSnowDeg + s.slideHoldPer10cm * Mathf.Max(0f, looseDepth) * 10f;
        }

        // stamina for one step: spent by effort over the sustainable, refilled under it (faster standing still).
        // Empty = exhausted until it is back to recoverAt. Returns the new stamina.
        public static float Stamina(StaminaRules r, float stamina, float effort, bool moving, float dt, ref bool exhausted)
            => Stamina(r, stamina, effort, moving, dt, 0f, ref exhausted);
        // the same, with the metres moved in this step (drainPerMetre: effort spent by the way gone, not the time it took)
        public static float Stamina(StaminaRules r, float stamina, float effort, bool moving, float dt, float metres, ref bool exhausted)
        {
            if (effort > r.sustain) stamina -= (effort - r.sustain) * (r.drain * dt + r.drainPerMetre * Mathf.Max(0f, metres));
            else stamina += (moving ? r.refillMoving : r.refillRest) * dt;
            stamina = Mathf.Clamp(stamina, 0f, r.max);
            if (stamina <= 0f) exhausted = true;
            else if (exhausted && stamina >= r.recoverAt) exhausted = false;
            return stamina;
        }
    }
}
