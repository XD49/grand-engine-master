using System.Threading.Tasks;
using GE.Survival.Core;
using GE.Survival.World;
using UnityEngine;

namespace GE.Survival.Terrain
{
    // TERRAIN-1 step 1: the ground's height at any point, from the seed and the shape settings only. Pointwise, no map size, no
    // state: any piece of the world can be made on any thread in any order, and two pieces always meet. Plain C# after the
    // constructor (the designer curves are read once into tables on the main thread, so no engine call runs on a worker).
    //
    // How a height is made (the start is (0, 0) and is the lowest point; all heights are metres above it):
    //   distance d from the start, in a valley frame (stretched along the valley's axis, the floor's edge wobbled by noise)
    //   bowl   : 0 at the start, rising to bowlDepth at the floor's edge (so the start is the bottom of a bowl)
    //   rolls  : gentle lumps on the floor, never below it, none right at the start
    //   climb  : base height from the distance beyond the floor, through the climb curve (the walls)
    //   ridges : the ridge map (folded noise: crests and valley lines) through the ridge curve, growing up the walls
    //   detail : rough noise, scaled by the erosion map through the erosion curve (worn areas smooth, rough areas broken)
    //   pockets: on the way up, flat shelves (plateaus, hanging valleys) and lower hollows (other valleys)
    //   cliffs : in cliff areas the height is pulled into bands with steep faces and ledges
    // Kind: rock above rockFromDeg, rubble above rubbleFromDeg, frozen soil below.
    public sealed class TerrainGen
    {
        public readonly int Seed;
        public readonly TerrainShape Shape;
        public readonly Vector2 Axis; // the valley's long direction (unit, xz)
        readonly float[] climbLut, ridgeLut, erosionLut;
        readonly float w0x, w0z, w1x, w1z, rampA0, o0;
        readonly Vector2 outDir; // the low outlet's direction (one end of the valley)
        public Vector2 OutletDir => outDir;

        const int LutN = 257;
        const float WarpFreq = 1f / 400f, CliffFreq = 1f / 300f, CliffWobbleFreq = 1f / 90f;

        // main thread (reads the curves)
        public TerrainGen(int seed, TerrainShape shape)
        {
            Seed = seed; Shape = Copy(shape);
            climbLut = Bake(shape.climbCurve); ridgeLut = Bake(shape.ridgeCurve); erosionLut = Bake(shape.erosionCurve);
            float a = Noise.Hash01(seed, 3, 7, 101) * Mathf.PI; Axis = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            w0x = Noise.Fbm(seed + 11, 0f, 0f, WarpFreq, 2); w0z = Noise.Fbm(seed + 12, 0f, 0f, WarpFreq, 2);
            w1x = Noise.Fbm(seed + 13, 0f, 0f, WarpFreq * 2.7f, 2); w1z = Noise.Fbm(seed + 14, 0f, 0f, WarpFreq * 2.7f, 2);
            outDir = Noise.Hash01(seed, 9, 2, 77) < 0.5f ? Axis : -Axis;
            // the ways out are spread round the floor, away from the outlet's end
            rampA0 = (outDir == Axis ? 0f : Mathf.PI) + Mathf.PI / Mathf.Max(1, shape.waysOut) + (Noise.Hash01(seed, 5, 9, 17) - 0.5f) * 0.6f;
            o0 = Noise.Fbm(seed + 95, 0f, 0f, 1f / 380f, 2);
        }

        static TerrainShape Copy(TerrainShape s) => JsonUtility.FromJson<TerrainShape>(JsonUtility.ToJson(s));
        static float[] Bake(AnimationCurve c)
        {
            var l = new float[LutN];
            for (int k = 0; k < LutN; k++) l[k] = c == null || c.length == 0 ? k / (LutN - 1f) : c.Evaluate(k / (LutN - 1f));
            return l;
        }
        static float Lut(float[] l, float t)
        {
            t = Clamp01(t) * (LutN - 1); int k = (int)t; if (k >= LutN - 1) return l[LutN - 1];
            float f = t - k; return l[k] + (l[k + 1] - l[k]) * f;
        }
        static float Clamp01(float v) => v < 0f ? 0f : v > 1f ? 1f : v;
        static float Smooth(float a, float b, float t) { t = Clamp01((t - a) / (b - a)); return t * t * (3f - 2f * t); }
        static float Lerp(float a, float b, float t) => a + (b - a) * t;

        // the valley frame at (x, z): the point warped by noise (two sizes, zero at the start), then u along the valley, v across
        void Frame(float x, float z, out float px, out float pz, out float u, out float v)
        {
            var s = Shape;
            float wx = (Noise.Fbm(Seed + 11, x, z, WarpFreq, 2) - w0x) * s.floorWobble + (Noise.Fbm(Seed + 13, x, z, WarpFreq * 2.7f, 2) - w1x) * s.floorWobble * 0.5f;
            float wz = (Noise.Fbm(Seed + 12, x, z, WarpFreq, 2) - w0z) * s.floorWobble + (Noise.Fbm(Seed + 14, x, z, WarpFreq * 2.7f, 2) - w1z) * s.floorWobble * 0.5f;
            px = x + wx; pz = z + wz;
            u = px * Axis.x + pz * Axis.y; v = -px * Axis.y + pz * Axis.x;
        }

        // noise around a circle (an angle in, -1..1 out, continuous all the way round); k = how many bumps
        float Ring(int salt, float a, float k) => Noise.Fbm(Seed + salt, Mathf.Cos(a) * k, Mathf.Sin(a) * k, 1f, 2);

        // how gradual the climb out is here: 1 = on a way out (a side valley / ramp that bends as it goes), 0 = a steep wall.
        // Each way out follows a wandering line from the start; it is widest near the floor and narrows to a side valley.
        public float Gentle(float px, float pz)
        {
            var s = Shape; float g = 0f;
            for (int i = 0; i < s.waysOut; i++)
            {
                float c = rampA0 + i * Mathf.PI * 2f / s.waysOut + (Noise.Hash01(Seed, i, 17, 303) - 0.5f) * 0.7f;
                float dx = Mathf.Cos(c) * Axis.x - Mathf.Sin(c) * Axis.y, dz = Mathf.Cos(c) * Axis.y + Mathf.Sin(c) * Axis.x;
                float along = px * dx + pz * dz; if (along < -40f) continue;
                float bend = 240f * Noise.Fbm(Seed + 200 + i, along, 0f, 1f / 380f, 2) * Smooth(40f, 260f, along);
                float lat = Mathf.Abs(-px * dz + pz * dx + bend);
                float half = Lerp(95f, 45f, Smooth(60f, 500f, along)) * (1f + 0.35f * Noise.Fbm(Seed + 220 + i, along, 5f, 1f / 160f, 2));
                g = Mathf.Max(g, (1f - Smooth(half * 0.7f, half * 3.6f, lat)) * (1f - Smooth(900f, 1400f, along)));
            }
            // fans and gentler stretches by noise, so about (1 - wallShare) of the edge climbs gradually
            float t = Lerp(0.95f, 0.5f, Clamp01((1f - s.wallShare) - 0.25f * s.waysOut / 3f) / 0.75f);
            g = Mathf.Max(g, Smooth(t - 0.08f, t + 0.08f, Noise.Fbm(Seed + 23, px, pz, 1f / 260f, 2) * 0.5f + 0.5f));
            return g;
        }

        // the valley-frame distance from the start, scaled so the floor's (uneven) edge is at floorRadius, m
        public float Distance(float x, float z) { Frame(x, z, out float px, out float pz, out float u, out float v); return Norm(px, pz, u, v, out _); }
        float Norm(float px, float pz, float u, float v, out float g)
        {
            var s = Shape;
            float us = u / Mathf.Max(1f, s.floorStretch), d = Mathf.Sqrt(us * us + v * v);
            float a = Mathf.Atan2(v, us);
            g = Gentle(px, pz);
            float edge = (1f + s.floorOutline * Ring(31, a, 1.3f)) * (1f + 0.25f * g); // bays and points; ways out reach further
            return d / Mathf.Max(0.3f, edge);
        }

        // the ground height at (x, z), m above the start
        public float Height(float x, float z)
        {
            var s = Shape;
            Frame(x, z, out float px, out float pz, out float u, out float v);
            float R = Mathf.Max(1f, s.floorRadius);
            float d = Norm(px, pz, u, v, out float gentle);

            float inner = Mathf.Min(d / R, 1f);
            float bowl = s.bowlDepth * inner * inner;
            // the floor: gentle rolls 1-3 m with low soft steps, none right at the start
            // swells and hollows: the noise is centred on half the roll height, so the floor goes both up and down around it
            float rolls = s.rollHeight * Clamp01(Noise.Fbm(Seed + 21, x, z, 1f / Mathf.Max(1f, s.rollSize), 3) * 0.75f + 0.5f) * Smooth(0f, 0.35f * R, d);

            float rate = Lerp(1f, s.rampGentle, gentle);
            float beyond = Mathf.Max(0f, d - R) / Mathf.Max(1f, s.climbRange) * rate;
            // the land generally keeps rising: past the climb range it goes on climbing, slower
            float climbShare = beyond <= 1f ? Lut(climbLut, beyond) : Lut(climbLut, 1f) + 0.4f * (beyond - 1f) / (1f + 0.3f * (beyond - 1f));
            float variety = 1f + s.climbVariety * Noise.Fbm(Seed + 81, x, z, 1f / 900f, 2) * 1.6f;
            float climb = s.climbHeight * climbShare * Mathf.Max(0.35f, variety);
            float wall = Smooth(0f, 0.25f, beyond);            // the mountain's own shapes grow in up the wall
            float grow = 1f + s.reliefGrowth * Mathf.Min(beyond, 2.5f); // ...and keep growing further out

            float h = bowl + rolls + climb;
            if (wall > 0f)
            {
                float e = Clamp01(Noise.Fbm(Seed + 31, x, z, 1f / Mathf.Max(1f, s.erosionSize), 2) * 0.5f + 0.5f);
                // the ridge map: folded noise on a warped plane, so crests and valley lines run long and bend
                float rw = s.ridgeSize * 0.3f, rx = x + Noise.Fbm(Seed + 43, x, z, 1.5f / Mathf.Max(1f, s.ridgeSize), 2) * rw, rz = z + Noise.Fbm(Seed + 44, x, z, 1.5f / Mathf.Max(1f, s.ridgeSize), 2) * rw;
                float r = Clamp01(1f - Mathf.Abs(Noise.Fbm(Seed + 41, rx, rz, 1f / Mathf.Max(1f, s.ridgeSize), 3) * 1.6f));
                float ridge = s.ridgeAmount * s.climbHeight * Lut(ridgeLut, r) * wall * grow;
                float detail = s.detailHeight * Noise.Fbm(Seed + 51, x, z, 1f / Mathf.Max(1f, s.detailSize), 4) * Lut(erosionLut, e) * wall * grow;
                float broad = climb + ridge;
                h = bowl + rolls + broad + detail;

                // pockets: a flat shelf settles the broad height to a step (with a little of the detail left as a roll);
                // a hollow sinks the land
                float pn = Clamp01(Noise.Fbm(Seed + 61, x, z, 1f / Mathf.Max(1f, s.pocketSize), 2) * 0.5f + 0.5f);
                float t0 = Lerp(0.78f, 0.5f, s.pocketFrequency);
                float pm = Smooth(t0, t0 + 0.08f, pn) * wall;
                if (pm > 0f)
                {
                    float tn = Clamp01(Noise.Fbm(Seed + 63, x, z, 0.5f / Mathf.Max(1f, s.pocketSize), 1) * 0.5f + 0.5f);
                    float hollow = Smooth(s.shelfShare - 0.05f, s.shelfShare + 0.05f, tn);
                    float level = Terrace(bowl + broad, s.shelfStep, 6f, 0.05f) + 0.15f * detail;
                    h = Lerp(h, level, pm * (1f - hollow)) - s.pocketDepth * pm * hollow;
                }

                // cliffs: the height pulled into bands (wobbled so the faces are not level lines); ledges keep a little slope.
                // Cliff bands belong to the steep walls: strongest on the first, steep part of the climb, rarer higher up, none on the ways out
                float cn = Clamp01(Noise.Fbm(Seed + 71, x, z, CliffFreq, 2) * 0.5f + 0.5f);
                float cm = Smooth(1f - s.cliffAmount - 0.05f, 1f - s.cliffAmount + 0.1f, cn) * Smooth(0.02f, 0.1f, beyond) * (1f - 0.6f * Smooth(0.3f, 0.7f, beyond)) * (1f - gentle);
                if (cm > 0f && s.cliffStep > 0.5f)
                {
                    float off = Noise.Fbm(Seed + 73, x, z, CliffWobbleFreq, 2) * s.cliffStep * 0.6f;
                    h = Lerp(h, Terrace(h + off, s.cliffStep, s.cliffSharpness, 0.15f) - off, cm);
                }
            }

            // the low outlet: a bending notch out of one end of the valley, its floor just above the floor's rim, rising very slowly
            if (s.outletWidth > 0.5f)
            {
                float along = px * outDir.x + pz * outDir.y;
                if (along > 0f)
                {
                    float lat = -px * outDir.y + pz * outDir.x + 120f * (Noise.Fbm(Seed + 95, along, 0f, 1f / 380f, 2) - o0) * Smooth(0f, R, along);
                    float w = s.outletWidth * (1f + 0.4f * Noise.Fbm(Seed + 97, along, 3f, 1f / 180f, 2));
                    float m = (1f - Smooth(w * 0.5f, w * 3.2f, Mathf.Abs(lat))) * (1f - Smooth(900f, 1500f, along));
                    float hn = s.bowlDepth + 0.6f + 0.006f * Mathf.Max(0f, along - R) + 0.3f * rolls;
                    if (m > 0f && h > hn) h = Lerp(h, hn, m);
                }
            }
            // the start stays the lowest point: nothing sinks below half the bowl's own rise
            return Mathf.Max(h, 0.5f * bowl);
        }

        // a soft terrace: the height pulled into bands of `step` m with faces `sharp` times steeper than the land, ledges keeping
        // `keep` of their slope; continuous (no jumps), so a face is a steep slope the grid can draw
        static float Terrace(float h, float step, float sharp, float keep)
        {
            step = Mathf.Max(0.5f, step);
            float k = h / step, fl = Mathf.Floor(k), fr = k - fl;
            float sh = Clamp01((fr - 0.5f) * sharp + 0.5f);
            return (fl + Lerp(sh * sh * (3f - 2f * sh), fr, keep)) * step;
        }

        // slope in degrees from the height function (pointwise, a 1 m step)
        public float SlopeDeg(float x, float z, float step = 1f)
        {
            float gx = (Height(x + step, z) - Height(x - step, z)) / (2f * step), gz = (Height(x, z + step) - Height(x, z - step)) / (2f * step);
            return Mathf.Atan(Mathf.Sqrt(gx * gx + gz * gz)) * Mathf.Rad2Deg;
        }
        // TERRAIN-1b test layer: loose snow made with the land (0 = the bare grey shape of step 1); none on rock faces
        public float BornSnowM;
        public float BornSnow(GroundKind k) => k == GroundKind.Rock ? 0f : BornSnowM;
        public GroundKind KindFor(float slopeDeg) => slopeDeg >= Shape.rockFromDeg ? GroundKind.Rock : slopeDeg >= Shape.rubbleFromDeg ? GroundKind.Rubble : GroundKind.FrozenSoil;

        // ---- the patch held in one grid (TERRAIN-1: one 0.5 m grid for the 1 km patch; data streaming comes at ~1.5-2 km) ----
        // a grid of the land centred on `centre`, `size` m across: heights from Height, kinds from the grid's own slope. Bare ground
        // (no snow: step 1 is the grey shape). Worker threads, rows in parallel.
        public GroundData Fill(Vector2 centre, float size, float cell)
        {
            int n = Mathf.Max(2, Mathf.RoundToInt(size / cell) + 1);
            var origin = centre - new Vector2((n - 1) * cell * 0.5f, (n - 1) * cell * 0.5f);
            var d = new GroundData(origin, n, n, cell);
            var hs = new float[n * n];
            Parallel.For(0, n, j =>
            {
                float z = origin.y + j * cell;
                for (int i = 0; i < n; i++) hs[j * n + i] = Height(origin.x + i * cell, z);
            });
            Parallel.For(0, n, j =>
            {
                for (int i = 0; i < n; i++)
                {
                    int il = i > 0 ? i - 1 : i, ir = i < n - 1 ? i + 1 : i, jb = j > 0 ? j - 1 : j, jf = j < n - 1 ? j + 1 : j;
                    float gx = (hs[j * n + ir] - hs[j * n + il]) / ((ir - il) * cell), gz = (hs[jf * n + i] - hs[jb * n + i]) / ((jf - jb) * cell);
                    float deg = Mathf.Atan(Mathf.Sqrt(gx * gx + gz * gz)) * Mathf.Rad2Deg;
                    var kd = KindFor(deg); d.SetGenerated(i, j, hs[j * n + i], BornSnow(kd), kd);
                }
            });
            return d;
        }

        // a hash of the land a grid holds (the same seed and shape must give the same land)
        public static ulong HashOf(GroundData d)
        {
            ulong h = 1469598103934665603UL;
            for (int j = 0; j < d.Nz; j += 3) for (int i = 0; i < d.Nx; i += 3)
            {
                h ^= (ulong)Mathf.RoundToInt(d.GroundAt(i, j) * 1000f); h *= 1099511628211UL;
                h ^= (ulong)d.KindAt(i, j); h *= 1099511628211UL;
            }
            return h;
        }
    }
}
