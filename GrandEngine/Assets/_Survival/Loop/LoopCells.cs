using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Loop
{
    // HEADLAMP-1: a device (Core.CellPower) that asks for a power cell gets it out of his pack. Only a key press asks, so the pack is looked up then.
    static class LoopCells
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Hook() => CellPower.TakeCell = FromPack;
        static bool FromPack(string kind)
        {
            var inv = Object.FindAnyObjectByType<LoopInventory>();
            return inv && inv.Inv != null && inv.Inv.CountOf(kind) > 0 && inv.TakeOne(kind) != null;
        }
    }
}
