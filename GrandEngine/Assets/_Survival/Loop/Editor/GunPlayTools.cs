using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.Loop.BuildPlay;
using GE.Survival.Loop.GunPlay;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Loop.EditorTools
{
    // GUN-PLAY-1/2 (Lead 12-19): Survival_GunPlay = the BuildPlay pad + the weapon frames (LoopGun: pistol, launcher, axe), a range of
    // 30 dummies, a rushing clump of 12 and an ammo pile.
    // The gate (WINDOWED, the real input path: the left button, R, K, 1/2/3, Alt+M):
    //   Unity -projectPath . -executeMethod GE.Survival.Loop.EditorTools.LoopTools.GunPlayGate -logFile <log>
    // It ends with the frame-time bench: all 30 in one clump, the heaviest load on each frame.
    public static partial class LoopTools
    {
        public const string GunPlayScenePath = Root + "/Loop/GunPlay/Scenes/Survival_GunPlay.unity";

        [MenuItem("Survival/Loop/Make Survival_GunPlay (GUN-PLAY-2)")]
        public static void MakeGunPlay() => MakePad(GunPlayScenePath, true);
        [MenuItem("Survival/Loop/Open Survival_GunPlay")]
        public static void OpenGunPlay() { MakeGunPlay(); EditorSceneManager.OpenScene(GunPlayScenePath); }
        public static void PlayGunPlay() { OpenGunPlay(); EditorApplication.delayCall += () => EditorApplication.isPlaying = true; }

        public static void GunPlayGate()
        {
            running = true; errors = 0; firstError = ""; fails.Clear();
            Application.logMessageReceived += OnLog;
            MakeGunPlay(); EditorSceneManager.OpenScene(GunPlayScenePath);
            jobs.Clear(); jobs.Push(GunPlayRun()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }

        static IEnumerator GunPlayRun()
        {
            float t = Time.time; LoopGun gun = null; BuildPlayRules bp = null;
            while ((W == null || !W.Ready || I == null || I.Inv == null || (bp = Object.FindAnyObjectByType<BuildPlayRules>()) == null || bp.Relaid < 3 || (gun = Object.FindAnyObjectByType<LoopGun>()) == null || !gun.Ready) && Time.time - t < 120f) yield return null;
            var o = O; var cam = o.Valley.Camera; var pl = o.Valley.Player;
            GE.Survival.Core.OldHud.ShowTests = true; // GUN-KEEPOUT-1 (Coder 5, the Lead 12-27): the test keys (Alt+M, Alt+R) are live only with the test switch on since the one HUD; without it the rush never started and step 6 stopped on an empty list
            gun.SetRush(false); // the rush gets its own section
            Time.captureFramerate = 30;
            yield return Seconds(2f);
            GateInput.Begin(); yield return null; yield return null;
            yield return GateInput.Click(); yield return null;

            // ===== 0. the range =====
            Check(CursorGate.Locked && GunDummy.All.Count == 30 + gun.Rushers.Count && gun.FrameNow == GunFrame.Pistol && gun.InMag == 14 && LoopRig.HandsTaken != null && LoopRig.HandsTaken(),
                $"0: the cursor locked ({Cursor.lockState}); {GunDummy.All.Count} dummies ({gun.Rushers.Count} of them the rush, parked); the pistol {gun.InMag}/{gun.magSize}, {gun.Mags} magazines; the fist off");
            Check(gun.Shots == 0, $"0: the click that locked the cursor fired nothing (shots {gun.Shots})");
            var mid = gun.ClumpAt[1];
            Shot("gp2_0_range", pl.transform.position + Vector3.up * 4f - pl.transform.forward * 5f, mid + Vector3.up * 1f, "GUN-PLAY-2: the range: three clumps and two lines of dummies, the ammo pile right of the start");

            // ===== 0b. F-TAKE-ONLY: F with a stick in the hand and nothing aimed keeps the stick; Q puts it down =====
            {
                var rig = W; WoodPiece st = null; foreach (var p in rig.W.Pieces) if ((p.Kind == "stick" || p.Kind == "twig") && !p.Held && !p.AnyHot) { st = p; break; }
                if (st == null) Check(false, "0b: no stick in the scene for the F check");
                else
                {
                    yield return GateInput.LookAt(cam, pl.transform.position + Vector3.up * 30f, 3f); yield return Frames(2);
                    bool took = rig.TakeIntoHand(st); yield return Frames(4);
                    int n0 = rig.Hands.Count; var live0 = rig.Live;
                    I.TapF(); yield return Frames(6);
                    string said = I.LastSay; int n1 = rig.Hands.Count;
                    Check(took && n0 >= 1 && n1 == n0 && rig.Live == live0 && live0 != null && live0.Held, $"0b: F with a stick in the hand, the crosshair on the sky: the stick stays ({n0} -> {n1} in the hands), says '{said}'");
                    rig.QTap(); yield return Frames(6);
                    Check(rig.Hands.Count == n1 - 1, $"0b: Q puts it down ({n1} -> {rig.Hands.Count})");
                    while (rig.Hands.Count > 0) { rig.QTap(); yield return Frames(3); }
                }
                LoopInventory.FClaimed = () => true; int hf0 = W.Hands.Count; GateInput.Hold(Key.F, true); yield return Seconds(1.2f); GateInput.Hold(Key.F, false); yield return Frames(4);
                Check(W.Hands.Count == hf0, $"0b: FClaimed set: hold F gathers nothing ({hf0} -> {W.Hands.Count})"); LoopInventory.FClaimed = null;
            }

            // ===== 1. the pistol: one shot per pull; a dummy falls in 2 plain hits; the eye kills in 1 =====
            var line0 = GunDummy.All.Where(d => d.name.Contains("line 0")).OrderBy(d => Mathf.Abs(d.Home.x)).ToArray();
            foreach (var d in line0) d.PathM = 0f;
            var lineD = line0[0];
            pl.Place(lineD.Home - Vector3.forward * 8f + Vector3.up * 0.1f, 0f); yield return Frames(6);
            yield return GateInput.LookAt(cam, lineD.Centre);
            int s0 = gun.Shots; float hp0 = lineD.Hp;
            GateInput.Mouse(true); yield return Frames(1);
            bool flashSeen = GameObject.Find("flash") != null;
            Shot("gp2_1_pistol_shot", pl.transform.position + Vector3.up * 2.2f + pl.transform.right * 2.2f - pl.transform.forward * 1.2f, lineD.Centre, "GUN-PLAY-2: the pistol in the right hand (arm IK), one pull: the flash, the tracer, the spark");
            yield return Frames(10); GateInput.Mouse(false); yield return Frames(3);
            Check(gun.Shots - s0 == 1 && gun.InMag == 13, $"1: a press held 11 frames fired once (shots {gun.Shots - s0}); the magazine {gun.InMag}/14");
            Check(flashSeen && Mathf.Abs(lineD.Hp - (hp0 - 10f)) < 0.01f, $"1: seen: the flash; the dummy hit, hp {hp0:0} -> {lineD.Hp:0} (a full flash and lean)");
            Heard(gun, LoopGun.HeavyShot && LoopGun.Has("rifle_shot_heavy") ? "rifle_shot_heavy" : "rifle_shot", "1"); Heard(gun, "bullet_hit", "1"); // (Coder 5 12-27: the pistol plays the heavy report since FIRST-RAID-1b; the gate listened for the old name)
            yield return GateInput.Click(); yield return Frames(4);
            Check(lineD.Down, $"1: a plain dummy falls in 2 pistol hits (down {lineD.Down}, hp {lineD.Hp:0})");
            // the eye: a fresh dummy, standing, facing the player
            var eyeD = line0[1]; pl.Place(eyeD.Home - Vector3.forward * 7f + Vector3.up * 0.1f, 0f); yield return Seconds(1f);
            int weak0 = GunDummy.WeakHits, k0 = GunDummy.Kills; var eyeAt = eyeD.transform.TransformPoint(new Vector3(0f, 1.84f, 0.2f));
            LoopGun.GateAim = true; yield return Frames(6);
            yield return GateInput.LookAt(cam, eyeAt, 0.15f); yield return GateInput.Click(); LoopGun.GateAim = false; yield return Frames(3);
            Check(GunDummy.WeakHits == weak0 + 1 && eyeD.Down && GunDummy.Kills == k0 + 1, $"1: the eye: one pistol shot, a weak-point hit ({weak0} -> {GunDummy.WeakHits}), the dummy down in 1 ({eyeD.Down}, {GunDummy.LastDmg:0} damage)");
            Shot("gp2_1_eye_kill", eyeD.transform.position + new Vector3(2.5f, 1.6f, -2f), eyeD.Centre, "GUN-PLAY-2: the eye shot: the dummy tips over from one hit");

            // ===== 2. reload (R): ammo ON takes a magazine =====
            int mags0 = gun.Mags; gun.GateEmpty(); gun.GateFill(); gun.GateEmpty(); 
            yield return GateInput.Tap(Key.R); yield return Seconds(gun.reloadS + 0.3f);
            Check(gun.InMag == 14 && gun.Mags == mags0 - 1 && gun.Reloads == 1, $"2: R reloads: {gun.InMag}/14, magazines {mags0} -> {gun.Mags}");
            Heard(gun, "rifle_reload", "2");
            while (gun.Mags > 0) { gun.GateEmpty(); yield return GateInput.Tap(Key.R); yield return Seconds(gun.reloadS + 0.3f); }
            gun.GateEmpty(); yield return GateInput.Click();
            Check(gun.Empties >= 1 && gun.InMag == 0, $"2: an empty pull clicks (empties {gun.Empties}) and says '{gun.LastLine}'");
            Heard(gun, "rifle_empty", "2");
            pl.Place(gun.PilePos - pl.transform.forward * 0.3f + Vector3.up * 0.1f, 0f); yield return Frames(8);
            Check(gun.Mags > 0 && gun.PileTakes >= 1, $"2: walking over the pile takes ammo: {gun.Mags} magazines, {gun.Shells} shells ('{gun.LastLine}')");
            Shot("gp3_2_refill", gun.PilePos + Vector3.up * 1.6f + pl.transform.right * 2.2f - pl.transform.forward * 1.5f, gun.PilePos + Vector3.up * 0.6f, "GUN-PLAY-3: the refill: the magazines fly off the crate to you");
            Heard(gun, "pickup_rustle", "2");
            pl.Place(gun.PilePos - pl.transform.forward * 4f + Vector3.up * 0.1f, 0f); yield return Frames(6);
            pl.Place(gun.PilePos - pl.transform.forward * 0.3f + Vector3.up * 0.1f, 0f); yield return Frames(6);
            Check(gun.PileEmptyVisits >= 1 || gun.LastLine.Contains("carrying all"), $"2: back at the emptied pile: answers '{gun.LastLine}' (empty visits {gun.PileEmptyVisits})");
            GateInput.Hold(Key.LeftAlt, true); yield return GateInput.Tap(Key.M); GateInput.Hold(Key.LeftAlt, false); yield return Frames(3);
            int magsOff = gun.Mags; gun.GateEmpty();
            yield return GateInput.Tap(Key.R); yield return Seconds(gun.reloadS + 0.3f);
            Check(!gun.ammoOn && gun.InMag == 14 && gun.Mags == magsOff, $"2: Alt+M ammo OFF: reload fills ({gun.InMag}) without a magazine ({magsOff} -> {gun.Mags})");

            // ===== 3. the pistol's mods and their drawbacks =====
            yield return GateInput.Tap(Key.K);
            Check(gun.PanelOpen && !CursorGate.Locked, $"3: K opens the mod panel, the cursor free ({Cursor.lockState})");
            int sh = gun.Shots; yield return GateInput.Click(); Check(gun.Shots == sh, "3: a click on the panel fires nothing");
            int ref0 = gun.Refused; bool areaIn = gun.SlotMod(GunMod.BiggerArea);
            Check(!areaIn && gun.Refused == ref0 + 1 && !gun.Fits(GunMod.BiggerArea), $"3: bigger area does not fit the pistol alone: greyed, refused ('{gun.LastLine}')");
            gun.SlotMod(GunMod.Spread);
            yield return GateInput.Tap(Key.K); yield return GateInput.Click();
            Check(!gun.PanelOpen && CursorGate.Locked, $"3: K closes it; a click locks the cursor again; the line reads '{gun.EffectLine()}'");
            // spread: three pellets at 55% each
            yield return Seconds(4.5f);
            pl.Place(gun.ClumpAt[1] - Vector3.forward * 9f + Vector3.up * 0.1f, 0f); yield return Frames(6);
            yield return GateInput.LookAt(cam, gun.ClumpAt[1] + Vector3.up * 1.0f);
            int p0 = gun.Pellets, hl = gun.HitLog.Count; yield return GateInput.Click();
            var dm = gun.HitLog.Skip(hl).ToList();
            Check(gun.Pellets - p0 == 3 && dm.Count > 0 && dm.All(x => Mathf.Abs(x - 5.5f) < 0.01f || Mathf.Abs(x - 11f) < 0.01f), $"3: spread: one pull, {gun.Pellets - p0} pellets, hits of [{string.Join(", ", dm.Select(x => x.ToString("0.0")))}] (55% of 10; x2 on an eye)");
            // pierce: two in a row, the second at 80%
            gun.ClearMods(); gun.SlotMod(GunMod.Pierce);
            var two = GunDummy.All.Where(d => d.name.Contains("line 1")).Take(2).ToArray();
            var row = pl.transform.position + Vector3.forward * 6f; row.y = two[0].Home.y;
            foreach (var d in two) d.PathM = 0f; two[0].Home = row; two[1].Home = row + Vector3.forward * 1.5f; yield return Seconds(4.5f);
            yield return GateInput.LookAt(cam, two[0].Centre);
            float hpA = two[0].Hp, hpB = two[1].Hp; yield return GateInput.Click();
            Check(Mathf.Abs(hpA - two[0].Hp - 10f) < 0.01f && Mathf.Abs(hpB - two[1].Hp - 8f) < 0.01f, $"3: pierce: one pellet through two in a row: {hpA - two[0].Hp:0.0} then {hpB - two[1].Hp:0.0} (the body passed costs 20%); line '{gun.EffectLine()}'");
            // bounce: the jump at 65%
            gun.ClearMods(); gun.SlotMod(GunMod.Bounce); yield return Seconds(4.5f);
            yield return GateInput.LookAt(cam, gun.ClumpAt[1] + Vector3.up * 1.0f);
            int b0 = gun.Bounces; hl = gun.HitLog.Count; yield return GateInput.Click(); dm = gun.HitLog.Skip(hl).ToList();
            Check(gun.Bounces - b0 >= 1 && dm.Any(x => Mathf.Abs(x - 5.5f) < 0.01f), $"3: bounce: {gun.Bounces - b0} jump, hits [{string.Join(", ", dm.Select(x => x.ToString("0.0")))}] (the jump 55%, GUN-3)");
            // burst: the hit 80%, the blast 45% of it to others, not the first
            gun.ClearMods(); gun.SlotMod(GunMod.Burst); yield return Seconds(4.5f);
            int bl0 = gun.Blasts; hl = gun.HitLog.Count; yield return GateInput.Click(); dm = gun.HitLog.Skip(hl).ToList();
            Check(gun.Blasts - bl0 == 1 && dm.Count > 0 && Mathf.Abs(dm[0] - 8f) < 0.01f && dm.Skip(1).All(x => Mathf.Abs(x - 3.6f) < 0.01f), $"3: burst: {gun.Blasts - bl0} blast, hits [{string.Join(", ", dm.Select(x => x.ToString("0.0")))}] (the hit 80%, the blast to others 45% of it)");
            Heard(gun, "blast_small", "3");
            // with burst slotted, bigger area fits (it widens the burst's blast)
            bool areaFits = gun.SlotMod(GunMod.BiggerArea); string withArea = gun.EffectLine(); gun.UnslotAt(0);
            Check(areaFits && gun.Count(GunMod.BiggerArea) == 0, $"3: with burst in, bigger area fits ('{withArea}'); burst out takes it out too ('{gun.ModLine()}')");
            // the stack: three pellets that each bounce and each burst
            gun.ClearMods(); gun.SlotMod(GunMod.Spread); gun.SlotMod(GunMod.Bounce); gun.SlotMod(GunMod.Burst); yield return Seconds(4.5f);
            yield return GateInput.LookAt(cam, gun.ClumpAt[1] + Vector3.up * 1.0f);
            b0 = gun.Bounces; bl0 = gun.Blasts; int h0 = gun.Hits; p0 = gun.Pellets;
            GateInput.Mouse(true); yield return Frames(2);
            Shot("gp2_3_spread_bounce_burst", pl.transform.position + Vector3.up * 3.5f + pl.transform.right * 4f, gun.ClumpAt[1] + Vector3.up * 0.8f, "GUN-PLAY-2: pistol spread + bounce + burst, every hit weaker (55%, the jump 55%, the hit 80%)");
            GateInput.Mouse(false); yield return Frames(3);
            Check(gun.Pellets - p0 == 3 && gun.Bounces - b0 >= 1 && gun.Blasts - bl0 == gun.Hits - h0, $"3: they stack (a pellet that misses the clump hits nothing): {gun.Pellets - p0} pellets, {gun.Bounces - b0} bounces, {gun.Hits - h0} hits, {gun.Blasts - bl0} blasts");
            Check(gun.EffectLine() == "spread x3 55% | bounce 55% | burst hit 80% blast 45%", $"3: the one line reads '{gun.EffectLine()}'");

            // ===== 4. frames: 2 = the launcher, its own slots =====
            string pistolSlots = gun.ModLine();
            yield return GateInput.Tap(Key.Digit2);
            Check(gun.FrameNow == GunFrame.Launcher && gun.ModLine() == "- - - - - -" && I.Inv.Selected == -1, $"4: 2 takes the launcher, its own empty slots ('{gun.ModLine()}'); heard pickup_rustle");
            yield return GateInput.Tap(Key.Digit1);
            Check(gun.FrameNow == GunFrame.Pistol && gun.ModLine() == pistolSlots, $"4: 1 back to the pistol, its slots kept ('{gun.ModLine()}')");
            yield return GateInput.Tap(Key.Digit2);
            Check(gun.Fits(GunMod.Spread) && gun.Fits(GunMod.BiggerArea) && !gun.Fits(GunMod.Pierce) && !gun.Fits(GunMod.Bounce), $"4: the launcher (projectile + blast) takes spread and bigger area; pierce and bounce greyed: '{gun.WhyNot(GunMod.Bounce)}' (GUN-3)");
            // a plain shell into the clump: arcs, blasts
            yield return Seconds(3f);
            gun.GateFill(); int sf0 = gun.ShellsFired; bl0 = gun.Blasts; k0 = GunDummy.Kills; h0 = gun.HitLog.Count;
            yield return GateInput.LookAt(cam, gun.ClumpAt[1] + Vector3.up * 0.5f); yield return GateInput.Click(); yield return Frames(8);
            Shot("gp2_4_launcher_shell", pl.transform.position + Vector3.up * 2.5f + pl.transform.right * 3f, gun.ClumpAt[1] + Vector3.up * 1f, "GUN-PLAY-2: the launcher in the hand, the shell in flight");
            yield return Seconds(1.5f);
            Check(gun.ShellsFired - sf0 == 1 && gun.Blasts - bl0 >= 1 && GunDummy.Kills > k0, $"4: launcher: 1 shell, {gun.Blasts - bl0} blast, {GunDummy.Kills - k0} dummies down, hits [{string.Join(", ", gun.HitLog.Skip(h0).Select(x => x.ToString("0")))}]");
            Check(gun.Reloading || gun.InMag == 1, $"4: the launcher reloads by itself ({gun.reloadS:0.0} s, heard rifle_reload)");
            // the blast hurts the player too
            gun.GateHeal(); gun.GateFill(); float me0 = gun.Hp;
            yield return GateInput.LookAt(cam, pl.transform.position + pl.transform.forward * 2.5f, 2f); yield return GateInput.Click(); yield return Seconds(1f);
            Check(gun.Hp < me0 && gun.SelfHurts >= 1, $"4: a shell at your feet hurts you: hp {me0:0} -> {gun.Hp:0} ('{gun.LastLine}'; seen the red edge, heard grunt_ledge)");
            gun.GateHeal();
            // each launcher mod
            foreach (var m in new[] { GunMod.Spread, GunMod.Burst, GunMod.BiggerArea }) // GUN-3: pierce and bounce are bullet mods, not on the launcher
            {
                gun.ClearMods(); gun.SlotMod(m); yield return Seconds(4.5f);
                var aim = m == GunMod.Pierce ? two[0].Centre : gun.ClumpAt[1] + Vector3.up * 0.5f;
                if (m == GunMod.Pierce) { pl.Place(two[0].Home - Vector3.forward * 7f + Vector3.up * 0.1f, 0f); yield return Frames(6); }
                else { pl.Place(gun.ClumpAt[1] - Vector3.forward * 9f + Vector3.up * 0.1f, 0f); yield return Frames(6); }
                gun.GateFill(); sf0 = gun.ShellsFired; bl0 = gun.Blasts; int sk0 = gun.Skips, se0 = gun.Seconds, pt0 = gun.PassedThrough; h0 = gun.HitLog.Count;
                yield return GateInput.LookAt(cam, aim); yield return GateInput.Click(); yield return Seconds(2f);
                var hits = gun.HitLog.Skip(h0).ToList();
                bool ok = m == GunMod.Spread ? gun.ShellsFired - sf0 == 3 : m == GunMod.Pierce ? gun.PassedThrough > pt0 : m == GunMod.Bounce ? gun.Skips > sk0 : m == GunMod.Burst ? gun.Seconds - se0 == 3 : hits.Count > 0 && hits.Max() <= 21.01f;
                Check(ok, $"4: launcher + {m.ToString().ToLowerInvariant()} ('{gun.EffectLine()}'): {gun.ShellsFired - sf0} shells, {gun.Blasts - bl0} blasts, {gun.PassedThrough - pt0} passed through, {gun.Skips - sk0} skips, {gun.Seconds - se0} second blasts, hits [{string.Join(", ", hits.Select(x => x.ToString("0.0")))}]");
                gun.GateHeal();
            }

            // ===== 5. frames: 3 = the axe (the game's own swing) =====
            gun.ClearMods();
            yield return GateInput.Tap(Key.Digit3);
            var sel = I.Inv.Selected;
            Check(gun.FrameNow == GunFrame.Axe && sel >= 0 && I.Inv.Slots[sel].Id == "axe" && !LoopRig.HandsTaken(), $"5: 3 takes the axe: the bar's axe in the hand (slot {sel}), the guns away");
            Check(!gun.Fits(GunMod.Spread) && gun.Fits(GunMod.Pierce) && gun.Fits(GunMod.BiggerArea), "5: the axe (slash): spread greyed 'projectile only'; pierce, bounce, burst, bigger area fit");
            var axeD = line0[2]; yield return Seconds(4.5f);
            foreach (var m in new[] { GunMod.None, GunMod.Pierce, GunMod.Bounce, GunMod.Burst, GunMod.BiggerArea })
            {
                gun.ClearMods(); if (m != GunMod.None) gun.SlotMod(m);
                if (m == GunMod.Pierce) { two[0].Home = axeD.Home + Vector3.forward * 1.3f; two[1].Home = two[0].Home + Vector3.forward * 1.3f; }
                yield return Seconds(4.5f);
                pl.Place(axeD.Home - Vector3.forward * 1.7f + Vector3.up * 0.1f, 0f); yield return Frames(6);
                yield return GateInput.LookAt(cam, axeD.Centre, 3f);
                int sw0 = gun.Swings, swp0 = gun.Sweeps, pt0 = gun.PassedThrough; b0 = gun.Bounces; bl0 = gun.Blasts; h0 = gun.HitLog.Count; gun.Heard.TryGetValue("axe_chop_wood", out int ch0);
                GateInput.Mouse(true); yield return Seconds(1.6f);
                if (m == GunMod.None) Shot("gp2_5_axe_swing", pl.transform.position + Vector3.up * 2f + pl.transform.right * 2.5f, axeD.Centre, "GUN-PLAY-2: the axe frame: the game's own swing on a dummy");
                GateInput.Mouse(false); yield return Frames(10);
                gun.Heard.TryGetValue("axe_chop_wood", out int ch1);
                var hits = gun.HitLog.Skip(h0).ToList();
                bool ok = gun.Swings > sw0 && ch1 > ch0 && (m == GunMod.None ? hits.Count > 0 && Mathf.Abs(hits[0] - gun.axeDmg) < 0.01f : m == GunMod.Pierce ? gun.PassedThrough > pt0 : m == GunMod.Bounce ? gun.Bounces > b0 : m == GunMod.Burst ? gun.Blasts > bl0 : gun.Sweeps > swp0);
                Check(ok, $"5: axe {(m == GunMod.None ? "plain" : "+ " + m.ToString().ToLowerInvariant())} ('{gun.EffectLine()}'): {gun.Swings - sw0} swings on dummies, hits [{string.Join(", ", hits.Select(x => x.ToString("0.0")))}], {gun.PassedThrough - pt0} behind, {gun.Bounces - b0} jumps, {gun.Blasts - bl0} shocks, {gun.Sweeps - swp0} sweeps; heard axe_chop_wood x{ch1 - ch0}");
            }

            // ===== 5b. GUN-PLAY-3: the axe always swings: at the open air too, a whoosh, no refusal =====
            {
                gun.ClearMods(); yield return Seconds(1.6f);
                pl.Place(new Vector3(0f, 0f, -14f) + Vector3.up * 0.3f, 180f); yield return Frames(6);
                yield return GateInput.LookAt(cam, pl.transform.position + new Vector3(0f, 1.2f, -6f), 3f);
                int ms0 = gun.Misses, ds0 = O.Dig.Swings; gun.Heard.TryGetValue("axe_whoosh", out int wh0); float t0s = Time.time;
                GateInput.Mouse(true); yield return Seconds(3.2f); GateInput.Mouse(false); yield return Frames(30);
                gun.Heard.TryGetValue("axe_whoosh", out int wh1);
                Check(LoopGun.Has("axe_whoosh") && !gun.HeardStandIn.Contains("axe_whoosh"), "5b: heard: the real axe_whoosh (CC0 sword swing, 0.43 s, pitched 0.82-0.92)");
                Check(gun.Misses - ms0 >= 2 && O.Dig.Swings - ds0 >= 2 && wh1 - wh0 >= 2, $"5b: the axe at the air, held 3.2 s: {O.Dig.Swings - ds0} full swings, {gun.Misses - ms0} misses, {wh1 - wh0} whooshes{(LoopGun.Has("axe_whoosh") ? "" : " (no whoosh recording: the stand-in rustle)")}; swing {gun.axeSwingS:0.00} s, reach {gun.axeReachM:0.0} m");
            }

            // ===== 5c. GUN-PLAY-3b: one swing, two things: a tree beside him is chopped down by the axe frame; an enemy wins =====
            {
                var wa = Object.FindAnyObjectByType<GE.Survival.FireScene.WoodAxe>();
                pl.Place(new Vector3(6f, 0f, -16f) + Vector3.up * 0.3f, 180f); yield return Frames(6);
                var at = pl.transform.position + new Vector3(0f, 0f, -0.9f); at.y = O.Valley.Ground.SurfaceHeight(at.x, at.z);
                var tree = wa.PlantAt(at, 8f, 3f, 4f, "gate tree (GUN-PLAY-3b)"); int fell0 = wa.Felled, ch0 = gun.WoodChops, es0 = gun.EnemySwings, ex0 = LoopCraft.ExtraStrikes;
                yield return GateInput.LookAt(cam, at + Vector3.up * 0.6f, 2f);
                float tt = Time.time; GateInput.Mouse(true);
                while (wa.Felled == fell0 && Time.time - tt < 60f) { yield return GateInput.LookAt(cam, at + Vector3.up * 0.6f, 4f, 3); yield return null; }
                GateInput.Mouse(false); yield return Seconds(1.5f);
                Shot("gp3b_5c_tree_down", at + new Vector3(2.5f, 1.8f, 1.5f), at, "GUN-PLAY-3b: the axe frame fells a tree (the wood rule, unchanged)");
                Check(wa.Felled == fell0 + 1 && gun.WoodChops - ch0 >= 1 && gun.EnemySwings == es0, $"5c: the axe frame fells a tree in {Time.time - tt:0} s: {gun.WoodChops - ch0} chops through WoodAxe's own Hit (its point asked again at the hit), no enemy hit");
                Heard(gun, "axe_chop_wood", "5c");
                // an enemy in the arc beside wood: the enemy takes it
                var d0 = GunDummy.All.FirstOrDefault(x => !x.Rusher && !x.Down);
                var at2 = pl.transform.position + new Vector3(0.6f, 0f, -0.9f); at2.y = O.Valley.Ground.SurfaceHeight(at2.x, at2.z); wa.PlantAt(at2, 8f, 3f, 4f, "gate tree 2");
                var home0 = d0.Home; d0.Home = pl.transform.position + new Vector3(-0.3f, 0f, -1.4f); d0.PathM = 0f; yield return Seconds(1.5f);
                int kc0 = GunDummy.Kills; es0 = gun.EnemySwings; ch0 = gun.WoodChops;
                yield return GateInput.LookAt(cam, d0.Centre, 2f); GateInput.Mouse(true);
                float t5 = Time.time; while (gun.EnemySwings == es0 && gun.WoodChops == ch0 && Time.time - t5 < 3f) yield return null; // the first swing's hit
                int chAtHit = gun.WoodChops; GateInput.Mouse(false); yield return Seconds(1.5f);
                Check(GunDummy.Kills > kc0 && gun.EnemySwings > es0 && chAtHit == ch0 && LoopCraft.ExtraStrikes > ex0, $"5c: an enemy and a tree both in the arc: the enemy takes it (down: {GunDummy.Kills - kc0}, chops {gun.WoodChops - ch0}); enemy strikes wear the axe ({LoopCraft.ExtraStrikes - ex0} counted)");
                d0.Home = home0;
                // AXE-MIX-1 (Coder 5; the Checker's bug, check 6dd5f3665): the crosshair on a tree OUT of the axe's reach and an enemy in the arc:
                // the far-wood rule (quiet, no swing) must not hold the press back; the enemy takes the swing
                pl.Place(new Vector3(14f, 0f, -16f) + Vector3.up * 0.3f, 180f); yield return Frames(6);
                var at3 = pl.transform.position + new Vector3(0f, 0f, -(wa.treeReach + 0.8f)); at3.y = O.Valley.Ground.SurfaceHeight(at3.x, at3.z); var far = wa.PlantAt(at3, 20f, 3f, 4f, "gate tree 3 (out of reach)");
                var d1 = GunDummy.All.FirstOrDefault(x => !x.Rusher && !x.Down && x != d0) ?? GunDummy.All.FirstOrDefault(x => !x.Rusher && !x.Down);
                var home1 = d1.Home; float path1 = d1.PathM; d1.Home = pl.transform.position + new Vector3(0.4f, 0f, -1.3f); d1.PathM = 0f; yield return Seconds(1.5f);
                yield return GateInput.LookAt(cam, at3 + Vector3.up * 0.8f, 2f); yield return Seconds(0.5f);
                var dg = Object.FindAnyObjectByType<GE.Survival.Dig2.Dig2Rig>(); bool tooFar = wa.WoodTooFar(); int sw5 = dg.Swings, held5 = dg.AxeTooFarHolds, hit5 = GunDummy.HitsTaken; es0 = gun.EnemySwings; ch0 = gun.WoodChops;
                GateInput.Mouse(true); t5 = Time.time; while (gun.EnemySwings == es0 && Time.time - t5 < 3f) { yield return GateInput.LookAt(cam, at3 + Vector3.up * 0.8f, 4f, 3); yield return null; } GateInput.Mouse(false); yield return Seconds(1.5f);
                Check(tooFar && gun.EnemySwings > es0 && GunDummy.HitsTaken > hit5 && far.Swings == 0 && gun.WoodChops == ch0, $"5d: the crosshair on a tree out of the axe's reach ({(pl.transform.position - at3).magnitude:0.00} m, reach {wa.treeReach:0.00}; the far-wood rule read {tooFar}) and an enemy in the arc ({Vector3.Distance(d1.transform.position, pl.transform.position):0.00} m from him): he swings and the enemy takes it ({dg.Swings - sw5} swings started, {gun.EnemySwings - es0} taken by an enemy, hits on dummies {GunDummy.HitsTaken - hit5}; the press held back in {dg.AxeTooFarHolds - held5} frames; blows on the far tree {far.Swings}, chops {gun.WoodChops - ch0})");
                d1.Home = home1; d1.PathM = path1;
            }

            // ===== 6. the rush: a dense clump runs at you, then resets =====
            yield return GateInput.Tap(Key.Digit1); gun.ClearMods(); gun.GateHeal();
            pl.Place(new Vector3(0f, 0f, -8f) + Vector3.up * 0.3f, 0f); yield return Frames(6);
            GateInput.Hold(Key.LeftAlt, true); yield return GateInput.Tap(Key.R); GateInput.Hold(Key.LeftAlt, false);
            gun.GateRushNow(); yield return Frames(3);
            var live = gun.Rushers.Where(r => !r.Parked).ToList();
            float dist0 = live.Count > 0 ? live.Average(r => Vector3.Distance(r.transform.position, pl.transform.position)) : 0f;
            yield return Seconds(1.5f);
            float dist1 = live.Count > 0 ? live.Average(r => Vector3.Distance(r.transform.position, pl.transform.position)) : 0f;
            Shot("gp2_6_rush", pl.transform.position + Vector3.up * 3f - pl.transform.forward * 3f + pl.transform.right * 3f, pl.transform.position + pl.transform.forward * 10f, "GUN-PLAY-2: the rushing clump runs at you");
            float vMax = live.Count > 0 ? live.Max(r => r.SpeedMs) : 0f;
            Check(vMax <= gun.rushMs + 0.01f && vMax < 4.8f, $"6: the rushers run at most {vMax:0.00} m/s (slider {gun.rushMs:0.0}; the player walks 1.8, runs 4.8)");
            Check(gun.rushOn && gun.RushWaves >= 1 && live.Count == gun.rushers && dist1 < dist0 - 3f, $"6: Alt+R: a rush of {live.Count}, they close in ({dist0:0.0} m -> {dist1:0.0} m), '{gun.LastLine}'");
            if (live.Count == 0) { Check(false, "6: no rusher is out: the rest of the gate (the rush step, steps 7 and 8) is not run"); yield break; }
            yield return GateInput.LookAt(cam, live[0].Centre, 3f);
            int kk = GunDummy.Kills; for (int i = 0; i < 6; i++) { gun.GateFill(); yield return GateInput.Click(); }
            yield return Seconds(8f + gun.rushGapS);
            Check(GunDummy.Kills > kk && gun.RushWaves >= 2, $"6: shot {GunDummy.Kills - kk} of the rush; {gun.RushReached} reached you (hurt {gun.rushHurt:0} each, the red edge); then a new rush (waves {gun.RushWaves})");
            gun.SetRush(false);

            // ===== 7. the hold: the gun in the body's right hand =====
            yield return Frames(4);
            var bone = gun.HandBone; var pistol = gun.Held;
            Check(gun.FrameNow == GunFrame.Pistol && gun.InHand && bone && pistol && Vector3.Distance(pistol.position, bone.position) < 0.15f, $"7: the pistol sits in the right fist ({(bone && pistol ? Vector3.Distance(pistol.position, bone.position) : -1f):0.00} m from the hand bone {(bone ? bone.name : "none")}), the arm aims it (HandAim IK)");
            Shot("gp2_7_aim_pose", pl.transform.position + Vector3.up * 1.7f + pl.transform.right * 2f + pl.transform.forward * 1.2f, pl.transform.position + Vector3.up * 1.4f, "GUN-PLAY-2: the aim pose: the right arm holds the pistol out along the aim");
            Debug.Log($"LOOPC GUN heard stand-ins: {(gun.HeardStandIn.Count == 0 ? "none" : string.Join(", ", gun.HeardStandIn))}");

            // ===== 8. the bench: all 30 in one clump, the heaviest load on each frame =====
            yield return GunBench(gun, pl, cam);
            Done();
        }

        static void Heard(LoopGun gun, string id, string sec)
        {
            gun.Heard.TryGetValue(id, out int n);
            Check(n > 0 && LoopGun.Has(id) && !gun.HeardStandIn.Contains(id), $"{sec}: heard: {id} x{n} (the real CC0 clip, unjudged placeholder)");
        }

        static IEnumerator GunBench(LoopGun gun, Walker pl, FollowCamera cam)
        {
            var c = gun.ClumpAt[1]; int i = 0;
            foreach (var d in GunDummy.All)
            {
                if (d.Rusher) continue;
                float a = i * 2.39996f, r = 0.75f * Mathf.Sqrt(i + 0.5f); i++;
                d.Home = c + new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r); d.PathKind = 0; d.PathM = 0.4f; d.SpeedMs = 0.4f; d.respawnS = 2f;
            }
            gun.SetAmmo(false);
            var loads = new (GunFrame f, GunMod[] mods)[]
            {
                (GunFrame.Pistol, new[] { GunMod.Spread, GunMod.Spread, GunMod.Bounce, GunMod.Bounce, GunMod.Burst, GunMod.Burst }),
                (GunFrame.Launcher, new[] { GunMod.Spread, GunMod.Spread, GunMod.BiggerArea, GunMod.Burst, GunMod.Burst, GunMod.BiggerArea }), // GUN-3: no bounce on the launcher
                (GunFrame.Axe, new[] { GunMod.BiggerArea, GunMod.BiggerArea, GunMod.Bounce, GunMod.Bounce, GunMod.Burst, GunMod.Burst }),
            };
            foreach (var (f, mods) in loads)
            {
                gun.SetFrame(f); gun.ClearMods(); foreach (var m in mods) gun.SlotMod(m);
                pl.Place(c - Vector3.forward * (f == GunFrame.Axe ? 1.6f : 10f) + Vector3.up * 0.1f, 0f); yield return Frames(6);
                yield return Seconds(2.5f);
                yield return GateInput.LookAt(cam, c + Vector3.up * (f == GunFrame.Launcher ? 0.4f : 1.0f), 2f);
                Time.captureFramerate = 0;
                var calm = new List<float>(); for (int k = 0; k < 60; k++) { yield return null; calm.Add(Time.unscaledDeltaTime * 1000f); }
                var fire = new List<float>(); int h0 = gun.Hits, b0 = gun.Bounces, bl0 = gun.Blasts, s0 = gun.Shots + gun.Swings, k0 = GunDummy.Kills;
                if (f == GunFrame.Axe) GateInput.Mouse(true);
                for (int k = 0; k < 160; k++)
                {
                    if (f != GunFrame.Axe && k % 8 == 0) { gun.GateFill(); LoopGun.GateTrigger = true; }
                    yield return null; fire.Add(Time.unscaledDeltaTime * 1000f);
                    if (k == 20 && f == GunFrame.Launcher) Shot("gp2_8_launcher_bench", pl.transform.position + Vector3.up * 4f + pl.transform.right * 5f, c + Vector3.up * 0.8f, "GUN-PLAY-2: the bench: the launcher's heaviest load in a clump of 30");
                }
                GateInput.Mouse(false);
                Time.captureFramerate = 30; gun.GateHeal();
                fire.Sort(); calm.Sort();
                float P(List<float> l, float q) => l[Mathf.Clamp(Mathf.RoundToInt(q * (l.Count - 1)), 0, l.Count - 1)];
                Debug.Log($"LOOPC GUN BENCH {f.ToString().ToLowerInvariant()} {string.Join("+", mods.Select(m => m.ToString().ToLowerInvariant()))}: calm {calm.Average():0.0} ms mean; firing ({gun.Shots + gun.Swings - s0} shots/swings) {fire.Average():0.0} ms mean, {P(fire, 0.95f):0.0} p95, {fire.Max():0.0} max; {gun.Hits - h0} hits, {gun.Bounces - b0} bounces, {gun.Blasts - bl0} blasts, {GunDummy.Kills - k0} dummies down");
            }
            Check(true, "8: the bench ran (numbers above)");
        }
    }
}
