#if LAND_STRICT // LAND-12K-HARD-1: MADE BY tools/land-strict FROM DeadForest.cs - do not edit. Every float step is rounded to float.
using System;
using System.Collections.Generic;
using GE.Survival.World;
using UnityEngine;

namespace GE.Survival.Terrain
{
    // LAND-12K-1 stage 3 (the director 12-29): the dead tree forest, the first part of the low land, about 600 m across, placed by rule
    // and seed on any valley land. Thin bare poles 2 to 5 m apart, broken snags and low stumps. The start stands inside it, off its
    // middle. Pure and thread-safe after it is made: where it lies, and the tree of a cell. It draws nothing and changes no ground.
    public enum ForestTreeKind : byte { Pole = 0, Snag = 1, Stump = 2 }
    public struct ForestTree { public Vector2Int Cell; public Vector2 Pos; public ForestTreeKind Kind; public bool Burnt; public float ButtCm, TopCm, HeightM, LeanDeg, LeanYaw; }
    public sealed class DeadForest
    {
        public const float CellM = 3.4f;          // one tree at most per cell
        const float Jitter = 0.36f;               // of a cell either side of its middle: two trees are never closer than 0.28 of a cell in a line, most 2 m or more
        public const float MinGapM = 1.8f;        // a tree with an earlier one nearer than this is left out
        const float MaxSlopeDeg = 32f, EdgeSoftM = 45f;
        public readonly int Seed; public readonly Vector2 Start, Centre; public readonly float RadiusM; public readonly float DryShare;
        /// <summary>Bare round the start, m</summary>
        public const float StartClearM = 14f;
        /// <summary>Burnt round the start, m: the crash's own rule (CrashWatch noTreeM 90) lets no tree he can fell stand within 90 m of its fires; here they are drawn charred and carry no wood. Used until the crash gives its own shape (Burnt)</summary>
        public const float StartBurntM = 95f;
        /// <summary>Where the crash burnt the forest (its lane, its fires); the crash fills it. Null = StartBurntM round the start. World metres</summary>
        public Func<float, float, bool> Burnt;
        const float BurntStandShare = 0.6f; // the rest went down and burnt away
        /// <summary>What the standing trees stop, as the shelter rays' own number (0 open, 1 full lee): the same everywhere inside, so the feels-like is steady (the director 12-29). First guess</summary>
        public const float FullShelter = 0.8f;
        /// <summary>The wind's share inside for whoever reads the land's wind (the items' rules): what FullShelter leaves of it</summary>
        public const float WindShare = 0.3f;
        /// <summary>Born snow inside x this (the director 12-29: deeper snow). First guess, for his tuning</summary>
        public const float SnowMul = 1.4f;
        /// <summary>Told when a land with a forest is made (Camp/ForestWood listens)</summary>
        public static event Action Made;
        public static void Tell() => Made?.Invoke();
        readonly ValleyMap land;
        /// <summary>Places kept free of trees (the crash and its lane give these): no tree where it returns true. World metres</summary>
        public Func<float, float, bool> KeepFree;

        public DeadForest(ValleyMap valley, int seed, Vector2 start, float acrossM)
        {
            land = valley; Seed = seed; Start = start; RadiusM = (float)(0.5f * acrossM);
            // the middle: 0.45 of the radius from the start, in the direction with the most dry, gentle ground; a small seeded share breaks near ties
            float best = float.MinValue; Vector2 at = start; float bestDry = 0f;
            for (int a = 0; a < 16; a++)
            {
                float rad = (float)((float)(a * Mathf.PI) / 8f); var c = start + new Vector2(Mathf.Sin(rad), Mathf.Cos(rad)) * ((float)(0.45f * RadiusM)); int good = 0, all = 0;
                for (float z = -RadiusM; z <= RadiusM; z = (float)(z+(30f))) for (float x = -RadiusM; x <= RadiusM; x = (float)(x+(30f)))
                { if ((float)((float)(x * x) + (float)(z * z)) > (float)(RadiusM * RadiusM)) continue; all++; if (Stands((float)(c.x + x), (float)(c.y + z))) good++; }
                float dry = (float)((float)good / Mathf.Max(1, all)), score = (float)(dry + (float)(0.03f * (float)Noise.Hash01(seed, a, 77, 12)));
                if (score > best) { best = score; at = c; bestDry = dry; }
            }
            Centre = at; DryShare = bestDry;
        }
        bool Stands(float x, float z)
        {
            float h = land.Height(x, z); if (land.WaterLevel(x, z) > h) return false;
            float gx = (float)(((float)(land.Height((float)(x + 1f), z) - land.Height((float)(x - 1f), z))) * 0.5f), gz = (float)(((float)(land.Height(x, (float)(z + 1f)) - land.Height(x, (float)(z - 1f)))) * 0.5f), t = Mathf.Tan(MaxSlopeDeg * Mathf.Deg2Rad);
            return (float)((float)(gx * gx) + (float)(gz * gz)) <= (float)(t * t);
        }
        /// <summary>How much of the forest is here, 0 outside to 1 inside; the edge wanders and thins over 45 m</summary>
        public float Share(float x, float z)
        {
            float dx = (float)(x - Centre.x), dz = (float)(z - Centre.y), d = Mathf.Sqrt((float)((float)(dx * dx) + (float)(dz * dz))); if (d > (float)(RadiusM * 1.35f)) return 0f;
            float edge = (float)(RadiusM * ((float)(1f + (float)(0.45f * Noise.Fbm(Seed + 411, x, z, 1f / 210f, 2))))); float s = Mathf.Clamp01((float)(((float)(edge - d)) / EdgeSoftM)); return (float)((float)(s * s) * ((float)(3f - (float)(2f * s))));
        }
        /// <summary>How much of the forest stands alive here, 0 to 1: Share, and none on the crash's burnt ground (its first night stays as it was)</summary>
        public float Alive(float x, float z)
        {
            float s = Share(x, z); if (s <= 0f) return 0f; if (Burnt != null) return Burnt(x, z) ? 0f : s;
            float d = Mathf.Sqrt((float)((float)(((float)(x - Start.x)) * ((float)(x - Start.x))) + (float)(((float)(z - Start.y)) * ((float)(z - Start.y))))), k = Mathf.Clamp01((float)(((float)(d - StartBurntM)) / 25f)); return (float)((float)((float)(s * k) * k) * ((float)(3f - (float)(2f * k))));
        }
        public static Vector2Int CellOf(float x, float z) => new Vector2Int(Mathf.FloorToInt((float)(x / CellM)), Mathf.FloorToInt((float)(z / CellM)));
        bool Raw(int cx, int cz, out Vector2 p, out float pick)
        {
            p = new Vector2((float)(((float)((float)(cx + 0.5f) + (float)(((float)((float)(2f * Hash(cx, cz, 1)) - 1f)) * Jitter))) * CellM), (float)(((float)((float)(cz + 0.5f) + (float)(((float)((float)(2f * Hash(cx, cz, 2)) - 1f)) * Jitter))) * CellM)); pick = Hash(cx, cz, 3);
            float s = Share(p.x, p.y); if (s <= 0f) return false;
            float thick = (float)(0.72f + (float)(0.55f * Noise.Fbm(Seed + 412, p.x, p.y, 1f / 38f, 2))); // thicker and thinner patches
            return pick < (float)(Mathf.Clamp(thick, 0.35f, 0.95f) * s);
        }
        float Hash(int cx, int cz, int k) => (float)Noise.Hash01(Seed, cx, cz, 900 + k);
        /// <summary>The tree of a cell, if one stands there</summary>
        public bool TreeInCell(Vector2Int c, out ForestTree t)
        {
            t = default; if (!Raw(c.x, c.y, out var p, out _)) return false;
            if (SM.Sqr((p - Start)) < StartClearM * StartClearM) return false;
            // the cells before it in order (left, and the row below): the later of two too near gives way, whatever else that one meets
            for (int k = 0; k < 4; k++) { int ox = k == 0 ? -1 : k - 2, oz = k == 0 ? 0 : -1; if (Raw(c.x + ox, c.y + oz, out var q, out _) && SM.Sqr((q - p)) < MinGapM * MinGapM) return false; }
            if (!Stands(p.x, p.y) || land.WaterWithin(p.x, p.y, 2f)) return false;
            if (KeepFree != null && KeepFree(p.x, p.y)) return false;
            float kind = Hash(c.x, c.y, 4), a = Hash(c.x, c.y, 5), b = Hash(c.x, c.y, 6), l = Hash(c.x, c.y, 7);
            t.Cell = c; t.Pos = p; t.LeanYaw = (float)(360f * Hash(c.x, c.y, 8));
            if (Burnt != null ? Burnt(p.x, p.y) : SM.Sqr((p - Start)) < StartBurntM * StartBurntM)
            {
                if (Hash(c.x, c.y, 9) > BurntStandShare) return false;
                // the crash's own charred stand's shares and heights (CrashWatchRig.Charred): six in ten a low stump, the rest a snag
                t.Burnt = true; bool low = kind < 0.6f; t.Kind = low ? ForestTreeKind.Stump : ForestTreeKind.Snag; t.ButtCm = SM.Lerp(12f, 24f, a);
                t.HeightM = low ? (float)(0.3f + (float)(0.5f * b)) : (float)(1.3f + (float)(1.7f * b)); t.TopCm = (float)(t.ButtCm * (low ? 0.92f : 0.7f)); t.LeanDeg = low ? 0f : (float)(3f + (float)(9f * l)); return true;
            }
            if (kind < 0.76f) { t.Kind = ForestTreeKind.Pole; t.ButtCm = SM.Lerp(11f, 22f, (float)(a * a)); t.TopCm = SM.Lerp(3f, 6f, b); t.HeightM = SM.Lerp(7f, 11f, b); t.LeanDeg = l < 0.08f ? SM.Lerp(8f, 20f, (float)(l / 0.08f)) : (float)(3f * l); }
            else if (kind < 0.92f) { t.Kind = ForestTreeKind.Snag; t.ButtCm = SM.Lerp(14f, 26f, a); t.TopCm = (float)(t.ButtCm * 0.6f); t.HeightM = SM.Lerp(1.8f, 4.5f, b); t.LeanDeg = (float)(5f * l); }
            else { t.Kind = ForestTreeKind.Stump; t.ButtCm = SM.Lerp(16f, 28f, a); t.TopCm = (float)(t.ButtCm * 0.9f); t.HeightM = SM.Lerp(0.35f, 0.8f, b); }
            return true;
        }
        public List<ForestTree> Near(float x, float z, float radiusM, List<ForestTree> into = null)
        {
            into ??= new List<ForestTree>(); var lo = CellOf((float)(x - radiusM), (float)(z - radiusM)); var hi = CellOf((float)(x + radiusM), (float)(z + radiusM)); float r2 = (float)(radiusM * radiusM);
            for (int cz = lo.y; cz <= hi.y; cz++) for (int cx = lo.x; cx <= hi.x; cx++) if (TreeInCell(new Vector2Int(cx, cz), out var t) && SM.Sqr((t.Pos - new Vector2(x, z))) <= r2) into.Add(t);
            return into;
        }
        public string Summary() => $"dead forest seed {Seed}: middle {Centre.x:0},{Centre.y:0}, {(float)(2f * RadiusM):0} m across, {SM.Mag((Centre - Start)):0} m from the start; {(float)(100f * DryShare):0} % of it can carry trees";
    }
}
#endif
