using System;
using System.Collections.Generic;
using System.Globalization;
using GE.Survival.Core;
using GE.Survival.Terrain;
using UnityEngine;

namespace GE.Survival.Place
{
    /// <summary>
    /// PLACE-4: a row with no count lays as many as fit. The land (its own metres, not the game's, so neither the start nor the wreck moves anything) is cut into cells of a quarter of the row's spacing.
    /// The seed gives every cell one spot and one rank. A spot is a place when it passes the row's conditions and no place of a lower rank lies within the spacing. That is asked back only through lower and lower ranks,
    /// so one spot can be answered alone, and whoever asks for which part of the land first gets the same places. Nothing is saved and nothing is worked out before it is asked.
    /// Laid or spare is decided block by block (three spacings wide), so every small part of the land holds its share (laid_share), and a block with any place has at least one laid. The spare ones are where a taken thing comes back.
    /// </summary>
    public sealed class PlaceFill
    {
        public readonly PlaceRule Rule; public readonly float CellM; float share; readonly int seed, reach; readonly uint salt; readonly Vector2 start; readonly PlaceFill[] above;
        readonly Func<Vector2, bool> ground, cheap, dear; readonly Dictionary<long, bool> found = new Dictionary<long, bool>(); List<PlaceSpot> marks; readonly Rect box;
        /// <summary>The thing's own size (a circle, m) and the step of room round it. Between two kinds only the two sizes and the wider step count; a row's clear_m is how far every other kind stays off it (the landmark)</summary>
        public float LaidShare { get => share; set { share = value; laid.Clear(); } } // the places stay, only what is laid is drawn anew
        public float FootM, WalkM; public float RoomM => FootM + WalkM;
        /// <summary>How far this row keeps off a row above it; null: the rule above</summary>
        public Func<PlaceFill, float> ClearOf;
        float Off(PlaceFill q) => ClearOf != null ? ClearOf(q) : Mathf.Max(FootM + q.FootM + Mathf.Max(WalkM, q.WalkM), Rule.ClearM, q.Rule.ClearM);
        public int OnGround, Near, Crowded, Wet, Steep, Found; // what became of the spots asked so far

        /// <param name="start">where the game's 0, 0 lies in the land's own metres</param>
        /// <param name="box">the land, in the game's metres: only a row with a count needs it</param>
        /// <param name="above">the rows before it in the sheet: it keeps off their places</param>
        public PlaceFill(PlaceRule r, float laidShare, int seed, Vector2 start, Rect box, IEnumerable<PlaceFill> above, Func<Vector2, bool> ground, Func<Vector2, bool> cheap, Func<Vector2, bool> dear, int perApart = 4)
        {
            Rule = r; share = laidShare; this.seed = seed; this.start = start; this.box = box; this.above = new List<PlaceFill>(above).ToArray(); this.ground = ground; this.cheap = cheap; this.dear = dear; salt = PlaceChooser.Salt(r.Id);
            CellM = Mathf.Floor(Mathf.Max(8f, (r.Count > 0 ? 200f : r.ApartM) / perApart) * PerM) / PerM; // whole quarter metres, as the spots
            reach = Mathf.CeilToInt(r.ApartM / CellM);
        }
        float H(int x, int z, uint draw) => PlaceChooser.H01(seed, salt, x, z, draw);
        // A place's number IS where it lies: the land's own metres in quarters, 16 bits each way. So a number says the same spot whatever the sheet's numbers are, and a changed place can be found again from its number alone after a tuning
        const float PerM = 4f; const int Low = 4096; /* the land may begin 1024 m before its 0 and reach to 15360 m */ int Quarter(int c, float h) { int n = Mathf.RoundToInt(CellM * PerM); return c * n + Mathf.Min(n - 1, (int)(h * n)); } // whole numbers: a spot never rounds over into the next cell
       
        int Qx(int x, int z) => Quarter(x, H(x, z, 1)); int Qz(int x, int z) => Quarter(z, H(x, z, 2));
        Vector2 At(int x, int z) => new Vector2(Qx(x, z) / PerM - start.x, Qz(x, z) / PerM - start.y);
        /// <summary>Where the place of this number lies, game metres; "start" as in the constructor. Needs no sheet and no fill</summary>
        public static Vector2 Where(int id, Vector2 start) => new Vector2(((id >> 16 & 0xFFFF) - Low) / PerM - start.x, ((id & 0xFFFF) - Low) / PerM - start.y);
        /// <summary>Can every spot of this land have a number</summary>
        public static bool Fits(Rect box, Vector2 start) => box.xMin + start.x >= -1000f && box.yMin + start.y >= -1000f && box.xMax + start.x <= 15300f && box.yMax + start.y <= 15300f;
        (int X, int Z) CellOf(int id) => (Mathf.FloorToInt(((id >> 16 & 0xFFFF) - Low) / PerM / CellM), Mathf.FloorToInt(((id & 0xFFFF) - Low) / PerM / CellM));
        static long Key(int x, int z) => (long)x << 32 | (uint)z;
        int Cx(float gameX) => Mathf.FloorToInt((gameX + start.x) / CellM); int Cz(float gameZ) => Mathf.FloorToInt((gameZ + start.y) / CellM);
        bool Before(int x, int z, float rank, int ox, int oz) { float o = H(ox, oz, 3); return o != rank ? o < rank : oz != z ? oz < z : ox < x; } // o goes before
        PlaceSpot Spot(int x, int z) => new PlaceSpot { Row = Rule.Id, Id = Qx(x, z) + Low << 16 | Qz(x, z) + Low & 0xFFFF, At = At(x, z), TurnDeg = H(x, z, 4) * 360f };
        bool Stands(Vector2 p)
        {
            if (!ground(p)) return false; OnGround++; foreach (var q in above) { float m = Off(q); if (m > 0f && q.Any(p, m)) { Near++; return false; } }
            if (!cheap(p)) { Wet++; return false; } return true;
        }
        bool Is(int x, int z)
        {
            long k = Key(x, z); if (found.TryGetValue(k, out bool was)) return was; var p = At(x, z); bool ok = Stands(p);
            if (ok)
            {
                float rank = H(x, z, 3), apart = Rule.ApartM * Rule.ApartM;
                for (int j = -reach; ok && j <= reach; j++) for (int i = -reach; ok && i <= reach; i++) if ((i != 0 || j != 0) && Before(x, z, rank, x + i, z + j) && (At(x + i, z + j) - p).sqrMagnitude < apart && Is(x + i, z + j)) { ok = false; Crowded++; }
                if (ok && !dear(p)) { ok = false; Steep++; } if (ok) Found++;
            }
            return found[k] = ok;
        }
        // a landmark: the first spots of the whole land by rank that pass, as many as its count
        List<PlaceSpot> Marks()
        {
            if (marks != null) return marks; marks = new List<PlaceSpot>(); var l = new List<(float Rank, int X, int Z)>(); for (int z = Cz(box.yMin); z <= Cz(box.yMax); z++) for (int x = Cx(box.xMin); x <= Cx(box.xMax); x++) l.Add((H(x, z, 3), x, z));
            l.Sort((a, b) => a.Rank != b.Rank ? a.Rank.CompareTo(b.Rank) : a.Z != b.Z ? a.Z.CompareTo(b.Z) : a.X.CompareTo(b.X));
            foreach (var c in l) { if (marks.Count >= Rule.Count) break; var p = At(c.X, c.Z); if (marks.Exists(m => (m.At - p).sqrMagnitude < Rule.ApartM * Rule.ApartM) || !Stands(p)) continue; if (dear(p)) { marks.Add(Spot(c.X, c.Z)); Found++; } else Steep++; }
            return marks;
        }
        /// <summary>Is a place of this row, laid or spare, within m of p</summary>
        public bool Any(Vector2 p, float m, Func<Vector2, bool> lost = null)
        {
            if (Rule.Count > 0) return Marks().Exists(q => (q.At - p).sqrMagnitude < m * m && (lost == null || !lost(q.At)));
            for (int z = Cz(p.y - m); z <= Cz(p.y + m); z++) for (int x = Cx(p.x - m); x <= Cx(p.x + m); x++) if ((At(x, z) - p).sqrMagnitude < m * m && Is(x, z) && (lost == null || !lost(At(x, z)))) return true; return false;
        }
        /// <summary>The row's places in this part of the land (game metres), laid and spare</summary>
        public List<PlaceSpot> In(Rect r)
        {
            if (Rule.Count > 0) return Marks().FindAll(q => r.Contains(q.At)); var l = new List<PlaceSpot>();
            for (int z = Cz(r.yMin); z <= Cz(r.yMax); z++) for (int x = Cx(r.xMin); x <= Cx(r.xMax); x++) if (r.Contains(At(x, z)) && Is(x, z)) l.Add(Spot(x, z)); return l;
        }
        const int Block = 12; readonly Dictionary<long, HashSet<int>> laid = new Dictionary<long, HashSet<int>>(); static int Down(int a) => a >= 0 ? a / Block : -((Block - 1 - a) / Block);
        /// <summary>Laid at the start of a world, or spare. Decided for the place's block alone, so the rest of the land need not be known</summary>
        public bool Laid(PlaceSpot s)
        {
            if (Rule.Count > 0 || LaidShare >= 1f) return true; var c = CellOf(s.Id); int bx = Down(c.X), bz = Down(c.Z); long k = Key(bx, bz);
            if (!laid.TryGetValue(k, out var set))
            {
                var l = new List<(float Draw, int Id)>(); for (int z = bz * Block; z < (bz + 1) * Block; z++) for (int x = bx * Block; x < (bx + 1) * Block; x++) if (Is(x, z)) l.Add((H(x, z, 5), Spot(x, z).Id));
                l.Sort((a, b) => a.Draw != b.Draw ? a.Draw.CompareTo(b.Draw) : a.Id.CompareTo(b.Id)); int n = Mathf.Max(1, Mathf.FloorToInt(l.Count * LaidShare + H(bx, bz, 6))); // the odd part of a place by a draw: over the land the share comes out right
                laid[k] = set = new HashSet<int>(); for (int i = 0; i < l.Count && i < n; i++) set.Add(l[i].Id);
            }
            return set.Contains(s.Id);
        }

        // ---- the sheet: Tables/places_fill.csv ----
        internal static TableSpec Spec() => new TableSpec("places_fill")
            .Whole("count", 0, 100, true, 0)                // only for a true one-off landmark; empty: as many as fit
            .Number("apart_m", 0f, 12000f)
            .Number("laid_share", 0.01f, 1f, true, 1f)      // the share of the found places that is laid; the rest is spare, for coming back
            .Number("slope_deg", 1f, 90f).Number("slope_reach_m", 0f, 60f).Number("slope_mean_m", 0f, 200f, true, 0f).Number("water_m", 0f, 60f) // as in places.csv
            .Text("ground", 40).Number("foot_m", 0.1f, 60f).Number("walk_m", 0f, 20f) // its own size as a circle, and the room to walk round it: no tree stands in the two together
            .Number("clear_m", 0f, 2000f, true, 0f)         // how far every other kind stays off it: the landmark; empty: footprints only
            .Number("back_days", 0f, 10000f, true, 0f).Text("note", 200, true);

        /// <summary>One fill for each row, in the sheet's order</summary>
        public static List<PlaceFill> All(Table t, int seed, TerrainGen g, Dictionary<string, Func<float, float, bool>> grounds, List<string> faults, Action<PlaceRule> change = null, int perApart = 4)
        {
            var l = new List<PlaceFill>(); var v = g.Valley; if (v == null) { faults.Add("PLACE-4: this land has no map"); return l; } var box = LandBiome.Box(v); if (!Fits(box, v.SpawnM)) { faults.Add("PLACE-4: this land is too wide for the places' numbers (15 km)"); return l; }
            foreach (var r in t.Rows)
            {
                var p = new PlaceRule { Id = r.Id, Count = r.Whole("count"), ApartM = r.Number("apart_m"), From = "", SeenBy = "", SlopeDeg = r.Number("slope_deg"), SlopeReachM = r.Number("slope_reach_m"), SlopeMeanM = r.Number("slope_mean_m"), WaterM = r.Number("water_m"), Ground = r.Text("ground"), ClearM = r.Number("clear_m"), BackDays = r.Number("back_days") };
                string no = !grounds.TryGetValue(p.Ground, out var on) ? $"this world does not know the ground \"{p.Ground}\"" : p.Count == 0 && p.ApartM < 8f ? $"a row without a count needs apart_m of 8 or more, not {p.ApartM}" : null;
                if (no != null) { faults.Add(string.Format(CultureInfo.InvariantCulture, "TABLE places_fill.csv refused row: line {0} (id {1}): {2}", r.Line, r.Id, no)); continue; }
                change?.Invoke(p); l.Add(new PlaceFill(p, r.Number("laid_share"), seed, v.SpawnM, box, l, q => on(q.x, q.y), q => g.WaterLevel(q.x, q.y) <= g.Height(q.x, q.y) && (p.SlopeMeanM > 0f || g.SlopeDeg(q.x, q.y) <= p.SlopeDeg), q => LandAsk.Dry(g, q.x, q.y, p.WaterM) && LandAsk.Level(g, p, q.x, q.y), perApart) { FootM = r.Number("foot_m"), WalkM = r.Number("walk_m") });
            }
            return l;
        }

        /// <summary>
        /// Where no tree may stand: in the footprint and the walking room of every place, laid or spare (a thing that comes back needs its room too, and no tree goes later). For DeadForest.KeepFree, beside the crash's own answer: the forest's rule then has no tree there,
        /// so nothing that asks it (the drawn trees, the axe's, the litter) ever knows of one. "lost": places the wreck took away keep their trees. The forest asks from worker threads, so one at a time.
        /// </summary>
        public static Func<float, float, bool> TreesOff(List<PlaceFill> fills, Func<float, float, bool> crash = null, Func<Vector2, bool> lost = null)
        {
            var one = new object(); return (x, z) =>
            {
                if (crash != null && crash(x, z)) return true; var p = new Vector2(x, z);
                lock (one) { foreach (var f in fills) if (f.Any(p, f.RoomM, lost)) return true; } return false;
            };
        }
        /// <summary>Which sheet a world uses. A save holds the text of the sheet it was made with (about 1 KB), so both answers are one row: tuned numbers reach an old world, or it keeps its own</summary>
        public static string SheetOf(string saved, string now, bool tunedReachesOld) => string.IsNullOrEmpty(saved) || tunedReachesOld ? now : saved;
    }
}
