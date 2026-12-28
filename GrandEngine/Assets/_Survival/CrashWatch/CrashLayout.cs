using System.Collections.Generic;
using GE.Survival.Terrain;
using UnityEngine;

namespace GE.Survival.CrashWatch
{
    // CRASH-REBUILD-1 step 3 (HULL-METHOD-1 A2 to A4). THE CRASH'S LAYOUT, made from the seed, the bare land and the snow's wind, before the land is built:
    // which pieces, where, which turn; the fire places; where he wakes; and the stamps the crash cuts into the land.
    // Everything is laid in the WIND's frame, never to north, so every seed gives the walk he locked on seed 1: outward into the wind, home with it at his back.
    // Nothing here makes an object. The rig lays the pieces from this, once, and nothing after it moves a piece.
    public sealed class CrashLayout
    {
        // The rule's numbers. Seed 1's values as played are the stand-ins. The director's three open answers are each ONE number or rule here.
        public static class R
        {
            public static string WakeHull = "Hauler_Nose";   // OPEN ANSWER 2: is the wake hull always the nose? One rule: this name.
            public static float FarFireM = 127f;             // OPEN ANSWER 1: the far fire, m from his place up the slide. 0 = no far fire.
            public static float FireOffBankM = 0.5f;         // OPEN ANSWER 3: every fire keeps this clear of a bank's foot (the three fires moved by half a metre).
            // LAYER 3 (director 12-28: every seed a different wreck; only the wake place and the items beside it stay). Each range is a stand-in, both ends named.
            public static float SlideOffWindLoDeg = 10f, SlideOffWindHiDeg = 40f; // the slide heads this far off where the wind blows to, either side, by seed (played seed 1 was 25 clockwise)
            public static float HullGapNearLoM = 28f, HullGapNearHiM = 46f;       // the wake hull to the next hull, m up the slide (was 36)
            public static float HullGapFarLoM = 36f, HullGapFarHiM = 58f;         // that hull to the far hull (was 48)
            public static float BendLoDeg = 18f, BendHiDeg = 40f, BendOverM = 100f; // a curved line bends this much over BendOverM, either way; it starts 10 m up from the wake hull
            public static float FanSideLoM = 7f, FanSideHiM = 15f, FanTurnLoDeg = 15f, FanTurnHiDeg = 40f; // a broken line: the two hulls off the line on opposite sides, each turned
            public static float HullTurnDeg = 10f, TailTurnDeg = 30f;             // on a straight or curved line: the mid body turns up to this, the tail up to this, either way
            public static float ScatterAlongLoM = 10f, ScatterPastFarM = 28f;     // the five small pieces lie from this far up the slide to this far past the far hull
            public static float ScatterSideLoM = 9f, ScatterSideHiM = 26f;        // and this far off the line, either side; any turn
            public static float PieceGapM = 2f, HullClearM = 3f, KernelClearM = 3f; // GUARDS: room between small pieces; clear ground all round a walk-in hull (its doors); room round the wake place's fires and pile
            public static float TurnStepDeg = 10f, TurnCostPerDeg = 0.05f;        // the site search may also turn the slide inside the range above; each degree off the seed's own angle costs this much unevenness
            public static float WakeDownwindM = 18.3f, WakeLeftM = 35.0f; // his place against the start site, in the wind's frame (seed 1 as played)
            public static float NearFireM = 5f, NearFireDeg = -5f, SecondFireM = 14f, SecondFireDeg = 20f; // from the wake hull's open edge; degrees clockwise of up the slide
            public static float PileUpM = 0.5f, PileLeftM = 2.5f; // the wood pile, from the open edge
            public static float GougeDeepM = 0.5f, GougeRimM = 2.5f, BankHighM = 1.0f, BankRimM = 3.0f, NoseBankHighM = 2.0f, NoseBankRimM = 5.5f, BedRimM = 3f;
            public static float SinkM = 0.25f;               // every walk-in hull, inside Art's limits (10 to 40 cm; Mid 35)
            public static float WaterMarginM = 10f;          // STAND-IN: the whole outline of the crash (pieces, shaped land, the fires and pile at the hull) keeps this far from any water
            public static float TiltShare = 0.7f;            // a hull leans with the land up to this share of Art's limit
        }
        public sealed class Put
        {
            public string Name; public CrashPieces.Facts F; public Vector2 At; public float Yaw, Sink, PivotY, PitchDeg; public bool Wake, WalkIn; public float S, SideM, TurnDeg; // S: m up the line; SideM: m right of it; TurnDeg: off the line's heading there
            public Vector3 BedA, BedB; public Vector2 Axis; // the bed it stands on (walk-in hulls and the hull slice): its two ends with their heights, and its long axis
            public Vector2 W(Vector3 local) => F.World(local, At, Yaw);
            public Vector2 Fwd => F.World(F.Slide, Vector2.zero, Yaw).normalized;
            public Vector2 Centre { get { var f = Fwd; return At + f * ((F.AlongLo + F.AlongHi) * 0.5f) + new Vector2(f.y, -f.x) * ((F.AcrossLo + F.AcrossHi) * 0.5f); } }
            public float Rad => 0.5f * Mathf.Sqrt((F.AlongHi - F.AlongLo) * (F.AlongHi - F.AlongLo) + (F.AcrossHi - F.AcrossLo) * (F.AcrossHi - F.AcrossLo));
            public Vector2 Corner(int e) { var f = Fwd; return At + f * (e < 2 ? F.AlongLo : F.AlongHi) + new Vector2(f.y, -f.x) * (e % 2 == 0 ? F.AcrossLo : F.AcrossHi); }
            public bool Inside(Vector2 p, float margin) { var d = p - At; var f = Fwd; var r = new Vector2(f.y, -f.x); float a = Vector2.Dot(d, f), c = Vector2.Dot(d, r); return a > F.AlongLo - margin && a < F.AlongHi + margin && c > F.AcrossLo - margin && c < F.AcrossHi + margin; }
        }
        public struct FirePlace { public string Kind; public Vector2 At; public float MovedM; }
        // what the seed rolled: the slide's angle off the wind, the line's shape (0 straight, 1 curved, 2 broken fan), its bend, the two gaps, which hull lies far
        public float OffWindDeg = float.NaN, RolledOffWindDeg, BendDeg, Gap1, Gap2, NearS, FarS; public int Shape; public string NearHull, FarHull;
        public int Seed; public float WindToward, SlideDeg; public Vector2 Site, Up, Slide, UpSlide, RightUp, Stand, HullFire, OpenEdge, Pile; public float ShiftUpM, ShiftRightM;
        public readonly List<Put> Puts = new List<Put>(); public readonly List<FirePlace> Fires = new List<FirePlace>(); public readonly List<LandStamp> Stamps = new List<LandStamp>(); public readonly List<string> Notes = new List<string>();
        public readonly List<(Vector2 a, Vector2 b, float foot)> Banks = new List<(Vector2, Vector2, float)>();
        public Put WakePut; public bool Ok = true;
        public static CrashLayout Current;

        public static Vector2 Dir(float bearingDeg) => new Vector2(Mathf.Sin(bearingDeg * Mathf.Deg2Rad), Mathf.Cos(bearingDeg * Mathf.Deg2Rad));
        public static float Bearing(Vector2 d) => Mathf.Repeat(Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg, 360f);
        static float H01(int seed, int k, int salt) { uint h = (uint)(seed * 73856093) ^ (uint)(k * 19349663) ^ (uint)(salt * 83492791); h ^= h >> 13; h *= 0x5bd1e995u; h ^= h >> 15; return (h & 0xFFFFFF) / 16777216f; }
        static float Jit(int seed, int k, int salt, float m) => (H01(seed, k, salt) * 2f - 1f) * m;
        static float Sgn(int seed, int k, int salt) => H01(seed, k, salt) < 0.5f ? -1f : 1f;
        public static float RollOffWind(int seed) => Sgn(seed, 40, 8) * Mathf.Lerp(R.SlideOffWindLoDeg, R.SlideOffWindHiDeg, H01(seed, 40, 9));
        // the line the aircraft slid along, s m up from the wake hull's pivot: straight through the wake place, bending only from 10 m up
        public Vector2 PathAt(float s, out Vector2 dir)
        {
            var o = WakePut.At; const float s0 = 10f; dir = UpSlide;
            if (BendDeg == 0f || s <= s0) return o + UpSlide * s;
            float ub = Bearing(UpSlide), t = s0; var p = o + UpSlide * s0;
            while (t < s) { float step = Mathf.Min(1f, s - t); p += Dir(ub + BendDeg * ((t + step * 0.5f - s0) / R.BendOverM)) * step; t += step; }
            dir = Dir(ub + BendDeg * ((s - s0) / R.BendOverM)); return p;
        }
        public Vector2 PathAt(float s, float right) { var p = PathAt(s, out var d); return p + new Vector2(d.y, -d.x) * right; }

        // The snow's wind at the start, from the BARE land: the same reading as the camp's land side (Camp/CampRig.Land), which sets the snow's wind.
        // The wind blows FROM the land side: the best dry, walkable run out from the start site, smoothed over its neighbours.
        public static float WindTowardDeg(TerrainGen g, Vector3 site, int bearings = 36, float lookM = 160f, float steepDeg = 25f)
        {
            int nb = Mathf.Max(8, bearings); var reach = new float[nb];
            for (int b = 0; b < nb; b++)
            {
                float a = b * 2f * Mathf.PI / nb; var d = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)); var prev = site; float r = 0f;
                for (float m = 2f; m <= lookM; m += 2f)
                {
                    var p = site + d * m; bool wet = g.WaterLevel(p.x, p.z) > g.BareHeight(p.x, p.z) + 0.05f;
                    float dd = Vector2.Distance(new Vector2(prev.x, prev.z), new Vector2(p.x, p.z)); bool steep = dd > 0.01f && Mathf.Atan2(Mathf.Abs(g.BareHeight(p.x, p.z) - g.BareHeight(prev.x, prev.z)), dd) * Mathf.Rad2Deg > steepDeg;
                    if (wet || steep) break; r = m; prev = p;
                }
                reach[b] = r;
            }
            int best = 0; float bs = -1f;
            for (int b = 0; b < nb; b++) { float s = reach[b] * 2f + reach[(b + 1) % nb] + reach[(b + nb - 1) % nb]; if (s > bs) { bs = s; best = b; } }
            return Mathf.Repeat(best * 360f / nb + 180f, 360f);
        }

        // Where the crash lies. Its turn is the wind's, so on rough or wet land the whole site moves instead: the unmoved place when it is dry and even enough, else the most even dry place within SearchM.
        public const float SearchM = 60f, SearchStepM = 10f, EvenEnoughM = 9f; public float RoughM;
        public static CrashLayout Make(TerrainGen g, Vector3 site, float windToward, float searchM = SearchM)
        {
            CrashLayout best = null; float bestCost = float.MaxValue; int n = Mathf.RoundToInt(searchM / SearchStepM);
            float roll = RollOffWind(g.Seed); var turns = new List<float> { roll };
            for (float a = R.SlideOffWindLoDeg; a <= R.SlideOffWindHiDeg + 0.01f; a += R.TurnStepDeg) { if (Mathf.Abs(a - roll) > 1f) turns.Add(a); if (Mathf.Abs(-a - roll) > 1f) turns.Add(-a); }
            CrashLayout Try(float up, float right, float turn) => Plan(g, site, windToward, up, right, turn);
            var first = Try(0f, 0f, roll); float leastRough = float.MaxValue;
            if (!first.Ok || first.RoughM <= EvenEnoughM) best = first;
            else
            {
                // EVENNESS BEFORE NEARNESS (Lead 12-28): only a place that is dry by the true shape AND even enough is taken; among those, the least uneven, with a small cost for moving and for turning off the seed's own angle
                for (int j = -n; j <= n; j++) for (int i = -n; i <= n; i++)
                {
                    float up = j * SearchStepM, right = i * SearchStepM, far = Mathf.Sqrt(up * up + right * right); if (far > searchM + 0.5f) continue;
                    foreach (float turn in turns)
                    {
                        var l = (i == 0 && j == 0 && turn == roll) ? first : Try(up, right, turn); if (l.RoughM < leastRough) leastRough = l.RoughM; if (l.RoughM > EvenEnoughM) continue;
                        float cost = l.RoughM + 0.05f * far + R.TurnCostPerDeg * Mathf.Abs(turn - roll); if (cost < bestCost) { bestCost = cost; best = l; }
                    }
                }
                if (best == null) { best = first; best.Ok = false; best.Notes.Add($"REFUSED: no place within {searchM:0} m of the start is both {R.WaterMarginM:0} m clear of water and even enough ({EvenEnoughM:0} m); {(leastRough == float.MaxValue ? "no place there is clear of water at all" : $"the least uneven place clear of water there has {leastRough:0.0} m")}"); }
            }
            return best.Finish(g);
        }
        public CrashLayout Finish(TerrainGen g) { Cut(g); Check(g); if (WakePut != null) ShapeToWaterM = ShapeToWater(g); return this; }
        // for the report only: the smallest search limit (in 10 m steps, up to maxM) at which a place is found, and that place
        public static float NeededLimit(TerrainGen g, Vector3 site, float windToward, float maxM, out CrashLayout found)
        {
            found = null; float roll = RollOffWind(g.Seed); var turns = new List<float> { roll };
            for (float a = R.SlideOffWindLoDeg; a <= R.SlideOffWindHiDeg + 0.01f; a += R.TurnStepDeg) { if (Mathf.Abs(a - roll) > 1f) turns.Add(a); if (Mathf.Abs(-a - roll) > 1f) turns.Add(-a); }
            for (float lim = SearchM + SearchStepM; lim <= maxM + 0.5f; lim += SearchStepM)
            {
                int n = Mathf.RoundToInt(lim / SearchStepM); float bestCost = float.MaxValue;
                for (int j = -n; j <= n; j++) for (int i = -n; i <= n; i++)
                {
                    float up = j * SearchStepM, right = i * SearchStepM, far = Mathf.Sqrt(up * up + right * right); if (far > lim + 0.5f || far <= lim - SearchStepM + 0.5f) continue; // only the new ring
                    foreach (float turn in turns) { var l = Plan(g, site, windToward, up, right, turn); if (l.RoughM > EvenEnoughM) continue; float cost = l.RoughM + R.TurnCostPerDeg * Mathf.Abs(turn - roll); if (cost < bestCost) { bestCost = cost; found = l; } }
                }
                if (found != null) return lim;
            }
            return -1f;
        }
        // one candidate place: the pieces and fires placed, the stamps and fire moves worked out WITHOUT touching the land, so its true outline is known before anything is cut
        static CrashLayout Plan(TerrainGen g, Vector3 site, float windToward, float up, float right, float offWind, bool measure = false)
        {
            var l = new CrashLayout { Seed = g.Seed, WindToward = windToward, Site = new Vector2(site.x, site.z), ShiftUpM = up, ShiftRightM = right, OffWindDeg = offWind, RolledOffWindDeg = RollOffWind(g.Seed) };
            bool dry = l.Place(g);
            if (l.Ok && l.WakePut != null)
            {
                if (!dry && !measure) { l.RoughM = float.MaxValue; return l; } // a piece or fire already stands in water: nothing more to work out
                int notes = l.Notes.Count; l.planOnly = true; l.Cut(g); l.planOnly = false; l.MoveFires(); l.Outline(); if (measure) l.ShapeToWaterM = l.ShapeToWater(g);
                dry = dry && l.ShapeDry(g);
                if (!measure) { l.Stamps.Clear(); l.Banks.Clear(); } l.Notes.RemoveRange(notes, l.Notes.Count - notes); // a measured layout (the maps' old place) keeps its stamps to be drawn; it is never cut into the land
            }
            l.RoughM = dry && l.Ok ? l.Rough(g) : float.MaxValue; return l;
        }
        // the crash at the start site with no move, not cut into the land: what the search began from (the layer maps draw it as the old place)
        public static CrashLayout Unmoved(TerrainGen g, Vector3 site, float windToward) => Plan(g, site, windToward, 0f, 0f, RollOffWind(g.Seed), true);
        // The site in the slide's frame, from the wake hull's pivot (A = m up the slide, C = m right of it). Box = the eight pieces + 5 m (the first outline).
        // Out = what the crash really takes up: the pieces, every stamp out to the end of its rim, the hull fire, the two near fires and the pile (1 m each). The far fire and the middle ring are outside it.
        public float BoxA0, BoxA1, BoxC0, BoxC1, OutA0, OutA1, OutC0, OutC1; bool planOnly;
        public Vector2 InFrame(Vector2 w) { var d = w - WakePut.At; return new Vector2(Vector2.Dot(d, UpSlide), Vector2.Dot(d, RightUp)); }
        public Vector2 FromFrame(float a, float c) => WakePut.At + UpSlide * a + RightUp * c;
        void Grow(Vector2 w, float r) { var q = InFrame(w); OutA0 = Mathf.Min(OutA0, q.x - r); OutA1 = Mathf.Max(OutA1, q.x + r); OutC0 = Mathf.Min(OutC0, q.y - r); OutC1 = Mathf.Max(OutC1, q.y + r); }
        void Outline()
        {
            OutA0 = OutC0 = float.MaxValue; OutA1 = OutC1 = float.MinValue;
            foreach (var p in Puts) for (int e = 0; e < 4; e++) Grow(p.Corner(e), 0f);
            BoxA0 = OutA0 - 5f; BoxA1 = OutA1 + 5f; BoxC0 = OutC0 - 5f; BoxC1 = OutC1 + 5f;
            foreach (var s in Stamps) { float r = s.HalfWidth + Mathf.Max(s.Rim, 0f); Grow(s.A, r); Grow(s.B, r); }
            foreach (var f in Fires) if (f.Kind == "hull" || f.Kind == "near" || f.Kind == "second") Grow(f.At, 1f);
            Grow(Pile, 1f);
        }
        // THE TRUE SHAPE (Lead 12-28): how far a point is from what the crash really takes up: each piece's box, each stamp to the end of its rim, the wake place's fires and pile (1 m each). Under 0 = inside.
        public float ShapeDist(Vector2 w)
        {
            float best = float.MaxValue;
            foreach (var s in Stamps) best = Mathf.Min(best, SegDist(w, s.A, s.B) - s.HalfWidth - Mathf.Max(s.Rim, 0f));
            foreach (var p in Puts) { var d = w - p.At; var f = p.Fwd; float a = Vector2.Dot(d, f), c = Vector2.Dot(d, new Vector2(f.y, -f.x)); float da = Mathf.Max(p.F.AlongLo - a, 0f, a - p.F.AlongHi), dc = Mathf.Max(p.F.AcrossLo - c, 0f, c - p.F.AcrossHi); best = Mathf.Min(best, Mathf.Sqrt(da * da + dc * dc)); }
            foreach (var k in Kernel()) best = Mathf.Min(best, Vector2.Distance(w, k) - 1f);
            return best;
        }
        // no water (lake, pond or river) within the water margin of the true shape, read every 2 m
        bool ShapeDry(TerrainGen g)
        {
            float m = R.WaterMarginM, a0 = OutA0 - m, a1 = OutA1 + m, c0 = OutC0 - m, c1 = OutC1 + m; int na = Mathf.CeilToInt((a1 - a0) / 2f), nc = Mathf.CeilToInt((c1 - c0) / 2f);
            for (int i = 0; i <= na; i++) for (int j = 0; j <= nc; j++) { var w = FromFrame(Mathf.Lerp(a0, a1, i / (float)na), Mathf.Lerp(c0, c1, j / (float)nc)); if (!Dry(g, w) && ShapeDist(w) < m + 1.4f) return false; } // + the reach of the 2 m reading grid, so the margin holds between its points
            return true;
        }
        // how near water comes to the true shape; 40 = 40 or more
        public float ShapeToWaterM = -1f;
        float ShapeToWater(TerrainGen g)
        {
            float best = 40f;
            for (float a = OutA0 - 40f; a <= OutA1 + 40f; a += 1f) for (float c = OutC0 - 40f; c <= OutC1 + 40f; c += 1f) { var w = FromFrame(a, c); if (!Dry(g, w)) best = Mathf.Min(best, ShapeDist(w)); }
            return best;
        }
        // how uneven the bare land is where the crash would lie, m: the height range under each walk-in hull, and the side lean across the slide
        float Rough(TerrainGen g)
        {
            float sum = 0f;
            foreach (var p in Puts)
            {
                if (!p.WalkIn) continue; var f = p.Fwd; var r = new Vector2(f.y, -f.x); float lo = float.MaxValue, hi = float.MinValue;
                for (int a = 0; a < 3; a++) for (int c = 0; c < 3; c++) { var q = p.At + f * Mathf.Lerp(p.F.LowAlongLo, p.F.LowAlongHi, a * 0.5f) + r * Mathf.Lerp(p.F.LowAcrossLo, p.F.LowAcrossHi, c * 0.5f); float h = g.BareHeight(q.x, q.y); lo = Mathf.Min(lo, h); hi = Mathf.Max(hi, h); }
                sum += hi - lo;
            }
            float lean = 0f; int k = 0;
            for (float s = -4f; s <= FarS + 20f; s += 8f, k++) { var c = PathAt(s, 0f); var a = PathAt(s, 12f); var b = PathAt(s, -12f); if (!Dry(g, a) || !Dry(g, b) || !Dry(g, c)) return float.MaxValue; lean += Mathf.Abs(g.BareHeight(a.x, a.y) - g.BareHeight(b.x, b.y)); }
            return sum + lean / Mathf.Max(1, k);
        }

        bool Dry(TerrainGen g, Vector2 p) => g.WaterLevel(p.x, p.y) <= g.BareHeight(p.x, p.y) + 0.05f;
        // a piece s m up the line and `right` m beside it, heading the way the line slid there, turned by turnDeg
        Put New(string name, float s, float right, float turnDeg)
        {
            var f = CrashPieces.FactsOf(name); if (f == null) { Ok = false; Notes.Add("REFUSED: piece " + name + " cannot be read"); return null; }
            Vector2 at, d; if (WakePut == null) { at = Vector2.zero; d = UpSlide; } else { at = PathAt(s, out d); at += new Vector2(d.y, -d.x) * right; }
            return new Put { Name = name, F = f, At = at, Yaw = CrashPieces.Facts.YawFor(f.Slide, Dir(Bearing(-d) + turnDeg)), WalkIn = f.Rule.WalkIn, Sink = Mathf.Clamp(R.SinkM, f.Rule.SinkLo, f.Rule.SinkHi), S = s, SideM = right, TurnDeg = turnDeg };
        }
        // GUARD: a piece keeps its room from every piece already laid and from the wake place's fires and pile
        bool Room(Put q)
        {
            var c = q.Centre; float r = q.Rad;
            foreach (var p in Puts) if (Vector2.Distance(c, p.Centre) < r + p.Rad + (p.WalkIn || q.WalkIn ? R.HullClearM : R.PieceGapM)) return false;
            foreach (var k in Kernel()) if (Vector2.Distance(c, k) < r + R.KernelClearM) return false;
            return true;
        }
        IEnumerable<Vector2> Kernel() { yield return Stand; yield return Pile; foreach (var f in Fires) if (f.Kind == "hull" || f.Kind == "near" || f.Kind == "second") yield return f.At; }
        static bool Wakeish(string kind) => kind == "hull" || kind == "near" || kind == "second";
        // which pieces, where, which turn; the fire places. True when every piece and fire stands on dry land.
        // THE WAKE KERNEL never moves by seed: he wakes at the same place in the wake hull, its fire, the two near fires and the pile at the same offsets from the hull. All else is rolled from the seed.
        bool Place(TerrainGen g)
        {
            Up = Dir(WindToward + 180f); var rightW = new Vector2(Up.y, -Up.x);
            RolledOffWindDeg = RollOffWind(Seed); if (float.IsNaN(OffWindDeg)) OffWindDeg = RolledOffWindDeg;
            SlideDeg = Mathf.Repeat(WindToward + OffWindDeg, 360f); Slide = Dir(SlideDeg); UpSlide = -Slide; RightUp = new Vector2(UpSlide.y, -UpSlide.x);
            Stand = Site - Up * (R.WakeDownwindM - ShiftUpM) - rightW * (R.WakeLeftM - ShiftRightM);
            Shape = Mathf.Min(2, (int)(H01(Seed, 40, 1) * 3f)); BendDeg = Shape == 1 ? Sgn(Seed, 40, 5) * Mathf.Lerp(R.BendLoDeg, R.BendHiDeg, H01(Seed, 40, 6)) : 0f;
            Gap1 = Mathf.Lerp(R.HullGapNearLoM, R.HullGapNearHiM, H01(Seed, 40, 3)); Gap2 = Mathf.Lerp(R.HullGapFarLoM, R.HullGapFarHiM, H01(Seed, 40, 4)); NearS = Gap1; FarS = Gap1 + Gap2;
            // the wake hull: its own standing point lands on his place
            var wf = CrashPieces.FactsOf(R.WakeHull); if (wf == null) { Ok = false; Notes.Add("REFUSED: the wake hull " + R.WakeHull + " cannot be read"); return true; }
            var w = New(R.WakeHull, 0f, 0f, 0f); w.At = Stand - wf.World(wf.Stand, Vector2.zero, w.Yaw); w.Wake = true; WakePut = w; Puts.Add(w); var nose = w.At;
            // the kernel's fires and pile, from the wake hull alone
            HullFire = WakePut.W(wf.Fire); OpenEdge = nose + UpSlide * (-wf.AlongLo); float ub = Bearing(UpSlide);
            Fires.Add(new FirePlace { Kind = "hull", At = HullFire });
            Fires.Add(new FirePlace { Kind = "near", At = OpenEdge + Dir(ub + R.NearFireDeg) * R.NearFireM });
            Fires.Add(new FirePlace { Kind = "second", At = OpenEdge + Dir(ub + R.SecondFireDeg) * R.SecondFireM });
            Pile = OpenEdge + UpSlide * R.PileUpM - RightUp * R.PileLeftM;
            // the two other hulls: which lies far, how far, on or off the line, how turned
            var others = new List<string> { "Hauler_Nose", "Hauler_Mid", "Hauler_Tail" }; others.Remove(R.WakeHull); if (H01(Seed, 40, 2) < 0.5f) others.Reverse();
            NearHull = others[0]; FarHull = others[1]; float fanSide = Sgn(Seed, 40, 7);
            for (int h = 0; h < 2; h++)
            {
                float side = Shape == 2 ? (h == 0 ? fanSide : -fanSide) * Mathf.Lerp(R.FanSideLoM, R.FanSideHiM, H01(Seed, 41 + h, 1)) : Jit(Seed, 41 + h, 1, 1.5f);
                float turn = Shape == 2 ? Sgn(Seed, 41 + h, 2) * Mathf.Lerp(R.FanTurnLoDeg, R.FanTurnHiDeg, H01(Seed, 41 + h, 3)) : Jit(Seed, 41 + h, 3, others[h] == "Hauler_Tail" ? R.TailTurnDeg : R.HullTurnDeg);
                if (h == 0)
                {
                    // GUARD: the next hull's own front bank stays clear of the wake place's second fire, so that fire never has to move
                    var hf = CrashPieces.FactsOf(others[0]); float fireS = Vector2.Dot(Fires[2].At - nose, UpSlide), need = hf == null ? 0f : fireS + R.FireOffBankM + 0.6f + R.BankRimM * 1.2f + 1.5f + hf.LowAlongHi + 1f;
                    if (NearS < need) { NearS = need; Gap1 = need; FarS = NearS + Gap2; }
                }
                var p = New(others[h], h == 0 ? NearS : FarS, side, turn); if (p != null) Puts.Add(p);
            }
            // the five small pieces: side, distance and turn from the seed, anywhere along and beside the line where there is room
            var small = new[] { "Hauler_Engine", "Hauler_WingEnd", "Hauler_HullSlice", "Hauler_Fin", "Hauler_Propeller" };
            for (int k = 0; k < small.Length && Ok; k++)
                for (int n = 0; n < 40; n++)
                {
                    var p = New(small[k], Mathf.Lerp(R.ScatterAlongLoM, FarS + R.ScatterPastFarM, H01(Seed, 50 + k, 10 + n * 3)), Sgn(Seed, 50 + k, 11 + n * 3) * Mathf.Lerp(R.ScatterSideLoM, R.ScatterSideHiM, H01(Seed, 50 + k, 12 + n * 3)), H01(Seed, 50 + k, 9) * 360f);
                    if (p == null) break; if (Room(p) || n == 39) { Puts.Add(p); break; }
                }
            if (!Ok) return true;
            // the middle ring by the line, and the far fire (layer 7: their places are not settled)
            var ring = new (float up, float right)[] { (30f, -15f), (44f, 16f), (58f, 12f), (70f, -12f), (62f, 2f) };
            for (int k = 0; k < ring.Length; k++) Fires.Add(new FirePlace { Kind = "ring", At = PathAt(ring[k].up + Jit(Seed, 20 + k, 11, 2f), ring[k].right + Jit(Seed, 20 + k, 13, 2f)) });
            if (R.FarFireM > 0f) Fires.Add(new FirePlace { Kind = "far", At = Stand + UpSlide * R.FarFireM });
            foreach (var p in Puts) for (int c = 0; c < 5; c++) if (!Dry(g, c == 4 ? p.At : p.Corner(c))) return false;
            foreach (var f in Fires) if (!Dry(g, f.At)) return false;
            return true;
        }

        void Stamp(TerrainGen g, LandStamp s) { Stamps.Add(s); if (!planOnly) g.Stamps.Add(s); }
        float Mean(TerrainGen g, Vector2 p, float r) { float s = 0f; for (int k = 0; k < 9; k++) s += g.Height(p.x + (k % 3 - 1) * r, p.y + (k / 3 - 1) * r); return s / 9f; }
        // the crash cuts the land: burnt ground, the gouges, the banks at their sides and ahead of each hull, then a bed under each hull
        void Cut(TerrainGen g)
        {
            if (!Ok || WakePut == null) return; if (g.Stamps == null) g.Stamps = new LandStamps();
            var nose = WakePut.At; float far = FarS + 26f, half = WakePut.F.GougeWidth * 0.5f;
            // the burnt ground and the main gouge follow the line: one stamp when it is straight, a chain of 10 m pieces when it bends
            var ss = new List<float> { 0f }; if (BendDeg != 0f) for (float s = 10f; s < far - 5f; s += 10f) ss.Add(s); ss.Add(far);
            for (int k = 0; k + 1 < ss.Count; k++)
            {
                var a = PathAt(k == 0 ? -6f : ss[k], 0f); var b = PathAt(ss[k + 1], 0f);
                Stamp(g, new LandStamp { Name = "crash burnt ground", Mode = LandStampMode.Add, Chain = 1, A = a, B = b, HalfWidth = half + 2.5f, Rim = 4f, Tint = 0.9f });
            }
            for (int k = 0; k + 1 < ss.Count; k++)
                Stamp(g, new LandStamp { Name = "crash gouge", Mode = LandStampMode.Add, Chain = 2, A = PathAt(ss[k], 0f), B = PathAt(ss[k + 1], 0f), HalfWidth = half, Rim = R.GougeRimM, Depth = Mathf.Lerp(-R.GougeDeepM, -0.05f, ss[k] / far), DepthB = Mathf.Lerp(-R.GougeDeepM, -0.05f, ss[k + 1] / far) });
            foreach (var p in Puts)
            {
                if (p == WakePut) continue; float w = p.F.GougeWidth * 0.5f, back = p.WalkIn ? 12f : 7f, deep = p.WalkIn ? 0.45f : 0.3f; var up = -p.Fwd;
                Stamp(g, new LandStamp { Name = "gouge of " + p.Name, Mode = LandStampMode.Add, A = p.At + up * back, B = p.At, HalfWidth = Mathf.Max(0.5f, w), Rim = p.WalkIn ? R.GougeRimM : 2f, Depth = 0f, DepthB = -deep, Tint = p.WalkIn ? 0f : 0.6f });
            }
            // side banks along the main gouge, in runs with gaps; none beside the mid body's own wide cut
            float off = half + R.GougeRimM + 2f; int run = 0; float midS = -999f; foreach (var p in Puts) if (p.Name == "Hauler_Mid" && !p.Wake) midS = p.S;
            for (int side = -1; side <= 1; side += 2)
                for (float s = 5f; s < far - 6f;)
                {
                    float len = 12f + H01(Seed, run, 31) * 7f, gap = 5f + H01(Seed, run, 32) * 3f, s1 = Mathf.Min(s + len, far - 4f); run++;
                    if (Mathf.Abs((s + s1) * 0.5f - midS) > 17f + len * 0.5f)
                    {
                        float hi = R.BankHighM * (0.8f + 0.4f * H01(Seed, run, 33)); var a = PathAt(s, side * off); var b = PathAt(s1, side * off);
                        bool hits = false; foreach (var kp in Kernel()) if (SegDist(kp, a, b) < 0.4f + R.BankRimM + R.FireOffBankM + 0.25f) hits = true; // GUARD: no bank at the wake place's fires or pile
                        if (hits) { s = s1 + gap; continue; }
                        Stamp(g, new LandStamp { Name = "side bank", Mode = LandStampMode.Add, A = a, B = b, HalfWidth = 0.4f, Rim = R.BankRimM, Depth = hi, DepthB = hi }); Banks.Add((a, b, 0.4f + R.BankRimM));
                    }
                    s = s1 + gap;
                }
            // the snow and soil each hull pushed ahead of its dug-in edge
            foreach (var p in Puts)
            {
                if (!p.WalkIn) continue; var mid = p.W((p.F.DugA + p.F.DugB) * 0.5f); var a = p.W(p.F.DugA); var b = p.W(p.F.DugB); var ahead = p.Fwd * (p.F.LowAlongHi - Vector2.Dot(mid - p.At, p.Fwd) + 1.5f);
                bool noseP = p.Name == "Hauler_Nose"; float hi = noseP ? R.NoseBankHighM : R.BankHighM * 1.2f, rim = noseP ? R.NoseBankRimM : R.BankRimM * 1.2f, hw = noseP ? 1f : 0.6f;
                Stamp(g, new LandStamp { Name = "bank ahead of " + p.Name, Mode = LandStampMode.Add, A = a + ahead, B = b + ahead, HalfWidth = hw, Rim = rim, Depth = hi, DepthB = hi }); Banks.Add((a + ahead, b + ahead, hw + rim));
            }
            // a bed under each hull: the cut land drawn to one plane along the hull's long side, leaning with the land inside Art's limit
            foreach (var p in Puts)
            {
                if (!p.WalkIn && p.Name != "Hauler_HullSlice") { p.PivotY = g.Height(p.At.x, p.At.y) - p.Sink; continue; }
                var f = p.F; var fw = p.Fwd; var rt = new Vector2(fw.y, -fw.x); float la = f.LowAlongHi - f.LowAlongLo, lc = f.LowAcrossHi - f.LowAcrossLo; bool along = la >= lc;
                var axis = along ? fw : rt; float lo = along ? f.LowAlongLo : f.LowAcrossLo, hi = along ? f.LowAlongHi : f.LowAcrossHi, sLo = along ? f.LowAcrossLo : f.LowAlongLo, sHi = along ? f.LowAcrossHi : f.LowAlongHi, hw = (sHi - sLo) * 0.5f;
                var mid = p.At + (along ? rt : fw) * ((sLo + sHi) * 0.5f); var a = mid + axis * (lo + hw); var b = mid + axis * (hi - hw); if (hi - lo < 2f * hw + 0.5f) { a = mid + axis * ((lo + hi) * 0.5f - 0.25f); b = mid + axis * ((lo + hi) * 0.5f + 0.25f); }
                float ha = Mean(g, a, 1.5f), hb = Mean(g, b, 1.5f), len = Vector2.Distance(a, b), lim = (along ? f.Rule.TiltAlong : f.Rule.TiltAcross) * R.TiltShare, mean = (ha + hb) * 0.5f;
                float deg = Mathf.Clamp(Mathf.Atan2(hb - ha, len) * Mathf.Rad2Deg, -lim, lim), dh = Mathf.Tan(deg * Mathf.Deg2Rad) * len * 0.5f; ha = mean - dh; hb = mean + dh;
                if (Mathf.Abs(Mathf.Atan2(Mean(g, b, 1.5f) - Mean(g, a, 1.5f), len) * Mathf.Rad2Deg) > 12f) Notes.Add($"the land under {p.Name} slopes more than 12 degrees along its long side; its bed is a deep cut");
                Stamp(g, new LandStamp { Name = "bed of " + p.Name, Mode = LandStampMode.Level, A = a, B = b, HalfWidth = hw + 0.3f, Rim = R.BedRimM, LevelA = ha, LevelB = hb });
                p.BedA = new Vector3(a.x, ha, a.y); p.BedB = new Vector3(b.x, hb, b.y); p.Axis = axis; p.PitchDeg = deg;
                float t = len > 0.01f ? Mathf.Clamp01(Vector2.Dot(p.At - a, b - a) / (len * len)) : 0.5f; p.PivotY = Mathf.Lerp(ha, hb, t) - p.Sink;
            }
        }

        static float SegDist(Vector2 p, Vector2 a, Vector2 b) { var ab = b - a; float t = ab.sqrMagnitude > 1e-6f ? Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude) : 0f; return Vector2.Distance(p, a + ab * t); }
        public float FootOfBank(Vector2 p) { float best = float.MaxValue; foreach (var (a, b, foot) in Banks) { var ab = b - a; float t = ab.sqrMagnitude > 1e-6f ? Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude) : 0f; best = Mathf.Min(best, Vector2.Distance(p, a + ab * t) - foot); } return best; }
        // the fires and the pile are moved clear of the pieces and of the banks' feet, then the layout is read against A2's ranges
        void MoveFires()
        {
            for (int k = 1; k < Fires.Count; k++)
            {
                var f = Fires[k]; if (Wakeish(f.Kind)) continue; var from = f.At; float side = Vector2.Dot(f.At - WakePut.At, RightUp) >= 0f ? 1f : -1f; // the wake place's fires never move
                for (int n = 0; n < 40; n++)
                {
                    bool bad = FootOfBank(f.At) < R.FireOffBankM; foreach (var p in Puts) if (p.Inside(f.At, 2.5f)) bad = true;
                    for (int j = 0; j < k; j++) if (Vector2.Distance(Fires[j].At, f.At) < 5f) bad = true;
                    if (!bad) break; f.At += (f.Kind == "far" ? UpSlide : RightUp * side) * 0.5f;
                }
                f.MovedM += Vector2.Distance(from, f.At); Fires[k] = f;
            }
        }
        void Check(TerrainGen g)
        {
            if (!Ok) return; MoveFires();
            float nearM = Vector2.Distance(OpenEdge, Fires[1].At), secM = Vector2.Distance(OpenEdge, Fires[2].At), standFire = Vector2.Distance(Stand, HullFire), pileM = Vector2.Distance(Stand, Pile); int ringN = 0, farN = 0; float minPair = float.MaxValue;
            for (int k = 0; k < Fires.Count; k++) { float d = Vector2.Distance(Stand, Fires[k].At); if (Fires[k].Kind == "ring" && d >= 40f && d <= 70f) ringN++; if (d >= 100f && d <= 130f) farN++; for (int j = 0; j < k; j++) minPair = Mathf.Min(minPair, Vector2.Distance(Fires[j].At, Fires[k].At)); }
            void Range(string what, float v, float lo, float hi) { if (v < lo - 0.05f || v > hi + 0.05f) { Ok = false; Notes.Add($"OUT OF RANGE: {what} {v:0.0} (rule {lo:0.#} to {hi:0.#})"); } }
            Range("fires at the start", Fires.Count, 8, 10); Range("his place to the hull fire, m", standFire, 1.2f, 1.5f); Range("near fire from the open edge, m", nearM, 4f, 6f); Range("second fire from the open edge, m", secM, 12f, 16f);
            Range("fires in the middle ring (40 to 70 m)", ringN, 3, 5); Range("far fires (100 to 130 m)", farN, 0, 1); Range("nearest two fires, m", minPair, 4f, 45f); Range("the pile from his place, m", pileM, 5f, 7f);
            foreach (var f in Fires) if (f.Kind != "hull" && Vector2.Distance(f.At, Pile) < 4f) { Ok = false; Notes.Add("OUT OF RANGE: a fire stands under 4 m from the pile"); }
            // GUARDS of layer 3: the wake place's fires stand clear without being moved; no two pieces overlap; clear ground all round each walk-in hull
            foreach (var f in Fires) { if (f.Kind != "near" && f.Kind != "second") continue; bool bad = FootOfBank(f.At) < R.FireOffBankM; foreach (var p in Puts) if (p.Inside(f.At, 2.5f)) bad = true; if (bad) { Ok = false; Notes.Add($"OUT OF RANGE: the {f.Kind} fire of the wake place is not clear of a piece or a bank"); } }
            for (int i = 0; i < Puts.Count; i++) for (int j = 0; j < Puts.Count; j++)
            {
                if (i == j) continue; var a = Puts[i]; var b = Puts[j]; float gap = a.WalkIn || b.WalkIn ? R.HullClearM : R.PieceGapM; bool hit = b.Inside(a.Centre, gap); for (int e = 0; e < 4 && !hit; e++) hit = b.Inside(a.Corner(e), gap);
                if (hit) { Ok = false; Notes.Add($"OUT OF RANGE: {a.Name} lies within {gap:0.#} m of {b.Name}"); }
            }
        }

        public string Rolled()
        {
            string shape = Shape == 0 ? "straight" : Shape == 1 ? $"curved {Mathf.Abs(BendDeg):0} degrees to the {(BendDeg > 0f ? "right" : "left")}" : "broken fan";
            var sb = new System.Text.StringBuilder($"seed {Seed}: slide {Mathf.Abs(OffWindDeg):0} degrees {(OffWindDeg > 0f ? "clockwise" : "anticlockwise")} of the wind{(Mathf.Abs(OffWindDeg - RolledOffWindDeg) > 0.5f ? $" (the seed rolled {RolledOffWindDeg:+0;-0}; turned to fit the land)" : "")}; line {shape}; ");
            foreach (var p in Puts) if (p.WalkIn && !p.Wake) sb.Append($"{p.Name.Replace("Hauler_", "")} {p.S:0} m up, {Mathf.Abs(p.SideM):0} m {(p.SideM >= 0f ? "right" : "left")}, turned {p.TurnDeg:+0;-0}; ");
            sb.Append("small pieces:"); foreach (var p in Puts) if (!p.WalkIn) sb.Append($" {p.Name.Replace("Hauler_", "")} {p.S:0} up {Mathf.Abs(p.SideM):0} {(p.SideM >= 0f ? "right" : "left")};");
            return sb.ToString();
        }
        public string Describe()
        {
            var sb = new System.Text.StringBuilder();
            sb.Append(Rolled() + "\n");
            sb.Append($"seed {Seed}: wind blows toward {WindToward:0}, the slide heads {SlideDeg:0}; he wakes at ({Stand.x:0.0}, {Stand.y:0.0}) in {R.WakeHull}, land unevenness {RoughM:0.0} m, {Vector2.Distance(Stand, HullFire):0.00} m from its fire, {Vector2.Distance(Stand, Site):0.0} m from the start site{(ShiftUpM != 0f || ShiftRightM != 0f ? $" (the whole site shifted {ShiftUpM:0} m upwind, {ShiftRightM:0} m right, to lie dry and even)" : "")}; {(Ok ? "IN RANGE" : "NOT IN RANGE")}");
            foreach (var p in Puts) sb.Append($"\n   {p.Name} at ({p.At.x:0.0}, {p.At.y:0.0}) turned {Mathf.Repeat(p.Yaw, 360f):0}, {Vector2.Dot(p.At - WakePut.At, UpSlide):0} m up the slide and {Vector2.Dot(p.At - WakePut.At, RightUp):0} m right; sunk {p.Sink * 100f:0} cm, pivot height {p.PivotY:0.00}{(p.BedA != p.BedB ? $", bed leans {p.PitchDeg:0.0} degrees" : "")}");
            for (int k = 0; k < Fires.Count; k++) { var f = Fires[k]; var d = f.At - HullFire; sb.Append($"\n   fire {k + 1} ({f.Kind}) at ({f.At.x:0.0}, {f.At.y:0.0}): {Vector2.Distance(Stand, f.At):0.0} m from his place, {(k == 0 ? "-" : $"{Mathf.DeltaAngle(WindToward + 180f, Bearing(d)):+0;-0} degrees off upwind from the hull fire")}, {(k == 0 ? "-" : $"{Vector2.Distance(OpenEdge, f.At):0.0} m from the open edge")}{(f.MovedM > 0.01f ? $", moved {f.MovedM:0.0} m clear" : "")}"); }
            sb.Append($"\n   the pile at ({Pile.x:0.0}, {Pile.y:0.0}), {Vector2.Distance(Stand, Pile):0.0} m from his place; {Stamps.Count} stamps ({Banks.Count} banks)");
            foreach (var n in Notes) sb.Append("\n   " + n);
            return sb.ToString();
        }
    }
}
