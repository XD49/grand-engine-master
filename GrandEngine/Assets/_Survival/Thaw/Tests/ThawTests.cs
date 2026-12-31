using System.Collections.Generic;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.Thaw;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Thaw.Tests
{
    // THAW-1: the one rule, the places, the coming back, the state as text
    public class ThawTests
    {
        const float Night = 600f, Day = 1800f;
        static readonly Dictionary<string, (int count, float apart)> rows = new Dictionary<string, (int, float)>(); // stands for the rows of places.csv
        static ThawKind K(string id = "crate", int count = 3, float apart = 80f) { rows[id] = (count, apart); return new ThawKind { Id = id, Word = id, Model = "machine", Size = Vector3.one, StallC = 10f, FullC = 25f, TopSpeed = 1f, Nights = 0.5f, BackDays = 2f }; }
        // places drawn from the seed in a ring, for these tests only: the game asks Place/Places
        sealed class SeededPlaces : IThawPlaces
        {
            readonly int seed; public SeededPlaces(int seed) { this.seed = seed; } public int Wanted(ThawKind k) => rows[k.Id].count;
            public bool Next(ThawKind k, ref int from, IReadOnlyList<Vector2> same, IReadOnlyList<Vector2> others, Vector2? him, float awayM, out Vector2 at)
            {
                for (int i = from; i < 6000; i++)
                {
                    var rng = new System.Random(unchecked(seed * 7919 + k.Id[0] * 131 + k.Id.Length * 17 + i * 104729)); float a = (float)rng.NextDouble() * 2f * Mathf.PI, m = 60f + 390f * Mathf.Sqrt((float)rng.NextDouble()); var q = new Vector2(100f + Mathf.Sin(a) * m, -50f + Mathf.Cos(a) * m);
                    if (q.x <= 0f || him.HasValue && (q - him.Value).magnitude < awayM || same.Concat(others).Any(u => (u - q).magnitude < rows[k.Id].apart)) continue; at = q; from = i + 1; return true;
                }
                at = default; return false;
            }
        }
        static SeededPlaces P(int seed) => new SeededPlaces(seed);
        static ThawWorld W(int seed, params ThawKind[] k) { var w = new ThawWorld(seed, P(seed)); w.Make(k); return w; }

        [Test] public void NoFlameOrTooWeak_NoThaw_AndWhatIsThawedStays()
        {
            var w = W(1, K()); var s = w.Sites[0]; w.Warm(s, 25f, true, 30f, Night); float had = s.Thaw; Assert.Greater(had, 0f);
            w.Warm(s, 25f, false, 500f, Night); w.Warm(s, 10f, true, 500f, Night); Assert.AreEqual(had, s.Thaw);
        }
        [Test] public void AtFullWarmth_ItTakesItsShareOfANight()
        {
            var w = W(1, K()); var s = w.Sites[0]; Assert.IsFalse(w.Warm(s, 99f, true, 0.49f * Night, Night)); Assert.IsTrue(w.Warm(s, 99f, true, 0.02f * Night, Night)); Assert.IsTrue(s.Thawed); Assert.IsNotEmpty(s.Left);
        }
        [Test] public void ABiggerFireThawsFaster_UpToTheTopSpeed()
        {
            var k = K(); k.StallC = 10f; k.FullC = 410f; k.TopSpeed = 4f; Assert.AreEqual(0f, ThawRule.Speed(k, 10f)); Assert.AreEqual(1f, ThawRule.Speed(k, 110f), 1e-4f); Assert.AreEqual(2f, ThawRule.Speed(k, 210f), 1e-4f); Assert.AreEqual(4f, ThawRule.Speed(k, 410f), 1e-4f); Assert.AreEqual(4f, ThawRule.Speed(k, 2000f), 1e-4f);
        }
        [Test] public void SameSeedSamePlaces_OtherSeedOther_AllApartOnGoodGround()
        {
            string At(ThawWorld w) => string.Join(" ", w.Sites.Select(s => s.At.ToString("F3"))); var a = W(1, K(), K("b", 2)); Assert.AreEqual(At(a), At(W(1, K(), K("b", 2)))); Assert.AreNotEqual(At(a), At(W(2, K(), K("b", 2))));
            Assert.AreEqual(5, a.Sites.Count); foreach (var s in a.Sites) { Assert.Greater(s.At.x, 0f); foreach (var o in a.Sites) if (o != s) Assert.GreaterOrEqual((o.At - s.At).magnitude, 80f); }
        }
        [Test] public void NoRoom_FewerAreMade_AndItIsSaid() { var w = W(1, K("crate", 60, 300f)); Assert.Less(w.Sites.Count, 60); Assert.AreEqual(1, w.Short.Count); }
        [Test] public void Emptied_ComesBackElsewhereAfterItsDays_NotNearHim()
        {
            var w = W(1, K()); var s = w.Sites[0]; var was = s.At; w.Warm(s, 99f, true, Night, Night); w.Empty(s, Day); var far = was + new Vector2(0f, 5000f);
            w.Step(1.9 * Day, far, 80f); Assert.IsTrue(s.Emptied); w.Step(0.2 * Day, was, 80f); Assert.IsTrue(s.Emptied, "he stands there");
            var him = new Vector2(300f, 100f); if ((him - was).magnitude < 80f) him += new Vector2(200f, 0f); w.Step(1.0, him, 80f);
            Assert.IsFalse(s.Emptied); Assert.AreEqual(0f, s.Thaw); Assert.AreNotEqual(was, s.At); Assert.GreaterOrEqual((s.At - him).magnitude, 80f); Assert.AreEqual(1, s.Come);
        }
        // a kind with a fixed list and no spare (the office's count, 31 Dec: no spare machine place on seeds 5, 17, 20, 32)
        sealed class ListPlaces : IThawPlaces
        {
            public readonly List<Vector2> At = new List<Vector2>(); public int Wanted(ThawKind k) => rows[k.Id].count;
            public bool Next(ThawKind k, ref int from, IReadOnlyList<Vector2> used, IReadOnlyList<Vector2> others, Vector2? him, float awayM, out Vector2 at)
            {
                for (int i = from; i < At.Count; i++) { var q = At[i]; if (him.HasValue && (q - him.Value).magnitude < awayM || used.Any(u => (u - q).magnitude < rows[k.Id].apart) || others.Any(o => (o - q).magnitude < 60f)) continue; at = q; from = i + 1; return true; }
                at = default; return false;
            }
        }
        // THAW-BACK-1: the place it leaves holds no spacing of its kind when nothing farther is free; a farther one is still taken first
        [Test] public void OnlyAPlaceNearItsOldOneIsFree_ItComesBackThere_AFartherOneGoesFirst()
        {
            var him = new Vector2(9999f, 0f); foreach (bool farther in new[] { false, true })
            {
                var l = new ListPlaces(); l.At.Add(new Vector2(0f, 0f)); l.At.Add(new Vector2(500f, 0f)); l.At.Add(new Vector2(-30f, 0f)); l.At.Add(new Vector2(-100f, 0f)); l.At.Add(new Vector2(450f, 0f)); if (farther) l.At.Add(new Vector2(0f, 900f));
                var w = new ThawWorld(1, l); w.Make(new[] { K("machine", 2, 200f) }); var s = w.Sites[0]; s.Thaw = 1f; w.Empty(s, Day); w.Step(3 * Day, him, 80f);
                Assert.IsFalse(s.Emptied); Assert.AreEqual(farther ? new Vector2(0f, 900f) : new Vector2(-100f, 0f), s.At, "not the one 30 m off, not the one beside the other machine");
            }
        }
        [Test] public void NoSpare_AnEmptiedSiteStaysEmpty_AndTakesAPlaceWhenThereIsOne()
        {
            var l = new ListPlaces(); l.At.Add(new Vector2(0f, 0f)); l.At.Add(new Vector2(500f, 0f)); var w = new ThawWorld(1, l); w.Make(new[] { K("machine", 2, 200f) }); Assert.AreEqual(2, w.Sites.Count); var s = w.Sites[0]; var was = s.At; var him = new Vector2(9999f, 0f);
            s.Thaw = 1f; w.Empty(s, Day); var moved = new List<ThawSite>(); for (int i = 0; i < 60; i++) w.Step(Day, him, 80f, moved);
            Assert.IsTrue(s.Emptied); Assert.AreEqual(1, w.Waiting); Assert.IsFalse(w.OtherFree(s, him, 80f)); Assert.AreEqual(was, s.At); Assert.AreEqual(0, s.Come); Assert.IsEmpty(s.Left); Assert.IsEmpty(moved); Assert.IsFalse(w.Sites[1].Emptied);
            l.At.Add(new Vector2(0f, 900f)); Assert.IsTrue(w.OtherFree(s, him, 80f)); w.Step(61.0, him, 80f, moved); Assert.IsFalse(s.Emptied); Assert.AreEqual(0, w.Waiting); Assert.AreEqual(new Vector2(0f, 900f), s.At); Assert.AreEqual(1, moved.Count);
        }
        [Test] public void NothingWanted_NothingLaid() { var w = W(1, K("sleeper", 0)); Assert.IsEmpty(w.Sites); Assert.IsEmpty(w.Short); }
        // the kind's own sites and the others are told apart: the spacing of the row is for its own only
        [Test] public void SameKindAndOthers_AreHandedOverApart()
        {
            var seen = new List<(string, int, int)>(); var p = new Told(seen); var w = new ThawWorld(1, p); w.Make(new[] { K("soldier", 2), K("crate", 2) });
            CollectionAssert.AreEqual(new[] { ("soldier", 0, 0), ("soldier", 1, 0), ("crate", 0, 2), ("crate", 1, 2) }, seen);
        }
        sealed class Told : IThawPlaces
        {
            readonly List<(string, int, int)> seen; public Told(List<(string, int, int)> l) { seen = l; } public int Wanted(ThawKind k) => rows[k.Id].count;
            public bool Next(ThawKind k, ref int from, IReadOnlyList<Vector2> same, IReadOnlyList<Vector2> others, Vector2? him, float awayM, out Vector2 at) { seen.Add((k.Id, same.Count, others.Count)); at = new Vector2(from++, 0f); return true; }
        }
        [Test] public void StateAsText_ComesBackTheSame_AndAnotherSeedsIsRefused()
        {
            var ks = new[] { K(), K("b", 2) }; var w = W(3, ks); w.Warm(w.Sites[0], 99f, true, 100f, Night); w.Warm(w.Sites[1], 99f, true, 999f, Night); w.Empty(w.Sites[2], Day); w.Step(77.25, Vector2.zero, 80f);
            var x = new ThawWorld(3, P(3)); Assert.IsTrue(x.Load(w.Save(), ks)); Assert.AreEqual(w.Save(), x.Save()); Assert.IsFalse(new ThawWorld(4, P(4)).Load(w.Save(), ks));
            w.Step(3 * Day, new Vector2(9999f, 0f), 80f); x.Step(3 * Day, new Vector2(9999f, 0f), 80f); Assert.AreEqual(w.Save(), x.Save(), "and goes on the same");
        }
        // the two ways to a heater (the director 31 Dec): a chip from the small machine, a whole one from the crate; each as often as its row says, and what the site gave before stays
        [TestCase("machine", "chip")] [TestCase("crate", "heater")] public void TheRareGift_AsOftenAsItsRow_TheOthersStay(string site, string item)
        {
            var row = TableReader.Get("thaw_gifts").Rows.Single(g => g.Text("site") == site && g.Text("item") == item); float chance = row.Number("chance"); Assert.Less(chance, 1f, "rare"); const int N = 20000; int got = 0;
            Assert.AreEqual(row.Id, TableReader.Get("thaw_gifts").Rows.Last(g => g.Text("site") == site).Id, "last of its site: a row before the others would change what they give");
            for (int i = 0; i < N; i++) { var l = ThawGifts.Roll(site, new System.Random(i * 7919 + 13)); if (l.Any(g => g.item == item)) got++; Assert.IsTrue(l.Any(g => g.item != item), "the site is never empty but for it"); }
            Assert.AreEqual(chance, got / (float)N, 0.02f, item);
        }
        [Test] public void TheTable_FourSteps_EachGivesThingsTheGameHas()
        {
            var all = ThawKind.All(); Assert.AreEqual(4, all.Count); var things = TableReader.Get("things"); 
            foreach (var k in all)
            {
                Assert.Less(k.StallC, k.FullC, k.Id); Assert.Greater(k.TopSpeed, 1f, k.Id + ": a bigger fire must be faster"); if (k.Id != "sleeper") Assert.IsNotEmpty(ThawGifts.Roll(k.Id, new System.Random(1)), k.Id);
            }
            foreach (var g in TableReader.Get("thaw_gifts").Rows) { Assert.IsTrue(all.Any(k => k.Id == g.Text("site")), g.Id); Assert.IsTrue(things.Has(g.Text("item")), g.Id + ": " + g.Text("item")); Assert.LessOrEqual(g.Whole("least"), g.Whole("most"), g.Id);
            }
            Assert.AreEqual(new[] { false, false, true, true }, all.Select(k => k.Draws > 0f).ToArray());
        }
    }
}
