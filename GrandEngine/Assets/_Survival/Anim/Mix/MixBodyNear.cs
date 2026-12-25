using GE.Survival.Move;
using UnityEngine;

namespace GE.Survival.AnimMix
{
    // ANIM-4 (Coder 2's key pass, 12-23): what is close to him in the walk's poses. The rifle comes up across his chest when a wall is nearer than its muzzle, by no more than it needs;
    // the landing squat stays on the ground; the mantle's wide leg comes in.
    public sealed partial class MixBody
    {
        float nearW, nearV, nearAsk, nearNow, nearYaw, nearRate, landLift; bool nearSeen; float landT = -9f;
        /// <summary>How far the rifle is raised for a wall in front of it, 0 to 1; what the wall asks for now; how far the landing pose is lifted out of the ground, m</summary>
        public float NearW => nearW; public float NearAsk => nearAsk; public float LandLift => landLift;
        static readonly RaycastHit[] nearHits = new RaycastHit[16];

        void NearPose(float w, Vector3 p0, Quaternion q0, Quaternion frame, out Vector3 hp, out Quaternion rq)
        {
            var s = Settings; rq = Quaternion.Slerp(q0, frame * Quaternion.LookRotation(s.nearBarrel.normalized, s.nearTop), w); hp = Vector3.Lerp(p0, chestB.position + frame * s.nearPos, w);
        }
        void NearWall()
        {
            var s = Settings; float dt = Time.deltaTime; nearAsk = nearNow = 0f;
            bool can = s.nearRaise && climb == null && !exiting && !Dead && !rolling && !MoveAct.Busy && RifleOn && stowW < 0.5f && !(reachT >= 0f && !tookIt) && handsLayerW < 0.1f && study == null && chestB && armR && foreR && handR;
            Vector3 p0 = Vector3.zero; Quaternion q0 = Quaternion.identity, frame = Quaternion.identity;
            if (chestB && handR)
            {
                var f = Vector3.ProjectOnPlane(chestB.rotation * chestBind * Vector3.forward, Vector3.up); frame = Quaternion.LookRotation(f.sqrMagnitude > 0.01f ? f : transform.forward, Vector3.up); p0 = handR.position; q0 = handR.rotation * s.gripRot;
            }
            if (can)
            {
                float k = s.rifleLength / 0.9f; Vector3 Root(Vector3 hp, Quaternion rq) => hp + rq * Quaternion.Inverse(s.gripRot) * Vector3.Scale(s.gripPos, handR.lossyScale);
                Vector3 tip = new Vector3(0f, 0.06f, 0.65f) * k, fore = new Vector3(0f, 0.05f, 0.40f) * k, mag = new Vector3(0f, -0.12f, 0.1f) * k;
                // from his own axis to where the muzzle would be: a wall, not a man (what moves by itself is no wall); now, and where his walk and his turn bring it in nearLeadS
                var axis = Walker.transform.position; var v = Walker.Controller.velocity; v.y = 0f; var tip0 = Root(p0, q0) + q0 * tip;
                float Ask(Quaternion turn, Vector3 to, float lead)
                {
                    var o = axis; o.y = to.y; var d = turn * (to - o); float len = d.magnitude, best = float.MaxValue; int hit = -1; if (len < 0.05f) return 0f; d /= len;
                    int n = Physics.RaycastNonAlloc(o, d, nearHits, len + Mathf.Max(0f, Vector3.Dot(v, d)) * lead + s.nearGapM, ~0, QueryTriggerInteraction.Ignore);
                    for (int i = 0; i < n; i++) { var c = nearHits[i].collider; if (!c || c is CharacterController || c.transform.IsChildOf(Walker.transform) || (c.attachedRigidbody && !c.attachedRigidbody.isKinematic)) continue; if (nearHits[i].distance < best) { best = nearHits[i].distance; hit = i; } }
                    if (hit < 0) return 0f;
                    var nr = nearHits[hit].normal; nr.y = 0f; if (nr.sqrMagnitude < 0.04f || Vector3.Dot(nr, d) > 0f) nr = -d; nr.Normalize(); var pt = nearHits[hit].point + nr * (s.nearGapM + Mathf.Max(0f, -Vector3.Dot(v, nr)) * lead);
                    bool Off(Vector3 p) => Vector3.Dot(o + turn * (p - o) - pt, nr) >= 0f;
                    bool Clear(float w) { NearPose(w, p0, q0, frame, out var hp, out var rq); var r = Root(hp, rq); return Off(r + rq * tip) && Off(r + rq * fore) && Off(r + rq * mag); }
                    if (Clear(0f)) return 0f; float lo = 0f, hi = 1f; for (int i = 0; i < 8; i++) { float mid = (lo + hi) * 0.5f; if (Clear(mid)) hi = mid; else lo = mid; } return hi;
                }
                float yaw = Mathf.Atan2(tip0.x - axis.x, tip0.z - axis.z) * Mathf.Rad2Deg, rate = nearSeen && dt > 1e-4f ? Mathf.Clamp(Mathf.DeltaAngle(nearYaw, yaw) / dt, -720f, 720f) : 0f; nearYaw = yaw; nearSeen = true;
                nearRate = Mathf.Lerp(nearRate, rate, 1f - Mathf.Exp(-dt / 0.03f)); nearNow = Ask(Quaternion.identity, tip0, 0.03f); nearAsk = Mathf.Max(nearNow, Ask(Quaternion.identity, tip0, s.nearLeadS));
                // ANIM-5 (Coder 2, 12-23: 18 cm in a wall 65 deg to his side): he swings round to the view as he sets off. All of the way he will turn in the lead, not only its end
                if (Mathf.Abs(nearRate) > 20f) for (int i = 1; i <= 4; i++) { float a = nearRate * s.nearTurnLeadS * i * 0.25f; if (Mathf.Abs(a) > 100f) a = 100f * Mathf.Sign(a); nearAsk = Mathf.Max(nearAsk, Ask(Quaternion.Euler(0f, a, 0f), tip0, s.nearLeadS)); }
                // raised already: also along the muzzle as it is now. Past a block's corner the line he aims along is free, and on its way down to it the muzzle went through the corner (15 cm, 40 deg off)
                if (nearW > 0.01f) { NearPose(Mathf.Clamp01(nearW), p0, q0, frame, out var h2, out var r2); nearAsk = Mathf.Max(nearAsk, Ask(Quaternion.identity, Root(h2, r2) + r2 * tip, s.nearLeadS)); }
            }
            else { nearSeen = false; nearRate = 0f; }
            float was = nearW; nearW = Mathf.SmoothDamp(nearW, nearAsk, ref nearV, nearAsk > nearW ? s.nearUpS : s.nearDownS, 8f, dt); { float must = Mathf.MoveTowards(was, nearNow, 12f * dt); if (must > nearW) { nearW = must; nearV = Mathf.Max(nearV, 0f); } } /* it would be in the wall this moment: as fast as an arm goes */ if (nearW < 0.002f && nearAsk <= 0f) { nearW = nearV = 0f; return; }
            if (!chestB || !armR || !foreR || !handR || Dead) return; // a climb begins with it raised: it goes down into the climb's own arms, no snap
            NearPose(Mathf.Clamp01(nearW), p0, q0, frame, out var h1, out var r1); TwoBone(armR, foreR, handR, h1); handR.rotation = r1 * Quaternion.Inverse(s.gripRot);
        }

        /// <summary>The landing clip is a jump down off a ledge: its body goes half a metre under its start. After a fall his lower toe is kept on the ground, the squat stays</summary>
        void LandFloor()
        {
            var s = Settings; float dt = Time.deltaTime; if (!hips || !toeL || !toeR) return; bool on = s.landOnGround && climb == null && !exiting && !Dead && !rolling && !falling && Time.time - landT < 1.5f; float want = 0f;
            if (on) { float U(Transform t) => GroundAt(t.position.x, t.position.z, Walker.transform.position.y + 0.4f) - t.position.y; want = Mathf.Clamp(Mathf.Max(U(toeL), U(toeR)) - 0.01f, 0f, 0.8f); }
            landLift = Mathf.MoveTowards(landLift, want, (want > landLift ? 4f : 2f) * dt); if (landLift > 0f) hips.position += Vector3.up * landLift;
        }

        /// <summary>The mantle's clip swings the right leg out to the side (72 cm from the hips): past mantleLegM only a share of it is shown</summary>
        void LegIn(Transform up, Transform lo, Transform ft, Transform toe, float side)
        {
            if (!up || !lo || !ft || !toe || !hips) return; var s = Settings; var rt = Quaternion.Euler(0f, climbRot.eulerAngles.y, 0f) * Vector3.right * side; if (Mathf.Abs(Vector3.Dot(climbRot * climb.into, rt)) > 0.5f) return;
            float over = Vector3.Dot(toe.position - hips.position, rt) - s.ledge.mantleLegM; if (over <= 0f) return;
            // eased in from the line on: no corner in the toe's path
            float cut = over * over / (over + 0.05f) * (1f - s.ledge.mantleLegShare); LegTo(up, lo, ft, ft.position - rt * (cut * climbW));
        }
        void LegsIn() { if (climb == null || climb.name != "climb low b" || Settings.ledge.mantleLegShare >= 1f) return; LegIn(upL, loL, ftL, toeL, -1f); LegIn(upR, loR, ftR, toeR, 1f); }
    }
}
