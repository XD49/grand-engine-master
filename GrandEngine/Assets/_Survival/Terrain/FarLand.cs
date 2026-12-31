using System.Collections.Generic;
using System.Threading.Tasks;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Terrain
{
    // TERRAIN-1 judging view: the land past the walked ring, drawn coarse straight from the generator (so it goes on past the
    // patch: the mountains fill the sky). Inside the patch: 128 m tiles of 4 m cells, with a hole wherever the real ground chunk
    // is drawn (no overlap, no flicker); outside: 512 m tiles of 16 m cells. Drawing only: no colliders.
    public sealed class FarLand : MonoBehaviour
    {
        public const float InnerTile = 128f, InnerCell = 4f, OuterTile = 512f, OuterCell = 16f, MidCell = 8f, MidReach = 1600f;
        public float InnerDrop = 0.5f, OuterDrop = 0.6f;
        public int Tiles => tiles.Count;
        public float BuildMs { get; private set; }
        /// <summary>FAR-LAND-1: the middle this land is laid round, m: his start place on the 12 km land (to a whole inner tile), the world's middle on today's land</summary>
        public Vector2 Middle { get; private set; }

        sealed class Tile { public Vector2 o; public float size, cell; public int n; public float[] h; public LandKeep.FarTile kept; public Mesh mesh; public bool inner; public ulong mask = ulong.MaxValue; }
        readonly List<Tile> tiles = new List<Tile>();
        GroundChunks chunks; TerrainGen gen;

        public void Build(TerrainGen g, float patchSize, float farRadius, LookSettings look, Material mat, GroundChunks near, List<LandKeep.FarTile> kept = null, bool keep = false)
        {
            Clear(); gen = g; chunks = near;
            // FAR-LAND-1: on the 12 km land he starts up to some km from the world's middle, and the ground past the near ring was not drawn there at all. The near ground's focus is his start place
            var world = GetComponentInParent<TerrainOne>(); Middle = world && world.Land12kOn && near ? new Vector2(Mathf.Round(near.Focus.x / InnerTile) * InnerTile, Mathf.Round(near.Focus.z / InnerTile) * InnerTile) : Vector2.zero;
            float t0 = Time.realtimeSinceStartup;
            float half = Mathf.Ceil(patchSize * 0.5f / InnerTile) * InnerTile;
            for (float z = -half; z < half - 0.01f; z += InnerTile) for (float x = -half; x < half - 0.01f; x += InnerTile)
                tiles.Add(new Tile { o = Middle + new Vector2(x, z), size = InnerTile, cell = InnerCell, inner = true });
            float far = Mathf.Ceil(farRadius / OuterTile) * OuterTile;
            for (float z = -far; z < far - 0.01f; z += OuterTile) for (float x = -far; x < far - 0.01f; x += OuterTile)
            {
                bool inPatch = x >= -half - 0.01f && x + OuterTile <= half + 0.01f && z >= -half - 0.01f && z + OuterTile <= half + 0.01f;
                // out to MidReach the cells are 8 m: 16 m cells drew a cliff's lip as a saw-tooth in the high view (1c)
                float mid = new Vector2(x + OuterTile * 0.5f, z + OuterTile * 0.5f).magnitude;
                if (!inPatch) tiles.Add(new Tile { o = Middle + new Vector2(x, z), size = OuterTile, cell = mid < MidReach ? MidCell : OuterCell });
            }
            // LAND-KEEP-1: the tiles' heights and vertices from the start before this one (never changed after they are made; the triangles follow the near ring and are new)
            if (kept != null && kept.Count == tiles.Count) for (int k = 0; k < tiles.Count; k++) { var t = tiles[k]; var q = kept[k]; if (q.X == t.o.x && q.Z == t.o.y && q.Size == t.size && q.Cell == t.cell) { t.kept = q; t.h = q.H; } }
            // heights on worker threads (one ring of extra points for the normals)
            Parallel.For(0, tiles.Count, k =>
            {
                var t = tiles[k]; t.n = Mathf.RoundToInt(t.size / t.cell); int w = t.n + 3; if (t.h != null) return; t.h = new float[w * w];
                for (int j = 0; j < w; j++) for (int i = 0; i < w; i++) t.h[j * w + i] = g.Height(t.o.x + (i - 1) * t.cell, t.o.y + (j - 1) * t.cell);
            });
            var block = new MaterialPropertyBlock(); block.SetFloat("_NoShadows", 1f); if (look != null) block.SetColor("_SnowColor", look.snow);
            block.SetFloat("_BareDayMul", 0f); block.SetFloat("_FogMax", g.Valley != null ? g.Shape.valley.farHazeMax : 1f); // BIOME-1: the walls read through the haze
            foreach (var t in tiles)
            {
                var go = new GameObject(t.inner ? "Far in" : "Far out"); go.transform.SetParent(transform, false);
                var mf = go.AddComponent<MeshFilter>(); var mr = go.AddComponent<MeshRenderer>(); mr.sharedMaterial = mat; mr.SetPropertyBlock(block);
                mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; mr.receiveShadows = false; // the near ground's edge cast thin dark lines up the far walls
                t.mesh = new Mesh { name = go.name, indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 }; mf.sharedMesh = t.mesh;
                Fill(t, look);
            }
            if (keep) { LandKeep.Far = new List<LandKeep.FarTile>(tiles.Count); foreach (var t in tiles) LandKeep.Far.Add(t.kept); }
            Holes(true);
            if (chunks != null) chunks.RingChanged += OnRing;
            BuildMs = (Time.realtimeSinceStartup - t0) * 1000f;
        }

        void Fill(Tile t, LookSettings look)
        {
            if (t.kept != null) { Put(t, t.kept.V, t.kept.N, t.kept.C, t.kept.U); return; }
            int w = t.n + 1, hw = t.n + 3, ng = w * w, nv = ng + 8 * w; float drop = t.inner ? InnerDrop : OuterDrop;
            var vs = new Vector3[nv]; var ns = new Vector3[nv]; var cs = new Color[nv]; var uv = new Vector2[nv]; var degs = new float[ng];
            for (int k = 0; k < nv; k++) uv[k] = new Vector2(0f, 1f); // the same shader path as the near ground (bare ground, no snow), so both shade alike
            for (int j = 0; j < w; j++) for (int i = 0; i < w; i++)
            {
                int v = j * w + i, k = (j + 1) * hw + (i + 1);
                float l = t.h[k - 1], r = t.h[k + 1], b = t.h[k - hw], f = t.h[k + hw];
                // on a steep wall the coarse surface can stand above the fine one by about half a cell's rise: drop it by that too
                float steep = t.inner ? Mathf.Min(8f, 0.5f * Mathf.Sqrt((r - l) * (r - l) + (f - b) * (f - b)) * 0.5f) : 0f;
                vs[v] = new Vector3(t.o.x + i * t.cell, t.h[k] - drop - steep, t.o.y + j * t.cell);
                var nn = new Vector3(l - r, 2f * t.cell, b - f).normalized; ns[v] = nn;
                degs[v] = Mathf.Acos(Mathf.Clamp01(nn.y)) * Mathf.Rad2Deg;
            }
            // the colour from the slope eased over the 3 x 3 vertices round each: a kind change inside one cell zig-zagged
            // across its triangles (the saw-tooth on far cliff lips in the high view, 1c)
            for (int j = 0; j < w; j++) for (int i = 0; i < w; i++)
            {
                float sum = 0f; int c = 0;
                for (int dj = -1; dj <= 1; dj++) for (int di = -1; di <= 1; di++)
                {
                    int ii = i + di, jj = j + dj; if (ii < 0 || jj < 0 || ii >= w || jj >= w) continue;
                    sum += degs[jj * w + ii]; c++;
                }
                cs[j * w + i] = look != null ? GroundChunks.ToLinear(Blend(look, sum / c) * Tone(vs[j * w + i].x, vs[j * w + i].z)) : Color.grey;
                // FAR-SNOW (director 12-17): the far land carries snow by the near land's start rule (TerrainGen.SetPoint): born snow
                // on dry ground and ice, none on rock (rockFromDeg, the eased slope) or open water, the shore's lip share; drawn by the
                // same shader path and snow colour as the near ground (uv0.x = cover, y = 1)
                if (look != null && FarSnow) uv[j * w + i] = new Vector2(SnowCover(look, vs[j * w + i].x, vs[j * w + i].z, sum / c), 1f);
            }
            // a skirt round the tile: each edge vertex again, lower, so no crack shows where tiles of different cells meet
            float sd = t.cell * 2.5f; int sv = ng;
            for (int e = 0; e < 4; e++) for (int k = 0; k < w; k++)
            {
                int gv = e == 0 ? k : e == 1 ? (w - 1) * w + k : e == 2 ? k * w : k * w + w - 1;
                vs[sv] = vs[gv]; ns[sv] = ns[gv]; cs[sv] = cs[gv]; uv[sv] = uv[gv]; sv++;
                vs[sv] = vs[gv] - new Vector3(0f, sd, 0f); ns[sv] = ns[gv]; cs[sv] = cs[gv]; uv[sv] = uv[gv]; sv++;
            }
            t.kept = new LandKeep.FarTile { X = t.o.x, Z = t.o.y, Size = t.size, Cell = t.cell, H = t.h, V = vs, N = ns, C = cs, U = uv };
            Put(t, vs, ns, cs, uv);
        }
        void Put(Tile t, Vector3[] vs, Vector3[] ns, Color[] cs, Vector2[] uv)
        {
            t.mesh.Clear(); t.mesh.SetVertices(vs); t.mesh.SetNormals(ns); t.mesh.SetColors(cs); t.mesh.SetUVs(0, uv);
            t.mesh.SetTriangles(Triangles(t), 0, false); t.mesh.RecalculateBounds();
        }

        // FOG-DAY 2 (director 12-17): a day-fog lift lowers the far land's own fog share (else its haze cap keeps the peaks hidden)
        public float FogMax { get; private set; } = -1f;
        public void SetFogMax(float v)
        {
            if (Mathf.Abs(v - FogMax) < 0.002f) return; FogMax = v;
            var b = new MaterialPropertyBlock();
            foreach (var r in GetComponentsInChildren<MeshRenderer>(true)) { r.GetPropertyBlock(b); b.SetFloat("_FogMax", v); b.SetFloat("_BareDayMul", 0f); r.SetPropertyBlock(b); }
        }
        public static bool FarSnow = true; // FAR-SNOW off = the old bare far land (A/B)
        float SnowCover(LookSettings look, float x, float z, float deg)
        {
            // rock at rockFromDeg and steeper; the far cells are 4-16 m, so the edge eases over +-3 deg (a hard cut drew stairs)
            float rk = gen.Shape.rockFromDeg, bare = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(rk - 3f, rk + 3f, deg));
            float wl = gen.WaterLevel(x, z, out float iceM, out float share), h = gen.Height(x, z);
            float snow = !(wl > h) || iceM >= GroundData.MinWalkIce ? gen.BornSnowM * (1f - bare) * share : 0f;
            return Mathf.Clamp01(snow / Mathf.Max(0.01f, look.snowCoverDepth));
        }

        // BIOME-1: the valley's walls read dark from its floor (wooded and rocky sides, spruce islands); the floor stays light
        float Tone(float x, float z)
        {
            var v = gen.Valley; if (v == null) return 1f; var s = gen.Shape.valley;
            switch (v.Sub(x, z))
            {
                case SubBiome.Side: case SubBiome.Ravine: return s.farSideTone;
                case SubBiome.Spruce: return s.farSpruceTone;
                case SubBiome.Burned: return s.farBurnedTone;
                default: return 1f;
            }
        }
        // far cells are 4-16 m: a hard kind per vertex draws stairs, so the colour eases between kinds by slope
        Color Blend(LookSettings look, float deg)
        {
            float rub = gen.Shape.rubbleFromDeg, rock = gen.Shape.rockFromDeg;
            var c = Color.Lerp(look.frozenSoil, look.rubble, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(rub - 8f, rub + 4f, deg)));
            return Color.Lerp(c, look.rock, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(rock - 10f, rock + 4f, deg)));
        }

        // the quads of an inner tile that a drawn ground chunk covers are left out
        int[] Triangles(Tile t)
        {
            int w = t.n + 1; var tris = new List<int>(t.n * t.n * 6);
            for (int j = 0; j < t.n; j++) for (int i = 0; i < t.n; i++)
            {
                if (t.inner && Inside(t.o.x + (i + 0.5f) * t.cell, t.o.y + (j + 0.5f) * t.cell, t.cell)) continue;
                int a = j * w + i, hw = t.n + 3, k = (j + 1) * hw + (i + 1);
                // split each quad along the diagonal whose ends are closest in height: it follows the ridges and gullies, so a
                // far slope's edge does not draw as a saw-tooth (a fixed diagonal cut across them every other cell)
                if (Mathf.Abs(t.h[k] - t.h[k + hw + 1]) <= Mathf.Abs(t.h[k + 1] - t.h[k + hw]))
                { tris.Add(a); tris.Add(a + w); tris.Add(a + w + 1); tris.Add(a); tris.Add(a + w + 1); tris.Add(a + 1); }
                else { tris.Add(a); tris.Add(a + w); tris.Add(a + 1); tris.Add(a + 1); tris.Add(a + w); tris.Add(a + w + 1); }
            }
            int ng = w * w;
            for (int e = 0; e < 4; e++) for (int k = 0; k < w - 1; k++)
            {
                if (t.inner)
                {
                    // no skirt where the edge runs inside the drawn ring (it would hang under the near ground for nothing)
                    float ex = e == 3 ? t.o.x + t.size : e == 2 ? t.o.x : t.o.x + (k + 0.5f) * t.cell, ez = e == 1 ? t.o.y + t.size : e == 0 ? t.o.y : t.o.y + (k + 0.5f) * t.cell;
                    if (Inside(ex, ez, t.cell)) continue;
                }
                int a = ng + e * 2 * w + 2 * k;
                tris.Add(a); tris.Add(a + 1); tris.Add(a + 2); tris.Add(a + 2); tris.Add(a + 1); tris.Add(a + 3);
                tris.Add(a); tris.Add(a + 2); tris.Add(a + 1); tris.Add(a + 2); tris.Add(a + 3); tris.Add(a + 1);
            }
            return tris.ToArray();
        }
        // cut only quads with drawn ground all round them: the rim quads stay under the ring's edge (dropped), so no crack shows
        bool Inside(float x, float z, float c)
        {
            for (int dz = -1; dz <= 1; dz++) for (int dx = -1; dx <= 1; dx++) if (!Covered(x + dx * c, z + dz * c)) return false;
            return true;
        }
        bool Covered(float x, float z)
        {
            if (chunks == null || chunks.Data == null) return false;
            // TERRAIN-1b: the far land moves back with the window's shifts; the chunks stay in the window's own frame
            x += transform.localPosition.x; z += transform.localPosition.z;
            float cs = chunks.CellsPerChunk * chunks.Data.Cell;
            return chunks.Drawn(Mathf.FloorToInt((x - chunks.Data.Origin.x) / cs), Mathf.FloorToInt((z - chunks.Data.Origin.y) / cs));
        }
        // which of the ground chunks under an inner tile are drawn (one bit each; changes = new triangles)
        ulong Mask(Tile t)
        {
            if (chunks == null || chunks.Data == null) return 0UL;
            float cs = chunks.CellsPerChunk * chunks.Data.Cell; ulong m = 0UL; int bit = 0;
            // one chunk past the tile on every side too: the kept rim depends on the neighbours
            for (float z = t.o.y - cs * 0.5f; z < t.o.y + t.size + cs; z += cs) for (float x = t.o.x - cs * 0.5f; x < t.o.x + t.size + cs; x += cs, bit++)
                if (bit < 64 && Covered(x, z)) m |= 1UL << bit;
            return m;
        }
        bool ringDirty;
        void OnRing() => ringDirty = true;
        void LateUpdate() { using (pLate.Auto()) if (ringDirty && !(chunks && chunks.ShiftedThisFrame)) { ringDirty = false; Holes(false); } }
        static readonly Unity.Profiling.ProfilerMarker pLate = new("GE.FarLand.Late");
        void Holes(bool all)
        {
            foreach (var t in tiles)
            {
                if (!t.inner) continue;
                var m = Mask(t); if (!all && m == t.mask) continue;
                t.mask = m; t.mesh.SetTriangles(Triangles(t), 0, false);
            }
        }

        void Clear()
        {
            if (chunks != null) chunks.RingChanged -= OnRing;
            foreach (var t in tiles) if (t.mesh) Gone(t.mesh);
            tiles.Clear();
            for (int c = transform.childCount - 1; c >= 0; c--) Gone(transform.GetChild(c).gameObject);
        }
        static void Gone(Object o) { if (Application.isPlaying) Destroy(o); else DestroyImmediate(o); }
        void OnDestroy() => Clear();
    }
}
