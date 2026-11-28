using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace GrandEngine
{
    // Graybox input. Keys are placeholders until the control scheme is locked.
    public enum K { Interact, Ignite, Overdrive, Ship, Vent, Shop, Build, Confirm, RotLeft, RotRight, N1, N2, N3, N4, N5, N6 }

    public static class In
    {
        public static Vector2 Move()
        {
#if ENABLE_INPUT_SYSTEM
            var k = Keyboard.current;
            if (k == null) return Vector2.zero;
            float x = (k.dKey.isPressed || k.rightArrowKey.isPressed ? 1 : 0) - (k.aKey.isPressed || k.leftArrowKey.isPressed ? 1 : 0);
            float y = (k.wKey.isPressed || k.upArrowKey.isPressed ? 1 : 0) - (k.sKey.isPressed || k.downArrowKey.isPressed ? 1 : 0);
            return Vector2.ClampMagnitude(new Vector2(x, y), 1f);
#else
            return Vector2.ClampMagnitude(new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")), 1f);
#endif
        }

        public static bool Held(K key)
        {
#if ENABLE_INPUT_SYSTEM
            var c = Ctl(key); return c != null && c.isPressed;
#else
            return Input.GetKey(Code(key));
#endif
        }

        public static bool Down(K key)
        {
#if ENABLE_INPUT_SYSTEM
            var c = Ctl(key); return c != null && c.wasPressedThisFrame;
#else
            return Input.GetKeyDown(Code(key));
#endif
        }

#if ENABLE_INPUT_SYSTEM
        static UnityEngine.InputSystem.Controls.KeyControl Ctl(K key)
        {
            var k = Keyboard.current;
            if (k == null) return null;
            switch (key)
            {
                case K.Interact: return k.eKey;
                case K.Ignite: return k.fKey;
                case K.Overdrive: return k.spaceKey;
                case K.Ship: return k.rKey;
                case K.Vent: return k.vKey;
                case K.Shop: return k.tabKey;
                case K.Build: return k.bKey;
                case K.Confirm: return k.enterKey;
                case K.RotLeft: return k.zKey;
                case K.RotRight: return k.xKey;
                case K.N1: return k.digit1Key;
                case K.N2: return k.digit2Key;
                case K.N3: return k.digit3Key;
                case K.N4: return k.digit4Key;
                case K.N5: return k.digit5Key;
                case K.N6: return k.digit6Key;
            }
            return null;
        }
#else
        static KeyCode Code(K key)
        {
            switch (key)
            {
                case K.Interact: return KeyCode.E;
                case K.Ignite: return KeyCode.F;
                case K.Overdrive: return KeyCode.Space;
                case K.Ship: return KeyCode.R;
                case K.Vent: return KeyCode.V;
                case K.Shop: return KeyCode.Tab;
                case K.Build: return KeyCode.B;
                case K.Confirm: return KeyCode.Return;
                case K.RotLeft: return KeyCode.Z;
                case K.RotRight: return KeyCode.X;
                case K.N1: return KeyCode.Alpha1;
                case K.N2: return KeyCode.Alpha2;
                case K.N3: return KeyCode.Alpha3;
                case K.N4: return KeyCode.Alpha4;
                case K.N5: return KeyCode.Alpha5;
                case K.N6: return KeyCode.Alpha6;
            }
            return KeyCode.None;
        }
#endif
    }
}
