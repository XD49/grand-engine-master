using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Frame;
using UnityEngine;

namespace GE.Survival.Loop.Grid
{
    // BEAM-1 (switch grid.beam, OFF; it needs grid.frame): the hammer's BEAM and BRACE (rows beam and brace of Tables/pieces.csv, paid in
    // logs lying near, as the columns are). The rule of what holds is GridFrameHold.cs; this is where the crosshair puts them.
    //   BEAM: aim at a column or a wall piece (any face: its top is where the beam lies), or at a stone block's top: the beam's first
    //   square is that square, its second the next one the way you look; R turns it a quarter. Aim at a beam and the new one carries its
    //   row on past the end nearest the crosshair, at the same height. So a row grows from a support, and a span is closed from both ends.
    //   BRACE: aim at a beam square: the brace's top is under it, its foot one square back along the beam, 1 m lower, on the side where a
    //   piece stands under the foot (else your side); R turns it to the other side. Aim at a brace and the next goes below it in its line.
    //   The ghost is green where the count holds the new piece, red with the words where it does not.
    public sealed partial class GridBuild
    {
        int aimBA, aimBD, beamTurn, aimBLen = 2; bool aimTurns; GameObject ghostBeam; Material beamGhostMat; // aimTurns: R picks something where he aims (walk 2)
        /// <summary>The beam's or brace's ghost is drawn this frame</summary>
        public bool GhostBeam => ghostBeam && ghostBeam.activeSelf;
        public int AimBeamAxis => aimBA; public int AimBeamWay => aimBD; public int AimBeamLen => aimBLen; public int BeamTurns => beamTurn;
        static Vector2Int StepOf(int a, int d) => new Vector2Int(GridBeam.EX[a] * d, GridBeam.EY[a] * d);
        public void BeamTurn() { beamTurn = (beamTurn + 1) % 4; }

        // the way he looks, in the build's own axes, then R's quarter turns: (axis, way)
        void LookWay(Slab s, Vector3 dir, out int a, out int d)
        {
            var f = Quaternion.Euler(0f, -s.Yaw, 0f) * dir; int look = Mathf.Abs(f.x) > Mathf.Abs(f.z) ? (f.x > 0f ? 0 : 1) : (f.z > 0f ? 2 : 3);
            for (int t = 0; t < beamTurn; t++) look = look == 0 ? 2 : look == 2 ? 1 : look == 1 ? 3 : 0;
            a = look >= 2 ? 1 : 0; d = look == 0 || look == 2 ? 1 : -1;
        }
        // the nearest piece of a build under the crosshair: a wall piece or column (not a stair), a beam or brace; floors are looked through
        bool FrameRay(Ray ray, float lim, out GridWall hw, out GridBeam hb, out RaycastHit best)
        {
            hw = null; hb = null; best = default; float bd = lim;
            foreach (var h in Physics.RaycastAll(ray, lim, ~0, QueryTriggerInteraction.Ignore))
            {
                if (h.distance >= bd) continue;
                var b = h.collider.GetComponent<GridBeam>(); if (b && !b.Falling && b.S != null) { bd = h.distance; best = h; hb = b; hw = null; continue; }
                var w = h.collider.GetComponentInParent<GridWall>(); if (w && w.Blocking && w.S != null && !w.Stair) { bd = h.distance; best = h; hw = w; hb = null; }
            }
            return hw != null || hb != null;
        }
        // Aim()'s part for a beam or a brace (groundD: the ground or a block under the crosshair, -1 none)
        void FrameAim(Ray ray, float groundD)
        {
            aimTurns = false;
            if (!BeamOn) { aimWhy = "beams are off (grid.beam)"; return; }
            float lim = Mathf.Min(groundD < 0f ? float.MaxValue : groundD, reachM + 6f);
            FrameRay(ray, lim, out var hw, out var hb, out var hit);
            Slab s = null; Vector2Int k = default; int a = 0, d = 1, top = 0;
            if (Holding == Piece.Beam)
            {
                if (hw) { s = hw.S; k = hw.K; top = hw.Level + Up(s); LookWay(s, ray.direction, out a, out d); aimTurns = true; }
                else if (hb && !hb.Brace)
                {   // carry the row on past the end nearest the crosshair
                    s = hb.S; a = hb.A; top = hb.K; var l = ToLocal(s, hit.point);
                    bool far = Vector2.Dot(l - ((Vector2)hb.K0 + (Vector2)hb.K1) * 0.5f, (Vector2)StepOf(hb.A, hb.D)) > 0f; // BEAM-1 walk 2: the half aimed at, so a 1 m beam (one square) has two ends too
                    d = far ? hb.D : -hb.D; k = (far ? hb.K1 : hb.K0) + StepOf(a, d);
                }
                else if (groundD >= 0f)
                {   // a stone block's top
                    var fs = FoundAt(ray.GetPoint(groundD), out var fk, out _);
                    if (fs != null && fs.Cells.TryGetValue(fk, out var c) && c.Block) { s = fs; k = fk; top = c.BlockLv; LookWay(s, ray.direction, out a, out d); aimTurns = true; }
                }
                if (s == null) { aimWhy = "aim at a column, wall, block or beam end"; if (hb) { aimHas = true; aimAt = hit.point; } return; }
            }
            else
            {
                if (hb && !hb.Brace)
                {   // the brace's top under the beam square aimed at; its foot one square back along the beam
                    s = hb.S; a = hb.A; top = hb.K; var l = ToLocal(s, hit.point);
                    k = (l - (Vector2)hb.K1).sqrMagnitude < (l - (Vector2)hb.K0).sqrMagnitude ? hb.K1 : hb.K0; // the top square for now
                    var ground = CountGround(s); var cells = new List<FramePiece>(); CountCells(s, cells); var at = new HashSet<FramePiece>(cells);
                    bool Footed(Vector2Int f) => ground(f.x, f.y) >= top - 2 || at.Contains(new FramePiece(FrameKind.Column, f.x, f.y, top - 2)) || at.Contains(new FramePiece(FrameKind.Wall, f.x, f.y, top - 2)) || at.Contains(new FramePiece(FrameKind.Column, f.x, f.y, top - 3)) || at.Contains(new FramePiece(FrameKind.Wall, f.x, f.y, top - 3));
                    var me = ToLocal(s, Me); var back = k - StepOf(a, 1); var fore = k + StepOf(a, 1);
                    bool bf = Footed(back), ff = Footed(fore); int side = bf != ff ? (bf ? 1 : -1) : ((me - (Vector2)back).sqrMagnitude <= (me - (Vector2)fore).sqrMagnitude ? 1 : -1); // foot on the back side: the brace runs +1 to its top
                    if (beamTurn % 2 == 1) side = -side; aimTurns = true;
                    d = side; k -= StepOf(a, d); // the foot square
                }
                else if (hb && hb.Brace) { s = hb.S; a = hb.A; d = hb.D; top = hb.K - 2; k = hb.K0 - StepOf(a, d); } // the next below in its line
                if (s == null) { aimWhy = "aim at a beam (or a brace) to brace it"; if (hw) { aimHas = true; aimAt = hit.point; } return; }
            }
            aimHas = true; aimAt = hit.collider ? hit.point : ray.GetPoint(Mathf.Max(0f, groundD)); aimSlab = s; aimK = k; aimLv = top; aimBA = a; aimBD = d;
            aimOk = Holding == Piece.Beam ? BeamOk(s, k, a, d, top, out aimWhy) : BraceOk(s, k, a, d, top, out aimWhy); aimBLen = 2;
            if (!aimOk && Holding == Piece.Beam && BeamOk(s, k, a, d, top, out _, 1)) { aimOk = true; aimWhy = ""; aimBLen = 1; } // the short beam: where a 2 m one does not fit or hold (fault 2+3)
        }

        // ---------------- where it lies in the world ----------------
        void BeamEnds(Slab s, Vector2Int k0, int a, int d, int top, out Vector3 from, out Vector3 to, int len = 2)
        {
            var st = (Vector2)StepOf(a, d); float y = BaseY(s, k0, top) - GridBeam.Deep * 0.5f;
            from = CellWorld(s, k0 - st * 0.5f); to = CellWorld(s, k0 + st * (len - 0.5f)); from.y = to.y = y;
        }
        void BraceEnds(Slab s, Vector2Int foot, int a, int d, int top, out Vector3 from, out Vector3 to)
        {
            var st = (Vector2)StepOf(a, d);
            from = CellWorld(s, foot + st * (GridWall.ColW * 0.5f + GridBeam.BraceW * 0.5f)); from.y = BaseY(s, foot, top - 2);
            to = CellWorld(s, foot + st); to.y = BaseY(s, foot, top) - GridBeam.Deep;
        }
        bool OnHim(Vector3 from, Vector3 to, float half)
        {
            var me = Me; var d = to - from; float t = d.sqrMagnitude < 1e-6f ? 0f : Mathf.Clamp01(Vector3.Dot(new Vector3(me.x - from.x, 0f, me.z - from.z), new Vector3(d.x, 0f, d.z)) / new Vector3(d.x, 0f, d.z).sqrMagnitude);
            var p = from + d * t; return new Vector2(p.x - me.x, p.z - me.z).magnitude < 0.35f + half && p.y + half > me.y && p.y - half < me.y + 1.8f;
        }
        string ThingIn(Slab s, Vector3 from, Vector3 to, float half)
        {
            var m = (from + to) * 0.5f; var along = Quaternion.Euler(0f, -s.Yaw, 0f) * (to - from);
            return WorldThingIn(m, new Vector3(Mathf.Abs(along.x) * 0.5f + half, Mathf.Abs(along.y) * 0.5f + half, Mathf.Abs(along.z) * 0.5f + half), s.Yaw);
        }

        // ---------------- may it go ----------------
        public bool BeamOk(Slab s, Vector2Int k0, int a, int d, int top, out string why, int len = 2)
        {
            why = "";
            if (s == null || !s.Frame) { why = "beams go in a hammer-grid build"; return false; }
            if (BeamNumbers == null) { why = "no row wood in frame_reach.csv"; return false; }
            var k1 = len > 1 ? k0 + StepOf(a, d) : k0;
            if (Mathf.Min(Vector3.Distance(Flat(CellWorld(s, k0)), Flat(Me)), Vector3.Distance(Flat(CellWorld(s, k1)), Flat(Me))) > reachM) { why = $"too far (within {reachM:0} m)"; return false; }
            foreach (var q in len > 1 ? new[] { k0, k1 } : new[] { k0 })
            {
                foreach (var b in BeamsOf(s)) if (!b.Brace && b.K == top && b.A == a && (b.K0 == q || b.K1 == q)) { why = "a beam lies there"; return false; } // one at a right angle may share the square: a corner, a T, a cross (fault 4)
                foreach (var w in s.Walls) if (w && w.K == q && w.Level - w.Down < top && w.Level + Up(s) > top) { why = w.Blocking ? "a piece stands there: a beam lies on its top" : "a broken piece lies there: clear it first (right mouse)"; return false; }
            }
            BeamEnds(s, k0, a, d, top, out var from, out var to, len);
            why = ThingIn(s, from, to, GridBeam.Deep * 0.5f); if (why != "") return false;
            if (OnHim(from, to, GridBeam.Deep * 0.5f)) { why = "you stand there"; return false; }
            var add = new List<FramePiece> { new FramePiece(FrameKind.Beam, k0.x, k0.y, top, a) }; if (len > 1) add.Add(new FramePiece(FrameKind.Beam, k1.x, k1.y, top, a));
            var h = BeamHold(s, add);
            if (!add.TrueForAll(h.Contains)) { why = $"won't hold: {BeamNumbers.BeamM} m at most from a column (a brace adds more)"; return false; }
            return true;
        }
        public bool BraceOk(Slab s, Vector2Int foot, int a, int d, int top, out string why)
        {
            why = "";
            if (s == null || !s.Frame) { why = "braces go in a hammer-grid build"; return false; }
            if (BeamNumbers == null) { why = "no row wood in frame_reach.csv"; return false; }
            var piece = GridBeam.BracePiece(foot, a, d, top);
            foreach (var b in BeamsOf(s)) if (b.Brace) { onePiece.Clear(); b.Pieces(onePiece); if (onePiece[0].Equals(piece)) { why = "a brace is there"; return false; } }
            if (Mathf.Max(CountGround(s)(foot.x, foot.y), s.Cells.ContainsKey(foot) ? Foot(s, foot) : FrameCount.NoGround) > top - 2) { why = "its foot would be in the ground"; return false; } // the earth, not a column's sunk foot
            if (Vector3.Distance(Flat(CellWorld(s, foot)), Flat(Me)) > reachM + 1f) { why = $"too far (within {reachM:0} m)"; return false; }
            BraceEnds(s, foot, a, d, top, out var from, out var to);
            why = ThingIn(s, from, to, GridBeam.BraceW * 0.5f); if (why != "") return false;
            if (OnHim(from, to, GridBeam.BraceW * 0.5f)) { why = "you stand there"; return false; }
            if (!BeamHold(s, new List<FramePiece> { piece }).Contains(piece)) { why = "won't hold: its foot needs a column, a wall, the ground or a brace below"; return false; }
            return true;
        }

        // ---------------- set (by Left, a load, a check) ----------------
        public GridBeam SetBeam(Slab s, Vector2Int k0, int a, int d, int top, int len = 2)
        {
            BeamEnds(s, k0, a, d, top, out var from, out var to, len);
            var b = GridBeam.Make(s.Root, from, to, false, WallPostMat ? WallPostMat : woodMat);
            b.S = s; b.K0 = k0; b.A = a; b.D = d; b.K = top; b.Len = len; b.RowId = len == 1 ? "beam_1m" : "beam"; var row = PieceRow(b.RowId); if (row != null) b.MaxHp = b.Hp = row.Number("health");
            BeamsOf(s).Add(b); if (restoring) return b; // a load: the pieces come back in the order they were set; no counts, no words
            BeamsSet++; Support(s, b.transform.position);
            Sfx.Play("log_drop_snow", b.transform.position, 0.6f, 0.9f); Sfx.Play("wood_crack", b.transform.position, 0.15f, 1.3f);
            Say($"a beam of {len} m set, its top {(top - Foot(s, k0)) * StepM:0.0} m over the ground here ({Have("log")} logs near)");
            return b;
        }
        public GridBeam SetBrace(Slab s, Vector2Int foot, int a, int d, int top)
        {
            BraceEnds(s, foot, a, d, top, out var from, out var to);
            var b = GridBeam.Make(s.Root, from, to, true, WallPostMat ? WallPostMat : woodMat);
            b.S = s; b.K0 = foot; b.A = a; b.D = d; b.K = top; b.RowId = "brace"; var row = PieceRow(b.RowId); if (row != null) b.MaxHp = b.Hp = row.Number("health");
            BeamsOf(s).Add(b); if (restoring) return b; // a load: the pieces come back in the order they were set; no counts, no words
            BracesSet++; Support(s, b.transform.position);
            Sfx.Play("log_drop_snow", b.transform.position, 0.5f, 1.0f); Sfx.Play("wood_crack", b.transform.position, 0.15f, 1.4f);
            Say($"a brace set under the beam ({Have("log")} logs near)");
            return b;
        }
        // Left()'s part: what the aim found
        Object SetFramePiece() => Holding == Piece.Beam ? SetBeam(aimSlab, aimK, aimBA, aimBD, aimLv, aimBLen) : (Object)SetBrace(aimSlab, aimK, aimBA, aimBD, aimLv);

        // ---------------- take down (right mouse) ----------------
        /// <summary>The beam or brace under the crosshair, if it is nearer than any other piece</summary>
        const float TieM = 0.04f; // BEAM-WALK-3: the floor wins a tie with the beam it lies on
        public GridBeam AimedBeam()
        {
            var cam = one.Valley.Camera; var ray = cam ? cam.AimRay : new Ray(Camera.main.transform.position, Camera.main.transform.forward);
            if (!FrameRay(ray, reachM + 4f, out _, out var hb, out var hit)) return null;
            // BEAM-WALK-3: a floor laid on a beam shares the beam's top 8 cm (both tops at BaseY): from above both are hit at the same
            // distance and the beam won the tie (the beam came down when he aimed at the floor's middle). A floor up to TieM behind the
            // beam's hit now wins; the beam's side and underside are still the beam (no floor within 4 cm behind them)
            foreach (var f in Physics.RaycastAll(ray, hit.distance + TieM, ~0, QueryTriggerInteraction.Ignore)) { var fl = f.collider.GetComponent<GridFloor>(); if (fl && fl.Standing) return null; } // a floor in front: the floor's
            return hb;
        }
        // Right()'s part: true when it took (or refused) a beam or brace
        bool BeamRight()
        {
            if (beamsOf.Count == 0) return false;
            var b = AimedBeam(); if (b == null) return false;
            if (!CanTakeBeam(b, out var why)) { Refuse(why); return true; }
            var s = b.S; var at = b.transform.position; BeamsOf(s).Remove(b); BeamGiveBack(b); Destroy(b.gameObject); Removed++; BeamsTaken++;
            Support(s, at); Say($"the {(b.Brace ? "brace" : "beam")} taken down: its logs laid beside it"); Sfx.Play("log_drop_snow", at, 0.5f); Sfx.Play("pickup_rustle", Me, 0.35f, 1.1f);
            return true;
        }

        // BEAM-1 floor beside (home's yes 2 Jan): AimFloorPiece's LAST look, when nothing else is found: where the ray crosses the level of a beam's top,
        // the square right beside that beam (across its run, not past its ends); two levels over each other: the crossing nearer the eye
        void AimFloorBeside(Ray ray, float lim, ref Slab s, ref Vector2Int k, ref int lv, ref float top, ref Vector3 at)
        {
            if (beamsOf.Count == 0 || Mathf.Abs(ray.direction.y) < 1e-3f) return;
            float bt = lim;
            foreach (var sl in Slabs) if (sl != null) foreach (var b in BeamsOf(sl))
            {
                if (!b || b.Brace || b.Falling) continue;
                float y = BaseY(sl, b.K0, b.K), t = (y - ray.origin.y) / ray.direction.y; if (t <= 0f || t >= bt) continue;
                var p = ray.GetPoint(t); var l = ToLocal(sl, p); var kk = new Vector2Int(Mathf.RoundToInt(l.x), Mathf.RoundToInt(l.y)); var side = b.A == 0 ? new Vector2Int(0, 1) : new Vector2Int(1, 0);
                if (kk != b.K0 + side && kk != b.K0 - side && kk != b.K1 + side && kk != b.K1 - side) continue;
                bt = t; s = sl; k = kk; lv = b.K; top = BaseY(sl, kk, b.K); at = p;
            }
            if (s != null) BeamCell(s, k, lv);
        }
        // AimFloorPiece's first look: the nearest piece under the crosshair is a beam: the floor goes on that square, at the beam's top
        bool AimFloorOnBeam(Ray ray, float lim)
        {
            if (beamsOf.Count == 0) return false;
            GridBeam hb = null; RaycastHit best = default; float bd = lim;
            foreach (var h in Physics.RaycastAll(ray, lim, ~0, QueryTriggerInteraction.Ignore))
            {
                if (h.distance >= bd) continue;
                var b = h.collider.GetComponent<GridBeam>(); if (b && !b.Falling && b.S != null) { bd = h.distance; best = h; hb = b; continue; }
                if ((h.collider.GetComponent<GridFloor>() is GridFloor f && f.Standing) || (h.collider.GetComponentInParent<GridWall>() is GridWall w && w.Blocking)) { bd = h.distance; best = h; hb = null; }
            }
            if (hb == null || hb.Brace) return false;
            var s = hb.S; var l = ToLocal(s, best.point); var k = (l - (Vector2)hb.K1).sqrMagnitude < (l - (Vector2)hb.K0).sqrMagnitude ? hb.K1 : hb.K0;
            aimHas = true; aimAt = best.point; aimSlab = s; aimK = k; aimLv = hb.K; aimTopY = BaseY(s, k, hb.K);
            if (Vector3.Distance(Flat(CellWorld(s, k)), Flat(Me)) > reachM) { aimWhy = $"too far (within {reachM:0} m)"; return true; }
            BeamCell(s, k, hb.K); aimOk = FloorOk(s, k, hb.K, aimTopY, out aimWhy); return true;
        }

        // ---------------- the ghost ----------------
        void BeamGhost()
        {
            if (!IsFramePiece(Holding) || !aimHas || aimSlab == null || MendClaims) return;
            if (!ghostBeam) { ghostBeam = GameObject.CreatePrimitive(PrimitiveType.Cube); ghostBeam.name = "ghost beam"; Destroy(ghostBeam.GetComponent<Collider>()); ghostBeam.transform.SetParent(root, false); }
            Vector3 from, to; if (Holding == Piece.Beam) BeamEnds(aimSlab, aimK, aimBA, aimBD, aimLv, out from, out to, aimBLen); else BraceEnds(aimSlab, aimK, aimBA, aimBD, aimLv, out from, out to);
            var along = to - from; float len = Mathf.Max(1e-3f, along.magnitude); float w = Holding == Piece.Beam ? GridBeam.Wide : GridBeam.BraceW, h = Holding == Piece.Beam ? GridBeam.Deep : GridBeam.BraceW;
            ghostBeam.transform.SetPositionAndRotation((from + to) * 0.5f, Quaternion.LookRotation(along / len, Vector3.up)); ghostBeam.transform.localScale = new Vector3(w + 0.02f, h + 0.02f, len);
            ghostBeam.GetComponent<MeshRenderer>().sharedMaterial = aimOk ? ghostOk : ghostNo; ghostBeam.SetActive(true);
        }
    }
}
