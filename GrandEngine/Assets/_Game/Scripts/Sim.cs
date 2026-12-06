using UnityEngine;

namespace GrandEngine
{
    // Rebuild step 1 (sim/view split), day 1: the fixed-rate factory tick.
    // The frame hands its time in (Advance); the factory moves in fixed steps of 1/Hz seconds, however fast the frames come.
    // Later days: buildings become plain data, player actions arrive as commands applied at the start of each step,
    // and views draw between two steps using Alpha.
    public static class Sim
    {
        public const float DefaultHz = 20f;
        public const int MaxStepsPerFrame = 12; // a long hitch drops sim time instead of freezing the game catching up

        public static float Hz { get; private set; } = DefaultHz;
        public static float Dt => 1f / Hz;
        public static long TickNo { get; private set; }
        public static float Time => TickNo * Dt;   // sim seconds since the world started
        public static float Alpha => acc * Hz;     // 0..1: how far the frame is between the last step and the next (for views)
        public static int StepsLastFrame { get; private set; }
        public static int TickedLastStep { get; private set; } // day 8: buildings that ran their tick (the rest slept)
        public static long Ticked { get; private set; }
        public static long Slept { get; private set; }
        public static long Dropped { get; private set; }

        static float acc;

        public static bool RunsProgress = true;            // the edit-mode tests turn it off: a play session can leave research running
        public static System.Action<Tech.Node> Researched; // the view's cue (sound, banner); set, not added: play mode skips the domain reload
        public static void Reset() { TickNo = 0; acc = 0f; StepsLastFrame = 0; Dropped = 0; Ticked = Slept = 0; TickedLastStep = 0; Cmds.Reset(); Players.Reset(); }

        public static void Advance(float frameDt)
        {
            if (frameDt <= 0f) { Cmds.ApplyPaused(); StepsLastFrame = 0; return; } // recode part 2: paused (a modal): no steps, but a restart still lands
            Hz = Mathf.Clamp(Knobs.Get("sim_hz", DefaultHz), 5f, 120f);
            acc += frameDt;
            float dt = Dt;
            int n = 0;
            while (acc >= dt && n < MaxStepsPerFrame) { Step(); acc -= dt; n++; }
            if (acc >= dt) { Dropped += (long)(acc / dt); acc %= dt; }
            StepsLastFrame = n;
        }

        // One fixed step: the players' commands first (Cmds), then the whole factory (in Grid order, scaled by the heat field).
        static readonly KnobF kSleep = new KnobF("sim_sleep", 1f);
        public static void Step()
        {
            Cmds.ApplyAll();
            Players.Tick(Dt); // recode part 2: each player's hp regen, down timer and respawn (host-owned)
            if (RunsProgress) // recode sign-off: hand crafting and research advance in the sim step (they ran in Hud.Update at frame rate)
            {
                Craft.Tick(Dt);
                var done = Tech.Tick(Dt);
                if (done != null) Researched?.Invoke(done);
            }
            var eng = EngineCore.I; if (eng != null && EngineCore.SmelterOn) eng.SimTick(Dt); // +3: the engine's sim half (burn, spool, heat, smelting queue)
            Power.SimTick(Dt); // systems-cold-shrink: the warm ring's edge moves in the sim
            Tutorial.SimTick(); // recode part 2: the tutorial's sim checks (unlocks) run in the step, not the HUD
            Raider.StepAll(Dt); // week plan 10 (Coder 2): the raiders' brains step here, plain data (Raider.cs)
            Deposit.TickAll();
            Building.SleepOn = kSleep.V > 0.5f; // C1-3: cached
            TickBuildings(Dt, true);
            TickNo++;
        }

        // every awake building, in Grid order (day 8: sleepers are skipped; the tests call this without the heat field)
        public static void TickBuildings(float dt, bool heat)
        {
            Belts.Ensure(); // the belt lines are rebuilt here, before anything ticks, so a new line end is never left asleep
            var list = Grid.all; int n = 0;
            bool sleep = Building.SleepOn;
            bool ask = heat && Heat.On;
            if (ask) Heat.Step(dt); // C1-4: each network's share, from what its users asked last step
            for (int i = 0; i < list.Count; i++)
            {
                var b = list[i];
                if (b.wrecked) continue;
                if (sleep && b.asleep) { Slept++; continue; }
                if (ask && b.heatNeed > 0f) Heat.Ask(b); // C1-4: an awake user asks for its need (stamped, so a rebuilt network keeps its ask)
                b.Tick(heat ? dt * b.PowerNow : dt); n++; // day 9: Power.At once per building per tick
            }
            TickedLastStep = n; Ticked += n;
            Belts.Flush(); // C1-3 review: lines that changed again this step wake their watchers once more
        }
    }
}
