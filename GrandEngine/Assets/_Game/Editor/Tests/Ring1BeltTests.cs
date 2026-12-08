using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // Ring 1 pass 1, job R7: many drills on the field, slow belts paid per tile (mechanics sheet sections 9 and 10).
    public class Ring1BeltTests
    {
        const float Dt = 0.05f;
        Engineer en; int beltStock;

        [SetUp] public void Up()
        {
            FreshStatics.Begin(); Grid.Clear(); OrePatches.Clear(); Knobs.Reload(); Building.SleepOn = true; Ring1.OnForTest = 1;
            Knobs.Set("ring1_build_circle", 0); // R13 has its own tests; these test far from the base
            Cmds.Reset(); Players.Reset(); Sack.Reset(); Sledge.Reset(); Heat.Points.Clear(); Hopper.All.Clear(); Hopper.I = null;
            beltStock = GameState.Stock[(int)BKind.Belt];
        }
        [TearDown] public void Down()
        {
            if (en) Object.DestroyImmediate(en.gameObject);
            Engineer.I = null; en = null; GameState.Stock[(int)BKind.Belt] = beltStock;
            Grid.Clear(); OrePatches.Clear(); Knobs.Reload(); Cmds.Reset(); Players.Reset(); Sack.Reset(); Sledge.Reset(); Heat.Points.Clear();
            Hopper.All.Clear(); Hopper.I = null; Ring1.OnForTest = -1;
            FreshStatics.End();
        }
        static void Run(float s) { int n = Mathf.RoundToInt(s / Dt); for (int i = 0; i < n; i++) Sim.TickBuildings(Dt, false); }
        static bool Place(Vector2Int t) { Cmds.Send(new Cmd { kind = CmdKind.Place, tile = t, dir = 0, bkind = BKind.Belt }); Cmds.ApplyAll(); return Grid.At(t) is BeltTile; }
        int Iron => en.CountOf(OreType.Iron);

        [Test]
        public void R7_BeltTile_StockFirst_Then4IronFromSackThenSledge_CantPayNotLaid_PickUpGivesBeltBack()
        {
            var t = new Vector2Int(10, 10);
            en = Engineer.Make(Grid.ToWorld(t + new Vector2Int(2, 0))); Engineer.I = en;
            GameState.Stock[(int)BKind.Belt] = 1;
            for (int i = 0; i < 9; i++) en.Add(OreType.Iron);
            en.Add(OreType.Coal); en.Add(OreType.Coal);
            Assert.AreEqual(Ring1Belt.Cost, 2, "2 ore a tile (knob ring1_belt_ore, job 2b)");
            Knobs.Set("ring1_belt_ore", 4f); // the walk below is written at 4 a tile
            Assert.AreEqual(3, Ring1Belt.Tiles(en, 0), "1 belt in stock + 9 ore = 3 tiles");

            Assert.IsTrue(Place(t), "tile 1 laid"); Assert.AreEqual(0, GameState.Stock[(int)BKind.Belt], "the belt in stock goes first"); Assert.AreEqual(9, Iron, "no ore for it");
            Assert.IsTrue(Place(t + Vector2Int.up), "tile 2 laid"); Assert.AreEqual(5, Iron, "4 iron ore paid");
            Assert.IsTrue(Place(t + Vector2Int.up * 2), "tile 3 laid"); Assert.AreEqual(1, Iron, "4 more");
            Assert.IsFalse(Place(t + Vector2Int.up * 3), "1 ore left: a tile you cannot pay for is not laid");
            Assert.AreEqual(1, Iron, "nothing taken for it"); Assert.AreEqual(2, en.CountOf(OreType.Coal), "coal never pays");
            Assert.IsNotNull(Builder.Check(BKind.Belt, t + Vector2Int.up * 3, null, en.transform.position, 0, null), "the ghost says it cannot be paid");

            var s = new Sledge.Sled { pos = en.transform.position, hookedBy = 0 }; Sledge.All.Add(s);
            for (int i = 0; i < 5; i++) s.load.Add(OreType.Iron);
            Assert.IsTrue(Place(t + Vector2Int.up * 3), "a towed sledge pays the rest");
            Assert.AreEqual(0, Iron, "the sack first"); Assert.AreEqual(2, s.load.Count, "then 3 from the sledge");

            Cmds.Send(new Cmd { kind = CmdKind.Remove, tile = t }); Cmds.ApplyAll();
            Assert.IsNull(Grid.At(t), "picked up");
            Assert.AreEqual(1, GameState.Stock[(int)BKind.Belt], "picking a tile up gives the belt back");
            Assert.AreEqual(0, Iron, "and no ore (Lead call)");
            Assert.IsTrue(Place(t), "the belt back in stock lays a tile for free"); Assert.AreEqual(2, s.load.Count);
        }

        [Test]
        public void R7_Ring1Belts_RunAtHalfSpeed()
        {
            float full = Knobs.Get("belt_speed", 1.875f) * Tech.BeltMult;
            Assert.AreEqual(full * 0.5f, BeltTile.Speed, 1e-4f, "half of today's belt");
            float Cross(int tiles)
            {
                Grid.Clear();
                var a = new Vector2Int(30, 30);
                for (int i = 0; i < tiles; i++) BeltTile.Make(a + Vector2Int.up * i, 0);
                var box = Chest.Make(a + Vector2Int.up * tiles);
                var first = (BeltTile)Grid.At(a); first.Take(OreType.Iron, a + Vector2Int.down); first.Touch();
                float tt = 0f; while (box.items.Count == 0 && tt < 60f) { Sim.TickBuildings(Dt, false); tt += Dt; }
                return tt;
            }
            float slow = Cross(10);
            Knobs.Set("ring1_belt_speed_mult", 1f); float fast = Cross(10); // today's speed, still under ring 1 (a belt end hands into the chest)
            Ring1.OnForTest = 0; Assert.AreEqual(full, BeltTile.Speed, 1e-4f, "off ring 1: today's speed");
            Assert.AreEqual(2f, slow / fast, 0.25f, $"an ore takes twice as long over 10 tiles ({slow:F2}s vs {fast:F2}s)");
        }

        [Test]
        public void R7_FourDrillsOnTheField_OneBelt_Hopper_BeltIntoTheSmelter_AndTheDrillRate()
        {
            var p = new OrePatch(OreType.Iron, 10, 0, 2, 8, 300); for (int i = 0; i < p.amt.Length; i++) p.amt[i] = 300; OrePatches.All.Add(p);
            var drills = new BurnerDrill[4];
            for (int i = 0; i < 4; i++) { drills[i] = BurnerDrill.Make(new Vector2Int(10, i * 2), 3); for (int c = 0; c < 10; c++) drills[i].Take(OreType.Coal, drills[i].origin); }
            Assert.AreEqual(new Vector2Int(9, 0), drills[0].OutTile, "facing west: out at the belt");
            for (int y = 0; y <= 10; y++) BeltTile.Make(new Vector2Int(9, y), 0);
            var hop = Hopper.Make(new Vector2Int(9, 11), 0);
            BeltTile.Make(new Vector2Int(9, 12), 0); BeltTile.Make(new Vector2Int(9, 13), 0);
            var sm = Smelter.Make(new Vector2Int(9, 14), 0);
            for (int c = 0; c < 10; c++) sm.Take(OreType.Coal, new Vector2Int(9, 13));
            foreach (var d in drills) d.Touch();

            int mined0 = Telemetry.DrillMined;
            Run(40f);
            int mined = Telemetry.DrillMined - mined0;
            Assert.AreEqual(4 * 40f * Knobs.Get("bdrill_ore_per_s", 0.25f), mined, 4f, "each drill mines at bdrill_ore_per_s (about 10 in 40 s each)");
            Assert.Greater(hop.items.Count + sm.oreN + sm.outN, 10, "the ore rides the belt into the hopper, and on into the smelter");
            Assert.IsTrue(sm.oreN > 0 || sm.outN > 0, "the hopper's belt feeds the smelter");
        }
    }
}
