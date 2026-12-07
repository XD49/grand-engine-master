using System;
using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // M1 v2 job PF-7 "Play fixes 7" (the director's sixth play, 8 Dec). Edit mode, no scene.
    public class PlayFix7Tests
    {
        const float Dt = 0.05f;
        static readonly Vector2Int O = new Vector2Int(0, -130);
        static Vector2Int P(int x, int y = 0) => O + new Vector2Int(x, y);
        [SetUp] public void Up() { FreshStatics.Begin(); Grid.Clear(); Cmds.Reset(); Knobs.Reload(); Craft.Reload(); Assembler.Reload(); }
        [TearDown] public void Down() { Grid.Clear(); Cmds.Reset(); Knobs.Reload(); Craft.Reload(); Assembler.Reload(); FreshStatics.End(); }

        // the MAKE grid's recipes, as the pack window draws them
        static Craft.Recipe[] TileRecipes()
        {
            const BindingFlags F = BindingFlags.NonPublic | BindingFlags.Static;
            var groups = (Array)typeof(Hud).GetMethod("MakeGroups", F).Invoke(null, null);
            var fR = typeof(Hud).GetNestedType("MakeTile", BindingFlags.NonPublic).GetField("r");
            var l = new System.Collections.Generic.List<Craft.Recipe>();
            foreach (var tab in groups) foreach (IList g in (IList)tab) foreach (var t in g) { var r = (Craft.Recipe)fR.GetValue(t); if (r != null) l.Add(r); }
            return l.ToArray();
        }

        // item 4: the director could not hand craft: the tiles held recipe objects from before a Craft.Reload (a test run, domain
        // reload off), CraftAdd found no index and sent nothing. The grid now rebuilds; a stale recipe is still found by name.
        [Test]
        public void Item4_CraftByTheTile_AfterACraftReload()
        {
            var old = TileRecipes();
            Craft.Reload();
            foreach (var r in TileRecipes())
                Assert.IsTrue(Array.IndexOf(Craft.Parts, r) >= 0 || Array.IndexOf(Craft.Builds, r) >= 0, r.name + " is a live recipe");
            long sent = Cmds.Sent;
            Cmds.CraftAdd(old[0]); // an object from before the reload
            Assert.AreEqual(sent + 1, Cmds.Sent, "a stale recipe is found by name and sent, never dropped silently");
        }

        // item 1: the long arm reaches two tiles each way, over a gap, at the arm's speed; the Fitter's technology opens it
        [Test]
        public void Item1_LongArm_ReachesTwoTiles()
        {
            var src = Chest.Make(P(0)); for (int i = 0; i < 3; i++) src.Take(OreType.IronBar, src.origin);
            var arm = Inserter.MakeLong(P(2), 1);
            var dst = Chest.Make(P(4));
            Assert.AreEqual(BKind.LongArm, arm.kind);
            for (int k = 0; k < 400 && dst.CountOf(OreType.IronBar) < 3; k++) Sim.TickBuildings(Dt, false);
            Assert.AreEqual(3, dst.CountOf(OreType.IronBar), "three bars carried over the gaps");
            var r = Craft.For(BKind.LongArm);
            Assert.NotNull(r, "a recipe row");
            Assert.AreEqual("fitter", r.unlock, "unlocks with the Fitter (Factorio: Automation)");
            Assert.IsTrue(Hud.InMakeList(BKind.LongArm), "a MAKE tile");
            Assert.GreaterOrEqual(Assembler.IndexOf(Ore.OfKind(BKind.LongArm)), 0, "the Fitter can make it");
        }

        // item 2: no building on the Engineer's own tile (belts may run under him)
        [Test]
        public void Item2_NotOnTheTileYouStandOn()
        {
            var go = new GameObject("Eng"); var en = go.AddComponent<Engineer>(); Engineer.I = en;
            try
            {
                en.transform.position = Grid.ToWorld(P(0));
                GameState.Stock[(int)BKind.Chest] = 1; GameState.Stock[(int)BKind.Belt] = 1;
                var from = Grid.ToWorld(P(0));
                Assert.AreEqual(Builder.StandingHere, Builder.Check(BKind.Chest, P(0), null, from, 0, null));
                Assert.IsNull(Builder.Check(BKind.Chest, P(1), null, from, 0, null), "the next tile is fine");
                Assert.IsNull(Builder.Check(BKind.Belt, P(0), null, from, 0, null), "a belt may run under him");
            }
            finally { Engineer.I = null; UnityEngine.Object.DestroyImmediate(go); GameState.Stock[(int)BKind.Chest] = 0; GameState.Stock[(int)BKind.Belt] = 0; }
        }

        // item 6: First guns is gone; six technologies
        [Test]
        public void Item6_NoFirstGuns()
        {
            Assert.IsNull(Tech.Find("firstguns"));
            Assert.AreEqual(6, Tech.Nodes.Length);
            Assert.IsTrue(Fight.GunOn, "the Master starts armed");
        }

        // item 8: the stage 2 test start loads without errors and its machines run: the Fitter makes study packs, the Lab gets them
        [Test]
        public void Item8_Stage2_FactoryFeedsTheLab()
        {
            Heat.Reset(); Unlocks.Reset(); Tech.Done.Clear();
            try
            {
                DevStage.Stage2();
                Assert.AreEqual(2, DevStage.Built, "stage 2 was built");
                Assert.AreEqual(1, Lab.All.Count, "one Lab");
                for (int k = 0; k < 2400 && Lab.All[0].items.Count == 0; k++) Sim.TickBuildings(Dt, true);
                Assert.Greater(Lab.All[0].items.Count, 0, "a study pack reached the Lab (heat, Fitter, arms all run)");
            }
            finally { Heat.Reset(); Unlocks.Reset(); Tech.Done.Clear(); }
        }
    }
}
