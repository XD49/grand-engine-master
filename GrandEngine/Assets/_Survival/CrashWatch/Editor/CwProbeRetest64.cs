using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace GE.Survival.CrashWatch.EditorTools
{
    // OFFICE-RETEST-5 part 2, on survival/sleeper-1 @ 3427b01ba (the Lead, 12-26). An office test, not a gate. Bugs only.
    // CW63_MODE "v2": the window pass on one seed:
    //   e  the first-start black (seconds, "ready" at the lift), no input
    //   c  the beam from the wake spot (no brightening), how much of it is in the frame; RIFLE near the hull (stills from 9 m in)
    //   f  the hull camera: one still at his hull place facing the fire
    //   d  dragging a tree beside two light pieces: no "F take" prompt; the prompt back once he lets go
    //   a  every key, every mouse button, the wheel and the mouse turn, from the first frame of the fall until he wakes (death 1);
    //      Alt+F5 (death 3), Alt+F9 (death 4), Alt+R (death 5) in the fall
    //   b  in the black: after death 1 W/A/S/D one by one and the mouse moved; after death 2 no input; Alt+R alive with and without input
    // The keys and mouse here come from the test's OWN keyboard and mouse devices (In64), as full state events queued to the input system
    // (InputSystem.QueueStateEvent), the same road a real keyboard's events take; the game's switch (CrashWatchRestart.KeysDead) rewrites them there.
    // Every frame the test reads its own devices back after the input system has taken the event: "read down" is what the game could see.
    public static partial class CwProbe
    {
        static string Game64 => System.Environment.GetEnvironmentVariable("CW63_GAME") ?? "3427b01ba";

        // ===== the test's own keyboard and mouse =====
        static class In64
        {
            public static Keyboard Kb; public static Mouse Ms; public static readonly HashSet<Key> Down = new HashSet<Key>();
            public static ushort Buttons; public static Vector2 Delta, Scroll; public static bool On;
            public static void Begin()
            {
                GateInput.End();
                InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
                InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
                if (Kb == null) { Kb = InputSystem.AddDevice<Keyboard>("Office64Keyboard"); Ms = InputSystem.AddDevice<Mouse>("Office64Mouse"); }
                Clear(); On = true; EditorApplication.update -= Tick; EditorApplication.update += Tick;
            }
            public static void End() { Clear(); Tick(); On = false; EditorApplication.update -= Tick; if (Kb != null) InputSystem.RemoveDevice(Kb); if (Ms != null) InputSystem.RemoveDevice(Ms); Kb = null; Ms = null; GateInput.Begin(); }
            public static void Clear() { Down.Clear(); Buttons = 0; Delta = Vector2.zero; Scroll = Vector2.zero; }
            public static void Tick()
            {
                if (Kb == null || !EditorApplication.isPlaying) return; Kb.MakeCurrent(); Ms.MakeCurrent();
                InputSystem.QueueStateEvent(Kb, new KeyboardState(Down.ToArray()));
                InputSystem.QueueStateEvent(Ms, new MouseState { position = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f), delta = Delta, scroll = Scroll, buttons = Buttons });
            }
        }
        static readonly Key[] live64 = { Key.LeftAlt, Key.RightAlt, Key.R, Key.F5, Key.F9 };
        static readonly Key[] move64 = { Key.W, Key.A, Key.S, Key.D };
        static Key[] all64;
        static Key[] All64() => all64 ?? (all64 = System.Enum.GetValues(typeof(Key)).Cast<Key>().Where(k => k != Key.None && k != Key.IMESelected && (int)k <= (int)Key.F12 && !live64.Contains(k) && !move64.Contains(k)).Distinct().ToArray());

        // what the input system holds on the test's devices now (after the game's switch)
        // NOTE: read from the editor's update, the devices show the editor's own state buffer, not the game's: this count stays 0 even when the keys act (seed 1, alive). Judge by what changed in the game.
        class Read64 { public int frames, keysSent, keysRead, btnSent, btnRead, moveSent, moveRead, wheelSent, wheelRead; public HashSet<Key> through = new HashSet<Key>(); }
        static void Count64(Read64 r)
        {
            if (In64.Kb == null) return; r.frames++;
            foreach (var k in In64.Down) { r.keysSent++; if (In64.Kb[k].isPressed) { r.keysRead++; r.through.Add(k); } }
            if (In64.Buttons != 0) { r.btnSent++; if (In64.Ms.leftButton.isPressed || In64.Ms.rightButton.isPressed || In64.Ms.middleButton.isPressed) r.btnRead++; }
            if (In64.Delta != Vector2.zero) { r.moveSent++; if (In64.Ms.delta.ReadValue() != Vector2.zero) r.moveRead++; }
            if (In64.Scroll != Vector2.zero) { r.wheelSent++; if (In64.Ms.scroll.ReadValue() != Vector2.zero) r.wheelRead++; }
        }
        static string Says64(Read64 r) => $"{r.frames} frames: keys sent {r.keysSent} key-frames, READ DOWN {r.keysRead}{(r.through.Count > 0 ? " (" + string.Join(" ", r.through.Take(30)) + ")" : "")}; mouse buttons sent {r.btnSent} frames, read {r.btnRead}; mouse moved {r.moveSent} frames, read {r.moveRead}; wheel {r.wheelSent} frames, read {r.wheelRead}";

        // every key (but Alt, R, F5, F9) and every mouse button pressed and let go every 0.25 s, the wheel turned, the mouse moved each frame,
        // and W, A, S, D one at a time (0.5 s each); move only: W/A/S/D and the mouse
        // after he wakes the game's own P (pause, PlayLog) and Escape are left out: seed 1's first v2 run paused there and stood still
        static bool after64;
        // the first start's lift place (no input there, so where he stands 3 s after the lift); every later lift is given against it
        static Vector3 firstLift64; static bool hasFirst64;
        static string Lift64() { var tt = T; if (!tt || !tt.Player) return "no body"; var p = tt.Player.transform.position; if (!hasFirst64) return $"at the lift ({p.x:0.00}, {p.z:0.00})"; var dd = p - firstLift64; return $"AT THE LIFT ({p.x:0.00}, {p.z:0.00}): from the first start's lift place ({firstLift64.x:0.00}, {firstLift64.z:0.00}) {Flat(dd).magnitude:0.00} m: {Mathf.Abs(dd.z):0.00} m {(dd.z >= 0 ? "north" : "south")}, {Mathf.Abs(dd.x):0.00} m {(dd.x >= 0 ? "east" : "west")}"; }
        static void Storm64(float t, bool every)
        {
            int i = Mathf.FloorToInt(t / 0.25f); In64.Down.Clear();
            if (every && i % 2 == 0) foreach (var k in All64()) if (!(after64 && (k == Key.P || k == Key.Escape))) In64.Down.Add(k);
            In64.Down.Add(move64[(i / 2) % 4]);
            In64.Buttons = (ushort)(every && i % 2 == 0 ? 7 : 0); In64.Delta = new Vector2(5f, 1f); In64.Scroll = every ? new Vector2(0f, i % 2 == 0 ? 120f : -120f) : Vector2.zero;
        }

        static ColdBody Body64() => Object.FindAnyObjectByType<ColdBody>();
        static string St64()
        {
            var W0 = W; var inv = Object.FindAnyObjectByType<LoopInventory>(); var p = T && T.Player ? T.Player.transform.position : Vector3.zero; var c = T ? T.Camera : null;
            string pack = inv && inv.Inv != null ? string.Join(" ", inv.Inv.Slots.Select((s, i) => s.Empty ? null : $"{i + 1}:{s.Id}x{s.Count}").Where(x => x != null)) : "-";
            return $"pack [{pack}], selected {(inv && inv.Inv != null ? inv.Inv.Selected : -9)}, hands [{(W0 != null ? string.Join(", ", W0.Hands.Select(h => h.Name)) : "")}], dragged {(W0 != null && W0.Dragged != null ? W0.Dragged.Name : "none")}, at ({p.x:0.00}, {p.y:0.00}, {p.z:0.00}), yaw {(c ? c.Yaw : 0f):0.0}, pitch {(c ? c.Pitch : 0f):0.0}";
        }
        static string Flags64() => $"dying {(Body64() ? Body64().Dying : false)}, the death line {CrashWatchDeath.Down}, stopped {CrashWatchDeath.Stopped}, black {CrashWatchRestart.BlackUp}, KeysDead {CrashWatchRestart.KeysDead}, dropped events {CrashWatchRestart.KeysDropped}, timeScale {Time.timeScale:0.0}";

        // ===== the HUD's prompt, read from the game's HUD (GE.Survival.Hud.GameHud.State) by reflection: the office assembly does not reference it =====
        static string Prompt64()
        {
            var t = System.AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType("GE.Survival.Hud.GameHud")).FirstOrDefault(x => x != null); if (t == null) return "(no HUD type)";
            var h = Object.FindAnyObjectByType(t); if (!h) return "(no HUD)";
            var st = t.GetField("State")?.GetValue(h); if (st == null) return "(no HUD state)";
            var k = st.GetType().GetField("PromptKey")?.GetValue(st) as string; var w = st.GetType().GetField("PromptWord")?.GetValue(st) as string;
            return k == null && string.IsNullOrEmpty(w) ? "(no prompt)" : $"[{k ?? "-"}] {w}";
        }

        // ===== the beam: how much of its length is drawn inside the frame (50 points along it, in front of the camera and inside the view) =====
        static string BeamIn64(Camera c)
        {
            var g = GameObject.Find("drop beam (stand-in)"); var lr = g ? g.GetComponent<LineRenderer>() : null; if (!lr || !c) return "the beam NOT FOUND";
            Vector3 a = lr.GetPosition(0), b = lr.GetPosition(1); int inF = 0, n = 50; float yMin = 1e9f, yMax = -1e9f;
            for (int i = 0; i <= n; i++) { var v = c.WorldToViewportPoint(Vector3.Lerp(a, b, i / (float)n)); if (v.z > 0f && v.x >= 0f && v.x <= 1f && v.y >= 0f && v.y <= 1f) { inF++; yMin = Mathf.Min(yMin, v.y); yMax = Mathf.Max(yMax, v.y); } }
            return $"the beam {Vector3.Distance(a, b):0.0} m long: {inF * 100 / (n + 1)}% of its length inside the frame{(inF > 0 ? $", from {yMin * 100f:0}% to {yMax * 100f:0}% of the frame's height (0 the bottom)" : "")}";
        }

        // ===== one death: the warmth 0 and health 3 FORCED; `during` runs every frame from the first frame of the fall until he wakes =====
        class Death64 { public string name; public float fallS, lineS, blackS, readyS; public string s0, sFall, sWake; public Read64 rFall = new Read64(), rBlack = new Read64(), rAfter = new Read64(); public Black63 b = new Black63(); public float afterWalk, afterTurn; public string lift = "(no lift)"; public int restarts; public List<string> lines = new List<string>(); }
        static IEnumerator Die64(string name, System.Action<float, Death64> during, bool proofAfter)
        {
            var d = new Death64 { name = name }; var cb = Body64(); if (!cb) { Say($"  {name}: no body"); yield break; }
            hold63 = false; int n0 = CrashWatchRestart.Count;
            cb.Warmth = 0f; cb.Health = 3f; Say($"  {name}: FORCED: the hold let go, his warmth set to 0 and his health to 3, and his warmth kept at 0 every frame until the fall begins (the fire beside the wake spot warmed him back on seed 1), so that he falls here (what kills him is not a finding)");
            float tw = Time.realtimeSinceStartup; while (!(cb && cb.Dying) && !CrashWatchDeath.Down && Time.realtimeSinceStartup - tw < 120f) { if (cb) { cb.Warmth = 0f; if (cb.Health > 3f) cb.Health = 3f; } yield return null; }
            if (!(cb && cb.Dying) && !CrashWatchDeath.Down) { Say($"  {name}: he did not start to fall in 120 s"); hold63 = true; yield break; }
            // the first frame of the fall
            float t0 = Time.realtimeSinceStartup; int f0 = Time.frameCount; d.s0 = St64(); logs63.Clear(); keepLogs63 = true;
            Say($"  {name}: HE STARTS TO FALL at frame {f0}, {t0 - tw:0.0} real s after the force; {Flags64()}; {d.s0}");
            Object bodyRef = null, camRef = null; Vector3 last = Vector3.zero; float lastYaw = 0f; bool wasBlack = false, wasLine = false; float tReady = -1f;
            while (Time.realtimeSinceStartup - t0 < 150f)
            {
                float t = Time.realtimeSinceStartup - t0; during?.Invoke(t, d); yield return null; t = Time.realtimeSinceStartup - t0;
                bool black = CrashWatchRestart.BlackUp, dead = CrashWatchRestart.KeysDead;
                if (!wasLine && CrashWatchDeath.Down) { wasLine = true; d.lineS = t; }
                if (!black && !wasBlack) { Count64(d.rFall); d.sFall = St64(); }
                else if (black) { if (!wasBlack) { wasBlack = true; d.blackS = t; } Count64(d.rBlack);
                    var tt = T; var body = tt ? tt.Player : null; var cam = tt ? tt.Camera : null;
                    if (body) { var p = body.transform.position; if (body != bodyRef) { bodyRef = body; d.b.bodies++; last = p; if (!d.b.any) { d.b.first = p; d.b.any = true; } } else { float m = Flat(p - last).magnitude; if (m >= 1f) { d.b.setDown += m; d.b.sets++; } else d.b.walked += m; last = p; } d.b.last = p; }
                    if (cam) { if (cam != camRef) { camRef = cam; d.b.cams++; lastYaw = cam.Yaw; } else { float dy = Mathf.DeltaAngle(lastYaw, cam.Yaw); d.b.turned += Mathf.Abs(dy); d.b.net += dy; lastYaw = cam.Yaw; } }
                    d.b.frames++; }
                if (wasBlack && !black && !dead) { tReady = t; d.lift = Lift64(); break; }
            }
            keepLogs63 = false; d.lines.AddRange(logs63); d.readyS = tReady; d.restarts = CrashWatchRestart.Count - n0;
            // after he wakes: the same input for 1 s more (the proof that it gets through again), then nothing
            if (tReady > 0f && proofAfter)
            {
                var tt = T; var p0 = tt && tt.Player ? tt.Player.transform.position : Vector3.zero; float y0 = tt && tt.Camera ? tt.Camera.Yaw : 0f; float ta = Time.realtimeSinceStartup;
                after64 = true; while (Time.realtimeSinceStartup - ta < 1f) { during?.Invoke(Time.realtimeSinceStartup - t0, d); yield return null; Count64(d.rAfter); } after64 = false;
                tt = T; d.afterWalk = tt && tt.Player ? Flat(tt.Player.transform.position - p0).magnitude : -1f; d.afterTurn = tt && tt.Camera ? Mathf.Abs(Mathf.DeltaAngle(y0, tt.Camera.Yaw)) : -1f;
            }
            if (In64.On) { In64.Clear(); }
            d.sWake = St64();
            Say($"  {name}: the death line came {d.lineS:0.00} real s after the fall began; the black {d.blackS:0.00} s; awake and keys live again {(tReady > 0 ? tReady.ToString("0.00") + " s" : "NOT within 150 s")}; restarts {d.restarts}; the game: took {CrashWatchRestart.LastTookS:0.0} s to load, black held {CrashWatchRestart.LastHeldS:0.0} s more (ready {CrashWatchRestart.LastHeldOk}), why '{CrashWatchRestart.LastWhy}'");
            Say($"  {name}: AT THE FALL'S FIRST FRAME: {d.s0}");
            Say($"  {name}: AT THE LAST FRAME BEFORE THE BLACK: {d.sFall}");
            Say($"  {name}: input in the fall (before the black): {Says64(d.rFall)}");
            Say($"  {name}: input in the black: {Says64(d.rBlack)}");
            Say($"  {name}: IN THE BLACK: walked {d.b.walked:0.00} m (frames under 1 m added up), set down by the game {d.b.sets} times ({d.b.setDown:0.0} m), bodies {d.b.bodies}, cameras {d.b.cams}; THE VIEW TURNED {d.b.turned:0.0} deg (net {d.b.net:0.0}); {d.b.frames} frames");
            Say($"  {name}: {d.lift}");
            if (proofAfter) Say($"  {name}: AFTER HE WOKE, the same input 1 s (but P and Escape): {Says64(d.rAfter)}; walked {d.afterWalk:0.00} m, turned {d.afterTurn:0.0} deg");
            Say($"  {name}: after he woke: {St64()}");
            Say($"  {name}: the game's log lines from the fall to the wake ({d.lines.Count}): {string.Join(" / ", d.lines.Take(40))}");
            yield return Settle55(60f); yield return Seconds(1.5f); hold63 = true;
        }

        // the proof, alive: the test's keys and mouse get through and act
        static IEnumerator Proof64(string when)
        {
            In64.Begin(); var r = new Read64(); var inv = Object.FindAnyObjectByType<LoopInventory>(); int sel0 = inv && inv.Inv != null ? inv.Inv.Selected : -9;
            var p0 = T.Player.transform.position; float y0 = T.Camera.Yaw;
            In64.Down.Add(Key.Digit2); for (int i = 0; i < 4; i++) { yield return null; Count64(r); } In64.Down.Remove(Key.Digit2); for (int i = 0; i < 4; i++) yield return null;
            int sel1 = inv && inv.Inv != null ? inv.Inv.Selected : -9;
            float t = Time.realtimeSinceStartup; In64.Down.Add(Key.W); In64.Delta = new Vector2(5f, 0f); while (Time.realtimeSinceStartup - t < 0.6f) { yield return null; Count64(r); }
            In64.Clear(); for (int i = 0; i < 6; i++) yield return null;
            Say($"  PROOF {when}: the test's own devices: 2 tapped: selected {sel0} -> {sel1}; W held 0.6 s and the mouse moved: walked {Flat(T.Player.transform.position - p0).magnitude:0.00} m, the view turned {Mathf.Abs(Mathf.DeltaAngle(y0, T.Camera.Yaw)):0.0} deg; read back: {Says64(r)}");
        }

        static IEnumerator AltKey64(Key k) { In64.Down.Add(Key.LeftAlt); yield return null; yield return null; In64.Down.Add(k); for (int i = 0; i < 4; i++) yield return null; In64.Down.Remove(k); yield return null; In64.Down.Remove(Key.LeftAlt); yield return null; }

        static IEnumerator Run64()
        {
            string baseDir = Path.GetFullPath(Path.Combine(Application.dataPath, $"../../reports/office/retest-5/{Game64}/seed{seed}/")); dir55 = baseDir; Directory.CreateDirectory(dir55); File.WriteAllText(dir55 + "stills.txt", ""); shots55 = 0; notDone55.Clear();
            Application.logMessageReceived -= Log63; Application.logMessageReceived += Log63;
            EditorApplication.update -= Hold63; EditorApplication.update += Hold63; hold63 = false;
            Say($"=== OFFICE-RETEST-5 part 2, seed {seed}, game {Game64}: scripted input events, NOT a hand play; the first Play by the director's menu ===");
            // e: the first start, no input
            yield return First63("first_play", false);
            if (T && T.Player) { firstLift64 = T.Player.transform.position; hasFirst64 = true; Say($"  b: the first start's lift place (no input, 3 s after the lift): ({firstLift64.x:0.00}, {firstLift64.z:0.00})"); }
            yield return Settle55(120f); yield return Up6();
            { float t = Time.time; while ((CrashWatchPatrol.I == null || (!CrashWatchPatrol.I.RifleLies && !CrashWatchPatrol.I.HasRifle)) && Time.time - t < 30f) yield return null; }
            var r = CrashWatchRig.I; var pl = T.Player.transform; var cam = T.Camera; var pat = CrashWatchPatrol.I; GateInput.Begin(); yield return GateInput.Click(); yield return Seconds(0.3f);
            Say($"  start: {State55()}; {Pos63()}, {Flat(pl.position - r.SpawnAt).magnitude:0.0} m from the wake spot; the clock {O.Clock.Face}");
            hold63 = true; Say("  FORCED from here on, except in the deaths: his warmth and health held at 100 every frame");

            // c: the beam from the wake spot, then RIFLE near the hull
            if (pat && pat.RifleLies)
            {
                var ra = pat.RifleAt; var look = ra + Vector3.up * 0.5f; int hr = Mathf.FloorToInt(O.Clock.HourNow);
                Say($"  c: the clock {O.Clock.Face} ({(hr >= 19 || hr < 6 ? "night" : "DAY: not forced")}); the rifle at ({ra.x:0.0}, {ra.z:0.0}), {Flat(ra - pl.position).magnitude:0.0} m; the hull fire {Flat(r.HullFireAt - ra).magnitude:0.0} m from the rifle");
                // his own view first, as he wakes (not turned)
                yield return Snap63("c_wake_as_he_wakes", $"c: from the wake spot, his view as it is (not turned); {BeamIn64(cam.Cam)}");
                yield return GateInput.LookAt(cam, look, 1.0f, 200); yield return Seconds(0.4f);
                yield return AtPhase63(0.75f); yield return Snap63("c_wake_weakest", $"c: from the wake spot turned to the rifle, the pulse's weakest; {BeamIn64(cam.Cam)}");
                yield return AtPhase63(0.25f); yield return Snap63("c_wake_brightest", $"c: from the wake spot turned to the rifle, the pulse's brightest; {BeamIn64(cam.Cam)}");
                var way = r.WayOnFoot(pl.position, ra); if (way == null || way.Count < 2) way = new List<Vector3> { pl.position, ra };
                var marks = new List<Vector3>(); float acc = 0f, next = 3f; for (int k = 1; k < way.Count; k++) { float dd = Flat(way[k] - way[k - 1]).magnitude; while (acc + dd >= next) { marks.Add(Vector3.Lerp(way[k - 1], way[k], (next - acc) / Mathf.Max(0.01f, dd))); next += 3f; } acc += dd; }
                foreach (var m in marks)
                {
                    if (Flat(m - ra).magnitude > 9.5f) continue; if (Flat(m - ra).magnitude < 1.2f) break;
                    yield return GoF55(m, 0.6f, 40f); Release55(); yield return Seconds(0.3f); yield return GateInput.LookAt(cam, look, 1.0f, 200); yield return Seconds(0.3f);
                    float dist = Flat(ra - pl.position).magnitude; yield return Snap63($"c_RIFLE_{dist:00.0}m", $"c: RIFLE near the hull, {dist:0.0} m from the rifle; the prompt {Prompt64()}");
                }
                yield return GoF55(ra, 1.3f, 30f); Release55(); yield return GateInput.LookAt(cam, ra, 1.0f, 200); yield return Seconds(0.5f);
                yield return Snap63($"c_RIFLE_close_{Flat(ra - pl.position).magnitude:0.0}m", $"c: close to the rifle, looking at it; the prompt {Prompt64()}");
                // F at the rifle: does the prompt show, and does he take it
                for (int fi = 1; fi <= 2 && pat.RifleLies; fi++)
                {
                    var aim = fi == 1 ? ra + Vector3.up * 0.1f : ra; yield return GateInput.LookAt(cam, aim, 1.0f, 200); yield return Seconds(0.4f);
                    string pr = Prompt64(); string before = St64(); yield return Snap63($"c_rifle_F_try{fi}", $"c: F at the rifle, try {fi}, {Flat(ra - pl.position).magnitude:0.0} m, the prompt {pr}");
                    yield return GateInput.Tap(Key.F); yield return Seconds(0.8f);
                    Say($"  c: F at the rifle, try {fi} ({Flat(ra - pl.position).magnitude:0.0} m, looking {(fi == 1 ? "just above it" : "at it")}): the prompt before F {pr}; {(pat.HasRifle ? "HE TOOK IT" : pat.RifleLies ? "it still lies" : "it lies no more, he does not hold it")}; before {before}; after {St64()}; the line '{(W != null ? W.LastSay : "")}'");
                }
            }
            else Say($"  c: the rifle does not lie: has it {(pat ? pat.HasRifle : false)}");

            // f: the hull camera, one still at his hull place facing the fire
            {
                var hb = r.HullBodyAt; yield return Way55(hb, 0.7f, 90f); Release55(); yield return Seconds(0.5f);
                yield return GateInput.LookAt(cam, r.HullFireAt + Vector3.up * 0.3f, 1.0f, 200); yield return Seconds(0.5f);
                var cc = cam.Cam; float headD = Vector3.Distance(cc.transform.position, pl.position + Vector3.up * 1.6f);
                yield return Snap55("f_hull_camera_facing_fire", $"f: at his hull place, {Flat(pl.position - hb).magnitude:0.0} m from it, facing the hull fire ({Flat(r.HullFireAt - pl.position).magnitude:0.0} m); the camera {headD:0.00} m from his head, near clip {cc.nearClipPlane:0.00} m");
            }

            // d: dragging a tree beside two light pieces
            {
                var W0 = W; var pcs = W0.W.Pieces.Where(q => q != null && !q.Held && !q.AnyHot && !q.Fixed).ToList();
                // a loose tree he can only drag, with two light pieces within 8 m of it; the nearest such to him
                var trunk = pcs.Where(q => W0.DragOnly(q) && pcs.Count(l => !W0.DragOnly(l) && l.Kg < 3f && Flat(l.Mid - q.Mid).magnitude < 8f) >= 2).OrderBy(q => Flat(q.Mid - pl.position).sqrMagnitude).FirstOrDefault();
                Say($"  d: pieces he can only drag, loose: {pcs.Count(q => W0.DragOnly(q))}; of them with two light pieces within 8 m: {pcs.Count(q => W0.DragOnly(q) && pcs.Count(l => !W0.DragOnly(l) && l.Kg < 3f && Flat(l.Mid - q.Mid).magnitude < 8f) >= 2)}");
                // none beside two light pieces: take the nearest loose tree and drag it over to them (as a player can)
                if (trunk == null) { trunk = pcs.Where(q => W0.DragOnly(q)).OrderBy(q => Flat(q.Mid - pl.position).sqrMagnitude).FirstOrDefault(); if (trunk != null) Say($"  d: no tree lies beside two light pieces; he drags the nearest loose tree over to them"); }
                if (trunk == null) Say("  d: NO piece he can only drag (a tree) in the world: not tested");
                else
                {
                    var lights = pcs.Where(q => !W0.DragOnly(q) && q.Kg < 3f).OrderBy(q => Flat(q.Mid - trunk.Mid).sqrMagnitude).ToList();
                    var end = Flat(trunk.A - pl.position).sqrMagnitude < Flat(trunk.B - pl.position).sqrMagnitude ? trunk.A : trunk.B;
                    Say($"  d: the tree '{trunk.Name}' ({trunk.Kind}, {trunk.Kg:0} kg) at ({trunk.Mid.x:0.0}, {trunk.Mid.z:0.0}); light pieces: {string.Join(", ", lights.Take(4).Select(q => $"'{q.Name}' {q.Kg:0.0} kg at ({q.Mid.x:0.0}, {q.Mid.z:0.0})"))}");
                    var other = end == trunk.A ? trunk.B : trunk.A; var grip = end + (other - end).normalized * 0.4f;
                    yield return Way55(end, 0.9f, 120f); Release55(); yield return GateInput.LookAt(cam, grip, 1.0f, 200); yield return Seconds(0.3f);
                    Say($"  d: at the tree's end, {Flat(end - pl.position).magnitude:0.0} m from it; aimed '{(W0.Aimed != null ? W0.Aimed.Name : "nothing")}'; the prompt {Prompt64()}");
                    yield return GateInput.Tap(Key.F); yield return Seconds(0.6f);
                    Say($"  d: F at the tree's end: dragged {(W0.Dragged != null ? W0.Dragged.Name : "NOTHING")}; the line '{W0.LastSay}'");
                    if (W0.Dragged != null && lights.Count >= 2)
                    {
                        // drag it to beside the light pieces
                        var mid = (lights[0].Mid + lights[1].Mid) * 0.5f; var stand = mid + Flat(pl.position - mid).normalized * 1.0f;
                        float td = Time.time; var pd = pl.position; yield return Way55(stand, 1.0f, 180f); Release55(); yield return Seconds(0.5f);
                        Say($"  d: the drag walk on the game's way: {Time.time - td:0.0} s, {Flat(pl.position - pd).magnitude:0.0} m from where he took it; the walker's word '{go30Why}'");
                        Say($"  d: dragging, he stands {Flat(lights[0].Mid - pl.position).magnitude:0.0} m and {Flat(lights[1].Mid - pl.position).magnitude:0.0} m from the two light pieces; dragged {(W0.Dragged != null ? W0.Dragged.Name : "nothing")}");
                        int k = 0; foreach (var q in lights.Take(3))
                        {
                            k++; yield return GateInput.LookAt(cam, q.Mid, 1.0f, 200); yield return Seconds(0.4f); string seen = ""; var seenSet = new HashSet<string>();
                            for (int i = 0; i < 30; i++) { seenSet.Add(Prompt64()); yield return null; } seen = string.Join(" | ", seenSet);
                            Say($"  d: DRAGGING, looking at '{q.Name}' ({Flat(q.Mid - pl.position).magnitude:0.0} m): aimed '{(W0.Aimed != null ? W0.Aimed.Name : "nothing")}'; the prompts in 30 frames: {seen}");
                            yield return Snap55($"d_dragging_look{k}", $"d: dragging the tree, looking at the light piece '{q.Name}'; aimed '{(W0.Aimed != null ? W0.Aimed.Name : "nothing")}'; the prompt {Prompt64()}");
                        }
                        yield return GateInput.Tap(Key.Q); yield return Seconds(0.6f);
                        Say($"  d: Q: dragged {(W0.Dragged != null ? W0.Dragged.Name : "nothing")}; the line '{W0.LastSay}'");
                        if (W0.Dragged != null) { yield return GateInput.Tap(Key.F); yield return Seconds(0.6f); Say($"  d: F: dragged {(W0.Dragged != null ? W0.Dragged.Name : "nothing")}; the line '{W0.LastSay}'"); }
                        yield return GateInput.LookAt(cam, lights[0].Mid, 1.0f, 200); yield return Seconds(0.4f);
                        { var seenSet = new HashSet<string>(); for (int i = 0; i < 30; i++) { seenSet.Add(Prompt64()); yield return null; }
                          Say($"  d: LET GO, looking at '{lights[0].Name}': aimed '{(W0.Aimed != null ? W0.Aimed.Name : "nothing")}'; the prompts in 30 frames: {string.Join(" | ", seenSet)}"); }
                        yield return Snap55("d_let_go_look", $"d: after letting go, looking at '{lights[0].Name}'; the prompt {Prompt64()}");
                    }
                    else Say($"  d: not tested further: {(W0.Dragged == null ? "he is not dragging" : "fewer than two light pieces")}");
                }
            }

            // a + b: the deaths
            yield return Proof64("alive, before death 1");
            yield return Die64("death 1 (every key, mouse buttons, wheel, mouse moved; W/A/S/D one by one, from the fall's first frame until he wakes)", (t, d) => Storm64(t, true), true);
            yield return Proof64("alive, after death 1");
            yield return Die64("death 2 (no input at all)", null, false);
            yield return Proof64("alive, after death 2");
            { string save = GE.Survival.One.OneSave.Path; Say($"  death 3: the debug save file {(File.Exists(save) ? "exists" : "does not exist")} before; the runner keeps a copy of the old one and puts it back after the run"); }
            yield return Die64("death 3 (Alt+F5, 0.5 s into the fall)", (t, d) => { if (t > 0.5f && t < 0.6f && !d.name.EndsWith("*")) { d.name += "*"; EditorCoroutine64(AltKey64(Key.F5)); } }, false);
            yield return Die64("death 4 (Alt+F9, 0.5 s into the fall)", (t, d) => { if (t > 0.5f && t < 0.6f && !d.name.EndsWith("*")) { d.name += "*"; EditorCoroutine64(AltKey64(Key.F9)); } }, false);
            yield return Die64("death 5 (Alt+R, 0.5 s into the fall)", (t, d) => { if (t > 0.5f && t < 0.6f && !d.name.EndsWith("*")) { d.name += "*"; EditorCoroutine64(AltKey64(Key.R)); } }, false);

            // b: Alt+R alive, with W/A/S/D + mouse, then with nothing
            foreach (bool withInput in new[] { true, false })
            {
                yield return Settle55(60f); yield return Seconds(1.5f); In64.Begin(); int n1 = CrashWatchRestart.Count;
                yield return AltKey64(Key.R);
                var bA = new Black63(); var rd = new Read64(); float tb = Time.realtimeSinceStartup; float tw = tb; while (!CrashWatchRestart.BlackUp && Time.realtimeSinceStartup - tw < 20f) { if (withInput) Storm64(Time.realtimeSinceStartup - tb, false); yield return null; }
                Object bodyRef = null, camRef = null; Vector3 last = Vector3.zero; float lastYaw = 0f; float tReady = -1f; string liftA = "(no lift)";
                while (Time.realtimeSinceStartup - tb < 150f)
                {
                    if (withInput) Storm64(Time.realtimeSinceStartup - tb, false); yield return null;
                    if (CrashWatchRestart.BlackUp) { Count64(rd); var tt = T; var body = tt ? tt.Player : null; var c2 = tt ? tt.Camera : null;
                        if (body) { var p = body.transform.position; if (body != bodyRef) { bodyRef = body; bA.bodies++; last = p; } else { float m = Flat(p - last).magnitude; if (m >= 1f) { bA.setDown += m; bA.sets++; } else bA.walked += m; last = p; } }
                        if (c2) { if (c2 != camRef) { camRef = c2; bA.cams++; lastYaw = c2.Yaw; } else { float dy = Mathf.DeltaAngle(lastYaw, c2.Yaw); bA.turned += Mathf.Abs(dy); bA.net += dy; lastYaw = c2.Yaw; } }
                        bA.frames++; }
                    else if (bA.frames > 0 && !CrashWatchRestart.KeysDead) { tReady = Time.realtimeSinceStartup - tb; liftA = Lift64(); break; }
                }
                In64.Clear();
                Say($"  Alt+R alive, {(withInput ? "W/A/S/D one by one and the mouse moved" : "NO input")}: {(CrashWatchRestart.Count > n1 ? "a restart" : "NO restart")}; awake {tReady:0.0} s after the key; {liftA}; IN THE BLACK: walked {bA.walked:0.00} m, set down {bA.sets} times ({bA.setDown:0.0} m), bodies {bA.bodies}, cameras {bA.cams}, THE VIEW TURNED {bA.turned:0.0} deg (net {bA.net:0.0}), {bA.frames} frames; input read back in the black: {Says64(rd)}; the game: took {CrashWatchRestart.LastTookS:0.0} s, black held {CrashWatchRestart.LastHeldS:0.0} s more (ready {CrashWatchRestart.LastHeldOk})");
                In64.End();
            }
            foreach (var n in notDone55.Distinct()) Say($"  NOT DONE: {n}");
            Say($"RESULT cw63 v2 seed {seed}: done; {shots55} stills; game {Game64}");
            Done(0);
        }
        // a small side coroutine, stepped by the editor (for the Alt keys pressed while Die64 watches the frames)
        static void EditorCoroutine64(IEnumerator e) { EditorApplication.CallbackFunction f = null; f = () => { if (!e.MoveNext()) EditorApplication.update -= f; }; EditorApplication.update += f; }

        // ===== g: seed 3, the NE nose (the Lead's steps, 12-26), inside -cw60home with CW63_HULL=1; FORCED hold =====
        static IEnumerator Nose64(CrashWatchRig r, Vector3 hb)
        {
            var from = new Vector3(35.9f, 0f, -105.1f); var to = new Vector3(40.8f, 0f, -108.0f); var tgt = new Vector3(31.5f, 0f, -102.7f); var place = new Vector3(39.3f, 0f, -102.2f);
            int freeN = 0, homeN = 0;
            for (int k = 1; k <= 3; k++)
            {
                yield return Place62(from, $"g try {k}: at (35.9, -105.1), to walk toward (40.8, -108.0)"); var pl = T.Player.transform;
                var far = to + Flat(to - from).normalized * 1.0f; yield return GateInput.LookAt(T.Camera, far + Vector3.up * (r.StandY(far.x, far.z) + 1.2f), 0.8f, 200);
                yield return Straight62(far, 0.5f, 10f); var s1 = pl.position;
                Say($"  g try {k} 1: W toward (40.8, -108.0): {(go30Ok ? "GOT THERE" : "stopped")} at ({s1.x:0.0}, {s1.z:0.0}); touching {Drawn7(pl)}; {Slope60(pl)}");
                yield return Snap55($"g{k}_1_stop", $"g try {k}: where W toward (40.8, -108.0) left him");
                // 2: S 2 s
                GateInput.Hold(Key.S, true); yield return Seconds(2f); GateInput.Hold(Key.S, false); yield return Seconds(0.3f); var s2 = pl.position;
                Say($"  g try {k} 2: S 2 s: {Flat(s2 - s1).magnitude:0.00} m, now at ({s2.x:0.0}, {s2.z:0.0}); touching {Drawn7(pl)}; {Slope60(pl)}");
                // 3: W toward (31.5, -102.7), up to 10 s
                { float t = Time.time; var cam = T.Camera; while (Time.time - t < 10f && Flat(tgt - pl.position).magnitude > 0.6f) { Aim30(cam, new Vector3(tgt.x, pl.position.y + 1.2f, tgt.z), 30f); GateInput.Hold(Key.W, true); yield return null; } GateInput.Hold(Key.W, false); yield return Seconds(0.3f); }
                var s3 = pl.position; float m3 = Flat(s3 - s2).magnitude;
                Say($"  g try {k} 3: W toward (31.5, -102.7) up to 10 s: {m3:0.00} m from the second stop, at ({s3.x:0.0}, {s3.z:0.0}); touching {Drawn7(pl)}; {Slope60(pl)}");
                if (m3 < 0.5f) yield return Snap55($"g{k}_3_held", $"g try {k}: W toward (31.5, -102.7) does not move him");
                float best = m3; var parts = new List<string> { $"W to (31.5, -102.7) {m3:0.00} m" };
                if (best < 3f)
                {
                    foreach (var (nm, aim, key) in new (string, Vector3, Key)[] { ("W toward his hull place (39.3, -102.2)", place, Key.W), ("W to the west", s2 + Vector3.left * 20f, Key.W), ("W to the south", s2 + Vector3.back * 20f, Key.W), ("W to the east", s2 + Vector3.right * 20f, Key.W), ("S (facing (40.8, -108.0))", to, Key.S) })
                    {
                        if (best >= 3f) break;
                        yield return GateInput.LookAt(T.Camera, new Vector3(aim.x, pl.position.y + 1.2f, aim.z), 1.0f, 200);
                        float t = Time.time; while (Time.time - t < 5f) { if (key == Key.W) Aim30(T.Camera, new Vector3(aim.x, pl.position.y + 1.2f, aim.z), 30f); GateInput.Hold(key, true); yield return null; }
                        GateInput.Hold(key, false); yield return Seconds(0.3f); float m = Flat(pl.position - s2).magnitude; best = Mathf.Max(best, m);
                        parts.Add($"{nm} {m:0.00} m"); Say($"  g try {k} 4: {nm}, 5 s: now {m:0.00} m from the second stop, at ({pl.position.x:0.0}, {pl.position.z:0.0}); touching {Drawn7(pl)}; {Slope60(pl)}");
                    }
                }
                bool free = best >= 3f; if (free) freeN++;
                Say($"  g try {k}: {(free ? "CAME FREE" : "HELD, DID NOT COME FREE")} (furthest from the second stop {best:0.00} m: {string.Join("; ", parts)})");
                yield return Snap55($"g{k}_end", $"g try {k}: {(free ? "came free" : "HELD")}");
                // HOME from here, by the grid (a separate answer)
                yield return Leg63($"g try {k}: home to his place", hb, null); bool home = Flat(pl.position - hb).magnitude < 1.5f; if (home) homeN++;
                Say($"  g try {k}: GOT HOME {(home ? "yes" : "NO")} ({Flat(pl.position - hb).magnitude:0.0} m from his place)");
            }
            Say($"  g seed 3 NE nose: came free {freeN} of 3; got home {homeN} of 3");
        }

        // ===== seed 7: W straight through (45.7, -133.0), from the pile side =====
        static IEnumerator Straight64(CrashWatchRig r, Vector3 hb)
        {
            var spot = new Vector3(45.7f, 0f, -133.0f); var dir = Flat(hb - r.PileAt).normalized; if (dir == Vector3.zero) dir = Vector3.forward;
            for (int k = 1; k <= 3; k++)
            {
                var start = spot - dir * 4f; yield return Place62(start, $"seed 7 straight try {k}: 4 m before (45.7, -133.0), on the line from the pile to his place"); var pl = T.Player.transform;
                var far = spot + dir * 4f; int st0 = stuck30; yield return GateInput.LookAt(T.Camera, far + Vector3.up * (r.StandY(far.x, far.z) + 1.2f), 0.8f, 200);
                float t = Time.time; var last = pl.position; float still = 0f; int stops = 0; bool counted = false;
                while (Time.time - t < 12f && Vector3.Dot(Flat(pl.position - spot), dir) < 3.5f)
                {
                    Aim30(T.Camera, new Vector3(far.x, pl.position.y + 1.2f, far.z), 30f); GateInput.Hold(Key.W, true); yield return null;
                    float m = Flat(pl.position - last).magnitude; last = pl.position; if (m < 0.002f) { still += Time.deltaTime; if (!counted && still > 0.25f) { stops++; counted = true; } } else { still = 0f; counted = false; }
                }
                GateInput.Hold(Key.W, false); yield return Seconds(0.3f);
                bool past = Vector3.Dot(Flat(pl.position - spot), dir) >= 3.5f;
                Say($"  seed 7 straight try {k}: W held straight through (45.7, -133.0): {(past ? "PASSED" : "did NOT pass")} in {Time.time - t:0.0} s; at ({pl.position.x:0.0}, {pl.position.z:0.0}); stood still 0.25 s or more {stops} times; touching {Drawn7(pl)}; {Slope60(pl)}");
                if (!past)
                {
                    yield return Snap55($"seed7_straight{k}_stop", "seed 7: W straight through (45.7, -133.0) stopped");
                    var s0 = pl.position; GateInput.Hold(Key.S, true); yield return Seconds(2f); GateInput.Hold(Key.S, false); yield return Seconds(0.3f);
                    Say($"  seed 7 straight try {k}: after the stop, S held 2 s (before any Space or turn): moved {Flat(pl.position - s0).magnitude:0.00} m, to ({pl.position.x:0.0}, {pl.position.z:0.0}); touching {Drawn7(pl)}");
                }
                if (!past) { yield return Free62($"seed 7 straight try {k}", start); Say($"  seed 7 straight try {k}: {(free62 ? "came free" : "HELD, did not come free")}"); }
            }
        }
    }
}
