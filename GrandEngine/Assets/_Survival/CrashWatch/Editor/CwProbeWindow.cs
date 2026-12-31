using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GE.Survival.Camp;
using GE.Survival.Core;
using GE.Survival.Dig2;
using GE.Survival.Hud;
using GE.Survival.Inventory;
using GE.Survival.Inventory.Make;
using GE.Survival.Loop;
using GE.Survival.Move;
using GE.Survival.Rig;
using GE.Survival.Snow;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.CrashWatch.EditorTools
{
    // WINDOW-CHECKS-1 (Coder 5): a thing is made through the one window by its recipe's name, never by a row number, then used once.
    // -cw31 -cw38 -cwWindow -cwSeed 1, with the play set, play.one_window,1 and forest.rows,1 in the -mySwitches file.
    // The crafts: snowshoes, shovel, plate, heater, and the sledge (hauler) once its row is there. The rifle ammo goes first: a recipe the window has had from the start, so a fault of
    // the helper is told apart from a fault of a new row. Each craft gives its own RESULT line and the first FAIL of it.
    // FORCED and said in the lines: day, calm, no machines, the parts in his pack, his place, the bench, the lanes of loose snow, the hot stone.
    public static partial class CwProbe
    {
        static bool CwWindow => Arg("-cwWindow");

        static OneWindowView Win { get { var h = UnityEngine.Object.FindAnyObjectByType<GameHud>(); return h ? h.Window : null; } }
        static string winFirst; static bool winMade;

        static bool WinCheck(bool ok, string what)
        {
            if (!ok && winFirst == null) winFirst = what;
            Check22(ok, what);
            return ok;
        }
        static Vector2 WinMouse(Rect r) => new Vector2(r.center.x, Screen.height - r.center.y);

        // The recipe with this name: its id, or the maker it calls
        static Recipe WinRecipe(string name)
        {
            var all = Win.Book.Recipes;
            return all.Find(k => k.Id == name) ?? all.Find(k => k.Maker == name);
        }

        /// <summary>Makes one thing as he does: the pack's key opens the window, the mouse picks the recipe's tab and its tile, the make takes
        /// its time, Esc shuts it. The parts the row asks for are put in his pack first. winMade says whether it was made and paid</summary>
        static IEnumerator WindowMakeByName(string name, LoopInventory inv)
        {
            winMade = false;
            if (!WinCheck(Win, "the one window is in this world")) yield break;
            var k = WinRecipe(name);
            if (!WinCheck(k != null, $"recipes.csv has a row named {name}")) yield break;
            string row = $"row {k.Id} (maker {k.Maker}, tab {k.Tab}, station {k.Station})";
            if (!WinCheck(Win.Book.Listed().Contains(k), $"{row} is on the list: shown {k.Shown}, when '{k.When}' met {MakeBook.WhenMet(k)}, maker known {MakeBook.MakerKnown == null || MakeBook.MakerKnown(k.Maker)}")) yield break;

            if (!inv.PackShown) yield return Tap5(LoopModes.PackKey);
            yield return ShovelGo(0.3f);
            if (!WinCheck(Win.Open, $"{LoopModes.PackKeyName} opens the window")) yield break;

            // the parts, as the row writes them
            string laid = "";
            foreach (var (id, have, need) in Win.ReachNow().Needs(k))
            {
                for (int i = have; i < need; i++) inv.Inv.Add(Reach.InPack(id), Reach.InPack(id));
                if (have < need) laid += $" {need - have} {id}";
            }
            if (laid != "") Say($"  FORCED into his pack:{laid}");
            yield return ShovelGo(0.2f);
            var before = Win.ReachNow().Needs(k);
            string parts = string.Join(", ", before.Select(p => $"{p.id} {p.have}/{p.need}"));

            int tab = Win.TabOf(k.Id);
            if (!WinCheck(tab >= 0, $"{row}: its tab is in the window")) yield break;
            yield return Click5(WinMouse(Win.TabRect(tab)));
            int tile = Win.TileOf(k.Id);
            if (!WinCheck(Win.TabShown == tab && tile >= 0 && tile < 3 * Win.Look.TileRows, $"a click opens its tab, and its tile is one he can reach: place {tile + 1} of {3 * Win.Look.TileRows}")) yield break;
            In5.At(WinMouse(Win.TileRect(tile))); yield return ShovelGo(0.2f);
            string written = Win.PartsWritten.Replace("\n", " / ");
            var state = Win.StateOf(Win.ReachNow(), k);
            if (!WinCheck(state == Reach.Can.Yes, $"{row} can be made: {state}, held back '{Win.HeldBack(k)}', {parts}; the window writes '{written}'")) yield break;

            int paid = 0; Action<Recipe> started = x => { if (x == k) paid++; };
            Win.Started += started;
            yield return Click5(WinMouse(Win.TileRect(tile)));
            Win.Started -= started;
            if (!WinCheck(paid == 1 && Win.Queue.Jobs.Count == 1 && Win.Queue.Jobs[0].Recipe == k, $"one click starts one make ({paid} started, {Win.Queue.Jobs.Count} in the queue; it says '{Win.Said}')")) yield break;
            var after = Win.ReachNow().Needs(k);
            WinCheck(before.Zip(after, (a, b) => a.have - b.have == a.need).All(x => x), $"the parts are paid at the start: {string.Join(", ", after.Select(p => $"{p.id} {p.have}"))} left of {parts}");
            float t0 = Time.time, asked = k.Seconds(true);
            while (Win.Queue.Jobs.Count > 0 && Time.time - t0 < asked + 5f) { TightKeep(); In5.Tick(); yield return null; }
            float took = Time.time - t0;
            // a give that failed hands the parts back
            var end = Win.ReachNow().Needs(k); bool back = end.Any(p => p.need > 0) && before.Zip(end, (a, b) => b.have >= a.have).All(x => x);
            winMade = Win.Queue.Jobs.Count == 0 && !back;
            WinCheck(winMade, $"made after {took:0.0} s (the row asks {asked:0.0}){(back ? "; NOT made, the parts came back" : "")}{(Win.Queue.Waiting ? "; the queue waits for its station" : "")}");
            yield return Tap5(Key.Escape); yield return ShovelGo(0.3f);
            WinCheck(!Win.Open, "Esc shuts the window");
        }

        // The cost today's code asks (BenchMakes) and the row's cost, side by side
        static void WinCost(string name)
        {
            var k = Win ? WinRecipe(name) : null; var rows = new List<BenchMakes.Row>(); BenchMakes.Shown(rows);
            var b = k == null ? null : rows.Find(x => x.Id == k.Maker);
            if (b == null) return;
            string code = string.Join(" ", b.Parts().Select(p => $"{p.Id}:{p.N}").OrderBy(x => x));
            string sheet = string.Join(" ", Reach.PartsOf(k).Select(p => $"{p.Id}:{p.N}").OrderBy(x => x));
            WinCheck(code == sheet, $"the row costs what the old list costs: row '{sheet}', code '{code}'");
        }

        static IEnumerator WindowRun()
        {
            var r = CrashWatchRig.I;
            Say($"=== WINDOW-CHECKS-1, seed {T.Seed} ===");
            float tw = Time.realtimeSinceStartup;
            while (CrashWatchRestart.KeysDead && Time.realtimeSinceStartup - tw < 180f) yield return null;
            CrashWatchPatrol.ProbeHold = true;
            O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 12f)); O.Clock.Paused = true;
            O.Snow.SetWeatherNow(WeatherKind.Calm);
            Time.captureFramerate = 30; In5.Begin();
            LoopInventory inv = null; tw = Time.realtimeSinceStartup;
            while ((!inv || inv.Inv == null || !CraftSlice.I || !CraftSlice.I.Laid || !Win) && Time.realtimeSinceStartup - tw < 90f)
            {
                TightKeep(); In5.Tick(); yield return null;
                if (!inv) inv = UnityEngine.Object.FindAnyObjectByType<LoopInventory>();
            }
            var cs = CraftSlice.I; var body = T.Player.GetComponent<MoveBody>();
            Check22(OneWindow.On && LoopModes.Active, $"the switches are on: play.one_window {OneWindow.On}, play.two_modes {LoopModes.Active}");
            Check22(MakeBook.SwitchOn("forest.rows"), "forest.rows, on in the switch file, is on in the game (the warm clothes from the coat)");
            Check22(inv && cs && Win && body, "the pack, the bench's place, the one window and his body are there");
            if (!inv || !cs || !Win || !body) { In5.End(); Time.captureFramerate = 0; yield break; }
            int Has(string id) => inv.Inv.CountOf(id);
            int SlotOf(string id) { for (int i = 0; i < inv.Inv.Size; i++) if (!inv.Inv.Slots[i].Empty && inv.Inv.Slots[i].Id == id) return i; return -1; }
            Say("  the list now: " + string.Join(", ", Win.Book.Listed().Select(k => $"{k.Id}>{k.Maker}")));
            Say("  rows not listed: " + string.Join(", ", Win.Book.Recipes.Where(k => !Win.Book.Listed().Contains(k)).Select(k => $"{k.Id}>{k.Maker}")));

            // -cwWindowTrial: rows the sheet still lacks are put into the running game's list only, to try these checks before the real rows land.
            // It proves nothing about recipes.csv, and every line below says so
            bool trial = false;
            if (Arg("-cwWindowTrial"))
            {
                var now = new List<BenchMakes.Row>(); BenchMakes.Shown(now);
                foreach (var b in now)
                {
                    if (WinRecipe(b.Id) != null) continue;
                    var k = new Recipe { Id = b.Id, Name = b.Name, Gives = b.Id, GivesN = 1, Station = "bench", Tab = "tools", Maker = b.Id, MakeSWindow = 3f, Shown = true };
                    foreach (var q in b.Parts()) k.Parts.Add(new GE.Survival.Inventory.Make.Part { Id = q.Id, N = q.N });
                    Win.Book.Recipes.Add(k); trial = true; Say($"  TRIAL ROW, not in recipes.csv: {b.Id}");
                }
            }

            // ---- the bench ----
            for (int i = Has(CraftSlice.Metal); i < r.S.craftBenchMetal; i++) inv.Inv.Add(CraftSlice.Metal, CraftSlice.Metal);
            Vector3 stand = default; float face = 0f;
            for (int a = 0; a < 12 && !cs.BenchBuilt; a++)
            {
                stand = cs.BenchAt + Quaternion.Euler(0f, a * 30f, 0f) * Vector3.forward * 2.2f; stand.y = r.GroundY(stand.x, stand.z); face = a * 30f + 180f;
                O.Move.Place(stand, face); yield return ShovelGo(0.5f);
                cs.BuildBench(); yield return ShovelGo(0.4f);
            }
            Check22(cs.BenchBuilt, $"FORCED metal and a place beside its spot: the bench stands ({cs.BenchNeeds})");
            if (!cs.BenchBuilt) { In5.End(); Time.captureFramerate = 0; yield break; }
            IEnumerator AtBench() { O.Move.Place(stand, face); yield return ShovelGo(0.6f); inv.Inv.Selected = -1; yield return ShovelGo(0.2f); }
            var results = new List<string>();
            void Begin(string craft) { Say($"---- {craft} ----"); winFirst = null; }
            void End(string craft) { string line = $"RESULT window {craft}{(trial ? " (TRIAL ROWS)" : "")} seed {T.Seed}: {(winFirst == null ? "PASS" : "FAIL: " + winFirst)}"; results.Add(line); Say(line); }

            // ---- the helper itself, on a recipe that was there before ----
            Begin("ammo (the helper's own proof)"); yield return AtBench();
            int mag0 = Has(CrashWatchPatrol.MagId);
            yield return WindowMakeByName("ammo", inv);
            WinCheck(winMade && Has(CrashWatchPatrol.MagId) > mag0, $"magazines in the pack {mag0} to {Has(CrashWatchPatrol.MagId)}");
            End("ammo");

            // ---- the forest's warm clothes: which of the two rows the window shows, and the make ----
            if (MakeBook.SwitchOn("forest.rows"))
            {
                Begin("clothes_forest"); yield return AtBench();
                WinCheck(FrozenDead.I && !FrozenDead.ClothesOn, "he has none before");
                Recipe old = WinRecipe("clothes"), coat = WinRecipe("clothes_forest"); var list = Win.Book.Listed();
                WinCheck(coat != null && list.Contains(coat) && !list.Contains(old), $"the window lists the forest's warm clothes ({(coat != null && list.Contains(coat) ? "yes" : "no")}) and not the old ones ({(old != null && list.Contains(old) ? "listed" : "not listed")})");
                WinCheck(coat != null && string.Join(" ", coat.Parts.Select(p => $"{p.Id}:{p.N}").OrderBy(x => x)) == "coat:1 scrap:4", $"it costs {(coat == null ? "?" : string.Join(" + ", coat.Parts.Select(p => $"{p.N} {p.Id}")))}");
                yield return WindowMakeByName("clothes_forest", inv);
                WinCheck(winMade && FrozenDead.I && FrozenDead.ClothesOn, "the warm clothes are worn");
                if (FrozenDead.I) FrozenDead.I.SetClothes(false); // off again: the later crafts are tried as before
                End("clothes_forest");
            }

            // ---- snowshoes: they carry him ----
            Begin("snowshoes"); bool lanes = SnowLanes(body);
            WinCheck(lanes, "a flat free place for two lanes of loose snow");
            float speed = 0f, sunk = 0f;
            if (lanes) { yield return SnowGo(1f); yield return SnowWalkLane(body, 1.5f, "boots", null); speed = walkSpeed; sunk = walkSunk; }
            yield return AtBench(); WinCheck(Snowshoes.I && !Snowshoes.I.Worn, "he has none before"); WinCost("snowshoes");
            yield return WindowMakeByName("snowshoes", inv);
            bool worn = Snowshoes.I && Snowshoes.I.Worn;
            WinCheck(worn, "they are on his feet at once");
            if (worn && lanes)
            {
                yield return SnowWalkLane(body, 6.5f, "snowshoes", null);
                WinCheck(walkSunk < sunk * 0.6f && walkSpeed > speed * 1.2f, $"they carry him in {SnowDeep * 100f:0} cm of loose snow: {walkSunk * 100f:0} cm under it against {sunk * 100f:0} in boots, {walkSpeed:0.00} m/s against {speed:0.00}");
                Snowshoes.I.TakeOff();
            }
            End("snowshoes");

            // ---- the plate: in the pack ----
            Begin("plate"); yield return AtBench(); WinCost("plate");
            int p0 = Has(ShovelTool.PlateId);
            yield return WindowMakeByName("plate", inv);
            WinCheck(Has(ShovelTool.PlateId) == p0 + 1, $"one plate more in the pack: {p0} to {Has(ShovelTool.PlateId)}");
            End("plate");

            // ---- the shovel: it digs ----
            Begin("shovel"); yield return AtBench(); WinCheck(Has(ShovelTool.ThingId) == 0, "he has none before"); WinCost("shovel");
            yield return WindowMakeByName("shovel", inv);
            int slot = SlotOf(ShovelTool.ThingId); var dig = O.Dig;
            WinCheck(Has(ShovelTool.ThingId) == 1 && slot >= 0 && slot < inv.Inv.BarSlots, $"one shovel, on the bar (place {slot + 1} of {inv.Inv.BarSlots})");
            if (slot >= 0 && slot < inv.Inv.BarSlots && lanes)
            {
                Vector3 On(Vector3 q) { q.y = T.Player.Ground.SurfaceHeight(q.x, q.z); return q; }
                var hole = SnowLane.At(4f, 4.5f); var heap = SnowLane.At(4.8f, 5.2f);
                T.Player.Teleport(On(SnowLane.At(4f, 3f)) + Vector3.up * 0.2f, SnowLane.Yaw); T.Camera.ResetClip(); yield return ShovelGo(1f);
                yield return Tap5(slot == 9 ? Key.Digit0 : Key.Digit1 + slot); yield return ShovelGo(0.6f);
                WinCheck(ShovelTool.InHand && dig.Tool == Dig2Tool.Shovel, $"its number key puts it in his hands (selected {inv.Inv.Selected + 1})");
                yield return ShovelLook(() => On(hole));
                float d0 = T.Ground.SnowDepth(hole.x, hole.z);
                yield return ShovelLoad(1.6f); float load = dig.Load, d1 = T.Ground.SnowDepth(hole.x, hole.z);
                WinCheck(load > 0.001f && d1 < d0 - 0.02f, $"FORCED button: it digs, snow at the spot {d0 * 100f:0} to {d1 * 100f:0} cm, {load * 1000f:0} litres on the blade");
                float h0 = T.Ground.SnowDepth(heap.x, heap.z); yield return ShovelLook(() => On(heap)); yield return ShovelThrow();
                float h1 = T.Ground.SnowDepth(heap.x, heap.z);
                WinCheck(dig.Load < 1e-4f && h1 > h0 + 0.02f, $"and throws: snow there {h0 * 100f:0} to {h1 * 100f:0} cm, the blade empty");
                inv.Inv.Selected = -1;
            }
            End("shovel");

            // ---- the heater: worn, a hot stone in it ----
            Begin("heater"); yield return AtBench(); WinCheck(Heater.I && !Heater.I.Worn, "he has none before"); WinCost("heater");
            yield return WindowMakeByName("heater", inv);
            bool on = Heater.I && Heater.I.Worn;
            WinCheck(on, "it is worn at once");
            if (on)
            {
                HotKind kind = null; foreach (var k in HotKind.Read(TableReader.Get("hot_carry"))) if (k.Id == "hot_stone" && k.Heat.Known) kind = k;
                if (WinCheck(kind != null && LoopHot.I, "hot_carry.csv has the hot stone"))
                {
                    var me = T.Player.transform; var open = me.position + Flat(me.position - cs.BenchAt).normalized * 40f; open.y = r.GroundY(open.x, open.z);
                    O.Move.Place(open, 0f); yield return ShovelGo(1f); float none = LoopHot.I.WarmC;
                    var stone = new HotThing(kind, kind.StartC, O.Valley.Ground.PlayTime); inv.Inv.Add(kind.Id, stone); Say("  FORCED: a hot stone in his pack"); yield return ShovelGo(0.3f);
                    int s = SlotOf(kind.Id); WinCheck(s >= 0 && s < inv.Inv.BarSlots, $"the stone is on the bar (place {s + 1})");
                    inv.Inv.Selected = s; yield return ShovelGo(0.2f); yield return Tap5(Key.J); yield return ShovelGo(0.4f);
                    WinCheck(HotCarry.InHeater.Contains(stone) && Has(kind.Id) == 0, "J puts the stone in it, out of the pack");
                    WinCheck(LoopHot.I.WarmC > none + 0.5f && Heater.I.LeftS > 60f, $"it warms him: +{none:0.0} C before, +{LoopHot.I.WarmC:0.0} C with it, for {Heater.I.LeftS / 60f:0.0} minutes");
                }
            }
            End("heater");

            // ---- the sledge (row hauler): it stands beside him, and he pulls it ----
            var haul = UnityEngine.Object.FindAnyObjectByType<LoopHaul>(); bool rowThere = WinRecipe("hauler") != null;
            if (!rowThere && !trial) Say("---- hauler ---- NOT CHECKED: recipes.csv has no such row in this commit");
            else
            {
                bool forced = rowThere && !MakeBook.ForestRows; if (forced) { MakeBook.ForestRows = true; Say("  FORCED: forest.rows read off in play (the red line above), turned on by the check so that the row itself is tried"); }
                Begin("hauler"); yield return AtBench(); WinCheck(haul && haul.TheSledge == null, "no sledge stands before");
                if (rowThere) yield return WindowMakeByName("hauler", inv);
                else if (haul) { haul.MakeSledge(stand + Quaternion.Euler(0f, face, 0f) * Vector3.right * 1.8f, face); Say("  FORCED, not by the window: the sledge is set down, to try the pull"); }
                var sl = haul ? haul.TheSledge : null;
                if (WinCheck(sl != null && sl.Root, "a sledge stands in the world"))
                {
                    Say($"  it stands {Flat(sl.At - T.Player.transform.position).magnitude:0.0} m from him, {Flat(sl.At - cs.BenchAt).magnitude:0.0} m from the bench");
                    // he stands on its outer side, away from the bench and the hull, takes the rope, turns and walks off
                    var way = Flat(stand - cs.BenchAt).normalized; float yaw = Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg;
                    var by = sl.At + way * 1.5f; by.y = r.GroundY(by.x, by.z); O.Move.Place(by, yaw + 180f); yield return ShovelGo(0.6f);
                    yield return ShovelLook(() => sl.At + Vector3.up * 0.25f); yield return Tap5(Key.F); yield return ShovelGo(0.3f);
                    WinCheck(haul.Roped, $"F on it takes the rope (top line '{W.LastSay}')");
                    Vector3 me0 = T.Player.transform.position, s0 = sl.At; T.Camera.Yaw = yaw; T.Camera.Pitch = 15f;
                    In5.Hold(Key.W, true); yield return ShovelGo(8f); In5.Hold(Key.W, false);
                    float he = Flat(T.Player.transform.position - me0).magnitude, it = Flat(sl.At - s0).magnitude, gap = Flat(T.Player.transform.position - sl.At).magnitude;
                    WinCheck(haul.Roped && he > 4f && it > 1.5f, $"W held for 8 s: he walks {he:0.0} m and the sledge comes {it:0.0} m, {gap:0.0} m behind him, a pull of {haul.PullKg:0.0} kg");
                    bool byQ = haul.On; yield return Tap5(byQ ? Key.Q : Key.F); yield return ShovelGo(0.3f); WinCheck(!haul.Roped, (byQ ? "Q" : "F") + " lets the rope go");
                }
                if (rowThere && sl != null) WinCheck(Win.HeldBack(WinRecipe("hauler")) == "made already", $"one sledge a game: the row is held back now, '{Win.HeldBack(WinRecipe("hauler"))}'");
                if (forced) MakeBook.ForestRows = false;
                End("hauler");
            }
            In5.End(); Time.captureFramerate = 0;
            Say("==== PER CRAFT ===="); foreach (var line in results) Say(line);
        }
    }
}
