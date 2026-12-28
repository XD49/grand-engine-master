using System.Collections.Generic;
using System.IO;
using GE.Survival.Loop.EditorTools;
using GE.Survival.Terrain;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.LoopScene.EditorTools
{
    // LAND-12K-1: the menu's own start on the 12 km land (or today's, without -l12kOn): seconds of black, where they went, where he stands, the errors, one picture.
    // The land asset is changed in memory for this run only.
    //   -executeMethod GE.Survival.LoopScene.EditorTools.Land12kStart.RunAndQuit -l12kOut <folder> [-l12kOn] [-l12kSeed n]
    public static class Land12kStart
    {
        static string dir, tag; static bool on; static int seedWas, bad, step, lastF; static double t0; static float black0, liftAt; static readonly List<string> errors = new List<string>(); static System.Reflection.PropertyInfo blackUp;
        static void Say(string s) { Debug.Log("L12S " + s); File.AppendAllText(Path.Combine(dir, $"start_{tag}.txt"), s + "\n"); }
        static void Check(bool ok, string s) { if (!ok) bad++; Say((ok ? "PASS " : "FAIL ") + s); }
        static string Arg(string n) { var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, n); return i >= 0 && i + 1 < a.Length ? a[i + 1] : null; }
        public static void RunAndQuit()
        {
            on = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-l12kOn") >= 0; dir = Path.GetFullPath(Arg("-l12kOut")); Directory.CreateDirectory(dir); var land = LoopSceneTools.Land(); seedWas = land.seed; land.seed = int.TryParse(Arg("-l12kSeed"), out int sd) ? sd : 1;
            tag = $"{(on ? "12km" : "today")}_seed{land.seed}"; File.Delete(Path.Combine(dir, $"start_{tag}.txt"));
            land.shape.valley.land12k = on; Say($"=== {tag} ===");
            foreach (var a in System.AppDomain.CurrentDomain.GetAssemblies()) { var t = a.GetType("GE.Survival.CrashWatch.CrashWatchRestart", false); if (t != null) blackUp = t.GetProperty("BlackUp"); }
            Application.logMessageReceived += Heard; t0 = EditorApplication.timeSinceStartup; EditorApplication.update += Step; EditorApplication.delayCall += () => { black0 = Time.realtimeSinceStartup; SleeperStart.Play(); };
        }
        static void Heard(string s, string st, LogType t)
        {
            if (t == LogType.Exception || t == LogType.Error || t == LogType.Assert) errors.Add(s + " | " + (st ?? "").Split('\n')[0]);
            if (s.StartsWith("TERRAIN seed") || s.StartsWith("BIOME ") || s.StartsWith("CW ") && s.Contains(" ms")) Say($"  [{Time.realtimeSinceStartup - black0:0.0} s] {(s.Length > 900 ? s.Substring(0, 900) : s)}");
        }
        static void Done() { EditorApplication.update -= Step; Application.logMessageReceived -= Heard; var land = LoopSceneTools.Land(); land.seed = seedWas; land.shape.valley.land12k = false; SleeperStart.Set(false); Say(bad == 0 ? "PASS" : $"{bad} red"); EditorApplication.Exit(bad == 0 ? 0 : 1); }
        static void Step()
        {
            if (EditorApplication.timeSinceStartup - t0 > 900) { Check(false, "timeout"); Done(); return; }
            if (!EditorApplication.isPlaying || Time.frameCount == lastF) return; lastF = Time.frameCount; float now = Time.realtimeSinceStartup;
            try
            {
                var t = Object.FindAnyObjectByType<TerrainOne>(); bool black = blackUp != null && (bool)blackUp.GetValue(null);
                if (step == 0 && t && t.Ready && !black)
                {
                    step = 1; liftAt = now; var p = t.Player.transform.position; var v = t.Gen.Valley; float g = t.Ground.SurfaceHeight(p.x, p.z);
                    Say($"BLACK {now - black0:0.0} s from the press; the net {v.Net.BuildMs / 1000f:0.0} s, the land and its first window {t.GenerateMs / 1000f:0.0} s, near ground {t.RingMs / 1000f:0.0} s, far land {t.Far.BuildMs / 1000f:0.0} s; memory {System.GC.GetTotalMemory(false) / 1048576} MB managed, {UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong() / 1048576} MB in all");
                    Check(t.Land12kOn == on, $"the switch is {(on ? "on" : "off")}"); Say($"  he is at {p}, the start place {t.StartSite}, the land's middle {t.LandMiddle}, its edge {t.LandEdgeM:0} m from there");
                    Check(t.InsideEdge(p), "he is inside the edge"); Check(Mathf.Abs(p.y - g) < 3f, $"he stands on the ground: {p.y - g:0.00} m over it"); Check(new Vector2(p.x - t.StartSite.x, p.z - t.StartSite.z).magnitude < 210f, "he is within 210 m of the start place"); Check(!(v.WaterLevel(p.x, p.z) > g + 0.1f), "he is not in water");
                }
                if (step == 1 && now - liftAt > 12f) { step = 2; ScreenCapture.CaptureScreenshot(Path.Combine(dir, $"start_{tag}.png")); }
                if (step == 2 && now - liftAt > 15f) { step = 3; Say($"errors in the start: {errors.Count}"); for (int k = 0; k < errors.Count && k < 12; k++) Say("  " + (errors[k].Length > 400 ? errors[k].Substring(0, 400) : errors[k])); Check(errors.Count == 0, "no error"); Done(); }
            }
            catch (System.Exception e) { Check(false, "exception " + e); Done(); }
        }
    }
}
