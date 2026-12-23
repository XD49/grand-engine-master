using UnityEngine;

namespace GE.Survival.AnimMix
{
    // B30 (Coder 2's real keys, 12-23): what Space does at the edge and in a hold with no face above it
    public sealed partial class FreeClimber
    {
        // Coder 5's rule for the climb down, here too: this soon after he goes over the edge Space drops the hold and he jumps, s
        const float EdgeCancelS = 0.25f;
        // from where he has got to back over the walker and into the jump, s
        // the further he had got the longer
        const float EdgeBlendLeast = 0.2f, EdgeBlendMost = 0.7f;
        // the walker stands again a frame or two after the hold is dropped: so long the jump is asked for, s
        const float EdgeJumpS = 0.12f;
        float edgeJumpT, edgeBack, edgeBackS;
        Vector3 edgeFrom;
        float edgeTurned, edgeYaw;
        /// <summary>For the gate: how often Space at the edge dropped the hold for a jump</summary>
        public int EdgeJumps { get; private set; }
        void EdgeKeep()
        {
            edgeFrom = Player.transform.position;
            edgeYaw = Mix.transform.eulerAngles.y;
            edgeTurned = 0f;
        }
        void EdgeJump()
        {
            var h = shown;
            var rot = Mix.transform.rotation;
            float blend = Mathf.Lerp(EdgeBlendLeast, EdgeBlendMost, inT / EdgeCancelS);
            GiveBack();
            Tp(edgeFrom, edgeYaw);
            if (Cam) Player.Yaw = Cam.Yaw;
            // the view goes back the way it had begun to turn, in the same time
            edgeBack = edgeTurned;
            edgeBackS = blend;
            Mix.ReleaseClimb(h, edgeYaw, blend, rot, true);
            Leave(blend, "the hold dropped for a jump (Space)");
            // he never left the top: a face may be taken again as after any jump
            needRelease = false;
            clearT = 9f;
            // the walker was put there: he is told that he stands
            Player.Controller.Move(Vector3.down * 0.08f);
            edgeJumpT = EdgeJumpS;
            EdgeJumps++;
        }
        void EdgeJumpStep(float dt)
        {
            if (edgeBack != 0f)
            {
                float was = edgeBack;
                edgeBack = Mathf.MoveTowards(edgeBack, 0f, Mathf.Max(20f, Mathf.Abs(edgeTurned) * 1.5f) * dt / Mathf.Max(0.05f, edgeBackS));
                if (Now != Mode.Off || !Cam) edgeBack = 0f;
                else Cam.Yaw -= was - edgeBack;
            }
            if (edgeJumpT <= 0f) return;
            edgeJumpT -= dt;
            if (Now != Mode.Off || !Climber.Act)
            {
                edgeJumpT = 0f;
                return;
            }
            Climber.Act.NoJump = false;
            if (Climber.Act.Jump("Space")) edgeJumpT = 0f;
        }

        // Space with nothing to go to: he pulls himself up as far as his holds let him, and sinks back
        const float NoGoS = 0.5f, NoGoM = 0.15f;
        float noGoT = 9f;
        bool noGoWaits, noGoDown;
        /// <summary>For the gate: how often Space found nothing to go to, and he showed it</summary>
        public int NoGos { get; private set; }
        bool NoGoOn => noGoT < NoGoS && Now == Mode.On;
        void NoGo()
        {
            noGoWaits = false;
            if (NoGoOn) return;
            noGoT = 0f;
            NoGos++;
            // no room over his head: down instead
            noGoDown = Physics.Raycast(Hips, U, 1.05f, ~(1 << Player.gameObject.layer), QueryTriggerInteraction.Ignore);
        }
        void NoGoStep(float dt)
        {
            noGoT += dt;
            if (noGoWaits && Now == Mode.On && outW >= 1f) NoGo();
        }
        Vector3 NoGoBy()
        {
            if (!NoGoOn) return Vector3.zero;
            // quickly up, slowly back
            float k = noGoT / NoGoS;
            float w = k < 0.35f ? Mathf.SmoothStep(0f, 1f, k / 0.35f) : 1f - Mathf.SmoothStep(0f, 1f, (k - 0.35f) / 0.65f);
            return (U * (noGoDown ? -NoGoM : NoGoM) - N * 0.04f) * w;
        }
    }
}
