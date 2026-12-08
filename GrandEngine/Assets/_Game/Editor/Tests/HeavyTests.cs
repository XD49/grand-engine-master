using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // HEAVY-1 (ring1_heavy_on, ships 0): the slow heavy enemy. Its line to the home fire, the every-third-raid rule, the maths.
    public class HeavyTests
    {
        Engineer en; GameObject feelGo;
        static readonly Vector2Int T = new Vector2Int(60, -120);

        [SetUp] public void Up()
        {
            FreshStatics.Begin(); Grid.Clear(); Raider.All.Clear(); Gleaner.All.Clear(); Raider.PackReset(); Knobs.Reload(); Ring1.OnForTest = 1;
            Cmds.Reset(); Players.Reset(); Heat.Points.Clear(); Ruin.ClearAll(); Ring1Visits.Reset();
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true; // rubble, gibs and Remove use Destroy
        }
        [TearDown] public void Down()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
            foreach (var g in Gleaner.All.ToArray()) if (g) Object.DestroyImmediate(g.gameObject);
            if (en) Object.DestroyImmediate(en.gameObject); if (feelGo) Object.DestroyImmediate(feelGo);
            Engineer.I = null; en = null; HomeHeat.I = null; Stove.Stoves.Clear();
            Ruin.ClearAll(); Raider.All.Clear(); Gleaner.All.Clear(); Raider.PackReset(); Grid.Clear(); Cmds.Reset(); Players.Reset(); Heat.Points.Clear(); Ring1Visits.Reset(); Knobs.Reload(); FreshStatics.End();
        }
        static void Run(float secs, float dt = 0.05f) { for (float t = 0f; t < secs; t += dt) { Raider.StepAll(dt); Cmds.ApplyAll(); Players.Tick(dt); } }
        static int Heavies { get { int n = 0; foreach (var r in Raider.All) if (r.heavy && !r.dead) n++; return n; } }

        [Test]
        public void ItShipsOff_AndTheNumbers()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
            Assert.AreEqual(0f, Knobs.Get("ring1_heavy_on", -1f)); Assert.IsFalse(Ring1Heavy.On); Assert.IsFalse(Ring1Heavy.Due(3), "off: never due");
            Assert.AreEqual(2f, Ring1Heavy.Speed); Assert.AreEqual(3, Ring1Heavy.Every); Assert.AreEqual(1.5f, Ring1Heavy.HitS);
            Assert.AreEqual(Knobs.Get("ring1_heavy_hp_mult", 0f) * Ring1Enemy.Hp, Ring1Heavy.Hp, 1e-3f, "health = the multiplier x a raider's");
            Assert.AreEqual(Knobs.Get("ring1_break_s", 0f), Ring1Heavy.Blow, 1e-3f, "one blow = a normal building's whole toughness");
            var r = Ring1Heavy.Spawn(Grid.ToWorld(T));
            Assert.IsTrue(r.heavy); Assert.IsTrue(r.ring1); Assert.AreEqual(Ring1Heavy.Hp, r.hp, 1e-3f); Assert.AreEqual(0, r.PlatesOn, "no plates"); Assert.AreEqual(0f, r.Armour);
            var box = r.view.GetComponent<BoxCollider>(); Assert.AreEqual(2f * Ring1Heavy.Size, box.size.z, 1e-3f, "the box the gun hits is its size");
            var w = Ring1Enemy.Spawn(1, Grid.ToWorld(T) + Vector3.right * 20f)[0]; Assert.IsFalse(w.heavy, "the next raider made is a normal one"); Assert.Greater(w.PlatesOn, 0);
        }

        [Test]
        public void ItComesWithEveryThirdRaid_WithTheRaiders()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
            Knobs.Set("ring1_heavy_on", 1); Knobs.Set("ring1_first_visit_min_s", 0);
            Assert.IsFalse(Ring1Heavy.Due(1)); Assert.IsFalse(Ring1Heavy.Due(2)); Assert.IsTrue(Ring1Heavy.Due(3)); Assert.IsFalse(Ring1Heavy.Due(4)); Assert.IsTrue(Ring1Heavy.Due(6)); Assert.IsFalse(Ring1Heavy.Due(0));
            Heat.Points.Add(new Heat.Point { pos = Ring1.HomeHeatPos, r = 10f, heat = 10f, name = "home" });
            float iv = Ring1Visits.IntervalS(10f); int calls = 0; Ring1Visits.Called = _ => calls++;
            for (int v = 1; v <= 3; v++)
            {
                for (float t = 0f; t < iv + 1f && Ring1Visits.Visits < v; t += 0.5f) Ring1Visits.Tick(0.5f);
                Assert.AreEqual(v, Ring1Visits.Visits); Assert.AreEqual(v, calls, "one horn a raid, the heavy has none of its own");
                Assert.AreEqual(v == 3 ? 1 : 0, Heavies, "raid " + v);
                if (v == 3)
                {
                    Raider h = null, w = null; foreach (var r in Raider.All) { if (r.heavy) h = r; else w = r; }
                    Assert.IsNotNull(w, "the normal raiders come too"); Assert.Less((h.pos - w.pos).magnitude, 3f, "from the same place in the fog");
                    Assert.AreEqual(Ring1Visits.FromM, (h.pos - Ring1.HomeHeatPos).magnitude, 0.5f);
                }
                foreach (var g in Gleaner.All.ToArray()) if (g) Object.DestroyImmediate(g.gameObject); Raider.All.Clear(); Gleaner.All.Clear();
            }
            Ring1Visits.Called = null;
        }

        [Test]
        public void AStraightLineToTheHomeFire_BreakingWhatStandsInIt_IgnoringThePlayer()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
            var fire = HomeHeat.Make(HomeHeat.Tile); var ft = HomeHeat.Tile;                      // the fire: its own lit point in the field (heat 10)
            var onLine = Chest.Make(ft + new Vector2Int(10, 0)); var beside = Chest.Make(ft + new Vector2Int(10, 4)); // one in its way, one 4 m off
            var drill = Chest.Make(ft + new Vector2Int(-60, 0)); Heat.Points.Add(new Heat.Point { pos = drill.Centre, r = 0f, heat = 50f, name = "test" }); // hotter, but not at the start point
            Assert.IsTrue(Ring1Heavy.Goal(out var goal)); Assert.Less((goal - fire.HeatPos).magnitude, 0.01f, "the strongest heat at the start point, read off the field");
            var from = new Vector3(Grid.ToWorld(ft).x + 30f, 0f, Grid.ToWorld(ft).z);
            en = Engineer.Make(from + new Vector3(-6f, 0f, 3f)); Engineer.I = en;                 // the player stands 3 m off its line
            var r = Ring1Heavy.Spawn(from); r.home = from;
            Run(1f); Assert.AreEqual(Ring1Heavy.Speed, (r.pos - from).magnitude, 0.15f, "2 m/s");
            float hp0 = r.hp; Sides.Hit(r, Fight.GunDamage, Vector3.forward, en);
            Assert.AreEqual(hp0 - Fight.GunDamage, r.hp, 1e-3f, "the shot hurts it"); Assert.IsNull(r.r1Foe, "but it does not turn on the shooter"); Assert.IsNull(r.r1Grudge);
            float off = 0f; bool sawBlock = false; float tChest = -1f, tFire = -1f, t = 1f;
            for (; t < 60f && tFire < 0f; t += 0.05f)
            {
                Run(0.05f); off = Mathf.Max(off, Mathf.Abs(r.pos.z - from.z));
                if (tChest < 0f && !onLine.Alive) tChest = t; if (tChest < 0f && (r.pos - from).magnitude > 17f) sawBlock = true;
                if (!fire.Alive) tFire = t;
            }
            Assert.Less(off, 0.01f, "it never leaves its line (the player beside it, the shot)"); Assert.AreEqual(100f, en.hp, 0.01f, "and never touches the player");
            Assert.IsTrue(sawBlock, "it walked up to the chest in its way"); Assert.IsFalse(onLine.Alive, "and broke it");
            // 30 m at 2 m/s; it stops reach (2.6) short of each: chest at 20 m -> there at about 8.5 s, one blow 1.5 s later
            Assert.AreEqual((20f - 0.5f - Ring1Heavy.ReachM) / 2f + Ring1Heavy.HitS, tChest, 1f, "one blow wrecks a normal building");
            Assert.IsTrue(beside.Alive, "what is not on the line stands"); Assert.IsTrue(drill.Alive);
            Assert.IsFalse(fire.Alive, "then it breaks the fire"); Assert.IsFalse(Heat.WarmAt(fire.HeatPos + Vector3.right * 3f), "and the base goes cold");
            float walk = (30f - Ring1Heavy.ReachM) / 2f, blows = Mathf.Ceil(Knobs.Get("ring1_home_break_s", 20f) / Ring1Heavy.Blow) + 1f;
            Assert.AreEqual(walk + blows * Ring1Heavy.HitS, tFire, 1.5f, "the walk plus one blow on the chest and three on the fire");
            Run(2f); Assert.IsTrue(r.r1Leaving, "its job is done: back into the fog");
        }

        [Test]
        public void TheMaths_MostOfItsWalkOfSustainedFire()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
            // the starting gun: fight_fire_rate 10 a second, 1 a shot, clip_rounds 10, 2.2 s to reload from empty
            Assert.AreEqual(10, Fight.Mag); Assert.AreEqual(100f, Ring1Heavy.Hp, 1e-3f, "20 x a raider's 5");
            Assert.AreEqual(100f / 10f + 9f * Fight.ReloadEmptyS, Ring1Heavy.KillS(100f), 1e-3f, "100 shots = 10 mags: 10 s of fire and 9 reloads");
            float ks = Ring1Heavy.KillS(Ring1Heavy.Hp); Assert.AreEqual(29.8f, ks, 0.01f);
            Assert.That(ks / (80f / Ring1Heavy.Speed), Is.InRange(0.6f, 0.9f), "most of an 80 m walk (40 s), not all of it");
            Assert.AreEqual(80f - 59.6f, Ring1Heavy.DiesAtM(80f), 0.05f, "fired on from 80 m out, it dies 20 m from the fire");
            Assert.Less(Ring1Heavy.DiesAtM(50f), 0f, "start at 50 m and it reaches the fire");
            Assert.AreEqual(13.8f, Ring1Heavy.KillS(10f * Ring1Enemy.Hp), 0.01f, "the brief's 10 x would be 14 s");
            Assert.AreEqual(Knobs.GetI("start_clips", 0) * Fight.Mag, Mathf.RoundToInt(Ring1Heavy.Hp / Fight.GunDamage), "it costs every round you start with");
            // really dealt, shot by shot
            var r = Ring1Heavy.Spawn(Grid.ToWorld(T)); int n = 0; while (!r.dead && n < 1000) { Sides.Hit(r, Fight.GunDamage, Vector3.forward, null); n++; }
            Assert.AreEqual(100, n);
        }

        [Test]
        public void TheFeelLayer_HearsAHitAndAKill_OnIt()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
            feelGo = new GameObject("feel test"); var f = feelGo.AddComponent<Feel.Feel>(); en = Engineer.Make(Grid.ToWorld(T)); Engineer.I = en;
            var r = Ring1Heavy.Spawn(en.transform.position + Vector3.forward * 30f);
            f.Step(0.05f); int n0 = Feel.FeelSound.Played;
            Sides.Hit(r, Fight.GunDamage, Vector3.forward, en); f.Step(0.05f);
            Assert.AreEqual(1, f.Raiders.Hits.Count, "a hit on it is a hit for the feel layer"); Assert.AreEqual(0, f.Raiders.Kills.Count); Assert.AreEqual(n0 + 1, Feel.FeelSound.Played, "the ting");
            Sides.Hit(r, r.hp, Vector3.forward, en); f.Step(0.05f);
            Assert.AreEqual(1, f.Raiders.Kills.Count, "and a kill is a kill"); Assert.Greater(Feel.FeelSound.Played, n0 + 1, "the clang");
        }
    }
}
