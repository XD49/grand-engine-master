using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.AnimMix
{
    // CLIMB-2 B35 (the director, 12-23: "Shouldn't we keep tumbling or sliding down until we reach anything walkable?").
    // The walker's own rules hold him still on rock up to 50 degrees (there his hands would hold him), so he stood up in the middle of the slope.
    // Down after a stamina fall or a push-off he is carried down the fall line here, till the ground under him is one he can walk on.
    public sealed partial class FreeClimber
    {
        // along the ground: how fast he gets faster on a steep slope, m/s per s; the most he goes, m/s; how he slows on walkable ground, m/s per s
        const float DownAccel = 8f;
        const float DownTopMs = 8f;
        const float DownBrake = 11f;
        // something stands in his way: no nearer to walkable ground after this long, he gets up where he is, s
        const float DownStuckS = 1.2f;
        // steeper than this is a wall: he falls off it, deg
        const float DownMostDeg = 75f;
        float downV;
        float downStuck;
        bool downSteep;
        Vector3 downWay;
        Vector3 downWas;
        /// <summary>For the gate: carried down the slope now, and how fast along the ground, m/s</summary>
        public bool Tumbling => tumbling;
        public float DownMs => tumbling ? downV : 0f;
        /// <summary>How many times he was stopped on ground too steep to walk because something stood in the way</summary>
        public int DownStucks { get; private set; }

        /// <summary>The ground under these feet is too steep to walk on (or it is where he is going): the way down it and its angle</summary>
        bool SteepAt(Vector3 feet, Vector3 going, out Vector3 way, out float deg)
        {
            way = going;
            deg = 0f;
            if (!LedgeFind.Down(Q, feet + Vector3.up * 0.5f, 1.4f, out var g, out var n, out _)) return false;
            deg = Deg(n);
            if (deg >= SlopeFrom)
            {
                way = MixClimber.Flat(n).normalized;
                return true;
            }
            // a soft patch on a slope is not its foot
            if (going == Vector3.zero) return false;
            const float ahead = 0.6f;
            if (!LedgeFind.Down(Q, g + going * ahead + Vector3.up * 0.5f, 2.5f, out var g2, out _, out _)) return false;
            float fall = Mathf.Atan2(g.y - g2.y, ahead) * Mathf.Rad2Deg;
            if (fall < SlopeFrom) return false;
            deg = fall;
            return true;
        }

        // let go on a slope the walker stood with his feet in it, and was put out of it in the next frame (up to 46 cm): he is put on it at once,
        // the bottom of his capsule touching it
        bool tumbleNow;
        void ClearOfSlope(ref Vector3 p, Vector3 from)
        {
            if (!LedgeFind.Down(Q, from, 1.6f, out var g, out var n, out _)) return;
            float deg = Deg(n);
            if (deg < 15f || deg > DownMostDeg) return;
            float r = Player.Controller.radius + Player.Controller.skinWidth;
            p.y = Mathf.Max(p.y, g.y + r * (1f / Mathf.Cos(deg * Mathf.Deg2Rad) - 1f) + 0.01f);
        }

        // the ground under him as the picture has it, against the walker's feet: on a very steep slope it comes and goes, he does not jump with it
        float lieGround;
        bool lieGroundHave;
        float lieFeetY;
        const float LieGroundMs = 3f;
        float GroundSoft(float to)
        {
            if (lying != Lie.Roll)
            {
                lieGroundHave = false;
                return to;
            }
            float feetY = Player.transform.position.y;
            // at a steep slope's foot the ground comes up to him as fast as he falls: held back there, he was drawn up to 40 cm down in it
            float fell = lieGroundHave ? Mathf.Max(0f, lieFeetY - feetY) : 0f;
            lieFeetY = feetY;
            float most = LieGroundMs * Time.deltaTime;
            lieGround = lieGroundHave ? Mathf.Clamp(to, lieGround - most, lieGround + most + fell) : to;
            lieGroundHave = true;
            return lieGround;
        }

        // at the foot he is still tilted as the slope was while the flat is already under him: his head went into it for a few frames.
        // Hips and head keep this far off the ground, out along the way his back or belly faces; let down again no faster than LieGroundMs
        const float LieClearM = 0.09f;
        Transform lieHead;
        float lieLift, lieUp, lieLimb;
        Transform[] lieLimbs;
        // knees and toes: he is eased out for them, by this much at most, this fast; a jump would show more than a toe in the rock
        const float LieLimbM = 0.25f, LieLimbMs = 2.5f;
        void LieClear()
        {
            if (!lieHead) lieHead = Mix.Anim.GetBoneTransform(HumanBodyBones.Head);
            float need = 0f;
            if (lying == Lie.Roll || lying == Lie.Settle) need = Mathf.Max(LieIn(hips.position, lieN), LieIn(lieHead.position, lieN));
            lieLift = Mathf.Max(need, lieLift - LieGroundMs * Time.deltaTime);
            if (lieLift > 0f) hips.position += lieN * lieLift;
            // the flat at the foot: straight up
            need = 0f;
            if (lying == Lie.Roll || lying == Lie.Settle) need = Mathf.Max(LieIn(hips.position, Vector3.up), LieIn(lieHead.position, Vector3.up));
            lieUp = Mathf.Max(need, lieUp - LieGroundMs * Time.deltaTime);
            if (lieUp > 0f) hips.position += Vector3.up * lieUp;
            lieLimbs ??= System.Array.ConvertAll(new[] { HumanBodyBones.LeftLowerLeg, HumanBodyBones.RightLowerLeg, HumanBodyBones.LeftToes, HumanBodyBones.RightToes }, b => Mix.Anim.GetBoneTransform(b));
            need = 0f;
            if (lying == Lie.Roll || lying == Lie.Settle)
                foreach (var b in lieLimbs)
                    if (b) need = Mathf.Max(need, LieIn(b.position, lieN) - LieClearM + 0.02f);
            need = need > 0.02f ? Mathf.Min(need, LieLimbM) : 0f;
            lieLimb = Mathf.MoveTowards(lieLimb, need, (need > lieLimb ? LieLimbMs : LieGroundMs) * Time.deltaTime);
            if (lieLimb > 0f) hips.position += lieN * lieLimb;
        }
        float LieIn(Vector3 at, Vector3 way)
        {
            const float from = 0.3f;
            if (!LedgeFind.Ray(Q, at + way * from, -way, from + LieClearM, out var h)) return 0f;
            return from + LieClearM - h.distance;
        }

        /// <summary>He lands on a slope too steep to walk on: he goes on down it. top: the height the fall is judged from</summary>
        bool TumbleOn(float top, int fallsBefore)
        {
            if (tumbling || !Player.Grounded) return false;
            if (!SteepAt(Player.transform.position, Vector3.zero, out _, out float deg) || deg > DownMostDeg) return false;
            if (!LedgeFind.Down(Q, Player.transform.position + Vector3.up * 0.5f, 1.4f, out _, out var n, out _)) return false;
            PushEnd();
            TumbleFrom(top, fallsBefore, n);
            return true;
        }

        void TumbleFrom(float top, int fallsBefore, Vector3 n)
        {
            tumbling = true;
            tumbleTop = top;
            tumblePaid = 0f;
            tumbleStand = 0f;
            tumbleFalls = fallsBefore;
            downV = 0f;
            downStuck = 0f;
            downSteep = true;
            downWay = MixClimber.Flat(n).normalized;
            downWas = Player.transform.position;
            tumbleWasY = downWas.y;
            N = n;
            RollBegin();
            // without the fall's clips too
            if (!(Player.Rules is Still)) Player.Rules = new Still { Inner = Player.Rules, Of = this };
        }

        void TumbleEnd()
        {
            tumbling = false;
            downV = 0f;
            if (lying == Lie.None && Player.Rules is Still s) Player.Rules = s.Inner;
        }

        /// <summary>The walker's step while he goes down: the fall line instead of the keys</summary>
        void DownHill(float dt, ref WalkStep st)
        {
            if (!tumbling) return;
            float cos = 1f;
            if (Player.Grounded)
            {
                downSteep = SteepAt(Player.transform.position, downWay, out var way, out float deg);
                if (downSteep)
                {
                    downWay = Vector3.Slerp(downWay, way, Mathf.Clamp01(8f * dt)).normalized;
                    cos = Mathf.Cos(Mathf.Min(deg, 75f) * Mathf.Deg2Rad);
                    downV = Mathf.MoveTowards(downV, DownTopMs, DownAccel * dt);
                }
                // walkable, but the ground itself still lets him slide (ice, packed snow)
                else if (Body.Sliding)
                {
                    downV = Mathf.Min(downV, st.Target.magnitude);
                    return;
                }
                else downV = Mathf.MoveTowards(downV, 0f, DownBrake * dt);
            }
            else cos = Mathf.Clamp01(MixClimber.Flat(Player.FlatVelocity).magnitude / Mathf.Max(0.1f, downV));
            st.Target = downWay * (downV * cos);
            st.Rate = 40f;
            st.Sprinting = false;
        }

        // held up by something: neither down nor along
        bool DownStuck(float dt)
        {
            var at = Player.transform.position;
            float v = (at - downWas).magnitude / Mathf.Max(1e-4f, dt);
            downWas = at;
            downStuck = downSteep && v < 0.25f ? downStuck + dt : 0f;
            if (downStuck < DownStuckS) return false;
            DownStucks++;
            return true;
        }
    }
}
