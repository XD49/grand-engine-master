using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // M1 v2 job PF-4 "Play fixes 4" (the director's fourth play, Mon 7 Dec). Edit mode, no scene: the sim's plain data, sleep on.
    public class PlayFix4Tests
    {
        const float Dt = 0.05f;
        static readonly Vector2Int O = new Vector2Int(0, -200);
        [SetUp] public void Up() { FreshStatics.Begin(); Grid.Clear(); OrePatches.Clear(); Knobs.Reload(); Building.SleepOn = true; }
        [TearDown] public void Down() { Grid.Clear(); OrePatches.Clear(); Knobs.Reload(); Building.SleepOn = true; BeltTile.LaneIn = -1; Hud.Open = null; Hud.Book = null; FreshStatics.End(); }

        static void Run(float s) { int n = Mathf.RoundToInt(s / Dt); for (int i = 0; i < n; i++) Sim.TickBuildings(Dt, false); }
        static Vector2Int P(int x, int y) => O + new Vector2Int(x, y);
        static bool Feed(BeltTile b, OreType o, int lane)
        {
            var back = b.origin - Grid.Dirs[b.dir];
            BeltTile.LaneIn = lane;
            bool ok = b.CanTake(o, back); if (ok) b.Take(o, back);
            BeltTile.LaneIn = -1;
            return ok;
        }

        // item 1: every recipe in recipes.csv that can be made by hand has a tile in the Tab window (the third missing tile ends here),
        // and no tile shows an item's working enum name (the study pack's tile said "Plug")
        [Test]
        public void EveryHandRecipe_HasATile_WithItsPlayerName()
        {
            Craft.Reload();
            Assert.Greater(Craft.Parts.Length + Craft.Builds.Length, 10, "recipes.csv loaded");
            foreach (var r in Craft.Builds) Assert.IsTrue(Hud.InMakeList(r.kind), $"building recipe '{r.id}' ({r.kind}) has a tile");
            foreach (var r in Craft.Parts)
            {
                if (r.unlock == "ring1" && !Ring1.On) { Assert.IsFalse(Hud.InMakeList(r.item), $"W2 F3: '{r.id}' is a FIELD tile, ring 1 only"); continue; }
                Assert.IsTrue(Hud.InMakeList(r.item), $"part recipe '{r.id}' ({r.item}) has a tile");
                string nm = Ore.Name(r.item);
                if (nm != r.item.ToString()) Assert.AreNotEqual(r.item.ToString(), Hud.Short(r.item), $"'{r.id}' tile says its working name");
            }
            Assert.AreEqual("Study", Hud.Short(OreType.Plug));
        }

        // item 2: every building with a window opens it (the Fitter opens its recipe book)
        [Test]
        public void EveryOpenableKind_Opens()
        {
            var made = new List<Building>
            {
                Chest.Make(P(0, 0)), BurnerDrill.Make(P(2, 0), 1), BurnerDrill.Make(P(5, 0), 1, true), Inserter.Make(P(8, 0), 1), Inserter.MakeFast(P(9, 0), 1),
                BurnerArm.Make(P(10, 0), 1), Lab.Make(P(12, 0), 0), Smelter.Make(P(16, 0), 0), GroundShaft.Make(P(20, 0)), Assembler.Make(P(24, 0), 0),
            };
            var kinds = new HashSet<BKind>();
            foreach (var b in made)
            {
                kinds.Add(b.kind);
                Hud.Open = null; Hud.Book = null;
                Assert.IsTrue(Hud.Openable(b), $"{b.kind} is openable");
                Hud.OpenWindow(b);
                Assert.IsTrue(Hud.WindowOpen, $"{b.kind}: a window is open");
                Assert.IsTrue(Hud.Open == b || Hud.Book == b, $"{b.kind}: its own window");
            }
            Assert.IsTrue(kinds.Contains(BKind.Assembler), "the Fitter is in the list");
            Assert.AreSame(made[made.Count - 1], Hud.Open, "PF-6 A0: the Fitter opens its own window (recipe picker and slots)");
        }

        // item 3: an arm beside a belt takes from both lanes, the near lane first (Factorio)
        [Test]
        public void Arm_TakesFromBothLanes_NearFirst()
        {
            Building.SleepOn = true;
            var row = new List<BeltTile>(); for (int i = 0; i < 6; i++) row.Add(BeltTile.Make(P(i, 0), 1)); // east
            var arm = BurnerArm.Make(P(5, -1), 2); // south of the last tile, facing south: its back is the belt (the start arm: no fuel)
            var to = Chest.Make(P(5, -2));
            Assert.AreSame(row[5], Grid.At(P(5, 0)));
            // near lane = the arm's side (south = the right lane of an east belt)
            for (int k = 0; k < 3; k++) { Feed(row[0], OreType.Copper, 0); Feed(row[0], OreType.Iron, 1); Run(0.3f); }
            Run(30f);
            Assert.AreEqual(3, to.CountOf(OreType.Iron), "the near lane's iron");
            Assert.AreEqual(3, to.CountOf(OreType.Copper), "and the far lane's copper");
        }

        // item 3, the director's case: a busy near lane (iron passing) must not starve the far lane (copper never picked). After a near
        // pick the far lane goes first, so with both lanes busy the arm alternates; the first pick is the near lane.
        [TestCase(true, TestName = "Arm_BusyNearLane_StillTakesTheFarLane_SleepOn")]
        [TestCase(false, TestName = "Arm_BusyNearLane_StillTakesTheFarLane_SleepOff")]
        public void Arm_BusyNearLane_StillTakesTheFarLane(bool sleep)
        {
            Building.SleepOn = sleep;
            var row = new List<BeltTile>(); for (int i = 0; i < 30; i++) row.Add(BeltTile.Make(P(i, 0), 1)); // east, a long moving line
            var arm = BurnerArm.Make(P(5, -1), 2); var to = Chest.Make(P(5, -2)); // south side: its near lane is the right one (iron)
            OreType? first = null;
            for (int k = 0; k < 80; k++)
            {
                Feed(row[0], OreType.Copper, 0); Feed(row[0], OreType.Iron, 1);
                Run(0.5f);
                if (first == null && to.items.Count > 0) first = to.items[0];
            }
            Assert.AreEqual(OreType.Iron, first, "the near lane first");
            Assert.That(to.CountOf(OreType.Iron), Is.GreaterThanOrEqualTo(8), "near lane");
            Assert.That(to.CountOf(OreType.Copper), Is.GreaterThanOrEqualTo(8), "and the far lane, though the near one is never empty");
            Assert.That(Mathf.Abs(to.CountOf(OreType.Iron) - to.CountOf(OreType.Copper)), Is.LessThanOrEqualTo(1), "they take turns");
        }

        // item 10: starting patches at half the distance, at the game's Engine size (R 23 at 1.5x). 20 seeds: four patches, centres
        // in the round band, every ore tile within ore_patch_far_m 50, no overlap, never on the Engine's footprint or the pod; fog unchanged
        [Test]
        public void StartingPatches_HalfTheDistance_20Seeds()
        {
            int r0 = EngineCore.R; EngineCore.R = 23;
            try
            {
                float far = Knobs.Get("ore_patch_far_m", 0f), dMin = Knobs.Get("ore_patch_min_m", 0f), dMax = Knobs.Get("ore_patch_max_m", 0f);
                Assert.AreEqual(60f, far); Assert.AreEqual(110f, Knobs.Get("fog_far_m", 0f), "fog_far_m stays 110");
                Assert.AreEqual(39f, dMin); Assert.AreEqual(50f, dMax); Assert.AreEqual(120f, Knobs.Get("ore_side_arc_deg", 0f), "Lead call: side one, 120 degrees");
                Assert.AreEqual(16, Knobs.GetI("ore_patch_size", 0), "patch size stays 16");
                float near = float.MaxValue, deep = 0f;
                float body = EngineCore.Half; var pod = new Vector2(Engineer.PodPos.x, Engineer.PodPos.z);
                for (int seed = 1; seed <= 20; seed++)
                {
                    var ps = OrePatches.Generate(seed);
                    Assert.AreEqual(4, ps.Count, $"seed {seed}: four patches");
                    for (int i = 0; i < ps.Count; i++)
                    {
                        var p = ps[i]; float d = ((Vector2)p.Centre).magnitude;
                        near = Mathf.Min(near, d); deep = Mathf.Max(deep, d);
                        Assert.That(d, Is.InRange(dMin - 1f, dMax + 1f), $"seed {seed}: {p.type} centre in the band");
                        for (int k = 0; k < p.amt.Length; k++)
                        {
                            if (p.amt[k] <= 0) continue;
                            var t = p.TileAt(k);
                            Assert.LessOrEqual(((Vector2)t).magnitude, far, $"seed {seed}: {p.type} tile {t} within {far} m");
                            Assert.IsFalse(Mathf.Abs(t.x) <= body && Mathf.Abs(t.y) <= body, $"seed {seed}: {p.type} tile {t} on the Engine");
                            Assert.Greater((((Vector2)t) - pod).magnitude, 2.5f, $"seed {seed}: {p.type} tile {t} on the pod");
                        }
                        for (int j = i + 1; j < ps.Count; j++)
                        {
                            var q = ps[j];
                            Assert.IsFalse(p.x0 + p.w - 1 >= q.x0 && p.x0 <= q.x0 + q.w - 1 && p.y0 + p.h - 1 >= q.y0 && p.y0 <= q.y0 + q.h - 1, $"seed {seed}: {p.type} and {q.type} overlap");
                        }
                    }
                }
                TestContext.WriteLine($"centres {near:0.0} to {deep:0.0} m");
                Assert.Greater(deep - near, 4f, "patches sit at different depths in the band");
            }
            finally { EngineCore.R = r0; }
        }

        // item 11: a splitter onto two belts of its own facing replaces them: the belts go back to the pack, their items stay on it
        // (on their lanes) and flow on; a belt of another facing is refused as before
        [Test]
        public void Splitter_OntoSameFacingBelts_ReplacesThem_KeepsTheItems()
        {
            var Q = new Vector2Int(20, -100);
            var top = new List<BeltTile>(); var bot = new List<BeltTile>();
            for (int i = 0; i < 8; i++) { top.Add(BeltTile.Make(Q + new Vector2Int(i, 0), 1)); bot.Add(BeltTile.Make(Q + new Vector2Int(i, -1), 1)); } // two east rows
            for (int k = 0; k < 6; k++) { Feed(top[0], OreType.Iron, 0); Feed(top[0], OreType.Copper, 1); Feed(bot[0], OreType.Coal, 1); Run(0.3f); }
            Run(1.2f);
            var at = Q + new Vector2Int(3, 0);
            int onTiles = top[3].Count + bot[3].Count;
            Assert.Greater(onTiles, 1, "items on the two tiles");
            int total = 0; foreach (var b in top) total += b.Count; foreach (var b in bot) total += b.Count;
            GameState.Stock[(int)BKind.Splitter] = 1; int belts0 = GameState.Stock[(int)BKind.Belt];
            var from = Grid.ToWorld(at);
            Assert.IsNull(Builder.Check(BKind.Splitter, at, null, from, 1, null), "same facing: it fits");
            Assert.IsNotNull(Builder.Check(BKind.Splitter, at, null, from, 0, null), "another facing: refused");
            var s = Cmds.PlaceSplitter(null, at, 1);
            Assert.AreSame(s, Grid.At(at)); Assert.AreSame(s, Grid.At(at + Vector2Int.down), "both tiles are the splitter");
            Assert.AreEqual(belts0 + 2, GameState.Stock[(int)BKind.Belt], "the two belts go back to the pack");
            Assert.AreEqual(onTiles, s.Waiting, "their items stay on it");
            int after = s.Waiting; for (int i = 0; i < 8; i++) if (i != 3) after += top[i].Count + bot[i].Count;
            Assert.AreEqual(total, after, "nothing lost");
            Run(10f);
            int past = 0; for (int i = 4; i < 8; i++) past += top[i].Count + bot[i].Count;
            Assert.AreEqual(total, past, "everything flows on past the splitter");
            // a belt of another facing under it: refused as before
            var n = BeltTile.Make(Q + new Vector2Int(0, 5), 0);
            Assert.AreEqual("Tile is taken", Builder.Check(BKind.Splitter, n.origin, null, Grid.ToWorld(n.origin), 1, null));
        }

        // item 4: the smelter must not stop when he walks away. Drill -> arm -> smelter -> arm -> chest for 5 game minutes with the
        // Engineer 120 m away gives the same bars as with him next to it (and as with sleep off: no rule reads where he is)
        int Chain(Vector3? engAt, bool sleep)
        {
            Grid.Clear(); OrePatches.Clear(); Building.SleepOn = sleep;
            GameObject g = null;
            if (engAt.HasValue) { g = new GameObject("pf4 engineer"); var en = g.AddComponent<Engineer>(); Engineer.I = en; en.transform.position = engAt.Value; }
            try
            {
                var o = P(0, 0);
                var patch = new OrePatch(OreType.Iron, o.x, o.y, 2, 2, 300); for (int i = 0; i < patch.amt.Length; i++) patch.amt[i] = 300; OrePatches.All.Add(patch);
                var d = BurnerDrill.Make(o, 0);
                for (int i = 0; i < 12; i++) d.Take(OreType.Coal, d.origin + Vector2Int.down);
                var lip = d.OutTile;
                BurnerArm.Make(lip, 0);                       // its back is the drill
                var s = Smelter.Make(lip + Vector2Int.up, 0);  // the arm's front
                s.fuelN = 10;                                   // by hand (about 44 s a coal)
                BurnerArm.Make(s.MouthTile, 0);               // PF-4 item 13: the 2 x 2 smelter's mouth (front-left); its back is the smelter
                var c = Chest.Make(s.MouthTile + Vector2Int.up);
                Run(300f);
                return c.CountOf(OreType.IronBar);
            }
            finally { if (g) Object.DestroyImmediate(g); Engineer.I = null; Building.SleepOn = true; }
        }

        [Test]
        public void Chain_EngineerFarAway_SameOutputAsNear()
        {
            var lipW = Grid.ToWorld(P(0, 2));
            int near = Chain(lipW + new Vector3(2f, 0f, 0f), true);
            int far = Chain(lipW + new Vector3(120f, 0f, 0f), true);
            int awake = Chain(null, false);
            Assert.Greater(near, 40, "the chain makes bars (0.25 ore a second for 300 s)");
            Assert.AreEqual(near, far, "120 m away: the same bars");
            Assert.AreEqual(near, awake, "the same as with sleep off");
        }

        // item 6: smelter fuel and the burner drill's by hand up to 50 coal; arms still stop at the small auto amount
        [Test]
        public void Fuel_ByHandTo50_ArmsStopAtTheAutoAmount()
        {
            Knobs.Set("smelter_auto_fuel", 2f); // PF-6 item 1: the default is now the cap (50); the rule still holds for any amount
            var s = Smelter.Make(P(0, 0), 0); var d = BurnerDrill.Make(P(4, 0), 0);
            Assert.AreEqual(50, Knobs.GetI("smelter_fuel_cap", 0)); Assert.AreEqual(50, Knobs.GetI("bdrill_fuel_cap", 0));
            int sn = 0; while (Cmds.PutOne(s, OreType.Coal, Via.Hand)) sn++;
            Assert.AreEqual(50, sn, "the smelter takes 50 coal by hand");
            int dn = 0; while (Cmds.PutOne(d, OreType.Coal, Via.Hand)) dn++;
            Assert.AreEqual(50, dn, "the burner drill takes 50 coal by hand");
            var s2 = Smelter.Make(P(8, 0), 0);
            int an = 0; for (int i = 0; i < 10; i++) if (s2.CanTake(OreType.Coal, P(8, -1))) { s2.Take(OreType.Coal, P(8, -1)); an++; }
            Assert.AreEqual(Knobs.GetI("smelter_auto_fuel", 0), an, "an arm stops at smelter_auto_fuel");
        }

        // item 3: a backed-up belt (both lanes packed and still) feeding a chest: both lanes are emptied in turn
        [Test]
        public void Arm_BackedUpBelt_TakesBothLanes()
        {
            var row = new List<BeltTile>(); for (int i = 0; i < 4; i++) row.Add(BeltTile.Make(P(i, 0), 1));
            for (int k = 0; k < 200; k++) { Feed(row[0], OreType.Copper, 0); Feed(row[0], OreType.Iron, 1); Run(0.05f); }
            var arm = BurnerArm.Make(P(3, -1), 2); var to = Chest.Make(P(3, -2));
            Run(20f);
            Assert.That(to.CountOf(OreType.Copper), Is.GreaterThanOrEqualTo(4), "far lane copper taken");
            Assert.That(to.CountOf(OreType.Iron), Is.GreaterThanOrEqualTo(4), "near lane iron taken");
        }

        // item 13: the stone smelter, Fitter and Lab are 2 x 2: every tile is theirs, placing needs all four free,
        // an arm feeds any tile, and the out goes from the mouth (the front-left tile's front)
        [Test]
        public void TwoByTwo_SmelterFitterLab()
        {
            var s = Smelter.Make(P(0, 0), 1); var f = Assembler.Make(P(10, 0), 1); var l = Lab.Make(P(20, 0), 0);
            foreach (Building b in new Building[] { s, f, l })
            {
                int n = b is Smelter ? 2 : 3; // PF-6 item 3: the Fitter and the Lab are 3 x 3
                Assert.AreEqual(new Vector2Int(n, n), b.size, b.kind + " is " + n + " x " + n);
                for (int x = 0; x < n; x++) for (int y = 0; y < n; y++) Assert.AreSame(b, Grid.At(b.origin + new Vector2Int(x, y)), b.kind + " owns every tile");
                Assert.AreEqual(n, Builder.SizeOf(b.kind));
            }
            Assert.AreEqual(P(2, 1), s.MouthTile, "facing east: the mouth is in front of the front-left tile");
            // placing: all four tiles must be free (inside the ground's edge)
            var q = new Vector2Int(60, 60); Chest.Make(q + Vector2Int.one);
            foreach (var k in new[] { BKind.Smelter, BKind.Assembler, BKind.Lab })
            {
                GameState.Stock[(int)k] = 5;
                Assert.AreEqual("Tile is taken", Builder.Check(k, q, null, Grid.ToWorld(q), 1, null), k + ": one tile under it is taken");
                if (k != BKind.Smelter) Assert.AreEqual("Tile is taken", Builder.Check(k, q - Vector2Int.one, null, Grid.ToWorld(q), 1, null), k + ": PF-6 its third row and column count too");
                Assert.IsNull(Builder.Check(k, q + new Vector2Int(3, 3), null, Grid.ToWorld(q + new Vector2Int(3, 3)), 1, null), k + ": all its tiles free");
                GameState.Stock[(int)k] = 0;
            }
            // an arm feeds the far corner tile; coal comes in at another tile; bars leave by the mouth onto a belt
            var ore = Chest.Make(P(1, 3)); for (int i = 0; i < 6; i++) ore.Take(OreType.Iron, ore.origin);
            Inserter.Make(P(1, 2), 2);
            var coal = Chest.Make(P(-2, 0)); for (int i = 0; i < 4; i++) coal.Take(OreType.Coal, coal.origin);
            Inserter.Make(P(-1, 0), 1);
            Inserter.Make(s.MouthTile, 1); BeltTile.Make(s.MouthTile + Vector2Int.right, 1); // PF-6 item 2: an arm takes the bars out
            Inserter.Make(s.MouthTile + Vector2Int.right * 2, 1);
            var dst = Chest.Make(s.MouthTile + Vector2Int.right * 3);
            Run(90f);
            Assert.Greater(dst.CountOf(OreType.IronBar), 0, "bars came out of the mouth");
        }

        // item 14: the heat layer draws warm tiles (Shaft areas on a network with heat, the ring), cold areas, each Shaft's edge,
        // each Tap's reach and the lines of a network; it rebuilds only when the heat data changes, not per frame
        [Test]
        public void HeatView_DrawsTheHeat_AndRebuildsOnlyOnChange()
        {
            Heat.OnForTest = 1; var mode = IsoCamera.Mode; HeatView view = null;
            try
            {
                Knobs.Set("heat_ring_heat", 0f);
                int r1 = EngineCore.R + 1, area = (Heat.AreaHalf * 2 + 1) * (Heat.AreaHalf * 2 + 1);
                var tap = Tap.Place(Heat.PlaceTile(2, 6)); Assert.IsNotNull(tap);
                GroundShaft.Make(new Vector2Int(6, -(r1 + 1)));
                var s2 = GroundShaft.Make(new Vector2Int(6, -(r1 + 8)));
                GroundShaft.Make(new Vector2Int(40, -(r1 + 30))); // a network of its own, no Tap
                view = HeatView.Make();
                Sim.TickBuildings(Dt, true);
                Assert.IsTrue(view.Refresh(), "the first draw");
                Assert.AreEqual(0, HeatView.WarmTiles, "no coal: no heat anywhere");
                Assert.AreEqual(3 * area, HeatView.ColdTiles, "three Shaft areas, cold");
                Assert.AreEqual(3, HeatView.Areas); Assert.AreEqual(1, HeatView.Reaches, "the Tap's reach");
                Assert.AreEqual(2, HeatView.Lines, "Tap - Shaft - Shaft on one network");
                for (int i = 0; i < 5; i++) tap.Take(OreType.Coal, tap.origin);
                Sim.TickBuildings(Dt, true);
                Assert.IsTrue(view.Refresh(), "coal in: the network's heat started");
                Assert.AreEqual(2 * area, HeatView.WarmTiles); Assert.AreEqual(area, HeatView.ColdTiles);
                int builds = HeatView.Builds;
                for (int i = 0; i < 40; i++) { Sim.TickBuildings(Dt, true); view.Refresh(); }
                Assert.AreEqual(builds, HeatView.Builds, "nothing changed: no rebuild");
                s2.Wreck(); Sim.TickBuildings(Dt, true);
                Assert.IsTrue(view.Refresh(), "a Shaft wrecked");
                Assert.AreEqual(2, HeatView.Areas); Assert.AreEqual(1, HeatView.Lines); Assert.AreEqual(area, HeatView.WarmTiles);
                Knobs.Set("heat_ring_heat", 30f); Sim.TickBuildings(Dt, true);
                Assert.IsTrue(view.Refresh(), "a heat knob moved");
                Assert.Greater(HeatView.WarmTiles, 500, "the Engine's free ring is warm");
                // shown on V in the build view (a Tap or Shaft in hand shows it in either view)
                HeatView.Toggled = true; IsoCamera.Mode = ViewMode.Build; Assert.IsTrue(HeatView.Wanted());
                IsoCamera.Mode = ViewMode.Third; Assert.IsFalse(HeatView.Wanted(), "V is the build view's");
            }
            finally
            {
                HeatView.Toggled = false; IsoCamera.Mode = mode; Heat.OnForTest = -1;
                if (view) Object.DestroyImmediate(view.gameObject);
            }
        }
    }
}
