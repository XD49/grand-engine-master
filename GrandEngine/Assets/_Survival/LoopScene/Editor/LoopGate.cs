using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.FireScene;
using GE.Survival.Items;
using GE.Survival.Loop;
using GE.Survival.Move;
using GE.Survival.One;
using GE.Survival.Terrain;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.LoopScene.EditorTools
{
    // LOOPA gate (step A): -loopSeed N (default 1). Makes Survival_Loop, plays it on seed N and checks that every part of
    // the first loop is there and alive on the river land: the land, the home over its water, the dying fire and empty kit,
    // the burnt patch, the snags and the stand (NightScene), the placed items near home, the cold working away from the
    // fire, a night by the fire with no frame over 50 ms; stills into reports/loopscene/seedN/. Exit 0 = passed.
    public static class LoopGate
    {
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static bool running; static int errors; static string firstError = ""; static double t0;
        static readonly List<string> fails = new List<string>(); static int seed = 1, seedWas = 1; static string outDir;

        public static void RunAndQuit()
        {
            var args = System.Environment.GetCommandLineArgs(); int ai = System.Array.IndexOf(args, "-loopSeed");
            if (ai >= 0 && ai + 1 < args.Length && int.TryParse(args[ai + 1], out int sd)) seed = sd;
            outDir = Path.GetFullPath(Path.Combine(Application.dataPath, $"../../reports/loopscene/seed{seed}/")); Directory.CreateDirectory(outDir); File.Delete(outDir + "stills.txt");
            running = true; errors = 0; firstError = ""; fails.Clear();
            Application.logMessageReceived += OnLog;
            LoopSceneTools.Make(); var land = LoopSceneTools.Land(); seedWas = land.seed; land.seed = seed; // in memory only (put back in Done)
            EditorSceneManager.OpenScene(LoopSceneTools.ScenePath);
            jobs.Clear(); jobs.Push(Run()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static void OnLog(string msg, string stack, LogType type)
        {
            if (type != LogType.Error && type != LogType.Exception && type != LogType.Assert) return;
            errors++; if (firstError == "") firstError = msg + " | " + (stack ?? "").Split('\n')[0];
        }
        static void Done()
        {
            running = false; EditorApplication.update -= Step; Application.logMessageReceived -= OnLog;
            LoopSceneTools.Land().seed = seedWas;
            Debug.Log($"LOOPA errors logged: {errors}" + (errors > 0 ? " (first: " + firstError + ")" : ""));
            if (errors > 0) fails.Add("errors logged");
            foreach (var f in fails) Debug.Log("LOOPA FAIL " + f);
            bool ok = fails.Count == 0;
            Debug.Log($"LOOPA GATE seed {seed} " + (ok ? "PASSED" : "FAILED"));
            EditorApplication.Exit(ok ? 0 : 1);
        }
        static void Step()
        {
            if (!running) return;
            if (EditorApplication.timeSinceStartup - t0 > 1500) { fails.Add("timeout"); Done(); return; }
            if (!EditorApplication.isPlaying || jobs.Count == 0) return;
            try { var top = jobs.Peek(); if (top.MoveNext()) { if (top.Current is IEnumerator inner) jobs.Push(inner); } else jobs.Pop(); }
            catch (System.Exception e) { Debug.Log("LOOPA exception " + e); fails.Add("exception"); Done(); }
        }
        static IEnumerator Seconds(float s) { float until = Time.time + s; while (Time.time < until) yield return null; }
        static void Check(bool ok, string what) { Debug.Log($"LOOPA {(ok ? "ok" : "NOT")}: {what}"); if (!ok) fails.Add(what); }

        static TerrainOne T => Object.FindAnyObjectByType<TerrainOne>();
        static OneRig O => Object.FindAnyObjectByType<OneRig>();
        static LoopRig L => Object.FindAnyObjectByType<LoopRig>();
        static NightScene N => Object.FindAnyObjectByType<NightScene>();
        static WoodFireRig W => Object.FindAnyObjectByType<WoodFireRig>();
        static ColdBody C => Object.FindAnyObjectByType<ColdBody>();
        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
        static void Face(Vector3 from, Vector3 to)
        {
            var d = Flat(to - from); float yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
            O.Move.Place(from, yaw); var fc = O.Valley.Camera; if (fc) { fc.Yaw = yaw; fc.Pitch = 12f; }
        }

        static IEnumerator Run()
        {
            float t = Time.time;
            while ((T == null || !T.Ready || O == null || !O.Ready || W == null || !W.Ready || N == null || L == null || L.Burnt.Count == 0) && Time.time - t < 120f) yield return null;
            Check(T != null && T.Ready && O != null && O.Ready && W != null && W.Ready, $"the scene is ready in {Time.time - t:0} s (land, rigs, fire)");
            if (fails.Count > 0) { Done(); yield break; }
            var ns = N; var loop = L; var rig = W; var cold = C; var g = T.Gen; var ls = loop.settings;
            yield return Seconds(3f);

            Transform bodyT = null; foreach (Transform c in O.Valley.Player.transform) if (c.name.StartsWith("Body: ") && c.gameObject.activeInHierarchy) bodyT = c;
            var cap = O.Valley.Player.transform.Find("Body");
            Check(bodyT != null && (cap == null || !cap.gameObject.activeSelf), $"the body is on the player ({(bodyT ? bodyT.name : "none")}), the grey capsule hidden");

            // 1. the land: the river net, seed N, the home over its water
            Check(g.Valley != null && T.Seed == seed, $"the land is the river net, seed {T.Seed}");
            var pc = g.Valley.PondCentre; float pond = g.WaterLevel(pc.x, pc.y, out _, out _), home = g.Height(0f, 0f);
            Check(home - pond >= 1.4f, $"home {home - pond:0.00} m over the start pond's water (pond centre {pc.magnitude:0} m away)");

            // 2. the start: a dying fire, hands only, the burnt patch, the snags and the stand
            Check(ns.Settings.startKit.Count == 0 && rig.Matches == 0, $"hands only: kit [{string.Join(",", ns.Settings.startKit)}], matches {rig.Matches}");
            Check(!loop.CampDead(), $"the starter fire is alive: {ns.CampKw():0.0} kW");
            float fireFromHome = Flat(ns.Camp - O.Valley.Player.transform.position).magnitude;
            Check(loop.Burnt.Count == ls.burntCount, $"burnt trees planted {loop.Burnt.Count} of {ls.burntCount}");
            Check(ns.Snags.Count == ns.Settings.snagM.Length, $"thin dead trees (snags) {ns.Snags.Count} of {ns.Settings.snagM.Length}");
            Check(ns.Stand.Count >= ns.Settings.standTrees * 0.8f, $"dead stand trees {ns.Stand.Count} of {ns.Settings.standTrees}");
            float nb = loop.Burnt.Count > 0 ? loop.Burnt.Min(b => Flat(b.At - ns.Camp).magnitude) : -1f, fb = loop.Burnt.Count > 0 ? loop.Burnt.Max(b => Flat(b.At - ns.Camp).magnitude) : -1f;
            Debug.Log($"LOOPA camp: fire {fireFromHome:0.0} m from the player, burnt {nb:0}-{fb:0} m, snags {string.Join(",", ns.Snags.Select(s => Flat(s.At - ns.Camp).magnitude.ToString("0")))} m, stand {ns.Stand.Count}");
            Shot("01_start", null, null, $"seed {seed}: the start, a dying fire ({ns.CampKw():0.0} kW), hands only");
            var side = Vector3.Cross(Vector3.up, ns.Upwind);
            Shot("02_camp_from_above", ns.Camp - ns.Upwind * 14f + side * 6f + Vector3.up * 16f, ns.Camp + ns.Upwind * 14f, $"seed {seed}: the camp, burnt patch upwind {nb:0}-{fb:0} m, snags out to {(ns.Snags.Count > 0 ? ns.Snags.Max(s => Flat(s.At - ns.Camp).magnitude) : 0):0} m");

            // 3. the placed items near home
            yield return Seconds(8f);
            var p0 = O.Valley.Player.transform.position; var near = new Dictionary<string, int>(); int all = 0;
            foreach (var it in Object.FindObjectsByType<ItemThing>(FindObjectsSortMode.None)) { if (Flat(it.transform.position - p0).magnitude > 150f) continue; all++; var parts = (it.Key ?? "?").Split(':'); var kind = parts.Length > 2 ? parts[2] : it.Key; near.TryGetValue(kind, out int n); near[kind] = n + 1; }
            Check(all > 0, $"placed items within 150 m of home: {all} ({string.Join(", ", near.OrderByDescending(k => k.Value).Take(8).Select(k => k.Key + " " + k.Value))})");

            // the nearest bank with stones (cobble or edge rock): a still from eye height 4 m off, on the home side
            ItemThing stone = null; float sd2 = 1e9f;
            foreach (var it in Object.FindObjectsByType<ItemThing>(FindObjectsSortMode.None))
            {
                var kp = (it.Key ?? "").Split(':'); var kd = kp.Length > 2 ? kp[2] : ""; if (kd != "cobble" && kd != "edge_rock") continue;
                float dd = Flat(it.transform.position - p0).magnitude; if (dd < sd2) { sd2 = dd; stone = it; }
            }
            Check(stone != null, $"stones on a bank near home: nearest {(stone ? sd2.ToString("0") + " m" : "none")}");
            if (stone)
            {
                var sp = stone.transform.position; var back = Flat(p0 - sp); back = back.sqrMagnitude > 1e-3f ? back.normalized : Vector3.back;
                var eye = sp + back * 4f; eye.y = O.Valley.Ground.SurfaceHeight(eye.x, eye.z) + 1.6f;
                Shot("03_bank_stones", eye, sp, $"seed {seed}: the nearest bank stones, {sd2:0} m from home");
            }

            // 4. the cold works: 25 m from the fire the warmth falls
            var away = ns.Camp + ns.Upwind * 25f; away.y = O.Valley.Ground.SurfaceHeight(away.x, away.z); Face(away, ns.Camp);
            float w0 = cold.Warmth; yield return Seconds(10f);
            Check(cold.Warmth < w0 || cold.RateNow < 0f, $"cold away from the fire: warmth {w0:0.0} -> {cold.Warmth:0.0} in 10 s (felt {cold.FeltNow:0} C)");
            cold.Warmth = 100f;

            // 5. a night by the fire: the clock to dusk and on into the night, stand at the fire, frames watched
            var stand = ns.Camp - ns.Upwind * 1.6f; stand.y = O.Valley.Ground.SurfaceHeight(stand.x, stand.z); Face(stand, ns.Camp);
            O.Clock.Set(DayClock.DayS(O.Clock.S) + DayClock.NightS(O.Clock.S) * 0.4f); // the night's middle (the cycle starts at dawn: day, then night)
            Check(O.Clock.Night, $"the clock is in the night ({O.Clock.Face})");
            yield return Seconds(5f);
            float worst = 0f; int over = 0, frames = 0; float until = Time.time + 45f; float kwN = ns.CampKw();
            while (Time.time < until) { float dt = Time.unscaledDeltaTime * 1000f; frames++; worst = Mathf.Max(worst, dt); if (dt > 50f) over++; yield return null; }
            Check(over == 0, $"45 s of night at the fire: {over} of {frames} frames over 50 ms (worst {worst:0} ms)");
            Debug.Log($"LOOPA night: fire {kwN:0.0} -> {ns.CampKw():0.0} kW, warmth {cold.Warmth:0} (felt {cold.FeltNow:0} C), air {O.Clock.Air:0} C, run over {loop.RunOver}");
            Shot("04_night_at_fire", null, null, $"seed {seed}: night at {O.Clock.Face}, fire {ns.CampKw():0.0} kW, warmth {cold.Warmth:0}");
            Done();
        }

        static void Shot(string name, Vector3? camAt, Vector3? lookAt, string note)
        {
            var fc = O.Valley.Camera; var cam = fc ? fc.GetComponent<Camera>() : Camera.main;
            if (camAt.HasValue && fc) fc.enabled = false;
            if (camAt.HasValue) { cam.transform.position = camAt.Value; cam.transform.LookAt(lookAt.Value); }
            const int Wd = 1280, Ht = 720;
            var rt = RenderTexture.GetTemporary(Wd, Ht, 24); var old = cam.targetTexture; cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
            var tex = new Texture2D(Wd, Ht, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, Wd, Ht), 0, 0); tex.Apply();
            RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt);
            File.WriteAllBytes(outDir + name + ".png", tex.EncodeToPNG()); Object.DestroyImmediate(tex);
            if (fc) fc.enabled = true;
            File.AppendAllText(outDir + "stills.txt", $"{name}.png: {note}\n");
            Debug.Log($"LOOPA still {name}: {note}");
        }
    }
}
