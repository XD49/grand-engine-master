using System;
using System.Collections.Generic;
using GE.Survival.World;
using UnityEngine;

namespace GE.Survival.Terrain
{
    // LAND-12K-1 stage 3 (the director 12-29): the dead tree forest, the first part of the low land, about 600 m across, placed by rule
    // and seed on any valley land. Thin bare poles 2 to 5 m apart, broken snags and low stumps. The start stands inside it, off its
    // middle. Pure and thread-safe after it is made: where it lies, and the tree of a cell. It draws nothing and changes no ground.
    public enum ForestTreeKind : byte { Pole = 0, Snag = 1, Stump = 2, Fallen = 3 }
    public struct ForestTree { public Vector2Int Cell; public Vector2 Pos; public ForestTreeKind Kind; public bool Burnt, Broken; public float ButtCm, TopCm, HeightM, LeanDeg, LeanYaw; }
    // Fallen: Pos is its butt, HeightM how long it lies, LeanYaw the way it lies (0 = +z), one thickness all along (the game's lying wood has one)
    public sealed class DeadForest
    {
        public const float CellM = 3.4f;          // one tree at most per cell
        /// <summary>This forest's numbers: its row of Tables/forests.csv</summary>
        public readonly ForestRow K;
        public readonly int Seed; public readonly Vector2 Start, Centre; public readonly float RadiusM; public readonly float DryShare;
        /// <summary>Where the crash burnt the forest (its lane, its fires); the crash fills it. Null = the row's start_burnt_m round the start. World metres</summary>
        public Func<float, float, bool> Burnt;
        /// <summary>How far a place lies from the burnt ground's edge, m; 0 on burnt ground. Beside Burnt, filled by the crash: the live forest's snow and lee come in over burnt_fade_m from there. Null = one step at the edge. Pure, as Burnt</summary>
        public Func<float, float, float> BurntOffM;
        /// <summary>Told when a land with a forest is made (Camp/ForestWood listens)</summary>
        public static event Action Made;
        public static void Tell() => Made?.Invoke();
        readonly ValleyMap land;
        /// <summary>Places kept free of trees (the crash and its lane give these): no tree where it returns true. World metres</summary>
        public Func<float, float, bool> KeepFree;

        // FOREST-GEO-1: where the forest lies is the land's own answer (LandGeo, the biome dead_tree_forest): how far inside its border each cell is, m. Null = the circle below
        readonly LandGeo geo; readonly float[] deep;
        public DeadForest(ValleyMap valley, int seed, Vector2 start, ForestRow row, LandGeo byLand = null)
        {
            land = valley; K = row; Seed = seed; Start = start; RadiusM = 0.5f * row.AcrossM;
            if (byLand != null && byLand.StartCell >= 0 && (deep = byLand.Deep("dead_tree_forest")) != null)
            {
                geo = byLand; Centre = geo.PatchMiddle; RadiusM = Mathf.Sqrt(geo.PatchHa * 10000f / Mathf.PI); int good0 = 0, all0 = 0; // the start's patch: its middle, and a circle of its size
                for (float z = -RadiusM; z <= RadiusM; z += 60f) for (float x = -RadiusM; x <= RadiusM; x += 60f) if (Share(Centre.x + x, Centre.y + z) > 0.5f) { all0++; if (Stands(Centre.x + x, Centre.y + z)) good0++; }
                DryShare = (float)good0 / Mathf.Max(1, all0); return;
            }
            // the middle: the row's share of the radius from the start, in the direction with the most dry, gentle ground; a small seeded share breaks near ties
            float best = float.MinValue; Vector2 at = start; float bestDry = 0f;
            for (int a = 0; a < 16; a++)
            {
                float rad = a * Mathf.PI / 8f; var c = start + new Vector2(Mathf.Sin(rad), Mathf.Cos(rad)) * (K.StartOffShare * RadiusM); int good = 0, all = 0;
                for (float z = -RadiusM; z <= RadiusM; z += 30f) for (float x = -RadiusM; x <= RadiusM; x += 30f)
                { if (x * x + z * z > RadiusM * RadiusM) continue; all++; if (Stands(c.x + x, c.y + z)) good++; }
                float dry = (float)good / Mathf.Max(1, all), score = dry + 0.03f * (float)Noise.Hash01(seed, a, 77, 12);
                if (score > best) { best = score; at = c; bestDry = dry; }
            }
            Centre = at; DryShare = bestDry;
        }
        bool Stands(float x, float z)
        {
            float h = land.Height(x, z); if (land.WaterLevel(x, z) > h) return false;
            float gx = (land.Height(x + 1f, z) - land.Height(x - 1f, z)) * 0.5f, gz = (land.Height(x, z + 1f) - land.Height(x, z - 1f)) * 0.5f, t = Mathf.Tan(K.MaxSlopeDeg * Mathf.Deg2Rad);
            return gx * gx + gz * gz <= t * t;
        }
        /// <summary>How much of the forest is here, 0 outside to 1 inside; the edge wanders and thins over 45 m</summary>
        public float Share(float x, float z)
        {
            if (geo != null) { float q = Mathf.Clamp01(geo.Read(deep, x, z) / K.EdgeSoftM); return q * q * (3f - 2f * q); }
            float dx = x - Centre.x, dz = z - Centre.y, d = Mathf.Sqrt(dx * dx + dz * dz); if (d > RadiusM * (1f + 0.35f * K.EdgeWander / 0.45f)) return 0f;
            float edge = RadiusM * (1f + K.EdgeWander * Noise.Fbm(Seed + 411, x, z, 1f / K.EdgeWanderM, 2)); float s = Mathf.Clamp01((edge - d) / K.EdgeSoftM); return s * s * (3f - 2f * s);
        }
        /// <summary>How much of the forest stands alive here, 0 to 1: Share, and none on the crash's burnt ground (its first night stays as it was)</summary>
        public float Alive(float x, float z)
        {
            float s = Share(x, z); if (s <= 0f) return 0f; float d, k; var burnt = Burnt;
            if (burnt != null) { if (burnt(x, z)) return 0f; var off = BurntOffM; if (off == null) return s; k = Mathf.Clamp01(off(x, z) / K.BurntFadeM); return s * k * k * (3f - 2f * k); }
            d = Mathf.Sqrt((x - Start.x) * (x - Start.x) + (z - Start.y) * (z - Start.y)); k = Mathf.Clamp01((d - K.StartBurntM) / K.BurntFadeM); return s * k * k * (3f - 2f * k);
        }
        /// <summary>Big rocks (director 29 Dec): inside the forest they lie in the river only, or on its bank within BigRockBankM; outside it this says nothing. For whoever lays rocks to ask</summary>
        public static float BigRockBankM = 6f; // a stand-in (Lead 29 Dec); its row in numbers.csv is forest.big_rock_bank_m
        public bool BigRockMayLie(float x, float z)
        {
            if (Share(x, z) <= 0f || land.RunningAt(x, z)) return true;
            // running water that stands there, looked for on a 0.5 m grid: the land's nearest-water answer takes a lake's shore for the creek that runs into it, and once a dry line for water
            float bankM = BigRockBankM; const float step = 0.5f; int n = Mathf.FloorToInt(bankM / step);
            for (int j = -n; j <= n; j++) for (int i = -n; i <= n; i++) { float dx = i * step, dz = j * step; if (dx * dx + dz * dz <= bankM * bankM && land.RunningAt(x + dx, z + dz)) return true; }
            return false;
        }
        public static Vector2Int CellOf(float x, float z) => new Vector2Int(Mathf.FloorToInt(x / CellM), Mathf.FloorToInt(z / CellM));
        bool Raw(int cx, int cz, out Vector2 p, out float pick)
        {
            p = new Vector2((cx + 0.5f + (2f * Hash(cx, cz, 1) - 1f) * K.Jitter) * CellM, (cz + 0.5f + (2f * Hash(cx, cz, 2) - 1f) * K.Jitter) * CellM); pick = Hash(cx, cz, 3);
            float s = Share(p.x, p.y); if (s <= 0f) return false;
            float thick = K.Thick + K.ThickVary * Noise.Fbm(Seed + 412, p.x, p.y, 1f / K.PatchM, 2); // thicker and thinner patches
            return pick < Mathf.Clamp(thick, K.ThickLo, K.ThickHi) * s;
        }
        float Hash(int cx, int cz, int k) => (float)Noise.Hash01(Seed, cx, cz, 900 + k);
        /// <summary>The tree of a cell, if one stands there</summary>
        public bool TreeInCell(Vector2Int c, out ForestTree t)
        {
            t = default; if (!Raw(c.x, c.y, out var p, out _)) return false;
            var burnt = Burnt; var free = KeepFree; // read once: a kept land's old workers may ask while the crash fills them anew
            if (burnt == null && (p - Start).sqrMagnitude < K.StartClearM * K.StartClearM) return false;
            // the cells before it in order (left, and the row below): the later of two too near gives way, whatever else that one meets
            for (int k = 0; k < 4; k++) { int ox = k == 0 ? -1 : k - 2, oz = k == 0 ? 0 : -1; if (Raw(c.x + ox, c.y + oz, out var q, out _) && (q - p).sqrMagnitude < K.MinGapM * K.MinGapM) return false; }
            if (!Stands(p.x, p.y) || land.WaterWithin(p.x, p.y, K.WaterOffM)) return false;
            if (free != null && free(p.x, p.y)) return false;
            float kind = Hash(c.x, c.y, 4), a = Hash(c.x, c.y, 5), b = Hash(c.x, c.y, 6), l = Hash(c.x, c.y, 7);
            t.Cell = c; t.Pos = p; t.LeanYaw = 360f * Hash(c.x, c.y, 8);
            if (burnt != null ? burnt(p.x, p.y) : (p - Start).sqrMagnitude < K.StartBurntM * K.StartBurntM)
            {
                if (Hash(c.x, c.y, 9) > K.BurntStandShare) return false;
                // the crash's own charred stand's shares and heights (CrashWatchRig.Charred): six in ten a low stump, the rest a snag
                t.Burnt = true; bool low = kind < 0.6f; t.Kind = low ? ForestTreeKind.Stump : ForestTreeKind.Snag; t.ButtCm = Mathf.Lerp(12f, 24f, a);
                t.HeightM = low ? 0.3f + 0.5f * b : 1.3f + 1.7f * b; t.TopCm = t.ButtCm * (low ? 0.92f : 0.7f); t.LeanDeg = low ? 0f : 3f + 9f * l; return true;
            }
            if (kind < K.PoleShare) { t.Kind = ForestTreeKind.Pole; t.ButtCm = Mathf.Lerp(K.PoleButtLo, K.PoleButtHi, a * a); t.TopCm = Mathf.Min(0.6f * t.ButtCm, Mathf.Lerp(3f, 6f, b)); t.HeightM = Mathf.Lerp(K.PoleHighLo, K.PoleHighHi, 0.6f * b + 0.4f * a); t.LeanDeg = l < K.LeanShare ? Mathf.Lerp(K.LeanLo, K.LeanHi, l / K.LeanShare) : K.LeanUsual * (l - K.LeanShare) / Mathf.Max(0.01f, 1f - K.LeanShare);
                if (Hash(c.x, c.y, 14) < K.BrokenShare) { float cut = Mathf.Lerp(K.BrokenLo, K.BrokenHi, Hash(c.x, c.y, 15)); t.Broken = true; t.TopCm = Mathf.Lerp(t.ButtCm, t.TopCm, cut); t.HeightM *= cut; } // the top snapped off: shorter, and thick where it broke
                if (Hash(c.x, c.y, 11) < K.FallenShare) Fall(ref t); }
            else if (kind < K.PoleAndSnag) { t.Kind = ForestTreeKind.Snag; t.ButtCm = Mathf.Lerp(K.SnagButtLo, K.SnagButtHi, a); t.Broken = true; t.TopCm = t.ButtCm * 0.6f; t.HeightM = Mathf.Lerp(K.SnagHighLo, K.SnagHighHi, b); t.LeanDeg = K.LeanUsual * l; }
            else { t.Kind = ForestTreeKind.Stump; t.ButtCm = Mathf.Lerp(K.StumpButtLo, K.StumpButtHi, a); t.TopCm = t.ButtCm * 0.9f; t.HeightM = Mathf.Lerp(K.StumpHighLo, K.StumpHighHi, b); }
            return true;
        }
        // a pole the wind has laid down: only where it lies clear of every place a tree may stand (asked by the cells' own numbers, not by the trees: no tree's answer hangs on another's),
        // on ground without a hump or a hollow under it, off the water and off the crash's ground. Of two that could lie near each other the one with the lower number may. Else it stands
        const int FallCells = 3;
        void Fall(ref ForestTree t)
        {
            var c = t.Cell; float mine = Hash(c.x, c.y, 11), lie = t.HeightM * Mathf.Lerp(K.FallenLongLo, K.FallenLongHi, Hash(c.x, c.y, 12)); Span<Vector2> feet = stackalloc Vector2[(2 * FallCells + 1) * (2 * FallCells + 1)]; int n = 0;
            for (int j = -FallCells; j <= FallCells; j++) for (int i = -FallCells; i <= FallCells; i++) { if ((i == 0 && j == 0) || !Raw(c.x + i, c.y + j, out var q, out _)) continue; if (Hash(c.x + i, c.y + j, 11) < mine) return; feet[n++] = q; }
            float yaw0 = 360f * Hash(c.x, c.y, 13); var burnt = Burnt; var free = KeepFree; float h0 = land.Height(t.Pos.x, t.Pos.y);
            for (int k = 0; k < 12; k++)
            {
                float yaw = yaw0 + 30f * k, rad = yaw * Mathf.Deg2Rad; var d = new Vector2(Mathf.Sin(rad), Mathf.Cos(rad)); bool ok = true;
                for (int i = 0; ok && i < n; i++) { var v = feet[i] - t.Pos; float u = Mathf.Clamp(Vector2.Dot(v, d), 0f, lie); if ((v - d * u).sqrMagnitude < K.FallenGapM * K.FallenGapM) ok = false; }
                if (!ok) continue; var tip = t.Pos + d * lie; float h1 = land.Height(tip.x, tip.y); if (Mathf.Abs(h1 - h0) > 0.45f * lie) continue;
                for (float u = 1f; ok && u <= lie + 0.5f; u += 1f)
                {
                    float w = Mathf.Min(u, lie); var q = t.Pos + d * w; float h = land.Height(q.x, q.y), off = h - Mathf.Lerp(h0, h1, w / lie);
                    ok = off < 0.15f && off > -0.35f && !land.WaterWithin(q.x, q.y, 0.5f) && (burnt == null || !burnt(q.x, q.y)) && (free == null || !free(q.x, q.y));
                }
                if (!ok) continue; t.Kind = ForestTreeKind.Fallen; t.HeightM = lie; t.LeanYaw = Mathf.Repeat(yaw, 360f); t.LeanDeg = 0f; t.Broken = false; t.ButtCm = t.TopCm = Mathf.Lerp(t.ButtCm, t.TopCm, 0.3f); return;
            }
        }
        public List<ForestTree> Near(float x, float z, float radiusM, List<ForestTree> into = null)
        {
            into ??= new List<ForestTree>(); var lo = CellOf(x - radiusM, z - radiusM); var hi = CellOf(x + radiusM, z + radiusM); float r2 = radiusM * radiusM;
            for (int cz = lo.y; cz <= hi.y; cz++) for (int cx = lo.x; cx <= hi.x; cx++) if (TreeInCell(new Vector2Int(cx, cz), out var t) && (t.Pos - new Vector2(x, z)).sqrMagnitude <= r2) into.Add(t);
            return into;
        }
        public string Summary() => (geo != null ? "by the land: " : "") + $"dead forest seed {Seed}: middle {Centre.x:0},{Centre.y:0}, {2f * RadiusM:0} m across, {(Centre - Start).magnitude:0} m from the start; {100f * DryShare:0} % of it can carry trees";
    }
}
