using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using GE.Survival.Core;
using GE.Survival.CrashWatch;
using GE.Survival.One;
using GE.Survival.Loop.EditorTools;
using GE.Survival.Snow;
using GE.Survival.Swarm;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Hud.EditorTools
{
    // MAP-READ-1: the machines' map moves to a sleeper (he within 90 m) and back to the crash (he past 110 m) a little each frame. One play, any seed (-hoSeed n),
    // the rows from -mySwitches. Asked each time the map has moved, in that very frame: is every cell what one whole reading gives now? And on the way: did the
    // old map stay whole, how long was the longest frame. The places come from this world's own sleepers. Reads only, but for two machines and one closed spot of its own.
    public static partial class HudGate
    {
        static bool mapProof;
        public static void MapRead()
        {
            var args = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(args, "-hoSeed"); int seed = i >= 0 && i + 1 < args.Length && int.TryParse(args[i + 1], out int n) ? n : 1;
            UnityEditor.AssetDatabase.LoadAssetAtPath<GE.Survival.Terrain.TerrainSettings>(LandAsset).seed = hullSeed = seed; mapProof = true;
            EditorSceneManager.OpenScene(SleeperStart.LoopScene); SleeperStart.Set(true);
            System.Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1"); GateRun.Begin(); mostS = 900;
            Begin("map_read.txt", RunWindowBites());
        }

        static T Map<T>(SwarmRig sw, string f) => (T)typeof(SwarmRig).GetField(f, Hidden).GetValue(sw);
        sealed class MapCopy { public byte[] Open, Snow; public float[] High; public Vector2 O; public int Costly; }
        static MapCopy CopyMap(SwarmRig sw) => new MapCopy { Open = (byte[])Map<byte[]>(sw, "open").Clone(), Snow = (byte[])Map<byte[]>(sw, "snowC")?.Clone(), High = (float[])Map<float[]>(sw, "hgt").Clone(), O = Map<Vector2>(sw, "fo"), Costly = sw.SnowCostCells };
        static int MapsDiffer(MapCopy a, MapCopy b, out string say)
        {
            int open = 0, high = 0, snow = 0; float most = 0f; if (a.O != b.O || a.Open.Length != b.Open.Length) { say = "the two maps do not lie on the same ground"; return -1; }
            for (int c = 0; c < a.Open.Length; c++) { if (a.Open[c] != b.Open[c]) open++; if (a.High[c] != b.High[c]) { high++; most = Mathf.Max(most, Mathf.Abs(a.High[c] - b.High[c])); } if (a.Snow != null && b.Snow != null && a.Snow[c] != b.Snow[c]) snow++; }
            say = $"of {a.Open.Length} cells {open} differ in open or closed, {high} in height (at most {most * 100f:0.00} cm), {snow} in the price of the snow; cells with a snow price {a.Costly} and {b.Costly}"; return open + high + snow + (a.Costly == b.Costly ? 0 : 1);
        }
        static Vector3 OnLand(Vector3 p) { p.y = O.Valley.Ground.SurfaceHeight(p.x, p.z); return p; }

        /// <summary>he stands still; the map must go to that place within waitS. during: called once, when a third of the new map is in</summary>
        static IEnumerator MapMoves(SwarmRig sw, string name, Vector3 to, System.Action during = null)
        {
            var site0 = sw.Site; var open0 = Map<byte[]>(sw, "open"); var was = CopyMap(sw); int moves = sw.SoonMoves, overs = sw.SoonOvers, broke = 0, frames = 0, k = -1; bool reading = false, done = false; float t0 = Time.realtimeSinceStartup, worst = 0f; var before = new List<float>();
            for (int i = 0; i < 60; i++) { if (sw.SiteReading || sw.SoonMoves != moves) break; before.Add(Time.unscaledDeltaTime * 1000f); Keep(); yield return null; }
            k = sw.Spawn(OnLand(site0 + new Vector3(20f, 0f, 0f)), 0f); int gen = k >= 0 ? sw.Gen[k] : -1; // one walks on the old map meanwhile
            while (sw.SoonMoves == moves && Time.realtimeSinceStartup - t0 < 120f)
            {
                Keep(); yield return null; if (sw.SoonMoves != moves) break; if (!sw.SiteReading) continue; reading = true; frames++; worst = Mathf.Max(worst, Time.unscaledDeltaTime * 1000f);
                var now = Map<byte[]>(sw, "open"); if (!ReferenceEquals(now, open0) || sw.Site != site0) { broke++; continue; } for (int c = 0; c < now.Length; c++) if (now[c] != was.Open[c]) { broke++; break; }
                if (!done && during != null && Map<int>(sw, "soonNext") > now.Length / 3) { done = true; during(); }
            }
            float change = Time.unscaledDeltaTime * 1000f; bool moved = sw.SoonMoves == moves + 1 && FlatM(sw.Site, to) < 1f; Say(moved, $"{name}: the map has moved there"); if (!moved) yield break;
            var got = CopyMap(sw); Physics.SyncTransforms(); var w = System.Diagnostics.Stopwatch.StartNew(); sw.ReadGround(); double whole = w.Elapsed.TotalMilliseconds; var all = CopyMap(sw);
            Say(MapsDiffer(got, all, out string say) == 0, $"{name}: read a little each frame it is cell for cell the map one whole reading gives in the same frame: {say}");
            got.Open[got.Open.Length / 2] ^= 1; Say(MapsDiffer(got, all, out _) == 1, $"{name}: one cell turned over by hand is seen");
            Say(reading && broke == 0, $"{name}: until then they had the old map, whole ({frames} frames looked at, {broke} not so)");
            Say(during == null || sw.SoonOvers > overs, $"{name}: the reading was started over {sw.SoonOvers - overs} time(s){(during == null ? "" : ", as the ground changed meanwhile")}");
            before.Sort(); float mid = before.Count > 0 ? before[before.Count / 2] : 0f;
            Say(sw.SoonMost < 2.0, $"{name}: {sw.SoonMs:0} ms of reading over {sw.SoonFrames} frames, the most in one {sw.SoonMost:0.00} ms, {sw.SoonTook:0.0} s from start till whole; one whole reading now takes {whole:0} ms");
            Log($"   --   {name}: the change of maps itself {sw.SoonSwapMs:0.00} ms; whole frames: {mid:0.0} ms in the middle before, the longest while it read {worst:0.0} ms, the frame of the change {change:0.0} ms");
            if (k >= 0 && sw.IsAlive(k) && sw.Gen[k] == gen) sw.Remove(k); yield return Kept(1);
        }

        static IEnumerator MapAsked(CrashWatchPatrol patrol)
        {
            var sw = patrol.Swarm; O.Clock.Set(DayClock.DayS(O.DaySettings.clock) * 0.5f); O.Snow.SetWeatherNow(WeatherKind.Clear); yield return Kept(8);
            var crash = CrashWatchRig.I.SiteAt; SwarmSleeper s = null; foreach (var x in CrashWatchSleepers.Made) if (x && !x.Taken && FlatM(x.transform.position, crash) > 125f && (!s || FlatM(x.transform.position, crash) < FlatM(s.transform.position, crash))) s = x;
            Say(s, $"seed {CrashWatchRig.I.T.Seed}: a sleeper more than 125 m from the crash"); if (!s) yield break; var at = s.transform.position; Say(FlatM(sw.Site, crash) < 1f, "at the start the map is round the crash");
            bool Free(Vector3 p, float min) { foreach (var x in CrashWatchSleepers.Made) if (x && x != s && !x.Taken && FlatM(x.transform.position, p) < min) return false; var g = O.Valley.Ground; return g.Contains(p.x, p.z) && g.WaterDepth(p.x, p.z) < 0.05f && !sw.GroundCall.Closed(p.x, p.z, sw.Feet, sw.Blocked); }
            Vector3 way = Vector3.zero; for (int a = 0; a < 360 && way == Vector3.zero; a += 10) { var d = Quaternion.Euler(0f, a, 0f) * Vector3.forward; if (Free(at + d * 85f, 115f) && Free(at + d * 94f, 115f) && Free(at + d * 116f, 115f)) way = d; }
            Say(way != Vector3.zero, "a line away from it with dry open ground at 85, 94 and 116 m, and no other sleeper near"); if (way == Vector3.zero) yield break;

            O.Move.Place(OnLand(at + way * 94f), 0f); yield return Kept(20); Say(FlatM(sw.Site, crash) < 1f && !sw.SiteReading, "94 m from the sleeper nothing is read"); // 20 s: the fine ground comes under him first
            O.Move.Place(OnLand(at + way * 85f), 0f); yield return MapMoves(sw, "85 m from the sleeper", at);
            O.Move.Place(OnLand(at + way * 94f), 0f); yield return Kept(5); Say(FlatM(sw.Site, at) < 1f && !sw.SiteReading, "back at 94 m it stays round the sleeper");
            O.Move.Place(OnLand(at + way * 116f), 0f); yield return MapMoves(sw, "116 m from the sleeper", crash);

            // a place closed while it reads: it starts over, and the new map has it closed
            var owner = new GameObject("map read check"); var spot = at + new Vector3(10f, 0f, 10f); int shut = -1;
            O.Move.Place(OnLand(at + way * 94f), 0f); yield return Kept(5); O.Move.Place(OnLand(at + way * 85f), 0f);
            yield return MapMoves(sw, "85 m, a place closed meanwhile", at, () => SwarmSolids.HandCell(owner, "check", spot, 1.5f));
            { var o = Map<Vector2>(sw, "fo"); float fc = Map<float>(sw, "fc"); shut = Map<byte[]>(sw, "open")[Mathf.FloorToInt((spot.z - o.y) / fc) * sw.Nx + Mathf.FloorToInt((spot.x - o.x) / fc)]; } Say(shut == 0, "that place is closed on the new map"); SwarmSolids.Drop(owner); Object.Destroy(owner); yield return Kept(1);

            // he turns back before it is whole: nothing changes, nothing is left reading
            O.Move.Place(OnLand(at + way * 116f), 0f); yield return Kept(0.5); bool began = sw.SiteReading; int m = sw.SoonMoves; O.Move.Place(OnLand(at + way * 85f), 0f); yield return Kept(2); Say(began && !sw.SiteReading && sw.SoonMoves == m && FlatM(sw.Site, at) < 1f, $"he turns back before it is whole (it had begun: {began}): the map stays where it was and the reading is dropped");
        }
    }
}
