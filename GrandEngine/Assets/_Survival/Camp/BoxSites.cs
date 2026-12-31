using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Terrain;
using UnityEngine;

namespace GE.Survival.Camp
{
    public struct BoxSite { public int Id; public string Kind, Pool, Biome; public Vector3 At; public bool Ledge, Forced; }

    // BOX-LOOT-1 (the director, 29 Dec: "every biome we have the range for the box to spawn"): where the world's boxes lie. box_biomes.csv gives each biome its boxes a
    // square km; the seed picks the number inside the range and the spots. Pure: the same seed, crash and tables give the same boxes; runs on a worker thread
    public static class BoxSites
    {
        // BOX-RULES-1 (the director, 31 Dec: "Only things relate to the first wreck is the wreck it self. Everything other than that need to be placement rules on the world seed it self"), off: my-switches box.world_rules.
        // On: crash_m is not read: a box only keeps off the ground the wreck lies on and off the ground other placing rules hold (KeepOff); a biome's fewest go by the land; a box's number is its 50 m square of the land,
        // so it stays the same box whatever the sheets say later. Needs box.loot
        public static bool WorldRules;
        /// <summary>BOX-RULES-1: ground that other placing rules hold (PLACE-4's footprints). Each answer must be the seed's alone, the same at every start, and safe on any thread. Asked only with box.world_rules on</summary>
        public static readonly List<System.Func<Vector2, bool>> KeepOff = new List<System.Func<Vector2, bool>>();
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() => KeepOff.Clear(); // a rule hooks itself in again on every start (BeforeSceneLoad or later)
        /// <summary>BOX-RULES-1: a box laid by the land's rules has a number from here up (its square of the land); below it are the numbers of the rule before (1, 2, 3 in the order they were laid)</summary>
        public const int LandIdBase = 20000;
        const float Grid = 50f; // one place asked for in every 50 m square
        /// <summary>wreck: null lays as before (crash_m round the crash). Given (BOX-RULES-1): the ground no box may lie on, in place of crash_m</summary>
        public static List<BoxSite> Pick(TerrainGen gen, int seed, Vector2 crash, IReadOnlyList<TableRow> biomes, IReadOnlyList<TableRow> kinds, List<string> note = null, System.Func<Vector2, bool> wreck = null)
        {
            var got = new List<BoxSite>(); var v = gen.Valley; if (v == null) return got; var box = LandBiome.Box(v);
            var places = new Dictionary<string, List<(ulong key, Vector2 p, int cell)>>(); int Id(int cell) => wreck != null ? LandIdBase + cell : got.Count + 1; int nx = Mathf.FloorToInt(box.width / Grid), nz = Mathf.FloorToInt(box.height / Grid);
            for (int j = 0; j < nz; j++) for (int i = 0; i < nx; i++)
            {
                ulong h = LootBoxes.Mix((ulong)(uint)seed << 32 ^ (ulong)(j * nx + i) ^ 0xB0C5UL << 48); var p = new Vector2(box.xMin + (i + 0.1f + 0.8f * U(h, 0)) * Grid, box.yMin + (j + 0.1f + 0.8f * U(h, 24)) * Grid);
                string b = LandBiome.At(v, p.x, p.y); if (b.Length == 0 || v.WaterLevel(p.x, p.y) > v.Height(p.x, p.y) + 0.05f) continue;
                if (!places.TryGetValue(b, out var l)) places[b] = l = new List<(ulong, Vector2, int)>(); l.Add((LootBoxes.Mix(h), p, j * nx + i));
            }
            foreach (var r in biomes)
            {
                if (!places.TryGetValue(r.Id, out var all)) continue; places.Remove(r.Id); TableRow kind = null; foreach (var k in kinds) if (k.Id == r.Text("box")) kind = k;
                if (kind == null) { note?.Add($"{r.Id}: its box {r.Text("box")} has no row in box_kinds.csv: none laid"); continue; }
                ulong s = LootBoxes.Mix((ulong)(uint)seed ^ 0xB10EUL << 40); foreach (char ch in r.Id) s = LootBoxes.Mix(s ^ ch); float R() { s = LootBoxes.Mix(s); return U(s, 24); }
                float km2 = all.Count * Grid * Grid * 1e-6f, rate = Mathf.Lerp(r.Number("least_km2"), r.Number("most_km2"), R()); int want = Mathf.Max(r.Whole("least"), Mathf.FloorToInt(km2 * rate + R())), ledges = Mathf.FloorToInt(want * r.Number("ledge_share") + R()), n = 0, onLedge = 0;
                all.Sort((a, b) => a.key.CompareTo(b.key)); float slope = Mathf.Tan(r.Number("slope_deg") * Mathf.Deg2Rad), rise = kind.Number("cliff_m"), within = kind.Number("cliff_within_m"), tree = kind.Number("tree_m"), apart = r.Number("apart_m"), clear = r.Number("crash_m");
                bool Near(Vector2 p, float m) { foreach (var o in got) if ((new Vector2(o.At.x, o.At.z) - p).sqrMagnitude < m * m) return true; return false; }
                bool InTree(Vector2 p) => tree > 0f && AtTree(v.Forest, p, tree);
                bool Flat(Vector2 p, out float h) { h = v.Height(p.x, p.y); float gx = (v.Height(p.x + 1.5f, p.y) - v.Height(p.x - 1.5f, p.y)) / 3f, gz = (v.Height(p.x, p.y + 1.5f) - v.Height(p.x, p.y - 1.5f)) / 3f; return gx * gx + gz * gz <= slope * slope; }
                for (int pass = 0; pass < 2; pass++) foreach (var (_, p, cell) in all)
                {
                    if (pass == 0 ? onLedge >= ledges : n >= want) break;
                    if ((wreck != null ? wreck(p) : (p - crash).sqrMagnitude < clear * clear) || Near(p, apart) || !Flat(p, out float h)) continue;
                    bool cliff = false; for (int a = 0; a < 16 && !cliff; a++) { float q = a * Mathf.PI / 8f; cliff = Mathf.Abs(v.Height(p.x + Mathf.Sin(q) * within, p.y + Mathf.Cos(q) * within) - h) >= rise; } if (cliff != (pass == 0)) continue;
                    if (v.WaterWithin(p.x, p.y, 10f) || !LandBiome.Reached(v, p.x, p.y) || InTree(p)) continue;
                    got.Add(new BoxSite { Id = Id(cell), Kind = r.Text("box"), Pool = r.Text("pool"), Biome = r.Id, At = new Vector3(p.x, h, p.y), Ledge = cliff }); n++; if (cliff) onLedge++;
                }
                // the biome's fewest (Lead 29 Dec) goes before the two distances: on a small biome the crash can shut out every place, so then the place furthest from the crash that is flat, dry and reached
                for (; wreck != null && n < r.Whole("least"); n++)
                { // BOX-RULES-1: by the land alone: the place furthest from the other boxes (60 m at least), the seed's order settles a tie
                    float best = -1f; BoxSite b = default; foreach (var (_, p, cell) in all) { float d = 1e12f; foreach (var o in got) d = Mathf.Min(d, (new Vector2(o.At.x, o.At.z) - p).sqrMagnitude); if (d <= best || d < 3600f || wreck(p) || !Flat(p, out float h) || v.WaterWithin(p.x, p.y, 10f) || !LandBiome.Reached(v, p.x, p.y) || InTree(p)) continue; best = d; b = new BoxSite { Id = Id(cell), Kind = r.Text("box"), Pool = r.Text("pool"), Biome = r.Id, At = new Vector3(p.x, h, p.y), Forced = true }; }
                    if (best < 0f) { note?.Add($"{r.Id}: FEWER THAN ITS LEAST: {n} of {r.Whole("least")}, no flat dry place that can be reached"); break; } got.Add(b); note?.Add($"{r.Id}: for its least, one box laid where it is furthest from the others");
                }
                for (; wreck == null && n < r.Whole("least"); n++)
                {
                    float best = -1f; BoxSite b = default; foreach (var (_, p, _) in all) { float d = (p - crash).sqrMagnitude; if (d <= best || Near(p, 60f) || !Flat(p, out float h) || v.WaterWithin(p.x, p.y, 10f) || !LandBiome.Reached(v, p.x, p.y) || InTree(p)) continue; best = d; b = new BoxSite { Id = got.Count + 1, Kind = r.Text("box"), Pool = r.Text("pool"), Biome = r.Id, At = new Vector3(p.x, h, p.y), Forced = true }; }
                    if (best < 0f) { note?.Add($"{r.Id}: FEWER THAN ITS LEAST: {n} of {r.Whole("least")}, no flat dry place that can be reached"); break; } got.Add(b); note?.Add($"{r.Id}: for its least, one box laid {Mathf.Sqrt(best):0} m from the crash (the rule asks {clear:0} m, and {apart:0} m from another)");
                }
                note?.Add($"{r.Id}: {km2:0.00} km2 dry, {rate:0.00} a km2, {want} wanted, {n} laid, {onLedge} of them on a ledge or at a cliff's foot ({ledges} wanted there)");
            }
            foreach (var kv in places) if (kv.Key != "water") note?.Add($"{kv.Key}: {kv.Value.Count * Grid * Grid * 1e-6f:0.00} km2 dry, no row in box_biomes.csv: no box");
            return got;
        }
        /// <summary>BOX-RULES-1: a box an older save knows (he has been near it, or opened it) that the land's rules do not lay: it stays where it was, with its number, as its biome's row says. False: no row for that ground</summary>
        public static bool Kept(TerrainGen gen, int id, Vector2 at, IReadOnlyList<TableRow> biomes, out BoxSite site)
        {
            site = default; var v = gen.Valley; if (v == null) return false; string b = LandBiome.At(v, at.x, at.y);
            foreach (var r in biomes) if (r.Id == b) { site = new BoxSite { Id = id, Kind = r.Text("box"), Pool = r.Text("pool"), Biome = b, At = new Vector3(at.x, v.Height(at.x, at.y), at.y) }; return true; }
            return false;
        }
        // the forest's own trees, asked of its rule (nothing need stand yet); a lying trunk counts along its whole length
        const float LongestTrunk = 20f;
        public static bool AtTree(DeadForest f, Vector2 p, float m)
        {
            if (f == null || f.Share(p.x, p.y) <= 0f) return false;
            foreach (var t in f.Near(p.x, p.y, LongestTrunk + m))
            {
                var d = p - t.Pos; if (t.Kind == ForestTreeKind.Fallen) { float yaw = t.LeanYaw * Mathf.Deg2Rad; var way = new Vector2(Mathf.Sin(yaw), Mathf.Cos(yaw)); d -= way * Mathf.Clamp(Vector2.Dot(d, way), 0f, t.HeightM); }
                if (d.sqrMagnitude < m * m) return true;
            }
            return false;
        }
        static float U(ulong h, int from) => ((h >> from) & 0xFFFFFF) / 16777216f;
    }
}
