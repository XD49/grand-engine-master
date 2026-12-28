using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GE.Survival.FireScene.EditorTools
{
    // REHEARSAL of the old-code cut (Coder 3, 12-13): opens each kept scene, plays 300 frames, then lists every root object of every
    // loaded scene (DontDestroyOnLoad included) with its component counts, every AudioSource (playing, clip, volume) and a still.
    // Run before and after the _Game delete and diff the two boot.txt files. Not for the trunk.
    public static class BootDiffProbe
    {
        static readonly string[] Scenes = { "Survival_Fire2", "Survival_Cold1", "Survival_Anim" };
        static string Dir => System.Environment.GetEnvironmentVariable("PROBE_OUT") ?? "../reports/playtest/bootdiff/";
        static int idx, frames; static bool quit; static readonly List<string> lines = new List<string>(); static string still;

        public static void RunAndQuit() { quit = true; Run(); }
        public static void Run()
        {
            System.IO.Directory.CreateDirectory(Dir); idx = 0; lines.Clear(); Application.logMessageReceived += OnLog;
            EditorApplication.update -= Tick; EditorApplication.update += Tick; Next();
        }
        static void OnLog(string m, string s, LogType t) { if (t == LogType.Error || t == LogType.Exception) lines.Add($"  error: {m.Split('\n')[0]}"); }
        static void Next()
        {
            if (idx >= Scenes.Length) { Finish(); return; }
            var path = $"Assets/_Survival/Scenes/{Scenes[idx]}.unity";
            lines.Add($"== {Scenes[idx]}");
            EditorSceneManager.OpenScene(path); frames = -1; EditorApplication.isPlaying = true;
        }
        static void Tick()
        {
            if (idx >= Scenes.Length) return;
            if (!EditorApplication.isPlaying) { if (frames == -2) { idx++; Next(); } return; }
            if (frames < 0) frames = 0;
            frames++;
            if (frames == 300) { Dump(); still = Dir + $"boot_{Scenes[idx]}.png"; ScreenCapture.CaptureScreenshot(still); }
            if (frames == 310) { frames = -2; EditorApplication.isPlaying = false; }
        }
        static void Dump()
        {
            var probe = new GameObject("bootdiff probe"); Object.DontDestroyOnLoad(probe);
            var scenes = new List<Scene>(); for (int i = 0; i < SceneManager.sceneCount; i++) scenes.Add(SceneManager.GetSceneAt(i)); scenes.Add(probe.scene);
            foreach (var sc in scenes)
                foreach (var r in sc.GetRootGameObjects())
                {
                    if (r == probe) continue;
                    var comps = r.GetComponentsInChildren<Component>(true).Where(c => c != null && !(c is Transform)).GroupBy(c => c.GetType().Name).OrderBy(g => g.Key).Select(g => g.Count() > 1 ? $"{g.Key}x{g.Count()}" : g.Key);
                    lines.Add($"ROOT [{sc.name}] {r.name} active={r.activeInHierarchy} kids={r.transform.childCount} : {string.Join(", ", comps)}");
                    foreach (var a in r.GetComponentsInChildren<AudioSource>(true)) lines.Add($"  AUDIO {a.name} playing={a.isPlaying} clip={(a.clip ? a.clip.name : "-")} vol={a.volume:0.00} loop={a.loop}");
                }
            Object.DestroyImmediate(probe);
            lines.Add($"  frame time {Time.smoothDeltaTime * 1000f:0.0} ms, renderers {Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None).Length}, lights {Object.FindObjectsByType<Light>(FindObjectsSortMode.None).Length}, audio {Object.FindObjectsByType<AudioSource>(FindObjectsSortMode.None).Length}");
        }
        static void Finish()
        {
            EditorApplication.update -= Tick; Application.logMessageReceived -= OnLog;
            System.IO.File.WriteAllLines(Dir + "boot.txt", lines); Debug.Log("BOOTDIFF done\n" + string.Join("\n", lines));
            if (quit) EditorApplication.Exit(0);
        }
    }
}
