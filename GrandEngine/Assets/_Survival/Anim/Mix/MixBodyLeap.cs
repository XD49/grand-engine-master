using GE.Survival.Move;
using UnityEngine;

namespace GE.Survival.AnimMix
{
    // FIGHT-LEAP-1: a leap is the Running Dive Roll clip in two parts. Its flight is as long as the leap; its roll plays only when he timed it.
    // Without that the clip stands still under the fall's lying clips (FreeClimberLeap)
    public sealed partial class MixBody
    {
        void StartLeap()
        {
            const string clip = "roll running dive";
            var d = act.Dir;
            rollMirror = false;
            rollYaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
            rollFrom = transform.eulerAngles.y;
            rollT0 = Time.time;
            rolling = true;
            turnT = -1f;
            RollClip = clip;
            RollLength = Len(clip);
            LeapRate();
            // the animator counts the start in slowed seconds
            Go("Roll F2", Settings.leapFadeS, true, Settings.leapFromS / Mathf.Max(0.05f, RollRate));
        }

        void LeapRate()
        {
            var s = Settings;
            var n = act.leap;
            float way = act.Now == MoveAct.Act.Dive ? (s.leapTouchS - s.leapFromS) / Mathf.Max(0.05f, n.airS)
                : act.Now == MoveAct.Act.Roll ? (s.leapStandS - s.leapTouchS) / Mathf.Max(0.05f, n.rollS) : 0.02f;
            // his hands are down: the clip waits for the roll or for the lying
            if (act.Now == MoveAct.Act.Dive && act.PartS > n.airS) way = 0.3f;
            RollRate = way;
            Anim.SetFloat(pRollRate, RollRate);
        }
    }
}
