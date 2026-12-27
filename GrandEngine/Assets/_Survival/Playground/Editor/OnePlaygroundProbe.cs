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
    public static class OnePlaygroundProbe
    {
        const string OutDir = "../reports/office/one-playground-1", OutFile = OutDir + "/probe.txt";
        static readonly List<string> log = new List<string>(), red = new List<string>();
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>();
        static double t0; static int errors; static string firstError = "";
        static PlaygroundHost H;

        static void Log(string s) { log.Add(s); Debug.Log("ONEPG " + s); }
        static void Check(bool ok, string s) { Log((ok ? "   ok   " : "   FAIL ") + s); if (!ok) red.Add(s); }
        static void OnLog(string msg, string stack, LogType type)
        {
            if (type != LogType.Error && type != LogType.Exception && type != LogType.Assert) return;
            errors++; if (firstError == "") firstError = msg;
        }

        public static void Run()
        {
            log.Clear(); red.Clear(); jobs.Clear(); errors = 0; firstError = "";
            System.IO.Directory.CreateDirectory(OutDir);
            Application.logMessageReceived += OnLog;
            jobs.Push(Body());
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
            Log(red.Count == 0 ? "ONE PLAYGROUND PROBE PASSED" : $"ONE PLAYGROUND PROBE FAILED: {red.Count} red");
            foreach (var r in red) Log("   RED  " + r);
            System.IO.File.WriteAllLines(OutFile, log);
            if (EditorApplication.isPlaying) EditorApplication.isPlaying = false;
            EditorApplication.Exit(red.Count == 0 ? 0 : 1);
        }

        static IEnumerator Frames(int n) { for (int i = 0; i < n; i++) yield return null; }

        static IEnumerator Body()
        {
            Log($"ONE-PLAYGROUND-1 probe, Survival_Playground made by the scene builder; world rigs {(PlaygroundTools.WorldOn ? "in" : "OFF (PG_BARE=1)")}");
            PlaygroundTools.MakeScene();
            EditorSceneManager.OpenScene(PlaygroundTools.ScenePath);
            EditorApplication.isPlaying = true;
            while (!EditorApplication.isPlaying) yield return null;
            while (true) { H = Object.FindAnyObjectByType<PlaygroundHost>(); if (H && H.Ready && H.Rig && H.Mix) break; yield return null; }
            Time.captureFramerate = 60; FreeClimbKeys.Begin();
            yield return Frames(120);

            yield return Piece1();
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
