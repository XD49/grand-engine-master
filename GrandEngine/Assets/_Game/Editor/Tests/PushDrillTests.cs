using NUnit.Framework;

namespace GrandEngine.Tests
{
    // The Push drill's bar / timer maths (Final push v02 §1, Fight Gym only): PushMath.
    public class PushDrillTests
    {
        static readonly (string k, float v)[] Pin =
        {
            ("fight_push_quota_s", 360f), ("fight_push_fill_cap", 1.25f), ("fight_push_step", 0.1f), ("fight_push_steps_max", 8f),
            ("fight_push_red_steps", 2f), ("fight_push_step_drop_s", 5f), ("fight_push_siphon_cut", 0.05f), ("fight_push_siphon_group", 4f),
            ("fight_push_bonus_a_s", 50f), ("fight_push_bonus_b_s", 45f), ("fight_push_bonus_c_s", 38f), ("fight_push_bonus_t1_s", 120f), ("fight_push_bonus_t2_s", 240f),
        };
        readonly float[] old = new float[Pin.Length];
        [SetUp] public void Up() { FreshStatics.Begin(); for (int i = 0; i < Pin.Length; i++) { old[i] = Knobs.Get(Pin[i].k, Pin[i].v); Knobs.Set(Pin[i].k, Pin[i].v); } }
        [TearDown] public void Down() { for (int i = 0; i < Pin.Length; i++) Knobs.Set(Pin[i].k, old[i]); FreshStatics.End(); }

        static float FillTime(float output) { float bar = 0f, t = 0f; while (bar < 1f && t < 2000f) { bar += PushMath.FillPerS(output) * 0.1f; t += 0.1f; } return t; }

        [Test]
        public void Bar_FillsIn6Min_AtNeeded_CappedAt125()
        {
            Assert.AreEqual(360f, FillTime(1f), 0.2f, "100% fills in 6:00");
            Assert.AreEqual(288f, FillTime(1.25f), 0.2f, "125% fills in 4:48 (the spec's ~4:50)");
            Assert.AreEqual(288f, FillTime(2f), 0.2f, "over the cap is the cap");
            Assert.AreEqual(600f, FillTime(0.6f), 0.2f, "60% with no multiplier runs to 10:00");
        }

        [Test]
        public void Base_And_Multiplier_MatchTheSpecTable()
        {
            var faces = new[] { 1f, 1f, 1f, 1f };
            Assert.AreEqual(0.85f, PushMath.Base(0.85f, faces, 0), 1e-4f);
            Assert.AreEqual(1.02f, PushMath.Output(0.85f, 2, true), 1e-4f, "85% x1.2 (step 2) reaches 100%");
            Assert.AreEqual(1.02f, PushMath.Output(0.60f, 7, true), 1e-4f, "60% x1.7 (step 7)");
            Assert.AreEqual(0.60f, PushMath.Output(0.60f, 7, false), 1e-4f, "engine not running (a stall's restart): base only");
            faces[1] = 0f; Assert.AreEqual(0.85f * 0.75f, PushMath.Base(0.85f, faces, 0), 1e-4f, "a fallen face is -25%");
            faces[1] = 1f; faces[2] = 0.95f; Assert.AreEqual(0.85f * (0.75f + 0.25f * 0.95f), PushMath.Base(0.85f, faces, 0), 1e-4f, "a stall scar is -5% of that face");
            faces[2] = 1f; Assert.AreEqual(0.85f * 0.95f, PushMath.Base(0.85f, faces, 7), 1e-4f, "7 Siphons = one group of 4");
            Assert.AreEqual(0.85f * 0.90f, PushMath.Base(0.85f, faces, 8), 1e-4f, "8 Siphons = two groups");
        }

        [Test]
        public void Rev_RedCountsDouble_Capped()
        {
            Assert.AreEqual(1, PushMath.Rev(0, false));
            Assert.AreEqual(2, PushMath.Rev(0, true));
            Assert.AreEqual(8, PushMath.Rev(7, true), "capped at 8");
            Assert.AreEqual(1.8f, PushMath.Mult(8), 1e-4f);
        }

        [Test]
        public void BonusTimer_Drains_OffLever_ThenDropsAStepEvery5s()
        {
            Assert.AreEqual(50f, PushMath.BonusFull(0f)); Assert.AreEqual(45f, PushMath.BonusFull(130f)); Assert.AreEqual(38f, PushMath.BonusFull(300f));
            float bonus = 50f, drop = 0f; int steps = 4;
            for (int i = 0; i < 300; i++) PushMath.Tick(ref bonus, ref drop, ref steps, 0.1f, true);
            Assert.AreEqual(50f, bonus, 1e-3f, "at the lever it holds"); Assert.AreEqual(4, steps);
            for (int i = 0; i < 499; i++) PushMath.Tick(ref bonus, ref drop, ref steps, 0.1f, false);
            Assert.Greater(bonus, 0f); Assert.AreEqual(4, steps, "while any time is left the multiplier holds");
            for (int i = 0; i < 2; i++) PushMath.Tick(ref bonus, ref drop, ref steps, 0.1f, false);
            Assert.AreEqual(0f, bonus);
            for (int i = 0; i < 45; i++) PushMath.Tick(ref bonus, ref drop, ref steps, 0.1f, false);
            Assert.AreEqual(4, steps, "not yet 5 s empty");
            for (int i = 0; i < 6; i++) PushMath.Tick(ref bonus, ref drop, ref steps, 0.1f, false);
            Assert.AreEqual(3, steps, "-1 step after 5 s");
            for (int i = 0; i < 200; i++) PushMath.Tick(ref bonus, ref drop, ref steps, 0.1f, true);
            Assert.AreEqual(0, steps, "back at the lever with the timer empty it keeps dropping, to x1.0");
        }
    }
}
