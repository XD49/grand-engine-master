using UnityEngine;

namespace GE.Survival.Vehicle
{
    // Top right in the vehicle scene and in the gates' stills: which commit is open, and what a still shows that the eye cannot tell
    public sealed class BuildLabel : MonoBehaviour
    {
        public string Says = "";
        string build;

        /// <summary>The commit and its date, read from git once in the editor; "+ changes" when code on disk is newer than it</summary>
        public string Build => build ??= Read();
        static string Read()
        {
#if UNITY_EDITOR
            try
            {
                string head = Git("log -1 --format=%h_%cd --date=format:%Y-%m-%d_%H:%M").Trim().Replace('_', ' ');
                if (head != "") return $"build {head}{(Git("status --porcelain -- *.cs").Trim() == "" ? "" : "  + changes")}";
            }
            catch (System.Exception) { }
#endif
            return "build unknown";
        }
#if UNITY_EDITOR
        static string Git(string what)
        {
            var info = new System.Diagnostics.ProcessStartInfo("git", what)
            {
                WorkingDirectory = Application.dataPath,
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true,
            };
            using var p = System.Diagnostics.Process.Start(info);
            string got = p.StandardOutput.ReadToEnd();
            p.WaitForExit(2000);
            return got;
        }
#endif
        void OnGUI()
        {
            string s = Says == "" ? Build : Build + "\n" + Says;
            var st = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.UpperRight, wordWrap = false };
            var size = st.CalcSize(new GUIContent(s));
            var at = new Rect(Screen.width - size.x - 18f, 8f, size.x + 10f, size.y + 6f);
            GUI.Box(at, GUIContent.none);
            GUI.Label(new Rect(at.x + 5f, at.y + 3f, size.x, size.y), s, st);
        }
    }
}
