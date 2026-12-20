using GE.Survival.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.CrashWatch
{
    // WORLD-CW-4 (Lead 12-20): the director's look check. A live slider panel in Play, in the style of the siege panel (Alt+T):
    //   Alt+.  (full stop)  the Watcher sliders open / close
    //   Alt+,  (comma)      the next spot: crash site -> 2 km -> 820 m -> 300 m from the Watcher's seat -> crash site
    //   Alt+;  (semicolon)  back to the crash site
    //   Alt+/  (slash)      clear air on / off (no fog by day, to compare)
    // The sliders change the Play copy of the settings only: nothing is saved, the next Play starts from the defaults.
    public sealed class CrashWatchPanel : MonoBehaviour
    {
        public CrashWatchRig R; public bool Open;
        GUIStyle st; float heightWant = -1f;

        void Update()
        {
            var kb = Keyboard.current; if (kb == null || !R || !(kb.leftAltKey.isPressed || kb.rightAltKey.isPressed)) return;
            if (kb.periodKey.wasPressedThisFrame) Open = !Open;
            if (!R.Built) return;
            if (kb.commaKey.wasPressedThisFrame) R.Jump(R.SpotNow + 1);
            if (kb.semicolonKey.wasPressedThisFrame) R.Jump(0);
            if (kb.slashKey.wasPressedThisFrame) R.ClearAir(!R.ClearAirOn);
        }
        void LateUpdate() { if (Open) { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; } }

        float Row(ref float y, float x, float w, string name, float v, float min, float max, string fmt)
        {
            GUI.Label(new Rect(x, y, 250f, 24f), name, st); float nv = GUI.HorizontalSlider(new Rect(x + 255f, y + 8f, 150f, 20f), v, min, max);
            GUI.Label(new Rect(x + 415f, y, 60f, 24f), nv.ToString(fmt), st); y += 30f; return nv;
        }
        static float Step(float v, float step) => Mathf.Round(v / step) * step;

        void OnGUI()
        {
            if (!R) return; if (st == null) st = new GUIStyle(GUI.skin.label) { fontSize = 15 };
            if (ViewOptions.HelpShown)
            {
                GUI.color = new Color(1f, 1f, 1f, 0.75f);
                GUI.Label(new Rect(16f, Screen.height - 60f, Screen.width - 32f, 26f), $"Alt+.  Watcher sliders   Alt+,  next spot ({(R.Built ? CrashWatchRig.SpotNames[R.SpotNow] : "building")})   Alt+;  crash site   Alt+/  clear air {(R.ClearAirOn ? "ON" : "off")}", st);
                GUI.color = Color.white;
            }
            if (!Open) return;
            var S = R.S; float w = 480f, x = 12f, y = 110f, hgt = 560f;
            GUI.Box(new Rect(x - 8f, y - 8f, w + 16f, hgt), GUIContent.none); GUI.Box(new Rect(x - 8f, y - 8f, w + 16f, hgt), GUIContent.none);
            GUI.Label(new Rect(x, y, w, 24f), "the Watcher (Alt+. closes)   nothing here is saved", st); y += 28f;
            if (!R.Built) { GUI.Label(new Rect(x, y, w, 24f), "the Watcher is still being built...", st); return; }
            var cam = Camera.main; var eye = cam ? cam.transform.position : R.SpawnAt; float dEye = Vector3.Distance(eye, R.EyeAt), dSeat = Vector3.Distance(new Vector3(eye.x, 0f, eye.z), new Vector3(R.SeatAt.x, 0f, R.SeatAt.z));
            GUI.Label(new Rect(x, y, w, 24f), $"you: {dSeat:0} m from its seat, {dEye:0} m from its eye   fog hides {R.FogShare(dEye):P0} of the head", st); y += 30f;

            S.bodyShowFog = Step(Row(ref y, x, w, "body seen through day fog", S.bodyShowFog, 0f, 1f, "0.00"), 0.01f);
            S.bodyShowNight = Step(Row(ref y, x, w, "body seen at night", S.bodyShowNight, 0f, 1f, "0.00"), 0.01f);
            S.landShowMul = Step(Row(ref y, x, w, "far mountains seen with it", S.landShowMul, 0f, 1f, "0.00"), 0.05f);
            S.eyeDay = Step(Row(ref y, x, w, "eye glow by day", S.eyeDay, 0f, 2f, "0.00"), 0.05f);
            S.eyeNight = Step(Row(ref y, x, w, "eye glow at night", S.eyeNight, 0f, 2f, "0.00"), 0.05f);
            S.beamDay = Step(Row(ref y, x, w, "beam brightness by day", S.beamDay, 0f, 2f, "0.00"), 0.05f);
            S.beamNight = Step(Row(ref y, x, w, "beam brightness at night", S.beamNight, 0f, 2f, "0.00"), 0.05f);
            S.beamWidthM = Step(Row(ref y, x, w, "beam width at the eye, m", S.beamWidthM, 2f, 80f, "0"), 1f);
            S.beamEndWidthM = Step(Row(ref y, x, w, "beam width at the ground, m", S.beamEndWidthM, 20f, 400f, "0"), 10f);
            S.beamLandGlow = Step(Row(ref y, x, w, "glow where the beam lands", S.beamLandGlow, 0f, 3f, "0.0"), 0.1f);
            // the height re-seats the whole figure: applied when the slider rests on a new value
            if (heightWant < 0f) heightWant = S.heightM;
            heightWant = Step(Row(ref y, x, w, "Watcher height, m", heightWant, 300f, 1200f, "0"), 50f);
            if (Mathf.Abs(heightWant - S.heightM) > 1f && Event.current.type == EventType.Repaint && !Mouse.current.leftButton.isPressed) { S.heightM = heightWant; R.Seat(); }

            bool ca = GUI.Toggle(new Rect(x, y, w, 24f), R.ClearAirOn, "  clear air: no fog by day, to compare (Alt+/)", st); if (ca != R.ClearAirOn) R.ClearAir(ca); y += 30f;
            GUI.Label(new Rect(x, y, 70f, 24f), "go to:", st);
            for (int i = 0; i < CrashWatchRig.SpotNames.Length; i++) if (GUI.Button(new Rect(x + 70f + i * 100f, y, 94f, 26f), CrashWatchRig.SpotNames[i])) R.Jump(i);
            y += 34f;
            if (GUI.Button(new Rect(x, y, 160f, 26f), "back to defaults") && R.Defaults) { JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(R.Defaults), S); heightWant = S.heightM; R.Seat(); }
        }
    }
}
