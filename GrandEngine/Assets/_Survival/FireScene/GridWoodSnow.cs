using GE.Survival.Fire;
using GE.Survival.Snow;
using UnityEngine;

namespace GE.Survival.FireScene
{
    // FIRE step 4: the one snow grid behind the wood fire's IWoodSnow. The snow that falls and drifts onto the fire is the same layer
    // the walker sinks into and the chunks draw; the fire melts it there, so a pit shows round a strong fire and a weak one is covered.
    public sealed class GridWoodSnow : IWoodSnow, IWoodSnowRing, IWoodSnowRim, IWoodSnowBowl
    {
        readonly SnowField field;
        public GridWoodSnow(SnowField f) { field = f; }
        public float SurfaceAt(Vector2 xz) => field.Data.SurfaceHeight(xz.x, xz.y);
        public float Melt(Vector2 xz, float radius, float metres) => field.Melt(xz.x, xz.y, Mathf.Max(radius, 1.5f * field.Data.Cell), metres);
        // MELT-REACH (Coder 4, 12-13): the pit edge clears every grid point it moved past (r0 < d <= r1), all its snow, hard edge
        public void ClearRing(Vector2 xz, float r0, float r1)
        {
            var D = field.Data; float c = D.Cell; int i0 = Mathf.Max(0, Mathf.FloorToInt((xz.x - r1 - D.Origin.x) / c)), i1 = Mathf.Min(D.Nx - 1, Mathf.CeilToInt((xz.x + r1 - D.Origin.x) / c));
            int j0 = Mathf.Max(0, Mathf.FloorToInt((xz.y - r1 - D.Origin.y) / c)), j1 = Mathf.Min(D.Nz - 1, Mathf.CeilToInt((xz.y + r1 - D.Origin.y) / c));
            int a0 = int.MaxValue, b0 = int.MaxValue, a1 = -1, b1 = -1;
            for (int j = j0; j <= j1; j++) for (int i = i0; i <= i1; i++)
            {
                float dx = D.Origin.x + i * c - xz.x, dz = D.Origin.y + j * c - xz.y, d = Mathf.Sqrt(dx * dx + dz * dz);
                if (d <= r0 || d > r1) continue;
                float t = field.DepthOf(D.Index(i, j)); if (t <= 0f) continue;
                D.AddSnowQuiet(i, j, -t); if (i < a0) a0 = i; if (j < b0) b0 = j; if (i > a1) a1 = i; if (j > b1) b1 = j;
            }
            if (a1 >= 0) D.MarkSnowChanged(a0, b0, a1, b1);
        }
        // SOFT-RIM (Lead 12-17): grid points in r < d <= r + rimM are lowered (never raised) to the snow just outside the band (the mean
        // of the points in r + rimM < d <= r + rimM + one cell) x smoothstep over the band; the pit's own clear (ClearRing) is untouched
        public void FeatherRim(Vector2 xz, float r, float rimM)
        {
            var D = field.Data; float c = D.Cell, r2 = r + rimM, r3 = r2 + c * 1.01f;
            int i0 = Mathf.Max(0, Mathf.FloorToInt((xz.x - r3 - D.Origin.x) / c)), i1 = Mathf.Min(D.Nx - 1, Mathf.CeilToInt((xz.x + r3 - D.Origin.x) / c));
            int j0 = Mathf.Max(0, Mathf.FloorToInt((xz.y - r3 - D.Origin.y) / c)), j1 = Mathf.Min(D.Nz - 1, Mathf.CeilToInt((xz.y + r3 - D.Origin.y) / c));
            float sum = 0f; int n = 0;
            for (int j = j0; j <= j1; j++) for (int i = i0; i <= i1; i++)
            {
                float dx = D.Origin.x + i * c - xz.x, dz = D.Origin.y + j * c - xz.y, d = Mathf.Sqrt(dx * dx + dz * dz);
                if (d > r2 && d <= r3) { sum += field.DepthOf(D.Index(i, j)); n++; }
            }
            if (n == 0) return; float outside = sum / n; if (outside <= 0.005f) return;
            int a0 = int.MaxValue, b0 = int.MaxValue, a1 = -1, b1 = -1;
            for (int j = j0; j <= j1; j++) for (int i = i0; i <= i1; i++)
            {
                float dx = D.Origin.x + i * c - xz.x, dz = D.Origin.y + j * c - xz.y, d = Mathf.Sqrt(dx * dx + dz * dz);
                if (d <= r || d > r2) continue;
                float t = field.DepthOf(D.Index(i, j)), want = outside * Mathf.SmoothStep(0f, 1f, (d - r) / rimM);
                if (t <= want + 0.002f) continue;
                D.AddSnowQuiet(i, j, want - t); if (i < a0) a0 = i; if (j < b0) b0 = j; if (i > a1) a1 = i; if (j > b1) b1 = j;
            }
            if (a1 >= 0) D.MarkSnowChanged(a0, b0, a1, b1);
        }
        // SMALL-HOLLOW-1: a small fire's hollow lies in the footprints' fine layer (home's SnowPrints.PressBowl); the grid keeps its snow
        public System.Func<GE.Survival.Core.SnowPrints> Prints; // set by the rig; none: no small hollows
        public System.Action<float, float, float, float> Moved; // the box where a hollow's floor moved: the wood lying there looks again
        GE.Survival.Core.SnowPrints Layer() { var p = Prints?.Invoke(); return p && p.Data == field.Data ? p : null; }
        public float LooseAt(Vector2 xz) => field.Data.LooseDepth(xz.x, xz.y);
        // the soft rims only (a bowl is one): a foot's own print is no fire's hollow
        static float Pressed(GE.Survival.Core.SnowPrints p, float x, float z) => p.PressDepth(x, z) > 0f ? 0f : Mathf.Max(0f, p.UntouchedTop(x, z) - p.TopHeight(x, z));
        public float BowlAt(Vector2 xz, out float radiusM)
        {
            radiusM = 0f; var p = Layer(); if (p == null) return 0f; float d = Pressed(p, xz.x, xz.y); if (d < 0.02f) return 0f;
            // half as deep: the middle of the soft edge
            float sum = 0f; for (int k = 0; k < 8; k++) { float a = k * Mathf.PI / 4f, r = 0f; while (r < 0.8f && Pressed(p, xz.x + Mathf.Sin(a) * r, xz.y + Mathf.Cos(a) * r) > 0.5f * d) r += 0.02f; sum += r; }
            radiusM = Mathf.Max(0.05f, sum / 8f - 0.5f * FirePits.LeastEdgeM); return d;
        }
        public bool Bowl(Vector2 xz, float radiusM, float depthM, float edgeM)
        {
            var p = Layer(); if (p == null) return false;
            if (p.PressBowl(new Vector3(xz.x, 0f, xz.y), radiusM, depthM, edgeM) > 0) { float r = radiusM + edgeM; Moved?.Invoke(xz.x - r, xz.y - r, xz.x + r, xz.y + r); return true; }
            return depthM < 0.03f || p.UntouchedTop(xz.x, xz.y) - p.TopHeight(xz.x, xz.y) > 0.5f * depthM; // nothing new to press: is it there
        }
        readonly System.Collections.Generic.List<(long K, float M, float Packed)> took = new System.Collections.Generic.List<(long K, float M, float Packed)>();
        public float Sink(Vector2 xz, float r0, float r1, float rimM, float k0, float k1)
        {
            var D = field.Data; float c = D.Cell, r2 = r1 + Mathf.Max(0.01f, rimM), had = LooseAt(xz); took.Clear();
            int i0 = Mathf.Max(0, Mathf.FloorToInt((xz.x - r2 - D.Origin.x) / c)), i1 = Mathf.Min(D.Nx - 1, Mathf.CeilToInt((xz.x + r2 - D.Origin.x) / c));
            int j0 = Mathf.Max(0, Mathf.FloorToInt((xz.y - r2 - D.Origin.y) / c)), j1 = Mathf.Min(D.Nz - 1, Mathf.CeilToInt((xz.y + r2 - D.Origin.y) / c));
            int a0 = int.MaxValue, b0 = int.MaxValue, a1 = -1, b1 = -1;
            for (int j = j0; j <= j1; j++) for (int i = i0; i <= i1; i++)
            {
                float dx = D.Origin.x + i * c - xz.x, dz = D.Origin.y + j * c - xz.y, d = Mathf.Sqrt(dx * dx + dz * dz); if (d > r2) continue;
                float was = 1f - k0 * (1f - Mathf.SmoothStep(0f, 1f, (d - r0) / Mathf.Max(0.01f, rimM))), now = 1f - k1 * (1f - Mathf.SmoothStep(0f, 1f, (d - r1) / Mathf.Max(0.01f, rimM))); if (was <= 1e-4f) continue;
                int n = D.Index(i, j); float t = field.DepthOf(n) * (1f - Mathf.Max(0f, now) / was); if (t <= 0f) continue;
                float l = D.LooseAt(i, j); D.AddSnowQuiet(i, j, -t); l -= D.LooseAt(i, j); if (l > 0f) took.Add((((long)i << 32) | (uint)j, l, 0f));
                if (i < a0) a0 = i; if (j < b0) b0 = j; if (i > a1) a1 = i; if (j > b1) b1 = j;
            }
            if (a1 < 0) return 0f; D.MarkSnowChanged(a0, b0, a1, b1);
            // what is pressed there (the hollow, footprints) fills by the loose snow that went, or it would be drawn into the ground
            var p = Layer(); if (p != null && took.Count > 0) p.Fill(took, 1f);
            return Mathf.Max(0f, had - LooseAt(xz));
        }
        // the drift window's own shelter (the upwind horizon: a wall, a bank, a rise); outside the window: open
        public float ShelterAt(Vector2 xz) => ShelterAt(xz, false);
        /// <summary>home: the cobble ring's shield by the home wind's way (the fire's words); else the live way</summary>
        public float ShelterAt(Vector2 xz, bool home)
        {
            var d = field.Drift; if (d == null) return FireRocks.WithRing(0f, xz, home); float c = field.Data.Cell;
            int lx = Mathf.FloorToInt((xz.x - field.Data.Origin.x + c * 0.5f) / d.Cell) - field.WinX0, lz = Mathf.FloorToInt((xz.y - field.Data.Origin.y + c * 0.5f) / d.Cell) - field.WinZ0;
            float sh = lx >= 0 && lz >= 0 && lx < d.Nx && lz < d.Nz ? d.Shelter[d.Index(lx, lz)] : 0f;
            return FireRocks.WithRing(RayShelter == null ? sh : Mathf.Max(sh, RayCached(xz)), xz, home); // FIRE-ROCKS-2: the cobble ring's shield, outside the ray cache
        }
        // WIND-1 (director 12-18): walls (the lean-to, the start's rock bank, a snow wall) shelter the burning wood too: the snow rig's
        // fire rays, cached per 1 m cell for 2 s (set by WindShelter; null = the drift's shelter alone, as before)
        public System.Func<Vector3, float> RayShelter;
        readonly System.Collections.Generic.Dictionary<long, (float t, float v)> rayCache = new System.Collections.Generic.Dictionary<long, (float, float)>();
        float RayCached(Vector2 xz)
        {
            int cx = Mathf.FloorToInt(xz.x), cz = Mathf.FloorToInt(xz.y); long k = ((long)cx << 32) ^ (uint)cz; float now = Time.time;
            if (rayCache.TryGetValue(k, out var e) && now - e.t < 2f) return e.v;
            if (rayCache.Count > 4096) rayCache.Clear();
            float v = Mathf.Clamp01(RayShelter(new Vector3(cx + 0.5f, SurfaceAt(new Vector2(cx + 0.5f, cz + 0.5f)), cz + 0.5f))); rayCache[k] = (now, v); return v;
        }
    }

    // ROOF-1 (director 12-26: the hull counts as a roof): is something solid straight over this point? One ray up from it (triggers are not met), kept 0.5 s for each
    // 25 cm. General: a hull, a rock, a built roof. What moves is no roof: he, what he carries, a monster, a loose body. The ray
    // never meets the wood (its bodies are in a physics scene of their own), so BUILT wood is asked of the wood itself: a piece held in a
    // structure (WoodPiece.Fixed: a lean-to's poles and cover) is a roof for the squares it passes over; loose firewood never is. Snow the wind drives in from the side is not looked at.
    public sealed class SnowOverhead
    {
        public const float UpM = 20f, CellM = 0.25f, KeepS = 0.5f;
        readonly Transform him; readonly RaycastHit[] hits = new RaycastHit[16];
        readonly System.Collections.Generic.Dictionary<(int, int, int), (float t, bool v)> kept = new System.Collections.Generic.Dictionary<(int, int, int), (float, bool)>();
        public WoodFire Wood; public System.Func<float> Clock = () => Time.time; // the clock: the tests turn it
        const float SideM = 0.175f; // built wood covers this much to its sides: gaps up to 35 cm between two sticks are closed (the lean-to's cover rows lie 33 cm apart)
        const float OverM = 0.3f; // built wood must pass this much higher than the asker (a built piece is no roof for itself)
        public int Rays { get; private set; } public int Asked { get; private set; } public long Ticks { get; private set; } // cast so far, asked so far, the time the looks took (the gates)
        public SnowOverhead(Transform player) { him = player; }
        public bool At(Vector3 at)
        {
            Asked++;
            var k = (Mathf.FloorToInt(at.x / CellM), Mathf.FloorToInt(at.y / CellM), Mathf.FloorToInt(at.z / CellM)); float now = Clock();
            if (kept.TryGetValue(k, out var e) && now - e.t < KeepS) return e.v;
            if (kept.Count > keptMost) Forget(now);
            long t0 = System.Diagnostics.Stopwatch.GetTimestamp(); bool v = Look(new Vector3((k.Item1 + 0.5f) * CellM, at.y, (k.Item3 + 0.5f) * CellM)); Ticks += System.Diagnostics.Stopwatch.GetTimestamp() - t0; kept[k] = (now, v); return v; // from the square's middle: every part in it has one answer, whoever asks first
        }
        // only answers nobody has asked anew for ForgetS go (before: all of them past 4096, and stored wood under a roof was then snowed on until it was asked again: the Checker 12-26)
        public const float ForgetS = 60f; public const int KeptMost = 4096; int keptMost = KeptMost; readonly System.Collections.Generic.List<(int, int, int)> stale = new System.Collections.Generic.List<(int, int, int)>();
        void Forget(float now) { stale.Clear(); foreach (var e in kept) if (now - e.Value.t > ForgetS) stale.Add(e.Key); foreach (var k in stale) kept.Remove(k); keptMost = Mathf.Max(KeptMost, kept.Count * 2); }
        // stored wood lies all over the world and its roof seldom changes: an answer serves for StoredS, and at most StoredLooks new looks a frame; past that the old answer holds (none yet: no roof, for that frame)
        public const float StoredS = 5f; public const int StoredLooks = 20; float storedT = float.NaN; int storedLeft;
        public bool AtStored(Vector3 at)
        {
            var k = (Mathf.FloorToInt(at.x / CellM), Mathf.FloorToInt(at.y / CellM), Mathf.FloorToInt(at.z / CellM)); float now = Clock(); bool known = kept.TryGetValue(k, out var e);
            if (known && now - e.t < StoredS) { Asked++; return e.v; }
            if (now != storedT) { storedT = now; storedLeft = StoredLooks; }
            if (storedLeft <= 0) { Asked++; return known && e.v; }
            storedLeft--; return At(at);
        }
        bool Look(Vector3 from)
        {
            Rays++; int n = Physics.RaycastNonAlloc(from, Vector3.up, hits, UpM, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++) if (Still(hits[i].collider)) return true; return Built(from);
        }
        // the ground's own look (GroundRoof keeps its answers): the same rule, from a point on the snow. The built pieces are picked out once a frame (GatherBuilt), not once a look
        readonly System.Collections.Generic.List<WoodPiece> builtNow = new System.Collections.Generic.List<WoodPiece>();
        public void GatherBuilt() { builtNow.Clear(); if (Wood != null) foreach (var p in Wood.Pieces) if (p.Fixed && !p.Held && !p.Carried) builtNow.Add(p); }
        public bool OverGround(Vector3 from)
        {
            int n = Physics.RaycastNonAlloc(from, Vector3.up, hits, UpM, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++) if (Still(hits[i].collider)) return true; return BuiltOver(builtNow, from);
        }
        /// <summary>ROOF-FLAKES-1: how high the highest still or built thing over a place stands, m in the world, by the same rule; none = the answer for open sky. GatherBuilt first, once a frame</summary>
        public float TopOver(Vector3 ground, float overM, float upM, float none)
        {
            float top = none; int n = Physics.RaycastNonAlloc(ground + Vector3.up * upM, Vector3.down, hits, upM - overM, ~0, QueryTriggerInteraction.Ignore); for (int i = 0; i < n; i++) if (hits[i].point.y > top && Still(hits[i].collider)) top = hits[i].point.y;
            var o = new Vector2(ground.x, ground.z);
            foreach (var p in builtNow)
            {
                float reach = p.R + SideM; for (int i = 0; i < p.S.Length; i++)
                {
                    if (p.S[i].S == SegState.Ash) continue; WoodFire.SegEnds(p, i, out var a, out var b); var a2 = new Vector2(a.x, a.z); var ab = new Vector2(b.x, b.z) - a2; float k = ab.sqrMagnitude > 1e-8f ? Mathf.Clamp01(Vector2.Dot(o - a2, ab) / ab.sqrMagnitude) : 0f;
                    float y = Mathf.Lerp(a.y, b.y, k); if (y > top && y >= ground.y + overM && y <= ground.y + upM && (a2 + ab * k - o).sqrMagnitude <= reach * reach) top = y;
                }
            }
            return top;
        }
        bool Built(Vector3 from) => Wood != null && BuiltOver(Wood.Pieces, from);
        bool BuiltOver(System.Collections.Generic.List<WoodPiece> pieces, Vector3 from)
        {
            var o = new Vector2(from.x, from.z);
            foreach (var p in pieces)
            {
                if (!p.Fixed || p.Held || p.Carried) continue; float reach = p.R + SideM;
                {   // the whole piece first: most lie nowhere near
                    var pa = new Vector2(p.A.x, p.A.z); var pab = new Vector2(p.B.x, p.B.z) - pa; float q = pab.sqrMagnitude > 1e-8f ? Mathf.Clamp01(Vector2.Dot(o - pa, pab) / pab.sqrMagnitude) : 0f; if ((pa + pab * q - o).sqrMagnitude > reach * reach) continue;
                }
                for (int i = 0; i < p.S.Length; i++)
                {
                    if (p.S[i].S == SegState.Ash) continue; WoodFire.SegEnds(p, i, out var a, out var b); var a2 = new Vector2(a.x, a.z); var ab = new Vector2(b.x, b.z) - a2;
                    float k = ab.sqrMagnitude > 1e-8f ? Mathf.Clamp01(Vector2.Dot(o - a2, ab) / ab.sqrMagnitude) : 0f; float y = Mathf.Lerp(a.y, b.y, k);
                    if (y >= from.y + OverM && y <= from.y + UpM && (a2 + ab * k - o).sqrMagnitude <= reach * reach) return true;
                }
            }
            return false;
        }
        bool Still(Collider c)
        {
            if (him && c.transform.IsChildOf(him) || c is CharacterController) return false;
            if (c.attachedRigidbody) return false; // a body, held still or not: raiders' boxes, items, what he carries. Nothing built or wrecked has one
            if (c.GetComponentInParent<GE.Survival.Core.IHit>() != null) return false; // what the gun can hit: the breaker, the raiders
            return !c.GetComponentInParent<Animator>() && !c.GetComponentInParent<CharacterController>();
        }
    }

    // ROOF-1, the ground (director 12-26: "that is how roof work everywhere"): no snow FALLS on ground under a roof. Snow the wind drives in, and snow that lay there before, are left alone.
    // One look for each drift cell (1 m), from the snow at its middle, by the roof rule above. The answers are kept by their place in the world, so a window that moves finds them.
    // The live window (DriftGrid.Covered) is filled from them, at most Looks a frame: half on the square round him (a roof he builds counts within a second), half on the rest and
    // on a margin round the window, places not yet known first. Far ground that catches up (SnowField.Roofed) is answered from the same store, or looked at then and there.
    public sealed class GroundRoof
    {
        public const int Looks = 32, NearCells = 12, MarginCells = 32, WalkCells = 2048, MostCells = 512; // a frame; half the near square; past the window's edge; places passed over a frame; no bigger a store than this squared
        readonly SnowOverhead roof; SnowField f; int n, near, seek, again; int[] gx, gz; byte[] ans; bool[] cov; Vector2Int corner; DriftSim drift;
        public int Looked { get; private set; } public int LookedFar { get; private set; } public long Ticks { get; private set; } public long TicksFar { get; private set; } // looks and time: the store's filling, and the ground that asked for itself
        public int Under { get { int c = 0; if (cov != null) foreach (var b in cov) if (b) c++; return c; } } // cells of the window under a roof now
        public GroundRoof(SnowOverhead r) { roof = r; }

        // the lattice cell's place in the world, in whole cells: the same land keeps it when the ground's window moves
        Vector2Int Base() { float dc = f.Data.Cell * f.K; return new Vector2Int(Mathf.FloorToInt(f.Data.Origin.x / dc + 0.1f), Mathf.FloorToInt(f.Data.Origin.y / dc + 0.1f)); }
        int Slot(int x, int z) => ((z % n + n) % n) * n + (x % n + n) % n;
        bool Look(int lx, int lz)
        {
            var D = f.Data; float mid = (f.K - 1) * 0.5f, x = D.Origin.x + Mathf.Min(lx * f.K + mid, D.Nx - 1) * D.Cell, z = D.Origin.y + Mathf.Min(lz * f.K + mid, D.Nz - 1) * D.Cell;
            return roof.OverGround(new Vector3(x, D.SurfaceHeight(x, z) + 0.05f, z));
        }
        void Keep(int wx, int wz, bool v)
        {
            int s = Slot(wx, wz); gx[s] = wx; gz[s] = wz; ans[s] = v ? (byte)2 : (byte)1;
            int i = wx - corner.x, j = wz - corner.y; if (i >= 0 && j >= 0 && i < drift.Nx && j < drift.Nz) cov[j * drift.Nx + i] = v;
        }
        byte Known(int wx, int wz) { int s = Slot(wx, wz); return ans[s] != 0 && gx[s] == wx && gz[s] == wz ? ans[s] : (byte)0; }
        bool Far(int lx, int lz)
        {
            var b = Base(); int wx = b.x + lx, wz = b.y + lz; byte k = Known(wx, wz); if (k != 0) return k == 2;
            long t = System.Diagnostics.Stopwatch.GetTimestamp(); bool v = Look(lx, lz); TicksFar += System.Diagnostics.Stopwatch.GetTimestamp() - t; LookedFar++; if (v) RoofedFar++; if (f.InWindow(lx, lz)) Keep(wx, wz, v); if (!v && OpenFar != null) OpenFar.Add(new Vector2Int(wx, wz)); return v; // kept if it lies in the window (a slot far off would push out one near him)
        }
        // the gates: far ground told open, looked at again later (had what stands over it its colliders by then?). Null: nothing is noted
        public System.Collections.Generic.List<Vector2Int> OpenFar; public int RoofedFar; // RoofedFar: far looks that said roof
        public int OpenFarRoofedNow(out int looked) { looked = 0; int c = 0; var b = Base(); roof.GatherBuilt(); foreach (var w in OpenFar) { int lx = w.x - b.x, lz = w.y - b.y; if (lx < 0 || lz < 0 || lx >= f.LatticeX || lz >= f.LatticeZ) continue; looked++; if (Look(lx, lz)) c++; } return c; }
        // once a frame, after the snow has taken its step and moved its window
        public void Tick(SnowField field, Vector3 him)
        {
            if (field == null || field.Drift == null) return; long t0 = System.Diagnostics.Stopwatch.GetTimestamp(); roof.GatherBuilt();
            if (field != f || field.Drift != drift)
            {
                int size = Mathf.Max(field.Drift.Nx, field.Drift.Nz) + 2 * MarginCells + 8; if (size > MostCells) { f = null; drift = null; return; }
                if (field != f || size != n) { gx = new int[size * size]; gz = new int[size * size]; ans = new byte[size * size]; near = seek = again = 0; } // the same ground with a new window (a long jump makes one) keeps the store: it holds what that jump has just looked at
                f = field; drift = f.Drift; n = size; cov = new bool[drift.Nx * drift.Nz]; corner = new Vector2Int(int.MinValue, 0); drift.Grid.Covered = cov; f.Roofed = Far;
            }
            var b = Base(); var c = new Vector2Int(b.x + f.WinX0, b.y + f.WinZ0);
            if (c != corner) { corner = c; for (int j = 0; j < drift.Nz; j++) for (int i = 0; i < drift.Nx; i++) cov[j * drift.Nx + i] = Known(c.x + i, c.y + j) == 2; } // the window moved: its cells anew from the store
            float dc = f.Data.Cell * f.K; int hx = Mathf.FloorToInt((him.x - f.Data.Origin.x) / dc), hz = Mathf.FloorToInt((him.z - f.Data.Origin.y) / dc);
            int side = 2 * NearCells; for (int k = 0; k < Looks / 2; k++) { int q = near = (near + 1) % (side * side); At(hx - NearCells + q % side, hz - NearCells + q / side); }
            int w = Mathf.Max(drift.Nx, drift.Nz) + 2 * MarginCells, x0 = hx - w / 2, z0 = hz - w / 2, left = Looks / 2;
            for (int k = 0; k < WalkCells && left > 0; k++) { int q = seek = (seek + 1) % (w * w), lx = x0 + q % w, lz = z0 + q / w; if (Known(b.x + lx, b.y + lz) == 0 && At(lx, lz)) left--; }
            for (; left > 0; left--) { int q = again = (again + 1) % (w * w); At(x0 + q % w, z0 + q / w); }
            Ticks += System.Diagnostics.Stopwatch.GetTimestamp() - t0;
            bool At(int lx, int lz) { if (lx < 0 || lz < 0 || lx >= f.LatticeX || lz >= f.LatticeZ) return false; Keep(b.x + lx, b.y + lz, Look(lx, lz)); Looked++; return true; }
        }
    }
}
