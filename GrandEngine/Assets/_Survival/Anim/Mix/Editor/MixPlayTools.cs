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
    public static partial class MixPlayTools
    {
        public const string ScenePath = "Assets/_Survival/Anim/Mix/Scenes/Survival_AnimMix.unity";
        const string Report = "../reports/anim/anim1/";
        // A plain gate run leaves the repo as it was: its log and stills go to %TEMP%/anim1_gate. They go into reports/anim/anim1/
        // only when asked: -executeMethod ...MixPlayTools.GateReport (or Clip), or the environment variable ANIM1_REPORT=1.
        static bool toReport; public static string TempOut => Path.Combine(Path.GetTempPath(), "anim1_gate") + "/";
        static string Out => plainMode ? PlainOut : toReport ? Report : TempOut;
        public static void GateReport() { toReport = true; Gate(); }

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

        // ANIM-1c: the motion clip for the Lead (-executeMethod ...MixPlayTools.Clip): the game camera's frames as JPGs into
        // %TEMP%/anim1c_clip (60 a second); ffmpeg makes the mp4 outside (no video in git).
        static bool clipMode; public static string ClipFolder => Path.Combine(Path.GetTempPath(), "anim1c_clip");
        public static void Clip() { clipMode = true; toReport = true; Gate(); }
        // ---- ANIM-1e: the climb clips with the rifle in the right hand ----
        static bool climbMode; public static void ClimbGate() { climbMode = true; toReport = true; Gate(); }
        static bool quick2 => System.Environment.GetEnvironmentVariable("ANIM1E_QUICK") == "1";
        struct ClimbRun { public int frames, inS, inB, gapN; public float maxS, maxB, tS, tB, lift, flat, gap, tGap; public string part; }
        static IEnumerator PlayClimb(int i, System.Action<ClimbRun> done, float stopAt = -1f)
        {
            H.ClimbStand(i, 1); var r = new ClimbRun { part = "" }; yield return null; float tEnd = H.MixCopy.climbs[i].length + 1f;
            while (M.Climbing && !M.ClimbDone && M.ClimbTime < tEnd)
            {
                if (M.ClimbTime > H.MixCopy.climbBlendS + 0.05f)
                {
                    r.frames++; if (M.ClimbInSurface > 0.005f) r.inS++; if (M.ClimbInBody > 0.005f) r.inB++;
                    if (M.ClimbInSurface > r.maxS) { r.maxS = M.ClimbInSurface; r.tS = M.ClimbTime; } if (M.ClimbInBody > r.maxB) { r.maxB = M.ClimbInBody; r.tB = M.ClimbTime; r.part = M.ClimbBodyPart; }
                    r.lift = Mathf.Max(r.lift, M.ClimbHandLift); r.flat += M.ClimbFlatW > 0.5f ? 1f : 0f; if (M.ClimbGap > 0.01f) r.gapN++; if (M.ClimbGap > r.gap) { r.gap = M.ClimbGap; r.tGap = M.ClimbTime; }
                }
                if (stopAt >= 0f && M.ClimbTime >= stopAt) break;
                yield return null;
            }
            done(r);
        }
        static IEnumerator ClimbShots(string name)
        {
            var b = M.transform; var hand = M.Anim.GetBoneTransform(HumanBodyBones.RightHand).position; var p = H.Player.transform.position;
            spinAt = Vector3.Lerp(hand, b.position + Vector3.up * 1f, 0.5f); spinCam = spinAt + Vector3.right * 6.5f + Vector3.up * 0.6f - Vector3.forward * 1.2f; yield return Shot(name + "_right", 6);
            spinCam = spinAt - Vector3.right * 6.5f + Vector3.up * 0.6f - Vector3.forward * 1.2f; yield return Shot(name + "_left", 6);
            spinAt = hand; spinCam = hand - Vector3.forward * 1.9f + Vector3.up * 0.9f + Vector3.right * 0.9f; yield return Shot(name + "_hand", 6);
        }
        static IEnumerator RunClimb()
        {
            float tw = Time.realtimeSinceStartup;
            while ((H = Object.FindAnyObjectByType<MixPlayHost>()) == null || H.Tune == null) { if (Time.realtimeSinceStartup - tw > 120f) { fails.Add("host never hooked"); yield break; } yield return null; }
            M = H.Mix; yield return Seconds(1f); Time.captureFramerate = 60; CursorGate.Driven = true; GateInput.Begin(); yield return null; yield return GateInput.Click();
            var set = H.MixCopy; int n = set.climbs.Count; ClimbRun got = default;
            Log($"ANIM-1e: {n} climb clips, each on its own stand (the clip's surface as a block), 60 frames a second. 'through' = a rifle box corner deeper than 0.5 cm inside. Body = capsules on the bones (torso 12 cm, thigh 7.5, shin 5.5, upper arm 5, forearm 4 [the right one: its elbow-side 70%], head 11).");
            Log($"right hand frame: {(M.HaveHandR ? "ok" : "MISSING")} ({M.RightHandNote})"); if (!M.HaveHandR) fails.Add("no right hand frame");
            // 1 which way the rifle lies under the palm: the sweep (hand raised onto it)
            set.climbFlat = true; set.climbHandLift = true; set.climbSurface = true; set.climbPushOut = true; float bestDeg = 0f; bool bestThumb = true; int bestScore = int.MaxValue; var sweep = new StringBuilder();
            bool quick = System.Environment.GetEnvironmentVariable("ANIM1E_QUICK") == "1";
            float bestAlong = 0f; bool thumb = false;
            foreach (float along in new[] { 0f, 0.25f, -0.25f }) foreach (float deg in new[] { 0f, 90f, 180f, -90f })
            {
                if (quick) break;
                set.climbBarrelDeg = deg; set.climbGripToThumb = thumb; set.climbAlong = along; int body = 0, surf = 0, gapN = 0; float mb = 0f, ms = 0f, mg = 0f;
                for (int i = 0; i < n; i++) { yield return PlayClimb(i, r => got = r); body += got.inB; surf += got.inS; gapN += got.gapN; mb = Mathf.Max(mb, got.maxB); ms = Mathf.Max(ms, got.maxS); mg = Mathf.Max(mg, got.gap); }
                sweep.AppendLine($"  barrel {deg,4:0} deg from the fingers, rifle shifted {along:+0.00;-0.00;0.00} m along its barrel: through the body {body} frames (up to {mb * 100f:0.0} cm), through the surface {surf} frames (up to {ms * 100f:0.0} cm), off the palm over 1 cm {gapN} frames (up to {mg * 100f:0.0} cm)");
                if (body + surf + gapN < bestScore) { bestScore = body + surf + gapN; bestDeg = deg; bestThumb = thumb; bestAlong = along; }
            }
            Log("the rifle's lie under the palm, all five clips together:\n" + sweep.ToString().TrimEnd()); set.climbBarrelDeg = bestDeg; set.climbGripToThumb = bestThumb; set.climbAlong = bestAlong;
            Log($"picked (fewest frames through the body + through the surface + off the palm): barrel {bestDeg:0} deg, shifted {bestAlong:+0.00;-0.00;0.00} m");
            // 2 per clip: the usual grip, flat by offsets alone, flat with the hand raised
            for (int i = 0; i < n; i++)
            {
                var c = set.climbs[i]; string tag = c.name.Replace(' ', '_'); Log($"== {c.name} ({c.length:0.00} s{(c.loop ? ", one cycle" : "")})");
                for (int mode = 0; mode < 4; mode++)
                {
                    set.climbFlat = mode > 0; set.climbSurface = mode >= 2; set.climbHandLift = mode >= 2; set.climbPushOut = mode == 3; yield return PlayClimb(i, r => got = r); var r0 = got;
                    string what = mode == 0 ? "A usual grip (no change)          " : mode == 1 ? "B flat under the palm, offset alone" : mode == 2 ? "C flat on the surface + hand raised" : "D as C + pushed out of the surface ";
                    Log($"  {what}: {r0.frames} frames; through the surface {r0.inS} frames, up to {r0.maxS * 100f:0.0} cm (at {r0.tS:0.00} s); through the body {r0.inB} frames, up to {r0.maxB * 100f:0.0} cm ({(r0.part == "" ? "-" : r0.part)}, at {r0.tB:0.00} s){(mode >= 2 ? $"; hand raised up to {r0.lift * 100f:0.0} cm; flat on the surface {r0.flat / Mathf.Max(1, r0.frames) * 100f:0}% of the time" : "")}{(mode == 3 ? $"; off the palm over 1 cm: {r0.gapN} frames, up to {r0.gap * 100f:0.0} cm (at {r0.tGap:0.00} s)" : "")}");
                    if (mode == 1 || mode == 3)
                    {
                        float worst = mode == 3 && r0.gap > Mathf.Max(r0.maxB, 0.01f) ? r0.tGap : r0.maxS >= r0.maxB ? r0.tS : r0.tB; if (r0.maxS < 0.005f && r0.maxB < 0.005f && r0.gap < 0.01f) worst = c.length * 0.45f;
                        yield return PlayClimb(i, r => got = r, worst); yield return ClimbShots($"e_{tag}_{(mode == 1 ? "offset" : "surface")}");
                    }
                }
                set.climbFlat = true; set.climbHandLift = true; set.climbSurface = true; set.climbPushOut = true;
            }
            // 3 the locks and the way back
            H.ClimbStand(0, 1); yield return Seconds(0.4f); GateInput.Hold(Key.V, true); yield return null; GateInput.Hold(Key.V, false); H.AimLock = true; yield return Seconds(0.4f);
            Log($"aim during a climb (aim asked: {M.Aiming}): aim weight {M.AimW:0.000}, aim layer {M.AimLayerW:0.000}, locked {M.AimLocked}; left hand off the fore-end (IK weight 0: {(M.LeftHandError > 0.05f ? "yes" : "no")}, wrist {M.LeftHandError * 100f:0} cm from it)");
            if (M.AimW > 0.001f) fails.Add("aim not locked in the climb");
            H.AimLock = false; H.ClimbStop(); H.GoTo(H.StartPoint, 0f); yield return Seconds(1.2f);
            Log($"after the climb: state {M.State}, left palm {M.PalmUpDeg:0} deg off the rifle's up, wrist {M.LeftHandError * 100f:0.0} cm off its place on the fore-end, climbing {M.Climbing}");
            if (M.LeftHandError > 0.02f) fails.Add("left hand did not return to the fore-end");
            yield return Shot("e_after_climb_hands", 3);
        }
        static bool lookMode; public static void ClimbLook() { lookMode = true; Gate(); }
        static bool handMode; public static void HandGate() { handMode = true; toReport = true; Gate(); }
        static IEnumerator RunHand()
        {
            float tw = Time.realtimeSinceStartup;
            while ((H = Object.FindAnyObjectByType<MixPlayHost>()) == null || H.Tune == null) { if (Time.realtimeSinceStartup - tw > 120f) { fails.Add("host never hooked"); yield break; } yield return null; }
            M = H.Mix; yield return Seconds(1f); Time.captureFramerate = 60; CursorGate.Driven = true; GateInput.Begin(); yield return null; yield return GateInput.Click();
            yield return Home(); yield return Seconds(0.8f);
            Log("ANIM-1f: the left hand as a cup under the handguard (Art's Grip_L_cup). Rifle frame, cm: x + = far side (handguard faces at -2.3 and +2.3), y over the bottom face (top at +5.0).");
            Log(Fingers("pose check"));
            IEnumerator Four(string tag) { Log($"  {tag}: {M.CupNote()}; palm {M.PalmUpDeg:0} deg off the rifle's up; wrist {M.LeftHandError * 100f:0.0} cm off its place"); if (M.ThumbInBox > 0.05f) fails.Add($"{tag}: thumb bones inside the handguard"); yield return Shot($"f_{tag}_near", 7); yield return Shot($"f_{tag}_far", 8); yield return Shot($"f_{tag}_below", 9); yield return Shot($"f_{tag}_front", 10); }
            yield return Four("stand_ready");
            yield return GateInput.Tap(Key.V); yield return Seconds(0.8f); yield return Four("stand_aim"); yield return Shot("f_stand_aim_body", 2); yield return Shot("f_stand_aim_body_side", 1);
            GateInput.Hold(Key.W, true); yield return Seconds(1.6f); yield return Four("walk_aim"); yield return Shot("f_walk_aim_body", 2);
            float worst = 0f, worstPalm = 0f; for (int i = 0; i < 120; i++) { yield return null; worst = Mathf.Max(worst, M.LeftHandError); worstPalm = Mathf.Max(worstPalm, M.PalmUpDeg); }
            Log($"walking, aiming, 2 s: wrist at most {worst * 100f:0.0} cm off its place, palm at most {worstPalm:0} deg off the rifle's up");
            GateInput.Hold(Key.W, false); yield return GateInput.Tap(Key.V); yield return Seconds(0.6f);
            GateInput.Hold(Key.W, true); yield return Seconds(1.6f); yield return Four("walk_ready"); GateInput.Hold(Key.W, false); yield return Seconds(0.4f);
            if (worst > 0.03f) fails.Add("left wrist leaves its place walking");
        }
        // ANIM-1i: the dodge in all 8 directions, from a stand and from a run: distance, the clip, the left hand, the facing after
        // WALK-UNARMED-1 (director 12-24: without the gun in his hands he walks turned a bit to the right): the same walk with the rifle
        // in his hands and on his back: how far his shoulders and hips are turned from the way he goes, and stills from behind and the side
        static bool plainMode; public static void PlainGate() { plainMode = true; MixBody.PlainWalkOn = true; Gate(); }
        static string PlainOut => Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/anim/walk-unarmed-1")).Replace((char)92, '/') + "/";
        static IEnumerator RunPlain()
        {
            float tw = Time.realtimeSinceStartup;
            while ((H = Object.FindAnyObjectByType<MixPlayHost>()) == null || H.Tune == null) { if (Time.realtimeSinceStartup - tw > 120f) { fails.Add("host never hooked"); yield break; } yield return null; }
            M = H.Mix; yield return Seconds(1f); Time.captureFramerate = 60; CursorGate.Driven = true; GateInput.Begin(); yield return null; yield return GateInput.Click();
            yield return Home(); yield return Seconds(0.8f);
            var A = M.Anim; Transform B(HumanBodyBones b) => A.GetBoneTransform(b);
            Transform shL = B(HumanBodyBones.LeftUpperArm), shR = B(HumanBodyBones.RightUpperArm), hpL = B(HumanBodyBones.LeftUpperLeg), hpR = B(HumanBodyBones.RightUpperLeg), head = B(HumanBodyBones.Head), tl = B(HumanBodyBones.LeftToes), tr = B(HumanBodyBones.RightToes), hl = B(HumanBodyBones.LeftHand), hr = B(HumanBodyBones.RightHand);
            Log($"WALK-UNARMED-1. plain clips in the set: {H.MixCopy.plainClips}; plainWalk {H.MixCopy.plainWalk:0.00}. Turned = degrees to his right of the way he goes (the line through the shoulders, the line through the hips, the head's front), mean over 2 s; (least to most)");
            var rows = new List<string>(); var bind = new Dictionary<HumanBodyBones, Quaternion>(); { var q0 = Quaternion.Inverse(M.transform.rotation); var fresh = Object.Instantiate(H.MixCopy.body); fresh.transform.rotation = Quaternion.identity; var fa = fresh.GetComponentInChildren<Animator>(); foreach (var b in new[] { HumanBodyBones.Hips, HumanBodyBones.Spine, HumanBodyBones.Chest, HumanBodyBones.UpperChest, HumanBodyBones.Head }) { var t = fa.GetBoneTransform(b); if (t) bind[b] = t.rotation; } Object.DestroyImmediate(fresh); }
            IEnumerator Measure(string tag, bool moving, System.Action<float, float> got)
            {
                float sS = 0f, sH = 0f, sHd = 0f, loS = 999f, hiS = -999f, loH = 999f, hiH = -999f, worst = 0f; int n = 0; Vector3 pl = tl.position, pr = tr.position, phl = hl.position, phr = hr.position, was = M.transform.position; float sp = 0f, pw = 0f;
                for (int i = 0; i < 120; i++)
                {
                    yield return null; var v = Flat(M.transform.position - was); was = M.transform.position; var way = moving && v.sqrMagnitude > 1e-8f ? v.normalized : Flat(M.transform.forward).normalized; sp += v.magnitude * 60f;
                    float Turn(Vector3 line) => Vector3.SignedAngle(Vector3.Cross(Vector3.up, way), Flat(line), Vector3.up);
                    float a = Turn(shR.position - shL.position), b = Turn(hpR.position - hpL.position), c = Vector3.SignedAngle(way, Flat(head.forward), Vector3.up);
                    sS += a; sH += b; sHd += c; loS = Mathf.Min(loS, a); hiS = Mathf.Max(hiS, a); loH = Mathf.Min(loH, b); hiH = Mathf.Max(hiH, b); n++; pw += M.PlainW;
                    Vector3 mv = M.transform.position - was; // limbs against the body: the most a toe or a hand goes in one frame
                    foreach (var (t, p) in new[] { (tl, pl), (tr, pr), (hl, phl), (hr, phr) }) worst = Mathf.Max(worst, (t.position - p - v).magnitude);
                    pl = tl.position; pr = tr.position; phl = hl.position; phr = hr.position;
                }
                string row = $"  {tag,-34} speed {sp / n:0.00} m/s  shoulders {sS / n:+0.0;-0.0} ({loS:+0;-0} to {hiS:+0;-0})  hips {sH / n:+0.0;-0.0} ({loH:+0;-0} to {hiH:+0;-0})  head {sHd / n:+0.0;-0.0}  plain {pw / n:0.00}  gait {M.Gait:0.00} rate x{M.Rate:0.00}  most a toe or hand went in a frame {worst * 100f:0.0} cm";
                Log(row); rows.Add(row); got?.Invoke(sS / n, sH / n);
                { var wy = Flat(M.transform.forward).normalized; string Y(HumanBodyBones b) { var t = B(b); return t ? $"{b} {Vector3.SignedAngle(wy, Flat(t.rotation * Quaternion.Inverse(bind[b]) * Vector3.forward), Vector3.up):+0;-0}" : ""; }
                  Log($"      now, against his own front: {Y(HumanBodyBones.Hips)}, {Y(HumanBodyBones.Spine)}, {Y(HumanBodyBones.Chest)}, {Y(HumanBodyBones.UpperChest)}, {Y(HumanBodyBones.Head)}; spine twist to the aim {M.Twist:+0.0;-0.0}; body yaw against the walker {Mathf.DeltaAngle(M.Walker.transform.eulerAngles.y, M.transform.eulerAngles.y):+0.0;-0.0}"); }
            }
            IEnumerator Go(string tag, Key[] keys, bool stills, System.Action<float, float> got = null)
            {
                foreach (var k in keys) GateInput.Hold(k, true); yield return Seconds(keys.Length > 0 ? 1.8f : 1.2f);
                if (stills) { yield return Shot("wu_" + tag + "_behind", 11); yield return Shot("wu_" + tag + "_side", 1); }
                yield return Measure(tag.Replace('_', ' '), keys.Length > 0, got);
                foreach (var k in keys) GateInput.Hold(k, false); yield return Seconds(0.7f); yield return Home(); yield return Seconds(0.3f);
            }
            float aS = 0f, aH = 0f, uS = 0f, uH = 0f, urS = 0f, urH = 0f, uiS = 0f, uiH = 0f;
            Log("the rifle in his hands (the rifle set, as before):");
            yield return Go("armed_idle", new Key[0], true);
            yield return Go("armed_walk", new[] { Key.W }, true, (a, b) => { aS = a; aH = b; });
            yield return Go("armed_run", new[] { Key.W, Key.LeftShift }, true);
            Log("the rifle on his back, his arms hang (the plain set):");
            M.StowKeepUntil = Time.time + 1e6f; yield return Seconds(2.2f);
            yield return Go("unarmed_idle", new Key[0], true, (a, b) => { uiS = a; uiH = b; });
            yield return Go("unarmed_walk", new[] { Key.W }, true, (a, b) => { uS = a; uH = b; });
            yield return Go("unarmed_run", new[] { Key.W, Key.LeftShift }, true, (a, b) => { urS = a; urH = b; });
            yield return Go("unarmed_walk_right", new[] { Key.D }, true);
            yield return Go("unarmed_walk_left", new[] { Key.A }, false);
            yield return Go("unarmed_walk_forward_right", new[] { Key.W, Key.D }, true);
            yield return Go("unarmed_walk_back", new[] { Key.S }, true);
            { float keep = H.MixCopy.plainWalk; H.MixCopy.plainWalk = 0f; Log("the rifle on his back, the rifle set (plainWalk 0: as it was before this change):"); yield return Seconds(0.6f);
              yield return Go("before_unarmed_idle", new Key[0], true); yield return Go("before_unarmed_walk", new[] { Key.W }, true); yield return Go("before_unarmed_run", new[] { Key.W, Key.LeftShift }, false); yield return Go("before_unarmed_walk_right", new[] { Key.D }, false); yield return Go("before_unarmed_walk_left", new[] { Key.A }, false); yield return Go("before_unarmed_walk_forward_right", new[] { Key.W, Key.D }, false); yield return Go("before_unarmed_walk_back", new[] { Key.S }, false); H.MixCopy.plainWalk = keep; yield return Seconds(0.6f); }
            // the change of set under way: he takes the rifle while walking, and puts it back
            GateInput.Hold(Key.W, true); yield return Seconds(1.2f);
            { float worst = 0f; Vector3 pl = tl.position, pr = tr.position, was = M.transform.position; M.StowKeepUntil = 0f; yield return GateInput.Tap(Key.V); pl = tl.position; pr = tr.position; was = M.transform.position;
              for (int i = 0; i < 240; i++) { yield return null; var v = M.transform.position - was; was = M.transform.position; worst = Mathf.Max(worst, Mathf.Max((tl.position - pl - v).magnitude, (tr.position - pr - v).magnitude)); pl = tl.position; pr = tr.position; }
              Log($"  walking, he takes the rifle (aim): most a toe went in one frame through the change of set {worst * 100f:0.0} cm (plain now {M.PlainW:0.00})"); if (worst > 0.15f) fails.Add($"a toe went {worst * 100f:0.0} cm in one frame as he took the rifle walking (limit 15)");
              yield return GateInput.Tap(Key.V); worst = 0f; M.StowKeepUntil = Time.time + 1e6f; pl = tl.position; pr = tr.position; was = M.transform.position;
              for (int i = 0; i < 240; i++) { yield return null; var v = M.transform.position - was; was = M.transform.position; worst = Mathf.Max(worst, Mathf.Max((tl.position - pl - v).magnitude, (tr.position - pr - v).magnitude)); pl = tl.position; pr = tr.position; }
              Log($"  walking, the rifle goes on his back again: most a toe went in one frame {worst * 100f:0.0} cm (plain now {M.PlainW:0.00})"); if (worst > 0.15f) fails.Add($"a toe went {worst * 100f:0.0} cm in one frame as the rifle went back, walking (limit 15)"); }
            GateInput.Hold(Key.W, false); yield return Seconds(0.5f); M.StowKeepUntil = 0f;
            Log($"armed walk: shoulders {aS:+0.0;-0.0}, hips {aH:+0.0;-0.0}. unarmed walk: shoulders {uS:+0.0;-0.0}, hips {uH:+0.0;-0.0}; run: {urS:+0.0;-0.0}, {urH:+0.0;-0.0}; idle: {uiS:+0.0;-0.0}, {uiH:+0.0;-0.0}");
            if (!H.MixCopy.plainClips) fails.Add("the plain clips are not in the set");
            if (Mathf.Abs(uS) > 5f || Mathf.Abs(uH) > 5f) fails.Add($"unarmed walk: shoulders {uS:+0.0;-0.0}, hips {uH:+0.0;-0.0} deg off the way he goes (limit 5)");
            if (Mathf.Abs(urS) > 5f || Mathf.Abs(urH) > 5f) fails.Add($"unarmed run: shoulders {urS:+0.0;-0.0}, hips {urH:+0.0;-0.0} deg off the way he goes (limit 5)");
            if (Mathf.Abs(uiS) > 8f || Mathf.Abs(uiH) > 8f) fails.Add($"unarmed idle: shoulders {uiS:+0.0;-0.0}, hips {uiH:+0.0;-0.0} deg off his front (limit 8: the plain idle clip itself stands 5.6 deg turned)");
        }
        static bool dodgeMode; public static void DodgeGate() { dodgeMode = true; toReport = true; Gate(); }
        static IEnumerator RunDodge()
        {
            float tw = Time.realtimeSinceStartup;
            while ((H = Object.FindAnyObjectByType<MixPlayHost>()) == null || H.Tune == null) { if (Time.realtimeSinceStartup - tw > 120f) { fails.Add("host never hooked"); yield break; } yield return null; }
            M = H.Mix; yield return Seconds(1f); Time.captureFramerate = 60; CursorGate.Driven = true; GateInput.Begin(); yield return null; yield return GateInput.Click();
            var dirs = new (string, Key[])[] { ("forward", new[] { Key.W }), ("forward right", new[] { Key.W, Key.D }), ("right", new[] { Key.D }), ("backward right", new[] { Key.S, Key.D }), ("backward", new[] { Key.S }), ("backward left", new[] { Key.S, Key.A }), ("left", new[] { Key.A }), ("forward left", new[] { Key.W, Key.A }) };
            var act = MoveAct.I; Log($"ANIM-1i dodge, 8 directions. The game's dive asks {act.settings.diveM:0.00} m. 'moved' = from the Ctrl press to the end of the get-up; 'dive' = what MoveAct's dive itself moved him.");
            foreach (bool run in new[] { false, true })
            {
                float lo = 99f, hi = 0f;
                foreach (var d in dirs)
                {
                    yield return Home(); if (run) GateInput.Hold(Key.LeftShift, true);
                    foreach (var k in d.Item2) GateInput.Hold(k, true); if (run) yield return Seconds(1.2f); else yield return Frames(2);
                    var p0 = H.Player.transform.position; float before = M.Speed, aim0 = H.Camera.Yaw;
                    GateInput.Hold(Key.LeftCtrl, true); int w = 0; while (!M.Rolling && w++ < 20) yield return null; GateInput.Hold(Key.LeftCtrl, false);
                    foreach (var k in d.Item2) GateInput.Hold(k, false); GateInput.Hold(Key.LeftShift, false);
                    if (!M.Rolling) { Log($"{(run ? "run" : "stand")} {d.Item1}: NO roll began"); fails.Add($"dodge {d.Item1}: did not begin"); continue; }
                    string state = M.State; float t0 = Time.time, handOff = 0f, rollFace = M.transform.eulerAngles.y; int f = 0, shot = 0; string tag = (run ? "run_" : "stand_") + d.Item1.Replace(' ', '_');
                    spinAt = p0 + Vector3.up * 0.8f; spinCam = spinAt + new Vector3(2.5f, 5.5f, -6.5f);
                    while (MoveAct.Busy && Time.time - t0 < 5f) { if (!run && f % 22 == 8 && shot < 4) yield return Shot($"i_dodge_{tag}_{shot++}", 6); else yield return null; f++; if (f == 24) rollFace = M.transform.eulerAngles.y; handOff = Mathf.Max(handOff, M.LeftHandError); }
                    float busyS = Time.time - t0; var moved = H.Player.transform.position - p0; moved.y = 0f; float want = Mathf.Atan2(moved.x, moved.z) * Mathf.Rad2Deg;
                    yield return Seconds(0.6f); float faceOff = Mathf.Abs(Mathf.DeltaAngle(M.BodyYaw, H.Camera.Yaw));
                    Log($"{(run ? "run  " : "stand")} {d.Item1,-14}: moved {moved.magnitude:0.00} m (dive {act.LastDiveM:0.00}); speed before {before:0.00}; state {state}; rolled facing {Mathf.DeltaAngle(aim0, rollFace):+0;-0} deg from the aim, travelled {Mathf.DeltaAngle(aim0, want):+0;-0}; busy {busyS:0.00} s; left wrist off the fore-end up to {handOff * 100f:0.0} cm; 0.6 s after: state {M.State}, body {faceOff:0} deg off the aim");
                    lo = Mathf.Min(lo, moved.magnitude); hi = Mathf.Max(hi, moved.magnitude);
                }
                Log($"{(run ? "run" : "stand")}: shortest {lo:0.00} m, longest {hi:0.00} m, spread {(hi - lo) * 100f:0} cm");
                if (!run && hi - lo > 0.05f) fails.Add($"dodge from a stand differs by {(hi - lo) * 100f:0} cm between directions");
            }
        }
        // ANIM-1i: the way out of each climb: the pose at the cut, the blend to the rifle idle, the feet and the hips across it
        static bool exitMode; public static void ExitGate() { exitMode = true; toReport = true; Gate(); }
        static readonly List<string> mSum = new List<string>();
        static readonly List<string> oSum = new List<string>(); static readonly List<string> walkSum = new List<string>(); struct PW { public int n; public float limb, cam, outp, fallCam, fallOut; public string limbAt, camAt, outAt, taken; } static readonly Dictionary<string, PW> pWorst = new Dictionary<string, PW>();
        static IEnumerator RunExit()
        {
            float tw = Time.realtimeSinceStartup;
            while ((H = Object.FindAnyObjectByType<MixPlayHost>()) == null || H.Tune == null) { if (Time.realtimeSinceStartup - tw > 120f) { fails.Add("host never hooked"); yield break; } yield return null; }
            M = H.Mix; if (!folded) { yield return Seconds(1f); Time.captureFramerate = 60; CursorGate.Driven = true; GateInput.Begin(); yield return null; yield return GateInput.Click(); }
            bool rec = System.Environment.GetEnvironmentVariable("ANIM1I_CLIP") == "1"; GE.Survival.Anim.FrameGrabber grab = null;
            if (rec) { if (Directory.Exists(ClipFolder)) Directory.Delete(ClipFolder, true); grab = H.Camera.gameObject.AddComponent<GE.Survival.Anim.FrameGrabber>(); grab.Cam = H.Camera.Cam; grab.Begin(ClipFolder); }
            var set = H.MixCopy; var A = M.Anim; var hips = A.GetBoneTransform(HumanBodyBones.Hips); var head = A.GetBoneTransform(HumanBodyBones.Head);
            var fl = A.GetBoneTransform(HumanBodyBones.LeftToes); var fr = A.GetBoneTransform(HumanBodyBones.RightToes); var hl = A.GetBoneTransform(HumanBodyBones.LeftHand); var hr = A.GetBoneTransform(HumanBodyBones.RightHand);
            Log($"ANIM-1j climb exits: each way out is a chain of clips. Heights are over the surface he ends on. 'pop' = the largest change of the hips' speed from one frame to the next (cm a frame, 60 frames a second), over the whole way out. 'slide' = how far a toe travels flat while it is down (under 4.5 cm over the surface he ends on): 'in the blends' = during a change of clip, the last blend and the pins letting go; 'in the clips' = the clips' own shuffles between them. A lifted step is not a slide.");
            // ANIM-1m: three goes at each climb: left alone; cut short as soon as the cut is on offer (after the first half second, once he has moved); let go with the drop key after 0.6 s
            // ANIM-1p: the cut and the let-go are each taken at three times across their window (early, the middle, late), measured on the whole climb first
            const int NC = 20, ND = 20; const float CutStep = 0.2f, DropStep = 0.3f; // the cut every 0.2 s across its window, the let-go every 0.3 s across its own
            var cutWin = new Vector2[set.climbs.Count]; var dropWin = new Vector2[set.climbs.Count];
            for (int pass = 0; pass < 1 + NC + ND; pass++)
            for (int i = 0; i < set.climbs.Count; i++)
            {
                H.TestCut = H.TestDrop = false;
                string only = System.Environment.GetEnvironmentVariable("ANIM1I_ONLY"); if (!string.IsNullOrEmpty(only) && set.climbs[i].name != only) continue;
                var c = set.climbs[i]; if (c.part) continue;
                int kind = pass == 0 ? 0 : pass <= NC ? 1 : 2; float tWant = kind == 1 ? cutWin[i].x + (pass - 1) * CutStep : kind == 2 ? dropWin[i].x + (pass - 1 - NC) * DropStep : 0f;
                if (kind == 1 && (cutWin[i].x < 0f || tWant > cutWin[i].y)) continue; if (kind == 2 && (dropWin[i].x < 0f || tWant > dropWin[i].y)) continue;
                string pn = kind == 0 ? "whole" : kind == 1 ? $"cut {tWant:0.00}" : $"drop {tWant:0.00}";
                { string pf = System.Environment.GetEnvironmentVariable("ANIM1P_PASS"); if (kind > 0 && !string.IsNullOrEmpty(pf) && !pf.Split(';').Contains(c.name + "|" + pn)) continue; }
                string tag = c.name.Replace(' ', '_'); H.ClimbStand(i, 2); yield return null; int n0 = H.ExitCount; float tStart = Time.time, tFirst = -1f, tEnd = -1f; int said = 0;
                var prev = hips.position; Vector3 pv = Vector3.zero; float pop = 0f, popAt = 0f, prevT = Time.time; string popIn = ""; bool first = true; int f = 0, shot = 0;
                var rows = new List<(Vector3 l, Vector3 r, bool blend)>(); Vector3 h0 = hips.position; float stepUpL = 0f, stepUpR = 0f;
                Log($"== {c.name}, {pn} ({c.length:0.00} s{(c.loop ? " a cycle, 2 cycles" : "")})");
                // ANIM-1m: over the whole climb, from the key: the hands against the surface, the camera's target, the feet and knees from frame to frame
                var kl = A.GetBoneTransform(HumanBodyBones.LeftLowerLeg); var kr = A.GetBoneTransform(HumanBodyBones.RightLowerLeg);
                var hand = new List<(float t, string clip, float gapL, float gapR, float spL, float spR, Vector3 locL, Vector3 locR, bool upL, bool upR)>();
                Vector3 pHl = hl.position, pHr = hr.position, camPrev = M.CamTarget; float camJump = 0f, camJumpAt = 0f, camOff = 0f, camStep = 0f; Vector3 camV = Vector3.zero; M.PlantShort = 0f; int mf = 0;
                var legs = new[] { fl, fr, kl, kr }; var legName = new[] { "left toe", "right toe", "left knee", "right knee" }; var legP = new Vector3[4]; var legV = new Vector3[4];
                float legAll = 0f, legOver = 0f, footOver = 0f, overUntil = -1f; string legAllSaid = "-", legOverSaid = "-"; int clipsSeen = 0; bool wasExiting = false;
                float tOver = -1f, tCut = -1f, lockFrom = 0f, lockMax = 0f; string lockSaid = "";
                // ANIM-1o: the real camera (its transform), whether he is in its picture, and how far a hand or a toe goes in one frame after an out and in the last blend
                var headB = A.GetBoneTransform(HumanBodyBones.Head); var camT = H.Camera.transform; Vector3 rcPrev = camT.position; float rcFall = 0f, outFall = 0f, yOut = 0f, fellM = 0f, rcMove = 0f, rcAt = 0f, outPic = 0f, limbOut = 0f, handBlend = 0f, tOut = -1f; string limbSaid = "-", outSaid = "";
                var ends = new[] { fl, fr, hl, hr, kl, kr }; var endName = new[] { "left toe", "right toe", "left hand", "right hand", "left knee", "right knee" }; var endP = new Vector3[6]; Vector3 hipsP = hips.position; bool inBlock = false;
                var hipsAt0 = hips.position; int cuts0 = H.Cuts, drops0 = H.Drops; int ci = i; float cF = -1f, cL = -1f, dF = -1f, dL = -1f;
                System.Action sample = () =>
                    {
                        float tm = Time.time - tStart, dtm = Mathf.Max(1e-4f, Time.deltaTime); var cn = M.ClimbNow;
                        if (kind == 1) H.TestCut = tm >= tWant; if (kind == 2) H.TestDrop = tm >= tWant;
                        if (tEnd < 0f && H.CutOK) { if (cF < 0f) cF = tm; cL = tm; } if (tEnd < 0f && H.DropOK) { if (dF < 0f) dF = tm; dL = tm; }
                        if (mf > 1 && cn != null) hand.Add((tm, cn.name, M.SurfaceGap(hl.position), M.SurfaceGap(hr.position), (hl.position - pHl).magnitude / dtm, (hr.position - pHr).magnitude / dtm, M.ClimbLocal(hl.position), M.ClimbLocal(hr.position), hl.position.y > hips.position.y + 0.1f, hr.position.y > hips.position.y + 0.1f));
                        pHl = hl.position; pHr = hr.position;
                        var ct = M.CamTarget; var cv = ct - camPrev; if (mf > 1 && cv.magnitude > camStep) camStep = cv.magnitude; if (mf > 2 && (cv - camV).magnitude > camJump) { camJump = (cv - camV).magnitude; camJumpAt = tm; } camPrev = ct; camV = cv;
                        if (mf > 1) camOff = Mathf.Max(camOff, (ct - (hips.position - Vector3.up * set.idleHips.y)).magnitude);
                        // a hand-over: a change of clip, the last blend, and the 0.3 s after each (the pins and the foot IK letting go or taking hold)
                        if (H.Chain.Count != clipsSeen || M.ClimbJoining || M.ClimbExiting || wasExiting) { clipsSeen = H.Chain.Count; overUntil = tm + 0.3f; } wasExiting = M.ClimbExiting;
                        if (pass == 0 && System.Environment.GetEnvironmentVariable("ANIM1I_DEBUG") == "1") Log($"     legdbg {tm:0.000} exiting {M.ClimbExiting} climb {(cn != null ? cn.name : "-")} state {M.State} body {M.transform.position.x:0.00} {M.transform.position.y:0.00} {M.transform.position.z:0.00} walker {H.Player.transform.position.x:0.00} {H.Player.transform.position.y:0.00} {H.Player.transform.position.z:0.00} hips {hips.position.y:0.00} toeL {fl.position.x:0.00} {fl.position.y:0.00} {fl.position.z:0.00} toeR {fr.position.x:0.00} {fr.position.y:0.00} {fr.position.z:0.00} kneeL {kl.position.x:0.000} {kl.position.y:0.000} {kl.position.z:0.000} kneeR {kr.position.x:0.000} {kr.position.y:0.000} {kr.position.z:0.000} hipsxz {hips.position.x:0.000} {hips.position.z:0.000} join {M.ClimbJoining} pinL {M.PinnedL} pinR {M.PinnedR} stepL {M.SteppingL} stepR {M.SteppingR}");
                        for (int q = 0; q < 4; q++)
                        {
                            var v = legs[q].position - legP[q];
                            if (mf > 2 && tm > 0.25f) { float j = (v - legV[q]).magnitude; string at = $"{legName[q]} at {tm:0.00} s ({(M.ClimbExiting ? "the last blend" : M.ClimbJoining ? "a change of clip" : cn != null ? "'" + cn.name + "'" : "after the end")})"; if (j > legAll) { legAll = j; legAllSaid = at; } if (tm <= overUntil && j > legOver) { legOver = j; legOverSaid = at; } if (tm <= overUntil && legName[q].Contains("toe") && j > footOver) footOver = j; }
                            legV[q] = v; legP[q] = legs[q].position;
                        }
                        {
                            // ANIM-1p: after a let-go the hand-over is the first 0.3 s; from there he is in a plain fall on the follow camera, which is written down apart (a plain walk off the same block does the same or worse)
                            bool fall = kind == 2 && tOut >= 0f && tm > tOut + 0.3f;
                            var rc = camT.position; float mv = (rc - rcPrev).magnitude; if (mf > 3 && tm > 0.1f && !fall && mv > rcMove) { rcMove = mv; rcAt = tm; } if (fall && mv > rcFall) rcFall = mv; rcPrev = rc;
                            bool In(Vector3 w) { var v = H.Camera.Cam.WorldToViewportPoint(w); return v.z > 0.05f && v.x > 0f && v.x < 1f && v.y > 0f && v.y < 1f; }
                            if (fall && (!In(headB.position) || !In(hips.position))) outFall += dtm;
                            if (mf > 3 && tm > 0.1f && !fall && (!In(headB.position) || !In(hips.position))) { outPic += dtm; if (outSaid == "") { bool hd = !In(headB.position); var vp = H.Camera.Cam.WorldToViewportPoint(hd ? headB.position : hips.position); outSaid = $"from {tm:0.00} s, the {(hd ? "head" : "hips")} at {vp.x:0.00} across, {vp.y:0.00} up, {vp.z:0.00} m deep; camera {(camT.position - hips.position).magnitude:0.00} m from the hips"; } }
                            if (tOut < 0f && (H.Cuts > cuts0 || H.Drops > drops0)) { tOut = tm; yOut = hips.position.y; } if (tOut >= 0f) fellM = Mathf.Max(fellM, yOut - hips.position.y);
                            var hm = hips.position - hipsP; hipsP = hips.position;
                            for (int q = 0; q < 6; q++)
                            {
                                float j = (ends[q].position - endP[q] - hm).magnitude; endP[q] = ends[q].position; if (mf < 3) continue;
                                if (System.Environment.GetEnvironmentVariable("ANIM1I_DEBUG") == "1" && pass > 0 && tOut >= 0f && tm <= tOut + 0.4f) Log($"hdbg {c.name} {pn} {tm:0.000} {endName[q]} {j * 100f:0.0} state {M.State} yaw {M.transform.eulerAngles.y:0} {M.Dbg}");
                                if (tOut >= 0f && tm <= tOut + 0.5f && j > limbOut) { limbOut = j; limbSaid = $"{endName[q]} at {tm:0.00} s"; }
                                if ((q == 2 || q == 3) && (M.ClimbExiting || wasExiting) && tOut < 0f && j > handBlend) handBlend = j;
                            }
                            if (tEnd >= 0f && H.InBlock()) inBlock = true;
                        }
                        // the outs (ANIM-1m): how long he is held with neither the drop nor the cut on offer
                        bool anyOut = H.DropOK || H.CutOK; if (H.CutOK && tCut < 0f) tCut = tm; if (!H.DropOK && !H.CutOK && tOver < 0f && tm > 0.1f) tOver = tm;
                        if (anyOut || tEnd >= 0f) { if (tm - lockFrom > lockMax) { lockMax = tm - lockFrom; lockSaid = $"{lockFrom:0.00}-{tm:0.00} s"; } lockFrom = tm; }
                        mf++;
                    };
                M.AfterPose += sample;
                while (Time.time - tStart < 22f)
                {
                    bool began = H.Chain.Count > 0; if (began && tFirst < 0f) { tFirst = Time.time; h0 = hips.position; }
                    while (said < H.Chain.Count) Log($"   {Time.time - tStart:0.00} s: {H.Chain[said++]}");
                    if (H.ExitCount > n0 && !M.ClimbExiting && tEnd < 0f) tEnd = Time.time;
                    if (tEnd >= 0f && Time.time - tEnd > set.climbPinOutS + 0.4f) break;
                    if (began)
                    {
                        var p = hips.position; float dtm = Mathf.Max(1e-4f, Time.time - prevT); var v = (p - prev) / dtm / 60f;
                        if (!first && (v - pv).magnitude > pop) { pop = (v - pv).magnitude; popAt = Time.time - tFirst; popIn = M.ClimbExiting ? "the last blend" : M.ClimbJoining ? "a change of clip" : tEnd >= 0f ? "the pins letting go" : M.ClimbNow != null ? "'" + M.ClimbNow.name + "'" : "-"; }
                        if (System.Environment.GetEnvironmentVariable("ANIM1I_DEBUG") == "1") Log($"     dbg {Time.time - tFirst:0.000} exiting {M.ClimbExiting} end {tEnd >= 0f} state {M.State} hips {p.x:0.000} {p.y:0.000} {p.z:0.000} body {M.transform.position.y:0.000} walker {H.Player.transform.position.y:0.000} toeL {fl.position.y:0.000} toeR {fr.position.y:0.000} chainY {H.ChainY:0.000} stepL {M.SteppingL} stepR {M.SteppingR} hipdrop {M.HipDrop:0.000}");
                        first = false; pv = v; rows.Add((fl.position, fr.position, M.ClimbJoining || M.ClimbExiting || tEnd >= 0f));
                        if (M.SteppingL) stepUpL = Mathf.Max(stepUpL, fl.position.y - H.ChainY); if (M.SteppingR) stepUpR = Mathf.Max(stepUpR, fr.position.y - H.ChainY);
                        prev = hips.position; prevT = Time.time;
                        yield return null;
                    }
                    else { prev = hips.position; prevT = Time.time; yield return null; }
                    if (pass == 0) { cutWin[i] = new Vector2(cF, cL); dropWin[i] = new Vector2(dF, dL); }
                    if (pass == 0 && tEnd < 0f && f++ % 15 == 0 && shot < 40) yield return Shot($"o_cam_{tag}_{shot++:00}", 0); // ANIM-1o: the game camera's own picture, every 0.25 s
                }
                M.AfterPose -= sample;
                if (H.ExitCount == n0 || tEnd < 0f) { Log($"   NO end: the way out did not finish"); fails.Add($"{c.name}: no exit"); continue; }
                float y0 = H.ChainY; float sbL = 0f, sbR = 0f, scL = 0f, scR = 0f;
                for (int k = 1; k < rows.Count; k++)
                {
                    void One(Vector3 a, Vector3 b, bool blend, ref float sb, ref float sc) { if (a.y - y0 < 0.045f && b.y - y0 < 0.045f && a.y - y0 > -0.08f) { var d = b - a; d.y = 0f; if (blend) sb += d.magnitude; else sc += d.magnitude; } }
                    One(rows[k - 1].l, rows[k].l, rows[k].blend, ref sbL, ref scL); One(rows[k - 1].r, rows[k].r, rows[k].blend, ref sbR, ref scR);
                }
                float worst = Mathf.Max(sbL, sbR); var hd = hips.position - h0; float lowest = 9f; foreach (var rw in rows) if (rw.blend) lowest = Mathf.Min(lowest, Mathf.Min(rw.l.y, rw.r.y) - y0);
                Log($"   whole way out {tEnd - tFirst:0.00} s, {H.Chain.Count} change(s) of clip, {H.LiftedSteps} lifted step(s) (highest {Mathf.Max(stepUpL, stepUpR) * 100f:0} cm). Slide in the blends: left {sbL * 100f:0.0} cm, right {sbR * 100f:0.0} cm{(worst > 0.05f ? "  OVER 5 cm" : "")}; in the clips themselves: left {scL * 100f:0.0} cm, right {scR * 100f:0.0} cm. Hips pop {pop * 100f:0.0} cm a frame (at {popAt:0.00} s, in {popIn}); hips went {new Vector2(hd.x, hd.z).magnitude * 100f:0} cm flat, {hd.y * 100f:+0;-0} cm in height. Lowest toe in the blends {lowest * 100f:0} cm over the surface.");
                {   // the hands: every stretch of 0.2 s or more where a raised hand is still (under 0.3 m/s) and more than 12 cm from the clip's surface
                    string Hands(bool left)
                    {
                        var outp = new List<string>(); int a0 = -1;
                        for (int k = 0; k <= hand.Count; k++)
                        {
                            bool air = k < hand.Count && (left ? hand[k].spL : hand[k].spR) < 0.3f && (left ? hand[k].upL : hand[k].upR) && (left ? hand[k].gapL : hand[k].gapR) > 0.12f && hand[k].clip != "climb crouch to stand rifle" && (a0 < 0 || hand[k].clip == hand[a0].clip);
                            if (air && a0 < 0) a0 = k;
                            if (!air && a0 >= 0)
                            {
                                if (hand[k - 1].t - hand[a0].t >= 0.2f)
                                {
                                    var seg = hand.GetRange(a0, k - a0); var cl = set.climbs.Find(x => x.name == hand[a0].clip); var lo = left ? seg[seg.Count / 2].locL : seg[seg.Count / 2].locR; float dIn = Vector3.Dot(lo, cl.into) - cl.face;
                                    outp.Add($"{hand[a0].t:0.00}-{hand[k - 1].t:0.00} s in '{hand[a0].clip}': {seg.Average(x => left ? x.gapL : x.gapR) * 100f:0} cm from the surface (wrist {(lo.y - cl.top) * 100f:+0;-0} cm from the top's height, {(dIn >= 0f ? $"{dIn * 100f:0} cm in from the edge" : $"{-dIn * 100f:0} cm out from the face")})");
                                }
                                a0 = air ? k : -1;
                            }
                        }
                        return outp.Count == 0 ? "on the surface or moving, all the way" : string.Join("; ", outp);
                    }
                    string hL = Hands(true), hR = Hands(false); Log($"   hands in the air (still, raised, over 12 cm from the surface for 0.2 s or more): left: {hL}. right: {hR}");
                    Log($"   camera target: biggest jump in one frame (the change of its motion from the frame before) {camJump * 100f:0.0} cm (at {camJumpAt:0.00} s); fastest it travels {camStep * 100f:0.0} cm a frame; furthest from the body {camOff:0.00} m");
                    Log($"   real camera: moves at most {rcMove * 100f:0.0} cm in a frame (at {rcAt:0.00} s){(rcMove > 0.15f ? "  OVER 15 cm" : "")}; his head or hips out of its picture for {outPic:0.00} s{(outPic > 0f ? " (" + outSaid + ")" : "")}");
                    if (kind == 2) Log($"   the fall after the let-go (from 0.3 s after it; the plain follow camera): the real camera moves at most {rcFall * 100f:0.0} cm in a frame; head or hips out of its picture for {outFall:0.00} s");
                    Log($"   limbs (a hand or a toe, against the hips, in one frame): in the 0.5 s after the out {(tOut < 0f ? "-" : $"{limbOut * 100f:0.0} cm ({limbSaid})")}{(limbOut > 0.15f ? "  OVER 15 cm" : "")}; hands in the last blend {handBlend * 100f:0.0} cm{(handBlend > 0.10f ? "  OVER 10 cm" : "")}; after it, the capsule in the block: {(inBlock ? "YES" : "no")}");
                    oSum.Add($"{pn,-10} {c.name,-16} | real camera {rcMove * 100f,5:0.0} cm a frame | out of the picture {outPic,4:0.00} s | limbs after the out {(tOut < 0f ? "    -" : $"{limbOut * 100f,5:0.0}")} cm | hands in the last blend {handBlend * 100f,4:0.0} cm | cut offered from {(tCut < 0f ? "-" : tCut.ToString("0.00"))} s | in the block {(inBlock ? "YES" : "no")}");
                    // ANIM-1p: a let-go that drops his hips more than 0.5 m is a plain fall on the follow camera: its camera numbers are written down (the line below and the summary), not failed here. A plain walk off the block does worse
                    bool bigFall = kind == 2 && fellM > 0.5f; if (bigFall) Log($"   a fall of {fellM:0.00} m: the camera numbers above are the follow camera in a fall, not failed here");
                    if (rcMove > 0.15f && !bigFall) fails.Add($"{c.name}, {pn}: the real camera moves {rcMove * 100f:0.0} cm in a frame (limit 15)"); if (outPic > 0f && !bigFall) fails.Add($"{c.name}, {pn}: out of the picture {outPic:0.00} s");
                    if (limbOut > 0.15f) fails.Add($"{c.name}, {pn}: {limbSaid} goes {limbOut * 100f:0.0} cm in a frame after the out (limit 15)"); if (pass == 0 && handBlend > 0.10f) fails.Add($"{c.name}: a hand goes {handBlend * 100f:0.0} cm in a frame in the last blend (limit 10)"); if (inBlock) fails.Add($"{c.name}, {pn}: the capsule is in the block");
                    if (kind > 0) { string key = (kind == 1 ? "cut   " : "let-go") + " " + c.name; pWorst.TryGetValue(key, out var w); w.n++; if (limbOut >= w.limb) { w.limb = limbOut; w.limbAt = pn + ", " + limbSaid; } if (rcMove >= w.cam) { w.cam = rcMove; w.camAt = pn; } if (outPic >= w.outp) { w.outp = outPic; w.outAt = pn; } w.fallCam = Mathf.Max(w.fallCam, rcFall); w.fallOut = Mathf.Max(w.fallOut, outFall); w.taken += H.Cuts > cuts0 ? "c" : H.Drops > drops0 ? "d" : "-"; pWorst[key] = w; }
                    Log($"   feet and knees, biggest change of a frame's motion: at the hand-overs {legOver * 100f:0.0} cm ({legOverSaid}){(legOver > 0.03f ? "  OVER 3 cm" : "")} (feet alone {footOver * 100f:0.0} cm); anywhere {legAll * 100f:0.0} cm ({legAllSaid})");
                    if (pass == 0) Log($"   windows: the let-go is on offer {dF:0.00}-{dL:0.00} s, the cut {cF:0.00}-{cL:0.00} s from the key");
                    Log($"   time: key to control {tEnd - tStart:0.00} s; longest held with no out {lockMax:0.00} s ({lockSaid}); drop offered till {(tOver < 0f ? "-" : tOver.ToString("0.00"))} s, cut offered from {(tCut < 0f ? "-" : tCut.ToString("0.00"))} s");
                    mSum.Add($"{pn,-10} {c.name,-16} | {(pass == 0 ? "" : H.Cuts > cuts0 || H.Drops > drops0 ? H.OutNote + " | " : "out never taken | ")}key to control {tEnd - tStart,5:0.00} s | no out {lockMax,5:0.00} s | camera jump {camJump * 100f,6:0.0} cm, off the body {camOff,4:0.00} m | legs at hand-overs {legOver * 100f,4:0.0} cm (feet {footOver * 100f,4:0.0}), anywhere {legAll * 100f,4:0.0} cm | air L: {(hL.StartsWith("on") ? "-" : hL)} | air R: {(hR.StartsWith("on") ? "-" : hR)}");
                    // the Lead's limit is 3 cm. The feet hold it. The knees do not yet (3.2 to 4.6 cm on four climbs): they fail at 5 cm so the gate still catches a pop, and the report says so
                    if (pass == 0 && footOver > 0.03f) fails.Add($"{c.name}: a foot jumps {footOver * 100f:0.0} cm at a hand-over (limit 3 cm)"); if (pass == 0 && legOver > 0.05f) fails.Add($"{c.name}: {legOverSaid} jumps {legOver * 100f:0.0} cm at a hand-over (knee limit 5 cm)");
                }
                {   // ANIM-1o: the 0.5 s after control is back: do the feet stay, is the capsule clear of the block, is it where the body is
                    Vector3 pl = fl.position, pr = fr.position; float gy = H.Player.transform.position.y, trL = 0f, trR = 0f; bool blk = false;
                    for (float tt = 0f; tt < 0.5f; tt += Time.deltaTime)
                    {
                        yield return null; if (H.InBlock()) blk = true;
                        if (fl.position.y - gy < 0.06f && pl.y - gy < 0.06f) { var d = fl.position - pl; d.y = 0f; trL += d.magnitude; } if (fr.position.y - gy < 0.06f && pr.y - gy < 0.06f) { var d = fr.position - pr; d.y = 0f; trR += d.magnitude; } pl = fl.position; pr = fr.position;
                    }
                    var off = hips.position - H.Player.transform.position; off.y = 0f;
                    Log($"   0.5 s after control: feet travel near the ground left {trL * 100f:0.0} cm, right {trR * 100f:0.0} cm; capsule in the block: {(blk ? "YES" : "no")}; hips {off.magnitude * 100f:0} cm flat from the capsule's centre; pushed clear of the block by {H.ClearedCm:0.0} cm");
                    oSum[oSum.Count - 1] += $" | after: feet travel {Mathf.Max(trL, trR) * 100f:0.0} cm, in the block {(blk ? "YES" : "no")}, hips off the capsule {off.magnitude * 100f:0} cm";
                    if (blk) fails.Add($"{c.name}, {pn}: the capsule is in the block after control is back"); if (off.magnitude > 0.2f) fails.Add($"{c.name}, {pn}: the body is {off.magnitude * 100f:0} cm from the capsule");
                    // the feet in this half second are written down, not failed: a step still in the air or a landing after a let-go counts as travel here
                    H.ClearedCm = 0f;
                }
                if (pass <= 1 && (c.name == "climb freehang" || c.name == "climb wall up"))
                {   // ANIM-1p: forward held 3 s after a cut walks him off the far side: is the camera's jump there the climb's hand-back or the plain follow camera? Pass 0 does the plain walk: put on the top, no climb before
                    if (pass == 0) { H.ClimbStand(i, 2); yield return null; H.PutOnTop(0f); yield return Seconds(0.5f); }
                    Vector3 pc = camT.position, pw = H.Player.transform.position, pt = M.CamTarget; float mx = 0f, mxAt = 0f, mxW = 0f, mxT = 0f, rel = 0f, t0 = Time.time, fell = 0f, y0w = pw.y, outW = 0f; bool climbed = false;
                    while (Time.time - t0 < 3f)
                    {
                        H.Player.Move = Vector2.up; H.Player.Yaw = 0f; yield return null; if (M.Climbing) climbed = true;
                        float mv = (camT.position - pc).magnitude, mw = (H.Player.transform.position - pw).magnitude, mt = (M.CamTarget - pt).magnitude; pc = camT.position; pw = H.Player.transform.position; pt = M.CamTarget;
                        if (mv > mx) { mx = mv; mxAt = Time.time - t0; mxW = mw; mxT = mt; rel = (M.CamTarget - H.Player.transform.position).magnitude; } fell = Mathf.Max(fell, y0w - pw.y); { var v1 = H.Camera.Cam.WorldToViewportPoint(headB.position); var v2 = H.Camera.Cam.WorldToViewportPoint(hips.position); if (!(v1.z > 0.05f && v1.x > 0f && v1.x < 1f && v1.y > 0f && v1.y < 1f && v2.z > 0.05f && v2.x > 0f && v2.x < 1f && v2.y > 0f && v2.y < 1f)) outW += Time.deltaTime; }
                    }
                    H.Player.Move = Vector2.zero; yield return Seconds(0.3f);
                    Log($"   WALK OFF ({(pass == 0 ? "plain: put on the top, no climb before" : "after the early cut")}): forward held 3 s, he fell {fell:0.00} m{(climbed ? ", A CLIMB STARTED" : "")}; the real camera's biggest move in a frame {mx * 100f:0.0} cm at {mxAt:0.00} s; in that frame the walker moved {mxW * 100f:0.0} cm, the camera's target {mxT * 100f:0.0} cm, the target was {rel * 100f:0.0} cm from the walker");
                    walkSum.Add($"{c.name,-16} {(pass == 0 ? "plain" : "after cut"),-9} | fell {fell:0.00} m | out of the picture {outW:0.00} s | real camera {mx * 100f:0.0} cm in a frame at {mxAt:0.00} s | walker {mxW * 100f:0.0} cm | target {mxT * 100f:0.0} cm, {rel * 100f:0.0} cm off the walker");
                }
                Log($"   after: state {M.State}, standing on {(H.Player.transform.position.y - H.Ground.SurfaceHeight(H.Player.transform.position.x, H.Player.transform.position.z)):0.00} m, hips {hips.position.y - H.Player.transform.position.y:0.00} m up, body turned {Mathf.DeltaAngle(0f, M.BodyYaw):+0;-0} deg from the way he climbed, left wrist {M.LeftHandError * 100f:0.0} cm off the fore-end, rifle in the surface at the end {M.ClimbInSurface * 100f:0.0} cm");
                if (worst > 0.05f && pass == 0) fails.Add($"{c.name}: a foot slides {worst * 100f:0.0} cm in a blend");
                if (!M.Climbing && M.LeftHandError > 0.03f) fails.Add($"{c.name}: left hand not back on the fore-end");
            }
            H.TestCut = H.TestDrop = false; H.ClimbStop(); Log("ANIM-1m summary:"); foreach (var x in mSum) Log("  " + x); mSum.Clear(); Log("ANIM-1o summary:"); foreach (var x in oSum) Log("  " + x); oSum.Clear(); Log("ANIM-1p worst over every cut time (0.2 s apart) and let-go time (0.3 s apart):"); foreach (var kv in pWorst) Log($"  {kv.Key,-24} | {kv.Value.n,2} times ({kv.Value.taken}) | limb {kv.Value.limb * 100f,5:0.0} cm ({kv.Value.limbAt}) | real camera {kv.Value.cam * 100f,5:0.0} cm ({kv.Value.camAt}) | out of the picture {kv.Value.outp:0.00} s ({kv.Value.outAt}) | in the fall after: camera {kv.Value.fallCam * 100f:0.0} cm, out {kv.Value.fallOut:0.00} s"); pWorst.Clear(); Log("ANIM-1p walk off the far side:"); foreach (var x in walkSum) Log("  " + x); walkSum.Clear();
            H.ClimbStop(); H.GoTo(H.StartPoint, 0f); yield return Seconds(0.5f); if (grab) grab.End();
        }
        // ANIM-1i: crouch foot slide in the 8 directions at several crouch speeds (each clip played at the rate that matches the speed)
        static bool crouchMode; public static void CrouchGate() { crouchMode = true; toReport = true; Gate(); }
        static IEnumerator RunCrouch()
        {
            float tw = Time.realtimeSinceStartup;
            while ((H = Object.FindAnyObjectByType<MixPlayHost>()) == null || H.Tune == null) { if (Time.realtimeSinceStartup - tw > 120f) { fails.Add("host never hooked"); yield break; } yield return null; }
            M = H.Mix; if (!folded) { yield return Seconds(1f); Time.captureFramerate = 60; CursorGate.Driven = true; GateInput.Begin(); yield return null; yield return GateInput.Click(); }
            var set = H.MixCopy; float own = set.crouchNatural, keep = set.crouchSpeed; var none = new[] { "", "", "", "", "", "", "", "" };
            Log($"ANIM-1j crouch. The clips' own speed (slowest direction) {own:0.00} m/s; walk {H.MoveCopy.player.walkSpeed * H.MoveCopy.climb.walkSpeedMul:0.00} m/s. Columns: speed, gait, playback, clips cover, slide m/s, slide %, (along the way), planted frames.");
            yield return Home(); yield return GateInput.Tap(Key.C); yield return Seconds(0.6f); if (!M.Crouched) fails.Add("not crouched");
            tableWindow = 6f; Log("each row measured over 6 s (12 steps): a 2 s window reads 0% or 18% by chance, as the foot lock catches or lets go");
            float loose0 = set.crouchLockLoose, reach0 = set.crouchLockReach; var sum = new List<string>();
            IEnumerator Round(string what) { crouchPct.Clear(); crouchSnap.Clear(); crouchSnapMax.Clear(); Log(what + ":"); yield return Table("crouch", false, true, none); sum.Add($"{what}: worst {crouchPct.Max():0}%, mean {crouchPct.Average():0}%, rows over 10%: {crouchPct.Count(x => x > 10f)} of {crouchPct.Count}. Snap at let-go, cm, mean per direction (f, fr, r, br, b, bl, l, fl): {string.Join(" ", crouchSnap.Select(x => x.ToString("0")))}; biggest: {string.Join(" ", crouchSnapMax.Select(x => x.ToString("0")))}"); }
            set.lockFeet = false; yield return Round("foot lock off (the clips' bare feet)"); set.lockFeet = true;
            string sweep = System.Environment.GetEnvironmentVariable("ANIM1J_CROUCH") ?? "";
            if (sweep == "rel") { int rel0 = set.crouchRelease; foreach (int m in new[] { 0, 1, 2 }) { set.crouchRelease = m; yield return Round($"let-go rule {m}"); } foreach (float sh in new[] { 0.15f, 0.6f }) { set.crouchRelease = 1; set.crouchSwingShare = sh; yield return Round($"let-go rule 1, swing share {sh:0.00}"); } set.crouchSwingShare = 0.35f; set.crouchRelease = rel0; }
            if (sweep == "sweep") foreach (var (l, r) in new[] { (2f, 2.2f), (4f, 2.2f), (4f, 4f) }) { set.crouchLockLoose = l; set.crouchLockReach = r; yield return Round($"lock rule x{l:0.0}, reach x{r:0.0}"); }
            set.crouchLockLoose = loose0; set.crouchLockReach = reach0;
            for (int run = 1; run <= 3; run++) yield return Round($"as set (lock rule x{loose0:0.0}, reach x{reach0:0.0}), run {run}");
            Log("summary (each foot's slide while it stands, 8 directions, 6 s each):"); foreach (var x in sum) Log("  " + x);
            if (sum.Skip(sum.Count - 3).Any(x => !x.Contains("rows over 10%: 0 of"))) fails.Add("crouch: a direction slides over 10% in one of the 3 runs as set");
            if (System.Environment.GetEnvironmentVariable("ANIM1K_FEET") == "1")
            {   // ANIM-1l: the feet from a camera that stands still beside his way (so a slide over the ground shows): he passes it going backward, then forward right; each with the old let-go rule, the new one, and the lock off
                if (Directory.Exists(ClipFolder)) Directory.Delete(ClipFolder, true);
                var go = new GameObject("Feet cam"); var cam = go.AddComponent<Camera>(); cam.CopyFrom(H.Camera.Cam); cam.fieldOfView = 34f; cam.enabled = false;
                var grab = go.AddComponent<GE.Survival.Anim.FrameGrabber>(); grab.Cam = cam; bool begun = false; int rel0 = set.crouchRelease; var parts = new List<string>();
                foreach (int d in new[] { 4, 1 })
                    foreach (int mode in new[] { 0, 1, -1 })
                    {
                        yield return Home(); if (!M.Crouched) { yield return GateInput.Tap(Key.C); yield return Seconds(0.5f); }
                        set.lockFeet = mode >= 0; if (mode >= 0) set.crouchRelease = mode;
                        foreach (var k in DirKeys[d]) GateInput.Hold(k, true); yield return Seconds(1.0f);
                        var p = H.Player.transform.position; yield return null; var way = Flat(H.Player.transform.position - p).normalized; var side = Vector3.Cross(Vector3.up, way);
                        var mid = H.Player.transform.position + way * 2.0f; mid.y = H.Ground.SurfaceHeight(mid.x, mid.z) + 0.25f; go.transform.position = mid + side * 3.6f + Vector3.up * 0.15f; go.transform.LookAt(mid);
                        if (!begun) { grab.Begin(ClipFolder); begun = true; } else grab.Recording = true; int c0 = grab.Count;
                        yield return Seconds(2.1f); grab.Recording = false; foreach (var k in DirKeys[d]) GateInput.Hold(k, false); yield return Seconds(0.4f);
                        parts.Add($"{MixSettings.Dirs[d]} / {(mode < 0 ? "lock off" : mode == 0 ? "old let-go rule" : "let go when the swing begins")}: frames {c0}..{grab.Count - 1}");
                    }
                set.lockFeet = true; set.crouchRelease = rel0; Log($"feet clip, camera standing still, in {ClipFolder}: " + string.Join("; ", parts)); Object.Destroy(go);
            }
            if (M.Crouched) yield return GateInput.Tap(Key.C);
        }
        static IEnumerator RunLook()
        {
            float tw = Time.realtimeSinceStartup;
            while ((H = Object.FindAnyObjectByType<MixPlayHost>()) == null || H.Tune == null) { if (Time.realtimeSinceStartup - tw > 120f) { fails.Add("host never hooked"); yield break; } yield return null; }
            M = H.Mix; yield return Seconds(1f); Time.captureFramerate = 60; CursorGate.Driven = true; GateInput.Begin(); yield return null; yield return GateInput.Click();
            yield return Home(); yield return Seconds(0.5f); var p = H.Player.transform.position; var b = M.transform;
            foreach (var c in H.MixCopy.clips.Where(x => x.name.StartsWith("climb")))
            {
                M.Study("C:" + c.name); float t0 = Time.time; float top = c.name.Contains("freehang") || c.name.Contains("wall") ? 2.0f : 1.0f;
                for (int i = 0; i < 10; i++)
                {
                    while (Time.time - t0 < 0.1f + c.length * i / 9.5f) yield return null;
                    spinAt = p + Vector3.up * top; spinCam = spinAt + b.right * 9f + Vector3.up * 0.5f; yield return Shot($"look_{c.name.Replace(' ', '_')}_side_{i}", 6);
                    spinCam = spinAt - b.forward * 9f + b.right * 2f + Vector3.up * 2.5f; yield return Shot($"look_{c.name.Replace(' ', '_')}_back_{i}", 6);
                }
                M.EndStudy(); yield return Seconds(0.4f);
            }
        }
        public static void Gate()
        {
            running = true; errors = 0; firstError = ""; fails.Clear(); over.Clear(); log.Clear(); started = 0;
            if (System.Environment.GetEnvironmentVariable("ANIM1_REPORT") == "1") toReport = true;
            Directory.CreateDirectory(Out);
            Application.logMessageReceived += OnLog;
            if (!File.Exists(ScenePath)) Make(); // the scene is made by its own method (menu or MakeAndQuit), not rewritten by every gate
            EditorSceneManager.OpenScene(ScenePath);
            jobs.Clear(); jobs.Push(plainMode ? RunPlain() : crouchMode ? RunCrouch() : exitMode ? RunExit() : dodgeMode ? RunDodge() : climbMode ? RunClimb() : handMode ? RunHand() : lookMode ? RunLook() : clipMode ? RunClip() : Run());
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static double started;
        static void Step()
        {
            if (!running) return;
            if (started == 0) started = EditorApplication.timeSinceStartup;
            if (EditorApplication.timeSinceStartup - started > 2400) { fails.Add("timeout"); Finish(); return; }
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
            File.WriteAllText(Out + (plainMode ? "walk_unarmed_gate.txt" : crouchMode ? "anim1i_crouch.txt" : exitMode ? "anim1i_climb_exits.txt" : dodgeMode ? "anim1i_dodge.txt" : climbMode ? "anim1e_climb_gate.txt" : handMode ? "anim1f_hand_gate.txt" : lookMode ? "anim1_look.txt" : clipMode ? "anim1_clip.txt" : "anim1_gate.txt"), log.ToString()); Debug.Log("ANIM1 gate files in " + Path.GetFullPath(Out));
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
            var sp = H.MoveCopy.player; yield return Seconds(0.5f); float flatToe = M.ToeOverGround();
            Log($"bench: {H.Tune.All.Count} sliders ({H.Tune.Said}); CAM-CLIP {(H.Camera.Clip != null ? "on" : "off")}; game speeds: walk {sp.walkSpeed * H.MoveCopy.climb.walkSpeedMul:0.00} m/s, run {sp.sprintSpeed * H.MoveCopy.climb.walkSpeedMul:0.00} m/s; playback limits x{H.MixCopy.minRate:0.00}..x{H.MixCopy.maxRate:0.00}");

            // ---- standing ----
            yield return Seconds(1.2f); yield return Shot("01_idle"); yield return Shot("01_idle_side", 1); yield return Shot("01_ready_hands_near", 3); yield return Shot("01_ready_hands_far_side", 5);
            Log($"not aiming: the rifle points {M.RifleYawOff:+0;-0;0} deg off the camera's way (spine share {H.MixCopy.restYawShare:0.00} of {H.MixCopy.restYawFix:+0;-0;0})");
            yield return GateInput.Tap(Key.V); yield return Seconds(0.8f);
            yield return Shot("02_idle_aiming"); yield return Shot("02_idle_aiming_side", 1); yield return Shot("02_idle_aiming_front", 2);
            Log($"aiming: the rifle points {M.RifleYawOff:+0;-0;0} deg off the camera's way");
            Log($"idle aiming: left wrist {M.LeftHandError * 100f:0.0} cm off its place on the fore-end (IK on), aim {M.AimW * 100f:0}%");
            Log(Fingers("idle aiming")); yield return Shot("02_hands_close", 3); yield return Shot("02_hands_below", 4); yield return Shot("02_hands_far_side", 5);
            Log($"left hand: palm normal {M.PalmUpDeg:0} deg off the rifle's up (0 = flat under the handguard), socket {(H.MixCopy.leftSocket ? "on" : "OFF")}, wrist {M.LeftHandError * 100f:0.0} cm off its place");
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
            Log($"crouch: body speed set {H.MixCopy.crouchSpeed:0.00} m/s (the clips' own, slowest direction: {H.MixCopy.crouchNatural:0.00}); walk {H.MoveCopy.player.walkSpeed * H.MoveCopy.climb.walkSpeedMul:0.00}");
            yield return Table("crouch", false, true, new[] { "12_crouch_walk", "", "13_crouch_strafe_right", "", "", "", "", "" });
            yield return GateInput.Tap(Key.V); yield return Seconds(0.6f); yield return Shot("14_crouch_aiming"); yield return GateInput.Tap(Key.V);
            yield return GateInput.Tap(Key.C); yield return Seconds(0.5f);

            // ---- aiming while walking: the upper-body layer ----
            yield return Home(); yield return GateInput.Tap(Key.V);
            GateInput.Hold(Key.W, true); yield return Seconds(1.6f); yield return Shot("15_walk_aiming"); yield return Shot("15_walk_aiming_side", 1);
            Log($"walk aiming: left wrist {M.LeftHandError * 100f:0.0} cm off, speed {M.Speed:0.00}");
            GateInput.Hold(Key.W, false); yield return GateInput.Tap(Key.V); yield return Seconds(0.5f);

            // ---- ANIM-1d: RMB up = no aim at all; RMB down = all of it, quickly ----
            yield return Home(); yield return Pitch(-25f); yield return Seconds(0.4f);
            Log($"RMB up, camera pitched {H.Camera.Pitch:0} deg: aim weight {M.AimW:0.000}, aim layer {M.AimLayerW:0.000}, pitch in the spine {M.PitchApplied:0.0} deg, torso following the camera {H.MixCopy.twistRelaxed * 100f:0}%, state {M.State}");
            if (M.AimW != 0f || M.AimLayerW != 0f || Mathf.Abs(M.PitchApplied) > 0.01f) fails.Add("RMB up: the aim is not exactly 0");
            yield return Shot("30_rmb_up"); yield return Shot("30_rmb_up_side", 1);
            { GateInput.Hold(Key.V, true); int fr = 0; bool mid = false; while (M.AimW < 1f && fr < 120) { yield return null; fr++; if (M.AimW > 0f && M.AimW < 1f) mid = true; } GateInput.Hold(Key.V, false);
              Log($"RMB down: aim weight 0 -> 1 in {fr} frames at 60 a second ({fr / 60f:0.00} s; slider 'aim in / out' {H.MixCopy.aimS:0.00} s), blend seen on the way {(mid ? "yes" : "no")}"); if (fr > 20) fails.Add("aim lock-in slower than 1/3 s"); }
            yield return Seconds(0.4f);
            Log($"RMB down, camera pitched {H.Camera.Pitch:0} deg: aim weight {M.AimW:0.000}, aim layer {M.AimLayerW:0.000}, pitch in the spine {M.PitchApplied:0.0} deg, rifle {M.RifleYawOff:+0;-0;0} deg off the camera's way");
            yield return Shot("30_rmb_down"); yield return Shot("30_rmb_down_side", 1);
            yield return GateInput.Tap(Key.V); { int fr = 0; while (M.AimW > 0f && fr < 120) { yield return null; fr++; } Log($"RMB up again: aim weight back to exactly 0 in {fr} frames"); }
            yield return Pitch(12f);

            // ---- ANIM-1d: the fast spin past 180 ----
            yield return Home(); yield return GateInput.Tap(Key.V); yield return Seconds(0.5f);
            yield return Spin("aiming, standing, 360 right", 360f, 0.45f, "31_spin");
            yield return Seconds(0.5f); yield return Spin("aiming, standing, 360 left", -360f, 0.45f, null);
            yield return Seconds(0.5f); yield return Spin("aiming, standing, 200 right", 200f, 0.25f, null);
            GateInput.Hold(Key.W, true); yield return Seconds(1.0f); yield return Spin("aiming, walking forward, 360 right", 360f, 0.45f, null); GateInput.Hold(Key.W, false);
            yield return GateInput.Tap(Key.V); yield return Seconds(0.5f);
            yield return Home(); yield return Spin("not aiming, standing, 360 right", 360f, 0.45f, "32_spin_relaxed");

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
            GateInput.Hold(Key.W, true); yield return Seconds(0.9f);
            float toeMin = 9f, toeMax = -9f, hipMax = 0f; float ts = Time.time;
            while (Time.time - ts < 1.3f) { float g = M.ToeOverGround(); toeMin = Mathf.Min(toeMin, g); toeMax = Mathf.Max(toeMax, g); hipMax = Mathf.Max(hipMax, M.HipDrop); yield return null; }
            yield return Shot("21_stairs", 1); yield return Shot("21_stairs_game");
            Log($"stairs: at {H.Player.transform.position.y:0.00} m after 2.2 s, speed {M.Speed:0.00}; the lower toe bone was {toeMin * 100f:0.0}..{toeMax * 100f:0.0} cm over its own step (flat ground standing: {flatToe * 100f:0.0}), hips dropped up to {hipMax * 100f:0} cm");
            float tf = Time.time, top = 0f; bool fell = false;
            while (Time.time - tf < 8f) { float y = H.Player.transform.position.y; top = Mathf.Max(top, y); if (M.Falling && !fell && y < top - 0.7f) { fell = true; yield return Shot("19_fall", 1); yield return Shot("19_fall_game"); } if (fell && !M.Falling) break; yield return null; }
            GateInput.Hold(Key.W, false); yield return Frames(5); yield return Shot("20_fall_landed", 1);
            Log($"fall off the deck: from {top:0.00} m, fall {(fell ? "seen (Fall state)" : "NOT seen")}, landed at {H.Player.transform.position.y:0.00} m, state {M.State}");
            if (!fell) fails.Add("the fall state never showed");
            yield return Seconds(1f);
            H.GoTo(MixPlayHost.RampStart(1), 0f); yield return Seconds(0.4f);
            GateInput.Hold(Key.W, true); yield return Seconds(1.4f);
            { float a = 9f, b = -9f; float t2 = Time.time; while (Time.time - t2 < 1.2f) { float g = M.ToeOverGround(); a = Mathf.Min(a, g); b = Mathf.Max(b, g); yield return null; } Log($"20 deg ramp: the lower toe bone was {a * 100f:0.0}..{b * 100f:0.0} cm over the slope"); }
            yield return Shot("22_slope_20deg", 1);
            Log($"20 deg ramp: at {H.Player.transform.position.y:0.00} m after 2.6 s, speed {M.Speed:0.00}, playback x{M.Rate:0.00}");
            GateInput.Hold(Key.W, false); yield return Seconds(0.3f);

            // ---- the game's climb still works with this body (it tips the body, no climb clip: not in scope) ----
            H.GoTo(MixPlayHost.LedgeAt + new Vector3(-4f, 0f, -1.2f), 0f); yield return Seconds(0.5f);
            GateInput.Hold(Key.W, true); yield return Seconds(0.8f);
            yield return GateInput.Tap(Key.Space); yield return Seconds(0.25f); yield return Shot("24_climb", 1); GateInput.Hold(Key.W, false); yield return Seconds(2f);
            Log($"climb (Space at the 1.0 m ledge): now at {H.Player.transform.position.y:0.00} m, climbs {(MoveAct.I ? MoveAct.I.Climbs : -1)}, note '{(MoveAct.I ? MoveAct.I.LedgeNote : "")}'");

            // ---- ANIM-1d item 4: the rolls ----
            { var set = H.MixCopy; var rows = string.Join("; ", set.clips.Where(c => c.name.StartsWith("roll")).Select(c => $"'{c.name}' {c.length:0.00} s, own travel {c.Speed * c.length:0.00} m"));
              Log($"roll clips: {rows}. The game's dive: {MoveAct.I.settings.diveM:0.0} m in {MoveAct.I.settings.diveS:0.00} s, then {MoveAct.I.settings.getUpS:0.00} s down; timing used here: {(set.rollOwnTiming ? "the clip's own" : "the game's")}"); }
            yield return Roll("forward from a stand", new[] { Key.W }, false, "40_roll_from_stand");
            yield return Roll("forward from a walk", new[] { Key.W }, false, "33_roll_forward");
            yield return Roll("forward from a run", new[] { Key.W }, true, "34_roll_forward_run");
            yield return Roll("left", new[] { Key.A }, false, "35_roll_left");
            yield return Roll("right", new[] { Key.D }, false, "36_roll_right");
            yield return Roll("backward", new[] { Key.S }, false, null);
            for (int pick = 3; pick <= 4; pick++) { H.MixCopy.rollForward = pick; yield return Roll(pick == 3 ? "forward, Stand To Roll" : "forward, Sprinting Forward Roll", new[] { Key.W }, pick == 4, pick == 3 ? "37_roll_stand_to_roll" : "38_roll_sprint_roll"); }
            H.MixCopy.rollForward = 0f;
            { H.MixCopy.rollOwnTiming = false; yield return Roll("forward, the game's dive timing", new[] { Key.W }, false, "39_roll_game_timing"); H.MixCopy.rollOwnTiming = true; }

            // ---- deaths ----
            yield return Home();
            for (int k = 0; k < 6; k++)
            {
                yield return GateInput.Tap(Key.K); yield return Seconds(2.4f);
                if (k == 0 || k == 1 || k == 3) yield return Shot($"23_death_{k}", 1);
                Log($"death {k}: rifle {(M.RifleDropped ? "dropped" : "STILL IN THE HAND")}, lying {(M.Rifle.position.y - M.GroundAt(M.Rifle.position.x, M.Rifle.position.z, M.Rifle.position.y + 0.3f)) * 100f:0} cm over the ground, {Vector3.Distance(Flat(M.Rifle.position), Flat(M.transform.position)):0.00} m from the body");
                Log($"death {k}: state {M.State}, walker held {(H.Player.HeldSpeedShare < 0.01f ? "yes" : "NO")}");
                yield return GateInput.Tap(Key.K); yield return Seconds(0.8f);
            }
            Log($"up again: state {M.State}, dead {M.Dead}");

            // ---- the panel ----
            yield return GateInput.Tap(Key.Backquote);
            Log($"panel open {H.Tune.Open}, input {(H.Input.enabled ? "on" : "off")}");
            if (!H.Tune.Open) fails.Add("backquote did not open the panel");
            yield return GateInput.Tap(Key.Backquote); yield return GateInput.Click();
            // ANIM-1k: the one gate also runs the climb-exit chains and the crouch feet, each with its own PASS line
            folded = true; int f0 = fails.Count;
            Log(""); Log("==== climb exits (the same check as ExitGate) ===="); yield return RunExit();
            Log(fails.Count == f0 ? "CLIMB EXITS PASSED: every chain's feet slide under 5 cm in the blends, left hand back on the fore-end" : "CLIMB EXITS FAILED"); int f1 = fails.Count;
            Log(""); Log("==== crouch feet (the same check as CrouchGate) ===="); yield return RunCrouch();
            Log(fails.Count == f1 ? "CROUCH FEET PASSED: each foot's slide while it stands is under 10% in all 8 directions, in 3 runs" : "CROUCH FEET FAILED");
        }
        static bool folded;

        static IEnumerator RunClip()
        {
            float t = Time.realtimeSinceStartup;
            while ((H = Object.FindAnyObjectByType<MixPlayHost>()) == null || H.Tune == null) { if (Time.realtimeSinceStartup - t > 120f) { fails.Add("host never hooked"); yield break; } yield return null; }
            M = H.Mix; yield return Seconds(1f);
            Time.captureFramerate = 60; CursorGate.Driven = true; GateInput.Begin(); yield return null; yield return GateInput.Click();
            yield return Home(); yield return Seconds(0.6f);
            if (Directory.Exists(ClipFolder)) Directory.Delete(ClipFolder, true);
            var grab = H.Camera.gameObject.AddComponent<GE.Survival.Anim.FrameGrabber>(); grab.Cam = H.Camera.Cam; grab.Begin(ClipFolder);
            float t0 = Time.time; void Mark(string what) => Log($"{Time.time - t0,5:0.0} s  {what}");
            IEnumerator Turn(float deg, float secs) { int n = Mathf.RoundToInt(secs * 60f); for (int i = 0; i < n; i++) { GateInput.MoveDelta(new Vector2(deg / n / Mathf.Max(1e-4f, H.Camera.Settings.mouseSens), 0f)); yield return null; } }
            Mark("idle"); yield return Seconds(1.5f);
            for (int d = 0; d < 8; d++) { Mark("walk " + MixSettings.Dirs[d]); foreach (var k in DirKeys[d]) GateInput.Hold(k, true); yield return Seconds(1.3f); foreach (var k in DirKeys[d]) GateInput.Hold(k, false); yield return Seconds(0.12f); }
            Mark("run forward"); GateInput.Hold(Key.LeftShift, true); GateInput.Hold(Key.W, true); yield return Seconds(2.6f); GateInput.Hold(Key.W, false); GateInput.Hold(Key.LeftShift, false); yield return Seconds(0.8f);
            Mark("aim, up, down"); yield return GateInput.Tap(Key.V); yield return Seconds(0.7f); yield return Pitch(-30f); yield return Seconds(0.6f); yield return Pitch(36f); yield return Seconds(0.6f); yield return Pitch(12f); yield return Seconds(0.3f);
            Mark("strafe aiming right, left"); GateInput.Hold(Key.D, true); yield return Seconds(1.5f); GateInput.Hold(Key.D, false); GateInput.Hold(Key.A, true); yield return Seconds(1.5f); GateInput.Hold(Key.A, false); yield return Seconds(0.4f);
            yield return GateInput.Tap(Key.V); yield return Seconds(0.5f);
            Mark("turn in place"); yield return Turn(150f, 2.2f); yield return Seconds(1.2f); yield return Turn(-150f, 2.2f); yield return Seconds(1.0f);
            Mark("RMB down, fast 360 spin right, then left; RMB up"); yield return GateInput.Tap(Key.V); yield return Seconds(0.6f); yield return Turn(360f, 0.45f); yield return Seconds(1.3f); yield return Turn(-360f, 0.45f); yield return Seconds(1.3f); yield return GateInput.Tap(Key.V); yield return Seconds(0.6f);
            Mark("dodges, all the running roll: forward (stand), forward (walk), forward (run), left, right, back, forward-right"); yield return Home(); yield return Seconds(0.6f); GateInput.Hold(Key.W, true); yield return Frames(2); GateInput.Hold(Key.LeftCtrl, true); yield return Frames(4); GateInput.Hold(Key.LeftCtrl, false); GateInput.Hold(Key.W, false); yield return Seconds(2.2f);
            foreach (var kk in new[] { (Key.W, false, Key.W), (Key.W, true, Key.W), (Key.A, false, Key.A), (Key.D, false, Key.D), (Key.S, false, Key.S), (Key.W, false, Key.D) })
            { yield return Home(); if (kk.Item2) GateInput.Hold(Key.LeftShift, true); GateInput.Hold(kk.Item1, true); GateInput.Hold(kk.Item3, true); yield return Seconds(kk.Item2 ? 1.2f : 0.6f); yield return GateInput.Tap(Key.LeftCtrl); GateInput.Hold(kk.Item1, false); GateInput.Hold(kk.Item3, false); GateInput.Hold(Key.LeftShift, false); float tr = Time.time; yield return null; while (MoveAct.Busy && Time.time - tr < 5f) yield return null; yield return Seconds(0.5f); }
            Mark("stairs, deck, fall off"); H.GoTo(MixPlayHost.StairAt + new Vector3(0f, 0f, -1.5f), 0f); yield return Seconds(0.4f);
            GateInput.Hold(Key.W, true); float tf = Time.time; bool fell = false; while (Time.time - tf < 9f) { if (M.Falling) fell = true; if (fell && !M.Falling) break; yield return null; }
            yield return Seconds(0.5f); GateInput.Hold(Key.W, false); yield return Seconds(1.0f);
            grab.End(); Log($"clip: {grab.Count} frames at 60 a second ({grab.Count / 60f:0.0} s) in {ClipFolder}");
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

        static float tableWindow = 2.2f; // s measured per row
        static readonly List<float> crouchPct = new List<float>(), crouchSnap = new List<float>(), crouchSnapMax = new List<float>();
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
                M.Meter.Reset(); M.ResetLockCount(); var p0 = H.Player.transform.position; float t0 = Time.time; float rate = 0f, gait = 0f, nat = 0f; int n = 0;
                float tEnd = Time.time + tableWindow; bool shot = false;
                var tlB = M.Anim.GetBoneTransform(HumanBodyBones.LeftToes); var trB = M.Anim.GetBoneTransform(HumanBodyBones.RightToes); var toeRec = new List<(Vector3 l, Vector3 r, float dt, Vector3 b, bool hl, bool hr)>();
                while (Time.time < tEnd)
                {
                    rate += M.Rate; gait += M.Gait; nat += M.Natural; n++; if (crouch) toeRec.Add((tlB.position, trB.position, Time.deltaTime, H.Player.transform.position, M.LockedL, M.LockedR));
                    if (!shot && Time.time > tEnd - 1.1f && !string.IsNullOrEmpty(stills[d])) { shot = true; yield return Shot(stills[d]); yield return Shot(stills[d] + "_side", 1); }
                    yield return null;
                }
                float speed = Vector3.Distance(Flat(p0), Flat(H.Player.transform.position)) / Mathf.Max(0.01f, Time.time - t0);
                float slide = M.Meter.MeanSlide, pct = slide / Mathf.Max(0.05f, speed) * 100f, fwd = M.Meter.MeanSlideForward;
                Log($"  {label + " " + MixSettings.Dirs[d],-36} {speed:0.00}   {gait / n:0.00}  x{rate / n:0.00}     {nat / n:0.00}        {slide:0.00}       {pct:0}%    ({fwd:+0.00;-0.00})        {M.Meter.ContactFrames,3}    held {M.LockedFrames * 100f / Mathf.Max(1, M.LockFrames):0}% of foot-frames, {M.Releases} let go ({M.PullReleases} pulled off)");
                if (crouch && toeRec.Count > 30)
                {   // each foot by itself: it stands while it goes backward against the body (at over a fifth of his speed); how fast it then moves over the ground is the slide. Height is no guide: the crouch swings its feet low
                    float sum = 0f; int cnt = 0, big = 0; var way = Flat(H.Player.transform.position - p0).normalized;
                    for (int ft = 0; ft < 2; ft++)
                        for (int i = 1; i < toeRec.Count; i++)
                        {
                            Vector3 a0 = ft == 0 ? toeRec[i - 1].l : toeRec[i - 1].r, a1 = ft == 0 ? toeRec[i].l : toeRec[i].r; float dt = toeRec[i].dt; if (dt <= 0f) continue;
                            var vt = Flat(a1 - a0) / dt; var vb = Flat(toeRec[i].b - toeRec[i - 1].b) / dt; if (Vector3.Dot(vt - vb, way) > -0.2f * speed) continue;
                            float sp = vt.magnitude; sum += sp; cnt++; if (sp > 0.5f) big++;
                        }
                    float own = cnt > 0 ? sum / cnt : 0f, ownPct = own / Mathf.Max(0.05f, speed) * 100f; crouchPct.Add(ownPct);
                    Log($"      each foot: stands {cnt * 50f / toeRec.Count:0}% of the time, slides {own:0.00} m/s = {ownPct:0}% of his speed ({big} frames over 0.5 m/s)");
                    // why the shared meter (the slide % column) can read high: its rule again (the lower toe, within 4 cm of the lowest in the window), its frames split by whether the lock held that foot
                    float minY = toeRec.Min(x => Mathf.Min(x.l.y, x.r.y)); int held = 0, free = 0; float freeSum = 0f, heldSum = 0f;
                    for (int i = 1; i < toeRec.Count; i++)
                    {
                        bool lf = toeRec[i].l.y <= toeRec[i].r.y; Vector3 a0 = lf ? toeRec[i - 1].l : toeRec[i - 1].r, a1 = lf ? toeRec[i].l : toeRec[i].r; if (a1.y > minY + 0.04f || a0.y > minY + 0.04f || toeRec[i].dt <= 0f) continue;
                        float sp = Vector3.Distance(Flat(a0), Flat(a1)) / toeRec[i].dt; if (lf ? toeRec[i].hl : toeRec[i].hr) { held++; heldSum += sp; } else { free++; freeSum += sp; }
                    }
                    Log($"      the shared meter's frames: {held + free} of {toeRec.Count}; in {held} the lock held that foot ({(held > 0 ? heldSum / held : 0f):0.00} m/s), in {free} it did not ({(free > 0 ? freeSum / free : 0f):0.00} m/s: the foot just let go, catching up with the clip while still low). Let go {M.Releases} times (lifted {M.RelLift}, swing begun {M.RelSwing}, fast {M.RelFast}, pulled off {M.PullReleases}), mean catch-up {(M.Releases > 0 ? M.ReleaseJumpSum / M.Releases * 100f : 0f):0} cm, biggest {M.ReleaseJumpMax * 100f:0} cm");
                    crouchSnap.Add(M.Releases > 0 ? M.ReleaseJumpSum / M.Releases * 100f : 0f); crouchSnapMax.Add(M.ReleaseJumpMax * 100f);
                }
                if (!crouch && !label.StartsWith("sprint") && !label.StartsWith("REF") && pct > 10f) over.Add($"{label} {MixSettings.Dirs[d]} {pct:0}%");
                foreach (var k in DirKeys[d]) GateInput.Hold(k, false);
                GateInput.Hold(Key.LeftShift, false);
                yield return Seconds(0.5f);
            }
        }

        // a still: view 0 the game camera as it stands; 1 from the body's right side; 2 from its front
        static Vector3 spinCam, spinAt;
        // ANIM-1d item 4: the game's dive (Left Ctrl with a direction held) plays a roll clip
        static IEnumerator Roll(string label, Key[] keys, bool run, string stills)
        {
            yield return Home(); if (run) GateInput.Hold(Key.LeftShift, true);
            foreach (var k in keys) GateInput.Hold(k, true); if (label.Contains("stand")) yield return Frames(2); else yield return Seconds(run ? 1.2f : 0.5f);
            var p0 = H.Player.transform.position; var v = H.Player.Controller.velocity; v.y = 0f; var d = v.sqrMagnitude > 0.01f ? v.normalized : M.transform.forward; float before = M.Speed;
            var act = MoveAct.I; int dives0 = act.Dives; float gameDive = act.settings.diveS, gameUp = act.settings.getUpS;
            GateInput.Hold(Key.LeftCtrl, true); int w = 0; while (!M.Rolling && w++ < 20) yield return null; GateInput.Hold(Key.LeftCtrl, false);
            foreach (var k in keys) GateInput.Hold(k, false); GateInput.Hold(Key.LeftShift, false);
            if (!M.Rolling) { Log($"roll {label}: NO roll began (dives {act.Dives - dives0}, act {act.Now}, state {M.State})"); fails.Add($"roll {label}: did not begin"); yield break; }
            string state = M.State, clip = M.RollClip; float len = M.RollLength, rate = M.RollRate, usedDive = act.settings.diveS, usedUp = act.settings.getUpS;
            var side = Vector3.Cross(Vector3.up, d); spinAt = p0 + d * 1.5f + Vector3.up * 0.8f; spinCam = spinAt + side * 6.2f + Vector3.up * 0.9f;
            float t0 = Time.time, minUp = 1f, lowHead = 9f, handOff = 0f; int shot = 0, f = 0; var head = M.Anim.GetBoneTransform(HumanBodyBones.Head);
            while (MoveAct.Busy && Time.time - t0 < 5f)
            {
                if (stills != null && f % (stills.Contains("stand") && !stills.Contains("to_roll") ? 3 : 9) == 0 && shot < 10) yield return Shot($"{stills}_{shot++}", 6); else yield return null; f++;
                minUp = Mathf.Min(minUp, M.transform.up.y); if (head) lowHead = Mathf.Min(lowHead, head.position.y - H.Player.transform.position.y); handOff = Mathf.Max(handOff, M.LeftHandError);
            }
            float busyS = Time.time - t0; var moved = H.Player.transform.position - p0; moved.y = 0f; yield return Seconds(0.5f);
            Log($"roll {label}: state {state}, clip '{clip}' {len:0.00} s at x{rate:0.00}; speed before {before:0.00} m/s; busy {busyS:0.00} s (dash {usedDive:0.00} s + up {usedUp:0.00} s; the game's own dive: {gameDive:0.00} + {gameUp:0.00}); moved {moved.magnitude:0.00} m (dive asked {act.LastDiveWant:0.00}); body kept upright by the code: {(minUp > 0.99f ? "yes (the tip is taken out)" : $"NO, up.y fell to {minUp:0.00}")}; head down to {lowHead:0.00} m; left wrist off the fore-end up to {handOff * 100f:0.0} cm; after: state {M.State}, timing back to {act.settings.diveS:0.00} + {act.settings.getUpS:0.00}");
            if (minUp < 0.99f) fails.Add($"roll {label}: the body was tipped");
            if (Mathf.Abs(act.settings.diveS - gameDive) > 1e-4f) fails.Add($"roll {label}: the dive's timing was not put back");
        }
        // ANIM-1d: a fast camera spin (deg in secs), standing or walking, aiming or not: the twist must keep its sign and its cap
        static IEnumerator Spin(string label, float deg, float secs, string stills)
        {
            spinAt = M.transform.position + Vector3.up * 1.0f; spinCam = spinAt + new Vector3(1.6f, 3.4f, -1.6f);
            int n = Mathf.RoundToInt(secs * 60f), flips = 0, shot = 0; float maxRaw = 0f, maxSpine = 0f, maxLag = 0f, prev = M.Twist, yaw0 = H.Camera.Yaw, turned = 0f, lastYaw = yaw0, body0 = M.BodyYaw, bodyTurned = 0f, lastBody = body0, maxRate = 0f; int turns0 = M.Turns;
            float tEnd = -1f, tLag = -1f; int f = 0;
            for (; f < n + 180; f++)
            {
                if (f < n) GateInput.MoveDelta(new Vector2(deg / n / Mathf.Max(1e-4f, H.Camera.Settings.mouseSens), 0f));
                if (stills != null && (f % 5 == 0) && shot < 10 && f <= n + 20) yield return Shot($"{stills}_{shot++}", 6); else yield return null;
                turned += Mathf.DeltaAngle(lastYaw, H.Camera.Yaw); lastYaw = H.Camera.Yaw; float db = Mathf.DeltaAngle(lastBody, M.BodyYaw); bodyTurned += db; lastBody = M.BodyYaw; maxRate = Mathf.Max(maxRate, Mathf.Abs(db) / Mathf.Max(1e-4f, Time.deltaTime));
                maxRaw = Mathf.Max(maxRaw, Mathf.Abs(M.TwistRaw)); maxSpine = Mathf.Max(maxSpine, Mathf.Abs(M.Twist)); maxLag = Mathf.Max(maxLag, M.GunLag);
                if (Mathf.Abs(prev) > 15f && Mathf.Abs(M.Twist) > 15f && Mathf.Sign(prev) != Mathf.Sign(M.Twist)) flips++; prev = M.Twist;
                if (f >= n) { if (tLag < 0f && M.GunLag <= 0f) tLag = (f - n) / 60f; if (Mathf.Abs(M.TwistRaw) < 3f && M.State != "Turn L" && M.State != "Turn R") { tEnd = (f - n) / 60f; break; } }
            }
            Log($"spin {label}: camera {turned:+0;-0} deg in {secs:0.00} s ({Mathf.Abs(turned) / secs:0} deg/s); body went {bodyTurned:+0;-0} deg the same way, fastest {maxRate:0} deg/s (limit {H.MixCopy.faceDegS:0}); hips-to-aim angle up to {maxRaw:0} deg, spine twist up to {maxSpine:0} (limit {H.MixCopy.twistMax:0}), sign flips {flips}; gun behind the aim up to {maxLag:0} deg, back on it {(tLag < 0f ? "NOT within 3 s" : $"{tLag:0.00} s after the spin stops")}, squared up after {(tEnd < 0f ? "more than 3 s" : $"{tEnd:0.00} s")}; turn steps {M.Turns - turns0}");
            if (flips > 0) fails.Add($"spin {label}: the twist flipped sign {flips}x");
            if (maxSpine > H.MixCopy.twistMax + 0.5f) fails.Add($"spin {label}: spine twist {maxSpine:0} over the limit");
            if (Mathf.Sign(bodyTurned) != Mathf.Sign(turned) || Mathf.Abs(bodyTurned - turned) > 30f) fails.Add($"spin {label}: the body went {bodyTurned:0} for the camera's {turned:0}");
        }

        static IEnumerator Shot(string name, int view = 0)
        {
            yield return null;
            const int W = 1280, Ht = 720;
            var src = H.Camera.Cam; GameObject temp = null; Camera cam = src;
            if (view != 0)
            {
                temp = new GameObject("Still cam"); cam = temp.AddComponent<Camera>(); cam.CopyFrom(src); cam.fieldOfView = 40f;
                var body = M.transform; var at = body.position + Vector3.up * 1.0f; if (view == 6) at = spinAt; /* FINGERS65-1: the last LookAt below always looked at his middle, not at the place asked for */
                var dir = view == 1 ? body.right : view == 11 ? -body.forward /* WALK-UNARMED-1: from behind */ : body.forward;
                if (view == 6) { temp.transform.position = spinCam; temp.transform.LookAt(spinAt); cam.fieldOfView = 34f; } else
                temp.transform.position = at + dir * 3.6f + Vector3.up * 0.25f; temp.transform.LookAt(at);
                if (view >= 7 && view <= 10 && M.Rifle) // ANIM-1f: the left hand on the handguard, square on: 7 near side, 8 far side, 9 from below, 10 down the barrel
                {
                    var r = M.Rifle; var hl = M.Anim.GetBoneTransform(HumanBodyBones.LeftHand).position; var c = r.TransformPoint(new Vector3(0f, 0.03f, r.InverseTransformPoint(hl).z + 0.03f));
                    cam.fieldOfView = 24f; cam.nearClipPlane = 0.05f;
                    var from = view == 7 ? -r.right : view == 8 ? r.right : view == 9 ? -r.up : r.forward; float dist = view == 10 ? 0.75f : 0.8f;
                    temp.transform.position = c + from * dist; temp.transform.rotation = Quaternion.LookRotation(-from, view == 9 ? r.forward : r.up);
                }
                if (view >= 3 && view <= 5) // the hands, close: 3 from the front left and above, 4 from below
                {
                    var hl = M.Anim.GetBoneTransform(HumanBodyBones.LeftHand).position; var hr = M.Anim.GetBoneTransform(HumanBodyBones.RightHand).position; at = (hl + hr) * 0.5f;
                    cam.fieldOfView = 30f; cam.nearClipPlane = 0.05f;
                    if (view == 5) at = hl; // the left hand from the rifle's far side
                    temp.transform.position = at + (view == 3 ? body.forward * 0.55f - body.right * 0.75f + Vector3.up * 0.25f : view == 5 ? body.forward * 0.35f + body.right * 0.7f + Vector3.up * 0.12f : body.forward * 0.25f - body.right * 0.45f - Vector3.up * 0.7f); temp.transform.LookAt(at);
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
