using GE.Survival.Move;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.AnimMix
{
    // B31 (director 12-23: he turns round smoothly, never a snap): a face behind him or beside him.
    // Backing into it is no wish to climb: without Space he takes no hold. With Space he turns round first:
    // a ledge in reach is Coder 5's (MixClimber.TurnFirst), a taller face and a slope are done here
    public sealed partial class FreeClimber
    {
        // the turn, s (half a turn; under 10 deg a frame), and when his hips and hands set out for the face
        const float BackTurnS = 0.5f, BackGoS = 0.35f, BackTakeS = 0.85f;
        bool backAsk, backTake;
        /// <summary>For the gate: holds taken with Space with his back or side to the face</summary>
        public int BackTakes { get; private set; }

        /// <summary>The face goes up in the direction he walks, and his body does not look at it</summary>
        bool BackTo(Vector3 n, Vector3 dir)
        {
            var into = -MixClimber.Flat(n).normalized;
            if (Vector3.Dot(into, dir) < 0.5f) return false;
            return !Climber.Faces(into);
        }

        /// <summary>Before the climb driver reads Space: is it the wish to turn round to the face he backs into?</summary>
        bool BackSpace()
        {
            backAsk = false;
            if (!Able || needRelease || Mix.Climbing || Mix.ClimbExiting || MoveAct.Busy || !Player.Grounded) return false;
            var kb = Keyboard.current;
            if (kb == null || !Climber.Input || !Climber.Input.enabled || !kb.spaceKey.wasPressedThisFrame) return false;
            var dir = Held();
            if (dir == Vector3.zero || (Body && Body.Exhausted)) return false;
            if (!Look(dir, out _, out var n, out _) || !BackTo(n, dir)) return false;
            // that one turns and climbs by itself
            if (LedgeFind.Find(Q, Player.transform.position, dir).Ok) return false;
            backAsk = true;
            return true;
        }

        bool BackAttach(Vector3 dir)
        {
            if (!backAsk) return false;
            backAsk = false;
            if (!Look(dir, out var p, out var n, out _)) return false;
            holdT = 0f;
            backTake = true;
            Attach(p, n);
            backKey = Player.Move;
            BackTakes++;
            return true;
        }

        // the key that took him to the face means another way once he has turned (S: down, and off again): it counts anew when it is let go or changed
        Vector2 backKey;
        void BackKey(ref Vector2 m)
        {
            if (backKey == Vector2.zero) return;
            if (Vector2.Distance(Player.Move, backKey) > 0.3f)
            {
                backKey = Vector2.zero;
                return;
            }
            m = Vector2.zero;
        }

        // how far he has turned, and how far his body has come to the face
        float TurnEase => backTake ? Mathf.SmoothStep(0f, 1f, inT / BackTurnS) : Ease;
        float BodyW => backTake ? Mathf.Clamp01((inT - BackGoS) / (BackTakeS - BackGoS)) : outW;
    }
}
