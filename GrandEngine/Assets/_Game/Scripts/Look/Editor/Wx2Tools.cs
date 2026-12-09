using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GrandEngine.Look
{
    // WX-2 (Coder 3): find-home stills, batch Unity in Play (no -quit: it exits itself). Copied from ArtIn1Tools.Stills.
    //   Clear weather: noon and night, 30 m facing home, lit. Blizzard: day and night x lit and out x 40/30/20/15/10 m facing home.
    //   The fire cue is on (wx_fire_cue_on 1) unless -wx2knob wx_fire_cue_on=0; -wx2knob name=value (any number), -wx2tag <name>.
    //   Bootstrap reloads knobs.csv at Play, so ring1_art_base must be 1 in the file for the model (tools/coder/wx2_stills.sh).
    //   Lines start with WX2. Stills: reports/playtest/2026-12-09_wx2_[<tag>_]<clear|bliz>_<day|night>_<lit|out>_<d>m.png
    [InitializeOnLoad]
    public static class Wx2Tools
    {
        const string Flag = "wx2_mode", Stem = "../reports/playtest/2026-12-09_wx2_";
        const int W = 1280, H = 720;
        struct Shot { public bool storm, night, lit; public float d; public string Name => $"{(storm ? "bliz" : "clear")}_{(night ? "night" : "day")}_{(lit ? "lit" : "out")}_{d:0}m"; }
        static Shot[] shots;
        static string tag = ""; static int frames, phase, errors, i; static string firstError = ""; static double t0; static Vector3 dir;

        static Wx2Tools() { if (SessionState.GetString(Flag, "") != "") Hook(); }
        static void Hook()
        {
            Application.logMessageReceived += (msg, stack, type) => { if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert) { errors++; if (firstError == "") firstError = msg + " | " + stack.Split('\n')[0]; } };
            EditorApplication.update += Step; t0 = EditorApplication.timeSinceStartup;
        }
        public static void Stills()
        {
            EditorSceneManager.OpenScene("Assets/_Game/Graybox.unity");
            SessionState.SetString(Flag, "on"); Hook();
            EditorApplication.delayCall += () => { Debug.Log("WX2 asking for Play"); EditorApplication.isPlaying = true; };
        }
        static void Done(int code) { SessionState.SetString(Flag, ""); Debug.Log("WX2 errors logged in Play: " + errors + (errors > 0 ? " (first: " + firstError + ")" : "")); Debug.Log("WX2 done"); EditorApplication.Exit(code); }

        static void Build()
        {
            var l = new System.Collections.Generic.List<Shot>();
            l.Add(new Shot { night = false, lit = true, d = 30f }); l.Add(new Shot { night = true, lit = true, d = 30f });
            foreach (var n in new[] { false, true }) foreach (var lit in new[] { true, false }) foreach (var d in new[] { 40f, 30f, 20f, 15f, 10f })
                l.Add(new Shot { storm = true, night = n, lit = lit, d = d });
            shots = l.ToArray();
        }
        static void Set(Shot s)
        {
            Weather.Set(s.night ? Weather.DayS + 120f : 300f);
            if (s.storm) { Storm.Left = 600f; Storm.ToNext = -1f; } else { Storm.Left = 0f; Storm.ToNext = 600f; }
            if (WeatherLook.I) WeatherLook.I.Storm = s.storm ? 1f : 0f; // timeScale 0: no easing, the look is set
            var h = HomeHeat.I;
            if (h != null) { if (s.lit) { h.on = true; h.burnLeft = Mathf.Max(h.burnLeft, 600f); } else { h.on = false; h.burnLeft = 0f; h.items.Clear(); } }
            // the player d m out, facing home, turned a little so the body does not hide it
            var en = Engineer.I; var cc = en.GetComponent<CharacterController>(); if (cc) cc.enabled = false;
            var p = Ring1.HomeHeatPos + dir * s.d; p.y = en.transform.position.y; en.transform.position = p;
            float yaw = Mathf.Atan2(-dir.x, -dir.z) * Mathf.Rad2Deg; en.transform.rotation = Quaternion.Euler(0f, yaw, 0f); if (cc) cc.enabled = true;
            Fight.Yaw = yaw + (s.d >= 15f ? 20f : 26f); Fight.Pitch = 6f;
        }
        static void Refill()
        {
            if (Ring1Mood.I) { var t = Ring1Mood.I.transform.Find("Snow"); var ps = t ? t.GetComponent<ParticleSystem>() : null; if (ps) { ps.Clear(true); ps.Simulate(ps.main.startLifetime.constant, true, true, false); ps.Play(); } }
            foreach (var sp in Object.FindObjectsByType<ParticleSystem>(FindObjectsSortMode.None))
                if (sp.name == "Wx smoke" || sp.name == "Chimney smoke")
                {
                    var cs = sp.GetComponent<ChimneySmoke>(); if (cs) cs.Tick();
                    sp.Clear(true); if (sp.emission.rateOverTime.constant > 0f) { sp.Simulate(sp.main.startLifetime.constant, true, true, false); sp.Play(); }
                }
        }
        static bool debug;
        static void Shoot(Shot s)
        {
            if (debug)
                foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None))
                    if (r.enabled && r.gameObject.activeInHierarchy && r.sharedMaterial && (r.sharedMaterial.renderQueue >= 2450 || r.bounds.size.magnitude > 60f || r.transform.IsChildOf(IsoCamera.I.transform)))
                        Debug.Log($"WX2 dbg {r.name} q {r.sharedMaterial.renderQueue} sh {r.sharedMaterial.shader.name} b {r.bounds.center:0.0}/{r.bounds.size:0.0} layer {r.gameObject.layer}");
            if (debug) { var c = IsoCamera.I.GetComponent<Camera>(); Debug.Log($"WX2 dbg cam {c.transform.position:0.0} near {c.nearClipPlane} far {c.farClipPlane} mask {c.cullingMask} smoke layer {(HomeHeat.I != null && Views.Get(HomeHeat.I.id) is HomeHeatView hv0 && hv0.Smoke ? hv0.Smoke.gameObject.layer : -1)}"); }
            var cam = IsoCamera.I.GetComponent<Camera>();
            var rt = RenderTexture.GetTemporary(W, H, 24, RenderTextureFormat.ARGB32); var old = cam.targetTexture;
            cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
            var tex = new Texture2D(W, H, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, W, H), 0, 0); tex.Apply();
            RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt);
            System.IO.File.WriteAllBytes(Stem + tag + s.Name + ".png", tex.EncodeToPNG());
            var hv = HomeHeat.I != null ? Views.Get(HomeHeat.I.id) as HomeHeatView : null;
            Debug.Log($"WX2 still {tag}{s.Name}: light {Weather.Light:0.00} storm {Storm.On} look {(WeatherLook.I ? WeatherLook.I.Storm : -1f):0.0} sight {(WeatherLook.I ? WeatherLook.I.SightBeyond : -1f):0.0} fog {RenderSettings.fogStartDistance:0.0}-{RenderSettings.fogEndDistance:0.0}; art {(hv && hv.Art)} lit {HomeHeat.I?.Lit} fuel {HomeHeat.I?.FuelK:0.00}; " +
                $"player->home {(Engineer.I ? Vector3.Distance(Engineer.I.transform.position, Ring1.HomeHeatPos) : -1f):0.0} m; glow shown {(hv && hv.Glow ? hv.Glow.Shown : false)} a {(hv && hv.Glow ? hv.Glow.Alpha : 0f):0.00} size {(hv && hv.Glow ? hv.Glow.Size : 0f):0.0} cover {(hv && hv.Glow ? hv.Glow.Cover : 0f):0.00}; smoke rate {(hv && hv.Smoke ? hv.Smoke.Rate : 0f):0.0} alpha {(hv && hv.Smoke ? hv.Smoke.Ps.main.startColor.color.a : 0f):0.00} n {(hv && hv.Smoke ? hv.Smoke.Ps.particleCount : 0)} top {(hv && hv.Smoke ? hv.Smoke.Ps.GetComponent<Renderer>().bounds.max.y : 0f):0.0}");
            Object.Destroy(tex);
        }
        static void Step()
        {
            if (!EditorApplication.isPlaying) { if (EditorApplication.timeSinceStartup - t0 > 150) { Debug.Log("WX2 FAILED: Play did not start"); Done(1); } return; }
            frames++;
            try
            {
                if (phase == 0 && frames > 90)
                {
                    if (!Engineer.I || !IsoCamera.I) { Debug.Log("WX2 FAILED: no player or camera"); Done(1); return; }
                    Knobs.Set("ring1_weather_on", 1f); Knobs.Set("wx_fire_cue_on", 1f);
                    var args = System.Environment.GetCommandLineArgs();
                    for (int a = 0; a < args.Length - 1; a++)
                    {
                        if (args[a] == "-wx2knob") { var kv = args[a + 1].Split('='); Knobs.Set(kv[0], float.Parse(kv[1], System.Globalization.CultureInfo.InvariantCulture)); }
                        if (args[a] == "-wx2tag") tag = args[a + 1] + "_";
                    }
                    BaseArt.Refilter(); Build();
                    if (System.Array.IndexOf(args, "-wx2clear") >= 0) shots = new[] { shots[0], shots[1] }; // quick: the two clear shots only
                    debug = System.Array.IndexOf(args, "-wx2debug") >= 0;
                    dir = new Vector3(0.3f, 0f, -1f).normalized; // south of home: ART-IN-2's far30 line (-0.6, 0, 0.8) stood the player inside the 47 m Step0 platform, whose underside hid everything above 2.2 m
                    Debug.Log($"WX2 base: art {BaseArt.On}, home {Ring1.HomeHeatPos:0.0}, cue {FireCue.On}, glow see {Knobs.Get("wx_glow_see_m", 0f)}, smoke see {FireCue.SmokeSee(false)}/{FireCue.SmokeSee(true)}, {shots.Length} shots");
                    phase = 1; frames = 0;
                }
                else if (phase == 1 && frames > 4) { Time.timeScale = 0f; phase = 2; frames = 0; i = 0; Set(shots[0]); }
                else if (phase == 2 && frames == 3) Refill();
                else if (phase == 2 && frames > (i == 0 ? 200 : 14))
                {
                    Shoot(shots[i]); i++;
                    if (i >= shots.Length) { Done(errors > 0 ? 2 : 0); return; }
                    Set(shots[i]); frames = 0;
                }
                if (EditorApplication.timeSinceStartup - t0 > 480) { Debug.Log("WX2 FAILED: timeout in phase " + phase); Done(1); }
            }
            catch (System.Exception ex) { Debug.Log("WX2 FAILED: " + ex); Done(1); }
        }
    }
}
