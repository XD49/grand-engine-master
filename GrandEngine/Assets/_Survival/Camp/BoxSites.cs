using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Terrain;
using UnityEngine;

namespace GE.Survival.Camp
{
    public struct BoxSite { public int Id; public string Kind, Biome; public Vector3 At; public bool Ledge; }

    // BOX-LOOT-1 (the director, 29 Dec: "every biome we have the range for the box to spawn"): where the world's boxes lie. box_biomes.csv gives each biome its boxes a
    // square km; the seed picks the number inside the range and the spots. Pure: the same seed, crash and tables give the same boxes; runs on a worker thread
    public static class BoxSites
    {
        const float Grid = 50f; // one place asked for in every 50 m square
        public static List<BoxSite> Pick(TerrainGen gen, int seed, Vector2 crash, IReadOnlyList<TableRow> biomes, IReadOnlyList<TableRow> kinds, List<string> note = null)
        {
            var got = new List<BoxSite>(); var v = gen.Valley; if (v == null) return got; var box = LandBiome.Box(v);
            var places = new Dictionary<string, List<(ulong key, Vector2 p)>>(); int nx = Mathf.FloorToInt(box.width / Grid), nz = Mathf.FloorToInt(box.height / Grid);
            for (int j = 0; j < nz; j++) for (int i = 0; i < nx; i++)
            {
                ulong h = LootBoxes.Mix((ulong)(uint)seed << 32 ^ (ulong)(j * nx + i) ^ 0xB0C5UL << 48); var p = new Vector2(box.xMin + (i + 0.1f + 0.8f * U(h, 0)) * Grid, box.yMin + (j + 0.1f + 0.8f * U(h, 24)) * Grid);
                string b = LandBiome.At(v, p.x, p.y); if (b.Length == 0 || v.WaterLevel(p.x, p.y) > v.Height(p.x, p.y) + 0.05f) continue;
                if (!places.TryGetValue(b, out var l)) places[b] = l = new List<(ulong, Vector2)>(); l.Add((LootBoxes.Mix(h), p));
            }
            foreach (var r in biomes)
            {
                if (!places.TryGetValue(r.Id, out var all)) continue; places.Remove(r.Id); TableRow kind = null; foreach (var k in kinds) if (k.Id == r.Text("box")) kind = k;
                if (kind == null) { note?.Add($"{r.Id}: its box {r.Text("box")} has no row in box_kinds.csv: none laid"); continue; }
                ulong s = LootBoxes.Mix((ulong)(uint)seed ^ 0xB10EUL << 40); foreach (char ch in r.Id) s = LootBoxes.Mix(s ^ ch); float R() { s = LootBoxes.Mix(s); return U(s, 24); }
                float km2 = all.Count * Grid * Grid * 1e-6f, rate = Mathf.Lerp(r.Number("least_km2"), r.Number("most_km2"), R()); int want = Mathf.FloorToInt(km2 * rate + R()), ledges = Mathf.FloorToInt(want * r.Number("ledge_share") + R()), n = 0, onLedge = 0;
                all.Sort((a, b) => a.key.CompareTo(b.key)); float slope = Mathf.Tan(r.Number("slope_deg") * Mathf.Deg2Rad), rise = kind.Number("cliff_m"), within = kind.Number("cliff_within_m"), apart = r.Number("apart_m"), clear = r.Number("crash_m");
                for (int pass = 0; pass < 2; pass++) foreach (var (_, p) in all)
                {
                    if (pass == 0 ? onLedge >= ledges : n >= want) break;
                    if ((p - crash).sqrMagnitude < clear * clear) continue; bool near = false; foreach (var o in got) if ((new Vector2(o.At.x, o.At.z) - p).sqrMagnitude < apart * apart) { near = true; break; } if (near) continue;
                    float h = v.Height(p.x, p.y), gx = (v.Height(p.x + 1.5f, p.y) - v.Height(p.x - 1.5f, p.y)) / 3f, gz = (v.Height(p.x, p.y + 1.5f) - v.Height(p.x, p.y - 1.5f)) / 3f; if (gx * gx + gz * gz > slope * slope) continue;
                    bool cliff = false; for (int a = 0; a < 16 && !cliff; a++) { float q = a * Mathf.PI / 8f; cliff = Mathf.Abs(v.Height(p.x + Mathf.Sin(q) * within, p.y + Mathf.Cos(q) * within) - h) >= rise; } if (cliff != (pass == 0)) continue;
                    if (v.WaterWithin(p.x, p.y, 10f) || !LandBiome.Reached(v, p.x, p.y)) continue;
                    got.Add(new BoxSite { Id = got.Count + 1, Kind = r.Text("box"), Biome = r.Id, At = new Vector3(p.x, h, p.y), Ledge = cliff }); n++; if (cliff) onLedge++;
                }
                note?.Add($"{r.Id}: {km2:0.00} km2 dry, {rate:0.00} a km2, {want} wanted, {n} laid, {onLedge} of them on a ledge or at a cliff's foot ({ledges} wanted there)");
            }
            foreach (var kv in places) if (kv.Key != "water") note?.Add($"{kv.Key}: {kv.Value.Count * Grid * Grid * 1e-6f:0.00} km2 dry, no row in box_biomes.csv: no box");
            return got;
        }
        static float U(ulong h, int from) => ((h >> from) & 0xFFFFFF) / 16777216f;
    }
}
