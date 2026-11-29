using UnityEngine;
using UnityEngine.InputSystem;

namespace GrandEngine
{
    // Graybox input (Input System). Keys are placeholders until the control scheme is locked.
    public enum K { Interact, Ignite, Overdrive, Ship, Vent, Shop, Build, Confirm, RotLeft, RotRight, Rotate, Catalyst, Arm, Cam, Tech, Mark, Esc, N1, N2, N3, N4, N5, N6, N7, N8, N9, N0 }

    public static class In
    {
        // Script hooks so tests can drive input without a keyboard.
        public static Vector2? FakeMove;

        public static Vector2 Move()
        {
            if (FakeMove.HasValue) return FakeMove.Value;
            var k = Keyboard.current;
            if (k == null) return Vector2.zero;
            float x = (k.dKey.isPressed || k.rightArrowKey.isPressed ? 1 : 0) - (k.aKey.isPressed || k.leftArrowKey.isPressed ? 1 : 0);
            float y = (k.wKey.isPressed || k.upArrowKey.isPressed ? 1 : 0) - (k.sKey.isPressed || k.downArrowKey.isPressed ? 1 : 0);
            return Vector2.ClampMagnitude(new Vector2(x, y), 1f);
        }

        public static bool Held(K key) { var c = Ctl(key); return c != null && c.isPressed; }
        public static bool Down(K key) { var c = Ctl(key); return c != null && c.wasPressedThisFrame; }

        public static Vector2 Mouse => UnityEngine.InputSystem.Mouse.current != null ? UnityEngine.InputSystem.Mouse.current.position.ReadValue() : Vector2.zero;
        public static bool LeftDown => UnityEngine.InputSystem.Mouse.current != null && UnityEngine.InputSystem.Mouse.current.leftButton.wasPressedThisFrame;
        public static bool LeftHeld => UnityEngine.InputSystem.Mouse.current != null && UnityEngine.InputSystem.Mouse.current.leftButton.isPressed;
        public static bool RightHeld => UnityEngine.InputSystem.Mouse.current != null && UnityEngine.InputSystem.Mouse.current.rightButton.isPressed;

        // Mouse ray onto the ground plane.
        public static bool MouseGround(out Vector3 p)
        {
            p = Vector3.zero;
            var cam = Camera.main;
            if (cam == null) return false;
            var ray = cam.ScreenPointToRay(Mouse);
            if (Mathf.Abs(ray.direction.y) < 1e-4f) return false;
            float t = -ray.origin.y / ray.direction.y;
            if (t < 0) return false;
            p = ray.origin + ray.direction * t;
            return true;
        }

        static UnityEngine.InputSystem.Controls.KeyControl Ctl(K key)
        {
            var k = Keyboard.current;
            if (k == null) return null;
            switch (key)
            {
                case K.Interact: return k.eKey;
                case K.Ignite: return k.fKey;
                case K.Overdrive: return k.spaceKey;
                case K.Ship: return null;
                case K.Vent: return k.vKey;
                case K.Shop: return k.tabKey;
                case K.Build: return k.bKey;
                case K.Confirm: return k.enterKey;
                case K.RotLeft: return k.zKey;
                case K.RotRight: return k.xKey;
                case K.Rotate: return k.rKey;
                case K.Catalyst: return k.cKey;
                case K.Arm: return k.qKey;
                case K.N1: return k.digit1Key;
                case K.N2: return k.digit2Key;
                case K.N3: return k.digit3Key;
                case K.N4: return k.digit4Key;
                case K.N5: return k.digit5Key;
                case K.N6: return k.digit6Key;
                case K.N7: return k.digit7Key;
                case K.N8: return k.digit8Key;
                case K.N9: return k.digit9Key;
                case K.N0: return k.digit0Key;
                case K.Cam: return k.yKey;
                case K.Tech: return k.tKey;
                case K.Mark: return k.f9Key;
                case K.Esc: return k.escapeKey;
            }
            return null;
        }
    }
}
