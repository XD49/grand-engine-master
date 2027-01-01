using System.Collections;
using System.Collections.Generic;
using System.IO;
using GE.Survival.Camp;
using GE.Survival.Core;
using GE.Survival.CrashWatch;
using GE.Survival.FireScene;
using GE.Survival.Inventory;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.One;
using GE.Survival.Rig;
using GE.Survival.Snow;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Hud.EditorTools
{
    // WORN-BY-HAND-1 (Coder 5): what he wears, by real clicks in the pack window. Run with the director's rows (-mySwitches) and gear.worn_by_hand 1:
    // WornByHand, then WornAgain (a new start of the game that loads the first run's save). With gear.worn_by_hand 0 WornByHand checks that nothing of it is there.
    // FORCED: noon and clear, the creatures that hunt him stopped, the things laid in his pack (not found or made), his place at the rifle.
    // Pictures go to GE_WINDOW_OUT, outside git.
    public static partial class HudGate
    {
        static readonly string[] wornIds = { FrozenDead.ClothesId, HeadLamp.ThingId, Snowshoes.ThingId, Heater.ThingId };
        static string WornDir => Path.Combine(Application.temporaryCachePath, "worn_gate");

        public static void WornByHand() => WornBegin("worn_by_hand.txt", false);
        public static void WornAgain() => WornBegin("worn_again.txt", true);
        static void WornBegin(string file, bool again)
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            System.Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            System.Environment.SetEnvironmentVariable("GE_START_SAVE", Path.Combine(WornDir, "none.sav")); // no question at the start
            GateRun.Begin();
            mostS = 1500;
            Begin(file, RunWorn(again));
        }

        static bool Works(string id)
        {
            if (id == HeadLamp.ThingId) return HeadLamp.I && HeadLamp.I.Worn;
            if (id == Snowshoes.ThingId) return Snowshoes.I && Snowshoes.I.Worn;
            if (id == Heater.ThingId) return Heater.I && Heater.I.Worn;
            if (id == FrozenDead.ClothesId) return FrozenDead.ClothesOn;
            if (id == "rifle") return CrashWatchPatrol.I && CrashWatchPatrol.I.HasRifle;
            return false;
        }
        static int PlaceIn(GE.Survival.Inventory.Inventory v, string id, bool worn)
        {
            for (int p = worn ? v.Size : 0; p < (worn ? Moves.Places(v) : v.Size); p++) if (Moves.At(v, p).Id == id && !Moves.At(v, p).Empty) return p;
            return -1;
        }
        // what must come back after a load; the rounds, the cell and the heater's things are the worn things' own state
        static List<string> WornLines(LoopInventory bag)
        {
            var v = bag.Inv; var l = new List<string>();
            for (int p = 0; p < Moves.Places(v); p++)
            {
                var s = Moves.At(v, p); if (s.Empty || WearRow.Of(s.Id) == null) continue;
                var t = s.Things[0] as GearThing;
                l.Add($"place {p + 1}: {s.Id} x{s.Count}{(t == null ? "" : $", cell {t.Cell ?? "none"}, rounds {t.Rounds}, {t.Hot.Count} hot")}");
            }
            foreach (string id in wornIds) l.Add($"{id} works: {Works(id)}");
            l.Add($"rifle works: {Works("rifle")}, rounds {(CrashWatchPatrol.I.Gun ? CrashWatchPatrol.I.Gun.Frames[3].Mag : -1)}, lies at the hull: {CrashWatchPatrol.I.RifleLies}");
            l.Add($"in the heater: {HotCarry.InHeater.Count}");
            return l;
        }

        static IEnumerator RunWorn(bool again)
        {
            yield return Play(true);
            errors.Clear();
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
            O.Clock.Set(DayClock.DayS(O.DaySettings.clock) * 0.5f); O.Snow.SetWeatherNow(WeatherKind.Clear);
            var bag = Object.FindAnyObjectByType<LoopInventory>(); var v = bag.Inv; var patrol = CrashWatchPatrol.I;
            string sav = Path.Combine(WornDir, "worn.sav"), want = Path.Combine(WornDir, "worn.txt"); Directory.CreateDirectory(WornDir);
            yield return Kept(2);
            Say(OneWindow.On, $"the rows are read: play.one_window {OneWindow.On}, gear.worn_by_hand {WearRule.ByHand}, save.carried {SaveParts.On}");
            if (!OneWindow.On) { yield return WornEnd(); yield break; }

            if (!WearRule.ByHand)
            {
                Say(bag.Worn == null && !SaveParts.Has("worn") && !SaveParts.Has("rifle_lies"), "off: he has no worn things of this kind and the save has no block of it");
                v.Clear(); v.Selected = -1; v.Add("cobble", "cobble"); int from = PlaceIn(v, "cobble", false); if (from < v.BarSlots) { v.Swap(from, v.BarSlots); from = v.BarSlots; }
                yield return GateInput.Tap(LoopModes.PackKey); yield return Kept(0.5);
                Say(Win && Win.Open && Win.WearClick == null, "off: the window opens and asks nothing about wearing");
                yield return ShiftOn(from);
                int to = PlaceIn(v, "cobble", false); Say(to >= 0 && to < v.BarSlots, $"off: a shift click lays a stone on the bar, as before (place {from + 1} to {to + 1})");
                yield return WindowStill("worn_off"); yield return Shut(bag);
                O.Move.Place(Ground(patrol.RifleAt + new Vector3(0.8f, 0f, 0f)), 270f); yield return Kept(1.5);
                bool took0 = patrol.TakeRifle(); yield return Kept(0.5);
                Say(took0 && patrol.HasRifle && v.CountOf("rifle") == 0, "off: the rifle taken is in his hands at once, as before, and no thing in the pack");
                yield return WornEnd(); yield break;
            }

            if (again)
            {
                Say(File.Exists(sav) && File.Exists(want), "the first run's save is there"); if (!File.Exists(sav)) { yield return WornEnd(); yield break; }
                int wornNow = 0; foreach (string id in wornIds) if (Works(id)) wornNow++;
                Say(wornNow == 0 && !patrol.HasRifle && patrol.RifleLies, "a new start: he wears nothing and the rifle lies at the hull");
                yield return WornLoad(bag, sav, want, "loaded in a new start of the game");
                yield return WornEnd(); yield break;
            }

            yield return WornMakes(bag);

            // ---- things come to him: into the pack, none on him ----
            bag.HandBackForLoad(); v.Clear(); v.Selected = -1; yield return Frames(3);
            foreach (string id in wornIds) WearRule.Gain(id);
            yield return Frames(4);
            foreach (string id in wornIds) Say(PlaceIn(v, id, false) >= 0 && PlaceIn(v, id, true) < 0 && !Works(id), $"{id} gained: it lies in the pack (place {PlaceIn(v, id, false) + 1}), he does not wear it and it does nothing");

            // ---- the rifle ----
            O.Move.Place(Ground(patrol.RifleAt + new Vector3(0.8f, 0f, 0f)), 270f); yield return Kept(1.5);
            bool took = patrol.TakeRifle(); yield return Kept(0.5);
            Say(took && PlaceIn(v, "rifle", false) >= 0 && !patrol.HasRifle && !patrol.RifleLies, $"the rifle taken: it lies in the pack (place {PlaceIn(v, "rifle", false) + 1}), not in his hands, and no more at the hull");

            // ---- shift click wears, right click takes off, and the other way round ----
            yield return GateInput.Tap(LoopModes.PackKey); yield return Kept(0.5); Say(Win.Open && Win.WearClick != null, "the window is open"); yield return WindowStill("worn_all_in_pack");
            var all = new List<string>(wornIds) { "rifle" };
            foreach (string id in all)
            {
                int at = PlaceIn(v, id, false); if (at < 0) { Say(false, $"{id} is in the pack to click on"); continue; }
                yield return ShiftOn(at); yield return Kept(0.3);
                bool on = PlaceIn(v, id, true) >= 0 && PlaceIn(v, id, false) < 0 && Works(id);
                int g = PlaceIn(v, id, true); if (g >= 0) { yield return RightIn(g); yield return Kept(0.3); }
                bool off = PlaceIn(v, id, true) < 0 && PlaceIn(v, id, false) >= 0 && !Works(id);
                at = PlaceIn(v, id, false); if (at >= 0) { yield return RightIn(at); yield return Kept(0.3); } bool on2 = PlaceIn(v, id, true) >= 0 && Works(id);
                g = PlaceIn(v, id, true); if (g >= 0) { yield return ShiftOn(g); yield return Kept(0.3); } bool off2 = PlaceIn(v, id, false) >= 0 && !Works(id);
                at = PlaceIn(v, id, false); if (at >= 0) { yield return ShiftOn(at); yield return Kept(0.3); }
                Say(on && off && on2 && off2 && Works(id), $"{id}: shift click wears it {on}, right click takes it off {off}, right click wears it {on2}, shift click takes it off {off2}, and on again {Works(id)}; there is one of it ({Count(v, id)})");
            }
            // the rifle again, eight times off and on: a click the game saw and did not act on is the game's fault; one it never saw is the check's
            yield return Kept(1);
            if (!Works("rifle") && PlaceIn(v, "rifle", false) >= 0) { yield return ShiftOn(PlaceIn(v, "rifle", false)); yield return Kept(0.5); }
            int lost = 0, unseen = 0, clicks = WornClicks(); var watch = O.StartCoroutine(WornWatch());
            for (int i = 0; i < clicks; i++)
            {
                bool was = PlaceIn(v, "rifle", true) >= 0; int f0 = Time.frameCount; seenPress = 0; seenShift = 0;
                yield return ShiftOn(PlaceIn(v, "rifle", was)); int f1 = Time.frameCount; yield return Kept(0.3);
                bool now = PlaceIn(v, "rifle", true) >= 0;
                if (now == was || Works("rifle") != now) { if (seenShift > 0) lost++; else unseen++; Log($"   --   click {i + 1}: worn {was} to {now}, works {Works("rifle")}; the game saw {seenPress} press, {seenShift} with shift, in {f1 - f0} frames, over place {saw + 1}; the window said \"{Win.Said}\""); }
            }
            O.StopCoroutine(watch); if (!Works("rifle") && PlaceIn(v, "rifle", false) >= 0) { yield return ShiftOn(PlaceIn(v, "rifle", false)); yield return Kept(0.5); }
            Say(lost == 0 && Works("rifle"), $"the rifle off and on, {clicks} shift clicks: {lost} seen by the game and not done, {unseen} never reached the game; worn at the end {Works("rifle")}");
            yield return WindowStill("worn_all_on");
            { int c = Count(v, "scrap"); v.Add("scrap", "scrap"); int s0 = PlaceIn(v, "scrap", false); bool inPack = s0 >= v.BarSlots; yield return ShiftOn(s0); int s1 = PlaceIn(v, "scrap", false); Say(s1 >= 0 && (s1 < v.BarSlots) == inPack && Count(v, "scrap") == c + 1, $"a shift click on cloth still moves it between pack and bar (place {s0 + 1} to {s1 + 1})"); }

            // ---- worn things weigh nothing, in the pack they weigh their kg ----
            var carry = Resources.Load<CarrySettings>("CarrySettings"); var haul = Object.FindAnyObjectByType<LoopHaul>();
            if (carry)
            {
                float Load() => haul && HaulRules.Live.byWeight ? haul.PackKg : carry.Weigh(v);
                yield return Kept(0.3); float kg1 = Load(); yield return RightIn(PlaceIn(v, "rifle", true)); yield return Kept(0.3); float kg2 = Load(), own = carry.KgOf("rifle");
                yield return ShiftOn(PlaceIn(v, "rifle", false)); yield return Kept(0.3);
                Say(own > 0f && Mathf.Abs(kg2 - kg1 - own) < 0.05f && Mathf.Abs(Load() - kg1) < 0.05f, $"the rifle ({own:0.0} kg) weighs nothing worn and its kg in the pack: the pack is {kg1:0.0} kg with it worn, {kg2:0.0} kg with it inside, {Load():0.0} kg with it worn again (haul.by_weight {HaulRules.Live.byWeight})");
            }
            else Say(false, "the carry settings are there");

            // ---- each thing keeps what is in it ----
            HotKind stone = null; foreach (var k in HotCarry.Kinds) if (k.Id == "hot_stone") stone = k;
            if (stone != null && Works(Heater.ThingId))
            {
                HotCarry.PutIn(new HotThing(stone, stone.StartC - 60f, O.Valley.Ground.PlayTime)); yield return Frames(3); int in0 = HotCarry.InHeater.Count;
                yield return RightIn(PlaceIn(v, Heater.ThingId, true)); yield return Kept(0.3); int inOff = HotCarry.InHeater.Count; var ht = Moves.At(v, Mathf.Max(0, PlaceIn(v, Heater.ThingId, false))).Things[0] as GearThing; int kept = ht != null ? ht.Hot.Count : -1;
                yield return ShiftOn(PlaceIn(v, Heater.ThingId, false)); yield return Kept(0.3);
                Say(in0 == 1 && inOff == 0 && kept == 1 && HotCarry.InHeater.Count == 1, $"the heater taken off keeps its hot stone: {in0} in it, {inOff} on him without it, {kept} in the heater in the pack, {HotCarry.InHeater.Count} when he wears it again");
            }
            else Say(false, "a hot stone and a worn heater for the check");
            int size = patrol.Gun.Frames[3].MagSize, left = Mathf.Max(1, size / 2 - 1); patrol.Gun.Frames[3].Mag = left;
            yield return RightIn(PlaceIn(v, "rifle", true)); yield return Kept(0.3); yield return ShiftOn(PlaceIn(v, "rifle", false)); yield return Kept(0.3);
            Say(patrol.Gun.Frames[3].Mag == left, $"FORCED {left} of {size} rounds in the rifle: off and on again it has {patrol.Gun.Frames[3].Mag}");

            // ---- save with the snowshoes in the pack and the rest on him, then load in the same game ----
            yield return RightIn(PlaceIn(v, Snowshoes.ThingId, true)); yield return Kept(0.3); yield return Shut(bag);
            if (!SaveParts.On) { Say(false, "save.carried is on"); yield return WornEnd(); yield break; }
            string said = O.SaveDebug(sav); var lines = WornLines(bag); File.WriteAllLines(want, lines); foreach (var s in lines) Log("   --   " + s);
            Say(said.StartsWith("saved") && SaveParts.Failed == 0, $"saved: \"{said}\", {SaveParts.Failed} blocks failed '{SaveParts.LastWhy}'");

            // ---- dropped, and his death: worn things lie on the ground ----
            int lay0 = bag.Bundles.Count; bag.DropOut(PlaceIn(v, HeadLamp.ThingId, true), 1); yield return Kept(0.5);
            Say(bag.Bundles.Count == lay0 + 1 && !Works(HeadLamp.ThingId) && Count(v, HeadLamp.ThingId) == 0, "the worn head light dropped from the window: it lies on the ground and shines no more on him");
            int n0 = 0; for (int p = v.Size; p < Moves.Places(v); p++) if (!Moves.At(v, p).Empty) n0++;
            bag.DropAll(O.Valley.Player.transform.position); yield return Kept(0.5); int lie = 0; foreach (var b in bag.Bundles) foreach (var t in b.Things) if (t is GearThing || t is string id1 && WearRow.Of(id1) != null) lie++;
            int still = 0; foreach (string id in all) if (Works(id)) still++;
            Say(still == 0 && v.Total == 0 && lie == all.Count, $"the game's own drop at a death: {n0} worn things and the pack lie on the ground ({lie} of {all.Count} things to wear), he wears {still}");

            yield return WornLoad(bag, sav, want, "loaded in the same game");
            yield return WornEnd();
        }

        // every row of the window that makes a thing to wear: a click on its tile, the parts paid, and the thing lies in the pack, not on him
        static IEnumerator WornMakes(LoopInventory bag)
        {
            var v = bag.Inv; var cs = CraftSlice.I; Say(cs, "the crash site's bench is in this world"); if (!cs) yield break;
            bag.HandBackForLoad(); v.Clear(); v.Selected = -1; yield return Frames(3);
            if (!cs.BenchBuilt)
            {
                Lay(v, "stick", CraftSlice.BenchCosts, v.BarSlots); yield return Frames(4); string why = "no spot tried"; var me = O.Valley.Player.transform.position;
                for (int k = 0; k < 16 && !cs.BenchBuilt && cs.BenchSets == 0; k++) { float a = k * 45f, r = k < 8 ? 3.5f : 6f; cs.SetAt(Ground(me + Quaternion.Euler(0f, a, 0f) * Vector3.forward * r), a + 180f, out why); }
                yield return Until(() => cs.BenchBuilt, 20); yield return Kept(2); Say(cs.BenchBuilt, $"a bench is set ({cs.BenchNote}; '{why}')"); if (!cs.BenchBuilt) yield break;
            }
            O.Move.Place(Ground(cs.BenchAt + new Vector3(2.5f, 0f, 0f)), 270f); yield return Kept(1.5);
            if (!bag.PackShown) yield return GateInput.Tap(LoopModes.PackKey); yield return Kept(0.5);
            int made = 0;
            foreach (var k in new List<GE.Survival.Inventory.Make.Recipe>(Win.Book.Listed()))
            {
                if (System.Array.IndexOf(wornIds, k.Gives) < 0 && k.Id != "snowshoes" && k.Id != "heater") continue;
                string id = System.Array.IndexOf(wornIds, k.Gives) >= 0 ? k.Gives : k.Id == "heater" ? Heater.ThingId : Snowshoes.ThingId;
                v.Clear(); v.Selected = -1; bool coat = k.Maker == "crash_clothes";
                foreach (var p in k.Parts) if (p.Id != FrozenDead.CoatId) Lay(v, p.Id, Mathf.Max(1, p.N), v.BarSlots);
                if (coat) v.Add(FrozenDead.CoatId, FrozenDead.CoatId);
                yield return Kept(0.5); yield return MakeTile(k.Id); int jobs = Win.Queue.Jobs.Count; bool paidCoat = !coat || Count(v, FrozenDead.CoatId) == 0;
                yield return Until(() => Win.Queue.Jobs.Count == 0, 90); yield return Kept(0.3); made++;
                Say(jobs == 1 && paidCoat && PlaceIn(v, id, false) >= 0 && PlaceIn(v, id, true) < 0 && !Works(id), $"made in the window, {k.Id}: queued {jobs}{(coat ? $", the coat in the pack paid {paidCoat}" : "")}, it lies in the pack {PlaceIn(v, id, false) >= 0}, worn {Works(id)}; \"{Win.PartsWritten.Replace("\n", " / ")}\"");
            }
            Say(made >= 4, $"rows that make a thing to wear: {made}"); yield return Shut(bag);
        }

        static IEnumerator WornLoad(LoopInventory bag, string sav, string want, string how)
        {
            string said = O.LoadDebug(sav); yield return Kept(1.5);
            var was = File.ReadAllLines(want); var now = WornLines(bag); int other = 0;
            for (int i = 0; i < Mathf.Max(was.Length, now.Count); i++) { string a = i < was.Length ? was[i] : "-", b = i < now.Count ? now[i] : "-"; if (a != b) { other++; Log($"   --   saved \"{a}\", now \"{b}\""); } }
            Say(said.StartsWith("loaded") && SaveParts.Failed == 0 && other == 0, $"{how}: \"{said}\"; {was.Length} lines of worn things, {other} differ");
            yield return GateInput.Tap(LoopModes.PackKey); yield return Kept(0.5); yield return WindowStill(how.Contains("new start") ? "worn_loaded_new_start" : "worn_loaded"); yield return Shut(bag);
        }
        static int seenPress, seenShift;
        // the place to click is asked inside the game's own frame (GameSide): outside it Screen.height can be another view's, and the check then
        // aimed over the top of the screen, about once in 100 clicks (1 Jan)
        static IEnumerator Aim(int place) { if (!gameSide) gameSide = new GameObject("worn check").AddComponent<GameSide>(); yield return Where(place); GateInput.At(gameSide.At); yield return Frames(3); }
        static IEnumerator ShiftOn(int place) { yield return Aim(place); GateInput.Hold(Key.LeftShift, true); yield return Frames(2); saw = Win.Pointed; yield return GateInput.Click(); GateInput.Hold(Key.LeftShift, false); yield return Frames(3); }
        static IEnumerator RightIn(int place) { yield return Aim(place); GateInput.Right(true); yield return Frames(3); GateInput.Right(false); yield return Frames(3); }
        static int saw; // the place the window had under the mouse at the last shift click
        static int WornClicks() { var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, "-wornClicks"); return i >= 0 && i + 1 < a.Length && int.TryParse(a[i + 1], out int n) ? n : 16; }
        static IEnumerator WornWatch() { while (true) { if (UnityEngine.InputSystem.Mouse.current != null && UnityEngine.InputSystem.Mouse.current.leftButton.wasPressedThisFrame) { seenPress++; if (Keyboard.current != null && Keyboard.current.shiftKey.isPressed) seenShift++; } yield return null; } }
        static IEnumerator WornEnd()
        {
            keepWell = false; CursorGate.Driven = false; GateInput.End();
            Say(errors.Count == 0, $"errors logged: {errors.Count} {(errors.Count > 0 ? errors[0] : "")}");
            yield return Play(false);
        }
    }
}
