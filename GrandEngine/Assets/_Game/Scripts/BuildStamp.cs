using System.IO;
using UnityEngine;

namespace GrandEngine
{
    // Build A (roadmap M1-12): the build's stamp and its first run.
    //   Stamp: Resources/build_stamp.txt ("A <short sha> <date>"), written by the Build A script just for the build and removed
    //   after, so the editor has none (Text = "editor"). Shown small in the pause screen corner and in the session_start log.
    //   First run: the first launch of a build folder wipes PlayerPrefs (cores, relics, the sound A/B switches): a fresh save,
    //   never a dev save; a marker file next to the exe (first_run.txt) keeps later launches of that folder as they are.
    public static class BuildStamp
    {
        static string text;
        public static bool IsBuild => !Application.isEditor && Load() != "";
        // dev keys (F1 test maps, F2 tuning, F6 drill panel, F7/F8 sound switches, F9 notes, F10/F11 layout, F12 debug numbers):
        // always in the editor and dev players; in a Build A player only with the launch argument -dev (Lead 12-06). Bot args are separate.
        static int dev = -1;
        public static bool Dev { get { if (dev < 0) dev = !IsBuild || System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-dev") >= 0 ? 1 : 0; return dev == 1; } }
        public static string Text { get { string t = Load(); return t != "" ? t : Application.isEditor ? "editor" : "dev"; } }
        static string Load()
        {
            if (text == null) { var a = Resources.Load<TextAsset>("build_stamp"); text = a ? a.text.Trim() : ""; }
            return text;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void FirstRun()
        {
            if (!IsBuild) return;
            string dir = Directory.GetParent(Application.dataPath).FullName, mark = Path.Combine(dir, "first_run.txt");
            try
            {
                if (File.Exists(mark)) return;
                PlayerPrefs.DeleteAll(); PlayerPrefs.Save();
                File.WriteAllText(mark, $"{Text}\nfirst run {System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture)}: PlayerPrefs wiped (a fresh save). Delete this file to start fresh again.\n");
                Debug.Log("BUILD A: first run, a fresh save");
            }
            catch (System.Exception e) { Debug.LogWarning("BUILD A: first-run marker failed: " + e.Message); }
        }
    }
}
