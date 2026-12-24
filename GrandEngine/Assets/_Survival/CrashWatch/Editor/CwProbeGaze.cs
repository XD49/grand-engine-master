using System.Collections;
using GE.Survival.FireScene;
using GE.Survival.WatchBeam;
using GE.Survival.WatchGaze;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.CrashWatch.EditorTools
{
    // WATCH-GAZE step 1: the gaze in the crash world, by a bot. -cw24 -cwSeed N. Bots prove no bugs only; the feel is the director's.
    public static partial class CwProbe
    {
        static bool Cw24 => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cw24") >= 0;
        static IEnumerator Run24()
        {
            fails22 = 0; yield return Up6(); var r = CrashWatchRig.I; var g = GazeRig.I; var wb = WatchBeamRig.I;
            { float t = Time.time; while ((g == null || !g.Ready || wb == null) && Time.time - t < 60f) { g = GazeRig.I; wb = WatchBeamRig.I; yield return null; } }
            if (T == null || r == null || !r.CrashLaid || g == null || !g.Ready || wb == null) { Say($"the gaze did not come up (crash {(r != null && r.CrashLaid)}, gaze {(g != null)}, light {(wb != null)})"); Done(2); yield break; }
            var cb = Object.FindAnyObjectByType<ColdBody>(); var pt = O.Valley.Player.transform; var sp = r.SpawnAt; var S = g.S; var col0 = r.S.beamColour;
            int found = 0, locked = 0, lost = 0, freed = 0, blinded = 0; g.OnFound += _ => found++; g.OnLocked += () => locked++; g.OnLostHim += () => lost++; g.OnFreed += () => freed++; g.OnBlinded += () => blinded++;
            // OFFICE-TRACE-1: prints only (no waits, no moves, no changed checks)
            float trLoss = -1f, trLock = -1f; int trLocks = 0;
            g.OnLostHim += () => { if (trLoss < 0f) trLoss = Time.time; Trace24("the loss", g, r, pt, trLoss, trLock); };
            g.OnLocked += () => { trLocks++; trLock = Time.time; if (trLocks >= 2) Trace24($"lock {trLocks} is made", g, r, pt, trLoss, trLock); };
            Say($"=== WATCH-GAZE step 1, the crash world, seed {T.Seed} ===");
            In5.Begin();
            void Keep() { if (cb) { cb.Warmth = 100f; cb.Health = 100f; } In5.Tick(); }
            IEnumerator Wait(float s) { float until = Time.time + s; while (Time.time < until) { Keep(); yield return null; } }
            IEnumerator Until(System.Func<bool> ok, float max) { float until = Time.time + max; while (Time.time < until && !ok()) { Keep(); yield return null; } }
            float OffXZ() => Flat(pt.position - g.LandAt).magnitude;

            // ---- wandering: the approved search is alone ----
            yield return Wait(1f);
            Check22(g.State == GazeState.Wandering && !r.GazeAim.HasValue && wb.Strength <= 0f && g.Free, $"switched on and not called: the old slow search runs alone (state {g.State}, the pool's strength {wb.Strength:0.00})");

            // ---- an open place with room to run ----
            // GATEFIX-1: the whole run, as far as a sprint can carry him before the light is left (GfRunM), keeps BOTH of the gaze's
            // standing points free (1.6 and 0.9 m, GazeRig.SightFree) at every metre, with room for his body and no metre steeper than GfStepRise,
            // and the flattest-or-downhill way is taken, so his real sprint is fastest
            Vector3 open = sp; Vector3 run = Vector3.forward; bool got = false; float bestRise = 1e9f;
            for (int ring = 0; ring < 4; ring++) for (int a = 0; a < 12; a++)
            {
                var d = Quaternion.Euler(0f, a * 30f, 0f) * Vector3.forward; var q = sp + d * (30f + ring * 10f); if (!T.Ground.Contains(q.x, q.z)) continue; q.y = T.Ground.SurfaceHeight(q.x, q.z);
                if (Physics.CheckCapsule(q + Vector3.up * 0.5f, q + Vector3.up * 1.6f, 0.4f, ~0, QueryTriggerInteraction.Ignore) || !GfBothFree(r, pt, q, out _)) continue; bool flat = true;
                float prevY = q.y; for (float m = 1f; m <= GfRunM && flat; m += 1f) { var w = q + d * m; if (!T.Ground.Contains(w.x, w.z)) { flat = false; break; } w.y = T.Ground.SurfaceHeight(w.x, w.z); bool steep = Mathf.Abs(w.y - prevY) > GfStepRise; prevY = w.y; if (steep || Mathf.Abs(w.y - q.y) > m * 0.25f + 1f || Physics.CheckSphere(w + Vector3.up * 1.2f, 0.5f, ~0, QueryTriggerInteraction.Ignore) || GfRoom(w, pt) != null || !GfBothFree(r, pt, w, out _)) flat = false; }
                if (!flat) continue; var e60 = q + d * 60f; float rise = T.Ground.SurfaceHeight(e60.x, e60.z) - q.y; if (rise < bestRise) { bestRise = rise; open = q; run = d; got = true; }
            }
            if (got) { O.Move.Place(open, Mathf.Atan2(run.x, run.z) * Mathf.Rad2Deg); yield return Wait(0.6f); if (!g.SightFree(pt.position) || !GfBothFree(r, pt, pt.position, out _)) got = false; }
            if (!got) { Check22(false, $"no open place was found near the wreck with {GfRunM:0} m to run and both of the gaze's points (1.6 and 0.9 m) free all the way"); In5.End(); Say($"RESULT cw24 seed {T.Seed}: {fails22} FAILED"); Done(1); yield break; }
            Say($"      the run: {GfRunM:0} m with both points free all the way; the ground {(bestRise >= 0f ? "rises" : "falls")} {Mathf.Abs(bestRise):0.0} m over its first 60 m");
            float yaw = Mathf.Atan2(run.x, run.z) * Mathf.Rad2Deg; O.Move.Place(open, yaw); if (T.Camera) { T.Camera.Yaw = yaw; T.Camera.Pitch = 15f; } yield return Wait(1f);
            Say($"      he stands in the open {Flat(open - sp).magnitude:0} m from the wake spot; the eye is {Vector3.Distance(r.EyeAt, pt.position):0} m off and looks down at {Mathf.Asin((r.EyeAt.y - pt.position.y) / Vector3.Distance(r.EyeAt, pt.position)) * Mathf.Rad2Deg:0} degrees");

            // ---- the call: turn, hold, found, lock ----
            float ang = Vector3.Angle(g.Host.WanderAt - r.EyeAt, pt.position - r.EyeAt); bool c1 = g.Call(pt.position), c2 = g.Call(pt.position); float t0 = Time.time; bool earlyFound = false, wideAll = true;
            while (g.State == GazeState.Turning && Time.time - t0 < 60f) { earlyFound |= g.Found; wideAll &= g.WidthM >= r.S.beamEndWidthM - 0.01f; Keep(); yield return null; }
            float turnS = Time.time - t0; float h0 = Time.time; while (g.State == GazeState.Holding && Time.time - h0 < 30f) { earlyFound |= g.Found; wideAll &= g.WidthM >= r.S.beamEndWidthM - 0.01f; Keep(); yield return null; }
            float holdS = Time.time - h0;
            Check22(c1 && !c2, "a call is taken once; a second call while it is coming is refused");
            Check22(Mathf.Abs(turnS - ang / S.turnDegS) < 0.5f && wideAll && !earlyFound, $"it turned {ang:0.0} degrees in {turnS:0.0} s ({S.turnDegS:0} a second), wide all the way, and he was not found yet");
            Check22(Mathf.Abs(holdS - Mathf.Max(S.settleS, S.foundAfterS - turnS)) < 0.3f && Mathf.Abs(turnS + holdS - Mathf.Max(S.foundAfterS, turnS + S.settleS)) < 0.5f && g.Found && g.State == GazeState.Locked && Mathf.Abs(g.Wanted - S.wantedFound) < 1f && found == 1 && locked == 1, $"it held {holdS:0.0} s, then he was found, {turnS + holdS:0.0} s after the call (Systems: about {S.foundAfterS:0} s): wanted {g.Wanted:0}, state {g.State}");
            yield return Until(() => g.Narrow >= 1f, 5f); yield return Wait(1.5f);
            float gy = T.Ground.SurfaceHeight(pt.position.x, pt.position.z);
            Check22(Mathf.Abs(g.WidthM - S.lockedWidthM) < 0.01f && OffXZ() < 0.5f && Mathf.Abs(g.LandAt.y - pt.position.y) < 0.5f, $"locked: the light is {g.WidthM:0} m wide and lands {OffXZ():0.00} m from his feet, {g.LandAt.y - pt.position.y:+0.00;-0.00} m in height (his feet {pt.position.y - gy:+0.00;-0.00} m from the snow's top; the generator's land there is {T.Gen.Height(pt.position.x, pt.position.z) - gy:+0.0;-0.0} m off)");
            Check22((wb.LandAt - g.LandAt).magnitude < 0.01f && wb.Strength > 0.99f && r.GazeAim.HasValue && (r.BeamLandAt - g.LandAt).magnitude < 0.5f, $"Coder 2's light is set there at full strength, and the ribbon runs to the same place (the day dims to {wb.DimNow:0.00}, daylight {wb.Day:0.00})");
            float w0 = g.Wanted; yield return Wait(5f); Check22(g.Sees == GazeSees.Well && Mathf.Abs(g.Wanted - w0 - 5f * S.riseWell) < 0.3f, $"seen well for 5 s: wanted {w0:0.0} -> {g.Wanted:0.0}");

            // ---- a walk never shakes it ----
            int notLocked = 0; float far = 0f; var from = pt.position; In5.Hold(Key.W, true); { float t = Time.time; while (Time.time - t < 15f) { if (T.Camera) T.Camera.Yaw = yaw; if (g.State != GazeState.Locked) notLocked++; far = Mathf.Max(far, OffXZ()); Keep(); yield return null; } }
            float walkMs = Flat(pt.position - from).magnitude / 15f;
            Check22(notLocked == 0 && far < S.lockedWidthM * 0.5f, $"a 15 s walk ({walkMs:0.00} m a second): locked all the way, he was never more than {far:0.0} m from its middle{(notLocked > 0 ? $"; LOST: {g.LostBy}" : "")}");
            // ---- a sprint leaves it ----
            // GATEFIX-1 (Lead 12-25, THE GATE FOLLOWS THE GAME): a relock at any time within the whole wait on the lost spot (S.lostStayS, read from the setting) is the SAME lock:
            // no new count, no +lockAdds. A clean loss is one where that wait ran out and it began to search. Two same-lock cases are checked on the way:
            // he comes back into the light between 1 s and S.lostStayS after the loss (at the end, after the flash), and any relock that happens by itself within the wait.
            // -gfBad 3 / -gfBad 4 (test only): one lock count / +lockAdds added to the come-back reading, which must then go red
            float stay = S.lostStayS; int gfBad = (int)ArgF(System.Environment.GetCommandLineArgs(), "-gfBad", 0f);
            float sprintS = 0f, sprintMs = 0f, tl = -1f; bool clean = false, stopOpen = false, backDone = false; string stopWhy = ""; int locksAtLoss = g.Locks;
            bool stillLost = false; float dimLost = -1f, strLost = -1f, stayS = -1f, smallOn = 0f, wS = 0f;
            for (int tryN = 0; tryN < 4 && !clean; tryN++)
            {
                if (tryN > 0)
                {   // he gets his breath back before he sprints again, as a player would (up to 30 s, standing in the light)
                    var mb = Object.FindAnyObjectByType<GE.Survival.Move.MoveBody>(); float tr = Time.time; while (mb && mb.Stamina < mb.Top * 0.95f && Time.time - tr < 30f) { Keep(); yield return null; }
                    Say($"      before sprint {tryN + 1}: he stood {Time.time - tr:0.0} s for his breath (stamina {(mb ? mb.Stamina : -1f):0} of {(mb ? mb.Top : -1f):0}); state {g.State}");
                }
                float yawS = tryN % 2 == 1 ? yaw + 180f : yaw; // every other sprint runs back over his own packed track, as a player picks the fast way
                from = pt.position; int l0 = lost; int lk0 = g.Locks; In5.Hold(Key.W, true); In5.Hold(Key.LeftShift, true); float ts = Time.time; while (lost == l0 && Time.time - ts < 40f) { if (T.Camera) T.Camera.Yaw = yawS; Keep(); yield return null; }
                sprintS = Time.time - ts; sprintMs = Flat(pt.position - from).magnitude / Mathf.Max(0.1f, sprintS);
                float tq = Time.time, wq = g.Wanted; string by = g.LostBy; var lostAt = pt.position;
                // something came between (GazeRig.cs:147, not "he left the pool"): he runs on, as a man running past a trunk does, for up to 1 s
                if (lost != l0 && by != "he left the pool") while (g.State == GazeState.Lost && Time.time - tq < 1f) { if (T.Camera) T.Camera.Yaw = yawS; Keep(); yield return null; }
                In5.Hold(Key.LeftShift, false); In5.Hold(Key.W, false);
                if (lost == l0) break;
                // ---- a relock by itself within the wait is the same lock; else the wait runs out and it searches: a clean loss ----
                bool got4 = false; float at4 = Mathf.Max(1f, stay - 1f);
                while (g.State == GazeState.Lost && Time.time - tq < stay + 1f)
                {
                    if (!got4 && Time.time - tq >= at4) { got4 = true; Trace24($"{at4:0} s into the wait on the lost spot", g, r, pt, trLoss, trLock); dimLost = wb ? wb.Found : -1f; strLost = wb ? wb.Strength : -1f; stillLost = g.State == GazeState.Lost; }
                    Keep(); yield return null;
                }
                if (g.State == GazeState.Locked)
                {
                    float qs = Time.time - tq; Check22(qs <= stay && g.Locks == lk0 && g.Wanted <= wq + 1f, $"a relock {qs:0.00} s after the loss ({by}), within the {stay:0.0} s wait: the same lock, no new count (locks {lk0} -> {g.Locks}), no +{S.lockAdds:0} (wanted {wq:0.0} -> {g.Wanted:0.0}); he sprints again for a clean loss");
                    yield return Wait(0.5f); continue;
                }
                clean = g.State == GazeState.Searching; stayS = Time.time - tq; smallOn = g.Narrow; wS = g.Wanted; tl = tq; locksAtLoss = lk0; stopOpen = GfBothFree(r, pt, pt.position, out stopWhy);
                if (!clean) Say($"      the wait ended in state {g.State}, not Searching ({stayS:0.0} s after the loss)");
            }
            Check22(clean, $"a sprint ({sprintMs:0.00} m a second against its {S.followMs:0.0}) left the light after {sprintS:0.0} s ({g.LostBy}){(clean ? "" : $"; NO clean loss (state {g.State}; he stopped {Flat(pt.position - open).magnitude:0.0} m along the run, in front of him: {GfRoom(pt.position + run * 0.6f, pt) ?? "nothing that takes up a body's room"}; the ground 1 m ahead {T.Ground.SurfaceHeight(pt.position.x + run.x, pt.position.z + run.z) - pt.position.y:+0.00;-0.00} m from his feet)")}");
            if (clean) Check22(stopOpen, $"where he stopped, both of the gaze's points (1.6 and 0.9 m) are free{(stopOpen ? "" : ": NOT: " + stopWhy)}");
            bool second = false; float searchMax = S.searchReachM / Mathf.Max(0.1f, S.searchMs) + S.relockS; // the longest search: across its whole reach at its own speed, then the relock time (WatchGazeSettings)
            if (clean && stopOpen)
            {
                // ---- lost: it waits on the spot, opens, and in the open has him again ----
                yield return Until(() => g.State == GazeState.Locked, 40f); float againS = Time.time - tl; float wL = g.Wanted; second = g.State == GazeState.Locked && g.Locks == locksAtLoss + 1;
                Check22(Mathf.Abs(stayS - S.lostStayS) < 0.3f && smallOn > 0.9f, $"lost: the small light stayed {stayS:0.0} s on the spot (the setting: {S.lostStayS:0.0}), then opened: a clean loss");
                Check22(stillLost && dimLost < 0.1f && strLost > 0.9f, $"{Mathf.Max(1f, stay - 1f):0} s into the wait on the lost spot the pool is still drawn (strength {strLost:0.00}) and the dimming is off (its share {dimLost:0.00})");
                if (!second) { GfBothFree(r, pt, pt.position, out string why); Check22(false, $"NO SECOND LOCK: {againS:0.0} s after the loss the state is {g.State} (locks {locksAtLoss} -> {g.Locks}, wanted {g.Wanted:0.0}); the view to him: {(why == "" ? "both points free" : why)}"); }
                else Check22(wL - wS > S.lockAdds - 9f && wL > wS, $"he stood in the open: locked again {againS:0.0} s after it lost him (a new lock, locks {locksAtLoss} -> {g.Locks}); wanted {wS:0.0} -> {wL:0.0} (a new lock adds {S.lockAdds:0})");
            }
            if (second)
            {
                { float tLk = Time.time; yield return Until(() => g.Narrow >= 1f, 5f); float narrowedS = Time.time - tLk; var p1 = pt.position; float far1 = 0f, tw = Time.time, dtMax = 0f; int fr = 0; while (Time.time - tw < 1f) { far1 = Mathf.Max(far1, OffXZ()); dtMax = Mathf.Max(dtMax, Time.deltaTime); fr++; Keep(); yield return null; }
                  Trace24("the second-lock check measures", g, r, pt, trLoss, trLock);
                  Check22(OffXZ() < 0.5f && g.State == GazeState.Locked, $"the second lock lands {OffXZ():0.00} m from his feet (state {g.State}{(g.State != GazeState.Locked ? ", " + g.LostBy : "")}; narrowed {narrowedS:0.0} s after the lock; in the 1 s wait he moved {Flat(pt.position - p1).magnitude:0.00} m, the light was at most {far1:0.00} m off, {fr} frames, the longest {dtMax * 1000f:0} ms)"); }

                // ---- the flash ----
                float wb0 = g.Wanted; bool b1 = g.Blind(); float tb = Time.time; bool b2 = g.Blind(); yield return Wait(0.2f); bool wasBlind = g.State == GazeState.Blind; O.Move.Place(open, yaw);
                yield return Until(() => g.State != GazeState.Blind, 20f); float blindS = Time.time - tb, fell = wb0 - g.Wanted;
                Check22(b1 && !b2 && wasBlind && blinded == 1 && Mathf.Abs(blindS - S.blindS) < 0.3f && Mathf.Abs(fell - S.blindS * S.fallNot) < 1f, $"a flash: blind for {blindS:0.0} s, the lock broken, wanted fell by {fell:0.0}; a second flash at once was refused");
                // GATEFIX-1: the expected time is the blind time + the wait on the lost spot + the search time measured, +-1 s as before; the search itself may not run past searchMax
                yield return Until(() => g.State == GazeState.Searching || g.State == GazeState.Locked, 20f); float tSr = Time.time;
                yield return Until(() => g.State == GazeState.Locked, 40f); float searchS = Time.time - tSr; bool b3 = g.Blind();
                Check22(g.State == GazeState.Locked && !b3 && searchS <= searchMax && Mathf.Abs(Time.time - tb - (S.blindS + S.lostStayS + searchS)) < 1f, $"after the blind time it waited on the lost spot, searched {searchS:0.0} s (at most {searchMax:0.0}: its reach {S.searchReachM:0} m at {S.searchMs:0} m a second, then {S.relockS:0} s in the open) and locked again in the open ({Time.time - tb:0.0} s after the flash; expected {S.blindS + S.lostStayS + searchS:0.0}); a flash inside the {S.blindRestS:0} s rest was refused");
            }
            else Say("  NOT TESTED (no clean loss to an open place, or no second lock): the second lock's place, the flash, the relock after the flash");
            // ---- the come-back case (Lead 12-25): a sprint out of the light, he stands until 1.2 s after the loss, then walks back to where it lost him ----
            for (int tryB = 0; tryB < 3 && !backDone && g.State == GazeState.Locked; tryB++)
            {
                var mb = Object.FindAnyObjectByType<GE.Survival.Move.MoveBody>(); { float tr = Time.time; while (mb && mb.Stamina < mb.Top * 0.95f && Time.time - tr < 30f) { Keep(); yield return null; } }
                float yawB = tryB % 2 == 1 ? yaw + 180f : yaw; int l0 = lost, lk0 = g.Locks; In5.Hold(Key.W, true); In5.Hold(Key.LeftShift, true); float ts = Time.time;
                while (lost == l0 && Time.time - ts < 40f) { if (T.Camera) T.Camera.Yaw = yawB; Keep(); yield return null; }
                In5.Hold(Key.LeftShift, false); In5.Hold(Key.W, false); if (lost == l0) { Say($"      come-back try {tryB + 1}: the sprint never left the light"); continue; }
                float tq = Time.time, wq = g.Wanted; string by = g.LostBy;
                while (g.State == GazeState.Lost && Time.time - tq < 1.2f) { Keep(); yield return null; }
                if (g.State != GazeState.Lost) { Say($"      come-back try {tryB + 1}: it relocked by itself {Time.time - tq:0.00} s after the loss ({by}), before he turned"); yield return Until(() => g.State == GazeState.Locked, 10f); continue; }
                backDone = true; if (T.Camera) T.Camera.Yaw = yawB + 180f; In5.Hold(Key.W, true);
                while (g.State == GazeState.Lost && Time.time - tq < stay + 0.5f) { if (T.Camera) T.Camera.Yaw = yawB + 180f; Keep(); yield return null; }
                In5.Hold(Key.W, false); if (T.Camera) T.Camera.Yaw = yaw; float qb = Time.time - tq;
                int lkB = g.Locks + (gfBad == 3 ? 1 : 0); float wB = g.Wanted + (gfBad == 4 ? S.lockAdds : 0f);
                if (gfBad == 3) Say("      GFBAD 3: one lock count added to the come-back reading"); if (gfBad == 4) Say($"      GFBAD 4: +{S.lockAdds:0} added to the come-back reading");
                Check22(g.State == GazeState.Locked && qb >= 1f && qb <= stay && lkB == lk0 && wB <= wq + 1f, $"he came back into the light {qb:0.00} s after the loss ({by}; the wait on the lost spot is {stay:0.0} s): {(g.State == GazeState.Locked ? "locked" : "NOT locked, state " + g.State)}, the same lock, no new count (locks {lk0} -> {lkB}), no +{S.lockAdds:0} (wanted {wq:0.0} -> {wB:0.0})");
            }
            if (!backDone) Check22(false, $"NOT TESTED: the come-back case (no loss he could walk back from; state {g.State})");

            // ---- let go, and back to the old search ----
            g.LetGo(); yield return Until(() => g.State == GazeState.Wandering, 60f); yield return Wait(1.5f);
            Check22(g.State == GazeState.Wandering && g.Free && !r.GazeAim.HasValue && wb.Strength <= 0f && r.S.beamColour == col0, $"let go: it turned back and the old slow search runs alone again, its ribbon as before (the pool's strength {wb.Strength:0.00})");

            // ---- a call taken back ----
            int f0 = found; g.Call(pt.position); yield return Until(() => g.State == GazeState.Holding, 60f); yield return Wait(1f); bool off = g.CallOff(); yield return Until(() => g.State == GazeState.Wandering, 60f);
            Check22(off && found == f0 && g.Free && g.State == GazeState.Wandering, "the call taken back while it held (the fire out): it turned away and he was never found");

            // ---- under the hull's roof: found, never locked, free when wanted has run down ----
            var cells = HullCells8(r); Vector3 roof = Vector3.zero; bool gotRoof = false;
            foreach (var c in cells) { if (!c.tall) continue; O.Move.Place(c.at, 0f); yield return Wait(0.5f); if (!g.SightFree(pt.position)) { roof = c.at; gotRoof = true; break; } }
            if (!gotRoof) Check22(false, $"no place under the hull's roof hides him from the eye ({cells.Count} places tried)");
            else
            {
                int l0 = g.Locks, fr0 = freed; f0 = found; g.Call(pt.position); yield return Until(() => g.Found, 90f); float tf = Time.time; float wf0 = g.Wanted; var st = g.State; bool everLocked = false, everSeen = false;
                while (g.Found && Time.time - tf < 60f) { everLocked |= g.State == GazeState.Locked; everSeen |= g.Sees != GazeSees.Not; Keep(); yield return null; }
                float freeS = Time.time - tf;
                Check22(found == f0 + 1 && Mathf.Abs(wf0 - S.wantedFound) < 1f && st == GazeState.Searching, $"under the roof {Flat(roof - sp).magnitude:0} m from the wake spot: found (wanted {wf0:0}), and it went straight to the wide search");
                Check22(!everLocked && !everSeen && g.Locks == l0 && freed == fr0 + 1 && Mathf.Abs(freeS - S.wantedFound / S.fallNot) < 1.5f, $"it never saw him and never locked; wanted ran down and he was free after {freeS:0.0} s ({S.wantedFound:0} at {S.fallNot:0} a second)");
                yield return Until(() => g.State == GazeState.Wandering, 60f); yield return Wait(1f);
                Check22(g.State == GazeState.Wandering && !r.GazeAim.HasValue && wb.Strength <= 0f, "free: it turned back to the old slow search");
            }
            In5.End(); Say($"      told: found {found}, locked {locked}, lost him {lost}, freed {freed}, blinded {blinded}");
            Say($"RESULT cw24 seed {T.Seed}: {(fails22 == 0 ? "PASS" : fails22 + " FAILED")}"); Done(fails22 == 0 ? 0 : 1);
        }

        // ---- GATEFIX-1: each of the gaze's standing points alone (GazeRig.SightFree is true when ONE is free). The same points (1.6 and 0.9 m),
        // rays, mask (~0, triggers ignored), the 12 m back line and the far-land check; "why" names what shuts each point ----
        const float GfRunM = 100f;
        static bool GfPointFree(CrashWatchRig r, Transform him, Vector3 feet, float h, out string why)
        {
            var eye = r.EyeAt; why = "";
            foreach (var x in Physics.RaycastAll(feet + Vector3.up * 0.1f, Vector3.up, h - 0.1f, ~0, QueryTriggerInteraction.Ignore)) if (x.collider is MeshCollider && !x.collider.transform.IsChildOf(him)) { why = $"under '{x.collider.name}'"; return false; }
            var p = feet + Vector3.up * h; var dir = (eye - p).normalized; float best = 1e9f;
            foreach (var x in Physics.RaycastAll(p, dir, 400.4f, ~0, QueryTriggerInteraction.Ignore)) if (!x.collider.transform.IsChildOf(him) && (x.distance > 0.4f || x.collider is MeshCollider) && x.distance < best) { best = x.distance; why = $"'{x.collider.name}' {x.distance:0.0} m from him toward the eye"; }
            if (best < 1e9f) return false;
            foreach (var x in Physics.RaycastAll(p + dir * 12f, -dir, 11.95f, ~0, QueryTriggerInteraction.Ignore)) if (x.collider is MeshCollider && !x.collider.name.StartsWith("Chunk") && !x.collider.transform.IsChildOf(him)) { why = $"inside '{x.collider.name}'"; return false; }
            if (!r.Sight(eye, p, out float at)) { why = $"the far land {at:0} m from the eye"; return false; }
            return true;
        }
        // room for his body (0.1 to 1.95 m, 0.35 m wide) at w, the ground chunks left out: what would stop a running man there, or null
        // (the hold's "body keep-out" capsule follows him without being his child, HoldRig.cs:170, so it is left out as his own body is)
        static string GfRoom(Vector3 w, Transform him) { foreach (var o in Physics.OverlapCapsule(w + Vector3.up * 0.45f, w + Vector3.up * 1.6f, 0.35f, ~0, QueryTriggerInteraction.Ignore)) if (!o.name.StartsWith("Chunk") && o.name != "body keep-out" && !(o is CharacterController) && !o.transform.IsChildOf(him)) return o.name; return null; }
        const float GfStepRise = 0.58f; // the most the ground may rise or fall in one metre of the run: tan 30, under the walker's 45 degree limit (PlayerRigSettings) with room for edges between the samples
        static bool GfBothFree(CrashWatchRig r, Transform him, Vector3 feet, out string why)
        {
            why = ""; bool ok = true; foreach (float h in new[] { 1.6f, 0.9f }) if (!GfPointFree(r, him, feet, h, out string w)) { ok = false; why += $"{h:0.0} m: {w}; "; }
            return ok;
        }

        // ---- OFFICE-TRACE-1: read-outs only. Raycasts and reads; nothing is moved, waited for or set ----
        static string TrV(Vector3 v) => $"({v.x:0.00}, {v.y:0.00}, {v.z:0.00})";
        static string TrPath(Transform t) { var s = t.name; while (t.parent) { t = t.parent; s = t.name + "/" + s; } return s; }
        static string TrCompass(Vector3 d) { float a = (Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg + 360f) % 360f; string[] n = { "N", "NE", "E", "SE", "S", "SW", "W", "NW" }; return $"{n[Mathf.RoundToInt(a / 45f) % 8]} ({a:0} deg; +z taken as north)"; }
        static string TrHit(RaycastHit h, Vector3 eye) => $"'{h.collider.name}' [{TrPath(h.collider.transform)}] layer {LayerMask.LayerToName(h.collider.gameObject.layer)} ({h.collider.GetType().Name}), hit {TrV(h.point)}, {Vector3.Distance(eye, h.point):0.0} m from the eye";
        static string TrUnder(Vector3 p)
        {
            var hs = Physics.RaycastAll(p + Vector3.up * 60f, Vector3.down, 120f, ~0, QueryTriggerInteraction.Ignore); if (hs.Length == 0) return "no collider within 60 m above or below";
            System.Array.Sort(hs, (a, b) => a.distance.CompareTo(b.distance)); var h = hs[0];
            return $"'{h.collider.name}' [{TrPath(h.collider.transform)}] layer {LayerMask.LayerToName(h.collider.gameObject.layer)}, top at y {h.point.y:0.00}";
        }
        // the same test points, rays, mask (~0, triggers ignored) and order as GazeRig.SightFree; reports what each one meets
        static string TrSight(GazeRig g, CrashWatchRig r, Transform him)
        {
            var feet = him.position; var eye = r.EyeAt; bool low = g.IsCrouched; var sb = new System.Text.StringBuilder();
            foreach (float h in low ? new[] { g.S.crouchHeadM, g.S.crouchBodyM } : new[] { 1.6f, 0.9f })
            {
                sb.Append($"\n          point {h:0.00} m ({(low ? "crouched" : "standing")}): ");
                var up = Physics.RaycastAll(feet + Vector3.up * 0.1f, Vector3.up, h - 0.1f, ~0, QueryTriggerInteraction.Ignore); System.Array.Sort(up, (a, b) => a.distance.CompareTo(b.distance));
                var over = System.Array.Find(up, x => x.collider is MeshCollider && !x.collider.transform.IsChildOf(him));
                if (over.collider) { sb.Append($"skipped, a mesh over his feet below this point: {TrHit(over, eye)}"); continue; }
                var p = feet + Vector3.up * h; var dir = (eye - p).normalized;
                var hs = Physics.RaycastAll(p, dir, 400.4f, ~0, QueryTriggerInteraction.Ignore); System.Array.Sort(hs, (a, b) => a.distance.CompareTo(b.distance));
                var b1 = System.Array.Find(hs, x => !x.collider.transform.IsChildOf(him) && (x.distance > 0.4f || x.collider is MeshCollider));
                if (b1.collider) { sb.Append($"BLOCKED near (first 400 m toward the eye): {TrHit(b1, eye)}"); continue; }
                var bk = Physics.RaycastAll(p + dir * 12f, -dir, 11.95f, ~0, QueryTriggerInteraction.Ignore); System.Array.Sort(bk, (a, b) => b.distance.CompareTo(a.distance));
                var b2 = System.Array.Find(bk, x => x.collider is MeshCollider && !x.collider.name.StartsWith("Chunk") && !x.collider.transform.IsChildOf(him));
                if (b2.collider) { sb.Append($"BLOCKED, he is inside a mesh (the back line from 12 m): {TrHit(b2, eye)}"); continue; }
                if (!r.Sight(eye, p, out float at)) { var q = Vector3.Lerp(eye, p, at / Vector3.Distance(eye, p)); sb.Append($"BLOCKED by the far land (the generator's height, no collider): at {TrV(q)}, {at:0.0} m from the eye, ground there y {T.Gen.Height(q.x, q.z):0.00}"); continue; }
                sb.Append("free"); return sb.ToString();
            }
            return sb.ToString();
        }
        static void Trace24(string what, GazeRig g, CrashWatchRig r, Transform pt, float tLoss, float tLock)
        {
            var feet = pt.position; var eye = r.EyeAt; var spot = g.LandAt; var d = spot - feet; d.y = 0f;
            var body = typeof(CrashWatchRig).GetField("watcherRoot", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.GetValue(r) as Transform;
            foreach (var line in ($"TRACE {what}: t {Time.time:0.00} s, frame {Time.frameCount}; state {g.State}{(g.LostBy != "" ? $" (last lost by: {g.LostBy})" : "")}; locks {g.Locks}; wanted {g.Wanted:0.0}; found {g.Found}; line free (its last check) {g.LineFree}; light {g.WidthM:0.0} m, narrow {g.Narrow:0.00}"
                + $"\n          since the first loss {(tLoss < 0f ? "-" : (Time.time - tLoss).ToString("0.00") + " s")}; since the last lock {(tLock < 0f ? "-" : (Time.time - tLock).ToString("0.00") + " s")}"
                + $"\n          his feet {TrV(feet)}; the Watcher's body {(body ? TrV(body.position) : "not readable (watcherRoot)")}; its eye {TrV(eye)}; the light spot {TrV(spot)}; the lost spot {TrV(g.LostAt)}; the slow search {TrV(r.SwingLandAt)}"
                + $"\n          the spot is {d.magnitude:0.00} m from his feet, to the {TrCompass(d)}; the spot lies on {TrUnder(spot)}; he stands on {TrUnder(feet)}"
                + $"\n          sight eye -> him ({Vector3.Distance(eye, feet):0} m):{TrSight(g, r, pt)}").Split('\n')) Say(line);
        }
    }
}
