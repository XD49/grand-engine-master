using System.Collections;
using System.Collections.Generic;
using GE.Survival.Loop;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Playground.EditorTools
{
    // ONE-PLAYGROUND-1 (office, 12-27): the batch proof of the pieces of the one playground, in the real scene made by the scene
    // builder (PlaygroundTools.MakeScene), with the world's rigs in. Each piece has its own part; a part whose piece is not in yet says so.
    // -batchmode -nographics -executeMethod GE.Survival.Playground.EditorTools.OnePlaygroundProbe.Run   (no -quit). Writes reports/office/one-playground-1/probe.txt
    public static partial class OnePlaygroundProbe
    {
        const string OutDir = "../reports/office/one-playground-1"; static string outFile = OutDir + "/probe.txt", title = "ONE PLAYGROUND PROBE";
        static readonly List<string> log = new List<string>(), red = new List<string>(), marks = new List<string>();
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>();
        static double t0; static int errors; static string firstError = "";
        static PlaygroundHost H;

        static void Log(string s) { log.Add(s); Debug.Log("ONEPG " + s); }
        static void Check(bool ok, string s) { Log((ok ? "   ok   " : "   FAIL ") + s); if (!ok) red.Add(s); }
        // a check the game does not meet today, kept and shown but not red: the fix is a game change, which is not this gate's to make
        static void Mark(bool ok, string s, string why) { Log((ok ? "   ok   " : "   MARK ") + s + (ok ? "" : $" [{why}]")); if (!ok) marks.Add(s + $" [{why}]"); }
        static void OnLog(string msg, string stack, LogType type)
        {
            if (type != LogType.Error && type != LogType.Exception && type != LogType.Assert) return;
            errors++; if (firstError == "") firstError = msg;
        }

        public static void Run() { outFile = OutDir + "/probe.txt"; title = "ONE PLAYGROUND PROBE"; Begin(Body()); }
        static void Begin(IEnumerator body)
        {
            log.Clear(); red.Clear(); marks.Clear(); jobs.Clear(); errors = 0; firstError = "";
            System.IO.Directory.CreateDirectory(OutDir);
            Application.logMessageReceived += OnLog;
            jobs.Push(body);
            t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step;
        }

        static void Step()
        {
            try
            {
                FreeClimbKeys.Tick();
                if (EditorApplication.timeSinceStartup - t0 > 600) { Check(false, "the probe ran over 600 s"); Finish(); return; }
                if (jobs.Count == 0) { Finish(); return; }
                var j = jobs.Peek();
                if (!j.MoveNext()) { jobs.Pop(); return; }
                if (j.Current is IEnumerator sub) jobs.Push(sub);
            }
            catch (System.Exception e) { Check(false, "the probe itself threw: " + e.Message); Debug.LogException(e); Finish(); }
        }

        static void Finish()
        {
            EditorApplication.update -= Step; Application.logMessageReceived -= OnLog; Time.captureFramerate = 0; FreeClimbKeys.End();
            if (errors > 0) Check(false, $"{errors} errors in the log, the first: {firstError}");
            Log("");
            Log(red.Count == 0 ? $"{title} PASSED" : $"{title} FAILED: {red.Count} red");
            foreach (var r in red) Log("   RED  " + r);
            foreach (var m in marks) Log("   MARKED (not red) " + m);
            System.IO.File.WriteAllLines(outFile, log);
            if (EditorApplication.isPlaying) EditorApplication.isPlaying = false;
            EditorApplication.Exit(red.Count == 0 ? 0 : 1);
        }

        static IEnumerator Frames(int n) { for (int i = 0; i < n; i++) yield return null; }

        static IEnumerator Body()
        {
            yield return Up("ONE-PLAYGROUND-1 probe");
            yield return Piece1();
            yield return Piece3();
            yield return Fog();
            yield return Piece2();
        }

        static IEnumerator Up(string what)
        {
            Log($"{what}, Survival_Playground made by the scene builder; world rigs {(PlaygroundTools.WorldOn ? "in" : "OFF (PG_BARE=1)")}");
            PlaygroundTools.MakeScene();
            EditorSceneManager.OpenScene(PlaygroundTools.ScenePath);
            EditorApplication.isPlaying = true;
            while (!EditorApplication.isPlaying) yield return null;
            while (true) { H = Object.FindAnyObjectByType<PlaygroundHost>(); if (H && H.Ready && H.Rig && H.Mix) break; yield return null; }
            Time.captureFramerate = 60; FreeClimbKeys.Begin();
            yield return Frames(120);
        }

        // ---------------- piece 3: the world's rifle, with rounds ----------------
        static IEnumerator Piece3()
        {
            Log(""); Log("== piece 3: the world's rifle (LoopGun) with rounds ==");
            var gun = Object.FindAnyObjectByType<GE.Survival.Loop.GunPlay.LoopGun>();
            if (!gun) { Log("   not in yet (no LoopGun in the scene)"); yield break; }
            var pw = Object.FindAnyObjectByType<PlaygroundWorld>(); var wp = WorldPlayer.I; var mix = H.Mix;
            float wait = 0f; while (!(gun.Ready && pw && pw.Started) && wait < 20f) { wait += Time.deltaTime; yield return null; }
            Check(gun.Ready, "the gun is ready on the playground's ground");
            yield return Frames(30);
            Check(GE.Survival.Loop.GunPlay.LoopGun.RifleOnly && gun.FrameNow == GE.Survival.Loop.GunPlay.GunFrame.Rifle, $"the rifle only, as in the world (frame {gun.FrameNow})");
            Check(Object.FindObjectsByType<GE.Survival.Loop.GunPlay.LoopGun>(FindObjectsSortMode.None).Length == 1, "one gun");
            Log($"   hands: bar place {pw.Inv.Inv.Selected}, busy {pw.HandsBusy}; gun on {gun.enabled}; WorldPlayer.RifleOut {wp.RifleOut}");
            Check(gun.enabled && wp.RifleOut, "hands empty: the rifle is out, in his hands");
            int mag0 = gun.Cur.Mag, spare0 = gun.RifleMags;
            Check(mag0 > 0 && spare0 > 0, $"rounds: {mag0} in the magazine, {spare0} spare magazines");
            int proxy = 0; foreach (var r in mix.Rifle.GetComponentsInChildren<Renderer>(true)) if (r.enabled) proxy++;
            var held = gun.Held; float off = held ? Vector3.Distance(held.position, mix.Rifle.position) : 99f;
            Check(proxy == 0 && held && held.gameObject.activeInHierarchy && off < 0.01f, $"the gun's rifle lies where the body holds its rifle ({off:0.000} m), the grey stand-in hidden ({proxy} drawn)");

            // the gun's mouse aim needs the cursor locked, which a batch Unity has not: the gun's own gate aim (LoopGun.GateAim) stands in for the right button
            GE.Survival.Loop.GunPlay.LoopGun.GateAim = true; yield return Frames(30); bool aimed = mix.Aiming && gun.Aiming; GE.Survival.Loop.GunPlay.LoopGun.GateAim = false; yield return Frames(20);
            Check(aimed && !mix.Aiming, $"the world's rifle aims (its gate aim, for the right button) and the body aims with it, and stops with it (body {aimed})");

            GE.Survival.Loop.GunPlay.LoopGun.GateTrigger = true; yield return Frames(30); GE.Survival.Loop.GunPlay.LoopGun.GateTrigger = false; yield return Frames(10);
            Check(gun.Cur.Mag < mag0, $"the trigger fires: rounds in the magazine {mag0} -> {gun.Cur.Mag}");

            FreeClimbKeys.Tap(Key.Digit1); yield return Frames(20);
            Check(!gun.enabled && !wp.RifleOut && pw.Inv.Inv.Selected == 0, $"key 1: the bar's first place is picked and the rifle goes away (bar place {pw.Inv.Inv.Selected}, gun on {gun.enabled})");
            FreeClimbKeys.Tap(Key.Digit1); yield return Frames(20);
            Check(gun.enabled && wp.RifleOut && pw.Inv.Inv.Selected < 0, $"key 1 again: hands empty, the rifle out (bar place {pw.Inv.Inv.Selected}, gun on {gun.enabled})");
        }

        // ---------------- the day fog ----------------
        static IEnumerator Fog()
        {
            Log(""); Log("== day fog: the world's DayFog on the playground's ground ==");
            var fog = Object.FindAnyObjectByType<GE.Survival.Camp.DayFog>();
            if (!fog) { Log("   not in yet (no DayFog in the scene)"); yield break; }
            Check(Object.FindObjectsByType<GE.Survival.Camp.DayFog>(FindObjectsSortMode.None).Length == 1, "one day fog");
            Check(fog.noLandSettings && fog.noLandSettings.name == "LoopTerrainSettings", $"it reads Survival_Loop's own land settings ({(fog.noLandSettings ? fog.noLandSettings.name : "none")})");
            yield return Frames(60);
            var pts = fog.Points; float st = RenderSettings.fogStartDistance, en = RenderSettings.fogEndDistance;
            Log($"   on {fog.On}; night weight {fog.NightW:0.00}; RenderSettings.fog {RenderSettings.fog} {RenderSettings.fogMode} {st:0.0}-{en:0.0} m; near fade clear/half/ninety/knee {pts.x:0.0}/{pts.y:0.0}/{pts.z:0.0}/{pts.w:0.0} m; tail end {fog.TailEndM:0} m; cap {fog.Cap:0.00}");
            Check(fog.On, "the day fog is on (noon, held)");
            Check(RenderSettings.fog && RenderSettings.fogMode == FogMode.Linear && en > st && st <= pts.w + 0.01f && st >= 0f, "Unity's own fog is the day fog's tail: linear, from the knee or nearer, to the tail end");
            var veil = GameObject.Find("day fog veil"); var cam = Camera.main;
            Check(veil && veil.GetComponent<MeshRenderer>().enabled && cam && veil.transform.parent == cam.transform, "the near fade's veil is drawn on the player's camera");
            Check(cam && cam.farClipPlane >= en, $"the camera sees out to the fog's end (far clip {(cam ? cam.farClipPlane : 0f):0} m)");
            // FOG-END-1: Unity's fog right after DayFog (6150) and at frame end, beside DayFog's own tail end and its last two lines' numbers
            var ls = fog.noLandSettings; var rd = fog.gameObject.AddComponent<FogAfterDayFog>(); var re = fog.gameObject.AddComponent<FogFrameEnd>();
            Log($"   FOG-END-1: land {ls.name}: startSiteOn {ls.startSiteOn}, siteHazeM {ls.siteHazeM.x:0}/{ls.siteHazeM.y:0} m, farRadius {ls.farRadius:0} m x farFogShut {ls.farFogShut:0.00} = shut {ls.farRadius * ls.farFogShut:0} m");
            for (int i = 0; i < 3; i++)
            {
                yield return Frames(45);
                Log($"   FOG-END-1 sample {i + 1}: TailEndM {fog.TailEndM:0.0} m, drift {fog.Drift:0.00}, lift {fog.Lift:0.00}; right after DayFog {rd.St:0.0}-{rd.En:0.0} m; at frame end {re.St:0.0}-{re.En:0.0} m; {(Mathf.Approximately(rd.En, re.En) && Mathf.Approximately(rd.St, re.St) ? "nothing writes after DayFog" : "WRITTEN AFTER DayFog")}");
            }
            Object.Destroy(rd); Object.Destroy(re);
        }

        // ---------------- piece 2: the world's HUD and pack; test keys behind F12 ----------------
        static IEnumerator Piece2()
        {
            Log(""); Log("== piece 2: the world's HUD and pack; the playground's own off (not deleted); test keys behind F12 ==");
            var bag = Object.FindAnyObjectByType<LoopInventory>();
            if (!bag) { Log("   no world pack in the scene (PG_BARE=1): the playground's own HUD and pack stay"); yield break; }
            var hud = GE.Survival.Hud.GameHud.Get(); var pack = H.GetComponent<PlaygroundPack>();
            Check(!H.GetComponent<PlaygroundHud>() && Object.FindObjectsByType<PlaygroundHud>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length == 0, "the playground's own HUD is not on");
            int worldHuds = 0; foreach (var mb in Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None)) if (mb.GetType().Name == "WorldHud") worldHuds++; // its own assembly (Hud.World): by name
            Check(bag.GetComponent("WorldHud") && worldHuds == 1, "the world's HUD (WorldHud) is on, once, on the world's pack");
            Check(pack && !pack.On, $"the playground's own pack is there but stood down (on {(pack ? pack.On : false)})");
            var gun = Object.FindAnyObjectByType<GE.Survival.Loop.GunPlay.LoopGun>();
            if (gun && hud)
            {   // the HUD forgets what it was told once it has drawn (GameHud, order 30000): read it just before
                var rd = hud.gameObject.AddComponent<HudRead>(); rd.Hud = hud; yield return Frames(5);
                Check(gun.enabled && rd.Gun == "RIFLE" && rd.Rounds == gun.Cur.Mag && rd.Spare == gun.RifleMags, $"the one HUD is told the world's rifle and its rounds ({rd.Gun} {rd.Rounds}/{rd.Magazine}, spare {rd.Spare})");
                Object.Destroy(rd);
            }

            Check(!GE.Survival.Core.OldHud.ShowTests && !H.ShowReadout, $"at the start no test text: F12 off, the playground's readout off (readout {H.ShowReadout})");
            int lane0 = H.LaneAt; FreeClimbKeys.Tap(Key.Backquote); yield return Frames(10); FreeClimbKeys.Tap(Key.RightBracket); yield return Frames(10);
            Check(!H.ShowReadout && H.LaneAt == lane0, $"F12 off: backquote opens nothing and ] moves to no lane (lane {lane0} -> {H.LaneAt})");
            FreeClimbKeys.Tap(Key.F12); yield return Frames(10);
            Check(GE.Survival.Core.OldHud.ShowTests && H.ShowReadout, "F12: the test lines and the playground's readout come on");
            FreeClimbKeys.Tap(Key.RightBracket); yield return Frames(10);
            Check(H.LaneAt != lane0, $"F12 on: ] moves to the next lane ({lane0} -> {H.LaneAt})");
            FreeClimbKeys.Tap(Key.F12); yield return Frames(10);
            Check(!GE.Survival.Core.OldHud.ShowTests && !H.ShowReadout, "F12 again: the test lines and the readout go off");
        }

        [DefaultExecutionOrder(6151)] sealed class FogAfterDayFog : MonoBehaviour { public float St, En; void LateUpdate() { St = RenderSettings.fogStartDistance; En = RenderSettings.fogEndDistance; } }
        [DefaultExecutionOrder(32000)] sealed class FogFrameEnd : MonoBehaviour { public float St, En; void LateUpdate() { St = RenderSettings.fogStartDistance; En = RenderSettings.fogEndDistance; } }
        [DefaultExecutionOrder(29999)]
        sealed class HudRead : MonoBehaviour
        {
            public GE.Survival.Hud.GameHud Hud; public string Gun; public int Rounds, Magazine, Spare;
            void LateUpdate() { if (!Hud) return; var s = Hud.State; Gun = s.Gun; Rounds = s.Rounds; Magazine = s.Magazine; Spare = s.Spare; }
        }

        // ---------------- piece 1: the world's body maker on the playground's ground ----------------
        static IEnumerator Piece1()
        {
            Log(""); Log("== piece 1: the world's body maker (WorldPlayer) on the playground's ground ==");
            var wp = WorldPlayer.I;
            Check(wp && wp.gameObject == H.gameObject, $"WorldPlayer stands on the playground host ({(wp ? wp.gameObject.name : "none")})");
            if (!wp) yield break;
            Check(wp.Rig == H.Rig, "its rig is the host's rig (one body, built once)");
            Check(ReferenceEquals(wp.Host, H) && !wp.T, "its ground is the playground host; no world (TerrainOne) there");
            Check(Object.FindObjectsByType<WorldPlayer>(FindObjectsSortMode.None).Length == 1, "one WorldPlayer");
            Check(H.GetComponent<WorldFeet>(), "the world's feet (WorldFeet) ride on it");

            // the body's own rifle is unchanged while there is no world rifle in the scene
            var gun = Object.FindAnyObjectByType<GE.Survival.Loop.GunPlay.LoopGun>();
            int drawn = 0; foreach (var r in H.Mix.Rifle.GetComponentsInChildren<Renderer>(true)) if (r.enabled) drawn++;
            Log($"   the world's rifle (LoopGun) in the scene: {(gun ? "yes" : "no")}; the body's rifle renderers drawn: {drawn}");
            if (!gun)
            {
                Check(drawn > 0, "no world rifle: the body's own rifle is still drawn, as before");
                FreeClimbKeys.Aim(true); yield return Frames(30); bool aimed = H.Mix.Aiming, held = H.Mix.StowKeepUntil <= Time.time; FreeClimbKeys.Aim(false); yield return Frames(30);
                Check(aimed && held, $"no world rifle: the right button still aims the body's own rifle (aiming {aimed}, not kept on his back {held})");
            }

            // the world's crouch key: Left Ctrl with no direction held
            var mix = H.Mix; int c0 = wp.CrouchToggles; bool was = mix.Crouched;
            float wait = 0f; while (!(H.Player.Grounded && !mix.Climbing) && wait < 5f) { wait += Time.deltaTime; yield return null; }
            FreeClimbKeys.Tap(Key.LeftCtrl); yield return Frames(20);
            Check(wp.CrouchToggles == c0 + 1 && mix.Crouched != was, $"Left Ctrl with no direction: crouch toggled ({c0} -> {wp.CrouchToggles}, crouched {was} -> {mix.Crouched})");
            FreeClimbKeys.Tap(Key.LeftCtrl); yield return Frames(20);
            Check(mix.Crouched == was, $"Left Ctrl again: back as he was (crouched {mix.Crouched})");

            // he still walks on the playground's ground
            var p0 = H.Player.transform.position; FreeClimbKeys.Move(0f, 1f); yield return Frames(60); FreeClimbKeys.Move(0f, 0f); yield return Frames(10);
            var d = H.Player.transform.position - p0; d.y = 0f;
            Check(d.magnitude > 1f, $"W for 1 s: he walks {d.magnitude:0.00} m");
        }
    }
}
