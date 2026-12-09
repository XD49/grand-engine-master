using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // All graybox tuning in one place.
    public static class Tune
    {
        // v7.3: the v6 combo burn (fuel line, fire streak, combo arm, stoking rack, combo codex) is switched off so the
        // burn screen shows only what the v7 loop uses. Set true to bring all of it back; nothing was deleted.
        public static bool Combos = false;
        // Overdrive pushes: each push steps the payout up a gentle ladder (playtest 3: x2 per push hit millions) and jumps the heat
        // by a random amount that grows every push. Tap SPACE to push, hold F to ship (and to ignite).
        // v6.6: pushes add steps, they don't multiply. Multiplier = 1 + 0.25 per step (a red push is 2 steps, a short shift half).
        public const float PushStep = 0.25f;
        public const float IncLo = 4f, IncHi = 30f, IncGrowth = 1.12f;
        public const float SpoolTime = 0.6f;
        public const float RedlineOdds = 0.6f; // v6.6: ship 60%+ of the way from the red's edge to the hidden limit = redline
        // v6.6 gear-shift push: hold SPACE, the rev needle climbs (faster as it goes); release inside the window.
        // The window sits somewhere near the top and moves a little every push; it narrows the deeper you are in the red.
        // Rev Bench: knobs (rev_time_s, win_center_lo/hi, win_half) so the bench's tuning panel can change them live; defaults = Engine Draft 1
        public static float RevTime => Knobs.Get("rev_time_s", 1.05f);
        public static float WinCenterLo => Knobs.Get("win_center_lo", 0.77f);
        public static float WinCenterHi => Knobs.Get("win_center_hi", 0.93f);
        public static float WinHalf => Knobs.Get("win_half", 0.045f);
        public const float WinShrink = 0.45f; // Engine Draft 1 green zone (was 0.66-0.86, 0.05)
        // heat factor and step size per result: short, clean, perfect, over-rev
        public static readonly float[] ShiftHeat = { 0.6f, 1f, 0.75f, 2.6f };
        public static readonly float[] ShiftStep = { 0.5f, 1f, 1f, 1f };
        public static readonly string[] ShiftName = { "SHORT SHIFT", "CLEAN SHIFT", "PERFECT SHIFT", "OVER-REV" };
        // One rule for every rev-and-release (the engine shift and the strike call): 0 short, 1 clean, 2 perfect, 3 over-rev.
        // Covered by Editor/Tests/RuleTests.cs.
        public static int Grade(float rev, float center, float half, float perfectHalf)
            => rev >= 1f || rev > center + half ? 3 : rev < center - half ? 0 : Mathf.Abs(rev - center) <= perfectHalf ? 2 : 1;
        // v6.6 risk: no fuse, no timer. Inside the red there is a hidden safe margin (about 3-5 clean pushes deep, never shown),
        // then the real limit hides a random way further on. Over-revs eat the margin fast. Tolerance research grows it.
        public const float RedGrace = 16f, GracePerTolerance = 3f, LimitSd = 9f, ChargeLimitSd = 2.5f;
        public const int EmberPerRedShift = 1, EmberPerPerfect = 1;
        // v6.6 engine integrity: meltdowns crack the relic; feeding it assembled goods mends it. 0 = the engine goes dark.
        public const float IntegrityMax = 100f, CrackBase = 18f, CrackPerCharge = 6f, CrackPerPush = 1.5f;
        public const float ShipHold = 0.45f; // Engine Draft 1 (was 0.4)

        public const float CeilingMean = 100f, CeilingSd = 10f, CeilingPerTolerance = 12f;
        public const float HeatIdle = 5f, HeatPerOreBurning = 1f;
        // v6.2 machines
        public const int RackSlots = 8;
        public const float ArmCatchTime = 3f, InserterTime = 0.9f;
        // v6.1 honest gauge: red band = mean +- RedHalf; the ceiling is always inside it; steps in the red are small
        public const float RedHalf = 20f, RedFeedStep = 1f, RedComboStep = 2f, RedPushLo = 3f, RedPushHi = 5f;
        public const int VentsPerRun = 2;
        public const float VentFuelCut = 0.4f, VentHeat = 18f;
        // v6.3: a meltdown is a real loss. Salvage 25% of the fuel value, pay 60% for the engine repair (net -35%).
        public const float SalvageShare = 0.25f, RepairShare = 0.4f; // v6.6: lighter, integrity is the real cost now
        public const float RedPay = 2f; // anything done in the red pays double
        public const float EmberPerCharge = 0.25f;
        public const float RedlineMult = 1.3f;

        public const float FillBonusMin = 0.4f, FillBonusMax = 1.2f; // unused since v5 (rule 1 replaced it)
        // v5 rule 1: the burn eats fuel. One item every BurnEat seconds; push k costs 1 + k/2 items. Empty = flame-out (auto ship, no redline).
        public static float BurnEat => Knobs.Get("burn_eat_s", 2.5f); // first-10 trial (was const 1.5)
        public static int PushCost(int pushes) => 1 + pushes / 2;
        public const float GearTime = 6f, CircuitTime = 10f, LensTime = 16f; // v6.4: slower, 3-4 inputs
        // v6.4 charges (waystones): rare finds only, never bought. Each socketed charge widens the red and blurs the ceiling.
        public const float ChargeRedWiden = 4f, ChargeSdAdd = 2.5f;
        public const float ChargeHandOdds = 1f / 40f, ChargeAuriteOdds = 1f / 15f, ChargeDrillOdds = 1f / 150f;
        public const float VarietyPerType = 0.2f;

        // Stakes: one-use catalysts
        public const int Sockets = 6;
        public const float CatalystAdd = 0.5f; // v6.5: the first charge adds +0.5x pay, each more adds 20% less (6 = x2.84)
        public static float ChargeMult(int n) => 1f + CatalystAdd * (1f - Mathf.Pow(0.8f, n)) / 0.2f;
        public const float BlastBase = 3.5f, BlastPerCatalyst = 3.5f, CraterRadius = 18f;
        public const float RespawnTime = 4f;
        public const float WreckRepairShare = 0.5f;
        public const float RepairAura = 2.5f, RepairTick = 0.08f; // walk past wrecks and they fix themselves

        // Streak
        public const float StreakWindow = 60f, StreakStep = 0.1f, StreakCap = 2f;

        // v6.6 engine stages (no clock): ship this much in total to wake the next stage
        public const float FirstQuota = 2000f, QuotaGrowth = 3f; // v7.4: x10 score scale (a bar scores 10x its value); stage 1 = 200 old points
        // v7.4 C: bars score ScoreScale x their value x their milestone multiplier.
        public const int ScoreScale = 10;
        // v7.4 B: smelt this many bars of one type in a run and that type's score doubles (each step).
        public static readonly int[] MilestoneAt = { 100, 300, 800, 2000, 5000 }; // v7.4.1: first x2 later (stage 2 went by in 3 min)
        // v7.3 smelting: shipping queues a batch; bars come out one per BarTime / speed.
        public const float BarTime = 1.0f, HotStep = 0.06f, MultSpeed = 0.15f;
        public const int HotMax = 5;
        // v7.3 fire from perfect shifts in a row: 2 heating up, 4 on fire, 6 blazing. Bonus to the batch's bars and speed.
        public static readonly float[] FireYield = { 1f, 1.15f, 1.35f, 1.6f, 1.9f }, FireSpeed = { 1f, 1.15f, 1.3f, 1.5f, 1.75f };
        public static readonly int[] FireAt = { 0, 2, 4, 6, 8 }; // [4] = White heat (engine tree)
        // v7.2: the engine's ore hopper and bar tray. Research grows the hopper.
        public const int HopperBase = 24, HopperPerLevel = 12;

        // Hand work
        public const float MoveSpeed = 4.5f;
        public static float MineTime => Knobs.Get("mine_time_s", 0.8f); // first-10 trial (was const 1.4)
        public const float HandFeedInterval = 0.18f;
        public const float PickupInterval = 0.04f; // v8: holding E picks up fast (was 0.12)
        // PF-3: one reach for everything the player does by hand (build, mine, open, pick up, turn), Factorio's 10 tiles. Measured
        // from the player to the nearest edge of the building (to its centre, less half its size), or to an ore tile's centre.
        public static float Reach => Knobs.Get("reach_m", 10f);
        public static bool InReach(Vector3 from, Vector2Int origin, Vector2Int size)
        {
            var c = new Vector3(origin.x + (size.x - 1) * 0.5f, 0f, origin.y + (size.y - 1) * 0.5f) - from; c.y = 0f;
            return c.magnitude <= Reach + (Mathf.Max(size.x, size.y) - 1) * 0.5f;
        }
        public static bool InReach(Vector3 from, Building b) => b != null && InReach(from, b.origin, b.foot != null ? new Vector2Int(2, 1) : b.size);
        public const string TooFar = "Too far";

        // Factory
        public const float BeltSpeed = 2.2f;      // tiles per second
        public const float DrillInterval = 2.0f;   // seconds per ore at vein rate 1
        public const float BigDrillMult = 3f;
        public const float SmeltTime = 1.6f;
        public const float ForgeTime = 20f;
        public const int ForgeInput = 3;
    }

    public enum Upg { Capacity, Carry, Pick, Tolerance }
    public enum BKind { Belt, Splitter, Smelter, Forge, Drill, BigDrill, Assembler, Rack, Arm, Inserter, Chest, Lab, Wall, Turret, Underground, Tap, Shaft, BurnerArm, LongArm } // Underground: M1 v2 C1-3 (at the end: arrays by kind keep their order)

    public static class GameState
    {
        public static long Credits;
        public static int Runs, Meltdowns, Redlines;
        public static readonly int[] Level = new int[4];
        public const int Kinds = 19; // C1-4: + Tap, Shaft (Ground Shaft), BurnerArm; PF-7: + LongArm
        public static readonly int[] Stock = new int[Kinds];   // buildings in hand, by BKind
        public static readonly int[] Bought = new int[Kinds];
        public static int Catalysts;                       // carried by the engineer
        public static int Embers;                          // v6.5: Ember shards, thrown out by ships from the red; research needs them
        public static float Integrity = Tune.IntegrityMax; // v6.6
        public static int Streak;
        public static float LastShipTime = -999f;
        public static float SessionStart;
        public static int BonusCapacity, BonusCarry, BonusTolerance;
        public static float StreakCapBonus;

        public static void Reset()
        {
            Credits = 0; Runs = Meltdowns = Redlines = 0;
            for (int i = 0; i < Level.Length; i++) Level[i] = 0;
            for (int i = 0; i < Stock.Length; i++) { Stock[i] = 0; Bought[i] = 0; }
            Catalysts = 0; Embers = 0; Integrity = Tune.IntegrityMax; Streak = 0; EngineTree.Reset(); Surges.Reset(); LastShipTime = -999f;
            BonusCapacity = BonusCarry = BonusTolerance = 0; StreakCapBonus = 0; ForgeYield = 0.3f; QueueCap = 2; SmeltSpeed = 1f; SmeltSlots = 1; LongBurn = 1f; BarsMade = 0; Smelted[0] = Smelted[1] = Smelted[2] = 0; Combo.ResetCodex();
            delivered.Clear(); deliveredSum = 0; BestPerMinute = 0;
        }

        public static int Capacity => 12 + 6 * Level[(int)Upg.Capacity] + BonusCapacity;
        public static int Hopper => EngineCore.Continuous ? Mathf.Max(1, Knobs.GetI("tray_cap", 50)) : Tune.HopperBase + Tune.HopperPerLevel * Level[(int)Upg.Capacity];
        // v7.2: bars per ore at x1. Refining research raises it.
        public static float ForgeYield = 0.3f;
        // v7.3: how many batches the engine can queue, and how fast it smelts. Research raises both.
        public static int QueueCap = 2;
        public static float SmeltSpeed = 1f;
        public static int BarsMade;
        // v7.4: bars smelted this run per type (iron, copper, aurite) and the milestone multiplier they earned.
        public static readonly int[] Smelted = new int[3];
        public static int MilestoneLevel(int f) { int n = 0; foreach (var a in Tune.MilestoneAt) if (Smelted[f] >= a) n++; return n; }
        public static int BarMult(int f) => 1 << MilestoneLevel(f);
        public static int NextMilestone(int f) { foreach (var a in Tune.MilestoneAt) if (Smelted[f] < a) return a; return -1; }
        public static long BarScore(OreType bar) => (long)Mathf.Round((long)Ore.Value(bar) * Tune.ScoreScale * BarMult((int)bar - 3) * EngineTree.ScoreMult);
        public static int Carry => 999999; // v7.1: no carry limit and no slowdown (playtest: a full stack ruined the run)
        public static float MineTime => Tune.MineTime * Mathf.Pow(0.8f, Level[(int)Upg.Pick]);
        public static int Tolerance => Level[(int)Upg.Tolerance] + BonusTolerance;
        public static float CeilingMean => Tune.CeilingMean + Tune.CeilingPerTolerance * Tolerance;

        public static float StreakMult => Streak <= 1 ? 1f : Mathf.Min(Tune.StreakCap + StreakCapBonus, 1f + Tune.StreakStep * (Streak - 1));
        public static float StreakLeft => Mathf.Max(0, Tune.StreakWindow - (Time.time - LastShipTime));

        // Factory score: fuel value delivered to the engine in the last 60 s.
        static readonly Queue<(float t, int v)> delivered = new Queue<(float, int)>();
        static int deliveredSum;
        public static void Delivered(int v) { delivered.Enqueue((Time.time, v)); deliveredSum += v; }
        public static int ValuePerMinute { get { while (delivered.Count > 0 && Time.time - delivered.Peek().t > 60f) deliveredSum -= delivered.Dequeue().v; return deliveredSum; } }
        public static int BestPerMinute;

        public static readonly string[] UpgNames = { "Engine capacity +6", "Carry stack +4", "Faster pick", "Engine tolerance (push further)" };
        public static readonly string[] BNames = { "Belt x2", "Splitter", "Smelter", "Forge", "Burner drill", "Heat drill", "Fitter", "Rack", "Fast arm", "Arm", "Chest", "Lab", "Wall", "Gun turret", "Underground belt x2", "Tap", "Ground shaft x2", "Burner arm", "Long arm" };

        // Smelter phase 2: the credit shop (UpgCost, BuildCost, BuyUpg, BuyBuild) is gone (no ships pay credits).
        // One placed unit is worth its recipe's bars (repairs).
        public static float UnitValue(BKind k) => Craft.BarsIn(k);

        // Smelter phase 2 research: smelt slots (Slot 2-4) and the bonus timer (Long burn I-III)
        public static int SmeltSlots = 1;
        public static float LongBurn = 1f;

    }

    // Luck-rolled ore and its processed forms.
    public enum OreType { Iron, Copper, Aurite, IronBar, CopperBar, AuriteCut, Gear, Circuit, Lens, Coal, Clip, Plug, Cam, Stone, Brick,
        Scrap, Pick, HeaterII, Sledge, FieldBurner, FieldMast, HeaterIII, KeyPart, // R13: the field mast; R8: heater III and the key part nothing in ring 1 gives; Ring 1 R12: scrap from the pile and the first hand-made things (before the building items)
        // PF-6 A0: a building as an item (what a Fitter makes and eats, what arms, belts and chests carry), in BKind order; in your hands it is stock
        BBelt, BSplitter, BSmelter, BForge, BDrill, BBigDrill, BAssembler, BRack, BArm, BInserter, BChest, BLab, BWall, BTurret, BUnderground, BTap, BShaft, BBurnerArm, BLongArm,
        Bench, Wood, Ration, Campfire, Axe, HomeStove, Bunk } // GATHER-1: wood, the tinned ration, the campfire (appended: saves store ints). INV-1: the work bench (a pocket building, set down like the field mast); after the building items, so it is not one of them. // Stone, Brick: M1 v2 C1-1 (at the end: Raw / Process lean on the order). Plug, Cam: smelter phase 2 research keys (working names)
    public enum Family { Iron, Copper, Aurite }

    public static class Ore
    {
        public static readonly OreType[] Goods = { OreType.Iron, OreType.Copper, OreType.Aurite, OreType.IronBar, OreType.CopperBar, OreType.AuriteCut, OreType.Gear, OreType.Circuit, OreType.Lens, OreType.Coal, OreType.Clip, OreType.Plug, OreType.Cam, OreType.Stone, OreType.Brick };
        // PF-6 A0: every item kind, building items included (arrays indexed by (int)OreType are this long); Goods = without them (filter rows)
        public static readonly OreType[] All = (OreType[])System.Enum.GetValues(typeof(OreType));
        public static bool IsBuild(OreType t) => t >= OreType.BBelt && t <= OreType.BLongArm; // INV-1: items after the building items (the bench) are not buildings
        public static BKind KindOf(OreType t) => (BKind)(t - OreType.BBelt);
        public static OreType OfKind(BKind k) => OreType.BBelt + (int)k;

        public static int Value(OreType t)
        {
            switch (t)
            {
                case OreType.Iron: return 1;
                case OreType.Copper: return 2;
                case OreType.Aurite: return 6;
                case OreType.IronBar: return 3;
                case OreType.CopperBar: return 5;
                case OreType.AuriteCut: return 15;
                case OreType.Gear: return 16;
                case OreType.Circuit: return 50;
                case OreType.Lens: return 140;
                case OreType.Coal: return 1;
                case OreType.Plug: return 25;
                case OreType.Cam: return 60;
                case OreType.Stone: return 1;
                case OreType.Brick: return 2;
            }
            return 1;
        }

        // v6.6: how much engine integrity one shipped item mends (assembled goods only)
        public static float Mend(OreType t) => t == OreType.Gear ? 0.5f : t == OreType.Circuit ? 2f : t == OreType.Lens ? 6f : 0f;
        // v7.1: coal is the engine's fuel. It is not an ore to smelt and not a part.
        public static bool Raw(OreType t) => t < OreType.IronBar;
        public static bool Processed(OreType t) => t >= OreType.IronBar && t < OreType.BBelt && t != OreType.Coal && t != OreType.Clip && t != OreType.Stone; // stone is mined, brick is smelted
        public static bool Part(OreType t) => t >= OreType.Gear && t < OreType.BBelt && t != OreType.Coal && t != OreType.Clip && t != OreType.Stone && t != OreType.Brick; // assembled goods (a clip is ammo, not a part)
        public static Family FamilyOf(OreType t) => (Family)((int)t % 3);
        public static OreType Process(OreType t) => t == OreType.Stone ? OreType.Brick : Processed(t) ? t : (OreType)((int)t + 3);
        public static string Name(OreType t) => IsBuild(t) ? GameState.BNames[(int)KindOf(t)].Replace(" x2", "") : t == OreType.IronBar ? "Iron bar" : t == OreType.CopperBar ? "Copper bar" : t == OreType.AuriteCut ? "Cut aurite"
            : t == OreType.HeaterII ? "Heater II" : t == OreType.FieldBurner ? "Field burner" : t == OreType.FieldMast ? "Field mast" : t == OreType.HeaterIII ? "Heater III" : t == OreType.KeyPart ? "???" : t == OreType.Circuit ? "Control plate" : t == OreType.Cam ? "Copper wire" : t == OreType.Plug ? "Study pack" : t == OreType.Ration ? "Tinned ration" : t == OreType.HomeStove ? "Stove" : t.ToString(); // C1-5 player names (enum names stay)
        // v7.1: coal sits apart from the metal families (combos treat it as no family)

        public static Color Color(OreType t)
        {
            if (IsBuild(t)) return Hud.KindColor(KindOf(t));
            switch (t)
            {
                case OreType.Iron: return new Color(0.55f, 0.57f, 0.6f);
                case OreType.Copper: return new Color(0.85f, 0.45f, 0.2f);
                case OreType.Aurite: return new Color(0.25f, 0.85f, 0.9f);
                case OreType.IronBar: return new Color(0.82f, 0.84f, 0.88f);
                case OreType.CopperBar: return new Color(1f, 0.6f, 0.3f);
                case OreType.AuriteCut: return new Color(0.5f, 1f, 1f);
                case OreType.Gear: return new Color(0.95f, 0.8f, 0.35f);
                case OreType.Circuit: return new Color(0.3f, 0.95f, 0.4f);
                case OreType.Lens: return new Color(0.85f, 0.55f, 1f);
                case OreType.Coal: return new Color(0.13f, 0.13f, 0.14f);
                case OreType.Clip: return new Color(0.78f, 0.62f, 0.28f);
                case OreType.Plug: return new Color(0.85f, 0.3f, 0.25f);
                case OreType.Cam: return new Color(0.35f, 0.75f, 0.35f);
                case OreType.Stone: return new Color(0.62f, 0.58f, 0.5f);
                case OreType.Brick: return new Color(0.66f, 0.3f, 0.22f);
                case OreType.Scrap: return new Color(0.42f, 0.26f, 0.16f); // R12
                case OreType.Pick: return new Color(0.6f, 0.6f, 0.62f);
                case OreType.HeaterII: return new Color(1f, 0.5f, 0.15f);
                case OreType.Sledge: return new Color(0.45f, 0.33f, 0.2f);
                case OreType.FieldBurner: return new Color(0.9f, 0.35f, 0.1f);
                case OreType.FieldMast: return new Color(0.85f, 0.8f, 0.55f);
                case OreType.KeyPart: return new Color(0.06f, 0.06f, 0.07f); // R8: dark, nameless
            }
            return UnityEngine.Color.white;
        }

        public static OreType Roll(float richness)
        {
            float r = Random.value;
            float aur = 0.05f * richness, cop = 0.25f * richness;
            if (r < aur) return OreType.Aurite;
            if (r < aur + cop) return OreType.Copper;
            return OreType.Iron;
        }
    }
}
