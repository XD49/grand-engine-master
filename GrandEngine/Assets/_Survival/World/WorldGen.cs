using System;
using System.Collections.Generic;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.World
{
    public enum Region : byte { Floor = 0, Slope = 1, Ridge = 2, Mountains = 3, Lake = 4 }
    public enum ThingType : byte { Tree = 1, Rock = 2 }

    // a tree or rock the generator placed; Id is stable for the seed (the save lists the removed ones)
    public struct Thing
    {
        public long Id; public ThingType Type; public Vector3 Pos; public float Yaw, Scale;
        public static long MakeId(ThingType t, int cx, int cz) => ((long)t << 56) | ((long)(cx & 0xFFFFFFF) << 28) | (long)(cz & 0xFFFFFFF);
    }

    // one 64 m piece as the generator made it: the ground (with a one-cell apron so normals meet the neighbours) and its things
    public sealed class PieceData
    {
        public int Px, Pz;
        public GroundData Ground;   // (cpp + 3)^2 points, origin one cell before the piece's corner
        public List<Thing> Things = new List<Thing>();
        public bool HasWater;
        public float GenerateMs;
        public float[] BaseLoose;   // WORLD-DRIFT: each point's loose snow without the slow world drift (the drift view applies to it)
        public int DriftVersion;    // the drift view it shows
    }

    // The S0-WORLD generator. Pure and pointwise: any piece comes from (seed, settings, piece index) alone, on any thread.
    //  pass 1, big shape: two or three north-south valleys that meander, a ridge between each pair, a mountain wall at the edge,
    //          one frozen lake in a valley;
    //  pass 2, regions: floor / slope / ridge / mountains / lake, and how far out (colder: deeper snow, fewer trees);
    //  pass 3, detail: benches on the steep sides, rock knobs on the ridges, small noise; then kinds by slope, snow, trees, rocks.
    public sealed class WorldGen
    {
        public readonly int Seed;
        public readonly float Cell, PieceSize, Min, Size;
        public readonly int CellsPerPiece, Pieces;
        readonly ShapeSettings sh; readonly SnowSettings sn; readonly ThingSettings th; readonly LakeSettings lk;
        readonly float[] baseX; readonly int[] gentle;
        public readonly int LakeValley; public readonly float LakeZ, LakeLevel, LakeHalfWidth;
        public Vector2 Start { get; }
        public volatile WorldDriftView Drift; // WORLD-DRIFT: the slow world drift's latest view (null = none); pieces show it
        public BornSnowMap Born; // set before pieces are made: their snow comes from it inside its square (S0-SNOW-MERGE step 2)

        public WorldGen(int seed, WorldGenSettings g, ShapeSettings shape, SnowSettings snow, ThingSettings things, LakeSettings lake)
        {
            Seed = seed; Cell = g.cellSize;
            Pieces = Mathf.Max(2, Mathf.RoundToInt(g.worldSize / g.pieceSize));
            CellsPerPiece = Mathf.Max(4, Mathf.RoundToInt(g.pieceSize / g.cellSize));
            PieceSize = CellsPerPiece * Cell; Size = Pieces * PieceSize; Min = -Size * 0.5f;
            // own copies: the Inspector may change the settings while a worker reads them
            sh = Clone(shape); sn = Clone(snow); th = Clone(things); lk = Clone(lake);
            int n = Mathf.Clamp(sh.valleys, 2, 3);
            float[] at = n == 3 ? new[] { -0.27f, 0f, 0.27f } : new[] { -0.16f, 0.16f };
            baseX = new float[n]; gentle = new int[n];
            for (int k = 0; k < n; k++)
            {
                baseX[k] = (at[k] + 0.03f * (Noise.Hash01(seed, k, 0, 1) * 2f - 1f)) * Size;
                gentle[k] = ((seed + k) & 1) == 0 ? 1 : -1;
            }
            LakeValley = n == 3 ? 1 : 0;
            LakeZ = (-0.12f + 0.3f * Noise.Hash01(seed, 0, 0, 2)) * Size;
            var row = Row(LakeZ);
            LakeLevel = row.F[LakeValley] + lk.level;
            LakeHalfWidth = row.W[LakeValley] + 35f;
            float sz = -0.32f * Size;
            Start = new Vector2(Row(sz).C[LakeValley], sz);
        }
        static T Clone<T>(T t) => JsonUtility.FromJson<T>(JsonUtility.ToJson(t));

        // ---- pass 1: big shape ----
        // per z: each valley's centre line, floor half width and floor height
        public struct RowInfo { public float[] C, W, F; }
        public RowInfo Row(float z)
        {
            int n = baseX.Length; var r = new RowInfo { C = new float[n], W = new float[n], F = new float[n] };
            float along = (z - Min) / Size;
            for (int k = 0; k < n; k++)
            {
                r.C[k] = baseX[k] + sh.meander * Noise.Fbm(Seed + 7 * k + 11, 0.5f + k * 31f, z, 1f / 900f, 2)
                                 + 0.35f * sh.meander * Noise.Fbm(Seed + 7 * k + 12, 3.5f, z, 1f / 300f, 2);
                r.W[k] = sh.floorHalfWidth * (1f + 0.6f * (0.5f + 0.5f * Noise.Fbm(Seed + 13 * k + 5, 7.5f, z, 1f / 400f, 2)));
                r.F[k] = sh.floorRise * along + 5f * (k - 1);
            }
            return r;
        }

        static float SmoothMin(float a, float b, float k)
        {
            float h = Mathf.Max(k - Mathf.Abs(a - b), 0f) / k; return Mathf.Min(a, b) - h * h * k * 0.25f;
        }
        static float S(float a, float b, float x) { float t = Mathf.Clamp01((x - a) / (b - a)); return t * t * (3f - 2f * t); }

        public float RidgeTop(float x, float z) => sh.ridgeHeight + sh.ridgeNoise * Noise.Fbm(Seed + 3, x, z, 1f / 350f, 3);
        public float EdgeDistance(float x, float z) => -Min - Mathf.Max(Mathf.Abs(x), Mathf.Abs(z));
        public float Wall(float x, float z) { float w = Mathf.Clamp01(1f - EdgeDistance(x, z) / sh.wallWidth); return w * w; }

        // the nearest valley: index, signed distance from its centre line (+ = east), and its side's 0..1 rise share
        public int Nearest(float x, RowInfo r, out float d)
        {
            int best = 0; d = x - r.C[0];
            for (int k = 1; k < r.C.Length; k++) { float dk = x - r.C[k]; if (Mathf.Abs(dk) < Mathf.Abs(d)) { d = dk; best = k; } }
            return best;
        }
        public bool OnGentleSide(int k, float d) => Math.Sign(d) == gentle[k];
        float Rise(int k, float d, RowInfo r, out bool steep)
        {
            steep = !OnGentleSide(k, d);
            float t = (Mathf.Abs(d) - r.W[k]) / (steep ? sh.steepWidth : sh.gentleWidth);
            return t <= 0f ? 0f : t >= 1f ? 1f : t * t * (3f - 2f * t);
        }

        // lake: normalised ellipse radius (< 1 inside the lake bowl)
        public float LakeR(float x, float z, RowInfo r)
        {
            float a = (x - r.C[LakeValley]) / LakeHalfWidth, b = (z - LakeZ) / lk.halfLength; return Mathf.Sqrt(a * a + b * b);
        }

        public float BigShape(float x, float z) => BigShape(x, z, Row(z));
        public float BigShape(float x, float z, RowInfo r)
        {
            float R = RidgeTop(x, z), h = float.MaxValue;
            float lakeShift = (LakeLevel + 0.4f - r.F[LakeValley]) * (1f - S(1.2f, 2f, LakeR(x, z, r)));
            for (int k = 0; k < r.C.Length; k++)
            {
                float hk = r.F[k] + R * Rise(k, x - r.C[k], r, out _) + (k == LakeValley ? lakeShift : 0f);
                h = h == float.MaxValue ? hk : SmoothMin(h, hk, 10f);
            }
            float e = EdgeDistance(x, z);
            h += sh.wallHeight * Wall(x, z) * (0.8f + 0.4f * Noise.Fbm(Seed + 4, x, z, 1f / 260f, 2));
            if (e < 0f) h += -e * 1.5f; // past the edge: keep climbing
            return h;
        }

        // ---- pass 2: regions ----
        public Region RegionAt(float x, float z) => RegionAt(x, z, Row(z));
        public Region RegionAt(float x, float z, RowInfo r)
        {
            if (LakeR(x, z, r) < 1f) return Region.Lake;
            if (Wall(x, z) > 0.15f) return Region.Mountains;
            int k = Nearest(x, r, out float d); float rise = Rise(k, d, r, out _);
            return rise < 0.08f ? Region.Floor : rise > 0.8f ? Region.Ridge : Region.Slope;
        }
        // 0 at the start, 1 at the map edge: the cold grows outward
        public float Cold(float x, float z) => Mathf.Clamp01(Vector2.Distance(new Vector2(x, z), Start) / (-Min));

        // ---- pass 3: detail ----
        public float Raw(float x, float z) => Raw(x, z, Row(z), out _);
        public float Raw(float x, float z, RowInfo r, out bool knob)
        {
            float h = BigShape(x, z, r);
            int k = Nearest(x, r, out float d); float rise = Rise(k, d, r, out bool steep);
            float lakeQuiet = S(1.1f, 1.8f, LakeR(x, z, r));
            if (steep && rise > 0f && rise < 1f)
            {
                // benches: flats and cliff bands on the steep side
                float floor = r.F[k], up = h - floor, q = up / sh.benchStep, n = Mathf.Floor(q), f = q - n;
                float benched = floor + (n + S(0.55f, 0.95f, f)) * sh.benchStep;
                float m = S(0f, 0.12f, rise) * (1f - S(0.88f, 1f, rise));
                h = Mathf.Lerp(h, benched, 0.75f * m);
            }
            knob = false;
            if (rise > 0.75f)
            {
                float o = Noise.Fbm(Seed + 21, x, z, 1f / 60f, 2) - 0.42f;
                if (o > 0f) { h += o * 30f * S(0.75f, 0.95f, rise); knob = o > 0.04f; }
            }
            float rough = 1f + 2f * rise + 2f * Wall(x, z);
            h += sh.detail * rough * lakeQuiet * Noise.Fbm(Seed + 5, x, z, 1f / 40f, 4);
            // the lake bowl
            float lr = LakeR(x, z, r);
            if (lr < 1f) h = Mathf.Min(h, LakeLevel - lk.depth * Mathf.Sqrt(1f - lr * lr));
            return h;
        }

        // ---- pieces ----
        public Vector2 PieceOrigin(int px, int pz) => new Vector2(Min + px * PieceSize, Min + pz * PieceSize);
        public bool PieceInWorld(int px, int pz) => px >= 0 && pz >= 0 && px < Pieces && pz < Pieces;
        public float X(int gx) => Min + gx * Cell;

        int Cells(float m) => Mathf.Max(1, Mathf.RoundToInt(m / Cell));

        public PieceData MakePiece(int px, int pz)
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();
            int cpp = CellsPerPiece;
            int hollowR = Cells(sn.hollowRadius), softR = Cells(0.5f);
            int M = hollowR * 2 + softR * 2 + 4;             // margin: every blur here is exact inside the piece
            int n = cpp + 3 + 2 * M, gx0 = px * cpp - 1 - M, gz0 = pz * cpp - 1 - M;
            var H = new float[n, n]; var knob = new bool[n, n]; var reg = new Region[n, n];
            var water = new bool[n, n]; var iceT = new float[n, n];
            for (int j = 0; j < n; j++)
            {
                float z = X(gz0 + j); var row = Row(z);
                for (int i = 0; i < n; i++)
                {
                    float x = X(gx0 + i);
                    H[i, j] = Raw(x, z, row, out knob[i, j]);
                    reg[i, j] = RegionAt(x, z, row);
                    if (LakeR(x, z, row) < 1f && H[i, j] < LakeLevel)
                    {
                        water[i, j] = true;
                        iceT[i, j] = Mathf.Lerp(lk.iceMin, lk.iceMax, 0.5f + 0.5f * Noise.Fbm(Seed + 31, x, z, 1f / 45f, 3));
                    }
                }
            }
            // kinds by slope
            float tanRock = Mathf.Tan(sh.rockFromDeg * Mathf.Deg2Rad), tanRub = Mathf.Tan(sh.rubbleFromDeg * Mathf.Deg2Rad);
            var kind = new GroundKind[n, n];
            for (int j = 0; j < n; j++) for (int i = 0; i < n; i++)
            {
                float g = Grad(H, i, j, n);
                kind[i, j] = water[i, j] ? GroundKind.Ice
                    : knob[i, j] || g > tanRock || (reg[i, j] == Region.Mountains && g > 0.6f) ? GroundKind.Rock
                    : g > tanRub ? GroundKind.Rubble : GroundKind.FrozenSoil;
            }
            // snow: flat depth by kind (deeper farther out), hollows filled, drifts, slides off steep ground; thin on the ice
            var smooth = Blur(H, hollowR, 2, n);
            float tanFrom = Mathf.Tan(sn.holdFromDeg * Mathf.Deg2Rad), tanTo = Mathf.Tan(Mathf.Max(sn.holdFromDeg + 1f, sn.holdToDeg) * Mathf.Deg2Rad);
            var depth = new float[n, n];
            for (int j = 0; j < n; j++) for (int i = 0; i < n; i++)
            {
                float x = X(gx0 + i), z = X(gz0 + j);
                if (water[i, j]) { depth[i, j] = lk.snowOnIce * (0.6f + 0.8f * (0.5f + 0.5f * Noise.Fbm(Seed + 33, x, z, 1f / 12f, 2))); continue; }
                float g = Grad(H, i, j, n);
                float hold = 1f - S(tanFrom, tanTo, g);
                var k = kind[i, j];
                float flat = k == GroundKind.Rock ? sn.rockDepth : k == GroundKind.Rubble ? sn.rubbleDepth : sn.flatDepth;
                flat *= 1f + 0.6f * Cold(x, z);
                float hollow = Mathf.Min(sn.hollowMax, Mathf.Max(0f, smooth[i, j] - H[i, j]) * sn.hollowFill);
                float drift = sn.driftMax * Mathf.Max(0f, Noise.Fbm(Seed + 9, x, z, 1f / 20f, 2)) * (reg[i, j] == Region.Floor || reg[i, j] == Region.Slope ? 1f : 0.4f);
                depth[i, j] = (flat + hollow + drift) * hold;
            }
            var soft = Blur(depth, softR, 2, n);
            int np = cpp + 3;
            var data = new GroundData(new Vector2(X(gx0 + M), X(gz0 + M)), np, np, Cell);
            var piece = new PieceData { Px = px, Pz = pz, Ground = data, BaseLoose = new float[np * np] };
            var wdView = Drift; piece.DriftVersion = wdView != null ? wdView.Version : 0;
            for (int j = 0; j < np; j++) for (int i = 0; i < np; i++)
            {
                int a = i + M, b = j + M;
                float snow = water[a, b] ? depth[a, b] : Mathf.Min(depth[a, b], soft[a, b] + 0.03f);
                float bornPacked = 0f;
                if (Born != null && !water[a, b] && Born.TryGet(gx0 + a, gz0 + b, out float born, out float w))
                { snow = Mathf.Lerp(snow, born, w); bornPacked = Born.PackedAt(gx0 + a, gz0 + b) * w; }
                data.SetGenerated(i, j, H[a, b], snow, kind[a, b], iceT[a, b]);
                if (bornPacked > 0f) data.SetGeneratedPacked(i, j, bornPacked); // PACKED-BASE: the born crust is firm snow
                int pn = data.Index(i, j); float baseLoose = data.GeneratedLooseAt(pn); piece.BaseLoose[pn] = baseLoose;
                if (wdView != null && !water[a, b]) { float x = X(gx0 + a), z = X(gz0 + b); if (wdView.Covers(x, z)) data.RegenerateLoose(pn, wdView.Loose(x, z, baseLoose)); }
                if (water[a, b]) { data.SetWater(i, j, LakeLevel); piece.HasWater = true; }
            }
            PlaceThings(piece, H, kind, reg, smooth, M, gx0, gz0, n);
            piece.GenerateMs = (float)sw.Elapsed.TotalMilliseconds;
            return piece;
        }

        // ---- born-drifted snow over a square around the start (once, on any thread; a few seconds for 1 km) ----
        // The start cover is this generator's flat depth by slope (deeper farther out, thin on rubble and rock, none where too steep);
        // hollows and banks are left to the wind. The lake is flat ice to the wind and keeps its own snow.
        // allLoose: no packed base (BORN-DRIFT as it was), to compare
        public BornSnowMap MakeBornSnow(BornSnowSettings b, in DriftParams p, bool allLoose = false)
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();
            int inner = Cells(b.size), m = Cells(b.margin), n = inner + 1 + 2 * m;
            int gx0 = Mathf.RoundToInt((Start.x - Min) / Cell) - inner / 2 - m, gz0 = Mathf.RoundToInt((Start.y - Min) / Cell) - inner / 2 - m;
            var H = new float[n, n]; var water = new bool[n, n];
            System.Threading.Tasks.Parallel.For(0, n, j =>
            {
                float z = X(gz0 + j); var row = Row(z);
                for (int i = 0; i < n; i++)
                {
                    float x = X(gx0 + i); float h = Raw(x, z, row, out _);
                    if (LakeR(x, z, row) < 1f && h < LakeLevel) { water[i, j] = true; h = LakeLevel; }
                    H[i, j] = h;
                }
            });
            double heightsMs = sw.Elapsed.TotalMilliseconds;
            float tanRock = Mathf.Tan(sh.rockFromDeg * Mathf.Deg2Rad), tanRub = Mathf.Tan(sh.rubbleFromDeg * Mathf.Deg2Rad);
            float tanFrom = Mathf.Tan(sn.holdFromDeg * Mathf.Deg2Rad), tanTo = Mathf.Tan(Mathf.Max(sn.holdFromDeg + 1f, sn.holdToDeg) * Mathf.Deg2Rad);
            var cover = new float[n, n];
            for (int j = 0; j < n; j++) for (int i = 0; i < n; i++)
            {
                if (water[i, j]) { cover[i, j] = lk.snowOnIce; continue; }
                float g = Grad(H, i, j, n);
                float flat = g > tanRock ? sn.rockDepth : g > tanRub ? sn.rubbleDepth : sn.flatDepth;
                cover[i, j] = flat * (1f + 0.6f * Cold(X(gx0 + i), X(gz0 + j))) * (1f - S(tanFrom, tanTo, g));
            }
            var d = b.drift;
            if (allLoose) { d = JsonUtility.FromJson<BornDriftSettings>(JsonUtility.ToJson(d)); d.packedBase.depth = 0f; }
            var depth = BornDrift.Make(H, Cell, b.WindToward(), b.windMs, cover, p, d, out var packed, out var rep);
            var map = new BornSnowMap(gx0, gz0, n, m, m + inner, Cells(b.blend), depth) { Packed = packed, Report = rep, HeightsMs = heightsMs, Ground = H, Water = water, Cell = Cell, Origin = new Vector2(X(gx0), X(gz0)) };
            return map;
        }

        // trees in sheltered low ground (valley floors, hollows, forest patches), rocks on rubble; none on rock, ice or steep ground
        void PlaceThings(PieceData p, float[,] H, GroundKind[,] kind, Region[,] reg, float[,] smooth, int M, int gx0, int gz0, int n)
        {
            var o = PieceOrigin(p.Px, p.Pz);
            Place(p, ThingType.Tree, th.treeSpacing, o, H, kind, reg, smooth, gx0, gz0, n);
            Place(p, ThingType.Rock, th.rockSpacing, o, H, kind, reg, smooth, gx0, gz0, n);
        }
        void Place(PieceData p, ThingType type, float spacing, Vector2 o, float[,] H, GroundKind[,] kind, Region[,] reg, float[,] smooth, int gx0, int gz0, int n)
        {
            int c0x = Noise.FloorToInt((o.x - Min) / spacing) - 1, c1x = Noise.FloorToInt((o.x + PieceSize - Min) / spacing) + 1;
            int c0z = Noise.FloorToInt((o.y - Min) / spacing) - 1, c1z = Noise.FloorToInt((o.y + PieceSize - Min) / spacing) + 1;
            float tanMax = Mathf.Tan((type == ThingType.Tree ? th.treeMaxSlopeDeg : 40f) * Mathf.Deg2Rad);
            int salt = (int)type * 10;
            for (int cz = c0z; cz <= c1z; cz++) for (int cx = c0x; cx <= c1x; cx++)
            {
                float x = Min + (cx + 0.1f + 0.8f * Noise.Hash01(Seed, cx, cz, salt + 1)) * spacing;
                float z = Min + (cz + 0.1f + 0.8f * Noise.Hash01(Seed, cx, cz, salt + 2)) * spacing;
                if (x < o.x || z < o.y || x >= o.x + PieceSize || z >= o.y + PieceSize) continue; // another piece owns it
                int i = Mathf.RoundToInt((x - Min) / Cell) - gx0, j = Mathf.RoundToInt((z - Min) / Cell) - gz0;
                if (i < 1 || j < 1 || i >= n - 1 || j >= n - 1) continue;
                var k = kind[i, j]; var r = reg[i, j];
                if (k == GroundKind.Rock || k == GroundKind.Ice || r == Region.Lake) continue;
                if (Grad(H, i, j, n) > tanMax) continue;
                float chance;
                if (type == ThingType.Tree)
                {
                    if (k != GroundKind.FrozenSoil) continue;
                    float shelter = Mathf.Clamp01(0.35f + 1.5f * Mathf.Max(0f, smooth[i, j] - H[i, j]) + 0.9f * Noise.Fbm(Seed + 40, x, z, 1f / 150f, 2));
                    float byRegion = r == Region.Floor ? 1f : r == Region.Slope ? 0.55f : r == Region.Ridge ? 0.12f : 0.04f;
                    chance = th.treeDensity * shelter * byRegion * (1f - 0.5f * Cold(x, z));
                }
                else
                {
                    float byKind = k == GroundKind.Rubble ? 1f : 0.12f;
                    float byRegion = r == Region.Ridge || r == Region.Mountains ? 1.6f : 1f;
                    chance = th.rockDensity * byKind * byRegion;
                }
                if (Noise.Hash01(Seed, cx, cz, salt + 3) >= chance) continue;
                // stand on the ground under the snow (bilinear on the generator's grid)
                float fx = (x - Min) / Cell - gx0, fz = (z - Min) / Cell - gz0; int ii = (int)fx, jj = (int)fz; float u = fx - ii, v = fz - jj;
                float y = Mathf.Lerp(Mathf.Lerp(H[ii, jj], H[ii + 1, jj], u), Mathf.Lerp(H[ii, jj + 1], H[ii + 1, jj + 1], u), v);
                p.Things.Add(new Thing
                {
                    Id = Thing.MakeId(type, cx, cz), Type = type, Pos = new Vector3(x, y, z),
                    Yaw = 360f * Noise.Hash01(Seed, cx, cz, salt + 4),
                    Scale = type == ThingType.Tree ? 0.75f + 0.6f * Noise.Hash01(Seed, cx, cz, salt + 5) : 0.6f + 1.2f * Noise.Hash01(Seed, cx, cz, salt + 5)
                });
            }
        }

        float Grad(float[,] a, int i, int j, int n)
        {
            int i0 = Math.Max(i - 1, 0), i1 = Math.Min(i + 1, n - 1), j0 = Math.Max(j - 1, 0), j1 = Math.Min(j + 1, n - 1);
            float gx = (a[i1, j] - a[i0, j]) / ((i1 - i0) * Cell), gz = (a[i, j1] - a[i, j0]) / ((j1 - j0) * Cell);
            return Mathf.Sqrt(gx * gx + gz * gz);
        }

        // box blur run `passes` times; sums in double, so the same point gives the same value in every piece that holds it
        static float[,] Blur(float[,] a, int r, int passes, int n)
        {
            var src = (float[,])a.Clone(); var tmp = new float[n, n]; double w = 2 * r + 1;
            for (int p = 0; p < passes; p++)
            {
                for (int j = 0; j < n; j++) for (int i = 0; i < n; i++)
                {
                    double s = 0; for (int q = -r; q <= r; q++) s += src[Math.Min(Math.Max(i + q, 0), n - 1), j]; tmp[i, j] = (float)(s / w);
                }
                for (int i = 0; i < n; i++) for (int j = 0; j < n; j++)
                {
                    double s = 0; for (int q = -r; q <= r; q++) s += tmp[i, Math.Min(Math.Max(j + q, 0), n - 1)]; src[i, j] = (float)(s / w);
                }
            }
            return src;
        }
    }
}
