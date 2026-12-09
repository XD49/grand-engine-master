using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // Ring 1 pass 1, job R13: build circles (the base's, a field mast's) and the long belt rule.
    public class Ring1MastTests
    {
        Engineer en; int chests, belts;

        [SetUp] public void Up()
        {
            FreshStatics.Begin(); Grid.Clear(); Knobs.Reload(); Building.SleepOn = true; Ring1.OnForTest = 1;
            Cmds.Reset(); Players.Reset(); Sack.Reset(); FieldMast.Reset();
            chests = GameState.Stock[(int)BKind.Chest]; belts = GameState.Stock[(int)BKind.Belt];
            GameState.Stock[(int)BKind.Chest] = 10; GameState.Stock[(int)BKind.Belt] = 20;
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true; // ruins Destroy in edit mode
        }
        [TearDown] public void Down()
        {
            if (en) Object.DestroyImmediate(en.gameObject);
            Engineer.I = null; en = null;
            foreach (var r in Object.FindObjectsByType<Ruin>()) Object.DestroyImmediate(r.gameObject);
            Ruin.All.Clear(); Grid.Clear(); FieldMast.Reset(); Knobs.Reload(); Cmds.Reset(); Players.Reset(); Sack.Reset();
            GameState.Stock[(int)BKind.Chest] = chests; GameState.Stock[(int)BKind.Belt] = belts;
            Ring1.OnForTest = -1; FreshStatics.End();
        }
        static Vector2Int BaseTile => Grid.ToTile(BuildCircle.BaseAt);
        // stand two tiles off the tile (in reach, not on it), then place
        bool Place(BKind k, Vector2Int t, int dir = 0)
        {
            if (!en) { en = Engineer.Make(Grid.ToWorld(t)); Engineer.I = en; }
            en.transform.position = Grid.ToWorld(t + new Vector2Int(-2, 0));
            var r = Cmds.Apply(new Cmd { kind = CmdKind.Place, tile = t, dir = dir, bkind = k });
            return r.Ok && Grid.At(t) != null && Grid.At(t).kind == k;
        }

        [Test]
        public void R13_OnlyInsideABuildCircle_TheSimRefusesOutside_WithTheViewsLine()
        { Knobs.Set("ring1_place_cold", 0f); // PLAY3-3: this checks the old placing/running rule (knob 0)
            int r = Mathf.CeilToInt(BuildCircle.BaseM);
            Assert.IsTrue(Place(BKind.Chest, BaseTile + new Vector2Int(r - 2, 0)), "inside the base's circle");
            var far = BaseTile + new Vector2Int(r + 3, 0);
            Assert.IsFalse(Place(BKind.Chest, far), "outside every circle: not placed");
            Assert.AreEqual(BuildCircle.Outside, Builder.Check(BKind.Chest, far, null, en.transform.position, 0, null), "the ghost's red line says why");
            Assert.AreEqual(9, GameState.Stock[(int)BKind.Chest], "nothing spent on the refused one");
        }

        [Test]
        public void R13_AFieldMast_GivesItsOwnCircle_GoneWhenItIs_PickUpGivesItBack()
        { Knobs.Set("ring1_place_cold", 0f); // PLAY3-3: this checks the old placing/running rule (knob 0)
            Knobs.Set("ring1_place_as_building", 0); Knobs.Set("ring1_field_build_only", 0); // PLAY-2: the old N set-down and any-circle building (knobs 0)
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true; // rubble Destroy in edit mode
            var at = BaseTile + new Vector2Int(0, -80); // the field, 80 m out
            en = Engineer.Make(Grid.ToWorld(at)); Engineer.I = en;
            Assert.IsFalse(Place(BKind.Chest, at + new Vector2Int(5, 0)), "no mast yet");
            en.Add(OreType.FieldMast);
            Assert.IsNotNull(FieldMast.Press(en, at), "N sets the mast down out here (setting it down is not limited)");
            Assert.AreEqual(0, en.CountOf(OreType.FieldMast));
            int m = Mathf.FloorToInt(FieldMast.BuildM);
            Assert.IsTrue(Place(BKind.Chest, at + new Vector2Int(5, 0)), "inside the mast's circle");
            Assert.IsFalse(Place(BKind.Chest, at + new Vector2Int(m + 3, 0)), "past it");

            en.transform.position = Grid.ToWorld(at + new Vector2Int(1, 0));
            Assert.IsTrue(Cmds.Apply(new Cmd { kind = CmdKind.Remove, tile = at }).Ok, "picked up");
            Assert.AreEqual(1, en.CountOf(OreType.FieldMast), "back in the pockets, not a wall in stock");
            Assert.IsFalse(Place(BKind.Chest, at + new Vector2Int(5, 2)), "its circle went with it");

            var again = FieldMast.Press(en, at); Ruin.Break(again);
            Assert.AreEqual(FieldMast.PointNameC, Ruin.At(at).stove, "a broken mast leaves a ruin that knows it was a mast");
            Assert.IsFalse(Place(BKind.Chest, at + new Vector2Int(5, 2)), "a broken mast gives no circle");
        }

        [Test]
        public void R13_LongBelt_GoesOnFromItsOwnEnd_PastTheCircle_NothingElseDoes()
        { Knobs.Set("ring1_place_cold", 0f); // PLAY3-3: this checks the old placing/running rule (knob 0)
            int r = Mathf.CeilToInt(BuildCircle.BaseM);
            var t = BaseTile + new Vector2Int(r - 2, 0);
            for (int i = 0; i < 10; i++) Assert.IsTrue(Place(BKind.Belt, t + new Vector2Int(i, 0), 1), $"belt tile {i}: the circle moves with the end");
            var end = t + new Vector2Int(9, 0);
            Assert.IsFalse(BuildCircle.Inside(Grid.ToWorld(end)), "the run left the circle");
            Assert.AreEqual(end, Cmds.LastBeltTile(0));
            Assert.IsFalse(Place(BKind.Belt, end + new Vector2Int(2, 0), 1), "a gap is not the belt's end");
            Assert.IsFalse(Place(BKind.Chest, end + new Vector2Int(1, 0)), "only a belt goes on from the end");
            Assert.IsTrue(Place(BKind.Belt, end + new Vector2Int(0, 1), 0), "a turn at the end is fine");
        }
    }
}
