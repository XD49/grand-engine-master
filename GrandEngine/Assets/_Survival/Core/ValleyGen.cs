using UnityEngine;

namespace GE.Survival.Core
{
    // The TERRAIN-2 valley, rewritten to fill a GroundData: a flat floor, a gentle snow side, a steep rock side with 2 or 3 benches
    // and one walkable gully, rims on both sides, snow hills closing the ends, 1 or 2 rock outcrops on the floor.
    // Valley axis is +z (0..Length), across is x. All from the seed; any cell size (blur radii are in metres).
    //
    // How it is made:
    //   raw height H: a profile across x times a few Perlin octaves
    //   shelves S: H rounded to levels (even steps on the gentle side, uneven 3..6 m faces on the steep side)
    //   visible land V: S blurred (wide on the gentle side, narrow on the steep side, a lowered extra-wide blur = scree), the gully cut in
    //   kind: steep-side slope over 50 deg = rock, 24..50 deg = rubble, gully floor = rubble, the rest frozen soil
    //   snow (its own layer): flat depth by kind, thinning to none on steep slopes, plus drift banks on the gentle side and hollows filled
    //   ground = V; surface = ground + snow
    public sealed class ValleyGen
    {
        public const float HalfW = 75f, Length = 200f, Margin = 22f, GullyHalfW = 3f;
        public const float X0 = -HalfW - Margin, Z0 = -Margin;

        public readonly int Seed, Nx, Nz; public readonly float Cell;
        public readonly int GentleSide; // -1 = west (-x), +1 = east (+x)
        public readonly float GentleStep, RimGentle, RimSteep, GullyZ;
        public readonly float[] SteepLevels;
        public readonly Vector3[] Outcrops; // x offset from the floor centre, z, radius

        readonly float ox, oz; readonly System.Random rng;

        public ValleyGen(int seed, float cell)
        {
            Seed = seed; Cell = cell; rng = new System.Random(seed * 7919 + 13);
            ox = R(0f, 900f); oz = R(0f, 900f);
            Nx = Mathf.RoundToInt(2f * (HalfW + Margin) / cell) + 1; Nz = Mathf.RoundToInt((Length + 2f * Margin) / cell) + 1;
            // TERRAIN-2 drew the side from the rng and seeds 1 and 2 both landed west; alternate by seed so neighbouring seeds differ
            GentleSide = (seed & 1) == 1 ? -1 : 1;
            GentleStep = R(1f, 1.5f); RimGentle = R(8.5f, 12f);
            int n = rng.Next(2, 4); SteepLevels = new float[n + 1];
            for (int i = 1; i <= n; i++) SteepLevels[i] = SteepLevels[i - 1] + R(3f, 6f);
            RimSteep = SteepLevels[n];
            GullyZ = R(55f, 145f);
            int oc = rng.Next(1, 3); Outcrops = new Vector3[oc];
            for (int i = 0; i < oc; i++) Outcrops[i] = new Vector3(R(-10f, 10f), R(40f, 170f), R(3.5f, 6f));
            for (int i = 0; i < oc; i++) // keep the gully's foot clear
                if (Mathf.Abs(Outcrops[i].y - GullyZ) < 18f) Outcrops[i].y = Mathf.Clamp(GullyZ + (Outcrops[i].y < GullyZ ? -26f : 26f), 35f, 172f);
        }

        float R(float a, float b) => a + (float)rng.NextDouble() * (b - a);
        public float WX(int i) => X0 + i * Cell;
        public float WZ(int j) => Z0 + j * Cell;
        static float Sq(float v) => v * v;
        static float Smooth(float a, float b, float t) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(a, b, t));

        // smooth noise -0.5..0.5 over a few octaves
        float N(float x, float z, float f, int oct = 3)
        {
            float s = 0f, a = 1f, t = 0f;
            for (int o = 0; o < oct; o++) { s += a * (Mathf.PerlinNoise(ox + o * 31.7f + x * f, oz + o * 17.3f + z * f) - 0.5f); t += a; a *= 0.5f; f *= 2f; }
            return s / t;
        }

        // ---- the layout (public: the checks and walks use it) ----
        public float Centre(float z) => 14f * N(0f, z, 0.008f, 2);          // the floor meanders a few m
        public float FloorHalf(float z) => 22f + 10f * N(50f, z, 0.012f, 2); // the floor is ~35..55 m wide
        public float GentleWidth(float z) => 34f + 10f * N(80f, z, 0.015f, 2);
        public float SteepWidth(float z) => 22f + 8f * N(120f, z, 0.02f, 2);
        // how far into the gentle side (dg) and into the steep side (ds); negative = on the floor
        public void Sides(float x, float z, out float dg, out float ds) { float u = x - Centre(z), hw = FloorHalf(z); dg = GentleSide * u - hw; ds = -GentleSide * u - hw; }
        public Vector2 AtGentle(float dg, float z) => new Vector2(Centre(z) + GentleSide * (dg + FloorHalf(z)), z);
        public Vector2 AtSteep(float ds, float z) => new Vector2(Centre(z) - GentleSide * (ds + FloorHalf(z)), z);
        public float GullyZAt(float ds) => GullyZ + 3f * Mathf.Sin(ds * 0.12f);
        public float GullyFloor(float ds, float z) => RimSteep * Mathf.Clamp01((ds + 2f) / (SteepWidth(z) + 8f));
        public bool InGully(float x, float z, float pad = 0f) { Sides(x, z, out _, out float ds); return ds > -4f && ds < SteepWidth(z) + 10f && Mathf.Abs(z - GullyZAt(ds)) < GullyHalfW + pad; }

        public float Raw(float x, float z)
        {
            Sides(x, z, out float dg, out float ds);
            float h = 0.25f * N(x, z, 0.06f); // the floor: nearly flat
            if (dg > 0f)
            {
                float w = GentleWidth(z), t = Smooth(0f, w, dg);
                h += RimGentle * t + 2.2f * N(x, z, 0.035f) * Mathf.Clamp01(dg / 6f) + 2.2f * Mathf.Exp(-Sq((dg - w - 3f) / 5f)); // rolling ground, the rim crest
            }
            if (ds > 0f)
            {
                float w = SteepWidth(z), d = ds + 24f * N(x, z, 0.018f, 3); // wiggly face lines
                h += RimSteep * Mathf.Clamp01(d / w) + 1.6f * Mathf.Exp(-Sq((ds - w - 4f) / 3f));
            }
            h += 11f * Smooth(6f, -16f, z) + 11f * Smooth(Length - 6f, Length + 16f, z); // snow hills close the ends
            foreach (var o in Outcrops)
            {
                float r = Mathf.Sqrt(Sq(x - (Centre(o.y) + o.x)) + Sq(z - o.y)) / (o.z * (1f + 0.35f * N(x, z, 0.25f, 1)));
                if (r < 1f) h = Mathf.Max(h, (2.5f + o.z * 0.4f) * Mathf.Pow(1f - r * r, 0.6f));
            }
            return h;
        }

        float GentleLevel(float h) => Mathf.Max(0f, Mathf.Round(h / GentleStep) * GentleStep);
        float SteepLevel(float h)
        {
            float best = 0f;
            for (int i = 1; i < SteepLevels.Length; i++) if (h >= (SteepLevels[i - 1] + SteepLevels[i]) * 0.5f) best = SteepLevels[i];
            if (h > RimSteep + GentleStep * 0.5f) best = RimSteep + Mathf.Round((h - RimSteep) / GentleStep) * GentleStep; // the crest above the top bench
            return best;
        }

        int Cells(float metres) => Mathf.Max(1, Mathf.RoundToInt(metres / Cell));

        public BornDriftReport BornReport; public bool Born; // the born drift's report, when the snow was born drifted

        public GroundData Build(SnowSettings snowS)
        {
            var H = new float[Nx, Nz]; var S = new float[Nx, Nz]; var m = new float[Nx, Nz]; var V = new float[Nx, Nz];
            var drift = new float[Nx, Nz]; var k = new byte[Nx, Nz]; // 0 soil, 1 scree, 2 rock, 3 gully
            for (int j = 0; j < Nz; j++) for (int i = 0; i < Nx; i++)
            {
                float x = WX(i), z = WZ(j); float h = H[i, j] = Raw(x, z);
                Sides(x, z, out _, out float ds);
                m[i, j] = Smooth(-8f, 2f, ds); // steep-side mask, blends the two blurs across the floor
                S[i, j] = ds > -1f ? SteepLevel(h) : GentleLevel(h);
            }
            var wide = Blur(S, Cells(2f), 3); var nar = Blur(S, Cells(0.5f), 1); var scr = Blur(S, Cells(4.5f), 2);
            for (int j = 0; j < Nz; j++) for (int i = 0; i < Nx; i++)
            {
                float x = WX(i), z = WZ(j); Sides(x, z, out float dg, out float ds);
                float land = wide[i, j] + 0.35f * N(x, z, 0.09f, 2) * Smooth(-2f, 6f, dg);
                drift[i, j] = snowS.driftMax * Mathf.Max(0f, N(x + 7f, z, 0.05f, 2)) * Smooth(0f, 8f, dg); // drift banks: snow, not ground
                float tongue = 0.75f + 0.5f * N(x, z, 0.08f, 2); // scree tongues
                float rock = Mathf.Max(nar[i, j] + 0.25f * N(x, z, 0.6f, 2), scr[i, j] * tongue * 0.95f - 0.2f);
                float v = Mathf.Lerp(land, rock, m[i, j]); byte kk = 0;
                if (ds > -4f && ds < SteepWidth(z) + 10f) // the gully: a ramp cut through the benches, filled over the foot (a debris fan)
                {
                    float dz = Mathf.Abs(z - GullyZAt(ds)), gf = GullyFloor(ds, z) + 0.2f * N(x, z, 0.2f, 1);
                    float w = Smooth(GullyHalfW, GullyHalfW + 2.5f, dz);
                    if (w < 1f && (gf < v || ds > -2f)) { v = Mathf.Lerp(gf, v, w); if (w < 0.5f) kk = 3; }
                }
                foreach (var o in Outcrops)
                {
                    float r = Mathf.Sqrt(Sq(x - (Centre(o.y) + o.x)) + Sq(z - o.y)) / o.z;
                    if (r < 1.1f && H[i, j] > 0.6f) { v = Mathf.Max(v, H[i, j] + 0.3f * N(x, z, 0.7f, 1)); kk = 2; }
                }
                V[i, j] = v; k[i, j] = kk;
            }
            // on the steep side the slope says what it is
            for (int j = 1; j < Nz - 1; j++) for (int i = 1; i < Nx - 1; i++)
            {
                if (k[i, j] != 0 || m[i, j] < 0.5f) continue;
                float g = Grad(V, i, j);
                k[i, j] = g > 1.19f ? (byte)2 : g > 0.45f ? (byte)1 : (byte)0; // over 50 deg rock, over 24 deg rubble
            }
            // snow: a flat depth by kind that slides off steep slopes, drift banks, and hollows filled toward the smoothed land
            var smooth = Blur(V, Cells(snowS.hollowRadius), 2);
            float tanFrom = Mathf.Tan(snowS.holdFromDeg * Mathf.Deg2Rad), tanTo = Mathf.Tan(Mathf.Max(snowS.holdFromDeg + 1f, snowS.holdToDeg) * Mathf.Deg2Rad);
            // the depth by kind and slope, smoothed over about a metre: a step in depth where the kind changes was a step in the
            // walked surface (teeth along every rock edge)
            var depth = new float[Nx, Nz];
            for (int j = 0; j < Nz; j++) for (int i = 0; i < Nx; i++)
            {
                float hold = 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(tanFrom, tanTo, Grad(V, i, j)));
                float flat = k[i, j] == 2 ? snowS.rockDepth : k[i, j] == 0 ? snowS.flatDepth : snowS.rubbleDepth;
                float hollow = Mathf.Min(snowS.hollowMax, Mathf.Max(0f, smooth[i, j] - V[i, j]) * snowS.hollowFill);
                depth[i, j] = snowS.born ? flat * hold : (flat + hollow + drift[i, j]) * hold; // born: the wind makes the hollows and banks
            }
            // the smoothing may only THIN the snow toward a rock edge, never carry snow onto the rock
            var soft = Blur(depth, Cells(0.5f), 2);
            for (int j = 0; j < Nz; j++) for (int i = 0; i < Nx; i++) depth[i, j] = Mathf.Min(depth[i, j], soft[i, j] + 0.03f);
            Born = snowS.born; float[,] bornPacked = null;
            if (Born)
            {   // S0-SNOW-MERGE: born-drifted (Core/BornDrift: the live drift's rules over hours of one wind; total snow kept)
                float a = snowS.bornWindTowardDeg * Mathf.Deg2Rad;
                depth = BornDrift.Make(V, Cell, new Vector2(Mathf.Sin(a), Mathf.Cos(a)), snowS.bornWindMs, depth, DriftParams.Default, snowS.bornDrift, out bornPacked, out BornReport); // PACKED-BASE: and the packed base under it
            }
            var data = new GroundData(new Vector2(X0, Z0), Nx, Nz, Cell);
            for (int j = 0; j < Nz; j++) for (int i = 0; i < Nx; i++)
            {
                var kind = k[i, j] == 2 ? GroundKind.Rock : k[i, j] == 0 ? GroundKind.FrozenSoil : GroundKind.Rubble;
                data.SetGenerated(i, j, V[i, j], depth[i, j], kind);
                if (bornPacked != null && bornPacked[i, j] > 0f) data.SetGeneratedPacked(i, j, bornPacked[i, j]);
            }
            return data;
        }

        float Grad(float[,] a, int i, int j)
        {
            int i0 = Mathf.Max(i - 1, 0), i1 = Mathf.Min(i + 1, Nx - 1), j0 = Mathf.Max(j - 1, 0), j1 = Mathf.Min(j + 1, Nz - 1);
            float gx = (a[i1, j] - a[i0, j]) / ((i1 - i0) * Cell), gz = (a[i, j1] - a[i, j0]) / ((j1 - j0) * Cell);
            return Mathf.Sqrt(gx * gx + gz * gz);
        }

        // a box blur run `passes` times (about a Gaussian), radius in cells
        static float[,] Blur(float[,] a, int r, int passes)
        {
            int nx = a.GetLength(0), nz = a.GetLength(1); var src = (float[,])a.Clone(); var tmp = new float[nx, nz];
            for (int p = 0; p < passes; p++)
            {
                for (int j = 0; j < nz; j++) { float s = 0f; for (int q = -r; q <= r; q++) s += src[Mathf.Clamp(q, 0, nx - 1), j]; for (int i = 0; i < nx; i++) { tmp[i, j] = s / (2 * r + 1); s += src[Mathf.Min(i + r + 1, nx - 1), j] - src[Mathf.Max(i - r, 0), j]; } }
                for (int i = 0; i < nx; i++) { float s = 0f; for (int q = -r; q <= r; q++) s += tmp[i, Mathf.Clamp(q, 0, nz - 1)]; for (int j = 0; j < nz; j++) { src[i, j] = s / (2 * r + 1); s += tmp[i, Mathf.Min(j + r + 1, nz - 1)] - tmp[i, Mathf.Max(j - r, 0)]; } }
            }
            return src;
        }
    }
}
