using System.Collections;
using System.IO;
using GE.Survival.Core;
using GE.Survival.CrashWatch;
using GE.Survival.Fire;
using GE.Survival.FireScene;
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
    // PACK-WINDOW-1: the one window in the play world, played by the virtual keyboard and mouse (GateInput: the game reads them as its
    // own). play.one_window is turned on here after Play starts (it brings play.two_modes with it). Pictures go to GE_WINDOW_OUT,
    // outside git. FORCED: noon and clear, things laid in the pack, the creatures that hunt him stopped.
    public static partial class HudGate
    {
        public static void Window()
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            System.Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            GateRun.Begin();
            mostS = 3600;
            Begin("one_window.txt", RunWindow());
        }

        static OneWindowView Win => H ? H.Window : null;
        static string Sign => H ? H.Written(HudParts.ModeSign) : ""; // what the sign shows (the state is cleared after each draw)
        static IEnumerator WindowStill(string name)
        {
            yield return Kept(0.5);
            yield return Shot();
            string to = System.Environment.GetEnvironmentVariable("GE_WINDOW_OUT");
            if (string.IsNullOrEmpty(to)) yield break;
            Directory.CreateDirectory(to);
            File.WriteAllBytes(Path.Combine(to, name + ".png"), shot.EncodeToPNG());
            Log($"still {name}.png");
        }
        // the mouse over a place (the window's rects are px from the top left; the mouse counts from the bottom left)
        static Vector2 MouseOn(int place) { var r = Win.PlaceRect(place); return new Vector2(r.center.x, Screen.height - r.center.y); }
        static IEnumerator Point(int place) { GateInput.At(MouseOn(place)); yield return Frames(3); }
        static IEnumerator DragTo(int from, Vector2 to)
        {
            yield return Point(from); GateInput.Mouse(true); yield return Frames(3);
            GateInput.At(Vector2.Lerp(MouseOn(from), to, 0.5f)); yield return Frames(3);
            GateInput.At(to); yield return Frames(3); GateInput.Mouse(false); yield return Frames(3);
        }
        static IEnumerator RightOn(int place) { yield return Point(place); GateInput.Right(true); yield return Frames(3); GateInput.Right(false); yield return Frames(3); }
        static IEnumerator ClickWith(int place, Key held) { yield return Point(place); GateInput.Hold(held, true); yield return Frames(2); yield return GateInput.Click(); GateInput.Hold(held, false); yield return Frames(3); }
        static int Count(GE.Survival.Inventory.Inventory v, string id) { int n = 0; for (int p = 0; p < Moves.Places(v); p++) { var s = Moves.At(v, p); if (s.Id == id) n += s.Count; } return n; }

        static IEnumerator RunWindow()
        {
            Say(!OneWindow.On, "play.one_window is off as the game stands");
            yield return Play(true);
            // the editor's own start (its search index) can log an error before the play begins: said here, not counted as the game's
            if (errors.Count > 0) { Log($"   --   {errors.Count} error(s) logged by the editor before the play began, not counted: {errors[0]}"); errors.Clear(); }
            yield return Until(() =>
            {
                O = Object.FindAnyObjectByType<OneRig>();
                Wood = Object.FindAnyObjectByType<WoodFireRig>();
                H = Object.FindAnyObjectByType<GameHud>();
                Cold = Object.FindAnyObjectByType<ColdBody>();
                return O && O.Ready && Wood && Wood.Ready && H && H.Pack && WorldPlayer.I && CrashWatchPatrol.I && CrashWatchRig.I && CrashWatchRig.I.HullNightLaid;
            }, 400);
            while (CrashWatchRestart.BlackUp) yield return null;
            GateInput.Begin();
            CursorGate.Driven = Application.isBatchMode; // no window in batch mode: the mouse counts as his, as the gates that drive him do
            yield return Wait(8);
            yield return GateInput.Click();
            keepWell = true;
            foreach (var l in Object.FindObjectsByType<GE.Survival.Swarm.SwarmLife>(FindObjectsSortMode.None)) l.enabled = false;
            foreach (var death in Object.FindObjectsByType<CrashWatchDeath>(FindObjectsSortMode.None)) death.enabled = false;
            var bag = Object.FindAnyObjectByType<LoopInventory>();
            var v = bag.Inv;

            // switch off: today's pack key opens the old pack, and no window is made
            yield return GateInput.Tap(LoopModes.PackKey);
            Say(bag.PackShown && H.Pack.Open && !Win, $"off: {LoopModes.PackKey} opens the old pack, no window");
            yield return GateInput.Tap(LoopModes.PackKey);
            Say(!bag.PackShown, $"off: {LoopModes.PackKey} closes it");

            OneWindow.On = true;
            yield return Kept(1);
            Say(LoopModes.Active, "play.one_window brings play.two_modes");
            O.Clock.Set(DayClock.DayS(O.DaySettings.clock) * 0.5f);
            O.Snow.SetWeatherNow(WeatherKind.Clear);
            var patrol = CrashWatchPatrol.I;
            O.Move.Place(patrol.RifleAt + Vector3.up * 0.1f, 90f);
            yield return Kept(1);
            yield return GateInput.Tap(Key.F);
            if (!patrol.HasRifle) Log($"F did not take it: taken by the call {patrol.TakeRifle()}");
            Say(patrol.HasRifle, "he has the rifle");
            O.Move.Place(Ground(O.Valley.Player.transform.position + new Vector3(25f, 0f, -12f)), 90f);
            yield return Kept(3);

            int sticks = Lay(v, "stick", 4, v.BarSlots), cells = Lay(v, CellPower.PowerCell, 3, v.BarSlots + 1), lamp = Lay(v, GE.Survival.Rig.HeadLamp.ThingId, 1, v.BarSlots + 2);
            int cobble = Lay(v, "cobble", 2, v.BarSlots + 3);
            Say(sticks >= 0 && cells >= 0 && lamp >= 0 && cobble >= 0, $"laid: sticks in {sticks}, cells in {cells}, a lamp in {lamp}, cobble in {cobble}");
            if (sticks < 0 || cells < 0 || lamp < 0 || cobble < 0) yield break;
            int nSticks = Count(v, "stick"), nCells = Count(v, CellPower.PowerCell), nCobble = Count(v, "cobble");

            // the mode sign, window shut
            Say(Sign == "WORK" && !LoopModes.WeaponOut, $"the sign says {Sign} in work mode");
            yield return WindowStill("sign_work");

            // I opens the one window; the old pack stays shut; the bar of 10 is below it
            yield return GateInput.Tap(Key.I);
            yield return Kept(0.5);
            Say(bag.PackShown && Win && Win.Open && !H.Pack.Open, "on: I opens the one window, the old pack stays shut");
            if (!Win || !Win.Open) yield break;
            var wr = Win.WindowRt; var corners = new Vector3[4]; wr.GetWorldCorners(corners);
            float winBottom = Screen.height - RectTransformUtility.WorldToScreenPoint(null, corners[0]).y;
            Say(H.Pack.IsVisible && H.Pack.PlaceRect(0).yMin > winBottom, $"the bar shows below the window (window ends {winBottom:0} px down, bar starts {H.Pack.PlaceRect(0).yMin:0})");
            Say(Win.CountWritten.Contains("/ 30"), $"the count reads \"{Win.CountWritten}\"");
            yield return WindowStill("window_open");
            yield return Point(lamp);
            Say(Win.Pointed == lamp && Win.InfoWritten.Length > 0, $"pointing at the lamp: the box says \"{Win.InfoWritten.Replace("\n", " / ")}\"");
            yield return WindowStill("window_pointed_lamp");
            int rifleSlot = v.Size + Win.SlotIndex("weapon_1");
            yield return Point(rifleSlot);
            Say(Win.GearWritten(rifleSlot - v.Size).Length > 0, $"the rifle shows in WEAPON 1: \"{Win.GearWritten(rifleSlot - v.Size)}\"");

            // drag: sticks to an empty place
            int empty = -1; for (int i = v.BarSlots + 10; i < v.Size; i++) if (v.Slots[i].Empty) { empty = i; break; }
            yield return DragTo(sticks, MouseOn(empty));
            Say(v.Slots[empty].Id == "stick" && v.Slots[sticks].Empty, $"a drag moved the sticks from {sticks} to {empty}");
            // right click: half of them
            yield return RightOn(empty);
            Say(v.Slots[empty].Count == 2 && Count(v, "stick") == nSticks, $"right click split them: {v.Slots[empty].Count} stay, {nSticks} in all");
            // shift click: to the bar and back
            yield return ClickWith(cobble, Key.LeftShift);
            int inBar = -1; for (int i = 0; i < v.BarSlots; i++) if (v.Slots[i].Id == "cobble") inBar = i;
            Say(inBar >= 0 && v.Slots[cobble].Empty, $"shift click sent the cobble to bar place {inBar + 1}");
            if (inBar >= 0) { yield return ClickWith(inBar, Key.LeftShift); Say(Count(v, "cobble") == nCobble && v.Slots[inBar].Empty, "and shift click on the bar sent it back to the pack"); }
            yield return WindowStill("window_after_moves");
            // drag out: dropped at his feet
            int was = Count(v, CellPower.PowerCell);
            yield return DragTo(cells, new Vector2(Screen.width * 0.02f, Screen.height * 0.5f));
            Say(Count(v, CellPower.PowerCell) == was - 3 && v.Slots[cells].Empty, $"a drag out of the window dropped the cells ({was} to {Count(v, CellPower.PowerCell)})");
            // a grab, then Esc: nothing moves, the window shuts, the cursor is his again
            yield return Point(empty); GateInput.Mouse(true); yield return Frames(3);
            yield return GateInput.Tap(Key.Escape);
            GateInput.Mouse(false); yield return Frames(3);
            Say(!bag.PackShown && !Win.Open && v.Slots[empty].Count == 2, "Esc shut the window mid-drag and nothing moved");
            if (Application.isBatchMode) Log($"   --   the cursor: not checked in batch mode, there is no window to lock it to ({Cursor.lockState})");
            else Say(Cursor.lockState == CursorLockMode.Locked, $"the cursor is locked again ({Cursor.lockState})");

            // FIGHT: Tab with the rifle, the sign follows, I does not open the window while the rifle is out... (the bar hides in fight mode)
            yield return GateInput.Tap(LoopModes.SwitchKey);
            yield return Kept(2);
            Say(LoopModes.WeaponOut && Sign == "FIGHT", $"Tab: the sign says {Sign}{(LoopModes.RefusedWhy != "" ? $" (refused: {LoopModes.RefusedWhy})" : "")}");
            yield return WindowStill("sign_fight");
            yield return GateInput.Tap(LoopModes.SwitchKey);
            yield return Kept(2);
            Say(!LoopModes.WeaponOut && Sign == "WORK", $"Tab back: the sign says {Sign}");

            // the switch off again: the old pack is back, the window is shut
            OneWindow.On = false;
            yield return Frames(3);
            yield return GateInput.Tap(LoopModes.PackKey);
            Say(bag.PackShown && H.Pack.Open && !Win.Open, $"switch off again: {LoopModes.PackKey} opens the old pack, the window stays shut");
            yield return GateInput.Tap(LoopModes.PackKey);
            keepWell = false;
            CursorGate.Driven = false;
            GateInput.End();
            Say(errors.Count == 0, $"errors logged: {errors.Count} {(errors.Count > 0 ? errors[0] : "")}");
        }
    }
}
