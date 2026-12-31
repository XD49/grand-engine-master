using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

namespace GE.Survival.Place
{
    public enum PlaceAnswer { NotYet, Found, None }

    /// <summary>
    /// PLACE-4 in play: the places of one world, by pages of 512 m, and what he changed. Where a tree may stand and which places exist hangs only on the seed, the sheets this world has known and the ground he had seen under each,
    /// never on what he takes, so no tree goes or comes while he plays.
    ///   A SHEET the world has known: the text of places_fill.csv in short. Tuned numbers put a new one behind the old. Ground he saw under an old sheet keeps that sheet's places and trees;
    ///   a later sheet adds a place there only where no trunk and no litter lies in its footprint, and takes no tree away. Ground he has not seen has the last sheet's places in full.
    /// Pages may be made on a worker. The fills remember their answers, so they are asked one at a time (lock); a finished page is only read. What he changed (Take, Settle ...) belongs to the main thread.
    /// </summary>
    public sealed class LandPlaces
    {
        public const float PageM = 512f, SeenM = 64f, LitterM = 7f; /* litter lies up to 7 m from its trunk */ public const int MostSheets = 16; const float PartM = 64f, BucketM = 32f; const int Low = 1024, SeenN = 256, PagesWide = 64;
        enum State : byte { Taken = 1, Free = 2, Here = 3 }
        sealed class Changed { public State Is; public double AtS; public Vector2 At; public float Turn; }
        struct Placed { public PlaceSpot S; public bool Laid; public int Sheet; }
        struct Ring { public Vector2 At; public float M; }
        sealed class Page { public List<Ring>[] Off; public volatile Dictionary<string, List<Placed>> Kinds; }

        readonly Vector2 start; readonly Rect box; readonly List<string> sheets; readonly List<PlaceFill>[] fills; readonly ushort[] seen; readonly Func<PlaceFill, Vector2, bool> lost; readonly object one = new object(); readonly float roomMost;
        ConcurrentDictionary<int, Page> pages = new ConcurrentDictionary<int, Page>(); readonly Dictionary<(string Kind, int Id), Changed> changed = new Dictionary<(string, int), Changed>(); readonly List<Ring> savedRings = new List<Ring>();
        /// <summary>Is there a trunk, standing or lying, within m of p. Asked only of ground seen under an older sheet</summary>
        public Func<Vector2, float, bool> Trunk;
        /// <summary>A place no thing may lie on, whatever the sheet says (a sleeper, a tree of the wreck's). Main thread</summary>
        public Func<string, Vector2, float, bool> Never;
        /// <summary>Ground where nothing may come back (what he built, his wood). Main thread</summary>
        public Func<Vector2, float, bool> Busy;
        public int Pages => pages.Count; public int Sheets => sheets.Count; public int Changes => changed.Count; public int Now => sheets.Count - 1; public string SheetNow => sheets[Now];
        /// <summary>Tree questions to ground whose page was not made, all and on the main thread, and the longest of those, ms</summary>
        public int Late, LateMain; public double LateMainMs; readonly int main = System.Threading.Thread.CurrentThread.ManagedThreadId;

        /// <param name="sheets">every sheet this world has known, the one in force last; "" = the ground was seen without places</param>
        /// <param name="seen">null: nothing seen yet</param>
        public LandPlaces(Vector2 start, Rect box, List<string> sheets, ushort[] seen, Func<string, List<PlaceFill>> make, Func<PlaceFill, Vector2, bool> lost)
        {
            this.start = start; this.box = box; this.sheets = sheets; this.seen = seen ?? new ushort[SeenN * SeenN]; this.lost = lost ?? ((_, __) => false); fills = new List<PlaceFill>[sheets.Count];
            for (int v = 0; v < sheets.Count; v++) { fills[v] = sheets[v].Length == 0 ? new List<PlaceFill>() : make(sheets[v]); foreach (var f in fills[v]) roomMost = Mathf.Max(roomMost, f.RoomM); }
        }

        // ---- the ground he has seen, by squares of 64 m, and under which sheets ----
        static int Sq(float a) => Mathf.FloorToInt((a + Low) / SeenM);
        // walked by whole squares, never by metres: "z = Min(z + 64, end)" until "z >= end" does not end where the machine holds "end" finer than z (Unity's Mono did, 31 Dec)
        int SeenAt(float x, float z) => SeenCell(Sq(x + start.x), Sq(z + start.y)); static int SeenCell(int i, int j) { return i < 0 || j < 0 || i >= SeenN || j >= SeenN ? -1 : j * SeenN + i; }
        int First(int cell) { int m = cell < 0 ? 0 : seen[cell]; if (m == 0) return Now; int v = 0; while ((m & 1) == 0) { m >>= 1; v++; } return v; }
        /// <summary>He is here: the ground within m counts as seen</summary>
        public void See(Vector2 p, float m) => Mark(Round(p, m), Now);
        /// <summary>He saw this ground before the world knew any sheet</summary>
        public void SawWithout(Rect r) => Mark(r, 0);
        void Mark(Rect r, int sheet)
        {
            int i1 = Sq(r.xMax + start.x), j1 = Sq(r.yMax + start.y); for (int j = Sq(r.yMin + start.y); j <= j1; j++) for (int i = Sq(r.xMin + start.x); i <= i1; i++) { int c = SeenCell(i, j); if (c >= 0) seen[c] |= (ushort)(1 << sheet); }
        }
        public int SeenCells { get { int n = 0; foreach (var s in seen) if (s != 0) n++; return n; } }

        // ---- which places there are ----
        List<PlaceSpot> In(PlaceFill f, Rect r) { lock (one) return f.In(r); }
        static Rect Round(Vector2 p, float m) => new Rect(p.x - m, p.y - m, 2f * m, 2f * m);
        static float Gap(PlaceFill f, PlaceFill q) => f.Rule.Id == q.Rule.Id ? f.Rule.ApartM : f.FootM + q.FootM + Mathf.Max(f.WalkM, q.WalkM);
        // its ground, whole, was first seen under this very sheet (or not yet), and no older thing stands too near: it is laid as at the start of a world, and its trees are out
        bool Clean(int v, PlaceFill f, Vector2 at)
        {
            if (sheets.Count == 1) return true; float m = f.RoomM; int i1 = Sq(at.x + m + start.x), j1 = Sq(at.y + m + start.y); for (int j = Sq(at.y - m + start.y); j <= j1; j++) for (int i = Sq(at.x - m + start.x); i <= i1; i++) if (First(SeenCell(i, j)) != v) return false;
            for (int o = 0; o < v; o++) foreach (var q in fills[o]) { float gap = Gap(f, q); foreach (var s in In(q, Round(at, gap))) if ((s.At - at).sqrMagnitude < gap * gap && !lost(q, s.At) && Clean(o, q, s.At)) return false; }
            return true;
        }
        // on ground seen under an older sheet: only where nothing is in its way
        bool Guest(int v, PlaceFill f, Vector2 at)
        {
            if (v == 0) return false; int c = SeenAt(at.x, at.y); if (v != Now && (c < 0 || (seen[c] & 1 << v) == 0)) return false; // a sheet he never saw this ground under laid nothing here
            for (int o = 0; o < v; o++) foreach (var q in fills[o]) { float gap = Gap(f, q); foreach (var s in In(q, Round(at, gap))) if ((s.At - at).sqrMagnitude < gap * gap && !lost(q, s.At) && (Clean(o, q, s.At) || Guest(o, q, s.At))) return false; }
            return Trunk == null || !Trunk(at, Mathf.Max(f.RoomM, f.FootM + LitterM));
        }

        // ---- pages ----
        static int Down(float a) => Mathf.FloorToInt(a / PageM);
        int KeyAt(Vector2 p) => Key(Down(p.x + start.x + Low), Down(p.y + start.y + Low)); static int Key(int i, int j) => j * PagesWide + i; Rect RectOf(int key) => new Rect(key % PagesWide * PageM - Low - start.x, key / PagesWide * PageM - Low - start.y, PageM, PageM);
        bool OnLand(int key) => RectOf(key).Overlaps(box);
        public bool Has(Vector2 p) => Done(KeyAt(p)); public bool Made(int key) => Done(key); bool Done(int key) => pages.TryGetValue(key, out var g) && g.Kinds != null;
        /// <summary>The pages that touch the square of 2 m x 2 m round p and are not made, the nearest first</summary>
        public void Missing(Vector2 p, float m, List<int> into)
        {
            into.Clear(); var a = p + start + new Vector2(Low, Low); for (int j = Mathf.Max(0, Down(a.y - m)); j <= Down(a.y + m); j++) for (int i = Mathf.Max(0, Down(a.x - m)); i <= Down(a.x + m); i++) { int k = Key(i, j); if (i < PagesWide && !Done(k) && OnLand(k)) into.Add(k); }
            into.Sort((x, y) => Far(RectOf(x), p).CompareTo(Far(RectOf(y), p)));
        }
        static float Far(Rect r, Vector2 p) => new Vector2(Mathf.Max(r.xMin - p.x, 0f, p.x - r.xMax), Mathf.Max(r.yMin - p.y, 0f, p.y - r.yMax)).magnitude;
        /// <summary>Works a page out, part by part, giving the lock back between the parts. Any thread; the same page twice gives the same</summary>
        public void MakePage(int key)
        {
            if (Done(key)) return; var r = RectOf(key); var grown = new Rect(r.xMin - roomMost, r.yMin - roomMost, PageM + 2f * roomMost, PageM + 2f * roomMost); var there = new List<(int V, PlaceFill F, PlaceSpot S)>(); var maybe = new List<(int V, PlaceFill F, PlaceSpot S)>(); int n = Mathf.CeilToInt(PageM / BucketM); var off = new List<Ring>[n * n];
            void Out(Vector2 at, float m) { for (int j = Mathf.Max(0, Mathf.FloorToInt((at.y - m - r.yMin) / BucketM)); j <= Mathf.Min(n - 1, Mathf.FloorToInt((at.y + m - r.yMin) / BucketM)); j++) for (int i = Mathf.Max(0, Mathf.FloorToInt((at.x - m - r.xMin) / BucketM)); i <= Mathf.Min(n - 1, Mathf.FloorToInt((at.x + m - r.xMin) / BucketM)); i++) (off[j * n + i] ??= new List<Ring>()).Add(new Ring { At = at, M = m }); }
            for (int v = 0; v < fills.Length; v++) foreach (var f in fills[v]) for (float z = grown.yMin; z < grown.yMax; z += PartM) for (float x = grown.xMin; x < grown.xMax; x += PartM)
                foreach (var s in In(f, Rect.MinMaxRect(x, z, Mathf.Min(x + PartM, grown.xMax), Mathf.Min(z + PartM, grown.yMax))))
                { if (lost(f, s.At)) continue; bool clean = Clean(v, f, s.At); if (clean) Out(s.At, f.RoomM); if (r.Contains(s.At)) (clean ? there : maybe).Add((v, f, s)); }
            foreach (var q in savedRings) Out(q.At, q.M); var page = new Page { Off = off }; pages[key] = page; // from here on the trees know; the places on seen ground ask the trees
            foreach (var c in maybe) if (Guest(c.V, c.F, c.S.At)) there.Add(c);
            var kinds = new Dictionary<string, List<Placed>>(); foreach (var c in there) { bool laid; lock (one) laid = c.F.Laid(c.S); if (!kinds.TryGetValue(c.F.Rule.Id, out var l)) kinds[c.F.Rule.Id] = l = new List<Placed>(); l.Add(new Placed { S = c.S, Laid = laid, Sheet = c.V }); }
            page.Kinds = kinds;
        }
        /// <summary>No tree may stand here: the footprint and the walking room of every place there is, laid or spare. Any thread. On ground whose page is not made it works out this one spot, so the answer is always the true one and never "not known"</summary>
        public bool TreesOff(float x, float z)
        {
            var p = new Vector2(x, z); int key = KeyAt(p);
            if (pages.TryGetValue(key, out var g)) { var r = RectOf(key); int n = Mathf.CeilToInt(PageM / BucketM), i = Mathf.Clamp((int)((x - r.xMin) / BucketM), 0, n - 1), j = Mathf.Clamp((int)((z - r.yMin) / BucketM), 0, n - 1); var l = g.Off[j * n + i]; if (l != null) foreach (var q in l) if ((q.At - p).sqrMagnitude < q.M * q.M) return true; return false; }
            System.Threading.Interlocked.Increment(ref Late); bool mine = System.Threading.Thread.CurrentThread.ManagedThreadId == main; long t0 = mine ? System.Diagnostics.Stopwatch.GetTimestamp() : 0; bool yes = Ask(p);
            if (mine) { LateMain++; LateMainMs = Math.Max(LateMainMs, (System.Diagnostics.Stopwatch.GetTimestamp() - t0) * 1000.0 / System.Diagnostics.Stopwatch.Frequency); } return yes;
        }
        /// <summary>May trees whose foot is in this part of the land have another answer in the other world? Yes too where a page is not made in both</summary>
        public bool OtherTrees(LandPlaces o, Rect r) { if (ReferenceEquals(pages, o.pages)) return false; var a = new HashSet<(Vector2, float)>(); var b = new HashSet<(Vector2, float)>(); return !Rings(r, a) || !o.Rings(r, b) || !a.SetEquals(b); }
        bool Rings(Rect r, HashSet<(Vector2, float)> into)
        {
            for (int j = Down(r.yMin + start.y + Low); j <= Down(r.yMax + start.y + Low); j++) for (int i = Down(r.xMin + start.x + Low); i <= Down(r.xMax + start.x + Low); i++)
            {
                if (i < 0 || j < 0 || i >= PagesWide || !OnLand(Key(i, j))) continue; if (!pages.TryGetValue(Key(i, j), out var g)) return false; foreach (var l in g.Off) if (l != null) foreach (var q in l) if (Far(r, q.At) < q.M) into.Add((q.At, q.M));
            }
            return true;
        }
        bool Ask(Vector2 p)
        {
            foreach (var q in savedRings) if ((q.At - p).sqrMagnitude < q.M * q.M) return true;
            for (int v = 0; v < fills.Length; v++) foreach (var f in fills[v]) foreach (var s in In(f, Round(p, f.RoomM))) if ((s.At - p).sqrMagnitude < f.RoomM * f.RoomM && !lost(f, s.At) && Clean(v, f, s.At)) return true; return false;
        }

        // ---- the two calls ----
        PlaceFill Row(string kind) => fills[Now].Find(f => f.Rule.Id == kind); public float BackDays(string kind) => Row(kind)?.Rule.BackDays ?? 0f; public bool Knows(string kind) => Row(kind) != null;
        // THE TWO RULES OF AN OLD SAVE, 1: what he changed keeps the spacing round it free of places a later sheet adds
        bool Shut(string kind, in Placed p) { if (sheets.Count == 1 || p.Sheet != Now) return false; float m = Row(kind)?.Rule.ApartM ?? 0f; foreach (var c in changed) if (c.Key.Kind == kind && c.Value.Is != State.Free && c.Key.Id != p.S.Id && (c.Value.At - p.S.At).sqrMagnitude < m * m) return true; return false; }
        bool Bad(string kind, Vector2 at) => Never != null && Never(kind, at, Row(kind)?.RoomM ?? 0f);
        /// <summary>What lies in this part of the land now, of one kind: laid by the seed and not taken, or come back there. False: not worked out yet, "into" is left as it was; the pages still missing are in "need"</summary>
        public bool Laid(string kind, Rect area, List<PlaceSpot> into, List<int> need = null)
        {
            bool all = true; int i0 = Down(area.xMin + start.x + Low), i1 = Down(area.xMax + start.x + Low), j0 = Down(area.yMin + start.y + Low), j1 = Down(area.yMax + start.y + Low);
            for (int j = j0; j <= j1; j++) for (int i = i0; i <= i1; i++) if (i >= 0 && j >= 0 && i < PagesWide && !Done(Key(i, j)) && OnLand(Key(i, j))) { all = false; need?.Add(Key(i, j)); }
            if (!all) return false;
            for (int j = j0; j <= j1; j++) for (int i = i0; i <= i1; i++) if (i >= 0 && j >= 0 && i < PagesWide && pages.TryGetValue(Key(i, j), out var g) && g.Kinds != null && g.Kinds.TryGetValue(kind, out var l)) foreach (var p in l) if (p.Laid && area.Contains(p.S.At) && !changed.ContainsKey((kind, p.S.Id)) && !Shut(kind, p) && !Bad(kind, p.S.At)) into.Add(p.S);
            foreach (var c in changed) if (c.Key.Kind == kind && c.Value.Is == State.Here && area.Contains(c.Value.At)) into.Add(Of(c)); return true;
        }
        static PlaceSpot Of(KeyValuePair<(string Kind, int Id), Changed> c) => new PlaceSpot { Row = c.Key.Kind, Id = c.Key.Id, At = c.Value.At, TurnDeg = c.Value.Turn };
        /// <summary>Where an emptied one comes back: the free spare of its kind nearest to it, further than awayM from him. Changes nothing (Settle does). None: nowhere in the land, it stays empty</summary>
        public PlaceAnswer NextSpare(string kind, int emptied, Vector2 him, float awayM, out PlaceSpot spot, List<int> need = null)
        {
            spot = default; var from = PlaceFill.Where(emptied, start); float best = float.MaxValue; var a = from + start + new Vector2(Low, Low); int ci = Down(a.x), cj = Down(a.y); float edge = Mathf.Min(Mathf.Min(a.x - ci * PageM, (ci + 1) * PageM - a.x), Mathf.Min(a.y - cj * PageM, (cj + 1) * PageM - a.y));
            for (int ring = 0; ring < PagesWide; ring++)
            {
                bool all = true, land = false; for (int j = cj - ring; j <= cj + ring; j++) for (int i = ci - ring; i <= ci + ring; i++)
                {
                    if (Mathf.Max(Mathf.Abs(i - ci), Mathf.Abs(j - cj)) != ring || i < 0 || j < 0 || i >= PagesWide || !OnLand(Key(i, j))) continue; land = true; if (!Done(Key(i, j))) { all = false; need?.Add(Key(i, j)); continue; }
                    if (!pages[Key(i, j)].Kinds.TryGetValue(kind, out var l)) continue;
                    foreach (var p in l)
                    {
                        float d = (p.S.At - from).sqrMagnitude; if (d >= best || p.S.Id == emptied || (changed.TryGetValue((kind, p.S.Id), out var c) ? c.Is != State.Free : p.Laid)) continue;
                        if ((p.S.At - him).sqrMagnitude <= awayM * awayM || Shut(kind, p) || Bad(kind, p.S.At) || Busy != null && Busy(p.S.At, Row(kind)?.RoomM ?? 0f)) continue; best = d; spot = p.S;
                    }
                }
                if (!all) { spot = default; return PlaceAnswer.NotYet; } float sure = ring * PageM + edge; if (best <= sure * sure) return PlaceAnswer.Found; if (!land && ring > 0) break;
            }
            return best < float.MaxValue ? PlaceAnswer.Found : PlaceAnswer.None;
        }

        // ---- what he changed ----
        void Set(string kind, int id, State s, double atS, float turn) { if (changed.TryGetValue((kind, id), out var c)) { c.Is = s; c.AtS = atS; if (turn >= 0f) c.Turn = turn; } else changed[(kind, id)] = new Changed { Is = s, AtS = atS, At = PlaceFill.Where(id, start), Turn = Mathf.Max(0f, turn) }; }
        /// <summary>He emptied it. Its spacing stays free until it has come back elsewhere</summary>
        public void Take(string kind, int id, double nowS) => Set(kind, id, State.Taken, nowS, -1f);
        /// <summary>It is changed but still there (half thawed): a later sheet may not take it away</summary>
        public void Keep(PlaceSpot s, double nowS) => Set(s.Row, s.Id, State.Here, nowS, s.TurnDeg);
        /// <summary>The emptied one lies at this spot now; its old place is a spare for others</summary>
        public void Settle(string kind, int emptied, PlaceSpot at, double nowS) { Set(kind, emptied, State.Free, nowS, -1f); Set(kind, at.Id, State.Here, nowS, at.TurnDeg); }
        /// <summary>The emptied ones that have not come back, with when it was</summary>
        public void Emptied(string kind, List<(int Id, double AtS)> into) { foreach (var c in changed) if (c.Key.Kind == kind && c.Value.Is == State.Taken) into.Add((c.Key.Id, c.Value.AtS)); }

        // ---- the save: the sheets it has known, the seen ground, what he changed. Whole, wherever he is ----
        const int Form = 1;
        public float[] Save()
        {
            using var ms = new MemoryStream(); using (var w = new BinaryWriter(ms, Encoding.UTF8, true))
            {
                w.Write(Form); w.Write((byte)sheets.Count); foreach (var s in sheets) w.Write(s); w.Write(SeenCells); for (int k = 0; k < seen.Length; k++) if (seen[k] != 0) { w.Write((ushort)k); w.Write(seen[k]); }
                var kinds = new List<string>(); foreach (var c in changed) if (!kinds.Contains(c.Key.Kind)) kinds.Add(c.Key.Kind); w.Write((byte)kinds.Count); foreach (var k in kinds) w.Write(k); w.Write(changed.Count);
                foreach (var c in changed) { w.Write((byte)kinds.IndexOf(c.Key.Kind)); w.Write(c.Key.Id); w.Write((byte)c.Value.Is); w.Write(c.Value.AtS); w.Write((ushort)Mathf.RoundToInt(Mathf.Repeat(c.Value.Turn, 360f) * 100f)); }
            }
            var b = ms.ToArray(); var f = new float[1 + (b.Length + 2) / 3]; f[0] = b.Length; for (int k = 0; k < b.Length; k++) f[1 + k / 3] += b[k] * (k % 3 == 0 ? 1f : k % 3 == 1 ? 256f : 65536f); return f; // three bytes a float: whole numbers it holds exactly
        }
        /// <summary>The world of a save. "tuned": the sheet in force now counts in it from here on (yes), or it keeps its own. Null and why: not a save of this form</summary>
        public static LandPlaces Load(float[] f, string sheetNow, bool tuned, Vector2 start, Rect box, Func<string, List<PlaceFill>> make, Func<PlaceFill, Vector2, bool> lost, out string say)
        {
            say = ""; try
            {
                var b = new byte[(int)f[0]]; for (int k = 0; k < b.Length; k++) b[k] = (byte)((int)f[1 + k / 3] >> 8 * (k % 3)); using var r = new BinaryReader(new MemoryStream(b), Encoding.UTF8);
                int form = r.ReadInt32(); if (form != Form) { say = $"a save of form {form}, not {Form}"; return null; }
                var sheets = new List<string>(); for (int n = r.ReadByte(); n > 0; n--) sheets.Add(r.ReadString()); var seen = new ushort[SeenN * SeenN]; for (int n = r.ReadInt32(); n > 0; n--) { int k = r.ReadUInt16(); seen[k] = r.ReadUInt16(); }
                if (PlaceFill.SheetOf(sheets[sheets.Count - 1], sheetNow, tuned) != sheets[sheets.Count - 1]) { if (sheets.Count < MostSheets) { sheets.Add(sheetNow); say = $"its sheet was tuned, the world now knows {sheets.Count}"; } else say = $"this world has known {MostSheets} sheets, the most it can hold: it stays with its last one"; }
                var l = new LandPlaces(start, box, sheets, seen, make, lost); var kinds = new List<string>(); for (int n = r.ReadByte(); n > 0; n--) kinds.Add(r.ReadString());
                for (int n = r.ReadInt32(); n > 0; n--) { string kind = kinds[r.ReadByte()]; int id = r.ReadInt32(); var s = (State)r.ReadByte(); double at = r.ReadDouble(); l.Set(kind, id, s, at, r.ReadUInt16() / 100f); }
                l.Saved(); return l;
            }
            catch (Exception e) when (e is EndOfStreamException || e is IndexOutOfRangeException || e is ArgumentException || e is IOException || e is FormatException) { say = "it cannot be read: " + e.Message; return null; }
        }
        // THE TWO RULES OF AN OLD SAVE, 2: no tree at a changed place, also when no sheet of this world gives it any more. (Where a sheet does, its own rule has said so already.)
        void Saved()
        {
            foreach (var c in changed)
            {
                var at = c.Value.At; bool known = false; for (int v = 0; !known && v < fills.Length; v++) foreach (var f in fills[v]) if (f.Rule.Id == c.Key.Kind) { foreach (var s in In(f, Round(at, 0.2f))) known |= s.Id == c.Key.Id; break; }
                var row = Row(c.Key.Kind); if (!known && row != null) savedRings.Add(new Ring { At = at, M = row.RoomM });
            }
        }
        public bool OddTrees => sheets.Count > 1 || savedRings.Count > 0;
        /// <summary>The same land under the same one sheet: the pages made are good here too</summary>
        public bool PagesFrom(LandPlaces o) { if (OddTrees || o.OddTrees || o.SheetNow != SheetNow) return false; pages = o.pages; return true; }

        // ---- the sheet in short: only what decides where a place lies, so a changed note or back_days is not another sheet ----
        public static string Short(IEnumerable<PlaceFill> rows)
        {
            var sb = new StringBuilder("id,count,apart_m,laid_share,slope_deg,slope_reach_m,slope_mean_m,water_m,ground,foot_m,walk_m,clear_m,back_days,note\n"); string N(float f) => f.ToString("0.####", CultureInfo.InvariantCulture);
            foreach (var f in rows) { var r = f.Rule; sb.Append(string.Join(",", r.Id, r.Count, N(r.ApartM), N(f.LaidShare), N(r.SlopeDeg), N(r.SlopeReachM), N(r.SlopeMeanM), N(r.WaterM), r.Ground, N(f.FootM), N(f.WalkM), N(r.ClearM), "0", "")).Append('\n'); } return sb.ToString();
        }
    }
}
