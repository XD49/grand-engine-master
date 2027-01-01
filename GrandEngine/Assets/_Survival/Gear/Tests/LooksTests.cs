using System.Linq;
using GE.Survival.Core;
using NUnit.Framework;

namespace GE.Survival.Gear.Tests
{
    public class LooksTests
    {
        static LookBook Book() => new LookBook(GearTests.Load);

        [Test]
        public void TheSuitHasItsFourColoursAndOrangeIsFirst()
        {
            var b = Book();
            Assert.IsEmpty(b.Faults);
            CollectionAssert.AreEqual(new[] { "suit_orange", "suit_red", "suit_blue", "suit_black" }, b.Of("suit").Select(r => r.Id));
            Assert.AreEqual(4, b.Of("suit").Select(r => r.Tint).Distinct().Count());
            Assert.AreEqual("suit_orange", b.Shown(new Looks(), "suit").Id);
        }

        [Test]
        public void EveryPartHasADefaultAndThereAreFiveSliders()
        {
            var b = Book();
            foreach (var part in GearTables.Parts)
                Assert.IsNotNull(b.Shown(new Looks(), part), part);
            CollectionAssert.AreEquivalent(new[] { "height", "shoulders", "chest_waist", "arms", "legs" }, b.Sliders.Keys);
        }

        [Test]
        public void APickIsOfItsPartAndASliderStaysInItsRange()
        {
            var b = Book();
            var l = new Looks();
            Assert.IsFalse(l.Pick(b, "hair", "suit_red"));
            Assert.IsFalse(l.Pick(b, "hair", null));
            Assert.IsTrue(l.Pick(b, "suit", "suit_red"));
            Assert.IsFalse(l.Slide(b, "nose", 1f));
            Assert.IsFalse(l.Slide(b, "arms", float.NaN));
            foreach (var s in b.Sliders.Values)
            {
                Assert.AreEqual(1f, b.Scale(l, s.Id), "as the body was made");
                l.Slide(b, s.Id, -5f);
                Assert.AreEqual(s.Least, b.Scale(l, s.Id), 1e-5f, s.Id);
                l.Slide(b, s.Id, 5f);
                Assert.AreEqual(s.Most, b.Scale(l, s.Id), 1e-5f, s.Id);
            }
        }

        [Test]
        public void HisLooksComeBackFromTheirText()
        {
            var b = Book();
            var l = new Looks();
            Assert.AreEqual("", l.Out());
            l.Pick(b, "suit", "suit_blue");
            l.Pick(b, "hair", "hair_1");
            l.Slide(b, "legs", 0.3333333f);
            var back = new Looks();
            Assert.IsTrue(back.In(l.Out()));
            Assert.AreEqual(l.Out(), back.Out());
            Assert.AreEqual(b.Scale(l, "legs"), b.Scale(back, "legs"));
            Assert.IsFalse(back.In("suit"), "broken");
            Assert.AreEqual(l.Out(), back.Out(), "he keeps what he had");
            Assert.IsTrue(back.In(""));
            Assert.AreEqual("suit_orange", b.Shown(back, "suit").Id);
        }

        [Test]
        public void AHairOfANewerBuildIsKeptAndShowsAsTheDefault()
        {
            var l = new Looks();
            Assert.IsTrue(l.In("hair=hair_99"));
            Assert.AreEqual("hair_none", Book().Shown(l, "hair").Id);
            Assert.AreEqual("hair=hair_99", l.Out());
        }

        [Test]
        public void EachPlayerHasHisOwn()
        {
            var b = Book();
            var one = Players.PartsOf(901).Of<Looks>();
            var two = Players.PartsOf(902).Of<Looks>();
            one.Pick(b, "suit", "suit_black");
            Assert.AreEqual("suit_black", b.Shown(Players.PartsOf(901).Of<Looks>(), "suit").Id);
            Assert.AreEqual("suit_orange", b.Shown(two, "suit").Id);
            one.Clear();
        }
    }
}
