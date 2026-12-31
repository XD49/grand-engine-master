using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Core
{
    // Keyboard and mouse into the walker and the camera: WASD move, Shift sprint, mouse look (click to lock the cursor, Esc to free it).
    // Disable this component to drive the walker by hand (the play checks do).
    public sealed class WalkerInput : MonoBehaviour
    {
        public Walker Walker;
        public FollowCamera Cam;

        void Update()
        {
            var kb = Keyboard.current; var mouse = Mouse.current;
            Vector2 m = Vector2.zero; bool sprint = false;
            if (kb != null)
            {
                if (kb.wKey.isPressed) m.y += 1f; if (kb.sKey.isPressed) m.y -= 1f;
                if (kb.dKey.isPressed) m.x += 1f; if (kb.aKey.isPressed) m.x -= 1f;
                sprint = kb.leftShiftKey.isPressed || kb.rightShiftKey.isPressed;
                if (kb.escapeKey.wasPressedThisFrame) { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; }
            }
            if (mouse != null)
            {
                if (mouse.leftButton.wasPressedThisFrame && !CursorGate.Locked && !CursorGate.ScreenHeld) { CursorGate.Captures++; Cursor.lockState = CursorLockMode.Locked; Cursor.visible = false; }
                if (Cam && CursorGate.Locked) Cam.Look(mouse.delta.ReadValue());
            }
            if (Walker)
            {
                Walker.Move = m.normalized; Walker.Sprint = sprint;
                if (Cam) Walker.Yaw = Cam.Yaw;
            }
        }

        void OnDisable() { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; }
    }
}
