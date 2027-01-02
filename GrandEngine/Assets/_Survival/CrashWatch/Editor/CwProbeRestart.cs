using System.Collections;
using System.Collections.Generic;
using GE.Survival.FireScene;
using GE.Survival.Swarm;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.CrashWatch.EditorTools
{
    // ONE-WORLD-1 (Lead 12-25): the restart gate. -cw36 goes with -cw31 (then cw31's own checks run in the restarted world)
    // or with -cw29 (then the thaw, the Watcher's lock and the raid run in the restarted world).
    //   the first start's facts -> FORCED: he is moved, the clock turned, his warmth cut, and he is killed by a call
    //   -> the world must stop with the line -> the old wake-up must not come -> Alt+R (the key, through the input system)
    //   -> the scene is in again -> the same facts as at the first start.
    public static partial class CwProbe
    {
        static bool Cw36 => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cw36") >= 0;
        static int fails36;
        static void Ck36(bool ok, string what) { if (!ok) fails36++; Say($"  {(ok ? "ok  " : "FAIL")} {what}"); }

        struct Facts36
        {
            public Vector3 At, Spawn; public float Hour, Warmth, Health, CampKw, SinceLoad; public string Face, Gaze, Pack; public int Deaths, PackN, Sleepers, Rocks, Pieces, Alive, Ones, Crashes, Cams, Ears, Gazes, Bodies, Maze, Banks; public List<Vector3> SleeperAt, Fires; public float Yaw; public Vector3 Wreck, HullBody, HullFire, Pile; public bool PatrolHere; public float PatrolSince; public int PatrolsHeld;
            public string Line => $"he stands {Flat(At - Spawn).magnitude:0.00} m from the wake spot; the clock {Face}; warmth {Warmth:0.0}, health {Health:0.0}, deaths {Deaths}; pack {PackN} things ({Pack}); {Sleepers} sleepers, {Rocks} cover rocks, {Pieces} wood pieces, start fire {CampKw:0.0} kW; machines alive {Alive}; the gaze {Gaze}; the patrol's clock {PatrolSince:0} s since he woke, {PatrolsHeld} held; the wreck at ({Wreck.x:0.00}, {Wreck.y:0.00}, {Wreck.z:0.00}) turned {Yaw:0.0} degrees, his hull place ({HullBody.x:0.00}, {HullBody.z:0.00}), the hull fire ({HullFire.x:0.00}, {HullFire.z:0.00}), the wood pile ({Pile.x:0.00}, {Pile.z:0.00}), {Fires.Count} fires; maze boulders out {Maze}, rock bank out {Banks}; in the scene: {Ones} world rig, {Crashes} crash rig, {Gazes} gaze, {Bodies} cold body, {Cams} camera, {Ears} listener; {SinceLoad:0.0} s after the scene came in";
        }
        static Facts36 Read36()
        {
            var r = CrashWatchRig.I; var cb = Object.FindAnyObjectByType<ColdBody>(); var inv = Object.FindAnyObjectByType<GE.Survival.Loop.LoopInventory>(); var pat = CrashWatchPatrol.I; var g = GE.Survival.WatchGaze.GazeRig.I;
            var f = new Facts36 { At = T.Player.transform.position, Spawn = r.SpawnAt, Hour = O.Clock.HourNow, Face = O.Clock.Face, Warmth = cb ? cb.Warmth : -1f, Health = cb ? cb.Health : -1f, Deaths = cb ? cb.Deaths : -1, CampKw = N ? N.CampKw() : -1f, SinceLoad = Time.timeSinceLevelLoad };
            var sb = new System.Text.StringBuilder(); if (inv && inv.Inv != null) { f.PackN = inv.Inv.Total; var seen = new SortedDictionary<string, int>(); foreach (var s in inv.Inv.Slots) if (s.Id != null) { seen.TryGetValue(s.Id, out int n); seen[s.Id] = n + s.Count; } foreach (var kv in seen) sb.Append(sb.Length > 0 ? ", " : "").Append(kv.Value).Append(' ').Append(kv.Key); } else f.PackN = -1;
            f.Pack = sb.Length > 0 ? sb.ToString() : "nothing";
            f.SleeperAt = new List<Vector3>(); foreach (var m in CrashWatchSleepers.Made) if (m) f.SleeperAt.Add(m.transform.position); f.Sleepers = f.SleeperAt.Count; f.Rocks = CrashWatchRocks.Rocks.Count; f.Pieces = W && W.W != null ? W.W.Pieces.Count : -1;
            f.Alive = pat && pat.Swarm ? pat.Swarm.Alive : 0; f.Gaze = g ? g.State.ToString() : "none"; f.PatrolHere = pat; f.PatrolSince = pat ? Time.time - pat.WokeAt : -1f; f.PatrolsHeld = pat ? pat.PatrolsHeld : -1; f.Yaw = r.CrashYaw; f.Wreck = r.CrashRoot ? r.CrashRoot.position : Vector3.zero; f.HullBody = r.HullBodyAt; f.HullFire = r.HullFireAt; f.Pile = r.PileAt; f.Fires = new List<Vector3>(r.FirePoints); f.Maze = r.MazeRemoved; f.Banks = CrashWatchRig.BanksRemoved;
            f.Ones = Object.FindObjectsByType<GE.Survival.One.OneRig>(FindObjectsSortMode.None).Length; f.Crashes = Object.FindObjectsByType<CrashWatchRig>(FindObjectsSortMode.None).Length; f.Gazes = Object.FindObjectsByType<GE.Survival.WatchGaze.GazeRig>(FindObjectsSortMode.None).Length; f.Bodies = Object.FindObjectsByType<ColdBody>(FindObjectsSortMode.None).Length;
            f.Cams = Object.FindObjectsByType<Camera>(FindObjectsSortMode.None).Length; f.Ears = Object.FindObjectsByType<AudioListener>(FindObjectsSortMode.None).Length;
            return f;
        }
        static IEnumerator Real36(float s) { double until = UnityEditor.EditorApplication.timeSinceStartup + s; while (UnityEditor.EditorApplication.timeSinceStartup < until) yield return null; }
        // the first picture he gets after the black screen (the office 12-25: after a death it came with no fire and the gauge at -32)
        static IEnumerator First36(string when, string still)
        {
            bool ready = CrashWatchRestart.WorldReady(out var st); var cb = Object.FindAnyObjectByType<ColdBody>(); var fr = Object.FindAnyObjectByType<WoodFireRig>(); float felt0 = cb ? cb.FeltNow : -99f;
            Ck36(ready && CrashWatchRestart.LastHeldOk, $"{when}: the first picture after the black screen shows a ready world ({st}); the black stayed {CrashWatchRestart.LastHeldS:0.0} real s after the scene was in (the longest wait {CrashWatchRestart.HoldMaxS:0} s); the gauge's felt value at that picture {felt0:0.0}");
            { var pt = CrashWatchPatrol.I; bool forced = CrashWatchPatrol.ProbeRifleInHand; int drawn = pt ? pt.BodyRifleDrawn() : -1; string frame = pt && pt.Gun ? pt.Gun.FrameNow.ToString() : "?"; if (forced) Say($"  NOT CHECKED: {when}: empty hands on the first picture. This gate has the rifle FORCED into his hands ({drawn} gun renderers drawn on him, frame {frame}); the gate cw38 checks the empty hands"); else Ck36(pt && !pt.HasRifle && drawn == 0 && (!pt.Gun || !pt.Gun.enabled), $"{when}: at that picture his hands are empty: {drawn} renderers of a gun drawn on him, the gun script off ({(pt && pt.Gun ? !pt.Gun.enabled : false)}), has the rifle {(pt ? pt.HasRifle : true)}; the rifle lies at the hull's mouth"); }
            if (!ready || T == null || !T.Camera) yield break;
            yield return new WaitForEndOfFrame(); string keep = pre; pre = ""; ShotOwn(still, $"{when}: his own camera on the first frame after the black screen went, nothing moved or set; felt {felt0:0.0}. The camera's picture only: no HUD is in it"); pre = keep;
            Ck36(fr && fr.SayNow == "", $"{when}: no test caption on his screen ({(fr ? "the top line reads '" + fr.SayNow + "'" : "no fire rig")}; {CrashWatchRig.I.TestCaptionsOff} taken off in this world)");
            var pat = CrashWatchPatrol.I; Ck36(pat && pat.IconHooks > 0 && CrashWatchPatrol.MagPicture(), $"{when}: the pack has a stand-in picture for a magazine ({(pat ? pat.IconHooks : 0)} pack views hooked)");
        }
        // W after a restart (the office 12-25: 4.5 s after a death, 0.7 s after Alt+R). Run after the snow is compared: the step leaves prints
        static IEnumerator W36(string when)
        {
            if (T == null || !T.Player) yield break; var p0 = T.Player.transform.position; float yaw0 = T.Camera.Yaw; In5.Hold(Key.W, true); double t = UnityEditor.EditorApplication.timeSinceStartup;
            while (Flat(T.Player.transform.position - p0).magnitude < 0.2f && UnityEditor.EditorApplication.timeSinceStartup - t < 10.0) { In5.Tick(); yield return null; }
            double took = UnityEditor.EditorApplication.timeSinceStartup - t; In5.Hold(Key.W, false); In5.Tick(); yield return null;
            Ck36(took < 1.5, $"{when}: W moves him 0.2 m within {took:0.0} real s of the key going down, {Time.timeSinceLevelLoad:0} s after the scene came in (wanted under 1.5 s; NOT pressed at the first picture itself: the gate compares the untouched snow first). FORCED after it: he is set back on his spot");
            T.Player.Teleport(p0, yaw0); T.Camera.Yaw = yaw0; yield return null;
        }
        static IEnumerator Settle36()
        {
            yield return Up6();
            { float t = Time.time; while ((CrashWatchSleepers.Made.Count == 0 || CrashWatchPatrol.I == null || CrashWatchRocks.Rocks.Count == 0) && Time.time - t < 90f) yield return null; }
            while (Time.timeSinceLevelLoad < 8f) yield return null; // the same moment after each start
        }
        static IEnumerator AltR36() { In5.Hold(Key.LeftAlt, true); for (int i = 0; i < 3; i++) { In5.Tick(); yield return null; } yield return Tap5(Key.R); In5.Hold(Key.LeftAlt, false); for (int i = 0; i < 3; i++) { In5.Tick(); yield return null; } }
        static void Same36(Facts36 a, Facts36 b, string when)
        {
            float dSl = 0f; for (int i = 0; i < Mathf.Min(a.SleeperAt.Count, b.SleeperAt.Count); i++) dSl = Mathf.Max(dSl, Flat(a.SleeperAt[i] - b.SleeperAt[i]).magnitude);
            Ck36(Flat(b.Spawn - a.Spawn).magnitude < 0.05f && (b.At - a.At).magnitude < 0.3f, $"{when}: he is back where he woke at the first start ({(b.At - a.At).magnitude:0.00} m from it; the wake spot itself moved {Flat(b.Spawn - a.Spawn).magnitude:0.00} m; he wakes {Flat(b.At - b.Spawn).magnitude:0.00} m from that spot, at the first start {Flat(a.At - a.Spawn).magnitude:0.00} m)");
            { float dF = a.Fires.Count == b.Fires.Count ? 0f : 99f; for (int i = 0; i < Mathf.Min(a.Fires.Count, b.Fires.Count); i++) dF = Mathf.Max(dF, (a.Fires[i] - b.Fires[i]).magnitude);
              Ck36(Mathf.Abs(Mathf.DeltaAngle(a.Yaw, b.Yaw)) < 0.01f && (a.Wreck - b.Wreck).magnitude < 0.01f && (a.HullBody - b.HullBody).magnitude < 0.01f && (a.HullFire - b.HullFire).magnitude < 0.01f && (a.Pile - b.Pile).magnitude < 0.01f && dF < 0.01f, $"{when}: the wreck lies exactly as before: turned {b.Yaw:0.0} degrees (first {a.Yaw:0.0}), moved {(a.Wreck - b.Wreck).magnitude:0.000} m; his hull place moved {(a.HullBody - b.HullBody).magnitude:0.000} m, the hull fire {(a.HullFire - b.HullFire).magnitude:0.000} m, the wood pile {(a.Pile - b.Pile).magnitude:0.000} m, the {b.Fires.Count} fires (first {a.Fires.Count}) at most {dF:0.000} m"); }
            Ck36(GE.Survival.Core.Sfx.WorldAsEver && Mathf.Approximately(AudioListener.volume, 1f) && Mathf.Approximately(GE.Survival.Swarm.RaidSound.World, 1f), $"{when}: the world's sound is whole: the sound player's world factor {GE.Survival.Core.Sfx.World:0.00}, the gun-and-machine factor {GE.Survival.Core.Sfx.Group:0.00}, low-pass {(GE.Survival.Core.Sfx.LowHz > 0f ? GE.Survival.Core.Sfx.LowHz.ToString("0") + " Hz" : "none")}");
            Ck36(Mathf.Abs(Mathf.DeltaAngle(a.Hour * 15f, b.Hour * 15f)) / 15f < 0.1f, $"{when}: the clock is at the world's start time ({b.Face}; the first start read {a.Face} at the same moment)");
            Ck36(Mathf.Abs(a.Warmth - b.Warmth) < 1.5f && Mathf.Abs(a.Health - b.Health) < 0.5f && b.Deaths == 0, $"{when}: warmth {b.Warmth:0.0} and health {b.Health:0.0} as at the first start ({a.Warmth:0.0}, {a.Health:0.0}); deaths counted {b.Deaths}");
            Ck36(a.PackN == b.PackN && a.Pack == b.Pack, $"{when}: the pack is as at the first start ({b.PackN} things: {b.Pack}; first {a.PackN}: {a.Pack})");
            Ck36(a.Sleepers == b.Sleepers && dSl < 0.05f && a.Rocks == b.Rocks, $"{when}: the same world: {b.Sleepers} sleepers for {a.Sleepers}, moved at most {dSl:0.00} m; cover rocks {b.Rocks} for {a.Rocks}");
            Ck36(Mathf.Abs(a.Pieces - b.Pieces) <= 0 && Mathf.Abs(a.CampKw - b.CampKw) < 0.5f, $"{when}: the wood and the fire are fresh: {b.Pieces} wood pieces for {a.Pieces}, the start fire {b.CampKw:0.0} kW for {a.CampKw:0.0}");
            Ck36(b.Alive == 0 && b.Gaze == a.Gaze && b.PatrolHere && Mathf.Abs(b.PatrolSince - a.PatrolSince) < 3f && b.PatrolsHeld == a.PatrolsHeld, $"{when}: no machine walks ({b.Alive} alive), the gaze is {b.Gaze} (first {a.Gaze}), the patrol's clock starts again ({b.PatrolSince:0} s since he woke; first {a.PatrolSince:0} s)");
            Ck36(b.Maze == a.Maze && b.Banks >= 1, $"{when}: the maze and the rock bank are out again ({b.Maze} boulders for {a.Maze}; the bank taken out {b.Banks} times in this start)");
            Ck36(b.Ones == 1 && b.Crashes == 1 && b.Gazes == a.Gazes && b.Bodies == 1 && b.Cams == a.Cams && b.Ears == a.Ears, $"{when}: nothing is doubled: {b.Ones} world rig, {b.Crashes} crash rig, {b.Gazes} gaze (first {a.Gazes}), {b.Bodies} cold body, {b.Cams} cameras (first {a.Cams}), {b.Ears} listeners (first {a.Ears})");
            Ck36(Mathf.Approximately(Time.timeScale, 1f) && !CrashWatchDeath.Stopped && !CrashWatchRestart.Busy, $"{when}: the world runs (time scale {Time.timeScale:0.##}, the death stop {(CrashWatchDeath.Stopped ? "still on" : "off")})");
        }

        // noonAfter: one more restart, by the key while he lives, into a noon start (cw31's checks need noon)
        // the snow top on a strip ahead of him, 0.25 m cells: his prints and the packed trail change it
        static Vector3 strip0, stripDir; static float[] snow0; const int SX = 28, SZ = 9;
        static float[] Snow36() { var r = CrashWatchRig.I; var a = new float[SX * SZ]; var side = Vector3.Cross(Vector3.up, stripDir); for (int i = 0; i < SX; i++) for (int j = 0; j < SZ; j++) { var p = strip0 + stripDir * (i * 0.25f) + side * ((j - SZ / 2) * 0.25f); a[i * SZ + j] = r.GroundY(p.x, p.z); } return a; }
        static int Diff36(float[] a, float[] b, out float most) { int n = 0; most = 0f; for (int k = 0; k < a.Length; k++) { float d = Mathf.Abs(a[k] - b[k]); most = Mathf.Max(most, d); if (d > 0.02f) n++; } return n; }
        static Facts36 first36; static double goneAt36;
        // the Lead 12-26: W, F and the mouse held from the fall (or from Alt+R) until "ready": 0.00 m and 0 degrees. Measured from his new body's first frame in the restarted world to the frame the black lifts
        static bool held36, got36; static Object pl36; static Vector3 p0_36, p1_36; static float y0_36, y1_36; static int lifts36, drop36; static bool hooked36; static int down36;
        static void Held36Begin()
        {
            pack36 = Pack36(); foreach (var k in keys36) In5.Hold(k, true); In5.Mouse(true); In5.Delta = new Vector2(40f, 0f); In5.Tick(); held36 = true; got36 = false; down36 = 0; lifts36 = CrashWatchRestart.Lifts.Count; drop36 = CrashWatchRestart.KeysDropped; var t = T; pl36 = t ? t.Player : null;
            if (hooked36) return; hooked36 = true;
            UnityEditor.EditorApplication.update += () =>
            {
                if (!held36 || !Application.isPlaying) return; var t2 = T; if (CrashWatchDeath.Down && !CrashWatchRestart.Busy) In5.Tick(); /* new key events only while he lies there, none while the black is up: a real held key sends none, and one sent in the lift's own frame is a fresh press the game may take */ var kb = Keyboard.current; if (CrashWatchRestart.KeysDead) { bool any = Mouse.current != null && Mouse.current.leftButton.isPressed; if (kb != null) foreach (var k in keys36) if (kb[k].isPressed) any = true; if (any) down36++; }
                                if (!got36 && CrashWatchRestart.Lifts.Count > lifts36 && t2 && t2.Player) { got36 = true; p1_36 = t2.Player.transform.position; y1_36 = t2.Camera ? t2.Camera.Yaw : 0f; held36 = false; foreach (var k in keys36) In5.Hold(k, false); In5.Mouse(false); In5.Delta = Vector2.zero; In5.Tick(); /* let go at the lift: the keys are his again from there */ }
            };
        }
        static void Held36End(string when)
        {
            held36 = false; foreach (var k in keys36) In5.Hold(k, false); In5.Mouse(false); In5.Delta = Vector2.zero; In5.Tick(); p0_36 = first36.At; float moved = Flat(p1_36 - p0_36).magnitude, turned = Mathf.Abs(Mathf.DeltaAngle(y0_36, y1_36)); int held = fire36();
            Ck36(got36 && moved < 0.05f && turned < 0.05f && held == 0 && down36 == 0, $"{when}: W, R, F5, F9 (no Alt), F, 1, 2, 3, Space, Q, C, E, Tab, the left mouse button and the mouse moving (40 px a frame) held from the first frame of the fall (or from Alt+R) until the black lifted (the lift seen by the gate: {got36}): as the black lifted he stood {moved:0.00} m from where he stood after the first start, his camera turned {turned:0.00} degrees from the first start's; {held} pieces of wood in his hands or dragged; the game read one of them down in {down36} frames while the switch was on; {CrashWatchRestart.KeysDropped - drop36} key and mouse events dropped. In batch the mouse cannot turn him anyway (no cursor lock): the turn is the window's to prove");
        }
        static readonly Key[] keys36 = { Key.W, Key.R, Key.F5, Key.F9, Key.F, Key.Digit1, Key.Digit2, Key.Digit3, Key.Space, Key.Q, Key.C, Key.E, Key.Tab };
        static string pack36 = ""; static float pre36;
        static string Pack36() { var li = Object.FindAnyObjectByType<GE.Survival.Loop.LoopInventory>(); return li && li.Inv != null ? $"{li.Inv.Total} things, slot {li.Inv.Selected}, {fire36()} in his hands" : "no pack"; }
        static int fire36() { var f = Object.FindAnyObjectByType<GE.Survival.FireScene.WoodFireRig>(); return f ? f.Hands.Count + (f.Dragged != null ? 1 : 0) : 0; }
        // dies and presses nothing: the restart comes by itself; then the same facts as at the first start
        static int lockAsks36, lockReads36;
        static IEnumerator Die36(string when)
        {
            var pat0 = CrashWatchPatrol.I;             var r = CrashWatchRig.I; var cb = Object.FindAnyObjectByType<ColdBody>(); int n0 = CrashWatchRestart.Count; var fd = Read36(); Say($"  FORCED, before the death ({when}): " + fd.Line);
            { /* the Checker 12-26: a key down BEFORE he falls (W while he walks and dies), R alone too */ var w0 = T.Player.transform.position; In5.Hold(Key.W, true); In5.Hold(Key.R, true); float tw = Time.time; while (Time.time - tw < 0.8f) { In5.Tick(); yield return null; } pre36 = Flat(T.Player.transform.position - w0).magnitude; }
GE.Survival.Core.CursorGate.Driven = true; lockAsks36 = CrashWatchRestart.LockAsks.Count; lockReads36 = CrashWatchRestart.LockWasReads; /* FORCED: a batch run cannot lock a cursor; the game's own switch for that stands for "he played with it locked" */
                        cb.Kill("FORCED: killed by the gate"); var fellAt = T.Player.transform.position; int drop0 = CrashWatchRestart.KeysDropped; Held36Begin(); /* the Lead 12-26: W and F held from the fall to "ready": his keys are dead */ double k0 = UnityEditor.EditorApplication.timeSinceStartup; float kT = Time.time;
            // mend 8: FORCED long frames through the fall (the gate sleeps 0.5 real s in every frame from 1.2 game s after the death): this is the loaded PC that let the old wake-up come first
            int long36 = 0; float most36 = 0f, firstDt36 = 0f;
            while (!CrashWatchDeath.Stopped && UnityEditor.EditorApplication.timeSinceStartup - k0 < 40.0) { bool lf = Time.time - kT > 1.2f; if (lf) { System.Threading.Thread.Sleep(500); long36++; } yield return null; if (lf) most36 = Mathf.Max(most36, Time.deltaTime); else firstDt36 = Mathf.Max(firstDt36, Time.deltaTime); }
            { var cbs = Object.FindAnyObjectByType<ColdBody>(); Ck36(CrashWatchDeath.FallClockRead && CrashWatchDeath.Stopped && CrashWatchDeath.LastStopAt >= CrashWatchDeath.StopAfterS && CrashWatchDeath.LastStopAt < 2.5f && cbs && cbs.Deaths == 0 && most36 <= CrashWatchDeath.FallFrameS + 0.001f && Time.maximumDeltaTime > CrashWatchDeath.FallFrameS, $"{when}: the world stops as he falls, before the old wake-up, on long frames (FORCED: {long36} frames of 0.5 real s each, from 1.2 game s after the death; a long frame in the fall's first moment is not forced): stopped at {CrashWatchDeath.LastStopAt:0.00} s of his fall's own clock (set {CrashWatchDeath.StopAfterS:0.0}; the old wake-up came at 2.5; the clock was read: {CrashWatchDeath.FallClockRead}); the longest of those frames counted {most36:0.000} game s (the limit while he falls {CrashWatchDeath.FallFrameS:0.0}; before 1.2 s, not forced, the longest was {firstDt36:0.000}: the limit comes on a frame after the fall begins); deaths counted {(cbs ? cbs.Deaths : -1)}; the engine's own frame limit is back ({Time.maximumDeltaTime:0.000} s)"); }
            yield return null; yield return null; double s0 = UnityEditor.EditorApplication.timeSinceStartup;
            Ck36(CrashWatchDeath.Line.StartsWith("You died") && !CrashWatchDeath.Line.Contains("Alt"), $"{when}: one plain line, no key asked: \"{CrashWatchDeath.Line}\"");
            // the Lead 12-26: these facts are read on the restart's own event, not on a 2 s clock. One long frame (a loaded PC) let the restart begin before a 2 s wait came back, and the checks then read the NEW world.
            // Each frame while the restart has not begun the facts are read; the last reading (at 2 real s, or the frame before the restart began) is the one checked
            string pk = pack36; float lay36 = 0f, ts36 = 1f; bool wUp36 = false, fUp36 = false, dead36 = false, down36b = false, noPrompt36 = false, dying36 = false; int deaths36 = -1, drop36b = 0, reads36 = 0; double read36At = 0;
            while (UnityEditor.EditorApplication.timeSinceStartup - s0 < 2.0 && CrashWatchRestart.Count == n0 && !CrashWatchRestart.Busy)
            {
                var kbr = Keyboard.current; var cbr = Object.FindAnyObjectByType<ColdBody>(); if (T && T.Player && cbr) { pk = Pack36(); lay36 = Flat(T.Player.transform.position - fellAt).magnitude; ts36 = Time.timeScale; wUp36 = kbr != null && !kbr.wKey.isPressed; fUp36 = kbr != null && !kbr.fKey.isPressed; dead36 = CrashWatchRestart.KeysDead; drop36b = CrashWatchRestart.KeysDropped; down36b = CrashWatchDeath.Down; noPrompt36 = CrashWatchSearch.I && CrashWatchSearch.I.Aimed == null && pat0 && pat0.CaseInReach() == null; dying36 = cbr.Dying; deaths36 = cbr.Deaths; reads36++; read36At = UnityEditor.EditorApplication.timeSinceStartup - s0; }
                yield return null;
            }
            cb = Object.FindAnyObjectByType<ColdBody>(); string at36 = $"{read36At:0.0} real s after the line, the last of {reads36} readings before the restart began";
            { Ck36(reads36 > 0 && pk == pack36 && down36 == 0, $"{when}: {at36}, with all those keys held from the fall's first frame: with all those keys held from its first frame: W and R were down {pre36:0.00} m of walking BEFORE the fall and stayed down; he lies {lay36:0.00} m from where he fell; his pack and hands read '{pk}' (before the fall '{pack36}'); the game read a key down in {down36} frames"); Ck36(reads36 > 0 && dead36 && wUp36 && fUp36 && drop36b > drop0, $"{when}: W and F held from the fall: the one switch is on (keys dead {dead36}), the game reads W {(wUp36 ? "up" : "DOWN")} and F {(fUp36 ? "up" : "DOWN")}; {drop36b - drop0} key events dropped so far"); }
            Ck36(reads36 > 0 && down36b && noPrompt36, $"{when}: he lies dead: no search prompt and no case prompt of mine can show (the search aims at nothing, no case in reach). The HUD's other prompts are not tested");
            Ck36(reads36 > 0 && Mathf.Approximately(ts36, 0f) && dying36 && deaths36 == 0 && lay36 < 0.5f + 2.2f * firstDt36, $"{when}: {at36}: the line still stands, the world stands (time scale {ts36:0.##}), the old wake-up has not come (deaths counted {deaths36}, he lies {lay36:0.00} m from where he fell; wanted under {0.5f + 2.2f * firstDt36:0.00} = 0.5 m and his walk of 2.2 m/s for the longest frame before the limit came on, {firstDt36:0.000} game s: W is held as he falls, and his legs stop a frame after the death)");
            while (CrashWatchRestart.Count == n0 && !CrashWatchRestart.Busy && UnityEditor.EditorApplication.timeSinceStartup - s0 < 30.0) yield return null; double began = UnityEditor.EditorApplication.timeSinceStartup - s0; double seenAt36 = began;
            { double t = UnityEditor.EditorApplication.timeSinceStartup; while ((CrashWatchRestart.Count == n0 || CrashWatchRestart.Busy) && UnityEditor.EditorApplication.timeSinceStartup - t < 180.0) yield return null; }
            { /* the restart's own word for when it began (CrashWatchDeath measures it and writes it into the reason); the gate's own clock is late by any long frame */ var m36 = System.Text.RegularExpressions.Regex.Match(CrashWatchRestart.LastWhy ?? "", @"by itself, ([0-9.]+) real"); if (m36.Success) began = double.Parse(m36.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture); }
            Ck36(CrashWatchRestart.Count == n0 + 1 && began > 2.5 && began < 4.0, $"{when}: NO KEY pressed: the restart began by itself {began:0.0} real seconds after the line came, by the restart's own word (set: {CrashWatchDeath.AutoAfterS:0}; the gate saw it at {seenAt36:0.0} s); the scene was in {CrashWatchRestart.LastTookS:0.0} s later; why: {CrashWatchRestart.LastWhy}");
            if (CrashWatchRestart.Count == n0) yield break;
            yield return First36(when, "restart_seed" + seed + "_1_first_picture_after_a_death");
            Held36End(when); yield return null;
            { var LA = CrashWatchRestart.LockAsks; bool has = LA.Count > lockAsks36; var la = has ? LA[LA.Count - 1] : default; GE.Survival.Core.CursorGate.Driven = false;
              Ck36(has && la.WasLocked && la.Asked && CrashWatchRestart.LockWasReads > lockReads36, $"{when}: the cursor: read as locked at the moment he fell ({CrashWatchRestart.LockWasReads - lockReads36} reading), and as the black lifts the lock is asked for again with no click (asked {la.Asked}; the test panel open {la.PanelOpen}). FORCED: 'locked' is the game's batch switch, a batch run has no cursor; it reads {la.Read}. That the view then turns with no click is the office's to prove in a window"); }
            { double t = UnityEditor.EditorApplication.timeSinceStartup; while ((CrashWatchRig.I == null || !CrashWatchRig.I.CrashLaid || T == null || !T.Player) && UnityEditor.EditorApplication.timeSinceStartup - t < 120.0) yield return null; Say($"  from the death line to the crash site laid and his body in the world: {UnityEditor.EditorApplication.timeSinceStartup - s0:0.0} real seconds (3 of them the line)"); }
            yield return Settle36(); r = CrashWatchRig.I; if (T == null || r == null || !r.CrashLaid) { Ck36(false, $"{when}: the crash world came up after the restart"); yield break; }
            var f1 = Read36(); Say($"  after the restart ({when}): " + f1.Line); Same36(first36, f1, when);
            if (snow0 != null) { var s1 = Snow36(); int ch = Diff36(snow0, s1, out float most); Ck36(ch == 0, $"{when}: no old prints or packed trail: the snow top on the strip he walked reads as at the first start ({ch} of {s1.Length} cells differ by more than 2 cm, the most {most * 100f:0.0} cm)"); }
            yield return W36(when);
        }
        // the Checker + the Lead 12-26: no hull spot has room. The black must not wait for good: he ends up somewhere he can play from. Run with -cw38 -cwNoHull
        static IEnumerator RunNoHull()
        {
            fails36 = 0; Say($"=== no hull spot, seed {seed}. FORCED: the rig's search for a standing spot in the hull finds none (CrashWatchRig.ProbeNoHullSpot) ===");
            { double w0 = UnityEditor.EditorApplication.timeSinceStartup; while (CrashWatchRestart.Lifts.Count < 1 && UnityEditor.EditorApplication.timeSinceStartup - w0 < 400) yield return null; }
            var r = CrashWatchRig.I; var L = CrashWatchRestart.Lifts; var pat = CrashWatchPatrol.I;
            Ck36(L.Count >= 1 && L[0].Ready, $"the first black lifts, and as ready: {(L.Count > 0 ? L[0].Text : "it never lifted in 400 s")}; the black stayed {CrashWatchRestart.FirstHeldS:0.0} real s");
            if (L.Count < 1 || r == null || T == null || !T.Player) { Say($"RESULT cwNoHull seed {seed}: {fails36 + 1} FAILED"); Done(1); yield break; }
            Ck36(r.HullNightGivenUp && !r.HullNightLaid, $"the hull night is given up, not laid (given up {r.HullNightGivenUp}, laid {r.HullNightLaid}): \"{r.HullNightNote}\"");
            Ck36(pat && pat.Armed && pat.HasRifle, $"with no hull place to lay it by, the rifle is in his hands (armed {(pat ? pat.Armed : false)}, has the rifle {(pat ? pat.HasRifle : false)})");
            In5.Begin(); { var p0 = T.Player.transform.position; In5.Hold(Key.W, true); float t = Time.time; while (Time.time - t < 3f) { In5.Tick(); yield return null; } In5.Hold(Key.W, false); In5.Tick(); yield return null;
              Ck36(Flat(T.Player.transform.position - p0).magnitude > 1f, $"he can play from where he woke: W for 3 s walks him {Flat(T.Player.transform.position - p0).magnitude:0.0} m; the fire beside him {CrashWatchRestart.NearKw:0.00} kW"); }
            int n0 = CrashWatchRestart.Count; yield return AltR36();
            { double t = UnityEditor.EditorApplication.timeSinceStartup; while (L.Count < 2 && UnityEditor.EditorApplication.timeSinceStartup - t < 400.0) yield return null; }
            Ck36(CrashWatchRestart.Count == n0 + 1 && L.Count >= 2 && L[L.Count - 1].Ready, $"Alt+R: the black lifts again as ready ({CrashWatchRestart.LastHeldS:0.0} real s): {(L.Count >= 2 ? L[L.Count - 1].Text : "it never lifted in 400 s")}");
            In5.End(); Say($"RESULT cwNoHull seed {seed}: {(fails36 == 0 ? "PASS" : fails36 + " FAILED")}"); Done(fails36 == 0 ? 0 : 1);
        }
        // the Lead 12-26 (the Checker's notes 1, 2, 3): Alt+R in the FIRST start's black, then Alt+R while he plays with a locked mouse. Run with -cw38 -cwFirstBlack
        static IEnumerator RunFirstBlack()
        {
            fails36 = 0; Say($"=== Alt+R in the first start's black; then Alt+R while he plays with a locked mouse; seed {seed}. FORCED: 'the game has focus' is CrashWatchRestart.ProbeFocus (a batch run never has focus; off by default, only this gate sets it) ===");
            CrashWatchRestart.ProbeFocus = true; var L = CrashWatchRestart.Lifts; var LA = CrashWatchRestart.LockAsks;
            { double w0 = UnityEditor.EditorApplication.timeSinceStartup; while (!(Application.isPlaying && O != null && CrashWatchRestart.BlackUp) && L.Count < 1 && UnityEditor.EditorApplication.timeSinceStartup - w0 < 400) yield return null; }
            In5.Begin(); for (int i = 0; i < 3; i++) { In5.Tick(); yield return null; }
            bool up = CrashWatchRestart.BlackUp && CrashWatchRestart.Count == 0 && L.Count == 0 && !CrashWatchRestart.Busy; double tKey = UnityEditor.EditorApplication.timeSinceStartup; yield return AltR36();
            bool took = CrashWatchRestart.Count == 1; double keyTook = UnityEditor.EditorApplication.timeSinceStartup - tKey;
            { double t = UnityEditor.EditorApplication.timeSinceStartup; while ((L.Count < 1 || CrashWatchRestart.Busy) && UnityEditor.EditorApplication.timeSinceStartup - t < 400.0) yield return null; }
            yield return null; yield return null;
            Ck36(up && took && CrashWatchRestart.FirstTakenOver == 1 && CrashWatchRestart.Count == 1 && L.Count == 1 && L[0].Ready && L[0].When != "the first start", $"Alt+R in the first start's black (the first black up, no restart yet: {up}): the restart took the black over ({CrashWatchRestart.FirstTakenOver} time; the first wait ended; {CrashWatchRestart.Count} scene load; the frames of the key took {keyTook:0.00} real s while the world was loading); the black lifts once, as ready: {(L.Count > 0 ? L[0].When + ": " + L[0].Text : "it never lifted in 400 s")}; lifts in all {L.Count}");
            if (L.Count < 1 || T == null || !T.Player) { In5.End(); CrashWatchRestart.ProbeFocus = false; Say($"RESULT cwFirstBlack seed {seed}: {fails36} FAILED"); Done(1); yield break; }
            { bool has = LA.Count >= 1; var la = has ? LA[LA.Count - 1] : default;
              Ck36(has && LA.Count == 1 && la.ViaFirst && la.Asked && !la.WasLocked, $"the cursor at that lift: the lock is asked for with no click (asked {la.Asked}), because the restart began in the first start's black and the game has focus ({la.Focus}, FORCED); the lock was never read as locked ({la.WasLocked}: the keys were dead from frame one); the test panel open {la.PanelOpen}; asks in all {LA.Count}");
              // the view: the walker turns the camera only while the cursor is locked. A batch run has no cursor: the lock the game asked for reads None. The game's batch switch stands for the lock the editor grants
              var cam = T.Camera; float y0 = cam ? cam.Yaw : 0f; In5.Delta = new Vector2(40f, 0f); for (int i = 0; i < 10; i++) { In5.Tick(); yield return null; } float dFree = cam ? Mathf.Abs(Mathf.DeltaAngle(y0, cam.Yaw)) : -1f;
              GE.Survival.Core.CursorGate.Driven = la.Asked; y0 = cam ? cam.Yaw : 0f; for (int i = 0; i < 10; i++) { In5.Tick(); yield return null; } float dLock = cam ? Mathf.Abs(Mathf.DeltaAngle(y0, cam.Yaw)) : -1f; In5.Delta = Vector2.zero; In5.Tick(); yield return null;
              Ck36(la.Asked && dLock > 1f, $"the view after that lift, no click: the mouse moved 40 px a frame for 10 frames with no button down: the view turns {dLock:0.0} degrees with the asked lock in place (FORCED: a batch run has no cursor, it reads {Cursor.lockState}; the game's batch switch CursorGate.Driven stands for the lock, set from 'asked {la.Asked}'); without the lock it turned {dFree:0.0} degrees. That the editor grants the asked lock with no click is the office's to prove in a window"); }
            // note 3: Alt+R while he plays with a locked mouse
            yield return Settle36(); { var rr = CrashWatchRig.I; if (rr && rr.HullNightLaid) { float t3 = Time.time; while (Time.time - t3 < 4f) yield return null; var f = rr.HullFireAt; var b = rr.HullBodyAt; f.y = rr.SeenY(f.x, f.z) + 0.15f; var side = Flat(f - b).normalized; var cross = new Vector3(-side.z, 0f, side.x); Shot("pf3_hull_fire_seed" + seed + "_1_his_eye", b + Vector3.up * 1.6f, f, "PLAY-FIX-3: the hull fire from his eye at his hull place"); Shot("pf3_hull_fire_seed" + seed + "_2_low_side", f + cross * 1.6f + Vector3.up * 0.5f, f, "PLAY-FIX-3: the hull fire from 1.6 m beside it, low"); Shot("pf3_hull_fire_seed" + seed + "_3_other_side", f - cross * 1.6f + Vector3.up * 0.9f, f, "PLAY-FIX-3: the hull fire from the other side"); Shot("pf3_hull_fire_seed" + seed + "_4_above", f + Vector3.up * 2.2f - side * 0.4f, f, "PLAY-FIX-3: the hull fire from above"); } }
            { int n0 = CrashWatchRestart.Count, asks0 = LA.Count, reads0 = CrashWatchRestart.LockWasReads, l0 = L.Count; bool lockedNow = GE.Survival.Core.CursorGate.Locked, live = !CrashWatchRestart.KeysDead;
              yield return AltR36();
              { double t = UnityEditor.EditorApplication.timeSinceStartup; while ((L.Count <= l0 || CrashWatchRestart.Busy) && UnityEditor.EditorApplication.timeSinceStartup - t < 400.0) yield return null; }
              yield return null; yield return null; bool has = LA.Count > asks0; var la = has ? LA[LA.Count - 1] : default;
              Ck36(live && lockedNow && CrashWatchRestart.Count == n0 + 1 && L.Count == l0 + 1 && L[L.Count - 1].Ready && has && !la.ViaFirst && la.WasLocked && la.Asked && CrashWatchRestart.LockWasReads == reads0 + 1, $"Alt+R while he plays (keys live {live}) with a locked mouse (FORCED: {lockedNow}, the game's batch switch): {CrashWatchRestart.Count - n0} scene load, the black lifts as ready ({(L.Count > l0 ? L[L.Count - 1].When : "it never lifted")}); the lock read as the key was pressed ({CrashWatchRestart.LockWasReads - reads0} reading: locked {la.WasLocked}) and asked for again at the lift with no click (asked {la.Asked}; not by the first start's rule: {!la.ViaFirst})");
              var cam = T ? T.Camera : null; float y0 = cam ? cam.Yaw : 0f; In5.Delta = new Vector2(40f, 0f); for (int i = 0; i < 10; i++) { In5.Tick(); yield return null; } float d = cam ? Mathf.Abs(Mathf.DeltaAngle(y0, cam.Yaw)) : -1f; In5.Delta = Vector2.zero; In5.Tick(); yield return null;
              Say($"  the view after that lift, no click: it turns {d:0.0} degrees in 10 frames (FORCED: the same batch switch stands for the lock; a reading, not a proof of the editor's lock)"); }
            GE.Survival.Core.CursorGate.Driven = false; CrashWatchRestart.ProbeFocus = false; In5.End();
            { var sh = CrashWatchSheet.I; if (sh && sh.FileFaults.Count > 0) { fails36++; Say($"  FAILED: SHEET REFUSED, the balance file is not in use: {string.Join("; ", sh.FileFaults)}"); } else Say($"  the balance file is in use{(sh ? "" : " (no sheet reader in this scene)")}"); } // the Lead 12-28: a broken numbers.csv must fail the start check
            Say($"RESULT cwFirstBlack seed {seed}: {(fails36 == 0 ? "PASS" : fails36 + " FAILED")}"); Done(fails36 == 0 ? 0 : 1);
        }
        // the Lead 12-26 (the office: Alt+F5 saves while he falls): what a LOAD of that save gives, after he wakes and after a fresh start. Run with -cw38 -cwFallSave. A reading; nothing is mended by it
        static IEnumerator AltKey36(Key k) { In5.Hold(Key.LeftAlt, true); for (int i = 0; i < 3; i++) { In5.Tick(); yield return null; } yield return Tap5(k); In5.Hold(Key.LeftAlt, false); for (int i = 0; i < 3; i++) { In5.Tick(); yield return null; } }
        static string Body36(Vector3 fellAt) { var cb = Object.FindAnyObjectByType<ColdBody>(); var pl = T != null && T.Player ? T.Player.transform.position : Vector3.zero; return $"he is {Flat(pl - fellAt).magnitude:0.0} m from where he fell, at ({pl.x:0.0}, {pl.y:0.0}, {pl.z:0.0}); dying {(cb ? cb.Dying : false)}, the death line up {CrashWatchDeath.Down}, the world stopped {CrashWatchDeath.Stopped}, the black up {CrashWatchRestart.BlackUp}, keys dead {CrashWatchRestart.KeysDead}, time scale {Time.timeScale:0.##}, health {(cb ? cb.Health : -1f):0}, warmth {(cb ? cb.Warmth : -1f):0}, restarts {CrashWatchRestart.Count}; in the fire {(Nh36() ? Nh36().InFire : false)}, burning {(Nh36() ? Nh36().BurnPerS : 0f):0.#} a second; falls counted {(Mb36() ? Mb36().Falls : -1)}, the last drop {(Mb36() ? Mb36().LastDropM : 0f):0.0} m, its hurt {(Mb36() ? Mb36().LastFallHurt : 0f):0}"; }
        static NightHealth Nh36() => Object.FindAnyObjectByType<NightHealth>(); static GE.Survival.Move.MoveBody Mb36() => Object.FindAnyObjectByType<GE.Survival.Move.MoveBody>();
        static IEnumerator Load36(string when, Vector3 fellAt)
        {
            var cb = Object.FindAnyObjectByType<ColdBody>(); float h0 = cb ? cb.Health : -1f; string before = Body36(fellAt); yield return AltKey36(Key.F9); string tr = ""; for (int i = 0; i < 6; i++) { yield return Real36(0.5f); tr += $" {(cb ? cb.Health : -1f):0}{(Nh36() && Nh36().InFire ? "f" : "")}"; } string b = Body36(fellAt); Say($"  {when}: before the load: {before}"); Say($"  {when}: health each half second after the load (f = in the fire):{tr}; before it {h0:0}");
            var p0 = T.Player.transform.position; In5.Hold(Key.W, true); float t = Time.time; double rt = UnityEditor.EditorApplication.timeSinceStartup; while (Time.time - t < 3f && UnityEditor.EditorApplication.timeSinceStartup - rt < 10.0) { In5.Tick(); yield return null; } In5.Hold(Key.W, false); In5.Tick(); yield return null;
            float moved = Flat(T.Player.transform.position - p0).magnitude; bool alive = cb && !cb.Dying && !CrashWatchDeath.Down && !CrashWatchRestart.BlackUp && !CrashWatchRestart.KeysDead && Time.timeScale > 0.5f;
            Ck36(alive && moved > 1f, $"{when}: Alt+F9 loads the save made during the fall; 3 s later: {b}. W for 3 s then walks him {moved:0.0} m. (ok = he stands alive, no line, no black, and can walk)");
        }
        static IEnumerator RunFallSave()
        {
            fails36 = 0; Say($"=== a save made during the fall, then loaded; seed {seed}. FORCED: he is killed by a call; the keys go through the input system ===");
            { double w0 = UnityEditor.EditorApplication.timeSinceStartup; while (CrashWatchRestart.Lifts.Count < 1 && UnityEditor.EditorApplication.timeSinceStartup - w0 < 400) yield return null; }
            if (CrashWatchRestart.Lifts.Count < 1 || T == null || !T.Player) { Say($"RESULT cwFallSave seed {seed}: 1 FAILED (the world did not come up)"); Done(1); yield break; }
            System.Environment.SetEnvironmentVariable("GE_DEBUG_SAVE", System.IO.Path.Combine(Application.temporaryCachePath, "cw_fall_save_check.sav")); string path = GE.Survival.One.OneSave.Path, bak = path + ".gatebak"; bool had = false; System.IO.File.Delete(path); System.IO.File.Delete(path + ".bak"); Say($"  the debug save file: the gate's own ({path}), his save not touched; deleted at the end");
            In5.Begin(); for (int c36 = 0; c36 < 2; c36++) { Key way = c36 == 0 ? Key.W : Key.S; Say($"--- case {c36 + 1}: he walks {(c36 == 0 ? "forward (to the start fire)" : "backward (away from the start fire)")} for 2 s, is killed, and Alt+F5 is pressed in the fall ---"); { In5.Hold(way, true); float t = Time.time; while (Time.time - t < 2f) { In5.Tick(); yield return null; } In5.Hold(way, false); In5.Tick(); yield return null; }
            var cb = Object.FindAnyObjectByType<ColdBody>(); var t0 = System.IO.File.Exists(path) ? System.IO.File.GetLastWriteTimeUtc(path) : System.DateTime.MinValue; cb.Kill("FORCED: killed by the gate"); var fellAt = T.Player.transform.position;
            { float t = Time.time; while (Time.time - t < 0.5f) yield return null; } bool dying = cb.Dying && !CrashWatchDeath.Stopped; yield return AltKey36(Key.F5); yield return null;
            bool saved = System.IO.File.Exists(path) && System.IO.File.GetLastWriteTimeUtc(path) > t0;
            Ck36(saved, $"Alt+F5 0.5 s into the fall (he was falling: {dying}): a save was written ({(saved ? new System.IO.FileInfo(path).Length / 1024 : 0)} KB)");
            if (!saved) { In5.End(); Say($"RESULT cwFallSave seed {seed}: no save was written during the fall; nothing to load"); if (had) { System.IO.File.Copy(bak, path, true); System.IO.File.Delete(bak); } System.IO.File.Delete(path); System.IO.File.Delete(path + ".bak"); System.Environment.SetEnvironmentVariable("GE_DEBUG_SAVE", null); Done(0); yield break; }
            int n0 = CrashWatchRestart.Count, l0 = CrashWatchRestart.Lifts.Count; { double t = UnityEditor.EditorApplication.timeSinceStartup; while (CrashWatchRestart.Lifts.Count == l0 && UnityEditor.EditorApplication.timeSinceStartup - t < 400.0) yield return null; }
            yield return Real36(2f); Say($"  he woke after the death ({CrashWatchRestart.Count - n0} restart): " + Body36(fellAt));
            yield return Load36("after he wakes", fellAt);
            l0 = CrashWatchRestart.Lifts.Count; yield return AltR36(); { double t = UnityEditor.EditorApplication.timeSinceStartup; while (CrashWatchRestart.Lifts.Count == l0 && UnityEditor.EditorApplication.timeSinceStartup - t < 400.0) yield return null; } yield return Real36(2f);
            yield return Load36("after a fresh start (Alt+R)", fellAt);
            l0 = CrashWatchRestart.Lifts.Count; yield return AltR36(); { double t = UnityEditor.EditorApplication.timeSinceStartup; while (CrashWatchRestart.Lifts.Count == l0 && UnityEditor.EditorApplication.timeSinceStartup - t < 400.0) yield return null; } yield return Real36(2f); }
            In5.End(); if (had) { System.IO.File.Copy(bak, path, true); System.IO.File.Delete(bak); } else if (System.IO.File.Exists(path)) System.IO.File.Delete(path); System.IO.File.Delete(path + ".bak"); System.Environment.SetEnvironmentVariable("GE_DEBUG_SAVE", null);
            Say($"RESULT cwFallSave seed {seed}: {(fails36 == 0 ? "PASS" : fails36 + " FAILED")}"); Done(fails36 == 0 ? 0 : 1);
        }
        static IEnumerator Restart36(bool noonAfter)
        {
            fails36 = 0; yield return Settle36(); var r = CrashWatchRig.I;
            if (T == null || r == null || !r.CrashLaid) { Say("the crash world did not come up"); Done(2); yield break; }
{ double w0 = UnityEditor.EditorApplication.timeSinceStartup; while (CrashWatchRestart.Lifts.Count < 1 && UnityEditor.EditorApplication.timeSinceStartup - w0 < 400) yield return null; } /* the gate waits for the black to lift: the first-picture facts are written then */ { var L = CrashWatchRestart.Lifts; bool has = L.Count > 0 && L[0].When == "the first start"; Ck36(has && L[0].Ready && CrashWatchRestart.FirstHeldOk, $"the FIRST start of the Play: black until the world was ready ({CrashWatchRestart.FirstHeldS:0.0} real s from the rig's first frame, the longest wait {CrashWatchRestart.FirstMaxS:0} s); {(has ? L[0].Text : "no first picture was recorded")}"); Ck36(r.GapsLaidLife, $"the gap rule's last reading was made as the black lifted ({r.GapsLaidAtS:0.0} s after the scene loaded)"); }
                        In5.Begin();
            Say($"=== ONE-WORLD-1 restart gate, seed {T.Seed}: die, the line, the restart by itself, a fresh start; then Alt+R while he lives. FORCED: he is moved, the clock is turned, his warmth is cut and he is killed by a call; the key is pressed through the input system ===");
            var f0 = Read36(); Say("  the first start: " + f0.Line); first36 = f0; y0_36 = T.Camera ? T.Camera.Yaw : 0f;
            // his prints: the strip ahead read, W held 4 s along it (FORCED: the camera's turn is set by a call), read again
            { var cam = T.Camera; var pl = T.Player.transform; stripDir = Flat(r.SpawnAt - r.HullBodyAt).normalized; strip0 = pl.position + stripDir * 0.5f; float yaw = Mathf.Atan2(stripDir.x, stripDir.z) * Mathf.Rad2Deg; snow0 = Snow36();
              var p0 = pl.position; In5.Hold(Key.W, true); float t = Time.time; while (Time.time - t < 4f) { cam.Yaw = yaw; In5.Tick(); yield return null; } In5.Hold(Key.W, false); In5.Tick(); { float t2 = Time.time; while (Time.time - t2 < 0.5f) yield return null; }
              var s1 = Snow36(); int ch = Diff36(snow0, s1, out float most); Ck36(ch > 0 && Flat(pl.position - p0).magnitude > 2f, $"his prints are seen by the gate: W held 4 s, he walked {Flat(pl.position - p0).magnitude:0.0} m; the snow top changed in {ch} of {s1.Length} cells of the strip (the most {most * 100f:0.0} cm)"); }
            Ck36(f0.Hour >= 20f && f0.Hour < 20.5f, $"the first start is at the crash's own time (the clock reads {f0.Face})");

            // ---- FORCED: the world is made unlike a fresh one ----
            var cb = Object.FindAnyObjectByType<ColdBody>(); var far = r.SpawnAt + Flat(r.SpawnAt - r.HullBodyAt).normalized * 25f; far.y = r.GroundY(far.x, far.z);
            T.Player.Teleport(far + Vector3.up * 0.3f, T.Player.Yaw); O.Clock.Set(O.Clock.T + 240f); cb.Warmth = 35f; cb.Health = 60f;
            { float t = Time.time; while (Time.time - t < 1.5f) yield return null; }
            yield return Die36("after dying, no key"); r = CrashWatchRig.I;
            if (CrashWatchRestart.Count == 0) { In5.End(); Say($"RESULT cw36 seed {seed}: {fails36} FAILED (no restart came)"); Done(1); yield break; }
#if false
            Ck36(CrashWatchDeath.Stopped && Time.time - kT < 2.5f, $"the world stops as he falls: stopped {Time.time - kT:0.00} game seconds after the death (the old wake-up came at 2.5 s)");
            yield return null; yield return null;
            Ck36(CrashWatchDeath.Line.Contains("Alt+R") && CrashWatchDeath.Line.StartsWith("You died"), $"one plain line names the key: \"{CrashWatchDeath.Line}\"");
            float tStop = Time.time; yield return Real36(4f); cb = Object.FindAnyObjectByType<ColdBody>();
            Ck36(Mathf.Approximately(Time.timeScale, 0f) && Mathf.Abs(Time.time - tStop) < 0.01f && cb && cb.Dying && cb.Deaths == 0 && Flat(T.Player.transform.position - fellAt).magnitude < 0.5f, $"4 real seconds later the world still stands and the old wake-up has not come (time scale {Time.timeScale:0.##}, game time moved {Time.time - tStop:0.000} s, he is {(cb && cb.Dying ? "dead" : "NOT dead")}, deaths counted {(cb ? cb.Deaths : -1)}, he lies {Flat(T.Player.transform.position - fellAt).magnitude:0.00} m from where he fell)");

            // ---- Alt+R ----
            int n0 = CrashWatchRestart.Count; yield return AltR36();
            { double t = UnityEditor.EditorApplication.timeSinceStartup; while ((CrashWatchRestart.Count == n0 || CrashWatchRestart.Busy) && UnityEditor.EditorApplication.timeSinceStartup - t < 180.0) yield return null; }
            Ck36(CrashWatchRestart.Count == n0 + 1, $"Alt+R after the death loads the scene again ({CrashWatchRestart.Count - n0} restart, {CrashWatchRestart.LastTookS:0.0} real seconds from the key to the scene in; why: {CrashWatchRestart.LastWhy})");
            if (CrashWatchRestart.Count == n0) { In5.End(); Say($"RESULT cw36 seed {seed}: {fails36} FAILED (no restart came)"); Done(1); yield break; }
            yield return First36("Alt+R after the death", "restart_seed" + seed + "_2_first_picture_after_alt_r");
            yield return Settle36(); r = CrashWatchRig.I;
            if (T == null || r == null || !r.CrashLaid) { In5.End(); Say("the crash world did not come up after the restart"); Say($"RESULT cw36 seed {seed}: {fails36 + 1} FAILED"); Done(1); yield break; }
#endif

            if (noonAfter)
            {
                CrashWatchRig.DayStartHour = 12f; int n0 = CrashWatchRestart.Count; int asks0 = CrashWatchRestart.LockAsks.Count; yield return AltR36();
                // the Checker 12-26: Alt+R in the restart's black did nothing. Once the scene is in and the black waits for the world, Alt+R is pressed again: the restart starts over
                { double t = UnityEditor.EditorApplication.timeSinceStartup; while (CrashWatchRestart.Count == n0 && UnityEditor.EditorApplication.timeSinceStartup - t < 180.0) yield return null;
                  int a0 = CrashWatchRestart.AgainInBlack; bool up = CrashWatchRestart.BlackUp; yield return AltR36();
                  t = UnityEditor.EditorApplication.timeSinceStartup; while (CrashWatchRestart.Count < n0 + 2 && UnityEditor.EditorApplication.timeSinceStartup - t < 180.0) yield return null;
                  Ck36(up && CrashWatchRestart.AgainInBlack == a0 + 1 && CrashWatchRestart.Count == n0 + 2, $"Alt+R pressed again in the first frames of the restart's black (the black up {up}): the restart starts over ({CrashWatchRestart.AgainInBlack - a0} time, {CrashWatchRestart.Count - n0} scene loads since the first key; why: {CrashWatchRestart.LastWhy})"); n0 = CrashWatchRestart.Count - 1; }
                Held36Begin();
                { double t = UnityEditor.EditorApplication.timeSinceStartup; while ((CrashWatchRestart.Count == n0 || CrashWatchRestart.Busy) && UnityEditor.EditorApplication.timeSinceStartup - t < 180.0) yield return null; }
                Ck36(CrashWatchRestart.Count == n0 + 1 && CrashWatchRestart.LastWhy.StartsWith("Alt+R"), $"Alt+R while he lives loads the scene again too ({CrashWatchRestart.LastTookS:0.0} real seconds; why: {CrashWatchRestart.LastWhy}). FORCED: this start is set to noon, for cw31's checks");
                { double t = UnityEditor.EditorApplication.timeSinceStartup; while (!got36 && UnityEditor.EditorApplication.timeSinceStartup - t < 60.0) yield return null; }
                Held36End("after Alt+R while he lives"); yield return null;
                { var LA = CrashWatchRestart.LockAsks; bool has = LA.Count > asks0; var la = has ? LA[LA.Count - 1] : default;
                  Ck36(has && !la.WasLocked && !la.Asked, $"the cursor after Alt+R with the cursor FREE when the key was pressed: it is left as it is (was locked {la.WasLocked}, asked for the lock {la.Asked}; a batch run has no cursor)"); }
                yield return Settle36();
            }
            In5.End();
            Say($"RESULT cw36 seed {seed} (the restart part): {(fails36 == 0 ? "PASS" : fails36 + " FAILED")}; {CrashWatchRestart.Count} restarts in this Play");
        }
    }
}
