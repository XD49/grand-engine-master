using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.CrashWatch;
using GE.Survival.FireScene;
using GE.Survival.Inventory;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.Loop.Grid;
using GE.Survival.One;
using GE.Survival.Snow;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Hud.EditorTools
{
    // PLAY-FIX-17 (2): any number of work benches, in the seeded world with the play set's rows and bench.any_number on.
    // FORCED: noon and clear, the hammer, the sticks, the metal and the powder laid in the pack, he is set down by the check, what hunts him stopped.
    // The set is the builder's left mouse gate, a make is the window's own StartMake. bench_many_gate/old_one_bench.sav, when it lies in
    // the temporary folder, is a save of the build before this one with one bench in it
    public static partial class HudGate
    {
        public static void BenchMany()
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            System.Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            GateRun.Begin();
            mostS = 1800;
            Begin("bench_many.txt", RunBenchMany());
        }

        sealed class BmWas
        {
            public ulong Id;
            public Vector3 At;
            public float Yaw;
        }

        static LoopInventory bmBag;
        static int bmSlot;

        static string BmList() => string.Join("; ", CraftSlice.I.Benches.Select(b => $"{b.Id:x} at {b.At.x:0.0} {b.At.z:0.0}"));

        // every bench that was there stands again: same id, place and turn
        static bool BmSame(List<BmWas> was)
        {
            var now = CraftSlice.I.Benches;
            if (now.Count != was.Count) return false;
            foreach (var w in was)
                if (!now.Any(b => b.Id == w.Id && (b.At - w.At).magnitude < 0.01f && Mathf.Abs(Mathf.DeltaAngle(b.Yaw, w.Yaw)) < 0.01f)) return false;
            return true;
        }

        static IEnumerator BmSet(GridBuild g, Vector3 from, string name)
        {
            var v = bmBag.Inv;
            if (v.Selected != bmSlot) bmBag.Select(bmSlot);
            yield return Kept(1);
            var piece = g.MenuExtras("camp").Find(x => x.Id == GridBuild.BenchId);
            g.OpenMenu();
            g.MenuPick(piece);
            yield return Frames(3);
            Lay(v, "stick", 4, v.BarSlots);
            yield return AimAhead(g, from, _ => { });
            int sets = CraftSlice.I.BenchSets;
            string aim = g.AimWhy;
            GridBuild.GateLeft = true;
            yield return Kept(2);
            Say(CraftSlice.I.BenchSets == sets + 1, $"{name}: set with the left mouse ({CraftSlice.I.Benches.Count} stand; the aim said '{aim}', the builder '{g.LastLine}')");
        }

        // he stands by it: the mark is lit, it is the one he is at, and ammo is made there
        static IEnumerator BmMake(BmWas b, string name)
        {
            bmBag = Object.FindAnyObjectByType<LoopInventory>();
            var v = bmBag.Inv;
            O.Move.Place(Ground(b.At + new Vector3(2f, 0f, 0f)), 270f);
            yield return Kept(2);
            Lay(v, CraftSlice.Powder, 2, v.BarSlots);
            Lay(v, CraftSlice.Metal, 2, v.BarSlots);
            int mags = Count(v, CrashWatchPatrol.MagId);
            yield return GateInput.Tap(LoopModes.PackKey);
            yield return Kept(0.5);
            bool lit = Win && Win.Open && Win.StationLit(1);
            bool his = CraftSlice.I.AtBench != null && CraftSlice.I.AtBench.Id == b.Id;
            if (Win && Win.Open) Win.StartMake(Win.Book.RecipeOf("ammo"));
            yield return Kept(8);
            int now = Count(v, CrashWatchPatrol.MagId);
            Say(lit && his && now > mags, $"{name}: the BENCH mark is lit {lit}, it is the one he is at {his}, ammo made there: magazines {mags} to {now}");
            yield return Shut(bmBag);
        }

        static IEnumerator RunBenchMany()
        {
            yield return Play(true);
            errors.Clear();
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
            CursorGate.Driven = Application.isBatchMode;
            GridBuild.GateLocked = true;
            yield return Wait(8);
            yield return GateInput.Click();
            keepWell = true;
            foreach (var l in Object.FindObjectsByType<GE.Survival.Swarm.SwarmLife>(FindObjectsSortMode.None)) l.enabled = false;
            foreach (var d in Object.FindObjectsByType<CrashWatchDeath>(FindObjectsSortMode.None)) d.enabled = false;
            O.Clock.Set(DayClock.DayS(O.DaySettings.clock) * 0.5f);
            O.Snow.SetWeatherNow(WeatherKind.Clear);
            bmBag = Object.FindAnyObjectByType<LoopInventory>();
            var v = bmBag.Inv;
            var g = Object.FindAnyObjectByType<GridBuild>();
            Say(g && CraftSlice.I && OneWindow.On && BenchRule.AnyNumber, $"the rows are read: bench.any_number {BenchRule.AnyNumber}, play.one_window {OneWindow.On}");
            if (!g || !CraftSlice.I || !BenchRule.AnyNumber) yield break;
            for (float w0 = Time.realtimeSinceStartup; !g.StartDone && Time.realtimeSinceStartup - w0 < 60f;) yield return null;
            yield return Seconds(3f);
            if (g.Hammers == 0) Lay(v, GridBuild.HammerId, 1, 0);
            bmSlot = -1;
            for (int i = 0; i < v.BarSlots; i++) if (!v.Slots[i].Empty && v.Slots[i].Id == GridBuild.HammerId) bmSlot = i;
            Say(bmSlot >= 0, "a hammer lies on the bar");
            if (bmSlot < 0) yield break;
            var hull = O.Valley.Player.transform.position;

            Log("--- three benches, two of them near each other");
            yield return BmSet(g, hull + new Vector3(60f, 0f, 0f), "the first");
            yield return BmSet(g, hull + new Vector3(60f, 0f, 12f), "the second");
            yield return BmSet(g, hull + new Vector3(60f, 0f, 60f), "the third");
            var was = CraftSlice.I.Benches.Select(b => new BmWas { Id = b.Id, At = b.At, Yaw = b.Yaw }).ToList();
            Say(was.Count == 3 && was.Select(b => b.Id).Distinct().Count() == 3, $"three stand, three ids: {BmList()}");
            if (was.Count != 3) yield break;
            Say(CraftSlice.I.Benches.All(b => b.Root && b.Solid), "each has its own body and its own wall");
            yield return BmMake(was[0], "at the first");
            yield return BmMake(was[2], "at the third");
            yield return BmMake(was[1], "at the second");
            O.Move.Place(Ground(hull + new Vector3(60f, 0f, 36f)), 0f);
            yield return Kept(2);
            yield return GateInput.Tap(LoopModes.PackKey);
            yield return Kept(0.5);
            Say(Win && Win.Open && !Win.StationLit(1), "between them, 20 m from any: the BENCH mark is dark");
            yield return Shut(bmBag);

            Log("--- he goes far and comes back");
            bool away = false;
            foreach (float d in new[] { 800f, 1600f, 3000f })
            {
                O.Move.Place(Ground(was[0].At + new Vector3(0f, 0f, d)), 0f);
                yield return Kept(20);
                away = CraftSlice.I.BenchAway;
                if (!away) continue;
                Log($"   --   {d:0} m off: no bench stands here, all are away with their land");
                break;
            }
            if (!away) Log($"   --   NOT PLAYED: their land did not leave the window ({CraftSlice.I.Benches.Count} stand)");
            if (away)
            {
                yield return BmSet(g, O.Valley.Player.transform.position + new Vector3(4f, 0f, 0f), "a fourth, set far away while the three are gone");
                var far = CraftSlice.I.Benches.FirstOrDefault();
                if (far != null) was.Add(new BmWas { Id = far.Id, At = far.At, Yaw = far.Yaw });
            }
            O.Move.Place(Ground(was[0].At + new Vector3(2f, 0f, 0f)), 270f);
            yield return Until(() => CraftSlice.I.Benches.Count >= 3, 90);
            yield return Kept(2);
            Say(BmSame(was.Take(3).ToList()), $"back: the three stand where they stood, with their ids: {BmList()}");

            Log("--- saved and loaded");
            string dir = Path.Combine(Application.temporaryCachePath, "bench_many_gate");
            Directory.CreateDirectory(dir);
            string with = Path.Combine(dir, "with.sav");
            string said = O.SaveDebug(with);
            Say(said.StartsWith("saved"), $"saved: \"{said}\"");
            Say(BmSame(was.Take(3).ToList()), "the save took none of them away");
            said = O.LoadDebug(with);
            yield return Kept(5);
            Say(said.StartsWith("loaded") && BmSame(was.Take(3).ToList()), $"loaded (\"{said}\"): {BmList()}");
            yield return BmMake(was[1], "after the load, at the second");
            if (was.Count == 4)
            {
                O.Move.Place(Ground(was[3].At + new Vector3(2f, 0f, 0f)), 270f);
                yield return Until(() => CraftSlice.I.Benches.Any(b => b.Id == was[3].Id), 90);
                yield return Kept(2);
                Say(CraftSlice.I.Benches.Count == 1 && CraftSlice.I.Benches[0].Id == was[3].Id, $"the fourth, away when the save was made, stands on its land: {BmList()}");
            }

            Log("--- the switch off again with three in the world: none is lost, a new one is refused");
            O.LoadDebug(with);
            yield return Kept(5);
            BenchRule.AnyNumber = false;
            bool may = CraftSlice.I.OkAt(Ground(was[0].At + new Vector3(5f, 0f, -5f)), 0f, out string why);
            Say(!may && why.StartsWith("one work bench") && BmSame(was.Take(3).ToList()), $"{CraftSlice.I.Benches.Count} stand, a fourth is refused: \"{why}\"");
            BenchRule.AnyNumber = true;

            Log("--- a save of the build before this one");
            string old = Path.Combine(dir, "old_one_bench.sav");
            if (!File.Exists(old))
            {
                Log("   --   NOT PLAYED: no such save lies there");
                yield break;
            }
            said = O.LoadDebug(old);
            yield return Kept(5);
            Say(said.StartsWith("loaded") && CraftSlice.I.Benches.Count == 1, $"its one bench stands (\"{said}\"): {BmList()}");
            if (CraftSlice.I.Benches.Count != 1) yield break;
            var one = CraftSlice.I.Benches[0];
            yield return BmMake(new BmWas { Id = one.Id, At = one.At, Yaw = one.Yaw }, "at the old save's bench");
        }
    }
}
