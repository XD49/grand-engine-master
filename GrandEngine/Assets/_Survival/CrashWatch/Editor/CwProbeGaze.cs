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
            Vector3 open = sp; Vector3 run = Vector3.forward; bool got = false;
            for (int ring = 0; ring < 4 && !got; ring++) for (int a = 0; a < 12 && !got; a++)
            {
                var d = Quaternion.Euler(0f, a * 30f, 0f) * Vector3.forward; var q = sp + d * (30f + ring * 10f); if (!T.Ground.Contains(q.x, q.z)) continue; q.y = T.Ground.SurfaceHeight(q.x, q.z);
                if (Physics.CheckCapsule(q + Vector3.up * 0.5f, q + Vector3.up * 1.6f, 0.4f, ~0, QueryTriggerInteraction.Ignore)) continue; bool flat = true;
                for (float m = 5f; m <= 60f && flat; m += 5f) { var w = q + d * m; if (!T.Ground.Contains(w.x, w.z) || Mathf.Abs(T.Ground.SurfaceHeight(w.x, w.z) - q.y) > m * 0.25f + 1f || Physics.CheckSphere(new Vector3(w.x, T.Ground.SurfaceHeight(w.x, w.z) + 1.2f, w.z), 0.5f, ~0, QueryTriggerInteraction.Ignore) || !g.SightFree(new Vector3(w.x, T.Ground.SurfaceHeight(w.x, w.z), w.z))) flat = false; }
                if (!flat) continue; O.Move.Place(q, a * 30f); yield return Wait(0.6f); if (!g.SightFree(pt.position)) continue; open = q; run = d; got = true;
            }
            if (!got) { Check22(false, "no open place with a free line to the eye and 60 m to run was found near the wreck"); In5.End(); Say($"RESULT cw24 seed {T.Seed}: {fails22} FAILED"); Done(1); yield break; }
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
            from = pt.position; int lost0 = lost; In5.Hold(Key.LeftShift, true); float ts = Time.time; while (lost == lost0 && Time.time - ts < 40f) { if (T.Camera) T.Camera.Yaw = yaw; Keep(); yield return null; }
            float sprintS = Time.time - ts, sprintMs = Flat(pt.position - from).magnitude / Mathf.Max(0.1f, sprintS); In5.Hold(Key.LeftShift, false); In5.Hold(Key.W, false);
            Check22(lost == lost0 + 1 && g.State == GazeState.Lost, $"a sprint ({sprintMs:0.00} m a second against its {S.followMs:0.0}) left the light after {sprintS:0.0} s ({g.LostBy})");
            // ---- lost: it waits on the spot, opens, and in the open has him again ----
            float tl = Time.time; yield return Wait(4f); Trace24("4 s into the wait on the lost spot", g, r, pt, trLoss, trLock); float dimLost = wb ? wb.Found : -1f, strLost = wb ? wb.Strength : -1f; bool stillLost = g.State == GazeState.Lost; yield return Until(() => g.State == GazeState.Searching, 15f); float stayS = Time.time - tl; float smallOn = g.Narrow; float wS = g.Wanted;
            yield return Until(() => g.State == GazeState.Locked, 40f); float againS = Time.time - tl; float wL = g.Wanted;
            Check22(Mathf.Abs(stayS - S.lostStayS) < 0.3f && smallOn > 0.9f, $"lost: the small light stayed {stayS:0.0} s on the spot, then opened");
            Check22(stillLost && dimLost < 0.1f && strLost > 0.9f, $"4 s into the wait on the lost spot the pool is still drawn (strength {strLost:0.00}) and the dimming is off (its share {dimLost:0.00})");
            Check22(g.State == GazeState.Locked && g.Locks == 2 && wL - wS > S.lockAdds - 2f * 40f * 0 - 9f && wL > wS, $"he stood in the open: locked again {againS:0.0} s after it lost him; wanted {wS:0.0} -> {wL:0.0} (a new lock adds {S.lockAdds:0})");
            { float tLk = Time.time; yield return Until(() => g.Narrow >= 1f, 5f); float narrowedS = Time.time - tLk; var p1 = pt.position; float far1 = 0f, tw = Time.time, dtMax = 0f; int fr = 0; while (Time.time - tw < 1f) { far1 = Mathf.Max(far1, OffXZ()); dtMax = Mathf.Max(dtMax, Time.deltaTime); fr++; Keep(); yield return null; }
              Trace24("the second-lock check measures", g, r, pt, trLoss, trLock);
              Check22(OffXZ() < 0.5f, $"the second lock lands {OffXZ():0.00} m from his feet (state {g.State}{(g.State != GazeState.Locked ? ", " + g.LostBy : "")}; narrowed {narrowedS:0.0} s after the lock; in the 1 s wait he moved {Flat(pt.position - p1).magnitude:0.00} m, the light was at most {far1:0.00} m off, {fr} frames, the longest {dtMax * 1000f:0} ms)"); }

            // ---- the flash ----
            float wb0 = g.Wanted; bool b1 = g.Blind(); float tb = Time.time; bool b2 = g.Blind(); yield return Wait(0.2f); bool wasBlind = g.State == GazeState.Blind; O.Move.Place(open, yaw);
            yield return Until(() => g.State != GazeState.Blind, 20f); float blindS = Time.time - tb, fell = wb0 - g.Wanted;
            Check22(b1 && !b2 && wasBlind && blinded == 1 && Mathf.Abs(blindS - S.blindS) < 0.3f && Mathf.Abs(fell - S.blindS * S.fallNot) < 1f, $"a flash: blind for {blindS:0.0} s, the lock broken, wanted fell by {fell:0.0}; a second flash at once was refused");
            yield return Until(() => g.State == GazeState.Locked, 40f); bool b3 = g.Blind();
            Check22(g.State == GazeState.Locked && !b3 && Mathf.Abs(Time.time - tb - (S.blindS + S.lostStayS + S.relockS)) < 1f, $"after the blind time it waited on the lost spot, searched and locked again in the open ({Time.time - tb:0.0} s after the flash; Systems: 18); a flash inside the {S.blindRestS:0} s rest was refused");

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
