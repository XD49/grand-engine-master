using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.Loop.BuildPlay;
using GE.Survival.Loop.GunPlay;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Loop.EditorTools
{
    // GUN-PLAY-1 (Lead 12-19): Survival_GunPlay = the BuildPlay pad + the rifle (LoopGun) and its range of 30 dummies and a magazine pile.
    // The gate (WINDOWED, the real input path: the left button, R, K, Alt+M):
    //   Unity -projectPath . -executeMethod GE.Survival.Loop.EditorTools.LoopTools.GunPlayGate -logFile <log>
    // It ends with the frame-time bench: all 30 in one clump, three pellets that each bounce and each burst (and a heavier load).
    public static partial class LoopTools
    {
        public const string GunPlayScenePath = Root + "/Loop/GunPlay/Scenes/Survival_GunPlay.unity";

        [MenuItem("Survival/Loop/Make Survival_GunPlay (GUN-PLAY-1)")]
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
            Time.captureFramerate = 30;
            yield return Seconds(2f);
            GateInput.Begin(); yield return null; yield return null;
            yield return GateInput.Click(); yield return null;

            // ===== 0. the range =====
            Check(CursorGate.Locked && GunDummy.All.Count == 30 && gun.InMag == gun.magSize && LoopRig.HandsTaken != null && LoopRig.HandsTaken(),
                $"0: the cursor locked ({Cursor.lockState}); {GunDummy.All.Count} dummies; the rifle {gun.InMag}/{gun.magSize}, {gun.Mags} magazines, ammo {(gun.ammoOn ? "ON" : "OFF")}; the fist off");
            Check(gun.Shots == 0, $"0: the click that locked the cursor fired nothing (shots {gun.Shots})");
            var mid = gun.ClumpAt[1];
            Shot("gp_0_range", pl.transform.position + Vector3.up * 4f - pl.transform.forward * 5f, mid + Vector3.up * 1f, "GUN-PLAY-1: the range: three clumps and two lines of dummies, the magazine pile right of the start");

            // ===== 1. one shot per pull, at a dummy in the near line =====
            var lineD = GunDummy.All.Where(d => d.name.Contains("line 0")).OrderBy(d => Mathf.Abs(d.Home.x)).First();
            foreach (var d in GunDummy.All.Where(d => d.name.Contains("line 0"))) d.PathM = 0f;
            pl.Place(lineD.Home - Vector3.forward * 8f + Vector3.up * 0.1f, 0f); yield return Frames(6);
            yield return GateInput.LookAt(cam, lineD.Centre);
            int s0 = gun.Shots, th0 = GunDummy.HitsTaken; float hp0 = lineD.Hp;
            GateInput.Mouse(true); yield return Frames(1);
            bool flashSeen = gun.transform && GameObject.Find("flash") != null;
            Shot("gp_1_shot", pl.transform.position + Vector3.up * 2.2f + pl.transform.right * 2.2f - pl.transform.forward * 1.2f, lineD.Centre, "GUN-PLAY-1: one pull: the muzzle flash and its light, the tracer, the spark on the dummy");
            yield return Frames(10); GateInput.Mouse(false); yield return Frames(3);
            Check(gun.Shots - s0 == 1 && gun.InMag == gun.magSize - 1, $"1: a press held 11 frames fired once (shots {gun.Shots - s0}); the magazine {gun.InMag}/{gun.magSize}");
            Check(flashSeen && GunDummy.HitsTaken > th0 && lineD.Hp < hp0, $"1: seen: the flash; the dummy hit (hp {hp0:0} -> {lineD.Hp:0}), it flashes and leans");
            Heard(gun, "rifle_shot", "1"); Heard(gun, "bullet_hit", "1");
            yield return GateInput.Click(); yield return GateInput.Click();
            Check(gun.Shots - s0 == 3, $"1: three pulls, three shots ({gun.Shots - s0})");
            // the eye: the weak point
            int weak0 = GunDummy.WeakHits; var eyeAt = lineD.transform.TransformPoint(new Vector3(0f, 1.84f, 0.15f));
            yield return GateInput.LookAt(cam, eyeAt, 0.3f); yield return GateInput.Click();
            Debug.Log($"LOOPC GUN eye shot: weak hits {weak0} -> {GunDummy.WeakHits} (the dummy faces its path; the eye is on its front)");

            // ===== 2. reload (R): ammo ON takes a magazine =====
            int mags0 = gun.Mags;
            yield return GateInput.Tap(Key.R); yield return Seconds(gun.reloadS + 0.3f);
            Check(gun.InMag == gun.magSize && gun.Mags == mags0 - 1 && gun.Reloads == 1, $"2: R reloads: {gun.InMag}/{gun.magSize}, magazines {mags0} -> {gun.Mags}");
            Heard(gun, "rifle_reload", "2");
            // empty the magazine, then no magazines left
            while (gun.Mags > 0) { gun.GateEmpty(); yield return GateInput.Tap(Key.R); yield return Seconds(gun.reloadS + 0.3f); }
            gun.GateEmpty(); yield return GateInput.Click();
            Check(gun.Empties >= 1 && gun.InMag == 0, $"2: an empty pull clicks (empties {gun.Empties}) and says '{gun.LastLine}'");
            Heard(gun, "rifle_empty", "2");
            yield return GateInput.Tap(Key.R); yield return Seconds(gun.reloadS + 0.3f);
            Check(gun.InMag == 0 && gun.Mags == 0, $"2: ammo ON with no magazines: R refused ('{gun.LastLine}')");
            // the pile
            pl.Place(gun.PilePos - pl.transform.forward * 0.3f + Vector3.up * 0.1f, 0f); yield return Frames(8);
            Check(gun.Mags > 0 && gun.PileTakes >= 1, $"2: walking over the pile takes magazines: {gun.Mags} carried ('{gun.LastLine}')");
            Shot("gp_2_pile", gun.PilePos + new Vector3(2.2f, 1.8f, -2.2f), gun.PilePos + Vector3.up * 0.5f, "GUN-PLAY-1: the magazine pile (a crate with magazines; one taken comes back)");
            // ammo OFF (Alt+M): endless, reload only
            GateInput.Hold(Key.LeftAlt, true); yield return GateInput.Tap(Key.M); GateInput.Hold(Key.LeftAlt, false); yield return Frames(3);
            int magsOff = gun.Mags; gun.GateEmpty();
            yield return GateInput.Tap(Key.R); yield return Seconds(gun.reloadS + 0.3f);
            Check(!gun.ammoOn && gun.InMag == gun.magSize && gun.Mags == magsOff, $"2: Alt+M ammo OFF: reload fills ({gun.InMag}) without a magazine ({magsOff} -> {gun.Mags})");

            // ===== 3. the mods: the panel (K), six slots, stacking =====
            yield return GateInput.Tap(Key.K);
            Check(gun.PanelOpen && !CursorGate.Locked, $"3: K opens the mod panel, the cursor free ({Cursor.lockState})");
            int sh = gun.Shots; yield return GateInput.Click(); Check(gun.Shots == sh, "3: a click on the panel fires nothing");
            gun.SlotMod(GunMod.Spread);
            yield return GateInput.Tap(Key.K); yield return GateInput.Click();
            Check(!gun.PanelOpen && CursorGate.Locked, $"3: K closes it; a click locks the cursor again; the line reads 'mods: {gun.ModLine()}'");
            // spread: three pellets
            pl.Place(gun.ClumpAt[1] - Vector3.forward * 9f + Vector3.up * 0.1f, 0f); yield return Frames(6);
            yield return GateInput.LookAt(cam, gun.ClumpAt[1] + Vector3.up * 1.0f);
            int p0 = gun.Pellets; yield return GateInput.Click();
            Check(gun.Pellets - p0 == 3, $"3: spread: one pull, {gun.Pellets - p0} pellets");
            // pierce: two dummies in a row
            gun.ClearMods(); gun.SlotMod(GunMod.Pierce);
            var two = GunDummy.All.Where(d => d.name.Contains("line 1")).Take(2).ToArray();
            var row = pl.transform.position + Vector3.forward * 6f; row.y = two[0].Home.y;
            foreach (var d in two) { d.PathM = 0f; } two[0].Home = row; two[1].Home = row + Vector3.forward * 1.5f; yield return Frames(4);
            yield return GateInput.LookAt(cam, two[0].Centre);
            int a0 = two[0].GetHashCode(); float hpA = two[0].Hp, hpB = two[1].Hp; yield return GateInput.Click();
            Check(two[0].Hp < hpA && two[1].Hp < hpB, $"3: pierce: one pellet through two dummies in a row (hp {hpA:0} -> {two[0].Hp:0}, {hpB:0} -> {two[1].Hp:0})");
            // bounce + burst, three at once: three pellets that each bounce and each burst
            gun.ClearMods(); gun.SlotMod(GunMod.Spread); gun.SlotMod(GunMod.Bounce); gun.SlotMod(GunMod.Burst);
            yield return GateInput.LookAt(cam, gun.ClumpAt[1] + Vector3.up * 1.0f);
            yield return Seconds(4.5f); // the fallen stand up
            int b0 = gun.Bounces, bl0 = gun.Blasts, h0 = gun.Hits; p0 = gun.Pellets;
            GateInput.Mouse(true); yield return Frames(2);
            Shot("gp_3_spread_bounce_burst", pl.transform.position + Vector3.up * 3.5f + pl.transform.right * 4f, gun.ClumpAt[1] + Vector3.up * 0.8f, "GUN-PLAY-1: spread + bounce + burst: three pellets, each bounces to the next dummy, every hit blasts");
            GateInput.Mouse(false); yield return Frames(3);
            int pel = gun.Pellets - p0, bo = gun.Bounces - b0, bl = gun.Blasts - bl0, hi = gun.Hits - h0;
            Check(pel == 3 && bo >= 3 && bl >= 6 && bl == hi, $"3: they stack: {pel} pellets, {bo} bounces, {hi} hits, {bl} blasts (one blast per hit)");
            Heard(gun, "blast_small", "3");
            Check(gun.ModLine() == "spread bounce burst - - -", $"3: the HUD line lists the slotted mods: '{gun.ModLine()}'");
            Debug.Log($"LOOPC GUN heard stand-ins: {(gun.HeardStandIn.Count == 0 ? "none" : string.Join(", ", gun.HeardStandIn))}");

            // ===== 4. the bench: all 30 in one clump =====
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
                float a = i * 2.39996f, r = 0.75f * Mathf.Sqrt(i + 0.5f); i++;
                d.Home = c + new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r); d.PathKind = 0; d.PathM = 0.4f; d.SpeedMs = 0.4f; d.respawnS = 2f;
            }
            pl.Place(c - Vector3.forward * 10f + Vector3.up * 0.1f, 0f); yield return Frames(6);
            gun.SetAmmo(false);
            foreach (var load in new[] { new[] { GunMod.Spread, GunMod.Bounce, GunMod.Burst }, new[] { GunMod.Spread, GunMod.Spread, GunMod.Bounce, GunMod.Bounce, GunMod.Burst, GunMod.Burst } })
            {
                gun.ClearMods(); foreach (var m in load) gun.SlotMod(m);
                yield return Seconds(2.5f);
                yield return GateInput.LookAt(cam, c + Vector3.up * 1.0f);
                // calm frames, then frames while firing every 8th frame (real frame time: no capture rate)
                Time.captureFramerate = 0;
                var calm = new List<float>(); for (int f = 0; f < 60; f++) { yield return null; calm.Add(Time.unscaledDeltaTime * 1000f); }
                var fire = new List<float>(); var shotFrame = new List<float>(); int h0 = gun.Hits, b0 = gun.Bounces, bl0 = gun.Blasts, s0 = gun.Shots, k0 = GunDummy.Kills;
                for (int f = 0; f < 160; f++)
                {
                    if (f % 8 == 0) { if (gun.InMag <= 0) gun.GateFill(); LoopGun.GateTrigger = true; }
                    yield return null; float ms = Time.unscaledDeltaTime * 1000f; fire.Add(ms); if (f % 8 == 1) shotFrame.Add(ms);
                    if (f == 3 && load.Length == 3) Shot("gp_4_clump_of_30", pl.transform.position + Vector3.up * 4f + pl.transform.right * 5f, c + Vector3.up * 0.8f, "GUN-PLAY-1: the bench: all 30 in one clump, three pellets that each bounce and burst");
                }
                Time.captureFramerate = 30;
                fire.Sort(); calm.Sort(); shotFrame.Sort();
                float P(List<float> l, float q) => l[Mathf.Clamp(Mathf.RoundToInt(q * (l.Count - 1)), 0, l.Count - 1)];
                Debug.Log($"LOOPC GUN BENCH {string.Join("+", load.Select(m => m.ToString().ToLowerInvariant()))}: calm {calm.Average():0.0} ms mean; firing (a shot every 8 frames, {gun.Shots - s0} shots) {fire.Average():0.0} ms mean, {P(fire, 0.95f):0.0} p95, {fire.Max():0.0} max; the frame of the shot {shotFrame.Average():0.0} ms mean, {shotFrame.Max():0.0} max; {gun.Hits - h0} hits, {gun.Bounces - b0} bounces, {gun.Blasts - bl0} blasts, {GunDummy.Kills - k0} dummies down");
            }
            Check(true, "4: the bench ran (numbers above)");
        }
    }
}
