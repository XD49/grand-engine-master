using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.CrashWatch.EditorTools
{
    // -cw60home : OFFICE-WAY-HOME-1 (the Lead 12-25, Dopamine Factory's points 1, 2 and 4). FORCED: the machines removed, nothing else; warmth and health NOT held.
    //   1. scan first: one ground grid round his hull place, 0.25 m, 100 m each way (not WayOnFoot's 80 m box). Height = the rig's StandY (ground, banks he
    //      stands on, floors); a cell is open when his body (0.39 m round, steps 0.30 m) fits there clear of the wreck and the world's fixed things (the rig's
    //      own BodyFree and WorldThing). A step is one way: going UP it is refused when the game's own slope reading (the steeper of the centred and the forward
    //      probe, 0.75 m, as MoveBody reads it) is 50 deg or more (the walk cap); going DOWN is always let. The way out and the way home are searched apart.
    //   2. then the 8 compass lines are walked: out by the grid's way to the 60 m point, back the same way if the grid lets it, else (or if held) the grid's detour.
    //   4. one still per seed after a fresh start, from below the face where the straight line from the nearest tree to his hull place first meets it, looking home.
    public static partial class CwProbe
    {
        static bool Cw60 => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cw60home") >= 0;
        const int N60 = 800; const float C60 = 0.25f, Cap60 = 50f;
        static float x060, z060; static float[] h60; static byte[] k60; static string[] by60;
        static float[] dOut60, dHome60; static int[] pOut60, nHome60; static int home60;
        static readonly int[] DI60 = { 1, 1, 0, -1, -1, -1, 0, 1 }, DJ60 = { 0, 1, 1, 1, 0, -1, -1, -1 };
        static readonly string[] Dir60 = { "E", "NE", "N", "NW", "W", "SW", "S", "SE" };
        static float hold60T; static string dir60;

        static void Hold60()
        {
            if (!UnityEditor.EditorApplication.isPlaying) { UnityEditor.EditorApplication.update -= Hold60; return; }
            CrashWatchPatrol.ProbeHold = true;
            if (Time.realtimeSinceStartup - hold60T > 0.5f) { hold60T = Time.realtimeSinceStartup; if (CrashWatchPatrol.I && CrashWatchPatrol.I.Swarm != null) CrashWatchPatrol.I.Swarm.Clear(); }
        }

        static int Id60(int i, int j) => j * N60 + i;
        static bool In60(int i, int j) => i >= 0 && j >= 0 && i < N60 && j < N60;
        static Vector3 W60(int c) { int i = c % N60, j = c / N60; return new Vector3(x060 + i * C60, h60[c], z060 + j * C60); }
        static int Cell60(Vector3 p) { int i = Mathf.RoundToInt((p.x - x060) / C60), j = Mathf.RoundToInt((p.z - z060) / C60); return In60(i, j) ? Id60(i, j) : -1; }
        static float H60(int i, int j) { i = Mathf.Clamp(i, 0, N60 - 1); j = Mathf.Clamp(j, 0, N60 - 1); return h60[Id60(i, j)]; }
        // the game's own reading (MoveBody): the steeper of the centred probe (+-0.75 m) and the forward one (0.75 m), in the step's direction
        static float Steep60(int i, int j, int d)
        {
            float len = 3 * C60 * (DI60[d] != 0 && DJ60[d] != 0 ? 1.41421f : 1f);
            float ahead = H60(i + 3 * DI60[d], j + 3 * DJ60[d]), behind = H60(i - 3 * DI60[d], j - 3 * DJ60[d]), here = H60(i, j);
            return Mathf.Max(Mathf.Atan2(ahead - behind, 2f * len), Mathf.Atan2(ahead - here, len)) * Mathf.Rad2Deg;
        }
        // one step from a in direction d: open cell, no corner cut, and not up a face of the cap or more
        static bool Step60(int a, int d, out int b, out float len)
        {
            int i = a % N60, j = a / N60, ni = i + DI60[d], nj = j + DJ60[d]; b = -1; len = 0f;
            if (!In60(ni, nj)) return false; b = Id60(ni, nj); if (k60[b] != 0) return false;
            if (DI60[d] != 0 && DJ60[d] != 0 && (k60[Id60(ni, j)] != 0 || k60[Id60(i, nj)] != 0)) return false;
            len = C60 * (DI60[d] != 0 && DJ60[d] != 0 ? 1.41421f : 1f);
            float rise = h60[b] - h60[a];
            if (!StepMend62 && rise > 0.30f && Mathf.Atan2(rise, len) * Mathf.Rad2Deg >= Cap60) return false;   // more than his step, straight up (the old rule; the mend drops it)
            if (rise > -0.02f && Steep60(i, j, d) >= Cap60) return false;                          // up (or level) into a face of the cap: refused
            return true;
        }
        static string Why60(int a, int b)
        {
            int d = Dir8(a, b), i = a % N60, j = a / N60; if (k60[b] == 1) return $"his body does not fit (the wreck or a bank: '{by60[b]}')"; if (k60[b] == 2) return "a fixed thing of the world (rock or tree)";
            float len = C60 * (DI60[d] != 0 && DJ60[d] != 0 ? 1.41421f : 1f), rise = h60[b] - h60[a];
            if (DI60[d] != 0 && DJ60[d] != 0 && (k60[Id60(i + DI60[d], j)] != 0 || k60[Id60(i, j + DJ60[d])] != 0)) return "a corner of something solid";
            if (!StepMend62 && rise > 0.30f && Mathf.Atan2(rise, len) * Mathf.Rad2Deg >= Cap60) return $"a step up of {rise:0.00} m in one cell of {len:0.00} m ({Mathf.Atan2(rise, len) * Mathf.Rad2Deg:0} deg)";
            return $"a face of {Steep60(i, j, d):0} deg going up (the game's reading over 0.75 m)";
        }
        static bool Face60(int c) { int i = c % N60, j = c / N60; for (int d = 0; d < 8; d++) if (Steep60(i, j, d) >= Cap60) return true; return false; }

        // a small binary heap for the searches
        class Heap60
        {
            readonly List<(float k, int v)> a = new List<(float, int)>();
            public int Count => a.Count;
            public void Clear() => a.Clear();   // office retest-5: one heap kept for the hull legs
            public void Push(float k, int v) { a.Add((k, v)); int i = a.Count - 1; while (i > 0) { int p = (i - 1) / 2; if (a[p].k <= a[i].k) break; (a[p], a[i]) = (a[i], a[p]); i = p; } }
            public (float k, int v) Pop() { var top = a[0]; var last = a[a.Count - 1]; a.RemoveAt(a.Count - 1); if (a.Count > 0) { a[0] = last; int i = 0; while (true) { int l = 2 * i + 1, r = l + 1, m = i; if (l < a.Count && a[l].k < a[m].k) m = l; if (r < a.Count && a[r].k < a[m].k) m = r; if (m == i) break; (a[m], a[i]) = (a[i], a[m]); i = m; } } return top; }
        }
        // out: from s to every cell (prev pointers)
        static void Out60(int s, out float[] dist, out int[] prev)
        {
            dist = new float[N60 * N60]; prev = new int[N60 * N60]; for (int c = 0; c < dist.Length; c++) { dist[c] = float.PositiveInfinity; prev[c] = -1; }
            var q = new Heap60(); dist[s] = 0f; q.Push(0f, s);
            while (q.Count > 0) { var (k, a) = q.Pop(); if (k > dist[a]) continue; for (int d = 0; d < 8; d++) if (Step60(a, d, out int b, out float len) && k + len < dist[b]) { dist[b] = k + len; prev[b] = a; q.Push(dist[b], b); } }
        }
        // home: from every cell to t (next pointers), over the steps as they go (one way)
        static void Home60(int t, out float[] dist, out int[] next)
        {
            dist = new float[N60 * N60]; next = new int[N60 * N60]; for (int c = 0; c < dist.Length; c++) { dist[c] = float.PositiveInfinity; next[c] = -1; }
            var q = new Heap60(); dist[t] = 0f; q.Push(0f, t);
            while (q.Count > 0)
            {
                var (k, b) = q.Pop(); if (k > dist[b]) continue; int bi = b % N60, bj = b / N60;
                for (int d = 0; d < 8; d++) { int ai = bi - DI60[d], aj = bj - DJ60[d]; if (!In60(ai, aj)) continue; int a = Id60(ai, aj); if (k60[a] != 0) continue; if (!Step60(a, d, out int bb, out float len) || bb != b) continue; if (k + len < dist[a]) { dist[a] = k + len; next[a] = b; q.Push(dist[a], a); } }
            }
        }
        static List<int> PathOut60(int e, int[] prev) { var p = new List<int>(); for (int c = e; c >= 0; c = prev[c]) p.Add(c); p.Reverse(); return p; }
        static List<int> PathHome60(int s, int[] next) { var p = new List<int>(); for (int c = s; c >= 0; c = next[c]) { p.Add(c); if (p.Count > N60 * 8) break; } return p; }
        static float Len60(List<int> p) { float L = 0f; for (int k = 1; k < p.Count; k++) L += Flat(W60(p[k]) - W60(p[k - 1])).magnitude; return L; }
        // the first step of a path (walked as given) that the grid refuses; -1 = all let
        static int Blocked60(List<int> p)
        {
            for (int k = 1; k < p.Count; k++)
            {
                int a = p[k - 1], b = p[k], di = b % N60 - a % N60, dj = b / N60 - a / N60; int d = -1; for (int q = 0; q < 8; q++) if (DI60[q] == di && DJ60[q] == dj) d = q;
                if (d < 0 || !Step60(a, d, out int bb, out _) || bb != b) return k;
            }
            return -1;
        }
        static List<Vector3> Points60(List<int> p, int every = 8) { var w = new List<Vector3>(); for (int k = every; k < p.Count; k += every) w.Add(W60(p[k])); if (p.Count > 0) w.Add(W60(p[p.Count - 1])); return w; }
        static int Near60(Vector3 p, float[] dist, float within)
        {
            int c0 = Cell60(p); if (c0 < 0) return -1; int r = Mathf.CeilToInt(within / C60), best = -1; float bd = float.MaxValue; int i0 = c0 % N60, j0 = c0 / N60;
            for (int j = j0 - r; j <= j0 + r; j++) for (int i = i0 - r; i <= i0 + r; i++) { if (!In60(i, j)) continue; int c = Id60(i, j); if (k60[c] != 0 || (dist != null && float.IsInfinity(dist[c]))) continue; float d = Flat(W60(c) - p).magnitude; if (d <= within && d < bd) { bd = d; best = c; } }
            return best;
        }

        // ---- the scan (point 1, the grid) ----
        static IEnumerator Scan60(CrashWatchRig r, Vector3 hb)
        {
            x060 = hb.x - N60 * C60 / 2f; z060 = hb.z - N60 * C60 / 2f; h60 = new float[N60 * N60]; k60 = new byte[N60 * N60]; by60 = new string[N60 * N60];
            float t0 = Time.realtimeSinceStartup; int wreck = 0, thing = 0;
            for (int j = 0; j < N60; j++)
            {
                for (int i = 0; i < N60; i++)
                {
                    int c = Id60(i, j); float x = x060 + i * C60, z = z060 + j * C60, y = r.StandY(x, z); h60[c] = y;
                    if (!r.BodyFree(x, y, z, 1.8f, CrashWatchRig.BodyR, out var col)) { k60[c] = 1; wreck++; by60[c] = col ? col.name : "?"; }
                    else if (r.WorldThingAt(new Vector3(x, y, z), 1.8f)) { k60[c] = 2; thing++; }
                }
                if (j % 8 == 7) yield return null;
            }
            home60 = Near60(hb, null, 1.5f);
            Out60(home60, out dOut60, out pOut60); Home60(home60, out dHome60, out nHome60);
            int faces = 0, reachOut = 0, reachHome = 0; for (int c = 0; c < h60.Length; c++) { if (k60[c] == 0 && Face60(c)) faces++; if (!float.IsInfinity(dOut60[c])) reachOut++; if (!float.IsInfinity(dHome60[c])) reachHome++; }
            Say($"  1 SCAN: {N60}x{N60} cells of {C60} m round his hull place ({hb.x:0.0}, {hb.z:0.0}), x {x060:0.0}..{x060 + N60 * C60:0.0}, z {z060:0.0}..{z060 + N60 * C60:0.0}; {Time.realtimeSinceStartup - t0:0} s; cells of the wreck or banks (his body does not fit) {wreck}, of the world's fixed things {thing}; open cells with a face of {Cap60:0} deg or more in some direction {faces}; cells he can reach going out {reachOut}, cells from which he can get home {reachHome}; home cell {(home60 >= 0 ? $"({W60(home60).x:0.0}, {W60(home60).z:0.0})" : "NONE")}");
        }

        // the map file for the picture (0.5 m: two by two cells)
        static Vector3? stillAt60;
        static void Map60(string path, Vector3 hb, Vector3 wake, Vector3 tree, List<(string, List<Vector3>)> lines, List<Vector3> trees, List<Vector3> liveTrees)
        {
            var sb = new System.Text.StringBuilder(); int M = N60 / 2;
            sb.AppendLine($"# way-home map, seed {T.Seed}; 0.5 m cells, {M} x {M}; x0 {x060:0.00} z0 {z060:0.00}; row 0 = south (z0), col 0 = west (x0); +z north, +x east");
            sb.AppendLine("# W = wreck or bank (his body does not fit), R = the world's fixed things (rocks, trees), F = an open cell with a face of 50 deg or more in some direction, . = open");
            if (stillAt60.HasValue) sb.AppendLine($"still {stillAt60.Value.x:0.00} {stillAt60.Value.z:0.00}");
            sb.AppendLine($"pinch {pinchAt60.x:0.00} {pinchAt60.z:0.00}");
            sb.AppendLine($"hull {hb.x:0.00} {hb.z:0.00}"); sb.AppendLine($"wake {wake.x:0.00} {wake.z:0.00}"); sb.AppendLine($"tree {tree.x:0.00} {tree.z:0.00}");
            foreach (var t in trees) sb.AppendLine($"{(liveTrees.Any(l => (l - t).sqrMagnitude < 0.01f) ? "camptree" : "deadtree")} {t.x:0.00} {t.z:0.00}");
            foreach (var (name, pts) in lines) sb.AppendLine($"line {name} " + string.Join(" ", pts.Select(p => $"{p.x:0.0},{p.z:0.0}")));
            for (int j = 0; j < M; j++)
            {
                var row = new char[M];
                for (int i = 0; i < M; i++)
                {
                    char ch = '.'; for (int q = 0; q < 4; q++) { int c = Id60(2 * i + q % 2, 2 * j + q / 2); if (k60[c] == 1) ch = 'W'; else if (k60[c] == 2 && ch != 'W') ch = 'R'; else if (ch == '.' && Face60(c)) ch = 'F'; }
                    row[i] = ch;
                }
                sb.AppendLine(new string(row));
            }
            File.WriteAllText(path, sb.ToString());
            // the heights too (1 m), for the hill shade
            var hs = new System.Text.StringBuilder(); for (int j = 0; j < N60; j += 4) { for (int i = 0; i < N60; i += 4) hs.Append(h60[Id60(i, j)].ToString("0.0", System.Globalization.CultureInfo.InvariantCulture)).Append(i + 4 < N60 ? " " : ""); hs.AppendLine(); }
            File.WriteAllText(path.Replace(".txt", "_heights.txt"), hs.ToString());
        }

        // walk a list of points; true = he got to the last one. metres and seconds walked; what held him
        static float walkM60, walkS60, upMax60; static Vector3 upAt60; static string held60 = ""; static int pinch60; static Vector3 pinchAt60;
        static IEnumerator Walk60(List<Vector3> pts, float maxS, System.Func<bool> extra = null)
        {
            var pl = T.Player.transform; float t0 = Time.time; var last = pl.position; walkM60 = 0f; held60 = ""; int st0 = stuck30, stAll = stuck30; var mb = pl.GetComponent<GE.Survival.Move.MoveBody>(); upMax60 = 0f; upAt60 = pl.position;
            bool Watch() { walkM60 += Flat(pl.position - last).magnitude; last = pl.position; if (mb && mb.SlopeDeg > upMax60 && GateInput.Down(Key.W)) { upMax60 = mb.SlopeDeg; upAt60 = pl.position; } if (stuck30 != st0) { st0 = stuck30; if (Flat(pl.position - pinchAt60).magnitude < 3f) pinch60++; } return extra != null && extra(); }
            bool ok = true;
            for (int k = 0; k < pts.Count && !Dead30; k++)
            {
                bool lastP = k == pts.Count - 1; var p = pts[k]; if (!lastP && Flat(p - pl.position).magnitude < 0.8f) continue;
                yield return GoF55(p, lastP ? 0.8f : 0.7f, Mathf.Max(5f, maxS - (Time.time - t0)), false, Watch);
                if (!go30Ok)
                {   // OFFICE-WAY-HOME rework (the Lead 12-26, a): three different words. "died at" = he died there (no STUCK line needed); "held at" = W held and not
                    // moving, with the STUCK lines counted; "not there in time" = no death and no STUCK line, the time ran out
                    ok = false; int sN = stuck30 - stAll; string where = $"({pl.position.x:0.0}, {pl.position.z:0.0}) going to ({p.x:0.0}, {p.z:0.0})";
                    string word = Dead30 ? $"died at {where}" : sN > 0 ? $"held at {where} after {sN} STUCK lines" : $"not there in time at {where} (no STUCK line)";
                    held60 = $"{word}: {(Dead30 ? "he died" : go30Why)}; touching {Touch42(pl, pl.GetComponent<CharacterController>())}; under him {Slope60(pl)}"; break;
                }
            }
            walkS60 = Time.time - t0; go30Ok = ok && !Dead30; if (Dead30 && held60 == "") held60 = $"died at ({pl.position.x:0.0}, {pl.position.z:0.0}): he died";
        }
        static string Slope60(Transform pl) { var mb = pl.GetComponent<GE.Survival.Move.MoveBody>(); return mb ? $"slope {mb.SlopeDeg:0.0} deg, ground kind {mb.Kind}, refused {mb.Refused}, hands {mb.Hands}" : "-"; }
        static string Warm60() => cb30 ? $"warmth {cb30.Warmth:0}, health {cb30.Health:0}" : "-";

        // he moves when W is held: the world settled (20 s after the load), then W for 0.8 s; if he does not move, a click (the game's first input) and again
        static IEnumerator Ready60(string why)
        {
            while (Time.timeSinceLevelLoad < 20f) yield return null;
            var pl = T.Player.transform; var cam = T.Camera;
            for (int k = 0; k < 6; k++)
            {
                var p0 = pl.position; GateInput.Hold(Key.W, true); yield return Seconds(0.8f); GateInput.Hold(Key.W, false); yield return Seconds(0.3f);
                float mv = Flat(pl.position - p0).magnitude;
                Say($"  ready ({why}), try {k + 1}: W held 0.8 s, he moved {mv:0.00} m; {State55()}");
                if (mv > 0.2f) yield break;
                yield return GateInput.Click(); yield return Seconds(1.0f);
            }
        }
        static IEnumerator Fresh60(string why)
        {
            int n = CrashWatchRestart.Count; Say($"  FRESH START ({why}): the game's own restart (CrashWatchRestart.Go, what Alt+R calls); the same seed");
            bool went = CrashWatchRestart.Go("office way-home: " + why); if (!went) Say("  the restart REFUSED (CrashWatchRestart.Go returned false)");
            { float t = Time.realtimeSinceStartup; while ((CrashWatchRestart.Count == n || CrashWatchRestart.Busy) && Time.realtimeSinceStartup - t < 120f) yield return null; }
            yield return Settle55(240f); GateInput.Begin(); yield return Seconds(1.0f); yield return GateInput.Click(); yield return Seconds(0.5f); yield return Ready60("after the restart");
        }
        static IEnumerator AfterDeath60()
        {
            Say($"  he died: the game's own restart follows; {State55()}");
            { float t = Time.realtimeSinceStartup; int n = CrashWatchRestart.Count; while (CrashWatchRestart.Count == n && Time.realtimeSinceStartup - t < 90f) yield return null; }
            yield return Settle55(240f); GateInput.Begin(); yield return Seconds(1.0f); yield return GateInput.Click(); yield return Seconds(0.5f); yield return Ready60("after the restart");
        }

        static IEnumerator Run60()
        {
            Application.logMessageReceived += Log55; notDone55.Clear(); stuck30 = 0; walked30 = 0f; runWay55 = false;
            yield return Up6(); yield return Settle55(240f);
            { float t = Time.time; while ((CrashWatchSleepers.Made.Count == 0 || !CrashWatchRig.I.AxeLaid) && Time.time - t < 120f) yield return null; }
            if (CrashWatchRig.I == null || T == null || cb30 == null) { Say("the world did not come up"); Done(2); yield break; }
            sayPre = "[FORCED: machines removed; warmth and health NOT held] "; if (Rw62) SetHold62(false); hold60T = 0f; UnityEditor.EditorApplication.update -= Hold60; UnityEditor.EditorApplication.update += Hold60;
            int seed = T.Seed; dir60 = Hull63on ? Path.GetFullPath(Path.Combine(Application.dataPath, $"../../reports/office/retest-5/{Game64}/hull/seed{seed}/")) : Path.GetFullPath(Path.Combine(Application.dataPath, Rw62 ? (Sample62 ? $"../../reports/office/way-home-1/rework/sample/seed{seed}/" : GridOnly62 ? $"../../reports/office/way-home-1/rework/grid_mended/seed{seed}/" : $"../../reports/office/way-home-1/rework/seed{seed}{(System.Environment.GetEnvironmentVariable("CW60_ONLY3") == "1" ? "_point3" : "")}/") : $"../../reports/office/way-home-1/seed{seed}/")); Directory.CreateDirectory(dir55 = dir60); shots55 = 0;
            if (Rw62) Say($"=== OFFICE-WAY-HOME-1 REWORK seed {seed}: scripted input events, NOT a hand play. The scan, the map and the 20:00 still WITHOUT the hold (FORCED: machines removed only); the lines {(Hold62on ? "WITH the hold: FORCED (machines removed, warmth and health held)" : "WITHOUT the hold (the switch CW62_HOLD=0)")} ===");
            else Say($"=== OFFICE-WAY-HOME-1 seed {seed}: scripted input events, NOT a hand play; FORCED: the machines removed, nothing else; his warmth and health are NOT held ===");
            GateInput.Begin(); yield return Seconds(1.0f); yield return GateInput.Click(); yield return Seconds(0.5f);
            Say($"  the start: the director's start line (SleeperStart's switches as the director's menu throws them; the rifle where the game lays it): {State55()}; the rifle forced in hand {CrashWatchPatrol.ProbeRifleInHand}, the patrol held by the probe {CrashWatchPatrol.ProbeHold}");
            var wake = T.Player.transform.position; yield return Ready60("the start");
            var r = CrashWatchRig.I; var pl = T.Player.transform; var hb = r.HullBodyAt;
            { var cc = pl.GetComponent<CharacterController>(); var mb = pl.GetComponent<GE.Survival.Move.MoveBody>(); Say($"  his body: the controller's step {(cc ? cc.stepOffset : -1f):0.00} m, radius {(cc ? cc.radius : -1f):0.00} m, slope limit {(cc ? cc.slopeLimit : -1f):0} deg; the walk cap {(mb && mb.Settings ? mb.Settings.slope.walkCapDeg : -1f):0} deg (the grid uses step 0.30 m, body 0.39 m, cap {Cap60:0} deg)"); }
            pinchAt60 = seed == 1 ? new Vector3(-23.2f, 0f, -151.6f) : NoseGap55(out _);
            Say($"  his hull place ({hb.x:0.0}, {hb.z:0.0}); the hull fire ({r.HullFireAt.x:0.0}, {r.HullFireAt.z:0.0}); he wakes at ({wake.x:0.0}, {wake.z:0.0}); the nose pinch counted at ({pinchAt60.x:0.0}, {pinchAt60.z:0.0}); {State55()}");
            var all = AllTrees56(out string how);
            Say($"  trees found: {all.Count}; with a live object {all.Count(t => t.Go)}; falling {all.Count(t => t.Falling)}; the five nearest his hull place: {string.Join("; ", all.OrderBy(t => Flat(t.At - hb).magnitude).Take(5).Select(t => $"({t.At.x:0.0}, {t.At.z:0.0}) {Flat(t.At - hb).magnitude:0} m '{t.Name}' live {(bool)t.Go} falling {t.Falling} in an axe list {AxeOf56(t) != null}"))}");
            var live = all.Where(t => t.Go && !t.Falling).OrderBy(t => Flat(t.At - hb).magnitude).ToList();
            Say($"  live trees (an object in the world, so he can fell them): {string.Join("; ", live.Select(t => $"({t.At.x:0.0}, {t.At.z:0.0}) {Flat(t.At - hb).magnitude:0} m '{t.Name}' {t.ButtCm:0} cm, axe list {AxeOf56(t) != null}"))}");
            var trees = (live.Count > 0 ? live : all.Where(t => !t.Falling && t.At != Vector3.zero).OrderBy(t => Flat(t.At - hb).magnitude).ToList());
            var tree = trees.Count > 0 ? trees[0].At : hb; Say($"  trees: {how}; the nearest standing tree ({tree.x:0.0}, {tree.z:0.0}), {Flat(tree - hb).magnitude:0} m from his hull place");
            var camp = all.Where(t => !t.Falling).Select(t => t).Where(t => Mathf.Abs(t.At.x - hb.x) < 100f && Mathf.Abs(t.At.z - hb.z) < 100f).Select(t => t.At).ToList(); var campLive = live.Select(t => t.At).ToList();
            Say($"  standing trees in the map square (100 m each way): {camp.Count}");

            // ===== 1. the scan =====
            yield return Scan60(r, hb);
            if (home60 < 0) { Say("  NO home cell: his hull place has no open cell within 1.5 m; nothing walked"); Done(2); yield break; }
            if (Hull63on) { dir55 = dir60; Directory.CreateDirectory(dir55); File.WriteAllText(dir55 + "stills.txt", ""); shots55 = 0; Say($"=== OFFICE-RETEST-5 H{(seed == 7 ? " and I" : "")} seed {seed}, game {Game64}: the hull round and the mouth; FORCED: machines removed, warmth and health held ==="); yield return Hull63(r, hb); Say($"RESULT cw63 hull seed {seed}: done"); Done(0); yield break; }

            // the lines by the grid
            var plan = new List<(string name, List<int> outP, bool same, int blockK, List<int> homeP, float outM, float homeM, string note)>();
            for (int d = 0; d < 8; d++)
            {
                var dir = new Vector3(DI60[d], 0f, DJ60[d]).normalized; var target = hb + dir * 60f; int e = Near60(target, dOut60, 3f); string note = "";
                if (e < 0)
                {   // no cell within 3 m he can get to: the furthest he can get along the line (within 3 m of it)
                    float bestP = -1f; for (int c = 0; c < h60.Length; c++) { if (float.IsInfinity(dOut60[c])) continue; var v = Flat(W60(c) - hb); float along = Vector3.Dot(v, dir); if (along > 60f || (v - dir * along).magnitude > 3f) continue; if (along > bestP) { bestP = along; e = c; } }
                    note = $"no cell within 3 m of the 60 m point can be reached by the grid; the furthest along the line: {bestP:0.0} m";
                }
                if (e < 0) { plan.Add((Dir60[d], null, false, -1, null, 0f, 0f, "nothing reachable along the line")); continue; }
                var outP = PathOut60(e, pOut60); var back = new List<int>(outP); back.Reverse(); int bk = Blocked60(back);
                var homeP = float.IsInfinity(dHome60[e]) ? null : PathHome60(e, nHome60);
                plan.Add((Dir60[d], outP, bk < 0, bk, homeP, Len60(outP), homeP != null ? dHome60[e] : -1f, note));
                var ew = W60(e); var bw = bk >= 0 ? W60(back[bk]) : Vector3.zero;
                Say($"  1 GRID {Dir60[d]}: the 60 m point ({target.x:0.0}, {target.z:0.0}); the end cell ({ew.x:0.0}, {ew.z:0.0}), {Flat(ew - hb).magnitude:0.0} m from home{(note != "" ? "; " + note : "")}; the way out {Len60(outP):0.0} m; back the same way: {(bk < 0 ? "YES" : $"NO, refused at ({bw.x:0.0}, {bw.z:0.0}): {Why60(back[bk - 1], back[bk])}")}; the shortest way home {(homeP != null ? $"{dHome60[e]:0.0} m" : "NONE (no way home under the cap)")}");
            }

            if (GridOnly62)
            {
                var gl = new List<(string, List<Vector3>)>();
                foreach (var p in plan) { if (p.outP == null) continue; gl.Add(($"{p.name}_out", Points60(p.outP, 4))); if (!p.same && p.homeP != null) gl.Add(($"{p.name}_home", Points60(p.homeP, 4))); Say($"  GRID ONLY {p.name}: the way home by the grid: {(p.same ? Steepest62(Enumerable.Reverse(p.outP).ToList()) : Steepest62(p.homeP))}"); }
                if (Sample62) { SetHold62(true); yield return BackOut62(seed); if (seed == 1) yield return FaceRows62(); }
                else if (seed == 1) { SetHold62(true); yield return FaceRows62(); }
                Map60(dir60 + $"map_seed{seed}.txt", hb, wake, tree, gl, camp.Concat(campLive.Where(l => !camp.Any(c => (c - l).sqrMagnitude < 0.01f))).ToList(), campLive);
                Say($"RESULT cw60 grid only seed {seed} (step rule {(StepMend62 ? "MENDED: the game's slope reading only" : "old")}): done"); Done(0); yield break;
            }
            bool only3 = System.Environment.GetEnvironmentVariable("CW60_ONLY3") == "1";
            if (only3) Say("  ONLY POINT 3 in this run (CW60_ONLY3=1): the still and the 8 lines are in the run before");
            // ===== 4. the still: a fresh start (the clock at 20:00), then to below the face on the tree line =====
            if (!only3)
            {
                var dir = Flat(hb - tree); float L = dir.magnitude; dir /= Mathf.Max(0.01f, L); int faceC = -1; string rule;
                int dd = Dir8v(dir);
                for (float s = 0f; s < L; s += C60) { int c = Cell60(tree + dir * s); if (c < 0 || k60[c] != 0) continue; if (Steep60(c % N60, c / N60, dd) >= Cap60) { faceC = c; break; } }
                if (faceC >= 0) rule = $"the straight line from the nearest tree ({tree.x:0.0}, {tree.z:0.0}) to his hull place first meets a face of {Cap60:0} deg or more (going home) at ({W60(faceC).x:0.0}, {W60(faceC).z:0.0}), {Steep60(faceC % N60, faceC / N60, dd):0} deg";
                else
                {   // no face on that line: the steepest face cell within 60 m of home that he can get down to
                    float worst = 0f; for (int c = 0; c < h60.Length; c++) { if (k60[c] != 0 || float.IsInfinity(dOut60[c]) || Flat(W60(c) - hb).magnitude > 60f) continue; int i = c % N60, j = c / N60; for (int q = 0; q < 8; q++) { float s = Steep60(i, j, q); if (s > worst) { worst = s; faceC = c; } } }
                    rule = $"NO face on the straight line from the nearest tree ({tree.x:0.0}, {tree.z:0.0}) to his hull place; the still is at the worst place instead: the steepest face within 60 m of home he can get to, {worst:0} deg at ({(faceC >= 0 ? W60(faceC).x : 0f):0.0}, {(faceC >= 0 ? W60(faceC).z : 0f):0.0})";
                }
                Say($"  4 STILL RULE: {rule}");
                if (faceC >= 0)
                {
                    // stand 2 m before it on the tree side (an open cell he can reach), looking home
                    var foot = W60(faceC) - dir * 2f;
                    Out60(Near60(pl.position, null, 1.5f), out var dW, out var pW); int sc = Near60(foot, dW, 3f);
                    if (sc < 0) Say("  4: no open cell within 3 m of the still place that he can walk to from where he wakes");
                    else
                    {
                        Say($"  4: from where he wakes to the still place ({W60(sc).x:0.0}, {W60(sc).z:0.0}) by the grid, {dW[sc]:0} m; {State55()}");
                        yield return Walk60(Points60(PathOut60(sc, pW)), 150f);
                        var cam = T.Camera; var look = W60(faceC) + dir * 4f; look.y = H60((faceC % N60) + Mathf.RoundToInt(dir.x * 16), (faceC / N60) + Mathf.RoundToInt(dir.z * 16)) + 1.0f;
                        yield return GateInput.LookAt(cam, look, 1.0f, 200); yield return Seconds(0.5f);
                        stillAt60 = T.Player.transform.position;
                        if (Rw62) { var c20 = O.DaySettings.clock; O.Clock.Set(CrashWatchRig.HourToT(c20, 20f)); yield return Seconds(1.5f); yield return GateInput.LookAt(cam, look, 1.0f, 200); yield return Seconds(0.5f); Say($"  4 FORCED for the still only: the clock set back to 20:00 (it read later after the walk there); the hold is OFF; {State55()}"); Sky62(cam.Cam); }
                        yield return Snap55("still_below_face", $"4: below the face, looking home toward his hull place; {rule}; the walk there {(go30Ok ? "arrived" : "NOT arrived: " + held60)}, {walkM60:0} m in {walkS60:0} s after the fresh start at 20:00; {State55()}");
                    }
                }
            }

            if (Rw62 && Hold62on) SetHold62(true);
            // ===== 2 (the walks): each line from his hull place =====
            var walked = new List<(string, List<Vector3>)>();
            for (int d = 0; d < (only3 ? 0 : 8); d++)
            {
                var pln = plan[d]; if (pln.outP == null) { Say($"  2 LINE {pln.name}: nothing reachable; not walked"); continue; }
                for (int tryN = 1; tryN <= 2; tryN++)
                {
                    if (Dead30) yield return AfterDeath60();
                    else yield return Fresh60($"line {pln.name}, try {tryN}: every try from the same start (warmth 100, the hull fire as the game lays it)");
                    pl = T.Player.transform; r = CrashWatchRig.I;
                    // to his hull place, by the grid's way home, then warm by the game's own fire
                    if (Flat(pl.position - hb).magnitude > 1.5f)
                    {
                        int c = Near60(pl.position, dHome60, 2f);
                        if (c >= 0) { yield return Walk60(Points60(PathHome60(c, nHome60)), 240f); Say($"  2 LINE {pln.name} (try {tryN}): to his hull place first: {(go30Ok ? "there" : "NOT there: " + held60)}, {walkM60:0} m in {walkS60:0} s; {Warm60()}"); }
                        else { yield return Way55(hb, 0.8f, 180f); Say($"  2 LINE {pln.name} (try {tryN}): to his hull place first (the game's way, not on the grid): {(go30Ok ? "there" : "NOT there")}; {Warm60()}"); }
                        if (Dead30) continue;
                    }
                    { float w0 = cb30.Warmth, t = Time.time; while (!Dead30 && cb30.Warmth < 95f && Time.time - t < 30f) yield return null; Say($"  2 LINE {pln.name} (try {tryN}): at his hull place by the fire {Time.time - t:0} s: warmth {w0:0} to {cb30.Warmth:0}; {FireSafe59(r)}"); }
                    if (Dead30) continue;
                    // out
                    var start = pl.position; yield return Walk60(Points60(pln.outP), 150f); bool outOk = go30Ok; float outM = walkM60, outS = walkS60; string outHeld = held60;
                    var outEnd = pl.position; var track = new List<Vector3> { start, outEnd };
                    Say($"  2 LINE {pln.name} (try {tryN}) OUT: {(outOk ? "there" : "NOT there: " + outHeld)}; got {Flat(outEnd - hb).magnitude:0.0} m from home (the end cell {Flat(W60(pln.outP[pln.outP.Count - 1]) - hb).magnitude:0.0} m); walked {outM:0.0} m in {outS:0} s ({(outS > 0 ? outM / outS : 0f):0.00} m/s); {Warm60()}");
                    if (Dead30) { Say($"  2 LINE {pln.name} (try {tryN}): DIED going out; a test limit, not a finding"); continue; }
                    // back: the same way first; if the grid refuses it or he is held, the grid's way home from where he stands
                    string how2; float backM = 0f, backS = 0f; bool home = false;
                    var back = new List<int>(pln.outP); back.Reverse(); int fromC = Near60(pl.position, null, 2f); int k0 = 0; if (fromC >= 0) { float bd = 1e9f; for (int k = 0; k < back.Count; k++) { float dd2 = Flat(W60(back[k]) - pl.position).magnitude; if (dd2 < bd) { bd = dd2; k0 = k; } } }
                    var backFrom = back.Skip(k0).ToList();
                    yield return Walk60(Points60(backFrom), pln.same ? 150f : 60f); backM += walkM60; backS += walkS60; home = go30Ok; float bu = upMax60; var ba = upAt60;
                    how2 = home ? "the same way" : $"the same way: {held60}";
                    if (!home && !Dead30)
                    {
                        int c = Near60(pl.position, dHome60, 2f);
                        if (c < 0) how2 += "; NO way home on the grid from there";
                        else
                        {
                            var hp = PathHome60(c, nHome60); float gm = dHome60[c];
                            yield return Walk60(Points60(hp), 360f); backM += walkM60; backS += walkS60; home = go30Ok; if (upMax60 > bu) { bu = upMax60; ba = upAt60; }
                            how2 += $"; then the grid's detour from ({W60(c).x:0.0}, {W60(c).z:0.0}): {gm:0.0} m by the grid, walked {walkM60:0.0} m in {walkS60:0} s, {(home ? "home" : "NOT home: " + held60)}";
                            walked.Add(($"{pln.name}_detour", Points60(hp, 4)));
                        }
                    }
                    float v = outS > 1f ? outM / outS : 1.5f;
                    if (Rw62) { Say($"  2 LINE {pln.name} (try {tryN}) STEEPEST on the way home walked: by his walk {bu:0.0} deg (MoveBody's reading, W held, at ({ba.x:0.0}, {ba.z:0.0})){Cap62(bu)}; the grid, back the same way: {Steepest62(back)}; the grid's own way home: {(pln.homeP != null ? Steepest62(pln.homeP) : "none")}"); }
                    Say($"  2 LINE {pln.name} (try {tryN}) BACK: {(home ? "HOME" : "NOT home")}; {how2}; walked {backM:0.0} m in {backS:0} s; the grid: back the same way {(pln.same ? "YES" : "NO")}, {(pln.same ? pln.outM : pln.homeM):0.0} m, {(pln.same ? pln.outM : pln.homeM) / v:0} s at his speed going out ({v:0.00} m/s); {Warm60()}");
                    if (Dead30) { Say($"  2 LINE {pln.name} (try {tryN}): DIED on the way; a test limit, not a finding{(tryN == 1 ? "; again from a fresh start" : "")}"); continue; }
                    walked.Add(($"{pln.name}_out", Points60(pln.outP, 4)));
                    break;
                }
            }
            Say($"  nose pinch stops (held within 3 m of ({pinchAt60.x:0.0}, {pinchAt60.z:0.0})): {pinch60}");
            if (Rw62 && seed == 1 && !only3) yield return Extras62(plan.Select(q => (q.name, q.outP, q.homeP)).ToList(), hb);
            if (seed == 1) yield return Point3_60(trees);

            // the map file and the plan lines
            var lines = new List<(string, List<Vector3>)>();
            foreach (var p in plan) { if (p.outP == null) continue; lines.Add(($"{p.name}_out", Points60(p.outP, 4))); if (!p.same && p.homeP != null) lines.Add(($"{p.name}_home", Points60(p.homeP, 4))); }
            Map60(dir60 + $"map_seed{seed}.txt", hb, wake, tree, lines, camp.Concat(campLive.Where(l => !camp.Any(c => (c - l).sqrMagnitude < 0.01f))).ToList(), campLive);
            Say($"  the map file: map_seed{seed}.txt");
            Say($"RESULT cw60 seed {seed}: done; {CrashWatchRestart.Count} restarts");
            Done(0);
        }
        static int Dir8(int a, int b) { int di = b % N60 - a % N60, dj = b / N60 - a / N60; for (int q = 0; q < 8; q++) if (DI60[q] == di && DJ60[q] == dj) return q; return 0; }
        static int Dir8v(Vector3 v) { float ang = Mathf.Atan2(v.z, v.x) * Mathf.Rad2Deg; int q = Mathf.RoundToInt(ang / 45f); return ((q % 8) + 8) % 8; }
    }
}
