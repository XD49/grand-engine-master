using System.IO;
using GE.Survival.AnimMix;
using GE.Survival.Core;
using GE.Survival.Move;
using GE.Survival.Terrain;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Vehicle.EditorTools
{
    // VEH-1 tools.
    //   menu Survival/Vehicle Playground                    opens Survival_VehiclePlay (made first if missing)
    //   -executeMethod GE.Survival.Vehicle.EditorTools.VehicleTools.MakeSceneAndQuit
    //   -executeMethod GE.Survival.Vehicle.EditorTools.VehicleGate.Run     (no -quit, no -nographics) two Plays -> reports/vehicle/veh1/gate.txt
    public static class VehicleTools
    {
        const string Root = "Assets/_Survival";
        public const string ScenePath = Root + "/Scenes/Survival_VehiclePlay.unity", LandPath = Root + "/Vehicle/VehicleLand.asset";

        [MenuItem("Survival/Vehicle Playground")]
        public static void Open()
        {
            if (EditorApplication.isPlaying) return;
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            if (!File.Exists(ScenePath)) MakeScene();
            EditorSceneManager.OpenScene(ScenePath);
        }
        [MenuItem("Survival/Vehicle Playground - make the scene again")]
        public static void MakeScene()
        {
            var v = AssetDatabase.LoadAssetAtPath<ValleySettings>(Root + "/Settings/ValleySettings.asset");
            var m = AssetDatabase.LoadAssetAtPath<MoveSettings>(Root + "/Move/Settings/MoveSettings.asset");
            var x = AssetDatabase.LoadAssetAtPath<MixSettings>(Root + "/Anim/Mix/Settings/MixSettings.asset");
            if (!v || !m || !x) { Debug.LogError($"VEH scene: missing settings (valley {(bool)v}, move {(bool)m}, body {(bool)x})"); return; }
            var land = Bake(false);
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var host = new GameObject("Vehicle playground").AddComponent<VehicleHost>();
            var rig = new GameObject("MoveRig").AddComponent<MoveRig>();
            host.EditorSet(v, m, x, land, rig);
            rig.EditorSetHost(host, m);
            EditorUtility.SetDirty(host);
            EditorUtility.SetDirty(rig);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            Debug.Log("VEH scene written: " + ScenePath);
        }
        public static void MakeSceneAndQuit()
        {
            int code = 0;
            try { MakeScene(); FillPresets(); }
            catch (System.Exception e) { Debug.LogException(e); code = 1; }
            EditorApplication.Exit(code);
        }
        // every number written out in the shipped presets, so a new default in the code never moves them
        static void FillPresets()
        {
            foreach (var f in Directory.GetFiles(Root + "/Vehicle/Resources/" + VehiclePresets.Folder, "*.json"))
                File.WriteAllText(f, JsonUtility.ToJson(JsonUtility.FromJson<VehicleSpec>(File.ReadAllText(f)), true) + "\n");
            AssetDatabase.Refresh();
        }

        // the 200 m square within 700 m of the start with the most to drive over: some height in it, little of it too steep, an even edge
        public static VehicleLand Bake(bool again)
        {
            var p = AssetDatabase.LoadAssetAtPath<VehicleLand>(LandPath);
            if (p && p.height != null && p.height.Length > 0 && !again) return p;
            var t = AssetDatabase.LoadAssetAtPath<TerrainSettings>(Root + "/Settings/TerrainSettings.asset");
            if (!t) { Debug.LogError("VEH land: no TerrainSettings asset"); return p; }
            var gen = new TerrainGen(t.seed, t.shape) { Scale = TerrainOne.Scales[0] };
            const float step = 5f, R = 700f;
            const int size = 200;
            int m = Mathf.RoundToInt(2f * R / step) + 1, w = Mathf.RoundToInt(size / step);
            var h = new float[m, m];
            for (int j = 0; j < m; j++) for (int i = 0; i < m; i++) h[i, j] = gen.Height(-R + i * step, -R + j * step);
            float best = float.MinValue;
            int bi = 0, bj = 0;
            for (int j = 0; j + w < m - 1; j += 4) for (int i = 0; i + w < m - 1; i += 4)
            {
                float lo = float.MaxValue, hi = float.MinValue, elo = float.MaxValue, ehi = float.MinValue;
                int steep = 0, good = 0;
                for (int b = 0; b <= w; b++) for (int a = 0; a <= w; a++)
                {
                    float v = h[i + a, j + b];
                    lo = Mathf.Min(lo, v);
                    hi = Mathf.Max(hi, v);
                    if (a == 0 || b == 0 || a == w || b == w) { elo = Mathf.Min(elo, v); ehi = Mathf.Max(ehi, v); }
                    float dx = h[i + a + 1, j + b] - v, dz = h[i + a, j + b + 1] - v, deg = Mathf.Atan(Mathf.Sqrt(dx * dx + dz * dz) / step) * Mathf.Rad2Deg;
                    if (deg > 35f) steep++;
                    else if (deg > 5f) good++;
                }
                float all = (w + 1) * (w + 1), score = Mathf.Min(hi - lo, 25f) - (ehi - elo) * 1.2f + 40f * good / all - 60f * steep / all;
                if (score <= best) continue;
                best = score;
                bi = i;
                bj = j;
            }
            float x0 = -R + bi * step, z0 = -R + bj * step;
            if (!p) { p = ScriptableObject.CreateInstance<VehicleLand>(); AssetDatabase.CreateAsset(p, LandPath); }
            p.seed = t.seed;
            p.cell = 1f;
            p.n = size + 1;
            p.worldAt = new Vector2(x0, z0);
            p.height = new float[p.n * p.n];
            float min = float.MaxValue, max = float.MinValue, edge = 0f;
            int edges = 0;
            for (int j = 0; j < p.n; j++) for (int i = 0; i < p.n; i++)
            {
                float v = gen.Height(x0 + i, z0 + j);
                p.height[j * p.n + i] = v;
                min = Mathf.Min(min, v);
                max = Mathf.Max(max, v);
                if (i == 0 || j == 0 || i == size || j == size) { edge += v; edges++; }
            }
            edge /= edges;
            for (int i = 0; i < p.height.Length; i++) p.height[i] = Mathf.Round((p.height[i] - edge) * 1000f) / 1000f;
            p.note = $"seed {t.seed}, the game's land from ({x0:0}, {z0:0}) m, {size} m square, {max - min:0.0} m of height in it";
            EditorUtility.SetDirty(p);
            AssetDatabase.SaveAssets();
            Debug.Log("VEH land baked: " + p.note);
            return p;
        }
    }
}
