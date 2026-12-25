using System.Collections;
using System.Linq;
using GE.Survival.Inventory;
using GE.Survival.Loop;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace GE.Survival.Hud.EditorTools
{
    // The world's rules behind the one pack screen, by real clicks on what is drawn: made by hand, moved, halved, dropped. Only where the pack is the world's (LoopInventory).
    public static partial class HudGate
    {
        static IEnumerator WorldClicks(string scene, GameHud hud)
        {
            var bag = Object.FindAnyObjectByType<LoopInventory>();
            if (!bag) yield break;
            var inv = bag.Inv;
            var craft = bag.GetComponent<LoopCraft>();
            var view = hud.Pack;
            int Used() => inv.Slots.Count(s => !s.Empty);
            int Of(string id) => System.Array.FindIndex(inv.Slots, s => !s.Empty && s.Id == id);
            int Free() => System.Array.FindLastIndex(inv.Slots, s => s.Empty);
            Say(inv.BarSlots == 10 && inv.PackSlots == 30, $"{scene}: {inv.BarSlots} places in the bar and {inv.PackSlots} in the pack (10 and 30)");
            if (craft)
            {
                int axes = inv.CountOf("axe");
                for (int i = 0; i < craft.settings.axeSticks; i++) inv.Add("stick", "gate stick");
                for (int i = 0; i < craft.settings.axeStones; i++) inv.Add("cobble", "gate stone");
                int sticks = inv.CountOf("stick");
                int stones = inv.CountOf("cobble");
                yield return Frames(3);
                yield return Click(view.HandRect(0).center, false);
                Say(inv.CountOf("axe") == axes + 1 && inv.CountOf("stick") == sticks - craft.settings.axeSticks && inv.CountOf("cobble") == stones - craft.settings.axeStones,
                    $"{scene}: a click on the axe makes one: axes {axes} to {inv.CountOf("axe")}, sticks {sticks} to {inv.CountOf("stick")}, stones {stones} to {inv.CountOf("cobble")}");
            }
            const string Kind = "scrap";
            for (int i = 0; i < 6; i++) inv.Add(Kind, "gate scrap");
            yield return Frames(3);
            int all = inv.Total;
            int was = inv.CountOf(Kind);
            int from = Of(Kind);
            int held = inv.Slots[from].Count;
            int to = Free();
            yield return Click(view.PlaceRect(from).center, false);
            yield return Click(view.PlaceRect(to).center, false);
            Say(inv.Slots[from].Empty && inv.Slots[to].Id == Kind && inv.Slots[to].Count == held && inv.Total == all, $"{scene}: two clicks move a stack of {held} from place {from + 1} to {to + 1}, {all} things before and {inv.Total} after");
            int part = Free();
            int half = (held + 1) / 2;
            yield return Click(view.PlaceRect(to).center, true);
            yield return Click(view.PlaceRect(part).center, false);
            Say(inv.Slots[part].Id == Kind && inv.Slots[part].Count == half && inv.Slots[to].Count == held - half && inv.Total == all, $"{scene}: the right button takes half: {inv.Slots[to].Count} stay and {inv.Slots[part].Count} move");
            int bundles = bag.Bundles.Count;
            yield return Click(view.PlaceRect(part).center, false);
            yield return Click(new Vector2(60f, 60f), false);
            Say(inv.Slots[part].Empty && inv.CountOf(Kind) == was - half && bag.Bundles.Count == bundles + 1, $"{scene}: a click outside drops the {half}: {inv.CountOf(Kind)} left, bundles on the ground {bundles} to {bag.Bundles.Count}, {Used()} places in use");
        }
        /// <summary>A click at a point of the screen, px from the top left as the pack gives them</summary>
        static IEnumerator Click(Vector2 at, bool right)
        {
            var mine = InputSystem.settings;
            var hadBack = mine.backgroundBehavior;
            var hadIn = mine.editorInputBehaviorInPlayMode;
            bool hadRun = Application.runInBackground;
            mine.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            mine.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            Application.runInBackground = true;
            // a mouse of its own: the real one on the desk may move meanwhile
            var ms = InputSystem.AddDevice<Mouse>();
            yield return Frames(2);
            int step = 0;
            var p = new Vector2(at.x, Screen.height - at.y);
            void InGame()
            {
                if (InputState.currentUpdateType != InputUpdateType.Dynamic) return;
                ms.MakeCurrent();
                step++;
                if (step == 2) InputSystem.QueueStateEvent(ms, new MouseState { position = p }.WithButton(right ? MouseButton.Right : MouseButton.Left));
                if (step == 5) InputSystem.QueueStateEvent(ms, new MouseState { position = p });
            }
            InputSystem.onAfterUpdate += InGame;
            yield return Frames(12);
            InputSystem.onAfterUpdate -= InGame;
            InputSystem.RemoveDevice(ms);
            Application.runInBackground = hadRun;
            mine.backgroundBehavior = hadBack;
            mine.editorInputBehaviorInPlayMode = hadIn;
        }
    }
}
