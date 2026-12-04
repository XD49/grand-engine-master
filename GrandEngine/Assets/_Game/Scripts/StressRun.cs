using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // Rebuild day 14 speed pass: the stress map in a player build. Only with "-stress" on the command line; otherwise it does nothing.
    // The same map as tools/bot/stress.cs (25 ore chains + 25 fed belt lanes = 1,000 belts, 200 machines, 100 chests, all powered),
    // then frame times at time scale 1 and 8, written to "-stressOut <file>" (default: stress.txt next to the exe), then it quits.
    public class StressRun : MonoBehaviour
    {
        const int ROWS = 25, LANE = 20, WARM = 120, FRAMES = 600, FRAMES8 = 300;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-stress") < 0) return;
            DontDestroyOnLoad(new GameObject("StressRun").AddComponent<StressRun>().gameObject);
        }

        readonly List<BeltTile> feeds = new List<BeltTile>(), drains = new List<BeltTile>(), all = new List<BeltTile>();

        void LateUpdate()
        {
            foreach (var bt in feeds) { var from = bt.origin - Grid.Dirs[bt.dir]; if (bt.CanTake(OreType.Iron, from)) bt.Take(OreType.Iron, from); }
            foreach (var bt in drains) if (bt.items.Count > 0) bt.Drain();
        }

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
            Drill d0 = null; foreach (var b in Grid.all) if (b is Drill dd) { d0 = dd; break; }
            if (d0 != null && System.Array.IndexOf(argv, "-stressWarmPop") >= 0) { StrikePop.Make(d0, 1); StrikePop.Make(d0, 2); head += "  warmed: pop" + (char)10; }
            if (d0 != null && System.Array.IndexOf(argv, "-stressWarmKlink") >= 0) { Sfx.Klink(1f, false); head += "  warmed: klink" + (char)10; }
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

        // the map (keep in step with tools/bot/stress.cs)
        string Build()
        {
            int W = 62, H = ROWS * 3 + 2;
            var O = new Vector2Int(int.MinValue, 0);
            for (int z = 40; z < 400 && O.x == int.MinValue; z += 6)
                for (int x = -W / 2; x > -W / 2 - 60 && O.x == int.MinValue; x -= 10)
                {
                    var c = new Vector2Int(x + 30, -z - H); bool free = true;
                    for (int i = -1; i <= W && free; i++) for (int j = -1; j <= H && free; j++) if (!Grid.Free(c + new Vector2Int(i, j))) free = false;
                    if (free) O = c;
                }
            if (O.x == int.MinValue) return "STRESS FAIL: no free patch\n";
            System.Func<int, int, Vector2Int> T = (x, y) => O + new Vector2Int(x, y);
            var parent = new GameObject("StressMap").transform;
            int machines = 0;
            for (int col = 0; col < 2; col++)
                for (int r = 0; r < ROWS; r++)
                {
                    int bx = col * 31, y = r * 3;
                    if (col == 0)
                    {
                        var dep = Deposit.Make(T(bx, y), 2, OreType.Iron, 1f, parent);
                        Drill.Place(dep); machines++;
                        Inserter.Make(T(bx + 2, y), 1); machines++;
                        for (int i = 0; i < LANE - 1; i++) all.Add(BeltTile.Make(T(bx + 3 + i, y), 1));
                        Inserter.Make(T(bx + 2 + LANE, y), 1); machines++;
                        Smelter.Make(T(bx + 3 + LANE, y), 1); machines++;
                        all.Add(BeltTile.Make(T(bx + 4 + LANE, y), 1));
                        Inserter.Make(T(bx + 5 + LANE, y), 1); machines++;
                        Chest.Make(T(bx + 6 + LANE, y));
                    }
                    else
                    {
                        var lane = new List<BeltTile>();
                        for (int i = 0; i < LANE - 1; i++) lane.Add(BeltTile.Make(T(bx + 3 + i, y), 1));
                        var dr = BeltTile.Make(T(bx + 2 + LANE, y), 1);
                        all.AddRange(lane); all.Add(dr); feeds.Add(lane[0]); drains.Add(dr);
                        for (int k = 0; k < 3; k++) { int x = bx + 7 + k * 5; Inserter.Make(T(x, y + 1), 0); machines++; Chest.Make(T(x, y + 2)); }
                    }
                }
            Belts.Ensure();
            for (int pass = 0; pass < 8; pass++)
                foreach (var bt in all) { var from = bt.origin - Grid.Dirs[bt.dir]; while (bt.CanTake(OreType.Iron, from)) bt.Take(OreType.Iron, from); }
            int needs = 0, powered = 0;
            foreach (var b in Grid.all) if (Power.Needs(b)) { needs++; if (Power.At(b) > 0.5f) powered++; }
            var mid = Grid.ToWorld(T(W / 2, H / 2));
            Engineer.I.transform.position = new Vector3(mid.x, Engineer.I.transform.position.y, mid.z);
            return $"STRESS player: patch at {O}, {all.Count} belts, {machines} machines, {Grid.all.Count} buildings; {needs} need power, {powered} powered\n";
        }
    }
}
