using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using GE.Survival.Core;
using GE.Survival.Loop.EditorTools;
using GE.Survival.Move;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.AnimMix.EditorTools
{
    // ANIM-1: the bench's scene maker (menu Survival/ANIM-1 bench) and its gate (-executeMethod ...MixPlayTools.Gate; batch WITH
    // graphics, no window: the keys go through the virtual keyboard, the stills are rendered from the game camera). The gate
    // measures the foot slide in 8 directions at walk, run, sprint and crouch, and saves the stills under reports/anim/anim1/.
    public static class MixPlayTools
    {
        public const string ScenePath = "Assets/_Survival/Anim/Mix/Scenes/Survival_AnimMix.unity";
        const string Out = "../reports/anim/anim1/";

        [MenuItem("Survival/ANIM-1 bench scene (make and open)")]
        public static void MakeOpen() { Make(); EditorSceneManager.OpenScene(ScenePath); }
        public static void MakeAndQuit() { int code = 0; try { Make(); } catch (System.Exception e) { Debug.LogException(e); code = 1; } EditorApplication.Exit(code); }

        public static void Make()
        {
            var vs = AssetDatabase.LoadAssetAtPath<ValleySettings>("Assets/_Survival/Settings/ValleySettings.asset");
            var ms = AssetDatabase.LoadAssetAtPath<MoveSettings>("Assets/_Survival/Move/Settings/MoveSettings.asset");
            var mx = AssetDatabase.LoadAssetAtPath<MixSettings>(MixImport.SettingsPath);
            if (!vs || !ms || !mx) throw new System.Exception($"ANIM1: settings missing: valley {vs}, move {ms}, mix {mx}");
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var host = new GameObject("AnimMix").AddComponent<MixPlayHost>(); host.EditorSet(vs, ms, mx);
            var rig = new GameObject("Move").AddComponent<MoveRig>(); rig.EditorSetHost(host, ms);
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(ScenePath)));
            EditorSceneManager.SaveScene(scene, ScenePath);
            Debug.Log("ANIM1 bench scene made: " + ScenePath);
        }

        // ---------------- the gate ----------------
        static bool running; static int errors; static string firstError = ""; static readonly Stack<IEnumerator> jobs = new();
        static readonly StringBuilder log = new(); static readonly List<string> fails = new(); static readonly List<string> over = new();
        static void Log(string s) { log.AppendLine(s); Debug.Log("ANIM1 " + s); }
        static void OnLog(string m, string st, LogType t) { if ((t == LogType.Error || t == LogType.Exception) && !m.StartsWith("ANIM1")) { errors++; if (firstError == "") firstError = m; } }

        public static void Gate()
        {
            running = true; errors = 0; firstError = ""; fails.Clear(); over.Clear(); log.Clear(); started = 0;
            Directory.CreateDirectory(Out);
            Application.logMessageReceived += OnLog;
            Make(); EditorSceneManager.OpenScene(ScenePath);
            jobs.Clear(); jobs.Push(Run());
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static double started;
        static void Step()
        {
            if (!running) return;
            if (started == 0) started = EditorApplication.timeSinceStartup;
            if (EditorApplication.timeSinceStartup - started > 900) { fails.Add("timeout"); Finish(); return; }
            if (!EditorApplication.isPlaying) return;
            GateInput.Tick();
            try
            {
                while (jobs.Count > 0)
                {
                    var j = jobs.Peek();
                    if (!j.MoveNext()) { jobs.Pop(); continue; }
                    if (j.Current is IEnumerator inner) { jobs.Push(inner); continue; }
                    break;
                }
            }
            catch (System.Exception e) { Debug.LogException(e); fails.Add("gate threw: " + e.Message); jobs.Clear(); }
            if (jobs.Count == 0) Finish();
        }
        static void Finish()
        {
            running = false; EditorApplication.update -= Step; GateInput.End(); CursorGate.Driven = false; Application.logMessageReceived -= OnLog;
            Log($"errors {errors}{(errors > 0 ? " first: " + firstError : "")}");
            Log(over.Count == 0 ? "foot slide: every walk and run row is within 10%" : "foot slide OVER 10%: " + string.Join("; ", over));
            Log(fails.Count == 0 ? "GATE PASSED" : "GATE FAILED: " + string.Join("; ", fails));
            File.WriteAllText(Out + "anim1_gate.txt", log.ToString());
            Time.captureFramerate = 0;
            EditorApplication.isPlaying = false;
            EditorApplication.delayCall += () => EditorApplication.Exit(fails.Count == 0 && errors == 0 ? 0 : 1);
        }
        static IEnumerator Seconds(float s) { float t = Time.time + s; while (Time.time < t) yield return null; }
        static IEnumerator Frames(int n) { for (int i = 0; i < n; i++) yield return null; }

        static MixPlayHost H; static MixBody M;
        static readonly Key[][] DirKeys = { new[] { Key.W }, new[] { Key.W, Key.D }, new[] { Key.D }, new[] { Key.S, Key.D }, new[] { Key.S }, new[] { Key.S, Key.A }, new[] { Key.A }, new[] { Key.W, Key.A } };

        static IEnumerator Run()
        {
            float t = Time.realtimeSinceStartup;
            while ((H = Object.FindAnyObjectByType<MixPlayHost>()) == null || H.Tune == null) { if (Time.realtimeSinceStartup - t > 120f) { fails.Add("host never hooked"); yield break; } yield return null; }
            M = H.Mix;
            yield return Seconds(1f);
            Time.captureFramerate = 60; CursorGate.Driven = true;
            GateInput.Begin(); yield return null; yield return GateInput.Click();
            var sp = H.MoveCopy.player;
            Log($"bench: {H.Tune.All.Count} sliders ({H.Tune.Said}); CAM-CLIP {(H.Camera.Clip != null ? "on" : "off")}; game speeds: walk {sp.walkSpeed * H.MoveCopy.climb.walkSpeedMul:0.00} m/s, run {sp.sprintSpeed * H.MoveCopy.climb.walkSpeedMul:0.00} m/s; playback limits x{H.MixCopy.minRate:0.00}..x{H.MixCopy.maxRate:0.00}");

            // ---- standing ----
            yield return Seconds(1.2f); yield return Shot("01_idle"); yield return Shot("01_idle_side", 1);
            yield return GateInput.Tap(Key.V); yield return Seconds(0.8f);
            yield return Shot("02_idle_aiming"); yield return Shot("02_idle_aiming_side", 1); yield return Shot("02_idle_aiming_front", 2);
            Log($"idle aiming: left wrist {M.LeftHandError * 100f:0.0} cm off its place on the fore-end (IK on), aim {M.AimW * 100f:0}%");
            Log(Fingers("idle aiming")); yield return Shot("02_hands_close", 3); yield return Shot("02_hands_below", 4);
            { float keep = H.MixCopy.handPose; H.MixCopy.handPose = 0f; yield return Seconds(0.3f); Log(Fingers("the clip's own fingers (finger poses 0)")); yield return Shot("02_hands_close_clip_only", 3); H.MixCopy.handPose = keep; yield return Seconds(0.3f); }
            yield return GateInput.Tap(Key.G); yield return Seconds(0.5f); Log(Fingers("no rifle")); yield return Shot("02_hands_no_rifle", 3); yield return GateInput.Tap(Key.G); yield return Seconds(0.5f);
            yield return Pitch(-32f); yield return Seconds(0.4f); yield return Shot("03_aim_up"); yield return Shot("03_aim_up_side", 1);
            Log($"aim up: camera pitch {H.Camera.Pitch:0} deg, rifle line {RifleUp():+0;-0;0} deg up, left wrist {M.LeftHandError * 100f:0.0} cm off");
            yield return Pitch(38f); yield return Seconds(0.4f); yield return Shot("04_aim_down"); yield return Shot("04_aim_down_side", 1);
            Log($"aim down: camera pitch {H.Camera.Pitch:0} deg, rifle line {RifleUp():+0;-0;0} deg up, left wrist {M.LeftHandError * 100f:0.0} cm off");
            yield return Pitch(12f); yield return GateInput.Tap(Key.V); yield return Seconds(0.4f);

            // ---- the foot slide table ----
            Log("foot slide (the planted foot's speed over the ground / the body's speed), 2.2 s each after 1.4 s to settle:");
            Log("  row                      speed  gait  playback  clips cover  slide m/s  slide %  (along the way)  planted frames");
            yield return Table("walk", false, false, new[] { "", "", "05_strafe_right_walk", "", "07_walk_backward", "", "", "" });
            yield return Table("run", true, false, new[] { "06_run_forward", "", "08_strafe_right_run", "", "", "", "09_strafe_left_run", "" });
            // the reference: the same clips at their own speed (playback 1, no blend): what the clips and the meter give at best
            float keepWalk = sp.walkSpeed, keepRun = sp.sprintSpeed;
            sp.walkSpeed = H.MixCopy.Natural(0f, 0f) / H.MoveCopy.climb.walkSpeedMul; yield return Table("REF walk clip's own speed", false, true, new string[8], 0);
            sp.walkSpeed = keepWalk; sp.sprintSpeed = H.MixCopy.Natural(1f, 0f) / H.MoveCopy.climb.walkSpeedMul; yield return Table("REF run clip's own speed", true, true, new string[8], 0);
            sp.sprintSpeed = keepRun;
            float keepSprint = sp.sprintSpeed; sp.sprintSpeed = 5.6f / H.MoveCopy.climb.walkSpeedMul; // the bench's slider would do this: no game speed reaches the sprint clips
            yield return Table("sprint (5.6 m/s set)", true, false, new[] { "10_sprint_forward", "", "", "", "", "", "", "" });
            sp.sprintSpeed = keepSprint;
            yield return GateInput.Tap(Key.C); yield return Seconds(0.6f);
            yield return Shot("11_crouch_idle"); yield return Shot("11_crouch_idle_side", 1);
            yield return Table("crouch", false, true, new[] { "12_crouch_walk", "", "13_crouch_strafe_right", "", "", "", "", "" });
            yield return GateInput.Tap(Key.V); yield return Seconds(0.6f); yield return Shot("14_crouch_aiming"); yield return GateInput.Tap(Key.V);
            yield return GateInput.Tap(Key.C); yield return Seconds(0.5f);

            // ---- aiming while walking: the upper-body layer ----
            yield return Home(); yield return GateInput.Tap(Key.V);
            GateInput.Hold(Key.W, true); yield return Seconds(1.6f); yield return Shot("15_walk_aiming"); yield return Shot("15_walk_aiming_side", 1);
            Log($"walk aiming: left wrist {M.LeftHandError * 100f:0.0} cm off, speed {M.Speed:0.00}");
            GateInput.Hold(Key.W, false); yield return GateInput.Tap(Key.V); yield return Seconds(0.5f);

            // ---- turn in place: the camera goes round, the feet stay till the turn step ----
            yield return Home(); int turns0 = M.Turns; float worstTwist = 0f;
            for (int i = 0; i < 150; i++) { GateInput.MoveDelta(new Vector2(1.0f / Mathf.Max(1e-4f, H.Camera.Settings.mouseSens), 0f)); worstTwist = Mathf.Max(worstTwist, Mathf.Abs(M.Twist)); if (i == 70) yield return Shot("16_turn_in_place"); yield return null; }
            yield return Seconds(1.2f);
            Log($"turn in place: camera turned 150 deg in 2.5 s: {M.Turns - turns0} turn steps, most twist {worstTwist:0} deg, left over {M.Twist:+0.0;-0.0;0} deg, state {M.State}");
            if (M.Turns == turns0) fails.Add("no turn step");

            // ---- the air: the bench's hop, then a real 2 m fall off the deck ----
            yield return Home(); yield return GateInput.Tap(Key.J);
            yield return Seconds(H.MixCopy.hopS * 0.5f - 0.1f); yield return Shot("17_jump", 1); yield return Shot("17_jump_game");
            Log($"hop: lift {M.Lift:0.00} m at the still, state {M.State}");
            yield return Seconds(H.MixCopy.hopS * 0.5f + 0.02f); yield return Shot("18_land", 1); Log($"hop landed: state {M.State}");
            yield return Seconds(1f);
            // up the stair (0.2 m steps, no foot IK yet: the feet do not find the step), over the deck, off its far edge: 2 m down
            H.GoTo(MixPlayHost.StairAt + new Vector3(0f, 0f, -2f), 0f); yield return Seconds(0.4f);
            GateInput.Hold(Key.W, true); yield return Seconds(2.2f); yield return Shot("21_stairs", 1);
            Log($"stairs: at {H.Player.transform.position.y:0.00} m after 2.2 s, speed {M.Speed:0.00}");
            float tf = Time.time, top = 0f; bool fell = false;
            while (Time.time - tf < 8f) { float y = H.Player.transform.position.y; top = Mathf.Max(top, y); if (M.Falling && !fell && y < top - 0.7f) { fell = true; yield return Shot("19_fall", 1); yield return Shot("19_fall_game"); } if (fell && !M.Falling) break; yield return null; }
            GateInput.Hold(Key.W, false); yield return Frames(5); yield return Shot("20_fall_landed", 1);
            Log($"fall off the deck: from {top:0.00} m, fall {(fell ? "seen (Fall state)" : "NOT seen")}, landed at {H.Player.transform.position.y:0.00} m, state {M.State}");
            if (!fell) fails.Add("the fall state never showed");
            yield return Seconds(1f);
            H.GoTo(MixPlayHost.RampStart(1), 0f); yield return Seconds(0.4f);
            GateInput.Hold(Key.W, true); yield return Seconds(2.6f); yield return Shot("22_slope_20deg", 1);
            Log($"20 deg ramp: at {H.Player.transform.position.y:0.00} m after 2.6 s, speed {M.Speed:0.00}, playback x{M.Rate:0.00}");
            GateInput.Hold(Key.W, false); yield return Seconds(0.3f);

            // ---- the game's climb still works with this body (it tips the body, no climb clip: not in scope) ----
            H.GoTo(MixPlayHost.LedgeAt + new Vector3(-4f, 0f, -1.2f), 0f); yield return Seconds(0.5f);
            GateInput.Hold(Key.W, true); yield return Seconds(0.8f);
            yield return GateInput.Tap(Key.Space); yield return Seconds(0.25f); yield return Shot("24_climb", 1); GateInput.Hold(Key.W, false); yield return Seconds(2f);
            Log($"climb (Space at the 1.0 m ledge): now at {H.Player.transform.position.y:0.00} m, climbs {(MoveAct.I ? MoveAct.I.Climbs : -1)}, note '{(MoveAct.I ? MoveAct.I.LedgeNote : "")}'");

            // ---- deaths ----
            yield return Home();
            for (int k = 0; k < 6; k++)
            {
                yield return GateInput.Tap(Key.K); yield return Seconds(2.4f);
                if (k == 0 || k == 1 || k == 3) yield return Shot($"23_death_{k}", 1);
                Log($"death {k}: state {M.State}, walker held {(H.Player.HeldSpeedShare < 0.01f ? "yes" : "NO")}");
                yield return GateInput.Tap(Key.K); yield return Seconds(0.8f);
            }
            Log($"up again: state {M.State}, dead {M.Dead}");

            // ---- the panel ----
            yield return GateInput.Tap(Key.Backquote);
            Log($"panel open {H.Tune.Open}, input {(H.Input.enabled ? "on" : "off")}");
            if (!H.Tune.Open) fails.Add("backquote did not open the panel");
            yield return GateInput.Tap(Key.Backquote); yield return GateInput.Click();
        }

        static IEnumerator Home() { GateInput.Hold(Key.LeftShift, false); yield return GateInput.Tap(Key.Home); yield return Seconds(0.35f); }
        // the fingers as they are posed now: each joint's angle off the body's bind pose, and how deep the left fingertip is in the fore-end
        static string Fingers(string label)
        {
            var an = M.Anim; var bind = H.MixCopy.body.GetComponentsInChildren<Transform>(true).ToDictionary(t => t.name, t => t.localRotation);
            string Chain(HumanBodyBones a, HumanBodyBones b, HumanBodyBones c) => string.Join("/", new[] { a, b, c }.Select(h => { var t = an.GetBoneTransform(h); return t && bind.TryGetValue(t.name, out var q) ? Quaternion.Angle(q, t.localRotation).ToString("0") : "-"; }));
            string s = $"fingers ({label}; grip L {M.GripL:0.0} R {M.GripR:0.0}, hand layers {(M.HandLayers ? "on" : "MISSING")}), degrees off the bind pose: right index {Chain(HumanBodyBones.RightIndexProximal, HumanBodyBones.RightIndexIntermediate, HumanBodyBones.RightIndexDistal)}, right thumb {Chain(HumanBodyBones.RightThumbProximal, HumanBodyBones.RightThumbIntermediate, HumanBodyBones.RightThumbDistal)}, left index {Chain(HumanBodyBones.LeftIndexProximal, HumanBodyBones.LeftIndexIntermediate, HumanBodyBones.LeftIndexDistal)}, left thumb {Chain(HumanBodyBones.LeftThumbProximal, HumanBodyBones.LeftThumbIntermediate, HumanBodyBones.LeftThumbDistal)}";
            // the finger bones' centre lines against the rifle's boxes: a joint inside a box is a finger through the rifle
            string Sink(bool left)
            {
                if (!M.Rifle || !M.Rifle.gameObject.activeSelf) return "no rifle";
                var b3 = an.GetBoneTransform(left ? HumanBodyBones.LeftIndexDistal : HumanBodyBones.RightIndexDistal);
                var pts = new List<Vector3> { an.GetBoneTransform(left ? HumanBodyBones.LeftIndexProximal : HumanBodyBones.RightIndexProximal).position, an.GetBoneTransform(left ? HumanBodyBones.LeftIndexIntermediate : HumanBodyBones.RightIndexIntermediate).position, b3.position };
                if (b3.childCount > 0) pts.Add(b3.GetChild(0).position);
                float worst = 0f; string where = ""; int at = 0;
                for (int i = 0; i < pts.Count; i++) foreach (Transform box in M.Rifle)
                {
                    var p = box.InverseTransformPoint(pts[i]); var sc = box.lossyScale;
                    float inside = Mathf.Min((0.5f - Mathf.Abs(p.x)) * sc.x, Mathf.Min((0.5f - Mathf.Abs(p.y)) * sc.y, (0.5f - Mathf.Abs(p.z)) * sc.z));
                    if (inside > worst) { worst = inside; where = box.name; at = i + 1; }
                }
                var tip = M.Rifle.InverseTransformPoint(pts[pts.Count - 1]);
                return (worst > 0f ? $"joint {at} is {worst * 1000f:0} mm inside the {where}" : "no joint inside a box") + $", tip at x {tip.x * 100f:+0.0;-0.0} y {tip.y * 100f:+0.0;-0.0} z {tip.z * 100f:+0.0;-0.0} cm in the rifle's frame";
            }
            return s + $"; left fingers: {Sink(true)}; right fingers: {Sink(false)}";
        }
        static float RifleUp() => M.Rifle ? Mathf.Asin(Mathf.Clamp(M.Rifle.forward.y, -1f, 1f)) * Mathf.Rad2Deg : 0f;
        static Vector3 Flat(Vector3 v) { v.y = 0f; return v; }

        static IEnumerator Pitch(float want)
        {
            float sens = Mathf.Max(1e-4f, H.Camera.Settings.mouseSens);
            for (int i = 0; i < 120; i++)
            {
                float ep = want - H.Camera.Pitch; if (Mathf.Abs(ep) < 0.7f) yield break;
                GateInput.MoveDelta(new Vector2(0f, -Mathf.Clamp(ep * 0.6f, -15f, 15f) / sens)); yield return null;
            }
        }

        static IEnumerator Table(string label, bool shift, bool crouch, string[] stills, int only = -1)
        {
            for (int d = 0; d < 8; d++)
            {
                if (only >= 0 && d != only) continue;
                if (label.StartsWith("sprint") && d > 1 && d < 7) continue; // the game runs only forward of the body
                yield return Home();
                if (shift) GateInput.Hold(Key.LeftShift, true);
                foreach (var k in DirKeys[d]) GateInput.Hold(k, true);
                yield return Seconds(1.4f);
                M.Meter.Reset(); var p0 = H.Player.transform.position; float t0 = Time.time; float rate = 0f, gait = 0f, nat = 0f; int n = 0;
                float tEnd = Time.time + 2.2f; bool shot = false;
                while (Time.time < tEnd)
                {
                    rate += M.Rate; gait += M.Gait; nat += M.Natural; n++;
                    if (!shot && Time.time > tEnd - 1.1f && !string.IsNullOrEmpty(stills[d])) { shot = true; yield return Shot(stills[d]); yield return Shot(stills[d] + "_side", 1); }
                    yield return null;
                }
                float speed = Vector3.Distance(Flat(p0), Flat(H.Player.transform.position)) / Mathf.Max(0.01f, Time.time - t0);
                float slide = M.Meter.MeanSlide, pct = slide / Mathf.Max(0.05f, speed) * 100f, fwd = M.Meter.MeanSlideForward;
                Log($"  {label + " " + MixSettings.Dirs[d],-36} {speed:0.00}   {gait / n:0.00}  x{rate / n:0.00}     {nat / n:0.00}        {slide:0.00}       {pct:0}%    ({fwd:+0.00;-0.00})        {M.Meter.ContactFrames}");
                if (!crouch && !label.StartsWith("sprint") && pct > 10f) over.Add($"{label} {MixSettings.Dirs[d]} {pct:0}%");
                foreach (var k in DirKeys[d]) GateInput.Hold(k, false);
                GateInput.Hold(Key.LeftShift, false);
                yield return Seconds(0.5f);
            }
        }

        // a still: view 0 the game camera as it stands; 1 from the body's right side; 2 from its front
        static IEnumerator Shot(string name, int view = 0)
        {
            yield return null;
            const int W = 1280, Ht = 720;
            var src = H.Camera.Cam; GameObject temp = null; Camera cam = src;
            if (view != 0)
            {
                temp = new GameObject("Still cam"); cam = temp.AddComponent<Camera>(); cam.CopyFrom(src); cam.fieldOfView = 40f;
                var body = M.transform; var at = body.position + Vector3.up * 1.0f;
                var dir = view == 1 ? body.right : body.forward;
                temp.transform.position = at + dir * 3.6f + Vector3.up * 0.25f; temp.transform.LookAt(at);
                if (view >= 3) // the hands, close: 3 from the front left and above, 4 from below
                {
                    var hl = M.Anim.GetBoneTransform(HumanBodyBones.LeftHand).position; var hr = M.Anim.GetBoneTransform(HumanBodyBones.RightHand).position; at = (hl + hr) * 0.5f;
                    cam.fieldOfView = 30f; cam.nearClipPlane = 0.05f;
                    temp.transform.position = at + (view == 3 ? body.forward * 0.55f - body.right * 0.75f + Vector3.up * 0.25f : body.forward * 0.25f - body.right * 0.45f - Vector3.up * 0.7f); temp.transform.LookAt(at);
                }
            }
            var rt = RenderTexture.GetTemporary(W, Ht, 24); var keep = cam.targetTexture; cam.targetTexture = rt; cam.Render(); cam.targetTexture = keep;
            var prev = RenderTexture.active; RenderTexture.active = rt;
            var tex = new Texture2D(W, Ht, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, W, Ht), 0, 0); tex.Apply();
            RenderTexture.active = prev; RenderTexture.ReleaseTemporary(rt); if (temp) Object.Destroy(temp);
            File.WriteAllBytes(Out + $"anim1_{name}.png", tex.EncodeToPNG()); Object.Destroy(tex);
        }
    }
}
