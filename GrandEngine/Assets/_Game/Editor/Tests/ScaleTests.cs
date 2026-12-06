using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // M1 v2 job C1-3 part 1 "the stress map and the cheap wins": no list shift when an item leaves a line, knobs in the ticks
    // cached, the stress map (size knob, coal fed) and no memory handed out per step in the belt, arm, drill and smelter ticks.
    public class ScaleTests
    {
        [SetUp] public void Up()
        {
            FreshStatics.Begin(); Grid.Clear();
            OrePatches.OnForTest = 1; EngineCore.SmelterOnForTest = 0; // the M1 v2 game
        }
        [TearDown] public void Down()
        {
            var sm = GameObject.Find("StressMap"); if (sm) Object.DestroyImmediate(sm);
            Grid.Clear(); Knobs.Reload();
            OrePatches.OnForTest = 0; EngineCore.SmelterOnForTest = 1;
            FreshStatics.End();
        }

        [Test]
        public void HeadList_TheLeaderLeaving_ShiftsNothing_AndAFlowNeedsNoNewMemory()
        {
            var l = new HeadList<int>();
            for (int i = 0; i < 100; i++) l.Add(i);
            int cap = l.Capacity;
            for (int k = 0; k < 10000; k++) { Assert.AreEqual(k, l[0], "the leader is the oldest"); l.RemoveAt(0); l.Add(100 + k); }
            Assert.AreEqual(100, l.Count);
            Assert.LessOrEqual(l.Capacity, cap * 2, "a steady flow slides back, it doesn't keep growing");
            for (int i = 0; i < 100; i++) Assert.AreEqual(10000 + i, l[i], "order kept");
            l.Insert(0, -1); Assert.AreEqual(-1, l[0]); Assert.AreEqual(10000, l[1]);
            l.Insert(5, -5); Assert.AreEqual(-5, l[5]); Assert.AreEqual(10003, l[4]); Assert.AreEqual(10004, l[6]);
            l.RemoveAt(5); Assert.AreEqual(10004, l[5]);
            Assert.That(() => { for (int k = 0; k < 1000; k++) { l.RemoveAt(0); l.Add(k); } }, UnityEngine.TestTools.Constraints.ConstraintExtensions.AllocatingGCMemory(Is.Not)); // the extension called by name: importing its namespace would make Is ambiguous
        }

        [Test]
        public void LineEnd_HandsItemsOn_InOrder_WithTheHeadList()
        {
            var o = new Vector2Int(0, -80);
            BeltTile last = null;
            for (int x = 0; x < 10; x++) last = BeltTile.Make(o + new Vector2Int(x, 0), 1);
            Belts.Ensure();
            var head = Belts.Lines[0].tiles[0]; var from = head.origin - Grid.Dirs[head.dir];
            int put = 0, taken = 0; OreType[] kinds = { OreType.Iron, OreType.Copper, OreType.Coal };
            for (int s = 0; s < 400; s++)
            {
                if (head.CanTake(kinds[put % 3], from)) { head.Take(kinds[put % 3], from); put++; }
                Sim.TickBuildings(Sim.Dt, false);
                while (last.Count > 0) { var got = last.TakeFront(); Assert.AreEqual(kinds[taken % 3], got, "first in, first out"); taken++; }
            }
            Assert.Greater(taken, 50, "a flow went through");
        }

        [Test]
        public void KnobF_ReadsOnce_ThenAgainAfterASetOrAReload()
        {
            var k = new KnobF("c13_test_knob", 7f);
            Assert.AreEqual(7f, k.V);
            Knobs.Set("c13_test_knob", 3f);
            Assert.AreEqual(3f, k.V, "a Set is seen");
            Knobs.Reload();
            Assert.AreEqual(7f, k.V, "a Reload is seen");
            var s = new Smelter { origin = new Vector2Int(0, -70), kind = BKind.Smelter }; Grid.Register(s);
            var back = s.origin + Vector2Int.down;
            s.Take(OreType.Coal, back); s.Take(OreType.Iron, back);
            Knobs.Set("smelter_time_s", 1f);
            for (int i = 0; i < Mathf.RoundToInt(1.05f / Sim.Dt); i++) s.Tick(Sim.Dt);
            Assert.AreEqual(1, s.outN, "the smelter's cached knob follows a Set");
        }

        [Test]
        public void StressMap_SizeIsAKnob_AndItsSmeltersAndDrillsGetCoal()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true; // the burner drill's view makes its head material in edit mode
            Knobs.Set("stress_size", 2f);
            Assert.AreEqual(2f, StressMap.Size());
            var m = StressMap.Build(StressMap.Size());
            Assert.AreEqual(2, m.blocks.Count);
            Assert.AreEqual(2000, m.belts.Count, "1,000 belts a block");
            Assert.AreEqual(400, m.machines, "200 machines a block");
            Assert.AreEqual(50, m.smelters.Count); Assert.AreEqual(50, m.drills.Count);
            foreach (var s in m.smelters) Assert.Greater(s.fuelN, 0, "coal in every smelter");
            foreach (var d in m.drills) Assert.Greater(d.fuelN, 0, "coal in every drill");
            for (int i = 0; i < Mathf.RoundToInt(20f / Sim.Dt); i++) { m.FeedDrain(); Sim.TickBuildings(Sim.Dt, true); }
            int bars = 0; foreach (var s in m.smelters) bars += s.outN; foreach (var c in Chest.All) foreach (var x in c.items) if (x == OreType.IronBar) bars++;
            Assert.Greater(bars, 0, "the smelters make iron bars");
            int mined = 0; foreach (var d in m.drills) mined += d.outN; Assert.Greater(Telemetry.DrillMined + mined, 0, "the drills mine");
        }

        [Test]
        public void NoMemoryPerStep_BeltsArmsDrillsSmelters_OnTheStressMap()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
            var m = StressMap.Build(1f);
            foreach (var c in Chest.All) c.items.Capacity = Chest.Cap; // a chest's list grows a few times in its life; not a tick's cost
            for (int i = 0; i < 600; i++) { m.FeedDrain(); Sim.TickBuildings(Sim.Dt, true); } // warm: lines reach their steady size
            int ran = Sim.TickedLastStep;
            long a0 = System.GC.GetAllocatedBytesForCurrentThread();
            Assert.That(() => { for (int i = 0; i < 100; i++) { m.FeedDrain(); Sim.TickBuildings(Sim.Dt, true); } }, UnityEngine.TestTools.Constraints.ConstraintExtensions.AllocatingGCMemory(Is.Not)); // the extension called by name: importing its namespace would make Is ambiguous
            Debug.Log($"C1-3 no-memory test: {ran} buildings ticked a step, {System.GC.GetAllocatedBytesForCurrentThread() - a0} bytes over 100 steps");
            Assert.Greater(ran, 50, "the map is working, not asleep");
        }
    }
}
