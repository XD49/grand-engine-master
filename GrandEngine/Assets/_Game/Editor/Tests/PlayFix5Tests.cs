using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // M1 v2 job PF-5 "Play fixes 5" (the director, 7 Dec evening): the pack stays open with an item on the cursor, a Tap's or
    // Shaft's ghost shows its heat, belts draw above the ore tiles. Edit mode, no scene.
    public class PlayFix5Tests
    {
        const float Dt = 0.05f;
        readonly List<GameObject> objs = new List<GameObject>();
        [SetUp] public void Up() { FreshStatics.Begin(); Grid.Clear(); OrePatches.Clear(); Cmds.Reset(); Players.Reset(); Knobs.Reload(); Hud.CursorK = -1; Hud.InvOpen = false; Hud.CursorOverWorld = false; }
        [TearDown] public void Down()
        {
            foreach (var o in objs) if (o) Object.DestroyImmediate(o);
            objs.Clear(); Engineer.I = null; if (Builder.I) Object.DestroyImmediate(Builder.I.gameObject); Builder.I = null;
            In.FakeClear(); SetLeftFrame(-1); Hud.CursorK = -1; Hud.InvOpen = false; Hud.CursorOverWorld = false; Heat.OnForTest = -1;
            Grid.Clear(); OrePatches.Clear(); Cmds.Reset(); Players.Reset(); Knobs.Reload(); FreshStatics.End();
        }
        Engineer Player(Vector3 at) { var g = new GameObject("pf5 engineer"); objs.Add(g); var en = g.AddComponent<Engineer>(); Engineer.I = en; en.transform.position = at; return en; }
        static void SetLeftFrame(int f) => typeof(In).GetField("fakeLeftFrame", BindingFlags.NonPublic | BindingFlags.Static).SetValue(null, f);
        static void Click(Builder b, Engineer en) { In.FakeLeft = true; SetLeftFrame(Time.frameCount); Tick(b, en); SetLeftFrame(-1); In.FakeLeft = false; }
        static void Tick(Builder b, Engineer en) => typeof(Builder).GetMethod("CursorTick", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(b, new object[] { en, false });

        // item 1: a building on the pack's cursor over the world is its placing ghost at the mouse point; a click places one and it
        // stays on the cursor (the pack stays open); the building in hand is untouched; over the window, or a non-building: no ghost
        [Test]
        public void CursorBuilding_OverTheWorld_IsTheGhost_PlacesAndStays()
        {
            var en = Player(new Vector3(0f, 0f, -50f));
            var b = Builder.Make(); b.sel = BKind.Belt; b.on = true;
            GameState.Stock[(int)BKind.Chest] = 3;
            Hud.InvOpen = true; Hud.CursorK = Item.Of(BKind.Chest); Hud.CursorOverWorld = true;
            var at = new Vector2Int(2, -50);
            In.FakeMouseWorld = Grid.ToWorld(at);
            Tick(b, en);
            Assert.IsTrue(b.GhostShown, "the ghost shows over the world");
            Assert.AreEqual(BKind.Chest, b.GhostKind); Assert.AreEqual(at, b.GhostOrigin, "at the mouse point");
            Assert.AreEqual(BKind.Chest, b.CursorKind); Assert.AreEqual(BKind.Chest, b.Held, "the cursor's building is what is held to place");
            Assert.AreEqual(BKind.Belt, b.sel, "the building in hand is untouched"); Assert.IsTrue(b.on);
            Assert.IsFalse(Cmds.IsPending(CmdKind.Place, at), "no click, no place");
            Click(b, en);
            Assert.IsTrue(Cmds.IsPending(CmdKind.Place, at), "a left click places one");
            Assert.IsTrue(Hud.InvOpen, "the pack stays open"); Assert.AreEqual(Item.Of(BKind.Chest), Hud.CursorK, "and it stays on the cursor");
            Hud.CursorRules();
            Assert.AreEqual(Item.Of(BKind.Chest), Hud.CursorK, "stock left: still on the cursor");
            GameState.Stock[(int)BKind.Chest] = 0; Hud.CursorRules();
            Assert.AreEqual(-1, Hud.CursorK, "no stock left: off the cursor");
            // over the pack or the hotbar: no ghost (the icon)
            Cmds.Reset(); GameState.Stock[(int)BKind.Chest] = 3; Hud.CursorK = Item.Of(BKind.Chest); Hud.CursorOverWorld = false;
            Click(b, en);
            Assert.IsFalse(b.GhostShown, "over the window: no ghost"); Assert.IsFalse(Cmds.IsPending(CmdKind.Place), "and no place");
            // a non-building over the world: no ghost, a click does nothing
            Hud.CursorK = Item.OreBase + (int)OreType.Iron; Hud.CursorOverWorld = true;
            Click(b, en);
            Assert.IsFalse(b.GhostShown); Assert.IsFalse(Cmds.IsPending(CmdKind.Place)); Assert.IsNull(b.CursorKind);
        }

        // item 1: out of reach_m the ghost is refused (red) and a click places nothing; Tab / Esc (the pack closed) puts it in the hand
        [Test]
        public void CursorBuilding_OutOfReach_Refused_AndClosingPutsItInHand()
        {
            var en = Player(new Vector3(0f, 0f, -50f));
            var b = Builder.Make(); b.on = false;
            GameState.Stock[(int)BKind.Chest] = 2;
            Hud.InvOpen = true; Hud.CursorK = Item.Of(BKind.Chest); Hud.CursorOverWorld = true;
            var far = new Vector2Int(30, -50);
            In.FakeMouseWorld = Grid.ToWorld(far);
            Click(b, en);
            Assert.IsTrue(b.GhostShown); Assert.AreEqual(Tune.TooFar, b.Status, "too far");
            Assert.IsFalse(Cmds.IsPending(CmdKind.Place), "nothing placed out of reach");
            Hud.InvOpen = false; Hud.CursorRules();
            Assert.AreEqual(-1, Hud.CursorK); Assert.IsTrue(b.on, "closing the pack put it in the hand"); Assert.AreEqual(BKind.Chest, b.sel);
        }

        // item 2: a Shaft's ghost shows its own 5 x 5 cover, warm where it would join heat, cold where not; it follows the ghost and
        // rebuilds only when the ghost's tile or the heat data change. A Tap's ghost shows its tile and its link reach.
        [Test]
        public void HeatGhost_WarmOrCold_FollowsTheGhost()
        {
            Heat.OnForTest = 1; HeatView view = null;
            try
            {
                Knobs.Set("heat_ring_heat", 0f);
                int r1 = EngineCore.R + 1, area = (Heat.AreaHalf * 2 + 1) * (Heat.AreaHalf * 2 + 1);
                var tap = Tap.Place(Heat.PlaceTile(2, 6)); Assert.IsNotNull(tap);
                var near = new Vector2Int(tap.origin.x, -(r1 + 5)); // within the Tap's link reach
                var far = new Vector2Int(60, -(r1 + 40));
                view = HeatView.Make(); objs.Add(view.gameObject);
                Sim.TickBuildings(Dt, true);
                Assert.IsFalse(Heat.WouldHeat(BKind.Shaft, near), "the Tap has no coal: no heat yet");
                Assert.IsTrue(view.RefreshGhost(BKind.Shaft, near));
                Assert.IsFalse(HeatView.GhostWarm, "cold"); Assert.AreEqual(area, HeatView.GhostTiles, "its 5 x 5");
                Assert.IsFalse(view.RefreshGhost(BKind.Shaft, near), "same tile, same heat: no rebuild");
                for (int i = 0; i < 5; i++) tap.Take(OreType.Coal, tap.origin);
                Sim.TickBuildings(Dt, true);
                Assert.IsTrue(Heat.WouldHeat(BKind.Shaft, near), "coal in: it would join the Tap's heat");
                Assert.IsTrue(view.RefreshGhost(BKind.Shaft, near), "the heat started: rebuilt"); Assert.IsTrue(HeatView.GhostWarm, "warm");
                Assert.IsTrue(view.RefreshGhost(BKind.Shaft, far), "the ghost moved: rebuilt");
                Assert.IsFalse(HeatView.GhostWarm, "far from every network: cold"); Assert.AreEqual(far, HeatView.GhostAt);
                // a Shaft chain carries it: a placed Shaft next to the Tap makes a tile past the Tap's reach warm
                var s1 = GroundShaft.Make(near); Sim.TickBuildings(Dt, true);
                var past = near + new Vector2Int(0, -7);
                Assert.IsTrue(Heat.WouldHeat(BKind.Shaft, past), "linked to a Shaft on a warm network");
                s1.Wreck(); Sim.TickBuildings(Dt, true);
                Assert.IsFalse(Heat.WouldHeat(BKind.Shaft, past), "the Shaft wrecked: cold again");
                // a Tap's ghost: its tile and reach; next to the Engine it joins the ring, which makes heat when the knob is on
                Assert.IsTrue(view.RefreshGhost(BKind.Tap, Heat.PlaceTile(2, 2))); Assert.AreEqual(1, HeatView.GhostTiles);
                Knobs.Set("heat_ring_heat", 30f); Sim.TickBuildings(Dt, true);
                Assert.IsTrue(Heat.WouldHeat(BKind.Tap, Heat.PlaceTile(2, 2)), "in the ring");
                Assert.IsTrue(Heat.WouldHeat(BKind.Shaft, new Vector2Int(0, -(r1 + 2))), "a Shaft in the ring");
                Assert.IsFalse(Heat.WouldHeat(BKind.Belt, near), "only Taps and Shafts");
            }
            finally { Heat.OnForTest = -1; }
        }

        // item 2: the ghost layer shows only while a Tap's or Shaft's ghost shows (the pack's cursor too)
        [Test]
        public void HeatGhost_ShownOnlyForATapOrShaftGhost()
        {
            Heat.OnForTest = 1;
            try
            {
                var en = Player(new Vector3(0f, 0f, -(EngineCore.R + 4)));
                var b = Builder.Make(); b.on = false;
                Assert.IsFalse(HeatView.GhostWanted(out _, out _), "nothing held");
                GameState.Stock[(int)BKind.Shaft] = 2;
                Hud.InvOpen = true; Hud.CursorK = Item.Of(BKind.Shaft); Hud.CursorOverWorld = true;
                var at = new Vector2Int(1, -(EngineCore.R + 5));
                In.FakeMouseWorld = Grid.ToWorld(at);
                Tick(b, en);
                Assert.IsTrue(HeatView.GhostWanted(out var k, out var t), "a Shaft on the cursor over the world");
                Assert.AreEqual(BKind.Shaft, k); Assert.AreEqual(at, t);
                Assert.IsTrue(HeatView.Wanted(), "and the heat layer with it");
                Hud.CursorK = Item.Of(BKind.Chest); GameState.Stock[(int)BKind.Chest] = 1; Tick(b, en);
                Assert.IsFalse(HeatView.GhostWanted(out _, out _), "a chest's ghost: no heat cover");
            }
            finally { Heat.OnForTest = -1; }
        }

        // item 3: belts draw above the ore tiles: a full ore tile's top is under the belt track's top, whatever the knob says
        [Test]
        public void OreTiles_StayUnderTheBeltTrack()
        {
            Assert.Less(OrePatchView.StepHeight(3), BeltDraw.TrackTop, "a full tile under the belt");
            Assert.Less(OrePatchView.StepHeight(1), OrePatchView.StepHeight(2)); Assert.Less(OrePatchView.StepHeight(2), OrePatchView.StepHeight(3), "three looks still differ");
            Knobs.Set("ore_tile_top_m", 0.3f);
            Assert.Less(OrePatchView.StepHeight(3), BeltDraw.TrackTop, "a knob past the belt is held under it");
            Knobs.Set("ore_tile_top_m", 0.03f);
            Assert.AreEqual(0.03f, OrePatchView.StepHeight(3), 1e-5f, "the knob sets it");
        }
    }
}
