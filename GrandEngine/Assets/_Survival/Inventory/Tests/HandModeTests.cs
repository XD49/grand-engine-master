using NUnit.Framework;

namespace GE.Survival.Inventory.Tests
{
    // PACK-WINDOW-1: work mode and fight mode (the director, 12-30). Keys from the gear_slots rows: 1 weapon 1, 2 weapon 2, 3 pistol, 4 throw.
    public sealed class HandModeTests
    {
        // the gear in the table's order: ... throw (10), weapon_1 (11), weapon_2 (12), pistol (13)
        const int Throw = 10, W1 = 11, W2 = 12, Pistol = 13;
        static int Key(int k) => k == 1 ? W1 : k == 2 ? W2 : k == 3 ? Pistol : k == 4 ? Throw : -1;
        static Inventory Make() { var v = new Inventory(10, 30); v.SetGear(14); return v; }
        static void Put(Inventory v, Slot s, string id) { s.Id = id; s.Things.Add(id); }

        [Test] public void ItStartsInWorkModeAndOneToZeroPickTheTenBarPlaces()
        {
            var v = Make(); var m = new HandMode(Key);
            Assert.That(m.Now, Is.EqualTo(HandMode.Mode.Work)); Assert.That(m.Sign, Is.EqualTo("WORK"));
            for (int k = 1; k <= 10; k++) Assert.That(m.Press(v, k, false).Place, Is.EqualTo(k - 1), $"key {k % 10}");
        }

        [Test] public void InFightModeOneToFourDrawTheirSlotsAndFiveToZeroDoNothing()
        {
            var v = Make(); var m = new HandMode(Key);
            Put(v, v.Gear[W1], "axe"); Put(v, v.Gear[W2], "rifle"); Put(v, v.Gear[Pistol], "pistol");
            m.Tab(v, false); Assert.That(m.Now, Is.EqualTo(HandMode.Mode.Fight)); Assert.That(m.Sign, Is.EqualTo("FIGHT"));
            Assert.That(m.Press(v, 1, false).Place, Is.EqualTo(v.Size + W1));
            Assert.That(m.Press(v, 2, false).Place, Is.EqualTo(v.Size + W2));
            Assert.That(m.Press(v, 3, false).Place, Is.EqualTo(v.Size + Pistol));
            Assert.That(m.Press(v, 4, false).Nothing, "no grenade exists: the empty THROW slot's key does nothing");
            for (int k = 5; k <= 10; k++) Assert.That(m.Press(v, k, false).Nothing, $"key {k % 10} does nothing in fight mode");
            Assert.That(m.LastWeapon, Is.EqualTo(v.Size + Pistol), "an empty slot's key leaves the last weapon as it was");
        }

        [Test] public void TabDrawsTheLastWeaponAndBringsBackTheLastBarThing()
        {
            var v = Make(); var m = new HandMode(Key);
            Put(v, v.Slots[3], "stick"); Put(v, v.Gear[W2], "rifle");
            Assert.That(m.Tab(v, false).Nothing, "no weapon held yet: empty hands");
            m.Press(v, 2, false);
            Assert.That(m.Tab(v, false).Place, Is.EqualTo(-1), "back to work: no bar place picked yet");
            m.Press(v, 4, false); // the bar place with the stick
            Assert.That(m.Tab(v, false).Place, Is.EqualTo(v.Size + W2), "to fight: the rifle last held");
            Assert.That(m.Tab(v, false).Place, Is.EqualTo(3), "to work: the stick last held");
        }

        [Test] public void AWeaponThatLeftItsSlotIsNotDrawn()
        {
            var v = Make(); var m = new HandMode(Key); Put(v, v.Gear[W1], "axe");
            m.Tab(v, false); m.Press(v, 1, false); m.Tab(v, false);
            v.Gear[W1].Things.Clear(); v.Gear[W1].Id = null; // moved to the pack while in work mode
            Assert.That(m.Tab(v, false).Nothing, "nothing to draw: empty hands, not an empty slot in the hand");
        }

        [Test] public void TabDoesNothingWhileTheWindowIsOpen()
        {
            var v = Make(); var m = new HandMode(Key); int ver = m.Version;
            Assert.That(m.Tab(v, true).Nothing); Assert.That(m.Now, Is.EqualTo(HandMode.Mode.Work)); Assert.That(m.Version, Is.EqualTo(ver));
        }

        [Test] public void TheSlotKeysComeFromTheRows()
        {
            var b = MakeBookTests.Book();
            Assert.That(b.Slots[b.SlotOfKey(1)].Id, Is.EqualTo("weapon_1"));
            Assert.That(b.Slots[b.SlotOfKey(2)].Id, Is.EqualTo("weapon_2"));
            Assert.That(b.Slots[b.SlotOfKey(3)].Id, Is.EqualTo("pistol"));
            Assert.That(b.Slots[b.SlotOfKey(4)].Id, Is.EqualTo("throw"));
            for (int k = 5; k <= 9; k++) Assert.That(b.SlotOfKey(k), Is.EqualTo(-1), $"key {k} has no slot");
            Assert.That(b.SlotOfKey(1), Is.EqualTo(W1)); Assert.That(b.SlotOfKey(3), Is.EqualTo(Pistol)); Assert.That(b.SlotOfKey(4), Is.EqualTo(Throw)); // this test's numbering
            var v = new Inventory(10, 30); v.SetGear(b.Slots.Count); var m = new HandMode(b.SlotOfKey);
            Put(v, v.Gear[b.SlotOfKey(3)], "pistol"); m.Tab(v, false);
            Assert.That(m.Press(v, 3, false).Place, Is.EqualTo(v.Size + b.SlotOfKey(3)));
        }
    }
}
