using System.Collections;
using GE.Survival.Core;
using GE.Survival.FireScene;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.CrashWatch.EditorTools
{
    // -cw54 : an office test, not a gate (the Lead, 12-25): die THREE times in one Play, on one seed, and press NO key:
    // on 044c93a59 the restart comes by itself (Coder 3's Die36 waits for it and checks it).
    // Each round uses Coder 3's cw36 parts as they are (Read36, Same36, Die36, Settle36), the same FORCED set as cw36
    // (moved, the clock turned, warmth cut, killed by a call), plus 3 s of W so he leaves footprints. After each restart it adds:
    // the pressed snow (footprints), errors or exceptions since the key, the restart's time, and memory and object counts (a leak).
    public static partial class CwProbe
    {
        static bool Cw54 => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cw54") >= 0;
        static int errs54; static string firstErr54 = "";
        static void Log54(string m, string st, LogType t)
        {
            if (t != LogType.Exception && t != LogType.Error && t != LogType.Assert) return;
            if (m.Contains("UIElements") || m.Contains("UIR.")) return;   // the editor's own render lines, not counted
            errs54++; if (firstErr54.Length == 0) firstErr54 = m.Length > 220 ? m.Substring(0, 220) : m;
        }
        static string Prints54(out int pressed)
        {
            var sp = Object.FindAnyObjectByType<SnowPrints>(); pressed = sp ? sp.PressedPoints : -1;
            return sp ? $"pressed snow points {sp.PressedPoints}, hidden {sp.HiddenPoints}, print tiles {sp.Tiles}" : "no SnowPrints";
        }
        static string Mem54()
        {
            long mono = System.GC.GetTotalMemory(true) / (1024 * 1024);
            long alloc = UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong() / (1024 * 1024);
            long res = UnityEngine.Profiling.Profiler.GetTotalReservedMemoryLong() / (1024 * 1024);
            int go = Resources.FindObjectsOfTypeAll<GameObject>().Length, me = Resources.FindObjectsOfTypeAll<Mesh>().Length, tx = Resources.FindObjectsOfTypeAll<Texture>().Length, ma = Resources.FindObjectsOfTypeAll<Material>().Length;
            int scene = Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length;
            return $"managed {mono} MB, Unity allocated {alloc} MB (reserved {res} MB); objects in the scene {scene}; loaded: {go} GameObjects, {me} meshes, {tx} textures, {ma} materials";
        }
        static System.Collections.Generic.Dictionary<string, int> Names54()
        {
            var d = new System.Collections.Generic.Dictionary<string, int>();
            foreach (var t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None)) { var n = System.Text.RegularExpressions.Regex.Replace(t.name, @"[0-9]+", "#"); d.TryGetValue(n, out int c); d[n] = c + 1; }
            return d;
        }
        static string Diff54(System.Collections.Generic.Dictionary<string, int> a, System.Collections.Generic.Dictionary<string, int> b)
        {
            var l = new System.Collections.Generic.List<(string, int)>();
            foreach (var kv in b) { a.TryGetValue(kv.Key, out int c); if (kv.Value != c) l.Add((kv.Key, kv.Value - c)); }
            foreach (var kv in a) if (!b.ContainsKey(kv.Key)) l.Add((kv.Key, -kv.Value));
            l.Sort((x, y) => Mathf.Abs(y.Item2).CompareTo(Mathf.Abs(x.Item2)));
            var sb = new System.Text.StringBuilder(); int tot = 0; foreach (var x in l) tot += x.Item2;
            for (int i = 0; i < Mathf.Min(12, l.Count); i++) sb.Append($"{(i > 0 ? ", " : "")}{l[i].Item1} {l[i].Item2:+0;-0}");
            return $"{tot:+0;-0} in all, {l.Count} names changed: {sb}";
        }
        static string Maze54(CrashWatchRig r) => $"MazeRemoved {(r ? r.MazeRemoved : -1)}, ProbeKeepMaze {CrashWatchRig.ProbeKeepMaze}, startMazeOff {(r && r.S ? r.S.startMazeOff : false)}";
        static IEnumerator Run54()
        {
            Application.logMessageReceived += Log54;
            fails36 = 0; yield return Settle36(); var r = CrashWatchRig.I;
            if (T == null || r == null || !r.CrashLaid) { Say("the crash world did not come up"); Done(2); yield break; }
            In5.Begin();
            Say($"=== OFFICE-RESTART-54 (our cw44, renamed cw54) seed {T.Seed}: die three times in one Play and press NO key (office test). FORCED as in Coder 3's cw36: he is moved, the clock turned, his warmth cut and he is killed by a call; plus 3 s of W for footprints ===");
            var f0 = Read36(); first36 = f0; var nm0 = Names54(); Say("  the first start: " + f0.Line); Say($"  the first start: the maze {f0.Maze} boulders at {Time.timeSinceLevelLoad:0.0} s after the load; {Maze54(r)}");
            while (Time.timeSinceLevelLoad < 15f) yield return null; Say($"  the first start, again at {Time.timeSinceLevelLoad:0.0} s: the maze {Read36().Maze} boulders; {Maze54(CrashWatchRig.I)}");
            Say($"  the first start: {Prints54(out int p0)}"); Say($"  the first start: {Mem54()}");
            for (int k = 1; k <= 3; k++)
            {
                r = CrashWatchRig.I; var cb = Object.FindAnyObjectByType<ColdBody>();
                var far = r.SpawnAt + Flat(r.SpawnAt - r.HullBodyAt).normalized * 25f; far.y = r.GroundY(far.x, far.z);
                T.Player.Teleport(far + Vector3.up * 0.3f, T.Player.Yaw); O.Clock.Set(O.Clock.T + 240f); cb.Warmth = 35f; cb.Health = 60f;
                In5.Hold(Key.W, true); { float t = Time.time; while (Time.time - t < 3f) { In5.Tick(); yield return null; } } In5.Hold(Key.W, false); In5.Tick(); yield return null;
                Prints54(out int pd); int n0 = CrashWatchRestart.Count, e0 = errs54;
                yield return Die36($"round {k}");
                if (CrashWatchRestart.Count != n0 + 1) break; r = CrashWatchRig.I;
                Say($"  round {k}: the maze {Read36().Maze} boulders at {Time.timeSinceLevelLoad:0.0} s after the load; {Maze54(r)}");
                while (Time.timeSinceLevelLoad < 15f) yield return null; Say($"  round {k}, again at {Time.timeSinceLevelLoad:0.0} s: the maze {Read36().Maze} boulders; {Maze54(CrashWatchRig.I)}");
                Say($"  round {k}: the scene's objects against the first start: {Diff54(nm0, Names54())}");
                Prints54(out int p1); Ck36(p1 <= p0, $"round {k}: no old footprints: {Prints54(out _)} (the first start had {p0} pressed points, {pd} before this death)");
                Ck36(errs54 == e0, $"round {k}: no error or exception since the death ({errs54 - e0}{(errs54 > e0 ? "; the first: " + firstErr54 : "")})");
                Say($"  round {k}, after the restart: {Mem54()}");
            }
            In5.End(); Application.logMessageReceived -= Log54;
            Say($"RESULT cw54 seed {T.Seed}: {(fails36 == 0 ? "PASS" : fails36 + " FAILED")}; {CrashWatchRestart.Count} restarts in this Play; errors in all {errs54}");
            Done(fails36 == 0 ? 0 : 1);
        }
    }
}
