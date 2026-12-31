using GE.Survival.FireScene;
using UnityEngine;

namespace GE.Survival.Loop.Grid
{
    // FOUNDATION-1 / JOINT-16 (the Lead 1 Jan): WOOD RESTS ON WHAT IS SOLID. Until now the wood's rest rule (FireScene/WoodFireRig.RestY)
    // knew the snow and the hull's floor only, so a stick let go in a hut or on a stone block came to rest under it. Where a build
    // stands, with grid.frame or grid.foundation on, a piece of wood now rests on the solid top under it (a floor, a stone block), found
    // by the one rule, Core/SolidTop. The builder only tells the wood WHERE builds stand; the wood asks the rule itself.
    // With both switches off, or with no build in the world, nothing is told and wood rests as before, to the letter.
    public sealed partial class GridBuild
    {
        System.Func<float, float, bool> nearFn; float spanT;
        /// <summary>Is this spot at a build (a frame build's grid, or the reach of a build of blocks)</summary>
        public bool BuildNear(float x, float z)
        {
            foreach (var s in Slabs) { float dx = x - s.At.x, dz = z - s.At.z, r = s.Found ? s.Span : s.R + 2f * cellM; if (dx * dx + dz * dz <= r * r) return true; }
            return false;
        }
        void WoodRestHook()
        {
            if ((FrameOn || FoundOn) && Slabs.Count > 0) { nearFn ??= BuildNear; if (WoodFireRig.SolidNear != nearFn) WoodFireRig.SolidNear = nearFn; }
            else { WoodRestUnhook(); return; }
            if (Time.time < spanT) return; spanT = Time.time + 1f; foreach (var s in Slabs) if (s.Found) FoundSpan(s);
        }
        void WoodRestUnhook() { if (nearFn != null && WoodFireRig.SolidNear == nearFn) WoodFireRig.SolidNear = null; }
        // how far a build of blocks reaches from its first square (its blocks and the squares drawn round them)
        void FoundSpan(Slab s) { float m = 0f; foreach (var c in s.Cells.Values) m = Mathf.Max(m, (Flat(CellWorld(s, c.K)) - Flat(s.At)).magnitude); s.Span = m + cellM; }
    }
}
