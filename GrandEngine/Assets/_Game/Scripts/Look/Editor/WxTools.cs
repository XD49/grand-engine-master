using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using GrandEngine.Explore;

namespace GrandEngine
{
    // WX-0 (Coder 3): the weather stills, in Play in batch (no -quit: it exits itself):
    //   -executeMethod GrandEngine.WxTools.RunBase      (Graybox: from 20 m with a raider at 8 m, and from 60 m)
    //   -executeMethod GrandEngine.WxTools.RunTerrain   (Ring1_Terrain: aiming up a hill at a raider, and the hill top)
    // Each spot is shot as white day, blizzard and night (ring1_weather_look 1, 2, 0) with the same camera. Lines start with WX0.
    [InitializeOnLoad]
    public static class WxTools
    {
        const string Flag = "wx0_mode", Stem = "../reports/playtest/2026-12-10_wx0_";
        const int W = 1280, H = 720;
        static readonly int[] States = { 1, 2, 0 }; static readonly string[] StateName = { "night", "day", "blizzard" };
        static int frames, phase, errors, spot, si; static string firstError = "", mode = ""; static double t0;
        static Vector3[] at = new Vector3[2]; static float[] yaw = new float[2], pitch = new float[2];

        static WxTools()
        {
            mode = SessionState.GetString(Flag, ""); if (mode == "") return;
            Application.logMessageReceived += (msg, stack, type) => { if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert) { errors++; if (firstError == "") firstError = msg + " | " + stack.Split('\n')[0]; } };
            EditorApplication.update += Step; t0 = EditorApplication.timeSinceStartup;
        }
        public static void RunBase() => Run("base", "Assets/_Game/Graybox.unity");
        public static void RunTerrain() => Run("terrain", Ring1TerrainTools.ScenePath);
        static void Run(string m, string scene)
        {
            EditorSceneManager.OpenScene(scene); mode = m;
            SessionState.SetString(Flag, m); EditorApplication.update += Step; t0 = EditorApplication.timeSinceStartup;
            EditorApplication.delayCall += () => { Debug.Log("WX0 asking for Play: " + m); EditorApplication.isPlaying = true; };
        }
        static void Done(int code) { SessionState.SetString(Flag, ""); Knobs.Set("ring1_weather_look", 0f); Debug.Log("WX0 errors logged in Play: " + errors + (errors > 0 ? " (first: " + firstError + ")" : "")); Debug.Log("WX0 done"); EditorApplication.Exit(code); }

        static void Put(Vector3 p, float y, float pt)
        {
            var en = Engineer.I; var cc = en.GetComponent<CharacterController>(); if (cc) cc.enabled = false;
            p.y = Ground.Y(p) + 0.1f; en.transform.position = p; en.transform.rotation = Quaternion.Euler(0f, y, 0f); if (cc) cc.enabled = true;
            Fight.Yaw = y; Fight.Pitch = pt;
        }
        static Raider Stand(Vector3 p, float facing)
        {
            var r = Ring1Enemy.Spawn(1, p)[0]; r.rot = r.prevRot = r.rootRot = Quaternion.Euler(0f, facing, 0f); return r;
        }
        static Color Mean(Texture2D t, int x0, int y0, int w, int h) { var px = t.GetPixels(x0, y0, w, h); Color s = Color.black; foreach (var p in px) s += p; return s / px.Length; }
        static void Shoot(string name)
        {
            var cam = IsoCamera.I.GetComponent<Camera>();
            var rt = RenderTexture.GetTemporary(W, H, 24, RenderTextureFormat.ARGB32); var old = cam.targetTexture;
            cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
            var tex = new Texture2D(W, H, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, W, H), 0, 0); tex.Apply();
            RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt);
            System.IO.File.WriteAllBytes(Stem + name + ".png", tex.EncodeToPNG());
            Color sky = Mean(tex, 40, H - 60, 200, 40), gnd = Mean(tex, 40, 30, 200, 60), hor = Mean(tex, 40, H / 2 - 40, 200, 80);
            Debug.Log($"WX0 still {name}: fog {RenderSettings.fogStartDistance:0.0}..{RenderSettings.fogEndDistance:0.0} m colour {RenderSettings.fogColor}, ambient {RenderSettings.ambientLight}, sky px {sky.r:0.00} {sky.g:0.00} {sky.b:0.00}, mid-left px {hor.r:0.00} {hor.g:0.00} {hor.b:0.00}, ground px {gnd.r:0.00} {gnd.g:0.00} {gnd.b:0.00}, cam {cam.transform.position:0.0}");
            Object.Destroy(tex);
        }

        static void Step()
        {
            if (!EditorApplication.isPlaying) { if (EditorApplication.timeSinceStartup - t0 > 150) { Debug.Log("WX0 FAILED: Play did not start"); Done(1); } return; }
            frames++;
            try
            {
                if (phase == 0 && frames > 90)
                {
                    if (!Engineer.I || !IsoCamera.I) { Debug.Log("WX0 FAILED: no player or camera"); Done(1); return; }
                    if (mode == "base")
                    {
                        var home = Ring1.HomeHeatPos; var dir = new Vector3(-0.6f, 0f, -0.8f); // the side LOOK-1 looked in from
                        float y = Mathf.Atan2(-dir.x, -dir.z) * Mathf.Rad2Deg;
                        at[0] = home + dir * 20f; yaw[0] = y; pitch[0] = 8f; at[1] = home + dir * 60f; yaw[1] = y; pitch[1] = 6f;
                        var t = Grid.ToTile(home);
                        foreach (var d in new[] { new Vector2Int(-5, -4), new Vector2Int(6, 3) }) if (Grid.At(t + d) == null) FieldMast.Make(t + d);
                        Stand(at[0] - dir * 8f + new Vector3(1.6f, 0f, -1.2f), y + 180f + 25f);
                        Debug.Log($"WX0 base: home fire at {home:0.0} lit {(HomeHeat.I != null && HomeHeat.I.Lit)}, masts {FieldMast.All.Count}, dusk {Ring1Mood.Dusk}, third {IsoCamera.Third}");
                    }
                    else
                    {
                        var tr = Ring1Terrain.I; if (!tr || !tr.Ready) { Debug.Log("WX0 FAILED: terrain scene not ready"); Done(1); return; }
                        var w = tr.Bench.W; var e = Engineer.I.transform.position; float best = 0f; var sl = e;
                        for (float dx = -120f; dx <= 120f; dx += 6f) for (float dz = -120f; dz <= 120f; dz += 6f)
                        {
                            float x = e.x + dx, z = e.z + dz; if (x < 5f || z < 5f || x > w.Size - 5f || z > w.Size - 5f || !w.Free(x, z, 2f)) continue;
                            float s = Mathf.Atan(w.Slope(x, z)) * Mathf.Rad2Deg; if (s > best && s < 28f) { best = s; sl = new Vector3(x, 0f, z); }
                        }
                        var g = new Vector2(w.Sample(sl.x + 1f, sl.z) - w.Sample(sl.x - 1f, sl.z), w.Sample(sl.x, sl.z + 1f) - w.Sample(sl.x, sl.z - 1f));
                        float sy = Mathf.Atan2(g.x, g.y) * Mathf.Rad2Deg; var up = Quaternion.Euler(0f, sy, 0f) * Vector3.forward;
                        at[0] = sl; yaw[0] = sy - 12f; pitch[0] = 2f; Stand(sl + up * 9f, sy + 180f + 25f);
                        at[1] = new Vector3(w.HillTop.x, 0f, w.HillTop.y); var col = tr.Bench.Col;
                        yaw[1] = col != null ? Mathf.Atan2(col.Pos.x - at[1].x, col.Pos.z - at[1].z) * Mathf.Rad2Deg : 0f; pitch[1] = 4f;
                        Debug.Log($"WX0 terrain: slope {best:0} deg at {sl:0}, hill top {at[1]:0}, colossus {(col != null ? (col.Pos - at[1]).magnitude.ToString("0") + " m away" : "none")}");
                    }
                    phase = 1; frames = 0;
                }
                else if (phase == 1 && frames > 4) { Time.timeScale = 0f; phase = 2; frames = 0; spot = 0; si = 0; Knobs.Set("ring1_weather_look", States[0]); Put(at[0], yaw[0], pitch[0]); }
                else if (phase == 2 && frames > 14)
                {
                    Shoot((mode == "base" ? "A" : "B") + (spot + 1) + "_" + StateName[States[si]]);
                    si++; if (si >= States.Length) { si = 0; spot++; }
                    if (spot >= 2) { Done(errors > 0 ? 2 : 0); return; }
                    Knobs.Set("ring1_weather_look", States[si]); Put(at[spot], yaw[spot], pitch[spot]); frames = 0;
                }
                if (EditorApplication.timeSinceStartup - t0 > 420) { Debug.Log("WX0 FAILED: timeout in phase " + phase); Done(1); }
            }
            catch (System.Exception ex) { Debug.Log("WX0 FAILED: " + ex); Done(1); }
        }
    }
}
