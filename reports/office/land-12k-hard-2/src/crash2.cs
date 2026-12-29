// LAND-12K-HARD-2, second pass: the wind reading at the start (CrashLayout.WindTowardDeg, copied step for step) and the steepest bare land within 15 m of the stated wake place
using System; using System.IO; using System.Globalization; using System.Text.RegularExpressions; using GE.Survival.Terrain; using UnityEngine;
static class C2 {
  static TerrainGen g; static float B(float x, float z) => g.BareHeight(x, z);
  static float Slope(float x, float z, float c = 2f) { float gx = (B(x + c, z) - B(x - c, z)) / (2f * c), gz = (B(x, z + c) - B(x, z - c)) / (2f * c); return (float)(Math.Atan(Math.Sqrt(gx * gx + gz * gz)) * 180.0 / Math.PI); }
  static void Main(string[] a) {
    string mode = a[1]; string raw = a[2] == "-" ? "" : File.ReadAllText(a[2]); string tagW = mode == "on" ? "12KM-OFF" : "TODAY"; var I = CultureInfo.InvariantCulture;
    for (int k = 3; k < a.Length; k++) {
      var v = P.Shape(a[0]); int seed = int.Parse(a[k]); v.land12k = mode == "on"; var m = new ValleyMap(seed, v); g = new TerrainGen(seed, new TerrainShape { valley = v }, m) { Scale = mode == "on" ? 1f : 0.75f, KeepFloorM = 0f };
      float sx = mode == "on" ? 0f : 8f, sz = mode == "on" ? 0f : -130f; int nb = 36; var reach = new float[nb]; int full = 0;
      for (int b = 0; b < nb; b++) { float an = b * 2f * Mathf.PI / nb; float dx = Mathf.Sin(an), dz = Mathf.Cos(an), px = sx, pz = sz, r = 0f;
        for (float mm = 2f; mm <= 160f; mm += 2f) { float x = sx + dx * mm, z = sz + dz * mm; bool wet = g.WaterLevel(x, z) > B(x, z) + 0.05f; float dd = (float)Math.Sqrt((x - px) * (x - px) + (z - pz) * (z - pz)); bool steep = dd > 0.01f && Mathf.Atan2(Mathf.Abs(B(x, z) - B(px, pz)), dd) * Mathf.Rad2Deg > 25f; if (wet || steep) break; r = mm; px = x; pz = z; }
        reach[b] = r; if (r >= 160f) full++; }
      int best = 0; float bs = -1f, second = -1f; for (int b = 0; b < nb; b++) { float s = reach[b] * 2f + reach[(b + 1) % nb] + reach[(b + nb - 1) % nb]; if (s > bs) { second = bs; bs = s; best = b; } else if (s > second) second = s; }
      int ties = 0; for (int b = 0; b < nb; b++) { float s = reach[b] * 2f + reach[(b + 1) % nb] + reach[(b + nb - 1) % nb]; if (s == bs) ties++; }
      var mw = Regex.Match(raw, $@"CWCMP {tagW} seed {seed:00} PLACED.*?wind toward (\d+)"); string t = $"MINE {(mode == "on" ? "12km " : "today")} seed {seed,2}";
      Console.WriteLine($"{t} WIND toward {Mathf.Repeat(best * 360f / nb + 180f, 360f):0}{(mw.Success ? ", theirs " + mw.Groups[1].Value : "")}; {full} of 36 bearings run the whole 160 m dry and under 25 deg; {ties} bearings share the best mark{(ties > 1 ? " (the first of them wins: no reading)" : "")}");
      var mm2 = Regex.Match(raw, $@"CWCMP {tagW} seed {seed:00} PLACE he wakes (\d+) m from the start centre, bearing (\d+)"); var m2 = Regex.Match(raw, $@"CWCMP {tagW} seed {seed:00} PLACED.*?most ([\d.]+), under the wake place ([\d.]+)");
      if (mm2.Success && m2.Success) { float d = float.Parse(mm2.Groups[1].Value, I), rad = float.Parse(mm2.Groups[2].Value, I) * Mathf.PI / 180f, wx = sx + d * Mathf.Sin(rad), wz = sz + d * Mathf.Cos(rad);
        foreach (float R in new[] { 10f, 20f, 40f }) { float worst = 0, lo = 1e9f, hi = -1e9f; int n = 0, over = 0; for (float z = -R; z <= R; z += 1f) for (float x = -R; x <= R; x += 1f) { if (x * x + z * z > R * R) continue; float s = Slope(wx + x, wz + z); worst = Math.Max(worst, s); n++; if (s > 25f) over++; float h = B(wx + x, wz + z); lo = Math.Min(lo, h); hi = Math.Max(hi, h); }
          Console.WriteLine($"{t} WAKE LAND within {R:0} m of his stated place: steepest bare slope {worst:0.0} deg, over 25 deg {100f * over / n:0.0} %, height range {hi - lo:0.0} m (theirs: under the wake place {m2.Groups[2].Value}, under the pieces at most {m2.Groups[1].Value})"); } }
    }
  } }
