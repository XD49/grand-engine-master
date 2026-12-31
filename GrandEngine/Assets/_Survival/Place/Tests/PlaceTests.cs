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
        const string Head = "id,scope,count,key,tries,apart_m,from,from_min_m,from_max_m,slope_deg,slope_reach_m,water_m,seen_by,wishes,ground,per_km2,clear_m,back_days,note\n";
        // the columns a test does not speak of, left empty: a sheet must have every column in its first line
        static string Whole(string sheet) { var l = sheet.TrimEnd('\n').Split('\n'); foreach (var c in new[] { "slope_mean_m", "step_deg", "beyond_m" }) if (("," + l[0] + ",").IndexOf("," + c + ",", System.StringComparison.Ordinal) < 0) { l[0] += "," + c; for (int i = 1; i < l.Length; i++) l[i] += ","; } return string.Join("\n", l); }
        static PlaceRule Rule(string row) { var t = TableReader.Parse(TableReader.Spec("places"), Whole(Head + row), "test"); Assert.IsFalse(t.Refused, string.Join("\n", t.Faults)); var f = new List<string>(); var l = PlaceRule.All(t, f); Assert.IsEmpty(f); return l[0]; }
        static string Why(string row) { var t = TableReader.Parse(TableReader.Spec("places"), Whole(Head + row), "test"); if (t.Refused) return t.Faults[0]; var f = new List<string>(); Assert.IsEmpty(PlaceRule.All(t, f)); return f[0]; }
        const string Row = "a,world,3,0,256,150,p,300,600,20,25,25,,way_25;turn_60,,,,,";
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
        [Test] public void AMeanSlopeIsAColumnAndAStepCapNeedsIt()
        {
            string head = Head.Replace("slope_reach_m,", "slope_reach_m,slope_mean_m,step_deg,"), with = "a,world,3,0,256,150,p,300,600,20,25,{0},25,,way_25;turn_60,,,,,"; List<PlaceRule> All(string cells, List<string> f) => PlaceRule.All(TableReader.Parse(TableReader.Spec("places"), Whole(head + string.Format(with, cells)), "test"), f);
            var faults = new List<string>(); var r = All("40,30", faults)[0]; Assert.AreEqual(40f, r.SlopeMeanM); Assert.AreEqual(30f, r.StepDeg); r = All(",", faults)[0]; Assert.AreEqual(0f, r.SlopeMeanM); Assert.AreEqual(0f, Rule(Row).SlopeMeanM, "empty cells are as before"); Assert.IsEmpty(faults);
            CollectionAssert.AreEqual(Go(Rule(Row), 7).At, Go(r, 7).At); Assert.IsEmpty(All(",30", faults)); StringAssert.Contains("step_deg", faults[0]);
        }
        [Test] public void ARowGoesOnOutsideItsGroundOnlyWhenShortAndNearestFirst([NUnit.Framework.Range(1, 8)] int seed)
        {
            string head = Head.Replace("per_km2,", "beyond_m,per_km2,"); PlaceRule R(string beyond, List<string> f) { var l = PlaceRule.All(TableReader.Parse(TableReader.Spec("places"), Whole(head + $"a,world,3,0,256,150,p,300,600,20,25,25,,,forest,{beyond},,,,"), "test"), f); return l.Count > 0 ? l[0] : null; }
            var none = new List<string>(); var r = R("2000", none); Assert.IsEmpty(none); Assert.AreEqual(0f, R("", none).BeyondM); R("200", none); StringAssert.Contains("beyond_m", none[0]);
            var cells = new List<(int, Vector2)>(); for (int z = 0; z < 420; z++) for (int x = 0; x < 420; x++) cells.Add((z * 420 + x, C + new Vector2((x - 210) * 10f, (z - 210) * 10f))); cells.Reverse(); var from = new[] { C }; var near = PlaceChooser.NearestFirst(cells, from, 300f, 2000f);
            for (int i = 1; i < near.Count; i++) Assert.LessOrEqual((near[i - 1] - C).magnitude, (near[i] - C).magnitude + 0.01f); Assert.AreEqual(C + new Vector2(0f, -300f), near[0], "four lie 300 m off: the lowest number"); Assert.LessOrEqual((near[near.Count - 1] - C).magnitude, 2000.1f);
            var full = Go(r, seed); var was = full.At.ToList(); PlaceChooser.Beyond(full, near, _ => true); CollectionAssert.AreEqual(was, full.At); Assert.AreEqual(0, full.Outside); // room enough: nothing is touched
            bool Far(Vector2 p) => (p - C).magnitude >= 800f; var a = Go(r, seed, Far); Assert.AreEqual(0, a.At.Count); PlaceChooser.Beyond(a, near, Far); Assert.AreEqual(3, a.At.Count); Assert.AreEqual(3, a.Outside);
            Assert.That((a.At[0] - C).magnitude, Is.InRange(799.9f, 800.1f)); for (int i = 0; i < 3; i++) { Assert.AreEqual(256 + i, a.Spots[i].Id); for (int j = 0; j < i; j++) Assert.GreaterOrEqual((a.At[i] - a.At[j]).magnitude, 150f); }
            var b = Go(r, seed, Far); PlaceChooser.Beyond(b, near, Far); CollectionAssert.AreEqual(a.At, b.At); var no = Go(r, seed, _ => false); PlaceChooser.Beyond(no, near, _ => false); Assert.AreEqual(0, no.At.Count);
        }
        [Test] public void AnotherRowOrAnotherOrderChangesNothing()
        {
            var t = TableReader.Parse(TableReader.Spec("places"), Whole(Head + "b,world,5,0,64,20,p,10,90,20,5,5,,,,,,,\n" + Row), "test"); var l = PlaceRule.All(t, new List<string>()); Assert.AreEqual(2, l.Count);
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

        // ---- step 2: a rate for each km2 of its ground, and a ring round another row's places ----
        static List<PlaceRule> Rules(string rows) { var t = TableReader.Parse(TableReader.Spec("places"), Whole(Head + rows), "test"); Assert.IsFalse(t.Refused, string.Join("\n", t.Faults)); var f = new List<string>(); var l = PlaceRule.All(t, f); Assert.IsEmpty(f); return l; }
        [Test] public void ARateCountsTheGroundNotTheRing()
        {
            var r = Rules("box,world,20,2,512,50,p,0,1000,20,5,5,,,forest,2,,,\n")[0]; Assert.AreEqual(6, PlaceChooser.HowMany(r, 1f)); Assert.AreEqual(3, PlaceChooser.HowMany(r, 0.5f)); // 3.14 km2 of ring
            Assert.AreEqual(2, PlaceChooser.HowMany(r, 0f), "never under key"); Assert.AreEqual(20, PlaceChooser.HowMany(Rules("box,world,20,2,512,50,p,0,9000,20,5,5,,,forest,2,,,\n")[0], 1f), "never over count"); Assert.AreEqual(3, PlaceChooser.HowMany(Rule(Row), 0.1f), "no rate: the count");
        }
        [Test] public void ARingRoundSeveralPointsServesEach()
        {
            var r = Rule("s,world,8,0,512,60,hull,100,300,20,5,5,,,,,,,"); var hulls = new[] { C, C + new Vector2(2000f, 0f), C + new Vector2(0f, 2000f) }; var p = PlaceChooser.Choose(r, 7, hulls, 8, _ => true, (_, _, _) => 0f); Assert.AreEqual(8, p.At.Count); var near = new HashSet<int>();
            foreach (var q in p.At) { int n = System.Array.FindIndex(hulls, h => (h - q).magnitude <= 300.1f); Assert.GreaterOrEqual(n, 0); Assert.GreaterOrEqual((hulls[n] - q).magnitude, 99.9f); near.Add(n); }
            Assert.Greater(near.Count, 1); Assert.AreEqual(0, PlaceChooser.Choose(r, 7, new Vector2[0], 8, _ => true, (_, _, _) => 0f).At.Count, "no hull, no soldier, no error");
        }
        [Test] public void ARowKnowsOnlyTheRowsAboveIt() { var l = Rules(Row + "\n" + Row.Replace("a,world", "b,world") + "\n" + Row.Replace("a,world", "c,world") + "\n"); CollectionAssert.AreEqual(new[] { "a", "b" }, l[2].Above.Select(q => q.Id)); Assert.IsEmpty(l[0].Above); }
        [Test] public void AGroundOrAPointThatIsNotThereIsSaid()
        {
            var w = new PlaceWorld { Seed = 1 }; Assert.IsNull(w.Place(Rules(Row)[0], out var why)); StringAssert.Contains("no point", why); w.Points["p"] = C; Assert.IsNull(w.Place(Rules(Row.Replace("turn_60,", "turn_60,forest"))[0], out why)); StringAssert.Contains("forest", why);
        }
        [Test] public void NextReadsTheListOnForOneThatKeepsPositions()
        {
            var r = Rule(Row); var p = Go(r, 7); var used = new List<Vector2>(); int from = 0, n = 0; while (p.Next(ref from, used, null, 0f, 0f, out var at)) { foreach (var q in used) Assert.GreaterOrEqual((q - at).magnitude, 150f); used.Add(at); Assert.Less(++n, 256); } Assert.Greater(n, 3);
            int f2 = 0; Assert.IsTrue(Go(Rule(Row), 7).Next(ref f2, new Vector2[0], null, 0f, 0f, out var first)); Assert.AreEqual(used[0], first, "the same question, the same answer");
            var him = used[0]; f2 = 0; Assert.IsTrue(p.Next(ref f2, new Vector2[0], him, 200f, 0f, out var far)); Assert.GreaterOrEqual((far - him).magnitude, 200f);
            f2 = 0; Assert.IsTrue(p.Next(ref f2, new[] { him }, null, 0f, 400f, out var wide)); Assert.GreaterOrEqual((wide - him).magnitude, 400f); f2 = 0; Assert.IsTrue(p.Next(ref f2, new[] { him }, null, 0f, 10f, out var own)); Assert.GreaterOrEqual((own - him).magnitude, 150f, "never less than the row's own spacing");
            f2 = 5; Assert.IsFalse(p.Next(ref f2, new Vector2[0], C, 5000f, 0f, out _)); Assert.AreEqual(5, f2); Assert.IsFalse(Places.Next("no_such_row", ref f2, used, null, 0f, 0f, out _)); Assert.AreEqual(0, Places.Wanted("no_such_row"));
        }
        // ---- what the thaw sites build on (Coder 3, 31 Dec) ----
        static void Made(int seed, System.Func<bool> stands) // a made world whose one row is laid by the chooser alone, without a land
        {
            var t = TableReader.Parse(TableReader.Spec("places"), Whole(Head + Row), "test"); Places.Make(new PlaceWorld { Seed = seed }, t, new List<string>(), stands);
            ((Dictionary<string, Placed>)typeof(Places).GetField("lists", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic).GetValue(null))["a"] = Go(Rule(Row), seed);
        }
        [Test] public void ThawTheSameSeedGivesTheSameOrderWhateverWasAsked([NUnit.Framework.Range(1, 5)] int seed)
        {
            System.Func<Vector2, bool> ground = q => Mathf.PerlinNoise(q.x * 0.01f + 50f, q.y * 0.01f + 50f) > 0.45f; List<Vector2> List(Placed p, int from) { var l = new List<Vector2>(); while (p.Next(ref from, new Vector2[0], null, 0f, 0f, out var at)) l.Add(at); return l; }
            var all = List(Go(Rule(Row), seed, ground), 0); Assert.Greater(all.Count, 20); var two = Go(Rule(Row), seed, ground); int f = 40; two.Next(ref f, all, all[3], 250f, 300f, out _); two.NextSpare(all[0], 200f, new[] { 1, 2 }, out _); CollectionAssert.AreEqual(all, List(two, 0), "other questions before it change nothing");
            int cut = 0; for (int i = 0; i < 7; i++) Assert.IsTrue(two.Next(ref cut, new Vector2[0], null, 0f, 0f, out _)); CollectionAssert.AreEqual(all.Skip(7), List(Go(Rule(Row), seed, ground), cut), "a saved from goes on in a new game's list");
        }
        [Test] public void ThawFromMovesPastEveryPlaceLookedAt()
        {
            var p = Go(Rule(Row), 7, q => q.x > C.x); int from = 0, asked = 0; var seen = new HashSet<Vector2>();
            while (true) { int was = from; bool got = p.Next(ref from, new Vector2[0], C + Vector2.right * 400f, 150f, 0f, out var at); Assert.Less(++asked, 257, "asking again ends"); if (!got) { Assert.AreEqual(was, from, "none left: as it was, and the answer stays no"); break; } Assert.Greater(from, was); Assert.IsTrue(seen.Add(at), "no place twice"); }
            Assert.Greater(seen.Count, 5); int end = p.Rule.Tries; Assert.IsFalse(p.Next(ref end, new Vector2[0], null, 0f, 0f, out _)); end = 9999; Assert.IsFalse(p.Next(ref end, new Vector2[0], null, 0f, 0f, out _), "a from of a longer list");
        }
        [Test] public void ThawReadyIsFalseOnANewLandUntilItsPlacesAreDone()
        {
            object first = new object(), second = new object(), stands = first; Places.Clear(); Assert.IsFalse(Places.Ready);
            try
            {
                Made(3, () => stands == first); Assert.IsTrue(Places.Ready); Assert.AreEqual(3, Places.Wanted("a")); Assert.AreEqual(3, Places.Of("a").Count); stands = second; int from = 0; Assert.IsFalse(Places.Ready, "at once, before anybody clears it");
                Assert.AreEqual(0, Places.Wanted("a")); Assert.AreEqual(0, Places.Of("a").Count); Assert.IsFalse(Places.Has("a")); Assert.IsFalse(Places.Next("a", ref from, new Vector2[0], null, 0f, 0f, out _)); Assert.IsFalse(Places.NextSpare("a", C, 0f, new int[0], out _));
                Made(4, () => stands == second); Assert.IsTrue(Places.Ready); Assert.AreEqual(Go(Rule(Row), 4).At[0], Places.Of("a")[0].At, "the new land's own");
            }
            finally { Places.Clear(); }
        }
        [Test] public void ThawTheSleeperIsNoRowOfTheTable()
        {
            var t = TableReader.Parse(TableReader.Spec("places"), File.ReadAllText(Path.Combine(Application.streamingAssetsPath, "Tables/places.csv")), "places.csv"); Assert.IsFalse(t.Has("sleeper")); foreach (var id in new[] { "soldier", "crate", "machine" }) Assert.IsTrue(t.Has(id), id);
            try { Made(3, null); Assert.AreEqual(0, Places.Wanted("sleeper")); int from = 0; Assert.IsFalse(Places.Next("sleeper", ref from, new Vector2[0], null, 0f, 0f, out _)); Assert.AreEqual(0, from); } finally { Places.Clear(); }
        }
        [Test] public void ASpotHasATurnFromTheSeed()
        {
            var a = Go(Rule(Row), 7).Spots; var b = Go(Rule(Row), 7).Spots; for (int i = 0; i < a.Count; i++) { Assert.AreEqual(a[i].TurnDeg, b[i].TurnDeg); Assert.That(a[i].TurnDeg, Is.InRange(0f, 360f)); } Assert.AreNotEqual(a[0].TurnDeg, a[1].TurnDeg);
        }
        [Test] public void ATakenThingComesBackAfterItsDaysAndASaveKeepsWhen()
        {
            const float Day = 1800f; var g = new GroundData(new Vector2(100f, -50f), 21, 21, 1f); TakenThings.Use(g); g.PlayTime = 1234567.891; ulong stick = TakenThings.Id(-5, 1234567, 65535); Assert.AreNotEqual(stick, TakenThings.Id(-5, 1234567, 65534)); Assert.AreNotEqual(stick, TakenThings.Id(5, 1234567, 65535));
            Assert.IsFalse(TakenThings.IsGone("berry_bush", 77, 20f, Day)); TakenThings.Take("berry_bush", 77, 105f, -45f); TakenThings.Take("stick", stick, 115f, -45f); Assert.IsTrue(TakenThings.IsGone("berry_bush", 77, 20f, Day)); Assert.IsFalse(TakenThings.IsGone("berry_bush", 78, 20f, Day)); Assert.IsFalse(TakenThings.IsGone("stick", 77, 20f, Day));
            GroundData.Page Trip(GroundData.Page q) { var ms = new MemoryStream(); var w = new BinaryWriter(ms); q.Write(w); w.Flush(); ms.Position = 0; return GroundData.Page.Read(new BinaryReader(ms)); }
            g.BeginSave(); var left = Trip(g.ExportPage(0, 0, 10, 10)); var right = Trip(g.ExportPage(10, 0, 10, 10)); g.EndSave(); Assert.AreEqual(9, left.Extra[TakenThings.PageKey].Length, "each page keeps its own"); Assert.AreEqual(9, right.Extra[TakenThings.PageKey].Length);
            var h = new GroundData(new Vector2(100f, -50f), 21, 21, 1f); TakenThings.Use(h); Assert.AreEqual(0, TakenThings.Count, "another world"); h.PlayTime = g.PlayTime + 5 * Day; h.ImportPage(left, 0, 0); h.ImportPage(right, 10, 0); Assert.AreEqual(2, TakenThings.Count);
            Assert.AreEqual(15.0, TakenThings.DaysLeft("berry_bush", 77, 20f, Day), 1e-5); Assert.IsTrue(TakenThings.IsGone("stick", stick, 20f, Day)); Assert.IsTrue(TakenThings.IsGone("stick", stick, 0f, Day), "0 = never");
            h.PlayTime = g.PlayTime + 19.99 * Day; Assert.IsTrue(TakenThings.IsGone("berry_bush", 77, 20f, Day)); h.PlayTime = g.PlayTime + 20.01 * Day; Assert.IsFalse(TakenThings.IsGone("berry_bush", 77, 20f, Day)); Assert.AreEqual(1, TakenThings.Count);
            TakenThings.Take("berry_bush", 77, 105f, -45f); h.ImportPage(left, 0, 0); Assert.AreEqual(20.0, TakenThings.DaysLeft("berry_bush", 77, 20f, Day), 1e-5, "an old page never overwrites a later taking");
            h.RaiseReloading(); Assert.AreEqual(0, TakenThings.Count); var old = new GroundData(Vector2.zero, 9, 9, 1f); TakenThings.Use(old); old.BeginSave(); var none = old.ExportPage(0, 0, 9, 9); old.EndSave(); Assert.IsNull(none.Extra, "nothing taken, not one byte"); Assert.DoesNotThrow(() => old.ImportPage(none, 0, 0)); TakenThings.Use(null); Assert.IsFalse(TakenThings.InUse);
        }
    }
}
