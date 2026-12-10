using System.Collections.Generic;
using System.IO;
using GE.Survival.Core;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.World.EditorTools
{
    // S0-SNOW-MERGE step 2 stills: Survival_World from a ridge, the three snow states J cycles, same cameras: born with a packed base
    // (packed_*), born all loose as BORN-DRIFT was (loose_*), and the old flat snow (flat_*).
    // Plays on the "check" save slot (never the director's). In the open editor it stops Play when done; in batch it quits.
    //   menu Survival/Check born snow (stills)  or  -executeMethod GE.Survival.World.EditorTools.BornSnowTools.Check
    // Also writes depth maps of the born square (2 m a pixel): bare ground dark, deep snow blue-white; and a map of what lies on
    // top (PACKED-BASE): bare ground, the packed crust showing (a debug amber tint), loose snow.
    public static class BornSnowTools
    {
        const string Dir = "../reports/playtest/2026-12-11_packedbase/";
        static bool running; static int phase, frames; static double t0; static string slotBefore; static WorldSettings asset;
        static Vector3 ridge; static readonly List<(string name, Vector3 at, Vector3 look)> views = new List<(string, Vector3, Vector3)>();

        [MenuItem("Survival/Check born snow (stills)")]
        public static void Check()
        {
            if (EditorApplication.isPlaying) { Debug.LogWarning("SURV born: stop Play first"); return; }
            Directory.CreateDirectory(Dir);
            EditorSceneManager.OpenScene(WorldSceneTools.ScenePath);
            asset = AssetDatabase.LoadAssetAtPath<WorldSettings>(WorldSceneTools.SettingsPath);
            slotBefore = asset.save.slot; asset.save.slot = "check";
            var path = WorldSave.PathFor($"check_seed{asset.generation.seed}"); if (File.Exists(path)) File.Delete(path);
            running = true; phase = 0; frames = 0; t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }

        static SurvivalWorld W => Object.FindAnyObjectByType<SurvivalWorld>();

        static void Done(string msg)
        {
            running = false; EditorApplication.update -= Step;
            Debug.Log("SURV born " + msg);
            int code = msg.StartsWith("done") ? 0 : 1;
            void Back(PlayModeStateChange c) // leaving Play saves to the slot, so it goes back to the director's only after that
            {
                if (c != PlayModeStateChange.EnteredEditMode) return;
                EditorApplication.playModeStateChanged -= Back;
                if (asset) asset.save.slot = slotBefore;
                if (Application.isBatchMode) EditorApplication.Exit(code);
            }
            if (EditorApplication.isPlaying) { EditorApplication.playModeStateChanged += Back; EditorApplication.isPlaying = false; }
            else Back(PlayModeStateChange.EnteredEditMode);
        }

        static void Step()
        {
            if (!running || !EditorApplication.isPlaying) return;
            if (EditorApplication.timeSinceStartup - t0 > 300) { Done("FAILED: timeout in phase " + phase); return; }
            var w = W; if (!w || !w.Ready) return;
            frames++;
            switch (phase)
            {
                case 0: // the born map is made on a worker; the world rebuilds with it by itself
                    if (w.Mode != SurvivalWorld.BornMode.Packed) { w.SetMode(SurvivalWorld.BornMode.Packed); return; }
                    if (w.BornBusy || w.BornMap == null || w.Gen.Born != w.BornMap) return;
                    w.Input.enabled = false;
                    PickViews(w); DepthMap(w, "0_depth_map.png"); LayerMap(w, "0_loose_packed_bare.png");
                    Debug.Log($"SURV born map (packed base): {w.BornMap.Report}; heights {w.BornMap.HeightsMs:0} ms; ridge {ridge:0}");
                    w.Player.Teleport(ridge + Vector3.up * 0.2f, 90f); w.Stream.Focus = w.Player.transform.position;
                    phase = 1; frames = 0; return;
                case 1: // born with a packed base
                    if (frames < 30 || w.Stream.PendingCount > 0) return;
                    foreach (var v in views) Shot(w, "packed_" + v.name, v.at, v.look);
                    w.SetMode(SurvivalWorld.BornMode.AllLoose); phase = 2; frames = 0; return; // made on the worker, then the world rebuilds
                case 2: // born all loose (BORN-DRIFT as it was), same cameras
                    if (w.BornBusy || w.BornMap == null || w.Gen.Born != w.BornMap || frames < 30 || w.Stream.PendingCount > 0) return;
                    DepthMap(w, "0_depth_map_all_loose.png");
                    Debug.Log($"SURV born map (all loose): {w.BornMap.Report}");
                    foreach (var v in views) Shot(w, "loose_" + v.name, v.at, v.look);
                    w.SetMode(SurvivalWorld.BornMode.Flat); phase = 3; frames = 0; return;
                case 3: // flat shots, same cameras
                    if (w.Gen.Born != null || frames < 30 || w.Stream.PendingCount > 0) return;
                    foreach (var v in views) Shot(w, "flat_" + v.name, v.at, v.look);
                    w.SetMode(SurvivalWorld.BornMode.Packed);
                    Done($"done: {views.Count * 3} stills + 3 maps in {Dir}");
                    return;
            }
        }

        // the highest ridge point within 300 m of the start (inside the born square), looking downwind (the lee side) and upwind
        static void PickViews(SurvivalWorld w)
        {
            var g = w.Gen; var st = g.Start; float best = float.MinValue; ridge = new Vector3(st.x, 0f, st.y);
            for (float z = st.y - 300f; z <= st.y + 300f; z += 4f) for (float x = st.x - 300f; x <= st.x + 300f; x += 4f)
            {
                if (g.RegionAt(x, z) != Region.Ridge) continue;
                float h = g.Raw(x, z); if (h > best) { best = h; ridge = new Vector3(x, h, z); }
            }
            var wind = w.Settings.bornSnow.WindToward(); var down = new Vector3(wind.x, 0f, wind.y).normalized;
            Vector3 Ground(Vector3 p) => new Vector3(p.x, g.Raw(p.x, p.z), p.z);
            Vector3 Cam(Vector3 p, float up) => Ground(p) + Vector3.up * up; // cameras sit above the ground under them, not above the ridge
            views.Clear();
            views.Add(("1_ridge_downwind", Cam(ridge - down * 12f, 9f), Ground(ridge + down * 110f)));
            views.Add(("2_ridge_upwind", Cam(ridge + down * 12f, 9f), Ground(ridge - down * 110f)));
            var side = Vector3.Cross(Vector3.up, down);
            views.Add(("3_across_the_lee", Cam(ridge + down * 40f + side * 45f, 6f), Ground(ridge + down * 30f - side * 15f)));
            views.Add(("4_down_on_the_lee", Cam(ridge - down * 6f, 35f), Ground(ridge + down * 45f)));
        }

        static void Shot(SurvivalWorld w, string name, Vector3 at, Vector3 look)
        {
            var cam = w.Camera.Cam; w.Camera.enabled = false;
            cam.transform.position = at; cam.transform.LookAt(look);
            bool fog = RenderSettings.fog; RenderSettings.fog = false; // the game's fog hides anything past ~60 m; the stills are about the snow's shape
            const int Wd = 1600, Ht = 900;
            var rt = RenderTexture.GetTemporary(Wd, Ht, 24); var old = cam.targetTexture; cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
            var tex = new Texture2D(Wd, Ht, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, Wd, Ht), 0, 0); tex.Apply();
            RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt); RenderSettings.fog = fog;
            File.WriteAllBytes(Dir + name + ".png", tex.EncodeToPNG()); Object.DestroyImmediate(tex);
            Debug.Log($"SURV born still {name}: cam {at:0}, looking at {look:0}");
        }

        // depth of the born square, 2 m a pixel, north up, with hill shade; red = the ridge the cameras stand on
        static void DepthMap(SurvivalWorld w, string file) => Map(w, file, (m, i, j) =>
        {
            float d = m.Depth[i, j];
            return d < 0.02f ? new Color(0.25f, 0.24f, 0.23f) : Color.Lerp(new Color(0.85f, 0.86f, 0.88f), new Color(0.25f, 0.45f, 0.95f), Mathf.Clamp01((d - 0.3f) / 2.5f));
        });

        // what lies on top (PACKED-BASE): bare ground dark, the packed crust showing (no loose snow on it) amber, loose snow white to
        // blue by its depth; the counts go to the console
        static void LayerMap(SurvivalWorld w, string file)
        {
            long bare = 0, crust = 0, loose = 0;
            Map(w, file, (m, i, j) =>
            {
                float d = m.Depth[i, j], p = m.Packed != null ? m.Packed[i, j] : 0f, l = d - p;
                if (d < 0.02f) { bare++; return new Color(0.25f, 0.24f, 0.23f); }
                if (l < 0.02f) { crust++; return new Color(0.95f, 0.62f, 0.25f); }
                loose++; return Color.Lerp(new Color(0.88f, 0.89f, 0.91f), new Color(0.25f, 0.45f, 0.95f), Mathf.Clamp01((l - 0.3f) / 2.5f));
            });
            double all = bare + crust + loose;
            Debug.Log($"SURV born layers (2 m pixels of the square): bare {100.0 * bare / all:0.0}%, packed crust showing {100.0 * crust / all:0.0}%, loose snow {100.0 * loose / all:0.0}%");
        }

        static void Map(SurvivalWorld w, string file, System.Func<BornSnowMap, int, int, Color> colour)
        {
            var m = w.BornMap; var g = w.Gen; int step = Mathf.Max(1, Mathf.RoundToInt(2f / g.Cell));
            int n = (m.Inner1 - m.Inner0) / step; var px = new Color[n * n];
            for (int b = 0; b < n; b++) for (int a = 0; a < n; a++)
            {
                int i = m.Inner0 + a * step, j = m.Inner0 + b * step; float x = g.X(m.Gx0 + i), z = g.X(m.Gz0 + j);
                float h = g.Raw(x, z), hx = g.Raw(x + 2f, z), hz = g.Raw(x, z + 2f);
                var nn = new Vector3(h - hx, 2f, h - hz).normalized;
                float shade = 0.55f + 0.45f * Mathf.Clamp01(Vector3.Dot(nn, new Vector3(-0.5f, 0.7f, 0.5f).normalized));
                px[b * n + a] = colour(m, i, j) * shade;
            }
            int ri = Mathf.RoundToInt(((ridge.x - g.Min) / g.Cell - m.Gx0 - m.Inner0) / step), rj = Mathf.RoundToInt(((ridge.z - g.Min) / g.Cell - m.Gz0 - m.Inner0) / step);
            for (int dj = -3; dj <= 3; dj++) for (int di = -3; di <= 3; di++) { int a = ri + di, b = rj + dj; if (a >= 0 && b >= 0 && a < n && b < n) px[b * n + a] = Color.red; }
            var tex = new Texture2D(n, n, TextureFormat.RGB24, false); tex.SetPixels(px); tex.Apply();
            File.WriteAllBytes(Dir + file, tex.EncodeToPNG()); Object.DestroyImmediate(tex);
        }
    }
}
