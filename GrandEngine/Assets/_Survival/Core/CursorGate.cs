using UnityEngine;

namespace GE.Survival.Core
{
    // Is the mouse "taken" (cursor locked)? The game's own check. The batch play driver (PlayDriveTools) has no window, so
    // Unity cannot lock a cursor there; it sets Driven and the click that would lock it counts as locking it. Never set in play.
    public static class CursorGate
    {
        public static bool Driven;
        public static bool Locked => Driven || Cursor.lockState == CursorLockMode.Locked;
    }
}
