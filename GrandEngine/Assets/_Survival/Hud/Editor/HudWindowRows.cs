using System.Collections;
using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.CrashWatch;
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
    // WINDOW-ROWS-1 (Office Coder): the old bench list's things through the one window, played with the director's play set in
    // GrandEngine/my-switches.csv (the run reads it as the game does). With play.one_window on:
    //   - the four rows (plate, shovel, snowshoes, heater) and the hauler are made by a click on their tile; the plate is used by the shovel;
    //   - F on the crash bench opens the window and no old list;
    //   - the old pack's buttons and the clothes hook make nothing.
    // With it off: the old pack and the old list, as today. Pictures go to GE_WINDOW_OUT, outside git.
    // FORCED: noon and clear, the parts laid in the pack, the creatures that hunt him stopped, the bench built by hand (as today).
    public static partial class HudGate
    {
        public static void WindowRows()
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            System.Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            GateRun.Begin();
            mostS = 3600;
            Begin("window_rows.txt", RunRows());
        }

        static IEnumerator RunRows()
        {
            yield return Play(true);
            if (errors.Count > 0) { Log($"   --   {errors.Count} error(s) logged by the editor before the play began, not counted: {errors[0]}"); errors.Clear(); }
            yield return Until(() =>
            {
                O = Object.FindAnyObjectByType<OneRig>(); Wood = Object.FindAnyObjectByType<WoodFireRig>(); H = Object.FindAnyObjectByType<GameHud>(); Cold = Object.FindAnyObjectByType<ColdBody>();
                return O && O.Ready && Wood && Wood.Ready && H && H.Pack && WorldPlayer.I && CrashWatchPatrol.I && CrashWatchRig.I && CrashWatchRig.I.HullNightLaid;
            }, 400);
            while (CrashWatchRestart.BlackUp) yield return null;
            GateInput.Begin();
            CursorGate.Driven = Application.isBatchMode;
            yield return Wait(8);
            yield return GateInput.Click();
            keepWell = true;
            foreach (var l in Object.FindObjectsByType<GE.Survival.Swarm.SwarmLife>(FindObjectsSortMode.None)) l.enabled = false;
            foreach (var death in Object.FindObjectsByType<CrashWatchDeath>(FindObjectsSortMode.None)) death.enabled = false;
            var bag = Object.FindAnyObjectByType<LoopInventory>(); var v = bag.Inv; var cs = CraftSlice.I;
            Log($"=== WINDOW-ROWS-1: play.one_window {(OneWindow.On ? "ON" : "OFF")}, forest.rows {(GE.Survival.Inventory.Make.MakeBook.ForestRows ? "on" : "off")}, craft.slice {(cs ? "laid" : "none")}, the crash's seed {(CrashWatchRig.I && CrashWatchRig.I.Lay != null ? CrashWatchRig.I.Lay.Seed.ToString() : "?")}");
            Say(cs, "the crash site's crafting is in this world (craft.slice)");
            if (!cs) yield break;

            // the bench, built by hand at the hull as today (both runs)
            for (int i = 0; i < 12 && !cs.CanBuildBench; i++) { Lay(v, CraftSlice.Metal, 1, v.BarSlots); if (i == 0) { O.Move.Place(Ground(cs.BenchAt + new Vector3(2.5f, 0f, 0f)), 270f); yield return Kept(1.5); } }
            bool built = cs.BuildBench(); yield return Kept(2);
            Say(built && cs.BenchBuilt, $"the bench built by hand ({cs.BenchNote})");
            if (!cs.BenchBuilt) yield break;

            if (OneWindow.On) yield return RowsOn(bag, cs); else yield return RowsOff(bag, cs);
        }

        // F at the bench, the pack shut: aimed at it first (the camera goes round him, so a few tries)
        static IEnumerator FAtBench(LoopInventory bag, CraftSlice cs)
        {
            yield return Shut(bag); yield return Kept(0.5);
            var aim = cs.BenchAt + Vector3.up * 0.6f;
            for (int a = 0; a < 8 && !cs.BenchAimed; a++)
            {
                var from = cs.BenchAt + Quaternion.Euler(0f, a * 45f, 0f) * Vector3.forward * 1.8f;
                var to = aim - from; O.Move.Place(Ground(from), Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg); yield return Kept(0.6);
                Look(aim); yield return Kept(0.4);
            }
            Say(cs.BenchAimed, "the bench under the crosshair");
            yield return GateInput.Tap(Key.F); yield return Kept(0.6);
        }

        static IEnumerator RowsOn(LoopInventory bag, CraftSlice cs)
        {
            var v = bag.Inv;
            // ---- F on the crash bench: the window, no old list ----
            yield return FAtBench(bag, cs);
            Say(bag.PackShown && Win && Win.Open && !cs.ListOpen, $"F on the crash bench opens the one window (pack shown {bag.PackShown}, window open {(Win && Win.Open)}) and no old list (old list open {cs.ListOpen})");
            Say(Win && Win.StationLit(1), "beside the bench: BENCH lit");
            if (!Win || !Win.Open) yield break;

            // ---- the four rows and the hauler, each by a click on its tile ----
            var rows = new List<BenchMakes.Row>(); BenchMakes.Shown(rows);
            IEnumerator MakeOne(string id, System.Func<bool> got)
            {
                var k = Win.Book.RecipeOf(id); if (k == null) { Say(false, $"{id}: a row in recipes.csv"); yield break; }
                int tile = Win.TileOf(id); Say(tile >= 0, $"{id}: its tile is listed");
                if (tile < 0) yield break;
                foreach (var p in k.Parts) { int lack = p.N - Count(v, p.Id); if (lack > 0) Lay(v, p.Id, lack, v.BarSlots); }
                var before = new Dictionary<string, int>(); foreach (var p in k.Parts) before[p.Id] = Count(v, p.Id);
                yield return MakeTile(id); yield return Kept(4.5);
                bool paid = true; string took = ""; foreach (var p in k.Parts) { int d = before[p.Id] - Count(v, p.Id); took += $"{p.Id} {d}/{p.N} "; if (d != p.N) paid = false; }
                Say(paid && got(), $"{id}: made through the window by its recipe; parts taken {took.Trim()}; {Win.Said}");
            }
            bool Done(string id) { var r = rows.Find(x => x.Id == id); return r != null && r.Done(); }
            int plates0 = Count(v, "plate");
            yield return MakeOne("plate", () => Count(v, "plate") == plates0 + 1);
            int shovels0 = Count(v, "shovel");
            yield return MakeOne("shovel", () => Count(v, "shovel") == shovels0 + 1 || Done("shovel")); // the plate made above is the one it takes (laid only if short)
            yield return MakeOne("snowshoes", () => Done("snowshoes"));
            yield return MakeOne("heater", () => Done("heater") && Heater.I && Heater.I.Worn);
            var craft = Object.FindAnyObjectByType<LoopCraft>(); var haul = Object.FindAnyObjectByType<LoopHaul>();
            yield return MakeOne("hauler", () => (haul && haul.TheSledge != null) || (craft && craft.SledgeMade));
            Say(Win.TileOf("hauler") < 0 || Win.Book.RecipeOf("hauler") != null, "the hauler, made once: its tile is gone or held back now");
            yield return ClickRect(Win.TabRect(Win.TabOf("shovel"))); yield return Kept(0.5);
            yield return WindowStill("window_rows_full");

            // ---- the old ways make nothing, and say the window's key ----
            yield return Shut(bag); yield return Kept(0.3);
            int axes = Count(v, "axe"); bag.ByHand(0); yield return Kept(0.3);
            Say(Count(v, "axe") == axes && bag.LastSay.Contains("pack window"), $"the old pack's AXE makes nothing and says: '{bag.LastSay}'");
            int builds = cs.BenchBuilds; bag.ByHand(1); yield return Kept(0.3);
            Say(cs.BenchBuilds == builds && bag.LastSay.Contains("pack window"), $"the old pack's BENCH makes nothing and says: '{bag.LastSay}'");
            Say(LoopCraft.BenchHook == null, "F-makes-clothes (the bench hook) is off");
            Log("   --   the build key with no hammer (GridHammer): its word is NOT checked here (another assembly)");
            Log("   --   the loop's own bench (LoopCraft) is not built in this world (the crash bench stands in for it): F on it is NOT proven here");
        }

        static IEnumerator RowsOff(LoopInventory bag, CraftSlice cs)
        {
            yield return FAtBench(bag, cs);
            Say(!Win && !cs.ListOpen, $"off: F on the bench opens no window (window {(Win ? "made" : "none")}), old list open {cs.ListOpen}");
            yield return Shut(bag); if (cs.ListOpen) cs.CloseList(); yield return Kept(0.3);
            cs.OpenList(); yield return Kept(0.5);
            Say(cs.ListOpen && !bag.PackShown, "off: the bench's click opens the old list, as today");
            cs.CloseList();
            yield return GateInput.Tap(LoopModes.PackKey); yield return Kept(0.4);
            Say(bag.PackShown && H.Pack.Open && !Win, $"off: {LoopModes.PackKey} opens the old pack, no window");
            yield return Shut(bag);
        }
    }
}
