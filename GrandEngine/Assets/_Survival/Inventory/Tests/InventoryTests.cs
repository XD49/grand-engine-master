using NUnit.Framework;

namespace GE.Survival.Inventory.Tests
{
    public sealed class InventoryTests
    {
        static Inventory Make() { var v = new Inventory(10, 20); v.StackOf = id => id == "stick" ? 3 : 10; return v; }

        [Test] public void ThirtyPlacesTenOnTheBar() { var v = Make(); Assert.AreEqual(30, v.Size); Assert.AreEqual(10, v.BarSlots); }

        [Test] public void StacksFillTheBarFirstThenANewPlace()
        {
            var v = Make();
            for (int i = 0; i < 4; i++) v.Add("stick", i);
            Assert.AreEqual(3, v.Slots[0].Count); Assert.AreEqual(1, v.Slots[1].Count); Assert.AreEqual("stick", v.Slots[1].Id);
            Assert.AreEqual(4, v.CountOf("stick"));
        }

        // PACK-FIRST-1 (switch pack.pickups_to_pack)
        [Test] public void PackFirstOffIsTheOldRule() { var v = Make(); Assert.IsFalse(v.PackFirst); Assert.AreEqual(0, v.Add("twig", 1)); Assert.AreEqual(1, v.AddAt(5, "stick", 2)); Assert.AreEqual(2, v.AddToBar("matches", 3)); }
        [Test] public void PackFirstANewKindTakesAPackPlaceNeverTheBar()
        {
            var v = Make(); v.PackFirst = true;
            Assert.AreEqual(10, v.Add("twig", 1)); Assert.AreEqual(11, v.Add("stone", 2)); Assert.AreEqual(10, v.Add("twig", 3));
            for (int i = 0; i < 10; i++) Assert.IsTrue(v.Slots[i].Empty, "bar place " + i);
        }
        [Test] public void PackFirstJoinsItsStackOnTheBarThenThePack()
        {
            var v = Make(); v.Add("stick", 1); v.PackFirst = true; // one stick on the bar by his hand (place 0), a stack of 3
            Assert.AreEqual(0, v.Add("stick", 2)); Assert.AreEqual(0, v.Add("stick", 3)); Assert.AreEqual(10, v.Add("stick", 4)); Assert.AreEqual(3, v.Slots[0].Count);
        }
        [Test] public void PackFirstAFullPackRefusesThoughTheBarHasRoom()
        {
            var v = new Inventory(2, 1) { PackFirst = true }; v.StackOf = _ => 1;
            Assert.AreEqual(2, v.Add("twig", 1)); Assert.AreEqual(-1, v.Add("stick", 2)); Assert.IsFalse(v.HasRoom("stick")); Assert.IsTrue(v.Slots[0].Empty);
        }
        [Test] public void PackFirstAThingThatReplacesTheOneInHisHandStaysInHisHand()
        {
            var v = Make(); v.Add("hot_stone", 1); v.PackFirst = true; v.Selected = 0;
            v.TakeFrom(0); Assert.AreEqual(0, v.AddAt(0, "stone", 2)); Assert.AreEqual("stone", v.Slots[0].Id);
            Assert.AreEqual(10, v.AddAt(0, "twig", 3), "another kind lies there: the pack"); Assert.AreEqual(0, v.AddAt(0, "stone", 4), "its own kind with room: joins");
        }
        [Test] public void PackFirstWhatHeWakesWithStillLandsOnTheBar() { var v = Make(); v.PackFirst = true; Assert.AreEqual(0, v.AddToBar("matches", 1)); Assert.IsTrue(v.PackFirst); Assert.AreEqual(0, v.Add("matches", 2)); }

        [Test] public void TakeGivesBackTheSameThingAndAnEmptyPlaceForgetsItsKind()
        {
            var v = Make(); var a = new object(); var b = new object();
            v.Add("stick", a); v.Add("stick", b);
            Assert.AreSame(b, v.TakeFrom(0)); Assert.AreSame(a, v.TakeFrom(0));
            Assert.IsNull(v.Slots[0].Id); Assert.IsNull(v.TakeFrom(0));
        }

        [Test] public void FullRefuses()
        {
            var v = new Inventory(1, 1); v.StackOf = _ => 1;
            Assert.AreEqual(0, v.Add("stick", 1)); Assert.AreEqual(1, v.Add("twig", 2)); Assert.AreEqual(-1, v.Add("stick", 3));
            Assert.IsFalse(v.HasRoom("stick"));
        }

        [Test] public void SwapMovesAndSameKindTopsUp()
        {
            var v = Make(); v.Add("stick", 1); v.Add("stick", 2); v.Add("stick", 3); v.Add("twig", 4);
            v.Swap(1, 15); Assert.AreEqual("twig", v.Slots[15].Id); Assert.IsTrue(v.Slots[1].Empty);
            v.Add("stick", 5); // into place 1 (the first empty: place 0 is full)
            v.TakeFrom(0); v.Swap(1, 0); // the one stick of place 1 tops up place 0
            Assert.AreEqual(3, v.Slots[0].Count); Assert.IsTrue(v.Slots[1].Empty);
        }

        // PLAY-FIX-3: the place of a thing in the hand is kept for it
        [Test] public void AThingInTheHandComesBackToItsOwnPlace()
        {
            var v = Make(); for (int i = 0; i < 6; i++) v.Add("k" + i, i); v.TakeFrom(1); // place 1 is empty
            var s = v.TakeFrom(4); v.Out(4, "k4");
            Assert.AreEqual(1, v.Add("new", 7), "another thing takes the first place that is not kept"); Assert.AreEqual(6, v.Add("new2", 8));
            Assert.AreEqual(4, v.PutBack("k4", s), "back in its own place"); Assert.AreEqual(-1, v.OutPlace);
            v.TakeFrom(1); s = v.TakeFrom(4); Assert.AreEqual(1, v.PutBack("k4", s), "nothing kept: the first empty place, as any new thing");
        }

        [Test] public void AKeptPlaceIsTheLastOneTaken()
        {
            var v = Make(); for (int i = 0; i < v.Size; i++) Assert.GreaterOrEqual(v.Add("k" + i, i), 0);
            var s = v.TakeFrom(3); v.Out(3, "k3"); Assert.AreEqual(3, v.RoomFor("k3")); Assert.AreEqual(3, v.RoomFor("other"), "no other place: as today");
            v.Add("other", 1); Assert.AreEqual(-1, v.PutBack("k3", s), "full: the caller lays it down");
        }

        [Test] public void RemoveAndClear()
        {
            var v = Make(); var a = new object(); v.Add("twig", a); v.Add("stick", 9);
            Assert.IsTrue(v.Remove(a)); Assert.IsTrue(v.Slots[0].Empty);
            Assert.AreEqual(1, v.Clear().Count); Assert.AreEqual(0, v.Total);
        }
    }
}
