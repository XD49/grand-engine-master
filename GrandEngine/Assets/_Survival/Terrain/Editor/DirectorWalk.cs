using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Terrain.EditorTools
{
    // DIR-WALK (Lead 12-16): open the walk scene on the river-net map for the director to walk by hand. Seed from the settings
    // asset (seed 1 to begin); fromNet is set in memory only. On each Play he starts on dry land beside the junction nearest
    // the spawn. Sends no keys and never presses Play.
    [InitializeOnLoad]
    public static class DirectorWalk
    {
        const string On = "GE.DirectorWalk";
        const string Three = "{\"seed\":1,\"walkCapDeg\":50,\"net\":{\"giants\":[{\"x\":0.84,\"z\":0.84,\"heightM\":1100,\"radiusM\":2000},{\"x\":0.21,\"z\":0.26,\"heightM\":750,\"radiusM\":1410},{\"x\":0.28,\"z\":0.76,\"heightM\":600,\"radiusM\":1340}]}}";
        const string ThreeOn = "GE.DirectorWalk.Three";
        static bool placed;
        static DirectorWalk()
        {
            if (!SessionState.GetBool(On, false)) return;
            NetOn();
            EditorApplication.playModeStateChanged += s => { if (s == PlayModeStateChange.EnteredPlayMode) { placed = false; EditorApplication.update -= Place; EditorApplication.update += Place; } };
        }
        // fromNet and the giant layout in memory only (the asset on disk keeps no giants)
        static void NetOn() { var t = AssetDatabase.LoadAssetAtPath<TerrainSettings>(Terrain1Tools.SettingsPath); if (t) { t.shape.valley.fromNet = true; t.shape.valley.netJson = SessionState.GetBool(ThreeOn, false) ? Three : ""; } }

        [MenuItem("Survival/Director walk (river-net map, seed 1)")]
        public static void Open() => Open(false);

        // MOUNTAIN-1 (Lead 12-16): the director's three-giant pick from the Land tuner, seed 1; he starts where the generator puts the start (no move)
        [MenuItem("Survival/Director walk (three giants)")]
        public static void OpenThree() => Open(true);

        static void Open(bool three)
        {
            SessionState.SetBool(On, true); SessionState.SetBool(ThreeOn, three);
            EditorSceneManager.OpenScene(Terrain1bScene.ScenePath);
            var t = AssetDatabase.LoadAssetAtPath<TerrainSettings>(Terrain1Tools.SettingsPath); t.newSeedEachPlay = false; t.seed = 1; NetOn();
            EditorApplication.playModeStateChanged += s => { if (s == PlayModeStateChange.EnteredPlayMode) { placed = false; EditorApplication.update -= Place; EditorApplication.update += Place; } };
            Selection.activeObject = t;
            Debug.Log($"DIRWALK ready: Survival_Terrain1b, river-net map{(three ? " with three giants" : "")}, seed 1; press Play");
        }

        static void Place()
        {
            if (!EditorApplication.isPlaying || placed) { EditorApplication.update -= Place; return; }
            var T = Object.FindAnyObjectByType<TerrainOne>(); if (!T || !T.Ready) return;
            placed = true; EditorApplication.update -= Place;
            var g = T.Gen; var v = g.Valley; if (v == null) return;
            if (SessionState.GetBool(ThreeOn, false)) { Debug.Log($"DIRWALK seed {g.Seed} three giants: left at the generator's start"); return; }
            Vector2 c = default; float bd = 1e9f; bool any = false;
            foreach (var j in v.Junctions()) { float d = j.At.magnitude; if (d < bd) { bd = d; c = j.At; any = true; } }
            if (!any) { Debug.Log("DIRWALK no junction on this seed; left at the spawn"); return; }
            // dry land 2.5 m from the water, on the side nearest the spawn
            Vector2 dir = c.sqrMagnitude > 1f ? -c.normalized : Vector2.up, st = c;
            for (int a = 0; a < 8; a++)
            {
                var dd = (Vector2)(Quaternion.Euler(0, 0, a * 45f) * dir); st = c;
                int q = 0; for (; q < 80 && g.Info(st.x, st.y).WaterDist < 2.5f; q++) st += dd;
                if (q < 80) break;
            }
            var to = c - st; float yaw = Mathf.Atan2(to.x, to.y) * Mathf.Rad2Deg;
            T.Player.Teleport(new Vector3(st.x, g.Height(st.x, st.y) + 1.2f, st.y), yaw);
            T.Camera.Yaw = yaw;
            Debug.Log($"DIRWALK seed {g.Seed}: placed beside the junction at ({c.x:0},{c.y:0}), {bd:0} m from the spawn");
        }
    }
}
