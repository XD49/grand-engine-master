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
            public float SpeedAll; // PLAY-FIX-4: the same with all of the snow's loss (what Speed is at a loss share of 1)
            public float Effort;   // 1 = a firm walk
            public float Plough;   // S0-MOVE-4: 0 stepping over the snow .. 1 pushing through it (ANIM's gait band)
            public bool CanRun;
            public bool Ice;       // slow to start, stop and turn
            public bool Deep;      // pushing through snow (slow to get going)
        }

        // ---- MOVE-LOAD ----
        // the share at x on a curve of (x, share) points: straight lines, or a smooth monotone curve (no overshoot) through them;
        // flat past both ends
        public static float Curve(Vector2[] p, float x, bool smooth)
        {
            if (p == null || p.Length == 0) return 1f;
            if (x <= p[0].x) return p[0].y;
            int n = p.Length; if (x >= p[n - 1].x) return p[n - 1].y;
            int k = 0; while (k < n - 2 && x > p[k + 1].x) k++;
            float h = p[k + 1].x - p[k].x, t = (x - p[k].x) / h;
            if (!smooth) return Mathf.Lerp(p[k].y, p[k + 1].y, t);
            float m0 = Tangent(p, k), m1 = Tangent(p, k + 1), t2 = t * t, t3 = t2 * t;
            return (2f * t3 - 3f * t2 + 1f) * p[k].y + (t3 - 2f * t2 + t) * h * m0 + (-2f * t3 + 3f * t2) * p[k + 1].y + (t3 - t2) * h * m1;
        }
        static float Slope(Vector2[] p, int k) => (p[k + 1].y - p[k].y) / Mathf.Max(1e-5f, p[k + 1].x - p[k].x);
        // Fritsch-Carlson: flat at the ends and where the curve turns, else limited so it never overshoots a point
        static float Tangent(Vector2[] p, int k)
        {
            int n = p.Length; if (k == 0 || k == n - 1) return 0f;
            float a = Slope(p, k - 1), b = Slope(p, k); if (a * b <= 0f) return 0f;
            float h0 = p[k].x - p[k - 1].x, h1 = p[k + 1].x - p[k].x, w1 = 2f * h1 + h0, w2 = h1 + 2f * h0;
            return (w1 + w2) / (w1 / a + w2 / b);
        }
        // the wind's part against the way you walk, m/s (+ headwind, - tailwind; a crosswind is 0)
        public static float Headwind(Vector2 wind, Vector3 dir)
        {
            var d = new Vector2(dir.x, dir.z); if (d.sqrMagnitude < 1e-6f) return 0f;
            return -Vector2.Dot(wind, d.normalized);
        }
        // a cutoff with a way back: off at "off" or more (over "off" for the load), back on only under "on"
        public static bool Blocked(bool was, float x, float off, float on, bool offAtEqual) => was ? x >= on : (offAtEqual ? x >= off : x > off);
        public static float WindShare(WindLoadRules r, float headwind) => headwind >= 0f ? Curve(r.headwind, headwind, true) : Curve(r.tailwind, -headwind, true);
        // PLAY-FIX-4: a slowing taken down: speedShare is what is left of his speed, lossShare the part of the loss that counts (1 = all of it, exactly as it was)
        public static float Less(float speedShare, float lossShare) => lossShare >= 1f ? speedShare : 1f - (1f - speedShare) * Mathf.Max(0f, lossShare);
        public static float LoadShare(WindLoadRules r, float kg) => Curve(r.load, Mathf.Max(0f, kg), false);
        // snow x wind x load with the floor; the floor never lifts you over the snow's own share (still air and no load = as before)
        public static float Combine(WindLoadRules r, float snow, float wind, float load) => Mathf.Max(snow * wind * load, Mathf.Min(snow, r.floor));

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
        public static float SinkShare(BearingRules b, MoverSpec m) => SinkShare(b, KPa(m));
        public static float SinkShare(BearingRules b, float p)
        {
            if (float.IsPositiveInfinity(p) || b == null || b.sinkByKPa == null || b.sinkByKPa.length == 0) return 1f;
            return Mathf.Clamp01(b.sinkByKPa.Evaluate(p));
        }

        public static Terms Ground(GroundRules g, MoverSpec m, float looseDepth, GroundKind kind, float snowLossShare = 1f)
        {
            var t = new Terms { CanRun = true };
            float ratio = Mathf.Max(0f, looseDepth) / Mathf.Max(0.05f, m.leg);
            if (looseDepth < g.bareUnder && kind == GroundKind.Ice) { t.Speed = t.SpeedAll = 1f; t.Effort = 1f; t.Ice = true; return t; }
            SnowCurve(g.snow, ratio, out t.Speed, out t.Effort);
            // S0-MOVE-4: the plough. Between stepping over the snow and pushing through it (the depth/leg band where ANIM's
            // bodies change gait) the legs add drag of their own; walkers only (a load with mass rides or rolls)
            t.Plough = m.massKg > 0f ? 0f : Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(g.ploughFrom, Mathf.Max(g.ploughFrom + 0.01f, g.ploughFull), ratio));
            t.Speed *= Mathf.Lerp(1f, g.ploughSpeed, t.Plough); t.Effort *= Mathf.Lerp(1f, g.ploughEffort, t.Plough);
            // PLAY-FIX-4 (the director 12-31): the loose snow's own loss, the curve and the plough together, times the share the caller gives;
            // his own body asks with GroundRules.snowLossShare, the machines ask without it (all of the loss, as before)
            t.SpeedAll = t.Speed; t.Speed = Less(t.Speed, snowLossShare);
            if (looseDepth < g.bareUnder)
            {
                if (kind == GroundKind.Rock) { t.Speed = t.SpeedAll = g.rockSpeed; t.Effort = g.rockEffort; }
                else if (kind == GroundKind.Rubble) { t.Speed = t.SpeedAll = g.rubbleSpeed; t.Effort = g.rubbleEffort; }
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
                float full = Mathf.Min(1f, Mathf.Pow(Mathf.Min(1f, tob), m.slopeLossMul)); // the whole loss: a scramble keeps it
                speed = 1f - (1f - full) * Mathf.Clamp01(s.uphillLossShare); // UPHILL-HALF (the director 12-31): walking and running uphill lose only this share of it
                effortMul = 1f + s.upEffortPerGrade * g;
                if (alongDeg > s.steepFromDeg) effortMul *= 1f + s.steepEffortPerDeg * (alongDeg - s.steepFromDeg); // STAM-1: the steep rise
                if (alongDeg >= m.refuseUpDeg) { refused = true; speed = 0f; }
                else if (alongDeg >= s.scrambleFromDeg) { scramble = true; speed = Mathf.Min(full, s.scrambleSpeed); effortMul *= s.scrambleEffortMul; }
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

        // STAM-1: one step. effort = the walk's (ground x slope, no run factor). Drains: the run by the second, effort over sustain
        // by the metre, the load over freeKg by the metre (swings spend apart). Refills only when nothing drains and no swing is on,
        // faster near a fire; never over top (the cold's cap)
        public static float StaminaStep(StaminaRules r, float stamina, float top, float effort, bool moving, bool running, float metres, float kg, bool working, bool nearFire, float dt, ref bool exhausted)
        { float wait = 0f; return StaminaStep(r, stamina, top, effort, moving, running, metres, kg, working, nearFire, dt, ref exhausted, ref wait); }
        // STAM-2 (director 12-14): `wait` = the refill delay left; any use (a drain, a swing) sets it to refillDelayS, the refill starts once it is spent
        public static float StaminaStep(StaminaRules r, float stamina, float top, float effort, bool moving, bool running, float metres, float kg, bool working, bool nearFire, float dt, ref bool exhausted, ref float wait, float extraDrain = 0f, float refillMul = 1f)
        {
            float m = moving ? Mathf.Max(0f, metres) : 0f, drain = Mathf.Max(0f, extraDrain); // PLAY-1: the height cost
            if (running) drain += r.runDrainPerS * dt;
            if (moving && effort > r.sustain) drain += (effort - r.sustain) * (r.drain * dt + r.drainPerMetre * m);
            if (moving && kg > r.freeKg) drain += (kg - r.freeKg) * r.loadPerKgM * m;
            if (drain > 0f || working) wait = r.refillDelayS;
            else if (wait > 0f) wait = Mathf.Max(0f, wait - dt);
            if (drain > 0f) stamina -= drain;
            else if (!working && wait <= 0f) stamina += (moving ? r.refillMoving : r.refillRest) * (nearFire ? r.fireRefillMul : 1f) * Mathf.Max(0f, refillMul) * dt;
            stamina = Mathf.Clamp(stamina, 0f, Mathf.Min(top, r.max));
            if (stamina <= 0f) exhausted = true;
            else if (exhausted && stamina >= r.recoverAt) exhausted = false;
            return stamina;
        }
        // PLAY-1 step 2: hands on the ground. deg = the real uphill slope along the way. Hands when deg is in [from, to) on ground that
        // takes hands; refused at to or over. speedShare = the share of the (sped-up) walk that climbs handsRate m/min of height.
        public static bool Hands(ClimbRules c, float deg, bool handsGround, float walkSpeed, out float speedShare, out bool refused)
        {
            speedShare = 1f; refused = false;
            if (c == null || c.handsFromDeg <= 0f || !handsGround || deg < c.handsFromDeg) return false;
            if (deg >= c.handsToDeg) { refused = true; speedShare = 0f; return false; }
            float rate = Mathf.Lerp(c.handsRateFrom, c.handsRateTo, Mathf.InverseLerp(c.handsFromDeg, Mathf.Max(c.handsFromDeg + 1f, c.handsRateToDeg), deg));
            speedShare = rate / 60f / Mathf.Max(0.1f, Mathf.Sin(deg * Mathf.Deg2Rad)) / Mathf.Max(0.05f, walkSpeed * Mathf.Max(0.01f, c.walkSpeedMul));
            return true;
        }
        // PLAY-1 step 2: stamina for this much height gained on a slope of deg. Free under freeDeg (the refill runs as on the flat),
        // fading in to the full rate at fullCostDeg (director 12-16: going up a little must not be a chore); nothing going down
        public static float ClimbShare(ClimbRules c, float deg) => c == null ? 0f : Mathf.Clamp01(Mathf.InverseLerp(c.freeDeg, Mathf.Max(c.freeDeg + 0.01f, c.fullCostDeg), deg));
        // ANIM-2e: the hands share is his speed ALONG the slope; the walker's speed is over the map (it was given the share as it stood: 14.8 m of height a minute at 45 deg, not 10.5)
        public static float HandsMapShare(float speedShare, float deg) => speedShare * Mathf.Cos(Mathf.Clamp(deg, 0f, 89f) * Mathf.Deg2Rad);
        // ANIM-2e: on hands ground (the fall line in the hands band) going down or across costs too: the height the same metres along the slope would have gained going straight up,
        // at the hands rate, x the down share (straight down) or the across share (level across); it fades out as the way turns uphill (there the height cost itself is charged).
        // downDot = how far the way points down the fall line (1 straight down, 0 across, under 0 uphill); flatDist = metres over the map
        public static float HandsOffUpCost(ClimbRules c, float flatDist, float fallDeg, float downDot, bool handsGround)
        {
            if (c == null || c.handsFromDeg <= 0f || !handsGround || flatDist <= 0f || fallDeg < c.handsFromDeg || fallDeg >= c.handsToDeg) return 0f;
            downDot = Mathf.Clamp(downDot, -1f, 1f); float rad = fallDeg * Mathf.Deg2Rad;
            float along = flatDist / Mathf.Max(0.1f, Mathf.Cos(Mathf.Atan(Mathf.Tan(rad) * Mathf.Abs(downDot)))); // metres along the slope
            float share = downDot >= 0f ? Mathf.Lerp(c.handsAcrossStaminaShare, c.handsDownStaminaShare, downDot) : c.handsAcrossStaminaShare * (1f + downDot);
            return along * Mathf.Sin(rad) * c.staminaPerMetreUp * c.handsStaminaMul * share;
        }
        public static float ClimbCost(ClimbRules c, float dy, float deg, bool hands) => c == null || dy <= 0f ? 0f : dy * c.staminaPerMetreUp * ClimbShare(c, deg) * (hands ? c.handsStaminaMul : 1f);

        // STAM-1: the top of the bar by warmth 0..100, a share of max
        public static float TopShare(StaminaRules r, float warmth) => r.topByWarmth == null || r.topByWarmth.length == 0 ? 1f : Mathf.Clamp01(r.topByWarmth.Evaluate(warmth));
        // STAM-1: stamina per m walking up this slope on firm ground, nothing carried
        public static float SlopeCost(StaminaRules r, SlopeRules s, MoverSpec m, float deg)
        {
            Slope(s, m, deg, out _, out float e, out bool refused, out _);
            return refused ? float.PositiveInfinity : Mathf.Max(0f, e - r.sustain) * r.drainPerMetre;
        }
    }
}
