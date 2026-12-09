using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GrandEngine.Look
{
    // ART-IN-1 (Coder 3): batch tools for the five base models.
    //   Probe: every node of each model (batch: -executeMethod GrandEngine.Look.ArtIn1Tools.Probe -quit).
    //   Stills: the home base with all five on, noon and night, in Play (no -quit: it exits itself). Bootstrap reloads the knobs at
    //   Play, so the run needs ring1_art_base 1 in knobs.csv (tools/coder/art_in_stills.sh flips it for the run and puts it back).
    //   Lines start with ART1. Stills: reports/playtest/2026-12-10_artin1_<wide|close>_<noon|night>.png
    [InitializeOnLoad]
    public static class ArtIn1Tools
    {
        static readonly string[] Res = { BaseArt.HomeHeatRes, BaseArt.HopperRes, BaseArt.BunkRes, BaseArt.ScrapRes, BaseArt.PickRes };

        public static void Probe()
        {
            var sb = new StringBuilder();
            foreach (var r in Res)
            {
                var m = Resources.Load<GameObject>(r);
                if (!m) { sb.AppendLine("ART1 MISSING " + r); continue; }
                var go = Object.Instantiate(m); go.transform.SetPositionAndRotation(Vector3.zero, m.transform.rotation); sb.AppendLine($"ART1 root rot {m.transform.rotation.eulerAngles:F1} scale {m.transform.localScale:F3}");
                var b = new Bounds(); bool first = true;
                foreach (var rr in go.GetComponentsInChildren<Renderer>()) { if (first) { b = rr.bounds; first = false; } else b.Encapsulate(rr.bounds); }
                sb.AppendLine($"ART1 {r}: bounds centre {b.center:F3} size {b.size:F3} min {b.min:F3}");
                foreach (var t in go.GetComponentsInChildren<Transform>(true))
                {
                    var mf = t.GetComponent<MeshFilter>(); var rd = t.GetComponent<Renderer>();
                    sb.AppendLine($"ART1   {Path(t, go.transform)}  pos {t.position:F3} rot {t.rotation.eulerAngles:F1} scale {t.lossyScale:F3} up {t.up:F2} fwd {t.forward:F2}" + (rd ? $" mesh {(mf && mf.sharedMesh ? mf.sharedMesh.name : "?")} b {rd.bounds.center:F2}/{rd.bounds.size:F2} mats {string.Join("+", System.Array.ConvertAll(rd.sharedMaterials, x => x ? x.name : "null"))}" : ""));
                }
                Object.DestroyImmediate(go);
            }
            Debug.Log(sb.ToString());
        }
        static string Path(Transform t, Transform root) { var s = t.name; while (t != root && t.parent) { t = t.parent; s = t.name + "/" + s; } return s; }

        // ---- stills ----
        const string Flag = "art1_mode", Stem = "../reports/playtest/2026-12-10_artin1_";
        const int W = 1280, H = 720;
        static readonly string[] Spots = { "wide", "close", "far30" }, Times = { "noon", "night" };
        static string stem2 = ""; static int frames, phase, errors, spot, ti; static string firstError = ""; static double t0;
        static readonly Vector3[] at = new Vector3[3]; static readonly float[] yaw = new float[3], pitch = new float[3], turn = { 0f, 75f, 0f }; // close: the body turned so its right hand faces the camera

        static ArtIn1Tools() { if (SessionState.GetString(Flag, "") != "") Hook(); }
        static void Hook()
        {
            Application.logMessageReceived += (msg, stack, type) => { if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert) { errors++; if (firstError == "") firstError = msg + " | " + stack.Split('\n')[0]; } };
            EditorApplication.update += Step; t0 = EditorApplication.timeSinceStartup;
        }
        public static void Stills()
        {
            EditorSceneManager.OpenScene("Assets/_Game/Graybox.unity");
            SessionState.SetString(Flag, "base"); Hook();
            EditorApplication.delayCall += () => { Debug.Log("ART1 asking for Play"); EditorApplication.isPlaying = true; };
        }
        static void Done(int code) { SessionState.SetString(Flag, ""); Debug.Log("ART1 errors logged in Play: " + errors + (errors > 0 ? " (first: " + firstError + ")" : "")); Debug.Log("ART1 done"); EditorApplication.Exit(code); }
        static void Put(Vector3 p, float y, float pt)
        {
            var en = Engineer.I; var cc = en.GetComponent<CharacterController>(); if (cc) cc.enabled = false;
            p.y = en.transform.position.y; en.transform.position = p; en.transform.rotation = Quaternion.Euler(0f, y + turn[spot], 0f); if (cc) cc.enabled = true;
            Fight.Yaw = y; Fight.Pitch = pt;
        }
        static void When(int i)
        {
            Weather.Set(i == 0 ? 300f : Weather.DayS + 120f);
            Storm.Left = 0f; Storm.ToNext = 600f; if (WeatherLook.I) WeatherLook.I.Storm = 0f;
        }
        static void Refill()
        {
            if (Ring1Mood.I) { var t = Ring1Mood.I.transform.Find("Snow"); var ps = t ? t.GetComponent<ParticleSystem>() : null; if (ps) { ps.Clear(true); ps.Simulate(ps.main.startLifetime.constant, true, true, false); ps.Play(); } }
            foreach (var sp in Object.FindObjectsByType<ParticleSystem>(FindObjectsSortMode.None))
                if (sp.name == "Wx smoke" || sp.name == "Chimney smoke") { sp.Clear(true); if (sp.emission.rateOverTime.constant > 0f) { sp.Simulate(sp.main.startLifetime.constant, true, true, false); sp.Play(); } }
        }
        static void Shoot(string name)
        {
            var cam = IsoCamera.I.GetComponent<Camera>();
            var rt = RenderTexture.GetTemporary(W, H, 24, RenderTextureFormat.ARGB32); var old = cam.targetTexture;
            cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
            var tex = new Texture2D(W, H, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, W, H), 0, 0); tex.Apply();
            RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt);
            System.IO.File.WriteAllBytes(Stem + stem2 + name + ".png", tex.EncodeToPNG());
            var hv = HomeHeat.I != null ? Views.Get(HomeHeat.I.id) as HomeHeatView : null; var pick = Engineer.I ? Engineer.I.transform.Find("Master") : null;
            Debug.Log($"ART1 still {name}: T {Weather.T:0} daylight {Weather.Light:0.00}; home art {(hv && hv.Art)} lit {HomeHeat.I?.Lit} fuel {HomeHeat.I?.FuelK:0.00}; hopper {(Hopper.I != null ? Views.Get(Hopper.I.id)?.GetType().Name : "none")} {Hopper.I?.items.Count}; bunk {(bool)Ring1.BunkArt} pile {(bool)Ring1.ScrapArt}; pick tip {(bool)BaseArt.PickTip} shown {(BaseArt.PickTip && BaseArt.PickTip.gameObject.activeInHierarchy)}");
            Object.Destroy(tex);
        }
        static void Step()
        {
            if (!EditorApplication.isPlaying) { if (EditorApplication.timeSinceStartup - t0 > 150) { Debug.Log("ART1 FAILED: Play did not start"); Done(1); } return; }
            frames++;
            try
            {
                if (Engineer.I) Engineer.I.MineFrame = Time.frameCount; // the pick out in the hand for every shot
                if (phase == 0 && frames > 90)
                {
                    if (!Engineer.I || !IsoCamera.I) { Debug.Log("ART1 FAILED: no player or camera"); Done(1); return; }
                    Knobs.Set("ring1_weather_on", 1f);
                    var args = System.Environment.GetCommandLineArgs();
                    if (System.Array.IndexOf(args, "-art1bilinear") >= 0) { Knobs.Set("ring1_art_bilinear", 1f); stem2 = "bilinear_"; }
                    // -art1knob name=value (any number) and -art1tag <name>: the same shots with knobs changed, named ..._<tag>_...
                    for (int a = 0; a < args.Length - 1; a++)
                    {
                        if (args[a] == "-art1knob") { var kv = args[a + 1].Split('='); Knobs.Set(kv[0], float.Parse(kv[1], System.Globalization.CultureInfo.InvariantCulture)); }
                        if (args[a] == "-art1tag") stem2 = args[a + 1] + "_";
                    }
                    BaseArt.Refilter();
                    if (Engineer.I.CountOf(OreType.Pick) == 0) Engineer.I.carry.Add(OreType.Pick); // you own a pick: it shows while mining
                    if (HomeHeat.I != null) { HomeHeat.I.on = true; HomeHeat.I.burnLeft = Mathf.Max(HomeHeat.I.burnLeft, 600f); }
                    if (Hopper.I != null) { var load = new System.Collections.Generic.List<OreType>(); for (int i = 0; i < Hopper.I.Limit * 6 / 10; i++) load.Add(OreType.Iron); Hopper.I.Pour(load); }
                    // the middle of the five: home heat, bunk (+X), scrap pile (-X, -Z), hopper (-Z)
                    var mid = (Ring1.HomeHeatPos + Ring1.BunkPos + Ring1.ScrapPos + (Hopper.I != null ? Hopper.I.Centre : Ring1.HomeHeatPos)) / 4f;
                    var dir = new Vector3(-0.35f, 0f, 0.94f).normalized;
                    at[0] = mid + dir * 7f; yaw[0] = Mathf.Atan2(-dir.x, -dir.z) * Mathf.Rad2Deg; pitch[0] = 38f;
                    var d2 = new Vector3(0.2f, 0f, 1f).normalized; // close: by the fire, the pick in hand
                    at[1] = Ring1.HomeHeatPos + d2 * 2.6f; yaw[1] = Mathf.Atan2(-d2.x, -d2.z) * Mathf.Rad2Deg + 25f; pitch[1] = 10f;
                    var d3 = new Vector3(-0.6f, 0f, 0.8f).normalized; // ART-IN-2: 30 m out, eye height, facing home (the chimney smoke as a find-home cue)
                    at[2] = Ring1.HomeHeatPos + d3 * 30f; yaw[2] = Mathf.Atan2(-d3.x, -d3.z) * Mathf.Rad2Deg + 14f; pitch[2] = 6f; // turned a little so the body does not hide home
                    Debug.Log($"ART1 base: art {BaseArt.On}, home {Ring1.HomeHeatPos:0.0}, bunk {Ring1.BunkPos:0.0}, pile {Ring1.ScrapPos:0.0}, hopper {(Hopper.I != null ? Hopper.I.Centre : Vector3.zero):0.0}, wake {Ring1.WakePos:0.00}");
                    phase = 1; frames = 0;
                }
                else if (phase == 1 && frames > 4) { Time.timeScale = 0f; phase = 2; frames = 0; spot = 0; ti = 0; When(ti); Put(at[0], yaw[0], pitch[0]); }
                else if (phase == 2 && frames == 3) Refill();
                else if (phase == 2 && frames > (spot == 0 && ti == 0 ? 200 : 14))
                {
                    Shoot(Spots[spot] + "_" + Times[ti]);
                    ti++; if (ti >= Times.Length) { ti = 0; spot++; }
                    if (spot >= Spots.Length) { Done(errors > 0 ? 2 : 0); return; }
                    When(ti); Put(at[spot], yaw[spot], pitch[spot]); frames = 0;
                }
                if (EditorApplication.timeSinceStartup - t0 > 420) { Debug.Log("ART1 FAILED: timeout in phase " + phase); Done(1); }
            }
            catch (System.Exception ex) { Debug.Log("ART1 FAILED: " + ex); Done(1); }
        }
    }
}
