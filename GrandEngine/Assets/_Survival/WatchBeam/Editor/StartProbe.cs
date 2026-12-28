using System.Collections.Generic;
using System.IO;
using System.Text;
using GE.Survival.CrashWatch;
using GE.Survival.Loop.EditorTools;
using GE.Survival.LoopScene.EditorTools;
using UnityEditor;
using UnityEditor.Profiling;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.WatchBeam.EditorTools
{
    // START-FREEZE on the laptop (the Lead 12-28): one start with a picture through the menu's own way (GE > Play the sleeper world), 35 s after the black, then one Alt+R
    // through the Input System and 35 s again. Two pictures after each lift. The probe holds nothing and moves nobody.
    //   -executeMethod GE.Survival.WatchBeam.EditorTools.StartProbe.RunAndQuit -spOut <folder> [-spProf] (the profiler on: names what frames over 150 ms were spent in)
    public static class StartProbe
    {
        static string dir; static bool prof, split, running, wasBlack; static int stage = -1, lastF, alt, readAt = -1; static float blackT, liftT, last, worst; static double t0; static int over50, frames; static bool shot1, shot2; static int seedWas;
        static void Say(string s) { Debug.Log("STARTP " + s); File.AppendAllText(Path.Combine(dir, "start_facts.txt"), s + "\n"); }
        public static void RunAndQuit()
        {
            var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, "-spOut"); dir = i >= 0 ? a[i + 1] : "start"; Directory.CreateDirectory(dir); prof = System.Array.IndexOf(a, "-spProf") >= 0; split = System.Array.IndexOf(a, "-spSplit") >= 0; if (split) UnityEngine.Profiling.Profiler.maxUsedMemory = 1024 * 1024 * 1024;
            var land = LoopSceneTools.Land(); seedWas = land.seed; land.seed = 1; Say($"seed in the settings {seedWas}, played 1; profiler {prof}; domain reload off {EditorSettings.enterPlayModeOptionsEnabled}");
            running = true; stage = 0; t0 = EditorApplication.timeSinceStartup; EditorApplication.update += Step; EditorApplication.delayCall += () => { blackT = Time.realtimeSinceStartup; SleeperStart.Play(); };
        }
        static void Done(int code) { running = false; EditorApplication.update -= Step; ProfilerDriver.enabled = false; GateInput.End(); LoopSceneTools.Land().seed = seedWas; SleeperStart.Set(false); Debug.Log("STARTP done " + code); EditorApplication.Exit(code); }
        static void Step()
        {
            if (!running) return; if (EditorApplication.timeSinceStartup - t0 > 600) { Say("TIMEOUT in stage " + stage); Done(2); return; }
            if (!EditorApplication.isPlaying || Time.frameCount == lastF) return; lastF = Time.frameCount;
            float now = Time.realtimeSinceStartup, dt = last > 0f ? now - last : 0f; last = now; bool black = CrashWatchRestart.BlackUp;
            if (black && wasBlack && dt > 0.05f) Say($"  black frame {Time.frameCount - 1}: {dt * 1000f:0} ms, ends {now - blackT:0.0} s in");
            if (split && black && !wasBlack) { ProfilerDriver.profileEditor = false; ProfilerDriver.enabled = true; }
            if (split && !black && wasBlack) { ProfilerDriver.enabled = false; Read(400); last = Time.realtimeSinceStartup; }
            if (black && !wasBlack) { blackT = now; Say($"the black is up, frame {Time.frameCount}"); }
            if (!black && wasBlack) { liftT = now; worst = 0f; over50 = frames = 0; shot1 = shot2 = false; stage++; Say($"the black went: it stood {now - blackT:0.0} s; frame {Time.frameCount} (lift {stage})"); if (prof) { ProfilerDriver.profileEditor = false; ProfilerDriver.enabled = true; } wasBlack = false; return; }
            wasBlack = black;
            if (readAt > 0 && Time.frameCount >= readAt) { readAt = -1; Read(); last = Time.realtimeSinceStartup; return; }
            if (alt > 0 && alt < 20) { alt++; if (alt == 5) GateInput.Hold(Key.LeftAlt, true); if (alt == 8) GateInput.Hold(Key.R, true); if (alt == 11) { GateInput.Hold(Key.R, false); } if (alt == 13) { GateInput.Hold(Key.LeftAlt, false); Say("Alt+R pressed"); } GateInput.Tick(); if (!black) return; }
            if (black || stage < 1) return;
            float since = now - liftT; frames++; worst = Mathf.Max(worst, dt); if (dt > 0.05f) over50++; if (dt > 0.1f) Say($"  frame of {dt * 1000f:0} ms, {since:0.0} s after the black (frame {Time.frameCount})");
            if (prof && dt > 0.15f && readAt < 0) readAt = Time.frameCount + 2;
            if (!shot1 && since > 2f) { shot1 = true; ScreenCapture.CaptureScreenshot(Path.Combine(dir, $"lift{stage}_2s.png")); } if (!shot2 && since > 20f) { shot2 = true; ScreenCapture.CaptureScreenshot(Path.Combine(dir, $"lift{stage}_20s.png")); }
            if (since < 35f) { if (alt == 0 || stage > 1) return; } else if (stage == 1 && alt == 0) { Say($"lift 1: {frames} frames in {since:0.0} s, mean {since * 1000f / frames:0.0} ms, worst {worst * 1000f:0} ms, over 50 ms {over50}"); GateInput.Begin(); alt = 1; }
            if (stage >= 2 && since >= 35f) { Say($"lift 2: {frames} frames in {since:0.0} s, mean {since * 1000f / frames:0.0} ms, worst {worst * 1000f:0} ms, over 50 ms {over50}; restarts {CrashWatchRestart.Count}"); Done(0); }
        }
        // the frames the profiler still holds that were over 150 ms: own time and whole time by marker (LagProbe.Longs)
        static readonly HashSet<int> done = new HashSet<int>();
        static void Read(int back = 8)
        {
            var sb = new StringBuilder(); for (int f = Mathf.Max(ProfilerDriver.firstFrameIndex, ProfilerDriver.lastFrameIndex - back); f <= ProfilerDriver.lastFrameIndex; f++) using (var v = ProfilerDriver.GetRawFrameDataView(f, 0))
            {
                if (v == null || !v.valid || v.frameTimeMs < 150f || !done.Add(f)) continue; var self = new Dictionary<string, double>(); var whole = new Dictionary<string, double>();
                for (int s = 1; s < v.sampleCount; s++) { float kids = 0f; int kc = v.GetSampleChildrenCount(s), c = s + 1; for (int k = 0; k < kc; k++) { kids += v.GetSampleTimeMs(c); c += v.GetSampleChildrenCountRecursive(c) + 1; } var nm = v.GetSampleName(s); self.TryGetValue(nm, out double x); self[nm] = x + v.GetSampleTimeMs(s) - kids; whole.TryGetValue(nm, out x); whole[nm] = x + v.GetSampleTimeMs(s); }
                foreach (var (kind, d) in new[] { ("self", self), ("whole", whole) }) { var l = new List<KeyValuePair<string, double>>(d); l.Sort((x, y) => y.Value.CompareTo(x.Value)); sb.Append($"S|{Time.realtimeSinceStartup - liftT:0.0} s after lift {stage}|{v.frameTimeMs:0} ms|{kind}"); for (int i = 0; i < Mathf.Min(kind == "self" ? 14 : back > 8 ? 60 : 26, l.Count); i++) sb.Append($"|{l[i].Key} {l[i].Value:0}"); sb.Append('\n'); }
            }
            File.AppendAllText(Path.Combine(dir, "start_long.txt"), sb.ToString());
        }
    }
}
