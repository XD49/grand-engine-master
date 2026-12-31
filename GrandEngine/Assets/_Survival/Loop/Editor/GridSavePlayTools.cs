using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.Loop.BuildPlay;
using GE.Survival.Loop.Grid;
using GE.Survival.Loop.GunPlay;
using GE.Survival.Terrain;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.Loop.EditorTools
{
    // BUILD-1 step 2 (switch grid.frame): the builds in the save. Two checks, both without a window.
    //   GridSaveGate, on Survival_GridPlay (fixed ground): two builds (one frame build, one of today) with a stack, a floor, a
    //     stair, a box, a hurt piece and a broken one are written to numbers, cleared, and set again: every piece, its square,
    //     level, health and place must be the same, and the numbers written again the same to the bit. Then the file beside the
    //     debug save, a file of another save, and numbers of another version.
    //   GridSaveWorldGate, on Survival_Loop (the seeded, moving land; -gridSeed N, default 1): the builder is NOT in that scene
    //     today, so the check adds it. Builds are saved with the game's own save (OneRig.SaveDebug) and loaded; the switch off:
    //     no builds in the save and a load leaves what stands alone, as today; a save made with the switch on loaded with it off;
    //     and the land page under a build leaving the window and coming back.
    //   Unity -batchmode -nographics -projectPath . -executeMethod GE.Survival.Loop.EditorTools.LoopTools.GridSaveGate
    //   Unity -batchmode -nographics -projectPath . -executeMethod GE.Survival.Loop.EditorTools.LoopTools.GridSaveWorldGate -gridSeed 19
    public static partial class LoopTools
    {
        public static void GridSaveGate() => GateGo(GridSaveRun(), GridPlayScenePath, MakeGridPlay);
        public static void GridSaveWorldGate()
        {
            int seed = 1; var args = System.Environment.GetCommandLineArgs(); int ai = System.Array.IndexOf(args, "-gridSeed");
            if (ai >= 0 && ai + 1 < args.Length) int.TryParse(args[ai + 1], out seed);
            GateGo(GridSaveWorldRun(seed), "Assets/_Survival/LoopScene/Scenes/Survival_Loop.unity", () =>
            { foreach (var id in AssetDatabase.FindAssets("t:TerrainSettings")) { var ts = AssetDatabase.LoadAssetAtPath<TerrainSettings>(AssetDatabase.GUIDToAssetPath(id)); ts.newSeedEachPlay = false; ts.seed = seed; EditorUtility.SetDirty(ts); } }); // dirty, never saved (as LogSideGate)
        }

        // what stands, in a fixed order: a line of words per build and piece (what must be the same to the letter) and its numbers (places, health)
        sealed class GridShot { public readonly List<string> Keys = new List<string>(); public readonly List<float> Nums = new List<float>(); public readonly List<string> NumOf = new List<string>(); public int Builds, Pieces; }
        static string gridWorst = "";
        static GridShot GridLook(GridBuild g)
        {
            var blocks = new List<(string key, List<(string k, float[] n)> lines, float[] n)>();
            foreach (var s in g.Slabs)
            {
                var l = new List<(string k, float[] n)>();
                foreach (var w in s.Walls) if (w) { var p = w.transform.position; l.Add(($"{(w.Stair ? "stair" : "wall")} {w.K} level {w.Level} face {(w.Stair ? w.Face : -1)} stage {w.Stage} grounded {w.Grounded} high {w.High}", new[] { w.Hp, w.MaxHp, p.x, p.y, p.z })); }
                foreach (var f in s.Floors) if (f && f.Standing) { var p = f.transform.position; l.Add(($"floor {f.K} level {f.Level} dist {f.Dist}", new[] { f.TopY, p.x, p.y, p.z })); }
                foreach (var b in g.Boxes) if (b.S == s && b.C != null) { var p = b.Root.position; l.Add(($"box {b.C.K} on {(b.On ? b.On.Level : -1)} holds {b.Mags}/{b.Shells}/{b.Rifle}", new[] { p.x, p.y, p.z })); }
                l.Sort((x, y) => string.CompareOrdinal(x.k, y.k));
                blocks.Add(($"build at {Mathf.Round(s.At.x * 2f) / 2f:0.0},{Mathf.Round(s.At.z * 2f) / 2f:0.0} frame {s.Frame} squares {s.Cells.Count}", l, new[] { s.At.x, s.At.y, s.At.z, s.Yaw, s.R, s.Level0 }));
            }
            blocks.Sort((x, y) => string.CompareOrdinal(x.key, y.key));
            var shot = new GridShot { Builds = blocks.Count };
            foreach (var b in blocks) { shot.Keys.Add(b.key); shot.Nums.AddRange(b.n); for (int q = 0; q < b.n.Length; q++) shot.NumOf.Add(b.key + " #" + q); foreach (var (k, n) in b.lines) { shot.Keys.Add("  " + k); shot.Nums.AddRange(n); for (int q = 0; q < n.Length; q++) shot.NumOf.Add(k + " #" + q); shot.Pieces++; } }
            return shot;
        }
        // "" when the same; else the first line that differs. off: the largest difference of a number (m, or health)
        // A piece's place in the scene is read back from Unity's transform, a child of its build: set twice from the same kept numbers it can differ in the last
        // digit of a float (seen: 0.27000013 and 0.27). So "exact" means: every kept number (health, full health, a floor's height, the build's own place, turn,
        // size and level) to the bit, and a piece's place in the scene within 2 thousandths of a millimetre. The kept numbers themselves are also compared bit for bit.
        static float gridOffKept;
        static bool GridScenePlace(string label)
        {
            int h = label.LastIndexOf(" #"); if (h < 0) return false; int q = int.Parse(label.Substring(h + 2));
            return label.StartsWith("box") || ((label.StartsWith("wall") || label.StartsWith("stair")) && q >= 2) || (label.StartsWith("floor") && q >= 1);
        }
        static string GridSame(GridShot a, GridShot b, out float off)
        {
            off = 0f;
            if (a.Keys.Count != b.Keys.Count) return $"{a.Keys.Count} lines then, {b.Keys.Count} now";
            for (int i = 0; i < a.Keys.Count; i++) if (a.Keys[i] != b.Keys[i]) return $"then \"{a.Keys[i].Trim()}\", now \"{b.Keys[i].Trim()}\"";
            if (a.Nums.Count != b.Nums.Count) return "not the same numbers";
            gridWorst = ""; gridOffKept = 0f; for (int i = 0; i < a.Nums.Count; i++) { float d = Mathf.Abs(a.Nums[i] - b.Nums[i]); if (!GridScenePlace(a.NumOf[i]) && d > gridOffKept) gridOffKept = d; if (d > off) { off = d; gridWorst = $"{a.NumOf[i]}: {a.Nums[i].ToString("R", CultureInfo.InvariantCulture)} then, {b.Nums[i].ToString("R", CultureInfo.InvariantCulture)} now"; } }
            return off < 0.0005f ? "" : $"a number is {off:0.0000} off";
        }
        static void GridSaveSameCheck(string what, GridShot then, GridBuild g, bool exact = false)
        {
            var now = GridLook(g); string d = GridSame(then, now, out float off);
            Check(d == "" && (!exact || (gridOffKept == 0f && off <= 0.000002f)), $"{what}: {now.Builds} builds, {now.Pieces} pieces, every one the same as it stood; kept numbers differ by {gridOffKept.ToString("0.0########", CultureInfo.InvariantCulture)}, the largest difference of a place in the scene {off.ToString("0.0########", CultureInfo.InvariantCulture)}{(d == "" ? "" : "  (" + d + ")")}{(off > 0f ? "  [largest: " + gridWorst + "]" : "")}");
        }

        // a frame build and a build of today with every kind of piece; returns how many pieces went in
        static int GridSaveBuild(GridBuild g, Vector3 atA, Vector3 atB, out GridBuild.Slab A, out GridBuild.Slab B)
        {
            int n = 0;
            FrameSwitchSet(true);
            A = g.SetSlab(atA, 20f, g.slabR);
            var ok = new List<Vector2Int>(); foreach (var k in A.Cells.Keys.OrderBy(k => k.sqrMagnitude).ThenBy(k => k.x).ThenBy(k => k.y)) if (k != Vector2Int.zero && g.Foot(A, k) == 0 && g.PieceOk(A, k, 0, out _)) ok.Add(k);
            if (ok.Count >= 1) { g.SetWall(A, ok[0], 0); g.SetWall(A, ok[0], 2); n += 2; var top = g.BaseY(A, ok[0], 4); if (g.FloorOk(A, ok[0], 4, top, out _)) { g.SetFloor(A, ok[0], 4, top); n++; } foreach (var d in GridWall.D4) if (g.FloorOk(A, ok[0] + d, 4, top, out _)) { g.SetFloor(A, ok[0] + d, 4, top); n++; break; } }
            if (ok.Count >= 2) { var w = g.SetWall(A, ok[1], 0); w.Damage(w.MaxHp * 0.45f); n++; }
            if (ok.Count >= 3) { var w = g.SetWall(A, ok[2], 0); g.SetWall(A, ok[2], 2); w.Damage(w.MaxHp * 3f); n += 2; } // the lower one broken: the one on it drops
            if (ok.Count >= 4 && g.StairOk(A, ok[3], 0, out _)) { g.SetWall(A, ok[3], 0, Mathf.Max(0, g.FaceFor(A, ok[3], 0))); n++; }
            if (ok.Count >= 5 && A.Cells.TryGetValue(ok[4], out var cb)) { var b = g.SetBox(A, cb); b.Mags = 3; b.Shells = 1; b.Rifle = 7; n++; }
            FrameSwitchSet(false);
            B = g.SetSlab(atB, -35f, g.slabR);
            var okB = new List<Vector2Int>(); foreach (var k in B.Cells.Keys.OrderBy(k => k.sqrMagnitude).ThenBy(k => k.x).ThenBy(k => k.y)) if (k != Vector2Int.zero && g.PieceOk(B, k, 0, out _)) okB.Add(k);
            if (okB.Count >= 1) { g.SetWall(B, okB[0], 0); g.SetWall(B, okB[0], 1); n += 2; var top = g.BaseY(B, okB[0], 2); if (g.FloorOk(B, okB[0], 2, top, out _)) { g.SetFloor(B, okB[0], 2, top); n++; } }
            if (okB.Count >= 2) { var w = g.SetWall(B, okB[1], 0); w.Damage(w.MaxHp * 0.8f); n++; }
            FrameSwitchSet(true);
            return n;
        }

        // Found by these checks (31 Dec): on the grid pad under the runner the falling snow's look (Weather/Look/SnowIntensity.cs, home's) gets a place that is not
        // a number, every frame: 'transform.position assign attempt for <a snow object>', an assertion in its turn, and 'Invalid worldAABB' for its snow objects.
        // The trunk's own grid checks log the same. Those errors are counted apart and left out of a check's count only when nothing of a build is out of bounds;
        // every other error still fails the check.
        static int padSnow; static string padOther = "";
        static void PadSnowLog(string m, string st, LogType ty)
        {
            if (ty != LogType.Error && ty != LogType.Exception && ty != LogType.Assert) return;
            bool snow = m.StartsWith("Invalid worldAABB") || m.StartsWith("Invalid localAABB") || (st ?? "").Contains("WeatherLook.SnowIntensity")
                || (m.StartsWith("transform.position assign attempt for '") && m.ToLowerInvariant().Contains("snow"))
                || (padSnow > 0 && m.Contains("CompareApproximately(SqrMagnitude(result)"));
            if (snow) padSnow++; else if (padOther == "") padOther = m;
        }
        static void PadSnowStart() { padSnow = 0; padOther = ""; Application.logMessageReceived -= PadSnowLog; Application.logMessageReceived += PadSnowLog; }
        static void PadSnowEnd(GridBuild g)
        {
            Application.logMessageReceived -= PadSnowLog;
            var far = new List<string>(); bool ours = false;
            foreach (var tr in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None))
            {
                var q = tr.position; if (!(float.IsNaN(q.x) || float.IsNaN(q.y) || float.IsNaN(q.z) || q.sqrMagnitude > 1e10f)) continue;
                bool mine = tr.GetComponentInParent<GridWall>() || tr.GetComponentInParent<GridFloor>() || g.Slabs.Any(sl => sl.Root && tr.IsChildOf(sl.Root)) || g.Boxes.Any(bx => bx.Root && tr.IsChildOf(bx.Root));
                ours |= mine; if (far.Count < 6) far.Add($"{tr.name}{(tr.parent ? " under " + tr.root.name : "")}{(mine ? " (OF A BUILD)" : "")}");
            }
            Debug.Log($"LOOPC PADSNOW the pad's snow out of bounds: {padSnow} of {errors} errors logged (first other error: {(padOther == "" ? "none" : padOther)}); out of bounds now: {(far.Count == 0 ? "nothing" : string.Join("; ", far))}");
            Check(!ours, "nothing of a build is out of bounds");
            if (!ours) errors -= Mathf.Min(errors, padSnow);
        }

        static IEnumerator GridSaveRun()
        {
            PadSnowStart();
            float t = Time.time; LoopGun gun = null; GridBuild g = null; BuildPlayRules bp = null;
            while ((W == null || !W.Ready || I == null || I.Inv == null || (bp = Object.FindAnyObjectByType<BuildPlayRules>()) == null || bp.Relaid < 3 || (gun = Object.FindAnyObjectByType<LoopGun>()) == null || !gun.Ready || (g = Object.FindAnyObjectByType<GridBuild>()) == null) && Time.time - t < 60f) yield return null;
            if (g == null || gun == null) { Check(false, "the grid pad did not come up"); Done(); yield break; }
            var o = O; var pl = o.Valley.Player; gun.SetRush(false); Time.captureFramerate = 30; yield return Seconds(2f);
            Vector3 On(float x, float z) => new Vector3(x, o.Valley.Ground.SurfaceHeight(x, z), z);
            pl.Place(On(0f, -30f) + Vector3.up * 0.2f, 0f); yield return Frames(4);
            yield return Seconds(4f);

            int n = GridSaveBuild(g, On(12f, -12f), On(-12f, -12f), out var A, out var B); yield return Seconds(2f);
            var then = GridLook(g);
            Check(A.Frame && !B.Frame && then.Builds == 2 && then.Pieces >= 9, $"two builds stand: a frame build and a build of today, {then.Pieces} pieces ({n} set, the broken ones' stumps counted)");
            Check(then.Keys.Any(k => k.Contains("stage 3")) && then.Keys.Any(k => k.Contains("stage 1") || k.Contains("stage 2")) && then.Keys.Any(k => k.Contains("stair")) && then.Keys.Any(k => k.Contains("box")) && then.Keys.Any(k => k.Contains("dist 1")),
                "among them: a broken piece, a hurt one, a stair, an ammo box with 3 / 1 / 7 in it, a floor one step from a wall top");

            // ---- to numbers, cleared, and back ----
            var a1 = g.Capture(Vector3.zero);
            g.ClearBuilds(); yield return Frames(3);
            Check(g.Slabs.Count == 0 && g.Boxes.Count == 0 && Object.FindObjectsByType<GridWall>(FindObjectsSortMode.None).Length == 0, "cleared: no build, no piece, no box left in the scene");
            int back = g.Restore(a1, Vector3.zero, out string why); yield return Seconds(2f);
            Check(back == 2 && why == "", $"the numbers set {back} builds again{(why == "" ? "" : " (" + why + ")")}");
            GridSaveSameCheck("after the load", then, g, exact: true);
            var a2 = g.Capture(Vector3.zero);
            Check(a1.SequenceEqual(a2), $"written again: {a2.Length} numbers, the same to the bit as the first time ({a1.Length})");
            Check(g.Hanging(g.Slabs[0]) == 0 && g.Hanging(g.Slabs[1]) == 0, "nothing hangs after the load: every piece is held as it was");

            // ---- the file beside a save ----
            string dir = Path.Combine(Application.temporaryCachePath, "grid_save_gate"); Directory.CreateDirectory(dir); string save = Path.Combine(dir, "one.sav");
            File.WriteAllText(save, "the debug save would be here");
            string said = g.SaveBuilds(save);
            Check(said.StartsWith("2 build") && File.Exists(GridBuild.BuildsPath(save)), $"the builds file beside the save: \"{said}\", {new FileInfo(GridBuild.BuildsPath(save)).Length} bytes");
            foreach (var w in g.Slabs[0].Walls.ToArray()) if (w) w.Damage(w.MaxHp * 3f);
            g.SetSlab(On(0f, 12f), 0f, g.slabR); yield return Seconds(1.5f);
            Check(GridSame(then, GridLook(g), out _) != "", "then one build is smashed and a third one set: not what was saved");
            said = g.LoadBuilds(save); yield return Seconds(2f);
            Check(said.StartsWith("2 build"), $"the file loaded: \"{said}\"");
            GridSaveSameCheck("after the file's load", then, g, exact: true);
            File.SetLastWriteTimeUtc(save, File.GetLastWriteTimeUtc(save).AddSeconds(30));
            g.Slabs[0].Walls.First(w => w && w.Blocking).Damage(1f); var hurt = GridLook(g);
            said = g.LoadBuilds(save); yield return Seconds(1f);
            Check(said.Contains("older save") && GridSame(hurt, GridLook(g), out _) == "", $"a builds file of another save is not loaded: \"{said}\"");
            said = g.LoadBuilds(save + ".none"); Check(said.Contains("no builds file") && GridSame(hurt, GridLook(g), out _) == "", $"a save without a builds file: \"{said}\"");
            var a99 = (float[])a1.Clone(); a99[0] = 99f; int no = g.Restore(a99, Vector3.zero, out why);
            Check(no == -1 && why.Contains("version") && GridSame(hurt, GridLook(g), out _) == "", $"numbers of another version are refused, nothing set: \"{why}\"");
            // ---- F5 and F9 themselves: OneRig tells the builder (home's yes of 30 Dec) ----
            bool fixedG = !(o.Valley is IWindowSave wz && wz.Windowed); string f5 = Path.Combine(dir, "f5.sav"); var now5 = GridLook(g);
            string s5 = o.SaveDebug(f5);
            Check(fixedG && File.Exists(GridBuild.BuildsPath(f5)) && g.LastFileSay.Contains("build"), $"F5 with the switch on (fixed ground: {fixedG}): \"{s5}\", and the builder: \"{g.LastFileSay}\"");
            foreach (var w in g.Slabs[g.Slabs.Count - 1].Walls.ToArray()) if (w) w.Damage(w.MaxHp * 3f);
            yield return Frames(4); Check(GridSame(now5, GridLook(g), out _) != "", "then a build is smashed");
            string l5 = o.LoadDebug(f5); yield return Seconds(2f);
            string d5 = GridSame(now5, GridLook(g), out _); Check(d5 == "", $"F9 with the switch on brings the builds back as they stood: \"{l5}\", and the builder: \"{g.LastFileSay}\"{(d5 == "" ? "" : " [" + d5 + "]")}");
            FrameSwitchSet(false); string f6 = Path.Combine(dir, "f6.sav"); if (File.Exists(GridBuild.BuildsPath(f6))) File.Delete(GridBuild.BuildsPath(f6));
            string s6 = o.SaveDebug(f6); Check(File.Exists(f6) && !File.Exists(GridBuild.BuildsPath(f6)), $"F5 with the switch off writes no builds file: the save is today's (\"{s6}\")");
            FrameSwitchSet(false);
            PadSnowEnd(g);
            Done();
        }

        static IEnumerator GridSaveWorldRun(int seed)
        {
            float t = Time.time;
            while ((W == null || !W.Ready || I == null || I.Inv == null || O == null || O.Valley == null || O.Valley.Ground == null || !O.Valley.Player) && Time.time - t < 240f) yield return null;
            if (W == null || !W.Ready || I == null || O == null || O.Valley == null) { Check(false, $"seed {seed}: the seeded world did not come up"); Done(); yield break; }
            var o = O; var gd = o.Valley.Ground; var pl = o.Valley.Player; Time.captureFramerate = 30; yield return Seconds(4f);
            bool win = o.Valley is IWindowSave ws && ws.Windowed; Check(win, $"seed {seed}: the ground is the game's moving window, so the save is the game's own whole-world save"); if (!win) { Done(); yield break; }
            // the builder in the seeded world: none with the switch off (the scene is today's), there with it on
            Check(GridBuildHome.Last == "off" && !Object.FindAnyObjectByType<GridBuild>(), $"seed {seed}: with the switch off no builder is in the seeded world (the look at the scene's start said \"{GridBuildHome.Last}\")");
            FrameSwitchSet(true); string look = GridBuildHome.Look(W); var g = Object.FindAnyObjectByType<GridBuild>(); FrameSwitchSet(false);
            Check(look == "added" && g, $"seed {seed}: with the switch on the same look puts the builder in (\"{look}\")"); if (!g) { Done(); yield break; }
            yield return Seconds(2f);
            string dir = Path.Combine(Application.temporaryCachePath, "grid_save_world_" + seed); Directory.CreateDirectory(dir);

            // two flat places near him
            var home = pl.transform.position;
            float Spread(float x, float z) { float lo = float.MaxValue, hi = float.MinValue; for (int i = -3; i <= 3; i++) for (int j = -3; j <= 3; j++) { float h = gd.SurfaceHeight(x + i, z + j); lo = Mathf.Min(lo, h); hi = Mathf.Max(hi, h); } return hi - lo; }
            var spots = new List<(float s, Vector3 p)>();
            for (float r = 10f; r <= 70f; r += 5f) for (int a = 0; a < 16; a++) { float x = home.x + Mathf.Cos(a * Mathf.PI / 8f) * r, z = home.z + Mathf.Sin(a * Mathf.PI / 8f) * r; spots.Add((Spread(x, z), new Vector3(x, gd.SurfaceHeight(x, z), z))); }
            spots.Sort((x, y) => x.s.CompareTo(y.s));
            var atA = spots[0].p; var second = spots.FirstOrDefault(s => (s.p - atA).magnitude > 14f);
            Debug.Log($"LOOPC GRIDSAVE seed {seed}: the two flattest places within 70 m: {spots[0].s:0.00} m and {second.s:0.00} m of height over 7 x 7 m");

            int n = GridSaveBuild(g, atA, second.p, out var A, out var B); yield return Seconds(2f);
            for (int i = 0; i < 4 && !GridBuild.FrameOn; i++) yield return null;
            yield return Frames(3); // the builder hears the land's pages from now
            var then = GridLook(g);
            Check(then.Builds == 2 && then.Pieces >= 4, $"seed {seed}: two builds stand on the seeded land, {then.Pieces} pieces ({n} set)");
            Debug.Log("LOOPC GRIDSAVE what stands:\n" + string.Join("\n", then.Keys));

            // ---- the switch on: saved and loaded with the game's own save ----
            string p1 = Path.Combine(dir, "on.sav"); string said = o.SaveDebug(p1);
            Check(said.StartsWith("saved") && g.BuildsSaved == 2, $"seed {seed}: on: \"{said}\", {g.BuildsSaved} builds in it");
            foreach (var w in A.Walls.ToArray()) if (w) w.Damage(w.MaxHp * 3f);
            g.SetSlab(spots.FirstOrDefault(s => (s.p - atA).magnitude > 14f && (s.p - second.p).magnitude > 14f).p, 0f, g.slabR); yield return Seconds(1.5f);
            Check(GridSame(then, GridLook(g), out _) != "", $"seed {seed}: then one build is smashed and a third one set: not what was saved");
            said = o.LoadDebug(p1); yield return Seconds(3f);
            Check(said.StartsWith("loaded"), $"seed {seed}: on: \"{said}\"");
            GridSaveSameCheck($"seed {seed}: on: after the load", then, g);
            string p2 = Path.Combine(dir, "on2.sav"); o.SaveDebug(p2); said = o.LoadDebug(p2); yield return Seconds(3f);
            GridSaveSameCheck($"seed {seed}: on: saved again and loaded again", then, g);

            // ---- the switch off: as today ----
            FrameSwitchSet(false); yield return Frames(3);
            string p3 = Path.Combine(dir, "off.sav"); said = o.SaveDebug(p3);
            g.Slabs[0].Walls.First(w => w && w.Blocking).Damage(1f); var hurt = GridLook(g);
            string back = o.LoadDebug(p3); yield return Seconds(3f);
            Check(said.StartsWith("saved") && back.StartsWith("loaded") && GridSame(hurt, GridLook(g), out _) == "", $"seed {seed}: off: \"{said}\", \"{back}\": the load leaves what stands alone, as today");
            back = o.LoadDebug(p1); yield return Seconds(3f);
            Check(back.StartsWith("loaded") && GridSame(hurt, GridLook(g), out _) == "", $"seed {seed}: a save made with the switch ON, loaded with it OFF: \"{back}\", the builds stay as they stand, none lost, none brought back");
            FrameSwitchSet(true); yield return Frames(3);
            back = o.LoadDebug(p3); yield return Seconds(3f);
            Check(back.StartsWith("loaded") && g.Slabs.Count == 0, $"seed {seed}: a save made with the switch OFF, loaded with it ON: the save holds no builds, so none stand after it ({g.Slabs.Count})");
            back = o.LoadDebug(p1); yield return Seconds(3f);
            GridSaveSameCheck($"seed {seed}: on again, the first save loaded", then, g);

            // ---- the land under the builds leaves the window and comes back ----
            home = pl.transform.position; int hops = 0;
            while (g.Slabs.Count > 0 && hops < 8)
            {
                hops++; float x = home.x + 150f * hops;
                pl.Place(new Vector3(x, home.y + 2f, home.z), 0f); yield return Seconds(3f);
                pl.Place(new Vector3(x, gd.SurfaceHeight(x, home.z) + 0.3f, home.z), 0f); yield return Seconds(2f);
            }
            Check(g.Slabs.Count == 0 && g.BuildsFrozen == 2, $"seed {seed}: {150 * hops} m away the land under the builds has left the window: {g.Slabs.Count} builds in the scene, {g.BuildsFrozen} kept with their pages");
            string p4 = Path.Combine(dir, "away.sav"); said = o.SaveDebug(p4);
            Check(said.StartsWith("saved") && g.BuildsSaved == 2, $"seed {seed}: saved out there: \"{said}\", {g.BuildsSaved} builds in it");
            pl.Place(home + Vector3.up * 2f, 0f); t = Time.time; while (g.Slabs.Count < 2 && Time.time - t < 30f) yield return null;
            pl.Place(new Vector3(home.x, gd.SurfaceHeight(home.x, home.z) + 0.3f, home.z), 0f); yield return Seconds(3f);
            GridSaveSameCheck($"seed {seed}: back home, the builds came back with their land", then, g);
            back = o.LoadDebug(p4); yield return Seconds(4f);
            Check(back.StartsWith("loaded") && g.Slabs.Count == 0, $"seed {seed}: the save made out there loaded: \"{back}\", he is out there again, {g.Slabs.Count} builds in the scene");
            pl.Place(home + Vector3.up * 2f, 0f); t = Time.time; while (g.Slabs.Count < 2 && Time.time - t < 30f) yield return null;
            pl.Place(new Vector3(home.x, gd.SurfaceHeight(home.x, home.z) + 0.3f, home.z), 0f); yield return Seconds(3f);
            GridSaveSameCheck($"seed {seed}: home after that load", then, g);
            FrameSwitchSet(false);
            Done();
        }
    }
}
