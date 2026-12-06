using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace GrandEngine.EditorTools
{
    // HUD shots (Lead 12-06): sets the Game view to a fixed 2048x960, enters Play and runs HudShots (one PNG per HUD/window/
    // tutorial state into reports/playtest/). Menu: Grand Engine/HUD shots (2048x960). From a script: HudShotsMenu.Run().
    // Already in Play: it sets the size and runs at once. The capture logs "HUDSHOTS at WxH": the size it really got.
    // Lead 12-06 (PC1): when the shots end, Run() leaves Play mode, so the editor is back in Edit mode for the next test run (left in
    // Play, a test run reset the statics under the live world and the console filled with NullReferenceExceptions).
    [InitializeOnLoad]
    public static class HudShotsMenu
    {
        const int W = 2048, Hh = 960; const string Label = "HUD shots 2048x960", Pending = "ge_hudshots_pending";
        static HudShotsMenu() { EditorApplication.playModeStateChanged += OnPlay; }

        [MenuItem("Grand Engine/HUD shots (2048x960)")]
        public static void Run()
        {
            try { SetGameViewSize(); } catch (Exception ex) { Debug.LogWarning("HUDSHOTS: could not set the Game view size (" + ex.Message + "); capturing at the current size"); }
            if (EditorApplication.isPlaying) { Start(); return; }
            SessionState.SetBool(Pending, true);
            EditorApplication.isPlaying = true;
        }

        static void OnPlay(PlayModeStateChange s)
        {
            if (s != PlayModeStateChange.EnteredPlayMode || !SessionState.GetBool(Pending, false)) return;
            SessionState.SetBool(Pending, false);
            Start();
        }

        static void Start()
        {
            HudShots.Done = () => EditorApplication.delayCall += () => { if (EditorApplication.isPlaying) { Debug.Log("HUDSHOTS: leaving Play mode"); EditorApplication.isPlaying = false; } };
            HudShots.Run();
        }

        // the Game view's size list is internal: find or add a fixed 2048x960 entry and select it
        static void SetGameViewSize()
        {
            var asm = typeof(Editor).Assembly;
            var sizesT = asm.GetType("UnityEditor.GameViewSizes");
            var inst = typeof(ScriptableSingleton<>).MakeGenericType(sizesT).GetProperty("instance").GetValue(null);
            var groupT = sizesT.GetProperty("currentGroupType").GetValue(inst);
            var group = sizesT.GetMethod("GetGroup").Invoke(inst, new[] { groupT });
            var texts = (string[])group.GetType().GetMethod("GetDisplayTexts").Invoke(group, null);
            int idx = Array.FindIndex(texts, t => t.StartsWith(Label));
            if (idx < 0)
            {
                var sizeT = asm.GetType("UnityEditor.GameViewSize"); var kindT = asm.GetType("UnityEditor.GameViewSizeType");
                var size = Activator.CreateInstance(sizeT, Enum.Parse(kindT, "FixedResolution"), W, Hh, Label);
                group.GetType().GetMethod("AddCustomSize").Invoke(group, new[] { size });
                idx = (int)group.GetType().GetMethod("GetTotalCount").Invoke(group, null) - 1;
            }
            var gvT = asm.GetType("UnityEditor.GameView");
            var gv = EditorWindow.GetWindow(gvT);
            const BindingFlags F = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
            var prop = gvT.GetProperty("selectedSizeIndex", F);
            if (prop != null && prop.CanWrite) prop.SetValue(gv, idx);
            else gvT.GetMethod("SizeSelectionCallback", F).Invoke(gv, new object[] { idx, null });
            gv.Repaint();
            Debug.Log($"HUDSHOTS: Game view size set to {W}x{Hh} (entry {idx})");
        }
    }
}
