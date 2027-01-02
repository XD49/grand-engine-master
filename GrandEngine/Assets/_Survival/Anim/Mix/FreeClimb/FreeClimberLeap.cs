using GE.Survival.Move;
using UnityEngine;

namespace GE.Survival.AnimMix
{
    // FIGHT-LEAP-1: the picture of the lying after a leap and of the get-up. The fall's own clips, belly down, his head the way he leapt.
    // MoveAct says when he lies and when he rises; nothing here times it
    public sealed partial class FreeClimber
    {
        bool leapLie;
        bool leapSeen;

        /// <summary>He is shown lying or getting up after a leap (gates)</summary>
        public bool LeapShown => leapLie && lying != Lie.None;

        void LeapLieStep()
        {
            var act = Climber.Act;
            bool down = act && act.Leaping && (act.Now == MoveAct.Act.Prone || act.Now == MoveAct.Act.Rise);
            if (down && !leapSeen && lying == Lie.None)
            {
                leapSeen = true;
                leapLie = true;
                LieBegin(Lie.Land, act.Dir, Vector3.up);
                // no clips: he is not shown lying
                if (lying == Lie.None) leapLie = false;
            }
            if (down) return;
            leapSeen = false;
            if (!leapLie) return;
            if (lying != Lie.None) LieEnd();
            leapLie = false;
        }
    }
}
