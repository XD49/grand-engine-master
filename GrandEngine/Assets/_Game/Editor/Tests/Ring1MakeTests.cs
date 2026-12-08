using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // Ring 1 pass 1, job R12: recipes appear when a material is first held; 8 pockets; the scrap pile hands out scrap, coal, clips.
    public class Ring1MakeTests
    {
        readonly List<GameObject> objs = new List<GameObject>();
        Engineer en; int clips;
        int[] stock; int cat, clp0;
        void EmptyPack() { stock = (int[])GameState.Stock.Clone(); System.Array.Clear(GameState.Stock, 0, GameState.Stock.Length); cat = GameState.Catalysts; GameState.Catalysts = 0; clp0 = Fight.Clips; Fight.Clips = 0; } // other tests leave stock and clips: 8 pockets would be full
        void RefillPack() { System.Array.Copy(stock, GameState.Stock, stock.Length); GameState.Catalysts = cat; Fight.Clips = clp0; }

        [SetUp] public void Up() { FreshStatics.Begin(); Ring1.OnForTest = 1; Craft.Reload(); Ring1Make.Reset(); Sack.Reset(); clips = Fight.Clips; EmptyPack(); }
        [TearDown] public void Down()
        {
            foreach (var o in objs) if (o) Object.DestroyImmediate(o);
            objs.Clear(); Engineer.I = null; en = null; RefillPack(); Fight.Clips = clips;
            Ring1Make.Reset(); Sack.Reset(); FreshStatics.End(); Craft.Reload();
        }
        Engineer Player(Vector3 at)
        {
            var g = new GameObject("test engineer"); objs.Add(g);
            en = g.AddComponent<Engineer>(); Engineer.I = en; en.transform.position = at;
            return en;
        }
        static Craft.Recipe Part(string id) { foreach (var r in Craft.Parts) if (r.id == id) return r; Assert.Fail("no recipe " + id); return null; }

        [Test]
        public void R12_ARecipeShowsWhenItsMaterialIsFirstHeld_ThenMakes()
        {
            Player(new Vector3(0, 0, -100));
            var pick = Part("pick"); var sledge = Part("sledge"); var heater = Part("heater_ii");
            Assert.IsFalse(pick.On, "no scrap held yet: the pick is not shown");
            Assert.IsFalse(sledge.On);
            string line = null; System.Action<string, string> was = Unlocks.Opened; Unlocks.Opened = (a, b) => line = b;
            try { for (int i = 0; i < 3; i++) en.Add(OreType.Scrap); }
            finally { Unlocks.Opened = was; }
            Assert.IsTrue(pick.On && heater.On, "scrap held: the pick and heater II show");
            StringAssert.Contains("Pick", line, "the loud line names the new recipes once");
            Assert.IsFalse(sledge.On, "the sledge waits for iron ore");
            Assert.IsTrue(Craft.CanMake(pick), "3 scrap make a pick");
            en.Add(OreType.Iron); Assert.IsTrue(sledge.On, "iron ore held: the sledge shows");
            Assert.IsTrue(Hud.InMakeList(OreType.Pick) && Hud.InMakeList(OreType.HeaterII) && Hud.InMakeList(OreType.Sledge) && Hud.InMakeList(OreType.FieldBurner), "the FIELD tab has them");

            Ring1.OnForTest = 0; Ring1Make.Reset();
            Assert.IsFalse(pick.On, "ring1_on 0: the ring 1 recipes are closed");
        }

        [Test]
        public void R12_EightPockets_SackOreIsNotInThem_ThePileHandsOutScrapCoalAndClips()
        {
            Assert.AreEqual(Knobs.GetI("ring1_pockets", 8), Pack.Cap, "ring 1 pockets");
            Player(Ring1.ScrapPos + new Vector3(10, 0, 0));
            int before = Pack.SlotsUsed();
            for (int i = 0; i < 9; i++) en.Add(OreType.Iron);
            Assert.AreEqual(before, Pack.SlotsUsed(), "sack ore takes no pocket");

            Sack.Step(); Assert.AreEqual(0, en.CountOf(OreType.Scrap), "too far from the pile");
            int c0 = Fight.Clips;
            en.transform.position = Ring1.ScrapPos; Sack.Step();
            Assert.AreEqual(Knobs.GetI("ring1_pile_scrap", 30), en.CountOf(OreType.Scrap), "the scrap goes in a pocket");
            Assert.AreEqual(1, en.CountOf(OreType.Coal), "coal goes in the sack: only 1 more fits (9 iron + 1)");
            Assert.AreEqual(Knobs.GetI("ring1_pile_coal", 8) - 1, Ring1Make.PileCoal, "the rest stays in the pile");
            Assert.AreEqual(c0 + Knobs.GetI("ring1_pile_clips", 2), Fight.Clips, "a few rounds");
        }
    }
}
