using System.Collections;
using System.IO;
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
    // GUN-3 (Lead 12-19, the director's Draft 1 rules): on Survival_GunPlay, WINDOWED with the real cursor lock:
    //   Unity -projectPath . -executeMethod GE.Survival.Loop.EditorTools.LoopTools.Gun3Gate -logFile <log>
    // 1 mods by kind: the K screen on the launcher greys pierce and bounce (bullet mods) with the line why; slotting them is refused
    // 2 one burst blast per enemy per pull: the same pistol pull (spread + burst into a clump) with the rule off, then on; the launcher too
    // 3 the plain axe hits every body in its arc, at 30
    // 4 numbers: axe 30, bounce 55%
    // 5 the launcher's blast hurts him inside its radius (half by default; the slider at 0 and 100%): the hot flash, the red edge, the
    //   view's jolt, his grunt
    // Stills (reports/loop/gun3/): screen captures where the HUD matters (the K screen, the hurt flash), camera stills elsewhere.
    public static partial class LoopTools
    {
        public static void Gun3Gate()
        {
            running = true; errors = 0; firstError = ""; fails.Clear();
            Application.logMessageReceived += OnLog;
            MakeGunPlay(); EditorSceneManager.OpenScene(GunPlayScenePath);
            jobs.Clear(); jobs.Push(Gun3Run()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }

        // the game view as the player sees it, the OnGUI HUD included (the K screen, the hurt flash)
        static IEnumerator ScreenStill(string name, string note)
        {
            var path = Out + name + ".png"; Directory.CreateDirectory(Path.GetDirectoryName(path)); if (File.Exists(path)) File.Delete(path);
            ScreenCapture.CaptureScreenshot(path);
            for (int i = 0; i < 60 && !File.Exists(path); i++) yield return null;
            File.AppendAllText(Out + "stills.txt", $"{name}.png: {note}\n");
            Debug.Log($"LOOPC still {name}: {note}{(File.Exists(path) ? "" : " (NOT WRITTEN)")}");
        }

        static IEnumerator Gun3Run()
        {
            float t = Time.time; LoopGun gun = null; BuildPlayRules bp = null;
            while ((W == null || !W.Ready || I == null || I.Inv == null || (bp = Object.FindAnyObjectByType<BuildPlayRules>()) == null || bp.Relaid < 3 || (gun = Object.FindAnyObjectByType<LoopGun>()) == null || !gun.Ready) && Time.time - t < 120f) yield return null;
            if (gun == null || !gun.Ready) { Check(false, "the gun pad did not come up"); Done(); yield break; }
            var o = O; var cam = o.Valley.Camera; var pl = o.Valley.Player;
            gun.SetRush(false); gun.SetAmmo(false);
            Directory.CreateDirectory(Out + "gun3");
            Time.captureFramerate = 30;
            yield return Seconds(2f);
            GateInput.Begin(); yield return null; yield return null;
            yield return GateInput.Click(); yield return null;
            Check(CursorGate.Locked, $"0: the cursor locked ({Cursor.lockState})");

            // ===== 4 (first: the numbers the scene was built with) =====
            Check(Mathf.Abs(gun.axeDmg - 30f) < 0.01f && Mathf.Abs(gun.Row(GunMod.Bounce).A - 0.55f) < 0.001f && Mathf.Abs(gun.selfX - 0.5f) < 0.001f && gun.burstOncePerPull,
                $"4: Draft 1 numbers: axe {gun.axeDmg:0}, bounce carries {gun.Row(GunMod.Bounce).A:0.00}, own blast x{gun.selfX:0.00}, one burst per enemy per pull {gun.burstOncePerPull}");

            // ===== 1. mods by kind =====
            yield return GateInput.Tap(Key.K);
            Check(gun.PanelOpen && gun.FrameNow == GunFrame.Pistol && gun.Fits(GunMod.Pierce) && gun.Fits(GunMod.Bounce), $"1: K on the pistol ({gun.TakesLine}): pierce ({gun.KindLine(GunMod.Pierce)}) and bounce fit");
            yield return Frames(4);
            yield return ScreenStill("gun3/gun3_1_k_pistol", "GUN-3: the K screen on the pistol: it takes bullet mods; pierce and bounce fit");
            yield return GateInput.Tap(Key.Digit2); yield return Frames(4);
            Check(gun.FrameNow == GunFrame.Launcher && !gun.Fits(GunMod.Pierce) && !gun.Fits(GunMod.Bounce) && gun.Fits(GunMod.Spread) && gun.Fits(GunMod.Burst) && gun.Fits(GunMod.BiggerArea),
                $"1: the launcher ({gun.TakesLine}): pierce greyed '{gun.WhyNot(GunMod.Pierce)}', bounce greyed '{gun.WhyNot(GunMod.Bounce)}'; spread, burst, bigger area fit");
            yield return ScreenStill("gun3/gun3_1_k_launcher_greyed", "GUN-3: the K screen on the launcher: pierce and bounce greyed, 'a bullet mod: the launcher takes explosive mods'");
            int rf0 = gun.Refused; gun.Heard.TryGetValue("rifle_empty", out int re0);
            bool inB = gun.SlotMod(GunMod.Bounce); string lineB = gun.LastLine; bool inP = gun.SlotMod(GunMod.Pierce); string lineP = gun.LastLine;
            gun.Heard.TryGetValue("rifle_empty", out int re1);
            Check(!inB && !inP && gun.Refused == rf0 + 2 && lineB.Contains("bullet mod") && gun.ModLine() == "- - - - - -" && re1 - re0 == 2,
                $"1: slotting them on the launcher is refused: '{lineB}' / '{lineP}'; slots '{gun.ModLine()}'; heard rifle_empty x{re1 - re0}");
            yield return Frames(2);
            yield return ScreenStill("gun3/gun3_1_k_launcher_refused", "GUN-3: bounce clicked on the launcher: refused, the line says why");
            yield return GateInput.Tap(Key.Digit3); yield return Frames(4);
            Check(gun.FrameNow == GunFrame.Axe && gun.Fits(GunMod.Pierce) && gun.Fits(GunMod.Bounce) && gun.Fits(GunMod.Burst) && !gun.Fits(GunMod.Spread), $"1: the axe ({gun.TakesLine}) keeps pierce, bounce, burst; spread '{gun.WhyNot(GunMod.Spread)}'");
            yield return GateInput.Tap(Key.Digit1); yield return GateInput.Tap(Key.K); yield return GateInput.Click();
            Check(!gun.PanelOpen && CursorGate.Locked && gun.FrameNow == GunFrame.Pistol, "1: K closes, the pistol back, the cursor locked");

            // ===== 2. one burst blast per enemy per pull: pistol spread + burst into the middle clump, the rule off then on =====
            gun.ClearMods(); gun.SlotMod(GunMod.Spread); gun.SlotMod(GunMod.Burst);
            var c1 = gun.ClumpAt[1];
            // a tight clump that stands still (one in the middle, six round it at 0.75 m): every pellet lands, the same pull lands the same way twice
            var tight = GunDummy.All.Where(d => !d.Rusher && Vector3.Distance(d.Home, c1) < 3f).Take(7).ToArray();
            for (int i = 0; i < tight.Length; i++) { var q = i == 0 ? c1 : c1 + Quaternion.Euler(0f, i * 60f, 0f) * Vector3.forward * 0.75f; q.y = o.Valley.Ground.SurfaceHeight(q.x, q.z); tight[i].PathM = 0f; tight[i].maxHp = 500f; tight[i].Rush(q); } // tough for the rule test: nobody falls, so each pull lands on all of them
            pl.Place(c1 - Vector3.forward * 9f + Vector3.up * 0.1f, 0f); yield return Seconds(4.5f);
            int[] maxB = new int[2], bodies = new int[2], landings = new int[2], spared = new int[2];
            for (int pass = 0; pass < 2; pass++)
            {
                gun.burstOncePerPull = pass == 1;
                yield return Seconds(4.5f);
                yield return GateInput.LookAt(cam, c1 + Vector3.up * 1.0f, 0.5f);
                foreach (var d in tight) d.Rush(d.Home); yield return Frames(4); // full hp, the same spots
                Debug.Log($"LOOPC GUN3 the clump before the pull: {tight.Count(d => !d.Down)} of {tight.Length} standing, hp [{string.Join(", ", tight.Select(d => d.Hp.ToString("0")))}]");
                int bl0 = gun.Blasts, sp0 = gun.BurstSpared, h0 = gun.Hits;
                GateInput.Mouse(true); yield return Frames(2);
                if (pass == 1) Shot("gun3/gun3_2_burst_once", pl.transform.position + Vector3.up * 3.2f + pl.transform.right * 3.5f, c1 + Vector3.up * 0.8f, "GUN-3: pistol spread + burst into a clump: a pop at every landing; each dummy takes one burst blast from this pull");
                GateInput.Mouse(false); yield return Frames(3);
                maxB[pass] = gun.BurstOnBody.Count == 0 ? 0 : gun.BurstOnBody.Values.Max(); bodies[pass] = gun.BurstOnBody.Count; landings[pass] = gun.Blasts - bl0; spared[pass] = gun.BurstSpared - sp0;
                Debug.Log($"LOOPC GUN3 burst pass rule {(pass == 1 ? "ON" : "OFF")}: {gun.Hits - h0} direct hits, {landings[pass]} pops, burst blasts on {bodies[pass]} bodies, most on one body {maxB[pass]}, passed over {spared[pass]}; per body [{string.Join(", ", gun.BurstOnBody.Values.OrderByDescending(v => v))}]");
            }
            Check(maxB[0] >= 2 && maxB[1] == 1 && spared[1] >= 1 && landings[0] >= 2 && landings[1] >= 2,
                $"2: rule 2: the same pull with the rule OFF puts up to {maxB[0]} burst blasts on one dummy; ON at most {maxB[1]} ({spared[1]} passed over), the chain still pops at every landing ({landings[0]} -> {landings[1]})");
            Heard(gun, "blast_small", "2");
            // the launcher: a shell with burst x2 (six second blasts in a ring) into the same clump
            yield return GateInput.Tap(Key.Digit2); gun.ClearMods(); gun.SlotMod(GunMod.Burst); gun.SlotMod(GunMod.Burst); yield return Seconds(4.5f);
            gun.GateFill(); gun.GateHeal(); foreach (var d in tight) d.Rush(d.Home); yield return Frames(4);
            yield return GateInput.LookAt(cam, c1 + Vector3.up * 0.5f, 0.5f);
            int se0 = gun.Seconds, lsp0 = gun.BurstSpared; yield return GateInput.Click(); yield return Seconds(2f);
            int lmax = gun.BurstOnBody.Count == 0 ? 0 : gun.BurstOnBody.Values.Max();
            foreach (var d in tight) d.maxHp = 20f;
            Check(gun.Seconds - se0 == 6 && lmax <= 1 && gun.BurstOnBody.Count >= 1, $"2: launcher + burst x2: {gun.Seconds - se0} second blasts, burst blasts on {gun.BurstOnBody.Count} dummies, at most {lmax} each ({gun.BurstSpared - lsp0} passed over)");

            // ===== 3. the plain axe: every body in its arc, 30 each =====
            yield return GateInput.Tap(Key.Digit3); gun.ClearMods();
            var P = new Vector3(-6f, 0f, -12f); P.y = o.Valley.Ground.SurfaceHeight(P.x, P.z);
            var three = GunDummy.All.Where(d => d.name.Contains("line 1")).Take(3).ToArray();
            float[] ang = { -22f, 0f, 22f };
            for (int i = 0; i < 3; i++) { var q = P + Quaternion.Euler(0f, ang[i], 0f) * Vector3.forward * (i == 1 ? 1.9f : 1.6f); q.y = o.Valley.Ground.SurfaceHeight(q.x, q.z); three[i].Home = q; three[i].PathM = 0f; }
            pl.Place(P + Vector3.up * 0.1f, 0f); yield return Seconds(4.5f);
            Check(three.All(d => !d.Down && Vector3.Distance(new Vector3(d.transform.position.x, 0f, d.transform.position.z), new Vector3(three[0].Home.x, 0f, three[0].Home.z)) < 3f), "3: three dummies stand in the arc in front of him");
            yield return GateInput.LookAt(cam, three[1].Centre, 3f);
            int sw0 = gun.Swings, k0 = GunDummy.Kills, hl0 = gun.HitLog.Count; gun.Heard.TryGetValue("axe_chop_wood", out int ch0);
            GateInput.Mouse(true); float ts = Time.time;
            while (gun.Swings == sw0 && Time.time - ts < 4f) yield return null;
            Shot("gun3/gun3_3_axe_arc", P + new Vector3(2.6f, 2.2f, -1.4f), P + Vector3.forward * 1.4f + Vector3.up * 0.9f, "GUN-3: one plain axe swing: every dummy in the arc takes it (the arc's fan shown when it takes more than one)");
            GateInput.Mouse(false); yield return Frames(20);
            var axeHits = gun.HitLog.Skip(hl0).ToList(); gun.Heard.TryGetValue("axe_chop_wood", out int ch1);
            Check(gun.Swings == sw0 + 1 && gun.ArcBodies == 3 && axeHits.Count == 3 && axeHits.All(x => Mathf.Abs(x - 30f) < 0.01f) && GunDummy.Kills - k0 == 3 && ch1 > ch0,
                $"3: one plain swing: {gun.ArcBodies} bodies in the arc, hits [{string.Join(", ", axeHits.Select(x => x.ToString("0")))}], {GunDummy.Kills - k0} down (20 hp each); heard axe_chop_wood x{ch1 - ch0}");
            yield return Seconds(1.5f);
            Shot("gun3/gun3_3_axe_after", P + new Vector3(0.4f, 1.65f, -1.6f), P + Vector3.forward * 1.6f + Vector3.up * 0.5f, "GUN-3: after the one swing: all three down");

            // ===== 4. bounce 55%: the pistol's jump =====
            yield return GateInput.Tap(Key.Digit1); gun.ClearMods(); gun.SlotMod(GunMod.Bounce);
            pl.Place(c1 - Vector3.forward * 9f + Vector3.up * 0.1f, 0f); yield return Seconds(4.5f);
            yield return GateInput.LookAt(cam, c1 + Vector3.up * 1.0f, 0.5f);
            int hb = gun.HitLog.Count, b0 = gun.Bounces; yield return GateInput.Click();
            var bh = gun.HitLog.Skip(hb).ToList();
            Check(gun.Bounces > b0 && bh.Any(x => Mathf.Abs(x - 5.5f) < 0.01f), $"4: bounce: hits [{string.Join(", ", bh.Select(x => x.ToString("0.0")))}] (10, the jump 55% = 5.5); line '{gun.EffectLine()}'");

            // ===== 5. the launcher's blast hurts him: half by default; the slider at 100% and 0 =====
            yield return GateInput.Tap(Key.Digit2); gun.ClearMods();
            var S = new Vector3(0f, 0f, -14f); pl.Place(S + Vector3.up * 0.3f, 180f); yield return Frames(6);
            float[] hurt = new float[3]; float[] xs = { 0.5f, 1f, 0f }; float shake = 0f; int gr0 = 0;
            for (int i = 0; i < 3; i++)
            {
                gun.selfX = xs[i]; gun.GateHeal(); gun.GateFill(); yield return Seconds(0.6f);
                yield return GateInput.LookAt(cam, pl.transform.position + pl.transform.forward * 2.5f, 1f);
                int sh0 = gun.SelfHurts; float hp0 = gun.Hp; if (i == 0) gun.Heard.TryGetValue("grunt_ledge", out gr0);
                yield return GateInput.Click(); float tb = Time.time;
                while (gun.SelfHurts == sh0 && Time.time - tb < 2f) yield return null;
                if (i == 0) { shake = gun.ShakeNow; yield return ScreenStill("gun3/gun3_5_own_blast_hurt", "GUN-3: a shell at his feet: the hot flash, the red edge, the view jolts; '-N (hp left)'"); }
                yield return Seconds(1.2f);
                hurt[i] = hp0 - gun.Hp + 0f; if (i == 0) Debug.Log($"LOOPC GUN3 own blast line '{gun.LastLine}'");
            }
            gun.Heard.TryGetValue("grunt_ledge", out int gr1);
            gun.selfX = 0.5f; gun.GateHeal();
            Check(hurt[0] > 1f && hurt[0] <= gun.blastDmg * 0.5f + 0.01f && shake > 0.05f && gr1 > gr0,
                $"5: the launcher's own blast at 2.5 m: -{hurt[0]:0.0} hp (at most half of {gun.blastDmg:0}); seen the flash, the red edge, the jolt ({shake:0.00}); heard his grunt (grunt_ledge x{gr1 - gr0})");
            Check(hurt[1] > hurt[0] * 1.3f && hurt[2] < 0.01f, $"5: the slider: 100% -> -{hurt[1]:0.0}, 0% -> -{hurt[2]:0.0} (half -> -{hurt[0]:0.0}; each shell lands a little apart, less to the edge)");
            Heard(gun, "grunt_ledge", "5");
            Debug.Log($"LOOPC GUN heard stand-ins: {(gun.HeardStandIn.Count == 0 ? "none" : string.Join(", ", gun.HeardStandIn))}");
            Done();
        }
    }
}
