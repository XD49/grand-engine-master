using UnityEngine;

namespace GrandEngine
{
    // All graybox tuning in one place. Engine numbers follow sim v1 (reports/Balance sim v1.md).
    public static class Tune
    {
        // Engine burn (sim v1 locked)
        public const float Mult = 2f;
        public const float IncLo = 4f, IncHi = 30f, IncGrowth = 1.12f;
        public const float CeilingMean = 100f, CeilingSd = 10f, CeilingPerTolerance = 12f;
        public const float HeatIdle = 5f, HeatPerOreBurning = 1f;
        public const int VentsPerRun = 2;
        public const float VentFuelCut = 0.4f, VentHeat = 18f;
        public const float RepairShare = 0.5f;        // meltdown: base value paid, then repair of 0.5 x fuel
        public const float RedlineOdds = 0.45f, RedlineMult = 1.3f;
        public const float SpoolTime = 0.9f;

        // Capacity: too little fill gives a weak base, overflow spills and jolts heat
        public const float FillBonusMin = 0.4f, FillBonusMax = 1.2f;
        public const float SpillHeatIdle = 3f, SpillHeatBurning = 6f;

        // Hand work (slow on purpose: automation should feel like a jump)
        public const float MoveSpeed = 4.5f;
        public const float MineTime = 1.4f;
        public const float HandFeedInterval = 0.18f;
        public const float PickupInterval = 0.12f;

        // Automation
        public const float DrillInterval = 2.2f;
        public const int DrillBuffer = 16;
        public const float BeltSpeed = 2.2f;
        public const float BeltSpacing = 1.4f; // seconds between belt items leaving a drill buffer
    }

    public enum Upg { Capacity, Carry, Pick, Tolerance, Drill, Belt }

    public static class GameState
    {
        public static long Credits;
        public static long LifetimeCredits;
        public static int Runs, Meltdowns, Redlines;
        public static readonly int[] Level = new int[6];
        public static int DrillKits, BeltKits;      // bought but not placed
        public static float SessionStart;

        public static int Capacity => 12 + 6 * Level[(int)Upg.Capacity];
        public static int Carry => 6 + 4 * Level[(int)Upg.Carry];
        public static float MineTime => Tune.MineTime * Mathf.Pow(0.8f, Level[(int)Upg.Pick]);
        public static float CeilingMean => Tune.CeilingMean + Tune.CeilingPerTolerance * Level[(int)Upg.Tolerance];
        public static int Tolerance => Level[(int)Upg.Tolerance];

        public static readonly string[] Names = { "Engine capacity +6", "Carry stack +4", "Faster pick", "Engine tolerance (push further)", "Drill kit", "Belt kit (drill to engine)" };

        public static long Cost(Upg u)
        {
            int l = Level[(int)u];
            switch (u)
            {
                case Upg.Capacity: return (long)(80 * Mathf.Pow(1.6f, l));
                case Upg.Carry: return (long)(60 * Mathf.Pow(1.5f, l));
                case Upg.Pick: return l >= 4 ? -1 : (long)(60 * Mathf.Pow(1.6f, l));
                case Upg.Tolerance: return (long)(250 * Mathf.Pow(1.9f, l));
                case Upg.Drill: return (long)(900 * Mathf.Pow(1.6f, l));
                case Upg.Belt: return Level[(int)Upg.Drill] == 0 ? -1 : (long)(1500 * Mathf.Pow(1.5f, l));
            }
            return -1;
        }

        public static bool Buy(Upg u)
        {
            long c = Cost(u);
            if (c < 0 || Credits < c) return false;
            Credits -= c;
            Level[(int)u]++;
            if (u == Upg.Drill) DrillKits++;
            if (u == Upg.Belt) BeltKits++;
            return true;
        }

        public static void Earn(long amount)
        {
            Credits += amount;
            if (amount > 0) LifetimeCredits += amount;
        }
    }

    // Luck-rolled ore. Values are graybox; symbols and payline rules come later.
    public enum OreType { Iron, Copper, Aurite }

    public static class Ore
    {
        public static int Value(OreType t) => t == OreType.Iron ? 1 : t == OreType.Copper ? 2 : 6;
        public static Color Color(OreType t) => t == OreType.Iron ? new Color(0.55f, 0.57f, 0.6f) : t == OreType.Copper ? new Color(0.85f, 0.45f, 0.2f) : new Color(0.25f, 0.85f, 0.9f);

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
