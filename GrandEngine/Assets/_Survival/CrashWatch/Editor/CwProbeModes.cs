using System.Collections;
using GE.Survival.Loop;
using GE.Survival.Snow;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.CrashWatch.EditorTools
{
    // MODES-1, the crash site's part: is the rifle in his hands or on his back, by the game's own keys (F, the number keys, the mode's key); and which key closes the craft list. -cw31 -cw38 -cwModes -cwSeed 1,
    // once with play.two_modes,1 in the -mySwitches file and once without. Each side asks the same steps and wants its own answers.
    // FORCED and said in the lines: the day, calm weather, no patrol, he is set down at the lying rifle, an axe in his bar.
    public static partial class CwProbe
    {
        static bool CwModes => Arg("-cwModes");
        static IEnumerator ModesRun()
        {
            var sheet = CrashWatchSheet.I; bool want = sheet && sheet.Mine.TryGetValue("play.two_modes", out var row) && row > 0.5f;
            Say($"=== MODES-1, the rifle's place, seed {T.Seed}, play.two_modes {(want ? "ON" : "OFF")} ===");
            { float tw = Time.realtimeSinceStartup; while (CrashWatchRestart.KeysDead && Time.realtimeSinceStartup - tw < 180f) yield return null; }
            CrashWatchPatrol.ProbeHold = true; O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 12f)); O.Clock.Paused = true; O.Snow.SetWeatherNow(WeatherKind.Calm); Time.captureFramerate = 30; In5.Begin();
            IEnumerator Go(float s) { float until = Time.time + s; while (Time.time < until) { TightKeep(); In5.Tick(); yield return null; } }
            IEnumerator Tap(Key k) { In5.Hold(k, true); yield return Go(0.1f); In5.Hold(k, false); yield return Go(0.1f); }
            var pat = CrashWatchPatrol.I; var inv = Object.FindAnyObjectByType<LoopInventory>(); bool oldGate = Core.CursorGate.Driven; Core.CursorGate.Driven = true;
            string Is() => $"gun in his hands {pat.Gun.enabled}, slot {inv.Inv.Selected}, WeaponOut {LoopModes.WeaponOut}, {pat.BodyRifleDrawn()} gun renderers drawn on him";
            Check22(LoopModes.Active == want, $"the game's switch is as the file says ({LoopModes.Active})");
            Check22(pat && inv && !pat.HasRifle && !pat.Gun.enabled, "before he takes it: no gun in his hands");
            var mode = want ? LoopModes.SwitchKey : Key.X; yield return Tap(mode); yield return Go(0.8f); Check22(!pat.Gun.enabled && !LoopModes.WeaponOut, $"{mode} before he has a rifle: no gun ({Is()})");

            T.Player.Teleport(pat.RifleAt + Vector3.up * 0.1f, T.Player.Yaw); yield return Go(0.6f); inv.Inv.Selected = -1; yield return Go(0.3f);
            yield return Tap(Key.F); yield return Go(0.4f); if (!pat.HasRifle) { bool took = pat.TakeRifle(); Say($"  FORCED: F did not take it, taken by the game's own call: {took}"); yield return Go(0.4f); }
            Check22(pat.HasRifle, "he has the rifle"); if (!pat.HasRifle) { Core.CursorGate.Driven = oldGate; In5.End(); yield break; }
            Check22(pat.Gun.enabled == !want, want ? $"taken in work mode: on his back, not in his hands ({Is()})" : $"taken with empty hands: in his hands, as today ({Is()})");
            Check22(pat.BodyRifleDrawn() > 0, "and it is drawn on him");

            int at = inv.Inv.Add("axe", "axe"); if (at < 0 || at >= inv.Inv.BarSlots) for (int i = 0; i < inv.Inv.BarSlots; i++) if (inv.Inv.Slots[i].Id == "axe") at = i;
            if (at >= inv.Inv.BarSlots)
            {   // JOINT-17 (the Lead 1 Jan): with pack.pickups_to_pack on the axe lands in the pack; he opens the window with the pack's key, the window's own move takes it to the first free bar place, the same key closes it. The bar claim below is as before
                int to = -1; for (int i = 0; i < inv.Inv.BarSlots; i++) if (inv.Inv.Slots[i].Empty) { to = i; break; } if (to < 0) to = inv.Inv.BarSlots - 1;
                yield return Tap(LoopModes.PackKey); yield return Go(0.4f); bool shown = inv.PackShown;
                var mv = GE.Survival.Inventory.Moves.Move(inv.Inv, at, to, inv.Inv.Slots[at].Count); yield return Go(0.1f);
                yield return Tap(LoopModes.PackKey); yield return Go(0.4f);
                Say($"  the axe came to pack place {at + 1} (pack first {inv.Inv.PackFirst}); the window opened with {LoopModes.PackKeyName} (shown {shown}); the window's own move to bar place {to + 1}: {mv}; closed (shown {inv.PackShown})");
                at = -1; for (int i = 0; i < inv.Inv.BarSlots; i++) if (inv.Inv.Slots[i].Id == "axe") { at = i; break; }
            }
            Check22(at >= 0 && at < inv.Inv.BarSlots, $"an axe lies in his bar (place {at})"); if (at < 0 || at >= inv.Inv.BarSlots) { Core.CursorGate.Driven = oldGate; In5.End(); yield break; }
            var key = at == 9 ? Key.Digit0 : Key.Digit1 + at;
            yield return Tap(key); yield return Go(0.4f); Check22(inv.Inv.Selected == at && !pat.Gun.enabled, $"the axe's key: the axe in hand, no gun ({Is()})");
            yield return Tap(key); yield return Go(0.4f); Check22(inv.Inv.Selected < 0 && pat.Gun.enabled == !want, want ? $"the same key again: empty hands, the rifle stays on his back ({Is()})" : $"the same key again: empty hands, the rifle out, as today ({Is()})");

            if (!want) { bool was = pat.Gun.enabled; yield return Tap(mode); yield return Go(0.8f); Check22(pat.Gun.enabled == was, $"X does nothing ({Is()})"); }
            else
            {
                yield return Tap(key); yield return Go(0.4f); In5.Hold(mode, true); float t0 = Time.time, on = -1f; while (Time.time - t0 < 2f) { TightKeep(); In5.Tick(); yield return null; if (Time.time - t0 > 0.1f) In5.Hold(mode, false); if (on < 0f && pat.Gun.enabled) on = Time.time - t0; }
                Check22(on >= 0f && on < 0.4f && pat.Gun.enabled && inv.Inv.Selected < 0, $"{mode} with the axe in hand: the rifle comes to his hands {on:0.00} s after the press, inside the draw time ({Is()})");
                yield return Tap(key); yield return Go(0.4f); Check22(pat.Gun.enabled, $"the axe's key in weapon mode does not put it away ({Is()})");
                yield return Tap(mode); yield return Go(0.9f); Check22(!pat.Gun.enabled && pat.HasRifle && inv.Inv.Selected == at, $"{mode} again: on his back, the axe back in his hand ({Is()})");
                Check22(pat.BodyRifleDrawn() > 0, "and it is still drawn on him");
            }
            // the craft list: the pack's key closes it and opens the pack; with the modes on Tab leaves it alone
            // FORCED: the metal in his pack and where he stands; the bench is built by the game's own by-hand row. Needs craft.slice,1 in the -mySwitches file, on both sides
            Core.CursorGate.Driven = false; var cs = CraftSlice.I; Check22(CraftSlice.On && cs, "the crafting slice runs in this world (this gate needs craft.slice,1)"); inv.Inv.Selected = -1;
            if (CraftSlice.On && cs)
            {
                for (int i = 0; i < CraftSlice.BenchCosts; i++) inv.Inv.Add(CraftSlice.BenchPays, CraftSlice.BenchPays);
                if (CraftSlice.BenchByHammer)
                {   // grid.frame on: the bench is a hammer piece and the by-hand row refuses it by design (PLAY-FIX-4), so it is built the hammer's way, as HudBenchPiece does
                    var g = Object.FindAnyObjectByType<GE.Survival.Loop.Grid.GridBuild>(); const string Hm = GE.Survival.Loop.Grid.GridBuild.HammerId;
                    if (g && g.Hammers == 0) inv.Inv.Add(Hm, Hm);
                    int hs = -1; for (int i = 0; i < inv.Inv.Slots.Length; i++) if (!inv.Inv.Slots[i].Empty && inv.Inv.Slots[i].Id == Hm) { hs = i; break; }
                    if (hs >= inv.Inv.BarSlots) { for (int i = 0; i < inv.Inv.BarSlots; i++) if (inv.Inv.Slots[i].Empty) { GE.Survival.Inventory.Moves.Move(inv.Inv, hs, i, 1); hs = i; break; } }
                    var piece = g ? g.MenuExtras("camp").Find(x => x.Id == GE.Survival.Loop.Grid.GridBuild.BenchId) : null; var cam = T.Camera;
                    if (g && cam && piece != null && hs >= 0 && hs < inv.Inv.BarSlots)
                    {
                        inv.Select(hs); yield return Go(0.3f); g.OpenMenu(); g.MenuPick(piece); yield return Go(0.2f);
                        for (int a = 0; a < 8 && !g.AimOk; a++)
                        {
                            float yaw = a * 45f; var spot = cs.BenchAt + Quaternion.Euler(0f, yaw, 0f) * Vector3.forward * 1.5f; spot.y = CrashWatchRig.I.GroundY(spot.x, spot.z);
                            var by = spot - Quaternion.Euler(0f, yaw, 0f) * Vector3.forward * 3f; by.y = CrashWatchRig.I.GroundY(by.x, by.z); O.Move.Place(by, yaw); cam.ResetView(yaw); yield return Go(0.2f);
                            var d = spot - cam.transform.position; cam.Yaw = yaw; cam.Pitch = Mathf.Atan2(-d.y, Mathf.Max(0.05f, new Vector3(d.x, 0f, d.z).magnitude)) * Mathf.Rad2Deg; yield return Go(0.3f);
                        }
                        Say($"  FORCED: the hammer's way (grid.frame on): the bench in the hammer ({g.HeldExtra == piece}), the place takes it {g.AimOk} (\"{g.AimWhy}\")");
                        if (g.AimOk) { GE.Survival.Loop.Grid.GridBuild.GateLeft = true; yield return Go(0.6f); }
                    }
                    else Say($"  FORCED: the hammer's way (grid.frame on) cannot start: builder {(bool)g}, camera {(bool)cam}, bench in the camp menu {piece != null}, hammer on the bar {hs >= 0 && hs < inv.Inv.BarSlots}");
                    inv.Inv.Selected = -1; yield return Go(0.3f);
                }
                for (int a = 0; a < 12 && !cs.BenchBuilt && !CraftSlice.BenchByHammer; a++) { var by = cs.BenchAt + Quaternion.Euler(0f, a * 30f, 0f) * Vector3.forward * 2.2f; by.y = CrashWatchRig.I.GroundY(by.x, by.z); O.Move.Place(by, a * 30f + 180f); yield return Go(0.4f); inv.ByHand(1); yield return Go(0.4f); }
                Check22(cs.BenchBuilt, $"FORCED: the bench stands (can he build it: {cs.CanBuildBench}; {cs.BenchNeeds})"); yield return Go(0.4f); cs.OpenList(); yield return Go(0.3f);
                if (!GE.Survival.Inventory.OneWindow.On) Check22(cs.ListOpen, $"FORCED: its list is opened by the gate's own call, he stands {Flat(T.Player.transform.position - cs.BenchAt).magnitude:0.0} m from it");
                else // play.one_window (PACK-WINDOW-1, Lead 1 Jan): the bench opens the ONE window, the way he plays; its recipes must be in it
                {
                    var win = GE.Survival.Hud.GameHud.Get() ? GE.Survival.Hud.GameHud.Get().Window : null; var bk = win ? win.Book : null; int bi = bk != null ? bk.Stations.FindIndex(s => s.Id == "bench") : -1;
                    var atBench = bk != null ? bk.Listed().FindAll(r => r.Station == "bench") : new System.Collections.Generic.List<GE.Survival.Inventory.Make.Recipe>(); int inTabs = atBench.FindAll(r => win.TabOf(r.Id) >= 0).Count;
                    Check22(win && win.Open && inv.PackShown, $"FORCED: the bench opens the one window by the gate's own call (window open {(win ? win.Open : false)}, pack {inv.PackShown}), he stands {Flat(T.Player.transform.position - cs.BenchAt).magnitude:0.0} m from it");
                    Check22(bi >= 0 && win.StationLit(bi) && atBench.Count > 0 && inTabs == atBench.Count, $"FORCED: the bench's recipes are in it: its BENCH mark lit {(bi >= 0 && win && win.StationLit(bi))}, {inTabs} of {atBench.Count} bench recipes in its tabs ({string.Join(", ", atBench.ConvertAll(r => r.Id))})");
                    yield return Tap(LoopModes.PackKey); yield return Go(0.4f); Check22(!inv.PackShown && !(win && win.Open), $"{LoopModes.PackKey} on the one window: it closes (pack {inv.PackShown})");
                }
            }
            if (cs && cs.ListOpen && !GE.Survival.Inventory.OneWindow.On) // the old list's own keys
            {
                bool outWas = LoopModes.WeaponOut; if (want) { yield return Tap(Key.Tab); yield return Go(0.4f); Check22(cs.ListOpen && !inv.PackShown && LoopModes.WeaponOut == outWas, $"Tab on the open list: it stays open, no pack, no change of mode (list {cs.ListOpen}, pack {inv.PackShown}, {Is()})"); }
                yield return Tap(LoopModes.PackKey); yield return Go(0.4f); Check22(!cs.ListOpen && inv.PackShown, $"{LoopModes.PackKey} on the open list: it closes and the pack opens (list {cs.ListOpen}, pack {inv.PackShown})");
                yield return Tap(LoopModes.PackKey); yield return Go(0.3f); Check22(!inv.PackShown, $"{LoopModes.PackKey} again: the pack closes");
            }
            Core.CursorGate.Driven = oldGate; In5.End(); Time.captureFramerate = 0;
        }
    }
}
