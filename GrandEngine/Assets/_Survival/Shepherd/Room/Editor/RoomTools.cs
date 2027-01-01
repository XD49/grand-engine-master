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
        static void Step()
        {
            if (flood || errors > 200 || EditorApplication.timeSinceStartup - began > 1500) { Debug.Log($"ROOMGATE FAIL: stopped, {(flood ? "a loop without end" : errors > 200 ? "a flood of errors" : "out of time")}"); fails++; End(); return; } if (!EditorApplication.isPlaying || EditorApplication.isCompiling) return;
            if (jobs.Count == 0) { outDir = Environment.GetEnvironmentVariable("ROOM_OUT") ?? "Logs/room"; Directory.CreateDirectory(outDir); jobs.Push(All()); }
            GateInput.Tick(); try { var j = jobs.Peek(); if (!j.MoveNext()) { jobs.Pop(); if (jobs.Count == 0) End(); } else if (j.Current is IEnumerator k) jobs.Push(k); } catch (Exception e) { Debug.LogException(e); fails++; End(); }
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
            if (st.Contains('1')) yield return One(); if (st.Contains('2')) yield return Two(); if (st.Contains('3')) yield return Three(); if (st.Contains('4')) yield return Four(); if (st.Contains('5')) yield return Five(); GateInput.End();
        }
        static IEnumerator One()
        {   // it wanders, sees, plants, hammers; he walks up to it
            R.GateSafe = true; yield return Secs(1f); yield return Pic("1_start"); var a = Q.At; float walked = 0f; var was = a; float t = Time.time + 25f; bool stood = false; while (Time.time < t) { walked += Vector3.Distance(was, Q.At); was = Q.At; stood |= Q.State == ShepherdState.Looks; yield return null; }
            Check(walked > 5f, $"it wandered {walked:0.0} m in 25 s, farthest allowed {ShepherdNumbers.Now.fightHomeM:0} m, it {(stood ? "also stood" : "did not stand")}; {Q.Rollers.Count} rollers with it"); Check(!Q.Fights && !F.Saw, $"it has not seen him from {Vector3.Distance(Q.At, R.Me):0} m");
            yield return Look("1_crane_front", By(3.5f, 2.2f, 8f), By(0f, 2.3f, 0f)); yield return Look("1_crane_side", By(9f, 2.5f, 0f), By(0f, 2.3f, 0f)); yield return Look("1_crane_back", By(-4f, 2.5f, -9f), By(0f, 2.3f, 0f));
            yield return WalkTo(R.StartAt + R.Forward * 38f + Vector3.Cross(Vector3.up, R.Forward) * 2f, 1f, 40f, () => Q.Fights); yield return Until(() => Q.Fights, 40f); Check(Q.Fights, $"it saw him at {Vector3.Distance(Q.At, R.Me):0.0} m"); if (!Q.Fights) yield break;
            yield return Until(() => Q.State == ShepherdState.Plants && Q.PlantT > 1.2f, 6f); yield return Look("1_windup", By(8f, 2.5f, 3f), By(0f, 3f, 0f)); yield return Until(() => Q.PlantT > 2.2f || Q.State == ShepherdState.Stands, 6f); yield return Look("1_swing", By(8f, 2.5f, 3f), By(0f, 3f, 0f)); yield return Until(() => Q.State == ShepherdState.Stands, 6f); Check(Q.State == ShepherdState.Stands, "the staff stands"); yield return Look("1_planted", By(8f, 2.5f, 3f), By(0f, 3f, 1f));
            F.Shake.Most = 0f; var cam0 = Camera.main.transform.position; int b = F.Blows; float t0 = Time.time; yield return Until(() => F.Blows >= b + 4, 40f); Check(F.Shake.Most > 0.02f, $"the camera shook at the blows: {F.Shake.Most:0.00} of 1 at {Vector3.Distance(cam0, Q.At):0} m"); Check(F.Blows >= b + 4, $"4 blows in {Time.time - t0:0.0} s; {F.Woke} woken"); yield return Until(() => Q.Rollers.Any(r => r.State == RollerState.Bulging && r.RiseLeft < 0.3f), 6f); var x = Q.Rollers.FirstOrDefault(r => r.Under); if (x != null) { yield return Look("1_bulge", x.At + new Vector3(2.5f, 1.3f, 2.5f), x.At + Vector3.up * 0.3f); yield return Until(() => x.State != RollerState.Bulging, 3f); yield return Secs(0.1f); yield return Look("1_burst", x.At + new Vector3(2.5f, 1.3f, 2.5f), x.At + Vector3.up * 0.3f); } yield return Pic("1_his_view");
        }
        static IEnumerator Two()
        {   // the waking runs to the cap, they come and bite; then without the helper he dies and the room begins again
            R.GateSafe = true; if (!Q.Fights) { Stand(Q.At - R.Forward * 25f, R.StartYaw); yield return Until(() => Q.Fights, 30f); } float t = Time.time + 100f; float next = 0f; while (Time.time < t) { Aim(Q.At + Vector3.up * 2f); if (Time.time > next) { next = Time.time + 10f; Debug.Log($"ROOMGATE awake {Q.Rollers.Count}, near him {Q.Rollers.Count(r => (r.At - R.Me).magnitude < 5f)}, bites {F.Bites}, blows {F.Blows}, state {Q.State}"); } yield return null; }
            Check(F.MostAwake > 15 && F.MostAwake <= F.Tier.Cap, $"awake at most {F.MostAwake} of {F.Tier.Cap}"); Check(F.Bites > 3, $"{F.Bites} bites in 70 s"); yield return Pic("2_swarm_his_view"); yield return Look("2_swarm", R.Me + new Vector3(6f, 4f, 6f), R.Me + Vector3.up);
            int round = R.Rounds; R.GateSafe = false; float t0 = Time.time; yield return Until(() => R.Body.Dying, 60f); Check(R.Body.Dying, $"without the helper he died in {Time.time - t0:0.0} s"); yield return Secs(1f); yield return Pic("2_dying"); yield return Until(() => R.Rounds > round, 8f); yield return Secs(4f); Check(R.Rounds > round && !R.Body.Dying && R.Body.Health > 99f && Vector3.Distance(R.Me, R.StartAt) < 3f && !Q.Fights, $"the room began again: health {R.Body.Health:0}, {Vector3.Distance(R.Me, R.StartAt):0.0} m from the start, {Q.Rollers.Count} rollers");
        }
        static IEnumerator Fresh(Vector3 beside, string say) { R.GateSafe = true; R.Restart("gate"); yield return Secs(1f); Q.At = R.StartAt + R.Forward * ShepherdNumbers.Now.fightAwayM; yield return null; Stand(Q.At + beside, Flatten(-beside)); yield return Secs(0.5f); Debug.Log("ROOMGATE -- " + say); }
        static float Flatten(Vector3 d) => Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
        static IEnumerator Three()
        {   // plates, the core on the open side, both modules, its death: with the real rifle
            yield return Fresh(-R.Forward * 20f, "front plate and core"); yield return Until(() => Q.Fights, 40f); yield return Until(() => Q.State == ShepherdState.Stands, 20f);
            string side = F.Crane.SideOf(Camera.main.transform.position, F.Crane.CoreAt), plate = "shepherd_" + side; float h0 = Q.Life.Health; yield return Shoot(() => F.Crane.PlaceOf(plate), () => Q.Life.Lost(plate), 25f); Check(Q.Life.Lost(plate), $"the {side} plate came off; health {h0:0} -> {Q.Life.Health:0}, broken: {string.Join(" ", F.Broken)}"); yield return Pic("3_plate_off_his_view"); yield return Look("3_core_open", F.Crane.CoreAt + (R.Me - Q.At).normalized * 5f + Vector3.up * 0.7f, F.Crane.CoreAt);
            yield return Shoot(() => F.Crane.CoreAt, () => Q.State == ShepherdState.Dead, 30f); Check(Q.State == ShepherdState.Dead, $"it died through the open core, {Q.Rollers.Count} rollers left"); yield return Secs(2.5f); yield return Look("3_dead", By(7f, 4f, 7f), Q.At + Vector3.up); yield return Pic("3_dead_his_view");
            yield return Fresh(-R.Forward * 20f, "arm drive"); yield return Until(() => Q.State == ShepherdState.Stands, 40f); Stand(Q.At + Quaternion.Euler(0f, F.Crane.Yaw, 0f) * new Vector3(14f, 0f, 2f), 0f); yield return Shoot(() => F.Crane.PlaceOf("shepherd_shoulder"), () => Q.Life.Lost("shepherd_shoulder"), 30f); Check(Q.Life.Lost("shepherd_shoulder"), "the shoulder guard came off"); yield return Shoot(() => F.Crane.PlaceOf("shepherd_arm_drive"), () => Q.Life.Lost("shepherd_arm_drive"), 30f); Check(Q.Life.Lost("shepherd_arm_drive"), "the arm drive broke"); yield return Secs(1f); int b = F.Blows; yield return Secs(6f); Check(F.Blows == b, $"no blow in 6 s after it (state {Q.State})"); yield return Look("3_arm_dead", By(8f, 2.5f, 4f), By(0f, 2.5f, 0f));
            yield return Fresh(-R.Forward * 20f, "walk drive"); yield return Until(() => Q.State == ShepherdState.Stands, 40f); Stand(Q.At + Quaternion.Euler(0f, F.Crane.Yaw, 0f) * new Vector3(-14f, 0f, 0f), 0f); yield return Shoot(() => F.Crane.PlaceOf("shepherd_hip"), () => Q.Life.Lost("shepherd_hip"), 30f); Check(Q.Life.Lost("shepherd_hip"), "the hip guard came off"); yield return Shoot(() => F.Crane.PlaceOf("shepherd_walk_drive"), () => Q.Life.Lost("shepherd_walk_drive"), 30f); Check(Q.Life.Lost("shepherd_walk_drive"), "the walk drive broke"); var at = Q.At; b = F.Blows; yield return Secs(6f); Check(Vector3.Distance(at, Q.At) < 0.05f && F.Blows > b, $"it stands where it was and still hammers ({F.Blows - b} blows)"); yield return Look("3_leg_dead", By(-8f, 2.5f, 4f), By(0f, 2.5f, 0f));
        }
        static IEnumerator Four()
        {   // the guard wall, then the piles: under him on the iron block, and the wooden block eaten
            yield return Fresh(-R.Forward * 24f, "guard wall"); yield return Until(() => Q.State == ShepherdState.Stands, 40f); yield return Secs(24f); float t = Time.time + 45f; int best = 0; bool seen = false; yield return Shoot(() => F.Crane.CoreAt, () => { if (Q.Wall.Count > best) best = Q.Wall.Count; return best >= 4 || Time.time > t; }, 50f); Check(best >= 3, $"{best} rollers in the wall at once, height {Q.Wall.Height:0.0} m, {Q.Rollers.Count} awake, {Q.Rollers.Count(r => r.State == RollerState.Free)} still attack"); seen = Q.Wall.Up; if (seen) yield return Look("4_wall", Q.Wall.Foot + Quaternion.Euler(0f, 60f, 0f) * (R.Me - Q.At).normalized * 9f + Vector3.up * 3f, Q.Wall.Foot + Vector3.up); yield return Pic("4_wall_his_view");
            int k = F.Killed; if (seen) { yield return Shoot(() => { var w = Q.Rollers.Where(r => r.State == RollerState.InWall).OrderBy(r => r.At.y).FirstOrDefault(); return w != null ? F.BodyOf(w) : F.Crane.CoreAt; }, () => F.Killed >= k + 2, 20f); Check(F.Killed >= k + 2, "two of the wall shot"); }
            yield return Fresh(-R.Forward * 20f, "pile at the iron block"); var iron = R.Pieces.First(p => p.Kind == BarrierKind.Metal).transform.position; yield return Until(() => Q.Fights, 40f); R.One.Move.Place(new Vector3(iron.x, iron.y + 1.25f, iron.z), R.StartYaw); yield return Secs(60f); Check(F.Snaps + F.Heaps > 0, $"on iron: {F.Snaps} snapped on, {F.Heaps} piles, highest {F.HighestPile:0.0} m, {F.WentOver} over, {F.Bites} bites; he stands {R.Me.y - iron.y:0.0} m over its middle"); yield return Look("4_iron", iron + new Vector3(7f, 5f, 7f), iron);
            yield return Fresh(-R.Forward * 20f, "pile at the wooden block"); var woodP = R.Pieces.First(p => p.name == "wooden block"); var w0 = woodP.transform.position; yield return Until(() => Q.Fights, 40f); R.One.Move.Place(new Vector3(w0.x, w0.y + 1.25f, w0.z), R.StartYaw); float t1 = Time.time; bool pic = false; while (Time.time - t1 < 90f && woodP.Blocking) { if (!pic && F.HighestPile > 1.2f) { pic = true; yield return Look("4_pile", w0 + new Vector3(7f, 4f, 7f), w0); } yield return null; } Check(F.Heaps > 0, $"on wood: {F.Heaps} piles, highest {F.HighestPile:0.0} m, {F.WentOver} over, {F.Bites} bites, the block {(woodP.Blocking ? $"has {woodP.Health:0} left" : $"fell after {Time.time - t1:0} s")}"); yield return Look("4_wood_end", w0 + new Vector3(7f, 4f, 7f), w0);
        }
    }
}
