using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.Loop.BuildPlay;
using GE.Survival.Loop.Grid;
using GE.Survival.Loop.GunPlay;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Loop.EditorTools
{
    // GRID-2 (Lead 12-19): the stone-wall-style wood wall, on Survival_GridPlay, everything from the scene (the pack's sticks and stones,
    // nothing put in by the gate). Grid2Gate (WINDOWED, the real cursor lock): a big slab, then by aim + left mouse: one piece alone,
    // a run of 5, a corner, a T, a stack 3 high, a 3 x 3 window; a red ghost; the take-back refusal; walking on the tops; the
    // height query; the rush gnaws one piece of the run out and its neighbours re-shape. Stills at eye level by day.
    public static partial class LoopTools
    {
        public static void Grid2Gate()
        {
            running = true; errors = 0; firstError = ""; fails.Clear();
            Application.logMessageReceived += OnLog;
            MakeGridPlay(); UnityEditor.SceneManagement.EditorSceneManager.OpenScene(GridPlayScenePath);
            jobs.Clear(); jobs.Push(Grid2Run()); t0 = UnityEditor.EditorApplication.timeSinceStartup;
            UnityEditor.EditorApplication.update += Step;
            UnityEditor.EditorApplication.delayCall += () => UnityEditor.EditorApplication.isPlaying = true;
        }

        static IEnumerator Grid2Run()
        {
            float t = Time.time; LoopGun gun = null; GridBuild g = null; BuildPlayRules bp = null;
            while ((W == null || !W.Ready || I == null || I.Inv == null || (bp = Object.FindAnyObjectByType<BuildPlayRules>()) == null || bp.Relaid < 3 || (gun = Object.FindAnyObjectByType<LoopGun>()) == null || !gun.Ready || (g = Object.FindAnyObjectByType<GridBuild>()) == null) && Time.time - t < 60f) yield return null;
            if (g == null || gun == null) { Check(false, "the grid pad did not come up"); Done(); yield break; }
            var o = O; var cam = o.Valley.Camera; var pl = o.Valley.Player; var inv = I; var dig = o.Dig;
            gun.SetRush(false);
            Time.captureFramerate = 30;
            yield return Seconds(2f);
            GateInput.Begin(); yield return null; yield return null;
            yield return GateInput.Click(); yield return null;
            Vector3 On(float x, float z) => new Vector3(x, o.Valley.Ground.SurfaceHeight(x, z), z);
            float Gd(Vector3 p) => dig.Fine != null ? dig.Fine.SurfaceHeight(p.x, p.z) : o.Valley.Ground.SurfaceHeight(p.x, p.z);
            int sticks0 = inv.Inv.CountOf("stick");
            Check(sticks0 >= 60 && inv.Inv.CountOf("cobble") >= 12, $"0: the pack from the scene: {sticks0} sticks, {inv.Inv.CountOf("cobble")} stones (nothing put in by the gate)");

            // ===== 1. a big slab (B to it, left mouse): the grid =====
            var site = On(12f, -20f); pl.Place(site + new Vector3(0f, 0.2f, -3.5f), 0f); yield return Frames(6);
            g.Hold(GridBuild.Piece.BigSlab); yield return GateInput.LookAt(cam, site, 1.5f); yield return Frames(4);
            GridBuild.GateLeft = true; yield return Frames(4);
            var S = g.Slabs.FirstOrDefault(s => s.R > 7f);
            Check(S != null, $"1: the big slab set: {S?.Cells.Count} cells ({S?.ValidN} flat); '{g.LastLine}'");
            if (S == null) { Done(); yield break; }
            var rot = Quaternion.Euler(0f, S.Yaw, 0f);
            Vector3 Cell(float x, float z) { var c = g.CellWorld(S, new Vector2(x, z)); c.y = Gd(c); return c; }
            GridWall P(int x, int z, int lv = 0) => g.PieceAt(S, new Vector2Int(x, z), lv);
            string Sh(int x, int z, int lv = 0) { var w = P(x, z, lv); return w ? w.ShapeName + (w.HasPole ? "+pole" : "") + (w.Tall ? "+tall" : "") : "none"; }
            int bad = 0; foreach (var kv in S.Cells) if (!kv.Value.Valid) bad++;
            Debug.Log($"LOOPC GRID2 slab yaw {S.Yaw:0}, {bad} cells not flat");
            g.Hold(GridBuild.Piece.Wall); yield return Frames(2);

            // set one piece: stand at standAt (local cells), aim (the ground in the cell, the top of the piece below, or the side of a
            // neighbour facing the cell), check the ghost sits where it will go in the shape it will take, left mouse
            bool lastOk = false; int fromTops = 0; string ghostSeen = "";
            IEnumerator Set(int x, int z, int lv, Vector2 standAt, string how, Vector2Int from = default, string still = null, string note = null)
            {
                var k = new Vector2Int(x, z); var st = Cell(standAt.x, standAt.y);
                if (Vector3.Distance(Flat3(pl.transform.position), Flat3(st)) > 0.3f || Mathf.Abs(pl.transform.position.y - st.y) > 0.5f) { pl.Place(st + Vector3.up * 0.2f, 0f); yield return Frames(6); }
                Vector3 aim;
                if (how == "top") aim = g.PieceBase(S, k, lv) + Vector3.down * 0.04f + (Flat3(pl.transform.position) - Flat3(g.PieceBase(S, k, lv))).normalized * 0.08f;
                else if (how == "side") { var dir = rot * new Vector3(x - from.x, 0f, z - from.y); aim = g.PieceBase(S, from, lv) + dir * 0.17f + Vector3.up * 0.45f; }
                else aim = Cell(x, z) + Vector3.up * 0.02f;
                // like a player watching the ghost: small corrections until the ghost sits on the cell and level meant (at most 6 looks)
                for (int tryN = 0; tryN < 6; tryN++)
                {
                    var am = aim + (tryN == 0 ? Vector3.zero : (how == "side" ? Vector3.up * (0.08f * (tryN % 3) - 0.08f) : -(Flat3(pl.transform.position) - Flat3(aim)).normalized * (0.05f * tryN)));
                    yield return GateInput.LookAt(cam, am, 0.15f, 200); yield return Frames(3);
                    if (g.AimK == new Vector2Int(x, z) && g.AimLevel == lv) break;
                    Debug.Log($"LOOPC GRID2 look {tryN + 1} for ({x},{z}) level {lv}: the ghost at {g.AimK} level {g.AimLevel}; the camera {cam.transform.position.y - Gd(cam.transform.position):0.00} m up");
                }
                ghostSeen = $"ghost at {g.AimK} level {g.AimLevel} ({(g.AimOk ? "white" : "RED: " + g.AimWhy)}{(g.GhostPole ? ", pole" : ", no pole")})";
                if (still != null) Shot(still, cam.transform.position, aim, note);
                int n0 = S.Walls.Count, s0 = inv.Inv.CountOf("stick");
                if (g.AimK == k && g.AimLevel == lv) { GridBuild.GateLeft = true; yield return Frames(4); } // no click while the ghost is elsewhere
                var w = P(x, z, lv); lastOk = w != null && S.Walls.Count == n0 + 1 && inv.Inv.CountOf("stick") == s0 - g.wallSticks;
                if (!lastOk && how == "top") { Debug.Log($"LOOPC GRID2 set ({x},{z}) level {lv} by the top from the ground: not reached ({ghostSeen}; the camera {cam.transform.position.y - Gd(cam.transform.position):0.00} m up)"); yield return SetFromTop(x, z, lv); }
                else if (!lastOk) Debug.Log($"LOOPC GRID2 set ({x},{z}) level {lv} by {how} FAILED: {ghostSeen}; '{g.LastLine}'; the camera {cam.transform.position.y - Gd(cam.transform.position):0.00} m up, {Vector3.Distance(Flat3(cam.transform.position), Flat3(aim)):0.0} m from the aim point {aim.y - Gd(aim):0.00} m up");
            }
            IEnumerator SetFromTop(int x, int z, int lv)
            {
                // GATE-ONLY: he stands on a wall top (put there: the walker has no jump to get up): from 1 m up the 2 m top is under his eye
                var k = new Vector2Int(x, z); var tgt = g.PieceBase(S, k, lv);
                var on = S.Walls.Where(w => w && w.Blocking && w.Level == 0 && !P(w.K.x, w.K.y, 1) && w.K != k && Vector3.Distance(Flat3(w.transform.position), Flat3(tgt)) is float d && d > 1.5f && d < 5f)
                    .OrderBy(w => Vector3.Distance(Flat3(w.transform.position), Flat3(tgt))).FirstOrDefault();
                if (on == null) { Debug.Log($"LOOPC GRID2 set ({x},{z}) level {lv}: no wall top near to stand on"); yield break; }
                pl.Teleport(on.transform.position + Vector3.up * 1.05f, 0f); yield return Frames(12);
                var aim = tgt + Vector3.down * 0.01f - (Flat3(pl.transform.position) - Flat3(tgt)).normalized * 0.17f /* the far half of the top: a low look from 1 m up grazes */;
                // like a player watching the ghost: small corrections until the ghost sits on the cell and level meant (at most 6 looks)
                for (int tryN = 0; tryN < 6; tryN++)
                {
                    var am = aim + (tryN == 0 ? Vector3.zero : ("top" == "side" ? Vector3.up * (0.08f * (tryN % 3) - 0.08f) : -(Flat3(pl.transform.position) - Flat3(aim)).normalized * (0.05f * tryN)));
                    yield return GateInput.LookAt(cam, am, 0.15f, 200); yield return Frames(3);
                    if (g.AimK == new Vector2Int(x, z) && g.AimLevel == lv) break;
                    Debug.Log($"LOOPC GRID2 look {tryN + 1} for ({x},{z}) level {lv}: the ghost at {g.AimK} level {g.AimLevel}; the camera {cam.transform.position.y - Gd(cam.transform.position):0.00} m up");
                }
                ghostSeen = $"ghost at {g.AimK} level {g.AimLevel} ({(g.AimOk ? "white" : "RED: " + g.AimWhy)})";
                int n0 = S.Walls.Count; GridBuild.GateLeft = true; yield return Frames(4);
                lastOk = P(x, z, lv) != null && S.Walls.Count == n0 + 1; fromTops++;
                Debug.Log($"LOOPC GRID2 set ({x},{z}) level {lv} standing on the top of ({on.K.x},{on.K.y}), {pl.transform.position.y - Gd(pl.transform.position):0.00} m up: {(lastOk ? "set" : "FAILED")}: {ghostSeen}; '{g.LastLine}'");
                pl.Place(Cell(x, z - 2.5f) + Vector3.up * 0.2f, 0f); yield return Frames(6);
            }
            IEnumerator Still(string name, Vector3 at, Vector3 from, string note)
            {
                // eye level (1.6 m over the ground where the eye is), by day
                var e = at + from; e.y = Gd(e) + 1.6f; Shot(name, e, at + Vector3.up * 0.5f, note); yield return null;
            }

            // ===== 2. one piece alone =====
            yield return Set(-5, 5, 0, new Vector2(-5f, 2.5f), "ground", default, "grid2_1_ghost_alone", "GRID-2: the ghost before the click: one piece alone (a pole)");
            Check(lastOk && P(-5, 5)?.ShapeName == "alone" && P(-5, 5).HasPole && P(-5, 5).Arms == 0, $"2: alone: a pole 0.5 x 0.5 x 1.0 m in the middle of the cell ({Sh(-5, 5)}); {ghostSeen}; '{g.LastLine}'; heard log_drop_snow + wood_crack {LoopGun.Has("log_drop_snow") && LoopGun.Has("wood_crack")}");
            yield return Still("grid2_1_alone", Cell(-5, 5), rot * new Vector3(2.2f, 0f, -3f), "GRID-2: one piece alone: a pole 0.5 x 0.5 m, 1 m high, in the middle of its cell");

            // ===== 3. a run of 5: the first one re-shapes when the second goes in; the middle three lose their poles =====
            string firstBefore = "";
            for (int x = -2; x <= 2; x++)
            {
                if (x == 2) yield return Set(x, 5, 0, new Vector2(0f, 2.5f), "ground", default, "grid2_2_ghost_run_end", "GRID-2: the ghost of the 5th piece before the click, in its joined shape (an end: pole + arm)");
                else yield return Set(x, 5, 0, new Vector2(0f, 2.5f), "ground");
                if (x == -2) firstBefore = Sh(-2, 5);
                if (x == -1) Check(lastOk && firstBefore.StartsWith("alone") && Sh(-2, 5).StartsWith("end"), $"3: set the second: the first re-shapes at once: {firstBefore} -> {Sh(-2, 5)}");
            }
            Check(Enumerable.Range(-2, 5).All(x => P(x, 5)) && Sh(-2, 5) == "end+pole" && Sh(2, 5) == "end+pole" && Sh(-1, 5) == "straight" && Sh(0, 5) == "straight" && Sh(1, 5) == "straight",
                $"3: a run of 5: [{string.Join(", ", Enumerable.Range(-2, 5).Select(x => Sh(x, 5)))}] (ends keep the pole, the middle three are one straight arm across, no pole)");
            yield return Still("grid2_2_run5", Cell(0, 5), rot * new Vector3(1.5f, 0f, -4.5f), "GRID-2: a run of 5: poles at the ends only, the planks run through");

            // ===== 4. a corner =====
            yield return Set(4, 5, 0, new Vector2(4f, 2.5f), "ground"); yield return Set(5, 5, 0, new Vector2(4f, 2.5f), "ground"); yield return Set(5, 4, 0, new Vector2(3.5f, 2.5f), "ground");
            Check(Sh(5, 5) == "corner+pole" && Sh(4, 5) == "end+pole" && Sh(5, 4) == "end+pole", $"4: a corner: {Sh(5, 5)} (the corner keeps its pole); its ends {Sh(4, 5)}, {Sh(5, 4)}");
            yield return Still("grid2_3_corner", Cell(4.5f, 4.5f), rot * new Vector3(-2.5f, 0f, -3.2f), "GRID-2: a corner: the pole stays");

            // ===== 5. a T =====
            foreach (var c in new[] { new Vector2Int(-5, 0), new Vector2Int(-5, 1), new Vector2Int(-5, -1), new Vector2Int(-4, 0) }) yield return Set(c.x, c.y, 0, new Vector2(-2f, 0f), "ground");
            Check(Sh(-5, 0) == "T+pole" && Sh(-5, 1) == "end+pole" && Sh(-5, -1) == "end+pole" && Sh(-4, 0) == "end+pole", $"5: a T: {Sh(-5, 0)}, arms to {Sh(-5, 1)}, {Sh(-5, -1)}, {Sh(-4, 0)}");
            yield return Still("grid2_4_T", Cell(-5, 0), rot * new Vector3(3.2f, 0f, -2.2f), "GRID-2: a T: the pole stays, three arms");
            // the pack holds 60 sticks (20 pieces): the T and the lone pole come back down (right mouse) for the sticks
            {
                int s0 = inv.Inv.CountOf("stick"), n = 0;
                foreach (var c in new[] { new Vector2Int(-5, 1), new Vector2Int(-5, -1), new Vector2Int(-4, 0), new Vector2Int(-5, 0), new Vector2Int(-5, 5) })
                {
                    var w = P(c.x, c.y); if (!w) continue; pl.Place(Cell(c.x + 2.6f, c.y - 0.4f) + Vector3.up * 0.2f, 0f); yield return Frames(6);
                    yield return GateInput.LookAt(cam, w.transform.position + Vector3.up * 0.5f, 0.8f); yield return Frames(3);
                    GridBuild.GateRight = true; yield return Frames(4); if (!P(c.x, c.y)) n++;
                }
                Check(n == 5 && inv.Inv.CountOf("stick") == s0 + 5 * g.wallSticks, $"5: take back (right mouse): the T and the lone pole, {n} pieces: sticks {s0} -> {inv.Inv.CountOf("stick")}; '{g.LastLine}'; heard log_drop_snow");
            }

            // ===== 6. a stack 3 high (aim at the top to stack) =====
            yield return Set(5, 0, 0, new Vector2(2.5f, 0f), "ground");
            yield return Set(5, 0, 1, new Vector2(3.6f, 0f), "top", default, "grid2_5_ghost_stack", "GRID-2: aiming at a piece's top: the ghost on top of it");
            yield return Set(5, 0, 2, new Vector2(3.4f, -0.5f), "top");

            Check(P(5, 0, 0) && P(5, 0, 1) && P(5, 0, 2) && P(5, 0, 0).Tall && P(5, 0, 1).Tall && !P(5, 0, 2).Tall,
                $"6: a stack 3 high by aiming at the tops ({fromTops} set standing on a wall top so far): levels {Sh(5, 0, 0)} / {Sh(5, 0, 1)} / {Sh(5, 0, 2)}; tops at {P(5, 0, 0)?.Top.y - Cell(5, 0).y:0.00} / {P(5, 0, 1)?.Top.y - Cell(5, 0).y:0.00} / {P(5, 0, 2)?.Top.y - Cell(5, 0).y:0.00} m");
            yield return Still("grid2_5_stack3", Cell(5, 0), rot * new Vector3(-3.5f, 0f, -2.5f), "GRID-2: a stack 3 pieces high");

            // ===== 7. the 3 x 3 window: the top row hangs off its side neighbours, the middle stays empty =====
            yield return Set(0, -2, 0, new Vector2(0f, 0.6f), "ground"); // a step piece to stand on (for the gate's top row)
            for (int x = -1; x <= 1; x++) yield return Set(x, -4, 0, new Vector2(0f, -1.6f), "ground");
            yield return Set(-1, -4, 1, new Vector2(-0.6f, -1.6f), "top"); yield return Set(1, -4, 1, new Vector2(0.6f, -1.6f), "top");
            yield return Set(-1, -4, 2, new Vector2(-0.8f, -1.4f), "top");
            yield return Set(0, -4, 2, new Vector2(3.6f, -4f), "side", new Vector2Int(-1, -4), "grid2_6_ghost_window_top", "GRID-2: aiming at the side of the top-left piece: the ghost hangs beside it over the empty middle");
            yield return Set(1, -4, 2, new Vector2(0.8f, -1.4f), "top");
            int hW = BreakCells.PiecesHigh(Cell(0, -4), out var topW), hL = BreakCells.PiecesHigh(Cell(-1, -4), out var topL);
            Check(P(0, -4, 2) && P(-1, -4, 2) && P(1, -4, 2) && P(-1, -4, 1) && P(1, -4, 1) && !P(0, -4, 1) && P(0, -4, 0),
                $"7: the 3 x 3 window: bottom [{Sh(-1, -4)}, {Sh(0, -4)}, {Sh(1, -4)}], middle [{Sh(-1, -4, 1)}, {Sh(0, -4, 1)}, {Sh(1, -4, 1)}], top [{Sh(-1, -4, 2)}, {Sh(0, -4, 2)}, {Sh(1, -4, 2)}]");
            yield return Still("grid2_6_window", Cell(0, -4), rot * new Vector3(0.6f, 0f, 4.2f), "GRID-2: the 3 x 3 window: the middle empty, the top row held by its side neighbours");
            { // the step piece back down (right mouse): its sticks for what follows
                var w = P(0, -2); pl.Place(Cell(2.4f, -1.2f) + Vector3.up * 0.2f, 0f); yield return Frames(6);
                if (w) { yield return GateInput.LookAt(cam, w.transform.position + Vector3.up * 0.5f, 0.8f); yield return Frames(3); GridBuild.GateRight = true; yield return Frames(4); }
                Debug.Log($"LOOPC GRID2 the step piece taken back: {(P(0, -2) ? "still there" : "gone")}, {inv.Inv.CountOf("stick")} sticks; '{g.LastLine}'");
            }

            // ===== 8. the height query (BreakCells.PiecesHigh, Core) =====
            int h3 = BreakCells.PiecesHigh(Cell(5, 0), out var top3), h1 = BreakCells.PiecesHigh(Cell(0, 5), out var top1), h0 = BreakCells.PiecesHigh(Cell(-3, -2), out var top0);
            Check(h3 == 3 && ReferenceEquals(top3, P(5, 0, 2)) && h1 == 1 && ReferenceEquals(top1, P(0, 5)) && h0 == 0 && top0 == null && hW == 1 && hL == 3,
                $"8: the height query: the stack {h3} high (top = its level 3: {ReferenceEquals(top3, P(5, 0, 2))}), the run {h1}, open ground {h0}; the window's middle {hW} (the gap ends the count), its side {hL}");

            // ===== 9. refused: a red ghost and a line; the take-back refusal =====
            {
                var at = Cell(0, 0) + Vector3.up * 0.02f; pl.Place(Cell(0f, -2f) + Vector3.up * 0.2f, 0f); yield return Frames(6);
                yield return GateInput.LookAt(cam, at, 0.6f); yield return Frames(3);
                bool red = !g.AimOk; string why = g.AimWhy; Shot("grid2_7_ghost_red", cam.transform.position, at, "GRID-2: refused: the red ghost (" + why + ")");
                int r0 = g.Refused, n0 = S.Walls.Count; GridBuild.GateLeft = true; yield return Frames(4);
                Check(red && g.Refused == r0 + 1 && S.Walls.Count == n0 && g.LastLine.Length > 0, $"9: refused: the ghost red, nothing set, the line '{g.LastLine}'; heard cant_thud {LoopGun.Has("cant_thud")}");
            }
            yield return Set(6, 0, 2, new Vector2(8.6f, 0f), "side", new Vector2Int(5, 0));
            if (!P(5, 0, 2) || !P(6, 0, 2)) { Check(false, "9: the stack's top or the hung piece is missing: the refusal not tried"); Done(); yield break; }
            Check(lastOk && P(6, 0, 2) && !P(6, 0, 1) && !P(6, 0, 0), $"9: a piece hung off the stack's top, beside it (nothing below it): {Sh(6, 0, 2)}");
            {
                pl.Place(Cell(2.5f, 0f) + Vector3.up * 0.2f, 0f); yield return Frames(6);
                var top = P(5, 0, 2); yield return GateInput.LookAt(cam, top.transform.position + Vector3.up * 0.5f - rot * Vector3.right * 0.2f, 0.6f); yield return Frames(3);
                int s0 = inv.Inv.CountOf("stick"), n0 = S.Walls.Count, r0 = g.Refused;
                GridBuild.GateRight = true; yield return Frames(4);
                Check(P(5, 0, 2) && S.Walls.Count == n0 && inv.Inv.CountOf("stick") == s0 && g.Refused == r0 + 1 && g.LastLine.Contains("hanging"), $"9: take-back refused: the stack's top holds the hung piece: '{g.LastLine}'");
                yield return Still("grid2_7_refusal", Cell(5.5f, 0), rot * new Vector3(-3.5f, 0f, -3f), "GRID-2: take-back refused: the piece hung beside the stack's top would be left in the air");
                // the hung one first, then the top: both come down, the sticks back
                pl.Place(Cell(7.2f, -2.2f) + Vector3.up * 0.2f, 0f); yield return Frames(6);
                yield return GateInput.LookAt(cam, P(6, 0, 2).transform.position + Vector3.up * 0.45f, 0.6f); yield return Frames(3);
                GridBuild.GateRight = true; yield return Frames(4);
                pl.Place(Cell(2.5f, 0f) + Vector3.up * 0.2f, 0f); yield return Frames(6);
                yield return GateInput.LookAt(cam, top.transform.position + Vector3.up * 0.5f - rot * Vector3.right * 0.2f, 0.6f); yield return Frames(3);
                GridBuild.GateRight = true; yield return Frames(4);
                Check(!P(6, 0, 2) && !P(5, 0, 2) && inv.Inv.CountOf("stick") == s0 + 2 * g.wallSticks && P(5, 0, 1) && !P(5, 0, 1).Tall, $"9: take back: the hung piece, then the top: gone, sticks {s0} -> {inv.Inv.CountOf("stick")}, the level below drops to its 0.875 m arms ({Sh(5, 0, 1)}); '{g.LastLine}'; heard log_drop_snow");
            }

            // ===== 10. stand and walk on the tops; no wedge between pole and arm =====
            {
                var a = P(-2, 5); pl.Teleport(a.transform.position + Vector3.up * 1.0f, S.Yaw + 90f); yield return Frames(10);
                float y0 = pl.transform.position.y - a.transform.position.y; var p0 = pl.transform.position;
                yield return GateInput.LookAt(cam, Cell(2.5f, 5f) + Vector3.up * 1f, 2f);
                GateInput.Hold(Key.W, true); yield return Seconds(2.0f); GateInput.Hold(Key.W, false); yield return Frames(6);
                float moved = Vector3.Distance(Flat3(pl.transform.position), Flat3(p0)), y1 = pl.transform.position.y - a.transform.position.y;
                Check(y0 > 0.8f && y1 > 0.8f && moved > 1.5f, $"10: he stands on the run's top ({y0:0.00} m up) and walks along it {moved:0.0} m, still on top ({y1:0.00} m up)");
                yield return Still("grid2_8_on_top", pl.transform.position, rot * new Vector3(0.5f, 0f, -4f), "GRID-2: he walks along the top of the run");
                // the inner corner of the corner piece: walk into it, then back out
                var inC = Cell(4.62f, 4.62f); pl.Place(inC + Vector3.up * 0.2f, S.Yaw + 45f); yield return Frames(8);
                yield return GateInput.LookAt(cam, Cell(5.2f, 5.2f) + Vector3.up * 0.5f, 3f);
                GateInput.Hold(Key.W, true); yield return Seconds(1.5f); GateInput.Hold(Key.W, false); var pIn = pl.transform.position;
                GateInput.Hold(Key.S, true); yield return Seconds(1.5f); GateInput.Hold(Key.S, false); yield return Frames(4);
                float back = Vector3.Distance(Flat3(pl.transform.position), Flat3(pIn));
                Check(back > 0.8f && pl.transform.position.y > Gd(pl.transform.position) - 0.3f, $"10: no wedge: walked into the corner's inner angle (pole + two arms), then back out {back:0.0} m");
                // from the ground he cannot step up onto a 0.875 m top (no jump in the walker): logged
                var foot = Cell(0f, 3.8f); pl.Place(foot + Vector3.up * 0.2f, S.Yaw); yield return Frames(6);
                yield return GateInput.LookAt(cam, Cell(0f, 7f) + Vector3.up * 1f, 2f);
                GateInput.Hold(Key.W, true); yield return Seconds(1.5f); GateInput.Hold(Key.W, false); yield return Frames(4);
                Debug.Log($"LOOPC GRID2 from the ground into the run: he is {pl.transform.position.y - Gd(pl.transform.position):0.00} m over the ground at {Vector3.Distance(Flat3(pl.transform.position), Flat3(P(0, 5).transform.position)):0.00} m from the piece (step-up {0.4f} m, no jump)");
            }

            // ===== 11. the rush gnaws one piece of the run out; its neighbours re-shape =====
            {
                var me = Cell(0f, 3.6f); pl.Place(me + Vector3.up * 0.2f, S.Yaw); yield return Frames(6);
                yield return GateInput.LookAt(cam, Cell(0f, 12f) + Vector3.up * 1f, 2f); g.Hold(GridBuild.Piece.None); yield return Frames(2);
                var run = Enumerable.Range(-2, 5).Select(x => P(x, 5)).ToList(); var before = run.Select(w => w.ShapeName).ToList();
                int ver0 = BreakCells.Version; float gn0 = GunDummy.Gnaws;
                gun.SetRush(true); gun.GateRushNow(); yield return Frames(3);
                float tr = Time.time; bool crackShot = false;
                while (Time.time - tr < 80f && !run.Any(w => w.Stage >= 3))
                {
                    var hit = run.OrderByDescending(w => w.DamageTaken).First();
                    if (!crackShot && hit.Stage == 2) { crackShot = true; Shot("grid2_9_cracks", hit.Mid + rot * new Vector3(1.2f, 1.1f, -2.4f), hit.Mid, "GRID-2: a piece of the run gnawed: leaning, cracked"); }
                    gun.GateHeal(); yield return null;
                }
                var broke = run.FirstOrDefault(w => w.Stage >= 3);
                gun.SetRush(false); yield return Frames(4);
                if (broke)
                {
                    var l = P(broke.K.x - 1, 5); var r = P(broke.K.x + 1, 5);
                    Check(!broke.Blocking && !broke.Solid && BreakCells.Version > ver0 && GunDummy.Gnaws > gn0 && (l == null || l.ShapeName == "end" && l.HasPole) && (r == null || r.ShapeName == "end" && r.HasPole),
                        $"11: the rush gnawed piece ({broke.K.x},5) of the run out in {Time.time - tr:0} s ({GunDummy.Gnaws - gn0:0} gnaw-seconds): run was [{string.Join(", ", before)}], now [{string.Join(", ", run.Select(w => w.Blocking ? w.ShapeName + (w.HasPole ? "+pole" : "") : "BROKEN"))}]: its neighbours re-shaped to ends with poles");
                    yield return Still("grid2_9_gap", broke.transform.position, rot * new Vector3(1.4f, 0f, -4f), "GRID-2: one piece of the run gnawed out: a stump, the neighbours re-shaped to ends (poles back)");
                    Check(LoopGun.Has("fist_thud_wood") && LoopGun.Has("wood_crack"), "11: heard: fist_thud_wood as they gnaw, wood_crack at each stage, wood_crack + log_drop_snow when it breaks");
                    g.Hold(GridBuild.Piece.Wall); var at = broke.transform.position + Vector3.up * 0.15f; pl.Place(Cell(broke.K.x, 3.4f) + Vector3.up * 0.2f, S.Yaw); yield return Frames(6);
                    yield return GateInput.LookAt(cam, at, 0.8f); yield return Frames(3); int s0 = inv.Inv.CountOf("stick");
                    GridBuild.GateRight = true; yield return Frames(4);
                    Check(!S.Walls.Contains(broke) && inv.Inv.CountOf("stick") == s0, $"11: right mouse clears the broken stump (no sticks back for a broken piece): '{g.LastLine}'");
                }
                else Check(false, $"11: no piece of the run broke in {Time.time - tr:0} s ({GunDummy.Gnaws - gn0:0} gnaw-seconds)");
            }
            var sn = o.Snow; int windN = sn ? sn.ExtraWalls.Count(c => c && c.GetComponentInParent<GridWall>()) : -1;
            Debug.Log($"LOOPC GRID2 {fromTops} pieces set standing on a wall top (gate-placed there)");
            Debug.Log($"LOOPC GRID2 the wind: {windN} wall boxes in SnowRig.ExtraWalls (share 1) over {S.Walls.Count(w => w && w.Blocking)} standing pieces; {g.Hanging(S)} hanging; sticks {sticks0} -> {inv.Inv.CountOf("stick")}");
            g.Hold(GridBuild.Piece.None); Time.captureFramerate = 0;
            Done();
        }
    }
}
