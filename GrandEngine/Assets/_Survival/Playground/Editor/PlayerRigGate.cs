using System.Collections;
using System.Collections.Generic;
using GE.Survival.Rig;
using GE.Survival.Rig.EditorTools;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Playground.EditorTools
{
    // ONE-1 sha 2: the one-player one-HUD gate, in the Playground.
    // It counts the player (PlayerCount) at every moment a second one could appear: after the start, after everything added at run
    // time is in, in a vehicle seat and after leaving it, and on a second Play in the same Unity. Death and respawn is counted from
    // sha 4 (the Playground has no death yet); until then that moment is a named waiting line.
    // The HUD lines (one GameHud, nothing else draws) are waiting lines until sha 5: they are listed, each by what draws.
    // -batchmode -executeMethod GE.Survival.Playground.EditorTools.PlayerRigGate.Gate   (no -quit)
    public static class PlayerRigGate
    {
        const string OutDir = "../reports/one1", OutFile = OutDir + "/player_rig_gate.txt";
        static readonly List<string> log = new List<string>(), red = new List<string>(), waiting = new List<string>();
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>();
        static double t0; static int errors; static string firstError = "";
        static PlaygroundHost H;

        static void Log(string s) { log.Add(s); Debug.Log("RIGGATE " + s); }
        static void Fail(string s) { red.Add(s); Log("   FAIL " + s); }
        static void Check(bool ok, string s) { if (ok) Log("   ok   " + s); else Fail(s); }
        static void OnLog(string msg, string stack, LogType type)
        {
            if (type != LogType.Error && type != LogType.Exception && type != LogType.Assert) return;
            errors++; if (firstError == "") firstError = msg;
        }

        public static void Gate()
        {
            log.Clear(); red.Clear(); waiting.Clear(); jobs.Clear(); errors = 0; firstError = "";
            System.IO.Directory.CreateDirectory(OutDir);
            Application.logMessageReceived += OnLog;
            jobs.Push(Run());
            t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step;
        }

        static void Step()
        {
            try
            {
                if (EditorApplication.timeSinceStartup - t0 > 600) { Fail("the gate ran over 600 s"); Finish(); return; }
                if (jobs.Count == 0) { Finish(); return; }
                var j = jobs.Peek();
                if (!j.MoveNext()) { jobs.Pop(); return; }
                if (j.Current is IEnumerator sub) jobs.Push(sub);
            }
            catch (System.Exception e) { Fail("the gate itself threw: " + e.Message); Debug.LogException(e); Finish(); }
        }

        static void Finish()
        {
            EditorApplication.update -= Step; Application.logMessageReceived -= OnLog; Time.captureFramerate = 0;
            if (errors > 0) Fail($"{errors} errors in the log, the first: {firstError}");
            Log("");
            Log($"== waiting lines (red on purpose, each named): {waiting.Count} ==");
            foreach (var w in waiting) Log("   WAIT " + w);
            Log("");
            Log(red.Count == 0 ? $"PLAYER RIG GATE PASSED (the player lines are green; {waiting.Count} waiting lines)" : $"PLAYER RIG GATE FAILED: {red.Count} red");
            foreach (var r in red) Log("   RED  " + r);
            System.IO.File.WriteAllLines(OutFile, log);
            if (EditorApplication.isPlaying) EditorApplication.isPlaying = false;
            EditorApplication.Exit(red.Count == 0 ? 0 : 1);
        }

        static IEnumerator Frames(int n) { for (int i = 0; i < n; i++) yield return null; }

        static IEnumerator Play()
        {
            EditorApplication.isPlaying = true;
            while (!EditorApplication.isPlaying) yield return null;
            while (true) { H = Object.FindAnyObjectByType<PlaygroundHost>(); if (H && H.Ready && H.Rig) break; yield return null; }
            Time.captureFramerate = 60;
        }
        static IEnumerator Stop()
        {
            Time.captureFramerate = 0;
            EditorApplication.isPlaying = false;
            while (EditorApplication.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode) yield return null;
            yield return Frames(5);
        }

        static void Count(string moment)
        {
            var n = PlayerCount.Take(moment);
            Log("   " + n.Summary);
            foreach (var r in n.Red) Fail(r);
            foreach (var w in n.Waiting) { string k = w.Substring(w.IndexOf(": ") + 2); if (!waiting.Exists(x => x.EndsWith(k))) waiting.Add(w); }
            if (n.Drawers.Count > 0) Log($"      draws outside the one HUD: {string.Join("; ", n.Drawers)}");
        }

        static IEnumerator Run()
        {
            bool off = EditorSettings.enterPlayModeOptionsEnabled && (EditorSettings.enterPlayModeOptions & EnterPlayModeOptions.DisableDomainReload) != 0;
            Log($"ONE-1 player rig gate, Survival_Playground; domain reload is {(off ? "off, as he plays" : "ON")}");
            if (!off) { Fail("domain reload is on: the second Play proves nothing"); yield break; }

            Log(""); Log("== 0. the one settings asset ==");
            var rs = PlayerRigTools.Ensure();
            string diff = PlayerRigTools.AgainstTheOld();
            Check(rs && diff == "", diff == "" ? "PlayerRigSettings holds the numbers the Playground had before the rig" : "PlayerRigSettings differs: " + diff.Replace("\n", "; "));
            Check(PlayerRigSettings.Load() == rs, "the asset is the one a scene loads");

            PlaygroundTools.MakeScene();
            EditorSceneManager.OpenScene(PlaygroundTools.ScenePath);
            yield return Play();

            Log(""); Log("== 1. after the start ==");
            Count("after the start");
            var R = H.Rig;
            Check(R.Settings == rs, "the rig was built from the one asset");
            Check(R.Player && R.Cam && R.Input && R.Input.Walker == R.Player && R.Cam.Target == R.Player, "the keys and the camera point at the rig's walker");
            Check(ReferenceEquals(R.Player.Settings, rs.walker) && ReferenceEquals(R.Cam.Settings, rs.camera) && ReferenceEquals(R.Cam.Clip, rs.camClip), "the walk, the camera and the camera-against-the-world numbers are the asset's own");
            Check(R.Mix && R.Climber && R.Free, $"body {(R.Mix ? "yes" : "NO")}, climbs {(R.Climber ? "yes" : "NO")}, free climb {(R.Free ? "yes" : "NO")}");
            Check(H.Player == R.Player && H.Camera == R.Cam && H.Input == R.Input && H.Mix == R.Mix && H.Climber == R.Climber, "the Playground host hands out the rig's parts, none of its own");
            Check(R.Free && H.GetComponent<PlaygroundFreeClimb>() && H.GetComponent<PlaygroundFreeClimb>().Climb == R.Free, "the Playground's free-climb panel reads the rig's free climb");

            Log(""); Log("== 2. after everything added at run time is in (pack, food, panels): 120 frames ==");
            yield return Frames(120);
            Count("after the run-time additions");
            Check(H.Body && H.Body.Settings == rs.move, "the move rules on him are the asset the settings name");
            Check(R.Climber.Body == H.Body && R.Climber.Act && R.Free.Body == H.Body, "the climbs know his move rules");

            Log(""); Log("== 3. he walks (keys off, the walker driven): 1 s forward ==");
            H.Input.enabled = false;
            var p0 = R.Player.transform.position; R.Player.Yaw = 180f; R.Player.Move = new Vector2(0f, 1f);
            yield return Frames(60);
            R.Player.Move = Vector2.zero; yield return Frames(30);
            float went = Vector3.Distance(p0, R.Player.transform.position);
            Check(went > 1f, $"he went {went:0.00} m");
            H.Input.enabled = true;

            Log(""); Log("== 4. in a vehicle seat and out of it (Ride / EndRide; no sitting clips yet: he is carried as he stands) ==");
            var back = R.Player.transform.position;
            var seat = new GameObject("gate seat").transform; seat.position = back + new Vector3(0f, 0.6f, 0f); seat.rotation = Quaternion.Euler(0f, 90f, 0f);
            bool freeWas = R.Free.enabled, actWas = R.Act && R.Act.enabled;
            R.Ride(seat, "sit");
            float worst = 0f;
            for (int i = 0; i < 60; i++)
            {
                seat.position += new Vector3(0f, 0f, -0.05f); var at = seat.position;
                yield return null;
                worst = Mathf.Max(worst, Vector3.Distance(R.Player.transform.position, at));
            }
            Check(R.Riding && !R.KeysOn, "riding, his keys are off");
            Check(worst < 0.011f, $"he follows the seat: at most {worst * 100f:0.0} cm off over 60 frames (3 m)");
            Check(!R.Input.enabled && !R.Player.Controller.enabled && !(R.Act && R.Act.enabled) && !R.Free.enabled && !R.Mix.Aiming, "walking, the jump and dodge, the free climb and the aim are off");
            Count("in the vehicle");
            R.EndRide(back, 0f);
            yield return Frames(30);
            Check(!R.Riding && R.KeysOn && R.Input.enabled && R.Player.Controller.enabled && !R.Player.Held && (!R.Act || R.Act.enabled == actWas) && R.Free.enabled == freeWas, "out of it: every key is back as it was");
            float off2 = Vector3.Distance(R.Player.transform.position, back);
            Check(off2 < 0.3f, $"he stands where he was put: {off2:0.00} m off");
            Object.Destroy(seat.gameObject);
            Count("after the vehicle");
            H.Input.enabled = false; p0 = R.Player.transform.position; R.Player.Yaw = 180f; R.Player.Move = new Vector2(0f, 1f);
            yield return Frames(60); R.Player.Move = Vector2.zero; H.Input.enabled = true;
            went = Vector3.Distance(p0, R.Player.transform.position);
            Check(went > 1f, $"after the vehicle he walks: {went:0.00} m in 1 s");

            Log(""); Log("== 5. death and respawn ==");
            waiting.Add("after death and respawn: the Playground has no death yet, so nothing to count (waiting for sha 4)");
            Log("   not counted: the Playground has no death yet (waiting for sha 4)");

            Log(""); Log("== 6. the second Play in the same Unity ==");
            yield return Stop();
            Check(PlayerCount.Take("between the Plays").Rigs == 0, "nothing of the player is left between the Plays");
            yield return Play();
            Count("second Play, after the start");
            yield return Frames(120);
            Count("second Play, after the run-time additions");
            R = H.Rig;
            Check(R && R.Mix && R.Climber && R.Free && H.Body, "second Play: body, climbs, free climb and move rules are there");
            H.Input.enabled = false; p0 = R.Player.transform.position; R.Player.Yaw = 180f; R.Player.Move = new Vector2(0f, 1f);
            yield return Frames(60); R.Player.Move = Vector2.zero;
            went = Vector3.Distance(p0, R.Player.transform.position);
            Check(went > 1f, $"second Play: he walks {went:0.00} m in 1 s");
            yield return Stop();
        }
    }
}
