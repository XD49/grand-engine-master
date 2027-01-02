using System.Collections;
using System.Collections.Generic;
using System.IO;
using GE.Survival.Core;
using GE.Survival.Loop.Grid;
using GE.Survival.Terrain;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.Loop.EditorTools
{
    // BEAM-1 (switch grid.beam; the Lead's yes of 2 Jan): the beam and the brace in the seeded world (Survival_Loop, -gridSeed N, default 1),
    // with grid.frame on and grid.foundation off. The pieces are set by the builder's own calls (the rule the crosshair asks), not paid.
    //   4 rows on one big slab: a bare beam (4 m, the third refused, floors on it and beside it), a bridge between two columns set from
    //   both ends, one brace (5 m), two braces in a line (6 m); one look through the crosshair; the save (kinds 6 and 7), loaded again
    //   with grid.beam on and with it off; then a column broken under two rows: what the count no longer holds falls, the floors with it.
    //   Stills OUTSIDE git (-stillDir), batch mode with the graphics card.
    //   Unity -batchmode -projectPath . -executeMethod GE.Survival.Loop.EditorTools.LoopTools.GridBeamGate -gridSeed 1 -stillDir <folder>
    public static partial class LoopTools
    {
        public static void GridBeamGate()
        {
            int seed = 1; var args = System.Environment.GetCommandLineArgs(); int ai = System.Array.IndexOf(args, "-gridSeed");
            if (ai >= 0 && ai + 1 < args.Length) int.TryParse(args[ai + 1], out seed);
            int di = System.Array.IndexOf(args, "-stillDir"); string dir = di >= 0 && di + 1 < args.Length ? args[di + 1] : Path.Combine(Path.GetTempPath(), "grid-beam-stills");
            GateGo(GridBeamRun(seed, dir), "Assets/_Survival/LoopScene/Scenes/Survival_Loop.unity", () =>
            { foreach (var id in AssetDatabase.FindAssets("t:TerrainSettings")) { var ts = AssetDatabase.LoadAssetAtPath<TerrainSettings>(AssetDatabase.GUIDToAssetPath(id)); ts.newSeedEachPlay = false; ts.seed = seed; EditorUtility.SetDirty(ts); } });
        }
        static void SwitchSet(string name, bool on)
        {
            var h = SheetRows.switches.Find(x => x.Name == name);
            if (h == null) { Check(false, $"the switch {name} is in the list"); return; }
            h.Set(SheetRows.StaticSwitch.One, on ? 1f : 0f);
        }

        static IEnumerator GridBeamRun(int seed, string dir)
        {
            float t = Time.time;
            while ((W == null || !W.Ready || I == null || I.Inv == null || O == null || O.Valley == null || O.Valley.Ground == null || !O.Valley.Player) && Time.time - t < 240f) yield return null;
            if (W == null || !W.Ready || I == null || O == null || O.Valley == null) { Check(false, $"seed {seed}: the seeded world did not come up"); Done(); yield break; }
            var o = O; var gd = o.Valley.Ground; var pl = o.Valley.Player; Time.captureFramerate = 30; yield return Seconds(4f);
            var g = Object.FindAnyObjectByType<GridBuild>(); if (!g) g = W.gameObject.AddComponent<GridBuild>();
            yield return Seconds(3f);
            Directory.CreateDirectory(dir); var notes = new List<string> { $"BEAM-1, seed {seed}: grid.frame on, grid.foundation off, grid.beam on. Set by the builder's own calls, not paid." };
            var cam = o.Valley.Camera;
            void Shot(string name, Vector3 from, Vector3 to, string what) { GridStill(cam.Cam, from, to, Path.Combine(dir, name)); notes.Add($"{name}: {what}"); }
            void Note(string s) { notes.Add(s); Debug.Log("LOOPC BEAM " + s); }

            // the flattest 18 m squares within 80 m of the start, in order, until every column of the four rows fits (the earth not too deep under the snow)
            var home = pl.transform.position; float H(float x, float z) => gd.SurfaceHeight(x, z); var spots = new List<(float d, Vector3 at)>();
            for (float x = home.x - 80f; x <= home.x + 80f; x += 4f) for (float z = home.z - 80f; z <= home.z + 80f; z += 4f)
                {
                    if (!gd.Contains(x - 10f, z - 10f) || !gd.Contains(x + 10f, z + 10f)) continue;
                    float lo = float.MaxValue, hi = float.MinValue; bool nan = false;
                    float deep = 0f; for (float u = -9f; u <= 9f; u += 3f) for (float v = -9f; v <= 9f; v += 3f) { float h = H(x + u, z + v); if (float.IsNaN(h)) nan = true; lo = Mathf.Min(lo, h); hi = Mathf.Max(hi, h); deep = Mathf.Max(deep, h - gd.GroundHeight(x + u, z + v) + gd.WaterDepth(x + u, z + v) * 10f); }
                    if (!nan && hi - lo < 1.5f && deep < 1.2f) spots.Add((hi - lo + deep, new Vector3(x, H(x, z), z))); // level, and the earth under shallow snow (no lake)
                }
            spots.Sort((a, b) => a.d.CompareTo(b.d));
            SwitchSet("grid.foundation", false); FrameSwitchSet(true); SwitchSet("grid.beam", true); yield return Frames(3);
            Check(GridBuild.BeamOn, "grid.beam on (with grid.frame)");
            var colSquares = new[] { new Vector2Int(-5, -4), new Vector2Int(-4, -1), new Vector2Int(4, -1), new Vector2Int(-4, 2), new Vector2Int(-4, 5) };
            GridBuild.Slab A = null; int tried = 0; float best = 0f; Vector3 at = home;
            foreach (var sp in spots)
            {
                if (tried++ >= 40) break;
                var s0 = g.SetSlab(sp.at, 0f, g.bigSlabR); yield return Frames(2); bool all = true;
                foreach (var k in colSquares) if (!s0.Cells.ContainsKey(k) || !g.ColumnOk(s0, k, GridBuild.Piece.ColumnTall, out _, out _, out _)) { all = false; break; }
                if (all) { A = s0; best = sp.d; at = sp.at; break; }
                g.ClearBuilds(); yield return Frames(2);
            }
            Check(A != null, $"seed {seed}: a flat place where the five 2 m columns fit ({tried} of {spots.Count} tried; {best:0.00} = metres up and down over 18 m + the deepest snow there)");
            if (A == null) { Done(); yield break; }
            Note($"the place: ({at.x:0}, {at.z:0}), {(at - home).magnitude:0} m from the start");
            { var st = g.CellWorld(A, new Vector2(0f, 0.5f)); st.y = H(st.x, st.z); pl.Place(st + Vector3.up * 0.2f, 0f); yield return Seconds(1.5f); } // he stands on the slab between rows B and C: every square within reach, under no beam
            GridWall Col(Vector2Int k)
            {
                foreach (var p in new[] { GridBuild.Piece.ColumnTall }) if (g.ColumnOk(A, k, p, out _, out _, out string why)) return g.SetColumn(A, k, p); else Note($"no column at {k}: {why}");
                return null;
            }
            int Top(GridWall c) => c.Level + 2;
            bool Beam(Vector2Int k0, int d, int top, bool want, string what)
            {
                bool ok = g.BeamOk(A, k0, 0, d, top, out string why); if (ok) g.SetBeam(A, k0, 0, d, top);
                Check(ok == want, $"{what}: {(ok ? "set" : "refused: " + why)}"); return ok;
            }
            bool Brace(Vector2Int foot, int top, bool want, string what)
            {
                bool ok = g.BraceOk(A, foot, 0, 1, top, out string why); if (ok) g.SetBrace(A, foot, 0, 1, top);
                Check(ok == want, $"{what}: {(ok ? "set" : "refused: " + why)}"); return ok;
            }
            bool Floor(Vector2Int k, int lv, bool want, string what)
            {
                bool ok = g.FloorOk(A, k, lv, g.BaseY(A, k, lv), out string why); if (ok) ok = g.SetFloor(A, k, lv, g.BaseY(A, k, lv));
                Check(ok == want, $"{what}: {(ok ? "set" : "refused: " + why)}"); return ok;
            }
            Vector2Int V(int x, int y) => new Vector2Int(x, y);

            // row A (y -4): the bare beam, 4 m
            var cA = Col(V(-5, -4)); Check(cA, "row A: a 2 m column"); if (!cA) { Done(); yield break; }
            int kA = Top(cA);
            Beam(V(-5, -4), 1, kA, true, "row A, bare: the first beam on the column (squares 0-1)");
            Beam(V(-3, -4), 1, kA, true, "row A, bare: the second beam (squares 2-3: 4 m)");
            Beam(V(-1, -4), 1, kA, false, "row A, bare: a third beam (squares 4-5) is refused");
            Floor(V(-3, -4), kA, true, "row A: a floor on the beam");
            Floor(V(-3, -3), kA, true, "row A: a floor 1 square beside the beam");
            Floor(V(-3, -2), kA, false, "row A: a floor 2 squares beside the beam is refused");
            // row B (y -1): a bridge, set from both ends; its middle square held by the both-ends square
            var cB1 = Col(V(-4, -1)); var cB2 = Col(V(4, -1)); Check(cB1 && cB2, "row B: two columns 8 m apart");
            if (cB1 && cB2)
            {
                int kB = Top(cB1); Check(Top(cB2) == kB, $"row B: both column tops at one height ({kB}, {Top(cB2)})");
                Beam(V(-4, -1), 1, kB, true, "row B: from the left column, squares -4,-3");
                Beam(V(-2, -1), 1, kB, true, "row B: squares -2,-1");
                Beam(V(0, -1), 1, kB, false, "row B: squares 0,1 from the left alone are refused");
                Beam(V(4, -1), 1, kB, true, "row B: on the right column, squares 4,5");
                Beam(V(3, -1), -1, kB, true, "row B: from the right, squares 3,2");
                Beam(V(1, -1), -1, kB, true, "row B: the middle, squares 1,0: the row is whole, 8 m from column to column");
            }
            // row C (y 2): one brace, 5 m
            var cC = Col(V(-4, 2)); Check(cC, "row C: a 2 m column");
            if (cC)
            {
                int kC = Top(cC);
                Beam(V(-4, 2), -1, kC, true, "row C: a beam on the column, squares -4,-5 (1 square behind)");
                Beam(V(-3, 2), 1, kC, true, "row C: squares -3,-2");
                Beam(V(-1, 2), 1, kC, false, "row C, no brace: squares -1,0 are refused (square 0 is 5 m out)");
                Brace(V(-4, 2), kC, true, "row C: a knee brace from the column to square -3");
                Beam(V(-1, 2), 1, kC, true, "row C, one brace: squares -1,0 (5 m)");
            }
            // row D (y 5): a knee brace 1 square out, 6 m (two braces in a line need 2 m of air under the beam: a 2 m column on level ground gives 1)
            var cD = Col(V(-4, 5)); Check(cD, "row D: a 2 m column");
            if (cD)
            {
                int kD = Top(cD);
                Beam(V(-4, 5), 1, kD, true, "row D: squares -4,-3");
                Beam(V(-2, 5), 1, kD, true, "row D: squares -2,-1");
                Beam(V(0, 5), 1, kD, false, "row D, no brace: squares 0,1 are refused");
                Brace(V(-4, 5), kD - 2, false, "row D: a brace under the knee line, its foot 1 m into the ground, is refused");
                Brace(V(-3, 5), kD, true, "row D: a knee brace with its foot on the ground 1 square out, up to square -2");
                Beam(V(0, 5), 1, kD, true, "row D, the brace 1 square out: squares 0,1 (6 m; the beam counts again from square -2)");
            }
            int beams = 0, braces = 0; foreach (var b in g.BeamsOf(A)) if (b.Brace) braces++; else beams++;
            Note($"set: {beams} beams, {braces} braces, {A.Floors.Count} floors");
            yield return Seconds(4f);
            var mid = g.CellWorld(A, new Vector2(0f, 0f)); mid.y = A.Level0 + 1.6f;
            Shot("beam_1_bare_with_floor.png", g.CellWorld(A, new Vector2(-2f, -9f)) + Vector3.up * 3.2f, g.CellWorld(A, new Vector2(-3.5f, -4f)) + Vector3.up * 1.8f, "row A: a 2 m column, two bare beams (4 m), a floor on the beam and one beside it");
            Shot("beam_2_braces.png", g.CellWorld(A, new Vector2(-1f, 10f)) + Vector3.up * 2.4f, g.CellWorld(A, new Vector2(-2f, 3.5f)) + Vector3.up * 1.4f, "rows C and D from the side: one knee brace (5 m), and two braces in a line (6 m)");
            Shot("beam_3_all.png", mid + new Vector3(9f, 6f, -9f), mid, "the four rows: bare 4 m, the bridge from both ends, one brace, two braces");

            // one look through the crosshair: a beam held, the crosshair on row A's column top
            {
                var pack = I.Inv; if (pack.CountOf(GridBuild.HammerId) == 0) pack.Add(GridBuild.HammerId, GridBuild.HammerId);
                int hs = -1; for (int i = 0; i < pack.Slots.Length; i++) if (!pack.Slots[i].Empty && pack.Slots[i].Id == GridBuild.HammerId) hs = i;
                var cT = cA.Top; var stand = g.CellWorld(A, new Vector2(-8f, -7f)); stand.y = H(stand.x, stand.z);
                pl.Place(stand + Vector3.up * 0.2f, 0f); yield return Seconds(1.5f); I.Select(hs); yield return Frames(4);
                bool inOn = GateInput.On; if (!inOn) { GateInput.Begin(); yield return null; yield return null; } CursorGate.Driven = true; GridBuild.GateLocked = true;
                g.Hold(GridBuild.Piece.Beam); yield return GateInput.LookAt(cam, cT - Vector3.up * 0.15f, 1f, 240); yield return Seconds(0.6f);
                Check(g.HammerInHand && g.GhostBeam, $"the crosshair on row A's column, a beam held: a ghost is drawn ({(g.AimOk ? "green" : "red: " + g.AimWhy)}, at {g.AimK})");
                Shot("beam_4_ghost.png", cam.Cam.transform.position, cam.Cam.transform.position + cam.Cam.transform.forward * 5f, $"his view, a beam in the hammer, the crosshair on a column: the ghost ({(g.AimOk ? "green" : "red: " + g.AimWhy)})");
                g.Hold(GridBuild.Piece.Brace); yield return GateInput.LookAt(cam, g.CellWorld(A, new Vector2(-4f, -4f)) + Vector3.up * (g.BaseY(A, V(-4, -4), kA) - g.CellWorld(A, V(-4, -4)).y - 0.1f), 1f, 240); yield return Seconds(0.6f);
                Check(g.GhostBeam, $"the crosshair on row A's beam, a brace held: a ghost is drawn ({(g.AimOk ? "green" : "red: " + g.AimWhy)}, foot at {g.AimK})");
                g.Hold(GridBuild.Piece.Wall); CursorGate.Driven = false; GridBuild.GateLocked = false; if (!inOn) GateInput.End(); yield return Frames(3);
            }

            // the save: kinds 6 and 7, loaded again with grid.beam on, then with it off
            int walls0 = A.Walls.Count, floors0 = A.Floors.Count, all0 = beams + braces;
            var sv = g.Capture(Vector3.zero); int k6 = 0, k7 = 0;
            for (int q = 3; q + 8 < sv.Length;) { int n = Mathf.RoundToInt(sv[q + 7]); q += 8; for (int i = 0; i < n; i++, q += 10) { int kd = Mathf.RoundToInt(sv[q]); if (kd == 6) k6++; if (kd == 7) k7++; } }
            Check(k6 == beams && k7 == braces, $"the save: {k6} pieces of kind 6 (beams {beams}), {k7} of kind 7 (braces {braces})");
            int Load(bool beamOn, string what)
            {
                SwitchSet("grid.beam", beamOn); g.ClearBuilds(); int made = g.Restore(sv, Vector3.zero, out string why);
                A = g.Slabs.Count > 0 ? g.Slabs[0] : null; int bb = A == null ? 0 : g.BeamsOf(A).Count;
                Check(made == 1 && A != null && A.Walls.Count == walls0 && A.Floors.Count == floors0 && bb == all0, $"{what}: {made} build, {A?.Walls.Count} of {walls0} columns, {A?.Floors.Count} of {floors0} floors, {bb} of {all0} beams and braces {why}");
                return bb;
            }
            Load(true, "loaded with grid.beam on"); yield return Seconds(1f);
            Load(false, "loaded with grid.beam off (no crash, nothing lost)"); yield return Seconds(1f);
            Check(!GridBuild.BeamOn, "grid.beam off: the hammer offers no beam"); SwitchSet("grid.beam", true); yield return Seconds(1f);
            Check(g.BeamsOf(A).Count == all0, $"a second after the loads, every beam and brace still holds ({g.BeamsOf(A).Count} of {all0})");

            // step 2: a column broken under row A, the right column broken under row B
            GridWall At(Vector2Int k) { foreach (var w in A.Walls) if (w && w.K == k && w.Blocking) return w; return null; }
            int f0 = A.Floors.Count, fell0 = g.BeamsFallen; var rA = At(V(-5, -4)); var rB = At(V(4, -1));
            Check(rA && rB, "after the load: row A's column and row B's right column are found");
            if (rA && rB)
            {
                Check(g.CanTake(rB, out string whyT), $"row B's right column may be taken by hand ({(whyT == "" ? "nothing hangs on it but beams" : whyT)})");
                rA.Damage(99999f); yield return Seconds(3f);
                int afterA = g.BeamsFallen - fell0; int fl = 0; foreach (var f in A.Floors) if (f && f.Standing) fl++;
                Check(afterA == 2, $"row A's column broken: its 2 beams fall ({afterA} fell)");
                Check(fl == f0 - 2, $"row A's column broken: the 2 floors on and beside its beam fall ({f0 - fl} fell)");
                rB.Damage(99999f); yield return Seconds(3f);
                int afterB = g.BeamsFallen - fell0 - afterA;
                Check(afterB == 3, $"row B's right column broken: the 3 beams its side held fall (squares 5-0), the left 2 stay ({afterB} fell)");
                int left = 0; foreach (var b in g.BeamsOf(A)) if (!b.Brace) left++;
                Note($"after the breaks: {left} beams stand, {g.BeamsFallen} fell in all");
                yield return Seconds(1.5f);
                Shot("beam_5_after_breaks.png", mid + new Vector3(9f, 6f, -9f), mid, "after the breaks: row A's beams and floors down, row B's right half down, the left half standing");
            }
            // BEAM-1, home's walk faults 2 to 9, from his side where the hand does it: row F (y -6), a bridge of two columns 8 m apart set from both ends
            {
                var pack = I.Inv; if (pack.CountOf(GridBuild.HammerId) == 0) pack.Add(GridBuild.HammerId, GridBuild.HammerId);
                int hs = -1; for (int i = 0; i < pack.Slots.Length; i++) if (!pack.Slots[i].Empty && pack.Slots[i].Id == GridBuild.HammerId) hs = i;
                var stand = g.CellWorld(A, new Vector2(0f, -3.5f)); stand.y = H(stand.x, stand.z); pl.Place(stand + Vector3.up * 0.2f, 0f); yield return Seconds(1.5f);
                if (!g.HammerInHand) I.Select(hs); yield return Frames(6);
                { var wr = Object.FindAnyObjectByType<GE.Survival.FireScene.WoodFireRig>(); var me = pl.transform.position; var back = -pl.transform.forward; var side = Vector3.Cross(Vector3.up, back) * 0.6f;
                  for (int i = g.NearCount("log"); wr != null && i < 6; i++) { var lat = me + back * (1.6f + 0.35f * i); lat.y = H(lat.x, lat.z) + 0.15f; var lp = wr.W.MakeOf("log", 18f, 1.2f, 0f, lat - side, lat + side); if (!wr.W.Pieces.Contains(lp)) wr.W.Pieces.Add(lp); wr.PlaceAt(lp, lat, side.normalized); }
                  g.NearForget(); yield return Frames(2); Check(g.NearCount("log") >= 6, $"row F: logs laid near him, as home's walk does ({g.NearCount("log")})"); }
                Check(g.HammerInHand, $"row F: the hammer in his hand (slot {hs})");
                bool inOn = GateInput.On; if (!inOn) { GateInput.Begin(); yield return null; yield return null; } CursorGate.Driven = true; GridBuild.GateLocked = true;
                Vector3 Top3(Vector2Int k, int lv) { var p = g.CellWorld(A, k); p.y = g.BaseY(A, k, lv) - 0.05f; return p; }
                GridBeam BeamOn(Vector2Int k, int axis) { foreach (var b in g.BeamsOf(A)) if (!b.Brace && b.A == axis && (b.K0 == k || b.K1 == k)) return b; return null; }
                var cF1 = Col(V(-4, -6)); var cF2 = Col(V(4, -6)); Check(cF1 && cF2, "row F: two columns 8 m apart");
                if (cF1 && cF2)
                {
                    int kF = Top(cF1);
                    Beam(V(-4, -6), 1, kF, true, "row F: from the left column, squares -4,-3");
                    Beam(V(-2, -6), 1, kF, true, "row F: squares -2,-1");
                    Beam(V(4, -6), -1, kF, true, "row F: from the right column, squares 4,3");
                    Beam(V(2, -6), -1, kF, true, "row F: squares 2,1: 1 m stays open (home's stuck bridge)");
                    // 2+3: the 1 m beam, through the crosshair
                    g.Hold(GridBuild.Piece.Beam); yield return Frames(2);
                    Check(g.BeamTurns == 0, $"fault 7: a beam in the hand: R starts at 0 ({g.BeamTurns})");
                    { var aimP = g.CellWorld(A, new Vector2(-0.8f, -6f)); aimP.y = A.Level0 + kF * 0.5f - 0.12f; // as home aims: just past the end square's middle, 12 cm under the top
                      yield return GateInput.LookAt(cam, aimP, 0.4f, 600); yield return Seconds(0.3f); yield return GateInput.LookAt(cam, aimP, 0.4f, 600); yield return Seconds(0.3f); for (int w8 = 0; w8 < 30 && !g.AimOk; w8++) yield return null; 
                      { var ct = cam.Cam.transform; var hits = Physics.RaycastAll(new Ray(ct.position, ct.forward), 12f, ~0, QueryTriggerInteraction.Ignore); System.Array.Sort(hits, (x, y) => x.distance.CompareTo(y.distance));
                        Note($"row F aim: camera {ct.position}, forward {ct.forward}, target {aimP} ({Vector3.Angle(ct.forward, aimP - ct.position):0.0} deg off), player {pl.transform.position}; hits: {string.Join("; ", System.Array.ConvertAll(hits, x => $"{x.collider.name} {x.distance:0.00} m"))}"); } }
                    Check(g.AimOk && g.AimBeamLen == 1 && g.AimK == V(0, -6), $"fault 2+3: the crosshair on the open square's near end: a green ghost 1 m long ({(g.AimOk ? "green" : "red: " + g.AimWhy)}, {g.AimBeamLen} m, at {g.AimK})");
                    Check(!g.BuildLine.Contains("R: turn"), $"walk 2 fault 2: aimed at a beam's end R does nothing, so no 'R: turn' ('{g.BuildLine}')");
                    GridBuild.GateLeft = true; yield return Frames(4);
                    var shortB = BeamOn(V(0, -6), 0);
                    Check(shortB && shortB.Len == 1 && shortB.RowId == "beam_1m", $"fault 2+3: left mouse lays a 1 m beam ({(shortB ? $"{shortB.Len} m, row {shortB.RowId}" : "none")}; {g.LastLine})");
                    // 4: a beam at a right angle on the left column top
                    Check(g.BeamOk(A, V(-4, -6), 1, 1, kF, out string whyX), $"fault 4: a beam at a right angle on the same column top may be laid ({(whyX == "" ? "yes" : whyX)})");
                    g.SetBeam(A, V(-4, -6), 1, 1, kF);
                    var sv2 = g.Capture(Vector3.zero); int n0 = g.BeamsOf(A).Count; SwitchSet("grid.beam", true); g.ClearBuilds(); g.Restore(sv2, Vector3.zero, out _); A = g.Slabs.Count > 0 ? g.Slabs[0] : null;
                    yield return Seconds(1f);
                    var back1 = A != null ? BeamOn(V(0, -6), 0) : null;
                    Check(A != null && g.BeamsOf(A).Count == n0 && BeamOn(V(-4, -6), 0) && BeamOn(V(-4, -6), 1), $"fault 4: save and load keep both beams on the one square ({(A != null ? g.BeamsOf(A).Count : 0)} of {n0})");
                    Check(back1 && back1.Len == 1, $"fault 2+3: the 1 m beam loads 1 m long ({(back1 ? back1.Len : 0)} m)");
                    if (A != null)
                    {
                        var cross = BeamOn(V(-4, -6), 1);
                        if (cross) { yield return GateInput.LookAt(cam, cross.transform.position, 1f, 240); yield return Seconds(0.4f); }
                        int tb0 = g.TakenBack; GridBuild.GateRight = true; yield return Frames(4);
                        Check(cross == null && BeamOn(V(-4, -6), 0) != null || (cross != null && !cross && BeamOn(V(-4, -6), 0)), $"fault 4: the right-angle beam taken by hand, the row's beam on that square stands ({g.LastLine})");
                        var sb = BeamOn(V(0, -6), 0);
                        if (sb) { yield return GateInput.LookAt(cam, sb.transform.position, 1f, 240); yield return Seconds(0.4f); }
                        bool sbStood = sb; int sbCost = sb ? GridBuild.PieceRow(sb.RowId).Whole("cost") : -1; // remembered before the take: it stood, and what its row costs
                        tb0 = g.TakenBack; GridBuild.GateRight = true; yield return Frames(4);
                        Check(sbStood && !sb && sbCost == 1 && g.TakenBack - tb0 == sbCost, $"fault 2+3: the 1 m beam taken down gives its own 1 log back, not 2 (cost {sbCost}, back {g.TakenBack - tb0})");
                        // 8: the column that carries beams: warned first, taken on the second take; his take gives the logs back
                        GridWall cw = null; foreach (var w in A.Walls) if (w && w.Blocking && w.K == V(4, -6)) cw = w;
                        if (cw) { var cp = g.CellWorld(A, V(4, -6)); cp.y = A.Level0 + Top(cw) * 0.25f; yield return GateInput.LookAt(cam, cp, 0.4f, 600); yield return Seconds(0.3f); yield return GateInput.LookAt(cam, cp, 0.4f, 600); yield return Seconds(0.3f); } // its middle, as home aims
                        bool cwStood = cw; int paid8 = cw ? (GridBuild.PieceRow(cw.RowId) != null ? GridBuild.PieceRow(cw.RowId).Whole("cost") : -99) : -99; // the column and the beams it carries, as their rows cost
                        foreach (var fb in Object.FindObjectsByType<GridBeam>(FindObjectsSortMode.None)) if (fb && fb.S == A && !fb.Brace && (fb.K0.y == -6 && fb.A == 0 && Mathf.Min(fb.K0.x, fb.K1.x) >= 1)) paid8 += GridBuild.PieceRow(fb.RowId).Whole("cost");
                        int ref0 = g.Refused, fell8 = g.BeamsFallen; tb0 = g.TakenBack; GridBuild.GateRight = true; yield return Frames(4);
                        Check(cw && g.Refused == ref0 + 1 && g.LastLine.Contains("carries"), $"fault 8: the first take of a column with beams on it warns ('{g.LastLine}')");
                        GridBuild.GateRight = true; yield return Seconds(1f);
                        Check(cwStood && !cw && g.BeamsFallen - fell8 == 2 && g.TakenBack - tb0 == paid8, $"fault 8: the second take drops its 2 beams and lays their logs and the column's down, never more than they cost ({g.BeamsFallen - fell8} fell, {g.TakenBack - tb0} logs back of {paid8} paid)");
                    }
                    g.Hold(GridBuild.Piece.Brace); yield return Frames(2); g.BeamTurn(); g.BeamTurn(); g.Hold(GridBuild.Piece.Beam); yield return Frames(2);
                    Check(g.BeamTurns == 0, $"fault 7: R, R on a brace, then a beam: R is 0 again ({g.BeamTurns})");
                    Check(!g.FloorOk(A, V(0, 7), kF, g.BaseY(A, V(0, 7), kF), out string whyF) && whyF.Contains("beam") && whyF.Length <= 60, $"fault 9: the floor refusal names beams and is short ('{whyF}')");
                }
                // walk 2, fault 1: a row goes on past a 1 m beam; row G (y -2): column, a beam behind it, 2 m, 1 m, then the aim at the 1 m's far half
                var cG = Col(V(-3, -2)); Check(cG, "row G: a column at (-3,-2)");
                if (cG)
                {
                    int kG = Top(cG); float yG = A.Level0 + kG * 0.5f - 0.12f;
                    IEnumerator Aim(Vector3 p) { yield return GateInput.LookAt(cam, p, 0.4f, 600); yield return Seconds(0.3f); yield return GateInput.LookAt(cam, p, 0.4f, 600); yield return Seconds(0.3f); }
                    g.Hold(GridBuild.Piece.Beam); yield return Frames(2);
                    { var cp = g.CellWorld(A, V(-3, -2)); cp.y = A.Level0 + kG * 0.25f; yield return Aim(cp); }
                    Check(g.BuildLine.Contains("R: turn"), $"walk 2 fault 2: a beam aimed at a column, where R picks the way: 'R: turn' shows ('{g.BuildLine}')");
                    g.Hold(GridBuild.Piece.Floor); yield return Frames(3);
                    Check(!g.AimOk && g.AimWhy.Contains("beam"), $"walk 2 fault 3: a floor aimed at a column's side: the hint names beams ('{g.AimWhy}')");
                    Beam(V(-3, -2), -1, kG, true, "row G: a beam behind the column, squares -3,-4");
                    Beam(V(-2, -2), 1, kG, true, "row G: the row forward, squares -2,-1");
                    bool okS = g.BeamOk(A, V(0, -2), 0, 1, kG, out string whyS, 1); if (okS) g.SetBeam(A, V(0, -2), 0, 1, kG, 1);
                    Check(okS, $"row G: a 1 m beam on square 0, the 4th counted from the column ({(okS ? "set" : whyS)})");
                    g.Hold(GridBuild.Piece.Beam); yield return Frames(2);
                    { var p = g.CellWorld(A, new Vector2(0.3f, -2f)); p.y = yG; yield return Aim(p); }
                    Check(g.AimK == V(1, -2) && !g.AimWhy.Contains("lies there"), $"walk 2 fault 1: the 1 m beam's far half aims on past it, at square 1; the count refuses with no brace ({(g.AimOk ? "green" : g.AimWhy)}, at {g.AimK})");
                    { var p = g.CellWorld(A, new Vector2(-0.3f, -2f)); p.y = yG; yield return Aim(p); }
                    Check(g.AimK == V(-1, -2), $"walk 2 fault 1: its near half aims back into the row ({(g.AimOk ? "green" : g.AimWhy)}, at {g.AimK})");
                    Brace(V(-2, -2), kG, true, "row G: a brace under square -1");
                    g.Hold(GridBuild.Piece.Beam); yield return Frames(2);
                    { var p = g.CellWorld(A, new Vector2(0.3f, -2f)); p.y = yG; yield return Aim(p); for (int w8 = 0; w8 < 30 && !g.AimOk; w8++) yield return null; }
                    Check(g.AimOk && g.AimK == V(1, -2), $"walk 2 fault 1: with the brace the beam past the 1 m is green ({(g.AimOk ? "green" : g.AimWhy)}, at {g.AimK}, {g.AimBeamLen} m)");
                    GridBuild.GateLeft = true; yield return Frames(4);
                    Check(BeamOn(V(1, -2), 0), $"walk 2 fault 1: left mouse lays it: the row goes on past the 1 m beam ({g.LastLine})");
                }
                // floor beside a bare beam (home's yes 2 Jan), through the crosshair: row H (y -4, x 1..4): a short column's beam low, a tall column's beams over it
                var hLo = Col(V(1, -4)); GridWall hHi = null; int kH = 0; int wl = 0; string whyW = "";
                if (hLo && g.WallOk(A, V(4, -4), out wl, out whyW)) { for (int i = 0; i < 4 && (hHi == null || kH < Top(hLo) + 2); i++) { hHi = g.SetWall(A, V(4, -4), wl); kH = hHi ? hHi.Level + 2 : 0; wl = kH; } } else Note($"no wall at (4,-4): {(hLo ? whyW : "no column")}");
                Check(hLo && hHi && kH >= Top(hLo) + 2, $"row H: a column at (1,-4) and wall pieces stacked at (4,-4), their top higher by 1 m or more (k{(hLo ? Top(hLo) : 0)}, k{kH})");
                if (hLo && hHi && kH >= Top(hLo) + 2)
                {
                    int kL = Top(hLo); float yL = g.BaseY(A, V(2, -5), kL), yH = g.BaseY(A, V(2, -5), kH);
                    Beam(V(1, -4), 1, kL, true, $"row H: the low beam, squares 1,2, top k{kL}");
                    IEnumerator Stand(Vector2 at, float up = 0f) { var p = g.CellWorld(A, at); p.y = (up > 0f ? up : H(p.x, p.z)) + 0.2f; pl.Place(p, 0f); yield return Seconds(1.2f); }
                    IEnumerator Look(Vector2 sq, float y) { var p = g.CellWorld(A, sq); p.y = y; yield return GateInput.LookAt(cam, p, 0.4f, 600); yield return Seconds(0.3f); yield return GateInput.LookAt(cam, p, 0.4f, 600); yield return Seconds(0.3f); }
                    string Said() => $"{(g.AimOk ? "green" : "'" + g.AimWhy + "'")}, at {g.AimK} k{g.AimLevel}";
                    g.Hold(GridBuild.Piece.Floor); yield return Frames(2);
                    yield return Stand(new Vector2(2f, -6.5f)); yield return Look(new Vector2(2f, -5f), yL);
                    Check(g.AimOk && g.AimK == V(2, -5) && g.AimLevel == kL, $"floor beside: a bare beam, from the ground 1.5 m off, the south side: green on the square beside ({Said()})");
                    yield return Stand(new Vector2(-2f, -5f)); yield return Look(new Vector2(2f, -5f), yL);
                    Check(g.AimOk && g.AimK == V(2, -5), $"floor beside: the same square from 4 m ({Said()})");
                    yield return Stand(new Vector2(4.5f, -3f)); yield return Look(new Vector2(2f, -3f), yL);
                    Check(g.AimOk && g.AimK == V(2, -3), $"floor beside: the north side, from the ground 2.5 m off ({Said()})");
                    yield return Stand(new Vector2(1f, -7f)); yield return Look(new Vector2(1f, -7f) + new Vector2(0.3f, 0.2f), H(g.CellWorld(A, new Vector2(1.3f, -6.8f)).x, g.CellWorld(A, new Vector2(1.3f, -6.8f)).z));
                    Check(!g.AimOk && g.AimWhy.Contains("beam"), $"floor beside: a look at the snow 2 squares and more from any beam gives no square ({Said()})");
                    // the steep look, one level: standing close, aimed at the snow right under a square beside the beam
                    int off1 = 0, all1 = 0; var offs1 = new List<string>();
                    foreach (var st in new[] { new Vector2(1.5f, -6.3f), new Vector2(2.6f, -6.8f), new Vector2(1.4f, -1.7f), new Vector2(2.5f, -1.2f) })
                    {
                        yield return Stand(st);
                        foreach (var sq in st.y < -4f ? new[] { V(1, -5), V(2, -5) } : new[] { V(1, -3), V(2, -3) })
                        {
                            var gp = g.CellWorld(A, sq); yield return Look(sq, H(gp.x, gp.z)); all1++;
                            if (!g.AimOk || g.AimK != sq) { off1++; offs1.Add($"{sq}->{(g.AimOk ? g.AimK.ToString() : "'" + g.AimWhy + "'")}"); }
                        }
                    }
                    Note($"floor beside, the steep look at the snow under the square, one level: {off1} of {all1} one square off or none ({string.Join(", ", offs1)})");
                    Check(all1 > 0, $"floor beside: the steep look, one level, read ({off1} of {all1} off)");
                    yield return Stand(new Vector2(2f, -6.5f)); yield return Look(new Vector2(2f, -5f), yL); GridBuild.GateLeft = true; yield return Frames(4);
                    var fS = g.FloorAt(A, V(2, -5), kL); Check(fS, $"floor beside: left mouse lays it ({g.LastLine})");
                    Check(!g.FloorOk(A, V(2, -6), kL, yL, out string whyM) && whyM.Length > 0, $"floor beside: one square further out is still refused, as the 4 m room's middle ('{whyM}')");
                    if (fS) { yield return Stand(new Vector2(2f, -5f), fS.TopY); yield return Look(new Vector2(1f, -3f), yL); }
                    Check(g.AimOk && g.AimK == V(1, -3), $"floor beside: standing at beam height (on that floor), the far side across the beam ({Said()})");
                    // two levels: the tall column's beams over the low one
                    Beam(V(4, -4), -1, kH, true, $"row H: the high beam, squares 4,3, top k{kH}"); Beam(V(2, -4), -1, kH, true, "row H: the high beam, squares 2,1, over the low one");
                    yield return Stand(new Vector2(3f, -7f)); yield return Look(new Vector2(3f, -5f), yH);
                    Check(g.AimOk && g.AimK == V(3, -5) && g.AimLevel == kH, $"floor beside: two levels over each other, the nearer crossing wins: the high beam's level ({Said()})");
                    yield return Look(new Vector2(1f, -5f), yL);
                    Check(g.AimK == V(1, -5) && g.AimLevel == kL, $"floor beside: two levels, aimed at the low level's square: the low beam's level ({Said()})");
                    // the steep look: at the snow right under the square beside; how often the square is one off
                    int off = 0, all = 0; var offs = new List<string>();
                    foreach (var st in new[] { new Vector2(3.5f, -6.2f), new Vector2(2.5f, -6.8f), new Vector2(4f, -7.5f) })
                    {
                        yield return Stand(st);
                        foreach (var sq in new[] { V(2, -3), V(3, -3), V(4, -3), V(3, -5), V(4, -5) })
                        {
                            if (g.FloorAt(A, sq, kL) || g.FloorAt(A, sq, kH)) continue;
                            var gp = g.CellWorld(A, sq); yield return Look(sq, H(gp.x, gp.z)); all++;
                            if (g.AimK != sq) { off++; offs.Add($"{sq}->{g.AimK}"); }
                        }
                    }
                    Note($"floor beside, the steep look at the snow under the square, two levels: {off} of {all} one square off or none ({string.Join(", ", offs)})");
                    Check(all > 0, $"floor beside: the steep look read ({off} of {all} off)");
                    // BEAM-WALK-3, row I: right mouse through the crosshair on floors that lie on the high beam (squares 3 and 4 of y -4, top k{kH}; he stands on 4):
                    // he gets what he sees: the floor's top or its edge, the floor; the beam's underside or side, the beam
                    float yT = g.BaseY(A, V(3, -4), kH); var bI = BeamOn(V(4, -4), 0);
                    bool fI = g.FloorOk(A, V(4, -4), kH, g.BaseY(A, V(4, -4), kH), out string whyI2) && g.SetFloor(A, V(4, -4), kH, g.BaseY(A, V(4, -4), kH)); // his footing: the beam's other floor
                    IEnumerator FloorI() { if (!g.FloorAt(A, V(3, -4), kH)) { g.FloorOk(A, V(3, -4), kH, yT, out _); g.SetFloor(A, V(3, -4), kH, yT); } yield return Frames(3); }
                    IEnumerator Take(string what, Vector2 sq, float y, bool wantFloor)
                    {
                        yield return FloorI(); if (!BeamOn(V(4, -4), 0)) { Beam(V(4, -4), -1, kH, true, "row I: the high beam laid again"); yield return Frames(3); }
                        var fl = g.FloorAt(A, V(3, -4), kH); var bm = BeamOn(V(4, -4), 0); yield return Look(sq, y);
                        GridBuild.GateRight = true; yield return Frames(4); yield return Seconds(0.3f);
                        bool floorGone = !fl, beamGone = !bm;
                        Check(wantFloor ? floorGone && !beamGone : beamGone || (!floorGone && g.LastLine.Contains("beam")), $"row I, {what}: right mouse takes the {(wantFloor ? "floor" : "beam")} (floor {(floorGone ? "taken" : "stands")}, beam {(beamGone ? "taken" : "stands")}; '{g.LastLine}')");
                        if (!wantFloor) Check(!floorGone || beamGone, $"row I, {what}: the floor is not what came down ({(floorGone ? "floor taken" : "floor stands")})");
                    }
                    Check(bI && fI, $"row I: the high beam there and a floor laid on it at (4,-4) k{kH} ({(fI ? "yes" : whyI2)})");
                    if (bI && fI)
                    {
                        yield return FloorI(); { var pI = g.CellWorld(A, new Vector2(4f, -4f)); pI.y = yT + 0.1f; pl.Teleport(pI, 0f); yield return Seconds(1.2f); } // Place() snaps to the earth, so he is put on the floor and lands there
                        Check(pl.transform.position.y > yT - 0.1f, $"row I: he stands on the floor at (4,-4) (feet {pl.transform.position.y:0.00}, floor top {yT:0.00})");
                        yield return Take("standing on the next floor, the middle of a floor on the beam, from above", new Vector2(3f, -4f), yT, true);
                        yield return Take("standing on the next floor, the floor's edge beside the beam, from above", new Vector2(3f, -3.62f), yT, true);
                        yield return Take("standing on the next floor, the floor's far end on the beam, from above", new Vector2(2.6f, -4f), yT, true);
                        yield return Stand(new Vector2(3f, -6.5f));
                        yield return Take("beside it on the snow, the floor's underside beside the beam, from below", new Vector2(3f, -4.38f), yT - 0.08f, true);
                        yield return Take("beside it on the snow, the beam's underside under the floor, from below", new Vector2(3f, -4f), yT - 0.20f, false); // the beam spans yT-0.22..yT: a point 2 cm inside, the underside is what the ray meets
                        yield return Take("beside it on the snow, the beam's side under the floor", new Vector2(3f, -4.12f), yT - 0.16f, false);
                    }
                }
                g.Hold(GridBuild.Piece.Wall); CursorGate.Driven = false; GridBuild.GateLocked = false; if (!inOn) GateInput.End(); yield return Frames(3);
            }
            File.WriteAllLines(Path.Combine(dir, "stills.txt"), notes); Done();
        }
    }
}
