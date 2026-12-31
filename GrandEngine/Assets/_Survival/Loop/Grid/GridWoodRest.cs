using System.Collections.Generic;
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
        // What the wood's bodies are told of the builds (the Lead 1 Jan: "what lies under a raised floor stays under it; what is dropped
        // onto it stays on it; what a block fills goes to its top"): each stone block and each standing floor is a fixed BOX in the
        // wood's own physics scene, so each body knows its side by itself and nothing is asked at each point of each body. The list is
        // worked out again only when the builds change (each frame one pass over their squares and floors, a few numbers each).
        readonly List<Vector3> woodBoxAt = new List<Vector3>(), woodBoxSize = new List<Vector3>(); readonly List<float> woodBoxYaw = new List<float>();
        int woodDeep = int.MinValue; float woodT;
        public int WoodBoxes => woodBoxAt.Count;
        void WoodSolids(bool now = false)
        {
            int deep = Slabs.Count; foreach (var s in Slabs) { foreach (var c in s.Cells.Values) if (c.Block) deep = deep * 31 + c.K.x * 73 + c.K.y * 19 + c.BlockLv; foreach (var f in s.Floors) if (f && f.Standing) deep = deep * 31 + f.K.x * 131 + f.K.y * 17 + Mathf.RoundToInt(f.TopY * 100f); }
            bool changed = deep != woodDeep; if (!changed && !now && Time.time < woodT) return; woodT = Time.time + 1f;
            if (changed)
            {
                woodDeep = deep; woodBoxAt.Clear(); woodBoxSize.Clear(); woodBoxYaw.Clear();
                foreach (var s in Slabs)
                {
                    foreach (var c in s.Cells.Values)
                    {
                        if (!c.Block) continue; var body = c.Block.Find("body"); if (!body) continue;
                        woodBoxAt.Add(body.position); woodBoxSize.Add(body.localScale); woodBoxYaw.Add(s.Yaw);
                    }
                    foreach (var f in s.Floors)
                    {
                        if (!f || !f.Standing) continue; var m = CellWorld(s, f.K);
                        woodBoxAt.Add(new Vector3(m.x, f.TopY - GridFloor.Thick * 0.5f, m.z)); woodBoxSize.Add(new Vector3(cellM, GridFloor.Thick, cellM)); woodBoxYaw.Add(s.Yaw);
                    }
                }
            }
            if (changed && FoundOn) foreach (var s in Slabs) if (s.Found) FoundLiftAll(s); // first the wood a new block fills goes up, then the block becomes solid for it
            if (rig) rig.SolidBoxes(woodBoxAt, woodBoxSize, woodBoxYaw); // each second too: the rig makes its bodies anew with a new ground
        }
        /// <summary>Is this spot at a build (a frame build's grid, or the reach of a build of blocks)</summary>
        public bool BuildNear(float x, float z)
        {
            foreach (var s in Slabs) { float dx = x - s.At.x, dz = z - s.At.z, r = s.Found ? s.Span : s.R + 2f * cellM; if (dx * dx + dz * dz <= r * r) return true; }
            return false;
        }
        void WoodRestHook()
        {
            if ((FrameOn || FoundOn) && Slabs.Count > 0) { nearFn ??= BuildNear; if (WoodFireRig.SolidNear != nearFn) WoodFireRig.SolidNear = nearFn; WoodSolids(); }
            else { WoodRestUnhook(); return; }
            if (Time.time < spanT) return; spanT = Time.time + 1f; foreach (var s in Slabs) if (s.Found) FoundSpan(s);
        }
        void WoodRestUnhook() { if (nearFn != null && WoodFireRig.SolidNear == nearFn) WoodFireRig.SolidNear = null; if (woodBoxAt.Count > 0 || woodDeep != int.MinValue) { woodBoxAt.Clear(); woodBoxSize.Clear(); woodBoxYaw.Clear(); woodDeep = int.MinValue; if (rig) rig.SolidBoxes(woodBoxAt, woodBoxSize, woodBoxYaw); } }
        // how far a build of blocks reaches from its first square (its blocks and the squares drawn round them)
        void FoundSpan(Slab s) { float m = 0f; foreach (var c in s.Cells.Values) m = Mathf.Max(m, (Flat(CellWorld(s, c.K)) - Flat(s.At)).magnitude); s.Span = m + cellM; }
    }
}
