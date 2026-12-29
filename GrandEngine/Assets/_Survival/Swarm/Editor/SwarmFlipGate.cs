using System.Collections;
using System.Collections.Generic;
using System.IO;
using GE.Survival.Move;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.Swarm.EditorTools
{
    // SWARM-FLIP-1 (30 Dec), batch, in the crash world: machines that circle on one spot instead of walking on. Rides on the cw probe's quiet start:
    //   -executeMethod GE.Survival.CrashWatch.EditorTools.CwProbe.RunAndQuit -cwSeed 3 -cw38 -cwQuiet15 -cwQuietStand -cwQuietMin 24 -swarmFlip
    // It makes its own swarm rig round home's spot (119.4, -303.0) and
    //   1. shows the four cells there for targets on all sides (home's table: north-east 37 north, south-east 40 north, south-west 45 north-east, north-west 46 south)
    //   2. walks machines from ledges found in the map itself (FORCED places) and in groups from 30 m off, switch off and on, the same places and dice:
    //      a ROUND = it enters a cell it has been in before, at least 3 cell changes ago
    //   3. follows the machine that circles most, frame by frame (switch off)
    //   4. a map finished after the ground changed: off it counts as current (today), on it is made again
    // -swarmFlipRed: the switch stays off in the second half; the checks must fail.
    [InitializeOnLoad]
    public static class SwarmFlipGate
    {
        static bool Arg(string s) => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), s) >= 0;
        static readonly bool on = Arg("-swarmFlip"), red = Arg("-swarmFlipRed");
        static readonly Stack<IEnumerator> job = new Stack<IEnumerator>(); static bool began, done; static int fails; static readonly List<string> lines = new List<string>();
        static SwarmFlipGate() { if (on) EditorApplication.update += Step; }
        static void Say(string s) { lines.Add(s); Debug.Log("SWARMFLIP " + s); }
        static void Check(bool ok, string s) { if (!ok) fails++; Say($"{(ok ? "ok    " : "FAILED")} {s}"); }
        static void Step()
        {
            if (done || !EditorApplication.isPlaying) return; if (!began) { began = true; job.Push(Run()); }
            try { var j = job.Peek(); if (j.MoveNext()) { if (j.Current is IEnumerator inner) job.Push(inner); } else { job.Pop(); if (job.Count == 0) Finish(fails == 0 ? 0 : 1); } }
            catch (System.Exception e) { Say("EXCEPTION " + e); Finish(3); }
        }
        static void Finish(int code)
        {
            done = true; Say($"RESULT SWARM-FLIP-1 gate{(red ? " (RED RUN: the switch stays off)" : "")}: {(code == 0 ? "PASSED" : code == 1 ? $"{fails} FAILED" : "EXCEPTION")}");
            try { var dir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/office/swarm-flip-1")); Directory.CreateDirectory(dir); File.WriteAllLines(Path.Combine(dir, red ? "gate_red.txt" : "gate.txt"), lines); } catch { }
            EditorApplication.update -= Step; EditorApplication.Exit(code);
        }
        const System.Reflection.BindingFlags Any = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic;
        static object Get(object o, string n) { var f = o.GetType().GetField(n, Any); if (f != null) return f.GetValue(o); var p = o.GetType().GetProperty(n, Any); if (p != null) return p.GetValue(o); throw new System.Exception($"no '{n}' in {o.GetType().Name}"); }

        static SwarmRig rig; static System.Func<int, int, int> stepCost; static System.Func<Vector3, int> idx; static int W, H; static float C; static Vector2 O;
        static object Main => Get(rig, "main"); static int[] Cost => (int[])Get(Main, "Cost"); static Vector2[] Dir => (Vector2[])Get(Main, "Dir");
        static Vector3 Mid(int c) { var v = new Vector3(O.x + (c % W + 0.5f) * C, 0f, O.y + (c / W + 0.5f) * C); v.y = rig.Host.Ground.SurfaceHeight(v.x, v.z); return v; }
        static string Way(Vector2 d) => d == Vector2.zero ? "none" : (d.y > 0.1f ? "N" : d.y < -0.1f ? "S" : "") + (d.x > 0.1f ? "E" : d.x < -0.1f ? "W" : "");
        // a new target, and the wait until the map to it is the one in use
        static IEnumerator To(Vector3 t)
        {
            rig.Target = t; float t0 = Time.realtimeSinceStartup; int n = 0; yield return null;
            while (Time.realtimeSinceStartup - t0 < 90f) { if (rig.FlowReady && !(bool)Get(Main, "Busy") && ((Vector2Int)Get(Main, "Built")).x != int.MinValue) { if (++n > 30) yield break; } else n = 0; yield return null; }
            Check(false, "the map to the target was made (waited 90 s)");
        }
        struct Edge { public int A, B; }
        // cells with a neighbour that is dearer, may be stepped into, but not stepped back from, and is not on the cell's own way
        static List<Edge> Edges(Vector3 round, float r)
        {
            var got = new List<Edge>(); var cost = Cost; var dir = Dir; int c0 = idx(round), n = Mathf.CeilToInt(r / C);
            for (int z = Mathf.Max(1, c0 / W - n); z <= Mathf.Min(H - 2, c0 / W + n); z++) for (int x = Mathf.Max(1, c0 % W - n); x <= Mathf.Min(W - 2, c0 % W + n); x++)
                {
                    int a = z * W + x; if (cost[a] == int.MaxValue || dir[a] == Vector2.zero) continue;
                    for (int d = 0; d < 4; d++)
                    {
                        int dx = d == 0 ? 1 : d == 1 ? -1 : 0, dz = d == 2 ? 1 : d == 3 ? -1 : 0, b = a + dz * W + dx; if (cost[b] <= cost[a] || cost[b] == int.MaxValue || stepCost(a, b) < 0 || stepCost(b, a) >= 0) continue;
                        if ((dx != 0 && Mathf.Abs(dir[a].x - dx) < 0.95f) || (dz != 0 && Mathf.Abs(dir[a].y - dz) < 0.95f)) continue; got.Add(new Edge { A = a, B = b });
                    }
                }
            return got;
        }
        sealed class Tally { public int Rounds, Circling, There, Worst = -1, WorstRounds, Closed; public float Secs; public string Note = ""; }
        // walks the machines that stand now, for so many seconds, and counts
        static IEnumerator Watch(int n, Vector3 goal, float secs, Tally t, bool trace, int follow)
        {
            var seen = new Dictionary<int, int>[n]; var last = new int[n]; var steps = new int[n]; var rounds = new int[n]; var there = new float[n]; var cells = new List<string>[n];
            for (int k = 0; k < n; k++) { seen[k] = new Dictionary<int, int>(); last[k] = idx(rig.Pos[k]); seen[k][last[k]] = 0; there[k] = -1f; }
            float t0 = Time.time; int f = 0; rig.TraceK = trace ? follow : -1; string was = "";
            while (Time.time - t0 < secs)
            {
                yield return null; f++;
                for (int k = 0; k < n; k++)
                {
                    var p = rig.Pos[k]; if (there[k] >= 0f) continue; var d = goal - p; d.y = 0f; if (d.magnitude < 6f) { there[k] = Time.time - t0; continue; }
                    int c = idx(p); if (c == last[k]) continue; steps[k]++; if (seen[k].TryGetValue(c, out int s) && steps[k] - s >= 3) rounds[k]++; seen[k][c] = steps[k]; last[k] = c;
                }
                if (trace && follow >= 0 && there[follow] < 0f && f < 900) { int c = idx(rig.Pos[follow]); string s = $"cell {c % W},{c / W} cost {Cost[c]} way {Way(Dir[c])}: {rig.TraceNote}"; if (f % 6 == 0 || !was.StartsWith($"cell {c % W},{c / W} ")) Say($"    f{f} {s}"); was = s; }
            }
            rig.TraceK = -1; float sum = 0f;
            for (int k = 0; k < n; k++) { t.Rounds += rounds[k]; if (rounds[k] >= 3) t.Circling++; if (rounds[k] > t.WorstRounds) { t.WorstRounds = rounds[k]; t.Worst = k; } if (there[k] >= 0f) { t.There++; sum += there[k]; } }
            t.Secs = sum / Mathf.Max(1, t.There);
        }
        static IEnumerator FromEdges(List<Edge> e, Vector3 goal, bool steady, Tally t, bool trace, int follow)
        {
            rig.Clear(); rig.settings.steadyWay = steady; Random.InitState(31); int slides = rig.Slides, held = rig.DriftsHeld;
            for (int i = 0; i < e.Count; i++)
            {
                var a = Mid(e[i].A); var b = Mid(e[i].B); var p = Vector3.Lerp(a, b, 0.3f); p.y = rig.Host.Ground.SurfaceHeight(p.x, p.z); var w = Dir[e[i].A]; int k = rig.Spawn(p, Mathf.Atan2(w.x, w.y) * Mathf.Rad2Deg);
                var side = new Vector2(w.y, -w.x); rig.Lane[k] = Vector2.Dot(side, new Vector2(b.x - a.x, b.z - a.z)) >= 0f ? 0.5f : -0.5f; // FORCED: its lane is on the ledge's side, as far out as a single one's can be
            }
            yield return Watch(e.Count, goal, 25f, t, trace, follow); t.Note = $"slides {rig.Slides - slides}, drifts held {rig.DriftsHeld - held}";
        }
        static IEnumerator Groups(Vector3 mid, Vector3 goal, bool steady, Tally t)
        {
            rig.Clear(); rig.settings.steadyWay = steady; Random.InitState(47); int held = rig.DriftsHeld, slides = rig.Slides; var back = mid - goal; back.y = 0f; back.Normalize(); int n = 0;
            for (int g = 0; g < 6; g++) { var at = mid + Quaternion.Euler(0f, -50f + g * 20f, 0f) * back * 30f; for (int i = 0; i < 8; i++) { var p = at + new Vector3(Random.Range(-3f, 3f), 0f, Random.Range(-3f, 3f)); if (!rig.InWindowPub(p) || Cost[idx(p)] == int.MaxValue) continue; p.y = rig.Host.Ground.SurfaceHeight(p.x, p.z); int k = rig.Spawn(p, 0f); if (k >= 0) { rig.Lane[k] = Random.Range(-1f, 1f); n++; } } }
            yield return Watch(n, goal, 70f, t, false, -1); t.Note = $"{n} machines, slides {rig.Slides - slides}, drifts held {rig.DriftsHeld - held}";
        }

        static IEnumerator Run()
        {
            Say($"=== SWARM-FLIP-1 gate, batch {Application.isBatchMode}{(red ? ", RED RUN" : "")}"); SwarmRig pat = null; float t0 = Time.realtimeSinceStartup;
            while (!(pat && pat.FlowReady))
            {
                foreach (var r in Object.FindObjectsByType<SwarmRig>(FindObjectsSortMode.None)) if (r.name.Contains("CW-17 patrol") && r.Host != null && r.Host.Ready && r.Host.Player) pat = r;
                if (Time.realtimeSinceStartup - t0 > 900f) { Check(false, "the patrol's swarm came up (waited 900 s)"); yield break; } yield return null;
            }
            Check(!pat.settings.steadyWay, "the switch is OFF by default");
            var g = pat.Host.Ground; var spot = new Vector3(119.4f, 0f, -303f); Check(g.Contains(spot.x, spot.z), "home's spot lies on the map"); spot.y = g.SurfaceHeight(spot.x, spot.z);
            var go = new GameObject("SwarmRig (SWARM-FLIP-1 gate)"); rig = go.AddComponent<SwarmRig>(); typeof(SwarmRig).GetProperty("I").GetSetMethod(true).Invoke(null, new object[] { pat }); // the patrol stays SwarmRig.I
            JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(pat.settings), rig.settings); rig.Host = pat.Host; rig.Blocked = pat.Blocked; rig.FloorOver = pat.FloorOver; rig.BodyRule = pat.BodyRule; rig.FollowPlayer = false; rig.SetSite(spot); rig.Target = spot + Vector3.forward * 30f;
            t0 = Time.realtimeSinceStartup; while (!rig.FlowReady && Time.realtimeSinceStartup - t0 < 120f) yield return null; if (!rig.FlowReady) { Check(false, "the gate's own map was made"); yield break; }
            stepCost = (System.Func<int, int, int>)System.Delegate.CreateDelegate(typeof(System.Func<int, int, int>), rig, typeof(SwarmRig).GetMethod("StepCost", Any)); idx = (System.Func<Vector3, int>)System.Delegate.CreateDelegate(typeof(System.Func<Vector3, int>), rig, typeof(SwarmRig).GetMethod("Idx", Any, null, new[] { typeof(Vector3) }, null));
            W = (int)Get(rig, "fnx"); H = (int)Get(rig, "fnz"); C = (float)Get(rig, "fc"); O = (Vector2)(object)Get(rig, "fo"); var hgt = (float[])Get(rig, "hgt"); int point = System.Convert.ToInt32(Get(rig, "point"));
            Say($"  the map: {W} x {H} cells of {C:0.0} m, a step costs {point} on flat ground; fan share {rig.settings.fanShare:0.00}, up to {rig.settings.maxStepM:0.0} m up and {rig.settings.dropM:0.0} m down a step");

            // 1. the four cells
            var pick = new Vector3(); int most = -1; string bestLine = "";
            for (int far = 30; far <= 45; far += 15) for (int i = 0; i < 16; i++)
                {
                    var t = spot + Quaternion.Euler(0f, i * 22.5f, 0f) * Vector3.forward * far; if (!g.Contains(t.x, t.z) || !rig.InWindowPub(t)) continue; t.y = g.SurfaceHeight(t.x, t.z); yield return To(t); if (fails > 0) yield break;
                    string s = ""; foreach (var q in new[] { new Vector2(0.5f, 0.5f), new Vector2(0.5f, -0.5f), new Vector2(-0.5f, -0.5f), new Vector2(-0.5f, 0.5f) }) { int c = idx(spot + new Vector3(q.x, 0f, q.y) * C); s += $"  {(q.y > 0 ? "N" : "S")}{(q.x > 0 ? "E" : "W")} {(Cost[c] == int.MaxValue ? "none" : Cost[c].ToString())} {Way(Dir[c])} h {hgt[c]:0.00}"; }
                    int near = Edges(spot, 4f).Count, all = Edges(spot, 30f).Count; string line = $"  target {far} m at {i * 22.5f:0} deg:{s}; one-way ledges within 4 m {near}, 30 m {all}"; Say(line); if (near * 1000 + all > most) { most = near * 1000 + all; pick = t; bestLine = line; }
                }
            Say("  taken:" + bestLine); yield return To(pick);

            // 2. from the ledges, off and on
            var edges = Edges(spot, 40f); edges.Sort((x, y) => (Mid(x.A) - spot).sqrMagnitude.CompareTo((Mid(y.A) - spot).sqrMagnitude)); var use = new List<Edge>(); foreach (var e in edges) { var m = Mid(e.A); var dg = pick - m; dg.y = 0f; if (dg.magnitude < 15f) continue; bool free = true; foreach (var u in use) if ((Mid(u.A) - m).sqrMagnitude < 9f) { free = false; break; } if (free && use.Count < 60) use.Add(e); }
            Say($"  {edges.Count} one-way ledges beside a way within 40 m; {use.Count} of them taken, 3 m apart, 15 m or more from the target"); Check(use.Count >= 5, "enough ledges to try");
            var off1 = new Tally(); yield return FromEdges(use, pick, false, off1, false, -1); Say($"  FORCED starts at ledges, switch OFF: {Text(off1, use.Count)}");
            if (off1.Worst >= 0) { var m = Mid(use[off1.Worst].A); Say($"  the one that turned most ({off1.WorstRounds} rounds) started at ({m.x:0.0}, {m.z:0.0}); again, followed:"); for (int dz = 2; dz >= -2; dz--) { string s = "    "; for (int dx = -2; dx <= 2; dx++) { int c = use[off1.Worst].A + dz * W + dx; s += $" [{c % W},{c / W} {(Cost[c] == int.MaxValue ? "-" : Cost[c].ToString())} {Way(Dir[c])} {hgt[c]:0.0}]"; } Say(s); } yield return FromEdges(use, pick, false, new Tally(), true, off1.Worst); }
            var on1 = new Tally(); yield return FromEdges(use, pick, !red, on1, false, -1); Say($"  the same, switch ON:  {Text(on1, use.Count)}");
            var off2 = new Tally(); yield return Groups(spot, pick, false, off2); Say($"  six groups from 30 m off, switch OFF: {Text(off2, 0)}"); var on2 = new Tally(); yield return Groups(spot, pick, !red, on2); Say($"  the same, switch ON:  {Text(on2, 0)}");
            int r0 = off1.Rounds + off2.Rounds, r1 = on1.Rounds + on2.Rounds; Check(r0 >= 10 && r1 <= r0 / 4, $"far fewer rounds with the switch on ({r0} off, {r1} on)"); Check(on1.Circling + on2.Circling == 0, $"no machine circles with the switch on (3 rounds or more: {off1.Circling + off2.Circling} off, {on1.Circling + on2.Circling} on)");
            Check(on1.There >= off1.There && on2.There >= off2.There, $"as many or more reach the target ({off1.There} and {off2.There} off, {on1.There} and {on2.There} on)");

            // 4. a map finished after the ground changed
            rig.Clear();
            for (int n = 0; n < 2; n++)
            {
                rig.settings.steadyWay = n == 1 && !red; var t = pick + new Vector3(n == 0 ? 3f : -3f, 0f, 0f); t.y = g.SurfaceHeight(t.x, t.z); float keep = rig.settings.flowBudgetMs; rig.settings.flowBudgetMs = 0.05f; rig.Target = t; int f = 0; while (!(bool)Get(Main, "Busy") && f++ < 600) yield return null; bool busy = (bool)Get(Main, "Busy"); typeof(SwarmRig).GetMethod("ReadCells", Any).Invoke(rig, new object[] { 0, 0, 1, 1 }); int st0 = (int)Get(Main, "StaleMaps"); rig.settings.flowBudgetMs = keep;
                f = 0; while ((int)Get(Main, "StaleMaps") == st0 && f++ < 3000) yield return null; bool cur = ((Vector2Int)Get(Main, "Built")).x != int.MinValue; f = 0; bool again = false; while (f++ < 120) { yield return null; if ((bool)Get(Main, "Busy")) again = true; }
                Check(busy && (n == 0 ? cur && !again : !cur && again), $"FORCED: the ground read again while a map is made, switch {(n == 0 ? "OFF: the finished map counts as current, as today" : "ON: it is made once more")} (current {cur}, made again {again})");
            }
        }
        static string Text(Tally t, int n) => $"{t.Rounds} rounds, {t.Circling} machines circle (3 or more; the most {t.WorstRounds}), {t.There}{(n > 0 ? $" of {n}" : "")} reach the target in {t.Secs:0.0} s on average; {t.Note}";
    }
}
