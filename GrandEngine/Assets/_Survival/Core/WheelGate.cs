using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Core
{
    // WHEEL-BAR-1 (the director 1 Jan, final word: "Remove all tools function that use scroll. Only keep scroll in the shortcut tool bar").
    // The one place the mouse wheel is read. Switch play.wheel_bar, off: every reader as before (each asks Tool(), which then gives the raw
    // wheel). On: the wheel has ONE reader, the bar (Loop/LoopWheel, through Bar()); Tool() gives 0 to every tool, and a tool that has a size
    // reads the two size keys instead (SizeStep: Z less, X more), one rule for all. A new tool reads the wheel through Tool() or not at all.
    // A list that scrolls inside an open window (Unity's GUI scroll views) is no tool and keeps its scrolling.
    public static class WheelGate
    {
        public static bool BarOnly; // play.wheel_bar
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Fresh() => BarOnly = false;
        public const Key Less = Key.Z, More = Key.X;
        public const string SizeKeys = "Z / X";

        static float Raw() { var ms = Mouse.current; return ms != null ? ms.scroll.ReadValue().y : 0f; }
        /// <summary>a tool's wheel: the raw value with the switch off, 0 with it on</summary>
        public static float Tool() => BarOnly ? 0f : Raw();
        /// <summary>the bar's whole notches this frame (switch on only); a notch is 120 on some set-ups and 1 on others</summary>
        public static int Bar(ref float acc)
        {
            if (!BarOnly) { acc = 0f; return 0; }
            float w = Raw(); if (Mathf.Abs(w) > 1e-3f) acc += Mathf.Abs(w) >= 10f ? w / 120f : w;
            int n = 0; while (Mathf.Abs(acc) >= 0.999f) { int s = acc > 0f ? 1 : -1; acc -= s; n += s; }
            return n;
        }
        /// <summary>a size step for a tool that has one: the wheel (switch off) or Z / X (switch on); -1, 0 or +1</summary>
        public static int SizeStep(bool keysCount)
        {
            if (!BarOnly) { float w = Raw(); return Mathf.Abs(w) > 0.01f ? (w > 0f ? 1 : -1) : 0; }
            var kb = Keyboard.current; if (kb == null || !keysCount) return 0;
            return (kb[More].wasPressedThisFrame ? 1 : 0) - (kb[Less].wasPressedThisFrame ? 1 : 0);
        }
        public static string SizeWord => BarOnly ? SizeKeys : "wheel";
    }
}
