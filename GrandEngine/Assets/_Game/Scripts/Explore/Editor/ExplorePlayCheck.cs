using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GrandEngine.Explore
{
    // EXP-8 part E: does the bench scene open and run from Play in a clean editor? Batch (no -quit: it exits itself):
    //   -executeMethod GrandEngine.Explore.ExplorePlayCheck.Run
    // It opens Scenes/Bench_Explore.unity, enters Play mode, lets it run, then logs what is there and every error it saw.
    // Every line it logs starts with PLAYCHECK. No keyboard or mouse exists in batch, so it cannot press a key.
    [InitializeOnLoad]
    public static class ExplorePlayCheck
    {
        const string Flag = "exp8_playcheck";
        static int frames, errors; static string firstError = ""; static double t0;

        static ExplorePlayCheck()
        {
            if (!SessionState.GetBool(Flag, false)) return;
            Application.logMessageReceived += (msg, stack, type) => { if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert) { errors++; if (firstError == "") firstError = msg; } };
            EditorApplication.update += Step; t0 = EditorApplication.timeSinceStartup;
        }

        public static void Run()
        {
            EditorSceneManager.OpenScene("Assets/_Game/Scenes/Bench_Explore.unity");
            Debug.Log("PLAYCHECK scene opened: " + EditorSceneManager.GetActiveScene().path + ", bench in it: " + (Object.FindAnyObjectByType<ExploreBench>() != null));
            SessionState.SetBool(Flag, true); EditorApplication.update += Step; t0 = EditorApplication.timeSinceStartup; EditorApplication.delayCall += () => { Debug.Log("PLAYCHECK asking for Play"); EditorApplication.isPlaying = true; };
        }

        static void Step()
        {
            if (!EditorApplication.isPlaying) { if (EditorApplication.timeSinceStartup - t0 > 120) { Debug.Log("PLAYCHECK FAILED: Play mode did not start in 120 s"); SessionState.SetBool(Flag, false); EditorApplication.Exit(1); } return; }
            frames++; if (frames < 300 && EditorApplication.timeSinceStartup - t0 < 60) return;
            var b = Object.FindAnyObjectByType<ExploreBench>();
            if (!b || b.W == null) Debug.Log("PLAYCHECK FAILED: no bench or no world after " + frames + " frames");
            else
            {
                var w = b.W; var chain = w.Lands.FindAll(l => l.warm);
                Debug.Log($"PLAYCHECK in Play after {frames} frames ({Time.timeSinceLevelLoad:0.0} s of game time): seed {w.Seed}, world {w.Size:0} m, terrain {(b.Ter ? "there" : "MISSING")}, walker {(b.Walker ? "at " + b.Walker.position.ToString("0") : "MISSING")}, camera {(b.cam ? "there" : "MISSING")}, " +
                    $"{chain.Count} warm lights, ice crossing {(w.IceA >= 0 ? "yes" : "NO")}, poor seam {(w.HasPoor ? "yes" : "NO")}, hunter body {(b.HunterHost ? "there, asleep at its lair " + ExploreCold.Flat(b.HunterHost.position, w.Lair).ToString("0.0") + " m off it" : "MISSING")}, " +
                    $"warmth {(b.Cold != null ? (b.Cold.Share * 100f).ToString("0") + "%" : "no cold")}, health {(b.Cold != null ? b.Cold.Hp.ToString("0") : "-")}, keyboard {(UnityEngine.InputSystem.Keyboard.current != null ? "found" : "none (batch)")}");
            }
            Debug.Log($"PLAYCHECK errors logged while in Play: {errors}{(errors > 0 ? " (first: " + firstError + ")" : "")}");
            Debug.Log("PLAYCHECK done"); SessionState.SetBool(Flag, false); EditorApplication.Exit(errors > 0 ? 2 : 0);
        }
    }
}
