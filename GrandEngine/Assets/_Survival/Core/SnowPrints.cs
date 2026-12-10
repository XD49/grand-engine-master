using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Core
{
    // S0-MOVE-3: the fine snow layer. The ground grid (GroundData, 0.5 m) carries the physics: packed and loose snow per point.
    // It is too coarse to draw a trench (a soft groove) or a footprint. SnowPrints keeps a second, finer grid (Div points per
    // ground cell, 0.1 m at Div 5) that only records PRESSES: how far below the untouched snow top the surface was pushed at
    // each fine point. Where something was pressed, the fine mesh draws the snow (walls up to the untouched top, a floor where
    // the feet went) and the ground chunks hide their own vertices under it (GroundChunks.HideUnder), so the cut has walls.
    // Sparse: only pressed places cost memory or meshes. Draw only: the collider stays the ground's firm mesh.
    // Footprints (ANIM-1) press here with PressBox at the sole's height instead of changing the ground's snow.
    public sealed class SnowPrints : MonoBehaviour
    {
        public GroundData Data { get; private set; }
        public int Div { get; private set; } = 5;
        public float Fine => Data.Cell / Div;
        // the surface drop per metre of packed snow ((1 - density) / density for the pack's density), so the untouched top of a
        // packed point is its surface + packed x this
        public float SqueezePerPacked = 1.5f;
        public int TileCells = 8;              // ground cells per side of one fine mesh tile
        public int Rebuilds { get; private set; }
        public float LastRebuildMs { get; private set; }
        public int PressedPoints => press.Count;
        public int HiddenPoints => hidden.Count;
        public int Tiles => meshes.Count;

        readonly Dictionary<long, float> press = new Dictionary<long, float>(); // fine point -> metres below the untouched top
        readonly HashSet<int> hidden = new HashSet<int>();                       // ground points drawn by the fine mesh
        readonly Dictionary<int, MeshFilter> meshes = new Dictionary<int, MeshFilter>();
        readonly HashSet<int> dirty = new HashSet<int>();
        GroundChunks chunks; LookSettings look; Material material;
        int tilesX;

        public void Bind(GroundData data, GroundChunks groundChunks, LookSettings lookSettings, Material mat, int div = 5, float squeezePerPacked = 1.5f)
        {
            Clear();
            Data = data; chunks = groundChunks; look = lookSettings; material = mat; Div = Mathf.Max(1, div); SqueezePerPacked = squeezePerPacked;
            tilesX = Mathf.CeilToInt((data.Nx - 1) / (float)TileCells);
            Data.CellChanged += OnCellChanged;
            if (chunks) chunks.HideUnder = IsHidden;
        }

        public void Clear()
        {
            if (Data != null) Data.CellChanged -= OnCellChanged;
            if (chunks && chunks.HideUnder == (System.Func<int, int, bool>)IsHidden) chunks.HideUnder = null;
            foreach (var m in meshes.Values) if (m) { if (m.sharedMesh) Kill(m.sharedMesh); Kill(m.gameObject); }
            meshes.Clear(); press.Clear(); hidden.Clear(); dirty.Clear(); Rebuilds = 0;
        }
        void OnDestroy() => Clear();
        static void Kill(Object o) { if (Application.isPlaying) Destroy(o); else DestroyImmediate(o); }

        // draw the fine layer or not (the checks' before/after; presses are still recorded while off)
        public bool Drawn { get; private set; } = true;
        public void SetDrawn(bool on)
        {
            if (on == Drawn) return; Drawn = on;
            foreach (var m in meshes.Values) if (m) m.gameObject.SetActive(on && m.sharedMesh && m.sharedMesh.vertexCount > 0);
            if (!chunks) return;
            chunks.HideUnder = on ? IsHidden : (System.Func<int, int, bool>)null;
            foreach (var n in hidden) chunks.Touch(n % Data.Nx, n / Data.Nx);
            chunks.Flush();
        }

        public bool IsHidden(int i, int j) => Data != null && Data.InRange(i, j) && hidden.Contains(Data.Index(i, j));

        // ---- queries ----
        // the snow top as if nothing had pressed it (the packing in the ground grid squeezed the surface down; this undoes that)
        public float UntouchedTop(float x, float z) => Data.SurfaceHeight(x, z) + Data.PackedDepth(x, z) * SqueezePerPacked;
        float UntouchedTopAt(int i, int j) => Data.SurfaceAt(i, j) + Data.PackedAt(i, j) * SqueezePerPacked;
        // the drawn snow top here: the ground's surface where nothing pressed, else the untouched top minus the press
        public float TopHeight(float x, float z)
        {
            if (Data == null) return 0f;
            Data.Nearest(x, z, out int i, out int j);
            if (!hidden.Contains(Data.Index(i, j))) return Data.SurfaceHeight(x, z);
            return UntouchedTop(x, z) - PressAt(Mathf.RoundToInt((x - Data.Origin.x) / Fine), Mathf.RoundToInt((z - Data.Origin.y) / Fine));
        }
        public float PressAt(int fi, int fj) => press.TryGetValue(Key(fi, fj), out var p) ? p : 0f;
        static long Key(int fi, int fj) => ((long)fi << 32) | (uint)fj;

        // ---- presses ----
        // a round press (a body's track): every fine point within r goes down to floorY (never below the firm support)
        public int PressDisc(float x, float z, float r, float floorY)
        {
            int c = Mathf.CeilToInt(r / Fine), n = 0;
            int ci = Mathf.RoundToInt((x - Data.Origin.x) / Fine), cj = Mathf.RoundToInt((z - Data.Origin.y) / Fine);
            for (int fj = cj - c; fj <= cj + c; fj++) for (int fi = ci - c; fi <= ci + c; fi++)
            {
                float px = Data.Origin.x + fi * Fine, pz = Data.Origin.y + fj * Fine, dx = px - x, dz = pz - z;
                if (dx * dx + dz * dz > r * r) continue;
                if (PressPoint(fi, fj, px, pz, floorY)) n++;
            }
            return n;
        }

        // a sole: a box `halfLength` along `forward` and `halfWidth` across, pressed to floorY (ANIM-1's footprints)
        public int PressBox(Vector3 centre, Vector3 forward, float halfLength, float halfWidth, float floorY)
        {
            var f = new Vector2(forward.x, forward.z); if (f.sqrMagnitude < 1e-6f) f = Vector2.up; f.Normalize();
            var side = new Vector2(f.y, -f.x);
            float reach = Mathf.Sqrt(halfLength * halfLength + halfWidth * halfWidth);
            int c = Mathf.CeilToInt(reach / Fine), n = 0;
            int ci = Mathf.RoundToInt((centre.x - Data.Origin.x) / Fine), cj = Mathf.RoundToInt((centre.z - Data.Origin.y) / Fine);
            for (int fj = cj - c; fj <= cj + c; fj++) for (int fi = ci - c; fi <= ci + c; fi++)
            {
                float px = Data.Origin.x + fi * Fine, pz = Data.Origin.y + fj * Fine; var d = new Vector2(px - centre.x, pz - centre.z);
                if (Mathf.Abs(Vector2.Dot(d, f)) > halfLength || Mathf.Abs(Vector2.Dot(d, side)) > halfWidth) continue;
                if (PressPoint(fi, fj, px, pz, floorY)) n++;
            }
            return n;
        }

        bool PressPoint(int fi, int fj, float px, float pz, float floorY)
        {
            if (!Data.Contains(px, pz)) return false;
            float top = UntouchedTop(px, pz), floor = Mathf.Max(floorY, Data.FirmHeight(px, pz));
            float want = top - floor; if (want <= 0.005f) return false;
            long k = Key(fi, fj);
            if (press.TryGetValue(k, out var had) && had >= want - 0.002f) return false;
            press[k] = want;
            // every ground point within one cell is drawn by the fine mesh from now on (so a cell holding a press is fully fine)
            Data.Nearest(px, pz, out int i, out int j);
            for (int dj = -2; dj <= 2; dj++) for (int di = -2; di <= 2; di++)
            {
                int ii = i + di, jj = j + dj; if (!Data.InRange(ii, jj)) continue;
                float ex = Data.Origin.x + ii * Data.Cell - px, ez = Data.Origin.y + jj * Data.Cell - pz;
                if (ex * ex + ez * ez <= Data.Cell * Data.Cell * 1.0001f) Hide(ii, jj);
            }
            MarkTiles(i, j);
            return true;
        }

        void Hide(int i, int j)
        {
            if (!hidden.Add(Data.Index(i, j))) return;
            if (chunks) chunks.Touch(i, j);
            MarkTiles(i, j);
        }

        // the ground changed (packing, digging, new snow): a packed point is drawn fine (its untouched top is above its surface)
        void OnCellChanged(int i, int j)
        {
            if (Data.PackedAt(i, j) > 0f) Hide(i, j);
            if (hidden.Contains(Data.Index(i, j))) MarkTiles(i, j);
        }

        void MarkTiles(int i, int j)
        {
            for (int dj = -1; dj <= 1; dj++) for (int di = -1; di <= 1; di++)
            {
                int ii = i + di, jj = j + dj; if (!Data.InRange(ii, jj)) continue;
                dirty.Add(Mathf.Min(jj / TileCells, int.MaxValue) * tilesX + Mathf.Min(ii / TileCells, tilesX - 1));
            }
        }

        // ---- the fine mesh ----
        public void Flush()
        {
            if (dirty.Count == 0 || Data == null) return;
            float t0 = Time.realtimeSinceStartup;
            foreach (var t in dirty) { BuildTile(t % tilesX, t / tilesX); Rebuilds++; }
            dirty.Clear();
            LastRebuildMs = (Time.realtimeSinceStartup - t0) * 1000f;
        }
        void LateUpdate() => Flush();

        float HeightAt(int fi, int fj)
        {
            // bilinear untouched top on the ground grid, from the points (so a fine edge on a ground edge matches the chunk exactly)
            float u = fi / (float)Div, v = fj / (float)Div;
            int i0 = Mathf.Clamp(Mathf.FloorToInt(u), 0, Data.Nx - 2), j0 = Mathf.Clamp(Mathf.FloorToInt(v), 0, Data.Nz - 2);
            float tx = Mathf.Clamp01(u - i0), tz = Mathf.Clamp01(v - j0);
            float a = UntouchedTopAt(i0, j0), b = UntouchedTopAt(i0 + 1, j0), c = UntouchedTopAt(i0, j0 + 1), d = UntouchedTopAt(i0 + 1, j0 + 1);
            return Mathf.Lerp(Mathf.Lerp(a, b, tx), Mathf.Lerp(c, d, tx), tz) - PressAt(fi, fj);
        }

        void BuildTile(int tx, int tz)
        {
            int key = tz * tilesX + tx;
            var vs = new List<Vector3>(); var ns = new List<Vector3>(); var cs = new List<Color>(); var tris = new List<int>();
            int ci0 = tx * TileCells, cj0 = tz * TileCells, ci1 = Mathf.Min(ci0 + TileCells, Data.Nx - 1), cj1 = Mathf.Min(cj0 + TileCells, Data.Nz - 1);
            float f = Fine; int w = Div + 1;
            Color snow = look != null ? GroundChunks.ToLinear(look.snow) : Color.white;
            for (int cj = cj0; cj < cj1; cj++) for (int ci = ci0; ci < ci1; ci++)
            {
                if (!IsHidden(ci, cj) && !IsHidden(ci + 1, cj) && !IsHidden(ci, cj + 1) && !IsHidden(ci + 1, cj + 1)) continue;
                int b = vs.Count;
                Color baseCol = look != null ? GroundChunks.ToLinear(GroundChunks.ColourAt(Data, look, ci, cj)) : snow;
                for (int sj = 0; sj <= Div; sj++) for (int si = 0; si <= Div; si++)
                {
                    int fi = ci * Div + si, fj = cj * Div + sj;
                    float h = HeightAt(fi, fj), p = PressAt(fi, fj);
                    vs.Add(new Vector3(Data.Origin.x + fi * f, h, Data.Origin.y + fj * f));
                    float l = HeightAt(fi - 1, fj), r = HeightAt(fi + 1, fj), dn = HeightAt(fi, fj - 1), up = HeightAt(fi, fj + 1);
                    ns.Add(new Vector3(-(r - l) / (2f * f), 1f, -(up - dn) / (2f * f)).normalized);
                    // trodden snow is a little greyer than fresh: the floor reads against the walls even in flat light
                    cs.Add(Color.Lerp(baseCol, baseCol * 0.78f, Mathf.Clamp01(p / 0.3f)));
                }
                for (int sj = 0; sj < Div; sj++) for (int si = 0; si < Div; si++)
                {
                    int a = b + sj * w + si;
                    tris.Add(a); tris.Add(a + w); tris.Add(a + 1);
                    tris.Add(a + 1); tris.Add(a + w); tris.Add(a + w + 1);
                }
            }
            meshes.TryGetValue(key, out var mf);
            if (vs.Count == 0) { if (mf) { mf.sharedMesh.Clear(); mf.gameObject.SetActive(false); } return; }
            if (!mf)
            {
                var g = new GameObject($"Snow prints {tx},{tz}"); g.transform.SetParent(transform, false);
                mf = g.AddComponent<MeshFilter>(); mf.sharedMesh = new Mesh { name = $"Snow prints {tx},{tz}" };
                g.AddComponent<MeshRenderer>().sharedMaterial = material; meshes[key] = mf;
            }
            mf.gameObject.SetActive(Drawn);
            var m = mf.sharedMesh; m.Clear();
            m.indexFormat = vs.Count > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16;
            m.SetVertices(vs); m.SetNormals(ns); m.SetColors(cs); m.SetTriangles(tris, 0); m.RecalculateBounds();
        }
    }
}
