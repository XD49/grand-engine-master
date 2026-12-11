using System.Collections.Generic;
using System.Linq;
using GE.Survival.Core;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.FireScene.EditorTools
{
    // PERF-1 probe: opens Survival_Fire or Survival_One, plays, then for each weather (calm, snowfall, blizzard, clear) runs 300
    // frames at a fixed 1/60 s and logs one "PERFPROBE" line: chunk rebuilds (and per 60 frames), cell changes, main-thread ms a
    // frame (avg / p50 / p99), KB allocated a frame. Then it quits. Main-thread CPU in the editor, not a build's fps.
    //   Unity -batchmode -projectPath <GrandEngine> -executeMethod GE.Survival.FireScene.EditorTools.PerfProbe.Run -logFile <log>
    //     -perfScene one|fire   which scene (default fire)
    //     -perfFullWind         Survival_Fire only: its rising scene wind at full strength from the start
    //     -perfOldMarks         redraw on any change (RedrawEps 0), the rule before PERF-1, for a before/after
    //     -perfStacks           adds a table of who marks cells and regions (slows the frames: ignore its ms)
    public static class PerfProbe
    {
        static readonly Dictionary<string, int> who = new Dictionary<string, int>();
        static int frames, waitF, cells; static GroundData g; static bool stacks, fullWind, oldMarks; static string scene;
        static readonly string[] names = { "calm", "snowfall", "blizzard", "clear" };
        static int phase = -1, r0, c0; static double tPrev, msSum; static long aPrev, kbSum; static int bucketR; static readonly List<string> buckets = new List<string>();
        static readonly List<double> fms = new List<double>(); static Unity.Profiling.ProfilerRecorder gcRec;
        public static void Run()
        {
            who.Clear(); frames = waitF = cells = 0; g = null; phase = -1; fms.Clear(); buckets.Clear();
            var args = System.Environment.GetCommandLineArgs();
            int k = System.Array.IndexOf(args, "-perfScene"); scene = k >= 0 ? args[k + 1] : "fire"; stacks = args.Contains("-perfStacks"); fullWind = args.Contains("-perfFullWind"); oldMarks = args.Contains("-perfOldMarks");
            EditorSceneManager.OpenScene(scene == "one" ? "Assets/_Survival/Scenes/Survival_One.unity" : FireSceneTools.ScenePath);
            EditorApplication.update += Step; EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static void Hit(string kind)
        {
            var st = new System.Diagnostics.StackTrace(2, false).GetFrames();
            var key = kind + ": " + string.Join(" < ", st.Select(f => f.GetMethod()).Where(m => m != null && m.DeclaringType != null && !m.DeclaringType.FullName.StartsWith("System") && !m.DeclaringType.FullName.StartsWith("UnityEngine")).Take(6).Select(m => m.DeclaringType.Name + "." + m.Name));
            who.TryGetValue(key, out int n); who[key] = n + 1;
        }
        static void Step()
        {
            if (!EditorApplication.isPlaying) return;
            var v = Object.FindFirstObjectByType<SurvivalValley>(); var snow = Object.FindFirstObjectByType<GE.Survival.Snow.SnowRig>();
            if (g == null)
            {
                if (!v || !v.Ready || !snow) return; if (++waitF < 120) return; g = v.Ground; Time.captureDeltaTime = 1f / 60f; var rig = Object.FindFirstObjectByType<GE.Survival.FireScene.FireRig>(); if (rig) Debug.Log($"PERFPROBE fire rig: scene s {rig.SceneS:0.0}, wind {snow.Weather.WindMs:0.0} m/s, added {snow.Weather.WindAdd:0.0}"); if (rig && fullWind) rig.SceneS = 1e6f; if (oldMarks) v.Chunks.RedrawEps = 0f; gcRec = Unity.Profiling.ProfilerRecorder.StartNew(Unity.Profiling.ProfilerCategory.Memory, "GC Allocated In Frame");
                g.CellChanged += (i, j) => { cells++; if (stacks && phase >= 0) Hit(names[phase] + " cell"); };
                if (stacks) g.RegionChanged += (a, b, c, d) => { if (phase >= 0) Hit(names[phase] + " region"); };
                return;
            }
            double t = Time.realtimeSinceStartupAsDouble; long a = System.GC.GetAllocatedBytesForCurrentThread();
            if (phase >= 0 && frames > 0) { double f = (t - tPrev) * 1000.0; msSum += f; fms.Add(f); kbSum += gcRec.Valid ? gcRec.LastValue : a - aPrev; }
            tPrev = t; aPrev = a;
            if (phase >= 0 && frames > 0 && frames % 60 == 0) { buckets.Add((v.Chunks.Rebuilds - bucketR).ToString()); bucketR = v.Chunks.Rebuilds; }
            if (phase < 0 || ++frames >= 300)
            {
                if (phase >= 0)
                {
                    fms.Sort(); int nf = Mathf.Max(1, fms.Count);
                    Debug.Log($"PERFPROBE {scene} {names[phase]} (wind {snow.Weather.WindMs:0.0} m/s): 300 frames, chunk rebuilds {v.Chunks.Rebuilds - r0} (per 60 f: {string.Join(" ", buckets)}), cell changes {cells - c0}, ms/frame avg {msSum / nf:0.00} p50 {fms[nf / 2]:0.00} p99 {fms[Mathf.Min(nf - 1, (int)(nf * 0.99f))]:0.00}, KB/frame {kbSum / 1024.0 / nf:0.0}, last rebuild {v.Chunks.LastRebuildMs:0.0} ms, waiting {v.Chunks.Waiting}");
                }
                phase++; frames = 0; msSum = 0; kbSum = 0; fms.Clear(); buckets.Clear();
                if (phase >= 4)
                {
                    EditorApplication.update -= Step; gcRec.Dispose();
                    foreach (var kv in who.OrderByDescending(x => x.Value).Take(20)) Debug.Log($"PERFPROBE {kv.Value,7}  {kv.Key}");
                    EditorApplication.Exit(0); return;
                }
                snow.SetWeatherNow((GE.Survival.Snow.WeatherKind)phase); r0 = v.Chunks.Rebuilds; c0 = cells; bucketR = r0;
            }
        }
    }
}
