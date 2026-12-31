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
        System.Func<float, float, bool> nearFn; System.Func<float, float, float> floorFn; float spanT;
        /// <summary>The top of the block or floor of a build at this spot, or a very low number. The wood's bodies ask it at many points
        /// a frame, so it is read from the build's own squares (the same pieces whose colliders Core/SolidTop finds), not by a ray</summary>
        public float SolidFloorAt(float x, float z)
        {
            float top = float.MinValue;
            foreach (var kv in woodTops)
            {
                var s = kv.Key; float dx = x - s.At.x, dz = z - s.At.z, r = s.Found ? s.Span : s.R + 2f * cellM; if (dx * dx + dz * dz > r * r) continue;
                var l = Quaternion.Euler(0f, -s.Yaw, 0f) * new Vector3(dx, 0f, dz); var k = new Vector2Int(Mathf.RoundToInt(l.x / cellM), Mathf.RoundToInt(l.z / cellM));
                if (kv.Value.TryGetValue(k, out float t)) top = Mathf.Max(top, t);
            }
            return top;
        }
        // What the wood's bodies are told of the builds (the Lead 1 Jan): a stone block, and a floor with no room under it (under 30 cm
        // of air), is a TOP in the height function: what it fills goes to its top. A floor with room under it is a BOX in the wood's
        // physics scene: what lies under it stays under it, what is dropped onto it stays on it. Worked out again only when the builds
        // change (looked at each frame by their counts, once a second by what stands), never at each point of each body.
        public const float WoodRoomM = 0.3f;
        readonly Dictionary<Slab, Dictionary<Vector2Int, float>> woodTops = new Dictionary<Slab, Dictionary<Vector2Int, float>>();
        readonly List<Vector3> woodBoxAt = new List<Vector3>(), woodBoxSize = new List<Vector3>(); readonly List<float> woodBoxYaw = new List<float>();
        int woodSig = int.MinValue, woodDeep = int.MinValue; float woodT;
        public int WoodBoxes => woodBoxAt.Count;
        void WoodSolids(bool now = false)
        {
            int sig = Slabs.Count; foreach (var s in Slabs) sig = sig * 31 + s.Cells.Count * 7 + s.Floors.Count;
            bool tick = now || Time.time >= woodT; if (!tick && sig == woodSig) return;
            woodSig = sig; woodT = Time.time + 1f;
            int deep = sig; foreach (var s in Slabs) { foreach (var c in s.Cells.Values) if (c.Block) deep = deep * 31 + c.K.x * 73 + c.K.y * 19 + c.BlockLv; foreach (var f in s.Floors) if (f && f.Standing) deep = deep * 31 + f.K.x * 131 + f.K.y * 17 + Mathf.RoundToInt(f.TopY * 100f); }
            if (deep != woodDeep)
            {
                woodDeep = deep; woodTops.Clear(); woodBoxAt.Clear(); woodBoxSize.Clear(); woodBoxYaw.Clear();
                foreach (var s in Slabs)
                {
                    Dictionary<Vector2Int, float> d = null;
                    foreach (var c in s.Cells.Values) if (c.Block) (d ??= new Dictionary<Vector2Int, float>())[c.K] = BaseY(s, c.K, c.BlockLv);
                    foreach (var f in s.Floors)
                    {
                        if (!f || !f.Standing) continue; var m = CellWorld(s, f.K); float below = G(m.x, m.z); if (d != null && d.TryGetValue(f.K, out float bt)) below = Mathf.Max(below, bt);
                        if (f.TopY - GridFloor.Thick - below < WoodRoomM) { d ??= new Dictionary<Vector2Int, float>(); d[f.K] = d.TryGetValue(f.K, out float had) ? Mathf.Max(had, f.TopY) : f.TopY; }
                        else { woodBoxAt.Add(new Vector3(m.x, f.TopY - GridFloor.Thick * 0.5f, m.z)); woodBoxSize.Add(new Vector3(cellM, GridFloor.Thick, cellM)); woodBoxYaw.Add(s.Yaw); }
                    }
                    if (d != null) woodTops[s] = d;
                }
            }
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
            if ((FrameOn || FoundOn) && Slabs.Count > 0) { nearFn ??= BuildNear; if (WoodFireRig.SolidNear != nearFn) WoodFireRig.SolidNear = nearFn; floorFn ??= SolidFloorAt; if (WoodFireRig.SolidFloor != floorFn) WoodFireRig.SolidFloor = floorFn; WoodSolids(); }
            else { WoodRestUnhook(); return; }
            if (Time.time < spanT) return; spanT = Time.time + 1f; foreach (var s in Slabs) if (s.Found) FoundSpan(s);
        }
        void WoodRestUnhook() { if (nearFn != null && WoodFireRig.SolidNear == nearFn) WoodFireRig.SolidNear = null; if (floorFn != null && WoodFireRig.SolidFloor == floorFn) { WoodFireRig.SolidFloor = null; woodTops.Clear(); woodBoxAt.Clear(); woodBoxSize.Clear(); woodBoxYaw.Clear(); woodDeep = woodSig = int.MinValue; if (rig) rig.SolidBoxes(woodBoxAt, woodBoxSize, woodBoxYaw); } }
        // how far a build of blocks reaches from its first square (its blocks and the squares drawn round them)
        void FoundSpan(Slab s) { float m = 0f; foreach (var c in s.Cells.Values) m = Mathf.Max(m, (Flat(CellWorld(s, c.K)) - Flat(s.At)).magnitude); s.Span = m + cellM; }
    }
}
