using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // Ring 1 pass 1, job R3: hold 3 s for one ore, the sack holds 10, the death drop and picking it up again.
    public class SackTests
    {
        readonly List<GameObject> objs = new List<GameObject>();
        Engineer en;
        int[] stock; int cat, clp0;
        void EmptyPack() { stock = (int[])GameState.Stock.Clone(); System.Array.Clear(GameState.Stock, 0, GameState.Stock.Length); cat = GameState.Catalysts; GameState.Catalysts = 0; clp0 = Fight.Clips; Fight.Clips = 0; } // other tests leave stock and clips: 8 pockets would be full
        void RefillPack() { System.Array.Copy(stock, GameState.Stock, stock.Length); GameState.Catalysts = cat; Fight.Clips = clp0; }

        [SetUp] public void Up() { FreshStatics.Begin(); Ring1.OnForTest = 1; Grid.Clear(); Cmds.Reset(); Players.Reset(); OrePatches.Clear(); Sack.Reset(); EmptyPack(); }
        [TearDown] public void Down()
        {
            foreach (var o in objs) if (o) Object.DestroyImmediate(o);
            objs.Clear(); Engineer.I = null; en = null; RefillPack();
            Grid.Clear(); Cmds.Reset(); Players.Reset(); OrePatches.Clear(); Sack.Reset();
            FreshStatics.End();
        }
        Engineer Player(Vector3 at)
        {
            var g = new GameObject("test engineer"); objs.Add(g);
            en = g.AddComponent<Engineer>(); Engineer.I = en; en.transform.position = at;
            return en;
        }
        static void Patch(OreType t, Vector2Int at)
        {
            var p = new OrePatch(t, at.x, at.y, 1, 1, 300); p.amt[0] = 300; OrePatches.All.Add(p);
        }

        [Test]
        public void R3_OneOreEveryThreeSeconds_NoRhythm_SackStopsAtTen()
        {
            Assert.AreEqual(1f / Knobs.Get("ring1_mine_s", 3f), HandMine.Rate, 1e-4f, "ring1_mine_s for one ore");
            Assert.IsFalse(HandMine.Rhythm, "the old rhythm mining is off in ring 1");
            var t = new Vector2Int(5, -100);
            Patch(OreType.Coal, t); Player(Grid.ToWorld(t));
            bool was = Sim.RunsProgress; Sim.RunsProgress = false;
            int got = 0;
            try
            {
                int steps = Mathf.RoundToInt(12f / Sim.Dt);
                for (int i = 0; i < steps; i++) { if (Cmds.Apply(new Cmd { kind = CmdKind.Mine, tile = t, a = 1 }).Ok) got++; Sim.Step(); }
                Assert.AreEqual(4, got, 1, "about 4 ore in 12 s (one ready at the start)");

                for (int i = Sack.Count(en); i < Sack.Cap; i++) en.Add(OreType.Iron);
                Assert.AreEqual(Sack.Cap, Sack.Count(en)); Assert.AreEqual(0, Pack.Room(OreType.Coal), "a full sack takes no more ore");
                for (int i = 0; i < Mathf.RoundToInt(4f / Sim.Dt); i++) Sim.Step();
                var r = Cmds.Apply(new Cmd { kind = CmdKind.Mine, tile = t, a = 1 });
                Assert.IsFalse(r.Ok, "mining stops when the sack is full");
                Assert.Greater(Pack.Room(OreType.IronBar), 0, "plates are not sack ore");
            }
            finally { Sim.RunsProgress = was; }
        }

        [Test]
        public void R3_DropLeavesTheSackWhereYouFell_WalkingOverItTakesBackWhatFits()
        {
            Player(new Vector3(0, 0, -100));
            for (int i = 0; i < 7; i++) en.Add(OreType.Iron);
            en.Add(OreType.IronBar);
            var d = Sack.Drop(0, new Vector3(3, 0, -100));
            Assert.IsNotNull(d); Assert.AreEqual(7, d.ore.Count, "the whole sack is left");
            Assert.AreEqual(0, Sack.Count(en)); Assert.AreEqual(1, en.CountOf(OreType.IronBar), "only sack ore is dropped");
            Assert.IsNull(Sack.Drop(0, Vector3.zero), "an empty sack leaves nothing");

            for (int i = 0; i < 5; i++) en.Add(OreType.Coal); // mined 5 more meanwhile: only 5 fit
            Sack.Step(); Assert.AreEqual(1, Sack.Drops.Count, "too far to pick up");
            en.transform.position = new Vector3(3, 0, -100); Sack.Step();
            Assert.AreEqual(Sack.Cap, Sack.Count(en)); Assert.AreEqual(2, d.ore.Count, "what did not fit stays on the ground");
            en.RemoveAt(en.carry.LastIndexOf(OreType.Coal)); en.RemoveAt(en.carry.LastIndexOf(OreType.Coal)); Sack.Step();
            Assert.AreEqual(0, Sack.Drops.Count, "emptied: the sack is gone");
        }
    }
}
