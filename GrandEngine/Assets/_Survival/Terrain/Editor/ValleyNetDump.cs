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
        // MOUNTAIN-1 parity gate: the same fingerprints as the land tuner page (node tuner/parity.js) on seeds 1-4, with the default giant,
        // with none, and with a pasted block of two giants. Batch: -executeMethod ...ValleyNetDump.ParityAndQuit
        public static void ParityAndQuit()
        {
            const string paste = "{\"seed\":1,\"walkCapDeg\":50,\"net\":{\"shelfEveryM\":40,\"giants\":[{\"x\":0.3,\"z\":0.6,\"heightM\":800,\"radiusM\":1100},{\"x\":0.75,\"z\":0.3,\"heightM\":400,\"radiusM\":600}]}}";
            for (int seed = 1; seed <= 4; seed++) { var v = new ValleyNet(seed); Debug.Log($"VNET PARITY default seed {seed}: used {v.UsedSeed} fp {v.Fingerprint()} start {v.StartX:F2},{v.StartZ:F2}"); }
            string pd = Path.GetFullPath(Path.Combine(Application.dataPath, "../Logs/vnprobe")); Directory.CreateDirectory(pd);
            ValleyNet.Probe = (nm, a) => { var b = new byte[a.Length * 4]; Buffer.BlockCopy(a, 0, b, 0, b.Length); File.WriteAllBytes(Path.Combine(pd, nm + ".bin"), b); };
            var n = new ValleyNet(1, new ValleyNetSettings { giants = new System.Collections.Generic.List<ValleyNetSettings.Giant>() }); Debug.Log($"VNET PARITY none seed 1: used {n.UsedSeed} fp {n.Fingerprint()}");
            ValleyNet.Probe = null;
            for (int seed = 1; seed <= 8; seed++) { var h = new ValleyNet(seed, new ValleyNetSettings { giants = new System.Collections.Generic.List<ValleyNetSettings.Giant>() }); Debug.Log($"VNET PARITY home seed {seed}: used {h.UsedSeed} fp {h.Fingerprint()} start {(h.HasStart ? $"{h.StartX:F2},{h.StartZ:F2}" : "NONE")}"); }
            var ps = ValleyMap.NetSettingsOf(paste); var p = new ValleyNet(1, ps);
            Debug.Log($"VNET PARITY paste seed 1: used {p.UsedSeed} fp {p.Fingerprint()} (giants {ps.giants.Count}, maxSlope {ps.maxSlope}, steps {ps.steps}, shelf {ps.shelfEveryM})");
            // MOUNTAIN-1b: the tuner's "Three giants" preset per seed: final heights + water to Logs/vnprobe for the page compare
            string[] three = { "{\"seed\":1,\"net\":{\"giants\":[{\"x\":0.99,\"z\":0.5,\"heightM\":1100,\"radiusM\":1700},{\"x\":0.5,\"z\":0.01,\"heightM\":750,\"radiusM\":1100},{\"x\":0.55,\"z\":0.8,\"heightM\":600,\"radiusM\":900}],\"startAtX\":0.38,\"startAtZ\":0.5,\"startAtR\":600}}", "{\"seed\":2,\"net\":{\"giants\":[{\"x\":0.66,\"z\":0.96,\"heightM\":1100,\"radiusM\":1700},{\"x\":0.96,\"z\":0.34,\"heightM\":750,\"radiusM\":1100},{\"x\":0.23,\"z\":0.65,\"heightM\":600,\"radiusM\":900}],\"startAtX\":0.46,\"startAtZ\":0.39,\"startAtR\":600}}", "{\"seed\":3,\"net\":{\"giants\":[{\"x\":0.06,\"z\":0.71,\"heightM\":1100,\"radiusM\":1700},{\"x\":0.71,\"z\":0.94,\"heightM\":750,\"radiusM\":1100},{\"x\":0.33,\"z\":0.25,\"heightM\":600,\"radiusM\":900}],\"startAtX\":0.61,\"startAtZ\":0.45,\"startAtR\":600}}", "{\"seed\":4,\"net\":{\"giants\":[{\"x\":0.3,\"z\":0.95,\"heightM\":1100,\"radiusM\":1700},{\"x\":0.95,\"z\":0.7,\"heightM\":750,\"radiusM\":1100},{\"x\":0.21,\"z\":0.43,\"heightM\":600,\"radiusM\":900}],\"startAtX\":0.55,\"startAtZ\":0.39,\"startAtR\":600}}" };
            for (int s = 0; s < three.Length; s++)
            {
                var ts = ValleyMap.NetSettingsOf(three[s]); var t = new ValleyNet(s + 1, ts); int wet = 0; foreach (var w in t.Water) if (w > 0f) wet++;
                var b = new byte[t.H.Length * 4]; Buffer.BlockCopy(t.H, 0, b, 0, b.Length); File.WriteAllBytes(Path.Combine(pd, $"three_s{s + 1}_H.bin"), b);
                Debug.Log($"VNET THREE seed {s + 1}: tries {t.Tries} start {(t.HasStart ? $"{t.StartX:F0},{t.StartZ:F0}" : "NONE")} lake cells {wet} build {t.BuildMs:F0} ms giants {ts.giants.Count} startAt {ts.startAtX},{ts.startAtZ}");
            }
            // PARITY-1: final heights for seeds 1-4 with no giant, the default giant and two pasted giants (node tuner/finalcmp.js)
            string[] kinds = { "none", "default", "two" };
            for (int s = 1; s <= 4; s++) for (int kd = 0; kd < 3; kd++)
            {
                var ks = kd == 0 ? new ValleyNetSettings { giants = new System.Collections.Generic.List<ValleyNetSettings.Giant>() } : kd == 1 ? new ValleyNetSettings() : ValleyMap.NetSettingsOf(paste);
                var t = new ValleyNet(s, ks); var b = new byte[t.H.Length * 4]; Buffer.BlockCopy(t.H, 0, b, 0, b.Length); File.WriteAllBytes(Path.Combine(pd, $"{kinds[kd]}_s{s}_H.bin"), b);
                Debug.Log($"VNET FINAL {kinds[kd]} seed {s}: used {t.UsedSeed} start {(t.HasStart ? $"{t.StartX:F0},{t.StartZ:F0}" : "NONE")} build {t.BuildMs:F0} ms");
            }
            EditorApplication.Exit(0);
        }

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
