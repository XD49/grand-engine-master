#if LAND_STRICT // LAND-12K-HARD-1: MADE BY tools/land-strict FROM TerrainGen.cs - do not edit. Every float step is rounded to float.
using System.Threading.Tasks;
using GE.Survival.Core;
using GE.Survival.World;
using UnityEngine;

namespace GE.Survival.Terrain
{
    // the landform a point belongs to (TERRAIN-1c); HomeBasin = the low sheltered start area (the director, 14 Dec)
    public enum Landform : byte { HomeBasin = 0, MountainFoot = 1, Cliff = 2, WideValley = 3, NarrowPass = 4 }

    // one point of the land: its height, its landform and the landforms' blend weights there (they add up to 1). Pointwise data,
    // like the height: the dressing (sub-biomes, materials, landmarks) hangs on it later.
    // POINT-1 (Lead 12-15, the item sheet's land facts): what an item spawner reads at a world point: one read-only call, any
    // thread, the hand-built valley and the river net alike
    public enum PointWater : byte { None, River, Creek, Pond, Lake, Oxbow, Beaver }
    public enum BendSide : byte { None, Straight, Inside, Outside }
    public struct PointInfo
    {
        public SubBiome Sub; public float Height, SlopeDeg;
        public float WaterDist;      // signed, m: to the nearest water's edge (negative = in the water, to its edge); +maxWaterM = none that near
        public float WaterSurface;   // the water's surface height at the nearest water (NaN when none)
        public PointWater Water;     // the nearest water's kind (None when none)
        public bool Running;         // a river or creek (else still)
        public BendSide Bend;        // rivers and creeks: the point on the inside or outside of the line's bend here, or straight
        public float BendStrength;   // 0-1 from the line's curvature (1 = a radius of BendRefM or tighter)
        public float StreamSlope;    // rivers and creeks: the bed's fall at the nearest line point, m per m
        public bool Rapids;          // RAPIDS-1: the nearest running water is a rapid (steep, narrow, fast, open: never frozen)
        public float WindExposure;   // the wind's share here (1 = the valley floor's open ground; more with height, less sheltered)
    }
    public struct LandPoint
    {
        public float Height; public Landform Id;
        public SubBiome Sub; // BIOME-1: the valley's sub-biome here (Burned on the wedge land)
        public float Basin, Foot, Cliff, Wide, Pass;
        public float Weight(Landform f) => f == Landform.MountainFoot ? Foot : f == Landform.Cliff ? Cliff : f == Landform.WideValley ? Wide : f == Landform.NarrowPass ? Pass : Basin;
    }

    // TERRAIN-1 step 1c: the ground's height at any point, from the seed and the shape settings only. Pointwise, no map size, no
    // state: any piece of the world can be made on any thread in any order, and two pieces always meet.
    //
    // How a height is made (the start is (0, 0) and is the lowest point; all heights are metres above it):
    //   floor  : a common bowl round the start (its edge wobbled by noise) with gentle swells and hollows
    //   wedges : round the floor the land is split by angle into 4-5 uneven wedges (borders bent by noise and blended wide, so
    //            no straight seam shows); the seed picks the widths and the landform of each:
    //            open mountain foot : a broad bare slope (bodyDeg) with short steeper steps, levelling off high up
    //            cliff face         : a rubble apron, a sheer face in two bands, a rising plateau and a second band further out
    //            wide valley        : a bending floor that widens and narrows, rising slowly, between rolling sides
    //            narrow pass        : a narrow winding floor climbing to a saddle between steep sides
    //   detail : rough noise, each landform taking its own share (the mountain foot stays smooth and bare)
    // Kind: rock above rockFromDeg, rubble above rubbleFromDeg, frozen soil below.
    public sealed class TerrainGen
    {
        public readonly int Seed;
        public readonly TerrainShape Shape;
        public readonly Vector2 Axis;          // the open mountain foot's direction from the start (unit, xz): the camera looks up it
        public Vector2 OutletDir { get; }      // the lowest way out (a valley)
        // the wedges: centre angle (rad, from +x toward +z), half width (rad), landform, direction
        public readonly int Wedges;
        readonly float[] wc, wh; readonly Landform[] wt; readonly Vector2[] wd;
        public float WedgeCentreDeg(int k) => (float)(wc[k] * Mathf.Rad2Deg);
        public float WedgeWidthDeg(int k) => (float)((float)(2f * wh[k]) * Mathf.Rad2Deg);
        public Landform WedgeForm(int k) => wt[k];
        public Vector2 WedgeDir(int k) => wd[k];

        const float TwoPi = Mathf.PI * 2f;

        public TerrainGen(int seed, TerrainShape shape, ValleyMap keptValley = null) // LAND-KEEP-1: a valley already made from this seed and shape
        {
            Seed = seed; Shape = Copy(shape);
            int n = Mathf.Clamp(Shape.wedges, 4, 5); Wedges = n;
            // uneven widths: the widest at least 1.6 x the narrowest, none under 35 deg
            var raw = new float[n];
            for (int k = 0; k < n; k++) raw[k] = (float)(1f + (float)((float)(Shape.wedgeUneven * ((float)((float)(Noise.Hash01(seed, k, 41, 5) * 2f) - 1f))) * 0.8f));
            int big = 0, small = 0; for (int k = 1; k < n; k++) { if (raw[k] > raw[big]) big = k; if (raw[k] < raw[small]) small = k; }
            float want = SM.Lerp(1f, 1.6f, Mathf.Clamp01((float)(Shape.wedgeUneven * 2f)));
            if (big != small && raw[big] < (float)(want * raw[small])) raw[big] = (float)(want * raw[small]);
            float minW = 35f * Mathf.Deg2Rad, sum = 0f; foreach (var r in raw) sum = (float)(sum+(r));
            var width = new float[n]; for (int k = 0; k < n; k++) width[k] = (float)((float)(raw[k] / sum) * TwoPi);
            for (int pass = 0; pass < 4; pass++)
            {
                float over = 0f, freeW = 0f; for (int k = 0; k < n; k++) { if (width[k] < minW) { over = (float)(over+((float)(minW - width[k]))); width[k] = minW; } else freeW = (float)(freeW+((float)(width[k] - minW))); }
                if (over <= 0f) break; for (int k = 0; k < n; k++) if (width[k] > minW) width[k] = (float)(width[k]-((float)((float)(over * ((float)(width[k] - minW))) / Mathf.Max(1e-4f, freeW))));
            }
            // the landforms: a mountain foot, a cliff and a valley always; the rest by the seed, but never a second cliff (at least
            // three wedges lead out on foot)
            var forms = new System.Collections.Generic.List<Landform> { Landform.MountainFoot, Landform.Cliff, Noise.Hash01(seed, 2, 45, 7) < 0.5f ? Landform.WideValley : Landform.NarrowPass };
            var more = new[] { Landform.MountainFoot, Landform.WideValley, Landform.NarrowPass };
            while (forms.Count < n) forms.Add(more[Mathf.Min(2, (int)((float)(Noise.Hash01(seed, forms.Count, 47, 3) * 3f)))]);
            for (int k = n - 1; k > 0; k--) { int j = Mathf.Min(k, (int)((float)(Noise.Hash01(seed, k, 49, 11) * (k + 1)))); (forms[k], forms[j]) = (forms[j], forms[k]); }
            wc = new float[n]; wh = new float[n]; wt = new Landform[n]; wd = new Vector2[n];
            float at = (float)(Noise.Hash01(seed, 1, 43, 9) * TwoPi);
            for (int k = 0; k < n; k++) { wh[k] = (float)(width[k] * 0.5f); wc[k] = Wrap((float)(at + wh[k])); at = (float)(at+(width[k])); wt[k] = forms[k]; wd[k] = new Vector2(Mathf.Cos(wc[k]), Mathf.Sin(wc[k])); }
            int foot = -1, low = -1;
            for (int k = 0; k < n; k++)
            {
                if (wt[k] == Landform.MountainFoot && (foot < 0 || wh[k] > wh[foot])) foot = k;
                if ((wt[k] == Landform.WideValley || wt[k] == Landform.NarrowPass) && (low < 0 || (wt[k] == Landform.WideValley && wt[low] != Landform.WideValley))) low = k;
            }
            Axis = wd[foot]; OutletDir = wd[low];
            o17 = Noise.Fbm(seed + 17, 0f, 0f, 1f / 350f, 2);
            // the home basin: its long lobe points one way, its centre sits toward it, so the start is off centre near the short side
            lobe = (float)(Noise.Hash01(seed, 5, 67, 13) * TwoPi);
            BasinCentre = new Vector2(Mathf.Cos(lobe), Mathf.Sin(lobe)) * Shape.homeBasin.startOffset * Mathf.Max(10f, Shape.homeBasin.meanRadius);
            // BIOME-1: the valley land (the default): its own coarse map; the camera looks up the valley from the pond
            if (Shape.form == LandShape.Valley) { Valley = keptValley ?? new ValleyMap(seed, Shape.valley); Axis = Valley.Up; OutletDir = -Valley.Up; }
        }
        public readonly ValleyMap Valley; // null on the wedge land
        readonly float o17, lobe;
        public readonly Vector2 BasinCentre;

        // the basin rim's distance from the basin centre at bearing phi (rad): long on the lobe side, short opposite, uneven
        public float RimRadius(float phi)
        {
            var b = Shape.homeBasin; float R = Mathf.Max(10f, b.meanRadius);
            // one long lobe plus a few bays and spurs (not round, not an even egg); never closer than about 55% of the radius
            float n = Noise.Fbm(Seed + 31, (float)(Mathf.Cos(phi) * 2.2f), (float)(Mathf.Sin(phi) * 2.2f), 1f, 2);
            return (float)(R * Mathf.Max(0.55f, Mathf.Exp((float)(b.rimIrregularity * ((float)(Mathf.Cos((float)(phi - lobe)) + (float)(1.6f * n)))))));
        }
        // metres past the basin rim (0 inside), and how far in toward the centre (u: 0 centre, 1 rim)
        public float BeyondRim(float x, float z) { Src(ref x, ref z); Basin(x, z, out float beyond, out _); return Back(beyond); }
        void Basin(float x, float z, out float beyond, out float u)
        {
            float qx = (float)(x - BasinCentre.x), qz = (float)(z - BasinCentre.y);
            float rho = (float)(Mathf.Sqrt((float)((float)(qx * qx) + (float)(qz * qz))) + (float)(22f * Noise.Fbm(Seed + 33, x, z, 1f / 80f, 3)));
            float rr = RimRadius(Mathf.Atan2(qz, qx)); u = (float)(Mathf.Max(0f, rho) / rr); beyond = Mathf.Max(0f, (float)(rho - rr));
        }

        static TerrainShape Copy(TerrainShape s) => JsonUtility.FromJson<TerrainShape>(JsonUtility.ToJson(s));
        static float Clamp01(float v) => v < 0f ? 0f : v > 1f ? 1f : v;
        static float Smooth(float a, float b, float t) { t = Clamp01((float)(((float)(t - a)) / ((float)(b - a)))); return (float)((float)(t * t) * ((float)(3f - (float)(2f * t)))); }
        static float Lerp(float a, float b, float t) => (float)(a + (float)(((float)(b - a)) * t));
        static float Wrap(float a) { a = (float)(a%(TwoPi)); if (a > Mathf.PI) a = (float)(a-(TwoPi)); else if (a < -Mathf.PI) a = (float)(a+(TwoPi)); return a; }
        static float Ramp(float t) { t = Clamp01(t); return Lerp(t, (float)((float)(t * t) * ((float)(3f - (float)(2f * t)))), 0.25f); }
        static float Tan(float deg) => Mathf.Tan((float)(Mathf.Clamp(deg, 0f, 85f) * Mathf.Deg2Rad));

        // the distance into the land, scaled so the basin rim is at homeBasin.meanRadius in every direction (under it = in the basin)
        public float Distance(float x, float z) { float r0 = Mathf.Sqrt((float)((float)(x * x) + (float)(z * z))); Src(ref x, ref z); Basin(x, z, out _, out float u); float d = (float)(u * Shape.homeBasin.meanRadius); return Scale == 1f || (KeepFloorM > 0f && r0 <= KeepFloorM) ? d : KeepFloorM > 0f ? (float)(KeepFloorM + (float)(((float)(d - KeepFloorM)) * Scale)) : (float)(d * Scale); }

        // the wedge weights at (x, z) (n of them, adding up to 1); the borders bend by noise and blend over borderWidth m
        void Weights(float x, float z, float r, float[] w)
        {
            var s = Shape; float rr = Mathf.Max(r, 60f);
            // the borders bend: a twist that grows with the distance (the wedges turn as they go out, so no border is a straight
            // ray from the start) plus a wander by the point
            float twist = Twist(r);
            float th = (float)((float)(Mathf.Atan2(z, x) + twist) + (float)((float)(s.borderWarp * ((float)(Noise.Fbm(Seed + 17, x, z, 1f / 350f, 2) - o17))) / rr));
            float bw = (float)(Mathf.Clamp((float)(s.borderWidth / rr), 0.05f, 0.7f) * 0.5f), sum = 0f;
            for (int k = 0; k < Wedges; k++)
            {
                float dl = (float)(Mathf.Abs(Wrap((float)(th - wc[k]))) - wh[k]);
                w[k] = (float)(1f - Smooth(-bw, bw, dl)); sum = (float)(sum+(w[k]));
            }
            if (sum <= 1e-5f) { for (int k = 0; k < Wedges; k++) w[k] = (float)(1f / Wedges); return; }
            for (int k = 0; k < Wedges; k++) w[k] = (float)(w[k]/(sum));
        }

        // wedge k's weight at (x, z) (0..1)
        public float WedgeWeight(float x, float z, int k) { Src(ref x, ref z); var w = wbuf ??= new float[8]; Weights(x, z, Mathf.Sqrt((float)((float)(x * x) + (float)(z * z))), w); return w[k]; }
        float Twist(float r) => (float)((float)(0.9f * Noise.Fbm(Seed + 19, r, 0.5f, 1f / 600f, 2)) * Smooth(0f, 600f, r));
        [System.ThreadStatic] static float[] wbuf;
        // SCALE-1 (director 12-14: "everything 2 times smaller ... no height halve, only horizontal distance"): the land's horizontal
        // sizes x Scale (1, 0.75, 0.5), heights unchanged, so slopes are up to 1 / Scale as steep. The shape is made at x1 and read
        // at (x, z) / Scale; BasinCentre, RimRadius and the wedge directions stay in the x1 frame (inside the generator only)
        public float Scale = 1f;
        // SCALE-2 (Lead 12-14, "x0.5, home floor kept"): within KeepFloorM of the start the land is read at x1 (the home floor keeps
        // its size and flatness); beyond, the distance out is shrunk by Scale (r -> KeepFloorM + (r - KeepFloorM) / Scale at the
        // source), so only the land past the floor is nearer and steeper. 0 = the plain scale everywhere
        public float KeepFloorM = 0f;
        void Src(ref float x, ref float z)
        {
            if (Scale == 1f) return;
            if (KeepFloorM <= 0f) { x = (float)(x/(Scale)); z = (float)(z/(Scale)); return; }
            float r = Mathf.Sqrt((float)((float)(x * x) + (float)(z * z))); if (r <= KeepFloorM) return;
            float k = (float)(((float)(KeepFloorM + (float)(((float)(r - KeepFloorM)) / Scale))) / r); x = (float)(x*(k)); z = (float)(z*(k));
        }
        float Back(float metresAtSource) => (float)(metresAtSource * Scale); // a length out past the floor, back to the land's metres
        // CRASH-REBUILD-1 (Coder 3, the Lead's grant 12-28): the land's height is the bare land shaped by the landmarks' stamps (LandStamps.cs). No stamps = the bare land, bit for bit.
        public LandStamps Stamps;
        /// Where he wakes, world xz, set by the crash's stamp maker (inside LandStamps.Fill). The cold's zero height and the fog's floor are read there. Not set = the start place, as before.
        public Vector2? CrashAt;
        public float BareHeight(float x, float z) => Valley != null ? Valley.Height(x, z) : SampleBare(x, z).Height;
        public float Height(float x, float z) { float h = BareHeight(x, z); return Stamps != null && Stamps.Count > 0 ? Stamps.Apply(x, z, h) : h; }
        // POINT-1: one read: sub-biome, height, slope (1 m steps), the nearest water and its facts, the wind's share. On the old
        // wedge land (no valley) there is no water and no wind share (1)
        public PointInfo Info(float x, float z, float maxWaterM = 64f)
        {
            var p = new PointInfo { Height = Height(x, z), SlopeDeg = SlopeDeg(x, z), WaterDist = maxWaterM, WaterSurface = float.NaN, WindExposure = 1f };
            if (Valley == null) { p.Sub = Sample(x, z).Sub; return p; }
            p.Sub = Valley.Sub(x, z); Valley.WaterNear(x, z, maxWaterM, ref p); Valley.Wind(x, z, out p.WindExposure); return p;
        }
        LandPoint SampleBare(float x, float z) { Src(ref x, ref z); return SampleAt(x, z); }
        public LandPoint Sample(float x, float z) { if (Valley != null) return new LandPoint { Height = Height(x, z), Sub = Valley.Sub(x, z), Basin = 1f }; float wx = x, wz = z; Src(ref x, ref z); var p = SampleAt(x, z); if (Stamps != null && Stamps.Count > 0) p.Height = Stamps.Apply(wx, wz, p.Height); return p; }
        // BIOME-1: open water's level here (GroundData.NoWater when dry): the pond, oxbows and the beaver pond. No snow is born on it.
        public float WaterLevel(float x, float z) => Valley != null ? Valley.WaterLevel(x, z) : GroundData.NoWater;
        public float WaterLevel(float x, float z, out float iceM, out float snowShare) { iceM = 0f; snowShare = 1f; return Valley != null ? Valley.WaterLevel(x, z, out iceM, out snowShare) : GroundData.NoWater; }
        // one generated point: dry ground with its born snow; open water (no snow); or frozen water (ice, its snow on top)
        public void SetPoint(GroundData d, int i, int j, float h, GroundKind kd, float wl, float iceM, float snowShare)
        {
            if (!(wl > h)) { float s = (float)(BornSnow(kd) * snowShare); d.SetGenerated(i, j, h, s, kd); if (BornPackedM > 0f) d.SetGeneratedPacked(i, j, (float)(s * PackedShare)); return; } // snowShare on land: the shore's snow lip
            if (iceM >= GroundData.MinWalkIce) d.SetGenerated(i, j, h, (float)(BornSnow(kd) * snowShare), GroundKind.Ice, iceM); else d.SetGenerated(i, j, h, 0f, kd);
            d.SetWater(i, j, wl);
        }
        LandPoint SampleAt(float x, float z)
        {
            var s = Shape; var w = wbuf ??= new float[8];
            var hbs = s.homeBasin; float r = Mathf.Sqrt((float)((float)(x * x) + (float)(z * z)));
            Basin(x, z, out float beyond, out float u);
            // the basin floor: tilted gently up from the start (the start stays the lowest point), a little bowl toward the rim,
            // swells and hollows (floorUnevenness) that keep it buildable
            // (measured from the start, not the basin centre, so the start stays the lowest point)
            float rs = Mathf.Min((float)(r / Mathf.Max(10f, hbs.meanRadius)), 1f), bowl = (float)((float)(3f * rs) * rs), tilt = (float)(Tan(1.5f) * Mathf.Max(0f, (float)(r - beyond)));
            float rolls = (float)((float)(hbs.floorUnevenness * Clamp01((float)((float)(Noise.Fbm(Seed + 21, x, z, 1f / 90f, 3) * 0.75f) + 0.5f))) * Smooth(0f, 30f, r));
            float basinW = (float)(1f - Smooth(0f, 40f, beyond));
            Weights(x, z, r, w);
            float rise = 0f, rough = 0f; var lp = new LandPoint();
            // the landforms are laid out in the wedges' turned frame (a valley turns with its wedge)
            float tw = Twist(r), ct = Mathf.Cos(tw), stw = Mathf.Sin(tw), xr = (float)((float)(x * ct) - (float)(z * stw)), zr = (float)((float)(x * stw) + (float)(z * ct)); // turned by +twist, as Weights turns the angle
            for (int k = 0; k < Wedges; k++)
            {
                if (w[k] < 1e-4f) continue;
                rise = (float)(rise+((float)(w[k] * Rise(k, x, z, xr, zr, beyond, Mathf.Max(30f, (float)(r - beyond)), out float rk)))); rough = (float)(rough+((float)(w[k] * rk)));
                float wk = (float)(w[k] * ((float)(1f - basinW)));
                switch (wt[k]) { case Landform.MountainFoot: lp.Foot = (float)(lp.Foot+(wk)); break; case Landform.Cliff: lp.Cliff = (float)(lp.Cliff+(wk)); break; case Landform.WideValley: lp.Wide = (float)(lp.Wide+(wk)); break; default: lp.Pass = (float)(lp.Pass+(wk)); break; }
            }
            lp.Basin = basinW;
            rough = Lerp(0.3f, rough, Smooth(0f, 40f, beyond));
            float detail = (float)((float)((float)(s.detailHeight * Noise.Fbm(Seed + 51, x, z, (float)(1f / Mathf.Max(1f, s.detailSize)), 4)) * rough) * Smooth(0f, 60f, beyond));
            // the start stays the lowest point: nothing sinks below half the bowl's own rise
            lp.Height = Mathf.Max((float)((float)((float)((float)(bowl + tilt) + rolls) + rise) + detail), (float)(0.5f * bowl));
            float best = lp.Foot; lp.Id = Landform.MountainFoot;
            if (lp.Cliff > best) { best = lp.Cliff; lp.Id = Landform.Cliff; }
            if (lp.Wide > best) { best = lp.Wide; lp.Id = Landform.WideValley; }
            if (lp.Pass > best) { lp.Id = Landform.NarrowPass; }
            if (lp.Basin >= best && lp.Basin >= lp.Cliff && lp.Basin >= lp.Wide && lp.Basin >= lp.Pass) lp.Id = Landform.HomeBasin;
            return lp;
        }

        // the rise of wedge k's landform over the floor at (x, z); rough = its share of the rough detail
        float Rise(int k, float x, float z, float xr, float zr, float beyond, float R, out float rough)
        {
            var s = Shape; var dir = wd[k];
            float along = (float)((float)(xr * dir.x) + (float)(zr * dir.y)), perp = (float)((float)(-xr * dir.y) + (float)(zr * dir.x));
            switch (wt[k])
            {
                case Landform.MountainFoot:
                {
                    var f = s.mountainFoot; rough = 0.2f;
                    float H = Mathf.Max(20f, f.topHeight);
                    // steeper and gentler stretches as it goes (never one even ramp)
                    float t = (float)(Tan(f.bodyDeg) * ((float)(1f + (float)(0.3f * Noise.Fbm(Seed + 101 + k, x, z, 1f / 420f, 2)))));
                    // the body slope held until near the top, then levelling off (a soft cap, not an early fade)
                    // and it starts flat: the slope grows from 0 at the rim to the body slope over climbFrom m (the director's climb curve)
                    float B = Mathf.Max(1f, f.climbFrom), sg = Mathf.Min((float)(beyond / B), 1f), gb = beyond < B ? (float)((float)((float)(0.5f * beyond) * beyond) / B) : (float)(beyond - (float)(0.5f * B));
                    float lin = (float)(t * gb), q = (float)(lin / H), q4 = (float)((float)((float)(q * q) * q) * q), e = (float)(1f / Mathf.Pow((float)(1f + q4), 1.25f)), h = (float)(lin / Mathf.Pow((float)(1f + q4), 0.25f));
                    // broad low ribs across the slope (low: they must not tip the steps over 30 deg)
                    h = (float)(h+((float)((float)(1f * Noise.Fbm(Seed + 103 + k, x, z, 1f / 170f, 2)) * Smooth(0f, 50f, beyond))));
                    // steps: a few per 500 m up the slope, each a band 5-12 m long at about stepDeg, with easier ground between
                    // (the steps' rise is taken back evenly over the rest, so the mean stays the body slope); each step spans
                    // only part of the slope's width, so some can be walked round
                    if (f.stepsPer500 > 0f)
                    {
                        float P = (float)(500f / f.stepsPer500), b2 = (float)(beyond + (float)(15f * Noise.Fbm(Seed + 107 + k, x, z, 1f / 450f, 2)));
                        int c = Mathf.FloorToInt((float)(b2 / P)); float u = (float)(b2 - (float)(c * P));
                        float L = Mathf.Clamp((float)(f.stepLength * ((float)(0.55f + (float)(0.9f * Noise.Hash01(Seed, c, k, 61))))), 5f, Mathf.Min(12f, (float)(0.5f * P)));
                        // each row of steps is cut along the contour into short pieces (stepWidth, 20-60 m), staggered up and
                        // down the slope, each its own height, some left out; the ends taper so a piece has no side wall
                        float S = Mathf.Max(20f, (float)(f.stepWidth * ((float)(0.65f + (float)(0.7f * Noise.Hash01(Seed, c, k, 65)))))), pv = (float)((float)(perp + (float)(20f * Noise.Fbm(Seed + 109 + k, x, z, 1f / 90f, 2))) + (float)(997f * c));
                        int j = Mathf.FloorToInt((float)(pv / S)); float v = (float)(pv - (float)(j * S));
                        if (Noise.Hash01(Seed, c * 131 + j, k, 67) < f.stepCover)
                        {
                            float o = (float)(P * ((float)(0.2f + (float)(0.5f * Noise.Hash01(Seed, c * 131 + j, k, 63))))), tall = (float)(0.8f + (float)(0.2f * Noise.Hash01(Seed, c * 131 + j, k, 69)));
                            float room = (float)(Tan(f.stepDeg) - (float)((float)(t * sg) * e));
                            float dh = (float)(tall * Mathf.Max(0f, (float)(room / ((float)((float)(1.125f / L) - (float)(1f / P))))));
                            // the ends taper slowly enough to stay under about 20 deg across the slope
                            float taper = Mathf.Clamp((float)(4.2f * dh), 8f, (float)(0.45f * S)), win = (float)(Smooth(0f, taper, v) * Smooth(0f, taper, (float)(S - v)));
                            h = (float)(h+((float)((float)((float)((float)(win * e) * Smooth(20f, 60f, beyond)) * dh) * ((float)(Ramp((float)(((float)(u - o)) / L)) - (float)(u / P))))));
                        }
                    }
                    return h;
                }
                case Landform.Cliff:
                {
                    var c = s.cliffFace; rough = 1f;
                    float fh = (float)(Mathf.Max(5f, c.faceHeight) * ((float)(0.7f + (float)(0.6f * Clamp01((float)((float)(Noise.Fbm(Seed + 111 + k, x, z, 1f / 260f, 2) * 0.5f) + 0.5f))))));
                    float F = Mathf.Max(5f, (float)(c.apronWidth + (float)(c.faceFrom * ((float)(1f + (float)(0.5f * Noise.Fbm(Seed + 113 + k, x, z, 1f / 300f, 2)))))));
                    // the rubble apron: a talus slope steepening to the face's foot, lumpy
                    float ap = Mathf.Min((float)(0.3f * F), (float)(0.25f * fh)), u0 = Clamp01((float)(beyond / F));
                    float h = (float)((float)((float)(ap * u0) * u0) + (float)((float)((float)(1.2f * Noise.Fbm(Seed + 115 + k, x, z, 1f / 9f, 2)) * Smooth(0f, 10f, beyond)) * ((float)(1f - Smooth(F, (float)(F + 8f), beyond)))));
                    // one tall face: a straight steep wall with only small rounding at its foot and lip (a smooth ramp reads as
                    // a mound); its top edge broken by a few notches and buttresses
                    float run = (float)(fh / Tan(c.faceDeg)), u = (float)(((float)(beyond - F)) / Mathf.Max(1f, run));
                    h = (float)(h+((float)(fh * Ramp(u))));
                    // above: a plateau that keeps rising gently, uneven
                    float top = (float)((float)(beyond - F) - run);
                    if (top > 0f) h = (float)(h+((float)((float)(Tan(4f) * top) + (float)((float)(10f * Noise.Fbm(Seed + 117 + k, x, z, 1f / 200f, 2)) * Smooth(0f, 60f, top)))));
                    return h;
                }
                default:
                {
                    bool wide = wt[k] == Landform.WideValley;
                    float width = wide ? s.wideValley.width : s.narrowPass.width, side = wide ? s.wideValley.sideHeight : s.narrowPass.sideHeight;
                    float a = Mathf.Max(0f, along);
                    // the floor line bends, never so far that it leaves its own wedge
                    float wander = wide ? s.wideValley.wander : Mathf.Min(90f, s.wideValley.wander);
                    float bend = (float)((float)((float)(Mathf.Min(wander, (float)((float)(0.35f * wh[k]) * a)) * Noise.Fbm(Seed + 121 + k, a, 7f, 1f / 520f, 2)) * Smooth((float)(R * 0.5f), (float)(R * 2.5f), a)) * 1.6f);
                    float lat = Mathf.Abs((float)(perp + bend));
                    // it widens and narrows as it goes (wider at the mouth)
                    float hw = (float)((float)((float)(0.5f * width) * ((float)(1f + (float)(0.45f * Noise.Fbm(Seed + 123 + k, a, 3f, 1f / 380f, 2))))) * Lerp(1.4f, 1f, Smooth(R, (float)(R + 300f), a)));
                    float a1 = Mathf.Max(0f, (float)(a - R)), floorH;
                    if (wide) floorH = (float)((float)(Tan(s.wideValley.floorDeg) * a1) + (float)((float)(3f * Noise.Fbm(Seed + 127 + k, x, z, 1f / 140f, 2)) * Smooth(0f, 80f, a1)));
                    else
                    {
                        float g = Tan(s.narrowPass.floorDeg), sa = Mathf.Max(50f, s.narrowPass.saddleAt);
                        floorH = a1 <= sa ? (float)(g * a1) : Mathf.Max((float)((float)(0.5f * g) * sa), (float)((float)(g * sa) - (float)((float)(0.5f * g) * ((float)(a1 - sa)))));
                    }
                    // the sides: rising from the floor's edge (none on the common floor), rolling along, steeper for a pass
                    float e = Mathf.Max(0f, Mathf.Min((float)(lat - hw), beyond)); e = (float)((float)(e * e) / ((float)(e + 15f)));
                    float steep = Tan(wide ? 24f : 36f);
                    float sideH = (float)(side * ((float)(0.7f + (float)(0.6f * Clamp01((float)((float)(Noise.Fbm(Seed + 125 + k, x, z, 1f / 300f, 2) * 0.5f) + 0.5f))))));
                    float flank = (float)(sideH * ((float)(1f - Mathf.Exp((float)((float)(-e * steep) / Mathf.Max(10f, sideH))))));
                    rough = Lerp(0.25f, wide ? 0.7f : 1f, Smooth(0f, 25f, e));
                    return (float)((float)(floorH * Smooth(0f, 1f, (float)(a1 / 40f))) + flank);
                }
            }
        }

        // a soft terrace: the height pulled into bands of `step` m with faces `sharp` times steeper than the land, ledges keeping
        // `keep` of their slope; continuous (no jumps), so a face is a steep slope the grid can draw
        static float Terrace(float h, float step, float sharp, float keep)
        {
            step = Mathf.Max(0.5f, step);
            float k = (float)(h / step), fl = Mathf.Floor(k), fr = (float)(k - fl);
            float sh = Clamp01((float)((float)(((float)(fr - 0.5f)) * sharp) + 0.5f));
            return (float)(((float)(fl + Lerp((float)((float)(sh * sh) * ((float)(3f - (float)(2f * sh)))), fr, keep))) * step);
        }

        // slope in degrees from the height function (pointwise, a 1 m step)
        public float SlopeDeg(float x, float z, float step = 1f)
        {
            float gx = (float)(((float)(Height((float)(x + step), z) - Height((float)(x - step), z))) / ((float)(2f * step))), gz = (float)(((float)(Height(x, (float)(z + step)) - Height(x, (float)(z - step)))) / ((float)(2f * step)));
            return (float)(Mathf.Atan(Mathf.Sqrt((float)((float)(gx * gx) + (float)(gz * gz)))) * Mathf.Rad2Deg);
        }
        // TERRAIN-1b test layer: loose snow made with the land (0 = the bare grey shape of step 1); none on rock faces
        public float BornSnowM;
        public float BornPackedM; // SNOW-N1 (Lead 12-17): the crust under the loose, m (Night1's make-up); a shore's thinner snow keeps the same share
        public float PackedShare => BornSnowM > 0f ? Mathf.Clamp01((float)(BornPackedM / BornSnowM)) : 0f;
        public float BornSnow(GroundKind k) => k == GroundKind.Rock ? 0f : BornSnowM;
        public GroundKind KindFor(float slopeDeg) => slopeDeg >= Shape.rockFromDeg ? GroundKind.Rock : slopeDeg >= Shape.rubbleFromDeg ? GroundKind.Rubble : GroundKind.FrozenSoil;

        // ---- the patch held in one grid (TERRAIN-1: one 0.5 m grid for the 1 km patch; data streaming comes at ~1.5-2 km) ----
        // a grid of the land centred on `centre`, `size` m across: heights from Height, kinds from the grid's own slope. Bare ground
        // (no snow: step 1 is the grey shape). Worker threads, rows in parallel.
        public GroundData Fill(Vector2 centre, float size, float cell)
        {
            int n = Mathf.Max(2, Mathf.RoundToInt((float)(size / cell)) + 1);
            var origin = centre - new Vector2((float)((float)((n - 1) * cell) * 0.5f), (float)((float)((n - 1) * cell) * 0.5f));
            var d = new GroundData(origin, n, n, cell);
            var hs = new float[n * n];
            Parallel.For(0, n, j =>
            {
                float z = (float)(origin.y + (float)(j * cell));
                for (int i = 0; i < n; i++) hs[j * n + i] = Height((float)(origin.x + (float)(i * cell)), z);
            });
            Parallel.For(0, n, j =>
            {
                for (int i = 0; i < n; i++)
                {
                    int il = i > 0 ? i - 1 : i, ir = i < n - 1 ? i + 1 : i, jb = j > 0 ? j - 1 : j, jf = j < n - 1 ? j + 1 : j;
                    float gx = (float)(((float)(hs[j * n + ir] - hs[j * n + il])) / ((float)((ir - il) * cell))), gz = (float)(((float)(hs[jf * n + i] - hs[jb * n + i])) / ((float)((jf - jb) * cell)));
                    float deg = (float)(Mathf.Atan(Mathf.Sqrt((float)((float)(gx * gx) + (float)(gz * gz)))) * Mathf.Rad2Deg);
                    var kd = KindFor(deg); float wl = WaterLevel((float)(origin.x + (float)(i * cell)), (float)(origin.y + (float)(j * cell)), out float iceM, out float snowSh);
                    SetPoint(d, i, j, hs[j * n + i], kd, wl, iceM, snowSh);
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
                h ^= (ulong)Mathf.RoundToInt((float)(d.GroundAt(i, j) * 1000f)); h *= 1099511628211UL;
                h ^= (ulong)d.KindAt(i, j); h *= 1099511628211UL;
            }
            return h;
        }
    }
}
#endif
