using System.Collections;
using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Dig2;
using GE.Survival.Move;
using GE.Survival.One;
using GE.Survival.Snow;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.FireScene.EditorTools
{
    // STAM-1 look (Lead 12-14), windowed Play, fixed 1/30 s frames: Survival_Night1 at the game follow camera, HUD in frame.
    //  B. each body ("B no pack", "Mannequin"): standing (behind, three-quarter front), walking, night standing + walking with the
    //     lamp at the shoulder (handIK off), one mid axe swing.
    //  C. the clip (every frame to Logs/stam1_frames/, 30 fps = real speed): walk, run to empty, forced walk, rest by the fire,
    //     a few swings; stills of the bar inside it: full, half after a run, exhausted (red), and capped by cold (shaded part).
    // Every line logged starts STAM1LOOK.
    //   -executeMethod GE.Survival.FireScene.EditorTools.Stam1Look.RunAndQuit
    public static class Stam1Look
    {
        static readonly string Dir = System.Environment.GetEnvironmentVariable("PROBE_OUT") ?? "../reports/playtest/2026-12-14_stam1/";
        const string FramesDir = "Logs/stam1_frames/";
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static bool running, filming; static double t0; static int errors, clipN;
        static readonly List<string> results = new List<string>(); static string still; static Grabber grab;
        static OneRig O => Object.FindAnyObjectByType<OneRig>();
        static WoodFireRig R => Object.FindAnyObjectByType<WoodFireRig>();

        [MenuItem("Survival/STAM-1 look (bodies, bar, clip)")]
        public static void Run()
        {
            if (EditorApplication.isPlaying) { Debug.LogError("STAM1LOOK: stop Play first"); return; }
            running = true; filming = false; errors = 0; clipN = 0; results.Clear(); still = null;
            System.IO.Directory.CreateDirectory(Dir); foreach (var f in System.IO.Directory.GetFiles(Dir, "*.png")) System.IO.File.Delete(f);
            System.IO.Directory.CreateDirectory(FramesDir); foreach (var f in System.IO.Directory.GetFiles(FramesDir)) System.IO.File.Delete(f);
            Application.logMessageReceived += OnLog;
            EditorSceneManager.OpenScene(NightSceneTools.ScenePath);
            jobs.Clear(); jobs.Push(Look()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step; GateRun.Begin(); EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        public static void RunAndQuit() { Run(); EditorApplication.update += QuitWhenDone; }
        static void QuitWhenDone() { if (running || EditorApplication.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode) return; EditorApplication.update -= QuitWhenDone; EditorApplication.Exit(errors == 0 ? 0 : 1); }
        static void OnLog(string msg, string stack, LogType type) { if (type == LogType.Error || type == LogType.Exception) { errors++; if (errors < 6) results.Add("error: " + msg); } }
        static void Log(string s) { results.Add(s); Debug.Log("STAM1LOOK " + s); }
        static void Done(string why)
        {
            running = false; filming = false; EditorApplication.update -= Step; Application.logMessageReceived -= OnLog; Time.captureDeltaTime = 0f; Time.timeScale = 1f; GateRun.End();
            string verdict = $"STAM1LOOK done ({why}), errors {errors}, clip frames {clipN}";
            results.Insert(0, verdict);
            try { System.IO.File.WriteAllText(Dir + "look.txt", string.Join("\n", results)); } catch { }
            Debug.Log(verdict + "\n" + string.Join("\n", results));
            EditorApplication.isPlaying = false;
        }
        static void Step()
        {
            if (!running) return;
            if (EditorApplication.timeSinceStartup - t0 > 1500) { Done("timeout"); return; }
            if (!EditorApplication.isPlaying) return;
            try { while (jobs.Count > 0) { var top = jobs.Peek(); if (top.MoveNext()) { if (top.Current is IEnumerator inner) { jobs.Push(inner); continue; } break; } jobs.Pop(); } if (jobs.Count == 0) Done("done"); }
            catch (System.Exception e) { Debug.LogException(e); Done("exception"); }
        }
        static IEnumerator Frames(int n) { int f = Time.frameCount + n; while (Time.frameCount < f) yield return null; }
        static IEnumerator Shot(string name, string note) { yield return Frames(2); float ts = Time.timeScale; Time.timeScale = 0f; still = name; while (still != null) yield return null; Time.timeScale = ts; Log($"still {name}: {note}"); }
        static void EndOfFrame()
        {
            if (!running || !Application.isPlaying) return;
            if (still != null)
            {
                var shot = ScreenCapture.CaptureScreenshotAsTexture(); if (!shot) return;
                System.IO.File.WriteAllBytes(Dir + still + ".png", shot.EncodeToPNG()); Object.DestroyImmediate(shot); still = null; return;
            }
            if (!filming) return;
            var f = ScreenCapture.CaptureScreenshotAsTexture(); if (!f) return;
            System.IO.File.WriteAllBytes($"{FramesDir}f{clipN++:000000}.jpg", f.EncodeToJPG(82)); Object.DestroyImmediate(f);
        }
        public sealed class Grabber : MonoBehaviour
        {
            void OnEnable() => StartCoroutine(Loop());
            IEnumerator Loop() { var w = new WaitForEndOfFrame(); while (true) { yield return w; EndOfFrame(); } }
        }
        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
        static Vector3 OnGround(Vector3 p) { p.y = O.Valley.Ground.SurfaceHeight(p.x, p.z); return p; }
        static float YawTo(Vector3 from, Vector3 to) { var d = Flat(to - from); return Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; }
        static Walker Pl => O.Valley.Player;
        static IEnumerator Place(Vector3 at, float yaw, float camYawOff, float pitch)
        {
            at = OnGround(at); O.Move.Place(at, yaw); Pl.Yaw = yaw; Pl.Move = Vector2.zero; Pl.Sprint = false;
            var c = O.Valley.Camera; c.Yaw = yaw + camYawOff; c.Pitch = pitch; yield return Frames(20);
        }
        // walk (or run) toward yaw for n frames; the camera behind with an offset
        static IEnumerator Go(float yaw, int n, bool run, float camYawOff = 0f, System.Func<bool> until = null)
        {
            var c = O.Valley.Camera;
            for (int i = 0; i < n && (until == null || !until()); i++) { Pl.Yaw = yaw; Pl.Move = new Vector2(0f, 1f); Pl.Sprint = run; c.Yaw = yaw + camYawOff; yield return null; }
            Pl.Move = Vector2.zero; Pl.Sprint = false;
        }
        // a run in a ring round the camp at r m (keeps him in open ground); until() ends it
        static IEnumerator Ring(Vector3 camp, float r, bool run, int maxFrames, System.Func<bool> until)
        {
            var c = O.Valley.Camera;
            for (int i = 0; i < maxFrames && !until(); i++)
            {
                var p = Flat(Pl.transform.position - camp); float ang = Mathf.Atan2(p.x, p.z); float dr = p.magnitude - r;
                var tan = new Vector3(Mathf.Cos(ang), 0f, -Mathf.Sin(ang)); var dir = (tan - p.normalized * Mathf.Clamp(dr * 0.3f, -0.6f, 0.6f)).normalized;
                float yaw = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg; Pl.Yaw = yaw; Pl.Move = new Vector2(0f, 1f); Pl.Sprint = run;
                c.Yaw = Mathf.MoveTowardsAngle(c.Yaw, yaw, 90f * Time.deltaTime); yield return null;
            }
            Pl.Move = Vector2.zero; Pl.Sprint = false;
        }
        static IEnumerator Swing(WoodAxe.Standing tree, int frames, string shot, string note)
        {
            var d = O.Dig; d.UseInput = false; d.SelectTool(Dig2Tool.Axe); int s0 = d.Swings;
            for (int i = 0; i < frames; i++)
            {
                d.HasAimOverride = true; d.AimOverride = tree.At + Vector3.up * 1.0f; d.Hold = true;
                if (shot != null && i == 22) yield return Shot(shot, note);
                yield return null;
            }
            d.Hold = false; yield return Frames(20); d.HasAimOverride = false; d.UseInput = true;
            Log($"swings {d.Swings - s0} in {frames / 30f:0.0} s; stamina {Body.Stamina:0}");
        }
        static MoveBody Body => O.Move.PlayerBody;
        static ColdMannequin Man => Object.FindAnyObjectByType<ColdMannequin>();
        static bool SetBody(string name)
        {
            var rig = Man ? Man.Rig : null; if (!rig) return false;
            for (int i = 0; i < rig.BodyCount; i++) { rig.SetBody(i); if (rig.BodyName == name && rig.Body) return true; }
            return false;
        }
        static void Lamp(bool on) { if (LookTest.I) LookTest.I.Flashlight = on; }
        static string Bar() => $"stamina {Body.Stamina:0} / top {Body.Top:0}{(Body.Exhausted ? " EXHAUSTED" : "")}, warmth {R.GetComponent<ColdBody>().Warmth:0}";

        static IEnumerator Look()
        {
            float give = Time.realtimeSinceStartup + 120f; NightScene ns = null;
            while (Time.realtimeSinceStartup < give && (!O || !O.Ready || !R || !R.Ready || (ns = R.GetComponent<NightScene>()) == null || !ns.Done)) yield return null;
            if (ns == null || !ns.Done) { Log("STUCK scene not ready"); yield break; }
            if (!grab) grab = R.gameObject.AddComponent<Grabber>();
            var input = Object.FindAnyObjectByType<WalkerInput>(); if (input) input.enabled = false;
            var o = O; var ds = o.DaySettings.clock; var cb = R.GetComponent<ColdBody>();
            var camp = ns.Camp; var up = ns.Upwind; var side = Vector3.Cross(Vector3.up, up);
            var m = Man; Log($"mannequin {(m ? m.Rig.BodyName : "none")}, handIK {(m && m.Hand ? m.Hand.Settings.handIK : false)}, bodies {(m ? m.Rig.BodyCount : 0)}");
            float day = DayClock.DayS(ds) * 0.35f, night = DayClock.DayS(ds) + ds.turnMin * 60f + 90f;
            var spot = camp + side * 9f; float yawOut = YawTo(camp, spot);
            // the trees for the swings: nearest stand trees to the camp
            var trees = R.GetComponent<WoodAxe>().Trees.FindAll(a => a.Go && !a.Falling && a.Swings == 0 && a.Need >= 8); if (trees.Count == 0) trees = R.GetComponent<WoodAxe>().Trees.FindAll(a => a.Go && !a.Falling);
            trees.Sort((a, b) => Flat(a.At - camp).sqrMagnitude.CompareTo(Flat(b.At - camp).sqrMagnitude)); Log($"trees for the swings: {trees.Count}, nearest {(trees.Count > 0 ? Flat(trees[0].At - camp).magnitude : 0f):0} m, swings to fell {(trees.Count > 0 ? trees[0].Need : 0)}");
            if (trees.Count < 4) { Log("FAIL fewer than 4 trees to swing at"); yield break; }

            // B: the bodies
            int k = 0;
            foreach (var name in new[] { "B no pack", "Mannequin" })
            {
                if (!SetBody(name)) { Log($"FAIL body {name} not found"); continue; }
                string id = name == "Mannequin" ? "mannequin" : "bnopack"; var b = Man.Rig.Body;
                var rends = b.GetComponentsInChildren<Renderer>(); var bounds = rends.Length > 0 ? rends[0].bounds : new Bounds(); foreach (var rr in rends) bounds.Encapsulate(rr.bounds);
                string mats = ""; foreach (var rr in rends) foreach (var mt in rr.sharedMaterials) mats += (mt ? $"{mt.name} ({(mt.shader ? mt.shader.name : "no shader")})" : "none") + "; ";
                Log($"body {name}: height {bounds.size.y:0.00} m, humanoid {b.GetComponent<Animator>()?.isHuman}, materials {mats}");
                o.Clock.Set(day); o.Clock.Paused = true; Lamp(false); cb.Warmth = 100f; Body.ResetStamina();
                yield return Place(spot, yawOut, 0f, 10f); yield return Frames(30);
                yield return Shot($"b{++k:0}_{id}_day_stand_back", $"{name}, day, standing, camera behind");
                yield return Place(spot, yawOut, 0f, 10f); yield return Go(yawOut, 45, false, 25f);
                Pl.Move = new Vector2(0f, 1f); yield return Shot($"b{++k:0}_{id}_day_walk", $"{name}, day, walking"); yield return Go(yawOut, 10, false, 25f);
                o.Clock.Set(night); Lamp(true); yield return Place(spot, yawOut, 0f, 10f); yield return Frames(40);
                yield return Shot($"b{++k:0}_{id}_night_stand_lamp", $"{name}, night, standing, lamp at the shoulder (handIK off)");
                yield return Place(spot, yawOut, 25f, 8f); yield return Go(yawOut, 45, false, 25f);
                Pl.Move = new Vector2(0f, 1f); yield return Shot($"b{++k:0}_{id}_night_walk_lamp", $"{name}, night, walking, lamp"); yield return Go(yawOut, 10, false, 25f);
                o.Clock.Set(day); Lamp(false);
                var tr = trees[name == "Mannequin" ? 1 : 0]; var dir = Flat(tr.At - camp).normalized; var at = tr.At - dir * 1.15f;
                yield return Place(at, YawTo(at, tr.At), 30f, 10f);
                yield return Swing(tr, 40, $"b{++k:0}_{id}_axe_swing", $"{name}, day, mid axe swing");
            }
            SetBody("B no pack");

            // C: the clip + the bar stills (day, B no pack)
            o.Clock.Set(day); o.Clock.Paused = true; Lamp(false); cb.Warmth = 100f; Body.ResetStamina();
            var start = camp + side * 12f; yield return Place(start, YawTo(start, start + up), 0f, 10f); yield return Frames(20);
            filming = true; float t = 0f;
            Log($"clip 0.0 s: walk | {Bar()}");
            yield return Shot("s1_bar_full", $"full | {Bar()}");
            yield return Ring(camp, 12f, false, 240, () => false);
            t = Time.time; Log($"clip: run | {Bar()}");
            yield return Ring(camp, 12f, true, 3000, () => Body.Stamina <= 50f);
            yield return Shot("s2_bar_half_after_a_run", $"half, {Time.time - t:0.0} s into the run | {Bar()}");
            yield return Ring(camp, 12f, true, 3000, () => Body.Exhausted);
            Log($"clip: empty after {Time.time - t:0.0} s of running | {Bar()}");
            yield return Ring(camp, 12f, true, 30, () => false);
            yield return Shot("s3_bar_exhausted", $"exhausted, the run key held: walks | {Bar()}");
            yield return Ring(camp, 12f, true, 150, () => false);
            Log($"clip: forced walk done | {Bar()}");
            // to the fire and rest
            var rest = camp - up * 1.5f; var c = o.Valley.Camera;
            for (int i = 0; i < 600 && Flat(Pl.transform.position - rest).magnitude > 0.4f; i++) { float y = YawTo(Pl.transform.position, rest); Pl.Yaw = y; Pl.Move = new Vector2(0f, 1f); c.Yaw = Mathf.MoveTowardsAngle(c.Yaw, y, 90f * Time.deltaTime); yield return null; }
            Pl.Move = Vector2.zero; Log($"clip: at the fire, near fire {Body.NearFire} | {Bar()}");
            for (int i = 0; i < 300; i++) { c.Yaw = Mathf.MoveTowardsAngle(c.Yaw, YawTo(Pl.transform.position, camp) + 30f, 30f * Time.deltaTime); yield return null; }
            Log($"clip: rested 10 s by the fire | {Bar()}");
            var tc = trees[2]; var dc = Flat(tc.At - camp).normalized; var atc = tc.At - dc * 1.15f;
            Log($"clip: cut to the tree {Flat(tc.At - camp).magnitude:0} m out"); yield return Place(atc, YawTo(atc, tc.At), 30f, 10f);
            yield return Swing(tc, 210, null, null);
            Log($"clip: swings done | {Bar()}");
            filming = false;

            // the cold cap: warmth low, the shaded part over the top
            cb.Warmth = 8f; Body.Stamina = 40f; yield return Place(spot, yawOut, 0f, 10f); yield return Frames(30); cb.Warmth = 8f;
            yield return Shot("s4_bar_capped_by_cold", $"cold caps the top | {Bar()}");
            cb.Warmth = 100f;
            Log($"clip {clipN} frames = {clipN / 30f:0.0} s");
            if (input) input.enabled = true;
        }
    }
}
