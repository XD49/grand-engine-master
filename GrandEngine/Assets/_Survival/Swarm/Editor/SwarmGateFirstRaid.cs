using System.Collections;
using System.IO;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.FireScene;
using GE.Survival.Loop.EditorTools;
using GE.Survival.Loop.GunPlay;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Swarm.EditorTools
{
    // FIRST-RAID-1 probe (WINDOWED, the siege scene with the first raid on):
    //   Unity -projectPath . -executeMethod GE.Survival.Swarm.EditorTools.SwarmGate.FirstRaidProbe -logFile <log>
    // Every action of the rifle loop, and what answers it (seen = the counters and effects that ran, heard = the sound ids played,
    // with "stand-in" where the clip is missing). Stills from his own camera to reports/swarm/firstraid.
    public static partial class SwarmGate
    {
        static string FrDir => Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/swarm/firstraid"));
        public static void FirstRaidProbe()
        {
            EditorSceneManager.OpenScene(SiegeScene);
            running = true; fails.Clear(); jobs.Clear(); jobs.Push(RunFirstRaid()); t0 = EditorApplication.timeSinceStartup; Directory.CreateDirectory(FrDir);
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static IEnumerator FrShot(string name)
        {
            yield return null; ScreenCapture.CaptureScreenshot(Path.Combine(FrDir, name + ".png")); yield return null; yield return null; Log($"still firstraid/{name}.png");
        }
        // FIRST-RAID-1b: where the rifle, its muzzle and the hand are (side stills, close), and what else hangs at the hand
        public static void FirstRaidLook()
        {
            EditorSceneManager.OpenScene(SiegeScene);
            running = true; fails.Clear(); jobs.Clear(); jobs.Push(RunLook()); t0 = EditorApplication.timeSinceStartup; Directory.CreateDirectory(FrDir);
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static IEnumerator FrShotAt(string name, Camera cam, FollowCamera fc, Vector3 at, Vector3 look)
        {
            fc.enabled = false; cam.transform.position = at; cam.transform.LookAt(look); yield return null;
            ScreenCapture.CaptureScreenshot(Path.Combine(FrDir, name + ".png")); yield return null; yield return null; fc.enabled = true; Log($"still firstraid/{name}.png");
        }
        static string V(Vector3 v) => $"({v.x:0.00}, {v.y:0.00}, {v.z:0.00})";
        static IEnumerator RunLook()
        {
            float t = Time.time; SwarmRig rig = null; LoopGun gun = null;
            while ((rig = R) == null || rig.Host == null || !rig.Host.Ready || (gun = Object.FindAnyObjectByType<LoopGun>()) == null || !gun.Ready || Time.time - t < 4f)
            { if (Time.time - t > 120f) { Check(false, "0: never ready"); yield break; } yield return null; }
            var host = rig.Host; var pl = host.Player; var fc = host.Camera; var cam = fc.GetComponent<Camera>();
            holdCold = true; holdHealth = true; GateInput.Begin(); yield return Frames(2); yield return GateInput.Click(); yield return Frames(10);
            var me = pl.transform.position; var fwd = Vector3.ProjectOnPlane(fc.transform.forward, Vector3.up).normalized; var right = Vector3.Cross(Vector3.up, fwd);
            yield return GateInput.LookAt(fc, me + fwd * 15f + Vector3.up * 1.2f, 1f); yield return Frames(10);
            var g = gun.Held; var mz = g ? g.Find("muzzle") : null; var hb = gun.HandBone;
            Log($"LOOK frame {gun.FrameNow}, in hand {gun.InHand}, player {V(pl.transform.position)}; hand {(hb ? V(hb.position - pl.transform.position) : "none")}; rifle {(g ? V(g.position - pl.transform.position) + " fwd " + V(g.forward) + " active " + g.gameObject.activeInHierarchy + " scale " + V(g.lossyScale) : "none")}; muzzle {(mz ? V(mz.position - pl.transform.position) : "none")}; cam fwd {V(fc.transform.forward)}");
            if (hb) foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None)) if (r.enabled && r.gameObject.activeInHierarchy && Vector3.Distance(r.bounds.center, hb.position) < 0.45f) Log($"LOOK near the hand: '{r.name}' (parent '{(r.transform.parent ? r.transform.parent.name : "")}') at {V(r.bounds.center - pl.transform.position)}, size {V(r.bounds.size)}");
            var c = me + Vector3.up * 1.3f;
            LoopGun.GateHold = true; yield return Seconds(0.2f);
            yield return FrShotAt("look_side_firing", cam, fc, c + right * 2.2f + fwd * 0.4f, c + fwd * 0.3f);
            yield return FrShotAt("look_top_firing", cam, fc, c + Vector3.up * 2f - fwd * 0.3f + right * 0.2f, c + fwd * 0.4f);
            mz = gun.Held ? gun.Held.Find("muzzle") : null; Log($"LOOK firing: muzzle {(mz ? V(mz.position - pl.transform.position) : "none")}, rifle fwd {(gun.Held ? V(gun.Held.forward) : "")}");
            LoopGun.GateHold = false; yield return Seconds(0.3f);
        }
        static string HeardOf(LoopGun g, params string[] ids) => string.Join(", ", ids.Select(i => $"{i} x{(g.Heard.TryGetValue(i, out int n) ? n : 0)}{(g.HeardStandIn.Contains(i) ? " (stand-in)" : "")}"));

        static IEnumerator RunFirstRaid()
        {
            float t = Time.time; SwarmRig rig = null; LoopGun gun = null;
            while ((rig = R) == null || rig.Host == null || !rig.Host.Ready || (gun = Object.FindAnyObjectByType<LoopGun>()) == null || !gun.Ready || SwarmSleeper.All.Count == 0 || Time.time - t < 4f)
            { if (Time.time - t > 120f) { Check(false, "0: the siege scene never got ready"); yield break; } yield return null; }
            var host = rig.Host; var pl = host.Player; var fc = host.Camera; var life = rig.GetComponent<SwarmLife>(); var cb = Object.FindAnyObjectByType<ColdBody>();
            holdCold = true; holdHealth = true;
            GateInput.Begin(); yield return Frames(2); yield return GateInput.Click(); yield return Frames(4);
            var S = SwarmSleeper.All[0].settings;
            Check(FirstRaid.I != null && FirstRaid.I.On && LoopGun.RifleOnly && gun.FrameNow == GunFrame.Rifle && rig.settings.hp == 20f && S.maxAlive == 40 && S.breakersMax == 1 && S.thawS == 120f && life.settings.huntTickets == 12 && life.settings.biteTickets == 3,
                $"FR0: first raid on: rifle in the hands {gun.FrameNow}, health {rig.settings.hp:0}, most alive {S.maxAlive}, breakers {S.breakersMax} from thaw {S.breakerFrom:0.00}, thaw {S.thawS:0} s, hunt {life.settings.huntTickets} / bite {life.settings.biteTickets}; rifle {gun.InMag} + {gun.RifleMags} spare (max {gun.rifleSpareMax})");
            yield return GateInput.Tap(Key.Digit1); yield return GateInput.Tap(Key.Digit3); yield return GateInput.Tap(Key.K); yield return Frames(3);
            Check(gun.FrameNow == GunFrame.Rifle && !gun.PanelOpen, $"FR0: keys 1, 3 and K do nothing in the first raid: frame {gun.FrameNow}, the mods panel {(gun.PanelOpen ? "open" : "shut")}");
            var me = pl.transform.position; var fwd = Vector3.ProjectOnPlane(fc.transform.forward, Vector3.up).normalized;

            // 1. fire into the snow: flash, kick, a casing a round, a white puff and a soft thud where it lands
            var snowAt = me + fwd * 9f; snowAt.y = host.Ground.SurfaceHeight(snowAt.x, snowAt.z);
            yield return GateInput.LookAt(fc, snowAt, 1f);
            int sh0 = gun.RifleShots, ca0 = gun.Casings, ms0 = gun.MissSnow; float kick = 0f; bool flashSeen = false;
            LoopGun.GateHold = true; float tf = Time.time; bool shot1 = false;
            while (Time.time - tf < 0.6f) { kick = Mathf.Max(kick, gun.KickNow); if (gun.transform.GetComponentsInChildren<Light>(true).Any(l => l.gameObject.activeInHierarchy && l.name != "blast light")) flashSeen = true; if (!shot1 && Time.time - tf > 0.25f) { shot1 = true; yield return FrShot("fr_1_fire_into_snow"); } yield return null; }
            LoopGun.GateHold = false; yield return Seconds(0.6f);
            Check(gun.RifleShots > sh0 && gun.Casings - ca0 == gun.RifleShots - sh0 && gun.MissSnow > ms0 && kick > 0f,
                $"FR1: fire into snow: rounds {gun.RifleShots - sh0}, casings {gun.Casings - ca0}, snow puffs {gun.MissSnow - ms0}, view kick up to {kick:0.00}, muzzle flash light seen {flashSeen}; heard {HeardOf(gun, "rifle_auto_loop", "rifle_auto_shot", "rifle_auto_tail", "rifle_shot_heavy", "bullet_snow", "casing_snow", "casing_hard")} (casing sounds {gun.CaseSounds})");
            yield return FrShot("fr_1b_casings_in_snow");

            // 2. a wood post and a rock: chips and a knock, sparks and a ping
            var postAt = me + Quaternion.Euler(0f, -25f, 0f) * fwd * 7f; postAt.y = host.Ground.SurfaceHeight(postAt.x, postAt.z);
            var post = GameObject.CreatePrimitive(PrimitiveType.Cube); post.name = "wood post (probe)"; post.transform.position = postAt + Vector3.up * 0.8f; post.transform.localScale = new Vector3(0.3f, 1.6f, 0.3f);
            var rockAt = me + Quaternion.Euler(0f, 25f, 0f) * fwd * 7f; rockAt.y = host.Ground.SurfaceHeight(rockAt.x, rockAt.z);
            var rock = GameObject.CreatePrimitive(PrimitiveType.Cube); rock.name = "rock (probe)"; rock.transform.position = rockAt + Vector3.up * 0.6f; rock.transform.localScale = new Vector3(1f, 1.2f, 1f); rock.transform.rotation = Quaternion.Euler(0f, 0f, 30f);
            Physics.SyncTransforms(); yield return Frames(2);
            int mw0 = gun.MissWood, mh0 = gun.MissHard;
            yield return GateInput.LookAt(fc, post.transform.position, 0.6f); LoopGun.GateHold = true; yield return Seconds(0.25f); yield return FrShot("fr_2_wood_chips"); yield return Seconds(0.1f); LoopGun.GateHold = false; yield return Seconds(0.3f);
            yield return GateInput.LookAt(fc, rock.transform.position, 0.6f); LoopGun.GateHold = true; yield return Seconds(0.25f); yield return FrShot("fr_2b_rock_sparks"); yield return Seconds(0.1f); LoopGun.GateHold = false; yield return Seconds(0.3f);
            Check(gun.MissWood > mw0 && gun.MissHard > mh0, $"FR2: misses: wood {gun.MissWood - mw0} (brown chips), hard {gun.MissHard - mh0} (sparks); heard {HeardOf(gun, "bullet_wood", "bullet_hit_metal")}");
            Object.Destroy(post); Object.Destroy(rock); yield return Frames(2);

            // 3. empty: the dry click; then the reload start and end
            int spare = gun.HandOverRifle(); gun.GateEmpty(); int dc0 = gun.DryClicks; yield return Frames(2);
            LoopGun.GateHold = true; yield return Seconds(0.3f); LoopGun.GateHold = false; yield return Frames(3);
            bool dry = gun.DryClicks > dc0; string dryLine = gun.LastLine;
            gun.TopUpRifle(Mathf.Max(spare, 6)); yield return Frames(2); if (!gun.Reloading) { LoopGun.GateReload = true; yield return Frames(2); }
            bool started = gun.Reloading; float rt = Time.time; while (gun.Reloading && Time.time - rt < 5f) yield return null; float took = Time.time - rt;
            Check(dry && started && !gun.Reloading && gun.InMag == gun.rifleMag, $"FR3: empty click {gun.DryClicks - dc0} ('{dryLine}'); reload started {started}, ended after {took:0.0} s (slider {gun.rifleReloadS:0.0}), {gun.InMag} in the magazine; heard {HeardOf(gun, "rifle_empty", "rifle_reload", "reload_end")}");

            // 4. hit and kill: a clump of 8 comes at him; hold on the nearest
            var play = Object.FindAnyObjectByType<SwarmPlay>(); int k0 = rig.Kills, f0 = rig.Flinches, h0 = gun.Hits, s0 = gun.RifleShots;
            var from = me + fwd * 22f; from.y = host.Ground.SurfaceHeight(from.x, from.z); rig.SpawnGroup(from, me - from, 8, SwarmRig.Shape.Clump); yield return Seconds(1.5f);
            bool sk = false, sb = false; float tk = Time.time; int bites0 = life.Bites; float joltAtBite = -1f; int bitesSeen = life.Bites;
            while (Time.time - tk < 25f && (rig.Kills - k0 < 6 || life.Bites == bites0))
            {
                me = pl.transform.position; int best = -1; float bd = 40f;
                for (int k = 0; k < rig.Count; k++) { if (!rig.IsAlive(k)) continue; float d = Vector3.Distance(rig.Pos[k], me); if (d < bd) { bd = d; best = k; } }
                // let them reach him once for the bite (hold fire under 3 m until one bite lands), then shoot again
                bool letBite = life.Bites == bites0 && rig.Kills - k0 >= 3;
                if (best >= 0 && !letBite) { var tg = rig.Pos[best] + Vector3.up * (rig.settings.bellyM + rig.settings.bodyM.z * 0.5f); fc.transform.rotation = Quaternion.LookRotation(tg - fc.transform.position); yield return GateInput.LookAt(fc, tg, 2f, 4); LoopGun.GateHold = true; }
                else LoopGun.GateHold = false;
                if (!sk && rig.Kills - k0 >= 1 && rig.Flinches > f0) { sk = true; yield return FrShot("fr_4_hits_and_a_kill"); }
                if (life.Bites != bitesSeen) { bitesSeen = life.Bites; joltAtBite = Mathf.Max(joltAtBite, gun.ShakeNow); if (!sb) { sb = true; yield return FrShot("fr_5_bitten"); } }
                yield return null;
            }
            LoopGun.GateHold = false;
            int fired = gun.RifleShots - s0, kills = rig.Kills - k0;
            Check(kills >= 3 && rig.Flinches > f0, $"FR4: hits {gun.Hits - h0} (flinches {rig.Flinches - f0}, flinch knocks {rig.FlinchSounds}), kills {kills} for {fired} rounds ({(kills > 0 ? fired / (float)kills : 0f):0.0} a kill; health 20 = two hits); corpses fall and roll, debris; heard {HeardOf(gun, "bullet_hit_metal")} + machine_die on each kill (the swarm's own)");
            Check(life.Bites > bites0 && joltAtBite > 0f, $"FR5: bitten {life.Bites - bites0} times: the view jolts ({joltAtBite:0.00}), the red edge; heard bite (Sound SND-RAID-1)");
            rig.Clear(); yield return Frames(3);

            // 5. the breaker: wind-up (the vent glows, breaker_windup), the charge and the crash
            KnockDown.Heard.Clear(); me = pl.transform.position; fwd = Vector3.ProjectOnPlane(fc.transform.forward, Vector3.up).normalized;
            var bAt = me + fwd * Mathf.Max(6f, life.settings.reachM - 2f); /* inside the reach: it hunts him */ bAt.y = host.Ground.SurfaceHeight(bAt.x, bAt.z); var br = SwarmBreaker.Make(bAt, me - bAt);
            bool sw = false; float tb = Time.time, wu0 = -1f; int cr0 = br.Crashes;
            while (Time.time - tb < 30f && br && br.Crashes == cr0 && br.Now != SwarmBreaker.State.Dead)
            {
                yield return GateInput.LookAt(fc, br.transform.position + Vector3.up * 1.2f, 3f, 3);
                if (br.Now == SwarmBreaker.State.WindUp && wu0 < 0f) wu0 = Time.time;
                if (!sw && br.Now == SwarmBreaker.State.WindUp && Time.time - wu0 > 0.45f) { sw = true; Log($"breaker glow at the still {br.Glow:0.00}, {Vector3.Distance(br.transform.position, pl.transform.position):0.0} m from him"); yield return FrShot("fr_6_breaker_wind_up"); }
                yield return null;
            }
            Check(br && br.WindT > 0f, $"FR6: breaker: wound up {(br ? br.WindT > 0f : false)}, crashes {(br ? br.Crashes - cr0 : 0)} ('{(br ? br.LastCrash : "")}' on '{(br ? br.LastCrashOn : "")}'), state {(br ? br.Now.ToString() : "gone")}; heard breaker_windup, breaker_step, breaker_crash (its own clips); his knock-down [{string.Join(", ", KnockDown.Heard.Distinct())}]");
            if (br) Object.Destroy(br.gameObject); rig.Clear(); yield return Frames(3);

            // 6. the sleeper: a pulse, the wave it sends, the thaw done
            var A = SwarmSleeper.All.FirstOrDefault(s => s.name.StartsWith("sleeper A")) ?? SwarmSleeper.All[0];
            A.GateLit = 1; A.GateFaceC = 80f; int p0 = A.Pulses, sp0 = A.Spawned; float tp = Time.time; bool sv = false;
            while (Time.time - tp < 60f && (A.Pulses == p0 || A.Spawned == sp0)) yield return null;
            Check(A.Pulses > p0 && A.Spawned > sp0, $"FR7: a pulse after {Time.time - tp:0.0} s (knock + whine, the core flash); the wave {A.Spawned - sp0} bodies, {Vector3.Distance(A.FireSpot, pl.transform.position):0} m from him: the legs bed rises as they come");
            { float tw = Time.time; while (Time.time - tw < 12f && !sv) { if (rig.Alive > 0) { int n = 0; for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k) && Vector3.Distance(rig.Pos[k], pl.transform.position) < 30f) n++; if (n >= 3) { sv = true; var c = Vector3.zero; int m = 0; for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k)) { c += rig.Pos[k]; m++; } yield return GateInput.LookAt(fc, c / m + Vector3.up, 3f); yield return FrShot("fr_7_wave_arriving"); } } yield return null; } }
            A.GateSetThaw(0.99f); float tt = Time.time; while (!A.Thawed && Time.time - tt < 20f) yield return null;
            yield return GateInput.LookAt(fc, A.transform.position + Vector3.up * 1.2f, 3f); yield return FrShot("fr_8_thaw_done");
            Check(A.Thawed, $"FR8: the thaw done after {Time.time - tt:0.0} s (ice_crack_big + knock, the ice off the core)");
            A.GateLit = -1; A.GateFaceC = -1f;
            Log($"FR stand-ins (no clip of their own yet): [{string.Join(", ", gun.HeardStandIn)}]");
        }
    }
}
