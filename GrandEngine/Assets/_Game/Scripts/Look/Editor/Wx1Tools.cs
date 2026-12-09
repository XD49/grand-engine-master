using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GrandEngine
{
    // WX-1 (Coder 3): stills of the weather system in the ring 1 base, in Play in batch (no -quit: it exits itself):
    //   -executeMethod GrandEngine.Wx1Tools.Run
    // ring1_weather_on 1; two spots (from 20 m with a raider 8 m in front, and from 60 m), each at noon, the evening turn
    // (half way), night and a day blizzard, same camera per spot. Time is frozen; the clock and the storm are set by hand.
    // Lines start with WX1. Stills: reports/playtest/2026-12-10_wx1_<A1|A2>_<state>.png
    [InitializeOnLoad]
    public static class Wx1Tools
    {
        const string Flag = "wx1_mode", Stem = "../reports/playtest/2026-12-10_wx1_";
        const int W = 1280, H = 720;
        static readonly string[] Names = { "noon", "evening", "night", "day_blizzard" };
        static string stem2 = "";
        static int frames, phase, errors, spot, si; static string firstError = ""; static double t0;
        static readonly Vector3[] at = new Vector3[2]; static readonly float[] yaw = new float[2], pitch = new float[2];

        static Wx1Tools()
        {
            if (SessionState.GetString(Flag, "") == "") return;
            Hook();
        }
        static void Hook()
        {
            Application.logMessageReceived += (msg, stack, type) => { if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert) { errors++; if (firstError == "") firstError = msg + " | " + stack.Split('\n')[0]; } };
            EditorApplication.update += Step; t0 = EditorApplication.timeSinceStartup;
        }
        public static void Run()
        {
            EditorSceneManager.OpenScene("Assets/_Game/Graybox.unity");
            SessionState.SetString(Flag, "base"); Hook();
            EditorApplication.delayCall += () => { Debug.Log("WX1 asking for Play"); EditorApplication.isPlaying = true; };
        }
        static void Done(int code) { SessionState.SetString(Flag, ""); Debug.Log("WX1 errors logged in Play: " + errors + (errors > 0 ? " (first: " + firstError + ")" : "")); Debug.Log("WX1 done"); EditorApplication.Exit(code); }

        static void Put(Vector3 p, float y, float pt)
        {
            var en = Engineer.I; var cc = en.GetComponent<CharacterController>(); if (cc) cc.enabled = false;
            p.y = en.transform.position.y; en.transform.position = p; en.transform.rotation = Quaternion.Euler(0f, y, 0f); if (cc) cc.enabled = true;
            Fight.Yaw = y; Fight.Pitch = pt;
        }
        static void State(int i)
        {
            switch (i)
            {
                case 0: Weather.Set(300f); break;                                   // noon
                case 1: Weather.Set(Weather.DayS - Weather.TurnS * 0.5f); break;    // half way through the evening turn
                case 2: Weather.Set(Weather.DayS + 120f); break;                    // night
                default: Weather.Set(300f); break;                                  // a day blizzard
            }
            bool storm = i == 3; Storm.Left = storm ? 200f : 0f; Storm.ToNext = storm ? -1f : 600f;
            if (WeatherLook.I) WeatherLook.I.Storm = storm ? 1f : 0f; // frozen time: no easing
        }
        static void Refill()
        {
            if (!Ring1Mood.I) return; var t = Ring1Mood.I.transform.Find("Snow"); var ps = t ? t.GetComponent<ParticleSystem>() : null; if (!ps) return;
            ps.Clear(true); ps.Simulate(ps.main.startLifetime.constant, true, true, false); ps.Play();
            // time is frozen for the stills: run each smoke column (WX-1 part 2) through its life so the plume stands
            foreach (var sp in Object.FindObjectsByType<ParticleSystem>(FindObjectsSortMode.None))
                if (sp.name == "Wx smoke") { sp.Clear(true); if (sp.emission.rateOverTime.constant > 0f) { sp.Simulate(sp.main.startLifetime.constant, true, true, false); sp.Play(); } }
        }
        static Color Mean(Texture2D t, int x0, int y0, int w, int h) { var px = t.GetPixels(x0, y0, w, h); Color s = Color.black; foreach (var p in px) s += p; return s / px.Length; }
        static void Shoot(string name)
        {
            var cam = IsoCamera.I.GetComponent<Camera>();
            var rt = RenderTexture.GetTemporary(W, H, 24, RenderTextureFormat.ARGB32); var old = cam.targetTexture;
            cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
            var tex = new Texture2D(W, H, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, W, H), 0, 0); tex.Apply();
            RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt);
            System.IO.File.WriteAllBytes(Stem + stem2 + name + ".png", tex.EncodeToPNG());
            Color sky = Mean(tex, 40, H - 60, 200, 40), gnd = Mean(tex, 40, 30, 200, 60);
            var wl = WeatherLook.I;
            Debug.Log($"WX1 still {name}: T {Weather.T:0} s daylight {Weather.Light:0.00} storm {(wl ? wl.Storm : -1f):0.00}, fog {RenderSettings.fogStartDistance:0.0}..{RenderSettings.fogEndDistance:0.0} m colour {RenderSettings.fogColor}, ambient {RenderSettings.ambientLight}, sky px {sky.r:0.00} {sky.g:0.00} {sky.b:0.00}, ground px {gnd.r:0.00} {gnd.g:0.00} {gnd.b:0.00}, cold x{Weather.ColdMult:0.0}, wind {WeatherLook.WindSound:0.00}");
            Object.Destroy(tex);
        }

        static void Step()
        {
            if (!EditorApplication.isPlaying) { if (EditorApplication.timeSinceStartup - t0 > 150) { Debug.Log("WX1 FAILED: Play did not start"); Done(1); } return; }
            frames++;
            try
            {
                if (phase == 0 && frames > 90)
                {
                    if (!Engineer.I || !IsoCamera.I) { Debug.Log("WX1 FAILED: no player or camera"); Done(1); return; }
                    bool off = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-wx1off") >= 0; // a control run: the same frames with the weather off
                    Knobs.Set("ring1_weather_on", off ? 0f : 1f); if (off) stem2 = "off_";
                    var home = Ring1.HomeHeatPos; var dir = new Vector3(-0.6f, 0f, -0.8f); // the side LOOK-1 and WX-0 looked in from
                    float y = Mathf.Atan2(-dir.x, -dir.z) * Mathf.Rad2Deg;
                    at[0] = home + dir * 20f; yaw[0] = y; pitch[0] = 8f; at[1] = home + dir * 60f; yaw[1] = y; pitch[1] = 6f;
                    if (HomeHeat.I != null) { HomeHeat.I.on = true; HomeHeat.I.burnLeft = Mathf.Max(HomeHeat.I.burnLeft, 600f); } // lit: smoke by day, fire by night
                    var t = Grid.ToTile(home);
                    foreach (var d in new[] { new Vector2Int(-5, -4), new Vector2Int(6, 3) }) if (Grid.At(t + d) == null) FieldMast.Make(t + d);
                    var r = Ring1Enemy.Spawn(1, at[0] - dir * 8f + new Vector3(1.6f, 0f, -1.2f))[0]; r.rot = r.prevRot = r.rootRot = Quaternion.Euler(0f, y + 180f + 25f, 0f);
                    Debug.Log($"WX1 base: home fire at {home:0.0}, weather on {Weather.On}, look {(WeatherLook.I != null)}, cycle {Weather.CycleS:0} s");
                    phase = 1; frames = 0;
                }
                else if (phase == 1 && frames > 4) { Time.timeScale = 0f; phase = 2; frames = 0; spot = 0; si = 0; State(si); Put(at[0], yaw[0], pitch[0]); }
                else if (phase == 2 && frames == 3) Refill();
                else if (phase == 2 && frames > (spot == 0 && si == 0 ? 200 : 14)) // the first shot waits: relighting the fire flashes the warm area for a moment
                {
                    Shoot("A" + (spot + 1) + "_" + Names[si]);
                    si++; if (si >= Names.Length) { si = 0; spot++; }
                    if (spot >= 2) { Done(errors > 0 ? 2 : 0); return; }
                    State(si); Put(at[spot], yaw[spot], pitch[spot]); frames = 0;
                }
                if (EditorApplication.timeSinceStartup - t0 > 420) { Debug.Log("WX1 FAILED: timeout in phase " + phase); Done(1); }
            }
            catch (System.Exception ex) { Debug.Log("WX1 FAILED: " + ex); Done(1); }
        }
    }
}
