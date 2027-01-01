using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.CrashWatch;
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
    // OLD-SAVE-1, run 3 (candidate only): the trunk's save (run 1, HudOldSave.cs) loaded by the candidate with his new rows
    // (-mySwitches play-set-joint16-last.csv). The start asks, C answers "continue", as he will meet it. The claims are against what the
    // OLD game itself gave back from the same file (run 2): a thing the old game never kept (it had no carried part, no box part, no
    // searched part) cannot come back and is said, not claimed. Everything the old game kept must come back the same, nothing may lie in
    // or under the ground that did not, and a second save and load here keeps it.
    public static partial class HudGate
    {
        public static void OldSaveRead()
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            System.Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            System.Environment.SetEnvironmentVariable("GE_START_SAVE", OldSav); // the start's question reads the trunk's save, never a real last save of this PC
            GateRun.Begin();
            mostS = 1500;
            Begin("old_save_read.txt", OldSaveRunRead());
        }

        static IEnumerator OldSaveRunRead()
        {
            yield return Play(true);
            if (errors.Count > 0) { Log($"   --   {errors.Count} error(s) logged by the editor before the play began, not counted: {errors[0]}"); errors.Clear(); }
            Say(File.Exists(OldSav) && OldPoints() && File.Exists(Path.Combine(OldDir, "trunk_read.txt")), $"the trunk's save and what the trunk read from it are there ({(File.Exists(OldSav) ? new FileInfo(OldSav).Length / 1024 : 0)} KB)");
            if (!File.Exists(OldSav) || !OldPoints() || !File.Exists(Path.Combine(OldDir, "trunk_read.txt"))) yield break;
            // ---- the question, answered with his key ----
            int err0 = errors.Count;
            float t1 = Time.realtimeSinceStartup + 600f; while (Time.realtimeSinceStartup < t1 && !GE.Survival.Hud.World.StartAsk.Holding) yield return null;
            Say(GE.Survival.Hud.World.StartAsk.Asking, "the start asks \"continue the last save\" or \"new world\" (the last save is the trunk's)"); if (!GE.Survival.Hud.World.StartAsk.Asking) yield break;
            GateInput.Begin(); yield return GateInput.Tap(Key.C);
            t1 = Time.realtimeSinceStartup + 120f; while (Time.realtimeSinceStartup < t1 && GE.Survival.Hud.World.StartAsk.Said == "") yield return null;
            string said = GE.Survival.Hud.World.StartAsk.Said;
            Say(GE.Survival.Hud.World.StartAsk.Answer == 1 && said.StartsWith("loaded"), $"answered \"continue\" with C: the game said \"{said}\"");
            yield return OldSaveUp();
            var bag = Object.FindAnyObjectByType<LoopInventory>();
            Say(SaveParts.On && GridBuild.FrameOn && OneWindow.On, $"his new rows are read: save.carried {SaveParts.On}, grid.frame {GridBuild.FrameOn}, play.one_window {OneWindow.On}");
            yield return Until(() => CraftSlice.I && CraftSlice.I.BenchBuilt, 60); yield return Kept(3);
            Say(errors.Count == err0, $"no error or exception from the load to now ({errors.Count - err0}{(errors.Count > err0 ? ": " + errors[err0] : "")})");
            Say(SaveParts.Failed == 0, $"the old save has no carried part (the trunk never wrote one): {SaveParts.Read} blocks read, {SaveParts.Failed} failed ('{SaveParts.LastWhy}')");

            // ---- what he carried, built and stored: every line the old game kept is here the same ----
            var written = new List<string>(File.ReadAllLines(Path.Combine(OldDir, "written.txt")));
            var trunk = new List<string>(File.ReadAllLines(Path.Combine(OldDir, "trunk_read.txt")));
            var got = OldLines(bag); int kept = 0, lost = 0, never = 0;
            foreach (var s in written)
            {
                if (!trunk.Contains(s)) { never++; Log($"   --   the old game itself does not keep \"{s}\": not claimed"); continue; }
                if (got.Contains(s)) kept++; else { lost++; Say(false, $"the old game keeps \"{s}\", the candidate lost it"); }
            }
            foreach (var s in got) if (!written.Contains(s)) Log($"   --   here and not in the save: \"{s}\"{(s.StartsWith("carried:") ? " (his rows' start)" : "")}");
            Say(lost == 0 && kept >= 1, $"everything the old game keeps from that save is here the same: {kept} lines kept, {lost} lost; {never} lines the old game itself never keeps (said above)");

            // ---- the wood: every piece the old game gave back lies here at the same place; the fire still burns ----
            var trunkWood = OldWoodRead("trunk_read_wood.txt"); var wood = OldWoodNear(); var miss = new List<string>();
            int missing = OldWoodMissing(trunkWood, wood, miss, 3f);
            Say(missing == 0, $"every piece of wood the old game gave back within {OldNearM:0} m lies here at the same place (5 cm): {trunkWood.Count(w => new Vector2(w.Mid.x - oldFire.x, w.Mid.z - oldFire.z).magnitude >= 3f)} pieces, {missing} missing{(miss.Count > 0 ? ": " + string.Join("; ", miss) : "")}");
            { var extra = new List<string>(); OldWoodMissing(wood, trunkWood, extra, 3f); if (extra.Count > 0) Log($"   --   wood here that the old game did not have (his new rows lay more): {string.Join("; ", extra)}"); }
            int burnTrunk = OldBurning(trunkWood), burn = OldBurning(wood);
            Say(burnTrunk == 0 || burn > 0, $"the fire: {burnTrunk} pieces burned at it after the old game's load, {burn} burn here");
            // ---- nothing new in or under the ground ----
            var under = new List<string>();
            foreach (var w in wood) if (w.Under && !trunkWood.Any(t => t.Under && t.Kind == w.Kind && new Vector2(t.Mid.x - w.Mid.x, t.Mid.z - w.Mid.z).magnitude <= 0.05f))
                under.Add($"{w.Kind} at {w.Mid.x:0.00}, {w.Mid.y:0.00}, {w.Mid.z:0.00}, {O.Valley.Ground.SurfaceHeight(w.Mid.x, w.Mid.z) - w.Mid.y:0.00} m under");
            Say(under.Count == 0, $"nothing new lies under the ground within {OldNearM:0} m (its middle {OldUnderM * 100f:0} cm or more below the surface): {under.Count}{(under.Count > 0 ? ": " + string.Join("; ", under.Take(8)) : "")}");

            // ---- his first minute (the Lead 1 Jan): the pack and the box after an old save are usable, a thing put in each is there after
            // the candidate's own save and load (the box the old game kept, or, as the old game keeps none, a new one he builds) ----
            var bx = StorageBoxes.I.All.OrderBy(b => (b.At - oldAt).sqrMagnitude).FirstOrDefault(); bool built = bx == null || (bx.At - oldAt).magnitude > 10f;
            if (built) bx = StorageBoxes.I.Build(Ground(oldAt + new Vector3(0f, 0f, -2.2f)), 0f);
            Vector3 bxAt = bx.At; int p0 = Count(bag.Inv, "scrap"), b0 = Count(bx.Inside, "scrap");
            bag.Inv.Add("scrap", "scrap"); bx.Inside.Add("scrap", "scrap"); yield return Kept(1);
            int p1 = Count(bag.Inv, "scrap"), b1 = Count(bx.Inside, "scrap");
            // ---- a second save and load here keeps it ----
            {
                string two = Path.Combine(OldDir, "candidate_twice.sav"); var before = OldLines(bag); var wood0 = OldWoodNear(); int err1 = errors.Count; string said2 = "";
                for (int k = 0; k < 2; k++) { said2 += O.SaveDebug(two).Split(':')[0] + ", "; said2 += O.LoadDebug(two) + (k == 0 ? "; " : ""); yield return Kept(2); }
                var after = OldLines(bag); var wood1 = OldWoodNear(); var m1 = new List<string>(); var m2 = new List<string>();
                int moved = before.Count(s => !after.Contains(s)) + after.Count(s => !before.Contains(s));
                int gone = OldWoodMissing(wood0, wood1, m1, 3f), added = OldWoodMissing(wood1, wood0, m2, 3f), under1 = wood1.Count(x => x.Under) - wood0.Count(x => x.Under);
                Say(moved == 0 && gone == 0 && added == 0 && under1 <= 0 && errors.Count == err1, $"saved and loaded twice here ({said2}): {moved} lines changed, {gone} pieces of wood gone, {added} new, {under1} more under the ground, {errors.Count - err1} errors{(m1.Count + m2.Count > 0 ? ": " + string.Join("; ", m1.Concat(m2)) : "")}");
            }
            {
                var bx2 = StorageBoxes.I.All.OrderBy(b => (b.At - bxAt).sqrMagnitude).FirstOrDefault(); int p2 = Count(bag.Inv, "scrap"), b2 = bx2 != null && (bx2.At - bxAt).magnitude < 0.2f ? Count(bx2.Inside, "scrap") : -1;
                Say(p1 == p0 + 1 && b1 == b0 + 1 && p2 == p1 && b2 == b1, $"his first minute: a scrap put in the pack ({p0} to {p1}) and in {(built ? "a new box he builds (the old save kept none)" : "the box")} ({b0} to {b1}) is there after the candidate's own save and load: pack {p2}, box {(b2 < 0 ? "GONE" : b2.ToString())}");
            }
            foreach (var s in got) Log("   --   " + s);
            Log("   --   NOT played here: his real save of his own laptop (its file is his), the question's picture (no window in this run), a save older than 67923c3d4");
        }
    }
}
