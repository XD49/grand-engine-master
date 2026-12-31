using System.Collections;
using GE.Survival.Core;
using GE.Survival.Loop;
using GE.Survival.Snow;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.CrashWatch.EditorTools
{
    // FOREST-ITEMS-A 3 (Coder 5): the storage box. -cw31 -cw38 -cwBox -cwSeed 1, with gear.storage_box,1, gear.shovel,1 (for a recipe that takes only
    // metal) and craft.slice,1 in the -mySwitches file. With gear.storage_box at 0 it only checks that nothing of it exists.
    // FORCED and said in the lines: day, calm, no machines, the things in his pack, his place, the bench.
    public static partial class CwProbe
    {
        static bool CwBox => Arg("-cwBox");

        static IEnumerator BoxRun()
        {
            var r = CrashWatchRig.I;
            bool want = CrashWatchSheet.I && CrashWatchSheet.I.Mine.TryGetValue("gear.storage_box", out var sw) && sw > 0.5f;
            shovelStills = "storage-box-1";
            Say($"=== STORAGE-BOX-1, seed {T.Seed}, the switch's row {(want ? "on" : "off")} ===");
            float tw = Time.realtimeSinceStartup;
            while (CrashWatchRestart.KeysDead && Time.realtimeSinceStartup - tw < 180f) yield return null;
            CrashWatchPatrol.ProbeHold = true;
            O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 12f)); O.Clock.Paused = true;
            O.Snow.SetWeatherNow(WeatherKind.Calm);
            Time.captureFramerate = 30; In5.Begin();
            LoopInventory inv = null; tw = Time.realtimeSinceStartup;
            while ((!inv || inv.Inv == null || !CraftSlice.I || !CraftSlice.I.Laid) && Time.realtimeSinceStartup - tw < 90f)
            {
                yield return null;
                if (!inv) inv = Object.FindAnyObjectByType<LoopInventory>();
            }
            var cs = CraftSlice.I;
            Check22(inv && cs, "the pack and the bench's list are there");
            if (!inv || !cs) { In5.End(); yield break; }
            void Give(string id, int n) { for (int i = 0; i < n; i++) inv.Inv.Add(id, id); }
            int Has(string id) => inv.Inv.CountOf(id);
            int SlotOf(string id) { for (int i = 0; i < inv.Inv.Size; i++) if (!inv.Inv.Slots[i].Empty && inv.Inv.Slots[i].Id == id) return i; return -1; }
            IEnumerator SetDown()
            {
                In5.Hold(Key.LeftCtrl, true); yield return ShovelGo(0.1f);
                yield return Tap5(Key.PageDown);
                In5.Hold(Key.LeftCtrl, false); yield return ShovelGo(0.3f);
            }
            yield return ShovelGo(1f);
            const string M = CraftSlice.Metal;
            if (!want)
            {
                yield return SetDown();
                Check22(!StorageBoxes.I && BenchMakes.Stores.Count == 0 && GameObject.Find("Storage box") == null, "off: the test key sets nothing down and the bench asks no box");
                In5.End(); Time.captureFramerate = 0; yield break;
            }

            // ---- the bench, then the box beside it ----
            Give(CraftSlice.BenchPays, CraftSlice.BenchCosts);
            for (int a = 0; a < 12 && !cs.BenchBuilt; a++)
            {
                var at = cs.BenchAt + Quaternion.Euler(0f, a * 30f, 0f) * Vector3.forward * 2.2f; at.y = r.GroundY(at.x, at.z);
                O.Move.Place(at, a * 30f + 180f); yield return ShovelGo(0.4f);
                inv.ByHand(1); yield return ShovelGo(0.4f);
            }
            Check22(cs.BenchBuilt, "FORCED metal and a place beside its spot: the bench stands");
            while (Has(M) > 0) inv.TakeOne(M);
            var me = T.Player.transform; var toBench = Flat(cs.BenchAt - me.position).normalized;
            float yaw = Quaternion.LookRotation(-toBench).eulerAngles.y;
            O.Move.Place(me.position, yaw); T.Camera.Yaw = yaw; yield return ShovelGo(0.6f);
            int lying = cs.Have(M);
            yield return SetDown();
            var S = StorageBoxes.I;
            Check22(S && S.All.Count == 1, "the test key sets one box down in front of him");
            if (!S || S.All.Count == 0) { In5.End(); yield break; }
            var box = S.All[0]; float far = Flat(box.At - cs.BenchAt).magnitude;
            Say($"  the box stands {far:0.0} m from the bench");
            yield return ShovelLook(() => box.At + Vector3.up * 0.4f);
            ShovelStill("box_play", 0f, 0f);

            // ---- in and out by F ----
            Give(M, 7); Give("scrap", 4); int slot = SlotOf(M);
            inv.Inv.Selected = slot; yield return ShovelGo(0.3f);
            Check22(S.Aimed == box, "looking at it, it is the one he uses");
            yield return Tap5(Key.F); yield return ShovelGo(0.3f);
            Check22(Has(M) == 0 && box.Inside.CountOf(M) == 7 && Has("scrap") == 4, $"F with the metal in hand puts all of that place in: {box.Inside.CountOf(M)} in the box, {Has(M)} in the pack");
            Check22(cs.Have(M) == lying + 7, $"the bench counts what is in it: {cs.Have(M)} ({lying} lie there)");
            inv.Inv.Selected = -1; yield return ShovelGo(0.3f);
            yield return Tap5(Key.F); yield return ShovelGo(0.3f);
            Check22(Has(M) == 7 && box.Inside.CountOf(M) == 0, "F with empty hands takes them out again");
            inv.Inv.Selected = SlotOf(M); yield return ShovelGo(0.2f); yield return Tap5(Key.F); inv.Inv.Selected = -1; yield return ShovelGo(0.3f);

            // ---- the bench takes from it ----
            int need = Mathf.RoundToInt(ShovelCosts.Live.plateMetal), before = cs.Have(M);
            cs.OpenList(); yield return ShovelGo(0.4f);
            yield return Click5(cs.MakeAtRow(2)); yield return ShovelGo(0.3f); cs.CloseList();
            Check22(Has("plate") == 1 && Has(M) == 0 && cs.Have(M) == before - need, $"a plate made with nothing in the pack: {before} to {cs.Have(M)} metal, {box.Inside.CountOf(M)} in the box");

            // ---- out of the bench's reach ----
            int inBox = box.Inside.CountOf(M), all = cs.Have(M); float was = StorageSettings.Live.benchReachM;
            StorageSettings.Live.benchReachM = Mathf.Max(0f, far - 0.3f);
            Check22(cs.Have(M) == all - inBox, $"FORCED the reach shorter than the box is far: the bench counts none of its {inBox}");
            StorageSettings.Live.benchReachM = was;

            // ---- full ----
            int cap = box.Inside.StackOf(M), room = box.Inside.Size * cap; while (box.Inside.HasRoom(M)) box.Inside.Add(M, M);
            Give("scrap", 1); int sc = Has("scrap"); inv.Inv.Selected = SlotOf("scrap"); yield return ShovelGo(0.2f); yield return Tap5(Key.F); yield return ShovelGo(0.3f);
            Check22(Has("scrap") == sc && box.Inside.CountOf(M) == room, $"FORCED full ({box.Inside.Size} places of {cap}): nothing goes in and nothing is lost");
            inv.Inv.Selected = -1; ShovelStill("box_side", 2.6f, 1.5f);
            In5.End(); Time.captureFramerate = 0;
        }
    }
}
