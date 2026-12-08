using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // M1 v2 job PF-6 "Play fixes 6", part A (the director's fifth play, 7 Dec). Edit mode, no scene.
    public class PlayFix6Tests
    {
        const float Dt = 0.05f;
        static readonly Vector2Int O = new Vector2Int(0, -130);
        static Vector2Int P(int x, int y = 0) => O + new Vector2Int(x, y);
        [SetUp] public void Up() { FreshStatics.Begin(); Grid.Clear(); Cmds.Reset(); Knobs.Reload(); Craft.Reload(); Assembler.Reload(); }
        [TearDown] public void Down() { Grid.Clear(); Cmds.Reset(); Knobs.Reload(); Craft.Reload(); Assembler.Reload(); Heat.OnForTest = -1; FreshStatics.End(); }

        static void AllOpen() { foreach (var r in Craft.Parts) r.on = null; foreach (var r in Craft.Builds) r.on = null; } // every recipe unlocked

        // A0 (a): every hand recipe (parts and buildings, all of recipes.csv) can be set on a Fitter, arms feed it the ingredients
        // (an eaten building too) and take the product out
        [Test]
        public void A0_Fitter_MakesEveryRecipe_ArmsInAndOut()
        {
            AllOpen();
            int ring1Builds = 0; foreach (var r in Craft.Builds) if (r.unlock == "ring1") ring1Builds++; // W2 F5: ring 1 hand rows (the smelter paid in ore) are not fitter rows
            Assert.AreEqual(Craft.Parts.Length + Craft.Builds.Length - ring1Builds, Assembler.Recipes.Length, "every row of recipes.csv");
            int row = 0;
            for (int i = 0; i < Assembler.Recipes.Length; i++, row += 6)
            {
                var rc = Assembler.Recipes[i];
                Vector2Int Q(int x) => P(x, row);
                var src = Chest.Make(Q(0)); foreach (var o in rc.ins) src.Take(o, src.origin);
                Inserter.Make(Q(1), 1);
                var f = Assembler.Make(Q(2), 1); f.TestShare = 1f;
                f.SetRecipe(i);
                Assert.AreEqual(i, f.recipe, rc.name + " can be set");
                Inserter.Make(Q(2 + f.size.x), 1);
                var dst = Chest.Make(Q(3 + f.size.x));
                for (int k = 0; k < 3000 && dst.CountOf(rc.outT) < rc.amount; k++) Sim.TickBuildings(Dt, false);
                Assert.AreEqual(rc.amount, dst.CountOf(rc.outT), rc.name + " comes out (" + f.Info + ")");
                Assert.AreEqual(0, src.items.Count, rc.name + ": every ingredient went in");
            }
        }

        // A0 (b): the window's reason when it stands still
        [Test]
        public void A0_Fitter_SaysWhyItStandsStill()
        {
            var f = Assembler.Make(P(0), 1); f.TestShare = 1f;
            StringAssert.StartsWith("No recipe", f.Why);
            Assert.IsFalse(f.CanTake(OreType.IronBar, P(-1)), "no recipe: it takes nothing");
            f.SetRecipe(Assembler.IndexOf(OreType.Gear));
            StringAssert.StartsWith("Missing iron bar", f.Why);
            for (int i = 0; i < 2; i++) f.Take(OreType.IronBar, P(-1));
            Assert.IsNull(f.Why, "it works");
            f.TestShare = 0f; StringAssert.StartsWith("No heat", f.Why);
            f.TestShare = 1f;
            for (int i = 0; i < 300; i++) f.Take(OreType.IronBar, P(-1));
            for (int i = 0; i < 4000; i++) f.Tick(Dt);
            StringAssert.StartsWith("Output full", f.Why);
            Assert.AreEqual(100, f.outN);
        }

        // A0 / item 1: arms fill an ingredient slot to its cap, not two crafts
        [Test]
        public void A0_Fitter_ArmsFillToTheCap()
        {
            var src = Chest.Make(P(0)); for (int i = 0; i < 80; i++) src.Take(OreType.IronBar, src.origin);
            Inserter.Make(P(1), 1);
            var f = Assembler.Make(P(2), 1); f.TestShare = 0f; // no heat: it only fills
            f.SetRecipe(Assembler.IndexOf(OreType.Gear));
            for (int k = 0; k < 4000; k++) Sim.TickBuildings(Dt, false);
            Assert.AreEqual(f.InCap(OreType.IronBar), f.Have(OreType.IronBar));
            Assert.AreEqual(50, f.InCap(OreType.IronBar));
        }

        // A0: a building item in your hands is stock; a Fitter that eats one takes it from stock by hand
        [Test]
        public void A0_BuildingItem_IsStock_AndGoesIntoAFitter()
        {
            var g = new GameObject("pf6 engineer"); var en = g.AddComponent<Engineer>(); Engineer.I = en; en.transform.position = Grid.ToWorld(P(-2));
            try
            {
                GameState.Stock[(int)BKind.Smelter] = 0;
                en.Add(Ore.OfKind(BKind.Smelter));
                Assert.AreEqual(1, GameState.Stock[(int)BKind.Smelter]); Assert.AreEqual(0, en.carry.Count);
                AllOpen();
                var f = Assembler.Make(P(0), 1); f.SetRecipe(Assembler.IndexOf(Ore.OfKind(BKind.Drill)));
                Assert.IsTrue(Cmds.PutFits(f, OreType.BSmelter));
                var res = Cmds.Apply(new Cmd { kind = CmdKind.Put, id = f.id, a = (int)OreType.BSmelter, b = 5, dir = (int)Via.Window });
                Assert.AreEqual(1, f.Have(OreType.BSmelter)); Assert.AreEqual(0, GameState.Stock[(int)BKind.Smelter]);
            }
            finally { Object.DestroyImmediate(g); Engineer.I = null; Players.Reset(); GameState.Stock[(int)BKind.Smelter] = 0; }
        }

        // items 1, 3, 5, 7: the cap fills, the sizes, clips from the start, the remove timings
        [Test]
        public void Items_1_3_5_7_Numbers()
        {
            Assert.AreEqual(50, Knobs.GetI("smelter_auto_ore", 0)); Assert.AreEqual(50, Knobs.GetI("smelter_auto_fuel", 0)); Assert.AreEqual(50, Knobs.GetI("heat_tap_auto_fuel", 0));
            Assert.AreEqual(22f, Knobs.Get("smelter_coal_s", 0f));
            Assert.AreEqual(3, Builder.SizeOf(BKind.Assembler)); Assert.AreEqual(3, Builder.SizeOf(BKind.Lab)); Assert.AreEqual(3, Builder.SizeOf(BKind.BigDrill));
            Assert.AreEqual(2, Builder.SizeOf(BKind.Smelter)); Assert.AreEqual(2, Builder.SizeOf(BKind.Drill));
            Assert.IsTrue(Craft.ForItem(OreType.Clip).On, "clips from the start");
            Assert.AreEqual(0.1f, Builder.HoldFor(BKind.Belt, 0), 1e-4f); Assert.AreEqual(0f, Builder.HoldFor(BKind.Belt, 3));
            Assert.AreEqual(0.3f, Builder.HoldFor(BKind.Chest, 0), 1e-4f); Assert.AreEqual(0.15f, Builder.HoldFor(BKind.Chest, 1), 1e-4f);
        }

        // review fix 1: a belt line dragged over old belts of other facings ends as the same line a drag on free ground gives
        [Test]
        public void BeltDrag_OverOldBelts_IsTheSameLine()
        {
            var g = new GameObject("pf6 engineer"); var en = g.AddComponent<Engineer>(); Engineer.I = en; en.transform.position = Grid.ToWorld(P(2, 1));
            Builder bu = null;
            try
            {
                GameState.Stock[(int)BKind.Belt] = 50;
                var path = new[] { P(0), P(3), P(3, 3) };
                int[] Drag()
                {
                    if (bu) Object.DestroyImmediate(bu.gameObject);
                    bu = Builder.Make(); bu.sel = BKind.Belt; bu.on = true; bu.dir = 1;
                    foreach (var t in path) { bu.DragBelt(t, en.transform.position); Cmds.ApplyAll(); }
                    var d = new List<int>();
                    for (int x = 0; x <= 3; x++) d.Add(Grid.At(P(x)) is BeltTile b ? b.dir : -1);
                    for (int y = 1; y <= 3; y++) d.Add(Grid.At(P(3, y)) is BeltTile b ? b.dir : -1);
                    return d.ToArray();
                }
                var free = Drag();
                CollectionAssert.AreEqual(new[] { 1, 1, 1, 0, 0, 0, 0 }, free, "free ground: east, the corner turned north, north");
                Grid.Clear(); Cmds.Reset();
                for (int x = 0; x <= 3; x++) BeltTile.Make(P(x), 2);            // old belts, all facing south
                for (int y = 1; y <= 3; y++) BeltTile.Make(P(3, y), 3);         // and west
                CollectionAssert.AreEqual(free, Drag(), "over old belts: the same line");
            }
            finally { if (bu) Object.DestroyImmediate(bu.gameObject); Builder.I = null; Object.DestroyImmediate(g); Engineer.I = null; Players.Reset(); GameState.Stock[(int)BKind.Belt] = 0; }
        }
    }
}
