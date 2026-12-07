using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // M1 v2 job PF-1 "Play fixes 1" (the director's first play, Mon 7 Dec)
    public class PlayFixTests
    {
        readonly List<GameObject> objs = new List<GameObject>();
        [SetUp] public void Up() { FreshStatics.Begin(); Grid.Clear(); Cmds.Reset(); Players.Reset(); }
        [TearDown] public void Down()
        {
            foreach (var o in objs) if (o) Object.DestroyImmediate(o);
            objs.Clear(); Engineer.I = null; Knobs.Reload();
            Grid.Clear(); Cmds.Reset(); Players.Reset(); FreshStatics.End();
        }

        // the blocker: the stone smelter had a recipe (Stone*5, unlock start) but no tile in the Tab list, so it could not be made
        [Test]
        public void EveryHandCraftableBuilding_HasATabTile()
        {
            Assert.IsNotNull(Craft.For(BKind.Smelter), "the stone smelter has a recipe");
            Assert.IsTrue(Hud.InMakeList(BKind.Smelter), "the stone smelter shows in the Tab list");
            foreach (var r in Craft.Builds) Assert.IsTrue(Hud.InMakeList(r.kind), $"{r.kind} ({r.id}) has a recipe but no tile in the Tab list");
        }

        [Test]
        public void StartItems_AreFactorios_AndKnobs()
        {
            var g = new GameObject("test engineer"); objs.Add(g);
            var en = g.AddComponent<Engineer>(); Engineer.I = en;
            int d0 = GameState.Stock[(int)BKind.Drill], s0 = GameState.Stock[(int)BKind.Smelter];
            Bootstrap.StartItems(en);
            Assert.AreEqual(d0 + 1, GameState.Stock[(int)BKind.Drill], "1 burner drill");
            Assert.AreEqual(s0 + 1, GameState.Stock[(int)BKind.Smelter], "1 stone smelter");
            Assert.AreEqual(8, en.CountOf(OreType.IronBar), "8 iron bars");
            Knobs.Set("start_iron_bars", 0f); Knobs.Set("start_smelters", 2f);
            var g2 = new GameObject("test engineer 2"); objs.Add(g2); var en2 = g2.AddComponent<Engineer>();
            Bootstrap.StartItems(en2);
            Assert.AreEqual(0, en2.CountOf(OreType.IronBar)); Assert.AreEqual(s0 + 3, GameState.Stock[(int)BKind.Smelter]);
        }
        // the four starting patches sit on side one (the pod's side), each wholly past the old forecourt line (gasket_half_m)
        [Test]
        public void StartingPatches_AllOnSideOne_PastTheOldForecourtLine()
        {
            float side = Knobs.Get("ore_side_deg", -90f), half = Knobs.Get("ore_side_arc_deg", 150f) * 0.5f + Knobs.Get("ore_side_jitter_deg", 8f) + 1f;
            float line = Knobs.Get("gasket_half_m", 73.5f);
            for (int seed = 1; seed <= 20; seed++)
                foreach (var p in OrePatches.Generate(seed))
                {
                    float a = Mathf.Atan2(p.Centre.y, p.Centre.x) * Mathf.Rad2Deg;
                    Assert.LessOrEqual(Mathf.Abs(Mathf.DeltaAngle(a, side)), half, $"seed {seed}: {p.type} on side one");
                    bool inside = p.x0 + p.w - 1 >= -line && p.x0 <= line && p.y0 + p.h - 1 >= -line && p.y0 <= line;
                    Assert.IsFalse(inside, $"seed {seed}: {p.type} wholly past the old forecourt line");
                }
            Assert.AreEqual(0, Knobs.GetI("gasket_on", 1), "the forecourt wall is off (kept behind gasket_on)");
        }
    }
}
