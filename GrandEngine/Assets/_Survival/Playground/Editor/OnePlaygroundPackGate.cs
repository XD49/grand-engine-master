using System.Collections;
using System.Linq;
using GE.Survival.Fire;
using GE.Survival.Loop;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Playground.EditorTools
{
    // PACK-GATE-1 (office, 12-27): PlaygroundPackGate retargeted to the one playground's pack: the world's (LoopInventory, drawn by WorldHud),
    // now that the playground's own pack stands down. Headless: -batchmode -nographics -executeMethod GE.Survival.Playground.EditorTools.OnePlaygroundProbe.Pack
    // (no -quit). Writes reports/office/one-playground-1/pack_gate.txt. Keys are real taps through the input system; what is set by code says
    // FORCED. The clicks on the pack's places, and where things are drawn, need drawing: they are not here (the list is in the report, section 9).
    // The playground's own pack (PG_BARE=1) keeps its old gate, FreeClimbGate.Pack, in a window.
    public static partial class OnePlaygroundProbe
    {
        public static void Pack() { outFile = OutDir + "/pack_gate.txt"; title = "PACK GATE (one playground)"; Begin(BodyPack()); }

        static IEnumerator BodyPack()
        {
            yield return Up("PACK-GATE-1: the one playground's pack (the world's), headless");
            var bag = Object.FindAnyObjectByType<LoopInventory>(); var old = H.GetComponent<PlaygroundPack>(); var world = Object.FindAnyObjectByType<PlaygroundWorld>();
            var I = bag ? bag.Inv : null; var cam = Camera.main;
            Log("== the one pack ==");
            // old 472 + 700: on when new / stood down for the world's pack
            Check(Object.FindObjectsByType<LoopInventory>(FindObjectsSortMode.None).Length == 1 && bag && bag.Ready && I != null, $"one world pack, ready ({I?.BarSlots} on the bar, {I?.Size} places)");
            Check(old && !old.On && !old.View.IsVisible, $"the playground's own pack is there but stood down and not drawn (on {(old ? old.On : false)}, drawn {(old ? old.View.IsVisible : false)})");
            Check(GE.Survival.Core.OldHud.Off, "the one HUD draws it (OldHud off: the world pack's own canvas stays off)");
            Check(I != null && I.Selected == -1 && !bag.PackShown, $"closed, hands empty at the start (place {I?.Selected}, {I?.Total} things in it)");
            if (I == null || !world || world.Rig == null) { Check(false, $"no pack ({I != null}) or no playground world ({world != null}): the rest cannot run"); yield break; }

            Log("== the bar keys (the test panel off) ==");
            int lane0 = H.LaneAt;
            FreeClimbKeys.Tap(Key.Digit1); yield return Frames(15);
            Check(I.Selected == 0 && H.LaneAt == lane0, $"1 picks the bar's first place, no lane jump (place {I.Selected}, lane {lane0} -> {H.LaneAt})"); // old 482
            FreeClimbKeys.Tap(Key.Digit1); yield return Frames(15);
            Check(I.Selected == -1, $"1 again: hands empty (place {I.Selected})"); // old 484
            FreeClimbKeys.Tap(Key.F12); yield return Frames(10);
            FreeClimbKeys.Tap(Key.Digit6); yield return Frames(15);
            Check(H.LaneAt == lane0 && I.Selected == 5, $"the test panel on (F12): 6 is still the bar's sixth place, no lane jump (lanes are [ ] and Home) (place {I.Selected}, lane {lane0} -> {H.LaneAt})"); // old 487, by design the other way now
            FreeClimbKeys.Tap(Key.Digit6); yield return Frames(15); FreeClimbKeys.Tap(Key.F12); yield return Frames(10);

            Log("== Tab ==");
            var at = H.Player.transform.position;
            FreeClimbKeys.Move(0f, 1f); yield return Frames(40);
            float walked = Flat(H.Player.transform.position - at);
            FreeClimbKeys.Tap(Key.Tab); yield return Frames(10);
            var at2 = H.Player.transform.position; yield return Frames(40);
            float moved = Flat(H.Player.transform.position - at2);
            Check(bag.PackShown && Cursor.lockState != CursorLockMode.Locked, $"Tab opens it and frees the mouse (open {bag.PackShown}, cursor {Cursor.lockState})"); // old 509
            Mark(walked > 0.5f && moved < 0.05f, $"W still held with it open: he stands (walked {walked:0.00} m before, moved {moved:0.000} m since)", "the world's pack does not stop the walk keys; the old pack did"); // old 510
            FreeClimbKeys.Tap(Key.Tab); yield return Frames(10);
            var at3 = H.Player.transform.position; yield return Frames(40);
            float on = Flat(H.Player.transform.position - at3);
            FreeClimbKeys.Move(0f, 0f); yield return Frames(10);
            Check(!bag.PackShown && on > 0.5f, $"Tab closes it and he walks on ({on:0.00} m)"); // old 514
            FreeClimbKeys.Tap(Key.Tab); yield return Frames(10); FreeClimbKeys.Tap(Key.Escape); yield return Frames(10);
            Mark(!bag.PackShown, $"Esc closes it too (open {bag.PackShown})", "the world's pack closes by Tab only; the old pack took Esc too"); // old 518
            if (bag.PackShown) { FreeClimbKeys.Tap(Key.Tab); yield return Frames(10); }

            Log("== take, hand, put down (the take by code: F takes what the crosshair is on, and aiming at a pile is not done here) ==");
            int sticksAll() => I.CountOf("stick") + world.Rig.W.Pieces.Count(p => p.Kind == "stick");
            int all0 = sticksAll(), in0 = I.CountOf("stick");
            var stick = world.Rig.W.Pieces.Where(p => p.Kind == "stick" && !p.Held && !p.Carried).OrderBy(p => Flat(p.Mid - H.Player.transform.position)).FirstOrDefault();
            if (stick == null) { Check(false, "no stick lies in the playground to take"); yield break; }
            bool took = bag.Store(stick); yield return Frames(5);
            Check(took && I.CountOf("stick") == in0 + 1 && sticksAll() == all0, $"a stick into the pack (FORCED: Store by code): {I.CountOf("stick")} in it, none lost or doubled ({sticksAll()} of {all0}) '{bag.LastSay}'"); // old 528 + 110
            int place = Enumerable.Range(0, I.BarSlots).FirstOrDefault(i => I.Slots[i].Id == "stick");
            FreeClimbKeys.Tap(Key.Digit1 + place); yield return Frames(30);
            Check(I.Selected == place && bag.FromBar != null, $"its bar key ({place + 1}) puts it in his hand (place {I.Selected}, in the hand {(bag.FromBar != null ? bag.FromBar.Kind : "nothing")})");
            int lie0 = world.Rig.W.Pieces.Count(p => p.Kind == "stick" && !p.Held && !p.Carried);
            FreeClimbKeys.Tap(Key.Q); yield return Frames(40);
            int lie1 = world.Rig.W.Pieces.Count(p => p.Kind == "stick" && !p.Held && !p.Carried);
            Check(I.CountOf("stick") == in0 && lie1 == lie0 + 1 && sticksAll() == all0, $"Q puts it down: {I.CountOf("stick")} in the pack, {lie1} lying (was {lie0}), none lost or doubled ({sticksAll()} of {all0}) '{bag.LastSay}'"); // old 577 + 110
            if (I.Selected >= 0) { FreeClimbKeys.Tap(Key.Digit1 + I.Selected); yield return Frames(15); }

            Log("== moving things in the pack (the clicks by code: a real click needs the pack drawn) ==");
            stick = world.Rig.W.Pieces.Where(p => p.Kind == "stick" && !p.Held && !p.Carried).OrderBy(p => Flat(p.Mid - H.Player.transform.position)).FirstOrDefault();
            if (stick != null && bag.Store(stick))
            {
                int from = Enumerable.Range(0, I.Size).First(i => I.Slots[i].Id == "stick"), to = Enumerable.Range(I.BarSlots, I.Size - I.BarSlots).First(i => I.Slots[i].Empty);
                FreeClimbKeys.Tap(Key.Tab); yield return Frames(10);
                bag.Click(from); yield return Frames(3); bag.Click(to); yield return Frames(5);
                Check(I.Slots[to].Id == "stick" && I.Slots[from].Empty, $"a click on its place, a click on an empty one: it moves (FORCED: Click by code) ({from + 1} -> {to + 1})"); // old 549-554, 'a click moves'
                FreeClimbKeys.Tap(Key.Tab); yield return Frames(10);
            }
            else Check(false, "no second stick to move");
        }

        static float Flat(Vector3 v) { v.y = 0f; return v.magnitude; }
    }
}
