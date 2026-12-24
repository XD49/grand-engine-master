using System.Collections;
using GE.Survival.FireScene;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Swarm.EditorTools
{
    // SYS-WATCH-1: "If he dies, he is free: the call is over." On the siege field. WINDOWED:
    //   Unity -projectPath . -executeMethod GE.Survival.Swarm.EditorTools.SwarmGate.RaidDeathGate -logFile <log>
    public static partial class SwarmGate
    {
        public static void RaidDeathGate()
        {
            EditorSceneManager.OpenScene(SiegeScene);
            running = true; fails.Clear(); jobs.Clear(); jobs.Push(RunRaidDeath()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step; EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static IEnumerator RunRaidDeath()
        {
            float t = Time.time; SwarmRig rig = null;
            while (Time.time - t < 60f) { rig = R; if (rig && rig.Host != null && rig.Host.Ready && rig.Host.Player && SwarmSleeper.All.Count >= 2 && Time.time - t > 4f) break; yield return null; }
            var B = Named("Sleeper B"); var cb = Object.FindAnyObjectByType<ColdBody>(); var rc = RaidClock.I; if (!rig || !B || !cb || !rc) { Check(false, "D0: the siege scene did not come up"); yield break; }
            holdCold = true; holdHealth = true; var pl = rig.Host.Player; B.GateLit = 0; rc.settings.speed = 4f; int told = 0; System.Action on = () => told++; RaidClock.DiedInRaid += on;
            SwarmSleeper.WatcherRaid = true; yield return Frames(3);
            rc.Begin(B, B.transform.position); t = Time.time; while (rc.Wave < 2 && Time.time - t < 30f) yield return null;
            int wave = rc.Wave, alive = rig.Alive, kills = rig.Kills; holdHealth = holdCold = false; cb.Hold = false; cb.Kill("the gate"); bool dying = cb.Dying; yield return Frames(2); bool stopped = !rc.Running;
            rc.Begin(B, B.transform.position); bool refused = !rc.Running; float tk = Time.time; int most = wave; while (cb.Dying && Time.time - tk < 10f) { most = Mathf.Max(most, rc.Wave); yield return null; } holdHealth = holdCold = true;
            float up = Time.time - tk; yield return Seconds(10f); most = Mathf.Max(most, rc.Wave);
            Check(dying && stopped && told == 1, $"D1: he dies in the raid: the clock ended {stopped}, told {told} time(s)");
            Check(refused, $"D2: found while he is down: the clock starts {!refused}");
            Check(most == wave && rig.Alive == alive - (rig.Kills - kills), $"D3: on his feet after {up:0.0} s, 10 s more: wave {wave} -> {most} (the next was due in {rc.settings.atS[2] / 4f - rc.settings.atS[1] / 4f:0} s); machines {alive} -> {rig.Alive}, killed {rig.Kills - kills}");
            rc.Begin(B, B.transform.position); bool on2 = rc.Running && rc.Wave == wave; t = Time.time; while (rc.Wave == wave && Time.time - t < 15f) yield return null;
            Check(on2 && rc.Wave == wave + 1, $"D4: found again after the death: it goes on after wave {wave}, wave {rc.Wave} came");
            rc.End(); holdHealth = holdCold = false; cb.Hold = false; cb.Kill("the gate"); yield return Seconds(1f); Check(told == 1, $"D5: he dies with no raid on: told {told} time(s) in all"); while (cb.Dying) yield return null; holdCold = holdHealth = true;
            // the machines after his death: they stay their time (8 s here), then leave
            ClearAll(rig); rc.settings.leaveAfterS = 8f; var lv = rig.GetComponent<SwarmLeave>(); rc.Forget(B); rc.Begin(B, B.transform.position); t = Time.time; while (rc.Wave < 2 && Time.time - t < 30f) yield return null; yield return Seconds(2f);
            int there = rig.Alive + SwarmBreaker.All.Count, g0 = lv.Gone; kills = rig.Kills; holdHealth = holdCold = false; cb.Hold = false; cb.Kill("the gate"); float w0 = Time.time, first = -1f, upS = 0f; while (cb.Dying) { if (first < 0f && lv.Gone > g0) first = Time.time - w0; yield return null; } upS = Time.time - w0; holdCold = holdHealth = true; PutHim(rig, PlaceFrom(rig, B.transform.position, 80f, 40f), B.transform.position);
            while (Time.time - w0 < 150f && rig.Alive + SwarmBreaker.All.Count > 0) { if (first < 0f && (Leaving(rig) > 0 || lv.Gone > g0)) first = Time.time - w0; if (Time.time - w0 > 25f && Time.time - w0 < 25.1f) PutHim(rig, pl.transform.position, pl.transform.position * 2f - B.transform.position); yield return null; }
            Check(told == 2 && there > 0 && first > 7.5f && first < 11f && lv.Gone - g0 == there && rig.Kills == kills, $"D6: he dies, wakes, stands 80 m off: {there} were there, he is up after {upS:0.0} s, the first leaves {first:0.0} s after the death, {lv.Gone - g0} taken away in {Time.time - w0:0} s");
            RaidClock.DiedInRaid -= on; SwarmSleeper.WatcherRaid = false; ClearAll(rig); yield return Frames(2);
        }
    }
}
