using System.Collections;
using GE.Survival.Core;
using GE.Survival.FireScene;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.CrashWatch.EditorTools
{
    // -cw44 : an office test, not a gate (the Lead, 12-25): die and Alt+R THREE times in one Play, on one seed.
    // Each round uses Coder 3's cw36 parts as they are (Read36, Same36, AltR36, Settle36), the same FORCED set as cw36
    // (moved, the clock turned, warmth cut, killed by a call), plus 3 s of W so he leaves footprints. After each restart it adds:
    // the pressed snow (footprints), errors or exceptions since the key, the restart's time, and memory and object counts (a leak).
    public static partial class CwProbe
    {
        static bool Cw44 => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cw44") >= 0;
        static int errs44; static string firstErr44 = "";
        static void Log44(string m, string st, LogType t)
        {
            if (t != LogType.Exception && t != LogType.Error && t != LogType.Assert) return;
            if (m.Contains("UIElements") || m.Contains("UIR.")) return;   // the editor's own render lines, not counted
            errs44++; if (firstErr44.Length == 0) firstErr44 = m.Length > 220 ? m.Substring(0, 220) : m;
        }
        static string Prints44(out int pressed)
        {
            var sp = Object.FindAnyObjectByType<SnowPrints>(); pressed = sp ? sp.PressedPoints : -1;
            return sp ? $"pressed snow points {sp.PressedPoints}, hidden {sp.HiddenPoints}, print tiles {sp.Tiles}" : "no SnowPrints";
        }
        static string Mem44()
        {
            long mono = System.GC.GetTotalMemory(true) / (1024 * 1024);
            long alloc = UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong() / (1024 * 1024);
            long res = UnityEngine.Profiling.Profiler.GetTotalReservedMemoryLong() / (1024 * 1024);
            int go = Resources.FindObjectsOfTypeAll<GameObject>().Length, me = Resources.FindObjectsOfTypeAll<Mesh>().Length, tx = Resources.FindObjectsOfTypeAll<Texture>().Length, ma = Resources.FindObjectsOfTypeAll<Material>().Length;
            int scene = Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length;
            return $"managed {mono} MB, Unity allocated {alloc} MB (reserved {res} MB); objects in the scene {scene}; loaded: {go} GameObjects, {me} meshes, {tx} textures, {ma} materials";
        }
        static IEnumerator Run44()
        {
            Application.logMessageReceived += Log44;
            fails36 = 0; yield return Settle36(); var r = CrashWatchRig.I;
            if (T == null || r == null || !r.CrashLaid) { Say("the crash world did not come up"); Done(2); yield break; }
            In5.Begin();
            Say($"=== OFFICE-RESTART-44 seed {T.Seed}: die and Alt+R three times in one Play (build 69ea87f19 + office test). FORCED as in Coder 3's cw36: he is moved, the clock turned, his warmth cut and he is killed by a call; plus 3 s of W for footprints. Alt+R goes through the input system ===");
            var f0 = Read36(); Say("  the first start: " + f0.Line);
            Say($"  the first start: {Prints44(out int p0)}"); Say($"  the first start: {Mem44()}");
            for (int k = 1; k <= 3; k++)
            {
                r = CrashWatchRig.I; var cb = Object.FindAnyObjectByType<ColdBody>();
                var far = r.SpawnAt + Flat(r.SpawnAt - r.HullBodyAt).normalized * 25f; far.y = r.GroundY(far.x, far.z);
                T.Player.Teleport(far + Vector3.up * 0.3f, T.Player.Yaw); O.Clock.Set(O.Clock.T + 240f); cb.Warmth = 35f; cb.Health = 60f;
                In5.Hold(Key.W, true); { float t = Time.time; while (Time.time - t < 3f) { In5.Tick(); yield return null; } } In5.Hold(Key.W, false); In5.Tick(); yield return null;
                var fd = Read36(); Say($"  round {k}, FORCED, before the death: {fd.Line}; {Prints44(out int pd)}");
                cb = Object.FindAnyObjectByType<ColdBody>(); cb.Kill("FORCED: killed by the office test");
                { double t = EditorApplication.timeSinceStartup; while (!CrashWatchDeath.Stopped && EditorApplication.timeSinceStartup - t < 20.0) yield return null; }
                Ck36(CrashWatchDeath.Stopped, $"round {k}: the world stops after the death (\"{CrashWatchDeath.Line}\")");
                yield return Real36(1.5f);
                int n0 = CrashWatchRestart.Count, e0 = errs44; double a0 = EditorApplication.timeSinceStartup;
                yield return AltR36();
                { double t = EditorApplication.timeSinceStartup; while ((CrashWatchRestart.Count == n0 || CrashWatchRestart.Busy) && EditorApplication.timeSinceStartup - t < 180.0) yield return null; }
                bool came = CrashWatchRestart.Count == n0 + 1;
                Ck36(came, $"round {k}: Alt+R loads the scene again ({CrashWatchRestart.Count - n0} restart; the restart's own time {CrashWatchRestart.LastTookS:0.0} s; why: {CrashWatchRestart.LastWhy})");
                if (!came) break;
                yield return Settle36(); r = CrashWatchRig.I;
                if (T == null || r == null || !r.CrashLaid) { Ck36(false, $"round {k}: the crash world came up again"); break; }
                Say($"  round {k}: from the key to the world settled {EditorApplication.timeSinceStartup - a0:0.0} real seconds (the restart itself {CrashWatchRestart.LastTookS:0.0} s; Coder 3: 12 to 13 s)");
                var f1 = Read36(); Say($"  round {k}, after the restart: " + f1.Line); Same36(f0, f1, $"round {k}");
                Prints44(out int p1); Ck36(p1 <= p0, $"round {k}: no old footprints: {Prints44(out _)} (the first start had {p0} pressed points, before this death {pd})");
                Ck36(errs44 == e0, $"round {k}: no error or exception since the key ({errs44 - e0}{(errs44 > e0 ? "; the first: " + firstErr44 : "")})");
                Say($"  round {k}, after the restart: {Mem44()}");
            }
            In5.End(); Application.logMessageReceived -= Log44;
            Say($"RESULT cw44 seed {T.Seed}: {(fails36 == 0 ? "PASS" : fails36 + " FAILED")}; {CrashWatchRestart.Count} restarts in this Play; errors in all {errs44}");
            Done(fails36 == 0 ? 0 : 1);
        }
    }
}
