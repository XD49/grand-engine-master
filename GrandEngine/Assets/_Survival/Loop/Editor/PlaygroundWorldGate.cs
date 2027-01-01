using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Loop.Grid;
using GE.Survival.Playground;
using GE.Survival.Playground.EditorTools;
using GE.Survival.Rig;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Loop.EditorTools
{
    // ONE-1 sha 3: the world's carry abilities on the one player (PlayerRig) in Survival_Playground, by real keys:
    //   a log taken and hauled, no climb with the hands full (the Lead's rule, one short line), the climb again with the hands free,
    //   the sledge made at the bench, pulled on its rope, a log laid on it, a fire lit with a match and fed, a slab and a wall piece set.
    // What the gate sets itself (not the player) is said in each line: the bench built, the reeds, the logs by the bench, nothing at the fire (the yard's own kindling pile is lit).
    //   Unity -projectPath . -executeMethod GE.Survival.Loop.EditorTools.LoopTools.PlaygroundWorldGate -logFile <log>   (WINDOWED)
    public static partial class LoopTools
    {
        public static void PlaygroundWorldGate() => GateGo(PlaygroundWorldRun(), PlaygroundTools.ScenePath, () => { GateInput.StopToTurn = true; PlaygroundTools.MakeScene(); });

        static string PgwPath(Transform t) { string p = t.name; while (t.parent) { t = t.parent; p = t.name + "/" + p; } return p; }
        static IEnumerator PlaygroundWorldRun()
        {
            float t = Time.time; PlaygroundWorld pw = null; PlaygroundHost host = null;
            while ((W == null || !W.Ready || K == null || I == null || I.Inv == null || L == null || (pw = Object.FindAnyObjectByType<PlaygroundWorld>()) == null || !pw.Started || pw.Relaid < 3
                || (host = Object.FindAnyObjectByType<PlaygroundHost>()) == null || !host.Ready) && Time.time - t < 120f) yield return null;
            if (pw == null || !pw.Started || host == null) { Check(false, "the playground with the world's rigs did not come up"); PgDone(); yield break; }
            var rig = W; var k = K; var inv = I; var o = O; var ls = L.settings; var pl = o.Valley.Player.transform; var g = o.Valley.Ground;
            var h = rig.GetComponent<LoopHaul>(); var pr = host.Rig; var mix = host.Mix; var grid = Object.FindAnyObjectByType<GridBuild>();
            Time.captureFramerate = 30;
            yield return Seconds(2f);
            HwPumpOn();
            GateInput.Begin(); yield return null; yield return null;
            CursorGate.Driven = Application.isBatchMode; // JOINT-17 (the Lead 1 Jan), as fire-status 978ab270e: no window in batch, the mouse and keys count as his; without it W and the turns never reach him
            void PgDone() { CursorGate.Driven = false; Done(); }
            yield return GateInput.Click(); yield return null;
            Vector3 On(Vector3 p) => new Vector3(p.x, g.SurfaceHeight(p.x, p.z), p.z);
            var camp = rig.CampAt;

            // ===== 0. the one player carries the world's rules =====
            var count0 = PlayerCount.Take("the world's rigs in, at the start");
            Check(pr && o.Valley.Player == pr.Player && o.Valley.Camera == pr.Cam && count0.Players == 1 && count0.Rigs == 1 && count0.Cameras == 1 && count0.Bodies == 1 && count0.OldBodies == 0,
                $"0: the world's rigs read the one player: {count0.Summary}");
            Check(h != null && grid != null && rig.GetComponent<LoopGrip>() && rig.GetComponent<LoopSwing>(), $"0: haul {(h != null)}, building {(grid != null)}, the hands' grip {(bool)rig.GetComponent<LoopGrip>()}, the swing {(bool)rig.GetComponent<LoopSwing>()}");
            Check(Flat(pl.position - host.Course.At(host.Course.Lanes[host.LaneAt], -3f)).magnitude < 1.5f && Mathf.Abs(Mathf.DeltaAngle(pr.Cam.Yaw, 0f)) < 5f,
                $"0: Play begins at the lane foot facing the slope (he is {Flat(pl.position - host.Course.At(host.Course.Lanes[host.LaneAt], -3f)).magnitude:0.0} m off it, view {pr.Cam.Yaw:0} deg); the camp lies {Flat(camp - pl.position).magnitude:0} m behind him on the yard's floor");

            string Where(string when, Vector3 to) { var cc = pl.GetComponent<CharacterController>(); var d = to - pl.position; d.y = 0f; string hit = Physics.Raycast(pl.position + Vector3.up * 0.9f, d.normalized, out var hh, Mathf.Max(0.1f, d.magnitude)) ? $"{hh.collider.name} at {hh.distance:0.0} m" : "nothing"; return $"LOOPC PLAYGROUND WHERE {when} (the Lead 1 Jan, check only): he at {pl.position}, ground there {g.SurfaceHeight(pl.position.x, pl.position.z):0.00}, parent {(pl.parent ? pl.parent.name : "none")}, active {pl.gameObject.activeInHierarchy}; the camp {camp}; the log pile {pw.LogPile}; the goal {to}, {d.magnitude:0.0} m from him; controller {(cc ? $"on {cc.enabled}, grounded {cc.isGrounded}, velocity {cc.velocity}" : "none")}; cursor {Cursor.lockState}, Driven {CursorGate.Driven}, Locked {CursorGate.Locked}; time x{Time.timeScale}, frame {Time.frameCount}, paused {UnityEditor.EditorApplication.isPaused}; between him and the goal: {hit}"; }
            Debug.Log(Where("at the start", pw.LogPile));
            string St(string when, Vector3 to) => Where(when, to) + $" | STATE climbing {mix.Climbing} (exiting {mix.ClimbExiting}), on the wall {(pr.Free && pr.Free.OnWall)}, climbs begun {pr.Climber.Starts}, dead {mix.Dead}, input on {(host.Input && host.Input.enabled)}, the climber's input {(pr.Climber.Input && pr.Climber.Input.enabled)}, cursor gate {CursorGate.Locked} (driven {CursorGate.Driven}), view yaw {pr.Cam.Yaw:0.0} pitch {pr.Cam.Pitch:0.0}, move {pr.Player.Move}, the bench list {k.ListShown}"; // the Lead 1 Jan (fw-pg-a): from the block on his walks and aims did not arrive; which state holds him
            // ===== 1. a log taken and hauled; the rifle on his back =====
            WoodPiece lg = null; foreach (var p in rig.W.Pieces) if (p.Kind == "trunk" && !p.Held && Flat(p.Mid - pw.LogPile).magnitude < 2.2f) { lg = p; break; }
            Check(lg != null, $"1: a log lies on the log pile ({(lg != null ? $"{lg.Len:0.0} m, {lg.Cm:0} cm, {lg.Kg:0} kg" : "none")})");
            if (lg == null) { PgDone(); yield break; }
            // the pile is thrown at random: the first log of the list may lie under another, which the crosshair then meets from every side. The top one first, then the rest
            foreach (var p in rig.W.Pieces.Where(p => p.Kind == "trunk" && !p.Held && Flat(p.Mid - pw.LogPile).magnitude < 2.2f).OrderByDescending(p => p.Mid.y).ToList())
            {
                lg = p;
                Debug.Log(Where("before the walk to the log", Beside(lg, 1.6f))); yield return Walk(Beside(lg, 1.6f), 0.4f, 90f); Debug.Log(Where("after the walk to the log", Beside(lg, 1.6f)));
                yield return TakeLog(lg);
                if (tookLog) break;
                Debug.Log($"LOOPC the log #{p.Id} was not taken {takeNote}");
            }
            if (!tookLog) Debug.Log("LOOPC no log taken: the checks of the full hands, the haul and the refused climb below are red for that reason alone");
            bool dragged = rig.Dragged == lg, arms = rig.Hands.Contains(lg);
            Check(tookLog, $"1: F on the log: {(dragged ? "dragged by its end" : arms ? "across his arms" : "not taken")} {takeNote}");
            yield return Seconds(3.0f);
            Check(pw.HandsBusy && !string.IsNullOrEmpty(pr.HandsFull) && mix.RifleStowed, $"1: his hands are full ('{pr.HandsFull}'); the rifle on his back {mix.RifleStowed} (stow {mix.StowW:0.00})");
            Shot("pgw_1_log_taken", pl.position + pl.right * 2.6f + Vector3.up * 1.3f + pl.forward * 0.6f, pl.position + Vector3.up * 0.9f, "ONE-1 sha 3: a log taken on the one player: the rifle on his back, the hands on the wood");
            // to the foot of the lane Play begins on: a slope the bare hands climb (a 45 degree rock lane; the Lead: hillsides from 42 degrees are climbs in the whole world)
            int lk = host.Course.Lanes.FindIndex(l => Mathf.Abs(l.Deg - 45f) < 0.5f && l.Name.Contains("rock")); if (lk < 0) lk = host.LaneAt;
            var lane = host.Course.Lanes[lk]; var foot = host.Course.At(lane, -2.0f); var upSlope = host.Course.At(lane, 8f);
            var from = pl.position; float th = Time.time; yield return Walk(foot, 0.4f, 120f); float hs = Time.time - th; float went = Flat(pl.position - from).magnitude;
            Check((rig.Dragged == lg || rig.Hands.Contains(lg)) && Flat(lg.Mid - pl.position).magnitude < 3.2f && went > 10f,
                $"1: the log hauled {went:0} m in {hs:0} s ({went / Mathf.Max(0.1f, hs):0.00} m/s): it is {Flat(lg.Mid - pl.position).magnitude:0.0} m from him, still in his hands {(rig.Dragged == lg || rig.Hands.Contains(lg))}");

            // ===== 2. hands full: no climb, one short line; hands free: the climb =====
            yield return GateInput.LookAt(pr.Cam, upSlope, 2f); yield return Seconds(2.2f); yield return GateInput.LookAt(pr.Cam, upSlope, 2f);
            int starts0 = pr.Climber.Starts, ref0 = pr.FullRefusals; float y0 = pl.position.y; bool onWall = false, full = true; string why = "", held = "";
            GateInput.Hold(Key.W, true); float tp = Time.time;
            while (Time.time - tp < 4f) { onWall |= mix.Climbing || (pr.Free && pr.Free.OnWall); full &= !string.IsNullOrEmpty(pr.HandsFull); if (pr.FullRefusals > ref0 && why == "") why = pr.FullWhy; held = pr.FullWhy; if (Time.time - tp > 2.5f && Time.time - tp < 2.6f) GateInput.Hold(Key.Space, true); else GateInput.Hold(Key.Space, false); yield return null; }
            GateInput.Hold(Key.Space, false); GateInput.Hold(Key.W, false); yield return Seconds(0.6f);
            Debug.Log($"LOOPC pushed at the slope with the log: he stands {pl.position} (the slope begins at z 0); the rule while W was held: {held}; at the refusal: {why}");
            Check(pr.FullRefusals > ref0 && pr.Climber.Starts == starts0 && !onWall && full && pl.position.y - y0 < 0.6f && pw.Refusals > 0 && rig.LastSay.Contains("to climb"),
                $"2: W held 4 s and Space at the {lane.Name} slope with the log: no climb (starts {starts0} -> {pr.Climber.Starts}, on the wall {onWall}), refused {pr.FullRefusals - ref0} time(s), said '{rig.LastSay}'; he is {pl.position.y - y0:+0.00;-0.00} m up, the log still in his hands {full}");
            // the log put down (F lets a dragged one go, Q sets down what is in the arms)
            if (rig.Dragged != null) yield return GateInput.Tap(Key.F); else yield return GateInput.Tap(Key.Q);
            yield return Seconds(1.0f);
            Check(rig.Dragged == null && !rig.Hands.Contains(lg) && string.IsNullOrEmpty(pr.HandsFull), $"2: the log put down: hands free (the line '{pr.HandsFull}')");
            host.GoToLane(lk, -3f); yield return Seconds(0.8f); // back to the lane's foot, clear of the log
            yield return GateInput.LookAt(pr.Cam, upSlope, 2f); yield return Frames(4);
            float y1 = pl.position.y; GateInput.Hold(Key.W, true); float tc = Time.time; bool began = false;
            while (Time.time - tc < 8f && !began) { began = mix.Climbing || (pr.Free && pr.Free.OnWall) || pr.Climber.Starts > starts0; if (Time.time - tc > 3f) GateInput.Hold(Key.Space, Mathf.Repeat(Time.time, 0.6f) < 0.1f); yield return null; }
            GateInput.Hold(Key.Space, false); yield return Seconds(1.5f); GateInput.Hold(Key.W, false);
            began |= pl.position.y - y1 > 1.0f;
            Check(began, $"2: with his hands free the same keys begin the climb (starts {starts0} -> {pr.Climber.Starts}, on the wall {(pr.Free && pr.Free.OnWall)}, climbing {mix.Climbing}); he is {pl.position.y - y1:+0.00;-0.00} m up");
            if (pr.Free && pr.Free.OnWall) pr.Free.LetGo("the gate goes on");
            // a ledge climb with the world's rigs in (the body's own gates run without them): the yard's 2.2 m block, W and Space
            {
                var bk = PlaygroundYard.Blocks.Where(q => Mathf.Abs(q.Tilt) < 0.5f).OrderBy(q => Mathf.Abs(q.H - 2.2f)).First();
                var stand = new Vector3(bk.X, 0f, bk.ZFront - 1.6f); host.GoTo(On(stand), 0f); yield return Seconds(0.8f);
                yield return GateInput.LookAt(pr.Cam, new Vector3(bk.X, bk.H, bk.ZFront + 0.5f), 1.5f); yield return Frames(4);
                { var qq = pr.Climber.Query(); var cp = pl.position + Vector3.up * 1.2f; // the body's gates cast from 1 m before him toward the face: what does that ray meet first here?
                  Debug.Log("LOOPC the walker gate's own ray at the block (1 m before his chest, toward the face): " + (GE.Survival.AnimMix.LedgeFind.Ray(qq, cp - Vector3.forward, Vector3.forward, 1f, out var lh) ? $"meets '{PgwPath(lh.collider.transform)}' ({lh.collider.GetType().Name}, trigger {lh.collider.isTrigger}, layer {LayerMask.LayerToName(lh.collider.gameObject.layer)}) after {lh.distance:0.000} m" : "meets nothing")); }
                float yb = pl.position.y; int sb = pr.Climber.Starts; GateInput.Hold(Key.W, true); float tb = Time.time; float topY = yb;
                while (Time.time - tb < 6f) { GateInput.Hold(Key.Space, Time.time - tb > 0.8f && Time.time - tb < 0.9f); topY = Mathf.Max(topY, pl.position.y); if (Time.time - tb > 3.5f || pl.position.y - yb > bk.H - 0.35f) GateInput.Hold(Key.W, false); /* the Lead 1 Jan (fw-pg-b): W let go once he is up; held 3.5 s he walked off the 3 m block's far side */ yield return null; }
                GateInput.Hold(Key.Space, false); GateInput.Hold(Key.W, false); yield return Seconds(0.5f);
                Check(pl.position.y - yb > bk.H - 0.35f && pr.Climber.Starts > sb, $"2: W and Space at the yard's {bk.H:0.0} m block ('{bk.Name}'): he stands on it (he is {pl.position.y - yb:+0.00;-0.00} m up, highest {topY - yb:0.00}; climbs begun {sb} -> {pr.Climber.Starts}); he stood at {stand}, ends {pl.position}");
                Debug.Log(St("after the block", stand)); // WHERE 1
            }
            host.GoTo(On(camp + new Vector3(-3f, 0f, 3f)), 180f); yield return Seconds(0.8f);
            Debug.Log(St("put at the camp", camp)); // WHERE 2

            // ===== 3. the sledge: made at the bench, pulled on its rope, a log laid on it =====
            // set by the gate: the bench built 4 m off the camp, the reeds, the logs by the bench (the wood gate builds the bench by keys)
            while (inv.Inv.CountOf("reeds") < ls.sledgeCord) if (inv.Inv.Add("reeds", "reeds") < 0) break;
            var benchAt = On(camp + new Vector3(-4f, 0f, 2f));
            k.StartBench(); yield return null; yield return null;
            if (k.TheBench != null) { k.TheBench.At = benchAt; k.TheBench.Yaw = 90f; }
            typeof(LoopCraft).GetMethod("Pose", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.Invoke(k, new object[] { k.TheBench });
            k.SetBench(); typeof(LoopCraft).GetMethod("Build", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.Invoke(k, new object[] { k.TheBench });
            yield return null;
            var byBench = new List<WoodPiece>();
            for (int i = 0; i < ls.sledgeLogs + 1; i++)
            {
                var at = On(benchAt + new Vector3(-1.2f - 0.35f * i, 0f, -1.6f)) + Vector3.up * (ls.logMinCm * 0.006f);
                var p = rig.W.MakeOf("trunk", ls.logMinCm + 2f, ls.logLenM, 0f, at - Vector3.forward * (ls.logLenM * 0.5f), at + Vector3.forward * (ls.logLenM * 0.5f)); rig.W.Pieces.Add(p); rig.PlaceAt(p, at, Vector3.forward); byBench.Add(p);
            }
            yield return Seconds(1.0f);
            Check(k.TheBench != null && k.TheBench.Built && inv.Inv.CountOf("reeds") >= ls.sledgeCord && byBench.All(p => h.IsLog(p)) && k.SledgeReady,
                $"3: set by the gate: the bench built, {inv.Inv.CountOf("reeds")} reeds, {byBench.Count} logs by the bench (each a log: {byBench.All(p => h.IsLog(p))}); the sledge is ready {k.SledgeReady}");
            yield return Walk(benchAt + new Vector3(1.7f, 0f, 0f), 0.35f, 60f);
            yield return Aim(benchAt + Vector3.up * 0.4f);
            Debug.Log(St("aimed at the bench", benchAt) + $", aimed '{(rig.Aimed != null ? rig.Aimed.Name : "none")}', camera facing {pr.Cam.transform.forward}"); // WHERE 3
            yield return GateInput.Tap(Key.F); yield return Frames(4);
            Debug.Log(St("F on the bench", benchAt)); // WHERE 4
            // JOINT-17 (the Lead 1 Jan): the cursor lines read the real lock (Cursor.lockState), not CursorGate.Locked, which Driven holds true in batch; in batch no real lock can be had, so those parts read NOT PROVEN IN BATCH
            bool RealLocked() => Cursor.lockState == CursorLockMode.Locked;
            void LockLine(bool ok, string what) { if (Application.isBatchMode) { Debug.Log($"LOOPC NOT PROVEN IN BATCH (the real cursor lock): {what} (it read {(ok ? "true" : "false")})"); if (!unproven.Contains("cursor lock")) unproven += (unproven == "" ? "" : "; ") + "the real cursor lock cannot be proven in batch"; } else Check(ok, what); }
            bool oneWin = GE.Survival.Inventory.OneWindow.On && inv.PackShown; // the Lead 1 Jan (fw-pg-b): with play.one_window on, F on the built bench opens the one window (WINDOW-ROWS-1), his sledge is made from its SLEDGE row; off: the old list, as before
            Check(oneWin || (k.ListShown && k.BenchList().Contains("READY")), oneWin ? "3: F on the bench: the one window opens (play.one_window)" : $"3: F on the bench: the list: {k.BenchList().Replace("\n", " | ")}");
            LockLine(k.ListShown && !RealLocked(), $"3: F on the bench: the cursor free with the list open (lock {Cursor.lockState})");
            var list = inv.ListRect; var hud = list ? list.GetComponentInParent<Canvas>() : null;
            if (oneWin) // a batch run does not click inside the window's drawn tiles: StartMake is called here, which is what the tile's click calls (OneWindowView.MakeClick)
            {
                var gh = Object.FindAnyObjectByType<GE.Survival.Hud.GameHud>(); var win = gh ? typeof(GE.Survival.Hud.GameHud).GetProperty("Window")?.GetValue(gh) : null; var bk2 = win?.GetType().GetProperty("Book")?.GetValue(win); // by reflection: this assembly does not reference the window's (Inventory.View, .Make)
                object rk = null; if (bk2?.GetType().GetMethod("Listed")?.Invoke(bk2, null) is System.Collections.IEnumerable rs) foreach (var r in rs) if ((string)r.GetType().GetField("Maker")?.GetValue(r) == "loop_sledge") rk = r; bool asked = rk != null && (bool)win.GetType().GetMethod("StartMake").Invoke(win, new[] { rk });
                float tq = Time.time; while (asked && h.TheSledge == null && Time.time - tq < 60f) yield return null;
                Debug.Log($"LOOPC the one window: the SLEDGE row '{(rk != null ? (string)rk.GetType().GetField("Name")?.GetValue(rk) : "none")}' asked {asked} (StartMake, as the tile's click calls it; not clicked in batch), the sledge after {Time.time - tq:0.0} s: {h.TheSledge != null}");
                yield return GateInput.Tap(LoopModes.PackKey); yield return Frames(4); // the pack key shuts the window; his keys come back a frame later
            }
            else if (list) yield return GateInput.ClickOn(list, hud && hud.renderMode != RenderMode.ScreenSpaceOverlay ? hud.worldCamera : null);
            yield return Frames(4);
            var sl = h.TheSledge;
            Check(k.SledgeMade && sl != null, $"3: a left click on the list's SLEDGE line: the sledge made {(sl != null ? Flat(sl.At - benchAt).magnitude : -1f):0.0} m off the bench; reeds left {inv.Inv.CountOf("reeds")}");
            if (k.ListShown) { yield return GateInput.Tap(Key.F); yield return Frames(4); } // F closes the list (making the sledge may have closed it)
            if (!RealLocked()) { yield return GateInput.Click(); yield return Frames(3); }   // a click locks the cursor again
            Check(!k.ListShown && !inv.PackShown, $"3: the list closed {!k.ListShown}, the window shut {!inv.PackShown}");
            LockLine(RealLocked(), $"3: a click locks the cursor again (lock {Cursor.lockState})");
            if (sl != null)
            {
                Vector3 SF() => Quaternion.Euler(0f, sl.Yaw, 0f) * Vector3.forward;
                yield return Walk(On(sl.Front.position + SF() * 1.0f), 0.35f, 60f);
                yield return Aim(sl.Front.position);
                yield return GateInput.Tap(Key.F); yield return Frames(4);
                Check(h.Roped && h.NoRun, $"3: F on the sledge's front: the rope in his hand {h.Roped}, no run {h.NoRun}");
                yield return Seconds(1.0f);
                Check(pr.HandsFull != null && pr.HandsFull.Contains("rope") && mix.RifleStowed, $"3: on the rope his hands are full ('{pr.HandsFull}'), the rifle on his back {mix.RifleStowed}");
                float tr0 = sl.TravelM; var out0 = pl.position; yield return Walk(On(out0 + new Vector3(-9f, 0f, -3f)), 0.8f, 90f);
                Shot("pgw_3_sledge_on_the_rope", pl.position + pl.right * 3.2f + Vector3.up * 1.5f, (pl.position + sl.At) * 0.5f + Vector3.up * 0.6f, "ONE-1 sha 3: the sledge pulled on its rope by the one player");
                Check(Flat(sl.At - pl.position).magnitude < ls.ropeM + 1.5f && sl.TravelM - tr0 > 3f, $"3: the empty sledge pulled {Flat(pl.position - out0).magnitude:0} m: it followed {sl.TravelM - tr0:0.0} m and lies {Flat(sl.At - pl.position).magnitude:0.0} m behind him");
                yield return GateInput.Tap(Key.F); yield return Frames(4);
                Check(!h.Roped && string.IsNullOrEmpty(pr.HandsFull), $"3: F: the rope let go (hands free: '{pr.HandsFull}')");
                // a log from the bench laid on it
                WoodPiece one = null; foreach (var p in byBench) if (rig.W.Pieces.Contains(p) && !p.Held) one = p; // the one the sledge did not use up
                Debug.Log($"LOOPC the log left by the bench: {(one != null ? $"#{one.Id} at {one.Mid}" : "none")}; he stands {pl.position}, the sledge {sl.At}");
                if (one == null) { Check(false, "3: no log is left by the bench"); PgDone(); yield break; }
                yield return Walk(Beside(one, 1.2f), 0.35f, 90f); yield return TakeLog(one);
                if (tookLog)
                {
                    var side = On(sl.At + Quaternion.Euler(0f, sl.Yaw, 0f) * Vector3.right * 1.4f);
                    yield return Walk(side, 0.4f, 120f); yield return Aim(sl.At + Vector3.up * 0.2f);
                    yield return GateInput.Tap(Key.F); yield return Frames(6);
                }
                Check(tookLog && sl.Load.Count == 1, $"3: a log carried to the sledge and F: laid on ({sl.Load.Count} on it, {h.LoadKg:0} kg) {(tookLog ? "" : "the log was not taken " + takeNote)}");
                yield return Walk(On(sl.Front.position + SF() * 1.0f), 0.35f, 60f); yield return Aim(sl.Front.position);
                yield return GateInput.Tap(Key.F); yield return Frames(4);
                float tr1 = sl.TravelM; float pull = 0f; int pn = 0; var wk = Walk(On(pl.position + SF() * 11f), 0.8f, 90f); while (wk.MoveNext()) { pull += h.PullKg; pn++; yield return wk.Current; }
                Check(h.Roped && sl.Load.Count == 1 && sl.TravelM - tr1 > 3f, $"3: the loaded sledge pulled {sl.TravelM - tr1:0.0} m, the log still on it ({sl.Load.Count}), pull {pull / Mathf.Max(1, pn):0} kg on average");
                yield return GateInput.Tap(Key.F); yield return Frames(4);
            }

            // ===== 4. a fire lit with a match, and fed =====
            // the kindling pile itself is lit where it lies (a player can; the pile is not refilled while it burns)
            var lay = pw.KindlingPile; lay.y = g.SurfaceHeight(lay.x, lay.z);
            var tinder = rig.W.Pieces.Where(p => p.Kind == "twig" && !p.Held && Flat(p.Mid - lay).magnitude < 1.5f).OrderBy(p => Flat(p.Mid - lay).magnitude).ToList();
            var fireStand = On(lay + new Vector3(-1.4f, 0f, 0f));
            Debug.Log(St("before the walk to the kindling", fireStand)); // WHERE 5
            yield return Walk(fireStand, 0.35f, 90f);
            Debug.Log(St("after the walk to the kindling", fireStand)); // WHERE 6
            Debug.Log($"LOOPC at the kindling: he stands {pl.position}, the pile {lay}, {tinder.Count} kindling pieces on it");
            int m0 = inv.Inv.CountOf(LoopInventory.Match), struck0 = inv.MatchesStruck; bool lit = false; float tl = Time.time; int tries = 0;
            for (; tries < 6 && !lit && tinder.Count > 0; tries++)
            {
                var tw = tinder[tries % tinder.Count]; var at = Vector3.Lerp(tw.A, tw.B, tries < tinder.Count ? 0.5f : 0.3f);
                yield return Aim(at, 0.5f); yield return Seconds(0.4f); yield return Aim(at, 0.5f); yield return Frames(3);
                float wet = 0f; foreach (var sg in tw.S) wet = Mathf.Max(wet, sg.Wet);
                Debug.Log($"LOOPC match try {tries}: the piece {tw.Name} {tw.Cm:0.0} cm wet {wet:0.00} at {at}; match pick {(rig.MatchPick != null ? rig.MatchPick.Name : "none")}, aimed {(rig.Aimed != null ? rig.Aimed.Name : "none")}, aim point {rig.AimPoint}; camera {pr.Cam.transform.position} facing {pr.Cam.transform.forward}, its aim ray from {pr.Cam.AimRay.origin} along {pr.Cam.AimRay.direction}; cursor locked {CursorGate.Locked}, pieces {rig.W.Pieces.Count}, in the world's list {rig.W.Pieces.Contains(tw)}, held {tw.Held}, fixed {tw.Fixed}");
                yield return GateInput.Tap(Key.C); float t1 = Time.time;
                while (Time.time - t1 < 4f && !lit) { lit = rig.W.Pieces.Any(p => p.AnyHot && Flat(p.Mid - lay).magnitude < 1.5f); yield return null; }
            }
            Check(lit && inv.MatchesStruck > struck0 && inv.Inv.CountOf(LoopInventory.Match) == m0 - (inv.MatchesStruck - struck0),
                $"4: C at the kindling pile: {inv.MatchesStruck - struck0} match(es) struck ({m0} -> {inv.Inv.CountOf(LoopInventory.Match)}) in {tries} tries, it caught {lit} after {Time.time - tl:0.0} s; said '{rig.LastSay}'");
            // fed: a stick from the pile into the hand, hold Q at the fire
            WoodPiece st = null; foreach (var p in rig.W.Pieces) if (p.Kind == "stick" && !p.Held && !p.AnyHot && Flat(p.Mid - pw.StickPile).magnitude < 2.2f) { st = p; break; }
            if (st != null)
            {
                Debug.Log($"LOOPC the stick: #{st.Id} at {st.Mid}, the pile {pw.StickPile}; he stands {pl.position}");
                yield return Walk(Stop(st.Mid, 1.1f), 0.35f, 90f); yield return Aim(st.Mid, 0.5f); yield return Frames(4);
                int sk0 = inv.Inv.CountOf("stick"); yield return GateInput.Tap(Key.F); yield return Frames(6);
                bool got = inv.Inv.CountOf("stick") > sk0 || rig.Live != null;
                Check(got, $"4: F on a stick of the pile: taken (sticks in the pack {sk0} -> {inv.Inv.CountOf("stick")}, in the hand {(rig.Live != null ? rig.Live.Name : "nothing")}); aimed '{inv.AimNote()}'");
                if (rig.Live == null) { int at = -1; for (int i = 0; i < inv.Inv.BarSlots; i++) if (inv.Inv.Slots[i].Id == "stick") { at = i; break; } if (at >= 0) { yield return GateInput.Tap(GateInput.Digit(at)); yield return Frames(6); } }
                yield return Walk(fireStand, 0.35f, 90f);
                yield return Aim(lay + Vector3.up * 0.05f, 0.5f); yield return Frames(6);
                int fed0 = rig.Fed; var inHand = rig.Live;
                yield return GateInput.HoldFor(Key.Q, 0.9f); yield return Seconds(0.6f);
                Shot("pgw_4_fire_fed", pl.position + pl.right * 2.4f + Vector3.up * 1.4f - pl.forward * 0.5f, lay + Vector3.up * 0.3f, "ONE-1 sha 3: the fire he lit with a match, fed with a stick from his hand");
                Check(inHand != null && rig.Fed > fed0 && Flat(inHand.Mid - lay).magnitude < 1.2f, $"4: Q held at the fire with a {(inHand != null ? inHand.Name : "nothing")} in the hand: laid on it (fed {fed0} -> {rig.Fed}, it lies {(inHand != null ? Flat(inHand.Mid - lay).magnitude : -1f):0.00} m from the fire's middle); said '{rig.LastSay}'");
            }
            else Check(false, "4: no stick lies on the stick pile");

            // ===== 5. building pieces: a slab, a wall piece set and taken back =====
            if (grid != null)
            {
                var site = On(camp + new Vector3(-14f, 0f, 6f)); Debug.Log($"LOOPC the building site {site}; he stands {pl.position}");
                yield return Walk(On(site + new Vector3(0f, 0f, -3.5f)), 0.4f, 120f);
                int stones0 = inv.Inv.CountOf("cobble");
                yield return GateInput.Tap(Key.B); yield return Frames(4);
                Check(grid.Holding == GridBuild.Piece.Slab, $"5: B with no slab yet holds the STONE SLAB ('{grid.LastLine}'); {stones0} stones in the pack");
                yield return GateInput.LookAt(pr.Cam, site, 1.5f); yield return Frames(4);
                yield return GateInput.Click(); yield return Frames(6);
                var slab = grid.Slabs.FirstOrDefault();
                mouseLines = true; Check(slab != null && inv.Inv.CountOf("cobble") == stones0 - grid.slabStones, $"5: left mouse sets the slab: {slab?.Cells.Count} cells ({slab?.ValidN} flat), stones {stones0} -> {inv.Inv.CountOf("cobble")}; '{grid.LastLine}'"); mouseLines = false; // JOINT-17 (the Lead 1 Jan): the mouse claim, NOT PROVEN IN BATCH (LoopTools.Check)
                if (slab != null)
                {
                    // hands empty first: a chosen bar place of sticks puts one of them in his hand, and the wall counts only what is in the pack
                    if (inv.Inv.Selected >= 0) { yield return GateInput.Tap(GateInput.Digit(inv.Inv.Selected)); yield return Frames(6); }
                    for (int i = inv.Inv.CountOf("stick"); i < grid.wallSticks; i++) inv.Inv.Add("stick", rig.W.MakeOf("stick", ls.stickCm, ls.stickLenM, 0f, pl.position, pl.position + Vector3.right)); // set by the gate if the pack is short
                    grid.Hold(GridBuild.Piece.Wall);
                    var ck = slab.Cells.Values.Where(c => c.Valid).OrderBy(c => ((Vector2)c.K - new Vector2(0f, 2f)).sqrMagnitude).Select(c => (Vector2)c.K).DefaultIfEmpty(new Vector2(0f, 2f)).First(); // a flat cell (his own tracks in the snow can spoil one)
                    var cell = grid.CellWorld(slab, ck); cell = On(cell) + Vector3.up * 0.05f;
                    yield return Walk(On(grid.CellWorld(slab, ck + new Vector2(0f, -3.5f))), 0.35f, 60f);
                    yield return GateInput.LookAt(pr.Cam, cell, 1f); yield return Frames(4);
                    int st0 = inv.Inv.CountOf("stick"), w0 = slab.Walls.Count;
                    yield return GateInput.Click(); yield return Frames(6);
                    mouseLines = true; Check(slab.Walls.Count == w0 + 1 && inv.Inv.CountOf("stick") == st0 - grid.wallSticks, $"5: left mouse sets a wood wall piece: walls {w0} -> {slab.Walls.Count}, sticks {st0} -> {inv.Inv.CountOf("stick")}; '{grid.LastLine}'"); mouseLines = false; // JOINT-17 (the Lead 1 Jan): the mouse claim, NOT PROVEN IN BATCH (LoopTools.Check)
                    Shot("pgw_5_wall_piece", pl.position - pl.forward * 2.5f + Vector3.up * 2.2f + pl.right * 1.5f, cell + Vector3.up * 0.6f, "ONE-1 sha 3: a slab and a wall piece set by the one player");
                    if (slab.Walls.Count > 0) {
                    var wl = slab.Walls[slab.Walls.Count - 1]; yield return GateInput.LookAt(pr.Cam, wl.transform.position + Vector3.up * 0.5f, 0.8f); yield return Frames(3);
                    int w1 = slab.Walls.Count, st1 = inv.Inv.CountOf("stick");
                    GridBuild.GateRight = true; yield return Frames(6);
                    mouseLines = true; Check(slab.Walls.Count == w1 - 1 && inv.Inv.CountOf("stick") == st1 + grid.wallSticks, $"5: right mouse takes it back: walls {w1} -> {slab.Walls.Count}, sticks {st1} -> {inv.Inv.CountOf("stick")}; '{grid.LastLine}'"); mouseLines = false; // JOINT-17 (the Lead 1 Jan): the mouse claim, NOT PROVEN IN BATCH (LoopTools.Check)
                    }
                }
                grid.Hold(GridBuild.Piece.None); yield return Frames(3);
            }

            // what stands around his chest as a still box (the body's gates measure 'inside a shape' against every such box)
            { var around = Physics.OverlapSphere(pl.position + Vector3.up * 1.2f, 0.001f, ~0, QueryTriggerInteraction.Ignore).OfType<BoxCollider>().Where(q => !q.transform.IsChildOf(pl)).Select(q => { var t = q.transform; string path = t.name; while (t.parent) { t = t.parent; path = t.name + "/" + path; } return $"{path} size {Vector3.Scale(q.size, q.transform.lossyScale)} layer {LayerMask.LayerToName(q.gameObject.layer)}"; }).ToList();
              Debug.Log("LOOPC still boxes his chest is inside: " + (around.Count == 0 ? "none" : string.Join("; ", around))); }
            // ===== 6. the count again, after all that was added at run time =====
            var count1 = PlayerCount.Take("after the haul, the sledge, the fire and the building");
            Check(count1.Players == 1 && count1.Rigs == 1 && count1.Cameras == 1 && count1.Inputs == 1 && count1.Bodies == 1 && count1.OldBodies == 0 && count1.Listeners == 1, $"6: still one player: {count1.Summary}");
            Debug.Log("LOOPC drawers on the screen (they wait for the one HUD, sha 5): " + string.Join("; ", count1.Drawers));
            PgDone();
        }
    }
}
