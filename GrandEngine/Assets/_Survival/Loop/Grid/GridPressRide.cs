using System.Collections;
using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.FireScene;
using GE.Survival.Items;
using GE.Survival.Terrain;
using UnityEngine;

namespace GE.Survival.Loop.Grid
{
    // GROUND-PRESS-1: what is on the land goes with it, so nothing hangs over it and nothing sinks out of sight.
    //   Rides: wood and fires, stones and other loose things, big rocks, stone hearths, storage boxes, trees (drawn and real, burnt ones and
    //   stumps too), players. Each by as much as the land moved under it. What stands on a build's own top does not ride.
    //   On a load only the trees ride: the wood, the things, the hearths and the player come from the save, and they were saved on the
    //   pressed land. (Fixed ground saves no things: there they ride on a load too.)
    //   Refused on a block's own square: water and ice, a big rock, a real tree, a machine; within reach of the press: a sleeper.
    public sealed partial class GridBuild
    {
        public int RodeWood;
        public int RodeThings;
        public int RodeTrees;
        public int RodePlayers;

        readonly HashSet<ItemThing> rideThings = new HashSet<ItemThing>();
        readonly HashSet<Transform> rideTrees = new HashSet<Transform>();
        Transform rideCharred;
        WoodAxe rideAxe;
        const float RideLeastM = 0.0005f;

        void PressRide(LandPress.Change c, bool live, Slab fresh, Vector2Int freshK)
        {
            RideTrees(c);
            if (live || saveData == null) // on the moving land a load brings things back at the height they had
                RideThings(c, fresh, freshK);
            if (live)
            {
                RideWood(c, fresh, freshK);
                RideHearths(c);
                RideBoxes(c);
                RidePlayers(c, fresh, freshK);
                Press.Rides?.Invoke(c, OnBuild);
            }
            Physics.SyncTransforms();
        }

        // does this point stand on a build's own top (a block, a floor), not on the land
        bool OnBuild(Vector3 p, float low)
        {
            foreach (var s in Slabs)
            {
                if (!s.Found)
                    continue;
                var l = ToLocal(s, p);
                var k = new Vector2Int(Mathf.RoundToInt(l.x), Mathf.RoundToInt(l.y));
                if (s.Cells.TryGetValue(k, out var c) && c.Block && low > BaseY(s, k, c.BlockLv) - LiftLeastM)
                    return true;
                foreach (var f in s.Floors)
                    if (f && f.Standing && f.K == k && low > f.TopY - 0.25f)
                        return true;
            }
            return false;
        }

        // a stone that only reaches over a block's edge rests on the block too
        bool OnBuildEdge(Bounds b)
        {
            var m = b.center;
            var e = b.extents;
            float low = b.min.y;
            return OnBuild(m, low) || OnBuild(m + Vector3.right * e.x, low) || OnBuild(m - Vector3.right * e.x, low)
                || OnBuild(m + Vector3.forward * e.z, low) || OnBuild(m - Vector3.forward * e.z, low);
        }

        bool OnFresh(Slab fresh, Vector2Int k, Vector3 p) => fresh != null && InSquare(CellWorld(fresh, k), fresh.Yaw, p);

        void RideWood(LandPress.Change c, Slab fresh, Vector2Int freshK)
        {
            if (!rig || rig.W == null)
                return;
            // on the new block's square: what lies over its top comes down onto it, as one pile; what lies under it is lifted by FoundLift, after this
            liftWood.Clear();
            float lowest = float.MaxValue;
            foreach (var p in rig.W.Pieces)
            {
                if (p.Held)
                    continue;
                var mid = (p.A + p.B) * 0.5f;
                if (OnFresh(fresh, freshK, mid))
                {
                    liftWood.Add(p);
                    lowest = Mathf.Min(lowest, LowOver(CellWorld(fresh, freshK), fresh.Yaw, p) - WoodFireRig.VisR(p));
                    continue;
                }
                float dy = c.At(mid.x, mid.z);
                if (Mathf.Abs(dy) < RideLeastM || OnBuild(mid, Mathf.Min(p.A.y, p.B.y)))
                    continue;
                rig.LiftPiece(p, dy);
                RodeWood++;
            }
            if (liftWood.Count == 0)
                return;
            float down = BaseY(fresh, freshK, fresh.Cells[freshK].BlockLv) - lowest;
            if (down >= 0f)
                return;
            foreach (var p in liftWood)
            {
                rig.LiftPiece(p, down);
                RodeWood++;
            }
        }

        void RideThings(LandPress.Change c, Slab fresh, Vector2Int freshK)
        {
            var box = c.Box;
            var g = PressLand;
            float y = g.SurfaceHeight(box.center.x, box.center.y);
            float tall = 3f + box.width + box.height;
            rideThings.Clear();
            foreach (var h in Physics.OverlapBox(new Vector3(box.center.x, y, box.center.y), new Vector3(box.width * 0.5f, tall, box.height * 0.5f), Quaternion.identity, ~0, QueryTriggerInteraction.Collide))
            {
                var t = h ? h.GetComponentInParent<ItemThing>() : null;
                if (!t || !rideThings.Add(t) || t.GetComponentInParent<Walker>())
                    continue;
                var p = t.transform.position;
                if (OnFresh(fresh, freshK, p))
                {
                    float over = h.bounds.min.y - BaseY(fresh, freshK, fresh.Cells[freshK].BlockLv);
                    if (over > ThingLeastM && !ItemShapes.IsRock(t.Id))
                    {
                        t.transform.position = p + Vector3.down * over;
                        RodeThings++;
                    }
                    continue;
                }
                float dy = c.At(p.x, p.z);
                if (Mathf.Abs(dy) < RideLeastM || OnBuildEdge(h.bounds))
                    continue;
                t.transform.position = p + Vector3.up * dy;
                RodeThings++;
            }
        }

        void RideHearths(LandPress.Change c)
        {
            var hs = LoopHearth.I;
            if (!hs)
                return;
            foreach (var h in hs.All)
            {
                if (!h.Root || OnBuild(h.At, h.At.y))
                    continue;
                h.At.y += c.At(h.At.x, h.At.z);
                for (int i = 0; i < h.Stones.Count; i++)
                {
                    var st = h.Stones[i];
                    float dy = c.At(st.At.x, st.At.z);
                    if (Mathf.Abs(dy) < RideLeastM)
                        continue;
                    st.At.y += dy;
                    h.Stones[i] = st;
                    var t = st.Thing is GameObject go ? (go ? go.transform : null) : st.Thing is Component m && m ? m.transform : null;
                    if (t)
                        t.position += Vector3.up * dy;
                }
            }
        }

        void RideBoxes(LandPress.Change c)
        {
            var bs = StorageBoxes.I;
            if (!bs)
                return;
            foreach (var b in bs.All)
            {
                if (!b.Root || OnBuild(b.At, b.At.y))
                    continue;
                float dy = c.At(b.At.x, b.At.z);
                if (Mathf.Abs(dy) >= RideLeastM)
                    b.Root.position += Vector3.up * dy;
            }
        }

        void RidePlayers(LandPress.Change c, Slab fresh, Vector2Int freshK)
        {
            foreach (var h in Players.All)
            {
                if (!h || !h.Body)
                    continue;
                var p = h.Body.transform.position;
                if (OnBuild(p, p.y))
                    continue;
                float dy = c.At(p.x, p.z);
                if (OnFresh(fresh, freshK, p))
                {
                    // the block is solid already: he is set on its top now
                    Carry(h.Body, Mathf.Max(dy, BaseY(fresh, freshK, fresh.Cells[freshK].BlockLv) - p.y));
                    continue;
                }
                if (Mathf.Abs(dy) < 0.01f)
                    continue;
                rideLate.Add((h.Body, p.y + dy - PressLand.FirmHeight(p.x, p.z)));
            }
            if (rideLate.Count == 0)
                return;
            var chunks = one && one.Valley != null ? one.Valley.Chunks : null;
            if (chunks != rideChunks)
            {
                if (rideChunks)
                    rideChunks.Baked -= RideBaked;
                rideChunks = chunks;
                if (rideChunks)
                    rideChunks.Baked += RideBaked;
            }
            StartCoroutine(RideTheRest());
        }

        // A player rides at the moment the land's solid is made anew, not before: moved sooner he would stand in the old solid, and that
        // throws him up and aside. What is kept is how high he stood over the firm snow, so nobody who lifts him too lifts him twice.
        readonly List<(Walker body, float over)> rideLate = new List<(Walker, float)>();
        GroundChunks rideChunks;

        void RideBaked(float x0, float z0, float x1, float z1)
        {
            for (int i = rideLate.Count - 1; i >= 0; i--)
            {
                var r = rideLate[i];
                var p = r.body ? r.body.transform.position : Vector3.zero;
                if (r.body && (p.x < x0 || p.x > x1 || p.z < z0 || p.z > z1))
                    continue;
                rideLate.RemoveAt(i);
                if (r.body)
                    Carry(r.body, PressLand.FirmHeight(p.x, p.z) + r.over - p.y);
            }
        }

        // no solid was made where he stands (it waits its turn half a second at most): he rides then
        IEnumerator RideTheRest()
        {
            yield return new WaitForSeconds(0.6f);
            RideBaked(float.MinValue, float.MinValue, float.MaxValue, float.MaxValue);
        }

        void Carry(Walker body, float dy)
        {
            if (!body || Mathf.Abs(dy) < 0.01f)
                return;
            body.Teleport(body.transform.position + Vector3.up * dy, body.Yaw);
            RodePlayers++;
        }

        // the axe's own trees and stumps, the burnt ones beside them, the crash's charred stand, the scatter's trees, the drawn forest
        void RideTrees(LandPress.Change c)
        {
            if (!rideAxe)
                rideAxe = GetComponent<WoodAxe>();
            rideTrees.Clear();
            if (rideAxe)
            {
                foreach (var t in rideAxe.Trees)
                {
                    float dy = c.At(t.At.x, t.At.z);
                    if (t.Go)
                        rideTrees.Add(t.Go);
                    if (Mathf.Abs(dy) < RideLeastM)
                        continue;
                    t.At.y += dy;
                    if (t.Go)
                        t.Go.position += Vector3.up * dy;
                    RodeTrees++;
                }
                RideChildren(rideAxe.transform.Find("Axe stand (CUT-1)"), c);
            }
            if (!rideCharred)
            {
                var go = GameObject.Find("Charred stand (CW-13a, stand-in look)");
                rideCharred = go ? go.transform : null;
            }
            RideChildren(rideCharred, c);
            var ground = one.Valley as TerrainOne;
            if (ground && ground.Trees)
                RodeTrees += ground.Trees.LandMoved(c.Box, c.At);
            if (DeadForestView.I)
                DeadForestView.I.LandMoved(c.Box);
        }

        void RideChildren(Transform root, LandPress.Change c)
        {
            if (!root)
                return;
            for (int i = 0; i < root.childCount; i++)
            {
                var t = root.GetChild(i);
                if (!rideTrees.Add(t))
                    continue;
                float dy = c.At(t.position.x, t.position.z);
                if (Mathf.Abs(dy) < RideLeastM)
                    continue;
                t.position += Vector3.up * dy;
                RodeTrees++;
            }
        }

        readonly List<ForestTree> drawnNear = new List<ForestTree>();

        // a tree the forest only draws: real trees are planted near him a few a frame, so one he can see may not be real yet
        bool DrawnTreeOn(LandPress.Block b)
        {
            var view = DeadForestView.I;
            if (!view || view.Forest == null)
                return false;
            drawnNear.Clear();
            view.Forest.Near(b.X, b.Z, cellM + 1f, drawnNear);
            foreach (var t in drawnNear)
                if (t.Kind != ForestTreeKind.Fallen && view.Draws(t.Cell) && b.Off(t.Pos.x, t.Pos.y) < t.ButtCm * 0.005f * SizeLook.Wood)
                    return true;
            return false;
        }

        // the burnt trees have a body and are no trees of the axe
        bool BurntTree(Transform t)
        {
            var stand = rideAxe ? rideAxe.transform.Find("Axe stand (CUT-1)") : null;
            return stand && t.IsChildOf(stand);
        }

        /// <summary>May the land move here for a block on this square (asked with FoundFree, in a game where blocks press)</summary>
        bool PressMay(Vector3 mid, float yaw, out string why)
        {
            why = "";
            var g = PressLand;
            var r = PressSettings.Live.Rule;
            var b = new LandPress.Block(mid, yaw, cellM, 0f);
            g.Nearest(mid.x, mid.z, out int ci, out int cj);
            int m = Mathf.CeilToInt((cellM + r.Flat) / g.Cell);
            for (int j = Mathf.Max(0, cj - m); j <= Mathf.Min(g.Nz - 1, cj + m); j++)
                for (int i = Mathf.Max(0, ci - m); i <= Mathf.Min(g.Nx - 1, ci + m); i++)
                    if (g.WaterAt(i, j) != GroundData.NoWater && b.Off(g.Origin.x + i * g.Cell, g.Origin.y + j * g.Cell) <= r.Flat)
                    {
                        why = "water or ice lies here: no block on it";
                        return false;
                    }
            if (!rideAxe)
                rideAxe = GetComponent<WoodAxe>();
            if (rideAxe)
                foreach (var t in rideAxe.Trees)
                    if (t.Go && !t.Falling && b.Off(t.At.x, t.At.z) < t.ButtCm * 0.005f * SizeLook.Wood)
                    {
                        why = TreeWhy;
                        return false;
                    }
            if (DrawnTreeOn(b))
            {
                why = TreeWhy;
                return false;
            }
            int n = Physics.OverlapBoxNonAlloc(new Vector3(mid.x, G(mid.x, mid.z), mid.z), new Vector3(0.49f * cellM, 1f, 0.49f * cellM), liftHits, Quaternion.Euler(0f, yaw, 0f), ~0, QueryTriggerInteraction.Collide);
            for (int i = 0; i < n; i++)
            {
                if (liftHits[i] && BurntTree(liftHits[i].transform))
                {
                    why = TreeWhy;
                    return false;
                }
                var t = liftHits[i] ? liftHits[i].GetComponentInParent<ItemThing>() : null;
                if (t && ItemShapes.IsRock(t.Id))
                {
                    why = "a big rock stands here: build beside it";
                    return false;
                }
            }
            var bs = StorageBoxes.I;
            if (bs)
                foreach (var x in bs.All)
                    if (x.Root && b.Off(x.At.x, x.At.z) < 0.5f * Mathf.Min(StorageSettings.Live.size.x, StorageSettings.Live.size.z))
                    {
                        why = "a storage box stands here: take it up first";
                        return false;
                    }
            string bar = Press.Bar != null ? Press.Bar(mid, 0.5f * cellM + r.Reach) : "";
            if (string.IsNullOrEmpty(bar))
                return true;
            why = bar;
            return false;
        }
    }
}
