using System.Collections;
using System.IO;
using GE.Survival.Core;
using GE.Survival.CrashWatch;
using GE.Survival.One;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Hud.World
{
    // PACK-SAVE-1, the question at the start (the director, 31 Dec): "continue the last save" or "new world". Switch save.carried
    // (off: this object ends itself in its first frame and nothing is asked). No save on this PC: nothing is asked.
    // A plain stand-in screen, no art: a dark sheet and two lines. C or Enter continues, N starts the new world; a click on a line
    // does the same when the mouse is free. The game under the sheet is the new world coming up, as on every start; "continue" then
    // loads the last save the way ALT+F9 does (OneRig.LoadDebug), as soon as the world is ready.
    // While the question is up nothing happens to him: from the moment the world is ready and the start's black screen is gone, time
    // stands (Unity's time scale 0: cold, machines, fire and clock all run on it) and the mouse is free; the answer gives both back.
    // The game has no pause call of its own that I could use here (none in PlayLog, the restart or the window); when the play
    // fixes bring one, and their free-mouse flag in CursorGate, this file should use those instead.
    // WHICH FILE: the last save, OneSave.Path. A check names its own file in GE_START_SAVE so it never touches a real last save.
    // The answer goes through ONE call, Choose(player, go on): the keys are only read here, in the screen (co-op rule 4).
    public sealed class StartAsk : MonoBehaviour
    {
        public static StartAsk I { get; private set; }
        /// <summary>The question is on the screen</summary>
        public static bool Asking => I && I.asking;
        /// <summary>What was answered in this run: 0 nothing yet, 1 continue, 2 new world; and what the load said</summary>
        public static int Answer { get; private set; }
        public static string Said { get; private set; } = "";
        /// <summary>Time is held by the question (the world is ready, the question still up)</summary>
        public static bool Holding => I && I.held;
        public static string SavePath { get { string own = System.Environment.GetEnvironmentVariable("GE_START_SAVE"); return string.IsNullOrEmpty(own) ? OneSave.Path : own; } }
        bool asking, held; float scaleWas = 1f; CursorLockMode lockWas; bool seenWas; OneRig rig;
        string when = ""; GUIStyle big, line; Texture2D dark;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset() { I = null; Answer = 0; Said = ""; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Begin() { if (Application.isPlaying && !I) DontDestroyOnLoad(new GameObject("Start question (PACK-SAVE-1)", typeof(StartAsk))); }

        void Awake() { I = this; }
        IEnumerator Start()
        {
            yield return null; // the switch rows are read by now
            if (!SaveParts.On || !File.Exists(SavePath) || !Object.FindAnyObjectByType<OneRig>()) { Destroy(gameObject); yield break; }
            when = File.GetLastWriteTime(SavePath).ToString("d MMM yyyy, HH:mm");
            asking = true; Debug.Log($"START: a save of {when} is here: asking \"continue the last save\" or \"new world\"");
        }

        /// <summary>The one call the answer goes through. player: who answers (0 today; the host later)</summary>
        public static void Choose(int player, bool goOn)
        {
            if (!I || !I.asking) return;
            I.asking = false; Answer = goOn ? 1 : 2; I.LetGo();
            if (goOn) I.StartCoroutine(I.Load()); else { Said = "new world"; Debug.Log("START: new world"); Destroy(I.gameObject); }
        }
        IEnumerator Load()
        {
            OneRig one = null; float until = Time.realtimeSinceStartup + 600f;
            while (Time.realtimeSinceStartup < until) { if (!one) one = Object.FindAnyObjectByType<OneRig>(); if (one && one.Ready && !CrashWatchRestart.BlackUp) break; yield return null; }
            // the crash site's own things (the hull's night, the dead, the thaw sites) are laid a moment after the ground: their blocks need them
            float laid = Time.realtimeSinceStartup + 60f; while (Time.realtimeSinceStartup < laid && CrashWatchRig.I && !CrashWatchRig.I.HullNightLaid) yield return null;
            yield return null;
            Said = one && one.Ready ? one.LoadDebug(SavePath) : "not loaded: the world did not come up";
            Debug.Log("START: continue the last save: " + Said);
            Destroy(gameObject);
        }

        void LetGo()
        {
            if (!held) return; held = false;
            Time.timeScale = scaleWas; Cursor.lockState = lockWas; Cursor.visible = seenWas;
        }
        void OnDestroy() { LetGo(); if (I == this) I = null; }

        void Update()
        {
            if (!asking) return;
            if (!held)
            {
                if (!rig) rig = Object.FindAnyObjectByType<OneRig>();
                if (rig && rig.Ready && !CrashWatchRestart.BlackUp) { held = true; scaleWas = Time.timeScale; lockWas = Cursor.lockState; seenWas = Cursor.visible; Time.timeScale = 0f; Debug.Log("START: the world is ready: time stands until the question is answered"); }
            }
            if (held) { Time.timeScale = 0f; if (Cursor.lockState != CursorLockMode.None) Cursor.lockState = CursorLockMode.None; Cursor.visible = true; }
            var kb = Keyboard.current; if (kb == null) return;
            if (kb.cKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame) Choose(SaveParts.Me, true);
            else if (kb.nKey.wasPressedThisFrame) Choose(SaveParts.Me, false);
        }

        void OnGUI()
        {
            if (!asking) return;
            if (!dark) { dark = new Texture2D(1, 1); dark.SetPixel(0, 0, new Color(0.03f, 0.04f, 0.05f, 0.94f)); dark.Apply(); }
            if (big == null)
            {
                big = new GUIStyle(GUI.skin.label) { fontSize = Mathf.Max(20, Screen.height / 28), alignment = TextAnchor.MiddleCenter }; big.normal.textColor = new Color(0.9f, 0.9f, 0.88f);
                line = new GUIStyle(GUI.skin.button) { fontSize = Mathf.Max(16, Screen.height / 36) };
            }
            GUI.depth = -1000;
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), dark);
            float w = Mathf.Min(Screen.width * 0.6f, 760f), h = big.fontSize * 2.2f, x = (Screen.width - w) * 0.5f, y = Screen.height * 0.36f;
            GUI.Label(new Rect(x, y, w, h), "A saved world is here (" + when + ")", big);
            if (GUI.Button(new Rect(x, y + h * 1.3f, w, h), "C   continue the last save", line)) Choose(SaveParts.Me, true);
            if (GUI.Button(new Rect(x, y + h * 2.5f, w, h), "N   new world", line)) Choose(SaveParts.Me, false);
        }
    }
}
