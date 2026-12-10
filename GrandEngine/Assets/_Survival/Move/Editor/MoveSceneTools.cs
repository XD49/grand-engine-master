using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.Core;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Move.EditorTools
{
    // S0-MOVE tools. Batch (call Unity.exe directly; the check exits by itself):
    //   -executeMethod GE.Survival.Move.EditorTools.MoveSceneTools.MakeAssets   settings, materials, scene Survival_Move
    //   -executeMethod GE.Survival.Move.EditorTools.MoveSceneTools.Check        walks the course on autopilot, prints the tables, stills, Play twice
    // Game time is fixed at 60 frames a s (Time.captureFramerate) so the numbers do not depend on the machine. Every line starts MOVE.
    public static class MoveSceneTools
    {
        const string Root = "Assets/_Survival";
        public const string ScenePath = Root + "/Scenes/Survival_Move.unity";
        const string Dir = Root + "/Move/Settings";
        const string SettingsPath = Dir + "/MoveSettings.asset", ValleyPath = Dir + "/MoveValleySettings.asset";
        const string CoreValley = Root + "/Settings/ValleySettings.asset";
        const string Stills = "../reports/playtest/2026-12-10_s0move4/";

        [MenuItem("Survival/Make S0-MOVE assets and scene")]
        public static void MakeAssets()
        {
            if (!AssetDatabase.IsValidFolder(Dir)) AssetDatabase.CreateFolder(Root + "/Move", "Settings");
            Material Mat(string name, Color c)
            {
                string path = Dir + "/" + name + ".mat"; var m = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (!m) { m = new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(m, path); }
                m.SetColor("_BaseColor", c); m.SetFloat("_Smoothness", 0.1f); EditorUtility.SetDirty(m); return m;
            }
            var s = AssetDatabase.LoadAssetAtPath<MoveSettings>(SettingsPath);
            if (!s) { s = ScriptableObject.CreateInstance<MoveSettings>(); AssetDatabase.CreateAsset(s, SettingsPath); }
            s.tallMaterial = Mat("MoveTall", new Color(0.42f, 0.42f, 0.44f)); s.boxMaterial = Mat("MoveBox", new Color(0.36f, 0.34f, 0.32f));
            // bare ice: a little darker and blue, and glossy (the one honest sign before you step on it; no art)
            s.iceSheenMaterial = Mat("MoveIceSheen", new Color(0.46f, 0.53f, 0.6f)); s.iceSheenMaterial.SetFloat("_Smoothness", 0.93f); s.iceSheenMaterial.SetFloat("_Metallic", 0f);
            EditorUtility.SetDirty(s);
            var vs = AssetDatabase.LoadAssetAtPath<ValleySettings>(ValleyPath);
            if (!vs) { vs = Object.Instantiate(AssetDatabase.LoadAssetAtPath<ValleySettings>(CoreValley)); AssetDatabase.CreateAsset(vs, ValleyPath); }
            AssetDatabase.SaveAssets();

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var valley = new GameObject("SurvivalValley").AddComponent<SurvivalValley>(); valley.EditorSetSettings(vs);
            var rig = new GameObject("MoveRig").AddComponent<MoveRig>(); rig.EditorSet(s, valley);
            EditorUtility.SetDirty(valley); EditorUtility.SetDirty(rig); EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            Debug.Log("MOVE assets and scene written: " + ScenePath);
        }

        // ---------------- the batch Play check ----------------
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static bool running, replay; static int errors, plays; static string firstError = "";
        static double t0; static uint firstHash; static readonly List<string> results = new List<string>();

        public static void Check()
        {
            running = true; errors = 0; firstError = ""; plays = 0; replay = false; results.Clear();
            Directory.CreateDirectory(Stills);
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
            running = false; EditorApplication.update -= Step; Application.logMessageReceived -= OnLog; Time.captureFramerate = 0;
            Debug.Log($"MOVE errors logged: {errors}" + (errors > 0 ? " (first: " + firstError + ")" : ""));
            Debug.Log(code == 0 && errors == 0 ? "MOVE CHECK PASSED" : "MOVE CHECK FAILED");
            EditorApplication.Exit(code == 0 && errors == 0 ? 0 : 1);
        }
        static void Fail(string why) { Debug.Log("MOVE FAILED: " + why); Done(1); }
        static void Log(string s) { results.Add(s); Debug.Log("MOVE " + s); }

        static void Step()
        {
            if (!running) return;
            if (EditorApplication.timeSinceStartup - t0 > 3600) { Fail("timeout"); return; }
            if (!EditorApplication.isPlaying) { if (replay) { replay = false; EditorApplication.isPlaying = true; } return; }
            if (jobs.Count == 0) return;
            try { var top = jobs.Peek(); if (top.MoveNext()) { if (top.Current is IEnumerator inner) jobs.Push(inner); } else jobs.Pop(); }
            catch (System.Exception e) { Fail("exception: " + e); }
        }

        static MoveRig R => Object.FindAnyObjectByType<MoveRig>();
        static IEnumerator Frames(int n) { int f = Time.frameCount + n; while (Time.frameCount < f) yield return null; }
        static IEnumerator Until(System.Func<bool> ok) { while (!ok()) yield return null; }

        static Vector3[] Line(MoveCourse c, float u, float z0, float z1)
        {
            var l = new List<Vector3>(); float step = z1 > z0 ? 4f : -4f;
            for (float z = z0 + step; step > 0 ? z < z1 : z > z1; z += step) l.Add(c.At(u, z));
            l.Add(c.At(u, z1)); return l.ToArray();
        }

        static MoveRig.Run last;
        static IEnumerator Walk(string name, Vector3 from, float yaw, Vector3[] pts, bool sprint = false, float max = 900f, bool stop = false)
        {
            var r = R; r.Place(from, yaw); yield return Frames(3);
            last = r.Drive(name, pts, sprint, max, stop);
            yield return Until(() => last.Done);
        }
        static string Row(MoveRig.Run x) =>
            $"{x.Time,6:0.0} s  {(x.Dist > 0 ? x.Dist / x.Time : 0f),4:0.00} m/s  stamina spent {x.Spent,5:0} (lowest {x.MinStamina,3:0}){(x.ExhaustedTime > 0 ? $", exhausted {x.ExhaustedTime:0} s" : "")}{(x.TimedOut ? " TIMED OUT" : "")}";

        static void Shot(string name, Vector3 camAt, Vector3 lookAt)
        {
            var r = R; var fc = r.Valley.Camera; var cam = fc.GetComponent<Camera>();
            if (r.Prints) r.Prints.Flush(); // every waiting fine tile drawn before the shot
            fc.enabled = false; cam.transform.position = camAt; cam.transform.LookAt(lookAt);
            const int Wd = 1280, Ht = 720;
            var rt = RenderTexture.GetTemporary(Wd, Ht, 24); var old = cam.targetTexture; cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
            var tex = new Texture2D(Wd, Ht, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, Wd, Ht), 0, 0); tex.Apply();
            RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt);
            File.WriteAllBytes(Stills + name + ".png", tex.EncodeToPNG()); Object.DestroyImmediate(tex);
            fc.enabled = true;
            Debug.Log($"MOVE still {name}");
        }

        const float PerSecond = 0.35f; // the old per-s drain (S0-MOVE-2), measured against the asset's per-metre drain

        // put the player at (u, z) on the course and let it settle (standing still does not pack)
        static IEnumerator StandAt(float u, float z)
        {
            var r = R; r.StopDriving(); r.Place(r.Course.At(u, z), 90f); yield return Frames(40);
        }
        // where the feet and the eye are against the floor under the feet and the untouched snow beside
        static string Stance(float u)
        {
            var r = R; var w = r.Valley.Player; var g = r.Valley.Ground; var p = w.transform.position;
            float eye = p.y + EyeShare * w.Settings.height;
            float firm = g.FirmHeight(p.x, p.z), surf = g.SurfaceHeight(p.x, p.z), ground = g.GroundHeight(p.x, p.z);
            float bx = p.x + 1.1f; float beside = g.SurfaceHeight(bx, p.z);
            return $"feet {p.y - ground:+0.00;-0.00} m over the ground, sunk {Mathf.Max(0f, surf - p.y) * 100f:0} cm; eye over the trench floor {eye - firm:0.00} m, over the snow beside {eye - beside:0.00} m (snow beside {g.SnowDepth(bx, p.z) * 100f:0} cm, loose here {g.LooseDepth(p.x, p.z) * 100f:0} cm, packed {g.PackedDepth(p.x, p.z) * 100f:0} cm)";
        }
        const float EyeShare = 0.94f; // eye height / body height
        // a side view of the player at (u, z): from 3.4 m to the -x side, at about knee height over the snow
        static void SideShot(string name, float u, float z, bool alongZ = false)
        {
            var r = R; var g = r.Valley.Ground; var p = r.Valley.Player.transform.position;
            var off = alongZ ? new Vector3(0f, 0f, -3.4f) : new Vector3(-3.4f, 0f, 0f);
            var cam = p + off; cam.y = Mathf.Max(g.SurfaceHeight(cam.x, cam.z), g.SurfaceHeight(p.x, p.z)) + 0.55f;
            var look = new Vector3(p.x, g.SurfaceHeight(p.x, p.z) + 0.25f, p.z);
            if (alongZ) look.z -= 0.2f;
            Shot(name, cam, look);
        }

        // On the knee lane, beside its centre line: break a fresh 18 m trail, then walk back along it with the body's centre
        // dead on the trail, 10 cm off, 20 cm off, on the wall (half the footprint in the deep snow) and fully off it.
        // Before = the S0-MOVE-3 read (one point at the centre, one ahead, on the 0.5 m grid); after = the footprint average.
        static IEnumerator TrailOffsets(MoveRig r, MoveCourse c)
        {
            var knee = MoveCourse.Lanes[3]; var spec = r.Settings.player; var gs = r.Settings.ground; bool was = gs.footprintRead;
            float track = spec.radius * spec.trackShare, hw = spec.FootHalfWidth;
            var offs = new[] { ("dead centre", 0f), ("10 cm off", 0.1f), ("20 cm off", 0.2f), ("on the wall (half in)", track), ("fully off", track + hw + 0.06f) };
            Log($"back along your own trail (knee lane, 45 cm; a fresh 18 m trail each; trail {track * 2f:0.00} m wide, footprint {hw * 2f:0.00} m wide):");
            Log($"  fresh trail, first pass (breaking it): see each row's 'fresh'");
            try
            {
                for (int mode = 0; mode < 2; mode++)
                {
                    gs.footprintRead = mode == 1; float side = mode == 0 ? -1f : 1f; // before on the left half of the lane, after on the right
                    float u = knee.U + side * 1.25f;
                    for (int k = 0; k < offs.Length; k++)
                    {
                        float z0 = MoveCourse.LaneZ0 + 1f + k * 20f, z1 = z0 + 18f, uo = u + side * offs[k].Item2;
                        yield return Walk($"trail {k}", c.At(u, z0 - 1f), 0f, Line(c, u, z0 - 1f, z1 + 1f)); var fresh = last;
                        yield return Walk($"trail {k} back", c.At(uo, z1 + 1f), 180f, Line(c, uo, z1 + 1f, z0 - 1f)); var back = last;
                        Log($"  {(mode == 0 ? "before" : "after ")} {offs[k].Item1,-22}: {back.Dist / back.Time:0.00} m/s, effort {back.MeanEffort:0.0}, loose read {back.MeanLoose * 100f:0} cm, stamina {back.Spent:0.0}, strayed {back.MaxSide * 100f:0} cm off its line (fresh: {fresh.Dist / fresh.Time:0.00} m/s, effort {fresh.MeanEffort:0.0})");
                        if (mode == 1 && k == 3) Shot("14_trail_half_on_the_wall", c.At(uo - 1.6f, z0 + 6f) + Vector3.up * 1.7f, c.At(uo, z0 + 9f));
                    }
                }
            }
            finally { gs.footprintRead = was; }
        }

        static IEnumerator Run()
        {
            yield return Until(() => R && R.Ready); plays++;
            Time.captureFramerate = 60;
            var r = R; var c = r.Course; firstHash = r.CourseHash;
            r.Tall.gameObject.SetActive(false); r.Box.gameObject.SetActive(false); r.Sledge.gameObject.SetActive(false); // they shuttle later
            if (!r.ReviewLight) { r.SetReviewLight(true); yield return Frames(2); }
            Log($"review light {(r.Settings.reviewLightOnStart ? "on at start" : "OFF at start")} (F8); stills in it");
            Log($"course hash {r.CourseHash:X8}; game time fixed at 60 frames a s; player leg {r.Settings.player.leg} m, walk {r.Settings.player.walkSpeed} m/s");
            Shot("01_lanes", c.At(0f, MoveCourse.LaneZ0 - 14f) + Vector3.up * 7f, c.At(0f, MoveCourse.LaneZ0 + 30f));

            // ---- S0-MOVE-2: the capsule in ankle, knee and thigh snow, standing on the surface (before) and sinking (after) ----
            Log($"sinking: before = stand on the snow surface (S0-MOVE), after = stand on ground + packed snow, sink into loose snow (asset: {(r.Settings.sinkIntoLooseSnow ? "on" : "off")})");
            foreach (bool sink in new[] { false, true })
            {
                r.SetSink(sink); yield return Frames(2);
                foreach (int li in new[] { 2, 3, 4 })
                {
                    yield return StandAt(MoveCourse.Lanes[li].U, MoveCourse.LaneZ0 + 50f);
                    Log($"  {(sink ? "after " : "before")} {MoveCourse.Lanes[li].Name,-12}: {Stance(MoveCourse.Lanes[li].U)}");
                    SideShot($"0{(sink ? 8 : 7)}_{(sink ? "after" : "before")}_{li - 1}_{MoveCourse.Lanes[li].Name.Split(' ')[0]}", MoveCourse.Lanes[li].U, MoveCourse.LaneZ0 + 50f);
                }
            }
            r.SetSink(r.Settings.sinkIntoLooseSnow); yield return Frames(2);

            // ---- 100 m of each ground: three passes on the same line (2 and 3 walk the packed path), plus a sprint ----
            Log("100 m per ground, walking (pass 1 fresh, pass 2 back on its own path, pass 3 again):");
            var table = new Dictionary<string, MoveRig.Run[]>();
            foreach (var L in MoveCourse.Lanes)
            {
                var runs = new MoveRig.Run[3];
                yield return Walk(L.Name + " 1", c.At(L.U, MoveCourse.LaneZ0), 0f, Line(c, L.U, MoveCourse.LaneZ0, MoveCourse.LaneZ1)); runs[0] = last;
                yield return Walk(L.Name + " 2", c.At(L.U, MoveCourse.LaneZ1), 180f, Line(c, L.U, MoveCourse.LaneZ1, MoveCourse.LaneZ0)); runs[1] = last;
                yield return Walk(L.Name + " 3", c.At(L.U, MoveCourse.LaneZ0), 0f, Line(c, L.U, MoveCourse.LaneZ0, MoveCourse.LaneZ1)); runs[2] = last;
                table[L.Name] = runs;
                for (int k = 0; k < 3; k++) Log($"  {L.Name,-12} pass {k + 1}: {Row(runs[k])}");
                if (L.Name.StartsWith("thigh")) Shot("02_thigh_lane_track", c.At(L.U, MoveCourse.LaneZ0 + 40f) + new Vector3(-3f, 2.2f, -5f), c.At(L.U, MoveCourse.LaneZ0 + 52f));
            }
            // ---- S0-MOVE-4: back along your own trail, a little off its centre (the director's bug) ----
            yield return TrailOffsets(r, c);
            r.SetReviewLight(false); yield return Frames(2);
            Shot("15_packed_lanes_dusk_look", c.At(0f, MoveCourse.LaneZ0 + 2f) + Vector3.up * 5f, c.At(0f, MoveCourse.LaneZ0 + 25f));
            r.SetReviewLight(true); yield return Frames(2);
            Shot("03_lanes_packed", c.At(0f, MoveCourse.LaneZ0 + 2f) + Vector3.up * 5f, c.At(0f, MoveCourse.LaneZ0 + 25f));
            // the thigh lane's trench (three passes): before = the 0.5 m ground grid only (S0-MOVE-2), after = the fine layer drawn
            var thigh = MoveCourse.Lanes[4];
            r.SetSink(true); yield return Frames(2);
            yield return StandAt(thigh.U, MoveCourse.LaneZ0 + 50f);
            Log($"  thigh lane trench after 3 passes: {Stance(thigh.U)}; drawn top beside {r.Prints.TopHeight(r.Valley.Player.transform.position.x + 1.1f, r.Valley.Player.transform.position.z) - r.Valley.Player.transform.position.y:0.00} m over the feet");
            foreach (bool fine in new[] { false, true })
            {
                r.Prints.SetDrawn(fine); yield return Frames(2);
                string tag = fine ? "after" : "before";
                SideShot($"09_trench_side_{tag}", thigh.U, MoveCourse.LaneZ0 + 50f);
                var pp = r.Valley.Player.transform.position; var eyeAt = pp + Vector3.up * (EyeShare * r.Valley.Player.Settings.height) + new Vector3(0f, 0f, 0.4f); // just in front of the body (behind it, the camera was inside the capsule)
                Shot($"13_trench_at_eye_height_{tag}", eyeAt, new Vector3(pp.x, r.Prints.TopHeight(pp.x, pp.z + 5f), pp.z + 5f));
                Shot($"11_trench_from_above_{tag}", c.At(thigh.U - 2.2f, MoveCourse.LaneZ0 + 44f) + Vector3.up * 2.8f, r.Valley.Player.transform.position + Vector3.up * 0.4f);
            }
            Log($"  fine snow layer: {r.Prints.PressedPoints} pressed points, {r.Prints.HiddenPoints} ground points drawn fine, {r.Prints.Tiles} tiles, worst tile rebuild {r.WorstPrintsMs:0.0} ms");
            r.SetSink(r.Settings.sinkIntoLooseSnow); yield return Frames(2);
            yield return Walk("firm sprint", c.At(MoveCourse.Lanes[0].U, MoveCourse.LaneZ0), 0f, Line(c, MoveCourse.Lanes[0].U, MoveCourse.LaneZ0, MoveCourse.LaneZ1), true);
            Log($"  firm, sprinting: {Row(last)}");
            yield return Walk("ankle sprint", c.At(MoveCourse.Lanes[2].U, MoveCourse.LaneZ1), 180f, Line(c, MoveCourse.Lanes[2].U, MoveCourse.LaneZ1, MoveCourse.LaneZ0), true);
            Log($"  ankle (packed 3x), sprinting: {Row(last)}");

            // ---- ice: start and stop, against firm ground ----
            foreach (int li in new[] { 0, 5 })
            {
                var L = MoveCourse.Lanes[li];
                yield return Walk(L.Name + " start/stop", c.At(L.U, MoveCourse.LaneZ0), 0f, Line(c, L.U, MoveCourse.LaneZ0, MoveCourse.LaneZ0 + 30f), false, 120f, true);
                Log($"  {L.Name}: to 95% of walk speed in {last.T95:0.00} s; let go at {last.TopSpeed:0.00} m/s, stopped after {last.StopDist:0.00} m");
            }

            // ---- snow falls on the packed knee lane ----
            var knee = MoveCourse.Lanes[3];
            foreach (float h in new[] { 1f, 3f })
            {
                r.SnowFor(h); yield return Frames(2);
                yield return Walk($"knee after snow", c.At(knee.U, MoveCourse.LaneZ0), 0f, Line(c, knee.U, MoveCourse.LaneZ0, MoveCourse.LaneZ1));
                Log($"  knee lane after {h:0} more h of snow ({r.Settings.pack.fallCmPerHour * h:0} cm loose on the path): {Row(last)}");
            }

            // ---- the deep patch: player, tall walker, box ----
            Log($"deep patch: {MoveCourse.PatchZ1 - MoveCourse.PatchZ0:0} m of {MoveCourse.PatchDepth * 100f:0} cm snow; tall walker leg {r.Settings.tallWalker.leg} m, box clearance {r.Settings.box.leg} m");
            yield return StandAt(MoveCourse.PlayerPatchU + 3f, MoveCourse.PatchZ0 + 0.8f);
            Log($"  standing just inside the drift edge: {Stance(MoveCourse.PlayerPatchU + 3f)}");
            SideShot("10_drift_edge", MoveCourse.PlayerPatchU + 3f, MoveCourse.PatchZ0 + 0.8f, true);
            yield return Walk("player across the patch", c.At(MoveCourse.PlayerPatchU, MoveCourse.PatchZ0 - 2f), 0f, Line(c, MoveCourse.PlayerPatchU, MoveCourse.PatchZ0 - 2f, MoveCourse.PatchZ1 + 2f));
            Log($"  player (29 m incl. 2 m each side): {Row(last)}");
            r.Tall.gameObject.SetActive(true); r.Box.gameObject.SetActive(true); r.Sledge.gameObject.SetActive(true); r.Tall.Restart(); r.Box.Restart(); r.Sledge.Restart();
            float start = Time.time;
            yield return Until(() => Time.time - start > 360f || (r.Tall.Crossings.Count >= 3 && r.Sledge.Crossings.Count >= 3 && (r.Box.Crossings.Count >= 3 || r.Box.Stuck != "")));
            {   // sledge and box side by side in the patch
                r.Sledge.Walker.Place(c.At(MoveCourse.SledgeU, MoveCourse.PatchZ0 + 10f), 0f); r.Box.Walker.Place(c.At(MoveCourse.BoxU, MoveCourse.PatchZ0 + 10f), 0f);
                r.Tall.gameObject.SetActive(false); r.Box.enabled = false; r.Sledge.enabled = false; r.Box.Walker.Move = Vector2.zero; r.Sledge.Walker.Move = Vector2.zero; yield return Frames(30);
                var sp = r.Sledge.Walker.transform.position; var bp = r.Box.Walker.transform.position; var g = r.Valley.Ground;
                Log($"  in the patch: sledge base {sp.y - g.FirmHeight(sp.x, sp.z):0.00} m over the firm snow ({(g.SurfaceHeight(sp.x, sp.z) - sp.y) * 100f:0} cm under the top); box {bp.y - g.FirmHeight(bp.x, bp.z):0.00} m over the firm snow ({(g.SurfaceHeight(bp.x, bp.z) - bp.y) * 100f:0} cm under the top)");
                Shot("12_sledge_vs_box", c.At(-7.5f, MoveCourse.PatchZ0 + 6.5f) + Vector3.up * 1.6f, c.At(-7.5f, MoveCourse.PatchZ0 + 10f) + Vector3.up * 0.2f);
                r.Box.enabled = true; r.Sledge.enabled = true;
            }
            Shot("04_deep_patch_movers", c.At(-20f, MoveCourse.PatchZ0 - 10f) + Vector3.up * 6f, c.At(-8f, (MoveCourse.PatchZ0 + MoveCourse.PatchZ1) * 0.5f));
            Log($"  tall walker crossings: {string.Join(", ", r.Tall.Crossings.Select(x => x.ToString("0.0") + " s"))} (25 m)");
            Log($"  box crossings: {(r.Box.Crossings.Count > 0 ? string.Join(", ", r.Box.Crossings.Select(x => x.ToString("0.0") + " s")) : "none")} {r.Box.Stuck} ({MoveRules.KPa(r.Settings.box):0} kPa: sinks {MoveRules.SinkShare(r.Settings.bearing, r.Settings.box) * 100f:0}% of the loose snow)");
            Log($"  sledge crossings: {(r.Sledge.Crossings.Count > 0 ? string.Join(", ", r.Sledge.Crossings.Select(x => x.ToString("0.0") + " s")) : "none")} {r.Sledge.Stuck} ({r.Settings.sledge.massKg:0} kg on {r.Settings.sledge.contactM2} m2 = {MoveRules.KPa(r.Settings.sledge):0.00} kPa: sinks {MoveRules.SinkShare(r.Settings.bearing, r.Settings.sledge) * 100f:0}% = {MoveRules.SinkShare(r.Settings.bearing, r.Settings.sledge) * MoveCourse.PatchDepth * 100f:0} cm; walk {r.Settings.sledge.walkSpeed} m/s, 25 m on firm = {25f / r.Settings.sledge.walkSpeed:0.0} s)");
            r.Tall.gameObject.SetActive(false); r.Box.gameObject.SetActive(false); r.Sledge.gameObject.SetActive(false);

            // ---- ramps: up, then down the far side ----
            Log($"ramps: {MoveCourse.RampUp} m up, {MoveCourse.RampTop} m top, {MoveCourse.RampUp} m down; {MoveCourse.RampSnow * 100f:0} cm snow (ice ramp bare)");
            float topZ = MoveCourse.RampZ0 + MoveCourse.RampUp + MoveCourse.RampTop * 0.5f, endZ = c.RampEndZ + 2f;
            foreach (var rp in MoveCourse.Ramps)
            {
                string nm = rp.Ice ? $"ice {rp.Deg:0} deg" : $"{rp.Deg:0} deg";
                yield return Walk(nm + " up", c.At(rp.U, MoveCourse.RampZ0 - 3f), 0f, Line(c, rp.U, MoveCourse.RampZ0 - 3f, topZ), false, 120f);
                var up = last; float reached = up.EndAt.z - MoveCourse.RampZ0;
                Log($"  {nm,-11} up: {(up.TimedOut ? $"did not get up (got {Mathf.Clamp(reached, 0f, MoveCourse.RampUp):0.0} m of {MoveCourse.RampUp} m along)" : $"{up.Time:0.0} s")}{(up.Refused ? ", refused" : "")}{(up.Scramble ? ", scramble" : "")}{(up.Slid ? $", slid (top {up.MaxSlide:0.0} m/s)" : "")}; stamina spent {up.Spent:0}");
                if (rp.Deg >= 30f && !rp.Ice && reached > 2f && rp.Deg < 35f)
                    Shot("05_ramp_30_scramble", c.At(rp.U + 6f, MoveCourse.RampZ0 + 2f) + Vector3.up * 4f, up.EndAt);
                // down: from the top (put there if it could not climb)
                var top = c.At(rp.U, topZ);
                yield return Walk(nm + " down", top, 0f, Line(c, rp.U, topZ, endZ), false, 120f);
                Log($"  {nm,-11} down: {last.Time:0.0} s, top speed {last.MaxSpeed:0.0} m/s{(last.Slid ? $", SLID (top {last.MaxSlide:0.0} m/s)" : "")}");
            }

            // ---- two routes between the same two points ----
            var A = c.RouteA(); var B = c.RouteB();
            float la = 0f, lb = 0f; for (int k = 1; k < A.Length; k++) la += Vector3.Distance(A[k], A[k - 1]); for (int k = 1; k < B.Length; k++) lb += Vector3.Distance(B[k], B[k - 1]);
            yield return Walk("route A", A[0], 0f, A.Skip(1).ToArray()); var ra = last;
            yield return Walk("route B", B[0], 0f, B.Skip(1).ToArray()); var rb = last;
            Shot("06_routes", c.At(-14f, 4f) + Vector3.up * 14f, c.At(4f, 34f));
            float climb = B.Max(p => p.y) - B[0].y;
            Log($"two routes, same two points ({Vector3.Distance(A[0], A[A.Length - 1]):0} m apart):");
            Log($"  A straight through the deep patch ({la:0} m, 25 m of it {MoveCourse.PatchDepth * 100f:0} cm deep): {Row(ra)}");
            Log($"  B round over the scoured side ({lb:0} m, {climb:0.0} m up, {MoveCourse.ScourDepth * 100f:0} cm snow): {Row(rb)}");
            string win = ra.Time < rb.Time ? "A" : "B"; float ratio = Mathf.Max(ra.Time, rb.Time) / Mathf.Max(0.01f, Mathf.Min(ra.Time, rb.Time));
            Log($"  faster: route {win} by {Mathf.Abs(ra.Time - rb.Time):0} s ({ratio:0.0}x); stamina A {ra.Spent:0} vs B {rb.Spent:0}");
            yield return Walk("route B run", B[0], 0f, B.Skip(1).ToArray(), true);
            Log($"  B running (Shift held; the deep snow and the bar decide when you can): {Row(last)}");
            yield return Walk("route A again", A[0], 0f, A.Skip(1).ToArray());
            Log($"  A again, on its own packed path: {Row(last)}");

            // ---- the old stamina by the second, for comparison (fresh course) ----
            var st = r.Settings.stamina; float oldDrain = st.drain, oldPerM = st.drainPerMetre;
            st.drain = PerSecond; st.drainPerMetre = 0f;
            try
            {
                float bound0 = r.BoundAt; r.Valley.Rebuild();
                yield return Until(() => R && R.Ready && R.BoundAt != bound0); r = R; c = r.Course;
                r.Tall.gameObject.SetActive(false); r.Box.gameObject.SetActive(false); r.Sledge.gameObject.SetActive(false);
                Log($"for comparison, the old stamina by the second: drain {PerSecond} per s, 0 per m (fresh course; the asset is {oldDrain} per s, {oldPerM} per m):");
                foreach (int li in new[] { 2, 3, 4 })
                {
                    var L = MoveCourse.Lanes[li];
                    yield return Walk(L.Name + " per s", c.At(L.U, MoveCourse.LaneZ0), 0f, Line(c, L.U, MoveCourse.LaneZ0, MoveCourse.LaneZ1));
                    Log($"  {L.Name,-12} pass 1: {Row(last)}");
                }
                yield return Walk("patch per s", c.At(MoveCourse.PlayerPatchU, MoveCourse.PatchZ0 - 2f), 0f, Line(c, MoveCourse.PlayerPatchU, MoveCourse.PatchZ0 - 2f, MoveCourse.PatchZ1 + 2f));
                Log($"  deep patch (29 m): {Row(last)}");
                var A2 = c.RouteA(); var B2 = c.RouteB();
                yield return Walk("route A per s", A2[0], 0f, A2.Skip(1).ToArray()); Log($"  route A: {Row(last)}");
                yield return Walk("route B per s", B2[0], 0f, B2.Skip(1).ToArray()); Log($"  route B: {Row(last)}");
            }
            finally { st.drain = oldDrain; st.drainPerMetre = oldPerM; }

            // ---- cost ----
            Log($"frame: worst chunk rebuild {r.WorstRebuildMs:0.0} ms (paths redraw their chunks), worst fine tile {r.WorstPrintsMs:0.0} ms, worst fine flush in one frame {r.WorstFlushMs:0.0} ms (budget {r.Prints.BudgetMs:0} ms); packed points {r.Pack.Points}; camera never lower than {r.MinCamClear:0.00} m over the drawn snow");
            r.StopDriving();

            // ---- Play twice ----
            yield return Frames(2);
            float oldBind = r.BoundAt; replay = true; EditorApplication.isPlaying = false;
            // the project enters Play without reloading the scene, so the rig may be the same object: tell the Plays apart by the bind time
            yield return Until(() => R && R.Ready && R.BoundAt != oldBind);
            yield return Frames(5);
            var r2 = R;
            Log($"second Play: course {(r2.CourseHash == firstHash ? "SAME" : "DIFFERENT")} ({r2.CourseHash:X8}), packed points {r2.Pack.Points}, stamina {r2.PlayerBody.Stamina:0}");
            if (r2.CourseHash != firstHash || r2.Pack.Points != 0) { Fail("Play twice did not start clean"); yield break; }
            Done(0);
        }
    }
}
