using UnityEngine;
using UnityEngine.InputSystem;

namespace GrandEngine
{
    // Graybox input (Input System). Keys are placeholders until the control scheme is locked.
    public enum K { Interact, Ignite, Overdrive, Ship, Vent, Shop, Build, Confirm, RotLeft, RotRight, Rotate, Catalyst, Arm, Cam, Tech, Tree, Mark, Esc, Fight, Run, N1, N2, N3, N4, N5, N6, N7, N8, N9, N0, Gas, ShiftUp, SoundSet, SoundMix, Tilt, HeatView, Hitch, Burner }

    public static class In
    {
        // Script hooks so tests can drive input without a keyboard.
        public static Vector2? FakeMove;
        // v7.2 bot hooks: held keys, one-frame presses (seen next frame by every reader), a mouse on the ground.
        public static readonly System.Collections.Generic.HashSet<K> FakeHeld = new System.Collections.Generic.HashSet<K>();
        static readonly System.Collections.Generic.Dictionary<K, int> fakeDown = new System.Collections.Generic.Dictionary<K, int>();
        public static Vector3? FakeMouseWorld;
        public static bool FakeLeft;
        static int fakeLeftFrame = -1;
        public static void FakeTap(K k) => fakeDown[k] = Time.frameCount + 1;
        public static void FakePress(K k) { FakeHeld.Add(k); fakeDown[k] = Time.frameCount + 1; }
        public static void FakeRelease(K k) => FakeHeld.Remove(k);
        public static void FakeClick() { FakeLeft = true; fakeLeftFrame = Time.frameCount + 1; }
        // PF-5 Play check: a mouse at a screen point (pixels, y up), so the pack's cursor can be moved over the window, the hotbar
        // and the world; FakeGuiClick = one left click the HUD's slots read (on the next frame's repaint)
        public static Vector2? FakeMouseScreen;
        public static int FakeGuiClickFrame = -1;
        public static void FakeGuiClick() => FakeGuiClickFrame = Time.frameCount + 1;
        public static bool AnyFakeMouse => FakeMouseScreen.HasValue || FakeMouseWorld.HasValue;
        public static void FakeClear() { FakeMove = null; FakeHeld.Clear(); fakeDown.Clear(); FakeMouseWorld = null; FakeLeft = false; FakeMouseScreen = null; FakeGuiClickFrame = -1; }
        // Play mode starts without a domain reload (EnterPlayModeOptions), so a fake press from the last session stayed in fakeDown and fired
        // when the new session reached that frame number: a stray B in the fight check (2026-12-04). Clear the fakes each session.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void NewSession() { FakeClear(); fakeLeftFrame = -1; }

        public static Vector2 Move()
        {
            if (FakeMove.HasValue) return FakeMove.Value;
            var k = Keyboard.current;
            if (k == null) return Vector2.zero;
            float x = (k.dKey.isPressed || k.rightArrowKey.isPressed ? 1 : 0) - (k.aKey.isPressed || k.leftArrowKey.isPressed ? 1 : 0);
            float y = (k.wKey.isPressed || k.upArrowKey.isPressed ? 1 : 0) - (k.sKey.isPressed || k.downArrowKey.isPressed ? 1 : 0);
            return Vector2.ClampMagnitude(new Vector2(x, y), 1f);
        }

        // C4 P1: Shift picks from row 2 (Shift + 1-0); the bot never holds it
        public static bool ShiftHeld { get { var k = Keyboard.current; return k != null && (k.leftShiftKey.isPressed || k.rightShiftKey.isPressed); } }

        public static bool Held(K key) { if (FakeHeld.Contains(key)) return true; var c = Ctl(key); return c != null && c.isPressed; }
        public static bool Down(K key) { if (fakeDown.TryGetValue(key, out var f) && f == Time.frameCount) return true; var c = Ctl(key); return c != null && c.wasPressedThisFrame; }

        public static Vector2 Mouse => FakeMouseScreen.HasValue ? FakeMouseScreen.Value : FakeMouseWorld.HasValue && Camera.main ? (Vector2)Camera.main.WorldToScreenPoint(FakeMouseWorld.Value) : UnityEngine.InputSystem.Mouse.current != null ? UnityEngine.InputSystem.Mouse.current.position.ReadValue() : Vector2.zero;
        public static bool LeftDown => fakeLeftFrame == Time.frameCount || UnityEngine.InputSystem.Mouse.current != null && UnityEngine.InputSystem.Mouse.current.leftButton.wasPressedThisFrame;
        public static bool LeftHeld => FakeLeft || UnityEngine.InputSystem.Mouse.current != null && UnityEngine.InputSystem.Mouse.current.leftButton.isPressed;
        public static Vector2 MouseDelta => UnityEngine.InputSystem.Mouse.current != null ? UnityEngine.InputSystem.Mouse.current.delta.ReadValue() : Vector2.zero;
        public static float Wheel => UnityEngine.InputSystem.Mouse.current != null ? UnityEngine.InputSystem.Mouse.current.scroll.ReadValue().y : 0f; // PF-1: build zoom
        public static bool RightDown => UnityEngine.InputSystem.Mouse.current != null && UnityEngine.InputSystem.Mouse.current.rightButton.wasPressedThisFrame;
        public static bool RightHeld => UnityEngine.InputSystem.Mouse.current != null && UnityEngine.InputSystem.Mouse.current.rightButton.isPressed;

        // Mouse ray onto the ground plane.
        public static bool MouseGround(out Vector3 p)
        {
            p = Vector3.zero;
            if (FakeMouseWorld.HasValue && !FakeMouseScreen.HasValue) { p = FakeMouseWorld.Value; return true; }
            var cam = Camera.main;
            if (cam == null) return false;
            return GroundUnder(cam, Mouse, out p);
        }
        // C1-3 part 3: the ground point under a screen point, for any camera tilt (the tests check 90 / 60 / 35)
        public static bool GroundUnder(Camera cam, Vector2 screen, out Vector3 p)
        {
            p = Vector3.zero;
            var ray = cam.ScreenPointToRay(screen);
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
                case K.Gas: return k.qKey;       // Engine Draft 1 left hand: hold Q for gas during a burn
                case K.ShiftUp: return k.eKey;   // ... press E to shift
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
                case K.Tree: return k.gKey;
                case K.Mark: return k.f9Key;
                case K.SoundSet: return k.f8Key; // #25 sound A/B test switch
                case K.SoundMix: return k.f7Key;
                case K.Esc: return k.escapeKey;
                case K.Fight: return k.hKey; // v8 slice 2: swap Build and Fight mode
                case K.Run: return k.leftShiftKey;
                case K.HeatView: return k.vKey; // PF-4 item 14: the heat layer in the build view (Vent shares V; it is off in the build view)
                case K.Burner: return k.nKey; // Ring 1 R5: set down the field burner, or switch the one you stand by
                case K.Hitch: return k.lKey; // Ring 1 R4: hook / set down the sledge, hold to unhook
                case K.Tilt: return k.pKey; // C1-3 part 3: build camera tilt presets 90 / 60 / 35
            }
            return null;
        }
    }
}
