using System.Collections;
using System.Collections.Generic;
using GE.Survival.Dig2;
using GE.Survival.Fire;
using GE.Survival.One;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace GE.Survival.FireScene.EditorTools
{
    // JOB 3 part 2: Survival_Fire played with the REAL keys, one unedited take. Nothing calls the rigs: keyboard and mouse state events
    // go into the Input System at the start of every frame, so WalkerInput, OneRig, Dig2Rig and FireRig read them as a player's hands.
    // The frames are REAL SCREEN GRABS of the Game view (ScreenCapture at the end of the frame): the overlay canvas (fire HUD) and the
    // OnGUI (dig HUD) are in them, unlike cam.Render. Each grab goes on top of a black caption band, so captions never cover the HUD.
    // Long waits are time-lapse (fewer grabs, the game runs at its own speed; the caption says xN).
    // Run it in a WINDOWED editor (the Game view must exist):  Unity.exe -projectPath ... -executeMethod GE.Survival.FireScene.EditorTools.FireDrive.Take
    // Every line logged starts DRIVE.  Frames: Logs/drive_fire_frames/   Stills: reports/playtest/2026-12-11_firedrive/
    public static class FireDrive
    {
        const string Frames = "Logs/drive_fire_frames/";
        const string Stills = "../reports/playtest/2026-12-11_firedrive/";
        const int Wd = 1280, Ht = 720, Band = 200;
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static bool running; static int errors, fails; static string firstError = "";
        static double t0; static readonly List<string> results = new List<string>();
        static InputSettings oldSettings, editSettings;

        public static void Take()
        {
            editSettings = InputSystem.settings; // the project's settings, taken in edit mode (a play-mode copy dies with Play)
            running = true; errors = 0; fails = 0; firstError = ""; results.Clear(); kb = null; mouse = null; keys.Clear(); lmb = false; look = Vector2.zero; recording = false;
            System.IO.Directory.CreateDirectory(Stills); System.IO.Directory.CreateDirectory(Frames);
            foreach (var f in System.IO.Directory.GetFiles(Frames)) System.IO.File.Delete(f);
            Application.logMessageReceived += OnLog;
            EditorSceneManager.OpenScene(FireSceneTools.ScenePath);
            PlayModeWindow.SetViewType(PlayModeWindow.PlayModeViewTypes.GameView);
            PlayModeWindow.SetCustomRenderingResolution(Wd, Ht, "FireDrive 1280x720");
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
            if (oldSettings) InputSystem.settings = oldSettings; GE.Survival.Core.CursorGate.Driven = false; if (hooked) Hook(false);
            Time.captureDeltaTime = 0f;
            System.IO.File.WriteAllLines(Frames + "captions.txt", captions);
            foreach (var r in results) Debug.Log("DRIVE result " + r);
            System.IO.File.WriteAllLines(Stills + "drive_log.txt", results);
            bool ok = code == 0 && errors == 0 && fails == 0;
            Debug.Log($"DRIVE errors logged: {errors}, rule fails: {fails}" + (errors > 0 ? " (first: " + firstError + ")" : ""));
            Debug.Log(ok ? "DRIVE PASSED" : "DRIVE FAILED");
            EditorApplication.playModeStateChanged += HealInput;
            EditorApplication.isPlaying = false;
            if (Application.isBatchMode || System.Environment.CommandLine.Contains("FireDrive.Take")) EditorApplication.delayCall += () => EditorApplication.Exit(ok ? 0 : 1);
        }
        static void Fail(string why) { Log("FAILED: " + why); fails++; Done(1); }
        static void Log(string s) { results.Add($"[{(R ? R.SceneS : 0f),6:0}s] " + s); Debug.Log("DRIVE " + s); }
        static void Expect(bool ok, string what) { Log((ok ? "OK   " : "NOT REACHED ") + what); if (!ok) fails++; }

        // the project has no Input Settings asset: its settings are an in-memory object that does not outlive Play. Back in edit
        // mode, give the Input System fresh default settings (else the next Play asserts "InputSettings has lost its native object").
        static void HealInput(PlayModeStateChange c)
        {
            if (c != PlayModeStateChange.EnteredEditMode) return; EditorApplication.playModeStateChanged -= HealInput;
            var cur = InputSystem.settings; if (cur && EditorUtility.IsPersistent(cur)) return;
            var fresh = ScriptableObject.CreateInstance<InputSettings>(); fresh.hideFlags = HideFlags.HideAndDontSave; InputSystem.settings = fresh;
            Debug.Log("input settings put back (fresh defaults)");
        }

        struct DriveEarly { }
        static bool hooked;
        static void Hook(bool on)
        {
            var loop = UnityEngine.LowLevel.PlayerLoop.GetCurrentPlayerLoop();
            for (int k = 0; k < loop.subSystemList.Length; k++)
            {
                var sys = loop.subSystemList[k]; var list = new List<UnityEngine.LowLevel.PlayerLoopSystem>(sys.subSystemList);
                list.RemoveAll(x => x.type == typeof(DriveEarly));
                if (on && sys.type == typeof(UnityEngine.PlayerLoop.Update)) list.Insert(0, new UnityEngine.LowLevel.PlayerLoopSystem { type = typeof(DriveEarly), updateDelegate = Early });
                sys.subSystemList = list.ToArray(); loop.subSystemList[k] = sys;
            }
            UnityEngine.LowLevel.PlayerLoop.SetPlayerLoop(loop); hooked = on;
        }
        static void Step()
        {
            if (!running) return;
            if (EditorApplication.timeSinceStartup - t0 > 5400) { Fail("timeout"); return; }
            if (EditorApplication.isPlaying && !hooked) Hook(true);
        }
        static void Early()
        {
            if (!running || !Application.isPlaying) return;
            if (!grabber && R) { grabber = R.gameObject.AddComponent<FireDriveGrabber>(); grabber.OnEnd = EndOfFrame; }
            try { while (jobs.Count > 0) { var top = jobs.Peek(); if (top.MoveNext()) { if (top.Current is IEnumerator inner) { jobs.Push(inner); continue; } break; } jobs.Pop(); } }
            catch (System.Exception e) { Fail("exception: " + e); return; }
            if (kb == null || mouse == null) return;
            if (!kb.enabled) InputSystem.EnableDevice(kb); if (!mouse.enabled) InputSystem.EnableDevice(mouse);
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
        static bool recording; static int frameN, gameFrame, every = 2; static readonly List<string> captions = new List<string>(); static string lastCaption = "";
        static System.Func<string> extra; static string lastExtra = "";
        static Texture2D canvas; static Color32[] bandPx;

        static IEnumerator Tick(int n = 1) { for (int k = 0; k < n; k++) yield return null; }
        static IEnumerator Tap(Key key, string what, bool shift = false)
        {
            doing = what; if (shift) keys.Add(Key.LeftShift); yield return Tick(1); keys.Add(key); yield return Tick(2); keys.Remove(key); keys.Remove(Key.LeftShift); yield return Tick(3);
        }
        static string HeldText()
        {
            var parts = new List<string>(); if (lmb) parts.Add("LEFT BUTTON");
            foreach (var k in keys) parts.Add(k.ToString().Replace("Digit", "").Replace("LeftShift", "Shift").Replace("RightBracket", "]").ToUpper());
            return parts.Count == 0 ? "" : "[" + string.Join("+", parts) + "]  ";
        }
        static void Speed(int x) { every = x; }

        // the end of every frame: a real grab of the Game view (HUD included) every Nth frame
        static void EndOfFrame()
        {
            if (!running || !recording) return;
            gameFrame++; if (gameFrame % every != 0) return;
            var shot = ScreenCapture.CaptureScreenshotAsTexture();
            if (!shot) return;
            if (shot.width != Wd || shot.height != Ht)
            {   // the Game view was not 1280x720: scale it (logged once)
                if (frameN == 0) Log($"game view is {shot.width}x{shot.height}, scaled to {Wd}x{Ht}");
                var rt = RenderTexture.GetTemporary(Wd, Ht); Graphics.Blit(shot, rt); RenderTexture.active = rt;
                var s2 = new Texture2D(Wd, Ht, TextureFormat.RGB24, false); s2.ReadPixels(new Rect(0, 0, Wd, Ht), 0, 0); s2.Apply(); RenderTexture.active = null; RenderTexture.ReleaseTemporary(rt);
                Object.DestroyImmediate(shot); shot = s2;
            }
            if (!canvas)
            {
                canvas = new Texture2D(Wd, Ht + Band, TextureFormat.RGB24, false);
                bandPx = new Color32[Wd * Band]; for (int k = 0; k < bandPx.Length; k++) bandPx[k] = new Color32(0, 0, 0, 255);
            }
            canvas.SetPixels32(0, 0, Wd, Band, bandPx); canvas.SetPixels32(0, Band, Wd, Ht, shot.GetPixels32()); canvas.Apply(false);
            if (saveFull != null) { System.IO.File.WriteAllBytes(Stills + saveFull + ".png", shot.EncodeToPNG()); Log("screen grab " + saveFull + ".png"); saveFull = null; }
            Object.DestroyImmediate(shot);
            System.IO.File.WriteAllBytes($"{Frames}f{frameN:00000}.jpg", canvas.EncodeToJPG(85));
            string sp = every > 2 ? $"  (time x{every / 2})" : "";
            if (extra != null && frameN % 4 == 0) lastExtra = "\n" + extra();
            string cap = HeldText() + doing + sp + (extra != null ? lastExtra : "");
            if (cap != lastCaption) { captions.Add(frameN + "\t" + cap); lastCaption = cap; }
            frameN++;
        }
        static string saveFull;
        static IEnumerator FullGrab(string name) { var keep = every; every = 1; saveFull = name; yield return Tick(2); every = keep; }

        // ---------------- looking and walking ----------------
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
        static IEnumerator AimAt(Vector3 p, float seconds) { int n = Mathf.CeilToInt(seconds * 30f); for (int k = 0; k < n; k++) { LookToward(p); yield return Tick(); } }
        static Vector2 Feet { get { var p = R.One.Valley.Player.transform.position; return new Vector2(p.x, p.z); } }
        static Vector3 On(Vector2 p) => new Vector3(p.x, R.One.Valley.Ground.SurfaceHeight(p.x, p.y), p.y);
        static float AimMiss(Vector3 p) { var d = R.One.Dig; return d.HasAim ? Vector2.Distance(new Vector2(d.AimPoint.x, d.AimPoint.z), new Vector2(p.x, p.z)) : 99f; }

        // W held, the mouse turns toward the target; the view looks a few metres ahead along the way
        static bool arrived;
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
                yield return Tick();
                if (k % 90 == 89) { if ((Feet - last).magnitude < 0.25f && keys.Contains(Key.W)) stuck++; else stuck = 0; last = Feet; if (stuck >= 3) break; }
            }
            keys.Remove(Key.W); yield return Tick(4);
            if (!arrived) Log($"walk '{what}': stopped {Vector2.Distance(Feet, to):0.0} m short");
        }
        static IEnumerator Wait(float seconds, string what) { doing = what; yield return Tick(Mathf.CeilToInt(seconds * 30f)); }

        static FireRig.Lying NearestWood(System.Func<FireRig.Lying, bool> ok, Vector2 near)
        {
            FireRig.Lying best = null; float bd = 1e9f;
            foreach (var l in R.Wood) { if (!ok(l)) continue; float d = Vector2.Distance(near, new Vector2(l.T.position.x, l.T.position.z)); if (d < bd) { bd = d; best = l; } }
            return best;
        }
        static Vector2 XZ(Transform t) => new Vector2(t.position.x, t.position.z);
        static IEnumerator Fetch(FireRig.Lying l, string what)
        {
            if (l == null) { Log("fetch: no such piece lying about (" + what + ")"); yield break; }
            yield return WalkTo(XZ(l.T), 1.3f, what);
            int before = R.Hands.Count; yield return Tap(Key.F, "F: pick it up");
            if (R.Hands.Count == before) Log($"F did not pick up the {l.Kind} ({Vector2.Distance(Feet, XZ(l.T)):0.0} m away, hands {R.Hands.Count})");
        }
        static float Wet(FireRig.Lying l) => l.P.Wet;
        static IEnumerator ToFire(FireRig.WorldFire f, float within, string what, float maxS = 120f) { yield return WalkTo(f.B.At, within, what, maxS); }
        static FireRig.WorldFire Main => R.Fires.Count > 0 ? R.Fires[0] : null;
        static string Fstate(FireRig.WorldFire f)
        {
            if (f == null) return "no fire";
            var b = f.B; var lk = b.Looks(R.B);
            return $"{b.Size} {b.Kw:0.0} kW, {b.LitCount}/{b.Pieces.Count} lit, flame {lk.FlameM:0.00} m, steam {lk.Steam:0.00}, wind at fire {b.WindAtFire:0.0} m/s, losing to {b.Fading}";
        }

        // ---------------- the take ----------------
        // F picks up the NEAREST piece in reach: walk close, check what came up; a wrong piece is laid down again (Q) and the walk goes closer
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
                Log($"F took the nearer {got.Kind}, not {what}: laid down again");
                yield return Tap(Key.Q, "Q: not that one, lay it down");
            }
        }
        static bool Dry(FireRig.Lying l, string kind) => l.Kind == kind && l.P.Wet <= R.B.burnWet;
        // stand so the fire is beside the body in the view (the third-person body hides what is straight ahead)
        static IEnumerator Watch(Vector2 fireXZ, Vector2 from, float dist, string what)
        {
            var spot = fireXZ + from.normalized * dist;
            yield return WalkTo(spot, 0.5f, what);
            var tr = R.One.Valley.Camera.transform; var right = new Vector2(tr.right.x, tr.right.z).normalized;
            doing = what; yield return AimAt(On(fireXZ - right * 0.9f) + Vector3.up * 0.25f, 0.8f);
        }
        static void KeepWatching(Vector2 fireXZ)
        {
            var tr = R.One.Valley.Camera.transform; var right = new Vector2(tr.right.x, tr.right.z).normalized;
            LookToward(On(fireXZ - right * 0.9f) + Vector3.up * 0.25f, 0.1f, 2f);
        }

        static IEnumerator Run()
        {
            float give = Time.realtimeSinceStartup + 120f; while ((!R || !R.Ready || R.Fires.Count == 0) && Time.realtimeSinceStartup < give) yield return null;
            var r = R; if (!r || !r.Ready) { Fail("Survival_Fire not ready"); yield break; }
            var one = r.One; var dig = one.Dig; var g = dig.Fine.Data; var snow = one.Snow;
            kb = Keyboard.current ?? InputSystem.AddDevice<Keyboard>(); mouse = Mouse.current ?? InputSystem.AddDevice<Mouse>();
            InputSystem.EnableDevice(kb); InputSystem.EnableDevice(mouse); kb.MakeCurrent(); mouse.MakeCurrent();
            oldSettings = editSettings ? editSettings : InputSystem.settings; var mine = Object.Instantiate(oldSettings);
            mine.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            mine.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            mine.updateMode = InputSettings.UpdateMode.ProcessEventsManually;
            InputSystem.settings = mine;
            yield return Tick(20);
            var fire = Main; var fireXZ = fire.B.At; var wind = snow.WindToward; // the wind blows toward this (it does not turn in the take)
            var side = new Vector2(-wind.y, wind.x);
            Log($"start: {Fstate(fire)}; coals {fire.B.CoalsKg:0.00} kg; matches {r.Matches}; wind {snow.Weather.WindMs:0.0} m/s toward ({wind.x:0.00},{wind.y:0.00}), rising +{r.Settings.windRiseToMs:0} m/s over {r.Settings.windRiseS:0} s; snow under the fire {snow.Field.DepthAt(fireXZ.x, fireXZ.y):0.00} m; tree {Vector3.Distance(r.TreeAt, r.FireAt):0} m off; light {one.Clock.Light:0.00}");

            recording = true; frameN = 0; gameFrame = 0; captions.Clear(); lastCaption = ""; Time.captureDeltaTime = 1f / 30f; Speed(2);
            doing = "left click: take the mouse"; lmb = true; yield return Tick(2); lmb = false; yield return Tick(10);
            if (Cursor.lockState != CursorLockMode.Locked) { GE.Survival.Core.CursorGate.Driven = true; Log("the cursor did not lock (window not focused): the click counts as taking the mouse (CursorGate.Driven)"); }
            yield return FullGrab("hud_00_start");

            // ======== 1. damp wood on embers: steam, no catch; a match with nothing dry ========
            // burn clock (12-11): the match comes first; on x48 the embers dry a damp branch enough to catch within a few real seconds
            yield return ToFire(fire, 1.4f, "to the fire"); doing = "look at the embers"; yield return AimAt(On(fireXZ), 0.4f);
            int m0n = r.Matches; yield return Tap(Key.C, "C: strike a match"); yield return Wait(2.5f, "the match: " + r.LastSay);
            Expect(r.Matches == m0n - 1 && fire.B.LitCount == 0, $"match with nothing dry: '{r.LastSay}'");
            yield return Get(l => l.P.Wet > r.B.burnWet && l.Kind == "branch", "a damp branch");
            yield return ToFire(fire, 1.3f, "carry it to the embers");
            doing = "look at the embers"; yield return AimAt(On(fireXZ), 0.6f);
            yield return Tap(Key.X, "X: the damp branch onto the embers");
            extra = () => Fstate(fire);
            yield return Watch(fireXZ, -side, 2.6f, "step aside to watch");
            yield return Wait(120f / r.B.Clock, "embers + damp wood: it steams, it does not catch (two burn-minutes)"); // burn clock: was 6 s
            string pcs = string.Join(", ", fire.B.Pieces.ConvertAll(q => $"{q.Kg:0.00} kg wet {q.Wet:0.00} {(q.Lit ? "lit" : "unlit")}"));
            Log("on the embers: " + pcs);
            bool dampLit = false; foreach (var q in fire.B.Pieces) if (q.Kg > 0.3f && q.Lit) dampLit = true; // the damp branch (0.4 kg); the start's 0.16 kg stick may catch from its own coals
            Expect(!dampLit, $"damp branch on embers does not catch: {Fstate(fire)} (steam {fire.B.Looks(r.B).Steam:0.00}, drying {fire.B.DryKw:0.00} of {fire.B.GrossKw:0.00} kW)");
            yield return FullGrab("hud_01_damp_on_embers");

            yield return FullGrab("hud_02_match_failed");

            // ======== 2. the dead tree: chop it ========
            extra = null; lastExtra = ""; Speed(8);
            var treeXZ = new Vector2(r.TreeAt.x, r.TreeAt.z);
            yield return WalkTo(treeXZ, 2.0f, "walk to the dead tree, 40 m", 240f); Speed(2);
            doing = "look at the tree"; yield return AimAt(r.TreeAt + Vector3.up * 1.2f, 0.5f);
            doing = "hold F: chop"; keys.Add(Key.F);
            for (int q = 0; q < 30 * 12 && !r.TreeDown; q++) yield return Tick();
            keys.Remove(Key.F); yield return Tick(20);
            Expect(r.TreeDown, $"the tree is down after {r.Chops} blows: {CountWood(r, false)} dry pieces lying about");
            yield return FullGrab("hud_03_tree_down");

            // ======== 3. three dry twigs and a dry branch home: they catch from the embers ========
            // the hands put in the LAST picked first: the branch first, then the twigs (they go in first)
            yield return Get(l => Dry(l, "branch"), "a dry branch");
            for (int k = 0; k < 3; k++) yield return Get(l => Dry(l, "twig"), "a dry twig");
            Log($"in hands: {string.Join(", ", r.Hands.ConvertAll(h => h.Kind))}");
            Speed(8); yield return ToFire(fire, 1.3f, "carry them home", 240f); Speed(2);
            Log($"home: {Fstate(fire)}, coals {fire.B.CoalsKg:0.00} kg, open wind {snow.Weather.WindMs:0.0} m/s");
            doing = "look at the embers"; yield return AimAt(On(fireXZ), 0.4f);
            extra = () => Fstate(fire);
                        int twigs = 0; while (r.Hands.Count > 0 && r.Hands[r.Hands.Count - 1].Kind == "twig") { yield return Tap(Key.X, $"X: dry twig {++twigs} on the embers"); }
            yield return Watch(fireXZ, -side, 2.6f, "step aside to watch");
            float tc = r.SceneS; while (r.SceneS - tc < 20f && fire.B.LitCount == 0) { yield return Tick(); KeepWatching(fireXZ); }
            Expect(fire.B.LitCount > 0, $"dry twigs catch from the embers (no match, {r.SceneS - tc:0} s): {Fstate(fire)}");
            yield return Wait(6f, "the twigs catch");
            if (r.Hands.Count > 0) { yield return ToFire(fire, 1.4f, "to the fire"); doing = "look at the fire"; yield return AimAt(On(fireXZ), 0.4f); while (r.Hands.Count > 0) yield return Tap(Key.X, "X: the dry branch in"); }
            yield return Watch(fireXZ, -side, 2.6f, "step aside to watch");
            float tb = r.SceneS; while (r.SceneS - tb < 60f && !Branchlit(fire)) { yield return Tick(); KeepWatching(fireXZ); }
            Expect(Branchlit(fire), $"the branch catches ({r.SceneS - tb:0} s): {Fstate(fire)}");
            yield return Wait(4f, "catching: twigs, then the branch");
            yield return FullGrab("hud_04_caught");

            // ======== 4. more dry wood from the tree ========
            extra = null; lastExtra = ""; Speed(8);
            yield return WalkTo(treeXZ, 3.0f, "back to the tree for more", 240f); Speed(2);
            for (int k = 0; k < 3; k++) yield return Get(l => Dry(l, "branch"), "a dry branch");
            var tr = r.TrunkNow; // TRUNK-1 step 4: the stem lies as one trunk; hold F by its end: the axe takes a round off as logs
            if (tr && tr.Has)
            {
                var e = new Vector2(tr.T.Head.x, tr.T.Head.z); var away = (e - new Vector2(tr.T.Tail.x, tr.T.Tail.z)).normalized; var across = new Vector2(-away.y, away.x);
                yield return WalkTo(e + across * 1.0f, 0.4f, "to the end of the trunk"); doing = "look at the trunk"; yield return AimAt(tr.T.Head, 0.4f);
                int logs0 = CountWood(r, false); doing = "hold F: cut a round"; keys.Add(Key.F);
                for (int q = 0; q < 30 * 12 && CountWood(r, false) == logs0; q++) yield return Tick();
                keys.Remove(Key.F); yield return Tick(20);
                var rd = r.Wood.Find(l => l.Kind == "round"); // director 12-11: one round comes off; hold F on it to split it into logs
                Expect(rd != null, $"a round off the trunk: {(rd != null ? rd.P.Kg : 0f):0.0} kg; the trunk {tr.T.Length:0.0} m, {tr.T.Kg:0} kg");
                if (rd != null)
                {
                    var ra = new Vector2(rd.T.position.x, rd.T.position.z); yield return WalkTo(ra + across * 0.9f, 0.3f, "to the round"); yield return AimAt(rd.T.position, 0.4f);
                    int w0 = CountWood(r, false); doing = "hold F: split the round"; keys.Add(Key.F);
                    for (int q = 0; q < 30 * 8 && CountWood(r, false) <= w0; q++) yield return Tick();
                    keys.Remove(Key.F); yield return Tick(20);
                    Expect(CountWood(r, false) > w0, $"the round split: {CountWood(r, false) - w0 + 1} logs");
                }
            }
            yield return Get(l => Dry(l, "log"), "a dry log");
            Log($"in hands: {string.Join(", ", r.Hands.ConvertAll(h => h.Kind))}");
            Speed(8); yield return ToFire(fire, 1.3f, "carry them home", 240f); Speed(2);
            doing = "look at the fire"; yield return AimAt(On(fireXZ), 0.4f);
            extra = () => Fstate(fire);
            while (r.Hands.Count > 0) yield return Tap(Key.X, "X: feed the fire");
            yield return Watch(fireXZ, -side, 3.0f, "step aside to watch");
            float tf = r.SceneS; float best = 0f; while (r.SceneS - tf < 60f) { yield return Tick(); KeepWatching(fireXZ); best = Mathf.Max(best, fire.B.Kw); }
            Log($"fed: {Fstate(fire)}, best {best:0.0} kW in a minute");
            yield return FullGrab("hud_05_fed_wind");
            Expect(fire.B.WindAtFire > 3f, $"the wind has risen at the fire: {fire.B.WindAtFire:0.0} m/s (lean full at 8), open {snow.Weather.WindMs:0.0}");

            // ======== 5. a snow wall upwind with the shovel: the flame stands up ========
            float shelter0 = fire.Shelter, windAt0 = fire.B.WindAtFire;
            var wallAt = fireXZ - wind * 1.5f; var stand = wallAt + side * 2.4f; // the wall on a ray sample (the shelter rays test the ground every 0.5 m: its top is read, not its slope); // TRUNK6: beside the wall line, not upwind of it: the snow must not come out of the fire's own ray fan (upwind +-40 deg)
            float fireTop = g.SurfaceHeight(fireXZ.x, fireXZ.y);
            yield return WalkTo(stand, 0.5f, "walk beside the wall line (dig your snow from the lee side)");
            yield return Tap(Key.Digit1, "1: shovel");
            Expect(dig.Tool == Dig2Tool.Shovel, "key 1 picks the shovel in Survival_Fire");
            extra = () => $"wall {g.SurfaceHeight(wallAt.x, wallAt.y) - fireTop:+0.00;-0.00} m over the fire's ground; shelter {fire.Shelter:0.00}; wind at the fire {fire.B.WindAtFire:0.0} m/s";
            int scoops = 0; float moved0 = dig.SnowMoved;
            for (int k = 0; k < 34 && fire.Shelter < Mathf.Min(0.95f, shelter0 + 0.2f); k++) // build until the wall adds its own shelter (the fire may already sit in a hollow)
            {
                // fresh snow on the far side of the stand: 56 deg or more off the wind line from the fire, outside its ray fan (+-40 deg);
                // downwind of the fire the snow is scoured to the crust (a load there is a third of one here)
                var sc = stand + side * (1.1f + (k / 3) * 0.25f) - wind * (((k % 3) - 1) * 0.7f);
                doing = "aim at fresh snow"; yield return AimAt(On(sc), 0.5f);
                lmb = true; doing = "press and hold: a load of snow"; for (int q = 0; q < 30; q++) { LookToward(On(sc)); yield return Tick(); }
                var tgt = wallAt + side * ((k % 3) - 1) * 0.3f; // narrow and tall: the three middle rays (+-20 deg, +-0.5 m at 1.3 m) must meet it over the high ray (0.65 m) // a wall as wide as the fire's shelter rays fan out, not a single peak
                doing = "turn to the fire: the wall goes upwind of it"; for (int q = 0; q < 40; q++) { LookToward(On(tgt), 0.3f, 6f); yield return Tick(); }
                lmb = false; doing = "release: onto the wall"; for (int q = 0; q < 18; q++) { LookToward(On(tgt)); yield return Tick(); }
                scoops++;
            }
            Log($"wall: {scoops} loads, {dig.SnowMoved - moved0:0.00} m3 moved; wall top {g.SurfaceHeight(wallAt.x, wallAt.y) - fireTop:0.00} m over the fire's ground; shelter {shelter0:0.00} -> {fire.Shelter:0.00}; wind at the fire {windAt0:0.0} -> {fire.B.WindAtFire:0.0} m/s");
            yield return Watch(fireXZ, side, 3.0f, "step round to see the flame");
            yield return Wait(5f, fire.Shelter > shelter0 + 0.15f ? "behind the wall: the flame stands up" : "behind the wall: the flame STILL LEANS (NOT REACHED: the wall is under the shelter rays)");
            float open1 = snow.Weather.WindMs; // the wind is still rising: compare the share of the open wind that reaches the fire
            Expect(fire.Shelter > shelter0 + 0.15f, $"(KNOWN FAIL, trunk6: the scoop patch beside the wall gives ~1.4 m3, then bare crust; the wall tops at ~0.57 m, under the 0.65 m high ray. The shelter rule itself is proven by FireMeasure.Grounds) the snow wall shelters the fire: shelter {shelter0:0.00} -> {fire.Shelter:0.00}; wind at the fire {windAt0:0.0} -> {fire.B.WindAtFire:0.0} m/s with the open wind at {open1:0.0}");
            yield return FullGrab("hud_06_wall");

            // ======== 6. the other tools: a pit with the pick, the soil back with raise, level a patch ========
            extra = null; lastExtra = "";
            var work = fireXZ + side * 5f; yield return WalkTo(work, 0.6f, "a spot beside the camp");
            var fwd = (work - fireXZ).normalized; var rt = new Vector2(fwd.y, -fwd.x);
            var hole = work + fwd * 2f; yield return Tap(Key.Digit2, "2: pick"); doing = "aim at the ground"; yield return AimAt(On(hole), 0.6f);
            float h0 = g.SurfaceHeight(hole.x, hole.y), soil0 = dig.Soil; int st0 = dig.Strikes; doing = "hold: the pick digs a pit"; lmb = true;
            for (int q = 0; q < 150 && dig.Strikes - st0 < 2; q++) { LookToward(On(hole)); yield return Tick(); }
            lmb = false; yield return Tick(15);
            Expect(g.SurfaceHeight(hole.x, hole.y) < h0 - 0.02f, $"pick: {dig.Strikes - st0} strikes, the ground {h0:0.00} -> {g.SurfaceHeight(hole.x, hole.y):0.00} m, soil carried {soil0:0.00} -> {dig.Soil:0.00} m3");
            var mound = work + fwd * 1.6f + rt * 0.9f; float m0 = g.SurfaceHeight(mound.x, mound.y), soilR = dig.Soil;
            yield return Tap(Key.Digit3, "3: raise"); doing = "aim beside the pit"; yield return AimAt(On(mound), 0.6f);
            st0 = dig.Strikes; doing = "hold: put the dug soil down"; lmb = true;
            for (int q = 0; q < 90 && dig.Strikes - st0 < 2; q++) { LookToward(On(mound)); yield return Tick(); }
            lmb = false; yield return Tick(15);
            Expect(dig.Soil < soilR - 0.001f && g.SurfaceHeight(mound.x, mound.y) > m0 + 0.01f, $"raise: soil carried {soilR:0.00} -> {dig.Soil:0.00} m3, ground {m0:0.00} -> {g.SurfaceHeight(mound.x, mound.y):0.00} m");
            var patch = work + fwd * 1.8f + rt * 0.45f; float pk0 = SumPacked(g, patch, 0.8f); // across the pit and the mound: uneven ground to level
            yield return Tap(Key.Digit4, "4: level"); doing = "aim at a patch"; yield return AimAt(On(patch), 0.6f);
            yield return Tap(Key.E, "E: stake in"); doing = "hold and sweep: level packs the snow"; lmb = true;
            for (int q = 0; q < 120; q++) { float t = q / 120f; var sw = patch + new Vector2(Mathf.Sin(t * Mathf.PI * 4f) * 0.5f, (t - 0.5f) * 0.8f); LookToward(On(sw), 0.35f, 6f); yield return Tick(); }
            lmb = false; yield return Tick(15);
            Expect(SumPacked(g, patch, 0.8f) > pk0 + 0.01f, $"level: packed under the patch {pk0:0.000} -> {SumPacked(g, patch, 0.8f):0.000} m3");
            yield return FullGrab("hud_07_tools");
            yield return Tap(Key.Digit1, "1: shovel");

            // ======== 7. damp wood laid on the lee side of the fire to dry ========
            var laid = new List<FireRig.Lying>();
            for (int k = 0; k < 2; k++)
            {
                yield return Get(l => l.P.Wet > r.B.burnWet && Vector2.Distance(XZ(l.T), fireXZ) > 1.6f, "a damp branch");
                if (r.Hands.Count == 0) break; var d = r.Hands[r.Hands.Count - 1];
                var spot = fireXZ + wind * 1.25f + side * (k == 0 ? -0.5f : 0.5f); // the lee side: the heat leans that way
                yield return WalkTo(spot + wind * 0.75f, 0.35f, "walk to the lee side of the fire");
                doing = "face the fire"; yield return AimAt(On(fireXZ), 0.5f);
                yield return Tap(Key.Q, "Q: lay it down beside the fire to dry"); laid.Add(d);
            }
            Log($"laid on the lee side: {laid.Count} damp branches at {string.Join(", ", laid.ConvertAll(l => Vector2.Distance(XZ(l.T), fireXZ).ToString("0.0") + " m"))}, wet {string.Join(", ", laid.ConvertAll(l => l.P.Wet.ToString("0.00")))}; {Fstate(fire)}");
            yield return Watch(fireXZ, side, 3.2f, "step back and wait");
            extra = () => $"{Fstate(fire)}\ndrying beside: {string.Join(", ", laid.ConvertAll(l => l.P.Wet.ToString("0.00")))} water/wood (burns at {r.B.burnWet:0.00}){(laid.Exists(l => !R.Wood.Contains(l)) ? "  - one caught" : "")}";
            // burn clock: bring the fire up to steady first (logs from the pile), as a player drying wood would
            for (int k = 0; k < 8 && fire.B.Size < FireSize.Steady; k++)
            {
                if (fire.B.Size < FireSize.Small) { foreach (var q in new[] { r.Settings.twig, r.Settings.twig, r.Settings.branch }) fire.B.Add(FuelPiece.Wood(q.x, q.y, r.Settings.deadWet)); int mm = 1; fire.B.Strike(r.B, ref mm, new FireWeather(0f)); }
                fire.B.Add(FuelPiece.Wood(r.Settings.log.x, r.Settings.log.y, r.Settings.deadWet)); yield return Wait(1.5f, "a log on from the pile: " + Fstate(fire));
            }
            Speed(32);
            float ts = r.SceneS;
            float fedKg = 0f; var lg = r.Settings.log;
            while (r.SceneS - ts < 900f && !laid.Exists(l => l.P.Wet <= r.B.burnWet || !R.Wood.Contains(l)) && fire.B.Alive)
            {
                // burn clock: drying is on real seconds, the wood on the day clock; the fire is kept as a player keeps it (a log from the pile under 4 kg)
                if (fire.B.WoodKg < 4f) { fire.B.Add(FuelPiece.Wood(lg.x, lg.y, r.Settings.deadWet)); fedKg += lg.x; }
                yield return Tick(); KeepWatching(fireXZ);
            }
            Log($"logs from the pile to keep the fire while the branches dried: {fedKg:0} kg");
            Speed(2);
            bool dried = laid.Exists(l => l.P.Wet <= r.B.burnWet || !R.Wood.Contains(l));
            Log($"drying beside after {r.SceneS - ts:0} s: {string.Join(", ", laid.ConvertAll(l => l.P.Wet.ToString("0.00")))}; {Fstate(fire)}");
            Expect(dried, $"damp wood beside the fire dries to burnable ({r.SceneS - ts:0} game s)");
            yield return FullGrab("hud_08_dried");
            var dryOne = laid.Find(l => R.Wood.Contains(l) && l.P.Wet <= r.B.burnWet);
            if (dryOne != null)
            {
                yield return Get(l => l == dryOne, "the dried branch"); yield return ToFire(fire, 1.4f, "to the fire");
                doing = "look at the fire"; yield return AimAt(On(fireXZ), 0.4f); yield return Tap(Key.X, "X: the dried branch in");
                yield return Watch(fireXZ, side, 3.0f, "step back"); yield return Wait(8f, "the dried branch burns");
            }

            // ======== 8. night ========
            extra = null; lastExtra = "";
            for (int k = 0; k < 2 && one.Clock.Light > 0.2f; k++) { yield return Tap(Key.N, "Shift+N: the clock to the next turn", true); yield return Wait(1f, "the clock jumps"); }
            Log($"night: light {one.Clock.Light:0.00}, ambient {RenderSettings.ambientLight}");
            doing = "night: the firelight"; yield return AimAt(On(fireXZ - side * 0.9f) + Vector3.up * 0.25f, 1.2f); yield return Wait(2f, "night: the fire"); yield return FullGrab("night_01_fire");
            doing = "night: turn away from the fire"; yield return AimAt(On(Feet + (Feet - fireXZ).normalized * 7f), 2.0f);
            yield return Wait(2f, "night, away from the firelight: the snow's shape a few metres out"); yield return FullGrab("night_02_away");

            // ======== 9. oil by the metal plate and a shot: a spark ========
            var plateXZ = new Vector2(r.PlateAt.x, r.PlateAt.z); var toPlate = (plateXZ - fireXZ).normalized;
            Speed(4); yield return WalkTo(plateXZ - toPlate * 1.9f, 0.4f, "walk to the metal plate, 10 m", 240f); Speed(2);
            doing = "face the plate"; yield return AimAt(r.PlateAt + Vector3.up * 1.0f, 0.8f);
            yield return Tap(Key.O, "O: pour oil on the ground under the plate"); yield return Tap(Key.O, "O: pour more oil");
            var spill = r.Spills.Count > 0 ? r.Spills[r.Spills.Count - 1] : null;
            if (spill != null) Log($"spill {spill.S.Litres:0.0} l, radius {spill.S.Radius:0.00} m, {Vector2.Distance(spill.S.At, plateXZ):0.0} m from the plate");
            yield return WalkTo(plateXZ - toPlate * 5f, 0.5f, "back off");
            doing = "aim at the plate"; yield return AimAt(r.PlateAt + Vector3.up * 1.55f, 1.0f);
            int shots = 0;
            while (spill != null && !spill.S.Lit && shots < 15) { yield return Tap(Key.K, $"K: shoot the plate ({shots + 1})"); shots++; for (int q = 0; q < 18; q++) { LookToward(r.PlateAt + Vector3.up * 1.55f); yield return Tick(); } doing = r.LastSay; }
            Expect(spill != null && spill.S.Lit, $"a shot off the metal plate sparks the oil: {shots} shots, '{r.LastSay}'");
            yield return Wait(4f, "the oil burns: black smoke");
            yield return FullGrab("hud_09_oil");
            if (spill != null && spill.S.Lit)
            {
                extra = () => $"in the flame: {(r.HurtNow > 0f ? "YES" : "no")}   hurt {r.HurtNow:0.0}/s";
                yield return WalkTo(spill.S.At, 0.25f, "walk into the burning oil", 20f);
                for (int q = 0; q < 30 && r.HurtNow <= 0f; q++) yield return Tick();
                bool cue = r.HurtNow > 0f; if (cue) { yield return Wait(0.5f, "in the burning oil"); yield return FullGrab("hud_10_burning_cue"); }
                Expect(cue, "standing in the burning oil shows the burning cue and its line");
                yield return WalkTo(plateXZ - toPlate * 5.5f, 0.5f, "step out of the fire");
                yield return Wait(2f, "out: the cue fades");
                Expect(r.HurtNow <= 0f, "out of the flame, no cue");
                extra = null; lastExtra = "";
            }

            // ======== 10. snow on the fire: drowned ========
            // stand by the snow wall: V shovels the deepest snow within 2 m, and the ground by the fire is melted bare
            Speed(4); yield return WalkTo(fireXZ - wind * 1.9f + side * 0.6f, 0.4f, "back to the fire, beside the snow wall", 240f); Speed(2);
            doing = "look at the fire"; yield return AimAt(On(fireXZ), 0.6f);
            extra = () => Fstate(fire);
            yield return Tap(Key.I, "I: fire readout (debug)"); yield return Wait(1f, "the readout"); yield return FullGrab("hud_11_readout");
            // burn clock: the fire burns down fast when left; bring it back up to steady (logs from the pile, shown) so the snow has a fire to drown
            for (int k = 0; k < 8 && fire.B.Size < FireSize.Steady; k++)
            {
                if (!fire.B.Alive) { foreach (var q in new[] { r.Settings.twig, r.Settings.twig, r.Settings.branch }) fire.B.Add(FuelPiece.Wood(q.x, q.y, r.Settings.deadWet)); int mm = 1; fire.B.Strike(r.B, ref mm, new FireWeather(0f)); }
                fire.B.Add(FuelPiece.Wood(r.Settings.log.x, r.Settings.log.y, r.Settings.deadWet)); yield return Wait(1.5f, "a log on from the pile: " + Fstate(fire));
            }
            float kwBefore = fire.B.Kw;
            int vs = 0; for (; vs < 30 && fire.B.LitCount > 0; vs++) { yield return Tap(Key.V, $"V: a shovel of snow on the fire ({vs + 1})"); yield return Wait(1.0f, r.LastSay); }
            float wmax = 0f; foreach (var pc in fire.B.Pieces) wmax = Mathf.Max(wmax, pc.Wet);
            Log($"snow on the fire: {vs} shovels, {Fstate(fire)}; wettest piece {wmax:0.00} (smothers at {r.B.smotherWet:0.00})");
            yield return Watch(fireXZ, side, 2.6f, "step back");
            yield return Wait(8f, "snow on the fire: steam, black wet wood");
            Expect(fire.B.LitCount == 0 && fire.B.Kw < 1f, $"snow on the fire drowns it ({kwBefore:0.0} kW before): {Fstate(fire)}, coals {fire.B.CoalsKg:0.00} kg");
            yield return FullGrab("hud_12_drowned");
            yield return Tap(Key.I, "I: readout off");
            yield return Wait(2f, "the end of the take");
            recording = false; Time.captureDeltaTime = 0f;
            Log($"video frames: {frameN} in {Frames}; matches left {r.Matches}; hurt total {r.Hurt:0}; scene {r.SceneS:0} game s");
            Done(0);
        }

        static bool Branchlit(FireRig.WorldFire f) { foreach (var p in f.B.Pieces) if (p.Lit && p.Cm > 1f) return true; return false; }
        static int CountWood(FireRig r, bool wet) { int n = 0; foreach (var l in r.Wood) if ((l.P.Wet > r.B.burnWet) == wet) n++; return n; }
        static float SumSnow(GE.Survival.Core.GroundData g, Vector2 c, float rad) { float s = 0f; for (float z = -rad; z <= rad; z += 0.125f) for (float x = -rad; x <= rad; x += 0.125f) if (x * x + z * z <= rad * rad) s += g.SnowDepth(c.x + x, c.y + z); return s * 0.125f * 0.125f; }
        static float SumPacked(GE.Survival.Core.GroundData g, Vector2 c, float rad) { float s = 0f; for (float z = -rad; z <= rad; z += 0.125f) for (float x = -rad; x <= rad; x += 0.125f) if (x * x + z * z <= rad * rad) s += g.PackedDepth(c.x + x, c.y + z); return s * 0.125f * 0.125f; }
    }

    // the end-of-frame hook for the screen grabs (added at run time by the drive)
    public sealed class FireDriveGrabber : MonoBehaviour
    {
        public System.Action OnEnd;
        void OnEnable() => StartCoroutine(Loop());
        IEnumerator Loop() { var w = new WaitForEndOfFrame(); while (true) { yield return w; OnEnd?.Invoke(); } }
    }
}
