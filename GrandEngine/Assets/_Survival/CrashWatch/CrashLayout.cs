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
            public static float SlideOffWindDeg = 25f;       // the slide heads this far clockwise of where the wind blows to (seed 1: slide 195, wind 170)
            public static float WakeDownwindM = 18.3f, WakeLeftM = 35.0f; // his place against the start site, in the wind's frame (seed 1 as played)
            public static float MidUpM = 36f, TailUpM = 84f; // the mid body and the tail, m up the slide from the nose
            public static float NearFireM = 5f, NearFireDeg = -5f, SecondFireM = 14f, SecondFireDeg = 20f; // from the wake hull's open edge; degrees clockwise of up the slide
            public static float PileUpM = 0.5f, PileLeftM = 2.5f; // the wood pile, from the open edge
            public static float GougeDeepM = 0.5f, GougeRimM = 2.5f, BankHighM = 1.0f, BankRimM = 3.0f, NoseBankHighM = 2.0f, NoseBankRimM = 5.5f, BedRimM = 3f;
            public static float SinkM = 0.25f;               // every walk-in hull, inside Art's limits (10 to 40 cm; Mid 35)
            public static float WaterMarginM = 10f;          // STAND-IN: the whole outline of the crash (pieces, shaped land, the fires and pile at the hull) keeps this far from any water
            public static float TiltShare = 0.7f;            // a hull leans with the land up to this share of Art's limit
        }
        public sealed class Put
        {
            public string Name; public CrashPieces.Facts F; public Vector2 At; public float Yaw, Sink, PivotY, PitchDeg; public bool Wake, WalkIn;
            public Vector3 BedA, BedB; public Vector2 Axis; // the bed it stands on (walk-in hulls and the hull slice): its two ends with their heights, and its long axis
            public Vector2 W(Vector3 local) => F.World(local, At, Yaw);
            public Vector2 Fwd => F.World(F.Slide, Vector2.zero, Yaw).normalized;
            public bool Inside(Vector2 p, float margin) { var d = p - At; var f = Fwd; var r = new Vector2(f.y, -f.x); float a = Vector2.Dot(d, f), c = Vector2.Dot(d, r); return a > F.AlongLo - margin && a < F.AlongHi + margin && c > F.AcrossLo - margin && c < F.AcrossHi + margin; }
        }
        public struct FirePlace { public string Kind; public Vector2 At; public float MovedM; }
        public int Seed; public float WindToward, SlideDeg; public Vector2 Site, Up, Slide, UpSlide, RightUp, Stand, HullFire, OpenEdge, Pile; public float ShiftUpM, ShiftRightM;
        public readonly List<Put> Puts = new List<Put>(); public readonly List<FirePlace> Fires = new List<FirePlace>(); public readonly List<LandStamp> Stamps = new List<LandStamp>(); public readonly List<string> Notes = new List<string>();
        public readonly List<(Vector2 a, Vector2 b, float foot)> Banks = new List<(Vector2, Vector2, float)>();
        public Put WakePut; public bool Ok = true;
        public static CrashLayout Current;

        public static Vector2 Dir(float bearingDeg) => new Vector2(Mathf.Sin(bearingDeg * Mathf.Deg2Rad), Mathf.Cos(bearingDeg * Mathf.Deg2Rad));
        public static float Bearing(Vector2 d) => Mathf.Repeat(Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg, 360f);
        static float H01(int seed, int k, int salt) { uint h = (uint)(seed * 73856093) ^ (uint)(k * 19349663) ^ (uint)(salt * 83492791); h ^= h >> 13; h *= 0x5bd1e995u; h ^= h >> 15; return (h & 0xFFFFFF) / 16777216f; }
        static float Jit(int seed, int k, int salt, float m) => (H01(seed, k, salt) * 2f - 1f) * m;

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
            CrashLayout Try(float up, float right) => Plan(g, site, windToward, up, right);
            var first = Try(0f, 0f);
            if (!first.Ok || first.RoughM <= EvenEnoughM) best = first;
            else
            {
                for (int j = -n; j <= n; j++) for (int i = -n; i <= n; i++)
                {
                    float up = j * SearchStepM, right = i * SearchStepM; if (up * up + right * right > searchM * searchM + 1f) continue;
                    var l = (i == 0 && j == 0) ? first : Try(up, right); if (l.RoughM == float.MaxValue) continue;
                    float cost = l.RoughM + 0.05f * Mathf.Sqrt(up * up + right * right); if (cost < bestCost) { bestCost = cost; best = l; }
                }
                if (best == null) { best = first; best.Ok = false; best.Notes.Add($"REFUSED: no place for the crash within {searchM:0} m of the start where its whole outline lies {R.WaterMarginM:0} m clear of water"); }
                else if (best.RoughM > EvenEnoughM) best.Notes.Add($"the most even dry place within {searchM:0} m is still rough ({best.RoughM:0.0} m of height change under the hulls and across the slide)");
            }
            best.Cut(g); best.Check(g); return best;
        }
        // one candidate place: the pieces and fires placed, the stamps and fire moves worked out WITHOUT touching the land, so its true outline is known before anything is cut
        static CrashLayout Plan(TerrainGen g, Vector3 site, float windToward, float up, float right, bool measure = false)
        {
            var l = new CrashLayout { Seed = g.Seed, WindToward = windToward, Site = new Vector2(site.x, site.z), ShiftUpM = up, ShiftRightM = right };
            bool dry = l.Place(g);
            if (l.Ok && l.WakePut != null)
            {
                int notes = l.Notes.Count; l.planOnly = true; l.Cut(g); l.planOnly = false; l.MoveFires(); l.Outline(); if (measure) l.ShapeToWaterM = l.ShapeToWater(g);
                l.Stamps.Clear(); l.Banks.Clear(); l.Notes.RemoveRange(notes, l.Notes.Count - notes);
                dry = dry && l.OutlineDry(g);
            }
            l.RoughM = dry && l.Ok ? l.Rough(g) : float.MaxValue; return l;
        }
        // the crash at the start site with no move, not cut into the land: what the search began from (the layer maps draw it as the old place)
        public static CrashLayout Unmoved(TerrainGen g, Vector3 site, float windToward) => Plan(g, site, windToward, 0f, 0f, true);
        // a reading for the maps only: how near water comes to the crash's true shape (each stamp to the end of its rim, the fires and pile at the hull), not to the box round it; under 0 = water inside the shape; 40 = 40 or more
        public float ShapeToWaterM = -1f;
        float ShapeToWater(TerrainGen g)
        {
            float best = 40f;
            for (float a = OutA0 - 40f; a <= OutA1 + 40f; a += 1f) for (float c = OutC0 - 40f; c <= OutC1 + 40f; c += 1f)
            {
                var w = FromFrame(a, c); if (Dry(g, w)) continue;
                foreach (var s in Stamps) { var ab = s.B - s.A; float t = ab.sqrMagnitude > 1e-6f ? Mathf.Clamp01(Vector2.Dot(w - s.A, ab) / ab.sqrMagnitude) : 0f; best = Mathf.Min(best, Vector2.Distance(w, s.A + ab * t) - s.HalfWidth - Mathf.Max(s.Rim, 0f)); }
                foreach (var f in Fires) if (f.Kind == "hull" || f.Kind == "near" || f.Kind == "second") best = Mathf.Min(best, Vector2.Distance(w, f.At) - 1f);
                best = Mathf.Min(best, Vector2.Distance(w, Pile) - 1f);
            }
            return best;
        }
        // The site in the slide's frame, from the wake hull's pivot (A = m up the slide, C = m right of it). Box = the eight pieces + 5 m (the first outline).
        // Out = what the crash really takes up: the pieces, every stamp out to the end of its rim, the hull fire, the two near fires and the pile (1 m each). The far fire and the middle ring are outside it.
        public float BoxA0, BoxA1, BoxC0, BoxC1, OutA0, OutA1, OutC0, OutC1; bool planOnly;
        public Vector2 InFrame(Vector2 w) { var d = w - WakePut.At; return new Vector2(Vector2.Dot(d, UpSlide), Vector2.Dot(d, RightUp)); }
        public Vector2 FromFrame(float a, float c) => WakePut.At + UpSlide * a + RightUp * c;
        void Grow(Vector2 w, float r) { var q = InFrame(w); OutA0 = Mathf.Min(OutA0, q.x - r); OutA1 = Mathf.Max(OutA1, q.x + r); OutC0 = Mathf.Min(OutC0, q.y - r); OutC1 = Mathf.Max(OutC1, q.y + r); }
        void Outline()
        {
            OutA0 = OutC0 = float.MaxValue; OutA1 = OutC1 = float.MinValue;
            foreach (var p in Puts) { var f = p.Fwd; var r = new Vector2(f.y, -f.x); for (int e = 0; e < 4; e++) Grow(p.At + f * (e < 2 ? p.F.AlongLo : p.F.AlongHi) + r * (e % 2 == 0 ? p.F.AcrossLo : p.F.AcrossHi), 0f); }
            BoxA0 = OutA0 - 5f; BoxA1 = OutA1 + 5f; BoxC0 = OutC0 - 5f; BoxC1 = OutC1 + 5f;
            foreach (var s in Stamps) { float r = s.HalfWidth + Mathf.Max(s.Rim, 0f); Grow(s.A, r); Grow(s.B, r); }
            foreach (var f in Fires) if (f.Kind == "hull" || f.Kind == "near" || f.Kind == "second") Grow(f.At, 1f);
            Grow(Pile, 1f);
        }
        // the whole outline and the water margin round it stand on dry land (lake, pond and river alike), read every 2 m
        bool OutlineDry(TerrainGen g)
        {
            float m = R.WaterMarginM, a0 = OutA0 - m, a1 = OutA1 + m, c0 = OutC0 - m, c1 = OutC1 + m; int na = Mathf.CeilToInt((a1 - a0) / 2f), nc = Mathf.CeilToInt((c1 - c0) / 2f);
            for (int i = 0; i <= na; i++) for (int j = 0; j <= nc; j++) if (!Dry(g, FromFrame(Mathf.Lerp(a0, a1, i / (float)na), Mathf.Lerp(c0, c1, j / (float)nc)))) return false;
            return true;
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
            for (float s = -4f; s <= R.TailUpM + 20f; s += 8f, k++) { var c = WakePut.At + UpSlide * s; var a = c + RightUp * 12f; var b = c - RightUp * 12f; if (!Dry(g, a) || !Dry(g, b) || !Dry(g, c)) return float.MaxValue; lean += Mathf.Abs(g.BareHeight(a.x, a.y) - g.BareHeight(b.x, b.y)); }
            return sum + lean / Mathf.Max(1, k);
        }

        bool Dry(TerrainGen g, Vector2 p) => g.WaterLevel(p.x, p.y) <= g.BareHeight(p.x, p.y) + 0.05f;
        Put Add(string name, Vector2 at, float slideTurnDeg)
        {
            var f = CrashPieces.FactsOf(name); if (f == null) { Ok = false; Notes.Add("REFUSED: piece " + name + " cannot be read"); return null; }
            var p = new Put { Name = name, F = f, At = at, Yaw = CrashPieces.Facts.YawFor(f.Slide, Dir(SlideDeg + slideTurnDeg)), WalkIn = f.Rule.WalkIn, Sink = Mathf.Clamp(R.SinkM, f.Rule.SinkLo, f.Rule.SinkHi) };
            Puts.Add(p); return p;
        }
        // which pieces, where, which turn; the fire places. True when every piece and fire stands on dry land.
        bool Place(TerrainGen g)
        {
            Up = Dir(WindToward + 180f); var rightW = new Vector2(Up.y, -Up.x);
            SlideDeg = Mathf.Repeat(WindToward + R.SlideOffWindDeg, 360f); Slide = Dir(SlideDeg); UpSlide = -Slide; RightUp = new Vector2(UpSlide.y, -UpSlide.x);
            Stand = Site - Up * (R.WakeDownwindM - ShiftUpM) - rightW * (R.WakeLeftM - ShiftRightM);
            // the wake hull: its own standing point lands on his place
            var wf = CrashPieces.FactsOf(R.WakeHull); if (wf == null) { Ok = false; Notes.Add("REFUSED: the wake hull " + R.WakeHull + " cannot be read"); return true; }
            float wy = CrashPieces.Facts.YawFor(wf.Slide, Slide); var nose = Stand - wf.World(wf.Stand, Vector2.zero, wy);
            Vector2 P(float up, float right) => nose + UpSlide * up + RightUp * right;
            WakePut = Add(R.WakeHull, nose, 0f); WakePut.Wake = true;
            foreach (var n in new[] { "Hauler_Nose", "Hauler_Mid", "Hauler_Tail" })
            {
                if (n == R.WakeHull) continue;
                if (n == "Hauler_Nose") Add(n, P(R.MidUpM * 0.5f, 16f), 20f); // only when another hull is the wake hull: the nose lies beside the slide
                else if (n == "Hauler_Mid") Add(n, P(R.MidUpM, Jit(Seed, 1, 11, 1.5f)), 8f + Jit(Seed, 1, 12, 5f));
                else Add(n, P(R.TailUpM, Jit(Seed, 2, 11, 1.5f)), -10f + Jit(Seed, 2, 12, 6f));
            }
            // the five scatter pieces, beside the slide
            Add("Hauler_Engine", P(20f + Jit(Seed, 3, 11, 3f), 15f + Jit(Seed, 3, 13, 3f)), Jit(Seed, 3, 12, 40f));
            Add("Hauler_WingEnd", P(50f + Jit(Seed, 4, 11, 4f), 18f + Jit(Seed, 4, 13, 3f)), Jit(Seed, 4, 12, 40f));
            Add("Hauler_HullSlice", P(60f + Jit(Seed, 5, 11, 4f), -13f + Jit(Seed, 5, 13, 2f)), Jit(Seed, 5, 12, 25f));
            Add("Hauler_Fin", P(98f + Jit(Seed, 6, 11, 4f), 11f + Jit(Seed, 6, 13, 3f)), Jit(Seed, 6, 12, 40f));
            Add("Hauler_Propeller", P(106f + Jit(Seed, 7, 11, 4f), -8f + Jit(Seed, 7, 13, 3f)), Jit(Seed, 7, 12, 40f));
            if (!Ok) return true;
            // the fires: the hull fire from the wake hull's own point; the two near ones from its open edge; a middle ring by the pieces; the far one
            HullFire = WakePut.W(wf.Fire); OpenEdge = nose + UpSlide * (-wf.AlongLo); float ub = Bearing(UpSlide);
            Fires.Add(new FirePlace { Kind = "hull", At = HullFire });
            Fires.Add(new FirePlace { Kind = "near", At = OpenEdge + Dir(ub + R.NearFireDeg) * R.NearFireM });
            Fires.Add(new FirePlace { Kind = "second", At = OpenEdge + Dir(ub + R.SecondFireDeg) * R.SecondFireM });
            var ring = new (float up, float right)[] { (R.MidUpM - 6f, -15f), (R.MidUpM + 8f, 16f), (58f, 12f), (R.TailUpM - 14f, -12f), (R.TailUpM - 22f, 2f) };
            for (int k = 0; k < ring.Length; k++) Fires.Add(new FirePlace { Kind = "ring", At = P(ring[k].up + Jit(Seed, 20 + k, 11, 2f), ring[k].right + Jit(Seed, 20 + k, 13, 2f)) });
            if (R.FarFireM > 0f) Fires.Add(new FirePlace { Kind = "far", At = Stand + UpSlide * R.FarFireM });
            Pile = OpenEdge + UpSlide * R.PileUpM - RightUp * R.PileLeftM;
            foreach (var p in Puts) for (int c = 0; c < 5; c++) { var q = c == 4 ? p.At : p.At + p.Fwd * (c < 2 ? p.F.AlongLo : p.F.AlongHi) + new Vector2(p.Fwd.y, -p.Fwd.x) * (c % 2 == 0 ? p.F.AcrossLo : p.F.AcrossHi); if (!Dry(g, q)) return false; }
            foreach (var f in Fires) if (!Dry(g, f.At)) return false;
            return true;
        }

        void Stamp(TerrainGen g, LandStamp s) { Stamps.Add(s); if (!planOnly) g.Stamps.Add(s); }
        float Mean(TerrainGen g, Vector2 p, float r) { float s = 0f; for (int k = 0; k < 9; k++) s += g.Height(p.x + (k % 3 - 1) * r, p.y + (k / 3 - 1) * r); return s / 9f; }
        // the crash cuts the land: burnt ground, the gouges, the banks at their sides and ahead of each hull, then a bed under each hull
        void Cut(TerrainGen g)
        {
            if (!Ok || WakePut == null) return; if (g.Stamps == null) g.Stamps = new LandStamps();
            var nose = WakePut.At; float far = R.TailUpM + 26f, half = WakePut.F.GougeWidth * 0.5f;
            Stamp(g, new LandStamp { Name = "crash burnt ground", Mode = LandStampMode.Add, A = nose + Slide * 6f, B = nose + UpSlide * far, HalfWidth = half + 2.5f, Rim = 4f, Tint = 0.9f });
            Stamp(g, new LandStamp { Name = "crash gouge", Mode = LandStampMode.Add, A = nose + UpSlide * far, B = nose, HalfWidth = half, Rim = R.GougeRimM, Depth = -0.05f, DepthB = -R.GougeDeepM });
            foreach (var p in Puts)
            {
                if (p == WakePut) continue; float w = p.F.GougeWidth * 0.5f, back = p.WalkIn ? 12f : 7f, deep = p.WalkIn ? 0.45f : 0.3f; var up = -p.Fwd;
                Stamp(g, new LandStamp { Name = "gouge of " + p.Name, Mode = LandStampMode.Add, A = p.At + up * back, B = p.At, HalfWidth = Mathf.Max(0.5f, w), Rim = p.WalkIn ? R.GougeRimM : 2f, Depth = 0f, DepthB = -deep, Tint = p.WalkIn ? 0f : 0.6f });
            }
            // side banks along the main gouge, in runs with gaps; none beside the mid body's own wide cut
            float off = half + R.GougeRimM + 2f; int run = 0;
            for (int side = -1; side <= 1; side += 2)
                for (float s = 5f; s < far - 6f;)
                {
                    float len = 12f + H01(Seed, run, 31) * 7f, gap = 5f + H01(Seed, run, 32) * 3f, s1 = Mathf.Min(s + len, far - 4f); run++;
                    if (Mathf.Abs((s + s1) * 0.5f - R.MidUpM) > 17f + len * 0.5f)
                    {
                        float hi = R.BankHighM * (0.8f + 0.4f * H01(Seed, run, 33)); var a = nose + UpSlide * s + RightUp * (side * off); var b = nose + UpSlide * s1 + RightUp * (side * off);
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

        public float FootOfBank(Vector2 p) { float best = float.MaxValue; foreach (var (a, b, foot) in Banks) { var ab = b - a; float t = ab.sqrMagnitude > 1e-6f ? Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude) : 0f; best = Mathf.Min(best, Vector2.Distance(p, a + ab * t) - foot); } return best; }
        // the fires and the pile are moved clear of the pieces and of the banks' feet, then the layout is read against A2's ranges
        void MoveFires()
        {
            for (int k = 1; k < Fires.Count; k++)
            {
                var f = Fires[k]; var from = f.At; float side = Vector2.Dot(f.At - WakePut.At, RightUp) >= 0f ? 1f : -1f;
                for (int n = 0; n < 40; n++)
                {
                    bool bad = FootOfBank(f.At) < R.FireOffBankM; foreach (var p in Puts) if (p.Inside(f.At, 2.5f)) bad = true;
                    for (int j = 0; j < k; j++) if (Vector2.Distance(Fires[j].At, f.At) < 5f) bad = true;
                    if (!bad) break; f.At += (f.Kind == "near" || f.Kind == "far" ? UpSlide : RightUp * side) * 0.5f;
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
        }

        public string Describe()
        {
            var sb = new System.Text.StringBuilder();
            sb.Append($"seed {Seed}: wind blows toward {WindToward:0}, the slide heads {SlideDeg:0}; he wakes at ({Stand.x:0.0}, {Stand.y:0.0}) in {R.WakeHull}, land unevenness {RoughM:0.0} m, {Vector2.Distance(Stand, HullFire):0.00} m from its fire, {Vector2.Distance(Stand, Site):0.0} m from the start site{(ShiftUpM != 0f || ShiftRightM != 0f ? $" (the whole site shifted {ShiftUpM:0} m upwind, {ShiftRightM:0} m right, to lie dry and even)" : "")}; {(Ok ? "IN RANGE" : "NOT IN RANGE")}");
            foreach (var p in Puts) sb.Append($"\n   {p.Name} at ({p.At.x:0.0}, {p.At.y:0.0}) turned {Mathf.Repeat(p.Yaw, 360f):0}, {Vector2.Dot(p.At - WakePut.At, UpSlide):0} m up the slide and {Vector2.Dot(p.At - WakePut.At, RightUp):0} m right; sunk {p.Sink * 100f:0} cm, pivot height {p.PivotY:0.00}{(p.BedA != p.BedB ? $", bed leans {p.PitchDeg:0.0} degrees" : "")}");
            for (int k = 0; k < Fires.Count; k++) { var f = Fires[k]; var d = f.At - HullFire; sb.Append($"\n   fire {k + 1} ({f.Kind}) at ({f.At.x:0.0}, {f.At.y:0.0}): {Vector2.Distance(Stand, f.At):0.0} m from his place, {(k == 0 ? "-" : $"{Mathf.DeltaAngle(WindToward + 180f, Bearing(d)):+0;-0} degrees off upwind from the hull fire")}, {(k == 0 ? "-" : $"{Vector2.Distance(OpenEdge, f.At):0.0} m from the open edge")}{(f.MovedM > 0.01f ? $", moved {f.MovedM:0.0} m clear" : "")}"); }
            sb.Append($"\n   the pile at ({Pile.x:0.0}, {Pile.y:0.0}), {Vector2.Distance(Stand, Pile):0.0} m from his place; {Stamps.Count} stamps ({Banks.Count} banks)");
            foreach (var n in Notes) sb.Append("\n   " + n);
            return sb.ToString();
        }
    }
}
