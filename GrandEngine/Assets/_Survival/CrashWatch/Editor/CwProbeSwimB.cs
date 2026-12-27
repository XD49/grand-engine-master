using System.Collections;
using System.Collections.Generic;
using GE.Survival.AnimMix;
using GE.Survival.Core;
using GE.Survival.Terrain;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.Move;
using GE.Survival.Swarm;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.CrashWatch.EditorTools
{
    // WATER-1 step B, his own body: -cwSwimB -cwSeed 1. Batch. Real keys and the mouse; every start place is FORCED, and what else is forced is said in its line.
    //   1 wet at once past the knee   2 swimming costs, nothing comes back   3 no strength: under, and out again at an edge   4 the rifle
    //   5 wood and the core at the chest, and fallen in   6 the current   7 ice just climbed onto   8 no jump past the knee   9 a real river
    //   10 how deep the rivers are, seeds 1 to 3   11 he drowns
    public static partial class CwProbe
    {
        static Vector3 lakeB => T.Seed == 2 ? new Vector3(-106f, 0f, 12f) : new Vector3(27f, 0f, 52f); // the deep lake of seed 1 (step A's rows 9 to 17); seed 2's, 3.3 m deep
        static float DepthB { get { var p = T.Player.transform.position; return GSw.WaterDepth(p.x, p.z); } }
        static float HeadB { get { var p = T.Player.transform.position; return GSw.WaterLevel(p.x, p.z, out float l) ? p.y + T.Player.Settings.height - l : 99f; } }
        // a place in open water this deep, the nearest to c, with the same depth round it (so that he can stand there)
        static bool FindDepthB(Vector3 c, float lo, float hi, float room, out Vector3 at)
        {
            at = default; float best = 1e9f;
            for (float x = -45f; x <= 45f; x += 0.5f) for (float z = -45f; z <= 45f; z += 0.5f)
            {
                var q = c + new Vector3(x, 0f, z); float s = x * x + z * z; if (s >= best || !GSw.Contains(q.x, q.z)) continue; bool ok = true;
                for (int k = 0; k <= 4 && ok; k++) { var o = k == 0 ? Vector3.zero : Quaternion.Euler(0f, k * 90f, 0f) * Vector3.forward * room; float d = GSw.WaterDepth(q.x + o.x, q.z + o.z); ok = d >= lo && d <= hi; }
                if (ok) { best = s; at = q; }
            }
            return best < 1e9f;
        }
        // from deep water: the nearest dry edge, its way, m
        static float EdgeB(Vector3 c, out Vector3 way, bool land) { way = Vector3.forward; float near = 99f; for (int k = 0; k < 36; k++) { var o = Quaternion.Euler(0f, k * 10f, 0f) * Vector3.forward; for (float m = 0.25f; m < Mathf.Min(near, 60f); m += 0.25f) { var q = c + o * m; if (!GSw.Contains(q.x, q.z)) break; if (DrySw(q)) { if (!land || GSw.IceThickness(q.x + o.x, q.z + o.z) < 0.001f) { near = m; way = o; } break; } } } return near; }
        // the way with the most deep water before him, m
        static float LongB(Vector3 c, out Vector3 way) { way = Vector3.forward; float best = 0f; for (int k = 0; k < 36; k++) { var o = Quaternion.Euler(0f, k * 10f, 0f) * Vector3.forward; float m = 0f; while (m < 40f && GSw.Contains(c.x + o.x * (m + 0.5f), c.z + o.z * (m + 0.5f)) && GSw.WaterDepth(c.x + o.x * (m + 0.5f), c.z + o.z * (m + 0.5f)) > 1.5f) m += 0.5f; if (m > best) { best = m; way = o; } } return best; }
        // the way to a floe: the first dry place on it, and 2 m on, is walkable ice
        static bool FloeB(Vector3 c, Vector3 o, out float at) { at = 0f; for (float m = 0.5f; m < 40f; m += 0.25f) { var q = c + o * m; if (!GSw.Contains(q.x, q.z)) return false; if (!DrySw(q)) continue; at = m; for (float n = 0.25f; n <= 2f; n += 0.25f) { var p = q + o * n; if (!DrySw(p) || GSw.IceThickness(p.x, p.z) < GroundData.MinWalkIce) return false; } return true; } return false; }
        static WoodPiece WoodB(WoodFireRig fire, string kind, float cm, float len, Vector3 at) { at.y = GSw.SurfaceHeight(at.x, at.z); var p = fire.W.MakeOf(kind, cm, len, 0f, at - Vector3.right * len * 0.5f, at + Vector3.right * len * 0.5f); fire.W.Pieces.Add(p); fire.PlaceAt(p, at, Vector3.right); return p; }
        static void ViewB(string name, string forced) { var c = Cam().transform; Shot(name, c.position, c.position + c.forward * 10f, "FORCED: " + forced); } // the whole list stands on the still (Shot draws up to 110 letters, to the first full stop)
        static void FlowB(Vector2? v) { var g = GSw; if (v == null) g.FlowOf = T.Gen.Valley.Flow; else { var f = v.Value; g.FlowOf = (x, z) => f; } }

        // part 13: his head, hands, feet and hips, frame by frame. Judged against his place, which the camera follows (the Checker, 12-27); the move in the world is printed beside it
        static bool clipOn; static readonly HumanBodyBones[] bonesB = { HumanBodyBones.Head, HumanBodyBones.LeftHand, HumanBodyBones.RightHand, HumanBodyBones.LeftFoot, HumanBodyBones.RightFoot, HumanBodyBones.Hips }; static readonly Vector3[] wasB = new Vector3[6], wasWB = new Vector3[6]; static bool haveB; static float clipJump, clipWorld, placeMove, headLow, headNow, hipsNow; static string jumpAt = ""; static Vector3 wasPl;
        static void ClipZero() { haveB = false; clipJump = clipWorld = placeMove = 0f; headLow = 99f; jumpAt = "-"; }
        static void ClipSee(MixBody mix, Transform pl)
        {
            GSw.WaterLevel(pl.position.x, pl.position.z, out float lv);
            for (int i = 0; i < 6; i++) { var bt = mix.Anim.GetBoneTransform(bonesB[i]); var p = bt.position - pl.position; if (haveB) { float d = (p - wasB[i]).magnitude, dw = (bt.position - wasWB[i]).magnitude; clipWorld = Mathf.Max(clipWorld, dw); if (d > clipJump) { clipJump = d; placeMove = pl.position.y - wasPl.y; worldThen = dw; jumpAt = $"{bonesB[i]} in {mix.State}, swim pose {mix.SwimW:0.00}"; } } wasB[i] = p; wasWB[i] = bt.position; if (i == 0 && T.Player.Swimming) { headNow = bt.position.y - lv; headLow = Mathf.Min(headLow, headNow); } if (i == 5) hipsNow = bt.position.y - lv; }
            haveB = true; wasPl = pl.position;
        }
        static float worldThen;
        static string ClipSays(MixBody mix) => $"state {mix.State}, treading to swimming {mix.SwimGo:0.00}, lift {mix.SwimUp:0.00} m; his head (the bone) {headNow:0.00} m over the water, at the lowest {(headLow > 98f ? "-" : headLow.ToString("0.00"))}; the most a limb moved in a frame {clipJump * 100f:0} cm against his place ({jumpAt}; in that frame {worldThen * 100f:0} cm in the world, his place itself {placeMove * 100f:0} cm up), {clipWorld * 100f:0} cm in the world";

        static IEnumerator RunSwB()
        {
            fails22 = 0; keyLost = 0; yield return Up6(); var r = CrashWatchRig.I;
            { float t = Time.time; while ((WorldPlayer.I == null || !WorldPlayer.I.Rig || !WorldPlayer.I.Rig.Mix || CrashWatchPatrol.I == null || !CrashWatchPatrol.I.Armed || CrashWatchSleepers.Made.Count == 0) && Time.time - t < 240f) yield return null; }
            cb30 = Object.FindAnyObjectByType<ColdBody>(); var act = T.Player.GetComponent<MoveAct>(); pre = $"swimb_seed{seed}_"; var w = T.Player; var pl = w.transform; var body = WorldPlayer.I.Rig.Body; var cam = T.Camera; var ws = WaterSettings.Live; float h = w.Settings.height;
            Say($"=== WATER-1 step B, his own body, seed {T.Seed} ==="); Check22(act && cb30 && body && CrashWatchSleepers.Made.Count > 0, "the world, his body and the sleepers are up"); if (fails22 > 0) { Done(1); yield break; }
            pw0 = set.patrolAfterWakeS; pa0 = set.patrolAfterAxeS; r.S.patrolAfterWakeS = r.S.patrolAfterAxeS = 1e7f; O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 12f));
            Say("  FORCED in the whole run: no patrol comes; the clock at 12:00; every start place; warmth and strength back to 100 at every start (never held); 30 frames a game second");
            Say($"  the numbers: strength {ws.swimStamina}/s, under {ws.underHealth} health/s at {ws.underMs} m/s, wet from {ws.wetFrom}, flow {ws.flowK} x root of the slope ({ws.flowMin} to {ws.flowMax}), edge {ws.flowEdge}, push at the waist {ws.pushWaist}, swept at {ws.sweepMs} m/s after {ws.sweepS} s, lets go after {ws.letGoS} s, logs {ws.logFlow}, safe ice {ws.outSafeS} s; his height {h}");
            Time.captureFramerate = 30; yield return Seconds(1f); Pump32(true); GateInput.Begin(); yield return null; yield return null; yield return GateInput.Click(); yield return null;
            var fire = Object.FindAnyObjectByType<WoodFireRig>(); var inv = Object.FindAnyObjectByType<LoopInventory>(); var gun = CrashWatchPatrol.I.Gun; var patrol = CrashWatchPatrol.I;

            yield return PutSw(cam, lakeB, Vector3.forward); yield return Seconds(2f);
            float edge = EdgeB(lakeB, out var toEdge, false), bank = EdgeB(lakeB, out var toBank, true); bool haveW = FindDepthB(lakeB, 1.02f, 1.2f, 0.5f, out var waistAt), haveK = FindDepthB(lakeB, 0.3f, 0.48f, 0.5f, out var kneeAt), haveT = FindDepthB(lakeB, 0.6f, 0.9f, 0.5f, out var thighAt);
            Say($"  the lake at ({lakeB.x:0}, {lakeB.z:0}) is {DepthB:0.00} m deep; nearest edge {edge:0.0} m, nearest land {bank:0.0} m; waist-deep place {(haveW ? waistAt.ToString("0.0") : "NONE")}, below the knee {(haveK ? kneeAt.ToString("0.0") : "NONE")}, thigh {(haveT ? thighAt.ToString("0.0") : "NONE")}");
            Check22(w.Swimming && bank < 60f, "the lake is deep and has a bank"); if (!haveW || !haveK || !haveT) Say($"  NOT TESTED on this lake, its sides are too steep to stand on: {(haveW ? "" : "standing past the waist (parts 2, 6, swept off his feet); ")}{(haveK ? "" : "below the knee (parts 6, 8); ")}{(haveT ? "" : "at the thigh (parts 2, 8)")}"); if (bank >= 60f) { GateInput.End(); Pump32(false); Say($"RESULT cwSwimB seed {T.Seed}: {fails22} RED"); Done(1); yield break; }
            {   // the lake's own water: how far the river's flow reaches into it
                int wet = 0, moving = 0; float most = 0f; for (float x = -14f; x <= 14f; x += 1f) for (float z = -14f; z <= 14f; z += 1f) { var q = lakeB + new Vector3(x, 0f, z); if (GSw.WaterDepth(q.x, q.z) < 1f) continue; wet++; float f = GSw.Flow(q.x, q.z).magnitude; if (f > 0.01f) moving++; most = Mathf.Max(most, f); }
                Say($"  0: the lake's own flow where he starts {w.FlowHere.magnitude:0.00} m/s; within 14 m, {moving} of {wet} places deeper than 1 m move (at most {most:0.00} m/s): the river's flow dies out over {ws.mouthM:0} m from its mouth"); Check22(moving < wet && most < ws.sweepMs, "0: the lake is still away from the river's mouth"); }
            // from here to part 9 the lake's own flow is off, so that each number is the rule's own
            Say("  FORCED until part 9: the water stands still but where a line names a flow"); FlowB(Vector2.zero);

            // ===== 1. wet =====
            var dry = lakeB + toBank * (bank + 2f); yield return PutSw(cam, dry, -toBank); w.Wet = 0f; float under = 0f, atKnee = -1f, feetAt = 0f, tooHigh = 0f; int past = 0; float deep0 = ws.wetFrom * h;
            yield return UntilSw(cam, () => -toBank, 15f, () => { if (atKnee < 0f) { GSw.WaterLevel(pl.position.x, pl.position.z, out float top); float feet = top - pl.position.y; if (w.WaterHere > deep0 && feet <= 0.05f) tooHigh += Time.deltaTime; if (w.WaterHere <= deep0 || feet <= 0.05f) under = Mathf.Max(under, w.Wet); else { if (past == 0) feetAt = feet; if (++past == 3) atKnee = w.Wet; } } return w.Swimming; });
            Say($"  1: walked in from the bank: wet {under:0.00} at the most below the knee, {atKnee:0.00} two frames after the water at his place was deeper than that (his feet were {feetAt:0.00} m under its surface then, the limit is {deep0:0.00} m); before that he stood {tooHigh:0.00} s on the steep edge over deeper water with his feet at the surface or above it, not soaked yet"); if (atKnee < 0f) { yield return null; yield return null; Say($"  1: NOT TESTED as a walk in: this bank is so steep that he swims before he stands past the knee; swimming he is {w.Wet:0.00} wet"); Check22(w.Swimming && w.Wet > 0.99f && under < 0.99f, "1: swimming he is soaked at once"); } else Check22(atKnee > 0.99f && under < 0.99f, "1: past the knee he is soaked at once, below it not yet");

            // ===== 13. the two swim clips =====
            {
                var mix = WorldPlayer.I.Rig.Mix; clipOn = false; float longM = LongB(lakeB, out var toFar); Say($"  13: he swims the way with the most deep water before him: {longM:0.0} m"); yield return PutSw(cam, lakeB, toFar); body.Stamina = 100f; yield return Seconds(1.5f); ClipZero(); clipOn = true;
                void View13(string name, string txt) { var side = Vector3.Cross(Vector3.up, mix.transform.forward); var at = pl.position + Vector3.up * 1.3f; Shot(name, at + side * 3.4f + Vector3.up * 0.9f, at, "FORCED: noon; still water, placed by the gate. " + txt); }
                IEnumerator Leg(string what, float s, System.Action mid) { ClipZero(); float t = Time.time; bool done = false; while (Time.time - t < s) { yield return null; ClipSee(mix, pl); if (!done && Time.time - t > s * 0.75f) { done = true; mid?.Invoke(); } } Say($"  13: {what}: {ClipSays(mix)}"); }
                yield return Leg("keeping still 6 s", 6f, () => View13("13_treads", "He keeps still")); bool tread = mix.State == MixBody.SwimState && mix.SwimGo < 0.05f && headLow > 0f; float hipsT = hipsNow;
                GateInput.Hold(Key.W, true); yield return Leg("W for 4 s", 4f, () => View13("13_swims", "He swims on")); bool fwd = mix.State == MixBody.SwimState && mix.SwimGo > 0.95f && headNow > 0f; float hipsF = hipsNow, jW = clipJump;
                GateInput.Hold(Key.W, false); yield return Leg("let go, 2 s", 2f, null); float jL = clipJump; float y0 = mix.BodyYaw; GateInput.Hold(Key.S, true); yield return Leg("S for 3 s", 3f, null); GateInput.Hold(Key.S, false); float turned = Mathf.Abs(Mathf.DeltaAngle(y0, mix.BodyYaw)), jS = clipJump; yield return Seconds(1f);
                Say($"  13: on S he turned {turned:0} deg round and swims the way he goes; hips over the water treading {hipsT:0.00} m, swimming on {hipsF:0.00} m");
                Check22(tread && fwd && turned > 150f, "13: he treads water keeping still, swims on when he moves, and faces the way he swims; his head stays over the water"); Check22(Mathf.Max(jW, jL, jS) < 0.25f, "13: no hand, foot or head jumps between them (under 25 cm in a frame of 1/30 s)");
                yield return PutSw(cam, dry, -toBank); yield return Seconds(0.5f); ClipZero(); float swamT = -1f; yield return UntilSw(cam, () => -toBank, 20f, () => { ClipSee(mix, pl); if (w.Swimming && swamT < 0f) swamT = Time.time; return swamT > 0f && Time.time - swamT > 2f; }); Say($"  13: walked in: {ClipSays(mix)}"); float jIn = clipJump; bool inOk = mix.State == MixBody.SwimState;
                ClipZero(); int co = act.ClimbedOut; float outAt = -1f; yield return UntilSw(cam, () => toBank, 25f, () => { ClipSee(mix, pl); if (!w.Swimming && act.Now == MoveAct.Act.None && outAt < 0f && w.WaterHere < 1f) outAt = Time.time; if (w.Swimming) outAt = -1f; return outAt > 0f && Time.time - outAt > 1.5f; }); Say($"  13: and out on the bank ({act.ClimbedOut - co} climbs): {ClipSays(mix)}, the lift left {mix.SwimUp:0.00} m"); float jOut = clipJump;
                Check22(inOk && mix.State != MixBody.SwimState && mix.SwimW <= 0f && mix.SwimUp == 0f, "13: in the water the swim pose, out of it none is left"); Check22(jIn < 0.35f && jOut < 0.35f, "13: into the water and out of it no limb jumps (under 35 cm in a frame)"); clipOn = false;
                // the switch off: the picture as it was before the clips (the control)
                ws.swimClips = false; yield return PutSw(cam, lakeB, toEdge); yield return Seconds(1f); Say($"  13: the control, clips switched off: state {mix.State}, lift {mix.SwimUp:0.00}"); Check22(mix.State != MixBody.SwimState && w.Swimming, "13: with the switch off no swim pose shows");
                yield return PutSw(cam, dry, -toBank); yield return Seconds(0.5f); ClipZero(); swamT = -1f; yield return UntilSw(cam, () => -toBank, 20f, () => { ClipSee(mix, pl); if (w.Swimming && swamT < 0f) swamT = Time.time; return swamT > 0f && Time.time - swamT > 2f; }); Say($"  13: the control, the same walk in with the clips switched off: {ClipSays(mix)}"); ws.swimClips = true;
            }

            // ===== 14. F in the water, pressed and held =====
            {
                yield return PutSw(cam, lakeB, toEdge); body.Stamina = 100f; yield return Seconds(1f); var bit = WoodB(fire, "stick", 3f, 0.6f, pl.position + toEdge * 1.1f); yield return Seconds(1.5f); int have() => inv.Inv.CountOf("stick") + fire.Hands.Count; int h0 = have();
                yield return GateInput.LookAt(cam, bit.Mid, 1f); yield return Seconds(0.2f); bool aim0 = fire.Aimed == bit; yield return GateInput.Tap(Key.F); int tap = have() - h0; yield return GateInput.LookAt(cam, bit.Mid, 1f); bool aim1 = fire.Aimed == bit; yield return GateInput.HoldFor(Key.F, inv.settings.holdFS + 0.8f); int held = have() - h0; bool there = fire.W.Pieces.Contains(bit) && !bit.Held;
                yield return GateInput.LookAt(cam, bit.Mid, 1f); int n = inv.GatherAll(); Say($"  14: FORCED: a stick laid afloat {Flat(bit.Mid - pl.position).magnitude:0.0} m before him, under his crosshair {aim0}/{aim1}, he swims {w.Swimming}: a press of F takes {tap}, F held {inv.settings.holdFS + 0.8f:0.0} s takes {held}, it still floats there {there}; the control: the gather itself, called past the key, takes {n}");
                Check22(w.Swimming && aim0 && aim1 && tap == 0 && held == 0 && there, "14: swimming, F takes nothing, pressed or held"); Check22(n >= 1, "14: the control: the same stick could be taken, so it is the rule that refuses"); while (inv.Inv.CountOf("stick") > 0) inv.TakeOne("stick");
            }

            // ===== 2. strength =====
            yield return PutSw(cam, lakeB, toEdge); body.Stamina = 100f; yield return null; float s0 = body.Stamina, t0 = Time.time; yield return Seconds(10f); float still = (s0 - body.Stamina) / (Time.time - t0);
            s0 = body.Stamina; t0 = Time.time; yield return UntilSw(cam, () => -toEdge, 6f, () => false); float going = (s0 - body.Stamina) / (Time.time - t0);
            Say($"  2: strength lost {still:0.00}/s keeping still for 10 s, {going:0.00}/s swimming for 6 s (still in the water {w.Swimming})"); Check22(Mathf.Abs(still - ws.swimStamina) < 0.05f && Mathf.Abs(going - ws.swimStamina) < 0.05f && w.Swimming, "2: it costs 1 a second, moving or not");
            if (haveW) { yield return PutSw(cam, waistAt, toBank); body.Stamina = 50f; yield return Seconds(6f); Say($"  2: standing past the waist ({w.WaterHere:0.00} m, swimming {w.Swimming}) for 6 s: strength 50 -> {body.Stamina:0.0}"); Check22(!w.Swimming && w.WaterHere > ws.waist * h && Mathf.Abs(body.Stamina - 50f) < 0.2f, "2: nothing comes back past the waist, nothing is lost standing"); }
            if (haveT) { yield return PutSw(cam, thighAt, toBank); body.Stamina = 50f; yield return Seconds(6f); Say($"  2: the same at the thigh ({w.WaterHere:0.00} m): 50 -> {body.Stamina:0.0}"); Check22(body.Stamina > 51f, "2: at the thigh it comes back as on land"); }

            // ===== 8. jump and dodge =====
            if (haveT && haveK) { int j0 = act.Jumps, d0 = act.Dives; GateInput.Hold(Key.Space, true); yield return Seconds(0.15f); GateInput.Hold(Key.Space, false); yield return Seconds(0.5f); int jIn = act.Jumps - j0; GateInput.Hold(Key.W, true); yield return Seconds(0.2f); GateInput.Hold(Key.LeftCtrl, true); yield return Seconds(0.15f); GateInput.Hold(Key.LeftCtrl, false); GateInput.Hold(Key.W, false); yield return Seconds(0.5f); int dIn = act.Dives - d0;
              yield return PutSw(cam, kneeAt, toBank); body.Stamina = 100f; j0 = act.Jumps; GateInput.Hold(Key.Space, true); yield return Seconds(0.15f); GateInput.Hold(Key.Space, false); yield return Seconds(0.8f);
              Say($"  8: at the thigh {jIn} jumps, {dIn} dodges; below the knee ({w.WaterHere:0.00} m) {act.Jumps - j0} jump"); Check22(jIn == 0 && dIn == 0 && act.Jumps - j0 == 1, "8: no jump and no dodge past the knee; below it he jumps"); }

            // ===== 4. the rifle =====
            yield return PutSw(cam, dry, -toBank); patrol.ProbeHands(true); yield return Seconds(1f); int mag = gun.InMag; bool out0 = gun.enabled; GateInput.Mouse(true); yield return Seconds(0.25f); GateInput.Mouse(false); yield return Seconds(0.5f); int mag1 = gun.InMag, spare = patrol.PackMags, drop0 = gun.ReloadsDropped;
            GateInput.Hold(Key.R, true); yield return null; yield return null; GateInput.Hold(Key.R, false); yield return Seconds(0.2f); bool rel = gun.Reloading; { var q = lakeB; T.Player.Place(q, 0f); } yield return Seconds(0.6f);
            bool sw = w.Swimming, away = !gun.enabled, relOff = !gun.Reloading; GateInput.Mouse(true); yield return Seconds(0.4f); GateInput.Mouse(false); yield return Seconds(4f); int mag2 = gun.InMag; int sh2 = gun.Shots;
            Say($"  4: on the bank the rifle is out ({out0}) and fires ({mag} -> {mag1}), a reload is begun ({rel}); FORCED into the lake: swims {sw}, the rifle on his back {away}, the reload dropped {relOff} ({gun.ReloadsDropped - drop0}); the mouse pressed, 4 s later {mag2} in it, {patrol.PackMags} magazines in the pack (were {spare})");
            Check22(out0 && mag1 < mag && rel && sw && away && relOff && mag2 == mag1 && patrol.PackMags == spare, "4: swimming: on his back, no shot, the reload dropped and no round or magazine lost");
            ViewB("4_swims_rifle_on_back", "noon; dropped into the lake by the gate; still water"); GE.Survival.Loop.GunPlay.LoopGun.GateTrigger = false; /* the test's own pull waits in a gun that is put away; a real mouse press does not */ T.Player.Place(dry, 0f); { float tB = Time.time; int seen = gun.InMag; while (Time.time - tB < 2f) { if (gun.InMag != seen) { Say($"  4: on the bank a round left the magazine {Time.time - tB:0.00} s after he was put there ({seen} -> {gun.InMag}, shots {sh2} -> {gun.Shots}, the mouse down {Mouse.current.leftButton.isPressed})"); seen = gun.InMag; } yield return null; } } int magB = gun.InMag; yield return PutSw(cam, dry, -toBank); mag = gun.InMag; GateInput.Mouse(true); yield return Seconds(0.25f); GateInput.Mouse(false); yield return Seconds(0.3f); Say($"  4: on the bank again: out {gun.enabled}, {mag} -> {gun.InMag}"); Check22(gun.enabled && gun.InMag < mag && magB == mag2, "4: out of the water it is in his hands and fires");

            // ===== 5. what he carries =====
            for (int pass = 0; pass < 4; pass++)
            {
                bool wood = pass % 2 == 0, fall = pass > 1; string what = wood ? "wood" : "the core"; SwarmSleeper sl = null; WoodPiece piece = null;
                yield return PutSw(cam, r.SpawnAt + Vector3.right * 3f, Vector3.forward); yield return Seconds(2f);
                if (wood) { yield return PutSw(cam, dry, -toBank); yield return Seconds(1f); piece = WoodB(fire, "stick", 3f, 0.9f, pl.position + toBank * 1f); yield return Seconds(1f); bool got = fire.TakeIntoHand(piece); yield return Seconds(1f); Say($"  5: FORCED: a dry stick is laid beside him and taken into his hands: {got}"); }
                else { sl = CrashWatchSleepers.Made[0]; sl.Refreeze(); while (inv.Inv.CountOf("core") > 0) inv.TakeOne("core"); sl.TakeNow(pl); Say($"  5: FORCED: the first sleeper's core is given to him, {inv.Inv.CountOf("core")} in the pack"); }
                bool had = w.HasCargo; int lg = w.LetGos;
                if (!fall)
                {
                    yield return PutSw(cam, dry, -toBank); yield return Seconds(1f); float stopT = -1f, goT = -1f, stopD = 0f, goD = 0f; bool swam = false; had = w.HasCargo;
                    yield return UntilSw(cam, () => -toBank, 40f, () => { bool stop = w.HasCargo && w.FlatVelocity.magnitude < 0.02f && Mathf.Abs(Mathf.DeltaAngle(cam.Yaw, Mathf.Atan2(-toBank.x, -toBank.z) * Mathf.Rad2Deg)) < 20f && GateInput.Down(Key.W) && w.WaterHere > 0.3f; if (stop && stopT < 0f) { stopT = Time.time; stopD = w.WaterHere; } if (!stop && w.HasCargo) stopT = -1f; if (w.LetGos > lg && goT < 0f) { goT = Time.time; goD = w.WaterHere; } if (w.HasCargo && w.Swimming) swam = true; return w.Swimming; });
                    Say($"  5: {what}, W into the lake: in his hands or pack {had}; stopped at {stopD:0.00} m (he looks at least 0.35 m ahead: the step that would be over {ws.swimFrom * h:0.00} m stops him), let go {(stopT > 0f ? goT - stopT : -1f):0.00} s later ('{w.LetGoWhy}'), then swims {w.Swimming}"); if (!haveW) { Say($"  5: NOT TESTED on this lake: the stop at the chest (no place to stand there); he let go with {goD:0.00} m of water at his place"); Check22(had && w.LetGos == lg + 1 && w.Swimming && !swam && !w.HasCargo, $"5: with {what} he lets go before he swims"); } else Check22(had && w.LetGos == lg + 1 && stopT > 0f && stopD < ws.swimFrom * h && Mathf.Abs(goT - stopT - ws.letGoS) < 0.15f && w.Swimming && !swam && !w.HasCargo, $"5: with {what} he stops before the water is over his chest ({stopD:0.00} m here), and pushing on for {ws.letGoS} s lets it go");
                }
                else
                {
                    yield return PutSw(cam, lakeB + toEdge * (edge + 1.5f), -toEdge); had = w.HasCargo; T.Player.Teleport(new Vector3(lakeB.x, pl.position.y + 1.5f, lakeB.z), 0f); yield return Seconds(1.2f); Say($"  5: {what}, FORCED: dropped into deep water: had it {had}; swims {w.Swimming}, let go ('{w.LetGoWhy}') {w.LetGos - lg}"); Check22(had && w.Swimming && !w.HasCargo && w.LetGos == lg + 1, $"5: fallen in, he lets go of {what} at once");
                }
                yield return Seconds(1f);
                if (!wood) { bool lv = GSw.WaterLevel(sl.DropAt.x, sl.DropAt.z, out float l5); Say($"  5: the core: out of the pack {inv.Inv.CountOf("core") == 0}, seen {sl.CoreShown}, afloat {sl.Afloat}, {(lv ? (sl.CorePos.y - l5).ToString("0.00") + " m over the water" : $"on dry ground or ice, {sl.CorePos.y - GSw.SurfaceHeight(sl.DropAt.x, sl.DropAt.z):0.00} m over it")}, {Flat(sl.DropAt - pl.position).magnitude:0.0} m from him"); if (!lv && !haveW) Check22(inv.Inv.CountOf("core") == 0 && sl.Dropped && sl.CoreShown && Mathf.Abs(sl.CorePos.y - GSw.SurfaceHeight(sl.DropAt.x, sl.DropAt.z)) < 0.4f, "5: let go on the edge, the core lies on the edge and is not in the pack"); else Check22(inv.Inv.CountOf("core") == 0 && sl.Dropped && sl.CoreShown && sl.Afloat && lv && Mathf.Abs(sl.CorePos.y - l5) < 0.1f, "5: the core floats low and is not in the pack"); if (pass == 1) ViewB("5_core_afloat", "noon; core and stick given to him by the gate; still water; he let go himself"); }
                else Say($"  5: the {piece?.Name}: in his hands {piece != null && piece.Held}; it lies at ({(piece != null ? (piece.A.x + piece.B.x) * 0.5f : 0f):0.0}, {(piece != null ? (piece.A.z + piece.B.z) * 0.5f : 0f):0.0})  {Flat((piece.A + piece.B) * 0.5f - pl.position).magnitude:0.0} m from him; afloat {piece.Afloat}, wet {piece.Wet:0.00}"); if (wood) Check22(!piece.Held && piece.Afloat && piece.Wet > 0.3f && Flat((piece.A + piece.B) * 0.5f - pl.position).magnitude < 4f, "5: the wood he let go of floats beside him, soaked");
            }

            // ===== 6. the current, FORCED =====
            foreach (float f in new[] { 0.8f }) foreach (int where in new[] { 0, 1, 2 })
            {
                if (where == 0 && !haveK || where == 1 && !haveW) continue; var at = where == 0 ? kneeAt : where == 1 ? waistAt : lakeB; yield return PutSw(cam, at, toBank); FlowB(new Vector2(f, 0f)); yield return null; yield return null; float want = where == 2 ? 1f : Walker.PushShare(ws, w.WaterHere / h) * f; if (where == 2) want = f; var p0 = pl.position; float dep = w.WaterHere; float wait = where == 0 ? 2f : 0.5f, tw = Time.time; yield return Seconds(wait); wait = Time.time - tw; float ms = (pl.position.x - p0.x) / wait; FlowB(null);
                Say($"  6: FORCED flow {f} m/s east, no key, {(where == 0 ? "below the knee" : where == 1 ? "past the waist" : "swimming")} ({dep:0.00} m): moved {ms:0.00} m/s, the rule says {want:0.00}; swept {w.Swept}"); Check22(Mathf.Abs(ms - want) < 0.06f, $"6: the push {(where == 0 ? "below the knee is none" : where == 1 ? "past the waist" : "when he swims is the whole flow")}");
            }
            if (haveW) { yield return PutSw(cam, waistAt, toBank); int sw0 = w.Sweeps; FlowB(new Vector2(toBank.x, toBank.z) * 1.5f); float tS = Time.time, at = -1f; while (Time.time - tS < 3f && at < 0f) { if (w.Swept) at = Time.time - tS; yield return null; } bool swims = w.Swimming; float shallow = 9f; tS = Time.time; while (Time.time - tS < 25f && w.Swept) { shallow = Mathf.Min(shallow, w.WaterHere); yield return null; } yield return Seconds(0.3f);
              Say($"  6: FORCED flow 1.5 m/s toward the bank, he stands past the waist: swept after {at:0.00} s (swims {swims}); carried in to {shallow:0.00} m, then he stands {!w.Swimming} in {w.WaterHere:0.00} m"); Check22(w.Sweeps == sw0 + 1 && Mathf.Abs(at - ws.sweepS) < 0.2f && swims, "6: past the waist fast water takes him off his feet after 1 s"); Check22(!w.Swimming && shallow < ws.knee * h + 0.1f, "6: he finds his feet below the knee"); FlowB(null); }
            { var sl = CrashWatchSleepers.Made[0]; Check22(sl.Dropped, "6: the core is still where it was let go"); if (sl.Dropped) { var c0 = sl.DropAt; bool afl = sl.Afloat; FlowB(new Vector2(-toEdge.x, -toEdge.z) * 0.8f); yield return Seconds(2f); float ms = Flat(sl.DropAt - c0).magnitude / 2f; FlowB(null); Say($"  6: the core in FORCED 0.8 m/s: afloat {afl}, {ms:0.00} m/s"); Check22(afl && Mathf.Abs(ms - 0.8f * ws.logFlow) < 0.06f, "6: the core goes with the current at 0.9 of it"); } }

            // ===== 12. other things in the water, FORCED flow =====
            {
                var way = -toEdge; var open = lakeB + toEdge * (edge - 1.2f); yield return PutSw(cam, dry, -toBank); FlowB(new Vector2(way.x, way.z) * 0.8f); int out0w = fire.WaterOut;
                var stick = WoodB(fire, "stick", 3f, 0.9f, open); var log = WoodB(fire, "log", 11f, 0.6f, open + Vector3.Cross(Vector3.up, way) * 1.2f); for (int i = 0; i < stick.S.Length; i++) { var g = stick.S[i]; g.S = SegState.Burning; g.Heat = 1f; stick.S[i] = g; }
                var metal = inv.MakeBundle(open - Vector3.Cross(Vector3.up, way) * 1.2f, new List<object> { "magazine", "reeds" }); var light = inv.MakeBundle(open - Vector3.Cross(Vector3.up, way) * 0.6f, new List<object> { "reeds" });
                bool burn0 = stick.AnyBurning; yield return Seconds(1f); var s1 = stick.Mid; var l1 = log.Mid; var m1 = metal.Go.position; var b1 = light.Go.position; yield return Seconds(2f); float vs = Flat(stick.Mid - s1).magnitude / 2f, vl = Flat(log.Mid - l1).magnitude / 2f, vm = Flat(metal.Go.position - m1).magnitude / 2f, vb = Flat(light.Go.position - b1).magnitude / 2f; GSw.WaterLevel(log.Mid.x, log.Mid.z, out float lw); bool mw = GSw.WaterLevel(metal.Go.position.x, metal.Go.position.z, out float lm);
                Say($"  12: FORCED 0.8 m/s: a burning stick {vs:0.00} m/s, afloat {stick.Afloat}, burned {burn0} -> {stick.AnyHot} ({fire.WaterOut - out0w} parts put out), wet {stick.Wet:0.00}; a split log {vl:0.00} m/s, afloat {log.Afloat}, its middle {log.Mid.y - lw:0.00} m from the surface; a bundle with a magazine {vm:0.00} m/s, {(mw ? metal.Go.position.y - lm : 9f):0.0} m from the surface; a bundle of reeds {vb:0.00} m/s");
                Check22(stick.Afloat && log.Afloat && Mathf.Abs(vs - 0.72f) < 0.06f && Mathf.Abs(vl - 0.72f) < 0.06f && Mathf.Abs(log.Mid.y - lw) < 0.06f, "12: wood floats and goes at 0.9 of the flow"); Check22(burn0 && !stick.AnyHot && stick.Wet > 0.3f, "12: fire goes out in the water, the wood is soaked"); Check22(Mathf.Abs(vm - 0.16f) < 0.05f && mw && metal.Go.position.y < lm - 0.5f && Mathf.Abs(vb - 0.72f) < 0.06f, "12: metal lies on the bed and rolls at 0.2 of it; reeds float at 0.9");
                { var c = T.Camera.transform.position; var at = log.Mid; Shot("12_afloat", at + new Vector3(2.5f, 2.2f, 2.5f), at, "FORCED: noon; wood, reeds and magazines laid in the lake; the flow set to 0.8 m/s. The burning stick is out; the log and the reeds float"); }
                float tE = Time.time; Vector3 le = log.Mid; float stillT = 0f; while (Time.time - tE < 60f && stillT < 2f) { yield return null; stillT = Flat(log.Mid - le).magnitude < 0.001f ? stillT + Time.deltaTime : 0f; le = log.Mid; } float dEnd = GSw.WaterDepth(le.x, le.z); Say($"  12: the log stops after {Time.time - tE:0} s, at ({le.x:0.0}, {le.z:0.0}), in {dEnd:0.00} m of water, afloat {log.Afloat}"); Check22(stillT >= 2f && dEnd > 0f, "12: it stops at the edge and does not go under the ice");
                var rig = SwarmRig.I; if (!rig) { Say("  12: NOT TESTED: no small machines in this world now"); }
                else
                {
                    rig.Clear(); int dark0 = rig.WentDark; int k = rig.Spawn(new Vector3(open.x, GSw.SurfaceHeight(open.x, open.z), open.z), 0f); yield return Seconds(1f); bool dead = k >= 0 && !rig.IsAlive(k); bool lies = rig.LastCorpse(out var c1, out _); yield return Seconds(2f); rig.LastCorpse(out var c2, out float age); GSw.WaterLevel(c2.x, c2.z, out float lc); float vc = Flat(c2 - c1).magnitude / 2f; Say($"  12: a small machine put into the lake: dark {dead} ({rig.WentDark - dark0}); its body {vc:0.00} m/s, {c2.y - lc:0.00} m from the surface, {age:0.0} s old (it is gone after {rig.settings.corpseS:0} s, as on land)"); Check22(dead && lies && Mathf.Abs(vc - 0.56f) < 0.06f && c2.y > lc - 0.5f, "12: a small machine goes dark in the water, and its body floats off at 0.7 of the flow");
                    // the water is a wall: ten on the bank, he in the lake
                    FlowB(Vector2.zero); rig.Clear(); yield return PutSw(cam, lakeB, toBank); body.Stamina = 100f; var bankAt = lakeB + toBank * (bank + 6f); int made = 0; for (float more = 6f; more <= 20f && made == 0; more += 2f) { bankAt = lakeB + toBank * (bank + more); made = rig.SpawnGroup(bankAt, -toBank, 10, SwarmRig.Shape.Clump); } int dark1 = rig.WentDark; rig.FollowPlayer = true; float deepest = 0f, near = 99f, tW = Time.time; while (Time.time - tW < 15f) { for (int i = 0; i < rig.Count; i++) if (rig.IsAlive(i)) { deepest = Mathf.Max(deepest, GSw.WaterDepth(rig.Pos[i].x, rig.Pos[i].z)); near = Mathf.Min(near, Flat(rig.Pos[i] - pl.position).magnitude); } yield return null; }
                    if (made == 0) Say("  12: NOT TESTED on this lake: no room for ten machines on the bank within 20 m"); else { Say($"  12: {made} small machines on the bank {Flat(bankAt - lakeB).magnitude - bank:0} m from the water, he swims {w.Swimming}, 15 s: the deepest any stood {deepest:0.00} m, the nearest to him {near:0.0} m, gone dark {rig.WentDark - dark1}, alive {rig.Alive}; steps into the water refused {rig.KeptDry}"); Check22(made > 0 && rig.WentDark == dark1 && deepest <= ws.smallDiesM, "12: the water is a wall to them: none walks in"); } rig.Clear();
                }
                inv.ClearBundles();
            }

            // ===== 7. safe ice =====
            {   // FORCED: the ice on his way (east, or where a floe lies) is made 5.5 cm thick, so that it must crack wherever he stands on it; once with the rule as built, once with the rule off
                Vector3 to7 = Vector3.right; bool floe = FloeB(lakeB, to7, out float m7); for (int k = 0; k < 36 && !floe; k++) { to7 = Quaternion.Euler(0f, k * 10f, 0f) * Vector3.forward; floe = FloeB(lakeB, to7, out m7); }
                if (!floe) Say("  7: NOT TESTED on this lake: no way from it leads onto ice; every edge near it is land"); else {
                Say($"  7: he swims {Mathf.Atan2(to7.x, to7.z) * Mathf.Rad2Deg:0} degrees from north, the floe begins after {m7:0.0} m");
                ThinIce ti = Object.FindAnyObjectByType<ThinIce>(); var gd = ti.Ground; var was7 = new Dictionary<Vector2Int, float>(); gd.Nearest(lakeB.x, lakeB.z, out int ci, out int cj); int far = Mathf.CeilToInt(40f / gd.Cell);
                for (int j = cj - far; j <= cj + far; j++) for (int i = ci - far; i <= ci + far; i++) if (Vector2.Dot(new Vector2(i - ci, j - cj), new Vector2(to7.x, to7.z)) >= 0f && Mathf.Abs((i - ci) * to7.z - (j - cj) * to7.x) * gd.Cell <= 5f && gd.InRange(i, j) && gd.HasWater(i, j) && gd.IceAt(i, j) >= GroundData.MinWalkIce) { was7[new Vector2Int(i, j)] = gd.IceAt(i, j); gd.ChangeIce(i, j, 0.055f - gd.IceAt(i, j)); }
                float Was(Vector3 p) { gd.Nearest(p.x, p.z, out int i, out int j); return was7.TryGetValue(new Vector2Int(i, j), out float t) ? t * 100f : -1f; }
                float safe0 = ws.outSafeS; float[] first = { -1f, -1f }; bool[] stood = { false, false };
                for (int leg = 0; leg < 2; leg++)
                {
                    if (leg == 1) { yield return PutSw(cam, lakeB, to7); int gone = System.Linq.Enumerable.Count(was7, k => gd.IceAt(k.Key.x, k.Key.y) < GroundData.MinWalkIce), b7 = ti.Breaks; foreach (var q in was7.Keys) gd.ChangeIce(q.x, q.y, 0.055f - gd.IceAt(q.x, q.y)); yield return Seconds(1f); Say($"  7: FORCED: he is back in the lake, then the ice the first leg broke ({gone} points) is laid again, 5.5 cm; a second later {System.Linq.Enumerable.Count(was7, k => gd.IceAt(k.Key.x, k.Key.y) < GroundData.MinWalkIce)} points are open, {ti.Breaks - b7} breaks"); } // he has to be away first: laid while he is in the hole it lifts him, cracks and breaks again
                    ws.outSafeS = leg == 0 ? safe0 : 0f; yield return PutSw(cam, lakeB, to7); var from7 = pl.position; int c0 = act.ClimbedOut, k0 = ti.Cracks; float outT = -1f, iceCm = -1f;
                    yield return UntilSw(cam, () => to7, 50f, () => { if (act.ClimbedOut > c0 && act.Now == MoveAct.Act.None) { outT = Time.time; ti.IceUnder(pl.position, out iceCm); } return outT > 0f; }); var at7 = pl.position; stood[leg] = outT > 0f && iceCm > 0f;
                    if (ti.Cracks > k0) first[leg] = Time.time - outT; while (outT > 0f && first[leg] < 0f && Time.time - outT < 5f) { yield return null; if (ti.Cracks > k0) first[leg] = Time.time - outT; }
                    Say($"  7: FORCED ice 5.5 cm ({was7.Count} points; the land's own was {Was(at7):0.0} cm where he came out, {Was(at7 + to7 * 0.5f):0.0} cm half a metre on, {Was(at7 + to7):0.0} cm a metre on), {(leg == 0 ? $"the rule as built ({safe0:0.0} s)" : "FORCED: the rule off (0 s)")}: out over the edge {outT > 0f} at ({at7.x:0.0}, {at7.z:0.0}), {Vector3.Dot(Flat(at7 - lakeB), to7):0.0} m on his way and {Vector3.Cross(to7, Flat(at7 - lakeB)).y:0.0} m to the side of it, began at ({from7.x:0.0}, {from7.z:0.0}), {act.ClimbedOut - c0} climbs, stands on {iceCm:0.0} cm; the first crack {(first[leg] < 0f ? "never in 5 s" : $"{first[leg]:0.00} s after he stood")}");
                    { float t = Time.time; while (ti.Pending && Time.time - t < 5f) yield return null; } yield return Seconds(0.5f);
                }
                ws.outSafeS = safe0; Check22(stood[0] && first[0] >= safe0 - 0.1f && first[0] <= safe0 + 0.6f, "7: thin ice he has just climbed onto holds for 2 s, and cracks then"); Check22(stood[1] && first[1] >= 0f && first[1] < 0.6f, "7: with the rule off the same ice cracks at once: it is the rule that held it");
                yield return PutSw(cam, lakeB, to7); foreach (var q in was7) gd.ChangeIce(q.Key.x, q.Key.y, q.Value - gd.IceAt(q.Key.x, q.Key.y)); }
            }

            // ===== 3. no strength left, near an edge =====
            { yield return PutSw(cam, lakeB + toEdge * (edge - 1.9f), toEdge); yield return Seconds(0.3f); body.Stamina = 0.5f; cb30.Health = 100f; float t = Time.time, dipped = 9f, inT = -1f, hpIn = 100f, tOut = -1f; int outs = act.ClimbedOut; ZeroSw();
              while (!w.Under && Time.time - t < 3f) yield return null; bool went = w.Under; inT = Time.time; hpIn = cb30.Health; yield return Seconds(1f); float lost = hpIn - cb30.Health; dipped = HeadB; float v0 = Flat(pl.position).magnitude; ViewB("3_under", "noon; put by the ice edge, strength set to 0.5; still water; no strength left, his head is under");
              yield return UntilSw(cam, () => toEdge, 6f, () => { if (w.Under) dipped = Mathf.Min(dipped, HeadB); return !w.Swimming && act.Now == MoveAct.Act.None && w.Grounded; }); tOut = Time.time - inT; bool alive = cb30.Health > 0f; bool up = !w.Under && !w.Swimming; yield return Seconds(5f);
              Say($"  3: FORCED strength 0.5, 1.9 m from an edge: under {went}; {lost:0.0} health lost in the first second (the cold's own beside it); his head at the lowest {dipped:0.00} m; W at the edge: out {up} after {tOut:0.0} s, health {cb30.Health:0}, 5 s later strength {body.Stamina:0}; under the ice in {underIceSw} frames, the camera under in {camUnderSw}");
              Check22(went && lost > ws.underHealth - 1.5f && lost < ws.underHealth + 4f && dipped < -0.05f, "3: no strength: his head goes under and he loses 12.5 health a second"); Check22(alive && up && underIceSw == 0 && camUnderSw == 0, "3: he still gets out over the edge, never under the ice, the camera never under"); Check22(body.Stamina > 1f, "3: out of the water his strength comes back"); }

            // ===== 10. the rivers =====
            for (int s = 1; s <= 3; s++) { var vm = s == T.Seed ? T.Gen.Valley : new ValleyMap(s, T.Gen.Shape.valley); Say($"  10: seed {s}, metres of running water by depth: {vm.RiverCount(ws, h)}"); Say($"  10: seed {s}, THE LAND: the drawn water climbs more than 0.1 m down a river: {vm.ClimbCount(0.1f)}"); yield return null; }

            // ===== 9. a real river =====
            FlowB(null);
            if (T.Gen.Valley.FindRiver(new Vector2(r.SpawnAt.x, r.SpawnAt.z), 0.6f, 0.1f, out var rv, out float rd))
            {
                var q = new Vector3(rv.x, 0f, rv.y); yield return PutSw(cam, q, Vector3.forward); yield return Seconds(4f); yield return PutSw(cam, q, Vector3.forward); cb30.Health = 100f; float hw = w.WaterHere; var fl = GSw.Flow(q.x, q.z); var p0 = pl.position; yield return Seconds(3f); var mv = Flat(pl.position - p0); Say($"  9: the nearest open river (no lake) 0.6 m deep or more: ({q.x:0}, {q.z:0}), {Flat(q - r.SpawnAt).magnitude:0} m from the crash, {rd:0.00} m by the map, {hw:0.00} m under him; flow {fl.magnitude:0.00} m/s toward ({fl.normalized.x:0.00}, {fl.normalized.y:0.00}); no key for 3 s: moved {mv.magnitude:0.00} m toward ({mv.normalized.x:0.00}, {mv.normalized.z:0.00}); swept {w.Swept}, swims {w.Swimming}");
                GSw.WaterLevel(q.x, q.z, out float l0); var dn = q + new Vector3(fl.x, 0f, fl.y).normalized * 15f; bool dl = GSw.WaterLevel(dn.x, dn.z, out float l1); Say($"  9: the water's level here {l0:0.00}, 15 m down the flow {(dl ? l1.ToString("0.00") : "no water there")}"); Say($"  9: down its own line: {T.Gen.Valley.LineRound(rv, 6, 14, out float rise)} the most it climbs between two points of the river {rise:0.00} m (lakes, L, left out: a lake that stands higher is counted in part 10)"); Check22(fl.magnitude >= ws.flowMin * ws.flowEdge - 0.01f && rise <= 0.05f, "9: a real river flows, and downhill along its line"); ViewB("9_river", "noon; put into the river by the gate; the flow is the land's own, no key");
            }
            else Say("  9: NOT TESTED: no open river 0.6 m deep on this land");

            // ===== 11. he drowns (last: he dies) =====
            { yield return PutSw(cam, lakeB, toEdge); yield return Seconds(2f); yield return PutSw(cam, lakeB, toEdge); cb30.Health = 100f; body.Stamina = 0.2f; float t = Time.time; while (!w.Under && Time.time - t < 3f) yield return null; t = Time.time; while (!cb30.Dying && Time.time - t < 15f) yield return null; Say($"  11: FORCED strength 0.2 in the middle of the lake: dead {Time.time - t:0.0} s after he went under, cause '{cb30.Cause}'"); Check22(cb30.Dying && cb30.Cause == "you drowned" && Time.time - t < 8.2f && Time.time - t > 5f, "11: he drowns in about 8 s from full health"); }
            watchSw = false; GateInput.End(); Pump32(false); Say($"  the gate's own: W pressed again {keyLost} times"); Say($"RESULT cwSwimB seed {T.Seed}: {(fails22 == 0 ? "PASS" : fails22 + " RED")}"); Done(fails22 == 0 ? 0 : 1);
        }
    }
}
