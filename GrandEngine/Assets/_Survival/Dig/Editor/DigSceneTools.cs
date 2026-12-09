using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GE.Survival.Core;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Dig.EditorTools
{
    // S0-DIG tools. Batch (call Unity.exe directly, no -quit; the check exits by itself):
    //   -executeMethod GE.Survival.Dig.EditorTools.DigSceneTools.MakeAssets   settings, materials, scene Survival_Dig
    //   -executeMethod GE.Survival.Dig.EditorTools.DigSceneTools.Check        digs, raises, levels, places, a snow trench, stills, Play twice
    // Every line logged starts DIG.
    public static class DigSceneTools
    {
        const string Root = "Assets/_Survival";
        public const string ScenePath = Root + "/Scenes/Survival_Dig.unity";
        const string Dir = Root + "/Dig/Settings";
        const string SettingsPath = Dir + "/DigSettings.asset", ValleyPath = Dir + "/DigValleySettings.asset";
        const string GhostMat = Dir + "/DigGhost.mat", PieceMat = Dir + "/DigPiece.mat", DebrisMat = Dir + "/DigDebris.mat";
        const string CoreValley = Root + "/Settings/ValleySettings.asset";
        const string Stills = "../reports/playtest/2026-12-10_s0dig/";

        [MenuItem("Survival/Make S0-DIG assets and scene")]
        public static void MakeAssets()
        {
            if (!AssetDatabase.IsValidFolder(Dir)) AssetDatabase.CreateFolder(Root + "/Dig", "Settings");
            var gm = AssetDatabase.LoadAssetAtPath<Material>(GhostMat);
            if (!gm) { gm = new Material(Shader.Find("GE/Survival/Ghost")); AssetDatabase.CreateAsset(gm, GhostMat); }
            var pm = AssetDatabase.LoadAssetAtPath<Material>(PieceMat);
            if (!pm) { pm = new Material(Shader.Find("Universal Render Pipeline/Lit")); pm.SetColor("_BaseColor", new Color(0.47f, 0.46f, 0.45f)); pm.SetFloat("_Smoothness", 0.08f); AssetDatabase.CreateAsset(pm, PieceMat); }
            var dm = AssetDatabase.LoadAssetAtPath<Material>(DebrisMat);
            if (!dm) { dm = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit")); AssetDatabase.CreateAsset(dm, DebrisMat); }
            var s = AssetDatabase.LoadAssetAtPath<DigSettings>(SettingsPath);
            if (!s) { s = ScriptableObject.CreateInstance<DigSettings>(); AssetDatabase.CreateAsset(s, SettingsPath); }
            s.ghostMaterial = gm; s.pieceMaterial = pm; s.debrisMaterial = dm; EditorUtility.SetDirty(s);
            // our own copy of the core valley settings, so tuning this test never changes the others' scenes
            var vs = AssetDatabase.LoadAssetAtPath<ValleySettings>(ValleyPath);
            if (!vs) { vs = Object.Instantiate(AssetDatabase.LoadAssetAtPath<ValleySettings>(CoreValley)); AssetDatabase.CreateAsset(vs, ValleyPath); }
            AssetDatabase.SaveAssets();

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var valley = new GameObject("SurvivalValley").AddComponent<SurvivalValley>(); valley.EditorSetSettings(vs);
            var rig = new GameObject("DigRig").AddComponent<DigRig>(); rig.EditorSet(s, valley);
            EditorUtility.SetDirty(valley); EditorUtility.SetDirty(rig); EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            Debug.Log("DIG assets and scene written: " + ScenePath);
        }

        // ---------------- the batch Play check ----------------
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static bool running, secondPlay, replay; static int errors; static string firstError = "", firstHash;
        static double t0; static readonly List<string> results = new List<string>();

        public static void Check()
        {
            running = true; errors = 0; firstError = ""; firstHash = null; secondPlay = false; replay = false; results.Clear();
            System.IO.Directory.CreateDirectory(Stills);
            Application.logMessageReceived += OnLog;
            EditorSceneManager.OpenScene(ScenePath);
            jobs.Clear(); jobs.Push(Run()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static void OnLog(string msg, string stack, LogType type)
        {
            if (type != LogType.Error && type != LogType.Exception && type != LogType.Assert) return;
            errors++; if (firstError == "") firstError = msg + " | " + (stack ?? "").Split('\n')[0];
        }
        static void Done(int code)
        {
            running = false; EditorApplication.update -= Step; Application.logMessageReceived -= OnLog;
            foreach (var r in results) Debug.Log("DIG result " + r);
            Debug.Log($"DIG errors logged: {errors}" + (errors > 0 ? " (first: " + firstError + ")" : ""));
            Debug.Log(code == 0 ? "DIG CHECK PASSED" : "DIG CHECK FAILED");
            EditorApplication.Exit(code);
        }
        static void Fail(string why) { Debug.Log("DIG FAILED: " + why); Done(1); }
        static void Log(string s) { results.Add(s); Debug.Log("DIG " + s); }

        static void Step()
        {
            if (!running) return;
            if (EditorApplication.timeSinceStartup - t0 > 1200) { Fail("timeout"); return; }
            if (!EditorApplication.isPlaying) { if (replay) { replay = false; EditorApplication.isPlaying = true; } return; }
            if (jobs.Count == 0) return;
            try { var top = jobs.Peek(); if (top.MoveNext()) { if (top.Current is IEnumerator inner) jobs.Push(inner); } else jobs.Pop(); }
            catch (System.Exception e) { Fail("exception: " + e); }
        }

        static SurvivalValley V => Object.FindAnyObjectByType<SurvivalValley>();
        static DigRig R => Object.FindAnyObjectByType<DigRig>();
        static Vector3 W(GroundData g, Vector2 xz) => new Vector3(xz.x, g.SurfaceHeight(xz.x, xz.y), xz.y);
        static float YawTo(Vector3 a, Vector3 b) => Mathf.Atan2(b.x - a.x, b.z - a.z) * Mathf.Rad2Deg;

        static IEnumerator Frames(int n) { for (int k = 0; k < n; k++) yield return null; }

        // stand `back` m from the spot facing it, then swing `n` times at it with the tool
        static IEnumerator Swing(DigTool tool, Vector3 at, int n, float back = 1.9f, bool place = true)
        {
            var v = V; var rig = R; var g = v.Ground;
            if (place)
            {
                var from = new Vector2(at.x, at.z) + new Vector2(0f, -back);
                var p = W(g, from); v.Player.Place(p, YawTo(p, at)); v.Camera.ResetView(YawTo(p, at)); v.Camera.Pitch = 35f;
            }
            if (rig.Tool != tool) rig.SelectTool(tool);
            rig.HasAimOverride = true; rig.AimOverride = new Vector3(at.x, g.SurfaceHeight(at.x, at.z), at.z);
            if (tool == DigTool.Level && !rig.LevelSet) { yield return null; rig.SetLevelHere(); }
            int target = rig.Strikes + n; rig.Hold = true;
            float giveUp = Time.time + n * 2f + 1f;
            while (rig.Strikes < target && Time.time < giveUp) { rig.AimOverride = new Vector3(at.x, g.SurfaceHeight(at.x, at.z), at.z); yield return null; }
            rig.Hold = false;
            float settle = Time.time + 2f; while (rig.Settling && Time.time < settle) yield return null;
            rig.SettleNow();
            yield return null;
        }

        static void Shot(string name, Vector3? at = null, Vector3? lookAt = null)
        {
            var v = V; var cam = v.Camera.Cam;
            if (at.HasValue) { v.Camera.enabled = false; cam.transform.position = at.Value; cam.transform.LookAt(lookAt.Value); }
            else { v.Camera.SendMessage("LateUpdate"); }
            const int Wd = 1280, Ht = 720;
            var rt = RenderTexture.GetTemporary(Wd, Ht, 24); var old = cam.targetTexture; cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
            var tex = new Texture2D(Wd, Ht, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, Wd, Ht), 0, 0); tex.Apply();
            RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt);
            System.IO.File.WriteAllBytes(Stills + name + ".png", tex.EncodeToPNG()); Object.DestroyImmediate(tex);
            v.Camera.enabled = true;
            Debug.Log($"DIG still {name}");
        }

        static string Hash(SurvivalValley v)
        {
            var g = v.Ground; unchecked
            {
                int h = 17; for (int j = 0; j < g.Nz; j += 7) for (int i = 0; i < g.Nx; i += 7) h = h * 31 + Mathf.RoundToInt(g.SurfaceAt(i, j) * 1000f) + (int)g.KindAt(i, j);
                return $"{h:X8}";
            }
        }

        // a spot on the floor/gentle side where every point within r m is this kind, with the slope and snow in range
        static Vector2? Find(SurvivalValley v, GroundKind kind, float r, float minSlope, float maxSlope, float maxSnow, float minSnow = 0f, Vector2? awayFrom = null, float minAway = 0f)
        {
            var g = v.Ground; Vector2? best = null; float bestSnow = -1f;
            for (float z = 20f; z < 180f; z += 2f) for (float x = g.Origin.x + 10f; x < g.Origin.x + g.SizeX - 10f; x += 2f)
            {
                if (awayFrom.HasValue && Vector2.Distance(awayFrom.Value, new Vector2(x, z)) < minAway) continue;
                float sl = g.Slope(x, z), sn = g.SnowDepth(x, z);
                if (sl < minSlope || sl > maxSlope || sn > maxSnow || sn < minSnow) continue;
                bool ok = true;
                for (float dz = -r; dz <= r && ok; dz += 0.5f) for (float dx = -r; dx <= r && ok; dx += 0.5f) if (g.Kind(x + dx, z + dz) != kind || g.Slope(x + dx, z + dz) > maxSlope + 10f) ok = false;
                if (!ok) continue;
                if (minSnow > 0f) { if (sn > bestSnow) { bestSnow = sn; best = new Vector2(x, z); } }
                else return new Vector2(x, z);
            }
            return best;
        }

        static float PileSteep(GroundData g, Vector2 c) { Box(g, c, 3f, out int i0, out int j0, out int i1, out int j1); return DigRules.SteepestDeg(g, i0, j0, i1, j1, true); }
        static float DepthAt(GroundData g, Vector2 c) { g.Nearest(c.x, c.y, out int i, out int j); return g.BaseGroundAt(i, j) - g.GroundAt(i, j); }
        static void Box(GroundData g, Vector2 c, float r, out int i0, out int j0, out int i1, out int j1)
        {
            g.Nearest(c.x - r, c.y - r, out i0, out j0); g.Nearest(c.x + r, c.y + r, out i1, out j1);
        }

        static IEnumerator Run()
        {
            yield return Frames(30);
            var v = V; var rig = R;
            if (!v || !v.Ready || !rig) { Fail("valley or rig not ready"); yield break; }
            var g = v.Ground; var s = rig.Settings.ground;
            rig.UseInput = false; v.Input.enabled = false;
            firstHash = Hash(v);
            var soilAt = Find(v, GroundKind.FrozenSoil, 3f, 0f, 6f, 0.5f);
            var rubbleAt = Find(v, GroundKind.Rubble, 1f, 0f, 35f, 0.5f);
            var rockAt = Find(v, GroundKind.Rock, 1f, 0f, 89f, 9f);
            var slopeAt = Find(v, GroundKind.FrozenSoil, 3f, 9f, 18f, 0.6f, 0f, soilAt, 25f);
            var snowAt = Find(v, GroundKind.FrozenSoil, 2.5f, 0f, 12f, 9f, 0.6f);
            Log($"spots: frozen soil {soilAt}, rubble {rubbleAt}, rock {rockAt}, slope {slopeAt}, deep snow {snowAt} ({(snowAt.HasValue ? g.SnowDepth(snowAt.Value.x, snowAt.Value.y) : 0f):0.00} m)");
            if (!soilAt.HasValue || !rubbleAt.HasValue || !rockAt.HasValue || !slopeAt.HasValue || !snowAt.HasValue) { Fail("a test spot was not found"); yield break; }
            var sc = soilAt.Value;

            // 1. frozen soil vs rubble, 10 swings each (snow first, then the ground)
            float t = Time.realtimeSinceStartup;
            yield return Swing(DigTool.Dig, W(g, sc), 10);
            float dSoil = DepthAt(g, sc); float soil10 = rig.Soil;
            Log($"frozen soil: 10 swings dug {dSoil:0.00} m at the centre, soil carried {soil10:0.00} m3, chunk rebuild {v.Chunks.LastRebuildMs:0.0} ms, {Time.realtimeSinceStartup - t:0.0} s");
            Shot("01_frozen_soil_10_swings");
            var rc = rubbleAt.Value;
            yield return Swing(DigTool.Dig, W(g, rc), 10);
            float dRub = DepthAt(g, rc);
            Log($"rubble: 10 swings dug {dRub:0.00} m at the centre (frozen soil {dSoil:0.00}): rubble is {dRub / Mathf.Max(0.001f, dSoil):0.0}x faster");
            if (!(dRub > dSoil * 1.5f)) { Fail("rubble is not faster than frozen soil"); yield break; }

            // 2. rock does not give
            var kc = rockAt.Value; g.Nearest(kc.x, kc.y, out int ki, out int kj); float rock0 = g.GroundAt(ki, kj);
            yield return Swing(DigTool.Dig, W(g, kc), 4);
            Log($"rock: 4 swings, centre changed {g.GroundAt(ki, kj) - rock0:0.000} m, last plan hit rock {rig.LastPlan?.HitRock}, status \"{rig.Status}\"");
            if (Mathf.Abs(g.GroundAt(ki, kj) - rock0) > 1e-4f) { Fail("rock was dug"); yield break; }

            // 3. dig the soil pit to the limit: depth and slope limits
            yield return Swing(DigTool.Dig, W(g, sc), 70, 2.6f);
            Box(g, sc, 6f, out int pi0, out int pj0, out int pi1, out int pj1);
            float deepest = 0f; for (int j = pj0; j <= pj1; j++) for (int i = pi0; i <= pi1; i++) deepest = Mathf.Max(deepest, g.BaseGroundAt(i, j) - g.GroundAt(i, j));
            float steep = DigRules.SteepestDeg(g, pi0, pj0, pi1, pj1, true);
            Log($"pit after 80 swings: deepest {deepest:0.00} m (limit {s.maxDepth}), steepest dug wall {steep:0} deg (slump {s.slumpDeg}), soil carried {rig.Soil:0.00} m3, edits {g.Edits.Count}");
            if (deepest > s.maxDepth + 0.01f) { Fail("dug deeper than the limit"); yield break; }
            if (steep > s.slumpDeg + 1.5f) { Fail("a dug wall is steeper than the slump angle"); yield break; }
            if (deepest < s.maxDepth * 0.9f) { Fail("80 swings did not reach the depth limit (snow or slump keeps filling the pit)"); yield break; }
            v.Camera.Pitch = 45f; Shot("02_pit_at_the_limit");
            Shot("03_pit_from_the_side", W(g, sc + new Vector2(4.5f, -4.5f)) + Vector3.up * 2.2f, W(g, sc) + Vector3.down * 0.5f);

            // 4. climb out: stand in the pit and walk out
            var bottom = W(g, sc); v.Player.Place(bottom, 0f); yield return Frames(10);
            float y0 = v.Player.transform.position.y; bool mantled = false;
            v.Player.Move = Vector2.up; v.Player.Yaw = 0f;
            float tEnd = Time.time + 6f;
            while (Time.time < tEnd || rig.Mantling) { if (rig.Mantling) mantled = true; v.Player.Move = Vector2.up; v.Player.Yaw = 0f; yield return null; }
            v.Player.Move = Vector2.zero; yield return Frames(3);
            var after = v.Player.transform.position;
            Log($"walk out of the pit: rose {after.y - y0:0.00} m, moved {Vector2.Distance(new Vector2(after.x, after.z), sc):0.0} m from the centre, climbed over a lip {mantled}");
            if (after.y - y0 < 0.5f) { Fail("stuck in the pit"); yield break; }

            // 5. raise: put the soil back as a pile next to the pit
            float soilBefore = rig.Soil; var rp = sc + new Vector2(0f, 6f);
            yield return Swing(DigTool.Raise, W(g, rp), 14);
            Log($"raise: 14 swings put down {soilBefore - rig.Soil:0.00} m3, pile top {-DepthAt(g, rp):0.00} m over the made ground, steepest pile side {PileSteep(g, rp):0} deg");
            if (!(rig.Soil < soilBefore)) { Fail("raise did not spend soil"); yield break; }
            Shot("04_pile_beside_the_pit", W(g, rp + new Vector2(4f, -3.5f)) + Vector3.up * 2f, W(g, rp));
            // volume kept: every ground change the player made + what they carry adds up to nothing
            float changed = g.Edits.Values.Sum(e => e.Ground) * g.Cell * g.Cell;
            Log($"volume: ground changed by {changed:0.000} m3, carried {rig.Soil:0.000} m3, sum {changed + rig.Soil:0.0000}");
            if (Mathf.Abs(changed + rig.Soil) > 0.02f) { Fail("ground volume not kept"); yield break; }
            // nothing in the bag: raise refuses
            float keep = rig.Soil; rig.Soil = 0f; int st = rig.Strikes;
            yield return Swing(DigTool.Raise, W(g, rp + new Vector2(3f, 0f)), 1);
            Log($"raise with an empty bag: status \"{rig.Status}\", plan no soil {rig.LastPlan?.NoSoil}");
            rig.Soil = keep + 3f; // a bag for the levelling and the pieces

            // 6. level a patch on a slope: hold one height, swing around the patch
            var lc = slopeAt.Value; var lw = W(g, lc); rig.SelectTool(DigTool.Level);
            rig.HasAimOverride = true; rig.AimOverride = lw; yield return null; rig.SetLevelHere(); float target = rig.LevelTarget;
            Box(g, lc, 1.0f, out int li0, out int lj0, out int li1, out int lj1);
            // the patch = every point within 1 m of the centre
            float Spread() { float m = 0f; for (int j = lj0; j <= lj1; j++) for (int i = li0; i <= li1; i++) if (Vector2.Distance(new Vector2(g.Origin.x + i * g.Cell, g.Origin.y + j * g.Cell), lc) <= 1.0f) m = Mathf.Max(m, Mathf.Abs(g.GroundAt(i, j) - target)); return m; }
            float spread0 = Spread(); rig.Radius = 1.2f; int lvl0 = rig.Strikes;
            var ring = new[] { Vector2.zero, new Vector2(0.6f, 0f), new Vector2(0.45f, 0.45f), new Vector2(0f, 0.6f), new Vector2(-0.45f, 0.45f), new Vector2(-0.6f, 0f), new Vector2(-0.45f, -0.45f), new Vector2(0f, -0.6f), new Vector2(0.45f, -0.45f) };
            for (int pass = 0; pass < 6; pass++) foreach (var o in ring) yield return Swing(DigTool.Level, W(g, lc + o), 1, 2.6f, pass == 0 && o == Vector2.zero);
            float spread1 = Spread(); rig.Radius = s.radius;
            Log($"level on a {g.Slope(lc.x + 3f, lc.y):0} deg slope to {target:0.00} m with a 2.4 m brush: within 1 m the ground is off by {spread0:0.00} m before, {spread1:0.00} m after {rig.Strikes - lvl0} swings; soil now {rig.Soil:0.00} m3");
            if (!(spread1 < 0.06f)) { Fail("levelling left the patch uneven"); yield break; }
            Shot("05_levelled_patch", lw + new Vector3(3.5f, 2.2f, -3.5f), lw);

            // 7. pieces on uneven ground: floor, a second floor that snaps, a wall standing on the floor edge
            var fc = slopeAt.Value + new Vector2(6f, 0f); var fw = W(g, fc);
            v.Player.Place(W(g, fc + new Vector2(0f, -4f)), 0f); v.Camera.ResetView(0f); rig.PieceYaw = 0f; yield return Frames(3);
            rig.SelectTool(DigTool.Floor); rig.AimOverride = fw; yield return Frames(3);
            var a = rig.PlaceNow(); yield return Frames(2);
            if (!a) { Fail("the first floor would not place: " + rig.Status); yield break; }
            rig.AimOverride = new Vector3(fw.x + 2.25f, a.Pose.Pos.y, fw.z + 0.15f); yield return Frames(3);
            bool snapped = rig.GhostSnapped; var b = rig.PlaceNow(); yield return Frames(2);
            if (!b) { Fail("the second floor would not place: " + rig.Status); yield break; }
            Log($"floors: A at {a.Pose.Pos:0.00} posts [{string.Join(", ", a.PostLengths.Select(x => x.ToString("0.00")))}] m; B snapped {snapped} at {b.Pose.Pos:0.00} (offset from A {b.Pose.Pos - a.Pose.Pos:0.00}) posts [{string.Join(", ", b.PostLengths.Select(x => x.ToString("0.00")))}] m");
            if (!snapped || Mathf.Abs((b.Pose.Pos - a.Pose.Pos).magnitude - 2f) > 0.01f) { Fail("the second floor did not snap edge to edge"); yield break; }
            rig.SelectTool(DigTool.Wall); rig.AimOverride = a.Pose.Pos + new Vector3(0.1f, 0f, -0.9f); yield return Frames(3);
            bool wSnap = rig.GhostSnapped; var wall = rig.PlaceNow(); yield return Frames(2);
            Log($"wall on the floor edge: snapped {wSnap}, placed {(wall ? wall.Pose.Pos.ToString("0.00") : "no: " + rig.Status)}");
            if (!wall || !wSnap) { Fail("the wall did not snap onto the floor edge"); yield break; }
            // a free wall on the snow as a windbreak
            rig.AimOverride = W(g, fc + new Vector2(-3.5f, 1f)); yield return Frames(3);
            var wb = rig.PlaceNow(); yield return Frames(2);
            Log($"free windbreak: {(wb ? $"at {wb.Pose.Pos:0.00}, posts [{string.Join(", ", wb.PostLengths.Select(x => x.ToString("0.00")))}] m" : "not placed: " + rig.Status)}");
            v.Player.Place(W(g, fc + new Vector2(0f, -5f)), 0f); v.Camera.ResetView(10f); v.Camera.Pitch = 22f;
            rig.SelectTool(DigTool.Floor); rig.AimOverride = W(g, fc + new Vector2(-1f, 3.2f)); yield return Frames(4);
            Shot("06_pieces_floor_floor_wall_ghost");
            Shot("07_pieces_posts_side", fw + new Vector3(5f, 1.2f, 2.5f), fw + new Vector3(1f, -0.3f, 0f));
            // dig under floor B: its posts reach down
            float postBefore = b.PostLengths.Max(); var under = new Vector2(b.Pose.Pos.x + 0.9f, b.Pose.Pos.z + 0.9f);
            rig.Radius = 0.6f;
            yield return Swing(DigTool.Dig, new Vector3(under.x, g.GroundHeight(under.x, under.y), under.y), 8, 2.2f);
            yield return Frames(3);
            Log($"dug under floor B's corner post: longest post {postBefore:0.00} -> {b.PostLengths.Max():0.00} m");
            if (!(b.PostLengths.Max() > postBefore + 0.05f)) { Fail("the posts did not reach down after digging"); yield break; }
            rig.Radius = s.radius;

            // 8. a snow trench with a roof
            var tc = snowAt.Value; float snow0 = g.SnowDepth(tc.x, tc.y);
            var line = new[] { new Vector2(0f, -1.5f), new Vector2(0f, -0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 1.5f), new Vector2(0f, 2.5f) };
            rig.Radius = 0.7f;
            v.Player.Place(W(g, tc + new Vector2(-2.2f, 0f)), 90f);
            foreach (var o in line) yield return Swing(DigTool.Dig, W(g, tc + o), 16, 2.2f, false);
            Box(g, tc, 1f, out int ti0, out int tj0, out int ti1, out int tj1);
            float trenchFloor = float.MaxValue; for (int j = tj0; j <= tj1; j++) for (int i = ti0; i <= ti1; i++) trenchFloor = Mathf.Min(trenchFloor, g.SurfaceAt(i, j));
            float bank = Mathf.Max(g.SurfaceHeight(tc.x - 1.5f, tc.y), g.SurfaceHeight(tc.x + 1.5f, tc.y));
            Log($"trench in {snow0:0.00} m of snow: floor {trenchFloor:0.00}, banks {bank:0.00} ({bank - trenchFloor:0.00} m deep), snow left on the floor {g.SnowDepth(tc.x, tc.y):0.00} m, shovelled {rig.SnowShovelled:0.00} m3");
            rig.SelectTool(DigTool.Roof); rig.PieceYaw = 0f; v.Camera.Yaw = 0f;
            rig.AimOverride = W(g, tc + new Vector2(0f, -0.6f)); yield return Frames(3);
            var roof = rig.PlaceNow(); yield return Frames(2);
            Log($"roof over the trench: {(roof ? $"rests at {roof.Pose.Pos.y:0.00} m ({roof.Pose.Pos.y - trenchFloor:0.00} m over the trench floor)" : "not placed: " + rig.Status)}");
            if (!roof) { Fail("the roof would not place over the trench"); yield break; }
            // the best standing spot under the roof along the trench
            var stand = tc; float room = -1f;
            for (float dz = -1.6f; dz <= 0.4f; dz += 0.25f) { var q = tc + new Vector2(0f, dz); float r = roof.Pose.Pos.y - g.SurfaceHeight(q.x, q.y); if (r > room) { room = r; stand = q; } }
            bool detected = rig.RoofOver(W(g, stand));
            v.Player.Place(W(g, stand), 0f); yield return Frames(3); float tStay = Time.time + 0.5f; while (Time.time < tStay) yield return null;
            var at = v.Player.transform.position; bool stayed = Vector2.Distance(new Vector2(at.x, at.z), stand) < 0.3f;
            Log($"in the trench under the roof: roof seen over the spot {detected}, best head room {room:0.00} m (the walker is {v.Settings.walker.height} m tall), walker stayed there {stayed}, under a roof now {rig.UnderRoof}");
            if (!detected) { Fail("the roof is not seen over the trench"); yield break; }
            if (room < v.Settings.walker.height + 0.1f) { Fail("no spot in the trench has head room for the walker"); yield break; }
            if (!stayed || !rig.UnderRoof) { Fail("the walker did not stay under the roof in the trench"); yield break; }
            Shot("08_snow_trench_with_roof", W(g, tc + new Vector2(3.5f, 4.5f)) + Vector3.up * 1.8f, W(g, tc));
            v.Camera.ResetView(180f); v.Camera.Pitch = 5f; yield return Frames(3);
            Shot("09_in_the_trench_looking_out");
            rig.Radius = s.radius;

            // 9. Play twice: a fresh valley, empty bag, no pieces
            Log($"first Play totals: swings {rig.Swings}, strikes {rig.Strikes}, pieces {rig.Pieces.Count}, edits {g.Edits.Count}");
            secondPlay = true; replay = true; EditorApplication.isPlaying = false;
            yield return null;
            yield return Frames(30);
            v = V; rig = R;
            var h2 = Hash(v);
            Log($"second Play: valley {(h2 == firstHash ? "SAME" : "DIFFERENT")}, soil {rig.Soil:0.00}, pieces {rig.Pieces.Count}, edits {v.Ground.Edits.Count}");
            if (h2 != firstHash || rig.Soil != 0f || rig.Pieces.Count != 0 || v.Ground.Edits.Count != 0) { Fail("Play twice did not start clean"); yield break; }
            Done(errors > 0 ? 1 : 0);
        }
    }
}
