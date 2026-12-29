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
    // Home's table (seed 3, the rebuilt wreck): the corner of four cells at (119.4, -303.0): north-east 37 north, south-east 40 north, south-west 45 north-east, north-west 46 SOUTH.
    // A cell points to its cheapest neighbour it can step to, so north-west (46) beside north-east (37) can only point south if that step up is closed: a ledge over 0.9 m.
    // The rebuilt wreck's models are not on the server, so the place itself cannot be made here. The gate writes a ledge that gives the same table into the map of a rig of its own (FORCED) and
    //   1. shows the four cells: the same prices and ways as home's
    //   2. walks 12 machines at a time past the corner, the same six dice: as it is, without the fan-out, without the push (what drives them off?), and with the switch on
    //      a ROUND = it enters a cell it has been in before, at least 3 cell changes ago; STUCK = more than 10 s within 1 m of one spot
    //   3. follows the machine that circles most, frame by frame (switch off)
    //   4. the ground or the trail's snow read again while a map is being made: is the finished map made once more?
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
        sealed class Tally { public int N, Stuck, Rounds, Circling, There, Worst = -1, WorstRounds, Dice; public float Sum; public string Note = ""; }
        // walks the machines that stand now, for so many seconds, and counts
        static IEnumerator Watch(int n, Vector3 goal, float secs, Tally t, bool trace, int follow)
        {
            var seen = new Dictionary<int, int>[n]; var last = new int[n]; var steps = new int[n]; var rounds = new int[n]; var there = new float[n]; var spot = new Vector3[n]; var since = new float[n]; var stuck = new bool[n];
            for (int k = 0; k < n; k++) { seen[k] = new Dictionary<int, int>(); last[k] = idx(rig.Pos[k]); seen[k][last[k]] = 0; there[k] = -1f; spot[k] = rig.Pos[k]; since[k] = Time.time; }
            float t0 = Time.time; int f = 0; rig.TraceK = trace ? follow : -1; string was = "";
            while (Time.time - t0 < secs)
            {
                yield return null; f++;
                for (int k = 0; k < n; k++)
                {
                    var p = rig.Pos[k]; if (there[k] >= 0f) continue; var d = goal - p; d.y = 0f; if (d.magnitude < 6f) { there[k] = Time.time - t0; continue; }
                    var m = p - spot[k]; m.y = 0f; if (m.magnitude > 1f) { spot[k] = p; since[k] = Time.time; } else if (Time.time - since[k] > 10f) stuck[k] = true;
                    int c = idx(p); if (c == last[k]) continue; steps[k]++; if (seen[k].TryGetValue(c, out int s) && steps[k] - s >= 3) rounds[k]++; seen[k][c] = steps[k]; last[k] = c;
                }
                if (trace && follow >= 0 && there[follow] < 0f && f < 1500) { int c = idx(rig.Pos[follow]); string s = $"cell {c % W},{c / W} cost {Cost[c]} way {Way(Dir[c])}: {rig.TraceNote}"; if (f % 6 == 0 || !was.StartsWith($"cell {c % W},{c / W} ")) Say($"    f{f} {s}"); was = s; }
            }
            rig.TraceK = -1; float sum = 0f;
            for (int k = 0; k < n; k++) { t.N++; if (stuck[k]) t.Stuck++; t.Rounds += rounds[k]; if (rounds[k] >= 3) t.Circling++; if (rounds[k] > t.WorstRounds) { t.WorstRounds = rounds[k]; t.Worst = k; } if (there[k] >= 0f) { t.There++; sum += there[k]; } }
            t.Sum += sum;
        }
        // FORCED: the smallest ledge that gives home's table: north-east 0.85 m over south-west (a step it may climb) but 0.95 m over north-west (one it may not); 2 points of snow on the south-east cell's row
        static int cx, cz;
        static void Ledge(Vector3 spot)
        {
            var hgt = (float[])Get(rig, "hgt"); var open = (byte[])Get(rig, "open"); var wall = (byte[])Get(rig, "wall"); var snow = (byte[])Get(rig, "snowC"); cx = idx(spot) % W; cz = idx(spot) / W; // the corner is the south-west corner of cell cx, cz
            for (int c = 0; c < hgt.Length; c++)
            {
                int x = c % W - cx, z = c / W - cz; open[c] = 1; wall[c] = 0; snow[c] = (byte)(z == -1 && x >= 0 ? 2 * System.Convert.ToInt32(Get(rig, "point")) : 0);
                hgt[c] = z <= -2 ? 0f : z == -1 ? (x >= 0 ? 0.45f : 0f) : x >= 0 ? 0.85f : z == 0 ? -0.1f : 6f; // west of the ledge the low ground ends one cell on, at a rock face
            }
            foreach (var n in new[] { "main", "toPlayer" }) { var f = Get(rig, n); f.GetType().GetMethod("Stop", Any).Invoke(f, null); f.GetType().GetField("Built", Any).SetValue(f, new Vector2Int(int.MinValue, 0)); }
        }
        static IEnumerator Walk(Vector3 goal, bool steady, int dice, Tally t, int follow)
        {
            rig.Clear(); rig.settings.steadyWay = steady; Random.InitState(100 + dice); int n = 0;
            for (int i = 0; i < 12; i++) { var p = new Vector3(O.x + (cx - Random.Range(1f, 9f)) * C, 0f, O.y + (cz - Random.Range(9f, 17f)) * C); p.y = rig.Host.Ground.SurfaceHeight(p.x, p.z); int k = rig.Spawn(p, 0f); if (k >= 0) { rig.Lane[k] = Random.Range(-1f, 1f); n++; } }
            yield return Watch(n, goal, 25f, t, follow >= 0, follow);
        }
        static IEnumerator Six(string what, Vector3 goal, bool steady, Tally t)
        {
            int slides = rig.Slides, held = rig.DriftsHeld, most = 0; for (int d = 0; d < 6; d++) { yield return Walk(goal, steady, d, t, -1); if (t.WorstRounds > most) { most = t.WorstRounds; t.Dice = d; } }
            Say($"  {what}: {Text(t)}; slides {rig.Slides - slides}, drifts held {rig.DriftsHeld - held}");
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
            int solids = SwarmSolids.Version; var go = new GameObject("SwarmRig (SWARM-FLIP-1 gate)"); rig = go.AddComponent<SwarmRig>(); typeof(SwarmRig).GetProperty("I").GetSetMethod(true).Invoke(null, new object[] { pat }); // the patrol stays SwarmRig.I
            JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(pat.settings), rig.settings); rig.Host = pat.Host; rig.FollowPlayer = false; rig.SetSite(spot); rig.Target = spot + Vector3.forward * 37.5f;
            t0 = Time.realtimeSinceStartup; while (!rig.FlowReady && Time.realtimeSinceStartup - t0 < 120f) yield return null; if (!rig.FlowReady) { Check(false, "the gate's own map was made"); yield break; }
            stepCost = (System.Func<int, int, int>)System.Delegate.CreateDelegate(typeof(System.Func<int, int, int>), rig, typeof(SwarmRig).GetMethod("StepCost", Any)); idx = (System.Func<Vector3, int>)System.Delegate.CreateDelegate(typeof(System.Func<Vector3, int>), rig, typeof(SwarmRig).GetMethod("Idx", Any, null, new[] { typeof(Vector3) }, null));
            W = (int)Get(rig, "fnx"); H = (int)Get(rig, "fnz"); C = (float)Get(rig, "fc"); O = (Vector2)(object)Get(rig, "fo"); var hgt = (float[])Get(rig, "hgt"); int point = System.Convert.ToInt32(Get(rig, "point"));
            Say($"  the map: {W} x {H} cells of {C:0.0} m, a step costs {point} on flat ground; fan share {rig.settings.fanShare:0.00}, up to {rig.settings.maxStepM:0.0} m up and {rig.settings.dropM:0.0} m down a step");

            // 1. the four cells, as home's table
            Say($"  the ground rules (enemy.ground_rules) are {(rig.settings.groundRules ? "on" : "off")} in this world; on for this gate's own rig, so that snow has a price"); rig.settings.groundRules = true; yield return null; rig.ReadGround(); yield return null; Ledge(spot); var goal = new Vector3(O.x + (cx + 0.5f) * C, 0f, O.y + (cz + 37.5f) * C); goal.y = g.SurfaceHeight(goal.x, goal.z); yield return To(goal); if (fails > 0) yield break;
            string s = ""; bool same = true; int i0 = 0; foreach (var q in new[] { new Vector2Int(0, 0), new Vector2Int(0, -1), new Vector2Int(-1, -1), new Vector2Int(-1, 0) })
            { int c = (cz + q.y) * W + cx + q.x; s += $"  {new[] { "NE", "SE", "SW", "NW" }[i0]} {Cost[c]} {Way(Dir[c])} h {hgt[c]:0.00}"; same &= Cost[c] == new[] { 37, 40, 45, 46 }[i0] * point && Way(Dir[c]) == new[] { "N", "N", "NE", "S" }[i0]; i0++; }
            Say("  FORCED ledge, the goal 37 cells north:" + s); Check(same, "the four cells have home's prices and ways (37 N, 40 N, 45 NE, 46 S)");

            // 2. past the corner
            float fan = rig.settings.fanShare, push = rig.settings.apartPush; var off = new Tally(); yield return Six("switch OFF, as it is", goal, false, off);
            var nf = new Tally(); rig.settings.fanShare = 0f; yield return Six("switch OFF, no fan-out (a probe)", goal, false, nf); rig.settings.fanShare = fan;
            var np = new Tally(); rig.settings.apartPush = 0f; yield return Six("switch OFF, no push from the others (a probe)", goal, false, np); rig.settings.apartPush = push;
            var st = new Tally(); yield return Six($"switch {(red ? "OFF (red)" : "ON")}", goal, !red, st);
            Check(off.Circling >= 3, $"machines circle at the corner as it is today ({off.Circling} of {off.N})"); Check(st.Rounds <= off.Rounds / 4 && st.Circling == 0, $"far fewer rounds with the switch on, and no machine circles ({off.Rounds} off, {st.Rounds} on; {st.Circling} circle)");
            Check(st.There >= off.There && st.Stuck <= off.Stuck, $"as many or more reach the goal and none sticks because of it ({off.There} off, {st.There} on; stuck {off.Stuck} off, {st.Stuck} on)"); Check((int)Get(rig, "solidsSeen") == SwarmSolids.Version && SwarmSolids.Version == solids && hgt[(cz + 1) * W + cx - 1] == 6f, "the forced ledge stood to the end");

            // 3. the worst one, frame by frame
            if (off.Worst >= 0) { Say($"  the one that turned most ({off.WorstRounds} rounds, dice {off.Dice}, machine {off.Worst}), the same dice again, followed:"); yield return Walk(goal, false, off.Dice, new Tally(), off.Worst); }

            // 4. a map finished after the ground changed
            rig.Clear(); rig.settings.steadyWay = false; rig.ReadGround(); yield return To(goal);
            for (int n = 0; n < 4; n++)
            {
                bool trail = n >= 2, sw = n % 2 == 1; rig.settings.steadyWay = sw && !red; var t = goal + new Vector3(n % 2 == 0 ? 3f : -3f, 0f, trail ? -3f : 0f); t.y = g.SurfaceHeight(t.x, t.z); { float w0 = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - w0 < 1f) yield return null; }
                float keep = rig.settings.flowBudgetMs; rig.settings.flowBudgetMs = 0.05f; rig.Target = t; int f = 0; while (!(bool)Get(Main, "Busy") && f++ < 600) yield return null; bool busy = (bool)Get(Main, "Busy"); int st0 = (int)Get(Main, "StaleMaps");
                if (trail) { var snow = (byte[])Get(rig, "snowC"); int c = idx(spot); for (int z = -2; z <= 2; z++) for (int x = -2; x <= 2; x++) snow[c + z * W + x] = (byte)(snow[c + z * W + x] + 5); typeof(SwarmRig).GetMethod("TrailReread", Any).Invoke(rig, new object[] { g, spot }); }
                else typeof(SwarmRig).GetMethod("ReadCells", Any).Invoke(rig, new object[] { 0, 0, 1, 1 });
                rig.settings.flowBudgetMs = keep; f = 0; while ((int)Get(Main, "StaleMaps") == st0 && f++ < 3000) yield return null; bool came = (int)Get(Main, "StaleMaps") > st0, again = false; f = 0; while (f++ < 240) { yield return null; if ((bool)Get(Main, "Busy")) again = true; }
                bool want = !trail || sw; Check(busy && came && again == want, $"FORCED: {(trail ? "the trail's snow" : "the ground")} read again while a map is made, switch {(sw ? "ON" : "OFF")}: {(want ? "the map is made once more" : "the finished map counts as current (the fault)")} (made again {again})");
            }
        }
        static string Text(Tally t) => $"{t.Rounds} rounds, {t.Circling} of {t.N} machines circle (3 or more; the most {t.WorstRounds}), {t.Stuck} stuck, {t.There} reach the goal in {t.Sum / Mathf.Max(1, t.There):0.0} s on average";
    }
}
