using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // RAID-4: targets that hurt (heat source, then the middle of a belt run, then the nearest building) and armour plates.
    public class Raid4Tests
    {
        Engineer en;
        static readonly Vector2Int T = new Vector2Int(60, -120); // far from anything the world puts down

        [SetUp] public void Up()
        {
            FreshStatics.Begin(); Grid.Clear(); Raider.All.Clear(); Gleaner.All.Clear(); Raider.PackReset(); Ring1.OnForTest = 1; Knobs.Reload();
            Cmds.Reset(); Players.Reset(); Heat.Points.Clear(); Ruin.ClearAll(); Belts.Reset();
        }
        [TearDown] public void Down()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
            foreach (var g in Gleaner.All.ToArray()) if (g) Object.DestroyImmediate(g.gameObject);
            if (en) Object.DestroyImmediate(en.gameObject);
            Engineer.I = null; en = null; GrandEngine.Raider4Bench.Raider4Pieces.Clear();
            Ruin.ClearAll(); Raider.All.Clear(); Gleaner.All.Clear(); Raider.PackReset(); Grid.Clear(); Cmds.Reset(); Players.Reset(); Heat.Points.Clear(); Belts.Reset(); Knobs.Reload(); FreshStatics.End();
        }
        static Vector3 W(Vector2Int t, float dx, float dz = 0f) => Grid.ToWorld(t) + new Vector3(dx, 0f, dz);
        IFighter Pick(Raider r) => Sides.Pick(r, Ring1Enemy.AggroM, Ring1Enemy.LoseM, null, true, true);

        [Test]
        public void Raid4_Targets_HeatSourceFirst_ThenTheMiddleOfABeltRun_ThenTheNearest_AndThePlayerInRangeStillPulls()
        {
            Knobs.Set("ring1_enemy_commit_s", 0f); // the pick order itself (PLAY-0b's commit rule has its own test)
            var near = Chest.Make(T + new Vector2Int(3, 0));
            var stove = Chest.Make(T + new Vector2Int(-12, 0));
            var run = new BeltTile[5];
            for (int i = 0; i < 5; i++) run[i] = BeltTile.Make(T + new Vector2Int(-2 + i, 6), 1);
            var r = Ring1Enemy.Spawn(1, W(T, 0f))[0];
            Belts.Ensure(); Assert.AreEqual(5, run[0].line.tiles.Count, "the five tiles are one run");
            BeltTile mid = null; foreach (var t in run) if (Sides.MidOfRun(t)) { Assert.IsNull(mid, "one middle tile"); mid = t; }
            Assert.IsNotNull(mid); Assert.AreEqual(2, mid.index);

            Heat.Points.Add(new Heat.Point { pos = stove.Centre, r = 4f, heat = 15f, name = "test" });
            Assert.AreSame(stove, Pick(r), "(a) the building that gives off heat, though it is four times as far as the chest");
            Assert.AreSame(near, Sides.Pick(r, 12f, 25f, null), "the plain pick is unchanged: the nearest");
            Heat.Points.Clear();
            Assert.AreSame(mid, Pick(r), "(b) no heat source: the middle tile of the belt run, though the chest is nearer");
            Grid.Remove(mid); Belts.Reset();
            var p = Pick(r); Assert.IsTrue(p == near || p is BeltTile, "the run is cut: what is left is short runs and the chest");
            foreach (var t in run) if (t != mid) Grid.Remove(t);
            Belts.Reset(); Assert.AreSame(near, Pick(r), "(c) nothing special left: the nearest building");

            Heat.Points.Add(new Heat.Point { pos = stove.Centre, r = 4f, heat = 15f, name = "test" });
            Knobs.Set("ring1_enemy_w_heat", 1); Knobs.Set("ring1_enemy_w_belt", 1);
            Assert.AreSame(near, Pick(r), "all weights 1: the nearest again");
            Knobs.Reload(); Knobs.Set("ring1_enemy_target_smart", 0); Knobs.Set("ring1_enemy_commit_s", 0f);
            r.r1Foe = null; Raider.StepAll(0.05f); Assert.AreSame(near, r.r1Foe, "ring1_enemy_target_smart 0: the raider goes for the nearest");
            Knobs.Reload(); r.r1Foe = null; Raider.StepAll(0.6f); Assert.AreSame(stove, r.r1Foe, "smart (as shipped): the raider goes for the heat source");

            en = Engineer.Make(W(T, 0f, 11f)); Engineer.I = en;
            Assert.AreSame(en, Pick(r), "a player within 12 m still comes before any building");
        }

        [Test]
        public void Raid4_Plates_TakeTheFirstHits_FallOneByOne_AndTheKillTakesAboutHalfAgainAsLong()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
            float d = Fight.GunDamage; int body = Knobs.GetI("ring1_enemy_hits", 5);
            var r = Ring1Enemy.Spawn(1, W(T, 0f))[0];
            Assert.AreEqual(4, r.PlatesOn); Assert.AreEqual(2f * d, r.Armour, 1e-4f, "4 plates of half a pistol hit each");
            float hp0 = r.hp; int parts = r.view && r.view.r4 ? r.view.r4.Rig.ArmourOn : -1;
            Sides.Hit(r, d * 0.4f, Vector3.forward, null); Assert.AreEqual(4, r.PlatesOn, "a weak hit dents the first plate");
            Sides.Hit(r, d * 0.2f, Vector3.forward, null); Assert.AreEqual(3, r.PlatesOn, "the first plate is off"); Assert.AreEqual(hp0, r.hp, "the body took nothing");
            if (parts > 0) Assert.Less(r.view.r4.Rig.ArmourOn, parts, "an armour part left the body");
            Sides.Hit(r, d, Vector3.forward, null); Assert.AreEqual(1, r.PlatesOn, "a full hit takes two plates");
            Sides.Hit(r, d, Vector3.forward, null); Assert.AreEqual(0, r.PlatesOn); Assert.AreEqual(hp0, r.hp, "the hit that breaks the last plate does not reach the body");
            if (parts > 0) Assert.AreEqual(0, r.view.r4.Rig.ArmourOn, "no armour part left on the body");
            for (int i = 0; i < body - 1; i++) Sides.Hit(r, d, Vector3.forward, null);
            Assert.IsFalse(r.dead, "one hit short"); Sides.Hit(r, d, Vector3.forward, null); Assert.IsTrue(r.dead, "then the body's own hits kill it");

            int Count() { var x = Ring1Enemy.Spawn(1, W(T, 8f))[0]; int n = 0; while (!x.dead && n < 99) { Sides.Hit(x, d, Vector3.forward, null); n++; } return n; }
            int with = Count(); Knobs.Set("ring1_enemy_plates", 0); int without = Count();
            Assert.AreEqual(body, without, "ring1_enemy_plates 0: the raider as it was"); Assert.AreEqual(7, with);
            Assert.AreEqual(with, Ring1Enemy.HitsToKill(d) + 2, "HitsToKill (plates 0 now) + the 2 hits of armour");
            float before = (without - 1) / Fight.FireRate, after = (with - 1) / Fight.FireRate; // the first shot lands at once; the rest one fire interval apart
            Assert.That(after / before, Is.InRange(1.4f, 1.6f), "time to kill up by about half, not double");
        }
    }
}
