using System.Linq;
using GE.Survival.Core;
using GE.Survival.Kept;
using NUnit.Framework;

namespace GE.Survival.Gear.Tests
{
    // Magazines as things in the pack. Pure, as GearTests
    public class PackMagsTests
    {
        static ulong made;
        static readonly Table things = GearTests.Load("things");
        static readonly GearBook book = new GearBook(GearTests.Load);

        static Inventory.Inventory Pack(params (string id, int n)[] has)
        {
            var p = GearTests.NewPack(things);
            foreach (var (id, n) in has)
                for (int i = 0; i < n; i++)
                    Assert.GreaterOrEqual(p.Add(id, id), 0, id);
            return p;
        }

        static Weapon Gun(string row, params string[] mods)
        {
            var w = book.Make(row, new ThingId(1, KeptId.Made(0, ++made)));
            for (int i = 0; i < mods.Length; i++)
                Assert.AreEqual(Fit.Yes, w.PutMod(i, mods[i]));
            return w;
        }

        [Test]
        public void EveryMagazineIsAThingThatStacksByItsOwnRow()
        {
            foreach (var id in book.Magazines.Keys)
            {
                int stack = things[id].Whole("stack");
                Assert.Greater(stack, 1, id);
                var p = Pack((id, stack + 1));
                CollectionAssert.AreEquivalent(new[] { stack, 1 }, p.Slots.Where(s => s.Id == id).Select(s => s.Count), id);
            }
        }

        [Test]
        public void KindsDoNotMixAndThereIsNoCapButTheRoom()
        {
            var p = Pack(("magazine", 2), ("hard_magazine", 2));
            Assert.AreEqual(2, p.Slots.Count(s => !s.Empty));
            int n = 4;
            while (n < 10000 && p.Add("magazine", "magazine") >= 0)
                n++;
            Assert.AreEqual(6 * (p.Slots.Length - 1) + 2, n);
        }

        [Test]
        public void AReloadTakesTheMagazineOutOfHisPackOnly()
        {
            var mine = Pack(("magazine", 3));
            var other = Pack(("magazine", 3));
            var w = Gun("rifle");
            Assert.AreEqual(1, PackMags.Reload(w, mine));
            Assert.AreEqual((45, 2, 3), (w.Left, mine.CountOf("magazine"), other.CountOf("magazine")));
            Assert.IsFalse(PackMags.CanReload(w, mine), "it is full");
            Assert.AreEqual(0, PackMags.Reload(w, mine));
            Assert.AreEqual(2, mine.CountOf("magazine"));
            w.Shoot();
            Assert.AreEqual(1, PackMags.Reload(w, mine));
            w.Shoot();
            PackMags.Reload(w, mine);
            w.Shoot();
            Assert.AreEqual(0, PackMags.Reload(w, mine), "none left");
            Assert.AreEqual(44, w.Left);
            Assert.AreEqual(1, PackMags.Reload(w, other), "the gun in another player's hands loads from that player's pack");
        }

        [Test]
        public void TheBigMagazineTakesTwoAndOneWhenHeHasOne()
        {
            var p = Pack(("magazine", 3));
            var w = Gun("rifle", "big_magazine");
            Assert.AreEqual(2, PackMags.Reload(w, p));
            Assert.AreEqual((90, 1), (w.Left, p.CountOf("magazine")));
            for (int i = 0; i < 60; i++)
                w.Shoot();
            Assert.AreEqual(1, PackMags.Reload(w, p));
            Assert.AreEqual((45, 0), (w.Left, p.CountOf("magazine")));
        }

        [Test]
        public void HeChoosesTheKindAndTheGunKeepsTheChoice()
        {
            var p = Pack(("magazine", 2), ("hard_magazine", 2), ("hard_shells", 4));
            var w = Gun("rifle");
            PackMags.Reload(w, p);
            Assert.AreEqual("magazine", w.Loaded);
            Assert.AreEqual("hard_magazine", PackMags.Choose(w, p));
            Assert.IsTrue(PackMags.CanReload(w, p), "a full gun changes its kind");
            PackMags.Reload(w, p);
            Assert.AreEqual(("hard_magazine", 18f), (w.Loaded, w.Numbers.Damage));
            w.Shoot();
            PackMags.Reload(w, p);
            Assert.AreEqual("magazine", PackMags.Next(w, p), "the hard ones ran out");
            p.Add("hard_magazine", "hard_magazine");
            Assert.AreEqual("hard_magazine", PackMags.Next(w, p));
            Assert.AreEqual("magazine", PackMags.Choose(w, p), "round again, and never another gun's");
        }

        [Test]
        public void TheSmallestStackGoesFirst()
        {
            var p = Pack(("magazine", 7));
            var w = Gun("rifle");
            PackMags.Reload(w, p);
            CollectionAssert.AreEqual(new[] { 6 }, p.Slots.Where(s => !s.Empty).Select(s => s.Count));
        }
    }
}
