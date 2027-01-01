using System.Collections;
using System.Collections.Generic;
using System.IO;
using GE.Survival.Core;
using GE.Survival.CrashWatch;
using GE.Survival.Loop.EditorTools;
using GE.Survival.One;
using GE.Survival.Snow;
using GE.Survival.Swarm;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Hud.EditorTools
{
    // SLEEPER-MAP-1 (enemy.sleeper_map_stays): two sleepers of this world, one play, any seed (-hoSeed n), the rows from -mySwitches with the switch on. The same evening twice, first the old way (the switch off by hand), then the new:
    // he takes the first one's core, goes to the second, its fire burns, the Watcher finds and loses him three times, a save from between is loaded, he takes the second core. Where is the map, who leads, how many whole readings?
    // The fire, the thaw and the Watcher's find and loss are given by hand (GateLit, GateSetThaw, RaidClock.Begin and End, the calls the Watcher makes); no wave is sent.
    public static partial class HudGate
    {
        static bool twoProof;
        public static void TwoSleepersRun()
        {
            var args = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(args, "-hoSeed"); int seed = i >= 0 && i + 1 < args.Length && int.TryParse(args[i + 1], out int n) ? n : 1;
            UnityEditor.AssetDatabase.LoadAssetAtPath<GE.Survival.Terrain.TerrainSettings>(LandAsset).seed = hullSeed = seed; twoProof = true;
            EditorSceneManager.OpenScene(SleeperStart.LoopScene); SleeperStart.Set(true);
            System.Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1"); GateRun.Begin(); mostS = 1200;
            Begin("two_sleepers.txt", RunWindowBites());
        }

        static IEnumerator TwoSleepers(CrashWatchPatrol patrol)
        {
            O.Clock.Set(DayClock.DayS(O.DaySettings.clock) * 0.5f); O.Snow.SetWeatherNow(WeatherKind.Clear); yield return Kept(8); var made = new List<SwarmSleeper>(); foreach (var x in CrashWatchSleepers.Made) if (x) made.Add(x);
            Say(SwarmSleeper.MapStays, $"seed {CrashWatchRig.I.T.Seed}: enemy.sleeper_map_stays {SwarmSleeper.MapStays}, the Watcher's raids {SwarmSleeper.WatcherRaid}"); Say(made.Count >= 2, $"{made.Count} sleepers in this world"); if (made.Count < 2 || !SwarmSleeper.MapStays) yield break;
            var A = made[0]; var B = made[1]; Log($"   --   the first is {A.name}, the second {B.name}, {FlatM(A.transform.position, B.transform.position):0} m apart"); Say(SwarmSleeper.WatcherRaid && RaidClock.I, "the Watcher's raids are on and the raid clock is there"); if (!SwarmSleeper.WatcherRaid || !RaidClock.I) yield break;
            var old = new int[1]; var now = new int[1]; SwarmSleeper.MapStays = false; yield return Evening("OLD", A, B, false, old); SwarmSleeper.MapStays = true; yield return Evening("NEW", A, B, true, now);
            Say(now[0] < old[0] && now[0] == 0, $"the whole evening: {old[0]} readings of the map in one frame the old way, {now[0]} the new way (the one after the load is not counted)");
        }

        static IEnumerator Evening(string name, SwarmSleeper A, SwarmSleeper B, bool must, int[] total)
        {
            var sw = CrashWatchPatrol.I.Swarm; var clock = RaidClock.I; Vector3 a = A.transform.position, b = B.transform.position; int seen = 0, most = 0; float worst = 0f;
            int Reads() => sw.WholeReads + sw.SoonRushes; void Must(bool ok, string s) { if (must) Say(ok, name + ": " + s); else Log($"   --   {name}: {(ok ? "so" : "NOT so")}: {s}"); }
            string Where() { float da = FlatM(sw.Site, a), db = FlatM(sw.Site, b); return da < 1f ? "the first" : db < 1f ? "the second" : FlatM(sw.Site, CrashWatchRig.I.SiteAt) < 1f ? "the crash" : $"({sw.Site.x:0}, {sw.Site.z:0})"; }
            void Step(string what, bool count = true) { int r = Reads(), n = r - seen; seen = r; if (count) total[0] += n; most = Mathf.Max(most, n); Log($"   --   {name}: {what}: {n} whole reading(s), the longest frame {worst:0} ms; the map is round {Where()}, {(A.Leads ? "the first" : B.Leads ? "the second" : "neither of the two")} leads"); worst = 0f; }
            IEnumerator Watch(double s, System.Action each = null) { double to = NowS + s; while (NowS < to) { Keep(); clock.Hold(30f); yield return null; worst = Mathf.Max(worst, Time.unscaledDeltaTime * 1000f); each?.Invoke(); } }
            IEnumerator Stand(SwarmSleeper s)
            {
                var c = s.transform.position; Vector3 at = c + s.transform.forward * 12f; for (int k = 0; k < 36; k++) { var q = c + Quaternion.Euler(0f, k * 10f, 0f) * s.transform.forward * 12f; var g = O.Valley.Ground; if (!g.Contains(q.x, q.z) || g.WaterDepth(q.x, q.z) > 0.05f || sw.GroundCall.Closed(q.x, q.z, sw.Feet, sw.Blocked)) continue; at = q; break; }
                O.Move.Place(OnLand(at) + Vector3.up * 0.2f, 0f); yield return Kept(1); O.Move.Place(OnLand(at) + Vector3.up * 0.2f, 0f); yield return Kept(4); yield return Until(() => FlatM(sw.Site, c) < 1f && !sw.SiteReading, 120); // his land comes under him; the patrol moves the map a little each frame
                Say(FlatM(sw.Site, c) < 1f && !sw.SiteReading, $"{name}: he stands {FlatM(O.Valley.Player.transform.position, c):0} m from {s.name} and the map is round it, no fire yet");
            }
            void Fresh(SwarmSleeper s) { if (s.Taken) s.LoseCore?.Invoke(); s.GateLit = 0; s.Refreeze(); }
            Fresh(A); Fresh(B); yield return Kept(1);

            // the first half thawed and its fire out, its core still in; he is at the second, which burns with less thaw: found, lost, then its fire goes out too
            yield return Stand(B); seen = Reads(); A.GateSetThaw(0.5f); B.GateSetThaw(0.05f); B.GateLit = 1; int away = 0, all = 0; void Look() { all++; if (FlatM(sw.Site, b) > 1f || !B.Leads) away++; } yield return Watch(1); yield return Watch(1, Look); clock.Begin(B, b); yield return Watch(1, Look); clock.End(); yield return Watch(2, Look); B.GateLit = 0; yield return Watch(2, Look);
            Step("the first half thawed and out, the second burns"); Must(away == 0, $"in {away} of {all} frames the map or the lead was not the second one's, its own fire's end included"); Fresh(A); Fresh(B); yield return Kept(1);

            // the first sleeper: lit, found, lost, its core taken
            yield return Stand(A); seen = Reads(); A.GateSetThaw(0.05f); A.GateLit = 1; yield return Watch(1); Step("the first one's fire burns"); Must(A.Leads && Where() == "the first", "the first leads and the map is round it");
            clock.Begin(A, a); yield return Watch(1); clock.End(); yield return Watch(1); Step("the Watcher found and lost him at the first");

            // what must not break: a raid runs at the first and the second one's fire burns too, with more thaw
            clock.Begin(A, a); yield return Watch(0.5); B.GateSetThaw(0.06f); B.GateLit = 1; bool held = true; yield return Watch(2, () => held &= A.Leads && FlatM(sw.Site, a) < 1f && (sw.Target - A.FireSpot).magnitude < 0.5f); Say(held && clock.Running && clock.Source == A, $"{name}: a raid runs at the first while the second burns: the first leads and the map and the way stay there ({held})"); B.GateLit = 0; B.GateSetThaw(0f); yield return Watch(0.5); clock.End(); yield return Watch(1); Step("that raid");

            A.GateThaw(); yield return Watch(1); A.TakeNow(O.Valley.Player.transform); A.GateLit = 0; yield return Watch(1); Step("he takes the first core"); Say(A.Taken, $"{name}: the first one's core is his");

            // the second: lit, a save, then found and lost three times
            yield return Stand(B); Step("he walks to the second", false); B.GateSetThaw(0.05f); B.GateLit = 1; yield return Watch(1); Step("the second one's fire burns"); Must(B.Leads && Where() == "the second", "the second leads and the map is round it");
            string save = Path.Combine(Path.GetTempPath(), "two_sleepers_check.sav"); Log("   --   " + O.SaveDebug(save)); yield return Watch(1); worst = 0f;
            for (int k = 1; k <= 3; k++)
            {
                clock.Begin(B, b); yield return Watch(1.5); bool there = FlatM(sw.Site, b) < 1f; clock.End(); int frames = 0, off = 0; yield return Watch(3, () => { frames++; if (FlatM(sw.Site, b) > 1f || (sw.Target - B.FireSpot).magnitude > 0.5f || !B.Leads) off++; });
                Step($"find and loss {k}"); Must(there && off == 0, $"found ({there}) and lost: in {off} of {frames} frames after the loss the map, the way or the lead was not the second one's");
            }
            OpenOdd($"{name}: after the third loss", sw, must);

            // the save from between, loaded: the sleepers are not in it, they stay as they are
            Log("   --   " + O.LoadDebug(save)); yield return Watch(7); File.Delete(save); CrashWatchPatrol.I.EnsureSwarm(); yield return Watch(1); Say(CrashWatchPatrol.I.Swarm == sw, $"{name}: after the load it is the same swarm"); sw = CrashWatchPatrol.I.Swarm;
            clock.Begin(B, b); yield return Watch(1.5); Say(A.Taken && !B.Taken && B.FireLit && FlatM(sw.Site, b) < 1f && B.Leads, $"{name}: the save from between the two is loaded and a raid begins: the first is taken ({A.Taken}), the second burns ({B.FireLit}), leads ({B.Leads}), the map is round {Where()}"); OpenOdd($"{name}: in the raid after the load", sw, must); clock.End(); yield return Watch(1); Step("the load, a find and a loss", false); Must(Where() == "the second", "lost after the load: the map stays");

            B.GateThaw(); yield return Watch(1); Step("the second one's ice breaks"); B.TakeNow(O.Valley.Player.transform); B.GateLit = 0; yield return Watch(1); Step("he takes the second core"); Say(B.Taken, $"{name}: the second one's core is his"); Must(B.Leads, "the second leads still, not the first");
            Fresh(A); Fresh(B); A.GateLit = B.GateLit = -1; yield return Kept(1); Log($"   --   {name}: {total[0]} whole readings in this evening, at most {most} in one step; claims so far: kept {SwarmSleeper.ClaimsKept}, read {SwarmSleeper.ClaimsRead}");
        }

        /// <summary>the map in use beside one whole reading made now: how many cells are open on one and closed on the other. A kept map is older than one read at each find, and the ground sinks by itself: up to 3 are let through and named</summary>
        static void OpenOdd(string when, SwarmRig sw, bool must)
        {
            var got = CopyMap(sw); Physics.SyncTransforms(); sw.ReadGround(); typeof(SwarmRig).GetMethod("Walls", Hidden).Invoke(sw, null); var all = CopyMap(sw); MapsDiffer(got, all, out string say); int odd = 0; string at = ""; float fc = Map<float>(sw, "fc");
            for (int c = 0; c < got.Open.Length; c++) if (got.Open[c] != all.Open[c]) { odd++; if (odd <= 6) at += $" ({got.O.x + (c % sw.Nx + 0.5f) * fc:0.0}, {got.O.y + (c / sw.Nx + 0.5f) * fc:0.0}) {(all.Open[c] == 0 ? "closed" : "open")} now;"; }
            string s = $"{when}: the map they walk on beside one read now: {say}{(odd > 0 ? ";" + at : "")}"; if (must) Say(odd <= 3, s); else Log("   --   " + s);
        }
    }
}
