using System.Collections;
using GE.Survival.AnimMix;
using GE.Survival.Core;
using GE.Survival.Loop.GunPlay;
using GE.Survival.Rig;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Loop.EditorTools
{
    // SLEEPER-1: the gate of the director's one start (SleeperStart) and of the one player in the crash world.
    // Windowed, by real keys where a key exists:  -executeMethod GE.Survival.Loop.EditorTools.LoopTools.SleeperWorldGate
    public static partial class LoopTools
    {
        public static void SleeperWorldGate() => GateGo(SleeperWorldRun(), SleeperStart.LoopScene, () => { sleeperOn = SleeperStart.Set(true); });
        static int sleeperOn;
        static float HeadUp(MixBody m, Transform pl) { var a = m.GetComponentInChildren<Animator>(); var h = a && a.isHuman ? a.GetBoneTransform(HumanBodyBones.Head) : null; return h ? h.position.y - pl.position.y : 0f; }
        // an open way to walk: of 16 ways round him the one nearest to `wantYaw` with nothing in it for `far` m and the ground within 0.6 m of level
        static float OpenWay(WorldPlayer wp, Vector3 at, float wantYaw, float far, out bool found)
        {
            float best = wantYaw, bestOff = 999f; found = false;
            for (int i = 0; i < 16; i++)
            {
                float yaw = i * 22.5f; var d = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward; bool clear = !Physics.SphereCast(at + Vector3.up * 1.0f, 0.45f, d, out _, far, ~0, QueryTriggerInteraction.Ignore);
                float y0 = wp.T.Ground.SurfaceHeight(at.x, at.z); for (float m = 1f; clear && m <= far; m += 1f) { var p = at + d * m; if (FlameM(p) < 2f) clear = false; /* the ball flies over a low fire */ if (Mathf.Abs(wp.T.Ground.SurfaceHeight(p.x, p.z) - y0) > 0.6f) clear = false; }
                float off = Mathf.Abs(Mathf.DeltaAngle(yaw, wantYaw)); if (clear && off < bestOff) { bestOff = off; best = yaw; found = true; }
            }
            return best;
        }
        // how far the nearest burning piece of wood lies from a place, flat, m
        static float FlameM(Vector3 at)
        {
            var fire = Object.FindAnyObjectByType<GE.Survival.FireScene.WoodFireRig>();
            float best = 999f;
            if (!fire || fire.W == null) return best;
            foreach (var p in fire.W.Pieces)
            {
                if (p.Held || !p.AnyBurning) continue;
                var d = p.Mid - at;
                d.y = 0f;
                best = Mathf.Min(best, d.magnitude - p.Len * 0.5f);
            }
            return best;
        }
        // he wakes 1.3 m from the hull fire and the rifle lies near it: the walks start on open ground, 6 m or more from any flame, with 12 m free ahead
        static bool ClearGround(WorldPlayer wp, Vector3 from, float wantYaw, out Vector3 at)
        {
            at = from;
            var ground = wp.T.Ground;
            for (float r = 6f; r <= 40f; r += 2f)
            {
                for (int k = 0; k < 16; k++)
                {
                    var q = from + Quaternion.Euler(0f, k * 22.5f, 0f) * Vector3.forward * r;
                    if (!ground.Contains(q.x, q.z)) continue;
                    q.y = ground.SurfaceHeight(q.x, q.z);
                    if (FlameM(q) < 6f) continue;
                    // a roof, a bank or a part of the hull over the ground
                    if (Physics.Raycast(q + Vector3.up * 30f, Vector3.down, out var hit, 60f, ~0, QueryTriggerInteraction.Ignore) && hit.point.y > q.y + 0.15f) continue;
                    if (Physics.CheckCapsule(q + Vector3.up * 0.7f, q + Vector3.up * 1.5f, 0.45f, ~0, QueryTriggerInteraction.Ignore)) continue;
                    OpenWay(wp, q, wantYaw, 12f, out bool open);
                    if (!open) continue;
                    at = q;
                    return true;
                }
            }
            return false;
        }
        static IEnumerator SleeperWorldRun()
        {
            float t = Time.time; WorldPlayer wp = null;
            while (((wp = WorldPlayer.I) == null || !wp.Rig || !wp.Rig.Mix || wp.Gun == null || !wp.Gun.Ready) && Time.time - t < 240f) yield return null;
            Check(sleeperOn >= 2, $"0: the start line threw {sleeperOn} of {SleeperStart.Switches.Length} switches (the one player and the crash world at the least)");
            if (wp == null || !wp.Rig || !wp.Rig.Mix) { Check(false, "0: the one player did not come up in the crash world"); SleeperStart.Set(false); Done(); yield break; }
            var rig = wp.Rig; var mix = rig.Mix; var pl = rig.Player.transform; var cam = rig.Cam; var gun = wp.Gun;
            Check(gun != null && gun.Ready, "0: the crash world handed the rifle over (LoopGun ready)");
            KeepAlive();
            yield return BlackLifts();
            if (!lifted) yield break;
            Time.captureFramerate = 30;
            yield return Seconds(6f); // the crash world lays its site and stands him at it
            GateInput.Begin(); yield return null; yield return null; yield return GateInput.Click(); yield return null;

            // ===== 1. one player, one body =====
            var n = PlayerCount.Take("the crash world, at the start", "sha 5");
            Check(n.Players == 1 && n.Rigs == 1 && n.Bodies == 1 && n.OldBodies == 0 && n.Cameras == 1 && n.Listeners == 1,
                $"1: one player ({n.Players}), one rig ({n.Rigs}), one new body ({n.Bodies}), no old body ({n.OldBodies}), one camera ({n.Cameras}), one listener ({n.Listeners}): {string.Join("; ", n.PlayerNames)}");
            Check(rig.Free != null, "1: the free climb is on him");
            float y0 = pl.position.y; yield return Seconds(1f);
            Check(rig.Player.Grounded && Mathf.Abs(pl.position.y - y0) < 0.3f, $"1: he stands on the ground (grounded {rig.Player.Grounded}, moved {pl.position.y - y0:+0.00;-0.00} m up in 1 s)");

            // ===== 2. the rifle in his hands =====
            if (gun != null && gun.Ready)
            {
                // since 137d72026 he starts with empty hands: the rifle lies at the hull's mouth
                var pat = GE.Survival.CrashWatch.CrashWatchPatrol.I; float wr = Time.time; while (pat && !pat.Armed && Time.time - wr < 40f) yield return null;
                if (pat && !pat.HasRifle) { rig.Player.Teleport(pat.RifleAt + Vector3.up * 0.1f, pl.eulerAngles.y); yield return Seconds(0.6f); pat.TakeRifle(); yield return Seconds(0.6f); }
                Check(pat && pat.HasRifle, "2: FORCED: set down at the lying rifle, the game's own TakeRifle gives it to him");
                // JOINT-17 FORM (the Lead 1 Jan, joint-17): with play.two_modes on the rifle is taken onto his back; he draws it with his own keys, Tab then 1
                if (LoopModes.Active) GE.Survival.Core.CursorGate.Driven = Application.isBatchMode; // as HudModes (PLAY-FIX-1): no window focus in batch, the mouse counts as his
                if (LoopModes.Active)
                {
                    Debug.Log($"LOOPC     two_modes on: after the pick-up, weapon out {LoopModes.WeaponOut}, on his back {mix.RifleStowed}; he presses Tab, then 1");
                    yield return GateInput.Tap(LoopModes.SwitchKey); yield return Seconds(LoopModes.S.drawS + 0.6f); yield return GateInput.Tap(LoopModes.FirstWeapon); yield return Seconds(0.4f);
                    Debug.Log($"LOOPC     two_modes on: after Tab and 1, weapon out {LoopModes.WeaponOut}, changing {LoopModes.Changing}, refusals {LoopModes.Refusals} '{LoopModes.RefusedWhy}'");
                }
                float w = Time.time; while (Time.time - w < 5f && (!wp.RifleOut || mix.RifleStowed || mix.Reaching)) yield return null;
                var held = gun.Held;
                Check(wp.RifleOut && !mix.RifleStowed, $"2: the rifle is in his hands (out {wp.RifleOut}, on his back {mix.RifleStowed})");
                Check(held && held.gameObject.activeInHierarchy && mix.Rifle && Vector3.Distance(held.position, mix.Rifle.position) < 0.01f, $"2: the world's rifle lies where the body holds its rifle ({(held && mix.Rifle ? Vector3.Distance(held.position, mix.Rifle.position) * 100f : -1f):0.0} cm off)");
                var a = mix.GetComponentInChildren<Animator>(); var hand = a && a.isHuman ? a.GetBoneTransform(HumanBodyBones.RightHand) : null;
                if (hand && held) Check(Vector3.Distance(hand.position, held.position) < 0.25f, $"2: his right hand is at it ({Vector3.Distance(hand.position, held.position) * 100f:0} cm from the rifle's own middle)");
                Shot("sleeper_1_rifle_in_hands", pl.position + pl.right * 2.2f + Vector3.up * 1.4f + pl.forward * 1.6f, pl.position + Vector3.up * 1.0f, "SLEEPER-1: the one player at the crash, the rifle in his hands");
                yield return Seconds(0.3f);

                // aim and fire
                LoopGun.GateAim = true; yield return Seconds(1.2f);
                Check(mix.Aiming, "2: aiming, the body aims (the gun's own aim rule)");
                float off = held ? Vector3.Angle(held.forward, cam.transform.forward) : 99f;
                Check(off < 20f, $"2: aiming, the rifle points along the view ({off:0} deg off)");
                Shot("sleeper_2_aiming", pl.position + pl.right * 2.0f + Vector3.up * 1.5f - pl.forward * 0.4f, pl.position + Vector3.up * 1.2f, "SLEEPER-1: aiming");
                yield return Seconds(0.2f);
                int mag = gun.InMag; GateInput.Mouse(true); yield return Seconds(0.6f); GateInput.Mouse(false); yield return Seconds(0.3f);
                mouseLines = true; Check(gun.InMag < mag, $"2: left mouse fires ({mag} to {gun.InMag} in the magazine)"); mouseLines = false;
                if (Application.isBatchMode) { int magT = gun.InMag; LoopGun.GateTrigger = true; yield return Seconds(0.4f); Debug.Log($"LOOPC     (logged, not a claim) batch: the mouse cannot lock here ({Cursor.lockState}); by the gun's own trigger gate it fires {(gun.InMag < magT ? "yes" : "NO")} ({magT} to {gun.InMag} in the magazine)"); }
                // TURN-AIM (Lead 12-24): standing and aiming, the view jumps 35 deg: he waits, then steps round. The rifle stays along the view through the whole step
                foreach (float jump in new[] { -35f, 35f })
                {
                    var tl = new System.Text.StringBuilder(); float y0v = cam.Yaw; cam.ResetView(y0v + jump); float t0 = Time.time, tw2 = 0f, inTurn = 0f, keepMost = 0f; string at2 = ""; int turns0 = mix.Turns;
                    while (Time.time - t0 < 2.6f) { yield return null; float a2 = held ? Vector3.Angle(held.forward, cam.transform.forward) : 0f; if (mix.State.StartsWith("Turn")) { inTurn += Time.deltaTime; if (a2 > tw2) { tw2 = a2; at2 = $"{Time.time - t0:0.00} s"; } } keepMost = Mathf.Max(keepMost, Mathf.Abs(mix.AimKeepDeg)); if (Time.frameCount % 3 == 0) tl.Append($"{a2:0}{(mix.State.StartsWith("Turn") ? "t" : "")} "); }
                    float end2 = held ? Vector3.Angle(held.forward, cam.transform.forward) : 0f;
                    Debug.Log($"LOOPC     standing and aiming, the view jumps {jump:+0;-0} deg: {mix.Turns - turns0} turn step(s), {inTurn:0.00} s in the step; rifle off the view in the step at most {tw2:0} deg (at {at2}), {end2:0} deg at the end; the chest turned back by at most {keepMost:0} deg; every 0.1 s (t = in the step): {tl}");
                    Check(held && mix.Turns - turns0 >= 1 && inTurn > 0.2f, $"2: standing and aiming, the view jumps {jump:+0;-0} deg: the rifle is there and he took a turn step (rifle {(bool)held}, turn steps {mix.Turns - turns0}, {inTurn:0.00} s in it)");
                    Check(tw2 < 12f, $"2: standing and aiming, the view jumps {jump:+0;-0} deg: the rifle stays along the view through the turn step (at most {tw2:0} deg off; limit 12)");
                }
                // an open way first (he wakes facing the crash fire and its boulders: at a rock the body turns the rifle away, its own rule, and he does not walk)
                float flameWas = FlameM(pl.position);
                bool cleared = ClearGround(wp, pl.position, pl.eulerAngles.y + 180f, out var clearAt);
                if (cleared)
                {
                    rig.Player.Teleport(clearAt + Vector3.up * 0.1f, pl.eulerAngles.y);
                    yield return Seconds(0.8f);
                }
                Check(cleared, $"2: FORCED: set down on open ground for the walks ({flameWas:0.0} m from the nearest flame before, {FlameM(pl.position):0.0} m now)");
                float way = OpenWay(wp, pl.position, pl.eulerAngles.y + 180f, 12f, out bool open); float viewWas = cam.Yaw; cam.ResetView(way);
                { var tl = new System.Text.StringBuilder(); float t0 = Time.time, turnWorst = 0f, settled = -1f; // the turn itself: the view jumps, he steps round standing and aiming
                  while (Time.time - t0 < 1.0f) { yield return null; float a2 = held ? Vector3.Angle(held.forward, cam.transform.forward) : 0f; var b2 = mix.transform.forward; b2.y = 0f; var v2 = cam.transform.forward; v2.y = 0f; turnWorst = Mathf.Max(turnWorst, a2); if (a2 < 6f) { if (settled < 0f) settled = Time.time - t0; } else settled = -1f;
                      tl.Append($"[{Time.time - t0:0.00} {mix.State} rifle {a2:0} body {Vector3.SignedAngle(v2, b2, Vector3.up):+0;-0} twist {mix.Twist:+0;-0} raw {mix.TwistRaw:+0;-0}] "); }
                  Debug.Log($"LOOPC     the turn before the walk: the view jumped {Mathf.DeltaAngle(viewWas, way):+0;-0} deg in one frame; rifle off the view at most {turnWorst:0} deg in the 1.0 s after, within 6 deg for good from {settled:0.00} s; every frame: {tl}"); }
                Debug.Log($"LOOPC     an open way to walk: {(open ? "found" : "NOT found")} at {way:0} deg (12 m with nothing in it, the ground level)");
                // walking and aiming: the rifle stays along the view
                float worst = 0f; GateInput.Hold(Key.W, true); float until = Time.time + 2.5f; Vector3 from = pl.position;
                string worstAt = ""; float nextS = 0f, keepTop = 0f, sideTop = 0f, upTop = 0f, sideStep = 0f, sideWas = 999f; var series = new System.Text.StringBuilder(); var first = new System.Text.StringBuilder(); // AIM-LINE-1: sideways and up/down apart, and every frame of the first 0.6 s
                while (Time.time < until)
                {
                    float ang = held ? Vector3.Angle(held.forward, cam.transform.forward) : 0f, tw = Time.time - (until - 2.5f);
                    var bf = mix.transform.forward; bf.y = 0f; var vf = cam.transform.forward; vf.y = 0f;
                    var hf = held ? held.forward : Vector3.forward; var cf = cam.transform.forward; float side = Mathf.DeltaAngle(Mathf.Atan2(cf.x, cf.z) * Mathf.Rad2Deg, Mathf.Atan2(hf.x, hf.z) * Mathf.Rad2Deg), upD = (Mathf.Asin(Mathf.Clamp(hf.y, -1f, 1f)) - Mathf.Asin(Mathf.Clamp(cf.y, -1f, 1f))) * Mathf.Rad2Deg;
                    sideTop = Mathf.Max(sideTop, Mathf.Abs(side)); upTop = Mathf.Max(upTop, Mathf.Abs(upD)); if (sideWas < 900f) sideStep = Mathf.Max(sideStep, Mathf.Abs(side - sideWas)); sideWas = side; if (tw < 0.6f) first.Append($"[{tw:0.00} {mix.State} side {side:+0.0;-0.0} up {upD:+0.0;-0.0} chest {mix.AimKeepDeg:+0;-0}] ");
                    if (ang > worst) { worst = ang; worstAt = $"{tw:0.00} s after W, state {mix.State}, aiming {mix.Aiming}, on his back {mix.RifleStowed}, rifle out {wp.RifleOut}, body {Vector3.SignedAngle(vf, bf, Vector3.up):+0;-0} deg off the view, aim layer {mix.AimLayerW:0.00}, hands layer {mix.HandsLayerW:0.00}, on his hands {(rig.Body ? rig.Body.Hands : false)}, slope {(rig.Body ? rig.Body.SlopeDeg : 0f):0} deg, gait {mix.Gait:0.00}, speed {rig.Player.Speed:0.00} m/s"; }
                    keepTop = Mathf.Max(keepTop, Mathf.Abs(mix.AimKeepDeg)); if (tw >= nextS) { nextS += 0.25f; series.Append($"{ang:0} "); }
                    yield return null;
                }
                Debug.Log($"LOOPC     walking and aiming, rifle off the view every 0.25 s, deg: {series}; the chest turned back by at most {keepTop:0} deg; worst at {worstAt}");
                Debug.Log($"LOOPC     walking and aiming, the parts: sideways at most {sideTop:0.0} deg, up and down at most {upTop:0.0} deg; the rifle turns sideways against the view by at most {sideStep:0.0} deg in one frame; the first 0.6 s, every frame: {first}");
                GateInput.Hold(Key.W, false); yield return Seconds(0.4f);
                Check(Vector3.Distance(from, pl.position) > 1.5f, $"2: W walks him while aiming ({Vector3.Distance(from, pl.position):0.0} m)");
                Check(worst < 12f, $"2: walking and aiming, the rifle stays along the view (at most {worst:0} deg off; limit 12; it was 24 to 25 before the chest was held)");
                LoopGun.GateAim = false; yield return Seconds(0.6f);

                // JOINT-17 FORM: with two_modes the number keys are the weapons' in fight mode, so Tab (not a bar place) puts it away and brings it back
                if (LoopModes.Active)
                {
                    yield return GateInput.Tap(LoopModes.SwitchKey); w = Time.time; while (Time.time - w < 4f && !(mix.RifleStowed && !gun.enabled)) yield return null;
                    Check(!gun.enabled && mix.RifleStowed && !LoopModes.WeaponOut && gun.Held && gun.Held.gameObject.activeInHierarchy, $"2: Tab back to work: the rifle is on his back and seen (gun on {gun.enabled}, on his back {mix.RifleStowed}, weapon out {LoopModes.WeaponOut})");
                    yield return Seconds(0.3f); int magW = gun.InMag; GateInput.Mouse(true); yield return Seconds(0.6f); GateInput.Mouse(false); yield return Seconds(0.3f);
                    mouseLines = true; Check(gun.InMag == magW, $"2: in work mode left mouse does not fire ({magW} to {gun.InMag} in the magazine)"); mouseLines = false;
                    yield return GateInput.Tap(LoopModes.SwitchKey); w = Time.time; while (Time.time - w < 5f && !(wp.RifleOut && !mix.RifleStowed && !mix.Reaching)) yield return null;
                    Check(wp.RifleOut && !mix.RifleStowed, $"2: Tab again: the rifle is back in his hands (out {wp.RifleOut}, on his back {mix.RifleStowed})");
                }
                else {
                // a bar place: the rifle goes on his back; hands empty again: it comes round
                yield return GateInput.Tap(GateInput.Digit(0)); w = Time.time; while (Time.time - w < 4f && !(mix.RifleStowed && !gun.enabled)) yield return null;
                Check(!gun.enabled && mix.RifleStowed && gun.Held && gun.Held.gameObject.activeInHierarchy, $"2: a bar place picked: the rifle is on his back and seen (gun on {gun.enabled}, on his back {mix.RifleStowed})");
                Shot("sleeper_3_rifle_on_back", pl.position - pl.forward * 2.2f + Vector3.up * 1.4f + pl.right * 0.8f, pl.position + Vector3.up * 1.0f, "SLEEPER-1: a bar place picked, the rifle on his back");
                yield return Seconds(0.2f);
                yield return GateInput.Tap(GateInput.Digit(0)); w = Time.time; while (Time.time - w < 5f && !(wp.RifleOut && !mix.RifleStowed && !mix.Reaching)) yield return null;
                Check(wp.RifleOut && !mix.RifleStowed, $"2: the same key again: the rifle is back in his hands (out {wp.RifleOut}, on his back {mix.RifleStowed})");
                }
            }

            // ===== 3. crouch =====
            float crouchFlame = FlameM(pl.position);
            float up = HeadUp(mix, pl); yield return GateInput.Tap(Key.LeftCtrl); yield return Seconds(1.2f); float low = HeadUp(mix, pl);
            Check(mix.Crouched && up - low > 0.25f, $"3: Left Ctrl, no direction held: he crouches (head {up:0.00} to {low:0.00} m over his feet)");
            Shot("sleeper_4_crouched", pl.position + pl.right * 2.2f + Vector3.up * 1.0f + pl.forward * 1.0f, pl.position + Vector3.up * 0.7f, "SLEEPER-1: crouched (Left Ctrl)");
            yield return Seconds(0.2f);
            Vector3 c0 = pl.position; GateInput.Hold(Key.W, true); float cu = Time.time + 2f, cTop = 0f, cShare = 1f; string cState = "";
            while (Time.time < cu) { cTop = Mathf.Max(cTop, rig.Player.Speed); cShare = Mathf.Min(cShare, rig.Player.HeldSpeedShare); if (!cState.Contains(mix.State)) cState += mix.State + " "; yield return null; }
            GateInput.Hold(Key.W, false); yield return Seconds(0.4f);
            Debug.Log($"LOOPC     crouch walk: top speed {cTop:0.00} m/s, lowest speed share {cShare:0.00}, the body's walk speed {mix.WalkSpeed:0.00}, crouch speed {mix.Settings.crouchSpeed:0.00}, states {cState}, on his hands {(rig.Body ? rig.Body.Hands : false)}, slope {(rig.Body ? rig.Body.SlopeDeg : 0f):0} deg, hands layer {mix.HandsLayerW:0.00}, snow share {(rig.Body ? rig.Body.SpeedShare : 1f):0.00}, sunk {(rig.Body ? rig.Body.Sunk : 0f):0.00} m");
            float cd = Vector3.Distance(c0, pl.position); Check(mix.Crouched && cd > 0.5f && cd < 4.5f, $"3: W crouched: he moves low and slower ({cd:0.0} m in 2 s, still crouched {mix.Crouched})");
            Check(Mathf.Min(crouchFlame, FlameM(pl.position)) > 1.5f, $"3: he crouched clear of any fire ({crouchFlame:0.0} m from the nearest flame at the start, {FlameM(pl.position):0.0} m at the end)");
            yield return GateInput.Tap(Key.LeftCtrl); yield return Seconds(1.2f);
            Check(!mix.Crouched && HeadUp(mix, pl) > up - 0.1f, $"3: Left Ctrl again: he stands (head {HeadUp(mix, pl):0.00} m)");

            // ===== 4. the count again =====
            n = PlayerCount.Take("the crash world, at the end", "sha 5");
            Check(n.Players == 1 && n.Rigs == 1 && n.Bodies == 1 && n.OldBodies == 0, $"4: still one player ({n.Players}), one rig ({n.Rigs}), one new body ({n.Bodies}), no old body ({n.OldBodies})");
            foreach (var r in n.Red) Debug.Log("LOOPC count red: " + r);
            foreach (var r in n.Waiting) Debug.Log("LOOPC count waiting: " + r);
            GateInput.End(); LoopGun.GateAim = false; SleeperStart.Set(false); Done();
        }
    }
}
