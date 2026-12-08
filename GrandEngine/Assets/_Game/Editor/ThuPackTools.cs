using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GrandEngine.EditorTools
{
    // THU-PACK: the real game in batch on a PLAIN start with the heavy ON, through a full cycle to the third raid on home (clock x8).
    // The tool stands in for the player: it keeps the fire fed and kills the normal raiders 30 m out; it never touches the heavy.
    //   Unity -batchmode -projectPath GrandEngine -executeMethod GrandEngine.EditorTools.ThuPackTools.Run   (no -quit)
    public static class ThuPackTools
    {
        const string Out = "../reports/playtest/2026-12-09_thupack_";
        static int step, frames, raids, killed; static double t0, since; static float nextLog; static Raider hv; static bool atFire, stood;
        static bool Waited(double s) => frames >= 20 && EditorApplication.timeSinceStartup - since >= s;

        public static void Run()
        {
            step = 0; frames = 0; raids = 0; killed = 0; hv = null; atFire = stood = false; t0 = EditorApplication.timeSinceStartup;
            EditorSceneManager.OpenScene("Assets/_Game/Graybox.unity"); IsoCamera.Mode = ViewMode.Third; Ring1.PlainForTest = 1;
            Ring1Save.PathForTest = Path.Combine(Path.GetFullPath("Temp"), "thupack_tool_save.json"); if (File.Exists(Ring1Save.PathForTest)) File.Delete(Ring1Save.PathForTest);
            EditorApplication.update += Tick; EditorApplication.EnterPlaymode();
        }
        static void OnCame(Ring1Visits.Site s)
        {
            raids++; int h = 0, n = 0; foreach (var r in Raider.All) { if (r.dead) continue; if (r.heavy) { h++; hv = r; } else n++; }
            Debug.Log($"PACK RAID {raids} at play {Ring1Visits.PlayT:0} s: home raid {Ring1Heavy.HomeVisits}, raiders {n}, heavies {h}, site {(s.at - Ring1.HomeHeatPos).magnitude:0.0} m from the fire");
        }
        static void Tick()
        {
            if (EditorApplication.timeSinceStartup - t0 > 520) { Debug.Log($"PACK TOOL timed out at step {step}, play {Ring1Visits.PlayT:0} s, raids {raids}"); Done(3); return; }
            if (!EditorApplication.isPlaying || !IsoCamera.I || !Engineer.I) return;
            if (frames++ == 0) since = EditorApplication.timeSinceStartup;
            var fire = Ring1.HomeHeatPos; fire.y = 0f; var home = HomeHeat.I;
            if (step == 0 && Waited(3))
            {
                Knobs.Set("ring1_heavy_on", 1); Ring1Visits.Came += OnCame;
                Debug.Log($"PACK TOOL: plain {Ring1.Plain}, heavy on {Ring1Heavy.On}, heavy hp {Ring1Heavy.Hp}, fire lit {home != null && home.Lit}, first raid at {Ring1Visits.FirstS} s, then every {Ring1Visits.IntervalS(10f)} s");
                Stand(fire + new Vector3(0f, 0f, -45f), 0f, 8f); var p = Engineer.I.transform.position; // the scale picture: south of the base looking north (their lit side), the clock stopped
                var a = Ring1Heavy.Spawn(p + new Vector3(2.5f, 0f, 7f)); a.rot = Quaternion.Euler(0f, -90f, 0f);
                var w = Ring1Enemy.Spawn(1, p + new Vector3(-3f, 0f, 6f))[0]; w.rot = Quaternion.Euler(0f, -90f, 0f); Next();
            }
            else if (step == 1 && frames >= 3) { Time.timeScale = 0f; Next(); }
            else if (step == 2 && Waited(2))
            {
                Shot("grey_beside_a_raider");
                foreach (var r in Raider.All.ToArray()) for (int i = 0; i < 4 && !r.dead; i++) Sides.Hit(r, 999f, Vector3.forward, null); // the two models go
                Stand(Ring1.WakePos, 270f, 10f); Time.timeScale = 8f; Next();
            }
            else if (step == 3)
            {
                if (home != null && home.Alive && home.FuelS < 60f) home.SetFuelS(90f);                 // the player's coal, stood in for
                foreach (var r in Raider.All.ToArray())                                                                  // the player's gun, stood in for
                    if (!r.heavy && !r.dead && (r.pos - fire).magnitude < 30f) { for (int i = 0; i < 4 && !r.dead; i++) Sides.Hit(r, 999f, Vector3.forward, null); killed++; }
                if (hv == null) return;
                float d = (hv.pos - fire).magnitude; var dir = (hv.home - fire).normalized; var side = new Vector3(-dir.z, 0f, dir.x);
                if (!stood && d < 40f) { stood = true; var at = fire - dir * 4f + side * 4f; var look = fire + dir * 2f - at; Stand(at, Mathf.Atan2(look.x, look.z) * Mathf.Rad2Deg, 8f); }
                if (Ring1Visits.PlayT >= nextLog) { nextLog = Ring1Visits.PlayT + 10f; Debug.Log($"PACK WALK play {Ring1Visits.PlayT:0} s: heavy {d:0.0} m from the fire, hp {hv.hp}, fire {(home != null && home.Alive ? "standing, hp " + home.hp : "broken")}, leaving {hv.r1Leaving}, player hp {Engineer.I.hp}"); }
                if (!atFire && d < 6f) { atFire = true; Shot("at_the_plain_fire"); }
                if (hv.dead || !Raider.All.Contains(hv))
                {
                    Shot("after");
                    Debug.Log($"PACK END play {Ring1Visits.PlayT:0} s: raids {raids}, normal raiders killed by the tool {killed}, heavy gone back into the fog {hv.r1Leaving}, fire {(home != null && home.Alive ? "standing" : "broken")}, warm at the fire {Heat.WarmAt(fire + Vector3.right * 2f)}, player hp {Engineer.I.hp}");
                    Done(0);
                }
            }
        }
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
        static void Done(int code) { EditorApplication.update -= Tick; Ring1Visits.Came -= OnCame; Time.timeScale = 1f; Ring1.SavedPlain = -1; Ring1.PlainForTest = -1; Ring1Save.PathForTest = null; EditorApplication.Exit(code); }
    }
}
