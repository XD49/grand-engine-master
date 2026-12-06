using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // Rebuild step 1, days 4-6: belt lines (Belts.cs). Edit mode, no scene.
    public class BeltTests
    {
        readonly List<GameObject> objs = new List<GameObject>();
        static readonly Vector2Int O = new Vector2Int(0, -80);

        [SetUp] public void Up() { Grid.Clear(); objs.Clear(); FreshStatics.Begin(); }
        [TearDown] public void Down() { foreach (var g in objs) if (g) Object.DestroyImmediate(g); Grid.Clear(); FreshStatics.End(); }

        BeltTile Belt(int x, int y, int dir) { var b = BeltTile.Make(O + new Vector2Int(x, y), dir); return b; }
        static void TickAll(float dt) { var l = new List<Building>(Grid.all); foreach (var b in l) if (!b.wrecked) b.Tick(dt); }
        static int OnBelts() { Belts.Ensure(); int n = 0; foreach (var l in Belts.Lines) n += l.Count; return n; }
        static Vector2Int Back(BeltTile b) => b.origin - Grid.Dirs[b.dir];

        [Test]
        public void StraightRun_IsOneLine_AndCuttingAndRejoiningKeepsEveryItemWhereItWas()
        {
            var row = new List<BeltTile>();
            for (int x = 0; x < 6; x++) row.Add(Belt(x, 0, 1));
            Belts.Ensure();
            Assert.AreEqual(1, Belts.Lines.Count, "six belts in a row are one line");
            Assert.AreSame(row[5], Belts.Lines[0].End);
            // put an item on every tile (side-loads at mid tile)
            foreach (var b in row) { var side = b.origin + Vector2Int.up; Assert.IsTrue(b.CanTake(OreType.Iron, side)); b.Take(OreType.Iron, side); }
            Assert.AreEqual(6, OnBelts());
            var before = new List<float>(); foreach (var b in row) before.Add(b.items[0].pos);

            // cut: pick up tile 2 (its item comes back), the line splits in two, the others don't move
            var cut = row[2];
            Assert.AreEqual(1, cut.Drain().Count);
            Grid.Unregister(cut);
            Belts.Ensure();
            Assert.AreEqual(2, Belts.Lines.Count, "cut in two");
            Assert.AreEqual(5, OnBelts());
            for (int i = 0; i < 6; i++) if (i != 2) Assert.AreEqual(before[i], row[i].items[0].pos, 1e-4f, "tile " + i + " kept its item in place");
            // rejoin
            Grid.Register(cut);
            Belts.Ensure();
            Assert.AreEqual(1, Belts.Lines.Count, "joined again");
            Assert.AreEqual(5, OnBelts());
            for (int i = 0; i < 6; i++) if (i != 2) Assert.AreEqual(before[i], row[i].items[0].pos, 1e-4f);
        }

        [Test]
        public void Corner_JoinsTheLine_SideLoadDoesNot()
        {
            for (int x = 0; x < 3; x++) Belt(x, 0, 1);  // east
            var corner = Belt(3, 0, 0);                  // turns north: fed only from its left side
            Belt(3, 1, 0); Belt(3, 2, 0);
            Belts.Ensure();
            Assert.AreEqual(1, Belts.Lines.Count, "a corner joins the line");
            Assert.AreEqual(3, corner.curve, "fed from the left");
            // a belt pointing into the side of a straight tile side-loads: its own line
            var feeder = Belt(4, 1, 3);                  // west, into (3,1) from the right
            Belts.Ensure();
            Assert.AreEqual(2, Belts.Lines.Count);
            Assert.AreNotSame(feeder.line, corner.line);
            feeder.Take(OreType.Copper, Back(feeder));
            for (int i = 0; i < 40; i++) TickAll(0.05f);
            Assert.AreEqual(1, OnBelts(), "it crossed over");
            Assert.AreEqual(1, corner.line.lanes[1].Count, "onto the main line, on the lane on its side (C1-3: the right)");
            Assert.AreEqual(OreType.Copper, corner.line.lanes[1].t[0]);
        }

        [Test]
        public void AFullBelt_Carries_SpeedOverGap_AtAnyTickRate()
        {
            foreach (float hz in new[] { 20f, 60f, 9f }) // the feeder puts one item a tick: the slowest rate must still be over 7.5 a second (was 7 Hz)
            {
                Grid.Clear(); foreach (var g in objs) if (g) Object.DestroyImmediate(g); objs.Clear();
                var row = new List<BeltTile>();
                for (int x = 0; x < 10; x++) row.Add(Belt(x, 0, 1));
                var head = row[0]; var from = Back(head); var end = row[9];
                float dt = 1f / hz; int outN = 0, ticks = Mathf.RoundToInt(120f * hz), firstOut = -1;
                for (int k = 0; k < ticks; k++)
                {
                    if (head.CanTake(OreType.Iron, from)) head.Take(OreType.Iron, from);
                    TickAll(dt);
                    int n = end.Count; // emptied every tick: the front never backs up
                    if (n > 0) { end.Drain(); outN += n; if (firstOut < 0) firstOut = k; }
                }
                float rate = outN / (120f - firstOut * dt), want = BeltTile.Speed / BeltTile.Gap; // fed from behind: one lane (C1-3: 7.5 a second)
                Assert.That(rate, Is.EqualTo(want).Within(want * 0.01f), $"{hz} Hz: {rate:0.000}/s, designed {want:0.000}/s");
            }
        }

        [Test]
        public void ALoop_IsOneLine_AndKeepsItsItems()
        {
            var a = Belt(0, 0, 1); var b = Belt(1, 0, 0); var c = Belt(1, 1, 3); var d = Belt(0, 1, 2); // a square ring
            Belts.Ensure();
            Assert.AreEqual(1, Belts.Lines.Count, "the ring is one line");
            Assert.AreEqual(4, Belts.Lines[0].Length);
            a.Take(OreType.Iron, a.origin + Vector2Int.down);
            c.Take(OreType.Coal, c.origin + Vector2Int.up);
            for (int i = 0; i < 400; i++) TickAll(0.05f);
            Assert.AreEqual(2, OnBelts(), "nothing lost going round");
        }

        [Test]
        public void Inserter_PicksMidLine_AndWreckingATileCutsTheLine()
        {
            var row = new List<BeltTile>();
            for (int x = 0; x < 5; x++) row.Add(Belt(x, 0, 1));
            var ins = Inserter.Make(O + new Vector2Int(2, 1), 0); // takes from tile 2, faces north
            var ch = Chest.Make(O + new Vector2Int(2, 2));
            Belts.Ensure();
            Assert.AreEqual(1, Belts.Lines.Count, "an inserter beside a belt doesn't cut it");
            // fill the line (its end is closed), so items sit on tile 2 for the inserter
            var from = row[0].origin + Vector2Int.left;
            for (int i = 0; i < 20 * 6; i++) { if (row[0].CanTake(OreType.Iron, from)) row[0].Take(OreType.Iron, from); TickAll(0.05f); }
            Assert.Greater(ch.items.Count, 0, "the inserter took items off the middle of the line");
            int total = OnBelts() + ch.items.Count + (ins.Hand == null ? 0 : 1); // the item in the inserter's hand counts too
            for (int i = 0; i < 20 * 2; i++) TickAll(0.05f);
            Assert.AreEqual(total, OnBelts() + ch.items.Count + (ins.Hand == null ? 0 : 1), "nothing made or lost");

            row[3].Wreck();
            Belts.Ensure();
            Assert.AreEqual(2, Belts.Lines.Count, "a wrecked tile cuts the line");
            row[3].Repair();
            Belts.Ensure();
            Assert.AreEqual(1, Belts.Lines.Count, "mended, it joins again");
        }

        // day 7: items are drawn from the lines, between ticks, one list per ore, with no GameObject per item
        [Test]
        public void Items_AreDrawnBetweenTicks_OneListPerOre()
        {
            var row = new List<BeltTile>();
            for (int x = 0; x < 8; x++) row.Add(Belt(x, 0, 1)); // nothing in front: the line fills up and backs up
            var from = Back(row[0]);
            int fed = 0;
            for (int i = 0; i < 160; i++)
            {
                var o = fed % 2 == 0 ? OreType.Iron : OreType.Copper;
                if (row[0].CanTake(o, from)) { row[0].Take(o, from); fed++; }
                var l = row[0].line.lanes[1]; int n = l.Count; // C1-3: fed from behind, on the right lane
                var before = new List<float>(); for (int k = 0; k < n; k++) before.Add(l.PosOf(k));
                TickAll(0.05f);
                Assert.AreEqual(n, l.Count, "nothing left the closed line");
                for (int k = 0; k < n; k++)
                {
                    float p = l.PosOf(k);
                    Assert.AreEqual(before[k], l.DrawPos(k, p, 0f), 1e-4f, "alpha 0 draws it where it was");
                    Assert.AreEqual(p, l.DrawPos(k, p, 1f), 1e-4f, "alpha 1 draws it where it is");
                }
            }
            Assert.Greater(fed, 10);
            ItemDraw.Collect(0.5f);
            Assert.AreEqual(OnBelts(), ItemDraw.Count(OreType.Iron) + ItemDraw.Count(OreType.Copper));
            Assert.AreEqual(OnBelts(), ItemDraw.LastItems);
            Assert.IsNull(GameObject.Find("Item"), "no GameObject per item");

            // a rebuild (any build nearby) keeps the last move, so nothing jumps
            var line = row[0].line.lanes[1]; var mid = new List<float>();
            for (int k = 0; k < line.Count; k++) mid.Add(line.DrawPos(k, line.PosOf(k), 0.5f));
            Belts.Dirty(); Belts.Ensure();
            line = row[0].line.lanes[1];
            for (int k = 0; k < line.Count; k++) Assert.AreEqual(mid[k], line.DrawPos(k, line.PosOf(k), 0.5f), 1e-4f);
        }
    }
}
