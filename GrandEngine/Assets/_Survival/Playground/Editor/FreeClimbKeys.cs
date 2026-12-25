using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace GE.Survival.Playground.EditorTools
{
    // CLIMB-1b: the gate presses real keys. A virtual keyboard and mouse the game reads as Keyboard.current / Mouse.current, after Coder 2's Loop/Editor/GateInput
    // (a small copy: this assembly does not see that one, and its asmdef is not mine to change). Tick once a game frame, after the bot's step.
    public static class FreeClimbKeys
    {
        static Keyboard kb; static Mouse ms; static readonly HashSet<Key> down = new HashSet<Key>(); static readonly Dictionary<Key, int> taps = new Dictionary<Key, int>(); static bool dirty;
        public static void Begin()
        {
            if (kb != null) return; InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus; InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            kb = InputSystem.AddDevice<Keyboard>("FreeClimbKeyboard"); ms = InputSystem.AddDevice<Mouse>("FreeClimbMouse"); down.Clear(); taps.Clear(); dirty = true; Tick();
        }
        public static void End() { if (kb != null) InputSystem.RemoveDevice(kb); if (ms != null) InputSystem.RemoveDevice(ms); kb = null; ms = null; down.Clear(); taps.Clear(); }
        /// <summary>The right mouse button: aim</summary>
        public static void Aim(bool on)
        {
            if (ms == null) return;
            var s = new MouseState();
            InputSystem.QueueStateEvent(ms, on ? s.WithButton(MouseButton.Right) : s);
        }
        static int clickLeft;
        static Vector2 clickAt;
        /// <summary>A click at a point of the screen, px from the bottom left: down for three frames, then up</summary>
        public static void Click(Vector2 at, bool right = false)
        {
            if (ms == null) return;
            clickAt = at;
            clickLeft = 3;
            InputSystem.QueueStateEvent(ms, new MouseState { position = at }.WithButton(right ? MouseButton.Right : MouseButton.Left));
        }
        public static void Hold(Key k, bool on) { if (on ? down.Add(k) : down.Remove(k)) dirty = true; }
        /// <summary>Down for three frames, then up.</summary>
        public static void Tap(Key k) { Hold(k, true); taps[k] = 3; }
        public static bool Down(Key k) => down.Contains(k);
        /// <summary>The four move keys for a direction: x right, y forward.</summary>
        public static void Move(float x, float y) { Hold(Key.W, y > 0.1f); Hold(Key.S, y < -0.1f); Hold(Key.D, x > 0.1f); Hold(Key.A, x < -0.1f); }
        public static void Tick()
        {
            if (kb == null) return; kb.MakeCurrent(); ms.MakeCurrent();
            if (dirty) { InputSystem.QueueStateEvent(kb, new KeyboardState(down.ToArray())); dirty = false; }
            if (clickLeft > 0 && --clickLeft == 0) InputSystem.QueueStateEvent(ms, new MouseState { position = clickAt });
            foreach (var k in taps.Keys.ToList()) if (--taps[k] <= 0) { taps.Remove(k); Hold(k, false); }
        }
    }
}
