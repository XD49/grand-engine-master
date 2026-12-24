using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Swarm
{
    // CHARGER-BACK-1 (director 12-25: "I actually want the core to be at the back more"): where the charger's weak point sits. A test
    // switch: it starts at Front, as built, in every Play. Keys, only after F12 (test keys on):
    //   \ (backslash) steps Front -> Back -> BackLonger -> Front, on the chargers that already stand too
    //   Page Up puts a charger 35 m ahead of him
    // Front = as built. Back = the vent is at the back and opens when it did (the wind-up, a stun). BackLonger = it also stays open through
    // the charge and the stop after it, so a dodge in the open gives a shot. No number is changed by any of them.
    public static class ChargerWeak
    {
        public enum Spot { Front, Back, BackLonger }
        public static Spot Now;
        public static bool Tests; // F12; the one HUD has its own F12 flag, off at the start as this one: the same press turns both
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() { Now = Spot.Front; Tests = false; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Come() { var go = new GameObject("charger weak point keys (F12)"); Object.DontDestroyOnLoad(go); go.AddComponent<ChargerWeakKeys>(); }
        public static string Words => Now == Spot.Front ? "at the FRONT (as built)" : Now == Spot.Back ? "at the BACK, open when it was" : "at the BACK, open in the charge and the stop after too";
    }

    public sealed class ChargerWeakKeys : MonoBehaviour
    {
        GUIStyle st;
        void Update()
        {
            var kb = Keyboard.current; if (kb == null) return;
            if (kb.f12Key.wasPressedThisFrame) ChargerWeak.Tests = !ChargerWeak.Tests;
            var rig = SwarmRig.I; if (!ChargerWeak.Tests || !rig || rig.Host == null || !rig.Host.Ready || !rig.Host.Player) return;
            if (kb.backslashKey.wasPressedThisFrame) { ChargerWeak.Now = (ChargerWeak.Spot)(((int)ChargerWeak.Now + 1) % 3); Debug.Log("CHARGER weak point " + ChargerWeak.Words); }
            if (kb.pageUpKey.wasPressedThisFrame)
            {
                var p = rig.Host.Player.transform.position; var f = Vector3.ProjectOnPlane((rig.Host.Camera ? rig.Host.Camera.transform : rig.Host.Player.transform).forward, Vector3.up).normalized;
                var at = p + (f.sqrMagnitude < 0.5f ? Vector3.forward : f) * 35f; at.y = rig.Host.Ground.SurfaceHeight(at.x, at.z); SwarmBreaker.Make(at, p - at);
            }
        }
        void OnGUI()
        {
            if (!ChargerWeak.Tests || !SwarmRig.I || Event.current.type != EventType.Repaint) return; if (st == null) st = new GUIStyle(GUI.skin.label) { fontSize = 15 };
            GUI.Label(new Rect(12f, Screen.height * 0.5f, 760f, 24f), "\\  charger weak point " + ChargerWeak.Words + "      Page Up  a charger 35 m ahead", st);
        }
    }
}
