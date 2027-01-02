using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.Loop.Grid;
using UnityEditor.Profiling;
using UnityEditor.SceneManagement;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.Profiling;
using Object = UnityEngine.Object;

namespace GE.Survival.Hud.EditorTools
{
    // GROUND-PRESS-1: what a slow frame after a block is made of. Run it ALONE: nothing else may use the processor.
    //   Part 1, the profiler off: frames with no block set; then a block each half second as a player sets them.
    //   Part 2, the profiler on: the same again, and the slowest frames are written out by the profiler's own table.
    public static partial class HudGate
    {
        public static void GroundPressCost()
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            flDir = "";
            Environment.SetEnvironmentVariable("GE_START_SAVE", Path.Combine(Path.GetTempPath(), "ground_press_none.sav"));
            // the sheet's flame check takes 1 ms a frame in play, but 400 steps (23 ms) where there is no window: timed as in play
            CrashWatch.CrashWatchSheet.FlameMs = 1f;
            Begin("ground_press_cost.txt", RunGroundPressCost());
        }

        sealed class PcFrame
        {
            public double Ms;
            public string What;
            public string Table;
        }

        static int pcNext;

        static IEnumerator RunGroundPressCost()
        {
            yield return Play(true);
            yield return ForestBegin();
            var g = fdG = GridBuild.Live;
            fdBag = Object.FindAnyObjectByType<LoopInventory>();
            Say(g && fdBag && fdBag.Inv != null && GridBuild.PressOn, "the builder is in the world and the blocks press");
            if (!g || !fdBag || fdBag.Inv == null || !GridBuild.PressOn)
                yield break;
            yield return ForestCalm();
            FdStock();
            O.Valley.Chunks.TimeParts = true;
            yield return Kept(5);

            yield return PcIdle("no block set, profiler off", false);
            foreach (float deg in new[] { 3f, 10f, 20f })
                yield return PcFloor(g, deg, false);
            yield return PcIdle("no block set again, profiler off", false);

            ProfilerDriver.profileEditor = false;
            ProfilerDriver.ClearAllFrames();
            ProfilerDriver.enabled = true;
            Profiler.enabled = true;
            yield return Kept(1);
            yield return PcIdle("no block set, profiler ON", true);
            foreach (float deg in new[] { 3f, 10f, 20f })
                yield return PcFloor(g, deg, true);
            Profiler.enabled = false;
            ProfilerDriver.enabled = false;
            O.Valley.Chunks.TimeParts = false;
        }

        static string PcSpread(List<double> ms)
        {
            var o = ms.OrderBy(x => x).ToList();
            return $"{ms.Count} frames: middle {o[o.Count / 2]:0.0} ms, 19 of 20 under {o[(int)(o.Count * 0.95)]:0.0}, dearest {string.Join(", ", o.AsEnumerable().Reverse().Take(6).Select(x => x.ToString("0.0")))}";
        }

        static IEnumerator PcIdle(string name, bool table)
        {
            var ms = new List<double>();
            var all = new List<PcFrame>();
            pcNext = ProfilerDriver.lastFrameIndex;
            for (int n = 0; n < 300; n++)
            {
                float f0 = Time.realtimeSinceStartup;
                int gc = GC.CollectionCount(0);
                yield return null;
                double d = (Time.realtimeSinceStartup - f0) * 1000.0;
                ms.Add(d);
                all.Add(new PcFrame { Ms = d, What = $"frame {n}, garbage collected {GC.CollectionCount(0) - gc}" });
                if (table && n % 20 == 19)
                    PcTables(all, $"{name}, to frame {n}", 60.0);
            }
            Log($"COST {name}: {PcSpread(ms)}");
            PcWrite(name, all);
        }

        static IEnumerator PcFloor(GridBuild g, float deg, bool table)
        {
            string name = $"a 5 x 5 floor on {deg:0} degrees, a block each half second, profiler {(table ? "ON" : "off")}";
            var at = GpFind(deg, 20f);
            float yaw = GpDownhill(at);
            var side = Quaternion.Euler(0f, yaw, 0f);
            bool found = false;
            for (float r = 0f; r <= 8f && !found; r += 1f)
                for (int a = 0; a < 8 && !found; a++)
                {
                    var q = Ground(at + Quaternion.Euler(0f, a * 45f, 0f) * Vector3.forward * r);
                    if (!g.FirstOk(q, yaw, out _))
                        continue;
                    at = q;
                    found = true;
                }
            if (!found)
            {
                Log($"COST {name}: NOT ASKED: no first block goes here");
                yield break;
            }
            // he stands beside the floor, as a player who builds does
            O.Move.Place(Ground(at - side * Vector3.forward * 4.5f), yaw);
            yield return Kept(4);
            pcNext = ProfilerDriver.lastFrameIndex;
            var order = new List<Vector2Int>();
            for (int j = -2; j <= 2; j++)
                for (int i = -2; i <= 2; i++)
                    order.Add(new Vector2Int(i, j));
            order = order.OrderBy(k => Mathf.Abs(k.x) + Mathf.Abs(k.y)).ThenBy(k => k.y).ToList();
            var first = new List<double>();
            var rest = new List<double>();
            var most = new List<double>();
            var all = new List<PcFrame>();
            var ch = O.Valley.Chunks;
            var s = (GridBuild.Slab)null;
            int num = 0;
            foreach (var k in order)
            {
                if (s != null && !g.BlockOk(s, k, out _, out _))
                    continue;
                FdStock();
                num++;
                double worst = 0;
                float until = Time.realtimeSinceStartup + 0.5f;
                for (int n = 0; n == 0 || Time.realtimeSinceStartup < until; n++)
                {
                    int r0 = ch.Rebuilds;
                    int b0 = ch.Bakes;
                    int gc = GC.CollectionCount(0);
                    float f0 = Time.realtimeSinceStartup;
                    double call = 0;
                    if (n == 0)
                    {
                        g.FoundSet(0, s, k, at, yaw);
                        call = (Time.realtimeSinceStartup - f0) * 1000.0;
                        if (s == null)
                            s = g.Slabs[g.Slabs.Count - 1];
                    }
                    yield return null;
                    double d = (Time.realtimeSinceStartup - f0) * 1000.0;
                    (n == 0 ? first : rest).Add(d);
                    worst = Math.Max(worst, d);
                    all.Add(new PcFrame { Ms = d, What = $"block {num} at {k}, frame {n} after it, the call itself {call:0.0} ms, chunks redrawn {ch.Rebuilds - r0}, colliders {ch.Bakes - b0}, garbage collected {GC.CollectionCount(0) - gc}" });
                }
                most.Add(worst);
                if (table)
                    PcTables(all, $"{deg:0} degrees, block {num}", 60.0);
            }
            Log($"COST {name}, {num} blocks");
            Log($"   the frame with the block in it:   {PcSpread(first)}");
            Log($"   every other frame between blocks: {PcSpread(rest)}");
            Log($"   the dearest frame of each block:  {PcSpread(most)}");
            PcWrite(name, all);
            yield return Kept(2);
        }

        static void PcWrite(string name, List<PcFrame> all)
        {
            foreach (var f in all.Where(x => x.What != null).OrderByDescending(x => x.Ms).Take(6))
                Log($"      {f.Ms,6:0.0} ms  {f.What}");
            foreach (var f in all.Where(x => x.Table != null).OrderByDescending(x => x.Ms).Take(4))
                Log($"   BY THE PROFILER {f.Ms:0.0} ms of the game itself, {f.Table}");
        }

        // the profiler's table of each frame since the last read that is over `over` ms; and the dearest one under it
        static void PcTables(List<PcFrame> into, string when, double over)
        {
            int newest = ProfilerDriver.lastFrameIndex;
            for (int f = Math.Max(pcNext, ProfilerDriver.firstFrameIndex); f >= 0 && f < newest; f++)
            {
                pcNext = f + 1;
                using var v = ProfilerDriver.GetHierarchyFrameDataView(f, 0, HierarchyFrameDataView.ViewModes.MergeSamplesWithTheSameName, HierarchyFrameDataView.columnTotalTime, false);
                if (v == null || !v.valid)
                    continue;
                var one = new List<(double self, double total, double kb, string n)>();
                var stack = new Stack<(int id, int deep)>();
                stack.Push((v.GetRootItemID(), 0));
                while (stack.Count > 0)
                {
                    var (id, deep) = stack.Pop();
                    var kids = new List<int>();
                    v.GetItemChildren(id, kids);
                    foreach (int c in kids)
                    {
                        double self = v.GetItemColumnDataAsDouble(c, HierarchyFrameDataView.columnSelfTime);
                        double total = v.GetItemColumnDataAsDouble(c, HierarchyFrameDataView.columnTotalTime);
                        double kb = v.GetItemColumnDataAsDouble(c, HierarchyFrameDataView.columnGcMemory) / 1024.0;
                        if (total > 0.3)
                            one.Add((self, total, kb, v.GetItemName(c)));
                        stack.Push((c, deep + 1));
                    }
                }
                // the game's own part of the frame: EditorLoop is the editor and this check
                double ms = one.Where(x => x.n == "PlayerLoop").Select(x => x.total).FirstOrDefault();
                if (ms < over && into.Any(x => x.Table != null && x.Ms >= ms))
                    continue;
                string own = string.Join("\n", one.OrderByDescending(x => x.self).Take(12).Select(x => $"         own {x.self,6:0.0}  all {x.total,6:0.0}  {x.kb,7:0} KB  {x.n}"));
                string big = string.Join("\n", one.OrderByDescending(x => x.total).Take(22).Select(x => $"         all {x.total,6:0.0}  own {x.self,6:0.0}  {x.kb,7:0} KB  {x.n}"));
                into.Add(new PcFrame { Ms = ms, Table = $"{when}\n      by own time\n{own}\n      by all in it\n{big}" });
            }
        }
    }
}
