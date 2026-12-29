using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.FireScene;
using GE.Survival.Loop.BuildPlay;
using GE.Survival.Loop.Grid;
using GE.Survival.Loop.GunPlay;
using GE.Survival.Loop.Siege;
using GE.Survival.Swarm;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Loop.EditorTools
{
    // GUN-4 (Lead 12-19: the automatic rifle), WINDOWED with the real cursor lock:
    //   Unity -projectPath . -executeMethod GE.Survival.Loop.EditorTools.LoopTools.Gun4Gate -logFile <log>        (Survival_GunPlay)
    //   Unity -projectPath . -executeMethod GE.Survival.Loop.EditorTools.LoopTools.Gun4SiegeGate -logFile <log>   (Survival_SiegePlay)
    // GunPlay: 0 the numbers and the start (315 carried); 1 key 4 = the rifle, the K screen (its kinds, its sliders); 2 hold = automatic into
    // the clump (rate, flash, tracers, puffs, the spread grows and settles, the kick); 3 the line, swept; 4 a whole magazine: the last-10
    // tick, the auto reload (2.0 s, seen + heard); 5 dry: one click + the line per press; the pile tops it up; 6 rule 2 per round;
    // 7 the bench in the 30 (plain + the heaviest bullet load)
    // SiegePlay: 1 the box: the rifle's magazines into it and back out; 2 the bench at 200 alive (the swarm kept topped up round him,
    // a gate-only hold keeps him alive), the rifle held on the nearest
    public static partial class LoopTools
    {
        public static void Gun4Gate() { GateGo(Gun4Run(), GunPlayScenePath, MakeGunPlay); }
        public static void Gun4SiegeGate() { GateGo(Gun4SiegeRun(), SiegePlayScenePath, MakeSiegePlay); }
        static void GateGo(IEnumerator run, string scene, System.Action make)
        {
            running = true; errors = 0; firstError = ""; fails.Clear();
            Application.logMessageReceived += OnLog;
            System.Environment.SetEnvironmentVariable(GE.Survival.Playground.HaulYard.OffKey, "off"); // HAUL-WEIGHT-1: these gates play without the weight rule (its own gate turns it on in make)
            make(); EditorSceneManager.OpenScene(scene);
            jobs.Clear(); jobs.Push(run); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static float Pq(List<float> l, float q) { var s = l.OrderBy(x => x).ToList(); return s.Count == 0 ? 0f : s[Mathf.Clamp(Mathf.RoundToInt(q * (s.Count - 1)), 0, s.Count - 1)]; }
        static int HeardN(LoopGun gun, string id) { gun.Heard.TryGetValue(id, out int n); return n; }

        static IEnumerator Gun4Run()
        {
            float t = Time.time; LoopGun gun = null; BuildPlayRules bp = null;
            while ((W == null || !W.Ready || I == null || I.Inv == null || (bp = Object.FindAnyObjectByType<BuildPlayRules>()) == null || bp.Relaid < 3 || (gun = Object.FindAnyObjectByType<LoopGun>()) == null || !gun.Ready) && Time.time - t < 120f) yield return null;
            if (gun == null || !gun.Ready) { Check(false, "the gun pad did not come up"); Done(); yield break; }
            var o = O; var cam = o.Valley.Camera; var pl = o.Valley.Player;
            gun.SetRush(false);
            Directory.CreateDirectory(Out + "gun4");
            Time.captureFramerate = 30;
            yield return Seconds(2f);
            GateInput.Begin(); yield return null; yield return null;
            yield return GateInput.Click(); yield return null;
            Check(CursorGate.Locked, $"0: the cursor locked ({Cursor.lockState})");

            // ===== 0. the numbers, the start =====
            var rf = gun.Frames[3];
            Check(Mathf.Approximately(gun.rifleDamage, 10f) && Mathf.Approximately(gun.rifleRps, 10f) && gun.rifleMag == 45 && Mathf.Approximately(gun.rifleReloadS, 2.0f) && gun.rifleSpareStart == 6 && gun.RifleRounds == 315 && gun.ammoOn,
                $"0: the rifle's defaults (one place, 'rifle (GUN-4)'): damage {gun.rifleDamage:0}, {gun.rifleRps:0} a second, magazine {gun.rifleMag}, reload {gun.rifleReloadS:0.0} s; he starts with {rf.Mag} in + {gun.RifleMags} spare = {gun.RifleRounds} rounds");

            // ===== 1. key 4, the K screen =====
            yield return GateInput.Tap(Key.Digit4); yield return Frames(4);
            Check(gun.FrameNow == GunFrame.Rifle && gun.CurRow.Name == "rifle" && gun.Held != null && gun.Held.gameObject.activeInHierarchy && LoopGun.Takes(GunFrame.Rifle) == ModKind.Bullet,
                $"1: key 4 = the rifle in his hands ('{gun.LastLine}'), {gun.TakesLine}; hint '{(LoopRig.MouseHint != null ? LoopRig.MouseHint() : "")}'");
            Check(gun.Fits(GunMod.Pierce) && gun.Fits(GunMod.Bounce) && gun.Fits(GunMod.Spread) && gun.Fits(GunMod.Burst) && !gun.Fits(GunMod.BiggerArea),
                $"1: it takes the bullet mods and the any-gun ones: pierce, bounce, spread, burst fit; bigger area '{gun.WhyNot(GunMod.BiggerArea)}' (no area without burst)");
            var held = gun.Held; Shot("gun4/gun4_1_rifle_held", pl.transform.position + pl.transform.right * 1.3f + pl.transform.forward * 1.2f + Vector3.up * 1.6f, held.position, "GUN-4: the rifle in his hands (grey-box: receiver, barrel, stock, magazine, sight)");
            yield return GateInput.Tap(Key.K); yield return Frames(4);
            Check(gun.PanelOpen, "1: K opens the panel on the rifle");
            yield return ScreenStill("gun4/gun4_1_k_rifle", "GUN-4: the K screen with the rifle up: bullet + any-gun mods; its numbers on sliders (damage, rate, magazine, reload, spare, spread, growth, settle, kick)");
            yield return GateInput.Tap(Key.K); yield return GateInput.Click();
            Check(!gun.PanelOpen && CursorGate.Locked, "1: K closes, the cursor locked");

            // ===== 2. hold into the clump =====
            var c1 = gun.ClumpAt[1];
            pl.Place(c1 - Vector3.forward * 10f + Vector3.up * 0.1f, 0f); yield return Seconds(1.5f);
            yield return GateInput.LookAt(cam, c1 + Vector3.up * 1.0f, 0.5f);
            int s0 = gun.RifleShots, h0 = gun.Hits, k0 = GunDummy.Kills, p0 = gun.Pellets, al0 = gun.AutoLoops, at0 = gun.AutoTails; int loopFrames = 0; float tt = Time.time; gun.BloomMaxSeen = 0f;
            int flashFrames = 0, frames = 0; float kickMax = 0f, bloomMid = 0f;
            // the clump is a ring (its middle is empty): the aim held on its nearest dummy, as he would
            var aimD = GunDummy.All.Where(d => !d.Rusher && !d.Down && Vector3.Distance(d.Home, c1) < 3f).OrderBy(d => Vector3.Distance(d.transform.position, pl.transform.position)).First();
            yield return GateInput.LookAt(cam, aimD.Centre, 0.5f); tt = Time.time;
            GateInput.Mouse(true);
            while (Time.time - tt < 2.0f)
            {
                if (aimD.Down) aimD = GunDummy.All.Where(d => !d.Rusher && !d.Down && Vector3.Distance(d.Home, c1) < 3f).OrderBy(d => Vector3.Distance(d.transform.position, pl.transform.position)).FirstOrDefault() ?? aimD;
                AimStep(cam, aimD.Centre, 1f);
                yield return null; frames++; var fl = gun.Held.Find("muzzle/flash"); if (fl && fl.gameObject.activeInHierarchy) flashFrames++; kickMax = Mathf.Max(kickMax, gun.KickNow); if (gun.AutoOn) loopFrames++;
                if (frames == 30) { bloomMid = gun.Bloom; yield return ScreenStill("gun4/gun4_2_auto_clump", "GUN-4: holding the trigger into a clump at 10 m: the flash, tracers, hit puffs; the count bottom right"); }
            }
            GateInput.Mouse(false); float held2 = Time.time - tt; int shots = gun.RifleShots - s0;
            float bloomEnd = gun.Bloom; yield return Seconds(1.0f); float bloomRest = gun.Bloom;
            Check(shots >= 18 && shots <= 23 && gun.Pellets - p0 == shots && gun.Hits - h0 >= shots / 2 && flashFrames >= shots * 0.8f,
                $"2: held {held2:0.0} s: {shots} rounds ({shots / held2:0.0} a second), {gun.Pellets - p0} tracers, {gun.Hits - h0} hits (each a spark puff), {GunDummy.Kills - k0} dummies down; the flash up {flashFrames} of {frames} frames");
            Check(gun.BloomMaxSeen > 2f && bloomMid > 0.5f && bloomRest < 0.01f && kickMax > 0.5f,
                $"2: the spread grows while held (+{bloomMid:0.0} deg at 1 s, +{gun.BloomMaxSeen:0.0} most, +{bloomEnd:0.0} at release) and settles 1 s after ({bloomRest:0.00}); the view kick {kickMax:0.0} x {gun.rifleKickDeg:0.0} deg a round, back by itself");
            Check(gun.rifleLoopSound && LoopGun.Has("rifle_auto_loop") && LoopGun.Has("rifle_auto_tail") && gun.AutoLoops - al0 == 1 && gun.AutoTails - at0 == 1 && loopFrames >= frames - 3 && !gun.HeardStandIn.Contains("rifle_auto_tail"),
                $"2: heard the recorded burst (Sound's rifle_auto_loop_01, CC0) as one loop for the whole hold ({gun.AutoLoops - al0} start, playing {loopFrames} of {frames} frames, its rate matched to {gun.rifleRps:0}/s) and rifle_auto_tail_01 once on release ({gun.AutoTails - at0})");

            // ===== 3. the line: swept left to right =====
            yield return Seconds(4.5f); // the clump stands up again
            var line0 = GunDummy.All.Where(d => d.name.Contains("line 0")).OrderBy(d => d.Home.x).ToList();
            pl.Place(new Vector3(0f, 0f, -4f) + Vector3.up * 0.1f, 0f); yield return Seconds(1.0f);
            int lk0 = GunDummy.Kills, ls0 = gun.RifleShots, lh0 = gun.Hits; gun.GateFill();
            GateInput.Mouse(true);
            foreach (var d in line0) { float ta = Time.time; while (Time.time - ta < 0.55f) { AimStep(cam, d.Centre, 1.5f); yield return null; } if (d == line0[2]) yield return ScreenStill("gun4/gun4_3_line_sweep", "GUN-4: sweeping the moving line on the hold"); }
            GateInput.Mouse(false); yield return Frames(6);
            Check(GunDummy.Kills - lk0 >= 3, $"3: the line swept on one hold: {gun.RifleShots - ls0} rounds, {gun.Hits - lh0} hits, {GunDummy.Kills - lk0} of {line0.Count} down");

            // ===== 4. a whole magazine: the last ten, the reload =====
            yield return Seconds(4.5f);
            pl.Place(c1 - Vector3.forward * 10f + Vector3.up * 0.1f, 0f); yield return Seconds(1f);
            yield return GateInput.LookAt(cam, c1 + Vector3.up * 1.0f, 0.5f);
            gun.GateFill(); int spare0 = gun.RifleMags, lt0 = gun.LowTicks, rl0 = HeardN(gun, "rifle_reload"), rs0 = gun.Reloads; bool lowStill = false;
            GateInput.Mouse(true); tt = Time.time;
            while (!gun.Reloading && Time.time - tt < 8f) { yield return null; if (!lowStill && gun.InMag > 0 && gun.InMag <= 6) { lowStill = true; yield return ScreenStill("gun4/gun4_4_last_rounds", "GUN-4: the last rounds: the count turns orange, a dry tick under each shot"); } }
            float emptyAt = Time.time - tt; float r0t = Time.time; int lowTicks = gun.LowTicks - lt0;
            yield return Frames(10); yield return ScreenStill("gun4/gun4_4_reloading", "GUN-4: the magazine ran out: the reload starts by itself; RELOADING and its bar, the magazine out of the gun");
            while (gun.Reloading && Time.time - r0t < 5f) yield return null;
            float reloadTook = Time.time - r0t; int afterMag = gun.InMag;
            yield return Seconds(0.3f); GateInput.Mouse(false);
            Check(emptyAt > 4.0f && emptyAt < 5.2f && lowTicks == 10 && reloadTook > 1.85f && reloadTook < 2.2f && afterMag >= 44 /* held through: the next round goes the frame the reload ends */ && gun.RifleMags == spare0 - 1 && HeardN(gun, "rifle_reload") > rl0 && gun.Reloads == rs0 + 1,
                $"4: 45 rounds in {emptyAt:0.0} s; the last {lowTicks} with the dry tick; the reload by itself, {reloadTook:0.00} s (heard rifle_reload), {afterMag} in (still held: firing again at once), spare {spare0} -> {gun.RifleMags}");

            // ===== 5. dry: a click and the line per press; the pile tops it up =====
            yield return Seconds(4.5f);
            int handed = gun.HandOverRifle(); gun.GateEmpty(); int dc0 = gun.DryClicks, em0 = HeardN(gun, "rifle_empty");
            GateInput.Mouse(true); yield return Seconds(1.0f); int oneHold = gun.DryClicks - dc0; string dryLine = gun.LastLine;
            yield return ScreenStill("gun4/gun4_5_empty", "GUN-4: dry and nothing to load: EMPTY in red, one click, the line");
            GateInput.Mouse(false); yield return Frames(4); yield return GateInput.Click(); yield return Frames(4);
            Check(oneHold == 1 && gun.DryClicks - dc0 == 2 && HeardN(gun, "rifle_empty") - em0 >= 2 && dryLine.Contains("empty"),
                $"5: dry ({handed} spare taken off him): a 1 s hold = {oneHold} click, a second press = 1 more; heard rifle_empty; '{dryLine}'");
            int pt0 = gun.PileTakes; pl.Place(gun.PilePos + Vector3.up * 0.2f, 0f); yield return Seconds(1.2f);
            Check(gun.PileTakes > pt0 && gun.RifleMags > 0 && (gun.Reloading || gun.InMag > 0), $"5: over the pile: '{gun.LastLine}'; {gun.RifleMags} rifle magazines, the reload started by itself ({gun.Reloading})");
            yield return Seconds(2.5f);
            gun.TopUpRifle(99);

            // ===== 5b. MOVE-1: no firing or swinging while MoveAct.Busy (a real dive, then a knock-down); a press = "no" =====
            {
                var act = pl.GetComponent<GE.Survival.Move.MoveAct>(); var dig = Object.FindAnyObjectByType<GE.Survival.Dig2.Dig2Rig>();
                Check(act != null, "5b: the player has MoveAct (MOVE-1)");
                gun.SetFrame(GunFrame.Rifle); gun.GateFill(); yield return Seconds(0.5f);
                int bn0 = gun.BusyNos, rs0b = gun.RifleShots, th0 = HeardN(gun, "cant_thud"); bool busySeen = false; string diveLine = "";
                GateInput.Hold(Key.W, true); yield return Frames(4); yield return GateInput.Tap(Key.LeftCtrl);
                float tb = Time.time; while (Time.time - tb < 0.3f && !GE.Survival.Move.MoveAct.Busy) yield return null;
                busySeen = GE.Survival.Move.MoveAct.Busy; GateInput.Hold(Key.W, false);
                if (busySeen) { yield return GateInput.Click(); diveLine = gun.LastLine; GateInput.Mouse(true); }
                int whileBusy = gun.RifleShots - rs0b; // read each frame he is still busy (the frame he gets up the held trigger fires at once, as it should)
                while (GE.Survival.Move.MoveAct.Busy && Time.time - tb < 4f) { whileBusy = gun.RifleShots - rs0b; yield return null; } // still held as he gets up: the rifle goes again at once (as it should)
                GateInput.Mouse(false); yield return Frames(4);
                Check(busySeen && whileBusy == 0 && gun.BusyNos - bn0 >= 1 && diveLine.StartsWith("no:") && HeardN(gun, "cant_thud") > th0,
                    $"5b: the dive (Left Ctrl + W; busy {busySeen}, now {act?.Now}): click + hold through it fired {whileBusy} rounds while down ({gun.RifleShots - rs0b - whileBusy} once up, still held); {gun.BusyNos - bn0} 'no' ('{diveLine}', heard cant_thud)");
                // up again: the rifle fires
                int rs1 = gun.RifleShots; yield return GateInput.Click(); yield return Frames(3);
                Check(gun.RifleShots > rs1, $"5b: up again: a click fires ({gun.RifleShots - rs1})");
                // knocked down (a breaker's hit sets MoveAct.KnockedUntil): the pistol and the axe both say no
                gun.SetFrame(GunFrame.Pistol); gun.GateFill(); yield return Frames(4);
                GE.Survival.Move.MoveAct.KnockedUntil = Time.time + 2.0f; int ps0 = gun.Shots, bn1 = gun.BusyNos;
                yield return GateInput.Click(); string kLine = gun.LastLine;
                yield return GateInput.Tap(Key.Digit3); yield return Frames(6);
                int busySwings = 0; int sw0 = dig ? dig.Swings : 0, es0 = gun.EnemySwings + gun.Misses + gun.WoodChops;
                GateInput.Mouse(true); { int lastSw = dig ? dig.Swings : 0; float tw = Time.time; int fr = 0; while (Time.time - tw < 1.2f) { yield return null; fr++; if (dig && dig.Swings != lastSw) { lastSw = dig.Swings; if (GE.Survival.Move.MoveAct.Busy) busySwings++; Debug.Log($"LOOPC GUN4 swing started frame {fr}: busy {GE.Survival.Move.MoveAct.Busy} t {Time.time:0.000} knocked till {GE.Survival.Move.MoveAct.KnockedUntil:0.000}"); } } } GateInput.Mouse(false);
                int axeSw = busySwings; // swings started while he was down (the button held past the get-up swings at once, as it should) yield return ScreenStill("gun4/gun4_5b_busy_no", "MOVE-1 + GUN-4: knocked down: the press is a 'no' (the line), no shot, no swing");
                while (Time.time < GE.Survival.Move.MoveAct.KnockedUntil) yield return null; yield return Frames(4);
                Check(gun.Shots == ps0 && axeSw == 0 && gun.BusyNos - bn1 >= 2 && kLine == "no: knocked down",
                    $"5b: knocked down: the pistol fired {gun.Shots - ps0}, the axe swung {axeSw} times while down (button held 1.2 s, through the get-up); {gun.BusyNos - bn1} 'no' ('{kLine}')");
                yield return GateInput.Click(); yield return Seconds(1.6f);
                Check(dig == null || dig.Swings > sw0, $"5b: up again: the axe swings ({(dig ? dig.Swings - sw0 : -1)})");
                yield return GateInput.Tap(Key.Digit4); yield return Frames(4);
            }

            // ===== 6. rule 2 per round: spread + burst into a still, tight clump =====
            gun.ClearMods(); gun.SlotMod(GunMod.Spread); gun.SlotMod(GunMod.Burst);
            var tight = GunDummy.All.Where(d => !d.Rusher && Vector3.Distance(d.Home, c1) < 3f).Take(7).ToArray();
            for (int i = 0; i < tight.Length; i++) { var q = i == 0 ? c1 : c1 + Quaternion.Euler(0f, i * 60f, 0f) * Vector3.forward * 0.75f; q.y = o.Valley.Ground.SurfaceHeight(q.x, q.z); tight[i].PathM = 0f; tight[i].maxHp = 500f; tight[i].Rush(q); }
            pl.Place(c1 - Vector3.forward * 9f + Vector3.up * 0.1f, 0f); yield return Seconds(1.5f);
            yield return GateInput.LookAt(cam, c1 + Vector3.up * 1.0f, 0.5f); gun.GateFill();
            int pu0 = gun.PullNo, rs6 = gun.RifleShots, sp6 = gun.BurstSpared; int worst = 0;
            GateInput.Mouse(true); tt = Time.time;
            while (Time.time - tt < 1.0f) { yield return null; if (gun.BurstOnBody.Count > 0) worst = Mathf.Max(worst, gun.BurstOnBody.Values.Max()); }
            GateInput.Mouse(false); yield return Frames(4);
            foreach (var d in tight) d.maxHp = 20f;
            Check(gun.PullNo - pu0 == gun.RifleShots - rs6 && worst == 1 && gun.BurstSpared > sp6,
                $"6: rule 2 on the rifle: {gun.RifleShots - rs6} rounds = {gun.PullNo - pu0} pulls; at most {worst} burst blast on one body per round ({gun.BurstSpared - sp6} passed over); line '{gun.EffectLine()}'");
            gun.ClearMods();

            // ===== 7. the bench in the 30 =====
            yield return Gun4Bench(gun, pl, cam);
            Debug.Log($"LOOPC GUN heard stand-ins: {(gun.HeardStandIn.Count == 0 ? "none" : string.Join(", ", gun.HeardStandIn))}");
            Done();
        }

        static IEnumerator Gun4Bench(LoopGun gun, Walker pl, FollowCamera cam)
        {
            var c = gun.ClumpAt[1]; int i = 0;
            foreach (var d in GunDummy.All)
            {
                if (d.Rusher) continue;
                float a = i * 2.39996f, r = 0.75f * Mathf.Sqrt(i + 0.5f); i++;
                d.Home = c + new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r); d.PathKind = 0; d.PathM = 0.4f; d.SpeedMs = 0.4f; d.respawnS = 2f;
            }
            gun.SetAmmo(false);
            var loads = new[] { new GunMod[0], new[] { GunMod.Spread, GunMod.Spread, GunMod.Bounce, GunMod.Bounce, GunMod.Burst, GunMod.Burst } };
            foreach (var mods in loads)
            {
                gun.ClearMods(); foreach (var m in mods) gun.SlotMod(m);
                pl.Place(c - Vector3.forward * 10f + Vector3.up * 0.1f, 0f); yield return Frames(6);
                yield return Seconds(2.5f);
                yield return GateInput.LookAt(cam, c + Vector3.up * 1.0f, 2f);
                Time.captureFramerate = 0;
                var calm = new List<float>(); for (int k = 0; k < 60; k++) { yield return null; calm.Add(Time.unscaledDeltaTime * 1000f); }
                var fire = new List<float>(); int h0 = gun.Hits, b0 = gun.Bounces, bl0 = gun.Blasts, s0 = gun.RifleShots, k0 = GunDummy.Kills;
                GateInput.Mouse(true); float t0b = Time.realtimeSinceStartup;
                while (Time.realtimeSinceStartup - t0b < 6f) { yield return null; fire.Add(Time.unscaledDeltaTime * 1000f); if (gun.InMag < 5) gun.GateFill(); }
                GateInput.Mouse(false);
                Time.captureFramerate = 30; gun.GateHeal();
                string name = mods.Length == 0 ? "plain" : string.Join("+", mods.Select(m => m.ToString().ToLowerInvariant()));
                Debug.Log($"LOOPC GUN4 BENCH rifle {name} in the 30: calm {calm.Average():0.0} ms mean; firing 6 s ({gun.RifleShots - s0} rounds) {fire.Average():0.0} ms mean, {Pq(fire, 0.95f):0.0} p95, {fire.Max():0.0} max; {gun.Hits - h0} hits, {gun.Bounces - b0} bounces, {gun.Blasts - bl0} blasts, {GunDummy.Kills - k0} dummies down");
                if (mods.Length > 0) Shot("gun4/gun4_7_bench_heavy", pl.transform.position + Vector3.up * 4f + pl.transform.right * 5f, c + Vector3.up * 0.8f, "GUN-4: the bench: the rifle's heaviest bullet load in the clump of 30");
                Check(Pq(fire, 0.95f) < 33.4f, $"7: rifle {name}: p95 {Pq(fire, 0.95f):0.0} ms while firing in the 30 (under 33 ms = 30 fps)");
            }
            gun.SetAmmo(true);
        }

        static IEnumerator Gun4SiegeRun()
        {
            float t = Time.time; LoopGun gun = null; GridBuild g = null; SiegeRules rules = null; SwarmRig rig = null;
            while ((W == null || !W.Ready || I == null || I.Inv == null || (gun = Object.FindAnyObjectByType<LoopGun>()) == null || !gun.Ready || (g = Object.FindAnyObjectByType<GridBuild>()) == null || (rules = Object.FindAnyObjectByType<SiegeRules>()) == null || rules.StartAt == Vector3.zero || (rig = Object.FindAnyObjectByType<SwarmRig>()) == null) && Time.time - t < 180f) yield return null;
            if (rules == null || g == null || rig == null || gun == null) { Check(false, "the siege scene did not come up"); Done(); yield break; }
            var o = O; var cam = o.Valley.Camera; var pl = o.Valley.Player; var cb = Object.FindAnyObjectByType<ColdBody>();
            Directory.CreateDirectory(Out + "gun4");
            Time.captureFramerate = 30;
            GateInput.Begin(); yield return null; yield return null; yield return GateInput.Click(); yield return null;
            /* ONE-1: the first-raid preset (on by default) starts him with 12 spare magazines, the full setup with 6; the click that locks the mouse may fire a round or two of the first */ Check(LoopGun.RifleOnly ? gun.RifleMags == 12 && gun.RifleRounds > 12 * 45 : gun.RifleRounds == 315, $"0: the siege start pack: the rifle {gun.Frames[3].Mag} + {gun.RifleMags} magazines = {gun.RifleRounds} rounds ({gun.Mags} pistol magazines, {gun.Shells} shells)");

            // ===== 1. the box: a slab, the box on it, his rifle magazines in and back out =====
            var me = pl.transform.position; var fwd = Vector3.ProjectOnPlane(cam.transform.forward, Vector3.up).normalized;
            // a flat spot round him (the slab refuses a slope): 3 m out, every 30 deg, then 5 m out
            var slabAt = me; g.Hold(GridBuild.Piece.Slab);
            for (int tr = 0; tr < 24 && g.Slabs.Count == 0; tr++)
            {
                var dir0 = Quaternion.Euler(0f, tr * 30f, 0f) * fwd; slabAt = me + dir0 * (tr < 12 ? 3f : 5f); slabAt.y = o.Valley.Ground.SurfaceHeight(slabAt.x, slabAt.z);
                yield return GateInput.LookAt(cam, slabAt, 1.5f); yield return Frames(4); GridBuild.GateLeft = true; yield return Frames(4);
                if (g.Slabs.Count == 0) Debug.Log($"LOOPC GUN4 slab try {tr}: '{g.LastLine}'"); else fwd = dir0;
            }
            var slab = g.Slabs.FirstOrDefault();
            Debug.Log($"LOOPC GUN4 slabs {g.Slabs.Count}; '{g.LastLine}'");
            // the box on a flat cell of the slab, nearest him; he stands 2 m off it
            var boxAt = slabAt;
            if (slab != null)
            {
                var cells = slab.Cells.Where(kv => kv.Value.Valid).Select(kv => g.CellWorld(slab, new Vector2(kv.Key.x, kv.Key.y))).OrderBy(c => FlatD(c, me)).ToList();
                if (cells.Count > 0) boxAt = cells[0];
                var from = boxAt + (FlatD(me, boxAt) > 0.5f ? Vector3.ProjectOnPlane(me - boxAt, Vector3.up).normalized : -fwd) * 2f; from.y = o.Valley.Ground.SurfaceHeight(from.x, from.z);
                pl.Place(from + Vector3.up * 0.2f, 0f); yield return Frames(6); fwd = Vector3.ProjectOnPlane(boxAt - from, Vector3.up).normalized;
            }
            g.Hold(GridBuild.Piece.Box); boxAt.y = o.Valley.Ground.SurfaceHeight(boxAt.x, boxAt.z) + 0.05f;
            yield return GateInput.LookAt(cam, boxAt, 1f); yield return Frames(3); GridBuild.GateLeft = true; yield return Frames(4);
            var box = g.Boxes.FirstOrDefault(); int carried = gun.RifleMags, box0 = box != null ? box.Rifle : 0; /* the first-raid box comes with magazines in it */
            if (box != null) { yield return GateInput.LookAt(cam, box.Root.position + Vector3.up * 0.25f, 1f); yield return Frames(3); GridBuild.GateLeft = true; yield return Frames(4); }
            g.Hold(GridBuild.Piece.None); yield return Frames(3);
            Check(slab != null && box != null && box.Rifle == box0 + carried && gun.RifleMags == 0, $"1: the box set and filled: it holds {box?.Mags} magazines, {box?.Shells} shells, {box?.Rifle} rifle magazines (it came with {box0}, he carried {carried}); '{g.LastLine}'");
            if (box != null)
            {
                yield return GateInput.Tap(Key.Digit4); yield return Frames(4);
                var off = box.Root.position + fwd * 4f; off.y = o.Valley.Ground.SurfaceHeight(off.x, off.z); pl.Place(off + Vector3.up * 0.2f, 0f); yield return Frames(10);
                gun.GateEmpty(); int bt0 = g.BoxTakes;
                yield return GateInput.WalkTo(cam, pl.transform, box.Root.position, 0.7f, 6f); yield return Frames(6);
                Check(g.BoxTakes > bt0 && gun.RifleMags > 0 && (gun.Reloading || gun.InMag > 0), $"1: dry, he walks up to it: '{g.LastLine}'; {gun.RifleMags} rifle magazines, reloading {gun.Reloading}; the box keeps {box.Rifle}");
                yield return ScreenStill("gun4/gun4_s1_box_topup", "GUN-4: at the ammo box, dry: it tops the rifle up (the line says rifle magazines)");
                gun.TopUpRifle(99, -1);
            }

            // ===== 2. the bench at the swarm's own most-alive (SWARM-5: 80, bigger, harder): kept topped up round him; the rifle held on the nearest =====
            yield return GateInput.Tap(Key.Digit4); gun.SetAmmo(false);
            { int bm0 = box != null ? box.Mags : -1; yield return GateInput.Tap(Key.K); yield return Frames(4); yield return ScreenStill("gun4/gun4_s1_k_box_sliders", "SWARM-5: K with the rifle: the ammo box rows (pistol, rifle magazines, shells, live) and the start magazines"); yield return GateInput.Tap(Key.K); yield return Frames(3); yield return GateInput.Click(); Debug.Log($"LOOPC GUN4 K box rows: the box {(box != null ? $"{box.Mags}/{box.Rifle}/{box.Shells}" : "none")} (before {bm0})"); }
            var stand = pl.transform.position; int want = 80; foreach (var sl in Object.FindObjectsByType<SwarmSleeper>(FindObjectsSortMode.None)) want = sl.settings.maxAlive; var realMs = new List<float>(); var at200 = new List<float>();
            float lastReal = Time.realtimeSinceStartup, tb = Time.time; int kills0 = rig.Kills, shots0 = gun.RifleShots, hits0 = gun.Hits, most = 0; bool still = false, eye = false; float drift = 0f; // SWARM-5: the bigger bodies must not shove him (he never walks in this step)
            while (Time.time - tb < 60f)
            {
                if (cb) { cb.Hold = true; cb.Health = 100f; cb.Warmth = 100f; } gun.GateHeal(); // gate-only: he stays up, the bench is about the frame time
                if (rig.Alive < want)
                {
                    // a group of 20 from a random side, 26-34 m out
                    var dir = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f) * Vector3.forward; var at = stand + dir * Random.Range(26f, 34f);
                    rig.SpawnGroup(at, stand - at, Mathf.Min(20, want - rig.Alive), Random.value < 0.5f ? SwarmRig.Shape.Clump : SwarmRig.Shape.Line);
                }
                most = Mathf.Max(most, rig.Alive); drift = Mathf.Max(drift, FlatD(pl.transform.position, stand));
                float now = Time.realtimeSinceStartup; float ms = (now - lastReal) * 1000f; lastReal = now;
                if (Time.time - tb > 3f) { realMs.Add(ms); if (rig.Alive >= want - 5) at200.Add(ms); }
                int best = -1; float bd = 40f; var p = pl.transform.position;
                for (int k = 0; k < rig.Count; k++) { if (!rig.IsAlive(k)) continue; float dk = FlatD(rig.Pos[k], p); if (dk < bd) { bd = dk; best = k; } }
                if (best >= 0) { AimStep(cam, rig.Pos[best] + Vector3.up * (rig.BellyM + rig.BodyM.z * 0.5f), 4f); GateInput.Mouse(true); } else GateInput.Mouse(false); // held on while one is in range: the steady load
                if (!eye && rig.Alive >= want - 5 && Time.time - tb > 20f) { eye = true; yield return ScreenStill("gun4/gun4_s2_eye_ring", $"GUN-4 + SWARM-5: his own view, the rifle on the nearest, {rig.Alive} alive round him"); var back = -Vector3.ProjectOnPlane(cam.transform.forward, Vector3.up).normalized; Shot("gun4/gun4_s2_eye_ring_behind", p + Vector3.up * 1.6f + back * 0.3f, p + Vector3.up * 1.2f + back * 8f, $"GUN-4 + SWARM-5: at his eye height, looking behind him: the ring ({rig.Alive} alive)"); var side = Vector3.Cross(Vector3.up, back); Shot("gun4/gun4_s2_eye_ring_side", p + side * 9f + Vector3.up * 1.6f, p + Vector3.up * 1.0f, $"GUN-4 + SWARM-5: at eye height 9 m to his side: the ring round him ({rig.Alive} alive)"); }
                if (!still && rig.Alive >= want - 5 && Time.time - tb > 12f) { still = true; Shot("gun4/gun4_s2_siege_200", p + Vector3.up * 9f - Vector3.ProjectOnPlane(cam.transform.forward, Vector3.up).normalized * 10f, p, $"GUN-4: the rifle held into the swarm, {rig.Alive} alive round him"); }
                yield return null;
            }
            GateInput.Mouse(false);
            float Mean(List<float> l) => l.Count == 0 ? 0f : l.Average();
            Debug.Log($"LOOPC GUN4 SIEGE BENCH (real frame time, windowed, 30 fps capture): 60 s, most alive {most}; all {Mean(realMs):0.0} ms mean, {Pq(realMs, 0.95f):0.0} p95, {(realMs.Count > 0 ? realMs.Max() : 0f):0.0} max over {realMs.Count} frames; with {want - 5}+ alive {Mean(at200):0.0} ms mean, {Pq(at200, 0.95f):0.0} p95 over {at200.Count} frames; kills a minute {(rig.Kills - kills0) * 60f / Mathf.Max(1f, Time.time - tb):0}; rounds {gun.RifleShots - shots0}, hits {gun.Hits - hits0}, killed {rig.Kills - kills0}");
            Check(most >= want - 3 && at200.Count > 300 && Pq(at200, 0.95f) < 40f, $"2: the rifle held in the siege at {most} alive (the cap {want}): p95 {Pq(at200, 0.95f):0.0} ms over {at200.Count} frames at {want - 5}+ (rounds {gun.RifleShots - shots0}, killed {rig.Kills - kills0})");
            Check(drift < 1.5f, $"2: not shoved: he stood 60 s with {most} bigger bodies (x{rig.SizeK:0.00}) on him and moved {drift:0.00} m at most");

            // ===== 3. SWARM-5 roles: a fence up on the slab; the ones without a hunt ticket gnaw it (Coder 4's scene has no walls) =====
            var life = Object.FindAnyObjectByType<SwarmLife>(); var fence = new List<GridWall>();
            if (slab != null && life != null)
            {
                foreach (var kv in slab.Cells.Where(kv => kv.Value.Valid).OrderBy(kv => FlatD(g.CellWorld(slab, new Vector2(kv.Key.x, kv.Key.y)), boxAt)).Skip(1).Take(8))
                    if (g.PieceAt(slab, kv.Key, 0) == null) { var w = g.SetWall(slab, kv.Key, 0); if (w) fence.Add(w); }
                var fenceMid = fence.Count > 0 ? fence.Aggregate(Vector3.zero, (a, w) => a + w.Mid) / fence.Count : boxAt;
                bool eye20 = false; int gn0 = life.Gnaws, rolesWallMost = 0, atWallMost = 0, atAnyMost = 0; float hp0 = fence.Sum(w => w.Hp), t3 = Time.time; bool st3 = false;
                while (Time.time - t3 < 45f)
                {
                    if (cb) { cb.Hold = true; cb.Health = 100f; cb.Warmth = 100f; } gun.GateHeal(); GateInput.Mouse(false);
                    if (rig.Alive < want) { var dir = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f) * Vector3.forward; var at = stand + dir * Random.Range(26f, 34f); rig.SpawnGroup(at, stand - at, Mathf.Min(10, want - rig.Alive), SwarmRig.Shape.Clump); }
                    rolesWallMost = Mathf.Max(rolesWallMost, life.RoleCount[1]); drift = Mathf.Max(drift, FlatD(pl.transform.position, stand));
                    int atW = 0, atAny = 0; for (int k = 0; k < rig.Count; k++) { if (!rig.IsAlive(k) || life.HuntOf(k) >= 0) continue; bool on = false; foreach (var w in fence) if (w && w.Blocking && FlatD(w.Bounds.ClosestPoint(rig.Pos[k] + Vector3.up * 0.5f), rig.Pos[k]) < 1.6f * rig.SizeK + 0.4f) { on = true; break; } if (on) { atAny++; if (life.RoleOf(k) == 1) atW++; } }
                    atWallMost = Mathf.Max(atWallMost, atW); atAnyMost = Mathf.Max(atAnyMost, atAny);
                    if (!eye20 && life.Hunters >= 18 && Time.time - t3 > 8f)
                    {   // Lead: stills from HIS camera at eye level with 20 hunters on him (front, left, behind)
                        eye20 = true; var pp = pl.transform.position; var f0 = Vector3.ProjectOnPlane(cam.transform.forward, Vector3.up).normalized; int hunters = life.Hunters;
                        string[] nm = { "front", "left", "behind" }; float[] yawD = { 0f, -90f, 180f };
                        for (int v = 0; v < 3; v++) { var dv = Quaternion.Euler(0f, yawD[v], 0f) * f0; yield return GateInput.LookAt(cam, pp + Vector3.up * 1.55f + dv * 10f, 1.5f); yield return Frames(3); yield return ScreenStill($"gun4/gun4_s3_his_eye_{nm[v]}", $"SWARM-5 fix: his own camera, level, {nm[v]}: {life.Hunters} hunters on him ({life.Biting} biting), keep-out {life.settings.keepOutM:0.0} m"); }
                        Debug.Log($"LOOPC GUN4 EYE: his camera, level, front/left/behind with {hunters} hunters on him ({life.Biting} biting)");
                    }
                    if (!st3 && atW >= 2) { st3 = true; var side = Vector3.Cross(Vector3.up, Vector3.ProjectOnPlane(fenceMid - pl.transform.position, Vector3.up).normalized); Shot("gun4/gun4_s3_fence_gnawed", fenceMid + side * 7f + Vector3.up * 1.6f, fenceMid + Vector3.up * 0.6f, $"SWARM-5 roles: the gnawers at the fence ({atW} on it, {life.RoleCount[1]} with the wall role), at eye height 7 m off"); }
                    yield return null;
                }
                { int n = 0; float dW = 0f, dT = 0f; int[] modes = new int[8]; for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k) && life.HuntOf(k) < 0 && life.RoleOf(k) == 1 && rig.HasRunTo[k] != 0) { n++; dW += FlatD(rig.Pos[k], rig.RunTo[k]); dT += FlatD(rig.Pos[k], rig.Target); modes[Mathf.Clamp((int)rig.Doing[k], 0, 7)]++; }
                  Debug.Log($"LOOPC GUN4 FENCE why: {n} wall-role bodies with a wall to go to: {(n > 0 ? dW / n : 0f):0.0} m from their wall on average, {(n > 0 ? dT / n : 0f):0.0} m from the swarm's target; modes {string.Join(",", modes)}; the fence {FlatD(fenceMid, rig.Target):0.0} m from the target"); }
                float hpLost = hp0 - fence.Where(w => w).Sum(w => w.Hp); int broken = fence.Count(w => !w || !w.Blocking);
                Debug.Log($"LOOPC GUN4 FENCE: {fence.Count} wall pieces up 0-{fence.Max(w => FlatD(w.Mid, rig.Target)):0} m from the swarm's target; 45 s at {want} alive: wall role most {life.RoleCount[1]} now / {rolesWallMost} most (roles fire {life.RoleCount[0]}, guard {life.RoleCount[2]}), at the fence at once most {atWallMost} with the wall role ({atAnyMost} not hunting in all), gnaws {life.Gnaws - gn0} ticks, hp lost {hpLost:0} of {hp0:0}, {broken} broken; he moved {drift:0.00} m");
                Check(fence.Count >= 4 && atWallMost > 0 && broken >= 1 && FlatD(fenceMid, rig.Target) >= 25f, $"3: the fence {FlatD(fenceMid, rig.Target):0} m from the fire: {fence.Count} pieces; wall role {rolesWallMost} most, {atWallMost} wall-role bodies at it at once, hp lost {hpLost:0} of {hp0:0}, {broken} broken in 45 s");
                Check(drift < 1.5f, $"3: still not shoved by the fence step: {drift:0.00} m");
            }
            else Check(false, $"3: the fence step could not run (slab {slab != null}, SwarmLife {life != null})");
            gun.SetAmmo(true);
            Done();
        }
    }
}
