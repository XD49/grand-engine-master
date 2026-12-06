namespace GrandEngine.Tests
{
    // Office brief 9: play mode here skips the domain reload (Enter Play Mode Options), so a bot run leaves the game's
    // statics as the run ended: the research speeds (Tech.Reset puts
    // belts, inserters and drills at crude half speed). The factory tests assume a fresh editor, where all of these are 1.
    // Seen: bot 20 run 2026-12-04_06-08 drew Sluggish Belts, and BeltTests' inserter test then lost an item (20 vs 19).
    // Set them for each test, and put back what was there after.
    static class FreshStatics
    {
        static float belt, inserter, arm, drill; // (omen statics went with the omen cut, 12-04)
        static int smelterOn, patchesOn; // M1 v2 C1-2: and the old vein spots (ore_patches_on 0) // M1 v2 C1-1: old tests run the old Engine-smelter loop (engine_smelter_on 1)
        static float integrity; // 12-05: a run or test that cracked the engine left it low (at 0 the factory stops)

        public static void Begin()
        {
            belt = Tech.BeltMult; inserter = Tech.InserterMult; arm = Tech.ArmMult; drill = Tech.DrillMult;
            Tech.BeltMult = Tech.InserterMult = Tech.ArmMult = Tech.DrillMult = 1f;
            integrity = GameState.Integrity; GameState.Integrity = Tune.IntegrityMax;
            smelterOn = EngineCore.SmelterOnForTest; EngineCore.SmelterOnForTest = 1;
            patchesOn = OrePatches.OnForTest; OrePatches.OnForTest = 0;
            Sim.RunsProgress = false; // 12e: research/crafting left by a play session must not finish mid-test
            ViewCull.Off(); // C1-3 part 3: a play session leaves the last frame's view (focus, fog): the tests see everything
        }

        public static void End()
        {
            Tech.BeltMult = belt; Tech.InserterMult = inserter; Tech.ArmMult = arm; Tech.DrillMult = drill;
            GameState.Integrity = integrity;
            EngineCore.SmelterOnForTest = smelterOn; OrePatches.OnForTest = patchesOn;
            Sim.RunsProgress = true;
        }
    }
}
