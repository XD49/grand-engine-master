using System.Collections;
using GE.Survival.Core;
using GE.Survival.Move;
using GE.Survival.Snow;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Terrain.EditorTools
{
    // START-1 (director 12-14: "can we have similar weather for the starter area we have?"): the start conditions of a scene, read in
    // Play: loose snow at the start and on rings 100 / 300 m out, the weather (kind, wind, snowfall, flakes), the fog, and the walk
    // on the start's own ground (no keys: the walker's move is set straight, 10 s forward) with the stamina it spent.
    public static class ConditionsProbe
    {
        public static void RunNight1AndQuit() => Run("Assets/_Survival/Scenes/Survival_Night1.unity", "Night1");
        public static void RunTerrain1bAndQuit() => Run(Terrain1bScene.ScenePath, "Terrain1b");
        static IEnumerator job; static string tag; static double t0;
        static void Run(string scene, string name)
        {
            tag = name; EditorSceneManager.OpenScene(scene);
            if (name == "Terrain1b") { var t = AssetDatabase.LoadAssetAtPath<TerrainSettings>(Terrain1Tools.SettingsPath); t.newSeedEachPlay = false; t.seed = 1; }
            job = Probe(); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step; EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static void Step()
        {
            if (job == null) { if (!EditorApplication.isPlaying) { EditorApplication.update -= Step; EditorApplication.Exit(0); } return; }
            if (EditorApplication.timeSinceStartup - t0 > 300) { Debug.Log($"START1 {tag} timeout"); job = null; EditorApplication.isPlaying = false; return; }
            if (!EditorApplication.isPlaying) return;
            try { if (!job.MoveNext()) { job = null; EditorApplication.isPlaying = false; } }
            catch (System.Exception e) { Debug.Log($"START1 {tag} exception {e}"); job = null; EditorApplication.isPlaying = false; }
        }
        static IGroundHost Host()
        {
            foreach (var mb in Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None)) if (mb is IGroundHost h && h.Ready && h.Ground != null && h.Player) return h;
            return null;
        }
        static float Ring(GroundData g, Vector3 c, float r, out int n)
        {
            float s = 0f; n = 0; int k = r < 1f ? 1 : 96;
            for (int q = 0; q < k; q++)
            {
                float a = q * Mathf.PI * 2f / k; float x = c.x + Mathf.Cos(a) * r, z = c.z + Mathf.Sin(a) * r;
                g.Nearest(x, z, out int i, out int j); if (!g.InRange(i, j) || Mathf.Abs(g.Origin.x + i * g.Cell - x) > g.Cell || Mathf.Abs(g.Origin.y + j * g.Cell - z) > g.Cell) continue;
                s += g.LooseAt(i, j); n++;
            }
            return n > 0 ? s / n : -1f;
        }
        static IEnumerator Probe()
        {
            IGroundHost h = null; float give = Time.realtimeSinceStartup + 120f;
            while ((h = Host()) == null && Time.realtimeSinceStartup < give) yield return null;
            if (h == null) { Debug.Log($"START1 {tag} no host"); yield break; }
            float wait = Time.realtimeSinceStartup + 6f; while (Time.realtimeSinceStartup < wait) yield return null;
            var g = h.Ground; var p = h.Player.transform.position; var snow = Object.FindAnyObjectByType<SnowRig>(); var rig = Object.FindAnyObjectByType<MoveRig>();
            string Rings()
            {
                var sb = new System.Text.StringBuilder();
                foreach (var r in new[] { 0f, 5f, 20f, 100f, 300f }) { float v = r == 0f ? Ring(g, p, 0f, out int n0) : Ring(g, p, r, out n0); sb.Append(v < 0f ? $" {r:0} m: off the ground grid;" : $" {r:0} m: {v * 100f:0.0} cm;"); }
                return sb.ToString();
            }
            Debug.Log($"START1 {tag} loose snow (mean on a ring round the start):{Rings()} grid {g.Nx * g.Cell:0} m");
            var w = snow ? snow.Weather : null;
            Debug.Log($"START1 {tag} weather {(w != null ? $"{w.Kind}, wind {w.WindMs:0.0} m/s (the scene adds {w.WindAdd:0.0} to the preset), snowfall {(w.FallSet >= 0f ? w.FallSet : w.FallCmPerHour):0.00} cm/h, flakes {w.Flakes:0}/s, air {w.AirC:0.0} C" : "none")}; " +
                      $"fog {(RenderSettings.fog ? $"{RenderSettings.fogStartDistance:0}-{RenderSettings.fogEndDistance:0} m" : "off")}");
            var input = h.Player.GetComponent<WalkerInput>(); if (input) input.enabled = false;
            var body = rig ? rig.PlayerBody : null; float st0 = body ? body.Stamina : -1f;
            var walker = h.Player; float yaw = walker.transform.eulerAngles.y;
            float t = 0f, dist = 0f, snowSum = 0f; int frames = 0; var last = walker.transform.position;
            while (t < 10f)
            {
                walker.Move = new Vector2(0f, 1f); walker.Sprint = false; walker.Yaw = yaw;
                yield return null; t += Time.deltaTime;
                var now = walker.transform.position;
                if (t > 4f) { dist += new Vector2(now.x - last.x, now.z - last.z).magnitude; snowSum += walker.SnowHere; frames++; }
                last = now;
            }
            float st1 = body ? body.Stamina : -1f;
            Debug.Log($"START1 {tag} walk (W, no sprint, the start's own ground): {dist / 6f:0.00} m/s over the last 6 s, loose under the feet {snowSum / Mathf.Max(1, frames) * 100f:0.0} cm, " +
                      $"stamina {st0:0.0} -> {st1:0.0} over 10 s ({(walker.MoveNote ?? "")})");
        }
    }
}
