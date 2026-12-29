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
    }
}
