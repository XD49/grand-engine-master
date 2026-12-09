using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // START-1 (Lead 12-09): the zero start behind ring1_start_zero. Knob 0 = today; zero start stock; no raid before the first lit
    // stove (then one raider); tool gates; a scripted walk of steps 1-7 on a fixed seed proving the start can be finished.
    public class Start1Tests
    {
        Engineer en;
        const int Seed = 777;

        [SetUp] public void Up()
        {
            FreshStatics.Begin(); Grid.Clear(); Knobs.Reload(); Building.SleepOn = true; Ring1.OnForTest = 1; Start1.Saved = -1; Ring1.SavedPlain = -1;
            Cmds.Reset(); Players.Reset(); Sack.Reset(); FieldBurner.Reset(); Campfire.Reset(); Bench.Reset(); Heat.Points.Clear(); Stove.Stoves.Clear(); HomeHeat.I = null;
            Raider.All.Clear(); Gleaner.All.Clear(); Raider.PackReset(); Ring1Visits.Reset(); OrePatches.Clear(); Craft.Queue.Clear(); Ring1Make.Held.Clear();
            System.Array.Clear(GameState.Stock, 0, GameState.Stock.Length); GameState.Catalysts = 0; // other fixtures leave stock behind (it takes pocket slots)
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
        }
        [TearDown] public void Down()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
            foreach (var g in Gleaner.All.ToArray()) if (g) Object.DestroyImmediate(g.gameObject);
            if (en) Object.DestroyImmediate(en.gameObject);
            Engineer.I = null; en = null; HomeHeat.I = null; Stove.Stoves.Clear();
            Raider.All.Clear(); Gleaner.All.Clear(); Raider.PackReset(); Grid.Clear(); FieldBurner.Reset(); Campfire.Reset(); Bench.Reset(); Heat.Points.Clear();
            Gather.Spots.Clear(); OrePatches.Clear(); Ring1Visits.Reset(); Craft.Queue.Clear(); Ring1Make.Held.Clear();
            Start1.OnForTest = -1; Start1.Saved = -1; Start1.Reset(); Ring1.OnForTest = -1;
            Knobs.Reload(); Craft.Reload(); Cmds.Reset(); Players.Reset(); Sack.Reset(); Fight.ResetAmmo(); Ring1Make.Reset();
            FreshStatics.End();
        }

        static void Zero(bool on)
        {
            Knobs.Set("ring1_start_zero", on ? 1 : 0); Start1.OnForTest = on ? 1 : 0;
            Craft.Reload(); Fight.ResetAmmo(); // the pick and bench take wood under the knob (Inv1.Patch); the ammo of this start
        }
        void StandAt(Vector3 p) { if (!en) { en = Engineer.Make(p); Engineer.I = en; } en.transform.position = p; }
        static float Flat(Vector3 a, Vector3 b) { var v = a - b; v.y = 0f; return v.magnitude; }
        static Craft.Recipe Row(string id) { foreach (var r in Craft.Builds) if (r.id == id) return r; foreach (var r in Craft.Parts) if (r.id == id) return r; return null; }
        static Campfire Fire => Campfire.Fires.Count > 0 ? Campfire.Fires[0] : null;

        // the nearest spot of a kind with something left, from p (-1: none)
        static int Nearest(Gather.Kind k, Vector3 p)
        {
            int best = -1; float bd = float.MaxValue;
            for (int i = 0; i < Gather.Spots.Count; i++) { var s = Gather.Spots[i]; if (s.kind != k || s.Taken) continue; float d = Flat(s.pos, p); if (d < bd) { bd = d; best = i; } }
            return best;
        }
        // walk to the nearest spot of a kind and take it (a tree: every swing); returns how far it was from `from`
        float Take(Gather.Kind k, Vector3 from)
        {
            int i = Nearest(k, from); Assert.GreaterOrEqual(i, 0, "a " + k + " is left");
            var s = Gather.Spots[i]; StandAt(s.pos + Vector3.right * 0.5f);
            for (int n = 0; n < 50 && !s.Taken; n++) { var r = Cmds.Apply(new Cmd { kind = CmdKind.Gather, id = i }); Assert.IsTrue(r.Ok, k + ": " + r.why); }
            return Flat(s.pos, from);
        }
        void Make(string id, int times = 1)
        {
            var r = Row(id); Assert.IsNotNull(r, id);
            for (int i = 0; i < times; i++) { Assert.IsTrue(Ring1Make.Shows(r), id + " shows"); Assert.IsTrue(Craft.Add(r), id + ": " + Craft.Denied + " (" + Craft.Ingredients(r, true) + ")"); Craft.Tick(99f); }
        }
        static void Hold(params OreType[] ts) { foreach (var t in ts) Ring1Make.Held.Add(t); }

        [Test]
        public void KnobOff_IsToday()
        {
            Zero(false);
            Assert.IsFalse(Start1.On); Assert.IsTrue(Start1.HasBunk); Assert.IsFalse(Start1.RaidsHeld);
            Ring1Make.Reset(); Assert.AreEqual(Knobs.GetI("ring1_pile_scrap", 30), Ring1Make.PileScrap); Assert.AreEqual(Knobs.GetI("ring1_pile_clips", 2), Ring1Make.PileClips);
            Fight.ResetAmmo(); Assert.AreEqual(Knobs.GetI("start_clips", 10) - 1, Fight.Clips);
            StandAt(Ring1.Base); Bootstrap.StartItems(en); Assert.AreEqual(Knobs.GetI("start_iron_bars", 8), en.CountOf(OreType.IronBar));
            Start1.Build(); Assert.AreEqual(0, Campfire.Fires.Count, "no dying fire");
            Assert.AreEqual(Knobs.GetI("ring1_gather_on", 0) == 1, Gather.On); Assert.AreEqual(Knobs.GetI("ring1_campfire_on", 0) == 1, Campfire.On);
            foreach (var id in new[] { "axe_r1", "stove_r1", "bunk_r1" }) { Hold(OreType.Scrap, OreType.Wood, OreType.Coal); Assert.IsFalse(Ring1Make.Shows(Row(id)), id + " hidden"); }
            Assert.AreEqual(Ring1.BunkPos + new Vector3(Knobs.Get("ring1_wake_dx_m", 1.2f), 0f, 0f), Ring1.WakePos);
            Assert.IsNull(Start1.MineWhy(en)); Assert.IsNull(Start1.ToolWhy(Gather.Kind.Snag, en)); Assert.IsNull(Start1.ToolWhy(Gather.Kind.Coal, en));
            // the usual scatter is untouched by the knob (same seed, same spots, no near spots)
            Knobs.Set("ring1_gather_on", 1); Gather.Seed(12345); int n0 = Gather.Spots.Count; var p0 = Gather.Spots[0].pos;
            Zero(true); Gather.Seed(12345); Assert.Greater(Gather.Spots.Count, n0, "the near spots come on top"); Assert.AreEqual(p0, Gather.Spots[0].pos, "the usual scatter is the same");
            for (int i = 0; i < n0; i++) Assert.AreNotEqual(Gather.Kind.Logs, Gather.Spots[i].kind);
        }

        [Test]
        public void ZeroStart_PistolOneClip_NothingElse_DyingFire()
        {
            Zero(true);
            Assert.IsTrue(Ring1.Plain, "implies the plain start"); Assert.IsTrue(Gather.On, "implies gathering"); Assert.IsTrue(Campfire.On, "implies the campfire");
            Ring1Make.Reset(); Assert.AreEqual(0, Ring1Make.PileScrap + Ring1Make.PileCoal + Ring1Make.PileClips, "no scrap pile");
            Fight.ResetAmmo(); Assert.AreEqual(0, Fight.Clips, "no spare clip"); Assert.AreEqual(Fight.Mag, Fight.Ammo, "one clip, in the gun");
            int drills = GameState.Stock[(int)BKind.Drill], smelters = GameState.Stock[(int)BKind.Smelter];
            StandAt(Ring1.PlainStartPos); Bootstrap.StartItems(en);
            Assert.AreEqual(0, en.carry.Count, "an empty sack"); Assert.AreEqual(drills, GameState.Stock[(int)BKind.Drill]); Assert.AreEqual(smelters, GameState.Stock[(int)BKind.Smelter]);
            Start1.Build();
            Assert.AreEqual(1, Campfire.Fires.Count, "the dying fire"); Assert.IsTrue(Fire.Lit);
            Assert.AreEqual(Start1.FireS, Fire.FuelS, 0.01f, "ring1_zero_fire_s of fuel"); Assert.AreEqual(90f, Start1.FireS, 0.01f);
            Assert.Less(Flat(Fire.Centre, Ring1.PlainStartPos), Campfire.WarmM, "you wake in its warmth");
            Assert.IsTrue(Heat.WarmAt(Ring1.PlainStartPos), "warm where you wake");
            Assert.IsNull(HomeHeat.I, "no stove"); Assert.IsFalse(Start1.HasBunk, "no bunk"); Assert.IsFalse(Ring1Save.AtBed(Ring1.BunkPos), "no bed");
            Assert.IsFalse(Ring1Hold.AtBunkHeal(Ring1.BunkPos), "no bunk heal"); Assert.AreEqual(Ring1.PlainStartPos, Ring1.WakePos, "you wake by the fire");
            Assert.IsFalse(Heat.Points.Exists(p => p.name == "bunk"), "no bunk warmth");
            for (float t = 0f; t < Start1.FireS + 1f; t += 0.5f) Fire.Tick(0.5f);
            Assert.IsFalse(Fire.Lit, "out at 90 s unless fed");
            Assert.IsFalse(Fire.Burns(OreType.Coal), "the campfire takes wood only");
            en.Add(OreType.Wood); StandAt(Fire.Centre + Vector3.right); for (int i = 0; i < 4; i++) Stove.StepSack(en, 0.5f); Fire.Tick(0.1f);
            Assert.IsTrue(Fire.Lit, "a wood relights it");
        }

        [Test]
        public void NoRaid_BeforeTheFirstLitStove_ThenOneRaider()
        { Knobs.Set("ring1_place_cold", 0f); // PLAY3-4: the stove at the fixed spot (old rule)
            Zero(true); StandAt(Ring1.PlainStartPos); Start1.Build();
            Assert.IsTrue(Start1.RaidsHeld);
            for (float t = 0f; t < 1800f; t += 0.5f) Ring1Visits.Tick(0.5f); // the fire stays lit (not ticked): a heat site all along
            Assert.Greater(Ring1Visits.Sites.Count, 0, "the fire is a site"); Assert.AreEqual(0, Ring1Visits.Visits, "30 minutes, no raid: no stove lit");
            // the stove is made: set down at the home spot, cold
            Knobs.Set("ring1_place_as_building", 0f); /* SET-1: the old drop-on-make */ en.Add(OreType.HomeStove); Start1.Step(en, 0.1f);
            Assert.IsNotNull(HomeHeat.I); Assert.AreEqual(HomeHeat.Tile, HomeHeat.I.origin); Assert.IsFalse(HomeHeat.I.Lit, "made cold");
            for (float t = 0f; t < 600f; t += 0.5f) Ring1Visits.Tick(0.5f);
            Assert.AreEqual(0, Ring1Visits.Visits, "standing but never lit: still no raid");
            for (int i = 0; i < 6; i++) HomeHeat.I.Take(OreType.Coal, HomeHeat.I.origin);
            HomeHeat.I.Tick(0.1f); Assert.IsTrue(HomeHeat.I.Lit);
            Assert.AreEqual(Start1.StoveBurnS, HomeHeat.I.StoveBurnS, 0.01f, "the long burn");
            float t1 = 0f;
            for (; t1 < Start1.FirstRaidS + 30f && Ring1Visits.Visits == 0; t1 += 0.5f) { HomeHeat.I.Tick(0.5f); Ring1Visits.Tick(0.5f); }
            Assert.AreEqual(1, Ring1Visits.Visits, "the first raid");
            Assert.AreEqual(Start1.FirstRaidS, t1, 1.5f, "ring1_zero_first_raid_s after the stove was lit");
            Assert.AreEqual(1, Ring1Enemy.Alive, "one raider");
        }

        [Test]
        public void Tools_GateTreesCoalAndOre()
        {
            Zero(true); Start1.Build(); Gather.Seed(Seed); StandAt(Ring1.PlainStartPos);
            int tree = Nearest(Gather.Kind.Snag, Start1.FirePos), coal = Nearest(Gather.Kind.Coal, Start1.FirePos), logs = Nearest(Gather.Kind.Logs, Start1.FirePos), scrap = Nearest(Gather.Kind.Scrap, Start1.FirePos);
            StandAt(Gather.Spots[tree].pos); var r = Cmds.Apply(new Cmd { kind = CmdKind.Gather, id = tree });
            Assert.IsFalse(r.Ok); Assert.AreEqual(Start1.NoAxeText, r.why); Assert.AreEqual(Start1.NoAxeText, Gather.Hint(tree, en)); Assert.IsFalse(Gather.Fits(Gather.Spots[tree], en), "no hold without the axe");
            StandAt(Gather.Spots[coal].pos); r = Cmds.Apply(new Cmd { kind = CmdKind.Gather, id = coal });
            Assert.IsFalse(r.Ok); Assert.AreEqual(Start1.NoPickText, r.why); Assert.AreEqual(Start1.NoPickText, Gather.Hint(coal, en));
            StandAt(Gather.Spots[logs].pos); Assert.IsTrue(Cmds.Apply(new Cmd { kind = CmdKind.Gather, id = logs }).Ok, "log piles by hand"); Assert.AreEqual(1, en.CountOf(OreType.Wood));
            StandAt(Gather.Spots[scrap].pos); Assert.IsTrue(Cmds.Apply(new Cmd { kind = CmdKind.Gather, id = scrap }).Ok, "loose scrap by hand"); Assert.AreEqual(1, en.CountOf(OreType.Scrap));
            // ore: no pick, no strike
            var t = new Vector2Int(5, -70); var p = new OrePatch(OreType.Iron, t.x, t.y, 1, 1, 300); for (int i = 0; i < p.amt.Length; i++) p.amt[i] = 300; OrePatches.All.Add(p);
            StandAt(Grid.ToWorld(t)); r = Cmds.Apply(new Cmd { kind = CmdKind.Mine, tile = t, a = 1 });
            Assert.IsFalse(r.Ok); Assert.AreEqual(Start1.NoPickText, r.why); Assert.AreEqual(300, OrePatches.Amount(t));
            en.Add(OreType.Pick); Assert.IsTrue(Cmds.Apply(new Cmd { kind = CmdKind.Mine, tile = t, a = 1 }).Ok, "with the pick"); Assert.AreEqual(1, en.CountOf(OreType.Iron));
            StandAt(Gather.Spots[coal].pos); Assert.IsTrue(Cmds.Apply(new Cmd { kind = CmdKind.Gather, id = coal }).Ok, "coal with the pick");
            // the axe: a tree takes its swings, then falls with much more wood; never grows back
            en.Add(OreType.Axe); StandAt(Gather.Spots[tree].pos); int w0 = en.CountOf(OreType.Wood);
            for (int i = 1; i < Start1.TreeSwings; i++) { r = Cmds.Apply(new Cmd { kind = CmdKind.Gather, id = tree }); Assert.IsTrue(r.Ok); Assert.AreEqual(0, r.n, "a swing"); Assert.AreEqual(i, Gather.Spots[tree].hits); }
            r = Cmds.Apply(new Cmd { kind = CmdKind.Gather, id = tree }); Assert.IsTrue(r.Ok, r.why);
            Assert.AreEqual(Knobs.GetI("ring1_zero_tree_wood", 6), en.CountOf(OreType.Wood) - w0, "the felled tree's wood"); Assert.IsTrue(Gather.Spots[tree].Taken, "it stays down");
            Assert.Greater(Knobs.GetI("ring1_zero_tree_wood", 6), Knobs.GetI("ring1_zero_log_wood", 1) * 3, "a tree is worth far more than a log pile");
            Assert.AreEqual(Start1.SwingS, Gather.HoldS(Gather.Kind.Snag), 1e-4f);
        }

        // steps 1-7 on a fixed seed: every step can be done with what the world holds, the first ones within a warm walk of the fire
        [Test]
        public void Walk_Steps1To7_OnAFixedSeed()
        {
            Zero(true); Fight.ResetAmmo(); Ring1Make.Reset();
            OrePatches.All.AddRange(Ring1.Patches(Seed)); OrePatches.Seed = Seed;
            StandAt(Ring1.PlainStartPos); Bootstrap.StartItems(en); Start1.Build(); Gather.Seed(Seed);
            var fire = Start1.FirePos; float nearMax = Knobs.Get("ring1_zero_near_max_m", 18f), farMax = Knobs.Get("ring1_zero_far_max_m", 28f);
            // 1. a dying fire, an empty sack
            Assert.IsTrue(Fire.Lit); Assert.AreEqual(0, en.carry.Count);
            // 2. bare hands: logs and loose scrap, all near the fire
            for (int i = 0; i < 7; i++) Assert.LessOrEqual(Take(Gather.Kind.Logs, fire), nearMax + 0.01f, "logs near the fire");
            for (int i = 0; i < 5; i++) Assert.LessOrEqual(Take(Gather.Kind.Scrap, fire), nearMax + 0.01f, "scrap near the fire");
            Assert.AreEqual(7, en.CountOf(OreType.Wood)); Assert.AreEqual(5, en.CountOf(OreType.Scrap));
            Hold(OreType.Wood, OreType.Scrap);
            // 3. the campfire by hand (3 wood)
            Make("campfire"); Assert.AreEqual(1, en.CountOf(OreType.Campfire));
            // 4. the axe and the pick by hand (scrap + wood each)
            Make("axe_r1"); Make("pick");
            Assert.IsTrue(Start1.HasAxe(en)); Assert.IsTrue(Start1.HasPick(en)); Assert.AreEqual(0, en.CountOf(OreType.Scrap)); Assert.AreEqual(0, en.CountOf(OreType.Wood));
            Assert.LessOrEqual(Take(Gather.Kind.Snag, fire), farMax + 0.01f, "a tree a short walk out"); Assert.AreEqual(6, en.CountOf(OreType.Wood));
            for (int i = 0; i < 5; i++) Assert.LessOrEqual(Take(Gather.Kind.Coal, fire), farMax + 0.01f, "coal a short walk out");
            Hold(OreType.Coal);
            // 5. the stove: coal + scrap by hand; it is set down at the home spot; fed coal it lights; then the bench shows
            Assert.IsFalse(Ring1Make.Shows(Row("bench_r1")), "no bench before a stove");
            while (en.CountOf(OreType.Scrap) < 6) Take(Gather.Kind.Scrap, en.transform.position);
            Knobs.Set("ring1_place_as_building", 0f); /* SET-1: the old drop-on-make */ Make("stove_r1"); Sack.Step(); Assert.IsNotNull(HomeHeat.I, "the stove stands"); Assert.AreEqual(0, en.CountOf(OreType.HomeStove));
            StandAt(HomeHeat.I.Centre); Assert.AreEqual(2, en.CountOf(OreType.Coal)); for (int i = 0; i < 2; i++) Stove.StepSack(en, 0.5f); Assert.AreEqual(0, en.CountOf(OreType.Coal), "two coal in"); HomeHeat.I.Tick(0.1f);
            Assert.IsTrue(HomeHeat.I.Lit, "fed and lit"); Ring1Visits.Tick(0.1f); Assert.IsFalse(Start1.RaidsHeld, "the raid clock runs");
            Assert.IsFalse(Ring1Make.Shows(Row("stove_r1")), "one stove");
            Assert.IsTrue(Ring1Make.Shows(Row("bench_r1")), "the bench once a stove stands");
            while (en.CountOf(OreType.Scrap) < 6) Take(Gather.Kind.Scrap, en.transform.position);
            Make("bench_r1"); Assert.AreEqual(1, en.CountOf(OreType.Bench));
            var benchAt = HomeHeat.Tile + new Vector2Int(3, 0); var bench = Bench.Make(benchAt); en.Take(OreType.Bench, 1);
            // 7. the smelter at the bench (scrap + iron ore), ore + coal -> bars -> a clip (the only ammo)
            var smelter = Row("smelter_r1"); Hold(OreType.Iron);
            Assert.IsTrue(Inv1.On, "START-1b: the zero start has the slots"); en.Take(OreType.Wood, en.CountOf(OreType.Wood)); // START-1b: G drops the wood left, to make room for the ore
            while (en.CountOf(OreType.Scrap) < 6) Take(Gather.Kind.Scrap, en.transform.position);
            var field = Ring1.FieldCentre; StandAt(Grid.ToWorld(field)); en.Add(OreType.Pick);
            bool was = Sim.RunsProgress; Sim.RunsProgress = false;
            try { for (int i = 0; i < 4000 && en.CountOf(OreType.Iron) < 10; i++) { Cmds.Apply(new Cmd { kind = CmdKind.Mine, tile = field, a = 1 }); Sim.Step(); } }
            finally { Sim.RunsProgress = was; }
            Assert.AreEqual(10, en.CountOf(OreType.Iron), "ten iron ore from the field with the pick");
            StandAt(Grid.ToWorld(field) + Vector3.right * 30f); Assert.AreEqual(Inv1.NeedsBench, Inv1.BenchWhy(smelter, en), "the smelter needs the bench");
            StandAt(bench.Centre + Vector3.right); Assert.IsNull(Inv1.BenchWhy(smelter, en), "at the bench");
            int sm0 = GameState.Stock[(int)BKind.Smelter];
            Make("smelter_r1"); Assert.AreEqual(sm0 + 1, GameState.Stock[(int)BKind.Smelter], "a smelter to set down");
            var s = Smelter.Make(HomeHeat.Tile + new Vector2Int(-4, 0), 0); GameState.Stock[(int)BKind.Smelter]--;
            StandAt(Grid.ToWorld(field)); Sim.RunsProgress = false;
            try { for (int i = 0; i < 4000 && en.CountOf(OreType.Iron) < 4; i++) { Cmds.Apply(new Cmd { kind = CmdKind.Mine, tile = field, a = 1 }); Sim.Step(); } }
            finally { Sim.RunsProgress = was; }
            while (en.CountOf(OreType.Coal) < 1) Take(Gather.Kind.Coal, en.transform.position);
            for (int i = 0; i < 4; i++) { en.Take(OreType.Iron, 1); s.Take(OreType.Iron, s.origin); }
            en.Take(OreType.Coal, 1); s.Take(OreType.Coal, s.origin);
            for (int i = 0; i < 2000 && s.outN < 4; i++) { s.asleep = false; s.Tick(Sim.Dt); }
            Assert.AreEqual(4, s.outN, "four iron bars from ore + coal");
            while (s.TakeOne(2, out var bar)) en.Add(bar);
            Assert.AreEqual(4, en.CountOf(OreType.IronBar)); Assert.AreEqual(0, Fight.Clips, "no spare clip until now");
            Assert.IsTrue(Fight.QueueClip(), "a clip from the bars"); Assert.AreEqual(1, Fight.ClipQueue, "the first clip you made is on its way");
            Assert.AreEqual(0, en.CountOf(OreType.IronBar), "it took the four bars");
        }
    }
}
