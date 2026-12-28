using System; using GE.Survival.Terrain; using UnityEngine;
static class PW { static void Main(string[] a) { string rt = Type.GetType("Mono.Runtime") != null ? "Mono" : ".NET";
  for (int k = 2; k < a.Length; k++) { var v = P.Shape(a[0]); int seed = int.Parse(a[k]); Prog2.Switch(v, a[1] == "on"); var m = new ValleyMap(seed, v);
    long n = 0, wetN = 0; long big = 0; var w = System.Diagnostics.Stopwatch.StartNew();
    for (int b = 0; b < m.WaterBodies; b++) { var box = m.WaterBox(b); int nx = Mathf.CeilToInt(box.width / 1f) + 1, nz = Mathf.CeilToInt(box.height / 1f) + 1; if ((long)nx * nz > big) big = (long)nx * nz;
      for (int j = 0; j < nz; j++) for (int i = 0; i < nx; i++) { float x = box.x + i, z = box.y + j; n++; if (Mathf.Abs(m.WaterLevel(x, z, out float ice, out _) - m.WaterLevelOf(b)) < 0.01f) wetN++; } }
    Console.WriteLine($"{rt} {a[1]} seed {seed}: water sheets: {m.WaterBodies} bodies, {n} points asked at 1 m (largest box {big}), {wetN} wet ({100.0 * wetN / Math.Max(1, n):F1} %), {w.Elapsed.TotalSeconds:F1} s on one thread, {w.Elapsed.TotalMilliseconds * 1000 / Math.Max(1, n):F2} us a point"); } } }
