using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Items;
using GE.Survival.Loop;
using GE.Survival.Move;
using GE.Survival.One;
using GE.Survival.Terrain;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace GE.Survival.LoopScene.EditorTools
{
    // LOOPA gate (step A): -loopSeed N (default 1). Makes Survival_Loop, plays it on seed N and checks that every part of
    // the first loop is there and alive on the river land: the land, the home over its water, the dying fire and empty kit,
    // the burnt patch, the snags and the stand (NightScene), the placed items near home, the cold working away from the
    // fire, a night by the fire with no frame over 50 ms; stills into reports/loopscene/seedN/. Exit 0 = passed.
    public static partial class LoopGate
    {
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static bool running; static int errors; static string firstError = ""; static double t0;
        static readonly List<string> fails = new List<string>(); static int seed = 1, seedWas = 1; static string outDir;
        static bool clip, recording; static int frameN; // -loopClip: the play beat's frames into seedN/clip/ (ffmpeg makes the mp4 outside)

        public static void RunAndQuit()
        {
            var args = System.Environment.GetCommandLineArgs(); int ai = System.Array.IndexOf(args, "-loopSeed");
            if (ai >= 0 && ai + 1 < args.Length && int.TryParse(args[ai + 1], out int sd)) seed = sd;
            clip = System.Array.IndexOf(args, "-loopClip") >= 0; frameN = 0;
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
            if (EditorApplication.timeSinceStartup - t0 > (sweepMode ? 5400 : 1500)) { fails.Add("timeout"); Done(); return; }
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
            while ((T == null || !T.Ready || O == null || !O.Ready || W == null || !W.Ready || N == null || L == null || Object.FindAnyObjectByType<GE.Survival.Camp.CampRig>() == null || Object.FindAnyObjectByType<GE.Survival.Camp.CampRig>().Planted == 0) && Time.time - t < 120f) yield return null;
            Check(T != null && T.Ready && O != null && O.Ready && W != null && W.Ready, $"the scene is ready in {Time.time - t:0} s (land, rigs, fire)");
            if (fails.Count > 0) { Done(); yield break; }
            var ns = N; var loop = L; var rig = W; var cold = C; var g = T.Gen; var ls = loop.settings;
            yield return Seconds(3f);

            Transform bodyT = null; foreach (Transform c in O.Valley.Player.transform) if (c.name.StartsWith("Body: ") && c.gameObject.activeInHierarchy) bodyT = c;
            var cap = O.Valley.Player.transform.Find("Body");
            Check(bodyT != null && (cap == null || !cap.gameObject.activeSelf), $"the body is on the player ({(bodyT ? bodyT.name : "none")}), the grey capsule hidden");

            // 1. the land: the river net, seed N, the home over its water
            Check(g.Valley != null && T.Seed == seed, $"the land is the river net, seed {T.Seed}");
            { float home = g.Height(0f, 0f), bd = float.MaxValue, lvl = 0f;
              for (int j = -200; j <= 200; j++) for (int i = -200; i <= 200; i++) { float x = i * 2f, z = j * 2f, d = x * x + z * z; if (d >= bd) continue; float wl = g.WaterLevel(x, z); if (wl > g.Height(x, z) + 0.05f) { bd = d; lvl = wl; } }
              Check(bd < float.MaxValue && home - lvl >= 1.4f, $"home (= the page dot) {home - lvl:0.00} m over its nearest water, {Mathf.Sqrt(bd):0} m away"); }

            {   // WATER-W: ValleyMap.WaterWithin = WaterNear(..).Water != None, faster (Lead: ~46 us vs ~0.9 ms)
                var vm = g.Valley; var rnd = new System.Random(7); int same = 0, n = 3000, wet = 0; var pi = new PointInfo();
                var xs = new float[n]; var zs = new float[n]; var rs = new float[n]; for (int i = 0; i < n; i++) { xs[i] = (float)(rnd.NextDouble() * 400 - 200); zs[i] = (float)(rnd.NextDouble() * 400 - 200); rs[i] = i % 3 == 0 ? 4f : i % 3 == 1 ? 1.5f : 12f; }
                var sw = System.Diagnostics.Stopwatch.StartNew(); var a = new bool[n]; for (int i = 0; i < n; i++) { pi = new PointInfo(); vm.WaterNear(xs[i], zs[i], rs[i], ref pi); a[i] = pi.Water != PointWater.None; }
                double tOld = sw.Elapsed.TotalMilliseconds * 1000.0 / n; sw.Restart();
                for (int i = 0; i < n; i++) { bool b = vm.WaterWithin(xs[i], zs[i], rs[i]); if (b == a[i]) same++; if (b) wet++; }
                double tNew = sw.Elapsed.TotalMilliseconds * 1000.0 / n;
                Check(same == n, $"WATER-W: ValleyMap.WaterWithin agrees with WaterNear at {same} / {n} points ({wet} with water in reach 1.5/4/12 m); {tNew:0} us a call vs {tOld:0} us");
            }
            // 2. the start: a dying fire, hands only, the burnt patch, the snags and the stand
            Check(ns.Settings.startKit.Count == 0 && rig.Matches == ls.startMatches, $"hands only, but for his matches (CAMP-ANYWHERE-1): kit [{string.Join(",", ns.Settings.startKit)}], matches {rig.Matches} of {ls.startMatches}");
            Check(!loop.CampDead(), $"the starter fire is alive: {ns.CampKw():0.0} kW");
            float fireFromHome = Flat(ns.Camp - O.Valley.Player.transform.position).magnitude;
            var camp = Object.FindAnyObjectByType<GE.Survival.Camp.CampRig>(); var cs = camp.settings; var homeP = camp.HomeAt;
            Check(ls.burntCount == 0 && loop.Burnt.Count == 0, $"the loop's own burnt patch is off in this scene (burntCount {ls.burntCount}); the camp places it");
            float bMin = camp.Burnt.Count > 0 ? camp.Burnt.Min(b => Flat(b.At - ns.Camp).magnitude) : -1f, bMax = camp.Burnt.Count > 0 ? camp.Burnt.Max(b => Flat(b.At - ns.Camp).magnitude) : -1f;
            Check(camp.Burnt.Count == cs.burntCount && camp.Burnt.All(b => b.Burnt) && bMin >= cs.burntFromM - 1f && bMax <= cs.burntToM + 1f, $"burnt patch {camp.Burnt.Count} of {cs.burntCount}, flagged, {bMin:0.0}-{bMax:0.0} m past the fire (asked {cs.burntFromM:0}-{cs.burntToM:0})");
            int burntInForest = rig.GetComponent<WoodAxe>().Trees.Count(x => x.Burnt);
            Check(burntInForest == cs.burntCount, $"the forest holds {burntInForest} burnt trees (no leftover from an earlier plant; camp planted {camp.Planted}x)");
            float sMin = ns.Snags.Count > 0 ? ns.Snags.Min(s => Flat(s.At - ns.Camp).magnitude) : -1f;
            Check(ns.Snags.Count == cs.thinDeadM.Length && sMin >= 29f, $"thin dead trees {ns.Snags.Count} of {cs.thinDeadM.Length}, nearest {sMin:0} m from the fire");
            var bigDs = camp.Bigs.Select(b => Flat(b.At - ns.Camp).magnitude).ToList(); bool bigsOk = camp.Bigs.Count == cs.bigAtM.Length;
            for (int k = 0; k < camp.Bigs.Count && k < cs.bigAtM.Length; k++) bigsOk &= Mathf.Abs(bigDs[k] - cs.bigAtM[k]) <= cs.bigBandM + 1f;
            Check(bigsOk, $"big trees {camp.Bigs.Count} of {cs.bigAtM.Length}, {string.Join(" / ", bigDs.Select(d => d.ToString("0")))} m from the fire (asked {string.Join(" / ", cs.bigAtM)} +-{cs.bigBandM:0}; {cs.bigButtCm:0} cm butt)");
            float stMax = camp.Stones.Count > 0 ? camp.Stones.Where(s => s).Max(s => Flat(s.transform.position - homeP).magnitude) : -1f;
            Check(camp.Stones.Count == cs.cobbles + cs.edgeRocks + cs.reedTufts && stMax <= 40f, $"by home: {camp.Stones.Count} stones/reeds, furthest {stMax:0} m from home");
            var campThings = new List<Vector3>(); campThings.Add(ns.Camp); campThings.AddRange(camp.Burnt.Select(b => b.At)); campThings.AddRange(ns.Snags.Select(s => s.At)); campThings.AddRange(camp.Bigs.Select(b => b.At)); campThings.AddRange(camp.Stones.Where(s => s).Select(s => s.transform.position));
            int across = campThings.Count(p => !camp.Reachable(p, 0f));
            Check(across == 0, $"the camp on the land side: {campThings.Count - across} of {campThings.Count} things reached from home with no water crossed (land side {Mathf.Atan2(camp.LandDir.x, camp.LandDir.z) * Mathf.Rad2Deg:0} deg, dry {camp.LandReachM:0} m)");
            Check(ns.Stand.Count >= ns.Settings.standTrees * 0.8f, $"dead stand trees {ns.Stand.Count} of {ns.Settings.standTrees}");
            { // TIER-0 (director 12-17): one thin dead tree lying whole 5-8 m from the fire; a cobble 2-3 m from it and more within 10 m
              var ly = camp.Lying; float lo = 1e9f, hi = 0f;
              if (ly != null) for (int q = 0; q <= 10; q++) { float d = Flat(Vector3.Lerp(ly.A, ly.B, q / 10f) - ns.Camp).magnitude; lo = Mathf.Min(lo, d); hi = Mathf.Max(hi, d); }
              Check(ly != null && rig.W.Pieces.Contains(ly) && lo >= cs.lyingFromM - 0.3f && hi <= cs.lyingToM + 0.3f, $"TIER-0: a thin dead tree lies whole by the fire: {(ly != null ? $"{ly.Kind} {ly.Cm:0} cm x {ly.Len:0.0} m, {ly.Kg:0} kg, {lo:0.0}-{hi:0.0} m from the fire" : "none")}");
              var cobs = camp.Stones.Where(s => s && s.Id == cs.cobbleId).Select(s => Flat(s.transform.position - ns.Camp).magnitude).OrderBy(d => d).ToList();
              Check(cobs.Count >= 3 && cobs[0] >= cs.firstCobbleFromM - 0.2f && cobs[0] <= cs.firstCobbleToM + 0.2f && cobs.All(d => d <= cs.cobblesNearM + 0.2f), $"TIER-0: cobbles by the fire at {string.Join(" / ", cobs.Select(d => d.ToString("0.0")))} m");
              int sticks = rig.W.Pieces.Count(p => !p.Held && (p.Kind == "stick" || p.Kind == "twig") && Flat(p.Mid - ns.Camp).magnitude <= 10f);
              Debug.Log($"LOOPA tier 0: {sticks} sticks and kindling pieces within 10 m of the fire");
              if (ly != null) { var lm = (ly.A + ly.B) * 0.5f; var eye = ns.Camp + Flat(ns.Camp - lm).normalized * 3f; eye.y = O.Valley.Ground.SurfaceHeight(eye.x, eye.z) + 2.2f; Shot("01t_tier0_lying_tree", eye, lm, $"seed {seed}: the thin dead tree lying by the fire, cobbles near"); } }
            float nb = bMin, fb = bMax;
            Debug.Log($"LOOPA camp: fire {fireFromHome:0.0} m from the player, burnt {nb:0}-{fb:0} m, snags {string.Join(",", ns.Snags.Select(s => Flat(s.At - ns.Camp).magnitude.ToString("0")))} m, stand {ns.Stand.Count}");
            { // probe: what lies under the dark blob's pixel in the start still (928, 187 of 1280 x 720)
              var cam = Camera.main; if (cam) { var ray = cam.ViewportPointToRay(new Vector3(928f / 1280f, 1f - 187f / 720f, 0f));
                foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None).Where(r => r.enabled && r.bounds.IntersectRay(ray)).OrderBy(r => r.bounds.SqrDistance(ray.origin)).Take(12))
                { string path = r.name; for (var p = r.transform.parent; p != null; p = p.parent) path = p.name + "/" + path; var b = r.bounds;
                  Debug.Log($"LOOPA probe ray: {path} [{r.GetType().Name}] mat {(r.sharedMaterial ? r.sharedMaterial.name : "-")} at {Mathf.Sqrt(b.SqrDistance(ray.origin)):0} m, size {b.size.x:0.0}x{b.size.y:0.0}x{b.size.z:0.0}, centre {b.center}"); } } }
            Shot("01_start", null, null, $"seed {seed}: the start, a dying fire ({ns.CampKw():0.0} kW), hands only");
            { // FOG-DAY 2 (director 12-17): the two-part day fog, read at 30 / 45 / 100 / 200 m at low drift, high drift and a forced lift
              var df = Object.FindAnyObjectByType<GE.Survival.Camp.DayFog>(); var ts = T.Settings;
              Check(df != null && df.On, $"FOG: the two-part day fog is on ({(df != null ? "found" : "missing")})");
              Check(ts.shape.valley.farHazeMax >= 0.999f, "FOG: the far land fogs out all the way outside a lift");
              string Read(string tag)
              {
                  if (df == null) return tag + ": no day fog";
                  return $"{tag}: drift {df.Drift:0.00}, lift {df.Lift:0.00}, weather scale {df.Scale:0.00} (tail {df.TailShare:0.00}), near {df.Points.x:0}/{df.Points.y:0}/{df.Points.z:0}/{df.Points.w:0} m, tail end {df.TailEndM:0} m, cap {df.Cap:0.000}; Unity fog {RenderSettings.fogStartDistance:0}-{RenderSettings.fogEndDistance:0} m; gone at 30 m {df.ShareAt(30f) * 100f:0.0} %, 45 m {df.ShareAt(45f) * 100f:0.0} %, 100 m {df.ShareAt(100f) * 100f:0.0} %, 200 m {df.ShareAt(200f) * 100f:0.0} %";
              }
              Debug.Log("LOOPA fog live " + Read("now"));
              float bestH = float.MinValue, bestA = 0f; var c0 = ns.Camp;
              for (int a = 0; a < 36; a++) { float an = a * 10f * Mathf.Deg2Rad; var q = c0 + new Vector3(Mathf.Sin(an), 0f, Mathf.Cos(an)) * 1500f; float h = T.Gen.Height(q.x, q.z); if (h > bestH) { bestH = h; bestA = an; } }
              var dir = new Vector3(Mathf.Sin(bestA), 0f, Mathf.Cos(bestA)); var eye = c0 - dir * 3f; eye.y = T.Ground.SurfaceHeight(eye.x, eye.z) + 1.7f;
              var far = c0 + dir * 120f; far.y = T.Ground.SurfaceHeight(far.x, far.z);
              GE.Survival.Camp.DayFog.ForceDrift = 0f; yield return Frames(3);
              Debug.Log("LOOPA fog " + Read("low drift"));
              bool site = T.Settings.startSiteOn; // PULL-1 (Lead 12-17): the new site has its own fog targets: near things readable to 60 m, far ridges tinted, not gone
              if (site && df != null) { Check(df.ShareAt(60f) < 0.4f, $"FOG (site): near things readable to 60 m ({df.ShareAt(60f) * 100f:0} % at 60 m)");
                                float edge = ts.farRadius * ts.farFogShut; // FAR-1 (director 12-18): the haze is total before the far land's edge; nearer it is not
                                Check(df.ShareAt(edge) >= 0.999f && df.ShareAt(edge * 0.5f) < 0.999f, $"FOG (site): the haze closes at the far land's edge, not before: {df.ShareAt(edge * 0.5f) * 100f:0.0} % at {edge * 0.5f:0} m, {df.ShareAt(edge) * 100f:0.0} % at {edge:0} m"); }
              if (!site && df != null) { Check(Mathf.Abs(df.ShareAt(30f) - 0.5f) < 0.08f && Mathf.Abs(df.ShareAt(45f) - 0.9f) < 0.05f, $"FOG: the near fade (half at 30 m, 90 % at 45 m): {df.ShareAt(30f) * 100f:0} % / {df.ShareAt(45f) * 100f:0} % (weather scale {df.Scale:0.00})");
                                Check(df.ShareAt(100f) >= 0.999f, $"FOG: low drift: gone by 100 m ({df.ShareAt(100f) * 100f:0.0} %)");  Check(df.ShareAt(3f) > 0.015f && df.ShareAt(3f) < 0.05f && Mathf.Abs(df.ShareAt(10f) - 0.10f) < 0.03f, $"FOG: the body keeps a light fog: {df.ShareAt(3f) * 100f:0.0} % at 3 m, {df.ShareAt(10f) * 100f:0.0} % at 10 m (fogLowShare {df.LowShare:0.00} at {df.LowM:0} m)"); }
              Shot("01f_fog_low_drift", eye, eye + dir * 60f, $"seed {seed}: day fog, the tail at its nearest ({(df ? df.TailEndM : 0f):0} m)");
              GE.Survival.Camp.DayFog.ForceDrift = 1f; yield return Frames(3);
              Debug.Log("LOOPA fog " + Read("high drift"));
              if (!site && df != null) Check(df.ShareAt(100f) > 0.97f && df.ShareAt(100f) < 0.995f && df.ShareAt(200f) < 1f, $"FOG: high drift: a faint tail at 100 / 200 m ({df.ShareAt(100f) * 100f:0.0} / {df.ShareAt(200f) * 100f:0.0} %)");
              Shot("01g_fog_tail_far", eye, eye + dir * 60f, $"seed {seed}: day fog, the tail far out ({(df ? df.TailEndM : 0f):0} m)");
              GE.Survival.Camp.DayFog.ForceLift = 1f; yield return Frames(3);
              Debug.Log("LOOPA fog " + Read("forced lift"));
              if (df != null) { var fl = Object.FindAnyObjectByType<FarLand>(); Check(df.Cap < 0.99f && df.TailEndM > ts.farRadius && fl != null && fl.FogMax < 0.05f, $"FOG: a lift runs the tail past the far land ({df.TailEndM:0} m, cap {df.Cap:0.000}, far land fog share {(fl ? fl.FogMax : -1f):0.00})"); }
              Shot("01m_toward_mountains", eye, eye + dir * 200f + Vector3.up * 25f, $"seed {seed}: a lift toward the highest far land ({bestA * Mathf.Rad2Deg:0} deg, {bestH - c0.y:0} m above the camp at 1.5 km)");
              GE.Survival.Camp.DayFog.ForceLift = -1f; GE.Survival.Camp.DayFog.ForceDrift = -1f; yield return Frames(3);
              if (df != null) Debug.Log($"LOOPA fog: this day's lift at {df.LiftAtS:0} s into the cycle");
              Shot("01h_fog_normal", null, null, $"seed {seed}: day fog as it is now (drift {(df ? df.Drift : 0f):0.00})"); }
            if (System.Environment.GetCommandLineArgs().Contains("-blobProbe"))
            { // the blob: each particle system off in turn, the start still again (Lead 12-17)
              var pss = Object.FindObjectsByType<ParticleSystemRenderer>(FindObjectsSortMode.None).Where(r => r.enabled).ToList(); int k = 0;
              foreach (var r in pss)
              { string path = r.name; for (var p = r.transform.parent; p != null; p = p.parent) path = p.name + "/" + path;
                r.enabled = false; Debug.Log($"LOOPA blob probe {k:00}: {path} off"); Shot($"01p_{k:00}", null, null, $"without {path}"); r.enabled = true; k++; }
              foreach (var r in pss) r.enabled = false; Shot("01p_all", null, null, "no particle systems"); foreach (var r in pss) r.enabled = true; }
            if (System.Environment.GetCommandLineArgs().Contains("-blobBisect")) BlobBisect();
            var side = Vector3.Cross(Vector3.up, ns.Upwind);
            Shot("02_camp_from_above", ns.Camp - ns.Upwind * 14f + side * 6f + Vector3.up * 16f, ns.Camp + ns.Upwind * 14f, $"seed {seed}: the camp, burnt patch upwind {nb:0}-{fb:0} m, snags out to {(ns.Snags.Count > 0 ? ns.Snags.Max(s => Flat(s.At - ns.Camp).magnitude) : 0):0} m");

            // nothing hangs in the air (Lead 12-17: a dark blob by the burnt patch): any item whose lowest point is over 0.3 m above the ground
            { var hang = new List<string>(); int seen = 0;
              foreach (var it in Object.FindObjectsByType<ItemThing>(FindObjectsSortMode.None))
              {
                  if (Flat(it.transform.position - homeP).magnitude > 120f || it.Id == "charred_bark") continue; // bark flakes sit on a trunk, off the ground by design
                  var rs = it.GetComponentsInChildren<Renderer>(); if (rs.Length == 0) continue; seen++;
                  var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds); float gy = O.Valley.Ground.SurfaceHeight(b.center.x, b.center.z);
                  if (b.min.y - gy > 0.3f) hang.Add($"{it.Id} ({it.Key}) {b.min.y - gy:0.0} m up, {b.size.x:0.0}x{b.size.y:0.0}x{b.size.z:0.0} m, {Flat(it.transform.position - ns.Camp).magnitude:0} m from the fire");
              }
              Check(hang.Count == 0, $"no item hangs in the air within 120 m of home ({seen} looked at){(hang.Count > 0 ? ": " + string.Join("; ", hang.Take(8)) : "")}");
              // probe: any drawn thing (not only items) 0.4 m+ wide whose bottom is over 0.3 m up, within 40 m of the fire
              foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None))
              {
                  var b = r.bounds; if (!r.enabled || Flat(b.center - ns.Camp).magnitude > 40f || b.size.x < 0.4f || b.size.z < 0.4f || b.size.x > 6f || b.size.z > 6f) continue;
                  float gy = O.Valley.Ground.SurfaceHeight(b.center.x, b.center.z); if (b.min.y - gy < 0.3f) continue;
                  string path = r.name; for (var p = r.transform.parent; p != null; p = p.parent) path = p.name + "/" + path;
                  Debug.Log($"LOOPA probe hang: {path} [{r.GetType().Name}] {b.min.y - gy:0.0} m up, {b.size.x:0.0}x{b.size.y:0.0}x{b.size.z:0.0}, {Flat(b.center - ns.Camp).magnitude:0} m from the fire");
              } }
            { var bc = camp.Burnt.Count > 0 ? camp.Burnt.Aggregate(Vector3.zero, (a, b2) => a + b2.At) / camp.Burnt.Count : ns.Camp + ns.Upwind * 10f;
              var eye = ns.Camp - ns.Upwind * 3f; eye.y = O.Valley.Ground.SurfaceHeight(eye.x, eye.z) + 1.7f; var look = bc; look.y = O.Valley.Ground.SurfaceHeight(bc.x, bc.z) + 1.5f;
              Shot("02b_burnt_patch", eye, look, $"seed {seed}: the burnt patch from behind the fire, eye height"); }

            // the play beat (Lead 12-17): by the real input path only: aim, reach, the keys' own calls, the walker's autopilot
            yield return Play(ns, loop, rig, camp);
            yield return RealInput(ns, rig, camp);
            yield return SwingAndStones(ns, loop, rig, camp);
            yield return PitProbe(ns, rig);
            yield return LyingCatch(ns, rig, camp);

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
                if (it.K >= 1 << 20) continue; // COBBLE-OPEN pieces are not the bank's
                float dd = Flat(it.transform.position - p0).magnitude; if (dd < sd2) { sd2 = dd; stone = it; }
            }
            Check(stone != null, $"stones on a bank near home: nearest {(stone ? sd2.ToString("0") + " m" : "none")}");
            { // WOOD-PLENTY-1 (director 12-17): no single cobbles on open ground any more (COBBLE-OPEN before it wanted one per 100 m2)
              int open = 0, openNear = 0; ItemThing oc = null; float od = 1e9f, R = 80f;
              foreach (var it in Object.FindObjectsByType<ItemThing>(FindObjectsSortMode.None))
              {
                  if (it.Id != "cobble" || it.K < 1 << 20) continue; float dd = Flat(it.transform.position - p0).magnitude; open++;
                  if (dd <= R) openNear++; if (dd < od) { od = dd; oc = it; }
              }
              Debug.Log($"LOOPA cobbles on open ground: {openNear} within {R:0} m of home ({openNear / (Mathf.PI * R * R / 100f):0.00} per 100 m2 of the disc), {open} in all, nearest {od:0} m");
              Check(open == 0, $"WOOD-PLENTY-1: no cobbles on open ground: {openNear} within {R:0} m, {open} in all");
              if (oc) { var sp = oc.transform.position; var back = Flat(p0 - sp); back = back.sqrMagnitude > 1e-3f ? back.normalized : Vector3.back;
                        var eye = sp + back * 3f; eye.y = O.Valley.Ground.SurfaceHeight(eye.x, eye.z) + 1.6f; Shot("03d_cobble_open_ground", eye, sp, $"seed {seed}: the nearest cobble on open ground, {od:0} m from home"); } }
            if (stone)
            {
                var sp = stone.transform.position; var back = Flat(p0 - sp); back = back.sqrMagnitude > 1e-3f ? back.normalized : Vector3.back;
                var eye = sp + back * 4f; eye.y = O.Valley.Ground.SurfaceHeight(eye.x, eye.z) + 1.6f;
                Shot("03_bank_stones", eye, sp, $"seed {seed}: the nearest bank stones, {sd2:0} m from home");
                // up the valley from the stones: the bearing whose ground 400 m out stands highest
                float bestH = float.MinValue; Vector3 upV = Vector3.forward;
                for (int k = 0; k < 24; k++) { var d = Quaternion.Euler(0f, k * 15f, 0f) * Vector3.forward; var q = sp + d * 400f; float hq = O.Valley.Ground.SurfaceHeight(q.x, q.z); if (hq > bestH) { bestH = hq; upV = d; } }
                var eye2 = sp - upV * 2f; eye2.y = O.Valley.Ground.SurfaceHeight(eye2.x, eye2.z) + 1.7f;
                Shot("03b_stones_up_valley", eye2, eye2 + upV * 100f + Vector3.up * 12f, $"seed {seed}: from the stones up the valley (far land snow)");
                // haze cap by eye (Lead 12-17): the same view with the far land's fog cap at these shares
                if (System.Environment.GetCommandLineArgs().Contains("-hazeTry"))
                    foreach (float hz in new[] { 0.9f, 0.93f, 0.95f, 0.97f })
                    {
                        foreach (var fr in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None).Where(r => r.transform.parent && r.transform.parent.name == "Far land"))
                        { var pb = new MaterialPropertyBlock(); fr.GetPropertyBlock(pb); pb.SetFloat("_FogMax", hz); fr.SetPropertyBlock(pb); }
                        Shot($"03c_up_valley_haze_{hz * 100f:0}", eye2, eye2 + upV * 100f + Vector3.up * 12f, $"seed {seed}: far haze cap {hz:0.00}");
                    }
            }

            // 4. the cold works: 25 m from the fire the warmth falls
            var away = ns.Camp + ns.Upwind * 25f; away.y = O.Valley.Ground.SurfaceHeight(away.x, away.z); Face(away, ns.Camp);
            float w0 = cold.Warmth; yield return Seconds(10f);
            Check(cold.Warmth < w0 || cold.RateNow < 0f, $"cold away from the fire: warmth {w0:0.0} -> {cold.Warmth:0.0} in 10 s (felt {cold.FeltNow:0} C)");
            cold.Warmth = 100f;

            // 5. a night by the fire: the clock to dusk and on into the night, stand at the fire, frames watched
            var stand = ns.Camp - ns.Upwind * 1.6f; stand.y = O.Valley.Ground.SurfaceHeight(stand.x, stand.z); Face(stand, ns.Camp);
            // GATES-3 (the Lead 12-26): the same frames by day first, at the same place, so a slow PC is told from a slow night
            yield return Seconds(5f); yield return Frames45("day");
            O.Clock.Set(DayClock.DayS(O.Clock.S) + DayClock.NightS(O.Clock.S) * 0.4f); // the night's middle (the cycle starts at dawn: day, then night)
            Check(O.Clock.Night, $"the clock is in the night ({O.Clock.Face})");
            yield return Seconds(5f);
            float kwN = ns.CampKw(); yield return Frames45("night"); float worst = fWorst; int over = fOver, frames = fMs.Count;
            Check(over == 0, $"45 s of night at the fire: {over} of {frames} frames over 50 ms (worst {worst:0} ms)");
            Debug.Log($"LOOPA night: fire {kwN:0.0} -> {ns.CampKw():0.0} kW, warmth {cold.Warmth:0} (felt {cold.FeltNow:0} C), air {O.Clock.Air:0} C, run over {loop.RunOver}");
            Shot("04_night_at_fire", null, null, $"seed {seed}: night at {O.Clock.Face}, fire {ns.CampKw():0.0} kW, warmth {cold.Warmth:0}");
            yield return NightShake(ns, loop, rig, camp);
            Done();
        }

        static readonly List<float> fMs = new List<float>(); static float fWorst; static int fOver;
        static IEnumerator Frames45(string what)
        {
            fMs.Clear(); float until = Time.time + 45f; yield return null;
            while (Time.time < until) { fMs.Add(Time.unscaledDeltaTime * 1000f); yield return null; }
            fWorst = fMs.Max(); fOver = fMs.Count(x => x > 50f); var s = fMs.OrderBy(x => x).ToList();
            Debug.Log($"LOOPA frames by {what} at the fire ({O.Clock.Face}, night {O.Clock.Night}): {s.Count} in 45 s, middle {s[s.Count / 2]:0.0} ms, p95 {s[(int)(s.Count * 0.95f)]:0.0}, worst {fWorst:0}, over 50 ms {fOver}");
        }

        // ---------------- the play beat ----------------
        static void Frame()
        {
            if (!recording) return;
            var cam = O.Valley.Camera.Cam; const int Wd = 1280, Ht = 720;
            var rt = RenderTexture.GetTemporary(Wd, Ht, 24); var old = cam.targetTexture; cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
            var tex = new Texture2D(Wd, Ht, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, Wd, Ht), 0, 0); tex.Apply();
            RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt);
            File.WriteAllBytes(outDir + $"clip/f{frameN++:00000}.jpg", tex.EncodeToJPG(88)); Object.DestroyImmediate(tex);
        }
        static IEnumerator Rec(float s) { float until = Time.time + s; while (Time.time < until) { Frame(); yield return null; } }
        // GATES-3 (the Lead 12-26): the camp's rock bank stands round the fire, and a straight walk ran against it until its time was
        // out. A walk that meets the bank goes round it: the shortest way over a 0.25 m grid that keeps 0.55 m off its walls. A place
        // inside the bank's keep-out: the nearest free cell to it. No bank in the way: the straight line, as before.
        static List<Vector3> RoundTheBank(Vector3 from, Vector3 to)
        {
            var one = new List<Vector3> { to }; const float cell = 0.25f, off = 0.55f;
            var walls = Object.FindObjectsByType<BoxCollider>(FindObjectsInactive.Exclude).Where(b => b.name.StartsWith("bank wall") && b.enabled).ToArray();
            if (walls.Length == 0) return one;
            bool Shut(float x, float z) { foreach (var b in walls) { var q = new Vector3(x, b.bounds.center.y, z); if (Flat(b.ClosestPoint(q) - q).magnitude < off) return true; } return false; }
            bool Clear(Vector3 a, Vector3 b) { int n = Mathf.CeilToInt(Flat(b - a).magnitude / 0.1f); for (int k = 0; k <= n; k++) { var q = Vector3.Lerp(a, b, k / (float)Mathf.Max(1, n)); if (Shut(q.x, q.z)) return false; } return true; }
            if (Clear(from, to)) return one;
            var box = walls[0].bounds; foreach (var b in walls) box.Encapsulate(b.bounds);
            float x0 = Mathf.Min(box.min.x, from.x, to.x) - 2f, z0 = Mathf.Min(box.min.z, from.z, to.z) - 2f; int nx = Mathf.CeilToInt((Mathf.Max(box.max.x, from.x, to.x) + 2f - x0) / cell), nz = Mathf.CeilToInt((Mathf.Max(box.max.z, from.z, to.z) + 2f - z0) / cell);
            if (nx * nz > 250000) return one;
            var shut = new bool[nx * nz]; for (int z = 0; z < nz; z++) for (int x = 0; x < nx; x++) { float px = x0 + x * cell, pz = z0 + z * cell; if (px > box.min.x - 1f && px < box.max.x + 1f && pz > box.min.z - 1f && pz < box.max.z + 1f) shut[z * nx + x] = Shut(px, pz); }
            Vector3 At(int c) => new Vector3(x0 + c % nx * cell, 0f, z0 + c / nx * cell);
            int Free(Vector3 p) { int best = -1; float bd = 1e9f; for (int c = 0; c < shut.Length; c++) { if (shut[c]) continue; float d = Flat(At(c) - p).sqrMagnitude; if (d < bd) { bd = d; best = c; } } return best; }
            int s = Free(from), g = Free(to); if (s < 0 || g < 0) return one;
            var dist = new float[nx * nz]; var prev = new int[nx * nz]; for (int c = 0; c < dist.Length; c++) { dist[c] = 1e9f; prev[c] = -1; }
            var open = new SortedSet<(float, int)>(); dist[s] = 0f; open.Add((0f, s));
            while (open.Count > 0)
            {
                var (d, c) = open.Min; open.Remove(open.Min); if (c == g) break; int cx = c % nx, cz = c / nx;
                for (int dz = -1; dz <= 1; dz++) for (int dx = -1; dx <= 1; dx++)
                {
                    int x = cx + dx, z = cz + dz; if ((dx == 0 && dz == 0) || x < 0 || z < 0 || x >= nx || z >= nz) continue; int m = z * nx + x; if (shut[m]) continue;
                    float nd = d + (dx != 0 && dz != 0 ? 1.4142f : 1f) * cell; if (nd >= dist[m] - 1e-5f) continue;
                    open.Remove((dist[m], m)); dist[m] = nd; prev[m] = c; open.Add((nd, m));
                }
            }
            if (dist[g] > 1e8f) { Debug.Log("LOOPA walk: no way round the bank; the straight line"); return one; }
            var way = new List<Vector3>(); for (int c = g; c >= 0; c = prev[c]) way.Add(At(c)); way.Reverse(); if (!Shut(to.x, to.z)) way.Add(to);
            var pts = new List<Vector3>(); int i = 0; while (i < way.Count - 1) { int j = way.Count - 1; while (j > i + 1 && !Clear(way[i], way[j])) j--; pts.Add(way[j]); i = j; } // only the corners
            if (pts.Count == 0) return one;
            Debug.Log($"LOOPA walk round the bank: {Flat(to - from).magnitude:0.0} m straight, {dist[g]:0.0} m round, {pts.Count} legs{(Shut(to.x, to.z) ? $"; the place itself is {Flat(pts[pts.Count - 1] - to).magnitude:0.0} m inside the bank's keep-out" : "")}");
            return pts;
        }
        static IEnumerator Walk(Vector3 to, string name, float maxS = 90f)
        {
            var way = RoundTheBank(O.Valley.Player.transform.position, to); int leg = 0; to = way[0];
            var d = Flat(to - O.Valley.Player.transform.position); if (d.sqrMagnitude > 0.01f) O.Valley.Camera.Yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
            // the walker's own stick, as MoveRig's autopilot does it (its Drive still reads the old valley field, null on the One host)
            var w = O.Valley.Player; var inp = Object.FindAnyObjectByType<GE.Survival.Core.WalkerInput>(); if (inp) inp.enabled = false; float t0 = Time.time;
            while (Time.time - t0 < maxS)
            {
                var v = Flat(to - w.transform.position);
                if (leg < way.Count - 1 ? v.magnitude < 0.25f : v.magnitude < 0.8f) { if (leg == way.Count - 1) break; to = way[++leg]; continue; }
                float yaw = Mathf.Atan2(v.x, v.z) * Mathf.Rad2Deg; w.Yaw = yaw; w.Move = new Vector2(0f, 1f); w.Sprint = false;
                if (v.sqrMagnitude > 1f) O.Valley.Camera.Yaw = Mathf.MoveTowardsAngle(O.Valley.Camera.Yaw, yaw, 90f * Time.deltaTime);
                Frame(); yield return null;
            }
            w.Move = Vector2.zero; if (inp) inp.enabled = true; Frame(); yield return null;
            float left = Flat(to - w.transform.position).magnitude; if (leg < way.Count - 1 || left >= 0.8f) Check(false, $"walk STUCK '{name}' {maxS:0} s: {left:0.0} m short of leg {leg + 1} of {way.Count}");
        }
        // turn the view (mouse) onto `at`: yaw at once, pitch swept down until `hit` says the crosshair is on it
        static IEnumerator LookAt(Vector3 at, System.Func<bool> hit)
        {
            var fc = O.Valley.Camera; var d = Flat(at - O.Valley.Player.transform.position); float yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
            for (int k = 0; k < 20; k++) { fc.Yaw = Mathf.MoveTowardsAngle(fc.Yaw, yaw, 12f); Frame(); yield return null; }
            for (float p = Mathf.Max(5f, fc.Pitch); p <= 60f && !hit(); p += 1.5f) { fc.Pitch = p; Frame(); yield return null; yield return null; }
        }
        static IEnumerator Level() { var fc = O.Valley.Camera; while (Mathf.Abs(fc.Pitch - 15f) > 0.5f) { fc.Pitch = Mathf.MoveTowards(fc.Pitch, 15f, 40f * Time.deltaTime); Frame(); yield return null; } }
        static IEnumerator Play(NightScene ns, LoopRig loop, WoodFireRig rig, GE.Survival.Camp.CampRig camp)
        {
            if (clip) { Directory.CreateDirectory(outDir + "clip"); foreach (var f in Directory.GetFiles(outDir + "clip", "*.jpg")) File.Delete(f); Time.captureFramerate = 30; recording = true; }
            var cold = C;
            yield return Rec(3f); // the start view as he gets it
            // the nearest burnt tree: walk up, hold the strike (the gate holds the button; the rig's own aim picks the tree)
            WoodAxe.Standing bt = null; foreach (var b in camp.Burnt) if (bt == null || Flat(b.At - ns.Camp).magnitude < Flat(bt.At - ns.Camp).magnitude) bt = b;
            var toward = Flat(bt.At - ns.Camp).normalized; float barkR = bt.ButtCm * 0.005f;
            var stand = bt.At - toward * (0.9f + barkR); stand.y = O.Valley.Ground.SurfaceHeight(stand.x, stand.z);
            yield return Walk(stand, "to the burnt tree");
            Debug.Log($"LOOPA play: at the burnt tree, {Flat(bt.At - O.Valley.Player.transform.position).magnitude - barkR:0.00} m from the bark");
            yield return LookAt(bt.At, () => true); O.Valley.Camera.Pitch = 12f;
            int maxId = 0; foreach (var p in rig.W.Pieces) maxId = Mathf.Max(maxId, p.Id);
            int felled0 = loop.BurntFelled; float t0 = Time.time; loop.GateHold = true;
            while (loop.BurntFelled == felled0 && Time.time - t0 < 90f) { Frame(); cold.Warmth = Mathf.Max(cold.Warmth, 60f); yield return null; }
            if (loop.BurntFelled == felled0) Debug.Log($"LOOPA play: no fell; working {(loop.Working != null ? "a tree" : "none")}, help \"{loop.HandHint}\"");
            loop.GateHold = false;
            Check(loop.BurntFelled > felled0, $"PLAY: a burnt tree of the camp broken by the held strike through the aim ({Time.time - t0:0} s, {loop.Strikes} strikes)");
            yield return Rec(3f);
            // pick the pieces up: crosshair on each, F (the arms)
            var bits = new List<WoodPiece>(); foreach (var p in rig.W.Pieces) if (p.Id > maxId && !p.Held && p.Kind != "twig" && rig.ArmOk(p)) bits.Add(p); // arm pieces only: F on a trunk drags it, and the next F lets it go
            int took = 0;
            foreach (var p in bits)
            {
                if (took >= 3) break;
                var near = p.Mid - Flat(p.Mid - O.Valley.Player.transform.position).normalized * 1.1f; near.y = O.Valley.Ground.SurfaceHeight(near.x, near.z);
                if (Flat(near - O.Valley.Player.transform.position).magnitude > 0.6f) yield return Walk(near, "to a piece", 15f);
                yield return LookAt(p.Mid, () => rig.Aimed == p);
                bool aimed = rig.Aimed == p, tapped = aimed && rig.FTap(); if (tapped) took++;
                Debug.Log($"LOOPA pick: #{p.Id} {p.Kind} {p.Cm:0.0} cm x {p.Len:0.00} m, {p.Kg:0.00} kg, {Flat(p.Mid - O.Valley.Player.transform.position).magnitude:0.0} m from him: aimed {aimed}, F took {tapped}, arms {rig.Hands.Count} ({rig.Hands.Sum(h => h.Kg):0.0} kg), aimed at {(rig.Aimed != null ? "#" + rig.Aimed.Id : "none")}");
                yield return Rec(0.6f); yield return Level();
            }
            Check(took > 0, $"PLAY: {took} of {bits.Count} broken pieces taken into the arms by crosshair + F");
            // back to the fire, crosshair on it, hold Q: the armful laid on the fire
            var atFire = ns.Camp + toward * 1.6f; atFire.y = O.Valley.Ground.SurfaceHeight(atFire.x, atFire.z);
            yield return Walk(atFire, "back to the fire");
            float kw0 = ns.CampKw(); int laid = 0;
            // the rig's own test for Q held (FireNearAim): a burning group's middle within feedReachM of the crosshair's point
            float FireOff() { float bd = 99f; foreach (var g in rig.W.Groups) { if (g.Held || g.Kw <= 0f) continue; bd = Mathf.Min(bd, Flat(rig.AimPoint - g.At).magnitude); } return bd; }
            yield return LookAt(ns.Camp, () => FireOff() < ArmfulSettings.Live.feedReachM * 0.5f);
            { int ng = 0; foreach (var g in rig.W.Groups) if (!g.Held && g.Kw > 0f) ng++;
              Debug.Log($"LOOPA feed: before Q the crosshair point is {FireOff():0.00} m from the nearest burning group's middle (Q feeds within {ArmfulSettings.Live.feedReachM:0.0} m; {ng} burning groups; pitch {O.Valley.Camera.Pitch:0}), {Flat(rig.AimPoint - ns.Camp).magnitude:0.00} m from the fire centre"); }
            { // the fire's own state and its spot (Lead 12-17: seed 3's weak feed)
              int n = 0, hot = 0; float kg = 0f; foreach (var q in rig.W.Pieces) { if (q.Held || Flat(q.Mid - ns.Camp).magnitude > 1.0f) continue; n++; kg += q.Kg; if (q.AnyHot) hot++; }
              var gd = O.Valley.Ground; float e = 1f, sx = gd.SurfaceHeight(ns.Camp.x + e, ns.Camp.z) - gd.SurfaceHeight(ns.Camp.x - e, ns.Camp.z), sz = gd.SurfaceHeight(ns.Camp.x, ns.Camp.z + e) - gd.SurfaceHeight(ns.Camp.x, ns.Camp.z - e);
              float slope = Mathf.Atan(Mathf.Sqrt(sx * sx + sz * sz) / (2f * e)) * Mathf.Rad2Deg; var wt = rig.WindToward; var fwd = Flat(rig.AimPoint - ns.Camp);
              Debug.Log($"LOOPA feed: fire at feeding: {n} pieces within 1 m ({hot} hot), {kg:0.00} kg; slope {slope:0} deg, snow {gd.SnowDepth(ns.Camp.x, ns.Camp.z) * 100f:0} cm; wind toward ({wt.x:0.00},{wt.y:0.00}) {rig.W.WindNow:0.0} m/s, the lay point is {(fwd.sqrMagnitude > 0.0001f ? Vector2.SignedAngle(wt, new Vector2(fwd.x, fwd.z)) : 0f):0} deg off downwind of the centre ({fwd.magnitude:0.00} m)"); }
            var held = new List<WoodPiece>(rig.Hands);
            if (rig.Hands.Count > 0) laid = rig.QAll();
            // FEED-LOG (Lead 12-17): numbers only. Where each piece landed against the bed, when (if) it caught, kW over 60 s, wind
            float tl = Time.time; var caught = new Dictionary<WoodPiece, float>(); var marks = new[] { 0f, 5f, 10f, 20f, 30f, 60f }; int mi = 0; var kws = new List<string>();
            foreach (var p in held)
            {
                float toBed = Flat(p.Mid - ns.Camp).magnitude, toHot = 99f;
                foreach (var q in rig.W.Pieces) if (q != p && !held.Contains(q) && q.AnyHot) toHot = Mathf.Min(toHot, Flat(q.Mid - p.Mid).magnitude);
                Debug.Log($"LOOPA feed: piece #{p.Id} {p.Kind} {p.Cm:0.0} cm x {p.Len:0.00} m, {p.Kg:0.00} kg, wet {p.Wet:0.00}: mid {toBed:0.00} m from the fire centre, {toHot:0.00} m from the nearest hot piece, {p.Mid.y - O.Valley.Ground.SurfaceHeight(p.Mid.x, p.Mid.z):0.00} m over the ground, hot at laying {p.AnyHot}");
            }
            float peak = kw0;
            while (mi < marks.Length)
            {
                float el = Time.time - tl; peak = Mathf.Max(peak, ns.CampKw());
                foreach (var p in held) if (!caught.ContainsKey(p) && p.AnyHot) caught[p] = el;
                if (el >= marks[mi]) { kws.Add($"{marks[mi]:0}s {ns.CampKw():0.0}"); mi++; }
                if (el > 1f && el < 2.5f) yield return Level(); else { Frame(); yield return null; }
            }
            Debug.Log($"LOOPA feed: kW {string.Join(", ", kws)} (before {kw0:0.0}); wind at the fire {rig.W.WindNow:0.0} m/s; caught: {string.Join(", ", held.Select(p => $"#{p.Id} " + (caught.TryGetValue(p, out var c) ? $"{c:0.0} s" : "no")))}");
            Check(laid > 0 && peak > kw0 + 0.5f, $"PLAY: crosshair on the fire, Q held: {laid} pieces laid on it, the fire {kw0:0.0} -> peak {peak:0.0} kW in 60 s");
            // the stones and back
            ItemThing st = null; foreach (var s in camp.Stones) if (s && (st == null || Flat(s.transform.position - ns.Camp).magnitude < Flat(st.transform.position - ns.Camp).magnitude)) st = s;
            if (st)
            {
                var sp = st.transform.position; var by = sp + Flat(ns.Camp - sp).normalized * 1.5f; by.y = O.Valley.Ground.SurfaceHeight(by.x, by.z);
                float w0 = Time.time; yield return Walk(by, "to the stones", 120f);
                yield return LookAt(sp, () => O.Valley.Camera.Pitch >= 30f); yield return Rec(2f); yield return Level();
                bool there = Flat(O.Valley.Player.transform.position - sp).magnitude < 3f;
                yield return Walk(atFire, "back to the fire", 120f); yield return LookAt(ns.Camp, () => true); yield return Rec(3f);
                Check(there && Flat(O.Valley.Player.transform.position - ns.Camp).magnitude < 4f, $"PLAY: walked to the stones ({Flat(sp - ns.Camp).magnitude:0} m from the fire) and back in {Time.time - w0:0} s");
            }
            if (clip) { recording = false; Time.captureFramerate = 0; Debug.Log($"LOOPA clip: {frameN} frames at 30 fps into {outDir}clip/"); }
            cold.Warmth = 100f;
        }

        // REAL-INPUT (Lead 12-17, the director's play): the keys and the mouse as he presses them, queued into the Input System's own
        // keyboard and mouse: B opens the pack, a left click on the BENCH row, F sets the ghost; a stick in the hand, Q sets it
        // down, G throws one: where each comes to rest against the snow top
        static Keyboard kb; static Mouse ms;
        static IEnumerator Frames(int n) { int f = Time.frameCount + n; while (Time.frameCount < f) yield return null; }
        static IEnumerator Press(Key k, int frames = 3)
        {
            var s = new KeyboardState(); s.Set(k, true); InputSystem.QueueStateEvent(kb, s); yield return Frames(frames);
            InputSystem.QueueStateEvent(kb, new KeyboardState()); yield return Frames(3);
        }
        static IEnumerator Click(Vector2 at)
        {
            InputSystem.QueueStateEvent(ms, new MouseState { position = at }); yield return Frames(2);
            InputSystem.QueueStateEvent(ms, new MouseState { position = at }.WithButton(MouseButton.Left, true)); yield return Frames(2);
            InputSystem.QueueStateEvent(ms, new MouseState { position = at }); yield return Frames(3);
        }
        // CATCH-3 (Lead 12-17: the lying tree must catch dependably, the game's first act): from three bearings, by the keys (F on an end,
        // the walk dragging it, Q to let go, F on the far end, the walk pushing it in, Q: since F-TAKE-ONLY only Q lets go), a tree as the camp lays it goes into the dying
        // fire as the camp lays it again (the wood near the mark cleared, the dying fire laid anew, no feeding): it catches each time
        static void AimAt(Vector3 at)
        {
            var cam = O.Valley.Camera; var c = cam.transform.position; var d = at - c; var fl = Flat(d);
            cam.Yaw = Mathf.Atan2(fl.x, fl.z) * Mathf.Rad2Deg; cam.Pitch = Mathf.Atan2(-d.y, Mathf.Max(0.05f, fl.magnitude)) * Mathf.Rad2Deg;
        }
        // the last steps up to a point, straight at it, until he stands within `m` of it (flat): Walk stops up to 0.8 m short
        static IEnumerator StepTo(System.Func<Vector3> at, float m, float maxS = 4f)
        {
            var w = O.Valley.Player; var inp = Object.FindAnyObjectByType<GE.Survival.Core.WalkerInput>(); if (inp) inp.enabled = false; float t0 = Time.time;
            while (Time.time - t0 < maxS)
            {
                var v = Flat(at() - w.transform.position); if (v.magnitude <= m) break;
                w.Yaw = Mathf.Atan2(v.x, v.z) * Mathf.Rad2Deg; w.Move = new Vector2(0f, 1f); w.Sprint = false; Frame(); yield return null;
            }
            w.Move = Vector2.zero; if (inp) inp.enabled = true; yield return Frames(3);
        }
        // GATES-3 (Coder 2's find, PIT-DROP-1; the Lead 12-26): F takes an end within 0.95 m of the body (takeReachM). He stopped 0.8 m short of a
        // point beyond the end, 0.8 to 1.8 m from it, and crept to the edge of the reach over the seven tries. Now he steps up to 0.7 m first,
        // and once more (0.55 m) if F is refused. What still refuses him, seen in the runs: a cobble by the end that F takes first.
        static IEnumerator TakeEndOf(WoodFireRig rig, WoodPiece p, bool endA, float back)
        {
            foreach (float ang in new[] { 0f, 30f, -30f, 60f, -60f, 90f, -90f })
            {
                Vector3 end = endA ? p.A : p.B, other = endA ? p.B : p.A; var out1 = Flat(end - other).normalized;
                var at = end + Quaternion.Euler(0f, ang, 0f) * out1 * (back + 0.8f); at.y = O.Valley.Ground.SurfaceHeight(at.x, at.z); // Walk stops 0.8 m short
                yield return Walk(at, "to an end", 40f);
                for (int go = 0; go < 2; go++)
                {
                yield return StepTo(() => endA ? p.A : p.B, go == 0 ? 0.7f : 0.55f); end = endA ? p.A : p.B;
                for (int k = 0; k < 6; k++) { AimAt(end - out1 * 0.25f + Vector3.up * 0.05f); yield return Frames(2); }
                Debug.Log($"LOOPA catch take [{ang:0}]{(go == 1 ? " again" : "")}: body {Flat(O.Valley.Player.transform.position - end).magnitude:0.00} m from the end, aimed {(rig.Aimed != null ? rig.Aimed.Name + (rig.Aimed == p ? " (it)" : "") : "nothing")}, hands {rig.Hands.Count}, dragged {(rig.Dragged != null ? rig.Dragged.Name : "-")}");
                if (rig.Aimed != p) break; // (not on it from here: the next side)
                int refused = rig.OutOfReach; yield return Press(Key.F, 1); yield return Frames(4); // one frame: on slow frames three are a hold (gather), not a tap
                if (rig.Dragged == p) yield break;
                Debug.Log($"LOOPA catch take [{ang:0}]: F did not take it{(rig.OutOfReach > refused ? ", out of reach" : "")}, body {Flat(O.Valley.Player.transform.position - end).magnitude:0.00} m from the end");
                if (rig.Dragged != null || rig.Hands.Count > 0) { yield return Press(Key.Q); yield return Frames(4); }
                }
            }
        }
        const int CatchFeed = 4; // CATCH-4 sweep 12-17: 0-3 sticks never light the stem; 4 light it from 2 of 3 bearings (the upwind one not)
        static IEnumerator LyingCatch(NightScene ns, WoodFireRig rig, GE.Survival.Camp.CampRig camp)
        {
            var src = camp.Lying; float cm = src != null ? src.Cm : 10f, len = src != null ? src.Len : 4f; var gd = O.Valley.Ground;
            var dying = typeof(NightScene).GetMethod("DyingFire", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var c = ns.Camp; int caught = 0, tries = 0;
            var cb = rig.GetComponent<ColdBody>(); bool hold0 = cb && cb.Hold; if (cb) { cb.Warmth = 100f; cb.Hold = true; } // the trials test the fire, not the cold (the long gate froze him once)
            { var pp = O.Valley.Player.transform.position; var eye = pp + Flat(pp - c).normalized * 2.6f + Vector3.up * 1.6f; Shot("01p_plain_body", eye, pp + Vector3.up * 0.9f, "PLAIN-BODY: the player's body by the fire (its grey 0.8, matte: the Lead's pick)");
              // the same at a lighter grey (0.8), for the Lead to compare: instance materials, put back after
              Transform bd = null; foreach (Transform ch in O.Valley.Player.transform) if (ch.name.StartsWith("Body: ") && ch.gameObject.activeInHierarchy) bd = ch;
              var rs = bd ? bd.GetComponentsInChildren<Renderer>() : new Renderer[0]; var keep = new Material[rs.Length][];
              for (int i = 0; i < rs.Length; i++) { keep[i] = rs[i].sharedMaterials; var ms = rs[i].materials; foreach (var mm in ms) if (mm.HasProperty("_BaseColor") && mm.name.StartsWith("Mannequin")) mm.SetColor("_BaseColor", new Color(0.8f, 0.8f, 0.8f)); }
              Shot("01q_plain_body_light", eye, pp + Vector3.up * 0.9f, "PLAIN-BODY at grey 0.8 (compare)");
              for (int i = 0; i < rs.Length; i++) rs[i].sharedMaterials = keep[i]; }
            // CATCH (director 12-17): the weak start fire alone does not light the thin stem: that is right. Logged once (the stem laid
            // as the pit pull leaves it, no walk): expected "does not catch"
            {
                rig.W.Pieces.RemoveAll(q => !q.Held && !q.Carried && Flat(q.Mid - c).magnitude < 3f + q.Len * 0.5f);
                dying?.Invoke(ns, null); yield return Seconds(60f); float kw = ns.CampKw();
                var u0 = camp.LandDir; u0.y = 0f; u0.Normalize(); var pr = rig.W.Pits.Near(new Vector2(c.x, c.z)); float r0 = pr != null ? pr.R : 0.6f;
                var i0 = c + u0 * (r0 + 0.25f); var o0 = i0 + u0 * len; i0.y = gd.SurfaceHeight(i0.x, i0.z); o0.y = gd.SurfaceHeight(o0.x, o0.z);
                var tz = rig.W.MakeOf("trunk", cm, len, rig.startWet, i0, o0); rig.W.Pieces.Add(tz); rig.PlaceAt(tz, (i0 + o0) * 0.5f, u0);
                typeof(WoodFireRig).GetMethod("PitPull", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.Invoke(rig, new object[] { tz });
                float tl = Time.time; bool lit0 = false; while (Time.time - tl < 120f && !lit0) { foreach (var sg in tz.S) if (sg.S == SegState.Burning) lit0 = true; yield return null; }
                Debug.Log($"LOOPA catch, no sticks fed: {(lit0 ? $"CATCHES in {Time.time - tl:0} s (not expected)" : "does not catch in 120 s (expected: feed it sticks first)")}; {kw:0.0} kW at the push");
            }
            for (int k = 0; k < 6 && (rig.Hands.Count > 0 || rig.Dragged != null); k++) { yield return Press(Key.Q); yield return Frames(4); }
            foreach (float off in new[] { 0f, 110f, -110f })
            {
                // the bearing: off the land side, nudged till the tree's place is dry and walkable
                Vector3 u = Vector3.zero, m = Vector3.zero; bool found = false;
                for (int n = 0; n < 8 && !found; n++) { u = Quaternion.Euler(0f, off + (n % 2 == 0 ? 1 : -1) * 15f * ((n + 1) / 2), 0f) * camp.LandDir; m = c + u * 6f; m.y = gd.SurfaceHeight(m.x, m.z); found = camp.Reachable(m, 1.5f); }
                if (!found) { Debug.Log($"LOOPA catch [{off:0}]: no dry walkable place"); continue; }
                tries++;
                // the camp as at the wake: no wood within 3 m of the mark, the dying fire laid anew
                rig.W.Pieces.RemoveAll(q => !q.Held && !q.Carried && Flat(q.Mid - c).magnitude < 3f + q.Len * 0.5f);
                dying?.Invoke(ns, null); yield return Seconds(1f);
                // fed first (director 12-17): CatchFeed sticks laid across the embers, each turned from the last
                { var sd = Vector3.Cross(Vector3.up, camp.LandDir).normalized;
                  for (int k = 0; k < CatchFeed; k++) { var d = Quaternion.Euler(0f, 50f * k, 0f) * sd; var at = c + Vector3.up * (0.06f + 0.03f * k); var sk = rig.W.MakeOf("stick", 2f, 0.7f, rig.startWet, at - d * 0.35f, at + d * 0.35f); rig.W.Pieces.Add(sk); rig.PlaceAt(sk, at, d); } }
                var across = Vector3.Cross(Vector3.up, u).normalized; var tree = rig.W.MakeOf("trunk", cm, len, rig.startWet, m - across * len * 0.5f, m + across * len * 0.5f);
                rig.W.Pieces.Add(tree); rig.PlaceAt(tree, m, across); yield return Seconds(1f);
                string hot = ""; foreach (var q in rig.W.Pieces) foreach (var sg in q.S) if (sg.S == SegState.Burning || sg.S == SegState.Ember) { hot += $"{q.Name} {sg.S.ToString()[0]} {Flat(sg.At - c).magnitude:0.00} m dy {sg.At.y - gd.SurfaceHeight(c.x, c.z):+0.00;-0.00}; "; }
                var pit = rig.W.Pits.Near(new Vector2(c.x, c.z));
                Debug.Log($"LOOPA catch [{off:0}]: tree {cm:0} cm x {len:0.0} m at {Flat(m - c).magnitude:0.0} m, bearing {Mathf.Atan2(u.x, u.z) * Mathf.Rad2Deg:0}; pit r {(pit != null ? pit.R : 0f):0.00}; camp {ns.CampKw():0.00} kW; hot wood: {hot}");
                // F on its near end, the walk home drags it (it trails), Q lets go
                bool aNear = Flat(tree.A - c).magnitude < Flat(tree.B - c).magnitude;
                yield return TakeEndOf(rig, tree, aNear, 0.8f);
                if (rig.Dragged != tree) { Check(false, $"CATCH [{off:0}]: F on the tree's end takes it to drag"); continue; }
                var home = c + u * 1.8f; home.y = gd.SurfaceHeight(home.x, home.z); yield return Walk(home, "drag home", 60f);
                yield return Press(Key.Q); yield return Frames(4);
                // F on its far end, walk it in along its line, the inner end into the pit; Q lets go
                bool aFar = Flat(tree.A - c).magnitude > Flat(tree.B - c).magnitude;
                yield return TakeEndOf(rig, tree, aFar, 0.75f);
                if (rig.Dragged != tree) { Check(false, $"CATCH [{off:0}]: F on the far end takes it to push"); continue; }
                float Inner() => Mathf.Min(Flat(tree.A - c).magnitude, Flat(tree.B - c).magnitude);
                {   // swing it to point at the mark (sideways about its end on the ground), then walk in along it
                    bool aIn = Flat(tree.A - c).magnitude < Flat(tree.B - c).magnitude; var inner = Flat(aIn ? tree.A : tree.B); var grip = Flat(aIn ? tree.B : tree.A);
                    var radial = (inner - Flat(c)).sqrMagnitude > 0.01f ? (inner - Flat(c)).normalized : (grip - inner).normalized;
                    var swing = inner + radial * (Flat(grip - inner).magnitude + Flat(grip - O.Valley.Player.transform.position).magnitude); swing.y = gd.SurfaceHeight(swing.x, swing.z);
                    yield return Walk(swing, "swing it", 20f);
                    // walk in along its line (the walker's stick, as Walk does) till the inner end is in the pit or the body at its edge
                    var w = O.Valley.Player; var inp = Object.FindAnyObjectByType<GE.Survival.Core.WalkerInput>(); if (inp) inp.enabled = false; float tp = Time.time;
                    var pitR = rig.W.Pits.Near(new Vector2(c.x, c.z)); float stopIn = pitR != null ? Mathf.Max(0.25f, pitR.R * 0.6f) : 0.3f;
                    // steered as a player does: toward where the held end must be for the inner end to sit on the mark (the stem's line
                    // now, from the mark back), so a sideways step swings it onto the mark as it goes in
                    while (Time.time - tp < 25f && Inner() > stopIn && rig.Dragged == tree)
                    {
                        bool ai = Flat(tree.A - c).magnitude < Flat(tree.B - c).magnitude; var inE = Flat(ai ? tree.A : tree.B); var grE = Flat(ai ? tree.B : tree.A);
                        var want = Flat(c) + (grE - inE).normalized * Flat(grE - inE).magnitude + (Flat(w.transform.position) - grE);
                        var v = want - Flat(w.transform.position); if (v.magnitude < 0.05f) v = Flat(c) - Flat(w.transform.position);
                        float yaw = Mathf.Atan2(v.x, v.z) * Mathf.Rad2Deg; w.Yaw = yaw; O.Valley.Camera.Yaw = yaw; w.Move = new Vector2(0f, Mathf.Clamp01(v.magnitude * 2f + 0.3f)); w.Sprint = false; Frame(); yield return null;
                    }
                    w.Move = Vector2.zero; if (inp) inp.enabled = true; yield return Frames(4);
                    Debug.Log($"LOOPA catch push: {Time.time - tp:0.0} s, inner end {Inner():0.00} m from the mark (stop at {stopIn:0.00}), body {Flat(w.transform.position - c).magnitude:0.00} m, still dragged {rig.Dragged == tree}");
                }
                float inner0 = Inner(), kwGo = ns.CampKw(); int pulls0 = rig.PitPulls;
                yield return Press(Key.Q); yield return Frames(6);
                float inner1 = Inner(), t0 = Time.time; bool burns = false;
                while (Time.time - t0 < 120f && !burns) { foreach (var sg in tree.S) if (sg.S == SegState.Burning) burns = true; yield return null; }
                int hi = 0; for (int q = 1; q < tree.S.Length; q++) if (tree.S[q].Heat > tree.S[hi].Heat) hi = q;
                if (burns) caught++;
                Check(burns, $"CATCH [{off:0}]: {CatchFeed} sticks fed first ({kwGo:0.0} kW at the let-go), dragged in and let go, it lights: {(burns ? $"flame {Time.time - t0:0} s after the let-go" : $"not in 120 s (hottest seg heat {tree.S[hi].Heat:0.00})")}; inner end {inner0:0.00} m from the mark at the let-go, {inner1:0.00} m after{(rig.PitPulls > pulls0 ? $" (slid {rig.PitPullLastM:0.00} m onto the hot wood)" : " (no slide)")}, camp {ns.CampKw():0.00} kW");
                for (int k = 0; k < 4 && (rig.Hands.Count > 0 || rig.Dragged != null); k++) { yield return Press(Key.Q); yield return Frames(4); }
            }
            if (cb) cb.Hold = hold0;
            Check(tries == 3 && caught == 3, $"CATCH: the lying tree catches {caught} / {tries} bearings (Lead: three of three)");
            Check(rig.GroovePresses > 0 && rig.GrooveDeepest >= 0.01f && rig.GrooveDeepest <= 0.05f, $"SNOW-MARK: the dragged thin tree ploughs a groove a few cm deep: {rig.GroovePresses} presses, deepest {rig.GrooveDeepest * 100f:0.0} cm ({rig.GrooveWhy})");
            Debug.Log($"LOOPA snow marks: dents {rig.Dents} (last {rig.DentLastM * 100f:0.0} cm), pit drops {rig.PitDrops}, pit pulls {rig.PitPulls}");
        }
        static IEnumerator RealInput(NightScene ns, WoodFireRig rig, GE.Survival.Camp.CampRig camp)
        {
            var inv = Object.FindAnyObjectByType<LoopInventory>(); var craft = Object.FindAnyObjectByType<LoopCraft>();
            if (!inv || !craft) { Check(false, "REAL: the inventory and the craft are on the fire rig"); yield break; }
            kb = Keyboard.current ?? InputSystem.AddDevice<Keyboard>(); ms = Mouse.current ?? InputSystem.AddDevice<Mouse>();
            InputSystem.EnableDevice(kb); InputSystem.EnableDevice(ms);
            var mine = Object.Instantiate(InputSystem.settings);
            mine.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            mine.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            InputSystem.settings = mine;
            var gd = O.Valley.Ground; var firm = gd as GE.Survival.Core.IFirmGround;
            var by = ns.Camp - ns.Upwind * 3f; by.y = gd.SurfaceHeight(by.x, by.z); yield return Walk(by, "to the bench spot", 30f);
            O.Valley.Camera.Yaw = Mathf.Atan2(-ns.Upwind.x, -ns.Upwind.z) * Mathf.Rad2Deg; O.Valley.Camera.Pitch = 15f; yield return Frames(5);
            // the bench: B, click BENCH, (a click on the world), F
            if (inv.PackShown) yield return Press(Key.Tab);
            yield return Press(Key.Tab); bool packOpen = inv.PackShown;
            var row = inv.ByHandRect(1); Vector2 at = row ? RectTransformUtility.WorldToScreenPoint(null, row.TransformPoint(row.rect.center)) : Vector2.zero;
            Debug.Log($"LOOPA real: B -> pack {(packOpen ? "open" : "SHUT")}, cursor {Cursor.lockState}; the BENCH row at ({at.x:0},{at.y:0}) of {Screen.width}x{Screen.height}");
            yield return Click(at); bool placing = craft.PlacingBench;
            Debug.Log($"LOOPA real: click on BENCH -> placing {placing}, pack {(inv.PackShown ? "open" : "shut")}, cursor {Cursor.lockState}, note \"{craft.Hint}\"");
            Check(packOpen && placing, "REAL: B opens the pack and a left click on the BENCH row starts the ghost");
            yield return Frames(10); float noteS = 0f; float tn = Time.time; while (Time.time - tn < 8f) { if (craft.Hint.Contains("left mouse or F")) noteS += Time.deltaTime; yield return null; }
            Check(craft.PlacingBench && noteS > 7.5f, $"REAL: the note \"{craft.Hint}\" on screen while the ghost is up ({noteS:0.0} of 8 s)");
            yield return Click(new Vector2(Screen.width * 0.5f, Screen.height * 0.5f)); bool setByClick = craft.TheBench != null && !craft.PlacingBench;
            Debug.Log($"LOOPA real: a left click on the world while placing -> set {setByClick} (the ghost {(craft.TheBench != null ? $"at {Flat(craft.TheBench.At - O.Valley.Player.transform.position).magnitude:0.0} m" : "none")})");
            Check(setByClick, "REAL: a left click on the world sets the bench ghost");
            var b = craft.TheBench; bool set = b != null && !craft.PlacingBench;
            float onGround = b != null ? b.At.y - gd.SurfaceHeight(b.At.x, b.At.z) : 99f;
            Check(set && Mathf.Abs(onGround) < 0.05f, $"REAL: the bench ghost set by {(setByClick ? "the click" : "F")} ({(b != null ? $"{Flat(b.At - O.Valley.Player.transform.position).magnitude:0.0} m ahead, {onGround * 100f:0} cm off the snow top" : "none")})");
            Shot("05_bench_ghost", null, null, $"seed {seed}: the bench ghost set by real input");
            // FEED-REAL (Lead 12-17): a stick into the hand, the crosshair on the fire, Q held by the keyboard: laid on it and the fire takes it
            {
                WoodPiece fs = null; var me0 = O.Valley.Player.transform.position;
                foreach (var p in rig.W.Pieces) if (!p.Held && !p.AnyHot && !p.AllAsh && rig.ArmOk(p) && p.Kind == "stick" && Flat(p.Mid - ns.Camp).magnitude > 2f && (fs == null || Flat(p.Mid - me0).magnitude < Flat(fs.Mid - me0).magnitude)) fs = p;
                if (fs == null || !rig.TakeIntoHand(fs)) Check(false, "REAL: a stick into the hand to feed the fire");
                else
                {
                    float Off() { float bd = 99f; foreach (var g in rig.W.Groups) { if (g.Held || g.Kw <= 0f) continue; bd = Mathf.Min(bd, Flat(rig.AimPoint - g.At).magnitude); } return bd; }
                    yield return LookAt(ns.Camp, () => Off() < ArmfulSettings.Live.feedReachM * 0.5f);
                    int fed0 = rig.Fed; float kwA = ns.CampKw(), pk = kwA;
                    var s = new KeyboardState(); s.Set(Key.Q, true); InputSystem.QueueStateEvent(kb, s); yield return Seconds(ArmfulSettings.Live.allHoldS + 0.4f);
                    InputSystem.QueueStateEvent(kb, new KeyboardState()); yield return Frames(3);
                    int fedN = rig.Fed - fed0; float tf = Time.time; while (Time.time - tf < 45f) { pk = Mathf.Max(pk, ns.CampKw()); Frame(); yield return null; }
                    Debug.Log($"LOOPA real feed: {fs.Kind} #{fs.Id} {fs.Cm:0.0} cm in the hand, crosshair {Off():0.00} m from the fire, Q held by the keyboard: fed {fedN}, held {fs.Held}, {Flat(fs.Mid - ns.Camp).magnitude:0.00} m from the fire centre, hot {fs.AnyHot}; fire {kwA:0.0} -> peak {pk:0.0} kW in 45 s");
                    Check(fedN > 0 && !fs.Held && fs.AnyHot, $"REAL: a stick laid on the fire by Q held on the keyboard, and it caught (fed {fedN}, hot {fs.AnyHot}, {kwA:0.0} -> {pk:0.0} kW)");
                    Shot("05b_real_feed", null, null, $"seed {seed}: a stick fed by Q held (real keys)");
                }
            }
            // a stick: into the hand, Q sets it down; another, G throws it. Rest against the snow top after 5 s
            var tried = new HashSet<WoodPiece>();
            foreach (var (key, what) in new[] { (Key.Q, "set down (Q)"), (Key.G, "thrown (G)") })
            {
                WoodPiece st = null; var me = O.Valley.Player.transform.position;
                foreach (var p in rig.W.Pieces) if (!tried.Contains(p) && !p.Held && !p.AnyHot && !p.AllAsh && p.Len < 1.2f && p.Kg < 1.5f && Flat(p.Mid - ns.Camp).magnitude > 2f && (st == null || Flat(p.Mid - me).magnitude < Flat(st.Mid - me).magnitude)) st = p;
                if (st == null) { Check(false, $"REAL: a stick to be {what}"); continue; } tried.Add(st);
                if (!rig.TakeIntoHand(st)) { Check(false, $"REAL: the {st.Kind} #{st.Id} into the hand"); continue; }
                yield return Frames(10); yield return Press(key, 2);
                float t0 = Time.time; while (Time.time - t0 < 5f) { Frame(); yield return null; }
                var m = st.Mid; float top = gd.SurfaceHeight(m.x, m.z), fm = firm != null ? firm.FirmHeight(m.x, m.z) : top, low = Mathf.Min(st.A.y, st.B.y) - st.R, high = Mathf.Max(st.A.y, st.B.y) + st.R;
                Debug.Log($"LOOPA real: {st.Kind} #{st.Id} {st.Cm:0.0} cm x {st.Len:0.00} m {what}: held {st.Held}, its bottom {(low - top) * 100f:0} cm and its top {(high - top) * 100f:0} cm against the snow top (snow {gd.SnowDepth(m.x, m.z) * 100f:0} cm, firm under it at {(fm - top) * 100f:0} cm)");
                // GATES-3 (the Lead 12-26): each end against the snow under that end (the start slopes: the low end was read against the
                // snow under the middle). Neither end over 3 cm under; and it lies on something: somewhere along it the snow is within 3 cm
                float Gap(float k) { var q = Vector3.Lerp(st.A, st.B, k); return q.y - st.R - gd.SurfaceHeight(q.x, q.z); }
                float ga = Gap(0f), gb = Gap(1f), near = 9f; for (int k = 0; k <= 16; k++) near = Mathf.Min(near, Gap(k / 16f));
                Check(!st.Held && Mathf.Min(ga, gb) >= -0.03f && near <= 0.03f, $"REAL: the {st.Kind} {what} rests on the snow: its ends {ga * 100f:0.0} and {gb * 100f:0.0} cm over the snow under them (-3 at least), the closest point along it {near * 100f:0.0} cm (3 at most)");
                var eye = m + Flat(me - m).normalized * 1.6f; eye.y = top + 1.1f; Shot(key == Key.Q ? "06_stick_set_down" : "07_stick_thrown", eye, m, $"seed {seed}: the {st.Kind} {what}, bottom {(low - top) * 100f:0} cm against the snow top");
            }
        }

        // PIT (Lead 12-17, A): the melt pit's floor: its snow by the grid, the cover and the colour the ground draws there, and
        // whether walking through it packs or brings snow back
        static IEnumerator PitProbe(NightScene ns, WoodFireRig rig)
        {
            var gd = (GE.Survival.Core.GroundData)O.Valley.Ground; var ch = T.Chunks; var look = ch ? ch.Look : null;
            var xz = new Vector2(ns.Camp.x, ns.Camp.z); var pit = rig.W.Pits.Near(xz);
            if (pit == null) { Debug.Log("LOOPA pit: no pit"); yield break; }
            { float tw = Time.time; while (pit.BurnS < 180f && Time.time - tw < 150f) { Frame(); yield return null; } } // Lead 12-17: the pit after 3 min
            string Cells(string tag)
            {
                int n = 0, snowy = 0; float most = 0f, loose = 0f, packed = 0f, cov = 0f; Color col = Color.black; float c = gd.Cell;
                // the grid's own nodes inside the pit's radius (the old walk sampled every 0.5 m from -R and took the nearest node: at the
                // edge that node can lie OUTSIDE the pit, born snow the pit never reached, read as a lump in its middle)
                int i0 = Mathf.FloorToInt((pit.At.x - pit.R - gd.Origin.x) / c), i1 = Mathf.CeilToInt((pit.At.x + pit.R - gd.Origin.x) / c);
                int j0 = Mathf.FloorToInt((pit.At.y - pit.R - gd.Origin.y) / c), j1 = Mathf.CeilToInt((pit.At.y + pit.R - gd.Origin.y) / c);
                string where = "";
                for (int j = j0; j <= j1; j++) for (int i = i0; i <= i1; i++)
                {
                    float ndx = gd.Origin.x + i * c - pit.At.x, ndz = gd.Origin.y + j * c - pit.At.y, nd = Mathf.Sqrt(ndx * ndx + ndz * ndz);
                    if (nd > pit.R) continue; n++;
                    float s = gd.SnowAt(i, j); if (s > 0.01f) { snowy++; where += $" {s * 100f:0}cm@{nd:0.00}m"; } most = Mathf.Max(most, s); loose += gd.LooseAt(i, j); packed += gd.PackedAt(i, j);
                    if (look != null) { cov += GE.Survival.Core.GroundChunks.CoverAt(gd, look, i, j); col += GE.Survival.Core.GroundChunks.GroundColourAt(gd, look, i, j); }
                }
                n = Mathf.Max(1, n);
                return $"{tag}: pit r {pit.R:0.00} m ({pit.Kw:0.0} kW, {pit.BurnS:0} s): {n} cells, {snowy} with snow over 1 cm (most {most * 100f:0.0} cm; mean loose {loose / n * 100f:0.0} cm, packed {packed / n * 100f:0.0} cm); snowy nodes:{where}; drawn cover {cov / n:0.00} (0 = bare ground look), bare colour ({col.r / n:0.00},{col.g / n:0.00},{col.b / n:0.00})";
            }
            Debug.Log("LOOPA pit " + Cells("before walking"));
            Check(Cells("").Contains(" 0 with snow over 1 cm"), "PIT: no snow left in the pit's middle");
            { // SOFT-RIM (Lead 12-17): out from the edge in 0.5 m steps along 16 bearings: the biggest step between neighbours against the snow outside
              float rimM = rig.W != null ? rig.W.Set.pitRimM : 0f, worst = 0f, outsum = 0f; int nb = 16;
              for (int bi = 0; bi < nb; bi++)
              {
                  var dir = new Vector2(Mathf.Cos(bi * Mathf.PI * 2f / nb), Mathf.Sin(bi * Mathf.PI * 2f / nb)); float prev = -1f;
                  for (float d = pit.R - 0.5f; d <= pit.R + rimM + 1.01f; d += 0.5f)
                  { var q = pit.At + dir * d; gd.Nearest(q.x, q.y, out int i, out int j); float s = gd.SnowAt(i, j); if (prev >= 0f) worst = Mathf.Max(worst, Mathf.Abs(s - prev)); prev = s; }
                  outsum += prev;
              }
              float outside = outsum / nb;
              Debug.Log($"LOOPA rim: pitRimM {rimM:0.0} m, snow outside {outside * 100f:0} cm, biggest step between 0.5 m neighbours {worst * 100f:0} cm ({(outside > 0.01f ? worst / outside * 100f : 0f):0} % of it)");
              Check(rimM <= 0f || outside < 0.03f || worst <= outside * 0.9f, /* GATES-3 (the Lead 12-26): 0.9; a 1 m slope on the 0.5 m grid gives 74-87 % by where the pit falls on it */ $"SOFT-RIM: no full-depth step at the pit edge: biggest {worst * 100f:0} cm of {outside * 100f:0} cm"); }
            { var pc = new Vector3(pit.At.x, 0f, pit.At.y); var pl = O.Valley.Player.transform.position; var aw = pc - new Vector3(pl.x, 0f, pl.z); aw = aw.sqrMagnitude > 0.01f ? aw.normalized : ns.Upwind; var e0 = pc + aw * (pit.R + 1.6f); e0.y = gd.SurfaceHeight(e0.x, e0.z) + 2.2f; // from the far side of the pit (the player not in front)
              Shot("08a_melt_pit_3min", e0, new Vector3(pit.At.x, gd.SurfaceHeight(pit.At.x, pit.At.y), pit.At.y), $"seed {seed}: the melt pit after {pit.BurnS:0} s at {pit.Kw:0.0} kW, r {pit.R:0.00} m");
              // PIT-LIGHT (Lead 12-17): the pit floor at noon and at a low sun (the clock put back after)
              float tWas = O.Clock.T, dayS = DayClock.DayS(O.Clock.S), bdWas = Shader.GetGlobalFloat("_GE_BareDay");
              foreach (var (nm, at) in new[] { ("08b_pit_noon", 0.5f), ("08c_pit_low_sun", 0.06f) })
              { O.Clock.Set(dayS * at); yield return Frames(4);
                Shot(nm, e0, new Vector3(pit.At.x, gd.SurfaceHeight(pit.At.x, pit.At.y), pit.At.y), $"seed {seed}: the pit floor, {nm.Substring(7)} (bare day share {Shader.GetGlobalFloat("_GE_BareDay"):0.00})"); }
              O.Clock.Set(tWas); yield return Frames(4);
              Debug.Log($"LOOPA PIT-LIGHT: the day lift on bare ground {bdWas:0.00} (Lead 12-17: Night1's soil is the target, 0 allowed)"); }
            { gd.Nearest(pit.At.x + pit.R + 1.5f, pit.At.y, out int i, out int j); Debug.Log($"LOOPA pit: outside it the snow {gd.SnowAt(i, j) * 100f:0} cm, cover {(look != null ? GE.Survival.Core.GroundChunks.CoverAt(gd, look, i, j) : -1f):0.00}, bare colour {(look != null ? GE.Survival.Core.GroundChunks.GroundColourAt(gd, look, i, j).ToString() : "-")}"); }
            var side = new Vector3(-ns.Upwind.z, 0f, ns.Upwind.x).normalized; var mid = new Vector3(pit.At.x, 0f, pit.At.y) + ns.Upwind * Mathf.Min(0.9f, pit.R * 0.6f);
            var a = mid - side * (pit.R + 1.2f); a.y = gd.SurfaceHeight(a.x, a.z); var b = mid + side * (pit.R + 1.2f); b.y = gd.SurfaceHeight(b.x, b.z);
            var snowRig = O.Snow; int fp0 = snowRig ? snowRig.Footprints : -1;
            yield return Walk(a, "to the pit's side", 30f); yield return Walk(b, "through the pit", 30f); yield return Walk(a, "back through the pit", 30f);
            Debug.Log($"LOOPA pit " + Cells("after walking through it twice") + $"; footprints pressed {(snowRig ? snowRig.Footprints - fp0 : -1)}");
            var eye = new Vector3(pit.At.x, 0f, pit.At.y) - ns.Upwind * (pit.R + 2.5f); eye.y = gd.SurfaceHeight(eye.x, eye.z) + 2.2f;
            Shot("08_melt_pit", eye, new Vector3(pit.At.x, gd.SurfaceHeight(pit.At.x, pit.At.y), pit.At.y), $"seed {seed}: the melt pit, r {pit.R:0.0} m");
        }
        // SHAKE (Lead 12-17, B): strikes on a burnt tree at night, the flashlight on and off: per frame, how far the camera, the
        // held lamp and the struck trunk move
        // LOOP-F in the new world (Lead 12-17): the body's swing (LoopSwing) for the fist and the axe, and Q putting a stone down on the
        // snow top, by real input. A held mouse needs the editor focused (LoopRig: Application.isFocused): the beat logs the frames it was
        // not, and only then holds the strike itself (Coder 2 saw one run where the held mouse was not counted for 120 s)
        static IEnumerator SwingAndStones(NightScene ns, LoopRig loop, WoodFireRig rig, GE.Survival.Camp.CampRig camp)
        {
            var sw = rig.GetComponent<LoopSwing>(); var inv = rig.GetComponent<LoopInventory>(); var craft = rig.GetComponent<LoopCraft>(); var axe = Object.FindAnyObjectByType<WoodAxe>();
            if (kb == null) kb = Keyboard.current ?? InputSystem.AddDevice<Keyboard>(); if (ms == null) ms = Mouse.current ?? InputSystem.AddDevice<Mouse>();
            Check(sw != null && inv != null && craft != null && axe != null, $"SWING: the swing, the pack, the bench and the trees are on the rig ({sw != null}/{inv != null}/{craft != null}/{axe != null})");
            if (sw == null || inv == null || craft == null || axe == null) yield break;
            var pl = O.Valley.Player.transform; var mid = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
            IEnumerator HoldMouse(float s, System.Func<bool> stop, System.Action<int, int> done)
            {
                float t0 = Time.time; int frames = 0, unfocused = 0;
                while (Time.time - t0 < s && !stop()) { InputSystem.QueueStateEvent(ms, new MouseState { position = mid }.WithButton(MouseButton.Left, true)); yield return null; frames++; if (!Application.isFocused) unfocused++; }
                InputSystem.QueueStateEvent(ms, new MouseState { position = mid }); yield return Frames(3); done(frames, unfocused);
            }
            void SwingCheck(int c0, bool isAxe, string what)
            {
                int n = 0, good = 0; string poses = "";
                for (int i = c0 + 1; i < sw.Contacts.Count; i++) // the first contact's window holds the walk up: left out
                {
                    var c = sw.Contacts[i]; if (c.Axe != isAxe) continue; n++;
                    // LOOP-G: at a standing tree the axe swings sideways (the torso wound to sideWind, across to -sideHit at the hit)
                    // AXE-MIX: on a body with the clips the pose is the moment of the clip that is shown, s: it must be the clip's hit
                    bool ok = isAxe && c.Clip ? Mathf.Abs(c.Pose - (c.Side ? sw.sideClip.z : sw.overClip.z)) < 0.02f && c.HandTravel >= 0.4f : isAxe ? (c.Side ? Mathf.Abs(c.Pose + sw.sideHit) < 3f && c.MaxPose >= sw.sideWind * 0.95f && c.HandTravel >= 0.4f
                                              : Mathf.Abs(c.Pose - sw.axeHit) < 3f && c.MaxPose >= sw.axeTop * 0.95f && c.HandTravel >= 0.4f)
                                    : c.Pose >= sw.fistOut * 0.97f && c.Pose >= c.MaxPose - 0.5f && c.HandTravel >= 0.25f;
                    if (ok) good++; if (n <= 4) poses += $" {(c.Side ? "side " : "")}{c.Pose:0}/{c.MaxPose:0}deg {c.HandTravel:0.00}m";
                }
                Check(n >= 2 && good == n, $"SWING {what}: {good} of {n} contacts at the {(isAxe ? $"hit pose (overhead {sw.axeHit:0} deg after the top {sw.axeTop:0}, or sideways -{sw.sideHit:0} deg after the wind {sw.sideWind:0})" : $"fist fully out ({sw.fistOut:0} deg)")}:{poses}");
            }

            // 1. the fist on the nearest standing burnt tree
            WoodAxe.Standing bt = null; foreach (var t in camp.Burnt) if (t != null && t.Go && !t.Falling && axe.Trees.Contains(t) && (bt == null || Flat(t.At - pl.position).magnitude < Flat(bt.At - pl.position).magnitude)) bt = t;
            if (bt == null) Check(false, "SWING fist: no standing burnt tree");
            else
            {
                var to = Flat(bt.At - pl.position).normalized; var stand = bt.At - to * (0.9f + bt.ButtCm * 0.005f); stand.y = O.Valley.Ground.SurfaceHeight(stand.x, stand.z);
                yield return Walk(stand, "to a burnt tree for the fist"); yield return LookAt(bt.At, () => true); O.Valley.Camera.Pitch = 12f;
                int c0 = sw.Contacts.Count, s0 = loop.StrikesAll, fr = 0, un = 0;
                yield return HoldMouse(5f, () => bt.Falling, (f, u) => { fr = f; un = u; });
                int real = sw.Contacts.Count - c0;
                Debug.Log($"LOOPA swing fist, real mouse held 5 s: {loop.StrikesAll - s0} strikes, {real} contacts; the editor unfocused {un} of {fr} frames");
                if (real < 2)
                {
                    Debug.Log("LOOPA swing: the held mouse was NOT counted (LoopRig needs the editor focused): the gate holds the strike instead, for the pose check");
                    loop.GateHold = true; float tg = Time.time; while (Time.time - tg < 5f && !bt.Falling) yield return null; loop.GateHold = false;
                }
                Check(real >= 2 || un > 0, $"SWING fist: a held real mouse swings ({real} contacts) or the editor was unfocused ({un} frames)");
                SwingCheck(c0, false, "fist on a burnt tree");
            }

            // 2. the axe (given: the craft path is the old world's gate) on the nearest thin dead tree
            inv.Inv.Add("axe", "axe"); int ax = -1; for (int i = 0; i < inv.Inv.BarSlots; i++) if (inv.Inv.Slots[i].Id == "axe") { ax = i; break; }
            if (ax >= 0) yield return Press(ax == 9 ? Key.Digit0 : Key.Digit1 + ax); yield return Seconds(0.4f);
            Check(craft.AxeInHand, $"SWING axe: given and picked by its bar key ({ax + 1}): in the hand");
            WoodAxe.Standing thin = null; foreach (var t in axe.Trees) if (!t.Burnt && !t.Falling && t.ButtCm < 16f && (thin == null || Flat(t.At - pl.position).magnitude < Flat(thin.At - pl.position).magnitude)) thin = t;
            if (thin == null || !craft.AxeInHand) Debug.Log($"LOOPA swing axe: skipped (thin tree {thin != null}, axe in hand {craft.AxeInHand})");
            else
            {
                var to = Flat(thin.At - pl.position).normalized; var stand = thin.At - to * (1.0f + thin.ButtCm * 0.005f); stand.y = O.Valley.Ground.SurfaceHeight(stand.x, stand.z);
                yield return Walk(stand, "to a thin dead tree for the axe"); yield return LookAt(thin.At + Vector3.up, () => true);
                int c0 = sw.Contacts.Count, fr = 0, un = 0;
                yield return HoldMouse(8f, () => thin.Falling, (f, u) => { fr = f; un = u; });
                Debug.Log($"LOOPA swing axe, real mouse held: {sw.Contacts.Count - c0} contacts, tree {thin.ButtCm:0} cm falling {thin.Falling}; unfocused {un} of {fr} frames");
                SwingCheck(c0, true, "axe on a thin dead tree");
            }
            if (craft.AxeInHand) { yield return Press(ax == 9 ? Key.Digit0 : Key.Digit1 + ax); yield return Seconds(0.3f); } // the hand empty again

            // 3. Q puts a cobble down on the snow top where aimed
            inv.Inv.Add("cobble", "cobble"); int si = -1; for (int i = 0; i < inv.Inv.BarSlots; i++) if (inv.Inv.Slots[i].Id == "cobble") { si = i; break; }
            if (si >= 0 && inv.Inv.Selected != si) yield return Press(si == 9 ? Key.Digit0 : Key.Digit1 + si); yield return Seconds(0.3f);
            var fw = pl.forward; fw.y = 0f; fw.Normalize(); var aim = pl.position + fw * 1.6f; aim.y = O.Valley.Ground.SurfaceHeight(aim.x, aim.z);
            yield return LookAt(aim, () => true); yield return Seconds(0.3f);
            int n0 = inv.Inv.CountOf("cobble"), d0 = inv.StonesDown;
            yield return Press(Key.Q); yield return Seconds(0.4f);
            var st = inv.LastStone; float bot = 0f, top = 0f, dist = 0f; bool shown = false;
            if (st && inv.StonesDown == d0 + 1)
            {
                var b = new Bounds(st.transform.position, Vector3.zero); bool any = false;
                foreach (var r in st.GetComponentsInChildren<Renderer>()) { if (!r.enabled) continue; if (!any) { b = r.bounds; any = true; } else b.Encapsulate(r.bounds); }
                shown = any; var c = b.center; float sy = O.Valley.Ground.SurfaceHeight(c.x, c.z); bot = b.min.y - sy; top = b.max.y - sy; dist = Flat(c - pl.position).magnitude;
            }
            Check(st && inv.StonesDown == d0 + 1 && inv.Inv.CountOf("cobble") == n0 - 1 && shown && bot >= -0.03f - rig.DentLastM && bot <= 0.03f && top >= 0.015f && dist >= 0.6f && dist <= 2.1f,
                $"STONE: tap Q with a cobble in the hand puts one down {dist:0.00} m ahead, bottom {bot * 100f:+0.0;-0.0} cm / top {top * 100f:+0.0;-0.0} cm against the (undented) snow top, sat in a {rig.DentLastM * 100f:0.0} cm dent, {inv.Inv.CountOf("cobble")} left (was {n0})");
            if (st) Shot("09_stone_put_down", null, null, $"seed {seed}: a cobble put down with Q on the snow top");
        }

        static IEnumerator NightShake(NightScene ns, LoopRig loop, WoodFireRig rig, GE.Survival.Camp.CampRig camp)
        {
            var axe = Object.FindAnyObjectByType<WoodAxe>(); var lt = GE.Survival.FireScene.LookTest.I;
            WoodAxe.Standing bt = null; foreach (var t in camp.Burnt) if (t != null && t.Go && !t.Falling && axe.Trees.Contains(t) && (bt == null || Flat(t.At - ns.Camp).magnitude < Flat(bt.At - ns.Camp).magnitude)) bt = t;
            { float m = RenderSettings.fogMode == FogMode.Linear ? RenderSettings.fogEndDistance : Mathf.Sqrt(3f) / Mathf.Max(1e-4f, RenderSettings.fogDensity); // where 95 % is gone
              var dfn = Object.FindAnyObjectByType<GE.Survival.Camp.DayFog>();
              Debug.Log($"LOOPA fog night: {RenderSettings.fogMode}, start {RenderSettings.fogStartDistance:0} end {RenderSettings.fogEndDistance:0} density {RenderSettings.fogDensity:0.000}: 95 % gone by {m:0} m; day veil weight {(dfn ? 1f - dfn.NightW : -1f):0.00}");
              Check(m <= 45f && (dfn == null || dfn.NightW > 0.99f), $"FOG: the night is unchanged (exp2, 95 % gone by {m:0} m) with no day tail"); }
            if (bt == null || lt == null) { Debug.Log($"LOOPA shake: no standing burnt tree ({bt != null}) or no look test ({lt != null})"); yield break; }
            var toward = Flat(bt.At - ns.Camp).normalized; var stand = bt.At - toward * (0.9f + bt.ButtCm * 0.005f); stand.y = O.Valley.Ground.SurfaceHeight(stand.x, stand.z);
            yield return Walk(stand, "to a burnt tree at night"); yield return LookAt(bt.At, () => true); O.Valley.Camera.Pitch = 12f;
            if (kb == null) kb = Keyboard.current ?? InputSystem.AddDevice<Keyboard>();
            foreach (bool on in new[] { true, false })
            {
                if (lt.Flashlight != on) { var s = new KeyboardState(); s.Set(Key.LeftAlt, true); s.Set(Key.J, true); InputSystem.QueueStateEvent(kb, s); yield return Frames(3); InputSystem.QueueStateEvent(kb, new KeyboardState()); yield return Frames(3); }
                Debug.Log($"LOOPA shake: Alt+J -> flashlight {lt.Flashlight} (wanted {on})");
                var cam = O.Valley.Camera.Cam.transform; Vector3 cp = cam.position, lp = default, tp = bt.Go.position; Quaternion cr = cam.rotation, lr = default, tr = bt.Go.rotation; bool hadLamp = false;
                float camM = 0f, camDeg = 0f, lampM = 0f, lampDeg = 0f, trunkDeg = 0f; int frames = 0, s0 = loop.StrikesAll; float t0 = Time.time;
                loop.GateHold = true;
                while (Time.time - t0 < 6f && !bt.Falling)
                {
                    yield return null; frames++;
                    camM = Mathf.Max(camM, (cam.position - cp).magnitude); camDeg = Mathf.Max(camDeg, Quaternion.Angle(cam.rotation, cr)); cp = cam.position; cr = cam.rotation;
                    trunkDeg = Mathf.Max(trunkDeg, Quaternion.Angle(bt.Go.rotation, tr)); tr = bt.Go.rotation;
                    var hp = GE.Survival.FireScene.LookTest.HandLamp != null ? GE.Survival.FireScene.LookTest.HandLamp() : null;
                    if (hp.HasValue) { if (hadLamp) { lampM = Mathf.Max(lampM, (hp.Value.position - lp).magnitude); lampDeg = Mathf.Max(lampDeg, Quaternion.Angle(hp.Value.rotation, lr)); } lp = hp.Value.position; lr = hp.Value.rotation; hadLamp = true; }
                }
                loop.GateHold = false;
                Debug.Log($"LOOPA shake: flashlight {(lt.Flashlight ? "ON" : "off")}: {loop.StrikesAll - s0} strikes in {frames} frames; worst frame-to-frame: camera {camM * 100f:0.0} cm / {camDeg:0.00} deg, held lamp {(hadLamp ? $"{lampM * 100f:0.0} cm / {lampDeg:0.00} deg" : "none")}, trunk {trunkDeg:0.00} deg");
                yield return Frames(30);
            }
        }

        // the blob (Lead 12-17): it is no particle; halve the drawn things until the dark disc at (928, 187) of the start still goes.
        // "there" = the blob's patch is darker than the patch 70 px left of it by 0.08+
        static void BlobBisect()
        {
            var fc = O.Valley.Camera; var cam = fc ? fc.GetComponent<Camera>() : Camera.main; const int Wd = 1280, Ht = 720;
            float Patch(Texture2D t, int cx, int cy) { float s = 0f; for (int y = -3; y <= 3; y++) for (int x = -3; x <= 3; x++) s += t.GetPixel(cx + x, cy + y).grayscale; return s / 49f; }
            float Dark()
            {
                var rt = RenderTexture.GetTemporary(Wd, Ht, 24); var old = cam.targetTexture; cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
                var tex = new Texture2D(Wd, Ht, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, Wd, Ht), 0, 0); tex.Apply();
                RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt);
                float d = Patch(tex, 928, Ht - 187) - Patch(tex, 858, Ht - 187); Object.DestroyImmediate(tex); return d;
            }
            var pl = O.Valley.Player.transform;
            var cands = Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None).Where(r => r.enabled && !r.transform.IsChildOf(pl)).ToList();
            float d0 = Dark(); Debug.Log($"LOOPA blob bisect: {cands.Count} drawn things, blob patch {d0:0.00} against its neighbour");
            if (d0 > -0.08f) { Debug.Log("LOOPA blob bisect: no blob at the pixel; stopped"); return; }
            int step = 0;
            while (cands.Count > 1 && step < 30)
            {
                var half = cands.Take(cands.Count / 2).ToList(); foreach (var r in half) r.enabled = false; float d = Dark(); foreach (var r in half) r.enabled = true;
                bool gone = d > -0.08f; cands = gone ? half : cands.Skip(half.Count).ToList(); step++;
                Debug.Log($"LOOPA blob bisect {step}: {half.Count} off -> patch {d:0.00} ({(gone ? "gone" : "still there")}), {cands.Count} left");
            }
            foreach (var r in cands)
            { string path = r.name; for (var p = r.transform.parent; p != null; p = p.parent) path = p.name + "/" + path; var b = r.bounds;
              Debug.Log($"LOOPA blob IS: {path} [{r.GetType().Name}] mat {(r.sharedMaterial ? r.sharedMaterial.name : "-")} mesh {(r.GetComponent<MeshFilter>() && r.GetComponent<MeshFilter>().sharedMesh ? r.GetComponent<MeshFilter>().sharedMesh.name : "-")}, centre {b.center}, size {b.size}");
              r.enabled = false; Shot("01q_blob_off", null, null, $"without {path}"); r.enabled = true; }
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
