using UnityEngine;

namespace GE.Survival.Core
{
    // Is the mouse "taken" (cursor locked)? The game's own check. The batch play driver (PlayDriveTools) has no window, so
    // Unity cannot lock a cursor there; it sets Driven and the click that would lock it counts as locking it. Never set in play.
    public static class CursorGate
    {
        public static bool Driven;
        public static bool Locked => Driven || Cursor.lockState == CursorLockMode.Locked;
        // PLAY-FIX-1 (the director, 31 Dec): the screen has the mouse while a window or menu is open (the one window, the old pack, the bench list,
        // the build menu: WorldHud says which); then no click takes the cursor back for the camera. Coming back to the game (Alt+Tab) with none open still does
        public static System.Func<bool> ScreenHasMouse;
        /// <summary>how many clicks took the mouse for the camera (the checks count them)</summary>
        public static int Captures;
        public static bool ScreenHeld { get { try { return ScreenHasMouse != null && ScreenHasMouse(); } catch (System.Exception) { return false; } } }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetScreen() { ScreenHasMouse = null; }
    }
}
