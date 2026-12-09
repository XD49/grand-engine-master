using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // TUR-1 (Coder 4): the first base turret in ring 1, behind ring1_turret_on (ships 0). Work order:
    // reports/session-log/2026-12-10 TUR-1 plan.md. Tests 1-11 of the plan, plus the home-circle rule (director 12-09).
    public class Tur1Tests
    {
        static readonly Vector2Int T = new Vector2Int(60, -120); // far from anything the world puts down
        Engineer en; int clips0; System.Collections.Generic.List<Heat.Point> points;
        System.Action<Turret, float> fire0; System.Func<int, int, int> take0;

        [SetUp] public void Up()
        {
            Q();
            points = new System.Collections.Generic.List<Heat.Point>(Heat.Points);
            FreshStatics.Begin(); Grid.Clear(); Knobs.Reload(); Ring1.OnForTest = 1;
            Cmds.Reset(); Players.Reset(); Heat.Points.Clear(); Ruin.ClearAll(); Ring1Visits.Reset(); TurretFire.Reset(); Turret1.OpenedLines = 0; // a counter: an earlier test leaves it up
            Raider.All.Clear(); Gleaner.All.Clear(); Raider.PackReset(); Turret.All.Clear();
            Knobs.Set("ring1_turret_on", 1); Knobs.Set("ring1_build_circle", 0); Knobs.Set("ring1_turret_acc", 1f);
            clips0 = Fight.Clips; fire0 = Turret.FireTick; take0 = Turret.TakeHeldClips;
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true; // ruins, rubble, tracers and raiders Destroy in edit mode
        }
        [TearDown] public void Down()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
            foreach (var g in Gleaner.All.ToArray()) if (g) Object.DestroyImmediate(g.gameObject);
            if (en) Object.DestroyImmediate(en.gameObject);
            Engineer.I = null; en = null; Turret1.OpenedLines = 0; Ring1Visits.Reset();
            foreach (var r in Object.FindObjectsByType<Ruin>()) Object.DestroyImmediate(r.gameObject);
            Ruin.ClearAll(); Raider.All.Clear(); Gleaner.All.Clear(); Raider.PackReset(); Grid.Clear(); Turret.All.Clear(); TurretFire.Reset();
            Cmds.Reset(); Players.Reset(); Ring1Visits.Reset(); Knobs.Reload(); Hud.ClearMakeCache();
            Fight.Clips = clips0; Turret.FireTick = fire0; Turret.TakeHeldClips = take0;
            FreshStatics.End(); Heat.Points.Clear(); Heat.Points.AddRange(points);
        }

        static void Q() => UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true; // ruins, rubble, tracers and raiders Destroy in edit mode
        Engineer Player(Vector3 at) { en = Engineer.Make(at); Engineer.I = en; return en; }
        static Vector3 W(Vector2Int t, float dx, float dz = 0f) => Grid.ToWorld(t) + new Vector3(dx, 0f, dz);
        static void Warm(Vector3 at, float r = 30f) => Heat.Points.Add(new Heat.Point { pos = at, r = r, heat = 0f, name = "test" });
        static void Send(Cmd c) { Cmds.Send(c); Cmds.ApplyAll(); }
        static void Fire(Turret t, float secs) { for (float s = 0f; s < secs - 1e-4f; s += Sim.Dt) Turret.FireTick(t, Sim.Dt); }
        static void Run(float secs, float dt = 0.05f) { for (float t = 0f; t < secs; t += dt) { Raider.StepAll(dt); Cmds.ApplyAll(); Players.Tick(dt); } }
        static Ring1Visits.Site Raid3() => new Ring1Visits.Site { came = 2 }; // the site's third visit, no heat extra
        static Craft.Recipe Row(string id) => System.Array.Find(Craft.Builds, r => r.id == id);

        // 1
        [Test]
        public void Tur1_Off_IsToday()
        {
            Q();
            Knobs.Set("ring1_turret_on", 0);
            Ring1Visits.Visits = 5; Ring1Visits.HomeVisits = 5;
            var r1 = Row(Turret1.RecipeId); Assert.IsNotNull(r1, "recipes.csv row turret_r1");
            Assert.IsFalse(r1.On, "switch 0: the ring 1 turret never shows, whatever the raids");
            int ol0 = Turret1.OpenedLines; Turret1.OnVisit(); Assert.AreEqual(ol0, Turret1.OpenedLines, "no unlock line");
            var t = Turret.Make(T, 0);
            Assert.AreEqual(Sides.BreakHp(t), t.MaxHp, "the plain ring 1 building hp (no turret hp)");
            Assert.AreEqual(2, Ring1Visits.SizeAt(Raid3()), "raid cap still ring1_visit_grow_max 2, turret or not");
            Assert.IsNull(Turret1.PlaceWhy(new Vector2Int(400, 400)), "no home rule");
            Assert.AreEqual(18f, TurretFire.Range, 1e-4f, "the old turret_range_m");
            var raider = Ring1Enemy.Spawn(1, W(T, 30f))[0];
            Sides.Hit(raider, 0.1f, Vector3.forward, t);
            Assert.AreNotSame(t, raider.r1Foe, "switch 0: a building shooter does not turn a raider (the old by.Mobile gate)");
        }

        // 2
        [Test]
        public void Tur1_Recipe_ShowsAfterRaid2_NotBefore()
        {
            Q();
            var r1 = Row(Turret1.RecipeId);
            int bars = 0, scrap = 0; foreach (var o in r1.ins) { if (o == OreType.IronBar) bars++; else if (o == OreType.Scrap) scrap++; }
            Assert.AreEqual(24, bars, "24 iron bars"); Assert.AreEqual(12, scrap, "12 scrap"); Assert.AreEqual(36, r1.ins.Length, "nothing else");
            Assert.AreSame(r1, Craft.For(BKind.Turret), "under ring 1 the turret is built from the ring 1 row");
            int lines = 0; System.Action<string, string> seen = (a, b) => { if (b == "Turret") lines++; };
            var opened0 = Unlocks.Opened; Unlocks.Opened = (System.Action<string, string>)System.Delegate.Combine(opened0, seen);
            try
            {
                Ring1Visits.HomeVisits = 1; Turret1.OnVisit();
                Assert.IsFalse(r1.On, "after raid 1: hidden"); Assert.AreEqual(0, lines);
                Ring1Visits.HomeVisits = 2; Turret1.OnVisit();
                Assert.IsTrue(r1.On, "raid 2 has come: it shows"); Assert.AreEqual(1, lines, "one loud line, one word");
                Ring1Visits.HomeVisits = 3; Turret1.OnVisit(); Assert.AreEqual(1, lines, "said once");
                Assert.IsFalse(Row("turret").On, "the old copper turret row stays hidden under the switch");
            }
            finally { Unlocks.Opened = opened0; }
            Ring1Make.Held.Clear();
            Ring1Visits.HomeVisits = 0; Hud.ClearMakeCache();
            // holding iron bars must not announce the turret (it opens by raids, not by a material)
            string said = null; var o0 = Unlocks.Opened; Unlocks.Opened = (a, b) => said = b;
            try { Ring1Make.OnHeld(OreType.IronBar); } finally { Unlocks.Opened = o0; }
            Assert.IsTrue(said == null || !said.Contains("Gun turret") && !said.Contains("Turret"), "bars do not name the turret: " + said);
        }

        // 3
        [Test]
        public void Tur1_Feed_HoldE_TakesClipsFromPockets_Max3()
        {
            Q();
            var t = Turret.Make(T, 0);
            Player(W(T, -1.5f));
            Fight.Clips = 4;
            Send(new Cmd { kind = CmdKind.FeedTurret, id = t.id });
            Assert.AreEqual(3 * Turret.ClipRounds, t.rounds, "3 clips in (turret_clips_max 3)");
            Assert.AreEqual(1, Fight.Clips, "one stays in the pockets");
            Assert.IsTrue(t.Full);
            Send(new Cmd { kind = CmdKind.FeedTurret, id = t.id, b = 1 });
            Assert.AreEqual(1, Fight.Clips, "full: nothing taken");
        }

        // 4
        [Test]
        public void Tur1_Empty_NoShot_NoTracer_DryClick()
        {
            Q();
            var t = Turret.Make(T, 0); Warm(t.Centre);
            var r = Ring1Enemy.Spawn(1, t.Centre + new Vector3(0f, 0f, 6f))[0]; // straight ahead (yaw 0)
            int hits = Sides.Hits;
            Fire(t, 3f);
            Assert.AreEqual(0, TurretFire.Shots, "empty: no shot (and so no tracer)");
            Assert.AreEqual(hits, Sides.Hits, "nothing hit");
            Assert.That(TurretFire.DryClicks, Is.InRange(2, 4), "a dry click about once a second");
            Assert.AreEqual(r.id, t.targetId, "it still aims at what it would shoot");
        }

        // 5
        [Test]
        public void Tur1_Cold_OutsideWarm_NoTurnNoFire_WarmItFires()
        {
            Q();
            var t = Turret.Make(T, 0); t.Load(3);
            Ring1Enemy.Spawn(1, t.Centre + new Vector3(8f, 0f, 0f)); // east: it would have to turn 90 degrees
            Assert.IsTrue(Turret1.Cold(t), "no warm point here");
            Fire(t, 3f);
            Assert.AreEqual(0f, t.yaw, 1e-4f, "frozen: the head does not turn");
            Assert.AreEqual(0, TurretFire.Shots); Assert.AreEqual(0, t.targetId);
            Warm(t.Centre);
            Assert.IsFalse(Turret1.Cold(t));
            Fire(t, 4f);
            Assert.Greater(TurretFire.Shots, 0, "warm: it turns and fires");
            Knobs.Set("ring1_turret_needs_warm", 0); Heat.Points.Clear(); int s0 = TurretFire.Shots; Fire(t, 2f);
            Assert.Greater(TurretFire.Shots, s0, "ring1_turret_needs_warm 0: it fires anywhere");
        }

        // 6
        [Test]
        public void Tur1_Fires_At1PerSecond_Within14m_Turns45()
        {
            Q();
            var t = Turret.Make(T, 0); t.Load(3); Warm(t.Centre);
            Assert.AreEqual(14f, TurretFire.Range, 1e-4f);
            var far = Ring1Enemy.Spawn(1, t.Centre + new Vector3(15f, 0f, 0f))[0];
            Fire(t, 1f); Assert.AreEqual(0, t.targetId, "15 m: out of range"); Assert.AreEqual(0, TurretFire.Shots);
            far.pos = t.Centre + new Vector3(10f, 0f, 0f); far.prevPos = far.pos; // 10 m east
            Fire(t, 1f);
            Assert.AreEqual(45f, t.yaw, 2f, "45 deg/s");
            Assert.AreEqual(0, TurretFire.Shots, "not facing it yet");
            Fire(t, 1f); // faces it at ~2 s and fires its first round
            Fire(t, 2f);
            Assert.That(TurretFire.Shots, Is.InRange(2, 4), "about 1 round a second once on target");
            Assert.AreEqual(3 * Turret.ClipRounds - TurretFire.Shots, t.rounds, "each shot uses one round");
        }

        // 7
        [Test]
        public void Tur1_Hit_PassesTheTurretAsShooter_RaiderAndPackTurnOnIt()
        {
            Q();
            var t = Turret.Make(T, 0); t.Load(3); Warm(t.Centre);
            var rs = Ring1Enemy.Spawn(1, t.Centre + new Vector3(0f, 0f, 8f));
            var mate = Ring1Enemy.Spawn(1, t.Centre + new Vector3(0f, 0f, 18f))[0]; // 10 m from the one hit: the pack
            var lone = Ring1Enemy.Spawn(1, t.Centre + new Vector3(0f, 0f, 45f))[0]; // 37 m: not the pack
            var r = rs[0];
            Fire(t, 1.5f);
            Assert.GreaterOrEqual(TurretFire.Hits, 1);
            Assert.AreSame(t, r.r1Foe, "the raider hit turns on the turret"); Assert.AreSame(t, r.r1Grudge);
            Assert.AreSame(t, mate.r1Foe, "its pack within ring1_enemy_pack_m turns too");
            Assert.AreNotSame(t, lone.r1Foe, "a raider far off does not");
        }

        // 8
        [Test]
        public void Tur1_Grudge_HoldsCommitSeconds_PlayerNearDoesNotPullIt()
        {
            Q();
            var t = Turret.Make(T, 0); Warm(t.Centre);
            var near = Chest.Make(T + new Vector2Int(0, 6)); // a building nearer to the raider than the turret
            var r = Ring1Enemy.Spawn(1, t.Centre + new Vector3(0f, 0f, 10f))[0];
            r.r1Commit = near; r.r1CommitT = 6f; r.r1Foe = near; // already committed elsewhere
            Player(t.Centre + new Vector3(4f, 0f, 10f)); // 4 m from the raider: inside its 12 m aggro
            Sides.Hit(r, 0.01f, Vector3.forward, t);
            Assert.AreSame(t, r.r1Foe); Assert.AreSame(t, r.r1Commit, "the turret is committed to at once");
            for (int i = 0; i < 8; i++) { Run(0.5f); Assert.IsTrue(t.Alive); Assert.AreSame(t, r.r1Foe, $"still the turret after {(i + 1) * 0.5f} s"); }
            Assert.AreSame(t, r.r1Grudge, "the grudge holds past the old commit");
        }

        // 9
        [Test]
        public void Tur1_Wreck_RebuildCosts12Bars6Scrap_ComesBackEmpty_8hp()
        {
            Q();
            var t = Turret.Make(T, 0); t.Load(3);
            Assert.AreEqual(8f, t.MaxHp, 1e-4f, "ring1_turret_hp 8");
            Player(W(T, -1.5f));
            t.Damage(8f); Assert.IsFalse(t.Alive, "8 hp of bites wreck it");
            var ruin = Ruin.At(T); Assert.IsNotNull(ruin, "a wreck stays");
            Assert.IsTrue(Turret1.IsTurretRuin(ruin));
            Assert.AreEqual(12, Ring1Hold.BarCostFor(ruin), "half of 24 bars"); Assert.AreEqual(6, Ring1Hold.ScrapCostFor(ruin), "half of 12 scrap");
            StringAssert.Contains("12 bars + 6 scrap", Ring1Hold.Hint(en, null, ruin));
            for (int i = 0; i < 11; i++) en.Add(OreType.IronBar);
            for (int i = 0; i < 6; i++) en.Add(OreType.Scrap);
            Send(new Cmd { kind = CmdKind.Rebuild, tile = T, b = 1 });
            Assert.IsNotNull(Ruin.At(T), "one bar short: no rebuild"); Assert.AreEqual(11, en.CountOf(OreType.IronBar)); Assert.AreEqual(6, en.CountOf(OreType.Scrap));
            en.Add(OreType.IronBar);
            Send(new Cmd { kind = CmdKind.Rebuild, tile = T, b = 1 });
            Assert.IsNull(Ruin.At(T), "rebuilt");
            Assert.AreEqual(0, en.CountOf(OreType.IronBar)); Assert.AreEqual(0, en.CountOf(OreType.Scrap), "all paid");
            var back = Grid.At(T) as Turret; Assert.IsNotNull(back, "a turret again");
            Assert.AreEqual(0, back.rounds, "comes back empty"); Assert.AreEqual(8f, back.MaxHp, 1e-4f);
        }

        // 10
        [Test]
        public void Tur1_RaidCap_3WhileTurretStands_2After()
        {
            Q();
            Assert.AreEqual(2, Ring1Visits.SizeAt(Raid3()), "no turret: 2");
            var t = Turret.Make(T, 0);
            Assert.AreEqual(3, Ring1Visits.SizeAt(Raid3()), "a turret stands: 3");
            Assert.AreEqual(2, Ring1Visits.SizeAt(new Ring1Visits.Site { came = 1 }), "raid 2 still brings 2");
            Ruin.Break(t);
            Assert.AreEqual(2, Ring1Visits.SizeAt(Raid3()), "wrecked: back to 2");
        }

        // 11
        [Test]
        public void Tur1_Damage_GoesThroughSidesHit()
        {
            Q();
            var t = Turret.Make(T, 0); t.Load(3); Warm(t.Centre);
            var r = Ring1Enemy.Spawn(1, t.Centre + new Vector3(0f, 0f, 6f))[0];
            float armour = r.Armour, hp = r.hp; int sh = Sides.Hits;
            Fire(t, 3.5f);
            Assert.Greater(TurretFire.Hits, 1);
            Assert.AreEqual(TurretFire.Hits, Sides.Hits - sh, "every turret hit is one Sides.Hit (WEAK-1's zones will see it)");
            Assert.Less(r.Armour + r.hp, armour + hp, "and it hurt the raider (plates first)");
        }

        // 12 (director 12-09): factory machines only in the home build circle, never at a field mast
        [Test]
        public void Tur1_HomeCircleOnly_NotAtAMast()
        { Knobs.Set("ring1_place_cold", 0f); // PLAY3-3: this checks the old placing/running rule (knob 0)
            Q();
            Knobs.Set("ring1_build_circle", 1);
            var home = Grid.ToTile(BuildCircle.BaseAt) + new Vector2Int(3, 3);
            Assert.IsNull(Turret1.PlaceWhy(home), "inside the home circle");
            var mastAt = Grid.ToTile(BuildCircle.BaseAt) + new Vector2Int(60, 0);
            FieldMast.Make(mastAt);
            var o = mastAt + new Vector2Int(2, 2);
            Assert.IsNull(BuildCircle.Why(BKind.Turret, o, 2, null), "the mast's circle allows other buildings there");
            Player(Grid.ToWorld(o) + new Vector3(-1.5f, 0f, 0f)); GameState.Stock[(int)BKind.Turret] = 1;
            var why = Builder.Check(BKind.Turret, o, null, en.transform.position, 0, null); // PLAY-2: its field rule (home only) may say it first
            Assert.IsTrue(why == Turret1.HomeOnly || why == FieldRule.HomeOnly, "but never a turret: " + why);
            Knobs.Set("ring1_turret_on", 0);
            Assert.AreNotEqual(Turret1.HomeOnly, Builder.Check(BKind.Turret, o, null, en.transform.position, 0, null), "switch 0: no home rule");
            GameState.Stock[(int)BKind.Turret] = 0;
        }

        // 14 (Lead 12-09): only HOME raids open the recipe; field-site raids do not. The ring 1 tooltip says 3 clips.
        [Test]
        public void Tur1_Unlock_CountsHomeRaidsOnly_TooltipThreeClips()
        {
            Q();
            var field = new Ring1Visits.Site { at = Ring1.HomeHeatPos + new Vector3(80f, 0f, 0f), dir = Vector3.forward };
            var home = new Ring1Visits.Site { at = Ring1.HomeHeatPos + new Vector3(3f, 0f, -2f), dir = Vector3.forward };
            Assert.IsFalse(Ring1Visits.IsHome(field)); Assert.IsTrue(Ring1Visits.IsHome(home));
            int ol0 = Turret1.OpenedLines;
            Ring1Visits.Come(field); Ring1Visits.Come(field); Ring1Visits.Come(field);
            Assert.AreEqual(3, Ring1Visits.Visits); Assert.AreEqual(0, Ring1Visits.HomeVisits);
            Assert.IsFalse(Turret1.Unlocked, "three field raids: still locked"); Assert.AreEqual(ol0, Turret1.OpenedLines);
            Ring1Visits.Come(home); Assert.IsFalse(Turret1.Unlocked, "one home raid");
            Ring1Visits.Come(home); Assert.IsTrue(Turret1.Unlocked, "home raid 2: open"); Assert.AreEqual(ol0 + 1, Turret1.OpenedLines);
            StringAssert.Contains("3 clips", Hud.KindDesc(BKind.Turret));
            Knobs.Set("ring1_turret_on", 0);
            StringAssert.Contains("10 clips, 100 rounds", Hud.KindDesc(BKind.Turret), "switch 0: today's text");
        }

        // 13 (director 12-09 "I approve turret 3D model"): Art's s1 model with the switch on; the grey box with ring1_turret_grey 1
        [Test]
        public void Tur1_Model_ArtS1_AimsByYaw_GreyBoxByKnob()
        {
            Q();
            Assert.IsNotNull(Resources.Load<GameObject>(Turret1.ModelRes), "the s1 FBX is in Resources/Turret");
            var t = Turret.Make(T, 0);
            var v = Views.Get(t.id) as TurretView; Assert.IsNotNull(v);
            var root = v.transform.Find("Turret_s1_v01d"); Assert.IsNotNull(root, "the s1 model is the look");
            var all = root.GetComponentsInChildren<Transform>(true);
            Transform N(string n) { foreach (var x in all) if (x.name == n) return x; return null; }
            foreach (var n in new[] { "TUR_Pivot", "TUR_YawPinion", "TUR_EmptyFlag", "TUR_Clip_1", "TUR_Clip_2", "TUR_Clip_3", "TUR_Frost_Base" }) Assert.IsNotNull(N(n), n);
            var bounds = new Bounds(v.transform.position, Vector3.zero);
            foreach (var r in root.GetComponentsInChildren<Renderer>(true)) bounds.Encapsulate(r.bounds);
            Debug.Log($"TUR-1 model bounds {bounds.size} at {bounds.center - v.transform.position}");
            Assert.That(bounds.size.y, Is.InRange(1.5f, 2.8f), "about 2.1 m tall (numbers.json), not cm or sideways");
            Assert.That(bounds.size.x, Is.InRange(1.2f, 2.6f)); Assert.That(bounds.size.z, Is.InRange(1.2f, 2.6f));
            Assert.Greater(bounds.min.y - v.transform.position.y, -0.3f, "stands on the ground");
            Assert.IsFalse(N("TUR_Frost_Base").gameObject.activeSelf, "frost shells hidden in the warm");
            var piv = N("TUR_Pivot");
            foreach (var yaw in new[] { 0f, 90f, 200f })
            {
                t.yaw = yaw; Views.DrawAll(0.02f);
                var d = v.Muzzle.position - piv.position; d.y = 0;
                Assert.Less(Mathf.Abs(Mathf.DeltaAngle(Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg, yaw)), 3f, $"the barrel points along yaw {yaw}");
            }
            Assert.IsTrue(N("TUR_EmptyFlag").gameObject.activeSelf, "empty: the flag is up"); Assert.IsFalse(N("TUR_Clip_1").gameObject.activeSelf, "no clips shown");
            t.Load(3); Views.DrawAll(0.02f);
            Assert.IsFalse(N("TUR_EmptyFlag").gameObject.activeSelf); Assert.IsTrue(N("TUR_Clip_3").gameObject.activeSelf, "full: three clips");
            Knobs.Set("ring1_turret_grey", 1);
            var g = Turret.Make(T + new Vector2Int(6, 0), 0);
            Assert.IsNull(Views.Get(g.id).transform.Find("Turret_s1_v01d"), "grey knob: the LD grey box");
        }
    }
}
