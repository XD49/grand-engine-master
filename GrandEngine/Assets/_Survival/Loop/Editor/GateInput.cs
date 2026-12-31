using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GE.Survival.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace GE.Survival.Loop.EditorTools
{
    // LOOP gate rule (Lead 12-17, after the director's reach bug): every player action in the gate goes through the real input path:
    // a virtual keyboard and mouse (Input System devices) the game's own code reads as Keyboard.current / Mouse.current. Keys are
    // pressed and released over real frames; the camera turns by mouse delta (FollowCamera.Look, the walker's own input); walking is
    // W held while the mouse steers; a UI click is the mouse at the element's screen point with the left button.
    public static class GateInput
    {
        static Keyboard kb; static Mouse ms; static readonly HashSet<Key> down = new HashSet<Key>();
        static bool lmb, mmb, rmb; static Vector2 pos, delta; static bool dirty;
        public static bool On => kb != null;

        public static void Begin()
        {
            if (kb != null) return;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            kb = InputSystem.AddDevice<Keyboard>("GateKeyboard"); ms = InputSystem.AddDevice<Mouse>("GateMouse");
            pos = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f); down.Clear(); lmb = false; mmb = false; rmb = false; delta = Vector2.zero; dirty = true; Tick();
        }
        public static void End()
        {
            if (kb != null) InputSystem.RemoveDevice(kb); if (ms != null) InputSystem.RemoveDevice(ms); kb = null; ms = null; down.Clear(); lmb = false; mmb = false;
        }
        // once a gate tick (before the job steps): the state goes in as an event for the next frame
        public static void Tick()
        {
            if (kb == null) return;
            kb.MakeCurrent(); ms.MakeCurrent();
            if (dirty || delta != Vector2.zero || scroll != Vector2.zero)
            {
                InputSystem.QueueStateEvent(kb, new KeyboardState(down.ToArray()));
                InputSystem.QueueStateEvent(ms, new MouseState { position = pos, delta = delta, scroll = scroll, buttons = (ushort)((lmb ? 1 : 0) | (rmb ? 2 : 0) | (mmb ? 4 : 0)) });
                dirty = false; delta = Vector2.zero; scroll = Vector2.zero;
            }
        }
        public static void Hold(Key k, bool on) { if (on ? down.Add(k) : down.Remove(k)) dirty = true; }
        public static void Mouse(bool on) { if (lmb != on) { lmb = on; dirty = true; } }
        public static void Right(bool on) { if (rmb != on) { rmb = on; dirty = true; } } // PACK-WINDOW-1: right click splits / wears
        public static void Middle(bool on) { if (mmb != on) { mmb = on; dirty = true; } }
        public static void MoveDelta(Vector2 d) { delta += d; }
        // WHEEL-BAR-1: a real wheel event through the gate's mouse, one frame; notch = 120 (Windows) or 1, as the set-up gives it
        static Vector2 scroll;
        public static IEnumerator Wheel(float notch) { scroll = new Vector2(0f, notch); yield return Frames(3); }
        public static void At(Vector2 screen) { pos = screen; dirty = true; }
        public static bool Down(Key k) => down.Contains(k);

        static IEnumerator Frames(int n) { for (int i = 0; i < n; i++) yield return null; }
        // a tap: down over two frames, up over two (the game acts on the release for F and Q)
        public static IEnumerator Tap(Key k) { Hold(k, true); yield return Frames(3); Hold(k, false); yield return Frames(3); }
        public static IEnumerator HoldFor(Key k, float s) { Hold(k, true); float t = Time.time + s; while (Time.time < t) yield return null; Hold(k, false); yield return Frames(3); }
        public static IEnumerator Click() { Mouse(true); yield return Frames(3); Mouse(false); yield return Frames(3); }
        public static IEnumerator ClickAt(Vector2 screen) { At(screen); yield return Frames(2); yield return Click(); }
        public static IEnumerator ClickOn(RectTransform rt, Camera uiCam)
        {
            var p = RectTransformUtility.WorldToScreenPoint(uiCam, rt.TransformPoint(rt.rect.center));
            yield return ClickAt(p);
        }
        public static Key Digit(int barPlace) => barPlace == 9 ? Key.Digit0 : Key.Digit1 + barPlace;

        // the camera to look at a point by mouse delta (the walker's own look), closed loop on the camera's yaw and pitch
        public static IEnumerator LookAt(FollowCamera cam, Vector3 at, float tolDeg = 1.0f, int maxFrames = 120)
        {
            if (!cam || cam.Settings == null) yield break;
            float sens = Mathf.Max(1e-4f, cam.Settings.mouseSens);
            for (int i = 0; i < maxFrames; i++)
            {
                var c = cam.transform.position; var d = at - c; var flat = new Vector3(d.x, 0f, d.z);
                float yawWant = Mathf.Atan2(flat.x, flat.z) * Mathf.Rad2Deg, pitchWant = Mathf.Atan2(-d.y, Mathf.Max(0.05f, flat.magnitude)) * Mathf.Rad2Deg;
                float ey = Mathf.DeltaAngle(cam.Yaw, yawWant), ep = pitchWant - cam.Pitch;
                if (Mathf.Abs(ey) < tolDeg && Mathf.Abs(ep) < tolDeg * 2f) yield break;
                MoveDelta(new Vector2(Mathf.Clamp(ey * 0.6f, -25f, 25f) / sens, -Mathf.Clamp(ep * 0.6f, -15f, 15f) / sens));
                yield return null;
            }
        }
        // walk to a point: W held, the mouse steering the camera (the walker goes where the camera faces); stops within `within` m
        /// <summary>A gate on the one player (PlayerRig) sets it: within 2.5 m of the point W is held only when the view is within 12 degrees of it</summary>
        public static bool StopToTurn;
        public static IEnumerator WalkTo(FollowCamera cam, Transform body, Vector3 to, float within = 0.6f, float maxS = 200f, float pitch = 12f)
        {
            float t0 = Time.time; float sens = cam && cam.Settings != null ? Mathf.Max(1e-4f, cam.Settings.mouseSens) : 0.1f;
            while (Time.time - t0 < maxS)
            {
                var d = to - body.position; d.y = 0f; float dist = d.magnitude;
                if (dist <= within) break;
                float ey = Mathf.DeltaAngle(cam.Yaw, Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg), ep = pitch - cam.Pitch;
                MoveDelta(new Vector2(Mathf.Clamp(ey * 0.5f, -20f, 20f) / sens, -Mathf.Clamp(ep * 0.5f, -10f, 10f) / sens));
                // ONE-1 sha 3: the one player has weight (he does not turn on the spot at a run): close to the point he stops, turns, then steps
                Hold(Key.W, Mathf.Abs(ey) < (StopToTurn && dist < 2.5f ? (dist < 0.8f ? 25f : 12f) : 50f) && dist > within);
                yield return null;
            }
            if (Time.time - t0 >= maxS) { var d1 = to - body.position; d1.y = 0f; Debug.Log($"GATEINPUT walk: not there after {maxS:0} s, {d1.magnitude:0.00} m off (asked within {within:0.00} m)"); }
            Hold(Key.W, false); yield return Frames(3);
        }
    }
}
