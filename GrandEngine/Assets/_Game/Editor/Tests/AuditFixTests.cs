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

        // A7 (Systems tutorial unlock fix v01): "Mine iron ore" (6b) sits between Mine coal (6) and the ship (7), 10 iron;
        // step 8 says craft (Tab) and build view (B). A8: the inserter unlock is under the start belts.
        [Test]
        public void Tutorial_Step6b_MineIron()
        {
            var st = Tutorial.Steps;
            int i = st.FindIndex(s => s.tag == "6b");
            Assert.Greater(i, 0, "step 6b is loaded");
            Assert.AreEqual("6", st[i - 1].tag); Assert.AreEqual("7", st[i + 1].tag);
            Assert.AreEqual(6, st[i].id, "6b keeps step 6's number for the step rules");
            Assert.AreEqual("mined:Iron", st[i].counter); Assert.AreEqual(10, st[i].goal);
            var s8 = st.Find(s => s.tag == "8");
            StringAssert.Contains("(Tab)", s8.text); StringAssert.Contains("B: build view", s8.text);
            Assert.LessOrEqual(Knobs.GetI("unlock_belt_n", 20), Knobs.GetI("start_belts", 14));
            bool drillWas = Tech.Unlocked[(int)BKind.Drill]; // 25 mined unlocks the drill: put it back after
            try
            {
            Tutorial.LineForTest(true); // walk the counters from step 1
            for (int n = 0; n < Tutorial.PileSize; n++) Tutorial.Ev("pickup");
            Tutorial.Ev("fill"); Tutorial.Ev("ignite");
            for (int n = 0; n < 3; n++) Tutorial.Ev("shift");
            Tutorial.Ev("bars_taken");
            Assert.AreEqual("6", Tutorial.StepTag);
            for (int n = 0; n < 15; n++) Tutorial.Ev("mined", "Coal");
            Assert.AreEqual("6b", Tutorial.StepTag);
            for (int n = 0; n < 9; n++) Tutorial.Ev("mined", "Iron");
            Assert.AreEqual("6b", Tutorial.StepTag);
            Tutorial.Ev("mined", "Iron");
            Assert.AreEqual("7", Tutorial.StepTag);
            }
            finally { Tech.Unlocked[(int)BKind.Drill] = drillWas; }
        }

        // LD yard check: the start pile lies at (7, -27), off the bar shelf apron in front of the south face (was (2.5, -26))
        [Test]
        public void Tutorial_StartPileOffTheShelf()
        {
            var p = Tutorial.PilePos;
            Assert.AreEqual(7f, p.x, 1e-4f);
            Assert.AreEqual(-EngineCore.Half - 3.5f, p.z, 1e-4f);
            if (UnityEngine.Mathf.Approximately(EngineCore.Half, 23.5f)) Assert.AreEqual(-27f, p.z, 1e-4f);
        }

        // A12: in a full freeze the drop pod lands inside the ember zone; otherwise 4.5 m out as before
        [Test]
        public void Engineer_PodInsideEmberZoneWhenFrozen()
        {
            Assert.AreEqual(4.5f, Engineer.PodOutM(false), 1e-4f);
            float frozen = Engineer.PodOutM(true);
            Assert.Less(frozen, Knobs.Get("ember_zone_m", 4f), "inside the ember zone");
            Assert.Greater(frozen, 0.5f, "still off the engine face");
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
                if (EngineCore.I) { UnityEngine.Object.DestroyImmediate(EngineCore.I.gameObject); EngineCore.I = null; } // C4's line reads the chamber: no engine left by an earlier test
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
