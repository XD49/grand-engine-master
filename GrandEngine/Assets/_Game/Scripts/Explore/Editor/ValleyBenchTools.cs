using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GrandEngine.Explore
{
    // TERRAIN-2 (Coder 2): makes the valley scene and checks it in Play in batch (call Unity.exe directly, no -quit: it exits itself):
    //   -executeMethod GrandEngine.Explore.ValleyBenchTools.MakeScene   (writes Scenes/Bench_Valley.unity)
    //   -executeMethod GrandEngine.Explore.ValleyBenchTools.Run         (seed 1: walks, stills, weather)
    //   -executeMethod GrandEngine.Explore.ValleyBenchTools.RunSeed2    (seed 2: the same views, fewer)
    // Every line logged starts VALLEY.
    [InitializeOnLoad]
    public static class ValleyBenchTools
    {
        public const string ScenePath = "Assets/_Game/Scenes/Bench_Valley.unity";
        const string Stem = "../reports/playtest/2026-12-10_terrain2_";
        static int frames, phase, errors, seed = 1; static string firstError = ""; static double t0; static float walkT, walkS, gap, sledGap, sledHi; static int air; static Vector3 w0; static System.Func<Vector3, float> steer;
        static bool running;

        public static void MakeScene()
        {
            var s = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            new GameObject("ValleyBench").AddComponent<ValleyBench>();
            EditorSceneManager.SaveScene(s, ScenePath); Debug.Log("VALLEY scene written: " + ScenePath);
        }
        static ValleyBenchTools()
        {
            // ring1_terrain_bench 2: Play in the game scene opens the valley (1 = the terraces, see TerraceBenchTools; the knob ships 0)
            EditorApplication.playModeStateChanged += st =>
            {
                if (st != PlayModeStateChange.EnteredPlayMode || Mathf.RoundToInt(Knobs.Get("ring1_terrain_bench", 0f)) != 2 || UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != "Graybox") return;
                EditorSceneManager.LoadSceneInPlayMode(ScenePath, new UnityEngine.SceneManagement.LoadSceneParameters(UnityEngine.SceneManagement.LoadSceneMode.Single));
            };
            // a batch run survives a domain reload (the project turns them off on Play, but be safe)
            int s = SessionState.GetInt(Flag, 0); if (s <= 0 || running) return;
            seed = s; ValleyBench.SeedOverride = s; running = true; Hook(); EditorApplication.update += Step; t0 = EditorApplication.timeSinceStartup;
        }
        const string Flag = "valley_run";
        static void Hook() => Application.logMessageReceived += (msg, stack, type) => { if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert) { errors++; if (firstError == "") firstError = msg + " | " + stack.Split('\n')[0]; } };
        public static void Run() => Go(1);
        public static void RunSeed2() => Go(2);
        static void Go(int s)
        {
            seed = s; ValleyBench.SeedOverride = s; running = true; phase = 0; frames = 0;
            Application.logMessageReceived += (msg, stack, type) => { if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert) { errors++; if (firstError == "") firstError = msg + " | " + stack.Split('\n')[0]; } };
            EditorSceneManager.OpenScene(ScenePath);
            EditorApplication.update += Step; t0 = EditorApplication.timeSinceStartup;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static void Done(int code) { running = false; SessionState.SetInt(Flag, 0); Debug.Log("VALLEY errors logged in Play: " + errors + (errors > 0 ? " (first: " + firstError + ")" : "")); EditorApplication.Exit(code); }

        static ValleyBench B => ValleyBench.I;
        static ValleyGen G => ValleyBench.I.G;
        static Vector3 P => Engineer.I.transform.position;
        static void Put(Vector3 p, float yaw, float pitch)
        {
            var cc = Engineer.I.GetComponent<CharacterController>(); cc.enabled = false; p.y = B.Y(p.x, p.z) + 0.1f;
            Engineer.I.transform.SetPositionAndRotation(p, Quaternion.Euler(0f, yaw, 0f)); cc.enabled = true; Fight.Yaw = yaw; Fight.Pitch = pitch;
            foreach (var s in Sledge.All) { s.pos = p - Quaternion.Euler(0f, yaw, 0f) * Vector3.forward * Sledge.TowM; s.pos.y = B.Y(s.pos.x, s.pos.z); }
        }
        static void Shot(string name, Camera cam = null)
        {
            const int W = 1280, H = 720; cam ??= B.Cam;
            var rt = RenderTexture.GetTemporary(W, H, 24); var old = cam.targetTexture; cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
            var tex = new Texture2D(W, H, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, W, H), 0, 0); tex.Apply();
            RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt);
            System.IO.File.WriteAllBytes(Stem + name + ".png", tex.EncodeToPNG()); Object.Destroy(tex);
            Debug.Log($"VALLEY still {name}: player {P:0.0}, cam {cam.transform.position:0.0}, fog {RenderSettings.fogStartDistance:0}..{RenderSettings.fogEndDistance:0}");
        }
        static string Sled() { if (Sledge.All.Count == 0) return "no sledge"; var s = Sledge.All[0].pos; return $"sledge at {s:0.0} (snow there {B.Y(s.x, s.z):0.0}, hooked {Sledge.All[0].hookedBy >= 0})"; }
        // a point at ds (into the steep side) or dg (into the gentle side) at z
        static Vector3 AtSteep(float ds, float z) { float hw = G.FloorHalf(z); float x = G.Centre(z) - G.GentleSide * (ds + hw); return new Vector3(x, B.Y(x, z), z); }
        static Vector3 AtGentle(float dg, float z) { float hw = G.FloorHalf(z); float x = G.Centre(z) + G.GentleSide * (dg + hw); return new Vector3(x, B.Y(x, z), z); }
        static float YawTo(Vector3 a, Vector3 b) => Mathf.Atan2(b.x - a.x, b.z - a.z) * Mathf.Rad2Deg;
        static void Walk(Vector3 from, float yaw, float secs, int next, System.Func<Vector3, float> steerBy = null)
        {
            Put(from, yaw, 8f); w0 = P; In.FakeMove = Vector2.up; walkT = 0f; walkS = secs; gap = sledGap = sledHi = 0f; air = 0; phase = next; frames = 0; steer = steerBy;
        }
        static bool Walking(string what)
        {
            var cc = Engineer.I.GetComponent<CharacterController>(); walkT += Time.deltaTime;
            if (steer != null) { Fight.Yaw = steer(P); Engineer.I.transform.rotation = Quaternion.Euler(0f, Fight.Yaw, 0f); }
            if (frames > 5)
            {
                gap = Mathf.Max(gap, Mathf.Abs(P.y - B.Y(P.x, P.z))); if (!cc.isGrounded) air++;
                if (Sledge.All.Count > 0) { var s = Sledge.All[0].pos; sledGap = Mathf.Max(sledGap, B.Y(s.x, s.z) - s.y); sledHi = Mathf.Max(sledHi, s.y - B.Y(s.x, s.z)); }
            }
            if (walkT < walkS) return true;
            In.FakeMove = null; var d = P - w0; d.y = 0f;
            Debug.Log($"VALLEY walk {what}: {d.magnitude:0.0} m flat in {walkT:0.0} s, rose {P.y - w0.y:0.00} m (from {w0.y:0.0} to {P.y:0.0}), end {P:0.0}, largest feet gap {gap:0.00}, frames in air {air}; {Sled()}; sledge under the snow at most {sledGap:0.00} m, over it {sledHi:0.00} m");
            return false;
        }
        static void Weather(bool on, bool storm, float dayFrac)
        {
            Knobs.Set("ring1_weather_on", on ? 1f : 0f); Knobs.Set("ring1_storm_ease_s", 0.05f);
            if (!on) { Storm.Left = 0f; Storm.ToNext = 9999f; return; }
            GrandEngine.Weather.Set(dayFrac >= 0f ? dayFrac * GrandEngine.Weather.DayS : GrandEngine.Weather.DayS + 0.5f * GrandEngine.Weather.NightS);
            if (storm) { Storm.Left = 600f; } else { Storm.Left = 0f; Storm.ToNext = 9999f; }
        }

        static void Step()
        {
            if (!running) return;
            if (!EditorApplication.isPlaying) { if (EditorApplication.timeSinceStartup - t0 > 200) { Debug.Log("VALLEY FAILED: Play did not start"); Done(1); } return; }
            frames++;
            try
            {
                if (EditorApplication.timeSinceStartup - t0 > 700) { Debug.Log("VALLEY FAILED: timeout in phase " + phase); Done(1); return; }
                var b = B;
                if (phase == 0 && frames > 60)
                {
                    if (!b || !b.Ready || !Engineer.I || !IsoCamera.I) { Debug.Log("VALLEY FAILED: not ready"); Done(1); return; }
                    var g = G; var cc = Engineer.I.GetComponent<CharacterController>();
                    Debug.Log($"VALLEY ready seed {g.Seed}: gentle side {(g.GentleSide < 0 ? "-x (west)" : "+x (east)")}, gentle step {g.GentleStep:0.00} m, gentle rim {g.RimGentle:0.0} m, steep levels [{string.Join(", ", g.SteepLevels.Select(v => v.ToString("0.0")))}] (faces {string.Join(", ", Enumerable.Range(1, g.SteepLevels.Length - 1).Select(i => (g.SteepLevels[i] - g.SteepLevels[i - 1]).ToString("0.0")))} m), gully z {g.GullyZ:0}, outcrops {string.Join("; ", g.Outcrops.Select(o => $"z {o.y:0} r {o.z:0.0}"))}; player {P:0.0} grounded {cc.isGrounded}, slope limit {cc.slopeLimit:0}, step {cc.stepOffset:0.00}");
                    Census(g);
                    if (seed == 2) { var a2 = AtSteep(-12f, G.GullyZ + 14f); Put(a2, YawTo(a2, AtSteep(2f, G.GullyZ)), -8f); phase = 40; frames = 0; return; }
                    // walk up the gentle side, straight across the contours
                    float z = b.FactoryAt.z > 0f ? Mathf.Clamp(b.FactoryAt.z + 25f, 30f, 170f) : 60f; if (Mathf.Abs(z - g.GullyZ) < 15f) z += 30f;
                    var a = AtGentle(-6f, z); var top = AtGentle(g.GentleWidth(z) + 2f, z);
                    Walk(a, YawTo(a, top), 16f, 1);
                }
                else if (phase == 1 && !Walking("up the gentle side"))
                {
                    var s = Sledge.All[0].pos; var cam = b.Cam; var side = Vector3.Cross(Vector3.up, (P - s).normalized);
                    cam.transform.position = (P + s) * 0.5f + side * 9f + Vector3.up * 3f; cam.transform.LookAt((P + s) * 0.5f + Vector3.up * 0.5f);
                    Shot("09_sledge_up_the_gentle_side", cam);
                    // the gully: start on the floor at its foot and steer along its middle line
                    var g = G; var foot = AtSteep(-6f, g.GullyZAt(-6f));
                    Walk(foot, YawTo(foot, AtSteep(4f, g.GullyZAt(4f))), 22f, 2, p => { g.Sides(p.x, p.z, out _, out float ds); float a2 = ds + 4f; var tgt = AtSteep(a2, g.GullyZAt(a2)); return YawTo(p, tgt); });
                }
                else if (phase == 2 && !Walking("up the gully"))
                {
                    var g = G; g.Sides(P.x, P.z, out _, out float dsEnd);
                    Debug.Log($"VALLEY gully end: {dsEnd:0.0} m into the steep side (top bench at {g.RimSteep:0.0} m, steep width there {g.SteepWidth(P.z):0.0})");
                    var s = Sledge.All[0].pos; var cam = b.Cam; var side = Vector3.Cross(Vector3.up, (P - s).normalized);
                    cam.transform.position = (P + s) * 0.5f - (P - s).normalized * 6f + side * 2.5f + Vector3.up * 4f; cam.transform.LookAt((P + s) * 0.5f + Vector3.up * 0.5f);
                    Shot("10_sledge_up_the_gully", cam);
                    // into a rock face away from the gully
                    float z = g.GullyZ + (g.GullyZ < 100f ? 40f : -40f); var a = AtSteep(-4f, z);
                    Walk(a, YawTo(a, AtSteep(30f, z)), 10f, 3);
                }
                else if (phase == 3 && !Walking("straight at the steep side, away from the gully"))
                {
                    G.Sides(P.x, P.z, out _, out float dsE); Debug.Log($"VALLEY stopped {dsE:0.0} m into the steep side, standing on {(G.KindAt(P.x, P.z) switch { 0 => "snow", 1 => "scree", 2 => "rock", _ => "gully" })}, shelf there {G.ShelfY(P.x, P.z):0.0}, snow {B.Y(P.x, P.z):0.0}");
                    var z = G.GullyZ < 100f ? 150f : 50f; var at = AtSteep(-16f, z); Put(at, YawTo(at, AtGentle(0f, z)), -6f); phase = 4; frames = 0;
                }
                else if (phase == 4 && frames > 50) { Shot("01_floor_looking_at_gentle_side"); var z = G.GullyZ + 14f; var at = AtSteep(-12f, z); Put(at, YawTo(at, AtSteep(2f, G.GullyZ)), -8f); phase = 5; frames = 0; }
                else if (phase == 5 && frames > 50) { Shot("02_floor_looking_at_steep_side_and_gully"); var at = AtGentle(G.GentleWidth(8f) + 1f, 8f); at.z = 10f; Put(at, YawTo(at, new Vector3(G.Centre(90f), 0f, 90f)), 16f); phase = 6; frames = 0; }
                else if (phase == 6 && frames > 50)
                {
                    Shot("03_rim_looking_down_the_valley");
                    var z = G.GullyZ + 14f; var at = AtSteep(-12f, z); Put(at, YawTo(at, AtSteep(2f, G.GullyZ)), -8f);
                    Weather(true, true, 0.5f); phase = 7; frames = 0; walkT = 0f;
                }
                else if (phase == 7) { walkT += Time.deltaTime; if (walkT < 3f) return; Debug.Log($"VALLEY blizzard: weather on {GrandEngine.Weather.On}, storm {Storm.On}, look storm {(WeatherLook.I ? WeatherLook.I.Storm : -1):0.00} day {(WeatherLook.I ? WeatherLook.I.Day : -1):0.00}"); Shot("04_blizzard_floor_to_steep_side"); Weather(true, false, -1f); phase = 8; walkT = 0f; }
                else if (phase == 8) { walkT += Time.deltaTime; if (walkT < 3f) return; Debug.Log($"VALLEY night: weather on {GrandEngine.Weather.On}, light {GrandEngine.Weather.Light:0.00}, storm {Storm.On}, look day {(WeatherLook.I ? WeatherLook.I.Day : -1):0.00}"); Shot("05_night_floor_to_steep_side"); Weather(false, false, 0f); phase = 9; frames = 0; walkT = 0f; }
                else if (phase == 9)
                {
                    walkT += Time.deltaTime; if (walkT < 2f) return;
                    if (b.Drill == null) { Debug.Log("VALLEY no factory: skipping the footing stills"); phase = 11; frames = 0; return; }
                    var f = b.FactoryAt; var g = G; var down = new Vector3(-g.GentleSide, 0f, 0f);
                    Put(f + down * 7f + Vector3.forward * 2f, YawTo(f + down * 7f, f), 6f);
                    var cam = b.Cam; cam.transform.position = f + down * 7.5f + new Vector3(0f, 0f, -6f) + Vector3.up * 1.6f; cam.transform.position = new Vector3(cam.transform.position.x, B.Y(cam.transform.position.x, cam.transform.position.z) + 1.6f, cam.transform.position.z);
                    cam.transform.LookAt(f + Vector3.down * 0.4f + Vector3.back * 1.5f);
                    FactoryLog();
                    Shot("06_footings_close_up", cam);
                    cam.transform.position = f + down * 3f + new Vector3(0f, 0f, 9f); cam.transform.position = new Vector3(cam.transform.position.x, B.Y(cam.transform.position.x, cam.transform.position.z) + 1.4f, cam.transform.position.z);
                    cam.transform.LookAt(f + Vector3.back * 2f + Vector3.down * 0.3f);
                    Shot("07_footings_other_way", cam);
                    Put(f + down * 6f, YawTo(f + down * 6f, f), 10f);
                    IsoCamera.SetMode(ViewMode.Build); phase = 10; frames = 0;
                }
                else if (phase == 10 && frames > 60) { Pick(); Shot("08_build_view_factory"); IsoCamera.SetMode(ViewMode.Third); phase = 11; frames = 0; }
                else if (phase == 11 && frames > 10) Done(errors > 0 ? 2 : 0);
                // seed 2: the floor at the steep side, the rim, the build view at its factory
                else if (phase == 40 && frames > 50) { Shot("11_seed2_floor_looking_at_steep_side"); var at = AtGentle(G.GentleWidth(8f) + 1f, 8f); at.z = 10f; Put(at, YawTo(at, new Vector3(G.Centre(90f), 0f, 90f)), 16f); phase = 41; frames = 0; }
                else if (phase == 41 && frames > 50)
                {
                    Shot("12_seed2_rim_looking_down_the_valley");
                    if (b.Drill == null) { phase = 11; return; }
                    FactoryLog(); var f = b.FactoryAt; var down = new Vector3(-G.GentleSide, 0f, 0f); Put(f + down * 6f, YawTo(f + down * 6f, f), 10f);
                    IsoCamera.SetMode(ViewMode.Build); phase = 42; frames = 0;
                }
                else if (phase == 42 && frames > 60) { Pick(); Shot("13_seed2_build_view_factory"); IsoCamera.SetMode(ViewMode.Third); phase = 11; frames = 0; }
            }
            catch (System.Exception ex) { Debug.Log("VALLEY FAILED: " + ex); Done(1); }
        }

        // what the generator made: how much of the valley is each kind, the shelf levels in use, the buildable share of the gentle side
        static void Census(ValleyGen g)
        {
            int[] k = new int[4]; int gent = 0, gentFlat = 0; var levels = new System.Collections.Generic.SortedDictionary<float, int>();
            for (int j = 0; j < g.Nz; j += 2) for (int i = 0; i < g.Nx; i += 2)
            {
                float x = ValleyGen.WX(i), z = ValleyGen.WZ(j); if (z < 0f || z > ValleyGen.Length || Mathf.Abs(x) > ValleyGen.HalfW) continue;
                k[g.Kind[i, j]]++; float s = Mathf.Round(g.S[i, j] * 10f) / 10f; levels[s] = levels.TryGetValue(s, out var c) ? c + 1 : 1;
                g.Sides(x, z, out float dg, out _); if (dg > 0f && dg < g.GentleWidth(z)) { gent++; if (g.Kind[i, j] == 0 && g.V[i, j] <= g.S[i, j] + 0.12f && g.S[i, j] - g.V[i, j] < 0.3f) gentFlat++; }
            }
            int all = k.Sum(); float maxSlopeGentle = 0f;
            for (int j = 1; j < g.Nz - 1; j++) for (int i = 1; i < g.Nx - 1; i++)
            {
                float x = ValleyGen.WX(i), z = ValleyGen.WZ(j); g.Sides(x, z, out float dg, out _); if (dg < 0f || dg > g.GentleWidth(z) || z < 10f || z > 190f) continue;
                float gx = (g.V[i + 1, j] - g.V[i - 1, j]) / (2f * ValleyGen.Cell), gz = (g.V[i, j + 1] - g.V[i, j - 1]) / (2f * ValleyGen.Cell); maxSlopeGentle = Mathf.Max(maxSlopeGentle, Mathf.Atan(Mathf.Sqrt(gx * gx + gz * gz)) * Mathf.Rad2Deg);
            }
            Debug.Log($"VALLEY census (150 x 200 m): snow {100f * k[0] / all:0}%, scree {100f * k[1] / all:0}%, rock {100f * k[2] / all:0}%, gully path {100f * k[3] / all:0}%; gentle side: {100f * gentFlat / Mathf.Max(1, gent):0}% of it can take a building with a footing under 0.3 m; steepest snow on the gentle side {maxSlopeGentle:0} deg; shelf levels in use: {string.Join(" ", levels.Where(kv => kv.Value > 40).Select(kv => kv.Key.ToString("0.0")))}");
        }

        static void Pick()
        {
            var b = B; In.GroundUnder(b.Cam, (Vector2)b.Cam.WorldToScreenPoint(b.FactoryAt), out var under);
            Debug.Log($"VALLEY picking in the build view: the mouse over the belt middle {b.FactoryAt:0.00} picks {under:0.00}, {Vector2.Distance(new Vector2(under.x, under.z), new Vector2(b.FactoryAt.x, b.FactoryAt.z)):0.0} m off (tile {Grid.ToTile(under)} instead of {Grid.ToTile(b.FactoryAt)})");
        }
        static void FactoryLog()
        {
            var b = B; var d = b.Drill; if (d == null) return; var dv = Views.Get(d.id); var hv = b.Stove != null ? Views.Get(b.Stove.id) : null;
            Debug.Log($"VALLEY factory: {b.SiteNote}; drill origin {d.origin} Centre {d.Centre:0.0} (y {d.Centre.y:0.0} = Building.Centre flat), shelf {Ground.Y(d.origin):0.00}, view {(dv ? dv.transform.position.ToString("0.00") : "none")} (lifted by the bench); stove Centre y {b.Stove?.Centre.y:0.0}, view {(hv ? hv.transform.position.ToString("0.00") : "none")} (lifted by the bench); chest at {(b.Box1 != null ? Grid.ToWorld(b.Box1.origin).ToString("0.00") : "none")}; belts {b.Belts.Count}, first {Grid.ToWorld(b.Belts[0].origin):0.00} last {Grid.ToWorld(b.Belts[b.Belts.Count - 1].origin):0.00}");
            foreach (var bl in new Building[] { d, b.Box1, b.Stove, b.Belts[0] })
            {
                if (bl == null) continue; var v = Views.Get(bl.id); if (!v) { Debug.Log($"VALLEY view of {bl.GetType().Name}: none"); continue; }
                var rs = v.GetComponentsInChildren<Renderer>(); float lo = rs.Length > 0 ? rs.Min(x => x.bounds.min.y) : float.NaN, hi = rs.Length > 0 ? rs.Max(x => x.bounds.max.y) : float.NaN;
                Debug.Log($"VALLEY view of {bl.GetType().Name} at {bl.origin}: transform y {v.transform.position.y:0.00}, drawn from y {lo:0.00} to {hi:0.00}, its shelf {Ground.Y(bl.origin):0.00}");
            }
            var heat = Heat.Points.Select(p => $"{p.name} {p.pos:0.0} r {p.r:0.0}"); Debug.Log("VALLEY heat points: " + string.Join("; ", heat));
        }
    }
}
