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
