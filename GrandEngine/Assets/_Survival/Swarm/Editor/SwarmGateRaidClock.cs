using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using GE.Survival.Core;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Swarm.EditorTools
{
    // WATCH-PLAY-1 step 2: the raid clock and the switch, on the siege field. WINDOWED:
    //   Unity -projectPath . -executeMethod GE.Survival.Swarm.EditorTools.SwarmGate.RaidClockGate -logFile <log>
    // Switch off: a beat makes a wave, the clock will not start. On: beats make nothing, the clock sends the table with the fire out,
    // waits 10 s after the last blast, stops on End and goes on at the same place; a pulled or dropped core is silent.
    public static partial class SwarmGate
    {
        public static void RaidClockGate()
        {
            EditorSceneManager.OpenScene(SiegeScene);
            running = true; fails.Clear(); jobs.Clear(); jobs.Push(RunClock()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step; EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static IEnumerator RunClock()
        {
            float t = Time.time; SwarmRig rig = null;
            while (Time.time - t < 60f) { rig = R; if (rig && rig.Host != null && rig.Host.Ready && rig.Host.Player && SwarmSleeper.All.Count >= 2 && Time.time - t > 4f) break; yield return null; }
            var A = Named("Sleeper A"); var B = Named("Sleeper B"); if (!rig || !A || !B) { Check(false, "RC0: the siege scene did not come up"); yield break; }
            holdCold = true; holdHealth = true; var pl = rig.Host.Player; var rc = RaidClock.I;
            Check(rc, "RC0: the clock is there once a sleeper has armed"); if (!rc) yield break;
            A.GateLit = B.GateLit = 0; yield return Frames(3);
            int beats = 0, blasts = 0; bool lit = false, before = false; SwarmSleeper who = null;
            System.Action<SwarmSleeper, Vector3, bool> onBeat = (s, at, l) => { beats++; who = s; lit = l; before = s.WaveSizes.Count == s.Pulses - 1; };
            System.Action<SwarmSleeper> onBlast = s => blasts++;
            SwarmSleeper.Beat += onBeat; SwarmSleeper.Blasted += onBlast;

            // off: as today
            Check(!SwarmSleeper.WatcherRaid, "RC1: the switch is off by default");
            B.GateSetThaw(0.6f); B.GateFaceC = 80f; B.GateLit = 1; int p0 = B.Pulses; float tw = Time.time;
            while (Time.time - tw < 15f && B.WaveSizes.Count(w => w > 0) == 0) yield return null;
            rc.Begin(B, pl.transform.position);
            Check(B.WaveSizes.Any(w => w > 0) && !rc.Running && beats == B.Pulses - p0 && who == B && lit && before, $"RC1: switch off: a beat made a wave of {B.WaveSizes.LastOrDefault()}, {beats} beat event(s) for {B.Pulses - p0} beats, raised before the wave {before}, fire lit {lit}; Begin refused {!rc.Running}");
            ClearAll(rig); yield return Frames(3);

            // on: the beats call only
            SwarmSleeper.WatcherRaid = true; B.GateSetThaw(0.85f); beats = 0; int p1 = B.Pulses, w1 = B.WaveSizes.Count; tw = Time.time;
            while (Time.time - tw < 80f && B.Pulses - p1 < 6) { B.GateSetThaw(0.85f); yield return null; } // past a breaker's turn (every 4th beat)
            Check(B.Pulses - p1 >= 6 && beats == B.Pulses - p1 && B.WaveSizes.Skip(w1).All(w => w == 0) && rig.Alive == 0 && SwarmBreaker.All.Count == 0,
                $"RC2: switch on: {beats} beats in {Time.time - tw:0} s at thaw 0.85, {rig.Alive} machines, {SwarmBreaker.All.Count} breakers");

            // found, and the fire goes out at once
            B.GateLit = 0; B.GateFaceC = -1f; float tb = Time.time; int pOut = B.Pulses; rc.Begin(B, pl.transform.position); rc.Begin(B, pl.transform.position);
            var T = rc.settings; int most = 0, full = 0; float ms = 0f, frame = 0f, shift = 0f; bool blasted = false, paused = false; var due = new List<float>(); var room = new List<int>(); var pauseBad = 0;
            while (rc.Wave < rc.Waves && Time.time - tb < 180f)
            {
                int w = rc.Wave, a = rig.Alive; yield return null; most = Mathf.Max(most, rig.Alive); ms = Mathf.Max(ms, rig.UpdateMs); frame = Mathf.Max(frame, Time.unscaledDeltaTime * 1000f);
                if (rc.Wave > w) { due.Add(tb + T.atS[w] + shift); room.Add(Mathf.Min(T.machines[w], T.maxAlive - a)); if (T.machines[w] > T.maxAlive - a) full++; if (rc.Wave == 7) ClearAll(rig); }
                if (rc.Wave == 2 && !blasted && Time.time - rc.WaveTimes[1] > 5f) { blasted = true; B.GateThaw(); shift += B.settings.blastQuietS; }
                if (rc.Wave == 4 && !paused && Time.time - rc.WaveTimes[3] > 3f)
                {
                    paused = true; float tp = Time.time; int alive = rig.Alive, kills = rig.Kills; rc.End(); yield return Seconds(20f);
                    if (rc.Wave != 4 || rc.Running || rig.Alive != alive - (rig.Kills - kills)) pauseBad++; Log($"RC5: free for 20 s: wave still {rc.Wave}, alive {alive} -> {rig.Alive}, killed {rig.Kills - kills}");
                    rc.Begin(B, pl.transform.position); shift += Time.time - tp;
                }
            }
            float worst = 0f; for (int i = 0; i < due.Count && i < rc.WaveTimes.Count; i++) worst = Mathf.Max(worst, Mathf.Abs(rc.WaveTimes[i] - due[i]));
            string sizes = string.Join(",", rc.WaveSizes), rooms = string.Join(",", room);
            Check(rc.Wave == 9 && worst < 0.5f, $"RC3: the fire out from the start: {rc.Wave} waves of 9 came, the worst {worst:0.00} s off the table; at {string.Join(",", rc.WaveTimes.Select(x => (x - tb).ToString("0")))} s");
            Check(rc.WaveSizes.SequenceEqual(room) && most <= T.maxAlive && full > 0, $"RC3: sizes {sizes} (room for {rooms}); most alive {most} of {T.maxAlive}; {full} wave(s) met the limit");
            Check(rc.Breakers == 1 && SwarmBreaker.All.Count == 1, $"RC3: one breaker, with wave {T.breakerWave}: {rc.Breakers} sent, {SwarmBreaker.All.Count} there");
            Check(blasts == 1 && B.Pulses == pOut, $"RC4: the last blast told {blasts} time(s); the raid waited {B.settings.blastQuietS:0} s (in the times above); beats with the fire out {B.Pulses - pOut}");
            Check(paused && pauseBad == 0, "RC5: End: no new wave, nobody taken away; Begin again went on with wave 5");
            Check(rc.NextWaveS == -1f, $"RC5: after the table: next wave {rc.NextWaveS} (-1 = none)");
            Log($"RC: swarm code worst {ms:0.0} ms, whole frame worst {frame:0} ms");

            // the other sleeper has its own table; a flash (Hold) moves it; and each goes on where it stopped
            ClearAll(rig); rc.Begin(A, pl.transform.position); float ta = Time.time; int a0 = rc.Wave; while (rc.Wave < 1 && Time.time - ta < 5f) yield return null; int a1 = rc.Wave; float w1At = Time.time;
            yield return Seconds(3f); rc.Hold(5f); rc.Hold(2f); float left0 = rc.NextWaveS; yield return Seconds(4.5f); float left1 = rc.NextWaveS; while (rc.Wave < 2 && Time.time - ta < 60f) yield return null; float gap = Time.time - w1At;
            Check(a0 == 0 && a1 == 1 && Mathf.Abs(gap - 27f) < 0.5f, $"RC10: a flash holds the clock 5 s (a shorter one on top adds nothing): wave 2 came {gap:0.0} s after wave 1 (22 + 5); next wave read {left0:0.0} s, {left1:0.0} s after 4.5 s");
            rc.Begin(B, pl.transform.position); int bAgain = rc.Wave; yield return Seconds(3f); int bStill = rc.Wave; rc.Begin(A, pl.transform.position); int aAgain = rc.Wave; ta = Time.time; while (rc.Wave < 3 && Time.time - ta < 40f) yield return null;
            Check(bAgain == 9 && bStill == 9 && aAgain == 2 && rc.Wave == 3, $"RC11: two sleepers: B again: wave {bAgain} of 9, none new ({bStill}); A again went on after wave {aAgain}, then sent wave {rc.Wave}");

            // the core pulled, then dropped: silent
            ClearAll(rig); rc.End(); yield return Frames(3); beats = 0; int pc = B.Pulses; float esc = B.settings.escapeM; B.settings.escapeM = 0.5f; B.TakeNow(pl.transform); yield return Seconds(9f);
            Check(B.Taken && beats == 0 && B.Pulses == pc && !rig.FollowPlayer && !B.Escaped && SwarmSleeper.LitSite() == Fire(rig), $"RC6: core carried 9 s: beats {beats}, the swarm led to him {rig.FollowPlayer}, escaped {B.Escaped}, breakers' home at the fire {SwarmSleeper.LitSite() == Fire(rig)}");
            B.settings.escapeM = esc; var at0 = pl.transform.position; typeof(SwarmSleeper).GetMethod("Drop", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(B, new object[] { at0 }); yield return Seconds(9f);
            Check(B.Dropped && beats == 0 && (rig.Target - B.DropAt).magnitude > 3f && !SwarmSleeper.Guarding(at0 + Vector3.right * 30f), $"RC6: core dropped 9 s: beats {beats}, the swarm's target is {(rig.Target - B.DropAt).magnitude:0} m from it");
            // off again in the middle: the old rules at once
            SwarmSleeper.WatcherRaid = false; yield return Seconds(3f);
            Check(beats > 0 && B.Leads && (rig.Target - B.DropAt).magnitude < 0.5f, $"RC7: switched off with the core on the snow: beats {beats}, the swarm's target {(rig.Target - B.DropAt).magnitude:0.0} m from it");
            B.TakeNow(pl.transform); yield return Seconds(7f); Check(rig.FollowPlayer && B.Taken, $"RC7: carried with the switch off: the swarm led to him {rig.FollowPlayer}");
            B.Refreeze(); yield return Frames(3); SwarmSleeper.WatcherRaid = true; rc.Begin(B, pl.transform.position); Check(rc.Wave == 0, $"RC11: B frozen again starts over: wave {rc.Wave}"); rc.End(); SwarmSleeper.WatcherRaid = false;

            // no sleeper: round a place
            SwarmSleeper.WatcherRaid = true; ClearAll(rig); var place = pl.transform.position; rc.Begin(null, place); float tn = Time.time; while (rc.Wave < 1 && Time.time - tn < 5f) yield return null;
            float near = 999f, far = 0f; for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k)) { var d = rig.Pos[k] - place; d.y = 0f; near = Mathf.Min(near, d.magnitude); far = Mathf.Max(far, d.magnitude); }
            Check(rc.Wave == 1 && rig.Alive == 2 && near > 35f && far < 62f && rig.FollowPlayer, $"RC8: with no sleeper: wave 1 after {Time.time - tn:0.00} s, {rig.Alive} machines {near:0}-{far:0} m from the place, led to him {rig.FollowPlayer}");
            SwarmSleeper.WatcherRaid = false; yield return Frames(2); Check(!rc.Running, "RC8: the switch off stops the clock");

            // a crowd held in a 6 m pool, for Coder 2's measure: what the machines alone cost here
            ClearAll(rig); yield return Seconds(2f); float f0 = 0f, f40 = 0f, u0 = 0f, u40 = 0f; int N = 240; var mid = pl.transform.position;
            for (int i = 0; i < N; i++) { yield return null; f0 += Time.unscaledDeltaTime * 1000f / N; u0 += rig.UpdateMs / N; }
            var crowd = SwarmCrowd.Stand(mid, 6f, 40); float hp0 = rig.Kills, out6 = 0f; yield return Seconds(1f);
            for (int i = 0; i < N; i++) { yield return null; f40 += Time.unscaledDeltaTime * 1000f / N; u40 += rig.UpdateMs / N; for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k)) { var d = rig.Pos[k] - mid; d.y = 0f; out6 = Mathf.Max(out6, d.magnitude); } }
            int stood = crowd.Standing; crowd.Clear(); yield return Frames(2);
            Check(stood == 40 && out6 < 6.5f && rig.Alive == 0, $"RC9: a crowd: {stood} of 40 stood, the farthest {out6:0.0} m from the middle, gone after Clear: {rig.Alive} left");
            Log($"RC9: mean frame {f0:0.0} ms with none, {f40:0.0} ms with 40; the swarm's code {u0:0.00} -> {u40:0.00} ms");
            SwarmSleeper.Beat -= onBeat; SwarmSleeper.Blasted -= onBlast;
        }
        static Vector3 Fire(SwarmRig rig) => SwarmSleeper.All.First(s => s.Leads).FireSpot;
        static void ClearAll(SwarmRig rig) { rig.Clear(); foreach (var b in SwarmBreaker.All.ToArray()) if (b) Object.Destroy(b.gameObject); }
    }
}
