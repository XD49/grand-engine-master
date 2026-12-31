using GE.Survival.Core;
using GE.Survival.Loop.Grid;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Loop
{
    // WHEEL-BAR-1 (the director 1 Jan: "turn off stick and log rotation and use the mouse scroll to scroll the inventory shortcut slot instead").
    // Switch play.wheel_bar (HoldRig.WheelBar), off: the wheel as before. On, one notch steps the bar one place, round at the ends, with empty
    // hands and with wood in the arms (the wood stays in the arms); in fight mode it steps the four weapons; nothing with a window or a menu open.
    // The hammer (GridHammer) and the shovel (Dig2Rig) keep the wheel while they are in the hand with free hands; with wood in the arms the
    // bar has it. Each notch has exactly one reader: Owner says which. Read per player: the counted notches live on that player's bag.
    public static class LoopWheel
    {
        public enum Who { Off, Nobody, Bar, Weapons, Hammer, Shovel }
        // the gate's notches (the real wheel events come through the gate's mouse as well)
        public static int Steps, WeaponSteps; public static Who LastOwner = Who.Off;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Fresh() { Steps = WeaponSteps = 0; LastOwner = Who.Off; }

        /// <summary>whole notches this frame, read as HoldRig.WheelTurn reads them: a notch is 120 on some set-ups and 1 on others</summary>
        public static int Notches(ref float acc)
        {
            var ms = Mouse.current; float w = ms != null ? ms.scroll.ReadValue().y : 0f;
            if (Mathf.Abs(w) > 1e-3f) acc += Mathf.Abs(w) >= 10f ? w / 120f : w;
            int n = 0; while (Mathf.Abs(acc) >= 0.999f) { int s = acc > 0f ? 1 : -1; acc -= s; n += s; }
            return n;
        }

        /// <summary>who reads the wheel now (the one rule; the hammer's and the shovel's own reads stay where they are)</summary>
        public static Who Owner(LoopInventory bag, bool handsFull, GridBuild grid)
        {
            if (!GE.Survival.Hold.HoldRig.WheelBar) return Who.Off;
            if (Time.timeScale <= 0f || !CursorGate.Locked || bag.PackShown || bag.ListText != "" || bag.BarMoving || LoopModes.Changing) return Who.Nobody;
            if (LoopModes.WeaponOut) return Who.Weapons;
            if (!handsFull && grid && GridBuild.FrameOn && grid.HammerInHand) return Who.Hammer;
            if (!handsFull && ShovelTool.InHand) return Who.Shovel;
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
