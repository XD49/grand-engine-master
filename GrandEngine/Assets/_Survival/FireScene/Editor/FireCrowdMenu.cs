using UnityEditor;
using UnityEngine;

namespace GE.Survival.FireScene.EditorTools
{
    // FLAME-4: PC1's GPU steps (reports/session-log/2026-12-12 Coder 4 - FLAME-3 GPU steps for PC1.md), case D
    public static class FireCrowdMenu
    {
        [MenuItem("GE/Survival/Fire/Crowd 25 - far fires cheap (defaults)")]
        static void Cheap() { FireView.FullNear = 4; FireView.LightNear = 8; Spawn(); }
        [MenuItem("GE/Survival/Fire/Crowd 25 - all full, 25 lights")]
        static void Full() { FireView.FullNear = 99; FireView.LightNear = 99; Spawn(); }
        [MenuItem("GE/Survival/Fire/Crowd 25 - remove")]
        static void Remove() { foreach (var c in Object.FindObjectsByType<FireCrowd>(FindObjectsSortMode.None)) Object.Destroy(c.gameObject); FireView.FullNear = 4; FireView.LightNear = 8; }

        static void Spawn()
        {
            if (!EditorApplication.isPlaying) { Debug.LogWarning("FIRECROWD: enter Play, light the fire and put wood on it first"); return; }
            foreach (var c in Object.FindObjectsByType<FireCrowd>(FindObjectsSortMode.None)) Object.Destroy(c.gameObject);
            FireCrowd.Make();
        }
        [MenuItem("GE/Survival/Fire/Crowd 25 - far fires cheap (defaults)", true)] [MenuItem("GE/Survival/Fire/Crowd 25 - all full, 25 lights", true)]
        static bool CanSpawn() => EditorApplication.isPlaying;
    }
}
