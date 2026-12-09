using UnityEngine;

namespace GrandEngine.Explore
{
    // TERRAIN-2 (Coder 2): a small natural valley from a seed. Pure data, no GameObjects (ValleyBench draws it, tests read it).
    // Three layers on one 0.5 m grid:
    //   H  the raw height: a valley profile across x (flat floor, a gentle side, a steep side, a rim on both) times a few Perlin octaves
    //   S  the hidden SHELVES: H quantised to levels. Gentle side: even steps of GentleStep (1..1.5 m). Steep side: 2 or 3 uneven
    //      levels 3..6 m apart (the rock benches). Buildings stand on S (Ground.Y reads it), so they always stand level.
    //   V  the VISIBLE surface (mesh and collider): S blurred. Wide blur on the gentle side (soft snow banks, no stairs), a 1-cell blur on
    //      the steep side (rock faces), a lowered wide blur at the foot of each face (scree), a walkable gully cut up the steep side,
    //      drift noise on the snow and rock outcrops on the floor.
    // Valley axis is +z (0..Length), across is x (-HalfW..HalfW). The gentle side is on -x or +x by seed.
    public class ValleyGen
    {
        public const float Cell = 0.5f, HalfW = 75f, Length = 200f, Margin = 22f;
        public const float X0 = -HalfW - Margin, Z0 = -Margin;
        public readonly int Seed, Nx, Nz;
        public readonly float[,] H, S, V; public readonly byte[,] Kind; // Kind: 0 snow, 1 scree, 2 rock, 3 gully floor (no build)
        public readonly float GentleStep, RimGentle, RimSteep; public readonly float[] SteepLevels; public readonly int GentleSide;
        public readonly float GullyZ; public const float GullyHalfW = 3f;
        public readonly Vector3[] Outcrops; // x, z, radius (height is in H)
        readonly float ox, oz; readonly System.Random rng;

        public ValleyGen(int seed)
        {
            Seed = seed; rng = new System.Random(seed * 7919 + 13);
            ox = R(0f, 900f); oz = R(0f, 900f);
            Nx = Mathf.RoundToInt((2f * (HalfW + Margin)) / Cell) + 1; Nz = Mathf.RoundToInt((Length + 2f * Margin) / Cell) + 1;
            H = new float[Nx, Nz]; S = new float[Nx, Nz]; V = new float[Nx, Nz]; Kind = new byte[Nx, Nz];
            GentleSide = rng.Next(2) == 0 ? -1 : 1;
            GentleStep = R(1f, 1.5f); RimGentle = R(8.5f, 12f);
            // the steep side: 2 or 3 faces, each 3..6 m
            int n = rng.Next(2, 4); SteepLevels = new float[n + 1]; for (int i = 1; i <= n; i++) SteepLevels[i] = SteepLevels[i - 1] + R(3f, 6f);
            RimSteep = SteepLevels[n];
            GullyZ = R(55f, 145f);
            int oc = rng.Next(1, 3); Outcrops = new Vector3[oc];
            for (int i = 0; i < oc; i++) Outcrops[i] = new Vector3(R(-10f, 10f), R(40f, 170f), R(3.5f, 6f));
            for (int i = 0; i < oc; i++) if (Mathf.Abs(Outcrops[i].y - GullyZ) < 18f) Outcrops[i].y = Mathf.Clamp(GullyZ + (Outcrops[i].y < GullyZ ? -26f : 26f), 35f, 172f); // keep the gully's foot clear
            Build();
        }
        float R(float a, float b) => a + (float)rng.NextDouble() * (b - a);
        public static float WX(int i) => X0 + i * Cell; public static float WZ(int j) => Z0 + j * Cell;

        // smooth noise -0.5..0.5, a few octaves
        float N(float x, float z, float f, int oct = 3)
        {
            float s = 0f, a = 1f, t = 0f;
            for (int o = 0; o < oct; o++) { s += a * (Mathf.PerlinNoise(ox + o * 31.7f + x * f, oz + o * 17.3f + z * f) - 0.5f); t += a; a *= 0.5f; f *= 2f; }
            return s / t;
        }
        public float Centre(float z) => 7f * N(0f, z, 0.008f, 2) * 2f;            // the floor meanders a few m
        public float FloorHalf(float z) => 22f + 10f * N(50f, z, 0.012f, 2);       // the floor is ~35..55 m wide
        // how far into the gentle side (dg) and the steep side (ds); negative = on the floor
        public void Sides(float x, float z, out float dg, out float ds) { float u = x - Centre(z), hw = FloorHalf(z); dg = GentleSide * u - hw; ds = -GentleSide * u - hw; }
        public float GentleWidth(float z) => 34f + 10f * N(80f, z, 0.015f, 2);
        public float SteepWidth(float z) => 22f + 8f * N(120f, z, 0.02f, 2);
        static float Smooth(float a, float b, float t) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(a, b, t));

        public float Raw(float x, float z)
        {
            Sides(x, z, out float dg, out float ds);
            float h = 0.25f * N(x, z, 0.06f);                                                          // the floor: nearly flat
            if (dg > 0f)
            {
                float w = GentleWidth(z), t = Smooth(0f, w, dg);
                h += RimGentle * t + 2.2f * N(x, z, 0.035f) * Mathf.Clamp01(dg / 6f)                   // rolling ground
                   + 2.2f * Mathf.Exp(-Sq((dg - w - 3f) / 5f));                                          // the rim crest
            }
            if (ds > 0f)
            {
                float w = SteepWidth(z); float d = ds + 24f * N(x, z, 0.018f, 3);                        // wiggly face lines
                h += RimSteep * Mathf.Clamp01(d / w) + 1.6f * Mathf.Exp(-Sq((ds - w - 4f) / 3f));     // straight rise, then the rim crest
            }
            // the valley ends close in with snow hills
            h += 11f * Smooth(6f, -16f, z) + 11f * Smooth(Length - 6f, Length + 16f, z);
            foreach (var o in Outcrops) { float r = Mathf.Sqrt(Sq(x - (Centre(o.y) + o.x)) + Sq(z - o.y)) / (o.z * (1f + 0.35f * N(x, z, 0.25f, 1))); if (r < 1f) h = Mathf.Max(h, OutcropH(o) * Mathf.Pow(1f - r * r, 0.6f)); }
            return h;
        }
        float OutcropH(Vector3 o) => 2.5f + o.z * 0.4f;
        static float Sq(float v) => v * v;

        // the shelf level for a raw height on each side
        public float GentleLevel(float h) => Mathf.Max(0f, Mathf.Round(h / GentleStep) * GentleStep);
        public float SteepLevel(float h)
        {
            float best = 0f;
            for (int i = 1; i < SteepLevels.Length; i++) if (h >= (SteepLevels[i - 1] + SteepLevels[i]) * 0.5f) best = SteepLevels[i];
            if (h > RimSteep + GentleStep * 0.5f) best = RimSteep + Mathf.Round((h - RimSteep) / GentleStep) * GentleStep; // the crest above the top bench
            return best;
        }

        // the gully: a ramp from the floor to the rim, ~GullyHalfW wide, wandering a little in z
        public float GullyZAt(float ds) => GullyZ + 3f * Mathf.Sin(ds * 0.12f);
        public float GullyFloor(float ds, float z) => RimSteep * Mathf.Clamp01((ds + 2f) / (SteepWidth(z) + 8f));
        public bool InGully(float x, float z, float pad = 0f) { Sides(x, z, out _, out float ds); return ds > -4f && ds < SteepWidth(z) + 10f && Mathf.Abs(z - GullyZAt(ds)) < GullyHalfW + pad; }

        void Build()
        {
            var m = new float[Nx, Nz]; // steep-side mask 0..1 (blends the two blurs across the floor)
            for (int j = 0; j < Nz; j++) for (int i = 0; i < Nx; i++)
            {
                float x = WX(i), z = WZ(j); float h = H[i, j] = Raw(x, z);
                Sides(x, z, out float dg, out float ds);
                m[i, j] = Smooth(-8f, 2f, ds);
                S[i, j] = ds > -1f ? SteepLevel(h) : GentleLevel(h);
            }
            // V: a wide blur (snow), a narrow one (rock), a lowered extra-wide one (scree)
            var wide = Blur(S, 4, 3); var nar = Blur(S, 1, 1); var scr = Blur(S, 9, 2);
            for (int j = 0; j < Nz; j++) for (int i = 0; i < Nx; i++)
            {
                float x = WX(i), z = WZ(j); Sides(x, z, out float dg, out float ds);
                float snow = wide[i, j] + 0.35f * N(x, z, 0.09f, 2) * Smooth(-2f, 6f, dg) + 0.6f * Mathf.Max(0f, N(x + 7f, z, 0.05f, 2)) * Smooth(0f, 8f, dg); // drifts
                float tongue = 0.75f + 0.5f * N(x, z, 0.08f, 2); // scree tongues
                float rock = Mathf.Max(nar[i, j] + 0.25f * N(x, z, 0.6f, 2), scr[i, j] * tongue * 0.95f - 0.2f);
                float v = Mathf.Lerp(snow, rock, m[i, j]);
                byte k = 0;
                // the gully: its floor is a ramp, its walls drop in over 2.5 m
                if (ds > -4f && ds < SteepWidth(z) + 10f)
                {
                    float dz = Mathf.Abs(z - GullyZAt(ds)), gf = GullyFloor(ds, z) + 0.2f * N(x, z, 0.2f, 1);
                    float w = Smooth(GullyHalfW, GullyHalfW + 2.5f, dz);
                    if (w < 1f && (gf < v || ds > -2f)) { v = Mathf.Lerp(gf, v, w); if (w < 0.5f) { k = 3; S[i, j] = gf; } } // cut through the benches, fill over the foot (a debris fan)
                }
                foreach (var o in Outcrops) { float r = Mathf.Sqrt(Sq(x - (Centre(o.y) + o.x)) + Sq(z - o.y)) / o.z; if (r < 1.1f && H[i, j] > 0.6f) { v = Mathf.Max(v, H[i, j] + 0.3f * N(x, z, 0.7f, 1)); k = 2; } }
                V[i, j] = v; Kind[i, j] = k;
            }
            // on the steep side the slope says what it is: over 50 deg rock, over 24 deg scree (the rubble at the foot)
            for (int j = 1; j < Nz - 1; j++) for (int i = 1; i < Nx - 1; i++)
            {
                if (Kind[i, j] != 0 || m[i, j] < 0.5f) continue;
                float gx = (V[i + 1, j] - V[i - 1, j]) / (2f * Cell), gz = (V[i, j + 1] - V[i, j - 1]) / (2f * Cell), g = Mathf.Sqrt(gx * gx + gz * gz);
                Kind[i, j] = g > 1.19f ? (byte)2 : g > 0.45f ? (byte)1 : (byte)0;
            }
        }

        // a box blur run `passes` times (~ a Gaussian), radius in cells
        static float[,] Blur(float[,] a, int r, int passes)
        {
            int nx = a.GetLength(0), nz = a.GetLength(1); var src = (float[,])a.Clone(); var tmp = new float[nx, nz];
            for (int p = 0; p < passes; p++)
            {
                for (int j = 0; j < nz; j++) { float s = 0f; for (int k = -r; k <= r; k++) s += src[Mathf.Clamp(k, 0, nx - 1), j]; for (int i = 0; i < nx; i++) { tmp[i, j] = s / (2 * r + 1); s += src[Mathf.Min(i + r + 1, nx - 1), j] - src[Mathf.Max(i - r, 0), j]; } }
                for (int i = 0; i < nx; i++) { float s = 0f; for (int k = -r; k <= r; k++) s += tmp[i, Mathf.Clamp(k, 0, nz - 1)]; for (int j = 0; j < nz; j++) { src[i, j] = s / (2 * r + 1); s += tmp[i, Mathf.Min(j + r + 1, nz - 1)] - tmp[i, Mathf.Max(j - r, 0)]; } }
            }
            return src;
        }

        // lookups: the visible surface is bilinear, the shelves are the nearest cell (they are flat)
        public float VisY(float x, float z)
        {
            float fx = Mathf.Clamp((x - X0) / Cell, 0f, Nx - 1.001f), fz = Mathf.Clamp((z - Z0) / Cell, 0f, Nz - 1.001f);
            int i = (int)fx, j = (int)fz; float u = fx - i, v = fz - j;
            return Mathf.Lerp(Mathf.Lerp(V[i, j], V[i + 1, j], u), Mathf.Lerp(V[i, j + 1], V[i + 1, j + 1], u), v);
        }
        public float ShelfY(float x, float z) { I(x, z, out int i, out int j); return S[i, j]; }
        public byte KindAt(float x, float z) { I(x, z, out int i, out int j); return Kind[i, j]; }
        void I(float x, float z, out int i, out int j) { i = Mathf.Clamp(Mathf.RoundToInt((x - X0) / Cell), 0, Nx - 1); j = Mathf.Clamp(Mathf.RoundToInt((z - Z0) / Cell), 0, Nz - 1); }

        // over a world rect: the lowest and highest visible ground, the shelf range, and whether any of it is rock/scree/gully
        public void Under(Rect r, out float vMin, out float vMax, out float sMin, out float sMax, out bool bad)
        {
            vMin = sMin = float.MaxValue; vMax = sMax = float.MinValue; bad = false;
            for (float z = r.yMin; z <= r.yMax + 0.001f; z += Cell) for (float x = r.xMin; x <= r.xMax + 0.001f; x += Cell)
            {
                float v = VisY(x, z), s = ShelfY(x, z); vMin = Mathf.Min(vMin, v); vMax = Mathf.Max(vMax, v); sMin = Mathf.Min(sMin, s); sMax = Mathf.Max(sMax, s);
                if (KindAt(x, z) != 0) bad = true;
            }
        }
    }
}
