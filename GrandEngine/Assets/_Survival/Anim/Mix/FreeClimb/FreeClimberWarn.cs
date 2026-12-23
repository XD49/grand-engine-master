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

        float warnDeg, warnT, slipT = 9f, slipWait, swayM;
        readonly Vector3[] swayTip = new Vector3[4];
        /// <summary>How far his body sways on the hold now, m each way</summary>
        public float WarnSwayM => swayM;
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
            // B19 (the Lead, 12-23: the shake could barely be seen from the game camera): his body sways too, small under warnHardAt, clear under warnSlipAt
            float sway = st == 3 ? S.warnSwayHardM : st == 2 ? S.warnSwayM : 0f;
            swayM = Mathf.MoveTowards(swayM, sway, Mathf.Max(0.01f, S.warnSwayHardM) * dt / 0.5f);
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
            // B24: one strength over the sway and the shake (the panel's 'warning shake')
            float sway = swayM * S.warnShake;
            if (sway > 0.0005f)
            {
                for (int i = 0; i < 4; i++) swayTip[i] = limb[i].C.position;
                var across = Vector3.Cross(U, N).normalized;
                float w = warnT * 2f * Mathf.PI;
                var by = across * (sway * (0.7f * Mathf.Sin(w * 1.1f) + 0.3f * Mathf.Sin(w * 2.7f + 1f)));
                by += N * (sway * 0.5f * Mathf.Sin(w * 0.8f + 2f));
                by += U * (sway * 0.4f * Mathf.Sin(w * 1.7f + 0.4f));
                hips.position += by;
                // his arms are near their full length on a hold: where a hand would come off it, his body stays that much nearer
                for (int pass = 0; pass < 2; pass++)
                {
                    for (int i = 0; i < 2; i++)
                    {
                        var l = limb[i];
                        float len = (l.B.position - l.A.position).magnitude + (l.C.position - l.B.position).magnitude;
                        var d = swayTip[i] - l.A.position;
                        float over = d.magnitude - len * 0.99f;
                        if (over > 0f) hips.position += d.normalized * over;
                    }
                }
                // hands and toes stay where the hold has them
                for (int i = 0; i < 4; i++)
                {
                    var l = limb[i];
                    var keep = l.C.rotation;
                    MixBody.TwoBone(l.A, l.B, l.C, swayTip[i]);
                    l.C.rotation = keep;
                }
            }
            // past 90 degrees an elbow goes through his chest
            float swing = Mathf.Min(90f, warnDeg * S.warnShake);
            if (swing > 0.01f)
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
                    float a = swing * share * (0.65f * Mathf.Sin(ph) + 0.35f * Mathf.Sin(ph * 1.73f + 0.7f));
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
