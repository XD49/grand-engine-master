using GE.Survival.Fire;
using GE.Survival.Snow;
using UnityEngine;

namespace GE.Survival.FireScene
{
    // FIRE step 4: the one snow grid behind the wood fire's IWoodSnow. The snow that falls and drifts onto the fire is the same layer
    // the walker sinks into and the chunks draw; the fire melts it there, so a pit shows round a strong fire and a weak one is covered.
    public sealed class GridWoodSnow : IWoodSnow, IWoodSnowRing, IWoodSnowRim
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
        // the drift window's own shelter (the upwind horizon: a wall, a bank, a rise); outside the window: open
        public float ShelterAt(Vector2 xz)
        {
            var d = field.Drift; if (d == null) return 0f; float c = field.Data.Cell;
            int lx = Mathf.FloorToInt((xz.x - field.Data.Origin.x + c * 0.5f) / d.Cell) - field.WinX0, lz = Mathf.FloorToInt((xz.y - field.Data.Origin.y + c * 0.5f) / d.Cell) - field.WinZ0;
            float sh = lx >= 0 && lz >= 0 && lx < d.Nx && lz < d.Nz ? d.Shelter[d.Index(lx, lz)] : 0f;
            return RayShelter == null ? sh : Mathf.Max(sh, RayCached(xz));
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
        bool Built(Vector3 from)
        {
            if (Wood == null) return false; var o = new Vector2(from.x, from.z);
            foreach (var p in Wood.Pieces)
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
}
