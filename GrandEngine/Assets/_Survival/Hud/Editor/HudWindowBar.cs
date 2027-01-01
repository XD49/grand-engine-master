using System.Collections;
using System.IO;
using System.Reflection;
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
    // PLAY-FIX-3 (the director, 31 Dec: "i cant organize my short cut"): he sets the order of the bar by the mouse, in the one window, in play.
    // The hammer on 9 and the axe on 10, as they come when they are made late. Laid by hand: the things. The mouse and the keys are the game's own.
    // The rows come from -mySwitches. A run without a screen has no cursor of its own: the lock is only printed here (PLAY-FIX-1 point 1 checks it).
    public static partial class HudGate
    {
        public static void WindowBar()
        {
            UnityEditor.AssetDatabase.LoadAssetAtPath<GE.Survival.Terrain.TerrainSettings>("Assets/_Survival/LoopScene/Settings/LoopTerrainSettings.asset").seed = 1;
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            System.Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            GateRun.Begin();
            mostS = 900;
            Begin("window_bar.txt", RunWindowBar());
        }

        static string BarNow(GE.Survival.Inventory.Inventory v) { var s = ""; for (int i = 0; i < v.BarSlots; i++) s += $"{(i > 0 ? " " : "")}{(i + 1) % 10}:{(v.Slots[i].Empty ? "-" : v.Slots[i].Id + (v.Slots[i].Count > 1 ? "x" + v.Slots[i].Count : ""))}"; return s; }
        static int PlaceOf(GE.Survival.Inventory.Inventory v, string id) { for (int i = 0; i < v.Size; i++) if (v.Slots[i].Id == id) return i; return -1; }

        // where a place is, asked inside the game's own frame: without a graphics card the check's side of the editor has another screen size
        sealed class GameSide : MonoBehaviour
        {
            public int Ask = -1; public Vector2 At, Screens;
            void LateUpdate() { Screens = new Vector2(Screen.width, Screen.height); if (Ask < 0 || !Win) return; At = MouseOn(Ask); Ask = -1; }
        }
        static GameSide gameSide;
        static IEnumerator Where(int place) { gameSide.Ask = place; while (gameSide.Ask >= 0) yield return null; }
        // the left button pressed on a place, the mouse moved in two steps, the button let go on the other
        static IEnumerator DragPlaces(int from, int to)
        {
            yield return Where(from); var a = gameSide.At; yield return Where(to); var b = gameSide.At;
            GateInput.At(a); yield return Frames(3); int under = Win.Pointed; GateInput.Mouse(true); yield return Frames(3); bool held = Win.Holding;
            GateInput.At(Vector2.Lerp(a, b, 0.5f)); yield return Frames(3); GateInput.At(b); yield return Frames(3); int over = Win.Pointed; GateInput.Mouse(false); yield return Frames(3);
            Log($"   --   dragged from place {from + 1} (mouse {a.x:0}, {a.y:0}; the window sees place {under + 1}, holds a stack {held}) to place {to + 1} (mouse {b.x:0}, {b.y:0}; sees place {over + 1})");
        }

        static IEnumerator RunWindowBar()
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
            var bag = Object.FindAnyObjectByType<LoopInventory>(); var v = bag.Inv; var hammer = Object.FindAnyObjectByType<GridBuild>(); var craft = Object.FindAnyObjectByType<LoopCraft>(); var patrol = CrashWatchPatrol.I;
            Say(OneWindow.On && LoopModes.Active && hammer && craft, $"seed {CrashWatchRig.I.T.Seed}, the play set is in: one window {OneWindow.On}, two modes {LoopModes.Active}, hammer {(bool)hammer}");
            if (!OneWindow.On || !hammer || !craft) yield break;

            v.Clear(); v.Selected = -1;
            var fill = new[] { "cobble", "flake", "scrap", "cloth", null, "bandage", "wire", "resin" };
            for (int i = 0; i < 8; i++) if (fill[i] != null) Lay(v, fill[i], 2, i);
            // one kindling on 5: a piece of wood that leaves its place while he holds it
            var piece = (WoodPiece)typeof(LoopInventory).GetMethod("Kindling", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(bag, null); string kind = LoopInventory.IdOf(piece);
            v.Add(kind, piece); if (PlaceOf(v, kind) != 4) v.Swap(PlaceOf(v, kind), 4);
            Lay(v, GridBuild.HammerId, 1, 8); Lay(v, "axe", 1, 9);
            gameSide = new GameObject("bar check").AddComponent<GameSide>(); yield return Frames(3);
            Log($"   --   the screen: {Screen.width} x {Screen.height} on the check's side, {gameSide.Screens.x:0} x {gameSide.Screens.y:0} in the game"); Log("   --   the bar laid: " + BarNow(v));
            Say(v.Slots[8].Id == GridBuild.HammerId && v.Slots[9].Id == "axe" && v.Slots[4].Id == kind && v.Slots[0].Id == "cobble", "the hammer on 9, the axe on 10, a kindling on 5, a stone on 1");

            yield return GateInput.Tap(LoopModes.PackKey); yield return Kept(0.5);
            Say(Win && Win.Open, $"{LoopModes.PackKey} opens the one window"); if (!Win || !Win.Open) yield break;
            yield return DragPlaces(8, 0); yield return Frames(3);
            Say(v.Slots[0].Id == GridBuild.HammerId && v.Slots[8].Id == "cobble" && v.Slots[8].Count == 2, $"hammer from 9 to 1, what was on 1 is on 9: {BarNow(v)}");
            Log($"   --   the cursor after the first drag: {Cursor.lockState}");
            int free = v.BarSlots + 7;
            yield return DragPlaces(9, free); yield return Frames(3);
            Say(v.Slots[9].Empty && v.Slots[free].Id == "axe", $"the axe out of the bar into the pack: {BarNow(v)}");
            yield return DragPlaces(free, 1); yield return Frames(3);
            Say(v.Slots[1].Id == "axe" && v.Slots[free].Id == "flake" && v.Slots[free].Count == 2, $"the axe back onto 2; what was on 2 went to the axe's pack place: {BarNow(v)}");
            Say(Win.Open && !v.Dragging, "the window is still open after three drags");
            if (SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null) yield return WindowStill("bar_set"); else Log("   --   no still: this run has no graphics card");
            string set = BarNow(v);
            yield return Shut(bag);

            // the keys, work mode
            yield return GateInput.Tap(Key.Digit1); yield return Kept(0.5); Say(hammer.HammerInHand, "key 1: the hammer in the hand");
            yield return GateInput.Tap(Key.Digit2); yield return Kept(0.5); Say(craft.AxeInHand && !hammer.HammerInHand, "key 2: the axe in the hand");

            // the wood of place 5 in his hand: a new thing does not take its place, it goes back there, and its place can be dragged
            yield return GateInput.Tap(Key.Digit5); yield return Kept(1);
            Say(bag.FromBar == piece && v.Slots[4].Empty, "key 5: the kindling in the hand, its place looks empty");
            // JOINT-16 (the Lead 1 Jan): with pack.pickups_to_pack on (PACK-FIRST-1) the claim is his rule: the first free pack place, the bar untouched
            string barWas = ""; for (int i = 0; i < v.BarSlots; i++) barWas += v.Slots[i].Id + v.Slots[i].Count + ";";
            int packFree = -1; for (int i = v.BarSlots; i < v.Size; i++) if (v.Slots[i].Empty) { packFree = i; break; }
            int got = v.Add("berries_probe", "berries_probe");
            string barNow = ""; for (int i = 0; i < v.BarSlots; i++) barNow += v.Slots[i].Id + v.Slots[i].Count + ";";
            if (v.PackFirst) Say(got == packFree && packFree >= v.BarSlots && barNow == barWas, $"pack first: a new thing goes to the first free pack place {packFree + 1}, the bar untouched: place {got + 1}, bar the same {barNow == barWas}");
            else Say(got == 9, $"a new thing goes to the empty place 10, not to the kindling's: place {got + 1}");
            if (got >= 0) v.TakeFrom(got);
            yield return GateInput.Tap(LoopModes.PackKey); yield return Kept(0.5);
            yield return DragPlaces(4, 9); yield return Kept(0.5);
            Say(v.Slots[9].Id == kind && v.Slots[9].Count == 1 && v.Slots[4].Empty && bag.FromBar == null, $"held in the hand and dragged from 5 to 10: {BarNow(v)}");
            yield return DragPlaces(9, 4); yield return Kept(1); yield return Shut(bag);
            yield return GateInput.Tap(Key.Digit1); yield return Kept(0.5);
            Say(BarNow(v) == set && hammer.HammerInHand, $"key 1: the kindling went back to its own place 5: {BarNow(v)}");

            // a save loaded in this play. The save holds the world and him, not the pack: the bar must stay as it is
            var save = Path.Combine(Path.GetTempPath(), "window_bar_check.sav");
            Log("   --   " + O.SaveDebug(save)); yield return Kept(1); Log("   --   " + O.LoadDebug(save)); yield return Kept(7); File.Delete(save);
            Say(BarNow(v) == set, $"saved and loaded in the same play: {BarNow(v)}");

            // fight mode: its keys are its own, the bar is not touched
            O.Move.Place(patrol.RifleAt + Vector3.up * 0.1f, 90f); yield return Kept(1); yield return GateInput.Tap(Key.F); if (!patrol.HasRifle) patrol.TakeRifle(); yield return Kept(1.5);
            Say(patrol.HasRifle && BarNow(v).StartsWith(set.Substring(0, set.LastIndexOf(' ') + 1)), $"he took the rifle; its magazine went to the empty place 10 or the pack and moved nothing on 1 to 9: {BarNow(v)}"); set = BarNow(v);
            yield return GateInput.Tap(LoopModes.SwitchKey); yield return Kept(2);
            Say(LoopModes.WeaponOut && LoopInventory.DigitsTaken && !BarShown, $"Tab: fight mode, the bar hides ({LoopModes.RefusedWhy})");
            foreach (var k in new[] { Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4 }) { int no = LoopModes.Refusals; yield return GateInput.Tap(k); yield return Kept(0.4); Say(LoopModes.WeaponOut && v.Selected < 0 && BarNow(v) == set, $"fight mode, {k}: nothing of the bar comes to the hand, the bar as it was{(LoopModes.Refusals > no ? $" (\"{LoopModes.RefusedWhy}\")" : "")}"); }
            yield return GateInput.Tap(LoopModes.SwitchKey); yield return Kept(2);
            Say(!LoopModes.WeaponOut && BarShown && BarNow(v) == set, $"Tab back: work mode, the same bar: {BarNow(v)}");

            keepWell = false; CursorGate.Driven = false; GateInput.End();
            Say(errors.Count == 0, $"errors logged: {errors.Count} {(errors.Count > 0 ? errors[0] : "")}");
        }
    }
}
