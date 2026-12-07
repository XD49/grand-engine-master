using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // M1 v2 job C1-3 part 2 "two lanes": Factorio's belt rules. Edit mode, no scene.
    public class BeltLaneTests
    {
        static readonly Vector2Int O = new Vector2Int(0, -80);
        const float Dt = 0.05f;

        [SetUp] public void Up() { FreshStatics.Begin(); Grid.Clear(); Building.SleepOn = false; }
        [TearDown] public void Down() { Grid.Clear(); Knobs.Reload(); Building.SleepOn = true; BeltTile.LaneIn = -1; FreshStatics.End(); }

        static Vector2Int P(int x, int y) => O + new Vector2Int(x, y);
        static BeltTile Belt(int x, int y, int dir) => BeltTile.Make(P(x, y), dir);
        static List<BeltTile> Row(int x0, int y, int n, int dir = 1) { var r = new List<BeltTile>(); for (int i = 0; i < n; i++) r.Add(Belt(x0 + i, y, dir)); return r; }
        static Vector2Int Back(BeltTile b) => b.origin - Grid.Dirs[b.dir];
        static void Tick(int n) { for (int i = 0; i < n; i++) Sim.TickBuildings(Dt, false); }
        // an item onto lane `lane` from behind the tile, as a belt piece would hand it on
        static bool Feed(BeltTile b, OreType o, int lane)
        {
            BeltTile.LaneIn = lane;
            bool ok = b.CanTake(o, Back(b)); if (ok) b.Take(o, Back(b));
            BeltTile.LaneIn = -1;
            return ok;
        }
        static int OnLane(BeltTile b, int lane) { int n = 0; foreach (var it in b.items) if (it.lane == lane) n++; return n; }

        [Test]
        public void AFullLane_Carries7_5ASecond_ABelt15_And8ItemsATile()
        {
            Knobs.Reload(); // Factorio's numbers: 1.875 tiles a second, a gap of 0.25
            Assert.AreEqual(7.5f, BeltTile.Speed / BeltTile.Gap, 1e-4f, "one lane: speed / gap");
            var row = Row(0, 0, 10); var head = row[0]; var end = row[9];
            int outN = 0, first = -1, ticks = Mathf.RoundToInt(60f / Dt);
            for (int k = 0; k < ticks; k++)
            {
                Feed(head, OreType.Iron, 0); Feed(head, OreType.Copper, 1);
                Tick(1);
                int n = end.Count; if (n > 0) { end.Drain(); outN += n; if (first < 0) first = k; }
            }
            float rate = outN / (60f - first * Dt);
            Assert.That(rate, Is.EqualTo(15f).Within(15f * 0.01f), $"both lanes: {rate:0.00} a second");

            // a closed belt fills up: 4 items a tile on each lane
            Grid.Clear();
            row = Row(0, 0, 10); head = row[0];
            for (int k = 0; k < 600; k++) { Feed(head, OreType.Iron, 0); Feed(head, OreType.Iron, 1); Tick(1); }
            Assert.AreEqual(8, row[5].Count, "8 items on a full tile");
            Assert.AreEqual(4, OnLane(row[5], 0)); Assert.AreEqual(4, OnLane(row[5], 1));
        }

        [Test]
        public void OnACurve_TheInnerLaneIsShorter()
        {
            Row(0, 0, 3);                                    // east
            var corner = Belt(3, 0, 0);                      // turns north, fed from its left: a left turn, the inner lane is the left one
            Belt(3, 1, 0); Belt(3, 2, 0);
            Belts.Ensure();
            Assert.AreEqual(1, Belts.Lines.Count); Assert.AreEqual(3, corner.curve);
            var l = corner.line;
            Assert.AreEqual(5f + 0.39f, l.lanes[0].Len, 1e-4f, "inner: 5 straight tiles + 0.39");
            Assert.AreEqual(5f + 1.18f, l.lanes[1].Len, 1e-4f, "outer: 5 straight tiles + 1.18");
            var head = l.tiles[0];
            Feed(head, OreType.Iron, 0); Feed(head, OreType.Copper, 1);
            int[] at = { -1, -1 };
            for (int k = 0; k < 200; k++) { Tick(1); for (int s = 0; s < 2; s++) if (at[s] < 0 && l.lanes[s].Count > 0 && l.lanes[s].gap[0] == 0f) at[s] = k; }
            Assert.Greater(at[0], 0); Assert.Greater(at[1], 0);
            Assert.Less(at[0], at[1], "the inner lane's item reaches the end first");
            Assert.AreEqual((1.18f - 0.39f) / (BeltTile.Speed * Dt), at[1] - at[0], 1.01f, "by the lanes' difference");
        }

        [Test]
        public void AnArm_DropsOnTheFarLane_ABeltOrMachine_OnTheNearOne()
        {
            var row = Row(0, 0, 12); // east: its left is north (+y), its right is south
            // an inserter on the north side drops on the far (right) lane; one on the south side on the left lane
            var cn = Chest.Make(P(2, 2)); cn.Take(OreType.Iron, cn.origin); Inserter.Make(P(2, 1), 2);
            var cs = Chest.Make(P(4, -2)); cs.Take(OreType.Copper, cs.origin); Inserter.Make(P(4, -1), 0);
            // PF-6 item 2: a smelter puts nothing onto a belt by itself
            var sm = Smelter.Make(P(6, 1), 2); sm.outType = OreType.IronBar; sm.outN = 1;
            // a belt side-loading from the south fills the right lane, from both its lanes
            var side = Belt(8, -1, 0); Belts.Ensure();
            Feed(side, OreType.Coal, 0); Feed(side, OreType.Coal, 1);
            Tick(40);
            var l = row[0].line;
            Assert.AreEqual(1, Count(l.lanes[1], OreType.Iron), "the north inserter: the far (right) lane");
            Assert.AreEqual(1, Count(l.lanes[0], OreType.Copper), "the south inserter: the far (left) lane");
            Assert.AreEqual(0, Count(l.lanes[0], OreType.IronBar), "the smelter: nothing onto the belt (an arm takes it out)"); Assert.AreEqual(1, sm.outN);
            Assert.AreEqual(2, Count(l.lanes[1], OreType.Coal), "the side belt: both its lanes onto the near (right) lane");
            Assert.AreEqual(0, Count(l.lanes[0], OreType.Iron) + Count(l.lanes[1], OreType.Copper) + Count(l.lanes[1], OreType.IronBar) + Count(l.lanes[0], OreType.Coal));
            // from behind: an item keeps its lane, or takes the right one when it was on none
            var b2 = Belt(0, 5, 1); Belts.Ensure();
            b2.Take(OreType.Stone, Back(b2));
            Assert.AreEqual(1, b2.line.lanes[1].Count, "from behind, from no lane: the right lane");
        }

        static int Count(BeltLane ln, OreType o) { int n = 0; for (int i = 0; i < ln.Count; i++) if (ln.t[i] == o) n++; return n; }

        [Test]
        public void AnInserter_TakesTheNearLaneFirst()
        {
            var row = Row(0, 0, 8); // closed: it fills up
            for (int k = 0; k < 200; k++) { Feed(row[0], OreType.Copper, 0); Feed(row[0], OreType.Iron, 1); Tick(1); }
            var ch = Chest.Make(P(5, 2)); Inserter.Make(P(5, 1), 0); // on the north (left) side, taking from tile 5
            Tick(Mathf.RoundToInt(6f / Dt));
            Assert.Greater(ch.items.Count, 2);
            Assert.AreEqual(OreType.Copper, ch.items[0], "the left lane is nearer: it goes first");
            Assert.Contains(OreType.Iron, ch.items, "PF-4 item 3: then the far lane too (they take turns, Factorio)");
            Assert.AreEqual(OreType.Iron, row[5].TypeAt(row[5].Count - 1, P(5, 1)), "the far lane comes after the near one");
            Assert.AreEqual(OreType.Iron, row[5].TypeAt(0, P(5, -1)), "seen from the south, the right lane is nearer");
        }

        [Test]
        public void AnUndergroundBelt_PassesBothLanes_UpTo4TilesUnder()
        {
            var a = Row(0, 0, 2);
            var entry = UndergroundBelt.Place(P(2, 0), 1);
            Chest.Make(P(4, 0)); Inserter.Make(P(5, 0), 0); // anything may stand on the ground between
            var exit = UndergroundBelt.Place(P(7, 0), 1);     // 4 tiles of ground between
            var b = Row(8, 0, 2);
            Assert.IsFalse(entry.exit); Assert.IsTrue(exit.exit, "the next piece facing the same way becomes the exit");
            Belts.Ensure();
            Assert.AreSame(a[0].line, b[1].line, "one line, under the ground");
            Assert.AreSame(exit, entry.pair);
            Assert.AreEqual(10f, a[0].line.lanes[0].Len, 1e-4f, "6 tiles; the entry's lanes run the 5 tiles on to its exit");
            Assert.IsFalse(entry.CanTake(OreType.Iron, entry.origin + Vector2Int.up), "an entry takes from behind only");
            Assert.IsFalse(exit.CanTake(OreType.Iron, exit.origin - Grid.Dirs[1]), "an exit takes nothing");
            int[] got = new int[2];
            for (int k = 0; k < 400; k++)
            {
                Feed(a[0], OreType.Iron, 0); Feed(a[0], OreType.Copper, 1);
                Tick(1);
                foreach (var it in b[1].items) got[it.lane]++;
                b[1].Drain();
                if (k == 30) { ItemDraw.Collect(1f); Assert.Less(ItemDraw.LastItems, a[0].line.Count, "items under the ground are not drawn"); }
            }
            Assert.Greater(got[0], 50); Assert.Greater(got[1], 50);
            Assert.AreEqual(got[0], got[1], 2, "both lanes pass");

            // 5 tiles of ground: too far, a second entry
            var e2 = UndergroundBelt.Place(P(0, 4), 1);
            var far = UndergroundBelt.Place(P(6, 4), 1);
            Belts.Ensure();
            Assert.IsFalse(far.exit, "5 tiles apart: not its exit");
            Assert.IsNull(e2.pair);
            // the recipe: 10 iron bars + 5 belts make 2
            var r = Craft.For(BKind.Underground);
            Assert.AreEqual(2, r.amount); Assert.AreEqual(10, r.ins.Length); Assert.AreEqual(5, r.Bins.Length);
            foreach (var x in r.ins) Assert.AreEqual(OreType.IronBar, x);
            foreach (var x in r.Bins) Assert.AreEqual(BKind.Belt, x);
        }

        [Test]
        public void ASplitter_SplitsEachLaneEvenly_AndKeepsTheLane()
        {
            var a = Row(0, 0, 3);
            Splitter.Make(P(3, 0), 1);       // feet (3,0) and (3,-1)
            var left = Row(4, 0, 3); var right = Row(4, -1, 3);
            var got = new int[2, 2];         // [output, lane]
            for (int k = 0; k < Mathf.RoundToInt(40f / Dt); k++)
            {
                Feed(a[0], OreType.Copper, 0); Feed(a[0], OreType.Iron, 1);
                Tick(1);
                for (int o = 0; o < 2; o++)
                {
                    var end = (o == 0 ? left : right)[2];
                    foreach (var it in end.items) { got[o, it.lane]++; Assert.AreEqual(it.lane == 0 ? OreType.Copper : OreType.Iron, it.t, "kept its lane"); }
                    end.Drain();
                }
            }
            for (int s = 0; s < 2; s++)
            {
                Assert.Greater(got[0, s] + got[1, s], 250, "lane " + s + " went through (about 7.5 a second)");
                Assert.AreEqual(got[0, s], got[1, s], 2, "lane " + s + " split evenly");
            }
        }

        [Test]
        public void AMovingLine_CostsByItsMovingRuns_NotItsItems()
        {
            var row = Row(0, 0, 20);
            Belts.Ensure(); // C1-3 part 3: the lines are built on demand
            var l = row[0].line; var end = row[19];
            // a free-flowing full line: a few gaps a tick, however many items it carries
            for (int k = 0; k < 400; k++) { Feed(row[0], OreType.Iron, 0); Feed(row[0], OreType.Iron, 1); Tick(1); end.Drain(); }
            Assert.Greater(l.Count, 100, "a busy line");
            int t0 = BeltLine.Touched;
            for (int k = 0; k < 100; k++) { Feed(row[0], OreType.Iron, 0); Feed(row[0], OreType.Iron, 1); l.Tick(Dt); end.Drain(); }
            Assert.LessOrEqual(BeltLine.Touched - t0, 100 * 8, "at most a few gaps a lane a tick");
            // backed up and packed: nothing to move, nothing touched
            for (int k = 0; k < 400; k++) { Feed(row[0], OreType.Iron, 0); Feed(row[0], OreType.Iron, 1); Tick(1); }
            Assert.GreaterOrEqual(l.Count, 160, "full: 8 a tile");
            t0 = BeltLine.Touched;
            for (int k = 0; k < 100; k++) l.Tick(Dt);
            Assert.AreEqual(0, BeltLine.Touched - t0, "a packed, blocked line costs nothing");
        }
    }
}
