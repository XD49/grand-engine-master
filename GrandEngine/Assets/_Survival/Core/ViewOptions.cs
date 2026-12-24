namespace GE.Survival.Core
{
    // SCALE-1 (director 12-14, Survival_Terrain1b): live view options the scene's keys set and the snow rig reads, so the land can
    // be judged through the weather. FogEndM 0 = the weather's own fog; FlakeMul 1 = the weather's own falling snow, 0 = none.
    public static class ViewOptions
    {
        public static float FogEndM = 0f, FogStartM = -1f; // FogStartM -1 = 15 % of the end
        public static float FlakeMul = 1f;
        // BIOME-1: the camera sees at least this far (0 = to the fog's end): the valley's far land draws past the fog, capped by its _FogMax
        public static float FarClipMinM = 0f;
        // KEYS-2 (Lead 12-18, the key 9 lesson): in play the debug keys need Alt held (OneRig sets it from DebugKeysNeedAlt)
        public static bool DebugKeysNeedAlt;
        public static bool DebugOk(UnityEngine.InputSystem.Keyboard kb) => kb != null && (!DebugKeysNeedAlt || (kb.leftAltKey.isPressed || kb.rightAltKey.isPressed) && (OldHud.Tests || kb.rKey.wasPressedThisFrame || kb.f5Key.wasPressedThisFrame || kb.f9Key.wasPressedThisFrame)); // Lead 12-25: over the one HUD the Alt test keys need F12 too; start over (R), save (F5) and load (F9) stay on Alt alone
        public static bool HelpShown = true; // KEYS-1: H (the snow rig's key) shows or hides every help line in the scene
        public static void Reset() { FogEndM = 0f; FogStartM = -1f; FlakeMul = 1f; HelpShown = true; FarClipMinM = 0f; }
    }
}
