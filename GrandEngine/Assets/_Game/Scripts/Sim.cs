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
        public static long Dropped { get; private set; }

        static float acc;

        public static void Reset() { TickNo = 0; acc = 0f; StepsLastFrame = 0; Dropped = 0; Cmds.Reset(); }

        public static void Advance(float frameDt)
        {
            Hz = Mathf.Clamp(Knobs.Get("sim_hz", DefaultHz), 5f, 120f);
            acc += frameDt;
            float dt = Dt;
            int n = 0;
            while (acc >= dt && n < MaxStepsPerFrame) { Step(); acc -= dt; n++; }
            if (acc >= dt) { Dropped += (long)(acc / dt); acc %= dt; }
            StepsLastFrame = n;
        }

        // One fixed step: the players' commands first (Cmds), then the whole factory (in Grid order, scaled by the heat field).
        public static void Step()
        {
            Cmds.ApplyAll();
            Deposit.TickAll();
            float dt = Dt;
            var list = Grid.all;
            for (int i = 0; i < list.Count; i++) if (!list[i].wrecked) list[i].Tick(dt * Power.At(list[i]));
            TickNo++;
        }
    }
}
