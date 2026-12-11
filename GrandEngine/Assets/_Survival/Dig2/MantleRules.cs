using System;
using UnityEngine;

namespace GE.Survival.Dig2
{
    // DIG2-MANTLE: when does the body climb out (there is no jump)? Only at a real wall or hole edge, never for slow walking.
    //  blocked = the walker is asking to go and gets under blockedShare of the speed it wants right now (its own wanted speed already
    //            has snow, slope, wind and load in it, so a slow walk is not "blocked"); never while something holds the body back
    //  a step  = within stepReachM ahead, the support (firm ground, not the powder surface) rises at least minRise and steeper than the
    //            walker can walk (the controller's slope limit). A gentle rise 2 m ahead is not a step.
    public static class MantleRules
    {
        public const float blockedShare = 0.3f, minWantedSpeed = 0.15f, minRise = 0.2f, stepReachM = 0.65f, firstK = 0.35f, kStep = 0.15f;

        // wanted = the walker's own wanted speed along dir (m/s); progress = what it really made along dir (m/s)
        public static bool Blocked(float wanted, float progress, bool heldBack) =>
            !heldBack && wanted >= minWantedSpeed && progress < blockedShare * wanted;

        // riseAt(k) = support height k metres ahead minus the support under the body. Gives the k of the step and its rise.
        public static bool FindStep(Func<float, float> riseAt, float walkLimitDeg, float maxRise, out float atK, out float rise)
        {
            float steep = Mathf.Tan(Mathf.Clamp(walkLimitDeg, 5f, 85f) * Mathf.Deg2Rad);
            for (float k = firstK; k <= stepReachM + 1e-4f; k += kStep)
            {
                float r = riseAt(k);
                if (r > maxRise) break;
                if (r >= minRise && r / k > steep) { atK = k; rise = r; return true; }
            }
            atK = 0f; rise = 0f; return false;
        }
    }
}
