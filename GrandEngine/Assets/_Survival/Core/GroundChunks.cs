using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Core
{
    // Draws a GroundData as square chunks (one mesh + MeshCollider each) and rebuilds only the chunks whose cells changed.
    // The mesh is the walked SURFACE (ground + snow). Colour is per vertex: the ground kind (blended over the neighbours, so rock
    // edges are smooth, not stepped per quad) covered by white as the snow deepens.
    // SMOOTH-1 (drawing only): the vertex colour is the bare ground's; the snow cover rides in uv0 (x = cover 0..1, y = 1 "cut the
    // snow edge in the shader"), so GroundVertexLit draws the snow edge per pixel on a soft, noisy line inside the cell, not
    // per 0.5 m vertex. Each quad is split on the diagonal whose two corners are closest in height, so ridges and drift edges
    // running across the grid do not saw-tooth. The data, the walker (bilinear on the data) and the rules are untouched.
    // S0-MOVE-2 (opt-in): with CollideOnFirm the collider is a second mesh on the FIRM heights (ground + packed snow), so walkers
    // sink into loose snow while the drawn surface stays the loose snow top. Off (default) = the collider is the drawn mesh, as before.
    [DefaultExecutionOrder(-100)] // PERF-1 (d): Update bakes a waiting collider under a body before any walker moves
    public sealed class GroundChunks : MonoBehaviour
    {
        public GroundData Data { get; private set; }
        public int CellsPerChunk { get; private set; }
        public int ChunksX { get; private set; }
        public int ChunksZ { get; private set; }
        public int Rebuilds { get; private set; }  // chunk rebuilds after the first build (checks read it)
        public float LastRebuildMs { get; private set; }

        public bool CollideOnFirm { get; private set; }
        // switch the collider between the drawn surface and the firm support; rebuilds every chunk now (or at the next Flush/Build)
        public void SetCollideOnFirm(bool on, bool rebuildNow = true)
        {
            if (on == CollideOnFirm) return;
            CollideOnFirm = on;
            if (filters == null) return;
            for (int n = 0; n < filters.Length; n++) { dirty.Add(n); whole.Add(n); bakedFirm[n] = null; }
            if (rebuildNow) Flush();
        }

        // S0-MOVE-3 (opt-in): points a finer layer draws instead (SnowPrints). Their drawn vertex drops under the firm support,
        // so the chunk hides beneath the fine mesh there; the collider is not touched. Null (default) = everything drawn as before.
        public System.Func<int, int, bool> HideUnder;
        public const float HiddenDrop = 0.3f;
        // mark the chunks around a point for a rebuild (a hidden point changed)
        public void Touch(int i, int j)
        {
            if (Data == null || filters == null) return;
            if (Data.InRegionMark) MarkBox(i, j, i, j, false); // the box mark decides whether to redraw; the next redraw must take this point with it
            else OnCellChanged(i, j);
        }

        LookSettings look; Material material; MaterialPropertyBlock block;

        // TERRAIN-1 (opt-in): ring mode. Only the chunks within RingNear m of Focus are drawn and collided; a drawn chunk is dropped
        // past RingFar m. A big grid (the 1 km patch: about 1000 chunks) then costs only the ring. Off (RingNear 0, the default) =
        // every chunk made at Build, as before. Set it before Build.
        public float RingNear, RingFar; public int RingBuildsPerFrame = 3;
        public bool RingMode => RingNear > 0f;
        public int Shown => shown.Count;
        public event System.Action RingChanged;       // a chunk was drawn for the first time or dropped (the far land reads it)
        readonly HashSet<int> shown = new HashSet<int>(); readonly List<int> ringList = new List<int>();
        // is chunk (cx, cz) drawn now (made and meshed)
        public bool Drawn(int cx, int cz)
        {
            if (filters == null || cx < 0 || cz < 0 || cx >= ChunksX || cz >= ChunksZ) return false;
            int n = cz * ChunksX + cx; return filters[n] != null && shownTop[n] != null;
        }
        float RectDist(int n)
        {
            float cs = CellsPerChunk * Data.Cell, x0 = Data.Origin.x + (n % ChunksX) * cs, z0 = Data.Origin.y + (n / ChunksX) * cs;
            float dx = Mathf.Max(0f, Mathf.Max(x0 - Focus.x, Focus.x - (x0 + cs))), dz = Mathf.Max(0f, Mathf.Max(z0 - Focus.z, Focus.z - (z0 + cs)));
            return Mathf.Sqrt(dx * dx + dz * dz);
        }
        void Show(int n)
        {
            int cx = n % ChunksX, cz = n / ChunksX;
            var g = new GameObject($"Chunk {cx},{cz}"); g.transform.SetParent(transform, false);
            filters[n] = g.AddComponent<MeshFilter>(); var mr = g.AddComponent<MeshRenderer>(); mr.sharedMaterial = material; mr.SetPropertyBlock(block);
            // TERRAIN-1b: the collider on its own child, so a redraw after a shift (the drawn mesh back at zero) can leave the
            // collider where its baked mesh belongs until its next bake; a shared transform put it a whole shift off
            var c = new GameObject($"Chunk {cx},{cz} ground"); c.transform.SetParent(g.transform, false);
            colliders[n] = c.AddComponent<MeshCollider>(); shown.Add(n);
        }
        void Hide(int n)
        {
            if (filters[n] == null) return;
            if (filters[n].sharedMesh) Gone(filters[n].sharedMesh);
            if (firmMeshes[n]) Gone(firmMeshes[n]);
            Gone(filters[n].gameObject);
            filters[n] = null; colliders[n] = null; firmMeshes[n] = null; shownTop[n] = shownCover[n] = shownPacked[n] = null; bakedFirm[n] = null;
            dirty.Remove(n); stale.Remove(n); tracked.Remove(n); shown.Remove(n); touched.Remove(n); whole.Remove(n); Drop(n);
        }
        static void Gone(Object o) { if (Application.isPlaying) Destroy(o); else DestroyImmediate(o); } // the edit-mode tests drive the ring too
        // ring mode: drop the far chunks, then draw the nearest missing ones (all of them when `all`: the start, a teleport)
        public void UpdateRing(bool all = false)
        {
            if (!RingMode || filters == null) return;
            bool changed = false;
            ringList.Clear(); foreach (var n in shown) if (RectDist(n) > Mathf.Max(RingFar, RingNear + CellsPerChunk * Data.Cell)) ringList.Add(n);
            for (int k = 0; k < ringList.Count; k++) { Hide(ringList[k]); changed = true; }
            float cs = CellsPerChunk * Data.Cell;
            int cx0 = Mathf.Max(0, Mathf.FloorToInt((Focus.x - RingNear - Data.Origin.x) / cs)), cx1 = Mathf.Min(ChunksX - 1, Mathf.FloorToInt((Focus.x + RingNear - Data.Origin.x) / cs));
            int cz0 = Mathf.Max(0, Mathf.FloorToInt((Focus.z - RingNear - Data.Origin.y) / cs)), cz1 = Mathf.Min(ChunksZ - 1, Mathf.FloorToInt((Focus.z + RingNear - Data.Origin.y) / cs));
            ringList.Clear();
            for (int cz = cz0; cz <= cz1; cz++) for (int cx = cx0; cx <= cx1; cx++) { int n = cz * ChunksX + cx; if (filters[n] == null && RectDist(n) <= RingNear) ringList.Add(n); }
            if (ringList.Count > 0)
            {
                ringList.Sort((a, b) => RectDist(a).CompareTo(RectDist(b)));
                int nearN = 0; while (nearN < ringList.Count && RectDist(ringList[nearN]) <= NearAllM) nearN++; // GAP-1: the near ones all now
                int make = all ? ringList.Count : Mathf.Min(ringList.Count, Mathf.Max(nearN, RingBuildsPerFrame));
                for (int k = 0; k < make; k++) { int n = ringList[k]; Show(n); Rebuild(n % ChunksX, n / ChunksX, all || RectDist(n) <= ColliderNearM); Rebuilds++; }
                changed = true;
            }
            if (changed) RingChanged?.Invoke();
        }
        public LookSettings Look => look; // the look the chunks are drawn in now (a rig's review light may swap it)
        static readonly int SnowColorId = Shader.PropertyToID("_SnowColor");
        Mesh[] firmMeshes;
        MeshFilter[] filters; MeshCollider[] colliders; readonly HashSet<int> dirty = new HashSet<int>();
        readonly MeshArrays buf = new MeshArrays();

        public void Build(GroundData data, float chunkSize, LookSettings lookSettings, Material mat)
        {
            Clear();
            Data = data; look = lookSettings; material = mat;
            CellsPerChunk = Mathf.Clamp(Mathf.RoundToInt(chunkSize / data.Cell), 2, 250);
            ChunksX = Mathf.CeilToInt((data.Nx - 1) / (float)CellsPerChunk); ChunksZ = Mathf.CeilToInt((data.Nz - 1) / (float)CellsPerChunk);
            filters = new MeshFilter[ChunksX * ChunksZ]; colliders = new MeshCollider[ChunksX * ChunksZ]; firmMeshes = new Mesh[ChunksX * ChunksZ];
            bakedFirm = new float[ChunksX * ChunksZ][]; stale.Clear();
            shownTop = new float[ChunksX * ChunksZ][]; shownCover = new float[ChunksX * ChunksZ][]; shownPacked = new float[ChunksX * ChunksZ][];
            block = new MaterialPropertyBlock(); if (look != null) block.SetColor(SnowColorId, look.snow); // SetColor takes sRGB and makes it linear itself
            shown.Clear();
            if (!RingMode)
                for (int cz = 0; cz < ChunksZ; cz++) for (int cx = 0; cx < ChunksX; cx++) { Show(cz * ChunksX + cx); Rebuild(cx, cz, true); }
            else UpdateRing(true);
            Rebuilds = 0;
            Data.CellChanged += OnCellChanged; Data.RegionChanged += OnRegionChanged; Data.Shifted += OnShifted;
        }

        // TERRAIN-1b: the window moved (di, dj) points on and the world (di, dj) cells back. A drawn chunk keeps its mesh and
        // collider: it moves to its new slot and its object moves back with the world (its mesh is in the old coordinates until it is
        // next rebuilt, which puts the object back at zero). A shift that is not whole chunks redraws every drawn chunk instead.
        public int ShiftsTaken { get; private set; }
        void OnShifted(int di, int dj)
        {
            ShiftsTaken++; sweep = -1; shiftFrame = Time.frameCount;
            touched.Clear(); foreach (var k in kept) k.N = -1; // new slots, new coordinates: every piece's next redraw is a whole one
            if (filters == null) return;
            if (di % CellsPerChunk != 0 || dj % CellsPerChunk != 0)
            {
                var all = new List<int>(shown); foreach (var n in all) Hide(n);
                if (RingMode) UpdateRing(true); else for (int cz = 0; cz < ChunksZ; cz++) for (int cx = 0; cx < ChunksX; cx++) { Show(cz * ChunksX + cx); Rebuild(cx, cz, true); }
                RingChanged?.Invoke(); return;
            }
            int dcx = di / CellsPerChunk, dcz = dj / CellsPerChunk, total = ChunksX * ChunksZ;
            // chunks whose land leaves the window go
            var leaving = new List<int>(); foreach (var n in shown) { int cx = n % ChunksX - dcx, cz = n / ChunksX - dcz; if (cx < 0 || cz < 0 || cx >= ChunksX || cz >= ChunksZ) leaving.Add(n); }
            foreach (var n in leaving) Hide(n);
            // the rest move slot (one pass into fresh arrays: no order to get wrong); ONE-WORLD-1 1b: their meshes stay where they are
            var nf = new MeshFilter[total]; var nc = new MeshCollider[total]; var nm = new Mesh[total]; var nb = new float[total][];
            var nt = new float[total][]; var ncv = new float[total][]; var np = new float[total][];
            var ns = new HashSet<int>(); var nd = new HashSet<int>(); var ntr = new HashSet<int>(); var nst = new Dictionary<int, float>();
            foreach (var n in shown)
            {
                int cx = n % ChunksX - dcx, cz = n / ChunksX - dcz, m = cz * ChunksX + cx;
                nf[m] = filters[n]; nc[m] = colliders[n]; nm[m] = firmMeshes[n]; nb[m] = bakedFirm[n]; nt[m] = shownTop[n]; ncv[m] = shownCover[n]; np[m] = shownPacked[n];
                // a piece at the window's edge remembers a shorter ring than one further in: it cannot be compared in its new slot (IndexOutOfRange in Moved)
                if (Edge(n % ChunksX, n / ChunksX) != Edge(cx, cz) && nt[m] != null) nt[m] = System.Array.Empty<float>();
                ns.Add(m); if (dirty.Contains(n)) nd.Add(m); if (tracked.Contains(n)) ntr.Add(m); if (stale.TryGetValue(n, out var t)) nst[m] = t;
                if (nf[m]) { nf[m].name = $"Chunk {cx},{cz}"; if (nc[m]) nc[m].name = $"Chunk {cx},{cz} ground"; }
            }
            filters = nf; colliders = nc; firmMeshes = nm; bakedFirm = nb; shownTop = nt; shownCover = ncv; shownPacked = np;
            shown.Clear(); shown.UnionWith(ns); dirty.Clear(); dirty.UnionWith(nd); tracked.Clear(); tracked.UnionWith(ntr); stale.Clear(); foreach (var kv in nst) stale[kv.Key] = kv.Value;
            RingChanged?.Invoke();
        }

        // S0-SNOW-MERGE: a box of points changed at once (the drift, snowfall): mark its chunks (+ one cell around) in one go
        // PERF-1: ...but only the chunks whose drawn look in that box has moved by more than RedrawEps (m of surface) or
        // RedrawCoverEps (of the snow cover or packed-top share, 0..1) since the chunk was last built. The test is against what the
        // chunk was BUILT from, so many small changes add up and nothing is lost. Drawing only: the data is not touched. One-point
        // edits (feet, shovel, fire, dig) still mark at once. RedrawEps 0 = mark every box as before.
        public float RedrawEps = 0.003f, RedrawCoverEps = 0.05f;
        float[][] shownTop, shownCover, shownPacked;   // per chunk: what it was built from, on its points plus one ring (normals)
        void OnRegionChanged(int i0, int j0, int i1, int j1)
        {
            // a point moves the normals of the vertices beside it, and a chunk's last vertex is shared with the next: so -2 / +1
            // SNOW-EDGE: the normals reach NormalReach points, so -1-reach / +reach
            int r = NormalReach;
            int cx0 = Mathf.Clamp((i0 - 1 - r) / CellsPerChunk, 0, ChunksX - 1), cx1 = Mathf.Clamp((i1 + r) / CellsPerChunk, 0, ChunksX - 1);
            int cz0 = Mathf.Clamp((j0 - 1 - r) / CellsPerChunk, 0, ChunksZ - 1), cz1 = Mathf.Clamp((j1 + r) / CellsPerChunk, 0, ChunksZ - 1);
            for (int cz = cz0; cz <= cz1; cz++) for (int cx = cx0; cx <= cx1; cx++)
            {
                int n = cz * ChunksX + cx;
                if (RedrawEps <= 0f || dirty.Contains(n) || shownTop?[n] == null || Moved(cx, cz, i0, j0, i1, j1, EpsFor(cx, cz))) { if (filters[n] != null) Grow(n, i0, j0, i1, j1); Mark(n, false); }
                else { var k = KeptOf(n); if (k != null) k.Eps = Mathf.Max(k.Eps, EpsFor(cx, cz)); } // left as drawn, this far off at most
            }
        }
        // how far a vertex's normal (and bend) reads, in points: 1 as before, EdgeWide with the SNOW-EDGE look
        static int NormalReach => OldEdge || OldDrawing ? 1 : Mathf.Max(1, EdgeWide);
        // the chunk's points plus NormalReach rings, clamped to the grid
        void Ring(int cx, int cz, out int ri0, out int rj0, out int ri1, out int rj1)
        {
            int r = NormalReach;
            ri0 = Mathf.Max(0, cx * CellsPerChunk - r); rj0 = Mathf.Max(0, cz * CellsPerChunk - r);
            ri1 = Mathf.Min(Data.Nx - 1, (cx + 1) * CellsPerChunk + r); rj1 = Mathf.Min(Data.Nz - 1, (cz + 1) * CellsPerChunk + r);
        }
        // which sides of the chunk's ring the grid cuts short
        int Edge(int cx, int cz)
        {
            Ring(cx, cz, out int ri0, out int rj0, out int ri1, out int rj1); int r = NormalReach;
            return (ri0 - (cx * CellsPerChunk - r)) + 64 * (rj0 - (cz * CellsPerChunk - r)) + 4096 * ((cx + 1) * CellsPerChunk + r - ri1) + (1 << 20) * ((cz + 1) * CellsPerChunk + r - rj1);
        }
        // SNOW-EDGE: did any of the chunk's own points (not its ring) change height since it was last drawn (within the box only)
        bool OwnMoved(int cx, int cz, Box b)
        {
            int n = cz * ChunksX + cx; var top = shownTop?[n]; if (top == null) return true;
            Ring(cx, cz, out int ri0, out int rj0, out int ri1, out int rj1); int rw = ri1 - ri0 + 1;
            if (top.Length != rw * (rj1 - rj0 + 1)) return true; // the ring width changed (OldEdge toggled)
            int i0 = cx * CellsPerChunk, j0 = cz * CellsPerChunk, i1 = Mathf.Min(i0 + CellsPerChunk, Data.Nx - 1), j1 = Mathf.Min(j0 + CellsPerChunk, Data.Nz - 1);
            i0 = Mathf.Max(i0, b.I0); j0 = Mathf.Max(j0, b.J0); i1 = Mathf.Min(i1, b.I1); j1 = Mathf.Min(j1, b.J1);
            for (int j = j0; j <= j1; j++) for (int i = i0; i <= i1; i++)
                if (Data.SurfaceAt(i, j) != top[(j - rj0) * rw + (i - ri0)]) return true;
            return false;
        }
        bool Moved(int cx, int cz, int i0, int j0, int i1, int j1, float eps)
        {
            float coverEps = Mathf.Min(0.5f, RedrawCoverEps * eps / Mathf.Max(1e-6f, RedrawEps));
            Ring(cx, cz, out int ri0, out int rj0, out int ri1, out int rj1); int rw = ri1 - ri0 + 1, n = cz * ChunksX + cx;
            int a0 = Mathf.Max(i0, ri0), a1 = Mathf.Min(i1, ri1), b0 = Mathf.Max(j0, rj0), b1 = Mathf.Min(j1, rj1);
            var top = shownTop[n]; var cov = shownCover[n]; var pk = shownPacked[n];
            if (top.Length != rw * (rj1 - rj0 + 1)) return true; // remembered with another ring (a window shift, OldEdge toggled)
            for (int j = b0; j <= b1; j++) for (int i = a0; i <= a1; i++)
            {
                int k = (j - rj0) * rw + (i - ri0);
                if (Mathf.Abs(Data.SurfaceAt(i, j) - top[k]) > eps) return true;
                if (look != null && (Mathf.Abs(CoverAt(Data, look, i, j) - cov[k]) > coverEps || Mathf.Abs(PackedTopAt(Data, i, j) - pk[k]) > coverEps)) return true;
            }
            return false;
        }
        // PERF-1 (f): the eye cannot see far in a blizzard. With the scene's linear fog, the threshold is RedrawEps up to the fog's
        // start and grows to RedrawFarEps at its end and beyond (the camera's far clip is the fog's end: past it nothing is drawn).
        // Distance from Focus (the player), less RedrawEyeSlack for the camera behind them. A chunk the player walks up to is
        // re-checked against its sharper threshold by a slow sweep (RecheckPerFrame chunks a frame), so nothing near stays coarse.
        // Drawing only; RedrawFarEps <= RedrawEps, or no linear fog, = the 3 mm rule everywhere.
        public float RedrawFarEps = 0.03f, RedrawEyeSlack = 6f; public int RecheckPerFrame = 2;
        int sweep = -1;
        bool FarOn => RedrawFarEps > RedrawEps && RedrawEps > 0f && RenderSettings.fog && RenderSettings.fogMode == FogMode.Linear;
        float EpsFor(int cx, int cz)
        {
            if (!FarOn) return RedrawEps;
            float cs = CellsPerChunk * Data.Cell, x0 = Data.Origin.x + cx * cs, z0 = Data.Origin.y + cz * cs;
            float dx = Mathf.Max(0f, Mathf.Max(x0 - Focus.x, Focus.x - (x0 + cs))), dz = Mathf.Max(0f, Mathf.Max(z0 - Focus.z, Focus.z - (z0 + cs)));
            float d = Mathf.Max(0f, Mathf.Sqrt(dx * dx + dz * dz) - RedrawEyeSlack);
            float near = RenderSettings.fogStartDistance, far = Mathf.Max(near + 1f, RenderSettings.fogEndDistance);
            return Mathf.Lerp(RedrawEps, RedrawFarEps, Mathf.InverseLerp(near, far, d));
        }
        // the threshold this chunk is drawn to now (checks read it)
        public float RedrawEpsAt(int cx, int cz) => Data == null ? RedrawEps : EpsFor(cx, cz);
        void Recheck()
        {
            if (RecheckPerFrame <= 0 || shownTop == null || !FarOn) return;
            int total = ChunksX * ChunksZ;
            for (int k = 0; k < RecheckPerFrame; k++)
            {
                sweep = (sweep + 1) % total; int n = sweep, cx = n % ChunksX, cz = n / ChunksX;
                if (dirty.Contains(n) || shownTop[n] == null) continue;
                float eps = EpsFor(cx, cz); if (eps >= RedrawFarEps) continue; // still as coarse as it may be
                if (Moved(cx, cz, 0, 0, Data.Nx - 1, Data.Nz - 1, eps)) Mark(n, true);
            }
        }
        void Remember(int cx, int cz, Box b)
        {
            Ring(cx, cz, out int ri0, out int rj0, out int ri1, out int rj1); int rw = ri1 - ri0 + 1, len = rw * (rj1 - rj0 + 1), n = cz * ChunksX + cx;
            if (shownTop[n] == null || shownTop[n].Length != len) { shownTop[n] = new float[len]; shownCover[n] = new float[len]; shownPacked[n] = new float[len]; }
            var top = shownTop[n]; var cov = shownCover[n]; var pk = shownPacked[n];
            for (int j = Mathf.Max(rj0, b.J0); j <= Mathf.Min(rj1, b.J1); j++) for (int i = Mathf.Max(ri0, b.I0); i <= Mathf.Min(ri1, b.I1); i++)
            {
                int k = (j - rj0) * rw + (i - ri0); top[k] = Data.SurfaceAt(i, j);
                cov[k] = look != null ? CoverAt(Data, look, i, j) : 0f; pk[k] = look != null ? PackedTopAt(Data, i, j) : 0f;
            }
        }

        // S0-SNOW-MERGE: the most chunks rebuilt per frame by LateUpdate (0 = all of them, as before), nearest Focus first.
        // Flush() (the checks) still rebuilds everything waiting.
        public int MaxRebuildsPerFrame;
        public Vector3 Focus;
        public int Waiting => dirty.Count;
        public MeshFilter ChunkFilter(int cx, int cz) => filters == null || cx < 0 || cz < 0 || cx >= ChunksX || cz >= ChunksZ ? null : filters[cz * ChunksX + cx]; // gate probe
        readonly List<int> order = new List<int>();
        // GAP-1 (director 12-14: missing faces while walking): every chunk within NearAllM of the focus is redrawn in the frame it
        // changed; GAP-2 (Lead 12-14, the 101 ms frames): only 12 m round the player, the rest nearest first within BudgetMs a frame
        // (a time budget, not a count); the fine prints do the same
        public float NearAllM = 12f, BudgetMs = 3f;
        // B2 walk (the 54-67 ms chunk frames at the gate's fast walk: 7 near redraws on top of the ring's builds): the near redraws
        // share NearBudgetMs with the ring this frame (the nearest one always); the rest wait a frame (redraws only: new ring chunks are still
        // all made at once, so no missing faces)
        public float NearBudgetMs = 10f; float tickT0 = -1f;
        public void FlushBudget()
        {
            if (MaxRebuildsPerFrame <= 0 || dirty.Count <= MaxRebuildsPerFrame) { RebuildAll(false); return; }
            float t0 = Time.realtimeSinceStartup;
            order.Clear(); order.AddRange(dirty);
            if (byDist == null) byDist = (a, b) => Dist(a).CompareTo(Dist(b)); // made once: no new delegate a frame
            order.Sort(byDist);
            for (int k = 0, far = 0; k < order.Count; k++)
            {
                int n = order[k]; float rd = RectDist(n); bool near = rd <= NearAllM;
                if (!near && far++ >= 1 && (Time.realtimeSinceStartup - t0) * 1000f >= BudgetMs) break;
                if (near && k > 0 && tickT0 >= 0f && (Time.realtimeSinceStartup - tickT0) * 1000f >= NearBudgetMs) break; // the nearest always
                Rebuild(n % ChunksX, n / ChunksX, false); Rebuilds++; dirty.Remove(n);
            }
            LastRebuildMs = (Time.realtimeSinceStartup - t0) * 1000f;
        }
        // the near ones only (a shift frame, whose far redraws wait a frame)
        void FlushNear()
        {
            if (dirty.Count == 0) return;
            order.Clear(); foreach (var n in dirty) if (RectDist(n) <= NearAllM) order.Add(n);
            foreach (var n in order) { Rebuild(n % ChunksX, n / ChunksX, false); Rebuilds++; dirty.Remove(n); }
        }
        System.Comparison<int> byDist;
        float Dist(int n)
        {
            float cs = CellsPerChunk * Data.Cell;
            float x = Data.Origin.x + (n % ChunksX + 0.5f) * cs - Focus.x, z = Data.Origin.y + (n / ChunksX + 0.5f) * cs - Focus.z;
            return x * x + z * z;
        }

        void OnCellChanged(int i, int j)
        {
            if (Data.InRegionMark) return; // OnRegionChanged has it
            MarkBox(i, j, i, j, true);
        }
        // a point on a chunk edge belongs to both chunks; its neighbours' normals change too (NormalReach): every chunk that near
        void MarkBox(int i0, int j0, int i1, int j1, bool redraw)
        {
            int r = NormalReach; // SNOW-EDGE: the wider normals
            int cx0 = Mathf.Clamp((i0 - 1 - r) / CellsPerChunk, 0, ChunksX - 1), cx1 = Mathf.Clamp((i1 + r) / CellsPerChunk, 0, ChunksX - 1);
            int cz0 = Mathf.Clamp((j0 - 1 - r) / CellsPerChunk, 0, ChunksZ - 1), cz1 = Mathf.Clamp((j1 + r) / CellsPerChunk, 0, ChunksZ - 1);
            for (int cz = cz0; cz <= cz1; cz++) for (int cx = cx0; cx <= cx1; cx++)
            {
                int n = cz * ChunksX + cx; if (filters[n] == null) continue;
                Grow(n, i0, j0, i1, j1); if (redraw) Mark(n, false);
            }
        }

        // ---- PART-REDRAW: only the touched part of a piece is filled again ----
        // A foot or a runner touches a few points of a 65 x 65 piece. Each piece remembers the box of its touched points; the pieces touched last keep their
        // arrays, so only the box (and the vertices whose normals reach into it) is worked out again. The mesh is still sent whole. Any doubt = the whole
        // piece, as before: the first redraw, a window shift, another look, a slow-sweep redraw. WholePieces = always whole (the old way).
        public static bool WholePieces;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetPart() { WholePieces = false; }
        public int PartRebuilds { get; private set; } // of Rebuilds, those that filled only a part (gates)
        struct Box { public int I0, J0, I1, J1; public static Box All => new Box { I1 = int.MaxValue, J1 = int.MaxValue }; }
        readonly Dictionary<int, Box> touched = new Dictionary<int, Box>(); readonly HashSet<int> whole = new HashSet<int>();
        void Grow(int n, int i0, int j0, int i1, int j1)
        {
            if (touched.TryGetValue(n, out var b)) { i0 = Mathf.Min(i0, b.I0); j0 = Mathf.Min(j0, b.J0); i1 = Mathf.Max(i1, b.I1); j1 = Mathf.Max(j1, b.J1); }
            touched[n] = new Box { I0 = i0, J0 = j0, I1 = i1, J1 = j1 };
        }
        const int KeptPieces = 8; // about 330 KB each
        sealed class Kept
        {
            public int N = -1, Used; public readonly MeshArrays A = new MeshArrays(); public float Eps; // Eps: how far a small box change was left undrawn here
            public System.Func<int, int, bool> Hide; public int Look;
        }
        readonly List<Kept> kept = new List<Kept>(); int keptTick;
        Kept KeptOf(int n) { for (int k = 0; k < kept.Count; k++) if (kept[k].N == n) return kept[k]; return null; }
        void Drop(int n) { var k = KeptOf(n); if (k != null) k.N = -1; }
        Kept Keep(int n)
        {
            Kept best = null; foreach (var k in kept) if (best == null || (k.N < 0 ? -1 : k.Used) < (best.N < 0 ? -1 : best.Used)) best = k;
            if (best == null || (best.N >= 0 && kept.Count < KeptPieces)) kept.Add(best = new Kept());
            best.N = n; return best;
        }
        // everything the drawing reads besides the ground itself
        int LookNow()
        {
            var h = System.HashCode.Combine(OldDrawing, OldEdge, EdgeWide, EdgeBlend);
            return look == null ? h : System.HashCode.Combine(h, look.snow, look.frozenSoil, look.rubble, look.rock, look.ice, look.snowCoverDepth);
        }
        // gates: the kept pieces that wait for nothing, against a whole fill now. gapM = the worst height; over = vertices further off than the piece's own
        // redraw threshold; quads = triangles split the other way; cover = the worst snow cover / packed share. Returns the pieces compared.
        // gates: where the worst points were (metres from Focus) and what was allowed there. Quad = the height at the middle of a quad split the other way.
        public sealed class KeptWorst { public float Gap, GapAt, GapLimit, Cover, CoverAt, CoverLimit, Quad, QuadAt, QuadLimit; public int CoverOver, QuadOver; }
        public int CompareKept(out float gapM, out int over, out int quads, out float cover, float late = 0f, KeptWorst worst = null)
        {
            gapM = cover = 0f; over = quads = 0; int seen = 0; if (filters == null) return 0;
            foreach (var k in kept)
            {
                if (k.N < 0 || dirty.Contains(k.N) || touched.ContainsKey(k.N) || k.Look != LookNow() || k.Hide != HideUnder) continue;
                int cx = k.N % ChunksX, cz = k.N / ChunksX; float eps = Mathf.Max(EpsFor(cx, cz), k.Eps) + late + 1e-4f; seen++;
                var f = FillChunkArrays(Data, look, cx * CellsPerChunk, cz * CellsPerChunk, CellsPerChunk, new MeshArrays()); HideIn(f, cx, cz, Box.All);
                if (worst != null) Worst(worst, f, k.A, cx * CellsPerChunk, cz * CellsPerChunk, eps, eps - late - 1e-4f, late);
                for (int v = 0; v < f.VertexCount; v++)
                {
                    float g = Mathf.Abs(f.Vertices[v].y - k.A.Vertices[v].y); gapM = Mathf.Max(gapM, g); if (g > eps) over++;
                    cover = Mathf.Max(cover, Mathf.Max(Mathf.Abs(f.Cover[v].x - k.A.Cover[v].x), Mathf.Abs(f.Cover[v].y - k.A.Cover[v].y)));
                }
                for (int t = 2; t < f.IndexCount; t += 6) if (f.Triangles[t] != k.A.Triangles[t]) quads++;
            }
            return seen;
        }
        void Worst(KeptWorst w, MeshArrays f, MeshArrays a, int i0, int j0, float eps, float bare, float late)
        {
            int wide = Mathf.Min(i0 + CellsPerChunk, Data.Nx - 1) - i0 + 1; float cov = Mathf.Min(0.5f, RedrawCoverEps * bare / Mathf.Max(1e-6f, RedrawEps)) + 1e-3f;
            float covX = cov + late / Mathf.Max(0.01f, look != null ? look.snowCoverDepth : 1f), covY = cov + late / LooseHidesPacked;
            float At(int v) => new Vector2(Data.Origin.x + (i0 + v % wide) * Data.Cell - Focus.x, Data.Origin.y + (j0 + v / wide) * Data.Cell - Focus.z).magnitude;
            for (int v = 0; v < f.VertexCount; v++)
            {
                float g = Mathf.Abs(f.Vertices[v].y - a.Vertices[v].y); if (g > w.Gap) { w.Gap = g; w.GapAt = At(v); w.GapLimit = eps; }
                float x = Mathf.Abs(f.Cover[v].x - a.Cover[v].x), y = Mathf.Abs(f.Cover[v].y - a.Cover[v].y); if (x > covX || y > covY) w.CoverOver++;
                if (Mathf.Max(x, y) > w.Cover) { w.Cover = Mathf.Max(x, y); w.CoverAt = At(v); w.CoverLimit = x > y ? covX : covY; }
            }
            for (int t = 2; t < f.IndexCount; t += 6)
            {
                if (f.Triangles[t] == a.Triangles[t]) continue;
                int c = f.Triangles[t - 2]; float g = Mathf.Abs(Middle(f, t, c) - Middle(a, t, c)); if (g > eps) w.QuadOver++;
                if (g > w.Quad) { w.Quad = g; w.QuadAt = At(c); w.QuadLimit = eps; }
            }
        }
        static float Middle(MeshArrays m, int t, int c)
        {
            int up = m.Triangles[t - 1];
            return m.Triangles[t] == c + 1 ? (m.Vertices[c + 1].y + m.Vertices[up].y) * 0.5f : (m.Vertices[c].y + m.Vertices[up + 1].y) * 0.5f;
        }

        // SMOOTH-1: a player's edit (a scoop, a swing) rebuilds only the chunks it marked itself. Before, the strike called Flush()
        // and paid for every chunk the drift, snowfall or fire had queued for the per-frame budget too (81 ms, 14 chunks, laptop).
        readonly HashSet<int> tracked = new HashSet<int>(); bool tracking;
        void Mark(int n, bool all) { if (filters != null && filters[n] == null) return; dirty.Add(n); if (all) whole.Add(n); if (tracking) tracked.Add(n); } // ring mode: a chunk not drawn is made fresh when it is
        public void BeginTrack() { tracked.Clear(); tracking = true; }
        public int FlushTracked()
        {
            tracking = false; int built = 0; float t0 = Time.realtimeSinceStartup;
            foreach (var n in tracked) if (dirty.Remove(n)) { Rebuild(n % ChunksX, n / ChunksX, true); Rebuilds++; built++; }
            tracked.Clear();
            if (built > 0) LastRebuildMs = (Time.realtimeSinceStartup - t0) * 1000f;
            return built;
        }

        // rebuild what changed now (the checks call it; LateUpdate calls it every frame)
        // (a full Flush also bakes every waiting collider: after it, every collider matches the data)
        public void Flush() { RebuildAll(true); if (filters != null) BakeStale(true); }
        void RebuildAll(bool bake)
        {
            if (dirty.Count == 0) return;
            float t0 = Time.realtimeSinceStartup;
            foreach (var n in dirty) { Rebuild(n % ChunksX, n / ChunksX, bake); Rebuilds++; }
            dirty.Clear();
            LastRebuildMs = (Time.realtimeSinceStartup - t0) * 1000f;
        }
        // a body that arrived since the last frame (a teleport, a respawn) finds its collider baked before it moves
        void Update() { NewCapFrame(); if (filters != null && stale.Count > 0) BakeNear(); }
        void LateUpdate() => Tick();
        // one frame's work: the budgeted rebuilds, then the colliders that are due (LateUpdate; tests call it)
        // TERRAIN-1b: the frame of a window shift has spent its time on the shift: the redraws (all far from the walker) wait one
        // frame; a collider a body is near is still baked at once (Update's BakeNear, and BakeStale below)
        int shiftFrame = -1;
        public bool ShiftedThisFrame => Application.isPlaying && Time.frameCount == shiftFrame;
        public void Tick()
        {
            int r0 = Rebuilds, b0 = Bakes; LastTickShift = ShiftedThisFrame; NewCapFrame();
            // ONE-WORLD-1 1b: the shift frame rebuilds and bakes nothing (the near redraws and their colliders cost 15-20 ms: 4 bakes);
            // they wait one frame (the walker's last footprint is a frame late in the collider: mm)
            if (ShiftedThisFrame) { if (!DeferOnShift) { using (pFlush.Auto()) FlushNear(); using (pBake.Auto()) BakeNear(); } }
            else
            {
                tickT0 = Time.realtimeSinceStartup;
                using (pRing.Auto()) if (RingMode) UpdateRing();
                using (pRecheck.Auto()) Recheck();
                using (pFlush.Auto()) FlushBudget();
                tickT0 = -1f;
                using (pBake.Auto()) BakeStale(false);
            }
            LastTickRebuilds = Rebuilds - r0; LastTickBakes = Bakes - b0;
        }
        public bool DeferOnShift = true;
        public int LastTickRebuilds { get; private set; } public int LastTickBakes { get; private set; } public bool LastTickShift { get; private set; } // the walk gate's slow-frame note
        static readonly Unity.Profiling.ProfilerMarker pRing = new("GE.Chunks.Ring"), pRecheck = new("GE.Chunks.Recheck"), pFlush = new("GE.Chunks.Flush"), pBake = new("GE.Chunks.Bake");

        // ---- PERF-1 (d): the collider ----
        // Baking a MeshCollider costs 4-5 ms a chunk (laptop). The collider is re-baked only when its own shape changed: with
        // CollideOnFirm, the firm heights (ground + packed); the drift moves only loose snow, so its redraws bake nothing. A
        // changed collider is baked at once when a body (the Focus, any walker) is within ColliderNearM of the chunk, or the
        // rebuild came from a player's edit (FlushTracked) or a full Flush; otherwise it waits ColliderDelayS, and a stale chunk
        // is baked the moment a body comes near it. At most BakesPerFrame waiting chunks a frame are baked by the timer.
        public float ColliderNearM = 6f, ColliderDelayS = 0.5f; public int BakesPerFrame = 1;
        // BIOME-1 (1b's condition): a chunk a body stands ON is baked at once; the ones only near a body (within ColliderNearM)
        // are at most NearBakesPerFrame a frame, the rest wait their turn next frame (footsteps dirtied 3-4 near chunks at once: 55-68 ms)
        public int NearBakesPerFrame = 1;
        public int NearBakesDeferred { get; private set; } // near bakes put off to a later frame by the cap (the walk gate reads it)
        int capFrame = -1, nearBakedThisFrame;
        void NewCapFrame() { if (!Application.isPlaying || Time.frameCount != capFrame) { capFrame = Time.frameCount; nearBakedThisFrame = 0; } }
        // bake chunk n now for a body? on it: always; near it: within the frame's cap
        bool BakeForBody(int n)
        {
            if (BodyIn(n, 0.5f)) return true;
            if (!NearBody(n)) return false;
            if (nearBakedThisFrame >= NearBakesPerFrame) { NearBakesDeferred++; return false; }
            nearBakedThisFrame++; return true;
        }
        public int Bakes { get; private set; }            // colliders baked (checks read it)
        public int BakesSkipped { get; private set; }     // rebuilds whose collider did not change
        // a chunk's collider was just baked: its world box x0, z0, x1, z1 (bodies resting there may now sit inside it)
        public event System.Action<float, float, float, float> Baked;
        public int StaleColliders => stale.Count;
        float[][] bakedFirm;                              // per chunk: the firm heights its collider was baked from (null = unknown)
        readonly Dictionary<int, float> stale = new Dictionary<int, float>(); readonly List<int> bakeList = new List<int>();

        bool NearBody(int n) => BodyIn(n, ColliderNearM);
        bool BodyIn(int n, float margin)
        {
            float cs = CellsPerChunk * Data.Cell, x0 = Data.Origin.x + (n % ChunksX) * cs - margin, z0 = Data.Origin.y + (n / ChunksX) * cs - margin;
            float x1 = x0 + cs + 2f * margin, z1 = z0 + cs + 2f * margin;
            if (Focus.x >= x0 && Focus.x <= x1 && Focus.z >= z0 && Focus.z <= z1) return true;
            var all = WalkerEnv.All;
            for (int k = 0; k < all.Count; k++)
            {
                var w = all[k]; if (!w) continue; var p = w.transform.position;
                if (p.x >= x0 && p.x <= x1 && p.z >= z0 && p.z <= z1) return true;
            }
            return false;
        }
        // the firm heights of chunk n differ from what its collider was baked from?
        bool FirmChanged(int n)
        {
            var b = bakedFirm[n]; if (b == null) return true;
            int i0 = (n % ChunksX) * CellsPerChunk, j0 = (n / ChunksX) * CellsPerChunk;
            int i1 = Mathf.Min(i0 + CellsPerChunk, Data.Nx - 1), j1 = Mathf.Min(j0 + CellsPerChunk, Data.Nz - 1), w = i1 - i0 + 1;
            for (int j = j0; j <= j1; j++) for (int i = i0; i <= i1; i++) if (Data.FirmAt(i, j) != b[(j - j0) * w + (i - i0)]) return true;
            return false;
        }
        void Bake(int n)
        {
            if (colliders[n] == null) { stale.Remove(n); return; }
            int cx = n % ChunksX, cz = n / ChunksX;
            // the mesh baked here is in today's frame: cancel any shift offset the chunk still carries (moved, not yet redrawn)
            colliders[n].sharedMesh = null; colliders[n].transform.localPosition = -filters[n].transform.localPosition;
            if (CollideOnFirm)
            {
                var fm = firmMeshes[n]; if (!fm) { fm = new Mesh { name = $"Firm {cx},{cz}" }; firmMeshes[n] = fm; }
                FillFirm(Data, cx * CellsPerChunk, cz * CellsPerChunk, CellsPerChunk, buf, fm);
                colliders[n].sharedMesh = fm;
                int len = buf.FirmCount; if (bakedFirm[n] == null || bakedFirm[n].Length != len) bakedFirm[n] = new float[len];
                for (int k = 0; k < len; k++) bakedFirm[n][k] = buf.Firm[k].y;
            }
            else { colliders[n].sharedMesh = filters[n].sharedMesh; colliders[n].transform.localPosition = Vector3.zero; }
            stale.Remove(n); Bakes++;
            if (Baked != null) { float cs = CellsPerChunk * Data.Cell, bx = Data.Origin.x + cx * cs, bz = Data.Origin.y + cz * cs; Baked(bx, bz, bx + cs, bz + cs); }
        }
        void BakeNear()
        {
            bakeList.Clear();
            foreach (var kv in stale) if (BakeForBody(kv.Key)) bakeList.Add(kv.Key);
            for (int k = 0; k < bakeList.Count; k++) Bake(bakeList[k]);
        }
        void BakeStale(bool all)
        {
            if (stale.Count == 0) return;
            bakeList.Clear(); float now = Time.realtimeSinceStartup; int timed = 0;
            foreach (var kv in stale) if (all || BakeForBody(kv.Key) || (now - kv.Value >= ColliderDelayS && timed++ < BakesPerFrame)) bakeList.Add(kv.Key);
            for (int k = 0; k < bakeList.Count; k++) Bake(bakeList[k]);
        }

        void Rebuild(int cx, int cz, bool bakeNow)
        {
            int n = cz * ChunksX + cx;
            if (filters[n] == null) return; // ring mode: not drawn
            var mesh = filters[n].sharedMesh;
            if (!mesh) { mesh = new Mesh { name = $"Ground {cx},{cz}" }; filters[n].sharedMesh = mesh; }
            // PERF-1 (c): one set of arrays reused for every chunk (was ~450 KB of new arrays per chunk)
            int ci0 = cx * CellsPerChunk, cj0 = cz * CellsPerChunk;
            // PART-REDRAW: a kept piece fills only its touched box
            bool small = touched.TryGetValue(n, out var box) && !whole.Contains(n) && !WholePieces; int lookNow = LookNow();
            var k = KeptOf(n);
            bool part = small && k != null && k.Look == lookNow && k.Hide == HideUnder && EpsFor(cx, cz) >= k.Eps * 0.9f; // walked up to: its coarse far drawing goes, whole
            if (!part && small && k == null && (box.I1 - box.I0 + 1) * (box.J1 - box.J0 + 1) * 4 <= CellsPerChunk * CellsPerChunk) k = Keep(n);
            if (!part) box = Box.All;
            touched.Remove(n); whole.Remove(n);
            var a = k != null ? k.A : buf;
            if (k != null) { k.Used = ++keptTick; k.Look = lookNow; k.Hide = HideUnder; if (!part) k.Eps = 0f; }
            if (part)
            {
                int r = NormalReach, i1 = Mathf.Min(ci0 + CellsPerChunk, Data.Nx - 1), j1 = Mathf.Min(cj0 + CellsPerChunk, Data.Nz - 1);
                FillPart(Data, look, ci0, cj0, CellsPerChunk, a, Mathf.Max(ci0, box.I0 - r), Mathf.Max(cj0, box.J0 - r), Mathf.Min(i1, box.I1 + r), Mathf.Min(j1, box.J1 + r));
                PartRebuilds++;
            }
            else FillChunkArrays(Data, look, ci0, cj0, CellsPerChunk, a);
            HideIn(a, cx, cz, box);
            // the drawn mesh is made in today's frame: back to zero; the collider keeps the offset its own (older) mesh needs
            var was = filters[n].transform.localPosition;
            a.ApplyTo(mesh, part); filters[n].transform.localPosition = Vector3.zero;
            if (was != Vector3.zero && colliders[n]) colliders[n].transform.localPosition += was;
            // SNOW-EDGE: the wider normals redraw a chunk for a change beside it; its own heights (the drawn collider) may be the same
            bool ownMoved = HideUnder != null || OwnMoved(cx, cz, box);
            Remember(cx, cz, box);
            // the collider (PERF-1 d): the firm collider only if the firm heights moved; the drawn-mesh collider only if its own points moved
            bool changed = CollideOnFirm ? FirmChanged(n) : ownMoved;
            if (!changed && !stale.ContainsKey(n)) { BakesSkipped++; return; }
            if (bakeNow || BakeForBody(n)) Bake(n);
            else if (!stale.ContainsKey(n)) stale[n] = Time.realtimeSinceStartup;
        }

        // the points a finer layer draws drop under the ground; within the box and the vertices round it that were just filled
        void HideIn(MeshArrays a, int cx, int cz, Box b)
        {
            if (HideUnder == null) return;
            int r = NormalReach, i0 = cx * CellsPerChunk, j0 = cz * CellsPerChunk, i1 = Mathf.Min(i0 + CellsPerChunk, Data.Nx - 1), j1 = Mathf.Min(j0 + CellsPerChunk, Data.Nz - 1), w = i1 - i0 + 1;
            int a0 = Mathf.Max(i0, b.I0 - r), b0 = Mathf.Max(j0, b.J0 - r), a1 = Mathf.Min(i1, b.I1 == int.MaxValue ? i1 : b.I1 + r), b1 = Mathf.Min(j1, b.J1 == int.MaxValue ? j1 : b.J1 + r);
            for (int gj = b0; gj <= b1; gj++) for (int gi = a0; gi <= a1; gi++)
                if (HideUnder(gi, gj)) a.Vertices[(gj - j0) * w + gi - i0].y = Mathf.Min(Data.FirmAt(gi, gj), Data.GroundAt(gi, gj)) - HiddenDrop;
        }

        // Pure: fills `mesh` with the surface points [i0..i0+n] x [j0..j0+n] (clamped to the data). Normals come from the whole
        // grid, so neighbouring chunks meet without a seam.
        public static void BuildChunkMesh(GroundData d, LookSettings look, int i0, int j0, int n, Mesh mesh)
        {
            var a = ChunkArrays(d, look, i0, j0, n);
            a.ApplyTo(mesh);
        }

        // Pure: the collider mesh on the firm heights (FirmAt) of the same points, same triangles; no normals or colours.
        public static void BuildFirmMesh(GroundData d, int i0, int j0, int n, Mesh mesh) => FillFirm(d, i0, j0, n, new MeshArrays(), mesh);
        // the firm mesh into `a`'s firm buffer (reused), then onto the mesh
        static void FillFirm(GroundData d, int i0, int j0, int n, MeshArrays a, Mesh mesh)
        {
            int i1 = Mathf.Min(i0 + n, d.Nx - 1), j1 = Mathf.Min(j0 + n, d.Nz - 1), w = i1 - i0 + 1, h = j1 - j0 + 1, nv = w * h, ni = (w - 1) * (h - 1) * 6;
            if (a.Firm == null || a.Firm.Length < nv) a.Firm = new Vector3[nv];
            if (a.FirmTris == null || a.FirmTris.Length < ni) a.FirmTris = new int[ni];
            var vs = a.Firm;
            for (int j = 0; j < h; j++) for (int i = 0; i < w; i++)
                vs[j * w + i] = new Vector3(d.Origin.x + (i0 + i) * d.Cell, d.FirmAt(i0 + i, j0 + j), d.Origin.y + (j0 + j) * d.Cell);
            TrianglesInto(d, i0, j0, w, h, a.FirmTris); a.FirmCount = nv;
            mesh.Clear();
            mesh.indexFormat = nv > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16;
            mesh.SetVertices(vs, 0, nv); mesh.SetTriangles(a.FirmTris, 0, ni, 0, false); mesh.RecalculateBounds();
        }

        // SMOOTH-1: each quad split on the diagonal whose corners are closest in (drawn surface) height; the firm collider mesh
        // uses the same split, so the two meshes keep the same triangles. Clockwise from above, as before.
        // SMOOTH-1 A/B only (the before/after stills): draw as before SMOOTH-1 (whole colour per vertex, one fixed diagonal)
        public static bool OldDrawing;
        // SNOW-EDGE (drawing only; the director 12-12: "smooth how it looks a bit only, no slope"): the normals also take a wider
        // stencil (EdgeWide cells each way), so a dug step shades as a rounded lip, and the bend (convex lip / concave foot, from the
        // heights' Laplacian) rides in uv1.x for the shader's light-to-dark blend down a wall. Heights, triangles and the collider
        // are untouched. OldEdge = draw as before (the A/B stills only).
        public static bool OldEdge;
        public static int EdgeWide = 2; public static float EdgeBlend = 0.6f;

        public static int[] Triangles(GroundData d, int i0, int j0, int w, int h)
        {
            var tris = new int[(w - 1) * (h - 1) * 6]; TrianglesInto(d, i0, j0, w, h, tris); return tris;
        }
        // the same into `tris` (at least (w - 1) (h - 1) 6 long)
        public static void TrianglesInto(GroundData d, int i0, int j0, int w, int h, int[] tris) => TrianglesInto(d, i0, j0, w, tris, 0, 0, w - 2, h - 2);
        // only the quads qi0..qi1 x qj0..qj1 of a piece w points wide
        static void TrianglesInto(GroundData d, int i0, int j0, int w, int[] tris, int qi0, int qj0, int qi1, int qj1)
        {
            for (int j = qj0; j <= qj1; j++) for (int i = qi0; i <= qi1; i++)
            {
                int t = (j * (w - 1) + i) * 6;
                int a = j * w + i, gi = i0 + i, gj = j0 + j;
                float h00 = d.SurfaceAt(gi, gj), h10 = d.SurfaceAt(gi + 1, gj), h01 = d.SurfaceAt(gi, gj + 1), h11 = d.SurfaceAt(gi + 1, gj + 1);
                if (!OldDrawing && Mathf.Abs(h00 - h11) < Mathf.Abs(h10 - h01) - 1e-4f)
                {
                    tris[t++] = a; tris[t++] = a + w; tris[t++] = a + w + 1;
                    tris[t++] = a; tris[t++] = a + w + 1; tris[t++] = a + 1;
                }
                else
                {
                    tris[t++] = a; tris[t++] = a + w; tris[t++] = a + 1;
                    tris[t++] = a + 1; tris[t++] = a + w; tris[t++] = a + w + 1;
                }
            }
        }

        // The mesh as plain arrays: no engine calls, so a worker thread may build it.
        public sealed class MeshArrays
        {
            public Vector3[] Vertices, Normals; public Color[] Colors; public Vector2[] Cover, Bend; public int[] Triangles;
            // PERF-1 (c): the arrays may be longer than the chunk (a reused buffer); these say how much is used
            public int VertexCount, IndexCount;
            internal Vector3[] Firm; internal int[] FirmTris; internal int FirmCount;   // the firm collider's reused buffer
            public void ApplyTo(Mesh mesh, bool sameSize = false)
            {
                if (!sameSize) mesh.Clear();
                mesh.indexFormat = VertexCount > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16;
                mesh.SetVertices(Vertices, 0, VertexCount); mesh.SetNormals(Normals, 0, VertexCount); mesh.SetColors(Colors, 0, VertexCount);
                mesh.SetUVs(0, Cover, 0, VertexCount); if (Bend != null) mesh.SetUVs(1, Bend, 0, VertexCount); mesh.SetTriangles(Triangles, 0, IndexCount, 0, false); mesh.RecalculateBounds();
            }
        }

        public static MeshArrays ChunkArrays(GroundData d, LookSettings look, int i0, int j0, int n) => FillChunkArrays(d, look, i0, j0, n, new MeshArrays());
        // PERF-1 (c): the same into `a`, growing its arrays only when too short (a new MeshArrays gets them exactly sized)
        public static MeshArrays FillChunkArrays(GroundData d, LookSettings look, int i0, int j0, int n, MeshArrays a)
        {
            int i1 = Mathf.Min(i0 + n, d.Nx - 1), j1 = Mathf.Min(j0 + n, d.Nz - 1), w = i1 - i0 + 1, h = j1 - j0 + 1, nv = w * h, ni = (w - 1) * (h - 1) * 6;
            if (a.Vertices == null || a.Vertices.Length < nv) { a.Vertices = new Vector3[nv]; a.Normals = new Vector3[nv]; a.Colors = new Color[nv]; a.Cover = new Vector2[nv]; }
            if (a.Bend == null || a.Bend.Length < a.Vertices.Length) a.Bend = new Vector2[a.Vertices.Length];
            if (a.Triangles == null || a.Triangles.Length < ni) a.Triangles = new int[ni];
            a.VertexCount = nv; a.IndexCount = ni;
            return FillPart(d, look, i0, j0, n, a, i0, j0, i1, j1);
        }
        // PART-REDRAW: only the vertices a0..a1 x b0..b1 (grid points inside the piece) and the quads that touch them, into arrays already filled once
        static MeshArrays FillPart(GroundData d, LookSettings look, int i0, int j0, int n, MeshArrays a, int a0, int b0, int a1, int b1)
        {
            int i1 = Mathf.Min(i0 + n, d.Nx - 1), j1 = Mathf.Min(j0 + n, d.Nz - 1), w = i1 - i0 + 1, h = j1 - j0 + 1;
            var vs = a.Vertices; var ns = a.Normals; var cs = a.Colors; var uv = a.Cover;
            for (int j = b0 - j0; j <= b1 - j0; j++) for (int i = a0 - i0; i <= a1 - i0; i++)
            {
                int gi = i0 + i, gj = j0 + j, v = j * w + i;
                vs[v] = d.PointAt(gi, gj);
                float l = d.SurfaceAt(Mathf.Max(gi - 1, 0), gj), r = d.SurfaceAt(Mathf.Min(gi + 1, d.Nx - 1), gj);
                float b = d.SurfaceAt(gi, Mathf.Max(gj - 1, 0)), f = d.SurfaceAt(gi, Mathf.Min(gj + 1, d.Nz - 1));
                float sx = (Mathf.Min(gi + 1, d.Nx - 1) - Mathf.Max(gi - 1, 0)) * d.Cell, sz = (Mathf.Min(gj + 1, d.Nz - 1) - Mathf.Max(gj - 1, 0)) * d.Cell;
                ns[v] = new Vector3(-(r - l) / sx, 1f, -(f - b) / sz).normalized;
                a.Bend[v] = default;
                if (!OldEdge && !OldDrawing)
                {
                    int k = Mathf.Max(1, EdgeWide), il = Mathf.Max(gi - k, 0), ir = Mathf.Min(gi + k, d.Nx - 1), jb = Mathf.Max(gj - k, 0), jf = Mathf.Min(gj + k, d.Nz - 1);
                    var wide = new Vector3(-(d.SurfaceAt(ir, gj) - d.SurfaceAt(il, gj)) / ((ir - il) * d.Cell), 1f, -(d.SurfaceAt(gi, jf) - d.SurfaceAt(gi, jb)) / ((jf - jb) * d.Cell)).normalized;
                    ns[v] = Vector3.Slerp(ns[v], wide, EdgeBlend);
                    // the bend, m of height per m: + = a hollow's foot (concave), - = a lip (convex); four sides and the diagonals
                    float c0 = d.SurfaceAt(gi, gj), dg = 0.5f * (d.SurfaceAt(Mathf.Max(gi - 1, 0), Mathf.Max(gj - 1, 0)) + d.SurfaceAt(Mathf.Min(gi + 1, d.Nx - 1), Mathf.Max(gj - 1, 0)) + d.SurfaceAt(Mathf.Max(gi - 1, 0), Mathf.Min(gj + 1, d.Nz - 1)) + d.SurfaceAt(Mathf.Min(gi + 1, d.Nx - 1), Mathf.Min(gj + 1, d.Nz - 1)));
                    float lap = (l + r + b + f + dg - 6f * c0) / (6f * d.Cell);
                    a.Bend[v] = new Vector2(Mathf.Clamp(lap, -1f, 1f), 0f);
                }
                // the shader reads vertex colour as linear; the bare ground here, the snow cover in uv0 (the shader cuts the edge)
                if (look != null && OldDrawing) cs[v] = ToLinear(ColourAt(d, look, gi, gj));
                else if (look != null) { cs[v] = ToLinear(GroundColourAt(d, look, gi, gj)); uv[v] = new Vector2(CoverAt(d, look, gi, gj), 1f + PackedTopAt(d, gi, gj)); }
                else cs[v] = Color.white;
                if (look == null || OldDrawing) uv[v] = default; // a reused buffer: clear what this path does not write
            }
            TrianglesInto(d, i0, j0, w, a.Triangles, Mathf.Max(0, a0 - i0 - 1), Mathf.Max(0, b0 - j0 - 1), Mathf.Min(w - 2, a1 - i0), Mathf.Min(h - 2, b1 - j0));
            return a;
        }

        // sRGB to linear in plain C# (Color.linear calls into the engine; this runs on any thread)
        public static Color ToLinear(Color c) => new Color(Lin(c.r), Lin(c.g), Lin(c.b), c.a);
        static float Lin(float v) => v <= 0.04045f ? v / 12.92f : (float)System.Math.Pow((v + 0.055) / 1.055, 2.4);

        public static Color KindColour(LookSettings look, GroundKind k) =>
            k == GroundKind.Rock ? look.rock : k == GroundKind.Rubble ? look.rubble : k == GroundKind.Ice ? look.ice : look.frozenSoil;

        public const float PackedCoverDepth = 0.02f; // packed snow this thick hides the ground's colour fully
        // the ground colour averaged over the 3 x 3 neighbours, then covered by snow (the whole colour, per vertex: SnowPrints)
        public static Color ColourAt(GroundData d, LookSettings look, int i, int j) =>
            Color.Lerp(GroundColourAt(d, look, i, j), look.snow, Mathf.SmoothStep(0f, 1f, CoverAt(d, look, i, j)));

        // the bare ground colour: the kinds averaged over the 3 x 3 neighbours
        public static Color GroundColourAt(GroundData d, LookSettings look, int i, int j)
        {
            Color sum = Color.clear; int c = 0;
            for (int dj = -1; dj <= 1; dj++) for (int di = -1; di <= 1; di++)
            {
                int ii = i + di, jj = j + dj; if (!d.InRange(ii, jj)) continue;
                sum += KindColour(look, d.KindAt(ii, jj)); c++;
            }
            return sum / c;
        }

        // how much snow covers the ground here, 0..1 (1 = the ground colour is hidden)
        public static float CoverAt(GroundData d, LookSettings look, int i, int j)
        {
            float cover = d.SnowAt(i, j) / Mathf.Max(0.01f, look.snowCoverDepth);
            // S0-MOVE-4: packed snow is still snow: a trodden path stays white even when packing left it thinner than the cover
            // depth (it let the dark ground colour through: the "black" paths). Only bare ground or ice shows its own colour.
            float packed = d.PackedAt(i, j); if (packed > 0f) cover = Mathf.Max(cover, packed / PackedCoverDepth);
            return Mathf.Clamp01(cover);
        }

        // LEVEL-PACK: how much of the top here is packed snow, 0..1 (rides in uv0.y - 1): packed snow with no loose snow on it
        // shows as packed (a levelled patch, a trodden path, wind-scoured crust); LooseHidesPacked of loose snow over it hides it
        public const float LooseHidesPacked = 0.04f;
        public static float PackedTopAt(GroundData d, int i, int j) => d.PackedAt(i, j) > 0.005f ? 1f - Mathf.Clamp01(d.LooseAt(i, j) / LooseHidesPacked) : 0f;

        void Clear()
        {
            if (Data != null) { Data.CellChanged -= OnCellChanged; Data.RegionChanged -= OnRegionChanged; Data.Shifted -= OnShifted; }
            dirty.Clear(); touched.Clear(); whole.Clear(); kept.Clear();
            if (filters != null) foreach (var f in filters) if (f && f.sharedMesh) Destroy(f.sharedMesh);
            if (firmMeshes != null) foreach (var m in firmMeshes) if (m) Destroy(m);
            firmMeshes = null;
            for (int c = transform.childCount - 1; c >= 0; c--) Destroy(transform.GetChild(c).gameObject);
            filters = null; colliders = null; Data = null; shownTop = shownCover = shownPacked = null; bakedFirm = null; stale.Clear(); shown.Clear();
        }
        void OnDestroy() => Clear();
    }
}
