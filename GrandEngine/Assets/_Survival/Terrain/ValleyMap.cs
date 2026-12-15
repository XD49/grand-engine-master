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
    public sealed class ValleyMap
    {
        public readonly int Seed;
        public readonly ValleyShape S;
        public readonly Vector2 Up;            // up the valley (unit, xz): from the pond toward the river's source
        public readonly Vector2 SpawnM;        // the spawn in map metres (world = map - SpawnM)
        public readonly Vector2 PondCentre, FirstIsland, Beaver;   // world
        public readonly List<Vector2> Oxbows = new List<Vector2>(); // world
        public float BuildMs { get; private set; }
        public float ShelterCut { get; private set; }

        readonly float ca, sa, pondU, pondV, sideHi, sideLo, regionalDeg;
        // the river and creek lines, map metres; creek point k belongs to creek creekOf[k]
        readonly Vector2[] river; readonly List<Vector2> creek = new List<Vector2>(); readonly List<int> creekOf = new List<int>();
        public IReadOnlyList<Vector2> RiverM => river;
        public IReadOnlyList<Vector2> CreekM => creek;

        // the coarse map: n x n cells of `cell` m from `o` (map metres)
        public readonly int N; public readonly float Cell; readonly Vector2 o;
        readonly int[] nearRiver, nearCreek, nearWater; readonly float[] dRiverC, dCreekC, dWaterC;
        readonly float[] hC; readonly byte[] subC;
        public SubBiome SubCell(int i, int j) => (SubBiome)subC[j * N + i];
        public float HeightCell(int i, int j) => hC[j * N + i];
        public Vector2 CellWorld(int i, int j) => o + new Vector2((i + 0.5f) * Cell, (j + 0.5f) * Cell) - SpawnM;

        // open water: the pond, the oxbows, the beaver pond
        enum WaterKind : byte { Pond, Oxbow, Beaver }
        sealed class Water
        {
            public WaterKind Kind; public Vector2 C; public float Rx, Ry, Rot, Level, Depth, Bank;
            public float QM => Kind == WaterKind.Pond ? Mathf.Min(Rx, Ry) : Kind == WaterKind.Oxbow ? Ry : Rx; // metres per unit of q
            public Vector2 Inner; public float OutR;   // oxbow: the bend's centre on the river, kept clear within OutR
            public Rect Box;
            public bool Ice;                            // BIOME-1: frozen over (walkable ice, snow on it) or open water
        }
        readonly List<Water> waters = new List<Water>();

        public ValleyMap(int seed, ValleyShape shape)
        {
            float t0 = Time.realtimeSinceStartup;
            Seed = seed; S = shape;
            float th = R(1) * Mathf.PI; ca = Mathf.Cos(th); sa = Mathf.Sin(th); Up = new Vector2(ca, sa);
            pondU = Mathf.Lerp(S.pondOffsetU.x, S.pondOffsetU.y, R(2)); pondV = Mathf.Lerp(S.pondOffsetV.x, S.pondOffsetV.y, R(3));
            sideHi = Mathf.Lerp(S.steepSide.x, S.steepSide.y, R(4)); sideLo = Mathf.Lerp(S.gentleSide.x, S.gentleSide.y, R(5));
            regionalDeg = S.regionalWindDeg >= 0f ? S.regionalWindDeg : R(6) * 360f;

            // the river: from riverTopU down through the pond (u = 0) and on to riverEndU, meandering inside the floor (BIOME-1: the Lead
            // 12-16, end to end: it feeds the pond and leaves it down the valley)
            int rn = Mathf.Max(20, Mathf.RoundToInt((S.riverTopU - S.riverEndU) / Mathf.Max(0.5f, S.riverStep)));
            river = new Vector2[rn + 1];
            float p1 = R(7) * 6f, p2 = R(8) * 6f;
            for (int k = 0; k <= rn; k++)
            {
                float u = RiverU(k, rn), env = Mathf.Clamp01(Mathf.Abs(u) / 60f);
                float v = (S.meanderShare * Wf(u) * Mathf.Sin(u / Mathf.Max(1f, S.meanderLength) + p1) + S.wiggleM * Mathf.Sin(u / Mathf.Max(1f, S.wiggleLength) + p2)) * env;
                river[k] = ToM(u, v);
            }
            // side creeks: from high on a wall down to the river (two up the valley, one below the pond)
            var cu = new List<float>();
            for (int c = 0; c < S.creeks; c++)
            {
                float u0 = 0f; int sgn = 1;
                for (int t = 0; t < 40; t++)
                {
                    u0 = c < 2 ? Mathf.Lerp(60f, 520f, R(100 + c * 50 + t)) : Mathf.Lerp(-300f, -60f, R(100 + c * 50 + t));
                    sgn = R(300 + c * 50 + t) < 0.5f ? -1 : 1;
                    bool ok = true; foreach (var x in cu) if (Mathf.Abs(u0 - x) <= 150f) ok = false;
                    if (ok) break;
                }
                cu.Add(u0);
                float wfi = Wf(u0), vtop = sgn * (wfi + S.creekStartBeyondFloor), vend = u0 > S.riverEndU ? RiverVAt(u0) : sgn * 30f;
                float us = u0; var rs = new System.Random(seed * 31 + c);
                for (int k = 0; k < 120; k++)
                {
                    float f = k / 119f; us += Gauss(rs) * 1.6f - 60f / 119f;
                    creek.Add(ToM(us, Mathf.Lerp(vtop, vend, f))); creekOf.Add(c);
                }
            }

            // the coarse map round the pond
            Cell = Mathf.Max(2f, S.mapCell); N = Mathf.Max(16, Mathf.RoundToInt(S.mapSize / Cell));
            var pc = ToM(0f, 0f); o = pc - new Vector2(N * Cell * 0.5f, N * Cell * 0.5f);
            nearRiver = Nearest(river, out dRiverC);
            nearCreek = Nearest(creek.ToArray(), out dCreekC);

            // the big pond (the spawn's), its level a little under the floor at its centre
            float prx = Mathf.Lerp(S.pondRadiusLong.x, S.pondRadiusLong.y, R(9)), pry = Mathf.Lerp(S.pondRadiusShort.x, S.pondRadiusShort.y, R(10)), prot = R(11) * Mathf.PI;
            var pond = new Water { Kind = WaterKind.Pond, C = pc, Rx = prx, Ry = pry, Rot = prot, Depth = S.pondDepth, Bank = S.bankM, Ice = S.pondIce };
            // its level from the valley without the river's channel (the river runs through it now), so the river leaves it at that level
            pond.Level = Base(pc.x, pc.y, out _, out _) - S.pondBelowFloor; pondLevel = pond.Level; Boxed(pond, Mathf.Max(prx, pry) * (1f + S.pondEdgeWobble)); waters.Add(pond);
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
            var sdir = new Vector2(Mathf.Cos(prot + 1.9f), Mathf.Sin(prot + 1.9f)); float shore = 1f;
            while (shore < 3f * Mathf.Max(prx, pry)) { Shape(pond, pc + sdir * shore, out float sq); if (sq >= 1f) break; shore += 0.5f; }
            SpawnM = pc + sdir * (shore + S.spawnFromShore);
            PondCentre = pc - SpawnM; Beaver = hasBeaver ? bp - SpawnM : new Vector2(float.NaN, float.NaN);
            for (int q = 0; q < Oxbows.Count; q++) Oxbows[q] -= SpawnM;
            var away = (SpawnM - pc).normalized; float ang = Mathf.Atan2(away.y, away.x) + (R(12) * 2f - 1f) * 0.9f;
            var firstM = SpawnM + S.subs.firstIslandM * new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)); FirstIsland = firstM - SpawnM;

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
                    float t = Mathf.Max(Mathf.Abs(V(m)) - Wf(U(m)), 0f);
                    shelter[n] = Noise.Fbm(Seed + 81, m.x, m.y, 1f / Mathf.Max(10f, sl.islandSize), 3) * 2.5f
                               + 0.9f * Mathf.Clamp01(1f - dWaterC[n] / 80f) + (t < 40f ? 1.1f * Mathf.Clamp01(1f - dCreekC[n] / 60f) : 0f)
                               + 2.4f * Mathf.Exp(-Sq((m - firstM).magnitude / 26f));
                }
            });
            // the cut is taken over the LD's 1 km map round the pond (the walls past it would shift the share onto the floor)
            var inner = new List<float>(); for (int j = 0; j < N; j++) for (int i = 0; i < N; i++) { var d = CellM(i, j) - pc; if (Mathf.Abs(d.x) <= 500f && Mathf.Abs(d.y) <= 500f) inner.Add(shelter[j * N + i]); }
            inner.Sort(); ShelterCut = inner.Count > 0 ? inner[Mathf.Clamp((int)(sl.islandQuantile * inner.Count), 0, inner.Count - 1)] : 0f;
            Parallel.For(0, N, j =>
            {
                for (int i = 0; i < N; i++)
                {
                    int n = j * N + i; var m = CellM(i, j);
                    float u = U(m), v = V(m), t = Mathf.Max(Mathf.Abs(v) - Wf(u), 0f), above = hC[n] - Floor(u);
                    float slope = SlopeCell(i, j), dSpawn = (m - SpawnM).magnitude, wetN = Noise.Fbm(Seed + 83, m.x, m.y, 1f / 400f, 3);
                    var sub = SubBiome.Burned;
                    if (slope < sl.openMaxDeg && dRiverC[n] > sl.openFromRiverM && wetN > 0f && dWaterC[n] > sl.openFromWaterM && Mathf.Abs(v) < Wf(u) - sl.openInsideFloorM) sub = SubBiome.Open;
                    if (shelter[n] > ShelterCut && dSpawn > sl.islandFromSpawnM && slope < sl.islandMaxDeg) sub = SubBiome.Spruce;
                    if (dWaterC[n] < sl.wetWithinM && above < sl.wetMaxAboveM && slope < sl.wetMaxDeg) sub = SubBiome.Wet;
                    if (slope > sl.sideFromDeg || above > sl.sideAboveM) sub = SubBiome.Side;
                    if (dCreekC[n] < sl.ravineWithinM && t > sl.ravineFromWallM) sub = SubBiome.Ravine;
                    if (dRiverC[n] < sl.riverWithinM) sub = SubBiome.River;
                    if (wet[n]) sub = SubBiome.Water;
                    subC[n] = (byte)sub;
                }
            });
            BuildMs = (Time.realtimeSinceStartup - t0) * 1000f;
        }

        // ---- the valley frame ----
        float R(int k) => Noise.Hash01(Seed, k, 211, 17);
        static float Sq(float v) => v * v;
        static float Gauss(System.Random r) { double a = 1.0 - r.NextDouble(), b = r.NextDouble(); return (float)(System.Math.Sqrt(-2.0 * System.Math.Log(a)) * System.Math.Cos(2.0 * System.Math.PI * b)); }
        static float Smooth(float a, float b, float t) { t = Mathf.Clamp01((t - a) / (b - a)); return t * t * (3f - 2f * t); }
        float U(Vector2 m) => m.x * ca + m.y * sa - pondU;
        float V(Vector2 m) => -m.x * sa + m.y * ca - pondV;
        Vector2 ToM(float u, float v) => new Vector2((u + pondU) * ca - (v + pondV) * sa, (u + pondU) * sa + (v + pondV) * ca);
        Vector2 CellM(int i, int j) => o + new Vector2((i + 0.5f) * Cell, (j + 0.5f) * Cell);
        // the floor's half width at u: floorHalfWidth, wobbling by floorWobble over wobbleLength (smooth value noise, any u)
        public float Wf(float u)
        {
            float x = u / Mathf.Max(10f, S.wobbleLength); int k = Mathf.FloorToInt(x); float f = x - k; f = f * f * (3f - 2f * f);
            return Mathf.Max(20f, S.floorHalfWidth + S.floorWobble * Mathf.Lerp(Bump(k), Bump(k + 1), f));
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
        float Base(float x, float z, out float hf, out float t)
        {
            var m = new Vector2(x, z); float u = U(m), v = V(m);
            hf = Floor(u); t = Mathf.Max(Mathf.Abs(v) - Wf(u), 0f);
            float side = v > 0f ? sideHi : sideLo, w = side * (S.wallLinear * t + S.wallSquare * t * t);
            if (S.wallTop > 1f) w = S.wallTop * (1f - Mathf.Exp(-w / S.wallTop));
            float rough = Noise.Fbm(Seed + 11, x, z, 1f / Mathf.Max(10f, S.roughSize), 3) * 3f;
            float hills = Noise.Fbm(Seed + 13, x, z, 1f / Mathf.Max(10f, S.hillsSize), 4) * 3f;
            // BIOME-1 (the Lead 12-16): the LD's rule covers their 1 km map; past wallNoiseReachM from the floor the rough and the hills
            // stop growing with the wall (they grew to +-170 m: noise), so the wall goes on smooth to a plain rough rim at wallTop
            float tc = Mathf.Min(t, S.wallNoiseReachM), wn = side * (S.wallLinear * tc + S.wallSquare * tc * tc);
            if (S.wallTop > 1f) wn = S.wallTop * (1f - Mathf.Exp(-wn / S.wallTop));
            return hf + w + S.roughShare * rough * Mathf.Min(w, wn) + S.hillsM * hills * (1f + tc / 60f);
        }
        // + the river channel and the creek ravines (no water bodies)
        float Carved(float x, float z, bool creeks)
        {
            float h = Base(x, z, out float hf, out float t);
            float dr = DistRiver(x, z), ur = U(new Vector2(x, z));
            if (dr < (ur >= 0f ? S.carveWithin : S.gorgeWithin)) h = Mathf.Min(h, RiverBed(ur) + S.bankRise * Mathf.Pow(Mathf.Max(dr - S.channelFlatM, 0f), S.bankPower));
            if (creeks)
            {
                float dc = DistCreek(x, z);
                float rav = Mathf.Clamp01(1f - dc / Mathf.Max(1f, S.ravineWidth)) * Mathf.Clamp01(t / 40f);
                h -= rav * (S.ravineDepth + S.ravineGrow * t);
            }
            return h;
        }
        // the ground (map metres): the carved valley, the water beds dug in, their banks eased
        float HeightM(float x, float z)
        {
            float h = Carved(x, z, true); var m = new Vector2(x, z);
            foreach (var w in waters)
            {
                if (!w.Box.Contains(m)) continue;
                float f = Shape(w, m, out float q); // q: 0 centre .. 1 shore .. >1 outside
                if (f > 0f) h = Mathf.Min(h, w.Level - w.Depth * f);
                else if (q < 1f + w.Bank / Mathf.Max(0.5f, w.QM))
                {
                    // the bank: ease the ground down to the shore (never below the water level, so no hole beside it)
                    float s = Smooth(1f, 1f + w.Bank / Mathf.Max(0.5f, w.QM), q);
                    h = Mathf.Max(w.Level + 0.05f, Mathf.Lerp(w.Level + 0.05f, h, s));
                }
            }
            return h;
        }
        // a water body's depth share at m (0 = dry .. 1 = its deepest), and q (its own distance measure: 1 at the shore)
        float Shape(Water w, Vector2 m, out float q)
        {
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
                float r = d.magnitude, off = Mathf.Abs(r - w.Rx) / Mathf.Max(0.5f, w.Ry); q = off;
                if (off >= 1f) return 0f;
                float keep = Smooth(w.OutR, w.OutR + 6f, (m - w.Inner).magnitude) * Smooth(14f, 18f, DistRiver(m.x, m.y));
                q = keep > 0.02f ? off : 2f;
                return keep > 0.02f ? (1f - off * off) * keep : 0f;
            }
            // beaver: a round pond on the creek
            q = d.magnitude / Mathf.Max(1f, w.Rx);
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
                }
                return w.Level;
            }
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
            float n = Mathf.Clamp01(Noise.Fbm(Seed + 103, m.x, m.y, 1f / Mathf.Max(5f, S.iceBareSizeM), 3) * 1.5f + 0.5f); // Fbm is about +-0.33
            float bare = Mathf.SmoothStep(0f, 1f, (n - (1f - S.iceBareShare)) / 0.08f) * Mathf.Clamp01(f / 0.3f);
            float thin = Mathf.SmoothStep(0f, 1f, (iceM - GroundData.MinWalkIce) / Mathf.Max(0.01f, S.iceThinBareM));
            return S.iceSnowShare * (1f - bare) * thin;
        }
        void Boxed(Water w, float r) { r += w.Bank + 4f; w.Box = new Rect(w.C.x - r, w.C.y - r, 2f * r, 2f * r); }

        // ---- distance to the river and the creeks: the coarse nearest-point map, then exact to the line pieces round it ----
        float DistRiver(float x, float z) => DistLine(river, null, nearRiver, dRiverC, x, z);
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
        public float WaterLevel(float x, float z, out float iceM, out float snowShare) => WaterLevelM(x + SpawnM.x, z + SpawnM.y, out _, out iceM, out snowShare);
        // the river's line (world metres) and its water level at point k (the stand-in sheet)
        public int RiverPoints => river.Length;
        public Vector2 RiverWorld(int k) => river[k] - SpawnM;
        public float RiverLevelAt(int k) => RiverLevelU(RiverU(k, river.Length - 1));
        public bool RiverIce(float x, float z) => DistRiver(x + SpawnM.x, z + SpawnM.y) < S.channelFlatM;
        public float FloorAt(float x, float z) => Floor(U(new Vector2(x + SpawnM.x, z + SpawnM.y)));
        public SubBiome Sub(float x, float z)
        {
            int i = Mathf.FloorToInt((x + SpawnM.x - o.x) / Cell), j = Mathf.FloorToInt((z + SpawnM.y - o.y) / Cell);
            if (i >= 0 && j >= 0 && i < N && j < N) return (SubBiome)subC[j * N + i];
            var m = new Vector2(x + SpawnM.x, z + SpawnM.y); return Mathf.Abs(V(m)) > Wf(U(m)) + 20f ? SubBiome.Side : SubBiome.Burned;
        }
        // the wind field: the way the air goes here (unit, xz) times a strength share (1 = the open floor). Down the valley line
        // near the floor, blended to the regional bearing up high; stronger with height, weaker in sheltered sub-biomes.
        public Vector2 Wind(float x, float z, out float share)
        {
            var m = new Vector2(x + SpawnM.x, z + SpawnM.y); float above = Mathf.Max(0f, HeightM(m.x, m.y) - Floor(U(m)));
            var down = -Up; float rd = regionalDeg * Mathf.Deg2Rad; var reg = new Vector2(Mathf.Sin(rd), Mathf.Cos(rd));
            // down the valley: the end of the valley axis nearest the regional wind (the air comes in from the regional side)
            if (Vector2.Dot(down, reg) < 0f) down = -down;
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
        public string Describe()
        {
            int[] c = new int[8]; foreach (var b in subC) c[b]++;
            float tot = subC.Length; string Sh(SubBiome b) => $"{b} {100f * c[(int)b] / tot:0}%";
            return $"valley seed {Seed}: axis {Mathf.Atan2(Up.x, Up.y) * Mathf.Rad2Deg:0} deg, pond {waters[0].Rx * 2f:0} x {waters[0].Ry * 2f:0} m, " +
                   $"{Oxbows.Count} oxbows, beaver {(float.IsNaN(Beaver.x) ? "none" : "yes")}, wind {regionalDeg:0} deg; map {N}x{N} at {Cell:0} m in {BuildMs:0} ms; " +
                   $"{Sh(SubBiome.Burned)}, {Sh(SubBiome.Side)}, {Sh(SubBiome.Spruce)}, {Sh(SubBiome.Open)}, {Sh(SubBiome.Wet)}, {Sh(SubBiome.River)}, {Sh(SubBiome.Ravine)}, {Sh(SubBiome.Water)}";
        }
    }
}
