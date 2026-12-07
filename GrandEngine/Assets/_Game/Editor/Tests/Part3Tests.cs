using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // M1 v2 job C1-3 part 3 "scale": the local line rebuild, instanced belt tiles, the central view pass, item distance tiers,
    // the fog knob and the build camera's tilt presets. Edit mode, no scene: ViewCull is set by hand (SetForTest) or off.
    public class Part3Tests
    {
        static readonly Vector2Int O = new Vector2Int(0, -80);
        const float Dt = 0.05f;
        readonly List<GameObject> objs = new List<GameObject>();

        [SetUp] public void Up() { FreshStatics.Begin(); Grid.Clear(); BeltDraw.Clear(); ViewCull.Off(); Building.SleepOn = false; }
        [TearDown] public void Down()
        {
            foreach (var o in objs) if (o) Object.DestroyImmediate(o);
            objs.Clear();
            Grid.Clear(); BeltDraw.Clear(); ViewCull.Off(); Knobs.Reload(); Building.SleepOn = true; BeltTile.LaneIn = -1;
            IsoCamera.Mode = ViewMode.Third;
            FreshStatics.End();
        }

        static Vector2Int P(int x, int y) => O + new Vector2Int(x, y);
        static BeltTile Belt(int x, int y, int dir) => BeltTile.Make(P(x, y), dir);
        static List<BeltTile> Row(int x0, int y, int n, int dir = 1) { var r = new List<BeltTile>(); for (int i = 0; i < n; i++) r.Add(Belt(x0 + i, y, dir)); return r; }
        static void Feed(BeltTile b, OreType o, int lane)
        {
            var back = b.origin - Grid.Dirs[b.dir];
            BeltTile.LaneIn = lane;
            if (b.CanTake(o, back)) b.Take(o, back);
            BeltTile.LaneIn = -1;
        }
        // every line as its tiles in order, sorted: two rebuilds that made the same lines give the same string
        static string Sig()
        {
            var s = new List<string>();
            foreach (var l in Belts.Lines)
            {
                var t = new List<string>();
                foreach (var c in l.tiles) t.Add(c.origin.ToString());
                s.Add(string.Join(">", t));
            }
            s.Sort();
            return string.Join("|", s);
        }
        static string FullSig() { Belts.Dirty(); Belts.Ensure(); return Sig(); }

        [Test]
        public void PlacingOrRemovingABelt_RebuildsOnlyTheLinesItTouches()
        {
            var a = Row(0, 0, 10);
            var far = Row(0, 20, 10);
            Belts.Ensure();
            Assert.IsTrue(Belts.LastWasFull, "a new world: the whole map once");
            for (int k = 0; k < 6; k++) { Feed(a[0], OreType.Iron, 0); Sim.TickBuildings(Dt * 8, false); }
            int itemsA = a[0].line.Count;
            Assert.Greater(itemsA, 0);
            var farLine = far[0].line;
            int fb = Belts.Fallbacks;

            // add one at the end: only line a is chained again, the far line is the same object
            var n = Belt(10, 0, 1);
            Belts.Ensure();
            Assert.IsFalse(Belts.LastWasFull, "a placed belt: local");
            Assert.LessOrEqual(Belts.LastRebuildTiles, 11, "only the touched line's tiles");
            Assert.AreSame(farLine, far[0].line, "a line far away is untouched");
            Assert.AreSame(a[0].line, n.line, "the new belt joins the line it extends");
            Assert.AreEqual(itemsA, a[0].line.Count, "the items stay on");

            // a side feed: its own line, ending on a's side
            var side = Belt(5, 1, 2);
            Belts.Ensure();
            Assert.IsFalse(Belts.LastWasFull);
            Assert.AreNotSame(side.line, a[5].line, "a side-load is not a join");

            // take one out of the middle: two lines
            Grid.Remove(a[3]);
            Belts.Ensure();
            Assert.IsFalse(Belts.LastWasFull, "a removed belt: local");
            Assert.AreNotSame(a[0].line, a[4].line, "cut in two");
            Assert.AreSame(farLine, far[0].line);

            // turn one: a corner
            a[7].TurnTo(0);
            Belts.Ensure();
            Assert.IsFalse(Belts.LastWasFull, "a turned belt: local");

            // wreck and repair one
            a[1].Wreck(); Belts.Ensure(); Assert.IsFalse(Belts.LastWasFull, "a wreck: local");
            Assert.IsNull(a[1].line, "a wreck is in no line");
            a[1].Repair(); Belts.Ensure(); Assert.IsFalse(Belts.LastWasFull, "a repair: local");
            Assert.AreSame(a[0].line, a[2].line, "repaired: joined again");

            Assert.AreEqual(fb, Belts.Fallbacks, "no local rebuild fell back to the whole map");
            string local = Sig();
            Assert.AreEqual(FullSig(), local, "the local rebuilds made the same lines as one whole-map rebuild");
        }

        [Test]
        public void AnUndergroundPair_RebuildsLocally_AndMatchesAFullRebuild()
        {
            var a = Row(0, 0, 2);
            var entry = UndergroundBelt.Place(P(2, 0), 1);
            var exit = UndergroundBelt.Place(P(6, 0), 1);
            var b = Row(7, 0, 2);
            var far = Row(0, 30, 5);
            Belts.Ensure();
            Assert.AreSame(a[0].line, b[1].line, "one line under the ground");
            var farLine = far[0].line;
            int fb = Belts.Fallbacks;

            Grid.Remove(exit);
            Belts.Ensure();
            Assert.IsFalse(Belts.LastWasFull, "the exit taken: local");
            Assert.AreNotSame(a[0].line, b[0].line, "no exit: two lines");
            Assert.IsNull(entry.pair);

            var exit2 = UndergroundBelt.Place(P(6, 0), 1);
            Belts.Ensure();
            Assert.IsFalse(Belts.LastWasFull, "the exit back: local");
            Assert.AreSame(exit2, entry.pair);
            Assert.AreSame(a[0].line, b[1].line, "joined under the ground again");
            Assert.AreSame(farLine, far[0].line, "the far line untouched");
            Assert.AreEqual(fb, Belts.Fallbacks, "no fallback");
            string local = Sig();
            Assert.AreEqual(FullSig(), local);
        }

        [Test]
        public void BeltTiles_HaveNoViewObject_AndDrawInChunks_RebuiltOnlyWhereTheyChange()
        {
            var a = Row(0, 0, 5);
            var far = Row(100, 0, 3);
            foreach (var t in a) Assert.IsNull(Views.Get(t.id), "a plain belt has no view object");
            BeltDraw.Refresh();
            Assert.AreEqual(2, BeltDraw.Chunks, "two chunks");
            Assert.AreEqual(5, BeltDraw.CountIn(a[0].origin, 0), "one track each");
            Assert.AreEqual(10, BeltDraw.CountIn(a[0].origin, 1), "two chevrons each");
            Assert.AreEqual(3, BeltDraw.CountIn(far[0].origin, 0));

            int r = BeltDraw.Rebuilt;
            Belt(5, 0, 1);
            BeltDraw.Refresh();
            Assert.LessOrEqual(BeltDraw.Rebuilt - r, 2, "one placed belt rebuilds its chunk (and a neighbour at most), not all");
            Assert.AreEqual(6, BeltDraw.CountIn(a[0].origin, 0));

            r = BeltDraw.Rebuilt;
            a[2].Wreck();
            BeltDraw.Refresh();
            Assert.AreEqual(1, BeltDraw.CountIn(a[0].origin, 3), "a wreck draws charred");
            Assert.AreEqual(5, BeltDraw.CountIn(a[0].origin, 0));
            Assert.AreEqual(1, BeltDraw.Rebuilt - r, "only its chunk");

            // a corner: the corner piece follows the line rebuild's curve
            var c0 = Belt(20, 5, 0); var c1 = Belt(20, 6, 1);
            BeltDraw.Refresh();
            int corners = (c0.curve > 0 ? 1 : 0) + (c1.curve > 0 ? 1 : 0);
            Assert.AreEqual(corners, BeltDraw.CountIn(c1.origin, 2), "a corner piece per curved belt");

            Grid.Remove(far[0]); Grid.Remove(far[1]); Grid.Remove(far[2]);
            BeltDraw.Refresh();
            Assert.AreEqual(0, BeltDraw.CountIn(far[0].origin, 0), "an emptied chunk goes");
        }

        [Test]
        public void TheViewPass_SkipsViewsOutOfSight_AndAsleepOnesMostFrames()
        {
            var nearC = Chest.Make(P(0, 0)); var farC = Chest.Make(P(200, 0)); // Make spawns each its view
            Assert.IsNotNull(Views.Get(nearC.id)); Assert.IsNotNull(Views.Get(farC.id));
            ViewCull.SetForTest(Grid.ToWorld(nearC.origin), 60f);
            nearC.asleep = false;
            Views.DrawAll(0.02f);
            Assert.AreEqual(1, Views.LastCulled, "the far one is past the fog");
            Assert.AreEqual(1, Views.LastDrawn);

            nearC.asleep = true;
            int drawn = 0, idle = 0;
            for (int f = 0; f < Views.IdleEvery; f++) { Views.DrawAll(0.02f); drawn += Views.LastDrawn; idle += Views.LastIdle; }
            Assert.AreEqual(1, drawn, "asleep: looked at once in IdleEvery frames");
            Assert.AreEqual(Views.IdleEvery - 1, idle);

            nearC.wrecked = true; // a change the view has not shown: not idle, even asleep
            Views.DrawAll(0.02f);
            Assert.AreEqual(1, Views.LastDrawn);
            Assert.AreEqual(0, Views.LastIdle);

            ViewCull.Off();
            Views.DrawAll(0.02f);
            Assert.AreEqual(0, Views.LastCulled, "no camera: nothing culled");
        }

        [Test]
        public void Items_DrawInThreeDistanceTiers_AndFarLinesAreSkipped()
        {
            var a = Row(0, 0, 40);
            var away = Row(0, 300, 6);
            for (int k = 0; k < 500; k++)
            {
                Feed(a[0], OreType.Iron, 0); Feed(a[0], OreType.Copper, 1);
                Feed(away[0], OreType.Iron, 0);
                Sim.TickBuildings(Dt, false);
            }
            ItemDraw.Collect(1f);
            int all = ItemDraw.LastItems;
            Assert.Greater(all, 200, "the long row is full");
            Assert.AreEqual(0, ItemDraw.LastMid, "no camera: all near");

            Knobs.Set("item_near_m", 10f);
            ViewCull.SetForTest(Grid.ToWorld(a[0].origin), 30f);
            ItemDraw.Collect(1f);
            int mid = ItemDraw.LastMid, near = ItemDraw.LastItems - mid;
            Assert.Greater(near, 0, "near: cubes");
            Assert.Greater(mid, 0, "mid: flat, no shadow");
            Assert.Greater(mid, near, "10 to 30 m is twice 0 to 10 m");
            Assert.Less(ItemDraw.LastItems, all, "past 30 m: not drawn");
            Assert.LessOrEqual(ItemDraw.LastItems, all * 31 / 40 + 4, "nothing past the fog");
            Assert.GreaterOrEqual(ItemDraw.LastSkippedLines, 1, "the line 300 m away is not even walked");
            Assert.AreEqual(ItemDraw.LastItems, ItemDraw.Count(OreType.Iron) + ItemDraw.Count(OreType.Copper));
        }

        [Test]
        public void OneFogKnob_SetsTheFogAndTheFarTier_TheBuildViewHasItsOwn()
        {
            IsoCamera.FogRange(30f, 60f, 0.35f, true, out var s, out var e);
            Assert.AreEqual(90f, e, 1e-4f, "ortho: the fog ends fog_far_m past the player (the camera is 30 m back)");
            IsoCamera.FogRange(8f, 60f, 0.35f, false, out var ps, out var pe); // C1-3 review: third person
            Assert.Less(pe, 60f, "third person: everything is in the fog before the cull at fog_far_m");
            Assert.AreEqual(21f, ps, 1e-4f, "it starts at fog_start_frac of fog_far_m from the camera");
            Assert.AreEqual(51f, s, 1e-4f);
            Knobs.Reload();
            IsoCamera.Mode = ViewMode.Third;
            Assert.AreEqual(110f, IsoCamera.FogFar, 1e-4f, "fog_far_m starts at 110 (PF-1: 60 -> 150, PF-2: -> 110)");
            IsoCamera.Mode = ViewMode.Build; IsoCamera.BuildZoom = -1f; // PF-1 review: no leftover zoom
            Assert.AreEqual(Knobs.Get("fog_far_build_m", 90f), IsoCamera.FogFar, 1e-4f, "the build view: its own knob");
            Knobs.Set("fog_far_m", 45f); IsoCamera.Mode = ViewMode.Third;
            Assert.AreEqual(45f, IsoCamera.FogFar, 1e-4f);
            // the far tier uses the same number: past it a view is not drawn
            ViewCull.SetForTest(Vector3.zero, IsoCamera.FogFar);
            Assert.IsTrue(ViewCull.Sees(new Vector3(40f, 0, 0), 0.5f));
            Assert.IsFalse(ViewCull.Sees(new Vector3(50f, 0, 0), 0.5f));
        }

        [Test]
        public void BuildTilt_CyclesThreePresets_AndTheCursorHitsTheSameTileAtEach()
        {
            Assert.AreEqual(45f, Knobs.Get("build_cam_pitch", -1f), "PF-3: the build view starts at 45");
            Assert.AreEqual(60f, IsoCamera.NextPitch(90f));
            Assert.AreEqual(45f, IsoCamera.NextPitch(60f), "PF-2: a 45 step");
            Assert.AreEqual(35f, IsoCamera.NextPitch(45f));
            Assert.AreEqual(90f, IsoCamera.NextPitch(35f));
            Assert.AreEqual(60f, IsoCamera.NextPitch(88f), "an odd start snaps to the nearest preset");

            var go = new GameObject("test cam"); objs.Add(go);
            var cam = go.AddComponent<Camera>();
            cam.orthographic = true; cam.orthographicSize = 10f; cam.nearClipPlane = 0.1f; cam.farClipPlane = 300f;
            var rt = new RenderTexture(160, 90, 16); cam.targetTexture = rt; // a fixed screen size in batch mode
            try
            {
            var focus = Grid.ToWorld(new Vector2Int(7, -3)); focus.y = 0f;
            foreach (var pitch in IsoCamera.Pitches)
                foreach (var yaw in new[] { 0f, 90f, 180f, 270f })
                {
                    var rot = Quaternion.Euler(pitch, yaw, 0f);
                    go.transform.SetPositionAndRotation(focus - rot * Vector3.forward * 30f, rot);
                    Assert.IsTrue(In.GroundUnder(cam, cam.ViewportToScreenPoint(new Vector3(0.5f, 0.5f, 0f)), out var p), $"pitch {pitch}");
                    Assert.AreEqual(focus.x, p.x, 1e-3f, $"pitch {pitch} yaw {yaw}: the cursor tile");
                    Assert.AreEqual(focus.z, p.z, 1e-3f, $"pitch {pitch} yaw {yaw}");
                    // a point right of centre lands one way along the ground, square to the screen (quarter turns only)
                    In.GroundUnder(cam, cam.ViewportToScreenPoint(new Vector3(0.75f, 0.5f, 0f)), out var q);
                    var d = q - p; var right = rot * Vector3.right;
                    Assert.Less(Mathf.Min(Mathf.Abs(right.x), Mathf.Abs(right.z)), 1e-3f, "the screen's x is a grid axis");
                    Assert.AreEqual(0f, Vector3.Cross(new Vector3(right.x, 0, right.z).normalized, d.normalized).magnitude, 1e-3f, "and the cursor moves along it");
                }
            }
            finally { cam.targetTexture = null; Object.DestroyImmediate(rt); }
        }
    }
}
