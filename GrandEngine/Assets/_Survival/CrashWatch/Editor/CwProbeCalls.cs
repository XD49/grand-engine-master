using System.Collections;
using System.IO;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Loop.Siege;
using GE.Survival.LoopScene.EditorTools;
using GE.Survival.Swarm;
using GE.Survival.WatchBeam;
using GE.Survival.WatchGaze;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.CrashWatch.EditorTools
{
    // WATCH-GAZE step 2: a core's beat calls the gaze. -cw25 -cwSeed N: the crash world (no core there: the beat is given by hand,
    // as the Insert test key does). GazeFieldAndQuit (-cw26): the siege field, a real sleeper's beat. Bots prove no bugs only.
    public static partial class CwProbe
    {
        static bool Cw25 => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cw25") >= 0;
        static bool Cw26 => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cw26") >= 0;

        static IEnumerator Run25()
        {
            fails22 = 0; yield return Up6(); var r = CrashWatchRig.I; var g = GazeRig.I; var wb = WatchBeamRig.I;
            { float t = Time.time; while ((g == null || !g.Ready || wb == null || !g.Calls) && Time.time - t < 60f) { g = GazeRig.I; wb = WatchBeamRig.I; yield return null; } }
            if (T == null || r == null || !r.CrashLaid || g == null || !g.Ready || wb == null || !g.Calls) { Say("the gaze did not come up"); Done(2); yield break; }
            var cb = Object.FindAnyObjectByType<ColdBody>(); var pt = O.Valley.Player.transform; var sp = r.SpawnAt; var S = g.S; var calls = g.Calls; pre = $"gaze_seed{seed}_";
            int found = 0, locked = 0, lost = 0, freed = 0; float foundT = -1f; g.OnFound += _ => { found++; foundT = Time.time; }; g.OnLocked += () => locked++; g.OnLostHim += () => lost++; g.OnFreed += () => freed++;
            Say($"=== WATCH-GAZE step 2, the crash world, seed {T.Seed} (no core here: the beat is given by hand) ===");
            In5.Begin();
            void Keep() { if (cb) { cb.Warmth = 100f; cb.Health = 100f; } In5.Tick(); }
            IEnumerator Wait(float s) { float until = Time.time + s; while (Time.time < until) { Keep(); yield return null; } }
            IEnumerator Until(System.Func<bool> ok, float max) { float until = Time.time + max; while (Time.time < until && !ok()) { Keep(); yield return null; } }
            float Y(Vector3 p) => T.Ground.SurfaceHeight(p.x, p.z);
            bool Clear(Vector3 q) => !Physics.CheckCapsule(q + Vector3.up * 0.5f, q + Vector3.up * 1.6f, 0.4f, ~0, QueryTriggerInteraction.Ignore);
            var toEye = Flat(r.EyeAt - sp).normalized; var hull = HullCells8(r);
            float HullM(Vector3 q) { float m = 999f; foreach (var c in hull) m = Mathf.Min(m, Flat(c.at - q).magnitude); return m; }
            Vector3 Behind(Vector3 at, float back, float up) => at - toEye * back + Vector3.up * up; // a camera with the eye's light coming toward it

            // ---- an open place ----
            Vector3 open = sp; bool got = false;
            for (int ring = 0; ring < 5 && !got; ring++) for (int a = 0; a < 12 && !got; a++)
            {
                var q = sp + Quaternion.Euler(0f, a * 30f, 0f) * Vector3.forward * (30f + ring * 10f); if (!T.Ground.Contains(q.x, q.z)) continue; q.y = Y(q);
                if (!Clear(q) || !g.SightFree(q) || HullM(q) < 12f) continue; O.Move.Place(q, 0f); yield return Wait(0.6f); if (!g.SightFree(pt.position)) continue; open = q; got = true;
            }
            if (!got) { Check22(false, "no open place with a free line to the eye was found near the wreck"); In5.End(); Say($"RESULT cw25 seed {T.Seed}: {fails22} FAILED"); Done(1); yield break; }
            float yaw = Mathf.Atan2(toEye.x, toEye.z) * Mathf.Rad2Deg; O.Move.Place(open, yaw); if (T.Camera) { T.Camera.Yaw = yaw; T.Camera.Pitch = 10f; } yield return Wait(1f);
            Check22(g.State == GazeState.Wandering && g.Free && calls.Beats == 0, "switched on, no beat yet: the old slow search runs alone");
            Shot("1_searching", Behind(pt.position, 9f, 3.2f), pt.position + Vector3.up * 2f + toEye * 30f, "before any beat: the approved slow search, he stands free");

            // ---- a beat while he is free: it comes, he is found, it locks ----
            bool fire = true; var core = open + Quaternion.Euler(0f, 90f, 0f) * toEye * 15f; core.y = Y(core);
            float ang = Vector3.Angle(g.Host.WanderAt - r.EyeAt, core - r.EyeAt); bool b1 = calls.Beat(core, () => fire), b2 = calls.Beat(core, () => fire); float tb = Time.time;
            yield return Until(() => g.State == GazeState.Holding, 60f); yield return Wait(2.5f);
            Shot("2_wide_light_on_him", Behind(pt.position, 9f, 3.2f), pt.position + Vector3.up * 2f + toEye * 30f, "FORCED: the beat was given by hand (no core here), the hour is the crash night. The beat called it: the wide light stands on the place, not locked yet");
            yield return Until(() => g.Found, 30f); float seenS = Time.time - tb, foundS = foundT >= 0f ? foundT - tb : seenS; /* the time is read in the game's own frame; the probe's step can come one frame later */
            Check22(b1 && !b2 && calls.Taken == 1 && calls.Unheard == 1, "a beat while he is free calls the gaze; a second beat while it is coming does nothing");
            Check22(g.Found && found == 1 && Mathf.Abs(foundS - Mathf.Max(S.foundAfterS, ang / S.turnDegS + S.settleS)) < 0.7f && Mathf.Abs(calls.FoundAfterS - foundS) < 0.2f, $"found {foundS:0.0} s after the beat (a turn of {ang:0} degrees, then held to {S.foundAfterS:0} s after the call; the game's own count {calls.FoundAfterS:0.00} s, the probe saw it at {seenS:0.00} s)");
            Check22(g.State == GazeState.Locked && locked == 1, $"he stood 15 m from the beat in the open: it locked on him (state {g.State})");
            yield return Until(() => g.Narrow >= 1f, 5f); yield return Wait(1.5f);
            Check22(Flat(pt.position - g.LandAt).magnitude < 0.5f && Mathf.Abs(g.WidthM - S.lockedWidthM) < 0.01f && wb.Strength > 0.99f, $"the pool is {g.WidthM:0} m wide and lands {Flat(pt.position - g.LandAt).magnitude:0.00} m from his feet");
            Shot("3_locked_his_view", Behind(pt.position, 5f, 2.4f), pt.position + Vector3.up * 1.4f + toEye * 6f, "FORCED: the beat was given by hand (no core here), the hour is the crash night. Locked: the pool on him, seen from behind him toward the eye");
            { var side = Quaternion.Euler(0f, 90f, 0f) * toEye; Shot("4_locked_from_the_side", pt.position + side * 26f + Vector3.up * 7f, pt.position + Vector3.up * 3f, "FORCED: the beat was given by hand (no core here), the hour is the crash night. Locked: the pool and the shaft from the side, 26 m off"); }

            // ---- while he is found a beat does nothing, and the fire going out does not free him ----
            int t0 = calls.Taken, u0 = calls.Unheard; float w0 = g.Wanted; var st0 = g.State; for (int i = 0; i < 3; i++) { calls.Beat(core, () => fire); yield return Wait(0.5f); }
            Check22(calls.Taken == t0 && calls.Unheard == u0 + 3 && g.State == st0 && g.Wanted >= w0, "three beats while he is found: nothing changed");
            fire = false; yield return Wait(4f);
            Check22(g.Found && g.State == GazeState.Locked && freed == 0 && calls.TakenBack == 0, "the fire out after he is found: he is still found and still locked");

            // ---- he loses it behind something solid ----
            // a hiding place: free of the hull, a line from head and hips to the eye blocked; and a place 3 to 12 m nearer the eye where it is free
            Vector3 cover = Vector3.zero, sun = Vector3.zero; bool gotCover = false; string what = ""; int tried = 0;
            for (int pass = 0; pass < 2 && !gotCover; pass++) for (float rad = 12f; rad <= 110f && !gotCover; rad += 6f) for (float a = 0f; a < 360f && !gotCover; a += Mathf.Max(8f, 340f / rad))
            {
                var q = sp + Quaternion.Euler(0f, a, 0f) * Vector3.forward * rad; if (!T.Ground.Contains(q.x, q.z)) continue; q.y = Y(q); if (HullM(q) < 12f || !Clear(q)) continue;
                if (++tried % 40 == 0) { Keep(); yield return null; }
                if (g.SightFree(q)) continue; { var hq = q + Vector3.up * 1.6f; if (pass == 0 && Physics.Raycast(hq, (r.EyeAt - hq).normalized, out var th, 400f, ~0, QueryTriggerInteraction.Ignore) && th.collider.name.ToLower().Contains("tree")) continue; } bool path = true; Vector3 s = q;
                for (float m = 1f; m <= 12f; m += 1f) { s = q + toEye * m; s.y = Y(s); if (!T.Ground.Contains(s.x, s.z) || !Clear(s) || Mathf.Abs(s.y - q.y) > 2.5f) { path = false; break; } if (m >= 3f && g.SightFree(s)) break; if (m >= 12f) path = false; }
                if (!path) continue; cover = q; sun = s; gotCover = true;
                var hp = q + Vector3.up * 1.6f; what = Physics.Raycast(hp, (r.EyeAt - hp).normalized, out var hit, 400f, ~0, QueryTriggerInteraction.Ignore) ? hit.collider.name + $" ({hit.distance:0.0} m off)" : "the land itself (a rise or a hill)";
            }
            if (!gotCover) Say($"      NOT CHECKED on this seed: no hiding place from the eye outside the wreck within 110 m ({tried} places tried); the wreck's roof is the only cover here");
            else
            {
                float yawIn = Mathf.Atan2(-toEye.x, -toEye.z) * Mathf.Rad2Deg; O.Move.Place(sun, yawIn); if (T.Camera) T.Camera.Yaw = yawIn;
                yield return Until(() => g.State == GazeState.Locked && g.Narrow >= 1f && Flat(pt.position - g.LandAt).magnitude < 1f, 90f); bool lockedThere = g.State == GazeState.Locked;
                Check22(lockedThere, $"moved {Flat(sun - cover).magnitude:0} m in front of the hiding place ({Flat(cover - sp).magnitude:0} m from the wake spot): it searched and locked on him again");
                int l0 = lost, lk0 = g.Locks; float walkT = Time.time; In5.Hold(Key.W, true);
                while (lost == l0 && Time.time - walkT < 20f) { if (T.Camera) T.Camera.Yaw = yawIn; Keep(); yield return null; }
                yield return Wait(0.8f); In5.Hold(Key.W, false); float wLost = g.Wanted;
                Check22(lost == l0 + 1 && g.LostBy == "something solid came between", $"he walked behind {what}: lost after {Time.time - walkT - 0.8f:0.0} s ({g.LostBy})");
                yield return Wait(1.5f); Shot("5_lost_behind_cover", (pt.position + g.LandAt) * 0.5f + Quaternion.Euler(0f, 90f, 0f) * toEye * (14f + Vector3.Distance(pt.position, g.LandAt)) + Vector3.up * 6f, (pt.position + g.LandAt) * 0.5f + Vector3.up * 1f, "FORCED: the beat was given by hand (no core here), the hour is the crash night. He is behind cover: the light is out (it goes out whole while something hides him); the gaze waits on the spot it lost him");
                yield return Until(() => g.State == GazeState.Searching, 10f); yield return Wait(3f);
                Shot("6_searching_wide", Behind(pt.position, 10f, 4f), pt.position + Vector3.up * 2f + toEye * 30f, "FORCED: the beat was given by hand (no core here), the hour is the crash night. It searches wide round the lost spot; he hides");
                bool again = false; float tf = Time.time; while (g.Found && Time.time - tf < 90f) { again |= g.State == GazeState.Locked; Keep(); yield return null; }
                Check22(!again && g.Locks == lk0 && freed == 1 && !g.Found, $"he stayed hidden: never locked again, wanted ran down from {wLost:0} and he was free after {Time.time - tf + 4.5f:0} s");
            }
            if (g.Found) g.LetGo(); yield return Until(() => g.State == GazeState.Wandering, 60f);

            // ---- the fire out before it has settled: the call is taken back ----
            O.Move.Place(open, yaw); yield return Wait(1f); fire = true; int f0 = found; bool b3 = calls.Beat(core, () => fire); yield return Until(() => g.State == GazeState.Holding, 60f); yield return Wait(2f); fire = false; yield return Wait(0.3f);
            bool back = g.State == GazeState.Returning || g.State == GazeState.Wandering; yield return Until(() => g.State == GazeState.Wandering, 60f); yield return Wait(S.settleS + 1f); // (a short way back is over in a frame)
            Check22(b3 && back && calls.TakenBack == 1 && found == f0 && g.Free && g.State == GazeState.Wandering, $"the fire out 2 s into the hold: the call is taken back, it turns away and he is never found (beat taken {b3}, turned back {back}, taken back {calls.TakenBack}, found {found - f0} more, state {g.State})");
            // ---- a flash while it holds stops the call (SYS-WATCH-1): he is not found; a new beat calls it again from zero ----
            fire = true; f0 = found; int tk0 = calls.Taken; calls.Beat(core, () => fire); yield return Until(() => g.State == GazeState.Holding, 60f); yield return Wait(2f); bool fl = g.Blind(); float pale0 = r.GazeShare; yield return Wait(1.5f); float paleB = r.GazeShare; bool blindNow = g.State == GazeState.Blind && !g.Found;
            yield return Until(() => g.State == GazeState.Wandering, 60f);
            // GATEFIX-1: the pale share comes back at 2 a second (GazeRig.cs:179), from blindPale; a short turn home (0.3 s on seed 7) ends before that.
            // Wait no longer than that fade takes (+0.1 s), then measure with the same tolerance
            { float fadeS = (1f - S.blindPale) / 2f + 0.1f; float tf0 = Time.time; yield return Until(() => Mathf.Abs(r.GazeShare - 1f) < 0.01f, fadeS); Say($"      the pale share after the turn home: {r.GazeShare:0.00}, waited {Time.time - tf0:0.00} s of at most {fadeS:0.00}"); }
            Check22(fl && blindNow && found == f0 && g.Free && calls.Taken == tk0 + 1, "a flash 2 s into the hold: the call is stopped, he is not found, and it turns back after the blind time");
            Check22(paleB < 0.6f && Mathf.Abs(r.GazeShare - 1f) < 0.01f, $"blind: the wide light went pale ({pale0:0.00} -> {paleB:0.00} of its strength) and is back at {r.GazeShare:0.00} after");
            In5.End(); Say($"      beats {calls.Beats}: called {calls.Taken}, did nothing {calls.Unheard}, taken back {calls.TakenBack}; told: found {found}, locked {locked}, lost him {lost}, freed {freed}");
            Say($"RESULT cw25 seed {T.Seed}: {(fails22 == 0 ? "PASS" : fails22 + " FAILED")}"); Done(fails22 == 0 ? 0 : 1);
        }

        // ---- the siege field: a real sleeper's beat ----
        const string FieldScene26 = "Assets/_Survival/Loop/Siege/Scenes/Survival_SiegePlay.unity";
        public static void GazeFieldAndQuit()
        {
            outDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/world/crash-watcher/")); Directory.CreateDirectory(outDir); seed = 0; pre = "gaze_field_";
            var land = LoopSceneTools.Land(); seedWas = land.seed; siteWas = land.startSiteOn;
            GazeRig.ForceOn = true; WatchBeamRig.ForceOn = true;
            EditorSceneManager.OpenScene(FieldScene26);
            running = true; jobs.Clear(); jobs.Push(Run26()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static IEnumerator Run26()
        {
            fails22 = 0; float t = Time.time; SwarmRig rig = null; GazeRig g = null; WatchBeamRig wb = null;
            while ((rig = Object.FindAnyObjectByType<SwarmRig>()) == null || rig.Host == null || !rig.Host.Ready || SwarmSleeper.All.Count == 0 || (g = GazeRig.I) == null || !g.Ready || !g.Calls || (wb = WatchBeamRig.I) == null || Time.time - t < 4f)
            { if (Time.time - t > 120f) { Say($"the siege field never got ready (swarm {(rig != null)}, sleepers {SwarmSleeper.All.Count}, gaze {(GazeRig.I != null)} ready {(GazeRig.I != null && GazeRig.I.Ready)}, light {(WatchBeamRig.I != null)})"); Done(2); yield break; } yield return null; }
            var one = O; var pt = one.Valley.Player.transform; var cb = Object.FindAnyObjectByType<ColdBody>(); var S = g.S; var calls = g.Calls; var rules = Object.FindAnyObjectByType<SiegeRules>();
            var B = rules && rules.B ? rules.B : SwarmSleeper.All[SwarmSleeper.All.Count - 1];
            int found = 0, locked = 0, freed = 0; g.OnFound += _ => found++; g.OnLocked += () => locked++; g.OnFreed += () => freed++;
            Say($"=== WATCH-GAZE step 2, the siege field: a real sleeper's beat (host {g.Host.GetType().Name}, first raid {(FirstRaid.I != null && FirstRaid.I.On ? "on" : "off")}) ===");
            void Keep() { if (cb) { cb.Warmth = 100f; cb.Health = 100f; } }
            IEnumerator Wait(float s) { float until = Time.time + s; while (Time.time < until) { Keep(); yield return null; } }
            IEnumerator Until(System.Func<bool> ok, float max) { float until = Time.time + max; while (Time.time < until && !ok()) { Keep(); yield return null; } }
            var eye = g.Host.Eye; var front = Flat(B.FireSpot - B.transform.position).normalized; var stand = B.FireSpot + front * 9f; stand.y = one.Valley.Ground.SurfaceHeight(stand.x, stand.z);
            one.Move.Place(stand, Mathf.Atan2(-front.x, -front.z) * Mathf.Rad2Deg); yield return Wait(1f);
            Say($"      he stands {Flat(pt.position - B.transform.position).magnitude:0} m from sleeper {(rules && B == rules.B ? "B" : B.name)}; the eye is {Vector3.Distance(eye, pt.position):0} m off, {eye.y - pt.position.y:0} m up; a free line to it: {g.SightFree(pt.position)}");
            Check22(g.State == GazeState.Wandering && g.Free && calls.Beats == 0, $"no fire lit: no beat, the gaze wanders (state {g.State}, beats {calls.Beats})");

            // the fire lit: the first beat calls it
            int p0 = B.Pulses; B.GateLit = 1; B.GateFaceC = 80f; B.GateSetThaw(0.15f); yield return Until(() => B.Pulses > p0, 40f); float tb = Time.time; float ang = Vector3.Angle(g.Host.WanderAt - eye, B.transform.position - eye); yield return null; yield return null;
            int alive0 = rig.Alive; Check22(SwarmSleeper.WatcherRaid && calls.RaidOn && alive0 == 0 && (RaidClock.I == null || !RaidClock.I.Running), $"the raid switch is on with the gaze: the beat made no machine ({alive0} alive) and the clock stands");
            Check22(B.Pulses > p0 && calls.Taken == 1 && (g.State == GazeState.Turning || g.State == GazeState.Holding) && calls.Source == B, $"the fire lit: the sleeper's first beat called the gaze (state {g.State}, {ang:0} degrees to turn)");
            yield return Until(() => g.Found, 60f); float foundS = Time.time - tb;
            Check22(g.Found && found == 1 && Mathf.Abs(foundS - Mathf.Max(S.foundAfterS, ang / S.turnDegS + S.settleS)) < 1f, $"found {foundS:0.0} s after the first beat (Systems: about 10 s)");
            yield return Until(() => g.State == GazeState.Locked && g.Narrow >= 1f, 15f); yield return Wait(1.5f);
            Check22(g.State == GazeState.Locked && Flat(pt.position - g.LandAt).magnitude < 0.6f && Mathf.Abs(g.LandAt.y - pt.position.y) < 0.6f && (wb.LandAt - g.LandAt).magnitude < 0.01f && wb.Strength > 0.99f,
                $"he stood in the open by the fire: locked, the pool {g.WidthM:0} m wide, {Flat(pt.position - g.LandAt).magnitude:0.00} m from his feet on the field's own ground; Coder 2's light is set there (strength {wb.Strength:0.00}, the view drawn times {wb.DimNow:0.00})");
            { var rc = RaidClock.I; Check22(rc && rc.Running && rc.Source == B && rc.Wave == 1 && rc.Sent == 2 && Mathf.Abs(rc.WaveTimes[0] - (tb + foundS)) < 0.3f, $"found started the raid clock: wave 1 ({(rc ? rc.Sent : 0)} machines) came {(rc && rc.WaveTimes.Count > 0 ? rc.WaveTimes[0] - (tb + foundS) : -1f):0.0} s after found; wave 2 in {(rc ? rc.NextWaveS : -1f):0} s"); }
            // beats go on while he is found: nothing; the fire out: still found
            int tk = calls.Taken, bt = calls.Beats; yield return Until(() => calls.Beats >= bt + 2, 60f);
            Check22(calls.Beats >= bt + 2 && calls.Taken == tk && g.Found, $"{calls.Beats - bt} more beats while he is found: none called it again");
            B.GateLit = 0; yield return Wait(6f); int pOut = B.Pulses; yield return Wait(4f);
            Check22(g.Found && freed == 0 && B.Pulses == pOut, $"the fire out after he is found: he is still found (state {g.State}, wanted {g.Wanted:0}); the beats stopped");
            { var rc = RaidClock.I; yield return Until(() => rc && rc.Wave >= 2, 30f); float w2 = rc && rc.Wave >= 2 ? rc.WaveTimes[1] - rc.WaveTimes[0] : -1f;
              Check22(rc && rc.Running && rc.Wave >= 2 && Mathf.Abs(w2 - 22f) < 0.5f && rc.WaveSizes[1] == 3, $"the fire is out and the raid goes on: wave 2 ({(rc && rc.Wave >= 2 ? rc.WaveSizes[1] : 0)} machines) came {w2:0.0} s after wave 1 (Systems: 22)");
              float n0 = rc.NextWaveS; bool fl = g.Blind(); yield return Wait(0.2f); float n1 = rc.NextWaveS;
              Check22(fl && n1 - n0 > S.blindS - 1f, $"a flash: the next wave was {n0:0.0} s off and is now {n1:0.0} s off (held for the {S.blindS:0} s blind time)");
              int k0 = rc.Wave; float tfl = Time.time - 0.2f; yield return Until(() => rc.Wave > k0, 60f); float came = Time.time - tfl;
              Check22(rc.Wave == k0 + 1 && Mathf.Abs(came - (n0 + S.blindS)) < 1f && g.Found, $"the wave after the flash really came late: wave {k0 + 1} was {n0:0.0} s off at the flash and came {came:0.0} s after it (the {S.blindS:0} s hold); he is still found ({g.State})"); }
            // free, then: the fire out before it settles
            g.LetGo(); yield return null; Check22(RaidClock.I && !RaidClock.I.Running, "free: the raid clock stopped (the living machines stay)"); yield return Until(() => g.State == GazeState.Wandering, 60f); int f0 = found; tk = calls.Taken; B.GateLit = 1; yield return Until(() => calls.Taken > tk, 60f);
            bool called2 = calls.Taken == tk + 1; yield return Until(() => g.State == GazeState.Holding, 60f); yield return Wait(1.5f); B.GateLit = 0; yield return Wait(0.5f); bool back = g.State == GazeState.Returning || g.State == GazeState.Wandering;
            yield return Until(() => g.State == GazeState.Wandering, 60f); yield return Wait(S.settleS + 1f);
            Check22(called2 && back && calls.TakenBack == 1 && found == f0 && g.Free, "lit again: the next beat called it; the fire out 1.5 s into the hold: the call is taken back and he is never found");
            {   // free, then found again by the same sleeper: the raid goes on where it stopped
                var rc = RaidClock.I; int w0 = rc ? rc.Wave : -1; B.GateLit = 1; yield return Until(() => g.Found, 90f); bool run = rc && rc.Running && rc.Source == B; int wNow = rc ? rc.Wave : -1; float nx = rc ? rc.NextWaveS : -1f; float tf = Time.time;
                yield return Until(() => rc && rc.Wave > w0, 40f);
                Check22(g.Found && run && wNow == w0 && rc.Wave == w0 + 1, $"free, then found again by the same sleeper: the clock runs again from wave {w0} (not from wave 1); wave {w0 + 1} was {nx:0.0} s off at found and came {Time.time - tf:0.0} s after it, {(rc && rc.Wave > w0 ? rc.WaveSizes[w0] : 0)} machines");
                g.LetGo(); yield return null;
            }
            Say($"      beats {calls.Beats}: called {calls.Taken}, did nothing {calls.Unheard}, silent {calls.Silent}, taken back {calls.TakenBack}; machines alive {rig.Alive} (the raid clock sent them; a beat itself makes none)");
            Say($"RESULT cw26 the siege field: {(fails22 == 0 ? "PASS" : fails22 + " FAILED")}"); Done(fails22 == 0 ? 0 : 1);
        }
    }
}
