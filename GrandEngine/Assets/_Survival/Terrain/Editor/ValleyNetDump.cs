using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.Terrain.EditorTools
{
    // VALLEY-NET-1 stage A: builds the valley net for seeds 1-4, logs time, junctions, lakes, the drain check, and dumps each for
    // tools/level/valley_net_map.py (the whole world, and 1 km round the start next to the LD drawing). Batch: -executeMethod ...RunAndQuit
    public static class ValleyNetDump
    {
        [MenuItem("GE/Survival/Valley net: dump seeds 1-4")]
        public static void Run()
        {
            string dir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/playtest/valleynet")); Directory.CreateDirectory(dir);
            var a = new ValleyNet(1); var b = new ValleyNet(1);
            Debug.Log($"VNET determinism seed 1: {(a.Fingerprint() == b.Fingerprint() ? "same" : "DIFFERENT")}");
            for (int seed = 1; seed <= 4; seed++)
            {
                var v = seed == 1 ? a : new ValleyNet(seed); bool dr = v.AllDrain(out int bad);
                int major = 0; foreach (var j in v.Junctions) if (j.Major) major++;
                int lakes = 0; foreach (var w in v.Water) if (w > 0f) lakes++;
                Debug.Log($"VNET seed {seed}: {v.N} cells of {v.Cell:F2} m, build {v.BuildMs:F0} ms (erosion {v.ErodeMs:F0} ms), tries {v.Tries}, drains {dr} (bad {bad}), " +
                          $"junctions {v.Junctions.Count} (major {major}), lake cells {lakes}, start {(v.HasStart ? $"{v.StartX:F0},{v.StartZ:F0}" : "NONE")}");
                Write(v, Path.Combine(dir, $"net_s{seed}.bin"), v.StartX, v.StartZ);
                // the same land with river cutting only (no glacier rule), cut round the same start: which part does what
                Write(new ValleyNet(v.UsedSeed, new ValleyNetSettings { glacier = false }), Path.Combine(dir, $"net_s{seed}_rivers_only.bin"), v.StartX, v.StartZ);
            }
        }

        public static void RunAndQuit()
        {
            try { Run(); } catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); return; }
            EditorApplication.Exit(0);
        }

        static void Write(ValleyNet v, string path, float sx, float sz)
        {
            using (var w = new BinaryWriter(File.Create(path)))
            {
                w.Write(v.N); w.Write(v.Cell); foreach (var h in v.H) w.Write(h); foreach (var h in v.Water) w.Write(h); foreach (var h in v.Area) w.Write(h);
                w.Write(1); w.Write(sx); w.Write(sz);
                w.Write(v.Junctions.Count); foreach (var j in v.Junctions) { w.Write(j.X); w.Write(j.Z); w.Write(j.Arms); w.Write(j.Area); w.Write(j.Major ? 1 : 0); }
                w.Write(v.Rivers.Count);
                foreach (var r in v.Rivers) { w.Write(r.X.Count); for (int k = 0; k < r.X.Count; k++) { w.Write(r.X[k]); w.Write(r.Z[k]); w.Write(r.Area[k]); } }
                const int m = 1000; w.Write(m);
                for (int z = 0; z < m; z++) for (int x = 0; x < m; x++) w.Write(v.HeightAt(sx - 500 + x + 0.5f, sz - 500 + z + 0.5f));
                for (int z = 0; z < m; z++) for (int x = 0; x < m; x++) w.Write(v.WaterAt(sx - 500 + x + 0.5f, sz - 500 + z + 0.5f));
            }
        }
    }
}
