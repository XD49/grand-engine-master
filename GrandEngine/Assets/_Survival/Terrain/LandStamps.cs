using System;
using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Terrain
{
    // CRASH-REBUILD-1 step 2 (the director 12-28: "Yes crash shape the land. All thing can shape the land to help the biomes or its
    // land mark procedule generation."). THE STAMP RULE, for any landmark:
    // a stamp is a small change to the land's height made from the seed alone: a place (a line from A to B, a point when they are equal),
    // a footprint (full inside HalfWidth), a soft rim (eased to nothing over Rim), a height change, and an optional ground tint.
    // A landmark is a list of stamps plus a list of pieces. Stamps are in the land BEFORE the near ground and the far land are made, so
    // every reader of the land's height (ground, far land, snow, trees, the machines' map) gets the same shaped land, and a land made again from
    // the same seed is the same land. With no stamps the height is the bare land's, bit for bit.
    public enum LandStampMode : byte
    {
        Add = 0,   // height += Depth (at A) .. DepthB (at B), times the footprint's weight. Negative cuts (a gouge), positive piles (a bank)
        Level = 1, // height is drawn toward a plane: LevelA at A .. LevelB at B, by the footprint's weight (a bed for something to stand on)
    }
    public sealed class LandStamp
    {
        public string Name;
        public LandStampMode Mode;
        public Vector2 A, B;          // world xz
        public float HalfWidth, Rim;  // m
        public float Depth, DepthB;   // Add: m at A and at B
        public float LevelA, LevelB;  // Level: the plane's height at A and at B
        public int Chain;             // Add stamps laid one after another with the same Chain (not 0) act as ONE bent stamp: where they overlap only the strongest counts, so a joint is never cut twice
        public float Tint;            // 0..1: how burnt the ground is inside (the ground's colour reads it; the height does not)
        internal float x0, x1, z0, z1, abx, abz, inv;
        internal void Prepare()
        {
            float r = HalfWidth + Mathf.Max(Rim, 0f);
            x0 = Mathf.Min(A.x, B.x) - r; x1 = Mathf.Max(A.x, B.x) + r; z0 = Mathf.Min(A.y, B.y) - r; z1 = Mathf.Max(A.y, B.y) + r;
            abx = B.x - A.x; abz = B.y - A.y; float l2 = abx * abx + abz * abz; inv = l2 > 1e-8f ? 1f / l2 : 0f;
        }
        // the footprint's weight at a point (1 inside, eased to 0 across the rim) and how far along A..B the point lies (0..1)
        public float Weight(float x, float z, out float t)
        {
            t = 0f; if (x < x0 || x > x1 || z < z0 || z > z1) return 0f;
            t = Mathf.Clamp01(((x - A.x) * abx + (z - A.y) * abz) * inv);
            float dx = x - (A.x + abx * t), dz = z - (A.y + abz * t), d = Mathf.Sqrt(dx * dx + dz * dz);
            if (d <= HalfWidth) return 1f; if (Rim <= 0f || d >= HalfWidth + Rim) return 0f;
            float u = 1f - (d - HalfWidth) / Rim; return u * u * (3f - 2f * u);
        }
    }
    public sealed class LandStamps
    {
        readonly List<LandStamp> list = new List<LandStamp>(); float x0 = float.MaxValue, x1 = float.MinValue, z0 = float.MaxValue, z1 = float.MinValue;
        public int Count => list.Count; public IReadOnlyList<LandStamp> List => list;
        public void Add(LandStamp s)
        {
            s.Prepare(); list.Add(s); x0 = Mathf.Min(x0, s.x0); x1 = Mathf.Max(x1, s.x1); z0 = Mathf.Min(z0, s.z0); z1 = Mathf.Max(z1, s.z1);
        }
        public bool Covers(float x, float z) => list.Count > 0 && x >= x0 && x <= x1 && z >= z0 && z <= z1;
        // the bare height in, the shaped height out. Stamps act in the order they were added.
        public float Apply(float x, float z, float h)
        {
            if (x < x0 || x > x1 || z < z0 || z > z1) return h;
            for (int k = 0; k < list.Count; k++)
            {
                var s = list[k]; float w = s.Weight(x, z, out float t);
                if (s.Chain != 0 && s.Mode == LandStampMode.Add)
                {
                    int c = s.Chain; for (int m = k + 1; m < list.Count && list[m].Chain == c && list[m].Mode == LandStampMode.Add; m++) { float wm = list[m].Weight(x, z, out float tm); if (wm > w) { w = wm; t = tm; s = list[m]; } k = m; }
                }
                if (w <= 0f) continue;
                if (s.Mode == LandStampMode.Add) h += (s.Depth + (s.DepthB - s.Depth) * t) * w;
                else h += (s.LevelA + (s.LevelB - s.LevelA) * t - h) * w;
            }
            return h;
        }
        public float TintAt(float x, float z)
        {
            if (x < x0 || x > x1 || z < z0 || z > z1) return 0f; float tint = 0f;
            for (int k = 0; k < list.Count; k++) { var s = list[k]; if (s.Tint <= 0f) continue; float w = s.Weight(x, z, out _); if (w > 0f) tint = Mathf.Max(tint, s.Tint * w); }
            return tint;
        }

        // Landmarks add their stamps here. Each maker is called once for every land that is made, with the bare land to read and the start site, before
        // anything is built on it. A maker must use only the seed and the bare land, so the same seed gives the same stamps.
        public static readonly List<Action<TerrainGen, Vector3>> Makers = new List<Action<TerrainGen, Vector3>>();
        public static void Fill(TerrainGen g, Vector3 startSite)
        {
            g.Stamps = new LandStamps();
            foreach (var m in Makers) { try { m(g, startSite); } catch (Exception e) { Debug.LogException(e); } }
            if (g.Stamps.Count > 0) Debug.Log($"LAND stamps: {g.Stamps.Count} in the land of seed {g.Seed}, inside x {g.Stamps.x0:0} to {g.Stamps.x1:0}, z {g.Stamps.z0:0} to {g.Stamps.z1:0}");
        }
    }
}
