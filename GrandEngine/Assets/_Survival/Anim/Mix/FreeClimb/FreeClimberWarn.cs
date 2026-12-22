using UnityEngine;

namespace GE.Survival.AnimMix
{
    // CLIMB-2 B15: the warning before his stamina runs out (the director, 12-23: a warning is wanted), on the body only.
    // Three stages by the stamina he has left on a hold: his arms shake, they shake hard (his knees too), a boot slips and is set again.
    // The thresholds are live settings; sound and the screen can hang on WarnStage later. Hands and toes stay where the hold has them.
    public sealed partial class FreeClimber
    {
        // the boot goes down in the first of these and is set again in the second, s
        const float SlipDownS = 0.12f, SlipBackS = 0.4f;

        /// <summary>0: fresh; 1: arms shake; 2: they shake hard; 3: one more lunge and he falls</summary>
        public int WarnStage { get; private set; }
        /// <summary>How far his elbows swing now, deg each way</summary>
        public float WarnShakeDeg => warnDeg;
        public int Slips { get; private set; }
        /// <summary>How far the slipping boot is from its hold now, m</summary>
        public float SlipNowM { get; private set; }

        float warnDeg, warnT, slipT = 9f, slipWait;
        int slipLimb = 3;

        void WarnStep(float dt)
        {
            int st = 0;
            if (S.tiredWarns && Now == Mode.On && Body && lying == Lie.None)
            {
                float v = Body.Stamina;
                st = v < S.warnSlipAt ? 3 : v < S.warnHardAt ? 2 : v < S.warnAt ? 1 : 0;
            }
            if (st == 3 && WarnStage < 3) slipWait = 0f;
            WarnStage = st;
            float want = st >= 2 ? S.warnHardDeg : st == 1 ? S.warnDeg : 0f;
            warnDeg = Mathf.MoveTowards(warnDeg, want, Mathf.Max(1f, S.warnHardDeg) * dt / 0.4f);
            warnT += dt;
            slipT += dt;
            if (st != 3) return;
            slipWait -= dt;
            if (slipWait > 0f || slipT < SlipDownS + SlipBackS) return;
            slipT = 0f;
            slipLimb = slipLimb == 2 ? 3 : 2;
            slipWait = S.warnSlipEveryS;
            Slips++;
        }

        // after the hold's pose: the elbows (and knees) swing about the line from the joint above to the hand (or foot), which stays where it is
        void WarnPose()
        {
            SlipNowM = 0f;
            if (!bound || Now != Mode.On) return;
            if (warnDeg > 0.01f)
            {
                for (int i = 0; i < 4; i++)
                {
                    var l = limb[i];
                    // his knees shake only once his arms shake hard
                    float share = l.Hand ? 1f : Mathf.InverseLerp(S.warnDeg, S.warnHardDeg, warnDeg) * 0.6f;
                    if (share <= 0f) continue;
                    var axis = l.C.position - l.A.position;
                    if (axis.sqrMagnitude < 1e-6f) continue;
                    float ph = warnT * S.warnHz * 2f * Mathf.PI + i * 1.9f;
                    float a = warnDeg * share * (0.65f * Mathf.Sin(ph) + 0.35f * Mathf.Sin(ph * 1.73f + 0.7f));
                    var keep = l.C.rotation;
                    l.A.rotation = Quaternion.AngleAxis(a, axis.normalized) * l.A.rotation;
                    l.C.rotation = keep;
                }
            }
            float all = SlipDownS + SlipBackS;
            if (slipT >= all) return;
            float e = slipT < SlipDownS ? Mathf.SmoothStep(0f, 1f, slipT / SlipDownS) : 1f - Mathf.SmoothStep(0f, 1f, (slipT - SlipDownS) / SlipBackS);
            var foot = limb[slipLimb];
            var off = -U * (S.warnSlipM * e);
            var rot = foot.C.rotation;
            MixBody.TwoBone(foot.A, foot.B, foot.C, foot.C.position + off);
            foot.C.rotation = rot;
            SlipNowM = off.magnitude;
        }
    }
}
