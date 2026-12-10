using System.Collections;
using System.Collections.Generic;
using System.IO;
using GE.Survival.Core;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static GE.Survival.Dig2.EditorTools.Dig2SceneTools;

namespace GE.Survival.Dig2.EditorTools
{
    // S0-DIG-3 tools. Batch (call Unity.exe directly; MakeAssets with -quit, the check exits by itself):
    //   -executeMethod GE.Survival.Dig2.EditorTools.Dig3SceneTools.MakeAssets   settings + scene Survival_Dig3
    //   -executeMethod GE.Survival.Dig2.EditorTools.Dig3SceneTools.Check        rules in Play, measures, stills (+ -dig3video: frames)
    // Every line logged starts DIG3.
    public static class Dig3SceneTools
    {
        const string Root = "Assets/_Survival";
        public const string ScenePath = Root + "/Scenes/Survival_Dig3.unity";
        const string Dir = Root + "/Dig2/Settings";
        const string SettingsPath = Dir + "/Dig3Settings.asset", ValleyPath = Dir + "/Dig2ValleySettings.asset";
        const string CoreValley = Root + "/Settings/ValleySettings.asset";
        const string GhostMat = Root + "/Dig/Settings/DigGhost.mat", ToolMat = Root + "/Dig/Settings/DigPiece.mat";
        const string Stills = "../reports/playtest/2026-12-10_s0dig3/";
        const string Frames = "../reports/playtest/2026-12-10_s0dig3/frames/";

        [MenuItem("Survival/Make S0-DIG-3 assets and scene")]
        public static void MakeAssets()
        {
            var s = AssetDatabase.LoadAssetAtPath<Dig2Settings>(SettingsPath);
            if (!s) { s = ScriptableObject.CreateInstance<Dig2Settings>(); AssetDatabase.CreateAsset(s, SettingsPath); }
            s.startOption = GroundOption.A; s.size.startBig = true; s.level.startMode = LevelMode.Stake;
            s.ghostMaterial = AssetDatabase.LoadAssetAtPath<Material>(GhostMat); s.toolMaterial = AssetDatabase.LoadAssetAtPath<Material>(ToolMat);
            EditorUtility.SetDirty(s);
            var vs = AssetDatabase.LoadAssetAtPath<ValleySettings>(ValleyPath);
            if (!vs) { vs = Object.Instantiate(AssetDatabase.LoadAssetAtPath<ValleySettings>(CoreValley)); AssetDatabase.CreateAsset(vs, ValleyPath); }
            AssetDatabase.SaveAssets();
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var valley = new GameObject("SurvivalValley").AddComponent<SurvivalValley>(); valley.EditorSetSettings(vs);
            var rig = new GameObject("Dig3Rig").AddComponent<Dig2Rig>(); rig.EditorSet(s, valley);
            EditorUtility.SetDirty(valley); EditorUtility.SetDirty(rig); EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            Debug.Log("DIG3 assets and scene written: " + ScenePath);
        }

        // ---------------- the batch Play check ----------------
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static bool running, replay, video; static int errors, fails; static string firstError = "";
        static double t0; static readonly List<string> results = new List<string>();

        public static void Check()
        {
            video = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-dig3video") >= 0;
            running = true; errors = 0; fails = 0; firstError = ""; replay = false; results.Clear();
            Directory.CreateDirectory(Stills); if (video) Directory.CreateDirectory(Frames);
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
        static void Done()
        {
            running = false; EditorApplication.update -= Step; Application.logMessageReceived -= OnLog;
            Time.captureFramerate = 0; Time.timeScale = 1f;
            foreach (var r in results) Debug.Log("DIG3 result " + r);
            Debug.Log($"DIG3 errors logged: {errors}" + (errors > 0 ? " (first: " + firstError + ")" : "") + $", rule fails: {fails}");
            bool ok = errors == 0 && fails == 0;
            Debug.Log(ok ? "DIG3 CHECK PASSED" : "DIG3 CHECK FAILED");
            EditorApplication.Exit(ok ? 0 : 1);
        }
        static void Fail(string why) { Debug.Log("DIG3 FAILED: " + why); fails++; Done(); }
        static void Log(string s) { results.Add(s); Debug.Log("DIG3 " + s); }
        static void Expect(bool ok, string what) { Log((ok ? "OK   " : "FAIL ") + what); if (!ok) fails++; }

        static void Step()
        {
            if (!running) return;
            if (EditorApplication.timeSinceStartup - t0 > 1800) { Fail("timeout"); return; }
            if (!EditorApplication.isPlaying) { if (replay) { replay = false; EditorApplication.isPlaying = true; } return; }
            if (jobs.Count == 0) return;
            try { var top = jobs.Peek(); if (top.MoveNext()) { if (top.Current is IEnumerator inner) jobs.Push(inner); } else jobs.Pop(); }
            catch (System.Exception e) { Fail("exception: " + e); }
        }

        static SurvivalValley V => Object.FindAnyObjectByType<SurvivalValley>();
        static Dig2Rig R => Object.FindAnyObjectByType<Dig2Rig>();
        static Vector3 On(Dig2Rig rig, Vector2 p) => new Vector3(p.x, rig.Fine.SurfaceHeight(p.x, p.y), p.y);
        static IEnumerator Rebound(Dig2Rig rig, float before)
        {
            float give = Time.realtimeSinceStartup + 60f;
            while ((!rig.Ready || rig.BoundAt == before) && Time.realtimeSinceStartup < give) yield return null;
            yield return Wait(3);
        }
        static IEnumerator Fresh(Dig2Rig rig) { float b = rig.BoundAt; rig.StartOver(); yield return Rebound(rig, b); }

        // the dug profile through c along x, over +-span: depth at the deepest, width where 5 cm or more is dug
        static void Prof(Dig2Rig rig, Vector2 c, float span, out float depth, out float width)
        {
            depth = 0f; float x0 = float.MaxValue, x1 = float.MinValue;
            for (float dx = -span; dx <= span; dx += 0.02f)
            {
                float x = c.x + dx, d = MadeGround(rig, x, c.y) - rig.Fine.GroundHeight(x, c.y);
                depth = Mathf.Max(depth, d); if (d >= 0.05f) { x0 = Mathf.Min(x0, dx); x1 = Mathf.Max(x1, dx); }
            }
            width = x1 > x0 ? x1 - x0 : 0f;
        }
        // a spot within [r0, r1] of `from` (walked in rings) whose frozen-soil ground is within `tol` of `height` (or any height if
        // tol < 0) and whose snow is at least minSnow; nearest first
        static Vector2? Near(GroundData g, Vector2 from, float r0, float r1, float height, float tol, float minSnow, float maxSlope = 14f)
        {
            for (float r = r0; r <= r1; r += 1f) for (int k = 0; k < 72; k++)
            {
                float a = k * Mathf.PI * 2f / 72f; var c = from + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r;
                if (c.x < g.Origin.x + 8f || c.y < g.Origin.y + 8f || c.x > g.Origin.x + g.SizeX - 8f || c.y > g.Origin.y + g.SizeZ - 8f) continue;
                bool ok = true;
                for (float dz = -2f; dz <= 2f && ok; dz += 1f) for (float dx = -2f; dx <= 2f && ok; dx += 1f)
                    if (g.Kind(c.x + dx, c.y + dz) != GroundKind.FrozenSoil || g.Slope(c.x + dx, c.y + dz) > maxSlope) ok = false;
                if (!ok || g.SnowDepth(c.x, c.y) < minSnow) continue;
                if (tol >= 0f && Mathf.Abs(g.GroundHeight(c.x, c.y) - height) > tol) continue;
                return c;
            }
            return null;
        }
        static float SnowAround(Dig2Rig rig, Vector2 c, float r) => Dig2Rules.SnowVolume(rig.Fine.SnowField, c, r);

        // hold the button with the crosshair on `aim` (moved by `aimAt(t)` while held) until n strikes landed
        static IEnumerator HoldFor(Dig2Rig rig, Dig2Tool t, System.Func<float, Vector2> aimAt, int n, float maxSec = 12f)
        {
            if (rig.Tool != t) rig.SelectTool(t);
            int target = rig.Strikes + n; float t0 = Time.time; rig.Hold = true;
            while (rig.Strikes < target && Time.time - t0 < maxSec) { rig.AimOverride = On(rig, aimAt(Time.time - t0)); yield return null; }
            rig.Hold = false; yield return null;
        }

        static IEnumerator Run()
        {
            yield return Wait(30);
            var v = V; var rig = R;
            float give = Time.realtimeSinceStartup + 60f; while ((!rig || !rig.Ready) && Time.realtimeSinceStartup < give) { yield return null; rig = R; }
            if (!v || !rig || !rig.Ready) { Fail("valley or rig not ready"); yield break; }
            rig.UseInput = false; v.Input.enabled = false; rig.ShowHelp = false; rig.HasAimOverride = true;
            var s = rig.Settings;
            Expect(rig.Option == GroundOption.A && rig.Big && rig.Mode == LevelMode.Stake, $"starts on ground A, new sizes, level to the stake (option {rig.Option}, big {rig.Big}, mode {rig.Mode})");
            var g0 = rig.Fine.Data;
            var P = Find(g0, 4f, 0f, 5f); var S = P.HasValue ? Find(g0, 6f, 5f, 12f, P, 30f) : null;
            if (!P.HasValue || !S.HasValue) { Fail("test spots not found"); yield break; }
            var p = P.Value; var sp = S.Value;
            Log($"spots: flat {p} (snow {g0.SnowDepth(p.x, p.y):0.00} m), slope {sp} ({g0.Slope(sp.x, sp.y):0} deg)");
            void Stand(Vector2 at, Vector2 face) { v.Player.Place(new Vector3(at.x, 0f, at.y), Quaternion.LookRotation(new Vector3(face.x - at.x, 0f, face.y - at.y)).eulerAngles.y); }

            // 1. AIM FOLLOWS THE SWING: click on P1, turn to P2 during the wind-up; the bite is at P2
            Bare(rig, p, 4f); rig.SetBig(true);
            var p1 = p + new Vector2(-1.2f, 0f); var p2 = p + new Vector2(1.2f, 0.4f);
            Stand(p + new Vector2(0f, -2.2f), p); yield return Wait(5);
            rig.SelectTool(Dig2Tool.Pick); rig.AimOverride = On(rig, p1); yield return null;
            int sw0 = rig.Swings, st0 = rig.Strikes; rig.Hold = true;
            while (rig.Swings == sw0) yield return null;
            rig.Hold = false; yield return WaitSec(0.3f);
            rig.AimOverride = On(rig, p2);                                   // he turned the mouse during the wind-up
            float give2 = Time.time + 3f; while (rig.Strikes == st0 && Time.time < give2) yield return null;
            float dug1 = MadeGround(rig, p1.x, p1.y) - rig.Fine.GroundHeight(p1.x, p1.y), dug2 = MadeGround(rig, p2.x, p2.y) - rig.Fine.GroundHeight(p2.x, p2.y);
            Expect(Vector2.Distance(new Vector2(rig.LastImpact.x, rig.LastImpact.z), p2) < 0.05f && dug2 > 0.3f && dug1 < 0.05f, $"pick: the hit lands at the crosshair at the impact (dug {dug2:0.00} m there, {dug1:0.00} m at the click point)");
            yield return WaitSec(0.6f);

            // 2. SHOVEL: press = scoop, release = throw to the crosshair (at most 3 m)
            var Q = Near(rig.Fine.Data, p + new Vector2(0f, 12f), 0f, 60f, 0f, -1f, 0.3f, 10f);
            if (!Q.HasValue) { Fail("no spot with 0.3 m of snow found"); yield break; }
            var q = Q.Value; var body = q + new Vector2(0f, -1.6f);
            Stand(body, q); yield return Wait(5); rig.SelectTool(Dig2Tool.Shovel);
            float snowQ = rig.Fine.SnowDepth(q.x, q.y);
            var land = q + new Vector2(1.6f, 0.6f);                               // 2.6 m from the body
            float landBefore = rig.Fine.SnowDepth(land.x, land.y), around0 = SnowAround(rig, q, 6f);
            rig.AimOverride = On(rig, q); rig.Hold = true;
            give2 = Time.time + 3f; while (rig.Load <= 0f && Time.time < give2) yield return null;
            float load = rig.Load;
            rig.AimOverride = On(rig, land); rig.Hold = false;                   // aim at the landing spot, let go
            give2 = Time.time + 3f; while ((rig.Load > 0f || rig.Throwing) && Time.time < give2) yield return null;
            yield return Wait(2);
            Vector2 top = land; float best = -1f;
            for (float dz = -1.5f; dz <= 1.5f; dz += 0.0625f) for (float dx = -1.5f; dx <= 1.5f; dx += 0.0625f)
            { var c = land + new Vector2(dx, dz); float add = rig.Fine.SnowDepth(c.x, c.y); if (add > best) { best = add; top = c; } }
            Expect(load > 0.05f && Vector2.Distance(top, land) < 0.35f && rig.Fine.SnowDepth(land.x, land.y) > landBefore + 0.05f,
                $"shovel: scooped {load:0.00} m3 (snow {snowQ:0.00} m deep), the heap's top lands {Vector2.Distance(top, land):0.00} m from the crosshair, {Vector2.Distance(land, body):0.0} m from the body");
            Expect(Mathf.Abs(SnowAround(rig, q, 6f) - around0) < 0.01f + around0 * 0.003f, $"shovel: snow kept ({around0:0.00} -> {SnowAround(rig, q, 6f):0.00} m3)");
            // too far: lands 3 m away toward the crosshair
            var far = body + new Vector2(-5f, 4f); rig.AimOverride = On(rig, q + new Vector2(-0.8f, 0f)); rig.Hold = true;
            give2 = Time.time + 3f; while (rig.Load <= 0f && Time.time < give2) yield return null;
            rig.AimOverride = On(rig, far); rig.Hold = false;
            int ops0 = rig.Ops.Count; give2 = Time.time + 3f; while (rig.Ops.Count == ops0 || rig.Throwing) { if (Time.time > give2) break; yield return null; }
            var lastThrow = rig.Ops[rig.Ops.Count - 1];
            Expect(lastThrow.Act == DigAct.Throw && Mathf.Abs(Vector2.Distance(lastThrow.At, body) - s.shovel.throwMaxDistance) < 0.15f, $"shovel: a throw at a crosshair 6.4 m away lands {Vector2.Distance(lastThrow.At, body):0.00} m away");
            // LEVEL-PACK press, hold and carry: one scoop at the press; holding grows that load from the press spot only, while the
            // crosshair sweeps onto the heap; release throws there. The heap under the crosshair is never dug: it only grows.
            {
                var pressAt = q + new Vector2(-1.5f, 1f); var heap = top; float heap0 = rig.Fine.SnowDepth(heap.x, heap.y);
                int hsw0 = rig.Swings, hst0 = rig.Strikes; float tSweep = Time.time, heapMin = heap0;
                rig.AimOverride = On(rig, pressAt); rig.Hold = true;
                while (Time.time - tSweep < 1.6f)
                {
                    float hk = Mathf.Clamp01((Time.time - tSweep) / 1.0f);
                    rig.AimOverride = On(rig, Vector2.Lerp(pressAt, heap, hk)); heapMin = Mathf.Min(heapMin, rig.Fine.SnowDepth(heap.x, heap.y));
                    yield return null;
                }
                float held = rig.Load; int hswings = rig.Swings - hsw0;
                rig.Hold = false;
                give2 = Time.time + 3f; while ((rig.Load > 0f || rig.Throwing) && Time.time < give2) yield return null;
                yield return Wait(2);
                float heap1 = rig.Fine.SnowDepth(heap.x, heap.y);
                Expect(hswings == 1 && held > rig.ScoopVolume * 1.2f && held <= rig.BladeCapacity + 1e-3f && heapMin >= heap0 - 0.01f && heap1 > heap0,
                    $"shovel press-hold-carry: {hswings} swing, {rig.Strikes - hst0} edits, load grew to {held:0.00} of {rig.BladeCapacity:0.00} m3 (one scoop {rig.ScoopVolume:0.00}); heap under the swept crosshair {heap0:0.00} -> lowest {heapMin:0.00} -> {heap1:0.00} m after the throw");
            }
            Dig2SceneTools.Shot("shovel_heap", On(rig, body) + new Vector3(-2.5f, 2.2f, -1.5f), On(rig, q + new Vector2(0.5f, 0.5f)), Stills);

            // 3. SIZES: old and new pick and raise side by side (G flips)
            var ho = p + new Vector2(-6f, 6f); var hn = p + new Vector2(-2f, 6f); Bare(rig, (ho + hn) * 0.5f, 5f);
            Stand((ho + hn) * 0.5f + new Vector2(0f, -2f), (ho + hn) * 0.5f); yield return Wait(3);
            float soil0 = rig.Soil;
            rig.SetBig(false); rig.StrikeOp(rig.OpHere(Dig2Tool.Pick, On(rig, ho), Vector2.right)); float vOld = rig.Soil - soil0, msOld = rig.LastStrikeMs; int trisOld = rig.LastTris;
            Prof(rig, ho, 1.5f, out float dOld, out float wOld);
            rig.SetBig(true); soil0 = rig.Soil; rig.StrikeOp(rig.OpHere(Dig2Tool.Pick, On(rig, hn), Vector2.right)); float vNew = rig.Soil - soil0, msNew = rig.LastStrikeMs; int trisNew = rig.LastTris;
            Prof(rig, hn, 2.5f, out float dNew, out float wNew);
            Expect(vNew / Mathf.Max(1e-4f, vOld) > 6f, $"pick one swing: old {vOld:0.000} m3, {dOld:0.00} m deep, {wOld:0.00} m wide ({msOld:0.0} ms, {trisOld} tris); new {vNew:0.000} m3, {dNew:0.00} m deep, {wNew:0.00} m wide ({msNew:0.0} ms, {trisNew} tris) = x{vNew / Mathf.Max(1e-4f, vOld):0.0}");
            int toHole = 1; while (dNew < 0.6f && toHole < 10) { rig.StrikeOp(rig.OpHere(Dig2Tool.Pick, On(rig, hn), Vector2.right)); toHole++; Prof(rig, hn, 2.5f, out dNew, out wNew); }
            Log($"new pick: {toHole} swings at one spot -> a hole {dNew:0.00} m deep, {wNew:0.00} m wide; carried {rig.Soil:0.00} m3");
            var cam = (ho + hn) * 0.5f;
            Dig2SceneTools.Shot("pick_old_vs_new", On(rig, cam) + new Vector3(0f, 2.4f, -4.2f), On(rig, cam) + Vector3.down * 0.3f, Stills);
            var ro = p + new Vector2(-6f, 11f); var rn = p + new Vector2(-1.5f, 11f); Bare(rig, (ro + rn) * 0.5f, 5f); rig.Soil = 10f;
            rig.SetBig(false); rig.StrikeOp(rig.OpHere(Dig2Tool.Raise, On(rig, ro), Vector2.right)); float rOld = 10f - rig.Soil, hOld = rig.Fine.GroundHeight(ro.x, ro.y) - MadeGround(rig, ro.x, ro.y);
            rig.SetBig(true); float s1 = rig.Soil; rig.StrikeOp(rig.OpHere(Dig2Tool.Raise, On(rig, rn), Vector2.right)); float rNew = s1 - rig.Soil, hNew = rig.Fine.GroundHeight(rn.x, rn.y) - MadeGround(rig, rn.x, rn.y);
            Expect(rNew / Mathf.Max(1e-4f, rOld) > 6f, $"raise one swing: old {rOld:0.00} m3, {hOld:0.00} m high, brush {s.shape.radius * 2f:0.0} m; new {rNew:0.00} m3, {hNew:0.00} m high, brush {s.shape.radius * 2f * s.size.width:0.0} m");

            // 4. THE STAKE: driven into the ground under the snow; on a platform it reads the platform; never the feet
            yield return Fresh(rig); rig.SetBig(true);
            var K = Near(rig.Fine.Data, sp, 0f, 40f, 0f, -1f, 0.25f, 10f);
            if (!K.HasValue) { Fail("no snowy spot for the stake"); yield break; }
            var k = K.Value; Stand(k + new Vector2(0f, -2f), k); yield return Wait(5);
            float snowK = rig.Fine.SnowDepth(k.x, k.y), feet = v.Player.transform.position.y;
            rig.AimOverride = On(rig, k); yield return null; rig.PlantStake();
            Expect(rig.Stake.Planted && Mathf.Abs(rig.Stake.Target - rig.Fine.GroundHeight(k.x, k.y)) < 1e-3f, $"stake on {snowK:0.00} m of snow: height {rig.Stake.Target:0.00} = the ground under the snow (snow top {rig.Fine.SurfaceHeight(k.x, k.y):0.00}, feet {feet:0.00})");
            // a platform: raise a mound, stand on it, drive the stake into the slope below: the stake is the slope's ground, not the feet
            var plat = k + new Vector2(-6f, 0f); Bare(rig, plat, 3f); rig.Soil = 20f;
            for (int n = 0; n < 5; n++) rig.StrikeOp(rig.OpHere(Dig2Tool.Raise, On(rig, plat), Vector2.right));
            Stand(plat, k); yield return Wait(8);
            float feetP = v.Player.transform.position.y; var k2 = plat + new Vector2(2.5f, 0.5f);
            rig.AimOverride = On(rig, k2); yield return null; rig.PlantStake();
            Expect(Mathf.Abs(rig.Stake.Target - rig.Fine.GroundHeight(k2.x, k2.y)) < 1e-3f && Mathf.Abs(feetP - rig.Stake.Target) > 0.2f, $"standing on a platform (feet {feetP:0.00}): the stake reads the ground it is driven into ({rig.Stake.Target:0.00})");
            rig.AimOverride = On(rig, plat); yield return null; rig.PlantStake(); float platTop = rig.Fine.GroundHeight(plat.x, plat.y);
            Expect(Mathf.Abs(rig.Stake.Target - platTop) < 1e-3f, $"driven into the platform: the platform's top ({platTop:0.00})");
            rig.NudgeStake(2f); Expect(Mathf.Abs(rig.Stake.Offset - 2f * s.level.stakeNudge) < 1e-4f, $"wheel nudge x2: +{rig.Stake.Offset * 100f:0} cm");
            rig.NudgeStake(-2f);

            // 5. LEVEL to the stake 20 m away, through the snow (the real swing path, held), and refused 30 m away
            Stand(k + new Vector2(0f, -2f), k); yield return Wait(5);
            rig.AimOverride = On(rig, k); yield return null; rig.PlantStake(); float target = rig.Stake.Target;
            Expect(Vector2.Distance(rig.Stake.At, k) < 0.01f && rig.Stake.Offset == 0f, "the stake moved back to the snowy spot");
            var LV = Near(rig.Fine.Data, k, 19f, 22f, target, 0.4f, 0f, 10f);
            if (!LV.HasValue) { Fail("no spot 19-22 m from the stake within 0.4 m of its height"); yield break; }
            var lv = LV.Value; Stand(lv + new Vector2(0f, -2.2f), lv); yield return Wait(5);
            float snowLv = rig.Fine.SnowDepth(lv.x, lv.y); rig.Soil = 6f; rig.LargeBrush = false;
            rig.SelectTool(Dig2Tool.Level); rig.AimOverride = On(rig, lv); yield return null; rig.SendMessage("LateUpdate");
            Dig2SceneTools.Shot("level_preview", On(rig, lv) + new Vector3(-2.5f, 2.6f, -3.2f), On(rig, lv), Stills);
            float cutP = rig.LevelCut, fillP = rig.LevelFill;
            yield return HoldFor(rig, Dig2Tool.Level, _ => lv, 14, 20f);
            float off = 0f; for (float dz = -0.5f; dz <= 0.5f; dz += 0.1f) for (float dx = -0.5f; dx <= 0.5f; dx += 0.1f) off = Mathf.Max(off, Mathf.Abs(rig.Fine.GroundHeight(lv.x + dx, lv.y + dz) - target));
            Expect(off < 0.04f && rig.Fine.SnowDepth(lv.x, lv.y) < 0.02f, $"level {Vector2.Distance(lv, k):0} m from the stake, under {snowLv:0.00} m of snow: 14 swings -> the ground within 0.5 m is {off:0.000} m off the stake; the preview said cut {cutP:0.00} / fill {fillP:0.00} m3");
            var OUT = Near(rig.Fine.Data, k, 28f, 34f, 0f, -1f, 0f, 20f);
            if (!OUT.HasValue) { Fail("no spot 28-34 m from the stake"); yield break; }
            var outP = OUT.Value; Stand(outP + new Vector2(0f, -2f), outP); yield return Wait(5);
            int opsOut = rig.Ops.Count; yield return HoldFor(rig, Dig2Tool.Level, _ => outP, 1, 3f); yield return WaitSec(0.8f);
            Expect(rig.Ops.Count == opsOut, $"{Vector2.Distance(outP, k):0} m from the stake: no swing lands ({rig.Status})");

            // 6. FLATTEN A BASE BY HAND: the large brush on a 12 x 12 m sloped patch, to the stake at its middle, soil from the cut only
            yield return Fresh(rig); rig.SetBig(true);
            var bc = sp; Stand(bc + new Vector2(0f, -2f), bc); yield return Wait(5);
            rig.AimOverride = On(rig, bc); yield return null; rig.PlantStake(); target = rig.Stake.Target; rig.LargeBrush = true;
            if (!rig.Stake.Planted) { Fail("the base stake was not planted"); yield break; } rig.SelectTool(Dig2Tool.Level);
            float bigR = s.level.largeRadius; Dig2Rules.CutFill(rig.Fine.GroundField, bc, 6f, target, out float needCut, out float needFill, out float flat0);
            float worstL = 0f; int swings = 0; float flat = flat0; var pts = new List<Vector2>();
            for (float dz = -4f; dz <= 4.01f; dz += 4f) for (float dx = -4f; dx <= 4.01f; dx += 4f) pts.Add(bc + new Vector2(dx, dz));
            for (int pass = 0; pass < 12 && flat < 0.9f; pass++)
            {
                foreach (var c in pts) { rig.StrikeOp(rig.OpHere(Dig2Tool.Level, On(rig, c), Vector2.right, target)); swings++; worstL = Mathf.Max(worstL, rig.LastStrikeMs); }
                Dig2Rules.CutFill(rig.Fine.GroundField, bc, 6f, target, out _, out _, out flat);
                yield return null;
            }
            Log($"flatten a 12 m patch ({g0.Slope(bc.x, bc.y):0} deg, needs cut {needCut:0.0} / fill {needFill:0.0} m3) with the {bigR * 2f:0} m brush: {swings} swings -> {flat * 100f:0}% within 3 cm (from {flat0 * 100f:0}%), soil left {rig.Soil:0.0} m3; at {rig.SwingSeconds(Dig2Tool.Level):0.00} s a swing = {swings * rig.SwingSeconds(Dig2Tool.Level):0} s of swinging (plus walking between 9 spots 4 m apart); worst strike {worstL:0.0} ms");
            Dig2SceneTools.Shot("flatten_base", On(rig, bc) + new Vector3(-9f, 6f, -8f), On(rig, bc), Stills);
            rig.LargeBrush = false;

            // 7. SAVE and LOAD: the op log and the stake come back
            var save = rig.MakeSave(); string json = save.ToJson(); string before = Probe(rig, bc);
            yield return Fresh(rig); Expect(!rig.Stake.Planted, "start over clears the stake");
            float b0 = rig.BoundAt; rig.Restore(DigSave.FromJson(json)); yield return Rebound(rig, b0);
            string after = Probe(rig, bc);
            Expect(rig.Stake.Planted && Mathf.Abs(rig.Stake.Target - target) < 1e-4f && before == after, $"save {json.Length / 1024f:0.0} KB ({save.Ops.Count} ops) and load: stake back, ground the same ({before} / {after}); replay {rig.ReplayMs:0} ms");

            if (video) yield return Video(p);

            // Play twice: a fresh valley, nothing dug, no stake
            Log($"first Play totals: strikes {rig.Strikes}");
            replay = true; EditorApplication.isPlaying = false;
            yield return null; yield return Wait(60);
            rig = R; give = Time.realtimeSinceStartup + 60f; while ((!rig || !rig.Ready) && Time.realtimeSinceStartup < give) { yield return null; rig = R; }
            Expect(rig.Soil == 0f && rig.Ops.Count == 0 && V.Ground.Edits.Count == 0 && !rig.Stake.Planted && rig.Load == 0f, $"second Play starts clean (option {rig.Option}, ops {rig.Ops.Count}, stake {rig.Stake.Planted}, hash {Hash(V)})");
            Done();
        }

        static string Probe(Dig2Rig rig, Vector2 c)
        {
            unchecked { int h = 17; for (float dz = -6f; dz <= 6f; dz += 0.5f) for (float dx = -6f; dx <= 6f; dx += 0.5f) h = h * 31 + Mathf.RoundToInt(rig.Fine.SurfaceHeight(c.x + dx, c.y + dz) * 1000f); return $"{h:X8}"; }
        }

        // ---------------- video: turn during the swing, scoop and throw, stake and level ----------------
        static IEnumerator Video(Vector2 p)
        {
            var v = V; var rig = R;
            yield return Fresh(rig); rig.SetBig(true);
            var spot = p + new Vector2(4f, 20f);
            var grab = new GameObject("Grabber").AddComponent<Anim.FrameGrabber>(); grab.Cam = v.Camera.Cam;
            var captions = new List<string>(); void Cap(string t) => captions.Add($"{grab.Count}\t{t}");
            v.Player.Place(new Vector3(spot.x - 1.2f, 0f, spot.y - 2.4f), 15f); v.Camera.ResetView(15f); v.Camera.Pitch = 30f;
            Time.captureFramerate = 30; grab.Begin(Frames);
            Cap("ground A, NEW sizes.  2 PICK: clicked left, turned right during the swing: the hit lands where the crosshair is at the impact");
            var a = spot + new Vector2(-1.2f, 0f); var b = spot + new Vector2(1.0f, 0.3f);
            yield return HoldFor(rig, Dig2Tool.Pick, t => Vector2.Lerp(a, b, Mathf.SmoothStep(0f, 1f, t / 0.9f)), 1);
            yield return WaitSec(0.2f);
            yield return HoldFor(rig, Dig2Tool.Pick, t => b + new Vector2(0.4f, 0.5f), 1);
            yield return WaitSec(0.5f);
            Cap("1 SHOVEL: press = scoop (hold and sweep = more scoops until the blade is full), let go = the snow lands at the crosshair");
            var s0 = spot + new Vector2(-1.5f, 1.4f);
            yield return HoldFor(rig, Dig2Tool.Shovel, t => s0 + new Vector2(Mathf.Min(1.6f, t * 1.6f), 0f), 2);
            rig.AimOverride = On(rig, spot + new Vector2(-2.6f, -0.6f)); rig.Hold = false; yield return WaitSec(0.8f);
            yield return HoldFor(rig, Dig2Tool.Shovel, t => s0 + new Vector2(0.4f, 0.5f), 1);
            rig.AimOverride = On(rig, spot + new Vector2(1.6f, 2.4f)); rig.Hold = false; yield return WaitSec(0.9f);
            Cap("4 LEVEL to the STAKE (E drives it in; wheel on it nudges the height). Orange = cut, blue = fill, white = the target height");
            rig.AimOverride = On(rig, spot + new Vector2(0f, 0.3f)); yield return null; rig.PlantStake(); rig.Soil += 1.5f;
            rig.SelectTool(Dig2Tool.Level); var lv = spot + new Vector2(1.6f, 0.8f);
            rig.AimOverride = On(rig, lv); yield return WaitSec(1.2f);
            yield return HoldFor(rig, Dig2Tool.Level, _ => lv, 4, 6f);
            Cap("B: the large level brush (8 m)");
            rig.LargeBrush = true; rig.AimOverride = On(rig, spot + new Vector2(2f, 3f)); yield return WaitSec(1.5f);
            yield return HoldFor(rig, Dig2Tool.Level, _ => spot + new Vector2(2f, 3f), 2, 4f);
            yield return WaitSec(1f); rig.LargeBrush = false;
            grab.End(); Time.captureFramerate = 0;
            File.WriteAllLines(Frames + "captions.txt", captions);
            Log($"video: {grab.Count} frames at 30 fps to {Frames}");
            Object.Destroy(grab.gameObject);
        }
    }
}
