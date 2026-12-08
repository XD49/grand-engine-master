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
        const string Out = "../reports/playtest/2026-12-09_base0b_";
        static int step, frames; static double t0, since; static string tag;
        static bool Waited(double s) => frames >= 30 && EditorApplication.timeSinceStartup - since >= s; // real seconds: batch frames are fast, the camera glides on the clock

        public static void Plain() => Begin(1, "plain");
        public static void Engine() => Begin(0, "engine");
        static void Begin(int plain, string name)
        {
            tag = name; step = 0; frames = 0; shotOut = sawDead = sawWake = false; t0 = EditorApplication.timeSinceStartup;
            EditorSceneManager.OpenScene("Assets/_Game/Graybox.unity");
            Ring1.PlainForTest = plain; IsoCamera.Mode = ViewMode.Third;
            Ring1Save.PathForTest = Path.Combine(Path.GetFullPath("Temp"), "base0_tool_save.json"); if (File.Exists(Ring1Save.PathForTest)) File.Delete(Ring1Save.PathForTest);
            EditorApplication.update += Tick;
            EditorApplication.EnterPlaymode();
        }
        static void Tick()
        {
            if (EditorApplication.timeSinceStartup - t0 > 400) { Debug.Log("BASE0 STILLS timed out at step " + step); Done(3); return; }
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
                Debug.Log($"BASE0 STILLS {tag}: start yaw {Fight.Yaw:0} body yaw {Engineer.I.transform.eulerAngles.y:0} from the fire {(en - Ring1.HomeHeatPos).magnitude:0.0} m, burn {(h == null ? 0f : h.StoveBurnS):0} s a coal");
                if (!Ring1.Plain) { Fight.Yaw = 0f; Fight.Pitch = 12f; }
                step = 1; frames = 0;
            }
            else if (step == 1 && Waited(2)) { Shot(Ring1.Plain ? "third_start" : "third_north"); Stand(new Vector3(0f, 0f, 5f), 180f, 12f); step = 2; frames = 0; } // as the game starts you
            else if (step == 2 && Waited(2)) { Shot("third_5m"); Stand(new Vector3(0f, 0f, -40f), 0f, 6f); step = 3; frames = 0; } // 40 m south: the way home from the ore
            else if (step == 3 && Waited(2)) { Shot("third_40m"); Stand(new Vector3(0f, 0f, 5f), 180f, 12f); IsoCamera.SetMode(ViewMode.Build); step = 4; frames = 0; }
            else if (step == 4 && Waited(4))
            {
                Shot("build"); IsoCamera.SetMode(ViewMode.Third); Stand(new Vector3(0f, 0f, 5f), 180f, 12f);
                if (HomeHeat.I != null) HomeHeat.I.SetFuelS(6f); // almost out
                step = 5; frames = 0;
            }
            else if (step == 5 && Waited(2))
            {
                Shot("third_low");
                if (!Ring1.Plain || HomeHeat.I == null) { Done(0); return; }
                // the fire goes out and the cold starts: stand 5 m south of it (outside the bunk's spot), the game clock x8, a line every 5 game seconds
                Stand(new Vector3(0f, 0f, -5f), 0f, 12f); HomeHeat.I.SetFuelS(10f); Players.Get(0).warm = -1f;
                Time.timeScale = 8f; run0 = Sim.Time; nextLog = 0f; step = 6; frames = 0;
            }
            else if (step == 6)
            {
                var p = Players.Get(0); var h = HomeHeat.I; float t = Sim.Time - run0; var at = Engineer.I.transform.position;
                if (t >= nextLog) { nextLog += 5f; Debug.Log($"BASE0 COLD RUN t {t:0} s: fire lit {h.Lit} fuel {h.FuelS:0.0} s burnt out {h.burntOut} | warm here {Heat.WarmAt(at)} warmth left {p.warm:0.0} s hp {p.hp:0.0} dead {p.Dead} | player at {at:0.0} home fire points {Heat.Points.FindAll(q => q.name == HomeHeat.PointNameC).Count}"); }
                if (!shotOut && !h.Lit && t > 12f) { shotOut = true; Shot("third_out"); Debug.Log($"BASE0 COLD RUN: fire out at t {t:0.0} s"); }
                if (!sawDead && p.Dead) { sawDead = true; deadAt = t; Debug.Log($"BASE0 COLD RUN: the player is down at t {t:0.0} s (hp {p.hp:0.0})"); }
                if (sawDead && !p.Dead && !sawWake) { sawWake = true; wakeAt = t; Debug.Log($"BASE0 COLD RUN: awake again at t {t:0.0} s at {at:0.0}, {(at - Ring1.WakePos).magnitude:0.0} m from the wake spot; warm here {Heat.WarmAt(at)} warmth {p.warm:0.0} hp {p.hp:0.0} fire lit {h.Lit} fuel {h.FuelS:0.0}"); }
                if ((sawWake && t > wakeAt + 60f) || t > 420f) { Time.timeScale = 1f; Debug.Log($"BASE0 COLD RUN end at t {t:0} s: dead seen {sawDead} at {deadAt:0.0}, wake seen {sawWake} at {wakeAt:0.0}; warmth {p.warm:0.0} hp {p.hp:0.0} dead {p.Dead} at {at:0.0}"); Shot("third_after_wake"); Done(0); }
            }
        }
        static float run0, nextLog, deadAt, wakeAt; static bool shotOut, sawDead, sawWake;
        // put the player at a spot measured from the home fire, looking along yaw
        static void Stand(Vector3 fromFire, float yaw, float pitch)
        {
            var en = Engineer.I; var cc = en.GetComponent<CharacterController>(); bool was = cc && cc.enabled; if (cc) cc.enabled = false;
            en.transform.position = Ring1.HomeHeatPos + fromFire; en.transform.rotation = Quaternion.Euler(0f, yaw, 0f); if (cc) cc.enabled = was;
            Fight.Yaw = yaw; Fight.Pitch = pitch;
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
        static void Done(int code) { EditorApplication.update -= Tick; Time.timeScale = 1f; Ring1.SavedPlain = -1; Ring1.PlainForTest = -1; Ring1Save.PathForTest = null; EditorApplication.Exit(code); }
    }
}
