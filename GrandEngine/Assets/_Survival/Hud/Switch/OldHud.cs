using UnityEngine;

namespace GE.Survival.Core
{
    // HUD-1 step 2 (ONE-1): the one switch for every drawing that the one HUD (Hud/GameHud) takes over. True: the old player bars, hints and packs are not drawn.
    // Whoever puts the one HUD into a scene sets it; a scene without it keeps the old ones. Hurt and flash effects and the test panels do not ask.
    public static class OldHud
    {
        public static bool Off;
        /// <summary>The key help was asked for (H), and test text may be seen at all: the old lines come back for as long</summary>
        public static bool Help;
        /// <summary>Test text and test keys are wanted over the one HUD: F12 in Play, the menu GE/HUD (on from the start) or a gate. Off at the start of a play</summary>
        public static bool ShowTests;
        /// <summary>The test panels' own buttons and lines are drawn: never over the one HUD, unless asked for</summary>
        public static bool Tests => !Off || Help || ShowTests;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Clear() => Off = Help = ShowTests = false;
    }
}
