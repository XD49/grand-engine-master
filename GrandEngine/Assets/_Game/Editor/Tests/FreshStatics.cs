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
        static float integrity; // 12-05: a run or test that cracked the engine left it low (at 0 the factory stops)

        public static void Begin()
        {
            Builder.ClearAim(); // PF-3 review
            IsoCamera.BuildZoom = -1f; // PF-1 review: no build zoom left over from play mode or another test
            belt = Tech.BeltMult; inserter = Tech.InserterMult; arm = Tech.ArmMult; drill = Tech.DrillMult;
            Tech.BeltMult = Tech.InserterMult = Tech.ArmMult = Tech.DrillMult = 1f;
            integrity = GameState.Integrity; GameState.Integrity = Tune.IntegrityMax;
            Sim.RunsProgress = false; // 12e: research/crafting left by a play session must not finish mid-test
            Hud.ClearMakeCache(); // PF-7 item 4
            Ring1.OnForTest = 0; // Ring 1 R1: the old M1 tests see the old start (four patches); Ring1Tests switch it on
            Ring1Take.AutoForTest = 1; // TUNE-1: the old tests walk near things to move items (ring1_auto_take 1); Tune1Tests put 0
            ViewCull.Off(); // C1-3 part 3: a play session leaves the last frame's view (focus, fog): the tests see everything
        }

        public static void End()
        {
            Tech.BeltMult = belt; Tech.InserterMult = inserter; Tech.ArmMult = arm; Tech.DrillMult = drill;
            GameState.Integrity = integrity;
            Sim.RunsProgress = true;
            Ring1.OnForTest = -1;
            Ring1Take.AutoForTest = -1; Ring1Take.Reset();
        }
    }
}
