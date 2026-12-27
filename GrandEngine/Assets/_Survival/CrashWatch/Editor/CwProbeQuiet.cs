using System.Collections;
using System.Collections.Generic;
using GE.Survival.FireScene;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Profiling;

namespace GE.Survival.CrashWatch.EditorTools
{
    // ONE-WORLD-1, the Lead 12-27: the one quiet 15-minute load window on the play branch. -cw38 -cwQuiet15 [-cwQuietMin N]
    //   The sleeper world's own start; the first black is timed; then 15 real minutes of him walking a wide circle (W held, the view turning).
    //   Frame times by the real clock per minute and in all; memory at the start, every 5 minutes and at the end; exceptions counted.
    //   FORCED: warmth and health held (the window measures load, not the cold); 'the game has focus' as in the first-black gate.
    //   A measure, not a judge: red only for an exception or a world that does not come up.
    public static partial class CwProbe
    {
        static bool CwQuiet15 => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwQuiet15") >= 0;
        static int quietExc; static string quietFirstExc = "";
        static void QuietLog(string c, string st, LogType t) { if (t == LogType.Exception) { quietExc++; if (quietFirstExc.Length == 0) quietFirstExc = c; } }
        static string Mem15() => $"managed {System.GC.GetTotalMemory(false) / 1048576f:0} MB, Unity allocated {Profiler.GetTotalAllocatedMemoryLong() / 1048576f:0} MB, Unity reserved {Profiler.GetTotalReservedMemoryLong() / 1048576f:0} MB, graphics {Profiler.GetAllocatedMemoryForGraphicsDriver() / 1048576f:0} MB, process {System.Diagnostics.Process.GetCurrentProcess().WorkingSet64 / 1048576f:0} MB";
        static string Stat15(List<float> f)
        {
            if (f.Count == 0) return "no frames"; var s = new List<float>(f); s.Sort(); double sum = 0; int o33 = 0, o100 = 0, o500 = 0; foreach (var x in s) { sum += x; if (x > 0.0333f) o33++; if (x > 0.1f) o100++; if (x > 0.5f) o500++; }
            float P(float p) => s[Mathf.Clamp((int)(p * (s.Count - 1)), 0, s.Count - 1)] * 1000f;
            return $"{s.Count} frames, mean {sum / s.Count * 1000.0:0.0} ms ({s.Count / sum:0} a second), middle {P(0.5f):0.0}, 95% {P(0.95f):0.0}, 99% {P(0.99f):0.0}, longest {s[s.Count - 1] * 1000f:0} ms; over 33 ms {o33}, over 100 ms {o100}, over 500 ms {o500}";
        }
        static IEnumerator RunQuiet15()
        {
            int ix = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwQuietMin"); float mins = 15f; if (ix >= 0) float.TryParse(System.Environment.GetCommandLineArgs()[ix + 1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out mins);
            quietExc = 0; quietFirstExc = ""; Application.logMessageReceived += QuietLog; double e0 = UnityEditor.EditorApplication.timeSinceStartup;
            Say($"=== ONE-WORLD-1 the quiet load window (-cwQuiet15), seed {seed}: the sleeper world's own start, then {mins:0.#} real minutes of walking; batch {Application.isBatchMode}, {SystemInfo.graphicsDeviceName}, {Screen.width} x {Screen.height} ===");
            CrashWatchRestart.ProbeFocus = true; var L = CrashWatchRestart.Lifts; double tBlack = -1;
            { double w0 = UnityEditor.EditorApplication.timeSinceStartup; while (L.Count < 1 && UnityEditor.EditorApplication.timeSinceStartup - w0 < 600) { if (tBlack < 0 && Application.isPlaying && CrashWatchRestart.BlackUp) tBlack = UnityEditor.EditorApplication.timeSinceStartup; yield return null; } }
            double tLift = UnityEditor.EditorApplication.timeSinceStartup; bool up = L.Count >= 1 && T != null && T.Player;
            Say($"  the first black: up {(tBlack < 0 ? "never seen" : $"{tBlack - e0:0.0} s after the probe began")}, lifted {tLift - e0:0.0} s after the probe began{(tBlack >= 0 ? $" ({tLift - tBlack:0.0} s of black seen by the probe)" : "")}; the editor had run {tLift:0.0} s; the lift: {(L.Count > 0 ? L[0].When + ": " + L[0].Text : "NONE")}");
            if (!up) { Say($"RESULT cwQuiet15 seed {seed}: 1 FAILED (the world did not come up)"); Application.logMessageReceived -= QuietLog; CrashWatchRestart.ProbeFocus = false; Done(1); yield break; }
            var cb = Object.FindAnyObjectByType<ColdBody>(); if (cb) { cb.Hold = true; cb.Warmth = cb.Health = 100f; }
            Say("  FORCED: warmth and health held for the window; W held and the view turned 2 degrees a second (a wide circle); every 4th minute he stands still");
            yield return Seconds(2f); System.GC.Collect(); yield return null; Say($"  memory at the start of the window: {Mem15()}");
            var all = new List<float>(60000); var min = new List<float>(4000); In5.Begin(); double t0 = UnityEditor.EditorApplication.timeSinceStartup, tMin = t0, last = t0; int m = 0; float yaw = T.Camera ? T.Camera.Yaw : 0f; var at0 = T.Player.transform.position; var lastAt = at0; float walked = 0f; int exc0 = quietExc;
            while (UnityEditor.EditorApplication.timeSinceStartup - t0 < mins * 60.0)
            {
                double now = UnityEditor.EditorApplication.timeSinceStartup; float dt = (float)(now - last); last = now; all.Add(dt); min.Add(dt);
                bool stand = m % 4 == 3; if (cb) { cb.Warmth = cb.Health = 100f; }
                yaw += 2f * dt; if (T.Camera) { T.Camera.Yaw = yaw; T.Camera.Pitch = 12f; }
                In5.Hold(Key.W, !stand); In5.Tick();
                var p = T.Player.transform.position; walked += Flat(p - lastAt).magnitude; lastAt = p;
                if (now - tMin >= 60.0)
                {
                    m++; Say($"  minute {m}{(stand ? " (standing)" : "")}: {Stat15(min)}; walked {walked:0} m in all, {Flat(p - at0).magnitude:0} m from the start; the clock {O.Clock.Face}; exceptions so far {quietExc}");
                    if (m % 5 == 0) Say($"  memory after {m} minutes: {Mem15()}");
                    min.Clear(); tMin = now;
                }
                yield return null;
            }
            In5.Hold(Key.W, false); In5.Tick(); yield return null; In5.End();
            Say($"  the whole window: {Stat15(all)}");
            Say($"  memory at the end of the window, before a collect: {Mem15()}"); System.GC.Collect(); yield return null; Say($"  memory at the end of the window, after a collect: {Mem15()}");
            Say($"  exceptions: {quietExc} in the run, {quietExc - exc0} of them in the window{(quietFirstExc.Length > 0 ? "; the first: " + quietFirstExc : "")}; he is {(cb && cb.Dying ? "DEAD" : "alive")}");
            Application.logMessageReceived -= QuietLog; CrashWatchRestart.ProbeFocus = false;
            Say($"RESULT cwQuiet15 seed {seed}: {(quietExc == 0 ? "PASS" : quietExc + " FAILED (exceptions)")}"); Done(quietExc == 0 ? 0 : 1);
        }
    }
}
