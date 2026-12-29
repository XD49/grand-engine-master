// LAND-12K-HARD-2: NOT the layout rule (that needs the Hauler models). A stand-in of my own, set so that all 12 of Coder 3's wake places pass it:
// a place passes when, within 20 m of it, at most 10 % of the bare land is over 25 deg and the height range is at most 9 m, and no water lies within 30 m.
// Counted on a 10 m grid over the ring 70 to 200 m from the start centre of the 12 km land.
using System; using GE.Survival.Terrain; using UnityEngine;
static class PX { static TerrainGen g; static float B(float x, float z) => g.BareHeight(x, z);
  static float Slope(float x, float z) { float gx = (B(x + 2, z) - B(x - 2, z)) / 4f, gz = (B(x, z + 2) - B(x, z - 2)) / 4f; return (float)(Math.Atan(Math.Sqrt(gx * gx + gz * gz)) * 180.0 / Math.PI); }
  static void Main(string[] a) { for (int k = 1; k < a.Length; k++) { var v = P.Shape(a[0]); int seed = int.Parse(a[k]); v.land12k = true; var m = new ValleyMap(seed, v); g = new TerrainGen(seed, new TerrainShape { valley = v }, m) { Scale = 1f, KeepFloorM = 0f };
      int n = 0, pass = 0, wetN = 0, steepN = 0, roughN = 0; var secs = new bool[12]; float nearest = 1e9f;
      for (float cz = -200f; cz <= 200f; cz += 10f) for (float cx = -200f; cx <= 200f; cx += 10f) { float d = (float)Math.Sqrt(cx * cx + cz * cz); if (d < 70f || d > 200f) continue; n++;
        bool wet = false; for (float z = -30f; z <= 30f && !wet; z += 3f) for (float x = -30f; x <= 30f; x += 3f) { if (x * x + z * z > 900f) continue; if (g.WaterLevel(cx + x, cz + z) > B(cx + x, cz + z) + 0.05f) { wet = true; break; } }
        int pts = 0, over = 0; float lo = 1e9f, hi = -1e9f; for (float z = -20f; z <= 20f; z += 2f) for (float x = -20f; x <= 20f; x += 2f) { if (x * x + z * z > 400f) continue; pts++; if (Slope(cx + x, cz + z) > 25f) over++; float h = B(cx + x, cz + z); lo = Math.Min(lo, h); hi = Math.Max(hi, h); }
        bool steep = over > 0.10f * pts, rough = hi - lo > 9f; if (wet) wetN++; if (steep) steepN++; if (rough) roughN++;
        if (!wet && !steep && !rough) { pass++; nearest = Math.Min(nearest, d); int sec = (int)(((Math.Atan2(cx, cz) * 180.0 / Math.PI) + 360.0) % 360.0 / 30.0); secs[sec] = true; } }
      int sc = 0; foreach (var b in secs) if (b) sc++;
      Console.WriteLine($"STANDIN 12km seed {seed,2}: {pass} of {n} places pass ({100f * pass / n:0} %), in {sc} of 12 directions, the nearest {(pass > 0 ? nearest.ToString("0") : "-")} m from the start centre; refused: water within 30 m {wetN}, too steep {steepN}, over 9 m of height {roughN}"); } } }
