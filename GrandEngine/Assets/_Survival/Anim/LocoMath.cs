using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Anim
{
    // The pure rules under the body (tested in EditMode). The mover decides where the character is; these only say how the
    // body shows it: which gait and how fast to play it, where a foot goes, how far the hips drop, how much to lean.
    public static class LocoMath
    {
        public struct Gait { public float Param, Rate, Warp; }

        // The blend tree holds idle / walk / run / sprint at parameters 0 / 1 / 2 / 3. Speeds are in the body's units.
        // stride ON: pick the clip nearest the speed (walk -> run where the two clip speeds' geometric mean is, which for real
        // clips lands near the human walk-run switch, about 2 m/s), then cover what is left half by cadence (playback rate)
        // and half by stride length (Warp: the feet are placed further along / closer in by the IK).
        // stride OFF (the usual code): blend by the share of 'full speed', play at 1, no warp. The difference is the foot slide.
        public static Gait GaitFor(float speed, StrideSettings s, bool strideOn)
        {
            speed = Mathf.Max(0f, speed);
            if (!strideOn) return new Gait { Param = Mathf.Clamp01(speed / Mathf.Max(0.01f, s.naiveRunSpeed)) * 2f, Rate = 1f, Warp = 1f };
            float p = ParamFor(speed, s);
            return Split(speed, p, s);
        }

        // the gait parameter for a speed: 0..1 fades idle into walk, then 1 / 2 / 3 with short blends at the switch speeds
        public static float ParamFor(float speed, StrideSettings s)
        {
            float w = Mathf.Max(0.05f, s.walkClipSpeed), r = Mathf.Max(w, s.runClipSpeed), sp = Mathf.Max(r, s.sprintClipSpeed);
            float fade = w * s.idleFadeShare;
            if (speed < fade) return speed / Mathf.Max(0.01f, fade);
            float rs = s.switchRunClipSpeed > 0f ? s.switchRunClipSpeed : r; // the switch speeds' run (a swapped-in run clip keeps the old ones)
            float t1 = Mathf.Sqrt(w * rs), t2 = Mathf.Sqrt(rs * Mathf.Max(rs, sp)), b = s.switchBand;
            if (speed < t1 * (1f - b)) return 1f;
            if (speed < t1 * (1f + b)) return 1f + Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(t1 * (1f - b), t1 * (1f + b), speed));
            if (speed < t2 * (1f - b)) return 2f;
            if (speed < t2 * (1f + b)) return 2f + Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(t2 * (1f - b), t2 * (1f + b), speed));
            return 3f;
        }

        // the ground speed the blend tree shows at a parameter (linear between neighbours)
        public static float ClipSpeedAt(float param, StrideSettings s)
        {
            param = Mathf.Clamp(param, 0f, 3f);
            if (param <= 1f) return param * s.walkClipSpeed;
            if (param <= 2f) return Mathf.Lerp(s.walkClipSpeed, s.runClipSpeed, param - 1f);
            return Mathf.Lerp(s.runClipSpeed, s.sprintClipSpeed, param - 2f);
        }

        // cover speed / clip speed half by cadence, half by stride length, inside the limits
        public static Gait Split(float speed, float param, StrideSettings s)
        {
            float clip = ClipSpeedAt(param, s);
            if (param < 1f) clip = s.walkClipSpeed; // fading in from idle: the walk part plays at the walk's own measure
            float ratio = clip > 0.01f ? speed / clip : 1f;
            if (param < 1f) ratio = Mathf.Max(ratio, s.idleFadeShare);
            if (!s.strideLength) return new Gait { Param = param, Rate = Mathf.Clamp(ratio, 0.3f, 3f), Warp = 1f }; // cadence only
            float rate = Mathf.Clamp(Mathf.Sqrt(ratio), s.minRate, s.maxRate);
            float warp = Mathf.Clamp(ratio / rate, s.minWarp, s.maxWarp);
            return new Gait { Param = param, Rate = rate, Warp = warp };
        }

        // how far the hips must drop so a leg of length `leg` reaches a foot moved from `along` to `along * warp` (m)
        public static float WarpDrop(float leg, float along, float warp)
        {
            float a0 = Mathf.Min(Mathf.Abs(along), leg * 0.95f), a1 = Mathf.Min(Mathf.Abs(along * warp), leg * 0.95f);
            return Mathf.Max(0f, Mathf.Sqrt(leg * leg - a0 * a0) - Mathf.Sqrt(leg * leg - a1 * a1));
        }

        // how deep a foot sinks into snow of this depth
        public static float Sink(float snowDepth, SnowStepSettings s) => Mathf.Min(Mathf.Max(0f, snowDepth - s.thinDepth) * s.sinkShare, s.maxSink);

        // the hips drop so the lower foot reaches its ground: need = how far each foot's ground is under the root plane
        public static float HipDrop(float rootY, float groundL, float groundR, float cap) =>
            Mathf.Clamp(Mathf.Max(rootY - groundL, rootY - groundR, 0f), 0f, cap);

        // where a foot goes: its own ground + its animated height over the root plane (keeps the swing) + extra lift
        public static float FootY(float rootY, float animatedY, float groundY, float lift, float maxLiftAboveAnim)
        {
            float h = animatedY - rootY;
            float y = groundY + h + lift;
            return Mathf.Min(y, animatedY + maxLiftAboveAnim + lift);
        }

        // 0 when the foot is on its plant height, 1 when it is 0.15 m or more above it (mid swing)
        public static float SwingShare(float footHeightOverPlant) => Mathf.Clamp01(footHeightOverPlant / 0.15f);

        // lean in degrees (positive = forward) for the slope along the way you go, degrees (positive = uphill)
        public static float Lean(float slopeAlongDeg, LeanSettings s)
        {
            float k = slopeAlongDeg >= 0f ? s.perSlopeDeg : s.perSlopeDeg * s.downhillShare;
            return Mathf.Clamp(slopeAlongDeg * k, -s.maxDeg, s.maxDeg);
        }

        // slope along a flat direction, degrees (positive = uphill), from heights span ahead and behind
        public static float SlopeAlong(IGroundQuery g, Vector3 at, Vector3 dir, float span)
        {
            dir.y = 0f; if (dir.sqrMagnitude < 1e-6f) return 0f; dir.Normalize();
            float a = g.SurfaceHeight(at.x + dir.x * span, at.z + dir.z * span), b = g.SurfaceHeight(at.x - dir.x * span, at.z - dir.z * span);
            return Mathf.Atan2(a - b, 2f * span) * Mathf.Rad2Deg;
        }

        public static Vector3 Normal(IGroundQuery g, float x, float z, float span)
        {
            float hx = g.SurfaceHeight(x + span, z) - g.SurfaceHeight(x - span, z), hz = g.SurfaceHeight(x, z + span) - g.SurfaceHeight(x, z - span);
            return new Vector3(-hx, 2f * span, -hz).normalized;
        }

        // the tilt for a sole on this normal, limited to maxDeg and scaled by share
        public static Quaternion SoleTilt(Vector3 normal, float maxDeg, float share)
        {
            var full = Quaternion.FromToRotation(Vector3.up, normal);
            full.ToAngleAxis(out float ang, out var axis);
            if (ang > 180f) ang -= 360f;
            if (axis.sqrMagnitude < 1e-6f || Mathf.Abs(ang) < 1e-3f) return Quaternion.identity;
            return Quaternion.AngleAxis(Mathf.Clamp(ang, -maxDeg, maxDeg) * share, axis);
        }

        // the forward lean of a body line (e.g. hips to neck) in degrees: + = toward fwd, 0 = straight up
        public static float Pitch(Vector3 line, Vector3 fwd)
        {
            fwd.y = 0f; if (fwd.sqrMagnitude < 1e-6f) return 0f; fwd.Normalize();
            return Mathf.Atan2(Vector3.Dot(line, fwd), Mathf.Max(1e-4f, line.y)) * Mathf.Rad2Deg;
        }

        // 6: the lean to add to a torso leaning `now` degrees so that it stays at most `cap` (share 0 = no cap, 1 = the full cap).
        // It may come out negative: the clip itself leans past the cap and is taken back
        public static float CapLean(float now, float add, float cap, float share)
        {
            float want = now + add; if (want <= cap) return add;
            return add - (want - cap) * Mathf.Clamp01(share);
        }

        // 6: a running sole's height over its ground. The lowest freeShare of the knee height is kept as the clip has it (the
        // foot leaves and meets the ground as the clip does, so plants and locking still read it); above that the rise is cut
        // to `lift` of the clip's, and never over capShare of the knee height (share 0 = the clip as it is). Under the ground
        // (negative) is left alone
        public static float RunFoot(float over, float knee, float freeShare, float lift, float capShare, float share)
        {
            float free = knee * freeShare; if (over <= free) return over;
            share = Mathf.Clamp01(share);
            float h = free + (over - free) * Mathf.Lerp(1f, lift, share);
            float cap = knee * capShare; if (h > cap) h = Mathf.Lerp(h, cap, share);
            return h;
        }

        // ANIM-FIX-1: the torso's twist (chest yaw over the hips) as it should be shown. The clips swing the shoulders too far
        // and too fast (a loaded pack locks the torso): the swing about its slow middle is low-passed (smooth, seconds: slower)
        // and kept at `keep` (smaller). The middle itself (a lasting turn, the rest pose's own offset) is kept as it is.
        public struct TwistFilter
        {
            public float Mid, Slow; bool have;
            public float Step(float raw, float dt, float keep, float smooth, float midSeconds)
            {
                if (!have) { Mid = Slow = raw; have = true; }
                Mid = Damp(Mid, raw, midSeconds, dt); Slow = Damp(Slow, raw, smooth, dt);
                return Mid + (Slow - Mid) * keep;
            }
            public void Reset() { have = false; }
        }

        // the signed turn (degrees, about the up axis as Quaternion.AngleAxis(x, up) turns) of line b against line a, both flattened to the ground
        public static float YawBetween(Vector3 a, Vector3 b)
        {
            a.y = 0f; b.y = 0f; if (a.sqrMagnitude < 1e-8f || b.sqrMagnitude < 1e-8f) return 0f;
            return Vector3.SignedAngle(a, b, Vector3.up);
        }

        public static float Damp(float current, float target, float seconds, float dt) =>
            seconds <= 0f ? target : Mathf.Lerp(current, target, 1f - Mathf.Exp(-dt / seconds));
    }
}
