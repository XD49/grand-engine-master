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
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace GE.Survival.Hold.EditorTools
{
    // HOLD-A tools. Make: the scene Survival_Hold (Survival_One's rigs + HoldRig).
    // Take: the bench played with the REAL keys (state events into the Input System each frame, as FireDrive), one take, frames
    // grabbed from the Game view; then the numbers (rest a/b, shrink pile, snow-collider lag, 100/500 pieces) by script.
    // Run windowed:  Unity.exe -projectPath ... -executeMethod GE.Survival.Hold.EditorTools.HoldTools.Take
    // Lines logged start HOLDRUN.  Frames: Logs/hold_frames/   Stills + log: reports/playtest/2026-12-12_hold/
    public static class HoldTools
    {
        const string Root = "Assets/_Survival";
        public const string ScenePath = Root + "/Scenes/Survival_Hold.unity";
        const string OneDir = Root + "/One/Settings";
        const string Frames = "Logs/hold_frames/";
        const string Stills = "../reports/playtest/2026-12-12_hold/";
        const int Wd = 1280, Ht = 720, Band = 120;

        [MenuItem("Survival/Make HOLD-A scene Survival_Hold")]
        public static void MakeScene()
        {
            var ss = AssetDatabase.LoadAssetAtPath<SnowTestSettings>(OneDir + "/OneSnowSettings.asset");
            var vs = AssetDatabase.LoadAssetAtPath<ValleySettings>(OneDir + "/OneValleySettings.asset");
            var day = AssetDatabase.LoadAssetAtPath<OneDaySettings>(OneDir + "/OneDaySettings.asset");
            var ms = AssetDatabase.LoadAssetAtPath<MoveSettings>(Root + "/Move/Settings/MoveSettings.asset");
            var ds = AssetDatabase.LoadAssetAtPath<Dig2Settings>(Root + "/Dig2/Settings/Dig3Settings.asset");
            if (!ss || !vs || !day || !ms || !ds) { Debug.LogError("HOLD: Survival_One's settings missing"); return; }
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var valley = new GameObject("SurvivalValley").AddComponent<SurvivalValley>(); valley.EditorSetSettings(vs);
            var move = new GameObject("MoveRig").AddComponent<MoveRig>(); move.EditorSet(ms, valley); move.OneScene = true;
            var dig = new GameObject("Dig2Rig").AddComponent<Dig2Rig>(); dig.EditorSet(ds, valley); dig.OneGrid = true; dig.ShowHelp = false;
            var snow = new GameObject("SnowRig").AddComponent<SnowRig>(); snow.EditorSet(ss, valley); snow.InputOn = false; snow.OwnTracks = false; snow.OwnWall = false; snow.OwnFire = false;
            var one = new GameObject("OneRig").AddComponent<OneRig>(); one.EditorSet(valley, move, dig, snow, day); one.OwnFireKey = false;
            var hold = new GameObject("HoldRig").AddComponent<HoldRig>(); hold.EditorSet(one);
            foreach (var o in new Object[] { valley, move, dig, snow, one, hold }) EditorUtility.SetDirty(o);
            EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene, ScenePath);
            Debug.Log("HOLD scene written: " + ScenePath);
        }
        public static void MakeAndQuit() { MakeScene(); EditorApplication.Exit(0); }

        // ---------------- the take ----------------
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static bool running; static int errors, fails; static string firstError = "";
        static double t0; static readonly List<string> results = new List<string>();
        static InputSettings oldSettings, editSettings;
        static HoldRig R => Object.FindAnyObjectByType<HoldRig>();

        public static void Take()
        {
            editSettings = InputSystem.settings;
            running = true; errors = 0; fails = 0; firstError = ""; results.Clear(); kb = null; mouse = null; keys.Clear(); look = Vector2.zero; recording = false; grabber = null;
            System.IO.Directory.CreateDirectory(Stills); System.IO.Directory.CreateDirectory(Frames);
            foreach (var f in System.IO.Directory.GetFiles(Frames)) System.IO.File.Delete(f);
            Application.logMessageReceived += OnLog;
            if (!System.IO.File.Exists(ScenePath)) MakeScene();
            EditorSceneManager.OpenScene(ScenePath);
            PlayModeWindow.SetViewType(PlayModeWindow.PlayModeViewTypes.GameView);
            PlayModeWindow.SetCustomRenderingResolution(Wd, Ht, "HoldRun 1280x720");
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
            Time.captureDeltaTime = 0f; Physics.simulationMode = SimulationMode.FixedUpdate;
            System.IO.File.WriteAllLines(Frames + "captions.txt", captions);
            System.IO.File.WriteAllLines(Stills + "hold_log.txt", results);
            bool ok = code == 0 && errors == 0 && fails == 0;
            Debug.Log($"HOLDRUN wrong pieces taken by F (put back at once): {wrongTakes}");
            Debug.Log($"HOLDRUN errors logged: {errors}, not reached: {fails}" + (errors > 0 ? " (first: " + firstError + ")" : ""));
            Debug.Log(ok ? "HOLDRUN PASSED" : "HOLDRUN FAILED");
            EditorApplication.playModeStateChanged += HealInput;
            EditorApplication.isPlaying = false;
            EditorApplication.delayCall += () => EditorApplication.Exit(ok ? 0 : 1);
        }
        static void Fail(string why) { Log("FAILED: " + why); fails++; Done(1); }
        static void Log(string s) { results.Add($"[{Time.time,6:0.0}s] " + s); Debug.Log("HOLDRUN " + s); }
        static void Expect(bool ok, string what) { Log((ok ? "OK   " : "NOT REACHED ") + what); if (!ok) fails++; }
        static void HealInput(PlayModeStateChange c)
        {
            if (c != PlayModeStateChange.EnteredEditMode) return; EditorApplication.playModeStateChanged -= HealInput;
            var cur = InputSystem.settings; if (cur && EditorUtility.IsPersistent(cur)) return;
            var fresh = ScriptableObject.CreateInstance<InputSettings>(); fresh.hideFlags = HideFlags.HideAndDontSave; InputSystem.settings = fresh;
        }

        struct HoldEarly { }
        static bool hooked;
        static void Hook(bool on)
        {
            var loop = UnityEngine.LowLevel.PlayerLoop.GetCurrentPlayerLoop();
            for (int k = 0; k < loop.subSystemList.Length; k++)
            {
                var sys = loop.subSystemList[k]; var list = new List<UnityEngine.LowLevel.PlayerLoopSystem>(sys.subSystemList);
                list.RemoveAll(x => x.type == typeof(HoldEarly));
                if (on && sys.type == typeof(UnityEngine.PlayerLoop.Update)) list.Insert(0, new UnityEngine.LowLevel.PlayerLoopSystem { type = typeof(HoldEarly), updateDelegate = Early });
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
            if (!grabber && R) { grabber = R.gameObject.AddComponent<HoldGrabber>(); grabber.OnEnd = EndOfFrame; }
            try { while (jobs.Count > 0) { var top = jobs.Peek(); if (top.MoveNext()) { if (top.Current is IEnumerator inner) { jobs.Push(inner); continue; } break; } jobs.Pop(); } }
            catch (System.Exception e) { Fail("exception: " + e); return; }
            if (jobs.Count == 0 && running) { Done(0); return; }
            if (kb == null || mouse == null) return;
            if (!kb.enabled) InputSystem.EnableDevice(kb); if (!mouse.enabled) InputSystem.EnableDevice(mouse);
            var ks = new KeyboardState(); foreach (var key in keys) ks.Set(key, true);
            InputSystem.QueueStateEvent(kb, ks);
            InputSystem.QueueStateEvent(mouse, new MouseState { delta = look });
            look = Vector2.zero;
            InputSystem.Update();
        }
        static HoldGrabber grabber;

        // ---------------- hands, frames ----------------
        static Keyboard kb; static Mouse mouse;
        static readonly HashSet<Key> keys = new HashSet<Key>(); static Vector2 look; static string doing = "";
        static bool recording; static int frameN, gameFrame; static readonly List<string> captions = new List<string>(); static string lastCaption = "";
        static Texture2D canvas; static Color32[] bandPx; static string saveFull;

        static IEnumerator Tick(int n = 1) { for (int k = 0; k < n; k++) { if (placed.Count > 0) WatchPlaced(); yield return null; } }
        static IEnumerator Tap(Key key, string what) { doing = what; yield return Tick(1); keys.Add(key); yield return Tick(2); keys.Remove(key); yield return Tick(3); }
        static IEnumerator FullGrab(string name) { saveFull = name; yield return Tick(2); }

        static void EndOfFrame()
        {
            if (!running || !recording) return;
            gameFrame++; if (gameFrame % 2 != 0 && saveFull == null) return;
            var shot = ScreenCapture.CaptureScreenshotAsTexture(); if (!shot) return;
            if (shot.width != Wd || shot.height != Ht)
            {
                var rt = RenderTexture.GetTemporary(Wd, Ht); Graphics.Blit(shot, rt); RenderTexture.active = rt;
                var s2 = new Texture2D(Wd, Ht, TextureFormat.RGB24, false); s2.ReadPixels(new Rect(0, 0, Wd, Ht), 0, 0); s2.Apply(); RenderTexture.active = null; RenderTexture.ReleaseTemporary(rt);
                Object.DestroyImmediate(shot); shot = s2;
            }
            if (saveFull != null) { System.IO.File.WriteAllBytes(Stills + saveFull + ".png", shot.EncodeToPNG()); Log("still " + saveFull + ".png"); saveFull = null; }
            if (!canvas) { canvas = new Texture2D(Wd, Ht + Band, TextureFormat.RGB24, false); bandPx = new Color32[Wd * Band]; for (int k = 0; k < bandPx.Length; k++) bandPx[k] = new Color32(0, 0, 0, 255); }
            canvas.SetPixels32(0, 0, Wd, Band, bandPx); canvas.SetPixels32(0, Band, Wd, Ht, shot.GetPixels32()); canvas.Apply(false);
            Object.DestroyImmediate(shot);
            System.IO.File.WriteAllBytes($"{Frames}f{frameN:00000}.jpg", canvas.EncodeToJPG(85));
            string held = keys.Count == 0 ? "" : "[" + string.Join("+", keys) + "]  ";
            string cap = held + doing; if (cap != lastCaption) { captions.Add(frameN + "\t" + cap); lastCaption = cap; }
            frameN++;
        }

        // ---------------- looking and walking (as FireDrive) ----------------
        static void LookToward(Vector3 p, float gain = 0.3f, float maxDeg = 6f)
        {
            var c = R.One.Valley.Camera; var tr = c.transform; var s = c.Settings; if (s == null) return;
            var d = p - tr.position; var f = tr.forward;
            float yawErr = Vector3.SignedAngle(new Vector3(f.x, 0f, f.z), new Vector3(d.x, 0f, d.z), Vector3.up);
            float down(Vector3 v) => Mathf.Asin(Mathf.Clamp(-v.normalized.y, -1f, 1f)) * Mathf.Rad2Deg;
            float pitchErr = down(d) - down(f);
            float dy = Mathf.Clamp(yawErr * gain, -maxDeg, maxDeg), dp = Mathf.Clamp(pitchErr * gain, -maxDeg, maxDeg);
            look += new Vector2(dy / s.mouseSens, -dp / s.mouseSens);
        }
        // turn the view (yaw only) until the walker faces p, so the camera looks over the walker's shoulder at it
        static IEnumerator FaceFromWalker(Vector3 p)
        {
            for (int k = 0; k < 60; k++)
            {
                var c = R.One.Valley.Camera; var f = c.transform.forward; var d = p - R.Player.transform.position;
                float err = Vector3.SignedAngle(new Vector3(f.x, 0f, f.z), new Vector3(d.x, 0f, d.z), Vector3.up);
                if (Mathf.Abs(err) < 4f) break;
                Turn(Mathf.Clamp(err * 0.35f, -12f, 12f)); yield return Tick();
            }
        }
        static IEnumerator AimAt(Vector3 p, float seconds) { int n = Mathf.CeilToInt(seconds * 30f); for (int k = 0; k < n; k++) { LookToward(p); yield return Tick(); } }
        static void Turn(float degThisFrame) { var s = R.One.Valley.Camera.Settings; look += new Vector2(degThisFrame / s.mouseSens, 0f); }
        static Vector2 Feet { get { var p = R.Player.transform.position; return new Vector2(p.x, p.z); } }
        static Vector3 On(Vector2 p) => new Vector3(p.x, R.One.Valley.Ground.SurfaceHeight(p.x, p.y), p.y);
        static bool arrived;
        static IEnumerator WalkTo(Vector2 to, float within, string what, float maxS = 60f)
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
                Watch();
                yield return Tick();
                if (k % 90 == 89) { if ((Feet - last).magnitude < 0.25f && keys.Contains(Key.W)) stuck++; else stuck = 0; last = Feet; if (stuck >= 3) break; }
            }
            keys.Remove(Key.W); yield return Tick(4);
        }

        // ---- what the take watches every frame while something is held ----
        static float maxGap, maxSpin, walkerPop, lastWalkerY, maxPullLift; static int gapFrames, seenCam;
        static void ResetWatch() { maxGap = 0f; maxSpin = 0f; walkerPop = 0f; maxPullLift = 0f; gapFrames = 0; seenCam = 0; lastWalkerY = R.Player.transform.position.y; }
        static void Watch()
        {
            var r = R; var m = r.Mover; var y = r.Player.transform.position.y;
            walkerPop = Mathf.Max(walkerPop, Mathf.Abs(y - lastWalkerY) - 0.06f); lastWalkerY = y;   // more than a normal step of the feet in one frame
            if (!m.Piece) return;
            float gap = Vector3.Distance(m.GripPoint, r.Hand); maxGap = Mathf.Max(maxGap, gap); gapFrames++;
            maxSpin = Mathf.Max(maxSpin, Vector3.ProjectOnPlane(m.Piece.Body.angularVelocity, m.Piece.Axis).magnitude); maxPullLift = Mathf.Max(maxPullLift, m.LiftKg);
            var eye = r.Cam.transform.position; if (Vector3.Distance(m.Piece.NearestOnAxis(eye), eye) <= m.Piece.RadiusM + 0.35f) seenCam++;
        }
        static string Watched() => $"grip gap max {maxGap:0.00} m, tumble max {maxSpin:0.0} rad/s (roll about its own axis not counted), lifted max {maxPullLift:0} kg, walker pops {Mathf.Max(0f, walkerPop):0.000} m, camera inside {seenCam} frames";

        static HoldPiece Piece(string kind) { foreach (var p in R.Pieces) if (p.Kind == kind) return p; return null; }
        static int wrongTakes;
        // pile pieces already put down, and where; Watch() reports the first frame one moves off by more than 0.3 m
        static readonly Dictionary<HoldPiece, Vector3> placed = new Dictionary<HoldPiece, Vector3>(); static readonly HashSet<HoldPiece> told = new HashSet<HoldPiece>();
        static void WatchPlaced()
        {
            foreach (var kv in placed)
            {
                var q = kv.Key; if (told.Contains(q) || q.Held) continue;
                if (Vector3.Distance(Flat(q.transform.position), Flat(kv.Value)) < 0.3f) continue;
                told.Add(q); var w = R.Player.transform.position; var hp = R.Mover.Piece;
                Log($"  a placed {q.Kind} moved off ({doing}): walker {Vector3.Distance(Flat(w), Flat(q.transform.position)):0.00} m from it, holding {(hp ? hp.Kind : "nothing")}{(hp ? $" whose axis passes {Vector3.Distance(hp.NearestOnAxis(q.transform.position), q.NearestOnAxis(hp.transform.position)):0.00} m from it" : "")}, its speed {q.Body.linearVelocity.magnitude:0.0} m/s, frozen {q.Frozen}");
            }
        }
        static IEnumerator Idle(float s) { int n = Mathf.CeilToInt(s * 30f); for (int k = 0; k < n; k++) { Watch(); yield return Tick(); } }

        // walk to stand beside a point on a piece and put the crosshair on it; true if F would take it
        static IEnumerator ApproachAndAim(HoldPiece p, float along, string what)
        {
            // let it come to rest first (a piece just let go may still roll)
            float until = Time.time + 3f; while (Time.time < until && p.Body.linearVelocity.magnitude > 0.08f) yield return Tick();
            var point = Vector3.Lerp(p.A, p.B, along);
            var side = Vector3.Cross(p.Axis, Vector3.up); if (side.sqrMagnitude < 0.01f) side = Vector3.right; side.y = 0f; side.Normalize();
            var flat = new Vector3(point.x, 0f, point.z);
            // stand on the side with more room (other pieces nearby would sit under the crosshair)
            float Room(Vector3 at) { float m = 99f; foreach (var q in R.Pieces) if (q != p && !q.Held) m = Mathf.Min(m, Vector3.Distance(Flat(q.NearestOnAxis(at)), at)); return m; }
            if (Room(flat - side * 1.2f) > Room(flat + side * 1.2f)) side = -side;
            var stand = flat + side * 1.2f;
            yield return WalkTo(new Vector2(stand.x, stand.z), 0.35f, what);
            doing = what; yield return FaceFromWalker(Vector3.Lerp(p.A, p.B, along)); yield return AimAt(Vector3.Lerp(p.A, p.B, along), 1.2f);
        }
        // take the piece at a share of its length from A (0 = end A, 0.5 = the middle)
        static IEnumerator TakeAt(HoldPiece p, float along, string what)
        {
            yield return ApproachAndAim(p, along, what);
            for (int tries = 0; tries < 3 && R.Mover.Piece != p; tries++)
            {
                if (tries == 1)
                {
                    // second go: step in closer, on whichever side the walker is now
                    var pt = Vector3.Lerp(p.A, p.B, along);
                    Log($"  F missed ({(arrived ? "arrived" : "walk stopped short")}): {R.AimWhy(p)}");
                    var to = new Vector3(pt.x, 0f, pt.z) + (new Vector3(Feet.x, 0f, Feet.y) - new Vector3(pt.x, 0f, pt.z)).normalized * 0.9f;
                    yield return WalkTo(new Vector2(to.x, to.z), 0.25f, what, 15f);
                }
                yield return FaceFromWalker(Vector3.Lerp(p.A, p.B, along)); yield return AimAt(Vector3.Lerp(p.A, p.B, along), 0.4f); yield return Tap(Key.F, "F: " + what);
                if (R.Mover.Piece && R.Mover.Piece != p)
                {
                    Log($"  F took the wrong piece ({R.Mover.Piece.Kind}, {R.AimWhy(p)}); set straight back down");
                    wrongTakes++; yield return Tap(Key.F, "F: put the wrong piece back"); yield return Idle(0.5f);
                }
            }
            if (R.Mover.Piece != p) Log($"  F missed again: {R.AimWhy(p)}");
            Expect(R.Mover.Piece == p, $"F took the {p.Kind} ({what})");
            ResetWatch();
        }

        // ---------------- the take ----------------
        static IEnumerator Run()
        {
            float give = Time.realtimeSinceStartup + 120f; while ((!R || !R.Ready) && Time.realtimeSinceStartup < give) yield return null;
            var r = R; if (!r || !r.Ready) { Fail("Survival_Hold not ready"); yield break; }
            kb = Keyboard.current ?? InputSystem.AddDevice<Keyboard>(); mouse = Mouse.current ?? InputSystem.AddDevice<Mouse>();
            InputSystem.EnableDevice(kb); InputSystem.EnableDevice(mouse); kb.MakeCurrent(); mouse.MakeCurrent();
            oldSettings = editSettings ? editSettings : InputSystem.settings; var mine = Object.Instantiate(oldSettings);
            mine.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            mine.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            mine.updateMode = InputSettings.UpdateMode.ProcessEventsManually;
            InputSystem.settings = mine;
            CursorGate.Driven = true;
            r.One.SetWeatherNow(WeatherKind.Calm); r.One.Clock.Set(DayClock.DayS(r.One.DaySettings.clock) * 0.45f);
            yield return Tick(30);
            recording = true; frameN = 0; gameFrame = 0; captions.Clear(); Time.captureDeltaTime = 1f / 30f;
            wrongTakes = 0; Log($"bench ready: {r.Pieces.Count} pieces, mover {r.Mover.Name}, rest {(r.RuleRest ? "b" : "a")}");
            yield return FullGrab("00_bench");

            // 1. each object by its end (walk a circle) and by its middle (swing-throw)
            foreach (var kind in new[] { "twig", "stick", "branch", "log", "trunk" })
            {
                var p = Piece(kind); if (!p) { Expect(false, kind + " on the bench"); continue; }
                float endShare = Mathf.Min(0.08f / p.LengthM, 0.2f);
                float endAlong = Vector3.Distance(p.A, R.Player.transform.position) < Vector3.Distance(p.B, R.Player.transform.position) ? endShare : 1f - endShare;
                yield return TakeAt(p, endAlong, "the " + kind + " by its end");
                if (R.Mover.Piece != p) continue;
                yield return Idle(0.6f);
                float lifted0 = R.Mover.LiftKg; var c0 = p.transform.position;
                if (kind == "trunk")
                {
                    // 2. drag the trunk 10 m by its end
                    // along the pad (away from the ramp), so the drag stays on the flat
                    var dir = R.At(0f, 0f) - R.At(0f, 1f); dir.y = 0f; dir.Normalize();
                    var to = Feet + new Vector2(dir.x, dir.z) * 10f; var from = p.transform.position; R.Tethered = 0f; float t0 = Time.time;
                    yield return WalkTo(to, 0.5f, "drag the trunk 10 m by its end", 40f);
                    var moved = p.transform.position - from; moved.y = 0f;
                    Log($"trunk dragged by its end: walker {(arrived ? "arrived" : "did NOT arrive")}, trunk moved {moved.magnitude:0.0} m in {Time.time - t0:0.0} s, still held {(R.Mover.Piece == p ? "yes" : "NO")}, the trunk held the walker back {R.Tethered:0.0} m, lifted {R.Mover.LiftKg:0} of {p.Mass:0} kg; {Watched()}");
                    Expect(R.Mover.Piece == p && moved.magnitude > 8f, "the trunk dragged 10 m by its end");
                    yield return FullGrab("10_trunk_dragged");
                }
                else
                {
                    doing = "walk a circle holding the " + kind + " by its end"; keys.Add(Key.W);
                    for (int k = 0; k < 150; k++) { Turn(2.4f); Watch(); yield return Tick(); }
                    keys.Remove(Key.W);
                    Log($"{kind} by its end, walked a circle: lifted {R.Mover.LiftKg:0.##} of {p.Mass:0.##} kg; {Watched()}");
                    if (kind == "branch") yield return FullGrab("01_branch_end_circle");
                }
                yield return Tap(Key.F, "F: let go of the " + kind);
                yield return Idle(1.5f);

                // by the middle, then a swing-throw (quick turn, F half way)
                yield return TakeAt(p, 0.5f, "the " + kind + " in the middle");
                if (R.Mover.Piece != p) continue;
                yield return Idle(0.8f);
                var cBefore = p.transform.position;
                if (kind == "trunk")
                {
                    float rise = p.transform.position.y - c0.y;
                    Log($"trunk in the middle: lifted {R.Mover.LiftKg:0} of {p.Mass:0} kg, its centre {(p.transform.position.y - cBefore.y):+0.00;-0.00} m (cannot be lifted there); {Watched()}");
                    yield return FullGrab("11_trunk_middle");
                    yield return Tap(Key.F, "F: let go of the trunk");
                    continue;
                }
                doing = "swing-throw the " + kind; ResetWatch();
                for (int k = 0; k < 14; k++) { Turn(-6f); Watch(); yield return Tick(); }
                for (int k = 0; k < 10; k++) { Turn(18f); Watch(); if (k == 7) { keys.Add(Key.F); } yield return Tick(); }
                keys.Remove(Key.F);
                var rel = R.HandVelocity.magnitude; var at0 = p.transform.position;
                if (kind == "log") yield return FullGrab("02_log_thrown");
                float until = Time.time + 6f; while (Time.time < until && !p.Asleep) yield return Tick();
                var flew = p.transform.position - at0; flew.y = 0f;
                Expect(R.Mover.Piece == null, $"the {kind} left the hand in the turn");
                Log($"{kind} swing-thrown: hand {rel:0.0} m/s at release, landed {flew.magnitude:0.0} m away, asleep after {(p.Asleep ? "yes" : "no")} ; {Watched()}");
            }

            // 3. the branch up the ramp, over the top, down into the snow
            var br = Piece("branch");
            if (br)
            {
                yield return TakeAt(br, 0.5f, "the branch to carry up the slope");
                if (R.Mover.Piece == br)
                {
                    ResetWatch();
                    yield return WalkTo(new Vector2(R.At(0f, HoldRig.TopZ0 + 1f).x, HoldRig.TopZ0 + 1f), 0.6f, "up the 20 deg slope with the branch", 40f);
                    Expect(arrived, "up the slope carrying the branch");
                    yield return FullGrab("03_branch_on_slope_top");
                    yield return WalkTo(new Vector2(R.At(0f, HoldRig.SnowZ0 + 4f).x, HoldRig.SnowZ0 + 4f), 0.6f, "down and into the knee-deep snow", 40f);
                    Expect(arrived, "into the snow carrying the branch");
                    Log($"branch carried up the slope and into the snow: {Watched()}");
                    yield return FullGrab("04_branch_in_snow");
                    yield return Tap(Key.F, "F: drop the branch on the snow");
                    yield return Idle(3f);
                    var g = R.One.Valley.Ground; var bp = br.transform.position;
                    Log($"branch dropped on the snow: its bottom {bp.y - br.RadiusM:0.00}, snow top {g.SurfaceHeight(bp.x, bp.z):0.00}, firm {((IFirmGround)g).FirmHeight(bp.x, bp.z):0.00} (sinks to the firm: the loose snow is not in the collider)");
                    yield return FullGrab("05_branch_rests_in_snow");
                    yield return WalkTo(new Vector2(R.At(0f, HoldRig.PadZ1 - 3f).x, HoldRig.PadZ1 - 3f), 0.8f, "back over the ramp to the pad", 60f);
                }
            }

            // 4. a six-piece pile by hand, in rest (a) and again in rest (b)
            foreach (bool ruleRest in new[] { false, true }) yield return PileByHand(ruleRest);
            recording = false; doing = "";

            // ---------------- the numbers (by script) ----------------
            yield return PileShrink(false); yield return PileShrink(true);
            yield return SnowLag();
            yield return Perf();
        }
        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);

        // a 6-piece crib (3 layers of 2, crossed) put down by script, let settle, then shrunk to 70 %
        static IEnumerator PileByHand(bool ruleRest)
        {
            placed.Clear(); told.Clear(); R.SetRuleRest(ruleRest); var spot = R.PileSpot + (ruleRest ? R.At(0f, 0f) - R.At(-3f, 0f) : Vector3.zero); spot.y = R.PileSpot.y; int n = 0;
            foreach (var kind in new[] { "pile log", "pile log", "pile branch", "pile branch", "pile stick", "pile stick" })
            {
                HoldPiece p = null; foreach (var q in R.Pieces) if (q.Kind == kind && Vector3.Distance(q.transform.position, spot) > 0.9f && !q.Held) { p = q; break; }
                if (!p) continue;
                yield return TakeAt(p, 0.5f, $"pile piece {n + 1}: the {kind}");
                if (R.Mover.Piece != p) continue;
                // stand so the hand is over the pile spot, then let go
                var face = new Vector3(spot.x, 0f, spot.z) - new Vector3(Feet.x, 0f, Feet.y); face.Normalize();
                var stand = new Vector3(spot.x, 0f, spot.z) - face * 0.78f;
                yield return WalkTo(new Vector2(stand.x, stand.z), 0.25f, $"carry the {kind} to the pile", 30f);
                yield return FaceFromWalker(spot); yield return AimAt(spot + Vector3.up * 0.3f, 0.8f); yield return Idle(0.8f);
                var handAt = R.Hand; var gripAt = R.Mover.GripPoint;
                string before = ""; foreach (var q in R.Pieces) if (q.Kind.StartsWith("pile") && q != p) before += $"{Vector3.Distance(Flat(q.transform.position), Flat(spot)):0.0} ";
                yield return Tap(Key.F, $"F: put the {kind} on the pile"); yield return Idle(1.2f); n++; placed[p] = p.transform.position;
                { string others = ""; foreach (var q in R.Pieces) if (q.Kind.StartsWith("pile") && q != p) others += $"{Vector3.Distance(Flat(q.transform.position), Flat(spot)):0.0} ";
                  Log($"  put the {kind}: hand was {Vector3.Distance(Flat(handAt), Flat(spot)):0.00} m from the spot, grip {Vector3.Distance(Flat(gripAt), Flat(spot)):0.00} m; it lies {Vector3.Distance(Flat(p.transform.position), Flat(spot)):0.00} m off; the other pile pieces before {before}/ after {others}(hand height {handAt.y - spot.y:0.00} m)"); }
            }
            yield return Idle(3f);
            yield return FullGrab(ruleRest ? "07_pile_by_hand_rest_b" : "06_pile_by_hand_rest_a");
            { float top = 0f; int near = 0, awake = 0; foreach (var q in R.Pieces) if (q.Kind.StartsWith("pile")) { if (Vector3.Distance(Flat(q.transform.position), Flat(spot)) < 1.6f) near++; top = Mathf.Max(top, q.transform.position.y + q.RadiusM - spot.y); if (!q.Asleep) awake++; }
              Expect(near >= 5, $"pile by hand, rest ({(ruleRest ? "b" : "a")}): {near} of {n} put on the spot, top {top:0.00} m, awake {awake}"); }
            placed.Clear(); R.SetRuleRest(false);
        }

        static IEnumerator PileShrink(bool ruleRest)
        {
            var r = R; r.SetRuleRest(ruleRest);
            var at = r.At(ruleRest ? 5f : -5f, 14f); var made = new List<HoldPiece>();
            for (int layer = 0; layer < 3; layer++)
                for (int k = 0; k < 2; k++)
                {
                    var dir = layer % 2 == 0 ? Vector3.right : Vector3.forward; var side = layer % 2 == 0 ? Vector3.forward : Vector3.right;
                    made.Add(r.Lay(layer == 0 ? "crib log" : "crib branch", layer == 0 ? 1f : 1.2f, layer == 0 ? 15f : 4f, at + side * (k == 0 ? -0.3f : 0.3f), dir, layer * 0.26f));
                }
            float until = Time.time + 8f; while (Time.time < until) { int aw = 0; foreach (var p in made) if (!p.Asleep) aw++; if (aw == 0) break; yield return Tick(); }
            int awake0 = 0; foreach (var p in made) if (!p.Asleep) awake0++;
            var before = new Vector3[made.Count]; for (int k = 0; k < made.Count; k++) before[k] = made[k].transform.position;
            // shrink only the crib's pieces
            made.Sort((a, b) => a.transform.position.y.CompareTo(b.transform.position.y));
            int dropped = 0;
            foreach (var p in made) { p.ShrinkTo(0.7f); if (p.Frozen) { float gap = HoldRig.GapBelow(p, 1f); if (gap > 0.002f) { p.transform.position += Vector3.down * (gap - 0.002f); Physics.SyncTransforms(); dropped++; } } }
            float maxV = 0f; int woke = 0; until = Time.time + 3f;
            var wasAwake = new bool[made.Count];
            while (Time.time < until) { for (int k = 0; k < made.Count; k++) { if (!made[k].Asleep) wasAwake[k] = true; maxV = Mathf.Max(maxV, made[k].Body.isKinematic ? 0f : made[k].Body.linearVelocity.magnitude); } yield return Tick(); }
            foreach (var w in wasAwake) if (w) woke++;
            int floating = 0; float worst = 0f; foreach (var p in made) { float gap = HoldRig.GapBelow(p, 0.5f); if (gap > 0.01f) floating++; worst = Mathf.Max(worst, gap); }
            Log($"shrink 30 % in rest ({(ruleRest ? "b" : "a")}): settled awake {awake0}/6 before; after: {woke} woke, fastest {maxV:0.00} m/s, {floating} left floating (worst gap {worst:0.000} m){(ruleRest ? $", {dropped} rule poses dropped to their support" : "")}");
            yield return FullGrab(ruleRest ? "08_crib_shrunk_rule_b" : "07_crib_shrunk_physics_a");
        }

        // the snow-collider lag: a log on the snow patch; the ground under it dug 0.3 m, then 0.2 m packed snow put under it
        static IEnumerator SnowLag()
        {
            var r = R; r.SetRuleRest(false); var g = r.One.Valley.Ground; var ch = r.One.Valley.Chunks;
            foreach (var (near, lift) in new[] { (true, false), (true, true), (false, true) })
            {
                r.LiftOnRise = lift; int lifted0 = r.Lifted;
                var at = r.At(near ? (lift ? 6f : 2f) : -6f, HoldRig.SnowZ0 + 5f);
                if (near) r.Player.Place(at + Vector3.left * 2f, 90f); else r.Player.Place(r.At(0f, 14f), 0f);
                var log = r.Lay("snow log", 1f, 15f, new Vector3(at.x, ((IFirmGround)g).FirmHeight(at.x, at.z), at.z), Vector3.right, 0.02f);
                float until = Time.time + 6f; while (Time.time < until && !log.Asleep) yield return Tick();
                float rest = log.transform.position.y - log.RadiusM;
                Log($"snow lag ({(near ? "player 2 m away" : "player far")}, ground-rose lift {(lift ? "ON" : "off")}): log rests with its bottom at {rest:0.00}, snow top {g.SurfaceHeight(at.x, at.z):0.00}, firm {((IFirmGround)g).FirmHeight(at.x, at.z):0.00}");
                // dig 0.3 m out of the ground under it
                g.Nearest(at.x, at.z, out int ci, out int cj); int bakes0 = ch.Bakes; float t0 = Time.time; int frames = 0, bakeFrame = -1, fallFrame = -1;
                for (int dj = -3; dj <= 3; dj++) for (int di = -4; di <= 4; di++) { g.ChangeGround(ci + di, cj + dj, -0.3f); ch.Touch(ci + di, cj + dj); }
                while (frames < 450) { yield return Tick(); frames++; if (bakeFrame < 0 && ch.Bakes > bakes0) bakeFrame = frames; if (fallFrame < 0 && log.Body.linearVelocity.y < -0.2f) fallFrame = frames; if (bakeFrame > 0 && log.Asleep && frames > bakeFrame + 30) break; }
                float now = log.transform.position.y - log.RadiusM;
                Log($"  dug 0.3 m under it: collider baked after {bakeFrame} frames, log started falling at frame {fallFrame}, now bottom {now:0.00} (firm {((IFirmGround)g).FirmHeight(at.x, at.z):0.00}), gap below {HoldRig.GapBelow(log):0.000} m");
                // put 0.25 m packed snow back under it (the collider rises into the resting log)
                bakes0 = ch.Bakes; frames = 0; bakeFrame = -1; float maxUp = 0f;
                for (int dj = -3; dj <= 3; dj++) for (int di = -4; di <= 4; di++) { g.ChangeSnow(ci + di, cj + dj, 0.25f); g.ChangePacked(ci + di, cj + dj, 0.25f); ch.Touch(ci + di, cj + dj); }
                while (frames < 450) { yield return Tick(); frames++; if (bakeFrame < 0 && ch.Bakes > bakes0) bakeFrame = frames; maxUp = Mathf.Max(maxUp, log.Body.linearVelocity.y); if (bakeFrame > 0 && frames > bakeFrame + 60) break; }
                float firm = ((IFirmGround)g).FirmHeight(at.x, at.z); now = log.transform.position.y - log.RadiusM;
                Log($"  0.25 m packed put under it: collider baked after {bakeFrame} frames, log bottom {now:0.00} vs firm {firm:0.00} ({(now < firm - 1f ? "FELL THROUGH the ground" : now < firm - 0.02f ? $"SUNK {firm - now:0.00} m inside the snow" : "on top")}), fastest pop up {maxUp:0.00} m/s, asleep {log.Asleep}, lifted by the rule {r.Lifted - lifted0}");
                if (near) yield return FullGrab("09_snow_lag_log");
                r.Remove(log);
            }
            r.LiftOnRise = true;
        }

        // 100 then 500 resting pieces: Physics.Simulate timed; awake/asleep; rest (b) frozen; all awake
        static IEnumerator Perf()
        {
            var r = R; r.SetRuleRest(false); Physics.simulationMode = SimulationMode.Script; r.TimePhysics = true;
            r.Player.Place(r.At(0f, HoldRig.PadZ0 + 1f), 0f);
            var made = new List<HoldPiece>(); int heaps = 0;
            IEnumerator LayHeaps(int total)
            {
                while (made.Count < total)
                {
                    int h = heaps++; float u = -8f + (h % 9) * 2f, z = HoldRig.PadZ0 + 2f + (h / 9) * 2.2f;
                    var at = r.At(u, z);
                    for (int k = 0; k < 20 && made.Count < total; k++)
                    {
                        int layer = k / 4, i = k % 4; var dir = layer % 2 == 0 ? Vector3.right : Vector3.forward; var side = layer % 2 == 0 ? Vector3.forward : Vector3.right;
                        bool lg = layer % 2 == 0; made.Add(r.Lay(lg ? "perf log" : "perf stick", 1f, lg ? 15f : 0.5f, at + side * (-0.36f + i * 0.24f), dir, layer * 0.24f));
                    }
                    yield return null;
                }
            }
            IEnumerator Measure(string what, int steps)
            {
                float sum = 0f, worst = 0f; int awake = 0;
                for (int k = 0; k < steps; k++) { yield return Tick(); sum += r.LastSimMs; worst = Mathf.Max(worst, r.LastSimMs); }
                foreach (var p in r.Pieces) if (!p.Asleep) awake++;
                Log($"perf {what}: {r.Pieces.Count} pieces, awake {awake}, asleep/frozen {r.Pieces.Count - awake}; Physics.Simulate mean {sum / steps:0.000} ms, worst {worst:0.000} ms ({steps} frames)");
            }
            IEnumerator Settle(float s) { float until = Time.time + s; while (Time.time < until) { bool any = false; foreach (var p in made) if (!p.Asleep) { any = true; break; } if (!any) break; yield return Tick(); } }
            yield return LayHeaps(100); yield return Measure("100 dropped (settling)", 30); yield return Settle(12f); yield return Measure("100 resting", 90);
            yield return LayHeaps(500); yield return Settle(15f); yield return Measure("500 resting (a)", 90);
            yield return FullGrab("12_perf_500");
            r.SetRuleRest(true); { float until = Time.time + 3f; while (Time.time < until) yield return Tick(); } yield return Measure("500 resting (b) frozen rule poses", 90);
            r.SetRuleRest(false); foreach (var p in made) p.Body.WakeUp(); yield return Measure("500 all woken (a)", 30);
            foreach (var p in made) p.ShrinkTo(0.7f); yield return Measure("500 shrunk to 70 % (a)", 60);
            r.TimePhysics = false; Physics.simulationMode = SimulationMode.FixedUpdate;
        }
    }

    public sealed class HoldGrabber : MonoBehaviour
    {
        public System.Action OnEnd;
        void OnEnable() => StartCoroutine(Loop());
        IEnumerator Loop() { var w = new WaitForEndOfFrame(); while (true) { yield return w; OnEnd?.Invoke(); } }
    }
}
