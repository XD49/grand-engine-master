using System.Collections;
using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Dig2;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace GE.Survival.One.EditorTools
{
    // LEVEL-PACK proof: plays Survival_One with the REAL keys. Nothing calls the rigs: keyboard and mouse state events are queued
    // into the Input System every frame, so WalkerInput, OneRig and Dig2Rig read them as they read a player's hands (mouse deltas
    // turn the camera, the left button swings, 1/4/E pick tools and the stake). Every frame is grabbed (1280x720 JPG, fixed
    // 1/30 s steps) with captions of the keys held, for tools/anim/make_video.py. One unedited take; then close stills.
    //   -executeMethod GE.Survival.One.EditorTools.PlayDriveTools.LevelPack        Every line logged starts DRIVE.
    public static class PlayDriveTools
    {
        const string Frames = "Logs/drive_levelpack_frames/";
        const string Stills = "../reports/playtest/2026-12-11_levelpack/";
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static bool running; static int errors, fails; static string firstError = "";
        static double t0; static readonly List<string> results = new List<string>();
        static InputSettings oldSettings, editSettings;

        public static void LevelPack()
        {
            editSettings = InputSystem.settings; // the project's settings, taken in edit mode (a play-mode copy dies with Play)
            running = true; errors = 0; fails = 0; firstError = ""; results.Clear(); kb = null; mouse = null; keys.Clear(); lmb = false; look = Vector2.zero; recording = false;
            System.IO.Directory.CreateDirectory(Stills); System.IO.Directory.CreateDirectory(Frames);
            foreach (var f in System.IO.Directory.GetFiles(Frames)) System.IO.File.Delete(f);
            Application.logMessageReceived += OnLog;
            EditorSceneManager.OpenScene(OneSceneTools.ScenePath);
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
            foreach (var r in results) Debug.Log("DRIVE result " + r);
            bool ok = code == 0 && errors == 0 && fails == 0;
            Debug.Log($"DRIVE errors logged: {errors}, rule fails: {fails}" + (errors > 0 ? " (first: " + firstError + ")" : ""));
            Debug.Log(ok ? "DRIVE PASSED" : "DRIVE FAILED");
            if (Application.isBatchMode) EditorApplication.Exit(ok ? 0 : 1); else { EditorApplication.playModeStateChanged += HealInput; EditorApplication.isPlaying = false; }
        }
        static void Fail(string why) { Debug.Log("DRIVE FAILED: " + why); Done(1); }
        static void Log(string s) { results.Add(s); Debug.Log("DRIVE " + s); }
        static void Expect(bool ok, string what) { Log((ok ? "OK   " : "FAIL ") + what); if (!ok) fails++; }

        // the project has no Input Settings asset: its settings are an in-memory object that does not outlive Play. Back in edit
        // mode, give the Input System fresh default settings (else the next Play asserts "InputSettings has lost its native object").
        static void HealInput(PlayModeStateChange c)
        {
            if (c != PlayModeStateChange.EnteredEditMode) return; EditorApplication.playModeStateChanged -= HealInput;
            var cur = InputSystem.settings; if (cur && EditorUtility.IsPersistent(cur)) return;
            var fresh = ScriptableObject.CreateInstance<InputSettings>(); fresh.hideFlags = HideFlags.HideAndDontSave; InputSystem.settings = fresh;
            Debug.Log("input settings put back (fresh defaults)");
        }

        // the hands ride the player loop: Early at the start of Update (before every script's Update), Late after LateUpdate
        struct DriveEarly { } struct DriveLate { }
        static bool hooked;
        static void Hook(bool on)
        {
            var loop = UnityEngine.LowLevel.PlayerLoop.GetCurrentPlayerLoop();
            for (int k = 0; k < loop.subSystemList.Length; k++)
            {
                var sys = loop.subSystemList[k]; var list = new List<UnityEngine.LowLevel.PlayerLoopSystem>(sys.subSystemList);
                list.RemoveAll(x => x.type == typeof(DriveEarly) || x.type == typeof(DriveLate));
                if (on && sys.type == typeof(UnityEngine.PlayerLoop.Update)) list.Insert(0, new UnityEngine.LowLevel.PlayerLoopSystem { type = typeof(DriveEarly), updateDelegate = Early });
                if (on && sys.type == typeof(UnityEngine.PlayerLoop.PostLateUpdate)) list.Insert(0, new UnityEngine.LowLevel.PlayerLoopSystem { type = typeof(DriveLate), updateDelegate = () => { if (running && recording && Application.isPlaying) Grab(); } });
                sys.subSystemList = list.ToArray(); loop.subSystemList[k] = sys;
            }
            UnityEngine.LowLevel.PlayerLoop.SetPlayerLoop(loop); hooked = on;
        }
        static void Step()
        {
            if (!running) return;
            if (EditorApplication.timeSinceStartup - t0 > 1200) { Fail("timeout"); return; }
            if (EditorApplication.isPlaying && !hooked) Hook(true);
        }
        // first thing in the frame: the take decides this frame's hands, then they go into the Input System
        static void Early()
        {
            if (!running || !Application.isPlaying) return;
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

        static OneRig O => Object.FindAnyObjectByType<OneRig>();
        static IEnumerator Wait(int n) { for (int k = 0; k < n; k++) yield return null; }

        // ---------------- the hands ----------------
        static Keyboard kb; static Mouse mouse;
        static readonly HashSet<Key> keys = new HashSet<Key>(); static bool lmb; static Vector2 look; static string doing = "";
        static bool recording; static int frameN; static readonly List<string> captions = new List<string>(); static string lastCaption = "";
        static System.Func<string> extra;

        // one game frame: send the hands' state, let the frame run, grab it
        static IEnumerator Tick(int n = 1) { for (int k = 0; k < n; k++) yield return null; } // n frames (each grabbed while recording)
        static IEnumerator Tap(Key key, string what)
        {
            doing = what; keys.Add(key); yield return Tick(1);
            if (debugKeys-- > 0) Debug.Log($"DRIVE key {key}: pressed {kb[key].isPressed}, this frame {kb[key].wasPressedThisFrame}, current is ours {Keyboard.current == kb}, update mode {InputSystem.settings.updateMode}, frame {Time.frameCount}, devices {InputSystem.devices.Count}, kb enabled {kb.enabled}");
            yield return Tick(1); keys.Remove(key); yield return Tick(2);
        }
        static int debugKeys = 3;
        static string HeldText()
        {
            var parts = new List<string>(); if (lmb) parts.Add("LEFT BUTTON HELD");
            foreach (var k in keys) parts.Add(k.ToString().Replace("Digit", "").ToUpper() + " held");
            return parts.Count == 0 ? "" : "[" + string.Join(", ", parts) + "]  ";
        }

        // the mouse moves the camera until the crosshair sits on P (a hand, not a teleport: at most maxDeg a frame)
        static void LookToward(Vector3 p, float gain = 0.3f, float maxDeg = 6f)
        {
            var cam = O.Valley.Camera; var tr = cam.transform; var s = cam.Settings; if (s == null) return;
            var d = p - tr.position; var f = tr.forward;
            float yawErr = Vector3.SignedAngle(new Vector3(f.x, 0f, f.z), new Vector3(d.x, 0f, d.z), Vector3.up);
            float down(Vector3 v) => Mathf.Asin(Mathf.Clamp(-v.normalized.y, -1f, 1f)) * Mathf.Rad2Deg;
            float pitchErr = down(d) - down(f);
            float dy = Mathf.Clamp(yawErr * gain, -maxDeg, maxDeg), dp = Mathf.Clamp(pitchErr * gain, -maxDeg, maxDeg);
            look += new Vector2(dy / s.mouseSens, -dp / s.mouseSens);
        }
        static IEnumerator AimAt(Vector3 p, float seconds)
        {
            int n = Mathf.CeilToInt(seconds * 30f);
            for (int k = 0; k < n; k++) { LookToward(p); yield return Tick(); }
        }
        static float AimMiss(Vector3 p) { var d = O.Dig; return d.HasAim ? Vector2.Distance(new Vector2(d.AimPoint.x, d.AimPoint.z), new Vector2(p.x, p.z)) : 99f; }

        static void Grab()
        {
            var cam = O.Valley.Camera.Cam; const int Wd = 1280, Ht = 720;
            var rt = RenderTexture.GetTemporary(Wd, Ht, 24); var old = cam.targetTexture; cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
            var tex = new Texture2D(Wd, Ht, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, Wd, Ht), 0, 0);
            // the crosshair, as the game's HUD draws it at the screen centre
            var c = new Color(1f, 1f, 1f); for (int k = -9; k <= 9; k++) { if (Mathf.Abs(k) < 3) continue; tex.SetPixel(Wd / 2 + k, Ht / 2, c); tex.SetPixel(Wd / 2, Ht / 2 + k, c); tex.SetPixel(Wd / 2 + k, Ht / 2 + 1, c); tex.SetPixel(Wd / 2 + 1, Ht / 2 + k, c); }
            tex.Apply();
            RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt);
            System.IO.File.WriteAllBytes($"{Frames}f{frameN:00000}.jpg", tex.EncodeToJPG(88)); Object.DestroyImmediate(tex);
            string cap = HeldText() + doing + (extra != null && frameN % 6 == 0 ? "   " + extra() : (extra != null ? lastExtra : ""));
            if (extra != null && frameN % 6 == 0) lastExtra = "   " + extra();
            if (cap != lastCaption) { captions.Add(frameN + "\t" + cap); lastCaption = cap; }
            frameN++;
        }
        static string lastExtra = "";

        static void Shot(string name, Vector3 at, Vector3 lookAt)
        {
            var v = O.FixedValley; var cam = v.Camera.Cam;
            v.Camera.enabled = false; cam.transform.position = at; cam.transform.LookAt(lookAt);
            // LEVEL-PACK2: no ghost rings in the stills (aim ring, level disc, stake reach)
            var hidden = new List<GameObject>();
            foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None))
                if (r.gameObject.activeSelf && (r.name == "Aim ring" || r.name == "Level cut and fill" || r.name == "Stake reach")) { r.gameObject.SetActive(false); hidden.Add(r.gameObject); }
            const int Wd = 1280, Ht = 720;
            var rt = RenderTexture.GetTemporary(Wd, Ht, 24); var old = cam.targetTexture; cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
            var tex = new Texture2D(Wd, Ht, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, Wd, Ht), 0, 0); tex.Apply();
            RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt);
            System.IO.File.WriteAllBytes(Stills + name + ".png", tex.EncodeToPNG()); Object.DestroyImmediate(tex);
            foreach (var h in hidden) h.SetActive(true);
            v.Camera.enabled = true;
            Debug.Log($"DRIVE still {name}");
        }

        // ---------------- the ground ----------------
        static float Sum(GroundData g, Vector2 c, float r, System.Func<float, float, float> f)
        {
            float s = 0f; for (float z = -r; z <= r; z += 0.125f) for (float x = -r; x <= r; x += 0.125f) if (x * x + z * z <= r * r) s += f(c.x + x, c.y + z);
            return s * 0.125f * 0.125f;
        }
        static Vector2? FlatSnow(GroundData g, Vector2 from, float minSnow)
        {
            for (float r = 0f; r <= 70f; r += 1f) for (int k = 0; k < 36; k++)
            {
                float a = k * Mathf.PI * 2f / 36f; var c = from + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r; bool ok = true;
                for (float dz = -4f; dz <= 4f && ok; dz += 1f) for (float dx = -4f; dx <= 4f && ok; dx += 1f)
                    if (!g.Contains(c.x + dx, c.y + dz) || g.Kind(c.x + dx, c.y + dz) == GroundKind.Rock || g.Slope(c.x + dx, c.y + dz) > 10f || g.LooseDepth(c.x + dx, c.y + dz) < minSnow) ok = false;
                if (ok) return c;
                if (r == 0f) break;
            }
            return null;
        }
        static Vector3 On(GroundData g, Vector2 p) => new Vector3(p.x, g.SurfaceHeight(p.x, p.y), p.y);

        // ---------------- the take ----------------
        static IEnumerator Run()
        {
            float give = Time.realtimeSinceStartup + 90f; while ((!O || !O.Ready) && Time.realtimeSinceStartup < give) yield return null;
            var o = O; if (!o || !o.Ready) { Fail("Survival_One not ready"); yield break; }
            var dig = o.Dig; var v = o.FixedValley; var g = dig.Fine.Data;
            // the hands: a keyboard and a mouse the game reads as its own (batch mode has none), input always to the game
            kb = Keyboard.current ?? InputSystem.AddDevice<Keyboard>(); mouse = Mouse.current ?? InputSystem.AddDevice<Mouse>();
            InputSystem.EnableDevice(kb); InputSystem.EnableDevice(mouse); kb.MakeCurrent(); mouse.MakeCurrent();
            oldSettings = editSettings ? editSettings : InputSystem.settings; var mine = Object.Instantiate(oldSettings);
            mine.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            mine.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            mine.updateMode = InputSettings.UpdateMode.ProcessEventsManually; // the hands run the update at the start of each frame
            InputSystem.settings = mine;
            o.InputOn = true; v.Input.enabled = true; dig.UseInput = true; dig.HasAimOverride = false;
            o.Snow.SetWeatherNow(GE.Survival.Snow.WeatherKind.Calm); // the take is about the ground: no falling snow over it

            // the stand: a flat snowy spot near the start (the one move that is not a key: placed before the take begins)
            var start = new Vector2(v.Player.transform.position.x, v.Player.transform.position.z);
            var S = FlatSnow(g, start, 0.25f) ?? FlatSnow(g, start, 0.15f); if (!S.HasValue) { Fail("no flat snowy spot near the start"); yield break; }
            var stand = S.Value; o.Move.Place(On(g, stand), 0f);
            yield return Wait(30);
            Log($"stand ({stand.x:0.0}, {stand.y:0.0}), loose {g.LooseDepth(stand.x, stand.y):0.00} m, packed {g.PackedDepth(stand.x, stand.y):0.00} m, tool {dig.Tool}");

            recording = true; frameN = 0; captions.Clear(); lastCaption = ""; Time.captureDeltaTime = 1f / 30f;
            doing = "left click: take the mouse"; lmb = true; yield return Tick(2); lmb = false; yield return Tick(10);
            Log($"cursor after the click: {Cursor.lockState}");
            if (Cursor.lockState != CursorLockMode.Locked) { GE.Survival.Core.CursorGate.Driven = true; Log("batch mode has no window to lock the cursor in: the click counts as taking the mouse (CursorGate.Driven)"); }
            yield return Tap(Key.Digit1, "1: shovel");
            if (dig.Tool != Dig2Tool.Shovel) { Fail($"key 1 did not pick the shovel (tool {dig.Tool}): the queued keys do not reach the game"); yield break; }
            yield return Tick(15);

            // three rounds: aim at fresh snow ahead, press (one scoop), hold (the load grows on the blade), turn right to the pile
            // while holding (the crosshair passes over the pile), release (throw onto it)
            var fwd = Vector2.up; var right = Vector2.right;
            var pile = stand + right * 2.3f + fwd * 0.4f;
            float pileVol0 = Sum(g, pile, 1.0f, g.SnowDepth), pilePeak0 = g.SnowDepth(pile.x, pile.y);
            extra = () => $"blade {dig.Load:0.000}/{dig.BladeCapacity:0.000} m3    pile {Sum(g, pile, 1.0f, g.SnowDepth) - pileVol0:+0.000;-0.000} m3";
            var pileVols = new List<float> { pileVol0 }; bool pileDug = false; int swingsBad = 0; var massRounds = new List<(float load, float net)>();
            for (int r = 0; r < 3; r++)
            {
                var scoop = stand + fwd * 1.9f + right * (-0.9f + 0.6f * r);
                doing = "aim at the snow"; yield return AimAt(On(g, scoop), 0.9f);
                float miss = AimMiss(On(g, scoop));
                int sw0 = dig.Swings; float lv0 = Sum(g, pile, 1.0f, g.SnowDepth);
                float wide0 = Sum(g, stand, 7f, g.SnowDepth), spot0 = g.SnowDepth(scoop.x, scoop.y), spotLoose0 = g.LooseDepth(scoop.x, scoop.y);
                doing = "press and hold: one scoop, then the load grows on the blade"; lmb = true;
                for (int k = 0; k < 30; k++) { LookToward(On(g, scoop)); yield return Tick(); }
                float grown = dig.Load;
                doing = "still holding: carry it, turn to the pile";
                float lowest = float.MaxValue;
                for (int k = 0; k < 27; k++) { LookToward(On(g, pile), 0.22f, 5f); yield return Tick(); lowest = Mathf.Min(lowest, Sum(g, pile, 1.0f, g.SnowDepth)); }
                float missPile = AimMiss(On(g, pile)); float carried = dig.Load; float wideHeld = Sum(g, stand, 7f, g.SnowDepth);
                var landAt = dig.ThrowTarget(); float land0 = Sum(g, landAt, 2.5f, g.SnowDepth);
                doing = "release: throw onto the pile"; lmb = false;
                for (int k = 0; k < 20; k++) { LookToward(On(g, pile)); yield return Tick(); }
                float after = Sum(g, pile, 1.0f, g.SnowDepth); pileVols.Add(after);
                float wide1 = Sum(g, stand, 7f, g.SnowDepth), land1 = Sum(g, landAt, 2.5f, g.SnowDepth);
                Log($"round {r + 1} mass: snow at the press spot {spot0:0.000} m ({spotLoose0:0.000} loose); within 7 m: {wide0:0.000} -> {wideHeld:0.000} while held (taken {wide0 - wideHeld:0.000}, blade {carried:0.000}) -> {wide1:0.000} after the throw (net {wide1 - wide0:+0.000;-0.000}); landed {Vector2.Distance(landAt, pile):0.00} m from the pile centre, gain within 2.5 m of the landing {land1 - land0:0.000} vs within 1 m of the pile centre {after - lv0:0.000}");
                massRounds.Add((carried, wide1 - wide0));
                if (lowest < lv0 - 0.005f) pileDug = true; // drift and settling move a few litres; a scoop takes hundreds
                if (dig.Swings - sw0 != 1) swingsBad++;
                Log($"round {r + 1}: aim miss {miss:0.00} m at the press, {dig.Swings - sw0} swing, load {grown:0.000} after the hold, {carried:0.000} carried to the pile (aim miss {missPile:0.00} m); pile volume {lv0:0.000} -> lowest while held {lowest:0.000} -> {after:0.000} m3");
                doing = "turn back"; yield return AimAt(On(g, stand + fwd * 2f), 0.6f);
            }
            extra = null; lastExtra = "";
            bool massKept = massRounds.TrueForAll(m => Mathf.Abs(m.net) < 0.02f + 0.02f * m.load);
            Expect(massKept, $"thrown snow is all kept: the snow within 7 m is the same after each scoop-carry-throw (net {string.Join(", ", massRounds.ConvertAll(m => m.net.ToString("+0.000;-0.000")))} m3)");
            bool growing = true; for (int k = 1; k < pileVols.Count; k++) if (pileVols[k] <= pileVols[k - 1] + 0.005f) growing = false;
            Expect(growing && !pileDug && swingsBad == 0, $"three scoop-carry-throws: one swing a press ({swingsBad} rounds with more), the pile only grows ({string.Join(" -> ", pileVols.ConvertAll(x => x.ToString("0.000")))} m3), never dug while the crosshair crossed it ({!pileDug})");

            // levelling: 4 = level, E = stake at the crosshair, hold the button and sweep the patch
            var patch = stand + fwd * 2.0f + right * -1.7f;
            float loose0 = Sum(g, patch, 0.9f, g.LooseDepth), packed0 = Sum(g, patch, 0.9f, g.PackedDepth);
            var feet = new Vector2(v.Player.transform.position.x, v.Player.transform.position.z);
            System.Func<float, float, float> awayFromFeet = (x, z) => (new Vector2(x, z) - feet).sqrMagnitude < 1.5f * 1.5f ? 0f : g.SnowDepth(x, z); // his own footprints pack the snow he stands on
            float ring0 = Sum(g, patch, 3.5f, awayFromFeet) - Sum(g, patch, 2.2f, awayFromFeet);
            var ctrl = stand + new Vector2(-9f, -7f); float ctrl0 = Sum(g, ctrl, 3.5f, g.SnowDepth) - Sum(g, ctrl, 2.2f, g.SnowDepth); // the same ring where nobody works: drift and settling
            yield return Tap(Key.Digit4, "4: level");
            doing = "aim at the patch"; yield return AimAt(On(g, patch), 0.8f);
            yield return Tap(Key.E, "E: stake in (level to its height)");
            extra = () => $"packed under the patch {Sum(g, patch, 0.9f, g.PackedDepth):0.00} m3, loose {Sum(g, patch, 0.9f, g.LooseDepth):0.00} m3";
            doing = "hold and sweep the patch: level packs the snow in place"; lmb = true;
            for (int k = 0; k < 150; k++)
            {
                float t = k / 150f; var sw = patch + new Vector2(Mathf.Sin(t * Mathf.PI * 4f) * 0.5f, (t - 0.5f) * 0.8f);
                LookToward(On(g, sw), 0.35f, 6f); yield return Tick();
                if (k % 25 == 0) Log($"level frame {k}: tool {dig.Tool}, hold {dig.Hold}, swings {dig.Swings}, strikes {dig.Strikes}, aim {dig.HasAim}/{dig.AimInReach} miss {AimMiss(On(g, sw)):0.00}, stake {dig.Stake.Planted}, status '{dig.Status}', kind {g.Kind(sw.x, sw.y)}");
            }
            lmb = false; doing = "let go"; yield return Tick(20);
            extra = null; lastExtra = "";
            float loose1 = Sum(g, patch, 0.9f, g.LooseDepth), packed1 = Sum(g, patch, 0.9f, g.PackedDepth);
            float ring1 = Sum(g, patch, 3.5f, awayFromFeet) - Sum(g, patch, 2.2f, awayFromFeet);
            float ctrl1 = Sum(g, ctrl, 3.5f, g.SnowDepth) - Sum(g, ctrl, 2.2f, g.SnowDepth);
            Expect(packed1 > packed0 + 0.02f && loose1 < loose0 && Mathf.Abs(ring1 - ring0) < 0.04f,
                $"level: packed under the patch {packed0:0.000} -> {packed1:0.000} m3, loose {loose0:0.000} -> {loose1:0.000} m3; snow in the ring 2.2-3.5 m around it (away from his feet) {ring0:0.000} -> {ring1:0.000} m3 (nothing thrown nearby; the same ring where nobody works {ctrl0:0.000} -> {ctrl1:0.000} m3; the old rule threw all {loose0:0.000} m3 of loose snow into it)");

            // look at the work: walk back a little and look at the patch and the pile
            doing = "S: step back, look at the patch and the pile"; keys.Add(Key.S);
            for (int k = 0; k < 30; k++) { LookToward(On(g, (patch + pile) * 0.5f), 0.2f, 4f); yield return Tick(); }
            keys.Remove(Key.S); doing = "the levelled patch (left) and the pile (right)";
            for (int k = 0; k < 60; k++) { LookToward(On(g, (patch + pile) * 0.5f), 0.2f, 4f); yield return Tick(); }

            // a hole with the pick, for the edge still
            var hole = stand + fwd * 2.0f + right * 0.3f;
            yield return Tap(Key.Digit2, "2: pick");
            doing = "aim at the snow"; yield return AimAt(On(g, hole), 0.8f);
            doing = "hold: the pick digs"; lmb = true;
            int st0 = dig.Strikes; for (int k = 0; k < 120 && dig.Strikes - st0 < 3; k++) { LookToward(On(g, hole)); yield return Tick(); }
            lmb = false; doing = "let go"; yield return Tick(30);
            recording = false; Time.captureDeltaTime = 0f;
            System.IO.File.WriteAllLines(Frames + "captions.txt", captions);
            Log($"video frames: {frameN} ({frameN / 30f:0.0} s) in {Frames}");

            // close stills (a placed camera, not part of the take)
            var pp = On(g, pile); var pa = On(g, patch); var ho = On(g, hole); var sc = On(g, stand + fwd * 1.9f);
            Shot("01_hole_edge", ho + new Vector3(-1.3f, 1.1f, -1.3f), ho);
            Shot("02_level_patch_edge", pa + new Vector3(-1.6f, 1.0f, -1.8f), pa + new Vector3(0.4f, 0f, 0.4f));
            Shot("03_pile", pp + new Vector3(-1.5f, 1.0f, -1.9f), pp);
            Shot("04_loose_beside_packed", pa + new Vector3(0f, 2.4f, -2.6f), pa + new Vector3(0f, 0f, 0.3f));
            Shot("05_scoops", sc + new Vector3(-1.4f, 1.2f, -1.5f), sc);
            Shot("06_overview", On(g, stand) + new Vector3(-3.5f, 3.5f, -4f), On(g, stand + fwd * 1.5f));
            // LEVEL-PACK2: the packed patch at 5 m and from far (scoured crust out there must not read as water), calm then clear
            var eye5 = pa + new Vector3(-3.5f, 1.7f, -3.5f); var eyeFar = pa + new Vector3(-6f, 3f, -12f);
            Shot("08_packed_5m_calm", eye5, pa); Shot("09_packed_far_calm", eyeFar, pa + new Vector3(4f, 0f, 20f));
            o.Snow.SetWeatherNow(GE.Survival.Snow.WeatherKind.Clear); yield return Tick(20);
            Shot("10_packed_5m_clear", eye5, pa); Shot("11_packed_far_clear", eyeFar, pa + new Vector3(4f, 0f, 20f));
            o.Snow.SetWeatherNow(GE.Survival.Snow.WeatherKind.Calm); yield return Tick(5);
            {   // debug: where the drawing thinks the top is packed (red), then back
                var mats = new HashSet<Material>(); foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None)) if (r.sharedMaterial && r.sharedMaterial.HasProperty("_PackedTint")) mats.Add(r.sharedMaterial);
                var keep = new Dictionary<Material, Color>(); foreach (var m in mats) { keep[m] = m.GetColor("_PackedTint"); m.SetColor("_PackedTint", new Color(1f, 0f, 0f)); }
                Shot("07_debug_packed_top_red", On(g, stand) + new Vector3(-3.5f, 3.5f, -4f), On(g, stand + fwd * 1.5f));
                foreach (var kv in keep) kv.Key.SetColor("_PackedTint", kv.Value);
                int pk = 0, n = 0; for (float z = -1f; z <= 1f; z += 0.5f) for (float x = -1f; x <= 1f; x += 0.5f) { g.Nearest(patch.x + x, patch.y + z, out int ii, out int jj); n++; if (GroundChunks.PackedTopAt(g, ii, jj) > 0.5f) pk++; }
                int pk2 = 0; for (float z = -1f; z <= 1f; z += 0.5f) for (float x = -1f; x <= 1f; x += 0.5f) { g.Nearest(ctrl.x + x, ctrl.y + z, out int ii, out int jj); if (GroundChunks.PackedTopAt(g, ii, jj) > 0.5f) pk2++; }
                Log($"packed on top: {pk}/{n} points on the patch, {pk2}/{n} at the untouched control spot; {mats.Count} ground materials");
            }
            Log($"edge samples at the patch rim: loose {g.LooseDepth(patch.x + 1.4f, patch.y):0.00} m outside vs {g.LooseDepth(patch.x, patch.y):0.00} m inside, packed {g.PackedDepth(patch.x + 1.4f, patch.y):0.00} vs {g.PackedDepth(patch.x, patch.y):0.00} m");
            Done(0);
        }
    }
}
