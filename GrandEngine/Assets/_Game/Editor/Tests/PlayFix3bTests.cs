using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // M1 v2 job PF-3 "Play fixes 3", items 2-7 (push 2): the ghost's facing arrow, the pick as seen, R in place, the one reach
    public class PlayFix3bTests
    {
        readonly List<GameObject> objs = new List<GameObject>();
        [SetUp] public void Up() { FreshStatics.Begin(); Grid.Clear(); OrePatches.Clear(); Cmds.Reset(); Players.Reset(); Knobs.Reload(); }
        [TearDown] public void Down()
        {
            foreach (var o in objs) if (o) Object.DestroyImmediate(o);
            objs.Clear(); Engineer.I = null; if (Builder.I) Object.DestroyImmediate(Builder.I.gameObject); Builder.I = null;
            Grid.Clear(); OrePatches.Clear(); Cmds.Reset(); Players.Reset(); Knobs.Reload(); FreshStatics.End();
        }
        Engineer Player(Vector3 at) { var g = new GameObject("test engineer"); objs.Add(g); var en = g.AddComponent<Engineer>(); Engineer.I = en; en.transform.position = at; return en; }
        static void CoalPatch(int x0, int y0, int w, int h) { var p = new OrePatch(OreType.Coal, x0, y0, w, h, 300); for (int i = 0; i < p.amt.Length; i++) p.amt[i] = 300; OrePatches.All.Add(p); }

        // item 2: every building with a facing shows its arrow; a drill's arrow and plate sit on its out tile, for every facing
        [Test]
        public void Ghost_ShowsTheArrow_AndTheDrillsOutTile_EveryFacing()
        {
            Assert.IsTrue(Builder.HasFacing(BKind.Drill)); Assert.IsTrue(Builder.HasFacing(BKind.Belt)); Assert.IsTrue(Builder.HasFacing(BKind.BurnerArm)); Assert.IsFalse(Builder.HasFacing(BKind.Smelter)); // PF-6 item 2: no out mouth, no arrow
            Assert.IsFalse(Builder.HasFacing(BKind.Chest)); Assert.IsFalse(Builder.HasFacing(BKind.Shaft));
            var b = Builder.Make(); b.sel = BKind.Drill;
            var show = typeof(Builder).GetMethod("ShowGhost", BindingFlags.NonPublic | BindingFlags.Instance);
            var ghost = (Transform)typeof(Builder).GetField("ghost", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(b);
            var origin = new Vector2Int(10, -50);
            for (int d = 0; d < 4; d++)
            {
                b.dir = d; show.Invoke(b, new object[] { origin, true, false });
                var arrow = ghost.Find("GhostArrow"); var plate = ghost.Find("GhostOut");
                Assert.IsTrue(arrow.gameObject.activeSelf && plate.gameObject.activeSelf, "the drill shows its arrow and out plate");
                var want = BurnerDrill.Make(origin, d).OutTile; Grid.Clear();
                Assert.AreEqual(want, Grid.ToTile(plate.position), $"facing {d}: the plate is on the out tile");
                Assert.AreEqual(want, Grid.ToTile(arrow.position), $"facing {d}: the arrow points into the out tile");
            }
            b.sel = BKind.Chest; show.Invoke(b, new object[] { origin, true, false });
            Assert.IsFalse(ghost.Find("GhostArrow").gameObject.activeSelf, "no facing, no arrow");
            Assert.IsFalse(ghost.Find("GhostOut").gameObject.activeSelf);
        }

        // item 3: a ray at 45 degrees that meets the ground behind a building, passing through it below its top, picks the building
        [Test]
        public void Pick_TheWholeBuildingAsSeen_NotOnlyItsBaseTile()
        {
            var dir = new Vector3(0f, -1f, 1f).normalized;
            var ray = new Ray(new Vector3(0f, 0f, 2f) - dir * 14f, dir); // meets the ground at tile (0,2), over tiles (0,0) and (0,1)
            Assert.IsNull(Pick.Along(ray, out var g), "nothing there");
            Assert.AreEqual(new Vector2Int(0, 2), Grid.ToTile(g));
            var c = Chest.Make(new Vector2Int(0, 1)); // its top (aim_building_top_m with no view, 1.6) stands in the ray's way
            Assert.AreSame(c, Pick.Along(ray, out g), "the building as seen, though the mouse's ground tile is behind it");
            Assert.AreEqual(new Vector2Int(0, 2), Grid.ToTile(g), "placing still uses the ground tile");
        }

        // PF-3 review: a plain belt has no view (BeltDraw draws it flat); the pick uses its real height, so a 45 degree ray over a belt
        // picks the tile behind, not the belt in front
        [Test]
        public void Pick_AFlatBelt_DoesNotCatchTheRayOverIt()
        {
            var dir = new Vector3(0f, -1f, 1f).normalized;
            var ray = new Ray(new Vector3(0f, 0f, 2f) - dir * 14f, dir);
            BeltTile.Make(new Vector2Int(0, 1), 0);
            Assert.AreEqual(BeltDraw.Top, Pick.Top(Grid.At(new Vector2Int(0, 1))), 1e-4f);
            Assert.IsNull(Pick.Along(ray, out var g), "the ray passes over the belt at 0.5 m or more");
            var front = BeltTile.Make(new Vector2Int(0, 2), 0);
            Assert.AreSame(front, Pick.Along(ray, out g), "the belt under the mouse's ground tile is picked");
        }

        // item 4: R turns a placed building in place by hand: the drill keeps its held coal, its out tile moves; out of reach refused
        [Test]
        public void Rotate_InPlace_KeepsContents_RefusedOutOfReach()
        {
            CoalPatch(0, -60, 2, 2);
            var d = BurnerDrill.Make(new Vector2Int(0, -60), 0);
            d.outType = OreType.Coal; d.outN = 7; d.Take(OreType.Coal, d.origin);
            var out0 = d.OutTile;
            var en = Player(new Vector3(4f, 0f, -60f));
            Assert.IsTrue(d.CanRotate, "a burner drill turns");
            var r = Cmds.Apply(new Cmd { kind = CmdKind.Rotate, tile = d.origin + Vector2Int.one, dir = -1 }); // any of its tiles
            Assert.IsTrue(r.Ok, r.why);
            Assert.AreEqual(1, d.dir); Assert.AreNotEqual(out0, d.OutTile, "the out tile moves");
            Assert.AreEqual(7, d.outN, "held coal kept"); Assert.AreEqual(1, d.fuelN, "fuel kept");
            en.transform.position = new Vector3(30f, 0f, -60f);
            r = Cmds.Apply(new Cmd { kind = CmdKind.Rotate, tile = d.origin, dir = -1 });
            Assert.IsFalse(r.Ok); Assert.AreEqual(Tune.TooFar, r.why); Assert.AreEqual(1, d.dir);
            Assert.IsTrue(Cmds.Apply(new Cmd { kind = CmdKind.Rotate, tile = d.origin, dir = 3, b = 1 }).Ok == false, "a drag's belt turn is not a hand turn (needs the last belt)");
        }

        // item 5 + 6: one reach (reach_m 10) for build, mine, open, pick up; the short line is "Too far"
        [Test]
        public void OneReach_10_ForBuildMineOpenPickUp()
        {
            Assert.AreEqual(10f, Knobs.Get("reach_m", -1f)); Assert.AreEqual(10f, Tune.Reach); Assert.AreEqual(10f, HandMine.Reach);
            var me = new Vector3(0f, 0f, -80f); var en = Player(me);
            int was = GameState.Stock[(int)BKind.Chest]; GameState.Stock[(int)BKind.Chest] = 5;
            try
            {
                Assert.IsNull(Builder.Check(BKind.Chest, new Vector2Int(9, -80), null, me, 0, null), "build at 9 m");
                Assert.AreEqual(Tune.TooFar, Builder.Check(BKind.Chest, new Vector2Int(11, -80), null, me, 0, null), "build at 11 m");
            }
            finally { GameState.Stock[(int)BKind.Chest] = was; }
            // mine (the build view's right mouse sends the same command as third person): an ore tile 9 m off
            CoalPatch(9, -80, 1, 1); CoalPatch(11, -79, 1, 1);
            Assert.IsTrue(Cmds.Apply(new Cmd { kind = CmdKind.Mine, tile = new Vector2Int(9, -80), a = 1 }).Ok, "mine at 9 m (was 4)");
            Players.Reset();
            var far = Cmds.Apply(new Cmd { kind = CmdKind.Mine, tile = new Vector2Int(11, -79), a = 1 });
            Assert.IsFalse(far.Ok); Assert.AreEqual(Tune.TooFar, far.why);
            // open and pick up: a 2 x 2 drill counts to its nearest edge
            var c = Chest.Make(new Vector2Int(-9, -80));
            Assert.IsTrue(Cmds.InReachOf(c, me), "a window at 9 m");
            var c2 = Chest.Make(new Vector2Int(-12, -80));
            Assert.IsFalse(Cmds.InReachOf(c2, me));
            var rm = Cmds.Apply(new Cmd { kind = CmdKind.Remove, tile = c2.origin });
            Assert.IsFalse(rm.Ok); Assert.AreEqual(Tune.TooFar, rm.why);
            Assert.IsTrue(Cmds.Apply(new Cmd { kind = CmdKind.Remove, tile = c.origin }).Ok, "pick up at 9 m");
        }

        // item 9 (Lead call, as Factorio): your own shots never hurt your own buildings. The gun never damaged buildings (only
        // raiders, nests and dummies take damage); now a building's boxes no longer stop the round either: it goes on to what is behind
        [Test]
        public void OwnShots_PassThroughOurBuildings_ToWhatIsBehind()
        {
            var wall = GameObject.CreatePrimitive(PrimitiveType.Cube); objs.Add(wall); wall.transform.position = new Vector3(0, 1, -300);
            wall.AddComponent<ShaftView>(); // anything under a View is one of our buildings
            var behind = GameObject.CreatePrimitive(PrimitiveType.Cube); objs.Add(behind); behind.transform.position = new Vector3(0, 1, -305);
            Physics.SyncTransforms();
            Assert.IsTrue(Fight.ShotRay(new Vector3(0, 1, -295), Vector3.back, 50f, out var hit), "the round hits what stands behind");
            Assert.AreSame(behind.GetComponent<Collider>(), hit.collider, "not our building in front");
            Assert.IsTrue(Physics.Raycast(new Vector3(0, 1, -295), Vector3.back, out var plain, 50f) && plain.collider.gameObject == wall, "(the building is in the way)");
            Object.DestroyImmediate(behind); Physics.SyncTransforms();
            Assert.IsFalse(Fight.ShotRay(new Vector3(0, 1, -295), Vector3.back, 50f, out _), "nothing behind: no hit (the building is never hit)");
        }

        [Test] // PF-3 review: a shot across a long row of our buildings (a belt line, a wall row) still hits the raider behind it
        public void OwnShots_Through30Buildings_StillHitTheTarget()
        {
            for (int i = 0; i < 30; i++)
            {
                var b = GameObject.CreatePrimitive(PrimitiveType.Cube); objs.Add(b); b.transform.position = new Vector3(0, 1, -400 - i * 1.0f);
                b.AddComponent<ShaftView>();
            }
            var target = GameObject.CreatePrimitive(PrimitiveType.Cube); objs.Add(target); target.transform.position = new Vector3(0, 1, -440);
            Physics.SyncTransforms();
            Assert.IsTrue(Fight.ShotRay(new Vector3(0, 1, -395), Vector3.back, 80f, out var hit), "the round reaches the target");
            Assert.AreSame(target.GetComponent<Collider>(), hit.collider);
            Assert.AreEqual(44.5f, hit.distance, 0.05f, "the distance is from the muzzle (for the falloff)");
        }
    }
}