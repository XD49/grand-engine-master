using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.Terrain.EditorTools
{
    // LAND-12K-1's start-time cuts may not move one number of the land: both lands, seeds 1 to 8, against what the code before the cuts wrote.
    //   -executeMethod GE.Survival.Terrain.EditorTools.LandCutsGate.WriteAndQuit -cutsOut <file>                 (the code before: the reference)
    //   -executeMethod GE.Survival.Terrain.EditorTools.LandCutsGate.CheckAndQuit -cutsRef <file> -cutsOut <file> (the code with the cuts)
    public static class LandCutsGate
    {
        const int Seeds = 8;
        static ulong SheetSum(IEnumerable<Mesh> sheets)
        {
            ulong h = 1469598103934665603UL; foreach (var m in sheets) { foreach (var v in m.vertices) h = Land12kGate.Mix(Land12kGate.Mix(Land12kGate.Mix(h, v.x), v.y), v.z); foreach (var v in m.normals) h = Land12kGate.Mix(Land12kGate.Mix(Land12kGate.Mix(h, v.x), v.y), v.z); foreach (int k in m.triangles) { h ^= (uint)k; h *= 1099511628211UL; } }
            return h;
        }
        static string Sheets(ValleyMap v)
        {
            var root = new GameObject("sheets").transform; int n = WaterSurfaces.Build(v, root); var l = WaterSurfaces.Sheets(root); ulong s = SheetSum(l.Select(q => q.mesh)); Object.DestroyImmediate(root.gameObject); return $"sheets with normals and triangles {n} {s}";
        }
        public static void WriteAndQuit()
        {
            int code = 0; var o = new List<string>();
            try
            {
                var t = Land12kGate.Copy();
                foreach (bool big in new[] { false, true }) for (int s = 1; s <= Seeds; s++)
                { Land12kGate.SetSwitch(t.shape, big); string w = $"{(big ? "12km" : "today")} seed {s} | "; var fs = Land12kGate.Facts(t, s, out var note); foreach (var f in fs) o.Add(w + f); o.Add(w + Sheets(Land12kGate.Land(t, s).Valley)); Debug.Log($"CUTS reference {w}{note}"); }
            }
            catch (System.Exception e) { Debug.LogError("CUTS " + e); code = 3; }
            File.WriteAllLines(Land12kGate.Arg("-cutsOut"), o); EditorApplication.Exit(code);
        }
        // the sheets counted on other threads, hung one at a time as the start hangs them
        static string SheetsLater(ValleyMap v)
        {
            var root = new GameObject("sheets").transform; var w = WaterSurfaces.Later(v, new Vector2(300f, -200f)); int turns = 0; while (!w.Put(root, 1, true) && turns++ < 1000) { }
            var l = w.Sheets(); ulong s = SheetSum(l.Select(q => q.mesh)); int n = w.Made; Object.DestroyImmediate(root.gameObject); return $"sheets with normals and triangles {n} {s}";
        }
        static List<string> FromDisk(TerrainSettings t, int s, out string said, out ValleyMap valley)
        {
            NetKeep.On = true; try { var r = Land12kGate.Facts(t, s, out _); said = NetKeep.LastSaid; NetKeep.Writing?.Wait(); valley = Land12kGate.Land(t, s).Valley; return r; } finally { NetKeep.On = false; }
        }
        public static void CheckAndQuit()
        {
            int bad = 0; var o = new List<string>(); void Check(bool ok, string s) { if (!ok) bad++; s = (ok ? "PASS " : "FAIL ") + s; o.Add(s); Debug.Log("CUTS " + s); }
            try
            {
                var want = File.ReadAllLines(Land12kGate.Arg("-cutsRef")).ToLookup(l => l.Substring(0, l.IndexOf(" | ")), l => l.Substring(l.IndexOf(" | ") + 3)); var t = Land12kGate.Copy();
                if (Directory.Exists(NetKeep.Folder)) foreach (var f in Directory.GetFiles(NetKeep.Folder, "net_*.bin")) File.Delete(f); // the game's own kept nets: made again below
                foreach (bool big in new[] { false, true }) for (int s = 1; s <= Seeds; s++)
                {
                    Land12kGate.SetSwitch(t.shape, big); string who = $"{(big ? "12km" : "today")} seed {s}"; var w = want[who].ToList();
                    void Same(string how, List<string> f) { var d = f.Where((x, i) => i >= w.Count || w[i] != x).ToList(); Check(w.Count > 10 && f.Count == w.Count && d.Count == 0, $"{who}, {how}: {f.Count - d.Count} of {w.Count} sums as before the cuts{(d.Count > 0 ? "; different: " + string.Join(", ", d) : "")}"); }
                    var a = Land12kGate.Facts(t, s, out _); a.Add(Sheets(Land12kGate.Land(t, s).Valley)); Same("made here", a);
                    var b = FromDisk(t, s, out string said1, out var v1); Check(said1.StartsWith("made: "), $"{who}: the first start makes its net ({said1})");
                    var c = FromDisk(t, s, out string said2, out var v2); Check(said2.StartsWith("read from the disk"), $"{who}: the second start: {said2}"); c.Add(SheetsLater(v2)); Same("its net from the disk, its sheets from other threads", c);
                    if (s > 1) continue;
                    // one byte wrong in the file: it is found, and the net is made again
                    var file = new DirectoryInfo(NetKeep.Folder).GetFiles("net_*.bin").OrderByDescending(q => q.LastWriteTimeUtc).First().FullName; var d0 = File.ReadAllBytes(file); d0[d0.Length / 2] ^= 1; File.WriteAllBytes(file, d0);
                    var e = FromDisk(t, s, out string said3, out _); e.Add(SheetsLater(v2)); Check(said3 == "made: its file is broken", $"{who}, one bit wrong in the file: {said3}"); Same("after the broken file", e);
                    // another setting: never the kept net
                    var ns = big ? Land12k.Net(s) : new ValleyNetSettings(); string k0 = NetKeep.Key(s, ns); ns.wallVar += 0.01f; Check(k0 != null && k0 != NetKeep.Key(s, ns), $"{who}: a net setting changed by a hundredth is another file");
                }
            }
            catch (System.Exception e) { Check(false, "exception " + e); }
            string end = bad == 0 ? "GATE PASS" : $"GATE FAIL, {bad} red"; o.Add(end); Debug.Log("CUTS " + end); File.WriteAllLines(Land12kGate.Arg("-cutsOut"), o); EditorApplication.Exit(bad == 0 ? 0 : 1);
        }
    }
}
