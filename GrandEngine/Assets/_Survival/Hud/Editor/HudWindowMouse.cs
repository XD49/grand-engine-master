using System.Collections;
using GE.Survival.Core;
using GE.Survival.CrashWatch;
using GE.Survival.Inventory;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.One;
using GE.Survival.Snow;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Hud.EditorTools
{
    // PLAY-FIX-1 (the director, 31 Dec): the one window opens on E and keeps the mouse free after every click while it is open; shut, a click takes the
    // mouse for the camera as before. Run in a real window (no -batchmode: a cursor can only be locked there), with the switch file (play.one_window on).
    public static partial class HudGate
    {
        public static void WindowMouse()
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            System.Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            GateRun.Begin();
            mostS = 900;
            Begin("window_mouse.txt", RunWindowMouse());
        }

        static IEnumerator RunWindowMouse()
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
            Log($"=== PLAY-FIX-1 mouse: play.one_window {(OneWindow.On ? "on" : "off")}, the pack key {LoopModes.PackKeyName}, batch {Application.isBatchMode}");
            Say(OneWindow.On && LoopModes.PackKey == Key.E, "the pack key is E with the one window on");
            // shut: a click takes the mouse for the camera, as before
            GateInput.At(new Vector2(Screen.width * 0.5f, Screen.height * 0.5f)); yield return GateInput.Click(); yield return Frames(3);
            Say(Cursor.lockState == CursorLockMode.Locked, $"window shut: a click locks the cursor for the camera ({Cursor.lockState})");
            yield return GateInput.Tap(Key.I); yield return Frames(5);
            Say(!bag.PackShown, "I opens nothing now");
            yield return GateInput.Tap(Key.E); yield return Kept(0.5);
            Say(bag.PackShown && Win && Win.Open && Cursor.lockState == CursorLockMode.None, $"E opens the one window and frees the cursor ({Cursor.lockState})");
            if (!Win || !Win.Open) yield break;
            var spots = new[] { Win.TileRect(0), Win.TabRect(0), H.Pack.PlaceRect(0) };
            for (int i = 0; i < 3; i++)
            {
                yield return ClickRect(spots[i]); yield return Frames(3);
                Say(Win.Open && Cursor.lockState == CursorLockMode.None && Cursor.visible, $"click {i + 1} in the open window: the cursor stays free ({Cursor.lockState}, shown {Cursor.visible}), the screen holds it {CursorGate.ScreenHeld}");
            }
            yield return GateInput.Tap(Key.E); yield return Kept(0.5);
            Say(!bag.PackShown && Cursor.lockState == CursorLockMode.Locked, $"E shuts it and the camera has the mouse again ({Cursor.lockState})");
            yield return GateInput.Tap(Key.E); yield return Kept(0.5);
            yield return GateInput.Tap(Key.Escape); yield return Kept(0.5);
            Say(!bag.PackShown, "Esc still shuts it");
            GateInput.At(new Vector2(Screen.width * 0.5f, Screen.height * 0.5f)); yield return GateInput.Click(); yield return Frames(3);
            Say(Cursor.lockState == CursorLockMode.Locked, $"after Esc a click takes the mouse again ({Cursor.lockState})");
            yield return Play(false);
        }
    }
}
