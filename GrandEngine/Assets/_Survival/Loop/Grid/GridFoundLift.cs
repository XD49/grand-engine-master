using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Items;
using UnityEngine;

namespace GE.Survival.Loop.Grid
{
    // FOUNDATION-1, the lift (the director 1 Jan: "the fire should just stay on top of the foundation. If its below. Fire just jump up
    // to the foundation level"). Behind grid.foundation, a commit of its own.
    //   ONE RULE: what lies inside a stone block rises to its top. Asked when a block is set, and once a second for the builds near
    //   him, so a load and wood that comes in with its ground are covered by the same rule.
    //   - Wood (a fire's pile, burning or not, embers, lying sticks and logs): every loose piece whose middle is over the square goes
    //     up by the same amount, as one pile. They are the same pieces: flames, heat and what is left to burn are not touched.
    //   - Loose things with a body (a stone, a hot stone, any item lying there): up, their underside onto the top.
    //   - WOOD RESTS ON WHAT IS SOLID (FireScene/WoodFireRig.RestY): where a build stands (grid.frame or grid.foundation on), a piece of
    //     wood rests on the solid top under it by the one rule, Core/SolidTop: a floor in a hut, a stone block. So wood he feeds or lays
    //     on a block rests on its top. A stone set down there, and a hearth built there, stand on the top by the same rule.
    //     With no build standing nothing asks: wood on open ground rests as before, to the letter.
    //   REFUSED WITH WORDS, nothing moved: a block where a tree stands (cut it first); where the wreck's floor lies; where wood is held in a structure (it cannot move);
    //   where a built hearth's ring reaches (the ring is wider than a block: it is taken up and built again on the blocks).
    //   A block is not taken up while wood, a fire or a thing lies on it (nothing is lost).
    //   A fire BESIDE a block stays where it is.
    // Not in: the land going down (step three), things other than wood and items (the dead, crates, trees).
    public sealed partial class GridBuild
    {
        public int LiftedWood, LiftedThings, LiftPasses; float liftT; public readonly Dictionary<int, int> LiftsBy = new Dictionary<int, int>(); // how often each piece of wood was lifted (the check: once)
        static readonly Collider[] liftHits = new Collider[64]; readonly List<WoodPiece> liftWood = new List<WoodPiece>(); readonly HashSet<ItemThing> liftSeen = new HashSet<ItemThing>();
        const float ThingLeastM = 0.03f; const float LiftLeastM = 0.10f; // wood that rests on a top lies up to some cm "in" it by its drawn thickness: that is lying on it, not inside it
        public const string TreeWhy = "a tree stands here: cut the tree first, and its stump";

        // once a second: the rule itself, for the builds near him (a load, and wood that comes in with its ground)
        void FoundHook()
        {
            if (!FoundOn || Time.time < liftT) return; liftT = Time.time + 1f; LiftPasses++;
            foreach (var s in Slabs) if (s.Found && s.Near) FoundLiftAll(s);
        }
        bool InSquare(Vector3 mid, float yaw, Vector3 p) { var d = Quaternion.Euler(0f, -yaw, 0f) * (p - mid); return Mathf.Abs(d.x) <= 0.5f * cellM && Mathf.Abs(d.z) <= 0.5f * cellM; }
        // does a piece of wood lie over the square anywhere along its length
        bool OverSquare(Vector3 mid, float yaw, WoodPiece p) { for (int i = 0; i <= 8; i++) if (InSquare(mid, yaw, Vector3.Lerp(p.A, p.B, i / 8f))) return true; return false; }
        // its lowest point OVER the square (run 13: a stick tipped over the block's edge hangs its low end outside, in the open: by that end it was lifted again and again)
        float LowOver(Vector3 mid, float yaw, WoodPiece p) { float lo = float.MaxValue; for (int i = 0; i <= 8; i++) { var q = Vector3.Lerp(p.A, p.B, i / 8f); if (InSquare(mid, yaw, q)) lo = Mathf.Min(lo, q.y); } return lo; }
        void FoundLiftAll(Slab s) { foreach (var c in s.Cells.Values) if (c.Block) FoundLift(s, c.K); }
        /// <summary>What lies inside the block of this square rises to its top (the one rule)</summary>
        public void FoundLift(Slab s, Vector2Int k)
        {
            if (s == null || !s.Cells.TryGetValue(k, out var c) || !c.Block) return;
            float top = BaseY(s, k, c.BlockLv); var mid = CellWorld(s, k);
            if (rig && rig.W != null)
            {   // the wood that reaches into the block, as one pile: all of it up by the same amount
                liftWood.Clear(); float low = float.MaxValue;
                foreach (var p in rig.W.Pieces)
                {
                    if (p.Held || p.Fixed || p.AllAsh || !InSquare(mid, s.Yaw, (p.A + p.B) * 0.5f)) continue; float lo = LowOver(mid, s.Yaw, p) - WoodFireRig.VisR(p); // by its MIDDLE: a piece that only reaches in with an end would fall off the top again, and be lifted again (run 7: fires beside a block)
                    if (lo > top - LiftLeastM) continue; // it lies on the top already (or over it)
                    liftWood.Add(p); low = Mathf.Min(low, lo);
                }
                if (liftWood.Count > 0) { foreach (var p in liftWood) { rig.LiftPiece(p, top - low); LiftsBy[p.Id] = LiftsBy.TryGetValue(p.Id, out int had) ? had + 1 : 1; } LiftedWood += liftWood.Count; }
            }
            var body = c.Block.Find("body"); if (!body) return; var half = body.localScale * 0.5f - new Vector3(0.01f, 0f, 0.01f);
            int n = Physics.OverlapBoxNonAlloc(body.position, half, liftHits, body.rotation, ~0, QueryTriggerInteraction.Collide); liftSeen.Clear(); bool moved = false; // a lying item's body is a trigger box
            for (int i = 0; i < n; i++)
            {   // a loose thing with a body that reaches into the block: up to the top, its height over the snow kept
                var t = liftHits[i] ? liftHits[i].GetComponentInParent<ItemThing>() : null; if (!t || !liftSeen.Add(t) || ItemShapes.IsRock(t.Id)) continue;
                // its UNDERSIDE onto the top (run 9: "its height over the snow kept" left stones 30 cm in the air: by the fire the snow had melted away under them)
                var p = t.transform.position; float under = liftHits[i].bounds.min.y; if (top - under <= ThingLeastM) continue;
                t.transform.position = new Vector3(p.x, p.y + (top - under), p.z); LiftedThings++; moved = true;
            }
            if (moved) Physics.SyncTransforms();
        }
        /// <summary>A standing tree (or a dead stump of the forest, a tree of the axe) on this square</summary>
        public bool TreeOnSquare(Vector3 mid, float yaw)
        {
            if (!treesLooked) { treesLooked = true; treesRig = FindAnyObjectByType<GE.Survival.Terrain.TerrainTrees>(); }
            if (!treesRig) return false;
            treesNear.Clear(); treesRig.StandingNear(mid, cellM + 1f, treesNear); var rot = Quaternion.Euler(0f, -yaw, 0f);
            foreach (var t in treesNear)
            {
                var d = rot * new Vector3(t.at.x - mid.x, 0f, t.at.z - mid.z); float dx = Mathf.Max(0f, Mathf.Abs(d.x) - 0.5f * cellM), dz = Mathf.Max(0f, Mathf.Abs(d.z) - 0.5f * cellM);
                if (dx * dx + dz * dz < t.r * t.r) return true;
            }
            return false;
        }
        /// <summary>The nearest standing tree to a point (the checks)</summary>
        public bool TreeNearest(Vector3 from, float within, out Vector3 at)
        {
            at = from; if (!treesLooked) { treesLooked = true; treesRig = FindAnyObjectByType<GE.Survival.Terrain.TerrainTrees>(); }
            if (!treesRig) return false; treesNear.Clear(); treesRig.StandingNear(from, within, treesNear); float best = float.MaxValue;
            foreach (var t in treesNear) { float d = (Flat(t.at) - Flat(from)).sqrMagnitude; if (d < best) { best = d; at = t.at; } }
            return best < float.MaxValue;
        }
        /// <summary>May a block stand on this square at all: what stands or lies there that cannot go up with it (asked for the first block and for every other).
        /// Loose things never refuse it (a stone, a stick, a stack, a fire: they rise to its top)</summary>
        public bool FoundFree(Vector3 mid, float yaw, out string why)
        {
            why = ""; float land = G(mid.x, mid.z);
            if (TreeOnSquare(mid, yaw)) { why = TreeWhy; return false; }
            var over = WoodFireRig.FloorOver; if (over != null && over(mid.x, mid.z) > land + 0.02f) { why = "the wreck's floor lies here: no block under the wreck"; return false; }
            if (rig && rig.W != null) foreach (var p in rig.W.Pieces) if (p.Fixed && !p.AllAsh && OverSquare(mid, yaw, p)) { why = "wood held in a structure lies here: it cannot go up with a block. Build beside it"; return false; }
            var hs = LoopHearth.I; if (hs) foreach (var h in hs.All)
                if (h.Root && (Flat(h.At) - Flat(mid)).magnitude < h.R + 0.75f * cellM) { why = "a stone hearth's ring reaches onto this square: it is wider than a block. Take the hearth up, set the blocks, and build it again on them"; return false; }
            return true;
        }
        /// <summary>What lies on the top of this block (a block is not taken up from under it); "" = nothing</summary>
        public string FoundLoad(Slab s, Vector2Int k)
        {
            if (s == null || !s.Cells.TryGetValue(k, out var c) || !c.Block) return "";
            string side = PressNeeds(s, k); if (side != "") return side; // GROUND-PRESS-1: a deep block beside it needs this side ("" with grid.press off)
            float top = BaseY(s, k, c.BlockLv); var mid = CellWorld(s, k);
            if (rig && rig.W != null) foreach (var p in rig.W.Pieces)
                if (!p.Held && !p.AllAsh && InSquare(mid, s.Yaw, (p.A + p.B) * 0.5f) && Mathf.Max(p.A.y, p.B.y) > top - 0.1f && Mathf.Min(p.A.y, p.B.y) < top + 1.5f) return "wood or a fire lies on the block: let it burn out or carry the wood off first";
            int n = Physics.OverlapBoxNonAlloc(new Vector3(mid.x, top + 0.3f, mid.z), new Vector3(0.5f * cellM, 0.3f, 0.5f * cellM), liftHits, Quaternion.Euler(0f, s.Yaw, 0f), ~0, QueryTriggerInteraction.Collide);
            for (int i = 0; i < n; i++) { var t = liftHits[i] ? liftHits[i].GetComponentInParent<ItemThing>() : null; if (t && InSquare(mid, s.Yaw, t.transform.position)) return "a stone or another thing lies on the block: pick it up first"; }
            return "";
        }
    }
}
