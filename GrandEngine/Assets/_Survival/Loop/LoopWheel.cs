using GE.Survival.Core;
using GE.Survival.Loop.Grid;
using UnityEngine;

namespace GE.Survival.Loop
{
    // WHEEL-BAR-1 (the director 1 Jan: "Remove all tools function that use scroll. Only keep scroll in the shortcut tool bar"). Switch
    // play.wheel_bar (Core WheelGate.BarOnly), off: the wheel as before. On, the wheel has ONE reader, the bar: one notch steps it one place,
    // round at the ends, whatever is in the hand (the hammer and the shovel too) and with wood in the arms (the wood stays there); in fight
    // mode it steps the four weapons; nothing with a window, a list or a menu open. The notches come from WheelGate.Bar, the one place the
    // wheel is read; the tools get 0 there. Read per player: the counted notches live on that player's bag.
    public static class LoopWheel
    {
        public enum Who { Off, Nobody, Bar, Weapons }
        public static int Steps, WeaponSteps; public static Who LastOwner = Who.Off;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Fresh() { Steps = WeaponSteps = 0; LastOwner = Who.Off; }

        /// <summary>who the notch goes to now</summary>
        public static Who Owner(LoopInventory bag, GridBuild grid)
        {
            if (!WheelGate.BarOnly) return Who.Off;
            if (Time.timeScale <= 0f || !CursorGate.Locked || bag.PackShown || bag.ListText != "" || bag.BarMoving || LoopModes.Changing || grid && grid.MenuOpen) return Who.Nobody;
            if (LoopModes.WeaponOut) return Who.Weapons;
            if (LoopInventory.DigitsTaken) return Who.Nobody; // the gun play's frames own the number keys there
            return Who.Bar;
        }

        /// <summary>the bar place a notch leads to: down = the next place, up = the one before, round at the ends; empty hands start at the end</summary>
        public static int Next(int selected, int barSlots, int dir)
        {
            if (barSlots <= 0) return -1;
            if (selected < 0 || selected >= barSlots) return dir > 0 ? 0 : barSlots - 1;
            return ((selected + dir) % barSlots + barSlots) % barSlots;
        }
    }
}
