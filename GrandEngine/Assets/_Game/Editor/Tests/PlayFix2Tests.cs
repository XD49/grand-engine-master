using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // M1 v2 job PF-2 "Play fixes 2" (the director's second play, Mon 7 Dec)
    public class PlayFix2Tests
    {
        readonly List<GameObject> objs = new List<GameObject>();
        [SetUp] public void Up() { FreshStatics.Begin(); Grid.Clear(); Cmds.Reset(); Players.Reset(); Craft.Queue.Clear(); Craft.T = 0; }
        [TearDown] public void Down()
        {
            foreach (var o in objs) if (o) Object.DestroyImmediate(o);
            objs.Clear(); Engineer.I = null; Craft.Queue.Clear(); Craft.T = 0; Knobs.Reload(); Craft.Reload();
            Grid.Clear(); Cmds.Reset(); Players.Reset(); FreshStatics.End();
        }
        Engineer Eng() { var g = new GameObject("test engineer"); objs.Add(g); var en = g.AddComponent<Engineer>(); Engineer.I = en; return en; }
        static void Give(Engineer en, OreType t, int n) { for (int i = 0; i < n; i++) en.Add(t); }
        static void Run() { for (int i = 0; i < 2000 && Craft.Queue.Count > 0; i++) Craft.Tick(0.1f); }

        // item 1: the burner drill eats a stone smelter (the eats column); its needs say so
        [Test]
        public void DrillNeeds_ShowTheEatenSmelter()
        {
            var r = Craft.For(BKind.Drill);
            Assert.IsNotNull(r.Bins, "the burner drill eats a building");
            StringAssert.Contains("1 smelter", Craft.Ingredients(r, false));
            StringAssert.Contains("3 gear", Craft.Ingredients(r, false));
        }

        // item 2: from 9 iron bars and 5 stone, one click makes 3 gears and a smelter on the way, then the drill
        [Test]
        public void Drill_CraftsThrough_GearsAndTheSmelter()
        {
            var en = Eng(); GameState.Stock[(int)BKind.Smelter] = 0; int d0 = GameState.Stock[(int)BKind.Drill];
            Give(en, OreType.IronBar, 9); Give(en, OreType.Stone, 5);
            var r = Craft.For(BKind.Drill);
            Assert.IsTrue(Craft.CanMake(r), "can make through parts");
            Assert.AreEqual(1, Craft.CountCanMake(r, 9), "one drill from 9 bars + 5 stone");
            Assert.Greater(Craft.Steps(r), 1, "parts first (the tile shows the craft-through tint)");
            Assert.IsTrue(Craft.Add(r));
            Assert.AreEqual(0, en.CountOf(OreType.IronBar)); Assert.AreEqual(0, en.CountOf(OreType.Stone));
            Assert.AreEqual(0, GameState.Stock[(int)BKind.Smelter], "the smelter made on the way is not taken from stock");
            Run();
            Assert.AreEqual(d0 + 1, GameState.Stock[(int)BKind.Drill], "the drill lands in stock");
            Assert.AreEqual(0, GameState.Stock[(int)BKind.Smelter], "the smelter went into the drill");
        }

        // item 2: cancel anywhere in the chain gives the materials back (and a smelter taken from stock)
        [Test]
        public void CraftThrough_Cancel_GivesItAllBack()
        {
            var en = Eng(); GameState.Stock[(int)BKind.Smelter] = 1; int d0 = GameState.Stock[(int)BKind.Drill];
            Give(en, OreType.IronBar, 9);
            var r = Craft.For(BKind.Drill);
            Assert.IsTrue(Craft.Add(r));
            Assert.AreEqual(0, GameState.Stock[(int)BKind.Smelter], "the stocked smelter is taken when queued");
            Craft.Tick(0.2f); Craft.Cancel(Craft.Queue.Count - 1);
            Assert.AreEqual(0, Craft.Queue.Count);
            Assert.AreEqual(9, en.CountOf(OreType.IronBar), "bars back");
            Assert.AreEqual(1, GameState.Stock[(int)BKind.Smelter], "smelter back");
            Assert.AreEqual(d0, GameState.Stock[(int)BKind.Drill]);
            // no stone, no smelter: not makeable
            GameState.Stock[(int)BKind.Smelter] = 0;
            Assert.IsFalse(Craft.CanMake(r));
        }

        // review fix 3: an inner step's spare output is kept. The underground eats 5 belts; belts come 2 a craft, so 3 crafts make
        // 6 and the spare one lands in stock when the chain ends.
        [Test]
        public void CraftThrough_KeepsTheSpareInnerBuilding()
        {
            var en = Eng(); GameState.Stock[(int)BKind.Belt] = 0; int u0 = GameState.Stock[(int)BKind.Underground];
            var r = Craft.For(BKind.Underground); r.on = null; // unlocked for the test (Craft.Reload in TearDown)
            Give(en, OreType.IronBar, 19); // 10 + 3 belts' worth (3 bars + 3 gears of 2)
            Assert.IsTrue(Craft.Add(r), "craftable through belts and gears");
            Assert.AreEqual(0, en.CountOf(OreType.IronBar));
            Run();
            Assert.AreEqual(u0 + 2, GameState.Stock[(int)BKind.Underground], "makes 2");
            Assert.AreEqual(1, GameState.Stock[(int)BKind.Belt], "the 6th belt is kept");
        }

        // item 7: 20 seeds, all four patches; every ore tile within ore_patch_far_m of the Engine centre, each box wholly outside
        // the 73.5 m line, no two boxes overlapping
        [Test]
        public void StartingPatches_Within100m_OutsideTheLine_NoOverlap()
        {
            float far = Knobs.Get("ore_patch_far_m", 100f), line = Knobs.Get("gasket_half_m", 73.5f);
            Assert.AreEqual(100f, far); Assert.AreEqual(110f, Knobs.Get("fog_far_m", 0f), "fog_far_m 110");
            for (int seed = 1; seed <= 20; seed++)
            {
                var ps = OrePatches.Generate(seed);
                Assert.AreEqual(4, ps.Count, $"seed {seed}: four patches");
                for (int i = 0; i < ps.Count; i++)
                {
                    var p = ps[i];
                    for (int k = 0; k < p.amt.Length; k++)
                    {
                        if (p.amt[k] <= 0) continue;
                        var t = p.TileAt(k);
                        Assert.LessOrEqual(new Vector2(t.x, t.y).magnitude, far, $"seed {seed}: {p.type} tile {t} within {far} m");
                    }
                    bool inside = p.x0 + p.w - 1 >= -line && p.x0 <= line && p.y0 + p.h - 1 >= -line && p.y0 <= line;
                    Assert.IsFalse(inside, $"seed {seed}: {p.type} wholly outside the line");
                    for (int j = i + 1; j < ps.Count; j++)
                    {
                        var q = ps[j];
                        bool overlap = p.x0 + p.w - 1 >= q.x0 && p.x0 <= q.x0 + q.w - 1 && p.y0 + p.h - 1 >= q.y0 && p.y0 <= q.y0 + q.h - 1;
                        Assert.IsFalse(overlap, $"seed {seed}: {p.type} and {q.type} overlap");
                    }
                }
            }
        }
    }
}
