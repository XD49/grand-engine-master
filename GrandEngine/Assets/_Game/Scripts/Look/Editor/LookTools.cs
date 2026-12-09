using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GrandEngine
{
    // LOOK-1 (Coder 3): stills and the frame cost of ring1_look_v2, taken in the REAL game in Play mode. Batch (no -quit: it exits itself):
    //   -executeMethod GrandEngine.LookTools.Run
    // It opens Graybox, enters Play, sets a small scene at the base (a mast, chests, two raiders), freezes time, then shoots the same
    // four views with the knob 0 and 1 and times 60 renders of view B with each. Every line it logs starts with LOOK1.
    [InitializeOnLoad]
    public static class LookTools
    {
        const string Flag = "look1_run", Stem = "../reports/playtest/2026-12-09_look1_";
        const int W = 1280, H = 720;
        static int frames, phase, errors; static string firstError = ""; static double t0; static int shot, knob;
        static readonly string[] Names = { "a_base", "b_fire_lamp_raiders", "c_chest_open_ground", "d_wide_60m" };

        static LookTools()
        {
            if (!SessionState.GetBool(Flag, false)) return;
            Application.logMessageReceived += (msg, stack, type) => { if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert) { errors++; if (firstError == "") firstError = msg; } };
            EditorApplication.update += Step; t0 = EditorApplication.timeSinceStartup;
        }

        public static void Run()
        {
            EditorSceneManager.OpenScene("Assets/_Game/Graybox.unity");
            SessionState.SetBool(Flag, true); EditorApplication.update += Step; t0 = EditorApplication.timeSinceStartup;
            EditorApplication.delayCall += () => { Debug.Log("LOOK1 asking for Play"); EditorApplication.isPlaying = true; };
        }

        static void Done(int code) { SessionState.SetBool(Flag, false); Debug.Log("LOOK1 errors logged in Play: " + errors + (errors > 0 ? " (first: " + firstError + ")" : "")); Debug.Log("LOOK1 done"); EditorApplication.Exit(code); }

        static Vector3 home; static int ci; static readonly double[] sum = new double[2]; static readonly int[] cnt = new int[2];
        static void Step()
        {
            if (!EditorApplication.isPlaying) { if (EditorApplication.timeSinceStartup - t0 > 150) { Debug.Log("LOOK1 FAILED: Play did not start"); Done(1); } return; }
            frames++;
            try
            {
                if (phase == 0 && frames > 60)
                {
                    if (!Engineer.I || !IsoCamera.I) { Debug.Log("LOOK1 FAILED: no player or camera"); Done(1); return; }
                    home = Ring1.HomeHeatPos; var t = Grid.ToTile(home);
                    foreach (var d in new[] { new Vector2Int(-5, -4), new Vector2Int(6, 3) }) if (Grid.At(t + d) == null) FieldMast.Make(t + d);
                    foreach (var d in new[] { new Vector2Int(-3, -6), new Vector2Int(-9, -2), new Vector2Int(3, -9), new Vector2Int(-12, -12), new Vector2Int(-20, -6), new Vector2Int(-30, -14) }) if (Grid.At(t + d) == null) Chest.Make(t + d);
                    Ring1Enemy.Spawn(2, home + new Vector3(-9f, 0f, -11f), 3f);
                    Debug.Log($"LOOK1 scene: home fire at {home:0.0} lit {(HomeHeat.I != null && HomeHeat.I.Lit)}, masts {FieldMast.All.Count}, raiders {Raider.All.Count}, dusk {Ring1Mood.Dusk}, view third {IsoCamera.Third}");
                    Debug.Log($"LOOK1 fog on {RenderSettings.fog} mode {RenderSettings.fogMode} colour {RenderSettings.fogColor}");
                    phase = 1; frames = 0;
                }
                else if (phase == 1 && frames > 20) { Time.timeScale = 0f; phase = 2; frames = 0; shot = 0; knob = 0; Pose(); }
                else if (phase == 2 && frames > 12) // the camera has settled on this view with this knob: shoot it
                {
                    var cam = IsoCamera.I.GetComponent<Camera>();
                    if (shot == 3) { var c = home + new Vector3(-2f, 0f, 2f); cam.transform.position = c + new Vector3(-42f, 7f, -42f); cam.transform.rotation = Quaternion.LookRotation(c + Vector3.up * 2f - cam.transform.position); }
                    Shoot(cam, Stem + Names[shot] + "_k" + knob + ".png");
                    Debug.Log($"LOOK1 shot {Names[shot]} knob {knob}: fog {RenderSettings.fogStartDistance:0.0}..{RenderSettings.fogEndDistance:0.0} m, far clip {cam.farClipPlane:0}, pools {(LookV2.I ? LookV2.I.Pools : -1)}, cam {cam.transform.position:0.0}");
                    knob++; if (knob > 1) { knob = 0; shot++; }
                    if (shot >= Names.Length) { phase = 3; ci = 0; shot = 1; knob = 0; }
                    Pose(); frames = 0;
                }
                else if (phase == 3 && frames > 12) // the cost: view B, knob 0 and 1 in turn, four rounds each (the first round is warm-up)
                {
                    double ms = Cost(IsoCamera.I.GetComponent<Camera>()); if (ci >= 2) { sum[knob] += ms; cnt[knob]++; }
                    Debug.Log($"LOOK1 cost round {ci / 2} knob {knob}: {ms:0.00} ms a render");
                    ci++; knob = ci % 2;
                    if (ci >= 10) { Debug.Log($"LOOK1 cost mean of 4 rounds (60 renders each, view B, 1920x1080, read back): knob 0 {sum[0] / cnt[0]:0.00} ms, knob 1 {sum[1] / cnt[1]:0.00} ms"); Knobs.Set("ring1_look_v2", 0f); Done(errors > 0 ? 2 : 0); return; }
                    Pose(); frames = 0;
                }
                if (EditorApplication.timeSinceStartup - t0 > 420) { Debug.Log("LOOK1 FAILED: timeout in phase " + phase); Done(1); }
            }
            catch (System.Exception e) { Debug.Log("LOOK1 FAILED: " + e); Done(1); }
        }

        // the player and the view for a shot (third person: the game's own camera follows)
        static void Pose()
        {
            Knobs.Set("ring1_look_v2", knob);
            var en = Engineer.I; Vector3 p; float yaw, pitch = 8f;
            if (shot == 0) { p = home + new Vector3(-14f, 0f, -16f); yaw = 40f; }        // from outside the base, in at the buildings and the far side
            else if (shot == 1) { p = home + new Vector3(-1f, 0f, -5f); yaw = -55f; pitch = 12f; } // the fire at the right, a mast, the two raiders out front
            else if (shot == 2) { p = home + new Vector3(-20f, 0f, -4.6f); yaw = 270f; pitch = 10f; } // behind a chest, the open ground and the horizon
            else { p = home + new Vector3(-3f, 0f, -3f); yaw = 45f; }
            var cc = en.GetComponent<CharacterController>(); if (cc) cc.enabled = false;
            en.transform.position = p; en.transform.rotation = Quaternion.Euler(0f, yaw, 0f); if (cc) cc.enabled = true;
            Fight.Yaw = yaw; Fight.Pitch = pitch;
        }

        static void Shoot(Camera cam, string path)
        {
            var rt = RenderTexture.GetTemporary(W, H, 24, RenderTextureFormat.ARGB32); var old = cam.targetTexture;
            cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
            var tex = new Texture2D(W, H, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, W, H), 0, 0); tex.Apply();
            RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt);
            System.IO.File.WriteAllBytes(path, tex.EncodeToPNG()); Object.Destroy(tex);
        }

        static double Cost(Camera cam)
        {
            var rt = RenderTexture.GetTemporary(1920, 1080, 24, RenderTextureFormat.ARGB32); var old = cam.targetTexture; cam.targetTexture = rt;
            var px = new Texture2D(4, 4, TextureFormat.RGB24, false);
            for (int i = 0; i < 10; i++) { cam.Render(); RenderTexture.active = rt; px.ReadPixels(new Rect(0, 0, 4, 4), 0, 0); }
            var sw = System.Diagnostics.Stopwatch.StartNew();
            for (int i = 0; i < 60; i++) { cam.Render(); RenderTexture.active = rt; px.ReadPixels(new Rect(0, 0, 4, 4), 0, 0); }
            sw.Stop(); RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt); Object.Destroy(px);
            return sw.Elapsed.TotalMilliseconds / 60.0;
        }
    }
}
