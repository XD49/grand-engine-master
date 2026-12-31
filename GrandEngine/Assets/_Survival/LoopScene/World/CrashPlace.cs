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
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)] static void Hook() { Expedition.CrashPlace = Where; Expedition.WreckGround = Ground; }
        // BOX-RULES-1: from the crash's layout alone, which is the seed's: the same at every start and after a load. Its pieces, its fires, and the ring round his place where its finds are laid. An old crash with no layout: 60 m round his place
        static System.Func<Vector2, bool> Ground(float off)
        {
            var at = Where(); if (!at.crash || at.wake == null) return _ => false; var w = new Vector2(at.wake.Value.x, at.wake.Value.z); var l = rig.Lay; if (l == null) return p => (p - w).sqrMagnitude < 3600f;
            var puts = l.Puts.ToArray(); var fires = l.Fires.ToArray(); float ring = rig.S.findsNearM + off;
            return p => { if ((p - w).sqrMagnitude < ring * ring) return true; foreach (var f in fires) if ((f.At - p).sqrMagnitude < off * off) return true; foreach (var u in puts) if (u.Inside(p, off)) return true; return false; };
        }
        static (bool crash, Vector3? wake) Where()
        {
            if (!rig) rig = Object.FindAnyObjectByType<CrashWatchRig>();
            if (!rig || !rig.isActiveAndEnabled || !rig.S || !rig.S.crashOn || !CrashWatchRig.SwitchedOn(rig.S)) return (false, null);
            return (true, rig.CrashLaid && (rig.HullNightLaid || rig.HullNightGivenUp) ? rig.WakeAt : (Vector3?)null);
        }
    }
}
