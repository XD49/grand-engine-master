using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // PLAY3-FIX (Coder 3, the director's third play 12-09): the build view's sight, the click with the gun out, the one placing rule.
    public class Play3FixTests
    {
        const float Dt = 0.25f;
        [SetUp] public void Up()
        {
            FreshStatics.Begin(); Grid.Clear(); OrePatches.Clear(); Knobs.Reload(); Ring1.OnForTest = 1; Heat.Points.Clear(); FieldBurner.Reset();
            Building.SleepOn = true; Knobs.Set("ring1_place_cold", 1f);
        }
        [TearDown] public void Down() { ColdLook.Kill(); Grid.Clear(); OrePatches.Clear(); Heat.Points.Clear(); FieldBurner.Reset(); Knobs.Reload(); Building.SleepOn = true; FreshStatics.End(); }
        static void Run(float s) { int n = Mathf.RoundToInt(s / Dt); for (int i = 0; i < n; i++) Sim.TickBuildings(Dt, true); }

        // ---- 1. the build view sees what third person sees: the sight from the fog numbers
        [Test]
        public void BuildSight_FromTheFog_AlongTheGroundPastThePlayer()
        {
            BuildSight.SightOf(FogMode.Linear, 10f, 50f, 0f, 8f, 0.4f, out var r0, out var r1);
            Assert.AreEqual(26f - 8f, r0, 1e-3f, "linear: 40% of the way from start to end, less the camera's distance to the player");
            Assert.AreEqual(48f - 8f, r1, 1e-3f, "linear: 95%");
            BuildSight.SightOf(FogMode.ExponentialSquared, 0f, 0f, 0.05f, 6f, 0.4f, out r0, out r1);
            Assert.AreEqual(Mathf.Sqrt(-Mathf.Log(0.05f)) / 0.05f - 6f, r1, 1e-2f, "exp2: where the fog is 0.95");
            Assert.Less(r0, r1); Assert.GreaterOrEqual(r0, 0f);
            BuildSight.SightOf(FogMode.Linear, 0f, 5f, 0f, 30f, 0.4f, out r0, out r1);
            Assert.AreEqual(2f, r1, 1e-3f, "never less than 2 m"); Assert.AreEqual(0f, r0, 1e-3f);
        }

        // ---- 2. gun out: a click opens (no raider near), off by its knob
        [Test]
        public void GunOut_ClickOpens_ByItsKnob()
        {
            var en = Engineer.Make(Grid.ToWorld(new Vector2Int(40, -90)));
            try
            {
                Assert.IsTrue(Fight.ClickOpens(en), "no raider near, not aiming: a click opens");
                Knobs.Set("ring1_gun_click_open", 0f); Assert.IsFalse(Fight.ClickOpens(en), "knob 0: holster first, as before");
            }
            finally { Object.DestroyImmediate(en.gameObject); Engineer.I = null; }
        }

        // ---- 3. one placing rule: smelter + drill at the cold ore field stand stopped; a lit burner beside them runs them; out, they stop
        [Test]
        public void ColdOreField_MachinesStopped_LitBurnerRunsThem_OutStopsThem()
        {
            var at = new Vector2Int(60, -100); // far from home: no heat point covers it
            var p = new OrePatch(OreType.Iron, at.x, at.y, 6, 6, 300); for (int i = 0; i < p.amt.Length; i++) p.amt[i] = 300; OrePatches.All.Add(p);
            var d = BurnerDrill.Make(at + new Vector2Int(1, 1), 0); d.Take(OreType.Coal, d.origin); d.Take(OreType.Coal, d.origin);
            var sm = Smelter.Make(at + new Vector2Int(-4, 1), 0);
            for (int i = 0; i < 10; i++) sm.Take(OreType.Iron, sm.origin); sm.Take(OreType.Coal, sm.origin); sm.Take(OreType.Coal, sm.origin);

            Assert.IsFalse(Heat.HotAt(d.Centre), "the ore field is cold");
            Run(30f);
            Assert.IsTrue(ColdRule.Stopped(d) && ColdRule.Stopped(sm), "cold: both stopped");
            Assert.AreEqual(0, d.outN, "the cold drill mined nothing"); Assert.AreEqual(0, sm.outN, "the cold smelter made nothing");
            Assert.IsFalse(d.Running || sm.Running, "stopped reads as not running (no glow, no heat number, no visits drawn)");
            Assert.AreEqual(0f, d.HeatNumber); Assert.AreEqual(10, sm.oreN, "nothing is lost: the ore waits");

            var fb = FieldBurner.Make(at + new Vector2Int(-1, 4)); fb.Take(OreType.Coal, fb.origin); fb.Take(OreType.Coal, fb.origin); fb.Wake();
            Run(30f);
            Assert.IsTrue(fb.Lit && Heat.HotAt(d.Centre) && Heat.HotAt(sm.Centre), "the lit burner covers both");
            Assert.Greater(d.outN, 0, "warm: the drill mines"); Assert.Greater(sm.outN, 0, "warm: the smelter makes bars");

            fb.on = false; fb.Wake(); Run(1f);
            Assert.IsFalse(Heat.HotAt(d.Centre), "burner out: cold again");
            int dn = d.outN, sn = sm.outN; float st = sm.Progress;
            Run(30f);
            Assert.AreEqual(dn, d.outN, "burner out: the drill stops"); Assert.AreEqual(sn, sm.outN, "burner out: the smelter stops");
            Assert.AreEqual(st, sm.Progress, 1e-4f, "stopped, not broken: its work stays where it was");

            Knobs.Set("ring1_place_cold", 0f); Assert.IsFalse(ColdRule.Stopped(d), "knob 0: today's rule, no cold stop");
        }

        [Test]
        public void PassiveBuildings_NeverStopCold()
        {
            var c = Chest.Make(new Vector2Int(60, -100)); var w = Wall.Make(new Vector2Int(62, -100));
            Assert.IsFalse(ColdRule.Stopped(c) || ColdRule.Stopped(w), "chest and wall work cold");
            Assert.IsFalse(ColdRule.IsMachine(BeltTile.Make(new Vector2Int(64, -100), 0)), "a belt is passive");
        }

        [Test]
        public void ColdLook_FrostsTheStoppedMachine_AndLetsGoWhenWarm()
        {
            var at = new Vector2Int(60, -100);
            var sm = Smelter.Make(at, 0);
            if (!Views.Get(sm.id)) Assert.Ignore("no views in this run");
            ColdLook.Refresh();
            Assert.AreEqual(1, ColdLook.ColdShown, "the cold smelter wears the frost");
            var fb = FieldBurner.Make(at + new Vector2Int(0, 3)); fb.Take(OreType.Coal, fb.origin); fb.Wake(); fb.Tick(0.5f);
            Assert.IsTrue(Heat.HotAt(sm.Centre));
            ColdLook.Refresh();
            Assert.AreEqual(0, ColdLook.ColdShown, "warm: the frost comes off");
        }

        [Test]
        public void Stacks_V2_BehindOneKnob()
        {
            Assert.AreEqual(10, Inv1.Stack(Item.Of(OreType.Iron)), "ships ON (Lead call)"); Knobs.Set("ring1_stacks_v2", 0f);
            Assert.AreEqual(2, Inv1.Stack(Item.Of(OreType.Iron)), "knob 0: the INV-1 sizes");
            Knobs.Set("ring1_stacks_v2", 1f);
            Assert.AreEqual(10, Inv1.Stack(Item.Of(OreType.Iron))); Assert.AreEqual(10, Inv1.Stack(Item.Of(OreType.Coal)));
            Assert.AreEqual(20, Inv1.Stack(Item.Of(OreType.IronBar))); Assert.AreEqual(5, Inv1.Stack(Item.Clip));
        }

        // ---- the placing check itself: a smelter at the cold ore field is allowed (knob 1), refused by the circle (knob 0)
        [Test]
        public void Place_AnythingAnywhere_UnderTheOneRule()
        {
            var at = new Vector2Int(60, -100);
            Assert.IsNotNull(BuildCircle.Why(BKind.Smelter, at, 2, null), "out of every build circle");
            int s0 = GameState.Stock[(int)BKind.Smelter]; GameState.Stock[(int)BKind.Smelter] = 1;
            try
            {
                var from = Grid.ToWorld(at) + new Vector3(0.5f, 0f, -1.5f);
                Assert.IsNull(Builder.Check(BKind.Smelter, at, null, from, 0, null), "ring1_place_cold 1: allowed");
                Knobs.Set("ring1_place_cold", 0f);
                Assert.AreEqual(BuildCircle.Outside, Builder.Check(BKind.Smelter, at, null, from, 0, null), "knob 0: today's rule");
            }
            finally { GameState.Stock[(int)BKind.Smelter] = s0; }
        }
        // ---- 4. PLAY3-4: under the one rule "home" follows the player's base (the lit stove with the most burn time)
        [Test]
        public void Home_FollowsTheMainLitStove_RaidsAndTheHeavyGoThere_Knob0IsTheFixedSpot()
        {
            Assert.AreEqual(Ring1.HomeHeatPos, ColdRule.HomePos, "nothing burns: the start spot");
            var far = Ring1.HomeHeatPos + new Vector3(120f, 0f, 40f); var near = Ring1.HomeHeatPos + new Vector3(-60f, 0f, 0f);
            var big = Campfire.Make(Grid.ToTile(far)); big.SetFuelS(300f); big.on = true;
            var small = FieldBurner.Make(Grid.ToTile(near)); small.SetFuelS(30f); small.on = true;
            Assert.IsTrue(big.Lit && small.Lit);
            Assert.Less(Vector3.Distance(ColdRule.HomePos, big.HeatPos), 0.01f, "the stove with the most burn time is home");
            Assert.IsTrue(Ring1Visits.IsHome(new Ring1Visits.Site { at = big.HeatPos }), "a raid there is a home raid");
            Assert.IsFalse(Ring1Visits.IsHome(new Ring1Visits.Site { at = Ring1.HomeHeatPos }), "the old spot is not home any more");
            Assert.IsTrue(Ring1Heavy.Goal(out var g)); Assert.Less(Vector3.Distance(new Vector3(g.x, 0f, g.z), new Vector3(big.HeatPos.x, 0f, big.HeatPos.z)), 3f, "the heavy goes for the base");
            Knobs.Set("ring1_place_cold", 0f);
            Assert.AreEqual(Ring1.HomeHeatPos, ColdRule.HomePos, "knob 0: the fixed spot as before");
        }
    }
}
