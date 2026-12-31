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
    /// A place is laid or spare by its own draw (laid_share): the spare ones are where a taken thing comes back.
    /// </summary>
    public sealed class PlaceFill
    {
        public readonly PlaceRule Rule; public readonly float CellM, LaidShare; readonly int seed, reach; readonly uint salt; readonly Vector2 start; readonly PlaceFill[] above;
        readonly Func<Vector2, bool> ground, cheap, dear; readonly Dictionary<long, bool> found = new Dictionary<long, bool>(); List<PlaceSpot> marks; readonly Rect box;
        public int OnGround, Near, Crowded, Wet, Steep, Found; // what became of the spots asked so far

        /// <param name="start">where the game's 0, 0 lies in the land's own metres</param>
        /// <param name="box">the land, in the game's metres: only a row with a count needs it</param>
        /// <param name="above">the rows ClearM keeps off</param>
        public PlaceFill(PlaceRule r, float laidShare, int seed, Vector2 start, Rect box, IEnumerable<PlaceFill> above, Func<Vector2, bool> ground, Func<Vector2, bool> cheap, Func<Vector2, bool> dear, int perApart = 4)
        {
            Rule = r; LaidShare = laidShare; this.seed = seed; this.start = start; this.box = box; this.above = r.ClearM > 0f ? new List<PlaceFill>(above).ToArray() : new PlaceFill[0]; this.ground = ground; this.cheap = cheap; this.dear = dear; salt = PlaceChooser.Salt(r.Id);
            CellM = Mathf.Max(8f, (r.Count > 0 ? 200f : r.ApartM) / perApart); reach = Mathf.CeilToInt(r.ApartM / CellM);
        }
        float H(int x, int z, uint draw) => PlaceChooser.H01(seed, salt, x, z, draw);
        Vector2 At(int x, int z) => new Vector2((x + H(x, z, 1)) * CellM - start.x, (z + H(x, z, 2)) * CellM - start.y);
        static long Key(int x, int z) => (long)x << 32 | (uint)z;
        int Cx(float gameX) => Mathf.FloorToInt((gameX + start.x) / CellM); int Cz(float gameZ) => Mathf.FloorToInt((gameZ + start.y) / CellM);
        bool Before(int x, int z, float rank, int ox, int oz) { float o = H(ox, oz, 3); return o != rank ? o < rank : oz != z ? oz < z : ox < x; } // o goes before
        PlaceSpot Spot(int x, int z) => new PlaceSpot { Row = Rule.Id, Id = (x & 0xFFFF) << 16 | z & 0xFFFF, At = At(x, z), TurnDeg = H(x, z, 4) * 360f };
        bool Stands(Vector2 p)
        {
            if (!ground(p)) return false; OnGround++; foreach (var q in above) if (q.Any(p, Rule.ClearM)) { Near++; return false; }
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
        public bool Any(Vector2 p, float m)
        {
            if (Rule.Count > 0) return Marks().Exists(q => (q.At - p).sqrMagnitude < m * m);
            for (int z = Cz(p.y - m); z <= Cz(p.y + m); z++) for (int x = Cx(p.x - m); x <= Cx(p.x + m); x++) if ((At(x, z) - p).sqrMagnitude < m * m && Is(x, z)) return true; return false;
        }
        /// <summary>The row's places in this part of the land (game metres), laid and spare</summary>
        public List<PlaceSpot> In(Rect r)
        {
            if (Rule.Count > 0) return Marks().FindAll(q => r.Contains(q.At)); var l = new List<PlaceSpot>();
            for (int z = Cz(r.yMin); z <= Cz(r.yMax); z++) for (int x = Cx(r.xMin); x <= Cx(r.xMax); x++) if (r.Contains(At(x, z)) && Is(x, z)) l.Add(Spot(x, z)); return l;
        }
        /// <summary>Laid at the start of a world, or spare. By the place's own draw, so it needs no count of the rest</summary>
        public bool Laid(PlaceSpot s) => Rule.Count > 0 || H((short)(s.Id >> 16), (short)(s.Id & 0xFFFF), 5) < LaidShare;

        // ---- the sheet: Tables/places_fill.csv ----
        internal static TableSpec Spec() => new TableSpec("places_fill")
            .Whole("count", 1, 100, true, 0)                // only for a true one-off landmark; empty: as many as fit
            .Number("apart_m", 0f, 12000f)
            .Number("laid_share", 0.01f, 1f, true, 1f)      // the share of the found places that is laid; the rest is spare, for coming back
            .Number("slope_deg", 1f, 90f).Number("slope_reach_m", 0f, 60f).Number("slope_mean_m", 0f, 200f, true, 0f).Number("water_m", 0f, 60f) // as in places.csv
            .Text("ground", 40).Number("clear_m", 0f, 2000f, true, 0f).Number("back_days", 0f, 10000f, true, 0f).Text("note", 200, true);

        /// <summary>One fill for each row, in the sheet's order</summary>
        public static List<PlaceFill> All(Table t, int seed, TerrainGen g, Dictionary<string, Func<float, float, bool>> grounds, List<string> faults, Action<PlaceRule> change = null, int perApart = 4)
        {
            var l = new List<PlaceFill>(); var v = g.Valley; if (v == null) { faults.Add("PLACE-4: this land has no map"); return l; } var box = LandBiome.Box(v);
            foreach (var r in t.Rows)
            {
                var p = new PlaceRule { Id = r.Id, Count = r.Whole("count"), ApartM = r.Number("apart_m"), From = "", SeenBy = "", SlopeDeg = r.Number("slope_deg"), SlopeReachM = r.Number("slope_reach_m"), SlopeMeanM = r.Number("slope_mean_m"), WaterM = r.Number("water_m"), Ground = r.Text("ground"), ClearM = r.Number("clear_m"), BackDays = r.Number("back_days") };
                string no = !grounds.TryGetValue(p.Ground, out var on) ? $"this world does not know the ground \"{p.Ground}\"" : p.Count == 0 && p.ApartM < 8f ? $"a row without a count needs apart_m of 8 or more, not {p.ApartM}" : null;
                if (no != null) { faults.Add(string.Format(CultureInfo.InvariantCulture, "TABLE places_fill.csv refused row: line {0} (id {1}): {2}", r.Line, r.Id, no)); continue; }
                change?.Invoke(p); l.Add(new PlaceFill(p, r.Number("laid_share"), seed, v.SpawnM, box, l, q => on(q.x, q.y), q => g.WaterLevel(q.x, q.y) <= g.Height(q.x, q.y) && (p.SlopeMeanM > 0f || g.SlopeDeg(q.x, q.y) <= p.SlopeDeg), q => LandAsk.Dry(g, q.x, q.y, p.WaterM) && LandAsk.Level(g, p, q.x, q.y), perApart));
            }
            return l;
        }
    }
}
