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

        // B3: the crank catch ends C1; C4 goes on to "ship" after the catch, and a ship ends it
        [Test]
        public void Tutorial_ColdSteps_CatchEndsC1_C4SaysShip()
        {
            try
            {
                Tutorial.ColdForTest(true);
                Tutorial.Ev("cold_start"); Tutorial.Tick(0.1f); Tutorial.TakeTitle(out _, out _);
                Assert.AreEqual("Crank the Engine awake", Tutorial.ColdLine);
                Tutorial.Ev("jump_start");
                Assert.AreEqual("", Tutorial.ColdLine, "the catch ends C1");
                Tutorial.Ev("ring_zero"); Tutorial.Tick(0.1f); Tutorial.TakeTitle(out _, out _);
                Assert.AreEqual("Bring coal to the fire", Tutorial.ColdLine);
                Tutorial.Ev("jump_start");
                Assert.AreEqual("Ship a burn to warm the ring", Tutorial.ColdLine);
                Tutorial.Ev("ring_ship");
                Assert.AreEqual("", Tutorial.ColdLine);
            }
            finally { Tutorial.ColdForTest(false); }
        }

        // C1: paused, the game reads no keys (the pause screen reads Esc raw); C4: an Esc that was used reads false for the rest of the frame
        [Test]
        public void In_PausedReadsNothing_EscUsedOnce()
        {
            try
            {
                In.FakeTapNow(K.Ignite); In.FakePress(K.Gas);
                Assert.IsTrue(In.Down(K.Ignite)); Assert.IsTrue(In.Held(K.Gas));
                PauseScreen.ForTest(true);
                Assert.IsFalse(In.Down(K.Ignite)); Assert.IsFalse(In.Held(K.Gas)); Assert.AreEqual(UnityEngine.Vector2.zero, In.MouseDelta);
                Assert.IsTrue(In.DownRaw(K.Ignite), "the pause screen still reads its key");
                PauseScreen.ForTest(false);
                Assert.IsTrue(In.Held(K.Gas));
                In.FakeTapNow(K.Esc);
                Assert.IsTrue(In.Down(K.Esc));
                In.UseEsc();
                Assert.IsFalse(In.Down(K.Esc), "one Esc = one thing");
                Assert.IsTrue(In.DownRaw(K.Esc));
            }
            finally { PauseScreen.ForTest(false); In.FakeClear(); }
        }
    }
}
