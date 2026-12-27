using GE.Survival.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.CrashWatch
{
    // WORLD-CW-4 / CW-5 (Lead 12-20): the director's look check. A live slider panel in Play. Plain keys, no Alt needed (Alt in the
    // Windows editor goes to the menu bar); the same keys with Alt held still work. Nothing else in the project reads these keys.
    //   .  (full stop)  the Watcher sliders open / close        ,  (comma)  the next spot: crash site -> 2 km -> 820 m -> 300 m
    //   ;  (semicolon)  back to the crash site                  /  (slash)  clear air on / off (no fog by day, to compare)
    // Mouse: a small "Watcher" button at the top right, always there. Esc (or Tab, the pack) frees the mouse; click it.
    // The sliders change the Play copy of the settings only: nothing is saved, the next Play starts from the defaults.
    public sealed class CrashWatchPanel : MonoBehaviour
    {
        public CrashWatchRig R; public bool Open;
        GUIStyle st, btn; float heightWant = -1f;
        public const float PanelW = 480f, PanelH = 452f;
        // the layout for a screen of sw x sh: the button top right under the clock; the help (two short lines) top left under the world's
        // own lines; the panel on the right, below both, shrunk to fit a low Game view. The bottom-left corner (health bar, key hints) stays free.
        public static Rect ButtonAt(float sw, float sh) => new Rect(sw - 112f, 44f, 100f, 26f);
        public static Rect HelpAt(float sw, float sh) => new Rect(10f, 118f, Mathf.Max(300f, sw - 140f), 46f);
        public static float ScaleAt(float sw, float sh) => Mathf.Clamp((sh - 180f) / PanelH, 0.5f, 1f);
        public static Rect PanelAt(float sw, float sh) { float k = ScaleAt(sw, sh); return new Rect(sw - (PanelW + 16f) * k - 12f, 172f, (PanelW + 16f) * k, PanelH * k); }
        public static Rect ButtonRect => ButtonAt(Screen.width, Screen.height);
        public static Rect PanelRect => PanelAt(Screen.width, Screen.height);
        public static Rect HelpRect => HelpAt(Screen.width, Screen.height);

        void Update()
        {
            var kb = Keyboard.current; if (!R) return;
            var ms = Mouse.current; // the button, read on the Input System's mouse (free cursor only), so a click cannot be lost to the walker's re-lock
            if (ms != null && ms.leftButton.wasPressedThisFrame && Cursor.lockState != CursorLockMode.Locked && GE.Survival.Core.OldHud.Tests) { var m = ms.position.ReadValue(); if (ButtonRect.Contains(new Vector2(m.x, Screen.height - m.y))) Open = !Open; }
            if (kb == null || !GE.Survival.Core.OldHud.Tests) return; // UI-BUILD-1: no test key works in a play
            if (kb.periodKey.wasPressedThisFrame) Open = !Open;
            if (!R.Built) return;
            if (kb.commaKey.wasPressedThisFrame) R.Jump(R.SpotNow + 1);
            if (kb.semicolonKey.wasPressedThisFrame) R.Jump(0);
            if (kb.slashKey.wasPressedThisFrame) R.ClearAir(!R.ClearAirOn);
        }
        void LateUpdate() { if (Open && GE.Survival.Core.OldHud.Tests) { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; } }

        float Row(ref float y, float x, float w, string name, float v, float min, float max, string fmt)
        {
            GUI.Label(new Rect(x, y, 250f, 24f), name, st); float nv = GUI.HorizontalSlider(new Rect(x + 255f, y + 8f, 150f, 20f), v, min, max);
            GUI.Label(new Rect(x + 415f, y, 60f, 24f), nv.ToString(fmt), st); y += 26f; return nv;
        }
        static float Step(float v, float step) => Mathf.Round(v / step) * step;

        void OnGUI()
        {
            if (!R || !GE.Survival.Core.OldHud.Tests) return; if (st == null) st = new GUIStyle(GUI.skin.label) { fontSize = 15 };
            if (btn == null) btn = new GUIStyle(GUI.skin.box) { fontSize = 15, alignment = TextAnchor.MiddleCenter };
            GUI.Box(ButtonRect, GUIContent.none); GUI.Label(ButtonRect, Open ? "Watcher  x" : "Watcher", btn); // the click is read in Update
            if (ViewOptions.HelpShown)
            {
                GUI.color = new Color(1f, 1f, 1f, 0.9f);
                GUI.Label(HelpRect, $".  Watcher sliders     ,  next spot (now: {(R.Built ? CrashWatchRig.SpotNames[R.SpotNow] : "building")})     ;  crash site     /  clear air {(R.ClearAirOn ? "ON" : "off")}\nno Alt needed.   mouse: press Esc, then click 'Watcher' (top right)", st);
                GUI.color = Color.white;
            }
            if (!Open) return;
            var S = R.S; var pr = PanelRect; float k = ScaleAt(Screen.width, Screen.height), w = PanelW, x = 8f, y = 8f;
            var m0 = GUI.matrix; GUI.matrix = Matrix4x4.TRS(new Vector3(pr.x, pr.y, 0f), Quaternion.identity, new Vector3(k, k, 1f));
            var box = new Rect(0f, 0f, PanelW + 16f, PanelH); GUI.Box(box, GUIContent.none); GUI.Box(box, GUIContent.none);
            GUI.Label(new Rect(x, y, w, 24f), "the Watcher    ( .  closes)    not saved", st); y += 28f;
            if (!R.Built) { GUI.Label(new Rect(x, y, w, 24f), "the Watcher is still being built...", st); GUI.matrix = m0; return; }
            var cam = Camera.main; var eye = cam ? cam.transform.position : R.SpawnAt; float dEye = Vector3.Distance(eye, R.EyeAt), dSeat = Vector3.Distance(new Vector3(eye.x, 0f, eye.z), new Vector3(R.SeatAt.x, 0f, R.SeatAt.z));
            GUI.Label(new Rect(x, y, w, 24f), $"seat {dSeat:0} m    eye {dEye:0} m    fog hides {R.FogShare(dEye):P0} of the head", st); y += 30f;

            S.bodyShowFog = Step(Row(ref y, x, w, "body seen through day fog", S.bodyShowFog, 0f, 1f, "0.00"), 0.01f);
            S.bodyShowNight = Step(Row(ref y, x, w, "body seen at night", S.bodyShowNight, 0f, 1f, "0.00"), 0.01f);
            S.landShowMul = Step(Row(ref y, x, w, "far mountains seen with it", S.landShowMul, 0f, 1f, "0.00"), 0.05f);
            S.eyeDay = Step(Row(ref y, x, w, "eye glow by day", S.eyeDay, 0f, 2f, "0.00"), 0.05f);
            S.eyeNight = Step(Row(ref y, x, w, "eye glow at night", S.eyeNight, 0f, 2f, "0.00"), 0.05f);
            S.beamDay = Step(Row(ref y, x, w, "beam brightness by day", S.beamDay, 0f, 2f, "0.00"), 0.05f);
            S.beamNight = Step(Row(ref y, x, w, "beam brightness at night", S.beamNight, 0f, 2f, "0.00"), 0.05f);
            S.beamWidthM = Step(Row(ref y, x, w, "beam width at the eye, m", S.beamWidthM, 2f, 160f, "0"), 1f);
            S.beamEndWidthM = Step(Row(ref y, x, w, "beam width at the ground, m", S.beamEndWidthM, 20f, 400f, "0"), 10f);
            S.beamLandGlow = Step(Row(ref y, x, w, "glow where the beam lands", S.beamLandGlow, 0f, 3f, "0.0"), 0.1f);
            // the height re-seats the whole figure: applied when the slider rests on a new value
            if (heightWant < 0f) heightWant = S.heightM;
            heightWant = Step(Row(ref y, x, w, "Watcher height, m", heightWant, 300f, 1200f, "0"), 50f);
            if (Mathf.Abs(heightWant - S.heightM) > 1f && Event.current.type == EventType.Repaint && !Mouse.current.leftButton.isPressed) { S.heightM = heightWant; R.Seat(); }

            bool ca = GUI.Toggle(new Rect(x, y, w, 24f), R.ClearAirOn, "  clear air: no fog by day, to compare  ( / )", st); if (ca != R.ClearAirOn) R.ClearAir(ca); y += 30f;
            GUI.Label(new Rect(x, y, 70f, 24f), "go to:", st);
            for (int i = 0; i < CrashWatchRig.SpotNames.Length; i++) if (GUI.Button(new Rect(x + 70f + i * 100f, y, 94f, 26f), CrashWatchRig.SpotNames[i])) R.Jump(i);
            y += 34f;
            if (GUI.Button(new Rect(x, y, 160f, 26f), "back to defaults") && R.Defaults) { JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(R.Defaults), S); CrashWatchSheet.Made(S); heightWant = S.heightM; R.Seat(); }
            GUI.matrix = m0;
        }
    }
}
