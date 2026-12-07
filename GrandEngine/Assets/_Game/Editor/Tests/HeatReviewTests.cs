using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools.Constraints;
using Is = NUnit.Framework.Is;

namespace GrandEngine.Tests
{
    // M1 v2 C1-4 review fixes: a wrecked Shaft in 2,000 is local and fast (no garbage); heat off keeps nothing; sleep on (a user
    // at share 0 wakes when coal arrives, a network with nothing asking sleeps); a rebuilt network keeps its ask; labs and arms
    // run at the share; the stress map puts its knob back; only heat knobs rebuild; a Tap removed, wrecked and with no coal;
    // two networks joined through the ring and cut again; the same inputs give the same numbers.
    public class HeatReviewTests
    {
        const float Dt = 0.05f;
        [SetUp] public void Up() { FreshStatics.Begin(); Grid.Clear(); Knobs.Reload(); Heat.OnForTest = 1; Building.SleepOn = false; }
        [TearDown] public void Down() { Grid.Clear(); Heat.OnForTest = -1; Knobs.Reload(); Building.SleepOn = true; Tech.Active = null; Tech.UnitsStarted = Tech.UnitsDone = 0; FreshStatics.End(); }

        static void Tick(int n = 2) { for (int i = 0; i < n; i++) Sim.TickBuildings(Dt, true); }
        static int R1 => EngineCore.R + 1;
        static Vector2Int South(int x, int out_) => new Vector2Int(x, -(R1 + out_));
        static Lab Chain(int x, int n, out Tap tap, out List<GroundShaft> shafts)
        {
            tap = Tap.Place(Heat.PlaceTile(2, x));
            Assert.IsNotNull(tap, "a Tap place");
            shafts = new List<GroundShaft>();
            for (int i = 0; i < n; i++) shafts.Add(GroundShaft.Make(South(x, 1 + 7 * i)));
            return Lab.Make(South(x + 1, 1 + 7 * (n - 1)), 0);
        }
        static void Coal(Tap t, int n) { for (int i = 0; i < n; i++) t.Take(OreType.Coal, t.origin); }

        // ---- 1: one Shaft wrecked in 2,000 ----
        static double TimeWreck(GroundShaft s)
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();
            s.Wreck(); Sim.TickBuildings(Dt, true);
            sw.Stop();
            return sw.Elapsed.TotalMilliseconds;
        }

        [Test]
        public void WreckingOneShaft_InTwoThousand_IsLocal_Fast_AndMakesNoGarbage()
        {
            Knobs.Set("heat_ring_heat", 0f);
            // a dense field: 40 x 50, 3 apart (about 20 links each), one network
            var o = new Vector2Int(-100, -300);
            var grid = new List<GroundShaft>();
            for (int i = 0; i < 2000; i++) grid.Add(GroundShaft.Make(o + new Vector2Int((i % 50) * 3, (i / 50) * 3)));
            // a long chain: 2,000 in a line, 7 apart: a wreck in the middle cuts it in two
            var c0 = new Vector2Int(-100, 300);
            var chain = new List<GroundShaft>();
            for (int i = 0; i < 2000; i++) chain.Add(GroundShaft.Make(c0 + new Vector2Int(i * 7, 0)));
            Tick();
            Assert.AreEqual(2, Heat.Nets.Count - 1, "two networks (plus the ring's)");
            int full = Heat.FullRebuilds;
            // warm once (the code paths, the pools)
            TimeWreck(grid[1025]); grid[1025].Repair(); TimeWreck(chain[999]); chain[999].Repair(); Tick();

            int fl = Heat.NodesFlooded;
            double dense = TimeWreck(grid[1024]);
            int denseFlooded = Heat.NodesFlooded - fl;
            Assert.AreSame(Heat.NetOf(grid[0]), Heat.NetOf(grid[1999]), "still one network");
            Assert.Less(denseFlooded, 400, "a dense field is not cut: the flood stops once the wrecked Shaft's links meet again");
            grid[1024].Repair(); Tick();

            double cut = TimeWreck(chain[1000]);
            Assert.AreNotSame(Heat.NetOf(chain[0]), Heat.NetOf(chain[1999]), "cut in two");
            chain[1000].Repair(); Tick();
            Assert.AreSame(Heat.NetOf(chain[0]), Heat.NetOf(chain[1999]), "mended: one again");
            Assert.AreEqual(full, Heat.FullRebuilds, "never a full rebuild");
            TestContext.WriteLine($"wreck one Shaft + one step: dense field {dense:0.000} ms ({denseFlooded} nodes walked), long chain cut {cut:0.000} ms");
            Debug.Log($"C1-4 review timing: wreck one Shaft + one step: dense field {dense:0.000} ms ({denseFlooded} nodes walked), long chain cut {cut:0.000} ms");
            Assert.Less(dense, 4.0, "dense field: the step stays under 4 ms");
            Assert.Less(cut, 4.0, "long chain cut: the step stays under 4 ms");

            // no garbage: wreck and mend, in the field and on the chain
            // the heat side makes no garbage (a wreck also marks belts dirty: their rebuild is C1-3's and not part of this check)
            Assert.That(() => { grid[700].Wreck(); Heat.Step(Dt); grid[700].Repair(); Heat.Step(Dt); }, ConstraintExtensions.AllocatingGCMemory(Is.Not), "field: no memory");
            Assert.That(() => { chain[500].Wreck(); Heat.Step(Dt); chain[500].Repair(); Heat.Step(Dt); }, ConstraintExtensions.AllocatingGCMemory(Is.Not), "chain cut and mend: no memory");
        }

        // ---- 2: heat off keeps nothing; switched on, one full rebuild ----
        [Test]
        public void HeatOff_TheHooksDoNoWork_AndSwitchingOnRebuildsOnce()
        {
            Heat.OnForTest = 0;
            int rb = Heat.Rebuilds, full = Heat.FullRebuilds;
            var shafts = new List<GroundShaft>();
            for (int i = 0; i < 50; i++) shafts.Add(GroundShaft.Make(South(20, 30 + 7 * i)));
            var lab = Lab.Make(South(21, 30), 0);
            shafts[3].Wreck(); shafts[3].Repair(); Grid.Remove(shafts[10]);
            Tick();
            Assert.AreEqual(rb, Heat.Rebuilds, "heat off: no network work at all");
            Assert.AreEqual(full, Heat.FullRebuilds);
            Assert.IsNull(lab.heatNet);
            Heat.OnForTest = 1; Tick();
            Assert.AreEqual(full + 1, Heat.FullRebuilds, "switched on: one full rebuild");
            Assert.IsNotNull(Heat.NetOf(lab));
            Assert.AreNotSame(Heat.NetOf(shafts[0]), Heat.NetOf(shafts[20]), "the removed Shaft cut the line");
        }

        // ---- 3: sleep on ----
        [Test]
        public void SleepOn_AUserAtShareZero_WakesWhenCoalArrives()
        {
            Building.SleepOn = true;
            Knobs.Set("heat_ring_heat", 0f);
            var lab = Chain(-8, 3, out var tap, out var sh);
            var at = sh[2].origin;
            var from = Chest.Make(at + new Vector2Int(-2, -1)); var to = Chest.Make(at + new Vector2Int(0, -1));
            var arm = Inserter.Make(at + new Vector2Int(-1, -1), 1);
            for (int i = 0; i < 40; i++) from.Take(OreType.Iron, from.origin);
            Tick(40);
            Assert.AreEqual(0f, Power.At(arm), "the Tap has no coal: share 0");
            Assert.AreEqual(0, to.items.Count, "nothing moves at share 0");
            // it fell asleep there (the sim may already have put it to sleep; make sure)
            arm.asleep = true; lab.asleep = true;
            Coal(tap, 10); Tick();
            Assert.Greater(Power.At(arm), 0f);
            Assert.IsFalse(arm.asleep, "heat back: the arm is awake");
            Assert.IsFalse(lab.asleep, "and the lab");
            Tick(Mathf.RoundToInt(5f / Dt));
            Assert.Greater(to.items.Count, 0, "the arm moves again");
        }

        [Test]
        public void SleepOn_AMachineAsleepBeforeTheNetworkWasBuilt_WakesWhenHeatComes()
        {
            Building.SleepOn = true;
            Knobs.Set("heat_ring_heat", 0f);
            var tap = Tap.Place(Heat.PlaceTile(2, 10)); Coal(tap, 10);
            var end = South(10, 1 + 7 * 3);
            var from = Chest.Make(end + new Vector2Int(-2, 0)); var to = Chest.Make(end); var arm = Inserter.Make(end + new Vector2Int(-1, 0), 1);
            for (int i = 0; i < 40; i++) from.Take(OreType.Iron, from.origin);
            Tick(20);
            Assert.AreEqual(0, to.items.Count, "no network: no heat, nothing moves");
            arm.asleep = true;
            // the network reaches it later (the Shafts placed after it fell asleep)
            for (int i = 0; i < 4; i++) GroundShaft.Make(South(11, 1 + 7 * i));
            Tick();
            Assert.IsFalse(arm.asleep, "placed into a network with heat: awake");
            Tick(Mathf.RoundToInt(5f / Dt));
            Assert.Greater(to.items.Count, 0);
        }

        [Test]
        public void SleepOn_ANetworkWithNothingAsking_Sleeps_AndBurnsNothing()
        {
            Building.SleepOn = true;
            Knobs.Set("heat_ring_heat", 0f);
            var tap = Tap.Place(Heat.PlaceTile(2, -12)); Coal(tap, 5);
            for (int i = 0; i < 3; i++) GroundShaft.Make(South(-12, 1 + 7 * i));
            Tick(Mathf.RoundToInt(20f / Dt));
            Assert.AreEqual(5, tap.coalN, "nothing asks: no coal burnt");
            Assert.AreEqual(0f, tap.Given);
            Assert.IsTrue(tap.asleep, "the Tap sleeps (Heat.Step drives it)");
            var n = Heat.NetOf(tap);
            Assert.AreEqual(0f, n.asked);
            long slept = Sim.Slept; Tick(10);
            Assert.Greater(Sim.Slept, slept, "the sleepers are skipped");
        }

        // ---- 4: a rebuilt network keeps its ask ----
        [Test]
        public void ARebuiltNetwork_KeepsItsAsk_NoStepAtFullShare()
        {
            Knobs.Set("heat_ring_heat", 0f);
            Knobs.Set("heat_need_lab", 45f);
            var lab = Chain(6, 3, out var tap, out var sh);
            Lab.Make(lab.origin + new Vector2Int(0, -2), 0); Lab.Make(lab.origin + new Vector2Int(-3, 1), 0); Lab.Make(lab.origin + new Vector2Int(0, 2), 0);
            Coal(tap, 30); Tick(4);
            Assert.AreEqual(0.5f, Power.At(lab), 1e-4f, "90 made, 180 asked");
            // cut and mend between two steps: the merged network counts its ask at once
            sh[1].Wreck(); Tick(1);
            Assert.AreEqual(0f, Power.At(lab), "cut off from the Tap");
            sh[1].Repair(); Tick(1);
            Assert.AreEqual(0.5f, Power.At(lab), 1e-4f, "mended: half at once, never a step at full");
            // a full rebuild (a heat knob moved) keeps it too
            Knobs.Set("heat_shaft_link_m", 7.4f); Tick(1);
            Assert.AreEqual(0.5f, Power.At(lab), 1e-4f, "after a full rebuild: still half on the first step");
            // a node joins a busy network: the same
            GroundShaft.Make(sh[2].origin + new Vector2Int(0, -6)); Tick(1);
            Assert.AreEqual(0.5f, Power.At(lab), 1e-4f);
        }

        // ---- 5: everything runs at the share ----
        [Test]
        public void LabsAndArms_RunAtTheShare()
        {
            Knobs.Set("heat_ring_heat", 0f);
            Knobs.Set("heat_need_lab", 45f);
            Knobs.Set("heat_need_arm", 0f); // the arm runs at the network's share; its own need would only blur the numbers
            var lab = Chain(12, 3, out var tap, out var sh);
            var extra = new[] { Lab.Make(lab.origin + new Vector2Int(0, -2), 0), Lab.Make(lab.origin + new Vector2Int(-3, 1), 0), Lab.Make(lab.origin + new Vector2Int(0, 2), 0) };
            var at = sh[2].origin;
            var from = Chest.Make(at + new Vector2Int(-2, -1)); var to = Chest.Make(at + new Vector2Int(0, -1)); var arm = Inserter.Make(at + new Vector2Int(-1, -1), 1);
            Knobs.Set("heat_need_arm", 1f); Tick(1); // the arm asks too (1 of 181)
            Coal(tap, 50); Tick(4);
            float share = Power.At(lab);
            Assert.AreEqual(90f / 181f, share, 1e-3f);
            Assert.AreEqual(share, lab.Speed, 1e-4f, "the lab researches at the share");
            // research: one unit running, one second at half share is half a second of research
            Tech.Active = Tech.Nodes[0]; Tech.UnitsStarted = Tech.Units(Tech.Active); Tech.UnitsDone = 0;
            lab.units.Clear(); lab.units.Add(0f);
            Tech.Tick(1f);
            Assert.AreEqual(share, lab.units[0], 1e-3f, "one second at the share");
            Tech.Active = null;
            // an arm at half share moves about half
            for (int i = 0; i < 60; i++) from.Take(OreType.Iron, from.origin);
            int steps = Mathf.RoundToInt(10f / Dt);
            Tick(steps); int half = to.items.Count;
            foreach (var l in extra) Grid.Remove(l);
            Grid.Remove(lab); Tick(2);
            Assert.AreEqual(1f, Power.At(arm), 1e-4f);
            to.items.Clear(); Tick(steps); int whole = to.items.Count;
            TestContext.WriteLine($"arm in 10 s: {half} at share {share:0.00}, {whole} at full");
            Assert.Greater(whole, 0);
            Assert.That(half, Is.InRange(Mathf.FloorToInt(whole * 0.3f), Mathf.CeilToInt(whole * 0.7f)), "half the share: about half the items");
        }

        // ---- 6: the stress map puts its knob back ----
        [Test]
        public void TheStressMap_PutsTheArmNeedBack_WhenItEnds()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true; // the burner drill's view makes its head material in edit mode
            Knobs.Set("heat_need_arm", 2.5f);
            var m = StressMap.Build(1f);
            Assert.AreEqual(0f, Knobs.Get("heat_need_arm", -1f), "while it runs: arms need no heat");
            m.End();
            var go = GameObject.Find("StressMap"); if (go) Object.DestroyImmediate(go);
            Assert.AreEqual(2.5f, Knobs.Get("heat_need_arm", -1f), "after: what it was");
        }

        // ---- 7: only heat knobs rebuild ----
        [Test]
        public void OnlyAHeatKnob_RebuildsTheNetworks()
        {
            Chain(6, 3, out _, out _);
            Tick();
            int full = Heat.FullRebuilds;
            Knobs.Set("stress_size", 3f); Knobs.Set("lab_cap", 5f); Tick(3);
            Assert.AreEqual(full, Heat.FullRebuilds, "other knobs: no rebuild");
            Knobs.Set("heat_need_lab", 7f); Tick();
            Assert.AreEqual(full + 1, Heat.FullRebuilds, "a heat knob: one");
        }

        // ---- 8: the missing cases ----
        [Test]
        public void ATap_Wrecked_Mended_AndRemoved()
        {
            Knobs.Set("heat_ring_heat", 0f);
            var lab = Chain(12, 3, out var tap, out var sh);
            Coal(tap, 10); Tick();
            Assert.AreEqual(1f, Power.At(lab));
            tap.Wreck(); Tick();
            Assert.AreEqual(0f, Power.At(lab), "a wrecked Tap gives nothing");
            Assert.IsNull(tap.heatNet);
            Assert.AreEqual(0, Heat.NetOf(lab).taps.Count);
            tap.Repair(); Tick();
            Assert.AreEqual(1f, Power.At(lab), "mended");
            Assert.AreSame(Heat.NetOf(lab), Heat.NetOf(tap));
            Grid.Remove(tap); Tick();
            Assert.AreEqual(0f, Power.At(lab), "removed: nothing made");
            Assert.AreEqual(0, Heat.NetOf(lab).taps.Count);
            Assert.AreSame(Heat.NetOf(sh[0]), Heat.NetOf(lab), "the Shafts still one network");
        }

        [Test]
        public void ATap_WithNoCoal_GivesNothing()
        {
            Knobs.Set("heat_ring_heat", 0f);
            var lab = Chain(-14, 2, out var tap, out _);
            Tick(10);
            var n = Heat.NetOf(lab);
            Assert.AreEqual(0f, n.made); Assert.AreEqual(0f, n.share);
            Assert.AreEqual(0f, tap.Given); Assert.IsFalse(tap.CanGive);
            Assert.AreEqual(3, tap.RawState, "the Tap shows its no-fuel state");
            Assert.IsFalse(lab.Powered);
        }

        [Test]
        public void TwoNetworks_JoinThroughTheRing_AndCutAgain()
        {
            // A starts in the ring; B is out of it until a Shaft in the ring links it
            var a1 = GroundShaft.Make(South(-10, 4)); GroundShaft.Make(South(-10, 11)); var labA = Lab.Make(South(-9, 11), 0);
            GroundShaft.Make(South(10, 14)); var b2 = GroundShaft.Make(South(10, 21)); var labB = Lab.Make(South(11, 21), 0);
            Tick();
            Assert.AreSame(Heat.RingNet, Heat.NetOf(labA), "A is the ring's");
            Assert.AreNotSame(Heat.RingNet, Heat.NetOf(labB), "B on its own");
            Assert.AreEqual(0f, Power.At(labB));
            int full = Heat.FullRebuilds;
            var link = GroundShaft.Make(South(10, 8)); Tick();
            Assert.IsTrue(Heat.InRing(link));
            Assert.AreSame(Heat.RingNet, Heat.NetOf(labB), "joined through the ring");
            Assert.AreSame(Heat.NetOf(labA), Heat.NetOf(labB));
            Assert.AreEqual(1f, Power.At(labB), "the ring's 30 for 12 asked");
            Grid.Remove(link); Tick();
            Assert.AreNotSame(Heat.RingNet, Heat.NetOf(labB), "cut again");
            Assert.AreSame(Heat.NetOf(b2), Heat.NetOf(labB));
            Assert.AreEqual(0f, Power.At(labB));
            Assert.AreSame(Heat.RingNet, Heat.NetOf(a1), "A stays the ring's");
            Assert.AreEqual(1f, Power.At(labA));
            Assert.AreEqual(full, Heat.FullRebuilds, "local");
        }

        static List<float> Run()
        {
            Grid.Clear(); Heat.Reset();
            Knobs.Set("heat_ring_heat", 0f); Knobs.Set("heat_need_lab", 40f);
            var lab = Chain(6, 3, out var tap, out var sh);
            Lab.Make(lab.origin + new Vector2Int(0, -2), 0); Lab.Make(lab.origin + new Vector2Int(0, 2), 0);
            Coal(tap, 4);
            var got = new List<float>();
            for (int i = 0; i < 600; i++)
            {
                if (i == 100) sh[1].Wreck();
                if (i == 150) sh[1].Repair();
                if (i == 300) GroundShaft.Make(sh[2].origin + new Vector2Int(5, 0));
                Sim.TickBuildings(Dt, true);
                var n = Heat.NetOf(lab); got.Add(n.made); got.Add(n.asked); got.Add(n.share); got.Add(tap.coalN);
            }
            return got;
        }
        [Test]
        public void TheSameInputs_GiveTheSameNumbers()
        {
            var a = Run(); var b = Run();
            Assert.AreEqual(a.Count, b.Count);
            for (int i = 0; i < a.Count; i++) Assert.AreEqual(a[i], b[i], $"value {i} (step {i / 4})");
            Assert.Contains(0f, a, "the coal runs out in the run (a share-0 stretch is in it)");
        }
    }
}
