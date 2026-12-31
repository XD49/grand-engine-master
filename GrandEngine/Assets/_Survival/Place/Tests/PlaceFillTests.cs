using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.Core;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Place.Tests
{
    public class PlaceFillTests
    {
        static readonly Rect Land = new Rect(-3000f, -3000f, 6000f, 6000f); static readonly Vector2 Map = new Vector2(4000f, 4000f); // the game's 0, 0 lies 4 km into the land: a number holds land from 1 km before the map's 0 on
        static PlaceFill Fill(string id, int seed, float apart = 120f, int count = 0, Vector2 start = default, float clear = 0f, PlaceFill[] above = null, System.Func<Vector2, bool> ground = null, float share = 1f)
            => new PlaceFill(new PlaceRule { Id = id, Count = count, ApartM = apart, ClearM = clear }, share, seed, start + Map, new Rect(Land.position - start, Land.size), above ?? new PlaceFill[0], ground ?? (_ => true), _ => true, _ => true);
        static bool Holes(Vector2 p) => Mathf.Sin(p.x * 0.01f) + Mathf.Cos(p.y * 0.013f) > -0.4f;

        [Test] public void TheGamesTableIsClean()
        {
            var t = TableReader.Parse(TableReader.Spec("places_fill"), File.ReadAllText(Path.Combine(Application.streamingAssetsPath, "Tables/places_fill.csv")), "places_fill.csv"); Assert.IsFalse(t.Refused, string.Join("\n", t.Faults)); Assert.AreEqual(1, t.Rows.Count(r => r.Whole("count") > 0), "only the landmark has a count");
        }
        [Test] public void EveryWayOverTheLandGivesTheSamePlaces([NUnit.Framework.Range(1, 5)] int seed)
        {
            var want = Fill("a", seed, ground: Holes).In(Land).Select(s => s.Id).OrderBy(x => x).ToList(); Assert.Greater(want.Count, 500); var pages = new List<Rect>(); for (int z = 0; z < 12; z++) for (int x = 0; x < 12; x++) pages.Add(new Rect(-3000f + x * 500f, -3000f + z * 500f, 500f, 500f));
            foreach (var order in new[] { pages, Enumerable.Reverse(pages).ToList(), pages.OrderBy(r => (r.center - new Vector2(700f, 300f)).sqrMagnitude).ToList() }) { var f = Fill("a", seed, ground: Holes); CollectionAssert.AreEqual(want, order.SelectMany(r => f.In(r)).Select(s => s.Id).OrderBy(x => x).ToList()); }
        }
        [Test] public void TheSpacingHoldsAndNoFreeSpotIsLeft([NUnit.Framework.Range(1, 5)] int seed)
        {
            var l = Fill("a", seed).In(Land); for (int i = 0; i < l.Count; i++) for (int k = i + 1; k < l.Count; k++) Assert.GreaterOrEqual((l[i].At - l[k].At).magnitude, 119.99f);
            Assert.That(l.Count / 36.0, Is.InRange(34.0, 60.0), "places a km2 at 120 m"); for (float z = -2800f; z < 2800f; z += 90f) for (float x = -2800f; x < 2800f; x += 90f) Assert.IsTrue(l.Any(s => (s.At - new Vector2(x, z)).magnitude < 185f), $"a hole at {x}, {z}");
        }
        [Test] public void AnotherStartOrAWiderLandMovesNothing()
        {
            var off = new Vector2(512f, -1024f); var a = Fill("a", 3).In(new Rect(-1000f, -1000f, 2000f, 2000f)).ToDictionary(s => s.Id, s => s.At); var b = Fill("a", 3, start: off).In(new Rect(-1000f - off.x, -1000f - off.y, 2000f, 2000f)); int n = 0;
            foreach (var s in b) if (a.TryGetValue(s.Id, out var at)) { n++; Assert.Less((at - (s.At + off)).magnitude, 0.01f); } Assert.GreaterOrEqual(n, a.Count - 2);
        }
        [Test] public void ALandmarkComesOnceAndTheOthersKeepOffIt([NUnit.Framework.Range(1, 5)] int seed)
        {
            var m = Fill("m", seed, 0f, 1, ground: Holes); Assert.AreEqual(1, m.In(Land).Count); var at = m.In(Land)[0]; Assert.IsTrue(Holes(at.At)); Assert.IsTrue(m.Laid(at)); Assert.AreEqual(at.At, Fill("m", seed, 0f, 1, ground: Holes).In(Land)[0].At);
            foreach (var s in Fill("a", seed, clear: 200f, above: new[] { m }).In(Land)) Assert.GreaterOrEqual((s.At - at.At).magnitude, 199.99f);
        }
        [Test] public void OtherKindsKeepOnlyTheirFootprintsAndNoTreeStandsInOne()
        {
            var a = Fill("a", 5, 60f); a.FootM = 10f; a.WalkM = 3f; var b = Fill("b", 5, 60f, above: new[] { a }); b.FootM = 1f; b.WalkM = 2f; var la = a.In(Land); var lb = b.In(Land); float least = float.MaxValue; foreach (var s in la) foreach (var q in lb) least = Mathf.Min(least, (s.At - q.At).magnitude);
            Assert.That(least, Is.InRange(13.99f, 17f), "10 + 1 and the wider step, 3"); var off = PlaceFill.TreesOff(new List<PlaceFill> { a, b }, (x, z) => x > 2900f, p => p.x < 0f);
            foreach (var s in la.Where(s => s.At.x > 0f)) { Assert.IsTrue(off(s.At.x + 12.9f, s.At.y)); } foreach (var s in lb.Where(s => s.At.x < -20f).Take(50)) Assert.IsFalse(off(s.At.x, s.At.y), "the wreck took this one away: its trees stay"); Assert.IsTrue(off(2950f, 0f), "the crash's own answer stays");
        }
        [Test] public void ANumberSaysWhereItsPlaceLiesWhateverTheSpacingIs()
        {
            var off = new Vector2(310.37f, -811.9f); foreach (float apart in new[] { 80f, 90f, 120f, 150f, 450f }) { var f = Fill("a", 7, apart, start: off, share: 0.67f); var l = f.In(new Rect(-3000f, 1000f, 5000f, 5000f)); Assert.Greater(l.Count, 50); Assert.AreEqual(l.Count, l.Select(s => s.Id).Distinct().Count()); foreach (var s in l) Assert.Less((PlaceFill.Where(s.Id, off + Map) - s.At).magnitude, 0.001f); Assert.That(l.Count(f.Laid) / (float)l.Count, Is.InRange(0.5f, 0.8f)); }
        }
        [Test] public void ALandWiderThanTheNumbersIsRefused() { Assert.IsTrue(PlaceFill.Fits(new Rect(-6000f, -6000f, 12000f, 12000f), new Vector2(6000f, 6000f)), "today's 12 km"); Assert.IsFalse(PlaceFill.Fits(new Rect(-3000f, 0f, 6000f, 6000f), Vector2.zero)); Assert.IsFalse(PlaceFill.Fits(new Rect(0f, 0f, 16000f, 6000f), Vector2.zero)); }
        [Test] public void OneRowSaysWhichSheetAnOldWorldUses() { Assert.AreEqual("old", PlaceFill.SheetOf("old", "new", false)); Assert.AreEqual("new", PlaceFill.SheetOf("old", "new", true)); Assert.AreEqual("new", PlaceFill.SheetOf(null, "new", false)); }
        [Test] public void EverySmallPartHoldsItsShare([NUnit.Framework.Range(1, 5)] int seed)
        {
            var f = Fill("a", seed, ground: Holes, share: 0.67f); var l = f.In(Land); var on = l.Where(f.Laid).ToList(); foreach (var s in l) Assert.IsTrue(on.Any(q => (q.At - s.At).magnitude <= 510f), "a laid one in the block of every place"); // the block's diagonal
            for (float z = -2400f; z < 2400f; z += 400f) for (float x = -2400f; x < 2400f; x += 400f) { var r = new Rect(x, z, 720f, 720f); int n = l.Count(s => r.Contains(s.At)); if (n >= 12) Assert.Greater(on.Count(s => r.Contains(s.At)) / (float)n, 0.4f, $"{x}, {z}"); }
        }
        [Test] public void AboutTheShareIsLaidAndItIsAlwaysTheSame()
        {
            var f = Fill("a", 9, share: 0.67f); var l = f.In(Land); int n = l.Count(f.Laid); Assert.That(n / (float)l.Count, Is.InRange(0.62f, 0.72f)); var g = Fill("a", 9, share: 0.67f); CollectionAssert.AreEqual(l.Select(f.Laid), g.In(Land).Select(g.Laid));
        }
    }
}
