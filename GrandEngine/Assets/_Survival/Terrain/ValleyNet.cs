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
        public int cells = 512; public int pad = 0; public bool mend = false;               // grid cells per side (about 9.8 m)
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
        // MAP8 (Level Designer): the round world. The land is a rough circle; past it flat, low, deep snow. Every river leaves where it meets the edge
        public float roundR = 0f;             // base radius of the land, m (0 = the square world, as before)
        public float roundFadeM = 800f;       // the land sinks to the flat over this, m
        public float roundWobbleM = 300f;     // the edge wanders in and out by up to this, m
        public float roundWobbleSizeM = 1500f; // the size of its bays, m
        public float roundGiantClearM = 500f; // a giant near the edge pushes it out: this much land past the giant's foot, m
        public bool trunk = true;             // one broad winding valley crosses the land from gap to gap; the side valleys join it (false = short rivers all round)
        public float trunkLow = 0.12f;        // the uplift along it, share of the land's
        public float trunkHalfM = 120f;       // its low belt's half width, m
        public float trunkWideM = 900f;       // ...rising to the full uplift this far from its middle, m
        public float trunkBendM = 750f;       // it wanders by up to about this, m
        public float roundRim = 0.35f;        // hills near the edge: extra uplift (x uplift), coming and going round the circle
        public float roundRise = 0.02f;       // the whole land climbs inland by this much per m, so the trunk valley runs out to the edge instead of lying dead flat
        public float roundRiseMaxM = 70f;     // ...up to this, m
        public float roundTilt = 0.004f;      // starting tilt toward the trunk valley
        public float startInlandM = 2000f;    // the start at least this far from the flat snow, m (gives way 250 m at a time if no spot is found)
        // LD-GIANT-2: the first giant's form. 0 = the old bell
        public int form = 0;
        public float formClearM = 350f;      // land left past the massif's foot, m
        public float formCrownSlope = 1.7f;  // the steepest hillside allowed on the crown (tan; 1.7 = 60 deg)
        public float formCutM = 45f;         // rivers may cut this far below the form on its slopes, m (3 on the flats)
        public float formScale = 1f;         // the massif's size on the ground (1 = as counted in LD-GIANT-2; only the back and the far wings grow; heights, slopes, front and crown stay)
        public int crownForm = 0;            // 0 = the wedge of LD-GIANT-2, 1 = a pyramid: the ridge stays low until close to the top
        public int formOpen = 0;             // 1 = LD-GIANT-3: the massif turned round, its high bowl opens toward the start; 2 = LD-GIANT-4: the same way round, one body: the ridges climb to the crown, a second summit, a wide high base
        public bool formSaddle = false;      // LD-GIANT-5: beside the crown the crest never falls under a drawn line, on both sides, on every seed
        public float saddleLower = 0f;       // the same line drawn this much lower on the shoulders, m (0 = no lower than half the crown's height)
        public bool startRefuse = false;     // LD-GIANT-5: a start that does not see startSeesPocket is never taken: first rougher ground, then the next land
        public float startFrontTan = 0f;     // the start lies in front of the massif: at most this much aside for each metre in front (0 = no rule)
        public float startSeesPocket = 0f;   // the start must see this share of the high pocket's floor (0 = no rule); given up last, only if no spot has it
        public float startLevelM = 0f;       // no flat spot: take ground that varies up to this much and level the circle, m (0 = no)
        public bool startCount = false;      // print how many spots each start rule leaves
        public float startWetShare = 1f;     // LAND-12K-1: at most this share of the start's circle is lake (1 = no rule: the circle's level ground is judged without its lakes)
        public float startBankM = 0f;        // LAND-12K-1: no river or creek near may cut the start's circle down by more than this with its bank, m (0 = no rule)
        public float startBankRise = 0.06f, startBankPower = 1.3f, startBankReachM = 150f; // ...the bank as the valley map carves it (bankRise, bankPower, carveWithin)
        public float startSeesM = 170f;       // the start must see this much of the crown over the land between, m (0 = no rule)
        public float startAtR = 400f;         // the search circle around it, m
    }

    public sealed partial class ValleyNet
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
        public double BuildMs, ErodeMs; // BuildMs: making it, or reading it from the disk (NetKeep)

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
            S = s ?? new ValleyNetSettings(); pad = S.pad; N = S.cells + 2 * pad; Cell = (float)(S.worldM / S.cells); Seed = seed;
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

        // LAND-12K-1: work that is each cell's own, shared out over the cores. No sum runs across cells here, so the land is the same on any number of cores
        void Cells(Action<int> one)
        {
            int n = N;
            System.Threading.Tasks.Parallel.For(0, n, z => { for (int i = z * n, e = i + n; i < e; i++) one(i); });
        }

        // ---- helpers ----
        float Rnd(int seed, int salt) => Noise.Hash01(seed, salt, 7, 3);
        int pad; // EDGE-1: rows of cells added outside the 12 km square on each side. World places stay as they were
        public int Pad => pad; int Ci(float w) => (int)Math.Floor((float)(w / Cell)) + pad;
        public float X(int i) => (float)((float)(i % N - pad + 0.5f) * Cell);
        public float Z(int i) => (float)((float)(i / N - pad + 0.5f) * Cell);

        // MAP8: metres of land left before the flat snow at a place (0 or less = outside)
        bool[] sea, off; public float[] Inland8 => inland; float[] inland, gateX, gateZ, pathD, pathU;
        bool Out(int i) => i == Outlet || (sea != null && sea[i]) || (off != null && off[i]);
        float Inland(float x, float z)
        {
            float c = (float)(S.worldM * 0.5f), dx = (float)(x - c), dz = (float)(z - c), d = Sqrtf((float)((float)(dx * dx) + (float)(dz * dz)));
            float w = Clamp((float)(2.2f * Fbm(bSeed + 71, x, z, (float)(1f / S.roundWobbleSizeM), 3)), -1f, 1f);
            float v = (float)((float)((float)(S.roundR + S.roundFadeM) + (float)(w * S.roundWobbleM)) - d);
            foreach (var g in S.giants)
            {
                float ex = (float)(x - (float)(g.x * S.worldM)), ez = (float)(z - (float)(g.z * S.worldM));
                float e = (float)((float)((float)(g.radiusM + S.roundGiantClearM) + (float)(w * S.roundWobbleM)) - Sqrtf((float)((float)(ex * ex) + (float)(ez * ez)))); if (S.form > 0) { Local(x, z, out float fu, out float fw); float hu = S.form == 1 ? (float)(1050f * S.formScale) : 0f, hr = S.form == 1 ? (float)(1750f * S.formScale) : S.form == 2 ? 1950f : S.form == 3 ? 1500f : 2150f, qu = Math.Max(0f, (float)(Math.Abs(fu) - hu)); e = (float)((float)((float)(hr + S.formClearM) + (float)((float)(w * S.roundWobbleM) * 0.5f)) - Sqrtf((float)((float)(qu * qu) + (float)(fw * fw)))); }
                if (e > v) v = e;
            }
            float b = (float)(Math.Min(Math.Min(x, (float)(S.worldM - x)), Math.Min(z, (float)(S.worldM - z))) - (float)((2 - pad) * Cell)); // always some flat before the grid ends
            return v < b ? v : b;
        }

        public float OutletMoved, HomeFilled, LakeRaised; public int HomeFilledCells, Leaks; public string HomeCheck = "";
        // the jitter goes by a cell's number: inside the 12 km square the number it had without the added rows, outside it a number of its own
        int JitId(int i) { if (pad == 0) return i; int x = i % N - pad, z = i / N - pad, m = N - 2 * pad; return x >= 0 && z >= 0 && x < m && z < m ? z * m + x : m * m + i; }

        void Build(int seed)
        {
            bSeed = seed;
            int n2 = N * N; H = new float[n2]; hf = new float[n2]; Water = new float[n2]; Area = new float[n2]; Recv = new int[n2]; order = new int[n2]; upl = new float[n2];
            Junctions.Clear(); Rivers.Clear(); HasStart = false;
            // the outlet: a cell on the edge, the side and place from the seed (not near a corner)
            int side = (int)(float)(Rnd(seed, 1) * 4f) & 3; int along = (int)(float)(N * (float)(0.25f + (float)(0.5f * Rnd(seed, 2))));
            int ox = side == 0 ? 0 : side == 1 ? N - 1 : along, oz = side == 2 ? 0 : side == 3 ? N - 1 : along;
            if (side < 2) oz = along;
            sea = null; inland = null;
            float W0 = S.worldM;
            if (S.roundR > 0f)
            {
                sea = new bool[n2]; inland = new float[n2];
                Cells(i => { inland[i] = Inland(X(i), Z(i)); sea[i] = inland[i] <= 0f; });
            }
            pathD = null;
            if (S.roundR > 0f && S.trunk)
            {
                // the trunk valley: from one gap past the middle to the other, on the far side of the giant, bent by noise
                float c0 = (float)(W0 * 0.5f), gr = (float)(S.roundR + S.roundFadeM); bool any = S.giants.Count > 0;
                double ga = any ? Math.Atan2(S.giants[0].z - 0.5, S.giants[0].x - 0.5) : Rnd(seed, 21) * Math.PI * 2;
                double a1 = ga + (0.42 + 0.22 * Rnd(seed, 22)) * Math.PI, a2 = ga - (0.42 + 0.22 * Rnd(seed, 23)) * Math.PI; float off0 = (float)(any ? (float)(500f + (float)(500f * Rnd(seed, 24))) : (float)(900f * Rnd(seed, 24)));
                gateX = new float[2]; gateZ = new float[2]; const int M = 160; var px = new float[M + 1]; var pz = new float[M + 1];
                float ax0 = (float)(gr * Math.Cos(a1)), az0 = (float)(gr * Math.Sin(a1)), bx0 = (float)(gr * Math.Cos(a2)), bz0 = (float)(gr * Math.Sin(a2));
                float mx = (float)(-off0 * Math.Cos(ga)), mz = (float)(-off0 * Math.Sin(ga)), kx = (float)((float)(2f * mx) - (float)(0.5f * ((float)(ax0 + bx0)))), kz = (float)((float)(2f * mz) - (float)(0.5f * ((float)(az0 + bz0))));
                for (int q = 0; q <= M; q++)
                {
                    float u = (float)((float)q / M), v = (float)(1f - u), x = (float)((float)((float)((float)(v * v) * ax0) + (float)((float)((float)(2f * v) * u) * kx)) + (float)((float)(u * u) * bx0)), z = (float)((float)((float)((float)(v * v) * az0) + (float)((float)((float)(2f * v) * u) * kz)) + (float)((float)(u * u) * bz0));
                    float bend = (float)((float)(2.5f * S.trunkBendM) * (float)Math.Sqrt(Math.Max(0f, (float)((float)(4f * u) * v))));
                    px[q] = (float)((float)(c0 + x) + (float)(bend * Fbm(seed + 61, (float)(u * 7000f), 11f, 1f / 1500f, 3))); pz[q] = (float)((float)(c0 + z) + (float)(bend * Fbm(seed + 62, (float)(u * 7000f), 37f, 1f / 1500f, 3)));
                }
                gateX[0] = px[0]; gateZ[0] = pz[0]; gateX[1] = px[M]; gateZ[1] = pz[M]; pathD = new float[n2]; pathU = new float[n2];
                Cells(i =>
                {
                    float x = X(i), z = Z(i), b = float.MaxValue; int bq = 0;
                    for (int q = 0; q <= M; q++) { float dx = (float)(x - px[q]), dz = (float)(z - pz[q]), d2 = (float)((float)(dx * dx) + (float)(dz * dz)); if (d2 < b) { b = d2; bq = q; } }
                    pathD[i] = Sqrtf(b); pathU[i] = (float)((float)Math.Min(bq, M - bq) / M); // how far along from the nearer gap, share
                });
            }
            else gateX = null;
            // while the rivers cut, only the gaps are open; the rest of the outside is left out (off). The land sinks to the flat afterwards
            bool[] seaAll = sea; off = null;
            if (gateX != null)
            {
                off = new bool[n2]; sea = new bool[n2];
                ox = Math.Max(0, Math.Min(N - 1, Ci(gateX[0]))); oz = Math.Max(0, Math.Min(N - 1, Ci(gateZ[0]))); // the outlet = the first gap
                if (S.mend && !seaAll[oz * N + ox])
                {   // MEND-1: the land may run out past the gap. An outlet inside the land is a hole, so the outlet is the flat snow nearest to the gap
                    float bd = float.MaxValue; int bo = -1;
                    for (int i = 0; i < n2; i++) if (seaAll[i]) { float ax = (float)(X(i) - gateX[0]), az = (float)(Z(i) - gateZ[0]), d2 = (float)((float)(ax * ax) + (float)(az * az)); if (d2 < bd) { bd = d2; bo = i; } }
                    OutletMoved = Sqrtf(bd); ox = bo % N; oz = bo / N;
                }
                for (int i = 0; i < n2; i++)
                {
                    if (!seaAll[i]) continue; bool near = false;
                    for (int q = 0; q < gateX.Length; q++) { float ax = (float)(X(i) - gateX[q]), az = (float)(Z(i) - gateZ[q]); if ((float)((float)(ax * ax) + (float)(az * az)) < 250000f) near = true; }
                    if (near) sea[i] = true; else off[i] = true;
                }
            }
            Outlet = oz * N + ox; kf = new float[n2]; jit = new float[n2 * 8]; float rj = S.routeJitter;
            Cells(i => { for (int d = 0; d < 8; d++) jit[i * 8 + d] = (float)(1f + (float)(rj * (float)((float)(2f * Noise.Hash01(seed, JitId(i), d, 77)) - 1f))); });
            float oxm = X(Outlet), ozm = Z(Outlet), W = S.worldM;
            float un = (float)(1f / S.upliftNoiseM), rk = (float)(1f / S.rockSizeM), st0 = (float)(1f / 120f);
            Cells(i =>
            {
                float x = X(i), z = Z(i);
                float edge = Math.Min(Math.Min(x, (float)(W - x)), Math.Min(z, (float)(W - z)));
                float rim = (float)(1f - Smooth(0f, S.rimM, edge));
                float dox = (float)(x - oxm), doz = (float)(z - ozm), dOut = Sqrtf((float)((float)(dox * dox) + (float)(doz * doz)));
                rim = (float)(rim * Smooth(300f, 900f, dOut)); // the outlet's gap in the rim
                if (sea != null) { rim = 0f; dOut = inland[i] > 0f ? inland[i] : 0f; }
                if (sea != null && pathD != null)
                {
                    float come = Smooth(-0.1f, 0.25f, Fbm(seed + 63, x, z, (float)(1f / 1700f), 2));
                    rim = (float)((float)((float)(1f - Smooth(S.roundFadeM, (float)(S.roundFadeM + S.rimM), inland[i])) * come) * (float)(S.roundRim / S.rimUplift));
                    dOut = (float)((float)(pathD[i] * (float)(S.roundTilt / S.startTilt)) + (float)(pathU[i] * 2000f));
                }
                upl[i] = (float)(S.uplift * (float)((float)(1f + (float)((float)(S.upliftNoise * Fbm(seed + 11, x, z, un, 3)) * 2.5f)) + (float)(S.rimUplift * rim)));
                if (upl[i] < (float)(0.1f * S.uplift)) upl[i] = (float)(0.1f * S.uplift);
                if (sea != null) upl[i] = (float)(upl[i] * (float)((pathD != null ? 1f : Smooth(0f, S.roundFadeM, inland[i])) * (pathD == null ? 1f : (float)(S.trunkLow + (float)((float)(1f - S.trunkLow) * Smooth(S.trunkHalfM, S.trunkWideM, (float)(pathD[i] * (float)(1f + (float)(1.2f * Fbm(seed + 64, x, z, (float)(1f / 900f), 3))))))))));
                kf[i] = Clamp((float)(1f + (float)((float)(S.rockVar * 2.5f) * Fbm(seed + 41, x, z, rk, 3))), 0.3f, 2f); // rock: soft cuts fast, hard holds (bends, bars)
                H[i] = (float)((float)(S.startTilt * dOut) + (float)(S.startNoiseM * (float)(Fbm(seed + 13, x, z, st0, 4) + 1f)));
                if (sea != null && sea[i]) H[i] = 0f;
            });
            var pr = Probe; if (pr != null) { pr("upl", upl); pr("kf", kf); pr("H0", H); pr("jit", jit); }
            if (S.form > 0 && S.giants.Count > 0) FormUplift(); else GiantUplift();
            H[Outlet] = 0f;
            var ew = System.Diagnostics.Stopwatch.StartNew();
            float K = (float)(S.uplift / (float)(S.slopeAt1km2 * 1000f)), stt = S.stepTime;
            int st0c = 0;
#if UNITY_5_3_OR_NEWER
            if (NetJobs.Can && pr == null && S.steps > 0) { NetJobs.Cut(N, Cell, Outlet, S.steps, stt, K, S.maxSlope, H, hf, Area, Recv, order, jit, sea, off, kf, upl, capOf, gTop); st0c = S.steps; }
#endif
            for (int st = st0c; st < S.steps; st++)
            {
                Route();
                // stream power, implicit, in flow order (receivers first): h = (h + U dt + F h_r) / (1 + F), F = K dt sqrt(A) / L
                for (int k = 0; k < n2; k++)
                {
                    int i = order[k]; if (Out(i)) { H[i] = 0f; continue; }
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
            if (off != null)
            {
                off = null; sea = seaAll;
                for (int i = 0; i < n2; i++) H[i] = sea[i] ? 0f : (float)((float)(H[i] * Smooth(0f, S.roundFadeM, inland[i])) + (float)(S.roundRiseMaxM * (float)(1f - (float)Math.Exp((float)(-(float)(S.roundRise * inland[i]) / S.roundRiseMaxM)))));
                Route();
            }
            Graph(); Smooth(Rivers);
            if (S.glacier) Glacier(seed);
            if (pr != null) pr("glacier", H);
            Soften(S.softenPasses);
            // MOUNTAIN-1b: the giant's top keeps its bell (the set height is the real top); gullies stay on the lower slopes
            if (gPeak != null) for (int i = 0; i < n2; i++) if (H[i] < gPeak[i]) H[i] = gPeak[i];
            if (S.form > 0) { FormKeep(); Soften(1); } else Shelves();
            // MOUNTAIN-1b: shelves cut after erosion leave closed hollows where they cross gullies: fill them to their spill height (no lakes on giants)
            if (gH != null)
            {
                Route();
                for (int i = 0; i < n2; i++)
                {
                    if (hf[i] <= H[i]) continue;
                    // inside a giant's reach (radius x 1.3, the warp moves the bell): no lake
                    if (S.form > 0) { if (gH[i] > 0f) H[i] = hf[i]; continue; }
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
#if UNITY_5_3_OR_NEWER
            if (NetJobs.Can && Probe == null) { NetJobs.Cut(N, Cell, Outlet, 0, 0f, 0f, 0f, H, hf, Area, Recv, order, jit, sea, off, null, null, null, null); return; }
#endif
            int n2 = N * N; var done = new bool[n2]; var heap = new Heap(n2);
            hf[Outlet] = H[Outlet]; heap.Push(hf[Outlet], Outlet); done[Outlet] = true; int k = 0;
            if (sea != null) for (int i = 0; i < n2; i++) if (sea[i] && !done[i]) { hf[i] = H[i]; heap.Push(hf[i], i); done[i] = true; }
            while (heap.Count > 0)
            {
                int i = heap.Pop(); order[k++] = i; int x = i % N, z = i / N; float hi = hf[i];
                for (int d = 0; d < 8; d++)
                {
                    int nx = x + DX[d], nz = z + DZ[d]; if (nx < 0 || nz < 0 || nx >= N || nz >= N) continue;
                    int j = nz * N + nx; if (done[j] || (off != null && off[j])) continue; done[j] = true;
                    float hj = H[j]; float lim = (float)(hi + 1e-3f); hf[j] = hj > lim ? hj : lim; heap.Push(hf[j], j);
                }
            }
            if (off != null) for (int i = 0; i < n2; i++) if (off[i]) { hf[i] = H[i]; order[k++] = i; }
            Cells(i =>
            {
                if (Out(i)) { Recv[i] = i; return; }
                int x = i % N, z = i / N, best = -1; float bs = 0f;
                for (int d = 0; d < 8; d++)
                {
                    int nx = x + DX[d], nz = z + DZ[d]; if (nx < 0 || nz < 0 || nx >= N || nz >= N) continue;
                    // each cell and direction a fixed random weight: the water does not follow the grid's 8 directions for long
                    int j = nz * N + nx; if (off != null && off[j]) continue; float s = (float)((float)((float)(hf[i] - hf[j]) / DL[d]) * jit[i * 8 + d]);
                    if (s > bs) { bs = s; best = j; }
                }
                Recv[i] = best;
            });
            float a0 = (float)(Cell * Cell);
            for (int i = 0; i < n2; i++) Area[i] = a0;
            for (int q = n2 - 1; q > 0; q--) { int i = order[q]; if (Recv[i] == i) continue; Area[Recv[i]] = (float)(Area[Recv[i]] + Area[i]); }
        }

        // ---- LD-GIANT-2. u = along the massif, w = toward the middle of the land (toward the start), m from the first giant's spot. Heights in m over the lowest gap (the start lies about 20 up)
        float[] fFlat, fOut;
        void Local(float x, float z, out float fu, out float fw)
        {
            var g = S.giants[0]; double a = Math.Atan2(g.z - 0.5, g.x - 0.5); float ca = (float)Math.Cos(a), sa = (float)Math.Sin(a), dx = (float)(x - (float)(g.x * S.worldM)), dz = (float)(z - (float)(g.z * S.worldM));
            fw = -((float)((float)(dx * ca) + (float)(dz * sa))); fu = (float)((float)(dx * sa) - (float)(dz * ca));
        }
        // a roof: a line of points with heights, falling away on both sides at the slope sl
        static float Roof(float u, float w, float sl, float[] p)
        {
            float best = -9999f;
            for (int k = 0; k + 5 < p.Length; k += 3)
            {
                float ax = p[k], az = p[k + 1], bx = (float)(p[k + 3] - ax), bz = (float)(p[k + 4] - az), q = (float)(((float)((float)(((float)(u - ax)) * bx) + (float)(((float)(w - az)) * bz))) / ((float)((float)(bx * bx) + (float)(bz * bz)))); q = q < 0f ? 0f : q > 1f ? 1f : q;
                float dx = (float)((float)(u - ax) - (float)(q * bx)), dz = (float)((float)(w - az) - (float)(q * bz)), v = (float)((float)(p[k + 2] + (float)(q * ((float)(p[k + 5] - p[k + 2])))) - (float)(sl * (float)Math.Sqrt((float)((float)(dx * dx) + (float)(dz * dz))))); if (v > best) best = v;
            }
            return best;
        }
        // a flat: a line of points with floor heights and half widths. Gives the floor height and how much it holds here (1 on the floor, 0 at its rim)
        static float Floor(float u, float w, float rim, float[] p, out float hold)
        {
            float best = 9e9f, h = 0f;
            for (int k = 0; k + 7 < p.Length; k += 4)
            {
                float ax = p[k], az = p[k + 1], bx = (float)(p[k + 4] - ax), bz = (float)(p[k + 5] - az), q = (float)(((float)((float)(((float)(u - ax)) * bx) + (float)(((float)(w - az)) * bz))) / ((float)((float)(bx * bx) + (float)(bz * bz)))); q = q < 0f ? 0f : q > 1f ? 1f : q;
                float dx = (float)((float)(u - ax) - (float)(q * bx)), dz = (float)((float)(w - az) - (float)(q * bz)), d = (float)((float)Math.Sqrt((float)((float)(dx * dx) + (float)(dz * dz))) - ((float)(p[k + 3] + (float)(q * ((float)(p[k + 7] - p[k + 3])))))); if (d < best) { best = d; h = (float)(p[k + 2] + (float)(q * ((float)(p[k + 6] - p[k + 2])))); }
            }
            hold = (float)(1f - Smooth(0f, rim, best)); return h;
        }
        static readonly float[] MainRidge = { -1800, 100, 400, -1350, 60, 520, -950, 60, 585, -560, 170, 606, -330, 200, 612, 0, 250, 748, 260, 190, 610, 440, 130, 555, 700, 110, 590, 960, 60, 662, 1300, 100, 585, 1650, 80, 500, 2000, 50, 400 };
        static readonly float[] RidgeLow = { -1800, 100, 400, -1350, 60, 520, -950, 60, 585, -560, 170, 575, -330, 200, 545, -130, 228, 590, 0, 250, 748, 120, 224, 590, 260, 190, 545, 440, 130, 540, 700, 110, 580, 960, 60, 662, 1300, 100, 585, 1650, 80, 500, 2000, 50, 400 };
        static readonly float[] Wall1 = { 960, 60, 662, 1180, -250, 590, 1150, -620, 540, 850, -930, 510, 450, -1000, 490 };
        static readonly float[] Wall2 = { -950, 60, 585, -1180, -280, 570, -1100, -680, 575, -700, -920, 560, -360, -850, 520 };
        static readonly float[] Spurs = { 0, 250, 748, -50, -130, 590, -60, -330, 500 };
        static readonly float[] Front1 = { 960, 60, 662, 890, 370, 470, 800, 600, 340 };
        static readonly float[] Front2 = { 0, 250, 748, -70, 480, 520, -130, 700, 360 };
        static readonly float[] Front3 = { -950, 60, 585, -1010, 390, 420, -960, 590, 330 };
        static readonly float[] Basin1 = { 800, -330, 440, 170, 480, -560, 430, 190, 160, -660, 420, 150, -40, -960, 385, 120 };
        static readonly float[] Basin2 = { -800, -230, 545, 130, -620, -480, 535, 160, -330, -470, 510, 90, -80, -760, 425, 70 };
        static readonly float[] Shoulder = { -600, 150, 606, 100, -430, 175, 612, 95 };
        static readonly float[] BackShelf = { 0, 110, 676, 78, 10, -10, 674, 92 };
        // the open massif (second shape: a long steep wall behind the pocket), in the same turned frame: the start lies toward -w
        static readonly float[] Bowl = { 760, -330, 430, 180, 470, -560, 405, 210, 150, -690, 360, 200, 20, -1050, 265, 180, 0, -1450, 150, 150 };
        static readonly float[] RidgeOpen = { -1800, 100, 480, -1350, 60, 660, -950, 60, 790, -700, 130, 830, -560, 170, 800, -330, 200, 830, -130, 228, 900, 0, 250, 970, 120, 224, 900, 260, 190, 830, 440, 130, 800, 700, 110, 880, 960, 60, 810, 1300, 100, 700, 1650, 80, 570, 2000, 50, 430 };
        static readonly float[] Arm1 = { 960, 60, 810, 1150, -250, 700, 1120, -600, 590, 960, -930, 430 };
        static readonly float[] Arm2 = { -950, 60, 790, -1170, -280, 690, -1120, -650, 580, -880, -950, 430 };
        // LD-GIANT-4: the ridge line climbs to the crown from both sides, with a second summit (560), a west top (-880), a col between (-590), notches, a hanging shelf in the wall under the col; two more basins behind it
        static readonly float[] Ridge4 = { -1800, 130, 500, -1400, 40, 660, -1150, 90, 740, -880, 40, 880, -740, 110, 835, -590, 150, 825, -440, 180, 870, -300, 205, 925, -130, 235, 1015, 0, 250, 1100, 130, 230, 1020, 290, 180, 945, 410, 150, 920, 560, 120, 965, 740, 70, 850, 930, 90, 765, 1130, 40, 800, 1350, 110, 690, 1650, 60, 575, 2000, 90, 440 };
        static readonly float[] Saddle5 = { -690, 135, 940, -600, 150, 1012, -520, 160, 1022, -400, 190, 1010, -270, 210, 1015, -130, 235, 1035, 0, 250, 1080, 130, 230, 1035, 270, 185, 998, 400, 152, 990, 560, 120, 1000, 660, 95, 935 };   // the lowest the crest may be, 500 m to each side of the crown and a little over
        static readonly float[] Arm41 = { 930, 90, 765, 1110, -250, 720, 1150, -430, 590, 1120, -640, 610, 960, -930, 430 };
        static readonly float[] Arm42 = { -880, 40, 880, -1110, -260, 700, -1160, -480, 640, -1100, -700, 520, -880, -950, 430 };
        static readonly float[] Spur4 = { 0, 250, 1100, -20, 120, 910, -45, -40, 690, -60, -230, 480 };
        static readonly float[] Back4 = { 0, 250, 1100, -40, 420, 860, 60, 640, 620, 30, 850, 470 };
        static readonly float[] Col4 = { -640, -10, 625, 60, -520, 10, 640, 55 };
        static readonly float[] Basin41 = { 420, 720, 520, 120, 950, 640, 480, 150 };
        static readonly float[] Basin42 = { -1050, 640, 500, 150, -480, 740, 540, 120 };
        static readonly float[] HighBowl = { -800, -200, 500, 130, -620, -420, 485, 160, -360, -520, 450, 100, -130, -760, 385, 80 };
        static readonly float[] SpurLow = { 0, 250, 970, -25, 120, 740, -50, -60, 520, -60, -200, 430 };
        static readonly float[] ShoulderLow = { -640, 150, 566, 100, -460, 180, 556, 95 };
        static readonly float[] ShoulderOpen = { -640, 150, 760, 90, -460, 180, 752, 85 };
        static readonly float[] TopShelf = { 0, 440, 730, 78, -10, 550, 724, 92 };
        static readonly float[] Front2Open = { 0, 250, 970, -70, 480, 700, -130, 700, 460 };
        static readonly float[] Low2 = { 130, -1620, 145, 92, 430, -1590, 148, 92 };
        static readonly float[] Low3 = { -480, -1440, 238, 96, -170, -1480, 236, 96 };
        static readonly float[] Step2 = { 480, 1190, 145, 92, 800, 1130, 148, 92 };
        static readonly float[] Step3 = { -760, 960, 238, 96, -420, 1010, 236, 96 };
        float Form(float x, float z, out float hold)
        {
            hold = 0f; Local(x, z, out float fu, out float fw); float f1 = 1f / 900f, f2 = 1f / 260f, big = (float)(2.2f * Fbm(bSeed + 91, x, z, f1, 3)), big2 = (float)(2.2f * Fbm(bSeed + 92, x, z, f1, 3)), sm1 = (float)(2.2f * Fbm(bSeed + 94, x, z, f2, 3)), sm2 = (float)(2.2f * Fbm(bSeed + 95, x, z, f2, 3)), roll = (float)(2.2f * Fbm(bSeed + 96, x, z, 1f / 420f, 3));
            // only the back and the far wings are stretched: the front, the crown and the way from the start stay as at 8 km
            float ks = S.formScale, au = Math.Abs(fu), u = ks == 1f || au < 600f ? fu : (float)(Math.Sign(fu) * ((float)(600f + (float)(((float)(au - 600f)) / ks)))), w = ks == 1f || fw > 0f ? fw : (float)(fw / ks), ru = fu, rw = fw;
            ks = ks == 1f ? 1f : (float)(1f + (float)(((float)(ks - 1f)) * Math.Max(Smooth(0f, 500f, -fw), Smooth(600f, 1100f, au))));
            bool op = S.formOpen >= 1, m4 = S.formOpen == 2;
            if (op)
            {   // turned round; the crown's side of the massif is now the back, and only that and the wings are stretched
                float kb = (float)(1f + (float)(2f * ((float)(S.formScale - 1f)))); rw = -fw; w = kb == 1f || rw < 500f ? rw : (float)(500f + (float)(((float)(rw - 500f)) / kb));
                ks = S.formScale == 1f ? 1f : (float)(1f + Math.Max((float)(((float)(kb - 1f)) * Smooth(500f, 1000f, rw)), (float)(((float)(S.formScale - 1f)) * Smooth(600f, 1100f, au))));
            }
            if (S.form == 1)
            {
                float ew = w > 0f ? (float)(w / (m4 ? 1400f : 1050f)) : (float)(w / (op ? 1450f : 1700f)), eu = (float)(u / (m4 ? 2600f : 2350f)), e = (float)((float)((float)Math.Sqrt((float)((float)(eu * eu) + (float)(ew * ew))) * ((float)(1f + (float)(0.16f * big)))) + (float)(0.03f * sm1));
                float foot = (float)(1f - Smooth(m4 ? 0.98f : 0.86f, (float)((m4 ? 1.24f : 1.26f) + (float)(0.12f * big2)), e)); if (foot <= 0f) return 0f;
                float mouth = op ? (float)(Smooth(500f, 950f, -w) * ((float)(1f - Smooth(450f, 1000f, au)))) : 0f;   // in front of the pocket the foothills stay low, so the pocket's floor and the wall show over them
                float v = (float)((float)(foot * ((float)(1f - (float)(0.6f * mouth)))) * ((float)((float)((float)((float)((float)(338f + (m4 ? (float)(80f * Smooth(-500f, 0f, w)) : 0f)) - (op ? (float)((float)(150f * Smooth(450f, 1150f, -w)) * (m4 ? (float)(1f - (float)(0.85f * Smooth(900f, 1350f, au))) : 1f)) : (float)(60f * Smooth(250f, 800f, w)))) + (float)(45f * ((float)(1f - Smooth(0.25f, 0.9f, e))))) + (float)(26f * roll)) + (float)(70f * Smooth(0.72f, 0.95f, (float)(1f - (float)(Math.Abs(Fbm(bSeed + 97, x, z, 1f / 1100f, 3)) * 2.4f)))))));
                float uu = (float)((float)(u + (float)(70f * big)) + (float)(55f * sm1)), ww = (float)((float)(w + (float)(70f * big2)) + (float)(55f * sm2)), top = 0f, fl = (float)(1f - (float)(3f * Math.Abs(Fbm(bSeed + 98, x, z, 1f / 210f, 2))));
                // the crest line goes up and down along the ridge, by the seed; quiet at the crown
                float crest = m4 ? (float)((float)(((float)((float)(95f * 2.2f * Fbm(bSeed + 99, u, 0f, 1f / 420f, 2)) - (float)(70f * Smooth(0.72f, 0.95f, (float)(1f - (float)(2.4f * Math.Abs(Fbm(bSeed + 100, u, 0f, 1f / 380f, 1)))))))) * Smooth(150f, 600f, Math.Abs(ru))) + (float)((float)(38f * 2.2f * Fbm(bSeed + 101, u, (float)(w * 0.5f), 1f / 120f, 2)) * Smooth(100f, 300f, Math.Abs(ru)))) : 0f;
                top = Math.Max(Roof(uu, ww, (float)(ks * ((float)((op ? 1.4f : 1.15f) + (float)(0.2f * sm1)))), m4 ? Ridge4 : op ? RidgeOpen : S.crownForm == 1 ? RidgeLow : MainRidge), Math.Max(Roof(uu, ww, (float)(ks * ((float)((op ? 1.2f : 0.95f) + (float)(0.2f * sm2)))), m4 ? Arm41 : op ? Arm1 : Wall1), Roof(uu, ww, (float)(ks * ((float)((op ? 1.2f : 0.95f) + (float)(0.2f * sm1)))), m4 ? Arm42 : op ? Arm2 : Wall2)));
                top = Math.Max(Math.Max(top, Roof((float)((float)(ru + (float)(70f * big)) + (float)(55f * sm1)), (float)((float)(rw + (float)(70f * big2)) + (float)(55f * sm2)), op ? 1.4f : 1.1f, m4 ? Spur4 : op ? SpurLow : Spurs)), Math.Max(Roof(uu, ww, (float)(ks * (0.9f)), Front1), Math.Max(Roof(uu, ww, (float)(ks * (0.95f)), m4 ? Back4 : op ? Front2Open : Front2), Roof(uu, ww, (float)(ks * (0.85f)), Front3))));
                // the crown: a four sided pyramid on the ridge, steeper than the ridge
                float cu = (float)(ru + (float)(14f * sm1)), cw = (float)((float)(rw - 250f) + (float)(14f * sm2)), c1 = Math.Abs((float)((float)(0.82f * cu) + (float)(0.57f * cw))), c2 = Math.Abs((float)((float)(-0.57f * cu) + (float)(0.82f * cw))); c1 = Math.Max(c1, c2); top = Math.Max(top, op ? (float)((float)(1100f - (float)(1.4f * Math.Min(c1, 120f))) - (float)(1.12f * Math.Max(0f, (float)(c1 - 120f)))) : (float)(748f - (float)(1.35f * c1)));
                // the faces are fluted, the crest is jagged
                top = (float)(top + ((float)(crest * Smooth(520f, 700f, top))));
                top = (float)(top + ((float)((float)(((float)((float)((float)(16f * fl) + (float)(14f * sm2)) + (op ? (float)((float)(26f * sm1) + (float)(30f * big)) : 0f))) * Smooth(0f, 60f, (float)(top - v))) * ((float)(1f - Smooth(m4 ? 990f : op ? 930f : 670f, m4 ? 1060f : op ? 990f : 720f, top))))));
                if (m4 && S.formSaddle) top = Math.Max(top, (float)((float)(Roof(uu, ww, (float)(ks * ((float)(1.4f + (float)(0.2f * sm1)))), Saddle5) - (float)(S.saddleLower * Smooth(60f, 260f, Math.Abs(ru)))) + (float)((float)(40f * Math.Max(0f, (float)(2.2f * Fbm(bSeed + 102, u, 0f, 1f / 170f, 2)))) * Smooth(100f, 250f, Math.Abs(ru)))));
                float under = (float)(v - top); v = (float)(0.5f * ((float)((float)(v + top) + (float)Math.Sqrt((float)((float)(under * under) + 900f))))); if (foot < 1f) v = Math.Min(v, (float)(foot * 480f));
                float h, k;
                h = Floor(uu, ww, op ? 150f : 70f, op ? Bowl : Basin1, out k); if (k > 0f) { v = (float)(v + (float)(k * ((float)((float)(h + (float)(4f * roll)) - v)))); hold = Math.Max(hold, k); }
                h = Floor(uu, ww, 70f, op ? HighBowl : Basin2, out k); if (k > 0f) { v = (float)(v + (float)(k * ((float)((float)(h + (float)(4f * roll)) - v)))); hold = Math.Max(hold, k); }
                if (m4) { h = Floor(uu, ww, 80f, Basin41, out k); if (k > 0f) { v = (float)(v + (float)(k * ((float)((float)(h + (float)(4f * roll)) - v)))); hold = Math.Max(hold, k); } h = Floor(uu, ww, 80f, Basin42, out k); if (k > 0f) { v = (float)(v + (float)(k * ((float)((float)(h + (float)(4f * roll)) - v)))); hold = Math.Max(hold, k); } }
                h = Floor(u, w, 45f, m4 ? Col4 : op ? ShoulderOpen : S.crownForm == 1 ? ShoulderLow : Shoulder, out k); if (k > 0f) { v = (float)(v + (float)(k * ((float)(h - v)))); hold = Math.Max(hold, k); }
                h = Floor((float)(0.5f * ((float)(ru + ((float)((float)(ru + (float)(70f * big)) + (float)(55f * sm1)))))), (float)(0.5f * ((float)(rw + ((float)((float)(rw + (float)(70f * big2)) + (float)(55f * sm2)))))), 45f, op ? TopShelf : BackShelf, out k); if (k > 0f && (op ? rw > 310f : rw < 190f)) { v = (float)(v + (float)(k * ((float)(h - v)))); hold = Math.Max(hold, k); }
                h = Floor(u, w, op ? 190f : 60f, op ? Low2 : Step2, out k); if (k > 0f) { v = (float)(v + (float)(k * ((float)(h - v)))); hold = Math.Max(hold, k); }
                h = Floor(u, w, op ? 190f : 60f, op ? Low3 : Step3, out k); if (k > 0f) { v = (float)(v + (float)(k * ((float)(h - v)))); hold = Math.Max(hold, k); }
                // the cliff band round the crown: 24 m of height from 622 up is stretched to 48 m, everything above moves up by 24 m. So the crown is drawn 24 m too low
                float cr = (float)Math.Sqrt((float)((float)(ru * ru) + (float)(((float)(rw - 200f)) * ((float)(rw - 200f))))), on = (float)(1f - Smooth(430f, 520f, cr));
                float cb = m4 ? 985f : op ? 850f : 622f; if (on > 0f && v > cb) { v = (float)(v + ((float)((float)(on * 24f) * Math.Min(1f, (float)(((float)(v - cb)) / 24f))))); hold = Math.Max(hold, (float)(0.9f * on)); }
                hold = Math.Max(hold, foot > 0.98f && under > 25f ? 0.35f : 0f); return v;
            }
            if (S.form == 2)
            {
                float e = (float)((float)((float)Math.Sqrt((float)((float)(u * u) + (float)(w * w))) * ((float)(1f + (float)(0.18f * big)))) / 2000f); if (e >= 1f) return 0f;
                float v = (float)((float)((float)((float)(340f * ((float)(1f - Smooth(0.72f, 1f, e)))) + (float)(130f * ((float)(1f - Smooth(0.36f, 0.48f, e))))) + (float)(130f * ((float)(1f - Smooth(0.19f, 0.27f, e))))) + (float)(172f * Math.Max(0f, (float)(1f - (float)(e / 0.125f)))));
                hold = e < 0.72f && (e > 0.48f || (e < 0.36f && e > 0.27f) || (e < 0.19f && e > 0.125f)) ? 0.7f : 0f; return (float)(v + (hold > 0f ? (float)(8f * roll) : 0f));
            }
            if (S.form == 3)
            {
                float side = Smooth(-1500f, -500f, (float)(-w + (float)(260f * big))), v = (float)((float)(300f * side) + (float)((float)(18f * roll) * side)); float d = (float)((float)((float)Math.Sqrt((float)((float)(u * u) + (float)(w * w))) * ((float)(1f + (float)(0.2f * big)))) / 1000f), b = d < 1f ? (float)((float)(((float)(1f - d)) * ((float)(1f - d))) * ((float)(1f + (float)(2f * d)))) : 0f; hold = side > 0.98f && b < 0.02f ? 0.7f : 0f; return (float)(v + (float)((772f - 300f) * b));
            }
            {
                float e = (float)((float)((float)Math.Sqrt((float)((float)(u * u) + (float)(w * w))) * ((float)(1f + (float)(0.18f * big)))) / 2200f); if (e >= 1f) return 0f; float dome = (float)(1f - Smooth(0f, 1f, e));
                if (S.form == 4) return (float)(772f * dome);
                float v = (float)(590f * dome), c = (float)(772f - (float)(1.35f * Math.Max(Math.Abs((float)((float)(0.82f * ((float)(u + (float)(14f * sm1)))) + (float)(0.57f * w))), Math.Abs((float)((float)(-0.57f * ((float)(u + (float)(14f * sm1)))) + (float)(0.82f * w)))))); return c > v ? c : v;
            }
        }
        void FormUplift()
        {
            int n2 = N * N; var g = new float[n2]; var cap = new float[n2]; var top = new float[n2]; fFlat = new float[n2]; fOut = new float[n2]; float sm = (float)(S.maxSlope * Cell), gm = (float)(S.giantMaxSlope * Cell), cm = (float)(S.formCrownSlope * Cell), per = (float)(S.giantKeep / ((float)(S.steps * S.stepTime)));
            Cells(i =>
            {
                float v = Form(X(i), Z(i), out float hold); if (sea != null && sea[i]) v = 0f; g[i] = v; fFlat[i] = hold; cap[i] = sm; top[i] = float.MaxValue; if (v <= 0f) return;
                float on = Math.Max(Smooth(150f, 330f, v), Smooth(0.3f, 0.7f, hold)); fOut[i] = on; H[i] = Math.Max(H[i], v); upl[i] = (float)(upl[i] + ((float)(v * per))); cap[i] = (float)((float)((float)(sm + (float)(Smooth(0f, 30f, v) * ((float)(gm - sm)))) + (float)(Smooth(430f, 520f, v) * ((float)(cm - gm)))) + (float)((float)(Smooth(600f, 625f, v) * 1.5f) * cm)); kf[i] = (float)(kf[i] * ((float)(1f - (float)(S.giantHard * Smooth(330f, 520f, v))))); top[i] = (float)((float)(v + 4f) + (float)(((float)(1f - on)) * 100000f));
            });
            capOf = cap; gH = g; gTop = top; gPeak = null;
        }
        // after the rivers and the ice: nothing on the form lies more than formCutM under it (3 m on a flat), nothing higher than it
        void FormKeep() { for (int i = 0; i < H.Length; i++) { float on = fOut[i]; if (on <= 0f) continue; float cut = (float)(S.formCutM + (float)(((float)(3f - S.formCutM)) * Smooth(0f, 1f, fFlat[i]))), lo = (float)(gH[i] - cut), h = H[i]; if (h < lo) h = lo; if (h > (float)(gH[i] + 4f)) h = (float)(gH[i] + 4f); H[i] = (float)(H[i] + ((float)(on * ((float)(h - H[i]))))); } }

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
                if (sea != null) og = sea[i] ? 0f : 1f; // round: rivers leave all round, no gap needed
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
                    if (off != null && off[nz * N + nx]) continue; float lim = (float)(H[nz * N + nx] + (float)(smi * DL[d])); if (h > lim) h = lim;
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
                float x = ln.X[p], z = ln.Z[p]; int i = Cl(Ci(z)) * N + Cl(Ci(x));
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
                        float ex = (float)((float)((float)(xx - pad + 0.5f) * Cell) - x), ez = (float)((float)((float)(zz - pad + 0.5f) * Cell) - z); float d = Sqrtf((float)((float)(ex * ex) + (float)(ez * ez))); if (d > reach) continue;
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
                int rc = (int)(float)(Math.Max(half, span) / Cell) + 2, ci = Ci(cx0), cj = Ci(cz0);
                for (int dz = -rc; dz <= rc; dz++) for (int dx = -rc; dx <= rc; dx++)
                {
                    int xx = ci + dx, zz = cj + dz; if (xx < 0 || zz < 0 || xx >= N || zz >= N) continue;
                    float ex = (float)((float)((float)(xx - pad + 0.5f) * Cell) - cx0), ez = (float)((float)((float)(zz - pad + 0.5f) * Cell) - cz0), al = (float)((float)(ex * tx) + (float)(ez * tz)), cr = (float)((float)(ex * tz) - (float)(ez * tx));
                    float qa = (float)(al / half), qc = (float)(cr / span); if ((float)(qa * qa) >= 1f || (float)(qc * qc) >= 1f) continue;
                    float bump = (float)((float)(hgt * (float)(1f - (float)(qa * qa))) * (float)(1f - (float)((float)((float)(qc * qc) * qc) * qc))); int j = zz * N + xx; H[j] = (float)(H[j] + bump);
                }
            }
            H[Outlet] = Math.Min(H[Outlet], 0f); if (sea != null) for (int i = 0; i < H.Length; i++) if (sea[i]) H[i] = 0f;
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
                H[Outlet] = Math.Min(H[Outlet], 0f); if (sea != null) for (int i = 0; i < H.Length; i++) if (sea[i]) H[i] = 0f;
            }
        }

        // ---- the river graph: cells draining riverMinArea; nodes = sources, junctions (two or more river donors), the outlet ----
        void Graph()
        {
            int n2 = N * N; var donors = new int[n2]; var bigDonors = new int[n2];
            for (int i = 0; i < n2; i++)
            {
                if (Out(i) || Area[i] < S.riverMinArea) continue; int r = Recv[i]; donors[r]++;
                if (Area[i] >= S.junctionMinArea) bigDonors[r]++;
            }
            var node = new int[n2]; for (int i = 0; i < n2; i++) node[i] = -1;
            for (int i = 0; i < n2; i++)
            {
                if (Area[i] < S.riverMinArea) continue;
                if (donors[i] >= 2 || (Out(i) && (i == Outlet || donors[i] > 0)))
                {
                    node[i] = Junctions.Count;
                    Junctions.Add(new Junction { X = X(i), Z = Z(i), Arms = donors[i] + (Out(i) ? 0 : 1), Area = Area[i], Major = bigDonors[i] >= 2 });
                }
            }
            // lines: from every source or junction down to the next junction or the outlet
            for (int i = 0; i < n2; i++)
            {
                if (Area[i] < S.riverMinArea || Out(i)) continue;
                if (donors[i] != 0 && node[i] < 0) continue;
                var line = new RiverLine { From = node[i] }; int c = i;
                while (true)
                {
                    line.X.Add(X(c)); line.Z.Add(Z(c)); line.Area.Add(Area[c]); line.H.Add(H[c]);
                    if (Out(c)) { line.To = node[c]; break; }
                    c = Recv[c]; if (node[c] >= 0) { line.X.Add(X(c)); line.Z.Add(Z(c)); line.Area.Add(Area[c]); line.H.Add(H[c]); line.To = node[c]; break; }
                }
                Rivers.Add(line);
            }
        }
        

        // ---- the start: a flat floor (startFlatR round it within startFlatM), a lake near, a major junction near, away from the edge ----
        bool FindStart()
        {
            int n2 = N * N; var big = BigLakes(); var dLake = Chamfer(i => big[i]); var dRiver = Chamfer(i => Area[i] >= S.riverMinArea);
            var js = new List<int>(); foreach (var j in Junctions) if (j.Major) js.Add(Ci(j.Z) * N + Ci(j.X));
            if (js.Count == 0) return false;
            var dJunc = Chamfer(i => false, js);
            var dSea = sea != null ? Chamfer(i => sea[i]) : null;
            float front0 = S.startFrontTan, level0 = S.startLevelM; spots = null;
            for (float inl = sea != null ? S.startInlandM : 0f; ; inl = (float)(inl - 250f))
            {
            float ff = S.startFlatM; bool got = FindStartAt(inl, dSea, big, dLake, dRiver, dJunc);
            for (float q = (float)(ff + 2f); !got && q <= S.startLevelM; q = (float)(q + (2f))) { S.startFlatM = q; got = FindStartAt(inl, dSea, big, dLake, dRiver, dJunc); }
            StartUneven = S.startFlatM; S.startFlatM = ff; if (got) { if (StartUneven > ff) { if (S.mend) LevelMended(); else LevelStart(); } return true; }
            if (sea == null || inl <= S.startEdgeM) { if (S.startFrontTan > 0f && S.startFrontTan < 0.89f) { S.startFrontTan = Math.Min(0.9f, (float)(S.startFrontTan + 0.2f)); inl = (float)(S.startInlandM + 250f); continue; } if (S.startRefuse && S.startSeesPocket > 0f) { if (S.startLevelM >= (float)(level0 + 8f)) return false; S.startLevelM = (float)(S.startLevelM + (8f)); S.startFrontTan = front0; inl = (float)(S.startInlandM + 250f); continue; } if (S.startSeesPocket > 0f && S.startFrontTan > 0f) { StartNoPocket = true; S.startSeesPocket = 0f; S.startFrontTan = front0; inl = (float)(S.startInlandM + 250f); continue; } return false; }
            }
        }
        public float StartUneven; public bool StartNoPocket; List<int> pocket;
        // the share of the pocket's floor a man at the spot sees (points every 50 m on its line, five across; the lowest ramp left out)
        float SeesPocket(int x, int z)
        {
            if (pocket == null)
            {
                pocket = new List<int>(); var g = S.giants[0]; double a = Math.Atan2(g.z - 0.5, g.x - 0.5); float ca = (float)Math.Cos(a), sa = (float)Math.Sin(a);
                for (int k = 0; k + 11 < Bowl.Length; k += 4) { float ax = Bowl[k], az = Bowl[k + 1], bx = (float)(Bowl[k + 4] - ax), bz = (float)(Bowl[k + 5] - az), l = Sqrtf((float)((float)(bx * bx) + (float)(bz * bz))); for (float q = 0f; q < l; q = (float)(q + (50f))) for (int j = -2; j <= 2; j++) { float u = (float)((float)(ax + (float)((float)(bx * q) / l)) - (float)((float)((float)(bz / l) * j) * 75f)), w = -((float)((float)(az + (float)((float)(bz * q) / l)) + (float)((float)((float)(bx / l) * j) * 75f))), px = (float)((float)((float)(g.x * S.worldM) + (float)(u * sa)) - (float)(w * ca)), pz = (float)((float)((float)(g.z * S.worldM) - (float)(u * ca)) - (float)(w * sa)); pocket.Add(Ci(pz) * N + Ci(px)); } }
            }
            int see = 0; float h0 = (float)(H[z * N + x] + 1.7f);
            foreach (int t in pocket)
            {
                float x1 = t % N, z1 = t / N, h1 = (float)(H[t] + 0.5f); int n = (int)Math.Max(Math.Abs((float)(x1 - x)), Math.Abs((float)(z1 - z))); bool ok = true;
                for (int k = 1; k < n && ok; k++) { float q = (float)((float)k / n); int j = (int)((float)((float)(z + (float)(((float)(z1 - z)) * q)) + 0.5f)) * N + (int)((float)((float)(x + (float)(((float)(x1 - x)) * q)) + 0.5f)); if (H[j] > (float)(h0 + (float)(((float)(h1 - h0)) * q))) ok = false; }
                if (ok) see++;
            }
            return (float)((float)see / pocket.Count);
        }
        // MEND-1: levelling home may close a small stream's way out. The ground it closed is filled to the height where it runs over, and the water is counted again
        void LevelMended()
        {
            int n2 = N * N; Route(); var before = new float[n2]; var lake = new float[n2]; for (int i = 0; i < n2; i++) { before[i] = Math.Max(0f, (float)(hf[i] - H[i])); lake[i] = hf[i]; }
            int x0 = Ci(StartX), z0 = Ci(StartZ), fr = (int)(float)(S.startFlatR / Cell); HomeCheck = "before " + Home(x0, z0);
            // a lake's stream out keeps its way: on it the ground is levelled no higher than the lake it comes from
            var cap = new float[n2]; for (int i = 0; i < n2; i++) cap[i] = float.MaxValue;
            for (int k = n2 - 1; k >= 0; k--) { int i = order[k]; float v = Water[i] > 0f ? Math.Min(cap[i], hf[i]) : cap[i]; int r = Recv[i]; if (r >= 0 && r != i && v < cap[r]) cap[r] = v; }
            var oldA = (float[])Area.Clone(); LevelStart(); for (int i = 0; i < n2; i++) if (Water[i] <= 0f && cap[i] < H[i]) H[i] = Math.Min(H[i], cap[i]);
            HomeFilled = 0f; HomeFilledCells = 0; LakeRaised = 0f;
            for (int t = 0; t < 400; t++)
            {
                Route(); int c = 0;
                // a river keeps its bed: where the levelled ground lets it out of its old line, the first cell it runs into is raised half a metre over it
                for (int j = 0; j < n2; j++)
                {
                    int i = Recv[j]; if (Area[j] < S.riverMinArea || i < 0 || i == j || oldA[j] < S.riverMinArea && Water[j] <= 0f || Out(i) || Water[i] > 0f || oldA[i] >= S.riverMinArea || Area[i] < S.riverMinArea) continue;
                    H[i] = Math.Max(H[i], (float)(hf[j] + 0.5f)); c++; Leaks++;
                }
                if (c > 0) continue;
                for (int i = 0; i < n2; i++)
                {
                    if (Water[i] > 0f) { LakeRaised = Math.Max(LakeRaised, (float)(hf[i] - lake[i])); continue; }
                    float d = (float)(hf[i] - H[i]); if (d <= (float)(before[i] + 0.01f) || hf[i] <= (float)(lake[i] + 0.01f) && d <= (float)(before[i] + 0.01f)) continue;
                    H[i] = hf[i]; c++; HomeFilledCells++; HomeFilled = Math.Max(HomeFilled, d);
                }
                if (c == 0) break;
            }
            Junctions.Clear(); Rivers.Clear();
            for (int i = 0; i < n2; i++) { float d = (float)(hf[i] - H[i]); Water[i] = d >= S.lakeMinDepth ? d : 0f; }
            Graph(); Smooth(Rivers); HomeCheck += " after " + Home(x0, z0);
        }
        // home's own rules, for the log: height range of the circle, m; the crown seen; the share of the pocket seen; above the water; m to a main junction, a lake, a river
        string Home(int x0, int z0)
        {
            int fr = (int)(float)(S.startFlatR / Cell), i0 = z0 * N + x0; float lo = 1e9f, hi = -1e9f; for (int z = -fr; z <= fr; z++) for (int x = -fr; x <= fr; x++) if (x * x + z * z <= fr * fr) { int j = (z0 + z) * N + x0 + x; if (Water[j] > 0f) continue; lo = Math.Min(lo, H[j]); hi = Math.Max(hi, H[j]); }
            var big = BigLakes(); var dl = Chamfer(i => big[i]); var dr = Chamfer(i => Area[i] >= S.riverMinArea); var js = new List<int>(); foreach (var j in Junctions) if (j.Major) js.Add(Ci(j.Z) * N + Ci(j.X)); var dj = Chamfer(i => false, js);
            return $"range {(float)(hi - lo):F1} crown {(SeesCrown(x0, z0) ? 1 : 0)} pocket {SeesPocket(x0, z0):F2} above {(AboveWater(x0, z0, Math.Min(dl[i0], dr[i0])) ? 1 : 0)} junction {dj[i0]:F0} lake {dl[i0]:F0} river {dr[i0]:F0} dry {(Water[i0] <= 0f ? 1 : 0)}";
        }
        void LevelStart()
        {   // the circle goes to the start's own height, over 90 m more it runs out into the land; rivers and lakes stay
            int x0 = Ci(StartX), z0 = Ci(StartZ), n = (int)((float)(((float)(S.startFlatR + 90f)) / Cell)) + 1; float h = H[z0 * N + x0];
            for (int z = z0 - n; z <= z0 + n; z++) for (int x = x0 - n; x <= x0 + n; x++) { int i = z * N + x; if (Water[i] > 0f || Area[i] >= S.riverMinArea) continue; float d = (float)(Sqrtf((float)((x - x0) * (x - x0) + (z - z0) * (z - z0))) * Cell); H[i] = (float)(H[i] + ((float)(((float)(1f - Smooth(S.startFlatR, (float)(S.startFlatR + 90f), d))) * ((float)(h - H[i]))))); }
        }
        // LAND-12K-1 (the Lead 12-29, first starts): one try asks for a start up to 540 times, each time a little looser. What a spot IS does not change between those looks (its water, junction, height
        // range, view, banks), only what is ALLOWED does (metres from the shore, the front, the unevenness, the pocket's share). So the spots that can ever do are listed once per try with their
        // facts, the dear facts are worked out once when first asked for, and each look reads the list in the plain search's order: the same start, found or not found, as the plain search below
        sealed class Spot { public int I, X, Z; public float Sea, Fu, Fw, Range, Sees; public int Rest; }
        List<Spot>[] spots; /// <summary>a probe only: the plain search, for the comparison (also -netSearchPlain)</summary>
        public static bool PlainSearch = Array.IndexOf(Environment.GetCommandLineArgs(), "-netSearchPlain") >= 0;
        List<Spot> Spots(int pass, float[] dSea, float[] dLake, float[] dRiver, float[] dJunc)
        {
            if (spots == null) spots = new List<Spot>[2]; if (spots[pass] != null) return spots[pass];
            var l = new List<Spot>(); int n2 = N * N, fr = (int)(float)(S.startFlatR / Cell);
            for (int z = 2; z < N - 2; z += 2) for (int x = 2; x < N - 2; x += 2)
            {
                int i = z * N + x; float xm = X(i), zm = Z(i);
                if (Math.Min(Math.Min(xm, (float)(S.worldM - xm)), Math.Min(zm, (float)(S.worldM - zm))) < S.startEdgeM) continue;
                if (S.startAtX >= 0f) { float ax = (float)(xm - (float)(S.startAtX * S.worldM)), az = (float)(zm - (float)(S.startAtZ * S.worldM)); if (Sqrtf((float)((float)(ax * ax) + (float)(az * az))) > (float)(S.startAtR * startGrow)) continue; }
                else if (S.giants != null && S.giants.Count > 0) { var g0 = S.giants[0]; float gx = (float)(xm - (float)(g0.x * S.worldM)), gz = (float)(zm - (float)(g0.z * S.worldM)), gd = Sqrtf((float)((float)(gx * gx) + (float)(gz * gz))); if (gd < S.startGiantMinM || gd > S.startGiantMaxM) continue; }
                if (Water[i] > 0f || (pass == 0 ? dLake[i] > S.startPondM : dRiver[i] > S.startRiverBesideM) || dLake[i] < 25f || dJunc[i] > S.startJunctionM || dRiver[i] < S.startRiverM) continue;
                float lo = H[i], hi = H[i]; bool ok = true; int wetC = 0, allC = 0;
                for (int dz = -fr; dz <= fr && ok; dz += 2) for (int dx = -fr; dx <= fr; dx += 2)
                {
                    if (dx * dx + dz * dz > fr * fr) continue; int j = (z + dz) * N + x + dx; if (j < 0 || j >= n2) { ok = false; break; }
                    allC++; if (Water[j] > 0f) { wetC++; continue; } float h = H[j]; if (h < lo) lo = h; if (h > hi) hi = h;
                }
                if (!ok || (S.startWetShare < 1f && wetC > S.startWetShare * allC)) continue;
                var s = new Spot { I = i, X = x, Z = z, Sea = dSea != null ? dSea[i] : 0f, Range = (float)(hi - lo), Sees = -1f }; if (S.form == 1) { Local(xm, zm, out float fu, out float fw); s.Fu = fu; s.Fw = fw; }
                l.Add(s);
            }
            return spots[pass] = l;
        }
        bool FindStartAt(float inl, float[] dSea, bool[] big, float[] dLake, float[] dRiver, float[] dJunc)
        {
            if (PlainSearch || S.startCount) return FindStartPlain(inl, dSea, big, dLake, dRiver, dJunc);
            float best = float.MaxValue; int bi = -1;
            for (int pass = 0; pass < 2 && bi < 0; pass++)
            {
                if (pass == 1 && !(S.startRiverBesideM > 0f)) break;
                foreach (var s in Spots(pass, dSea, dLake, dRiver, dJunc))
                {
                    int i = s.I; if (dSea != null && s.Sea < inl) continue;
                    if (S.form == 1 && S.startFrontTan > 0f && (s.Fw <= 0f || Math.Abs(s.Fu) > (float)(S.startFrontTan * s.Fw))) continue;
                    if (s.Range > S.startFlatM) continue;
                    float score = (float)((float)((float)(s.Range / S.startFlatM) + (float)(dJunc[i] / S.startJunctionM)) + (pass == 0 ? (float)((float)(0.5f * dLake[i]) / S.startPondM) : (float)((float)(0.5f * dRiver[i]) / S.startRiverBesideM)));
                    if (score >= best) continue;
                    if (s.Rest == 0) s.Rest = (!(S.startAboveWaterM > 0f) || AboveWater(s.X, s.Z, Math.Min(dLake[i], dRiver[i]))) && (!(S.startBankM > 0f) || BankClear(s.X, s.Z)) && (!(S.form == 1 && S.startSeesM > 0f) || SeesCrown(s.X, s.Z)) ? 1 : 2;
                    if (s.Rest == 2) continue;
                    if (S.formOpen >= 1 && S.startSeesPocket > 0f) { if (s.Sees < 0f) s.Sees = SeesPocket(s.X, s.Z); if (s.Sees < S.startSeesPocket) continue; }
                    best = score; bi = i;
                }
            }
            if (bi < 0) return false;
            StartX = X(bi); StartZ = Z(bi); HasStart = true; return true;
        }
        // the plain search: every spot looked at again on every call. Kept for the count (startCount) and for the proof that the list above gives the same start
        bool FindStartPlain(float inl, float[] dSea, bool[] big, float[] dLake, float[] dRiver, float[] dJunc)
        {
            int n2 = N * N;
            int fr = (int)(float)(S.startFlatR / Cell); float best = float.MaxValue; int bi = -1;
            // START-R (Lead 12-16): a spot beside a big lake first; only if none, a spot beside a main river
            var cn = new int[9];
            for (int pass = 0; pass < 2 && bi < 0; pass++)
            {
            if (pass == 1 && !(S.startRiverBesideM > 0f)) break;
            for (int z = 2; z < N - 2; z += 2) for (int x = 2; x < N - 2; x += 2)
            {
                int i = z * N + x; float xm = X(i), zm = Z(i);
                if (Math.Min(Math.Min(xm, (float)(S.worldM - xm)), Math.Min(zm, (float)(S.worldM - zm))) < S.startEdgeM) continue;
                if (dSea != null && dSea[i] < inl) continue;
                if (S.startAtX >= 0f) { float ax = (float)(xm - (float)(S.startAtX * S.worldM)), az = (float)(zm - (float)(S.startAtZ * S.worldM)); if (Sqrtf((float)((float)(ax * ax) + (float)(az * az))) > (float)(S.startAtR * startGrow)) continue; }
                else if (S.giants != null && S.giants.Count > 0) { var g0 = S.giants[0]; float gx = (float)(xm - (float)(g0.x * S.worldM)), gz = (float)(zm - (float)(g0.z * S.worldM)), gd = Sqrtf((float)((float)(gx * gx) + (float)(gz * gz))); if (gd < S.startGiantMinM || gd > S.startGiantMaxM) continue; }
                if (S.form == 1 && S.startFrontTan > 0f) { Local(xm, zm, out float fu, out float fw); if (fw <= 0f || Math.Abs(fu) > (float)(S.startFrontTan * fw)) continue; }
                if (S.startCount && Water[i] <= 0f && dRiver[i] >= S.startRiverM && dLake[i] >= 25f) { cn[0]++; bool wa = pass == 0 ? dLake[i] <= S.startPondM : dRiver[i] <= S.startRiverBesideM, ju = dJunc[i] <= S.startJunctionM, se = S.startSeesM <= 0f || SeesCrown(x, z), hi_ = !(S.startAboveWaterM > 0f) || AboveWater(x, z, Math.Min(dLake[i], dRiver[i])); float l0 = 1e9f, h0_ = -1e9f; for (int dz = -fr; dz <= fr; dz += 2) for (int dx = -fr; dx <= fr; dx += 2) if (dx * dx + dz * dz <= fr * fr) { int j = (z + dz) * N + x + dx; if (Water[j] > 0f) continue; l0 = Math.Min(l0, H[j]); h0_ = Math.Max(h0_, H[j]); } bool fl_ = (float)(h0_ - l0) <= S.startFlatM; if (wa) cn[1]++; if (ju) cn[2]++; if (fl_) cn[3]++; if (se) cn[4]++; if (wa && ju && fl_ && hi_) cn[5]++; if (wa && ju && se && hi_) cn[6]++; if (wa && fl_ && se && hi_) cn[7]++; if (ju && fl_ && se && hi_) cn[8]++; }
                if (Water[i] > 0f || (pass == 0 ? dLake[i] > S.startPondM : dRiver[i] > S.startRiverBesideM) || dLake[i] < 25f || dJunc[i] > S.startJunctionM || dRiver[i] < S.startRiverM) continue;
                float lo = H[i], hi = H[i]; bool ok = true; int wetC = 0, allC = 0;
                for (int dz = -fr; dz <= fr && ok; dz += 2) for (int dx = -fr; dx <= fr; dx += 2)
                {
                    if (dx * dx + dz * dz > fr * fr) continue; int j = (z + dz) * N + x + dx; if (j < 0 || j >= n2) { ok = false; break; }
                    allC++; if (Water[j] > 0f) { wetC++; continue; } float h = H[j]; if (h < lo) lo = h; if (h > hi) hi = h;
                }
                if (S.startWetShare < 1f && wetC > S.startWetShare * allC) continue;
                if (!ok || (float)(hi - lo) > S.startFlatM) continue;
                float score = (float)((float)((float)((float)(hi - lo) / S.startFlatM) + (float)(dJunc[i] / S.startJunctionM)) + (pass == 0 ? (float)((float)(0.5f * dLake[i]) / S.startPondM) : (float)((float)(0.5f * dRiver[i]) / S.startRiverBesideM)));
                if (score >= best) continue;
                if (S.startAboveWaterM > 0f && !AboveWater(x, z, Math.Min(dLake[i], dRiver[i]))) continue;
                if (S.form == 1 && S.startSeesM > 0f && !SeesCrown(x, z)) continue;
                if (S.formOpen >= 1 && S.startSeesPocket > 0f && SeesPocket(x, z) < S.startSeesPocket) continue;
                if (S.startBankM > 0f && !BankClear(x, z)) continue;
                best = score; bi = i;
            }
            }
            if (S.startCount) System.Console.WriteLine($"   inland {inl:F0}: spots {cn[0]} near water {cn[1]} near junction {cn[2]} flat {cn[3]} sees {cn[4]} | all but: sees {cn[5]} flat {cn[6]} junction {cn[7]} water {cn[8]}");
            if (S.startCount && bi < 0) return true;
            if (bi < 0) return false;
            StartX = X(bi); StartZ = Z(bi); HasStart = true; return true;
        }

        // HOME-A: the start's ground stands startAboveWaterM over its nearest water: the nearest cell that is a lake (its surface) or on a
        // line (the net's ground there); among cells equally near, the lowest
        // LAND-12K-1: the start's circle stays whole: every line's bank, risen from the line to the circle's rim, reaches the start's height
        bool BankClear(int x, int z)
        {
            float h0 = (float)(H[z * N + x] - S.startBankM), far = (float)(S.startFlatR + S.startBankReachM); int r = (int)(float)(far / Cell) + 1;
            for (int dz = -r; dz <= r; dz++) for (int dx = -r; dx <= r; dx++)
            {
                int xx = x + dx, zz = z + dz; if (xx < 0 || zz < 0 || xx >= N || zz >= N) continue; int j = zz * N + xx;
                if (Area[j] < S.riverMinArea || H[j] >= h0) continue;
                float d = (float)(Sqrtf((float)(dx * dx + dz * dz)) * Cell); if (d > far) continue;
                float up = (float)(S.startBankRise * (float)Math.Pow(Math.Max((float)(d - S.startFlatR), 0f), S.startBankPower));
                if ((float)(H[j] + up) < h0) return false;
            }
            return true;
        }
        bool SeesCrown(int x, int z)
        {
            int t = 0; for (int i = 1; i < H.Length; i++) if (gH[i] > gH[t]) t = i;
            float x1 = t % N, z1 = t / N, h0 = (float)(H[z * N + x] + 1.7f), h1 = (float)(H[t] - S.startSeesM); int n = (int)Math.Max(Math.Abs((float)(x1 - x)), Math.Abs((float)(z1 - z)));
            for (int k = 1; k < (S.formOpen >= 1 ? (float)(n - (float)(480f / Cell)) : (float)(n * 0.93f)); k++) { float q = (float)((float)k / n); int j = (int)((float)((float)(z + (float)(((float)(z1 - z)) * q)) + 0.5f)) * N + (int)((float)((float)(x + (float)(((float)(x1 - x)) * q)) + 0.5f)); if (H[j] > (float)(h0 + (float)(((float)(h1 - h0)) * q))) return false; }
            return true;
        }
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
            if (sea == null && pad == 0) return SampleOld(f, x, z);
            float gx = (float)((float)((float)(x / Cell) + pad) - 0.5f), gz = (float)((float)((float)(z / Cell) + pad) - 0.5f); int ix = Noise.FloorToInt(gx), iz = Noise.FloorToInt(gz); float tx = (float)(gx - ix), tz = (float)(gz - iz);
            float r0 = Row(f, ix, iz - 1, tx), r1 = Row(f, ix, iz, tx), r2 = Row(f, ix, iz + 1, tx), r3 = Row(f, ix, iz + 2, tx);
            return Cr(r0, r1, r2, r3, tz);
        }
        float Row(float[] f, int ix, int iz, float t) => Cr(At(f, ix - 1, iz), At(f, ix, iz), At(f, ix + 1, iz), At(f, ix + 2, iz), t);
        // past the net's edge: mirrored back in (clamping drew the edge row out as stripes on the F3 map)
        float At(float[] f, int x, int z) { if (sea != null && (x < 0 || z < 0 || x >= N || z >= N)) return 0f; x = Mirror(x); z = Mirror(z); return f[z * N + x]; }
        int Mirror(int v) { if (v < 0) v = -v - 1; if (v >= N) v = 2 * N - 1 - v; return v < 0 ? 0 : v >= N ? N - 1 : v; }
        // LAND-12K-1: the square land (land12k off) is sampled with these lines as they always were, steps not rounded: Mono's last bits are part of today's land. Do not round them
        float SampleOld(float[] f, float x, float z)
        {
            float gx = x / Cell - 0.5f, gz = z / Cell - 0.5f; int ix = Noise.FloorToInt(gx), iz = Noise.FloorToInt(gz); float tx = gx - ix, tz = gz - iz;
            float r0 = RowOld(f, ix, iz - 1, tx), r1 = RowOld(f, ix, iz, tx), r2 = RowOld(f, ix, iz + 1, tx), r3 = RowOld(f, ix, iz + 2, tx);
            return CrOld(r0, r1, r2, r3, tz);
        }
        float RowOld(float[] f, int ix, int iz, float t) => CrOld(AtOld(f, ix - 1, iz), AtOld(f, ix, iz), AtOld(f, ix + 1, iz), AtOld(f, ix + 2, iz), t);
        float AtOld(float[] f, int x, int z) { x = Mirror(x); z = Mirror(z); return f[z * N + x]; }
        static float CrOld(float a, float b, float c, float d, float t) => b + 0.5f * t * (c - a + t * (2f * a - 5f * b + 4f * c - d + t * (3f * (b - c) + d - a)));
        static float Cr(float a, float b, float c, float d, float t) => (float)(b + (float)((float)(0.5f * t) * ((float)((float)(c - a) + (float)(t * ((float)((float)((float)((float)((float)(2f * a) - (float)(5f * b)) + (float)(4f * c)) - d) + (float)(t * ((float)((float)((float)(3f * ((float)(b - c))) + d) - a))))))))));

        // every cell's flow reaches the outlet (the filled land drains; lakes are filled cells)
        public bool AllDrain(out int bad)
        {
            int n2 = N * N; var ok = new byte[n2]; bad = 0; ok[Outlet] = 1;
            for (int k = 0; k < n2; k++)
            {
                int i = order[k]; if (Out(i)) { ok[i] = 1; continue; } int r = Recv[i];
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
        // the height and the cell's number in one key: lowest height first, then the lowest number. That is a full order, so any heap gives the cells in the same order
        sealed class Heap
        {
            readonly ulong[] a; public int Count;
            public Heap(int cap) { a = new ulong[cap]; }
            [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Explicit)] struct Bits { [System.Runtime.InteropServices.FieldOffset(0)] public float F; [System.Runtime.InteropServices.FieldOffset(0)] public uint U; }
            static ulong Key(float h, int v)
            {
                Bits b = default; b.F = h == 0f ? 0f : h; // -0 and 0 are one height
                uint u = (b.U & 0x80000000u) != 0 ? ~b.U : b.U | 0x80000000u;
                return ((ulong)u << 32) | (uint)v;
            }
            public void Push(float key, int val)
            {
                var q = a; ulong k = Key(key, val); int i = Count++;
                while (i > 0) { int p = (i - 1) >> 2; ulong pk = q[p]; if (k >= pk) break; q[i] = pk; i = p; }
                q[i] = k;
            }
            public int Pop()
            {
                var q = a; int top = (int)(uint)q[0], n = --Count; if (n == 0) return top;
                ulong k = q[n]; int i = 0;
                while (true)
                {
                    int c = 4 * i + 1; if (c >= n) break;
                    ulong m = q[c]; int mi = c, e = c + 4 < n ? c + 4 : n;
                    for (int j = c + 1; j < e; j++) { ulong t = q[j]; if (t < m) { m = t; mi = j; } }
                    if (m >= k) break; q[i] = m; i = mi;
                }
                q[i] = k; return top;
            }
        }
    }
}
