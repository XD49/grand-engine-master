using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using GE.Survival.FireScene;
using GE.Survival.One;

namespace GE.Survival.CrashWatch
{
    // ONE-WORLD-1 (Lead 12-25): a restart in the sleeper world is the same world (same seed) exactly as at the first wake-up:
    // the scene is loaded again. Alt+R does it (One/OneRig asks RestartHook first; every other world keeps its own start-over).
    // A scene load alone is not a fresh Play: the code's statics are cleared and its rigs are put on by Unity's start-up
    // methods (RuntimeInitializeOnLoadMethod), which run once a Play. So the restart runs them again, in Unity's order:
    //   the old scene out -> every SubsystemRegistration method (the statics) -> every BeforeSceneLoad method -> the scene in
    //   -> every AfterSceneLoad method (the rigs that are added to the scene's objects).
    // Only methods of GE.Survival types are run; each already guards against running twice.
    public sealed class CrashWatchRestart : MonoBehaviour
    {
        public static int Count { get; private set; }           // restarts done in this Play
        public static float LastTookS { get; private set; } = -1f; // real seconds from the key to the new scene in
        public static string LastWhy { get; private set; } = "";
        public static bool Busy => driver;
        static CrashWatchRestart driver; static List<MethodInfo> resets, assembled, before, after; string why;

        // not SubsystemRegistration: a restart runs those, and the count must live through it
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSplashScreen)] static void NewPlay() { firstUp = false; CrashWatchRig.ForgetLays(); CrashWatchDeath.Clear(); Count = 0; AgainInBlack = 0; lockWas = false; firstTaken = false; FirstTakenOver = 0; lockTryUntil = -1; LockWasReads = 0; LockAsks.Clear(); firstDone = false; FirstHeldS = -1f; FirstHeldOk = false; Lifts.Clear(); LastTookS = -1f; LastWhy = ""; driver = null; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)] static void Hook() { OneRig.RestartHook = FromKey; KeysHook(); /* the office 12-26: a dead man took a tree (F worked in the 2.2 s of his fall); the wood's keys are dead while he is down and while the black is up */ if (CrashWatchRig.PlayOn) FirstStart(); /* the office 12-25: the first 0.3 s of a Play showed the world before the start line (daylight, a rifle on him). The black now comes before the scene loads; the rig's first frame asks too, for a Play switched on later */ }
        static bool FromKey() => Go("Alt+R");

        /// <summary>Loads the sleeper world again. False: this is not the sleeper world, nothing is done</summary>
        public static bool Go(string why)
        {
            if (driver)
            {   // the Checker 12-26: Alt+R did nothing in the restart's black. While the black waits for the world (the scene is in), the key starts the restart over; while the scene is still being taken out or loaded it is left alone
                if (driver.holding) { driver.holding = false; driver.StopAllCoroutines(); driver.why = why + " in the black"; AgainInBlack++; Debug.Log($"CW restart: {why} while the black waited for the world; the restart starts over"); driver.StartCoroutine(driver.Run()); }
                return true;
            }
            if (!CrashWatchRig.PlayOn || !CrashWatchRig.I) return false;
            var go = new GameObject("CrashWatch restart"); DontDestroyOnLoad(go); driver = go.AddComponent<CrashWatchRestart>(); BlackCam(go); driver.why = why; driver.StartCoroutine(driver.Run());
            return true;
        }

        IEnumerator Run()
        {
            float t0 = Time.realtimeSinceStartup; Time.timeScale = 1f; CrashWatchDeath.Clear();
            var old = SceneManager.GetActiveScene(); string path = old.path; int index = old.buildIndex;
            Debug.Log($"CW restart {Count + 1}: {why}; the scene '{old.name}' is loaded again (the same seed, a fresh start)");
            // the office + the Lead 12-25: the load froze the frame for 10 to 15 s with no words (the last game picture, or a near black one). The black and its words are drawn first:
            // three whole frames go out before the old scene is taken away
            // (WaitForEndOfFrame was tried here first and never came back in the gates' editor run: no restart at all. Whole frames by count, half a second at the most)
            { int f0 = Time.frameCount; float w0 = Time.realtimeSinceStartup; while (Time.frameCount < f0 + 3 && Time.realtimeSinceStartup - w0 < 0.5f) yield return null; }
            var gap = SceneManager.CreateScene("restart " + (Count + 1)); SceneManager.SetActiveScene(gap);
            var op = SceneManager.UnloadSceneAsync(old); while (op != null && !op.isDone) yield return null;
            Fill(); foreach (var m in resets) Call(m); foreach (var m in assembled) Call(m); foreach (var m in before) Call(m);
            bool loaded = false; UnityEngine.Events.UnityAction<Scene, LoadSceneMode> on = null;
            on = (s, m) => { if (s.path != path) return; SceneManager.sceneLoaded -= on; foreach (var a in after) Call(a); loaded = true; };
            SceneManager.sceneLoaded += on;
#if UNITY_EDITOR
            UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode(path, new LoadSceneParameters(LoadSceneMode.Single));
#else
            SceneManager.LoadScene(index, LoadSceneMode.Single);
#endif
            while (!loaded) yield return null;
            Count++; LastTookS = Time.realtimeSinceStartup - t0; LastWhy = why;
            Debug.Log($"CW restart {Count}: the scene is in again after {LastTookS:0.0} s ({resets.Count} static clears, {before.Count} + {after.Count} start-up methods run again)");
            // the black stays until the world is laid and the hull fire burns (the office 12-25: after a death the first picture came
            // with the fire rig not yet set up: no fire, near black, the gauge at -32; about 10 s later it was right). Longest: HoldMaxS.
            float h0 = Time.realtimeSinceStartup; int okFrames = 0; holding = true; string state = "";
            bool lateSaid = false; // the Lead 12-26: the black never lifts as 'not ready'. Past HoldMaxS it stays black and waits (said once); Alt+R is live
            while (true) { okFrames = WorldReady(out state) ? okFrames + 1 : 0; if (okFrames >= 20) break; if (!lateSaid && Time.realtimeSinceStartup - h0 >= HoldMaxS) { lateSaid = true; Debug.LogWarning($"CW restart {Count}: not ready after {HoldMaxS:0} s; the black stays and waits ({state})"); } yield return null; }
            holding = false; LastHeldS = Time.realtimeSinceStartup - h0; LastHeldOk = okFrames >= 20;
            Lift($"restart {Count} ({why})", LastHeldOk, state);
            Debug.Log($"CW restart {Count}: the black screen stayed {LastHeldS:0.0} real s more, until the world was ready ({(LastHeldOk ? "ready for 20 frames" : "NOT ready")}: {state})");
            if (Behind) { yield return null; yield return null; } LiftSeen(); /* START-FREEZE: the lift's own work (the gap reading) is a long frame; the black stays over it */
            driver = null; shown = true; { var bc = GetComponent<Camera>(); if (bc) Destroy(bc); } yield return Watch(); Destroy(gameObject);
        }
        // The first start of a Play (the Lead + the Checker 12-25): black until the world is ready, the same rule as after a death. Asked for by the rig's first frame in the sleeper world.
        bool holding; /// <summary>times Alt+R started a restart over while the black waited</summary>
        public static int AgainInBlack { get; private set; }
        bool first; static bool firstDone; public const float FirstMaxS = 90f; public static float FirstHeldS { get; private set; } = -1f; public static bool FirstHeldOk { get; private set; }
        public static void FirstStart()
        {
            if (firstDone || Count > 0 || driver) return; firstDone = true; firstUp = true;
            var go = new GameObject("CrashWatch first start"); DontDestroyOnLoad(go); var d = go.AddComponent<CrashWatchRestart>(); BlackCam(go); d.first = true; d.StartCoroutine(d.RunFirst());
        }
        // the Lead 12-25: one camera draws plain black under every other while the black screen is up, so the editor never prints "No cameras rendering" over the words during the load. It draws nothing of the world and goes with the black
        static void BlackCam(GameObject go) { var c = go.AddComponent<Camera>(); c.clearFlags = CameraClearFlags.SolidColor; c.backgroundColor = Color.black; c.cullingMask = 0; c.depth = -100f; c.allowHDR = false; c.allowMSAA = false; c.useOcclusionCulling = false; }
        public static int FirstInputHeld { get; private set; } public const string BlackStartKey = "GE.CW.blackStart.realScene"; public static int BlackStartFrames { get; private set; } = -1; static bool firstUp; /// <summary>the black screen is up (first start or restart): no key of the wood, no move, no look</summary>
        public static bool BlackUp => driver || firstUp;
        /// <summary>The Lead 12-26, ONE switch: his keys and his mouse are dead from the moment he falls, through the death line and the black, until "ready" after the restart; the same in the first start's black and after Alt+R. Only Alt+R, Alt+F5 and Alt+F9 stay live.
        /// It is done where the keys come in (the input system's events), so no script of the game has to ask.</summary>
        public static bool KeysDead => driver || firstUp || CrashWatchDeath.Down || AnyDying(); // the Lead 12-26: from the moment he starts to fall (the body's own word), not from the death line 2.2 s later
        static ColdBody[] bodies = new ColdBody[0]; static int bodiesF = -999;
        static bool AnyDying() { if (!Application.isPlaying) return false; if (Time.frameCount - bodiesF >= 10 || System.Array.Exists(bodies, b => !b)) { bodiesF = Time.frameCount; bodies = FindObjectsByType<ColdBody>(FindObjectsSortMode.None); } foreach (var b in bodies) if (b && b.Dying) return true; return false; }
        public static int KeysDropped { get; private set; }
        static readonly Key[] liveKeys = { Key.LeftAlt, Key.RightAlt, Key.R, Key.F5, Key.F9 };
        static bool keysHooked, keysWereDead;
        // The event's own state is rewritten before the input system reads it: every key but the live ones is let go, the mouse's buttons, move and wheel are zero.
        // (Marking the event "handled" was tried first: in this input system (1.20) that no longer keeps the state from the game; F, Q, C, 1, 2, 3 came through as taps every frame.)
        static unsafe void KeysFilter(UnityEngine.InputSystem.LowLevel.InputEventPtr ev, InputDevice dev)
        {
            if (!Application.isPlaying || !CrashWatchRig.PlayOn || !(keysWereDead || KeysDead)) return; // asked at each event, not only once a frame: a key sent in the frame he starts to fall is dropped too
            if (!(dev is Keyboard) && !(dev is Mouse)) return;
            if (ev.IsA<UnityEngine.InputSystem.LowLevel.DeltaStateEvent>()) { var de = UnityEngine.InputSystem.LowLevel.DeltaStateEvent.From(ev); byte* d = (byte*)de->deltaState; for (uint k = 0; k < de->deltaStateSizeInBytes; k++) d[k] = 0; KeysDropped++; return; } // a part-state event: all of it zero (the live keys come as whole states)
            if (!ev.IsA<UnityEngine.InputSystem.LowLevel.StateEvent>()) return;
            var se = UnityEngine.InputSystem.LowLevel.StateEvent.From(ev); byte* st = (byte*)se->state; uint n = se->stateSizeInBytes; bool changed = false;
            if (dev is Keyboard && se->stateFormat == UnityEngine.InputSystem.LowLevel.KeyboardState.Format)
            {
                bool alt = false; foreach (var k in new[] { Key.LeftAlt, Key.RightAlt }) { uint bit = (uint)k; if (bit / 8 < n && (st[bit / 8] & (1 << (int)(bit % 8))) != 0) alt = true; } // the Checker 12-26: R, F5 and F9 pass only WITH Alt (R alone reloaded the rifle)
                for (uint b = 0; b < n; b++) { byte keep = 0; if (alt) foreach (var k in liveKeys) { uint bit = (uint)k; if (bit / 8 == b) keep |= (byte)(1 << (int)(bit % 8)); } byte v = (byte)(st[b] & keep); if (v != st[b]) { st[b] = v; changed = true; } }
            }
            else if (dev is Mouse && se->stateFormat == UnityEngine.InputSystem.LowLevel.MouseState.Format)
            {
                for (uint b = 8; b < n && b < 26; b++) if (st[b] != 0) { st[b] = 0; changed = true; } // after the position: move (8 bytes), wheel (8), buttons (2)
            }
            if (changed) KeysDropped++;
        }
        static void KeysHook()
        {
            KeysDropped = 0; keysWereDead = false; if (keysHooked) return; keysHooked = true;
            InputSystem.onBeforeUpdate += () =>
            {
                if (Application.isPlaying && CrashWatchRig.PlayOn) LockTick();
                bool dead = Application.isPlaying && CrashWatchRig.PlayOn && KeysDead; if (dead == keysWereDead) return; keysWereDead = dead; if (dead && !firstUp) { lockWas = GE.Survival.Core.CursorGate.Locked; LockWasReads++; } /* the Lead 12-26: read at the moment he starts to fall or Alt+R is pressed; the cursor goes free about 0.05 s after the black comes (the office) */ Debug.Log($"CW keys: {(dead ? "dead" : "live again")} at frame {Time.frameCount} (he lies {CrashWatchDeath.Down}, the black up {BlackUp})"); if (!dead) return;
                // what he holds at that moment is let go (W held as he fell walked him on)
                var kb = Keyboard.current; if (kb != null) InputSystem.QueueStateEvent(kb, new UnityEngine.InputSystem.LowLevel.KeyboardState(kb.leftAltKey.isPressed || kb.rightAltKey.isPressed ? System.Array.FindAll(liveKeys, k => kb[k].isPressed) : new Key[0]));
                var ms = Mouse.current; if (ms != null) InputSystem.QueueStateEvent(ms, new UnityEngine.InputSystem.LowLevel.MouseState { position = ms.position.ReadValue() });
            };
            InputSystem.onEvent += KeysFilter;
        }
        IEnumerator RunFirst()
        {
            float h0 = Time.realtimeSinceStartup; int okFrames = 0; string state = "";
#if UNITY_EDITOR
            // the Lead + the office 12-26: a Play from the editor starts in an empty black scene (CwBlackStart), so the black is DRAWN before the world's scene builds itself (the window showed "No cameras rendering" for 10 to 13 s). Three frames of black, then the world's scene comes in the way a restart brings it
            { string real = UnityEditor.SessionState.GetString(BlackStartKey, "");
              if (real != "" && SceneManager.GetActiveScene().path != real)
              {
                  int f0 = Time.frameCount; float w0 = Time.realtimeSinceStartup; while (Time.frameCount < f0 + 3 && Time.realtimeSinceStartup - w0 < 0.5f) yield return null; int drawn = Time.frameCount - f0;
                  Fill(); foreach (var m in resets) Call(m); foreach (var m in assembled) Call(m); foreach (var m in before) Call(m);
                  bool loaded = false; UnityEngine.Events.UnityAction<Scene, LoadSceneMode> on = null;
                  on = (sc, m) => { if (sc.path != real) return; SceneManager.sceneLoaded -= on; foreach (var a2 in after) Call(a2); loaded = true; };
                  SceneManager.sceneLoaded += on; float l0 = Time.realtimeSinceStartup;
                  UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode(real, new LoadSceneParameters(LoadSceneMode.Single));
                  while (!loaded) yield return null; BlackStartFrames = drawn;
                  Debug.Log($"CW first start: the Play began in the empty black scene; {drawn} frames of black were drawn, then the world's scene came in after {Time.realtimeSinceStartup - l0:0.0} s");
              } }
#endif
            // the Lead 12-25 late: no move or look input until the black lifts (a key held from frame one walked him off the start fire, and the black then held its whole 90 s)
            var held = new List<GE.Survival.Core.WalkerInput>();
            bool lateSaid = false; // the Lead 12-26: the black never lifts as 'not ready'; past FirstMaxS it stays black and waits (said once)
            while (true)
            {
                if (driver) { /* the Checker 12-26: Alt+R in the first start's black began a restart BESIDE this wait. The restart takes the black over; this wait ends */ Debug.Log("CW first start: a restart took the black over; the first wait ends"); firstTaken = true; FirstTakenOver++; firstUp = false; Destroy(gameObject); yield break; }
                if (!lateSaid && Time.realtimeSinceStartup - h0 >= FirstMaxS) { lateSaid = true; Debug.LogWarning($"CW first start: not ready after {FirstMaxS:0} s; the black stays and waits ({state})"); }
                foreach (var wi in FindObjectsByType<GE.Survival.Core.WalkerInput>(FindObjectsSortMode.None)) if (wi.enabled) { wi.enabled = false; held.Add(wi); }
                foreach (var wi in held) if (wi && wi.Walker) { wi.Walker.Move = Vector2.zero; wi.Walker.Sprint = false; }
                okFrames = WorldReady(out state) ? okFrames + 1 : 0; if (okFrames >= 20) break; yield return null;
            }
            foreach (var wi in held) if (wi) wi.enabled = true; FirstInputHeld = held.Count;
            FirstHeldS = Time.realtimeSinceStartup - h0; FirstHeldOk = okFrames >= 20;
            Debug.Log($"CW first start: the black screen stayed {FirstHeldS:0.0} real s from the rig's first frame, until the world was ready ({(FirstHeldOk ? "ready for 20 frames" : "NOT ready")}: {state})");
            if (Behind) { Lift("the first start", FirstHeldOk, state); yield return null; yield return null; firstUp = false; } else { firstUp = false; Lift("the first start", FirstHeldOk, state); }
            LiftSeen(); shown = true; Destroy(gameObject);
        }
        /// <summary>the facts of the picture he gets as the black goes, on the real path (a gate reads them; nothing here is set by a gate). The gap rule's last reading of this life is made here</summary>
        public struct LiftFact { public string When, Text; public bool Ready, HandsEmpty, Forced; public int GunDrawn; public float Felt, NearKw; }
        public static readonly List<LiftFact> Lifts = new List<LiftFact>();
        // The Lead 12-26 (the office: after every lift the mouse did not turn the view until a left click). Only a left click locks the cursor (Core/WalkerInput), and the camera turns only while it is locked;
        // a restart unloads the scene and the first start switches WalkerInput off and on, and both free the cursor. As the black lifts the lock is put back: after a death or Alt+R when it was locked
        // at the moment he fell or the key was pressed; at the first start when the game has focus. Never while the test panel is open. Esc frees it as before (WalkerInput), and then it is not asked for again.
        static bool lockWas; static int lockTryUntil = -1; /* the Checker + the Lead 12-26: Alt+R in the FIRST start's black. The keys were dead already, so the lock was never read; that lift asks as the first start does (the game has focus) */ static bool firstTaken; public static int FirstTakenOver { get; private set; } /// <summary>a gate only (a batch run never has focus): stands for "the game has focus". Off by default; no key or panel sets it</summary>
        public static bool ProbeFocus;
        /// <summary>a gate reads these: how often the lock state was read as he fell, and each lift's request</summary>
        public static int LockWasReads { get; private set; } public struct LockFact { public string When; public bool ViaFirst, WasLocked, Focus, PanelOpen, Asked; public CursorLockMode Read; }
        public static readonly List<LockFact> LockAsks = new List<LockFact>();
        static bool PanelOpen() { var pn = FindAnyObjectByType<CrashWatchPanel>(); return pn && pn.Open && GE.Survival.Core.OldHud.Tests; }
        static void LockAtLift(string when)
        {
            bool isFirst = when == "the first start", viaFirst = !isFirst && firstTaken, panel = PanelOpen(), focus = Application.isFocused || ProbeFocus, ask = (isFirst || viaFirst ? focus : lockWas) && !panel; firstTaken = false;
            if (ask) { Cursor.lockState = CursorLockMode.Locked; Cursor.visible = false; lockTryUntil = Time.frameCount + 30; }
            LockAsks.Add(new LockFact { When = when, ViaFirst = viaFirst, WasLocked = lockWas, Focus = focus, PanelOpen = panel, Asked = ask, Read = Cursor.lockState });
            Debug.Log($"CW cursor: as the black lifts ({when}): {(ask ? "the cursor is locked again" : "the cursor is left as it is")} ({(isFirst ? $"the first start, the game has focus {focus}" : viaFirst ? $"a restart begun in the first start's black, the game has focus {focus}" : $"locked when he fell or the key was pressed: {lockWas}")}, the test panel open {panel}); it reads {Cursor.lockState} now");
        }
        // the editor may take the lock a frame late (or refuse it until the Game view has focus): asked again for 30 frames, never after Esc, a panel or a new black
        static void LockTick()
        {
            if (lockTryUntil < 0) return; var kb = Keyboard.current;
            if (Time.frameCount > lockTryUntil || KeysDead || PanelOpen() || (kb != null && kb.escapeKey.isPressed)) { if (Time.frameCount > lockTryUntil) Debug.Log($"CW cursor: 30 frames after the lift it reads {Cursor.lockState}{(Cursor.lockState == CursorLockMode.Locked ? "" : " (NOT locked: in the Editor the Game view may need one click)")}"); lockTryUntil = -1; return; }
            if (Cursor.lockState != CursorLockMode.Locked && Application.isFocused) { Cursor.lockState = CursorLockMode.Locked; Cursor.visible = false; }
        }
        /// <summary>START-FREEZE: every frame over 100 ms in the first 30 s after the black lifts is named (the whole frame, not only my code)</summary>
        public static void LongFrame(float dt) { float since = Time.realtimeSinceStartup - liftT; if (BlackUp) return; if (since < 0f || since > 30f || dt <= 0.1f) return; LongFrames++; Debug.Log($"CW long frame: {dt * 1000f:0} ms, {since:0.0} s after the black lifted (frame {Time.frameCount}; number {LongFrames} since the lift)"); }
        static bool Behind { get { var r = CrashWatchRig.I; return r && r.S && r.S.startBehindBlack; } }
        static void LiftSeen() { liftT = Time.realtimeSinceStartup; LongFrames = 0; }
        static float liftT = -999f; public static int LongFrames { get; private set; }
        static void Lift(string when, bool ready, string state)
        {
            var lsw = System.Diagnostics.Stopwatch.StartNew(); LockAtLift(when); if (Behind && CrashWatchPatrol.I) CrashWatchPatrol.I.WreckReadNow();
            { var pt = CrashWatchPatrol.I; var cm = Camera.main; if (pt && cm) pt.RifleToSight(cm); if (pt && cm) pt.BeamSeenFrom(cm.transform.position, when); }
            var r = CrashWatchRig.I; if (r) r.GapsFinal("as the black lifts: " + when);
            var pat = CrashWatchPatrol.I; var cb = FindAnyObjectByType<ColdBody>(); int drawn = pat ? pat.BodyRifleDrawn() : -1; bool gunOff = pat && (!pat.Gun || !pat.Gun.enabled);
            var f = new LiftFact { When = when, Ready = ready, Forced = CrashWatchPatrol.ProbeRifleInHand, GunDrawn = drawn, HandsEmpty = pat && !pat.HasRifle && drawn == 0 && gunOff, Felt = cb ? cb.FeltNow : -99f, NearKw = NearKw };
            f.Text = $"{when}: ready {ready}; his hands {(f.HandsEmpty ? "empty" : "NOT empty")} (has the rifle {(pat ? pat.HasRifle : false)}, {drawn} gun renderers drawn on him, the gun script off {gunOff}{(f.Forced ? "; a gate FORCED the rifle into his hands" : "")}); felt {f.Felt:0.0}; the fire beside him {f.NearKw:0.00} kW";
            Lifts.Add(f); Debug.Log("CW first picture: " + f.Text); { var tmR = FindAnyObjectByType<CrashWatchRig>(); if (tmR) tmR.TmSay("as the black lifts"); } Debug.Log($"CW lift: the work done as the black lifts took {lsw.Elapsed.TotalMilliseconds:0} ms ({(Behind ? "two frames before the picture, behind the black" : "in the first frame of the picture")})");
        }
        public const float HoldMaxS = 45f; /* was 20: on a loaded PC the world was ready in every part but had not held 20 frames yet, and the black lifted as 'not ready' (seeds 2, 3) */ public static float LastHeldS { get; private set; } = -1f; public static bool LastHeldOk { get; private set; }
        static float HullKw(CrashWatchRig r) { float kw = 0f; if (r) foreach (var p in r.HullFireWood) if (p != null && p.S != null) foreach (var g in p.S) kw += g.Kw; return kw; }
        /// <summary>the world he is shown is the world he plays: both rigs ready, the crash and the hull's night laid, the hull fire giving heat, his body there</summary>
        public static float NearKw { get; private set; }
        public static bool WorldReady(out string state)
        {
            var r = CrashWatchRig.I; var o1 = FindAnyObjectByType<OneRig>(); var cb = FindAnyObjectByType<ColdBody>(); float kw = HullKw(r);
            bool one = o1 && o1.Ready, laid = r && r.CrashLaid, hull = r && r.S && (!r.S.hullNight || r.HullNightLaid || r.HullNightGivenUp), fireOk = r && r.S && (!r.S.hullNight || !r.HullNightLaid || r.S.hullFireLit <= 0 || kw > 0.5f);
            state = $"world rig ready {one}, crash laid {laid}, hull night laid {hull}{(r && r.HullNightGivenUp ? " (GIVEN UP: no hull spot had room; he plays from where he wakes)" : "")}, hull fire {kw:0.00} kW, his body {(cb ? "there" : "missing")}";
            var pat = CrashWatchPatrol.I; bool gun = pat && pat.Armed; state += $", the rifle {(gun ? (pat.HasRifle ? "in his hands" : "laid, his hands empty") : "not handed out yet")}"; // a pistol stood in his hand on the first picture (the gun's start frame, before the rifle is laid)
            // the Checker 12-25: he wakes about 44 m from the hull fire; the fire he SEES first is the start fire beside him. Wait for a fire within 8 m of him too, when the world lights one at the start
            float near = 0f; var fr = FindAnyObjectByType<WoodFireRig>(); var pl = r && r.T != null && r.T.Player ? r.T.Player.transform.position : Vector3.zero;
            if (fr && fr.W != null) foreach (var gr in fr.W.Groups) if (!gr.Held && Vector2.Distance(new Vector2(gr.At.x, gr.At.z), new Vector2(pl.x, pl.z)) < 8f) near += gr.Kw;
            var ns = FindAnyObjectByType<GE.Survival.FireScene.NightScene>(); bool wantNear = ns != null; bool nearOk = !wantNear || near > 0.5f; NearKw = near;
            state += $", the fire beside him {near:0.00} kW{(wantNear ? "" : " (no start fire in this world)")}";
            // START-FREEZE (the Lead 12-28; LAG-1 measured 4 s frames right after the picture): the black also waits for the heavy work that ran in his first frames. A safety: never longer than 20 s after the hull night is laid
            bool settled = true;
            if (r && r.S && r.S.startBehindBlack && hull && r.HullNightLaid)
            {
                var se = CrashWatchSearch.I; var sh = CrashWatchSheet.I; bool a = r.StartSettled, b = !se || se.ExtrasLaid, c = true; /* the sheet's flame check is NOT waited for: it runs on for a long time at about 30 ms a frame */
                settled = (a && b && c) || Time.realtimeSinceStartup - r.HullLaidRealT > 20f; state += $", the start work behind the black: wreck {a}, extra finds {b}{(settled && !(a && b && c) ? " (NOT done after 20 s: the black lifts anyway)" : "")}";
            }
            return one && laid && hull && fireOk && cb && gun && nearOk && settled;
        }

        // what he sees in the first seconds after the black goes (a gate reads these lines)
        bool shown;
        IEnumerator Watch()
        {
            float t0 = Time.realtimeSinceStartup, next = 0f; int f0 = Time.frameCount;
            while (Time.realtimeSinceStartup - t0 < 12f)
            {
                float t = Time.realtimeSinceStartup - t0;
                if (t >= next)
                {
                    next += t < 2f ? 0.5f : 2f; var r = CrashWatchRig.I; var cb = FindAnyObjectByType<ColdBody>(); var o1 = FindAnyObjectByType<OneRig>(); WorldReady(out var st);
                    Debug.Log($"CW restart watch {t:0.0} s after the black went (frame +{Time.frameCount - f0}): {st}, felt {(cb ? cb.FeltNow : -99f):0.0}, warmth {(cb ? cb.Warmth : -1f):0.0}, clock {(o1 && o1.Clock != null ? o1.Clock.Face : "-")}");
                }
                yield return null;
            }
        }

        static void Call(MethodInfo m) { try { m.Invoke(null, null); } catch (System.Exception e) { Debug.LogError($"CW restart: {m.DeclaringType.FullName}.{m.Name} threw: {(e.InnerException ?? e)}"); } }

        static void Fill()
        {
            if (resets != null) return; resets = new List<MethodInfo>(); assembled = new List<MethodInfo>(); before = new List<MethodInfo>(); after = new List<MethodInfo>();
            const BindingFlags all = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
            foreach (var asm in System.AppDomain.CurrentDomain.GetAssemblies())
            {
                if (!asm.GetName().Name.StartsWith("GE.Survival")) continue;
                System.Type[] types; try { types = asm.GetTypes(); } catch (ReflectionTypeLoadException e) { types = e.Types; }
                foreach (var t in types)
                {
                    if (t == null || t == typeof(CrashWatchRestart) || t.Namespace == null || !t.Namespace.StartsWith("GE.Survival") || t.Namespace.Contains("EditorTools")) continue;
                    foreach (var m in t.GetMethods(all))
                    {
                        if (m.GetParameters().Length != 0 || m.IsGenericMethod) continue;
                        var a = m.GetCustomAttribute<RuntimeInitializeOnLoadMethodAttribute>(); if (a == null) continue;
                        if (a.loadType == RuntimeInitializeLoadType.SubsystemRegistration) resets.Add(m);
                        else if (a.loadType == RuntimeInitializeLoadType.AfterAssembliesLoaded) assembled.Add(m); // SWITCH-READ-1: the switch file, after the clears
                        else if (a.loadType == RuntimeInitializeLoadType.BeforeSceneLoad) before.Add(m);
                        else if (a.loadType == RuntimeInitializeLoadType.AfterSceneLoad) after.Add(m);
                    }
                }
            }
        }

        GUIStyle st;
        void OnGUI()
        {
            GUI.depth = -2000; // set in every pass (the office 12-25: set after the Repaint return it did not take, and ColdBody's fade lay over the words)
            if (Event.current.type != EventType.Repaint || shown) return;
            GUI.color = Color.black; GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture); GUI.color = Color.white;
            st ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = Mathf.Max(18, Screen.height / 36) }; st.normal.textColor = Color.white; // the office 12-26: the skin's own label colour is light grey (230 of 255)
            GUI.Label(new Rect(0, 0, Screen.width, Screen.height), first ? "Starting ..." : "Starting again ...", st);
        }
    }

    // His death in the sleeper world (Lead 12-25): the world stops as he falls, one plain line names the key, and that key
    // starts the world again. The old wake-up by the fire (FireScene/ColdBody, 2.5 s after the fall) never comes here.
    public sealed class CrashWatchDeath : MonoBehaviour
    {
        public static bool Stopped { get; private set; }   // he lies dead and the world stands still
        public static string Line { get; private set; } = "";
        public const float AutoAfterS = 3f;                 // real seconds the line stands before the restart comes by itself (the Lead 12-25: death restarts by itself, no key)
        public static bool AutoRestart = true; float stoppedReal;
        public const float StopAfterS = 2.2f;               // game seconds of the fall he sees (the old wake-up came at 2.5)
        ColdBody cb; float diedAt = -1f, nextFind; GUIStyle st;
        public static bool Down { get; private set; }     // from the moment he falls: every prompt of mine is off (the office 12-25: a search line stood beside the death line)
        // mend 8 (12-27, the timed load runs on seed 3): one frame longer than 0.3 game s jumped over BOTH the stop (2.2 s) and the old wake-up (2.5 s):
        // he was moved to the wake spot, his pack was emptied and a death counted before the world stood still. While he falls no frame may count
        // for more than FallFrameS of game time, so the stop always comes first. The engine's own limit is put back as the world stops.
        public const float FallFrameS = 0.1f; static float maxDt0 = -1f; public static int FallCaps;
        // his fall's own clock (ColdBody.dieT, private there; read, never written): my own count began a frame or two late, and on long frames that was up to 0.67 s
        static readonly System.Reflection.FieldInfo dieTF = typeof(ColdBody).GetField("dieT", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic); public static bool ProbeWrongClock; /* a gate: ask for a field name that is not there, to run the error path once */ static System.Reflection.FieldInfo FallF => ProbeWrongClock ? typeof(ColdBody).GetField("dieT_not_there_asked_by_the_gate", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic) : dieTF;
        static bool clockSaid; public static float LastStopAt = -1f; public static bool FallClockRead => FallF != null;
        float FallS() { if (FallF != null && cb) { float v = (float)FallF.GetValue(cb); if (v >= 0f) return v; }
            // the Lead + the Checker 12-27: no silent fall back. With no clock to read (the field renamed) this says so loudly, once, and stops the world at once:
            // my own count can begin up to 0.67 s late, so no margin on it is safe against the old wake-up at 2.5 s. He loses the sight of his fall, never his pack
            if (FallF == null && !clockSaid) { clockSaid = true; Debug.LogError("CW death: ColdBody's fall clock (the private field dieT) was NOT FOUND. The death stop cannot be timed; the world stops the moment he falls. Mend CrashWatchDeath or give ColdBody a read-only clock"); }
            return FallF == null ? StopAfterS : Time.time - diedAt; }
        static void CapOn() { if (maxDt0 >= 0f) return; maxDt0 = Time.maximumDeltaTime; Time.maximumDeltaTime = Mathf.Min(maxDt0, FallFrameS); FallCaps++; }
        static void CapOff() { if (maxDt0 < 0f) return; Time.maximumDeltaTime = maxDt0; maxDt0 = -1f; }
        public static void Clear() { Stopped = false; Line = ""; Down = false; CapOff(); }
        void OnDestroy() { CapOff(); if (Stopped && !CrashWatchRestart.Busy) { Time.timeScale = 1f; Clear(); } }

        void Update()
        {
            if (!CrashWatchRig.PlayOn || CrashWatchRestart.Busy) return;
            if (!cb) { if (Time.unscaledTime < nextFind) return; nextFind = Time.unscaledTime + 0.5f; cb = FindAnyObjectByType<ColdBody>(); if (!cb) return; }
            if (diedAt < 0f) { if (cb.Dying) { diedAt = Time.time; Down = true; CapOn(); } return; }
            if (!Stopped && FallS() >= StopAfterS)
            {
                LastStopAt = FallS(); Stopped = true; CapOff(); string cause = string.IsNullOrEmpty(cb.Cause) ? "" : $" ({cb.Cause})";
                Line = AutoRestart ? $"You died{cause}." : $"You died{cause}. Press Alt+R to start again."; stoppedReal = Time.unscaledTime;
                Debug.Log($"CW death: the world stands still; the line reads: {Line}");
            }
            if (!Stopped) return;
            Time.timeScale = 0f; // every frame: nothing else may let the world run on under a dead man
            var kb = Keyboard.current;
            if (kb != null && (kb.leftAltKey.isPressed || kb.rightAltKey.isPressed) && kb.rKey.wasPressedThisFrame) CrashWatchRestart.Go("Alt+R after his death");
            else if (AutoRestart && Time.unscaledTime - stoppedReal >= AutoAfterS) CrashWatchRestart.Go($"by itself, {Time.unscaledTime - stoppedReal:0.0} real seconds after the line came");
        }

        void OnGUI()
        {
            GUI.depth = -1500; if (!Stopped || Event.current.type != EventType.Repaint) return;
            // // over every other screen layer: the office 12-25 read the line as very dim
            GUI.color = new Color(0f, 0f, 0f, 0.6f); GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture); GUI.color = Color.white;
            st ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = Mathf.Max(24, Screen.height / 24), wordWrap = true, fontStyle = FontStyle.Bold }; st.normal.textColor = Color.white;
            GUI.Label(new Rect(Screen.width * 0.1f, 0, Screen.width * 0.8f, Screen.height), Line, st);
        }
    }
}
