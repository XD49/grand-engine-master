using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GrandEngine.Look
{
    // LOOK-3 (Coder 3): before/after stills of the wash, batch Unity in Play (no -quit: it exits itself). Copied from Wx2Tools.
    //   Weather on, home heat lit, the fire cue as the knobs say. For wash 0 and wash 1 (ring1_look_wash), at noon and at night:
    //   close (the player 6 m from home, facing it), wide (14 m out, the base), raider (one walker 14 m in front of the player), chimney (up at the stack).
    //   -l3knob name=value (any number), -l3tag <name>. Bootstrap reloads knobs.csv at Play, so ring1_art_base must be 1 in the file (tools/coder/look3_stills.sh).
    //   Also logs, once, every shader drawn in the scene with whether it takes the scene fog (FOG_* keywords) and what uses it.
    //   Lines start with L3. Stills: reports/playtest/2026-12-09_look3_[<tag>_]w<0|1>_<noon|night>_<shot>.png
    [InitializeOnLoad]
    public static class Look3Tools
    {
        const string Flag = "look3_mode", Stem = "../reports/playtest/2026-12-09_look3_";
        const int W = 1280, H = 720;
        struct Shot { public float wash; public bool night; public string kind; public string Name => $"w{wash:0}_{(night ? "night" : "noon")}_{kind}"; }
        static Shot[] shots;
        static string tag = ""; static int frames, phase, errors, i; static string firstError = ""; static double t0; static Vector3 dir;
        static System.Collections.Generic.List<Raider> raider;

        static Look3Tools() { if (SessionState.GetString(Flag, "") != "") Hook(); }
        static void Hook()
        {
            Application.logMessageReceived += (msg, stack, type) => { if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert) { errors++; if (firstError == "") firstError = msg + " | " + stack.Split('\n')[0]; } };
            EditorApplication.update += Step; t0 = EditorApplication.timeSinceStartup;
        }
        public static void Stills()
        {
            EditorSceneManager.OpenScene("Assets/_Game/Graybox.unity");
            SessionState.SetString(Flag, "on"); Hook();
            EditorApplication.delayCall += () => { Debug.Log("L3 asking for Play"); EditorApplication.isPlaying = true; };
        }
        static void Done(int code) { SessionState.SetString(Flag, ""); Debug.Log("L3 errors logged in Play: " + errors + (errors > 0 ? " (first: " + firstError + ")" : "")); Debug.Log("L3 done"); EditorApplication.Exit(code); }

        static void Build()
        {
            var l = new System.Collections.Generic.List<Shot>();
            foreach (var n in new[] { false, true }) foreach (var k in new[] { "close", "wide", "raider", "chimney" }) foreach (var w in new[] { 0f, 1f })
                l.Add(new Shot { wash = w, night = n, kind = k });
            shots = l.ToArray();
        }
        static void Set(Shot s)
        {
            Knobs.Set("ring1_look_wash", s.wash);
            Weather.Set(s.night ? Weather.DayS + 120f : 300f);
            Storm.Left = 0f; Storm.ToNext = 600f; if (WeatherLook.I) WeatherLook.I.Storm = 0f;
            var h = HomeHeat.I; if (h != null) { h.on = true; h.burnLeft = Mathf.Max(h.burnLeft, 600f); }
            float d = s.kind == "close" ? 6f : s.kind == "chimney" ? 4.5f : s.kind == "hh2" ? 2f : s.kind == "hh10" ? 10f : 14f;
            float rd = s.kind == "r2" || s.kind == "rlunge" ? 2.5f : s.kind == "r10" ? 10f : 14f; bool rk = s.kind == "raider" || s.kind == "r2" || s.kind == "r10" || s.kind == "rlunge"; // RAID-5b
            var en = Engineer.I; var cc = en.GetComponent<CharacterController>(); if (cc) cc.enabled = false;
            var p = Ring1.HomeHeatPos + dir * d; p.y = en.transform.position.y; en.transform.position = p;
            float yaw = Mathf.Atan2(-dir.x, -dir.z) * Mathf.Rad2Deg;
            if (rk) yaw += 180f; // face away from home, out at the raider
            en.transform.rotation = Quaternion.Euler(0f, yaw, 0f); if (cc) cc.enabled = true;
            Fight.Yaw = yaw + (s.kind == "close" ? 24f : rk ? 8f : s.kind == "hh2" ? 40f : 18f); Fight.Pitch = s.kind == "chimney" ? -22f : 6f;
            // one raider 14 m in front of the player on the raider shot; none otherwise
            if (raider != null) foreach (var r in raider) if (r != null && r.view) Object.Destroy(r.view.gameObject);
            raider = null;
            if (rk) { var f = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward; raider = Ring1Enemy.Spawn(1, p + f * rd); }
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
        // every shader drawn, whether it compiles the scene fog in, and a few of the things using it
        static void FogReport()
        {
            var seen = new System.Collections.Generic.Dictionary<string, (int n, string who, bool fog)>();
            foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None))
            {
                if (!r.enabled || !r.gameObject.activeInHierarchy) continue;
                foreach (var m in r.sharedMaterials)
                {
                    if (!m || !m.shader) continue;
                    bool fog = false; foreach (var kw in m.shader.keywordSpace.keywordNames) if (kw.StartsWith("FOG_")) { fog = true; break; }
                    string owner = Engineer.I && r.transform.IsChildOf(Engineer.I.transform) ? "MASTER " : "";
                    var key = m.shader.name;
                    seen.TryGetValue(key, out var e);
                    seen[key] = (e.n + 1, e.n < 4 ? e.who + owner + r.name + "/" + m.name + "; " : e.who, fog);
                }
            }
            foreach (var kv in seen) Debug.Log($"L3 fog shader {kv.Key}: fog {(kv.Value.fog ? "YES" : "NO")}, {kv.Value.n} uses, e.g. {kv.Value.who}");
        }
        static void Shoot(Shot s)
        {
            if (raider != null && raider.Count > 0 && raider[0].view && raider[0].view.r4) // RAID-5b: face the player; mid-lunge = the tell on, ticked to the middle of the strike
            {
                var v = raider[0].view; var to = Engineer.I.transform.position - v.transform.position; to.y = 0f;
                v.r4.SetMove(v.transform.position, Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg, 0f, 0f, null); v.r4.Rig.Place(v.transform.position, Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg);
                if (s.kind == "rlunge") { v.SetTell(true); v.r4.Stab(); float t = Knobs.Get("raider4_stab_windup_s", 0.3f) + 0.5f * Knobs.Get("raider4_stab_strike_s", 0.12f); for (float a = 0f; a < t; a += 1f / 120f) v.r4.Tick(1f / 120f); }
                else v.r4.Tick(1f / 60f);
            }
            var cam = IsoCamera.I.GetComponent<Camera>();
            var rt = RenderTexture.GetTemporary(W, H, 24, RenderTextureFormat.ARGB32); var old = cam.targetTexture;
            cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
            var tex = new Texture2D(W, H, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, W, H), 0, 0); tex.Apply();
            RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt);
            System.IO.File.WriteAllBytes(Stem + tag + s.Name + ".png", tex.EncodeToPNG());
            var lw = LookWash.I; var rd = raider != null && raider.Count > 0 ? raider[0] : null;
            Debug.Log($"L3 still {tag}{s.Name}: light {Weather.Light:0.00} fog {RenderSettings.fogMode} d {RenderSettings.fogDensity:0.000} {RenderSettings.fogStartDistance:0.0}-{RenderSettings.fogEndDistance:0.0} col {RenderSettings.fogColor} amb {RenderSettings.ambientLight}; " +
                $"wash {LookWash.Wash:0.0} albedo x{(lw ? lw.AlbedoMul : 0f):0.00} night {(lw ? lw.Night : 0f):0.00}; cam->player {(Engineer.I ? Vector3.Distance(cam.transform.position, Engineer.I.transform.position) : -1f):0.0} m; " +
                $"flakes {FlakeInfo()}; raider {(rd != null ? Vector3.Distance(rd.pos, Engineer.I.transform.position).ToString("0.0") + " m" : "none")}");
            Object.Destroy(tex);
            if (s.kind == "chimney" && s.wash == 0f) // what draws above the home heat's rim (the light rectangle hunt)
                foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None))
                {
                    if (!r.enabled || !r.gameObject.activeInHierarchy) continue;
                    var b = r.bounds; var hp = Ring1.HomeHeatPos;
                    if (Mathf.Abs(b.center.x - hp.x) < 4f && Mathf.Abs(b.center.z - hp.z) < 4f && b.max.y > 1.9f && b.size.magnitude < 30f)
                        Debug.Log($"L3 above home: {r.name} ({r.GetType().Name}) sh {(r.sharedMaterial ? r.sharedMaterial.shader.name : "none")} tex {(r.sharedMaterial && r.sharedMaterial.mainTexture ? r.sharedMaterial.mainTexture.name : "none")} q {(r.sharedMaterial ? r.sharedMaterial.renderQueue : 0)} b {b.center:0.0}/{b.size:0.0} parent {(r.transform.parent ? r.transform.parent.name : "-")}");
                }
            if (s.kind == "raider" && s.wash == 0f && !s.night) FogReport();
        }
        static string FlakeInfo()
        {
            var t = Ring1Mood.I ? Ring1Mood.I.transform.Find("Snow") : null; var ps = t ? t.GetComponent<ParticleSystem>() : null; if (!ps) return "none";
            var r = t.GetComponent<ParticleSystemRenderer>();
            return $"size {ps.main.startSize.constantMax:0.000} a {ps.main.startColor.color.a:0.00} max screen {(r ? r.maxParticleSize : 0f):0.0000} n {ps.particleCount}";
        }
        static void Step()
        {
            if (!EditorApplication.isPlaying) { if (EditorApplication.timeSinceStartup - t0 > 150) { Debug.Log("L3 FAILED: Play did not start"); Done(1); } return; }
            frames++;
            try
            {
                if (phase == 0 && frames > 90)
                {
                    if (!Engineer.I || !IsoCamera.I) { Debug.Log("L3 FAILED: no player or camera"); Done(1); return; }
                    Knobs.Set("ring1_weather_on", 1f);
                    var args = System.Environment.GetCommandLineArgs();
                    for (int a = 0; a < args.Length - 1; a++)
                    {
                        if (args[a] == "-l3knob") { var kv = args[a + 1].Split('='); Knobs.Set(kv[0], float.Parse(kv[1], System.Globalization.CultureInfo.InvariantCulture)); }
                        if (args[a] == "-l3tag") tag = args[a + 1] + "_";
                    }
                    BaseArt.Refilter(); Build();
                    if (System.Array.IndexOf(args, "-l3hh") >= 0) // the home heat model only: wash 1, the player 2 m and 10 m from it, noon and night
                        shots = new[] { new Shot { wash = 1f, kind = "hh2" }, new Shot { wash = 1f, kind = "hh10" }, new Shot { wash = 1f, night = true, kind = "hh2" }, new Shot { wash = 1f, night = true, kind = "hh10" } };
                    if (System.Array.IndexOf(args, "-l3r5") >= 0) // RAID-5b: the raider (set -l3knob ring1_raider5=1): wash 1, noon, 2.5 m, 10 m, mid-lunge
                        shots = new[] { new Shot { wash = 1f, kind = "r2" }, new Shot { wash = 1f, kind = "r10" }, new Shot { wash = 1f, kind = "rlunge" } };
                    dir = new Vector3(0.3f, 0f, -1f).normalized; // south of home (WX-2: clear of the Step0 platform)
                    FogReport();
                    Debug.Log($"L3 base: art {BaseArt.On}, home {Ring1.HomeHeatPos:0.0}, wash maker {(LookWash.I != null)}, {shots.Length} shots");
                    phase = 1; frames = 0;
                }
                else if (phase == 1 && frames > 4) { Time.timeScale = 0f; phase = 2; frames = 0; i = 0; Set(shots[0]); }
                else if (phase == 2 && frames == 3) Refill();
                else if (phase == 2 && frames > (i == 0 ? 200 : 14))
                {
                    if (i == 0) FogReport();
                    Shoot(shots[i]); i++;
                    if (i >= shots.Length) { Done(errors > 0 ? 2 : 0); return; }
                    Set(shots[i]); frames = 0;
                }
                if (EditorApplication.timeSinceStartup - t0 > 600) { Debug.Log("L3 FAILED: timeout in phase " + phase); Done(1); }
            }
            catch (System.Exception ex) { Debug.Log("L3 FAILED: " + ex); Done(1); }
        }
    }
}
