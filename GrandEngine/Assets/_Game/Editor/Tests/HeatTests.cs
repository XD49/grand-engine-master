using System.Collections.Generic;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace GrandEngine.Tests
{
    // M1 v2 job C1-4, heat as an amount: the share with enough heat, half and none; two networks apart; a Shaft joining and
    // cutting; a Tap with no coal and its coal burnt in step with the load; a Tap off a Tap place refused loudly; the free ring
    // running one Lab; knob 0 keeping the old rules; 2,000 Shafts costing nothing while nothing changes; the burner arm.
    // Edit mode, no scene: the sim's plain data only.
    public class HeatTests
    {
        const float Dt = 0.05f;
        [SetUp] public void Up() { FreshStatics.Begin(); Grid.Clear(); Knobs.Reload(); Heat.OnForTest = 1; Building.SleepOn = false; }
        [TearDown] public void Down() { Grid.Clear(); Heat.OnForTest = -1; Knobs.Reload(); Building.SleepOn = true; FreshStatics.End(); }

        static void Tick(int n = 2) { for (int i = 0; i < n; i++) Sim.TickBuildings(Dt, true); }
        static int R1 => EngineCore.R + 1; // the Tap places' row is z = -R1 (south, the first side)
        static Vector2Int South(int x, int out_) => new Vector2Int(x, -(R1 + out_)); // out_ tiles out from the Tap row

        // a Tap on place offset x, then a chain of Shafts 7 tiles apart running south, `n` of them; the Lab beside the last one
        static Lab Chain(int x, int n, out Tap tap, out List<GroundShaft> shafts)
        {
            tap = Tap.Place(Heat.PlaceTile(2, x));
            Assert.IsNotNull(tap, "a Tap place");
            shafts = new List<GroundShaft>();
            for (int i = 0; i < n; i++) shafts.Add(GroundShaft.Make(South(x, 1 + 7 * i)));
            return Lab.Make(South(x + 1, 1 + 7 * (n - 1)), 0);
        }
        static void Coal(Tap t, int n) { for (int i = 0; i < n; i++) Assert.IsTrue(t.AcceptsFuel(OreType.Coal, false)); for (int i = 0; i < n; i++) t.Take(OreType.Coal, t.origin); }

        [Test]
        public void TheShare_IsMadeOverAsked_WithEnoughHeat_Half_AndNone()
        {
            Knobs.Set("heat_ring_heat", 0f); // the Taps alone (no free ring)
            Knobs.Set("heat_need_lab", 45f);
            var lab = Chain(6, 5, out var tap, out _); // 28 tiles out: far past where the ring would reach
            Tick();
            Assert.AreEqual(0f, Power.At(lab), "a Tap with no coal gives nothing: share 0, nothing runs");
            Assert.IsNotNull(Heat.NetOf(lab), "but it is on the network (no 'no heat' mark)");
            Assert.AreNotEqual(2, lab.RawState);
            Coal(tap, 10); Tick();
            var n = Heat.NetOf(lab);
            Assert.AreEqual(90f, n.made, 1e-3f); Assert.AreEqual(45f, n.asked, 1e-3f);
            Assert.AreEqual(1f, Power.At(lab), 1e-4f, "90 made, 45 asked: full speed");
            var lab2 = Lab.Make(lab.origin + new Vector2Int(0, -2), 0); var lab3 = Lab.Make(lab.origin + new Vector2Int(-3, 1), 0); var lab4 = Lab.Make(lab.origin + new Vector2Int(0, 2), 0);
            Tick();
            Assert.AreEqual(180f, n.asked, 1e-3f);
            Assert.AreEqual(0.5f, Power.At(lab), 1e-4f, "90 made, 180 asked: every user at half");
            Assert.AreEqual(0.5f, Power.At(lab4), 1e-4f, "the same share for every user");
            Assert.AreEqual(0.5f, lab.Speed, 1e-4f, "C1-5 review: a Lab researches at its heat share");
            Grid.Remove(lab2); Grid.Remove(lab3); Grid.Remove(lab4); Tick();
            Assert.AreEqual(1f, lab.Speed, 1e-4f, "alone again: full speed");
        }

        [Test]
        public void ATap_BurnsCoal_InStepWithTheHeatTaken_AndSleepsWhenNothingAsks()
        {
            Knobs.Set("heat_ring_heat", 0f);
            Knobs.Set("heat_need_lab", 90f);
            var lab = Chain(-6, 2, out var tap, out _);
            Coal(tap, 20);
            int steps = Mathf.RoundToInt(Tap.CoalS * 5 / Dt); // five coals' worth at full load
            Tick(steps);
            Assert.AreEqual(90f, tap.Given, 1e-3f);
            Assert.That(20 - tap.coalN, Is.InRange(5, 6), "full load: one coal every heat_tap_coal_s");
            Knobs.Set("heat_need_lab", 45f); Tick();
            int c0 = tap.coalN; Tick(steps);
            Assert.That(c0 - tap.coalN, Is.InRange(2, 3), "half load: half the coal");
            Grid.Remove(lab); Tick();
            c0 = tap.coalN; Tick(steps);
            Assert.AreEqual(0f, tap.Given); Assert.AreEqual(c0, tap.coalN, "nothing asks: it burns nothing");
        }

        [Test]
        public void TwoNetworks_DoNotMix()
        {
            Knobs.Set("heat_ring_heat", 0f);
            var a = Chain(-10, 4, out var ta, out _);
            var b = Chain(10, 4, out var tb, out _);
            Coal(ta, 5); Tick();
            Assert.AreNotSame(Heat.NetOf(a), Heat.NetOf(b));
            Assert.AreEqual(1f, Power.At(a), "a has coal");
            Assert.AreEqual(0f, Power.At(b), "b's Tap has none: a's heat does not reach it");
        }

        [Test]
        public void AShaft_JoinsTwoNetworks_AndCuttingIt_SplitsThemAgain()
        {
            Knobs.Set("heat_ring_heat", 0f);
            var a = Chain(-6, 3, out var ta, out var sa);
            var b = Chain(6, 3, out var tb, out var sb);
            Coal(ta, 5); Tick();
            Assert.AreEqual(0f, Power.At(b));
            int full = Heat.FullRebuilds;
            // the two last Shafts are 12 tiles apart: one between links them
            var mid = GroundShaft.Make(South(0, 15));
            Tick();
            Assert.AreSame(Heat.NetOf(a), Heat.NetOf(b), "joined");
            Assert.AreEqual(1f, Power.At(b), "a's coal now runs b's Lab too (90 made, 12 asked)");
            Assert.AreEqual(full, Heat.FullRebuilds, "a local rebuild, not the whole map");
            Grid.Remove(mid); Tick();
            Assert.AreNotSame(Heat.NetOf(a), Heat.NetOf(b), "cut");
            Assert.AreEqual(0f, Power.At(b));
            Assert.AreEqual(1f, Power.At(a));
            // a cut in the middle of a's chain: the far part (and its Lab) is on its own, with no maker
            Grid.Remove(sa[1]); Tick();
            Assert.AreEqual(0f, Power.At(a));
            Assert.IsNotNull(Heat.NetOf(sa[2]));
            Assert.AreNotSame(Heat.NetOf(sa[0]), Heat.NetOf(sa[2]));
            // a wrecked Shaft cuts too; mended, it links again
            var s1 = GroundShaft.Make(sa[1].origin); Tick();
            Assert.AreEqual(1f, Power.At(a));
            s1.Wreck(); Tick(); Assert.AreEqual(0f, Power.At(a), "wrecked: no link");
            s1.Repair(); Tick(); Assert.AreEqual(1f, Power.At(a), "mended");
        }

        [Test]
        public void ATap_OffATapPlace_IsRefused_Loudly()
        {
            var off = new Vector2Int(3, -(R1 + 6));
            Assert.IsFalse(Heat.IsTapPlace(off));
            LogAssert.Expect(LogType.Error, new Regex("Tap refused"));
            Assert.IsNull(Tap.Place(off));
            Assert.IsNull(Grid.At(off));
            int was = GameState.Stock[(int)BKind.Tap];
            GameState.Stock[(int)BKind.Tap] = 1;
            try
            {
                Assert.AreEqual(Heat.OffPlace, Builder.Check(BKind.Tap, off, null, Grid.ToWorld(off), 0, null), "the build view says why");
                var on = Heat.PlaceTile(2, 8);
                Assert.IsTrue(Heat.IsTapPlace(on));
                Assert.IsNull(Builder.Check(BKind.Tap, on, null, Grid.ToWorld(on), 0, null), "a Tap place takes it");
                Assert.IsFalse(Heat.IsTapPlace(Heat.PlaceTile(0, 8)), "the other sides are locked");
            }
            finally { GameState.Stock[(int)BKind.Tap] = was; }
            int places = 0; foreach (var _ in Heat.TapPlaces()) places++;
            Assert.AreEqual(10, places, "10 marked sites on the first side");
        }

        [Test]
        public void TheFreeRing_RunsOneLab_AndNotPastIt()
        {
            var near = Lab.Make(South(2, 4), 0); // 5 m from the body
            var far = Lab.Make(South(2, 20), 0);
            Tick();
            Assert.AreSame(Heat.RingNet, Heat.NetOf(near));
            Assert.AreEqual(1f, Power.At(near), "30 free heat, 6 asked");
            Assert.IsTrue(near.Powered);
            Assert.IsNull(Heat.NetOf(far));
            Assert.AreEqual(0f, Power.At(far), "past the ring with no Shaft: it does not run");
            Assert.AreEqual(2, far.RawState, "the no-heat mark");
            Assert.IsTrue(Heat.NoHeat(far));
            // a Shaft in the ring carries the ring's heat out to it (5 Labs' worth, shared)
            for (int i = 0; i < 3; i++) GroundShaft.Make(South(3, 6 + 7 * i));
            Tick();
            Assert.AreSame(Heat.RingNet, Heat.NetOf(far));
            Assert.AreEqual(1f, Power.At(far));
        }

        [Test]
        public void KnobZero_KeepsTheOldRules()
        {
            var lab = Lab.Make(South(2, 40), 0);
            Heat.OnForTest = -1;
            try
            {
                Knobs.Set("heat_amount_on", 1f); Tick();
                Assert.IsTrue(Heat.On);
                Assert.AreEqual(0f, Power.At(lab), "heat on: no network, no run");
                Knobs.Set("heat_amount_on", 0f); Tick();
                Assert.IsFalse(Heat.On);
                Assert.AreEqual(1f, Power.At(lab), "knob 0: the old M1 rule (everything runs)");
                Assert.AreNotEqual(2, lab.RawState);
            }
            finally { Knobs.Set("heat_amount_on", 1f); }
        }

        [Test]
        public void TwoThousandShafts_CostNothing_WhileNothingChanges()
        {
            Knobs.Set("heat_ring_heat", 0f);
            var o = new Vector2Int(-100, -300);
            for (int i = 0; i < 2000; i++) GroundShaft.Make(o + new Vector2Int((i % 50) * 3, (i / 50) * 3)); // 40 x 50 grid, 3 apart: one network
            Tick();
            Assert.AreEqual(1, Heat.Nets.Count - 1, "one network (plus the ring's)");
            int rb = Heat.Rebuilds, full = Heat.FullRebuilds, fl = Heat.NodesFlooded;
            Assert.That(() => Tick(50), UnityEngine.TestTools.Constraints.ConstraintExtensions.AllocatingGCMemory(Is.Not), "no memory per step");
            Assert.AreEqual(rb, Heat.Rebuilds); Assert.AreEqual(full, Heat.FullRebuilds); Assert.AreEqual(fl, Heat.NodesFlooded, "nothing flooded while nothing changed");
            // a Shaft placed far away floods itself only, not the 2,000
            GroundShaft.Make(new Vector2Int(300, 300)); Tick();
            Assert.AreEqual(fl + 1, Heat.NodesFlooded);
            Assert.AreEqual(full, Heat.FullRebuilds);
        }

        [Test]
        public void TheBurnerArm_NeedsNoHeat_JustCoal()
        {
            Knobs.Set("burner_arm_start_burn_s", 0f); // PF-3: no start burn here (PlayFix3Tests checks it)
            Knobs.Set("burner_arm_needs_fuel", 1f); Knobs.Set("burner_arm_cycle_s", 1.25f); // PF-3 director: the coal-burning arm (0 = the start, no fuel)
            var o = new Vector2Int(0, -200); // far from the ring: no heat anywhere
            var from = Chest.Make(o); var to = Chest.Make(o + new Vector2Int(2, 0));
            var arm = BurnerArm.Make(o + Vector2Int.right, 1);
            var ins = Inserter.Make(o + new Vector2Int(0, 2), 1); var c2 = Chest.Make(o + new Vector2Int(-1, 2)); var c3 = Chest.Make(o + new Vector2Int(1, 2));
            for (int i = 0; i < 40; i++) { from.Take(OreType.Iron, from.origin); c2.Take(OreType.Iron, c2.origin); }
            Tick(100);
            Assert.AreEqual(0, to.items.Count, "no coal: the burner arm does not move");
            Assert.AreEqual(0, c3.items.Count, "an arm with no heat does not move");
            Assert.AreEqual(2, ins.RawState, "the arm shows the no-heat mark");
            Assert.AreEqual(0f, Heat.NeedOf(arm));
            Assert.IsTrue(arm.AcceptsFuel(OreType.Coal, false)); arm.Take(OreType.Coal, arm.origin);
            int steps = Mathf.RoundToInt(10f / Dt); Tick(steps);
            Assert.That(to.items.Count, Is.InRange(7, 9), "about 0.8 items a second for 10 s");
            Assert.AreEqual(0, c3.items.Count);
        }
    }
}
