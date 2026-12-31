using System.Collections;
using GE.Survival.CrashWatch;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.FireScene;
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
    // PLAY-FIX-5 (the director, 31 Dec: "click to pickup and click again to drop on the cell"; "Clicking out side the window drops it"):
    // in the one window a click takes a thing onto the cursor and a second click puts it down; Esc, a right click or shutting put it back;
    // a click outside drops the stack at his feet and does nothing else; a click between places keeps it on the cursor; the old drag stays.
    // The mouse and the keys are the game's own (GateInput). Run with the switch file (-mySwitches).
    public static partial class HudGate
    {
        public static void ClickPick()
        {
            UnityEditor.AssetDatabase.LoadAssetAtPath<GE.Survival.Terrain.TerrainSettings>("Assets/_Survival/LoopScene/Settings/LoopTerrainSettings.asset").seed = 1;
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            System.Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            GateRun.Begin();
            mostS = 900;
            Begin("click_pick.txt", RunClickPick());
        }

        // a point asked inside the game's frame: a gap (on the window, no place) or a point outside the window and the bar
        sealed class ClickSide : MonoBehaviour
        {
            public bool Ask; public Vector2 Gap, Out; public bool HasGap, HasOut;
            void LateUpdate()
            {
                if (!Ask || !Win) return; Ask = false; HasGap = HasOut = false;
                for (float y = 40f; y < Screen.height - 40f && !(HasGap && HasOut); y += 6f)
                    for (float x = 20f; x < Screen.width - 20f && !(HasGap && HasOut); x += 6f)
                    {
                        int at = Win.At(new Vector2(x, y));
                        if (!HasGap && at == OneWindowView.OnWindow) { HasGap = true; Gap = new Vector2(x, Screen.height - y); }
                        if (!HasOut && at == OneWindowView.Outside && x < Screen.width * 0.15f) { HasOut = true; Out = new Vector2(x, Screen.height - y); }
                    }
            }
        }
        static ClickSide clickSide;
        static IEnumerator Points() { clickSide.Ask = true; while (clickSide.Ask) yield return null; }
        // press and let go at one point, the game's own mouse
        static IEnumerator ClickPoint(Vector2 at) { GateInput.At(at); yield return Frames(3); GateInput.Mouse(true); yield return Frames(3); GateInput.Mouse(false); yield return Frames(3); }
        static IEnumerator ClickPlace(int place) { yield return Where(place); yield return ClickPoint(gameSide.At); }
        static IEnumerator RightAt(Vector2 at) { GateInput.At(at); yield return Frames(3); GateInput.Right(true); yield return Frames(3); GateInput.Right(false); yield return Frames(3); }
        static int CountAll(GE.Survival.Inventory.Inventory v, string id) { int n = 0; for (int i = 0; i < v.Size; i++) if (v.Slots[i].Id == id) n += v.Slots[i].Count; return n; }

        static IEnumerator RunClickPick()
        {
            yield return Play(true);
            if (errors.Count > 0) { Log($"   --   {errors.Count} error(s) logged by the editor before the play began, not counted: {errors[0]}"); errors.Clear(); }
            yield return Until(() =>
            {
                O = Object.FindAnyObjectByType<OneRig>(); Wood = Object.FindAnyObjectByType<WoodFireRig>(); H = Object.FindAnyObjectByType<GameHud>(); Cold = Object.FindAnyObjectByType<ColdBody>();
                return O && O.Ready && Wood && Wood.Ready && H && H.Pack && WorldPlayer.I && CrashWatchPatrol.I && CrashWatchRig.I && CrashWatchRig.I.HullNightLaid;
            }, 400);
            while (CrashWatchRestart.BlackUp) yield return null;
            GateInput.Begin(); CursorGate.Driven = Application.isBatchMode;
            yield return Wait(8); yield return GateInput.Click(); keepWell = true;
            foreach (var l in Object.FindObjectsByType<GE.Survival.Swarm.SwarmLife>(FindObjectsSortMode.None)) l.enabled = false;
            foreach (var d in Object.FindObjectsByType<CrashWatchDeath>(FindObjectsSortMode.None)) d.enabled = false;
            var bag = Object.FindAnyObjectByType<LoopInventory>(); var v = bag.Inv; var hammer = Object.FindAnyObjectByType<GridBuild>();
            var gun = Object.FindAnyObjectByType<GE.Survival.Loop.GunPlay.LoopGun>(); var axe = Object.FindAnyObjectByType<WoodAxe>();
            Say(OneWindow.On && hammer, $"seed {CrashWatchRig.I.T.Seed}, the play set is in: one window {OneWindow.On}, hammer {(bool)hammer}");
            if (!OneWindow.On || !hammer) yield break;

            v.Clear(); v.Selected = -1;
            Lay(v, "cobble", 2, 0); Lay(v, GridBuild.HammerId, 1, 8); Lay(v, "axe", 1, 9);
            int pk = v.BarSlots + 2, pk2 = v.BarSlots + 5; Lay(v, "scrap", 3, pk); Lay(v, "cloth", 2, pk2);
            gameSide = new GameObject("bar check").AddComponent<GameSide>(); clickSide = gameSide.gameObject.AddComponent<ClickSide>(); yield return Frames(3);
            Log("   --   laid: " + BarNow(v) + $"; pack place {pk - v.BarSlots + 1}: scrap x3, place {pk2 - v.BarSlots + 1}: cloth x2");

            yield return GateInput.Tap(LoopModes.PackKey); yield return Kept(0.5);
            Say(Win && Win.Open, $"{LoopModes.PackKey} opens the one window"); if (!Win || !Win.Open) yield break;
            yield return Points(); Log($"   --   a gap on the window at ({clickSide.Gap.x:0}, {clickSide.Gap.y:0}) found {clickSide.HasGap}; a point outside at ({clickSide.Out.x:0}, {clickSide.Out.y:0}) found {clickSide.HasOut}");

            // 1. hammer in bar 9, click; click bar 1: swapped
            yield return ClickPlace(8); Say(Win.OnCursor && v.Slots[8].Id == GridBuild.HammerId, "a click on the hammer (bar 9): it rides the cursor, nothing moved yet");
            yield return ClickPlace(0); Say(!Win.Holding && v.Slots[0].Id == GridBuild.HammerId && v.Slots[8].Id == "cobble" && v.Slots[8].Count == 2, $"a click on bar 1: swapped: {BarNow(v)}");
            Say(Cursor.lockState != CursorLockMode.Locked || Application.isBatchMode, $"the mouse is free (cursor {Cursor.lockState}, held by the screen {CursorGate.ScreenHeld})");

            // 2. a pack thing, Esc: back in its cell
            yield return ClickPlace(pk); Say(Win.OnCursor, "a click on the scrap in the pack: on the cursor");
            yield return GateInput.Tap(Key.Escape); yield return Kept(0.4);
            Say(!bag.PackShown && v.Slots[pk].Id == "scrap" && v.Slots[pk].Count == 3 && CountAll(v, "scrap") == 3, "Esc: the window shuts, the scrap back in its cell, three, not one more");
            yield return GateInput.Tap(LoopModes.PackKey); yield return Kept(0.5); Say(Win.Open && !Win.Holding, "opened again: nothing on the cursor");

            // 3. each way of closing with a thing on the cursor
            yield return ClickPlace(pk); yield return RightAt(gameSide.At); Say(Win.Open && !Win.Holding && v.Slots[pk].Count == 3, "right click: back in its cell, the window stays open");
            yield return ClickPlace(pk); yield return GateInput.Tap(LoopModes.PackKey); yield return Kept(0.4);
            Say(!bag.PackShown && !Win.Holding && v.Slots[pk].Count == 3 && CountAll(v, "scrap") == 3, $"{LoopModes.PackKey} shuts it: back in its cell");
            yield return GateInput.Tap(LoopModes.PackKey); yield return Kept(0.5);
            yield return ClickPlace(pk); Win.Flash(); yield return Kept(0.3);
            Say(Win.Open && Win.OnCursor && CountAll(v, "scrap") == 3, "a bite's flash: the window stays open, the scrap stays on the cursor, not doubled");
            var gone = Moves.Take(v, pk, 3, out _); yield return Frames(3); // as a craft that wants the whole stack
            Say(!Win.Holding && CountAll(v, "scrap") == 0 && gone.Count == 3, "the stack taken by a make while on the cursor: the cursor lets go, nothing comes back from nowhere");
            Lay(v, "scrap", 3, pk); yield return Frames(3);
            bag.PackShown = false; yield return Kept(0.3); Say(!Win.Open && !Win.Holding && v.Slots[pk].Count == 3, "shut by the game (death, a save's load, any close): nothing on the cursor, nothing moved");
            yield return GateInput.Tap(LoopModes.PackKey); yield return Kept(0.5);

            // 4. a click between places keeps it on the cursor
            if (clickSide.HasGap) { yield return ClickPlace(pk2); yield return ClickPoint(clickSide.Gap); Say(Win.OnCursor && v.Slots[pk2].Count == 2, "a click between places in the window: the cloth stays on the cursor"); yield return RightAt(clickSide.Gap); }
            else Say(false, "no gap found on the window");

            // 5. a click outside drops the whole stack at his feet, and does nothing else
            if (clickSide.HasOut)
            {
                bag.Select(0); yield return Kept(0.5); // the hammer in his hand: a click that reached the game would build or lock the mouse
                int caps = CursorGate.Captures, shots = gun ? gun.Shots + gun.Swings : 0, swings = axe ? axe.SwingsAll : 0, slabs = hammer.Slabs.Count;
                yield return ClickPlace(pk2); yield return ClickPoint(clickSide.Out); yield return Kept(0.5);
                Say(CountAll(v, "cloth") == 0 && !Win.Holding, "a click outside the window: the cloth (both) dropped at his feet");
                Say(bag.PackShown && Win.Open && CursorGate.Captures == caps && (gun ? gun.Shots + gun.Swings : 0) == shots && (axe ? axe.SwingsAll : 0) == swings && hammer.Slabs.Count == slabs,
                    $"that click did nothing else: the window open, no mouse lock (captures {CursorGate.Captures - caps}), no shot or swing, nothing built");
            }
            else Say(false, "no point outside the window found");

            // 6. the old drag still works
            int free = v.BarSlots + 9;
            yield return DragPlaces(pk, free); yield return Frames(3);
            Say(v.Slots[free].Id == "scrap" && v.Slots[pk].Empty && !Win.Holding, "hold and drag: the scrap moved, as before");
            Say(Win.Open && !v.Dragging, "the window still open, nothing held");
            yield return Shut(bag);
            keepWell = false; CursorGate.Driven = false; GateInput.End();
            yield return Play(false);
        }
    }
}
