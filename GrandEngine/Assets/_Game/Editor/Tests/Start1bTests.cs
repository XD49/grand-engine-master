using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // START-1b (Lead 12-09): the zero start made fit for the director's Thursday play: the campfire reads as a fire, NEW RECIPE only
    // for what can be made, the lean prompt cuts "Hold right mouse", short stove status, slots on, no death spiral, raid ramp, tree gap.
    public class Start1bTests
    {
        Engineer en;

        [SetUp] public void Up()
        {
            FreshStatics.Begin(); Grid.Clear(); Knobs.Reload(); Building.SleepOn = true; Ring1.OnForTest = 1; Start1.Saved = -1; Ring1.SavedPlain = -1;
            Cmds.Reset(); Players.Reset(); Sack.Reset(); FieldBurner.Reset(); Campfire.Reset(); Bench.Reset(); Heat.Points.Clear(); Stove.Stoves.Clear(); HomeHeat.I = null;
            Raider.All.Clear(); Gleaner.All.Clear(); Raider.PackReset(); Ring1Visits.Reset(); OrePatches.Clear(); Craft.Queue.Clear(); Ring1Make.Held.Clear(); Ring1Make.Popped.Clear();
            foreach (var r in Ruin.All.ToArray()) if (r) Object.DestroyImmediate(r.gameObject); Ruin.All.Clear();
            System.Array.Clear(GameState.Stock, 0, GameState.Stock.Length); GameState.Catalysts = 0;
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
        }
        [TearDown] public void Down()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
            foreach (var g in Gleaner.All.ToArray()) if (g) Object.DestroyImmediate(g.gameObject);
            foreach (var r in Ruin.All.ToArray()) if (r) Object.DestroyImmediate(r.gameObject); Ruin.All.Clear();
            if (en) Object.DestroyImmediate(en.gameObject);
            Engineer.I = null; en = null; HomeHeat.I = null; Stove.Stoves.Clear();
            Raider.All.Clear(); Gleaner.All.Clear(); Raider.PackReset(); Grid.Clear(); FieldBurner.Reset(); Campfire.Reset(); Bench.Reset(); Heat.Points.Clear();
            Gather.Spots.Clear(); OrePatches.Clear(); Ring1Visits.Reset(); Craft.Queue.Clear(); Ring1Make.Held.Clear(); Ring1Make.Popped.Clear();
            Start1.OnForTest = -1; Start1.Saved = -1; Start1.Reset(); Ring1.OnForTest = -1; Unlocks.Opened = null;
            Knobs.Reload(); Craft.Reload(); Cmds.Reset(); Players.Reset(); Sack.Reset(); Fight.ResetAmmo(); Ring1Make.Reset();
            FreshStatics.End();
        }

        static void Zero(bool on) { Knobs.Set("ring1_start_zero", on ? 1 : 0); Start1.OnForTest = on ? 1 : 0; Craft.Reload(); Fight.ResetAmmo(); }
        void StandAt(Vector3 p) { if (!en) { en = Engineer.Make(p); Engineer.I = en; } en.transform.position = p; }
        static float Flat(Vector3 a, Vector3 b) { var v = a - b; v.y = 0f; return v.magnitude; }

        [Test]
        public void Campfire_ReadsAsAFire_NotAChest()
        {
            Zero(true); StandAt(Ring1.PlainStartPos); Start1.Build();
            var f = Campfire.Fires[0];
            Assert.IsFalse(Hud.Openable(f), "no chest window");
            Assert.AreEqual(Campfire.BurningText, Campfire.AimHint(f)); StringAssert.DoesNotContain("chest", Campfire.AimHint(f).ToLower());
            f.SetFuelS(0f); Assert.IsFalse(f.Lit); Assert.AreEqual(Campfire.OutText, Campfire.AimHint(f)); Assert.AreEqual("Fire out", HudLean.Prompt(Campfire.OutText));
            // E feeds it wood (TUNE-1's E line), "E: Feed"
            Ring1Take.AutoForTest = 0; en.Add(OreType.Wood); StandAt(f.Centre + Vector3.right);
            Assert.AreEqual(Ring1Take.What.Stove, Ring1Take.Offer(en)); StringAssert.StartsWith("E: Feed", Ring1Take.Hint(Ring1Take.What.Stove, en));
            Assert.IsNull(en.NearChest, "not a chest by it");
            // broken: a dead fire, never a ruined chest; the repair brings a campfire back (was a field burner)
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true; // rubble Destroy in edit mode
            var tile = f.origin; Ruin.Break(f); var ru = Ruin.At(tile); Assert.IsNotNull(ru);
            Assert.AreEqual("dead fire", Ring1Hold.RuinName(ru));
            string h = Ring1Hold.Hint(en, null, ru); StringAssert.DoesNotContain("chest", h.ToLower()); StringAssert.StartsWith("Dead fire", h); Assert.AreEqual("Dead fire", HudLean.Prompt(h));
            for (int i = 0; i < Ring1Hold.ScrapCostFor(ru); i++) en.Add(OreType.Scrap);
            StringAssert.StartsWith("Hold E: rebuild the dead fire", Ring1Hold.Hint(en, null, ru)); Assert.AreEqual("E: Rebuild", HudLean.Prompt(Ring1Hold.Hint(en, null, ru)));
            StandAt(Grid.ToWorld(tile) + Vector3.right);
            var r = Cmds.Apply(new Cmd { kind = CmdKind.Rebuild, tile = tile, b = 1 });
            Assert.IsTrue(r.Ok, r.why); { Assert.IsInstanceOf<Campfire>(Grid.At(tile), "a campfire again"); Assert.IsFalse(((Campfire)Grid.At(tile)).Lit, "cold"); }
        }

        [Test]
        public void LeanPrompts_RightMouseCut_StoveStatusShort()
        {
            Assert.AreEqual("Right mouse: Mine", HudLean.Prompt("Hold right mouse: mine iron (300 left)"));
            Assert.AreEqual("Right mouse: Pick", HudLean.Prompt("Hold right mouse: pick up"));
            Zero(true); StandAt(Ring1.PlainStartPos);
            var h = HomeHeat.Make(HomeHeat.Tile); h.items.Clear(); h.SetFuelS(30f); Assert.IsTrue(h.Lit); Assert.AreEqual(0, h.Coal, "burning its last coal");
            StandAt(h.Centre + Vector3.right);
            Knobs.Set("ring1_hud_lean", 1);
            try
            {
                string s = FieldBurner.HintFor(en);
                Assert.AreEqual("Stove: burning", s); Assert.AreEqual(s, HudLean.Prompt(s)); StringAssert.DoesNotContain("0/", s);
                h.SetFuelS(0f); Assert.AreEqual("Stove: no coal", FieldBurner.HintFor(en));
            }
            finally { Knobs.Set("ring1_hud_lean", 0); }
            StringAssert.Contains("coal", FieldBurner.HintFor(en), "lean off: as before");
            Assert.AreEqual("Stove", Ore.Name(OreType.HomeStove), "never the code name");
        }

        [Test]
        public void NewRecipe_OnlyWhenMakeable_PlayerNames()
        {
            Zero(true); StandAt(Ring1.PlainStartPos); Ring1Make.Reset();
            string popped = null; Unlocks.Opened = (a, b) => popped = b;
            en.Add(OreType.Wood); en.Add(OreType.Scrap); en.Add(OreType.Coal); // materials of many rows, none makeable yet
            Assert.IsNull(popped, "holding a material pops nothing under the zero start");
            Assert.IsNull(Ring1Make.StepPop(1f), "nothing makeable");
            en.Add(OreType.Wood); en.Add(OreType.Wood); // 3 wood: the campfire
            var got = Ring1Make.StepPop(1f);
            Assert.IsNotNull(got); CollectionAssert.Contains(got, "Campfire"); Assert.AreEqual(string.Join(", ", got), popped);
            foreach (var n in got) { Assert.AreNotEqual("HomeStove", n); StringAssert.DoesNotContain("Heater", n); StringAssert.DoesNotContain("Smelter", n); StringAssert.DoesNotContain("drill", n.ToLower()); }
            popped = null; Assert.IsNull(Ring1Make.StepPop(1f), "once only"); Assert.IsNull(popped);
            for (int i = 0; i < 6; i++) en.Add(OreType.Scrap); en.Add(OreType.Coal); en.Add(OreType.Coal);
            got = Ring1Make.StepPop(1f); Assert.IsNotNull(got); CollectionAssert.Contains(got, "Stove", "the stove by its player name");
            // knob off: the old line on the first held material
            Zero(false); popped = null; Ring1Make.Held.Clear(); en.Add(OreType.Scrap); Assert.IsNotNull(popped, "today's behaviour with the knob off");
        }

        [Test]
        public void Slots_OnWithTheZeroStart()
        {
            Zero(false); Assert.AreEqual(Knobs.GetI("ring1_inv_slots", 0) > 0, Inv1.On, "knob off: as the slots knob says");
            Zero(true); StandAt(Ring1.PlainStartPos);
            Assert.IsTrue(Inv1.On); Assert.AreEqual(Knobs.GetI("ring1_inv_slots", 0) > 0 ? Knobs.GetI("ring1_inv_slots", 0) : 10, Inv1.Slots);
            Assert.AreEqual(0, Inv1.SlotsUsed(en), "the zero start's empty sack");
            en.Add(OreType.Pick); en.Add(OreType.Axe); Assert.AreEqual(0, Inv1.SlotsUsed(en), "tools are worn (INV-1 data): no slot");
            for (int i = 0; i < 10; i++) en.Add(OreType.Iron);
            Assert.AreEqual(Mathf.CeilToInt(10f / Inv1.Stack(Inv1.IdOf(OreType.Iron))), Inv1.SlotsUsed(en), "iron stacks");
            for (int i = 0; i < 6; i++) en.Add(OreType.Scrap);
            Assert.LessOrEqual(Inv1.SlotsUsed(en), Inv1.Slots, "the smelter's 10 iron + 6 scrap fit");
            // G drops a stack (TUNE-1)
            Quick.Hold(Item.Of(OreType.Iron)); int dropped = Ring1Take.DropHeld(en); Quick.HeldItem = Item.None;
            Assert.AreEqual(Inv1.Stack(Inv1.IdOf(OreType.Iron)), dropped, "one stack"); Assert.AreEqual(10 - dropped, en.CountOf(OreType.Iron));
        }

        [Test]
        public void Down_KeepsTools_WakesAtTheNearestLitFire()
        {
            Zero(true); StandAt(Ring1.PlainStartPos); Start1.Build();
            var home = Campfire.Fires[0];
            var far = Campfire.Make(Grid.ToTile(Ring1.HomeHeatPos + new Vector3(30f, 0f, 0f))); far.SetFuelS(60f); Assert.IsTrue(far.Lit);
            en.Add(OreType.Axe); en.Add(OreType.Pick); for (int i = 0; i < 4; i++) en.Add(OreType.Wood); en.Add(OreType.Iron);
            var fell = Ring1.HomeHeatPos + new Vector3(40f, 0f, 0f); StandAt(fell);
            var p = Players.Get(0); Players.Hurt(0, 9999f); Assert.IsTrue(p.Dead);
            Assert.AreEqual(1, en.CountOf(OreType.Axe), "the axe stays"); Assert.AreEqual(1, en.CountOf(OreType.Pick), "the pick stays");
            Assert.AreEqual(0, en.CountOf(OreType.Wood)); Assert.AreEqual(1, Sack.Drops.Count, "the rest lies where you fell");
            Assert.Less(Flat(Sack.Drops[0].pos, fell), 0.5f);
            for (int i = 0; i < 400 && p.Dead; i++) Players.Tick(0.1f);
            Assert.IsFalse(p.Dead);
            Assert.IsTrue(p.wakeAt.HasValue); Assert.Less(Flat(en.transform.position, far.Centre), Campfire.WarmM, "woke by the nearest lit fire");
            Assert.IsTrue(Heat.WarmAt(en.transform.position), "in its warmth");
            // no lit fire anywhere: home, beside a new dying fire
            far.SetFuelS(0f); home.SetFuelS(0f); Assert.IsFalse(far.Lit || home.Lit);
            StandAt(fell); Players.Hurt(0, 9999f); for (int i = 0; i < 400 && p.Dead; i++) Players.Tick(0.1f);
            var f = Grid.At(Start1.FireTile) as Campfire; Assert.IsNotNull(f, "a fire at the start spot"); Assert.IsTrue(f.Lit);
            Assert.AreEqual(Start1.FireS, f.FuelS, 0.5f, "a dying fire, as the start");
            Assert.Less(Flat(en.transform.position, Ring1.PlainStartPos), 0.5f, "at the home spot");
            Assert.IsNull(HomeHeat.I, "no free stove"); Assert.AreEqual(1, en.CountOf(OreType.Axe));
            Assert.AreEqual(0, en.CountOf(OreType.Coal), "no wake coal under the zero start");
        }

        [Test]
        public void Raid2_Comes_AfterADown_AndTheStoveOut()
        {
            Zero(true); StandAt(Ring1.PlainStartPos); Start1.Build();
            Knobs.Set("ring1_place_as_building", 0f); /* SET-1: the old drop-on-make */ en.Add(OreType.HomeStove); Start1.Step(en, 0.1f);
            for (int i = 0; i < 6; i++) HomeHeat.I.Take(OreType.Coal, HomeHeat.I.origin);
            HomeHeat.I.Tick(0.1f); Assert.IsTrue(HomeHeat.I.Lit);
            for (float t = 0f; t < Start1.FirstRaidS + 30f && Ring1Visits.Visits == 0; t += 0.5f) { HomeHeat.I.Tick(0.5f); Ring1Visits.Tick(0.5f); }
            Assert.AreEqual(1, Ring1Visits.Visits, "raid 1");
            Fight.Ammo = 0; Fight.Clips = 0; // shot dry in raid 1
            var p = Players.Get(0); Players.Hurt(0, 9999f); Assert.IsTrue(p.Dead); // down in raid 1
            for (int i = 0; i < 400 && p.Dead; i++) Players.Tick(0.1f);
            Assert.AreEqual(Fight.Mag, Fight.Ammo, "wake ammo: a full pistol"); Assert.AreEqual(1, Fight.Clips, "and one spare clip");
            Fight.Clips = 5; Players.Hurt(0, 9999f); for (int i = 0; i < 400 && p.Dead; i++) Players.Tick(0.1f);
            Assert.AreEqual(5 - Mathf.FloorToInt(5 * Knobs.Get("down_clip_drop", 0.5f)), Fight.Clips, "a top-up, never an add (the old down_clip_drop pile still drops)");
            Raider.All.Clear(); HomeHeat.I.SetFuelS(0f); HomeHeat.I.Tick(0.1f); Assert.IsFalse(HomeHeat.I.Lit, "the stove went out");
            float t2 = 0f;
            for (; t2 < Start1.Raid2GapS + 60f && Ring1Visits.Visits == 1; t2 += 0.5f) { HomeHeat.I.Tick(0.5f); foreach (var f in Campfire.Fires) f.Tick(0.5f); Players.Tick(0.5f); Ring1Visits.Tick(0.5f); }
            Assert.AreEqual(2, Ring1Visits.Visits, $"raid 2 came (sites {Ring1Visits.Sites.Count}, LitT {Start1.LitT:0}, raid1T {Start1.Raid1T:0})");
            Assert.AreEqual(Start1.Raid2GapS, t2, Start1.FirstRaidS + 2f, "about raid2_gap after raid 1");
        }

        [Test]
        public void PickUp_ABuilding_NeverOverTheSackLimit([Values(false, true)] bool zero)
        {
            Zero(zero); Knobs.Set("ring1_inv_slots", 0); Start1.Build(); foreach (var sp0 in Spill.All) if (sp0) Object.DestroyImmediate(sp0.gameObject); Spill.All.Clear(); // zero off: the old sack (cap); zero on: INV-1's slots
            var at = Grid.ToTile(Ring1.HomeHeatPos + new Vector3(-6f, 0f, 4f));
            var sm = Smelter.Make(at, 0); GameState.Stock[(int)BKind.Smelter] = 0;
            for (int i = 0; i < 20; i++) sm.Take(OreType.Iron, sm.origin); // a working machine full of ore
            StandAt(sm.Centre + new Vector3(1f, 0f, 0f));
            for (int i = 0; i < 6; i++) en.Add(OreType.Iron);
            var r = Cmds.Apply(new Cmd { kind = CmdKind.Remove, tile = sm.origin });
            if (zero) Assert.LessOrEqual(Inv1.SlotsUsed(en), Inv1.Slots, $"slots ({r.why})");
            else { Assert.IsTrue(r.Ok, r.why); Assert.LessOrEqual(Sack.Count(en), Sack.Cap, "SACK n/cap"); }
            int lying = 0; foreach (var sp in Spill.All) if (sp) foreach (var t in sp.ore) if (t == OreType.Iron) lying++;
            int kept = en.CountOf(OreType.Iron) + lying + (Grid.At(at) is Smelter s2 ? s2.oreN : 0);
            Assert.AreEqual(26, kept, "nothing lost: what doesn't fit lies at your feet or stays in it");
        }

        [Test]
        public void Down_NeverWakesBesideARaider()
        {
            Zero(true); StandAt(Ring1.PlainStartPos); Start1.Build(); Raider.All.Clear();
            var home = Campfire.Fires[0]; home.SetFuelS(60f);
            var camp = Campfire.Make(Grid.ToTile(Ring1.HomeHeatPos + new Vector3(60f, 0f, 0f))); camp.SetFuelS(60f); Assert.IsTrue(camp.Lit);
            var fell = Ring1.HomeHeatPos + new Vector3(62f, 0f, 0f);
            var r = new Raider(camp.Centre + new Vector3(2f, 0f, 0f), 0, false, false, false); Raider.All.Add(r); // the one that downed you, at the ore camp
            try
            {
                var w = Start1.WakeAt(fell);
                Assert.Greater(Flat(w, r.pos), Start1.WakeSafeM, "not beside the raider");
                Assert.Less(Flat(w, home.Centre), Campfire.WarmM, "at the home fire instead");
                r.pos = home.Centre + new Vector3(3f, 0f, 0f); // now it sits at home too: the fire farthest from it
                w = Start1.WakeAt(fell);
                Assert.Less(Flat(w, camp.Centre), Campfire.WarmM, "the camp, the farther one");
                r.hp = 0f; Assert.Less(Flat(Start1.WakeAt(fell), camp.Centre), Campfire.WarmM, "a dead raider does not count");
            }
            finally { Raider.All.Clear(); }
        }

        [Test]
        public void Raids_TwoOfOne_ThenTwo_Raid2Gap()
        {
            Zero(true);
            Assert.AreEqual(1, Start1.RaidSize(0, 5)); Assert.AreEqual(1, Start1.RaidSize(1, 5)); Assert.AreEqual(2, Start1.RaidSize(2, 5)); Assert.AreEqual(2, Start1.RaidSize(6, 5));
            Assert.AreEqual(480f, Start1.Raid2GapS, 0.01f);
            StandAt(Ring1.PlainStartPos); Start1.Build();
            var h = HomeHeat.Make(HomeHeat.Tile); for (int i = 0; i < 20; i++) h.Take(OreType.Coal, h.origin); h.Tick(0.1f); Assert.IsTrue(h.Lit);
            float t = 0f, t1 = -1f, t2 = -1f;
            for (; t < Start1.FirstRaidS + Start1.Raid2GapS + 120f && Ring1Visits.Visits < 2; t += 0.5f)
            {
                h.items.Clear(); h.SetFuelS(500f); Ring1Visits.Tick(0.5f);
                if (Ring1Visits.Visits == 1 && t1 < 0f) { t1 = t; Assert.AreEqual(1, Ring1Enemy.Alive, "raid 1: one"); foreach (var rr in Raider.All.ToArray()) rr.hp = 0f; Raider.All.Clear(); }
                if (Ring1Visits.Visits == 2 && t2 < 0f) t2 = t;
            }
            Assert.Greater(t1, 0f); Assert.Greater(t2, 0f);
            Assert.AreEqual(Start1.Raid2GapS, t2 - t1, 2f, "raid 2 comes ring1_zero_raid2_gap_s after raid 1");
            Assert.AreEqual(1, Ring1Enemy.Alive, "raid 2: one raider");
        }

        [Test]
        public void StartTrees_KeepAWalkingGap()
        {
            Zero(true); StandAt(Ring1.PlainStartPos); Start1.Build();
            OrePatches.All.AddRange(Ring1.Patches(777)); OrePatches.Seed = 777; Knobs.Set("ring1_zero_wood_n", 24); Gather.Seed(777);
            float gap = Gather.TreeGapM; Assert.Greater(gap, 2f * Knobs.Get("ring1_zero_tree_col_r", 0.35f) + 0.7f + 0.2f, "two trunks leave room for the player (0.7 m wide)");
            int trees = 0, close = 0;
            for (int i = 0; i < Gather.Spots.Count; i++)
            {
                if (Gather.Spots[i].kind != Gather.Kind.Snag) continue; trees++;
                for (int j = 0; j < Gather.Spots.Count; j++) if (j != i && Flat(Gather.Spots[i].pos, Gather.Spots[j].pos) < gap - 0.01f) close++;
            }
            Assert.Greater(trees, 20);
            Assert.LessOrEqual(close, 2, "no tree crowds another spot (12 tries each; at most a rare miss)");
        }
    }
}
