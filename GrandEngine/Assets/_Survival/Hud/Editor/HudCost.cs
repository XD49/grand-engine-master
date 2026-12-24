using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Profiling;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Hud.EditorTools
{
    // What the one HUD costs a frame in Survival_Loop: the one HUD and the old drawing by turns, the same scene and the same Play. A reading, nothing passes or fails by it.
    public static partial class HudGate
    {
        public static void Cost() => Begin("cost.txt", RunCost());
        static IEnumerator RunCost()
        {
            EditorSceneManager.OpenScene(UnityEditor.AssetDatabase.GUIDToAssetPath(UnityEditor.AssetDatabase.FindAssets("t:Scene Survival_Loop").First(g => UnityEditor.AssetDatabase.GUIDToAssetPath(g).EndsWith("/Survival_Loop.unity"))));
            yield return Play(true);
            yield return CostWait(20f);
            var hud = UnityEngine.Object.FindAnyObjectByType<GameHud>();
            var feeder = UnityEngine.Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None).FirstOrDefault(m => m.GetType().Name == "WorldHud");
            Say(hud && feeder, "the HUD and its feeder are there");
            if (!hud || !feeder) yield break;
            var ms = new[] { new List<float>(), new List<float>() };
            var bytes = new[] { new List<long>(), new List<long>() };
            using (var gc = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame"))
            {
                for (int round = 0; round < 12; round++)
                {
                    int on = round % 2;
                    feeder.enabled = on == 1;
                    hud.enabled = on == 1;
                    GE.Survival.Core.OldHud.Off = on == 1;
                    yield return CostWait(1f);
                    int seen = Time.frameCount;
                    double end = UnityEditor.EditorApplication.timeSinceStartup + 6;
                    while (UnityEditor.EditorApplication.timeSinceStartup < end)
                    {
                        yield return null;
                        if (Time.frameCount == seen) continue;
                        seen = Time.frameCount;
                        ms[on].Add(Time.unscaledDeltaTime * 1000f);
                        bytes[on].Add(gc.LastValue);
                    }
                }
            }
            for (int on = 0; on < 2; on++)
            {
                var s = ms[on].OrderBy(x => x).ToList();
                var b = bytes[on].OrderBy(x => x).ToList();
                Log($"{(on == 1 ? "the one HUD    " : "the old drawing")}: {s.Count} frames, middle {s[s.Count / 2]:0.00} ms, one in a hundred over {s[s.Count * 99 / 100]:0.0} ms, {s.Count(x => x > 50f)} over 50 ms, worst {s[s.Count - 1]:0} ms, memory asked for {b[b.Count / 2] / 1024f:0.0} KB a frame");
            }
            yield return Play(false);
        }
        static IEnumerator CostWait(float seconds)
        {
            double end = UnityEditor.EditorApplication.timeSinceStartup + seconds;
            while (UnityEditor.EditorApplication.timeSinceStartup < end) yield return null;
        }
    }
}
