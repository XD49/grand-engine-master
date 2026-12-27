using System.Collections.Generic;
using System.Threading.Tasks;
using GE.Survival.Core;
using GE.Survival.World;
using UnityEngine;

namespace GE.Survival.Terrain
{
    // BIOME-1 (the LD's land rules v03, agreed 12-15): the sub-biome a point belongs to. Water = open water (pond, oxbows, the
    // beaver pond). Priority where the rules overlap: water, river, ravine, valley side, wet flats, spruce island, open bog, burned.
    public enum SubBiome : byte { Burned = 0, River = 1, Wet = 2, Spruce = 3, Open = 4, Side = 5, Ravine = 6, Water = 7 }

    // BIOME-1 step 1: the valley of one seed, made once (about a second) as a coarse map, then read pointwise by the height, the
    // water, the sub-biome and the wind. A C# port of the LD's valley generator (tools/level/ld_land_rules_v02.py gen_valley):
    //   the valley : a floor (half width ~250 m, wobbling) rising gently both ways from the pond, one wall steeper than the other,
    //                walls topping out at wallTop; rolling hills and rough detail
    //   the river  : from the valley's upper end down to the big pond, meandering inside the floor; a carved channel (frozen)
    //   the pond   : the spawn pond, the lowest point; open water (wade); oxbow crescents outside two bends; a beaver pond where
    //                the first side creek meets the floor
    //   the creeks : three side creeks cut ravines down the walls to the river
    //   sub-biomes : by slope, height above the floor, distance to the river, creeks and water, and a shelter field (spruce islands)
    //   the wind   : down the valley line near the floor, blended to one regional bearing up high; stronger with height and in the
    //                open, weaker in the spruce islands and ravines
    // World coordinates: the spawn (by the pond) is (0, 0). Inside the map the river, creeks and water are carved; past it the
    // valley's shape goes on (pointwise), without them.
    public sealed partial class ValleyMap
    {
        public readonly int Seed;
        public readonly ValleyShape S;
        public Vector2 Up { get; private set; }        // up the valley (unit, xz): from the pond toward the river's source
        public Vector2 SpawnM { get; private set; }    // the spawn in map metres (world = map - SpawnM)
        public Vector2 PondCentre { get; private set; } // world (and the two below)
        public Vector2 FirstIsland { get; private set; }
        public Vector2 Beaver { get; private set; }
        public readonly List<Vector2> Oxbows = new List<Vector2>(); // world
        public float BuildMs { get; private set; }
        public float ShelterCut { get; private set; }

        float ca, sa, pondU, pondV, sideHi, sideLo, regionalDeg, t0; Vector2 firstM;
        // VALLEY-NATURAL-1: which wall is the steep one (cliff bands) and which the gentle one (benches); the creeks' mouths (u, side)
        bool steepPos; readonly List<Vector2> creekMouth = new List<Vector2>();
        Vector2 pcM; float clearR;
        // the river and creek lines, map metres; creek point k belongs to creek creekOf[k]
        Vector2[] river; readonly List<Vector2> creek = new List<Vector2>(); readonly List<int> creekOf = new List<int>();
        public IReadOnlyList<Vector2> RiverM => river;
        public IReadOnlyList<Vector2> CreekM => creek;

        // the coarse map: n x n cells of `cell` m from `o` (map metres)
        public int N { get; private set; } public float Cell { get; private set; } Vector2 o;
        int[] nearRiver, nearCreek, nearWater; float[] dRiverC, dCreekC, dWaterC;
        float[] hC; byte[] subC;
        public SubBiome SubCell(int i, int j) => (SubBiome)subC[j * N + i];
        public float HeightCell(int i, int j) => hC[j * N + i];
        public Vector2 CellWorld(int i, int j) => o + new Vector2((i + 0.5f) * Cell, (j + 0.5f) * Cell) - SpawnM;

        // open water: the pond, the oxbows, the beaver pond
        enum WaterKind : byte { Pond, Oxbow, Beaver, NetLake }
        sealed class Water
        {
            public WaterKind Kind; public Vector2 C; public float Rx, Ry, Rot, Level, Depth, Bank;
            public float QM => Kind == WaterKind.Pond ? Mathf.Min(Rx, Ry) : Kind == WaterKind.Oxbow ? Ry : Rx; // metres per unit of q
            public Vector2 Inner; public float OutR;   // oxbow: the bend's centre on the river, kept clear within OutR
            public Rect Box;
            public bool Ice;                            // BIOME-1: frozen over (walkable ice, snow on it) or open water
            public float[] Grid; public int GX0, GZ0, GW, GH; // B2: a net lake's smoothed mask (net cells)
        }
        readonly List<Water> waters = new List<Water>();

        public ValleyMap(int seed, ValleyShape shape)
        {
            t0 = Time.realtimeSinceStartup;
            Seed = seed; S = shape;
            // VALLEY-NET-1 stage B: the land from the river net (its own switch); else the hand-built valley
            if (S.fromNet) NetFrame(); else AnalyticFrame();
            Common();
        }
        void AnalyticFrame()
        {
            float th = R(1) * Mathf.PI; ca = Mathf.Cos(th); sa = Mathf.Sin(th); Up = new Vector2(ca, sa);
            pondU = Mathf.Lerp(S.pondOffsetU.x, S.pondOffsetU.y, R(2)); pondV = Mathf.Lerp(S.pondOffsetV.x, S.pondOffsetV.y, R(3));
            sideHi = Mathf.Lerp(S.steepSide.x, S.steepSide.y, R(4)); sideLo = Mathf.Lerp(S.gentleSide.x, S.gentleSide.y, R(5));
            regionalDeg = S.regionalWindDeg >= 0f ? S.regionalWindDeg : R(6) * 360f; steepPos = R(13) < 0.5f;

            // the river: from riverTopU down through the pond (u = 0) and on to riverEndU, meandering inside the floor (BIOME-1: the Lead
            // 12-16, end to end: it feeds the pond and leaves it down the valley)
            int rn = Mathf.Max(20, Mathf.RoundToInt((S.riverTopU - S.riverEndU) / Mathf.Max(0.5f, S.riverStep)));
            river = new Vector2[rn + 1];
            float p1 = R(7) * 6f, p2 = R(8) * 6f;
            for (int k = 0; k <= rn; k++)
            {
                float u = RiverU(k, rn), env = Mathf.SmoothStep(0f, 1f, Mathf.Abs(u) / Mathf.Max(1f, S.riverEaseM)); // curves into and out of the pond
                float v = (S.meanderShare * Wf(u) * Mathf.Sin(u / Mathf.Max(1f, S.meanderLength) + p1) + S.wiggleM * Mathf.Sin(u / Mathf.Max(1f, S.wiggleLength) + p2)) * env;
                river[k] = ToM(u, v);
            }
            // side creeks: from high on a wall down to the river (all but the last up the valley, the last below the pond); VALLEY-NATURAL-1:
            // each runs down a side valley (carved round it), its sides alternate, it leans down the valley and bows on the way
            var cu = new List<float>(); int flip = R(14) < 0.5f ? 1 : 0;
            for (int c = 0; c < S.creeks; c++)
            {
                float u0 = 0f; int sgn = (c + flip) % 2 == 0 ? 1 : -1; bool below = S.creeks >= 3 && c == S.creeks - 1;
                for (int t = 0; t < 40; t++)
                {
                    u0 = below ? Mathf.Lerp(-350f, -80f, R(100 + c * 50 + t)) : Mathf.Lerp(60f, 800f, R(100 + c * 50 + t));
                    bool ok = true; foreach (var x in cu) if (Mathf.Abs(u0 - x) <= 150f) ok = false;
                    if (ok) break;
                }
                cu.Add(u0); creekMouth.Add(new Vector2(u0, sgn));
                float wfi = Wf(u0), vtop = sgn * (wfi + S.creekStartBeyondFloor), vend = u0 > S.riverEndU ? RiverVAt(u0) : sgn * 30f;
                float lean = S.creekLean * S.creekStartBeyondFloor, bow = (R(500 + c) * 2f - 1f) * S.creekBowM, walk = 0f; var rs = new System.Random(Seed * 31 + c);
                for (int k = 0; k < 120; k++)
                {
                    float f = k / 119f; walk += Gauss(rs) * 1.6f;
                    float vk = Mathf.Lerp(vtop, vend, f), mea = S.creekMeanderM * Mathf.Clamp01(Mathf.Min(f, 1f - f) * 8f) * Mathf.Sin(Mathf.Abs(vk - vtop) / Mathf.Max(5f, S.creekMeanderLengthM) + R(520 + c) * 6f);
                    creek.Add(ToM(u0 + lean * (1f - f) + bow * Mathf.Sin(Mathf.PI * f) + walk + mea, vk)); creekOf.Add(c);
                }
            }

            // the coarse map round the pond
            Cell = Mathf.Max(2f, S.mapCell); N = Mathf.Max(16, Mathf.RoundToInt(S.mapSize / Cell));
            var pc = ToM(0f, 0f); o = pc - new Vector2(N * Cell * 0.5f, N * Cell * 0.5f);
            nearRiver = Nearest(river, out dRiverC);
            nearCreek = Nearest(creek.ToArray(), out dCreekC);

            // the big pond (the spawn's), its level a little under the floor at its centre
            float prx = Mathf.Lerp(S.pondRadiusLong.x, S.pondRadiusLong.y, R(9)), pry = Mathf.Lerp(S.pondRadiusShort.x, S.pondRadiusShort.y, R(10)), prot = R(11) * Mathf.PI;
            pcM = pc; clearR = Mathf.Max(prx, pry) + 40f;
            var pond = new Water { Kind = WaterKind.Pond, C = pc, Rx = prx, Ry = pry, Rot = prot, Depth = S.pondDepth, Bank = S.bankM, Ice = S.pondIce };
            // its level from the valley without the river's channel (the river runs through it now), so the river leaves it at that level
            pond.Level = Base(pc.x, pc.y, out _, out _, DistRiver(pc.x, pc.y)) - S.pondBelowFloor; pondLevel = pond.Level;
            // its bank reaches past it along the long axis (q is in short-axis units)
            Boxed(pond, Mathf.Max(prx, pry) * (1f + S.pondEdgeWobble) * (1f + (S.bankM + 4f) / Mathf.Min(prx, pry))); waters.Add(pond);
            // oxbows: crescents outside the outer side of bends
            var bends = new List<int>();
            for (int k = 10; k < river.Length - 10; k++)
            {
                float u = RiverU(k, rn); if (u <= 120f) continue;
                float va = Mathf.Abs(V(river[k])), vb = Mathf.Abs(V(river[k - 1])), vc = Mathf.Abs(V(river[k + 1]));
                if (va > vb && va >= vc) bends.Add(k);
            }
            for (int q = 0; q < S.oxbows && bends.Count > 0; q++)
            {
                int pick = Mathf.Min(bends.Count - 1, (int)(R(400 + q) * bends.Count)); int k = bends[pick]; bends.RemoveAt(pick);
                float u = RiverU(k, rn), v = V(river[k]), sg = Mathf.Sign(v);
                var c = ToM(u, v + sg * S.oxbowOut); var ob = new Water { Kind = WaterKind.Oxbow, C = c, Rx = S.oxbowRadius, Ry = S.oxbowWidth, Inner = river[k], OutR = S.oxbowOut, Depth = S.oxbowDepth, Bank = S.bankM, Ice = S.oxbowIce };
                ob.Level = Floor(u) - S.oxbowBelowFloor; Boxed(ob, S.oxbowRadius + S.oxbowWidth); waters.Add(ob); Oxbows.Add(c - Vector2.zero);
            }
            // the beaver pond: where the first creek comes down to the floor; its level at the lowest ground there
            var bp = pc; bool hasBeaver = false;
            if (S.creeks > 0 && S.beaverRadius > 0f)
            {
                float best = float.MaxValue;
                for (int k = 0; k < creek.Count; k++) { if (creekOf[k] != 0) continue; float d = Mathf.Abs(Mathf.Abs(V(creek[k])) - (Wf(U(creek[k])) + 5f)); if (d < best) { best = d; bp = creek[k]; } }
                float low = float.MaxValue;
                for (int a = -6; a <= 6; a++) for (int b = -6; b <= 6; b++)
                {
                    var p = bp + new Vector2(a, b) * (S.beaverRadius / 6f); if ((p - bp).magnitude > S.beaverRadius) continue;
                    low = Mathf.Min(low, Carved(p.x, p.y, true));
                }
                var bw = new Water { Kind = WaterKind.Beaver, C = bp, Rx = S.beaverRadius, Depth = S.beaverDepth, Bank = S.bankM, Level = low + S.beaverAboveLow, Ice = S.beaverIce };
                Boxed(bw, S.beaverRadius); waters.Add(bw); hasBeaver = true;
            }

            // ICE-WET-1: where moving water enters or leaves a still body (the river through the pond, a creek into the beaver pond):
            // its ice is thin there and open right at the mouth
            foreach (var w in waters)
            {
                for (int k = 0; k + 1 < river.Length; k++) if ((Shape(w, river[k], out _) > 0.02f) != (Shape(w, river[k + 1], out _) > 0.02f)) mouths.Add(river[k]);
                for (int k = 0; k + 1 < creek.Count; k++) if (creekOf[k] == creekOf[k + 1] && (Shape(w, creek[k], out _) > 0.02f) != (Shape(w, creek[k + 1], out _) > 0.02f)) mouths.Add(creek[k]);
            }

            // the spawn: on the pond's shore, spawnFromShore m out, on the side the seed picks
            // walk out from the centre along that bearing to the real shore (the wobbled ellipse), then spawnFromShore further
            // VALLEY-NATURAL-1: the first bearing (from the seed's, round the pond) whose spot is 40 m clear of the river, else the clearest
            Vector2 spot = pc; float spotD = -1f;
            for (int a = 0; a < 16; a++)
            {
                float ang0 = prot + 1.9f + (a % 2 == 0 ? 1f : -1f) * ((a + 1) / 2) * (Mathf.PI / 8f);
                var sdir = new Vector2(Mathf.Cos(ang0), Mathf.Sin(ang0)); float shore = 1f;
                while (shore < 3f * Mathf.Max(prx, pry)) { Shape(pond, pc + sdir * shore, out float sq); if (sq >= 1f) break; shore += 0.5f; }
                var cand = pc + sdir * (shore + S.spawnFromShore); float dr = DistRiver(cand.x, cand.y);
                if (dr > spotD) { spotD = dr; spot = cand; }
                if (dr >= 40f) break;
            }
            SpawnM = spot;
            PondCentre = pc - SpawnM; Beaver = hasBeaver ? bp - SpawnM : new Vector2(float.NaN, float.NaN);
            for (int q = 0; q < Oxbows.Count; q++) Oxbows[q] -= SpawnM;
            var away = (SpawnM - pc).normalized; float ang = Mathf.Atan2(away.y, away.x) + (R(12) * 2f - 1f) * 0.9f;
            firstM = SpawnM + S.subs.firstIslandM * new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)); FirstIsland = firstM - SpawnM;
        }
        void Common()
        {

            // the coarse heights, the water distance, then the sub-biomes
            hC = new float[N * N];
            Parallel.For(0, N, j => { for (int i = 0; i < N; i++) { var m = CellM(i, j); hC[j * N + i] = HeightM(m.x, m.y); } });
            var wet = new bool[N * N]; var wsites = new List<Vector2>();
            for (int j = 0; j < N; j++) for (int i = 0; i < N; i++) { var m = CellM(i, j); if (WaterLevelM(m.x, m.y, out _, out _, out _) > hC[j * N + i]) { wet[j * N + i] = true; wsites.Add(m); } }
            nearWater = Nearest(wsites.ToArray(), out dWaterC);
            subC = new byte[N * N];
            var shelter = new float[N * N]; var sl = S.subs;
            Parallel.For(0, N, j =>
            {
                for (int i = 0; i < N; i++)
                {
                    int n = j * N + i; var m = CellM(i, j);
                    float t = Frame(m, out _, out _);
                    // SPRUCE-ISL (director to pick from the maps, default off): islands from the noise alone, not strips along the water
                    float nearW = SpruceIslands ? 0f : 0.9f * Mathf.Clamp01(1f - dWaterC[n] / 80f) + (t < 40f ? 1.1f * Mathf.Clamp01(1f - dCreekC[n] / 60f) : 0f);
                    shelter[n] = Noise.Fbm(Seed + 81, m.x, m.y, 1f / Mathf.Max(10f, sl.islandSize), 3) * 2.5f + nearW
                               + 2.4f * Mathf.Exp(-Sq((m - firstM).magnitude / 26f));
                }
            });
            // the cut is taken over the LD's 1 km map round the pond (the walls past it would shift the share onto the floor)
            var inner = new List<float>(); for (int j = 0; j < N; j++) for (int i = 0; i < N; i++) { var d = CellM(i, j) - pcM; if (Mathf.Abs(d.x) <= 500f && Mathf.Abs(d.y) <= 500f) inner.Add(shelter[j * N + i]); }
            inner.Sort(); ShelterCut = inner.Count > 0 ? inner[Mathf.Clamp((int)(sl.islandQuantile * inner.Count), 0, inner.Count - 1)] : 0f;
            Parallel.For(0, N, j =>
            {
                for (int i = 0; i < N; i++)
                {
                    int n = j * N + i; var m = CellM(i, j);
                    float t = Frame(m, out float inside, out float fl), above = hC[n] - fl;
                    float slope = SlopeCell(i, j), dSpawn = (m - SpawnM).magnitude, wetN = Noise.Fbm(Seed + 83, m.x, m.y, 1f / 400f, 3);
                    var sub = SubBiome.Burned;
                    if (slope < sl.openMaxDeg && (net != null ? dMainC : dRiverC)[n] > sl.openFromRiverM && wetN > 0f && dWaterC[n] > sl.openFromWaterM && inside > sl.openInsideFloorM) sub = SubBiome.Open;
                    if (shelter[n] > ShelterCut && dSpawn > sl.islandFromSpawnM && slope < sl.islandMaxDeg) sub = SubBiome.Spruce;
                    if (dWaterC[n] < sl.wetWithinM && above < sl.wetMaxAboveM && slope < sl.wetMaxDeg) sub = SubBiome.Wet;
                    if (slope > sl.sideFromDeg || above > sl.sideAboveM) sub = SubBiome.Side;
                    if (dCreekC[n] < sl.ravineWithinM && t > sl.ravineFromWallM) sub = SubBiome.Ravine;
                    if ((net != null ? dMainC : dRiverC)[n] < sl.riverWithinM) sub = SubBiome.River;
                    if (wet[n]) sub = SubBiome.Water;
                    subC[n] = (byte)sub;
                }
            });
            BuildMs = (Time.realtimeSinceStartup - t0) * 1000f;
        }

        // the frame at m (map metres): how far past the floor's edge (0 on the floor), how far inside it, and the floor's height there
        float Frame(Vector2 m, out float inside, out float floorH)
        {
            if (net != null) return NetFrameAt(m, out inside, out floorH);
            float u = U(m); inside = Wf(u) - Mathf.Abs(V(m)); floorH = Floor(u); return Mathf.Max(-inside, 0f);
        }
        // ---- the valley frame ----
        float R(int k) => Noise.Hash01(Seed, k, 211, 17);
        static float Sq(float v) => v * v;
        static float Gauss(System.Random r) { double a = 1.0 - r.NextDouble(), b = r.NextDouble(); return (float)(System.Math.Sqrt(-2.0 * System.Math.Log(a)) * System.Math.Cos(2.0 * System.Math.PI * b)); }
        static float Smooth(float a, float b, float t) { t = Mathf.Clamp01((t - a) / (b - a)); return t * t * (3f - 2f * t); }
        float U(Vector2 m) => m.x * ca + m.y * sa - pondU;
        // VALLEY-NATURAL-1: v is across the valley's bending middle line (Bend(u) off the straight one), so the view up it closes
        float V(Vector2 m) { float u = U(m); return -m.x * sa + m.y * ca - pondV - Bend(u); }
        Vector2 ToM(float u, float v) { v += Bend(u); return new Vector2((u + pondU) * ca - (v + pondV) * sa, (u + pondU) * sa + (v + pondV) * ca); }
        // smooth value noise along one line, -1..1
        float Vn(int salt, float x) { int k = Mathf.FloorToInt(x); float f = x - k; f = f * f * (3f - 2f * f); return Mathf.Lerp(Noise.Hash01(Seed, k, salt, 7), Noise.Hash01(Seed, k + 1, salt, 7), f) * 2f - 1f; }
        float Bend(float u) => S.bendM * (Vn(61, u / Mathf.Max(50f, S.bendLength) + 0.5f) - Vn(61, 0.5f));
        public static bool SpruceIslands = true; // SPRUCE-ISL switch (director 12-16: ON, islands; off = the spruce along the water as before)
        Vector2 CellM(int i, int j) => o + new Vector2((i + 0.5f) * Cell, (j + 0.5f) * Cell);
        // the floor's half width at u: floorHalfWidth, wobbling by floorWobble over wobbleLength (smooth value noise, any u)
        public float Wf(float u)
        {
            float x = u / Mathf.Max(10f, S.wobbleLength); int k = Mathf.FloorToInt(x); float f = x - k; f = f * f * (3f - 2f * f);
            float pinch = 1f + S.pinchShare * Vn(63, u / Mathf.Max(50f, S.pinchLength)) * Smooth(S.pinchClearM * 0.5f, S.pinchClearM, Mathf.Abs(u));
            return Mathf.Max(20f, (S.floorHalfWidth + S.floorWobble * Mathf.Lerp(Bump(k), Bump(k + 1), f)) * pinch);
        }
        float Bump(int k) => (Noise.Hash01(Seed, k, 71, 3) + Noise.Hash01(Seed, k, 73, 5) + Noise.Hash01(Seed, k, 79, 7) - 1.5f) * 2f;
        // the floor's height at u (0 at the pond, rising both ways)
        public float Floor(float u) => S.riseUp * Mathf.Max(u, 0f) + S.riseDown * Mathf.Max(-u, 0f);
        float RiverU(int k, int rn) => Mathf.Lerp(S.riverTopU, S.riverEndU, k / (float)rn);
        // the river's bed and water level at u: up the valley in its channel under the floor; below the pond it leaves at the pond's
        // level and falls riverFall per m, so it cuts an outlet gorge into the floor that rises past the pond (the LD's bowl)
        float RiverBed(float u) => u >= 0f ? Floor(u) - S.channelDepth : pondLevel - S.riverFall * -u - S.riverDepth;
        float RiverLevelU(float u) => u >= 0f ? Mathf.Max(Floor(u) - S.channelDepth + S.riverDepth, pondLevel) : pondLevel - S.riverFall * -u;
        float pondLevel;
        float RiverVAt(float u) { int rn = river.Length - 1; float k = (S.riverTopU - u) / Mathf.Max(1f, S.riverTopU - S.riverEndU) * rn; int a = Mathf.Clamp(Mathf.FloorToInt(k), 0, rn - 1); return Mathf.Lerp(V(river[a]), V(river[a + 1]), Mathf.Clamp01(k - a)); }

        // the valley's shape without its river, creeks and water (any point, map metres)
        float Base(float x, float z, out float hf, out float t, float dr)
        {
            var m = new Vector2(x, z); float u = U(m), v = V(m); bool steep = (v > 0f) == steepPos;
            // VALLEY-NATURAL-1: spurs push each wall's foot into the floor here and there (never onto the river's bends)
            // the wall's foot is a free curve per side: the floor's width, a basin round the pond, lobes and bays of its own, spurs; never
            // closer than 40 m to the river on that side
            int sg = v > 0f ? 1 : -1; float rv = u <= S.riverTopU && u >= S.riverEndU ? RiverVAt(u) : 0f;
            float edge = Mathf.Max(Wf(u) + Basin(u) + Lobes(u, sg) - Spur(u, sg), Mathf.Max(0f, sg * rv) + 40f);
            hf = Floor(u); t = Mathf.Max(Mathf.Abs(v) - edge, 0f);
            float side = steep ? sideHi : sideLo, w = side * (S.wallLinear * t + S.wallSquare * t * t);
            if (S.wallTop > 1f) w = S.wallTop * (1f - Mathf.Exp(-w / S.wallTop));
            float w0 = w; w = Banded(w, u, steep);
            float rough = Noise.Fbm(Seed + 11, x, z, 1f / Mathf.Max(10f, S.roughSize), 3) * 3f;
            float hills = Noise.Fbm(Seed + 13, x, z, 1f / Mathf.Max(10f, S.hillsSize), 4) * 3f;
            // BIOME-1 (the Lead 12-16): the LD's rule covers their 1 km map; past wallNoiseReachM from the floor the rough and the hills
            // stop growing with the wall (they grew to +-170 m: noise), so the wall goes on smooth to a plain rough rim at wallTop
            float tc = Mathf.Min(t, S.wallNoiseReachM), wn = side * (S.wallLinear * tc + S.wallSquare * tc * tc);
            if (S.wallTop > 1f) wn = S.wallTop * (1f - Mathf.Exp(-wn / S.wallTop));
            return hf + w + S.roughShare * rough * Mathf.Min(w0, wn) + S.hillsM * hills * (1f + tc / 60f) + Relief(m, u, v, t, dr);
        }
        // VALLEY-NATURAL-1: the steep wall in cliff bands with narrow ledges, the gentle one in wide benches; each in stretches along
        // the valley (the seed's), the bands tilted a little so they are not contour lines
        float Banded(float w, float u, bool steep)
        {
            float band = Mathf.Max(5f, steep ? S.cliffBandM : S.benchBandM), riser = steep ? S.cliffShare : S.benchShare;
            float amt = (steep ? S.cliffAmount : S.benchAmount) * Smooth(-0.3f, 0.2f, Vn(steep ? 65 : 66, u / Mathf.Max(50f, S.bandStretchM))) * Smooth(0f, band, w);
            if (amt <= 0.001f) return w;
            float off = S.bandTilt * Vn(67, u / 150f), s = w / band + off, fl = Mathf.Floor(s);
            float st = Mathf.Max(0f, (fl + Smooth(1f - riser, 1f, s - fl) - off) * band);
            return Mathf.Lerp(w, st, amt);
        }
        // VALLEY-NATURAL-1: the floor opens into a basin round the pond (the LD's drawing: 600-800 m across at the spawn)
        float Basin(float u) => S.basinM * Mathf.Exp(-Sq(u / Mathf.Max(50f, S.basinLengthM)));
        // ...and each wall's foot wanders on its own: broad lobes and bays, smaller bumps on them (+ out, - in), m
        float Lobes(float u, int sgn)
        {
            int s = sgn > 0 ? 0 : 10;
            return S.lobeM * (0.6f * Vn(81 + s, u / Mathf.Max(50f, S.lobeLengthM) + 0.3f * s) + 0.3f * Vn(83 + s, u / (Mathf.Max(50f, S.lobeLengthM) * 0.4f)) + 0.1f * Vn(85 + s, u / 90f));
        }
        // a wall's spur at u (m it pushes the foot in): a few per seed on each side, none by the pond nor by a creek's mouth
        float Spur(float u, int sgn)
        {
            float e = Mathf.Max(50f, S.spurEveryM), sum = 0f; int k0 = Mathf.FloorToInt(u / e);
            for (int k = k0 - 1; k <= k0 + 1; k++)
            {
                int salt = sgn > 0 ? 0 : 1000;
                if (Noise.Hash01(Seed, k, 601 + salt, 3) > S.spurChance) continue;
                float uc = (k + 0.2f + 0.6f * Noise.Hash01(Seed, k, 603 + salt, 5)) * e; if (Mathf.Abs(uc) < 200f) continue;
                bool byMouth = false; foreach (var cm in creekMouth) if (cm.y == sgn && Mathf.Abs(cm.x - uc) < 150f) byMouth = true;
                if (byMouth) continue;
                float a = Mathf.Lerp(S.spurInM.x, S.spurInM.y, Noise.Hash01(Seed, k, 605 + salt, 7)), hw = Mathf.Lerp(S.spurHalfWidthM.x, S.spurHalfWidthM.y, Noise.Hash01(Seed, k, 607 + salt, 9));
                sum += a * Mathf.Exp(-Sq((u - uc) / hw));
            }
            return sum;
        }
        // the floor's relief (all raised, so nothing sinks under a water level): knolls, an old river terrace (the floor steps up away
        // from the river), a moraine hump across the valley arcing down it; none round the pond and the spawn, fading up the walls
        float Relief(Vector2 m, float u, float v, float t, float dr)
        {
            float clear = Smooth(clearR, clearR + S.reliefClearM, (m - pcM).magnitude) * Smooth(60f, 0f, t);
            if (clear <= 0.001f) return 0f;
            float n = Noise.Fbm(Seed + 21, m.x, m.y, 1f / Mathf.Max(10f, S.knollSizeM), 2) * 1.5f + 0.5f;
            float kn = S.knollM * Sq(Mathf.Max(0f, n - (1f - S.knollShare)) / Mathf.Max(0.05f, S.knollShare)); // rounded, no flat tops
            // the terrace on each side of the river its own: its distance wanders, it comes and goes in patches (no even band)
            int rs = v > (u <= S.riverTopU && u >= S.riverEndU ? RiverVAt(u) : 0f) ? 0 : 20;
            float edge = Mathf.Lerp(S.terraceFromRiverM.x, S.terraceFromRiverM.y, Vn(69 + rs, u / 220f) * 0.5f + 0.5f) + 25f * Noise.Fbm(Seed + 25, m.x, m.y, 1f / 60f, 2);
            float ter = S.terraceM * Smooth(-0.1f, 0.35f, Vn(70 + rs, u / 180f)) * Smooth(edge - S.terraceRiserM * 0.5f, edge + S.terraceRiserM * 0.5f, dr);
            float roll = S.rollM * Mathf.Pow(Mathf.Clamp01(Noise.Fbm(Seed + 23, m.x, m.y, 1f / Mathf.Max(20f, S.rollSizeM), 3) * 1.5f + 0.5f), 1.5f);
            float um = Mathf.Lerp(S.moraineU.x, S.moraineU.y, R(15)), d = u - um - 0.0006f * v * v;
            float mor = S.moraineM * Mathf.Exp(-Sq(d / Mathf.Max(5f, S.moraineWidthM))) * (1f + 0.4f * Vn(71, v / 60f));
            return (kn + ter + mor + roll) * clear;
        }
        // + the river channel and the creek ravines (no water bodies)
        float Carved(float x, float z, bool creeks)
        {
            float dr = DistRiver(x, z), ur = U(new Vector2(x, z));
            float h = Base(x, z, out float hf, out float t, dr);
            if (dr < (ur >= 0f ? S.carveWithin : S.gorgeWithin)) h = Mathf.Min(h, RiverBed(ur) + S.bankRise * Mathf.Pow(Mathf.Max(dr - S.channelFlatM, 0f), S.bankPower));
            if (creeks)
            {
                float dc = DistCreek(x, z);
                // VALLEY-NATURAL-1: a side valley round the creek: its floor rises gently from the main floor, its sides the wall's own,
                // widening up it, a round head past the creek's top (a cirque); it cuts the wall line seen from the floor
                if (t > 0f)
                {
                    float half = S.sideValleyHalfM + S.sideValleyGrow * t, fsv = hf + S.sideValleyRise * t;
                    if (dc < half && h > fsv) h = Mathf.Min(h, fsv + (h - fsv) * Smooth(half * S.sideValleyFlatShare, half, dc));
                }
                float rav = Mathf.Clamp01(1f - dc / Mathf.Max(1f, S.ravineWidth)) * Mathf.Clamp01(t / 40f);
                h -= rav * (S.ravineDepth + S.ravineGrow * Mathf.Min(t, S.ravineGrowReachM));
            }
            return h;
        }
        const float NetLakeLipQ = 0.3f; // SHORE-1: the lip past a net lake's outline, in its q (q 1 .. 2 runs about 20 m)
        // the ground (map metres): the carved valley, the water beds dug in, their banks eased
        float HeightM(float x, float z)
        {
            float h = net != null ? NetCarved(x, z) : Carved(x, z, true); var m = new Vector2(x, z);
            foreach (var w in waters)
            {
                if (!w.Box.Contains(m)) continue;
                float f = Shape(w, m, out float q); // q: 0 centre .. 1 shore .. >1 outside
                // (a net lake: its last thin edge, f under the 0.02 the water is drawn from, is shore: it takes the lip, not the bed)
                if (f > (w.Kind == WaterKind.NetLake ? 0.02f : 0f)) h = Mathf.Min(h, w.Level - w.Depth * f);
                else if (w.Kind == WaterKind.NetLake)
                {
                    // SHORE-1: a net lake's outline is its 10 m mask smoothed; the fine ground just past it can lie under the lake's level,
                    // a dry hollow beside standing water (a wall of water at the edge). The shore is held at the level there and eased
                    // back to the land over the next stretch (q 1 .. 1 + NetLakeLipQ, about 6 m): land beside water is never lower than it
                    if (q < 1f + NetLakeLipQ && h < w.Level + 0.05f) h = Mathf.Lerp(w.Level + 0.05f, h, Smooth(1f, 1f + NetLakeLipQ, q));
                }
                else if (q < 1f + w.Bank / Mathf.Max(0.5f, w.QM))
                {
                    // the bank: ease the ground down to the shore (never below the water level, so no hole beside it)
                    float s = Smooth(1f, 1f + w.Bank / Mathf.Max(0.5f, w.QM), q);
                    // B2 walk (net): a carved bed lower than the water's level reaches the bank (a creek into the pond): eased to it too,
                    // not lifted to the level and dropped at the bank's edge (a step)
                    h = net != null ? Mathf.Lerp(w.Level + 0.05f, h, s) : Mathf.Max(w.Level + 0.05f, Mathf.Lerp(w.Level + 0.05f, h, s));
                }
            }
            return h;
        }
        public string WaterProbe(float wx, float wz)
        {
            float x = wx + SpawnM.x, z = wz + SpawnM.y; var m = new Vector2(x, z); string r = $"({wx:0},{wz:0}) carved {(net != null ? NetCarved(x, z) : Carved(x, z, true)):0.00}";
            foreach (var w in waters) { if (!w.Box.Contains(m)) continue; float f = Shape(w, m, out float q); r += $" | {w.Kind} lvl {w.Level:0.00} dep {w.Depth:0.0} f {f:0.00} q {q:0.00} bank {w.Bank:0.0} qm {w.QM:0.00}"; }
            return r + $" => {HeightM(x, z):0.00}";
        }
        // a water body's depth share at m (0 = dry .. 1 = its deepest), and q (its own distance measure: 1 at the shore)
        float Shape(Water w, Vector2 m, out float q)
        {
            if (w.Kind == WaterKind.NetLake) return NetLakeShape(w, m, out q);
            var d = m - w.C;
            if (w.Kind == WaterKind.Pond)
            {
                float c = Mathf.Cos(w.Rot), s = Mathf.Sin(w.Rot), a = (d.x * c + d.y * s) / w.Rx, b = (-d.x * s + d.y * c) / w.Ry;
                float ang = Mathf.Atan2(b, a), wob = 1f + S.pondEdgeWobble * Noise.Fbm(Seed + 91, Mathf.Cos(ang) * 1.5f, Mathf.Sin(ang) * 1.5f, 1f, 2) * 2f;
                q = Mathf.Sqrt(a * a + b * b) / Mathf.Max(0.3f, wob);
                return q < 1f ? 1f - q * q : 0f; // a bowl: gentle at the shore (a wade in), deepest in the middle
            }
            if (w.Kind == WaterKind.Oxbow)
            {
                // VALLEY-NATURAL-1: an irregular crescent (radius and width wobble round it), only the arc away from the river
                float r = d.magnitude, ang = Mathf.Atan2(d.y, d.x);
                float rr = w.Rx * (1f + 0.25f * Noise.Fbm(Seed + 93, Mathf.Cos(ang) * 1.3f + w.C.x, Mathf.Sin(ang) * 1.3f, 1f, 2) * 2f);
                float ww = w.Ry * (1f + 0.4f * Noise.Fbm(Seed + 95, Mathf.Cos(ang) * 2f + w.C.y, Mathf.Sin(ang) * 2f, 1f, 2) * 2f);
                float off = Mathf.Abs(r - rr) / Mathf.Max(0.5f, ww); q = off;
                if (net != null)
                {
                    // B2 walk (net): its bank fades with the same keep as its water (q pushed past the bank's reach where none is kept), and
                    // is measured in metres past the shore (inside its box); q jumped to 2 inside the bank's reach before, and the bank ran
                    // past the box: steps of up to 2.5 m
                    var od = (w.C - w.Inner).normalized; float ca = r > 0.01f ? Vector2.Dot(d / r, od) : 1f;
                    float kp = Smooth(-0.35f, 0f, ca) * Smooth(w.OutR, w.OutR + 6f, (m - w.Inner).magnitude) * Smooth(14f, 18f, DistRiver(m.x, m.y));
                    // the keep is a distance too: where it runs out the crescent ends in a rounded shore with its bank, not a cut
                    float a = Mathf.Abs(r - rr); q = (a <= ww ? off : 1f + (a - ww) / w.Ry) + (1f - kp) * (w.Bank / w.Ry + 2f);
                    return q < 1f ? 1f - q * q : 0f;
                }
                if (off >= 1f) return 0f;
                var outDir = (w.C - w.Inner).normalized; float cosA = r > 0.01f ? Vector2.Dot(d / r, outDir) : 1f;
                float keep = Smooth(-0.35f, 0f, cosA) * Smooth(w.OutR, w.OutR + 6f, (m - w.Inner).magnitude) * Smooth(14f, 18f, DistRiver(m.x, m.y));
                q = keep > 0.02f ? off : 2f;
                return keep > 0.02f ? (1f - off * off) * keep : 0f;
            }
            // beaver: a round pond on the creek
            { float ba = Mathf.Atan2(d.y, d.x); q = d.magnitude / Mathf.Max(1f, w.Rx * (1f + 0.3f * Noise.Fbm(Seed + 97, Mathf.Cos(ba) * 1.5f, Mathf.Sin(ba) * 1.5f, 1f, 2) * 2f)); } // irregular
            if (q >= 1f) return 0f;
            float on = Smooth(18f, 14f, DistCreek(m.x, m.y)); if (on <= 0.02f) { q = 2f; return 0f; }
            return (1f - q) * on;
        }
        // the water's level here (the caller compares it with the ground: the river's level is offered across its channel)
        // iceM: the ice on it, m (0 = open water); snowShare: the share of the born snow lying on that ice
        float WaterLevelM(float x, float z, out float depthShare, out float iceM, out float snowShare)
        {
            var m = new Vector2(x, z); depthShare = 0f; iceM = 0f; snowShare = 1f;
            foreach (var w in waters)
            {
                if (!w.Box.Contains(m)) continue; float f = Shape(w, m, out _); if (f <= 0.02f) continue;
                depthShare = f;
                if (w.Ice)
                {
                    // thick in the middle of still water, thin toward the shore, thinner still by a mouth and open right at it
                    iceM = S.iceThickness * Mathf.Lerp(S.iceEdgeShare, 1f, Mathf.SmoothStep(0f, 1f, f / 0.35f)) * MouthShare(m);
                    snowShare = IceSnow(m, f, iceM);
                    if (w.Kind == WaterKind.Pond && ReferenceEquals(w, waters[0])) snowShare *= 1f - PondBare(w, m);
                }
                return w.Level;
            }
            if (net != null) return NetRiverLevel(m, ref depthShare, ref iceM, ref snowShare);
            float u = U(m);
            if (u <= S.riverTopU && u >= S.riverEndU && DistRiver(x, z) < S.channelFlatM + 6f)
            {
                depthShare = 1f;
                if (S.riverIce && !RiverOpen(u)) { iceM = S.riverIceThickness * MouthShare(m); snowShare = IceSnow(m, 0.5f, iceM); }
                return RiverLevelU(u);
            }
            return GroundData.NoWater;
        }
        readonly List<Vector2> mouths = new List<Vector2>();
        // 0 at a mouth (open), easing to 1 past iceMouthOpenM + iceMouthThinM
        float MouthShare(Vector2 m)
        {
            float d = float.MaxValue; foreach (var p in mouths) d = Mathf.Min(d, (p - m).sqrMagnitude); d = Mathf.Sqrt(d);
            return Mathf.SmoothStep(0f, 1f, (d - S.iceMouthOpenM) / Mathf.Max(0.5f, S.iceMouthThinM));
        }
        // the river: open where it runs steep (fast), and on riffles (a per-seed share of its length; the floor's slope is even, so the
        // riffles stand in for the fast stretches), frozen between
        bool RiverOpen(float u)
        {
            float slope = u >= 0f ? S.riseUp : S.riverFall;
            if (slope >= S.riverOpenSlope) return true;
            float n = Mathf.Clamp01(Noise.Fbm(Seed + 101, u, 0f, 1f / Mathf.Max(5f, S.riffleSizeM), 2) * 1.5f + 0.5f);
            return n > 1f - S.riffleShare;
        }
        // less snow on ice than on land (wind sweeps the flat), wind-swept bare patches toward the middle, thin ice bare and dark
        float IceSnow(Vector2 m, float f, float iceM)
        {
            // streaks along the wind on the ice (it runs down the valley near the floor): noise stretched along it
            float al = Vector2.Dot(m, Up) / Mathf.Max(1f, S.iceStreak), ac = m.x * -Up.y + m.y * Up.x;
            float n = Mathf.Clamp01(Noise.Fbm(Seed + 103, al, ac, 1f / Mathf.Max(5f, S.iceBareSizeM), 3) * 1.5f + 0.5f); // Fbm is about +-0.33
            float bare = Mathf.SmoothStep(0f, 1f, (n - (1f - S.iceBareShare)) / 0.2f) * Mathf.Clamp01(f / 0.3f);
            float thin = Mathf.SmoothStep(0f, 1f, (iceM - GroundData.MinWalkIce) / Mathf.Max(0.01f, S.iceThinBareM));
            return S.iceSnowShare * (1f - bare) * Mathf.Lerp(S.iceThinDust, 1f, thin); // thin ice keeps a dusting (the crack warns, later)
        }
        // ICE-N (Lead 12-15, option A): the start pond always has one wind-swept bare patch toward its middle, big enough to read
        // from the shore: an oval stretched along the wind on the ice (Up, as the streaks), its outline ragged by noise, its place
        // and size by the seed. Numbers are guesses: 9-12 m long half, 0.5-0.65 of that across, centre within 0.3 of the pond's
        // half axes from its middle (the ice check measures the bare part: >= ~60 m2 wanted)
        Vector2 bareC; float bareA = -1f, bareB;
        public Vector2 PondBareWorld { get { if (waters.Count == 0 || waters[0].Kind != WaterKind.Pond) return new Vector2(float.NaN, float.NaN); PondBare(waters[0], waters[0].C); return bareC - SpawnM; } }
        float PondBare(Water w, Vector2 m)
        {
            if (bareA < 0f)
            {
                float c = Mathf.Cos(w.Rot), s = Mathf.Sin(w.Rot), u = (R(41) - 0.5f) * 0.6f * w.Rx, v = (R(42) - 0.5f) * 0.6f * w.Ry;
                bareC = w.C + new Vector2(u * c - v * s, u * s + v * c); float a = Mathf.Lerp(9f, 12f, R(43)); bareB = a * Mathf.Lerp(0.5f, 0.65f, R(44)); bareA = a; // set last (page workers read it)
            }
            var d = m - bareC; float al = Vector2.Dot(d, Up) / bareA, ac = (d.x * -Up.y + d.y * Up.x) / bareB;
            if (al * al + ac * ac > 2.5f) return 0f;
            float ang = Mathf.Atan2(ac, al), wob = 1f + 0.5f * Noise.Fbm(Seed + 97, Mathf.Cos(ang) * 1.5f, Mathf.Sin(ang) * 1.5f, 1f, 2) + 0.3f * Noise.Fbm(Seed + 98, m.x, m.y, 1f / 3f, 2);
            float rr = Mathf.Sqrt(al * al + ac * ac) / Mathf.Max(0.4f, wob);
            return 1f - Mathf.SmoothStep(0f, 1f, (rr - 0.85f) / 0.2f);
        }
        void Boxed(Water w, float r) { r += w.Bank + 4f; w.Box = new Rect(w.C.x - r, w.C.y - r, 2f * r, 2f * r); }

        // ---- distance to the river and the creeks: the coarse nearest-point map, then exact to the line pieces round it ----
        float DistRiver(float x, float z) { if (net != null) { NetNearest(x, z, out _, out float d); return d; } return DistLine(river, null, nearRiver, dRiverC, x, z); }
        float DistCreek(float x, float z) => DistLine(creek, creekOf, nearCreek, dCreekC, x, z);
        float DistLine(IList<Vector2> pts, List<int> of, int[] near, float[] dC, float x, float z)
        {
            if (near == null || pts.Count < 2) return 1e9f;
            float fi = (x - o.x) / Cell - 0.5f, fj = (z - o.y) / Cell - 0.5f; int i = Mathf.FloorToInt(fi), j = Mathf.FloorToInt(fj);
            if (i < 0 || j < 0 || i >= N - 1 || j >= N - 1) return 1e9f;
            int n = j * N + i;
            float approx = Mathf.Min(Mathf.Min(dC[n], dC[n + 1]), Mathf.Min(dC[n + N], dC[n + N + 1]));
            if (approx > 60f) return approx;
            int lo = int.MaxValue, hi = -1;
            for (int q = 0; q < 4; q++) { int k = near[n + (q & 1) + (q >> 1) * N]; if (k < 0) continue; lo = Mathf.Min(lo, k); hi = Mathf.Max(hi, k); }
            if (hi < 0) return approx;
            if (hi - lo > 40) { lo = Mathf.Max(0, lo); hi = Mathf.Min(pts.Count - 1, lo + 40); }
            lo = Mathf.Max(0, lo - 3); hi = Mathf.Min(pts.Count - 1, hi + 3);
            var p = new Vector2(x, z); float best = 1e9f;
            for (int k = lo; k < hi; k++)
            {
                if (of != null && of[k] != of[k + 1]) continue;
                best = Mathf.Min(best, SegDist(p, pts[k], pts[k + 1]));
            }
            return best;
        }
        static float SegDist(Vector2 p, Vector2 a, Vector2 b)
        {
            var ab = b - a; float l = ab.sqrMagnitude; float t = l > 1e-6f ? Mathf.Clamp01(Vector2.Dot(p - a, ab) / l) : 0f;
            return (p - (a + ab * t)).magnitude;
        }
        // nearest site per coarse cell (two sweeps passing the neighbour's site on): the site index and the distance, m
        int[] Nearest(Vector2[] sites, out float[] dist)
        {
            var near = new int[N * N]; dist = new float[N * N];
            for (int k = 0; k < near.Length; k++) { near[k] = -1; dist[k] = 1e9f; }
            for (int k = 0; k < sites.Length; k++)
            {
                int i = Mathf.FloorToInt((sites[k].x - o.x) / Cell), j = Mathf.FloorToInt((sites[k].y - o.y) / Cell);
                if (i < 0 || j < 0 || i >= N || j >= N) continue;
                int n = j * N + i; float d = (CellM(i, j) - sites[k]).magnitude; if (d < dist[n]) { dist[n] = d; near[n] = k; }
            }
            var dd = dist;
            void Try(int i, int j, int ni, int nj)
            {
                if (ni < 0 || nj < 0 || ni >= N || nj >= N) return;
                int s = near[nj * N + ni]; if (s < 0) return;
                int n = j * N + i; float d = (CellM(i, j) - sites[s]).magnitude; if (d < dd[n]) { dd[n] = d; near[n] = s; }
            }
            for (int j = 0; j < N; j++) for (int i = 0; i < N; i++) { Try(i, j, i - 1, j); Try(i, j, i, j - 1); Try(i, j, i - 1, j - 1); Try(i, j, i + 1, j - 1); }
            for (int j = N - 1; j >= 0; j--) for (int i = N - 1; i >= 0; i--) { Try(i, j, i + 1, j); Try(i, j, i, j + 1); Try(i, j, i + 1, j + 1); Try(i, j, i - 1, j + 1); }
            return near;
        }
        float SlopeCell(int i, int j)
        {
            int il = Mathf.Max(0, i - 1), ir = Mathf.Min(N - 1, i + 1), jb = Mathf.Max(0, j - 1), jf = Mathf.Min(N - 1, j + 1);
            float gx = (hC[j * N + ir] - hC[j * N + il]) / ((ir - il) * Cell), gz = (hC[jf * N + i] - hC[jb * N + i]) / ((jf - jb) * Cell);
            return Mathf.Atan(Mathf.Sqrt(gx * gx + gz * gz)) * Mathf.Rad2Deg;
        }

        // ---- pointwise, world metres (the spawn is (0, 0)) ----
        public float Height(float x, float z) => HeightM(x + SpawnM.x, z + SpawnM.y);
        // the open water's level here, or GroundData.NoWater
        public float WaterLevel(float x, float z) => WaterLevelM(x + SpawnM.x, z + SpawnM.y, out _, out _, out _);
        public float WaterLevel(float x, float z, out float iceM, out float snowShare)
        {
            float mx = x + SpawnM.x, mz = z + SpawnM.y, wl = WaterLevelM(mx, mz, out _, out iceM, out snowShare);
            // VALLEY-NATURAL-1: a snow lip, not a wall: on land by water the born snow thins to none at the waterline (over shoreLipH of rise)
            float near = wl != GroundData.NoWater ? wl : ShoreLevelM(mx, mz);
            if (near == GroundData.NoWater || S.shoreLipH <= 0f) return wl;
            float h = HeightM(mx, mz); if (wl != GroundData.NoWater && wl > h) return wl;
            iceM = 0f; snowShare = Smooth(0f, S.shoreLipH, h - near); return wl;
        }
        // the level of a water body whose bank this is (just past its shore), or NoWater
        float ShoreLevelM(float x, float z)
        {
            var m = new Vector2(x, z);
            foreach (var w in waters) { if (!w.Box.Contains(m)) continue; Shape(w, m, out float q); if (q < 1f + (w.Bank + 4f) / Mathf.Max(0.5f, w.QM)) return w.Level; }
            if (net != null) return NetShoreLevel(m);
            float u = U(m); if (u <= S.riverTopU && u >= S.riverEndU && DistRiver(x, z) < S.channelFlatM + 20f) return RiverLevelU(u);
            return GroundData.NoWater;
        }
        // the river's line (world metres) and its water level at point k (the stand-in sheet)
        public int RiverPoints => river.Length;
        public Vector2 RiverWorld(int k) => river[k] - SpawnM;
        public float RiverLevelAt(int k) => net != null ? rLevel[k] - S.channelDepth + S.riverDepth : RiverLevelU(RiverU(k, river.Length - 1));
        // VALLEY-NET-1: the net's rivers are many lines in one list: no strip from the end of one to the start of the next
        public bool RiverBreak(int k) => lineOf != null && k + 1 < lineOf.Count && lineOf[k] != lineOf[k + 1];
        public bool RiverIce(float x, float z) => DistRiver(x + SpawnM.x, z + SpawnM.y) < S.channelFlatM;
        // POINT-1: the nearest water. On dry land: rings round the point on Wet (arcs <= 2 m; 1 m apart within 8 m, then 2 m, then
        // halved to 0.25 m), started at the nearer of the lines' bound (net: the nearest wet line point less its full wet reach;
        // hand-built: the river less its) and the still waters' boxes: most land returns at once. POINT-2: the edge is Wet's own,
        // so the sign flips exactly where the water is drawn. In the water: rings out to the first dry point (negative).
        // WATER-W (Lead 12-17, for the item placer): is any water within reach of a world point? WaterNear's own stages and tests,
        // so the same answer as WaterNear(x, z, reach).Water != None, but it stops at the first water found, skips a stage whose
        // bound is past the reach and does none of WaterNear's after-work (surface, flow, bend)
        public bool WaterWithin(float x, float z, float reach)
        {
            var m = new Vector2(x + SpawnM.x, z + SpawnM.y);
            if (Wet(m)) return true;
            float best = reach;
            if (net != null)
            {
                int k = NearestWetLine(m, out float d);
                if (k >= 0 && d - WetReach(k) - 1f < best)
                {
                    float e = MarchTo(m, Foot(m, k), Mathf.Max(0f, d - WetReach(k) - 1f), out _);
                    if (e < best) return true;
                    if (e > 0.25f && e <= NearRingM) { float rr = NearRings(m, e, out var qr); if (rr < best && NearestWetLine(qr, out _) >= 0) return true; }
                }
                if (InJunction(m)) { float r = RingOut(m, 0.5f, best + 1f, Wet, out var qj); if (r < best && NearestWetLine(qj, out _) >= 0) return true; }
            }
            else if (river != null && river.Length > 1)
            {
                int k = NearestRiverIndex(m); float d = (river[k] - m).magnitude;
                if (d - S.channelFlatM - 7f < best && MarchTo(m, Foot(m, k), Mathf.Max(0f, d - S.channelFlatM - 7f), out _) < best) return true;
            }
            float bound = float.MaxValue;
            foreach (var w in waters)
            {
                var b = w.Box; float dx = Mathf.Max(0f, Mathf.Max(b.xMin - m.x, m.x - b.xMax)), dz = Mathf.Max(0f, Mathf.Max(b.yMin - m.y, m.y - b.yMax));
                if (dx >= best || dz >= best) continue; float bd = Mathf.Sqrt(dx * dx + dz * dz);
                if (bd <= 0f) { Shape(w, m, out float q); bd = Mathf.Max(0f, (q - 1f) * w.QM * EdgeSafe - 2f); }
                bound = Mathf.Min(bound, bd);
            }
            if (bound < best) { float r = RingOut(m, Mathf.Max(1f, bound), best, StillWet, out var q); if (r < best && WaterKindAt(q) != PointWater.None) return true; }
            return false;
        }
        public const float BendRefM = 30f;  // (guess) a bend this tight or tighter is strength 1; past ~200 m radius it reads straight
        public void WaterNear(float x, float z, float maxM, ref PointInfo p)
        {
            var m = new Vector2(x + SpawnM.x, z + SpawnM.y); Vector2 at = m; int line = -1; p.Water = PointWater.None; p.WaterDist = maxM; p.Rapids = false;
            if (Wet(m))
            {
                p.Water = WaterKindAt(m);
                int kw = p.Water == PointWater.River || p.Water == PointWater.Creek ? (net != null ? NearestWetLine(m, out _) : NearestRiverIndex(m)) : -1;
                if (kw >= 0 && river.Length > 1)
                {
                    // running water: the nearest bank lies across the stream; march both ways along the line's normal
                    var tg = net != null ? rTan[kw] : (river[Mathf.Min(kw + 1, river.Length - 1)] - river[Mathf.Max(kw - 1, 0)]).normalized; var nrm = new Vector2(-tg.y, tg.x);
                    p.WaterDist = -Mathf.Min(Across(m, nrm, maxM), Across(m, -nrm, maxM));
                }
                else p.WaterDist = -RingOut(m, StillInside(m), maxM, q => !Wet(q), out _);
            }
            else
            {
                float best = maxM;
                if (net != null)
                {
                    // the nearest line point that carries water (its own grid: the nearest line may be a dry ravine)
                    // POINT-2 (Coder 2, 12-15): the line's water reaches past its flat (WetAt's reach, thinned by HANG-1): the edge is
                    // marched on Wet (the one test the water is drawn by) along the way to the line, from just short of the full reach
                    int k = NearestWetLine(m, out float d);
                    if (k >= 0 && d - WetReach(k) - 1f < best)
                    {
                        float e = MarchTo(m, Foot(m, k), Mathf.Max(0f, d - WetReach(k) - 1f), out var q); int ke = k;
                        // LAND-W (12-16): near the shore, water off to the side (past the fanned rays: a bend, a wet pocket of the bank)
                        // can be nearer than the way to the foot: full rings out to the marched edge (as few as the edge is near)
                        if (e > 0.25f && e <= NearRingM) { float rr = NearRings(m, e, out var qr); if (rr < e) { int kr = NearestWetLine(qr, out _); if (kr >= 0) { e = rr; q = qr; ke = kr; } } }
                        if (e < best) { best = e; line = ke; at = q; p.Water = rKind[ke] == 0 ? PointWater.River : PointWater.Creek; }
                    }
                    // SHORE-2: in a junction's disc the rounded water may lie off the way to the line's foot: rings out on Wet
                    if (InJunction(m))
                    {
                        float r = RingOut(m, 0.5f, best + 1f, Wet, out var qj);
                        if (r < best) { int kj = NearestWetLine(qj, out _); if (kj >= 0) { best = r; line = kj; at = qj; p.Water = rKind[kj] == 0 ? PointWater.River : PointWater.Creek; } }
                    }
                }
                else if (river != null && river.Length > 1)
                {
                    int k = NearestRiverIndex(m); float d = (river[k] - m).magnitude;
                    if (d - S.channelFlatM - 7f < best)
                    {
                        float e = MarchTo(m, Foot(m, k), Mathf.Max(0f, d - S.channelFlatM - 7f), out var q);
                        if (e < best) { best = e; line = k; at = q; p.Water = PointWater.River; }
                    }
                }
                float bound = float.MaxValue;
                foreach (var w in waters)
                {
                    var b = w.Box; float dx = Mathf.Max(0f, Mathf.Max(b.xMin - m.x, m.x - b.xMax)), dz = Mathf.Max(0f, Mathf.Max(b.yMin - m.y, m.y - b.yMax));
                    float bd = Mathf.Sqrt(dx * dx + dz * dz);
                    // inside the box: the shape's own measure (q = 1 at the full outline) gives a start for the rings
                    if (bd <= 0f) { Shape(w, m, out float q); bd = Mathf.Max(0f, (q - 1f) * w.QM * EdgeSafe - 2f); }
                    bound = Mathf.Min(bound, bd);
                }
                if (bound < best)
                {
                    float r = RingOut(m, Mathf.Max(1f, bound), best, StillWet, out var q);
                    if (r < best) { best = r; at = q; p.Water = WaterKindAt(q); line = -1; }
                }
                p.WaterDist = best; if (p.Water == PointWater.None) return;
            }
            p.Running = p.Water == PointWater.River || p.Water == PointWater.Creek;
            if (p.Running && line < 0) line = net != null ? NearestWetLine(at, out _) : NearestRiverIndex(at);
            p.WaterSurface = WaterLevelM(at.x, at.y, out _, out _, out _);
            if (p.Running && line >= 0)
            {
                if (p.WaterSurface == GroundData.NoWater) p.WaterSurface = net != null ? LineLevel(line, at) - rCarve[line] + rWet[line] : RiverLevelAt(line);
                LineBend(line, m, out p.Bend, out p.BendStrength); p.StreamSlope = LineSlope(line); p.Rapids = net != null && rRapid[line];
            }
            if (p.WaterSurface == GroundData.NoWater) p.WaterSurface = float.NaN;
        }
        // the first radius from start whose ring hits: 1 m steps to 8 m, then 2 m, then halved down to 0.25 m between the last miss and
        // the hit. When the start ring already hits it steps back in first (a start past the edge costs rings, never a wrong answer).
        // max when none hits. (Water narrower than a step between two rings can be stepped over: the lines are found by their own grid.)
        const float NearRingM = 4f; // LAND-W: the shore distance up to which a point call also rings out on Wet (items, banks)
        // LAND-W: rings every 0.25 m (samples 0.25 m apart) out to 'max': the first wet one, halved to ~3 cm; max if none
        float NearRings(Vector2 m, float max, out Vector2 q)
        {
            q = m; float lo = 0f;
            for (float r = 0.25f; r < max; r += 0.25f)
            {
                if (!Ring(m, r, Wet, out var qh)) { lo = r; continue; }
                q = qh; for (int s = 0; s < 3; s++) { float mid = 0.5f * (lo + r); if (Ring(m, mid, Wet, out var qm)) { r = mid; q = qm; } else lo = mid; }
                return Mathf.Max(0.25f, r);
            }
            return max;
        }
        float RingOut(Vector2 m, float start, float max, System.Func<Vector2, bool> hit, out Vector2 q)
        {
            float r = Mathf.Max(0.5f, start), lo = 0f; q = m;
            if (r > 0.5f && Ring(m, r, hit, out q))
            {
                lo = r;
                while (lo > 0.5f) { lo = Mathf.Max(0.5f, lo - (lo <= 8f ? 1f : 2f)); if (!Ring(m, lo, hit, out var qb)) break; r = lo; q = qb; }
                if (r <= 0.5f) return 0.5f;
            }
            else
            {
                for (; ; r += r < 8f ? 1f : 2f)
                {
                    if (r >= max) { q = m; return max; }
                    if (Ring(m, r, hit, out q)) break; lo = r;
                }
            }
            for (int s = 0; s < 4 && r - lo > 0.25f; s++) { float mid = 0.5f * (lo + r); if (Ring(m, mid, hit, out var qm)) { r = mid; q = qm; } else lo = mid; }
            return r;
        }
        // POINT-2: the nearest point of line k's pieces round point k (+-2), map metres
        Vector2 Foot(Vector2 m, int k)
        {
            var best = river[k]; float bd = (best - m).sqrMagnitude;
            for (int kk = Mathf.Max(0, k - 2); kk < Mathf.Min(river.Length - 1, k + 2); kk++)
            {
                if (RiverBreak(kk)) continue; var a = river[kk]; var ab = river[kk + 1] - a; float t = Mathf.Clamp01(Vector2.Dot(m - a, ab) / Mathf.Max(1e-6f, ab.sqrMagnitude));
                var f = a + ab * t; float dd = (f - m).sqrMagnitude; if (dd < bd) { bd = dd; best = f; }
            }
            return best;
        }
        // POINT-2: from dry m toward the line's foot f, from 'from' metres on: the first wet ground (0.5 m steps, halved to ~6 cm);
        // past the foot (the water thinned away there) the plain distance to the foot
        float MarchTo(Vector2 m, Vector2 f, float from, out Vector2 q)
        {
            var dv = f - m; float len = dv.magnitude; q = f; if (len < 1e-4f) return 0.5f; var dir = dv / len;
            float r = Ray(m, dir, Mathf.Min(from, len), len, out q);
            // a shore that bends, or a wider stretch beside, can be nearer than the way to the foot: four more rays fanned round it
            // (25 and 50 degrees each side), each only up to the best so far
            foreach (float a in new[] { 0.44f, -0.44f, 0.87f, -0.87f })
            {
                float c = Mathf.Cos(a), s = Mathf.Sin(a); var d2 = new Vector2(dir.x * c - dir.y * s, dir.x * s + dir.y * c);
                float r2 = Ray(m, d2, Mathf.Max(0f, Mathf.Min(from, r - 6f)), r, out var q2); if (r2 < r) { r = r2; q = q2; }
            }
            return Mathf.Max(0.5f, r);
        }
        // along dir from 'from' to 'max': the first wet ground (0.5 m steps, halved to ~6 cm), max if none
        float Ray(Vector2 m, Vector2 dir, float from, float max, out Vector2 q)
        {
            float lo = from, r = from;
            for (; ; r += 0.5f) { if (r >= max) { q = m + dir * max; return max; } if (Wet(m + dir * r)) break; lo = r; }
            for (int s = 0; s < 3 && r - lo > 0.07f; s++) { float mid = 0.5f * (lo + r); if (Wet(m + dir * mid)) r = mid; else lo = mid; }
            q = m + dir * r; return r;
        }
        // from a wet point along dir: how far to the first dry ground (1 m steps, then halved to 0.25 m), max if none
        float Across(Vector2 m, Vector2 dir, float max)
        {
            float lo = 0f, r = 1f;
            for (; ; r += 1f) { if (r >= max) return max; if (!Wet(m + dir * r)) break; lo = r; }
            for (int s = 0; s < 2; s++) { float mid = 0.5f * (lo + r); if (!Wet(m + dir * mid)) r = mid; else lo = mid; }
            return r;
        }
        // NET: the line points that carry water, their own nearest grid (lazy, built once on first use; read-only after)
        int[] nearWet, wetIndex; float[] dWetC; readonly object wetLock = new object();
        int NearestWetLine(Vector2 m, out float d)
        {
            d = 1e9f; if (net == null) return -1;
            if (nearWet == null) lock (wetLock) if (nearWet == null)
            {
                var sites = new List<Vector2>(); var idx = new List<int>();
                for (int k = 0; k < river.Length; k++) if (rWet[k] > 0.05f && rRav[k] < 0.5f && !rFall[k]) { sites.Add(river[k]); idx.Add(k); }
                var g = Nearest(sites.ToArray(), out var dc); wetIndex = idx.ToArray(); dWetC = dc; nearWet = g;
            }
            int i = Mathf.FloorToInt((m.x - o.x) / Cell), j = Mathf.FloorToInt((m.y - o.y) / Cell);
            if (i < 0 || j < 0 || i >= N || j >= N) return -1;
            int s = nearWet[j * N + i]; if (s < 0) return -1;
            // the grid's site is the nearest to the cell's middle: the exact nearest piece round it (+-4 points, the same line)
            int k0 = wetIndex[s], kb = k0; d = (river[k0] - m).magnitude;
            for (int kk = Mathf.Max(0, k0 - 4); kk < Mathf.Min(river.Length - 1, k0 + 4); kk++)
            {
                if (RiverBreak(kk)) continue; var a = river[kk]; var ab = river[kk + 1] - a; float tt = Mathf.Clamp01(Vector2.Dot(m - a, ab) / Mathf.Max(1e-6f, ab.sqrMagnitude));
                float dd = (a + ab * tt - m).magnitude; if (dd < d) { d = dd; kb = tt < 0.5f ? kk : kk + 1; }
            }
            return kb;
        }
        // the shape's q runs 0 at the middle to 1 at the full outline over QM metres; the ragged outline and the bed keep the real
        // edge near this share of it (a start for the rings only: RingOut steps back if it starts past the edge)
        const float EdgeSafe = 0.8f;
        // inside a still water: a start for the way out (0 if not inside one)
        float StillInside(Vector2 m)
        {
            float best = 0f;
            foreach (var w in waters) { if (!w.Box.Contains(m)) continue; if (Shape(w, m, out float q) > 0.02f) best = Mathf.Max(best, (1f - q) * w.QM * EdgeSafe - 2f); }
            return best;
        }
        bool Ring(Vector2 m, float r, System.Func<Vector2, bool> hit, out Vector2 q)
        {
            // LAND-W (12-16): within 4 m, samples 0.25 m apart (a thin wet tongue of the bank slipped between 16 samples); 2 m apart further out
            int n = Mathf.Max(16, Mathf.CeilToInt(6.283f * r / (r < 4f ? 0.25f : 2f))); float a0 = Hash01(m) * 6.283f;
            for (int s = 0; s < n; s++) { float a = a0 + s * 6.283f / n; q = m + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r; if (hit(q)) return true; }
            q = m; return false;
        }
        bool StillWet(Vector2 q)
        {
            foreach (var w in waters) if (w.Box.Contains(q) && Shape(w, q, out _) > 0.02f && w.Level > HeightM(q.x, q.y)) return true;
            return false;
        }
        int NearestRiverIndex(Vector2 m) { int bk = 0; float bd = float.MaxValue; for (int k = 0; k < river.Length; k++) { float d = (river[k] - m).sqrMagnitude; if (d < bd) { bd = d; bk = k; } } return bk; }
        int NearestNetIndex(Vector2 m) { NetNearest(m.x, m.y, out int k, out _); return k; }
        // the line's turn round point k (+-5 points, the same piece only): signed curvature from the two half tangents; the point's
        // side of the line against the side the bend's centre is on
        void LineBend(int k, Vector2 m, out BendSide side, out float strength)
        {
            int a = k, b = k;
            for (int s = 1; s <= 5 && a - 1 >= 0 && !RiverBreak(a - 1); s++) a--;
            for (int s = 1; s <= 5 && b + 1 < river.Length && !RiverBreak(b); s++) b++;
            side = BendSide.None; strength = 0f; if (b - a < 2) return;
            // at a piece's end the window slides inward: the turn is read round its middle point
            int c = a == k || b == k ? (a + b) / 2 : k;
            Vector2 ta = river[c] - river[a], tb = river[b] - river[c]; float la = ta.magnitude, lb = tb.magnitude; if (la < 0.1f || lb < 0.1f) return;
            ta /= la; tb /= lb; float turn = ta.x * tb.y - ta.y * tb.x, ang = Mathf.Asin(Mathf.Clamp(turn, -1f, 1f)), curv = ang / (0.5f * (la + lb));
            strength = Mathf.Clamp01(Mathf.Abs(curv) * BendRefM);
            if (strength < 0.15f) { side = BendSide.Straight; return; }
            var t = river[b] - river[a]; var d = m - river[k]; float pside = t.x * d.y - t.y * d.x;
            side = pside * turn > 0f ? BendSide.Inside : BendSide.Outside;
        }
        float LineSlope(int k)
        {
            if (net != null) return Mathf.Max(0f, rSlope[k]);
            int a = Mathf.Max(0, k - 5), b = Mathf.Min(river.Length - 1, k + 5); if (b <= a) return 0f;
            return Mathf.Max(0f, (RiverLevelAt(a) - RiverLevelAt(b)) / Mathf.Max(1f, (river[b] - river[a]).magnitude));
        }
        static float Hash01(Vector2 m) => Mathf.Repeat(Mathf.Sin(m.x * 12.9898f + m.y * 78.233f) * 43758.547f, 1f);
        bool Wet(Vector2 m) => WaterLevelM(m.x, m.y, out _, out _, out _) > HeightM(m.x, m.y);
        float maxChannelHalf = -1f;
        float MaxChannelHalf()
        {
            if (maxChannelHalf >= 0f) return maxChannelHalf;
            float r = S.channelFlatM; if (rHalf != null) foreach (float h in rHalf) r = Mathf.Max(r, h);
            maxChannelHalf = r + 6f; return maxChannelHalf;
        }
        PointWater WaterKindAt(Vector2 m)
        {
            foreach (var w in waters)
            {
                if (!w.Box.Contains(m) || Shape(w, m, out _) <= 0.02f) continue;
                return w.Kind == WaterKind.Pond ? PointWater.Pond : w.Kind == WaterKind.Oxbow ? PointWater.Oxbow : w.Kind == WaterKind.Beaver ? PointWater.Beaver : PointWater.Lake;
            }
            if (net != null) { NetNearest(m.x, m.y, out int k, out float dr); if (!WetAt(k, dr)) k = NetNearestWet(m, out _); return k >= 0 && rKind[k] == 0 ? PointWater.River : PointWater.Creek; }
            return PointWater.River;
        }
        // WATER-1 step B: how the water moves here, m/s (world x, z). A river: 14 times the root of its slope down its line, slower toward the
        // banks. A lake, a pond: still, but for the last of a river's push past its mouth. The place itself is not asked for water: the caller is in it
        public Vector2 Flow(float x, float z)
        {
            if (net == null || river == null || river.Length < 2) return Vector2.zero;
            var m = new Vector2(x + SpawnM.x, z + SpawnM.y); var ws = WaterSettings.Live; float die = 1f; var at = m;
            foreach (var w in waters) if (w.Box.Contains(m) && Shape(w, m, out _) > 0.02f)
            {
                float d2 = float.MaxValue; foreach (var p in mouths) { float q = (p - m).sqrMagnitude; if (q < d2) { d2 = q; at = p; } }
                die = 1f - Mathf.Sqrt(d2) / Mathf.Max(0.1f, ws.mouthM); if (die <= 0f) return Vector2.zero; break;
            }
            int k = NearestWetLine(at, out float d); if (k < 0) return Vector2.zero; float reach = Mathf.Max(0.5f, WetReach(k));
            if (die < 1f) d = Mathf.Abs(Vector2.Dot(m - at, new Vector2(-rTan[k].y, rTan[k].x))); if (d > reach + 4f) return Vector2.zero; // (junction pools reach a little past the lines)
            float mid = Mathf.Clamp(ws.flowK * Mathf.Sqrt(Mathf.Max(0f, rSlope[k])), ws.flowMin, ws.flowMax);
            return rTan[k] * (mid * Mathf.Lerp(1f, ws.flowEdge, Mathf.SmoothStep(0f, 1f, d / reach)) * die);
        }
        // WATER-1 step B, read-outs: every metre of running water on this land by its depth (mid-stream, on the drawn level), open or frozen, and by its flow
        public string RiverCount(WaterSettings ws, float height)
        {
            if (net == null || river == null) return "no river net"; float[] at = { 0f, ws.knee * height, ws.waist * height, ws.swimFrom * height, 99f }; var open = new float[4]; var ice = new float[4]; var fast = new float[4]; float deepest = 0f, still = 0f;
            for (int k = 0; k + 1 < river.Length; k++)
            {
                if (RiverBreak(k) || rWet[k] <= 0.05f || rRav[k] >= 0.5f || rFall[k]) continue; var m = river[k]; float ds = (river[k + 1] - m).magnitude; bool lake = false; foreach (var w in waters) if (w.Box.Contains(m) && Shape(w, m, out _) > 0.02f) { lake = true; break; }
                if (lake) { still += ds; continue; } float d = WaterLevelM(m.x, m.y, out _, out float iceM, out _) - HeightM(m.x, m.y); if (d <= 0f) continue;
                int c = d < at[1] ? 0 : d < at[2] ? 1 : d < at[3] ? 2 : 3; if (iceM >= GroundData.MinWalkIce) { ice[c] += ds; continue; } open[c] += ds; deepest = Mathf.Max(deepest, d); if (Flow(m.x - SpawnM.x, m.y - SpawnM.y).magnitude >= ws.sweepMs) fast[c] += ds;
            }
            string s = ""; string[] n = { "to the knee", "knee to waist", "waist to chest", "over the chest" }; for (int c = 0; c < 4; c++) s += $"{n[c]} ({at[c]:0.00} m on): open {open[c]:0} m, of it {fast[c]:0} m at {ws.sweepMs:0.0} m/s or more; under ice {ice[c]:0} m | ";
            return s + $"deepest open {deepest:0.00} m; through lakes {still:0} m";
        }
        // WATER-1 step B, a read-out: the river's own line from the wet point nearest to a world place, back and on down it, with the drawn level at each point (L = in a lake). rise = the most the level climbs downstream between two points of the river itself, lakes left out
        public string LineRound(Vector2 near, int back, int on, out float rise)
        {
            rise = 0f; if (net == null) return "no river net"; int k0 = NearestWetLine(near + SpawnM, out _); if (k0 < 0) return "no wet line"; string s = $"line {lineOf[k0]}:"; float was = GroundData.NoWater;
            for (int k = Mathf.Max(0, k0 - back); k <= Mathf.Min(river.Length - 1, k0 + on); k++)
            {
                if (lineOf[k] != lineOf[k0]) continue; var m = river[k]; bool lake = false; foreach (var w in waters) if (w.Box.Contains(m) && Shape(w, m, out _) > 0.02f) { lake = true; break; }
                float l = WaterLevelM(m.x, m.y, out _, out _, out _); if (l != GroundData.NoWater) { if (was != GroundData.NoWater && !lake) rise = Mathf.Max(rise, l - was); was = l; }
                s += $" {(k == k0 ? "HERE " : "")}({m.x - SpawnM.x:0},{m.y - SpawnM.y:0}) {(l == GroundData.NoWater ? "dry" : l.ToString("0.00"))}{(lake ? "L" : "")}{(rFall[k] ? " fall" : rRapid[k] ? " rapid" : "")} slope {rSlope[k]:0.000};";
            }
            return s;
        }
        // WATER-1 step B, a read-out: the places where the drawn water climbs more than `over` metres downstream between two neighbouring points of a river line (a lake that stands higher than the river that feeds it)
        public string ClimbCount(float over)
        {
            if (net == null) return "no river net"; int n = 0, toLake = 0; float worst = 0f; string s = "";
            for (int k = 0; k + 1 < river.Length; k++)
            {
                if (RiverBreak(k)) continue; var a = river[k]; var b = river[k + 1]; float la = WaterLevelM(a.x, a.y, out _, out _, out _), lb = WaterLevelM(b.x, b.y, out _, out _, out _); if (la == GroundData.NoWater || lb == GroundData.NoWater || lb - la <= over) continue;
                bool lake = false; foreach (var w in waters) if (w.Box.Contains(b) && Shape(w, b, out _) > 0.02f) { lake = true; break; } n++; if (lake) toLake++; worst = Mathf.Max(worst, lb - la); if (n <= 12) s += $" ({b.x - SpawnM.x:0},{b.y - SpawnM.y:0}) +{lb - la:0.00}{(lake ? " into a lake" : "")};";
            }
            return $"{n} places, {toLake} of them into a lake, the worst {worst:0.00} m:{s}";
        }
        /// <summary>The open running water nearest to a world place that is at least this deep mid-stream and flows at least this fast; false = none on this land</summary>
        public bool FindRiver(Vector2 near, float minDeep, float minFlow, out Vector2 at, out float deep)
        {
            at = default; deep = 0f; float best = float.MaxValue; if (net == null) return false;
            for (int k = 0; k + 1 < river.Length; k++)
            {
                var p = river[k] - SpawnM; float d2 = (p - near).sqrMagnitude; if (d2 >= best || rWet[k] <= 0.05f || rRav[k] >= 0.5f || rFall[k]) continue; var m = river[k];
                float d = WaterLevelM(m.x, m.y, out _, out float iceM, out _) - HeightM(m.x, m.y); if (d < minDeep || iceM >= GroundData.MinWalkIce || Flow(p.x, p.y).magnitude < minFlow) continue; bool lake = false; foreach (var wt in waters) if (wt.Box.Contains(m) && Shape(wt, m, out _) > 0.02f) { lake = true; break; } if (lake) continue; best = d2; at = p; deep = d;
            }
            return best < float.MaxValue;
        }
        public float FloorAt(float x, float z) { var m = new Vector2(x + SpawnM.x, z + SpawnM.y); Frame(m, out _, out float fl); return fl; }
        public SubBiome Sub(float x, float z)
        {
            int i = Mathf.FloorToInt((x + SpawnM.x - o.x) / Cell), j = Mathf.FloorToInt((z + SpawnM.y - o.y) / Cell);
            if (i >= 1 && j >= 1 && i < N - 2 && j < N - 2) return SubSmooth(x + SpawnM.x, z + SpawnM.y, i, j);
            if (i >= 0 && j >= 0 && i < N && j < N) return (SubBiome)subC[j * N + i];
            var m = new Vector2(x + SpawnM.x, z + SpawnM.y); if (net != null) return NetSubFar(m);
            return Mathf.Abs(V(m)) > Wf(U(m)) + 20f ? SubBiome.Side : SubBiome.Burned;
        }
        // B2: the patch edges from a smoothed outline (the 4 m cells read as stair steps): inside a patch its cell; near an edge the 4
        // cells round the point vote by their bilinear weights, the point wobbled up to 0.6 of a cell so a long edge does not run straight
        SubBiome SubSmooth(float mx, float mz, int i, int j)
        {
            byte c0 = subC[j * N + i]; bool same = true;
            for (int b = -1; b <= 1 && same; b++) for (int a = -1; a <= 1; a++) if (subC[(j + b) * N + i + a] != c0) { same = false; break; }
            if (same) return (SubBiome)c0;
            float fi = (mx - o.x) / Cell - 0.5f + 0.6f * Noise.Fbm(Seed + 87, mx, mz, 1f / 9f, 2), fj = (mz - o.y) / Cell - 0.5f + 0.6f * Noise.Fbm(Seed + 88, mx, mz, 1f / 9f, 2);
            int ii = Mathf.Clamp(Mathf.FloorToInt(fi), 0, N - 2), jj = Mathf.Clamp(Mathf.FloorToInt(fj), 0, N - 2); float fx = Mathf.Clamp01(fi - ii), fz = Mathf.Clamp01(fj - jj);
            byte ka = subC[jj * N + ii], kb = subC[jj * N + ii + 1], kc = subC[(jj + 1) * N + ii], kd = subC[(jj + 1) * N + ii + 1];
            float wa = (1f - fx) * (1f - fz), wb = fx * (1f - fz), wc = (1f - fx) * fz, wd = fx * fz;
            byte best = ka; float bw = -1f;
            Vote(ka); Vote(kb); Vote(kc); Vote(kd);
            return (SubBiome)best;
            void Vote(byte k)
            {
                float s = (ka == k ? wa : 0f) + (kb == k ? wb : 0f) + (kc == k ? wc : 0f) + (kd == k ? wd : 0f);
                if (s > bw) { bw = s; best = k; }
            }
        }
        // the wind field: the way the air goes here (unit, xz) times a strength share (1 = the open floor). Down the valley line
        // near the floor, blended to the regional bearing up high; stronger with height, weaker in sheltered sub-biomes.
        public Vector2 Wind(float x, float z, out float share)
        {
            var m = new Vector2(x + SpawnM.x, z + SpawnM.y); Frame(m, out _, out float fl); float above = Mathf.Max(0f, HeightM(m.x, m.y) - fl);
            var down = net != null ? NetDown(m) : -Up; float rd = regionalDeg * Mathf.Deg2Rad; var reg = new Vector2(Mathf.Sin(rd), Mathf.Cos(rd));
            // down the valley: the end of the valley axis nearest the regional wind (the air comes in from the regional side); the net's
            // valleys run their own way (the air drains down them)
            if (net == null && Vector2.Dot(down, reg) < 0f) down = -down;
            float k = Smooth(0f, Mathf.Max(1f, S.windBlendM), above);
            var dir = Vector2.Lerp(down, reg, k); if (dir.sqrMagnitude < 1e-6f) dir = reg; dir.Normalize();
            share = (1f + S.windGainPer100m * above / 100f) * WindShare(Sub(x, z));
            return dir;
        }
        public float RegionalWindDeg => regionalDeg;
        float WindShare(SubBiome b)
        {
            var w = S.subs;
            switch (b)
            {
                case SubBiome.River: return w.windRiver; case SubBiome.Water: return w.windWater; case SubBiome.Wet: return w.windWet;
                case SubBiome.Spruce: return w.windSpruce; case SubBiome.Open: return w.windOpen; case SubBiome.Side: return w.windSide;
                case SubBiome.Ravine: return w.windRavine; default: return w.windBurned;
            }
        }
        // the open water's outline for the stand-in surface: each body's box (world) and a test
        public int WaterBodies => waters.Count;
        public Rect WaterBox(int k) { var b = waters[k].Box; b.position -= SpawnM; return b; }
        public float WaterLevelOf(int k) => waters[k].Level;
        public bool WaterIceOf(int k) => waters[k].Ice;
        public bool RiverFrozen => S.riverIce; // some of it: the stand-in strip sits under the ice
        public float RiverHalfWidth => S.channelFlatM + 4f;
        public int RiverKindAt(int k) => net != null ? rKind[k] : 0; // B2: 0 the river, 1 a creek, 2 a dry ravine
        // B2: the strip's half width at river point k, and whether water shows there (creeks narrower; ravines and steep beds dry)
        public float RiverHalfWidthAt(int k) => net != null ? rHalf[k] + Mathf.Min(4f, rHalf[k]) : RiverHalfWidth;
        public bool RiverWetAt(int k) => net == null || (rWet[k] > 0.05f && rRav[k] < 0.5f && !rFall[k]);
        // why a net line point is dry (editor counts): 0 wet, 1 no water on it, 2 a ravine, 3 a fall (RAPIDS-1: steep but not a fall is wet)
        public int RiverDryWhy(int k) => net == null ? 0 : rWet[k] <= 0.05f ? 1 : rRav[k] >= 0.5f ? 2 : rFall[k] ? 3 : 0;
        public bool RiverRapidAt(int k) => net != null && rRapid[k];
        // RAPIDS-1 probe (editor): a line point's numbers: slope, rapid / fall, the bed level, the water level drawn and the ground on it
        public string RapidProbe(int k)
        {
            var m = river[k]; float hg = HeightM(m.x, m.y), wl = WaterLevelM(m.x, m.y, out _, out _, out _);
            return $"k {k} line {lineOf[k]} slope {rSlope[k]:0.000} rapid {rRapid[k]} fall {rFall[k]} narrow {rNarrow[k]:0.00} half {rHalf[k]:0.0} wet {rWet[k]:0.00} carve {rCarve[k]:0.00} rLevel {rLevel[k]:0.00} line lvl {LineLevel(k, m) - rCarve[k] + rWet[k]:0.00} ground {hg:0.00} water {(wl == GroundData.NoWater ? "none" : wl.ToString("0.00"))}";
        }
        public float RiverSlopeAt(int k) => net != null ? rSlope[k] : 0f;
        public bool RiverOpenAt(int k) => net == null || OpenPoint(k); // SHORE-3 tools: the line point's own open/frozen (no seam jitter)
        public float RiverWetReachAt(int k) => net != null ? WetReach(k) : RiverHalfWidthAt(k); // SHORE-2: the river surface's band
        // SHORE-2 (junction map, tools): at a world point, the nearest line, whether it carries water there, and the water and ground
        public void JunctionDebug(Vector2 world, out int line, out bool wet, out float dr, out float reach, out float level, out float ground)
        {
            var m = world + SpawnM; line = -1; wet = false; reach = 0f; level = GroundData.NoWater; ground = HeightM(m.x, m.y); dr = 1e9f;
            if (net == null) return; NetNearest(m.x, m.y, out int k, out dr); if (k < 0) return;
            line = lineOf[k]; wet = WetAt(k, dr); reach = WetReach(k); level = WaterLevelM(m.x, m.y, out _, out _, out _);
        }
        // SHORE-2: the line ends that join another line (its point nearest the end within 25 m), world metres
        public System.Collections.Generic.List<(Vector2 At, int EndK, int IntoK)> Junctions()
        {
            var r = new System.Collections.Generic.List<(Vector2, int, int)>(); if (net == null) return r;
            for (int k = 0; k < river.Length; k++)
            {
                bool first = k == 0 || lineOf[k - 1] != lineOf[k], last = k == river.Length - 1 || lineOf[k + 1] != lineOf[k]; if (!first && !last) continue;
                int bi = -1; float bd = 25f;
                for (int q = 0; q < river.Length; q++) { if (lineOf[q] == lineOf[k]) continue; float d = (river[q] - river[k]).magnitude; if (d < bd) { bd = d; bi = q; } }
                if (bi >= 0) r.Add((river[k] - SpawnM, k, bi));
            }
            return r;
        }
        public string Describe()
        {
            int[] c = new int[8]; foreach (var b in subC) c[b]++;
            float tot = subC.Length; string Sh(SubBiome b) => $"{b} {100f * c[(int)b] / tot:0}%";
            return $"valley seed {Seed}: axis {Mathf.Atan2(Up.x, Up.y) * Mathf.Rad2Deg:0} deg, {(waters.Count > 0 && waters[0].Kind == WaterKind.Pond ? $"pond {waters[0].Rx * 2f:0} x {waters[0].Ry * 2f:0} m" : "no pond")}, " +
                   $"{Oxbows.Count} oxbows, beaver {(float.IsNaN(Beaver.x) ? "none" : "yes")}, wind {regionalDeg:0} deg; map {N}x{N} at {Cell:0} m in {BuildMs:0} ms; " +
                   $"{Sh(SubBiome.Burned)}, {Sh(SubBiome.Side)}, {Sh(SubBiome.Spruce)}, {Sh(SubBiome.Open)}, {Sh(SubBiome.Wet)}, {Sh(SubBiome.River)}, {Sh(SubBiome.Ravine)}, {Sh(SubBiome.Water)}";
        }
    }
}
