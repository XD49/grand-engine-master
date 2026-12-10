using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // TUNE-1 (the director's office play, 12-09): nothing moves between you and the world on nearness alone (ring1_auto_take 0),
    // one E press starts it; and the cold bites (ring1_warm_s 60, ring1_warm_heater_s 90).
    public class Tune1Tests
    {
        Engineer en;
        static readonly Vector2Int T = new Vector2Int(0, -90);

        [SetUp] public void Up() { Grid.Clear(); FreshStatics.Begin(); Ring1.OnForTest = 1; Ring1Take.AutoForTest = 0; Ring1Take.DropFrame = -1; Cmds.Reset(); Players.Reset(); Sack.Reset(); Sledge.Reset(); Hopper.I = null; }
        [TearDown] public void Down()
        {
            if (en) Object.DestroyImmediate(en.gameObject);
            Engineer.I = null; en = null; Hopper.I = null;
            Quick.HeldItem = Item.None; Quick.HeldN = 0; Storm.Left = 0f;
            Grid.Clear(); Cmds.Reset(); Players.Reset(); Sack.Reset(); Sledge.Reset(); FreshStatics.End(); Knobs.Reload();
        }

        [Test]
        public void ShipsWithNothingAutomatic_AndTheColderMeter()
        {
            Knobs.Reload(); Ring1Take.AutoForTest = -1;
            Assert.IsFalse(Ring1Take.Auto, "ring1_auto_take ships 0");
            Assert.AreEqual(1.5f, WarmthMeter.DrainK, 1e-4f, "the meter runs down 1.5 a second");
            Assert.AreEqual(60f, WarmthMeter.FullS / WarmthMeter.DrainK, 1e-3f, "bare: 90 s -> 60 s in the open");
            Assert.AreEqual(90f, WarmthMeter.HeaterS / WarmthMeter.DrainK, 1e-3f, "heater II: 150 s -> 90 s (what the bare meter was)");
            Knobs.Set("ring1_auto_take", 1f); Assert.IsTrue(Ring1Take.Auto, "1 = the old way");
            Assert.IsTrue(Ring1Take.Go(Ring1Take.What.Hopper));
        }

        [Test]
        public void DroppedLoot_WalkingOverTakesNothing_EPicksItUp()
        {
            en = Engineer.Make(new Vector3(0f, 0f, 40f)); Engineer.I = en;
            int had = en.CountOf(OreType.Scrap);
            Sack.Leave(en.transform.position, OreType.Scrap, 2);
            Sack.Step(); Sack.Step();
            Assert.AreEqual(had, en.CountOf(OreType.Scrap), "walking over it is not enough"); Assert.AreEqual(1, Sack.Drops.Count);
            Assert.AreEqual(Ring1Take.What.Drop, Ring1Take.Offer(en)); Assert.AreEqual("E: Pick up", Ring1Take.Hint(Ring1Take.What.Drop, en));
            Ring1Take.Ask(en, Ring1Take.Offer(en));
            Sack.Step();
            Assert.AreEqual(had + 2, en.CountOf(OreType.Scrap), "E: picked up"); Assert.AreEqual(0, Sack.Drops.Count);
            Sack.Step(); Assert.AreEqual(Ring1Take.What.None, Ring1Take.Asked, "nothing left: the ask ends");
        }

        [Test]
        public void Hopper_StandingByItTakesNothing_EEmptiesTheSack_WalkingOffEndsIt()
        {
            var h = Hopper.Make(T, 0);
            en = Engineer.Make(Grid.ToWorld(T) + new Vector3(0f, 0f, -1.5f));
            for (int i = 0; i < 5; i++) en.Add(OreType.Iron);
            Hopper.StepSack(en, 2f); Hopper.StepSack(en, 2f);
            Assert.AreEqual(0, h.items.Count, "standing by it is not enough");
            Assert.AreEqual(Ring1Take.What.Hopper, Ring1Take.Offer(en));
            Ring1Take.Ask(en, Ring1Take.What.Hopper);
            Ring1Take.Step(en); Hopper.StepSack(en, 1.1f);
            Assert.AreEqual(5, h.items.Count, "E: the sack's ore goes in at the old pace");

            en.Add(OreType.Iron); Ring1Take.Ask(en, Ring1Take.What.Hopper);
            en.transform.position += new Vector3(0f, 0f, -0.5f); Ring1Take.Step(en);
            Assert.AreEqual(Ring1Take.What.Hopper, Ring1Take.Asked, "a small step keeps it going");
            en.transform.position += new Vector3(3f, 0f, 0f); Ring1Take.Step(en);
            Assert.AreEqual(Ring1Take.What.None, Ring1Take.Asked, "walked off: it ends");
        }

        [Test]
        public void Stove_FeedsOnlyAfterE()
        {
            var b = FieldBurner.Make(T);
            en = Engineer.Make(Grid.ToWorld(T) + new Vector3(0f, 0f, -1.5f));
            en.Add(OreType.Coal); en.Add(OreType.Coal);
            int c0 = b.Coal;
            Stove.StepSack(en, 1f); Stove.StepSack(en, 1f);
            Assert.AreEqual(c0, b.Coal, "standing by it is not enough"); Assert.AreEqual(2, en.CountOf(OreType.Coal));
            Assert.AreEqual(Ring1Take.What.Stove, Ring1Take.Offer(en));
            StringAssert.StartsWith("E: Feed", Ring1Take.Hint(Ring1Take.What.Stove, en));
            Ring1Take.Ask(en, Ring1Take.What.Stove);
            Stove.StepSack(en, 1f); Stove.StepSack(en, 1f);
            Assert.AreEqual(0, en.CountOf(OreType.Coal), "E: it takes the sack's coal");
        }

        [Test]
        public void G_DropsTheHeldStackInFront_EPicksItUp()
        {
            en = Engineer.Make(new Vector3(0f, 0f, 40f)); Engineer.I = en;
            for (int i = 0; i < 3; i++) en.Add(OreType.Iron);
            Assert.IsFalse(Ring1Take.DropKey, "nothing in hand: G is the tree's");
            Quick.HeldItem = Item.Of(OreType.Iron); Quick.HeldN = 0;
            Assert.IsTrue(Ring1Take.DropKey);
            Assert.AreEqual(3, Ring1Take.DropHeld(en)); Assert.AreEqual(0, en.CountOf(OreType.Iron));
            Assert.AreEqual(1, Sack.Drops.Count); Assert.AreEqual(3, Sack.Drops[0].ore.Count);
            Assert.AreEqual(Ring1Take.What.None, Ring1Take.Offer(en), "it lies out of reach in front of you");
            en.transform.position = Sack.Drops[0].pos;
            Ring1Take.Ask(en, Ring1Take.Offer(en)); Sack.Step();
            Assert.AreEqual(3, en.CountOf(OreType.Iron), "E picks it up again");
        }

        [Test]
        public void Blizzard_HidesThePlaceMarkers()
        {
            Knobs.Set("ring1_storm_on", 1f);
            Storm.Left = 0f; Assert.IsFalse(Storm.HudBlind, "no storm: everything shows");
            Storm.Left = 30f; Assert.IsTrue(Storm.HudBlind, "a blizzard: the place markers go");
            Knobs.Set("ring1_blizzard_hud_blind", 0f); Assert.IsFalse(Storm.HudBlind, "the knob at 0: as before");
        }

        [Test]
        public void Sledge_FillsOnlyAfterE_AndTipsOnlyAfterEAtTheHopper()
        {
            en = Engineer.Make(new Vector3(0f, 0f, 40f)); Engineer.I = en;
            en.Add(OreType.Sledge); var s = Sledge.Press(en);
            for (int i = 0; i < 3; i++) en.Add(OreType.Iron);
            for (int i = 0; i < 30; i++) Sledge.Step(en, 0.1f);
            Assert.AreEqual(0, s.load.Count, "standing by it is not enough");
            Assert.AreEqual(Ring1Take.What.Sledge, Ring1Take.Offer(en));
            Ring1Take.Ask(en, Ring1Take.What.Sledge);
            for (int i = 0; i < 70; i++) { Ring1Take.Step(en); Sledge.Step(en, 0.1f); }
            Assert.AreEqual(3, s.load.Count, "E: the ore goes on at the old pace");

            var h = Hopper.Make(Grid.ToTile(s.pos) + new Vector2Int(2, 0), 0);
            for (int i = 0; i < 60; i++) Sledge.Step(en, 0.1f);
            Assert.AreEqual(0, h.items.Count, "parked by the hopper is not enough");
            Assert.IsTrue(Sledge.TipReady(h));
        }
    }
}
