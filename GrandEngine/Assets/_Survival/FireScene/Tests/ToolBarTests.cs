using GE.Survival.FireScene;
using NUnit.Framework;

namespace GE.Survival.FireScene.Tests
{
    // TOOLBAR: the slot rules (keys 1-7, the same key puts it away, a kit, counts)
    public sealed class ToolBarTests
    {
        [Test] public void FixedSlots_AxeOnOne_SticksOnSeven()
        {
            Assert.AreEqual(0, ToolBarState.SlotOf("axe")); Assert.AreEqual(4, ToolBarState.SlotOf("matches")); Assert.AreEqual(6, ToolBarState.SlotOf("sticks"));
            Assert.AreEqual(ToolBarState.None, ToolBarState.SlotOf("raise"));
        }

        [Test] public void TheSameKeyAgain_PutsItAway()
        {
            var b = new ToolBarState();
            Assert.AreEqual(0, b.Press(0)); Assert.AreEqual("axe", b.SelectedId);
            Assert.AreEqual(ToolBarState.None, b.Press(0)); Assert.IsNull(b.SelectedId);
            Assert.AreEqual(1, b.Press(1)); Assert.AreEqual(2, b.Press(2));
        }

        [Test] public void AKit_LimitsTheSlots_AndPutsAwayWhatLeft()
        {
            var b = new ToolBarState(); b.Press(1);
            b.SetKit(new[] { "axe", "matches", "spoon" });
            Assert.IsNull(b.SelectedId, "the shovel left the kit: out of the hands");
            Assert.IsTrue(b.Has("axe")); Assert.IsFalse(b.Has("shovel")); StringAssert.Contains("spoon", b.Last);
            Assert.AreEqual(ToolBarState.None, b.Press(1), "no shovel in this kit");
        }

        [Test] public void Counts_NoneLeft_CannotBeTaken_LastOneUsed_PutsItAway()
        {
            var b = new ToolBarState(); b.SetKit(new[] { "axe", "matches", "kindling" });
            b.SetCount("matches", 1); b.SetCount("kindling", 0); b.SetCount("axe", 5);
            Assert.AreEqual(0, b.CountOf("axe"), "the axe is not counted");
            Assert.AreEqual(ToolBarState.None, b.Press(5), "no kindling left");
            Assert.AreEqual(4, b.Press(4)); b.SetCount("matches", 0);
            Assert.IsNull(b.SelectedId, "the last match struck: empty hands");
            b.SetCount("matches", -3); Assert.AreEqual(0, b.CountOf("matches"));
        }

        [Test] public void Default_IsTheFourToolsAndTheMatches()
        {
            var b = new ToolBarState();
            for (int i = 0; i < 5; i++) Assert.IsTrue(b.Has(i), ToolBarState.Ids[i]);
            Assert.IsFalse(b.Has("kindling")); Assert.IsFalse(b.Has("sticks"));
            Assert.IsNull(b.SelectedId);
        }
    }
}
