using NUnit.Framework;

namespace GrandEngine.Tests
{
    // Playtest A dead-end audit v01 fixes (coder1/playtest-a-fixes): the tutorial line and the stage line.
    public class AuditFixTests
    {
        [SetUp] public void Up() => FreshStatics.Begin();
        [TearDown] public void Down() { Tutorial.LineForTest(false); FreshStatics.End(); }

        // A2: lit during step 1 (the pile can light it early) -> steps 2 and 3 pass, the line goes on to "Shift gears"
        [Test]
        public void Tutorial_IgniteBeforeItsStep_LineGoesOn()
        {
            Tutorial.LineForTest(true);
            Assert.AreEqual(1, Tutorial.StepId);
            Tutorial.Ev("ignite");
            for (int i = 0; i < Tutorial.PileSize; i++) Tutorial.Ev("pickup");
            Assert.AreEqual(4, Tutorial.StepId, "steps 2 and 3 pass once the engine was ever lit");
        }

        // A2: a crank start (jump_start, never ignite) counts as lit too
        [Test]
        public void Tutorial_JumpStartCountsAsLit()
        {
            Tutorial.LineForTest(true);
            for (int i = 0; i < Tutorial.PileSize; i++) Tutorial.Ev("pickup");
            Assert.AreEqual(2, Tutorial.StepId);
            Tutorial.Ev("jump_start");
            Assert.AreEqual(4, Tutorial.StepId);
        }

        // the normal order still works: fill, then ignite
        [Test]
        public void Tutorial_NormalOrder_FillThenIgnite()
        {
            Tutorial.LineForTest(true);
            for (int i = 0; i < Tutorial.PileSize; i++) Tutorial.Ev("pickup");
            Tutorial.Ev("fill");
            Assert.AreEqual(3, Tutorial.StepId);
            Tutorial.Ev("ignite");
            Assert.AreEqual(4, Tutorial.StepId);
        }

        // A5: a stall before the first ship opens hand mining
        [Test]
        public void Tutorial_SmeltColdOpensHandMining()
        {
            Tutorial.LineForTest(true);
            Assert.IsFalse(Tutorial.CanMine);
            Tutorial.Ev("smelt_cold");
            Assert.IsTrue(Tutorial.CanMine);
        }

        // B1: with the line done ("") the objective falls through to the Stage line (null); off -> null too
        [Test]
        public void Hud_TutorialObjective_FallsThroughWhenEmpty()
        {
            Tutorial.LineForTest(true);
            Assert.AreEqual(Tutorial.Line, Hud.TutorialObjective());
            Assert.IsFalse(string.IsNullOrEmpty(Hud.TutorialObjective()));
            Tutorial.Line = "";
            Assert.IsNull(Hud.TutorialObjective(), "after the last step the Stage line shows");
            Tutorial.LineForTest(false);
            Assert.IsNull(Hud.TutorialObjective());
        }
    }
}
