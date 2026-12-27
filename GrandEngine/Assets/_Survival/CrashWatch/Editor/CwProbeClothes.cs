using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GE.Survival.Camp;
using GE.Survival.Core;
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
    // BATCH:  Unity.exe -batchmode -nographics -projectPath GrandEngine -executeMethod GE.Survival.CrashWatch.EditorTools.CwProbe.RunAndQuit -cw40 -cwSeed 1 [-cwClothes 0] [-cwRun N]
    // From the director's start line (the switches thrown as cw30 does), 12:00. Real keys and the mouse only, nothing keeps him alive.
    // -cwClothes 1 (default): the coat (hold F), the axe (F), three cloth scraps (hold F on the dead), one thin tree felled (the axe, the left mouse),
    //   the bench (Tab, a click on BENCH, F), four pieces of thin dead wood into it (F), F on the bench makes the clothes, then the dry way.
    // -cwClothes 0: the coat only, then the same dry way.
    // The dry way: LD-PLAY-MAP-3 (main), seed 1 place 1, its points in the game's numbers; the ice is crossed 15 m west of the straight line.
    // Every 10 s of the walk: warmth, feels-like, wind (open and on him), height. Writes reports/loop/clothes_craft/.
    // CLOTHES-CRAFT-1 (Coder 4): brought over from office/clothes-cw-1 (was -cw31, a number SLEEPER-FIX-1 has now), run in a window with the real
    // mouse, with stills, and following the teaching: the ghost the world sets, the tree that wears the cloth. -cwWalk 1: the dry way after it.
    public static partial class CwProbe
    {
        static bool Cw40 => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cw40") >= 0;
        static bool Make32 => ArgF(System.Environment.GetCommandLineArgs(), "-cwClothes", 1f) > 0.5f;
        static readonly Vector2[] dry32 = { new Vector2(8, -130), new Vector2(-14, 43), new Vector2(-14, 61), new Vector2(2, 98), new Vector2(17, 124), new Vector2(59, 167), new Vector2(64, 189), new Vector2(28, 230) };
        static bool Fell32Asked => ArgF(System.Environment.GetCommandLineArgs(), "-cwFell", 0f) > 0.5f; // 1 = the gate takes the lying tree away: the far, standing tree
        static bool Walk32 => ArgF(System.Environment.GetCommandLineArgs(), "-cwWalk", 0f) > 0.5f;
        // what the player sees, from his own camera, nothing moved (the HUD lines too: a real screen shot)
        static void See32(string name) { ScreenCapture.CaptureScreenshot(outDir + $"seed{seed}_{name}.png"); Say($"  still {name}: said '{W.LastSay}'; asks {Ask32()}"); }
        static string Ask32() => $"open {CraftAsk.Open} done {CraftAsk.Done} [{string.Join(", ", CraftAsk.Needs.Select(n => $"{n.Id} {n.Have}/{n.Want}"))}] bench {CraftAsk.Bench}/{CraftAsk.BenchBuilt} {CraftAsk.Wood.Id} {CraftAsk.Wood.Have}/{CraftAsk.Wood.Want}; next {(CraftAsk.Next ? $"{Flat(CraftAsk.NextAt - T.Player.transform.position).magnitude:0} m off" : "none")}; verb '{(CraftAsk.Verb ? CraftAsk.Key + " " + CraftAsk.Word : "")}'";
        // everything the gate forced, written on every still by the game's own screen (Checker 12-25)
        static string forced40 = "";
        sealed class ForcedNote40 : MonoBehaviour { void OnGUI() { if (forced40.Length == 0) return; var st = new GUIStyle(GUI.skin.box) { fontSize = Mathf.Max(13, Screen.height / 52), wordWrap = true, alignment = TextAnchor.MiddleCenter }; st.normal.textColor = Color.white; var c = new GUIContent(forced40); float w = Screen.width * 0.6f, h = st.CalcHeight(c, w); var box = new Rect((Screen.width - w) * 0.5f, CwCoreF ? Screen.height * 0.76f : Screen.height * 0.2f, w, h); GUI.color = new Color(0f, 0f, 0f, 0.8f); GUI.DrawTexture(box, Texture2D.whiteTexture); GUI.color = Color.white; GUI.Label(box, c, st); } }
        static void Forced40(string what) { if (what.Length > 0 && forced40.Length == 0) new GameObject("what the gate forced (cw40)").AddComponent<ForcedNote40>(); forced40 = what; }
        static string Tag40 => Make32 ? "clothes" : "coat";

        static void End32(string how, string detail, string arrival)
        {
            if (how == "DEAD") { fails22++; Say("  FAIL he died before the end: " + detail); } // a death is a red run, whatever passed before it
            GateInput.Mouse(false); foreach (var k in new[] { Key.W, Key.LeftShift, Key.F, Key.R }) GateInput.Hold(k, false);
            int run = (int)ArgF(System.Environment.GetCommandLineArgs(), "-cwRun", 0f);
            Say($"  batch stand-in use: {InputPump32.Chops} frames of the axe, {InputPump32.Shots} frames of the rifle trigger by the left mouse");
            Say($"RESULT cw40 {Tag40} seed {T.Seed}{(run > 0 ? $" run {run}" : "")}: {how}{(detail.Length > 0 ? " (" + detail + ")" : "")}; {fails22} FAILED; stuck {stuck30} times; walked {walked30:0} m");
            System.IO.File.AppendAllText(outDir + "runs.txt", $"{System.DateTime.Now.ToString("yyyy-MM-dd HH:mm", System.Globalization.CultureInfo.InvariantCulture)} | {Tag40} | seed {T.Seed} run {run} | {how} | {detail} | {arrival} | red lines {fails22} | stuck {stuck30} | walked {walked30:0} m\n");
            GateInput.End(); Pump32(false); Done(fails22 > 0 ? 1 : 0);
        }
        // batch mode (-nographics, no game view): the editor's own input update does not run, so the gate's queued key and mouse events
        // never reach the game. Here only: the Input System on manual updates, pumped once at the very start of each player frame.
        static InputSettings inWas32; static GameObject pump32;
        [DefaultExecutionOrder(-32000)] sealed class InputPump32 : MonoBehaviour { public static int Ticks, WSeen, Chops, Shots; static LoopCraft craft; static LoopInventory inv;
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
        static void Pump32(bool on)
        {
            if (!Application.isBatchMode) return;
            if (on && pump32 == null)
            {
                inWas32 = InputSystem.settings; var mine = Object.Instantiate(InputSystem.settings); mine.updateMode = InputSettings.UpdateMode.ProcessEventsManually; InputSystem.settings = mine;
                pump32 = new GameObject("gate input pump (batch)"); pump32.hideFlags = HideFlags.HideAndDontSave; pump32.AddComponent<InputPump32>(); GE.Survival.Core.CursorGate.Driven = true; // no window to lock the cursor in batch mode: the gate stands for the click that locks it
            }
            else if (!on && pump32 != null) { Object.DestroyImmediate(pump32); pump32 = null; if (inWas32) InputSystem.settings = inWas32; GE.Survival.Core.CursorGate.Driven = false; GE.Survival.Loop.GunPlay.LoopGun.GateHold = false; GE.Survival.Loop.GunPlay.LoopGun.GateTrigger = false; }
        }
        // a short walk at the crash (no running): a machine within 9 m is fought first; stuck, he goes back out by the wake spot, then round by a side
        static IEnumerator Go32(Vector3 to, float within, float maxS)
        {
            var r = CrashWatchRig.I; var sp = r.SpawnAt; var pl = T.Player.transform; float t0 = Time.time; int detour = 0;
            while (!Dead30 && Time.time - t0 < maxS)
            {
                yield return Go30(to, within, Mathf.Max(5f, maxS - (Time.time - t0)), false, false, () => { Nearest30(pl.position, out float bd); return bd < 9f; });
                if (go30Ok || Dead30) yield break;
                if (go30Why == "stopped") { yield return Fight32(); continue; }
                if (!go30Why.StartsWith("stuck") || detour >= 3) yield break;
                detour++; var me = pl.position; var side = Vector3.Cross(Vector3.up, Flat(to - me).normalized) * (detour == 2 ? -12f : 12f);
                var via = detour == 1 ? sp : Vector3.Lerp(me, to, 0.3f) + side; via.y = r.GroundY(via.x, via.z);
                Say($"    stuck on the way to ({to.x:0}, {to.z:0}): round by ({via.x:0}, {via.z:0}) ({(detour == 1 ? "back out by the wake spot" : "a side")})");
                yield return Go30(via, 1.5f, 40f, false, false, () => { Nearest30(pl.position, out float bd); return bd < 9f; });
                if (go30Why == "stopped") yield return Fight32();
            }
        }
        // the rifle out (empty hands) for a fight, then back to what was in the hands is not needed: the gate picks again when it needs the axe
        static IEnumerator Fight32()
        {
            var inv = Object.FindAnyObjectByType<LoopInventory>();
            if (W.Hands.Count > 0) { yield return GateInput.Tap(Key.Q); yield return Seconds(0.3f); }
            if (inv && inv.Inv.Selected >= 0) { yield return GateInput.Tap(GateInput.Digit(inv.Inv.Selected)); yield return Seconds(0.4f); }
            Nearest30(T.Player.transform.position, out float bd0); Say($"    a machine {bd0:0.0} m off in '{phase30}': the rifle out (hands {W.Hands.Count}), a fight"); fights32++; yield return Fight30(14f, 25f);
        }
        static int fights32, trees32, sides32;
        // hold F on a place in the wreck (Search30's way), by Go32: it fights and goes round
        static IEnumerator Search32(CrashWatchSearch.Spot ms, string what)
        {
            var S = CrashWatchRig.I.S; var cam = T.Camera; var pl = T.Player.transform; float t2 = Time.time;
            for (int tries = 0; tries < 4 && !ms.Searched && !Dead30; tries++)
            {
                var by = ms.At + Quaternion.Euler(0f, tries * 90f, 0f) * Flat(pl.position - ms.At).normalized * 1.2f; by.y = pl.position.y;
                yield return Go32(by, 0.5f, 90f); if (Dead30) yield break; yield return GateInput.LookAt(cam, ms.At, 2f, 200); yield return Seconds(0.2f);
                GateInput.Hold(Key.F, true); float th = Time.time; while (Time.time - th < S.searchHoldS + 1.0f && !ms.Searched) { Aim30(cam, ms.At, 2f); yield return null; }
                GateInput.Hold(Key.F, false); yield return Seconds(0.4f);
                if (!ms.Searched) Say($"  search try {tries + 1} for {what}: not searched; he is {Flat(pl.position - ms.At).magnitude:0.0} m from it ({pl.position.y - ms.At.y:+0.0;-0.0} m in height); {go30Why}");
            }
            Say($"  {what}: '{ms.Row.name}', {Flat(ms.At - CrashWatchRig.I.SpawnAt).magnitude:0} m from the wake spot; the search took {Time.time - t2:0} s; found: '{ms.Got}'");
        }
        // a standing tree felled as a player does it (cw30's way): beside it, the axe from the bar, the crosshair on the notch, the left mouse held
        static bool felled32; static int fights32T;
        static IEnumerator Fell32(WoodAxe.Standing tree, int axeSlot)
        {
            var axe = Object.FindAnyObjectByType<WoodAxe>(); var craft = Object.FindAnyObjectByType<LoopCraft>(); var cam = T.Camera; var pl = T.Player.transform;
            int fell0 = axe.Felled; float tTree = Time.time; felled32 = false;
            while (!Dead30 && Time.time - tTree < 300f && axe.Trees.Contains(tree) && !tree.Falling)
            {
                yield return Go32(tree.At, 1.7f, 120f); if (!go30Ok) break;
                if (!craft.AxeInHand) { yield return GateInput.Tap(GateInput.Digit(axeSlot)); float t = Time.time; while (!craft.AxeInHand && Time.time - t < 2f) yield return null; }
                if (!craft.AxeInHand) { Say($"  the axe did not come into the hand with key {axeSlot + 1}"); break; }
                var notch = tree.At + Vector3.up * 0.5f; yield return GateInput.LookAt(cam, notch, 1.2f, 200); yield return Seconds(0.2f);
                GateInput.Mouse(true); float tc = Time.time; int swHere = axe.SwingsFell;
                while (!Dead30 && axe.Trees.Contains(tree) && !tree.Falling && Time.time - tc < 90f) { Aim30(cam, notch, 1.5f); Nearest30(pl.position, out float bd); if (bd < 6f) break; if (Time.time - tc > 8f && axe.SwingsFell == swHere) break; yield return null; }
                GateInput.Mouse(false); yield return Seconds(0.2f);
                { Nearest30(pl.position, out float bdF); if (bdF < 9f && !Dead30) { fights32T++; yield return Fight32(); continue; } }
                if (axe.SwingsFell == swHere && axe.Trees.Contains(tree) && !tree.Falling) { Say($"  8 s of the left mouse and no strike on the tree; axe in hand {craft.AxeInHand}, guide on it {axe.OnTree == tree}; '{W.LastSay}'"); break; }
            }
            { float t = Time.time; while (axe.Trees.Contains(tree) && tree.Falling && Time.time - t < 12f) yield return null; } yield return Seconds(0.5f);
            felled32 = axe.Felled > fell0 && !axe.Trees.Contains(tree);
        }
        static IEnumerator Died32()
        {
            GateInput.Mouse(false); foreach (var k in new[] { Key.W, Key.LeftShift, Key.F, Key.R }) GateInput.Hold(k, false);
            var r = CrashWatchRig.I; var at = T.Player.transform.position; Nearest30(at, out float bd);
            string cause = cb30.Cause ?? ""; float t = Time.time; while (cb30.Deaths == deaths30 && Time.time - t < 25f) { if (string.IsNullOrEmpty(cause)) cause = cb30.Cause ?? ""; yield return null; }
            if (string.IsNullOrEmpty(cause)) cause = cb30.Cause ?? "no cause given";
            Say($"DIED in '{phase30}': cause '{cause}'; where ({at.x:0}, {at.z:0}), {Flat(at - r.SpawnAt).magnitude:0} m from the crash; the nearest machine {(bd > 1e8f ? "none" : bd.ToString("0.0") + " m")}; it is {O.Clock.Face}");
            End32("DEAD", $"in '{phase30}': {cause}", "did not arrive");
        }
        // one line of the cold: warmth, feels-like, wind, height
        static string Cold32(Vector3 sp)
        {
            var sn = O.Snow; var rd = sn.Now; var pl = T.Player; var gp = pl.transform.position; var gr = T.Ground;
            float wd = pl.WaterHere, ice = gr != null ? gr.IceThickness(gp.x, gp.z) : 0f; string on = wd > 0.02f ? "OPEN WATER" : ice >= 0.05f ? $"ice {ice * 100f:0} cm" : "land";
            return $"warmth {cb30.Warmth:0}, health {cb30.Health:0}, feels {cb30.FeltNow:0.0} C (air {rd.AirC:0.0}, clothes {rd.ClothesC:+0;-0}, wet {-rd.WetC:+0.0;-0.0}), warmth rate {cb30.RateNow:+0.00;-0.00}/s; wind open {sn.Weather.WindMs:0.0} m/s, on him {rd.WindMs:0.0} m/s (shelter {rd.Shelter:0.00}); height {gp.y:0.0} m ({gp.y - sp.y:+0.0;-0.0} on the crash); at ({gp.x:0}, {gp.z:0}) on {on}, wet {pl.Wet:0.00}; {O.Clock.Face}";
        }
        // F on the bench (ghost or built), as a player does it: beside it, the crosshair on it, F
        static IEnumerator BenchF32(LoopCraft craft)
        {
            var b = craft.TheBench; var cam = T.Camera; var pl = T.Player.transform; var r = CrashWatchRig.I; var mid = b.At + Vector3.up * 0.35f;
            for (int tries = 0; tries < 4; tries++)
            {
                var by = b.At + Quaternion.Euler(0f, tries * 70f, 0f) * Flat(pl.position - b.At).normalized * 1.5f; by.y = r.GroundY(by.x, by.z);
                if (Flat(pl.position - b.At).magnitude > 2.2f || tries > 0) yield return Go32(by, 0.35f, 40f);
                yield return GateInput.LookAt(cam, mid, 1.5f, 200); yield return Seconds(0.15f);
                bool on = craft.BenchOnCrosshair(out _), aimed = craft.BenchAimed();
                if (!on || !aimed) { Say($"  bench try {tries + 1}: the crosshair on it {on}, in reach and looked at {aimed}; {Flat(pl.position - b.At).magnitude:0.0} m from it; wood aimed {(W.Aimed != null ? W.Aimed.Name : "none")}"); continue; }
                int h0 = W.Hands.Count; string live = W.Hands.Count > 0 ? W.Hands[W.Hands.Count - 1].Name : "nothing"; yield return GateInput.Tap(Key.F); yield return Seconds(0.3f);
                if (craft.TheBench != null && !craft.TheBench.Built && W.Hands.Count >= h0 && h0 > 0) Say($"    F on the bench with {h0} in the hands (top: {live}): still {W.Hands.Count}; '{craft.Hint}'"); yield break;
            }
        }

        static bool CutNear => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwCutFar") < 0; // AXE-CUT-1: the near stand is the default; -cwCutFar = the old 1.2 m stand
        static IEnumerator Run40()
        {
            fails22 = 0; stuck30 = 0; walked30 = 0f; fights32 = 0; sides32 = 0; phase30 = "the start";
            yield return Up6(); var r = CrashWatchRig.I; var g = GazeRig.I;
            { float t = Time.time; while ((g == null || !g.Ready) && Time.time - t < 60f) { g = GazeRig.I; yield return null; } }
            { float t = Time.time; while ((WorldPlayer.I == null || !WorldPlayer.I.Rig || !WorldPlayer.I.Rig.Mix || CrashWatchPatrol.I == null || !CrashWatchPatrol.I.Armed || CrashWatchSleepers.Made.Count == 0 || !r.AxeLaid) && Time.time - t < 240f) yield return null; }
            var wp = WorldPlayer.I; var pat = CrashWatchPatrol.I; var inv = Object.FindAnyObjectByType<LoopInventory>(); var craft = Object.FindAnyObjectByType<LoopCraft>(); var axe = Object.FindAnyObjectByType<WoodAxe>(); cb30 = Object.FindAnyObjectByType<ColdBody>();
            Say($"=== CLOTHES-CW-1 ({Tag40}), seed {(T ? T.Seed : -1)}: from the start line at 12:00, real keys and the mouse, nothing keeps him alive; batch mode {Application.isBatchMode}, screen {Screen.width}x{Screen.height} ===");
            if (wp == null || !wp.Rig || r == null || !r.CrashLaid || !pat || !pat.Gun || inv == null || inv.Inv == null || !craft || !axe || !cb30 || CrashWatchSleepers.Made.Count == 0) { Say($"the world did not come up whole: no run (player {wp != null}, crash {r != null && r.CrashLaid}, rifle {pat && pat.Gun}, pack {inv != null}, craft {craft != null}, axe {axe != null}, body {cb30 != null}, sleepers {CrashWatchSleepers.Made.Count})"); fails22++; End32("FAULT", "the world did not come up", ""); yield break; }
            var gun = pat.Gun; var cam = T.Camera; var pl = T.Player.transform; var S = r.S; var sp = r.SpawnAt; deaths30 = cb30.Deaths;
            var sl = CrashWatchSleepers.Made[0]; var fz = Object.FindAnyObjectByType<FrozenDead>();
            O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 12f)); forced40 = ""; Forced40("FORCED by the gate: the clock set to 12:00 at the start (the director's start line does the same)"); Say("  FORCED: the clock set from 20:00 to 12:00 by the gate, as the cw30 walk gate does (the brief: from the start line at 12:00)");
            Time.captureFramerate = 30; yield return Seconds(2f);
            Pump32(true); GateInput.Begin(); yield return null; yield return null; yield return GateInput.Click(); yield return null;
            { GateInput.Hold(Key.W, true); yield return null; yield return null; yield return null; bool wDown = Keyboard.current != null && Keyboard.current.wKey.isPressed; GateInput.Hold(Key.W, false); yield return null; yield return null;
              Say($"  input: batch {Application.isBatchMode}, update mode {InputSystem.settings.updateMode}, pumped {pump32 != null} ({InputPump32.Ticks} pump frames), focused {Application.isFocused}, background {InputSystem.settings.backgroundBehavior}, editor play {InputSystem.settings.editorInputBehaviorInPlayMode}; the gate's W reads down in the game's keyboard: {wDown} (current keyboard '{(Keyboard.current != null ? Keyboard.current.name : "none")}', enabled {(Keyboard.current != null && Keyboard.current.enabled)}, {InputSystem.devices.Count} devices)");
              if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwInputOnly") >= 0)
              {
                  var k = Keyboard.current; string tr = "";
                  try { InputSystem.QueueStateEvent(k, new UnityEngine.InputSystem.LowLevel.KeyboardState(Key.W)); InputSystem.Update(); tr += $"queue + Update(): W {k.wKey.isPressed}; "; } catch (System.Exception e) { tr += $"Update() threw {e.GetType().Name}: {e.Message}; "; }
                  tr += "";
                  try { UnityEngine.InputSystem.LowLevel.InputState.Change(k, new UnityEngine.InputSystem.LowLevel.KeyboardState(Key.W)); tr += $"InputState.Change: W {k.wKey.isPressed}; "; } catch (System.Exception e) { tr += $"Change threw {e.GetType().Name}: {e.Message}; "; }
                  yield return null; tr += $"next frame: W {k.wKey.isPressed}; ";
                  var p0 = T.Player.transform.position; int ws0 = InputPump32.WSeen, tk0 = InputPump32.Ticks; float yaw0 = T.Camera.Yaw; GateInput.Hold(Key.W, true); float t2 = Time.time; while (Time.time - t2 < 2f) { GateInput.MoveDelta(new Vector2(20f, 0f)); yield return null; } GateInput.Hold(Key.W, false); yield return null; yield return null;
                  var lw = Cursor.lockState; Cursor.lockState = CursorLockMode.Locked; yield return null; yield return null; tr += $"cursor was {lw}, set Locked by script reads {Cursor.lockState} two frames on; "; tr += $"W held 2 s by the gate: walked {Flat(T.Player.transform.position - p0).magnitude:0.00} m, the pump saw W on {InputPump32.WSeen - ws0} of {InputPump32.Ticks - tk0} frames; mouse turned the camera {Mathf.DeltaAngle(yaw0, T.Camera.Yaw):0.0} deg; cursor gate {GE.Survival.Core.CursorGate.Locked}";
                  Say("  input trials: " + tr); End32("INPUT CHECK", "", ""); yield break;
              } }
            if (Application.isBatchMode) Say("  BATCH STAND-IN (not a window): the Input System pumped once a frame; the cursor-lock check passed by CursorGate.Driven (the walker's look), LoopCraft.GateChop (the axe) and LoopGun.GateHold/GateTrigger (the rifle), each set only while the gate's own left mouse is down. Keys, the mouse movement and the mouse button are the gate's real device input.");
            Say($"  he wakes {Flat(pl.position - sp).magnitude:0.0} m from the wake spot at ({sp.x:0}, {sp.z:0}); the Level Designer's first point (8, -130) is {Flat(new Vector3(8f, 0f, -130f) - sp).magnitude:0} m from it; sleeper 1 at ({sl.transform.position.x:0}, {sl.transform.position.z:0}), {Flat(sl.transform.position - sp).magnitude:0} m");
            Say($"  at the start: {Cold32(sp)}; the pack holds {inv.Inv.Total} things; scraps {inv.Inv.CountOf("scrap")}; the bench rule {(craft.SticksBench ? "STICKS" : $"{craft.BenchNeed} pieces of thin dead wood")}; the clothes {(fz ? $"+{fz.settings.frozen.clothesC:0} C for {fz.settings.frozen.scrapsForClothes} scraps" : "NO FrozenDead in the world")}");
            Check22(fz != null && LoopCraft.BenchHook != null, $"0: the clothes rule is in the crash world (FrozenDead {(fz != null)}, the bench makes clothes {(LoopCraft.BenchHook != null)})");
            float tStart = Time.time; var search = CrashWatchSearch.I; See32("0_wake"); yield return null; var start32 = pl.position;
            { float t = Time.time; while (search && !search.Laid && Time.time - t < 45f) yield return null; }

            // ===== 1. the coat =====
            phase30 = "the coat"; CrashWatchSearch.Spot coat = null; if (search) foreach (var x in search.Spots) foreach (var q in x.Left) if (q.word == "coat") coat = x;
            if (coat != null) { yield return Search32(coat, "the coat"); Check22(FrozenDead.CoatC > 0f, $"1: hold F on the crewman in the seat row gives the coat (+{FrozenDead.CoatC:0} C) at {Time.time - tStart:0} s"); }
            else { Say("  no place in the wreck holds a coat"); fails22++; }
            if (Dead30) { yield return Died32(); yield break; }
            if (Fell32Asked) { var gone = W.W.Pieces.Where(p => p.Len > 2f && !p.AnyHot && Flat(p.Mid - sp).magnitude < 40f).ToList(); foreach (var p in gone) W.W.Pieces.Remove(p); Forced40(forced40 + "; the dead tree lying by the camp taken away"); Say($"  FORCED: {gone.Count} lying trees taken away by the gate (-cwFell): the standing tree is the only wood"); }
            string made = "coat only"; string felt0 = Cold32(sp); See32("1_coat_on"); yield return null; var teach = ClothesTeach.I;
            Check22(teach != null, "the teaching is in the world");

            if (Make32)
            {
                // ===== 2. the axe =====
                phase30 = "taking the axe";
                for (int tries = 0; tries < 3 && !r.AxeTaken && !Dead30; tries++)
                {
                    var by = r.AxeAt + Quaternion.Euler(0f, tries * 120f, 0f) * Flat(pl.position - r.AxeAt).normalized * 1.0f; by.y = r.GroundY(by.x, by.z);
                    yield return Go32(by, 0.4f, 40f); yield return GateInput.LookAt(cam, r.AxeAt + Vector3.up * 0.1f, 1.5f, 200); yield return Seconds(0.2f);
                    yield return GateInput.Tap(Key.F); yield return Seconds(0.4f);
                }
                int axeSlot = -1; for (int i = 0; i < inv.Inv.BarSlots; i++) if (inv.Inv.Slots[i].Id == "axe") axeSlot = i;
                Check22(r.AxeTaken && axeSlot >= 0, $"2: F takes the axe (bar place {axeSlot + 1}) at {Time.time - tStart:0} s");
                if (inv.Inv.Selected >= 0) { yield return GateInput.Tap(GateInput.Digit(inv.Inv.Selected)); yield return Seconds(0.3f); }
                if (Dead30) { yield return Died32(); yield break; }

                // ===== 3. the cloth: the nearest dead that hold it, until he has the scraps =====
                phase30 = "searching for cloth"; float tCloth = Time.time; int need = fz.settings.frozen.scrapsForClothes, searched = 0;
                var left = search.Spots.Where(x => !x.Searched && x.Left.Any(q => q.word == "cloth")).ToList();
                Say($"  cloth is held by {left.Count} places in the wreck: {string.Join("; ", left.Select(x => $"'{x.Row.name}' {Flat(x.At - sp).magnitude:0} m from the wake spot"))}");
                while (inv.Inv.CountOf("scrap") < need && left.Count > 0 && !Dead30)
                {
                    var me = pl.position; var nx = left.OrderBy(x => Flat(x.At - me).magnitude).First(); left.Remove(nx);
                    int s0 = inv.Inv.CountOf("scrap"); var to = Flat(nx.At - pl.position).normalized; var by = nx.At - to * 4f; by.y = r.GroundY(by.x, by.z); yield return Go32(by, 0.8f, 60f); yield return GateInput.LookAt(cam, nx.At, 2f, 200); See32($"2_cloth_on_the_dead_{searched + 1}"); yield return null; int m0 = teach ? teach.Strips : -1;
                    yield return Search32(nx, "cloth"); searched++; See32($"3_found_{searched}"); yield return null; Check22(teach && teach.Strips < m0, $"3: the cloth on him is gone once taken ({m0} -> {(teach ? teach.Strips : -1)} marked)"); Check22(search.LastSaid.Contains("warm clothes"), $"3: the line says what the cloth is for: '{search.LastSaid}'");
                    if (!Dead30 && inv.Inv.CountOf("scrap") < need) { var out1 = sp; out1.y = r.GroundY(out1.x, out1.z); yield return Go32(out1, 1.5f, 60f); } // out of the wreck the way he came in
                    Say($"    scraps {s0} -> {inv.Inv.CountOf("scrap")}; the pack holds {inv.Inv.Total} things; '{search.LastSaid}'");
                }
                if (Dead30) { yield return Died32(); yield break; }
                int scraps = inv.Inv.CountOf("scrap");
                Check22(scraps >= need, $"3: hold F on the dead gives {scraps} cloth scraps (needs {need}) from {searched} searches in {Time.time - tCloth:0} s (at {Time.time - tStart:0} s)");
                if (scraps < need) { End32("FAULT", $"only {scraps} of {need} scraps", ""); yield break; }

                // ===== 3b. the ghost the world sets by the fire =====
                yield return Seconds(2.5f); Check22(craft.TheBench != null && teach.Offered, $"3b: with {scraps} cloth the bench's ghost stands by itself: {teach.OfferNote}; said '{W.LastSay}'");
                if (craft.TheBench == null) { End32("FAULT", "no bench ghost was offered: " + teach.OfferNote, ""); yield break; }
                { var gb = craft.TheBench; float hf = r.HullNightLaid ? Flat(gb.At - r.HullFireAt).magnitude : -1f; var by = gb.At + Flat(pl.position - gb.At).normalized * 2.2f; by.y = r.GroundY(by.x, by.z); yield return Go32(by, 0.5f, 90f); yield return GateInput.LookAt(cam, gb.At + Vector3.up * 0.35f, 1.5f, 200); yield return Seconds(3f); See32("4_bench_ghost"); yield return null; Check22(go30Ok, $"3b: he can walk to it ({hf:0.0} m from the hull fire; {go30Why})"); }
                yield return Seconds(1f); if (teach.Tree != null) { yield return GateInput.LookAt(cam, teach.Tree.At + Vector3.up * 1.7f, 1.5f, 200); See32("5_tree_seen_from_the_bench"); yield return null; Say($"  the marked tree stands {Flat(teach.Tree.At - craft.TheBench.At).magnitude:0} m from the bench"); }

                yield return Seconds(1f); var fit = new List<WoodPiece>(); Vector3 treeAt = craft.TheBench.At; float treeR = 6f; WoodPiece trunk = null; trees32 = 0; float tBench = Time.time;
                Check22((teach.Lying != null) == !Fell32Asked && (teach.Tree == null) == !Fell32Asked, $"4: the cloth is on the {(teach.Lying != null ? $"lying tree, {teach.Lying.Len:0.0} m x {teach.Lying.Cm:0} cm, {Flat(teach.Lying.Mid - craft.TheBench.At).magnitude:0.0} m from the bench" : teach.Tree != null ? "standing tree" : "NOTHING")}");
                if (teach.Lying != null)
                {
                    trunk = teach.Lying; treeAt = trunk.Mid; var by = treeAt + Vector3.Cross(Vector3.up, Flat(trunk.B - trunk.A).normalized) * 1.6f; if (Flat(by - pl.position).magnitude > Flat(2f * treeAt - by - pl.position).magnitude) by = 2f * treeAt - by; by.y = r.GroundY(by.x, by.z);
                    yield return GateInput.LookAt(cam, treeAt, 1.5f, 200); See32("5_lying_tree_from_the_bench"); yield return null; yield return Go32(by, 0.5f, 60f); yield return GateInput.LookAt(cam, treeAt, 1.5f, 200); yield return Seconds(3f); See32("6_lying_tree"); yield return null;
                    Check22(W.LastSay.Contains("axe"), $"4: beside it the line says what to do: '{W.LastSay}'");
                }
                else {
                // ===== 4. the tree that wears the cloth =====
                phase30 = "felling a tree"; float tTree = Time.time;
                WoodAxe.Standing tree = teach.Tree; Check22(tree != null, "4: a dead tree wears the cloth"); if (tree == null) { float bc = 1e9f; foreach (var t in axe.Trees) { if (t == null || t.Falling || !t.Go) continue; float d = Flat(t.At - pl.position).magnitude; if (d > 120f) continue; float c = d + t.Need * 2f; if (c < bc) { bc = c; tree = t; } } }
                Check22(tree != null, $"4: a tree he can fell stands within 120 m ({(tree != null ? $"{Flat(tree.At - pl.position).magnitude:0} m off, {tree.ButtCm:0} cm thick, {tree.H:0.0} m tall, {tree.Need} strikes" : "none")})");
                if (tree == null) { End32("FAULT", "no tree to fell", ""); yield break; }
                Say($"  {teach.TrailN} pieces of cloth lie on the way; warmth {cb30.Warmth:0} at {Time.time - tStart:0} s"); { var p1 = Vector3.Lerp(craft.TheBench.At, tree.At, 0.3f); p1.y = r.GroundY(p1.x, p1.z); yield return Go32(p1, 3f, 90f); yield return GateInput.LookAt(cam, tree.At + Vector3.up * 1.5f, 1.5f, 200); See32("5b_on_the_way"); yield return null; }
                foreach (float off in new[] { 40f, 5f }) { var p3 = tree.At + Flat(pl.position - tree.At).normalized * off; p3.y = r.GroundY(p3.x, p3.z); yield return Go32(p3, 1.2f, 120f); yield return GateInput.LookAt(cam, tree.At + Vector3.up * 1.5f, 1.5f, 200); See32($"6_tree_{off:0}m"); yield return null; }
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
                if (Dead30) { yield return Died32(); yield break; }
                bool felled = axe.Felled > fell0 && !axe.Trees.Contains(tree);
                var fresh = W.W.Pieces.Where(p => !before.Contains(p) && Flat(p.Mid - tree.At).magnitude < tree.H + 4f).ToList(); // the felled tree's, not wood the land laid as he walked
                fit = fresh.Where(p => craft.BenchPiece(p, out _)).ToList();
                Check22(felled, $"4: the axe and the left mouse fell it: {axe.SwingsFell - sw0} strikes in {Time.time - tTree:0} s, {fightsT} fights; {fresh.Count} pieces, {fit.Count} fit the bench ({string.Join(", ", fit.GroupBy(p => p.Name).Select(x => x.Count() + " " + x.Key))}) (at {Time.time - tStart:0} s)");
                if (inv.Inv.Selected >= 0) { yield return GateInput.Tap(GateInput.Digit(inv.Inv.Selected)); yield return Seconds(0.4f); }
                if (!felled) { End32("FAULT", "the tree did not fall", ""); yield break; }
                treeAt = tree.At; treeR = tree.H + 4f; trunk = fresh.OrderByDescending(p => p.Len * p.Cm).FirstOrDefault();
                fit = fit.Where(p => p.Len <= 1.25f).ToList(); // pieces he carries to the bench; longer ones are cut first

                { var near32 = axe.Trees.Where(t => t != null && t.Go && !t.Falling && Flat(t.At - craft.TheBench.At).magnitude < 160f).OrderBy(t => Flat(t.At - craft.TheBench.At).magnitude).Take(14); Say("  trees by distance from the bench: " + string.Join(", ", near32.Select(t => $"{Flat(t.At - craft.TheBench.At).magnitude:0} m {t.ButtCm:0} cm {t.H:0.0} m{(t.Burnt ? " burnt" : "")}"))); }
                // ===== 5a. the whole stem dragged to the bench in one go, then cut there =====
                if (trunk != null && W.DragOnly(trunk))
                {
                    phase30 = "dragging the tree"; float tDrag = Time.time, warmD = cb30.Warmth; var from = pl.position; yield return GateInput.LookAt(cam, trunk.Mid, 1f, 200); yield return Seconds(3f); See32("6a_the_felled_tree"); yield return null; string said = W.LastSay;
                    string tried = "";
                    foreach (bool atA in new[] { Flat(trunk.A - craft.TheBench.At).magnitude < Flat(trunk.B - craft.TheBench.At).magnitude, Flat(trunk.A - craft.TheBench.At).magnitude >= Flat(trunk.B - craft.TheBench.At).magnitude })
                    {   // beside the end nearer the bench, the crosshair a little in from it, F
                        if (Dead30 || W.Dragged == trunk) break; var end = atA ? trunk.A : trunk.B; var inn = (atA ? trunk.B - trunk.A : trunk.A - trunk.B).normalized;
                        foreach (float side in new[] { 0f, 1f, -1f })
                        {
                            var st = end - Flat(inn) * (side == 0f ? 0.7f : 0.1f) + Vector3.Cross(Vector3.up, Flat(inn)).normalized * side * 0.7f; st.y = r.GroundY(st.x, st.z); yield return Go32(st, 0.25f, 15f); yield return GateInput.LookAt(cam, end + inn * 0.25f, 0.8f, 200); yield return Seconds(0.2f);
                            if (W.Aimed != trunk) { tried += $"[side {side:0}: the crosshair is on {(W.Aimed != null ? W.Aimed.Name : "nothing")}] "; continue; }
                            yield return GateInput.Tap(Key.F); yield return Seconds(0.3f); if (W.Dragged == trunk) break; tried += $"[side {side:0}: '{W.LastSay}'] "; if (W.Hands.Count > 0) { yield return GateInput.Tap(Key.Q); yield return Seconds(0.2f); }
                        }
                    }
                    Check22(W.Dragged == trunk, $"5a: F takes the {trunk.Len:0.0} m x {trunk.Cm:0} cm {trunk.Kg:0.0} kg stem by its end; the line was '{said}' {tried}");
                    if (W.Dragged == trunk)
                    {
                        var half = Vector3.Lerp(pl.position, craft.TheBench.At, 0.5f); half.y = r.GroundY(half.x, half.z); yield return Go32(half, 4f, 240f); See32("6b_dragging"); yield return null; Say($"    half way: {Time.time - tDrag:0} s, warmth {cb30.Warmth:0}, speed share {W.DragShareNow:0.00}, still dragged {W.Dragged == trunk}");
                        var by = craft.TheBench.At + Flat(pl.position - craft.TheBench.At).normalized * 2.2f; by.y = r.GroundY(by.x, by.z); yield return Go32(by, 0.7f, 240f); See32("6c_at_the_bench"); yield return null;
                        Check22(go30Ok && W.Dragged == trunk && teach.Tree == null, $"5a: the whole tree is at the bench in one trip: {Flat(pl.position - from).magnitude:0} m in {Time.time - tDrag:0} s, warmth {warmD:0} -> {cb30.Warmth:0}; no other tree is marked meanwhile ({teach.Tree == null}); '{W.LastSay}' {go30Why}");
                        if (W.Dragged != null) { yield return GateInput.LookAt(cam, craft.TheBench.At + Vector3.up * 0.3f, 1f, 200); yield return GateInput.Tap(Key.Q); yield return Seconds(0.6f); }
                        Check22(W.Dragged == null, "5a: Q lets the tree go with the crosshair on the bench");
                        treeAt = trunk.Mid; treeR = 6f; fit.Clear();
                    }
                    if (Dead30) { yield return Died32(); yield break; }
                }
                } // the standing tree
                // ===== 5b. the trunk cut to the ghost's length: the axe on the lying stem, the ring at 1 m from its end, the left mouse held =====
                phase30 = "cutting the trunk for the bench"; float tCut = Time.time; int cuts = 0, cutTries = 0; trees32 = teach.Lying != null && !Fell32Asked ? 0 : 1;
                while (!Dead30 && fit.Count < craft.BenchNeed && cutTries < 14 && Time.time - tCut < 420f)
                {
                    var stem = W.W.Pieces.Where(p => Flat(p.Mid - treeAt).magnitude < treeR && p.Len >= craft.settings.benchPieceLenM + 0.3f && p.Cm >= craft.settings.benchPieceCm.x && !p.Held && !p.AnyHot && !fit.Contains(p)).OrderByDescending(p => p.Len * p.Cm).FirstOrDefault();
                    if (stem == null && trees32 < 3)
                    {   // the first tree is used up: the next standing tree nearest the bench
                        var bAt = craft.TheBench.At; WoodAxe.Standing t2 = null; float bc = 1e9f; foreach (var t in axe.Trees) { if (t == null || t.Falling || !t.Go) continue; float c = Flat(t.At - bAt).magnitude + t.Need * 2f; if (c < bc) { bc = c; t2 = t; } }
                        if (t2 == null) { Say("  no standing tree left to fell"); break; }
                        Say($"  the trunk is used up with {fit.Count} pieces: another tree, {Flat(t2.At - bAt).magnitude:0} m from the bench, {t2.ButtCm:0} cm, {t2.H:0.0} m, {t2.Need} strikes");
                        yield return Fell32(t2, axeSlot); trees32++; if (Dead30) break; if (!felled32) { Say("  the next tree did not fall"); break; }
                        treeAt = t2.At; treeR = t2.H + 4f; continue;
                    }
                    if (stem == null) { Say($"  no lying stem of {craft.settings.benchPieceLenM + 0.3f:0.0} m or more left to cut"); break; }
                    cutTries++; var ax2 = (stem.B - stem.A).normalized; var mark = stem.A + ax2 * craft.settings.benchPieceLenM; var perp = Vector3.Cross(Vector3.up, Flat(ax2)).normalized;
                    // AXE-CUT-1: since AXE-MIX-1 the axe reaches lying wood 1.3 m from his chest. He stands 0.55 m beside the stem and 0.7 m past the mark
                    // along it (so the camera looks along the stem at the mark, not steeply down past it). -cwCutFar = the old stand, 1.2 m beside the mark
                    float standM = CutNear ? 0.55f : 1.2f, alongM = CutNear ? 0.7f : 0f;
                    var by = mark + ax2 * alongM + perp * (cutTries % 2 == 1 ? standM : -standM); by.y = r.GroundY(by.x, by.z);
                    yield return Go32(by, CutNear ? 0.15f : 0.35f, 40f); if (Dead30) break;
                    if (!craft.AxeInHand) { yield return GateInput.Tap(GateInput.Digit(axeSlot)); float t = Time.time; while (!craft.AxeInHand && Time.time - t < 2f) yield return null; }
                    yield return GateInput.LookAt(cam, mark + Vector3.up * stem.R, 1.0f, 200); yield return Seconds(0.2f);
                    float alongS = WoodAxe.AlongM(cam.Cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f)), stem.A, stem.B), wantS = craft.settings.benchPieceLenM; int reAims = 0;
                    if (CutNear) // AXE-CUT-1: as a player watches the ring: the cut goes where the crosshair lies along the stem (WoodAxe.Snap), so aim until it lies on the mark
                    {
                        for (int restand = 0; ; restand++)
                        {
                            var aimAt = mark + Vector3.up * stem.R; int k = 0;
                            while (Mathf.Abs(alongS - wantS) > 0.12f && k < 5)
                            { k++; reAims++; aimAt += ax2 * (wantS - alongS); yield return GateInput.LookAt(cam, aimAt, 0.5f, 200); yield return Seconds(0.2f); alongS = WoodAxe.AlongM(cam.Cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f)), stem.A, stem.B); }
                            if (Mathf.Abs(alongS - wantS) <= 0.12f || restand >= 2) break;
                            // the crosshair cannot reach the mark from here (the dig rig's pitch cap): a step further along the stem, as a player would
                            Say($"    AXECUT try {cutTries}: the crosshair stays {alongS:0.00} m along (mark {wantS:0.00}); camera pitch {cam.Pitch:0.0}, cap {cam.PitchCap:0.0}; a step 0.4 m further along");
                            alongM += 0.4f; by = mark + ax2 * alongM + perp * (cutTries % 2 == 1 ? standM : -standM); by.y = r.GroundY(by.x, by.z);
                            yield return Go32(by, 0.15f, 20f); if (Dead30) break;
                            yield return GateInput.LookAt(cam, mark + Vector3.up * stem.R, 1.0f, 200); yield return Seconds(0.2f); alongS = WoodAxe.AlongM(cam.Cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f)), stem.A, stem.B);
                        }
                    }
                    int n0 = W.W.Pieces.Count, sc0 = axe.SwingsCut; bool on = axe.OnPiece == stem;
                    var dig = Object.FindAnyObjectByType<GE.Survival.Dig2.Dig2Rig>(); int h0 = dig ? dig.AxeTooFarHolds : 0, sw0 = dig ? dig.Swings : 0;
                    { // AXE-CUT-1: the facts of this try before the button
                        var chest = pl.position + Vector3.up * 1.2f; var sv = stem.B - stem.A; float st01 = Mathf.Clamp01(Vector3.Dot(chest - stem.A, sv) / Mathf.Max(1e-6f, sv.sqrMagnitude)); var near = stem.A + sv * st01;
                        float chestReach = (chest - near).magnitude - stem.R; var fv = stem.B - stem.A; fv.y = 0f; var fp = pl.position - stem.A; fp.y = 0f; float f01 = Mathf.Clamp01(Vector3.Dot(fp, fv) / Mathf.Max(1e-6f, fv.sqrMagnitude)); float flatD = (fp - fv * f01).magnitude;
                        var ray = cam.Cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f)); string hit = Physics.Raycast(ray, out var hh, 30f, ~0, QueryTriggerInteraction.Ignore) ? $"{hh.collider.name} ({hh.collider.GetType().Name}) at {hh.distance:0.00} m, {(hh.point - mark).magnitude:0.00} m from the mark" : "nothing within 30 m";
                        Say($"    AXECUT try {cutTries}: stands {flatD:0.00} m flat from the stem, chest-to-stem {chestReach:0.00} m (lying reach {axe.pieceReach:0.00}); axe in hand {craft.AxeInHand}; guide on the stem {on} (guide on {(axe.OnPiece != null ? axe.OnPiece.Name : axe.OnTree != null ? "a standing tree" : "nothing")}); WoodTooFar {axe.WoodTooFar()}; crosshair ray ends on {hit}; crosshair {alongS:0.00} m along the stem (mark {wantS:0.00}, {reAims} re-aims); camera pitch {cam.Pitch:0.0}, cap {cam.PitchCap:0.0}");
                    }
                    GateInput.Mouse(true); float tc = Time.time;
                    while (!Dead30 && W.W.Pieces.Contains(stem) && Time.time - tc < 40f) { Aim30(cam, mark + Vector3.up * stem.R, 1.0f); if (Time.time - tc > 8f && axe.SwingsCut == sc0) break; Nearest30(pl.position, out float bd); if (bd < 6f) break; yield return null; }
                    GateInput.Mouse(false); yield return Seconds(0.6f);
                    Say($"    AXECUT try {cutTries}: while the button was held: swings started {(dig ? dig.Swings - sw0 : -1)}, AxeTooFarHolds +{(dig ? dig.AxeTooFarHolds - h0 : -1)}, strikes into wood {axe.SwingsCut - sc0}");
                    { Nearest30(pl.position, out float bdF); if (bdF < 9f && !Dead30) { yield return Fight32(); continue; } }
                    bool cut = !W.W.Pieces.Contains(stem) || W.W.Pieces.Count > n0; if (cut) cuts++;
                    fit = fit.Union(W.W.Pieces.Where(p => Flat(p.Mid - treeAt).magnitude < treeR && craft.BenchPiece(p, out _) && p.Len <= 1.25f)).Where(p => W.W.Pieces.Contains(p)).ToList();
                    Say($"    cut {cutTries}: the {stem.Name} {stem.Len:0.0} m x {stem.Cm:0} cm, the axe's guide on it {on}, {axe.SwingsCut - sc0} strikes: {(cut ? "cut" : "NOT cut")}; {fit.Count} pieces now fit the bench ({string.Join(", ", fit.Select(p => $"{p.Len:0.0} m x {p.Cm:0} cm"))}); '{W.LastSay}'");
                }
                if (inv.Inv.Selected >= 0) { yield return GateInput.Tap(GateInput.Digit(inv.Inv.Selected)); yield return Seconds(0.4f); }
                if (Dead30) { yield return Died32(); yield break; }
                Check22(fit.Count >= craft.BenchNeed, $"5: the axe cuts the trunk to the ghost's length: {cuts} cuts in {Time.time - tCut:0} s; {fit.Count} pieces fit the bench, {craft.BenchNeed} needed; {trees32} trees felled (at {Time.time - tStart:0} s)");
                if (fit.Count < craft.BenchNeed) { End32("FAULT", $"{fit.Count} bench pieces of {craft.BenchNeed}", ""); yield break; }

                // ===== 6. the wood to the bench: all he can carry at once, then the walk, then F on the ghost for each =====
                phase30 = "building the bench"; var b = craft.TheBench; string notes = ""; int trips = 0; float tCarry = Time.time;
                while (!b.Built && !Dead30 && trips < craft.BenchNeed + 2)
                {
                    trips++; int took = 0;
                    foreach (var p in fit.Where(q => W.W.Pieces.Contains(q) && !q.Held).OrderBy(q => q.Len <= 1f && q.Kg <= 1.5f ? 0 : 1).ToList())
                    {
                        if (Dead30 || took + b.Filled >= craft.BenchNeed) break; int tot = inv.Inv.Total, hands = W.Hands.Count; yield return Take30(p);
                        if (W.Dragged != null) { yield return GateInput.Tap(Key.Q); yield return Seconds(0.3f); notes += $"[{p.Name} dragged, let go] "; continue; }
                        if (inv.Inv.Total > tot || W.Hands.Count > hands) took++; else { notes += $"[{p.Name} {p.Len:0.0} m {p.Kg:0.0} kg not taken: {take30Note}] "; if (hands > 0) break; }
                    }
                    Say($"  trip {trips}: {took} pieces with him ({W.Hands.Count} in the arms, {inv.Inv.Total} things in the pack); warmth {cb30.Warmth:0}, {Time.time - tStart:0} s; wood {string.Join(", ", fit.Select(q => $"{q.Len:0.0} m x {q.Cm:0} cm {q.Kg:0.0} kg"))}; {notes}"); notes = ""; if (took == 0) break; int fr32 = 0; foreach (float half in new[] { 0.5f }) { var mid32 = Vector3.Lerp(pl.position, b.At, half); mid32.y = r.GroundY(mid32.x, mid32.z); yield return Go32(mid32, 4f, 120f); See32($"6b_way_back_{trips}_{++fr32}"); yield return null; }
                    var by = b.At + Flat(pl.position - b.At).normalized * 1.5f; by.y = r.GroundY(by.x, by.z); yield return Go32(by, 0.5f, 240f); int stop = 0;
                    while (!b.Built && !Dead30 && stop < 6)
                    {
                        if (W.Hands.Count == 0)
                        {   // the next piece from the bar
                            int slot = -1; for (int i = 0; i < inv.Inv.BarSlots; i++) if (!inv.Inv.Slots[i].Empty && inv.Inv.Slots[i].Things.Any(x => x is WoodPiece w && craft.BenchPiece(w, out _))) slot = i;
                            if (slot < 0) break; if (inv.Inv.Selected != slot) yield return GateInput.Tap(GateInput.Digit(slot)); float t = Time.time; while (W.Hands.Count == 0 && W.Live == null && Time.time - t < 2f) yield return null;
                        }
                        int f0 = b.Filled; yield return BenchF32(craft); if (b.Filled > f0 || b.Built) { Say($"    the bench {b.Filled} / {craft.BenchNeed}; '{craft.Hint}'"); if (b.Filled == 2 && !b.Built) { See32("7_bench_half"); yield return null; } } else { stop++; notes += $"[F laid nothing: '{W.LastSay}'] "; }
                        yield return Seconds(0.2f);
                    }
                }
                Say($"  the carrying: {trips} trips, {Time.time - tCarry:0} s");
                if (Dead30) { yield return Died32(); yield break; }
                Say($"  warmth {cb30.Warmth:0}, health {cb30.Health:0} at the bench"); Check22(b.Built, $"6: the bench is built from {b.Filled} pieces carried to it by F in {Time.time - tBench:0} s (at {Time.time - tStart:0} s){(notes.Length > 0 ? "; " + notes : "")}");
                if (!b.Built) { End32("FAULT", "the bench was not built", ""); yield break; }
                if (W.Hands.Count > 0) { yield return GateInput.Tap(Key.Q); yield return Seconds(0.3f); }
                if (inv.Inv.Selected >= 0) { yield return GateInput.Tap(GateInput.Digit(inv.Inv.Selected)); yield return Seconds(0.3f); }
                if (craft.ListShown) { yield return GateInput.Tap(Key.F); yield return Seconds(0.2f); }

                // ===== 7. F on the bench makes the clothes, worn at once =====
                yield return GateInput.LookAt(cam, b.At + Vector3.up * 0.45f, 1.5f, 200); yield return Seconds(5f); See32("8_bench_built"); yield return null; felt0 = Cold32(sp);
                phase30 = "making the clothes"; float warmBefore = SnowRig32;
                for (int tries = 0; tries < 3 && !FrozenDead.ClothesOn && !Dead30; tries++) { yield return BenchF32(craft); if (craft.ListShown && !FrozenDead.ClothesOn) { Say($"  F on the bench showed its list, not the clothes ('{W.LastSay}')"); yield return GateInput.Tap(Key.F); yield return Seconds(0.2f); } }
                Check22(FrozenDead.ClothesOn && SnowRig32 == fz.settings.frozen.clothesC, $"7: F on the built bench makes the clothes and he wears them (on {FrozenDead.ClothesOn}; worn {warmBefore:+0;-0} -> {SnowRig32:+0;-0} C; scraps left {inv.Inv.CountOf("scrap")}; '{W.LastSay}') at {Time.time - tStart:0} s of play, {O.Clock.Face}");
                if (!FrozenDead.ClothesOn) { End32("FAULT", "the clothes were not made", ""); yield break; }
                made = $"clothes made at {Time.time - tStart:0} s ({(Time.time - tStart) / 60f:0.0} min), {O.Clock.Face}";
                yield return Seconds(1.5f); See32("9_clothes_on"); yield return null; Say($"  {made}"); Say($"  BEFORE, the coat on, at the bench: {felt0}"); Say($"  AFTER, the clothes on, at the bench: {Cold32(sp)}");
                Check22(CraftAsk.Done && !CraftAsk.Open && teach.Strips == 0 && teach.Tree == null, $"8: the teaching stops once they are made ({Ask32()}; {teach.Strips} marked, the tree {(teach.Tree != null ? "marked" : "clear")})");
                // out of the hull's lee, on the open flat: the number the job is judged by
                { var open = sp + new Vector3(45f, 0f, 0f); open.y = r.GroundY(open.x, open.z); // the way out to the trees: low, flat, walked in every run
                  yield return Go32(open, 2f, 90f); yield return Seconds(6f); float felt = cb30.FeltNow; string on = Cold32(sp); See32("10_open_flat"); yield return null; Check22(felt >= -0.5f && Flat(pl.position - sp).magnitude > 30f, $"8: on the open flat {Flat(pl.position - sp).magnitude:0} m from the wake spot and its fire, clothes on, it feels {felt:0.0} C (wants 0 or better; red below -0.5): {on}");
                  // the night is still hard with them on: the same spot, the clock set by the gate
                  O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 23f)); Forced40(forced40 + "; then the clock set to 23:00"); yield return Seconds(8f); float dark = cb30.FeltNow; Say($"  FORCED: the clock set to 23:00 by the gate. The same spot at night, clothes on: {Cold32(sp)}"); See32("11_same_spot_at_night"); yield return null; Check22(dark < -0.5f, $"8: the night stays hard with the clothes on: {dark:0.0} C (it was {felt:0.0} C by day)"); }
            }
            if (W.Hands.Count > 0) { yield return GateInput.Tap(Key.Q); yield return Seconds(0.3f); }
            if (inv.Inv.Selected >= 0) { yield return GateInput.Tap(GateInput.Digit(inv.Inv.Selected)); yield return Seconds(0.3f); } // hands empty: the rifle

            if (!Walk32) { Say($"  the whole run: {Time.time - tStart:0} s of play; {made}"); End32(FrozenDead.ClothesOn ? "CLOTHES ON" : "NO CLOTHES", made, ""); yield break; }
            // ===== 8. the dry way to sleeper 1 =====
            phase30 = "the dry way to sleeper 1"; float tWalk = Time.time, w0 = walked30, logT = -99f, warm0 = cb30.Warmth, warmLow = cb30.Warmth, feltLow = 99f, deepest = 0f, wettest = 0f; int fights = 0, stuck0 = stuck30;
            Say($"  the walk starts at {O.Clock.Face}, {Flat(pl.position - sp).magnitude:0} m from the wake spot, wearing {(FrozenDead.ClothesOn ? "the made clothes" : FrozenDead.CoatC > 0f ? "the coat" : "nothing")} ({SnowRig32:+0;-0} C)");
            var pts = dry32.Skip(1).Select(v => { var p3 = new Vector3(v.x, 0f, v.y); p3.y = r.GroundY(p3.x, p3.z); return p3; }).ToList();
            var slAt = sl.transform.position; pts.Add(slAt - Flat(slAt - pts[pts.Count - 1]).normalized * 6f);
            System.Func<bool> watch = () =>
            {
                if (Time.time - logT >= 10f) { logT = Time.time; Say($"  walk {Time.time - tWalk:0} s, {Flat(pl.position - slAt).magnitude:0} m to sleeper 1: {Cold32(sp)}"); }
                warmLow = Mathf.Min(warmLow, cb30.Warmth); feltLow = Mathf.Min(feltLow, cb30.FeltNow); deepest = Mathf.Max(deepest, T.Player.WaterHere); wettest = Mathf.Max(wettest, T.Player.Wet);
                Nearest30(pl.position, out float bd); return bd < 9f;
            };
            for (int i = 0; i < pts.Count && !Dead30 && Time.time - tWalk < 900f; i++)
            {
                while (!Dead30 && Time.time - tWalk < 900f)
                {
                    yield return Go30(pts[i], i == pts.Count - 1 ? 2.5f : 4f, 900f - (Time.time - tWalk), true, false, watch);
                    if (go30Why == "stopped") { fights++; yield return Fight30(14f, 25f); continue; }
                    if (go30Why.StartsWith("stuck") && sides32 < 6)
                    {   // a hull, a bank: a step 12 m to one side, then the point again
                        sides32++; var me = pl.position; var via = me + Vector3.Cross(Vector3.up, Flat(pts[i] - me).normalized) * (sides32 % 2 == 1 ? 12f : -12f) - Flat(pts[i] - me).normalized * 3f; via.y = r.GroundY(via.x, via.z);
                        Say($"    stuck on the way to point {i + 2}: a side step to ({via.x:0}, {via.z:0})"); yield return Go30(via, 1.5f, 30f, false, false, watch); continue;
                    }
                    break;
                }
                if (Dead30) break;
                Say($"  point {i + 2} of the dry way {(go30Ok ? "reached" : "NOT reached: " + go30Why)} at {Time.time - tWalk:0} s: {Cold32(sp)}");
                if (!go30Ok) break;
            }
            if (Dead30) { Say($"  the walk until he fell: {walked30 - w0:0} m in {Time.time - tWalk:0} s; lowest warmth {warmLow:0}, lowest feels {feltLow:0.0} C; deepest water {deepest:0.00} m, wettest {wettest:0.00}"); yield return Died32(); yield break; }
            bool there = go30Ok && Flat(pl.position - slAt).magnitude < 10f;
            string arr = $"warmth {warm0:0} -> {cb30.Warmth:0} on arrival (lowest {warmLow:0}), health {cb30.Health:0}, feels {cb30.FeltNow:0.0} C (lowest {feltLow:0.0})";
            Check22(there, $"8: he walks the dry way to sleeper 1: {walked30 - w0:0} m in {Time.time - tWalk:0} s, stuck {stuck30 - stuck0} times, {fights} fights; {arr}; deepest water {deepest:0.00} m, wettest {wettest:0.00}; it is {O.Clock.Face}{(there ? "" : $"; NOT there: {Flat(pl.position - slAt).magnitude:0} m off; {go30Why}")}");
            Say($"  the whole run: {Time.time - tStart:0} s of play ({(Time.time - tStart) / 60f:0.0} min); {made}; {fights32} fights at the crash");
            End32(there ? "ARRIVED" : "FAULT", there ? made : "the walk: " + go30Why, arr);
        }
        static float SnowRig32 => GE.Survival.Snow.SnowRig.ClothesC;
    }
}
