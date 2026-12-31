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
        static readonly Rect Land = new Rect(-3000f, -3000f, 6000f, 6000f);
        static PlaceFill Fill(string id, int seed, float apart = 120f, int count = 0, Vector2 start = default, float clear = 0f, PlaceFill[] above = null, System.Func<Vector2, bool> ground = null, float share = 1f)
            => new PlaceFill(new PlaceRule { Id = id, Count = count, ApartM = apart, ClearM = clear }, share, seed, start, new Rect(Land.position - start, Land.size), above ?? new PlaceFill[0], ground ?? (_ => true), _ => true, _ => true);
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
        [Test] public void AboutTheShareIsLaidAndItIsAlwaysTheSame()
        {
            var f = Fill("a", 9, share: 0.67f); var l = f.In(Land); int n = l.Count(f.Laid); Assert.That(n / (float)l.Count, Is.InRange(0.62f, 0.72f)); var g = Fill("a", 9, share: 0.67f); CollectionAssert.AreEqual(l.Select(f.Laid), g.In(Land).Select(g.Laid));
        }
    }
}
