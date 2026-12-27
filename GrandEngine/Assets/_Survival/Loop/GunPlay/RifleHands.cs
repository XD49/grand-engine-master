using UnityEngine;
using UnityEngine.InputSystem;
using Inv = GE.Survival.Inventory.Inventory;

namespace GE.Survival.Loop.GunPlay
{
    // RIFLE-RULE-1 (office, 12-27): the world's rifle and his hands, one place for every scene (moved here from CrashWatchPatrol.GunTick;
    // the playground had a copy). Empty hands = the rifle out; a bar key pressed, a bar place picked or busy hands = the rifle away. What
    // "busy" means is the caller's: the crash world asks for a carried or held piece of wood, the playground for its own busy hands. `busy`
    // is asked only when the keys and the place have not already decided, as before.
    public static class RifleHands
    {
        public static void Tick(LoopGun gun, Inv inv, System.Func<bool> busy)
        {
            if (gun.enabled)
            {
                bool digit = false; var kb = Keyboard.current;
                if (kb != null) for (int i = 0; i < Mathf.Min(10, inv.BarSlots); i++) if (kb[DigitKey(i)].wasPressedThisFrame) digit = true;
                if (digit || inv.Selected >= 0 || busy()) Away(gun); // the Loop's inventory reads the same key press after this and picks the place
            }
            else if (inv.Selected < 0 && !busy()) { gun.enabled = true; gun.SetFrame(GunFrame.Rifle, true); }
        }

        public static void Away(LoopGun gun) { var held = gun.Held; gun.enabled = false; if (held) held.gameObject.SetActive(false); }

        public static Key DigitKey(int i) => i == 9 ? Key.Digit0 : Key.Digit1 + i;
    }
}
