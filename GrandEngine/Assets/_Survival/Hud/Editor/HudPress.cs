using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Items;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.Loop.Grid;
using GE.Survival.Terrain;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using Object = UnityEngine.Object;

namespace GE.Survival.Hud.EditorTools
{
    // GROUND-PRESS-1 (grid.press) in real play, with his rows plus grid.foundation,1 and grid.press,1.
    //   Four places: nearly even land, a slope of 10 and one of 20 degrees, and right beside a real tree. On each a 5 x 5 floor is laid
    //   block by block by the one call that sets a block (FORCED: no click, no aim). Then: what it cost, whether anything hangs or sinks,
    //   how steep the edge is, whether he can walk up it. After that the middle block is taken, the game saved and loaded, all taken away.
    //   -liftStills <folder outside git>: pictures before and after (only when Unity draws)
    public static partial class HudGate
    {
        public static void GroundPress()
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            var args = Environment.GetCommandLineArgs();
            int ai = Array.IndexOf(args, "-liftStills");
            flDir = ai >= 0 && ai + 1 < args.Length ? args[ai + 1] : "";
            if (flDir != "")
                Directory.CreateDirectory(flDir);
            // the check's own save file: the game's own save is never written, and no question waits at the start
            gpSave = Path.Combine(Path.GetTempPath(), "ground_press_gate.sav");
            Environment.SetEnvironmentVariable("GE_START_SAVE", Path.Combine(Path.GetTempPath(), "ground_press_none.sav"));
            // the sheet's flame check takes 1 ms a frame in play, but 400 steps (23 ms) where there is no window: timed as in play
            CrashWatch.CrashWatchSheet.FlameMs = 1f;
            Begin("ground_press.txt", RunGroundPress());
        }

        static string gpSave = "";
        static readonly List<double> gpMs = new List<double>();
        static readonly List<double> gpFrame = new List<double>();
        static readonly List<PcFrame> gpTrace = new List<PcFrame>();
        static readonly Dictionary<string, int> gpWords = new Dictionary<string, int>();

        // how far everything in a circle lies over the land, by name; the tree's root and the thing's own shape are in both readings
        static Dictionary<object, (string what, float gap)> GpGaps(Vector3 at, float r)
        {
            var d = new Dictionary<object, (string, float)>();
            bool In(Vector3 p) => (Flat3(p) - Flat3(at)).magnitude < r;
            foreach (var p in Wood.W.Pieces)
            {
                var m = (p.A + p.B) * 0.5f;
                if (!p.Held && In(m))
                    d[p] = ("wood", m.y - FdH(m.x, m.z));
            }
            foreach (var t in Object.FindObjectsByType<ItemThing>())
                if (In(t.transform.position))
                    d[t] = (ItemShapes.IsRock(t.Id) ? "big rock" : "thing " + t.Id, t.transform.position.y - FdH(t.transform.position.x, t.transform.position.z));
            var axe = Object.FindAnyObjectByType<WoodAxe>();
            if (axe)
                foreach (var t in axe.Trees)
                    if (t.Go && !t.Falling && In(t.At))
                        d[t] = ("real tree", t.Go.position.y - FdH(t.At.x, t.At.z));
            var tt = Object.FindAnyObjectByType<TerrainTrees>();
            if (tt)
                foreach (var m in tt.GetComponentsInChildren<MeshFilter>())
                    if (In(m.transform.position))
                        d[m] = ("scatter tree", m.transform.position.y - FdH(m.transform.position.x, m.transform.position.z));
            return d;
        }

        static void GpCompare(string name, Dictionary<object, (string what, float gap)> was, Dictionary<object, (string what, float gap)> now, HashSet<object> onBlocks)
        {
            int same = 0;
            int gone = 0;
            int settled = 0;
            var off = new List<string>();
            foreach (var kv in was)
            {
                if (onBlocks.Contains(kv.Key))
                    continue;
                if (!now.TryGetValue(kv.Key, out var n))
                {
                    gone++;
                    continue;
                }
                float d = n.gap - kv.Value.gap;
                if (Mathf.Abs(d) < 0.06f)
                    same++;
                else if (kv.Value.what == "wood" && d < 0f && n.gap > 0f)
                    settled++; // it hung over the snow before the floor was laid, and came to lie on it when the land woke it
                else
                    off.Add($"{kv.Value.what} {d * 100f:0} cm{GpWhere(kv.Key, kv.Value.gap)}");
            }
            Say(off.Count == 0, $"{name}: what lay or stood on the land beside the floor lies as high over it as before ({same} same, {settled} sticks that hung over the snow lie on it now, {onBlocks.Count} now on the blocks, {gone} gone since){(off.Count > 0 ? ": " + off.Count + " moved: " + string.Join(", ", off.Take(12)) : "")}");
        }

        static string GpWhere(object o, float was)
        {
            if (gpLast != null && o is WoodAxe.Standing t)
            {
                // is it the tree that did not ride, or the snow beside it that was trodden
                var gd = O.Valley.Ground;
                gd.Nearest(t.At.x, t.At.z, out int i, out int j);
                var w = gd.Origin + new Vector2(i, j) * gd.Cell;
                float snow = gd.SurfaceHeight(w.x, w.y) - LandPress.Natural(gd, i, j) - gd.LandAt(i, j);
                var l = Quaternion.Euler(0f, -gpLast.Yaw, 0f) * (t.At - gpLast.At);
                return $" (at {l.x:0.0},{l.z:0.0} from the first block; the land moved {gd.LandAt(i, j):0.00} m there, the snow lies {snow * 100f:0} cm against the seed's)";
            }
            if (gpLast == null || !(o is WoodPiece p))
                return "";
            var inv = Quaternion.Euler(0f, -gpLast.Yaw, 0f);
            var a = inv * (p.A - gpLast.At);
            var b = inv * (p.B - gpLast.At);
            return $" (before {was * 100f:0} over the land; ends at {a.x:0.00},{a.z:0.00} {(p.A.y - FdH(p.A.x, p.A.z)) * 100f:0} over and {b.x:0.00},{b.z:0.00} {(p.B.y - FdH(p.B.x, p.B.z)) * 100f:0} over; tops {gpLast.Level0 - p.A.y:0.00} and {gpLast.Level0 - p.B.y:0.00} above them)";
        }

        static bool GpClear(Vector3 from, Vector3 to, out string what)
        {
            what = "";
            var d = Flat3(to) - Flat3(from);
            for (float t = 0f; t <= d.magnitude; t += 0.4f)
            {
                var p = Ground(from + d.normalized * t);
                foreach (var h in Physics.OverlapCapsule(p + Vector3.up * 0.75f, p + Vector3.up * 1.5f, 0.45f, ~0, QueryTriggerInteraction.Ignore))
                {
                    if (!h || h.GetComponentInParent<Walker>() || h is MeshCollider || h is TerrainCollider || h.GetComponentInParent<GridBuild>())
                        continue;
                    what = h.name;
                    return false;
                }
            }
            return true;
        }

        static HashSet<object> GpOnBlocks(GridBuild g, GridBuild.Slab s, IEnumerable<object> all)
        {
            var on = new HashSet<object>();
            foreach (var o in all)
            {
                if (o is ItemThing it && it)
                {
                    foreach (var h in it.GetComponentsInChildren<Collider>())
                        foreach (var c in s.Cells.Values)
                            if (c.Block && (FlInSq(s, c.K, h.bounds.center) || FlInSq(s, c.K, h.bounds.center + Vector3.right * h.bounds.extents.x) || FlInSq(s, c.K, h.bounds.center - Vector3.right * h.bounds.extents.x)
                                || FlInSq(s, c.K, h.bounds.center + Vector3.forward * h.bounds.extents.z) || FlInSq(s, c.K, h.bounds.center - Vector3.forward * h.bounds.extents.z)))
                                on.Add(o);
                }
                Vector3 p = o is WoodPiece w ? (w.A + w.B) * 0.5f : o is ItemThing t ? (t ? t.transform.position : Vector3.zero) : Vector3.positiveInfinity;
                if (float.IsInfinity(p.x))
                    continue;
                foreach (var c in s.Cells.Values)
                    if (c.Block && FlInSq(s, c.K, p))
                        on.Add(o);
            }
            return on;
        }

        // no trunk stands in a block: every tree the forest has here, real, burnt or only drawn
        static void GpTrunks(string name, GridBuild g, GridBuild.Slab s)
        {
            var view = DeadForestView.I;
            var near = new List<ForestTree>();
            view.Forest.Near(s.At.x, s.At.z, 6f, near);
            int inside = 0;
            string told = "";
            foreach (var t in near)
            {
                if (t.Kind == ForestTreeKind.Fallen)
                    continue;
                float r = t.ButtCm * 0.005f * SizeLook.Wood;
                if (new LandPress.Block(s.At, s.Yaw, 5f, 0f).Off(t.Pos.x, t.Pos.y) < r)
                    Log($"   {name}: on the floor's 25 squares stands: {t.Kind}, {(view.Draws(t.Cell) ? "only drawn" : t.Burnt ? "burnt, with a body" : "a real tree")}");
                foreach (var c in s.Cells.Values)
                {
                    if (!c.Block)
                        continue;
                    var m = g.CellWorld(s, c.K);
                    float off = new LandPress.Block(m, s.Yaw, 1f, 0f).Off(t.Pos.x, t.Pos.y);
                    if (off >= r)
                        continue;
                    inside++;
                    told += $" {t.Kind}{(t.Burnt ? " burnt" : "")} {(view.Draws(t.Cell) ? "drawn" : "real")} in {c.K} by {(r - off) * 100f:0} cm;";
                }
            }
            Say(inside == 0, $"{name}: no trunk stands in a block ({near.Count} trees within 6 m; {inside} in a block{told})");
        }

        static IEnumerator GpFloor(GridBuild g, Vector3 at, float yaw, string name, string still, bool walkUp = true, int nearRow = -2, bool levelFirst = false)
        {
            gpLast = null;
            O.Valley.Player.Teleport(Ground(at + Quaternion.Euler(0f, yaw, 0f) * new Vector3(7f, 0f, -4f)) + Vector3.up * 0.1f, yaw);
            yield return Kept(2.5);
            // where the seed's trees and things allow a first block, nearest to the place
            string why = "";
            bool found = false;
            for (float r = 0f; r < 8f && !found; r += 1f)
                for (int a = 0; a < 8 && !found; a++)
                {
                    var q = Ground(at + Quaternion.Euler(0f, a * 45f, 0f) * Vector3.forward * r);
                    if (g.FirstOk(q, yaw, out why))
                    {
                        at = q;
                        found = true;
                    }
                }
            if (!found)
            {
                Log($"   {name}: NOT ASKED: no first block goes within 8 m ('{why}')");
                yield break;
            }
            var gaps = GpGaps(at, 7f);
            var side = Quaternion.Euler(0f, yaw, 0f);
            FlStillFrom(still + "_1_before", at, at + side * new Vector3(7f, 4f, -5f));
            int set = 0;
            int refused = 0;
            var s = (GridBuild.Slab)null;
            var order = new List<Vector2Int>();
            for (int j = nearRow; j < nearRow + 5; j++)
                for (int i = -2; i <= 2; i++)
                    order.Add(new Vector2Int(i, j));
            order = order.OrderBy(k => Mathf.Abs(k.x) + Mathf.Abs(k.y)).ThenBy(k => k.y).ToList();
            var levels = new Dictionary<int, int>();
            pcNext = UnityEditorInternal.ProfilerDriver.lastFrameIndex;
            while (order.Count > 0)
            {
                // levelFirst: a builder who leaves the squares that would step up for last
                int next = 0;
                if (levelFirst && s != null)
                    next = Mathf.Max(0, order.FindIndex(q => g.BlockOk(s, q, out int l, out _) && l == 0));
                var k = order[next];
                order.RemoveAt(next);
                int lv = 0;
                if (s != null && !g.BlockOk(s, k, out lv, out why))
                {
                    refused++;
                    if (levelFirst)
                        Log($"   {name}: {k} refused: '{why}'");
                    FdCount(gpWords, FdKey(why));
                    continue;
                }
                long t0 = System.Diagnostics.Stopwatch.GetTimestamp();
                g.FoundSet(0, s, k, at, yaw);
                gpMs.Add((System.Diagnostics.Stopwatch.GetTimestamp() - t0) * 1000.0 / System.Diagnostics.Stopwatch.Frequency);
                if (s == null)
                    s = g.Slabs[g.Slabs.Count - 1];
                set++;
                levels[lv] = levels.TryGetValue(lv, out int n) ? n + 1 : 1;
                float f0 = Time.realtimeSinceStartup;
                int gc = GC.CollectionCount(0);
                yield return null;
                gpFrame.Add((Time.realtimeSinceStartup - f0) * 1000.0);
                gpTrace.Add(new PcFrame { Ms = gpFrame[gpFrame.Count - 1], What = $"{name}, block {set} at {k}, garbage collected {GC.CollectionCount(0) - gc}" });
            }
            gpLast = s;
            yield return null;
            if (UnityEngine.Profiling.Profiler.enabled)
                PcTables(gpTrace, name, 40.0);
            yield return Kept(2.5);
            Say(set > 1, $"{name}: {set} of 25 blocks set, {refused} refused; on the levels {string.Join(", ", levels.OrderBy(x => x.Key).Select(x => $"{x.Key * GridBuild.StepM:0} m: {x.Value}"))}");
            GpTrunks(name, g, s);
            FlStillFrom(still + "_2_floor", at, at + side * new Vector3(7f, 4f, -5f));
            FlStillFrom(still + "_3_edge_low", at, at + side * new Vector3(5.5f, 1.4f, 0.5f));

            // nothing hangs, nothing sinks
            var now = GpGaps(at, 7.5f);
            GpCompare(name, gaps, now, GpOnBlocks(g, s, gaps.Keys));

            // the land never stands over a block; how steep is it beside the floor (over a metre, and between two land points)
            var gd = O.Valley.Ground;
            float over = -9f;
            float steep = 0f;
            float rise1 = 0f;
            float up = 0f;
            float down = 0f;
            foreach (var c in s.Cells.Values)
                if (c.Block)
                    for (float x = -0.45f; x <= 0.46f; x += 0.15f)
                        for (float z = -0.45f; z <= 0.46f; z += 0.15f)
                        {
                            var p = g.CellWorld(s, c.K + new Vector2(x, z));
                            over = Mathf.Max(over, gd.SurfaceHeight(p.x, p.z) - g.BaseY(s, c.K, c.BlockLv));
                        }
            for (float x = -7f; x <= 7f; x += 0.25f)
                for (float z = -7f; z <= 7f; z += 0.25f)
                {
                    var p = at + new Vector3(x, 0f, z);
                    gd.Nearest(p.x, p.z, out int pi, out int pj);
                    up = Mathf.Max(up, gd.LandAt(pi, pj));
                    down = Mathf.Min(down, gd.LandAt(pi, pj));
                    var l = Quaternion.Euler(0f, -s.Yaw, 0f) * (p - s.At);
                    if (Mathf.Max(Mathf.Abs(l.x), Mathf.Abs(l.z - (nearRow + 2f))) < 2.5f)
                        continue;
                    float h = FdH(p.x, p.z);
                    float dx = FdH(p.x + gd.Cell, p.z) - h;
                    float dz = FdH(p.x, p.z + gd.Cell) - h;
                    steep = Mathf.Max(steep, Mathf.Atan(Mathf.Sqrt(dx * dx + dz * dz) / gd.Cell) * Mathf.Rad2Deg);
                    rise1 = Mathf.Max(rise1, Mathf.Max(Mathf.Abs(FdH(p.x + 1f, p.z) - h), Mathf.Abs(FdH(p.x, p.z + 1f) - h)));
                }
            Say(over < 0.02f, $"{name}: the land stands nowhere over a block's top (the highest lies {over * 100f:0} cm over it)");
            Log($"   {name}: the land raised {up:0.00} m and cut {-down:0.00} m at most; beside the floor the steepest place is {steep:0} degrees, the most over one metre {rise1:0.00} m (machines: 0.90 m up in a metre is the most they take)");

            if (!walkUp)
                yield break;
            // can he walk up from every side onto the floor
            string walk = "";
            for (int d = 0; d < 4; d++)
            {
                var dir = Quaternion.Euler(0f, s.Yaw + d * 90f, 0f) * Vector3.forward;
                // a lane with no tree in it, so the bank is asked and not the forest
                var across = new Vector3(dir.z, 0f, -dir.x);
                var goal = s.At;
                var from = Ground(s.At + dir * 6.5f);
                string inWay = "";
                bool lane = false;
                foreach (float o in new[] { 0f, 1f, -1f, 2f, -2f, 0.5f, -0.5f, 1.5f, -1.5f })
                {
                    goal = s.At + across * o;
                    from = Ground(goal + dir * 6.5f);
                    lane = GpClear(from, goal + dir * 1.5f, out inWay);
                    if (lane)
                        break;
                }
                if (!lane)
                {
                    walk += $"{(walk == "" ? "" : ", ")}side {d + 1}: NOT ASKED, something stands in every lane ({inWay})";
                    continue;
                }
                float yw = Mathf.Atan2(-dir.x, -dir.z) * Mathf.Rad2Deg;
                O.Valley.Player.Teleport(from + Vector3.up * 0.1f, yw);
                O.Valley.Camera.ResetView(yw);
                yield return Kept(1.0);
                float t0 = Time.time;
                GateInput.Hold(Key.W, true);
                while (Time.time - t0 < 14f && (Flat3(O.Valley.Player.transform.position) - Flat3(goal)).magnitude > 1.5f)
                    yield return null;
                GateInput.Hold(Key.W, false);
                var stood = O.Valley.Player.transform.position;
                float left = (Flat3(stood) - Flat3(goal)).magnitude;
                float ahead = FdH(stood.x - dir.x * 0.5f, stood.z - dir.z * 0.5f) - FdH(stood.x, stood.z);
                string met = string.Join("/", Physics.OverlapCapsule(stood + Vector3.up * 0.3f, stood + Vector3.up * 1.5f, 0.6f).Where(h => !h.GetComponentInParent<Walker>()).Select(h => h.name).Distinct().Take(6));
                string jumped = "";
                if (left > 1.55f)
                {
                    GateInput.Hold(Key.W, true);
                    yield return Frames(3);
                    yield return GateInput.Tap(Key.Space);
                    float t1 = Time.time;
                    while (Time.time - t1 < 4f && (Flat3(O.Valley.Player.transform.position) - Flat3(goal)).magnitude > 1.5f)
                        yield return null;
                    GateInput.Hold(Key.W, false);
                    jumped = (Flat3(O.Valley.Player.transform.position) - Flat3(goal)).magnitude <= 1.55f ? "; one JUMP and he is on it" : "; a jump does not bring him on it";
                }
                if (left > 1.55f)
                    FlStillFrom(still + "_4_stopped_side" + (d + 1), stood, stood + dir * 2f + across * 3f + Vector3.up * 1.6f);
                walk += $"{(walk == "" ? "" : ", ")}side {d + 1} ({from.y - s.Level0:+0.0;-0.0} m): {(left <= 1.55f ? $"on it in {Time.time - t0:0.0} s" : $"STOPPED {left:0.0} m from the goal; his feet {s.Level0 - stood.y:0.00} m under the floor, the land half a metre ahead {ahead:+0.00;-0.00} m, at him: {met}{jumped}")}";
                yield return Frames(3);
            }
            Log($"   {name}: straight at the floor from 6.5 m, W held: {walk}");
        }
        static GridBuild.Slab gpLast;

        static Vector3 GpFind(float want, float nearest)
        {
            var g = fdG;
            var he = forestHe;
            var best = he;
            float bestE = float.MaxValue;
            for (float x = -160f; x <= 160f; x += 6f)
                for (float z = -160f; z <= 160f; z += 6f)
                {
                    var p = he + new Vector3(x, 0f, z);
                    float d = new Vector2(x, z).magnitude;
                    if (d < nearest || d > 160f || g.Slabs.Any(o => (Flat3(o.At) - Flat3(p)).magnitude < 20f))
                        continue;
                    float e = Mathf.Abs(FdDeg(p) - want) + d * 0.002f;
                    foreach (var o in new[] { new Vector3(4f, 0f, 0f), new Vector3(-4f, 0f, 0f), new Vector3(0f, 0f, 4f), new Vector3(0f, 0f, -4f) })
                        e += 0.3f * Mathf.Abs(FdDeg(p + o) - want);
                    if (e < bestE)
                    {
                        bestE = e;
                        best = p;
                    }
                }
            return Ground(best);
        }
        static float GpDownhill(Vector3 p) => Mathf.Atan2(FdH(p.x - 1f, p.z) - FdH(p.x + 1f, p.z), FdH(p.x, p.z - 1f) - FdH(p.x, p.z + 1f)) * Mathf.Rad2Deg;

        static float[] GpLand()
        {
            var g = O.Valley.Ground;
            var a = new float[g.Nx * g.Nz];
            for (int j = 0; j < g.Nz; j++)
                for (int i = 0; i < g.Nx; i++)
                    a[j * g.Nx + i] = g.LandAt(i, j);
            return a;
        }

        static IEnumerator RunGroundPress()
        {
            yield return Play(true);
            yield return ForestBegin();
            int err0 = errors.Count;
            var g = fdG = GridBuild.Live;
            fdBag = Object.FindAnyObjectByType<LoopInventory>();
            gpMs.Clear();
            gpFrame.Clear();
            gpTrace.Clear();
            // -pressTrace: the profiler is on, so the slow frames name their calls
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "-pressTrace") >= 0)
            {
                UnityEditorInternal.ProfilerDriver.profileEditor = false;
                UnityEditorInternal.ProfilerDriver.enabled = true;
                UnityEngine.Profiling.Profiler.enabled = true;
            }
            gpWords.Clear();
            Say(g && fdBag && fdBag.Inv != null, "the builder is in the world and he has a pack");
            if (!g || !fdBag || fdBag.Inv == null)
                yield break;
            Say(GridBuild.PressOn, $"grid.frame, grid.foundation and grid.press are on (press {PressSettings.Live.on}, foundation {GridBuild.FoundOn})");
            if (!GridBuild.PressOn)
                yield break;
            yield return ForestCalm();
            var he = forestHe;
            FdStock();
            Log($"   the land's points lie {O.Valley.Ground.Cell:0.00} m apart");

            var at3 = GpFind(3f, 20f);
            yield return GpFloor(g, at3, GpDownhill(at3), "nearly even land", "a_even");
            var at10 = GpFind(10f, 20f);
            yield return GpFloor(g, at10, GpDownhill(at10), "the slope of 10 degrees", "b_10deg");
            var at20 = GpFind(20f, 20f);
            yield return GpFloor(g, at20, GpDownhill(at20), "the slope of 20 degrees", "c_20deg");
            var last = gpLast;
            var axe = Object.FindAnyObjectByType<WoodAxe>();
            var tree = axe ? axe.Trees.Where(t => t.Go && !t.Stump && !t.Falling && !g.Slabs.Any(o => (Flat3(o.At) - Flat3(t.At)).magnitude < 14f)).OrderBy(t => (Flat3(t.At) - Flat3(O.Valley.Player.transform.position)).sqrMagnitude).FirstOrDefault() : null;
            if (tree != null)
                yield return GpFloor(g, Ground(tree.At + Vector3.right * 2.2f), 0f, "beside a real tree", "d_tree");
            else
                Log("   beside a real tree: NOT ASKED: no real tree stands near him");
            if (gpLast != null)
                last = gpLast;

            Log($"COST one call that sets a block, all in it: {gpMs.Average():0.0} ms on average, {gpMs.Max():0.0} ms the dearest of {gpMs.Count}; of it the press with all that rides {g.PressMsMost:0.0} ms the dearest");
            Log($"COST the frame after each block (batch, so no picture is waited for): {gpFrame.Average():0.0} ms on average, {gpFrame.Max():0.0} ms the dearest");
            PcWrite("", gpTrace);
            UnityEngine.Profiling.Profiler.enabled = false;
            Say(g.PressMsMost < 8f, $"no press takes more than 8 ms of a frame ({g.PressMsMost:0.0} ms)");
            Log($"RODE wood {g.RodeWood}, things {g.RodeThings}, trees {g.RodeTrees}, players {g.RodePlayers}");
            Log($"WORDS {(gpWords.Count == 0 ? "nothing was refused" : string.Join("; ", gpWords.OrderByDescending(x => x.Value).Select(x => $"{x.Value} x {x.Key}")))}");
            if (last == null)
            {
                Say(false, "a floor stands for the save and the load");
                yield break;
            }

            // ---- the save and the load by the calls his keys make, with the check's own file: the land is there before the wood and before him ----
            O.Valley.Player.Teleport(Ground(last.At + Quaternion.Euler(0f, last.Yaw, 0f) * new Vector3(0f, 0f, 3.4f)) + Vector3.up * 0.05f, last.Yaw);
            yield return Kept(2.0);
            var hePos = O.Valley.Player.transform.position;
            float heOver = hePos.y - FdH(hePos.x, hePos.z);
            var land0 = GpLand();
            var gd = O.Valley.Ground;
            var origin0 = gd.Origin;
            var wood0 = GpGaps(last.At, 7f).Where(x => x.Key is WoodPiece).Select(x => x.Value.gap).OrderBy(x => x).ToList();
            Log("   " + O.SaveDebug(gpSave));
            yield return Kept(2.0);
            // FORCED: he stands elsewhere, so it can be told whether the load has put him back yet
            var away = Ground(last.At + new Vector3(12f, 0f, 9f)) + Vector3.up * 0.1f;
            O.Valley.Player.Teleport(away, 0f);
            yield return Kept(1.0);
            var told = new List<string>();
            bool first = true;
            bool heLater = false;
            int woodThen = -1;
            GridBuild.Press.Told = w =>
            {
                told.Add(w);
                if (!first)
                    return;
                first = false;
                heLater = (Flat3(O.Valley.Player.transform.position) - Flat3(hePos)).magnitude > 3f;
                woodThen = Wood.W.Pieces.Count;
            };
            Log("   " + O.LoadDebug(gpSave));
            yield return Kept(4.0);
            GridBuild.Press.Told = null;
            Log($"   the load said, in order: {string.Join(" > ", told)}");
            Say(!first && heLater && told[0].StartsWith("land pressed from page"), $"LOAD ORDER: the land was pressed from the page before the load put him back (he still stood {(heLater ? "where he was before the load" : "NOT where he was before")}; {woodThen} pieces of wood lay then, {Wood.W.Pieces.Count} now)");
            var land1 = GpLand();
            float most = 0f;
            bool sameWindow = (O.Valley.Ground.Origin - origin0).sqrMagnitude < 1e-4f;
            if (sameWindow)
                for (int i = 0; i < land0.Length; i++)
                    most = Mathf.Max(most, Mathf.Abs(land0[i] - land1[i]));
            Say(sameWindow && most < 0.002f, $"the same land after the load, to {most * 1000f:0.0} mm (the same window: {sameWindow})");
            var heNow = O.Valley.Player.transform.position;
            Say(Mathf.Abs(heNow.y - hePos.y) < 0.1f && (Flat3(heNow) - Flat3(hePos)).magnitude < 0.5f, $"he stands where he stood, {(heNow.y - hePos.y) * 100f:0} cm higher, {(heNow.y - FdH(heNow.x, heNow.z)) * 100f:0} cm over the snow ({heOver * 100f:0} before)");
            var back = g.Slabs.OrderBy(s => (s.At - last.At).sqrMagnitude).FirstOrDefault();
            Say(back != null && back.Press, $"the build stands again and still presses ({(back != null ? g.BlocksOf(back) : 0)} blocks)");
            var wood1 = back != null ? GpGaps(back.At, 7f).Where(x => x.Key is WoodPiece).Select(x => x.Value.gap).OrderBy(x => x).ToList() : new List<float>();
            float wd = 0f;
            for (int i = 0; i < Mathf.Min(wood0.Count, wood1.Count); i++)
                wd = Mathf.Max(wd, Mathf.Abs(wood0[i] - wood1[i]));
            Log($"   wood round it: {wood0.Count} pieces before, {wood1.Count} after, the most a height over the land differs {wd * 100f:0} cm");

            // ---- all of it away: the seed's land, to the last bit ----
            g.ClearBuilds();
            yield return Kept(1.0);
            Say(GpLand().All(v => v == 0f), "every build gone: the land lies as the seed laid it, to the last bit");
            Say(errors.Count == err0, $"no errors since he woke ({errors.Count - err0}{(errors.Count > err0 ? ": " + errors[err0] : "")})");
        }
    }
}
