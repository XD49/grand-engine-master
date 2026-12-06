using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // Rebuild day 14 speed pass: the stress map in a player build. Only with "-stress" on the command line; otherwise it does nothing.
    // The map is StressMap (M1 v2 C1-3: shared with tools/bot/stress.cs; size from "-stressSize N" or the knob stress_size, 1 = 1,000
    // belts, 200 machines, 100 chests; it feeds iron and coal),
    // then frame times at time scale 1 and 8, written to "-stressOut <file>" (default: stress.txt next to the exe), then it quits.
    public class StressRun : MonoBehaviour
    {
        const int WARM = 120, FRAMES = 600, FRAMES8 = 300;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-stress") < 0) return;
            DontDestroyOnLoad(new GameObject("StressRun").AddComponent<StressRun>().gameObject);
        }

        StressMap map;

        void LateUpdate() { map?.FeedDrain(); } // iron into the lanes, the drains emptied, coal topped up
        void OnDestroy() { map?.End(); } // C1-4 review: the arms' heat need back

        IEnumerator Start()
        {
            float wait = 0f;
            while ((Engineer.I == null || EngineCore.I == null) && wait < 30f) { wait += Time.unscaledDeltaTime; yield return null; }
            yield return new WaitForSecondsRealtime(1.5f);
            Knobs.Set("field_shape", 1f); Knobs.Set("field_base_m", 500f);
            yield return null;
            string head = Build();
            // probes for the first-strike hitch: warm one pop or one klink before measuring
            var argv = System.Environment.GetCommandLineArgs();
            Drill d0 = null; foreach (var b in Grid.all) if (b is Drill dd) { d0 = dd; break; } // old vein drills only (the map's drills are burner drills now)
            if (d0 != null && System.Array.IndexOf(argv, "-stressWarmPop") >= 0) { StrikePop.Make(d0, 1); StrikePop.Make(d0, 2); head += "  warmed: pop" + (char)10; }
            if (System.Array.IndexOf(argv, "-stressWarmKlink") >= 0) { Sfx.Klink(1f, false); head += "  warmed: klink" + (char)10; }
            yield return new WaitForSecondsRealtime(0.5f);
            var sb = new System.Text.StringBuilder(head);
            sb.Append($"  player {Application.unityVersion}, {Screen.width}x{Screen.height}, {SystemInfo.graphicsDeviceName}, vSync {QualitySettings.vSyncCount}, target fps {Application.targetFrameRate}\n");
            foreach (var (scale, n) in new[] { (1f, FRAMES), (8f, FRAMES8) })
            {
                Time.timeScale = scale;
                for (int i = 0; i < WARM; i++) yield return null;
                string[] markers = { "PlayerLoop", "Update.ScriptRunBehaviourUpdate", "PreLateUpdate.ScriptRunBehaviourLateUpdate", "PostLateUpdate.UpdateAllRenderers" };
                var recs = new Unity.Profiling.ProfilerRecorder[markers.Length];
                for (int i = 0; i < markers.Length; i++) recs[i] = Unity.Profiling.ProfilerRecorder.StartNew(Unity.Profiling.ProfilerCategory.Internal, markers[i], 1);
                var sums = new double[markers.Length]; var ok = new bool[markers.Length];
                var dts = new List<float>(); int gc0 = System.GC.CollectionCount(0); long steps0 = Sim.TickNo;
                yield return null;
                for (int f = 0; f < n; f++)
                {
                    yield return null;
                    dts.Add(Time.unscaledDeltaTime * 1000f);
                    for (int i = 0; i < markers.Length; i++) if (recs[i].Valid && recs[i].LastValue > 0) { ok[i] = true; sums[i] += recs[i].LastValue / 1e6; }
                }
                foreach (var r in recs) r.Dispose();
                dts.Sort(); double mean = 0; foreach (var d in dts) mean += d; mean /= dts.Count;
                sb.Append($"  time scale {scale}: {dts.Count} frames, frame ms mean {mean:0.00}, p50 {dts[dts.Count / 2]:0.00}, p95 {dts[(int)(dts.Count * 0.95f)]:0.00}, max {dts[dts.Count - 1]:0.00} ({1000.0 / mean:0} fps); gen0 GCs {System.GC.CollectionCount(0) - gc0}; sim steps {Sim.TickNo - steps0}\n    per frame ms:");
                for (int i = 0; i < markers.Length; i++) sb.Append($" {markers[i]} {(ok[i] ? (sums[i] / dts.Count).ToString("0.00") : "n/a")};");
                sb.Append('\n');
            }
            Time.timeScale = 1f; Knobs.Reload();
            var args = System.Environment.GetCommandLineArgs(); int o = System.Array.IndexOf(args, "-stressOut");
            string path = o >= 0 && o + 1 < args.Length ? args[o + 1] : System.IO.Path.Combine(System.IO.Path.GetDirectoryName(Application.dataPath), "stress.txt");
            System.IO.File.WriteAllText(path, sb.ToString());
            Application.Quit();
        }

        string Build()
        {
            map = StressMap.Build(StressMap.Size());
            if (map.blocks.Count == 0) return "STRESS FAIL: no free patch\n";
            int needs = 0, powered = 0;
            foreach (var b in Grid.all) if (Power.Needs(b)) { needs++; if (Power.At(b) > 0.5f) powered++; }
            var mid = map.Middle;
            Engineer.I.transform.position = new Vector3(mid.x, Engineer.I.transform.position.y, mid.z);
            return $"{map.Head}; {needs} need power, {powered} powered\n";
        }
    }
}
