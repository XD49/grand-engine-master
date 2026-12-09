using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // Ring 1 pass 1, job R6a: sides (build rule 2) and the one enemy (mechanics sheet section 8).
    public class Ring1EnemyTests
    {
        Engineer en;
        static readonly Vector2Int T = new Vector2Int(60, -120); // far from anything the world puts down

        [SetUp] public void Up()
        {
            FreshStatics.Begin(); Grid.Clear(); Raider.All.Clear(); Gleaner.All.Clear(); Raider.PackReset(); Ring1.OnForTest = 1;
            Cmds.Reset(); Players.Reset(); Heat.Points.Clear(); Ruin.ClearAll();
        }
        [TearDown] public void Down()
        {
            Quiet();
            foreach (var g in Gleaner.All.ToArray()) if (g) Object.DestroyImmediate(g.gameObject);
            if (en) Object.DestroyImmediate(en.gameObject);
            Engineer.I = null; en = null;
            Ruin.ClearAll(); Raider.All.Clear(); Gleaner.All.Clear(); Raider.PackReset(); Grid.Clear(); Cmds.Reset(); Players.Reset(); Heat.Points.Clear(); Knobs.Reload(); FreshStatics.End();
        }
        static void Quiet() => UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true; // rubble, gibs and Remove use Destroy
        static Vector3 W(Vector2Int t, float dx, float dz = 0f) => Grid.ToWorld(t) + new Vector3(dx, 0f, dz);
        static void Run(float secs, float dt = 0.05f) { for (float t = 0f; t < secs; t += dt) { Raider.StepAll(dt); Cmds.ApplyAll(); Players.Tick(dt); } }

        [Test]
        public void R6a_OnePick_NearestBuildingOfAnotherSide_TieMoreHeat_FighterIn12m_ShooterFirst()
        {
            var a = Chest.Make(T + new Vector2Int(5, 0));
            var b = Chest.Make(T + new Vector2Int(-5, 0));
            var far = Chest.Make(T + new Vector2Int(0, 9));
            var mine = Chest.Make(T + new Vector2Int(0, 2)); mine.fightSide = Side.Raiders; // same side as the enemy: never a target
            var r = Ring1Enemy.Spawn(1, W(T, 0f))[0];
            Heat.Points.Add(new Heat.Point { pos = b.Centre, r = 4f, heat = 15f, name = "test" });
            Assert.AreSame(b, Sides.Pick(r, 12f, 25f, null), "same distance: the one with more heat (read off the field)");
            Heat.Points.Clear(); Heat.Points.Add(new Heat.Point { pos = far.Centre, r = 4f, heat = 50f, name = "test" });
            var p = Sides.Pick(r, 12f, 25f, null);
            Assert.IsTrue(p == a || p == b, "nearest first, whatever its heat"); Assert.AreNotSame(mine, p);

            en = Engineer.Make(W(T, 0f, 11f)); Engineer.I = en;
            Assert.AreSame(en, Sides.Pick(r, 12f, 25f, null), "a player within 12 m comes before any building");
            en.transform.position = W(T, 0f, 20f);
            Assert.AreNotSame(en, Sides.Pick(r, 12f, 25f, null), "20 m off: buildings again");
            Sides.Hit(r, 0.1f, Vector3.forward, en);
            Assert.AreSame(en, r.r1Foe, "shot: it turns on the shooter"); Assert.AreSame(en, Sides.Pick(r, 12f, 25f, r.r1Grudge), "and keeps them within 25 m");
            int hits = Sides.Hits; Sides.Hit(a, 5f, Vector3.forward, en); Assert.AreEqual(hits, Sides.Hits, "our building is ours: no friendly fire");
            Sides.Hit(mine, 5f, Vector3.forward, r); Assert.AreEqual(hits, Sides.Hits, "nor between raiders and theirs");
        }

        [Test]
        public void R6a_Enemy_DestroysBelt2s_Building8s_Home20s_ThenTheyExplodeAndGo()
        {
            Knobs.Set("ring1_enemy_wreck_time_k", 1f); // RAID-FIX-1: this test pins the old wreck times (RaidFix1Tests checks the 2.5x)
            Quiet();
            var belt = BeltTile.Make(T, 0);
            Assert.AreEqual(Side.Ours, belt.fightSide);
            var r = Ring1Enemy.Spawn(1, W(T, 0f, -1.2f))[0];
            Run(1.2f); Assert.IsTrue(belt.Alive, "not yet"); Run(1.6f);
            Assert.IsFalse(belt.Alive, "a belt tile goes in about 2 s");
            Object.DestroyImmediate(r.view.gameObject);

            var c = Chest.Make(T + new Vector2Int(0, 6));
            r = Ring1Enemy.Spawn(1, W(T + new Vector2Int(0, 6), 0f, -1.2f))[0];
            Run(7f); Assert.IsTrue(c.Alive, "under 8 s: standing"); Run(1.6f); Assert.IsFalse(c.Alive, "8 s: destroyed");
            Object.DestroyImmediate(r.view.gameObject);

            var ht = T + new Vector2Int(0, 12);
            var home = HomeHeat.Make(ht); // R11: it puts its own lit point in the field
            r = Ring1Enemy.Spawn(1, W(ht, 0f, -1.2f))[0];
            Run(18f); Assert.IsTrue(home.Alive, "under 20 s: standing"); Assert.IsTrue(Heat.WarmAt(W(ht, 3f)));
            Run(3f); Assert.IsFalse(home.Alive, "20 s: the home heat source is gone"); Assert.IsFalse(Heat.WarmAt(W(ht, 3f)), "and the base goes cold");
            en = Engineer.Make(W(ht, 0f, 6f)); Engineer.I = en;
            Run(1f); Assert.IsTrue(r.r1Leaving, "no building of the site left: the raid is over, even with the player near"); Assert.AreEqual(100f, en.hp, 0.01f);
            Run(3f); Assert.IsTrue(r.dead, "it goes back where it came from and is gone");
        }

        [Test]
        public void R6a_FourHitsKillThePlayer_FivePistolHitsKillIt_Speed5()
        {
            Knobs.Set("ring1_pace_v2", 0); // PLAY-2: the R6a speed itself (pace v2 multiplies it, Play2Tests)
            Quiet();
            en = Engineer.Make(W(T, 0f, 8f)); Engineer.I = en;
            var site = Chest.Make(T + new Vector2Int(0, -30)); // a site to raid (with none left, they leave)
            var r = Ring1Enemy.Spawn(1, W(T, 0f))[0];
            var at = r.pos; Run(0.5f); // HARD-1: 7 m/s would close the 8 m inside a second
            Assert.AreEqual(Knobs.Get("ring1_enemy_speed", 7f) * 0.5f, (r.pos - at).magnitude, 0.4f, "ring1_enemy_speed, at the player 8 m off");
            int hitsTaken = 0; float hp = en.hp;
            for (float t = 0f; t < 10f && !en.Dead; t += 0.05f) { Run(0.05f); if (en.hp < hp - 0.01f) hitsTaken++; hp = en.hp; }
            Assert.IsTrue(en.Dead, "it kills the player"); Assert.AreEqual(4, hitsTaken, "in 4 hits");

            Knobs.Set("ring1_enemy_plates", 0); // RAID-4: the bare body's rule (with plates it is 7: Raid4Tests)
            var r2 = Ring1Enemy.Spawn(1, W(T, 30f))[0];
            for (int i = 0; i < 4; i++) Sides.Hit(r2, Fight.GunDamage, Vector3.forward, null);
            Assert.IsFalse(r2.dead, "4 hits: still up");
            Sides.Hit(r2, Fight.GunDamage, Vector3.forward, null);
            Assert.IsTrue(r2.dead, "5 pistol hits"); Assert.AreEqual(1, Ring1Enemy.Alive);
        }
    }
}
