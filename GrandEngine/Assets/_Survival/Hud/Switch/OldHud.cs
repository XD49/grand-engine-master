using UnityEngine;

namespace GE.Survival.Core
{
    // HUD-1 step 2 (ONE-1): the one switch for every drawing that the one HUD (Hud/GameHud) takes over. True: the old player bars, hints and packs are not drawn.
    // Whoever puts the one HUD into a scene sets it; a scene without it keeps the old ones. Hurt and flash effects and the test panels do not ask.
    public static class OldHud
    {
        public static bool Off;
        /// <summary>The key help was asked for (H): the old line at the bottom left comes back for as long</summary>
        public static bool Help;
        /// <summary>A gate wants the test panels' buttons and lines, whatever is on the screen</summary>
        public static bool ShowTests;
        /// <summary>The test panels' own buttons and lines are drawn: never over the one HUD, unless help or a gate asks</summary>
        public static bool Tests => !Off || Help || ShowTests;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Clear() => Off = Help = ShowTests = false;
    }
}
