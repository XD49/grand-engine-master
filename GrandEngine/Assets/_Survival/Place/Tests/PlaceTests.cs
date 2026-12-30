using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.Core;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Place.Tests
{
    public class PlaceTests
    {
        const string Head = "id,scope,count,key,tries,apart_m,from,from_min_m,from_max_m,slope_deg,slope_reach_m,water_m,seen_by,wishes,note\n";
        static PlaceRule Rule(string row) { var t = TableReader.Parse(TableReader.Spec("places"), Head + row, "test"); Assert.IsFalse(t.Refused, string.Join("\n", t.Faults)); var f = new List<string>(); var l = PlaceRule.All(t, f); Assert.IsEmpty(f); return l[0]; }
        static string Why(string row) { var t = TableReader.Parse(TableReader.Spec("places"), Head + row, "test"); if (t.Refused) return t.Faults[0]; var f = new List<string>(); Assert.IsEmpty(PlaceRule.All(t, f)); return f[0]; }
        const string Row = "a,world,3,0,256,150,p,300,600,20,25,25,,way_25;turn_60,";
        static readonly Vector2 C = new Vector2(1000f, -500f);
        static Placed Go(PlaceRule r, int seed, System.Func<Vector2, bool> must = null, System.Func<Vector2, float> way = null) => PlaceChooser.Choose(r, seed, C, must ?? (_ => true), (p, _) => way == null ? 0f : way(p));

        [Test] public void TheGamesTableIsCleanAndEveryRowIsUsed()
        {
            var t = TableReader.Parse(TableReader.Spec("places"), File.ReadAllText(Path.Combine(Application.streamingAssetsPath, "Tables/places.csv")), "places.csv"); Assert.IsFalse(t.Refused, string.Join("\n", t.Faults));
            var f = new List<string>(); Assert.AreEqual(t.Rows.Count, PlaceRule.All(t, f).Count, string.Join("\n", f)); Assert.IsTrue(t.Has("sleeper_first"));
        }
        [Test] public void SameSeedSamePlacesOtherSeedOther()
        {
            var r = Rule(Row); var a = Go(r, 7).At; CollectionAssert.AreEqual(a, Go(Rule(Row), 7).At); CollectionAssert.AreNotEqual(a, Go(r, 8).At); Assert.AreEqual(3, a.Count);
        }
        [Test] public void AnotherRowOrAnotherOrderChangesNothing()
        {
            var t = TableReader.Parse(TableReader.Spec("places"), Head + "b,world,5,0,64,20,p,10,90,20,5,5,,,\n" + Row, "test"); var l = PlaceRule.All(t, new List<string>()); Assert.AreEqual(2, l.Count);
            CollectionAssert.AreEqual(Go(Rule(Row), 7).At, Go(l[1], 7).At); Assert.AreEqual(5, Go(l[0], 7).At.Count);
        }
        [Test] public void RingSpacingAndTurnHold([NUnit.Framework.Range(1, 20)] int seed)
        {
            var p = Go(Rule(Row), seed); Assert.IsEmpty(p.Dropped);
            foreach (var a in p.At) { Assert.That((a - C).magnitude, Is.InRange(299.9f, 600.1f)); foreach (var b in p.At) if (a != b) { Assert.GreaterOrEqual((a - b).magnitude, 150f); Assert.GreaterOrEqual(Vector2.Angle(a - C, b - C), 60f); } }
        }
        [Test] public void WishesGoOneByOneInOrder()
        {
            var r = Rule(Row); CollectionAssert.AreEqual(new[] { "way_25" }, Go(r, 3, null, _ => 40f).Dropped);
            var narrow = Go(r, 3, p => Vector2.Angle(p - C, Vector2.up) < 25f, _ => 40f); CollectionAssert.AreEqual(new[] { "way_25", "turn_60" }, narrow.Dropped); Assert.Greater(narrow.At.Count, 1);
        }
        [Test] public void AMustIsNeverDroppedFewerInstead()
        {
            var r = Rule(Row); Vector2 only = PlaceChooser.Spot(r, 3, C, 17); var p = Go(r, 3, q => q == only); Assert.AreEqual(1, p.At.Count); Assert.AreEqual(only, p.At[0]); Assert.IsEmpty(p.Dropped, "a wish is given up only when that places more");
            Assert.AreEqual(0, Go(r, 3, _ => false).At.Count);
        }
        [Test] public void KeyShortIsSaid() { var r = Rule(Row.Replace("world,3,0", "world,3,2")); Assert.IsTrue(Go(r, 3, _ => false).KeyShort); Assert.IsFalse(Go(r, 3).KeyShort); Assert.IsFalse(Go(Rule(Row), 3, _ => false).KeyShort); }
        [Test] public void ARowTheCodeDoesNotKnowIsRefused()
        {
            StringAssert.Contains("wish", Why(Row.Replace("way_25", "pretty_25"))); StringAssert.Contains("key", Why(Row.Replace("world,3,0", "world,3,4"))); StringAssert.Contains("tries", Why(Row.Replace(",256,", ",2,")));
            StringAssert.Contains("from_max_m", Why(Row.Replace("300,600", "600,300"))); StringAssert.Contains("scope", Why(Row.Replace("world", ""))); StringAssert.Contains("not one of", Why(Row.Replace("world", "moon")));
        }
        [Test] public void ASpareIsTheNextThatIsFreeAndNotNearHim()
        {
            var r = Rule(Row); var p = Go(r, 7); var used = p.Spots.Select(s => s.Id).ToList(); var all = new List<Vector2>(p.At); Assert.AreEqual(3, p.Spots.Count); for (int i = 0; i < 3; i++) { Assert.AreEqual(p.At[i], p.Spots[i].At); Assert.AreEqual(p.At[i], PlaceChooser.Spot(r, 7, C, p.Spots[i].Id)); }
            Assert.IsTrue(p.NextSpare(C + new Vector2(0f, 450f), 200f, used, out var a)); Assert.IsTrue(Go(Rule(Row), 7).NextSpare(C + new Vector2(0f, 450f), 200f, used, out var b)); Assert.AreEqual(a.Id, b.Id, "the same question, the same answer");
            Assert.GreaterOrEqual((a.At - C - new Vector2(0f, 450f)).magnitude, 200f); int n = 0; while (p.NextSpare(C, 0f, used, out var s)) { foreach (var q in all) Assert.GreaterOrEqual((s.At - q).magnitude, 150f); used.Add(s.Id); all.Add(s.At); Assert.Less(++n, 256); }
            Assert.Greater(n, 3); Assert.IsFalse(p.NextSpare(C, 5000f, new int[0], out _)); Assert.IsFalse(Go(r, 7, _ => false).NextSpare(C, 0f, new int[0], out _));
        }
        [Test] public void ARowThatIsNotThereGivesNothing() { Assert.AreEqual(0, Places.Of("no_such_row").Count); Assert.IsFalse(Places.NextSpare("no_such_row", C, 0f, new int[0], out _)); }
        [Test] public void EachSpotIsAskedOnce() { int n = 0; var r = Rule(Row); Go(r, 5, _ => { n++; return n % 40 == 0; }, _ => 90f); Assert.LessOrEqual(n, r.Tries); }

        // the switch file is read at the same moment as the statics' reset, in no fixed order: the reset must leave the switch alone (it did not on 31 Dec)
        [Test] public void The_reset_at_the_start_leaves_the_switch_as_it_is()
        {
            bool was = PlaceSwitch.Shadow; var on = PlaceSwitch.ShadowOn; PlaceSwitch.ShadowOn = null;
            try { PlaceSwitch.Shadow = true; typeof(PlaceSwitch).GetMethod("ResetStatics", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic).Invoke(null, null); Assert.IsTrue(PlaceSwitch.Shadow); }
            finally { PlaceSwitch.Shadow = was; PlaceSwitch.ShadowOn = on; }
        }
    }
}
