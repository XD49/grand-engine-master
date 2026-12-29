using NUnit.Framework;
using GE.Survival.Inventory;

namespace GE.Survival.Loop.Tests
{
    // REWORK-1 (director 12-29): no durability on anything for now. The axe was a Worn with 120 strikes (LoopSettings.axeDurability);
    // now it is a plain thing: no wear count, no wear bar, nothing to break. Its own commit, apart from any table conversion.
    public class AxeNoWearTests
    {
        [Test]
        public void TheSettingsHaveNoAxeDurability()
        {
            Assert.That(typeof(LoopSettings).GetField("axeDurability"), Is.Null, "LoopSettings.axeDurability is gone");
        }

        [Test]
        public void ANewAxeIsAPlainThingThatNeverWears()
        {
            var axe = LoopCraft.NewAxe();
            Assert.That(axe, Is.Not.InstanceOf<Worn>(), "the axe is not a Worn");
            var inv = new Inventory.Inventory(10, 30);
            int at = inv.Add("axe", axe);
            Assert.That(at, Is.GreaterThanOrEqualTo(0), "it goes in");
            Assert.That(inv.WornAt(at), Is.Null, "no wear on its place, so no wear bar is drawn");
            Assert.That(inv.Wear(inv.WornAt(at), 1000), Is.False, "a thousand strikes break nothing");
            Assert.That(inv.CountOf("axe"), Is.EqualTo(1), "the axe is still there");
        }
    }
}
