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
        static string Stills = "../reports/playtest/2026-12-12_hold3/";
        // HOLD-B (Coder 3): the same take with Tab pressed first (mover B), stills to 2026-12-12_holdB, the editor left open
        static bool takeB, stayOpen;
        public static void TakeB() { takeB = true; stayOpen = true; Stills = "../reports/playtest/2026-12-12_holdB/"; Take(); }
        // HOLD-FEEL 2: the camera only: the pitch table (before = the old boom, after = the bench's) and a clip of looking up and
        // down three times fast and three times slow with each; stills to 2026-12-12_holdcam
        static bool camOnly;
        // HOLD-FEEL 9: the take-from-the-bottom-of-a-pile leg alone (stills to 2026-12-12_holdbottom); also part of the full take
        static bool bottomOnly;
        // the Lead 12-13 (PC1's HOLDRUN pass left it open): a toss onto a dumped heap, alone (stills to 2026-12-13_holdtoss); also in the full take
        static bool tossOnly;
        // the full take without the spin rule (the before of the 12-13 fix), stills and log to 2026-12-13_hold_nospin
        public static void TakeNoSpinRule() { HoldRig.SpinRestOn = false; Stills = "../reports/playtest/2026-12-13_hold_nospin/"; Take(); }
        public static void TakeSpinRule() { HoldRig.SpinRestOn = true; Stills = "../reports/playtest/2026-12-13_hold_spin/"; Take(); }
        public static void TossHeapOnly() { tossOnly = true; Stills = "../reports/playtest/2026-12-13_holdtoss/"; Take(); }
        [MenuItem("Survival/HOLDRUN take legs only (bottom of a pile, dumped heap)")]
        public static void BottomOnly() { bottomOnly = true; Stills = "../reports/playtest/2026-12-12_holdbottom/"; Take(); }
        public static void CamSweep() { camOnly = true; Stills = "../reports/playtest/2026-12-12_holdcam/"; Take(); }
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
            running = true; errors = 0; fails = 0; firstError = ""; reachMax = 0f; reachWhere = ""; results.Clear(); kb = null; mouse = null; keys.Clear(); look = Vector2.zero; recording = false; grabber = null;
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
            Debug.Log($"HOLDRUN held piece (B, the carry and point hold: not dragged, not still travelling from a take) nearest point from the chest, worst over the run: {reachMax:0.00} m ({reachWhere})");
            if (reachMax > 1.5f) { fails++; Debug.Log("HOLDRUN NOT REACHED a held piece stays within arm's reach all run"); }
            Debug.Log($"HOLDRUN errors logged: {errors}, not reached: {fails}" + (errors > 0 ? " (first: " + firstError + ")" : ""));
            Debug.Log(ok ? "HOLDRUN PASSED" : "HOLDRUN FAILED");
            EditorApplication.playModeStateChanged += HealInput;
            EditorApplication.isPlaying = false;
            if (stayOpen) { stayOpen = false; takeB = false; Stills = "../reports/playtest/2026-12-12_hold3/"; Debug.Log("HOLDRUN done (editor left open)"); }
            else EditorApplication.delayCall += () => EditorApplication.Exit(ok ? 0 : 1);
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
            var ms = new MouseState { delta = look, scroll = new Vector2(0f, scrollQ) };
            if (rmb) ms = ms.WithButton(MouseButton.Right); if (lmb) ms = ms.WithButton(MouseButton.Left);
            InputSystem.QueueStateEvent(mouse, ms);
            look = Vector2.zero; scrollQ = 0f;
            InputSystem.Update();
        }
        static HoldGrabber grabber;

        // ---------------- hands, frames ----------------
        static Keyboard kb; static Mouse mouse;
        static readonly HashSet<Key> keys = new HashSet<Key>(); static Vector2 look; static string doing = "";
        static bool recording; static int frameN, gameFrame; static readonly List<string> captions = new List<string>(); static string lastCaption = "";
        static Texture2D canvas; static Color32[] bandPx; static string saveFull;

        static IEnumerator Tick(int n = 1) { for (int k = 0; k < n; k++) { if (placed.Count > 0) WatchPlaced(); if (speedOf != null) SpeedStep(); if (capOf != null) CapWatch(); ReachStep(); yield return null; } }
        // the fastest any of these pieces went (sideways, up, in all) while speedOf is set: a pile that "launches" shows here
        static List<HoldPiece> speedOf; static float fastSide, fastUp, fastAll; static string fastWho = "";
        static void SpeedStep()
        {
            foreach (var q in speedOf)
            {
                if (!q || q.Held || q.Body.isKinematic) continue; var v = q.Body.linearVelocity; float side = new Vector2(v.x, v.z).magnitude;
                if (side > fastSide) { fastSide = side; fastWho = q.Kind; } fastUp = Mathf.Max(fastUp, v.y); fastAll = Mathf.Max(fastAll, v.magnitude);
            }
        }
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
                if (k % 90 == 89) { if ((Feet - last).magnitude < 0.25f && keys.Contains(Key.W)) stuck++; else stuck = 0; last = Feet; if (stuck >= 3) { Log($"    walk stuck at ({Feet.x:0.00}, {Feet.y:0.00}) going to ({to.x:0.00}, {to.y:0.00}); held {(R.Mover.Piece ? R.Mover.Piece.Kind : "-")}, pointing {R.Pointing}"); break; } }
            }
            keys.Remove(Key.W); yield return Tick(4);
        }

        // ---- what the take watches every frame while something is held ----
        static float maxGap, maxSpin, walkerPop, lastWalkerY, maxPullLift; static int gapFrames, seenCam;
        static void ResetWatch() { maxRoll = 0f; maxGap = 0f; maxSpin = 0f; walkerPop = 0f; maxPullLift = 0f; gapFrames = 0; seenCam = 0; lastWalkerY = R.Player.transform.position.y; }
        static void Watch()
        {
            var r = R; var m = r.Mover; var y = r.Player.transform.position.y;
            walkerPop = Mathf.Max(walkerPop, Mathf.Abs(y - lastWalkerY) - 0.06f); lastWalkerY = y;   // more than a normal step of the feet in one frame
            if (!m.Piece) return;
            float gap = Vector3.Distance(m.GripPoint, r.Hand); maxGap = Mathf.Max(maxGap, gap); gapFrames++;
            maxSpin = Mathf.Max(maxSpin, Vector3.ProjectOnPlane(m.Piece.Body.angularVelocity, m.Piece.Axis).magnitude); maxRoll = Mathf.Max(maxRoll, Mathf.Abs(Vector3.Dot(m.Piece.Body.angularVelocity, m.Piece.Axis))); maxPullLift = Mathf.Max(maxPullLift, m.LiftKg);
            var eye = r.Cam.transform.position; if (Vector3.Distance(m.Piece.NearestOnAxis(eye), eye) <= m.Piece.RadiusM + 0.35f) seenCam++;
            // HOLD-A3 torch: the angle off the hand's line, how high the far end stays, and frames any part is on the ground
            var pc = m.Piece; var ph = m as PhysicsHold; var sh = m as SlideHold; var fg = (IFirmGround)r.One.Valley.Ground;
            float ca = pc.A.y - pc.RadiusM - fg.FirmHeight(pc.A.x, pc.A.z), cb = pc.B.y - pc.RadiusM - fg.FirmHeight(pc.B.x, pc.B.z);
            bool aFar = Vector3.Distance(pc.A, m.GripPoint) > Vector3.Distance(pc.B, m.GripPoint);
            farClearMin = Mathf.Min(farClearMin, aFar ? ca : cb); if (Mathf.Min(ca, cb) < 0.03f) groundFrames++;
            bool torch = ph != null ? ph.Torch : sh != null && sh.Torch; float terr = ph != null ? ph.TorchErrDeg : sh != null ? sh.TorchErrDeg : 0f;
            if (torch) { torchErrMax = Mathf.Max(torchErrMax, terr); torchErrSum += terr; torchN++; }
        }
        static float torchErrMax, torchErrSum, farClearMin = 9f; static int torchN, groundFrames;
        static void ResetTorch() { torchErrMax = 0f; torchErrSum = 0f; torchN = 0; farClearMin = 9f; groundFrames = 0; }
        static string TorchStats() => torchN == 0 ? "NOT held as a torch" : $"torch: off the hand's line mean {torchErrSum / torchN:0} deg, max {torchErrMax:0} deg; far end at least {farClearMin:0.00} m above the ground; frames on the ground {groundFrames}";
        static bool TorchOk() => torchN > 0 && torchErrMax < 25f && groundFrames == 0 && maxSpin < 4f;
        static string Watched() => $"grip gap max {maxGap:0.00} m, tumble max {maxSpin:0.0} rad/s, roll about its own axis max {maxRoll:0.0} rad/s, lifted max {maxPullLift:0} kg, walker pops {Mathf.Max(0f, walkerPop):0.000} m, camera inside {seenCam} frames";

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
        static float pokeMoved, pokeTipNear, pokeErrMax;
        static Vector3 PokeTip(HoldPiece st) { var g = R.Mover.GripPoint; return Vector3.Distance(st.A, g) > Vector3.Distance(st.B, g) ? st.A : st.B; }
        static Vector3 OnGround(Vector3 a) { a.y = R.One.Valley.Ground.SurfaceHeight(a.x, a.z) + 0.02f; return a; }
        // stand 1.3 m off the target's middle, point at bare ground short of it, then sweep the aim through it at its own height
        static IEnumerator PokeAt(HoldPiece st, HoldPiece tg, string still, float standM = 1.3f)
        {
            var mid = Vector3.Lerp(tg.A, tg.B, 0.5f); var side = Vector3.Cross(tg.Axis, Vector3.up); side.y = 0f; side.Normalize();
            if (Vector3.Dot(side, R.Player.transform.position - mid) < 0f) side = -side;
            if (rmb) { rmb = false; yield return Tick(10); }
            var stand = mid + side * standM;
            yield return WalkTo(new Vector2(stand.x, stand.z), 0.12f, $"stand {standM:0.0} m off the {tg.Kind}'s middle", 20f);
            yield return FaceFromWalker(mid); yield return AimAt(OnGround(mid + side * 0.55f), 0.5f);
            rmb = true; yield return Tick(20);
            var from = OnGround(mid + side * (standM - 1.18f)); var to = OnGround(mid - side * 0.25f); from.y += tg.RadiusM - 0.02f; to.y += tg.RadiusM - 0.02f;
            yield return AimAt(from, 0.5f);
            pokeTipNear = 99f; pokeErrMax = 0f; var at0 = tg.transform.position;
            doing = $"sweep the aim through the {tg.Kind}: the stick pushes it with its capped pull";
            for (int k = 0; k < 45; k++)
            {
                LookToward(Vector3.Lerp(from, to, Mathf.Clamp01(k / 35f)), 0.5f, 6f); yield return Tick();
                var tp = PokeTip(st); pokeTipNear = Mathf.Min(pokeTipNear, Vector3.Distance(tp, tg.NearestOnAxis(tp))); pokeErrMax = Mathf.Max(pokeErrMax, R.PointErrDeg);
            }
            yield return Idle(1.5f);
            pokeMoved = Vector2.Distance(new Vector2(at0.x, at0.z), new Vector2(tg.transform.position.x, tg.transform.position.z));
            yield return FullGrab(still);
        }
        static IEnumerator PointProbe()
        {
            const string md = "", sx = "";
            var st = Piece("stick"); var tg = Piece("branch"); var lg = Piece("log");
            if (!st || !tg || !lg) { Expect(false, "the stick, the branch and the log on the bench, to point with"); yield break; }
            if (R.Mover.Piece != st || !R.SlideMover.Torch) { Expect(false, "the stick held by its end as a torch (B), to point with"); yield break; }
            var mid = Vector3.Lerp(tg.A, tg.B, 0.5f); var side = Vector3.Cross(tg.Axis, Vector3.up); side.y = 0f; side.Normalize();
            if (Vector3.Dot(side, R.Player.transform.position - mid) < 0f) side = -side;
            var stand = mid + side * 1.3f;
            yield return WalkTo(new Vector2(stand.x, stand.z), 0.12f, "stand 1.3 m off the branch's middle", 20f);
            yield return FaceFromWalker(mid);
            var bare = OnGround(mid + side * 0.55f);
            yield return AimAt(bare, 0.6f);
            yield return FullGrab("13a_torch_before_point" + sx);
            var before = tg.transform.position;
            rmb = true; doing = "right mouse held: the stick points at the crosshair";
            yield return Tick(30);
            bool inA = R.Pointing && R.Mover == (IHoldMover)R.SlideMover;
            float settled = R.PointErrDeg, landedBare = Vector3.Distance(PokeTip(st), R.PointAt); bool ghostOff = !R.HasGhost;
            yield return FullGrab("13b_pointing" + sx);
            // held still, then a slow look 25 deg round and back: the tip follows; the shake of the held stick, measured
            ShakeReset(st); for (int k = 0; k < 30; k++) { yield return Tick(); ShakeStep(st); } string shakeStill = ShakeText();
            float worst = 0f; var me = R.Player.transform.position; var lookL = me + Quaternion.AngleAxis(25f, Vector3.up) * (bare - me);
            ShakeReset(st);
            for (int k = 0; k < 50; k++) { LookToward(k < 25 ? lookL : bare, 0.15f, 2f); yield return Tick(); ShakeStep(st); if (k > 8) worst = Mathf.Max(worst, R.PointErrDeg); }
            string shakeTurn = ShakeText();
            yield return AimAt(bare, 0.4f);
            float drift = Vector3.Distance(before, tg.transform.position);
            // pressed into the ground (the aim 0.5 m under it): the stick stops on the ground, bends off the aim, springs back when free
            float minUp = 99f, bendMax = 0f; var under = bare + Vector3.down * 0.5f;
            doing = "aim into the ground: the stick stops on it";
            for (int k = 0; k < 30; k++) { LookToward(under, 0.4f, 6f); yield return Tick(); var tp = PokeTip(st); minUp = Mathf.Min(minUp, tp.y - R.One.Valley.Ground.SurfaceHeight(tp.x, tp.z)); bendMax = Mathf.Max(bendMax, R.PointErrDeg); }
            yield return AimAt(bare, 0.3f); yield return Tick(15); float back = R.PointErrDeg;
            rmb = false; yield return Tick(20);
            // the pokes: the 3 kg branch, then the 15 kg log; each one's speed is capped by its weight (HOLD-FEEL 10)
            var watch = new List<HoldPiece> { tg }; capFast = 0f; capOver = 0f; capOf = watch;
            yield return PokeAt(st, tg, "13c_poke_branch"); float movedB = pokeMoved, nearB = pokeTipNear; float fastB = capFast, overB = capOver;
            capFast = 0f; capOver = 0f; watch[0] = lg;
            yield return PokeAt(st, lg, "13d_poke_log"); float movedL = pokeMoved, nearL = pokeTipNear; float fastL = capFast, overL = capOver; capOf = null;
            rmb = false; yield return Tick(30);
            bool backToB = R.Mover == (IHoldMover)R.SlideMover && R.Mover.Piece == st && R.SlideMover.Torch;
            Log($"point: held as B while pointing {inA}; settled {settled:0.0} deg off the line to the crosshair, tip {landedBare:0.00} m from the crosshair point; worst {worst:0.0} deg while looking 25 deg round slowly; ghost off {ghostOff}; " +
                $"shake held still {shakeStill}; looking round {shakeTurn}; the branch moved {drift:0.00} m before any poke");
            Log($"point into the ground: the tip stayed at least {minUp:0.00} m above it, {back:0.0} deg off 0.5 s after the aim came free");
            Log($"point poke (speed cap = clamp({R.Hold.pushCapK:0.#} / kg, {R.Hold.pushCapMinMS:0.0}, {R.Hold.pushCapMaxMS:0.0}) m/s): the {tg.Mass:0} kg branch moved {movedB:0.00} m, fastest {fastB:0.00} m/s (cap {R.PushCapMS(tg.Mass):0.00}, over it by {overB:0.00}); " +
                $"the {lg.Mass:0} kg log moved {movedL:0.00} m, fastest {fastL:0.00} m/s (cap {R.PushCapMS(lg.Mass):0.00}, over it by {overL:0.00}); tip within {nearB:0.00} / {nearL:0.00} m of them; worst over the cap: {capWhy}");
            Expect(inA && settled < 10f && ghostOff && drift < 0.02f && backToB, "point: right mouse points the stick, its tip on the crosshair; let go, it is back in the torch carry");
            Expect(minUp > -0.02f && back < 10f, "point: pressed into the ground the stick stays on it and comes back when free");
            Expect(movedB > 0.05f && overB < 0.05f && overL < 0.05f, "point: the stick shoves the wood it touches; none goes faster than its weight's cap");
            yield return ReleaseLeg(st, lg);
            yield return SlopePoint(st);
        }
        // the touched piece's speed against its cap while a poke runs
        static List<HoldPiece> capOf; static float capFast, capOver; static string capWhy = "";
        static void CapWatch()
        {
            foreach (var q in capOf) { if (!q || q.Held) continue; float v = q.Body.linearVelocity.magnitude; capFast = Mathf.Max(capFast, v); float o = v - R.PushCapMS(q.Mass); if (o > capOver) { capOver = o; capWhy = $"{q.Kind} at {v:0.00} m/s: its max now {q.Body.maxLinearVelocity:0.00}, capped {R.CappedNow}, v {q.Body.linearVelocity}, t {Time.time:0.00}"; } }
        }
        // letting go of the right mouse with the tip pressed into the log, 5 times: the fastest any piece goes over the next 2 s
        static IEnumerator ReleaseLeg(HoldPiece st, HoldPiece lg)
        {
            float worst = 0f; string who = "-"; int through = 0;
            for (int t = 0; t < 5; t++)
            {
                var mid = Vector3.Lerp(lg.A, lg.B, 0.5f); var side = Vector3.Cross(lg.Axis, Vector3.up); side.y = 0f; side.Normalize();
                if (Vector3.Dot(side, R.Player.transform.position - mid) < 0f) side = -side;
                var stand = mid + side * 1.3f;
                yield return WalkTo(new Vector2(stand.x, stand.z), 0.15f, "stand by the log to press the stick into it", 20f);
                yield return FaceFromWalker(mid);
                var into = OnGround(mid - side * (0.1f + 0.05f * t)); into.y += lg.RadiusM;
                rmb = true; yield return AimAt(into, 0.6f); yield return Tick(20);
                int th0 = R.ReleaseThrough; rmb = false;
                for (int k = 0; k < 120; k++)
                {
                    yield return Tick();
                    foreach (var q in R.Pieces) { if (!q || q.Held) continue; float v = q.Body.linearVelocity.magnitude; if (v > worst) { worst = v; who = q.Kind; } }
                }
                through += R.ReleaseThrough - th0;
            }
            Log($"release: right mouse let go with the tip pressed into the log, 5 times: fastest piece after {worst:0.00} m/s ({who}); pairs passed through on the way back {through}");
            Expect(worst < 0.5f, "release: letting go of the right mouse flings nothing");
        }
        // facing the 20 deg ramp up close, the stick held and pointed at the slope at several heights: it stays in the hands
        static IEnumerator SlopePoint(HoldPiece st)
        {
            var back = R.Player.transform.position; var foot = R.At(1.5f, HoldRig.UpZ0 - 0.5f);
            yield return WalkTo(new Vector2(foot.x, foot.z), 0.2f, "up close to the foot of the ramp", 30f);
            var up = OnGround(R.At(1.5f, HoldRig.UpZ0 + 3f));
            yield return FaceFromWalker(up);
            float far = 0f;
            for (int pass = 0; pass < 2; pass++)
            {
                rmb = pass == 1;
                for (int k = 0; k < 4; k++)
                {
                    yield return AimAt(OnGround(R.At(1.5f, HoldRig.UpZ0 + 0.5f + k * 1.5f)), 0.5f); yield return Tick(15);
                    if (R.Mover.Piece == st) far = Mathf.Max(far, HeldReach());
                }
            }
            rmb = false; yield return Tick(20);
            PutWalker(back); yield return Tick(10);
            Log($"facing the ramp up close: the held stick's nearest point at most {far:0.00} m from the chest (carried, then pointed up the slope)");
            Expect(R.Mover.Piece == st && far < 1.3f, "facing a slope up close the held stick stays in the hands");
        }
        // the held piece's nearest point from the chest, m; the run's worst (any hold but a drag)
        static float HeldReach() { var hp = R.Mover.Piece; if (!hp) return 0f; var c = R.Player.transform.position + Vector3.up * 1.2f; return Vector3.Distance(hp.NearestOnAxis(c), c); }
        static float reachMax, reachSkipTo; static string reachWhere = "";
        static void ReachStep() { if (!R || !R.Mover.Piece || R.Dragging || R.Mover != (IHoldMover)R.SlideMover || R.SlideMover.Travelling || Time.time < reachSkipTo) return; float d = HeldReach(); if (d > reachMax) { reachMax = d; reachWhere = $"{R.Mover.Piece.Kind}, {doing}; mover {(R.Mover == (IHoldMover)R.SlideMover ? "B" : "A")}, torch {R.SlideMover.Torch}, pointing {R.Pointing}, piece at {R.Mover.Piece.transform.position}, walker at {R.Player.transform.position}, grip {R.SlideMover.GripPoint}, t {Time.time:0.0}"; } }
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
        // walking with something held, a player looks ahead (looking down is how a held piece is set down)
        static IEnumerator LookAhead()
        {
            var f = R.One.Valley.Camera.transform.forward; f.y = 0f; f.Normalize();
            yield return AimAt(R.Player.transform.position + f * 10f + Vector3.up * 1.6f, 0.5f);
        }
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
                // aim, let the calm boom settle (0.25 s), aim again: the crosshair is on the point the moment F goes
                var aimP = Vector3.Lerp(p.A, p.B, along);
                yield return FaceFromWalker(aimP); yield return AimAt(aimP, 0.4f); yield return Idle(0.4f); yield return AimAt(aimP, 0.25f);
                var near = new List<(HoldPiece q, Vector3 at)>(); foreach (var q in R.Pieces) if (q && q != p) near.Add((q, q.transform.position));
                yield return Tap(Key.F, "F: " + what);
                if (R.Mover.Piece && R.Mover.Piece != p)
                {
                    Log($"  F took the wrong piece ({R.Mover.Piece.Kind}, {R.AimWhy(p)}); set straight back down");
                    // HOLD-FEEL 8: F puts it where the crosshair is: look back at where it lay first (not at the piece wanted)
                    var wrong = R.Mover.Piece; var back = wrong.transform.position; foreach (var (q, at) in near) if (q == wrong) back = at;
                    yield return AimAt(back - Vector3.up * wrong.RadiusM, 0.4f); yield return Tick(3);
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
            if (takeB) { yield return Tap(Key.F3, "F3: debug on"); yield return Tap(Key.Tab, "Tab: override to mover B"); }
            wrongTakes = 0; Log($"bench ready: {r.Pieces.Count} pieces, mover {r.Mover.Name}, rest {(r.RuleRest ? "b (default)" : "a")}");
            if (camOnly) { camOnly = false; yield return CamRun(); recording = false; doing = ""; yield break; }
            if (tossOnly) { tossOnly = false; yield return TossOntoHeaps(); recording = false; doing = ""; yield break; }
            if (bottomOnly) { bottomOnly = false; yield return BottomTake(false, false); yield return BottomTake(true, false); yield return BottomTake(false, true); yield return BottomTake(true, true); yield return DumpTakes(); recording = false; doing = ""; yield break; }
            yield return FullGrab("00_bench");
            // HOLD-FEEL 4: the debug lines only with F3
            if (!takeB) { yield return Tap(Key.F3, "F3: debug lines on"); yield return FullGrab("00b_bench_f3_debug"); yield return Tap(Key.F3, "F3: debug lines off"); }

            // 1. the light pieces: by the end (walk a circle), then by the middle and thrown with G
            var flights = new List<string>();
            foreach (var kind in new[] { "twig", "stick", "branch", "log" })
            {
                var p = Piece(kind); if (!p) { Expect(false, kind + " on the bench"); continue; }
                float endShare = Mathf.Min(0.08f / p.LengthM, 0.2f);
                float endAlong = Vector3.Distance(p.A, R.Player.transform.position) < Vector3.Distance(p.B, R.Player.transform.position) ? endShare : 1f - endShare;
                if (kind == "stick") { yield return ApproachAndAim(p, endAlong, "aim at the stick at the feet"); yield return Idle(0.3f); Log($"lit before F: {(R.Lit ? R.Lit.Kind : "nothing")} (want the stick)"); yield return FullGrab("01_lit_and_grip_mark"); }
                yield return TakeAt(p, endAlong, "the " + kind + " by its end");
                if (R.Mover.Piece != p) continue;
                yield return Idle(0.6f);
                bool torch = kind == "stick" || kind == "branch";
                if (torch)
                {
                    yield return LookAhead();
                    doing = "walk straight holding the " + kind + " like a torch"; ResetWatch(); ResetTorch(); keys.Add(Key.W);
                    for (int k = 0; k < 75; k++) { Watch(); yield return Tick(); }
                    Log($"{kind} by its end, walking straight: {TorchStats()}; {Watched()}");
                    Expect(TorchOk(), $"the {kind} carried like a torch, walking");
                    if (kind == "stick") yield return FullGrab("08_stick_torch_walking");
                    ResetTorch();
                }
                doing = "walk a circle holding the " + kind + " by its end"; keys.Add(Key.W); ResetWatch(); ShakeReset(p);
                for (int k = 0; k < 150; k++) { Turn(2.4f); Watch(); yield return Tick(); ShakeStep(p); }
                keys.Remove(Key.W);
                Log($"{kind} by its end, walked a circle (72 deg/s): lifted {R.Mover.LiftKg:0.##} of {p.Mass:0.##} kg; {(torch ? TorchStats() + "; " : "")}{Watched()}");
                Log($"   {kind} lifted whole, mover {(R.Mover == (IHoldMover)R.PhysicsMover ? "A" : "B")}: shake {ShakeText()}");
                if (!takeB) Expect(R.Mover == (IHoldMover)R.SlideMover, $"the {kind} lifted whole is the rules hold B");
                // HOLD-FEEL 1: the director's shake, measured: the same log, the same circle, held by A (the F3 + Tab override)
                if (kind == "log" && !takeB)
                {
                    yield return Tap(Key.F, "F: let go of the log"); yield return Idle(1.5f);
                    yield return Tap(Key.F3, "F3: debug on"); yield return Tap(Key.Tab, "Tab: override to mover A");
                    yield return TakeAt(p, endAlong, "the log by its end, held by A (override)");
                    if (R.Mover.Piece == p)
                    {
                        yield return Idle(0.6f); keys.Add(Key.W); ShakeReset(p);
                        for (int k = 0; k < 150; k++) { Turn(2.4f); Watch(); yield return Tick(); ShakeStep(p); }
                        keys.Remove(Key.W);
                        Log($"   log lifted whole, mover {(R.Mover == (IHoldMover)R.PhysicsMover ? "A" : "B")} (override, for comparison): shake {ShakeText()}");
                        yield return Tap(Key.F, "F: let go of the log"); yield return Idle(1.5f);
                    }
                    yield return Tap(Key.F3, "F3: debug off (the override goes)");
                    yield return TakeAt(p, endAlong, "the log by its end again");
                    if (R.Mover.Piece != p) continue;
                }
                if (torch) Expect(TorchOk(), $"the {kind} carried like a torch, turning");
                // HOLD-FEEL 5: right mouse points the torch-held stick's tip at the crosshair; walked in, the tip shoves the branch
                if (kind == "stick" && !takeB) yield return PointProbe();
                if (kind == "branch") yield return FullGrab("02_branch_end_circle");
                yield return Tap(Key.F, "F: let go of the " + kind);
                yield return Idle(1.5f);

                // by the middle, then F with the crosshair on the ground 5 m down the pad (beyond the hands' reach: a toss onto it)
                yield return TakeAt(p, 0.5f, "the " + kind + " in the middle");
                if (R.Mover.Piece != p) continue;
                yield return Idle(0.5f);
                var away = R.At(0f, 0f) - R.At(0f, 1f); away.y = 0f; away.Normalize();
                if (kind == "branch") { yield return ReachLine(p, away); if (R.Mover.Piece != p) continue; }
                var aimPt = R.Player.transform.position + away * 5f; aimPt.y = ((IFirmGround)R.One.Valley.Ground).FirmHeight(aimPt.x, aimPt.z);
                yield return FaceFromWalker(aimPt); yield return AimAt(aimPt, 1.0f); yield return Idle(0.4f);
                var hand0 = R.Hand; ResetWatch();
                bool tossing = R.Tossing; var cross = R.CrossPt; var plan = R.TossLand; float planShort = R.TossShortM, dHands = R.CrossFromHandsM; var gh0 = R.Tossing ? R.TossLand : Vector3.zero; // 8b: the landing the ghost shows while F is held
                yield return Tap(Key.F, "F: let go (a toss onto the crosshair) of the " + kind);
                var v = R.LastThrowV; float up = Mathf.Asin(Mathf.Clamp(v.normalized.y, -1f, 1f)) * Mathf.Rad2Deg;
                if (kind == "log") yield return FullGrab("03_log_heave");
                // where it first comes down (its lowest point at the ground), then where it stops
                float until = Time.time + 6f; float first = -1f; var firm = (IFirmGround)R.One.Valley.Ground; int fr = 0;
                while (Time.time < until && !p.Asleep)
                {
                    fr++; if (first < 0f && fr > 4) { float low = Mathf.Min(p.A.y, p.B.y) - p.RadiusM; var c = p.transform.position; if (low <= firm.FirmHeight(c.x, c.z) + 0.04f) first = Flat(c - hand0).magnitude; }
                    yield return Tick();
                }
                var flew = p.transform.position - hand0; flew.y = 0f;
                Expect(R.Mover.Piece == null && tossing, $"F tossed the {kind} (crosshair {dHands:0.0} m from the hands)");
                float ghostErr = gh0 != Vector3.zero ? Flat(p.transform.position - gh0).magnitude : -1f;
                string row = $"{kind,-7} {p.Mass,6:0.##} kg   leaves at {v.magnitude,4:0.0} m/s, {up,3:0} deg up   comes down {first,4:0.0} m out, stops {flew.magnitude,4:0.0} m from the hand ({flew.magnitude - first:+0.0;-0.0} m after it came down); {(planShort > 0.05f ? $"falls {planShort:0.0} m short (capped)" : "reaches the crosshair")}, stops {Flat(p.transform.position - cross).magnitude:0.00} m from the crosshair point, {ghostErr:0.00} m from where the ghost showed";
                Expect(first > 0f && flew.magnitude - first < 1.2f, $"the thrown {kind} stops within about 1 m of where it came down");
                flights.Add(row); Log("thrown: " + row);
            }
            Log("toss table (F beyond reach, the same arm energy cap for every piece):"); foreach (var row in flights) Log("   " + row);

            // 2. the trunk: dragged at the side, no tether; 10 m straight, a 90 deg turn, up the 20 deg ramp
            var tr = Piece("trunk");
            if (tr)
            {
                float endShare = 0.04f; float endAlong = Vector3.Distance(tr.A, R.Player.transform.position) < Vector3.Distance(tr.B, R.Player.transform.position) ? endShare : 1f - endShare;
                yield return TakeAt(tr, endAlong, "the trunk by its end");
                if (R.Mover.Piece == tr)
                {
                    yield return Idle(1.0f);
                    Log($"trunk by its end, standing: lifted {R.Mover.LiftKg:0} of {tr.Mass:0} kg, dragging at the side {R.Dragging}");
                    if (!takeB) Expect(R.Mover == (IHoldMover)R.PhysicsMover, "the trunk dragged by its end is the physics hold A");
                    float u0 = 8.3f;
                    yield return Drag(tr, new Vector2(R.At(u0, 31.0f).x, 31.0f), "drag the trunk 10 m straight", "10_trunk_drag_straight");
                    yield return Drag(tr, new Vector2(R.At(1.5f, 31.0f).x, 31.0f), "turn 90 deg and drag it 6.8 m", "11_trunk_drag_turned");
                    yield return Drag(tr, new Vector2(R.At(1.5f, HoldRig.UpZ0 + 4.5f).x, HoldRig.UpZ0 + 4.5f), "drag it up the 20 deg ramp", "12_trunk_up_ramp");
                    // HOLD-FEEL 1: on over the crest (the trunk bridges it: can its far end leave the ground?) and down the far side
                    yield return Drag(tr, new Vector2(R.At(1.5f, HoldRig.TopZ0 + 3.5f).x, HoldRig.TopZ0 + 3.5f), "drag it over the crest onto the top", "12b_trunk_over_crest");
                    yield return Drag(tr, new Vector2(R.At(1.5f, HoldRig.DownZ0 + 3.5f).x, HoldRig.DownZ0 + 3.5f), "drag it down the far ramp", "12c_trunk_down_ramp");
                    var tr0 = tr.transform.position;
                    yield return Tap(Key.F, "F: let go of the trunk"); yield return Idle(1.5f);
                    // (let go on the ramp it may slide a little: wait for it to stop before going for its middle)
                    float stopBy = Time.time + 8f; while (Time.time < stopBy && !tr.Asleep && !tr.Frozen) yield return Tick();
                    float slid = Vector3.Distance(tr0, tr.transform.position);
                    Log($"trunk let go on the ramp: slid {slid:0.00} m more before it stopped, at rest {tr.Asleep || tr.Frozen}");
                    Expect(slid < 0.5f && (tr.Asleep || tr.Frozen), "the trunk let go on the ramp stays where it was let go");
                    // by its middle: too heavy to lift there
                    yield return TakeAt(tr, 0.5f, "the trunk in the middle");
                    if (R.Mover.Piece == tr)
                    {
                        if (!takeB) Expect(R.Mover == (IHoldMover)R.SlideMover, "the trunk taken in the middle (not dragged by an end) is the rules hold B");
                        var c0 = tr.transform.position; yield return Idle(1.0f);
                        Log($"trunk in the middle: lifted {R.Mover.LiftKg:0} of {tr.Mass:0} kg, its centre {(tr.transform.position.y - c0.y):+0.00;-0.00} m (cannot be lifted there)");
                        yield return Tap(Key.F, "F: let go of the trunk"); yield return Idle(1f);
                    }
                    yield return WalkTo(new Vector2(R.At(0f, HoldRig.PadZ1 - 4f).x, HoldRig.PadZ1 - 4f), 0.8f, "back down to the pad", 40f);
                }
            }

            // 3. the stick and the branch carried like torches (by an end) up the ramp, over the top, down into the snow
            foreach (var kind in new[] { "stick", "branch" })
            {
                var br = Piece(kind); if (!br) continue;
                float es = Mathf.Min(0.08f / br.LengthM, 0.2f);
                float ea = Vector3.Distance(br.A, R.Player.transform.position) < Vector3.Distance(br.B, R.Player.transform.position) ? es : 1f - es;
                yield return TakeAt(br, ea, $"the {kind} by its end, to carry up the slope");
                if (R.Mover.Piece != br) continue;
                yield return Idle(0.6f); yield return LookAhead();
                ResetWatch(); ResetTorch();
                yield return WalkTo(new Vector2(R.At(0f, HoldRig.TopZ0 + 1f).x, HoldRig.TopZ0 + 1f), 0.6f, $"up the 20 deg slope with the {kind} like a torch", 40f);
                Expect(arrived, $"up the slope carrying the {kind}");
                Log($"{kind} like a torch up the 20 deg slope: {TorchStats()}; {Watched()}");
                Expect(TorchOk(), $"the {kind} carried like a torch, up the slope");
                yield return FullGrab($"04_{kind}_torch_slope");
                ResetWatch(); ResetTorch();
                yield return WalkTo(new Vector2(R.At(0f, HoldRig.SnowZ0 + 4f).x, HoldRig.SnowZ0 + 4f), 0.6f, $"down and into the knee-deep snow with the {kind}", 40f);
                Expect(arrived, $"into the snow carrying the {kind}");
                Log($"{kind} like a torch down and into the knee-deep snow: {TorchStats()}; {Watched()}");
                Expect(TorchOk(), $"the {kind} carried like a torch, in the snow");
                yield return FullGrab($"05_{kind}_torch_snow");
                yield return Tap(Key.F, $"F: drop the {kind} on the snow");
                yield return Idle(3f);
                var g = R.One.Valley.Ground; var bp = br.transform.position;
                Log($"{kind} dropped on the snow: its bottom {bp.y - br.RadiusM:0.00}, snow top {g.SurfaceHeight(bp.x, bp.z):0.00}, firm {((IFirmGround)g).FirmHeight(bp.x, bp.z):0.00} (sinks to the firm: the loose snow is not in the collider)");
                yield return WalkTo(new Vector2(R.At(0f, HoldRig.PadZ1 - 3f).x, HoldRig.PadZ1 - 3f), 0.8f, "back over the ramp to the pad", 60f);
            }

            // 4. a six-piece stack by hand in rest (b): two logs side by side, two branches across them, two sticks across those
            yield return StackByHand();
            // 5. the support rule (HOLD-FEEL 7): dig under the stack and under a log with the pick, take the bottom piece
            yield return SupportProbe();
            // 6. HOLD-FEEL 9: take the bottom log of a three-layer pile; nothing may fly (the old take first, for the numbers)
            yield return BottomTake(false, false); yield return BottomTake(true, false); yield return BottomTake(false, true); yield return BottomTake(true, true);
            yield return DumpTakes();
            yield return QuickDrops();
            yield return TossOntoHeaps();
            recording = false; doing = "";

            // ---------------- the numbers (by script) ----------------
            yield return PileShrink(false); yield return PileShrink(true);
            yield return SupportCost(100); yield return SupportCost(500);
            yield return SnowLag();
            yield return Perf();
        }
        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
        static float maxRoll;

        static IEnumerator CamRun()
        {
            var cam = R.One.Valley.Camera; var sens = cam.Settings.mouseSens;
            var boom = new[] { ("before", HoldRig.OldBoom()), ("half", HoldRig.HalfBoom(cam.Settings)), ("after", HoldRig.BenchBoom(cam.Settings)) };
            foreach (var (name, b) in boom)
            {
                cam.Boom = b; var rows = new List<Vector3>();
                Log($"camera {name}: boom from {b.fromDeg} to {b.fullDeg} deg, up {cam.Settings.up:0.00} -> {b.up:0.00} m, back {cam.Settings.back:0.00} -> {b.back:0.00} m, right {cam.Settings.right:0.00} -> {b.right:0.00} m, damped {b.smoothS:0.00} s");
                Log("   pitch | camera: ahead  side  height | crosshair on the ground: ahead  side");
                for (int pd = 0; pd <= 70; pd += 5)
                {
                    cam.Pitch = pd; yield return Idle(1.2f);
                    var body = R.Player.transform.position; var inv = Quaternion.Inverse(Quaternion.Euler(0f, cam.Yaw, 0f));
                    var rel = inv * (cam.transform.position - body); string g = "  (none within 60 m)";
                    float best = 60f; Vector3 hitP = default; bool hit = false;
                    foreach (var h in Physics.RaycastAll(cam.transform.position, cam.transform.forward, 60f, ~0, QueryTriggerInteraction.Ignore))
                    { if (h.collider == R.Player.Controller || h.collider.name == "body keep-out" || h.distance >= best) continue; best = h.distance; hitP = h.point; hit = true; }
                    if (hit) { var rp = inv * (hitP - body); g = $"{rp.z,6:0.00} {rp.x,5:+0.00;-0.00}"; }
                    rows.Add(rel);
                    Log($"   {pd,5} | {rel.z,13:+0.00;-0.00} {rel.x,5:+0.00;-0.00} {rel.y,7:0.00} | {g}");
                    if (pd == 10 || pd == 35 || pd == 60) yield return FullGrab($"cam_{name}_{pd:00}deg");
                }
                float maxDy = 0f, maxDz = 0f, maxDx = 0f; int atY = 0, atZ = 0;
                for (int k = 1; k < rows.Count; k++)
                {
                    float dy = Mathf.Abs(rows[k].y - rows[k - 1].y) / 5f, dz = Mathf.Abs(rows[k].z - rows[k - 1].z) / 5f, dx = Mathf.Abs(rows[k].x - rows[k - 1].x) / 5f;
                    if (dy > maxDy) { maxDy = dy; atY = k * 5; } if (dz > maxDz) { maxDz = dz; atZ = k * 5; } maxDx = Mathf.Max(maxDx, dx);
                }
                Log($"   {name}: steepest change of height {maxDy * 100f:0.0} cm/deg (by {atY} deg), of distance {maxDz * 100f:0.0} cm/deg (by {atZ} deg), of side {maxDx * 100f:0.0} cm/deg");
            }
            // the clip: each boom, from 10 deg: three fast looks down to 60 and back (0.3 s each way), then three slow (1.5 s)
            foreach (var (name, b) in boom)
            {
                cam.Boom = b; cam.Pitch = 10f; yield return Idle(1.0f);
                foreach (var (speed, secs) in new[] { ("fast", 0.3f), ("slow", 1.5f) })
                {
                    float maxStep = 0f; var last = cam.transform.position - R.Player.transform.position;
                    doing = $"camera {name}: look down to 60 deg and back up, three times {speed} ({secs} s each way)";
                    for (int rep = 0; rep < 3; rep++)
                        for (int dir = 1; dir >= -1; dir -= 2)
                        {
                            int n = Mathf.CeilToInt(secs * 30f); float per = 50f / n * dir;
                            for (int k = 0; k < n; k++)
                            {
                                look += new Vector2(0f, -per / sens); yield return Tick();
                                var now = cam.transform.position - R.Player.transform.position;
                                // the camera's move a frame that is not the turn of the view about the pivot: what whips
                                maxStep = Mathf.Max(maxStep, (now - last).magnitude); last = now;
                            }
                        }
                    for (int k = 0; k < 20; k++) { yield return Tick(); var now = cam.transform.position - R.Player.transform.position; maxStep = Mathf.Max(maxStep, (now - last).magnitude); last = now; }
                    Log($"camera {name}, three {speed} looks down and up: the camera moved at most {maxStep * 100f:0.0} cm in one frame ({maxStep * 30f:0.00} m/s)");
                }
            }
            cam.Boom = HoldRig.BenchBoom(cam.Settings); doing = "";
        }

        // HOLD-FEEL 1: shake = how much the held piece's speed and spin change from one frame to the next (a steady carry or drag
        // changes them a little; a jittery physics hold flips them every frame). RMS and max over the frames watched.
        static Vector3 shV, shW; static bool shHave; static double shSumV, shSumW; static float shMaxV, shMaxW; static int shN;
        static void ShakeReset(HoldPiece p) { shPos = p.transform.position; shHave = false; shSumV = shSumW = 0; shMaxV = shMaxW = 0f; shN = 0; }
        static void ShakeStep(HoldPiece p)
        {
            var b = p.Body; var v = b.isKinematic ? Vector3.zero : b.linearVelocity; var w = b.isKinematic ? Vector3.zero : b.angularVelocity;
            if (b.isKinematic) { v = (p.transform.position - shPos) / Mathf.Max(1e-4f, Time.deltaTime); shPos = p.transform.position; w = Vector3.zero; }
            if (shHave) { float dv = (v - shV).magnitude, dw = (w - shW).magnitude; shSumV += dv * dv; shSumW += dw * dw; shMaxV = Mathf.Max(shMaxV, dv); shMaxW = Mathf.Max(shMaxW, dw); shN++; }
            shV = v; shW = w; shHave = true;
        }
        static Vector3 shPos;
        static string ShakeText() => shN == 0 ? "n/a" : $"dv rms {System.Math.Sqrt(shSumV / shN):0.000} m/s (max {shMaxV:0.00}), dw rms {System.Math.Sqrt(shSumW / shN):0.00} rad/s (max {shMaxW:0.0}) a frame";

        // drag the held trunk to a point: speed, pull, the walk's share, whether the walker was ever pulled back, how the trunk trails
        static IEnumerator Drag(HoldPiece tr, Vector2 to, string what, string still)
        {
            var from = tr.transform.position; float t0 = Time.time; var w0 = Feet; int back = 0, frames = 0; float pullSum = 0f, shareSum = 0f, trailSum = 0f; int trailN = 0; float trailMax = 0f;
            arrived = false; doing = what; int n = 40 * 30 * 3; var last = Feet; int stuck = 0; Vector2 prev = Feet; float bestGap = 0f;
            var fg = (IFirmGround)R.One.Valley.Ground; float offMax = 0f; int offFrames = 0; ShakeReset(tr);
            for (int k = 0; k < n; k++)
            {
                var d = to - Feet; float dist = d.magnitude; if (dist <= 0.5f) { arrived = true; break; }
                var ahead = Feet + d.normalized * Mathf.Min(6f, Mathf.Max(2.5f, dist));
                LookToward(On(ahead) + Vector3.up * 0.3f, 0.25f, 5f);
                var f = R.One.Valley.Camera.transform.forward; float yawErr = Vector3.SignedAngle(new Vector3(f.x, 0f, f.z), new Vector3(d.x, 0f, d.y), Vector3.up);
                if (Mathf.Abs(yawErr) < 35f) keys.Add(Key.W); else keys.Remove(Key.W);
                Watch(); yield return Tick();
                var step = Feet - prev; prev = Feet;
                // pulled back: the walker went against the way it was walking
                if (keys.Contains(Key.W) && Vector2.Dot(step, d.normalized) < -0.002f) back++;
                frames++; pullSum += R.DragN; shareSum += R.DragWalkShare; bestGap = Mathf.Max(bestGap, Vector3.Distance(R.Mover.GripPoint, R.Hand));
                // trailing: the trunk's line from the grip back, against the way the walker goes (0 = straight behind)
                var gp = R.Mover.GripPoint; var far = Vector3.Distance(tr.A, gp) > Vector3.Distance(tr.B, gp) ? tr.A : tr.B; var tail = Flat(far - gp);
                var wv = Flat(R.Player.FlatVelocity);
                if (wv.magnitude > 0.1f && tail.sqrMagnitude > 0.01f && k > 60) { float a = Vector3.Angle(tail, -wv); trailSum += a; trailN++; trailMax = Mathf.Max(trailMax, a); }
                { float off = far.y - tr.RadiusM - fg.FirmHeight(far.x, far.z); offMax = Mathf.Max(offMax, off); if (off > 0.05f) offFrames++; }
                ShakeStep(tr);
                if (!R.Mover.Piece) break;
                if (k % 150 == 149) { if ((Feet - last).magnitude < 0.2f && keys.Contains(Key.W)) stuck++; else stuck = 0; last = Feet; if (stuck >= 3) break; }
            }
            keys.Remove(Key.W); yield return Tick(4);
            var moved = Flat(tr.transform.position - from); float secs = Time.time - t0, walked = (Feet - w0).magnitude;
            Log($"{what}: walker {(arrived ? "arrived" : "did NOT arrive")}, {walked:0.0} m in {secs:0.0} s = {walked / Mathf.Max(0.1f, secs):0.00} m/s; the trunk moved {moved.magnitude:0.0} m, still held {(R.Mover.Piece == tr ? "yes" : "NO")}, lifted {R.Mover.LiftKg:0} of {tr.Mass:0} kg, pull mean {pullSum / Mathf.Max(1, frames):0} N, walk share mean x{shareSum / Mathf.Max(1, frames):0.00}; frames the walker went backwards {back}; trailing angle mean {trailSum / Mathf.Max(1, trailN):0} deg, max {trailMax:0} deg; grip gap max {bestGap:0.00} m");
            Log($"   {what}, mover {(R.Mover == (IHoldMover)R.PhysicsMover ? "A" : "B")}: far end off the ground max {offMax:0.00} m, {offFrames} of {frames} frames over 5 cm; shake {ShakeText()}");
            Expect(arrived && R.Mover.Piece == tr && back == 0, what);
            yield return FullGrab(still);
        }

        // hold the piece so the set-down ghost is over a point (as a player watches the ghost), then F. Facing the way given,
        // looking down at the spot, the walker steps with W/A/S/D (keys held while the miss is over 9 cm, let go under 5 cm).
        static float scrollQ; static bool rmb, lmb; const float SnapTol = HoldRig.SnapDeg + 0.2f;
        static IEnumerator Wheel(int notches) { for (int k = 0; k < Mathf.Abs(notches); k++) { scrollQ = 120f * Mathf.Sign(notches); yield return Tick(); yield return Tick(); } }
        // the ghost's line, deg (0..180: a line has no head)
        static float GhostLine() { var a = R.GhostRot * Vector3.up; return Mathf.Repeat(Mathf.Atan2(a.x, a.z) * Mathf.Rad2Deg, 180f); }
        static float LineDiff(float a, float b) => Mathf.DeltaAngle(a * 2f, b * 2f) * 0.5f;
        // HOLD-FEEL 3: over the stack, the wheel: +3 notches turn the ghost 15 deg (free, no snap), -3 bring it back, then
        // notch by notch until it snaps square (inside SnapDeg)
        static IEnumerator WheelProbe(HoldPiece p)
        {
            if (!R.HasGhost) { Expect(false, $"wheel: a ghost under the {p.Kind} ({R.NoGhostWhy})"); yield break; }
            // the aimed line (the held piece turned by the wheel) against the ghost's line: equal when free, within SnapDeg when squared
            float Aimed() { var a = Quaternion.Euler(0f, R.SetDownYawDeg, 0f) * p.Axis; return Mathf.Repeat(Mathf.Atan2(a.x, a.z) * Mathf.Rad2Deg, 180f); }
            int bad = 0, free = 0, snapped = 0, none = 0, hops = 0; float worstFree = 0f, worstSnap = 0f, lastSq = float.NaN;
            void Check(string what)
            {
                if (!R.HasGhost)
                {
                    none++; lastSq = float.NaN;
                    Log($"  wheel {what}: set-down yaw {R.SetDownYawDeg:+0;-0} deg, aimed line {Aimed():0.0}, no ghost ({R.NoGhostWhy})"); return;
                }
                float a = Aimed(), g = GhostLine(), d = Mathf.Abs(LineDiff(a, g));
                if (R.GhostSnapped) { if (!float.IsNaN(lastSq) && Mathf.Abs(LineDiff(lastSq, g)) > 0.5f && Mathf.Abs(LineDiff(lastSq, Aimed())) <= HoldRig.SnapDeg) hops++; lastSq = g; } else lastSq = float.NaN;
                if (R.GhostSnapped) { snapped++; worstSnap = Mathf.Max(worstSnap, d); if (d > SnapTol) bad++; } else { free++; worstFree = Mathf.Max(worstFree, d); if (d > 0.5f) bad++; }
                Log($"  wheel {what}: set-down yaw {R.SetDownYawDeg:+0;-0} deg, aimed line {a:0.0}, ghost {g:0.0} ({(R.GhostSnapped ? "squared" : "as aimed")}, {d:0.0} deg apart)");
            }
            float a0 = Aimed(); Check("at the start");
            doing = "wheel: notch by notch through 90 deg";
            for (int k = 0; k < 18; k++) { yield return Wheel(1); yield return Tick(2); Check($"+{k + 1}"); }
            float turned = LineDiff(a0, Aimed());
            Log($"wheel: 18 notches turned the aimed line {turned:+0.0;-0.0} deg (want 90); {free} free, {snapped} squared, {none} with no ghost at all, {hops} hops to another squared line while the aim was still inside the first one's window; free ghosts off the aim at most {worstFree:0.0} deg, squared at most {worstSnap:0.0} deg (window {HoldRig.SnapDeg})");
            Expect(none == 0 && hops == 0, "over the pile there is always a ghost (where F lets it go), and a squared ghost never hops to another neighbour inside the window");
            Expect(bad == 0 && Mathf.Abs(Mathf.Abs(turned) - 90f) < 1.5f && free > 0, "the wheel turns the set-down 5 deg a notch; the ghost follows it exactly, and snaps only within 7 deg (whether a square line lies in the 90 deg swept depends on how the pile fell; the next check wheels on until one does)");
            doing = "wheel: back to square";
            int n = 0; while (!R.GhostSnapped && n < 40) { yield return Wheel(1); yield return Tick(2); n++; }
            Expect(R.GhostSnapped, "the wheel reaches a squared set-down (inside the snap window)");
            doing = "";
        }
        static IEnumerator PutAt(HoldPiece p, Vector3 spot, Vector3 face, string what, bool wheel = false)
        {
            // HOLD-FEEL 8: stand where the crosshair can reach the spot (it cannot look nearer than about 1 m ahead of the feet)
            var stand = Flat(spot) - face * 1.2f;
            yield return WalkTo(new Vector2(stand.x, stand.z), 0.2f, what, 30f);
            yield return FaceFromWalker(spot + face * 3f);
            yield return AimAt(spot + face * 0.3f, 0.6f);
            // HOLD-FEEL 8: the ghost lies at the crosshair point (in the hands' reach): aim the crosshair so the ghost's centre is on
            // the spot (the point under the crosshair is on top of what is there; a few corrections for the pose's own offset)
            doing = what; var aim = spot + Vector3.up * 0.05f;
            for (int k = 0; k < 8; k++)
            {
                yield return AimAt(aim, 0.4f); yield return Tick(3);
                // out of the hands' reach (the walk stopped short) or too near to look at: step to 1.1 m off and aim again
                float off = Flat(spot - R.Player.transform.position).magnitude;
                if (R.HasCross && (R.CrossFromHandsM > HoldRig.SetReachM - 0.1f || off < 0.95f) && k < 6)
                {
                    var closer = Flat(spot) - face * 1.1f; yield return WalkTo(new Vector2(closer.x, closer.z), 0.12f, what + " (closer, in reach)", 15f);
                    yield return FaceFromWalker(spot + face * 3f); continue;
                }
                if (!R.HasGhost) { Log($"    aim {k}: no ghost ({R.NoGhostWhy})"); continue; }
                var err = Flat(spot - R.GhostPos);
                Log($"    aim {k}: aimed {Flat(aim - spot).magnitude:0.00} m off the spot, crosshair point {Flat(R.CrossPt - spot).magnitude:0.00} m off ({R.CrossPt.y - spot.y:+0.00;-0.00} up), ghost {err.magnitude:0.00} m off, {R.CrossFromHandsM:0.00} m from the hands, {R.GhostWhy}");
                if (err.magnitude < 0.03f) break;
                aim += err;
            }
            if (R.Tossing) Log($"  the spot is {R.CrossFromHandsM:0.00} m from the hands: beyond reach, F will toss");
            yield return Idle(0.8f);
            if (wheel) { yield return FullGrab("07b_wheel_before"); yield return WheelProbe(p); yield return FullGrab("07c_wheel_squared"); }
            var at2 = R.HasGhost ? R.GhostPos : p.transform.position;
            Log($"  over the spot: {(R.HasGhost ? "ghost" : $"the piece (no ghost: {R.NoGhostWhy}; it drops)")} {Vector3.Distance(Flat(at2), Flat(spot)):0.00} m from it");
            yield return Tap(Key.F, "F: " + what); yield return Idle(1.2f);
        }

        // six pieces stacked by hand in rest (b): logs side by side, branches across, sticks across the branches
        static int stackTries;
        static IEnumerator StackByHand()
        {
            placed.Clear(); told.Clear(); R.SetRuleRest(true); stackTries = 0;
            var spot = R.At(-3f, 27f); var zf = Flat(R.At(0f, 1f) - R.At(0f, 0f)).normalized; var uf = Vector3.Cross(Vector3.up, zf) * -1f; // +z up the pad, +u across
            // where each goes, and which way the walker faces putting it (the held piece lies across the body)
            var plan = new (string kind, Vector3 at, Vector3 face)[]
            {
                ("pile log",    spot - zf * 0.11f, zf),   // across the body = along u
                ("pile log",    spot + zf * 0.11f, zf),
                ("pile branch", spot - uf * 0.25f, -uf),  // along z, across the logs
                ("pile branch", spot + uf * 0.25f, -uf),
                ("pile stick",  spot - zf * 0.35f, zf),   // along u, across the branches
                ("pile stick",  spot + zf * 0.35f, zf),
            };
            int n = 0; var meant = new Dictionary<HoldPiece, Vector3>();
            foreach (var step in plan)
            {
                HoldPiece p = null; foreach (var q in R.Pieces) if (q.Kind == step.kind && !placed.ContainsKey(q) && !q.Held) { p = q; break; }
                if (!p) continue;
                // HOLD-FEEL 6: set down softly, it settles by physics; one that rolled off (over 0.2 m from the spot) is put again
                int tries = 0; float off = 9f;
                while (tries < 3 && off > 0.2f)
                {
                    yield return TakeAt(p, 0.5f, $"stack piece {n + 1}: the {step.kind}{(tries > 0 ? $" (try {tries + 1})" : "")}");
                    if (R.Mover.Piece != p) break;
                    yield return PutAt(p, step.at, step.face, $"put the {step.kind} on the stack", n == 5 && tries == 0);
                    tries++; float until = Time.time + 10f; while (!p.Frozen && Time.time < until) yield return Tick();
                    off = Vector3.Distance(Flat(p.transform.position), Flat(step.at));
                    if (off > 0.2f) Log($"  the {step.kind} rolled off: {off:0.00} m from the spot ({R.LastSay})");
                }
                if (tries == 0) continue;
                stackTries += tries; n++; placed[p] = p.transform.position; meant[p] = step.at;
                Log($"  put the {step.kind}: {Vector3.Distance(Flat(p.transform.position), Flat(step.at)):0.00} m from where it was meant, bottom {p.transform.position.y - p.RadiusM - spot.y:0.00} m up, level {(90f - Vector3.Angle(p.Axis, Vector3.up)):0.0} deg off, frozen {p.Frozen} ({R.LastSay})");
                if (n == 4) yield return FullGrab("06_stack_two_layers");
            }
            yield return Idle(2f);
            {   // the Lead (12-12): still 07 from the side, low, so the three layers read: the follow camera paused and the walker hidden for the still, put 1.6 m off at 0.45 m up
                var fc = R.One.Valley.Camera; var cam = fc.Cam.transform; var side = (spot - R.Player.transform.position); side.y = 0f; side = side.normalized;
                var across = Vector3.Cross(Vector3.up, side).normalized; var pl = R.Player.transform.position; if (Vector3.Distance(spot + across * 1.6f, pl) < Vector3.Distance(spot - across * 1.6f, pl)) across = -across;
                fc.enabled = false; cam.position = spot + across * 1.6f + Vector3.up * 0.45f; cam.LookAt(spot + Vector3.up * 0.15f);
                var body = R.Player.GetComponentsInChildren<Renderer>(); foreach (var b in body) b.enabled = false;
                yield return Tick(2); yield return FullGrab("07_stack_by_hand"); foreach (var b in body) b.enabled = true; fc.enabled = true; yield return Tick(2);
            }
            
            // the layers: the pieces' bottoms grouped by height
            var bottoms = new List<float>(); int near = 0, frozen = 0, moved = 0;
            foreach (var q in placed.Keys) { bottoms.Add(q.transform.position.y - q.RadiusM - spot.y); if (Vector3.Distance(Flat(q.transform.position), Flat(meant[q])) < 0.3f) near++; if (q.Frozen) frozen++; }
            foreach (var kv in placed) if (Vector3.Distance(kv.Key.transform.position, kv.Value) > 0.05f) moved++;
            bottoms.Sort(); int layers = 0; float lastB = -9f; foreach (var b in bottoms) { if (b > lastB + 0.04f) layers++; lastB = b; }
            Log($"stack by hand, soft set-down (it settles by physics, a piece that rolls off is put again, up to 3 tries): {n} put in {stackTries} tries, {near} within 0.3 m of where meant, {layers} layers (bottoms {string.Join(" ", bottoms.ConvertAll(b => b.ToString("0.00")))} m), frozen {frozen}, moved after being put {moved}");
            Expect(n == 6 && frozen == 6, "stack by hand, soft set-down: all six put, and the pile comes to rest (each piece frozen where it lies)");
            placed.Clear();
        }

        // ---- HOLD-FEEL 8: one key: the reach line ----
        // (1) F up: the crosshair walked out along the ground 0.9 -> 3 m off the feet, 4 cm a step: the blue set-down ghost in
        // reach, none beyond (8b: the toss's landing ghost only while F is held). (2) F held from 3 m off (armed: the amber landing
        // ghost), walked back in to 0.9 m: the ghost at every step, and the biggest move of the ghost from one step to the next
        // beyond the crosshair point's own move is the pop. Let go in reach: a set-down. Then the piece is taken again.
        static IEnumerator ReachLine(HoldPiece p, Vector3 away)
        {
            var firm = (IFirmGround)R.One.Valley.Ground; var feet = R.Player.transform.position;
            int steps = 0, ghostIn = 0, ghostOut = 0, inReach = 0, beyond = 0; string rows = "";
            yield return FaceFromWalker(feet + away * 3f);
            for (float m = 0.9f; m <= 3.0f; m += 0.04f)
            {
                var pt = feet + away * m; pt.y = firm.FirmHeight(pt.x, pt.z);
                yield return AimAt(pt, 0.25f); yield return Tick(2); steps++;
                if (R.Tossing) { beyond++; if (R.HasGhost) ghostOut++; } else { inReach++; if (R.HasGhost) ghostIn++; }
                if (Mathf.Abs(R.CrossFromHandsM - HoldRig.SetReachM) < 0.03f && !R.Tossing) yield return FullGrab("16a_reach_line_drop");
            }
            Log($"reach line, F up: {steps} steps; in reach {inReach}, a ghost at {ghostIn}; beyond {beyond}, a ghost at {ghostOut} (none wanted)");
            Expect(inReach > 3 && beyond > 3 && ghostIn == inReach && ghostOut == 0, "F up: the blue set-down ghost in reach, no ghost beyond reach");
            // (2) F held, walked back in
            Vector3 last = default, lastC = default; bool have = false; float worst = 0f, worstAt = 0f; int noGhost = 0; steps = 0; bool armed = false, shot16b = false;
            var far = feet + away * 3f; far.y = firm.FirmHeight(far.x, far.z); yield return AimAt(far, 0.4f); yield return Tick(2);
            doing = "F held (armed toss), the crosshair walked back in"; keys.Add(Key.F); yield return Tick(3); armed = R.TossArmed;
            for (float m = 3.0f; m >= 0.9f; m -= 0.04f)
            {
                var pt = feet + away * m; pt.y = firm.FirmHeight(pt.x, pt.z);
                yield return AimAt(pt, 0.25f); yield return Tick(2); steps++;
                if (!R.Mover.Piece) break;
                if (!R.HasGhost) { noGhost++; have = false; continue; }
                // the pop: how far the ghost moved beyond the crosshair point's own move (the walker's aim lags a little)
                var g = R.GhostPos; var c = R.CrossPt; if (have) { float j = Flat((g - last) - (c - lastC)).magnitude; if (j > worst) { worst = j; worstAt = R.CrossFromHandsM; } if (j > 0.08f) rows += $"\n     JUMP {j:0.00} m at {R.CrossFromHandsM:0.00} m ({R.GhostWhy}), crosshair moved {Flat(c - lastC).magnitude:0.00} m"; }
                last = g; lastC = c; have = true;
                if (steps % 5 == 1) rows += $"\n     crosshair {R.CrossFromHandsM:0.00} m from the hands: {(R.Tossing ? "toss" : "set down")}, colour {R.TossShare:0.00}, ghost {Flat(g - R.CrossPt).magnitude:0.00} m from the crosshair point{(R.Tossing && R.TossShortM > 0.05f ? $", {R.TossShortM:0.00} m short" : "")}";
                if (!shot16b && R.Tossing && Mathf.Abs(R.CrossFromHandsM - HoldRig.SetReachM) < 0.06f) { shot16b = true; yield return FullGrab("16b_reach_line_toss_held"); }
            }
            bool stillHeld = R.Mover.Piece == p; var ghostAt = R.HasGhost ? R.GhostPos : Vector3.zero;
            keys.Remove(Key.F); yield return Tick(3); yield return Idle(1.2f);
            float putErr = ghostAt != Vector3.zero ? Flat(p.transform.position - ghostAt).magnitude : -1f;
            Log($"reach line, F held (reach {HoldRig.SetReachM} m from the hands, colour blend +-{HoldRig.BlendM} m): armed {armed}, {steps} steps of 4 cm, no ghost at {noGhost}; the ghost moved at most {worst:0.00} m between two steps (at {worstAt:0.00} m); released in reach: {(stillHeld && R.Mover.Piece == null ? $"set down {putErr:0.00} m from the ghost" : "NOT a set-down")}{rows}");
            Expect(armed && stillHeld && noGhost == 0 && worst < 0.15f, "F held: the ghost follows the crosshair across the reach line without a pop");
            Expect(stillHeld && R.Mover.Piece == null && putErr >= 0f && putErr < 0.3f, "F held beyond reach, let go in reach: a set-down where the ghost showed");
            yield return TakeAt(p, 0.5f, "the " + p.Kind + " in the middle again");
        }

        // ---- HOLD-FEEL 7: the support rule ----
        static List<HoldPiece> PileNear(Vector3 c, float m) { var l = new List<HoldPiece>(); foreach (var q in R.Pieces) if (!q.Held && Vector3.Distance(Flat(q.transform.position), Flat(c)) < m) l.Add(q); return l; }
        static IEnumerator SettleAll(List<HoldPiece> l, float maxS) { float until = Time.time + maxS; while (Time.time < until) { bool all = true; foreach (var q in l) if (q && !q.Held && !q.Frozen) all = false; if (all) break; yield return Tick(); } }
        static float FirmAt(Vector3 p) => ((IFirmGround)R.One.Valley.Ground).FirmHeight(p.x, p.z);
        // swing the pick (2, left mouse held) at a ground point, standing 1.3 m off it on the side 'from'
        static IEnumerator PickAt(Vector3 at, Vector3 from, float seconds, string what)
        {
            from.y = 0f; from.Normalize(); var stand = at + from * 1.3f;
            yield return WalkTo(new Vector2(stand.x, stand.z), 0.15f, what, 30f);
            yield return FaceFromWalker(at); yield return AimAt(at, 0.6f);
            yield return Tap(Key.Digit2, "2: the pick");
            doing = what; lmb = true;
            int n = Mathf.CeilToInt(seconds * 30f); for (int k = 0; k < n; k++) { LookToward(at, 0.2f, 3f); yield return Tick(); }
            lmb = false; yield return Tick(10);
        }
        static IEnumerator SupportProbe()
        {
            var spot = R.At(-3f, 27f); var pile = PileNear(spot, 1.6f); pile.RemoveAll(q => !q.Kind.StartsWith("pile"));
            if (pile.Count < 6) { Expect(false, $"the six-piece stack to dig under ({pile.Count} pieces at the spot)"); yield break; }
            yield return SettleAll(pile, 6f);
            // (1) the stack: dig with the pick just outside one bottom log, so the bite reaches under it
            HoldPiece low = null; foreach (var q in pile) if (q.Kind == "pile log" && (!low || Vector3.Dot(q.transform.position - spot, Flat(R.At(0f, 1f) - R.At(0f, 0f))) < Vector3.Dot(low.transform.position - spot, Flat(R.At(0f, 1f) - R.At(0f, 0f))))) low = q;
            var outw = Flat(low.transform.position - spot); if (outw.sqrMagnitude < 1e-4f) outw = Vector3.back; outw.Normalize();
            var digAt = low.transform.position + outw * 0.3f; digAt.y = FirmAt(digAt);
            var before = new Dictionary<HoldPiece, Vector3>(); foreach (var q in pile) before[q] = q.transform.position;
            float g0 = FirmAt(low.transform.position + outw * 0.1f); int woken0 = R.SupportWoken; R.SupportMsMax = 0f;
            float wf0 = R.WorstFloat(pile, out _);
            yield return WalkTo(new Vector2((digAt + outw * 1.3f).x, (digAt + outw * 1.3f).z), 0.15f, "beside the stack, to dig under it", 30f);
            yield return FaceFromWalker(digAt); yield return AimAt(digAt, 0.6f);
            yield return FullGrab("15a_stack_before_dig");
            yield return PickAt(digAt, outw, 4f, "dig under the stack's near log with the pick (2, left mouse held)");
            float dug = g0 - FirmAt(low.transform.position + outw * 0.1f);
            yield return SettleAll(pile, 20f);
            foreach (var q in pile) if (!q.Frozen) Log($"    still awake after 20 s: {q.Kind} at {q.transform.position}, v {q.Body.linearVelocity.magnitude:0.00} m/s, w {q.Body.angularVelocity.magnitude:0.00} rad/s");
            int moved = 0; foreach (var q in pile) if (Vector3.Distance(before[q], q.transform.position) > 0.02f) moved++;
            float wf = R.WorstFloat(pile, out var wq); int frozen = pile.FindAll(q => q.Frozen).Count;
            yield return AimAt(spot, 0.4f); yield return FullGrab("15b_stack_after_dig");
            Log($"support: dug the stack: the ground under the near log's edge {dug:0.00} m lower; {R.SupportWoken - woken0} woken ({R.LastWakeWhy}), {moved} of {pile.Count} moved over 2 cm, frozen again {frozen}/{pile.Count}; worst gap under a frozen piece {wf0:0.000} m before, {wf:0.000} m after{(wq ? $" ({wq.Kind})" : "")}; support step at most {R.SupportMsMax:0.000} ms");
            Expect(dug > 0.1f && R.SupportWoken > woken0 && moved > 0 && frozen == pile.Count && wf < 0.03f, "dug under the stack: it slumps into the hole, settles and freezes again; nothing left floating");
            // (2) a single log: dig under its middle from the side
            var lg = Piece("log");
            if (lg)
            {
                yield return SettleAll(new List<HoldPiece> { lg }, 6f);
                var side = Vector3.Cross(lg.Axis, Vector3.up); side.y = 0f; side.Normalize(); if (Vector3.Dot(side, R.Player.transform.position - lg.transform.position) < 0f) side = -side;
                var at = lg.transform.position + side * 0.25f; at.y = FirmAt(at);
                var lp0 = lg.transform.position; int w0 = R.SupportWoken;
                yield return PickAt(at, side, 2f, "dig under the 15 kg log with the pick");
                for (int k = 0; k < 10 && !lg.Frozen; k++) { yield return Idle(1f); Log($"    log after the dig +{k + 1} s: y {lg.transform.position.y:0.00}, v {lg.Body.linearVelocity.magnitude:0.00}, w {lg.Body.angularVelocity.magnitude:0.00}, frozen {lg.Frozen}, settling {lg.Settling}, kinematic {lg.Body.isKinematic}, gap {HoldRig.GapBelow(lg, 1f):0.000}, ground under it {FirmAt(lg.transform.position):0.00}"); }
                float drop = lp0.y - lg.transform.position.y, gap = HoldRig.GapBelow(lg, 1f);
                yield return FullGrab("15c_log_after_dig");
                Log($"support: dug under the log: woken {R.SupportWoken - w0}, it dropped {drop:0.00} m and moved {Vector3.Distance(Flat(lp0), Flat(lg.transform.position)):0.00} m sideways, frozen {lg.Frozen}, gap under it {gap:0.000} m");
                Expect(drop > 0.05f && lg.Frozen && gap < 0.03f, "dug under a single log: it falls into the hole and freezes there");
            }
            // (3) take the bottom piece of a stack: a fresh small crib on the flat pad (the dug stack now lies in a 1 m pit, where
            // the walker's crosshair cannot pick the bottom piece cleanly): two logs, two branches across them
            var cs = R.At(6f, 21f); pile = new List<HoldPiece>();
            for (int k = 0; k < 2; k++) pile.Add(R.Lay("pile log", 1.0f, 15f, cs + Vector3.forward * (k == 0 ? -0.25f : 0.25f), Vector3.right));
            for (int k = 0; k < 2; k++) pile.Add(R.Lay("pile branch", 1.2f, 4f, cs + Vector3.right * (k == 0 ? -0.3f : 0.3f), Vector3.forward, 0.26f));
            yield return SettleAll(pile, 8f); spot = cs;
            HoldPiece bottom = null; int onIt = 0;
            foreach (var q in pile)
            {
                if (q.Kind != "pile log" && q.Kind != "pile branch" || !q.Frozen) continue;
                int n = 0; foreach (var o in pile) { if (o == q || !o.Frozen || o.transform.position.y < q.transform.position.y + 0.02f) continue; HoldRig.SegSeg(q.A, q.B, o.A, o.B, out var x, out var y); if ((x - y).magnitude < q.RadiusM + o.RadiusM + 0.04f) n++; }
                if (n > onIt) { onIt = n; bottom = q; }
            }
            if (!bottom) { Log("support: no piece of the stack has another resting on it now (the dig brought it all down): the bottom-piece take is skipped"); yield break; }
            var others = new List<HoldPiece>(pile); others.Remove(bottom);
            var ob = new Dictionary<HoldPiece, Vector3>(); foreach (var q in others) ob[q] = q.transform.position; int w1 = R.SupportWoken;
            foreach (var q in others) { HoldRig.SegSeg(bottom.A, bottom.B, q.A, q.B, out var x, out var y); Log($"    before the take: {q.Kind} at {q.transform.position} frozen {q.Frozen}, {(x - y).magnitude - bottom.RadiusM - q.RadiusM:0.000} m off the {bottom.Kind}, centre {q.transform.position.y - bottom.transform.position.y:+0.00;-0.00} m"); }
            // take it by its most open end (its middle is under the others: the crosshair names those)
            float bestAlong = 0.5f, bestClear = -1f;
            foreach (var al in new[] { 0.04f, 0.96f, 0.12f, 0.88f, 0.3f, 0.7f })
            {
                var pt = Vector3.Lerp(bottom.A, bottom.B, al); float clear = float.MaxValue;
                foreach (var o in others) { HoldRig.SegSeg(pt, pt + Vector3.up * 0.01f, o.A, o.B, out var x, out var y); clear = Mathf.Min(clear, Flat(x - y).magnitude); }
                if (clear > bestClear + 0.05f) { bestClear = clear; bestAlong = al; }
            }
            yield return TakeAt(bottom, bestAlong, $"take the {bottom.Kind} by its open end ({bestAlong:0.00} along, {bestClear:0.00} m clear) from under {onIt} piece(s)");
            if (R.Mover.Piece != bottom) { Expect(false, "took the bottom piece"); yield break; }
            yield return Idle(0.5f);
            // walk away with it, then drop it there
            var away = Flat(R.Player.transform.position - spot).normalized; var awayTo = Flat(R.Player.transform.position) + away * 2.5f;
            yield return WalkTo(new Vector2(awayTo.x, awayTo.z), 0.4f, "carry it away from the stack", 15f);
            yield return Tap(Key.F, $"F: let go of the {bottom.Kind}");
            yield return SettleAll(others, 10f);
            int mv = 0; foreach (var q in others) if (q && Vector3.Distance(ob[q], q.transform.position) > 0.02f) { mv++; Log($"    moved: {q.Kind} {Vector3.Distance(ob[q], q.transform.position):0.00} m, frozen {q.Frozen}"); }
            Log($"    last wake: {R.LastWakeWhy}");
            float wf2 = R.WorstFloat(others, out var wq2); int fz2 = others.FindAll(q => q && q.Frozen).Count;
            yield return AimAt(spot, 0.5f); yield return FullGrab("15d_stack_bottom_taken");
            Log($"support: took the {bottom.Kind} from under {onIt}: {R.SupportWoken - w1} woken, {mv} moved over 2 cm, frozen again {fz2}/{others.Count}, worst gap {wf2:0.000} m{(wq2 ? $" ({wq2.Kind})" : "")}");
            Expect(R.SupportWoken > w1 && mv > 0 && fz2 == others.Count && wf2 < 0.03f, "the bottom piece taken: what rested on it falls, settles, freezes; nothing left floating");
        }
        // HOLD-FEEL 9 (the director 12-12: "when we press F to pickup from below the pile it ends up launching everything away"): a
        // three-layer pile on the flat pad (two logs, two branches across, two logs on top), its bottom log taken by its open end,
        // carried off and set down. Every other piece's fastest speed from just before F to 3 s after the set-down: sideways and up
        // under 1 m/s (falling into the gap is gravity's, so straight down is not counted)
        static IEnumerator BottomTake(bool through, bool tight)
        {
            R.PassThroughOnTake = through; string tag = (tight ? "tight " : "") + (through ? "bottom take (new: passes through, back on once apart)" : "bottom take (OLD take, for comparison)");
            var cs = R.At(-6f, 21f); var pile = new List<HoldPiece>(); PutWalker(cs + Vector3.back * 2.6f);
            // the bottom logs 1.6 m long so their ends stand out past the layers above (the crosshair must name the bottom log)
            // tight: three bottom logs touching side by side, the middle one taken (its neighbours lie against it the whole way)
            float rb = HoldPiece.RadiusFor(1.6f, 20f, R.WoodKgM3);
            if (tight) for (int k = -1; k <= 1; k++) pile.Add(R.Lay("pile log", 1.6f, 20f, cs + Vector3.forward * (k * (2f * rb + 0.002f)), Vector3.right));
            else for (int k = 0; k < 2; k++) pile.Add(R.Lay("pile log", 1.6f, 20f, cs + Vector3.forward * (k == 0 ? -0.25f : 0.25f), Vector3.right));
            for (int k = 0; k < 2; k++) pile.Add(R.Lay("pile branch", 1.2f, 4f, cs + Vector3.right * (k == 0 ? -0.3f : 0.3f), Vector3.forward, 0.26f));
            for (int k = 0; k < 2; k++) pile.Add(R.Lay("pile log", 0.8f, 10f, cs + Vector3.forward * (k == 0 ? -0.25f : 0.25f), Vector3.right, 0.5f));
            yield return SettleAll(pile, 10f);
            HoldPiece bottom = null; float lowest = float.MaxValue;
            foreach (var q in pile) if (q.Kind == "pile log" && q.Frozen) lowest = Mathf.Min(lowest, q.transform.position.y);
            if (tight) bottom = pile[1];
            foreach (var q in pile) if (q.Kind == "pile log" && q.Frozen && q.transform.position.y < lowest + 0.03f && !tight && (!bottom || Vector3.Distance(q.transform.position, R.Player.transform.position) < Vector3.Distance(bottom.transform.position, R.Player.transform.position))) bottom = q;
            int frozen0 = pile.FindAll(q => q.Frozen).Count;
            Log($"{tag}: pile of {pile.Count} laid at {cs}, frozen {frozen0}/{pile.Count}, top {MaxY(pile):0.00} m over the bottom log's centre {(bottom ? bottom.transform.position.y : 0f):0.00}");
            if (!bottom) { Expect(false, "a bottom log in the pile"); yield break; }
            // the bottom log's open end: the one farther from the pieces over it
            var others = new List<HoldPiece>(pile); others.Remove(bottom);
            float along = 0.06f; { float ca = 0f, cb = 0f; foreach (var o in others) { ca += 1f / (0.1f + Vector3.Distance(o.transform.position, bottom.A)); cb += 1f / (0.1f + Vector3.Distance(o.transform.position, bottom.B)); } if (cb < ca) along = 0.94f; }
            var ob = new Dictionary<HoldPiece, Vector3>(); foreach (var q in others) ob[q] = q.transform.position;
            int thr0 = R.TakeThrough, back0 = R.ApartBack;
            speedOf = others; fastSide = fastUp = fastAll = 0f; fastWho = "";
            yield return TakeAt(bottom, along, "take the bottom log of the pile by its open end");
            bool took = R.Mover.Piece == bottom;
            if (took)
            {
                yield return Idle(0.8f); yield return FullGrab((tight ? "17" : "16") + (through ? "a_bottom_taken" : "a0_bottom_taken_old"));
                var away = Flat(R.Player.transform.position - cs).normalized; var awayTo = Flat(R.Player.transform.position) + away * 2f;
                yield return WalkTo(new Vector2(awayTo.x, awayTo.z), 0.4f, "carry it off the pile", 15f);
                yield return Tap(Key.F, "F: set the bottom log down"); yield return Idle(3f);
            }
            speedOf = null;
            yield return SettleAll(others, 10f);
            float flew = 0f; foreach (var q in others) if (q) flew = Mathf.Max(flew, Flat(q.transform.position - ob[q]).magnitude);
            int fz = others.FindAll(q => q && q.Frozen).Count; float wf = R.WorstFloat(others, out var wq);
            yield return AimAt(cs, 0.5f); yield return FullGrab((tight ? "17" : "16") + (through ? "b_pile_after_bottom_take" : "b0_pile_after_bottom_take_old"));
            Log($"{tag}: took it {took}; other pieces fastest sideways {fastSide:0.00} m/s ({fastWho}), up {fastUp:0.00} m/s, any way {fastAll:0.00} m/s; moved sideways at most {flew:0.00} m; pass-through pairs made {R.TakeThrough - thr0}, given back {R.ApartBack - back0}, still apart {R.ApartLeft}; frozen again {fz}/{others.Count}, worst gap {wf:0.000} m{(wq ? $" ({wq.Kind})" : "")}");
            if (through) Expect(took && fastSide < 1f && fastUp < 1f, $"{tag}: nothing flies (every other piece under 1 m/s sideways and up; falling into the gap not counted)");
            foreach (var q in pile) if (q) R.Remove(q);
            if (bottom) R.Remove(bottom);
            R.PassThroughOnTake = true; yield return Tick(3);
        }
        // HOLD-FEEL 9b (the Lead: "he must not be the only one who can reproduce it"): 13 mixed pieces dumped (dropped, not laid) in
        // a heap, rested; the lowest stick taken from 1.4 m off (GrabAt, as F does, so the crosshair need not find it); the fastest
        // other piece over 3 s (sideways or up), and whether it touched the taken piece. Five heaps (seeds), each with the old take
        // (only what rested on it passes through, no time, no depenetration cap, no travel cap) and the new
        static IEnumerator DumpTakes()
        {
            var oldF = new List<float>(); var newF = new List<float>(); var rows = new List<string>();
            for (int seed = 1; seed <= 5; seed++)
                foreach (var nw in new[] { false, true })
                {
                    yield return DumpTake(seed, nw); (nw ? newF : oldF).Add(dumpFast); rows.Add(dumpRow);
                }
            Log("dumped heap, lowest stick taken (fastest other piece over 3 s, sideways or up, at every physics step):"); foreach (var row in rows) Log("   " + row);
            float oMax = 0f, nMax = 0f, oSum = 0f, nSum = 0f; foreach (var v in oldF) { oMax = Mathf.Max(oMax, v); oSum += v; } foreach (var v in newF) { nMax = Mathf.Max(nMax, v); nSum += v; }
            Log($"dumped heap over 5 takes: OLD take fastest {oMax:0.00} m/s (mean {oSum / Mathf.Max(1, oldF.Count):0.00}); NEW take fastest {nMax:0.00} m/s (mean {nSum / Mathf.Max(1, newF.Count):0.00})");
            Expect(newF.Count == 5 && nMax < 1f, "dumped heap, the lowest stick taken five times: nothing near it goes over 1 m/s sideways or up");
        }
        static float dumpFast; static string dumpRow = "";
        // the Lead 12-13: a toss onto a heap. Three dumped heaps (13 mixed pieces each, rested); a 1 m stick taken 4.5 m off, the
        // crosshair on the heap's top piece, F (beyond reach: a toss onto that point). Where it comes to rest (from the aim, over the
        // ground, how deep in the heap's wood against the heap's own rest overlaps), and the heap: the fastest piece against its
        // weight's cap, how many moved over 5 cm, all asleep again
        const float SettleS = 20f; static float settleWorst;
        static IEnumerator TossOntoHeaps()
        {
            settleWorst = 0f;
            float worstFromAim = 0f, worstDeep = 0f, worstOver = 0f, worstFast = 0f; int notOn = 0, tossed = 0, awake = 0, movedAll = 0;
            for (int seed = 1; seed <= 3; seed++)
            {
                var cs = R.At(-6f, 21f); var heap = new List<HoldPiece>(); PutWalker(cs + Vector3.back * 2.6f); var rnd = new System.Random(seed * 104729);
                float Rn(float a, float b2) => a + (float)rnd.NextDouble() * (b2 - a);
                for (int k = 0; k < 13; k++)
                {
                    string kind = k % 3 == 0 ? "dump stick" : k % 3 == 1 ? "dump branch" : "dump log";
                    float len = kind == "dump stick" ? 1.0f : kind == "dump branch" ? 1.2f : 1.0f, kg = kind == "dump stick" ? 0.5f : kind == "dump branch" ? 3f : 15f;
                    float yaw = Rn(0f, 360f) * Mathf.Deg2Rad; var dir = new Vector3(Mathf.Sin(yaw), Rn(-0.3f, 0.3f), Mathf.Cos(yaw)).normalized;
                    heap.Add(R.Lay(kind, len, kg, cs + new Vector3(Rn(-0.45f, 0.45f), 0f, Rn(-0.45f, 0.45f)), dir, 0.2f + k * 0.22f));
                }
                float dumpT0 = Time.time; int spin0 = R.SpinRests; yield return SettleAll(heap, 15f);
                Log($"   heap {seed}: the dumped heap asleep {heap.FindAll(q => q.Asleep).Count}/{heap.Count} after {Time.time - dumpT0:0.0} s (put to rest by the spin rule {R.SpinRests - spin0})");
                float rest = 0f; foreach (var q in heap) foreach (var o2 in heap) if (q != o2) rest = Mathf.Max(rest, Pen(q, o2));
                // before the toss: any heap piece not asleep after the settle, and what it is pressed into
                int awakeBefore = heap.FindAll(q => !q.Asleep).Count;
                foreach (var q in heap) if (!q.Asleep)
                {
                    string into = ""; foreach (var o2 in heap) { if (o2 == q) continue; float d = Pen(q, o2); if (d > 0.002f) into += $" {o2.Kind} {d * 100f:0.0} cm,"; }
                    var gq = R.One.Valley.Ground; float low = Mathf.Min(q.A.y, q.B.y) - q.RadiusM - gq.SurfaceHeight(q.transform.position.x, q.transform.position.z);
                    Log($"   heap {seed} BEFORE the toss: {q.Kind} ({q.Mass:0.#} kg, r {q.RadiusM * 100f:0.0} cm) awake: v {q.Body.linearVelocity.magnitude:0.000} m/s, w {q.Body.angularVelocity.magnitude:0.000} rad/s, axis-spin {Mathf.Abs(Vector3.Dot(q.Body.angularVelocity, (q.B - q.A).normalized)):0.000}, low side {low * 100f:0.0} cm over the ground, pressed into:{(into == "" ? " nothing" : into)}");
                }
                HoldPiece top = null; foreach (var q in heap) if (!top || q.transform.position.y > top.transform.position.y) top = q;
                var aim = top.transform.position; var g0 = R.One.Valley.Ground;
                float topUp = aim.y - g0.SurfaceHeight(aim.x, aim.z);
                // the stick at the feet 4.5 m off, taken in the middle
                var stand = cs + Vector3.back * 4.5f; PutWalker(stand); yield return Tick(3);
                var st = R.Lay("toss stick", 1.0f, 0.5f, stand + Vector3.right * 0.6f, Vector3.right, 0.05f);
                yield return SettleAll(new List<HoldPiece> { st }, 4f);
                R.GrabAt(st, Vector3.Lerp(st.A, st.B, 0.5f)); yield return Idle(0.8f);
                if (R.Mover.Piece != st) { Expect(false, $"heap {seed}: the stick taken to toss"); foreach (var q in heap) R.Remove(q); R.Remove(st); continue; }
                yield return FaceFromWalker(aim); yield return AimAt(aim, 1.0f); yield return Idle(0.3f);
                var before = new Dictionary<HoldPiece, Vector3>(); foreach (var q in heap) before[q] = q.transform.position;
                bool tossing = R.Tossing; float dHands = R.CrossFromHandsM, shortM = R.TossShortM;
                capOf = heap; capFast = 0f; capOver = 0f; capWhy = "";
                yield return Tap(Key.F, $"F: toss the stick onto heap {seed}");
                if (tossing) tossed++;
                float until = Time.time + SettleS, t0 = Time.time; while (Time.time < until && !(st.Asleep && heap.TrueForAll(q => q.Asleep))) yield return Tick();
                float tookS = Time.time - t0; settleWorst = Mathf.Max(settleWorst, tookS);
                Log($"   heap {seed}: the tossed stick {(st.Asleep ? "asleep" : "still awake")} after {tookS:0.0} s, heap pieces awake {heap.FindAll(q => !q.Asleep).Count} (awake before the toss {awakeBefore})");
                // still awake: rolling (going somewhere) or jitter (moving in place)? one more second, path against net travel
                var all = new List<HoldPiece>(heap) { st }; var p0 = new Dictionary<HoldPiece, Vector3>(); var path = new Dictionary<HoldPiece, float>(); var last = new Dictionary<HoldPiece, Vector3>();
                foreach (var q in all) if (!q.Asleep) { p0[q] = last[q] = q.transform.position; path[q] = 0f; }
                for (int k = 0; k < 30; k++) { yield return Tick(); foreach (var q in p0.Keys) { path[q] += Vector3.Distance(last[q], q.transform.position); last[q] = q.transform.position; } }
                foreach (var q in p0.Keys)
                    if (!q.Asleep) Log($"   heap {seed}: {q.Kind} axis-spin {Mathf.Abs(Vector3.Dot(q.Body.angularVelocity, (q.B - q.A).normalized)):0.000} rad/s; awake after {tookS:0.0} s + 1 s: path {path[q] * 100f:0.0} cm, net {Vector3.Distance(p0[q], q.transform.position) * 100f:0.0} cm, v {q.Body.linearVelocity.magnitude:0.000} m/s, w {q.Body.angularVelocity.magnitude:0.000} rad/s, frozen {q.Frozen}, sleep threshold {q.Body.sleepThreshold:0.000} -> {(path[q] < 0.002f ? "still (asleep test only)" : Vector3.Distance(p0[q], q.transform.position) > path[q] * 0.6f ? "rolling" : "jitter")}");
                capOf = null;
                var at = st.transform.position; float fromAim = Flat(at - aim).magnitude, up = Mathf.Min(st.A.y, st.B.y) - st.RadiusM - g0.SurfaceHeight(at.x, at.z);
                float deep = 0f; string dw = "-"; bool touches = false;
                foreach (var q in heap) { float d = Pen(st, q); if (d > deep) { deep = d; dw = q.Kind; } SegSeg(st.A, st.B, q.A, q.B, out var c1, out var c2); if (Vector3.Distance(c1, c2) < st.RadiusM + q.RadiusM + 0.03f) touches = true; }
                int moved = 0; foreach (var q in heap) if (Vector3.Distance(before[q], q.transform.position) > 0.05f) moved++;
                int aw = heap.FindAll(q => !q.Asleep).Count + (st.Asleep ? 0 : 1);
                bool on = touches && up > 0.02f;
                Log($"   heap {seed}: top piece {topUp:0.00} m up; toss from {dHands:0.0} m{(shortM > 0.05f ? $" ({shortM:0.0} m short, capped)" : "")}; the stick rests {fromAim:0.00} m from the aim, its low side {up:0.00} m over the ground, {(on ? "on the heap" : "NOT on the heap")}, {deep * 100f:0.0} cm into the {dw} (heap's own rest overlaps up to {rest * 100f:0.0} cm); heap fastest {capFast:0.00} m/s, over its cap {capOver:0.00} ({capWhy}), {moved} of {heap.Count} moved over 5 cm, awake after {aw}");
                if (seed == 1) yield return FullGrab("20_toss_onto_heap");
                worstFromAim = Mathf.Max(worstFromAim, fromAim); worstDeep = Mathf.Max(worstDeep, deep - rest); worstOver = Mathf.Max(worstOver, capOver); worstFast = Mathf.Max(worstFast, capFast);
                if (!on) notOn++; awake += aw; movedAll += moved;
                foreach (var q in heap) if (q) R.Remove(q); R.Remove(st); yield return Tick(5);
            }
            Log($"toss onto a heap, 3 heaps: tossed {tossed}; the stick at most {worstFromAim:0.00} m from the aim, off the heap {notOn}; at most {worstDeep * 100f:0.0} cm deeper in wood than the heap's own rest; heap fastest {worstFast:0.00} m/s, over the cap {worstOver:0.00}; moved over 5 cm {movedAll}; awake after {awake}");
            // the Lead 12-13: where the stick rests and whether it stays on the heap are reported, never failed (wood rolls off a flat heap)
            Log($"INFO toss onto a heap: on the heap {3 - notOn} of 3, rests at most {worstFromAim:0.00} m from the aim; settled within {settleWorst:0.0} s (wait {SettleS:0} s)");
            Expect(tossed == 3, "a toss onto a heap: all three are real tosses (F beyond reach)");
            Expect(worstDeep < 0.01f && worstOver < 0.05f && movedAll == 0, "the heap takes the toss: nothing pushed through the wood, nothing over its weight's cap, no heap piece moved over 5 cm");
            Expect(awake == 0, $"the heap and the stick at rest after the toss (within {SettleS:0} s + 1 s)");
        }
        // HOLD-FEEL 10b (the director 12-13: a stick picked up and put straight down lay through the pile): the lowest stick of a dumped
        // heap taken and let go again 0.15 s later (still passing through the heap's wood then), 5 heaps. After 1 s: how deep it is
        // in any wood, and the fastest piece of the heap against its weight's cap
        static IEnumerator QuickDrops()
        {
            // the old way first (pass-through kept after the drop), two heaps: what the director saw
            R.EndApartOnDrop = false; yield return QuickDropRun(1, 2, false); R.EndApartOnDrop = true;
            yield return QuickDropRun(1, 5, true);
        }
        static IEnumerator QuickDropRun(int from, int to, bool report)
        {
            float worstIn = 0f, worstOver = 0f, worstFast = 0f, worstRest = 0f, worstShare = 0f; string whoIn = "-", whyOver = "-"; int ended = 0, overl = 0;
            float restStick = 0f;
            for (int seed = from; seed <= to; seed++)
            {
                var cs = R.At(-6f, 21f); var heap = new List<HoldPiece>(); PutWalker(cs + Vector3.back * 2.6f); var rnd = new System.Random(seed * 7919);
                float Rn(float a, float b2) => a + (float)rnd.NextDouble() * (b2 - a);
                for (int k = 0; k < 13; k++)
                {
                    string kind = k % 3 == 0 ? "dump stick" : k % 3 == 1 ? "dump branch" : "dump log";
                    float len = kind == "dump stick" ? 1.0f : kind == "dump branch" ? 1.2f : 1.0f, kg = kind == "dump stick" ? 0.5f : kind == "dump branch" ? 3f : 15f;
                    float yaw = Rn(0f, 360f) * Mathf.Deg2Rad; var dir = new Vector3(Mathf.Sin(yaw), Rn(-0.3f, 0.3f), Mathf.Cos(yaw)).normalized;
                    heap.Add(R.Lay(kind, len, kg, cs + new Vector3(Rn(-0.45f, 0.45f), 0f, Rn(-0.45f, 0.45f)), dir, 0.2f + k * 0.22f));
                }
                yield return SettleAll(heap, 15f);
                // the heap's own resting overlaps (wood at rest sits a little into what holds it): the yardstick
                foreach (var q in heap) foreach (var o2 in heap) { if (q == o2) continue; SegSeg(q.A, q.B, o2.A, o2.B, out var x0, out var y0); float d0 = Pen(q, o2); worstRest = Mathf.Max(worstRest, d0); if (q.Kind == "dump stick") restStick = Mathf.Max(restStick, d0 / q.RadiusM); }
                HoldPiece low = null; foreach (var q in heap) if (q.Kind == "dump stick" && (!low || q.transform.position.y < low.transform.position.y)) low = q;
                var stand = cs + Vector3.back * 1.4f;
                yield return WalkTo(new Vector2(stand.x, stand.z), 0.3f, "beside the dumped heap (quick drop)", 20f);
                yield return FaceFromWalker(cs); yield return AimAt(low.transform.position, 0.4f);
                int e0 = R.EndedApart, o0 = R.DropOverlaps;
                R.GrabAt(low, Vector3.Lerp(low.A, low.B, 0.1f)); doing = $"heap {seed}: take the lowest stick and set it straight down";
                // set down at once ON the heap (the director's still: the stick through the crossed logs): the aim swings to the top piece
                HoldPiece top = null; foreach (var q in heap) if (q != low && (!top || q.transform.position.y > top.transform.position.y)) top = q;
                float t1 = Time.time + 0.15f; while (Time.time < t1) { LookToward(top.transform.position); yield return Tick(); }
                var others = heap.FindAll(q => q != low);
                var touchedAtTake = others.FindAll(q => R.IgnoringWith(low, q));
                string pose = R.HasGhost ? "set-down pose on the heap" : "no set-down pose (" + R.NoGhostWhy + ")";
                capOf = others; capFast = 0f; capOver = 0f; capWhy = "";
                if (R.Mover.Piece == low) R.LetGo();
                float t2 = Time.time + 1f; while (Time.time < t2) yield return Tick();
                capOf = null;
                float deep = 0f; string dw = "-";
                foreach (var q in others) { float d = Pen(low, q); if (d > deep) { deep = d; dw = q.Kind; } }
                worstShare = Mathf.Max(worstShare, deep / low.RadiusM);
                Log($"   heap {seed} {(R.EndApartOnDrop ? "new" : "OLD")}: {pose}, passing through {touchedAtTake.Count} pieces at the drop; after 1 s {deep * 100f:0.0} cm into the {dw}, {low.transform.position.y - R.One.Valley.Ground.SurfaceHeight(low.transform.position.x, low.transform.position.z):0.00} m up");
                ended += R.EndedApart - e0; overl += R.DropOverlaps - o0;
                if (deep > worstIn) { worstIn = deep; whoIn = $"heap {seed}, {dw}"; }
                if (capOver > worstOver) { worstOver = capOver; whyOver = capWhy; }
                worstFast = Mathf.Max(worstFast, capFast);
                if (seed == 1) yield return FullGrab(R.EndApartOnDrop ? "19b_quick_drop_new" : "19a_quick_drop_old");
                foreach (var q in heap) if (q) R.Remove(q);
                yield return Tick(5);
            }
            if (!report) { Log($"quick drop OLD (pass-through kept after the drop), heaps {from}-{to}: after 1 s the stick is up to {worstIn * 100f:0.0} cm into wood ({whoIn}; {worstShare * 100f:0}% of its radius)"); yield break; }
            Log($"quick drop (taken from under the heap, set down 0.15 s later, 5 heaps): after 1 s the stick is at most {worstIn * 100f:0.0} cm into any wood ({whoIn}; {worstShare * 100f:0}% of its radius, sticks at rest in the heaps up to {restStick * 100f:0}%; the heaps' own pieces at rest (colliders) sit up to {worstRest * 100f:0.0} cm into each other); pass-through pairs ended at the drop {ended}, overlaps capped {overl}; fastest heap piece {worstFast:0.00} m/s, over its weight's cap by at most {Mathf.Max(0f, worstOver):0.00} ({whyOver})");
            Expect(worstIn <= Mathf.Max(0.01f, worstRest + 0.005f) && worstOver < 0.05f, "quick drop: the stick collides with the heap at once (after 1 s no deeper in wood than the heap's own pieces at rest), nothing over its weight's cap");
        }
        // how deep two pieces' colliders are in each other (PhysX), 0 when apart
        static float Pen(HoldPiece a, HoldPiece b)
        {
            if (!a || !b || !a.Col || !b.Col) return 0f;
            return Physics.ComputePenetration(a.Col, a.Col.transform.position, a.Col.transform.rotation, b.Col, b.Col.transform.position, b.Col.transform.rotation, out _, out float d) ? d : 0f;
        }
        static void SegSeg(Vector3 p1, Vector3 q1, Vector3 p2, Vector3 q2, out Vector3 c1, out Vector3 c2) => HoldRig.SegSeg(p1, q1, p2, q2, out c1, out c2);
        static IEnumerator DumpTake(int seed, bool nw)
        {
            float travel0 = R.Hold.takeTravelMS; R.PassThroughOnTake = nw; if (!nw) R.Hold.takeTravelMS = 999f;
            var cs = R.At(-6f, 21f); var heap = new List<HoldPiece>(); PutWalker(cs + Vector3.back * 2.6f); var rnd = new System.Random(seed * 7919);
            float Rn(float a, float b2) => a + (float)rnd.NextDouble() * (b2 - a);
            for (int k = 0; k < 13; k++)
            {
                string kind = k % 3 == 0 ? "dump stick" : k % 3 == 1 ? "dump branch" : "dump log";
                float len = kind == "dump stick" ? 1.0f : kind == "dump branch" ? 1.2f : 1.0f, kg = kind == "dump stick" ? 0.5f : kind == "dump branch" ? 3f : 15f;
                float yaw = Rn(0f, 360f) * Mathf.Deg2Rad; var dir = new Vector3(Mathf.Sin(yaw), Rn(-0.3f, 0.3f), Mathf.Cos(yaw)).normalized;
                heap.Add(R.Lay(kind, len, kg, cs + new Vector3(Rn(-0.45f, 0.45f), 0f, Rn(-0.45f, 0.45f)), dir, 0.2f + k * 0.22f));
            }
            yield return SettleAll(heap, 15f);
            HoldPiece low = null; foreach (var q in heap) if (q.Kind == "dump stick" && (!low || q.transform.position.y < low.transform.position.y)) low = q;
            var mid = cs; var me = Flat(R.Player.transform.position); var off = Flat(me - mid); if (off.sqrMagnitude < 1e-4f) off = Vector3.back; off.Normalize();
            var stand = mid + off * 1.4f;
            yield return WalkTo(new Vector2(stand.x, stand.z), 0.3f, "beside the dumped heap", 20f);
            yield return FaceFromWalker(mid); yield return AimAt(low.transform.position, 0.4f);
            // its end with the fewest pieces near
            float ca = 0f, cb = 0f; foreach (var o in heap) { if (o == low) continue; ca += 1f / (0.1f + Vector3.Distance(o.transform.position, low.A)); cb += 1f / (0.1f + Vector3.Distance(o.transform.position, low.B)); }
            var at = Vector3.Lerp(low.A, low.B, cb < ca ? 0.92f : 0.08f);
            int frozen = heap.FindAll(q => q.Frozen).Count;
            speedOf = heap; fastSide = fastUp = fastAll = 0f; fastWho = "";
            bool took = R.GrabAt(low, at); doing = $"heap {seed}: take the lowest stick ({(nw ? "new" : "OLD")} take)";
            float until = Time.time + HoldRig.TakeWatchS + 0.3f; while (Time.time < until) yield return Tick();
            speedOf = null;
            if (seed == 1) yield return FullGrab(nw ? "18b_heap_new_take" : "18a_heap_old_take");
            dumpFast = Mathf.Max(R.LastTakeFastMS, Mathf.Max(fastSide, fastUp));
            dumpRow = $"heap {seed} {(nw ? "new" : "OLD")}: {heap.Count} pieces ({frozen} at rest), the stick {low.transform.position.y - R.One.Valley.Ground.SurfaceHeight(low.transform.position.x, low.transform.position.z):0.00} m up, took it {took}; fastest {dumpFast:0.00} m/s ({fastWho}; up {fastUp:0.00}); {R.LastTake}";
            if (R.Mover.Piece) R.LetGo();
            yield return Tick(10);
            foreach (var q in heap) if (q) R.Remove(q);
            R.PassThroughOnTake = true; R.Hold.takeTravelMS = travel0; yield return Tick(5);
        }
        // the walker put down at a spot (the take legs: an earlier leg's leftovers can block the walk there)
        static void PutWalker(Vector3 at)
        {
            var cc = R.Player.Controller; at.y = R.One.Valley.Ground.SurfaceHeight(at.x, at.z) + 0.05f;
            cc.enabled = false; R.Player.transform.position = at; cc.enabled = true; reachSkipTo = Time.time + 1.5f;
        }
        static float MaxY(List<HoldPiece> l) { float m = float.MinValue; foreach (var q in l) m = Mathf.Max(m, q.transform.position.y); return m; }
        // the support rule's cost with n frozen pieces (small rounds in a grid off the bench): the step with nothing changed, and
        // with a 1 x 1 m dig box over them, and a box over all of them
        static IEnumerator SupportCost(int n)
        {
            var made = new List<HoldPiece>(); int side = Mathf.CeilToInt(Mathf.Sqrt(n));
            for (int k = 0; k < n; k++) { var at = R.At(-14f + (k % side) * 0.5f, 2f + (k / side) * 0.5f); var p = R.Lay("cost round", 0.4f, 0.5f, at, Vector3.right); made.Add(p); }
            yield return Tick(3); foreach (var p in made) p.Freeze();
            yield return Tick(5);
            float idle = 0f, idleMax = 0f; for (int k = 0; k < 30; k++) { yield return Tick(); idle += R.SupportMs; idleMax = Mathf.Max(idleMax, R.SupportMs); }
            var c = made[made.Count / 2].transform.position; int ch0 = R.SupportChecked;
            R.MarkBox(c.x - 0.5f, c.z - 0.5f, c.x + 0.5f, c.z + 0.5f); yield return Tick(); float small = R.SupportMs; int chSmall = R.SupportChecked - ch0;
            var a = made[0].transform.position; var b = made[made.Count - 1].transform.position; ch0 = R.SupportChecked;
            R.MarkBox(Mathf.Min(a.x, b.x) - 1f, Mathf.Min(a.z, b.z) - 1f, Mathf.Max(a.x, b.x) + 1f, Mathf.Max(a.z, b.z) + 1f); yield return Tick(); float all = R.SupportMs; int chAll = R.SupportChecked - ch0;
            Log($"support cost, {n} frozen pieces (+{R.Pieces.Count - n} on the bench): a step with no change {idle / 30f:0.000} ms (max {idleMax:0.000}); a 1 x 1 m dig box {small:0.000} ms ({chSmall} re-measured); a box over all of them {all:0.000} ms ({chAll} re-measured)");
            foreach (var p in made) R.Remove(p);
            yield return Tick(3);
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
            // settled: all asleep, and in rest (b) all in their rule pose (frozen)
            float until = Time.time + 8f; while (Time.time < until) { int aw = 0; foreach (var p in made) if (!p.Asleep || (ruleRest && !p.Frozen)) aw++; if (aw == 0) break; yield return Tick(); }
            int awake0 = 0; foreach (var p in made) if (!p.Asleep) awake0++;
            var before = new Vector3[made.Count]; for (int k = 0; k < made.Count; k++) before[k] = made[k].transform.position;
            // shrink only the crib's pieces
            made.Sort((a, b) => a.transform.position.y.CompareTo(b.transform.position.y));
            int dropped = 0;
            // rest (b): the support rule (HOLD-FEEL 7): a piece that no longer touches what held it wakes, falls, settles, freezes
            if (ruleRest) dropped = r.ShrinkSome(new List<HoldPiece>(made), 0.7f); else foreach (var p in made) p.ShrinkTo(0.7f);
            float maxV = 0f; int woke = 0; until = Time.time + (ruleRest ? 8f : 3f);
            var wasAwake = new bool[made.Count];
            while (Time.time < until) { for (int k = 0; k < made.Count; k++) { if (!made[k].Asleep) wasAwake[k] = true; maxV = Mathf.Max(maxV, made[k].Body.isKinematic ? 0f : made[k].Body.linearVelocity.magnitude); } yield return Tick(); }
            foreach (var w in wasAwake) if (w) woke++;
            int floating = 0; float worst = 0f; foreach (var p in made) { float gap = HoldRig.GapBelow(p, 0.5f); if (gap > 0.01f) floating++; worst = Mathf.Max(worst, gap); }
            Log($"shrink 30 % in rest ({(ruleRest ? "b" : "a")}): settled awake {awake0}/6 before; after: {woke} woke, fastest {maxV:0.00} m/s, {floating} left floating (worst gap {worst:0.000} m){(ruleRest ? $", {dropped} woken by the support rule, frozen again {made.FindAll(q => q.Frozen).Count}/6" : "")}{(false ? $", {dropped} rule poses dropped to their support" : "")}");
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
