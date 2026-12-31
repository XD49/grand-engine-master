using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.CrashWatch;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.One;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Hud.EditorTools
{
    // SWITCH-READ-1 (Office Coder, 31 Dec): every switch reads as the director's GrandEngine/my-switches.csv says once the scene is up, and again after a restart.
    // A switch on a static is set before the scene (SheetRows.EarlyStatics); a class that clears its own static on the same load step could undo it.
    // One line per switch: its value, and what the file says (no row: the default). No file: every switch at its default, as today.
    public static partial class HudGate
    {
        public static void SwitchesRead()
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            System.Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            mostS = 1200;
            Begin("switches_read.txt", RunSwitchesRead());
        }

        static IEnumerator RunSwitchesRead()
        {
            string f = SheetRows.MinePath(); bool has = File.Exists(f);
            var rows = has ? SheetRows.ParseMine(File.ReadAllText(f), new HashSet<string>(SheetRows.Switches), new List<string>()) : new Dictionary<string, float>();
            var defaults = new Dictionary<string, float>(); foreach (var h in SheetRows.switches) defaults[h.Name] = SwitchNow(h) ?? -1f; // before Play: what the code gives
            Log($"=== SWITCH-READ-1: {(has ? $"{f}: {rows.Count} rows" : "no switch file")}; {SheetRows.switches.Count} switches");
            yield return Play(true);
            if (errors.Count > 0) { Log($"   --   {errors.Count} error(s) before the play began, not counted: {errors[0]}"); errors.Clear(); }
            for (int round = 0; round < 2; round++)
            {
                double to = UnityEditor.EditorApplication.timeSinceStartup + 400;
                while (!(Object.FindAnyObjectByType<OneRig>() is OneRig o && o.Ready && CrashWatchRig.I && WorldPlayer.I) || CrashWatchRestart.BlackUp)
                { if (UnityEditor.EditorApplication.timeSinceStartup > to) { Say(false, "the scene came up"); yield break; } yield return null; }
                yield return Wait(2);
                string when = round == 0 ? "first start" : $"after restart {CrashWatchRestart.Count}";
                int bad = 0;
                foreach (var h in SheetRows.switches)
                {
                    float? now = SwitchNow(h); bool inFile = rows.TryGetValue(h.Name, out var want);
                    if (!now.HasValue) { Log($"   --   SWITCH {h.Name}: none live in the scene ({when})"); continue; }
                    bool ok = inFile ? now.Value == want : true;
                    if (!ok) bad++;
                    Log($"   {(ok ? "ok  " : "FAIL")} SWITCH {h.Name} = {(now.Value > 0.5f ? 1 : 0)} ({when}); the file: {(inFile ? (want > 0.5f ? "1" : "0") : "no row")}{(h.On == typeof(SheetRows.StaticSwitch) ? ", static" : "")}");
                    if (!ok) fails.Add($"{h.Name} reads {(now.Value > 0.5f ? 1 : 0)} {when}, the file says {(want > 0.5f ? 1 : 0)}");
                }
                if (!has) foreach (var h in SheetRows.switches) if (h.On == typeof(SheetRows.StaticSwitch) && SwitchNow(h) is float v && defaults[h.Name] >= 0f && v != defaults[h.Name]) Say(false, $"no file: {h.Name} reads {v} {when}, its default is {defaults[h.Name]}");
                Log($"   --   {when}: {bad} switch(es) not as the file says");
                if (round == 1) break;
                int rs0 = CrashWatchRestart.Count; Say(CrashWatchRestart.Go("SWITCH-READ-1"), "a restart is started");
                double t1 = UnityEditor.EditorApplication.timeSinceStartup + 300;
                while ((CrashWatchRestart.Count == rs0 || CrashWatchRestart.Busy) && UnityEditor.EditorApplication.timeSinceStartup < t1) yield return null;
                Say(CrashWatchRestart.Count == rs0 + 1, "the restart ran");
            }
            yield return Play(false);
        }

        static float? SwitchNow(SheetRows.Home h)
        {
            if (h.On == typeof(SheetRows.StaticSwitch)) return h.Get(SheetRows.StaticSwitch.One);
            var o = SheetRows.Live(h.On).FirstOrDefault(); return o == null ? (float?)null : h.Get(o);
        }
    }
}
