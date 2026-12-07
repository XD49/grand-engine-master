using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // M1 v2 job C1-2 "Ore patches" (Lead - M1 v2 jobs): ore lies in Factorio patches. A patch is a field of 1 m tiles; each tile
    // holds an amount (ore_tile_amount) and is gone at 0. Plain data: one int array per patch, no object per tile, nothing ticks,
    // so a patch costs nothing while no one mines it. Four starting patches (iron, copper, coal, stone), seeded: the same seed gives
    // the same map. DEL-1: the old single ore spots and the ore_patches_on knob are gone.
    public sealed class OrePatch
    {
        public readonly OreType type;
        public readonly int x0, y0, w, h;   // the bounding box in tiles
        public readonly int[] amt;          // (y - y0) * w + (x - x0); 0 = no ore here
        public readonly int full;           // a full tile's amount (the look's three steps are thirds of it)
        public int version;                 // bumps when a tile's look step changes (OrePatchView rebuilds this patch's batch)
        public OrePatch(OreType type, int x0, int y0, int w, int h, int full)
        {
            this.type = type; this.x0 = x0; this.y0 = y0; this.w = w; this.h = h; this.full = Mathf.Max(1, full);
            amt = new int[w * h];
        }
        public bool Contains(Vector2Int t) => t.x >= x0 && t.y >= y0 && t.x < x0 + w && t.y < y0 + h;
        public int Index(Vector2Int t) => (t.y - y0) * w + (t.x - x0);
        public Vector2Int TileAt(int i) => new Vector2Int(x0 + i % w, y0 + i / w);
        public Vector2Int Centre => new Vector2Int(x0 + w / 2, y0 + h / 2);
        public int Tiles { get { int n = 0; for (int i = 0; i < amt.Length; i++) if (amt[i] > 0) n++; return n; } }
        public int Total { get { int n = 0; for (int i = 0; i < amt.Length; i++) n += amt[i]; return n; } }
        // the look: 0 gone, 1 low, 2 half, 3 full (thirds of a full tile)
        public int Step(int a) => a <= 0 ? 0 : a * 3 > full * 2 ? 3 : a * 3 > full ? 2 : 1;
    }

    // M1 v2 C1-2 review fix 1: the sim owns hand mining. The beat (hand_mine_per_s) fills per player in sim time and is spent
    // one ore at a time, so no client frame rate can mine faster; the reach is the tile you stand on or the one you face
    // (PF-3: reach_m, the one reach, from you to the tile's centre).
    public static class HandMine
    {
        public static float Rate => Mathf.Max(0.01f, Knobs.Get("hand_mine_per_s", 0.5f));
        public static float Reach => Tune.Reach; // PF-3: the one reach (reach_m)
        // how full this player's beat is (1 = one ore ready)
        public static float Credit(int player) { var p = Players.Get(player); return Mathf.Min(1f, p.mineCredit + Mathf.Max(0f, Sim.Time - p.mineAt) * Rate); }
        public static bool Ready(int player) => Credit(player) >= 1f - 1e-4f;
        public static void Spend(int player) { var p = Players.Get(player); p.mineCredit = Credit(player) - 1f; p.mineAt = Sim.Time; }
        public static bool InReach(Vector3 from, Vector2Int t) { var d = Grid.ToWorld(t) - from; d.y = 0; return d.magnitude <= Reach; }

        // ---- C1-5b: rhythm hand mining on the patches (the First-10 trial's rules, now in the sim). Holding E strikes plainly each
        // time the pick is ready (1 ore). A fresh tap within mine_sweet_s of ready is the sweet spot: twin mine_twin_odds (2 ore),
        // surge mine_surge_odds (mine_surge_n ore). A late tap is plain. An early tap is off-beat: ready slips mine_offbeat_s and
        // the next strike can't roll. hand_mine_rhythm 0 = plain mining only.
        public static bool Rhythm => Knobs.GetI("hand_mine_rhythm", 1) == 1;
        public static float ReadyAt(int player) { var p = Players.Get(player); return p.mineAt + (1f - p.mineCredit) / Rate; }
        public static System.Func<float> Roll = () => Random.value; // tests set it
        public static System.Action<int, string, int, Vector2Int> Struck; // the view: (player, kind, ore, tile) for sound, kick and the glint
        public static void OffBeat(int player)
        {
            var p = Players.Get(player);
            p.mineCredit = Credit(player) - Knobs.Get("mine_offbeat_s", 0.2f) * Rate; p.mineAt = Sim.Time; p.mineNoRoll = true;
            Telemetry.Log("mine_strike", "kind", "offbeat");
        }
        // a ready strike: how much ore it gives (call before Spend)
        public static int Strike(int player, bool tap, out string kind)
        {
            var p = Players.Get(player);
            kind = tap ? "tap" : "hold";
            if (!Rhythm) { kind = "plain"; return 1; }
            int got = 1;
            if (tap && !p.mineNoRoll && Sim.Time - ReadyAt(player) <= Knobs.Get("mine_sweet_s", 0.25f) + 1e-4f)
            {
                float r = Roll(), so = Knobs.Get("mine_surge_odds", 1f / 30f), to = Knobs.Get("mine_twin_odds", 1f / 6f);
                kind = "sweet";
                if (r < so) { got = Mathf.Max(1, Knobs.GetI("mine_surge_n", 5)); kind = "surge"; }
                else if (r < so + to) { got = 2; kind = "twin"; }
            }
            p.mineNoRoll = false;
            return got;
        }
    }

    public static class OrePatches
    {
        public static readonly List<OrePatch> All = new List<OrePatch>();
        public static readonly OreType[] Starting = { OreType.Iron, OreType.Copper, OreType.Coal, OreType.Stone };

        public static void Clear() => All.Clear();
        public static void Build(int seed) { All.Clear(); All.AddRange(Generate(seed)); Telemetry.Log("ore_patches", "seed", seed, "n", All.Count); }

        // the patch whose ore tile this is (amount > 0), and the tile's index in it
        public static OrePatch At(Vector2Int t, out int i)
        {
            for (int k = 0; k < All.Count; k++)
            {
                var p = All[k];
                if (!p.Contains(t)) continue;
                i = p.Index(t);
                if (p.amt[i] > 0) return p;
            }
            i = -1; return null;
        }
        public static int Amount(Vector2Int t) { var p = At(t, out int i); return p != null ? p.amt[i] : 0; }
        public static bool HasOre(Vector2Int t) => At(t, out _) != null;

        // take one ore from a tile (hand mining, a drill): lowers the tile; at 0 it is gone
        public static bool Mine(Vector2Int t, out OreType o)
        {
            var p = At(t, out int i);
            if (p == null) { o = default; return false; }
            o = p.type;
            Lower(p, i);
            return true;
        }
        public static void Lower(OrePatch p, int i)
        {
            int was = p.Step(p.amt[i]);
            p.amt[i]--;
            if (p.Step(p.amt[i]) != was) p.version++;
        }

        // ---------------- the seeded map ----------------
        // One patch per quarter round the Engine (so they spread), the quarter's angle and the distance drawn from the seed. Centres
        // ore_patch_min_m to ore_patch_max_m from the Engine's centre; a patch's box keeps ore_patch_engine_gap_m off the Engine's body
        // and ore_patch_gap_m off the other patches. The band starts at 30 m because the Engine's size forces it (review fix 3).
        // Fallback only: when no spot in the band is free, every ore_patch_push_tries misses step the band out by ore_patch_push_m
        // (logged as ore_patch_pushed), the simplest rule that always ends.
        public static List<OrePatch> Generate(int seed)
        {
            var rng = new System.Random(seed);
            int size = Mathf.Max(4, Knobs.GetI("ore_patch_size", 20)), amount = Mathf.Max(1, Knobs.GetI("ore_tile_amount", 300));
            float dMin = Knobs.Get("ore_patch_min_m", 30f), dMax = Mathf.Max(dMin, Knobs.Get("ore_patch_max_m", 55f));
            int pushTries = Mathf.Max(1, Knobs.GetI("ore_patch_push_tries", 100)); float pushM = Knobs.Get("ore_patch_push_m", 5f);
            float body = EngineCore.Half + Knobs.Get("ore_patch_engine_gap_m", 2f), gap = Knobs.Get("ore_patch_gap_m", 3f);
            // PF-4 item 10: the 73.5 m line rule is dropped (the forecourt wall is off); patches keep off the Engine's body and the pod
            var pod = new Vector2(Engineer.PodPos.x, Engineer.PodPos.z); float podGap = Knobs.Get("ore_patch_pod_gap_m", 4f);
            float ragged = Mathf.Clamp(Knobs.Get("ore_patch_ragged", 0.18f), 0f, 0.45f);
            float far = Knobs.Get("ore_patch_far_m", 100f); // PF-2: every patch tile at most this far (straight line) from the Engine centre
            var list = new List<OrePatch>();
            // PF-1 (director's first play): all four on side one, the side you start on (the pod is south, -90 deg), each in its own
            // slot of the ore_side_arc_deg arc (order shuffled by the seed), out past the old forecourt line (ore_patch_min_m)
            float side = Knobs.Get("ore_side_deg", -90f), arc = Mathf.Clamp(Knobs.Get("ore_side_arc_deg", 150f), 40f, 360f), jit = Knobs.Get("ore_side_jitter_deg", 8f);
            var slot = new int[Starting.Length]; for (int i = 0; i < slot.Length; i++) slot[i] = i;
            for (int i = slot.Length - 1; i > 0; i--) { int j = rng.Next(i + 1); (slot[i], slot[j]) = (slot[j], slot[i]); }
            for (int k = 0; k < Starting.Length; k++)
            {
                var c = Vector2Int.zero; int tries = 0;
                for (; tries < pushTries * 10; tries++)
                {
                    float a = (side - arc * 0.5f + arc * (slot[k] + 0.5f) / Starting.Length + ((float)rng.NextDouble() * 2f - 1f) * jit) * Mathf.Deg2Rad;
                    float d = Mathf.Min(Mathf.Lerp(dMin, dMax, (float)rng.NextDouble()) + tries / pushTries * pushM, Layout.MapHalf - size); // PF-1 review: inside the map
                    c = new Vector2Int(Mathf.RoundToInt(Mathf.Cos(a) * d), Mathf.RoundToInt(Mathf.Sin(a) * d)); // PF-4 item 10: the band is round (straight line, like ore_patch_far_m and the fog)
                    if (Free(c, size, body, gap, list, far, pod, podGap)) break;
                }
                if (tries >= pushTries) Telemetry.Log("ore_patch_pushed", "type", Starting[k].ToString(), "tries", tries);
                // PF-1 review: never accept a spot that failed Free. Widen to the whole arc and band out to the map edge.
                bool ok = Free(c, size, body, gap, list, far, pod, podGap);
                for (int w = 0; !ok && w < 4000; w++)
                {
                    float a = (side - arc * 0.5f + arc * (float)rng.NextDouble()) * Mathf.Deg2Rad;
                    float d = Mathf.Lerp(dMin, Mathf.Min(far, Layout.MapHalf - size), (float)rng.NextDouble());
                    c = new Vector2Int(Mathf.RoundToInt(Mathf.Cos(a) * d), Mathf.RoundToInt(Mathf.Sin(a) * d)); // PF-4 item 10: the band is round (straight line, like ore_patch_far_m and the fog)
                    ok = Free(c, size, body, gap, list, far, pod, podGap);
                }
                if (!ok) { Debug.LogError($"Ore patches: no free spot for {Starting[k]} (map too small for the band)"); continue; }
                list.Add(Shape(Starting[k], c, size, amount, ragged, rng));
            }
            return list;
        }

        static bool Free(Vector2Int c, int size, float body, float gap, List<OrePatch> others, float far, Vector2 pod, float podGap)
        {
            int x0 = c.x - size / 2, y0 = c.y - size / 2, x1 = x0 + size - 1, y1 = y0 + size - 1;
            // PF-2: the patch is round inside its box (Shape), so no tile lies further than the box centre + half the size
            float cx = x0 + (size - 1) * 0.5f, cy = y0 + (size - 1) * 0.5f;
            if (Mathf.Sqrt(cx * cx + cy * cy) + size * 0.5f > far) return false;
            bool inBody = x1 >= -body && x0 <= body && y1 >= -body && y0 <= body;
            if (inBody) return false;
            if (x1 >= pod.x - podGap && x0 <= pod.x + podGap && y1 >= pod.y - podGap && y0 <= pod.y + podGap) return false; // PF-4 item 10: never on the pod
            foreach (var p in others)
                if (x1 + gap >= p.x0 && x0 - gap <= p.x0 + p.w - 1 && y1 + gap >= p.y0 && y0 - gap <= p.y0 + p.h - 1) return false;
            return true;
        }

        // an uneven round edge: the radius wobbles with three seeded waves (ore_patch_ragged = how deep the bays go)
        static OrePatch Shape(OreType t, Vector2Int c, int size, int amount, float ragged, System.Random rng)
        {
            var p = new OrePatch(t, c.x - size / 2, c.y - size / 2, size, size, amount);
            float p0 = (float)rng.NextDouble() * 6.283f, p1 = (float)rng.NextDouble() * 6.283f, p2 = (float)rng.NextDouble() * 6.283f;
            float half = size * 0.5f, cx = p.x0 + (size - 1) * 0.5f, cy = p.y0 + (size - 1) * 0.5f;
            for (int i = 0; i < p.amt.Length; i++)
            {
                var tile = p.TileAt(i);
                float dx = (tile.x - cx) / half, dy = (tile.y - cy) / half, r = Mathf.Sqrt(dx * dx + dy * dy), th = Mathf.Atan2(dy, dx);
                float wave = 0.5f * Mathf.Sin(3f * th + p0) + 0.3f * Mathf.Sin(5f * th + p1) + 0.2f * Mathf.Sin(7f * th + p2); // -1..1
                float edge = 1f - ragged + ragged * wave;
                if (r <= edge) p.amt[i] = amount;
            }
            return p;
        }
    }

    // The patches' look: one instanced batch per patch and look step (three heights), rebuilt only when a tile changes step.
    public class OrePatchView : MonoBehaviour
    {
        Mesh mesh;
        readonly Dictionary<OrePatch, (int seen, List<Matrix4x4>[] steps)> cache = new Dictionary<OrePatch, (int, List<Matrix4x4>[])>();
        readonly Dictionary<OreType, Material> mats = new Dictionary<OreType, Material>();
        public static int LastDraws;

        public static OrePatchView Make(Transform parent) { var g = new GameObject("OrePatches"); g.transform.SetParent(parent, false); return g.AddComponent<OrePatchView>(); }

        Material MatFor(OreType t)
        {
            if (mats.TryGetValue(t, out var m)) return m;
            m = new Material(Prim.Lit) { enableInstancing = true, color = Ore.Color(t) };
            m.SetColor("_BaseColor", Ore.Color(t)); m.SetFloat("_Smoothness", 0.15f);
            mats[t] = m; return m;
        }

        // PF-5 item 3: belts draw above the patch tiles. A full tile is ore_tile_top_m high (half / low: 2/3, 1/3), always under the
        // belt track's top (BeltDraw.TrackTop) so a belt on ore never sinks in or z-fights.
        static readonly KnobF kTop = new KnobF("ore_tile_top_m", 0.05f);
        public static float TileTop => Mathf.Clamp(kTop.V, 0.006f, BeltDraw.TrackTop - 0.005f);
        public static float StepHeight(int s) => TileTop * s / 3f;
        float builtTop = -1f;
        void Rebuild(OrePatch p, List<Matrix4x4>[] steps)
        {
            for (int s = 0; s < 3; s++) steps[s].Clear();
            for (int i = 0; i < p.amt.Length; i++)
            {
                int s = p.Step(p.amt[i]); if (s == 0) continue;
                var t = p.TileAt(i); float hgt = StepHeight(s);
                steps[s - 1].Add(Matrix4x4.TRS(new Vector3(t.x, hgt * 0.5f, t.y), Quaternion.identity, new Vector3(0.94f, hgt, 0.94f)));
            }
        }

        // PF-6 review: per patch, the tall list is cached by the patch's version, the grid's version and the camera's 4 m cell
        readonly Dictionary<OrePatch, (int ver, int map, Vector2Int cell, List<Matrix4x4> l)> tallCache = new Dictionary<OrePatch, (int, int, Vector2Int, List<Matrix4x4>)>();
        static readonly KnobF kTall = new KnobF("ore_tall_m", 0.3f), kTallFrom = new KnobF("ore_tall_from_m", 14f);
        int DrawTall(OrePatch p, RenderParams rp, Vector3 cp, float near2)
        {
            // past the fog: the whole patch is skipped by its bounds
            float fx = Mathf.Max(0f, Mathf.Max(p.x0 - cp.x, cp.x - (p.x0 + p.w))), fz = Mathf.Max(0f, Mathf.Max(p.y0 - cp.z, cp.z - (p.y0 + p.h))), fog = IsoCamera.FogFar;
            if (fx * fx + fz * fz > fog * fog) return 0;
            var cell = new Vector2Int(Mathf.FloorToInt(cp.x / 4f), Mathf.FloorToInt(cp.z / 4f));
            if (!tallCache.TryGetValue(p, out var c) || c.ver != p.version || c.map != Grid.MapVersion || c.cell != cell)
            {
                var tall = c.l ?? new List<Matrix4x4>(); tall.Clear(); float h = Mathf.Max(TileTop, kTall.V);
                var cc = new Vector3(cell.x * 4f + 2f, 0f, cell.y * 4f + 2f); // the cell's centre, so the near ring does not jitter inside a cell
                for (int i = 0; i < p.amt.Length; i++)
                {
                    int s = p.Step(p.amt[i]); if (s == 0) continue;
                    var t = p.TileAt(i); float dx = t.x - cc.x, dz = t.y - cc.z;
                    if (dx * dx + dz * dz < near2 || Grid.At(t) != null) continue;
                    float hgt = h * s / 3f;
                    tall.Add(Matrix4x4.TRS(new Vector3(t.x, hgt * 0.5f, t.y), Quaternion.identity, new Vector3(0.94f, hgt, 0.94f)));
                }
                c = (p.version, Grid.MapVersion, cell, tall); tallCache[p] = c;
            }
            int d = 0;
            for (int k = 0; k < c.l.Count; k += 1023) { Graphics.RenderMeshInstanced(rp, mesh, 0, c.l, Mathf.Min(1023, c.l.Count - k), k); d++; }
            return d;
        }

        void LateUpdate()
        {
            if (!mesh) { var g = GameObject.CreatePrimitive(PrimitiveType.Cube); mesh = g.GetComponent<MeshFilter>().sharedMesh; Prim.Kill(g); }
            int draws = 0;
            // PF-6 item 12: a tile is only ore_tile_top_m (0.05 m) high so belts sit above it, and past ~30 m its sides are under a
            // pixel: only the tops read. In third person, tiles further than ore_tall_from_m from the camera with nothing built on
            // them draw ore_tall_m high (sides out to the fog); near you, where you build, they stay low.
            bool third = IsoCamera.Third; var cam = Camera.main; var cp = cam ? cam.transform.position : Vector3.zero;
            float nearM = kTallFrom.V, near2 = nearM * nearM;
            if (builtTop != TileTop) { builtTop = TileTop; cache.Clear(); tallCache.Clear(); } // the knob moved: every patch rebuilds once
            foreach (var p in OrePatches.All)
            {
                if (!cache.TryGetValue(p, out var c)) { c = (-1, new[] { new List<Matrix4x4>(), new List<Matrix4x4>(), new List<Matrix4x4>() }); }
                if (c.seen != p.version) { Rebuild(p, c.steps); c.seen = p.version; cache[p] = c; }
                var bb = new Bounds(new Vector3(p.x0 + p.w * 0.5f, 0.1f, p.y0 + p.h * 0.5f), new Vector3(p.w + 1f, 1f, p.h + 1f));
                var rp = new RenderParams(MatFor(p.type)) { shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off, receiveShadows = true, worldBounds = bb };
                for (int s = 0; s < 3; s++)
                {
                    var l = c.steps[s];
                    for (int k = 0; k < l.Count; k += 1023) { Graphics.RenderMeshInstanced(rp, mesh, 0, l, Mathf.Min(1023, l.Count - k), k); draws++; }
                }
                if (third) draws += DrawTall(p, rp, cp, near2);
            }
            LastDraws = draws;
        }
    }
}
