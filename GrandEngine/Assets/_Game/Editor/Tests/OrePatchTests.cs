using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // M1 v2 job C1-2 "Ore patches": ore lies in seeded Factorio patches of 1 m tiles; the burner drill (2 x 2, coal) mines the tiles
    // under it; hand mining lowers one tile. FreshStatics puts ore_patches_on at 0 for the old tests, so every test here says its side.
    public class OrePatchTests
    {
        readonly List<GameObject> objs = new List<GameObject>();
        Engineer en;

        [SetUp] public void Up()
        {
            FreshStatics.Begin(); Grid.Clear(); Cmds.Reset(); Players.Reset();
            OrePatches.OnForTest = 1; EngineCore.SmelterOnForTest = 0; // the M1 v2 game: patches on, the Engine loop off
        }
        [TearDown] public void Down()
        {
            foreach (var o in objs) if (o) Object.DestroyImmediate(o);
            objs.Clear(); Engineer.I = null; en = null;
            Grid.Clear(); Cmds.Reset(); Players.Reset();
            OrePatches.OnForTest = 0; EngineCore.SmelterOnForTest = 1;
            FreshStatics.End();
        }

        // a hand-made patch: a w x h box at (x0, y0), every tile `amount`
        static OrePatch Patch(OreType t, int x0, int y0, int w, int h, int amount)
        {
            var p = new OrePatch(t, x0, y0, w, h, 300);
            for (int i = 0; i < p.amt.Length; i++) p.amt[i] = amount;
            OrePatches.All.Add(p); return p;
        }
        static BurnerDrill Drill(Vector2Int origin)
        {
            var d = new BurnerDrill { kind = BKind.Drill, origin = origin, dir = 0, size = new Vector2Int(2, 2) }; // no view in edit mode
            Grid.Register(d); return d;
        }
        static Vector2Int Back(BurnerDrill d) => d.origin + Vector2Int.down; // not its out tile
        static void Tick(Building b, float seconds) { int n = Mathf.RoundToInt(seconds / Sim.Dt); for (int i = 0; i < n; i++) { b.asleep = false; b.Tick(Sim.Dt); } }
        Engineer Player(Vector3 at)
        {
            var g = new GameObject("test engineer"); objs.Add(g);
            en = g.AddComponent<Engineer>(); Engineer.I = en; en.transform.position = at;
            return en;
        }

        [Test]
        public void SeededPatches_AreTheSameTwice_FourKinds_ClearOfTheEngineAndEachOther()
        {
            var a = OrePatches.Generate(1234); var b = OrePatches.Generate(1234);
            Assert.AreEqual(4, a.Count);
            for (int k = 0; k < 4; k++)
            {
                Assert.AreEqual(a[k].type, b[k].type); Assert.AreEqual(a[k].x0, b[k].x0); Assert.AreEqual(a[k].y0, b[k].y0);
                CollectionAssert.AreEqual(a[k].amt, b[k].amt, "same seed, same tiles");
                Assert.AreEqual(OrePatches.Starting[k], a[k].type, "iron, copper, coal, stone");
                Assert.Greater(a[k].Tiles, 150, "about 20 x 20 with an uneven edge");
                Assert.Less(a[k].Tiles, 400, "the edge is cut");
                Assert.AreEqual(300, a[k].amt[a[k].Index(a[k].Centre)], "a full tile holds ore_tile_amount");
                float body = EngineCore.Half;
                bool inBody = a[k].x0 + a[k].w - 1 >= -body && a[k].x0 <= body && a[k].y0 + a[k].h - 1 >= -body && a[k].y0 <= body;
                Assert.IsFalse(inBody, "off the Engine's body");
                for (int j = 0; j < k; j++)
                {
                    var p = a[k]; var q = a[j];
                    bool overlap = p.x0 <= q.x0 + q.w - 1 && q.x0 <= p.x0 + p.w - 1 && p.y0 <= q.y0 + q.h - 1 && q.y0 <= p.y0 + p.h - 1;
                    Assert.IsFalse(overlap, "patches don't overlap");
                }
            }
            // review fix 3: over many seeds every centre sits in the band (no push-out needed), off the Engine and the others
            float dMin = Knobs.Get("ore_patch_min_m", 30f), dMax = Knobs.Get("ore_patch_max_m", 55f);
            for (int seed = 1; seed <= 20; seed++)
            {
                var m = OrePatches.Generate(seed);
                for (int k = 0; k < m.Count; k++)
                {
                    var p = m[k]; float dist = new Vector2(p.Centre.x, p.Centre.y).magnitude;
                    Assert.GreaterOrEqual(dist, dMin - 1f, "seed " + seed + ": centre inside the band (rounded to a tile)");
                    Assert.LessOrEqual(dist, dMax + 1f, "seed " + seed + ": centre inside the band (rounded to a tile)");
                    float body = EngineCore.Half;
                    Assert.IsFalse(p.x0 + p.w - 1 >= -body && p.x0 <= body && p.y0 + p.h - 1 >= -body && p.y0 <= body, "seed " + seed + ": off the Engine");
                    for (int j = 0; j < k; j++)
                    {
                        var q = m[j];
                        Assert.IsFalse(p.x0 <= q.x0 + q.w - 1 && q.x0 <= p.x0 + p.w - 1 && p.y0 <= q.y0 + q.h - 1 && q.y0 <= p.y0 + p.h - 1, "seed " + seed + ": no overlap");
                    }
                }
            }
            var c = OrePatches.Generate(99);
            bool differs = false; for (int k = 0; k < 4; k++) differs |= c[k].x0 != a[k].x0 || c[k].y0 != a[k].y0;
            Assert.IsTrue(differs, "another seed, another map");
        }

        [Test]
        public void Drill_TileRunsOut_MovesToItsNextTile_ThenSleeps()
        {
            var o = new Vector2Int(0, -70);
            var p = Patch(OreType.Iron, o.x, o.y, 2, 2, 0);
            p.amt[p.Index(o)] = 1; p.amt[p.Index(o + Vector2Int.right)] = 1; // two tiles with one ore each
            var d = Drill(o);
            d.Take(OreType.Coal, Back(d));
            Tick(d, 4.1f); // 0.25 ore a second
            Assert.AreEqual(1, d.outN, "one ore in 4 s");
            Assert.AreEqual(0, OrePatches.Amount(o), "the first tile is gone");
            Assert.AreEqual(OreType.Iron, d.Mining, "it moves on to the next tile with ore");
            Tick(d, 4.1f);
            Assert.AreEqual(2, d.outN, "the second tile's ore");
            Assert.AreEqual(0, d.OreLeft);
            Assert.IsNull(d.Mining);
            d.asleep = false; d.Tick(Sim.Dt);
            Assert.IsTrue(d.asleep, "nothing left under it: it sleeps");
            Assert.IsFalse(d.Running);
            Assert.AreEqual(2, d.outN, "it holds the stack while nothing takes it");
        }

        [Test]
        public void Drill_WithoutCoal_DoesNothing()
        {
            var o = new Vector2Int(0, -70);
            Patch(OreType.Copper, o.x, o.y, 2, 2, 300);
            var d = Drill(o);
            Tick(d, 10f);
            Assert.AreEqual(0, d.outN);
            Assert.AreEqual(1200, d.OreLeft, "no tile lowered");
            Assert.IsFalse(d.Running);
            d.asleep = false; d.Tick(Sim.Dt);
            Assert.IsTrue(d.asleep, "out of fuel: it sleeps");
            Assert.IsTrue(d.CanTake(OreType.Coal, Back(d)), "coal wakes it");
            Assert.IsFalse(d.CanTake(OreType.Iron, Back(d)), "only coal goes in");
        }

        [Test]
        public void Drill_PushesIntoTheBuildingAtItsLip()
        {
            var o = new Vector2Int(0, -70);
            Patch(OreType.Iron, o.x, o.y, 2, 2, 300);
            var d = Drill(o);
            var s = new Smelter { origin = d.OutTile, kind = BKind.Smelter, dir = 0 }; Grid.Register(s);
            d.Take(OreType.Coal, Back(d));
            Tick(d, 4.1f + Sim.Dt * 2);
            Assert.AreEqual(0, d.outN, "the smelter at the lip took it");
            Assert.AreEqual(1, s.oreN, "into the smelter's ore slot");
        }

        [Test]
        public void HandMining_LowersTheTile()
        {
            var t = new Vector2Int(5, -70);
            Patch(OreType.Stone, t.x, t.y, 1, 1, 300);
            Player(Grid.ToWorld(t));
            var r = Cmds.Apply(new Cmd { kind = CmdKind.Mine, tile = t, a = 1 });
            Assert.IsTrue(r.Ok, r.why);
            Assert.AreEqual(299, OrePatches.Amount(t), "one ore off the tile");
            Assert.AreEqual(1, en.CountOf(OreType.Stone));
            Assert.IsFalse(Cmds.Apply(new Cmd { kind = CmdKind.Mine, tile = t + Vector2Int.right, a = 1 }).Ok, "no ore there");
        }

        // review fix 1: the sim keeps the beat. Asking every step for 6 sim seconds mines hand_mine_per_s x 6 (+ the one
        // ready at the start), whatever the client's frame rate
        [Test]
        public void HandMining_TheSimKeepsTheRate()
        {
            var t = new Vector2Int(5, -70);
            Patch(OreType.Stone, t.x, t.y, 1, 1, 300);
            Player(Grid.ToWorld(t));
            Assert.IsTrue(Cmds.Apply(new Cmd { kind = CmdKind.Mine, tile = t, a = 1 }).Ok, "the first one is ready");
            var r = Cmds.Apply(new Cmd { kind = CmdKind.Mine, tile = t, a = 1 });
            Assert.IsFalse(r.Ok, "a second one in the same step");
            Assert.AreEqual("too soon", r.why);
            bool was = Sim.RunsProgress; Sim.RunsProgress = false;
            int got = 0;
            try
            {
                int steps = Mathf.RoundToInt(6f / Sim.Dt); // 3 ore at 0.5 a second: well inside the pack
                for (int i = 0; i < steps; i++) { if (Cmds.Apply(new Cmd { kind = CmdKind.Mine, tile = t, a = 1 }).Ok) got++; Sim.Step(); }
            }
            finally { Sim.RunsProgress = was; }
            Assert.AreEqual(Mathf.RoundToInt(6f * HandMine.Rate), got, 1, "hand_mine_per_s a second, counted in sim time");
        }

        // review fix 1: only the tile you stand on or the one you face (hand_mine_reach_m), not the 14 m building reach
        [Test]
        public void HandMining_ReachesOnlyTheNextTile()
        {
            var t = new Vector2Int(5, -70);
            Patch(OreType.Stone, t.x, t.y, 1, 1, 300);
            Player(Grid.ToWorld(t) + new Vector3(1f, 0, 0)); // on the next tile, facing it: 1 m
            Assert.IsTrue(Cmds.Apply(new Cmd { kind = CmdKind.Mine, tile = t, a = 1 }).Ok, "the tile next to you");
            Players.Reset();
            en.transform.position = Grid.ToWorld(t) + new Vector3(3f, 0, 0);
            var r = Cmds.Apply(new Cmd { kind = CmdKind.Mine, tile = t, a = 1 });
            Assert.IsFalse(r.Ok, "3 m off: out of reach (was fine under the old 14 m reach)");
            Assert.AreEqual("Too far: stand on it or face it", r.why);
        }

        [Test]
        public void Placement_OffOre_IsRefused_WithItsLine_OtherBuildingsGoOnOre()
        {
            var o = new Vector2Int(0, -70);
            Patch(OreType.Iron, o.x, o.y, 4, 4, 300);
            Player(Grid.ToWorld(o));
            GameState.Stock[(int)BKind.Drill] = 2; GameState.Stock[(int)BKind.Chest] = 1;
            var from = Grid.ToWorld(o);
            var off = o + new Vector2Int(-3, 0);
            Assert.AreEqual("Drills go on ore: no ore under it", Builder.Check(BKind.Drill, off, null, from, 0, null));
            Assert.IsNull(Builder.Check(BKind.Drill, o + new Vector2Int(-1, 0), null, from, 0, null), "one ore tile under it is enough");
            var r = Cmds.Apply(new Cmd { kind = CmdKind.Place, bkind = BKind.Drill, tile = off, dir = 0 });
            Assert.IsFalse(r.Ok);
            Assert.AreEqual("Drills go on ore: no ore under it", r.why, "the sim refuses with the same line (Builder.OnCmd makes it loud)");
            r = Cmds.Apply(new Cmd { kind = CmdKind.Place, bkind = BKind.Drill, tile = o, dir = 0 });
            Assert.IsTrue(r.Ok, r.why);
            Assert.IsInstanceOf<BurnerDrill>(Grid.At(o), "the burner drill, kind Drill");
            Assert.AreEqual(BKind.Drill, Grid.At(o).kind);
            Assert.AreEqual("Tile is taken", Builder.Check(BKind.Drill, o + Vector2Int.one, null, from, 0, null));
            Assert.IsNull(Builder.Check(BKind.Chest, o + new Vector2Int(3, 3), null, from, 0, null), "a chest may stand on ore");
            Assert.AreEqual("Past the edge of the ground", Builder.Check(BKind.Chest, new Vector2Int(0, 400), null, Grid.ToWorld(new Vector2Int(0, 400)), 0, null));
        }

        [Test]
        public void DrillRecipe_EatsAStoneSmelter_OnlyWithPatchesOn()
        {
            var r = Craft.For(BKind.Drill);
            CollectionAssert.AreEqual(new[] { BKind.Smelter }, r.Bins, "3 gears + 3 iron bars + 1 stone smelter");
            OrePatches.OnForTest = 0;
            Assert.IsNull(r.Bins, "the old drill needs no smelter");
        }

        // review fix 2: the Engine loop on means the old spots, whatever ore_patches_on says
        [Test]
        public void EngineLoopOn_KeepsTheOldSpots_EvenWithPatchesOn()
        {
            Assert.IsTrue(OrePatches.On);
            EngineCore.SmelterOnForTest = 1;
            Assert.IsFalse(OrePatches.On, "engine_smelter_on 1 wins");
            EngineCore.SmelterOnForTest = 0;
        }

        // Lead call 12-07: with the patches on (engine_smelter_on 0) a belt laid across a belt is no crossing
        [Test]
        public void NoCrossing_WhilePatchesAreOn()
        {
            var t = new Vector2Int(0, -70);
            Player(Grid.ToWorld(t));
            GameState.Stock[(int)BKind.Belt] = 3;
            Assert.IsTrue(Cmds.Apply(new Cmd { kind = CmdKind.Place, bkind = BKind.Belt, tile = t, dir = 1 }).Ok, "an east belt");
            Assert.IsFalse(Builder.CanCross(t, 0, null), "no crossing with the patches on");
            var r = Cmds.Apply(new Cmd { kind = CmdKind.Place, bkind = BKind.Belt, tile = t, dir = 0 });
            Assert.IsFalse(r.Ok, "a north belt over it is refused");
            Assert.IsNotInstanceOf<Crossing>(Grid.At(t));
            OrePatches.OnForTest = 0;
            Assert.IsTrue(Builder.CanCross(t, 0, null), "the old game still crosses (until DEL-1)");
        }

        [Test]
        public void KnobAt0_KeepsTheOldSpots()
        {
            OrePatches.OnForTest = 0;
            Assert.IsFalse(OrePatches.On);
            var dep = Deposit.Make(new Vector2Int(10, -70), 2, OreType.Iron, 1f, null); objs.Add(dep.gameObject);
            Player(dep.Centre + new Vector3(1.5f, 0, 0));
            GameState.Stock[(int)BKind.Drill] = 1;
            Assert.AreEqual("Drills go on an ore vein", Builder.Check(BKind.Drill, new Vector2Int(0, -70), null, dep.Centre, 0, null), "the old rule");
            Assert.IsNull(Builder.Check(BKind.Drill, dep.origin, dep, dep.Centre, 0, null), "a drill on the old spot");
            Assert.IsTrue(Cmds.Apply(new Cmd { kind = CmdKind.Mine, tile = dep.origin, a = 1 }).Ok, "hand mining the old spot");
            Assert.AreEqual(1, en.CountOf(OreType.Iron));
            OrePatches.OnForTest = 1;
            Assert.IsFalse(Cmds.Apply(new Cmd { kind = CmdKind.Mine, tile = dep.origin, a = 1 }).Ok, "knob 1: only patch tiles give ore");
        }

        [Test]
        public void Drill_KnobsAreCached_UntilAReloadOrSet()
        {
            var o = new Vector2Int(0, -70);
            Patch(OreType.Iron, o.x, o.y, 2, 2, 300);
            var d = Drill(o); d.Take(OreType.Coal, Back(d));
            int v = Knobs.Version;
            try
            {
                Knobs.Set("bdrill_ore_per_s", 1f);
                Assert.Greater(Knobs.Version, v, "Set bumps the version");
                Tick(d, 1.05f);
                Assert.AreEqual(1, d.outN, "the new rate after a Set");
            }
            finally { Knobs.Reload(); }
        }
    }
}
