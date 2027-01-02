using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.Loop.GunPlay;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Shepherd.Room.EditorTools
{
    // SHEPHERD-FIGHT-1: play the room, build it, and a bot that fights in it with his own body, camera and rifle.
    public static class RoomTools
    {
        const string ScenePath = "Assets/_Survival/Shepherd/Room/Scenes/Survival_ShepherdRoom.unity", Key = "GE.ShepherdRoom.Play", GateKey = "GE.ShepherdRoom.Gate";
        [InitializeOnLoadMethod] static void AfterReload() { if (SessionState.GetBool(Key, false)) ShepherdRoom.ForceOn = true; EditorApplication.playModeStateChanged += s => { if (s == PlayModeStateChange.EnteredEditMode) { SessionState.SetBool(Key, false); ShepherdRoom.ForceOn = false; } }; if (SessionState.GetBool(GateKey, false)) RoomGate.Hook(); }
        [MenuItem("GE/Play the Shepherd's fight (test room)", priority = -99)]
        public static void Play()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return; if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            EditorSceneManager.OpenScene(ScenePath); SessionState.SetBool(Key, true); ShepherdRoom.ForceOn = true; EditorApplication.EnterPlaymode();
        }
        /// <summary>The bot. Env ROOM_OUT = folder for its pictures; ROOM_STAGES = which parts (1234), all when empty</summary>
        public static void Gate() { SessionState.SetBool(GateKey, true); RoomGate.Hook(); Play(); }

        /// <summary>The room alone as a game. Env GE_BUILD_OUT = the exe</summary>
        public static void Build()
        {
            var bad = BuildKeep.Missing(); foreach (var b in bad) Debug.LogError("ROOM build would lose: " + b); if (bad.Count > 0) { EditorApplication.Exit(1); return; }
            var r = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = new[] { ScenePath }, locationPathName = Environment.GetEnvironmentVariable("GE_BUILD_OUT"), target = BuildTarget.StandaloneWindows64, targetGroup = BuildTargetGroup.Standalone, options = BuildOptions.None });
            Debug.Log($"ROOMBUILD {r.summary.result}, {r.summary.totalErrors} errors, {r.summary.totalSize / 1048576} MB, {r.summary.totalTime.TotalSeconds:0} s"); EditorApplication.Exit(r.summary.result == BuildResult.Succeeded ? 0 : 1);
        }
    }

    static partial class RoomGate
    {
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static bool hooked; static int errors, fails; static bool flood; static string outDir; static ShepherdRoom R => ShepherdRoom.I; static ShepherdDriver F => R.Fight; static PatrolSquad Q => F.Squad; static Camera shot; static double began;
        public static void Hook() { if (hooked) return; hooked = true; EditorApplication.update += Step; Application.logMessageReceived += Log; began = EditorApplication.timeSinceStartup; }
        static void Log(string m, string st, LogType t) { if (t == LogType.Exception || t == LogType.Error || t == LogType.Assert) { if (st != null && st.Contains("UnityEditor.Search")) return; /* Unity's own search window */ errors++; } if (t == LogType.Exception && m.Contains("StackOverflow")) flood = true; }
        /// <summary>While it films: going from one test step to the next costs no frame (a clip must not miss any)</summary>
        static bool tight;
        static void Step()
        {
            if (flood || errors > 200 || EditorApplication.timeSinceStartup - began > 1500) { Debug.Log($"ROOMGATE FAIL: stopped, {(flood ? "a loop without end" : errors > 200 ? "a flood of errors" : "out of time")}"); fails++; End(); return; } if (!EditorApplication.isPlaying || EditorApplication.isCompiling) return;
            if (jobs.Count == 0) { outDir = Environment.GetEnvironmentVariable("ROOM_OUT") ?? "Logs/room"; Directory.CreateDirectory(outDir); jobs.Push(All()); }
            GateInput.Tick(); try { bool more = true; while (more) { more = false; var j = jobs.Peek(); if (!j.MoveNext()) { jobs.Pop(); if (jobs.Count == 0) End(); else more = tight; } else if (j.Current is IEnumerator k) { jobs.Push(k); more = tight; } } } catch (Exception e) { Debug.LogException(e); fails++; End(); }
        }
        static void End() { EditorApplication.update -= Step; SessionState.SetBool("GE.ShepherdRoom.Gate", false); SessionState.SetBool("GE.ShepherdRoom.Play", false); Debug.Log($"ROOMGATE done: {fails} failed, {errors} errors in the log"); EditorApplication.Exit(fails + errors > 0 ? 1 : 0); }
        static void Check(bool ok, string s) { if (!ok) fails++; Debug.Log($"ROOMGATE {(ok ? "pass" : "FAIL")}: {s}"); }
        static IEnumerator Secs(float s) { float t = Time.time + s; while (Time.time < t) yield return null; }
        static IEnumerator Until(Func<bool> f, float s) { float t = Time.time + s; while (!f() && Time.time < t) yield return null; }
        static IEnumerator Pic(string name) { ScreenCapture.CaptureScreenshot(Path.GetFullPath(Path.Combine(outDir, name + ".png"))); yield return null; yield return null; }
        /// <summary>A picture from beside the machine, with his camera's own look</summary>
        static IEnumerator Look(string name, Vector3 from, Vector3 at)
        {
            if (!shot) { shot = new GameObject("gate camera").AddComponent<Camera>(); } var m = Camera.main; shot.CopyFrom(m); var a = shot.GetComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>() ?? shot.gameObject.AddComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>(); a.renderPostProcessing = true; shot.depth = 50; shot.fieldOfView = 50f; shot.transform.position = from; shot.transform.LookAt(at); shot.enabled = true; yield return null; yield return Pic(name); shot.enabled = false; yield return null;
        }
        static Vector3 By(float right, float up, float ahead) => Q.At + Quaternion.Euler(0f, F.Crane.Yaw, 0f) * new Vector3(right, up, ahead);
        static bool Aim(Vector3 at, float tol = 0.5f)
        {
            var cam = R.T.Camera; float sens = Mathf.Max(1e-4f, cam.Settings.mouseSens); var d = at - cam.transform.position; float m = new Vector2(d.x, d.z).magnitude; float ey = Mathf.DeltaAngle(cam.Yaw, Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg), ep = Mathf.Atan2(-d.y, Mathf.Max(0.05f, m)) * Mathf.Rad2Deg - cam.Pitch;
            GateInput.MoveDelta(new Vector2(Mathf.Clamp(ey * 0.6f, -25f, 25f) / sens, -Mathf.Clamp(ep * 0.6f, -15f, 15f) / sens)); return Mathf.Abs(ey) < tol && Mathf.Abs(ep) < tol * 1.5f;
        }
        static IEnumerator WalkTo(Vector3 p, float near, float s, Func<bool> stop = null)
        {
            float t = Time.time + s; GateInput.Hold(UnityEngine.InputSystem.Key.W, true); while (Time.time < t && Vector3.ProjectOnPlane(p - R.Me, Vector3.up).magnitude > near && !(stop != null && stop())) { Aim(new Vector3(p.x, R.T.Camera.transform.position.y - 0.5f, p.z)); yield return null; } GateInput.Hold(UnityEngine.InputSystem.Key.W, false); yield return null;
        }
        /// <summary>He shoots at a place until it is done. In bursts, with the real gun and its spread</summary>
        static IEnumerator Shoot(Func<Vector3> at, Func<bool> done, float s, bool refill = true)
        {
            float t = Time.time + s; LoopGun.GateAim = true; while (Time.time < t && !done()) { bool on = Aim(at()); LoopGun.GateTrigger = on && !R.Gun.Reloading; if (refill && R.Gun.InMag < 3) R.Gun.GateFill(); yield return null; } LoopGun.GateTrigger = LoopGun.GateAim = false; yield return null;
        }
        static void Stand(Vector3 p, float yaw) { p.y = R.T.Ground.SurfaceHeight(p.x, p.z); R.One.Move.Place(p, yaw); R.T.Camera.Yaw = yaw; }

        static IEnumerator All()
        {
            Time.captureFramerate = 30; yield return Until(() => R && R.Ready, 240f); if (!R || !R.Ready) { Check(false, "the room came up"); yield break; } Check(true, $"the room came up at {Time.time:0} s"); GateInput.Begin(); yield return null; yield return GateInput.Click(); if (LoopModes.Active) { yield return GateInput.Tap(LoopModes.SwitchKey); yield return Secs(1.2f); } Check(R.Gun.enabled, $"the rifle is in his hands (mode key refused: '{LoopModes.RefusedWhy}', bar place {R.Bag.Inv.Selected}, has a weapon {LoopModes.HasWeapon})"); var st = Environment.GetEnvironmentVariable("ROOM_STAGES"); if (string.IsNullOrEmpty(st)) st = "1234";
            if (st.Contains('L')) { yield return LeapCheck(); yield break; } if (st.Contains('1')) yield return One(); if (st.Contains('2')) yield return Two(); if (st.Contains('3')) yield return Three(); if (st.Contains('4')) yield return Four(); if (st.Contains('5')) yield return Five(); if (st.Contains('6')) yield return Six(); if (st.Contains('7')) yield return Seven(); if (st.Contains('8')) yield return Eight(); if (st.Contains('9')) yield return Nine(); if (st.Contains('a')) yield return Ten(); if (st.Contains('b')) yield return Eleven(); if (st.Contains('c')) yield return Twelve(); if (st.Contains('d')) yield return Thirteen(); if (st.Contains('e')) yield return Fourteen(); if (st.Contains('f')) yield return Fifteen(); if (st.Contains('g')) yield return Sixteen(); if (st.Contains('h')) yield return Seventeen(); if (st.Contains('i')) yield return Eighteen(); if (st.Contains('j')) yield return Nineteen(); if (st.Contains('k')) yield return Twenty(); GateInput.End();
        }
        static IEnumerator One()
        {   // it wanders, sees, plants, hammers; he walks up to it
            R.GateSafe = true; yield return Secs(1f); yield return Pic("1_start"); var a = Q.At; float walked = 0f; var was = a; float t = Time.time + 25f; bool stood = false; while (Time.time < t) { walked += Vector3.Distance(was, Q.At); was = Q.At; stood |= Q.State == ShepherdState.Looks; yield return null; }
            Check(walked > 5f, $"it wandered {walked:0.0} m in 25 s, farthest allowed {ShepherdNumbers.Now.fightHomeM:0} m, it {(stood ? "also stood" : "did not stand")}; {Q.Rollers.Count} rollers with it"); Check(!Q.Fights && !F.Saw, $"it has not seen him from {Vector3.Distance(Q.At, R.Me):0} m");
            yield return Look("1_crane_front", By(3.5f, 2.2f, 8f), By(0f, 2.3f, 0f)); yield return Look("1_crane_side", By(9f, 2.5f, 0f), By(0f, 2.3f, 0f)); yield return Look("1_crane_back", By(-4f, 2.5f, -9f), By(0f, 2.3f, 0f));
            yield return WalkTo(R.StartAt + R.Forward * 38f + Vector3.Cross(Vector3.up, R.Forward) * 2f, 1f, 40f, () => Q.Fights); yield return Until(() => Q.Fights, 40f); Check(Q.Fights, $"it saw him at {Vector3.Distance(Q.At, R.Me):0.0} m"); if (!Q.Fights) yield break;
            yield return Until(() => Q.State == ShepherdState.Plants && Q.PlantT > 1.2f, 12f); yield return Look("1_windup", By(8f, 2.5f, 3f), By(0f, 3f, 0f)); yield return Until(() => Q.PlantT > 2.2f || Q.State == ShepherdState.Stands, 6f); yield return Look("1_swing", By(8f, 2.5f, 3f), By(0f, 3f, 0f)); yield return Until(() => Q.State == ShepherdState.Stands, 6f); Check(Q.State == ShepherdState.Stands, "the staff stands"); yield return Look("1_planted", By(8f, 2.5f, 3f), By(0f, 3f, 1f));
            F.Shake.Most = 0f; var cam0 = Camera.main.transform.position; int b = F.Blows; float t0 = Time.time; yield return Until(() => F.Blows >= b + 4, 40f); Check(F.Shake.Most > 0.02f, $"the camera shook at the blows: {F.Shake.Most:0.00} of 1 at {Vector3.Distance(cam0, Q.At):0} m"); Check(F.Blows >= b + 4, $"4 blows in {Time.time - t0:0.0} s; {F.Woke} woken"); yield return Until(() => Q.Rollers.Any(r => r.State == RollerState.Bulging && r.RiseLeft < 0.3f), 6f); var x = Q.Rollers.FirstOrDefault(r => r.Under); if (x != null) { yield return Look("1_bulge", x.At + new Vector3(2.5f, 1.3f, 2.5f), x.At + Vector3.up * 0.3f); yield return Until(() => x.State != RollerState.Bulging, 3f); yield return Secs(0.1f); yield return Look("1_burst", x.At + new Vector3(2.5f, 1.3f, 2.5f), x.At + Vector3.up * 0.3f); } yield return Pic("1_his_view");
        }
        static IEnumerator Two()
        {   // the waking runs to the cap, they come and bite; then without the helper he dies and the room begins again
            R.GateSafe = true; if (!Q.Fights) { Stand(Q.At - R.Forward * 18f, R.StartYaw); yield return Until(() => Q.Fights, 30f); } float t = Time.time + 100f; float next = 0f; while (Time.time < t) { Aim(Q.At + Vector3.up * 2f); if (Time.time > next) { next = Time.time + 10f; Debug.Log($"ROOMGATE awake {Q.Rollers.Count}, near him {Q.Rollers.Count(r => (r.At - R.Me).magnitude < 5f)}, bites {F.Bites}, blows {F.Blows}, state {Q.State}"); } yield return null; }
            Check(F.MostAwake > 15 && F.MostAwake <= F.Tier.Cap, $"awake at most {F.MostAwake} of {F.Tier.Cap}"); Check(F.Bites > 3, $"{F.Bites} bites in 70 s"); yield return Pic("2_swarm_his_view"); yield return Look("2_swarm", R.Me + new Vector3(6f, 4f, 6f), R.Me + Vector3.up);
            int round = R.Rounds; R.GateSafe = false; float t0 = Time.time; yield return Until(() => R.Body.Dying, 60f); Check(R.Body.Dying, $"without the helper he died in {Time.time - t0:0.0} s"); yield return Secs(1f); yield return Pic("2_dying"); yield return Until(() => R.Rounds > round, 8f); yield return Secs(4f); Check(R.Rounds > round && !R.Body.Dying && R.Body.Health > 99f && Vector3.Distance(R.Me, R.StartAt) < 3f && !Q.Fights, $"the room began again: health {R.Body.Health:0}, {Vector3.Distance(R.Me, R.StartAt):0.0} m from the start, {Q.Rollers.Count} rollers");
        }
        static IEnumerator Fresh(Vector3 beside, string say) { R.GateSafe = true; R.Restart("gate"); yield return Secs(1f); Q.At = R.StartAt + R.Forward * ShepherdNumbers.Now.fightAwayM; yield return null; Stand(Q.At + beside, Flatten(-beside)); yield return Secs(0.5f); Debug.Log("ROOMGATE -- " + say); }
        static float Flatten(Vector3 d) => Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
        /// <summary>He goes to a place this far from it from where a round would reach its body</summary>
        static void ClearLine(float most) { for (float m = most; m > 23f; m -= 2f) for (int i = 0; i < 48; i++) { var p = Q.At + Quaternion.Euler(0f, i * 7.5f, 0f) * -R.Forward * m; p.y = R.T.Ground.SurfaceHeight(p.x, p.z); var eye = p + Vector3.up * 1.7f; if (Physics.Linecast(eye, F.Crane.CoreAt, out var h) && h.collider.GetComponentInParent<CranePart>()) { Stand(p, Quaternion.LookRotation(Q.At - p).eulerAngles.y); return; } } Debug.Log("ROOMGATE no clear line found"); }
        static IEnumerator Seven()
        {   // an open side stays open, and its rollers stand before it
            yield return Fresh(-R.Forward * 16f, "the rollers protect the open side"); yield return Until(() => Q.Fights, 40f); yield return Until(() => Q.State == ShepherdState.Stands && F.Blows > 1, 40f); string side = F.Crane.SideOf(Camera.main.transform.position, F.Crane.CoreAt); int told = 0; void Told(PlateLoss p) { if (p.Side == side && p.Way.sqrMagnitude > 0.9f) told++; } Q.PlateLost += Told;
            yield return Shoot(() => F.Crane.PlaceOf("shepherd_" + side), () => Q.Life.Lost("shepherd_" + side), 70f); Q.PlateLost -= Told; Check(told == 1 && Q.OpenSides.Count == 1 && Q.OpenSides[0].Side == side, $"the {side} plate is off, told {told} time(s), open sides {Q.OpenSides.Count}"); if (Q.OpenSides.Count == 0) yield break; float yaw = F.Crane.Yaw, t = Time.time;
            Q.Rollers.Clear(); /* the ones on him stay on him (rule 7): new ones come up */ for (float end = Time.time + 45f, next = 0f; Time.time < end && Q.Wall.Count < 3;) { if (Time.time >= next) { next = Time.time + 0.5f; Q.HitShepherd(0, R.Me, "shepherd_core", 0.5f); } yield return null; } float off = Vector3.Angle(Q.Wall.Foot - Q.At, Q.OpenSides[0].Way), turned = Mathf.Abs(Mathf.DeltaAngle(yaw, F.Crane.Yaw)); Check(Q.Wall.Count > 0 && off < ShepherdNumbers.Now.guardOpenDeg + 1f, $"after {Time.time - t:0.0} s {Q.Wall.Count} rollers stand before the hole, {off:0} degrees aside of it"); Check(turned < 1f, $"its body did not turn the hole away: {turned:0.0} degrees"); yield return Pic("7_guard_hole"); yield return Look("7_guard_hole_side", Q.At + Q.OpenSides[0].Way * 9f + Vector3.Cross(Vector3.up, Q.OpenSides[0].Way) * 6f + Vector3.up * 3f, Q.At + Vector3.up * 1.5f);
        }
        static IEnumerator Six()
        {   // shot by someone it does not see: a little harm, much harm, it comes; and it gives up
            var n = ShepherdNumbers.Now; float kd = n.knownDayM, kn = n.knownNightM; n.knownDayM = n.knownNightM = 1f; yield return Fresh(-R.Forward * 42f, "shot from out of its sight"); R.GateSafe = true; var face = Q.Face; int t0 = Q.Search.Times;
            float h = Q.Life.Left("shepherd_front") + Q.Life.Left("shepherd_back"); Check(!Q.Fights, "it does not see him from 42 m"); Q.HitShepherd(0, R.Me, "shepherd_right", 14f); Q.HitShepherd(1, R.Me, "shepherd_left", 14f); yield return Secs(4f); Check(!Q.Search.On, "two rounds: it does not heed them");
            ClearLine(36f); yield return Secs(0.5f); bool all() => Q.Search.On; yield return Shoot(() => F.Crane.CoreAt, all, 30f); Check(Q.Search.On, $"it begins to look: {F.Log.LastOrDefault()}; broken: {string.Join(" ", F.Broken)}"); if (!Q.Search.On) yield break; float y0 = F.Crane.Yaw, t = Time.time; yield return Until(() => Q.Search.Phase != SearchPhase.Turns, 25f);
            Check(Mathf.Abs(Mathf.DeltaAngle(y0, F.Crane.Yaw)) < 4f, $"its hood came round alone in {Time.time - t:0.0} s, its body turned {Mathf.Abs(Mathf.DeltaAngle(y0, F.Crane.Yaw)):0} degrees"); yield return Pic("6_it_looks"); var at = Q.At; yield return Secs(12f); Check(Flat2(Q.At - at) > 1f, $"it walks there: {Flat2(Q.At - at):0.0} m in 12 s, {Vector3.Distance(Q.At, R.Me):0} m from him"); yield return Until(() => Q.Fights, 180f); /* in thick snowfall it sees 18 m, at 0.26 m/s */ Check(Q.Fights, $"it sees him at {Vector3.Distance(Q.At, R.Me):0.0} m and fights"); yield return Until(() => Q.State == ShepherdState.Plants || Q.State == ShepherdState.Stands, 5f); Check(!Q.Search.On && Q.State != ShepherdState.Walks, "then it swings");
            yield return Fresh(-R.Forward * 58f, "nobody found"); var was = F.Players; F.Players = () => Array.Empty<Seen>(); Q.Path.Stand(99f); yield return null; var src = Q.At - R.Forward * 9f; Q.HitShepherd(0, src, "shepherd_back", 500f); Check(Q.Search.On, "a lost plate: at once"); t = Time.time; yield return Until(() => !Q.Search.On, 200f); Check(!Q.Search.On && !Q.Fights, $"it gave up after {Time.time - t:0} s, {Flat2(Q.At - src):0.0} m from the place"); F.Players = was; n.knownDayM = kd; n.knownNightM = kn;
        }
        static IEnumerator Three()
        {   // plates, the core on the open side, both modules, its death: with the real rifle
            yield return Fresh(-R.Forward * 16f, "front plate and core"); yield return Until(() => Q.Fights, 40f); yield return Until(() => Q.State == ShepherdState.Stands, 20f);
            string side = F.Crane.SideOf(Camera.main.transform.position, F.Crane.CoreAt), plate = "shepherd_" + side; float h0 = Q.Life.Health; yield return Shoot(() => F.Crane.PlaceOf(plate), () => Q.Life.Lost(plate), 70f); Check(Q.Life.Lost(plate), $"the {side} plate came off; health {h0:0} -> {Q.Life.Health:0}, broken: {string.Join(" ", F.Broken)}"); yield return Pic("3_plate_off_his_view"); yield return Look("3_core_open", F.Crane.CoreAt + (R.Me - Q.At).normalized * 5f + Vector3.up * 0.7f, F.Crane.CoreAt);
            var by = new Dictionary<string, float>(); void Tally(ShepherdHit x) { by.TryGetValue(x.Part, out var was); by[x.Part] = was + x.Strength; } Q.WasHit += Tally; float h1 = Q.Life.Health, c1 = Q.Life.Left("shepherd_core"); yield return Shoot(() => F.Crane.CoreAt, () => Q.Life.Left("shepherd_core") < c1 * 0.5f || Q.State == ShepherdState.Dead, 30f); Debug.Log($"ROOMGATE aimed at the open core: {c1 - Q.Life.Left("shepherd_core"):0} of {h1 - Q.Life.Health:0} harm went into it; by part: {string.Join(", ", by.Select(x => $"{x.Key} {x.Value:0}"))}"); Q.WasHit -= Tally; { var l = Q.Life; string cs = F.Crane.SideOf(R.Me, F.Crane.CoreAt); float body = l.Health, glow = F.Crane.Vitals.Glow; Q.HitShepherd(0, R.Me, "shepherd_core", l.Left("shepherd_core") - l.Most("shepherd_core") * 0.2f, cs); yield return Secs(0.1f); Check(!l.Dead && Mathf.Approximately(l.Health, body) && Q.CoreBright > glow, $"the core at {l.Left("shepherd_core"):0} of {l.Most("shepherd_core"):0}: its light is {Q.CoreBright:0.00} of 1 (without the flicker), was {glow:0.00}; the body still has {l.Health:0}"); float lo = 9f, hi = 0f; for (float u = Time.time + 2f; Time.time < u;) { float g = F.Crane.Vitals.Glow; lo = Mathf.Min(lo, g); hi = Mathf.Max(hi, g); yield return null; } Check(lo < hi * 0.6f && hi > 2f, $"under a quarter it flickers: {lo:0.00} to {hi:0.00}"); yield return Look("3_core_bright", F.Crane.CoreAt + (R.Me - Q.At).normalized * 5f + Vector3.up * 0.7f, F.Crane.CoreAt); }
            Q.HitShepherd(0, R.Me, "shepherd_core", 9999f); yield return null; Check(Q.State == ShepherdState.Dead, $"it died through the open core, {Q.Rollers.Count} rollers left"); Check(Q.Life.Lost("shepherd_core") && Mathf.Approximately(Q.Life.Health, 0f), $"its core is destroyed: {R.Line}"); yield return Until(() => Q.BurstLeft <= 0f, 3f); yield return Secs(0.1f); yield return Pic("3_core_bursts"); yield return Secs(2.5f); yield return Look("3_dead", By(7f, 4f, 7f), Q.At + Vector3.up); yield return Pic("3_dead_his_view");
            yield return Fresh(-R.Forward * 20f, "arm drive"); yield return Until(() => Q.State == ShepherdState.Stands, 40f); Stand(Q.At + Quaternion.Euler(0f, F.Crane.Yaw, 0f) * new Vector3(14f, 0f, 2f), 0f); yield return Shoot(() => F.Crane.PlaceOf("shepherd_shoulder"), () => Q.Life.Lost("shepherd_shoulder"), 70f); Check(Q.Life.Lost("shepherd_shoulder"), "the shoulder guard came off"); yield return Shoot(() => F.Crane.PlaceOf("shepherd_arm_drive"), () => Q.Life.Lost("shepherd_arm_drive"), 90f); Check(Q.Life.Lost("shepherd_arm_drive"), "the arm drive broke"); yield return Secs(2f); { var g = GameObject.Find("plate shepherd_shoulder"); float up = g ? g.GetComponent<Collider>().bounds.center.y - Q.At.y : 99f; Check(up < 1.5f, $"the guard that came off lies down, {up:0.0} m over its feet"); } int b = F.Blows; yield return Secs(6f); Check(F.Blows == b, $"no blow in 6 s after it (state {Q.State})"); yield return Look("3_arm_dead", By(8f, 2.5f, 4f), By(0f, 2.5f, 0f));
            { float b0 = Q.Life.Health, c0 = Q.Life.Left("shepherd_core"); yield return Shoot(() => F.Crane.PlaceOf("shepherd_arm_drive"), () => Q.Life.Health < b0 - 200f, 40f); Check(Q.Life.Health < b0 && Q.Life.Left("shepherd_core") == c0, $"rounds where the broken drive hangs wear the body: {b0:0} -> {Q.Life.Health:0}, the core keeps {Q.Life.Left("shepherd_core"):0}"); Q.HitShepherd(0, R.Me, "shepherd_arm_drive", 99999f); } yield return null; Check(Q.State == ShepherdState.Dead && !Q.Life.Lost("shepherd_core") && Q.Life.Whole().Contains("shepherd_core"), $"killed the slow way its core is whole: {Q.Life.Left("shepherd_core"):0} of {Q.Life.Most("shepherd_core"):0}; {R.Line}"); yield return Secs(2.5f); yield return Look("3_dead_core_whole", By(7f, 4f, 7f), Q.At + Vector3.up);
            yield return Fresh(-R.Forward * 20f, "walk drive"); yield return Until(() => Q.State == ShepherdState.Stands, 40f); Stand(Q.At + Quaternion.Euler(0f, F.Crane.Yaw, 0f) * new Vector3(-14f, 0f, 0f), 0f); yield return Shoot(() => F.Crane.PlaceOf("shepherd_hip"), () => Q.Life.Lost("shepherd_hip"), 70f); Check(Q.Life.Lost("shepherd_hip"), "the hip guard came off"); yield return Shoot(() => F.Crane.PlaceOf("shepherd_walk_drive"), () => Q.Life.Lost("shepherd_walk_drive"), 90f); Check(Q.Life.Lost("shepherd_walk_drive"), "the walk drive broke"); var at = Q.At; b = F.Blows; yield return Secs(6f); Check(Vector3.Distance(at, Q.At) < 0.05f && F.Blows > b, $"it stands where it was and still hammers ({F.Blows - b} blows)"); yield return Look("3_leg_dead", By(-8f, 2.5f, 4f), By(0f, 2.5f, 0f));
        }
        static IEnumerator Four()
        {   // the guard wall, then the piles: under him on the iron block, and the wooden block eaten
            yield return Fresh(-R.Forward * 24f, "guard wall"); yield return Until(() => Q.State == ShepherdState.Stands, 40f); yield return Secs(24f); float t = Time.time + 45f; int best = 0; bool seen = false; yield return Shoot(() => F.Crane.CoreAt, () => { if (Q.Wall.Count > best) best = Q.Wall.Count; return best >= 4 || Time.time > t; }, 50f); Check(best >= 3, $"{best} rollers in the wall at once, height {Q.Wall.Height:0.0} m, {Q.Rollers.Count} awake, {Q.Rollers.Count(r => r.State == RollerState.Free)} still attack"); seen = Q.Wall.Up; if (seen) yield return Look("4_wall", Q.Wall.Foot + Quaternion.Euler(0f, 60f, 0f) * (R.Me - Q.At).normalized * 9f + Vector3.up * 3f, Q.Wall.Foot + Vector3.up); yield return Pic("4_wall_his_view");
            int k = F.Killed; if (seen) { yield return Shoot(() => { var w = Q.Rollers.Where(r => r.State == RollerState.InWall).OrderBy(r => r.At.y).FirstOrDefault(); return w != null ? F.BodyOf(w) : F.Crane.CoreAt; }, () => F.Killed >= k + 2, 20f); Check(F.Killed >= k + 2, "two of the wall shot"); }
            yield return Fresh(-R.Forward * 20f, "pile at the iron block"); var iron = R.Pieces.First(p => p.Kind == BarrierKind.Metal).transform.position; yield return Until(() => Q.Fights, 40f); yield return OnTop(iron); yield return Secs(60f); Check(F.Snaps + F.Heaps > 0, $"on iron: {F.Snaps} snapped on, {F.Heaps} piles, highest {F.HighestPile:0.0} m, {F.WentOver} over, {F.Bites} bites; he stands {R.Me.y - iron.y:0.0} m over its middle"); yield return Look("4_iron", iron + new Vector3(7f, 5f, 7f), iron);
            yield return Fresh(-R.Forward * 20f, "pile at the wooden block"); var woodP = R.Pieces.First(p => p.name == "wooden block"); var w0 = woodP.transform.position; yield return Until(() => Q.Fights, 40f); yield return OnTop(w0); float t1 = Time.time; bool pic = false; while (Time.time - t1 < 90f && woodP.Blocking) { if (!pic && F.HighestPile > 1.2f) { pic = true; yield return Look("4_pile", w0 + new Vector3(7f, 4f, 7f), w0); } yield return null; } Check(F.Heaps > 0, $"on wood: {F.Heaps} piles, highest {F.HighestPile:0.0} m, {F.WentOver} over, {F.Bites} bites, the block {(woodP.Blocking ? $"has {woodP.Health:0} left" : $"fell after {Time.time - t1:0} s")}"); yield return Look("4_wood_end", w0 + new Vector3(7f, 4f, 7f), w0);
            yield return LowDoor();
        }
    }
}
