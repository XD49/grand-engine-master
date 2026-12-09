using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine.Explore
{
    // EXP-1: the 1 km exploration test world, made from a seed by rule (nothing placed by hand). Pure data, no scene: heights in
    // metres [z, x], one ridge from edge to edge with one or two passes, one frozen lake (dead flat), rolling ground, the giant
    // trees and the things to find. The bench turns it into a Unity Terrain. Same seed = same world. Every number is an explore_* knob.
    public class ExploreWorld
    {
        public static float K(string k) => Knobs.Get("explore_" + k, 0f);
        public const int Start = 0, Metal = 1, Warm = 2, Nest = 3, Moving = 4;
        public struct Tree { public Vector3 p; public float h, w; }
        public struct Spot { public int kind; public Vector3 p; }

        public int Seed, N;
        public float Size, Cell, Half, LakeR, LakeY;
        public float[,] H, H0; // now, and as made (the levelling tool keeps within explore_level_max_m of H0)
        public Vector2 Lake;
        public readonly List<float> PassX = new();
        public readonly List<Tree> Trees = new();
        public readonly List<Spot> Spots = new();
        // EXP-3: real relief. Smooth round bumps on top of the rolling ground: one big hill by the lake (HillTop, with View on its
        // lake side), a few smaller ones, and one bowl (Valley) deep enough to lose the horizon in. A bump's radius comes from its
        // height and explore_hill_deg, its steepest slope, so every one can be climbed. Their own dice: trees and spots stay put.
        public struct Bump { public Vector2 c; public float h, r; }
        public readonly List<Bump> Bumps = new();
        public Vector2 HillTop, View, Valley;
        float bankH, bankW, calm;
        public readonly List<Tree> Rocks = new(); // EXP-1b: dark rocks (h = size, w = yaw), more of them near the ridge
        float ox, oz, rz0, ramp, rlen, rph, roll, lf, rough, top, pdepth, phalf, shore; int oct;
        // EXP-4: far things to walk to, by their own dice: a tall mast with a light, a broken ring, a dark wreck. The first
        // explore_land_view_count stand where the big hill's top can see them (explore_land_view_min_m..max_m from it, on its side
        // of the ridge); the rest anywhere open. Solid = circles (x, z, radius) the walker cannot step into.
        public const int LMast = 0, LRing = 1, LWreck = 2;
        public struct Land { public int kind; public Vector3 p; public float yaw; public Vector3 light, seamAt, fireAt; public bool warm; public int seam; public float legM; } // EXP-5: its light, is it a real warm spot, its seam (0 none, 1 coal, 2 ore)
        // EXP-7: the hunter's lair by the far ore; a second, poor ore seam at the second light; the lake-ice crossing from warm light
        // IceA to warm light IceA + 2 (0-based in the chain of warm lights; -1 = this world has none)
        public Vector3 Lair, PoorAt; public bool HasPoor; public int IceA = -1; public float IceM, IceShare;
        public bool OnIce(Vector3 p) => new Vector2(p.x - Lake.x, p.z - Lake.y).magnitude < LakeR;
        // metres of the straight line a to b that lie on the lake ice
        public float Chord(Vector2 a, Vector2 b)
        {
            float len = (b - a).magnitude; int n = Mathf.Max(1, Mathf.CeilToInt(len)), inside = 0;
            for (int i = 0; i <= n; i++) if ((Vector2.Lerp(a, b, i / (float)n) - Lake).magnitude < LakeR) inside++;
            return len * inside / (n + 1f);
        }
        // the share of a full warmth meter the straight walk a to b costs at the run speed on flat ground (the ice is colder)
        // pools: metres of it that lie in warm pools at its two ends (a fed brazier behind you, the pilot ahead)
        public float WalkShare(Vector2 a, Vector2 b, float pools = 0f)
        {
            float ice = K("ice_on") > 0.5f ? Chord(a, b) : 0f, len = Mathf.Max(0f, (b - a).magnitude - pools);
            return (len - ice + ice * Mathf.Max(1f, K("ice_cold_mult"))) * Mathf.Max(0f, K("cold_mult")) / (Mathf.Max(0.1f, K("run_v")) * Mathf.Max(1f, Knobs.Get("ring1_warm_s", 90f)));
        }
        // EXP-7: ground matters. The speed share of a body moving along d here: uphill slower (explore_slope_up_mult at
        // explore_slope_full_deg and steeper), downhill a little faster (explore_slope_down_mult)
        public float SpeedOn(Vector3 p, Vector3 d)
        {
            if (K("slope_on") < 0.5f) return 1f; d.y = 0f; if (d.sqrMagnitude < 1e-8f) return 1f; d.Normalize();
            float deg = Mathf.Atan((Sample(p.x + d.x, p.z + d.z) - Sample(p.x - d.x, p.z - d.z)) * 0.5f) * Mathf.Rad2Deg, k = Mathf.Clamp01(Mathf.Abs(deg) / Mathf.Max(1f, K("slope_full_deg")));
            return Mathf.Lerp(1f, deg > 0f ? K("slope_up_mult") : K("slope_down_mult"), k);
        }
        public Vector3 Fire; public int RouteTier, RouteGo; // EXP-5: the start fire; how far the route dice had to give way (0 = the full rule)
        public readonly List<Land> Lands = new();
        public readonly List<Vector3> Solid = new();
        // EXP-4: the fog thins with the camera's height: x1 up to explore_fog_high_from_m, x explore_fog_high_mult from explore_fog_high_full_m, eased
        public static float FogMult(float camY)
        {
            float a = K("fog_high_from_m"), b = Mathf.Max(a + 0.1f, K("fog_high_full_m"));
            return Mathf.Lerp(1f, Mathf.Max(1f, K("fog_high_mult")), Mathf.SmoothStep(0f, 1f, (camY - a) / (b - a)));
        }
        // EXP-4: how much the far fog thins just now for the colossus, 0..1: a slow swell of explore_colossus_show_s every explore_colossus_every_s
        public static float Thin(float t)
        {
            float every = Mathf.Max(1f, K("colossus_every_s")), show = Mathf.Clamp(K("colossus_show_s"), 0.1f, every), u = Mathf.Repeat(t, every) / show;
            return u >= 1f ? 0f : Mathf.Pow(Mathf.Sin(Mathf.PI * u), 2f);
        }
        // the ground anywhere, also past the square's edge (the far ground ring and the colossus stand on it)
        public float Ground(float x, float z) => x >= 0f && z >= 0f && x <= Size && z <= Size ? Sample(x, z) : Height(x, z);

        public static ExploreWorld Make(int seed)
        {
            var w = new ExploreWorld
            {
                Seed = seed, N = Mathf.Max(65, (int)K("res")), Size = K("size_m"), Half = K("ridge_half_m"), LakeR = K("lake_r_m"),
                roll = K("roll_m"), lf = 1f / K("landform_m"), rough = K("rough"), oct = (int)K("octaves"), top = K("height_m"),
                pdepth = K("pass_depth"), phalf = K("pass_half_m"), shore = K("lake_shore_m"), ramp = K("ridge_wave_m"),
            };
            w.Cell = w.Size / (w.N - 1);
            var r = new System.Random(seed);
            float F() => (float)r.NextDouble();
            Vector2 In(float pad) => new Vector2(Mathf.Lerp(pad, w.Size - pad, F()), Mathf.Lerp(pad, w.Size - pad, F()));
            w.ox = F() * 1000f; w.oz = F() * 1000f;
            w.rz0 = w.Size * (0.38f + 0.24f * F()); w.rlen = w.Size * (0.7f + 0.6f * F()); w.rph = F() * 6.283f;
            int passes = Mathf.Min(1 + r.Next(2), (int)K("pass_max"));
            for (int i = 0; i < passes; i++) w.PassX.Add(w.Size * (passes == 1 ? 0.25f + 0.5f * F() : 0.15f + 0.25f * F() + 0.45f * i));
            float best = float.MaxValue, bestIn = float.MaxValue; var lakeIn = Vector2.zero; // the lake: the lowest of a few spots well clear of the ridge
            float le8 = K("ice_on") > 0.5f ? K("lake_edge_m") : 0f; // EXP-8: and, when there is one, the lowest that keeps clear of the world's edge (room for the ice crossing's lights)
            for (int i = 0; i < 64; i++)
            {
                var c = In(w.LakeR + w.shore + 10f);
                if (w.RidgeDist(c.x, c.y) < w.Half + w.LakeR + w.shore + 30f) continue;
                float h = w.Roll(c.x, c.y); if (h < best) { best = h; w.Lake = c; }
                if (h < bestIn && c.x >= le8 && c.y >= le8 && c.x <= w.Size - le8 && c.y <= w.Size - le8 && w.RidgeDist(c.x, c.y) >= w.Half + w.LakeR + w.shore + 90f) { bestIn = h; lakeIn = c; }
            }
            if (le8 > 0f && bestIn < float.MaxValue) w.Lake = lakeIn;
            if (best == float.MaxValue) w.Lake = Vector2.one * -1e5f; // no room: no lake (the tests would say so)
            w.LakeY = best == float.MaxValue ? 0f : best - K("lake_sink_m");
            w.MakeBumps(seed);
            w.H = new float[w.N, w.N];
            for (int z = 0; z < w.N; z++) for (int x = 0; x < w.N; x++) w.H[z, x] = w.Height(x * w.Cell, z * w.Cell);
            w.H0 = (float[,])w.H.Clone();

            var kinds = new List<int> { Start, Nest }; // the things to find, explore_find_gap_m apart
            for (int i = 0; i < (int)K("metal_count"); i++) kinds.Add(Metal);
            for (int i = 0; i < (int)K("warm_count"); i++) kinds.Add(Warm);
            float gap = K("find_gap_m"), edge = K("edge_m");
            foreach (int k in kinds)
                for (int t = 0; t < 4000; t++)
                {
                    var p = In(edge); if (!w.Open(p, 10f) || w.Near(p, gap, true)) continue;
                    w.Spots.Add(new Spot { kind = k, p = w.At(p) }); break;
                }
            // EXP-8: the start stands a walk from the lake (explore_start_lake_min_m..max_m), so every seed's route can reach the shore
            // by its second light and cross the ice. A start outside that band is moved by its own dice (the rest of the world stays).
            if (K("ice_on") > 0.5f && w.Lake.x > -1e4f && w.Spots.Count > 0 && w.Spots[0].kind == Start)
            {
                var s0 = w.Spots[0]; float lo = K("start_lake_min_m"), hi = K("start_lake_max_m"), dl = (new Vector2(s0.p.x, s0.p.z) - w.Lake).magnitude;
                // the crossing's ground from this start: a light can stand on the near shore in a straight walk, the far shore is open
                // and on the map, and there is room to one side for the light the crossing skips
                float le = K("land_edge_m"), rs = w.LakeR + K("lake_shore_m") + 40f;
                bool Land8(Vector2 q) => q.x >= le && q.y >= le && q.x <= w.Size - le && q.y <= w.Size - le && w.Open(q, 25f) && w.Slope(q.x, q.y) <= 0.25f;
                Vector2 Rot(Vector2 v, float deg) { float c = Mathf.Cos(deg * Mathf.Deg2Rad), s = Mathf.Sin(deg * Mathf.Deg2Rad); return new Vector2(v.x * c - v.y * s, v.x * s + v.y * c); }
                // how good the crossing's ground is from this start (0 = no crossing): lights on the near shore in a straight walk,
                // the far shore across the ice, and the skipped light a leg from both, for the legs the dice may deal
                float[] lg8 = { K("leg_m"), K("leg_long_m"), K("leg_short_m") };
                int IceScore(Vector2 s)
                {
                    var u = (w.Lake - s).normalized; int nearOk = 0, farOk = 0, bOk = 0;
                    for (int k = -2; k <= 2; k++) { var a = w.Lake - Rot(u, k * 12f) * rs; if (Land8(a) && w.Straight(s, a)) nearOk++; var c = w.Lake + Rot(u, k * 12f) * rs; if (Land8(c)) farOk++; }
                    Vector2 A = w.Lake - u * rs;
                    for (int sd = -1; sd <= 1; sd += 2) for (int ci = -1; ci <= 1; ci += 2) for (int i = 0; i < 3; i++) for (int j = 0; j < 3; j++)
                    {
                        if (i == j && i != 0) continue; var C = w.Lake + Rot(u, ci * 20f) * rs; float dAC = (C - A).magnitude, rb = lg8[i] * 0.97f, rc = lg8[j] * 0.97f;
                        if (rb + rc < dAC + K("ice_save_m") || Mathf.Abs(rb - rc) >= dAC) continue;
                        float x = (rb * rb - rc * rc + dAC * dAC) / (2f * dAC), y = Mathf.Sqrt(Mathf.Max(0f, rb * rb - x * x)); var ac = (C - A) / dAC; var B = A + ac * x + new Vector2(-ac.y, ac.x) * y * sd;
                        if (Land8(B) && w.Straight(A, B) && w.Straight(B, C) && w.Chord(A, B) < 4f && w.Chord(B, C) < 4f) bOk++;
                    }
                    return nearOk >= 2 && farOk >= 3 && bOk >= 2 ? nearOk * 2 + farOk + Mathf.Min(bOk, 10) : 0;
                }
                bool IceOk(Vector2 s) => IceScore(s) >= 14;
                if (hi > lo && (dl < lo || dl > hi || !IceOk(new Vector2(s0.p.x, s0.p.z))))
                {
                    var r8 = new System.Random(seed + 71); w.Spots.RemoveAt(0); bool moved = false; int best8 = 0, seen8 = 0; var bestP = Vector2.zero;
                    for (int t = 0; t < 4000 && seen8 < 400; t++) // the best ground of the first few hundred places that will do
                    {
                        float a = (float)r8.NextDouble() * 6.2832f, rd = Mathf.Lerp(lo, hi, (float)r8.NextDouble()); var p = w.Lake + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * rd;
                        if (p.x < edge || p.y < edge || p.x > w.Size - edge || p.y > w.Size - edge || !w.Open(p, 10f) || w.Near(p, gap, true)) continue;
                        seen8++; int sc = IceScore(p); if (sc > best8) { best8 = sc; bestP = p; }
                    }
                    if (best8 > 0) { s0.p = w.At(bestP); moved = true; }
                    w.StartNote = $"start moved (ground score {best8} of {seen8} places), lake at {w.Lake.x:0},{w.Lake.y:0}, ridge {w.RidgeDist(w.Lake.x, w.Lake.y):0} m from it, start {bestP.x:0},{bestP.y:0}";
                    for (int t = 0; t < 6000 && !moved; t++)
                    {
                        float a = (float)r8.NextDouble() * 6.2832f, rd = Mathf.Lerp(lo, hi, (float)r8.NextDouble()); var p = w.Lake + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * rd;
                        if (p.x < edge || p.y < edge || p.x > w.Size - edge || p.y > w.Size - edge || !w.Open(p, 10f) || w.Near(p, gap * (t < 3000 ? 1f : 0.5f), true)) continue;
                        s0.p = w.At(p); moved = true;
                    }
                    w.Spots.Insert(0, s0);
                }
            }
            var groves = new List<Vector2>(); // giant trees: a few groves plus some lone ones
            float gr = K("grove_r_m");
            for (int t = 0; t < 400 && groves.Count < (int)K("grove_count"); t++) { var p = In(edge + gr); if (w.Open(p, gr * 0.5f)) groves.Add(p); }
            int n = (int)K("tree_count"), inGroves = Mathf.RoundToInt(n * K("grove_share"));
            float tgap = K("tree_gap_m"), clear = K("spot_clear_m");
            for (int t = 0; t < 20000 && w.Trees.Count < n; t++)
            {
                Vector2 p;
                if (w.Trees.Count < inGroves && groves.Count > 0) { float a = F() * 6.283f, d = Mathf.Sqrt(F()) * gr; p = groves[r.Next(groves.Count)] + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * d; }
                else p = In(edge);
                if (p.x < edge || p.y < edge || p.x > w.Size - edge || p.y > w.Size - edge || !w.Open(p, 4f) || w.Near(p, clear, true) || w.Near(p, tgap, false)) continue;
                w.Trees.Add(new Tree { p = w.At(p), h = Mathf.Lerp(K("tree_h_min"), K("tree_h_max"), F()), w = Mathf.Lerp(K("trunk_min_m"), K("trunk_max_m"), F()) });
            }
            var rr = new System.Random(seed + 17); float R() => (float)rr.NextDouble(); // EXP-1b: its own dice, so trees and spots stay where they were
            for (int i = 0, rn = (int)K("rock_count"); i < rn; i++)
            {
                float x = Mathf.Lerp(edge, w.Size - edge, R()), z = Mathf.Lerp(edge, w.Size - edge, R()), nr = R(), sz = R() * R();
                if (nr < K("rock_ridge_share")) z = Mathf.Clamp(w.RidgeZ(x) + (nr / K("rock_ridge_share") * 2f - 1f) * w.Half * K("rock_ridge_spread"), edge, w.Size - edge);
                if ((new Vector2(x, z) - w.Lake).magnitude < w.LakeR + w.shore || w.Near(new Vector2(x, z), clear, true)) continue;
                w.Rocks.Add(new Tree { p = w.At(new Vector2(x, z)), h = Mathf.Lerp(K("rock_min_m"), K("rock_max_m"), sz), w = R() * 360f });
            }
            w.MakeLands(seed);
            return w;
        }

        // EXP-1b: the walker is glued to the height map (no falling, so no hop). One step from p by d (x, z): a step onto ground
        // steeper than maxDeg is refused unless it is less steep than where you stand (so you can always walk out), as is a step
        // deeper into a trunk or a big rock; then it tries x alone and z alone, so you slide along a wall instead of sticking.
        public float Slope(float x, float z)
        {
            float e = Cell * 0.5f;
            return new Vector2(Sample(x + e, z) - Sample(x - e, z), Sample(x, z + e) - Sample(x, z - e)).magnitude / (2f * e);
        }
        public Vector3 Walk(Vector3 p, Vector3 d, float maxDeg, float r)
        {
            float max = Mathf.Tan(maxDeg * Mathf.Deg2Rad), here = Slope(p.x, p.z);
            for (int k = 0; k < 3; k++)
            {
                float x = Mathf.Clamp(p.x + (k == 2 ? 0f : d.x), 1f, Size - 1f), z = Mathf.Clamp(p.z + (k == 1 ? 0f : d.z), 1f, Size - 1f), sl = Slope(x, z);
                if ((sl > max && sl >= here) || Blocked(p, x, z, r)) continue;
                return new Vector3(x, Sample(x, z), z);
            }
            return new Vector3(p.x, Sample(p.x, p.z), p.z);
        }
        bool Blocked(Vector3 p, float x, float z, float r)
        {
            return Hit(x, z, r, true, p);
        }

        // EXP-5: can you stand here: not too steep, and pad clear of every trunk, big rock and far thing
        public bool Free(float x, float z, float pad)
        {
            if (x < 1f || z < 1f || x > Size - 1f || z > Size - 1f || Slope(x, z) > Mathf.Tan(K("walk_slope_deg") * Mathf.Deg2Rad)) return false;
            return !Hit(x, z, pad, false, default);
        }
        // EXP-6: every trunk, big rock and far thing as a circle (x, z, radius), in a coarse grid, so a stand-in's thousands of
        // "is this ground free" checks do not each walk every tree. Rebuilt when the lists change.
        List<Vector3>[] cells; int cellN; float cellR, cellSig = float.NaN; const float CellM = 16f;
        bool Hit(float x, float z, float pad, bool away, Vector3 p)
        {
            float sig = Trees.Count * 7f + Rocks.Count * 13f + Solid.Count * 31f; foreach (var c in Solid) sig += c.x * 0.37f + c.y * 0.11f + c.z;
            if (cells == null || sig != cellSig)
            {
                cellSig = sig; cellN = Mathf.Max(1, Mathf.CeilToInt(Size / CellM)); cells = new List<Vector3>[cellN * cellN]; cellR = 0f; float rb = K("rock_block_m");
                void Put(float cx, float cz, float cr) { int i = Mathf.Clamp((int)(cz / CellM), 0, cellN - 1) * cellN + Mathf.Clamp((int)(cx / CellM), 0, cellN - 1); (cells[i] ??= new List<Vector3>()).Add(new Vector3(cx, cz, cr)); cellR = Mathf.Max(cellR, cr); }
                foreach (var t in Trees) Put(t.p.x, t.p.z, t.w * 0.5f);
                foreach (var t in Rocks) if (t.h >= rb) Put(t.p.x, t.p.z, t.h * 0.5f);
                foreach (var c in Solid) Put(c.x, c.y, c.z);
            }
            float reach = cellR + pad; int x0 = Mathf.Clamp((int)((x - reach) / CellM), 0, cellN - 1), x1 = Mathf.Clamp((int)((x + reach) / CellM), 0, cellN - 1), z0 = Mathf.Clamp((int)((z - reach) / CellM), 0, cellN - 1), z1 = Mathf.Clamp((int)((z + reach) / CellM), 0, cellN - 1);
            for (int j = z0; j <= z1; j++) for (int i = x0; i <= x1; i++)
            {
                var l = cells[j * cellN + i]; if (l == null) continue;
                foreach (var c in l)
                {
                    float d2 = (x - c.x) * (x - c.x) + (z - c.y) * (z - c.y), cr = c.z + pad; if (d2 >= cr * cr) continue;
                    if (!away || d2 < (p.x - c.x) * (p.x - c.x) + (p.z - c.y) * (p.z - c.y)) return true; // (walking: you may always step away from a thing you are inside)
                }
            }
            return false;
        }

        // EXP-5: the walk out is a game. The far things stand as a chain from the start fire, each one explore_leg_m from the one
        // before it along a straight walkable line and further out: a mast, then the wreck (a coal seam), then the ring (an ore seam).
        // Each one's light is a warm spot. The last far thing is a second mast whose light lies: it hangs off the start or a chain
        // link (the dice pick), one leg away, and is cold.
        public string RouteDiag = "", StartNote = "start as the old dice put it"; int dA, dB, dP, dE, dO, dG, dC, dS, dF; // why a go of the route dice failed (for the numbers tool)
        void MakeRoute(int seed)
        {
            int n = (int)K("land_count"); if (n <= 0) return;
            System.Random d = null; float F() => (float)d.NextDouble(); int maxTier = 1;
            float leg = K("leg_m"), jit = Mathf.Clamp01(K("leg_jitter")), gap = K("land_gap_m"), edge = K("land_edge_m"), clear = K("spot_clear_m") * 2f;
            var s0 = new Vector2(Fire.x, Fire.z); var eye0 = At(s0) + Vector3.up * 1.7f;
            int chain = n >= 3 ? n - 1 : n; var nodes = new List<Vector2>();
            // the dice try hard for the full rule (a full leg, well further out, its light in plain sight from the light before it),
            // then give way a step at a time (tier 1: only a little further out; tier 2: a shorter leg, and the light may hide) so a
            // rough seed still gets its route. RouteTier says how far it had to give.
            // EXP-6: len = this link's own leg (the legs differ). lie = the light that lies: it hangs off a link you are already out at,
            // well to the side of both the way on and the way back, further from the fire than the first light and not findable from the fire.
            bool Place(Vector2 from, float outFrom, int kind, bool warm, int seam, float len, bool lie = false, Vector2 prev = default, Vector2 next = default, System.Func<Vector2, bool> extra = null, System.Func<Vector2> pick = null)
            {
                var eye = At(from) + Vector3.up * 1.7f; float side = Mathf.Cos(K("liar_side_deg") * Mathf.Deg2Rad);
                for (int t = 0; t < 3000 * (maxTier + 1); t++)
                {
                    int tier = t / 3000; float j = tier >= 2 ? Mathf.Max(jit, 0.3f) : jit, outMin = outFrom < 0f ? 0f : tier == 3 ? len * 0.6f : outFrom + len * (tier == 0 ? K("leg_out") : 0.1f);
                    float a = F() * 6.2832f, r = len * Mathf.Lerp(1f - j, 1f, F()), yaw = F() * 360f; var dir = new Vector2(Mathf.Cos(a), Mathf.Sin(a)); var p = from + dir * r;
                    if (pick != null) { p = pick(); r = (p - from).magnitude; dir = (p - from) / Mathf.Max(0.01f, r); } // (the ice crossing lays its lights out itself)
                    if (pick != null && p.x < 0f) { dP++; continue; }
                    if (p.x < edge || p.y < edge || p.x > Size - edge || p.y > Size - edge || !Open(p, 25f)) { dE++; continue; }
                    if ((p - s0).magnitude < outMin) { dO++; continue; }
                    dA++; if (extra != null && !extra(p)) continue; dB++;
                    if (Near(p, clear, true) || Near(p, 14f, false) || Slope(p.x, p.y) > 0.25f || !Straight(from, p)) { dG++; continue; }
                    bool close = false; foreach (var l in Lands) close |= (new Vector2(l.p.x, l.p.z) - p).magnitude < Mathf.Min(gap, r * 0.9f); // (the light that lies hangs nearer its link than the gap)
                    if (close) { dC++; continue; }
                    var lightAt = At(p) + Vector3.up * LightUp(kind);
                    if (tier < 2 && LightSeen(eye, lightAt) < K("glow_seen")) { dS++; continue; }
                    if (lie)
                    {
                        if (Vector2.Dot(dir, (next - from).normalized) > side || Vector2.Dot(dir, (prev - from).normalized) > side) continue;
                        if ((p - s0).magnitude < (nodes[1] - s0).magnitude + 20f || LightSeen(eye0, lightAt) >= K("glow_seen")) continue;
                    }
                    RouteTier = Mathf.Max(RouteTier, tier);
                    var ax = new Vector2(Mathf.Sin(yaw * Mathf.Deg2Rad), Mathf.Cos(yaw * Mathf.Deg2Rad)); var q3 = At(p); // ax: the thing's long axis on the ground
                    var sm = p + new Vector2(ax.y, -ax.x) * K("seam_off_m"); if (!Free(sm.x, sm.y, 3f)) { dF++; continue; } // the brazier and the seam lie on open ground beside it
                    Lands.Add(new Land { kind = kind, p = q3, yaw = yaw, warm = warm, seam = seam, light = lightAt, seamAt = At(sm), fireAt = At(Vector2.Lerp(p, sm, 0.75f)), legM = r });
                    AddSolid(kind, p, ax); nodes.Add(p); return true;
                }
                return false;
            }
            // a cornered chain (no room for the next link) throws the lot away and rolls again with fresh dice; after 8 goes it takes
            // what the loosest rule gives (tier 3: the next link need not be further out)
            int solid0 = Solid.Count; var lens = new float[chain];
            // EXP-7: with the ice on, the first explore_ice_goes goes insist on a crossing; then the route is made as before, without one
            int iceGoes = K("ice_on") > 0.5f && chain >= 4 ? (int)K("ice_goes") : 0;
            for (int g = 0; g < iceGoes + 16; g++)
            {
                int go = g < iceGoes ? 1000 + g : g - iceGoes;
                d = new System.Random(seed + 43 + go * 101); maxTier = go >= 1000 ? (go - 1000 < iceGoes / 2 ? 1 : 2) : go < 10 ? 1 : 3; RouteTier = 0; RouteGo = go; // (the later ice goes may let a light hide, tier 2)
                Lands.Clear(); Solid.RemoveRange(solid0, Solid.Count - solid0); nodes.Clear(); nodes.Add(s0); bool ok = true;
                // EXP-6: the legs differ by the dice: one long (never the first: it needs a fed brazier behind you), one short, the rest
                // explore_leg_m; and the coal seam is at any link but the last
                for (int i = 0; i < chain; i++) lens[i] = leg;
                if (K("leg_uneven") > 0.5f && chain >= 3) { int lg = 1 + d.Next(chain - 1), sh; do sh = d.Next(chain); while (sh == lg); lens[lg] = K("leg_long_m"); lens[sh] = K("leg_short_m"); }
                int coalAt = chain < 2 ? -1 : K("leg_uneven") > 0.5f ? d.Next(chain - 1) : (chain - 1) / 2;
                // EXP-7: one shortcut across the lake ice that skips a light. The dice bring light A to the lake shore, take light B
                // round the shore and put light C across the ice from A: A to C straight is shorter than A-B-C, colder, and has no
                // brazier on it. No ordinary leg crosses the ice. The first 10 goes insist on it, then the route goes without.
                bool ice = go >= 1000; float rin = LakeR + shore + 25f, rout = rin + K("ice_shore_m");
                float LakeD(Vector2 p) => (p - Lake).magnitude; int ia = -1; Vector2 A = default, cPlan = default; IceA = -1; IceM = IceShare = 0f; // ia: A is this light (1-based)
                float pools = K("brazier_fed_m") + K("spot_warm_m"), hMax = Mathf.Sqrt(Mathf.Max(1f, LakeR * LakeR - K("ice_min_m") * K("ice_min_m") * 0.25f)) - 1f;
                for (int i = 0; ok && i < chain; i++)
                {
                    bool last = i == chain - 1; int kind = last ? LRing : i % 2 == 0 ? LMast : LWreck, seam = last ? 2 : i == coalAt ? 1 : 0, li = i + 1;
                    var from = nodes[nodes.Count - 1]; System.Func<Vector2, bool> extra = null; System.Func<Vector2> pick = null; float len = lens[i];
                    if (K("ice_on") > 0.5f) extra = p => Chord(from, p) < 4f;
                    if (ice && ia < 0)
                    {
                        // A is the first light that can stand in the band by the shore; a light before it must leave A within one leg
                        if (li > chain - 2) { ok = false; RouteDiag += $" go{go}: the lake is too far for the lights left;"; break; }
                        if (Mathf.Abs(LakeD(from) - len * (1f - jit * 0.5f)) <= rout - 3f) { ia = li; extra = p => Chord(from, p) < 4f && LakeD(p) >= rin && LakeD(p) <= rout; }
                        else { float nx = lens[i + 1]; extra = p => Chord(from, p) < 4f && Mathf.Abs(LakeD(p) - nx * (1f - jit * 0.5f)) <= rout - 10f; }
                    }
                    else if (ice && li == ia + 1)
                    {
                        // B and C together: C across the ice from A (the line passes the lake centre at h, so the ice chord is long enough
                        // and the walk short enough), B a leg from each, on the side of that line away from the lake
                        A = from; float lb = len, lc = lens[i + 1];
                        pick = () =>
                        {
                            var toL = Lake - A; float D = toL.magnitude, h = Mathf.Lerp(hMax * 0.6f, hMax, F()) * (F() < 0.5f ? 1f : -1f), th = Mathf.Asin(Mathf.Clamp(h / D, -1f, 1f));
                            var ac = new Vector2(toL.x * Mathf.Cos(th) - toL.y * Mathf.Sin(th), toL.x * Mathf.Sin(th) + toL.y * Mathf.Cos(th)) / D; float rt = Mathf.Lerp(rin + 1f, rin + 30f, F());
                            float dAC = Mathf.Sqrt(Mathf.Max(0f, D * D - h * h)) + Mathf.Sqrt(Mathf.Max(0f, rt * rt - h * h)), rb = lb * Mathf.Lerp(1f - jit, 1f, F()), rc = lc * Mathf.Lerp(1f - jit, 1f, F());
                            if (rb + rc < dAC + K("ice_save_m") || Mathf.Abs(rb - rc) >= dAC) return new Vector2(-1f, -1f);
                            float x = (rb * rb - rc * rc + dAC * dAC) / (2f * dAC), y = Mathf.Sqrt(Mathf.Max(0f, rb * rb - x * x)); var perp = new Vector2(-ac.y, ac.x);
                            cPlan = A + ac * dAC; return A + ac * x + perp * y * (Vector2.Dot(toL, perp) > 0f ? -1f : 1f);
                        };
                    }
                    else if (ice && li == ia + 2)
                    {
                        var c0 = cPlan; pick = () => { float a = F() * 6.2832f, r = 14f * Mathf.Sqrt(F()); return c0 + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r; };
                        extra = p => Chord(from, p) < 4f && (p - from).magnitude <= len + 8f && Chord(A, p) >= K("ice_min_m") && WalkShare(A, p, pools) <= K("ice_max_share") && (p - A).magnitude <= (from - A).magnitude + (p - from).magnitude - K("ice_save_m");
                    }
                    if (ice && i == 0) coalAt = ia == 1 ? 0 : d.Next(2); // the coal is never at the light the crossing skips
                    seam = last ? 2 : i == coalAt ? 1 : 0;
                    dA = dB = dP = dE = dO = dG = dC = dS = dF = 0; ok = Place(from, ice && ia > 0 && li == ia + 1 ? -1f : ice && ia > 0 && li == ia + 2 ? (A - s0).magnitude : (from - s0).magnitude, kind, true, seam, len, false, default, default, extra, pick);
                    if (!ok) RouteDiag += $" go{go}: A {ia}, light {li} (leg {len:0}) failed, {dA} in bounds, {dB} passed the ice rule; why p{dP} e{dE} o{dO} g{dG} c{dC} s{dS} f{dF} |";
                }
                if (ok && ice) { IceA = ia - 1; IceM = (nodes[ia + 2] - nodes[ia]).magnitude; IceShare = WalkShare(nodes[ia], nodes[ia + 2], pools); }
                if (ok && n >= 3) // the light that lies: off a link you have walked out to (never the fire, never the last)
                {
                    maxTier = 3; ok = false; int f0 = chain > 1 ? 1 + d.Next(chain - 1) : 0;
                    for (int k = 0; !ok && k < Mathf.Max(1, chain - 1); k++)
                    {
                        int fi = chain > 1 ? 1 + (f0 - 1 + k) % (chain - 1) : 0;
                        ok = Place(nodes[fi], -1f, LMast, false, 0, leg * Mathf.Clamp(K("liar_leg"), 0.2f, 1f), chain > 1, nodes[Mathf.Max(0, fi - 1)], nodes[Mathf.Min(chain, fi + 1)]);
                    }
                }
                if (ok) { Extras(nodes, chain); return; }
            }
        }
        // EXP-7: the near poor ore seam beside the second light, and the hunter's lair beyond the far ore
        void Extras(List<Vector2> nodes, int chain)
        {
            HasPoor = false; Lair = Fire;
            if (chain >= 3 && K("poor_lumps") > 0f)
            {
                var l = Lands[1]; var p = new Vector2(l.p.x, l.p.z); var to = (new Vector2(l.seamAt.x, l.seamAt.z) - p).normalized;
                foreach (float a in new[] { 90f, 270f, 180f, 135f, 225f, 60f, 300f })
                {
                    float c = Mathf.Cos(a * Mathf.Deg2Rad), s = Mathf.Sin(a * Mathf.Deg2Rad); var q = p + new Vector2(to.x * c - to.y * s, to.x * s + to.y * c) * K("seam_off_m");
                    if (!Free(q.x, q.y, 2.5f) || (q - new Vector2(l.fireAt.x, l.fireAt.z)).magnitude < 4f) continue; PoorAt = At(q); HasPoor = true; break;
                }
            }
            if (chain >= 1)
            {
                var l = Lands[chain - 1]; var o = new Vector2(l.seamAt.x, l.seamAt.z); var away = (new Vector2(l.p.x, l.p.z) - nodes[chain - 1]).normalized; Lair = l.seamAt;
                foreach (float a in new[] { 0f, 30f, -30f, 60f, -60f, 90f, -90f, 130f, -130f, 180f })
                {
                    float c = Mathf.Cos(a * Mathf.Deg2Rad), s = Mathf.Sin(a * Mathf.Deg2Rad); var q = o + new Vector2(away.x * c - away.y * s, away.x * s + away.y * c) * K("hunter_lair_m");
                    if (q.x < 5f || q.y < 5f || q.x > Size - 5f || q.y > Size - 5f || !Free(q.x, q.y, 2f)) continue; Lair = At(q); break;
                }
            }
        }

        static float LightUp(int kind) => kind == LMast ? K("lmast_h_m") + 0.5f : kind == LRing ? K("ring_light_up_m") : K("wreck_light_up_m");
        void AddSolid(int kind, Vector2 p, Vector2 ax)
        {
            if (kind == LMast) Solid.Add(new Vector3(p.x, p.y, K("lmast_w_m") * 0.6f));
            if (kind == LRing) foreach (float sg in new[] { -1f, 1f }) { var q = p + ax * sg * K("ring_r_m") * 0.92f; Solid.Add(new Vector3(q.x, q.y, K("ring_tube_m"))); }
            if (kind == LWreck) foreach (float sg in new[] { -0.3f, 0f, 0.3f }) { var q = p + ax * sg * K("wreck_len_m"); Solid.Add(new Vector3(q.x, q.y, K("wreck_len_m") * 0.14f)); }
        }
        // a straight line you can walk: inside the world, and no step of it near the walk limit
        public bool Straight(Vector2 a, Vector2 b)
        {
            float max = Mathf.Tan(K("walk_slope_deg") * Mathf.Deg2Rad) * 0.85f; int n = Mathf.Max(2, Mathf.CeilToInt((b - a).magnitude / 2f));
            for (int i = 0; i <= n; i++) { var q = Vector2.Lerp(a, b, i / (float)n); if (q.x < 2f || q.y < 2f || q.x > Size - 2f || q.y > Size - 2f || Slope(q.x, q.y) > max) return false; }
            return true;
        }
        // EXP-5: how bright a light looks from an eye, 0..1: nothing if ground or a giant tree stands in the line, else what the bench's fog
        // leaves of it (ExploreGlow: its fog end = the ground fog's end at the eye's height x explore_glow_reach)
        public float LightSeen(Vector3 eye, Vector3 light)
        {
            float d = (light - eye).magnitude, s = K("fog_start_m"), end = Mathf.Max(s + 1f, K("fog_end_m")) * FogMult(eye.y) * K("glow_reach");
            float k = Mathf.Pow(Mathf.Clamp01((d - s) / Mathf.Max(1f, end - s)), Mathf.Max(0.1f, K("fog_curve"))); if (k >= 1f) return 0f;
            int n = Mathf.Max(8, Mathf.CeilToInt(d / 3f));
            for (int i = 1; i < n; i++) { var q = Vector3.Lerp(eye, light, i / (float)n); if (Ground(q.x, q.z) > q.y) return 0f; }
            float cs = K("crown_share"), cr = K("crown_r_share"); Vector2 a = new Vector2(eye.x, eye.z), ab = new Vector2(light.x - eye.x, light.z - eye.z);
            foreach (var t in Trees)
            {
                var c = new Vector2(t.p.x, t.p.z); float u = Mathf.Clamp01(Vector2.Dot(c - a, ab) / Mathf.Max(1e-3f, ab.sqrMagnitude)), hd = (a + ab * u - c).magnitude, y = Mathf.Lerp(eye.y, light.y, u) - t.p.y;
                if (y < 0f || y > t.h) continue;
                float baseY = t.h * (1f - cs), rad = y < baseY ? t.w * 0.5f : Mathf.Max(t.w * 0.5f, cr * t.h * (1f - (y - baseY) / (cs * t.h)));
                if (hd < rad) return 0f;
            }
            return 1f - k;
        }

        void MakeLands(int seed)
        {
            var st = Spots.Find(s => s.kind == Start).p; Fire = At(new Vector2(st.x + 3f, st.z + 2f));
            if (K("route_on") > 0.5f) { MakeRoute(seed); return; }
            int n = (int)K("land_count"), inView = (int)K("land_view_count"); if (n <= 0) return;
            var d = new System.Random(seed + 43); float F() => (float)d.NextDouble();
            float gap = K("land_gap_m"), edge = K("land_edge_m"), v0 = K("land_view_min_m"), v1 = K("land_view_max_m"), clear = K("spot_clear_m") * 2f;
            bool hill = Bumps.Count > 0 && Bumps[0].h > 0f; float side = Mathf.Sign(HillTop.y - RidgeZ(HillTop.x));
            for (int i = 0; i < n; i++)
                for (int t = 0; t < 4000; t++)
                {
                    bool near = hill && i < inView; Vector2 p;
                    if (near) { float a = F() * 6.2832f, r = Mathf.Lerp(v0, v1, F()); p = HillTop + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r; }
                    else p = new Vector2(Mathf.Lerp(edge, Size - edge, F()), Mathf.Lerp(edge, Size - edge, F()));
                    float yaw = F() * 360f;
                    if (p.x < edge || p.y < edge || p.x > Size - edge || p.y > Size - edge || !Open(p, 25f)) continue;
                    if (near && Mathf.Sign(p.y - RidgeZ(p.x)) != side) continue; // not behind the ridge
                    if (Near(p, clear, true) || Near(p, 14f, false)) continue;
                    bool close = false; foreach (var l in Lands) close |= (new Vector2(l.p.x, l.p.z) - p).magnitude < gap;
                    if (close) continue;
                    int kind = i % 4 == 3 ? LRing : i % 4; var p3 = At(p); Lands.Add(new Land { kind = kind, p = p3, yaw = yaw, light = p3 + Vector3.up * LightUp(kind) });
                    var ax = new Vector2(Mathf.Sin(yaw * Mathf.Deg2Rad), Mathf.Cos(yaw * Mathf.Deg2Rad)); // the thing's long axis on the ground
                    if (kind == LMast) Solid.Add(new Vector3(p.x, p.y, K("lmast_w_m") * 0.6f));
                    if (kind == LRing) foreach (float sg in new[] { -1f, 1f }) { var q = p + ax * sg * K("ring_r_m") * 0.92f; Solid.Add(new Vector3(q.x, q.y, K("ring_tube_m"))); }
                    if (kind == LWreck) foreach (float sg in new[] { -0.3f, 0f, 0.3f }) { var q = p + ax * sg * K("wreck_len_m"); Solid.Add(new Vector3(q.x, q.y, K("wreck_len_m") * 0.14f)); }
                    break;
                }
        }

        void MakeBumps(int seed)
        {
            bankH = K("lake_bank_m"); bankW = Mathf.Max(1f, K("lake_bank_w_m")); calm = K("hill_calm");
            float hh = K("hill_m"), vd = K("valley_m"), edge = K("edge_m"), tan = Mathf.Tan(Mathf.Max(5f, K("hill_deg")) * Mathf.Deg2Rad);
            float Rad(float h) => Mathf.Abs(h) * Mathf.PI / (2f * tan); // the bump h * (0.5 + 0.5 cos(pi d / r)) is steepest at h pi / 2r
            bool Fits(Vector2 c, float r, float lakeGap)
            {
                if (c.x < edge + r || c.y < edge + r || c.x > Size - edge - r || c.y > Size - edge - r || RidgeDist(c.x, c.y) < Half + r) return false;
                if ((c - Lake).magnitude < LakeR + lakeGap) return false;
                foreach (var b in Bumps) if ((b.c - c).magnitude < (b.r + r) * 0.8f) return false;
                return true;
            }
            if (hh <= 0f && vd <= 0f) return;
            var d = new System.Random(seed + 29); float F() => (float)d.NextDouble();
            if (hh > 0f && Lake.x > -1e4f) // the big hill: beside the lake, its foot on the shore, on the side furthest from the ridge
            {
                float r = Rad(hh), best = -1f; Vector2 at = default, dir = default;
                for (int i = 0; i < 24; i++)
                {
                    float a = i * 6.2832f / 24f; var u = new Vector2(Mathf.Cos(a), Mathf.Sin(a)); var c = Lake + u * (LakeR + shore * K("hill_shore") + r);
                    if (Fits(c, r, 0f) && RidgeDist(c.x, c.y) > best) { best = RidgeDist(c.x, c.y); at = c; dir = u; }
                }
                if (best > 0f) { Bumps.Add(new Bump { c = at, h = hh, r = r }); HillTop = at; View = at - dir * r * K("hill_view"); }
            }
            for (int t = 0, n = 0; t < 400 && n < (int)K("hill_count"); t++) // smaller hills, anywhere there is room
            {
                float h = hh * Mathf.Lerp(0.35f, 0.7f, F()), r = Rad(h); var c = new Vector2(Mathf.Lerp(0f, Size, F()), Mathf.Lerp(0f, Size, F()));
                if (hh > 0f && Fits(c, r, shore + r)) { Bumps.Add(new Bump { c = c, h = h, r = r }); n++; }
            }
            for (int t = 0; t < 400 && vd > 0f; t++) // the bowl
            {
                float r = Rad(vd); var c = new Vector2(Mathf.Lerp(0f, Size, F()), Mathf.Lerp(0f, Size, F()));
                if (Fits(c, r, shore + r)) { Bumps.Add(new Bump { c = c, h = -vd, r = r }); Valley = c; break; }
            }
            if (Bumps.Count > 0 && HillTop == default) HillTop = View = Bumps[0].c;
        }
        // the bumps' height at a point, and (k) how much of a bump is here, 0..1: the rolling noise is calmed on a bump so its slope stays the designed one
        float Bumped(float x, float z, out float k)
        {
            float h = 0f; k = 0f;
            foreach (var b in Bumps)
            {
                float d = (new Vector2(x, z) - b.c).magnitude; if (d >= b.r) continue;
                float s = 0.5f + 0.5f * Mathf.Cos(Mathf.PI * d / b.r); h += b.h * s; k = Mathf.Max(k, s);
            }
            return h;
        }

        Vector3 At(Vector2 p) => new Vector3(p.x, Sample(p.x, p.y), p.y);
        bool Near(Vector2 p, float d, bool spots)
        {
            if (spots) { foreach (var s in Spots) if ((new Vector2(s.p.x, s.p.z) - p).sqrMagnitude < d * d) return true; }
            else foreach (var s in Trees) if ((new Vector2(s.p.x, s.p.z) - p).sqrMagnitude < d * d) return true;
            return false;
        }
        // clear of the lake (and its shore) and of the ridge's slopes, by pad metres
        public bool Open(Vector2 p, float pad) => (p - Lake).magnitude > LakeR + shore + pad && RidgeDist(p.x, p.y) > Half + pad;

        float Roll(float x, float z)
        {
            float n = 0f, a = 1f, f = lf, s = 0f;
            for (int o = 0; o < oct; o++) { n += a * (Mathf.PerlinNoise(ox + x * f, oz + z * f) * 2f - 1f); s += a; a *= rough; f *= 2f; }
            return roll * n / Mathf.Max(s, 1e-4f);
        }
        public float RidgeZ(float x) => rz0 + ramp * Mathf.Sin(6.2832f * x / rlen + rph);
        public float RidgeDist(float x, float z)
        {
            float dz = ramp * 6.2832f / rlen * Mathf.Cos(6.2832f * x / rlen + rph);
            return Mathf.Abs(z - RidgeZ(x)) / Mathf.Sqrt(1f + dz * dz);
        }
        float Height(float x, float z)
        {
            float t = Mathf.Clamp01(1f - RidgeDist(x, z) / Half), g = 0f;
            foreach (float px in PassX) { float u = (x - px) / phalf; g = Mathf.Max(g, Mathf.Exp(-u * u)); }
            float bh = Bumped(x, z, out float bk), ld = (new Vector2(x, z) - Lake).magnitude - LakeR;
            float h = Roll(x, z) * (1f - calm * bk) + bh + top * t * t * (3f - 2f * t) * (1f - pdepth * g);
            float bank = ld > 0f && ld < bankW ? bankH * Mathf.Pow(Mathf.Sin(Mathf.PI * ld / bankW), 2f) : 0f; // EXP-3: a low snow bank round the ice (nothing inside the lake)
            return Mathf.Lerp(LakeY, h, Mathf.SmoothStep(0f, 1f, ld / shore)) + bank;
        }

        public float Sample(float x, float z)
        {
            float fx = Mathf.Clamp(x / Cell, 0f, N - 1.001f), fz = Mathf.Clamp(z / Cell, 0f, N - 1.001f);
            int i = (int)fx, j = (int)fz; float u = fx - i, v = fz - j;
            return Mathf.Lerp(Mathf.Lerp(H[j, i], H[j, i + 1], u), Mathf.Lerp(H[j + 1, i], H[j + 1, i + 1], u), v);
        }

        // the ground's slope (as the walker's slope limit sees it: the steepest way, from the gradient)
        public float Grade(int x, int z)
        {
            int x0 = Mathf.Max(0, x - 1), x1 = Mathf.Min(N - 1, x + 1), z0 = Mathf.Max(0, z - 1), z1 = Mathf.Min(N - 1, z + 1);
            return new Vector2((H[z, x1] - H[z, x0]) / ((x1 - x0) * Cell), (H[z1, x] - H[z0, x]) / ((z1 - z0) * Cell)).magnitude;
        }

        // flood fill on slope: can you walk from a to b over ground no steeper than explore_walk_slope_deg?
        public bool Walkable(Vector2 a, Vector2 b)
        {
            float max = Mathf.Tan(K("walk_slope_deg") * Mathf.Deg2Rad);
            int Idx(Vector2 p) => Mathf.Clamp(Mathf.RoundToInt(p.y / Cell), 0, N - 1) * N + Mathf.Clamp(Mathf.RoundToInt(p.x / Cell), 0, N - 1);
            var seen = new bool[N * N]; var q = new Queue<int>(); int s = Idx(a), e = Idx(b); q.Enqueue(s); seen[s] = true;
            while (q.Count > 0)
            {
                int c = q.Dequeue(); if (c == e) return true;
                int x = c % N, z = c / N;
                for (int d = 0; d < 4; d++)
                {
                    int nx = x + (d == 0 ? 1 : d == 1 ? -1 : 0), nz = z + (d == 2 ? 1 : d == 3 ? -1 : 0);
                    if (nx < 0 || nz < 0 || nx >= N || nz >= N) continue;
                    int ni = nz * N + nx;
                    if (!seen[ni] && Grade(nx, nz) <= max) { seen[ni] = true; q.Enqueue(ni); }
                }
            }
            return false;
        }

        // the levelling tool: ground in a circle moves k (0..1) of the way to target, never more than maxDev from the ground as made
        public static RectInt Level(float[,] h, float[,] h0, float cell, Vector2 c, float r, float target, float k, float maxDev)
        {
            int n = h.GetLength(0);
            int x0 = Mathf.Max(0, Mathf.FloorToInt((c.x - r) / cell)), x1 = Mathf.Min(n - 1, Mathf.CeilToInt((c.x + r) / cell));
            int z0 = Mathf.Max(0, Mathf.FloorToInt((c.y - r) / cell)), z1 = Mathf.Min(n - 1, Mathf.CeilToInt((c.y + r) / cell));
            for (int z = z0; z <= z1; z++)
                for (int x = x0; x <= x1; x++)
                {
                    if ((new Vector2(x * cell, z * cell) - c).sqrMagnitude > r * r) continue;
                    h[z, x] = Mathf.Clamp(h[z, x] + (target - h[z, x]) * k, h0[z, x] - maxDev, h0[z, x] + maxDev);
                }
            return new RectInt(x0, z0, x1 - x0 + 1, z1 - z0 + 1);
        }
        public static float Snap(float y, float step) => Mathf.Round(y / step) * step;
    }

    // the radar: a thing has a kind (warm or metal); on a sweep it shows as moving instead if it moved since the last sweep
    public class RadarThing { public Vector3 pos, seen; public int kind; public bool fresh = true; }
    public struct Blip { public Vector3 p; public int kind; public float bearing; }
    public static class Radar
    {
        public static float Bearing(Vector3 d) => (Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg + 360f) % 360f;
        public static void Sweep(Vector3 at, float range, float moveM, List<RadarThing> things, List<Blip> outB)
        {
            outB.Clear();
            foreach (var t in things)
            {
                Vector3 d = t.pos - at, m = t.pos - t.seen; d.y = 0f; m.y = 0f;
                bool moved = !t.fresh && m.magnitude > moveM; t.seen = t.pos; t.fresh = false;
                if (d.magnitude <= range) outB.Add(new Blip { p = t.pos, kind = moved ? ExploreWorld.Moving : t.kind, bearing = Bearing(d) });
            }
        }
    }
}
