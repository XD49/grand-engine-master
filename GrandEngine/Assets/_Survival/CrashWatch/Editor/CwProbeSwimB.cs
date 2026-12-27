using System.Collections;
using System.Collections.Generic;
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
        static readonly Vector3 lakeB = new Vector3(27f, 0f, 52f); // the deep lake of seed 1 (step A's rows 9 to 17)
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
        static void FlowB(Vector2? v) { var g = GSw; if (v == null) g.FlowOf = T.Gen.Valley.Flow; else { var f = v.Value; g.FlowOf = (x, z) => f; } }

        static IEnumerator RunSwB()
        {
            fails22 = 0; keyLost = 0; yield return Up6(); var r = CrashWatchRig.I;
            { float t = Time.time; while ((WorldPlayer.I == null || !WorldPlayer.I.Rig || !WorldPlayer.I.Rig.Mix || CrashWatchPatrol.I == null || !CrashWatchPatrol.I.Armed || CrashWatchSleepers.Made.Count == 0) && Time.time - t < 240f) yield return null; }
            cb30 = Object.FindAnyObjectByType<ColdBody>(); var act = T.Player.GetComponent<MoveAct>(); pre = $"swimb_seed{seed}_"; var w = T.Player; var pl = w.transform; var body = WorldPlayer.I.Rig.Body; var cam = T.Camera; var ws = WaterSettings.Live; float h = w.Settings.height;
            Say($"=== WATER-1 step B, his own body, seed {T.Seed} ==="); Check22(act && cb30 && body && CrashWatchSleepers.Made.Count > 0, "the world, his body and the sleepers are up"); if (fails22 > 0) { Done(1); yield break; }
            pw0 = set.patrolAfterWakeS; pa0 = set.patrolAfterAxeS; r.S.patrolAfterWakeS = r.S.patrolAfterAxeS = 1e7f; O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 12f));
            Say("  FORCED in the whole run: no patrol comes; the clock at 12:00; every start place; warmth back to 100 at every start (never held); 30 frames a game second");
            Say($"  the numbers: strength {ws.swimStamina}/s, under {ws.underHealth} health/s at {ws.underMs} m/s, wet from {ws.wetFrom}, flow {ws.flowK} x root of the slope ({ws.flowMin} to {ws.flowMax}), edge {ws.flowEdge}, push at the waist {ws.pushWaist}, swept at {ws.sweepMs} m/s after {ws.sweepS} s, lets go after {ws.letGoS} s, logs {ws.logFlow}, safe ice {ws.outSafeS} s; his height {h}");
            Time.captureFramerate = 30; yield return Seconds(1f); Pump32(true); GateInput.Begin(); yield return null; yield return null; yield return GateInput.Click(); yield return null;
            var fire = Object.FindAnyObjectByType<WoodFireRig>(); var inv = Object.FindAnyObjectByType<LoopInventory>(); var gun = CrashWatchPatrol.I.Gun; var patrol = CrashWatchPatrol.I;

            yield return PutSw(cam, lakeB, Vector3.forward); yield return Seconds(2f);
            float edge = EdgeB(lakeB, out var toEdge, false), bank = EdgeB(lakeB, out var toBank, true); bool haveW = FindDepthB(lakeB, 1.02f, 1.2f, 0.5f, out var waistAt), haveK = FindDepthB(lakeB, 0.3f, 0.48f, 0.5f, out var kneeAt), haveT = FindDepthB(lakeB, 0.6f, 0.9f, 0.5f, out var thighAt);
            Say($"  the lake at ({lakeB.x:0}, {lakeB.z:0}) is {DepthB:0.00} m deep; nearest edge {edge:0.0} m, nearest land {bank:0.0} m; waist-deep place {(haveW ? waistAt.ToString("0.0") : "NONE")}, below the knee {(haveK ? kneeAt.ToString("0.0") : "NONE")}, thigh {(haveT ? thighAt.ToString("0.0") : "NONE")}");
            Check22(w.Swimming && haveW && haveK && haveT && bank < 60f, "the places are there"); if (!haveW || !haveK || !haveT || bank >= 60f) { GateInput.End(); Pump32(false); Say($"RESULT cwSwimB seed {T.Seed}: {fails22} RED"); Done(1); yield break; }
            bool FlowStill() => w.FlowHere.magnitude < 0.01f; Check22(FlowStill(), "0: the lake is still water");

            // ===== 1. wet =====
            var dry = lakeB + toBank * (bank + 2f); yield return PutSw(cam, dry, -toBank); w.Wet = 0f; float under = 0f, atKnee = -1f; float deep0 = ws.wetFrom * h;
            yield return UntilSw(cam, () => -toBank, 15f, () => { if (atKnee < 0f) { if (w.WaterHere <= deep0) under = Mathf.Max(under, w.Wet); else atKnee = w.Wet; } return w.Swimming; });
            Say($"  1: walked in from the bank: wet {under:0.00} at the most below the knee, {atKnee:0.00} in the first frame past it"); Check22(atKnee > 0.99f && under < 0.99f, "1: past the knee he is soaked at once, below it not yet");

            // ===== 2. strength =====
            yield return PutSw(cam, lakeB, toEdge); body.Stamina = 100f; yield return null; float s0 = body.Stamina, t0 = Time.time; yield return Seconds(10f); float still = (s0 - body.Stamina) / (Time.time - t0);
            s0 = body.Stamina; t0 = Time.time; yield return UntilSw(cam, () => Quaternion.Euler(0f, (Time.time - t0) * 60f, 0f) * toEdge, 6f, () => false); float going = (s0 - body.Stamina) / (Time.time - t0);
            Say($"  2: strength lost {still:0.00}/s keeping still for 10 s, {going:0.00}/s swimming for 6 s (still in the water {w.Swimming})"); Check22(Mathf.Abs(still - ws.swimStamina) < 0.05f && Mathf.Abs(going - ws.swimStamina) < 0.05f && w.Swimming, "2: it costs 1 a second, moving or not");
            yield return PutSw(cam, waistAt, toBank); body.Stamina = 50f; yield return Seconds(6f); Say($"  2: standing past the waist ({w.WaterHere:0.00} m, swimming {w.Swimming}) for 6 s: strength 50 -> {body.Stamina:0.0}"); Check22(!w.Swimming && w.WaterHere > ws.waist * h && Mathf.Abs(body.Stamina - 50f) < 0.2f, "2: nothing comes back past the waist, nothing is lost standing");
            yield return PutSw(cam, thighAt, toBank); body.Stamina = 50f; yield return Seconds(6f); Say($"  2: the same at the thigh ({w.WaterHere:0.00} m): 50 -> {body.Stamina:0.0}"); Check22(body.Stamina > 51f, "2: at the thigh it comes back as on land");

            // ===== 8. jump and dodge =====
            { int j0 = act.Jumps, d0 = act.Dives; GateInput.Hold(Key.Space, true); yield return Seconds(0.15f); GateInput.Hold(Key.Space, false); yield return Seconds(0.5f); int jIn = act.Jumps - j0; GateInput.Hold(Key.W, true); yield return Seconds(0.2f); GateInput.Hold(Key.LeftCtrl, true); yield return Seconds(0.15f); GateInput.Hold(Key.LeftCtrl, false); GateInput.Hold(Key.W, false); yield return Seconds(0.5f); int dIn = act.Dives - d0;
              yield return PutSw(cam, kneeAt, toBank); body.Stamina = 100f; j0 = act.Jumps; GateInput.Hold(Key.Space, true); yield return Seconds(0.15f); GateInput.Hold(Key.Space, false); yield return Seconds(0.8f);
              Say($"  8: at the thigh {jIn} jumps, {dIn} dodges; below the knee ({w.WaterHere:0.00} m) {act.Jumps - j0} jump"); Check22(jIn == 0 && dIn == 0 && act.Jumps - j0 == 1, "8: no jump and no dodge past the knee; below it he jumps"); }

            // ===== 4. the rifle =====
            yield return PutSw(cam, dry, -toBank); patrol.ProbeHands(true); yield return Seconds(1f); int mag = gun.InMag; bool out0 = gun.enabled; GateInput.Mouse(true); yield return Seconds(0.25f); GateInput.Mouse(false); yield return Seconds(0.5f); int mag1 = gun.InMag, spare = patrol.PackMags, drop0 = gun.ReloadsDropped;
            GateInput.Hold(Key.R, true); yield return null; yield return null; GateInput.Hold(Key.R, false); yield return Seconds(0.2f); bool rel = gun.Reloading; { var q = lakeB; T.Player.Place(q, 0f); } yield return Seconds(0.6f);
            bool sw = w.Swimming, away = !gun.enabled, relOff = !gun.Reloading; GateInput.Mouse(true); yield return Seconds(0.4f); GateInput.Mouse(false); yield return Seconds(4f); int mag2 = gun.InMag;
            Say($"  4: on the bank the rifle is out ({out0}) and fires ({mag} -> {mag1}), a reload is begun ({rel}); FORCED into the lake: swims {sw}, the rifle on his back {away}, the reload dropped {relOff} ({gun.ReloadsDropped - drop0}); the mouse pressed, 4 s later {mag2} in it, {patrol.PackMags} magazines in the pack (were {spare})");
            Check22(out0 && mag1 < mag && rel && sw && away && relOff && mag2 == mag1 && patrol.PackMags == spare, "4: swimming: on his back, no shot, the reload dropped and no round or magazine lost");
            ViewSw("4_swims_rifle_on_back", "swimming, the rifle on his back"); yield return PutSw(cam, dry, -toBank); yield return Seconds(1f); mag = gun.InMag; GateInput.Mouse(true); yield return Seconds(0.25f); GateInput.Mouse(false); yield return Seconds(0.3f); Say($"  4: on the bank again: out {gun.enabled}, {mag} -> {gun.InMag}"); Check22(gun.enabled && gun.InMag < mag, "4: out of the water it is in his hands and fires");

            // ===== 5. what he carries =====
            for (int pass = 0; pass < 4; pass++)
            {
                bool wood = pass % 2 == 0, fall = pass > 1; string what = wood ? "wood" : "the core"; SwarmSleeper sl = null; WoodPiece piece = null;
                yield return PutSw(cam, r.SpawnAt + Vector3.right * 3f, Vector3.forward); yield return Seconds(2f);
                if (wood) { float near = -1f; bool got = false; var pcs = new List<WoodPiece>(fire.W.Pieces); pcs.RemoveAll(p => p == null || p.Held || p.Carried || p.AnyHot); float Off(WoodPiece p) => Flat((p.A + p.B) * 0.5f - pl.position).magnitude; pcs.Sort((a, b) => Off(a).CompareTo(Off(b))); foreach (var p in pcs) { near = Off(p); if (fire.TakeIntoHand(p)) { piece = p; got = true; break; } } Say($"  5: FORCED: {(got ? $"the {piece.Name} from {near:0} m off is in his hands" : "NO WOOD TAKEN")}"); }
                else { sl = CrashWatchSleepers.Made[0]; sl.Refreeze(); while (inv.Inv.CountOf("core") > 0) inv.TakeOne("core"); sl.TakeNow(pl); Say($"  5: FORCED: the first sleeper's core is given to him, {inv.Inv.CountOf("core")} in the pack"); }
                bool had = w.HasCargo; int lg = w.LetGos;
                if (!fall)
                {
                    yield return PutSw(cam, dry, -toBank); yield return Seconds(1f); float stopT = -1f, goT = -1f, stopD = 0f; bool swam = false; had = w.HasCargo;
                    yield return UntilSw(cam, () => -toBank, 40f, () => { bool stop = w.HasCargo && w.FlatVelocity.magnitude < 0.02f && Mathf.Abs(Mathf.DeltaAngle(cam.Yaw, Mathf.Atan2(-toBank.x, -toBank.z) * Mathf.Rad2Deg)) < 20f && GateInput.Down(Key.W) && w.WaterHere > 0.3f; if (stop && stopT < 0f) { stopT = Time.time; stopD = w.WaterHere; } if (!stop && w.HasCargo) stopT = -1f; if (w.LetGos > lg && goT < 0f) goT = Time.time; if (w.HasCargo && w.Swimming) swam = true; return w.Swimming; });
                    Say($"  5: {what}, W into the lake: in his hands or pack {had}; stopped at {stopD:0.00} m, let go {(stopT > 0f ? goT - stopT : -1f):0.00} s later ('{w.LetGoWhy}'), then swims {w.Swimming}"); Check22(had && w.LetGos == lg + 1 && stopT > 0f && stopD < ws.swimFrom * h && Mathf.Abs(goT - stopT - ws.letGoS) < 0.15f && w.Swimming && !swam && !w.HasCargo, $"5: with {what} he stops at the chest, and pushing on for {ws.letGoS} s lets it go");
                }
                else
                {
                    yield return PutSw(cam, lakeB + toEdge * (edge + 1.5f), -toEdge); had = w.HasCargo; T.Player.Teleport(new Vector3(lakeB.x, pl.position.y + 1.5f, lakeB.z), 0f); yield return Seconds(1.2f); Say($"  5: {what}, FORCED: dropped into deep water: had it {had}; swims {w.Swimming}, let go ('{w.LetGoWhy}') {w.LetGos - lg}"); Check22(had && w.Swimming && !w.HasCargo && w.LetGos == lg + 1, $"5: fallen in, he lets go of {what} at once");
                }
                yield return Seconds(1f);
                if (!wood) { bool lv = GSw.WaterLevel(sl.DropAt.x, sl.DropAt.z, out float l5); Say($"  5: the core: out of the pack {inv.Inv.CountOf("core") == 0}, seen {sl.CoreShown}, afloat {sl.Afloat}, {(lv ? sl.CorePos.y - l5 : 9f):0.00} m over the water, {Flat(sl.DropAt - pl.position).magnitude:0.0} m from him"); Check22(inv.Inv.CountOf("core") == 0 && sl.Dropped && sl.CoreShown && sl.Afloat && lv && Mathf.Abs(sl.CorePos.y - l5) < 0.1f, "5: the core floats low and is not in the pack"); if (pass == 1) ViewSw("5_core_afloat", "the core he let go of floats (the crosshair is where he looked, not on it)"); }
                else Say($"  5: the {piece?.Name}: in his hands {piece != null && piece.Held}; it lies at ({(piece != null ? (piece.A.x + piece.B.x) * 0.5f : 0f):0.0}, {(piece != null ? (piece.A.z + piece.B.z) * 0.5f : 0f):0.0})  (floating wood is the next part, not built yet)");
            }

            // ===== 6. the current, FORCED =====
            foreach (float f in new[] { 0.8f }) foreach (int where in new[] { 0, 1, 2 })
            {
                var at = where == 0 ? kneeAt : where == 1 ? waistAt : lakeB; yield return PutSw(cam, at, toBank); FlowB(new Vector2(f, 0f)); yield return null; yield return null; float want = where == 2 ? 1f : Walker.PushShare(ws, w.WaterHere / h) * f; if (where == 2) want = f; var p0 = pl.position; float dep = w.WaterHere; float wait = where == 1 ? 0.5f : 2f; yield return Seconds(wait); float ms = (pl.position.x - p0.x) / wait; FlowB(null);
                Say($"  6: FORCED flow {f} m/s east, no key, {(where == 0 ? "below the knee" : where == 1 ? "past the waist" : "swimming")} ({dep:0.00} m): moved {ms:0.00} m/s, the rule says {want:0.00}; swept {w.Swept}"); Check22(Mathf.Abs(ms - want) < 0.12f, $"6: the push {(where == 0 ? "below the knee is none" : where == 1 ? "past the waist" : "when he swims is the whole flow")}");
            }
            { yield return PutSw(cam, waistAt, toBank); int sw0 = w.Sweeps; FlowB(new Vector2(toBank.x, toBank.z) * 1.5f); float tS = Time.time, at = -1f; while (Time.time - tS < 3f && at < 0f) { if (w.Swept) at = Time.time - tS; yield return null; } bool swims = w.Swimming; float shallow = 9f; tS = Time.time; while (Time.time - tS < 25f && w.Swept) { shallow = Mathf.Min(shallow, w.WaterHere); yield return null; } yield return Seconds(0.3f);
              Say($"  6: FORCED flow 1.5 m/s toward the bank, he stands past the waist: swept after {at:0.00} s (swims {swims}); carried in to {shallow:0.00} m, then he stands {!w.Swimming} in {w.WaterHere:0.00} m"); Check22(w.Sweeps == sw0 + 1 && Mathf.Abs(at - ws.sweepS) < 0.2f && swims, "6: past the waist fast water takes him off his feet after 1 s"); Check22(!w.Swimming && shallow < ws.knee * h + 0.1f, "6: he finds his feet below the knee"); FlowB(null); }
            { var sl = CrashWatchSleepers.Made[0]; Check22(sl.Dropped, "6: the core is still where it was let go"); if (sl.Dropped) { var c0 = sl.DropAt; bool afl = sl.Afloat; FlowB(new Vector2(-toEdge.x, -toEdge.z) * 0.8f); yield return Seconds(2f); float ms = Flat(sl.DropAt - c0).magnitude / 2f; FlowB(null); Say($"  6: the core in FORCED 0.8 m/s: afloat {afl}, {ms:0.00} m/s"); Check22(afl && Mathf.Abs(ms - 0.8f * ws.logFlow) < 0.06f, "6: the core goes with the current at 0.9 of it"); } }

            // ===== 7. safe ice =====
            { ThinIce ti = Object.FindAnyObjectByType<ThinIce>(); float firstCrack = -1f, outT = -1f; yield return PutSw(cam, new Vector3(27f, 0f, 52f), Vector3.right); int c0 = act.ClimbedOut, k0 = ti.Cracks; float iceCm = -1f;
              yield return UntilSw(cam, () => Vector3.right, 45f, () => { if (outT < 0f && act.ClimbedOut > c0 && act.Now == MoveAct.Act.None) { outT = Time.time; ti.IceUnder(pl.position, out iceCm); k0 = ti.Cracks; } if (outT > 0f && firstCrack < 0f && ti.Cracks > k0) firstCrack = Time.time - outT; return outT > 0f && Time.time - outT > 0.3f; }); { float t = Time.time; while (Time.time - t < 4f) { if (firstCrack < 0f && ti.Cracks > k0) firstCrack = Time.time - outT; yield return null; } }
              Say($"  7: out over the ice edge to the east onto {iceCm:0.0} cm, then he stands still there: the first crack {(firstCrack < 0f ? "never in 4 s" : $"after {firstCrack:0.00} s")}"); Check22(outT > 0f && (firstCrack < 0f || firstCrack >= ws.outSafeS - 0.1f), "7: ice he has just climbed onto holds for 2 s"); }

            // ===== 3. no strength left, near an edge =====
            { yield return PutSw(cam, lakeB + toEdge * (edge - 1.9f), toEdge); yield return Seconds(0.3f); body.Stamina = 0.5f; cb30.Health = 100f; float t = Time.time, dipped = 9f, inT = -1f, hpIn = 100f, tOut = -1f; int outs = act.ClimbedOut; ZeroSw();
              while (!w.Under && Time.time - t < 3f) yield return null; bool went = w.Under; inT = Time.time; hpIn = cb30.Health; yield return Seconds(1f); float lost = hpIn - cb30.Health; dipped = HeadB; float v0 = Flat(pl.position).magnitude; ViewSw("3_under", "FORCED: strength set to 0.5; no strength left, his head is under");
              yield return UntilSw(cam, () => toEdge, 6f, () => { if (w.Under) dipped = Mathf.Min(dipped, HeadB); return !w.Swimming && act.Now == MoveAct.Act.None && w.Grounded; }); tOut = Time.time - inT; bool alive = cb30.Health > 0f; bool up = !w.Under && !w.Swimming; yield return Seconds(5f);
              Say($"  3: FORCED strength 0.5, 1.9 m from an edge: under {went}; {lost:0.0} health lost in the first second (the cold's own beside it); his head at the lowest {dipped:0.00} m; W at the edge: out {up} after {tOut:0.0} s, health {cb30.Health:0}, 5 s later strength {body.Stamina:0}; under the ice in {underIceSw} frames, the camera under in {camUnderSw}");
              Check22(went && lost > ws.underHealth - 1.5f && lost < ws.underHealth + 4f && dipped < -0.05f, "3: no strength: his head goes under and he loses 12.5 health a second"); Check22(alive && up && underIceSw == 0 && camUnderSw == 0, "3: he still gets out over the edge, never under the ice, the camera never under"); Check22(body.Stamina > 1f, "3: out of the water his strength comes back"); }

            // ===== 10. the rivers =====
            for (int s = 1; s <= 3; s++) { var vm = s == T.Seed ? T.Gen.Valley : new ValleyMap(s, T.Gen.Shape.valley); Say($"  10: seed {s}, metres of running water by depth: {vm.RiverCount(ws, h)}"); yield return null; }

            // ===== 9. a real river =====
            if (T.Gen.Valley.FindRiver(new Vector2(r.SpawnAt.x, r.SpawnAt.z), 0.7f, 0.1f, out var rv, out float rd))
            {
                var q = new Vector3(rv.x, 0f, rv.y); yield return PutSw(cam, q, Vector3.forward); yield return Seconds(4f); yield return PutSw(cam, q, Vector3.forward); cb30.Health = 100f; float hw = w.WaterHere; var fl = GSw.Flow(q.x, q.z); var p0 = pl.position; yield return Seconds(3f); var mv = Flat(pl.position - p0); Say($"  9: the nearest open river 0.7 m deep or more: ({q.x:0}, {q.z:0}), {Flat(q - r.SpawnAt).magnitude:0} m from the crash, {rd:0.00} m by the map, {hw:0.00} m under him; flow {fl.magnitude:0.00} m/s toward ({fl.normalized.x:0.00}, {fl.normalized.y:0.00}); no key for 3 s: moved {mv.magnitude:0.00} m toward ({mv.normalized.x:0.00}, {mv.normalized.z:0.00}); swept {w.Swept}, swims {w.Swimming}");
                GSw.WaterLevel(q.x, q.z, out float l0); var dn = q + new Vector3(fl.x, 0f, fl.y).normalized * 15f; bool dl = GSw.WaterLevel(dn.x, dn.z, out float l1); Say($"  9: the water's level here {l0:0.00}, 15 m down the flow {(dl ? l1.ToString("0.00") : "no water there")}"); Check22(fl.magnitude >= ws.flowMin * ws.flowEdge - 0.01f && (!dl || l1 <= l0 + 0.05f), "9: a real river flows, and downhill"); ViewSw("9_river", "in a real river, no key pressed");
            }
            else Say("  9: NOT TESTED: no open river 0.7 m deep on this land");

            // ===== 11. he drowns (last: he dies) =====
            { yield return PutSw(cam, new Vector3(27f, 0f, 52f), toEdge); yield return Seconds(2f); yield return PutSw(cam, lakeB, toEdge); cb30.Health = 100f; body.Stamina = 0.2f; float t = Time.time; while (!w.Under && Time.time - t < 3f) yield return null; t = Time.time; while (!cb30.Dying && Time.time - t < 15f) yield return null; Say($"  11: FORCED strength 0.2 in the middle of the lake: dead {Time.time - t:0.0} s after he went under, cause '{cb30.Cause}'"); Check22(cb30.Dying && cb30.Cause == "you drowned" && Time.time - t < 8.2f && Time.time - t > 5f, "11: he drowns in about 8 s from full health"); }
            watchSw = false; GateInput.End(); Pump32(false); Say($"  the gate's own: W pressed again {keyLost} times"); Say($"RESULT cwSwimB seed {T.Seed}: {(fails22 == 0 ? "PASS" : fails22 + " RED")}"); Done(fails22 == 0 ? 0 : 1);
        }
    }
}
