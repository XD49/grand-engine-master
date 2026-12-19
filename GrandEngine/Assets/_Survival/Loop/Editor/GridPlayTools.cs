using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.Dig2;
using GE.Survival.Fire;
using GE.Survival.Loop.BuildPlay;
using GE.Survival.Loop.Grid;
using GE.Survival.Loop.GunPlay;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Loop.EditorTools
{
    // GRID-1: Survival_GridPlay = the gun pad (BuildPlay + LoopGun, the rushers) + the build grid (GridBuild).
    //   GridPlayGate (windowed, the real cursor lock): the slab and its grid, dig levelling turns a cell valid, the wall
    //   (ghost, place, the cost), bodies and the wind blocked, the rush gnaws through (lean, cracks, the gap, the sounds), the
    //   ammo box (fill, refill, empty), the big slab, a fire on a slab against one beside it, take back, the frame time.
    public static partial class LoopTools
    {
        public const string GridPlayScenePath = Root + "/Loop/Grid/Scenes/Survival_GridPlay.unity";
        public static void MakeGridPlay() => MakePad(GridPlayScenePath, true, true);
        [MenuItem("Survival/Loop/Open Survival_GridPlay")]
        public static void OpenGridPlay() { MakeGridPlay(); EditorSceneManager.OpenScene(GridPlayScenePath); }

        public static void GridPlayGate()
        {
            running = true; errors = 0; firstError = ""; fails.Clear();
            Application.logMessageReceived += OnLog;
            MakeGridPlay(); EditorSceneManager.OpenScene(GridPlayScenePath);
            jobs.Clear(); jobs.Push(GridPlayRun()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }

        static IEnumerator GridPlayRun()
        {
            float t = Time.time; LoopGun gun = null; GridBuild g = null; BuildPlayRules bp = null;
            while ((W == null || !W.Ready || I == null || I.Inv == null || (bp = Object.FindAnyObjectByType<BuildPlayRules>()) == null || bp.Relaid < 3 || (gun = Object.FindAnyObjectByType<LoopGun>()) == null || !gun.Ready || (g = Object.FindAnyObjectByType<GridBuild>()) == null) && Time.time - t < 60f) yield return null;
            if (g == null || gun == null) { Check(false, "the grid pad did not come up"); Done(); yield break; }
            var o = O; var cam = o.Valley.Camera; var pl = o.Valley.Player; var rig = W; var inv = I; var dig = o.Dig;
            gun.SetRush(false);
            Time.captureFramerate = 30;
            yield return Seconds(2f);
            GateInput.Begin(); yield return null; yield return null;
            yield return GateInput.Click(); yield return null;
            Vector3 On(float x, float z) => new Vector3(x, o.Valley.Ground.SurfaceHeight(x, z), z);
            float Gd(Vector3 p) => dig.Fine != null ? dig.Fine.SurfaceHeight(p.x, p.z) : o.Valley.Ground.SurfaceHeight(p.x, p.z);
            // ===== 0. GRID-1b: the scene itself gives the stuff (nothing from the gate) =====
            Check(inv.Inv.CountOf("cobble") >= 12 && inv.Inv.CountOf("stick") >= 60 && gun.Mags >= gun.magsMax && g.LooseStonesLaid >= 6 && g.LooseSticksLaid >= 20,
                $"0: the playground starts with {inv.Inv.CountOf("cobble")} stones and {inv.Inv.CountOf("stick")} sticks in the pack, {gun.Mags}/{gun.magsMax} magazines, {gun.Shells}/{gun.shellsMax} shells; {g.LooseStonesLaid} loose stones and {g.LooseSticksLaid} loose sticks beside the start");
            Check(RigHint().Contains("B: build"), $"0: the hint line names B: '{RigHint()}'");
            {
                var st = g.Loose.FirstOrDefault(x => x); int c0 = inv.Inv.CountOf("cobble");
                if (st) { pl.Place(st.transform.position + new Vector3(-1.2f, 0.2f, 0f), 90f); yield return Frames(6); yield return GateInput.LookAt(cam, st.transform.position, 1.5f); yield return Frames(3); Debug.Log($"LOOPC GRID F aim: '{inv.AimNote()}' stone at {st.transform.position} me {pl.transform.position} lock {Cursor.lockState}"); yield return GateInput.Tap(Key.F); yield return Frames(4); }
                Check(inv.Inv.CountOf("cobble") == c0 + 1, $"0: F on a loose stone beside the start takes it: {c0} -> {inv.Inv.CountOf("cobble")} stones");
                Shot("grid1b_0_start_piles", g.LooseAt + new Vector3(-2.5f, 2.2f, -2.5f), g.LooseAt + new Vector3(0.8f, 0f, 0f), "GRID-1b: loose stones and sticks beside the start");
            }
            int stones0 = inv.Inv.CountOf("cobble"), sticks0 = inv.Inv.CountOf("stick");

            // ===== 1. the slab: B, aim, left mouse: a grid of 1 m cells round it =====
            var site = On(-12f, -12f);
            pl.Place(site + new Vector3(0f, 0.2f, -3.5f), 0f); yield return Frames(6);
            GridBuild.GateB = true; yield return Frames(3);
            Check(g.Holding == GridBuild.Piece.Slab, $"1: B with no slab yet holds the STONE SLAB ('{g.LastLine}')");
            Check(RigHint().Contains("B next piece") && RigHint().Contains("left mouse: set") && RigHint().Contains("right mouse: take back") && !RigHint().Contains("fire"), $"1: the hint line in build mode: '{RigHint()}'");
            yield return GateInput.LookAt(cam, site, 1.5f); yield return Frames(4);
            GridBuild.GateLeft = true; yield return Frames(4);
            var slab = g.Slabs.FirstOrDefault();
            Check(slab != null && slab.Cells.Count >= 45 && Mathf.Abs(slab.R - 4f) < 0.01f && inv.Inv.CountOf("cobble") == stones0 - g.slabStones,
                $"1: the slab is set: {slab?.Cells.Count} cells of 1 m within 4 m ({slab?.ValidN} flat), {stones0} -> {inv.Inv.CountOf("cobble")} stones; '{g.LastLine}'");
            if (slab == null) { Done(); yield break; }
            Check(LoopGun.Has("stone_drop_snow") && LoopGun.Has("stone_clack"), "1: heard: stone_drop_snow + stone_clack (real clips)");
            g.Hold(GridBuild.Piece.Wall); yield return GateInput.LookAt(cam, g.CellWorld(slab, new Vector2(1.5f, 1f)), 1.5f); yield return Frames(6);
            Shot("grid1_1_slab_cells", slab.At + new Vector3(0f, 6f, -6f), slab.At, "GRID-1: the slab and its valid cells drawn faintly while a piece is held, the wall ghost on an edge");

            // ===== 2. not flat: a cell raised is not valid; dig levelling makes it valid =====
            var key = new Vector2Int(2, -2); var cw = g.CellWorld(slab, key); cw.y = Gd(cw);
            for (int i = 0; i < 12 && slab.Cells[key].Spread < 0.3f; i++) { dig.Do(dig.OpHere(Dig2Tool.Pick, cw + Quaternion.Euler(0f, slab.Yaw, 0f) * new Vector3(0.3f, 0f, 0.2f), Vector2.right)); g.Read(slab); yield return null; } // a pick hole: the ground uneven (and soil to level with)
            float spreadUp = slab.Cells[key].Spread; bool badUp = !slab.Cells[key].Valid;
            float lowY = float.MaxValue; foreach (var of in new[] { new Vector2(-0.5f, -0.5f), new Vector2(0.5f, -0.5f), new Vector2(-0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero }) lowY = Mathf.Min(lowY, Gd(g.CellWorld(slab, key + of))); // level down to the hole's floor: it cuts, it needs no soil
            for (int i = 0; i < 40 && !slab.Cells[key].Valid; i++) { foreach (var off in new[] { Vector3.zero, new Vector3(0.35f, 0f, 0.35f), new Vector3(-0.35f, 0f, 0.35f), new Vector3(0.35f, 0f, -0.35f), new Vector3(-0.35f, 0f, -0.35f), new Vector3(0.5f, 0f, 0.5f), new Vector3(-0.5f, 0f, 0.5f), new Vector3(0.5f, 0f, -0.5f), new Vector3(-0.5f, 0f, -0.5f), new Vector3(0.6f, 0f, 0f), new Vector3(-0.6f, 0f, 0f), new Vector3(0f, 0f, 0.6f), new Vector3(0f, 0f, -0.6f) }) dig.Do(dig.OpHere(Dig2Tool.Level, cw + Quaternion.Euler(0f, slab.Yaw, 0f) * off, Vector2.right, lowY)); g.Read(slab); yield return null; }
            Check(badUp && slab.Cells[key].Valid, $"2: a dug cell is not valid (spread {spreadUp:0.00} m, over {g.flatSpreadM:0.00}); dig levelling makes it valid (spread {slab.Cells[key].Spread:0.00} m)");
            { var sb = new System.Text.StringBuilder(); foreach (var of in new[] { new Vector2(-0.48f, -0.48f), new Vector2(0.48f, -0.48f), new Vector2(-0.48f, 0.48f), new Vector2(0.48f, 0.48f), Vector2.zero }) { var q = g.CellWorld(slab, key + of); sb.Append($" {Gd(q) - slab.At.y:+0.00;-0.00}/{o.Valley.Ground.SurfaceHeight(q.x, q.z) - slab.At.y:+0.00;-0.00}"); } Debug.Log("LOOPC GRID level samples (fine/coarse vs slab):" + sb + $"; soil {dig.Soil:0.000} m3"); }

            // ===== 3. the wall (GRID-2: a piece in the middle of a cell): the ghost, left mouse sets it (3 sticks) =====
            g.Hold(GridBuild.Piece.Wall);
            var edgeAt = g.CellWorld(slab, new Vector2(0f, 2f)); edgeAt.y = Gd(edgeAt) + 0.05f;
            pl.Place(g.CellWorld(slab, new Vector2(0f, -1.5f)) + Vector3.up * 0.2f, slab.Yaw); yield return Frames(6);
            yield return GateInput.LookAt(cam, edgeAt, 1f); yield return Frames(4);
            int st0 = inv.Inv.CountOf("stick"), w0 = slab.Walls.Count;
            yield return GateInput.Click(); yield return Frames(4); // the real left mouse (build mode: the gun does not fire)
            Check(slab.Walls.Count == w0 + 1 && inv.Inv.CountOf("stick") == st0 - g.wallSticks && gun.Shots == 0, $"3: left mouse sets a wood wall piece in the cell: walls {w0} -> {slab.Walls.Count}, sticks {st0} -> {inv.Inv.CountOf("stick")}, the gun fired {gun.Shots}; '{g.LastLine}'");
            Check(LoopGun.Has("log_drop_snow") && LoopGun.Has("wood_crack"), "3: heard: log_drop_snow + a soft wood_crack (real clips)");
            yield return GateInput.LookAt(cam, edgeAt + Vector3.up * 0.5f, 1f); yield return Frames(3);
            int w1 = slab.Walls.Count, st1 = inv.Inv.CountOf("stick");
            GridBuild.GateRight = true; yield return Frames(4);
            Check(slab.Walls.Count == w1 - 1 && inv.Inv.CountOf("stick") == st1 + g.wallSticks, $"3: right mouse takes it back: walls {w1} -> {slab.Walls.Count}, sticks {st1} -> {inv.Inv.CountOf("stick")}");

            // ===== 4. a pen: a ring of 12 pieces round 2 x 2 cells (the slab's cell in it): bodies and the wind stay out =====
            var pen = new List<GridWall>();
            for (int i = -1; i <= 2; i++) for (int j = -1; j <= 2; j++) if (i == -1 || i == 2 || j == -1 || j == 2) pen.Add(g.SetWall(slab, new Vector2Int(i, j), 0));
            var mid = g.CellWorld(slab, new Vector2(0.5f, 0.5f)); mid.y = Gd(mid);
            bp.SetWind(true); yield return Seconds(4f);
            float shelterIn = o.Snow.ShelterAt(mid + Quaternion.Euler(0f, slab.Yaw, 0f) * new Vector3(0.3f, 0f, 0.3f), 1f);
            var open = g.CellWorld(slab, new Vector2(-2.5f, -2.5f)); open.y = Gd(open); float shelterOpen = o.Snow.ShelterAt(open, 1f);
            Check(shelterIn > shelterOpen + 0.25f, $"4: the wind: shelter in the pen {shelterIn:0.00} against {shelterOpen:0.00} in the open (wind {o.Snow.Weather.WindMs:0} m/s)");
            pl.Place(mid + Vector3.up * 0.2f, slab.Yaw); yield return Frames(8);
            GateInput.Hold(Key.W, true); yield return Seconds(2.5f); GateInput.Hold(Key.W, false); yield return Frames(6);
            float out1 = Vector3.Distance(Flat3(pl.transform.position), Flat3(mid));
            Check(out1 < 1.3f, $"4: bodies: walking 2.5 s at the ring from the pen's middle, he is {out1:0.00} m from it (the pieces 1.5 m away hold him)");
            Shot("grid1_4_pen", mid + new Vector3(0f, 5f, 0f) - Quaternion.Euler(0f, slab.Yaw, 0f) * Vector3.forward * 5f, mid, "GRID-1: a pen of wood wall pieces on the slab's grid");

            // ===== 5. the rush gnaws through: lean, cracks, a gap, then they reach him =====
            pl.Place(mid + Vector3.up * 0.2f, slab.Yaw); yield return Frames(6);
            int ver0 = BreakCells.Version, reach0 = gun.RushReached, stages0 = g.WallStages; float gn0 = GunDummy.Gnaws;
            gun.SetRush(true); gun.GateRushNow(); yield return Frames(3);
            float tr = Time.time; bool leanShot = false, crackShot = false;
            while (Time.time - tr < 70f && !pen.Any(w => w.Stage >= 3))
            {
                var hit = pen.OrderByDescending(w => w.DamageTaken).First();
                if (!leanShot && hit.Stage == 1) { leanShot = true; Shot("grid1_5_lean", hit.Mid + hit.transform.forward * 3f + Vector3.up * 1f + hit.transform.right * 1.5f, hit.Mid, "GRID-1: damage 1: the wall leans"); }
                if (!crackShot && hit.Stage == 2) { crackShot = true; Shot("grid1_5_cracks", hit.Mid + hit.transform.forward * 2.5f + Vector3.up * 0.5f + hit.transform.right * 1f, hit.Mid, "GRID-1: damage 2: cracks"); }
                yield return null;
            }
            var broke = pen.FirstOrDefault(w => w.Stage >= 3);
            if (broke) Shot("grid1_5_gap", broke.Mid - broke.transform.forward * 3f + Vector3.up * 1.2f, broke.Mid, "GRID-1: broken: the gap");
            Check(broke != null && !broke.Blocking && !broke.Solid && BreakCells.Version > ver0 && GunDummy.Gnaws > gn0 && g.WallStages - stages0 >= 3,
                $"5: the rushers gnaw the pen ({GunDummy.Gnaws - gn0:0} gnaw-seconds): a wall leans, cracks, breaks to a gap in {Time.time - tr:0} s (stages {g.WallStages - stages0}; Blocking false, BreakCells version {ver0} -> {BreakCells.Version})");
            Check(LoopGun.Has("wood_crack") && LoopGun.Has("fist_thud_wood"), "5: heard: fist_thud_wood as they gnaw, wood_crack at each stage, wood_crack + log_drop_snow at the gap (real clips)");
            yield return Seconds(6f);
            Check(gun.RushReached > reach0, $"5: through the gap they reach him ({gun.RushReached - reach0} reached)");
            gun.SetRush(false); gun.GateHeal(); bp.SetWind(false);

            // ===== 6. the ammo box: set on a cell, filled with what he carries, it tops him up; empty, it says so =====
            g.Hold(GridBuild.Piece.Box);
            var boxAt = g.CellWorld(slab, new Vector2(-2f, 0f)); boxAt.y = Gd(boxAt);
            pl.Place(g.CellWorld(slab, new Vector2(-2f, -2.5f)) + Vector3.up * 0.2f, slab.Yaw); yield return Frames(6);
            yield return GateInput.LookAt(cam, boxAt, 1f); yield return Frames(4);
            GridBuild.GateLeft = true; yield return Frames(4);
            var box = g.Boxes.FirstOrDefault();
            // BOX-1 (director 12-20): a new box comes FULL, boxFullMags of the gun in hand's kind (was: empty)
            var boxKind = gun.FrameNow; int boxWant = g.boxFullMags;
            bool boxFull = box != null && (boxKind == GunFrame.Pistol ? box.Mags == boxWant && box.Shells == 0 && box.Rifle == 0
                : boxKind == GunFrame.Launcher ? box.Shells == boxWant && box.Mags == 0 && box.Rifle == 0 : box.Rifle == boxWant && box.Mags == 0 && box.Shells == 0);
            Check(boxFull, $"6: the ammo box set on a cell comes full: {boxWant} of the {boxKind}'s kind (magazines {box?.Mags}, shells {box?.Shells}, rifle {box?.Rifle}); '{g.LastLine}'");
            if (box != null)
            {
                box.Mags = 0; box.Shells = 0; box.Rifle = 0; // the fill / top-up / empty steps below start from an empty box, as before
                gun.GateFill(); int carriedM = gun.Mags, carriedS = gun.Shells;
                yield return GateInput.LookAt(cam, box.Root.position + Vector3.up * 0.25f, 1f); yield return Frames(3);
                GridBuild.GateLeft = true; yield return Frames(4);
                Check(box.Mags == carriedM && box.Shells == carriedS && gun.Mags == 0 && gun.Shells == 0, $"6: left mouse on the box puts in all he carries: {carriedM} magazines, {carriedS} shells ('{g.LastLine}')");
                g.Hold(GridBuild.Piece.None);
                pl.Place(box.Root.position + Vector3.up * 0.2f - Quaternion.Euler(0f, slab.Yaw, 0f) * Vector3.forward * 4f, slab.Yaw); yield return Frames(8);
                pl.Place(box.Root.position + Vector3.up * 0.2f - Quaternion.Euler(0f, slab.Yaw, 0f) * Vector3.forward * 1.0f, slab.Yaw); yield return Frames(8);
                Check(gun.Mags > 0 && box.Mags < carriedM && g.BoxTakes >= 1, $"6: walking up to it (1 m) tops him up: {gun.Mags} magazines, {gun.Shells} shells; the box keeps {box.Mags} / {box.Shells}; '{g.LastLine}'");
                Shot("grid1_6_ammo_box", box.Root.position + Vector3.up * 1.6f + Quaternion.Euler(0f, slab.Yaw, 0f) * new Vector3(1.8f, 0f, -1.2f), box.Root.position, "GRID-1: the ammo box on its cell, its stock on the lid");
                box.Mags = 0; box.Shells = 0; box.Rifle = 0; gun.HandOver();
                pl.Place(box.Root.position + Vector3.up * 0.2f - Quaternion.Euler(0f, slab.Yaw, 0f) * Vector3.forward * 4f, slab.Yaw); yield return Frames(8);
                pl.Place(box.Root.position + Vector3.up * 0.2f - Quaternion.Euler(0f, slab.Yaw, 0f) * Vector3.forward * 1.0f, slab.Yaw); yield return Frames(8);
                Check(g.BoxEmptyVisits >= 1, $"6: at the empty box: '{g.LastLine}'");
                gun.GateFill();
            }

            // ===== 7. the big test slab: radius 8 m =====
            var site2 = On(12f, -20f); pl.Place(site2 + new Vector3(0f, 0.2f, -3.5f), 0f); yield return Frames(6);
            g.Hold(GridBuild.Piece.BigSlab); yield return GateInput.LookAt(cam, site2, 1.5f); yield return Frames(4);
            GridBuild.GateLeft = true; yield return Frames(4);
            var big = g.Slabs.FirstOrDefault(s => s.R > 7f);
            Check(big != null && big.Cells.Count >= 190, $"7: the big slab: radius {big?.R:0} m, {big?.Cells.Count} cells ({big?.ValidN} flat)");

            // ===== 8. a fire on a slab burns as one beside it =====
            var fa = On(-4f, -30f); var fb = On(4f, -30f);
            g.SetSlab(fb, 0f, g.slabR);
            WoodPiece Lay(Vector3 at, string kind, float cm, float len, float yaw)
            {
                var dir = Quaternion.Euler(0f, yaw, 0f) * Vector3.right; var p0 = at + Vector3.up * 0.15f;
                var p = rig.W.MakeOf(kind, cm, len, 0f, p0 - dir * (len * 0.5f), p0 + dir * (len * 0.5f)); rig.W.Pieces.Add(p); rig.PlaceAt(p, p0, dir); return p;
            }
            WoodPiece twigA = null, twigB = null;
            for (int i = 0; i < 5; i++) { float y = i * 36f; var a = Lay(fa, "twig", 1f, 0.4f, y); var b = Lay(fb, "twig", 1f, 0.4f, y); if (i == 0) { twigA = a; twigB = b; } }
            for (int i = 0; i < 4; i++) { float y = 20f + i * 45f; Lay(fa, "stick", 3f, 0.9f, y); Lay(fb, "stick", 3f, 0.9f, y); }
            yield return Frames(4);
            rig.W.Light(twigA, twigA.A, false); rig.W.Light(twigB, twigB.A, false);
            float kwA = 0f, kwB = 0f; int n = 0; float tf = Time.time;
            while (Time.time - tf < 40f)
            {
                yield return Seconds(1f);
                float a = 0f, b = 0f; foreach (var gr in rig.W.Groups) { if (Vector3.Distance(Flat3(gr.At), Flat3(fa)) < 1.5f) a += gr.Kw; if (Vector3.Distance(Flat3(gr.At), Flat3(fb)) < 1.5f) b += gr.Kw; }
                kwA += a; kwB += b; n++;
            }
            kwA /= Mathf.Max(1, n); kwB /= Mathf.Max(1, n);
            Shot("grid1_8_fire_on_slab", fb + new Vector3(-2f, 1.6f, -2.2f), fb, "GRID-1: a fire burning on a stone slab");
            Check(kwA > 0.2f && kwB > 0.2f && Mathf.Abs(kwB - kwA) <= 0.25f * Mathf.Max(kwA, kwB), $"8: a fire on a slab burns as one beside it: 40 s mean {kwB:0.00} kW on the slab, {kwA:0.00} kW off it");

            // ===== 9. the frame time: two slabs' cells drawn, the pen, the rush gnawing =====
            g.Hold(GridBuild.Piece.Wall); pl.Place(mid + Vector3.up * 0.2f, slab.Yaw); yield return Frames(6);
            gun.SetRush(true); gun.GateRushNow(); Time.captureFramerate = 0;
            var ms = new List<float>(); float tb = Time.realtimeSinceStartup + 6f; while (Time.realtimeSinceStartup < tb) { yield return null; ms.Add(Time.unscaledDeltaTime * 1000f); }
            ms.Sort(); gun.SetRush(false); g.Hold(GridBuild.Piece.None);
            Debug.Log($"LOOPC GRID BENCH: {g.Slabs.Count} slabs ({g.Slabs.Sum(s => s.Cells.Count)} cells drawn), {g.Slabs.Sum(s => s.Walls.Count)} walls, the rush on: {ms.Average():0.0} ms mean, {ms[(int)(ms.Count * 0.95f)]:0.0} p95, {ms[ms.Count - 1]:0.0} max");
            Done();
        }
        static string RigHint() => LoopRig.MouseHint != null ? LoopRig.MouseHint() : "";
        static Vector3 Flat3(Vector3 v) => new Vector3(v.x, 0f, v.z);
    }
}
