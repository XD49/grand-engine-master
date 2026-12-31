using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using GE.Survival.Core;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Place.Tests
{
    public class LandPlacesTests
    {
        static readonly Vector2 Map = new Vector2(4000f, 4000f); static readonly Rect Land = new Rect(-2000f, -2000f, 4000f, 4000f), Home = new Rect(-400f, -400f, 800f, 800f), Mid = new Rect(-1100f, -1100f, 2200f, 2200f); static readonly Vector2 Wreck = new Vector2(150f, 100f);
        static bool Ground(Vector2 p) => Mathf.Sin(p.x * 0.01f) + Mathf.Cos(p.y * 0.013f) > -0.4f; static bool Lost(PlaceFill f, Vector2 p) => (p - Wreck).sqrMagnitude < 60f * 60f;
        static string Sheet(float soldier = 90f, float crate = 150f) => "id,count,apart_m,laid_share,slope_deg,slope_reach_m,slope_mean_m,water_m,ground,foot_m,walk_m,clear_m,back_days,note\n" + FormattableString($"soldier,,{soldier},0.67,12,3,,8,forest,1.3,2.5,,2,\ncrate,,{crate},0.67,12,3,,8,forest,1.4,2.5,,3,\nold_hull,,450,,18,12,40,20,forest,10,3,,,\n");
        static string FormattableString(System.FormattableString s) => System.FormattableString.Invariant(s);
        static List<PlaceFill> Make(string text)
        {
            var t = TableReader.Parse(TableReader.Spec("places_fill"), text, "test"); Assert.IsFalse(t.Refused, string.Join("\n", t.Faults)); var l = new List<PlaceFill>();
            foreach (var r in t.Rows) l.Add(new PlaceFill(new PlaceRule { Id = r.Id, Count = r.Whole("count"), ApartM = r.Number("apart_m"), SlopeDeg = 12f, Ground = "forest" }, r.Number("laid_share"), 7, Map, Land, l, Ground, _ => true, _ => true) { FootM = r.Number("foot_m"), WalkM = r.Number("walk_m") }); return l;
        }
        static LandPlaces New(params string[] sheets) => new LandPlaces(Map, Land, sheets.ToList(), null, Make, Lost);
        static void All(LandPlaces l) { var n = new List<int>(); l.Missing(Vector2.zero, 2000f, n); foreach (int k in n) l.MakePage(k); }
        static List<PlaceSpot> Laid(LandPlaces l, string kind, Rect r) { var a = new List<PlaceSpot>(); Assert.IsTrue(l.Laid(kind, r, a)); return a; }
        static LandPlaces Again(LandPlaces l, string sheet, bool tuned = true, System.Func<Vector2, float, bool> trunk = null) { var n = LandPlaces.Load(l.Save(), sheet, tuned, Map, Land, Make, Lost, out var say); Assert.IsNotNull(n, say); n.Trunk = trunk; All(n); return n; }
        static IEnumerable<Vector2> Points(Rect r, float step = 7.3f) { for (float z = r.yMin; z < r.yMax; z += step) for (float x = r.xMin; x < r.xMax; x += step) yield return new Vector2(x, z); }
        static void SameTrees(LandPlaces a, LandPlaces b, Rect r) { foreach (var p in Points(r)) if (a.TreesOff(p.x, p.y) != b.TreesOff(p.x, p.y)) Assert.Fail($"another answer for a tree at {p}"); }

        [Test] public void ByPagesItIsTheFillAndTheWreckTakesItsPart()
        {
            var l = New(Sheet()); All(l); foreach (var f in Make(Sheet())) CollectionAssert.AreEquivalent(f.In(Mid).Where(s => f.Laid(s) && !Lost(f, s.At)).Select(s => s.Id), Laid(l, f.Rule.Id, Mid).Select(s => s.Id));
        }
        [Test] public void ATreeGetsTheSameAnswerBeforeAndAfterItsPageIsMade()
        {
            var l = New(Sheet()); All(l); var fresh = New(Sheet()); int n = 0; foreach (var p in Points(new Rect(-600f, -600f, 1200f, 1200f), 3.1f)) { bool a = fresh.TreesOff(p.x, p.y); if (a) n++; Assert.AreEqual(a, l.TreesOff(p.x, p.y), $"{p}"); } Assert.Greater(n, 300); Assert.Greater(fresh.Late, 0); Assert.AreEqual(0, l.Late); Assert.AreEqual(0, fresh.Pages);
        }
        [Test] public void AskedTooEarlyItSaysSoAndLeavesTheListAlone()
        {
            var l = New(Sheet()); var into = new List<PlaceSpot> { new PlaceSpot { Id = 5 } }; var need = new List<int>(); Assert.IsFalse(l.Laid("soldier", Home, into, need)); Assert.AreEqual(1, into.Count); Assert.Greater(need.Count, 0); Assert.AreEqual(0, l.Pages, "nothing is worked out by asking"); int id = Make(Sheet())[0].In(Home)[0].Id;
            var n2 = new List<int>(); Assert.AreEqual(PlaceAnswer.NotYet, l.NextSpare("soldier", id, Vector2.zero, 100f, out _, n2)); Assert.AreEqual(1, n2.Count, "first the emptied one's own page"); foreach (int k in need) l.MakePage(k); Assert.IsTrue(l.Laid("soldier", Home, into)); Assert.Greater(into.Count, 1);
        }
        [Test] public void ManyAtOnceGetWhatOneAloneGets()
        {
            var want = New(Sheet()); All(want); var l = New(Sheet()); var keys = new List<int>(); l.Missing(Vector2.zero, 2000f, keys); var pts = Points(Home, 5f).ToList(); var jobs = keys.Select(k => Task.Run(() => l.MakePage(k))).Concat(Enumerable.Range(0, 4).Select(i => Task.Run(() => { for (int k = i; k < pts.Count; k += 4) if (l.TreesOff(pts[k].x, pts[k].y) != want.TreesOff(pts[k].x, pts[k].y)) throw new System.Exception($"{pts[k]}"); }))).ToArray();
            Task.WaitAll(jobs); foreach (var kind in new[] { "soldier", "crate", "old_hull" }) CollectionAssert.AreEquivalent(Laid(want, kind, Mid).Select(s => s.Id), Laid(l, kind, Mid).Select(s => s.Id));
        }
        [Test] public void AnEmptiedOneComesBackAtTheNearestFreeSpareAwayFromHim()
        {
            var l = New(Sheet()); All(l); var f = Make(Sheet())[0]; var spare = f.In(Land).Where(s => !f.Laid(s) && !Lost(f, s.At)).ToList(); var a = Laid(l, "soldier", Home)[0]; var him = a.At;
            l.Take("soldier", a.Id, 10.0); Assert.IsFalse(Laid(l, "soldier", Home).Any(s => s.Id == a.Id)); var e = new List<(int Id, double AtS)>(); l.Emptied("soldier", e); Assert.AreEqual(1, e.Count); Assert.AreEqual(10.0, e[0].AtS);
            var want = spare.Where(s => (s.At - him).magnitude > 300f).OrderBy(s => (s.At - a.At).sqrMagnitude).ToList(); Assert.AreEqual(PlaceAnswer.Found, l.NextSpare("soldier", a.Id, him, 300f, out var at)); Assert.AreEqual(want[0].Id, at.Id);
            l.Busy = (p, m) => p == want[0].At; l.NextSpare("soldier", a.Id, him, 300f, out var second); Assert.AreEqual(want[1].Id, second.Id, "not on what he built"); l.Busy = null; l.Never = (k, p, m) => p == want[0].At; l.NextSpare("soldier", a.Id, him, 300f, out second); Assert.AreEqual(want[1].Id, second.Id); l.Never = null;
            l.Settle("soldier", a.Id, at, 20.0); var now = Laid(l, "soldier", Mid); Assert.IsTrue(now.Any(s => s.Id == at.Id && s.TurnDeg == at.TurnDeg)); Assert.IsFalse(now.Any(s => s.Id == a.Id)); e.Clear(); l.Emptied("soldier", e); Assert.AreEqual(0, e.Count);
            var b = now.Where(s => s.Id != at.Id).OrderBy(s => (s.At - a.At).sqrMagnitude).First(); l.Take("soldier", b.Id, 30.0); var free = spare.Where(s => s.Id != at.Id).Append(a).Where(s => (s.At - b.At).sqrMagnitude > 0f).OrderBy(s => (s.At - b.At).sqrMagnitude).First(); l.NextSpare("soldier", b.Id, new Vector2(1e5f, 0f), 1f, out var c); Assert.AreEqual(free.Id, c.Id, "the first one's old place is free for others");
            Assert.AreEqual(PlaceAnswer.None, l.NextSpare("old_hull", a.Id, him, 1f, out _), "a kind with no spare: it stays empty");
        }
        [Test] public void TheSaveHoldsAllHeChangedWhereverHeIs()
        {
            var l = New(Sheet()); All(l); l.See(Vector2.zero, 200f); var s = Laid(l, "soldier", Mid).OrderByDescending(q => q.At.sqrMagnitude).Take(3).ToList(); l.Take("soldier", s[0].Id, 123456.789); l.NextSpare("soldier", s[0].Id, Vector2.zero, 100f, out var to); l.Settle("soldier", s[0].Id, to, 200000.5); l.Take("crate", Laid(l, "crate", Mid)[0].Id, 5.0); l.Keep(s[1], 7.0);
            var n = Again(l, Sheet()); Assert.AreEqual(1, n.Sheets); Assert.AreEqual(l.SeenCells, n.SeenCells); Assert.AreEqual(l.Changes, n.Changes); Assert.IsFalse(n.OddTrees); foreach (var kind in new[] { "soldier", "crate", "old_hull" }) CollectionAssert.AreEquivalent(Laid(l, kind, Mid).Select(q => (q.Id, q.At)), Laid(n, kind, Mid).Select(q => (q.Id, q.At))); SameTrees(l, n, Home); Assert.IsTrue(New(Sheet()).PagesFrom(l));
        }
        [Test] public void ABrokenSaveIsRefusedNotThrown() { var f = New(Sheet()).Save(); f[1] = 77f; Assert.IsNull(LandPlaces.Load(f, Sheet(), true, Map, Land, Make, Lost, out var say)); Assert.IsNotEmpty(say); Assert.IsNull(LandPlaces.Load(new float[] { 900f, 1f }, Sheet(), true, Map, Land, Make, Lost, out say)); Assert.IsNotEmpty(say); }

        [Test] public void ATunedSpacingInAnOldSaveMovesNothingHeHasSeen([Values(60f, 130f)] float soldier, [Values(false, true)] bool trunks)
        {
            var l = New(Sheet()); All(l); for (float x = -300f; x <= 300f; x += 50f) l.See(new Vector2(x, 0f), 200f); var seen = new Rect(-480f, -180f, 960f, 360f); var old = Laid(l, "soldier", seen); var used = old[1]; l.Take("soldier", used.Id, 1.0);
            var n = Again(l, Sheet(soldier), true, (p, m) => trunks); Assert.AreEqual(2, n.Sheets); Assert.IsTrue(n.OddTrees); SameTrees(l, n, seen); var now = Laid(n, "soldier", seen); foreach (var s in old) Assert.AreEqual(s.Id != used.Id, now.Any(q => q.Id == s.Id), "what he saw stays until he uses it, what he used stays gone");
            var added = now.Where(q => !old.Any(s => s.Id == q.Id)).ToList(); if (trunks) Assert.AreEqual(0, added.Count, "a trunk or litter is in the way everywhere"); else if (soldier < 90f) Assert.Greater(added.Count, 0);
            foreach (var s in added) { Assert.GreaterOrEqual((s.At - used.At).magnitude, soldier - 0.01f, "nothing new near what he emptied"); foreach (var q in old) if (q.Id != used.Id) Assert.GreaterOrEqual((s.At - q.At).magnitude, soldier - 0.01f); }
            var far = new Rect(-1900f, 1000f, 3800f, 900f); var f = Make(Sheet(soldier))[0]; CollectionAssert.AreEquivalent(f.In(far).Where(f.Laid).Select(s => s.Id), Laid(n, "soldier", far).Select(s => s.Id), "ground he has not seen has the new numbers in full"); SameTrees(New(Sheet(soldier)), n, new Rect(-300f, 1200f, 600f, 600f));
            foreach (var p in Points(new Rect(-700f, -500f, 1400f, 1000f))) if (n.TreesOff(p.x, p.y) != New2(l, soldier).TreesOff(p.x, p.y)) Assert.Fail($"asked before its page is made, another answer at {p}");
            // and a third time: what he saw under the second sheet stays as well
            n.See(new Vector2(0f, 1200f), 200f); for (float x = -300f; x <= 300f; x += 50f) n.See(new Vector2(x, 0f), 200f); var seen2 = new Rect(-180f, 1020f, 360f, 360f); var third = Again(n, Sheet(200f), true, (p, m) => trunks); Assert.AreEqual(3, third.Sheets); SameTrees(n, third, seen); SameTrees(n, third, seen2); foreach (var s in now.Concat(Laid(n, "soldier", seen2))) Assert.IsTrue(Laid(third, "soldier", Land).Any(q => q.Id == s.Id), $"{s.At} vanished");
        }
        static LandPlaces cold; static LandPlaces New2(LandPlaces l, float soldier) { if (cold == null || cold.SheetNow != Sheet(soldier)) cold = LandPlaces.Load(l.Save(), Sheet(soldier), true, Map, Land, Make, Lost, out _); return cold; }
        [Test] public void OneRowKeepsAnOldWorldsOwnNumbers() { var l = New(Sheet()); All(l); l.See(Vector2.zero, 200f); var n = Again(l, Sheet(60f), false); Assert.AreEqual(1, n.Sheets); Assert.AreEqual(l.SheetNow, n.SheetNow); CollectionAssert.AreEquivalent(Laid(l, "soldier", Mid).Select(s => s.Id), Laid(n, "soldier", Mid).Select(s => s.Id)); }
        [Test] public void NoTreeStandsAtAChangedPlaceNoSheetKnows()
        {
            var l = New(Sheet()); All(l); var p = Points(Home, 11f).First(q => !l.TreesOff(q.x, q.y) && Ground(q)); int id = (int)((p.x + Map.x) * 4f) + 4096 << 16 | (int)((p.y + Map.y) * 4f) + 4096 & 0xFFFF; var at = PlaceFill.Where(id, Map); l.Keep(new PlaceSpot { Row = "soldier", Id = id, At = at }, 1.0);
            var n = Again(l, Sheet()); Assert.IsTrue(n.OddTrees); Assert.IsTrue(n.TreesOff(at.x + 3.7f, at.y)); Assert.IsFalse(n.PagesFrom(l)); Assert.IsTrue(Laid(n, "soldier", Home).Any(s => s.Id == id)); foreach (var q in Points(Home)) if ((q - at).magnitude > 3.9f) Assert.AreEqual(l.TreesOff(q.x, q.y), n.TreesOff(q.x, q.y));
        }
        [Test] public void GroundSeenBeforeTheSwitchKeepsItsTrees()
        {
            var l = New("", Sheet()); l.SawWithout(Home); l.Trunk = (p, m) => p.x < 0f; All(l); foreach (var p in Points(Home)) Assert.IsFalse(l.TreesOff(p.x, p.y)); var a = Laid(l, "soldier", Home); Assert.Greater(a.Count, 0); Assert.IsTrue(a.All(s => s.At.x >= 0f)); Assert.Greater(Points(new Rect(600f, 600f, 600f, 600f)).Count(p => l.TreesOff(p.x, p.y)), 0);
        }
        [Test] public void TheSheetInShortGivesTheSamePlacesAndItsNoteIsNotASheet()
        {
            var t = Make(Sheet()); string s = LandPlaces.Short(t); Assert.AreEqual(s, LandPlaces.Short(Make(s))); Assert.AreEqual(s, LandPlaces.Short(Make(Sheet().Replace("8,forest,1.3,2.5,,2,", "8,forest,1.3,2.5,,9,another note")))); Assert.AreNotEqual(s, LandPlaces.Short(Make(Sheet(91f))));
        }
    }
}
