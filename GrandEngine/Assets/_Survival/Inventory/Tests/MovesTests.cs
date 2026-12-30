using System.Collections.Generic;
using NUnit.Framework;

namespace GE.Survival.Inventory.Tests
{
    // PACK-WINDOW-1 step 3: the one move never loses or doubles a thing. Every test ends by counting every thing, once.
    public sealed class MovesTests
    {
        const int W1 = 40, W2 = 41; // the two weapon places after the 10 + 30
        static Inventory Make()
        {
            var v = new Inventory(10, 30) { StackOf = id => id == "stick" ? 5 : 10 };
            v.SetGear(2);
            v.Takes = (place, id) => place < v.Size ? id != "rifle" : id == "axe" || id == "rifle"; // the rifle is two-hand: only a weapon place
            return v;
        }
        static object[] Fill(Inventory v, string id, int n, int place) { var l = new object[n]; for (int i = 0; i < n; i++) { l[i] = id + "@" + place + "." + i; Moves.At(v, place).Id = id; Moves.At(v, place).Things.Add(l[i]); } return l; }
        static void Fill(Inventory v, int lo, int hi) { for (int i = lo; i < hi; i++) Fill(v, "x" + i, 1, i); }
        static void Once(Inventory v, IEnumerable<object> expect, IEnumerable<object> outside = null)
        {
            var seen = new HashSet<object>(); int all = 0;
            for (int p = 0; p < Moves.Places(v); p++) foreach (var t in Moves.At(v, p).Things) { all++; Assert.That(seen.Add(t), $"{t} twice"); }
            if (outside != null) foreach (var t in outside) { all++; Assert.That(seen.Add(t), $"{t} twice"); }
            foreach (var t in expect) Assert.That(seen.Contains(t), $"{t} lost");
            for (int p = 0; p < Moves.Places(v); p++) { var s = Moves.At(v, p); Assert.That(s.Empty == (s.Id == null), $"place {p}: kind and count agree"); }
        }

        [Test] public void ADragMovesAStackAndAnotherKindChangesPlacesWhole()
        {
            var v = Make(); var a = Fill(v, "stick", 3, 12); var b = Fill(v, "cobble", 2, 13);
            Assert.That(Moves.Move(v, 12, 14, 3), Is.EqualTo(Moves.Result.Moved));
            Assert.That(Moves.Move(v, 14, 13, 3), Is.EqualTo(Moves.Result.Swapped)); Assert.That(v.Slots[13].Id, Is.EqualTo("stick")); Assert.That(v.Slots[14].Id, Is.EqualTo("cobble"));
            Assert.That(Moves.Move(v, 13, 14, 1), Is.EqualTo(Moves.Result.Refused), "half a stack onto another kind");
            Once(v, new List<object>(a) { b[0], b[1] });
        }

        [Test] public void ASplitTakesHalfIntoAnEmptyPlace()
        {
            var v = Make(); var a = Fill(v, "stick", 5, 12);
            Assert.That(Moves.Move(v, 12, 20, 3), Is.EqualTo(Moves.Result.Moved)); Assert.That(v.Slots[12].Count, Is.EqualTo(2)); Assert.That(v.Slots[20].Count, Is.EqualTo(3)); Once(v, a);
        }

        [Test] public void AStackAtItsTopTakesNoMoreAndTheRestStays()
        {
            var v = Make(); var a = Fill(v, "stick", 4, 12); var b = Fill(v, "stick", 3, 13);
            Assert.That(Moves.Move(v, 13, 12, 3), Is.EqualTo(Moves.Result.ToppedUp)); Assert.That(v.Slots[12].Count, Is.EqualTo(5)); Assert.That(v.Slots[13].Count, Is.EqualTo(2));
            Assert.That(Moves.Move(v, 13, 12, 2), Is.EqualTo(Moves.Result.Refused), "full stack"); Assert.That(v.Slots[13].Count, Is.EqualTo(2));
            Once(v, new List<object>(a) { b[0], b[1], b[2] });
        }

        [Test] public void ShiftClickToAFullBarMovesNothingAndToThePackMovesWhatFits()
        {
            var v = Make(); Fill(v, 0, 10); var a = Fill(v, "stick", 3, 12);
            Assert.That(Moves.Quick(v, 12), Is.EqualTo(0), "the bar is full"); Assert.That(v.Slots[12].Count, Is.EqualTo(3));
            var v2 = Make(); var s = Fill(v2, "stick", 4, 0); Fill(v2, 10, 39); var t = Fill(v2, "stick", 4, 39); // the pack is full but for 1 stick on top of place 39
            Assert.That(Moves.Quick(v2, 0), Is.EqualTo(1)); Assert.That(v2.Slots[0].Count, Is.EqualTo(3)); Assert.That(v2.Slots[39].Count, Is.EqualTo(5));
            Once(v, a); Once(v2, new List<object>(s) { t[0], t[1], t[2], t[3] });
        }

        [Test] public void ATwoHandThingGoesOnlyToAWeaponPlaceAndNeverOntoTheBarOrIntoThePack()
        {
            var v = Make(); var r = Fill(v, "rifle", 1, W1); var x = Fill(v, "stick", 2, 3);
            Assert.That(Moves.Move(v, W1, 4, 1), Is.EqualTo(Moves.Result.Refused));
            Assert.That(Moves.Move(v, W1, 3, 1), Is.EqualTo(Moves.Result.Refused), "nor by changing places with the sticks");
            Assert.That(Moves.Quick(v, W1), Is.EqualTo(0));
            Assert.That(Moves.Move(v, W1, W2, 1), Is.EqualTo(Moves.Result.Moved), "weapon place to weapon place");
            Assert.That(Moves.Move(v, 3, W1, 2), Is.EqualTo(Moves.Result.Refused), "sticks are no weapon");
            Once(v, new List<object>(r) { x[0], x[1] });
        }

        [Test] public void AWeaponPlaceIsAPlaceLikeAnyOtherAndHoldsOne()
        {
            var v = Make(); var a = Fill(v, "axe", 1, 2); var r = Fill(v, "rifle", 1, W1);
            Assert.That(Moves.Move(v, 2, W2, 1), Is.EqualTo(Moves.Result.Moved));
            Assert.That(Moves.Move(v, W2, W1, 1), Is.EqualTo(Moves.Result.Swapped), "axe and rifle change weapon places");
            Assert.That(Moves.Quick(v, W2), Is.EqualTo(0), "the rifle stays: no place on the bar or in the pack takes it");
            Assert.That(Moves.Quick(v, W1), Is.EqualTo(1)); Assert.That(v.Slots[0].Id, Is.EqualTo("axe"), "shift-click: the axe to the bar");
            Assert.That(v.CountOf("axe"), Is.EqualTo(1)); Once(v, new[] { a[0], r[0] });
        }

        [Test] public void DroppingOutHandsEachThingOverOnce()
        {
            var v = Make(); var a = Fill(v, "stick", 5, 12);
            var g = Moves.Hold(v, 12, 2); var out1 = Moves.DropOut(v, g, out var id); Assert.That(id, Is.EqualTo("stick")); Assert.That(out1.Count, Is.EqualTo(2));
            var out2 = Moves.Take(v, 12, 99, out _); Assert.That(out2.Count, Is.EqualTo(3), "ctrl-click: the whole stack"); Assert.That(v.Slots[12].Empty);
            var all = new List<object>(out1); all.AddRange(out2); Once(v, a, all);
        }

        [Test] public void TheWindowClosedInTheMiddleOfADragMovesNothing()
        {
            var v = Make(); var a = Fill(v, "stick", 3, 12); int ver = v.Version;
            var g = Moves.Hold(v, 12, 3); g = default; // closed: the grab is forgotten
            Assert.That(Moves.Drop(v, g, 20), Is.EqualTo(Moves.Result.Nothing)); Assert.That(v.Version, Is.EqualTo(ver)); Assert.That(v.Slots[12].Count, Is.EqualTo(3)); Once(v, a);
        }

        [Test] public void DyingWithAStackInTheHandDropsNothingTwice()
        {
            var v = Make(); var a = Fill(v, "stick", 3, 12);
            var g = Moves.Hold(v, 12, 3); var dead = v.Clear(); // his death empties the pack (the caller lays it out)
            Assert.That(Moves.Drop(v, g, 20), Is.EqualTo(Moves.Result.Nothing)); Assert.That(Moves.DropOut(v, g, out _), Is.Empty);
            Once(v, a, dead);
        }

        [Test] public void AHitThatTakesPartOfTheGrabbedStackMovesOnlyWhatIsLeft()
        {
            var v = Make(); var a = Fill(v, "stick", 3, 12);
            var g = Moves.Hold(v, 12, 3); var burnt = v.TakeFrom(12); // a hit or a fire took one while it was held
            Assert.That(Moves.Drop(v, g, 20), Is.EqualTo(Moves.Result.Moved)); Assert.That(v.Slots[20].Count, Is.EqualTo(2)); Assert.That(v.Slots[12].Empty);
            Once(v, a, new[] { burnt });
        }

        [Test] public void AKindChangedUnderTheGrabIsNotMoved()
        {
            var v = Make(); var a = Fill(v, "stick", 1, 12);
            var g = Moves.Hold(v, 12, 1); var s = v.TakeFrom(12); var c = Fill(v, "cobble", 1, 12);
            Assert.That(Moves.Drop(v, g, 20), Is.EqualTo(Moves.Result.Nothing)); Assert.That(v.Slots[12].Id, Is.EqualTo("cobble")); Once(v, c, new[] { s });
        }

        [Test] public void ThePackIsThirtyPlacesAndTheGearIsNotCountedAsPack()
        {
            var v = Make(); Assert.That(v.PackSlots, Is.EqualTo(30)); Fill(v, "axe", 1, W1);
            Assert.That(v.CountOf("axe"), Is.EqualTo(0), "gear is not in the pack's counts"); Assert.That(v.RoomFor("stick"), Is.EqualTo(0));
        }
    }
}
