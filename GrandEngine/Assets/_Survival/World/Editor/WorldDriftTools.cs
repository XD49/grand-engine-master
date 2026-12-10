using System.Collections.Generic;
using System.IO;
using GE.Survival.Core;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.World.EditorTools
{
    // WORLD-DRIFT check in Survival_World (check save slot, never the director's): the born square's depth before, a day of the
    // prevailing wind at x1440 (a day in a minute) with the player standing on a ridge, then after + the difference. Writes:
    //   0_depth_before.png, 1_depth_after_24h.png, 2_change_24h.png (red = lost, blue = gained), before_* / after_* stills,
    //   time-lapse frames (Logs/worlddrift_frames, f00000.jpg + captions.txt for tools/anim/make_video.py),
    //   and the cost per frame (drift + redrawing the loaded pieces) to the console.
    //   menu Survival/Check world drift (a day of wind)  or  -executeMethod GE.Survival.World.EditorTools.WorldDriftTools.Check
    public static class WorldDriftTools
    {
        const string Dir = "../reports/playtest/2026-12-11_worlddrift/", Frames = "Logs/worlddrift_frames/";
        const double Day = 24 * 3600.0, FrameEvery = 20 * 60.0; // a time-lapse frame every 20 game minutes
        static bool running; static int phase, frames, shot; static double t0, nextFrame; static string slotBefore; static WorldSettings asset;
        static Vector3 ridge, camAt, camLook; static readonly List<float> cost = new List<float>(), frameMs = new List<float>(), drift = new List<float>(), redraw = new List<float>(); static int gc0;
        static float[] before; static readonly List<string> captions = new List<string>();

        [MenuItem("Survival/Check world drift (a day of wind)")]
        public static void Check()
        {
            if (EditorApplication.isPlaying) { Debug.LogWarning("SURV drift: stop Play first"); return; }
            Directory.CreateDirectory(Dir); if (Directory.Exists(Frames)) Directory.Delete(Frames, true); Directory.CreateDirectory(Frames);
            EditorSceneManager.OpenScene(WorldSceneTools.ScenePath);
            asset = AssetDatabase.LoadAssetAtPath<WorldSettings>(WorldSceneTools.SettingsPath);
            slotBefore = asset.save.slot; asset.save.slot = "check";
            var path = WorldSave.PathFor($"check_seed{asset.generation.seed}"); if (File.Exists(path)) File.Delete(path);
            running = true; phase = 0; frames = 0; shot = 0; t0 = EditorApplication.timeSinceStartup; cost.Clear(); frameMs.Clear(); captions.Clear();
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }

        static SurvivalWorld W => Object.FindAnyObjectByType<SurvivalWorld>();

        static void Done(string msg)
        {
            running = false; EditorApplication.update -= Step;
            Debug.Log("SURV drift " + msg);
            int code = msg.StartsWith("done") ? 0 : 1;
            void Back(PlayModeStateChange c)
            {
                if (c != PlayModeStateChange.EnteredEditMode) return;
                EditorApplication.playModeStateChanged -= Back;
                if (asset) asset.save.slot = slotBefore;
                if (Application.isBatchMode) EditorApplication.Exit(code);
            }
            if (EditorApplication.isPlaying) { EditorApplication.playModeStateChanged += Back; EditorApplication.isPlaying = false; }
            else Back(PlayModeStateChange.EnteredEditMode);
        }

        static void Step()
        {
            if (!running || !EditorApplication.isPlaying) return;
            if (EditorApplication.timeSinceStartup - t0 > 600) { Done("FAILED: timeout in phase " + phase); return; }
            var w = W; if (!w || !w.Ready) return;
            frames++;
            switch (phase)
            {
                case 0:
                    if (w.Mode != SurvivalWorld.BornMode.Packed) { w.SetMode(SurvivalWorld.BornMode.Packed); return; }
                    if (w.BornBusy || w.BornMap == null || w.Gen.Born != w.BornMap || w.WorldDrift == null) return;
                    w.Input.enabled = false; PickView(w);
                    w.Player.Teleport(ridge + Vector3.up * 0.2f, 90f); w.Stream.Focus = w.Player.transform.position;
                    phase = 1; frames = 0; return;
                case 1:
                    if (frames < 30 || w.Stream.PendingCount > 0) return;
                    before = Depths(w); Map(w, "0_depth_before.png", before, null);
                    Shot(w, Dir + "before_lee.png", 1600, 900);
                    Stripes(w, "before any pass"); if (BisectOnly) { BisectOnly = false; Bisect(w); Done("bisection done"); return; } Debug.Log($"SURV drift start: {w.WorldDrift.Nx}x{w.WorldDrift.Nz} cells of {w.WorldDrift.Cell} m, loose {w.WorldDrift.Total() * w.WorldDrift.Cell * w.WorldDrift.Cell:0} m3");
                    w.SetTimeScale(1440f); w.WorldDrift.WorstFrameMs = 0f; w.WorstRefreshMs = 0f; w.WorldDrift.WorstUnitMs = 0f; w.WorstRowMs = 0f; gc0 = System.GC.CollectionCount(0); drift.Clear(); redraw.Clear(); nextFrame = 0; phase = 2; return;
                case 2: // a day of wind
                    cost.Add(w.WorldDrift.FrameMs + w.RefreshMs); drift.Add(w.WorldDrift.FrameMs); redraw.Add(w.RefreshMs); frameMs.Add(Time.unscaledDeltaTime * 1000f);
                    if (w.WorldDrift.GameSeconds >= nextFrame)
                    {
                        Shot(w, Frames + $"f{shot:00000}.jpg", 1280, 720);
                        captions.Add($"{shot}\tworld drift: hour {w.WorldDrift.GameSeconds / 3600.0:0.0} of the prevailing wind, x1440 (a day in a minute)");
                        shot++; nextFrame += FrameEvery;
                    }
                    if (w.WorldDrift.GameSeconds < Day) return;
                    w.SetTimeScale(0f); phase = 3; frames = 0; return;
                case 3: // the loaded pieces catch up with the last view
                    if (frames < 120) return;
                    var after = Depths(w); Map(w, "1_depth_after_24h.png", after, null); Map(w, "2_change_24h.png", after, before);
                    Shot(w, Dir + "after_lee.png", 1600, 900);
                    File.WriteAllLines(Frames + "captions.txt", captions);
                    Report(w);
                    Done($"done: maps + stills in {Dir}, {shot} time-lapse frames in {Frames}");
                    return;
            }
        }

        static void Report(SurvivalWorld w)
        {
            var d = w.WorldDrift; cost.Sort(); frameMs.Sort(); drift.Sort(); redraw.Sort();
            float P(List<float> l, float q) => l.Count == 0 ? 0f : l[Mathf.Min(l.Count - 1, (int)(q * (l.Count - 1)))];
            double born = d.BornTotal(), now = d.Total(); float a = d.Cell * d.Cell;
            Stripes(w, "after");
            Debug.Log($"SURV drift result: {d.GameSeconds / 3600.0:0.0} game h in {d.Passes} passes ({cost.Count} frames, {cost.Count / 60f:0} s at 60 fps); " +
                $"cost per frame (drift + redraw) p50 {P(cost, 0.5f):0.000} p99 {P(cost, 0.99f):0.000} max {P(cost, 1f):0.000} ms; drift worst {d.WorstFrameMs:0.000}, redraw worst {w.WorstRefreshMs:0.000}; " +
                $"a whole pass {d.LastPassMs:0.0} ms; game frame p50 {P(frameMs, 0.5f):0.0} p99 {P(frameMs, 0.99f):0.0} ms; " +
                $"drift p99 {P(drift, 0.99f):0.000}, redraw p99 {P(redraw, 0.99f):0.000} ms; slowest unit {d.WorstUnitMs:0.000} ms ({d.WorstUnitWhat}), slowest redraw row {w.WorstRowMs:0.000} ms ({w.WorstRowWhat}); GC gen0 collections {System.GC.CollectionCount(0) - gc0}; " +
                $"loose snow {born * a:0.0} -> {now * a:0.0} m3 (put back at the downwind edge {d.PutBack * a:0.0} m3); pieces redrawn {w.RefreshedPieces}");
        }

        static void Stripes(SurvivalWorld w, string when) => Stripes(w.WorldDrift, w.Settings.bornSnow.WindToward(), when,
            $"shelter from {w.Settings.worldDrift.shelterMinDeg:0.0} deg, born from {w.Settings.worldDrift.bornShelterMinDeg:0.0} deg, snow seen over {2 * w.Settings.worldDrift.shelterSmooth + 1} cells, calm {w.Settings.worldDrift.calm:0.00}");
        // the stripe question: is the change the hollows of the ground filling (physics) or ripples of its own (the grid)?
        // ripples = the change less its 9 x 9 mean, rms; corr of that with the ground's bumps (ground less its 9 x 9 mean) and lee slopes
        static float Stripes(WorldDrift d, Vector2 wind, string when, string tail)
        {
            var gr = d.Grid; int nx = d.Nx, nz = d.Nz; double sxy = 0, sxx = 0, syy = 0, sx = 0, sy = 0; int m = 0; double rip = 0, ripG = 0; double lx = 0, lxx = 0, lxy = 0;
            var wd = wind.normalized; int di = Mathf.RoundToInt(wd.x * 2f), dj = Mathf.RoundToInt(wd.y * 2f);
            for (int j = 4; j < nz - 4; j += 2) for (int i = 4; i < nx - 4; i += 2)
            {
                int k = d.Index(i, j); if (gr.Blocked[k] || d.Born[k] <= 0.01f) continue;
                float gm = 0f, cm = 0f; for (int y = -4; y <= 4; y++) for (int x = -4; x <= 4; x++) { int q = d.Index(i + x, j + y); gm += gr.Ground[q]; cm += gr.Snow[q] - d.Born[q]; }
                float bump = gr.Ground[k] - gm / 81f, ch = gr.Snow[k] - d.Born[k] - cm / 81f;
                sx += bump; sy += ch; sxx += bump * bump; syy += ch * ch; sxy += bump * ch; m++; rip += ch * ch; ripG += bump * bump;
                float lee = gr.Ground[d.Index(i - di, j - dj)] - gr.Ground[d.Index(i + di, j + dj)]; // the ground falls downwind here: a lee
                lx += lee; lxx += lee * lee; lxy += lee * ch;
            }
            m = Mathf.Max(1, m);
            double cov = sxy / m - sx / m * sy / m, vx = sxx / m - sx / m * sx / m, vy = syy / m - sy / m * sy / m;
            double lcov = lxy / m - lx / m * sy / m, lv = lxx / m - lx / m * lx / m;
            float r = (float)System.Math.Sqrt(rip / m);
            Debug.Log($"SURV drift stripes {when}: change ripples rms {r * 100:0.0} cm, ground bumps rms {System.Math.Sqrt(ripG / m) * 100:0.0} cm, corr(change, ground bump) {cov / System.Math.Sqrt(vx * vy + 1e-12):+0.00;-0.00}, corr(change, lee slope of the ground) {lcov / System.Math.Sqrt(lv * vy + 1e-12):+0.00;-0.00} over {m} cells ({tail})");
            return r;
        }

        // ---- the stripe bisection: a day of the world's drift run offline from the world's own born snow, one rule off at a time ----
        public static bool BisectOnly; // set before Check(): the check stops after the bisection (no time-lapse)
        static void Bisect(SurvivalWorld w)
        {
            var wind = w.Settings.bornSnow.WindToward(); float ms = w.Settings.bornSnow.windMs; var ws = w.Settings.worldDrift;
            DriftParams Base() { var p = DriftParams.Default; p.windwardBoost = ws.windwardBoost; p.shelterMinDeg = ws.shelterMinDeg; p.shelterSmooth = ws.shelterSmooth; return p; }
            void Run(string name, System.Func<DriftParams, DriftParams> change, float calm, System.Action<WorldDrift> prep = null, float windMs = -1f, float cell = -1f, int passes = 12)
            {
                var d = w.BornMap.MakeWorldDrift(cell > 0f ? cell : ws.cell); d.Prepare(wind); d.Calm = calm; prep?.Invoke(d);
                var p = change(Base()); float t0 = Time.realtimeSinceStartup;
                for (int n = 0; n < passes; n++) d.Pass(p, 86400f / passes, wind, windMs >= 0f ? windMs : ms, 0f);
                double moved = 0; for (int k = 0; k < d.Born.Length; k++) moved += Mathf.Abs(d.Grid.Snow[k] - d.Born[k]);
                Stripes(d, wind, "BISECT " + name, $"mean change {moved / d.Born.Length * 100:0.0} cm, {Time.realtimeSinceStartup - t0:0.0} s");
            }
            System.Action<WorldDrift> even = d => { double a = 0; int n = 0; for (int k = 0; k < d.Born.Length; k++) if (d.Born[k] > 0.01f) { a += d.Born[k]; n++; } float m = (float)(a / System.Math.Max(1, n)); for (int k = 0; k < d.Born.Length; k++) if (d.Born[k] > 0.01f) d.Grid.Snow[k] = d.Born[k] = m; };
            System.Action<WorldDrift> flat = d => { float a = 0f; foreach (var g in d.Grid.Ground) a += g; a /= d.Grid.Ground.Length; for (int k = 0; k < d.Grid.Ground.Length; k++) d.Grid.Ground[k] = a; d.Grid.FinishGround(); };
            System.Action<WorldDrift> flatEven = d => { flat(d); even(d); };
            Run("E0 calm 0, real ground, even born, 144 x 10 min", p => p, 0f, even, -1f, -1f, 144);
            Run("E1 calm 0, flat ground, born as is, 144 x 10 min", p => p, 0f, flat, -1f, -1f, 144);
            Run("E2 calm 0, real ground, even born, 144 x 10 min, no shelter", p => { p.shelterReach = 0f; return p; }, 0f, even, -1f, -1f, 144);
            Run("E3 calm 0, as the world, 144 x 10 min, no shelter", p => { p.shelterReach = 0f; return p; }, 0f, null, -1f, -1f, 144);
        }

        // the highest ridge point within 300 m of the start; the camera looks down on its lee side
        static void PickView(SurvivalWorld w)
        {
            var g = w.Gen; var st = g.Start; float best = float.MinValue; ridge = new Vector3(st.x, 0f, st.y);
            for (float z = st.y - 300f; z <= st.y + 300f; z += 4f) for (float x = st.x - 300f; x <= st.x + 300f; x += 4f)
            {
                if (g.RegionAt(x, z) != Region.Ridge) continue;
                float h = g.Raw(x, z); if (h > best) { best = h; ridge = new Vector3(x, h, z); }
            }
            var wind = w.Settings.bornSnow.WindToward(); var down = new Vector3(wind.x, 0f, wind.y).normalized;
            Vector3 Ground(Vector3 p) => new Vector3(p.x, g.Raw(p.x, p.z), p.z);
            camAt = Ground(ridge - down * 6f) + Vector3.up * 35f; camLook = Ground(ridge + down * 45f);
        }

        static void Shot(SurvivalWorld w, string file, int wd, int ht)
        {
            var cam = w.Camera.Cam; w.Camera.enabled = false;
            cam.transform.position = camAt; cam.transform.LookAt(camLook);
            bool fog = RenderSettings.fog; RenderSettings.fog = false;
            var rt = RenderTexture.GetTemporary(wd, ht, 24); var old = cam.targetTexture; cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
            var tex = new Texture2D(wd, ht, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, wd, ht), 0, 0); tex.Apply();
            RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt); RenderSettings.fog = fog;
            File.WriteAllBytes(file, file.EndsWith(".jpg") ? tex.EncodeToJPG(88) : tex.EncodeToPNG()); Object.DestroyImmediate(tex);
        }

        // the drifted depth (crust + loose as the pieces show it) at 2 m pixels over the coarse field
        static int N(SurvivalWorld w) => Mathf.FloorToInt(w.WorldDrift.Nx * w.WorldDrift.Cell / 2f);
        static float[] Depths(SurvivalWorld w)
        {
            var m = w.BornMap; var v = w.WorldDrift.View; int n = N(w); var a = new float[n * n];
            for (int b = 0; b < n; b++) for (int c = 0; c < n; c++)
            {
                float x = v.Origin.x + (c + 0.5f) * 2f, z = v.Origin.y + (b + 0.5f) * 2f;
                int i = Mathf.Clamp(Mathf.RoundToInt((x - m.Origin.x) / m.Cell), 0, m.N - 1), j = Mathf.Clamp(Mathf.RoundToInt((z - m.Origin.y) / m.Cell), 0, m.N - 1);
                float p = m.Packed != null ? m.Packed[i, j] : 0f;
                a[b * n + c] = (m.Water != null && m.Water[i, j]) ? m.Depth[i, j] : p + v.Loose(x, z, m.Depth[i, j] - p);
            }
            return a;
        }
        // depth: bare dark, deep blue-white, hill shade; with `was`: the change, red = lost, blue = gained (full colour at 0.5 m)
        static void Map(SurvivalWorld w, string file, float[] now, float[] was)
        {
            var g = w.Gen; var v = w.WorldDrift.View; int n = N(w); var px = new Color[n * n];
            for (int b = 0; b < n; b++) for (int c = 0; c < n; c++)
            {
                float x = v.Origin.x + (c + 0.5f) * 2f, z = v.Origin.y + (b + 0.5f) * 2f;
                float h = g.Raw(x, z), hx = g.Raw(x + 2f, z), hz = g.Raw(x, z + 2f);
                float shade = 0.55f + 0.45f * Mathf.Clamp01(Vector3.Dot(new Vector3(h - hx, 2f, h - hz).normalized, new Vector3(-0.5f, 0.7f, 0.5f).normalized));
                float d = now[b * n + c]; Color col;
                if (was == null) col = d < 0.02f ? new Color(0.25f, 0.24f, 0.23f) : Color.Lerp(new Color(0.85f, 0.86f, 0.88f), new Color(0.25f, 0.45f, 0.95f), Mathf.Clamp01((d - 0.3f) / 2.5f));
                else { float ch = Mathf.Clamp(d - was[b * n + c], -0.5f, 0.5f) / 0.5f; col = ch < 0f ? Color.Lerp(Color.white, new Color(0.9f, 0.15f, 0.1f), -ch) : Color.Lerp(Color.white, new Color(0.15f, 0.3f, 0.95f), ch); }
                px[b * n + c] = col * shade;
            }
            var tex = new Texture2D(n, n, TextureFormat.RGB24, false); tex.SetPixels(px); tex.Apply();
            File.WriteAllBytes(Dir + file, tex.EncodeToPNG()); Object.DestroyImmediate(tex);
        }
    }
}
