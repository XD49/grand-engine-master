using System.Collections;
using System.Collections.Generic;
using System.Linq;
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
    // the rows from -mySwitches. Asked each time the map has moved, in that very frame: is every cell what one whole reading gives now? Also with him walking
    // into it while it is read, with a trunk, a block and a wall laid meanwhile, and with a raid that begins before it is whole. And on the way: did the old map stay, how long
    // was the longest frame. The places come from this world's own sleepers. Changes only its own machine, solids and wall, and takes them away again.
    public static partial class HudGate
    {
        static bool mapProof;
        public static void MapRead()
        {
            var args = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(args, "-hoSeed"); int seed = i >= 0 && i + 1 < args.Length && int.TryParse(args[i + 1], out int n) ? n : 1;
            UnityEditor.AssetDatabase.LoadAssetAtPath<GE.Survival.Terrain.TerrainSettings>(LandAsset).seed = hullSeed = seed; mapProof = true;
            EditorSceneManager.OpenScene(SleeperStart.LoopScene); SleeperStart.Set(true);
            System.Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1"); GateRun.Begin(); mostS = 1200;
            Begin("map_read.txt", RunWindowBites());
        }

        static T Map<T>(SwarmRig sw, string f) => (T)typeof(SwarmRig).GetField(f, Hidden).GetValue(sw);
        sealed class MapCopy { public byte[] Open, Snow, Wall; public float[] High; public Vector2 O; public int Costly; }
        static MapCopy CopyMap(SwarmRig sw) => new MapCopy { Open = (byte[])Map<byte[]>(sw, "open").Clone(), Wall = (byte[])Map<byte[]>(sw, "wall").Clone(), Snow = (byte[])Map<byte[]>(sw, "snowC")?.Clone(), High = (float[])Map<float[]>(sw, "hgt").Clone(), O = Map<Vector2>(sw, "fo"), Costly = sw.SnowCostCells };
        static int MapsDiffer(MapCopy a, MapCopy b, out string say)
        {
            int open = 0, high = 0, snow = 0, wall = 0; float most = 0f; if (a.O != b.O || a.Open.Length != b.Open.Length) { say = "the two maps do not lie on the same ground"; return -1; }
            for (int c = 0; c < a.Open.Length; c++) { if (a.Open[c] != b.Open[c]) open++; if (a.High[c] != b.High[c]) { high++; most = Mathf.Max(most, Mathf.Abs(a.High[c] - b.High[c])); } if (a.Snow != null && b.Snow != null && a.Snow[c] != b.Snow[c]) snow++; if (a.Wall[c] != b.Wall[c]) wall++; }
            say = $"of {a.Open.Length} cells {open} differ in open or closed, {high} in height (at most {most * 100f:0.000} cm), {snow} in the price of the snow, {wall} in built walls; cells with a snow price {a.Costly} and {b.Costly}"; return open + high + snow + wall + (a.Costly == b.Costly ? 0 : 1);
        }
        static Vector3 OnLand(Vector3 p) { p.y = O.Valley.Ground.SurfaceHeight(p.x, p.z); return p; }
        static int CellAt(SwarmRig sw, Vector3 p) { var o = Map<Vector2>(sw, "fo"); float fc = Map<float>(sw, "fc"); return Mathf.FloorToInt((p.z - o.y) / fc) * sw.Nx + Mathf.FloorToInt((p.x - o.x) / fc); }
        /// <summary>the map as it is in this frame beside one whole reading made now</summary>
        static double SayEqual(SwarmRig sw, string name)
        {
            var got = CopyMap(sw); Physics.SyncTransforms(); var w = System.Diagnostics.Stopwatch.StartNew(); sw.ReadGround(); double whole = w.Elapsed.TotalMilliseconds; typeof(SwarmRig).GetMethod("Walls", Hidden).Invoke(sw, null); var all = CopyMap(sw);
            Say(MapsDiffer(got, all, out string say) == 0, $"{name}: it is cell for cell the map one whole reading gives in the same frame: {say}");
            got.Open[got.Open.Length / 2] ^= 1; Say(MapsDiffer(got, all, out _) != MapsDiffer(all, all, out _), $"{name}: one cell turned over by hand is seen"); return whole;
        }

        /// <summary>the map must go to that place. walk: run beside it, a step a frame. during: called each frame while it is read, with the cells read so far</summary>
        static IEnumerator MapMoves(SwarmRig sw, string name, Vector3 to, IEnumerator walk = null, System.Action<int> during = null)
        {
            var site0 = sw.Site; var open0 = Map<byte[]>(sw, "open"); var was = CopyMap(sw); int moves = sw.SiteMoves, overs = sw.SoonOvers, forced = sw.SoonForced, broke = 0, frames = 0; bool reading = false; float t0 = Time.realtimeSinceStartup, worst = 0f; var before = new List<float>();
            for (int i = 0; i < 60; i++) { if (sw.SiteReading || sw.SiteMoves != moves) break; before.Add(Time.unscaledDeltaTime * 1000f); Keep(); yield return null; }
            int k = sw.Spawn(OnLand(site0 + new Vector3(20f, 0f, 0f)), 0f), gen = k >= 0 ? sw.Gen[k] : -1; // one walks on the old map meanwhile
            while (sw.SiteMoves == moves && Time.realtimeSinceStartup - t0 < 180f)
            {
                Keep(); if (walk != null && walk.MoveNext()) yield return walk.Current; else yield return null;
                if (sw.SiteMoves != moves) break; if (!sw.SiteReading) continue; reading = true; frames++; worst = Mathf.Max(worst, Time.unscaledDeltaTime * 1000f);
                var now = Map<byte[]>(sw, "open"); if (!ReferenceEquals(now, open0) || sw.Site != site0) broke++; else if (during == null) for (int c = 0; c < now.Length; c++) if (now[c] != was.Open[c]) { broke++; break; }
                during?.Invoke(Map<int>(sw, "soonNext"));
            }
            float change = Time.unscaledDeltaTime * 1000f; bool moved = sw.SiteMoves == moves + 1 && FlatM(sw.Site, to) < 1f; Say(moved, $"{name}: the map has moved there"); if (!moved) yield break;
            double whole = SayEqual(sw, name); Log($"   --   {name}: {sw.SiteNote}");
            Say(reading && broke == 0, $"{name}: until then they had the old map ({frames} frames looked at, {broke} not so)");
            Say(sw.SoonOvers == overs && sw.SoonForced == forced, $"{name}: it was not started over ({sw.SoonOvers - overs}) and not finished in one frame ({sw.SoonForced - forced}); {sw.SoonAgain} cells were read again");
            before.Sort(); float mid = before.Count > 0 ? before[before.Count / 2] : 0f;
            Say(sw.SoonMost < 2.0, $"{name}: {sw.SoonMs:0} ms of reading over {sw.SoonFrames} frames, the most in one {sw.SoonMost:0.00} ms, {sw.SoonTook:0.0} s from start till whole; one whole reading now takes {whole:0} ms");
            Log($"   --   {name}: the change of maps itself {sw.SoonSwapMs:0.00} ms; whole frames: {mid:0.0} ms in the middle before, the longest while it read {worst:0.0} ms, the frame of the change {change:0.0} ms");
            if (k >= 0 && sw.IsAlive(k) && sw.Gen[k] == gen) sw.Remove(k); yield return null;
        }
        // a cell of the new map, read already, open, with two open cells to each side
        static bool ReadOpen(SwarmRig sw, int upTo, int nth, out Vector3 at)
        {
            var o = Map<byte[]>(sw, "soonOpen"); var c0 = Map<Vector2>(sw, "soonO"); float fc = Map<float>(sw, "soonFc"); int nx = Map<int>(sw, "soonNx"); at = default;
            for (int c = 3 * nx; c < upTo - 3 * nx; c++) { int x = c % nx; if (x < 3 || x > nx - 4) continue; bool free = true; for (int j = -2; j <= 2 && free; j++) for (int i = -2; i <= 2; i++) if (o[c + j * nx + i] == 0) { free = false; break; } if (!free || nth-- > 0) continue; at = OnLand(new Vector3(c0.x + (x + 0.5f) * fc, 0f, c0.y + (c / nx + 0.5f) * fc)); return true; }
            return false;
        }

        static IEnumerator MapAsked(CrashWatchPatrol patrol)
        {
            var sw = patrol.Swarm; O.Clock.Set(DayClock.DayS(O.DaySettings.clock) * 0.5f); O.Snow.SetWeatherNow(WeatherKind.Clear); yield return Kept(8);
            Log($"   --   enemy.map_read_ms {sw.settings.siteReadMs}, enemy.trail_reread {sw.settings.trailReread}, ground rules {sw.settings.groundRules}, his raids {SwarmSleeper.WatcherRaid}");
            var crash = CrashWatchRig.I.SiteAt; SwarmSleeper s = null; foreach (var x in CrashWatchSleepers.Made) if (x && !x.Taken && FlatM(x.transform.position, crash) > 125f && (!s || FlatM(x.transform.position, crash) < FlatM(s.transform.position, crash))) s = x;
            Say(s, $"seed {CrashWatchRig.I.T.Seed}: a sleeper more than 125 m from the crash"); if (!s) yield break; var at = s.transform.position; Say(FlatM(sw.Site, crash) < 1f, "at the start the map is round the crash");
            bool Free(Vector3 p, float min) { foreach (var x in CrashWatchSleepers.Made) if (x && x != s && !x.Taken && FlatM(x.transform.position, p) < min) return false; var g = O.Valley.Ground; return g.Contains(p.x, p.z) && g.WaterDepth(p.x, p.z) < 0.05f && !sw.GroundCall.Closed(p.x, p.z, sw.Feet, sw.Blocked); }
            Vector3 way = Vector3.zero; for (int a = 0; a < 360 && way == Vector3.zero; a += 10) { var d = Quaternion.Euler(0f, a, 0f) * Vector3.forward; if (Free(at + d * 85f, 115f) && Free(at + d * 94f, 115f) && Free(at + d * 116f, 115f)) way = d; }
            Say(way != Vector3.zero, "a line away from it with dry open ground at 85, 94 and 116 m, and no other sleeper near"); if (way == Vector3.zero) yield break;
            void Put(float m) => O.Move.Place(OnLand(at + way * m), 0f);
            IEnumerator Away() { Put(116f); float t = Time.time; while (FlatM(sw.Site, crash) > 1f && Time.time - t < 90f) { Keep(); yield return null; } Put(94f); yield return Kept(6); Say(FlatM(sw.Site, crash) < 1f && !sw.SiteReading, "94 m from the sleeper, the map round the crash: nothing is read"); }

            Put(94f); yield return Kept(20); Say(FlatM(sw.Site, crash) < 1f && !sw.SiteReading, "94 m from the sleeper nothing is read"); // 20 s: the fine ground comes under him first
            Put(85f); yield return MapMoves(sw, "85 m from the sleeper", at);
            Put(94f); yield return Kept(5); Say(FlatM(sw.Site, at) < 1f && !sw.SiteReading, "back at 94 m it stays round the sleeper");
            Put(116f); yield return MapMoves(sw, "116 m from the sleeper", crash);

            // he walks into the new map while it is read: his own trail. Read at a quarter of the speed, so that he is well inside before it is whole
            yield return Away(); float ms = sw.settings.siteReadMs; sw.settings.siteReadMs = 0.25f; Put(85f); var he = O.Valley.Player.transform; var o1 = new Vector2(at.x - sw.Nx * 0.5f * sw.settings.flowCellM, at.z - sw.Nx * 0.5f * sw.settings.flowCellM); float side = sw.Nx * sw.settings.flowCellM, walked = 0f; var last = he.position;
            yield return MapMoves(sw, "he walks in while it is read", at, GateInput.WalkTo(O.Valley.Camera, he, at + way * 45f, 1f, 60f, 20f), _ => { var p = he.position; if (p.x > o1.x && p.z > o1.y && p.x < o1.x + side && p.z < o1.y + side) walked += FlatM(p, last); last = p; });
            GateInput.Hold(UnityEngine.InputSystem.Key.W, false); sw.settings.siteReadMs = ms; Say(walked > 5f && sw.SoonAgain > 0, $"he walked {walked:0} m on the new map's ground before it was whole, and {sw.SoonAgain} cells were read again");

            // a trunk, a block and a wall laid while it is read, and a small thing put down anew each half second: only their cells are read again
            yield return Away(); var owner = new GameObject("map read check"); GameObject trunk = null, wall = null; Vector3 tAt = default, bAt = default, gAt = default; bool laid = false, taken = false; int drops = 0; float dropT = 0f; Put(85f);
            yield return MapMoves(sw, "a trunk, a block and a wall laid while it is read", at, null, read =>
            {
                int n = Map<byte[]>(sw, "soonOpen").Length;
                if (!laid && read > n / 3 && ReadOpen(sw, read, 0, out tAt) && ReadOpen(sw, read, 400, out bAt) && ReadOpen(sw, read, 800, out gAt))
                {
                    laid = true; trunk = new GameObject("trunk of the check"); trunk.transform.SetPositionAndRotation(tAt + Vector3.up * 0.5f, Quaternion.Euler(0f, 0f, 90f)); var cc = trunk.AddComponent<CapsuleCollider>(); cc.radius = 0.3f; cc.height = 4f; SwarmSolids.Hand(owner, "trunk", trunk.transform, null, SolidRule.Body);
                    SwarmSolids.HandCell(owner, "block", bAt, 0.5f); SwarmSolids.HandCell(owner, "gone", gAt, 0.5f);
                    wall = GameObject.CreatePrimitive(PrimitiveType.Cube); wall.transform.position = bAt + new Vector3(6f, 1f, 0f); wall.transform.localScale = new Vector3(3f, 2.5f, 0.3f); wall.AddComponent<SwarmWallCell>().hp = 1e7f;
                }
                if (laid && !taken && read > n * 2 / 3) { taken = true; SwarmSolids.Drop(owner, "gone"); }
                if (laid && Time.time > dropT) { dropT = Time.time + 0.5f; if (ReadOpen(sw, read, 1000 + 7 * (drops % 20), out var d)) { drops++; SwarmSolids.HandCell(owner, "drop", d, 0.3f); } }
            });
            if (laid && FlatM(sw.Site, at) < 1f) { var open = Map<byte[]>(sw, "open"); Say(open[CellAt(sw, tAt)] == 0 && open[CellAt(sw, bAt)] == 0, "the trunk's and the block's cells are closed on the new map"); Say(taken && open[CellAt(sw, gAt)] != 0, "what was laid and taken away again left its cell open"); Say(Map<byte[]>(sw, "wall").Any(x => x != 0) && drops > 2, $"the wall is on it; {drops} small changes more came meanwhile"); } else Say(false, "the trunk and the block were laid while it was read");
            SwarmSolids.Drop(owner); Object.Destroy(owner); if (trunk) Object.Destroy(trunk); if (wall) Object.Destroy(wall); yield return Kept(1);

            // a raid begins before it is whole: the rest in that one frame
            yield return Away(); Put(85f); yield return Until(() => sw.SiteReading && Map<int>(sw, "soonNext") > Map<byte[]>(sw, "soonOpen").Length / 3, 60);
            int rush = sw.SoonRushes; bool clock = RaidClock.I && SwarmSleeper.WatcherRaid && !RaidClock.I.Running; if (clock) { RaidClock.I.Begin(s, he.position); RaidClock.I.End(); RaidClock.I.Forget(s); } else sw.SiteFinish();
            Say(sw.SoonRushes == rush + 1 && FlatM(sw.Site, at) < 1f && !sw.SiteReading, $"a raid {(clock ? "began" : "was stood in for by its own call (his raids are off here)")} with a third of the map read: in the same frame the map is the sleeper's"); double w1 = SayEqual(sw, "a raid begins"); Say(sw.SoonRushMs < w1 * 1.2, $"a raid begins: the rest took {sw.SoonRushMs:0} ms in one frame, a whole reading {w1:0} ms"); yield return Kept(2);

            // a sleeper lit before it is whole claims the map (SetSite for the same place)
            yield return Away(); Put(85f); yield return Until(() => sw.SiteReading && Map<int>(sw, "soonNext") > Map<byte[]>(sw, "soonOpen").Length / 3, 60);
            rush = sw.SoonRushes; sw.SetSite(at); yield return null; if (Map<byte[]>(sw, "open") == null || Map<float[]>(sw, "hgt") == null) yield return null;
            Say(sw.SoonRushes == rush + 1 && FlatM(sw.Site, at) < 1f && !sw.SiteReading, "a sleeper claims the map with a third of it read: one frame later the map is the sleeper's"); SayEqual(sw, "a sleeper claims it"); yield return Kept(2);

            // he turns back before it is whole: nothing changes, nothing is left reading
            Put(116f); yield return Kept(0.5); bool began = sw.SiteReading; int m = sw.SiteMoves; Put(85f); yield return Kept(2); Say(began && !sw.SiteReading && sw.SiteMoves == m && FlatM(sw.Site, at) < 1f, $"he turns back before it is whole (it had begun: {began}): the map stays where it was and the reading is dropped");
        }
    }
}
