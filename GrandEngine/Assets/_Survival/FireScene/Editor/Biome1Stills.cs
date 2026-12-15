using System.Collections;
using System.Collections.Generic;
using System.IO;
using GE.Survival.Terrain;
using GE.Survival.Terrain.EditorTools;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.FireScene.EditorTools
{
    // BIOME-1 stills for the Lead (shape and water): Survival_Terrain1bWood (the Night1 camp kit at the spawn), seed 1 by default.
    // Day views at the spawn (up the valley, toward the pond), the F2 high view, the F3 map on screen, and a wade: the walker put in
    // the pond, walking, its speed against the dry floor's. Checks: no water at the spawn, no born snow on a water point, the wade
    // slower than the floor, no errors.
    //   -executeMethod GE.Survival.FireScene.EditorTools.Biome1Stills.RunAndQuit   (windowed; about 2 min)
    public static class Biome1Stills
    {
        const double LimitS = 600;
        static IEnumerator run; static int errors, fails; static readonly List<string> lines = new List<string>(); static bool running; static double t0;
        public static int Seed = 1; public static bool Ice, Open, Net; static string Tag => (Net ? "net_" : "") + (Ice ? $"s{Seed}ice" : Open ? $"s{Seed}open" : $"s{Seed}"); // Ice: all frozen; Open: all open; neither: the settings (ponds frozen, river partly)
        static string Stills => Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/playtest/biome1"));
        static void Log(string s) { lines.Add(s); Debug.Log("BIOME1 " + s); }
        static void Check(string what, bool ok) { if (!ok) fails++; Log((ok ? "PASS " : "FAIL ") + what); }
        static void OnLog(string msg, string stack, LogType type) { if (type == LogType.Error || type == LogType.Exception) { errors++; if (errors < 8) lines.Add("error: " + msg + " | " + (stack ?? "").Split('\n')[0]); } }

        public static void RunAndQuit()
        {
            if (EditorApplication.isPlaying) { Debug.LogError("BIOME1: stop Play first"); return; }
            errors = 0; fails = 0; lines.Clear(); running = true;
            var args = System.Environment.GetCommandLineArgs(); for (int k = 0; k < args.Length - 1; k++) if (args[k] == "-biomeSeed") int.TryParse(args[k + 1], out Seed);
            Ice = System.Array.IndexOf(args, "-biomeIce") >= 0; Open = !Ice && System.Array.IndexOf(args, "-biomeOpen") >= 0;
            Application.logMessageReceived += OnLog;
            EditorSceneManager.OpenScene(Terrain1bWoodScene.ScenePath);
            var t = AssetDatabase.LoadAssetAtPath<TerrainSettings>(Terrain1Tools.SettingsPath); t.newSeedEachPlay = false; t.seed = Seed; // in memory only
            var vs = t.shape.valley; Net = vs.fromNet = System.Array.IndexOf(args, "-valleyNet") >= 0; // VALLEY-NET-1 stage B (in memory only)
            if (Ice || Open) vs.pondIce = vs.oxbowIce = vs.beaverIce = vs.riverIce = Ice;
            run = null; t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static void Step()
        {
            if (!running) { if (!EditorApplication.isPlaying) { EditorApplication.update -= Step; EditorApplication.Exit(fails == 0 && errors == 0 ? 0 : 1); } return; }
            if (EditorApplication.timeSinceStartup - t0 > LimitS) { Done("timeout"); return; }
            if (!EditorApplication.isPlaying) return;
            run ??= Gate();
            try { if (!Next(run)) Done("done"); } catch (System.Exception e) { Log("exception: " + e); Done("exception"); }
        }
        static readonly Stack<IEnumerator> stack = new Stack<IEnumerator>();
        static bool Next(IEnumerator root)
        {
            if (stack.Count == 0) stack.Push(root);
            while (stack.Count > 0) { var top = stack.Peek(); if (top.MoveNext()) { if (top.Current is IEnumerator inner) { stack.Push(inner); continue; } return true; } stack.Pop(); }
            return false;
        }
        static void Done(string why)
        {
            running = false; Application.logMessageReceived -= OnLog;
            if (why != "done") fails++;
            Log($"VERDICT {(fails == 0 && errors == 0 ? "PASS" : "FAIL")}: fails {fails}, errors {errors} ({why})");
            Directory.CreateDirectory(Stills); File.WriteAllText(Path.Combine(Stills, $"stills_{Tag}_log.txt"), string.Join("\n", lines));
            EditorApplication.isPlaying = false;
        }
        // VALLEY-NATURAL-1: the land 1 km round the spawn at 1 m (heights, water, sub-biome; then the river and creek lines), for a map
        // drawn like the LD's (tools: S/landmap.py)
        static void DumpLand(ValleyMap v)
        {
            const int n = 1000; var h = new float[n * n]; var w = new byte[n * n]; var sb = new byte[n * n];
            System.Threading.Tasks.Parallel.For(0, n, j =>
            {
                for (int i = 0; i < n; i++) { float x = i - n / 2 + 0.5f, z = j - n / 2 + 0.5f; float hh = v.Height(x, z); h[j * n + i] = hh; w[j * n + i] = (byte)(v.WaterLevel(x, z) > hh ? 1 : 0); sb[j * n + i] = (byte)v.Sub(x, z); }
            });
            Directory.CreateDirectory(Stills);
            using (var bw = new BinaryWriter(File.Create(Path.Combine(Stills, $"{Tag}_land.bin"))))
            {
                bw.Write(n); foreach (var f in h) bw.Write(f); bw.Write(w); bw.Write(sb);
                int rc = 0; for (int k = 0; k < v.RiverM.Count; k++) if (v.RiverKindAt(k) == 0) rc++;
                bw.Write(rc); for (int k = 0; k < v.RiverM.Count; k++) { if (v.RiverKindAt(k) != 0) continue; var p = v.RiverWorld(k); bw.Write(p.x); bw.Write(p.y); }
                bw.Write(v.CreekM.Count); for (int k = 0; k < v.CreekM.Count; k++) { var p = v.CreekM[k] - v.SpawnM; bw.Write(p.x); bw.Write(p.y); }
            }
            Log($"land dump {Tag}_land.bin");
        }
        static IEnumerator Seconds(float s) { double until = EditorApplication.timeSinceStartup + s; while (EditorApplication.timeSinceStartup < until) yield return null; }
        static IEnumerator Shot(string name)
        {
            yield return Seconds(1.5f);
            Directory.CreateDirectory(Stills); var path = Path.Combine(Stills, $"{Tag}_{name}.png");
            ScreenCapture.CaptureScreenshot(path); yield return Seconds(0.5f); Log($"still {path}");
        }

        // half-way up the nearer wall, looking back across the valley (a camera of its own; the land there is the far land)
        static IEnumerator WallView(TerrainOne T, ValleyMap v)
        {
            var across = new Vector2(-v.Up.y, v.Up.x); Vector2 best = Vector2.zero; float bestRise = float.MaxValue; Vector2 bestDir = across;
            foreach (var dir in new[] { across, -across })
            {
                float top = float.MinValue; for (float s = 0f; s < 1200f; s += 10f) { var p = dir * s; top = Mathf.Max(top, T.Gen.Height(p.x, p.y) - v.FloorAt(p.x, p.y)); }
                for (float s = 0f; s < 1200f; s += 5f)
                {
                    var p = dir * s; float rise = T.Gen.Height(p.x, p.y) - v.FloorAt(p.x, p.y);
                    if (rise >= 0.5f * top) { if (s < bestRise) { bestRise = s; best = p; bestDir = dir; } break; }
                }
            }
            var src = T.Camera.GetComponent<Camera>(); var go = new GameObject("BIOME1 wall view"); var cam = go.AddComponent<Camera>(); cam.CopyFrom(src); cam.depth = src.depth + 10f;
            var at = new Vector3(best.x, T.Gen.Height(best.x, best.y) + 2f, best.y); var look = new Vector3(-bestDir.x, 0f, -bestDir.y);
            go.transform.SetPositionAndRotation(at, Quaternion.LookRotation(look) * Quaternion.Euler(6f, 0f, 0f));
            Log($"wall view: {bestRise:0} m out across the valley, {at.y - v.FloorAt(best.x, best.y):0} m above the floor");
            yield return Shot("8_half_up_the_wall_across");
            Object.Destroy(go);
        }
        // ICE-N (Lead 12-15): from the start pond's shore at eye height, aimed at its bare patch (a camera of its own, no body in the
        // frame): the shore point is the first dry land going from the patch toward the spawn, 2 m further on
        static IEnumerator BareView(TerrainOne T, ValleyMap v)
        {
            var pc = v.PondBareWorld; if (float.IsNaN(pc.x)) { Log("bare view: no start pond"); yield break; }
            var dir = (-pc).sqrMagnitude > 1f ? (-pc).normalized : Vector2.right; Vector2 shore = pc; float s = 0f;
            for (; s < 300f; s += 0.5f) { var p = pc + dir * s; if (!(T.Gen.WaterLevel(p.x, p.y) > T.Gen.Height(p.x, p.y))) { shore = p + dir * 2f; break; } }
            var src = T.Camera.GetComponent<Camera>(); var go = new GameObject("BIOME1 bare view"); var cam = go.AddComponent<Camera>(); cam.CopyFrom(src); cam.depth = src.depth + 10f;
            var at = new Vector3(shore.x, T.Gen.Height(shore.x, shore.y) + 1.7f, shore.y); var target = new Vector3(pc.x, T.Gen.WaterLevel(pc.x, pc.y), pc.y);
            go.transform.SetPositionAndRotation(at, Quaternion.LookRotation(target - at));
            Log($"bare view: patch {pc.magnitude:0} m from the spawn, shore {s + 2f:0} m from it, eye 1.7 m");
            yield return Shot("2b_shore_to_bare_patch");
            Object.Destroy(go);
        }
        static IEnumerator Gate()
        {
            TerrainOne T = null;
            while (T == null || !T.Ready) { T = Object.FindFirstObjectByType<TerrainOne>(); yield return null; }
            yield return Seconds(4f);
            var v = T.Gen.Valley; Check("the land is the valley", v != null); if (v == null) yield break;
            Log("valley " + v.Describe());
            var g = T.Ground; int wet = 0, snowy = 0, frozen = 0, frozenSnowy = 0, bare = 0, thin = 0, land = 0; double iceSnow = 0, landSnow = 0;
            for (int j = 0; j < g.Nz; j++) for (int i = 0; i < g.Nx; i++)
            {
                if (g.WaterAt(i, j) == GE.Survival.Core.GroundData.NoWater || !(g.WaterAt(i, j) > g.GroundAt(i, j))) { if (g.KindAt(i, j) != GE.Survival.Core.GroundKind.Rock) { land++; landSnow += g.SnowAt(i, j); } continue; }
                if (g.WaterPoint(g.Index(i, j))) { wet++; if (g.SnowAt(i, j) > 0.001f) snowy++; }
                else { frozen++; iceSnow += g.SnowAt(i, j); if (g.SnowAt(i, j) > 0.001f) frozenSnowy++; if (g.SnowAt(i, j) < 0.03f) bare++; if (g.IceAt(i, j) < 0.1f) thin++; }
            }
            float iceMean = frozen > 0 ? (float)(iceSnow / frozen) : 0f, landMean = land > 0 ? (float)(landSnow / land) : 0f;
            Log($"water points in the window: open {wet} (with snow {snowy}), frozen {frozen} (with snow {frozenSnowy}, bare {bare}, under 10 cm thick {thin}); snow on the ice {iceMean * 100f:0.0} cm vs land {landMean * 100f:0.0} cm; stand-in sheets {T.WaterBodies}");
            Check("no snow on open water", snowy == 0);
            if (Open) Check("open water in the window", wet > 0 && frozen == 0);
            else
            {
                Check("frozen water in the window", frozen > 0 && (Ice || wet > 0)); // the settings: open water at the mouths and riffles too
                Check("the ice reads: less snow than on land, bare patches, a thin edge", iceMean < 0.7f * landMean && bare > frozen / 100 && thin > 0);
            }
            Check("the spawn is dry", T.Gen.WaterLevel(0f, 0f) <= T.Gen.Height(0f, 0f));
            // the ground views through the weather's own fog (what he walks in), no falling snow
            T.SetFog(0); T.SetFlakeStep(2); GE.Survival.Core.ViewOptions.FogEndM = 0f;
            float upYaw = Mathf.Atan2(v.Up.x, v.Up.y) * Mathf.Rad2Deg, pondYaw = Mathf.Atan2(v.PondCentre.x, v.PondCentre.y) * Mathf.Rad2Deg;
            T.Camera.ResetView(upYaw); yield return Shot("1_spawn_up_valley");
            T.Camera.ResetView(pondYaw); yield return Shot("2_spawn_to_pond");
            yield return BareView(T, v);
            T.SetFogStep(0); yield return Shot("3_spawn_to_pond_night1_fog"); GE.Survival.Core.ViewOptions.FogEndM = 0f;
            GE.Survival.Core.ViewOptions.FogEndM = 6000f; GE.Survival.Core.ViewOptions.FogStartM = 5000f; T.SetFog(2); T.SetHighView(true); T.Camera.ResetView(upYaw); yield return Shot("4_high_view_up_valley");
            T.Camera.ResetView(upYaw + 180f); yield return Shot("5_high_view_down_valley");
            T.SetHighView(false); T.SetFog(0); GE.Survival.Core.ViewOptions.FogEndM = 0f; GE.Survival.Core.ViewOptions.FogStartM = -1f;
            yield return WallView(T, v);
            T.SetMapShown(true); yield return Shot("6_f3_map"); T.SetMapShown(false); DumpLand(v);
            // the wade: dry floor speed first (2 s walking away from the pond), then in the pond's middle
            var P = T.Player; var input = Object.FindFirstObjectByType<GE.Survival.Core.WalkerInput>(); if (input) input.enabled = false; // the keys would zero Move
            var away = -new Vector3(v.PondCentre.x, 0f, v.PondCentre.y).normalized;
            float awayYaw = Mathf.Atan2(away.x, away.z) * Mathf.Rad2Deg;
            P.Place(new Vector3(0f, T.Ground.SurfaceHeight(0f, 0f), 0f), awayYaw); P.Move = new Vector2(0f, 1f);
            yield return Seconds(2.5f); float dry = P.Speed; P.Move = Vector2.zero; float feltDry = P.Env.FeltC, wet0 = P.Wet;
            var mid = new Vector3(v.PondCentre.x, 0f, v.PondCentre.y); mid.y = T.Ground.SurfaceHeight(mid.x, mid.z);
            P.Place(mid, awayYaw + 90f); yield return Seconds(1f);
            T.Camera.ResetView(awayYaw + 90f); P.Move = new Vector2(0f, 1f);
            yield return Seconds(2.5f); float wade = P.Speed, depth = P.WaterHere;
            yield return Shot("7_wading_in_the_pond"); P.Move = Vector2.zero;
            float walkS = P.Settings.walkSpeed;
            Log($"walk speed: floor with its born snow {dry:0.00} m/s, wading at {depth:0.00} m deep {wade:0.00} m/s (bare walk {walkS:0.00}; wade {wade / walkS:0.00} of it)");
            if (!Open) Check("on the ice: no wading", depth < 0.01f);
            else Check("wading is slowed by its depth", depth > 0.2f && wade < walkS * (P.Settings.wadeFactor + 0.1f));
            // ICE-WET-1: the water wet the body (any walker's rule); it feels colder by it, the HUD says so, it dries slowly out of it
            var snowRig = Object.FindFirstObjectByType<GE.Survival.Snow.SnowRig>(); float wetIn = P.Wet, wetC = P.Env.WetC; string signs = snowRig ? snowRig.HudSigns : "";
            P.Place(new Vector3(0f, T.Ground.SurfaceHeight(0f, 0f), 0f), upYaw); yield return Seconds(4f); float wetOut = P.Wet, feltOut = P.Env.FeltC;
            Log($"wet: dry walk {wet0:0.00}, after the wade {wetIn:0.00} ({wetC:0.0} C colder; HUD signs '{signs.Trim()}'), 4 s out of the water {wetOut:0.00}; felt dry {feltDry:0.0} C, wet out of the water {feltOut:0.0} C");
            if (!Open) Check("on the ice: not wet", wetIn < 0.01f);
            else
            {
                Check("the wade wets the body and it feels colder", wetIn > 0.5f && wetC > 5f && feltOut < feltDry - 3f);
                Check("the HUD says wet", signs.Contains("wet"));
                Check("out of the water it dries, slowly", wetOut < wetIn && wetOut > wetIn - 0.1f);
            }
            if (Net) yield return NetWalkStills(T, v, P);
            if (input) input.enabled = true;
        }
        // VALLEY-NET-1 stage B: standing at the nearest junction, and at the foot of the nearest hanging step looking up it
        static IEnumerator NetWalkStills(TerrainOne T, ValleyMap v, GE.Survival.Core.Walker P)
        {
            if (v.NetJunctionNear(out var ja, out int arms))
            {
                var dir = (-ja).normalized; var at = ja + dir * 40f; float yaw = Mathf.Atan2(-dir.x, -dir.y) * Mathf.Rad2Deg;
                P.Place(new Vector3(at.x, T.Ground.SurfaceHeight(at.x, at.y), at.y), yaw); yield return Seconds(6f); T.Camera.ResetView(yaw);
                Log($"junction: {arms}-way, {ja.magnitude:0} m from the spawn; standing 40 m short of it on the spawn's side");
                yield return Shot("9_walk_at_a_junction");
            }
            else Log("junction: none in the map");
            if (v.NetStepNear(out var top, out var foot, out float drop, out float steep))
            {
                // beside its bed, not in its water
                var up = (top - foot).normalized; var at = foot - up * 30f + new Vector2(-up.y, up.x) * 14f; float yaw = Mathf.Atan2(up.x, up.y) * Mathf.Rad2Deg;
                P.Place(new Vector3(at.x, T.Ground.SurfaceHeight(at.x, at.y), at.y), yaw); yield return Seconds(6f); T.Camera.ResetView(yaw);
                Log($"hanging step: {top.magnitude:0} m from the spawn, the river falls {drop:0.0} m in 50 m; steepest bed {steep:0} deg (walk limit about 26)");
                yield return Shot("10_walk_at_a_hanging_step");
            }
            else Log("hanging step: none in the map (no 12 m fall in 50 m)");
        }
    }
}
