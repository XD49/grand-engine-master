using GE.Survival.Core;
using UnityEditor;

namespace GE.Survival.Hud.EditorTools
{
    // The one switch for test text and test keys while the one HUD is on: off, so nobody playing sees them. It lasts until the editor closes.
    [InitializeOnLoad]
    public static class HudTests
    {
        const string Path = "GE/HUD/Test text and test keys in Play";
        const string Kept = "GE.HudTests";

        static HudTests()
        {
            EditorApplication.playModeStateChanged += state =>
            {
                if (state == PlayModeStateChange.EnteredPlayMode && SessionState.GetBool(Kept, false)) OldHud.ShowTests = true;
            };
        }

        [MenuItem(Path)]
        static void Turn()
        {
            bool on = !SessionState.GetBool(Kept, false);
            SessionState.SetBool(Kept, on);
            if (EditorApplication.isPlaying) OldHud.ShowTests = on;
        }
        [MenuItem(Path, true)]
        static bool Mark()
        {
            Menu.SetChecked(Path, SessionState.GetBool(Kept, false));
            return true;
        }
    }
}
