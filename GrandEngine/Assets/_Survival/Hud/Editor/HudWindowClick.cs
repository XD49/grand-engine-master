using System.Collections;
using GE.Survival.Core;
using GE.Survival.CrashWatch;
using GE.Survival.Inventory;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.Loop.Grid;
using GE.Survival.One;
using GE.Survival.Snow;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Hud.EditorTools
{
    // PLAY-FIX-1 without a window (batch): a left click while the one window, the old pack, the bench list or the build menu is open never reaches
    // the camera's capture (CursorGate.Captures stays); with nothing open a click still takes the mouse. Run with the switch file (play.one_window on).
    public static partial class HudGate
    {
        public static void WindowClick()
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            System.Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            GateRun.Begin();
            mostS = 900;
            Begin("window_click.txt", RunWindowClick());
        }

        // one click in the middle of the screen with the cursor free: did it reach the capture?
        static bool clickTook;
        static IEnumerator FreeClick()
        {
            Cursor.lockState = CursorLockMode.None; Cursor.visible = true; yield return Frames(3);
            int c0 = CursorGate.Captures;
            GateInput.At(new Vector2(Screen.width * 0.5f, Screen.height * 0.5f)); yield return GateInput.Click(); yield return Frames(3);
            clickTook = CursorGate.Captures > c0;
        }

        static IEnumerator RunWindowClick()
        {
            yield return Play(true);
            if (errors.Count > 0) { Log($"   --   {errors.Count} error(s) before the play began, not counted: {errors[0]}"); errors.Clear(); }
            yield return Until(() =>
            {
                O = Object.FindAnyObjectByType<OneRig>();
                H = Object.FindAnyObjectByType<GameHud>();
                return O && O.Ready && H && H.Pack && WorldPlayer.I && CrashWatchRig.I && CrashWatchRig.I.HullNightLaid;
            }, 400);
            while (CrashWatchRestart.BlackUp) yield return null;
            GateInput.Begin(); CursorGate.Driven = false;
            yield return Wait(4);
            var bag = Object.FindAnyObjectByType<LoopInventory>();
            var grid = Object.FindAnyObjectByType<GridBuild>();
            var craft = Object.FindAnyObjectByType<LoopCraft>();
            Log($"=== PLAY-FIX-1 clicks without a window: play.one_window {(OneWindow.On ? "on" : "off")}, the pack key {LoopModes.PackKeyName}, batch {Application.isBatchMode}");
            Say(OneWindow.On && LoopModes.PackKey == Key.E, "the pack key is E with the switches on");

            yield return FreeClick(); Say(clickTook && !CursorGate.ScreenHeld, $"nothing open: a click takes the mouse for the camera (captures {CursorGate.Captures})");

            yield return GateInput.Tap(Key.I); yield return Frames(5);
            Say(!bag.PackShown, "I opens nothing now");
            yield return GateInput.Tap(Key.E); yield return Kept(0.5);
            Say(bag.PackShown && Win && Win.Open, "E opens the one window");
            for (int i = 0; i < 3; i++) { yield return FreeClick(); Say(!clickTook && CursorGate.ScreenHeld && Win.Open, $"one window, click {i + 1}: it does not reach the capture"); }
            yield return GateInput.Tap(Key.E); yield return Kept(0.5);
            Say(!bag.PackShown && !CursorGate.ScreenHeld, "E shuts it");
            yield return FreeClick(); Say(clickTook, "shut: a click takes the mouse again");
            yield return GateInput.Tap(Key.E); yield return Kept(0.5);
            yield return GateInput.Tap(Key.Escape); yield return Kept(0.5);
            Say(!bag.PackShown, "Esc still shuts it");

            // the old pack: the window switch off for this part only
            OneWindow.On = false; yield return Kept(0.3);
            bag.PackShown = true; yield return Kept(0.5);
            Say(H.Pack.Open && (!Win || !Win.Open), "the old pack is open (play.one_window off for this part)");
            yield return FreeClick(); Say(!clickTook && CursorGate.ScreenHeld, "old pack: a click does not reach the capture");
            bag.PackShown = false; yield return Kept(0.3);
            OneWindow.On = true; yield return Kept(0.3);

            // the bench list (as the old list stands; held open by hand, there is no bench yet)
            if (craft && craft.TheBench != null) { craft.ListShown = true; yield return Frames(2); yield return FreeClick(); Say(!clickTook && CursorGate.ScreenHeld, "the bench list (LoopCraft): a click does not reach the capture"); craft.ListShown = false; yield return Frames(3); }
            else Log("   --   no LoopCraft bench in this world (the crash world's bench list is CraftSlice's, below): the old LoopCraft list is not checked here; WorldHud reads its ListShown");
            if (CraftSlice.I)
            {
                var p = typeof(CraftSlice).GetProperty("ListOpen"); p.SetValue(CraftSlice.I, true);
                Cursor.lockState = CursorLockMode.None; int c0 = CursorGate.Captures;
                GateInput.At(new Vector2(Screen.width * 0.5f, Screen.height * 0.5f)); yield return GateInput.Click();
                bool held = CursorGate.ScreenHeld; p.SetValue(CraftSlice.I, false);
                Say(CursorGate.Captures == c0, $"the bench list (CraftSlice): a click does not reach the capture (held {held})");
            }
            else Log("   --   no CraftSlice: its list not checked");

            // the build menu
            if (grid)
            {
                var v = bag.Inv; if (grid.Hammers == 0) Lay(v, GridBuild.HammerId, 1, 0);
                int slot = -1; for (int i = 0; i < v.BarSlots; i++) if (!v.Slots[i].Empty && v.Slots[i].Id == GridBuild.HammerId) slot = i;
                if (slot >= 0 && v.Selected != slot) bag.Select(slot); yield return Kept(1);
                Say(grid.HammerInHand, $"the hammer is in his hand for the menu (bar place {slot + 1})");
            }
            if (grid) { grid.OpenMenu(true); yield return Frames(3); yield return FreeClick(); Say(!clickTook && CursorGate.ScreenHeld && grid.MenuOpen, "the build menu: a click does not reach the capture"); grid.CloseMenu(GridBuild.Piece.None); yield return Frames(3); }
            else Log("   --   no build grid in this scene: its menu not checked");

            yield return FreeClick(); Say(clickTook && !CursorGate.ScreenHeld, "all shut again: a click takes the mouse");
            yield return Play(false);
        }
    }
}
