using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using GE.Survival.AnimMix;
using GE.Survival.Core;
using GE.Survival.Terrain;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Playground.EditorTools
{
    // ANIM-2: the climb yard's tools.
    //   Patch(): bakes a 48 m square of the game's generated land (TerrainGen, the settings' seed) with a steep step in it into Playground/PlaygroundPatch.asset.
    //   -executeMethod GE.Survival.Playground.EditorTools.PlaygroundClimb.Gate   (no -quit; not -nographics) Play: the bot presses the climb key at every block of the ladders,
    //        at every real shape, goes down the level ladder, and takes the cut and the let-go on a set of them -> reports/anim/anim2/anim2_gate.txt. Exits by itself.
    //        ANIM2_ONLY=quick: a small part of it. ANIM2_PICK=<part of a line's name>: only those lines. ANIM2_FRAMES=<folder>: stills of the marked climbs, from the real follow camera.
    public static partial class PlaygroundClimb
    {
        const string Root = "Assets/_Survival"; public const string PatchPath = Root + "/Playground/PlaygroundPatch.asset"; const string Out = "../reports/anim/anim2/";
        public static MixSettings Mix() => AssetDatabase.LoadAssetAtPath<MixSettings>(Root + "/Anim/Mix/Settings/MixSettings.asset");

        public static PlaygroundPatch Patch(bool rebake = false)
        {
            var p = AssetDatabase.LoadAssetAtPath<PlaygroundPatch>(PatchPath); if (p && p.height != null && p.height.Length > 0 && !rebake) return p;
            var t = AssetDatabase.LoadAssetAtPath<TerrainSettings>(Root + "/Settings/TerrainSettings.asset"); if (!t) { Debug.LogError("PLAY patch: no TerrainSettings asset"); return p; }
            var gen = new TerrainGen(t.seed, t.shape) { Scale = TerrainOne.Scales[0] };
            const float step = 2f, R = 500f, size = 48f; int m = Mathf.RoundToInt(2f * R / step) + 1; var h = new float[m, m];
            for (int j = 0; j < m; j++) for (int i = 0; i < m; i++) h[i, j] = gen.Height(-R + i * step, -R + j * step);
            int w = Mathf.RoundToInt(size * 0.5f / step); float best = float.MaxValue; int bi = -1, bj = -1; float bRelief = 0f, bStep = 0f;
            for (int pass = 0; pass < 3 && bi < 0; pass++)
                for (int j = w; j < m - w - 1; j++) for (int i = w; i < m - w - 1; i++)
                {
                    float d = Mathf.Max(Mathf.Abs(h[i + 1, j] - h[i, j]), Mathf.Abs(h[i, j + 1] - h[i, j])); if (d < (pass < 2 ? 2.2f : 1.4f) || d > 5f) continue;
                    float x = -R + i * step, z = -R + j * step, dist = x * x + z * z; if (dist >= best) continue;
                    float lo = float.MaxValue, hi = float.MinValue; for (int b = -w; b <= w; b += 2) for (int a = -w; a <= w; a += 2) { float v = h[i + a, j + b]; lo = Mathf.Min(lo, v); hi = Mathf.Max(hi, v); }
                    if (hi - lo > (pass == 0 ? 14f : 25f)) continue;
                    best = dist; bi = i; bj = j; bRelief = hi - lo; bStep = d;
                }
            if (bi < 0) { Debug.LogError("PLAY patch: no steep step found in the land within 500 m of the start"); return p; }
            float cx = -R + bi * step, cz = -R + bj * step; var info = gen.Info(cx, cz);
            if (!p) { p = ScriptableObject.CreateInstance<PlaygroundPatch>(); AssetDatabase.CreateAsset(p, PatchPath); }
            p.seed = t.seed; p.cell = 0.5f; p.n = Mathf.RoundToInt(size / p.cell) + 1; p.worldAt = new Vector2(cx, cz); p.height = new float[p.n * p.n]; float min = float.MaxValue, max = float.MinValue;
            for (int j = 0; j < p.n; j++) for (int i = 0; i < p.n; i++) { float v = gen.Height(cx - size * 0.5f + i * p.cell, cz - size * 0.5f + j * p.cell); p.height[j * p.n + i] = v; min = Mathf.Min(min, v); max = Mathf.Max(max, v); }
            for (int i = 0; i < p.height.Length; i++) p.height[i] -= min;
            p.note = $"seed {t.seed}, the game's land round ({cx:0}, {cz:0}) m, {size:0} m square, {max - min:0.0} m of relief, a {bStep:0.0} m rise over 2 m in it, nearest water: {info.Water}{(info.Water == PointWater.None ? "" : $" {info.WaterDist:0} m off")}";
            EditorUtility.SetDirty(p); AssetDatabase.SaveAssets(); Debug.Log("PLAY patch baked: " + p.note); return p;
        }
        public static void RebakeAndQuit() { int code = 0; try { Patch(true); PlaygroundTools.MakeScene(); } catch (System.Exception e) { Debug.LogException(e); code = 1; } EditorApplication.Exit(code); }

        // ---------------- the gate ----------------
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static bool running; static int errors; static string firstError = ""; static double t0;
        static readonly StringBuilder log = new StringBuilder(); static readonly List<string> fails = new List<string>(); static string framesDir;
        static void Log(string s) { SlotSay(s); log.AppendLine(s); Debug.Log("ANIM2 " + s); }
        public static void Gate()
        {
            running = true; errors = 0; firstError = ""; log.Clear(); fails.Clear(); Directory.CreateDirectory(Out);
            shotPick = System.Environment.GetEnvironmentVariable("ANIM2_SHOT"); if (string.IsNullOrEmpty(shotPick)) shotPick = null; shotSide = shotPick != null; shotStep = shotPick != null ? 0.1f : 0.35f; /* ANIM-3: ANIM2_SHOT=<a block line's whole name>: stills of that climb every 0.1 s, from behind and from his side */ framesDir = System.Environment.GetEnvironmentVariable("ANIM2_FRAMES"); if (!string.IsNullOrEmpty(framesDir)) Directory.CreateDirectory(framesDir);
            Application.logMessageReceived += OnLog; PlaygroundTools.MakeScene(); EditorSceneManager.OpenScene(PlaygroundTools.ScenePath);
            jobs.Clear(); jobs.Push(Run()); t0 = EditorApplication.timeSinceStartup; EditorApplication.update += Step; EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static void OnLog(string msg, string stack, LogType type) { if (type != LogType.Error && type != LogType.Exception && type != LogType.Assert) return; errors++; if (firstError == "") firstError = msg + " | " + (stack ?? "").Split('\n')[0]; }
        static void Done(int code)
        {
            running = false; EditorApplication.update -= Step; Application.logMessageReceived -= OnLog; Time.captureFramerate = 0;
            Log($"errors logged: {errors}" + (errors > 0 ? " (first: " + firstError + ")" : ""));
            SlotEnd();
            bool ok = code == 0 && errors == 0 && fails.Count == 0; Log(ok ? "ANIM2 GATE PASSED" : $"ANIM2 GATE FAILED ({fails.Count} lines)"); foreach (var f in fails) Log("   FAIL " + f);
            string only = System.Environment.GetEnvironmentVariable("ANIM2_ONLY"); File.WriteAllText(Out + (string.IsNullOrEmpty(only) ? "anim2_gate.txt" : "anim2_gate_" + only + ".txt"), log.ToString());
            EditorApplication.Exit(ok ? 0 : 1);
        }
        // ANIM-3: the slot rule against the camera without it, every frame of the whole gate: how far the camera is from the pose rules 1 to 6 gave
        // that frame (OpenAt), kept by the line the frames belong to. Outside the gap it may be 1 cm at most.
        static int slotFrames, slotLast = -1; static float slotWorst, slotWorstDeg; static readonly List<string> slotLines = new List<string>(); static int slotAll, slotOnAll;
        static void SlotSee()
        {
            if (!EditorApplication.isPlaying || H == null || !H.Ready || H.Camera.Clip == null || Time.frameCount == slotLast) return; slotLast = Time.frameCount; slotAll++;
            float d = (H.Camera.transform.position - H.Camera.OpenAt).magnitude * 100f, a = Quaternion.Angle(H.Camera.transform.rotation, H.Camera.OpenRot); if (H.Camera.SlotNow > 0f) { slotFrames++; slotOnAll++; }
            slotWorst = Mathf.Max(slotWorst, d); slotWorstDeg = Mathf.Max(slotWorstDeg, a);
        }
        static void SlotSay(string s)
        {
            if (slotWorst > 1f || slotWorstDeg > 0.5f) { string nm = s.Split('|')[0].Trim(); slotLines.Add($"{nm}: {slotWorst:0.0} cm, {slotWorstDeg:0} deg, {slotFrames} frames"); if (!nm.Contains("1.0 m gap") && !nm.StartsWith("9b gap") && !nm.StartsWith("9c") /* two test boxes under 1.5 m apart, and he falls in: a slot too */) fails.Add($"{nm}: the slot rule moves the camera {slotWorst:0.0} cm, {slotWorstDeg:0} deg outside the gap (limit 1 cm; {slotFrames} frames)"); }
            slotWorst = slotWorstDeg = 0f; slotFrames = 0;
        }
        static void SlotEnd() { SlotSay("the end"); log.AppendLine($"the slot rule: on in {slotOnAll} of {slotAll} frames; the camera moved by it over 1 cm in: {(slotLines.Count == 0 ? "nothing" : string.Join("; ", slotLines))}"); }
        static void Step()
        {
            if (!running) return;
            if (EditorApplication.timeSinceStartup - t0 > 7200) { Log("FAILED: timeout"); Done(1); return; }
            if (!EditorApplication.isPlaying || jobs.Count == 0) return;
            SlotSee();
            try { var top = jobs.Peek(); if (top.MoveNext()) { if (top.Current is IEnumerator inner) jobs.Push(inner); } else jobs.Pop(); if (jobs.Count == 0) Done(0); }
            catch (System.Exception e) { Log("FAILED: exception " + e); Done(1); }
        }
        static IEnumerator Frames(int n) { int f = Time.frameCount + n; while (Time.frameCount < f) yield return null; }
        static PlaygroundHost H => Object.FindAnyObjectByType<PlaygroundHost>();
        static Vector3 Flat(Vector3 v) { v.y = 0f; return v; }
        // ANIM-2b: slide of the hands and toes on the ground while crawling. A limb is "down" when it is within 7 cm of the surface under it in this frame and the last; what it moves along the surface then is slide
        sealed class Slide
        {
            readonly Transform[] t = new Transform[4]; readonly LedgeFind.Query q;
            public Slide(PlaygroundHost h) { var a = h.Mix.Anim; t[0] = a.GetBoneTransform(HumanBodyBones.LeftHand); t[1] = a.GetBoneTransform(HumanBodyBones.RightHand); t[2] = a.GetBoneTransform(HumanBodyBones.LeftToes); t[3] = a.GetBoneTransform(HumanBodyBones.RightToes); hip = a.GetBoneTransform(HumanBodyBones.Hips); q = h.Climber.Query(); }
            Transform hip; readonly System.Collections.Generic.List<Vector3> hips = new System.Collections.Generic.List<Vector3>();
            readonly System.Collections.Generic.List<Vector4>[] rec = { new System.Collections.Generic.List<Vector4>(), new System.Collections.Generic.List<Vector4>(), new System.Collections.Generic.List<Vector4>(), new System.Collections.Generic.List<Vector4>() }; readonly System.Collections.Generic.List<float> dts = new System.Collections.Generic.List<float>();
            public void Step()
            {
                dts.Add(Time.deltaTime); hips.Add(hip.position);
                for (int i = 0; i < 4; i++) { var p = t[i].position; float d = LedgeFind.Ray(q, p + Vector3.up * 0.4f, Vector3.down, 1.2f, out var hit) ? Vector3.Dot(p - hit.point, hit.normal) : 9f; rec[i].Add(new Vector4(p.x, p.y, p.z, d)); }
            }
            // 2c: stance only. A limb is in stance when it is low (within 4 cm of the lowest it gets over the surface) AND going back against the body (the push; the swing forward past the ground is not stance). Its slide = how far it then moves over the ground.
            public override string ToString()
            {
                string[] n = { "left hand", "right hand", "left toe", "right toe" }; var sb = new System.Text.StringBuilder();
                for (int i = 0; i < 4; i++)
                {
                    float min = 9f, all = 0f, sum = 0f, worst = 0f, downS = 0f, fwd = 0f; foreach (var v in rec[i]) min = Mathf.Min(min, v.w);
                    for (int k = 1; k < rec[i].Count; k++)
                    {
                        all += dts[k]; var dl = (Vector3)rec[i][k] - (Vector3)rec[i][k - 1]; var dh = hips[k] - hips[k - 1]; if (dh.sqrMagnitude < 1e-10f) continue;
                        bool stance = rec[i][k].w < min + 0.04f && rec[i][k - 1].w < min + 0.04f && Vector3.Dot(dl - dh, dh) < 0f;
                        if (stance) { float d = dl.magnitude; sum += d; worst = Mathf.Max(worst, d); downS += dts[k]; fwd += Vector3.Dot(dl, dh.normalized); }
                    }
                    sb.Append($"{(i > 0 ? ", " : "")}{n[i]} in stance {downS / Mathf.Max(0.01f, all):P0} of the time, slides {(downS > 0.05f ? sum / downS * 100f : 0f):0} cm/s in stance ({(fwd >= 0f ? "the way he goes" : "back")} {Mathf.Abs(fwd) / Mathf.Max(0.01f, downS) * 100f:0} cm/s; worst {worst * 100f:0.0} cm a frame)");
                }
                return sb.ToString();
            }
        }
        sealed class Res
        {
            public float LegCm, LegS, HangLegCm; public string HangLegAt = ""; public string LegAt = ""; public string Note = "", OutNote = ""; public bool Started, Stuck, InBlock, Grounded; public float Secs, BackS, CamDeg, BackDeg, ViewOff, SquareDeg = -1f, WalkedCm = -1f, HandErr, SlideCm, CamCm, OutS, Hip, HipV, JumpCm, InCm, InS; public string JumpAt = "", InAt = "", JumpDbg = ""; public bool Held; public string HipAt = ""; public int HandMiss; public string HandAt = ""; public Vector3 End;
        }
        static void Still(string name, int n, bool side = false)
        {
            if (string.IsNullOrEmpty(framesDir)) return; var cam = H.Camera.Cam; const int W = 640, Ht = 360;
            float near0 = cam.nearClipPlane; if (side && squareYaw.HasValue) { /* ANIM-3: square on to the face he climbs (along it, level with his hips), the near blocks of the row cut away: what is behind the face is hidden by the block's own side, as a person standing beside him sees it */ var hp = H.Mix.Anim.GetBoneTransform(HumanBodyBones.Hips).position; var rt0 = Quaternion.Euler(0f, squareYaw.Value, 0f) * Vector3.right; cam.transform.position = hp + rt0 * 3f; cam.transform.LookAt(hp); cam.nearClipPlane = 1.6f; } else if (side) { var p = H.Player.transform.position; var rt0 = H.Player.transform.right; cam.transform.position = p + rt0 * 2.6f + Vector3.up * 0.6f; cam.transform.LookAt(p + Vector3.up * 0.6f); /* 2e: level with him, so the ground under his hands is seen edge on */ } // the follow camera puts itself back next frame
            var rt = RenderTexture.GetTemporary(W, Ht, 24); var old = cam.targetTexture; cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
            var tex = new Texture2D(W, Ht, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, W, Ht), 0, 0); tex.Apply(); RenderTexture.active = null; cam.targetTexture = old; cam.nearClipPlane = near0; RenderTexture.ReleaseTemporary(rt);
            File.WriteAllBytes(Path.Combine(framesDir, $"{name}_{n:00}.png"), tex.EncodeToPNG()); Object.DestroyImmediate(tex);
        }
        // one press of the climb key at a place. pass 0 = the whole climb, 1 = cut asked from outAt, 2 = let-go asked from outAt
        static Vector2 afterKey; // 2f: this move key goes down the frame control comes back and stays 0.5 s (S, A or D right after a landing)
        static bool heldOn; // 2f: in a held run the key stays down a second after control is back (a top narrower than 1 m: he must not walk on)
        static bool heldKey; // 2c: the move key is down before the climb key and stays down through the whole climb (how a player presses it)
        static float? squareYaw; static string shotPick; static bool shotSide; static float shotStep = 0.35f;
        static IEnumerator Try(Vector3 at, Vector3 face, Res r, int pass = 0, float outAt = 0f, string shots = null, bool keepView = false)
        {
            bool held = heldKey && pass == 0; r.Held = held;
            var h = H; var w = h.Player; var C = h.Climber; var M = h.Mix; var cam = h.Camera.Cam; h.Input.enabled = false; w.Move = Vector2.zero; w.Sprint = false;
            float yaw = Mathf.Atan2(face.x, face.z) * Mathf.Rad2Deg; w.Teleport(at + Vector3.up * 0.05f, yaw); if (!keepView) h.Camera.ResetView(yaw); h.Camera.Yaw = yaw; yield return Frames(keepView ? 90 : 45); float view0 = h.Camera.Yaw;
            // 2c2: the camera is watched from the frame the key is taken (the watch began 3 frames in: a swing round and back in the first frame was not seen)
            var camPrev = cam.transform.position; var camF = cam.transform.forward;
            void CamStep() { var cp = cam.transform.position; r.CamCm = Mathf.Max(r.CamCm, (cp - camPrev).magnitude * 100f); camPrev = cp; var cf = cam.transform.forward; r.CamDeg = Mathf.Max(r.CamDeg, Vector3.Angle(camF, cf)); camF = cf; }
            int miss0 = M.HandMiss, cuts0 = C.Cuts, drops0 = C.Drops; C.TestCut = C.TestDrop = false; if (held) { w.Yaw = yaw; w.Move = new Vector2(0f, 1f); } C.TestDir = face; C.TestKey = true; yield return null; CamStep(); if (held) w.Move = new Vector2(0f, 1f); yield return null; CamStep();
            { float wt = 0f, ws = 0f; int wn = 0; while (C.CatchPending && !M.Climbing && wt < 1.2f) { wt += Time.deltaTime; if (shots != null && shotSide && shots.StartsWith("pick_") && wt >= ws) { ws += 0.05f; squareYaw = yaw; Still(shots + "_jump_side", wn++, true); } if (held) w.Move = new Vector2(0f, 1f); CamStep(); yield return null; } } /* ANIM-3: a 2.0-2.4 m top: the jump first, the climb begins in the air */
            r.Note = C.WorldNote; r.Started = M.Climbing; if (!r.Started) { w.Move = Vector2.zero; yield return Frames(20); yield break; }
            var head = M.Anim.GetBoneTransform(HumanBodyBones.Head); var hips = M.Anim.GetBoneTransform(HumanBodyBones.Hips);
            bool In(Vector3 p) { var v = cam.WorldToViewportPoint(p); return v.z > 0.05f && v.x > 0f && v.x < 1f && v.y > 0f && v.y < 1f; }
            float t = 0f, nextShot = 0f, hipWas = M.FloorHip; int f = 0, shot = 0;
            // 2c: every limb and the body, one frame to the next (at 60 frames a second); and the body against the shape: hips, chest, head behind a face of it
            var A = M.Anim; var parts = new[] { hips, head, A.GetBoneTransform(HumanBodyBones.LeftHand), A.GetBoneTransform(HumanBodyBones.RightHand), A.GetBoneTransform(HumanBodyBones.LeftToes), A.GetBoneTransform(HumanBodyBones.RightToes), A.GetBoneTransform(HumanBodyBones.LeftLowerLeg), A.GetBoneTransform(HumanBodyBones.RightLowerLeg), A.GetBoneTransform(HumanBodyBones.Chest) };
            string[] partN = { "hips", "head", "left hand", "right hand", "left toe", "right toe", "left knee", "right knee", "chest" }; var was = new Vector3[parts.Length]; var q = C.Query(); var into = face; int[] body = { 0, 8, 1 }; string dbgWas = "";
            void Watch(string where)
            {
                float dt = Mathf.Max(1e-4f, Time.deltaTime);
                for (int i = 0; i < parts.Length; i++) { if (!parts[i]) continue; var p = parts[i].position; if (f > 2) { float j = (p - was[i]).magnitude / dt / 60f * 100f; if (j > r.JumpCm) { r.JumpCm = j; r.JumpAt = $"{partN[i]} at {t:0.00} s ({where})"; r.JumpDbg = $"moved {was[i].x:0.00} {was[i].y:0.00} {was[i].z:0.00} -> {p.x:0.00} {p.y:0.00} {p.z:0.00} || before: {dbgWas} || at: {M.Dbg} ## {M.Trace}"; } } was[i] = p; } dbgWas = M.Dbg + " ## " + M.Trace;
                if (M.ClimbNow != null) into = Quaternion.Euler(0f, M.ClimbYaw, 0f) * M.ClimbNow.into; into.y = 0f; if (into.sqrMagnitude < 0.01f) return; into.Normalize(); float worst = 0f; string who = "";
                foreach (int i in body) { if (!parts[i]) continue; var p = parts[i].position; if (LedgeFind.Ray(q, p - into * 1f, into, 1f, out var hit) && 1f - hit.distance > worst) { worst = 1f - hit.distance; who = partN[i]; } }
                if (worst > 0.05f) r.InS += Time.deltaTime; if (worst * 100f > r.InCm) { r.InCm = worst * 100f; r.InAt = $"{who} at {t:0.00} s ({where})"; }
                // ANIM-3: his knees and toes against the shape (the hang's legs were made for a ledge with nothing under it). Behind a face of it and under its top: inside
                float legs = 0f; string leg = "";
                for (int i = 4; i <= 7; i++) { if (!parts[i]) continue; var p = parts[i].position; if (LedgeFind.Ray(q, p - into * 1f, into, 1f, out var hit) && hit.normal.y < 0.5f /* a face, not a tilted top he stands on */ && 1f - hit.distance > legs && LedgeFind.Ray(q, p + Vector3.up * 4f, Vector3.down, 4f, out var over) && over.point.y - p.y > 0.08f /* on the top, a toe or a kneeling knee is in it by its own bone: not a leg in the wall */) { legs = 1f - hit.distance; leg = partN[i]; } }
                if (legs > 0.05f) r.LegS += Time.deltaTime; if (legs * 100f > r.LegCm) { r.LegCm = legs * 100f; r.LegAt = $"{leg} at {t:0.00} s ({where})"; }
                if (M.ClimbNow != null && (M.ClimbNow.name.Contains("freehang") || M.ClimbNow.name.Contains("braced")) && legs * 100f > r.HangLegCm) { r.HangLegCm = legs * 100f; r.HangLegAt = $"{leg} at {t:0.00} s ({where})"; }
            }
            while ((M.Climbing || M.ClimbExiting) && t < 16f)
            {
                t += Time.deltaTime; f++; if (pass == 1 && t >= outAt) C.TestCut = true; if (pass == 2 && t >= outAt) C.TestDrop = true; if (held) w.Move = new Vector2(0f, 1f);
                if (shots != null && shotPick != null) /* with ANIM2_SHOT: toes, hips and walker every frame, in the log */ { var tl9 = M.Anim.GetBoneTransform(HumanBodyBones.LeftToes).position; var tr9 = M.Anim.GetBoneTransform(HumanBodyBones.RightToes).position; var hp9 = M.Anim.GetBoneTransform(HumanBodyBones.Hips).position; Debug.Log($"ANIM2TRACE t {t:0.000} clip {(M.ClimbNow != null ? M.ClimbNow.name : "-")} {M.ClimbTime:0.00} exit {M.ClimbExiting} toeL y {tl9.y:0.00} z {tl9.z:0.00} toeR y {tr9.y:0.00} z {tr9.z:0.00} hips y {hp9.y:0.00} z {hp9.z:0.00} rel R {(tr9 - hp9) * 100f} L {(tl9 - hp9) * 100f} body {M.transform.position} {M.transform.eulerAngles.y:0} walker y {w.transform.position.y:0.00} z {w.transform.position.z:0.00}"); }
                Watch(M.ClimbExiting ? "the last blend" : M.ClimbNow != null ? "'" + M.ClimbNow.name + "'" : "-");
                CamStep();
                if (f > 3 && (!In(head.position) || !In(hips.position))) r.OutS += Time.deltaTime; r.Hip = Mathf.Min(r.Hip, M.FloorHip); r.HipAt = M.FloorHipAt; if (f > 0) r.HipV = Mathf.Max(r.HipV, Mathf.Abs(M.FloorHip - hipWas)); hipWas = M.FloorHip;
                if (shots != null && t >= nextShot) { if (shotSide) { squareYaw = shotPick != null && M.ClimbNow != null ? M.ClimbYaw : squareYaw; Still(shots + "_side", shot, true); } Still(shots, shot++); nextShot += shotStep; }
                yield return null;
            }
            r.BackS = t; var ak = heldOn && held ? new Vector2(0f, 1f) : afterKey; var pBack = w.transform.position; w.Move = ak; for (int k = 0; k < (heldOn && held ? 60 : ak != Vector2.zero ? 30 : 20) && pass == 0; k++) { t += Time.deltaTime; f++; w.Move = ak; Watch(afterKey != Vector2.zero ? "a move key after control came back" : "after control came back"); yield return null; } w.Move = Vector2.zero; if (heldOn && held) r.WalkedCm = Flat(w.transform.position - pBack).magnitude * 100f; if (ak != Vector2.zero) yield return Frames(40);
            C.TestCut = C.TestDrop = false; r.Stuck = t >= 16f; r.Secs = t; r.HandErr = C.HandErrCm; r.HandAt = C.HandErrAt; r.HandMiss = M.HandMiss - miss0; r.OutNote = C.Cuts > cuts0 || C.Drops > drops0 ? C.OutNote : "";
            if (pass == 2) yield return Frames(90); // the fall
            var p0 = w.transform.position; yield return Frames(45); r.End = w.transform.position; r.SlideCm = Flat(r.End - p0).magnitude * 100f; if (r.SlideCm > 3f) { var sl = Flat(r.End - p0); r.Note += $" | slide: {Vector3.Dot(sl, C.LastLedge.Into) * 100f:+0;-0} cm the way he climbed, {Vector3.Dot(sl, Vector3.Cross(Vector3.up, C.LastLedge.Into)) * 100f:+0;-0} cm to his right, {(r.End.y - p0.y) * 100f:+0;-0} cm up, from {(p0.y - C.LastLedge.Crest.y) * 100f:+0;-0} cm over the crest, {Flat(p0 - C.LastLedge.Crest).magnitude * 100f:0} cm from it; ground there {(Physics.Raycast(p0 + Vector3.up, Vector3.down, out var gh, 3f) ? Vector3.Angle(gh.normal, Vector3.up) : -1f):0} deg, on the ground {w.Grounded}"; } r.InBlock = C.InBlock(); r.Grounded = w.Grounded; r.BackDeg = Mathf.Abs(Mathf.DeltaAngle(view0, h.Camera.Yaw)); /* ANIM-6: the view is his alone: how far the climb turned it */ r.SquareDeg = float.IsNaN(C.SquareYaw) ? -1f : Mathf.Abs(Mathf.DeltaAngle(M.transform.eulerAngles.y, C.SquareYaw)); r.ViewOff = Mathf.Abs(Mathf.DeltaAngle(M.transform.eulerAngles.y, h.Camera.Yaw));
            if (shots != null) Still(shots, shot);
        }
        static string Line(string name, Res r) => !r.Started ? $"{name,-42} | NO START: {r.Note}"
            : $"{name,-42} | {r.Secs,5:0.00} s | hands off the surface {r.HandErr,5:0.0} cm, {r.HandMiss,3} not planted | hips lowered {-r.Hip * 100f,4:0} cm, {r.HipV * 100f,4:0.0} cm a frame at most | biggest move in a frame {r.JumpCm,5:0.0} cm ({r.JumpAt}) | in the shape {r.InCm,4:0.0} cm, {r.InS:0.00} s{(r.InCm > 5f ? " (" + r.InAt + ")" : "")} | knees and toes in it {r.LegCm,4:0.0} cm, {r.LegS:0.00} s{(r.LegCm > 5f ? " (" + r.LegAt + ")" : "")}{(r.OutNote != "" ? " | " + r.OutNote : "")} | slides after {r.SlideCm,4:0.0} cm | camera {r.CamCm,5:0.0} cm and {r.CamDeg,4:0.0} deg a frame, out of picture {r.OutS:0.00} s, turned {r.BackDeg,3:0} deg by the climb{(r.SquareDeg >= 0f ? $", {r.SquareDeg:0} deg off square to the wall" : "")} | control back {r.BackS:0.00} s{(r.WalkedCm >= 0f ? $", then {r.WalkedCm:0} cm on with the key held" : "")} | ends {r.End.y,5:0.00} m up{(r.InBlock ? " IN THE BLOCK" : "")}{(r.Stuck ? " STUCK" : "")} | {r.Note}{(r.Hip < -0.1f ? " | hips: " + r.HipAt : "")}{(r.HandErr > 10f ? " | worst hand: " + r.HandAt : "")}{(r.JumpCm > 15f ? " | JUMP " + r.JumpDbg : "")}";
        static void Check(string name, Res r, bool mustStart, float topY = float.NaN, bool camera = true)
        {
            if (!r.Started) { if (mustStart) fails.Add($"{name}: did not start ({r.Note})"); return; }
            if (r.Stuck) fails.Add($"{name}: never ended"); if (r.InBlock) fails.Add($"{name}: ends inside the shape");
            if (!float.IsNaN(topY) && Mathf.Abs(r.End.y - topY) > 0.2f) fails.Add($"{name}: ends {r.End.y:0.00} m up, the place he should stand is {topY:0.00} m");
            if (r.HandErr > 10f) fails.Add($"{name}: a hand {r.HandErr:0.0} cm off the real surface (limit 10)"); if (r.SlideCm > 3f) fails.Add($"{name}: slides {r.SlideCm:0.0} cm after the hand-back (limit 3)");
            if (r.JumpCm > 15f) fails.Add($"{name}: {r.JumpAt} moves {r.JumpCm:0.0} cm in one frame (limit 15)"); if (r.HangLegCm > 5f) fails.Add($"{name}: {r.HangLegAt} is {r.HangLegCm:0.0} cm inside the face in a hang (limit 5 cm)"); if (r.InCm > 10f) fails.Add($"{name}: {r.InAt} is {r.InCm:0.0} cm inside the shape, over 5 cm for {r.InS:0.00} s (limit 10 cm)"); if (r.Held && r.OutNote.StartsWith("let go")) fails.Add($"{name}: the held key let go ({r.OutNote})");
            var see = Object.FindAnyObjectByType<FreeClimber>(); if (camera && name.Contains("down from") && !(see && see.enabled)) camera = false; // ANIM-6: he looks away from the wall as he goes down; what looks through the wall is FreeClimber's, off in this pass (never off in play)
            if (camera && r.CamCm > 15f) fails.Add($"{name}: the real camera moves {r.CamCm:0.0} cm in a frame (limit 15)"); if (camera && r.OutS > 0f) fails.Add($"{name}: out of the picture {r.OutS:0.00} s");
            if (camera && r.CamDeg > 12f) fails.Add($"{name}: the view turns {r.CamDeg:0.0} deg in one frame (limit 12)"); if (r.SquareDeg > 10f && !(name.Contains(", then ") && r.ViewOff < 10f) /* ANIM-6: with a move key after it he turns to where the view looks, which is where he left it */ && !r.OutNote.StartsWith("too high")) /* ANIM-3: he let go from the hang and fell: he lands as his hips were turned, the view behind him */ fails.Add($"{name}: he ends {r.SquareDeg:0} deg off square to the wall (limit 10)"); if (r.BackDeg > 0.5f) fails.Add($"{name}: the climb turned the view {r.BackDeg:0} deg (0 wanted)");
        }

        static IEnumerator Run()
        {
            Time.captureFramerate = 60; while (H == null || !H.Ready || !H.Climber) yield return null; yield return Frames(30);
            var h = H; var C = h.Climber; var R = h.MixCopy.ledge; bool quick = System.Environment.GetEnvironmentVariable("ANIM2_ONLY") == "quick"; string pick = System.Environment.GetEnvironmentVariable("ANIM2_PICK"); bool all = string.IsNullOrEmpty(pick); var Q = C.Query();
            Log($"ANIM-2 gate. Limits (live, MixSettings.ledge): climbs {R.minHeight:0.00}-{R.maxHeight:0.00} m, box under {R.boxTo:0.0}, to top under {R.topTo:0.0}, free hang under {R.hangTo:0.0}, wall climb over; top at least {R.minDepth:0.0} m deep, {R.headroom:0.0} m of room; wall from {Q.WallFromDeg:0} deg, top up to {Q.TopMaxDeg:0} deg (the move rules' hands top), hands ground from {Q.HandsFromDeg:0} deg; down {R.downMin:0.0}-{R.downClimbTo:0.0} m by the climb down, to {R.downMax:0.0} m by the hang and drop");
            Log($"yard: {PlaygroundYard.Blocks.Count} blocks, {PlaygroundYard.Shapes.Count} real-shape places; not in the project: {(PlaygroundYard.Missing.Count == 0 ? "nothing" : string.Join("; ", PlaygroundYard.Missing))}");
            Log($"generated land: walk {h.PatchWalk:P0}, hands {h.PatchHands:P0}, refused {h.PatchRefused:P0} of its area");
            // ---- 1. every block of the ten ladders ----
            Log(""); Log("== 1. the ladders: the climb key at every block (whole climb, no input) ==");
            foreach (var b in PlaygroundYard.Blocks)
            {
                int k = Mathf.RoundToInt((b.H - 0.4f) / 0.2f); if (quick && !(k % 5 == 1 && (b.Row == 0 || b.Row == 2 || b.Row == 5 || b.Row == 8))) continue; if (!string.IsNullOrEmpty(pick) && !b.Name.Contains(pick)) continue;
                var r = new Res(); string shots = b.Row == 2 && k == 6 ? "block_1p6_toward20" : b.Row == 5 && k == 10 ? "block_2p4_away20" : b.Row == 8 && k == 8 ? "block_2p0_side20" : b.Row == 0 && k == 14 ? "block_3p2" : null; if (shots == null && shotPick != null && b.Name == shotPick) shots = "pick_" + b.Name.Replace(" ", "_").Replace(".", "p");
                if (R.jumpTo > 0f && b.H < R.jumpTo - 0.01f) { yield return JumpOn(b, false, shots); yield return JumpOn(b, true, null); continue; } // ANIM-3: a low top is taken by the jump: its own lines
                yield return Try(new Vector3(b.X, 0f, b.ZFront - 0.55f), Vector3.forward, r, 0, 0f, shots); Log(Line(b.Name, r));
                Check(b.Name, r, true, r.Started ? PlaygroundYard.TopAt(b, r.End.x, r.End.z - b.ZFront) : float.NaN);
                if (r.Started) { var r2 = new Res(); heldKey = true; heldOn = b.Dir == 2 && PlaygroundYard.DepthOf(b.H, b.Tilt, b.Dir) < 1f; /* a top tilted away that is under 1 m from its edge to where it meets the ground */ yield return Try(new Vector3(b.X, 0f, b.ZFront - 0.55f), Vector3.forward, r2); heldKey = heldOn = false; if (r2.WalkedCm > 15f) fails.Add($"{b.Name}, key held: walks on {r2.WalkedCm:0} cm with the key still held after the climb (limit 15: the top ends within 1 m, the key must be let go first)"); Log(Line(b.Name + ", key held", r2)); Check(b.Name + ", key held", r2, true, r2.Started ? PlaygroundYard.TopAt(b, r2.End.x, r2.End.z - b.ZFront) : float.NaN);
                    if (b.H <= 1.21f && r2.BackS > 2.8f) fails.Add($"{b.Name}, key held: control back after {r2.BackS:0.00} s (limit 2.8 on a step up to 1.2 m; no key: {r.BackS:0.00} s)"); }
            }
            // ---- 2. down the level ladder ----
            Log(""); Log("== 2. going down: the same key at the edge of every level block (stood on its top, facing out) ==");
            foreach (var b in PlaygroundYard.Blocks)
            {
                if (b.Row != 0) continue; int k = Mathf.RoundToInt((b.H - 0.4f) / 0.2f); if (quick && k % 4 != 1) continue; if (b.H < R.downFromM - 0.01f) continue; /* ANIM-3: under ledge.downFromM nothing in play climbs down (he walks off): those lines tested a path no key reaches */ if (!all && !("down from " + b.Name).Contains(pick)) continue;
                var r = new Res(); yield return Try(new Vector3(b.X, b.H, b.ZFront + 0.5f), Vector3.back, r, 0, 0f, shotPick == "down from " + b.Name ? "down_pick" : k == 9 ? "down_2p2" : k == 3 ? "down_1p0" : null); Log(Line("down from " + b.Name, r));
                Check("down from " + b.Name, r, b.H >= R.downMin && b.H <= R.downMax, 0f);
                if (r.Started) { var r2 = new Res(); heldKey = true; yield return Try(new Vector3(b.X, b.H, b.ZFront + 0.5f), Vector3.back, r2); heldKey = false; Log(Line("down from " + b.Name + ", key held", r2)); Check("down from " + b.Name + ", key held", r2, true, 0f); }
                if (r.Started && (k == 3 || k == 6 || k == 10)) for (int a = 0; a < 3; a++) { var r5 = new Res(); afterKey = a == 0 ? new Vector2(0f, -1f) : a == 1 ? new Vector2(-1f, 0f) : new Vector2(1f, 0f); yield return Try(new Vector3(b.X, b.H, b.ZFront + 0.5f), Vector3.back, r5); afterKey = Vector2.zero; string nm = "down from " + b.Name + ", then " + (a == 0 ? "S" : a == 1 ? "A" : "D"); Log(Line(nm, r5)); Check(nm, r5, true, float.NaN); }
            }
            // ---- 2c. 2c2: one climb straight after another, nothing reset between them but where he stands and looks (Coder 2's flash came only on a climb that was not the first after Play) ----
            Log(""); Log("== 2c. the second climb of a run: up a block, then down it at once; and down, then up at once (the view is not reset) ==");
            foreach (var b in PlaygroundYard.Blocks)
            {
                if (b.Row != 0) continue; int k = Mathf.RoundToInt((b.H - 0.4f) / 0.2f); if (k != 2 && k != 5 && k != 8 && k != 11) continue; if (b.H < R.downFromM - 0.01f) continue; if (!all && !("second " + b.Name).Contains(pick)) continue;
                var r = new Res(); yield return Try(new Vector3(b.X, 0f, b.ZFront - 0.55f), Vector3.forward, r); if (!r.Started) { Log($"second {b.Name}: the first climb did not start ({r.Note})"); continue; }
                var r2 = new Res(); yield return Try(new Vector3(b.X, b.H, b.ZFront + 0.5f), Vector3.back, r2, 0, 0f, k == 8 ? "second_down_2p0" : null, true); Log(Line("second, down from " + b.Name, r2)); Check("second, down from " + b.Name, r2, b.H >= R.downMin && b.H <= R.downMax, 0f);
                var r3 = new Res(); yield return Try(new Vector3(b.X, 0f, b.ZFront - 0.55f), Vector3.forward, r3, 0, 0f, null, true); Log(Line("third, up " + b.Name, r3)); Check("third, up " + b.Name, r3, true, r3.Started ? PlaygroundYard.TopAt(b, r3.End.x, r3.End.z - b.ZFront) : float.NaN);
                heldKey = true; var r4 = new Res(); yield return Try(new Vector3(b.X, b.H, b.ZFront + 0.5f), Vector3.back, r4, 0, 0f, null, true); heldKey = false; Log(Line("fourth, down from " + b.Name + ", key held", r4)); Check("fourth, down from " + b.Name + ", key held", r4, b.H >= R.downMin && b.H <= R.downMax, 0f);
            }
            // ---- 2b. a plain fall: he walks off the edge (no key). The camera is over the block behind him: it must not jump in when he drops under the top ----
            Log(""); Log($"== 2b. walking off the edge of a level block (no key; the follow camera's own clip: the fall is looked ahead {h.Camera.Clip.fallLeadS:0.0} s) ==");
            foreach (var b in PlaygroundYard.Blocks)
            {
                if (b.Row != 0) continue; int k = Mathf.RoundToInt((b.H - 0.4f) / 0.2f); if (k != 3 && k != 8 && k != 13) continue; string nm = "walk off block " + b.Name; if (!all && !nm.Contains(pick)) continue;
                var w = h.Player; var M = h.Mix; var cam = h.Camera.Cam; h.Input.enabled = false; w.Teleport(new Vector3(b.X, b.H + 0.05f, b.ZFront + 0.9f), 180f); h.Camera.ResetView(180f); h.Camera.Yaw = 180f; yield return Frames(45);
                var head = M.Anim.GetBoneTransform(HumanBodyBones.Head); var hips = M.Anim.GetBoneTransform(HumanBodyBones.Hips);
                bool In(Vector3 p) { var v = cam.WorldToViewportPoint(p); return v.z > 0.05f && v.x > 0f && v.x < 1f && v.y > 0f && v.y < 1f; }
                float t = 0f, rel = 0f, relAt = 0f, outS = 0f, lift = 9f, next = 0.3f; int shot = 0, f = 0; var fc = h.Camera; var prev = new Vector4(fc.DistNow, fc.RiseNow, fc.SideM, 0f); string sh = k == 8 ? "fall_2p0" : k == 3 ? "fall_1p0" : "fall_3p0";
                while (t < 3.2f)
                {
                    t += Time.deltaTime; f++; w.Yaw = 180f; w.Move = t < 1.6f ? new Vector2(0f, 1f) : Vector2.zero; var o = new Vector4(fc.DistNow, fc.RiseNow, fc.SideM, 0f); // what the clip itself moves the camera by in a frame (as the main scene's camera probe counts it)
                    float jm = Mathf.Max(Mathf.Max(Mathf.Abs(o.x - prev.x), Mathf.Abs(o.y - prev.y)), Mathf.Max(Mathf.Abs(o.z - prev.z), Mathf.Abs(prev.w - o.w))); if (f > 2 && jm > rel) { rel = jm; relAt = t; } prev = o; if (!In(head.position) || !In(hips.position)) outS += Time.deltaTime; lift = Mathf.Min(lift, fc.DistNow);
                    if (t >= next && shot < 12) { Still(sh, shot++); next += 0.2f; }
                    yield return null;
                }
                w.Move = Vector2.zero; { float tw = 0f; while ((M.Climbing || M.ClimbExiting) && tw < 8f) { tw += Time.deltaTime; yield return null; } } /* ANIM-3: at 2.0 and 3.0 m he climbs down now: the line waits for it (it left him in the climb for the next line) */ Log($"{nm,-42} | the camera's clip moves it {rel * 100f,5:0.0} cm a frame at most (at {relAt:0.00} s), out of picture {outS:0.00} s, boom in to {lift:0.00} m at the least | ends {w.transform.position.y:0.00} m up");
                var see = Object.FindAnyObjectByType<FreeClimber>(); if (!(see && see.enabled)) rel = outS = 0f; /* the same */ if (rel > 0.10f) fails.Add($"{nm}: the camera's clip moves it {rel * 100f:0.0} cm in a frame (limit 10)"); if (outS > 0.1f) fails.Add($"{nm}: head or hips out of the picture {outS:0.00} s");
            }
            // ---- 3. real shapes ----
            Log(""); Log("== 3. real shapes ==");
            var outs = new List<(string, Vector3, Vector3)>();
            foreach (var s in PlaygroundYard.Shapes)
            {
                if (!all && !s.Name.Contains(pick)) continue;
                var r = new Res(); string shots = s.Name.Contains("2 levels") ? "built_2_levels" : s.Name.Contains("3 levels") ? "built_3_levels" : s.Name.StartsWith("RockSlot") ? "rock_" + s.Name.Replace("RockSlot_", "").Replace(", ", "_").Replace(" ", "_") : s.Name == "stair model, from its side" ? "stair_side" : null;
                yield return Try(s.At, s.Face, r, 0, 0f, shots); Log(Line(s.Name, r)); Check(s.Name, r, false); if (r.Started) outs.Add((s.Name, s.At, s.Face));
                if (r.Started) { var r2 = new Res(); heldKey = true; yield return Try(s.At, s.Face, r2); heldKey = false; Log(Line(s.Name + ", key held", r2)); Check(s.Name + ", key held", r2, true); }
            }
            // the generated land and the crash site: the finder asked at many places, then the climb tried at a few it says yes to
            var dirs = new[] { Vector3.forward, Vector3.right, Vector3.back, Vector3.left };
            IEnumerator Probe(string what, List<(Vector3, Vector3)> places, string shotName)
            {
                var tally = new SortedDictionary<string, int>(); var yes = new List<(Vector3, Vector3, float)>();
                foreach (var (p, d) in places) { var l = LedgeFind.Find(C.Query(), p, d); tally[l.Verdict] = tally.TryGetValue(l.Verdict, out int n) ? n + 1 : 1; if (l.Ok && l.Height >= R.minHeight + 0.15f) yes.Add((p, d, l.Height)); }
                var sb = new StringBuilder(); foreach (var kv in tally) sb.Append($"{kv.Key} {kv.Value}, "); Log($"{what}: the finder asked at {places.Count} places: {sb}");
                yes.Sort((a, b2) => a.Item3.CompareTo(b2.Item3)); var picked = new List<(Vector3, Vector3, float)>();
                foreach (var y in yes) if (picked.Count == 0 || y.Item3 - picked[picked.Count - 1].Item3 >= 0.3f) picked.Add(y);
                int done = 0;
                foreach (var y in picked)
                {
                    if (done >= (quick ? 2 : 6)) break; var r = new Res(); string nm = $"{what}, a {y.Item3:0.00} m rise at ({y.Item1.x:0.0}, {y.Item1.z:0.0})";
                    yield return Try(y.Item1, y.Item2, r, 0, 0f, $"{shotName}_{y.Item3:0.00}".Replace('.', 'p')); Log(Line(nm, r)); Check(nm, r, false); if (done < 2 && r.Started) outs.Add((nm, y.Item1, y.Item2)); done++;
                    if (r.Started) { var r2 = new Res(); heldKey = true; yield return Try(y.Item1, y.Item2, r2); heldKey = false; Log(Line(nm + ", key held", r2)); Check(nm + ", key held", r2, true); }
                }
            }
            var land = new List<(Vector3, Vector3)>(); var c = h.Course;
            if (c.Patch) for (float v = 3f; v < c.Patch.Size - 3f; v += 1.5f) for (float u = 3f; u < c.Patch.Size - 3f; u += 1.5f)
            {
                float x = PlaygroundYard.PatchX + u, z = PlaygroundYard.PatchZ + v; if (c.PatchSlopeDeg(x, z) > 30f) continue;
                foreach (var d in dirs) land.Add((new Vector3(x, h.Player.SupportHeight(x, z), z), d));
            }
            if (all || "generated land".Contains(pick)) yield return Probe("generated land", land, "land_bank");
            var hull = new List<(Vector3, Vector3)>(); var cb = PlaygroundYard.CrashBounds;
            if (cb.size.x > 0f)
            {
                for (float x = cb.min.x; x <= cb.max.x; x += 1f) { hull.Add((new Vector3(x, 0f, cb.min.z - 0.6f), Vector3.forward)); hull.Add((new Vector3(x, 0f, cb.max.z + 0.6f), Vector3.back)); }
                for (float z = cb.min.z; z <= cb.max.z; z += 1f) { hull.Add((new Vector3(cb.min.x - 0.6f, 0f, z), Vector3.right)); hull.Add((new Vector3(cb.max.x + 0.6f, 0f, z), Vector3.left)); }
                // and from inside its footprint, on the ground between its parts
                for (float z = cb.min.z + 1f; z < cb.max.z; z += 2f) for (float x = cb.min.x + 1f; x < cb.max.x; x += 2f)
                {
                    var p = new Vector3(x, 0f, z); if (Physics.CheckCapsule(p + Vector3.up * 0.4f, p + Vector3.up * 1.5f, 0.3f, ~0, QueryTriggerInteraction.Ignore)) continue;
                    foreach (var d in dirs) hull.Add((p, d));
                }
            }
            if (all || "crash site hull".Contains(pick)) yield return Probe("crash site hull", hull, "crash_hull");
            // ---- 5. the hands band on the slope lanes ----
            // (Slide, below: how far a hand or toe moves while it is down on the surface)
            Log(""); Log($"== 5. hands on the ground (move rules: walk under {Q.HandsFromDeg:0} deg, hands to {Q.TopMaxDeg:0}; the blend begins {R.handsBlendDeg:0} deg before; hands layer {(h.Mix.HandsLayer ? "in the controller" : "MISSING: the walk stands in")}; clip speeds run {h.MixCopy.handsRunSpeed:0.00}, crawl {h.MixCopy.handsCrawlSpeed:0.00}, back {h.MixCopy.handsBackSpeed:0.00} m/s) ==");
            foreach (var l in c.Lanes)
            {
                if (l.Ground != Footing.Rock || l.Deg < 30f || l.Deg > 55f) continue; if (!string.IsNullOrEmpty(pick) && !("lane " + l.Name).Contains(pick)) continue;
                for (int v = 0; v < (Mathf.Approximately(l.Deg, 45f) ? 2 : 1); v++)
                {
                    h.MixCopy.handsRun = v == 0; var w = h.Player; h.Input.enabled = false; w.Place(c.At(l, -3f), 0f); h.Camera.ResetView(0f); yield return Frames(40); h.Body.ResetStamina();
                    float t = 0f, maxW = 0f, maxLayer = 0f, tilt = 0f, y0 = w.transform.position.y, nextShot = 0.6f; bool handsState = false, refused = false, stowed = false; int shot = 0; var sl = new Slide(h); float clipV = 0f, realV = 0f; int vn = 0; string nm = $"lane_{l.Deg:0}_{(v == 0 ? "run" : "knees")}";
                    while (t < 7f) { t += Time.deltaTime; w.Yaw = 0f; w.Move = new Vector2(0f, 1f); maxW = Mathf.Max(maxW, C.HandsW); maxLayer = Mathf.Max(maxLayer, h.Mix.HandsLayerW); tilt = Mathf.Max(tilt, h.Mix.HandsTiltDeg); handsState |= h.Body.Hands; refused |= h.Body.Refused; stowed |= h.Mix.RifleStowed; if (t > 3f) { sl.Step(); clipV += h.Mix.HandsClipSpeed; realV += w.Controller.velocity.magnitude; vn++; } if (t >= nextShot && shot < 10) { Still(nm, shot++, true); nextShot += 0.6f; } yield return null; }
                    float up = w.transform.position.y - y0; float t2 = 0f; while (t2 < 2.4f) { t2 += Time.deltaTime; w.Yaw = 0f; w.Move = new Vector2(0f, -1f); if (t2 >= 0.8f + 0.7f * (shot - 10) && shot < 12) Still(nm, shot++, true); yield return null; }
                    w.Move = Vector2.zero; yield return Frames(20);
                    Log($"lane '{l.Name}' ({(v == 0 ? "crawl run" : "crawl, hands and knees")}): climbed {up:0.0} m in 7 s | move rules' hands state {(handsState ? "on" : "off")}{(refused ? ", refused" : "")} | hands share up to {maxW:P0}, layer {maxLayer:P0}, body tilted up to {tilt:0} deg | rifle {(stowed ? "on his back on the slope" : "in hand all the way")}{(vn > 0 && maxLayer > 0.5f ? $" | from 3 s: he goes {realV / vn:0.00} m/s along the slope, the loop plays at {clipV / vn:0.00} m/s; on the ground {sl}" : "")}");
                    if (l.Deg >= Q.HandsFromDeg && l.Deg < Q.TopMaxDeg && h.Mix.HandsLayer && maxLayer < 0.95f && !(Object.FindAnyObjectByType<FreeClimber>() is { enabled: true }) /* ONE-1: the free climb has these slopes */) fails.Add($"lane '{l.Name}': the hands layer reached only {maxLayer:P0}");
                    if (l.Deg <= Q.HandsFromDeg - R.handsBlendDeg - 1f && maxLayer > 0.05f) fails.Add($"lane '{l.Name}': the hands layer came on ({maxLayer:P0}) on walking ground");
                }
            }
            h.MixCopy.handsRun = true;
            yield return Scramble(h, pick); yield return RealKeys(h, pick); yield return Walks(h, pick); yield return Jumps(h, pick); yield return JumpReach(h, pick); yield return JumpAcross(h, pick); yield return Facing(h, pick); yield return RifleHands(h, pick); yield return NearWall(h, pick); yield return Exits(h, pick); yield return Beat(h, pick); yield return Arms(h, pick);
            // ---- 4. the outs on real shapes and a few blocks ----
            Log(""); Log("== 4. the cut and the let-go (asked from the given second on; taken as soon as offered) ==");
            foreach (var b in PlaygroundYard.Blocks) if (b.Row == 0 || (b.Row == 2 && !quick)) { int k = Mathf.RoundToInt((b.H - 0.4f) / 0.2f); if ((k == 2 || k == 5 || k == 9 || k == 13) && (all || ("out " + b.Name).Contains(pick))) outs.Add((b.Name, new Vector3(b.X, 0f, b.ZFront - 0.55f), Vector3.forward)); }
            foreach (var (name, at, face) in outs)
            {
                for (int v = 0; v < (quick ? 2 : 3); v++)
                {
                    var r = new Res(); int pass = v == 0 ? 1 : 2; float from = v == 0 ? 0.3f : v == 1 ? 0.7f : 1.8f; string nm = $"{(pass == 1 ? "cut" : $"let go from {from:0.0} s")}: {name}";
                    yield return Try(at, face, r, pass, from, null);
                    Log($"{nm,-64} | {(r.OutNote == "" ? "out never taken (went the whole way)" : r.OutNote)} | control after {r.Secs:0.00} s | hands off the surface {r.HandErr:0.0} cm | camera {r.CamCm:0.0} cm a frame | ends {r.End.y:0.00} m up, {(r.Grounded ? "on the ground" : "NOT ON THE GROUND")}{(r.InBlock ? ", IN THE SHAPE" : "")}");
                    if (!r.Started) { fails.Add($"{nm}: did not start"); continue; }
                    if (r.Stuck) fails.Add($"{nm}: never ended"); if (r.InBlock) fails.Add($"{nm}: ends inside the shape"); if (!r.Grounded) fails.Add($"{nm}: not standing on anything 2 s later");
                    if (pass == 1 && r.CamCm > 15f) fails.Add($"{nm}: the real camera moves {r.CamCm:0.0} cm in a frame (limit 15)");
                }
            }
        }
    }
}
