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
    //   - Loose things with a body (a stone, a hot stone, any item lying there): up to the top, their height over the snow kept.
    //   - The block's top is the floor for the wood from then on (SolidTop): wood he feeds or lays there rests on the top; a stone set
    //     down there, and a hearth built there, stand on the top.
    //   REFUSED WITH WORDS, nothing moved: a block where the wreck's floor lies; where wood is held in a structure (it cannot move);
    //   where a built hearth's ring reaches (the ring is wider than a block: it is taken up and built again on the blocks).
    //   A block is not taken up while wood, a fire or a thing lies on it (nothing is lost).
    //   A fire BESIDE a block stays where it is.
    // Not in: the land going down (step three), things other than wood and items (the dead, crates, trees).
    public sealed partial class GridBuild
    {
        public int LiftedWood, LiftedThings, LiftPasses; float liftT; System.Func<float, float, float> topFn;
        static readonly Collider[] liftHits = new Collider[64]; readonly List<WoodPiece> liftWood = new List<WoodPiece>(); readonly HashSet<ItemThing> liftSeen = new HashSet<ItemThing>();
        const float LiftLeastM = 0.05f;

        /// <summary>The top of a stone block at a point of the land, or a very low number where no block stands</summary>
        public float FoundTopAt(float x, float z)
        {
            float best = -1e9f; var w = new Vector3(x, 0f, z);
            foreach (var s in Slabs)
            {
                if (!s.Found) continue; float dx = x - s.At.x, dz = z - s.At.z; if (s.Span > 0f && dx * dx + dz * dz > s.Span * s.Span) continue;
                var l = ToLocal(s, w); var k = new Vector2Int(Mathf.RoundToInt(l.x), Mathf.RoundToInt(l.y));
                if (s.Cells.TryGetValue(k, out var c) && c.Block) best = Mathf.Max(best, BaseY(s, k, c.BlockLv));
            }
            return best;
        }
        // every frame: the tops are told to whoever lays things down, only while a build of blocks stands; once a second the rule itself
        void FoundHook()
        {
            bool any = false; if (FoundOn) foreach (var s in Slabs) if (s.Found) { any = true; break; }
            if (any) { topFn ??= FoundTopAt; if (SolidTop.Over != topFn) SolidTop.Over = topFn; }
            else { FoundUnhook(); return; }
            if (Time.time < liftT) return; liftT = Time.time + 1f; LiftPasses++;
            foreach (var s in Slabs) { if (!s.Found) continue; FoundSpan(s); if (s.Near) FoundLiftAll(s); }
        }
        void FoundUnhook() { if (topFn != null && SolidTop.Over == topFn) SolidTop.Over = null; }
        void FoundSpan(Slab s) { float m = 0f; foreach (var c in s.Cells.Values) if (c.Block) m = Mathf.Max(m, (Flat(CellWorld(s, c.K)) - Flat(s.At)).magnitude); s.Span = m + 1.5f * cellM; }
        bool InSquare(Vector3 mid, float yaw, Vector3 p) { var d = Quaternion.Euler(0f, -yaw, 0f) * (p - mid); return Mathf.Abs(d.x) <= 0.5f * cellM && Mathf.Abs(d.z) <= 0.5f * cellM; }
        void FoundLiftAll(Slab s) { foreach (var c in s.Cells.Values) if (c.Block) FoundLift(s, c.K); }
        /// <summary>What lies inside the block of this square rises to its top (the one rule)</summary>
        public void FoundLift(Slab s, Vector2Int k)
        {
            if (s == null || !s.Cells.TryGetValue(k, out var c) || !c.Block) return;
            float top = BaseY(s, k, c.BlockLv); var mid = CellWorld(s, k);
            if (rig && rig.W != null)
            {
                liftWood.Clear(); float low = float.MaxValue;
                foreach (var p in rig.W.Pieces)
                {
                    if (p.Held || p.Fixed || p.AllAsh || !InSquare(mid, s.Yaw, (p.A + p.B) * 0.5f)) continue;
                    liftWood.Add(p); low = Mathf.Min(low, Mathf.Min(p.A.y, p.B.y) - WoodFireRig.VisR(p));
                }
                if (liftWood.Count > 0 && top - low > LiftLeastM) { foreach (var p in liftWood) rig.LiftPiece(p, top - low); LiftedWood += liftWood.Count; }
            }
            var body = c.Block.Find("body"); if (!body) return; var half = body.localScale * 0.5f;
            int n = Physics.OverlapBoxNonAlloc(body.position, half, liftHits, body.rotation, ~0, QueryTriggerInteraction.Ignore); liftSeen.Clear();
            for (int i = 0; i < n; i++)
            {
                var t = liftHits[i] ? liftHits[i].GetComponentInParent<ItemThing>() : null; if (!t || !liftSeen.Add(t)) continue;
                var p = t.transform.position; if (!InSquare(mid, s.Yaw, p)) continue;
                float y = top + Mathf.Clamp(p.y - G(p.x, p.z), 0f, 0.3f); if (y - p.y <= LiftLeastM) continue;
                t.transform.position = new Vector3(p.x, y, p.z); LiftedThings++;
            }
            if (n > 0) Physics.SyncTransforms();
        }
        /// <summary>May a block stand on this square at all: what lies there that cannot go up with it (asked for the first block and for every other)</summary>
        public bool FoundFree(Vector3 mid, float yaw, out string why)
        {
            why = ""; float land = G(mid.x, mid.z);
            var over = WoodFireRig.FloorOver; if (over != null && over(mid.x, mid.z) > land + 0.02f) { why = "the wreck's floor lies here: no block under the wreck"; return false; }
            if (rig && rig.W != null) foreach (var p in rig.W.Pieces) if (p.Fixed && !p.AllAsh && InSquare(mid, yaw, (p.A + p.B) * 0.5f)) { why = "wood held in a structure lies here: it cannot go up with a block. Build beside it"; return false; }
            var hs = LoopHearth.I; if (hs) foreach (var h in hs.All)
                if (h.Root && (Flat(h.At) - Flat(mid)).magnitude < h.R + 0.75f * cellM) { why = "a stone hearth's ring reaches onto this square: it is wider than a block. Take the hearth up, set the blocks, and build it again on them"; return false; }
            return true;
        }
        /// <summary>What lies on the top of this block (a block is not taken up from under it); "" = nothing</summary>
        public string FoundLoad(Slab s, Vector2Int k)
        {
            if (s == null || !s.Cells.TryGetValue(k, out var c) || !c.Block) return "";
            float top = BaseY(s, k, c.BlockLv); var mid = CellWorld(s, k);
            if (rig && rig.W != null) foreach (var p in rig.W.Pieces)
                if (!p.Held && !p.AllAsh && InSquare(mid, s.Yaw, (p.A + p.B) * 0.5f) && Mathf.Max(p.A.y, p.B.y) > top - 0.1f && Mathf.Min(p.A.y, p.B.y) < top + 1.5f) return "wood or a fire lies on the block: let it burn out or carry the wood off first";
            int n = Physics.OverlapBoxNonAlloc(new Vector3(mid.x, top + 0.3f, mid.z), new Vector3(0.5f * cellM, 0.3f, 0.5f * cellM), liftHits, Quaternion.Euler(0f, s.Yaw, 0f), ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++) { var t = liftHits[i] ? liftHits[i].GetComponentInParent<ItemThing>() : null; if (t && InSquare(mid, s.Yaw, t.transform.position)) return "a stone or another thing lies on the block: pick it up first"; }
            return "";
        }
    }
}
