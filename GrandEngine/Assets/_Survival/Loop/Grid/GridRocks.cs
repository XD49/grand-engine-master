using System.Collections.Generic;
using GE.Survival.Items;
using UnityEngine;

namespace GE.Survival.Loop.Grid
{
    // BUILD-1 (Lead 31 Dec), only with grid.frame on: no piece may stand inside a boulder or an edge rock, or through a standing tree
    // trunk. Building never changes the land, so nothing is removed: the square is refused and the ghost says why. A piece that only
    // touches a rock at its edge still goes: its box is asked smaller by grid.rock_allow_m on every side. Pieces already standing
    // (an old save) are not asked again: a load sets them by SetWall / SetFloor, which do not come here.
    public sealed partial class GridBuild
    {
        GE.Survival.Terrain.TerrainTrees treesRig; bool treesLooked; readonly List<(Vector3 at, float r)> treesNear = new List<(Vector3, float)>();
        public const string InRockWhy = "a rock stands there: no piece goes into it", InTreeWhy = "a tree stands there: no piece goes through it";
        /// <summary>"" if a piece with this box (its centre, half size and yaw) stands free of rocks and trunks; else the line the ghost says</summary>
        public string WorldThingIn(Vector3 centre, Vector3 half, float yaw)
        {
            if (!FrameOn) return "";
            float a = Mathf.Max(0f, HammerSettings.Live.rockAllowM);
            var h = new Vector3(Mathf.Max(0.02f, half.x - a), Mathf.Max(0.02f, half.y - a), Mathf.Max(0.02f, half.z - a));
            var rot = Quaternion.Euler(0f, yaw, 0f);
            foreach (var c in Physics.OverlapBox(centre, h, rot, ~0, QueryTriggerInteraction.Ignore))
            {
                if (!c) continue;
                var it = c.GetComponentInParent<ItemThing>(); if (it && ItemShapes.IsRock(it.Id)) return InRockWhy;
                if (c.GetComponentInParent<GE.Survival.Terrain.TerrainTrees>()) return InTreeWhy;
            }
            // the trunks the land knows of, whether they stop the body or not
            if (!treesLooked) { treesLooked = true; treesRig = FindAnyObjectByType<GE.Survival.Terrain.TerrainTrees>(); }
            if (treesRig)
            {
                treesNear.Clear(); treesRig.StandingNear(centre, h.x + h.z + 1f, treesNear);
                foreach (var t in treesNear)
                {
                    var d = Quaternion.Inverse(rot) * new Vector3(t.at.x - centre.x, 0f, t.at.z - centre.z);
                    float dx = Mathf.Max(0f, Mathf.Abs(d.x) - h.x), dz = Mathf.Max(0f, Mathf.Abs(d.z) - h.z);
                    if (dx * dx + dz * dz < t.r * t.r && centre.y + h.y > t.at.y) return InTreeWhy;
                }
            }
            return "";
        }
        string WallIn(Slab s, Vector2Int k, int lv) => WorldThingIn(PieceBase(s, k, lv) + Vector3.up * (GridWall.LevelH * 0.5f), new Vector3(cellM * 0.5f, GridWall.LevelH * 0.5f, cellM * 0.5f), s.Yaw);
        string FloorIn(Slab s, Vector2Int k, float top) { var m = CellWorld(s, k); m.y = top - GridFloor.Thick * 0.5f; return WorldThingIn(m, new Vector3(cellM * 0.5f, GridFloor.Thick * 0.5f, cellM * 0.5f), s.Yaw); }
        string ColumnIn(Slab s, Vector2Int k, int lv, int steps, float sink)
        {
            float y1 = BaseY(s, k, lv) + GridWall.LevelH, y0 = y1 - steps * StepM - sink; var m = CellWorld(s, k); m.y = (y0 + y1) * 0.5f;
            return WorldThingIn(m, new Vector3(GridWall.ColW * 0.5f, (y1 - y0) * 0.5f, GridWall.ColW * 0.5f), s.Yaw);
        }
    }
}
