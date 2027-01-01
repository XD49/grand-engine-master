using System.Collections;
using System.Collections.Generic;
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

        static Vector2 MouseAt(Rect r) => new Vector2(r.center.x, Screen.height - r.center.y);
        static IEnumerator ClickRect(Rect r) { GateInput.At(MouseAt(r)); yield return Frames(3); yield return GateInput.Click(); }
        static IEnumerator Shut(LoopInventory bag) { if (bag.PackShown) { yield return GateInput.Tap(Key.Escape); yield return Frames(3); } }
        static IEnumerator MakeTile(string recipe) { yield return ClickRect(Win.TabRect(Win.TabOf(recipe))); yield return ClickRect(Win.TileRect(Win.TileOf(recipe))); }

        // PACK-WINDOW-1 step 5: the MAKE side by mouse. An axe by hand with a cancel in the middle, then one again to the end; the bench
        // built by hand as today, then rifle ammo at it, walking out of its reach in the middle (the queue waits) and back (it ends).
        static IEnumerator WindowMakes(LoopInventory bag)
        {
            var v = bag.Inv; var cs = CraftSlice.I;
            if (!bag.PackShown) yield return GateInput.Tap(LoopModes.PackKey);
            yield return Kept(0.5);
            Say(Win.Open && Win.StationLit(0) && !Win.StationLit(1), "the window: HAND lit, BENCH dark (none built)");
            int sticks0 = Count(v, "stick"), cobble0 = Count(v, "cobble"), axes0 = Count(v, "axe");
            if (sticks0 < 1) Lay(v, "stick", 1, v.BarSlots); if (cobble0 < 1) Lay(v, "cobble", 1, v.BarSlots);
            sticks0 = Count(v, "stick"); cobble0 = Count(v, "cobble");
            yield return ClickRect(Win.TabRect(Win.TabOf("axe")));
            GateInput.At(MouseAt(Win.TileRect(Win.TileOf("axe")))); yield return Frames(4);
            Say(Win.PartsWritten.Contains("/ 1"), $"pointing at the axe: \"{Win.PartsWritten.Replace("\n", " / ")}\"");
            yield return WindowStill("make_axe_pointed");
            yield return MakeTile("axe");
            Say(Win.Queue.Jobs.Count == 1 && Count(v, "stick") == sticks0 - 1 && Count(v, "cobble") == cobble0 - 1, "a click on the axe: paid at the start, in the queue");
            yield return Kept(1);
            yield return WindowStill("make_axe_queued");
            yield return ClickRect(Win.CancelRectOnScreen(0));
            Say(Win.Queue.Jobs.Count == 0 && Count(v, "stick") == sticks0 && Count(v, "cobble") == cobble0 && Count(v, "axe") == axes0, "cancel in the middle: the stick and the stone are back, no axe");
            yield return MakeTile("axe");
            yield return Kept(4);
            Say(Win.Queue.Jobs.Count == 0 && Count(v, "axe") == axes0 + 1, $"made to the end: axes {axes0} to {Count(v, "axe")}");

            // the bench, built by hand at the hull as today. The crash site's crafting is behind craft.slice (off as the game stands): on for this part
            if (!cs && CrashWatchRig.I) { CraftSlice.SwitchOn = true; CraftSlice.Lay(CrashWatchRig.I); yield return Kept(1); cs = CraftSlice.I; Log("   --   craft.slice turned on for the bench and the ammo"); }
            Say(cs, "the crash site's crafting is in this world");
            if (!cs) { yield return Shut(bag); yield break; }
            Say(Win.TileOf("bench") < 0 && !Win.Book.Listed().Exists(k => k.Id == "bench"), "no bench tile: the bench is a build, built by hand at the hull until the hammer exists");
            yield return GateInput.Tap(LoopModes.PackKey);
            if (CraftSlice.BenchByHammer)
            {   // JOINT-16 (home 182448): with grid.frame on the bench is a piece of the hammer (4 sticks), never built by hand: set it as the hammer
                // sets it (CraftSlice.SetAt, which pays the sticks), on clear ground a few metres from him
                Lay(v, "stick", CraftSlice.BenchCosts, v.BarSlots); yield return Frames(4); string why = "no spot tried"; var me = O.Valley.Player.transform.position;
                for (int k = 0; k < 16 && !cs.BenchBuilt && cs.BenchSets == 0; k++)
                {
                    float a = k * 45f, r = k < 8 ? 3.5f : 6f; var foot = Ground(me + Quaternion.Euler(0f, a, 0f) * Vector3.forward * r);
                    cs.SetAt(foot, a + 180f, out why);
                }
                yield return Until(() => cs.BenchBuilt, 20); yield return Kept(2);
                Say(cs.BenchBuilt, $"grid.frame on: the bench set the hammer's way for 4 sticks ({cs.BenchNote}{(cs.BenchBuilt ? "" : "; last word: " + why)})");
                if (cs.BenchBuilt) O.Move.Place(Ground(cs.BenchAt + new Vector3(2.5f, 0f, 0f)), 270f);
                yield return Kept(1.5);
            }
            int need = 0; for (int i = 0; i < 12 && !CraftSlice.BenchByHammer && !cs.CanBuildBench; i++) { Lay(v, CraftSlice.Metal, 1, v.BarSlots); need++; if (i == 0) { O.Move.Place(Ground(cs.BenchAt + new Vector3(2.5f, 0f, 0f)), 270f); yield return Kept(1.5); } }
            if (!CraftSlice.BenchByHammer) { bool built = cs.BuildBench(); yield return Kept(2); Say(built && cs.BenchBuilt, $"the bench built by hand ({cs.BenchNote})"); }
            if (!cs.BenchBuilt) { yield return Shut(bag); yield break; }
            Lay(v, CraftSlice.Powder, 2, v.BarSlots); Lay(v, CraftSlice.Metal, 2, v.BarSlots);
            int mags0 = Count(v, CrashWatchPatrol.MagId), powder0 = Count(v, CraftSlice.Powder);
            yield return GateInput.Tap(LoopModes.PackKey); yield return Kept(0.5);
            Say(Win.StationLit(1), "beside the bench: BENCH lit");
            yield return ClickRect(Win.TabRect(Win.TabOf("ammo")));
            GateInput.At(MouseAt(Win.TileRect(Win.TileOf("ammo")))); yield return Frames(4);
            yield return WindowStill("make_ammo_pointed");
            yield return MakeTile("ammo");
            Say(Win.Queue.Jobs.Count == 1, $"ammo: paid at the start (powder tins in the pack {powder0} to {Count(v, CraftSlice.Powder)}; one lying by the bench is taken first), in the queue");
            yield return Kept(1);
            O.Move.Place(Ground(cs.BenchAt + new Vector3(25f, 0f, 0f)), 270f);
            yield return Kept(4);
            Say(Win.Queue.Jobs.Count == 1 && Win.Queue.Waiting && Win.QueueWritten.Contains("waiting") && !Win.StationLit(1), $"25 m away: the queue waits (\"{Win.QueueWritten}\")");
            yield return WindowStill("make_ammo_waiting");
            O.Move.Place(Ground(cs.BenchAt + new Vector3(2.5f, 0f, 0f)), 270f);
            yield return Kept(4);
            Say(Win.Queue.Jobs.Count == 0 && Count(v, CrashWatchPatrol.MagId) == mags0 + 1, $"back at the bench: it ended, magazines {mags0} to {Count(v, CrashWatchPatrol.MagId)}");
            yield return WindowStill("make_ammo_done");

            // the warm clothes show the price that holds now: today's rule, 3 cloth with the coat worn, 6 without (both in the sheet)
            var fd = GE.Survival.Camp.FrozenDead.I; var cl = Win.Book.RecipeOf("clothes");
            // forest.rows on: the forest draft's clothes row shows in place of today's (coat and cloth, one price): it is pointed at and its cloth read
            var cf = GE.Survival.Inventory.Make.MakeBook.ForestRows ? Win.Book.RecipeOf("clothes_forest") : null;
            if (cf != null)
            {
                yield return PartsOnScreen(cf);
                foreach (var id in new[] { "snowshoes", "heater", "shovel", "plate", "hauler" }) { var k = Win.Book.RecipeOf(id); if (k == null) Say(false, $"the row {id} is in the book"); else yield return PartsOnScreen(k); }
            }
            else if (fd && cl != null)
            {
                yield return ClickRect(Win.TabRect(Win.TabOf("clothes")));
                GateInput.At(MouseAt(Win.TileRect(Win.TileOf("clothes")))); yield return Frames(4);
                int sheetCoat = cl.Parts.Find(p => p.Id == CraftSlice.Cloth).N, sheetNone = cl.PartsNoCoat.Find(p => p.Id == CraftSlice.Cloth).N; // Part is a struct: 0 when missing
                Say(sheetCoat == fd.settings.frozen.scrapsForClothes && sheetNone == fd.settings.frozen.scrapsNoCoat, $"the sheet's two cloth prices are today's: {sheetCoat} with the coat, {sheetNone} without");
                Say(Win.PartsWritten.Contains($"/ {fd.ClothPrice}"), $"the clothes show the price that holds now ({fd.ClothPrice} cloth): \"{Win.PartsWritten.Replace("\n", " / ")}\"");
                yield return WindowStill("make_clothes_price");
            }
            else Log("   --   no frozen dead in this world: the clothes price not checked");

            // the make side filled: three ammo in the queue
            for (int i = 0; i < 3; i++) { Lay(v, CraftSlice.Powder, 1, v.BarSlots); Lay(v, CraftSlice.Metal, 1, v.BarSlots); }
            yield return ClickRect(Win.TabRect(Win.TabOf("ammo")));
            for (int i = 0; i < 3; i++) yield return MakeTile("ammo");
            yield return Kept(0.5);
            Say(Win.Queue.Jobs.Count == 3, $"three ammo in the queue: \"{Win.QueueWritten.Replace("\n", " / ")}\"");
            yield return WindowStill("make_queue_filled");
            float tq = Time.time; while (Win.Queue.Jobs.Count > 0 && Time.time - tq < 20f) yield return null;
            yield return Shut(bag);
        }

        static int EmptyPack(GE.Survival.Inventory.Inventory v) { for (int i = v.BarSlots; i < v.Size; i++) if (v.Slots[i].Empty) return i; return -1; }
        static void Clear(GE.Survival.Inventory.Inventory v, List<int> places) { foreach (int i in places) while (!v.Slots[i].Empty) v.TakeFrom(i); }

        // PACK-WINDOW-1 step 6: as he will use it. Over the 500 kg, a full pack, the window open while the swarm bites, Tab refused while
        // it is open. What is laid here is taken away again after.
        static IEnumerator WindowHard(LoopInventory bag)
        {
            var v = bag.Inv; var carry = Resources.Load<CarrySettings>("CarrySettings");
            if (!bag.PackShown) yield return GateInput.Tap(LoopModes.PackKey);
            yield return Kept(0.5);
            Say(Win.Open, "the window is open for the hard part");
            if (!Win.Open) { yield return Shut(bag); yield break; }

            // a worn head lamp with its charge bar (gear.head_lamp, off as the game stands: on for this part)
            var lamp = GE.Survival.Rig.HeadLamp.I;
            if (!lamp && WorldPlayer.I && WorldPlayer.I.Rig) { GE.Survival.Rig.HeadLamp.SwitchOn = true; GE.Survival.Rig.HeadLamp.Begin(WorldPlayer.I.Rig); lamp = GE.Survival.Rig.HeadLamp.I; Log("   --   gear.head_lamp turned on for the worn lamp"); }
            int dev = Win.SlotIndex("device_1");
            if (lamp)
            {
                lamp.Wear(new CellPower.Kept { kind = CellPower.PowerCell, charge = CellPower.ChargeOf(CellPower.PowerCell) * 0.6f }); yield return Kept(0.5);
                float drawn = Win.ChargeDrawn(dev);
                Say(Mathf.Abs(drawn - lamp.Share) < 0.05f && drawn > 0.3f, $"the worn lamp in DEVICE shows its charge: {drawn:0.00} drawn, {lamp.Share:0.00} in the cell");
                yield return WindowStill("window_lamp_worn");
            }
            else Say(false, "a head lamp to wear");

            // a thing being dragged: the still is taken with the mouse held halfway
            int ds = Lay(v, "stick", 2, v.BarSlots), de = ds >= 0 ? EmptyPack(v) : -1;
            if (ds >= 0 && de >= 0)
            {
                yield return Point(ds); GateInput.Mouse(true); yield return Frames(3);
                GateInput.At(Vector2.Lerp(MouseOn(ds), MouseOn(de), 0.6f)); yield return Frames(3);
                yield return WindowStill("window_dragging");
                GateInput.At(MouseOn(de)); yield return Frames(3); GateInput.Mouse(false); yield return Frames(3);
                Say(v.Slots[de].Count == 2, "the dragged sticks landed");
                Clear(v, new List<int> { de });
            }

            // over the limit: the heaviest kind the table knows, place after place, until the weight line goes loud
            string heavy = "metal"; foreach (var id in new[] { "stone", "log", "metal", "cobble" }) if (carry && carry.KgOf(id) > carry.KgOf(heavy)) heavy = id;
            int per = Mathf.Max(1, v.StackOf != null ? v.StackOf(heavy) : 1); var laid = new List<int>();
            for (int i = 0; i < 40 && !Win.WeightLoud; i++) { int at = Lay(v, heavy, per, v.BarSlots); if (at < 0) break; laid.Add(at); yield return Frames(2); }
            yield return Kept(0.3);
            Say(Win.WeightLoud && Win.Weight.Contains("500"), $"over the limit the weight line is loud: \"{Win.Weight}\" ({laid.Count} places of {heavy})");
            yield return WindowStill("window_over_limit");

            // a full pack: shift from the bar is a no, said in the window
            while (true) { int at = EmptyPack(v); if (at < 0) break; Lay(v, "stick", 1, at); laid.Add(at); }
            int bar = -1; for (int i = 0; i < v.BarSlots; i++) if (v.Slots[i].Empty) { bar = i; break; }
            string lone = "lens"; foreach (var id in new[] { "lens", "wire", "scrap", "rope" }) if (Count(v, id) == 0) { lone = id; break; } // a kind the pack holds none of: nothing to stack on
            // JOINT-16 (the Lead 1 Jan): laid by his hand, as AddToBar does: with pack.pickups_to_pack on a full pack refuses a new thing though the bar
            // has room (PACK-FIRST-1, the director's rule), so the setup's Add laid nothing and the shift click fell on an empty place
            if (bar >= 0) { bool pf = v.PackFirst; v.PackFirst = false; Lay(v, lone, 1, bar); v.PackFirst = pf; laid.Add(bar); Say(v.Slots[bar].Id == lone && v.Slots[bar].Count == 1, $"the {lone} lies in bar place {bar + 1} for the shift click"); }
            yield return Kept(0.3);
            Say(Win.CountWritten.StartsWith("30"), $"the count reads \"{Win.CountWritten}\"");
            if (bar >= 0)
            {
                int freeBefore = 0; for (int i = v.BarSlots; i < v.Size; i++) if (v.Slots[i].Empty) freeBefore++; int sel0 = v.Selected;
                yield return ClickWith(bar, Key.LeftShift);
                int freeAfter = 0; for (int i = v.BarSlots; i < v.Size; i++) if (v.Slots[i].Empty) freeAfter++;
                // JOINT-16 (the Lead 1 Jan, a red with pack.pickups_to_pack on): the line says what the click did, so a silent refusal and a move are told apart
                Say(v.Slots[bar].Count == 1 && Win.Said.Contains("full"), $"a full pack: shift click on the bar is a no, \"{Win.Said}\" (bar place {bar}: {v.Slots[bar].Count} {v.Slots[bar].Id} of {lone}; pack places free {freeBefore} -> {freeAfter}; {Count(v, lone)} {lone} in all; selected {sel0} -> {v.Selected}; window open {Win.Open}, pointed {Win.Pointed})");
            }
            yield return WindowStill("window_full_pack");
            Clear(v, laid); yield return Kept(0.3);
            Say(!Win.WeightLoud && EmptyPack(v) >= 0, $"taken away again: \"{Win.Weight}\"");

            // Tab while the window is open: nothing
            yield return GateInput.Tap(LoopModes.SwitchKey); yield return Kept(1);
            Say(!LoopModes.WeaponOut && Win.Open, "Tab with the window open does not draw the rifle");

            // the swarm called on him while the window is open: it stays usable, Esc still shuts it
            var life = Object.FindAnyObjectByType<GE.Survival.Swarm.SwarmLife>();
            Say(life, "the swarm is in this world");
            if (!life) { yield return Shut(bag); yield break; }
            // WINDOW-BITES-1: at the bench it is only printed (steel protects him there); the bites and the red flash are asked on open ground
            yield return BitesAtBoth(life);
            int a = Lay(v, "stick", 2, v.BarSlots), e = a >= 0 ? EmptyPack(v) : -1;
            if (a >= 0 && e >= 0)
            {
                yield return DragTo(a, MouseOn(e));
                Say(v.Slots[e].Count == 2 && v.Slots[a].Empty, "while bitten a drag still moves the sticks");
                Clear(v, new List<int> { a, e });
            }
            yield return GateInput.Tap(Key.Escape); yield return Frames(3);
            Say(!Win.Open && !bag.PackShown, "Esc shuts it while bitten");
            life.enabled = false;
            yield return Kept(1);
        }

        // the parts the player sees for a row: its tile pointed at in its tab, each line of the box "name  have / need" read off the screen, in the row's order
        static IEnumerator PartsOnScreen(GE.Survival.Inventory.Make.Recipe k)
        {
            int tab = Win.TabOf(k.Id); if (tab < 0) { Say(false, $"{k.Id}: its tab is shown"); yield break; }
            yield return ClickRect(Win.TabRect(tab));
            int tile = Win.TileOf(k.Id); if (tile < 0) { Say(false, $"{k.Id}: its tile is in its tab"); yield break; }
            GateInput.At(MouseAt(Win.TileRect(tile))); yield return Frames(4);
            string seen = System.Text.RegularExpressions.Regex.Replace(Win.PartsWritten, "<[^>]+>", "");
            var needs = new List<int>(); foreach (var line in seen.Split('\n')) { var m = System.Text.RegularExpressions.Regex.Match(line.Trim(), @"^(.+?)\s+(\d+) / (\d+)$"); if (m.Success) needs.Add(int.Parse(m.Groups[3].Value)); }
            bool same = needs.Count == k.Parts.Count; for (int i = 0; same && i < needs.Count; i++) same = needs[i] == k.Parts[i].N;
            Say(same, $"{k.Id}: the box shows the row's parts ({string.Join(", ", k.Parts.ConvertAll(p => $"{p.Id} {p.N}"))}): \"{seen.Trim().Replace("\n", " / ")}\"");
        }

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

            // switch off: today's pack key opens the old pack, and no window is made (not with a switch file that has play.one_window on from the start)
            if (OneWindow.On) { OneWindow.On = false; Log("   --   the switch file has play.one_window on from the start: the check turns it off for this part and on again after"); yield return Kept(0.5); }
            yield return GateInput.Tap(LoopModes.PackKey);
            Say(bag.PackShown && H.Pack.Open && (!Win || !Win.Open), $"off: {LoopModes.PackKey} opens the old pack, no window");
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

            // E opens the one window; the old pack stays shut; the bar of 10 is below it
            yield return GateInput.Tap(LoopModes.PackKey);
            yield return Kept(0.5);
            Say(bag.PackShown && Win && Win.Open && !H.Pack.Open, $"on: {LoopModes.PackKeyName} opens the one window, the old pack stays shut");
            if (!Win || !Win.Open) yield break;
            var wr = Win.WindowRt; var corners = new Vector3[4]; wr.GetWorldCorners(corners);
            float winBottom = Screen.height - RectTransformUtility.WorldToScreenPoint(null, corners[0]).y;
            Say(H.Pack.IsVisible && H.Pack.PlaceRect(0).yMin > winBottom, $"the bar shows below the window (window ends {winBottom:0} px down, bar starts {H.Pack.PlaceRect(0).yMin:0})");
            Say(Win.CountWritten.Contains("/ 30"), $"the count reads \"{Win.CountWritten}\"");
            yield return WindowStill("window_open");
            // gear.head_lamp on: the game takes a lamp laid in the pack and puts it on him (HeadLamp.LookInPack), so it is pointed at where it is, in DEVICE
            var hl = GE.Survival.Rig.HeadLamp.I; bool tookIt = hl && hl.Worn && v.Slots[lamp].Empty; int lampAt = tookIt ? v.Size + Win.SlotIndex("device_1") : lamp;
            if (tookIt) Log("   --   gear.head_lamp on: the laid lamp was put on him by the game, so it is pointed at in DEVICE");
            yield return Point(lampAt);
            string lampSays = Win.InfoWritten.Length > 0 ? Win.InfoWritten : tookIt ? Win.GearWritten(lampAt - v.Size) : "";
            Say(Win.Pointed == lampAt && lampSays.Length > 0, $"pointing at the lamp ({(tookIt ? "DEVICE" : "the pack")}): the box says \"{lampSays.Replace("\n", " / ")}\"");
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

            yield return WindowMakes(bag);
            yield return WindowHard(bag);

            // FIGHT: Tab with the rifle, the sign follows, I does not open the window while the rifle is out... (the bar hides in fight mode)
            yield return GateInput.Tap(LoopModes.SwitchKey);
            yield return Kept(2);
            Say(LoopModes.WeaponOut && Sign == "FIGHT", $"Tab: the sign says {Sign}{(LoopModes.RefusedWhy != "" ? $" (refused: {LoopModes.RefusedWhy})" : "")}");
            Say(!BarShown, "FIGHT: the bar of 10 hides");
            yield return WindowStill("sign_fight");
            yield return GateInput.Tap(LoopModes.SwitchKey);
            yield return Kept(2);
            Say(!LoopModes.WeaponOut && Sign == "WORK", $"Tab back: the sign says {Sign}");
            Say(BarShown, "WORK: the bar of 10 is back");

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
