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
            File.WriteAllLines(Path.Combine(dir, "stills.txt"), notes); Done();
        }
    }
}
