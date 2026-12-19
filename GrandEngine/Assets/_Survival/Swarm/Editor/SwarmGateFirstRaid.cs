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
        // PULSE-1b (Lead 12-20): a still from a second camera; the play camera (and so his aim, the rifle pose) stays where it was
        static IEnumerator FrShotSide(string name, Camera cam, Vector3 at, Vector3 look)
        {
            yield return null; var go = new GameObject("still camera"); var c2 = go.AddComponent<Camera>(); c2.CopyFrom(cam); c2.enabled = false;
            go.transform.SetPositionAndRotation(at, Quaternion.LookRotation(look - at, Vector3.up));
            int W = Mathf.Max(640, Screen.width), H = Mathf.Max(360, Screen.height); var rt = RenderTexture.GetTemporary(W, H, 24); c2.targetTexture = rt; c2.Render();
            var was = RenderTexture.active; RenderTexture.active = rt; var tex = new Texture2D(W, H, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, W, H), 0, 0); tex.Apply(); RenderTexture.active = was;
            File.WriteAllBytes(Path.Combine(FrDir, name + ".png"), tex.EncodeToPNG()); c2.targetTexture = null; RenderTexture.ReleaseTemporary(rt); Object.Destroy(tex); Object.Destroy(go);
            Log($"still firstraid/{name}.png (second camera; his aim kept downrange)"); yield return null;
        }
        static float RigUp() => SwarmRig.ThrowFlightS + SwarmSleeper.All[0].settings.blastDownS + 0.4f;
        // PULSE-1: the bot siege with the last pulse blast switched off (the same gate, the switch off for this run)
        public static void SiegeGateBlastOff() { SwarmSleeper.GateBlastOff = true; GE.Survival.Loop.EditorTools.LoopTools.SiegeGate(); }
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
            { var mq = Object.FindAnyObjectByType<GE.Survival.FireScene.ColdMannequin>(); var an = Object.FindAnyObjectByType<GE.Survival.Anim.AnimRig>(); Log($"LOOK body: '{(mq ? mq.body : "no mannequin")}' (empty = AnimSettings.defaultBody '{(an && an.Settings ? an.Settings.defaultBody : "?")}'), drawn {(an ? an.name : "?")}"); }
            yield return FrShotSide("look_rifle_held_3q", cam, c + fwd * 2.6f + right * 1.8f + Vector3.up * 0.2f, c - Vector3.up * 0.3f);
            LoopGun.GateHold = true; yield return Seconds(0.2f);
            yield return FrShotSide("look_side_firing", cam, c + right * 2.2f + fwd * 0.4f, c + fwd * 0.3f);
            yield return FrShotSide("look_top_firing", cam, c + Vector3.up * 2f - fwd * 0.3f + right * 0.2f, c + fwd * 0.4f);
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

            // 9. BOX-1: the ammo box comes full and refills his spares a magazine a beat while he stands by it; empty gives nothing
            var g = Object.FindAnyObjectByType<GE.Survival.Loop.Grid.GridBuild>();
            if (!g) { Check(false, "FR9: no GridBuild in the scene"); yield break; }
            var side = Vector3.Cross(Vector3.up, fwd).normalized; var home = pl.transform.position;
            var slab = g.SetSlab(home + side * 7f, Quaternion.LookRotation(fwd).eulerAngles.y, 4f); yield return Frames(3);
            GE.Survival.Loop.Grid.GridBuild.Cell Near(Vector2Int k0) { GE.Survival.Loop.Grid.GridBuild.Cell best = null; float bd = 99f; foreach (var c in slab.Cells.Values) if (c.Valid && c.Box == null) { float d = (c.K - k0).magnitude; if (d < bd) { bd = d; best = c; } } return best; }
            int max = gun.rifleSpareMax; gun.HandOverRifle(); int beats0 = g.BoxBeats;
            var b1 = g.SetBox(slab, Near(new Vector2Int(-2, 0))); int held1 = b1.Rifle; string setLine = g.LastLine;
            Check(held1 == g.boxFullMags && g.boxFullMags == 10, $"FR9: a placed ammo box holds {held1} rifle magazines (slider {g.boxFullMags}); '{setLine}'");
            Vector3 By(GE.Survival.Loop.Grid.GridBuild.AmmoBox b) { var d = home - b.Root.position; d.y = 0f; return b.Root.position + d.normalized * 0.8f; }
            var rises = new System.Collections.Generic.List<float>(); int last = gun.RifleMags; bool shot9 = false;
            pl.Teleport(By(b1), Quaternion.LookRotation(b1.Root.position - By(b1)).eulerAngles.y); float t9 = Time.time;
            while (Time.time - t9 < 10f && b1.Rifle > 0) { if (gun.RifleMags != last) { if (gun.RifleMags - last != 1) rises.Add(-1f); else rises.Add(Time.time); last = gun.RifleMags; } if (!shot9 && b1.Rifle == 6) { shot9 = true; yield return FrShotAt("fr_9_ammo_box_refill", fc.GetComponent<Camera>(), fc, b1.Root.position - b1.Root.forward * 1.3f + b1.Root.right * 0.35f + Vector3.up * 1.15f, b1.Root.position + Vector3.up * 0.45f); } yield return null; }
            yield return Seconds(0.6f); if (gun.RifleMags != last) { rises.Add(gun.RifleMags - last == 1 ? Time.time : -1f); last = gun.RifleMags; }
            float gapMin = 99f, gapMax = 0f; for (int i = 1; i < rises.Count; i++) { float d = rises[i] - rises[i - 1]; gapMin = Mathf.Min(gapMin, d); gapMax = Mathf.Max(gapMax, d); }
            Check(!rises.Contains(-1f) && rises.Count == held1 && b1.Rifle == 0 && gun.RifleMags == held1 && gapMin > g.boxBeatS * 0.6f,
                $"FR9: by the box with 0 of {max}: the spares rose one by one {rises.Count} times ({gapMin:0.00}-{gapMax:0.00} s apart, beat {g.boxBeatS:0.00}) to {gun.RifleMags}; the box ends at {b1.Rifle}, its stack shows {b1.Shown.Count(m => m.activeSelf)}; heard reload_end x{g.BoxBeats - beats0}; '{g.LastLine}'");
            var b2 = g.SetBox(slab, Near(new Vector2Int(2, 0))); yield return Frames(4); /* the stack shows the stock (BoxesTick) */
            yield return FrShotAt("fr_9b_ammo_box_full", fc.GetComponent<Camera>(), fc, b2.Root.position - b2.Root.forward * 1.3f + b2.Root.right * 0.35f + Vector3.up * 1.15f, b2.Root.position + Vector3.up * 0.45f);
            pl.Teleport(By(b2), Quaternion.LookRotation(b2.Root.position - By(b2)).eulerAngles.y); t9 = Time.time;
            while (Time.time - t9 < 6f && gun.RifleMags < max) yield return null; yield return Seconds(1f);
            Check(gun.RifleMags == max && b2.Rifle == 10 - (max - held1), $"FR9: a second box: the spares topped up to the most {gun.RifleMags} of {max} and stopped; the box ends at {b2.Rifle} (10 - {max - held1})");
            gun.HandOverRifle(); pl.Teleport(home, Quaternion.LookRotation(fwd).eulerAngles.y); yield return Seconds(0.5f); int dry0 = g.BoxDryClicks;
            pl.Teleport(By(b1), Quaternion.LookRotation(b1.Root.position - By(b1)).eulerAngles.y); yield return Seconds(2f);
            Check(gun.RifleMags == 0 && g.BoxDryClicks == dry0 + 1, $"FR9: an empty box gives nothing: spares {gun.RifleMags} after 2 s by it, its stack shows {b1.Shown.Count(m => m.activeSelf)}; dry clicks on stepping up {g.BoxDryClicks - dry0} (rifle_empty); '{g.LastLine}'");
            // 10. BOX-1b: his run (Shift) with the shared settings (director 12-20: walk x1.45): the speed reached and the planted feet's slide (the anim rig's meter)
            {
                var ar = Object.FindAnyObjectByType<GE.Survival.Anim.AnimRig>(); var mv = pl.GetComponent<GE.Survival.Move.MoveBody>();
                pl.Teleport(home, Quaternion.LookRotation(-side).eulerAngles.y); yield return Seconds(0.6f); yield return GateInput.LookAt(fc, home - side * 20f + Vector3.up * 1.5f, 0.5f);
                var res = new System.Collections.Generic.List<string>(); var vs = new System.Collections.Generic.List<float>();
                {
                    pl.Teleport(home, Quaternion.LookRotation(-side).eulerAngles.y); yield return Seconds(0.5f);
                    GateInput.Hold(Key.W, true); GateInput.Hold(Key.LeftShift, true); yield return Seconds(0.8f); if (ar != null && ar.Meter != null) ar.Meter.Reset();
                    float vSum = 0f; int vn = 0; float tr = Time.time; var q0 = pl.transform.position;
                    while (Time.time - tr < 2f) { var q1 = pl.transform.position; if (Time.deltaTime > 0f) { vSum += Vector3.ProjectOnPlane(q1 - q0, Vector3.up).magnitude / Time.deltaTime; vn++; } q0 = q1; yield return null; }
                    GateInput.Hold(Key.W, false); GateInput.Hold(Key.LeftShift, false); yield return Seconds(0.6f);
                    float mean = vn > 0 ? vSum / vn : 0f; vs.Add(mean); float mul = mv && mv.Settings && mv.Settings.climb != null ? mv.Settings.climb.walkSpeedMul : 1f;
                    res.Add($"set {(mv && mv.Spec != null ? mv.Spec.sprintSpeed * mul : 0f):0.00} (run {(mv && mv.Spec != null ? mv.Spec.sprintSpeed : 0f):0.00} x {mul:0.00}): ran {mean:0.00} m/s mean{(mv ? $" (snow x{mv.SnowShare:0.00})" : "")}, feet slide {(ar != null && ar.Meter != null ? $"{ar.Meter.MeanSlide:0.000} mean / {ar.Meter.SlideMax:0.000} max m a frame over {ar.Meter.ContactFrames} planted frames, forward {ar.Meter.MeanSlideForward:+0.000;-0.000}" : "(no anim rig)")}");
                }
                pl.Teleport(home, Quaternion.LookRotation(fwd).eulerAngles.y); yield return Seconds(0.3f);
                Check(vs.Count == 1 && vs[0] > 2f, $"FR10: his run (the shared settings): {string.Join(" | ", res)}; the bodies walk {rig.settings.speedMs.x:0.00}-{rig.settings.speedMs.y:0.00} (his walk {rig.WalkMs:0.00} x the share)");
            }
            // 11. PULSE-1 (director 12-20): the thaw's last pulse is a blast: inside the kill ring they die, in the push ring they are thrown
            //     back and downed, past it nothing; the breaker is thrown and downed, not killed; he stands inside and is not hurt.
            //     Then the same with the switch off: nothing happens (as before)
            {
                var c11 = A.transform.position; c11.y = host.Ground.SurfaceHeight(c11.x, c11.z); var dP = Vector3.ProjectOnPlane(home - c11, Vector3.up); dP = dP.sqrMagnitude > 1f ? dP.normalized : -fwd;
                var dS = Vector3.Cross(Vector3.up, dP).normalized; var cam11 = fc.GetComponent<Camera>();
                var inner = new System.Collections.Generic.List<int>(); var ring = new System.Collections.Generic.List<int>(); var outer = new System.Collections.Generic.List<int>(); SwarmBreaker br11 = null;
                Vector3 G(Vector3 q) { q.y = host.Ground.SurfaceHeight(q.x, q.z); return q; }
                float D(Vector3 q) { var d = q - c11; d.y = 0f; return d.magnitude; }
                void Lay()
                {
                    rig.Clear(); inner.Clear(); ring.Clear(); outer.Clear(); foreach (var b in SwarmBreaker.All.ToArray()) if (b) Object.Destroy(b.gameObject);
                    for (int i = 0; i < 4; i++) { var q = G(c11 - dP * 5f + dS * (i - 1.5f) * 1.2f); int k = rig.Spawn(q, 0f); if (k >= 0) inner.Add(k); }
                    for (int i = 0; i < 6; i++) { var q = G(c11 + Quaternion.Euler(0f, 60f * i + 30f, 0f) * dP * 12f); int k = rig.Spawn(q, 0f); if (k >= 0) ring.Add(k); }
                    for (int i = 0; i < 3; i++) { var q = G(c11 + dS * 24f + dP * (i - 1) * 2f); int k = rig.Spawn(q, 0f); if (k >= 0) outer.Add(k); }
                    var bq = G(c11 - dS * 11f); br11 = SwarmBreaker.Make(bq, c11 - bq);
                }
                A.Refreeze(); A.GateLit = 0; A.GateFaceC = -1f; S.lastBlast = true;
                pl.Teleport(G(c11 + dP * 3f), Quaternion.LookRotation(-dP).eulerAngles.y); yield return Seconds(0.5f);
                Lay(); yield return Frames(2);
                var camAt = c11 + dP * 30f + dS * 8f + Vector3.up * 15f;
                yield return FrShotAt("fr_11a_blast_before", cam11, fc, camAt, c11);
                var before = new System.Collections.Generic.Dictionary<int, float>(); foreach (var k in ring) before[k] = D(rig.Pos[k]); var bp0 = br11.transform.position;
                int innerIn = inner.Count(k => rig.IsAlive(k) && D(rig.Pos[k]) < S.blastKillM); var inRing = ring.Where(k => rig.IsAlive(k) && D(rig.Pos[k]) >= S.blastKillM && D(rig.Pos[k]) < S.blastPushM).ToList(); int ringIn = inRing.Count;
                Log($"FR11 laid: inner at {string.Join(", ", inner.Select(k => D(rig.Pos[k]).ToString("0.0")))} m; ring at {string.Join(", ", ring.Select(k => D(rig.Pos[k]).ToString("0.0")))} m; outer at {string.Join(", ", outer.Select(k => D(rig.Pos[k]).ToString("0.0")))} m");
                float hp0 = cb ? cb.Health : 0f; bool hh = holdHealth; holdHealth = false; int thrown0 = rig.Thrown;
                A.GateThaw(); float tb11 = Time.time; yield return Frames(2); float shake = gun.ShakeNow;
                while (Time.time - tb11 < 0.3f) yield return null;
                yield return FrShotAt("fr_11b_blast_frame", cam11, fc, camAt, c11);
                while (Time.time - tb11 < 1.0f) yield return null;
                int downedAt1 = inRing.Count(k => rig.IsAlive(k) && rig.Downed(k)); var brState1 = br11 ? br11.Now : SwarmBreaker.State.Dead;
                var gains = inRing.Where(k => rig.IsAlive(k)).Select(k => D(rig.Pos[k]) - before[k]).ToList(); float brMoved = br11 ? Vector3.Distance(Vector3.ProjectOnPlane(br11.transform.position - bp0, Vector3.up), Vector3.zero) : 0f;
                while (Time.time - tb11 < 2.0f) yield return null;
                yield return FrShotAt("fr_11c_blast_2s_after", cam11, fc, camAt, c11);
                while (Time.time - tb11 < RigUp()) yield return null;
                int downedLate = ring.Count(k => rig.IsAlive(k) && rig.Downed(k)); float hp1 = cb ? cb.Health : 0f; holdHealth = hh;
                Check(A.BlastKilled == innerIn && innerIn == inner.Count && inner.All(k => !rig.IsAlive(k)) && outer.All(k => rig.IsAlive(k) && !rig.Downed(k)),
                    $"FR11: the blast killed {A.BlastKilled} of {inner.Count} bodies within {S.blastKillM:0} m; the {outer.Count} past {S.blastPushM:0} m untouched {outer.Count(k => rig.IsAlive(k))}");
                Check(A.BlastThrown == ringIn && ringIn >= ring.Count - 1 && rig.Thrown - thrown0 == ringIn && gains.Count == ringIn && gains.Min() > S.blastThrowM * 0.6f && downedAt1 == ringIn && downedLate == 0,
                    $"FR11: thrown {A.BlastThrown} of the {ringIn} in the push ring at the thaw ({ring.Count} laid): they landed {gains.Min():0.0}-{gains.Max():0.0} m further out (throw {S.blastThrowM:0}), down at 1 s {downedAt1}, still down at {RigUp():0.0} s {downedLate}");
                Check(br11 && br11.Blasted == 1 && br11.Now != SwarmBreaker.State.Dead && brState1 == SwarmBreaker.State.Stunned && brMoved > S.blastThrowM * 0.6f,
                    $"FR11: the breaker thrown {brMoved:0.0} m and downed ({brState1} at 1 s), alive {(br11 ? br11.Now.ToString() : "gone")}");
                Check(hp1 >= hp0 - 0.01f && shake > 0.3f, $"FR11: he stood {D(pl.transform.position):0.0} m from the core: health {hp0:0} -> {hp1:0} (not hurt), the view shook {shake:0.00}; heard core_blast_boom (clip {(Resources.Load<AudioClip>("Sfx/core_blast_boom") ? "in" : "MISSING")}, alt {(Resources.Load<AudioClip>("Sfx/core_blast_boom_alt") ? "in" : "MISSING")}), body_thrown_land x{(Resources.Load<AudioClip>("Sfx/body_thrown_land_01") ? 4 : 0)}, breaker_thrown_land x{(Resources.Load<AudioClip>("Sfx/breaker_thrown_land_01") ? 2 : 0)} (SND-RAID-2)");
                // PULSE-1b: the quiet after the blast: the fire lit now (pulses would come at once), none until the quiet is over, then they go on
                { A.GateLit = 1; int pq0 = A.Pulses; float qEnd = A.BlastT + S.blastQuietS; float firstP = -1f;
                  while (Time.time < qEnd + 1.5f) { if (firstP < 0f && A.Pulses > pq0) firstP = Time.time - A.BlastT; yield return null; }
                  Check(S.blastQuietS > 1f && firstP >= S.blastQuietS - 0.05f && firstP <= S.blastQuietS + 1.0f,
                    $"FR11: the quiet after the blast: the fire lit, the first pulse came {firstP:0.0} s after the blast (quiet {S.blastQuietS:0.0} s), none before");
                  A.GateLit = 0; }
                Log($"PULSE-1 on: killed {A.BlastKilled}, thrown {A.BlastThrown}, breakers {A.BlastBreakers}, dust {rig.GetComponent<SwarmDust>()?.Emitted}");
                // the switch off: the thaw completes and nothing else happens
                A.Refreeze(); A.GateLit = 0; S.lastBlast = false; Lay(); yield return Frames(2);
                int alive0 = rig.Alive, thrownOff = rig.Thrown; var bpOff = br11.transform.position;
                A.GateThaw(); float tOff = Time.time; A.GateLit = 1; int pOff = A.Pulses; while (Time.time - tOff < 1.0f) yield return null; int pulsedOff = A.Pulses - pOff; A.GateLit = 0;
                Check(pulsedOff >= 1, $"FR11: switch off: the fire lit after the thaw, {pulsedOff} pulse(s) within 1 s: no quiet window, as before");
                Check(A.Thawed && A.BlastT < 0f && rig.Alive >= alive0 && rig.Thrown == thrownOff && br11 && br11.Blasted == 0,
                    $"FR11: switch off: thawed {A.Thawed}, no blast (blast time {A.BlastT:0}), alive {alive0} -> {rig.Alive}, thrown {rig.Thrown - thrownOff}, the breaker blasted {(br11 ? br11.Blasted : -1)}: as before");
                S.lastBlast = true; foreach (var b in SwarmBreaker.All.ToArray()) if (b) Object.Destroy(b.gameObject); rig.Clear(); A.Refreeze(); A.GateLit = -1; pl.Teleport(home, Quaternion.LookRotation(fwd).eulerAngles.y); yield return Frames(3);
            }
            // FALL-1 (director 12-20): dropped from above where he stands (under 3 m, else it reads as a teleport): the drop is read,
            // the hurt is the fall rules', his health (or warmth) falls by it
            {
                var mb = pl.GetComponent<GE.Survival.Move.MoveBody>(); var cbf = Object.FindAnyObjectByType<ColdBody>(); bool hhf = holdHealth; holdHealth = false;
                foreach (float up in new[] { 1.2f, 2.2f, 2.9f })
                {
                    if (!mb || !cbf) { Check(false, "FALL: no MoveBody or ColdBody"); break; }
                    yield return Seconds(0.6f); var atF = pl.transform.position; int fl0 = mb.Falls; float hl0 = cbf.Cold.healthOn ? cbf.Health : cbf.Warmth;
                    pl.Teleport(atF + Vector3.up * up, pl.Yaw); float tfl = Time.time; while (mb.Falls == fl0 && Time.time - tfl < 4f) yield return null; yield return Frames(2);
                    float hl1 = cbf.Cold.healthOn ? cbf.Health : cbf.Warmth, lostF = hl0 - hl1, wantF = mb.Settings.fall.Hurt(mb.LastDropM, mb.LooseUnder(pl.transform.position.x, pl.transform.position.z));
                    Check(mb.Falls == fl0 + 1 && Mathf.Abs(mb.LastDropM - up) < 0.35f && Mathf.Abs(lostF - mb.LastFallHurt) < 0.6f && Mathf.Abs(mb.LastFallHurt - wantF) < 0.01f && (up < 1.5f) == (mb.LastFallHurt <= 0f),
                        $"FALL: dropped from {up:0.0} m: read a drop of {mb.LastDropM:0.00} m onto {mb.LooseUnder(pl.transform.position.x, pl.transform.position.z):0.00} m loose snow, hurt {mb.LastFallHurt:0.0} (the rules: {wantF:0.0}), {(cbf.Cold.healthOn ? "health" : "warmth")} {hl0:0} -> {hl1:0}");
                    if (cbf.Cold.healthOn) cbf.Health = 100f; else cbf.Warmth = 100f;
                }
                holdHealth = hhf;
            }
            Log($"FR stand-ins (no clip of their own yet): [{string.Join(", ", gun.HeardStandIn)}]");
        }
    }
}
