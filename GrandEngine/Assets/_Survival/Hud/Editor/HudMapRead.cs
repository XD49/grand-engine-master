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
        static bool mapProof; static string stepNote = "";
        public static void MapRead()
        {
            var args = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(args, "-hoSeed"); int seed = i >= 0 && i + 1 < args.Length && int.TryParse(args[i + 1], out int n) ? n : 1;
            UnityEditor.AssetDatabase.LoadAssetAtPath<GE.Survival.Terrain.TerrainSettings>(LandAsset).seed = hullSeed = seed; mapProof = true;
            EditorSceneManager.OpenScene(SleeperStart.LoopScene); SleeperStart.Set(true);
            System.Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1"); GateRun.Begin(); mostS = 1200;
            Begin("map_read.txt", RunWindowBites());
        }

        // the world is not in reach of this assembly: by name
        static float DriftMs() { foreach (var b in Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None)) if (b.GetType().Name == "SurvivalWorld") return (float)b.GetType().GetField("WorstRefreshMs").GetValue(b); return -1f; }
        static T Map<T>(SwarmRig sw, string f) => (T)typeof(SwarmRig).GetField(f, Hidden).GetValue(sw);
        sealed class MapCopy { public byte[] Open, Snow, Wall; public float[] High; public Vector2 O; public int Costly; }
        static MapCopy CopyMap(SwarmRig sw) => new MapCopy { Open = (byte[])Map<byte[]>(sw, "open").Clone(), Wall = (byte[])Map<byte[]>(sw, "wall").Clone(), Snow = (byte[])Map<byte[]>(sw, "snowC")?.Clone(), High = (float[])Map<float[]>(sw, "hgt").Clone(), O = Map<Vector2>(sw, "fo"), Costly = sw.SnowCostCells };
        static int MapsDiffer(MapCopy a, MapCopy b, out string say)
        {
            int open = 0, high = 0, snow = 0, wall = 0; float most = 0f; /* high: more than 1 cm apart. The game itself tells of drifted snow only from 1 cm on (DriftSettings.writeStep), so a smaller step can't be read again; the largest is always printed */ int little = 0; if (a.O != b.O || a.Open.Length != b.Open.Length) { say = "the two maps do not lie on the same ground"; return -1; }
            for (int c = 0; c < a.Open.Length; c++) { if (a.Open[c] != b.Open[c]) open++; float up = Mathf.Abs(a.High[c] - b.High[c]); if (up > 0.01f) high++; else if (up > 0f) little++; most = Mathf.Max(most, up); if (a.Snow != null && b.Snow != null && a.Snow[c] != b.Snow[c]) snow++; if (a.Wall[c] != b.Wall[c]) wall++; }
            say = $"of {a.Open.Length} cells {open} differ in open or closed, {high} in height by more than 1 cm and {little} by less (the largest {most * 100f:0.000} cm), {snow} in the price of the snow, {wall} in built walls; cells with a snow price {a.Costly} and {b.Costly}"; return open + high + snow + wall + (a.Costly == b.Costly ? 0 : 1);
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
        static IEnumerator MapMoves(SwarmRig sw, string name, Vector3 to, IEnumerator walk = null, System.Action<int> during = null, bool old = false, bool who = false)
        {
            var site0 = sw.Site; var open0 = Map<byte[]>(sw, "open"); var was = CopyMap(sw); int moves = sw.SiteMoves, overs = sw.SoonOvers, forced = sw.SoonForced, broke = 0, frames = 0; bool reading = false; float t0 = Time.realtimeSinceStartup, worst = 0f; var before = new List<float>(); double most = System.Math.Max(2.0, sw.settings.siteReadMs + 1.0); SwarmRig.GateParts = true; SwarmRig.GateLongMs = most; int ownLong = 0; // from before the first read frame on, so every one is timed
            for (int i = 0; i < 60; i++) { if (sw.SiteReading || sw.SiteMoves != moves) break; before.Add(Time.unscaledDeltaTime * 1000f); Keep(); yield return null; }
            int gc0 = System.GC.CollectionCount(0), gcWorst = 0; string worstWas = ""; var chunks = Object.FindObjectsByType<GroundChunks>(FindObjectsSortMode.None); int dirty0 = 0, lastLaid = -1, over50 = 0; stepNote = ""; SwarmRig.GateWho = who; /* asking who marked costs a look at the callers for each mark: only where it is wanted */
            int k = sw.Spawn(OnLand(site0 + new Vector3(20f, 0f, 0f)), 0f), gen = k >= 0 ? sw.Gen[k] : -1; // one walks on the old map meanwhile
            while (sw.SiteMoves == moves && Time.realtimeSinceStartup - t0 < 180f)
            {
                Keep(); if (walk != null && walk.MoveNext()) yield return walk.Current; else yield return null;
                if (sw.SiteMoves != moves) break; if (!sw.SiteReading) continue; reading = true; frames++; int gc1 = System.GC.CollectionCount(0), dirty = 0; foreach (var x in chunks) if (x) dirty += x.Waiting;
                string parts = sw.PartsBefore(out double sum); if (Time.unscaledDeltaTime > 0.05f) over50++; // this frame's delta is the length of the frame before
                { float ms = Time.unscaledDeltaTime * 1000f; double own = sw.CheckBefore; if (ms - own > 100) Log($"   --   {name}: A WHOLE FRAME OF {ms:0} ms, frame {frames}: the swarm's parts {sum:0.0} ms ({parts}); C#'s memory clean-ups {gc1 - gc0}; ground chunks waiting {dirty0} before, {dirty} after; {(lastLaid == frames - 1 ? "the check laid something in it; " : "")}not the swarm's {ms - sum:0} ms (no timer knows more)"); else if (ms > 100) ownLong++; }
                if (Time.unscaledDeltaTime * 1000f > worst) { worst = Time.unscaledDeltaTime * 1000f; worstWas = $"frame {frames} of it, {sw.SoonFrames} read; memory clean-ups {gc1 - gc0}; ground chunks waiting {dirty0} before, {dirty} after; {(lastLaid < 0 ? "the check had laid nothing" : $"the check last laid something {frames - lastLaid} frames before")}. THE SWARM'S PARTS OF IT, {sum:0.0} ms in all: {parts}; not the swarm's: {Time.unscaledDeltaTime * 1000f - sum:0.0} ms"; } gc0 = gc1; dirty0 = dirty;
                var now = Map<byte[]>(sw, "open"); if (!ReferenceEquals(now, open0) || sw.Site != site0) broke++; else if (during == null) for (int c = 0; c < now.Length; c++) if (now[c] != was.Open[c]) { broke++; break; }
                stepNote = ""; during?.Invoke(Map<int>(sw, "soonNext")); if (stepNote != "") lastLaid = frames;
            }
            SwarmRig.GateWho = SwarmRig.GateParts = false;
            float change = Time.unscaledDeltaTime * 1000f; bool moved = sw.SiteMoves == moves + 1 && FlatM(sw.Site, to) < 1f; Say(moved, $"{name}: the map has moved there"); if (!moved) yield break;
            double whole = SayEqual(sw, name); Log($"   --   {name}: {sw.SiteNote}");
            Say(reading && broke == 0, $"{name}: until then they had the old map ({frames} frames looked at, {broke} not so)");
            string how = $"{name}: it was not started over ({sw.SoonOvers - overs}) and not finished in one frame ({sw.SoonForced - forced}); {sw.SoonAgain} cells were asked again, {sw.SoonCheap} only looked at the cheap way"; if (old) Log("   --   (the old way, to compare) " + how); else Say(sw.SoonOvers == overs && sw.SoonForced == forced, how);
            before.Sort(); float mid = before.Count > 0 ? before[before.Count / 2] : 0f;
            // THE CLAIM WAS CHANGED on 1 Jan 2027 (the Office Lead's yes): it was "the most in one frame under the limit". Now and then ONE question to the physics takes about 3 ms (seed 7: 3.15 of
            // 4.04 ms, and 3.17 in the old way too), and no reading in steps of one question can go under that. So: (a) a frame without its one slowest question is under the limit as it was,
            // (b) the slowest question is under 6 ms and no more than 3 frames of a reading need this rule. Each such frame is in the log with its cell, place and ms
            bool rest = sw.SoonRestMost < most, slow = sw.SoonSlowMost < 6.0 && sw.SoonLong.Count <= 3, timedAll = sw.SoonTimed == sw.SoonFrames;
            string a = $"{name}: (a) without its one slowest question no frame read longer than {sw.SoonRestMost:0.00} ms (the limit {most:0.0}); {sw.SoonTimed} of {sw.SoonFrames} frames timed", b = $"{name}: (b) the slowest single question took {sw.SoonSlowMost:0.00} ms (the limit 6), and {sw.SoonLong.Count} frames were over {most:0.0} ms only through one question (3 at most)";
            if (old) { Log("   --   (the old way, to compare) " + a); Log("   --   (the old way, to compare) " + b); } else { Say(rest && timedAll, a); Say(slow, b); }
            foreach (var l in sw.SoonLong) Log($"   --   {name}: a frame with {l.Ms:0.00} ms of reading: its slowest question {l.SlowMs:0.00} ms, cell {l.Cell} at ({l.At.x:0.0}, {l.At.y:0.0}), {(l.Open ? "open" : "closed")}; the rest {l.Ms - l.SlowMs:0.00} ms");
            if (ownLong > 0) Log($"   --   {name}: {ownLong} more whole frames over 100 ms only through the check's own asking who marked");
            Log($"   --   {name}: {sw.SoonMs:0} ms of reading over {sw.SoonFrames} frames, the most in one {sw.SoonMost:0.00} ms, {sw.SoonTook:0.0} s from start till whole on this run's clock, which steps 1/30 s a frame: {sw.SoonFrames / 60f:0.0} s at 60 frames a second, {sw.SoonFrames / 30f:0.0} s at 30; one whole reading now takes {whole:0} ms");
            Log($"   --   {name}: the change of maps itself {sw.SoonSwapMs:0.00} ms; whole frames: {mid:0.0} ms in the middle before, the longest while it read {worst:0.0} ms, the frame before the change {change:0.0} ms");
            Log($"   --   {name}: the frame with the most reading ({sw.SoonMost:0.00} ms): {sw.SoonMostWas}"); Log($"   --   {name}: the longest whole frame ({worst:0.0} ms; {over50} of {frames} over 50 ms{(who ? "; asking who marked makes this run's frames longer" : "")}): {worstWas}; the land's slow drift took at most {DriftMs():0.0} ms in any frame since the start"); int all = 0, same = 0; foreach (var v in sw.Who.Values) { all += v[2]; same += v[3]; }
            if (who) Log($"   --   {name}: WHO MARKED, {all} cells read again, {same} of them had not changed"); foreach (var w in sw.Who.OrderByDescending(x => x.Value[1]).Take(8)) Log($"          {w.Key}: {w.Value[0]} marks, {w.Value[1]} cells marked, {w.Value[2]} read again: {w.Value[3]} not changed, {w.Value[4]} in height alone, {w.Value[2] - w.Value[3] - w.Value[4]} in open or price; {w.Value[5]} of them asked if they are closed");
            if (k >= 0 && sw.IsAlive(k) && sw.Gen[k] == gen) sw.Remove(k); yield return null;
        }
        /// <summary>what one whole reading is made of: the closed-ground question (physics), the height, the price of the snow</summary>
        static void SayParts(SwarmRig sw)
        {
            var o = Map<Vector2>(sw, "fo"); float fc = Map<float>(sw, "fc"); int nx = sw.Nx, n = nx * nx; var gc = sw.GroundCall; var g = O.Valley.Ground; float sum = 0f; int shut = 0; double Part(System.Action<float, float> ask) { var w = System.Diagnostics.Stopwatch.StartNew(); for (int c = 0; c < n; c++) ask(o.x + (c % nx + 0.5f) * fc, o.y + (c / nx + 0.5f) * fc); return w.Elapsed.TotalMilliseconds; }
            double a = Part((x, z) => { if (gc.Closed(x, z, sw.Feet, sw.Blocked)) shut++; }), b = Part((x, z) => sum += g.SurfaceHeight(x, z)), d = Part((x, z) => sum += gc.SnowRule(x, z)); Log($"   --   one whole reading in parts: is the cell closed {a:0} ms, its height {b:0.0} ms, its snow {d:0.0} ms ({shut} of {n} closed)");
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
            var crash = CrashWatchRig.I.SiteAt; SwarmSleeper s = null; var far = new List<SwarmSleeper>(); foreach (var x in CrashWatchSleepers.Made) if (x && !x.Taken && FlatM(x.transform.position, crash) > 125f) far.Add(x); far.Sort((a, b) => FlatM(a.transform.position, crash).CompareTo(FlatM(b.transform.position, crash)));
            Say(far.Count > 0, $"seed {CrashWatchRig.I.T.Seed}: {far.Count} sleepers more than 125 m from the crash"); if (far.Count == 0) yield break; Say(FlatM(sw.Site, crash) < 1f, "at the start the map is round the crash");
            bool Free(Vector3 p, float min) { foreach (var x in CrashWatchSleepers.Made) if (x && x != s && !x.Taken && FlatM(x.transform.position, p) < min) return false; var g = O.Valley.Ground; return g.Contains(p.x, p.z) && g.WaterDepth(p.x, p.z) < 0.05f && !sw.GroundCall.Closed(p.x, p.z, sw.Feet, sw.Blocked); }
            Vector3 way = Vector3.zero, at = default; int asked = 0; foreach (var one in far) { if (way != Vector3.zero) break; s = one; at = s.transform.position; asked++; for (int a = 0; a < 360 && way == Vector3.zero; a += 10) { var d = Quaternion.Euler(0f, a, 0f) * Vector3.forward; if (Free(at + d * 85f, 115f) && Free(at + d * 94f, 115f) && Free(at + d * 116f, 115f)) way = d; } }
            Say(way != Vector3.zero, $"a line away from a sleeper with dry open ground at 85, 94 and 116 m, and no other sleeper near: {asked} sleepers asked, the one taken is {FlatM(at, crash):0} m from the crash"); if (way == Vector3.zero) yield break;
            void Put(float m) => O.Move.Place(OnLand(at + way * m), 0f);
            IEnumerator Away() { Put(116f); float t = Time.time; while (FlatM(sw.Site, crash) > 1f && Time.time - t < 90f) { Keep(); yield return null; } Put(94f); yield return Kept(6); Say(FlatM(sw.Site, crash) < 1f && !sw.SiteReading, "94 m from the sleeper, the map round the crash: nothing is read"); }

            Put(94f); yield return Kept(20); Say(FlatM(sw.Site, crash) < 1f && !sw.SiteReading, "94 m from the sleeper nothing is read"); // 20 s: the fine ground comes under him first
            Put(85f); yield return MapMoves(sw, "85 m from the sleeper", at, who: true);
            Put(94f); yield return Kept(5); Say(FlatM(sw.Site, at) < 1f && !sw.SiteReading, "back at 94 m it stays round the sleeper");
            Put(116f); yield return MapMoves(sw, "116 m from the sleeper", crash);

            // the same way at 2 ms a frame (enemy.map_read_ms 2), and what the parts of a whole reading cost
            yield return Away(); float usual = sw.settings.siteReadMs; sw.settings.siteReadMs = 2f; Put(85f); yield return MapMoves(sw, "85 m, 2 ms a frame", at); sw.settings.siteReadMs = usual; SayParts(sw);

            // he walks into the new map while it is read: his own trail. Read at a quarter of the speed, so that he is well inside before it is whole
            yield return Away(); float ms = sw.settings.siteReadMs; sw.settings.siteReadMs = 0.25f; Put(85f); var he = O.Valley.Player.transform; var o1 = new Vector2(at.x - sw.Nx * 0.5f * sw.settings.flowCellM, at.z - sw.Nx * 0.5f * sw.settings.flowCellM); float side = sw.Nx * sw.settings.flowCellM, walked = 0f; var last = he.position;
            yield return MapMoves(sw, "he walks in while it is read", at, GateInput.WalkTo(O.Valley.Camera, he, at + way * 45f, 1f, 60f, 20f), _ => { var p = he.position; if (p.x > o1.x && p.z > o1.y && p.x < o1.x + side && p.z < o1.y + side) walked += FlatM(p, last); last = p; });
            GateInput.Hold(UnityEngine.InputSystem.Key.W, false); sw.settings.siteReadMs = ms; Say(walked > 5f && sw.SoonAgain + sw.SoonCheap > 0, $"he walked {walked:0} m on the new map's ground before it was whole; {sw.SoonAgain} cells were asked again and {sw.SoonCheap} looked at the cheap way");
            // the same walk the old way (every touched spot asks the closed question): both counts side by side, nothing demanded of it
            int newAsk = sw.SoonAgain, newCheap = sw.SoonCheap, newFrames = sw.SoonFrames; double newMs = sw.SoonMs; yield return Away(); sw.settings.siteReadMs = 0.25f; SwarmRig.GateAskAll = true; Put(85f); yield return MapMoves(sw, "he walks in, the old way", at, GateInput.WalkTo(O.Valley.Camera, he, at + way * 45f, 1f, 60f, 20f), _ => { }, true, true); SwarmRig.GateAskAll = false; GateInput.Hold(UnityEngine.InputSystem.Key.W, false); sw.settings.siteReadMs = ms;
            Say(newAsk < sw.SoonAgain, $"the same walk, new and old: {newAsk} and {sw.SoonAgain} cells asked again ({newCheap} and {sw.SoonCheap} the cheap way), {newFrames} and {sw.SoonFrames} frames till whole, {newMs:0} and {sw.SoonMs:0} ms of reading");

            // a trunk, a block and a wall laid while it is read, and a small thing put down anew each half second: only their cells are read again
            yield return Away(); var owner = new GameObject("map read check"); GameObject trunk = null, wall = null; Vector3 tAt = default, bAt = default, gAt = default; bool laid = false, taken = false; int drops = 0; float dropT = 0f; Put(85f);
            yield return MapMoves(sw, "a trunk, a block and a wall laid while it is read", at, null, read =>
            {
                int n = Map<byte[]>(sw, "soonOpen").Length;
                if (!laid && read > n / 3 && ReadOpen(sw, read, 0, out tAt) && ReadOpen(sw, read, 400, out bAt) && ReadOpen(sw, read, 800, out gAt))
                {
                    laid = true; stepNote = "the check laid its trunk, block and wall"; trunk = new GameObject("trunk of the check"); trunk.transform.SetPositionAndRotation(tAt + Vector3.up * 0.5f, Quaternion.Euler(0f, 0f, 90f)); var cc = trunk.AddComponent<CapsuleCollider>(); cc.radius = 0.3f; cc.height = 4f; SwarmSolids.Hand(owner, "trunk", trunk.transform, null, SolidRule.Body);
                    SwarmSolids.HandCell(owner, "block", bAt, 0.5f); SwarmSolids.HandCell(owner, "gone", gAt, 0.5f);
                    wall = GameObject.CreatePrimitive(PrimitiveType.Cube); wall.transform.position = bAt + new Vector3(6f, 1f, 0f); wall.transform.localScale = new Vector3(3f, 2.5f, 0.3f); wall.AddComponent<SwarmWallCell>().hp = 1e7f;
                }
                if (laid && !taken && read > n * 2 / 3) { taken = true; SwarmSolids.Drop(owner, "gone"); }
                if (laid && Time.time > dropT) { dropT = Time.time + 0.5f; if (ReadOpen(sw, read, 1000 + 7 * (drops % 20), out var d)) { drops++; stepNote = "the check laid one small thing"; SwarmSolids.HandCell(owner, "drop", d, 0.3f); } }
            });
            if (laid && FlatM(sw.Site, at) < 1f) { var open = Map<byte[]>(sw, "open"); Say(open[CellAt(sw, tAt)] == 0 && open[CellAt(sw, bAt)] == 0, "the trunk's and the block's cells are closed on the new map"); Say(taken && open[CellAt(sw, gAt)] != 0, "what was laid and taken away again left its cell open"); Say(Map<byte[]>(sw, "wall").Any(x => x != 0) && drops > 2, $"the wall is on it; {drops} small changes more came meanwhile"); } else Say(false, "the trunk and the block were laid while it was read");
            SwarmSolids.Drop(owner); Object.Destroy(owner); if (trunk) Object.Destroy(trunk); if (wall) Object.Destroy(wall); yield return Kept(1);

            // a raid begins before it is whole: the rest in that one frame
            yield return Away(); Put(85f); yield return Until(() => sw.SiteReading && Map<int>(sw, "soonNext") > Map<byte[]>(sw, "soonOpen").Length / 3, 60);
            int rush = sw.SoonRushes; bool clock = RaidClock.I && SwarmSleeper.WatcherRaid && !RaidClock.I.Running; if (clock) { RaidClock.I.Begin(s, he.position); RaidClock.I.End(); RaidClock.I.Forget(s); } else sw.SiteFinish();
            Say(sw.SoonRushes == rush + 1 && FlatM(sw.Site, at) < 1f && !sw.SiteReading, $"a raid {(clock ? "began" : "was stood in for by its own call (his raids are off here)")} with a third of the map read: in the same frame the map is the sleeper's"); double w1 = SayEqual(sw, "a raid begins"); Say(sw.SoonRushMs < w1 * 1.2, $"a raid begins: the rest took {sw.SoonRushMs:0} ms in one frame, a whole reading {w1:0} ms"); yield return Kept(2);

            // a sleeper lit before it is whole claims the map (SetSite for the same place)
            yield return Away(); Put(85f); yield return Until(() => sw.SiteReading && Map<int>(sw, "soonNext") > Map<byte[]>(sw, "soonOpen").Length / 3, 60);
            at = s.transform.position; /* the game may have set the sleeper down on the snow since the start: its own claim takes its place of now */ rush = sw.SoonRushes; sw.SetSite(at); yield return null; if (Map<byte[]>(sw, "open") == null || Map<float[]>(sw, "hgt") == null) yield return null;
            Say(sw.SoonRushes == rush + 1 && FlatM(sw.Site, at) < 1f && !sw.SiteReading, "a sleeper claims the map with a third of it read: one frame later the map is the sleeper's"); SayEqual(sw, "a sleeper claims it"); yield return Kept(2);

            // he turns back before it is whole: nothing changes, nothing is left reading
            Put(116f); yield return Kept(0.5); bool began = sw.SiteReading; int m = sw.SiteMoves; Put(85f); yield return Kept(2); Say(began && !sw.SiteReading && sw.SiteMoves == m && FlatM(sw.Site, at) < 1f, $"he turns back before it is whole (it had begun: {began}): the map stays where it was and the reading is dropped");
        }
    }
}
