using System;
using System.Collections.Generic;
using UnityEditor;

namespace GE.Survival.FireScene.EditorTools
{
    // LOOK-D (12-13): the look block's tools in ONE Unity start: the streak pair, the day grey strip (+ the head light and the
    // tool bar), the snow ladder with its cost table. Each writes its own folder under reports/playtest/2026-12-13_*. Exit 1 if any failed.
    public static class Night1LookAll
    {
        static readonly Queue<(string name, Action run, Func<bool> busy, Func<bool> ok)> queue = new Queue<(string, Action, Func<bool>, Func<bool>)>();
        static (string name, Action run, Func<bool> busy, Func<bool> ok) cur; static bool started; static int failed; static double idleAt;
        [MenuItem("Survival/LOOK-D all (pair, grey + lamp, ladder)")] public static void Run() => Begin(false);
        public static void RunAndQuit() => Begin(true);
        static bool quit;
        static void Begin(bool q)
        {
            quit = q; failed = 0; queue.Clear(); started = false;
            queue.Enqueue(("pair cold1", () => { Night1StreakPair.ColdOverride = true; Night1StreakPair.Run(); }, () => Night1StreakPair.Busy, () => Night1StreakPair.Ok));
            queue.Enqueue(("pair night1", () => { Night1StreakPair.ColdOverride = false; Night1StreakPair.Run(); }, () => Night1StreakPair.Busy, () => Night1StreakPair.Ok));
            queue.Enqueue(("grey", Night1GreyStrip.Run, () => Night1GreyStrip.Busy, () => Night1GreyStrip.Ok));
            queue.Enqueue(("ladder", Night1Ladder.Run, () => Night1Ladder.Busy, () => Night1Ladder.Ok));
            EditorApplication.update += Tick;
        }
        static void Tick()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) { idleAt = EditorApplication.timeSinceStartup; return; }
            if (started && cur.busy()) return;
            if (EditorApplication.timeSinceStartup - idleAt < 1.0) return; // let play mode settle out
            if (started) { bool ok = cur.ok(); if (!ok) failed++; UnityEngine.Debug.Log($"LOOK-D {cur.name}: {(ok ? "PASS" : "FAIL")}"); }
            if (queue.Count == 0) { EditorApplication.update -= Tick; UnityEngine.Debug.Log($"LOOK-D all done, failed {failed}"); if (quit) EditorApplication.Exit(failed > 0 ? 1 : 0); return; }
            cur = queue.Dequeue(); started = true; cur.run();
        }
    }
}
