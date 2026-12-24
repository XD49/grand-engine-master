using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GE.Survival.Camp;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.WatchGaze;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.CrashWatch.EditorTools
{
    // CLOTHES-CW-1 (Office Coder, Lead 12-24): can he make the warm clothes in the crash world, and does the dry way to sleeper 1 then stay warm?
    // BATCH:  Unity.exe -batchmode -nographics -projectPath GrandEngine -executeMethod GE.Survival.CrashWatch.EditorTools.CwProbe.RunAndQuit -cw31 -cwSeed 1 [-cwClothes 0] [-cwRun N]
    // From the director's start line (the switches thrown as cw30 does), 12:00. Real keys and the mouse only, nothing keeps him alive.
    // -cwClothes 1 (default): the coat (hold F), the axe (F), three cloth scraps (hold F on the dead), one thin tree felled (the axe, the left mouse),
    //   the bench (Tab, a click on BENCH, F), four pieces of thin dead wood into it (F), F on the bench makes the clothes, then the dry way.
    // -cwClothes 0: the coat only, then the same dry way.
    // The dry way: LD-PLAY-MAP-3 (main), seed 1 place 1, its points in the game's numbers; the ice is crossed 15 m west of the straight line.
    // Every 10 s of the walk: warmth, feels-like, wind (open and on him), height. Writes reports/office/clothes-cw-1/.
    public static partial class CwProbe
    {
        static bool Cw31 => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cw31") >= 0;
        static bool Make31 => ArgF(System.Environment.GetCommandLineArgs(), "-cwClothes", 1f) > 0.5f;
        static readonly Vector2[] dry31 = { new Vector2(8, -130), new Vector2(-14, 43), new Vector2(-14, 61), new Vector2(2, 98), new Vector2(17, 124), new Vector2(59, 167), new Vector2(64, 189), new Vector2(28, 230) };
        static string Tag31 => Make31 ? "clothes" : "coat";

        static void End31(string how, string detail, string arrival)
        {
            GateInput.Mouse(false); foreach (var k in new[] { Key.W, Key.LeftShift, Key.F, Key.R }) GateInput.Hold(k, false);
            int run = (int)ArgF(System.Environment.GetCommandLineArgs(), "-cwRun", 0f);
            Say($"  batch stand-in use: {InputPump31.Chops} frames of the axe, {InputPump31.Shots} frames of the rifle trigger by the left mouse");
            Say($"RESULT cw31 {Tag31} seed {T.Seed}{(run > 0 ? $" run {run}" : "")}: {how}{(detail.Length > 0 ? " (" + detail + ")" : "")}; {fails22} FAILED; stuck {stuck30} times; walked {walked30:0} m");
            System.IO.File.AppendAllText(outDir + "runs.txt", $"{System.DateTime.Now.ToString("yyyy-MM-dd HH:mm", System.Globalization.CultureInfo.InvariantCulture)} | {Tag31} | seed {T.Seed} run {run} | {how} | {detail} | {arrival} | red lines {fails22} | stuck {stuck30} | walked {walked30:0} m\n");
            GateInput.End(); Pump31(false); Done(fails22 > 0 ? 1 : 0);
        }
        // batch mode (-nographics, no game view): the editor's own input update does not run, so the gate's queued key and mouse events
        // never reach the game. Here only: the Input System on manual updates, pumped once at the very start of each player frame.
        static InputSettings inWas31; static GameObject pump31;
        [DefaultExecutionOrder(-32000)] sealed class InputPump31 : MonoBehaviour { public static int Ticks, WSeen, Chops, Shots; static LoopCraft craft; static LoopInventory inv;
            void Update()
            {
                Ticks++; InputSystem.Update(); if (Keyboard.current != null && Keyboard.current.wKey.isPressed) WSeen++;
                // BATCH STAND-IN: the axe and the rifle read Cursor.lockState == Locked themselves, and batch mode never keeps a locked cursor.
                // The gate's own left mouse (pressed by GateInput, read back here from the game's mouse) goes in by the game's gate hooks instead.
                if (!craft) craft = Object.FindAnyObjectByType<LoopCraft>(); if (!inv) inv = Object.FindAnyObjectByType<LoopInventory>();
                var ms = Mouse.current; bool lmb = ms != null && ms.leftButton.isPressed, free = !(inv && inv.PackShown) && !(craft && (craft.PlacingBench || craft.ListShown));
                if (craft) { craft.GateChop = lmb && free && craft.AxeInHand; if (craft.GateChop) Chops++; }
                GE.Survival.Loop.GunPlay.LoopGun.GateHold = lmb && free && !(craft && craft.AxeInHand); if (GE.Survival.Loop.GunPlay.LoopGun.GateHold) Shots++;
                if (ms != null && ms.leftButton.wasPressedThisFrame && free && !(craft && craft.AxeInHand)) GE.Survival.Loop.GunPlay.LoopGun.GateTrigger = true;
            } }
        static void Pump31(bool on)
        {
            if (!Application.isBatchMode) return;
            if (on && pump31 == null)
            {
                inWas31 = InputSystem.settings; var mine = Object.Instantiate(InputSystem.settings); mine.updateMode = InputSettings.UpdateMode.ProcessEventsManually; InputSystem.settings = mine;
                pump31 = new GameObject("gate input pump (batch)"); pump31.hideFlags = HideFlags.HideAndDontSave; pump31.AddComponent<InputPump31>(); GE.Survival.Core.CursorGate.Driven = true; // no window to lock the cursor in batch mode: the gate stands for the click that locks it
            }
            else if (!on && pump31 != null) { Object.DestroyImmediate(pump31); pump31 = null; if (inWas31) InputSystem.settings = inWas31; GE.Survival.Core.CursorGate.Driven = false; GE.Survival.Loop.GunPlay.LoopGun.GateHold = false; GE.Survival.Loop.GunPlay.LoopGun.GateTrigger = false; }
        }
        // a short walk at the crash (no running): a machine within 9 m is fought first; stuck, he goes back out by the wake spot, then round by a side
        static IEnumerator Go31(Vector3 to, float within, float maxS)
        {
            var r = CrashWatchRig.I; var sp = r.SpawnAt; var pl = T.Player.transform; float t0 = Time.time; int detour = 0;
            while (!Dead30 && Time.time - t0 < maxS)
            {
                yield return Go30(to, within, Mathf.Max(5f, maxS - (Time.time - t0)), false, false, () => { Nearest30(pl.position, out float bd); return bd < 9f; });
                if (go30Ok || Dead30) yield break;
                if (go30Why == "stopped") { yield return Fight31(); continue; }
                if (!go30Why.StartsWith("stuck") || detour >= 3) yield break;
                detour++; var me = pl.position; var side = Vector3.Cross(Vector3.up, Flat(to - me).normalized) * (detour == 2 ? -12f : 12f);
                var via = detour == 1 ? sp : Vector3.Lerp(me, to, 0.3f) + side; via.y = r.GroundY(via.x, via.z);
                Say($"    stuck on the way to ({to.x:0}, {to.z:0}): round by ({via.x:0}, {via.z:0}) ({(detour == 1 ? "back out by the wake spot" : "a side")})");
                yield return Go30(via, 1.5f, 40f, false, false, () => { Nearest30(pl.position, out float bd); return bd < 9f; });
                if (go30Why == "stopped") yield return Fight31();
            }
        }
        // the rifle out (empty hands) for a fight, then back to what was in the hands is not needed: the gate picks again when it needs the axe
        static IEnumerator Fight31()
        {
            var inv = Object.FindAnyObjectByType<LoopInventory>();
            if (W.Hands.Count > 0) { yield return GateInput.Tap(Key.Q); yield return Seconds(0.3f); }
            if (inv && inv.Inv.Selected >= 0) { yield return GateInput.Tap(GateInput.Digit(inv.Inv.Selected)); yield return Seconds(0.4f); }
            Nearest30(T.Player.transform.position, out float bd0); Say($"    a machine {bd0:0.0} m off in '{phase30}': the rifle out (hands {W.Hands.Count}), a fight"); fights31++; yield return Fight30(14f, 25f);
        }
        static int fights31, trees31, sides31;
        // hold F on a place in the wreck (Search30's way), by Go31: it fights and goes round
        static IEnumerator Search31(CrashWatchSearch.Spot ms, string what)
        {
            var S = CrashWatchRig.I.S; var cam = T.Camera; var pl = T.Player.transform; float t2 = Time.time;
            for (int tries = 0; tries < 4 && !ms.Searched && !Dead30; tries++)
            {
                var by = ms.At + Quaternion.Euler(0f, tries * 90f, 0f) * Flat(pl.position - ms.At).normalized * 1.2f; by.y = pl.position.y;
                yield return Go31(by, 0.5f, 90f); if (Dead30) yield break; yield return GateInput.LookAt(cam, ms.At, 2f, 200); yield return Seconds(0.2f);
                GateInput.Hold(Key.F, true); float th = Time.time; while (Time.time - th < S.searchHoldS + 1.0f && !ms.Searched) { Aim30(cam, ms.At, 2f); yield return null; }
                GateInput.Hold(Key.F, false); yield return Seconds(0.4f);
                if (!ms.Searched) Say($"  search try {tries + 1} for {what}: not searched; he is {Flat(pl.position - ms.At).magnitude:0.0} m from it ({pl.position.y - ms.At.y:+0.0;-0.0} m in height); {go30Why}");
            }
            Say($"  {what}: '{ms.Row.name}', {Flat(ms.At - CrashWatchRig.I.SpawnAt).magnitude:0} m from the wake spot; the search took {Time.time - t2:0} s; found: '{ms.Got}'");
        }
        // a standing tree felled as a player does it (cw30's way): beside it, the axe from the bar, the crosshair on the notch, the left mouse held
        static bool felled31; static int fights31T;
        static IEnumerator Fell31(WoodAxe.Standing tree, int axeSlot)
        {
            var axe = Object.FindAnyObjectByType<WoodAxe>(); var craft = Object.FindAnyObjectByType<LoopCraft>(); var cam = T.Camera; var pl = T.Player.transform;
            int fell0 = axe.Felled; float tTree = Time.time; felled31 = false;
            while (!Dead30 && Time.time - tTree < 300f && axe.Trees.Contains(tree) && !tree.Falling)
            {
                yield return Go31(tree.At, 1.7f, 120f); if (!go30Ok) break;
                if (!craft.AxeInHand) { yield return GateInput.Tap(GateInput.Digit(axeSlot)); float t = Time.time; while (!craft.AxeInHand && Time.time - t < 2f) yield return null; }
                if (!craft.AxeInHand) { Say($"  the axe did not come into the hand with key {axeSlot + 1}"); break; }
                var notch = tree.At + Vector3.up * 0.5f; yield return GateInput.LookAt(cam, notch, 1.2f, 200); yield return Seconds(0.2f);
                GateInput.Mouse(true); float tc = Time.time; int swHere = axe.SwingsFell;
                while (!Dead30 && axe.Trees.Contains(tree) && !tree.Falling && Time.time - tc < 90f) { Aim30(cam, notch, 1.5f); Nearest30(pl.position, out float bd); if (bd < 6f) break; if (Time.time - tc > 8f && axe.SwingsFell == swHere) break; yield return null; }
                GateInput.Mouse(false); yield return Seconds(0.2f);
                { Nearest30(pl.position, out float bdF); if (bdF < 9f && !Dead30) { fights31T++; yield return Fight31(); continue; } }
                if (axe.SwingsFell == swHere && axe.Trees.Contains(tree) && !tree.Falling) { Say($"  8 s of the left mouse and no strike on the tree; axe in hand {craft.AxeInHand}, guide on it {axe.OnTree == tree}; '{W.LastSay}'"); break; }
            }
            { float t = Time.time; while (axe.Trees.Contains(tree) && tree.Falling && Time.time - t < 12f) yield return null; } yield return Seconds(0.5f);
            felled31 = axe.Felled > fell0 && !axe.Trees.Contains(tree);
        }
        static IEnumerator Died31()
        {
            GateInput.Mouse(false); foreach (var k in new[] { Key.W, Key.LeftShift, Key.F, Key.R }) GateInput.Hold(k, false);
            var r = CrashWatchRig.I; var at = T.Player.transform.position; Nearest30(at, out float bd);
            string cause = cb30.Cause ?? ""; float t = Time.time; while (cb30.Deaths == deaths30 && Time.time - t < 25f) { if (string.IsNullOrEmpty(cause)) cause = cb30.Cause ?? ""; yield return null; }
            if (string.IsNullOrEmpty(cause)) cause = cb30.Cause ?? "no cause given";
            Say($"DIED in '{phase30}': cause '{cause}'; where ({at.x:0}, {at.z:0}), {Flat(at - r.SpawnAt).magnitude:0} m from the crash; the nearest machine {(bd > 1e8f ? "none" : bd.ToString("0.0") + " m")}; it is {O.Clock.Face}");
            End31("DEAD", $"in '{phase30}': {cause}", "did not arrive");
        }
        // one line of the cold: warmth, feels-like, wind, height
        static string Cold31(Vector3 sp)
        {
            var sn = O.Snow; var rd = sn.Now; var pl = T.Player; var gp = pl.transform.position; var gr = T.Ground;
            float wd = pl.WaterHere, ice = gr != null ? gr.IceThickness(gp.x, gp.z) : 0f; string on = wd > 0.02f ? "OPEN WATER" : ice >= 0.05f ? $"ice {ice * 100f:0} cm" : "land";
            return $"warmth {cb30.Warmth:0}, health {cb30.Health:0}, feels {cb30.FeltNow:0.0} C (air {rd.AirC:0.0}, clothes {rd.ClothesC:+0;-0}, wet {-rd.WetC:+0.0;-0.0}), warmth rate {cb30.RateNow:+0.00;-0.00}/s; wind open {sn.Weather.WindMs:0.0} m/s, on him {rd.WindMs:0.0} m/s (shelter {rd.Shelter:0.00}); height {gp.y:0.0} m ({gp.y - sp.y:+0.0;-0.0} on the crash); at ({gp.x:0}, {gp.z:0}) on {on}, wet {pl.Wet:0.00}; {O.Clock.Face}";
        }
        // F on the bench (ghost or built), as a player does it: beside it, the crosshair on it, F
        static IEnumerator BenchF31(LoopCraft craft)
        {
            var b = craft.TheBench; var cam = T.Camera; var pl = T.Player.transform; var r = CrashWatchRig.I; var mid = b.At + Vector3.up * 0.35f;
            for (int tries = 0; tries < 4; tries++)
            {
                var by = b.At + Quaternion.Euler(0f, tries * 70f, 0f) * Flat(pl.position - b.At).normalized * 1.5f; by.y = r.GroundY(by.x, by.z);
                if (Flat(pl.position - b.At).magnitude > 2.2f || tries > 0) yield return Go31(by, 0.35f, 40f);
                yield return GateInput.LookAt(cam, mid, 1.5f, 200); yield return Seconds(0.15f);
                bool on = craft.BenchOnCrosshair(out _), aimed = craft.BenchAimed();
                if (!on || !aimed) { Say($"  bench try {tries + 1}: the crosshair on it {on}, in reach and looked at {aimed}; {Flat(pl.position - b.At).magnitude:0.0} m from it; wood aimed {(W.Aimed != null ? W.Aimed.Name : "none")}"); continue; }
                int h0 = W.Hands.Count; string live = W.Hands.Count > 0 ? W.Hands[W.Hands.Count - 1].Name : "nothing"; yield return GateInput.Tap(Key.F); yield return Seconds(0.3f);
                if (craft.TheBench != null && !craft.TheBench.Built && W.Hands.Count >= h0 && h0 > 0) Say($"    F on the bench with {h0} in the hands (top: {live}): still {W.Hands.Count}; '{craft.Hint}'"); yield break;
            }
        }

        static IEnumerator Run31()
        {
            fails22 = 0; stuck30 = 0; walked30 = 0f; fights31 = 0; sides31 = 0; phase30 = "the start";
            yield return Up6(); var r = CrashWatchRig.I; var g = GazeRig.I;
            { float t = Time.time; while ((g == null || !g.Ready) && Time.time - t < 60f) { g = GazeRig.I; yield return null; } }
            { float t = Time.time; while ((WorldPlayer.I == null || !WorldPlayer.I.Rig || !WorldPlayer.I.Rig.Mix || CrashWatchPatrol.I == null || !CrashWatchPatrol.I.Armed || CrashWatchSleepers.Made.Count == 0 || !r.AxeLaid) && Time.time - t < 240f) yield return null; }
            var wp = WorldPlayer.I; var pat = CrashWatchPatrol.I; var inv = Object.FindAnyObjectByType<LoopInventory>(); var craft = Object.FindAnyObjectByType<LoopCraft>(); var axe = Object.FindAnyObjectByType<WoodAxe>(); cb30 = Object.FindAnyObjectByType<ColdBody>();
            Say($"=== CLOTHES-CW-1 ({Tag31}), seed {(T ? T.Seed : -1)}: from the start line at 12:00, real keys and the mouse, nothing keeps him alive; batch mode {Application.isBatchMode}, screen {Screen.width}x{Screen.height} ===");
            if (wp == null || !wp.Rig || r == null || !r.CrashLaid || !pat || !pat.Gun || inv == null || inv.Inv == null || !craft || !axe || !cb30 || CrashWatchSleepers.Made.Count == 0) { Say($"the world did not come up whole: no run (player {wp != null}, crash {r != null && r.CrashLaid}, rifle {pat && pat.Gun}, pack {inv != null}, craft {craft != null}, axe {axe != null}, body {cb30 != null}, sleepers {CrashWatchSleepers.Made.Count})"); fails22++; End31("FAULT", "the world did not come up", ""); yield break; }
            var gun = pat.Gun; var cam = T.Camera; var pl = T.Player.transform; var S = r.S; var sp = r.SpawnAt; deaths30 = cb30.Deaths;
            var sl = CrashWatchSleepers.Made[0]; var fz = Object.FindAnyObjectByType<FrozenDead>();
            O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 12f)); Say("  FORCED: the clock set from 20:00 to 12:00 by the gate, as the cw30 walk gate does (the brief: from the start line at 12:00)");
            Time.captureFramerate = 30; yield return Seconds(2f);
            Pump31(true); GateInput.Begin(); yield return null; yield return null; yield return GateInput.Click(); yield return null;
            { GateInput.Hold(Key.W, true); yield return null; yield return null; yield return null; bool wDown = Keyboard.current != null && Keyboard.current.wKey.isPressed; GateInput.Hold(Key.W, false); yield return null; yield return null;
              Say($"  input: batch {Application.isBatchMode}, update mode {InputSystem.settings.updateMode}, pumped {pump31 != null} ({InputPump31.Ticks} pump frames), focused {Application.isFocused}, background {InputSystem.settings.backgroundBehavior}, editor play {InputSystem.settings.editorInputBehaviorInPlayMode}; the gate's W reads down in the game's keyboard: {wDown} (current keyboard '{(Keyboard.current != null ? Keyboard.current.name : "none")}', enabled {(Keyboard.current != null && Keyboard.current.enabled)}, {InputSystem.devices.Count} devices)");
              if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwInputOnly") >= 0)
              {
                  var k = Keyboard.current; string tr = "";
                  try { InputSystem.QueueStateEvent(k, new UnityEngine.InputSystem.LowLevel.KeyboardState(Key.W)); InputSystem.Update(); tr += $"queue + Update(): W {k.wKey.isPressed}; "; } catch (System.Exception e) { tr += $"Update() threw {e.GetType().Name}: {e.Message}; "; }
                  tr += "";
                  try { UnityEngine.InputSystem.LowLevel.InputState.Change(k, new UnityEngine.InputSystem.LowLevel.KeyboardState(Key.W)); tr += $"InputState.Change: W {k.wKey.isPressed}; "; } catch (System.Exception e) { tr += $"Change threw {e.GetType().Name}: {e.Message}; "; }
                  yield return null; tr += $"next frame: W {k.wKey.isPressed}; ";
                  var p0 = T.Player.transform.position; int ws0 = InputPump31.WSeen, tk0 = InputPump31.Ticks; float yaw0 = T.Camera.Yaw; GateInput.Hold(Key.W, true); float t2 = Time.time; while (Time.time - t2 < 2f) { GateInput.MoveDelta(new Vector2(20f, 0f)); yield return null; } GateInput.Hold(Key.W, false); yield return null; yield return null;
                  var lw = Cursor.lockState; Cursor.lockState = CursorLockMode.Locked; yield return null; yield return null; tr += $"cursor was {lw}, set Locked by script reads {Cursor.lockState} two frames on; "; tr += $"W held 2 s by the gate: walked {Flat(T.Player.transform.position - p0).magnitude:0.00} m, the pump saw W on {InputPump31.WSeen - ws0} of {InputPump31.Ticks - tk0} frames; mouse turned the camera {Mathf.DeltaAngle(yaw0, T.Camera.Yaw):0.0} deg; cursor gate {GE.Survival.Core.CursorGate.Locked}";
                  Say("  input trials: " + tr); End31("INPUT CHECK", "", ""); yield break;
              } }
            if (Application.isBatchMode) Say("  BATCH STAND-IN (not a window): the Input System pumped once a frame; the cursor-lock check passed by CursorGate.Driven (the walker's look), LoopCraft.GateChop (the axe) and LoopGun.GateHold/GateTrigger (the rifle), each set only while the gate's own left mouse is down. Keys, the mouse movement and the mouse button are the gate's real device input.");
            Say($"  he wakes {Flat(pl.position - sp).magnitude:0.0} m from the wake spot at ({sp.x:0}, {sp.z:0}); the Level Designer's first point (8, -130) is {Flat(new Vector3(8f, 0f, -130f) - sp).magnitude:0} m from it; sleeper 1 at ({sl.transform.position.x:0}, {sl.transform.position.z:0}), {Flat(sl.transform.position - sp).magnitude:0} m");
            Say($"  at the start: {Cold31(sp)}; the pack holds {inv.Inv.Total} things; scraps {inv.Inv.CountOf("scrap")}; the bench rule {(craft.SticksBench ? "STICKS" : $"{craft.BenchNeed} pieces of thin dead wood")}; the clothes {(fz ? $"+{fz.settings.frozen.clothesC:0} C for {fz.settings.frozen.scrapsForClothes} scraps" : "NO FrozenDead in the world")}");
            Check22(fz != null && LoopCraft.BenchHook != null, $"0: the clothes rule is in the crash world (FrozenDead {(fz != null)}, the bench makes clothes {(LoopCraft.BenchHook != null)})");
            float tStart = Time.time; var search = CrashWatchSearch.I;
            { float t = Time.time; while (search && !search.Laid && Time.time - t < 45f) yield return null; }

            // ===== 1. the coat =====
            phase30 = "the coat"; CrashWatchSearch.Spot coat = null; if (search) foreach (var x in search.Spots) foreach (var q in x.Left) if (q.word == "coat") coat = x;
            if (coat != null) { yield return Search31(coat, "the coat"); Check22(FrozenDead.CoatC > 0f, $"1: hold F on the crewman in the seat row gives the coat (+{FrozenDead.CoatC:0} C) at {Time.time - tStart:0} s"); }
            else { Say("  no place in the wreck holds a coat"); fails22++; }
            if (Dead30) { yield return Died31(); yield break; }
            string made = "coat only";

            if (Make31)
            {
                // ===== 2. the axe =====
                phase30 = "taking the axe";
                for (int tries = 0; tries < 3 && !r.AxeTaken && !Dead30; tries++)
                {
                    var by = r.AxeAt + Quaternion.Euler(0f, tries * 120f, 0f) * Flat(pl.position - r.AxeAt).normalized * 1.0f; by.y = r.GroundY(by.x, by.z);
                    yield return Go31(by, 0.4f, 40f); yield return GateInput.LookAt(cam, r.AxeAt + Vector3.up * 0.1f, 1.5f, 200); yield return Seconds(0.2f);
                    yield return GateInput.Tap(Key.F); yield return Seconds(0.4f);
                }
                int axeSlot = -1; for (int i = 0; i < inv.Inv.BarSlots; i++) if (inv.Inv.Slots[i].Id == "axe") axeSlot = i;
                Check22(r.AxeTaken && axeSlot >= 0, $"2: F takes the axe (bar place {axeSlot + 1}) at {Time.time - tStart:0} s");
                if (inv.Inv.Selected >= 0) { yield return GateInput.Tap(GateInput.Digit(inv.Inv.Selected)); yield return Seconds(0.3f); }
                if (Dead30) { yield return Died31(); yield break; }

                // ===== 3. the cloth: the nearest dead that hold it, until he has the scraps =====
                phase30 = "searching for cloth"; float tCloth = Time.time; int need = fz.settings.frozen.scrapsForClothes, searched = 0;
                var left = search.Spots.Where(x => !x.Searched && x.Left.Any(q => q.word == "cloth")).ToList();
                Say($"  cloth is held by {left.Count} places in the wreck: {string.Join("; ", left.Select(x => $"'{x.Row.name}' {Flat(x.At - sp).magnitude:0} m from the wake spot"))}");
                while (inv.Inv.CountOf("scrap") < need && left.Count > 0 && !Dead30)
                {
                    var me = pl.position; var nx = left.OrderBy(x => Flat(x.At - me).magnitude).First(); left.Remove(nx);
                    int s0 = inv.Inv.CountOf("scrap"); yield return Search31(nx, "cloth"); searched++;
                    if (!Dead30 && inv.Inv.CountOf("scrap") < need) { var out1 = sp; out1.y = r.GroundY(out1.x, out1.z); yield return Go31(out1, 1.5f, 60f); } // out of the wreck the way he came in
                    Say($"    scraps {s0} -> {inv.Inv.CountOf("scrap")}; the pack holds {inv.Inv.Total} things; '{search.LastSaid}'");
                }
                if (Dead30) { yield return Died31(); yield break; }
                int scraps = inv.Inv.CountOf("scrap");
                Check22(scraps >= need, $"3: hold F on the dead gives {scraps} cloth scraps (needs {need}) from {searched} searches in {Time.time - tCloth:0} s (at {Time.time - tStart:0} s)");
                if (scraps < need) { End31("FAULT", $"only {scraps} of {need} scraps", ""); yield break; }

                // ===== 4. one thin tree near the crash =====
                phase30 = "felling a tree"; float tTree = Time.time;
                WoodAxe.Standing tree = null; { float bc = 1e9f; foreach (var t in axe.Trees) { if (t == null || t.Falling || !t.Go) continue; float d = Flat(t.At - pl.position).magnitude; if (d > 120f) continue; float c = d + t.Need * 2f; if (c < bc) { bc = c; tree = t; } } }
                Check22(tree != null, $"4: a tree he can fell stands within 120 m ({(tree != null ? $"{Flat(tree.At - pl.position).magnitude:0} m off, {tree.ButtCm:0} cm thick, {tree.H:0.0} m tall, {tree.Need} strikes" : "none")})");
                if (tree == null) { End31("FAULT", "no tree to fell", ""); yield break; }
                var before = new HashSet<WoodPiece>(W.W.Pieces); int fell0 = axe.Felled, sw0 = axe.SwingsFell, fightsT = 0;
                while (!Dead30 && Time.time - tTree < 300f && axe.Trees.Contains(tree) && !tree.Falling)
                {
                    yield return Go30(tree.At, 1.7f, 120f, true, false, () => { Nearest30(pl.position, out float bd); return bd < 8f; });
                    if (go30Why == "stopped") { fightsT++; if (inv.Inv.Selected >= 0) { yield return GateInput.Tap(GateInput.Digit(inv.Inv.Selected)); yield return Seconds(0.4f); } yield return Fight30(14f, 25f); continue; }
                    if (!go30Ok) break;
                    if (!craft.AxeInHand) { yield return GateInput.Tap(GateInput.Digit(axeSlot)); float t = Time.time; while (!craft.AxeInHand && Time.time - t < 2f) yield return null; }
                    if (!craft.AxeInHand) { Say($"  the axe did not come into the hand with key {axeSlot + 1}"); break; }
                    var notch = tree.At + Vector3.up * 0.5f; yield return GateInput.LookAt(cam, notch, 1.2f, 200); yield return Seconds(0.2f);
                    GateInput.Mouse(true); float tc = Time.time; int swHere = axe.SwingsFell;
                    while (!Dead30 && axe.Trees.Contains(tree) && !tree.Falling && Time.time - tc < 90f)
                    {
                        Aim30(cam, notch, 1.5f); Nearest30(pl.position, out float bd); if (bd < 6f) break;
                        if (Time.time - tc > 8f && axe.SwingsFell == swHere) break;
                        yield return null;
                    }
                    GateInput.Mouse(false); yield return Seconds(0.2f);
                    { Nearest30(pl.position, out float bdF); if (bdF < 8f && !Dead30) { fightsT++; if (inv.Inv.Selected >= 0) { yield return GateInput.Tap(GateInput.Digit(inv.Inv.Selected)); yield return Seconds(0.4f); } yield return Fight30(14f, 25f); continue; } }
                    if (axe.SwingsFell == swHere && axe.Trees.Contains(tree) && !tree.Falling) { Say($"  8 s of the left mouse and no strike on the tree; axe in hand {craft.AxeInHand}, guide on it {axe.OnTree == tree}; '{W.LastSay}'"); break; }
                }
                { float t = Time.time; while (axe.Trees.Contains(tree) && tree.Falling && Time.time - t < 12f) yield return null; } yield return Seconds(0.5f);
                if (Dead30) { yield return Died31(); yield break; }
                bool felled = axe.Felled > fell0 && !axe.Trees.Contains(tree);
                var fresh = W.W.Pieces.Where(p => !before.Contains(p) && Flat(p.Mid - tree.At).magnitude < tree.H + 4f).ToList(); // the felled tree's, not wood the land laid as he walked
                var fit = fresh.Where(p => craft.BenchPiece(p, out _)).ToList();
                Check22(felled, $"4: the axe and the left mouse fell it: {axe.SwingsFell - sw0} strikes in {Time.time - tTree:0} s, {fightsT} fights; {fresh.Count} pieces, {fit.Count} fit the bench ({string.Join(", ", fit.GroupBy(p => p.Name).Select(x => x.Count() + " " + x.Key))}) (at {Time.time - tStart:0} s)");
                if (inv.Inv.Selected >= 0) { yield return GateInput.Tap(GateInput.Digit(inv.Inv.Selected)); yield return Seconds(0.4f); }
                if (!felled) { End31("FAULT", "the tree did not fall", ""); yield break; }
                var treeAt = tree.At; float treeR = tree.H + 4f; WoodPiece trunk = fresh.OrderByDescending(p => p.Len * p.Cm).FirstOrDefault();
                fit = fit.Where(p => p.Len <= 1.25f).ToList(); // pieces he carries to the bench; longer ones are cut first

                // ===== 5. the bench: Tab, a click on the BENCH row, F sets the ghost =====
                phase30 = "setting the bench"; float tBench = Time.time;
                var heart = trunk != null ? trunk.Mid : treeAt; var stand = heart + Flat(sp - heart).normalized * 3f; stand.y = r.GroundY(stand.x, stand.z);
                yield return Go31(stand, 0.6f, 60f);
                yield return GateInput.LookAt(cam, pl.position + Flat(sp - heart).normalized * 5f + Vector3.up * 1.2f, 3f, 200);
                if (inv.PackShown) yield return GateInput.Tap(Key.Tab);
                yield return GateInput.Tap(Key.Tab); yield return null; bool packOpen = inv.PackShown;
                var row = inv.ByHandRect(1);
                if (row) yield return GateInput.ClickOn(row, null); yield return null; yield return null;
                bool placing = craft.PlacingBench;
                Check22(packOpen && placing, $"5: Tab opens the pack ({packOpen}) and a click on the BENCH row starts the ghost ({placing}; row {(row ? "found" : "MISSING")}, cursor {Cursor.lockState}, note '{craft.Hint}')");
                if (!placing) { End31("FAULT", "the bench ghost did not start", ""); yield break; }
                yield return Seconds(0.5f); yield return GateInput.Tap(Key.F); yield return Seconds(0.3f);
                Check22(craft.TheBench != null && !craft.PlacingBench, $"5: F sets the bench ghost ({(craft.TheBench != null ? $"{Flat(craft.TheBench.At - pl.position).magnitude:0.0} m ahead" : "none")}; '{craft.Hint}')");
                if (craft.TheBench == null || craft.PlacingBench) { End31("FAULT", "the bench ghost was not set", ""); yield break; }

                // ===== 5b. the trunk cut to the ghost's length: the axe on the lying stem, the ring at 1 m from its end, the left mouse held =====
                phase30 = "cutting the trunk for the bench"; float tCut = Time.time; int cuts = 0, cutTries = 0; trees31 = 1;
                while (!Dead30 && fit.Count < craft.BenchNeed && cutTries < 14 && Time.time - tCut < 420f)
                {
                    var stem = W.W.Pieces.Where(p => Flat(p.Mid - treeAt).magnitude < treeR && p.Len >= craft.settings.benchPieceLenM + 0.3f && p.Cm >= craft.settings.benchPieceCm.x && !p.Held && !p.AnyHot && !fit.Contains(p)).OrderByDescending(p => p.Len * p.Cm).FirstOrDefault();
                    if (stem == null && trees31 < 3)
                    {   // the first tree is used up: the next standing tree nearest the bench
                        var bAt = craft.TheBench.At; WoodAxe.Standing t2 = null; float bc = 1e9f; foreach (var t in axe.Trees) { if (t == null || t.Falling || !t.Go) continue; float c = Flat(t.At - bAt).magnitude + t.Need * 2f; if (c < bc) { bc = c; t2 = t; } }
                        if (t2 == null) { Say("  no standing tree left to fell"); break; }
                        Say($"  the trunk is used up with {fit.Count} pieces: another tree, {Flat(t2.At - bAt).magnitude:0} m from the bench, {t2.ButtCm:0} cm, {t2.H:0.0} m, {t2.Need} strikes");
                        yield return Fell31(t2, axeSlot); trees31++; if (Dead30) break; if (!felled31) { Say("  the next tree did not fall"); break; }
                        treeAt = t2.At; treeR = t2.H + 4f; continue;
                    }
                    if (stem == null) { Say($"  no lying stem of {craft.settings.benchPieceLenM + 0.3f:0.0} m or more left to cut"); break; }
                    cutTries++; var ax2 = (stem.B - stem.A).normalized; var mark = stem.A + ax2 * craft.settings.benchPieceLenM; var perp = Vector3.Cross(Vector3.up, Flat(ax2)).normalized;
                    var by = mark + perp * (cutTries % 2 == 1 ? 1.2f : -1.2f); by.y = r.GroundY(by.x, by.z);
                    yield return Go31(by, 0.35f, 40f); if (Dead30) break;
                    if (!craft.AxeInHand) { yield return GateInput.Tap(GateInput.Digit(axeSlot)); float t = Time.time; while (!craft.AxeInHand && Time.time - t < 2f) yield return null; }
                    yield return GateInput.LookAt(cam, mark + Vector3.up * stem.R, 1.0f, 200); yield return Seconds(0.2f);
                    int n0 = W.W.Pieces.Count, sc0 = axe.SwingsCut; bool on = axe.OnPiece == stem;
                    GateInput.Mouse(true); float tc = Time.time;
                    while (!Dead30 && W.W.Pieces.Contains(stem) && Time.time - tc < 40f) { Aim30(cam, mark + Vector3.up * stem.R, 1.0f); if (Time.time - tc > 8f && axe.SwingsCut == sc0) break; Nearest30(pl.position, out float bd); if (bd < 6f) break; yield return null; }
                    GateInput.Mouse(false); yield return Seconds(0.6f);
                    { Nearest30(pl.position, out float bdF); if (bdF < 9f && !Dead30) { yield return Fight31(); continue; } }
                    bool cut = !W.W.Pieces.Contains(stem) || W.W.Pieces.Count > n0; if (cut) cuts++;
                    fit = fit.Union(W.W.Pieces.Where(p => Flat(p.Mid - treeAt).magnitude < treeR && craft.BenchPiece(p, out _) && p.Len <= 1.25f)).Where(p => W.W.Pieces.Contains(p)).ToList();
                    Say($"    cut {cutTries}: the {stem.Name} {stem.Len:0.0} m x {stem.Cm:0} cm, the axe's guide on it {on}, {axe.SwingsCut - sc0} strikes: {(cut ? "cut" : "NOT cut")}; {fit.Count} pieces now fit the bench ({string.Join(", ", fit.Select(p => $"{p.Len:0.0} m x {p.Cm:0} cm"))}); '{W.LastSay}'");
                }
                if (inv.Inv.Selected >= 0) { yield return GateInput.Tap(GateInput.Digit(inv.Inv.Selected)); yield return Seconds(0.4f); }
                if (Dead30) { yield return Died31(); yield break; }
                Check22(fit.Count >= craft.BenchNeed, $"5: the axe cuts the trunk to the ghost's length: {cuts} cuts in {Time.time - tCut:0} s; {fit.Count} pieces fit the bench, {craft.BenchNeed} needed; {trees31} trees felled (at {Time.time - tStart:0} s)");
                if (fit.Count < craft.BenchNeed) { End31("FAULT", $"{fit.Count} bench pieces of {craft.BenchNeed}", ""); yield break; }

                // ===== 6. four pieces of thin dead wood into it: F takes each (the pack or the arms), F on the bench lays it =====
                phase30 = "building the bench"; var b = craft.TheBench; int laidTries = 0; string notes = "";
                var order = fit.OrderBy(p => p.Len <= 1.0f && p.Kg <= 1.5f ? 0 : 1).ThenBy(p => Flat(p.Mid - b.At).magnitude).ToList();
                var queue = new Queue<WoodPiece>(order); var tried = new Dictionary<WoodPiece, int>();
                while (queue.Count > 0)
                {
                    var p = queue.Dequeue(); tried[p] = tried.TryGetValue(p, out int tn) ? tn + 1 : 1;
                    if (Dead30 || b.Built || laidTries > 14) break;
                    if (!W.W.Pieces.Contains(p) && !W.Hands.Contains(p) && inv.Inv.Slots.All(sl2 => sl2.Empty || !sl2.Things.Contains(p))) continue; // gone (laid, or burnt)
                    int stored = inv.Inv.Total; yield return Take30(p);
                    bool inHands = W.Hands.Contains(p), inPack = !inHands && W.Dragged != p && !W.W.Pieces.Contains(p) && inv.Inv.Total > stored;
                    if (W.Dragged != null) { yield return GateInput.Tap(Key.Q); yield return Seconds(0.3f); notes += $"[{p.Name} dragged, let go] "; continue; }
                    if (!inHands && !inPack) { notes += $"[{p.Name}: not taken: {take30Note}] "; if (tried[p] < 3 && W.W.Pieces.Contains(p)) queue.Enqueue(p); continue; }
                    if (inPack)
                    {   // from the bar into the hand: its bar place
                        int slot = -1; for (int i = 0; i < inv.Inv.BarSlots; i++) if (inv.Inv.Slots[i].Id == LoopInventory.IdOf(p) && !inv.Inv.Slots[i].Empty) slot = i;
                        if (slot < 0) { notes += $"[{p.Name} went into the pack, not on the bar] "; continue; }
                        if (inv.Inv.Selected != slot) yield return GateInput.Tap(GateInput.Digit(slot));
                        float t = Time.time; while (W.Hands.Count == 0 && Time.time - t < 2f) yield return null;
                        if (W.Hands.Count == 0) { notes += $"[bar place {slot + 1}: no wood came into the hand (selected {inv.Inv.Selected + 1}, number keys taken by the gun {LoopInventory.DigitsTaken})] "; continue; }
                    }
                    int f0 = b.Filled; laidTries++; yield return BenchF31(craft);
                    if (b.Filled > f0 || b.Built) Say($"    the bench {b.Filled} / {craft.BenchNeed}: a {p.Name} {p.Cm:0} cm x {p.Len:0.0} m ({(inPack ? "from the bar" : "in the arms")}); '{craft.Hint}'");
                    else { notes += $"[{p.Name} (try {tried[p]}, {(inPack ? "from the bar" : "in the arms")}): F on the bench laid nothing; hands {W.Hands.Count}; '{craft.Hint}' '{W.LastSay}'] "; if (W.Hands.Count > 0) { yield return GateInput.Tap(Key.Q); yield return Seconds(0.3f); } if (tried[p] < 3) queue.Enqueue(p); }
                    yield return Seconds(0.2f); // the bar brings its next piece up by itself: the same number key puts it back, then the hands are empty for the next F
                    if (inv.Inv.Selected >= 0) { yield return GateInput.Tap(GateInput.Digit(inv.Inv.Selected)); yield return Seconds(0.3f); }
                    if (W.Hands.Count > 0) { yield return GateInput.Tap(Key.Q); yield return Seconds(0.3f); }
                }
                if (Dead30) { yield return Died31(); yield break; }
                Check22(b.Built, $"6: the bench is built from {b.Filled} pieces carried to it by F in {Time.time - tBench:0} s (at {Time.time - tStart:0} s){(notes.Length > 0 ? "; " + notes : "")}");
                if (!b.Built) { End31("FAULT", "the bench was not built", ""); yield break; }
                if (W.Hands.Count > 0) { yield return GateInput.Tap(Key.Q); yield return Seconds(0.3f); }
                if (inv.Inv.Selected >= 0) { yield return GateInput.Tap(GateInput.Digit(inv.Inv.Selected)); yield return Seconds(0.3f); }
                if (craft.ListShown) { yield return GateInput.Tap(Key.F); yield return Seconds(0.2f); }

                // ===== 7. F on the bench makes the clothes, worn at once =====
                phase30 = "making the clothes"; float warmBefore = SnowRig31;
                for (int tries = 0; tries < 3 && !FrozenDead.ClothesOn && !Dead30; tries++) { yield return BenchF31(craft); if (craft.ListShown && !FrozenDead.ClothesOn) { Say($"  F on the bench showed its list, not the clothes ('{W.LastSay}')"); yield return GateInput.Tap(Key.F); yield return Seconds(0.2f); } }
                Check22(FrozenDead.ClothesOn && SnowRig31 == fz.settings.frozen.clothesC, $"7: F on the built bench makes the clothes and he wears them (on {FrozenDead.ClothesOn}; worn {warmBefore:+0;-0} -> {SnowRig31:+0;-0} C; scraps left {inv.Inv.CountOf("scrap")}; '{W.LastSay}') at {Time.time - tStart:0} s of play, {O.Clock.Face}");
                if (!FrozenDead.ClothesOn) { End31("FAULT", "the clothes were not made", ""); yield break; }
                made = $"clothes made at {Time.time - tStart:0} s ({(Time.time - tStart) / 60f:0.0} min), {O.Clock.Face}";
                Say($"  {made}; {Cold31(sp)}");
            }
            if (W.Hands.Count > 0) { yield return GateInput.Tap(Key.Q); yield return Seconds(0.3f); }
            if (inv.Inv.Selected >= 0) { yield return GateInput.Tap(GateInput.Digit(inv.Inv.Selected)); yield return Seconds(0.3f); } // hands empty: the rifle

            // ===== 8. the dry way to sleeper 1 =====
            phase30 = "the dry way to sleeper 1"; float tWalk = Time.time, w0 = walked30, logT = -99f, warm0 = cb30.Warmth, warmLow = cb30.Warmth, feltLow = 99f, deepest = 0f, wettest = 0f; int fights = 0, stuck0 = stuck30;
            Say($"  the walk starts at {O.Clock.Face}, {Flat(pl.position - sp).magnitude:0} m from the wake spot, wearing {(FrozenDead.ClothesOn ? "the made clothes" : FrozenDead.CoatC > 0f ? "the coat" : "nothing")} ({SnowRig31:+0;-0} C)");
            var pts = dry31.Skip(1).Select(v => { var p3 = new Vector3(v.x, 0f, v.y); p3.y = r.GroundY(p3.x, p3.z); return p3; }).ToList();
            var slAt = sl.transform.position; pts.Add(slAt - Flat(slAt - pts[pts.Count - 1]).normalized * 6f);
            System.Func<bool> watch = () =>
            {
                if (Time.time - logT >= 10f) { logT = Time.time; Say($"  walk {Time.time - tWalk:0} s, {Flat(pl.position - slAt).magnitude:0} m to sleeper 1: {Cold31(sp)}"); }
                warmLow = Mathf.Min(warmLow, cb30.Warmth); feltLow = Mathf.Min(feltLow, cb30.FeltNow); deepest = Mathf.Max(deepest, T.Player.WaterHere); wettest = Mathf.Max(wettest, T.Player.Wet);
                Nearest30(pl.position, out float bd); return bd < 9f;
            };
            for (int i = 0; i < pts.Count && !Dead30 && Time.time - tWalk < 900f; i++)
            {
                while (!Dead30 && Time.time - tWalk < 900f)
                {
                    yield return Go30(pts[i], i == pts.Count - 1 ? 2.5f : 4f, 900f - (Time.time - tWalk), true, false, watch);
                    if (go30Why == "stopped") { fights++; yield return Fight30(14f, 25f); continue; }
                    if (go30Why.StartsWith("stuck") && sides31 < 6)
                    {   // a hull, a bank: a step 12 m to one side, then the point again
                        sides31++; var me = pl.position; var via = me + Vector3.Cross(Vector3.up, Flat(pts[i] - me).normalized) * (sides31 % 2 == 1 ? 12f : -12f) - Flat(pts[i] - me).normalized * 3f; via.y = r.GroundY(via.x, via.z);
                        Say($"    stuck on the way to point {i + 2}: a side step to ({via.x:0}, {via.z:0})"); yield return Go30(via, 1.5f, 30f, false, false, watch); continue;
                    }
                    break;
                }
                if (Dead30) break;
                Say($"  point {i + 2} of the dry way {(go30Ok ? "reached" : "NOT reached: " + go30Why)} at {Time.time - tWalk:0} s: {Cold31(sp)}");
                if (!go30Ok) break;
            }
            if (Dead30) { Say($"  the walk until he fell: {walked30 - w0:0} m in {Time.time - tWalk:0} s; lowest warmth {warmLow:0}, lowest feels {feltLow:0.0} C; deepest water {deepest:0.00} m, wettest {wettest:0.00}"); yield return Died31(); yield break; }
            bool there = go30Ok && Flat(pl.position - slAt).magnitude < 10f;
            string arr = $"warmth {warm0:0} -> {cb30.Warmth:0} on arrival (lowest {warmLow:0}), health {cb30.Health:0}, feels {cb30.FeltNow:0.0} C (lowest {feltLow:0.0})";
            Check22(there, $"8: he walks the dry way to sleeper 1: {walked30 - w0:0} m in {Time.time - tWalk:0} s, stuck {stuck30 - stuck0} times, {fights} fights; {arr}; deepest water {deepest:0.00} m, wettest {wettest:0.00}; it is {O.Clock.Face}{(there ? "" : $"; NOT there: {Flat(pl.position - slAt).magnitude:0} m off; {go30Why}")}");
            Say($"  the whole run: {Time.time - tStart:0} s of play ({(Time.time - tStart) / 60f:0.0} min); {made}; {fights31} fights at the crash");
            End31(there ? "ARRIVED" : "FAULT", there ? made : "the walk: " + go30Why, arr);
        }
        static float SnowRig31 => GE.Survival.Snow.SnowRig.ClothesC;
    }
}
