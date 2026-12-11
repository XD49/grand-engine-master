using System.Collections;
using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Dig2;
using GE.Survival.Fire;
using GE.Survival.One;
using GE.Survival.Snow;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace GE.Survival.FireScene.EditorTools
{
    // PIT-1 checkpoint: Survival_Fire played with the REAL keys (the FireDrive way: state events at the start of every frame).
    // Dig a pit about 1.5 m across with the shovel, dusk, lay and light a fire in it; stills from the player camera at 3 m and
    // looking 70 deg down; a close still of the fine-to-coarse join and the walker crossing it; then a blizzard drifts the pit in.
    // Patch numbers (count, bytes, ms, cap) go in the log.
    // Run it in a WINDOWED editor:  Unity.exe -projectPath ... -executeMethod GE.Survival.FireScene.EditorTools.PitRun.Take
    // Every line logged starts PIT.  Frames: Logs/drive_pit_frames/   Stills + log: reports/playtest/2026-12-12_pit1/
    public static class PitRun
    {
        const string Frames = "Logs/drive_pit_frames/";
        const string Stills = "../reports/playtest/2026-12-12_pit1/";
        const int Wd = 1280, Ht = 720;
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static bool running; static int errors, fails; static string firstError = "";
        static double t0; static readonly List<string> results = new List<string>();
        static InputSettings oldSettings, editSettings;

        public static void Take()
        {
            editSettings = InputSystem.settings;
            running = true; errors = 0; fails = 0; firstError = ""; results.Clear(); kb = null; mouse = null; keys.Clear(); lmb = false; look = Vector2.zero; recording = false; grabber = null;
            System.IO.Directory.CreateDirectory(Stills); System.IO.Directory.CreateDirectory(Frames);
            foreach (var f in System.IO.Directory.GetFiles(Frames)) System.IO.File.Delete(f);
            Application.logMessageReceived += OnLog;
            EditorSceneManager.OpenScene(FireSceneTools.ScenePath);
            PlayModeWindow.SetViewType(PlayModeWindow.PlayModeViewTypes.GameView);
            PlayModeWindow.SetCustomRenderingResolution(Wd, Ht, "PitRun 1280x720");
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
            if (oldSettings) InputSystem.settings = oldSettings; CursorGate.Driven = false; if (hooked) Hook(false);
            Time.captureDeltaTime = 0f;
            foreach (var r in results) Debug.Log("PIT result " + r);
            System.IO.File.WriteAllLines(Stills + "pit_log.txt", results);
            bool ok = code == 0 && errors == 0 && fails == 0;
            Debug.Log($"PIT errors logged: {errors}, rule fails: {fails}" + (errors > 0 ? " (first: " + firstError + ")" : ""));
            Debug.Log(ok ? "PIT PASSED" : "PIT FAILED");
            EditorApplication.playModeStateChanged += HealInput;
            EditorApplication.isPlaying = false;
            if (Application.isBatchMode || System.Environment.CommandLine.Contains("PitRun.Take")) EditorApplication.delayCall += () => EditorApplication.Exit(ok ? 0 : 1);
        }
        static void Fail(string why) { Log("FAILED: " + why); fails++; Done(1); }
        static void Log(string s) { results.Add($"[{(R ? R.SceneS : 0f),6:0}s] " + s); Debug.Log("PIT " + s); }
        static void Expect(bool ok, string what) { Log((ok ? "OK   " : "NOT REACHED ") + what); if (!ok) fails++; }

        static void HealInput(PlayModeStateChange c)
        {
            if (c != PlayModeStateChange.EnteredEditMode) return; EditorApplication.playModeStateChanged -= HealInput;
            var cur = InputSystem.settings; if (cur && EditorUtility.IsPersistent(cur)) return;
            var fresh = ScriptableObject.CreateInstance<InputSettings>(); fresh.hideFlags = HideFlags.HideAndDontSave; InputSystem.settings = fresh;
        }

        struct PitEarly { }
        static bool hooked;
        static void Hook(bool on)
        {
            var loop = UnityEngine.LowLevel.PlayerLoop.GetCurrentPlayerLoop();
            for (int k = 0; k < loop.subSystemList.Length; k++)
            {
                var sys = loop.subSystemList[k]; var list = new List<UnityEngine.LowLevel.PlayerLoopSystem>(sys.subSystemList);
                list.RemoveAll(x => x.type == typeof(PitEarly));
                if (on && sys.type == typeof(UnityEngine.PlayerLoop.Update)) list.Insert(0, new UnityEngine.LowLevel.PlayerLoopSystem { type = typeof(PitEarly), updateDelegate = Early });
                sys.subSystemList = list.ToArray(); loop.subSystemList[k] = sys;
            }
            UnityEngine.LowLevel.PlayerLoop.SetPlayerLoop(loop); hooked = on;
        }
        static void Step()
        {
            if (!running) return;
            if (EditorApplication.timeSinceStartup - t0 > 3600) { Fail("timeout"); return; }
            if (EditorApplication.isPlaying && !hooked) Hook(true);
        }
        static void Early()
        {
            if (!running || !Application.isPlaying) return;
            if (!grabber && R) { grabber = R.gameObject.AddComponent<FireDriveGrabber>(); grabber.OnEnd = EndOfFrame; }
            try { while (jobs.Count > 0) { var top = jobs.Peek(); if (top.MoveNext()) { if (top.Current is IEnumerator inner) { jobs.Push(inner); continue; } break; } jobs.Pop(); } }
            catch (System.Exception e) { Fail("exception: " + e); return; }
            Sample();
            if (kb == null || mouse == null) return;
            if (!kb.enabled) InputSystem.EnableDevice(kb);
            if (!mouse.enabled) InputSystem.EnableDevice(mouse);
            var ks = new KeyboardState(); foreach (var key in keys) ks.Set(key, true);
            InputSystem.QueueStateEvent(kb, ks);
            InputSystem.QueueStateEvent(mouse, new MouseState { delta = look }.WithButton(MouseButton.Left, lmb));
            look = Vector2.zero;
            InputSystem.Update();
        }

        static FireRig R => Object.FindAnyObjectByType<FireRig>();
        static FireDriveGrabber grabber;

        // ---------------- the hands ----------------
        static Keyboard kb; static Mouse mouse;
        static readonly HashSet<Key> keys = new HashSet<Key>(); static bool lmb; static Vector2 look; static string doing = "";
        static bool recording; static int frameN, gameFrame, every = 2;
        static IEnumerator Tick(int n = 1) { for (int k = 0; k < n; k++) yield return null; }
        static IEnumerator Tap(Key key, string what, bool shift = false)
        {
            doing = what; if (shift) keys.Add(Key.LeftShift); yield return Tick(1); keys.Add(key); yield return Tick(2); keys.Remove(key); keys.Remove(Key.LeftShift); yield return Tick(3);
        }

        static void EndOfFrame()
        {
            if (!running || !recording) return;
            gameFrame++; if (gameFrame % every != 0 && saveFull == null) return;
            var shot = ScreenCapture.CaptureScreenshotAsTexture(); if (!shot) return;
            if (saveFull != null) { System.IO.File.WriteAllBytes(Stills + saveFull + ".png", shot.EncodeToPNG()); Log($"still {saveFull}.png ({shot.width}x{shot.height})"); saveFull = null; }
            System.IO.File.WriteAllBytes($"{Frames}f{frameN:00000}.jpg", shot.EncodeToJPG(85)); frameN++;
            Object.DestroyImmediate(shot);
        }
        static string saveFull;
        static IEnumerator Still(string name) { saveFull = name; yield return Tick(3); }

        // ---------------- the numbers ----------------
        static float worstFrameMs, worstPatchMs, worstRebuildMs, worstFlushMs, sumFrameMs; static int frames, peakPatches; static long peakBytes;
        static bool measuring;
        static void Sample()
        {
            var r = R; if (!measuring || !r || !r.Ready) return;
            var dig = r.One.Dig; var p = dig.Patches; var pr = r.One.Move.Prints;
            float ms = Time.unscaledDeltaTime * 1000f; worstFrameMs = Mathf.Max(worstFrameMs, ms); sumFrameMs += ms; frames++;
            worstPatchMs = Mathf.Max(worstPatchMs, dig.LastPatchMs);
            if (pr) { worstRebuildMs = Mathf.Max(worstRebuildMs, pr.LastRebuildMs); worstFlushMs = Mathf.Max(worstFlushMs, pr.LastFlushMs); }
            if (p != null) { peakPatches = Mathf.Max(peakPatches, p.Count); peakBytes = System.Math.Max(peakBytes, p.Bytes); }
        }
        static string Numbers()
        {
            var r = R; var p = r.One.Dig.Patches; var pr = r.One.Move.Prints;
            return $"patches {p?.Count ?? 0} (peak {peakPatches}, cap {p?.Cap ?? 0}), {(p?.Bytes ?? 0) / 1024f:0.0} KB (peak {peakBytes / 1024f:0.0} KB, {(peakPatches > 0 ? peakBytes / (float)peakPatches : 0f):0} B a patch); " +
                   $"made past the cap {p?.OverCap ?? 0}, flattened by the cap {p?.Evicted ?? 0}, dropped flat {p?.Dropped ?? 0}; " +
                   $"worst patch commit {worstPatchMs:0.000} ms, worst fine-mesh tile rebuild {worstRebuildMs:0.00} ms, worst budgeted flush {worstFlushMs:0.00} ms; " +
                   $"frames {frames}, mean {(frames > 0 ? sumFrameMs / frames : 0f):0.0} ms, worst {worstFrameMs:0.0} ms; fine tiles {(pr ? pr.Tiles : 0)}";
        }

        // ---------------- looking and walking ----------------
        static Camera Cam => R.One.Valley.Camera.GetComponent<Camera>();
        static void LookToward(Vector3 p, float gain = 0.3f, float maxDeg = 6f)
        {
            var c = R.One.Valley.Camera; var tr = c.transform; var s = c.Settings; if (s == null) return;
            var d = p - tr.position; var f = tr.forward;
            float yawErr = Vector3.SignedAngle(new Vector3(f.x, 0f, f.z), new Vector3(d.x, 0f, d.z), Vector3.up);
            float pitchErr = Down(d) - Down(f);
            float dy = Mathf.Clamp(yawErr * gain, -maxDeg, maxDeg), dp = Mathf.Clamp(pitchErr * gain, -maxDeg, maxDeg);
            look += new Vector2(dy / s.mouseSens, -dp / s.mouseSens);
        }
        static float Down(Vector3 v) => Mathf.Asin(Mathf.Clamp(-v.normalized.y, -1f, 1f)) * Mathf.Rad2Deg;
        static IEnumerator AimAt(Vector3 p, float seconds) { int n = Mathf.CeilToInt(seconds * 30f); for (int k = 0; k < n; k++) { LookToward(p); yield return Tick(); } }
        // turn to face the point's direction and pitch the view to a given angle down (the camera may stop short: logged)
        static IEnumerator AimPitch(Vector3 p, float downDeg, float seconds)
        {
            int n = Mathf.CeilToInt(seconds * 30f);
            for (int k = 0; k < n; k++)
            {
                var c = R.One.Valley.Camera; var tr = c.transform; var s = c.Settings; if (s == null) yield break;
                var d = p - tr.position; var f = tr.forward;
                float yawErr = Vector3.SignedAngle(new Vector3(f.x, 0f, f.z), new Vector3(d.x, 0f, d.z), Vector3.up);
                float pitchErr = downDeg - Down(f);
                look += new Vector2(Mathf.Clamp(yawErr * 0.3f, -6f, 6f) / s.mouseSens, -Mathf.Clamp(pitchErr * 0.3f, -6f, 6f) / s.mouseSens);
                yield return Tick();
            }
        }
        static Vector2 Feet { get { var p = R.One.Valley.Player.transform.position; return new Vector2(p.x, p.z); } }
        static Vector3 On(Vector2 p) => new Vector3(p.x, R.One.Valley.Ground.SurfaceHeight(p.x, p.y), p.y);
        static bool arrived;
        static System.Action perFrame;
        static IEnumerator WalkTo(Vector2 to, float within, string what, float maxS = 120f)
        {
            arrived = false; doing = what; int n = Mathf.CeilToInt(maxS * 30f); var last = Feet; int stuck = 0;
            for (int k = 0; k < n; k++)
            {
                var d = to - Feet; float dist = d.magnitude;
                if (dist <= within) { arrived = true; break; }
                var ahead = Feet + d.normalized * Mathf.Min(6f, Mathf.Max(2.5f, dist));
                LookToward(On(ahead) + Vector3.up * 0.3f, 0.25f, 5f);
                var f = R.One.Valley.Camera.transform.forward; float yawErr = Vector3.SignedAngle(new Vector3(f.x, 0f, f.z), new Vector3(d.x, 0f, d.y), Vector3.up);
                if (Mathf.Abs(yawErr) < 35f) keys.Add(Key.W); else keys.Remove(Key.W);
                yield return Tick(); perFrame?.Invoke();
                if (k % 90 == 89) { if ((Feet - last).magnitude < 0.25f && keys.Contains(Key.W)) stuck++; else stuck = 0; last = Feet; if (stuck >= 3) break; }
            }
            keys.Remove(Key.W); yield return Tick(4);
            if (!arrived) Log($"walk '{what}': stopped {Vector2.Distance(Feet, to):0.0} m short");
        }
        static IEnumerator Wait(float seconds, string what) { doing = what; yield return Tick(Mathf.CeilToInt(seconds * 30f)); }
        static Vector2 XZ(Transform t) => new Vector2(t.position.x, t.position.z);
        static FireRig.Lying NearestWood(System.Func<FireRig.Lying, bool> ok, Vector2 near)
        {
            FireRig.Lying best = null; float bd = 1e9f;
            foreach (var l in R.Wood) { if (!ok(l)) continue; float d = Vector2.Distance(near, XZ(l.T)); if (d < bd) { bd = d; best = l; } }
            return best;
        }
        static IEnumerator Get(System.Func<FireRig.Lying, bool> ok, string what)
        {
            for (int tries = 0; tries < 3; tries++)
            {
                var l = NearestWood(ok, Feet); if (l == null) { Log("no " + what + " left lying about"); yield break; }
                var at = XZ(l.T);
                yield return WalkTo(at, tries == 0 ? 0.8f : 0.45f, "walk to " + what);
                if (!arrived) yield return WalkTo(at + (Feet - at).normalized * 0.1f + new Vector2(0.6f, 0.6f), 0.4f, "go round to " + what);
                int before = R.Hands.Count; yield return Tap(Key.F, "F: pick up " + what);
                if (R.Hands.Count == before) { Log($"F picked nothing ({Vector2.Distance(Feet, at):0.0} m from the {l.Kind})"); continue; }
                var got = R.Hands[R.Hands.Count - 1];
                if (got == l || ok(got)) yield break;
                yield return Tap(Key.Q, "Q: not that one, lay it down");
            }
        }
        static bool Dry(FireRig.Lying l, string kind) => l.Kind == kind && l.P.Wet <= R.B.burnWet;

        // ---------------- the pit ----------------
        static float MaxSnow(GroundData g, Vector2 c, float rad, out Vector2 at)
        {
            float best = -1f; at = c;
            for (float z = -rad; z <= rad + 1e-4f; z += 0.15f) for (float x = -rad; x <= rad + 1e-4f; x += 0.15f)
                {
                    if (x * x + z * z > rad * rad) continue; float s = g.SnowDepth(c.x + x, c.y + z);
                    if (s > best) { best = s; at = new Vector2(c.x + x, c.y + z); }
                }
            return best;
        }
        static float MeanSnow(GroundData g, Vector2 c, float rad)
        {
            float s = 0f; int n = 0;
            for (float z = -rad; z <= rad + 1e-4f; z += 0.1f) for (float x = -rad; x <= rad + 1e-4f; x += 0.1f) if (x * x + z * z <= rad * rad) { s += g.SnowDepth(c.x + x, c.y + z); n++; }
            return n > 0 ? s / n : 0f;
        }
        static float RimTop(GroundData g, Vector2 c, float rad)
        {
            float s = 0f; for (int k = 0; k < 16; k++) { float a = k * Mathf.PI / 8f; s += g.SurfaceHeight(c.x + Mathf.Cos(a) * rad, c.y + Mathf.Sin(a) * rad); }
            return s / 16f;
        }
        // the steepest drop along 8 lines from the rim into the pit, sampled every 0.1 m (degrees)
        static float Steepest(GroundData g, Vector2 c, float rad)
        {
            float best = 0f;
            for (int k = 0; k < 8; k++)
            {
                var d = new Vector2(Mathf.Cos(k * Mathf.PI / 4f), Mathf.Sin(k * Mathf.PI / 4f));
                for (float t = 0f; t < rad + 0.6f; t += 0.1f)
                {
                    float a = g.SurfaceHeight(c.x + d.x * t, c.y + d.y * t), b = g.SurfaceHeight(c.x + d.x * (t + 0.1f), c.y + d.y * (t + 0.1f));
                    best = Mathf.Max(best, Mathf.Atan2(Mathf.Abs(b - a), 0.1f) * Mathf.Rad2Deg);
                }
            }
            return best;
        }
        static string PitLine(GroundData g, Vector2 c) =>
            $"floor {g.SurfaceHeight(c.x, c.y) - g.GroundHeight(c.x, c.y):0.00} m of snow at the centre, mean {MeanSnow(g, c, 0.5f):0.00} m within 0.5 m; " +
            $"rim (1.1 m) {RimTop(g, c, 1.1f) - g.SurfaceHeight(c.x, c.y):0.00} m over the floor; steepest wall {Steepest(g, c, 0.8f):0} deg";

        static IEnumerator Run()
        {
            float give = Time.realtimeSinceStartup + 120f; while ((!R || !R.Ready || R.Fires.Count == 0) && Time.realtimeSinceStartup < give) yield return null;
            var r = R; if (!r || !r.Ready) { Fail("Survival_Fire not ready"); yield break; }
            var one = r.One; var dig = one.Dig; var g = one.Valley.Ground; var snow = one.Snow;
            kb = Keyboard.current ?? InputSystem.AddDevice<Keyboard>(); mouse = Mouse.current ?? InputSystem.AddDevice<Mouse>();
            InputSystem.EnableDevice(kb); InputSystem.EnableDevice(mouse); kb.MakeCurrent(); mouse.MakeCurrent();
            oldSettings = editSettings ? editSettings : InputSystem.settings; var mine = Object.Instantiate(oldSettings);
            mine.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            mine.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            mine.updateMode = InputSettings.UpdateMode.ProcessEventsManually;
            InputSystem.settings = mine;
            yield return Tick(20);
            if (dig.Patches == null) { Fail("no snow patches: the dig rig is not on the one grid"); yield break; }
            var fireXZ = r.Fires[0].B.At; var wind = snow.WindToward; var side = new Vector2(-wind.y, wind.x);

            // the pit spot: the deepest snow on a ring 7 m from the camp fire (away from the pile and the scoured lee)
            Vector2 pit = fireXZ + side * 7f; float deep = -1f;
            for (int k = 0; k < 16; k++)
            {
                float a = k * Mathf.PI / 8f; var c = fireXZ + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 7f;
                if (Vector2.Distance(c, new Vector2(r.TreeAt.x, r.TreeAt.z)) < 6f || Vector2.Distance(c, new Vector2(r.PlateAt.x, r.PlateAt.z)) < 5f) continue;
                float m = MeanSnow(g, c, 1.0f); if (m > deep) { deep = m; pit = c; }
            }
            var toStand = (fireXZ - pit).normalized; var across = new Vector2(-toStand.y, toStand.x);
            var stand = pit + toStand * 1.7f;
            Log($"start: light {one.Clock.Light:0.00}, weather {snow.Weather.Kind}, wind {snow.Weather.WindMs:0.0} m/s; the pit at ({pit.x:0.0},{pit.y:0.0}), mean snow {deep:0.00} m within 1 m; {PitLine(g, pit)}");

            recording = true; Time.captureDeltaTime = 1f / 30f; every = 3;
            doing = "left click: take the mouse"; lmb = true; yield return Tick(2); lmb = false; yield return Tick(10);
            if (Cursor.lockState != CursorLockMode.Locked) { CursorGate.Driven = true; Log("the cursor did not lock (window not focused): CursorGate.Driven"); }

            // ======== 1. dig the pit with the shovel ========
            yield return WalkTo(stand, 0.4f, "walk to the pit spot", 240f);
            yield return Tap(Key.Digit1, "1: shovel");
            Expect(dig.Tool == Dig2Tool.Shovel, "key 1 picks the shovel");
            doing = "look at the spot"; yield return AimAt(On(pit), 0.6f);
            yield return Still("pit_00_before");
            measuring = true; worstPatchMs = 0f;
            float moved0 = dig.SnowMoved; int scoops = 0, fine = 0;
            for (int k = 0; k < 70; k++)
            {
                float most = MaxSnow(g, pit, 0.7f, out var sc);
                if (most < 0.06f) break;
                doing = $"aim at the deepest snow left in the pit ({most:0.00} m)"; yield return AimAt(On(sc), 0.35f);
                lmb = true; doing = "press and hold: a load of snow"; for (int q = 0; q < 24; q++) { LookToward(On(sc)); yield return Tick(); }
                if (dig.LastScoopFine) fine++;
                var dump = Feet + across * ((k % 2 == 0) ? -1.6f : -2.2f) + toStand * 0.9f;
                doing = "turn aside: throw it clear of the pit"; for (int q = 0; q < 30; q++) { LookToward(On(dump), 0.3f, 6f); yield return Tick(); }
                lmb = false; doing = "release"; for (int q = 0; q < 16; q++) { LookToward(On(dump)); yield return Tick(); }
                scoops++;
                if (scoops % 10 == 0) Log($"{scoops} loads: {PitLine(g, pit)}; {dig.Patches.Count} patches");
            }
            Log($"pit: {scoops} loads ({fine} on the fine field), {dig.SnowMoved - moved0:0.00} m3 moved; {PitLine(g, pit)}");
            Log("after the dig: " + Numbers());
            Expect(MaxSnow(g, pit, 0.6f, out _) < 0.12f, $"a pit about 1.5 m across dug to the ground: {PitLine(g, pit)}");
            Expect(Steepest(g, pit, 0.8f) > 35f, $"the pit has a steep wall (fine snow): {Steepest(g, pit, 0.8f):0} deg");
            doing = "look into the pit"; yield return AimAt(On(pit), 0.6f); yield return Still("pit_01_dug");

            // ======== 2. dusk ========
            for (int k = 0; k < 2 && one.Clock.Light > 0.55f; k++) { yield return Tap(Key.N, "Shift+N: the clock to the next turn", true); yield return Wait(1f, "the clock jumps"); }
            Log($"dusk: light {one.Clock.Light:0.00}");

            // ======== 3. lay and light a fire in the pit ========
            for (int k = 0; k < 3; k++) yield return Get(l => Dry(l, "twig"), "a dry twig");
            yield return Get(l => Dry(l, "branch") || Dry(l, "log"), "a dry branch or log");
            Log($"in hands: {string.Join(", ", r.Hands.ConvertAll(h => h.Kind))}");
            // walk straight at the pit and stop the fire-laying distance short, so the body faces the pit
            float ahead = r.Settings.newFireAhead;
            yield return WalkTo(pit + toStand * (ahead + 1.6f), 0.4f, "back to the pit", 240f);
            yield return WalkTo(pit + toStand * ahead, 0.15f, "step up to the pit");
            var pf = R.One.Valley.Player.transform.forward;
            Log($"facing the pit within {Vector2.Angle(new Vector2(pf.x, pf.z), pit - Feet):0} deg, {Vector2.Distance(Feet, pit):0.00} m away");
            int nf0 = r.Fires.Count; yield return Tap(Key.L, "L: lay a fire place here");
            Expect(r.Fires.Count == nf0 + 1, "L lays a fire place");
            if (r.Fires.Count == nf0) { Done(1); yield break; }
            var fire = r.Fires[r.Fires.Count - 1];
            Log($"the fire place is {Vector2.Distance(fire.B.At, pit):0.00} m from the pit centre, {g.SnowDepth(fire.B.At.x, fire.B.At.y):0.00} m of snow under it, {RimTop(g, fire.B.At, 1.1f) - r.FirePos(fire).y:0.00} m below the rim");
            doing = "look at the fire place"; yield return AimAt(On(fire.B.At), 0.5f);
            while (r.Hands.Count > 0) { int h = r.Hands.Count; yield return Tap(Key.X, "X: wood into the fire place"); if (r.Hands.Count == h) { Log("X put nothing in"); break; } }
            Log($"laid: {fire.B.Pieces.Count} pieces");
            for (int k = 0; k < 3 && fire.B.LitCount == 0; k++) { yield return Tap(Key.C, "C: strike a match"); yield return Wait(3f, "the match: " + r.LastSay); }
            Expect(fire.B.LitCount > 0, $"the fire in the pit is lit: {fire.B.Kw:0.0} kW, {fire.B.LitCount}/{fire.B.Pieces.Count} lit, '{r.LastSay}'");
            yield return Wait(8f, "the fire takes");
            Log($"the fire: {fire.B.Size} {fire.B.Kw:0.0} kW, shelter {fire.Shelter:0.00}, wind at the fire {fire.B.WindAtFire:0.0} m/s (open {snow.Weather.WindMs:0.0})");

            // ======== 4. the stills: 3 m and 70 deg down ========
            var cam = Cam;
            var back = (Feet - fire.B.At).normalized; if (back.sqrMagnitude < 0.01f) back = toStand;
            float standD = 2.2f;
            for (int k = 0; k < 3; k++)
            {
                yield return WalkTo(fire.B.At + back * standD, 0.2f, "step back from the fire");
                doing = "look at the fire"; yield return AimAt(r.FirePos(fire) + Vector3.up * 0.3f, 0.8f);
                float cd = Vector3.Distance(cam.transform.position, r.FirePos(fire));
                if (Mathf.Abs(cd - 3f) < 0.3f) break;
                standD = Mathf.Clamp(standD + (3f - cd), 0.8f, 4f);
            }
            Log($"still at 3 m: camera {Vector3.Distance(cam.transform.position, r.FirePos(fire)):0.00} m from the fire, {Down(cam.transform.forward):0} deg down, light {one.Clock.Light:0.00}");
            yield return Still("pit_02_fire_3m");
            yield return WalkTo(fire.B.At + back * 1.3f, 0.2f, "close to the rim");
            yield return AimPitch(r.FirePos(fire), 70f, 1.5f);
            Log($"still from above: camera {Down(cam.transform.forward):0} deg down (asked 70), {Vector3.Distance(cam.transform.position, r.FirePos(fire)):0.00} m from the fire");
            yield return Still("pit_03_fire_70down");

            // ======== 5. the join: close still, then the walker crosses it ========
            // the outermost patch along +across (the throws went to -across), its edge is the join
            float far = 0f;
            foreach (var key in dig.Patches.Keys)
            {
                int i = key % g.Nx, j = key / g.Nx; var q = g.PointAt(i, j);
                float t = Vector2.Dot(new Vector2(q.x, q.z) - pit, across); if (Mathf.Abs(Vector2.Dot(new Vector2(q.x, q.z) - pit, toStand)) < 0.5f) far = Mathf.Max(far, t);
            }
            var join = pit + across * (far + g.Cell * 0.5f);
            Log($"the join: {far + g.Cell * 0.5f:0.00} m from the pit centre along the crossing line; surface step across it {g.SurfaceHeight(join.x - across.x * 0.05f, join.y - across.y * 0.05f) - g.SurfaceHeight(join.x + across.x * 0.05f, join.y + across.y * 0.05f):+0.000;-0.000} m over 0.1 m");
            yield return WalkTo(join + across * 1.4f + toStand * 1.4f, 0.3f, "stand off the join");
            yield return AimPitch(On(join), 45f, 0.4f); doing = "look at the join"; yield return AimAt(On(join), 1.0f);
            yield return Still("pit_04_join_close");
            yield return WalkTo(join + across * 3f, 0.4f, "go out past the join");
            float worstGap = 0f, worstJump = 0f, lastY = float.NaN; bool grabbed = false;
            perFrame = () =>
            {
                var w = R.One.Valley.Player.transform.position;
                float surf = g.SurfaceHeight(w.x, w.z), firm = R.One.Valley.Player.SupportHeight(w.x, w.z);
                worstGap = Mathf.Max(worstGap, Mathf.Abs(w.y - firm));
                if (!float.IsNaN(lastY)) worstJump = Mathf.Max(worstJump, Mathf.Abs(w.y - lastY)); lastY = w.y;
                if (!grabbed && Vector2.Distance(new Vector2(w.x, w.z), join) < 0.25f) { grabbed = true; saveFull = "pit_05_walker_on_join"; }
            };
            yield return WalkTo(pit + across * 1.0f, 0.25f, "the walker crosses the join toward the pit rim");
            yield return WalkTo(join + across * 2.5f, 0.3f, "and back out across it");
            perFrame = null;
            Log($"crossing the join: feet within {worstGap:0.000} m of the firm floor, biggest one-frame height change {worstJump:0.000} m");
            Expect(grabbed, "a still of the walker on the join");
            Expect(worstJump < 0.12f, $"no snag at the join: biggest one-frame height change {worstJump:0.000} m");

            // ======== 6. the blizzard drifts the pit in ========
            Log("before the blizzard: " + Numbers());
            yield return WalkTo(pit + toStand * 4f, 0.4f, "stand back from the pit");
            doing = "look at the pit"; yield return AimAt(On(pit), 0.8f);
            yield return Tap(Key.Digit7, "7: blizzard");
            if (snow.Weather.Kind != WeatherKind.Blizzard) { Log($"7 gave {snow.Weather.Kind}: blizzard set directly"); one.SetWeatherNow(WeatherKind.Blizzard); }
            yield return Tap(Key.Y, "Y: time x10"); yield return Tap(Key.Y, "Y: time x60");
            Log($"blizzard: wind {snow.Weather.WindMs:0.0} m/s, time x{snow.TimeScale:0}; {PitLine(g, pit)}");
            float game0 = snow.GameSeconds, deep0 = RimTop(g, pit, 1.1f) - g.SurfaceHeight(pit.x, pit.y); int shot = 0; every = 6;
            for (int k = 0; k < 30 * 150; k++)
            {
                yield return Tick(); if (k % 30 == 0) LookToward(On(pit), 0.2f, 3f);
                float gs = snow.GameSeconds - game0;
                if (gs >= (shot + 1) * 1800f) { shot++; Log($"blizzard +{gs / 60f:0} game min: {PitLine(g, pit)}; {dig.Patches.Count} patches"); yield return Still($"pit_06_blizzard_{shot}"); }
                if (shot >= 4) break;
            }
            float deep1 = RimTop(g, pit, 1.1f) - g.SurfaceHeight(pit.x, pit.y);
            Expect(deep1 < deep0 - 0.05f, $"the blizzard drifts the pit in: rim over floor {deep0:0.00} -> {deep1:0.00} m in {(snow.GameSeconds - game0) / 60f:0} game min");
            yield return Tap(Key.Y, "Y: time x1"); yield return Tap(Key.Digit5, "5: calm");
            measuring = false;
            Log("end: " + Numbers());
            Expect(peakPatches <= dig.Patches.Cap, $"live patches stayed under the cap: peak {peakPatches} of {dig.Patches.Cap}");
            recording = false; Time.captureDeltaTime = 0f;
            Log($"frames: {frameN} in {Frames}");
            Done(0);
        }
    }
}
