// LAND-12K-HARD-2: my own recomputation of the numbers the crash check rests on, outside Unity (.NET), from the game's own land code.
// crash <LoopTerrainSettings.asset> <off|on> <coder3 raw text or -> <seeds...>
using System; using System.IO; using System.Globalization; using System.Text.RegularExpressions; using System.Collections.Generic; using GE.Survival.Terrain; using UnityEngine;
static class C {
  static TerrainGen g; static CultureInfo I = CultureInfo.InvariantCulture;
  static float B(float x, float z) => g.BareHeight(x, z);
  static bool Wet(float x, float z) => g.WaterLevel(x, z) > B(x, z) + 0.05f;
  static float Slope(float x, float z, float c = 2f) { float gx = (B(x + c, z) - B(x - c, z)) / (2f * c), gz = (B(x, z + c) - B(x, z - c)) / (2f * c); return (float)(Math.Atan(Math.Sqrt(gx * gx + gz * gz)) * 180.0 / Math.PI); }
  // a disc (or ring) round a point on a 2 m grid: water %, dry under 10, 10-25, over 25 %, height range, mean slope, steepest
  static string Disc(float cx, float cz, float r0, float r1, out float wetPc, out float range, out float lo, out float hi) {
    int n = 0, w = 0, a = 0, b = 0, c = 0; lo = 1e9f; hi = -1e9f; double ss = 0; float worst = 0;
    for (float z = -r1; z <= r1; z += 2f) for (float x = -r1; x <= r1; x += 2f) { float d = (float)Math.Sqrt(x * x + z * z); if (d > r1 || d < r0) continue; n++; float h = B(cx + x, cz + z); lo = Math.Min(lo, h); hi = Math.Max(hi, h);
      if (Wet(cx + x, cz + z)) { w++; continue; } float s = Slope(cx + x, cz + z); ss += s; worst = Math.Max(worst, s); if (s < 10f) a++; else if (s <= 25f) b++; else c++; }
    wetPc = 100f * w / n; range = hi - lo; int dry = Math.Max(1, n - w);
    return $"water {100f * w / n:0.0} %, dry under 10 deg {100f * a / n:0.0} %, 10-25 {100f * b / n:0.0} %, over 25 {100f * c / n:0.0} %, range {range:0.0} m, mean slope {ss / dry:0.0}, steepest {worst:0.0}"; }
  static float WaterDist(float cx, float cz, float max) { float best = max; for (float z = -max; z <= max; z += 1f) for (float x = -max; x <= max; x += 1f) { float d = (float)Math.Sqrt(x * x + z * z); if (d < best && Wet(cx + x, cz + z)) best = d; } return best; }
  static void Main(string[] a) {
    string mode = a[1]; string raw = a[2] == "-" ? "" : File.ReadAllText(a[2]); string tagW = mode == "on" ? "12KM-OFF" : "TODAY";
    for (int k = 3; k < a.Length; k++) {
      var v = P.Shape(a[0]); int seed = int.Parse(a[k]); v.land12k = mode == "on"; var m = new ValleyMap(seed, v); var ts = new TerrainShape { valley = v }; g = new TerrainGen(seed, ts, m) { Scale = mode == "on" ? 1f : 0.75f, KeepFloorM = 0f };
      string t = $"MINE {(mode == "on" ? "12km " : "today")} seed {seed,2}";
      // the start place in the world: (0,0) on the 12 km land, the old fixed site on today's
      float sx = 0f, sz = 0f; if (mode != "on") { sx = 8f; sz = -130f; }
      foreach (float r in new[] { 60f, 120f, 200f }) Console.WriteLine($"{t} SL {r,3:0} m round the start: {Disc(sx, sz, 0f, r, out _, out _, out _, out _)}");
      float h0 = B(sx, sz); string ring = Disc(sx, sz, 70f, 200f, out float rw, out float rr, out float rlo, out float rhi);
      Console.WriteLine($"{t} RING 70 to 200 m (where the crash may lie): {ring}; its land lies {rlo - h0:+0.0;-0.0} to {rhi - h0:+0.0;-0.0} m against the start centre; nearest water to the start centre {WaterDist(sx, sz, 250f):0} m");
      // the Watcher's peak by the rig's rule: highest ground 500 to 4000 m out, 64 m cells then 8 m
      { float best = -1e9f, px = 0, pz = 0; for (float z = -4000f; z <= 4000f; z += 64f) for (float x = -4000f; x <= 4000f; x += 64f) { float d = (float)Math.Sqrt(x * x + z * z); if (d > 4000f || d < 500f) continue; float h = g.Height(sx + x, sz + z); if (h > best) { best = h; px = sx + x; pz = sz + z; } }
        float bx = px, bz = pz; for (float dz = -64f; dz <= 64f; dz += 8f) for (float dx = -64f; dx <= 64f; dx += 8f) { float y = g.Height(px + dx, pz + dz); if (y > best) { best = y; bx = px + dx; bz = pz + dz; } }
        Console.WriteLine($"{t} PEAK {bx:0},{bz:0}, {best - h0:0} m over the start centre, {Math.Sqrt((bx - sx) * (bx - sx) + (bz - sz) * (bz - sz)):0} m off"); }
      var mm = Regex.Match(raw, $@"CWCMP {tagW} seed {seed:00} PLACE he wakes (\d+) m from the start centre, bearing (\d+);.*?the pieces span ([\d.]+) m of height; the circle lies ([+-][\d.]+) m");
      var m2 = Regex.Match(raw, $@"CWCMP {tagW} seed {seed:00} PLACED.*?under the wake place ([\d.]+),.*?water nearest the crash ([\d.]+) m.*?farthest (\d+);.*?peak (-?\d+),(-?\d+), (\d+) m up, (\d+) m off");
      if (mm.Success && m2.Success) {
        float d = float.Parse(mm.Groups[1].Value, I), bd = float.Parse(mm.Groups[2].Value, I), rad = bd * (float)Math.PI / 180f; float wx = sx + d * (float)Math.Sin(rad), wz = sz + d * (float)Math.Cos(rad);
        // their distance and bearing are whole numbers: the wake place is known to about 1.5 m, so I take the range over a 3 m patch
        float lo = 1e9f, hi = -1e9f, slo = 1e9f, shi = 0; for (float dz = -1.5f; dz <= 1.5f; dz += 0.5f) for (float dx = -1.5f; dx <= 1.5f; dx += 0.5f) { float h = B(wx + dx, wz + dz); lo = Math.Min(lo, h); hi = Math.Max(hi, h); float s = Slope(wx + dx, wz + dz); slo = Math.Min(slo, s); shi = Math.Max(shi, s); }
        float theirs = float.Parse(mm.Groups[4].Value, I); bool fit = theirs >= h0 - hi - 0.6f && theirs <= h0 - lo + 0.6f;
        Console.WriteLine($"{t} WAKE at {wx:0.0},{wz:0.0} ({d:0} m, bearing {bd:0}): the start centre lies {h0 - hi:+0.0;-0.0} to {h0 - lo:+0.0;-0.0} m against it, theirs {theirs:+0.0;-0.0} {(fit ? "FITS" : "DOES NOT FIT")}; bare slope there {slo:0.0} to {shi:0.0} deg, theirs {m2.Groups[1].Value}; water from the wake place {WaterDist(wx, wz, 150f):0} m, theirs from the crash's outline {m2.Groups[2].Value}; their peak {m2.Groups[4].Value},{m2.Groups[5].Value}, {m2.Groups[6].Value} m up, {m2.Groups[7].Value} m off");
        float far = float.Parse(m2.Groups[3].Value, I); string dd = Disc(wx, wz, 0f, 75f, out _, out float r75, out _, out _);
        Console.WriteLine($"{t} ROUND HIS PLACE 75 m (his fires reach 73 m): {dd}; their pieces span {mm.Groups[3].Value} m");
      }
    }
  } }
