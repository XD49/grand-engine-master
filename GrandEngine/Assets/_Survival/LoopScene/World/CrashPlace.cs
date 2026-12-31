using GE.Survival.Camp;
using GE.Survival.CrashWatch;
using UnityEngine;

namespace GE.Survival.LoopScene
{
    // BOX-LOOT-1: the camp's code may not know the crash's (the crash is built on the camp), so this small part, which knows both, tells the camp
    // where he wakes at the crash. It only reads the crash rig. In a world with no crash it says so, and the camp's own fire stays the middle.
    static class CrashPlace
    {
        static CrashWatchRig rig;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)] static void Hook() => Expedition.CrashPlace = Where;
        static (bool crash, Vector3? wake) Where()
        {
            if (!rig) rig = Object.FindAnyObjectByType<CrashWatchRig>();
            if (!rig || !rig.isActiveAndEnabled || !rig.S || !rig.S.crashOn || !CrashWatchRig.SwitchedOn(rig.S)) return (false, null);
            return (true, rig.CrashLaid && (rig.HullNightLaid || rig.HullNightGivenUp) ? rig.WakeAt : (Vector3?)null);
        }
    }
}
