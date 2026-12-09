using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GrandEngine.Look
{
    // PLAY3-FIX (Coder 3): stills, batch Unity in Play (it exits itself). Copied from Look3Tools.
    //   Weather on at noon, the home heat lit, the player 10 m south of home facing out; two raiders out there (14 m and 40 m).
    //   Shots: third (third person), build0 (the build view, ring1_build_sight 0 = before), build1 (1 = after),
    //   cold (third person at a cold spot 60 m out: a drill and a smelter with no heat on the left, the same pair by a lit field
    //   burner on the right). Lines start with P3. Stills: reports/playtest/2026-12-10_play3fix/<shot>.png
    [InitializeOnLoad]
    public static class Play3Tools
    {
        const string Flag = "play3_mode", Dir = "../reports/playtest/2026-12-10_play3fix/";
        const int W = 1280, H = 720;
        static readonly string[] shots = { "third", "build0", "build1", "cold" };
        static int frames, phase, errors, i; static string firstError = ""; static double t0;
        static Play3Tools() { if (SessionState.GetString(Flag, "") != "") Hook(); }
        static void Hook()
        {
            Application.logMessageReceived += (msg, stack, type) => { if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert) { errors++; if (firstError == "") firstError = msg; } };
            EditorApplication.update += Step; t0 = EditorApplication.timeSinceStartup;
        }
        public static void Stills()
        {
            EditorSceneManager.OpenScene("Assets/_Game/Graybox.unity");
            SessionState.SetString(Flag, "on"); Hook();
            EditorApplication.delayCall += () => { Debug.Log("P3 asking for Play"); EditorApplication.isPlaying = true; };
        }
        static void Done(int code) { SessionState.SetString(Flag, ""); Debug.Log("P3 errors logged in Play: " + errors + (errors > 0 ? " (first: " + firstError + ")" : "")); Debug.Log("P3 done"); EditorApplication.Exit(code); }

        static Vector3 dir = new Vector3(0.3f, 0f, -1f).normalized;
        static void Put(Vector3 p, float yaw)
        {
            var en = Engineer.I; var cc = en.GetComponent<CharacterController>(); if (cc) cc.enabled = false;
            p.y = en.transform.position.y; en.transform.position = p; en.transform.rotation = Quaternion.Euler(0f, yaw, 0f); if (cc) cc.enabled = true;
            Fight.Yaw = yaw; Fight.Pitch = 8f;
        }
        static void Set(string s)
        {
            float yaw = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg; // facing away from home
            if (s == "third") { IsoCamera.Mode = ViewMode.Third; Put(Ring1.HomeHeatPos + dir * 10f, yaw); }
            else if (s == "build0" || s == "build1")
            {
                Knobs.Set("ring1_build_sight", s == "build1" ? 1f : 0f); IsoCamera.Mode = ViewMode.Build; IsoCamera.BuildZoom = Knobs.Get("build_zoom_max_m", 70f); // zoomed all the way out
                var fi = typeof(IsoCamera).GetField("focus", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance); // frozen time: put the camera over the player
                if (fi != null) fi.SetValue(IsoCamera.I, Engineer.I.transform.position);
            }
            else if (s == "cold")
            {
                Knobs.Set("ring1_build_sight", 1f); IsoCamera.Mode = ViewMode.Third;
                foreach (var r in new System.Collections.Generic.List<Raider>(Raider.All)) { r.dead = true; if (r.view) Object.Destroy(r.view.gameObject); }
                Time.timeScale = 1f; // the third person camera follows on game time
                var d2 = -dir; var c = Ring1.HomeHeatPos + d2 * 60f; var side = Vector3.Cross(Vector3.up, d2).normalized;
                var t0 = Grid.ToTile(c + d2 * 7f - side * 3f); var t1 = Grid.ToTile(c + d2 * 7f + side * 4f);
                var s0 = Smelter.Make(t0, 0); s0.Take(OreType.Iron, t0); s0.Take(OreType.Coal, t0);
                var s1 = Smelter.Make(t1, 0); s1.Take(OreType.Iron, t1); s1.Take(OreType.Coal, t1);
                var fb = FieldBurner.Make(t1 + new Vector2Int(3, 0)); fb.Take(OreType.Coal, fb.origin); fb.Take(OreType.Coal, fb.origin); fb.Wake(); fb.Tick(0.5f);
                Put(c, Mathf.Atan2(d2.x, d2.z) * Mathf.Rad2Deg); Fight.Pitch = 18f;
                Debug.Log($"P3 cold: left stopped {ColdRule.Stopped(s0)}, right stopped {ColdRule.Stopped(s1)}, burner lit {fb.Lit}");
            }
        }
        static void Shoot(string s)
        {
            var cam = IsoCamera.I.GetComponent<Camera>();
            var rt = RenderTexture.GetTemporary(W, H, 24, RenderTextureFormat.ARGB32); var old = cam.targetTexture;
            cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
            var tex = new Texture2D(W, H, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, W, H), 0, 0); tex.Apply();
            RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt);
            System.IO.Directory.CreateDirectory(Dir);
            System.IO.File.WriteAllBytes(Dir + s + ".png", tex.EncodeToPNG()); Object.Destroy(tex);
            Debug.Log($"P3 still {s}: mode {IsoCamera.Mode}, sight r0 {BuildSight.R0:0.0} r1 {BuildSight.R1:0.0} m, fog {RenderSettings.fogMode} {RenderSettings.fogStartDistance:0.0}-{RenderSettings.fogEndDistance:0.0} d {RenderSettings.fogDensity:0.000}, cold shown {ColdLook.ColdShown}");
        }
        static void Step()
        {
            if (!EditorApplication.isPlaying) { if (EditorApplication.timeSinceStartup - t0 > 150) { Debug.Log("P3 FAILED: Play did not start"); Done(1); } return; }
            frames++;
            try
            {
                if (phase == 0 && frames > 90)
                {
                    if (!Engineer.I || !IsoCamera.I) { Debug.Log("P3 FAILED: no player or camera"); Done(1); return; }
                    Knobs.Set("ring1_weather_on", 1f); Knobs.Set("ring1_look_wash", 1f); Knobs.Set("ring1_look_v2", 1f); Weather.Set(300f); // the play's look Storm.Left = 0f; Storm.ToNext = 600f;
                    var h = HomeHeat.I; if (h != null) { h.on = true; h.burnLeft = Mathf.Max(h.burnLeft, 600f); }
                    var f = Quaternion.Euler(0f, Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg, 0f) * Vector3.forward;
                    var p = Ring1.HomeHeatPos + dir * 10f;
                    Ring1Enemy.Spawn(1, p + f * 14f); Ring1Enemy.Spawn(1, p + f * 40f + Vector3.Cross(Vector3.up, f) * 6f);
                    phase = 1; frames = 0;
                }
                else if (phase == 1 && frames > 4) { Time.timeScale = 0f; phase = 2; frames = 0; i = 0; Set(shots[0]); }
                else if (phase == 2 && frames > (i == 0 ? 200 : 90))
                {
                    Shoot(shots[i]); i++;
                    if (i >= shots.Length) { Done(errors > 0 ? 2 : 0); return; }
                    Set(shots[i]); frames = 0;
                }
                if (EditorApplication.timeSinceStartup - t0 > 600) { Debug.Log("P3 FAILED: timeout in phase " + phase); Done(1); }
            }
            catch (System.Exception ex) { Debug.Log("P3 FAILED: " + ex); Done(1); }
        }
    }
}
