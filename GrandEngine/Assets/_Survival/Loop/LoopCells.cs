using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Loop
{
    // HEADLAMP-1: a device (Core.CellPower) that asks for a power cell gets it out of his pack; the head light looks into the pack too (a lens, a found head light).
    static class LoopCells
    {
        static LoopInventory inv; static float lookT = -9f;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Hook() { inv = null; lookT = -9f; CellPower.TakeCell = Take; CellPower.InPack = Count; }
        static bool Pack() // asked each frame: a world without a pack is searched once a second only
        {
            if (!inv && Mathf.Abs(Time.unscaledTime - lookT) > 1f) { lookT = Time.unscaledTime; inv = Object.FindAnyObjectByType<LoopInventory>(); }
            return inv && inv.Inv != null;
        }
        static int Count(string id) => Pack() ? inv.Inv.CountOf(id) : 0;
        static bool Take(string id) => Count(id) > 0 && inv.TakeOne(id) != null;
    }
}
