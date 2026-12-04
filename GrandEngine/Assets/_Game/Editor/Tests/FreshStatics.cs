namespace GrandEngine.Tests
{
    // Office brief 9: play mode here skips the domain reload (Enter Play Mode Options), so a bot run leaves the game's
    // statics as the run ended: the shift's omen (Sluggish Belts = belts at 60%) and the research speeds (Tech.Reset puts
    // belts, inserters and drills at crude half speed). The factory tests assume a fresh editor, where all of these are 1.
    // Seen: bot 20 run 2026-12-04_06-08 drew Sluggish Belts, and BeltTests' inserter test then lost an item (20 vs 19).
    // Set them for each test, and put back what was there after.
    static class FreshStatics
    {
        static float belt, inserter, arm, drill, omenBelt, omenCopper, omenAurite;

        public static void Begin()
        {
            belt = Tech.BeltMult; inserter = Tech.InserterMult; arm = Tech.ArmMult; drill = Tech.DrillMult;
            omenBelt = Omens.BeltMult; omenCopper = Omens.CopperMult; omenAurite = Omens.AuriteMult;
            Tech.BeltMult = Tech.InserterMult = Tech.ArmMult = Tech.DrillMult = 1f;
            Omens.BeltMult = Omens.CopperMult = Omens.AuriteMult = 1f;
            Sim.RunsProgress = false; // 12e: research/crafting left by a play session must not finish mid-test
        }

        public static void End()
        {
            Tech.BeltMult = belt; Tech.InserterMult = inserter; Tech.ArmMult = arm; Tech.DrillMult = drill;
            Omens.BeltMult = omenBelt; Omens.CopperMult = omenCopper; Omens.AuriteMult = omenAurite;
            Sim.RunsProgress = true;
        }
    }
}
