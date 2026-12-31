using System.Collections;
using System.Collections.Generic;
using System.IO;
using GE.Survival.Loop.Grid;
using GE.Survival.Terrain;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.Loop.EditorTools
{
    // BUILD-1 step 4, stills for the director's page (not a check of the game): columns on a slope of the seeded land, with floors on their tops.
    // The pictures go OUTSIDE git (-stillDir). Batch mode with the graphics card, no window.
    //   Unity -batchmode -executeMethod GE.Survival.Loop.EditorTools.LoopTools.GridColumnStills -gridSeed 19 -stillDir <folder>
    public static partial class LoopTools
    {
        static bool rockMode;
        /// <summary>BUILD-1: at the same slope, the refusal of a piece inside a rock, with one still of the red ghost (-gridSeed, -stillDir)</summary>
        public static void GridRockStills() { rockMode = true; GridColumnStills(); }
        public static void GridColumnStills()
        {
            int seed = 19; var args = System.Environment.GetCommandLineArgs(); int ai = System.Array.IndexOf(args, "-gridSeed");
            if (ai >= 0 && ai + 1 < args.Length) int.TryParse(args[ai + 1], out seed);
            int di = System.Array.IndexOf(args, "-stillDir"); string dir = di >= 0 && di + 1 < args.Length ? args[di + 1] : Path.Combine(Path.GetTempPath(), "grid-column-stills");
            GateGo(GridColumnStillsRun(seed, dir), "Assets/_Survival/LoopScene/Scenes/Survival_Loop.unity", () =>
            { foreach (var id in AssetDatabase.FindAssets("t:TerrainSettings")) { var ts = AssetDatabase.LoadAssetAtPath<TerrainSettings>(AssetDatabase.GUIDToAssetPath(id)); ts.newSeedEachPlay = false; ts.seed = seed; EditorUtility.SetDirty(ts); } });
        }

        static IEnumerator GridColumnStillsRun(int seed, string dir)
        {
            float t = Time.time;
            while ((W == null || !W.Ready || I == null || I.Inv == null || O == null || O.Valley == null || O.Valley.Ground == null || !O.Valley.Player) && Time.time - t < 240f) yield return null;
            if (W == null || !W.Ready || I == null || O == null || O.Valley == null) { Check(false, $"seed {seed}: the seeded world did not come up"); Done(); yield break; }
            var o = O; var gd = o.Valley.Ground; var pl = o.Valley.Player; Time.captureFramerate = 30; yield return Seconds(4f);
            var g = Object.FindAnyObjectByType<GridBuild>(); if (!g) g = W.gameObject.AddComponent<GridBuild>();
            yield return Seconds(3f);
            Directory.CreateDirectory(dir); var notes = new List<string> { $"BUILD-1 step 4, stills of columns on a slope, seed {seed}, the switch grid.frame on. The builder was added to the seeded scene by the tool; the pieces were set by the builder's own calls (the same rule the mouse asks), not paid." };
            var cam = o.Valley.Camera;
            void Shot(string name, Vector3 from, Vector3 to, string what) { GridStill(cam.Cam, from, to, Path.Combine(dir, name)); notes.Add($"{name}: {what}"); }

            // a steady slope within 80 m of the start: about 1.2 m of fall over 4 m, in the direction it falls most
            var home = pl.transform.position; float H(float x, float z) => gd.SurfaceHeight(x, z); Vector3 at = home, down = Vector3.forward; float best = float.MaxValue;
            for (float x = home.x - 80f; x <= home.x + 80f; x += 4f) for (float z = home.z - 80f; z <= home.z + 80f; z += 4f)
                {
                    if (!gd.Contains(x - 10f, z - 10f) || !gd.Contains(x + 10f, z + 10f)) continue;
                    for (int a = 0; a < 8; a++)
                    {
                        var d = Quaternion.Euler(0f, a * 45f, 0f) * Vector3.forward; float h0 = H(x, z), h2 = H(x + d.x * 2f, z + d.z * 2f), h4 = H(x + d.x * 4f, z + d.z * 4f);
                        if (float.IsNaN(h0) || float.IsNaN(h4)) continue;
                        float fall = h0 - h4, bend = Mathf.Abs((h0 + h4) * 0.5f - h2), side = Mathf.Abs(H(x + d.z * 2f, z - d.x * 2f) - H(x - d.z * 2f, z + d.x * 2f));
                        float score = Mathf.Abs(fall - 1.2f) + bend * 2f + side * 0.5f;
                        if (fall > 0.6f && score < best) { best = score; at = new Vector3(x, h0, z); down = d; }
                    }
                }
            float fallAt = at.y - H(at.x + down.x * 4f, at.z + down.z * 4f);
            notes.Add($"The place: ({at.x:0}, {at.z:0}), {(at - home).magnitude:0} m from the start; the ground falls {fallAt:0.00} m over 4 m.");
            Check(best < float.MaxValue, $"seed {seed}: a slope was found ({fallAt:0.00} m of fall over 4 m)");
            if (best == float.MaxValue) { File.WriteAllLines(Path.Combine(dir, "stills.txt"), notes); Done(); yield break; }
            FrameSwitchSet(true); yield return Frames(3);
            float yaw = Mathf.Atan2(-down.z, down.x) * Mathf.Rad2Deg; // the slab's +x runs downhill
            var A = g.SetSlab(at, yaw, g.slabR); yield return Frames(3);
            if (rockMode)
            {
                notes[0] = $"BUILD-1, no piece inside a rock or through a trunk, seed {seed}, the switch grid.frame on, the same slope as the column stills. Asked by the builder's own rule; nothing is set but the slabs.";
                // the six squares of the column stills, asked again
                foreach (var k in new[] { new Vector2Int(1, 0), new Vector2Int(2, 0), new Vector2Int(3, 0), new Vector2Int(1, 1), new Vector2Int(2, 1), new Vector2Int(3, 1) })
                { string w1 = "", w2 = ""; bool ok = A.Cells.ContainsKey(k) && (g.ColumnOk(A, k, GridBuild.Piece.Column, out _, out _, out w1) || g.ColumnOk(A, k, GridBuild.Piece.ColumnTall, out _, out _, out w2)); notes.Add($"the column stills' square {k}: {(ok ? "a column goes" : "no column: " + (w2 != "" ? w2 : w1))}"); }
                // the rock nearest the place, a slab beside it, every square of that slab asked for a wall piece
                GE.Survival.Items.ItemThing rock = null; float rd = float.MaxValue; int rocks = 0;
                foreach (var th in Object.FindObjectsByType<GE.Survival.Items.ItemThing>(FindObjectsSortMode.None))
                { if (!th || !th.gameObject.activeInHierarchy || !GE.Survival.Items.ItemShapes.IsRock(th.Id) || !th.GetComponentInChildren<Collider>()) continue; rocks++; float d = (th.transform.position - at).magnitude; if (d < rd) { rd = d; rock = th; } }
                Check(rock != null, $"seed {seed}: a rock of the land is near the place ({rocks} rocks in the scene, the nearest {rd:0.0} m off)");
                if (rock == null) { File.WriteAllLines(Path.Combine(dir, "stills.txt"), notes); Done(); yield break; }
                var rb = rock.GetComponentInChildren<Collider>().bounds; var rp = rb.center; var away = Vector3.ProjectOnPlane(at - rp, Vector3.up); if (away.sqrMagnitude < 0.01f) away = Vector3.forward; away.Normalize();
                var bAt = rp + away * (Mathf.Max(rb.extents.x, rb.extents.z) + 1.5f); bAt.y = H(bAt.x, bAt.z);
                var B = g.SetSlab(bAt, 0f, g.slabR); yield return Frames(3);
                int inRock = 0, free = 0, edgeFree = 0; Vector2Int kIn = default; float kd = float.MaxValue; var refused = new HashSet<Vector2Int>();
                foreach (var kv in B.Cells) { g.PieceOk(B, kv.Key, g.Foot(B, kv.Key), out string w); if (w == GridBuild.InRockWhy) { inRock++; refused.Add(kv.Key); float d = Vector3.ProjectOnPlane(g.CellWorld(B, kv.Key) - rp, Vector3.up).magnitude; if (d < kd) { kd = d; kIn = kv.Key; } } }
                foreach (var kv in B.Cells) { if (refused.Contains(kv.Key)) continue; g.PieceOk(B, kv.Key, g.Foot(B, kv.Key), out string w); if (w == GridBuild.InRockWhy) continue; free++; foreach (var d4 in new[] { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right }) if (refused.Contains(kv.Key + d4)) { edgeFree++; break; } }
                string wc = ""; bool colNo = false; foreach (var kc in refused) { if (colNo) break; foreach (var pc in new[] { GridBuild.Piece.Column, GridBuild.Piece.ColumnTall }) if (!g.ColumnOk(B, kc, pc, out _, out _, out string w3)) { if (w3 == GridBuild.InRockWhy) { colNo = true; wc = w3; break; } if (wc == "") wc = w3; } }
                // for the view: a refused square at the rock's edge (a free one beside it), the one farthest from the rock's middle, so the ghost is not hidden in the stone
                { float far = -1f; foreach (var kc in refused) { bool edge = false; foreach (var d4 in new[] { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right }) if (B.Cells.ContainsKey(kc + d4) && !refused.Contains(kc + d4)) edge = true; float d = Vector3.ProjectOnPlane(g.CellWorld(B, kc) - rp, Vector3.up).magnitude; if (edge && d > far) { far = d; kIn = kc; } } }
                notes.Add($"The rock: {rock.Id} at ({rp.x:0.0}, {rp.z:0.0}), {rd:0.0} m from the place, its box {rb.size.x:0.0} x {rb.size.y:0.0} x {rb.size.z:0.0} m. A slab {Vector3.ProjectOnPlane(bAt - rp, Vector3.up).magnitude:0.0} m from its middle.");
                notes.Add($"Of the slab's {B.Cells.Count} squares {inRock} are refused for a wall piece with \"{GridBuild.InRockWhy}\"; {free} are not refused for the rock, {edgeFree} of them right beside a refused one (a piece at the rock's edge still goes; grid.rock_allow_m = {HammerSettings.Live.rockAllowM:0.00}).");
                Check(inRock > 0 && edgeFree > 0, $"seed {seed}: squares inside the rock are refused ({inRock}) and squares right beside them are not ({edgeFree})");
                Check(colNo && wc == GridBuild.InRockWhy, $"seed {seed}: a column is refused in the rock too, on one of the refused squares ('{wc}')");
                FrameSwitchSet(false); yield return Frames(2); bool offOk = inRock > 0 && (g.PieceOk(B, kIn, g.Foot(B, kIn), out string wOff) || wOff != GridBuild.InRockWhy); FrameSwitchSet(true); yield return Frames(2);
                Check(offOk, $"seed {seed}: with the switch off the rock is not asked, as before");
                // his own view: a wall piece held, the crosshair on the refused square
                var packR = I.Inv; if (packR.CountOf(GridBuild.HammerId) == 0) packR.Add(GridBuild.HammerId, GridBuild.HammerId);
                int hs = -1; for (int i = 0; i < packR.Slots.Length; i++) if (!packR.Slots[i].Empty && packR.Slots[i].Id == GridBuild.HammerId) hs = i;
                var cIn = g.CellWorld(B, kIn); cIn.y = H(cIn.x, cIn.z); var outR = Vector3.ProjectOnPlane(cIn - rp, Vector3.up).normalized; var standR = cIn + outR * 3f; standR.y = H(standR.x, standR.z);
                pl.Place(standR + Vector3.up * 0.2f, 0f); yield return Seconds(1.5f); I.Select(hs); yield return Frames(4);
                bool inOnR = GateInput.On; if (!inOnR) { GateInput.Begin(); yield return null; yield return null; } GE.Survival.Core.CursorGate.Driven = true; GridBuild.GateLocked = true;
                g.Hold(GridBuild.Piece.Wall); yield return GateInput.LookAt(cam, cIn + Vector3.up * 0.1f, 1f, 240); yield return Seconds(0.6f);
                bool red = !g.AimOk && g.AimWhy == GridBuild.InRockWhy; string line = g.BuildLine;
                GE.Survival.Core.CursorGate.Driven = false; GridBuild.GateLocked = false; if (!inOnR) GateInput.End();
                Check(g.HammerInHand && red, $"seed {seed}: his view, a wall piece held, the crosshair on the square in the rock: refused ('{g.AimWhy}', aimed at {g.AimK}, looked for {kIn})");
                Shot("rock_1_red_ghost.png", cam.Cam.transform.position, cam.Cam.transform.position + cam.Cam.transform.forward * 5f, $"his own view, a wall piece in the hammer, the crosshair on a square inside the rock: the ghost is red. The game's line: \"{line}\"");
                Shot("rock_2_side.png", cIn + Quaternion.Euler(0f, 50f, 0f) * outR * 5f + Vector3.up * 2.5f, cIn + Vector3.up * 0.5f, "the same from the side");
                File.WriteAllLines(Path.Combine(dir, "stills.txt"), notes); Debug.Log("LOOPC GRIDSTILL notes:\n" + string.Join("\n", notes)); Done(); yield break;
            }
            int cols = 0, floors = 0; var said = new List<string>();
            foreach (var k in new[] { new Vector2Int(1, 0), new Vector2Int(2, 0), new Vector2Int(3, 0), new Vector2Int(1, 1), new Vector2Int(2, 1), new Vector2Int(3, 1) })
            {
                if (!A.Cells.ContainsKey(k)) { said.Add($"{k}: no such square"); continue; }
                GridWall col = null; string why = ""; int lv = 0; float sink = 0f; var used = GridBuild.Piece.Column;
                foreach (var p in new[] { GridBuild.Piece.Column, GridBuild.Piece.ColumnTall }) if (!col && g.ColumnOk(A, k, p, out lv, out sink, out why)) { col = g.SetColumn(A, k, p); used = p; }
                if (!col) { said.Add($"{k}: no column: {why}"); continue; }
                cols++; yield return Frames(2);
                float earth = g.EarthLo(A, k), snow = H(col.transform.position.x, col.transform.position.z) - earth;
                bool fOk = g.FloorOk(A, k, lv + 2, g.BaseY(A, k, lv + 2), out string whyF); if (fOk && g.SetFloor(A, k, lv + 2, g.BaseY(A, k, lv + 2))) floors++;
                said.Add($"{k}: {(used == GridBuild.Piece.Column ? "1 m" : "2 m")} column, top {col.Top.y - A.Level0:0.00} m over the build's level, foot {sink:0.00} m sunk to the earth (snow {snow:0.00} m deep there){(fOk ? ", a floor on its top" : $", no floor: {whyF}")}");
            }
            yield return Seconds(4f); // the materials load
            notes.Add($"Set: {cols} columns, {floors} floors on their tops."); notes.AddRange(said);
            Check(cols >= 3 && floors >= 3, $"seed {seed}: {cols} columns stand on the slope with {floors} floors on their tops");
            var mid = g.CellWorld(A, new Vector2(2f, 0.5f)); mid.y = A.Level0 + 0.2f; var sideDir = new Vector3(-down.z, 0f, down.x);
            Shot("step4_columns_1_side.png", mid + sideDir * 7f + Vector3.up * 1.2f, mid, "from the side: the slab uphill (left or right), the columns going down the slope, their tops level, floors on them");
            Shot("step4_columns_2_below.png", mid + down * 8f + sideDir * 2.5f + Vector3.up * 0.3f, mid, "from below, looking up the slope: how far the columns reach down to the ground");
            Shot("step4_columns_3_above.png", mid - down * 6f + sideDir * 3f + Vector3.up * 4f, mid, "from above, uphill: the floors as a deck out over the slope");

            // his own view with the ghost: the hammer in the hand, the 2 m column held, the crosshair on the next free square
            var pack = I.Inv; if (pack.CountOf(GridBuild.HammerId) == 0) pack.Add(GridBuild.HammerId, GridBuild.HammerId);
            int hslot = -1; for (int i = 0; i < pack.Slots.Length; i++) if (!pack.Slots[i].Empty && pack.Slots[i].Id == GridBuild.HammerId) hslot = i;
            var next = new Vector2Int(2, -1); var stand = g.CellWorld(A, new Vector2(0.5f, -3.5f)); stand.y = H(stand.x, stand.z);
            pl.Place(stand + Vector3.up * 0.2f, 0f); yield return Seconds(1.5f);
            I.Select(hslot); yield return Frames(4);
            bool inOn = GateInput.On; if (!inOn) { GateInput.Begin(); yield return null; yield return null; } GE.Survival.Core.CursorGate.Driven = true; GridBuild.GateLocked = true; /* no window in batch mode: the mouse turns the camera only with these */
            foreach (var p in new[] { GridBuild.Piece.ColumnTall, GridBuild.Piece.Column })
            {
                g.Hold(p); var c = g.CellWorld(A, next); c.y = H(c.x, c.z);
                yield return GateInput.LookAt(cam, c + Vector3.up * 0.1f, 1f, 240); yield return Seconds(0.6f);
                if (g.AimOk) break;
            }
            GE.Survival.Core.CursorGate.Driven = false; GridBuild.GateLocked = false; if (!inOn) GateInput.End();
            Check(g.HammerInHand && g.GhostColumn, $"seed {seed}: his view: the hammer in the hand, the column's ghost on the next square (fits: {g.AimOk}; '{g.AimWhy}')");
            Shot("step4_columns_4_ghost.png", cam.Cam.transform.position, cam.Cam.transform.position + cam.Cam.transform.forward * 5f, $"his own view, the {(g.Holding == GridBuild.Piece.ColumnTall ? "2 m" : "1 m")} column in the hammer, the crosshair on the next square: the ghost ({(g.AimOk ? "green: it fits" : "red: " + g.AimWhy)}). The game's line: \"{g.BuildLine}\"");
            File.WriteAllLines(Path.Combine(dir, "stills.txt"), notes);
            Debug.Log("LOOPC GRIDSTILL notes:\n" + string.Join("\n", notes));
            Done();
        }
    }
}
