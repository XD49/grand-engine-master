using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GrandEngine.EditorTools
{
    // HEAVY-1 stills and a real walk, from the game played in batch (editor closed, NO -quit: the tool exits by itself):
    //   Unity -batchmode -projectPath GrandEngine -executeMethod GrandEngine.EditorTools.HeavyTools.Run
    // Own save path (the real save is not touched). Shots: the heavy beside a raider and the player (clock stopped), then the heavy
    // sent from 80 m at the home fire with the game clock x8: the log says when it gets there and when the fire breaks.
    public static class HeavyTools
    {
        const string Out = "../reports/playtest/2026-12-09_heavy1_";
        static int step, frames; static double t0, since; static float run0, nextLog; static Raider hv; static Vector3 from;
        static bool Waited(double s) => frames >= 20 && EditorApplication.timeSinceStartup - since >= s;

        public static void Run()
        {
            step = 0; frames = 0; t0 = EditorApplication.timeSinceStartup;
            EditorSceneManager.OpenScene("Assets/_Game/Graybox.unity"); IsoCamera.Mode = ViewMode.Third;
            Ring1Save.PathForTest = Path.Combine(Path.GetFullPath("Temp"), "heavy_tool_save.json"); if (File.Exists(Ring1Save.PathForTest)) File.Delete(Ring1Save.PathForTest);
            EditorApplication.update += Tick; EditorApplication.EnterPlaymode();
        }
        static void Tick()
        {
            if (EditorApplication.timeSinceStartup - t0 > 300) { Debug.Log("HEAVY TOOL timed out at step " + step); Done(3); return; }
            if (!EditorApplication.isPlaying || !IsoCamera.I || !Engineer.I) return;
            if (frames++ == 0) since = EditorApplication.timeSinceStartup;
            var fire = Ring1.HomeHeatPos;
            if (step == 0 && Waited(3))
            {
                Stand(fire + new Vector3(0f, 0f, -30f), 180f, 8f); var p = Engineer.I.transform.position; // south of the base, looking south at them
                hv = Ring1Heavy.Spawn(p + new Vector3(-2.5f, 0f, -7f)); hv.rot = Quaternion.Euler(0f, 90f, 0f);
                var w = Ring1Enemy.Spawn(1, p + new Vector3(3f, 0f, -6f))[0]; w.rot = Quaternion.Euler(0f, 90f, 0f);
                Debug.Log($"HEAVY TOOL: heavy hp {hv.hp} (raider {w.hp} + plates {w.Armour}), size {Ring1Heavy.Size}, speed {Ring1Heavy.Speed}, kill {Ring1Heavy.KillS(Ring1Heavy.Hp):0.0} s, fire at {fire}");
                Next();
            }
            else if (step == 1 && frames >= 3) { Time.timeScale = 0f; Next(); }       // both are drawn: stop the clock so they stand for the picture
            else if (step == 2 && Waited(2)) { Shot("scale"); Fight.Yaw = 150f; Fight.Pitch = 14f; Next(); }
            else if (step == 3 && Waited(2))
            {
                Shot("scale_b");
                foreach (var r in Raider.All.ToArray()) if (!r.heavy) for (int i = 0; i < 4 && !r.dead; i++) Sides.Hit(r, 999f, Vector3.forward, null); // plates first, then the body // the raider goes; the heavy walks
                from = fire + new Vector3(0f, 0f, -80f); hv.pos = hv.prevPos = from; hv.home = from;
                Stand(fire + new Vector3(7f, 0f, -9f), -38f, 10f); Time.timeScale = 8f; run0 = Sim.Time; nextLog = 0f; Next(); // beside its line, looking at the fire
            }
            else if (step == 4)
            {
                float t = Sim.Time - run0, d = (hv.pos - fire).magnitude; var h = HomeHeat.I;
                if (t >= nextLog) { nextLog += 5f; Debug.Log($"HEAVY WALK t {t:0} s: {d:0.0} m from the fire, off its line {Mathf.Abs(hv.pos.x - from.x):0.00} m, hp {hv.hp:0}, fire {(h == null ? "gone" : h.wrecked ? "wrecked" : "hp " + h.hp.ToString("0"))}, player hp {Players.Get(0).hp:0}, leaving {hv.r1Leaving}"); }
                if (shots == 0 && d < 9f) { shots = 1; Shot("at_the_fire"); }
                if (hv.r1Leaving || hv.dead || t > 120f) { Debug.Log($"HEAVY WALK end at t {t:0.0} s: fire {(h == null || h.wrecked ? "broken" : "standing")}, leaving {hv.r1Leaving}"); Shot("after"); Done(0); }
            }
        }
        static int shots;
        static void Next() { step++; frames = 0; }
        static void Stand(Vector3 at, float yaw, float pitch)
        {
            var en = Engineer.I; var cc = en.GetComponent<CharacterController>(); bool was = cc && cc.enabled; if (cc) cc.enabled = false;
            en.transform.position = at; en.transform.rotation = Quaternion.Euler(0f, yaw, 0f); if (cc) cc.enabled = was; Fight.Yaw = yaw; Fight.Pitch = pitch;
        }
        static void Shot(string view)
        {
            var cam = IsoCamera.I.GetComponent<Camera>(); const int W = 1280, H = 720;
            var rt = new RenderTexture(W, H, 24); var was = cam.targetTexture; cam.targetTexture = rt; cam.Render();
            RenderTexture.active = rt; var tex = new Texture2D(W, H, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, W, H), 0, 0); tex.Apply();
            RenderTexture.active = null; cam.targetTexture = was;
            File.WriteAllBytes(Out + view + ".png", tex.EncodeToPNG()); Object.DestroyImmediate(tex); rt.Release();
        }
        static void Done(int code) { EditorApplication.update -= Tick; Time.timeScale = 1f; Ring1Save.PathForTest = null; shots = 0; EditorApplication.Exit(code); }
    }
}
