using UnityEngine;

namespace GE.Survival.Snow
{
    // GATE-DET (Lead 12-13): an editor gate sets Dt before it enters Play. The game then runs on that fixed clock from the very
    // first play frame (not only once the gate's own loop starts), and the snow's frame-sliced work (the fine drift step, the coarse
    // valley drift) runs to the end of its piece of work instead of stopping at a real-time budget. So a gate gives the same numbers
    // on every machine and every run. The project enters Play without a domain reload, so the static survives into Play.
    public static class GateRun
    {
        public static float Dt;
        public static bool Deterministic => Dt > 0f;
        public static void Begin(float dt = 1f / 30f) { Dt = dt; Time.captureDeltaTime = dt; }
        public static void End() { Dt = 0f; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Apply() { if (Dt > 0f) Time.captureDeltaTime = Dt; }
    }
}
