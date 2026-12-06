using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace GrandEngine
{
    // HUD shots for UI's review (Lead 12-06): the lean HUD, the lean windows and the tutorial lines, one PNG per state, into
    // reports/playtest/. The sim is held (Factory skips its step) and each state is forced through these view-side overrides,
    // so nothing pushes back. The Driver is stood in the yard south of the Engine, off the lever.
    // Run: Play mode, then HudShots.Run() (unity eval), or the menu Grand Engine/HUD shots (2048x960), or the -hudshots argument.
    // Size: the Game view size. The menu sets it to 2048x960 first (HudShotsMenu); each run logs the size it captured at.
    public static class HudShot
    {
        public static bool On;              // hold the sim; the overrides below replace the HUD's reads
        public static int Ring = -1;        // RingState: 0 normal, 1 bonus, 2 cold, 3 frozen
        public static float ColdArc = -1f;  // the cold arc, 0..1
        public static bool Frozen;          // the freeze steps panel
        public static int FreezeStep = -1, Coal = -1;
        public static int Starve = -1; public static bool StarveCoal = true;
        public static bool Crank; public static float Spin = 0.55f; public static int InTime = 3;
        public static string Prompt;        // null = live; "" = none
        public static int Bars = -1;        // iron bars carried, for the Clip tile and the pack (one source)
        public static int Carried(Engineer en, OreType t) => t == OreType.IronBar && On && Bars >= 0 ? Bars : en ? en.CountOf(t) : 0; // HUD list #11
        public static int LabNeeded = -1;   // 1 = no lab powered, 0 = one is
        public static bool Dark;            // the lamp mark
        public static string ColdLine, Pill;
        public static void Clear()
        {
            Ring = -1; ColdArc = -1f; Frozen = false; FreezeStep = -1; Coal = -1; Starve = -1; StarveCoal = true;
            Crank = false; Spin = 0.55f; InTime = 3; Prompt = null; Bars = -1; LabNeeded = -1; Dark = false; ColdLine = null; Pill = null;
        }
    }

    public class HudShots : MonoBehaviour
    {
        public static void Run() { if (Object.FindFirstObjectByType<HudShots>()) return; new GameObject("HudShots").AddComponent<HudShots>(); }
        public static System.Action Done; // the run ended (all shots, or no world): HudShotsMenu leaves Play on it
        bool restored = true; // nothing to put back until the run starts changing things
        // the held sim and the overrides go back even if the run stops early (Play exits mid-run, a shot throws)
        void Restore()
        {
            if (restored) return; restored = true;
            HudShot.Clear(); HudShot.On = false; Hud.Open = null; Hud.InvOpen = Hud.TechOpen = false; Fight.On = fightWas;
        }
        void OnDestroy() { Restore(); var d = Done; Done = null; d?.Invoke(); }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void FromArgs() { if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-hudshots") >= 0) Run(); }

        Hud hud; bool fightWas;
        IEnumerator Start()
        {
            DontDestroyOnLoad(gameObject);
            float t0 = Time.realtimeSinceStartup;
            while ((!EngineCore.I || !Engineer.I || !(hud = Object.FindFirstObjectByType<Hud>())) && Time.realtimeSinceStartup - t0 < 60f) yield return null;
            if (!hud) { Debug.LogError("HUDSHOTS: no world"); Destroy(gameObject); yield break; }
            string dir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/playtest"));
            Directory.CreateDirectory(dir);
            string stamp = System.DateTime.Now.ToString("yyyy-MM-dd_HH-mm", System.Globalization.CultureInfo.InvariantCulture); // not the Thai year (2569) on PC1
            // the Driver off the lever, standing in the yard; then let the camera settle out of the rev view
            restored = false; Engineer.Seated = false; fightWas = Fight.On; Fight.On = false;
            Hud.Open = null; Hud.InvOpen = Hud.TechOpen = false;
            var en = Engineer.I; var cc = en.GetComponent<CharacterController>();
            if (cc) cc.enabled = false;
            en.transform.position = new Vector3(3f, en.transform.position.y, -EngineCore.Half - 10f);
            if (cc) cc.enabled = true;
            yield return new WaitForSecondsRealtime(2f);
            HudShot.On = true;
            Debug.Log($"HUDSHOTS at {Screen.width}x{Screen.height} into {dir}");
            int n = 0;
            foreach (var (name, set) in Shots())
            {
                HudShot.Clear(); Hud.Open = null; Hud.InvOpen = Hud.TechOpen = false; Fight.On = false;
                HudShot.Prompt = ""; // clean shots: no key prompt unless the state has one
                hud.ShotFlash("", Color.white, 0f); // HUD list #3: no flash carries over from the shot before (hud_crank showed hud_frozen_flash's ENGINE FROZEN)
                try { set(); } catch (System.Exception ex) { Debug.LogError($"HUDSHOTS {name} could not be set: {ex.Message}"); continue; }
                yield return new WaitForSecondsRealtime(name == "tut_c2_hint" ? 4.2f : 0.7f); // tut_c2_hint: 3.5 s more, so the hint pill is up
                yield return new WaitForEndOfFrame();
                var tex = ScreenCapture.CaptureScreenshotAsTexture();
                File.WriteAllBytes(Path.Combine(dir, $"{stamp}_{name}.png"), tex.EncodeToPNG());
                Debug.Log($"HUDSHOTS {name} {tex.width}x{tex.height}");
                Destroy(tex); n++;
            }
            Restore();
            Debug.Log($"HUDSHOTS DONE {n} shots");
            Destroy(gameObject);
        }

        static readonly Color Frost = new Color(0.94f, 0.96f, 1f);
        void Frozen(int coal) { HudShot.Ring = 3; HudShot.Frozen = true; HudShot.FreezeStep = coal >= 8 ? 1 : 0; HudShot.Coal = coal; }
        IEnumerable<(string, System.Action)> Shots()
        {
            yield return ("hud_normal", () => HudShot.Ring = 0);
            yield return ("hud_raid", () => { HudShot.Ring = 0; Fight.On = true; });
            yield return ("hud_cold", () => { HudShot.Ring = 2; HudShot.ColdArc = 0.5f; });
            yield return ("hud_frozen", () => Frozen(3));
            yield return ("hud_frozen_flash", () => { Frozen(3); hud.ShotFlash(Hud.FlashFrozen, Frost, 2.4f); });
            yield return ("hud_crank", () => { HudShot.Ring = 2; HudShot.ColdArc = 0.3f; HudShot.Crank = true; HudShot.Prompt = "F: Crank"; hud.ShotFlash(Hud.FlashStalled, Tutorial.CTitleIce, 2.4f); }); // COLD ring = ENGINE STALLED
            yield return ("hud_starving_low", () => { HudShot.Ring = 0; HudShot.Starve = 1; });
            yield return ("hud_starving_out", () => { HudShot.Ring = 0; HudShot.Starve = 2; });
            yield return ("hud_lamp_dark", () => { HudShot.Ring = 0; HudShot.Dark = true; });
            yield return ("win_engine", () => { HudShot.Ring = 0; Hud.OpenWindow(EngineCore.I.Dock); });
            yield return ("win_tab_fight_with_bar", () => { HudShot.Ring = 0; HudShot.Bars = 3; Hud.ShotTab(3); Hud.InvOpen = true; });
            yield return ("win_tab_fight_no_bar", () => { HudShot.Ring = 0; HudShot.Bars = 0; Hud.ShotTab(3); Hud.InvOpen = true; });
            yield return ("win_research_no_lab", () => { HudShot.Ring = 0; HudShot.LabNeeded = 1; Hud.TechOpen = true; });
            yield return ("win_research_lab", () => { HudShot.Ring = 0; HudShot.LabNeeded = 0; Hud.TechOpen = true; });
            yield return ("tut_c1", () => { HudShot.Ring = 2; HudShot.ColdArc = 0.8f; HudShot.ColdLine = "Crank the Engine awake"; hud.ShotFlash(Tutorial.TitleC1, Tutorial.CTitleIce, 2.4f, true); });
            yield return ("tut_c2_hint", () => { HudShot.Ring = 2; HudShot.ColdArc = 0.45f; HudShot.ColdLine = "Crank the Engine awake"; HudShot.Pill = "Get inside the warmth"; });
            yield return ("tut_c4", () => { Frozen(3); HudShot.ColdLine = "Bring coal to the fire"; hud.ShotFlash(Tutorial.TitleC4, Tutorial.CTitleFrost, 2.4f, true); });
        }
    }
}
