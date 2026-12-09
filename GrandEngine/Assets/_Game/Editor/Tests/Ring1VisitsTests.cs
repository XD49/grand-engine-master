using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // Ring 1 pass 1, job R6b: heat numbers, sites and visits (mechanics sheet section 7), and the Lead's three R6a calls.
    public class Ring1VisitsTests
    {
        static readonly Vector2Int T = new Vector2Int(60, -120); // far from anything the world puts down

        [SetUp] public void Up()
        {
            FreshStatics.Begin(); Grid.Clear(); Raider.All.Clear(); Gleaner.All.Clear(); Raider.PackReset(); Ring1.OnForTest = 1;
            Cmds.Reset(); Players.Reset(); Heat.Points.Clear(); Ruin.ClearAll(); Ring1Visits.Reset(); OrePatches.Clear();
            Knobs.Set("ring1_first_visit_min_s", 0f); // W2: these tests are about the clock after the first-visit gate
        }
        [TearDown] public void Down()
        {
            Quiet();
            Ring1Visits.Called = Ring1Visits.Came = null;
            foreach (var g in Gleaner.All.ToArray()) if (g) Object.DestroyImmediate(g.gameObject);
            if (Engineer.I) Object.DestroyImmediate(Engineer.I.gameObject);
            Engineer.I = null;
            Ruin.ClearAll(); Raider.All.Clear(); Gleaner.All.Clear(); Raider.PackReset(); Grid.Clear(); Cmds.Reset(); Players.Reset(); Heat.Points.Clear();
            Ring1Visits.Reset(); OrePatches.Clear(); Knobs.Reload(); FreshStatics.End();
        }
        static void Quiet() => UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
        static Vector3 W(Vector2Int t, float dx = 0f, float dz = 0f) => Grid.ToWorld(t) + new Vector3(dx, 0f, dz);
        static float Flat(Vector3 a, Vector3 b) { var d = a - b; d.y = 0f; return d.magnitude; }
        // R11 Lead call: a machine gives off its heat number only while it runs, so these run (ore under the drill, coal in both)
        public static BurnerDrill Running(BurnerDrill d)
        {
            var p = new OrePatch(OreType.Iron, d.origin.x, d.origin.y, 2, 2, 300); for (int i = 0; i < p.amt.Length; i++) p.amt[i] = 300; OrePatches.All.Add(p);
            d.fuelN = 50; d.Tick(0.05f); Assert.IsTrue(d.Running, "the drill runs"); return d;
        }
        public static Smelter Running(Smelter s) { s.oreType = OreType.Iron; s.oreN = 5; s.fuelN = 5; s.Tick(0.05f); Assert.IsTrue(s.Running, "the smelter runs"); return s; }
        static void Home(Vector3 at) => Heat.Points.Add(new Heat.Point { pos = at, r = 10f, heat = 10f, name = "home" });

        [Test]
        public void R6b_MachinesGiveHeatIntoTheField_SitesSumIt_Formula()
        { Knobs.Set("ring1_place_cold", 0f); // PLAY3-3: this checks the old placing/running rule (knob 0)
            Home(W(T));
            var drill = Running(BurnerDrill.Make(T + new Vector2Int(5, 0), 0));
            var sm = Running(Smelter.Make(T + new Vector2Int(40, 0), 0));
            Ring1Visits.SyncMachines();
            float drillHeat = 0f, smHeat = 0f;
            foreach (var p in Heat.Points) { if (Flat(p.pos, drill.Centre) < 0.1f) drillHeat = p.heat; if (Flat(p.pos, sm.Centre) < 0.1f) smHeat = p.heat; }
            Assert.AreEqual(15f, drillHeat, "a drill gives off 15 into the field"); Assert.AreEqual(5f, smHeat, "a smelter 5");
            Assert.IsFalse(Heat.WarmAt(sm.Centre), "a machine's heat number draws visits; it does not warm");

            Ring1Visits.BuildSites();
            Assert.AreEqual(2, Ring1Visits.Sites.Count, "home + drill close together = one site; the far smelter its own");
            var heats = new List<float>(); foreach (var s in Ring1Visits.Sites) heats.Add(s.heat); heats.Sort();
            CollectionAssert.AreEqual(new[] { 5f, 25f }, heats, "a site's heat is the sum");

            Assert.AreEqual(360f, Ring1Visits.IntervalS(5f)); Assert.AreEqual(300f, Ring1Visits.IntervalS(25f)); Assert.AreEqual(240f, Ring1Visits.IntervalS(50f));
            Assert.AreEqual(180f, Ring1Visits.IntervalS(500f), "never under 3 min");
            Assert.AreEqual(1, Ring1Visits.Size(10f)); Assert.AreEqual(2, Ring1Visits.Size(25f)); Assert.AreEqual(3, Ring1Visits.Size(30f));

            sm.wrecked = true; Ring1Visits.SyncMachines(); Ring1Visits.BuildSites();
            Assert.AreEqual(1, Ring1Visits.Sites.Count, "a wrecked machine gives off nothing");
        }

        [Test]
        public void R6b_Visit_FarCall20sBefore_ThenSizeFromTheFog_RandomSide()
        {
            Quiet();
            Home(W(T)); Running(BurnerDrill.Make(T + new Vector2Int(4, 0), 0)); // site heat 25: every 300 s, 2 enemies
            float calledAt = -1f, cameAt = -1f, t = 0f; Vector3 dir = Vector3.zero; Ring1Visits.Site site = null;
            Ring1Visits.Called = s => { if (calledAt < 0f) { calledAt = t; dir = s.dir; } };
            Ring1Visits.Came = s => { if (cameAt < 0f) { cameAt = t; site = s; } };
            for (; t < 310f && cameAt < 0f; t += 0.5f) Ring1Visits.Tick(0.5f);
            Assert.AreEqual(300f, cameAt, 1.01f, "heat 25: the visit comes at 5 min");
            Assert.AreEqual(20f, cameAt - calledAt, 1.01f, "the far call 20 s before");
            Assert.AreEqual(2, Ring1Enemy.Alive, "1 + 1 per 15 heat");
            foreach (var r in Raider.All)
            {
                Assert.AreEqual(Ring1Visits.FromM, Flat(r.pos, site.at), 2.5f, "out of the fog: fog_far_m + pad from the site");
                Assert.Greater(Vector3.Dot((r.pos - site.at).normalized, dir), 0.9f, "from the side the call came from");
            }
            Assert.Less(site.t, 1f, "the site's clock starts again");
        }

        [Test]
        public void R6b_LeadCalls_ShotTurnsTheGroup_WalkersKeepApart_MachinesDoNotWarm()
        {
            Quiet();
            Chest.Make(T + new Vector2Int(0, -40)); // a site to raid, far off
            var en = Engineer.Make(W(T, 0f, 40f)); Engineer.I = en;
            var a = Ring1Enemy.Spawn(1, W(T))[0];
            var b = Ring1Enemy.Spawn(1, W(T, 10f))[0];
            var c = Ring1Enemy.Spawn(1, W(T, 30f))[0];
            Sides.Hit(a, 0.1f, Vector3.forward, en);
            Assert.AreSame(en, a.r1Foe); Assert.AreSame(en, b.r1Foe, "a walker within 15 m turns with it");
            Assert.AreNotSame(en, c.r1Foe, "one 30 m off does not");

            var d = Ring1Enemy.Spawn(1, W(T, 0f, -20f))[0];
            var e = Ring1Enemy.Spawn(1, W(T, 0f, -20f))[0];
            Assert.Less(Flat(d.pos, e.pos), 0.1f);
            for (int i = 0; i < 4; i++) Raider.StepAll(0.05f);
            Assert.Greater(Flat(d.pos, e.pos), 1f, "two on one spot push apart (ring1_enemy_space_m)");

            Heat.Points.Add(new Heat.Point { pos = W(T, 0f, 60f), r = 0f, heat = 15f, name = Ring1Visits.MachinePoint });
            Assert.IsFalse(Heat.WarmAt(W(T, 0f, 60f)), "a point with no warm radius is not warm");
        }
    }
}
