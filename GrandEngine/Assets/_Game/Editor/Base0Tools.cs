using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GrandEngine.EditorTools
{
    // BASE-0 stills from the real game: plays the Graybox scene in batch, waits for the world, and saves what the game camera sees
    // in third person and in the build view. Run with the editor closed and WITHOUT -quit (the tool exits by itself):
    //   Unity -batchmode -projectPath GrandEngine -executeMethod GrandEngine.EditorTools.Base0Tools.Plain
    //   Unity -batchmode -projectPath GrandEngine -executeMethod GrandEngine.EditorTools.Base0Tools.Engine   (the same shots, engine standing)
    // It uses its own save path, so the real save slot is neither loaded nor written. The HUD is not in the shots (camera only).
    public static class Base0Tools
    {
        const string Out = "../reports/playtest/2026-12-09_base0_";
        static int step, frames; static double t0, since; static string tag;
        static bool Waited(double s) => frames >= 30 && EditorApplication.timeSinceStartup - since >= s; // real seconds: batch frames are fast, the camera glides on the clock

        public static void Plain() => Begin(1, "plain");
        public static void Engine() => Begin(0, "engine");
        static void Begin(int plain, string name)
        {
            tag = name; step = 0; frames = 0; t0 = EditorApplication.timeSinceStartup;
            EditorSceneManager.OpenScene("Assets/_Game/Graybox.unity");
            Ring1.PlainForTest = plain; IsoCamera.Mode = ViewMode.Third;
            Ring1Save.PathForTest = Path.Combine(Path.GetFullPath("Temp"), "base0_tool_save.json"); if (File.Exists(Ring1Save.PathForTest)) File.Delete(Ring1Save.PathForTest);
            EditorApplication.update += Tick;
            EditorApplication.EnterPlaymode();
        }
        static void Tick()
        {
            if (EditorApplication.timeSinceStartup - t0 > 240) { Debug.Log("BASE0 STILLS timed out at step " + step); Done(3); return; }
            if (!EditorApplication.isPlaying || !IsoCamera.I || !Engineer.I) return;
            if (frames++ == 0) since = EditorApplication.timeSinceStartup;
            if (step == 0 && Waited(3))
            {
                var h = HomeHeat.I; var en = Engineer.I.transform.position;
                Debug.Log($"BASE0 STILLS {tag}: ring1 {Ring1.On} plain {Ring1.Plain} engine hidden {EngineCore.Hidden} player {en} home fire {(h == null ? "none" : $"lit {h.Lit} fuel {h.FuelS:0} s at {h.HeatPos}")} warm at player {Heat.WarmAt(en)} tile 0,0 {(Grid.At(Vector2Int.zero) == null ? "free" : "held")} sim t {Sim.Time:0.0}");
                var sb = new System.Text.StringBuilder("BASE0 LEFT IN THE WORLD (renderers within 40 m of the middle, not ground):" + "\n");
                foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None))
                { var c = r.bounds.center; if (Mathf.Abs(c.x) > 40f || Mathf.Abs(c.z) > 40f || r.name == "Ground" || r is ParticleSystemRenderer) continue; var t = r.transform; string path = t.name; while (t.parent) { t = t.parent; path = t.name + "/" + path; } sb.Append(path).Append(" at ").Append(c.ToString("0.0")).Append('\n'); }
                Debug.Log(sb.ToString());
                Fight.Yaw = 0f; Fight.Pitch = 12f; step = 1; frames = 0; // look north, where the engine stands (or stood)
            }
            else if (step == 1 && Waited(2)) { Shot("third_north"); Fight.Yaw = 135f; step = 2; frames = 0; } // turn to the home fire
            else if (step == 2 && Waited(2)) { Shot("third_fire"); IsoCamera.SetMode(ViewMode.Build); step = 3; frames = 0; }
            else if (step == 3 && Waited(4)) { Shot("build"); Done(0); }
        }
        static void Shot(string view)
        {
            var cam = IsoCamera.I.GetComponent<Camera>(); const int W = 1280, H = 720;
            var rt = new RenderTexture(W, H, 24); var was = cam.targetTexture; cam.targetTexture = rt; cam.Render();
            RenderTexture.active = rt; var tex = new Texture2D(W, H, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, W, H), 0, 0); tex.Apply();
            RenderTexture.active = null; cam.targetTexture = was;
            File.WriteAllBytes(Out + tag + "_" + view + ".png", tex.EncodeToPNG()); Object.DestroyImmediate(tex); rt.Release();
            Debug.Log($"BASE0 STILLS {tag} {view}: camera at {cam.transform.position} ortho {cam.orthographic}");
        }
        static void Done(int code) { EditorApplication.update -= Tick; Ring1.PlainForTest = -1; Ring1Save.PathForTest = null; EditorApplication.Exit(code); }
    }
}
