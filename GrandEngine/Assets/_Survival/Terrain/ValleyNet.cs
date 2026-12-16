using System;
using System.Collections.Generic;
using GE.Survival.World;

namespace GE.Survival.Terrain
{
    // VALLEY-NET-1 (12-15): the land made by rivers cutting into rising ground, once per new game, on a coarse grid over the world.
    // Stream power (cutting = K * sqrt(area) * slope, against uplift) solved implicitly in flow order (Braun and Willett 2013),
    // hollows filled each step so every cell drains to the one outlet (priority flood, Barnes 2014), a slope limit for the hillsides.
    // Then a glacier rule by hand: valley floors widen and deepen with drainage area (U shape), so side valleys hang above the main one;
    // basins along the deepened floors become lakes. Outputs height, flow, area, lakes, the river graph with its junctions, a start spot.
    // Plain C# only (no engine types, no Pow/Exp/Sin): + - * / and sqrt give the same numbers on every machine (co-op, fixed coordinates).
    [Serializable]
    public sealed class ValleyNetSettings
    {
        // every number a guess (VALLEY-NET-1 stage A)
        public float worldM = 5000f;          // the world's side, m
        public int cells = 512;               // grid cells per side (about 9.8 m)
        public int steps = 40;                // erosion steps (40 x 10 gives the same land as 100 x 4 in half the time)
        public float stepTime = 10f;          // time per step (uplift units)
        public float uplift = 1f;             // uplift per unit time, m (the scale of the land)
        public float upliftNoise = 0.5f;      // +- share of the uplift that varies over the map
        public float upliftNoiseM = 1800f;    // its size, m
        public float rimUplift = 0.5f;        // extra uplift toward the world edge (a rim of hills; the outlet cuts through it)
        public float rimM = 700f;             // ...within this of the edge, m
        public float slopeAt1km2 = 0.05f;     // river slope where 1 km2 drains (sets K: K = uplift / (slope * 1000))
        public float maxSlope = 0.75f;        // hillside slope limit (about 37 deg)
        public float rockVar = 0.45f;         // rock hardness +- share (K varies: valleys bend round hard rock, bars where they cross)
        public float rockSizeM = 600f;        // its size, m
        public float routeJitter = 0.45f;     // random weight on each cell's 8 directions (breaks the grid's straight lines)
        public int softenPasses = 3;          // 1-2-1 blur passes at the end (the 10 m facets)
        public float startNoiseM = 6f;        // starting roughness, m
        public float startTilt = 0.003f;      // starting tilt toward the outlet
        // glacier rule
        public float glacierMinArea = 4e5f;   // valleys draining more than this (m2) were glaciated
        public float floorK = 5f;             // floor half width = floorK * area^0.25 (m), so 1 km2 -> 158 m, 20 km2 -> 334 m
        public float widthPower = 0f;         // VALLEY-W: 0 = width by area^0.25 (as before) .. 1 = about area^0.5 (equal at glacierMinArea)
        public float narrowSteep = 0f;        // VALLEY-W: floors narrower on steep rivers: width / (1 + this x the river's slope + ...)
        public float narrowFromM = 0f; // VALLEY-W: narrowing counts the river height above this, m
        public float narrowHigh = 15f; // director's pick 12-16 (page 10d8)         // VALLEY-W: ... + this x the river's height in km)
        public float floorStepM = 5f;         // VALLEY-W: one floor stamp per this much river length (every step stamps: smooth troughs, no beads)
        public float flatShare = 0.5f;        // the flat part of the floor half width
        public float wallK = 1.1f;            // the U wall: rises wallK * (d - flat)^2 / halfwidth
        public float deepenK = 1.2f;          // floor sinks deepenK * (area^0.25 - min^0.25) m below the river (side valleys hang)
        public float floorTilt = 0.02f;       // the floor rises this much per m away from its middle (water gathers in one river)
        public bool glacier = true;           // off: river cutting only (stage A comparison maps)
        public float junctionBasinM = 4f;     // a hollow this deep below a major junction, m
        public float moraineM = 6f;           // the moraine dam below a major junction, m (the lake's sill)
        public float moraineThickM = 45f;     // its half thickness along the valley, m
        public float junctionBasinLen = 3f;   // ...this long down the floor, times the floor half width
        public float joinMarginM = 4f;        // a side arm stops where a bigger trough's floor is within this of its own floor, m
        public float widthVar = 0.3f;         // floor width +- share along an arm
        public float sideVar = 0.25f;         // each side's own +- share
        public float widthSizeM = 450f;       // their size along the arm, m
        public float wallVar = 0.45f;         // wall steepness +- share
        public float wallSizeM = 350f;        // its stretches, m
        public float headTaperM = 500f;       // a valley head narrows over this, m
        public float basinM = 4f;             // basins along the floor up to this deep (they fill as lakes)
        public float basinSizeM = 900f;       // their size along the floor, m
        public float basinShare = 0.35f;      // share of the floor that has a basin
        // outputs
        public float riverMinArea = 2.5e5f;   // a river line where this drains (m2)
        public float junctionMinArea = 6e5f;  // a junction counts where two arms each drain this
        public float lakeMinDepth = 0.4f;     // m
        // start spot
        public float startFlatR = 60f;        // the flat circle round the start, radius m (director 12-17: 120 m across, was 200)
        public float startFlatM = 5f;         // height range allowed in it, m (12-17: back to 5 with the 60 m circle; 8 was needed only for the 100 m one)
        public float startPondM = 300f;       // a lake within this, m
        public float startJunctionM = 900f;   // a junction within this, m
        public float startEdgeM = 900f;       // away from the world edge, m
        public float startRiverM = 40f;       // at least this from a river, m
        public float startLineDropM = 0.5f;    // HOME-A: the game's water on a line sits this far under the net's ground there (a creek's channel 0.8 less its water 0.3; the river's 1.5 - 0.6), m
        public float startAboveWaterM = 1.5f; // HOME-A 12-17: the start stands at least this over its water (the nearest big lake's surface, or the main river's ground), m (0 = off)
        public float startRiverBesideM = 150f; // START-R 12-16: no lake spot found -> a spot at most this far from a main river (0 = off), m
        public int startPondCells = 12;       // the pond: at least this many cells (about 1100 m2)
        public int maxTries = 8;
        // MOUNTAIN-1 (12-16): giant mountains, a list (0-3); x, z as a share of the world side, height and radius in m. Every number a guess
        [Serializable] public sealed class Giant { public float x = 0.5f, z = 0.5f, heightM = 600f, radiusM = 900f; }
        public List<Giant> giants = new List<Giant>(); // none by default (Lead 12-16: the land he walked stays until he picks a layout)
        public float giantKeep = 3f;          // the giant keeps rising against the rivers: this x its height over the whole erosion time
        public float giantHard = 0.7f;        // MOUNTAIN-1b: the upper giant is hard rock: rivers cut this much slower there (0-1)
        public float giantOutletGapM = 1200f; // no giant within this of the river outlet (the rivers leave through a gap), m
        public float giantWarp = 0.3f;        // MOUNTAIN-1c: the bell is drawn on ground warped by this x its radius (spurs, bays, an off-round top)
        public float giantWarpM = 700f;       // the warp's feature size, m
        public float shelfWobble = 1.5f;      // shelf lines wander up and down by this x shelfEveryM (rock bands, not drawn rings)
        public float giantMaxSlope = 1.0355303f; // the hillside cap on a giant (tan; 1.036 = 46 deg), instead of maxSlope
        public float shelfEveryM = 50f;       // a shelf every this much height on a giant, m (0 = none)
        public float shelfWidthM = 70f;       // about this wide, m
        public float startGiantMinM = 1000f;  // the start spot this far from the first giant at least, m
        public float startGiantMaxM = 3000f;  // and at most, m
        public float startAtX = -1f, startAtZ = -1f; // a placed start (share of the side; -1 = free): the land is not reseeded, the search circle grows
        public float startAtR = 400f;         // the search circle around it, m
    }

    public sealed class ValleyNet
    {
        public struct Junction { public float X, Z; public int Arms; public float Area; public bool Major; }
        public sealed class RiverLine { public List<float> X = new List<float>(), Z = new List<float>(), Area = new List<float>(), H = new List<float>(); public int From = -1, To = -1; }

        public readonly ValleyNetSettings S; public readonly int N; public readonly float Cell; public int Seed, UsedSeed, Tries;
        public float[] H;          // ground, m
        public float[] Water;      // lake surface above the ground, m (0: dry)
        public float[] Area;       // drainage area, m2
        public int[] Recv;         // receiver cell (itself at the outlet)
        public int Outlet;
        public readonly List<Junction> Junctions = new List<Junction>();
        public readonly List<RiverLine> Rivers = new List<RiverLine>();
        public float StartX, StartZ; public bool HasStart;
        public double BuildMs, ErodeMs;

        float[] hf; int[] order; float[] upl; float[] kf, jit; float[] capOf, gH, gTop, gPeak; float gb; int startGrow = 1, bSeed;
        public static Action<string, float[]> Probe; // parity gate only: each stage's numbers (null in the game)
        static readonly int[] DX = { 1, -1, 0, 0, 1, 1, -1, -1 }, DZ = { 0, 0, 1, -1, 1, -1, 1, -1 };
        static readonly float[] DL = { 1f, 1f, 1f, 1f, 1.41421356f, 1.41421356f, 1.41421356f, 1.41421356f };

        // PARITY-1 (12-16): Mono keeps float sums in double between steps, the page rounds each step: every float step here goes
        // through F (round to float), op for op as the page's valleynet.js, so the editor, the player and the page make the same land.
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)] static float F(double v) => (float)v;
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)] static float Sqrtf(float v) => (float)Math.Sqrt(v);
        // World/Noise.cs's gradient noise with every step rounded (Noise.cs is shared with other systems and stays as it is)
        static float Fade(float t) => (float)((float)((float)(t * t) * t) * (float)((float)(t * (float)((float)(t * 6f) - 15f)) + 10f));
        static float Grad(uint h, float x, float z)
        {
            switch (h & 7)
            {
                case 0: return (float)(x + z); case 1: return (float)(x - z); case 2: return (float)(-x + z); case 3: return (float)(-x - z);
                case 4: return x; case 5: return -x; case 6: return z; default: return -z;
            }
        }
        static float Gradient(int seed, float x, float z)
        {
            int ix = Noise.FloorToInt(x), iz = Noise.FloorToInt(z); float fx = (float)(x - ix), fz = (float)(z - iz);
            float a = Grad(Noise.Hash(seed, ix, iz), fx, fz), b = Grad(Noise.Hash(seed, ix + 1, iz), (float)(fx - 1f), fz);
            float c = Grad(Noise.Hash(seed, ix, iz + 1), fx, (float)(fz - 1f)), d = Grad(Noise.Hash(seed, ix + 1, iz + 1), (float)(fx - 1f), (float)(fz - 1f));
            float u = Fade(fx), v = Fade(fz);
            float ab = (float)(a + (float)((float)(b - a) * u)), cd = (float)(c + (float)((float)(d - c) * u));
            return (float)((float)(ab + (float)((float)(cd - ab) * v)) * 0.7f);
        }
        static float Fbm(int seed, float x, float z, float freq, int octaves)
        {
            float sum = 0f, amp = 1f, norm = 0f;
            for (int o = 0; o < octaves; o++)
            {
                sum = (float)(sum + (float)(amp * Gradient(seed + o * 101, (float)((float)(x * freq) + (float)(o * 17.31f)), (float)((float)(z * freq) - (float)(o * 9.17f)))));
                norm = (float)(norm + amp); amp = (float)(amp * 0.5f); freq = (float)(freq * 2f);
            }
            return (float)(sum / norm);
        }

        public ValleyNet(int seed, ValleyNetSettings s = null)
        {
            S = s ?? new ValleyNetSettings(); N = S.cells; Cell = (float)(S.worldM / N); Seed = seed;
            var sw = System.Diagnostics.Stopwatch.StartNew();
            if (S.startAtX >= 0f)
            {
                UsedSeed = seed; Build(seed);
                for (Tries = 1; Tries <= S.maxTries; Tries++) { startGrow = Tries; if (!S.glacier || FindStart()) break; }
            }
            else for (Tries = 1; Tries <= S.maxTries; Tries++)
            {
                UsedSeed = Tries == 1 ? seed : seed * 7919 + Tries * 104729;
                Build(UsedSeed);
                if (!S.glacier || FindStart()) break; // river cutting only (for comparison): no start search
            }
            BuildMs = sw.Elapsed.TotalMilliseconds;
        }

        // ---- helpers ----
        float Rnd(int seed, int salt) => Noise.Hash01(seed, salt, 7, 3);
        public float X(int i) => (float)((float)(i % N + 0.5f) * Cell);
        public float Z(int i) => (float)((float)(i / N + 0.5f) * Cell);

        void Build(int seed)
        {
            bSeed = seed;
            int n2 = N * N; H = new float[n2]; hf = new float[n2]; Water = new float[n2]; Area = new float[n2]; Recv = new int[n2]; order = new int[n2]; upl = new float[n2];
            Junctions.Clear(); Rivers.Clear(); HasStart = false;
            // the outlet: a cell on the edge, the side and place from the seed (not near a corner)
            int side = (int)(float)(Rnd(seed, 1) * 4f) & 3; int along = (int)(float)(N * (float)(0.25f + (float)(0.5f * Rnd(seed, 2))));
            int ox = side == 0 ? 0 : side == 1 ? N - 1 : along, oz = side == 2 ? 0 : side == 3 ? N - 1 : along;
            if (side < 2) oz = along;
            Outlet = oz * N + ox; kf = new float[n2]; jit = new float[n2 * 8]; float rj = S.routeJitter;
            for (int i = 0; i < n2; i++) for (int d = 0; d < 8; d++) jit[i * 8 + d] = (float)(1f + (float)(rj * (float)((float)(2f * Noise.Hash01(seed, i, d, 77)) - 1f)));
            float oxm = X(Outlet), ozm = Z(Outlet), W = S.worldM;
            float un = (float)(1f / S.upliftNoiseM), rk = (float)(1f / S.rockSizeM), st0 = (float)(1f / 120f);
            for (int i = 0; i < n2; i++)
            {
                float x = X(i), z = Z(i);
                float edge = Math.Min(Math.Min(x, (float)(W - x)), Math.Min(z, (float)(W - z)));
                float rim = (float)(1f - Smooth(0f, S.rimM, edge));
                float dox = (float)(x - oxm), doz = (float)(z - ozm), dOut = Sqrtf((float)((float)(dox * dox) + (float)(doz * doz)));
                rim = (float)(rim * Smooth(300f, 900f, dOut)); // the outlet's gap in the rim
                upl[i] = (float)(S.uplift * (float)((float)(1f + (float)((float)(S.upliftNoise * Fbm(seed + 11, x, z, un, 3)) * 2.5f)) + (float)(S.rimUplift * rim)));
                if (upl[i] < (float)(0.1f * S.uplift)) upl[i] = (float)(0.1f * S.uplift);
                kf[i] = Clamp((float)(1f + (float)((float)(S.rockVar * 2.5f) * Fbm(seed + 41, x, z, rk, 3))), 0.3f, 2f); // rock: soft cuts fast, hard holds (bends, bars)
                H[i] = (float)((float)(S.startTilt * dOut) + (float)(S.startNoiseM * (float)(Fbm(seed + 13, x, z, st0, 4) + 1f)));
            }
            var pr = Probe; if (pr != null) { pr("upl", upl); pr("kf", kf); pr("H0", H); pr("jit", jit); }
            GiantUplift();
            H[Outlet] = 0f;
            var ew = System.Diagnostics.Stopwatch.StartNew();
            float K = (float)(S.uplift / (float)(S.slopeAt1km2 * 1000f)), stt = S.stepTime;
            for (int st = 0; st < S.steps; st++)
            {
                Route();
                // stream power, implicit, in flow order (receivers first): h = (h + U dt + F h_r) / (1 + F), F = K dt sqrt(A) / L
                for (int k = 0; k < n2; k++)
                {
                    int i = order[k]; if (i == Outlet) { H[i] = 0f; continue; }
                    int r = Recv[i]; float L = Dist(i, r);
                    float Fk = (float)((float)((float)((float)(K * kf[i]) * stt) * Sqrtf(Area[i])) / L);
                    H[i] = (float)((float)((float)(hf[i] + (float)(upl[i] * stt)) + (float)(Fk * H[r])) / (float)(1f + Fk));
                }
                SlopeLimit();
                if (gTop != null) for (int i = 0; i < n2; i++) if (H[i] > gTop[i]) H[i] = gTop[i];
                if (pr != null && st == 0) { pr("area0", Area); pr("hf0", hf); pr("step0", H); }
            }
            if (pr != null) pr("eroded", H);
            ErodeMs = ew.Elapsed.TotalMilliseconds;
            Route();
            Graph(); Smooth(Rivers);
            if (S.glacier) Glacier(seed);
            if (pr != null) pr("glacier", H);
            Soften(S.softenPasses);
            // MOUNTAIN-1b: the giant's top keeps its bell (the set height is the real top); gullies stay on the lower slopes
            if (gPeak != null) for (int i = 0; i < n2; i++) if (H[i] < gPeak[i]) H[i] = gPeak[i];
            Shelves();
            // MOUNTAIN-1b: shelves cut after erosion leave closed hollows where they cross gullies: fill them to their spill height (no lakes on giants)
            if (gH != null)
            {
                Route();
                for (int i = 0; i < n2; i++)
                {
                    if (hf[i] <= H[i]) continue;
                    // inside a giant's reach (radius x 1.3, the warp moves the bell): no lake
                    foreach (var g in S.giants) { float dx = (float)(X(i) - (float)(g.x * W)), dz = (float)(Z(i) - (float)(g.z * W)), r = (float)(g.radiusM * 1.3f); if ((float)((float)(dx * dx) + (float)(dz * dz)) < (float)(r * r)) { H[i] = hf[i]; break; } }
                }
            }
            Route();
            Junctions.Clear(); Rivers.Clear();
            for (int i = 0; i < n2; i++) { float d = (float)(hf[i] - H[i]); Water[i] = d >= S.lakeMinDepth ? d : 0f; }
            Graph(); Smooth(Rivers);
        }

        float Dist(int i, int r) { int dx = i % N - r % N, dz = i / N - r / N; return (float)((dx != 0 && dz != 0 ? 1.41421356f : 1f) * Cell); }
        static float Smooth(float a, float b, float x) { float t = (float)((float)(x - a) / (float)(b - a)); t = t < 0f ? 0f : t > 1f ? 1f : t; return (float)((float)(t * t) * (float)(3f - (float)(2f * t))); }

        // fill hollows from the outlet (priority flood + a small rise, so flats drain), steepest descent on the filled land,
        // the order lowest first (every receiver comes before its donors), the area summed down the flow
        void Route()
        {
            int n2 = N * N; var done = new bool[n2]; var heap = new Heap(n2);
            hf[Outlet] = H[Outlet]; heap.Push(hf[Outlet], Outlet); done[Outlet] = true; int k = 0;
            while (heap.Count > 0)
            {
                int i = heap.Pop(); order[k++] = i; int x = i % N, z = i / N; float hi = hf[i];
                for (int d = 0; d < 8; d++)
                {
                    int nx = x + DX[d], nz = z + DZ[d]; if (nx < 0 || nz < 0 || nx >= N || nz >= N) continue;
                    int j = nz * N + nx; if (done[j]) continue; done[j] = true;
                    float hj = H[j]; float lim = (float)(hi + 1e-3f); hf[j] = hj > lim ? hj : lim; heap.Push(hf[j], j);
                }
            }
            for (int i = 0; i < n2; i++)
            {
                if (i == Outlet) { Recv[i] = i; continue; }
                int x = i % N, z = i / N, best = -1; float bs = 0f;
                for (int d = 0; d < 8; d++)
                {
                    int nx = x + DX[d], nz = z + DZ[d]; if (nx < 0 || nz < 0 || nx >= N || nz >= N) continue;
                    // each cell and direction a fixed random weight: the water does not follow the grid's 8 directions for long
                    int j = nz * N + nx; float s = (float)((float)((float)(hf[i] - hf[j]) / DL[d]) * jit[i * 8 + d]);
                    if (s > bs) { bs = s; best = j; }
                }
                Recv[i] = best;
            }
            float a0 = (float)(Cell * Cell);
            for (int i = 0; i < n2; i++) Area[i] = a0;
            for (int q = n2 - 1; q > 0; q--) { int i = order[q]; Area[Recv[i]] = (float)(Area[Recv[i]] + Area[i]); }
        }

        // MOUNTAIN-1: each giant is a bell (smoothstep of 1 - d / radius): it starts that high and keeps rising against the rivers,
        // and inside it the hillside cap is giantMaxSlope (rock faces) instead of maxSlope. Mirrors the HTML tuner line by line (parity gate)
        float GiantShape(float x, float z)
        {
            float W = S.worldM, best = 0f, fq = (float)(1f / S.giantWarpM), wx = Fbm(bSeed + 91, x, z, fq, 3), wz = Fbm(bSeed + 92, x, z, fq, 3);
            foreach (var g in S.giants)
            {
                // MOUNTAIN-1c: the bell is drawn on warped ground (spurs, bays, an off-round top; the top still reaches the set height)
                float A = (float)(S.giantWarp * g.radiusM);
                float dx = (float)((float)(x + (float)(A * wx)) - (float)(g.x * W)), dz = (float)((float)(z + (float)(A * wz)) - (float)(g.z * W)), d = Sqrtf((float)((float)(dx * dx) + (float)(dz * dz)));
                float c = (float)(1f - (float)(d / g.radiusM)); if (c <= 0f) continue; float b = (float)((float)(c * c) * (float)(3f - (float)(2f * c)));
                float v = (float)(b * g.heightM); if (v > best) { best = v; gb = b; }
            }
            return best;
        }
        void GiantUplift()
        {
            int n2 = N * N; capOf = null; gH = null; gTop = null; gPeak = null;
            if (S.giants == null || S.giants.Count == 0) return;
            var g = new float[n2]; var cap = new float[n2]; var top = new float[n2]; var peak = new float[n2]; float sm = (float)(S.maxSlope * Cell), gm = (float)(S.giantMaxSlope * Cell);
            float per = (float)(S.giantKeep / (float)(S.steps * S.stepTime)), oxm = X(Outlet), ozm = Z(Outlet);
            for (int i = 0; i < n2; i++)
            {
                gb = 0f; float v = GiantShape(X(i), Z(i)), b = gb; top[i] = float.MaxValue;
                // the rivers leave through a gap: no giant within giantOutletGapM of the outlet (fading in from a quarter of it)
                float ox = (float)(X(i) - oxm), oz = (float)(Z(i) - ozm), og = Smooth((float)(S.giantOutletGapM * 0.25f), S.giantOutletGapM, Sqrtf((float)((float)(ox * ox) + (float)(oz * oz))));
                v = (float)(v * og); b = (float)(b * og); g[i] = v; cap[i] = sm;
                if (v > 0f)
                {
                    H[i] = (float)(H[i] + v); upl[i] = (float)(upl[i] + (float)(v * per)); float t = Smooth(0f, 30f, v); cap[i] = (float)(sm + (float)(t * (float)(gm - sm)));
                    // hard rock on the upper giant (rivers cut slower), and the bell is the top: the set height is the real height (above the outlet, 0 m)
                    float hd = Smooth(0.2f, 0.5f, b); kf[i] = (float)(kf[i] * (float)(1f - (float)(S.giantHard * hd)));
                    float s = Smooth(0.3f, 0.6f, b); if (s > 0f) top[i] = (float)(v + (float)((float)(1f - s) * 100000f));
                    peak[i] = (float)(v * Smooth(0.6f, 0.9f, b));
                }
            }
            capOf = cap; gH = g; gTop = top; gPeak = peak;
        }
        // MOUNTAIN-1: shelves on the giants: every shelfEveryM of height a flat about shelfWidthM wide, the rise between at the local slope
        void Shelves()
        {
            if (gH == null || S.shelfEveryM <= 0f) return;
            float B = S.shelfEveryM, c2 = (float)(2f * Cell), f350 = (float)(1f / 350f); var o = (float[])H.Clone();
            for (int z = 1; z < N - 1; z++) for (int x = 1; x < N - 1; x++)
            {
                int i = z * N + x; if (gH[i] < (float)(B * 0.5f)) continue;
                float gx = (float)((float)(H[i + 1] - H[i - 1]) / c2), gz = (float)((float)(H[i + N] - H[i - N]) / c2), s = Sqrtf((float)((float)(gx * gx) + (float)(gz * gz)));
                float r = (float)(1f - (float)((float)(S.shelfWidthM * s) / B)); r = Clamp(r, 0.15f, 0.9f);
                // MOUNTAIN-1c: the shelf lines wander up and down (shelfWobble x the spacing), so they read as rock bands, not drawn rings
                float wob = (float)((float)(S.shelfWobble * B) * Fbm(bSeed + 93, X(i), Z(i), f350, 3));
                float bas = (float)(H[i] - gH[i]), t = (float)((float)(gH[i] + wob) / B); int k = (int)Math.Floor(t); float fr = (float)(t - k);
                float ramp = Smooth((float)(1f - r), 1f, fr), nh = (float)(bas + (float)((float)(k + ramp) * B));
                float fade = Smooth((float)(B * 0.5f), B, gH[i]); o[i] = (float)(H[i] + (float)(fade * (float)(nh - H[i])));
            }
            H = o;
        }

        // hillsides no steeper than maxSlope: lowest first, each cell at most its neighbours plus the limit
        void SlopeLimit()
        {
            int n2 = N * N; float sm = (float)(S.maxSlope * Cell); var cap = capOf;
            for (int k = 0; k < n2; k++)
            {
                int i = order[k], x = i % N, z = i / N; float h = H[i]; float smi = cap != null ? cap[i] : sm;
                for (int d = 0; d < 8; d++)
                {
                    int nx = x + DX[d], nz = z + DZ[d]; if (nx < 0 || nz < 0 || nx >= N || nz >= N) continue;
                    float lim = (float)(H[nz * N + nx] + (float)(smi * DL[d])); if (h > lim) h = lim;
                }
                H[i] = h;
            }
        }

        int Cl(int v) => v < 0 ? 0 : v >= N ? N - 1 : v;
        // the D8 lines step at 45 deg: Chaikin corner cutting (ends kept, so junctions stay joined), then a short running mean
        const float SmoothM = 40f; // the running mean reaches this far each way, m
        static float StepOf(RiverLine l) { int c = l.X.Count; if (c < 2) return 1f; float s = 0f; for (int k = 1; k < c; k++) { float dx = (float)(l.X[k] - l.X[k - 1]), dz = (float)(l.Z[k] - l.Z[k - 1]); s = (float)(s + Sqrtf((float)((float)(dx * dx) + (float)(dz * dz)))); } return (float)(s / (c - 1)); }
        static void Smooth(List<RiverLine> lines)
        {
            foreach (var l in lines)
            {
                for (int pass = 0; pass < 3; pass++)
                {
                    int c = l.X.Count; if (c < 3) break;
                    var nx = new List<float>(); var nz = new List<float>(); var na = new List<float>(); var nh = new List<float>();
                    nx.Add(l.X[0]); nz.Add(l.Z[0]); na.Add(l.Area[0]); nh.Add(l.H[0]);
                    for (int k = 0; k < c - 1; k++)
                    {
                        float ax = l.X[k], az = l.Z[k], bx = l.X[k + 1], bz = l.Z[k + 1];
                        nx.Add((float)((float)(0.75f * ax) + (float)(0.25f * bx))); nz.Add((float)((float)(0.75f * az) + (float)(0.25f * bz))); na.Add(l.Area[k]); nh.Add((float)((float)(0.75f * l.H[k]) + (float)(0.25f * l.H[k + 1])));
                        nx.Add((float)((float)(0.25f * ax) + (float)(0.75f * bx))); nz.Add((float)((float)(0.25f * az) + (float)(0.75f * bz))); na.Add(l.Area[k + 1]); nh.Add((float)((float)(0.25f * l.H[k]) + (float)(0.75f * l.H[k + 1])));
                    }
                    nx.Add(l.X[c - 1]); nz.Add(l.Z[c - 1]); na.Add(l.Area[c - 1]); nh.Add(l.H[c - 1]);
                    l.X = nx; l.Z = nz; l.Area = na; l.H = nh;
                }
                int m = l.X.Count; if (m < 9) continue; var sx = new float[m]; var sz = new float[m]; int win = Math.Max(6, (int)(float)(SmoothM / Math.Max(0.5f, StepOf(l))));
                for (int k = 0; k < m; k++)
                {
                    int lo = k - win < 0 ? 0 : k - win, hi = k + win >= m ? m - 1 : k + win, h = Math.Min(k - lo, hi - k); float ax = 0f, az = 0f;
                    for (int q = k - h; q <= k + h; q++) { ax = (float)(ax + l.X[q]); az = (float)(az + l.Z[q]); }
                    sx[k] = (float)(ax / (2 * h + 1)); sz[k] = (float)(az / (2 * h + 1));
                }
                for (int k = 0; k < m; k++) { l.X[k] = sx[k]; l.Z[k] = sz[k]; }
            }
        }

        static float Root4(float a) => (float)Math.Sqrt(Math.Sqrt(a));

        // the glacier rule: around every glaciated channel cell a U-shaped trough, its floor below the river by a share that grows with
        // the area (so the main floor sits lower than where a side valley comes in: a hanging step), basins along the floor; land = the lowest
        void Glacier(int seed)
        {
            int n2 = N * N; var g = new float[n2]; var gl = new int[n2]; for (int i = 0; i < n2; i++) { g[i] = float.MaxValue; gl[i] = -1; } // gl: the line whose floor made the cell
            float r0 = Root4(S.glacierMinArea);
            // every glaciated line point, biggest area first (ties by place in the list: the same order everywhere), so a side arm that
            // reaches a bigger trough's floor stops there (its river crosses the floor and joins; no twin rivers in one floor)
            var pts = new List<long>();
            for (int li = 0; li < Rivers.Count; li++) for (int p = 0; p < Rivers[li].X.Count; p++) if (Rivers[li].Area[p] >= S.glacierMinArea) pts.Add(((long)li << 20) | (long)p);
            pts.Sort((ka, kb) => { float aa = Rivers[(int)(ka >> 20)].Area[(int)(ka & 0xFFFFF)], ab = Rivers[(int)(kb >> 20)].Area[(int)(kb & 0xFFFFF)]; return aa > ab ? -1 : aa < ab ? 1 : ka.CompareTo(kb); });
            var along = new List<float[]>(); foreach (var ln in Rivers) { var s = new float[ln.X.Count]; for (int p = 1; p < s.Length; p++) { float ddx = (float)(ln.X[p] - ln.X[p - 1]), ddz = (float)(ln.Z[p] - ln.Z[p - 1]); s[p] = (float)(s[p - 1] + Sqrtf((float)((float)(ddx * ddx) + (float)(ddz * ddz)))); } along.Add(s); }
            float wsz = (float)(1f / S.widthSizeM), wlz = (float)(1f / S.wallSizeM), bsz = (float)(1f / S.basinSizeM), fst = S.floorStepM;
            foreach (var key in pts)
            {
                int li = (int)(key >> 20); var ln = Rivers[li]; int p = (int)(key & 0xFFFFF); float sAl = along[li][p];
                // VALLEY-W: one floor stamp per floorStepM along the line (ends kept): every step stamps, so the floor is a smooth trough, not beads
                if (p > 0 && p < ln.X.Count - 1 && Math.Floor((float)(sAl / fst)) == Math.Floor((float)(along[li][p - 1] / fst))) continue;
                float a = ln.Area[p];
                float x = ln.X[p], z = ln.Z[p]; int i = Cl((int)(float)(z / Cell)) * N + Cl((int)(float)(x / Cell));
                int p0 = p > 0 ? p - 1 : p, p1 = p < ln.X.Count - 1 ? p + 1 : p; float tx = (float)(ln.X[p1] - ln.X[p0]), tz = (float)(ln.Z[p1] - ln.Z[p0]), tl = Sqrtf((float)((float)(tx * tx) + (float)(tz * tz)));
                if (tl > 1e-4f) { tx = (float)(tx / tl); tz = (float)(tz / tl); } else { tx = 1f; tz = 0f; }
                // the width wanders along the arm, each side its own; the wall steepness in stretches; a valley head narrows
                float ra = Root4(a), W = (float)((float)(S.floorK * ra) * Clamp((float)(1f + (float)((float)(S.widthVar * 2.5f) * Fbm(seed + 51, x, z, wsz, 2))), 0.5f, 1.6f));
                if (ln.From < 0) W = (float)(W * (float)(0.35f + (float)(0.65f * Smooth(0f, S.headTaperM, sAl))));
                // VALLEY-W: width power (0: area^0.25 as before .. 1: about area^0.5, equal at glacierMinArea), narrower on steep or high rivers
                float wp = S.widthPower; if (wp != 0f) W = (float)(W * (float)((float)(1f - wp) + (float)(wp * Root4((float)(a / S.glacierMinArea)))));
                float da = (float)(along[li][p1] - along[li][p0]), chs = da > 1e-3f ? (float)(Math.Abs((float)(ln.H[p0] - ln.H[p1])) / da) : 0f;
                float nw = (float)((float)(1f + (float)(S.narrowSteep * chs)) + (float)((float)(S.narrowHigh * (ln.H[p] > S.narrowFromM ? (float)(ln.H[p] - S.narrowFromM) : 0f)) * 0.001f)); if (nw != 1f) W = (float)(W / nw);
                float Wl = (float)(W * Clamp((float)(1f + (float)((float)(S.sideVar * 2.5f) * Fbm(seed + 53, x, z, wsz, 2))), 0.6f, 1.5f));
                float Wr = (float)(W * Clamp((float)(1f + (float)((float)(S.sideVar * 2.5f) * Fbm(seed + 57, x, z, wsz, 2))), 0.6f, 1.5f));
                float wk = (float)(S.wallK * Clamp((float)(1f + (float)((float)(S.wallVar * 2.5f) * Fbm(seed + 59, x, z, wlz, 2))), 0.4f, 1.8f)), hr = ln.H[p];
                float bn = (float)((float)((float)((float)(Fbm(seed + 31, x, z, bsz, 2) * 1.5f) + 0.5f) - (float)(1f - S.basinShare)) / S.basinShare);
                float basin = bn > 0f ? (float)(S.basinM * (bn > 1f ? 1f : bn)) : 0f;
                // below a major junction the ice of two valleys dug a long hollow down the floor: a lake along the valley, so the start finds a pond
                if (ln.From >= 0 && ln.From < Junctions.Count && Junctions[ln.From].Major)
                {
                    float t = (float)(sAl / Math.Max(1f, (float)((float)(S.junctionBasinLen * S.floorK) * Root4(Junctions[ln.From].Area))));
                    if (t < 1f) { float jb = (float)((float)((float)((float)(S.junctionBasinM * 4f) * t) * (float)(1f - t)) * (float)(0.6f + (float)(0.8f * Rnd(seed, 600 + ln.From)))); if (jb > basin) basin = jb; }
                }
                float floor = (float)((float)(hr - (float)(S.deepenK * (float)(ra - r0))) - basin);
                if (gl[i] != li && g[i] <= (float)(floor + S.joinMarginM)) continue; // inside (or just above) another arm's floor already: this arm ends here
                float Wm = Wl > Wr ? Wl : Wr, reach = (float)(Wm * 1.6f); int rc = (int)(float)(reach / Cell) + 1, cx = i % N, cz = i / N;
                for (int dz = -rc; dz <= rc; dz++)
                {
                    int zz = cz + dz; if (zz < 0 || zz >= N) continue;
                    for (int dx = -rc; dx <= rc; dx++)
                    {
                        int xx = cx + dx; if (xx < 0 || xx >= N) continue;
                        float ex = (float)((float)((float)(xx + 0.5f) * Cell) - x), ez = (float)((float)((float)(zz + 0.5f) * Cell) - z); float d = Sqrtf((float)((float)(ex * ex) + (float)(ez * ez))); if (d > reach) continue;
                        float Ws = (float)((float)(ex * tz) - (float)(ez * tx)) > 0f ? Wl : Wr; if (d > (float)(Ws * 1.6f)) continue; float w = (float)(d - (float)(S.flatShare * Ws));
                        float v = (float)((float)(floor + (float)(S.floorTilt * d)) + (w > 0f ? (float)((float)((float)(wk * w) * w) / Ws) : 0f));
                        int j = zz * N + xx; if (v < g[j]) { g[j] = v; gl[j] = li; }
                    }
                }
            }
            for (int i = 0; i < n2; i++) if (g[i] < H[i]) H[i] = g[i];
            // a moraine across the floor at the end of each hollow below a major junction: the water backs up behind it along the valley
            for (int li = 0; li < Rivers.Count; li++)
            {
                var ln = Rivers[li]; if (ln.From < 0 || ln.From >= Junctions.Count || !Junctions[ln.From].Major) continue;
                float Wj = (float)(S.floorK * Root4(Junctions[ln.From].Area)), L = (float)(S.junctionBasinLen * Wj); var s = along[li]; int p = 0;
                while (p < s.Length - 1 && s[p] < L) p++; if (s[p] < (float)(L * 0.9f)) continue;
                int p0 = p > 0 ? p - 1 : p, p1 = p < s.Length - 1 ? p + 1 : p; float tx = (float)(ln.X[p1] - ln.X[p0]), tz = (float)(ln.Z[p1] - ln.Z[p0]), tl = Sqrtf((float)((float)(tx * tx) + (float)(tz * tz)));
                if (tl < 1e-4f) continue; tx = (float)(tx / tl); tz = (float)(tz / tl); float cx0 = ln.X[p], cz0 = ln.Z[p], half = S.moraineThickM, span = (float)(Wj * 1.3f);
                float hgt = (float)(S.moraineM * (float)(0.7f + (float)(0.6f * Rnd(seed, 700 + li))));
                int rc = (int)(float)(Math.Max(half, span) / Cell) + 2, ci = (int)(float)(cx0 / Cell), cj = (int)(float)(cz0 / Cell);
                for (int dz = -rc; dz <= rc; dz++) for (int dx = -rc; dx <= rc; dx++)
                {
                    int xx = ci + dx, zz = cj + dz; if (xx < 0 || zz < 0 || xx >= N || zz >= N) continue;
                    float ex = (float)((float)((float)(xx + 0.5f) * Cell) - cx0), ez = (float)((float)((float)(zz + 0.5f) * Cell) - cz0), al = (float)((float)(ex * tx) + (float)(ez * tz)), cr = (float)((float)(ex * tz) - (float)(ez * tx));
                    float qa = (float)(al / half), qc = (float)(cr / span); if ((float)(qa * qa) >= 1f || (float)(qc * qc) >= 1f) continue;
                    float bump = (float)((float)(hgt * (float)(1f - (float)(qa * qa))) * (float)(1f - (float)((float)((float)(qc * qc) * qc) * qc))); int j = zz * N + xx; H[j] = (float)(H[j] + bump);
                }
            }
            H[Outlet] = Math.Min(H[Outlet], 0f);
        }

        static float Clamp(float v, float a, float b) => v < a ? a : v > b ? b : v;
        // the 10 m facets of the slope limit: a few passes of a 1-2-1 blur (the outlet kept)
        void Soften(int passes)
        {
            var t = new float[N * N];
            for (int ps = 0; ps < passes; ps++)
            {
                for (int z = 0; z < N; z++) for (int x = 0; x < N; x++) { int i = z * N + x; float l = H[z * N + (x > 0 ? x - 1 : x)], r = H[z * N + (x < N - 1 ? x + 1 : x)]; t[i] = (float)((float)((float)(0.25f * l) + (float)(0.5f * H[i])) + (float)(0.25f * r)); }
                for (int z = 0; z < N; z++) for (int x = 0; x < N; x++) { int i = z * N + x; float d = t[(z > 0 ? z - 1 : z) * N + x], u = t[(z < N - 1 ? z + 1 : z) * N + x]; H[i] = (float)((float)((float)(0.25f * d) + (float)(0.5f * t[i])) + (float)(0.25f * u)); }
                H[Outlet] = Math.Min(H[Outlet], 0f);
            }
        }

        // ---- the river graph: cells draining riverMinArea; nodes = sources, junctions (two or more river donors), the outlet ----
        void Graph()
        {
            int n2 = N * N; var donors = new int[n2]; var bigDonors = new int[n2];
            for (int i = 0; i < n2; i++)
            {
                if (i == Outlet || Area[i] < S.riverMinArea) continue; int r = Recv[i]; donors[r]++;
                if (Area[i] >= S.junctionMinArea) bigDonors[r]++;
            }
            var node = new int[n2]; for (int i = 0; i < n2; i++) node[i] = -1;
            for (int i = 0; i < n2; i++)
            {
                if (Area[i] < S.riverMinArea) continue;
                if (donors[i] >= 2 || i == Outlet)
                {
                    node[i] = Junctions.Count;
                    Junctions.Add(new Junction { X = X(i), Z = Z(i), Arms = donors[i] + (i == Outlet ? 0 : 1), Area = Area[i], Major = bigDonors[i] >= 2 });
                }
            }
            // lines: from every source or junction down to the next junction or the outlet
            for (int i = 0; i < n2; i++)
            {
                if (Area[i] < S.riverMinArea || i == Outlet) continue;
                if (donors[i] != 0 && node[i] < 0) continue;
                var line = new RiverLine { From = node[i] }; int c = i;
                while (true)
                {
                    line.X.Add(X(c)); line.Z.Add(Z(c)); line.Area.Add(Area[c]); line.H.Add(H[c]);
                    if (c == Outlet) { line.To = node[c]; break; }
                    c = Recv[c]; if (node[c] >= 0) { line.X.Add(X(c)); line.Z.Add(Z(c)); line.Area.Add(Area[c]); line.H.Add(H[c]); line.To = node[c]; break; }
                }
                Rivers.Add(line);
            }
        }
        

        // ---- the start: a flat floor (startFlatR round it within startFlatM), a lake near, a major junction near, away from the edge ----
        bool FindStart()
        {
            int n2 = N * N; var big = BigLakes(); var dLake = Chamfer(i => big[i]); var dRiver = Chamfer(i => Area[i] >= S.riverMinArea);
            var js = new List<int>(); foreach (var j in Junctions) if (j.Major) js.Add((int)(float)(j.Z / Cell) * N + (int)(float)(j.X / Cell));
            if (js.Count == 0) return false;
            var dJunc = Chamfer(i => false, js);
            int fr = (int)(float)(S.startFlatR / Cell); float best = float.MaxValue; int bi = -1;
            // START-R (Lead 12-16): a spot beside a big lake first; only if none, a spot beside a main river
            for (int pass = 0; pass < 2 && bi < 0; pass++)
            {
            if (pass == 1 && !(S.startRiverBesideM > 0f)) break;
            for (int z = 2; z < N - 2; z += 2) for (int x = 2; x < N - 2; x += 2)
            {
                int i = z * N + x; float xm = X(i), zm = Z(i);
                if (Math.Min(Math.Min(xm, (float)(S.worldM - xm)), Math.Min(zm, (float)(S.worldM - zm))) < S.startEdgeM) continue;
                if (S.startAtX >= 0f) { float ax = (float)(xm - (float)(S.startAtX * S.worldM)), az = (float)(zm - (float)(S.startAtZ * S.worldM)); if (Sqrtf((float)((float)(ax * ax) + (float)(az * az))) > (float)(S.startAtR * startGrow)) continue; }
                else if (S.giants != null && S.giants.Count > 0) { var g0 = S.giants[0]; float gx = (float)(xm - (float)(g0.x * S.worldM)), gz = (float)(zm - (float)(g0.z * S.worldM)), gd = Sqrtf((float)((float)(gx * gx) + (float)(gz * gz))); if (gd < S.startGiantMinM || gd > S.startGiantMaxM) continue; }
                if (Water[i] > 0f || (pass == 0 ? dLake[i] > S.startPondM : dRiver[i] > S.startRiverBesideM) || dLake[i] < 25f || dJunc[i] > S.startJunctionM || dRiver[i] < S.startRiverM) continue;
                float lo = H[i], hi = H[i]; bool ok = true;
                for (int dz = -fr; dz <= fr && ok; dz += 2) for (int dx = -fr; dx <= fr; dx += 2)
                {
                    if (dx * dx + dz * dz > fr * fr) continue; int j = (z + dz) * N + x + dx; if (j < 0 || j >= n2) { ok = false; break; }
                    if (Water[j] > 0f) continue; float h = H[j]; if (h < lo) lo = h; if (h > hi) hi = h;
                }
                if (!ok || (float)(hi - lo) > S.startFlatM) continue;
                float score = (float)((float)((float)((float)(hi - lo) / S.startFlatM) + (float)(dJunc[i] / S.startJunctionM)) + (pass == 0 ? (float)((float)(0.5f * dLake[i]) / S.startPondM) : (float)((float)(0.5f * dRiver[i]) / S.startRiverBesideM)));
                if (score >= best) continue;
                if (S.startAboveWaterM > 0f && !AboveWater(x, z, Math.Min(dLake[i], dRiver[i]))) continue;
                best = score; bi = i;
            }
            }
            if (bi < 0) return false;
            StartX = X(bi); StartZ = Z(bi); HasStart = true; return true;
        }

        // HOME-A: the start's ground stands startAboveWaterM over its nearest water: the nearest cell that is a lake (its surface) or on a
        // line (the net's ground there); among cells equally near, the lowest
        bool AboveWater(int x, int z, float d)
        {
            int r = (int)(float)(d / Cell) + 2; int bd = int.MaxValue; float lo = float.MaxValue; float rma = S.riverMinArea;
            for (int dz = -r; dz <= r; dz++) for (int dx = -r; dx <= r; dx++)
            {
                int d2 = dx * dx + dz * dz; if (d2 > r * r || d2 > bd) continue; int xx = x + dx, zz = z + dz; if (xx < 0 || zz < 0 || xx >= N || zz >= N) continue; int j = zz * N + xx;
                float lv; if (Water[j] > 0f) lv = (float)(H[j] + Water[j]); else if (Area[j] >= rma) lv = (float)(H[j] - S.startLineDropM); else continue;
                if (d2 < bd) { bd = d2; lo = lv; } else if (lv < lo) lo = lv;
            }
            return lo == float.MaxValue || (float)(H[z * N + x] - lo) >= S.startAboveWaterM;
        }

        // lakes of at least startPondCells (4-connected pieces of water)
        bool[] BigLakes()
        {
            int n2 = N * N; var lab = new int[n2]; var keep = new bool[n2]; var q = new List<int>(); int id = 0;
            for (int s = 0; s < n2; s++)
            {
                if (Water[s] <= 0f || lab[s] != 0) continue; id++; q.Clear(); q.Add(s); lab[s] = id;
                for (int h = 0; h < q.Count; h++)
                {
                    int i = q[h], x = i % N, z = i / N;
                    for (int d = 0; d < 4; d++)
                    {
                        int nx = x + DX[d], nz = z + DZ[d]; if (nx < 0 || nz < 0 || nx >= N || nz >= N) continue; int j = nz * N + nx;
                        if (Water[j] > 0f && lab[j] == 0) { lab[j] = id; q.Add(j); }
                    }
                }
                if (q.Count >= S.startPondCells) foreach (var i in q) keep[i] = true;
            }
            return keep;
        }

        // distance (m) to the nearest marked cell, two-pass chamfer
        float[] Chamfer(Func<int, bool> mark, List<int> seeds = null)
        {
            int n2 = N * N; var d = new float[n2]; const float big = 1e9f;
            for (int i = 0; i < n2; i++) d[i] = mark(i) ? 0f : big;
            if (seeds != null) foreach (var s in seeds) d[s] = 0f;
            float a = Cell, b = (float)(Cell * 1.41421356f);
            for (int z = 0; z < N; z++) for (int x = 0; x < N; x++)
            {
                int i = z * N + x; float v = d[i];
                if (x > 0 && (float)(d[i - 1] + a) < v) v = (float)(d[i - 1] + a);
                if (z > 0) { if ((float)(d[i - N] + a) < v) v = (float)(d[i - N] + a); if (x > 0 && (float)(d[i - N - 1] + b) < v) v = (float)(d[i - N - 1] + b); if (x < N - 1 && (float)(d[i - N + 1] + b) < v) v = (float)(d[i - N + 1] + b); }
                d[i] = v;
            }
            for (int z = N - 1; z >= 0; z--) for (int x = N - 1; x >= 0; x--)
            {
                int i = z * N + x; float v = d[i];
                if (x < N - 1 && (float)(d[i + 1] + a) < v) v = (float)(d[i + 1] + a);
                if (z < N - 1) { if ((float)(d[i + N] + a) < v) v = (float)(d[i + N] + a); if (x < N - 1 && (float)(d[i + N + 1] + b) < v) v = (float)(d[i + N + 1] + b); if (x > 0 && (float)(d[i + N - 1] + b) < v) v = (float)(d[i + N - 1] + b); }
                d[i] = v;
            }
            return d;
        }

        // ---- sampling: smooth (Catmull-Rom) height at a world point, m ----
        public float HeightAt(float x, float z) => Sample(H, x, z);
        public float WaterAt(float x, float z) => Sample(Water, x, z);
        float Sample(float[] f, float x, float z)
        {
            float gx = x / Cell - 0.5f, gz = z / Cell - 0.5f; int ix = Noise.FloorToInt(gx), iz = Noise.FloorToInt(gz); float tx = gx - ix, tz = gz - iz;
            float r0 = Row(f, ix, iz - 1, tx), r1 = Row(f, ix, iz, tx), r2 = Row(f, ix, iz + 1, tx), r3 = Row(f, ix, iz + 2, tx);
            return Cr(r0, r1, r2, r3, tz);
        }
        float Row(float[] f, int ix, int iz, float t) => Cr(At(f, ix - 1, iz), At(f, ix, iz), At(f, ix + 1, iz), At(f, ix + 2, iz), t);
        // past the net's edge: mirrored back in (clamping drew the edge row out as stripes on the F3 map)
        float At(float[] f, int x, int z) { x = Mirror(x); z = Mirror(z); return f[z * N + x]; }
        int Mirror(int v) { if (v < 0) v = -v - 1; if (v >= N) v = 2 * N - 1 - v; return v < 0 ? 0 : v >= N ? N - 1 : v; }
        static float Cr(float a, float b, float c, float d, float t) => b + 0.5f * t * (c - a + t * (2f * a - 5f * b + 4f * c - d + t * (3f * (b - c) + d - a)));

        // every cell's flow reaches the outlet (the filled land drains; lakes are filled cells)
        public bool AllDrain(out int bad)
        {
            int n2 = N * N; var ok = new byte[n2]; bad = 0; ok[Outlet] = 1;
            for (int k = 0; k < n2; k++)
            {
                int i = order[k]; if (i == Outlet) continue; int r = Recv[i];
                if (r < 0 || r == i || hf[r] >= hf[i] || ok[r] == 0) { bad++; continue; }
                ok[i] = 1;
            }
            return bad == 0;
        }
        public ulong Fingerprint()
        {
            ulong h = 1469598103934665603UL;
            for (int i = 0; i < H.Length; i++) { h ^= (ulong)BitConverter.ToInt32(BitConverter.GetBytes(H[i]), 0); h *= 1099511628211UL; }
            return h;
        }

        // min-heap on (height, index): ties by index, so the order is the same everywhere
        sealed class Heap
        {
            readonly float[] k; readonly int[] v; public int Count;
            public Heap(int cap) { k = new float[cap]; v = new int[cap]; }
            bool Less(int a, int b) => k[a] < k[b] || (k[a] == k[b] && v[a] < v[b]);
            void Swap(int a, int b) { float tk = k[a]; k[a] = k[b]; k[b] = tk; int tv = v[a]; v[a] = v[b]; v[b] = tv; }
            public void Push(float key, int val)
            {
                int i = Count++; k[i] = key; v[i] = val;
                while (i > 0) { int p = (i - 1) >> 1; if (!Less(i, p)) break; Swap(i, p); i = p; }
            }
            public int Pop()
            {
                int top = v[0]; Count--; if (Count > 0) { k[0] = k[Count]; v[0] = v[Count]; int i = 0;
                    while (true) { int l = 2 * i + 1, r = l + 1, m = i; if (l < Count && Less(l, m)) m = l; if (r < Count && Less(r, m)) m = r; if (m == i) break; Swap(i, m); i = m; } }
                return top;
            }
        }
    }
}
