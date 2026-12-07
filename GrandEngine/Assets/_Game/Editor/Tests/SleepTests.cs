using System.Collections.Generic;
using System.Text;
using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // Rebuild step 1, day 8: sleep and wake. A sleeping building would have done nothing, so a factory must run exactly the
    // same with sleep on or off, tick for tick. Edit mode, no scene.
    public class SleepTests
    {
        readonly List<GameObject> objs = new List<GameObject>();
        static readonly Vector2Int O = new Vector2Int(0, -120);

        [SetUp] public void Up() => FreshStatics.Begin();
        [TearDown] public void Down() { Clean(); Building.SleepOn = true; FreshStatics.End(); }
        void Clean() { foreach (var g in objs) if (g) Object.DestroyImmediate(g); objs.Clear(); Grid.Clear(); }
        T Keep<T>(T b) where T : Building => b; // plain-data base: Grid.Clear removes the views
        static Vector2Int P(int x, int y) => O + new Vector2Int(x, y);

        // chest -> inserter -> belt -> inserter -> smelter -> belt -> splitter; the left side goes to a chest (limit 5 at
        // first, raised later), the right side backs up until an inserter and a chest are built at its end
        List<string> Run(bool sleep, out long ticked, out int stored)
        {
            Clean();
            Building.SleepOn = sleep;
            var a = Keep(Chest.Make(P(0, 0)));
            for (int i = 0; i < 4; i++) a.Take(OreType.Coal, a.origin); // PF-6: 4 coal at 22 s a coal (was 2 at 44.4); M1 v2: the smelter burns coal (2 = 88 s of work), first out of the chest
            for (int i = 0; i < 24; i++) a.Take(i % 3 == 2 ? OreType.Copper : OreType.Iron, a.origin);
            Keep(Inserter.Make(P(1, 0), 1));
            for (int x = 2; x <= 6; x++) Keep(BeltTile.Make(P(x, 0), 1));
            Keep(Inserter.Make(P(7, 0), 1));
            Keep(Smelter.Make(P(8, -1), 1));                         // PF-4: 2 x 2 (8..9, -1..0), its mouth is (10, 0)
            Keep(Inserter.Make(P(10, 0), 1)); Keep(BeltTile.Make(P(11, 0), 1)); // PF-6 item 2: no mouth, an arm takes the bars out
            Keep(Splitter.Make(P(12, 0), 1));                       // feet (12,0) and (12,-1)
            for (int x = 13; x <= 14; x++) { Keep(BeltTile.Make(P(x, 0), 1)); Keep(BeltTile.Make(P(x, -1), 1)); }
            Keep(Inserter.Make(P(15, 0), 1));
            var b = Keep(Chest.Make(P(16, 0))); b.Limit = 5;
            Chest c = null;

            var sig = new List<string>();
            float dt = 0.05f;
            for (int k = 0; k < 4000; k++)
            {
                if (k == 1500) { Keep(Inserter.Make(P(15, -1), 1)); c = Keep(Chest.Make(P(16, -1))); } // wake on build
                if (k == 2200) b.Limit = Chest.Cap;                                                       // wake on a new limit
                Sim.TickBuildings(dt, false);
                sig.Add(Sig());
            }
            ticked = Sim.Ticked;
            stored = b.items.Count + (c != null ? c.items.Count : 0);
            return sig;
        }

        static string Sig()
        {
            var s = new StringBuilder();
            foreach (var l in Belts.Lines)
            {
                s.Append('L').Append(l.tiles[0].origin.x).Append(',').Append(l.tiles[0].origin.y).Append(':');
                foreach (var ln in l.lanes) // C1-3 part 2: two lanes
                {
                    s.Append('/');
                    for (int i = 0; i < ln.Count; i++) s.Append((int)ln.t[i]).Append('@').Append(ln.PosOf(i).ToString("0.0000")).Append(' ');
                }
            }
            foreach (var b in Grid.all)
            {
                if (b is Chest ch) s.Append("C").Append(ch.items.Count);
                else if (b is Inserter ins) s.Append("I").Append(ins.Hand.HasValue ? (int)ins.Hand.Value : -1);
                else if (b.AltInfo(out _, out int n, out _)) s.Append(b.kind).Append(n);
                if (b is Machine m) s.Append(m.Running ? '+' : '-');
            }
            return s.ToString();
        }

        [Test]
        public void AFactory_RunsTheSame_WithSleepOnOrOff_AndSleepSkipsMostTicks()
        {
            var off = Run(false, out long tickedOff, out int storedOff);
            var on = Run(true, out long tickedOn, out int storedOn);
            Assert.AreEqual(off.Count, on.Count);
            for (int k = 0; k < off.Count; k++)
                if (off[k] != on[k]) Assert.Fail($"tick {k} differs\n off: {off[k]}\n on:  {on[k]}");
            Assert.AreEqual(24, storedOn, "every ore came through as a bar, both chests");
            Assert.AreEqual(storedOff, storedOn);
            Assert.Less(tickedOn, tickedOff / 3, $"sleep skips most ticks ({tickedOn} of {tickedOff} ran)");
        }

        [Test]
        public void AnInserter_Sleeps_WithNothingToDo_AndANeighbourWakesIt()
        {
            Clean();
            var ch = Keep(Chest.Make(P(0, 0)));
            Sim.TickBuildings(0.05f, false);
            Assert.IsTrue(ch.asleep, "a chest has nothing to do on its own");
            var ins = Keep(Inserter.Make(P(1, 0), 1));                     // takes from the chest, nothing in front
            for (int i = 0; i < 40; i++) Sim.TickBuildings(0.05f, false);
            Assert.IsTrue(ins.asleep, "nowhere to put anything: asleep");
            var dst = Keep(Chest.Make(P(2, 0)));
            Assert.IsFalse(ins.asleep, "a chest built in front wakes it");
            for (int i = 0; i < 10; i++) Sim.TickBuildings(0.05f, false);
            Assert.IsTrue(ins.asleep, "nothing to take: asleep again");
            ch.Take(OreType.Coal, ch.origin);
            Assert.IsFalse(ins.asleep, "an item in the chest behind wakes it");
            for (int i = 0; i < 40; i++) Sim.TickBuildings(0.05f, false);
            Assert.AreEqual(1, dst.items.Count);
        }
    }
}
