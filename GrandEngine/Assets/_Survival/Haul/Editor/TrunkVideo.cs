using System.Collections;
using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.One;
using GE.Survival.One.EditorTools;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace GE.Survival.Haul.EditorTools
{
    // TRUNK-1 video for the director: Survival_One with the REAL keys (W walks, the mouse turns, 9 lays the debug trunk in the
    // hands). A slope near the start: drag it UP, ACROSS, then DOWN (and stop, to show it coming on by itself). Every frame
    // grabbed (1280x720, fixed 1/30 s) with captions of the trunk's state, for tools/anim/make_video.py; then stills of the groove.
    //   TrunkVideo.Run()   Frames: Logs/trunk_frames/   Stills: ../reports/playtest/2026-12-11_trunk/ (not committed). Lines start TRUNKV.
    public static class TrunkVideo
    {
        public const string Frames = "Logs/trunk_frames/";
        public const string Stills = "../reports/playtest/2026-12-11_trunk/";
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static bool running, hooked; static double t0;
        static readonly List<string> results = new List<string>(); static InputSettings oldSettings, editSettings; static int errors;

        public static void Run()
        {
            if (EditorApplication.isPlaying) { Debug.LogError("TRUNKV: stop Play first"); return; }
            editSettings = InputSystem.settings; // the project's settings, taken in edit mode (a play-mode copy dies with Play)
            running = true; results.Clear(); keys.Clear(); look = Vector2.zero; recording = false; errors = 0;
            System.IO.Directory.CreateDirectory(Stills); System.IO.Directory.CreateDirectory(Frames);
            foreach (var f in System.IO.Directory.GetFiles(Frames)) System.IO.File.Delete(f);
            Application.logMessageReceived += OnLog;
            EditorSceneManager.OpenScene(OneSceneTools.ScenePath);
            jobs.Clear(); jobs.Push(Take()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step; EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static void OnLog(string msg, string stack, LogType type) { if (type == LogType.Error || type == LogType.Exception) { errors++; if (errors < 4) results.Add("error: " + msg); } }
        static void Done(string why)
        {
            running = false; EditorApplication.update -= Step; Application.logMessageReceived -= OnLog;
            if (oldSettings) InputSystem.settings = oldSettings; CursorGate.Driven = false; if (hooked) Hook(false);
            Time.captureDeltaTime = 0f; recording = false;
            foreach (var r in results) Debug.Log("TRUNKV result " + r);
            Debug.Log($"TRUNKV done ({why}), errors {errors}, frames {frameN}");
            EditorApplication.playModeStateChanged += HealInput;
            EditorApplication.isPlaying = false;
        }
        static void Log(string s) { results.Add(s); Debug.Log("TRUNKV " + s); }
        // the project has no Input Settings asset: its settings are an in-memory object that does not outlive Play. Back in edit
        // mode, give the Input System fresh default settings (else the next Play asserts "InputSettings has lost its native object").
        static void HealInput(PlayModeStateChange c)
        {
            if (c != PlayModeStateChange.EnteredEditMode) return; EditorApplication.playModeStateChanged -= HealInput;
            var cur = InputSystem.settings; if (cur && EditorUtility.IsPersistent(cur)) return;
            var fresh = ScriptableObject.CreateInstance<InputSettings>(); fresh.hideFlags = HideFlags.HideAndDontSave; InputSystem.settings = fresh;
            Debug.Log("TRUNKV input settings put back (fresh defaults)");
        }

        struct TvEarly { } struct TvLate { }
        static void Hook(bool on)
        {
            var loop = UnityEngine.LowLevel.PlayerLoop.GetCurrentPlayerLoop();
            for (int k = 0; k < loop.subSystemList.Length; k++)
            {
                var sys = loop.subSystemList[k]; var list = new List<UnityEngine.LowLevel.PlayerLoopSystem>(sys.subSystemList);
                list.RemoveAll(x => x.type == typeof(TvEarly) || x.type == typeof(TvLate));
                if (on && sys.type == typeof(UnityEngine.PlayerLoop.Update)) list.Insert(0, new UnityEngine.LowLevel.PlayerLoopSystem { type = typeof(TvEarly), updateDelegate = Early });
                if (on && sys.type == typeof(UnityEngine.PlayerLoop.PostLateUpdate)) list.Insert(0, new UnityEngine.LowLevel.PlayerLoopSystem { type = typeof(TvLate), updateDelegate = () => { if (running && recording && Application.isPlaying) Grab(); } });
                sys.subSystemList = list.ToArray(); loop.subSystemList[k] = sys;
            }
            UnityEngine.LowLevel.PlayerLoop.SetPlayerLoop(loop); hooked = on;
        }
        static void Step()
        {
            if (!running) return;
            if (EditorApplication.timeSinceStartup - t0 > 1500) { Done("timeout"); return; }
            if (EditorApplication.isPlaying && !hooked) Hook(true);
        }
        static void Early()
        {
            if (!running || !Application.isPlaying) return;
            try { while (jobs.Count > 0) { var top = jobs.Peek(); if (top.MoveNext()) { if (top.Current is IEnumerator inner) { jobs.Push(inner); continue; } break; } jobs.Pop(); } if (jobs.Count == 0) { Done("done"); return; } }
            catch (System.Exception e) { Log("exception: " + e); Done("exception"); return; }
            if (kb == null || mouse == null) return;
            if (!kb.enabled) InputSystem.EnableDevice(kb); if (!mouse.enabled) InputSystem.EnableDevice(mouse);
            var ks = new KeyboardState(); foreach (var key in keys) ks.Set(key, true);
            InputSystem.QueueStateEvent(kb, ks); InputSystem.QueueStateEvent(mouse, new MouseState { delta = look }); look = Vector2.zero;
            InputSystem.Update();
        }

        static OneRig O => Object.FindAnyObjectByType<OneRig>();
        static TrunkRig R => Object.FindAnyObjectByType<TrunkRig>();
        static Keyboard kb; static Mouse mouse; static readonly HashSet<Key> keys = new HashSet<Key>(); static Vector2 look;
        static Vector3 sideWas = Vector3.right, camAt;
        static bool hadTrunk; static Vector3 lastHead, lastBody; static float winT, winB, avgTrunk, avgBody, worstOver, worstBody;
        static bool recording; static int frameN; static readonly List<string> captions = new List<string>(); static string lastCap = "", leg = "";
        static IEnumerator Tick(int n = 1) { for (int k = 0; k < n; k++) yield return null; }
        static IEnumerator Tap(Key key) { keys.Add(key); yield return Tick(2); keys.Remove(key); yield return Tick(2); }

        static void LookToward(Vector3 p, float gain = 0.25f, float maxDeg = 4f)
        {
            var cam = O.Valley.Camera; var tr = cam.transform; var s = cam.Settings; if (s == null) return;
            var d = p - tr.position; var f = tr.forward;
            float yawErr = Vector3.SignedAngle(new Vector3(f.x, 0f, f.z), new Vector3(d.x, 0f, d.z), Vector3.up);
            look += new Vector2(Mathf.Clamp(yawErr * gain, -maxDeg, maxDeg) / s.mouseSens, 0f);
        }
        static string Cap()
        {
            // two short lines that fit a 1280 frame at the video's font: what is happening, then the numbers
            var r = R; if (!r || !r.Has) return leg + "\nno trunk yet";
            var t = r.Last;
            return $"{leg}:  {t.Word.ToUpper()}\npull {t.PullN:0} N   lift {t.LoadKg:0} kg   slope {t.AlongDeg:+0;-0}\u00b0   trunk {avgTrunk:0.0} / you {avgBody:0.0} m/s";
        }
        static void Grab()
        {
            var cam = O.Valley.Camera.Cam; const int Wd = 1280, Ht = 720;
            // a side camera on the body and the trunk (the game camera looks ahead; the trunk trails behind): render only, the
            // game camera's own place is put back after the grab
            var ct = cam.transform; var keepP = ct.position; var keepR = ct.rotation; var rg0 = R; var bp0 = O.Valley.Player.transform.position;
            if (rg0 && rg0.Has)
            {
                var mid = (bp0 + rg0.T.Centre) * 0.5f; var along = rg0.T.Head - rg0.T.Tail; along.y = 0f; along = along.sqrMagnitude > 1e-4f ? along.normalized : Vector3.forward;
                var side = Vector3.Cross(Vector3.up, along); if (Vector3.Dot(side, sideWas) < 0f) side = -side; sideWas = Vector3.Lerp(sideWas, side, 0.05f).normalized;
                var want = mid + sideWas * 7.5f + Vector3.up * 3.5f; camAt = camAt == Vector3.zero ? want : Vector3.Lerp(camAt, want, 0.08f);
                ct.position = camAt; ct.LookAt(mid + Vector3.up * 0.3f);
            }
            var rt = RenderTexture.GetTemporary(Wd, Ht, 24); var old = cam.targetTexture; cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
            var tex = new Texture2D(Wd, Ht, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, Wd, Ht), 0, 0); tex.Apply();
            RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt); ct.SetPositionAndRotation(keepP, keepR);
            System.IO.File.WriteAllBytes($"{Frames}f{frameN:00000}.jpg", tex.EncodeToJPG(85)); Object.DestroyImmediate(tex);
            var rg = R; var bp = O.Valley.Player.transform.position;
            if (rg && rg.Has) { var hp = rg.T.Head; if (frameN > 0 && hadTrunk) { winT += Vector2.Distance(new Vector2(hp.x, hp.z), new Vector2(lastHead.x, lastHead.z)); winB += Vector2.Distance(new Vector2(bp.x, bp.z), new Vector2(lastBody.x, lastBody.z)); } lastHead = hp; }
            lastBody = bp; hadTrunk = rg && rg.Has;
            if (frameN % 12 == 0)
            {
                avgTrunk = winT / 0.4f; avgBody = winB / 0.4f; worstOver = Mathf.Max(worstOver, avgTrunk - avgBody); if (rg && rg.Has) worstBody = Mathf.Max(worstBody, avgBody); winT = winB = 0f;
                if (rg && rg.Has && avgTrunk > avgBody + 0.25f) Log($"frame {frameN}: trunk {avgTrunk:0.00} m/s, body {avgBody:0.00} m/s, state {rg.Last.Word}, slope {rg.Last.AlongDeg:0}");
            }
            if (frameN % 12 == 0) { string c = Cap(); if (c != lastCap) { captions.Add(frameN + "\t" + c.Replace("\n", "\\n")); lastCap = c; } } // one caption per line in the file: make_video.py turns \n back into a line break
            frameN++;
        }
        static void Shot(string name, Vector3 at, Vector3 lookAt)
        {
            var v = O.Valley; var cam = v.Camera.Cam; v.Camera.enabled = false; cam.transform.position = at; cam.transform.LookAt(lookAt);
            const int Wd = 1280, Ht = 720;
            var rt = RenderTexture.GetTemporary(Wd, Ht, 24); var old = cam.targetTexture; cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
            var tex = new Texture2D(Wd, Ht, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, Wd, Ht), 0, 0); tex.Apply();
            RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt);
            System.IO.File.WriteAllBytes(Stills + name + ".png", tex.EncodeToPNG()); Object.DestroyImmediate(tex); v.Camera.enabled = true;
        }
        static Vector3 On(GroundData g, Vector2 p) => new Vector3(p.x, g.SurfaceHeight(p.x, p.y), p.y);
        static Vector2 P(Transform t) => new Vector2(t.position.x, t.position.z);

        // a slope near the start: about `deg` over 16 m up its fall line, snow on it
        static bool FindSlope(GroundData g, Vector2 from, float deg, out Vector2 foot, out Vector2 up)
        {
            foot = up = default; float best = 99f;
            for (float x = -70f; x <= 70f; x += 3f) for (float z = -70f; z <= 70f; z += 3f)
            {
                var c = from + new Vector2(x, z); if (!g.Contains(c.x - 12f, c.y - 12f) || !g.Contains(c.x + 12f, c.y + 12f)) continue;
                var gr = new Vector2(g.SurfaceHeight(c.x + 4f, c.y) - g.SurfaceHeight(c.x - 4f, c.y), g.SurfaceHeight(c.x, c.y + 4f) - g.SurfaceHeight(c.x, c.y - 4f)) / 8f;
                if (gr.magnitude < 0.05f) continue; var u = gr.normalized;
                var a = c - u * 8f; var b = c + u * 8f;
                float rise = (g.SurfaceHeight(b.x, b.y) - g.SurfaceHeight(a.x, a.y)) / 16f, d = Mathf.Atan(rise) * Mathf.Rad2Deg;
                float lo = Mathf.Atan((g.SurfaceHeight(c.x, c.y) - g.SurfaceHeight(a.x, a.y)) / 8f) * Mathf.Rad2Deg, hi = Mathf.Atan((g.SurfaceHeight(b.x, b.y) - g.SurfaceHeight(c.x, c.y)) / 8f) * Mathf.Rad2Deg;
                if (Mathf.Abs(lo - hi) > 5f || g.Kind(c.x, c.y) == GroundKind.Rock || g.SnowDepth(c.x, c.y) < 0.1f) continue;
                float score = Mathf.Abs(d - deg) + 0.02f * c.magnitude * 0f + 0.01f * (c - from).magnitude;
                if (score < best) { best = score; foot = a; up = u; }
            }
            return best < 4f;
        }

        static IEnumerator Walk(Vector2 dir, float metres, float maxS, string what)
        {
            leg = what; var b = O.Valley.Player.transform; var start = P(b); var aimFar = start + dir * 200f;
            int n = Mathf.CeilToInt(maxS * 30f); keys.Add(Key.W); int stuck = 0;
            for (int k = 0; k < n; k++)
            {
                LookToward(new Vector3(aimFar.x, b.position.y, aimFar.y)); yield return Tick();
                if (Vector2.Distance(P(b), start) >= metres) break;
                var r = R; if (r && r.Has && r.Last.State == TrunkState.Stuck) { if (++stuck > 60) { Log($"{what}: stuck for 2 s"); break; } } else stuck = 0;
            }
            keys.Remove(Key.W); Log($"{what}: walked {Vector2.Distance(P(b), start):0.0} m, trunk {(R && R.Has ? R.Last.Word : "-")}");
        }
        static IEnumerator Turn(Vector2 dir, float secs)
        {
            var b = O.Valley.Player.transform; int n = Mathf.CeilToInt(secs * 30f);
            for (int k = 0; k < n; k++) { var far = P(b) + dir * 200f; LookToward(new Vector3(far.x, b.position.y, far.y), 0.2f, 5f); yield return Tick(); }
        }
        static IEnumerator Watch(float secs, string what) { leg = what; yield return Tick(Mathf.CeilToInt(secs * 30f)); }

        static IEnumerator Take()
        {
            float give = Time.realtimeSinceStartup + 120f; while ((!O || !O.Ready || !R) && Time.realtimeSinceStartup < give) yield return null;
            var o = O; var rig = R; if (!o || !o.Ready || !rig) { Log("Survival_One or the trunk rig not ready"); yield break; }
            var v = o.Valley; var g = o.Snow.Field.Data;
            kb = Keyboard.current ?? InputSystem.AddDevice<Keyboard>(); mouse = Mouse.current ?? InputSystem.AddDevice<Mouse>();
            InputSystem.EnableDevice(kb); InputSystem.EnableDevice(mouse); kb.MakeCurrent(); mouse.MakeCurrent();
            oldSettings = editSettings ? editSettings : InputSystem.settings; var mine = Object.Instantiate(oldSettings);
            mine.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            mine.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            mine.updateMode = InputSettings.UpdateMode.ProcessEventsManually; InputSystem.settings = mine;
            o.InputOn = true; v.Input.enabled = true; CursorGate.Driven = true;
            o.Snow.SetWeatherNow(GE.Survival.Snow.WeatherKind.Calm);

            var start = P(v.Player.transform);
            if (!FindSlope(g, start, 9f, out var foot, out var up)) { Log("no slope near the start"); yield break; }
            var across = new Vector2(up.y, -up.x);
            float yaw = Mathf.Atan2(up.x, up.y) * Mathf.Rad2Deg; o.Move.Place(On(g, foot), yaw);
            yield return Tick(40);
            float upDeg = Mathf.Atan((g.SurfaceHeight(foot.x + up.x * 16f, foot.y + up.y * 16f) - g.SurfaceHeight(foot.x, foot.y)) / 16f) * Mathf.Rad2Deg;
            Log($"slope at ({foot.x:0.0}, {foot.y:0.0}) up ({up.x:0.00}, {up.y:0.00}): {upDeg:0.0} deg over 16 m, loose {g.LooseDepth(foot.x, foot.y):0.00} m, packed {g.SnowDepth(foot.x, foot.y) - g.LooseDepth(foot.x, foot.y):0.00} m");

            camAt = Vector3.zero; worstOver = 0f; worstBody = 0f; recording = true; frameN = 0; captions.Clear(); lastCap = ""; Time.captureDeltaTime = 1f / 30f;
            yield return Watch(1f, "a felled trunk in the hands (debug key 9)");
            // face up the slope first (a step), so the trunk is laid behind, downhill: you pick up the end and walk away from it
            yield return Turn(up, 0.5f); yield return Walk(up, 0.3f, 1f, "a felled trunk in the hands (debug key 9)");
            var upRot = Quaternion.LookRotation(new Vector3(up.x, 0f, up.y)); O.Valley.Player.transform.rotation = upRot; // facing up: the trunk is laid downhill, behind
            // Dig2's mantle climbs whenever a walk is slow toward a rise (a trunk pulled uphill always is) and moves the body on its
            // own line: off for this take (no digging in it), so the take shows the trunk's rules; the bug is reported, not hidden
            MonoBehaviour dig = null; foreach (var mb in Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None)) if (mb.GetType().Name == "Dig2Rig") dig = mb; // by name: no assembly link to Dig2
            bool digWas = dig && dig.enabled; if (dig) dig.enabled = false;
            rig.Length = 5f; rig.Radius = 0.14f; yield return Tap(Key.Digit9);
            Log($"trunk: {rig.T.Length:0.0} m, {rig.T.Kg:0} kg");
            yield return Watch(1.5f, $"a {rig.T.Length:0} m trunk, {rig.T.Kg:0} kg");
            yield return Walk(up, 14f, 30f, "UP the slope");
            if (rig.Last.State == TrunkState.Stuck)
            {
                yield return Watch(2f, "too heavy up here: shorter (debug: a 3 m trunk)");
                keys.Add(Key.LeftShift); yield return Tap(Key.Digit9); keys.Remove(Key.LeftShift);
                rig.Length = 3f; yield return Tap(Key.Digit9); Log($"trunk now {rig.T.Length:0.0} m, {rig.T.Kg:0} kg");
                yield return Walk(up, 10f, 30f, "UP the slope, 3 m trunk");
            }
            yield return Turn(across, 1.5f);
            yield return Walk(across, 10f, 25f, "ACROSS the slope");
            yield return Turn(-up, 2f);
            yield return Walk(-up, 12f, 25f, "DOWN the slope (it comes after you)");
            yield return Watch(4f, "stop: does it come on by itself?");
            Log($"worst 0.4 s window: the trunk ran {worstOver:0.00} m/s faster than the body; fastest body window {worstBody:0.00} m/s");
            if (dig) dig.enabled = digWas;
            var t = rig.T; Log($"after: trunk {rig.Last.Word}, lost grips {rig.LostGrips}, groove pushed {rig.Snow.Pushed:0.00} m3, pressed {rig.Snow.Pressed:0.00} m3, shelter cells {rig.Snow.ShelterCells}");
            recording = false; Time.captureDeltaTime = 0f;
            System.IO.File.WriteAllLines(Frames + "captions.txt", captions);

            // stills: the groove up the slope from above and from the side
            var c = (foot + up * 8f); var top = On(g, c);
            Shot("trunk_groove_above", top + new Vector3(0f, 14f, 0f) - new Vector3(up.x, 0f, up.y) * 6f, top);
            Shot("trunk_groove_side", top + new Vector3(across.x, 0f, across.y) * 9f + Vector3.up * 3f, top);
            Shot("trunk_close", t.Centre + new Vector3(across.x, 0f, across.y) * 3f + Vector3.up * 1.4f, t.Centre);
            yield return Tick(3);
        }
    }
}
