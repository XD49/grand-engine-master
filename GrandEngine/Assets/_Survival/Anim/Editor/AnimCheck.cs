using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using GE.Survival.Core;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Anim.EditorTools
{
    // The ANIM-1 batch Play check (no -quit; it exits by itself):
    //   -executeMethod GE.Survival.Anim.EditorTools.AnimCheck.Check
    // 1. finds a flat run, a slope, a knee-deep snow patch; cuts a shallow pit with a sharp edge
    // 2. measures foot slide (planted foot speed along the ground) and sole gap, all layers off vs on, walk/run, flat/slope
    // 3. records the 30 s video frames, a before/after clip per layer, the stills; writes the numbers to the playtest folder
    // 4. Play twice: the same valley, the layer switches back as the asset has them
    public static class AnimCheck
    {
        public const string Out = "../reports/playtest/2026-12-10_anim1/";
        const float Fps = 30f;

        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static bool running, replay; static int errors; static string firstError = "", firstHash;
        static double t0; static readonly List<string> results = new List<string>();
        static readonly StringBuilder captions = new StringBuilder();
        static bool recordMain = true;

        public static void Check() => Begin(true);
        public static void CheckNoVideo() => Begin(false);
        // quick: only the foot locking numbers (no calibration, no video, no Play twice)
        public static void CheckLock() { lockOnly = true; Begin(false); }
        static bool lockOnly;
        // ANIM-1 step 2: only the test bodies (the same numbers per body, stills, the four-body video)
        public static void CheckBodies() { bodiesOnly = true; Begin(true); }
        static bool bodiesOnly;
        // arms against the coat: front contact sheets (walk, run; arms layer off / on) for every body, plus the look check of
        // the textured bodies. Stills go to bodies/arms_<tag>/ (tag from the command line: -animTag before|after)
        public static void CheckArms() { armsOnly = true; Begin(true); }
        static bool armsOnly;
        // the director's round of 10 Dec: deep snow (step over vs plough, at three depths), the heavy run, the walk under a load.
        // Side-view contact sheets of the default body (A) in the review light, numbers for every body, a video
        public static void CheckDeep() { deepOnly = true; Begin(true); }
        // TEX-1: the body's base colour at 128 / 512 / 1024 / 2048 at three camera distances, 1080p and 1440p, one frozen frame
        public static void CheckTex() { texOnly = true; Begin(false); }
        static bool texOnly;
        // ANIM-FIX-1: the torso twist (chest over hips) as the clips have it against the calmed one (Y), walk and run, the
        // default body: numbers (swing peak to peak, the head's gaze swing) and front contact sheets
        public static void CheckTwist() { twistOnly = true; numbersOut = TwistOut; System.IO.Directory.CreateDirectory(TwistOut); Begin(false); }
        static string numbersOut = Out;
        static bool twistOnly;
        [MenuItem("GE/Anim/Check texture density row (TEX-2)")]
        public static void CheckDensity() { densOnly = true; numbersOut = DensOut; System.IO.Directory.CreateDirectory(DensOut + "raw/"); Begin(false); }
        static bool densOnly;
        public const string TwistOut = "../reports/playtest/2026-12-10_animfix1/";
        // COLD-1 (C): the run choice (R): Tripo A's clip put in the settings, its ground speed measured, then both runs at 3.0 m/s
        public const string RunsOut = "../reports/playtest/2026-12-13_runs/";
        const string TripoAPath = "Assets/_Survival/Anim/Reference/TripoRun/TripoA_stride.fbx";
        const string TripoARunPath = "Assets/_Survival/Anim/Reference/TripoRun/TripoA_run.anim";
        static bool runsOnly;
        [MenuItem("GE/Anim/Check runs (current vs Tripo A)")]
        public static void CheckRuns()
        {
            var set = AssetDatabase.LoadAssetAtPath<AnimSettings>(AnimSceneTools.SettingsPath);
            var clip = AssetDatabase.LoadAllAssetsAtPath(TripoAPath).OfType<AnimationClip>().FirstOrDefault(c => !c.name.StartsWith("__preview"));
            if (!set || !clip) { Debug.LogError($"ANIM runs: settings {(bool)set}, Tripo A clip {(bool)clip}"); if (Application.isBatchMode) EditorApplication.Exit(1); return; }
            // the FBX import (RunCompare's) bakes the clip's forward travel into the pose: the body walks off and snaps back at the
            // wrap. A copy with the travel taken out as root motion (which the body never applies) runs in place, and its average
            // speed is its true ground speed, as the UAL clips' are
            var run = AssetDatabase.LoadAssetAtPath<AnimationClip>(TripoARunPath);
            if (!run) { run = Object.Instantiate(clip); run.name = "TripoA_run"; AssetDatabase.CreateAsset(run, TripoARunPath); }
            var cs = AnimationUtility.GetAnimationClipSettings(run);
            cs.loopTime = true; cs.loopBlend = true; // loop pose: the end blended into the start (the generated cycle does not close) cs.loopBlendOrientation = true; cs.loopBlendPositionY = true; cs.loopBlendPositionXZ = false;
            cs.keepOriginalOrientation = false; cs.keepOriginalPositionY = false; cs.keepOriginalPositionXZ = false; cs.heightFromFeet = true;
            AnimationUtility.SetAnimationClipSettings(run, cs); EditorUtility.SetDirty(run);
            var av = run.averageSpeed; float speed = new Vector2(av.x, av.z).magnitude;
            set.tripoRunA = run; EditorUtility.SetDirty(set); AssetDatabase.SaveAssets(); // its ground speed: measured by the feet in Play (it has no root travel)
            Debug.Log($"ANIM runs: Tripo A copy {TripoARunPath}: {run.length:0.000} s, average speed {speed:0.000} body units (x{av.x:0.00} z{av.z:0.00}), the FBX's own bakes it into the pose ({new Vector2(clip.averageSpeed.x, clip.averageSpeed.z).magnitude:0.000})");
            // the loop seam: every muscle's value at the clip's start vs its end (0 = the cycle closes)
            var ual = set.controller ? set.controller.animationClips.FirstOrDefault(c => { var n = c.name.Substring(c.name.LastIndexOf('|') + 1); return n == "Jog_Fwd_Loop" || n == "Jog_Loop" || n == "Run_Loop"; }) : null;
            foreach (var (lbl, c) in new[] { ("current (UAL)", ual), ("Tripo A", run) })
            {
                if (!c) continue; float mx = 0f, sum = 0f; int n = 0; string worst = "";
                foreach (var b in AnimationUtility.GetCurveBindings(c))
                {
                    if (b.type != typeof(Animator) || b.propertyName.StartsWith("Root") || b.propertyName.StartsWith("Motion")) continue;
                    var cv = AnimationUtility.GetEditorCurve(c, b); if (cv == null || cv.length == 0) continue;
                    float d = Mathf.Abs(cv.Evaluate(0f) - cv.Evaluate(c.length)); sum += d; n++; if (d > mx) { mx = d; worst = b.propertyName; }
                }
                Debug.Log($"ANIM loop seam {lbl}: {n} muscle curves, start vs end mean {(n > 0 ? sum / n : 0f):0.000}, worst {mx:0.000} ({worst}) (muscle units, -1..1)");
            }
            runsOnly = true; numbersOut = RunsOut; System.IO.Directory.CreateDirectory(RunsOut); Begin(false);
        }
        static bool deepOnly;
        static string ArgTag() { var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, "-animTag"); return i >= 0 && i + 1 < a.Length ? a[i + 1] : "after"; }

        static void Begin(bool video)
        {
            recordMain = video; running = true; errors = 0; firstError = ""; firstHash = null; replay = false; results.Clear(); captions.Clear();
            System.IO.Directory.CreateDirectory(Out);
            Application.logMessageReceived += OnLog;
            EditorSceneManager.OpenScene(AnimSceneTools.ScenePath);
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
            foreach (var r in results) Debug.Log("ANIM result " + r);
            System.IO.File.WriteAllLines(numbersOut + "numbers.txt", results); numbersOut = Out;
            Debug.Log($"ANIM errors logged: {errors}" + (errors > 0 ? " (first: " + firstError + ")" : ""));
            Debug.Log(code == 0 ? "ANIM CHECK PASSED" : "ANIM CHECK FAILED");
            if (Application.isBatchMode || System.Environment.GetEnvironmentVariable("PROBE_EXIT") == "1") EditorApplication.Exit(code); else EditorApplication.isPlaying = false; // run from an open editor: stop Play, keep the editor
        }
        static void Fail(string why) { Debug.Log("ANIM FAILED: " + why); Done(1); }
        static void Log(string s) { results.Add(s); Debug.Log("ANIM " + s); }

        static void Step()
        {
            if (!running) return;
            if (EditorApplication.timeSinceStartup - t0 > 3000) { Fail("timeout"); return; }
            if (!EditorApplication.isPlaying) { if (replay) { replay = false; EditorApplication.isPlaying = true; } return; }
            if (jobs.Count == 0) return;
            try { var top = jobs.Peek(); if (top.MoveNext()) { if (top.Current is IEnumerator inner) jobs.Push(inner); } else jobs.Pop(); }
            catch (System.Exception e) { Fail("exception: " + e); }
        }

        static SurvivalValley V => Object.FindAnyObjectByType<SurvivalValley>();
        static AnimRig R => Object.FindAnyObjectByType<AnimRig>();
        static Vector3 W(GroundData g, Vector2 xz) => new Vector3(xz.x, g.SurfaceHeight(xz.x, xz.y), xz.y);
        static float YawOf(Vector2 d) => Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg;
        static IEnumerator Wait(float seconds) { float end = Time.time + seconds; while (Time.time < end) yield return null; }

        static void SetLayers(AnimRig rig, bool stride, bool feet, bool snow, bool lean, bool lockFeet = false) { var L = rig.Settings.layers; L.stride = stride; L.feet = feet; L.snow = snow; L.lean = lean; L.lockFeet = lockFeet; L.plough = snow; }
        static void AllLayers(AnimRig rig, bool on) { SetLayers(rig, on, on, on, on, on); rig.Settings.layers.heavyRun = on; }
        static string LayerText(AnimRig rig) { var L = rig.Settings.layers; return $"stride {(L.stride ? "on" : "off")}, feet {(L.feet ? "on" : "off")}, snow {(L.snow ? "on" : "off")}, lean {(L.lean ? "on" : "off")}, lock {(L.lockFeet ? "on" : "off")}"; }

        // walk/run toward a heading (degrees) for `seconds`; heading can change over time
        static IEnumerator Drive(System.Func<float, float> headingAt, float seconds, bool run)
        {
            var w = V.Player; float start = Time.time, end = start + seconds;
            while (Time.time < end) { w.Yaw = headingAt(Time.time - start); w.Move = Vector2.up; w.Sprint = run; perFrame?.Invoke(); yield return null; }
        }
        static System.Action perFrame; // called every driven frame (the measures sample with it)
        static IEnumerator Stand(float seconds) { var w = V.Player; w.Move = Vector2.zero; w.Sprint = false; yield return Wait(seconds); }

        // ---------------- spots ----------------
        struct Line { public Vector2 A, B; public float Deg; public Vector2 Dir => (B - A).normalized; public float Len => Vector2.Distance(A, B); }

        // a straight line of `len` m whose ground keeps a slope between lo and hi degrees all along (uphill from A to B)
        static Line? FindSlope(GroundData g, float len, float lo, float hi, float maxSnow)
        {
            Line? best = null; float bestScore = float.MaxValue;
            for (float z = 25f; z < g.Origin.y + g.SizeZ - 25f; z += 3f) for (float x = g.Origin.x + 12f; x < g.Origin.x + g.SizeX - 12f; x += 3f)
            {
                float sl = g.Slope(x, z); if (sl < lo || sl > hi) continue;
                float hx = g.SurfaceHeight(x + 0.5f, z) - g.SurfaceHeight(x - 0.5f, z), hz = g.SurfaceHeight(x, z + 0.5f) - g.SurfaceHeight(x, z - 0.5f);
                var dir = new Vector2(hx, hz); if (dir.sqrMagnitude < 1e-6f) continue; dir.Normalize();
                var a = new Vector2(x, z) - dir * len * 0.5f; var b = new Vector2(x, z) + dir * len * 0.5f;
                if (!g.Contains(a.x, a.y) || !g.Contains(b.x, b.y)) continue;
                bool ok = true; float sum = 0f; int n = 0;
                for (float t = 0f; t < len - 0.99f && ok; t += 1f)
                {
                    var p = a + dir * t; var q = a + dir * (t + 1f);
                    float deg = Mathf.Atan2(g.SurfaceHeight(q.x, q.y) - g.SurfaceHeight(p.x, p.y), 1f) * Mathf.Rad2Deg;
                    // across the line the ground must not tip much (else the walker slides sideways)
                    var side = new Vector2(dir.y, -dir.x); float cross = Mathf.Abs(Mathf.Atan2(g.SurfaceHeight(p.x + side.x, p.y + side.y) - g.SurfaceHeight(p.x - side.x, p.y - side.y), 2f) * Mathf.Rad2Deg);
                    if (deg < lo - 3f || deg > hi + 3f || cross > 10f || g.SnowDepth(p.x, p.y) > maxSnow) ok = false;
                    sum += deg; n++;
                }
                if (!ok || n == 0) continue;
                float mean = sum / n, score = Mathf.Abs(mean - (lo + hi) * 0.5f);
                if (score < bestScore) { bestScore = score; best = new Line { A = a, B = b, Deg = mean }; }
            }
            return best;
        }

        // the flattest straight line of `len` m along the valley floor near its centre line, snow under maxSnow
        static Line? FindFlat(SurvivalValley v, float len, float maxSnow, float zFrom = 20f)
        {
            var g = v.Ground; Line? best = null; float bestMax = float.MaxValue;
            for (float z = zFrom; z < g.Origin.y + g.SizeZ - len - 20f; z += 4f)
            {
                var a = new Vector2(v.Gen.Centre(z), z); var b = new Vector2(v.Gen.Centre(z + len), z + len);
                float worst = 0f; bool ok = true;
                for (float t = 0f; t <= 1.001f && ok; t += 0.05f) { var p = Vector2.Lerp(a, b, t); worst = Mathf.Max(worst, g.Slope(p.x, p.y)); if (g.SnowDepth(p.x, p.y) > maxSnow) ok = false; }
                if (ok && worst < bestMax) { bestMax = worst; best = new Line { A = a, B = b, Deg = worst }; }
            }
            return best;
        }

        // the deepest snow on gentle ground, with a straight 8 m walk through it
        static Line? FindDeepSnow(GroundData g, float len, float minDepth)
        {
            Line? best = null; float bestDepth = 0f;
            for (float z = 20f; z < g.Origin.y + g.SizeZ - 20f; z += 2f) for (float x = g.Origin.x + 10f; x < g.Origin.x + g.SizeX - 10f; x += 2f)
            {
                float d = g.SnowDepth(x, z); if (d < minDepth || d <= bestDepth || g.Slope(x, z) > 12f) continue;
                foreach (var dir in new[] { Vector2.up, Vector2.right, new Vector2(0.7071f, 0.7071f), new Vector2(0.7071f, -0.7071f) })
                {
                    var a = new Vector2(x, z) - dir * len * 0.5f; var b = new Vector2(x, z) + dir * len * 0.5f;
                    bool ok = true; float minD = float.MaxValue;
                    for (float t = 0.25f; t <= 0.751f; t += 0.05f) { var p = Vector2.Lerp(a, b, t); minD = Mathf.Min(minD, g.SnowDepth(p.x, p.y)); if (g.Slope(p.x, p.y) > 15f) ok = false; }
                    if (ok && minD >= minDepth * 0.8f) { bestDepth = d; best = new Line { A = a, B = b, Deg = minD }; break; }
                }
            }
            return best;
        }

        // a shallow pit across the line: the surface drops `depth` m with a sharp edge, `length` m long, `width` m wide
        static void CutPit(GroundData g, Vector2 centre, Vector2 dir, float length, float width, float depth)
        {
            var side = new Vector2(dir.y, -dir.x);
            g.Nearest(centre.x - 4f, centre.y - 4f, out int i0, out int j0); g.Nearest(centre.x + 4f, centre.y + 4f, out int i1, out int j1);
            for (int j = j0; j <= j1; j++) for (int i = i0; i <= i1; i++)
            {
                var p = new Vector2(g.Origin.x + i * g.Cell, g.Origin.y + j * g.Cell) - centre;
                if (Mathf.Abs(Vector2.Dot(p, dir)) > length * 0.5f || Mathf.Abs(Vector2.Dot(p, side)) > width * 0.5f) continue;
                float snow = g.SnowAt(i, j), take = Mathf.Min(snow, depth);
                g.ChangeSnow(i, j, -take); if (depth > take) g.ChangeGround(i, j, -(depth - take));
            }
        }

        // takes all the snow off a strip along a line; returns the most it took
        static float ClearSnow(GroundData g, Line line, float width)
        {
            var dir = line.Dir; var side = new Vector2(dir.y, -dir.x); float len = line.Len, most = 0f;
            var lo = Vector2.Min(line.A, line.B) - Vector2.one * (width + 2f); var hi = Vector2.Max(line.A, line.B) + Vector2.one * (width + 2f);
            g.Nearest(lo.x, lo.y, out int i0, out int j0); g.Nearest(hi.x, hi.y, out int i1, out int j1);
            for (int j = j0; j <= j1; j++) for (int i = i0; i <= i1; i++)
            {
                var p = new Vector2(g.Origin.x + i * g.Cell, g.Origin.y + j * g.Cell) - line.A;
                float along = Vector2.Dot(p, dir), across = Mathf.Abs(Vector2.Dot(p, side));
                if (along < -2f || along > len + 2f || across > width * 0.5f) continue;
                float snow = g.SnowAt(i, j); if (snow > 0f) { g.ChangeSnow(i, j, -snow); most = Mathf.Max(most, snow); }
            }
            return most;
        }

        // a knee-deep strip of snow along a line: `depth` m in the middle, tapering to what was there over `taper` m at each end
        static void LaySnow(GroundData g, Line line, float width, float depth, float taper)
        {
            var dir = line.Dir; var side = new Vector2(dir.y, -dir.x); float len = line.Len;
            var lo = Vector2.Min(line.A, line.B) - Vector2.one * (width + 1f); var hi = Vector2.Max(line.A, line.B) + Vector2.one * (width + 1f);
            g.Nearest(lo.x, lo.y, out int i0, out int j0); g.Nearest(hi.x, hi.y, out int i1, out int j1);
            for (int j = j0; j <= j1; j++) for (int i = i0; i <= i1; i++)
            {
                var p = new Vector2(g.Origin.x + i * g.Cell, g.Origin.y + j * g.Cell) - line.A;
                float along = Vector2.Dot(p, dir), across = Mathf.Abs(Vector2.Dot(p, side));
                if (along < 0f || along > len || across > width * 0.5f) continue;
                float k = Mathf.Min(1f, Mathf.Min(along, len - along) / taper) * Mathf.Min(1f, (width * 0.5f - across) / 0.75f);
                float now = g.SnowAt(i, j), want = Mathf.Lerp(now, depth, Mathf.SmoothStep(0f, 1f, k));
                if (want > now) g.ChangeSnow(i, j, want - now);
            }
        }

        // ---------------- the camera ----------------
        static float camSide = 60f, camDist = 3.4f, camHeight = 1.2f, camLook = 0.95f; static bool camSnap;
        static Vector3 camPos;
        static void AimCamera()
        {
            var v = V; if (!v) return; var cam = v.Camera.Cam; var p = v.Player.transform.position;
            float yaw = v.Player.transform.eulerAngles.y + camSide;
            var want = p + Quaternion.Euler(0f, yaw, 0f) * new Vector3(0f, 0f, camDist) + Vector3.up * camHeight;
            float floor = v.Ground.SurfaceHeight(want.x, want.z) + 0.3f; if (want.y < floor) want.y = floor;
            camPos = camSnap ? want : Vector3.Lerp(camPos, want, 1f - Mathf.Exp(-Time.deltaTime / 0.25f)); camSnap = false;
            cam.transform.position = camPos; cam.transform.LookAt(p + Vector3.up * camLook);
        }
        static void CamPreset(float side, float dist, float height, float look) { camSide = side; camDist = dist; camHeight = height; camLook = look; camSnap = true; }

        static FrameGrabber grab; static int clipStart;
        static void Caption(string text) { captions.AppendLine($"{grab.Count}\t{text}"); }

        static void Still(string name)
        {
            var v = V; var cam = v.Camera.Cam; AimCamera();
            const int Wd = 1280, Ht = 720;
            var rt = RenderTexture.GetTemporary(Wd, Ht, 24); var old = cam.targetTexture; cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
            var tex = new Texture2D(Wd, Ht, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, Wd, Ht), 0, 0); tex.Apply();
            RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt);
            System.IO.File.WriteAllBytes(Out + name + ".png", tex.EncodeToPNG()); Object.DestroyImmediate(tex);
            Debug.Log("ANIM still " + name);
        }

        // ---------------- measuring ----------------
        static IEnumerator Measure(string label, Line line, bool run, bool reverse, float settle = 1.0f, float seconds = 2.4f)
        {
            var v = V; var rig = R; var g = v.Ground;
            var a = reverse ? line.B : line.A; var b = reverse ? line.A : line.B; var dir = (b - a).normalized;
            v.Player.Place(W(g, a), YawOf(dir)); yield return Stand(0.3f);
            float heading = YawOf(dir);
            yield return Drive(_ => heading, settle, run);
            rig.Meter.Reset(); rig.Body.LockFrames = rig.Body.LockedFrames = 0; rig.Body.ReachSum = 0f; rig.Body.ReachN = 0; rig.Body.Releases = rig.Body.PullReleases = 0; rig.Body.ReleaseOffSum = rig.Body.ReleaseOffMax = 0f;
            float hipSum = 0f; int hipN = 0; perFrame = () => { hipSum += rig.Body.HipDrop; hipN++; };
            yield return Drive(_ => heading, seconds, run); perFrame = null;
            lastHip = hipN > 0 ? hipSum / hipN : 0f; lastReach = rig.Body.ReachN > 0 ? rig.Body.ReachSum / rig.Body.ReachN : 0f; lastSunk = rig.Meter.MeanSunk;
            var m = rig.Meter; float sp = v.Player.Speed;
            Log($"slide {label,-22} [{LayerText(rig)}]: speed {sp:0.00} m/s, planted foot slides {m.MeanSlide:0.000} m/s (max {m.SlideMax:0.00}), planted sole off its ground {m.MeanAbsGap:0.000} m (mean {m.MeanGap:+0.000;-0.000}), toes in the ground {m.MeanSunk:0.000} m, contact {m.ContactFrames}/{m.Frames} frames, gait {rig.Body.GaitParam:0.00}, rate {rig.Body.Rate:0.00}, stride x{rig.Body.Warp:0.00}, hips -{rig.Body.HipDrop:0.00}, feet held {(rig.Body.LockFrames > 0 ? 100f * rig.Body.LockedFrames / rig.Body.LockFrames : 0f):0}% of the time, IK misses its ankle goal by {(rig.Body.ReachN > 0 ? rig.Body.ReachSum / rig.Body.ReachN : 0f):0.000} m" + (rig.Body.Releases > 0 ? $", {rig.Body.Releases} releases ({rig.Body.PullReleases} pulled off), held-to-clip offset at release {rig.Body.ReleaseOffSum / rig.Body.Releases:0.000} m (max {rig.Body.ReleaseOffMax:0.000}), faded over {rig.Settings.feet.lockBlendOut:0.00} s" : ""));
            lastSlide = m.MeanSlide; lastGap = m.MeanSunk + m.MeanAbsGap; lastSpeed = sp; lastRate = rig.Body.Rate; lastWarp = rig.Body.Warp; lastParam = rig.Body.GaitParam; lastFwd = m.MeanSlideForward;
            yield return Stand(0.2f);
        }
        static float lastSlide, lastGap, lastSpeed, lastRate, lastWarp, lastParam, lastFwd, lastHip, lastReach, lastSunk;

        static IEnumerator Run()
        {
            yield return Wait(0.5f);
            var v = V; var rig = R;
            if (!v || !v.Ready || !rig || !rig.Body) { Fail("valley, rig or body not ready"); yield break; }
            v.Input.enabled = false; v.Camera.enabled = false; v.Camera.Cam.fieldOfView = 40f; Time.captureFramerate = (int)Fps;
            firstHash = Hash(v); rig.Settings.snow.pressPrints = false; // no prints while measuring (the same lines are walked again and again)
            var g = v.Ground; var anim = rig.Body.Anim;
            Log($"body: human scale {anim.humanScale:0.000}, feet bottom {anim.leftFeetBottomHeight:0.000} m, clips walk {rig.Settings.stride.walkClipSpeed:0.00} / run {rig.Settings.stride.runClipSpeed:0.00} / sprint {rig.Settings.stride.sprintClipSpeed:0.00} (body units) = {rig.Settings.stride.walkClipSpeed * anim.humanScale:0.00} / {rig.Settings.stride.runClipSpeed * anim.humanScale:0.00} / {rig.Settings.stride.sprintClipSpeed * anim.humanScale:0.00} m/s; walker walk {v.Settings.walker.walkSpeed} / sprint {v.Settings.walker.sprintSpeed} m/s");

            // the IK pass runs and the feet goals come from the animation
            v.Player.Place(v.StartPoint, 0f); yield return Stand(0.5f);
            if (!rig.Body.IkRan) { Fail("the IK pass never ran (controller IK pass off?)"); yield break; }
            // the toe bone's height over the sole: standing still on the start point with the feet layer on
            // on bare ground (snow layer off): in snow the legs stand in the snow and the toe would read high
            rig.Settings.layers.snow = false; yield return Stand(0.5f);
            rig.Meter.ToeBase = 0f; rig.Meter.ToeBase = rig.Meter.ToeHeightOver(rig.SoleGround);
            rig.Settings.layers.snow = true; yield return Stand(0.3f);
            Log($"standing on bare ground: toe bone {rig.Meter.ToeBase:0.000} m over the ground (taken as the sole), hips -{rig.Body.HipDrop:0.00} m, sink {rig.Body.SinkHere:0.00} m");

            var flat = FindFlat(v, 32f, 0.45f); var slope = FindSlope(g, 14f, 14f, 24f, 0.3f); var snow = flat.HasValue ? FindFlat(v, 12f, 0.45f, flat.Value.B.y + 12f) : null;
            if (!flat.HasValue || !slope.HasValue || !snow.HasValue) { Fail($"spots: flat {flat.HasValue}, slope {slope.HasValue}, deep snow {snow.HasValue}"); yield break; }
            var F = flat.Value; var S = slope.Value; var N = snow.Value;
            // the flat and the slope are measured on bare ground: with Core's sinking (S0-MOVE-2) the walker would stand in their
            // natural loose snow and every line would be a wade. Clear a strip along each (the knee-deep strip is laid on purpose)
            float clearedF = ClearSnow(g, F, 3f), clearedS = ClearSnow(g, S, 3f);
            LaySnow(g, N, 3.5f, 0.5f, 2.5f); yield return null; yield return null;
            Log($"bare strips: cleared up to {clearedF:0.00} m of snow along the flat and {clearedS:0.00} m along the slope (3 m wide); the walker stands on {(rig.Body.CoreFirm ? "Core's firm support and sinks into its loose snow" : "the snow surface (old way)")}");
            N = new Line { A = Vector2.Lerp(N.A, N.B, 0.1f), B = Vector2.Lerp(N.A, N.B, 0.9f), Deg = 0.5f };
            Log($"spots: flat {F.A:0}->{F.B:0} (steepest {F.Deg:0.0} deg), slope {S.A:0}->{S.B:0} ({S.Len:0} m at {S.Deg:0.0} deg), knee-deep snow laid at {N.A:0}->{N.B:0} ({g.SnowDepth((N.A.x + N.B.x) / 2f, (N.A.y + N.B.y) / 2f):0.00} m in the middle)");
            // the pit: 1 m past the flat line's middle, across it
            var pitLine = new Line { A = Vector2.Lerp(F.A, F.B, 0.62f), B = Vector2.Lerp(F.A, F.B, 0.95f) };
            var pitCentre = Vector2.Lerp(pitLine.A, pitLine.B, 0.5f);
            CutPit(g, pitCentre, F.Dir, 3f, 3f, 0.28f); yield return null; yield return null;
            Log($"pit: 3 x 3 m, the surface drops 0.28 m with a sharp edge, at {pitCentre:0.0}");
            if (deepOnly) { deepOnly = false; yield return DeepSheets(F, N); Done(errors > 0 ? 1 : 0); yield break; }
            if (twistOnly) { twistOnly = false; yield return TwistSheets(F); Done(errors > 0 ? 1 : 0); yield break; }
            if (runsOnly) { runsOnly = false; yield return RunsSheets(F); Done(errors > 0 ? 1 : 0); yield break; }
            if (densOnly) { densOnly = false; yield return DensitySheets(F); Done(errors > 0 ? 1 : 0); yield break; }
            if (texOnly) { texOnly = false; yield return TexSheets(F); Done(errors > 0 ? 1 : 0); yield break; }
            if (armsOnly) { armsOnly = false; yield return ArmsSheets(F, ArgTag()); Done(errors > 0 ? 1 : 0); yield break; }
            if (bodiesOnly) { bodiesOnly = false; yield return Bodies(F, S, N, new Line { A = F.A, B = Vector2.Lerp(F.A, F.B, 0.55f) }); Done(errors > 0 ? 1 : 0); yield break; }
            if (lockOnly) { lockOnly = false; yield return LockBlock(new Line { A = F.A, B = Vector2.Lerp(F.A, F.B, 0.55f) }, S); yield return SlopeToes(S); Done(errors > 0 ? 1 : 0); yield break; }

            // ---- 0. calibrate: the speed the planted foot really moves back in each clip (the clip's root average is not it) ----
            var flatCal = new Line { A = F.A, B = Vector2.Lerp(F.A, F.B, 0.55f) };
            {
                var st = rig.Settings.stride; float keep = v.Settings.walker.walkSpeed; float hs = anim.humanScale;
                SetLayers(rig, true, false, false, false);
                float[] at = { st.walkClipSpeed * hs, v.Settings.walker.sprintSpeed };
                bool[] runs = { false, true }; float[] got = new float[2];
                for (int k = 0; k < 2; k++)
                {
                    v.Settings.walker.walkSpeed = at[0];
                    yield return Measure(k == 0 ? "calibrate walk" : "calibrate run", flatCal, runs[k], false, 0.8f, 2.0f);
                    float vb = lastSpeed / hs;
                    // the planted foot moved back at (vb - forward drift) in body units, while the clip played at rate x stride
                    float clipNow = LocoMath.ClipSpeedAt(lastParam, st);
                    got[k] = (vb - lastFwd / hs) / Mathf.Max(0.1f, lastRate * lastWarp);
                    Log($"calibrate {(k == 0 ? "walk" : "run")}: clip root average {clipNow:0.00}, planted foot really moves back at {got[k]:0.00} (body units), drift {lastFwd:+0.00;-0.00} m/s");
                }
                v.Settings.walker.walkSpeed = keep;
                float walkScale = got[0] / st.walkClipSpeed, runScale = got[1] / st.runClipSpeed;
                st.walkClipSpeed = got[0]; st.runClipSpeed = got[1]; st.sprintClipSpeed *= runScale;
                Log($"calibrated clip speeds (body units): walk {st.walkClipSpeed:0.00}, run {st.runClipSpeed:0.00}, sprint {st.sprintClipSpeed:0.00} (x{walkScale:0.00} / x{runScale:0.00} of the root averages)");
                calibrated = new[] { st.walkClipSpeed, st.runClipSpeed, st.sprintClipSpeed };
                // keep it: the asset gets the planted-foot speeds (normal Play and the F-key HUD use them)
                var saved = AssetDatabase.LoadAssetAtPath<AnimSettings>(AnimSceneTools.SettingsPath);
                saved.stride.walkClipSpeed = st.walkClipSpeed; saved.stride.runClipSpeed = st.runClipSpeed; saved.stride.sprintClipSpeed = st.sprintClipSpeed;
                EditorUtility.SetDirty(saved); AssetDatabase.SaveAssets();
            }

            // ---- 1. foot slide numbers: all layers off vs all on ----
            var flatWalk = new Line { A = F.A, B = Vector2.Lerp(F.A, F.B, 0.55f) };
            foreach (bool on in new[] { false, true })
            {
                AllLayers(rig, on);
                yield return Measure("walk, flat", flatWalk, false, false); float wf = lastSlide;
                yield return Measure("run, flat", flatWalk, true, false, 0.6f, 3.5f); float rf = lastSlide;
                yield return Measure("walk, up the slope", S, false, false); float wu = lastSlide; float wuGap = lastGap;
                yield return Measure("walk, down the slope", S, false, true); float wd = lastSlide;
                yield return Measure("run, up the slope", S, true, false, 0.4f, 2.4f); float ru = lastSlide;
                if (on) { onSlide = new[] { wf, rf, wu, wd, ru }; onGap = wuGap; } else { offSlide = new[] { wf, rf, wu, wd, ru }; offGap = wuGap; }
            }
            // stride alone (the layer that fixes the slide)
            SetLayers(rig, false, false, false, false); yield return Measure("walk, flat", flatWalk, false, false); float strideOffWalk = lastSlide;
            SetLayers(rig, true, false, false, false); yield return Measure("walk, flat", flatWalk, false, false); float strideOnWalk = lastSlide;
            // the same walk at Core's own walk speed (2.6 m/s, between the walk and the run clips)
            float keepWalk = v.Settings.walker.walkSpeed; v.Settings.walker.walkSpeed = 2.6f;
            AllLayers(rig, false); yield return Measure("walk 2.6 m/s, flat", flatWalk, false, false); float core0 = lastSlide;
            AllLayers(rig, true); yield return Measure("walk 2.6 m/s, flat", flatWalk, false, false); float core1 = lastSlide;
            v.Settings.walker.walkSpeed = keepWalk;
            Log($"at Core's walk speed 2.6 m/s: slide {core0:0.000} -> {core1:0.000} m/s (gait {lastParam:0.00}, rate {lastRate:0.00}, stride x{lastWarp:0.00})");
            // layer 1 two ways: cadence only vs cadence + stride length (a snow-slowed walk and Core's walk)
            {
                float keep = v.Settings.walker.walkSpeed; AllLayers(rig, true); rig.Settings.layers.snow = false;
                foreach (float sp in new[] { 0.7f, 2.6f })
                {
                    v.Settings.walker.walkSpeed = sp;
                    rig.Settings.stride.strideLength = false; yield return Measure($"walk {sp} cadence only", flatWalk, false, false); float a = lastSlide, ar = lastRate;
                    rig.Settings.stride.strideLength = true; yield return Measure($"walk {sp} cadence+stride", flatWalk, false, false); float b = lastSlide, br = lastRate, bw = lastWarp;
                    Log($"walk {sp} m/s: cadence only x{ar:0.00} slides {a:0.000} m/s; cadence x{br:0.00} + stride x{bw:0.00} slides {b:0.000} m/s");
                }
                v.Settings.walker.walkSpeed = keep;
            }
            Log($"slide summary (m/s; off -> on): walk flat {offSlide[0]:0.000} -> {onSlide[0]:0.000}, run flat {offSlide[1]:0.000} -> {onSlide[1]:0.000}, walk up {offSlide[2]:0.000} -> {onSlide[2]:0.000}, walk down {offSlide[3]:0.000} -> {onSlide[3]:0.000}, run up {offSlide[4]:0.000} -> {onSlide[4]:0.000}; feet off the slope walking up (toes in the ground + planted sole gap) {offGap:0.000} -> {onGap:0.000} m; stride layer alone, walk flat {strideOffWalk:0.000} -> {strideOnWalk:0.000}");

            yield return LockBlock(flatWalk, S);
            yield return SlopeToes(S);

            // ---- 2. stills: feet on the slope, close up, feet layer off / on ----
            AllLayers(rig, true);
            var mid = Vector2.Lerp(S.A, S.B, 0.5f); float across = YawOf(new Vector2(S.Dir.y, -S.Dir.x));
            foreach (bool feetOn in new[] { false, true })
            {
                rig.Settings.layers.feet = feetOn; rig.Settings.layers.snow = false; v.Player.Place(W(g, mid), across); yield return Stand(1.5f);
                Log($"close-up {(feetOn ? "feet ON" : "feet OFF")}: speed {v.Player.Speed:0.00}, gait {rig.Body.GaitParam:0.00}, hips -{rig.Body.HipDrop:0.00}");
                CamPreset(0f, 2.3f, 0.45f, 0.4f); Still(feetOn ? "04_feet_on_slope_closeup_feet_ON" : "03_feet_on_slope_closeup_feet_OFF");
            }
            Log($"standing across the slope: hips -{rig.Body.HipDrop:0.00} m, the feet's grounds {rig.Body.GroundL:0.00} / {rig.Body.GroundR:0.00} m");

            // ---- 3. the 30 s video ----
            grab = v.Camera.gameObject.AddComponent<FrameGrabber>(); grab.Cam = v.Camera.Cam;
            var preAim = v.Camera.gameObject.AddComponent<CamDriver>(); preAim.Aim = AimCamera; v.Camera.Cam.fieldOfView = 40f;
            if (recordMain)
            {
                AllLayers(rig, true); captions.Clear();
                rig.Settings.snow.pressPrints = true; grab.Begin(Out + "frames_main");
                float h0 = YawOf(F.Dir);
                v.Player.Place(W(g, F.A), h0); CamPreset(55f, 4.2f, 1.2f, 0.9f);
                Caption("Idle"); yield return Stand(1.0f);
                Caption("Walk"); yield return Drive(_ => h0, 4.0f, false);
                Caption("Stop"); yield return Stand(1.5f);
                Caption("Run"); yield return Drive(_ => h0, 2.6f, true);
                Caption("Turn"); yield return Drive(t => h0 + Mathf.Sin(t / 3f * Mathf.PI * 2f) * 110f, 3.0f, true);
                Caption("Stop"); yield return Stand(1.2f);
                v.Player.Place(W(g, S.A), YawOf(S.Dir)); CamPreset(80f, 3.6f, 1.0f, 0.9f); float up = YawOf(S.Dir);
                Caption($"Up a slope ({S.Deg:0} deg)"); yield return Drive(_ => up, 3.5f, false);
                Caption($"Down a slope ({S.Deg:0} deg)"); yield return Drive(t => t < 0.8f ? up + 180f * (t / 0.8f) : up + 180f, 3.5f, false);
                var pa = pitCentre - F.Dir * 3.2f; v.Player.Place(W(g, pa), h0); CamPreset(75f, 3.2f, 0.9f, 0.7f);
                Caption("Across a pit edge (0.28 m step)"); yield return Drive(_ => h0, 3.5f, false);
                var na = Vector2.Lerp(N.A, N.B, 0.2f); float nh = YawOf(N.Dir); v.Player.Place(W(g, na), nh); CamPreset(70f, 3.2f, 1.0f, 0.7f);
                Caption($"Knee-deep snow ({g.SnowDepth((N.A.x + N.B.x) / 2f, (N.A.y + N.B.y) / 2f):0.00} m)"); yield return Drive(_ => nh, 4.0f, false);
                grab.End(); System.IO.File.WriteAllText(Out + "frames_main/captions.txt", captions.ToString());
                Log($"video: {grab.Count} frames at {Fps} fps = {grab.Count / Fps:0.0} s");

                // ---- 4. before / after per layer ----
                captions.Clear(); grab.Begin(Out + "frames_layers");
                {   // layer 1 two ways, the director judges: cadence only vs cadence + stride length
                    float keep = v.Settings.walker.walkSpeed; int n = 0;
                    foreach (float sp in new[] { 0.7f, 2.6f }) foreach (bool len in new[] { false, true })
                    {
                        AllLayers(rig, true); rig.Settings.layers.snow = false; rig.Settings.stride.strideLength = len; v.Settings.walker.walkSpeed = sp;
                        Caption($"Walk {sp} m/s{(sp < 1f ? " (slowed, e.g. by snow)" : " (Core's walk)")}: {(len ? "cadence + stride length" : "cadence only")}");
                        v.Player.Place(W(g, F.A), h0); CamPreset(90f, 3.4f, 0.8f, 0.7f); yield return Drive(_ => h0, 1.5f, false);
                        Still($"layer1_{(sp < 1f ? "slow" : "core")}_{(len ? "cadence_plus_stride" : "cadence_only")}"); yield return Drive(_ => h0, 1.8f, false); n++;
                    }
                    v.Settings.walker.walkSpeed = keep; rig.Settings.stride.strideLength = true;
                }
                for (int layer = 1; layer <= 5; layer++)
                {
                    foreach (bool on in new[] { false, true })
                    {
                        AllLayers(rig, true);
                        var L = rig.Settings.layers;
                        string name = layer == 1 ? "1 stride matched to speed" : layer == 2 ? "2 feet on the ground, hips drop" : layer == 3 ? "3 wading: feet in snow prints, high knees, short steps" : layer == 4 ? "4 lean with the slope" : "1b foot locking (running)";
                        if (layer == 1) L.stride = on; else if (layer == 2) L.feet = on; else if (layer == 3) L.snow = on; else if (layer == 4) L.lean = on; else L.lockFeet = on;
                        Caption($"Layer {name}: {(on ? "ON" : "OFF")}");
                        string still = $"layer{layer}_{(on ? "ON" : "OFF")}";
                        if (layer == 1) { v.Player.Place(W(g, F.A), h0); CamPreset(90f, 3.4f, 0.6f, 0.6f); yield return Drive(_ => h0, 1.5f, true); Still(still); yield return Drive(_ => h0, 1.5f, true); }
                        else if (layer == 2) { var p0 = Vector2.Lerp(S.A, S.B, 0.5f) - new Vector2(S.Dir.y, -S.Dir.x) * 3f; v.Player.Place(W(g, p0), across); CamPreset(0f, 3.0f, 0.5f, 0.5f); yield return Drive(_ => across, 1.6f, false); Still(still); yield return Drive(_ => across, 1.4f, false); }
                        else if (layer == 3) { var p0 = Vector2.Lerp(N.A, N.B, 0.25f); v.Player.Place(W(g, p0), nh); CamPreset(90f, 3.2f, 0.7f, 0.6f); yield return Drive(_ => nh, 1.6f, false); Still(still); { var an = rig.Body.Anim; var fl = an.GetBoneTransform(HumanBodyBones.LeftFoot).position; var fr = an.GetBoneTransform(HumanBodyBones.RightFoot).position; var hp = an.GetBoneTransform(HumanBodyBones.Hips).position; var rp = v.Player.transform.position;
                            if (on) { CamPreset(80f, 2.2f, 0.5f, 0.45f); Still("05_wading_closeup"); CamPreset(160f, 2.4f, 1.5f, 0.1f); Still("06_prints_trench"); } Log($"snow {(on ? "ON" : "OFF")}: prints {rig.PrintCount} ({(rig.Prints ? rig.Prints.PressedPoints : 0)} fine points pressed), root {rp.y - g.SurfaceHeight(rp.x, rp.z):+0.00;-0.00} over the surface, snow {g.SnowDepth(rp.x, rp.z):0.00}, ankles {fl.y - g.SurfaceHeight(fl.x, fl.z):+0.00;-0.00} / {fr.y - g.SurfaceHeight(fr.x, fr.z):+0.00;-0.00}, hips over root {hp.y - rp.y:0.00}, drop {rig.Body.HipDrop:0.00}, sink {rig.Body.SinkHere:0.00}, grounds {rig.Body.GroundL - rp.y:+0.00;-0.00} / {rig.Body.GroundR - rp.y:+0.00;-0.00}"); } yield return Drive(_ => nh, 1.4f, false); }
                        else if (layer == 5) { v.Player.Place(W(g, F.A), h0); CamPreset(90f, 3.0f, 0.4f, 0.4f); yield return Drive(_ => h0, 1.5f, true); Still(still); yield return Drive(_ => h0, 1.5f, true); }
                        else { v.Player.Place(W(g, S.A), YawOf(S.Dir)); CamPreset(90f, 3.6f, 1.0f, 0.9f); yield return Drive(_ => YawOf(S.Dir), 1.6f, true); Still(still); yield return Drive(_ => YawOf(S.Dir), 1.4f, true); }
                    }
                }
                grab.End(); System.IO.File.WriteAllText(Out + "frames_layers/captions.txt", captions.ToString());
                Log($"layer clips: {grab.Count} frames = {grab.Count / Fps:0.0} s");
            }

            // ---- 4b. the test bodies: the same numbers per body, stills, the four-body video ----
            if (rig.BodyCount > 1) { yield return Bodies(F, S, N, flatWalk); rig.SetBody(rig.DefaultIndex); yield return Stand(0.5f); }

            // ---- 5. pass rules ----
            if (!(lockOn[1] < lockOff[1])) { Fail("running on the flat, foot locking did not cut the slide"); yield break; }
            if (!(lockOn[0] < 0.1f && lockOn[1] < 0.1f)) { Fail($"foot locking: walk {lockOn[0]:0.000} / run {lockOn[1]:0.000} m/s on the flat, target under 0.1"); yield break; }
            if (!(Mathf.Abs(downToe) < 0.03f)) { Fail($"walking down the slope the toe sits {downToe:+0.000;-0.000} m off the ground"); yield break; }
            if (!(onSlide[0] < offSlide[0])) { Fail("walking on the flat, the layers did not cut the foot slide"); yield break; }
            if (!(onSlide[1] < offSlide[1])) { Fail("running on the flat, the layers did not cut the foot slide"); yield break; }
            if (!(onSlide[2] < offSlide[2])) { Fail("walking up the slope, the layers did not cut the foot slide"); yield break; }

            // ---- 6. Play twice ----
            Log($"first Play: layers in the Play copy [{LayerText(rig)}]");
            AllLayers(rig, false);
            replay = true; EditorApplication.isPlaying = false;
            yield return null; yield return Wait(0.5f);
            v = V; rig = R;
            if (!v || !v.Ready || !rig || !rig.Body) { Fail("second Play: not ready"); yield break; }
            var asset = AssetDatabase.LoadAssetAtPath<AnimSettings>(AnimSceneTools.SettingsPath).layers;
            var L2 = rig.Settings.layers;
            bool same = Hash(v) == firstHash, layersBack = L2.stride == asset.stride && L2.feet == asset.feet && L2.snow == asset.snow && L2.lean == asset.lean && asset.stride && asset.feet && asset.snow && asset.lean;
            Log($"second Play: valley {(same ? "SAME" : "DIFFERENT")}, layers [{LayerText(rig)}] as the asset has them {layersBack}, edits {v.Ground.Edits.Count}");
            if (!same || !layersBack || v.Ground.Edits.Count != 0) { Fail("Play twice did not start clean"); yield break; }
            Done(errors > 0 ? 1 : 0);
        }
        // the support toe against the ground walking down and up the slope (bare ground): the sole should lie on it
        static IEnumerator SlopeToes(Line S)
        {
            var v = V; var rig = R; var g = v.Ground; var an = rig.Body.Anim;
            var tt = new[] { an.GetBoneTransform(HumanBodyBones.LeftToes), an.GetBoneTransform(HumanBodyBones.RightToes) };
            float H(Vector3 p) => p.y - rig.SoleGround(p.x, p.z) - rig.Meter.ToeBase;
            foreach (bool down in new[] { true, false })
            {
                AllLayers(rig, true); rig.Settings.layers.snow = false;
                var a = down ? S.B : S.A; var dir = ((down ? S.A : S.B) - a).normalized; v.Player.Place(W(g, a), YawOf(dir)); yield return Stand(0.3f);
                yield return Drive(_ => YawOf(dir), 1.0f, false);
                float sum = 0f, lo = float.MaxValue; int n = 0;
                for (int f = 0; f < 60; f++)
                {
                    v.Player.Move = Vector2.up; v.Player.Yaw = YawOf(dir); yield return null;
                    float h = Mathf.Min(H(tt[0].position), H(tt[1].position)); sum += h; lo = Mathf.Min(lo, h); n++;
                }
                Log($"walking {(down ? "down" : "up")} the slope ({S.Deg:0} deg, bare): the lower toe sits {sum / n:+0.000;-0.000} m over the ground on average (lowest {lo:+0.000;-0.000})");
                if (down) downToe = sum / n;
            }
        }
        static float downToe;

        // layer 1b: foot locking off vs on (everything else on)
        static IEnumerator LockBlock(Line flatWalk, Line S)
        {
            var rig = R;
            {
                var names = new[] { "walk, flat", "run, flat", "walk, down the slope", "run, up the slope" }; var a0 = new float[4]; var a1 = new float[4];
                for (int lk = 0; lk < 2; lk++)
                {
                    AllLayers(rig, true); rig.Settings.layers.lockFeet = lk == 1;
                    yield return Measure(names[0], flatWalk, false, false); (lk == 0 ? a0 : a1)[0] = lastSlide; if (lk == 1) { walkReach = lastReach; walkHip = lastHip; walkSunk = lastSunk; }
                    yield return Measure(names[1], flatWalk, true, false, 0.6f, 3.5f); (lk == 0 ? a0 : a1)[1] = lastSlide; if (lk == 1) { runReach = lastReach; runHip = lastHip; }
                    rig.Settings.layers.snow = false; yield return Measure(names[2], S, false, true); rig.Settings.layers.snow = true; (lk == 0 ? a0 : a1)[2] = lastSlide; if (lk == 1) downGap = lastGap; else downGap0 = lastGap;
                    rig.Settings.layers.snow = false; yield return Measure(names[3], S, true, false, 0.4f, 2.4f); rig.Settings.layers.snow = true; (lk == 0 ? a0 : a1)[3] = lastSlide; if (lk == 1) slopeReach = lastReach;
                }
                lockOff = a0; lockOn = a1;
                Log($"foot locking (m/s; off -> on): walk flat {a0[0]:0.000} -> {a1[0]:0.000}, run flat {a0[1]:0.000} -> {a1[1]:0.000}, walk down {a0[2]:0.000} -> {a1[2]:0.000}, run up {a0[3]:0.000} -> {a1[3]:0.000}; walking down, the planted sole off its ground {downGap0:0.000} -> {downGap:0.000} m");
            }

        }


        static float walkReach, walkHip, walkSunk, runReach, runHip, slopeReach;
        static float[] offSlide, onSlide, calibrated, lockOff, lockOn; static float downGap, downGap0; static float offGap, onGap;

        // ---------------- ANIM-1 step 2: the test bodies ----------------
        // Each body in turn on the same Walker, same controller, clips, layers and code: foot slide with locking (flat, slope),
        // the toe walking down, IK miss, hip drop, knee-deep snow, and fault numbers read from the bones (arms against the
        // body, shoulders up, pops); then the stills and the four passes of video.
        static IEnumerator Bodies(Line F, Line S, Line N, Line flatWalk)
        {
            var v = V; var rig = R; var g = v.Ground; string dir = Out + "bodies/"; System.IO.Directory.CreateDirectory(dir);
            rig.Settings.snow.pressPrints = false; // every body wades the same fresh snow
            var table = new List<string> { "body\twalk flat\trun flat\twalk down\trun up\ttoe walking down\tIK miss walk/run/slope\thip drop walk/run\ttoes in ground (walk)\tsnow: slide, hip drop, ankles under surface\thand-to-spine min L/R\telbow-to-spine min L/R\tshoulder height share\tbiggest pop (bone m/s, which)\ttorso half width L/R, depth front/back (m)\tupper arms turned out, most L/R (deg)\tforearm into the torso, arms layer off -> on: deepest (m), share of frames" };
            for (int b = 0; b < rig.BodyCount; b++)
            {
                rig.SetBody(b); yield return null; yield return null; string name = rig.BodyName;
                AllLayers(rig, true); rig.Settings.layers.snow = false; v.Player.Place(v.StartPoint, 0f); yield return Stand(0.8f);
                if (!rig.Body.IkRan) { Fail($"body {name}: the IK pass never ran"); yield break; }
                rig.Meter.ToeBase = 0f; rig.Meter.ToeBase = rig.Meter.ToeHeightOver(rig.SoleGround); rig.Settings.layers.snow = true;
                var an = rig.Body.Anim;
                var to = rig.Body.Torso;
                Log($"body {name} torso (from the mesh, rest pose): {(to.Valid ? $"half width {to.Left:0.000} / {to.Right:0.000} m (L/R), depth {to.Front:0.000} front / {to.Back:0.000} back, band {to.Lo:0.00}..{to.Hi:0.00} m over the hips, {to.Verts} verts" : "NOT MEASURED")}; rim per {360 / TorsoShape.Sectors} deg {(to.Rim != null ? string.Join(" ", to.Rim.Select(r => r.ToString("0.00"))) : "-")} (from the right, toward the front)");
                Log($"---- body {name}: human scale {an.humanScale:0.000}, leg {rig.Body.LegLength:0.00} m, feet bottom {an.leftFeetBottomHeight:0.000} m, toe bone {rig.Meter.ToeBase:0.000} m over the ground standing, toes bone {(an.GetBoneTransform(HumanBodyBones.LeftToes) ? "yes" : "NO")}");
                yield return LockBlock(flatWalk, S); var on = lockOn;
                yield return SlopeToes(S); float toeDown = downToe;
                AllLayers(rig, true); yield return Measure("walk, knee-deep snow", N, false, false, 1.0f, 2.4f); float snowSlide = lastSlide, snowHip = lastHip;
                float ankL = 0f, ankR = 0f; { var fl = an.GetBoneTransform(HumanBodyBones.LeftFoot).position; var fr = an.GetBoneTransform(HumanBodyBones.RightFoot).position; ankL = g.SurfaceHeight(fl.x, fl.z) - fl.y; ankR = g.SurfaceHeight(fr.x, fr.z) - fr.y; }
                // faults read from the bones over a walk and a run on the flat
                float[] hand = { 9f, 9f }, elbow = { 9f, 9f }; float shSum = 0f; int shN = 0, popN = 0; float pop = 0f; string popWhat = ""; float pen = 0f; int penN = 0, penF = 0;
                float[] penMax = new float[2], penShare = new float[2], armMax = new float[2];
                var bones = new[] { HumanBodyBones.LeftHand, HumanBodyBones.RightHand, HumanBodyBones.LeftLowerArm, HumanBodyBones.RightLowerArm, HumanBodyBones.LeftFoot, HumanBodyBones.RightFoot, HumanBodyBones.Head };
                var prev = new Vector3[bones.Length]; bool havePrev = false;
                var hips = an.GetBoneTransform(HumanBodyBones.Hips); var top = an.GetBoneTransform(HumanBodyBones.Neck) ?? an.GetBoneTransform(HumanBodyBones.Head);
                var head = an.GetBoneTransform(HumanBodyBones.Head); var ual = an.GetBoneTransform(HumanBodyBones.LeftUpperArm); var uar = an.GetBoneTransform(HumanBodyBones.RightUpperArm);
                float SpineDist(Vector3 p)
                {
                    Vector3 a = hips.position, c = top.position; var ab = c - a; float t = Mathf.Clamp01(Vector3.Dot(p - a, ab) / ab.sqrMagnitude);
                    var q = a + ab * t; var d = p - q; d -= Vector3.Project(d, ab.normalized); return d.magnitude;
                }
                perFrame = () =>
                {
                    var pt = v.Player.transform;
                    hand[0] = Mathf.Min(hand[0], SpineDist(an.GetBoneTransform(HumanBodyBones.LeftHand).position)); hand[1] = Mathf.Min(hand[1], SpineDist(an.GetBoneTransform(HumanBodyBones.RightHand).position));
                    elbow[0] = Mathf.Min(elbow[0], SpineDist(an.GetBoneTransform(HumanBodyBones.LeftLowerArm).position)); elbow[1] = Mathf.Min(elbow[1], SpineDist(an.GetBoneTransform(HumanBodyBones.RightLowerArm).position));
                    {   // the forearm (elbow, middle, hand) against the torso measured from the mesh
                        var up = (top.position - hips.position).normalized; var rt = pt.right; float deep = 0f;
                        foreach (var side in new[] { (HumanBodyBones.LeftLowerArm, HumanBodyBones.LeftHand), (HumanBodyBones.RightLowerArm, HumanBodyBones.RightHand) })
                        {
                            var e = an.GetBoneTransform(side.Item1).position; var hd = an.GetBoneTransform(side.Item2).position;
                            foreach (var q in new[] { e, Vector3.Lerp(e, hd, 0.5f), hd }) deep = Mathf.Max(deep, rig.Body.Torso.Inside(q, hips.position, up, rt));
                        }
                        pen = Mathf.Max(pen, deep); penN++; if (deep > 0.01f) penF++;
                    }
                    float hy = hips.position.y, span = head.position.y - hy; if (span > 0.1f) { shSum += ((ual.position.y + uar.position.y) * 0.5f - hy) / span; shN++; }
                    for (int k = 0; k < bones.Length; k++)
                    {
                        var lp = pt.InverseTransformPoint(an.GetBoneTransform(bones[k]).position);
                        if (havePrev && Time.deltaTime > 0f) { float sp = (lp - prev[k]).magnitude / Time.deltaTime; if (sp > pop) { pop = sp; popWhat = bones[k].ToString(); } }
                        prev[k] = lp;
                    }
                    havePrev = true; popN++;
                };
                for (int armsOn = 0; armsOn < 2; armsOn++)
                {   // arms layer off, then on (the bone numbers above are kept from the second pass, all layers on)
                    hand = new[] { 9f, 9f }; elbow = new[] { 9f, 9f }; shSum = 0f; shN = 0; pop = 0f; pen = 0f; penN = penF = 0;
                    AllLayers(rig, true); rig.Settings.layers.snow = false; rig.Settings.layers.arms = armsOn == 1;
                    v.Player.Place(W(g, F.A), YawOf(F.Dir)); yield return Stand(0.3f); havePrev = false; rig.Body.ArmMaxL = rig.Body.ArmMaxR = 0f;
                    yield return Drive(_ => YawOf(F.Dir), 3f, false); havePrev = false; yield return Drive(_ => YawOf(F.Dir), 3f, true);
                    penMax[armsOn] = pen; penShare[armsOn] = penN > 0 ? (float)penF / penN : 0f;
                    if (armsOn == 1) { armMax[0] = rig.Body.ArmMaxL; armMax[1] = rig.Body.ArmMaxR; }
                }
                perFrame = null; rig.Settings.layers.snow = true; rig.Settings.layers.arms = true;
                Log($"body {name} arms against the torso (walk + run, flat), arms layer off -> on: forearm goes in up to {penMax[0]:0.000} -> {penMax[1]:0.000} m, in more than 1 cm on {penShare[0] * 100f:0}% -> {penShare[1] * 100f:0}% of the frames; upper arms turned out at most {armMax[0]:0.0} / {armMax[1]:0.0} deg (L/R)");
                float sh = shN > 0 ? shSum / shN : 0f;
                Log($"body {name} faults: hand to the spine line, closest {hand[0]:0.000} / {hand[1]:0.000} m (L/R), elbow {elbow[0]:0.000} / {elbow[1]:0.000} m; shoulders at {sh:0.000} of hips-to-head; biggest bone speed against the body {pop:0.0} m/s ({popWhat}); knee-deep snow: slide {snowSlide:0.000} m/s, hips -{snowHip:0.00}, ankles {ankL:+0.00;-0.00} / {ankR:+0.00;-0.00} m under the surface");
                table.Add($"{name}\t{on[0]:0.000}\t{on[1]:0.000}\t{on[2]:0.000}\t{on[3]:0.000}\t{toeDown:+0.000;-0.000}\t{walkReach:0.000} / {runReach:0.000} / {slopeReach:0.000}\t{walkHip:0.00} / {runHip:0.00}\t{walkSunk:0.000}\t{snowSlide:0.000}, {snowHip:0.00}, {ankL:0.00}/{ankR:0.00}\t{hand[0]:0.000} / {hand[1]:0.000}\t{elbow[0]:0.000} / {elbow[1]:0.000}\t{sh:0.000}\t{pop:0.0} ({popWhat})\t{to.Left:0.000} / {to.Right:0.000}, {to.Front:0.000} / {to.Back:0.000}\t{armMax[0]:0.0} / {armMax[1]:0.0}\t{penMax[0]:0.000} -> {penMax[1]:0.000}, {penShare[0] * 100f:0}% -> {penShare[1] * 100f:0}%");
            }
            System.IO.File.WriteAllLines(dir + "table.tsv", table);
            foreach (var row in table) Log("body table | " + row.Replace("\t", " | "));

            // stills and the video: four passes in a row, the same camera and the same lines for every body
            if (!grab) { grab = v.Camera.gameObject.AddComponent<FrameGrabber>(); grab.Cam = v.Camera.Cam; v.Camera.gameObject.AddComponent<CamDriver>().Aim = AimCamera; v.Camera.Cam.fieldOfView = 40f; }
            rig.SetReviewLight(true); // judge the bodies in a neutral light (F8)
            rig.Settings.snow.pressPrints = true; // the stills and the video show the prints and the trench (the numbers above were taken without)
            captions.Clear(); if (recordMain) grab.Begin(Out + "frames_bodies");
            float h0 = YawOf(F.Dir), up = YawOf(S.Dir), nh = YawOf(N.Dir);
            for (int b = 0; b < rig.BodyCount; b++)
            {
                rig.SetBody(b); AllLayers(rig, true); rig.ClearPrints(); yield return null; string name = rig.BodyName, tag = b == 0 ? "ref" : rig.Settings.bodies[b - 1].name;
                v.Player.Place(W(g, F.A), h0); CamPreset(55f, 4.2f, 1.2f, 0.9f); yield return Stand(0.6f);
                Caption($"Body {name}: walk"); yield return Drive(_ => h0, 1.6f, false); Still($"bodies/{tag}_1_walk"); yield return Drive(_ => h0, 1.4f, false);
                Caption($"Body {name}: run"); yield return Drive(_ => h0, 1.2f, true); Still($"bodies/{tag}_2_run");
                CamPreset(15f, 2.6f, 1.2f, 1.0f); yield return Drive(_ => h0, 0.6f, true); Still($"bodies/{tag}_3_run_front"); yield return Drive(_ => h0, 0.7f, true);
                {   // arms clear the coat: the same run from the front, layer off then on
                    foreach (bool armsOn in new[] { false, true })
                    {
                        rig.Settings.layers.arms = armsOn; v.Player.Place(W(g, F.A), h0); CamPreset(15f, 2.6f, 1.2f, 1.0f); yield return Stand(0.3f);
                        Caption($"Body {name}: run, arms clear the coat {(armsOn ? "ON" : "OFF")} (upper arms turn out only while the hand passes the hips)"); yield return Drive(_ => h0, 1.4f, true);
                        Still($"bodies/{tag}_6_run_front_arms_{(armsOn ? "ON" : "OFF")}"); yield return Drive(_ => h0, 0.6f, true);
                    }
                    rig.Settings.layers.arms = true;
                }
                v.Player.Place(W(g, S.A), up); CamPreset(80f, 3.6f, 1.0f, 0.9f); yield return Stand(0.3f);
                Caption($"Body {name}: up a slope ({S.Deg:0} deg)"); yield return Drive(_ => up, 1.6f, false); Still($"bodies/{tag}_4_slope"); yield return Drive(_ => up, 1.4f, false);
                var na = Vector2.Lerp(N.A, N.B, 0.2f); v.Player.Place(W(g, na), nh); CamPreset(70f, 3.2f, 1.0f, 0.7f); yield return Stand(0.3f);
                rig.ClearPrints(); Caption($"Body {name}: knee-deep snow"); yield return Drive(_ => nh, 2.4f, false); Still($"bodies/{tag}_5_snow"); yield return Drive(_ => nh, 1.7f, false);
                CamPreset(150f, 3.0f, 1.7f, 0.2f); yield return Drive(_ => nh, 0.6f, false); Still($"bodies/{tag}_7_trench");
                Log($"body {name} snow pass: {rig.PrintCount} prints, {rig.TrenchPresses} trench cuts, {(rig.Prints ? rig.Prints.PressedPoints : 0)} fine points pressed, speed {v.Player.Speed:0.00} m/s (S0-MOVE speed x{(rig.Move != null ? rig.Move.SpeedShare : 1f):0.00}, plough drag {(rig.Move != null ? rig.Move.Plough : 0f):0.00}, effort {(rig.Move != null ? rig.Move.Effort : 0f):0.0}, stamina {(rig.Move != null ? rig.Move.Stamina : 100f):0}), plough {rig.Body.Plough:0.00}");
            }
            rig.Settings.snow.pressPrints = false;
            if (recordMain) { grab.End(); System.IO.File.WriteAllText(Out + "frames_bodies/captions.txt", captions.ToString()); Log($"bodies video: {grab.Count} frames = {grab.Count / Fps:0.0} s"); }
            rig.SetReviewLight(false);
        }

        // ---------------- arms against the coat: front contact sheets ----------------
        // six moments over one stride, from straight in front, arms layer off then on, walk and run, every body; one sheet each
        static IEnumerator ArmsSheets(Line F, string tag)
        {
            var v = V; var rig = R; var g = v.Ground; string dir = Out + "bodies/arms_" + tag + "/"; System.IO.Directory.CreateDirectory(dir);
            if (!grab) { grab = v.Camera.gameObject.AddComponent<FrameGrabber>(); grab.Cam = v.Camera.Cam; v.Camera.gameObject.AddComponent<CamDriver>().Aim = AimCamera; v.Camera.Cam.fieldOfView = 40f; }
            rig.SetReviewLight(true); captions.Clear(); if (recordMain) grab.Begin(Out + "frames_arms_" + tag);
            float h0 = YawOf(F.Dir);
            for (int b = 0; b < rig.BodyCount; b++)
            {
                rig.SetBody(b); AllLayers(rig, true); yield return null; string name = rig.BodyName, btag = b == 0 ? "ref" : rig.Settings.bodies[b - 1].name;
                foreach (bool run in new[] { false, true })
                    foreach (bool armsOn in new[] { false, true })
                    {
                        rig.Settings.layers.arms = armsOn; rig.Body.ArmMaxL = rig.Body.ArmMaxR = 0f;
                        v.Player.Place(W(g, F.A), h0); CamPreset(0f, 2.9f, 1.15f, 1.0f); yield return Stand(0.3f);
                        if (recordMain) Caption($"Body {name}: {(run ? "run" : "walk")} from the front, arms clear the coat {(armsOn ? "ON" : "OFF")} ({tag})");
                        yield return Drive(_ => h0, 1.4f, run);
                        var sheet = new Texture2D(3 * 640, 2 * 360, TextureFormat.RGB24, false);
                        float step = run ? 0.11f : 0.19f; // six moments over about one stride
                        for (int k = 0; k < 6; k++) { yield return Drive(_ => h0, step, run); Grab(sheet, (k % 3) * 640, (1 - k / 3) * 360); }
                        sheet.Apply(); string file = $"{btag}_{(run ? "run" : "walk")}_front_arms_{(armsOn ? "ON" : "OFF")}";
                        System.IO.File.WriteAllBytes(dir + file + ".png", sheet.EncodeToPNG()); Object.DestroyImmediate(sheet);
                        Log($"arms {tag} | body {name} | {(run ? "run" : "walk")} | arms {(armsOn ? "ON" : "OFF")} | upper arm turned out at most {rig.Body.ArmMaxL:0.0} / {rig.Body.ArmMaxR:0.0} deg (L/R) | sheet {file}");
                    }
                rig.Settings.layers.arms = true;
            }
            if (recordMain) { grab.End(); System.IO.File.WriteAllText(Out + "frames_arms_" + tag + "/captions.txt", captions.ToString()); Log($"arms video {tag}: {grab.Count} frames = {grab.Count / Fps:0.0} s"); }
            yield return LookCheck(F);
            rig.SetReviewLight(false);
        }
        static IEnumerator Sheet(string file, float h0, float step, bool run)
        {
            var sheet = new Texture2D(3 * 640, 2 * 360, TextureFormat.RGB24, false);
            for (int k = 0; k < 6; k++) { yield return Drive(_ => h0, step, run); Grab(sheet, (k % 3) * 640, (1 - k / 3) * 360); }
            sheet.Apply(); System.IO.File.WriteAllBytes(file + ".png", sheet.EncodeToPNG()); Object.DestroyImmediate(sheet);
        }
        // COLD-1 (C): both runs on the bare flat. 1) each clip's own ground speed: cadence only, feet layers off, the planted foot's
        // forward drift says how far off the speed is (native = guess x (1 - drift / speed)), twice. 2) at 3.0 m/s with every layer
        // on (the game's body) and with the feet layers off (the clip alone): slide, the loop seam, hip bob, shoulder twist,
        // feet turned out, knees bending off the walking plane. 3) side / front / feet sheets of each.
        static IEnumerator RunsSheets(Line F)
        {
            var v = V; var rig = R; var g = v.Ground; string dir = RunsOut;
            if (!grab) { grab = v.Camera.gameObject.AddComponent<FrameGrabber>(); grab.Cam = v.Camera.Cam; v.Camera.gameObject.AddComponent<CamDriver>().Aim = AimCamera; v.Camera.Cam.fieldOfView = 40f; }
            rig.SetReviewLight(true); rig.SetBody(rig.DefaultIndex); yield return null;
            float hf = YawOf(F.Dir); var st = rig.Settings.stride; bool keepLen = st.strideLength; float keepSprintClip = st.sprintClipSpeed;
            // the walker's run speed: its own settings, and S0-MOVE's spec when that drives it
            var ws = v.Player.Settings; float keepWs = ws.sprintSpeed, keepSpec = rig.Move != null ? rig.Move.Spec.sprintSpeed : 0f;
            void RunAt(float mps) { ws.sprintSpeed = mps; if (rig.Move != null) rig.Move.Spec.sprintSpeed = mps; }
            // the pure run clip while measuring: the sprint switch pushed far away (a slow clip speed would bring the sprint in)
            void PureRun(bool on) { st.sprintClipSpeed = on ? 100f : keepSprintClip; }
            float hs = rig.Body.Anim.humanScale;
            Log($"runs: body {rig.BodyName}, human scale {hs:0.000}; the current run clip's speed in the settings {st.runClipSpeed * hs:0.00} m/s; Tripo A clip {(rig.Settings.tripoRunA ? rig.Settings.tripoRunA.name + $" {rig.Settings.tripoRunA.length:0.000} s, looping {rig.Settings.tripoRunA.isLooping}" : "NONE")}");
            if (!rig.Settings.tripoRunA) { Fail("no Tripo A clip in the settings"); yield break; }
            // each clip's own ground speed, read off its feet: played at cadence 1 with no foot layers, the toe nearer the ground
            // (within 3 cm of its lowest) is the stance foot; its backward speed under the body is the speed the clip shows, its
            // sideways speed is skating the clip has in it
            var native = new float[2]; var skate = new float[2]; var stanceShare = new float[2];
            for (int ch = 0; ch < 2; ch++)
            {
                rig.SetRun(ch); if (rig.RunChoice != ch) { Fail("run choice " + ch + " did not take"); yield break; }
                RunAt(3.0f); PureRun(true); SetLayers(rig, true, false, false, false, false); rig.Settings.layers.heavyRun = false; st.strideLength = false; st.runClipSpeed = 3.0f / hs;
                var a0 = rig.Body.Anim; var toes = new[] { a0.GetBoneTransform(HumanBodyBones.LeftToes) ?? a0.GetBoneTransform(HumanBodyBones.LeftFoot), a0.GetBoneTransform(HumanBodyBones.RightToes) ?? a0.GetBoneTransform(HumanBodyBones.RightFoot) };
                v.Player.Place(W(g, F.A), hf); yield return Stand(0.3f); yield return Drive(_ => hf, 1.0f, true);
                var smp = new List<(Vector3 l, Vector3 r, float dt)>();
                perFrame = () => { var root = v.Player.transform; smp.Add((root.InverseTransformPoint(toes[0].position), root.InverseTransformPoint(toes[1].position), Time.deltaTime)); };
                yield return Drive(_ => hf, 2.5f, true); perFrame = null;
                float vz = 0f, vx = 0f, tt = 0f; int st0 = 0;
                for (int f = 0; f < 2; f++)
                {
                    float lo = float.MaxValue; foreach (var q in smp) lo = Mathf.Min(lo, f == 0 ? q.l.y : q.r.y);
                    for (int k = 1; k < smp.Count; k++)
                    {
                        Vector3 p0 = f == 0 ? smp[k - 1].l : smp[k - 1].r, p1 = f == 0 ? smp[k].l : smp[k].r;
                        if (p0.y > lo + 0.03f || p1.y > lo + 0.03f) continue;
                        float dt = smp[k].dt; vz += (p1.z - p0.z); vx += Mathf.Abs(p1.x - p0.x); tt += dt; st0++;
                    }
                }
                native[ch] = tt > 0f ? -vz / tt : 0f; skate[ch] = tt > 0f ? vx / tt : 0f; stanceShare[ch] = smp.Count > 0 ? st0 / (2f * (smp.Count - 1)) : 0f;
                Log($"clip {(ch == 0 ? "current" : "Tripo A")} at cadence 1: the stance foot goes back {native[ch]:0.00} m/s under the body (= its ground speed on this body), slides sideways {skate[ch] * 100f:0} cm/s, each foot is down {stanceShare[ch] * 100f:0}% of the time");
                st.strideLength = keepLen; PureRun(false); rig.SetRun(0);
            }
            if (native[1] > 0.2f)
            {
                rig.Settings.tripoRunAClipSpeed = native[1] / hs;
                var asset = AssetDatabase.LoadAssetAtPath<AnimSettings>(AnimSceneTools.SettingsPath); asset.tripoRunAClipSpeed = native[1] / hs; EditorUtility.SetDirty(asset); AssetDatabase.SaveAssets();
            }
            else Log("Tripo A: no stance speed measured; the settings keep their number");
            Log($"clip speeds: current {native[0]:0.00} m/s by the feet (its average speed {rig.Settings.stride.runClipSpeed * hs:0.00}), Tripo A {native[1]:0.00} m/s by the feet (RunCompare's 2.12), put in the settings for R");
            { rig.SetRun(1); Log($"the game's gait rules with Tripo A picked (the switch speeds kept): 3.0 m/s -> gait {LocoMath.ParamFor(3f / hs, st):0.00}, 4.0 m/s -> gait {LocoMath.ParamFor(4f / hs, st):0.00}, cadence x{LocoMath.Split(3f / hs, LocoMath.ParamFor(3f / hs, st), st).Rate:0.00} stride x{LocoMath.Split(3f / hs, LocoMath.ParamFor(3f / hs, st), st).Warp:0.00} at 3.0 (2 = the run)"); rig.SetRun(0); }
            for (int ch = 0; ch < 2; ch++)
            {
                string nm = ch == 0 ? "current" : "TripoA"; rig.SetRun(ch); RunAt(3.0f);
                // all layers with the torso at its default (calm), then for the current run at Y's calmer step, then the clip alone
                foreach (int mode in ch == 0 ? new[] { 0, 1, 2 } : new[] { 0, 2 })
                {
                    bool layers = mode < 2; var T = rig.Settings.torso; T.on = true; T.strong = mode == 1;
                    string lbl = mode == 0 ? "all layers" : mode == 1 ? "all layers, Y calmer" : "clip alone";
                    if (layers) AllLayers(rig, true); else { SetLayers(rig, true, false, false, false, false); rig.Settings.layers.heavyRun = false; }
                    rig.Settings.layers.snow = false; rig.Settings.layers.plough = false; // bare strip
                    yield return Measure($"{nm} {lbl}", F, true, false, 1.2f, 2.6f);
                    float slide = lastSlide, fwd = lastFwd, gap = lastGap, sp = lastSpeed;
                    // the second pass: bob, twist, the loop seam, joints
                    var B = rig.Body; var a = B.Anim; var hips = a.GetBoneTransform(HumanBodyBones.Hips);
                    var footL = a.GetBoneTransform(HumanBodyBones.LeftFoot); var footR = a.GetBoneTransform(HumanBodyBones.RightFoot);
                    var toeL = a.GetBoneTransform(HumanBodyBones.LeftToes); var toeR = a.GetBoneTransform(HumanBodyBones.RightToes);
                    var kneeL = a.GetBoneTransform(HumanBodyBones.LeftLowerLeg); var kneeR = a.GetBoneTransform(HumanBodyBones.RightLowerLeg);
                    var thL = a.GetBoneTransform(HumanBodyBones.LeftUpperLeg); var thR = a.GetBoneTransform(HumanBodyBones.RightUpperLeg);
                    v.Player.Place(W(g, F.A), hf); yield return Stand(0.4f);
                    // the feet's turn standing (this body's toe bones need not point along the foot): the run's turn-out is measured from it
                    var baseTurn = new float[2]; { var fw0 = v.Player.transform.forward; fw0.y = 0f; int bi = 0; foreach (var (ft, to) in new[] { (footL, toeL), (footR, toeR) }) { if (ft && to) { var d = to.position - ft.position; d.y = 0f; baseTurn[bi] = Vector3.SignedAngle(fw0, d, Vector3.up); } bi++; } }
                    yield return Drive(_ => hf, 1.2f, true);
                    B.ResetTwistMeasure(); float hLo = 999f, hHi = -999f, toeOutMax = 0f, toeOutSum = 0f, kneeOffMax = 0f, kneeOffSum = 0f; int n = 0;
                    float lastT = -1f, seamJump = 0f, stepSum = 0f; int steps = 0, wraps = 0; Vector3 prevL = Vector3.zero; bool havePrev = false;
                    perFrame = () =>
                    {
                        var root = v.Player.transform; float hy = hips.position.y - root.position.y; hLo = Mathf.Min(hLo, hy); hHi = Mathf.Max(hHi, hy);
                        var fw = root.forward; fw.y = 0f; fw.Normalize();
                        int fi = 0; foreach (var (ft, to) in new[] { (footL, toeL), (footR, toeR) }) { if (ft && to) { var d = to.position - ft.position; d.y = 0f; if (d.sqrMagnitude > 1e-6f) { float y = Mathf.Abs(Mathf.DeltaAngle(baseTurn[fi], Vector3.SignedAngle(fw, d, Vector3.up))); toeOutMax = Mathf.Max(toeOutMax, y); toeOutSum += y; } } fi++; }
                        foreach (var (th, kn, ft) in new[] { (thL, kneeL, footL), (thR, kneeR, footR) })
                        {
                            // the knee off the plane through the hip and the ankle that holds the walking direction (bowed in or out)
                            var hk = kn.position - th.position; var ha = ft.position - th.position; var nrm = Vector3.Cross(ha, fw);
                            if (nrm.sqrMagnitude < 1e-6f || ha.magnitude < 0.2f) continue; nrm.Normalize();
                            float off = Mathf.Abs(Mathf.Asin(Mathf.Clamp(Vector3.Dot(hk.normalized, nrm), -1f, 1f))) * Mathf.Rad2Deg; kneeOffMax = Mathf.Max(kneeOffMax, off); kneeOffSum += off;
                        }
                        n++;
                        // the loop seam: the left foot (root space) from one frame to the next, at the frame the clip wraps vs any other
                        var info = a.GetCurrentAnimatorStateInfo(0); float t = info.normalizedTime % 1f; var pl = root.InverseTransformPoint(footL.position);
                        if (havePrev) { float step = (pl - prevL).magnitude; if (lastT >= 0f && t < lastT - 0.5f) { seamJump = Mathf.Max(seamJump, step); wraps++; } else { stepSum += step; steps++; } }
                        prevL = pl; havePrev = true; lastT = t;
                    };
                    string tag = $"{nm}_{lbl.Replace(", ", "_").Replace(' ', '_')}";
                    CamPreset(90f, 3.4f, 0.9f, 0.7f); yield return Sheet(dir + tag + "_side", hf, 0.09f, true);
                    CamPreset(0f, 3.2f, 1.1f, 0.9f); yield return Sheet(dir + tag + "_front", hf, 0.09f, true);
                    perFrame = null;
                    if (layers) { CamPreset(70f, 1.8f, 0.35f, 0.2f); yield return Sheet(dir + tag + "_feet", hf, 0.07f, true); }
                    float meanStep = steps > 0 ? stepSum / steps : 0f;
                    Log($"RUN {nm,-7} | {lbl} | speed {sp:0.00} m/s | planted foot slides {slide * 100f:0.0} cm/s (forward drift {fwd * 100f:+0.0;-0.0} cm/s), off the ground {gap * 100f:0.0} cm | gait {lastParam:0.00} cadence x{lastRate:0.00} stride x{lastWarp:0.00} | hip bob {(hHi - hLo) * 100f:0.0} cm peak to peak | shoulders over hips {B.TwistShownHi - B.TwistShownLo:0} deg shown (clip {B.TwistRawHi - B.TwistRawLo:0}) peak to peak | knees off the leg plane mean {(n > 0 ? kneeOffSum / (2 * n) : 0):0} max {kneeOffMax:0} deg | foot at the clip's wrap moves {seamJump * 100f:0.0} cm vs {meanStep * 100f:0.0} cm a frame (a rough read; the muscle seam above is the measure)");
                }
            }
            rig.Settings.torso.strong = false; ws.sprintSpeed = keepWs; if (rig.Move != null) rig.Move.Spec.sprintSpeed = keepSpec; PureRun(false); rig.SetRun(0); AllLayers(rig, true);
        }
        static IEnumerator TwistSheets(Line F)
        {
            var v = V; var rig = R; var g = v.Ground; string dir = TwistOut; System.IO.Directory.CreateDirectory(dir);
            if (!grab) { grab = v.Camera.gameObject.AddComponent<FrameGrabber>(); grab.Cam = v.Camera.Cam; v.Camera.gameObject.AddComponent<CamDriver>().Aim = AimCamera; v.Camera.Cam.fieldOfView = 40f; }
            rig.SetReviewLight(true); rig.SetBody(rig.DefaultIndex); AllLayers(rig, true); yield return null;
            float hf = YawOf(F.Dir); var T = rig.Settings.torso;
            Log($"torso twist: body {rig.BodyName}, keep {T.twistKeep:0.00} (calm) / {T.strongKeep:0.00} (calmer), smooth {T.twistSmooth:0.00} s, middle {T.twistMidSeconds:0.0} s, head counter {T.headCounter:0.00}, load {rig.Settings.feel.load:0.00}, heavy run {(rig.Settings.layers.heavyRun ? "on" : "off")}");
            foreach (bool run in new[] { false, true })
            {
                float rawPP = 0f;
                foreach (int mode in new[] { 0, 1, 2 })
                {
                    bool on = mode > 0; T.on = on; T.strong = mode == 2; var B = rig.Body; var head = B.Anim.GetBoneTransform(HumanBodyBones.Head);
                    v.Player.Place(W(g, F.A), hf); CamPreset(0f, 3.2f, 1.3f, 1.1f); yield return Stand(0.5f);
                    var headAxis = head ? Quaternion.Inverse(head.rotation) * v.Player.transform.forward : Vector3.forward;
                    yield return Drive(_ => hf, 1.5f, run);
                    B.ResetTwistMeasure(); float gLo = 999f, gHi = -999f, gMid = 0f; bool gHave = false;
                    perFrame = () => { if (!head) return; float y = LocoMath.YawBetween(v.Player.transform.forward, head.rotation * headAxis); gMid = gHave ? LocoMath.Damp(gMid, y, 1f, Time.deltaTime) : y; gHave = true; gLo = Mathf.Min(gLo, y - gMid); gHi = Mathf.Max(gHi, y - gMid); };
                    string tag = $"{(run ? "run" : "walk")}_twist_{(mode == 0 ? "OFF" : mode == 1 ? "CALM" : "CALMER")}";
                    yield return Sheet(dir + tag, hf, run ? 0.11f : 0.19f, run); perFrame = null;
                    float pp = B.TwistShownHi - B.TwistShownLo, rp = B.TwistRawHi - B.TwistRawLo; if (!on) rawPP = pp;
                    Log($"twist {(run ? "run" : "walk")} | Y {(mode == 0 ? "OFF" : mode == 1 ? "CALM" : "CALMER")} | shoulders over hips swing {pp:0.0} deg peak to peak as shown (the clip's own {rp:0.0}){(on && rawPP > 0f ? $" = {pp / rawPP:0.00} of the clip's" : "")} | head gaze swing {gHi - gLo:0.0} deg peak to peak | speed {v.Player.Speed:0.00} m/s | sheet {tag}");
                }
            }
            T.on = true; T.strong = false;
        }
        static IEnumerator DeepSheets(Line F, Line N)
        {
            var v = V; var rig = R; var g = v.Ground; string dir = Out + "feel/"; System.IO.Directory.CreateDirectory(dir);
            if (!grab) { grab = v.Camera.gameObject.AddComponent<FrameGrabber>(); grab.Cam = v.Camera.Cam; v.Camera.gameObject.AddComponent<CamDriver>().Aim = AimCamera; v.Camera.Cam.fieldOfView = 40f; }
            rig.SetReviewLight(true); captions.Clear(); if (recordMain) grab.Begin(Out + "frames_feel");
            rig.Settings.snow.pressPrints = true; // the sheets show the prints and the trench (the snow under the feet is read from Core, not from them)
            int def = rig.DefaultIndex; float hn = YawOf(N.Dir), hf = YawOf(F.Dir);
            Log($"deep-snow speed: {(rig.Move != null ? "S0-MOVE-4 rules on the walker (MoveBody, footprint read, plough drag " + rig.Settings.move.ground.ploughFrom.ToString("0.000") + "-" + rig.Settings.move.ground.ploughFull.ToString("0.000") + " of the leg), leg = this body's hip height " + rig.Move.Spec.leg.ToString("0.00") + " m" : "Core's old walker slowdown (no S0-MOVE rules)")}");
            var order = new List<int> { def }; for (int b = 0; b < rig.BodyCount; b++) if (b != def) order.Add(b);
            foreach (float depth in new[] { 0.3f, 0.5f, 0.75f })
            {
                SetSnowStrip(g, N, 3.5f, depth, 2.5f); yield return null; yield return null;
                foreach (int b in order)
                {
                    rig.SetBody(b); AllLayers(rig, true); yield return null; string name = rig.BodyName, btag = b == 0 ? "ref" : rig.Settings.bodies[b - 1].name; var B = rig.Body;
                    foreach (bool on in new[] { false, true })
                    {
                        rig.Settings.layers.plough = on; rig.ClearPrints();
                        v.Player.Place(W(g, N.A + N.Dir * 2.6f), hn); CamPreset(90f, 3.2f, 0.9f, 0.55f); yield return Stand(0.3f);
                        yield return Drive(_ => hn, 1.2f, false);
                        B.ResetLegMeasure(); rig.Meter.Reset(); float pSum = 0f, sSum = 0f; int n = 0; perFrame = () => { pSum += B.Plough; sSum += B.SinkHere; n++; };
                        bool still = b == def;
                        if (still && recordMain) Caption($"Body {name}: walk in {depth:0.00} m of loose snow, deep snow gait {(on ? "ON (capped, plough)" : "OFF (old high knees)")}");
                        if (still) yield return Sheet($"{dir}{btag}_deep_{depth * 100:0}cm_gait_{(on ? "ON" : "OFF")}", hn, 0.2f, false); else yield return Drive(_ => hn, 1.2f, false);
                        perFrame = null; float sink = n > 0 ? sSum / n : 0f;
                        Log($"deep | body {name} | snow {depth:0.00} m | gait {(on ? "ON" : "OFF")} | loose under the body {sink:0.00} m = {sink / B.LegLength:0.00} of the leg ({B.LegLength:0.00} m), {sink / Mathf.Max(0.01f, B.KneeHeight):0.00} of the knee height ({B.KneeHeight:0.00} m) | plough {(n > 0 ? pSum / n : 0f):0.00} | swinging sole at most {B.SoleOverKneeMax:0.00} of the knee height over its ground | knee over its hip at most {B.KneeOverHipMax:+0.00;-0.00} m | speed {v.Player.Speed:0.00} m/s (S0-MOVE speed x{(rig.Move != null ? rig.Move.SpeedShare : 1f):0.00}, plough drag {(rig.Move != null ? rig.Move.Plough : 0f):0.00}, effort {(rig.Move != null ? rig.Move.Effort : 0f):0.0}, stamina {(rig.Move != null ? rig.Move.Stamina : 100f):0}), cadence x{B.Rate:0.00}, stride x{B.Warp:0.00}, slide {rig.Meter.MeanSlide:0.000} m/s");
                    }
                    if (depth == 0.3f) Log($"deep switch | body {name} | plough starts at loose {rig.Settings.snow.ploughStart * B.KneeHeight:0.00} m = {rig.Settings.snow.ploughStart * B.KneeHeight / B.LegLength:0.00} of the leg, full at {rig.Settings.snow.ploughFull * B.KneeHeight:0.00} m = {rig.Settings.snow.ploughFull * B.KneeHeight / B.LegLength:0.00} of the leg (knee {B.KneeHeight:0.00}, ankle {B.AnkleHeight:0.00}, leg {B.LegLength:0.00} m)");
                }
            }
            SetSnowStrip(g, N, 3.5f, 0.5f, 2.5f); yield return null; yield return null;
            // 3c: in 0.5 m, the code-made plough against the UAL 2 zombie walk blended in (default body, side and front)
            rig.SetBody(def); AllLayers(rig, true); yield return null; { var P = rig.Body; string t = def == 0 ? "ref" : rig.Settings.bodies[def - 1].name;
                foreach (bool clip in new[] { false, true })
                    foreach (bool front in new[] { false, true })
                    {
                        rig.Settings.layers.ploughClip = clip; rig.ClearPrints(); v.Player.Place(W(g, N.A + N.Dir * 2.6f), hn); CamPreset(front ? 0f : 90f, 3.2f, 0.9f, 0.55f); yield return Stand(0.3f); yield return Drive(_ => hn, 1.2f, false);
                        P.ResetLegMeasure(); rig.Meter.Reset();
                        if (recordMain) Caption($"Body {rig.BodyName}: 0.50 m of loose snow, plough {(clip ? "with the UAL 2 zombie walk blended in" : "code-made (the walk clip, capped and shortened)")}, {(front ? "front" : "side")}");
                        yield return Sheet($"{dir}{t}_plough_{(clip ? "clip" : "code")}_{(front ? "front" : "side")}", hn, 0.2f, false);
                        Log($"plough clip {(clip ? "ON" : "OFF")} {(front ? "front" : "side")} | body {rig.BodyName} | plough {P.Plough:0.00} | sole at most {P.SoleOverKneeMax:0.00} of the knee height | knee over hip at most {P.KneeOverHipMax:+0.00;-0.00} m | cadence x{P.Rate:0.00}, stride x{P.Warp:0.00}, slide {rig.Meter.MeanSlide:0.000} m/s");
                    }
                rig.Settings.layers.ploughClip = false; }
            // 3b at a true speed: knee-deep and thigh-deep, side view, four moments across one stride (top: as seen, the trench;
            // bottom: the snow hidden, an orange line at its surface and a grey one at the firm ground, so the leg under it shows)
            rig.SetBody(def); AllLayers(rig, true); yield return null;
            {
                var P = rig.Body; string t = def == 0 ? "ref" : rig.Settings.bodies[def - 1].name;
                float hipH = P.LegLength + P.AnkleHeight;
                foreach (var (label, depth) in new[] { ("knee", P.KneeHeight), ("thigh", (P.KneeHeight + hipH) * 0.5f) })
                {
                    SetSnowStrip(g, N, 3.5f, depth, 1.0f); yield return null; yield return null; rig.ClearPrints(); // a short taper: the stride sheet stays in full-depth snow
                    v.Player.Place(W(g, N.A + N.Dir * 1.2f), hn); CamPreset(90f, 3.0f, 0.75f, 0.45f); yield return Stand(0.3f);
                    yield return Drive(_ => hn, 1.5f, false);
                    if (recordMain) Caption($"Body {rig.BodyName}: {label}-deep snow ({depth:0.00} m) at a true speed, plough side view");
                    yield return StrideSheet($"{dir}{t}_plough_{label}_side", hn, 1.0f); // measured against the untouched snow 1 m to the side (the mover packs its own path)
                    Log($"plough {label} | body {rig.BodyName} | loose {depth:0.00} m = {depth / P.LegLength:0.00} of the leg | speed {v.Player.Speed:0.00} m/s (S0-MOVE speed x{(rig.Move != null ? rig.Move.SpeedShare : 1f):0.00}, plough drag {(rig.Move != null ? rig.Move.Plough : 0f):0.00}, effort {(rig.Move != null ? rig.Move.Effort : 0f):0.0}, stamina {(rig.Move != null ? rig.Move.Stamina : 100f):0}), cadence x{P.Rate:0.00}, stride x{P.Warp:0.00}, plough {P.Plough:0.00} | swinging sole under the surface by at least {stride4Under:0.00} m (0 or less = it came out) | the knee ahead of its foot on {stride4ShinLead * 100f:0}% of the swing frames (the shin leads) | {rig.TrenchPresses} trench cuts, {rig.PrintCount} prints | sheet {t}_plough_{label}_side | ended {Vector2.Dot(new Vector2(v.Player.transform.position.x, v.Player.transform.position.z) - N.A, N.Dir):0.0} m along the {N.Len:0.0} m strip (full depth from 1.0 m to {N.Len - 1f:0.0} m)");
                    yield return Drive(_ => hn, 1.0f, false);
                    if (label == "thigh") { CamPreset(150f, 3.0f, 1.7f, 0.2f); yield return Drive(_ => hn, 0.4f, false); Still($"feel/{t}_trench_{label}"); }
                }
            }
            // the base colour: Art's own against the lighter map (default body, front, review light, standing then walking)
            foreach (bool lightOn in new[] { false, true })
            {
                rig.Settings.lightTexture = lightOn; rig.SetBody(def); AllLayers(rig, true); yield return null;
                v.Player.Place(W(g, F.A), hf); CamPreset(0f, 2.9f, 1.15f, 1.0f); yield return Stand(0.6f);
                if (recordMain) Caption($"Body {rig.BodyName}: base colour {rig.TextureName}");
                yield return Sheet($"{dir}{(def == 0 ? "ref" : rig.Settings.bodies[def - 1].name)}_texture_{(lightOn ? "light" : "dark")}", hf, 0.19f, false);
            }
            rig.Settings.lightTexture = true; rig.SetBody(def);
            // the heavy run and the load, default body, on the flat (side view)
            rig.SetBody(def); AllLayers(rig, true); yield return null; var D = rig.Body; string dtag = def == 0 ? "ref" : rig.Settings.bodies[def - 1].name; float load0 = rig.Settings.feel.load;
            foreach (bool heavy in new[] { false, true })
            {
                rig.Settings.layers.heavyRun = heavy; rig.Settings.feel.load = heavy ? load0 : 0f;
                v.Player.Place(W(g, F.A), hf); CamPreset(90f, 3.6f, 1.0f, 0.9f); yield return Stand(0.3f); yield return Drive(_ => hf, 1.2f, true);
                var hips = D.Anim.GetBoneTransform(HumanBodyBones.Hips); float lo = 9f, hi = -9f, air = 0f; int fr = 0;
                perFrame = () => { float y = hips.position.y - v.Player.transform.position.y; lo = Mathf.Min(lo, y); hi = Mathf.Max(hi, y); fr++; if (!D.LockedL && !D.LockedR) air++; };
                if (recordMain) Caption($"Body {rig.BodyName}: run, heavy run {(heavy ? $"ON, load {load0:0.00}" : "OFF, load 0")}");
                D.ResetLegMeasure(); D.ReachSum = 0f; D.ReachN = 0;
                yield return Sheet($"{dir}{dtag}_run_heavy_{(heavy ? "ON" : "OFF")}", hf, 0.11f, true); perFrame = null;
                Log($"heavy run {(heavy ? "ON" : "OFF")} | hips bounce {hi - lo:0.000} m, hips over the root {lo:0.00}..{hi:0.00} m, no foot held {100f * air / Mathf.Max(1, fr):0}% of the frames, both soles off the ground (over 3 cm) {100f * D.FlightFrames / Mathf.Max(1, D.RunFrames):0}% of the frames, a sole at most {D.RunSoleMax:0.00} of the knee height up | torso (hips to neck) leans {D.PitchSum / Mathf.Max(1, D.PitchN):0} deg forward of the rest pose on average, {D.PitchMax:0} at most (cap {rig.Settings.feel.runLeanCapDeg:0}), head turned back up {D.HeadUp:0} deg | IK misses its ankle goal by {D.ReachSum / Mathf.Max(1, D.ReachN):0.000} m | cadence x{D.Rate:0.00}, stride x{D.Warp:0.00}, speed {v.Player.Speed:0.00} m/s");
                if (heavy) { CamPreset(90f, 3.6f, 1.0f, 0.9f); Still($"feel/{dtag}_run_heavy_side"); }
            }
            foreach (float load in new[] { 0f, 0.5f, 1f })
            {
                rig.Settings.feel.load = load;
                v.Player.Place(W(g, F.A), hf); CamPreset(90f, 3.4f, 1.0f, 0.9f); yield return Stand(0.3f); yield return Drive(_ => hf, 1.2f, false);
                if (recordMain) Caption($"Body {rig.BodyName}: walk, pack load / fatigue {load:0.0}");
                yield return Sheet($"{dir}{dtag}_walk_load_{load * 100:0}", hf, 0.19f, false);
                Log($"load {load:0.0} | walk, hips -{D.HipDrop:0.00} m, cadence x{D.Rate:0.00}, stride x{D.Warp:0.00}");
            }
            rig.Settings.feel.load = load0; rig.Settings.snow.pressPrints = false;
            if (recordMain) { grab.End(); System.IO.File.WriteAllText(Out + "frames_feel/captions.txt", captions.ToString()); Log($"feel video: {grab.Count} frames = {grab.Count / Fps:0.0} s"); }
            rig.SetReviewLight(false);
        }
        // a strip of exactly `depth` m of snow along a line (tapering to none at the ends and sides)
        static void SetSnowStrip(GroundData g, Line line, float width, float depth, float taper)
        {
            var dir = line.Dir; var side = new Vector2(dir.y, -dir.x); float len = line.Len;
            var lo = Vector2.Min(line.A, line.B) - Vector2.one * (width + 1f); var hi = Vector2.Max(line.A, line.B) + Vector2.one * (width + 1f);
            g.Nearest(lo.x, lo.y, out int i0, out int j0); g.Nearest(hi.x, hi.y, out int i1, out int j1);
            for (int j = j0; j <= j1; j++) for (int i = i0; i <= i1; i++)
            {
                { float was = g.PackedAt(i, j); if (was > 0f) g.ChangePacked(i, j, -was); } // S0-MOVE packs the path into the ground: each pass starts on fresh snow
                var p = new Vector2(g.Origin.x + i * g.Cell, g.Origin.y + j * g.Cell) - line.A;
                float along = Vector2.Dot(p, dir), across = Mathf.Abs(Vector2.Dot(p, side));
                if (along < 0f || along > len || across > width * 0.5f) continue;
                float k = Mathf.Min(1f, Mathf.Min(along, len - along) / taper) * Mathf.Min(1f, (width * 0.5f - across) / 0.75f);
                float now = g.SnowAt(i, j), want = depth * Mathf.SmoothStep(0f, 1f, k);
                if (Mathf.Abs(want - now) > 1e-4f) g.ChangeSnow(i, j, want - now);
            }
        }
        static void Grab(Texture2D sheet, int x, int y, int w = 640, int h = 360)
        {
            var cam = V.Camera.Cam; AimCamera();
            var rt = RenderTexture.GetTemporary(w, h, 24); var old = cam.targetTexture; cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
            sheet.ReadPixels(new Rect(0, 0, w, h), x, y); RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt);
        }

        // four moments across one stride (the walk cycle's quarters, read from the Animator's own clock), side by side: the top
        // row as seen, the bottom row with the ground and the fine snow hidden and two lines drawn on the far side of the body:
        // orange at the snow's surface (with `fresh`: the untouched snow's top, as the body packs its own path), grey at the firm ground. Measures the swinging sole's depth under the surface and how
        // often the knee is ahead of its foot while it swings (the shin leads through the snow)
        static float stride4Under, stride4ShinLead;
        static IEnumerator StrideSheet(string file, float heading, float beside = 0f)
        {
            var v = V; var rig = R; var g = v.Ground; var B = rig.Body; var an = B.Anim; var w = v.Player;
            const int Cw = 480, Ch = 270;
            var sheet = new Texture2D(4 * Cw, 2 * Ch, TextureFormat.RGB24, false);
            var mat = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
            GameObject Bar(Color c) { var o = GameObject.CreatePrimitive(PrimitiveType.Cube); Object.DestroyImmediate(o.GetComponent<Collider>()); var m = new Material(mat); m.SetColor("_BaseColor", c); o.GetComponent<Renderer>().sharedMaterial = m; o.SetActive(false); return o; }
            var surf = Bar(new Color(1f, 0.45f, 0.05f)); var firm = Bar(new Color(0.25f, 0.25f, 0.25f));
            var fg = g as IFirmGround;
            var fl = an.GetBoneTransform(HumanBodyBones.LeftFoot); var fr = an.GetBoneTransform(HumanBodyBones.RightFoot);
            var kl = an.GetBoneTransform(HumanBodyBones.LeftLowerLeg); var kr = an.GetBoneTransform(HumanBodyBones.RightLowerLeg);
            float under = 9f; int swing = 0, lead = 0;
            // the snow's top: here, or (beside > 0) the untouched snow that far to the side, as the mover packs its own path
            float Top(Vector3 at) { if (beside <= 0f) return g.SurfaceHeight(at.x, at.z); var fw0 = w.transform.forward; fw0.y = 0f; fw0.Normalize(); var o = at - Vector3.Cross(Vector3.up, fw0) * beside; return g.SurfaceHeight(o.x, o.z); }
            void Sample()
            {
                var fwd = w.transform.forward; fwd.y = 0f; fwd.Normalize();
                foreach (var (f, k) in new[] { (fl, kl), (fr, kr) })
                {
                    float sole = f.position.y - B.AnkleHeight, ground = fg != null ? fg.FirmHeight(f.position.x, f.position.z) : g.SurfaceHeight(f.position.x, f.position.z);
                    if (sole - ground < 0.04f) continue; // planted: not swinging
                    swing++; under = Mathf.Min(under, Top(f.position) - sole);
                    if (Vector3.Dot(k.position - f.position, fwd) > 0f) lead++;
                }
            }
            float NT() => an.GetCurrentAnimatorStateInfo(0).normalizedTime;
            float start = Mathf.Floor(NT()) + 1f, give = Time.time + 6f;
            for (int q = 0; q < 4; q++)
            {
                float target = start + q * 0.25f;
                while (NT() < target && Time.time < give) { w.Yaw = heading; w.Move = Vector2.up; w.Sprint = false; Sample(); yield return null; }
                Grab(sheet, q * Cw, Ch, Cw, Ch);
                // the x-ray view: the ground's chunks and the fine snow hidden, the surface and the firm ground drawn as lines
                var hide = v.Chunks.GetComponentsInChildren<Renderer>().Concat(rig.Prints ? rig.Prints.GetComponentsInChildren<Renderer>().Where(r => r.name.StartsWith("Snow prints")) : new Renderer[0]).Where(r => r.enabled).ToArray();
                foreach (var r in hide) r.enabled = false;
                var p = w.transform.position; var fw = w.transform.forward; fw.y = 0f; fw.Normalize(); var side = Vector3.Cross(Vector3.up, fw);
                var at = p - side * 0.45f; float bot = fg != null ? fg.FirmHeight(p.x, p.z) : g.SurfaceHeight(p.x, p.z), top = Top(p);
                foreach (var (bar, y) in new[] { (surf, top), (firm, bot) })
                {
                    bar.SetActive(true); bar.transform.position = new Vector3(at.x, y, at.z); bar.transform.rotation = Quaternion.LookRotation(fw);
                    bar.transform.localScale = new Vector3(0.01f, 0.012f, 5f);
                }
                Grab(sheet, q * Cw, 0, Cw, Ch);
                surf.SetActive(false); firm.SetActive(false); foreach (var r in hide) r.enabled = true;
            }
            sheet.Apply(); System.IO.File.WriteAllBytes(file + ".png", sheet.EncodeToPNG());
            Object.DestroyImmediate(sheet); Object.DestroyImmediate(surf.GetComponent<Renderer>().sharedMaterial); Object.DestroyImmediate(firm.GetComponent<Renderer>().sharedMaterial); Object.DestroyImmediate(mat); Object.Destroy(surf); Object.Destroy(firm);
            stride4Under = under; stride4ShinLead = swing > 0 ? (float)lead / swing : 0f;
            if (Time.time >= give) Debug.LogWarning("ANIM stride sheet: the walk cycle did not come round in 6 s");
        }

        // why textured bodies read dark: the body's pixels in the review light, textured vs the same light on a white body,
        // with the sun where the look puts it and with it from over the camera's shoulder; the mesh's normals; the map's albedo
        // TEX-1: raw frames for the size sheets (tools/anim/tex_sheets.py lays them out with labels). The default body stands on
        // the flat, frozen in one pose, three-quarter front to the play camera; per look, view and screen size the four texture
        // levels are rendered in the same frame and cropped to the same rect around the body
        public const string TexOut = "../reports/playtest/2026-12-10_tex1/";
        static IEnumerator TexSheets(Line F)
        {
            var v = V; var rig = R; rig.SetBody(rig.DefaultIndex); rig.ApplyTexture(); yield return null;
            if (rig.TexLevels == 0) { Fail("TEX-1: the default body has no texture sizes (GE/Anim/Make texture sizes)"); yield break; }
            string raw = TexOut + "raw/"; System.IO.Directory.CreateDirectory(raw);
            float h = Mathf.Atan2(F.Dir.x, F.Dir.y) * Mathf.Rad2Deg;
            v.Player.Place(W(v.Ground, Vector2.Lerp(F.A, F.B, 0.5f)), h); yield return Stand(1.2f);
            var an = rig.Body.Anim; an.speed = 0f; // one pose for every frame
            var cam = v.Camera; cam.enabled = true; cam.Yaw = h + 180f - 35f; cam.Pitch = 8f;
            var tex = new System.Text.StringBuilder("level\tpx\tformat\tmips\tgpu_bytes\n");
            for (int l = 0; l <= rig.TexLevels; l++) { rig.SetTexLevel(l); var t = rig.CurrentTexture; tex.AppendLine($"{l}\t{t.width}\t{t.graphicsFormat}\t{t.mipmapCount}\t{AnimRig.GpuBytes(t)}"); Log($"TEX-1 level {l}: {t.name} {t.width}x{t.height}, {t.graphicsFormat}, {t.mipmapCount} mips, GPU {AnimRig.GpuBytes(t) / 1048576.0:0.000} MB (with mips)"); }
            System.IO.File.WriteAllText(TexOut + "levels.tsv", tex.ToString());
            var shots = new System.Text.StringBuilder("file\tlook\tview\tres\n");
            foreach (bool review in new[] { true, false })
            {
                rig.SetReviewLight(review); for (int f = 0; f < 4; f++) yield return null;
                for (int view = 0; view < 3; view++)
                {
                    if (!review && view != 1) continue; // the play look: the normal distance only
                    rig.ViewStep = view; for (int f = 0; f < 3; f++) yield return null;
                    foreach (var (W0, H0) in new[] { (1920, 1080), (2560, 1440) })
                    {
                        if (!review && W0 != 1920) continue;
                        var rt = RenderTexture.GetTemporary(W0, H0, 24); var old = cam.Cam.targetTexture; cam.Cam.targetTexture = rt;
                        var box = TexBox(cam.Cam, rig.Body, W0, H0, 0.12f);
                        RectInt chest = default; if (review && view == 0 && W0 == 2560) chest = TexChest(cam.Cam, an, W0, H0);
                        for (int l = 0; l <= rig.TexLevels; l++)
                        {
                            rig.SetTexLevel(l); cam.Cam.Render();
                            string name = $"{(review ? "review" : "play")}_{view}_{H0}p_{l}";
                            SaveCrop(rt, box, raw + name + ".png"); shots.AppendLine($"{name}\t{(review ? "review" : "play")}\t{view}\t{H0}");
                            if (chest.width > 0) SaveCrop(rt, chest, raw + $"chest_{l}.png");
                        }
                        cam.Cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt);
                    }
                }
            }
            System.IO.File.WriteAllText(TexOut + "shots.tsv", shots.ToString());
            rig.ViewStep = 0; an.speed = 1f; rig.SetTexLevel(rig.TexLevels); rig.SetReviewLight(true);
            Log($"TEX-1: views close (play camera, {v.Settings.camera.back:0.00} m back, fov {v.Settings.camera.fov:0}), normal {rig.Settings.view.normalBack:0.#} m, far {rig.Settings.view.farBack:0.#} m; body {rig.BodyName}");
        }
        // the body's screen rect (its renderers' bounds) with a margin, clamped to the frame
        static RectInt TexBox(Camera c, BodyRig body, int w, int h, float margin)
        {
            var rs = body.GetComponentsInChildren<Renderer>(); var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds);
            float x0 = 1e9f, y0 = 1e9f, x1 = -1e9f, y1 = -1e9f;
            for (int i = 0; i < 8; i++)
            {
                var p = b.center + Vector3.Scale(b.extents, new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1));
                var s = c.WorldToScreenPoint(p); s.x *= w / (float)c.pixelWidth; s.y *= h / (float)c.pixelHeight;
                x0 = Mathf.Min(x0, s.x); y0 = Mathf.Min(y0, s.y); x1 = Mathf.Max(x1, s.x); y1 = Mathf.Max(y1, s.y);
            }
            float m = margin * Mathf.Max(x1 - x0, y1 - y0); return Clamp(new RectInt(Mathf.FloorToInt(x0 - m), Mathf.FloorToInt(y0 - m), Mathf.CeilToInt(x1 - x0 + 2 * m), Mathf.CeilToInt(y1 - y0 + 2 * m)), w, h);
        }
        // the mask and chest: a square from the hips' height to over the head
        static RectInt TexChest(Camera c, Animator an, int w, int h)
        {
            Vector3 S(HumanBodyBones bone) { var s = c.WorldToScreenPoint(an.GetBoneTransform(bone).position); s.x *= w / (float)c.pixelWidth; s.y *= h / (float)c.pixelHeight; return s; }
            var head = S(HumanBodyBones.Head); var chest = S(HumanBodyBones.Chest);
            float size = Mathf.Max(64f, (head.y - chest.y) * 2.2f); var mid = head * 0.6f + chest * 0.4f;
            return Clamp(new RectInt(Mathf.RoundToInt(mid.x - size / 2), Mathf.RoundToInt(mid.y - size / 2), Mathf.RoundToInt(size), Mathf.RoundToInt(size)), w, h);
        }
        static RectInt Clamp(RectInt r, int w, int h) { int x0 = Mathf.Clamp(r.xMin, 0, w - 1), y0 = Mathf.Clamp(r.yMin, 0, h - 1), x1 = Mathf.Clamp(r.xMax, x0 + 1, w), y1 = Mathf.Clamp(r.yMax, y0 + 1, h); return new RectInt(x0, y0, x1 - x0, y1 - y0); }
        static void SaveCrop(RenderTexture rt, RectInt r, string file)
        {
            var prev = RenderTexture.active; RenderTexture.active = rt;
            var t = new Texture2D(r.width, r.height, TextureFormat.RGB24, false); t.ReadPixels(new Rect(r.x, r.y, r.width, r.height), 0, 0); t.Apply();
            RenderTexture.active = prev; System.IO.File.WriteAllBytes(file, t.EncodeToPNG()); Object.DestroyImmediate(t);
        }

        // TEX-2 part 2: the density row on line F; the character stands beside each prop, the camera faces the pair from the side at
        // 3 m and 5 m (the game's fov), 1080p and 1440p; review light, plus one play-look shot at 5 m 1080p; modes (a) and (b)
        public const string DensOut = "../reports/playtest/2026-12-10_tex2/";
        static IEnumerator DensitySheets(Line F)
        {
            var v = V; var rig = R; var g = v.Ground; rig.SetBody(rig.DefaultIndex); rig.ApplyTexture(); yield return null;
            var row = rig.Density; if (!row || !row.Set) { Fail("TEX-2: no density set on the anim settings (GE/Anim/Make density set)"); yield break; }
            string raw = DensOut + "raw/";
            var dir = new Vector3(F.Dir.x, 0f, F.Dir.y); var right = Vector3.Cross(Vector3.up, dir); float h = YawOf(F.Dir);
            var a3 = W(g, F.A); row.Build(a3 + dir * 0.5f, dir, h); row.SetMode(1); yield return null; yield return null;
            var items = new StringBuilder("item\tsource\tpx_m_at_source\tp10\tp90\tmode\twant\thave\tshort\ttex\tpx_m\n");
            var shots = new StringBuilder("file\titem\tmode\tlook\tdist\tres\n");
            var cam = v.Camera.Cam; cam.fieldOfView = v.Settings.camera.fov; var an = rig.Body.Anim;
            for (int i = 0; i < row.Row.Count; i++)
            {
                var r = row.Row[i]; string key = $"{i}_{Safe(r.Item.name)}";
                // the character beside the prop, turned a little towards the camera
                var stand = r.Stand; var camSide = -right; // the camera stands on the line's left (the row's near side is the line itself)
                an.speed = 1f; v.Player.Place(stand, YawOf(new Vector2(camSide.x, camSide.z)) + 35f); yield return Stand(0.8f); an.speed = 0f;
                var bodyRs = rig.Body.GetComponentsInChildren<Renderer>(); var propRs = r.Go.GetComponentsInChildren<Renderer>();
                var both = new Bounds(stand + Vector3.up * 0.9f, new Vector3(0.6f, 1.8f, 0.6f)); both.Encapsulate(r.Box);
                foreach (int mode in new[] { 1, 2 })
                {
                    row.SetMode(mode); yield return null;
                    items.AppendLine($"{r.Item.name}\t{r.Item.SourcePx}\t{r.Item.pxAtSource:0}\t{r.Item.pxP10:0}\t{r.Item.pxP90:0}\t{(mode == 1 ? "a" : "b")}\t{r.Pick.Want}\t{r.Pick.Have}\t{(r.Pick.Short ? 1 : 0)}\t{r.Item.At(r.Pick.Have).width}\t{r.Px:0}");
                    foreach (bool review in new[] { true, false })
                    {
                        rig.SetReviewLight(review); for (int f = 0; f < 3; f++) yield return null;
                        foreach (float dist in new[] { 3f, 5f })
                        {
                            if (!review && dist != 5f) continue;
                            var look = both.center + Vector3.up * 0.1f; cam.transform.position = look + camSide * dist + Vector3.up * 0.6f; cam.transform.rotation = Quaternion.LookRotation(look - cam.transform.position);
                            foreach (var (W0, H0) in new[] { (1920, 1080), (2560, 1440) })
                            {
                                if (!review && W0 != 1920) continue;
                                var rt = RenderTexture.GetTemporary(W0, H0, 24); var old = cam.targetTexture; cam.targetTexture = rt; cam.Render();
                                var box = RendBox(cam, bodyRs.Concat(propRs), W0, H0, 0.08f);
                                string name = $"{key}_{(mode == 1 ? "a" : "b")}_{(review ? "review" : "play")}_{dist:0}m_{H0}p";
                                SaveCrop(rt, box, raw + name + ".png"); shots.AppendLine($"{name}\t{r.Item.name}\t{(mode == 1 ? "a" : "b")}\t{(review ? "review" : "play")}\t{dist:0}\t{H0}");
                                cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt);
                            }
                        }
                    }
                }
                Log($"TEX-2 {r.Item.name}: source {r.Item.SourcePx} px = {r.Item.pxAtSource:0} px/m | (a) {Pick(row, r, 1)} | (b) {Pick(row, r, 2)}");
            }
            System.IO.File.WriteAllText(DensOut + "items.tsv", items.ToString()); System.IO.File.WriteAllText(DensOut + "shots.tsv", shots.ToString());
            Log($"TEX-2 character: {row.Set.bodySize} px = {row.BodyPx:0} px/m in both modes (source {row.Set.bodySource} px = {row.Set.bodyPxAtSource:0} px/m); target {row.Set.target:0}; fov {cam.fieldOfView:0}");
            an.speed = 1f; row.SetMode(0); rig.SetReviewLight(true);
        }
        static string Pick(DensityRow row, DensityRow.Placed r, int mode) { row.SetMode(mode); return $"{r.Item.At(r.Pick.Have).width} px, {r.Px:0} px/m" + (r.Pick.Short ? $" (needs {r.Pick.Want}, source has {r.Pick.Have})" : ""); }
        static string Safe(string s) { var b = new StringBuilder(); foreach (char c in s) b.Append(char.IsLetterOrDigit(c) ? c : '_'); return b.ToString(); }
        static RectInt RendBox(Camera c, IEnumerable<Renderer> rs, int w, int h, float margin)
        {
            bool any = false; var b = new Bounds(); foreach (var r in rs) { if (!any) { b = r.bounds; any = true; } else b.Encapsulate(r.bounds); }
            float x0 = 1e9f, y0 = 1e9f, x1 = -1e9f, y1 = -1e9f;
            for (int i = 0; i < 8; i++)
            {
                var p = b.center + Vector3.Scale(b.extents, new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1));
                var s = c.WorldToScreenPoint(p); s.x *= w / (float)c.pixelWidth; s.y *= h / (float)c.pixelHeight;
                x0 = Mathf.Min(x0, s.x); y0 = Mathf.Min(y0, s.y); x1 = Mathf.Max(x1, s.x); y1 = Mathf.Max(y1, s.y);
            }
            float m = margin * Mathf.Max(x1 - x0, y1 - y0); return Clamp(new RectInt(Mathf.FloorToInt(x0 - m), Mathf.FloorToInt(y0 - m), Mathf.CeilToInt(x1 - x0 + 2 * m), Mathf.CeilToInt(y1 - y0 + 2 * m)), w, h);
        }

        static IEnumerator LookCheck(Line F)
        {
            var v = V; var rig = R; var g = v.Ground; float h0 = YawOf(F.Dir);
            for (int b = 0; b < rig.BodyCount; b++)
            {
                rig.SetBody(b); AllLayers(rig, true); yield return null; string name = rig.BodyName;
                v.Player.Place(W(g, F.A), h0); CamPreset(0f, 2.9f, 1.15f, 1.0f); yield return Stand(0.6f);
                var rends = rig.Body.GetComponentsInChildren<Renderer>();
                var mats = rends.Select(r => r.sharedMaterials).ToArray();
                var tex = mats.SelectMany(m => m).Where(m => m && m.HasProperty("_BaseMap")).Select(m => m.GetTexture("_BaseMap") as Texture2D).FirstOrDefault(t => t);
                string albedo = tex ? Albedo(tex) : "no base map";
                // the normals: share of vertices whose normal points away from the body's vertical axis
                float outShare = NormalsOut(rig.Body.GetComponentsInChildren<SkinnedMeshRenderer>());
                var white = new Material(mats.SelectMany(m => m).First(m => m).shader); if (white.HasProperty("_BaseColor")) white.SetColor("_BaseColor", Color.white); if (white.HasProperty("_Smoothness")) white.SetFloat("_Smoothness", 0.15f);
                var (asIs, mask) = BodyLuma(rends, null); float onWhite;
                // the sun where the look puts it, then from over the camera's shoulder (the review light's default now)
                rig.Settings.reviewSunFromCamera = false; yield return null; yield return null;
                (asIs, _) = BodyLuma(rends, null, mask); (onWhite, _) = BodyLuma(rends, white, mask);
                rig.Settings.reviewSunFromCamera = true; yield return null; yield return null;
                var (asIsFront, _) = BodyLuma(rends, null, mask); var (whiteFront, _) = BodyLuma(rends, white, mask);
                Object.DestroyImmediate(white);
                var shaders = string.Join(", ", mats.SelectMany(m => m).Where(m => m).Select(m => $"{m.name}:{m.shader.name} smooth {(m.HasProperty("_Smoothness") ? m.GetFloat("_Smoothness") : -1f):0.00} metal {(m.HasProperty("_Metallic") ? m.GetFloat("_Metallic") : -1f):0.00} normal map {(m.HasProperty("_BumpMap") && m.GetTexture("_BumpMap") ? "yes" : "no")}").Distinct());
                Log($"look | body {name} | {mask.Count} body pixels | screen brightness (0-1, after tonemapping), sun at the look's angle: as is {asIs:0.000}, same light on a white body {onWhite:0.000} -> the map keeps {(onWhite > 0f ? asIs / onWhite : 0f):0.00} of the light | sun over the camera's shoulder: as is {asIsFront:0.000}, white {whiteFront:0.000} | normals pointing out {outShare * 100f:0}% | map {albedo} | {shaders} | colour space {QualitySettings.activeColorSpace}");
            }
        }
        static (float, List<int>) BodyLuma(Renderer[] rends, Material over, List<int> mask = null)
        {
            var cam = V.Camera.Cam; AimCamera();
            Color32[] Shot()
            {
                var rt = RenderTexture.GetTemporary(640, 360, 24); var old = cam.targetTexture; cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
                var t = new Texture2D(640, 360, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, 640, 360), 0, 0); t.Apply();
                RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt); var px = t.GetPixels32(); Object.DestroyImmediate(t); return px;
            }
            if (mask == null)
            {   // the body's pixels: those that change when the body is hidden
                foreach (var r in rends) r.enabled = false; var bg = Shot(); foreach (var r in rends) r.enabled = true; var fg = Shot();
                mask = new List<int>(); for (int i = 0; i < fg.Length; i++) if (Mathf.Abs(fg[i].r - bg[i].r) + Mathf.Abs(fg[i].g - bg[i].g) + Mathf.Abs(fg[i].b - bg[i].b) > 12) mask.Add(i);
            }
            Material[][] keep = null;
            if (over) { keep = rends.Select(r => r.sharedMaterials).ToArray(); foreach (var r in rends) r.sharedMaterials = Enumerable.Repeat(over, r.sharedMaterials.Length).ToArray(); }
            var px2 = Shot();
            if (over) for (int i = 0; i < rends.Length; i++) rends[i].sharedMaterials = keep[i];
            double sum = 0; foreach (int i in mask) sum += (0.2126 * px2[i].r + 0.7152 * px2[i].g + 0.0722 * px2[i].b) / 255.0;
            return (mask.Count > 0 ? (float)(sum / mask.Count) : 0f, mask);
        }
        static string Albedo(Texture2D t)
        {
            var path = AssetDatabase.GetAssetPath(t); if (string.IsNullOrEmpty(path)) return t.name;
            var copy = new Texture2D(2, 2); copy.LoadImage(System.IO.File.ReadAllBytes(path)); var px = copy.GetPixels32(); Object.DestroyImmediate(copy);
            var lin = new List<float>(px.Length / 16 + 1); for (int i = 0; i < px.Length; i += 16) { var c = px[i]; lin.Add(0.2126f * Mathf.GammaToLinearSpace(c.r / 255f) + 0.7152f * Mathf.GammaToLinearSpace(c.g / 255f) + 0.0722f * Mathf.GammaToLinearSpace(c.b / 255f)); }
            lin.Sort(); var imp = (TextureImporter)AssetImporter.GetAtPath(path);
            return $"{t.name} {t.width}x{t.height} sRGB {(imp ? imp.sRGBTexture : false)}, linear albedo median {lin[lin.Count / 2]:0.000}, mean {lin.Average():0.000}, 90% {lin[(int)(lin.Count * 0.9f)]:0.000}";
        }
        static float NormalsOut(SkinnedMeshRenderer[] smrs)
        {
            int n = 0, outN = 0;
            foreach (var smr in smrs)
            {
                var m = smr.sharedMesh; if (!m || !m.isReadable) continue; var vs = m.vertices; var ns = m.normals; if (ns.Length != vs.Length) continue;
                var c = m.bounds.center; var up = Vector3.up; // the mesh's own up (bind space); the axis through the bounds centre
                // the long axis of the bounds is the body's height
                var e = m.bounds.extents; up = e.y >= e.x && e.y >= e.z ? Vector3.up : e.z >= e.x ? Vector3.forward : Vector3.right;
                for (int i = 0; i < vs.Length; i++) { var d = vs[i] - c; d -= Vector3.Project(d, up); if (d.sqrMagnitude < 1e-4f) continue; n++; if (Vector3.Dot(d, ns[i]) > 0f) outN++; }
            }
            return n > 0 ? (float)outN / n : 0f;
        }

        static string Hash(SurvivalValley v)
        {
            var g = v.Ground; unchecked
            {
                int h = 17; for (int j = 0; j < g.Nz; j += 7) for (int i = 0; i < g.Nx; i += 7) h = h * 31 + Mathf.RoundToInt(g.SurfaceAt(i, j) * 1000f) + (int)g.KindAt(i, j);
                return $"{h:X8}";
            }
        }
    }
}
