using GE.Survival.Fire;
using GE.Survival.FireScene;
using UnityEngine;

namespace GE.Survival.Loop.Grid
{
    // BUILD-1 step 4 (BUILD-SYSTEM-1, the plan's step 4), behind grid.frame: COLUMNS of 1 m and 2 m (rows column_2 and column_4 of
    // Tables/pieces.csv: a row's number is its length in half metres).
    //   - A column stands on the ground of any square of a frame build, flat or not, also where the ground lies under the build's
    //     level. Its foot reads the EARTH under the snow, at the lowest point under the foot, and goes down to it. Its top is on a
    //     whole level of the build: the highest one the length reaches from the earth. What is left over sinks into the earth
    //     (always less than 1 m). So downhill a 2 m column brings the ground up to the level the walls stand on.
    //   - Its top holds what a wall top holds: a floor, a wall piece, a stair. It is a wall piece in every other rule (held, health,
    //     take-down by health, mending, the machines' wall), but walls do not join it and it stops no wind.
    //   - It costs logs (1 for 1 m, 2 for 2 m), taken from what lies near him; taken down, the logs it still holds are laid beside it.
    //   - The save keeps its length and its sink (kind 4).
    // Not in yet: a column on a piece or on a column, columns in half metres, 3 m and 4 m, the rock block, the beam.
    public sealed partial class GridBuild
    {
        public int ColumnsSet; float aimSink; GameObject ghostCol;
        /// <summary>The column's ghost is drawn this frame</summary>
        public bool GhostColumn => ghostCol && ghostCol.activeSelf;
        public static bool IsColumn(Piece p) => p == Piece.Column || p == Piece.ColumnTall;
        public static int ColSteps(Piece p) => p == Piece.Column ? 2 : p == Piece.ColumnTall ? 4 : 0;
        public Piece PieceOf(GridWall w) => w.Column ? (w.High >= 4 ? Piece.ColumnTall : Piece.Column) : w.Stair ? Piece.Stair : Piece.Wall;
        static string WordOf(GridWall w) => w.Column ? "column" : w.Stair ? "stair" : "wall piece";
        // the earth under the snow (never over what he walks on: a dug hole counts)
        float Earth(float x, float z) => Mathf.Min(G(x, z), one.Valley.Ground.GroundHeight(x, z));
        /// <summary>The lowest earth under a column's foot in this square</summary>
        public float EarthLo(Slab s, Vector2Int k)
        {
            float lo = float.MaxValue, h = GridWall.ColW * 0.5f / cellM;
            foreach (var o in new[] { new Vector2(-h, -h), new Vector2(h, -h), new Vector2(-h, h), new Vector2(h, h), Vector2.zero }) { var p = CellWorld(s, k + o); lo = Mathf.Min(lo, Earth(p.x, p.z)); }
            return lo;
        }
        /// <summary>Where a column of so many steps stands over this earth: the level of its top metre, and how far its foot sinks</summary>
        public static void ColumnFit(float earthLo, float level0, int steps, float airLetThrough, out int level, out float sink)
        {
            int bottom = 2 * Mathf.FloorToInt((earthLo - level0 + airLetThrough) / (2f * StepM)); // the whole metre at or under the earth
            level = bottom + steps - 2; sink = Mathf.Max(0f, earthLo - (level0 + bottom * StepM));
        }
        public bool ColumnOk(Slab s, Vector2Int k, Piece p, out int lv, out float sink, out string why)
        {
            why = ""; lv = 0; sink = 0f; int steps = ColSteps(p);
            if (s == null || !s.Frame) { why = "a column goes into a build begun with the hammer's grid on"; return false; }
            if (!s.Cells.TryGetValue(k, out var c)) { why = "outside the slab's grid"; return false; }
            if (k == Vector2Int.zero && !s.Found) { why = "the slab itself: the next cell"; return false; }
            if (c.Box != null) { why = "a box is there"; return false; }
            // FOUNDATION-1 (the director 1 Jan: "Column and beams is to be place on the foundation"): on a stone block the block's top is
            // the column's earth. It stands on the top, nothing sinks in, and its top is the block's level plus its own length.
            bool onBlock = s.Found && c.Block; float earth = onBlock ? BaseY(s, k, c.BlockLv) : EarthLo(s, k);
            if (onBlock) { lv = c.BlockLv + steps - 2; sink = 0f; } else ColumnFit(earth, s.Level0, steps, flatSpreadM, out lv, out sink);
            if (lv < 0) { why = $"the earth lies {s.Level0 - earth:0.0} m under the build's level here: a column of {steps * StepM:0} m is too short{(p == Piece.Column ? " (take the 2 m column)" : " (longer columns are not in yet)")}"; return false; }
            for (int l = Mathf.Max(0, lv - (steps - 2)); l <= lv; l += 2)
            {
                var any = PieceAt(s, k, l, false); if (any) { why = any.Blocking ? "a piece stands there" : "a broken piece lies there: clear it first (right mouse)"; return false; }
                if (FloorAt(s, k, l) != null) { why = "a floor is there"; return false; }
            }
            why = ColumnIn(s, k, lv, steps, sink); if (why != "") return false; // not into a rock, not through a trunk
            why = BeamIn(s, k, lv - (steps - 2), lv + 2); if (why != "") return false; // BEAM-1: not through a beam (one on its top is held by it)
            var lp = ToLocal(s, Me); float r = 0.35f / cellM, y1 = BaseY(s, k, lv) + GridWall.LevelH, y0 = y1 - steps * StepM - sink, py = Me.y;
            if (Mathf.Abs(lp.x - k.x) < GridWall.ColW * 0.5f / cellM + r && Mathf.Abs(lp.y - k.y) < GridWall.ColW * 0.5f / cellM + r && py < y1 && py + 1.8f > y0) { why = "you stand there"; return false; }
            return true;
        }
        /// <summary>Sets a column where ColumnOk says (checks and a load; the hammer goes through Left)</summary>
        public GridWall SetColumn(Slab s, Vector2Int k, Piece p)
        {
            if (!ColumnOk(s, k, p, out int lv, out float sink, out string why)) { LastLine = why; return null; }
            return SetWall(s, k, lv, -1, ColSteps(p), sink);
        }
        void ColumnGhost()
        {
            if (!IsColumn(Holding) || !aimHas || aimSlab == null) return;
            if (!aimSlab.Frame || !aimSlab.Cells.ContainsKey(aimK)) return;
            if (!ghostCol) { ghostCol = GameObject.CreatePrimitive(PrimitiveType.Cube); ghostCol.name = "ghost column"; Destroy(ghostCol.GetComponent<Collider>()); ghostCol.transform.SetParent(root, false); }
            float h = ColSteps(Holding) * StepM + aimSink; var top = PieceBase(aimSlab, aimK, Mathf.Max(0, aimLv)) + Vector3.up * GridWall.LevelH;
            ghostCol.transform.SetPositionAndRotation(top - Vector3.up * (h * 0.5f), Quaternion.Euler(0f, aimSlab.Yaw, 0f)); ghostCol.transform.localScale = new Vector3(GridWall.ColW, h, GridWall.ColW);
            ghostCol.GetComponent<MeshRenderer>().sharedMaterial = aimOk ? ghostOk : ghostNo; ghostCol.SetActive(true);
        }
        // a log back from a column: laid on the ground beside it (the one that was paid, else a new one)
        public int LogsLaidBack;
        void LogBack(WoodPiece p, Vector3 by)
        {
            var at = by + Quaternion.Euler(0f, 40f * LogsLaidBack, 0f) * Vector3.right * 0.9f; at.y = G(at.x, at.z) + 0.15f;
            if (p == null) p = rig.W.MakeOf("log", 18f, 1.2f, 0f, at - Vector3.forward * 0.6f, at + Vector3.forward * 0.6f);
            if (!rig.W.Pieces.Contains(p)) rig.W.Pieces.Add(p);
            float y = rig.RestY(at - Vector3.forward * 0.6f, at + Vector3.forward * 0.6f, WoodFireRig.VisR(p), p);
            if (!float.IsNaN(y) && !float.IsInfinity(y)) rig.PlaceAt(p, at, Vector3.forward); // where the rig reads no height (the far pad) it stays where it is
            LogsLaidBack++; nearOf.Clear();
        }
    }
}
