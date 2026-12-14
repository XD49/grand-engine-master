using System.IO;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.Terrain.EditorTools
{
    // BIOME-1: the valley's map pictures without Play (batch): seeds 1-4 with the asset's shape, 2 km across, the sub-biomes tinted
    // and the open water blue. Each seed's valley is described in the log (BIOME lines): its build time and sub-biome shares.
    public static class Biome1Tools
    {
        const string SettingsPath = "Assets/_Survival/Settings/TerrainSettings.asset";

        [MenuItem("Survival/BIOME-1/Valley maps (seeds 1-4)")]
        public static void Maps()
        {
            var t = AssetDatabase.LoadAssetAtPath<TerrainSettings>(SettingsPath);
            var shape = t != null ? t.shape : new TerrainShape();
            foreach (int seed in new[] { 1, 2, 3, 4 })
            {
                var g = new TerrainGen(seed, shape);
                if (g.Valley == null) { Debug.LogError("BIOME the asset's land is not the valley"); return; }
                Debug.Log("BIOME " + g.Valley.Describe());
                float sp = g.Valley.WaterLevel(0f, 0f), h0 = g.Height(0f, 0f);
                Debug.Log($"BIOME seed {seed}: spawn ground {h0:0.0} m, pond centre {g.Valley.PondCentre.magnitude:0} m away, water at the spawn {(sp > h0 ? "YES (bad)" : "no")}, " +
                          $"first island {g.Valley.FirstIsland.magnitude:0} m, sub at spawn {g.Valley.Sub(0f, 0f)}");
                TerrainMap.Save(g, 2048f, 1024, 0f, TerrainMap.ValleyPath(seed));
                TerrainMap.Save(g, 512f, 1024, 0f, TerrainMap.ValleyPath(seed).Replace(".png", "_near.png"));
            }
        }
        public static void MapsAndQuit()
        {
            int code = 0; try { Maps(); } catch (System.Exception e) { Debug.LogException(e); code = 1; }
            EditorApplication.Exit(code);
        }
    }
}
