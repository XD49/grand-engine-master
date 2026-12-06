using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // C1-3 review fixes (belts 3f9cab13): the items under the ground are out of reach, an underground pair broken with items
    // inside, every consumer wakes the line it blocked, one wake per line per step, item counts across rebuilds, the engineer's
    // near-tile lookup. Edit mode, no scene.
    public class BeltReviewTests
    {
        static readonly Vector2Int O = new Vector2Int(0, -120);
        const float Dt = 0.05f;

        [SetUp] public void Up() { FreshStatics.Begin(); Grid.Clear(); Building.SleepOn = false; }
        [TearDown] public void Down() { Grid.Clear(); Knobs.Reload(); Building.SleepOn = true; BeltTile.LaneIn = -1; FreshStatics.End(); }

        static Vector2Int P(int x, int y) => O + new Vector2Int(x, y);
        static BeltTile Belt(int x, int y, int dir) => BeltTile.Make(P(x, y), dir);
        static List<BeltTile> Row(int x0, int y, int n, int dir = 1) { var r = new List<BeltTile>(); for (int i = 0; i < n; i++) r.Add(Belt(x0 + i, y, dir)); return r; }
        static void Tick(int n) { for (int i = 0; i < n; i++) Sim.TickBuildings(Dt, false); }
        static bool Feed(BeltTile b, OreType o, int lane)
        {
            var back = b.origin - Grid.Dirs[b.dir];
            BeltTile.LaneIn = lane;
            bool ok = b.CanTake(o, back); if (ok) b.Take(o, back);
            BeltTile.LaneIn = -1;
            return ok;
        }
        static int OnLines() { Belts.Ensure(); int n = 0; foreach (var l in Belts.Lines) n += l.Count; return n; }
        static void Fits(BeltLine l)
        {
            foreach (var ln in l.lanes)
            {
                for (int k = 1; k < ln.Count; k++) Assert.GreaterOrEqual(ln.gap[k], BeltTile.Gap - 1e-3f, "no two items closer than a gap");
                if (ln.Count > 0) Assert.GreaterOrEqual(ln.PosOf(ln.Count - 1), -1e-3f, "nothing before the lane's start");
            }
        }

        // two belts, an entry, 4 tiles of ground, its exit; nothing after the exit, so the run under the ground fills up
        UndergroundBelt entry, exit; List<BeltTile> head;
        void Tunnel()
        {
            head = Row(0, 0, 2);
            entry = UndergroundBelt.Place(P(2, 0), 1);
            exit = UndergroundBelt.Place(P(7, 0), 1);
            Assert.IsTrue(exit.exit);
            for (int k = 0; k < 400; k++) { Feed(head[0], OreType.Iron, 0); Feed(head[0], OreType.Copper, 1); Tick(1); }
        }

        [Test]
        public void HiddenItems_AreNotCountedOrTaken_AtTheEntry()
        {
            Tunnel();
            var l = entry.line;
            Assert.Greater(l.Count, 50, "the tunnel is full");
            Assert.LessOrEqual(entry.Count, 6, "the entry counts its open half only (3 a lane at most)");
            Assert.LessOrEqual(exit.Count, 6, "the exit counts its open half only");
            Assert.AreEqual(entry.Count, entry.items.Count);
            int open = head[0].Count + head[1].Count + entry.Count + exit.Count;
            Assert.Greater(l.Count - open, 30, "most items are under the ground");
            // an arm beside the entry takes what it can reach, then nothing more
            var by = entry.origin + Vector2Int.up;
            int took = 0; while (entry.Count > 0 && took < 50) { entry.TakeAt(0, by); took++; }
            Assert.LessOrEqual(took, 6, "only the open half's items");
            Assert.Greater(l.Count - head[0].Count - head[1].Count - exit.Count, 30, "the hidden items stay under the ground");
        }

        [Test]
        public void AnExitTakenAway_TakesTheHiddenItems_AndTheEntryNeverOverfills()
        {
            Tunnel();
            int before = OnLines();
            var got = exit.Drain(); Grid.Remove(exit); // by hand: Cmd puts what Drain gives into the pack
            int after = OnLines();
            Assert.AreEqual(before, after + got.Count, "every item is on a belt or in the pack");
            Assert.Greater(got.Count, 30, "the hidden ones came with the exit");
            Assert.AreEqual(0, Belts.Spilled);
            Fits(entry.line);
            Tick(40);
            Assert.AreEqual(after, OnLines(), "the entry holds what is left");
            Fits(entry.line);

            // wrecked: the hidden items are lost with it, and the entry still fits
            Grid.Clear(); Tunnel();
            before = OnLines();
            exit.Wreck();
            Assert.Less(OnLines(), before - 30);
            Assert.AreEqual(0, Belts.Spilled);
            Fits(entry.line);

            // the entry taken away by hand: all of its tile, hidden items too, into the pack
            Grid.Clear(); Tunnel();
            before = OnLines();
            got = entry.Drain(); Grid.Remove(entry);
            Assert.AreEqual(before, OnLines() + got.Count);
            foreach (var ln in Belts.Lines) Fits(ln);
        }

        // a 5-tile line, an inserter at its end, a consumer after it (belts hand on to belt-like things only; a splitter sits at
        // the line's end itself). It all backs up and sleeps, and must move again when the consumer frees room.
        static int Run(bool sleep, string kind)
        {
            Grid.Clear(); Knobs.Reload(); Building.SleepOn = sleep;
            var row = Row(0, 0, 5); var at = P(6, 0);
            if (kind == "splitter") at = P(5, 0); else Inserter.Make(P(5, 0), 1);
            OreType o = OreType.Iron; System.Action<int> free = k => { };
            switch (kind)
            {
                case "rack": { var r = Rack.Make(at); free = k => { if (k % 20 == 0 && r.items.Count > 0) r.TakeAt(0); }; break; }
                case "lab": { var lb = Lab.Make(at, 0); o = OreType.Plug; free = k => { if (k % 20 == 0 && lb.items.Count > 0) lb.TakeAt(0); }; break; }
                case "smelter":
                {
                    Knobs.Set("smelter_time_s", 0.2f); Knobs.Set("smelter_coal_s", 0.3f);
                    var sm = Smelter.Make(at, 1); for (int i = 0; i < 50; i++) sm.Take(OreType.Iron, at + Vector2Int.up);
                    o = OreType.Coal; break; // it burns its coal by itself: room for more
                }
                case "turret": { var t = Turret.Make(at, 1); o = OreType.Clip; free = k => { t.UseRound(); t.UseRound(); }; break; } // a clip is clip_rounds rounds
                case "splitter":
                {
                    Splitter.Make(at, 1); var a = Row(6, 0, 2); var b = Row(6, -1, 2);
                    free = k => { if (k % 10 == 0) { a[1].Drain(); b[1].Drain(); } }; break;
                }
            }
            int fed = 0;
            for (int k = 0; k < 600; k++) { if (Feed(row[0], o, 1)) fed++; Tick(1); free(k); }
            return fed;
        }

        [TestCase("rack")]
        [TestCase("lab")]
        [TestCase("smelter")]
        [TestCase("turret")]
        [TestCase("splitter")]
        public void ABlockedLine_MovesAgain_WhenItsConsumerFreesRoom(string kind)
        {
            int off = Run(false, kind), on = Run(true, kind);
            Assert.Greater(off, 45, "far more went in than the line and the consumer hold: the consumer freed room");
            Assert.AreEqual(off, on, "with sleep on the line moves exactly as with it off");
        }

        [Test]
        public void ABusyLine_WakesItsWatchers_AtMostTwiceAStep()
        {
            Building.SleepOn = true;
            var row = Row(0, 0, 30);
            Chest.Make(P(10, 1)); Chest.Make(P(20, -1));
            Belts.Ensure();
            int w0 = Belts.WatcherWakes, steps = 100;
            for (int k = 0; k < steps; k++)
            {
                Feed(row[0], OreType.Iron, 0); Feed(row[0], OreType.Copper, 1);
                Tick(1);
                row[29].Drain();
            }
            Assert.LessOrEqual(Belts.WatcherWakes - w0, 2 * steps + 2, "one wake on the first change of a step, one more at its end");
        }

        [Test]
        public void ItemCounts_AreTheSame_AcrossLocalAndFullRebuilds()
        {
            var row = Row(0, 0, 12);
            var side = new List<BeltTile> { Belt(5, -3, 0), Belt(5, -2, 0), Belt(5, -1, 0) }; // into row[5]'s side
            for (int k = 0; k < 300; k++)
            {
                Feed(row[0], OreType.Iron, 0); Feed(row[0], OreType.Copper, 1); Feed(side[0], OreType.Coal, 1);
                Tick(1);
            }
            int n0 = OnLines();
            Assert.Greater(n0, 80, "loaded lanes, the side feed onto a loaded lane");
            var ch = Chest.Make(P(3, 1)); Belts.Ensure();
            Assert.IsFalse(Belts.LastWasFull, "a local rebuild");
            Assert.AreEqual(n0, OnLines(), "a chest placed beside it");
            Grid.Remove(ch); Assert.AreEqual(n0, OnLines(), "the chest removed");
            Belt(5, 1, 0); Assert.AreEqual(n0, OnLines(), "a belt placed off the other side");
            Belt(12, 0, 1); Assert.AreEqual(n0, OnLines(), "a belt joined at the end");
            Belts.Dirty(); Belts.Ensure();
            Assert.IsTrue(Belts.LastWasFull);
            Assert.AreEqual(n0, OnLines(), "a full rebuild");
            Assert.AreEqual(0, Belts.Spilled);
            foreach (var l in Belts.Lines) Fits(l);
        }

        [Test]
        public void TheEngineer_LooksAtTheTilesRoundHim_NotTheWholeMap()
        {
            var nearC = Chest.Make(P(2, 0)); var farC = Chest.Make(P(40, 0));
            var t = Turret.Make(P(-3, 1), 0); // bigger than one tile
            var n = Engineer.Near(Grid.ToWorld(P(0, 0)), 2.5f);
            Assert.Contains(nearC, n); Assert.Contains(t, n);
            Assert.IsFalse(n.Contains(farC));
            for (int i = 1; i < n.Count; i++) Assert.Less(n[i - 1].seq, n[i].seq, "in Grid order");
        }
    }
}
