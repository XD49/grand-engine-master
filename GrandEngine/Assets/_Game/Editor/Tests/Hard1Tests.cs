using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // HARD-1: ring 1 made harder, each item on its own knob (0 = the old rule).
    public class Hard1Tests
    {
        const float Dt = 0.1f;
        static readonly Vector2Int T = new Vector2Int(60, -120); // far from anything the world puts down
        Engineer en; System.Collections.Generic.List<Heat.Point> points;

        [SetUp] public void Up()
        {
            points = new System.Collections.Generic.List<Heat.Point>(Heat.Points);
            FreshStatics.Begin(); Grid.Clear(); Knobs.Reload(); Building.SleepOn = true; Ring1.OnForTest = 1;
            Knobs.Set("ring1_build_circle", 0);
            Cmds.Reset(); Players.Reset(); Sack.Reset(); FieldBurner.Reset(); Heat.Points.Clear(); Ruin.ClearAll();
            Raider.All.Clear(); Raider.PackReset();
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true; // ruins and raiders Destroy in edit mode
        }
        [TearDown] public void Down()
        {
            if (en) Object.DestroyImmediate(en.gameObject);
            Engineer.I = null; en = null;
            foreach (var r in Object.FindObjectsByType<Ruin>()) Object.DestroyImmediate(r.gameObject);
            Ruin.All.Clear(); Raider.All.Clear(); Raider.PackReset(); Grid.Clear(); Knobs.Reload(); Cmds.Reset(); Players.Reset(); Sack.Reset(); FieldBurner.Reset();
            Ring1.OnForTest = -1; FreshStatics.End(); Heat.Points.Clear(); Heat.Points.AddRange(points);
        }
        Engineer Player(Vector3 at) { en = Engineer.Make(at); Engineer.I = en; return en; }
        void MoveTo(Vector3 p) { var cc = en.GetComponent<CharacterController>(); if (cc) cc.enabled = false; en.transform.position = p; }
        static void Send(Cmd c) { Cmds.Send(c); Cmds.ApplyAll(); }

        [Test]
        public void Hard1_Repair_HalfThePrice_RoundedUp_AtLeast2_Takes6s()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true; // rubble Destroy in edit mode
            Assert.AreEqual(6f, Ring1Hold.RepairS, 1e-4f, "ring1_repair_s 6");
            Player(Grid.ToWorld(T) + new Vector3(1.2f, 0f, 0f));
            var b = FieldBurner.Make(T); Ruin.Break(b); var r = Ruin.At(T);
            Assert.AreEqual(FieldBurner.PointNameC, r.stove);
            int price = Ring1Hold.PriceOf(r); Assert.Greater(price, 0, "the burner has a ring 1 price");
            int cost = Mathf.Max(2, Mathf.CeilToInt(price * 0.5f));
            Assert.AreEqual(cost, Ring1Hold.ScrapCostFor(r), "half the price, rounded up");
            for (int i = 0; i < cost - 1; i++) en.Add(OreType.Scrap);
            Send(new Cmd { kind = CmdKind.Rebuild, tile = T, b = 1 }); Assert.IsNotNull(Ruin.At(T), "one scrap short: no repair");
            en.Add(OreType.Scrap);
            Send(new Cmd { kind = CmdKind.Rebuild, tile = T, b = 1 }); Assert.IsNull(Ruin.At(T), "repaired"); Assert.AreEqual(0, en.CountOf(OreType.Scrap), "all paid");

            Knobs.Set("ring1_repair_share", 0.01f); Assert.AreEqual(2, Ring1Hold.ScrapCostFor(r), "never under ring1_repair_min_scrap");
            Knobs.Set("ring1_repair_share", 0); Knobs.Set("ring1_repair_scrap", 3); Assert.AreEqual(3, Ring1Hold.ScrapCostFor(r), "0 = the old flat cost");
        }

        [Test]
        public void Hard1_Health_ComesBackOnlyAtTheBunk()
        {
            Ring1.SetHeat(); Stove.SyncHeat(HomeHeat.PointNameC);
            Player(Ring1.BunkPos); var ps = Players.Get(0); ps.hp = 50f;
            for (int i = 0; i < 100; i++) Players.Tick(Dt);
            Assert.AreEqual(50f + 10f * Ring1Hold.BunkHeal, ps.hp, 0.1f, "at the bunk: ring1_bunk_heal_hps a second (FUN-1d 0.5)");

            var hot = Ring1.BunkPos + new Vector3(0f, 0f, 20f);
            Heat.Points.Add(new Heat.Point { pos = hot, r = 3f, heat = 10f, name = "test" });
            MoveTo(hot); Assert.IsFalse(Ring1Hold.AtBunk(hot)); Assert.IsFalse(Ring1Hold.AtBunkHeal(hot));
            float hp = ps.hp; for (int i = 0; i < 100; i++) Players.Tick(Dt);
            Assert.AreEqual(hp, ps.hp, 0.01f, "warm by a fire but not the bunk: nothing back");

            Knobs.Set("ring1_heal_bunk_only", 0); MoveTo(hot);
            float h2 = ps.hp; for (int i = 0; i < 100; i++) Players.Tick(Dt);
            Assert.Greater(ps.hp, h2 + 1f, "knob 0: the old creep while the warmth is full");
        }

        [Test]
        public void Hard1_BunkSpot_OnlyHoldsYouJustAboveFreezing()
        {
            Ring1.SetHeat(); Heat.Points.RemoveAll(p => p.name == HomeHeat.PointNameC); // only the bunk's spot
            Player(Ring1.BunkPos); var ps = Players.Get(0);
            Assert.IsTrue(Heat.WarmAt(Ring1.BunkPos)); Assert.IsFalse(Heat.HotAt(Ring1.BunkPos), "warm, but no heat in it");
            Players.Tick(Dt); float full = WarmthMeter.Max(0);
            for (int i = 0; i < 1200; i++) Players.Tick(Dt);
            Assert.AreEqual(WarmthMeter.BunkFloor, ps.warm, 0.01f, "a full meter runs down to the floor and holds");
            Assert.Greater(ps.hp, 0f); Assert.IsFalse(ps.Dead, "never freezes there");
            ps.warm = 0.01f; for (int i = 0; i < 50; i++) Players.Tick(Dt);
            Assert.AreEqual(WarmthMeter.BunkFloor, ps.warm, 0.01f, "an empty meter is lifted to the floor, no higher");

            Heat.Points.Add(new Heat.Point { pos = Ring1.BunkPos, r = 3f, heat = 10f, name = "test" }); // a lit fire covering the bunk
            for (int i = 0; i < 200; i++) Players.Tick(Dt);
            Assert.AreEqual(full, ps.warm, 0.01f, "real heat fills it");

            Heat.Points.RemoveAll(p => p.name == "test"); Knobs.Set("ring1_bunk_cold", 0); ps.warm = 1f;
            for (int i = 0; i < 200; i++) Players.Tick(Dt);
            Assert.AreEqual(full, ps.warm, 0.01f, "knob 0: the bunk refills like any warmth");
        }

        [Test]
        public void Hard1_Fall_DropsPocketsWithTheSack_HomeFireLosesHalf()
        {
            var at = Grid.ToWorld(T); Player(at);
            var h = HomeHeat.Make(T + new Vector2Int(-20, 0)); h.Wake(); h.Tick(0.1f);
            Assert.IsTrue(h.Lit);
            float burn = h.StoveBurnS, before = h.Coal * burn + h.burnLeft;
            en.Add(OreType.Iron); en.Add(OreType.Iron); en.Add(OreType.Scrap); en.Add(OreType.Scrap); en.Add(OreType.Scrap);
            Players.Hurt(0, 1000f);
            Assert.IsTrue(Players.Get(0).Dead);
            Assert.AreEqual(0, en.carry.Count, "nothing stays with you");
            Assert.AreEqual(1, Sack.Drops.Count); Assert.AreEqual(5, Sack.Drops[0].ore.Count, "sack and pockets lie where you fell");
            float after = h.Coal * burn + h.burnLeft;
            Assert.AreEqual(before * 0.5f, after, 0.5f, "the home fire lost half its fuel");
            Assert.IsTrue(h.Lit, "it still burns");

            Players.Reset(); MoveTo(at); Sack.Step();
            Assert.AreEqual(3, en.CountOf(OreType.Scrap), "the pockets come back when you walk over them");
            Assert.AreEqual(2, en.CountOf(OreType.Iron));

            Knobs.Set("ring1_death_drop_pockets", 0); Knobs.Set("ring1_death_fuel_loss", 0);
            float b2 = h.Coal * burn + h.burnLeft;
            Players.Hurt(0, 1000f);
            Assert.AreEqual(3, en.CountOf(OreType.Scrap), "knob 0: the pockets stay with you"); Assert.AreEqual(0, en.CountOf(OreType.Iron), "the sack still drops");
            Assert.AreEqual(b2, h.Coal * burn + h.burnLeft, 0.01f, "knob 0: the fire keeps its fuel");
        }

        [Test]
        public void Hard1_Enemy_7ms_Turns90DegASecond()
        {
            Knobs.Set("ring1_pace_v2", 0); // PLAY-2: the HARD-1 speed itself (pace v2 multiplies it, Play2Tests)
            en = Engineer.Make(Grid.ToWorld(T) + new Vector3(0f, 0f, -20f)); Engineer.I = en; // behind it
            Knobs.Set("ring1_enemy_turn_brake", 1f); // PLAY-0: the brake off, so this reads the top speed
            Chest.Make(T + new Vector2Int(0, -40));
            var r = Ring1Enemy.Spawn(1, Grid.ToWorld(T))[0];
            r.rot = Quaternion.LookRotation(Vector3.forward); // facing away from the player
            var p0 = r.pos;
            for (int i = 0; i < 10; i++) { Raider.StepAll(0.05f); Cmds.ApplyAll(); }
            Assert.AreEqual(7f * 0.5f, (r.pos - p0).magnitude, 0.3f, "7 m/s");
            float yaw = Vector3.Angle(Vector3.forward, r.rot * Vector3.forward);
            Assert.LessOrEqual(yaw, 45f + 3f, "in half a second it turned no more than 45 degrees");
            Assert.Greater(yaw, 10f, "but it does turn");
        }

        // PLAY-0: a player standing still inside its turn circle was circled forever (7 m/s at 90 deg/s = a 4.5 m circle, reach 1.6 m).
        // With the turn brake it closes in; with the brake off (1) it never gets in reach (the bug, kept as the knob's off state).
        [TestCase(0.3f, true)]
        [TestCase(1f, false)]
        public void Play0_Enemy_BrakesInTheTurn_AndReachesAStillPlayer(float brake, bool reaches)
        {
            Knobs.Set("ring1_enemy_turn_brake", brake);
            var c = Grid.ToWorld(T);
            en = Engineer.Make(c + new Vector3(3f, 0f, 0f)); Engineer.I = en; // 3 m to its side, standing still
            Chest.Make(T + new Vector2Int(0, -40)); // a building of ours far off, so the raid is not over
            var r = Ring1Enemy.Spawn(1, c)[0];
            r.rot = Quaternion.LookRotation(Vector3.forward); // running past at full speed, the player square to it
            float best = 99f, reach = Knobs.Get("ring1_enemy_reach_m", 1.6f);
            for (int i = 0; i < 160 && best > reach; i++) { Raider.StepAll(0.05f); Cmds.ApplyAll(); var d = r.pos - en.transform.position; d.y = 0f; best = Mathf.Min(best, d.magnitude); }
            if (reaches) Assert.LessOrEqual(best, reach, "it brakes in the turn and gets in reach within 8 s");
            else Assert.Greater(best, reach, "without the brake it only circles");
        }

        // PLAY-0b (Lead call): a raider keeps the building it picked until it is wrecked or ring1_enemy_commit_s passes (0 = the old re-pick)
        [TestCase(6f)]
        [TestCase(0f)]
        public void Play0b_Enemy_KeepsItsBuilding_UntilTheCommitRunsOut(float commit)
        {
            Knobs.Set("ring1_enemy_commit_s", commit);
            var c = Grid.ToWorld(T);
            en = Engineer.Make(c + new Vector3(0f, 0f, 300f)); Engineer.I = en; // far out of its reach: only buildings count
            var a = Chest.Make(T + new Vector2Int(20, 0)); var b = Chest.Make(T + new Vector2Int(-60, 0));
            var r = Ring1Enemy.Spawn(1, c)[0];
            for (int i = 0; i < 12; i++) { Raider.StepAll(0.05f); Cmds.ApplyAll(); }
            Assert.AreSame(a, r.r1Foe, "it picks the nearer building");
            r.pos = Grid.ToWorld(T + new Vector2Int(-58, 0)); // now the other one is right beside it
            for (int i = 0; i < 30; i++) { Raider.StepAll(0.05f); Cmds.ApplyAll(); }
            if (commit > 0f) Assert.AreSame(a, r.r1Foe, "it keeps the building it picked");
            else { Assert.AreSame(b, r.r1Foe, "commit 0: it re-picks at once"); return; }
            for (int i = 0; i < 120; i++) { Raider.StepAll(0.05f); Cmds.ApplyAll(); }
            Assert.AreSame(b, r.r1Foe, "after ring1_enemy_commit_s it picks again");
        }

        // PLAY-0b (Lead call): the home fire's repair costs ring1_repair_home_scrap (10); other buildings keep the share rule
        [Test]
        public void Play0b_HomeRepair_Costs10Scrap()
        {
            var g = new GameObject("ruin"); var home = g.AddComponent<Ruin>(); home.stove = HomeHeat.PointNameC;
            var g2 = new GameObject("ruin2"); var other = g2.AddComponent<Ruin>(); other.kind = BKind.Belt;
            Assert.AreEqual(10, Ring1Hold.ScrapCostFor(home));
            Assert.AreEqual(Mathf.Max(Knobs.GetI("ring1_repair_min_scrap", 2), Mathf.CeilToInt(Ring1Hold.PriceOf(other) * Knobs.Get("ring1_repair_share", 0.5f) - 1e-4f)), Ring1Hold.ScrapCostFor(other));
            Object.DestroyImmediate(g); Object.DestroyImmediate(g2);
        }
    }
}
