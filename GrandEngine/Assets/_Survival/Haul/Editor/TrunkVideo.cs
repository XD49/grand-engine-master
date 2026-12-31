using System.Collections;
using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Fire;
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
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static bool running, hooked; static double t0, limitS = 1500;
        static readonly List<string> results = new List<string>(); static InputSettings oldSettings, editSettings; static int errors;

        // TRUNK-1 step 4: the whole job in Survival_Fire with Dig2 on and real keys: fell the dead tree (F held), three rounds off
        // the top end (F held), then F tap on the butt end and drag it home toward the fire; stuck = drop, one more round, again
        public static void RunFell() { fell = true; Run(); }
        // director 12-11 (burn clock + rounds): fell, two rounds off, carry one home, onto an established fire, time-lapse till it is gone
        public static void RunRound() { fell = true; roundTake = true; Run(); }
        // TRUNK5 (Lead 12-11): only the burn: a round on a steady fire catching, time-lapse to embers, the round going out with wood left
        public static void RunBurn() { fell = true; burnTake = true; Run(); }
        // TRUNK6 (Lead 12-11): the director's wood loop played by real keys only, from a fresh scene start; logs every screen line
        // and every place the player has to know something the screen does not say (PLAY STUCK / PLAY KNOW)
        public static void RunPlay() { fell = true; playTake = true; Run(); limitS = 3600; }
        // FOREST-1 gate (real keys): feed, fell the thin pole 12 m off, drag it home whole, rounds at the fire, split, feed; then fell a
        // thick one and bring one length home
        public static void RunForest() { fell = true; playTake = true; forestTake = true; Run(); limitS = 3600; }
        static bool forestTake;
        // ARMFUL (Lead 12-11): a whole pole's rounds into the fire in armfuls; counts the trips; cuts a few with full hands
        public static void RunArmful() { fell = true; playTake = true; forestTake = true; armfulTake = true; Run(); limitS = 3600; }
        static bool armfulTake;
        // CUT-1 (Lead 12-11): fell, then the whole trunk home as lengths: drag, stuck = drop, cut it in two at the length the line
        // names (at the side), drag that home, come back for the rest; compare with trunk6's rounds haul (212 s)
        public static void RunCut() { fell = true; cutTake = true; Run(); }
        static bool fell, roundTake, burnTake, playTake, cutTake;
        static Vector3 fireCamAt, fireCamLook; // set: a fixed camera low and close on the fire
        public static void Run()
        {
            if (EditorApplication.isPlaying) { Debug.LogError("TRUNKV: stop Play first"); return; }
            editSettings = InputSystem.settings; // the project's settings, taken in edit mode (a play-mode copy dies with Play)
            running = true; results.Clear(); keys.Clear(); look = Vector2.zero; recording = false; errors = 0;
            System.IO.Directory.CreateDirectory(Stills); System.IO.Directory.CreateDirectory(Frames);
            foreach (var f in System.IO.Directory.GetFiles(Frames)) System.IO.File.Delete(f);
            Application.logMessageReceived += OnLog;
            EditorSceneManager.OpenScene(fell ? FireScenePath : OneSceneTools.ScenePath);
            cutNow = cutTake; cutTake = false;
            jobs.Clear(); jobs.Push(fell ? (playTake ? (forestTake ? (armfulTake ? TakeArmful() : TakeForest()) : TakePlay()) : burnTake ? TakeBurn() : roundTake ? TakeRound() : TakeFell()) : Take()); fell = false; forestTake = false; armfulTake = false; roundTake = false; burnTake = false; playTake = false; t0 = EditorApplication.timeSinceStartup;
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
            if (EditorApplication.timeSinceStartup - t0 > limitS) { Done("timeout"); return; }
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
        static TrunkRig R => F ? F.TrunkNow : Object.FindAnyObjectByType<TrunkRig>(); // CUT-1: the aimed / held one of several
        static Keyboard kb; static Mouse mouse; static readonly HashSet<Key> keys = new HashSet<Key>(); static Vector2 look;
        static Vector3 sideWas = Vector3.right, camAt;
        static bool hadTrunk; static Vector3 lastHead, lastBody; static float winT, winB, avgTrunk, avgBody, worstOver, worstBody;
        static float lastLen; // the readout follows the centre (a grab swaps which end is the head); a cut shifts the centre in one frame: skipped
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
            if (fireCamAt != Vector3.zero) return leg;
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
            if (fireCamAt != Vector3.zero) ct.SetPositionAndRotation(fireCamAt, Quaternion.LookRotation(fireCamLook - fireCamAt));
            else if (rg0 && rg0.Has)
            {
                var mid = (bp0 + rg0.T.Centre) * 0.5f; var along = rg0.T.Head - rg0.T.Tail; along.y = 0f; along = along.sqrMagnitude > 1e-4f ? along.normalized : Vector3.forward;
                var side = Vector3.Cross(Vector3.up, along); if (Vector3.Dot(side, sideWas) < 0f) side = -side; sideWas = Vector3.Lerp(sideWas, side, 0.05f).normalized;
                var want = mid + sideWas * 7.5f + Vector3.up * 3.5f; camAt = camAt == Vector3.zero ? want : Vector3.Lerp(camAt, want, 0.08f);
                ct.position = camAt; ct.LookAt(mid + Vector3.up * 0.3f);
            }
            var rt = RenderTexture.GetTemporary(Wd, Ht, 24); var old = cam.targetTexture; GE.Survival.Loop.EditorTools.StillShot.Draw(cam, rt); RenderTexture.active = rt;
            var tex = new Texture2D(Wd, Ht, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, Wd, Ht), 0, 0); tex.Apply();
            RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt); ct.SetPositionAndRotation(keepP, keepR);
            System.IO.File.WriteAllBytes($"{Frames}f{frameN:00000}.jpg", tex.EncodeToJPG(85)); Object.DestroyImmediate(tex);
            var rg = R; var bp = O.Valley.Player.transform.position;
            if (rg && rg.Has) { var hp = rg.T.Centre; bool cutNow = Mathf.Abs(rg.T.Length - lastLen) > 0.01f; lastLen = rg.T.Length; if (frameN > 0 && hadTrunk && !cutNow) { winT += Vector2.Distance(new Vector2(hp.x, hp.z), new Vector2(lastHead.x, lastHead.z)); winB += Vector2.Distance(new Vector2(bp.x, bp.z), new Vector2(lastBody.x, lastBody.z)); } lastHead = hp; }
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
            var rt = RenderTexture.GetTemporary(Wd, Ht, 24); var old = cam.targetTexture; GE.Survival.Loop.EditorTools.StillShot.Draw(cam, rt); RenderTexture.active = rt;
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

        const string FireScenePath = "Assets/_Survival/Scenes/Survival_Fire.unity";
        static GE.Survival.FireScene.FireRig F => Object.FindAnyObjectByType<GE.Survival.FireScene.FireRig>();
        static int Logs() { int n = 0; foreach (var l in F.Wood) if (l.Kind == "log") n++; return n; }
        static int Rounds() { int n = 0; foreach (var l in F.Wood) if (l.Kind == "round") n++; return n; }
        static void Keys()
        {
            var o = O; var v = o.Valley;
            kb = Keyboard.current ?? InputSystem.AddDevice<Keyboard>(); mouse = Mouse.current ?? InputSystem.AddDevice<Mouse>();
            InputSystem.EnableDevice(kb); InputSystem.EnableDevice(mouse); kb.MakeCurrent(); mouse.MakeCurrent();
            oldSettings = editSettings ? editSettings : InputSystem.settings; var mine = Object.Instantiate(oldSettings);
            mine.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            mine.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            mine.updateMode = InputSettings.UpdateMode.ProcessEventsManually; InputSystem.settings = mine;
            o.InputOn = true; o.FixedValley.Input.enabled = true; CursorGate.Driven = true;
        }
        // walk (W, steering with the mouse) until within `within` m of a point
        static IEnumerator WalkTo(Vector2 to, float within, float maxS, string what)
        {
            leg = what; var b = O.Valley.Player.transform; int n = Mathf.CeilToInt(maxS * 30f); keys.Add(Key.W);
            for (int k = 0; k < n && Vector2.Distance(P(b), to) > within; k++) { LookToward(new Vector3(to.x, b.position.y, to.y), 0.3f, 6f); yield return Tick(); }
            keys.Remove(Key.W); yield return Tick(6);
        }
        static IEnumerator Face(Vector3 p, float secs) { int n = Mathf.CeilToInt(secs * 30f); for (int k = 0; k < n; k++) { LookToward(p, 0.3f, 6f); yield return Tick(); } }
        // hold F until `rounds` rounds are off the trunk (or the time runs out)
        static IEnumerator HoldCut(int rounds, string what)
        {
            leg = what; int got = 0, logs = Rounds(); keys.Add(Key.F);
            for (int k = 0; k < 30 * 8 * rounds && got < rounds; k++) { yield return Tick(); int now = Rounds(); if (now > logs) { got++; logs = now; Log($"{what}: round {got} off, trunk {F.TrunkNow.T.Length:0.0} m {F.TrunkNow.T.Kg:0} kg"); } }
            keys.Remove(Key.F); yield return Tick(8);
        }
        static IEnumerator TakeRound()
        {
            float give = Time.realtimeSinceStartup + 120f; while ((!O || !O.Ready || !F || !F.Ready) && Time.realtimeSinceStartup < give) yield return null;
            var o = O; var fr = F; if (!o || !o.Ready || !fr || !fr.Ready) { Log("Survival_Fire not ready"); yield break; }
            var v = o.Valley; var g = o.Snow.Field.Data; Keys(); var set = fr.Settings; var b = fr.B;
            o.Snow.SetWeatherNow(GE.Survival.Snow.WeatherKind.Calm);
            var main = fr.Fires[0]; var fire = fr.FirePos(main); var fireXZ = new Vector2(fire.x, fire.z); var tree = fr.TreeAt; var treeXZ = new Vector2(tree.x, tree.z);
            var toFire = (fireXZ - treeXZ).normalized; var standXZ = treeXZ + toFire * 1.6f;
            o.Move.Place(On(g, standXZ), Mathf.Atan2(-toFire.x, -toFire.y) * Mathf.Rad2Deg); yield return Tick(40);
            Vector2 Xz(Vector3 q) => new Vector2(q.x, q.z);

            camAt = Vector3.zero; worstOver = 0f; worstBody = 0f; recording = true; frameN = 0; captions.Clear(); lastCap = ""; Time.captureDeltaTime = 1f / 30f;
            yield return Face(tree + Vector3.up, 0.6f);
            leg = $"F held: fell the dead tree (burn clock x{b.Clock:0}: one real minute burns {b.Clock:0} minutes of wood)"; keys.Add(Key.F);
            for (int k = 0; k < 30 * 15 && !fr.TreeDown; k++) yield return Tick();
            keys.Remove(Key.F); var tr = fr.TrunkNow; if (!tr || !tr.Has) { Log("no trunk after the fell"); yield break; }
            Log($"felled: {fr.Chops} blows; trunk {tr.T.Length:0.0} m, {tr.T.Kg:0} kg"); yield return Watch(1.5f, $"down: a {tr.T.Length:0} m trunk, {tr.T.Kg:0} kg");

            bool headNear = Vector2.Distance(Xz(tr.T.Head), fireXZ) < Vector2.Distance(Xz(tr.T.Tail), fireXZ);
            Vector3 Top() => headNear ? tr.T.Tail : tr.T.Head; Vector3 Butt() => headNear ? tr.T.Head : tr.T.Tail;
            var axis = (Xz(Top()) - Xz(Butt())).normalized; var side = new Vector2(-axis.y, axis.x);
            yield return WalkTo(Xz(Top()) - axis * 0.6f + side * 0.9f, 0.35f, 25f, "to the top end of the trunk");
            yield return Face(Top(), 0.6f); yield return HoldCut(1, "F held: a round off (0.33 m, about 15 kg)");
            yield return Face(Top(), 0.4f); yield return HoldCut(1, "F held again: a second round");
            Log($"rounds lying: {Rounds()}");

            // pick one up (F tap) and carry it home: 15 kg in the hands is a load
            GE.Survival.FireScene.FireRig.Lying rd = null;
            for (int tries = 0; tries < 4 && !fr.HoldsRound; tries++)
            {
                float bd = 1e9f; foreach (var l in fr.Wood) if (l.Kind == "round") { float d = Vector2.Distance(P(l.T), P(v.Player.transform)); if (d < bd) { bd = d; rd = l; } }
                if (rd == null) break;
                yield return WalkTo(P(rd.T), 0.7f - tries * 0.12f, 10f, "to a round");
                yield return Face(rd.T.position, 0.4f); leg = "F tap: pick the round up"; yield return Tap(Key.F); yield return Tick(6);
            }
            Log($"holding a round: {fr.HoldsRound}"); if (!fr.HoldsRound) { recording = false; Time.captureDeltaTime = 0f; yield break; }
            var body = v.Player.transform; var c0 = P(body); float tc = Time.time;
            yield return WalkTo(fireXZ, 1.5f, 120f, "carry the round home (15 kg: a load, slower)");
            float carryM = Vector2.Distance(c0, P(body)), carryS = Time.time - tc;
            Log($"carried {carryM:0.0} m in {carryS:0} s = {carryM / Mathf.Max(0.1f, carryS):0.00} m/s with the round");

            // an established fire: a big round catches only at 24 kW (0.6 kW per cm x 40 cm); top the fire up with logs from the pile till it is big
            int added = 0;
            for (int k = 0; k < 8 && main.B.Kw < 26f; k++)
            {
                if (main.B.Size < FireSize.Small) { foreach (var q in new[] { set.twig, set.twig, set.branch }) main.B.Add(FuelPiece.Wood(q.x, q.y, set.deadWet)); int mm = 1; main.B.Strike(b, ref mm, new FireWeather(0f)); }
                main.B.Add(FuelPiece.Wood(set.log.x, set.log.y, set.deadWet)); added++;
                leg = $"the fire: {main.B.Size} {main.B.Kw:0} kW: a log on from the pile ({added})"; yield return Watch(2f, leg);
            }
            Log($"fire before the round: {main.B.Size} {main.B.Kw:0.0} kW after {added} logs");
            yield return Face(fire, 0.5f); leg = "X: the round onto the fire"; keys.Add(Key.X); yield return Tick(3); keys.Remove(Key.X); yield return Tick(6);
            float roundKg() { foreach (var q in main.B.Pieces) if (q.Cm >= 30f) return q.Kg; return 0f; }
            bool roundLit() { foreach (var q in main.B.Pieces) if (q.Cm >= 30f) return q.Lit; return false; }
            Log($"round on the fire: {roundKg():0.0} kg");
            yield return Watch(2f, $"on: {main.B.Size} {main.B.Kw:0} kW");

            // time-lapse: 4 real seconds of the fire per frame (x120), left alone
            float t = 0f, caught = -1f, belowBig = -1f, ember = -1f, gone = -1f;
            while (t < 120f * 60f && main.B.Alive && roundKg() > 0.01f)
            {
                fr.Step(4f); t += 4f;
                if (caught < 0f && roundLit()) caught = t; if (belowBig < 0f && main.B.Size < FireSize.Big) belowBig = t;
                if (ember < 0f && main.B.Size < FireSize.Small) ember = t;
                leg = $"time-lapse x120, left alone: {t / 60f:0.0} real min ({t * b.Clock / 3600f:0.0} game h)  fire {main.B.Size} {main.B.Kw:0} kW  round {roundKg():0.0} kg" + (roundLit() ? " burning" : "");
                yield return Tick();
            }
            gone = t;
            Log($"time-lapse: round caught {caught:0} s; fire below big {belowBig / 60f:0.0} min, embers {ember / 60f:0.0} min; round gone or fire out at {gone / 60f:0.0} real min ({roundKg():0.0} kg left)");
            yield return Watch(2f, $"after {gone / 60f:0} real min: {main.B.Size}, round {roundKg():0.0} kg left");
            recording = false; Time.captureDeltaTime = 0f;
            System.IO.File.WriteAllLines(Frames + "captions.txt", captions);
        }
        static IEnumerator TakeBurn()
        {
            float give = Time.realtimeSinceStartup + 120f; while ((!O || !O.Ready || !F || !F.Ready) && Time.realtimeSinceStartup < give) yield return null;
            var o = O; var fr = F; if (!o || !o.Ready || !fr || !fr.Ready) { Log("Survival_Fire not ready"); yield break; }
            var g = o.Snow.Field.Data; Keys(); var set = fr.Settings; var b = fr.B;
            o.Snow.SetWeatherNow(GE.Survival.Snow.WeatherKind.Calm);
            var main = fr.Fires[0]; var fire = fr.FirePos(main); var fireXZ = new Vector2(fire.x, fire.z);
            // the camera sits low and close: 1.7 m off, 0.55 m up, looking at the fire's foot
            var away = new Vector2(0.6f, 0.8f); o.Move.Place(On(g, fireXZ + new Vector2(away.y, -away.x) * 8f), 0f); yield return Tick(20); // the player to the side, out of the shot
            var camXZ = fireXZ - away * 1.7f; fireCamAt = new Vector3(camXZ.x, g.SurfaceHeight(camXZ.x, camXZ.y) + 0.55f, camXZ.y); fireCamLook = fire + Vector3.up * 0.3f;
            string Fire() => $"fire {main.B.Size.ToString().ToUpper()} {main.B.Kw:0} kW";
            FuelPiece? Round() { FuelPiece? last = null; foreach (var q in main.B.Pieces) if (q.Cm >= 30f) last = q; return last; } // the newest round
            string RoundSay() { var qq = Round(); if (qq == null) return "no round"; var q = qq.Value; return $"round {q.Kg:0.0} kg " + (q.Lit ? "BURNING" : q.Warm > 0f ? $"heating {q.Warm * 100f:0}%" : q.Kg < 14.9f ? "OUT (charred, can be relit)" : "not caught"); }

            camAt = Vector3.zero; worstOver = 0f; worstBody = 0f; recording = true; frameN = 0; captions.Clear(); lastCap = ""; Time.captureDeltaTime = 1f / 30f;
            // a steady fire, not a big one: kindling, then logs till 12 kW (an established steady fire)
            int logs = 0;
            if (main.B.Size < FireSize.Small) { foreach (var q in new[] { set.twig, set.twig, set.branch, set.branch }) main.B.Add(FuelPiece.Wood(q.x, q.y, set.deadWet)); int mm = 1; main.B.Strike(b, ref mm, new FireWeather(0f)); }
            for (int k = 0; k < 30 * 120 && main.B.Kw < 12f; k++)
            {
                if (k % 30 == 0 && main.B.Kw > 1.5f && UnlitKg(main.B) < 1f) { main.B.Add(FuelPiece.Wood(set.log.x, set.log.y, set.deadWet)); logs++; }
                fr.Step(1f / 30f); leg = $"a steady fire first: {logs} logs on   {Fire()}"; yield return Tick();
            }
            Log($"fire before the round: {main.B.Size} {main.B.Kw:0.0} kW after {logs} logs");
            main.B.Add(FuelPiece.Wood(15f, 40f, set.deadWet)); // the round, 15 kg / 40 cm, onto the fire
            // the catch at normal speed (the burn clock: tens of burn-seconds = a few real seconds)
            float t = 0f, caught = -1f;
            for (int k = 0; k < 30 * 20; k++)
            {
                fr.Step(1f / 30f); t += 1f / 30f; var q = Round(); if (caught < 0f && q != null && q.Value.Lit) caught = t;
                leg = $"the round on a steady fire: {t:0.0} s   {Fire()}\n{RoundSay()}"; yield return Tick();
                if (caught >= 0f && t > caught + 4f) break;
            }
            Log($"round on steady: caught after {caught:0.0} real s");
            // time-lapse x120 (4 real s a frame) to embers and on until the round goes out with wood left, or the fire is dead
            float ember = -1f, outAt = -1f, outKg = 0f, tl = 0f;
            while (tl < 60f * 60f && main.B.Alive)
            {
                o.Snow.SetWeatherNow(GE.Survival.Snow.WeatherKind.Calm); fr.Step(4f); tl += 4f; var q = Round(); // calm held: the same air as the measure
                if (ember < 0f && main.B.Size < FireSize.Small) ember = tl;
                if (outAt < 0f && q != null && !q.Value.Lit) { outAt = tl; outKg = q.Value.Kg; }
                leg = $"time-lapse x120, left alone: {tl / 60f:0.0} real min   {Fire()}\n{RoundSay()}"; yield return Tick();
                if (outAt >= 0f && tl > outAt + 60f) break;
            }
            Log($"burn: embers at {ember / 60f:0.0} real min; the round went out at {outAt / 60f:0.0} min with {outKg:0.0} kg left; fire {main.B.Size}");
            for (int k = 0; k < 60; k++) { leg = $"left alone: {Fire()}\n{RoundSay()}"; yield return Tick(); }
            recording = false; Time.captureDeltaTime = 0f; fireCamAt = Vector3.zero;
            System.IO.File.WriteAllLines(Frames + "captions.txt", captions);
        }
        static float UnlitKg(Burn f) { float kg = 0f; foreach (var q in f.Pieces) if (!q.Lit) kg += q.Kg; return kg; }
        static string sayWas = "";
        static void Said() { var f = F; if (f && f.LastSay != sayWas) { sayWas = f.LastSay; Log("PLAY screen: \"" + sayWas + "\""); } }
        static IEnumerator Ticks(int n) { for (int k = 0; k < n; k++) { Said(); yield return null; } }
        static IEnumerator PTap(Key key) { keys.Add(key); yield return Ticks(2); keys.Remove(key); yield return Ticks(4); }
        static IEnumerator PWalk(Vector2 to, float within, float maxS)
        {
            var b = O.Valley.Player.transform; int n = Mathf.CeilToInt(maxS * 30f); keys.Add(Key.W);
            for (int k = 0; k < n && Vector2.Distance(P(b), to) > within; k++) { LookToward(new Vector3(to.x, b.position.y, to.y), 0.3f, 6f); Said(); yield return null; }
            keys.Remove(Key.W); yield return Ticks(6);
            if (Vector2.Distance(P(b), to) > within + 0.3f) Log($"PLAY STUCK walking: still {Vector2.Distance(P(b), to):0.0} m off after {maxS:0} s");
        }
        // TRUNK8 diagnosis: what F tap weighs right now (hands, each piece in reach with its aim cost, the trunk end)
        static string Cands()
        {
            var c = O.Valley.Camera.transform; var aim = new Vector2(c.forward.x, c.forward.z); var me = O.Valley.Player.transform.position; var pp = new Vector2(me.x, me.z);
            var sb = new System.Text.StringBuilder($"hands {F.Hands.Count}, label {(F.TapPiece != null ? F.TapPiece.Kind : "-")}:");
            foreach (var l in F.Wood) { var at = new Vector2(l.T.position.x, l.T.position.z); float d = Vector2.Distance(pp, at); if (d > 2.5f) continue; sb.Append($" {l.Kind} {d:0.00}m c{GE.Survival.FireScene.FireRig.AimCostOf(aim, new Vector2(c.position.x, c.position.z), pp, at):0};"); }
            var tr = F.TrunkNow; if (tr && tr.Has) { float ed = tr.EndDistance(me, out bool head); var e = head ? tr.T.Head : tr.T.Tail; sb.Append($" END {ed:0.00}m c{GE.Survival.FireScene.FireRig.AimCostOf(aim, new Vector2(c.position.x, c.position.z), pp, new Vector2(e.x, e.z)):0} held {tr.T.Held}"); } foreach (var q in TrunkRig.All) if (q && q.Has) { sb.Append($" | TR{(q == tr ? "*" : "")} {q.T.Length:0.0}m {q.Last.Word} {q.Last.Speed:0.00}m/s slope {q.Last.SlopeDeg:0} end {q.EndDistance(me, out _):0.0}m axis {q.Distance(me):0.0}m g15 {Mathf.Atan(TrunkRules.Gradient(O.Snow.Field.Data, new Vector2(q.T.Centre.x, q.T.Centre.z), 1.5f).magnitude) * Mathf.Rad2Deg:0.0}deg mu {TrunkRules.Mu(q.Rules, O.Snow.Field.Data, q.T.Centre.x, q.T.Centre.z, q.T.Radius):0.00} v {q.T.Vel.x:0.00},{q.T.Vel.y:0.00}"); } // CUT-1: every piece
            return sb.ToString();
        }
        static IEnumerator PFace(Vector3 p, float secs) { int n = Mathf.CeilToInt(secs * 30f); for (int k = 0; k < n; k++) { LookToward(p, 0.3f, 6f); Said(); yield return null; } }
        // ---- GATE RUN (trunk7): the what-to-do list line by line, real keys only, recorded from the Game view (HUD in) ----
        public const string PlayFrames = "Logs/play_frames/";
        const int PW = 1280, PH = 720, PBand = 160;
        static int pEvery = 10, pTick, pFrame; static string pStep = "", pStepWas = null; static Texture2D pCanvas; static Color32[] pBandPx; static TrunkPlayGrabber pGrab;
        static bool pRec; static string pStill; // pStill: save the next grab full size as reports/playtest/2026-12-11_gate/<name>.png
        static void PStep(string s) { var c = O && O.Clock != null ? O.Clock.Face : "?"; pStep = s + "   (" + c + ")"; Log($"PLAY step {s}  clock {c}"); }
        static void PlayEndOfFrame()
        {
            if (!running || !pRec || !Application.isPlaying) return;
            pTick++; if (pTick % pEvery != 0 && pStill == null) return;
            var shot = ScreenCapture.CaptureScreenshotAsTexture(); if (!shot) return;
            if (shot.width != PW || shot.height != PH)
            {
                if (pFrame == 0) Log($"game view is {shot.width}x{shot.height}, scaled to {PW}x{PH}");
                var rt = RenderTexture.GetTemporary(PW, PH); Graphics.Blit(shot, rt); RenderTexture.active = rt;
                var s2 = new Texture2D(PW, PH, TextureFormat.RGB24, false); s2.ReadPixels(new Rect(0, 0, PW, PH), 0, 0); s2.Apply(); RenderTexture.active = null; RenderTexture.ReleaseTemporary(rt);
                Object.DestroyImmediate(shot); shot = s2;
            }
            if (pStill != null) { var dir = "../reports/playtest/2026-12-11_gate/"; System.IO.Directory.CreateDirectory(dir); System.IO.File.WriteAllBytes(dir + pStill + ".png", shot.EncodeToPNG()); Log($"still {pStill}.png"); pStill = null; }
            if (pTick % pEvery != 0) { Object.DestroyImmediate(shot); return; }
            if (!pCanvas) { pCanvas = new Texture2D(PW, PH + PBand, TextureFormat.RGB24, false); pBandPx = new Color32[PW * PBand]; for (int k = 0; k < pBandPx.Length; k++) pBandPx[k] = new Color32(0, 0, 0, 255); }
            pCanvas.SetPixels32(0, 0, PW, PBand, pBandPx); pCanvas.SetPixels32(0, PBand, PW, PH, shot.GetPixels32()); pCanvas.Apply(false); Object.DestroyImmediate(shot);
            System.IO.File.WriteAllBytes($"{PlayFrames}f{pFrame:00000}.jpg", pCanvas.EncodeToJPG(85));
            string cap = pStep + (pEvery > 10 ? $"   (time x{pEvery / 10 * 10 / 10}0 faster)" : "");
            if (cap != pStepWas) { System.IO.File.AppendAllText(PlayFrames + "captions.txt", pFrame + "\t" + cap + "\n"); pStepWas = cap; }
            pFrame++;
        }
        static GE.Survival.FireScene.FireRig.Lying NearestOf(System.Func<GE.Survival.FireScene.FireRig.Lying, bool> ok, Vector2 from, float within = 1e9f)
        {
            GE.Survival.FireScene.FireRig.Lying best = null; float bd = within; foreach (var l in F.Wood) if (ok(l)) { float d = Vector2.Distance(new Vector2(l.T.position.x, l.T.position.z), from); if (d < bd) { bd = d; best = l; } }
            return best;
        }
        // walk to a lying piece, look at it, F tap: true if the hands took it
        static IEnumerator TakeIt(GE.Survival.FireScene.FireRig.Lying l, System.Action<bool> done)
        {
            var at = new Vector2(l.T.position.x, l.T.position.z); yield return PWalk(at, 0.8f, 25f); yield return PFace(l.T.position, 0.35f);
            // TRUNK8: a player reads the "F: ..." label before tapping; re-aim (tighter, a step closer) until it names this piece
            for (int k = 0; k < 3 && (F.TapPiece == null || F.TapPiece.Kind != l.Kind); k++) { yield return PFace(l.T.position, 0.08f); yield return Ticks(3); }
            if (F.TapPiece == null || F.TapPiece.Kind != l.Kind) Log($"PLAY DIAG {Cands()}"); if (F.TapPiece == null || F.TapPiece.Kind != l.Kind) Log($"PLAY KNOW the label never named a {l.Kind}; it named {(F.TapPiece != null ? F.TapPiece.Kind : "nothing")}");
            int h0 = F.Hands.Count; yield return PTap(Key.F); bool ok = F.Hands.Count > h0;
            if (!ok) { var tr = F.TrunkNow; if (tr && tr.Has && tr.T.Held) { Log($"PLAY STUCK F tap on a {l.Kind} took the trunk's end"); yield return PTap(Key.F); } else Log($"PLAY STUCK F tap on a {l.Kind} ({Vector2.Distance(at, P(O.Valley.Player.transform)):0.0} m) took nothing"); }
            done(ok);
        }
        static IEnumerator AllIn(Vector3 fire) { yield return PFace(fire, 0.3f); while (F.Hands.Count > 0) { int h = F.Hands.Count; yield return PTap(Key.X); if (F.Hands.Count == h) { Log("PLAY STUCK X put nothing in"); break; } yield return Ticks(8); } }
        static IEnumerator TakePlay()
        {
            float give = Time.realtimeSinceStartup + 120f; while ((!O || !O.Ready || !F || !F.Ready) && Time.realtimeSinceStartup < give) yield return null;
            var o = O; var fr = F; if (!o || !o.Ready || !fr || !fr.Ready) { Log("Survival_Fire not ready"); yield break; }
            var v = o.Valley; Keys(); var set = fr.Settings; var b = fr.B; var body = v.Player.transform; sayWas = ""; Time.captureDeltaTime = 1f / 30f;
            System.IO.Directory.CreateDirectory(PlayFrames); foreach (var f0 in System.IO.Directory.GetFiles(PlayFrames)) System.IO.File.Delete(f0);
            pTick = 0; pFrame = 0; pStepWas = null; pEvery = 10; pStill = null; if (!pGrab) { pGrab = fr.gameObject.AddComponent<TrunkPlayGrabber>(); pGrab.OnEnd = PlayEndOfFrame; } pRec = true;
            var main = fr.Fires[0]; var fire = fr.FirePos(main); var fireXZ = new Vector2(fire.x, fire.z); var tree = fr.TreeAt; var treeXZ = new Vector2(tree.x, tree.z);
            Vector2 Xz(Vector3 q) => new Vector2(q.x, q.z);
            float t0 = Time.time, r0s = Time.realtimeSinceStartup; string T() => $"[{(Time.time - t0) / 60f:0.0} min]";
            string Fire() => $"{main.B.Size} {main.B.Kw:0.0} kW, {main.B.WoodKg:0.0} kg in it";
            Log($"PLAY start: fire {Fire()}, matches {fr.Matches}, {fr.Wood.Count} pieces lying, tree {Vector2.Distance(fireXZ, treeXZ):0} m, wind {o.Snow.Weather.WindMs:0.0} m/s");
            PStep(fr.Settings.liveStart ? "start: the fire burning, morning" : "start: a fire in embers"); yield return Ticks(45);

            // 1. (v4) feed the fire from the pile: logs on, then the round once it flames
            PStep("1  feed the fire from the pile: logs on, then the round once it flames");
            for (int k = 0; k < 6 && fr.Hands.Count < set.handsHold; k++) { var l = NearestOf(q => q.Kind == "log" && q.P.Wet <= b.burnWet, fireXZ, 7f); if (l == null) break; bool ok = false; yield return TakeIt(l, r => ok = r); if (!ok) break; }
            int fedLg = fr.Hands.Count; yield return PWalk(fireXZ, 1.3f, 20f); yield return AllIn(fire); yield return Ticks(90);
            Log($"PLAY {T()} 1 fed {fedLg} logs from the pile: {Fire()}");
            for (int k = 0; k < 8 && main.B.Size < FireSize.Big; k++) yield return Ticks(150);
            { var pr = NearestOf(q => q.Kind == "round" && q.P.Wet <= b.burnWet, fireXZ, 7f);
              if (pr != null) { bool ok = false; yield return TakeIt(pr, r => ok = r); yield return PWalk(fireXZ, 1.3f, 20f); Log($"PLAY {T()} 1 the pile's round on at {Fire()}"); yield return PFace(fire, 0.3f); if (fr.HoldsRound) yield return PTap(Key.X); }
              else Log("PLAY STUCK no round in the pile");
              yield return Ticks(600); FuelPiece? rq0 = null; foreach (var q in main.B.Pieces) if (q.Cm >= 30f && q.Kg > 14f) rq0 = q;
              Log($"PLAY {T()} 1 +20 s: the round {(rq0 is FuelPiece x0 ? $"lit {x0.Lit}" : "?")}; {Fire()}"); }

            // 2. fell
            PStep("2  walk to the dead tree, hold F: the axe"); yield return PWalk(treeXZ, 1.6f, 60f); yield return PFace(tree + Vector3.up, 0.6f);
            keys.Add(Key.F); for (int k = 0; k < 30 * 20 && !fr.TreeDown; k++) { Said(); yield return null; } keys.Remove(Key.F); yield return Ticks(10);
            Log($"PLAY {T()} 2 fell: down {fr.TreeDown} after {fr.Chops} blows; the fire {Fire()}");
            if (!fr.TreeDown) { Log("PLAY STUCK the tree did not fall"); pRec = false; yield break; }
            var tr = fr.TrunkNow;
            bool headNear = Vector2.Distance(Xz(tr.T.Head), fireXZ) < Vector2.Distance(Xz(tr.T.Tail), fireXZ);
            Vector3 Top() => headNear ? tr.T.Tail : tr.T.Head; Vector3 Butt() => headNear ? tr.T.Head : tr.T.Tail;

            // 3. cut a round at the thin end (empty hands at the trunk: always a round off)
            PStep("3  at the trunk's thin end, hold F: a round off");
            var axis = (Xz(Top()) - Xz(Butt())).normalized; var side = new Vector2(-axis.y, axis.x);
            int r0 = Rounds(); yield return PWalk(Xz(Top()) - axis * 0.3f + side * 1.0f, 0.35f, 40f); yield return PFace(Top(), 0.5f);
            keys.Add(Key.F); for (int k = 0; k < 30 * 10 && Rounds() == r0; k++) { Said(); yield return null; } keys.Remove(Key.F); yield return Ticks(15);
            var rd = NearestOf(q => q.Kind == "round", P(body), 4f);
            Log($"PLAY {T()} 3 rounds lying {Rounds()}, the new one {(rd != null ? Vector2.Distance(Xz(rd.T.position), P(body)).ToString("0.0") + " m from the player" : "not found")}");

            // 4. tap F on the round to lift it, hold F: set down and split
            PStep("4  tap F on the round to lift it, then hold F: split into logs");
            if (rd != null)
            {
                bool ok = false; yield return TakeIt(rd, r => ok = r); Log($"PLAY {T()} 4 lift: holding a round {fr.HoldsRound}");
                int l0 = Logs(); float len0 = tr.T.Length;
                keys.Add(Key.F); for (int k = 0; k < 30 * 8 && Logs() == l0 && Mathf.Abs(tr.T.Length - len0) < 0.01f; k++) { Said(); yield return null; } keys.Remove(Key.F); yield return Ticks(15);
                Log($"PLAY {T()} 4 hold F with the round: job {fr.LastAxeJob}, logs {l0} -> {Logs()}, trunk {len0:0.00} -> {tr.T.Length:0.00} m");
                if (Logs() == l0) Log("PLAY STUCK line 4: lift + hold F did not split the round");
            }

            // 5. (v4) carry 2 twigs + 2 logs home: if the fire is low, twigs first, logs once it flames; then fetch the rest
            PStep("5  carry 2 twigs + 2 logs home: fire low? twigs first, logs once it flames; then the rest");
            for (int k = 0; k < 4 && fr.Hands.Count < 2; k++) { var lg = NearestOf(q => q.Kind == "log", P(body), 8f); if (lg == null) break; bool ok = false; yield return TakeIt(lg, r => ok = r); if (!ok) break; }
            for (int k = 0; k < 4 && fr.Hands.Count < 4; k++) { var tw = NearestOf(q => q.Kind == "twig" && q.P.Wet <= b.burnWet, P(body), 10f); if (tw == null) break; bool ok = false; yield return TakeIt(tw, r => ok = r); if (!ok) break; }
            { int n = fr.Hands.Count; yield return PWalk(fireXZ, 1.3f, 60f); bool low = main.B.Size < FireSize.Steady; Log($"PLAY {T()} 5 trip 1 ({n} pieces) at the fire: {Fire()}, low {low}");
              yield return PFace(fire, 0.3f);
              if (low) { while (fr.Hands.Count > 0 && fr.Hands[fr.Hands.Count - 1].Kind == "twig") { yield return PTap(Key.X); yield return Ticks(8); } if (main.B.Kw < 0.3f && fr.Matches > 0) yield return PTap(Key.C); for (int k = 0; k < 4 && main.B.Size < FireSize.Small; k++) yield return Ticks(150); Log($"PLAY {T()} 5 twigs in: {Fire()}"); }
              yield return AllIn(fire); yield return Ticks(300); Log($"PLAY {T()} 5 trip 1 in: {Fire()}"); }
            { var lg0 = NearestOf(q => q.Kind == "log", Xz(Top()), 10f);
              if (lg0 != null) { yield return PWalk(Xz(lg0.T.position), 1f, 60f); for (int k = 0; k < 6 && fr.Hands.Count < set.handsHold; k++) { var lg = NearestOf(q => q.Kind == "log", P(body), 8f); if (lg == null) break; bool ok = false; yield return TakeIt(lg, r => ok = r); if (!ok) break; }
                int n = fr.Hands.Count; yield return PWalk(fireXZ, 1.3f, 60f); Log($"PLAY {T()} 5 trip 2 ({n} logs) at the fire: {Fire()}"); yield return AllIn(fire); yield return Ticks(300); }
              Log($"PLAY {T()} 5 done: {Fire()}"); }

            // 6. a round on the Steady fire
            PStep("6  cut a round, carry it home, X it on when the flame is big");
            r0 = Rounds(); yield return PWalk(Xz(Top()) - axis * 0.3f + side * 1.0f, 0.35f, 40f); yield return PFace(Top(), 0.5f);
            keys.Add(Key.F); for (int k = 0; k < 30 * 10 && Rounds() == r0; k++) { Said(); yield return null; } keys.Remove(Key.F); yield return Ticks(15);
            rd = NearestOf(q => q.Kind == "round", P(body), 4f);
            if (rd != null) { bool ok = false; yield return TakeIt(rd, r => ok = r); Log($"PLAY {T()} 6 AIM TEST, F tap looking at the round by the trunk's end: holding a round {fr.HoldsRound}"); }
            { var c0 = P(body); float tc = Time.time; yield return PWalk(fireXZ, 1.4f, 90f); Log($"PLAY {T()} 6 carried the round {Vector2.Distance(c0, P(body)):0} m in {Time.time - tc:0} s"); }
            for (int k = 0; k < 6 && main.B.Size < FireSize.Big; k++) yield return Ticks(150);
            Log($"PLAY {T()} 6 the round on at {Fire()}");
            yield return PFace(fire, 0.3f); if (fr.HoldsRound) yield return PTap(Key.X);
            FuelPiece? Round() { FuelPiece? last = null; foreach (var q in main.B.Pieces) if (q.Cm >= 30f) last = q; return last; } // the newest round
            for (int k = 0; k < 4; k++) { yield return Ticks(450); var rq = Round(); Log($"PLAY {T()} 6 round on +{(k + 1) * 15} s: {(rq is FuelPiece x ? $"{x.Kg:0.0} kg, lit {x.Lit}" : "none")}; {Fire()}"); }

            // 7. walk away, come back
            PStep("7  walk away, come back after 2 minutes"); var outXZ = fireXZ + (fireXZ - treeXZ).normalized * 25f; yield return PWalk(outXZ, 1.5f, 60f);
            pEvery = 60; yield return Ticks(30 * 120); pEvery = 10; yield return PWalk(fireXZ, 1.5f, 60f);
            Log($"PLAY {T()} 7 back after 2 min: {Fire()}, round {(Round() is FuelPiece rz ? $"{rz.Kg:0.0} kg lit {rz.Lit}" : "gone")}");

            // 8. drag home, obeying the stuck line
            PStep("8  F tap the trunk's thick end, walk home; 'too heavy' names the length");
            bool home = false; float tDrag = Time.time; bool still = false;
            if (fr.Hands.Count > 0) { Log($"PLAY {T()} 8 hands not empty ({fr.Hands.Count}): X them into the fire first"); yield return PWalk(fireXZ, 1.3f, 30f); yield return AllIn(fire); }
            { bool h8 = false; yield return HaulHome(fireXZ, treeXZ, true, ok => h8 = ok); home = h8; }
            Log($"PLAY {T()} 8 HOME {home}: all lengths in {(Time.time - tDrag):0} s; fire {Fire()}"); _ = still;
            PStep(home ? "home: the trunk by the fire" : "not home"); yield return Ticks(60);
            Log($"PLAY END fire alive {main.B.Alive}: {Fire()}, clock {O.Clock.Face}");
            // the night question (Lead, CUT-1): a Steady fire, framed by hand from where the tree stood, above the snow rise, at 22:00
            for (int k = 0; k < 6 && main.B.Size < FireSize.Steady; k++)
            {
                var wd = NearestOf(q => q.Kind == "log" || q.Kind == "branch" || q.Kind == "round", fireXZ, 60f); if (wd == null) { Log($"PLAY NIGHT no wood left to feed: {Fire()}"); break; }
                yield return PWalk(new Vector2(wd.T.position.x, wd.T.position.z), 1.5f, 90f); bool got = false; yield return TakeIt(wd, r => got = r); if (!got) break;
                yield return PWalk(fireXZ, 1.3f, 90f); yield return AllIn(fire); Log($"PLAY NIGHT fed a {wd.Kind}: {Fire()}");
                for (int w = 0; w < 4 && main.B.Size < FireSize.Steady; w++) yield return Ticks(150);
            }
            { var ds = O.DaySettings.clock; O.Clock.Set(DayClock.DayS(ds) + DayClock.NightS(ds) * 0.25f); keys.Clear(); yield return Ticks(30);
              var eye = new Vector3(tree.x, O.Snow.Field.Data.SurfaceHeight(treeXZ.x, treeXZ.y) + 2.4f, tree.z);
              Shot("night_steady_fire_from_tree", eye, fire + Vector3.up * 0.4f);
              Log($"PLAY NIGHT still (hand-framed, eye 2.4 m over the snow where the tree stood): clock {O.Clock.Face}, light {O.Clock.Light:0.00}, {Vector2.Distance(treeXZ, fireXZ):0} m, fire {Fire()}"); }
            pRec = false; Log($"PLAY done in {(Time.time - t0) / 60f:0.0} game min, {(Time.realtimeSinceStartup - r0s) / 60f:0.0} real min, {pFrame} frames");
        }
        // ---- ARMFUL: a whole pole's rounds into the fire in armfuls ----
        static IEnumerator TakeArmful()
        {
            float give = Time.realtimeSinceStartup + 120f; while ((!O || !O.Ready || !F || !F.Ready || F.Trees.Count < 2) && Time.realtimeSinceStartup < give) yield return null;
            var o = O; var fr = F; if (!o || !o.Ready || !fr || !fr.Ready || fr.Trees.Count < 2) { Log("Survival_Fire not ready (or no stand)"); yield break; }
            var v = o.Valley; Keys(); var set = fr.Settings; var body = v.Player.transform; sayWas = ""; Time.captureDeltaTime = 1f / 30f;
            System.IO.Directory.CreateDirectory(PlayFrames); foreach (var f0 in System.IO.Directory.GetFiles(PlayFrames)) System.IO.File.Delete(f0);
            pTick = 0; pFrame = 0; pStepWas = null; pEvery = 10; pStill = null; if (!pGrab) { pGrab = fr.gameObject.AddComponent<TrunkPlayGrabber>(); pGrab.OnEnd = PlayEndOfFrame; } pRec = true;
            var main = fr.Fires[0]; var fire = fr.FirePos(main); var fireXZ = new Vector2(fire.x, fire.z);
            float t0 = Time.time, r0s = Time.realtimeSinceStartup; string T() => $"[{(Time.time - t0) / 60f:0.0} min]";
            string Fire() => $"{main.B.Size} {main.B.Kw:0.0} kW, {main.B.WoodKg:0.0} kg in it";
            var pole = fr.Trees[1]; var toP = (Flat2(pole.At) - fireXZ).normalized; var perp = Vector2.Perpendicular(toP);
            Log($"PLAY start (ARMFUL): fire {Fire()}, the pole {pole.Dia * 100f:0} cm x {pole.Len:0.0} m, the hands hold {set.handsHold}, a round under {set.armfulRoundKg} kg stacks");
            PStep("1  fell the pole, drag it home whole");
            yield return PWalk(Flat2(pole.At) - toP * 1.4f, 0.5f, 60f); yield return PFace(pole.At + Vector3.up, 0.6f);
            keys.Add(Key.F); for (int k = 0; k < 30 * 15 && !pole.Down; k++) { Said(); yield return null; } keys.Remove(Key.F); yield return Ticks(10);
            if (!pole.Down || !pole.Rig) { Log("PLAY STUCK the pole did not fall"); pRec = false; yield break; }
            var tr = pole.Rig;
            { bool headIn = Vector2.Distance(Flat2(tr.T.Head), fireXZ) <= Vector2.Distance(Flat2(tr.T.Tail), fireXZ);
              var nearE = headIn ? tr.T.Head : tr.T.Tail; var farE = headIn ? tr.T.Tail : tr.T.Head; var outw = (Flat2(nearE) - Flat2(farE)).normalized;
              yield return PWalk(Flat2(nearE) + outw * 0.7f, 0.45f, 40f); yield return PFace(nearE, 0.4f); yield return PTap(Key.F); yield return Ticks(6); }
            if (!tr.T.Held) { Log($"PLAY STUCK did not grab the pole; {Cands()}"); pRec = false; yield break; }
            var spot = fireXZ + perp * 2.2f; keys.Add(Key.W);
            for (int k = 0; k < 30 * 120 && Vector2.Distance(P(body), spot) > 2f && tr.T.Held; k++) { LookToward(new Vector3(spot.x, body.position.y, spot.y), 0.3f, 6f); Said(); yield return null; }
            keys.Remove(Key.W); yield return Ticks(10); if (tr.T.Held) yield return PTap(Key.F);
            float poleKg = tr.T.Kg; Log($"PLAY {T()} 1 the pole home whole: {tr.T.Length:0.0} m, {poleKg:0.0} kg");

            int trips = 0, fed = 0, cutFull = 0; float fedKg = 0f; bool fullTried = false; var lastCut = Flat2(tr.T.Head); // where the rounds lie
            // cut rounds off the head: re-stand by the head every 3 rounds; rounds fall clear on the player's side
            IEnumerator CutSome(int n)
            {
                for (int g = 0; g < n && tr.Has; )
                {
                    // stand on his own side, just past the end along it (within the 0.6 m end zone: a round, never a cut in two)
                    var a = Flat2(tr.T.Head); lastCut = a; var ax = (Flat2(tr.T.Tail) - a).normalized; var sd = new Vector2(-ax.y, ax.x); if (Vector2.Dot(P(body) - a, sd) < 0f) sd = -sd;
                    yield return PWalk(a - ax * 0.15f + sd * 0.8f, 0.25f, 30f); yield return PFace(tr.T.Head, 0.4f);
                    if (tr.CutKind(body.position, 0f) != TrunkRules.Cut.Round) { Log($"PLAY {T()} not in the end zone ({TrunkRules.AlongM(tr.T, body.position):0.00} m along): step again"); yield return PWalk(a - ax * 0.3f + sd * 0.6f, 0.2f, 15f); yield return PFace(tr.T.Head, 0.4f); }
                    if (tr.CutKind(body.position, 0f) != TrunkRules.Cut.Round) { Log("PLAY STUCK cannot stand in the end zone"); yield break; }
                    int r0 = Rounds(); keys.Add(Key.F); for (int k = 0; k < 30 * 20 && Rounds() < r0 + Mathf.Min(3, n - g) && tr.Has; k++) { Said(); yield return null; } keys.Remove(Key.F); yield return Ticks(8);
                    int got = Rounds() - r0; if (got <= 0) { Log($"PLAY STUCK the axe took no round (hands {fr.Hands.Count}); hud \"{fr.HandsLine.Replace("\n", " | ")}\""); yield break; } g += got;
                }
            }
            // one trip: fill the hands with small rounds near the pole, carry them to the fire, X them all in
            IEnumerator Trip(bool keepFull)
            {
                var heap = Flat2(tr.Has ? tr.T.Head : new Vector3(spot.x, 0f, spot.y));
                for (int k = 0; k < set.handsHold * 2 && fr.Hands.Count < set.handsHold; k++)
                {
                    var l = NearestOf(q => q.Kind == "round" && q.P.Cm < 20f && fr.CanTakeNow(q), lastCut, 4f); if (l == null) break; // the pole's rounds (the dry pile's 40 cm round is not one)
                    bool ok = false; yield return TakeIt(l, r => ok = r); if (!ok) break;
                }
                if (keepFull) yield break;
                int n = fr.Hands.Count; if (n == 0) yield break; float kg = 0f; foreach (var h in fr.Hands) kg += h.P.Kg;
                yield return PWalk(fireXZ, 1.3f, 20f); yield return AllIn(fire); trips++; fed += n - fr.Hands.Count; fedKg += kg; yield return Ticks(10);
                Log($"PLAY {T()} trip {trips}: {n} rounds ({kg:0.0} kg{(n == 1 && kg >= set.armfulRoundKg ? ", a big one: alone" : "")}) into the fire: {Fire()}");
            }
            PStep("2  hold F at the pole's end: rounds off");
            yield return CutSome(set.handsHold);
            PStep("3  F tap each small round: an armful");
            yield return Trip(true); int handsFull = fr.Hands.Count;
            PStep("4  hands full: hold F at the end: the new rounds drop at the feet");
            { int r0 = Rounds(); yield return CutSome(2); cutFull = Rounds() - r0; fullTried = true;
              Log($"PLAY {T()} 4 cut with {handsFull} rounds in the hands: {cutFull} new rounds lying, still {fr.Hands.Count} in the hands"); }
            PStep("5  carry the armful to the fire, X");
            { int n = fr.Hands.Count; float kg = 0f; foreach (var h in fr.Hands) kg += h.P.Kg; yield return PWalk(fireXZ, 1.3f, 20f); yield return AllIn(fire); trips++; fed += n - fr.Hands.Count; fedKg += kg;
              Log($"PLAY {T()} trip {trips}: {n} rounds ({kg:0.0} kg) into the fire: {Fire()}"); }
            PStep("6  the rest of the pole: cut, armfuls, into the fire");
            for (int round = 0; round < 14 && (tr.Has || Rounds() > 0); round++)
            {
                if (tr.Has) yield return CutSome(set.handsHold);
                yield return Trip(false); if (fr.Hands.Count > 0) { Log("PLAY STUCK could not put the armful in"); break; }
                if (!tr.Has && NearestOf(q => q.Kind == "round" && q.P.Cm < 20f, lastCut, 4f) == null) break;
            }
            PStep("the whole pole in the fire"); yield return Ticks(60);
            int leftN = 0; foreach (var l in fr.Wood) if (l.Kind == "round" && l.P.Cm < 20f) leftN++;
            Log($"PLAY END {leftN} pole rounds left lying; {fed} rounds = {fedKg:0.0} kg of the pole's {poleKg:0.0} kg into the fire in {trips} trips (hands hold {set.handsHold}); cut with full hands: {cutFull} round(s) dropped at the feet ({fullTried}); pole left {(tr.Has ? $"{tr.T.Length:0.0} m" : "none")}; fire {Fire()}, clock {O.Clock.Face}");
            pRec = false; Log($"PLAY done in {(Time.time - t0) / 60f:0.0} game min, {(Time.realtimeSinceStartup - r0s) / 60f:0.0} real min, {pFrame} frames");
        }
        // ---- FOREST-1: the stand by the camp ----
        static IEnumerator TakeForest()
        {
            float give = Time.realtimeSinceStartup + 120f; while ((!O || !O.Ready || !F || !F.Ready || F.Trees.Count < 3) && Time.realtimeSinceStartup < give) yield return null;
            var o = O; var fr = F; if (!o || !o.Ready || !fr || !fr.Ready || fr.Trees.Count < 3) { Log("Survival_Fire not ready (or no stand)"); yield break; }
            var v = o.Valley; Keys(); var set = fr.Settings; var b = fr.B; var body = v.Player.transform; sayWas = ""; Time.captureDeltaTime = 1f / 30f;
            System.IO.Directory.CreateDirectory(PlayFrames); foreach (var f0 in System.IO.Directory.GetFiles(PlayFrames)) System.IO.File.Delete(f0);
            pTick = 0; pFrame = 0; pStepWas = null; pEvery = 10; pStill = null; if (!pGrab) { pGrab = fr.gameObject.AddComponent<TrunkPlayGrabber>(); pGrab.OnEnd = PlayEndOfFrame; } pRec = true;
            var main = fr.Fires[0]; var fire = fr.FirePos(main); var fireXZ = new Vector2(fire.x, fire.z);
            float t0 = Time.time, r0s = Time.realtimeSinceStartup; string T() => $"[{(Time.time - t0) / 60f:0.0} min]";
            string Fire() => $"{main.B.Size} {main.B.Kw:0.0} kW, {main.B.WoodKg:0.0} kg in it";
            var pole = fr.Trees[1]; FireScene.FireRig.StandTree thick = null; float td = 1e9f;
            for (int k = 1; k < fr.Trees.Count; k++) { var t = fr.Trees[k]; if (t.Thin) continue; float d = Vector2.Distance(Flat2(t.At), fireXZ); if (d < td) { td = d; thick = t; } }
            Log($"PLAY start: fire {Fire()}, the pole {Vector2.Distance(Flat2(pole.At), fireXZ):0.0} m off ({pole.Dia * 100f:0} cm x {pole.Len:0.0} m), the nearest thick one {td:0.0} m ({thick.Dia * 100f:0} cm x {thick.Len:0.0} m), the far tree {Vector2.Distance(Flat2(fr.TreeAt), fireXZ):0} m");
            PStep("start: the fire burning, the dead-tree stand beside the camp"); yield return Ticks(45);

            PStep("1  feed the fire from the pile");
            for (int k = 0; k < 2; k++) { var l = NearestOf(q => q.Kind == "log" && q.P.Wet <= b.burnWet, fireXZ, 7f); if (l == null) break; bool ok = false; yield return TakeIt(l, r => ok = r); if (!ok) break; }
            { int n = fr.Hands.Count; yield return PWalk(fireXZ, 1.3f, 20f); yield return AllIn(fire); yield return Ticks(60); Log($"PLAY {T()} 1 fed {n} logs: {Fire()}"); }

            PStep("2  walk to the thin pole, hold F: fell it");
            var toP = (Flat2(pole.At) - fireXZ).normalized; float tFell = Time.time;
            yield return PWalk(Flat2(pole.At) - toP * 1.4f, 0.5f, 60f); yield return PFace(pole.At + Vector3.up, 0.6f);
            keys.Add(Key.F); for (int k = 0; k < 30 * 15 && !pole.Down; k++) { Said(); yield return null; } keys.Remove(Key.F); yield return Ticks(10);
            Log($"PLAY {T()} 2 the pole down {pole.Down} after {pole.Chops} blows ({Time.time - tFell:0} s with the walk): {(pole.Rig ? $"{pole.Rig.T.Length:0.0} m, {pole.Rig.T.Kg:0.0} kg" : "no trunk")}");
            if (!pole.Down || !pole.Rig) { Log("PLAY STUCK the pole did not fall"); pRec = false; yield break; }

            PStep("3  F at the pole's end: drag it home whole");
            var tr = pole.Rig; var perp = Vector2.Perpendicular(toP); int stuckN = 0; bool sawStuck = false; float tDrag = Time.time;
            { bool headIn = Vector2.Distance(Flat2(tr.T.Head), fireXZ) <= Vector2.Distance(Flat2(tr.T.Tail), fireXZ);
              var nearE = headIn ? tr.T.Head : tr.T.Tail; var farE = headIn ? tr.T.Tail : tr.T.Head; var outw = (Flat2(nearE) - Flat2(farE)).normalized;
              yield return PWalk(Flat2(nearE) + outw * 0.7f, 0.45f, 40f); yield return PFace(nearE, 0.4f); yield return PTap(Key.F); yield return Ticks(6);
              if (!tr.T.Held) { yield return PWalk(Flat2(nearE) + outw * 0.4f, 0.3f, 15f); yield return PFace(nearE, 0.4f); yield return PTap(Key.F); yield return Ticks(6); } }
            if (!tr.T.Held) { Log($"PLAY STUCK F at the pole's end did not grab it ({tr.EndDistance(body.position, out _):0.0} m); {Cands()}"); pRec = false; yield break; }
            var spotP = fireXZ + perp * 2.2f; keys.Add(Key.W);
            for (int k = 0; k < 30 * 120 && Vector2.Distance(P(body), spotP) > 2f && tr.T.Held; k++)
            { LookToward(new Vector3(spotP.x, body.position.y, spotP.y), 0.3f, 6f); Said(); yield return null; if (tr.Last.State == TrunkState.Stuck) { sawStuck = true; if (++stuckN > 75) break; } else stuckN = 0; }
            keys.Remove(Key.W); yield return Ticks(10);
            Log($"PLAY {T()} 3 dragged the whole pole {Vector2.Distance(P(body), spotP):0.0} m from the spot by the fire in {Time.time - tDrag:0} s; stuck line seen {sawStuck}; the line said \"{fr.LastSay}\"");
            if (tr.T.Held) yield return PTap(Key.F);
            bool poleHome = Vector2.Distance(Flat2(tr.T.Head), fireXZ) < 6f || Vector2.Distance(Flat2(tr.T.Tail), fireXZ) < 6f;

            PStep("4  by the fire: hold F at the pole's end: rounds off");
            int r0 = Rounds(); float tCut = Time.time;
            { var a = Flat2(tr.T.Head); var ax = (Flat2(tr.T.Tail) - a).normalized; var sd = new Vector2(-ax.y, ax.x); if (Vector2.Dot(P(body) - a, sd) < 0f) sd = -sd;
              yield return PWalk(a + ax * 0.3f + sd * 0.9f, 0.3f, 30f); yield return PFace(tr.T.Head, 0.4f);
              string hud = fr.HandsLine; keys.Add(Key.F); for (int k = 0; k < 30 * 30 && Rounds() < r0 + 3 && tr.Has; k++) { Said(); yield return null; } keys.Remove(Key.F); yield return Ticks(10);
              Log($"PLAY {T()} 4 {Rounds() - r0} rounds off in {Time.time - tCut:0} s (hud \"{hud.Replace("\n", " | ")}\"); the pole now {(tr.Has ? $"{tr.T.Length:0.0} m" : "gone")}"); }

            PStep("5  take a pole round, hold F: split it");
            int lg0 = 0; foreach (var l in fr.Wood) if (l.Kind == "log") lg0++;
            { var rd = NearestOf(q => q.Kind == "round" && q.P.Kg < 3f, P(body), 5f);
              if (rd == null) Log("PLAY STUCK no pole round lying near");
              else { bool ok = false; yield return TakeIt(rd, r => ok = r); keys.Add(Key.F);
                     int Logs() { int c = 0; foreach (var l in fr.Wood) if (l.Kind == "log") c++; return c; }
                     for (int k = 0; k < 30 * 12 && Logs() == lg0; k++) { Said(); yield return null; } keys.Remove(Key.F); yield return Ticks(10);
                     int lg1 = 0; foreach (var l in fr.Wood) if (l.Kind == "log") lg1++; Log($"PLAY {T()} 5 split: took {ok}, logs lying {lg0} -> {lg1}, the line said \"{fr.LastSay}\""); } }

            PStep("6  feed: pole wood into the fire");
            // a round goes only into empty hands: one piece at a time, pick it up, carry it, X it in (as he must)
            { int fedN = 0; float kg0 = main.B.WoodKg; var heap = P(body);
              for (int k = 0; k < 4; k++)
              {
                  var l = NearestOf(q => (q.Kind == "log" || q.Kind == "round") && q.P.Kg < 3f, heap, 5f); if (l == null) break;
                  bool ok = false; yield return TakeIt(l, r => ok = r); if (!ok || fr.Hands.Count == 0) { Log($"PLAY {T()} 6 could not take a {l.Kind}"); break; }
                  int n = fr.Hands.Count; yield return PWalk(fireXZ, 1.3f, 20f); yield return AllIn(fire); fedN += n - fr.Hands.Count; yield return Ticks(10);
              }
              yield return Ticks(50); Log($"PLAY {T()} 6 fed {fedN} pieces of pole one by one ({main.B.WoodKg - kg0:+0.0;-0.0} kg in the fire since): {Fire()}"); }

            if (fr.Hands.Count > 0) { Log($"PLAY {T()} 7 hands not empty ({fr.Hands.Count}): X them into the fire first"); yield return PWalk(fireXZ, 1.3f, 30f); yield return AllIn(fire); }
            PStep("7  walk to a thick tree, hold F: fell it");
            var toT = (Flat2(thick.At) - fireXZ).normalized; tFell = Time.time;
            yield return PWalk(Flat2(thick.At) - toT * 1.4f, 0.5f, 60f); yield return PFace(thick.At + Vector3.up, 0.6f);
            keys.Add(Key.F); for (int k = 0; k < 30 * 25 && !thick.Down; k++) { Said(); yield return null; } keys.Remove(Key.F); yield return Ticks(10);
            Log($"PLAY {T()} 7 the thick tree down {thick.Down} after {thick.Chops} blows ({Time.time - tFell:0} s): {(thick.Rig ? $"{thick.Rig.T.Length:0.0} m, {thick.Rig.T.Kg:0} kg" : "no trunk")}; the line said \"{fr.LastSay}\"");
            if (!thick.Down || !thick.Rig) { Log("PLAY STUCK the thick tree did not fall"); pRec = false; yield break; }

            PStep("8  bring one length of it home");
            var th = thick.Rig; float tLen = Time.time; bool lengthHome = false; var spotT = fireXZ - perp * 2.2f;
            for (int tries = 0; tries < 4 && !lengthHome; tries++)
            {
                bool headIn = Vector2.Distance(Flat2(th.T.Head), fireXZ) <= Vector2.Distance(Flat2(th.T.Tail), fireXZ);
                var nearE = headIn ? th.T.Head : th.T.Tail; var farE = headIn ? th.T.Tail : th.T.Head; var outw = (Flat2(nearE) - Flat2(farE)).normalized;
                yield return PWalk(Flat2(nearE) + outw * 0.7f, 0.45f, 60f); yield return PFace(nearE, 0.4f); yield return PTap(Key.F); yield return Ticks(6);
                if (!th.T.Held) { yield return PWalk(Flat2(nearE) + outw * 0.4f, 0.3f, 15f); yield return PFace(nearE, 0.4f); yield return PTap(Key.F); yield return Ticks(6); }
                if (!th.T.Held) { Log($"PLAY STUCK F at the end did not grab it; {Cands()}"); break; }
                keys.Add(Key.W); int st = 0;
                for (int k = 0; k < 30 * 150 && Vector2.Distance(P(body), spotT) > 2f && th.T.Held; k++) { LookToward(new Vector3(spotT.x, body.position.y, spotT.y), 0.3f, 6f); Said(); yield return null; if (th.Last.State == TrunkState.Stuck) { if (++st > 75) break; } else st = 0; }
                keys.Remove(Key.W); yield return Ticks(10);
                float left = Vector2.Distance(P(body), spotT); Log($"PLAY {T()} 8 drag {th.T.Kg:0} kg / {th.T.Length:0.0} m: {left:0.0} m from the spot, the line said \"{fr.LastSay}\"");
                float L = th.CutToM; yield return PTap(Key.F);
                if (left <= 3.5f) { lengthHome = true; Log($"PLAY {T()} 8 one length home: {th.T.Length:0.0} m, {th.T.Kg:0} kg in {Time.time - tLen:0} s"); break; }
                if (L < th.Rules.minPieceM || TrunkRules.TooShortToCutInTwo(th.Rules, th.T.Length)) { Log("PLAY STUCK too heavy and too short to cut in two"); break; }
                // the held end is the head: cut L from it, standing at the side; then drag the head's piece on
                var h = Flat2(th.T.Head); var ax = (Flat2(th.T.Tail) - h).normalized; var sd = new Vector2(-ax.y, ax.x); var cutAt = h + ax * L; if (Vector2.Dot(P(body) - cutAt, sd) < 0f) sd = -sd;
                yield return PWalk(cutAt + sd * 1.0f, 0.15f, 30f); yield return PFace(new Vector3(cutAt.x, th.T.Head.y, cutAt.y), 0.4f);
                string hud = fr.HandsLine; int n0 = Lying(); keys.Add(Key.F); for (int k = 0; k < 30 * 12 && Lying() == n0; k++) { Said(); yield return null; } keys.Remove(Key.F); yield return Ticks(10);
                Log($"PLAY {T()} 8 cut (hud \"{hud.Replace("\n", " | ")}\"): pieces {n0} -> {Lying()}, this one {th.T.Length:0.0} m {th.T.Kg:0} kg");
                if (Lying() == n0) { Log("PLAY STUCK the axe did not cut it in two"); break; }
            }

            PStep(lengthHome ? "home: a length of the thick tree by the fire" : "the length not home"); yield return Ticks(60);
            Log($"PLAY END pole home whole {poleHome}, a thick length home {lengthHome}; fire alive {main.B.Alive}: {Fire()}, clock {O.Clock.Face}");
            pRec = false; Log($"PLAY done in {(Time.time - t0) / 60f:0.0} game min, {(Time.realtimeSinceStartup - r0s) / 60f:0.0} real min, {pFrame} frames");
        }
        // ---- CUT-1: the whole trunk home as lengths ----
        static bool cutNow, stuckStill;
        static Vector2 Flat2(Vector3 q) => new Vector2(q.x, q.z);
        static int Lying() { int n = 0; foreach (var r in TrunkRig.All) if (r && r.Has) n++; return n; }
        static IEnumerator Go(bool play, Vector2 to, float within, float maxS) => play ? PWalk(to, within, maxS) : WalkTo(to, within, maxS, "walk");
        static IEnumerator Look(bool play, Vector3 p, float secs) => play ? PFace(p, secs) : Face(p, secs);
        static IEnumerator Press(bool play, Key k) => play ? PTap(k) : Tap(k);
        static IEnumerator Wait(bool play, int n) => play ? Ticks(n) : Tick(n);
        static IEnumerator HaulHome(Vector2 fireXZ, Vector2 treeXZ, bool play, System.Action<bool> done = null)
        {
            var fr = F; var body = O.Valley.Player.transform; string tag = play ? "PLAY 8" : "CUT";
            var perp = Vector2.Perpendicular((fireXZ - treeXZ).normalized);
            var home = new HashSet<TrunkRig>(); TrunkRig cur = null; float tAll = -1f, dragS = 0f; int inTwo = 0, n = 0; bool ok = false;
            float kg0 = 0f; foreach (var r in TrunkRig.All) if (r && r.Has) kg0 += r.T.Kg;
            for (int tries = 0; tries < 16; tries++)
            {
                if (!cur || !cur.Has || home.Contains(cur))
                {
                    cur = null; float bd = 1e9f;
                    foreach (var r in TrunkRig.All) if (r && r.Has && !home.Contains(r)) { float d = r.Distance(body.position); if (d < bd) { bd = d; cur = r; } }
                }
                if (!cur) { ok = true; break; }
                var tr = cur; // a piece cut on a rise may slide down it: wait till it lies still (a player would)
                for (int k = 0; k < 30 * 10 && (tr.Last.State == TrunkState.Creeping || tr.Last.State == TrunkState.Sliding); k++) { if (play) Said(); yield return null; }
                bool headIn = Vector2.Distance(Flat2(tr.T.Head), fireXZ) <= Vector2.Distance(Flat2(tr.T.Tail), fireXZ);
                var nearE = headIn ? tr.T.Head : tr.T.Tail; var farE = headIn ? tr.T.Tail : tr.T.Head; var outw = (Flat2(nearE) - Flat2(farE)).normalized;
                yield return Go(play, Flat2(nearE) + outw * 0.7f, 0.45f, 60f); yield return Look(play, nearE, 0.4f); yield return Press(play, Key.F); yield return Wait(play, 6);
                if (!tr.T.Held) { Log($"{tag} DIAG grab: {Cands()}"); yield return Go(play, Flat2(nearE) + outw * 0.4f, 0.3f, 15f); yield return Look(play, nearE, 0.4f); yield return Press(play, Key.F); yield return Wait(play, 6); }
                if (!tr.T.Held) { Log($"{tag} STUCK F tap at the end did not grab it ({tr.EndDistance(body.position, out _):0.0} m)"); break; }
                if (tAll < 0f) tAll = Time.time;
                var spot = fireXZ + perp * ((n % 3 - 1) * 1.6f); leg = $"drag home ({tr.T.Kg:0} kg, {tr.T.Length:0.0} m)";
                keys.Add(Key.W); int stuck = 0; float t0d = Time.time;
                for (int k = 0; k < 30 * 150 && Vector2.Distance(P(body), spot) > 3f && tr.T.Held; k++)
                {
                    LookToward(new Vector3(spot.x, body.position.y, spot.y), 0.3f, 6f); if (play) Said(); yield return null;
                    if (tr.Last.State == TrunkState.Stuck) { if (++stuck == 20 && play && !stuckStill) { pStill = "stuck_line"; stuckStill = true; } if (stuck > 75) break; } else stuck = 0;
                }
                keys.Remove(Key.W); yield return Wait(play, 10); dragS += Time.time - t0d;
                float left = Vector2.Distance(P(body), spot);
                Log($"{tag} drag {tr.T.Kg:0} kg / {tr.T.Length:0.0} m: {left:0.0} m from home in {Time.time - t0d:0} s, trunk {tr.Last.Word}; the line said \"{fr.LastSay}\"");
                if (left <= 3.5f) { yield return Press(play, Key.F); home.Add(tr); n++; Log($"{tag} home: piece {n}, {tr.T.Length:0.0} m {tr.T.Kg:0} kg"); continue; }
                float L = tr.CutToM; yield return Press(play, Key.F); // drop it
                if (L < tr.Rules.minPieceM) { Log($"{tag} STUCK too heavy even short"); break; }
                // the held end is the head: cut L from it, standing at the side
                var h = Flat2(tr.T.Head); var ax = (Flat2(tr.T.Tail) - h).normalized; var sd = new Vector2(-ax.y, ax.x); var cutAt = h + ax * L;
                if (Vector2.Dot(P(body) - cutAt, sd) < 0f) sd = -sd;
                if (GE.Survival.Haul.TrunkRules.TooShortToCutInTwo(tr.Rules, tr.T.Length) && L < tr.T.Length - tr.Rules.cutM * 0.5f)
                {
                    // TRUNK9: too short to cut in two (an end is always in reach): rounds off the far end, as the HUD offers; they stay behind
                    var tl = Flat2(tr.T.Tail); var outT = (tl - h).normalized; int r0 = 0; float lenR = tr.T.Length;
                    yield return Go(play, tl + outT * 0.7f, 0.2f, 30f); yield return Look(play, tr.T.Tail, 0.4f);
                    string hudR = fr.HandsLine; keys.Add(Key.F); leg = "F held: rounds off the far end";
                    for (int k = 0; k < 30 * 30 && tr.T.Length > L + 0.05f && !tr.T.Held; k++) { if (Mathf.Abs(tr.T.Length - lenR) > 0.01f) { r0++; lenR = tr.T.Length; } if (play) Said(); yield return null; }
                    keys.Remove(Key.F); yield return Wait(play, 8); if (tr.T.Held) yield return Press(play, Key.F);
                    Log($"{tag} rounds off the far end (\"{hudR.Replace("\n", " | ")}\"): now {tr.T.Length:0.0} m {tr.T.Kg:0} kg, the line said \"{fr.LastSay}\"");
                    if (tr.T.Length > L + 0.4f) { Log($"{tag} STUCK the rounds did not come off"); break; }
                    continue;
                }
                yield return Go(play, cutAt + sd * 1.0f, 0.12f, 30f); var cut3 = new Vector3(cutAt.x, tr.T.Head.y, cutAt.y); yield return Look(play, cut3, 0.4f); // TRUNK9: stand at the length the line named (was 0.3 m loose)
                string hud = fr.HandsLine; int n0 = Lying(); float len0 = tr.T.Length; var hudL = tr.InTwoLengths(body.position); keys.Add(Key.F); leg = "F held: cut it in two";
                for (int k = 0; k < 30 * 10 && Lying() == n0 && Mathf.Abs(tr.T.Length - len0) < 0.01f; k++) { if (play) Said(); yield return null; }
                keys.Remove(Key.F); yield return Wait(play, 8);
                if (Lying() == n0) { Log($"{tag} STUCK the axe did not cut it in two (hud \"{hud}\", {tr.T.Length:0.0} m)"); if (tr.T.Length < len0 - 0.01f) continue; break; }
                { TrunkRig other = null; foreach (var q in TrunkRig.All) if (q && q.Has && q != tr && Vector3.Distance(q.T.Head, tr.T.Tail) < 0.05f) other = q;
                  Log($"{tag} HUD vs cut: said {hudL.x:0.00} + {hudL.y:0.00} m, cut {tr.T.Length:0.00} + {(other ? other.T.Length : -1f):0.00} m; the line said {L:0.0} m"); }
                inTwo++; Log($"{tag} cut in two as told (\"{hud.Replace("\n", " | ")}\"): {tr.T.Length:0.0} m {tr.T.Kg:0} kg + the rest");
            }
            float allS = tAll < 0f ? 0f : Time.time - tAll, kg1 = 0f; foreach (var r in home) kg1 += r.T.Kg;
            Log($"{tag} HAUL all home {ok}: {n} pieces, {kg1:0} of {kg0:0} kg by the fire, {inTwo} cuts in two; {allS:0} s from the first grab (dragging {dragS:0} s, the rest cutting and walking back)");
            done?.Invoke(ok);
        }
        static IEnumerator TakeFell()
        {
            float give = Time.realtimeSinceStartup + 120f; while ((!O || !O.Ready || !F || !F.Ready) && Time.realtimeSinceStartup < give) yield return null;
            var o = O; var fr = F; if (!o || !o.Ready || !fr || !fr.Ready) { Log("Survival_Fire not ready"); yield break; }
            var v = o.Valley; var g = o.Snow.Field.Data; Keys();
            o.Snow.SetWeatherNow(GE.Survival.Snow.WeatherKind.Calm);
            Log($"Dig2Rig on: {(Object.FindAnyObjectByType<GE.Survival.Dig2.Dig2Rig>() is var d && d && d.isActiveAndEnabled)}");
            var fire = fr.FirePos(fr.Fires[0]); var fireXZ = new Vector2(fire.x, fire.z); var tree = fr.TreeAt; var treeXZ = new Vector2(tree.x, tree.z);
            var toFire = (fireXZ - treeXZ).normalized; var standXZ = treeXZ + toFire * 1.6f;
            o.Move.Place(On(g, standXZ), Mathf.Atan2(-toFire.x, -toFire.y) * Mathf.Rad2Deg); yield return Tick(40);

            camAt = Vector3.zero; worstOver = 0f; worstBody = 0f; recording = true; frameN = 0; captions.Clear(); lastCap = ""; Time.captureDeltaTime = 1f / 30f;
            yield return Face(tree + Vector3.up, 0.6f);
            leg = "F held: the axe on the dead tree"; keys.Add(Key.F);
            for (int k = 0; k < 30 * 15 && !fr.TreeDown; k++) yield return Tick();
            keys.Remove(Key.F); Log($"felled: {fr.Chops} blows, tree down {fr.TreeDown}");
            var tr = fr.TrunkNow; if (!tr || !tr.Has) { Log("no trunk after the fell"); yield break; }
            Log($"trunk: {tr.T.Length:0.0} m, {tr.T.Kg:0} kg"); yield return Watch(1.5f, $"down: a {tr.T.Length:0} m trunk, {tr.T.Kg:0} kg");
            if (cutNow)
            {
                cutNow = false; yield return HaulHome(fireXZ, treeXZ, false);
                recording = false; Time.captureDeltaTime = 0f; System.IO.File.WriteAllLines(Frames + "captions.txt", captions);
                var sd = Vector2.Perpendicular(toFire); Shot("cut1_home", fire + new Vector3(sd.x, 0f, sd.y) * 7f + Vector3.up * 4f, fire); yield return Tick(3); yield break;
            }

            // three rounds off the top end (away from the fire), so the butt end by the fire stays clear of logs
            Vector2 Xz(Vector3 q) => new Vector2(q.x, q.z);
            bool headNear = Vector2.Distance(Xz(tr.T.Head), fireXZ) < Vector2.Distance(Xz(tr.T.Tail), fireXZ);
            Vector3 Top() => headNear ? tr.T.Tail : tr.T.Head; Vector3 Butt() => headNear ? tr.T.Head : tr.T.Tail;
            var axis = (Xz(Top()) - Xz(Butt())).normalized; var side = new Vector2(-axis.y, axis.x);
            yield return WalkTo(Xz(Top()) - axis * 0.6f + side * 0.9f, 0.35f, 25f, "to the top end of the trunk");
            yield return Face(Top(), 0.6f);
            yield return HoldCut(3, "F held: three rounds off");
            int cuts = 3; float tAll = -1f, dAll = 0f, dragS = 0f; bool home = false;
            for (int tries = 0; tries < 14; tries++)
            {
                yield return WalkTo(Xz(Butt()) - axis * 0.2f + side * 0.5f, 0.3f, 25f, "to the butt end");
                if (tr.EndDistance(v.Player.transform.position, out _) > 0.8f) yield return WalkTo(Xz(Butt()), 0.5f, 10f, "closer to the butt end");
                yield return Face(Butt(), 0.5f); leg = "F tap: grab the end"; int hands0 = fr.Hands.Count; yield return Tap(Key.F);
                if (!tr.T.Held) { Log($"F tap did not grab the end: end {tr.EndDistance(v.Player.transform.position, out _):0.00} m away, hands {hands0} -> {fr.Hands.Count}"); while (fr.Hands.Count > 0 && fr.LayDown()) { } yield return Tick(4); yield return Tap(Key.F); }
                Log($"grabbed: {tr.T.Held}, trunk {tr.T.Length:0.0} m {tr.T.Kg:0} kg");
                var b = v.Player.transform; float d0 = Vector2.Distance(P(b), fireXZ); int stuck = 0; leg = $"drag home ({tr.T.Kg:0} kg, {tr.T.Length:0.0} m)";
                keys.Add(Key.W);
                float t0d = Time.time; if (tAll < 0f) { tAll = Time.time; dAll = d0; }
                for (int k = 0; k < 30 * 150 && Vector2.Distance(P(b), fireXZ) > 3f && tr.T.Held; k++)
                {
                    LookToward(new Vector3(fireXZ.x, b.position.y, fireXZ.y), 0.3f, 6f); yield return Tick();
                    if (tr.Last.State == TrunkState.Stuck) { if (++stuck > 75) break; } else stuck = 0;
                }
                keys.Remove(Key.W); yield return Tick(10);
                float left = Vector2.Distance(P(b), fireXZ); Log($"drag {tr.T.Kg:0} kg: {d0 - left:0.0} m toward the fire in {Time.time - t0d:0} s, {left:0.0} m left, trunk {tr.Last.Word}; need {tr.Last.NeedN:0} N of {tr.Rules.maxPullN:0} (mu {tr.Last.Mu:0.00} at the head, {tr.Last.AlongDeg:+0.0;-0.0} deg along the pull, ground {tr.T.GroundKg(tr.Rules):0} of {tr.T.Kg:0} kg)");
                dragS += Time.time - t0d; if (left <= 3.5f) { home = true; break; }
                Log($"screen: \"{fr.LastSay}\" (frame {frameN})"); int want = Mathf.Max(1, tr.CutHint);
                yield return Watch(1f, $"stuck: drop it, {want} more round{(want > 1 ? "s" : "")} off"); yield return Tap(Key.F);
                axis = (Xz(Top()) - Xz(Butt())).normalized; side = new Vector2(-axis.y, axis.x);
                yield return WalkTo(Xz(Top()) - axis * 0.6f + side * 0.9f, 0.35f, 25f, "to the top end again");
                yield return Face(Top(), 0.5f); yield return HoldCut(want, $"F held: {want} more round{(want > 1 ? "s" : "")}"); cuts += want;
            }
            float allS = tAll < 0f ? 0f : Time.time - tAll;
            Log($"HAUL home {home}: {tr.T.Kg:0} kg / {tr.T.Length:0.0} m made the last leg; {dAll:0.0} m from the first grab in {allS:0} real s (dragging {dragS:0} s, the rest cutting and walking back) = {dAll / Mathf.Max(1f, allS):0.00} m/s overall, {dAll / Mathf.Max(1f, dragS):0.00} m/s while dragging");
            yield return Tap(Key.F); yield return Watch(2f, "home: dropped by the fire");
            Log($"rounds cut: {cuts}; worst 0.4 s window: the trunk ran {worstOver:0.00} m/s faster than the body; fastest body window {worstBody:0.00} m/s");
            recording = false; Time.captureDeltaTime = 0f;
            System.IO.File.WriteAllLines(Frames + "captions.txt", captions);
            Shot("trunk4_home", fire + new Vector3(side.x, 0f, side.y) * 6f + Vector3.up * 3f, tr.T.Centre);
            Shot("trunk4_logs", tree + new Vector3(side.x, 0f, side.y) * 5f + Vector3.up * 3f, tree);
            yield return Tick(3);
        }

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
            o.InputOn = true; o.FixedValley.Input.enabled = true; CursorGate.Driven = true;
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
    // the end-of-frame hook for the gate run's screen grabs (added at run time)
    public sealed class TrunkPlayGrabber : MonoBehaviour
    {
        public System.Action OnEnd;
        void OnEnable() => StartCoroutine(Loop());
        System.Collections.IEnumerator Loop() { var w = new WaitForEndOfFrame(); while (true) { yield return w; OnEnd?.Invoke(); } }
    }
}
