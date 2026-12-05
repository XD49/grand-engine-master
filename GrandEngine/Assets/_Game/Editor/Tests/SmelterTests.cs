using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // The continuous smelter (spec v02 LOCKED rev 3): the ship ladder, the BONUS -> BASE -> COLD cycle, a shorter ship refused,
    // a melt losing the load (45 s of no revs, the stage runs on), smelting at the stage %, and the A2 hand crank relighting it.
    public class SmelterTests
    {
        [SetUp] public void Up() => FreshStatics.Begin();
        [TearDown] public void Down() => FreshStatics.End();
        readonly List<GameObject> objs = new List<GameObject>();
        readonly Dictionary<string, float> saved = new Dictionary<string, float>();
        void Set(string k, float v) { if (!saved.ContainsKey(k)) saved[k] = Knobs.Get(k, -12345f); Knobs.Set(k, v); }

        EngineCore Engine()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true; // EngineCore.Make builds its look too (edit-mode material warnings)
            Set("smelt_on", 1); Set("ignite_min_load", 0);
            if (EngineCore.I) { Object.DestroyImmediate(EngineCore.I.gameObject); EngineCore.I = null; }
            Grid.Clear(); Cmds.Reset();
            var e = EngineCore.Make();
            var enGo = new GameObject("test engineer"); objs.Add(enGo);
            var en = enGo.AddComponent<Engineer>(); Engineer.I = en;
            en.transform.position = new Vector3(0, 0, -200); // far outside any blast
            for (int i = 0; i < 40; i++) e.AddFuel(OreType.Coal);
            for (int i = 0; i < 30; i++) e.AddFuel(OreType.Iron);
            return e;
        }
        void Cleanup()
        {
            foreach (var kv in saved) { if (kv.Value == -12345f) Knobs.Reload(); else Knobs.Set(kv.Key, kv.Value); }
            saved.Clear();
            Power.Reset(); // a melt leaves a blackout in the statics (FreshStatics doesn't reset Power)
            foreach (var o in objs) if (o) Object.DestroyImmediate(o);
            objs.Clear();
        }
        static void Run(float seconds) { int n = Mathf.CeilToInt(seconds / Sim.Dt); for (int i = 0; i < n; i++) Sim.Step(); }
        // a shift of the given grade, run until its spool lands
        static void Shift(EngineCore e, int grade) { Assert.IsTrue(e.ApplyShift(grade), "the shift is taken"); Run(Tune.SpoolTime + 0.1f); }

        [Test]
        public void Ladder_PctAndTimer()
        {
            try
            {
                var e = Engine();
                Assert.AreEqual(80f, e.RedStart, 0.01f, "red start 80 (spec heat scale)");
                Assert.AreEqual(0f, e.LadderPct(49f), "under half charge: a cold ship, no bonus");
                Assert.AreEqual(0.8f, e.LadderPct(60f), 0.001f, "safe ship 80%");
                Assert.AreEqual(0.9f, e.LadderPct(80f), 0.001f, "red entry 90%");
                Assert.AreEqual(0.95f, e.LadderPct(90f), 0.001f, "+1% per 2 heat");
                Assert.AreEqual(0.98f, e.LadderPct(96f), 0.001f);
                Assert.AreEqual(1f, e.LadderPct(100f), 0.001f, "100% at the wall (the optimum)");
                Assert.AreEqual(1f, e.LadderPct(110f), 0.001f, "capped at 100%");
                Assert.AreEqual(150f * 0.8f, e.LadderTimer(70f), 0.01f, "safe timer 150 x k");
                Assert.AreEqual(150f, e.LadderTimer(80f), 0.01f);
                Assert.AreEqual(225f, e.LadderTimer(100f), 0.01f, "150 x (1 + depth)");
                Assert.AreEqual(300f, e.LadderTimer(120f), 0.01f);
            }
            finally { Cleanup(); }
        }

        [Test]
        public void Cycle_Ship_Refuse_Smelt_Cold_Crank()
        {
            try
            {
                var e = Engine();
                e.Ignite();
                Assert.IsTrue(e.Running); Assert.AreEqual(SmeltStage.Base, e.Stage); Assert.AreEqual(0.6f, e.StagePct, 0.001f);
                Assert.AreEqual(30f, e.Heat, 0.01f, "lit at idle heat");
                int coal0 = e.Count;
                for (int i = 0; i < 4; i++) Shift(e, 2); // 30 + 4 x 15 = 90 (the 4th is from 75, below the red)
                Assert.AreEqual(0f, e.Stress, "perfect shifts cost no stress");
                Assert.AreEqual(coal0 - 4, e.Count, 1, "1 coal per shift (smelting may burn one more)");
                Assert.Greater(e.Heat, 85f);
                float h = e.Heat, want = e.LadderPct(h), wantT = e.LadderTimer(h);
                Assert.AreEqual(want, e.ShipPctNow, "the gauge shows the % this ship would get");
                e.Ship();
                Assert.AreEqual(SmeltStage.Bonus, e.Stage); Assert.AreEqual(want, e.StagePct); Assert.AreEqual(wantT, e.StageLeft, 0.1f);
                Assert.AreEqual(30f, e.Heat, 0.01f, "the load is spent");
                Assert.IsTrue(e.Running, "the engine stays lit after a ship");
                // a shorter ship is refused and keeps its heat
                for (int i = 0; i < 3; i++) Shift(e, 2); // ~75: safe, 150 x 0.9 = 135 s < the running bonus
                float h2 = e.Heat; float left = e.StageLeft;
                e.Ship();
                Assert.AreEqual(SmeltStage.Bonus, e.Stage); Assert.AreEqual(want, e.StagePct, "the running bonus stays");
                Assert.AreEqual(h2, e.Heat, 0.5f, "the heat stays");
                // smelting at the stage %: 60 s at ~95% of 15 ore/min
                int bars0 = e.output.Count, ore0 = e.ForgeIn;
                Run(60f);
                int made = e.output.Count - bars0;
                Assert.AreEqual(ore0 - e.ForgeIn, made, "1 bar per ore");
                Assert.That(made, Is.InRange(12, 15), "~14 bars a minute at 93%");
                // the bonus runs out into BASE, BASE into COLD
                Run(left);
                Assert.AreEqual(SmeltStage.Base, e.Stage); Assert.AreEqual(0.6f, e.StagePct, 0.001f);
                Set("smelt_base_s", 5f);
                Run(e.StageLeft + 0.2f);
                Assert.AreEqual(SmeltStage.Cold, e.Stage); Assert.IsFalse(e.Running); Assert.IsTrue(e.NeedsCrank);
                Assert.IsFalse(e.CanIgnite, "a cold engine needs the crank, not F");
                int oreCold = e.ForgeIn; Run(5f); Assert.AreEqual(oreCold, e.ForgeIn, "cold: smelting stopped, ore kept");
                Assert.IsFalse(e.ApplyShift(2), "no revs while cold");
                // A2: the crank (catch odds 1 for the test), tapping 3 a second; it relights within 60 s
                Set("jump_crank_catch_odds", 1f);
                float t = 0f; int taps = 0;
                while (!e.Running && t < 60f) { if (taps < t * 3f) { Cmds.Crank(); taps++; } Sim.Step(); t += Sim.Dt; }
                Assert.IsTrue(e.Running, $"relit by the crank ({taps} taps, {t:0} s)");
                Assert.AreEqual(SmeltStage.Base, e.Stage); Assert.Greater(taps, 8, "many taps, not one");
            }
            finally { Cleanup(); }
        }

        [Test]
        public void Melt_LosesLoad_CoolsRevs_StageRunsOn()
        {
            try
            {
                var e = Engine();
                e.Ignite();
                float integ = GameState.Integrity;
                int guard = 0;
                // over-revs: 52, 74, 96 below the red (5 stress each), then a miss at 96 (d 0.8: 85) fills the meter
                while (e.SmeltMelts == 0 && guard++ < 12) Shift(e, 3);
                Assert.AreEqual(1, e.SmeltMelts, "it melted");
                Assert.That(guard, Is.InRange(4, 5), "on the 4th-5th over-rev (the heat leak between shifts trims the depth)");
                Assert.AreEqual(0f, e.Stress, "the melt vents the stress");
                Assert.AreEqual(30f, e.Heat, 0.01f, "the load is lost");
                Assert.Less(GameState.Integrity, integ, "the engine cracked");
                Assert.IsTrue(e.Running); Assert.AreEqual(SmeltStage.Base, e.Stage, "the running stage carries on");
                Assert.AreEqual(45f, e.MeltCool, 1f, "45 s (less the rest of the spool it melted on)");
                Assert.IsFalse(e.ApplyShift(1), "no revs while it cools");
                Run(46f);
                Assert.IsTrue(e.ApplyShift(1), "revs again after 45 s");
            }
            finally { Cleanup(); }
        }

        [Test]
        public void Stress_PerfectFree_WallCosts_Bleeds()
        {
            try
            {
                var e = Engine();
                Assert.AreEqual(0f, e.StressFor(2, 95f), "perfect in the red: free");
                Assert.AreEqual(12f, e.StressFor(1, 90f), 0.01f, "clean at d 0.5: 6 -> 18");
                Assert.AreEqual(81.25f, e.StressFor(0, 95f), 0.01f, "a miss at d 0.75");
                Assert.AreEqual(100f, e.StressFor(3, 100f), 0.01f, "a miss at the wall ends it");
                Assert.AreEqual(5f, e.StressFor(3, 60f), 0.01f, "below the red only a miss costs (5)");
                Assert.AreEqual(25f, e.StressFor(2, 105f), 0.01f, "past the wall even perfect: 15 + 2 x 5");
                Assert.AreEqual(5f, e.SmeltStep(2, 90f), 0.01f, "fixed red steps");
                e.Ignite();
                for (int i = 0; i < 6; i++) Shift(e, 2); // 45 60 75 90 95 100: perfect play reaches the wall
                Assert.AreEqual(0f, e.Stress, "perfect play reaches 100% with zero stress");
                Assert.GreaterOrEqual(e.ShipPctNow, 0.99f);
                Shift(e, 2); Assert.AreEqual(0f, e.Stress, 0.01f, "a perfect shift from the wall itself is still free");
                float h = e.Heat; Shift(e, 2);
                Assert.AreEqual(15f + 2f * (h - 100f), e.Stress, 0.01f, "past the wall a perfect shift costs");
                Assert.AreEqual(0, e.SmeltMelts);
                float s = e.Stress;
                Run(30f); Assert.AreEqual(s, e.Stress, 0.01f, "no bleed while in the red");
                e.Ship(); Assert.AreEqual(SmeltStage.Bonus, e.Stage);
                Assert.AreEqual(s, e.Stress, 0.01f, "the stress carries across a ship");
                Run(30f); Assert.AreEqual(s - 10f, e.Stress, 0.1f, "20 a minute bleeds out of the red");
                Assert.AreEqual(0.4f + 0.7f * e.EngineStress, e.Tell, 0.001f, "the tells follow the stress");
            }
            finally { Cleanup(); }
        }
    }
}
