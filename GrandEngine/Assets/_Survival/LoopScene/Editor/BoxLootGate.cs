using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.Camp;
using GE.Survival.Core;
using GE.Survival.FireScene;
using GE.Survival.Items;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.One;
using GE.Survival.Terrain;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.LoopScene.EditorTools
{
    // BOX-LOOT-1: the menu's own start. With box.loot on (a -mySwitches file and -blOn): the tables are whole; no box is put down by hand; every box of the world stands in the biome its row names, keeps the row's distances and gives from
    // the biome's pool; the nearest one, dug out and opened with F, drops its seeded pick on the ground and nothing into the pack; a picked-up thing stays gone and the rest lies there after a save and load; a save from before the opening
    // has the box shut again. It says how near the boxes lie to where he wakes and how often those within 300 m give a whole head lamp; -blTry <folder;folder> says the same for other box tables. Without -blOn: the one box lies where it did,
    // opens and is empty, and no part of the new code runs.
    //   -executeMethod GE.Survival.LoopScene.EditorTools.BoxLootGate.RunAndQuit -blOut <file> [-blOn -mySwitches <file>] [-blSeed n] [-blPlaceOnly] [-blTry <folders>] [-blDraws n] [-blStill <png>]      needs GE_PLAYLOG_TEST=1
    // BOX-RULES-1: -blRules (with -blOn, box.world_rules off in the file) goes on after all that: the land's rule beside today's on this seed, how many a km2, nothing on the wreck's own ground or on ground another rule holds, and the save made
    // above loaded into a world laid by the land's rule (lines "R:"). With box.world_rules,1 in the file the whole check above runs in a world started that way.
    public static class BoxLootGate
    {
        static string file; static bool on, placeOnly; static int bad, seedWas, seed, lastF; static double waitSaid; static double t0; static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static System.Reflection.PropertyInfo blackUp; static readonly List<string> errors = new List<string>(), warns = new List<string>(); static ColdBody cb;
        static void Say(string s) { Debug.Log("BOXLOOT " + s); File.AppendAllText(file, s + "\n"); }
        static void Check(bool ok, string s) { if (!ok) bad++; Say((ok ? "PASS " : "FAIL ") + s); }
        static bool Has(string n) => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), n) >= 0;
        static string Arg(string n) { var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, n); return i >= 0 && i + 1 < a.Length ? a[i + 1] : null; }
        public static void RunAndQuit()
        {
            on = Has("-blOn"); placeOnly = Has("-blPlaceOnly"); seed = int.Parse(Arg("-blSeed") ?? "1"); file = Path.GetFullPath(Arg("-blOut")); Directory.CreateDirectory(Path.GetDirectoryName(file)); File.Delete(file);
            var land = LoopSceneTools.Land(); seedWas = land.seed; land.seed = seed; Say($"=== seed {seed}, box.loot {(on ? "ON" : "at its default")} ===");
            foreach (var a in System.AppDomain.CurrentDomain.GetAssemblies()) { var t = a.GetType("GE.Survival.CrashWatch.CrashWatchRestart", false); if (t != null) blackUp = t.GetProperty("BlackUp"); }
            Application.logMessageReceived += Heard; t0 = EditorApplication.timeSinceStartup; jobs.Push(Run()); EditorApplication.update += Step; EditorApplication.delayCall += SleeperStart.Play;
        }
        static void Heard(string s, string st, LogType t) { if (t == LogType.Exception || t == LogType.Error || t == LogType.Assert) errors.Add(s); else if (t == LogType.Warning && s.StartsWith("PULL-1")) warns.Add(s); }
        static void Step()
        {
            if (EditorApplication.timeSinceStartup - t0 > (Arg("-blLimitS") != null ? double.Parse(Arg("-blLimitS")) : Has("-blRules") ? 1800 : 900)) { Check(false, "timeout"); Done(); return; } // JOINT-16: -blLimitS n, a shorter limit
            if (!EditorApplication.isPlaying || Time.frameCount == lastF) return; lastF = Time.frameCount; GateInput.Tick(); if (!cb) cb = Object.FindAnyObjectByType<ColdBody>(); if (cb) { cb.Warmth = 100f; cb.Health = 100f; }
            try { var j = jobs.Peek(); if (j.MoveNext()) { if (j.Current is IEnumerator k) jobs.Push(k); } else { jobs.Pop(); if (jobs.Count == 0) Done(); } }
            catch (System.Exception e) { Check(false, "exception " + e); Done(); }
        }
        static void Done()
        {
            EditorApplication.update -= Step; Application.logMessageReceived -= Heard; GateInput.End(); LoopSceneTools.Land().seed = seedWas; Check(errors.Count == 0, $"no error in the log ({errors.Count})"); foreach (var e in errors.Take(6)) Say("  " + e); foreach (var w in warns.Take(6)) Say("  warning: " + w);
            Say(bad == 0 ? "BOX LOOT GATE PASS" : $"BOX LOOT GATE FAIL {bad}"); EditorApplication.Exit(bad == 0 ? 0 : 1);
        }
        // LOOK-AT-1 (look.aim_outline on in the -mySwitches file): what a press acted on is what was said in that same frame, by the same part; and no frame has two parts that say F
        static readonly List<string> lookRed = new List<string>(); static readonly Dictionary<string, int> lookDid = new Dictionary<string, int>(), lookTwo = new Dictionary<string, int>(); static int lookSaid;
        static readonly Dictionary<string, int> lookBy = new Dictionary<string, int>(); static UnityEngine.LowLevel.PlayerLoopSystem lookLoop;
        static void LookOn()
        {
            lookRed.Clear(); lookDid.Clear(); lookTwo.Clear(); lookBy.Clear(); lookSaid = 0;
            WillAct.OnDid = (on2, by, what) =>
            {
                if (on2 != WillAct.Key.F) return; string n = by.GetType().Name; lookDid[n] = lookDid.TryGetValue(n, out int c) ? c + 1 : 1; var mine = WillAct.Said.Where(x => x.On == on2 && x.By == by).ToList();
                if (mine.Count != 1 || !ReferenceEquals(mine[0].What, what) || !mine[0].Root) lookRed.Add($"{n} acted in frame {Time.frameCount}, said by it that frame: {mine.Count}");
            };
            // after every LateUpdate of the frame: the first box's keys run in LateUpdate, and a batch run draws no camera, so no drawing hook
            lookLoop = UnityEngine.LowLevel.PlayerLoop.GetCurrentPlayerLoop(); var now = lookLoop; now.subSystemList = lookLoop.subSystemList.Append(new UnityEngine.LowLevel.PlayerLoopSystem { type = typeof(BoxLootGate), updateDelegate = LookSeen }).ToArray(); UnityEngine.LowLevel.PlayerLoop.SetPlayerLoop(now);
        }
        static void LookSeen()
        {
            var f = WillAct.Said.Where(s => s.On == WillAct.Key.F).ToList(); if (f.Count > 0) lookSaid++; foreach (var s in f) { string n1 = s.By.GetType().Name; lookBy[n1] = lookBy.TryGetValue(n1, out int c) ? c + 1 : 1; }
            if (f.Count > 1) { string k = string.Join(" + ", f.Select(s => s.By.GetType().Name)); lookTwo[k] = lookTwo.TryGetValue(k, out int n) ? n + 1 : 1; }
        }
        static IEnumerator LookSoldier(TerrainOne t, System.Func<float, float, System.Func<bool>, IEnumerator> far, System.Func<Vector3, float, IEnumerator> by)
        {
            var fd = FrozenDead.I; var b = fd ? fd.Bodies.Where(x => !x.Searched && x.Root).OrderBy(x => Flat(x.At, t.Player.transform.position)).FirstOrDefault() : null; Check(b != null, "a frozen soldier to search"); if (b == null) yield break;
            yield return far(b.At.x + 6f, b.At.z, () => b.Root.gameObject.activeSelf); yield return Secs(1f);
            for (int k = 0; k < 8 && fd.Aimed != b; k++) { var d = Quaternion.Euler(0f, k * 45f, 0f) * Vector3.forward; lookSide = d; yield return by(b.At, 1.4f); yield return GateInput.LookAt(t.Camera, b.At + Vector3.up * 0.3f); yield return Secs(0.3f); }
            Check(fd.Aimed == b, "FORCED: he is put before him and looks at him"); lookDid.TryGetValue("FrozenDead", out int n0); GateInput.Hold(Key.F, true); yield return Secs(fd.settings.frozen.searchHoldS + 0.6f); GateInput.Hold(Key.F, false); yield return Secs(0.3f);
            lookDid.TryGetValue("FrozenDead", out int n1); Check(n1 == n0 + 1, $"F held once on the soldier: he said {n1 - n0} search");
        }
        static Vector3 lookSide;
        static void LookEnd()
        {
            UnityEngine.LowLevel.PlayerLoop.SetPlayerLoop(lookLoop); WillAct.OnDid = null; Say($"  said in {lookSaid} frames ({string.Join(", ", lookBy.Select(x => $"{x.Key} {x.Value}"))}); acted: {string.Join(", ", lookDid.Select(x => $"{x.Key} {x.Value}"))}");
            Check(lookSaid > 0 && new[] { "Expedition", "WorldBoxes", "FrozenDead" }.All(k => lookDid.ContainsKey(k) && lookBy.ContainsKey(k)), "the first box, a world box and a soldier each said what F did"); Check(lookRed.Count == 0, $"each act was on the thing said in that frame ({lookRed.Count} not)"); foreach (var r in lookRed.Take(5)) Say("  " + r);
            Check(lookTwo.Count == 0, $"no frame has two parts that say F: {(lookTwo.Count == 0 ? "none" : string.Join(", ", lookTwo.Select(x => $"{x.Key} in {x.Value} frames")))}");
        }
        static IEnumerator Secs(float s) { float t = Time.time; while (Time.time - t < s) yield return null; }
        static float Flat(Vector3 a, Vector3 b) => new Vector2(a.x - b.x, a.z - b.z).magnitude;
        static string Words(IEnumerable<string> ids) { var g = ids.GroupBy(x => x).OrderBy(x => x.Key, System.StringComparer.Ordinal).Select(x => $"{x.Key}:{x.Count()}").ToArray(); return g.Length == 0 ? "nothing" : string.Join(";", g); }
        static string Pick(string kind, int s, int id) => Words(LootBoxes.Contents(kind, s, id).SelectMany(x => Enumerable.Repeat(x.item, x.n)));
        const int Base = LootBoxes.MemberBase;
        static List<ItemThing> Lying(ItemsRig items, int box) => items.ByHand.Where(t => t && t.Member >= Base + box * LootBoxes.MaxPer && t.Member < Base + (box + 1) * LootBoxes.MaxPer).ToList();

        static void Tables()
        {
            var pools = TableReader.Get("box_pools"); var rows = TableReader.Get("box_items"); Check(!pools.Refused && !rows.Refused && pools.Rows.Count > 0 && rows.Rows.Count > 0, $"both tables read clean: {pools.Rows.Count} pools, {rows.Rows.Count} things");
            foreach (var p in pools.Rows) { int n = rows.Rows.Count(r => r.Text("source") == p.Text("source")); Check(p.Whole("least") <= p.Whole("most") && n >= p.Whole("most"), $"pool {p.Id}: gives {p.Whole("least")} to {p.Whole("most")} of its {n} rows"); }
            foreach (var r in rows.Rows) if (!pools.Rows.Any(p => p.Text("source") == r.Text("source"))) Check(false, $"thing row {r.Id}: no box gives from {r.Text("source")}");
            foreach (var b in TableReader.Get("box_biomes").Rows) Check(pools.Rows.Any(p => p.Text("pool") == b.Text("pool")) && TableReader.Get("box_kinds").Has(b.Text("box")), $"biome {b.Id}: its boxes give from the pool {b.Text("pool")} and look like {b.Text("box")}");
            foreach (var kind in pools.Rows.Select(p => p.Text("pool")).Distinct())
            {
                var all = Enumerable.Range(1, 3000).Select(i => LootBoxes.Contents(kind, 1, i)).ToList(); bool rule = true;
                foreach (var c in all) foreach (var p in pools.Rows.Where(p => p.Text("pool") == kind)) { var ids = rows.Rows.Where(r => r.Text("source") == p.Text("source")).ToDictionary(r => r.Text("item")); var got = c.Where(x => ids.ContainsKey(x.item)).ToList(); if (got.Count < p.Whole("least") || got.Count > p.Whole("most") || got.Any(x => x.n < LootBoxes.CountOf(ids[x.item]).x || x.n > LootBoxes.CountOf(ids[x.item]).y)) rule = false; }
                Check(rule, $"pool {kind}: 3000 boxes of seed 1 all keep the tables' counts"); Say($"  a box of pool {kind} holds on average: {string.Join(", ", all.SelectMany(c => c).GroupBy(x => x.item).OrderBy(g => g.Key).Select(g => $"{g.Sum(x => x.n) / 3000f:0.00} {g.Key}"))}");
                Check(all.Select(c => Words(c.SelectMany(x => Enumerable.Repeat(x.item, x.n)))).Distinct().Count() > 5, "different boxes give different things"); Check(Enumerable.Range(1, 200).All(i => Pick(kind, 1, i) == Pick(kind, 1, i)) && Enumerable.Range(1, 200).Any(s => Pick(kind, s, 1) != Pick(kind, 1, 1)), "asked twice the same box gives the same; another seed gives another");
            }
        }

        // the box's steam from a man's eye 200 m off, filmed twice, with and without it: the share of the picture it changes and by how much (0 to 255)
        static string Steam(Camera cam, Vector3 eye, Vector3 at, string path, out int n, out float lighter, out int darker)
        {
            n = 0; lighter = 0f; darker = 0; ParticleSystemRenderer st = null; foreach (var r in Object.FindObjectsByType<ParticleSystemRenderer>(FindObjectsSortMode.None)) if (r.name == "Box steam" && Flat(r.transform.position, at) < 3f) st = r; if (!st) return "no steam there";
            var p0 = cam.transform.position; var q0 = cam.transform.rotation; cam.transform.SetPositionAndRotation(eye, Quaternion.LookRotation(at + Vector3.up * 4f - eye)); Still(cam, path); Named(cam, path); var with = new Texture2D(2, 2); with.LoadImage(File.ReadAllBytes(path));
            st.enabled = false; string bare = path.Replace(".png", "_without.png"); Still(cam, bare); st.enabled = true; var none = new Texture2D(2, 2); none.LoadImage(File.ReadAllBytes(bare)); cam.transform.SetPositionAndRotation(p0, q0);
            var a = with.GetPixels32(); var b = none.GetPixels32(); int most = 0, x0 = 9999, x1 = 0, y0 = 9999, y1 = 0; for (int i = 0; i < a.Length; i++) { int d = Mathf.Max(Mathf.Abs(a[i].r - b[i].r), Mathf.Max(Mathf.Abs(a[i].g - b[i].g), Mathf.Abs(a[i].b - b[i].b))); if (d > most) most = d; if (d < 5) continue; n++; float up = a[i].r * 0.2126f + a[i].g * 0.7152f + a[i].b * 0.0722f - (b[i].r * 0.2126f + b[i].g * 0.7152f + b[i].b * 0.0722f); lighter += up; if (up < -4f) darker++; int x = i % with.width, y = i / with.width; x0 = Mathf.Min(x0, x); x1 = Mathf.Max(x1, x); y0 = Mathf.Min(y0, y); y1 = Mathf.Max(y1, y); }
            Object.DestroyImmediate(with); Object.DestroyImmediate(none); if (n > 0) lighter /= n; return $"{n} of 1440000 picture points change by 5 or more, the most by {most} of 255" + (n > 0 ? $", in {x1 - x0 + 1} by {y1 - y0 + 1} points; there it is {lighter:+0.0;-0.0} of 255 lighter than without it on average, {darker} points darker" : "");
        }
        // -blName x,y;x,y (points of the 1600 x 900 still from its top left): what is drawn there, by the boxes of the renderers the line of sight goes through, the nearest first
        static void Named(Camera cam, string path)
        {
            if (Arg("-blName") == null) return; float h = Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad), w = h * 16f / 9f;
            foreach (var pt in Arg("-blName").Split(';'))
            {
                var xy = pt.Split(','); float x = float.Parse(xy[0]) / 800f - 1f, y = 1f - float.Parse(xy[1]) / 450f; var ray = new Ray(cam.transform.position, cam.transform.rotation * new Vector3(x * w, y * h, 1f).normalized); var hits = new List<(float d, string s)>();
                foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None)) if (r.enabled && r.gameObject.activeInHierarchy && r.bounds.IntersectRay(ray, out float d)) { string n = r.name; for (var u = r.transform.parent; u; u = u.parent) n = u.name + "/" + n; hits.Add((d, $"{d:0} m {n} ({r.bounds.size.x:0.0} by {r.bounds.size.y:0.0} by {r.bounds.size.z:0.0} m, {(r.sharedMaterial ? r.sharedMaterial.name + ", " + r.sharedMaterial.shader.name : "no material")})")); }
                Say($"  {Path.GetFileName(path)} at {pt}: " + string.Join(" | ", hits.OrderBy(z => z.d).Take(14).Select(z => z.s)));
            }
        }
        static void Still(Camera cam, string path)
        {
            var rt = new RenderTexture(1600, 900, 24); var was = cam.targetTexture; cam.targetTexture = rt; cam.Render(); cam.targetTexture = was; var a = RenderTexture.active; RenderTexture.active = rt; var tx = new Texture2D(1600, 900, TextureFormat.RGB24, false); tx.ReadPixels(new Rect(0, 0, 1600, 900), 0, 0); RenderTexture.active = a;
            File.WriteAllBytes(path, tx.EncodeToPNG()); Object.DestroyImmediate(tx); rt.Release(); Object.DestroyImmediate(rt);
        }

        // how near the boxes lie to where he wakes, and what those near him give together: this seed's own layout, then 200 other draws of the box dice on this same land and wake place
        // the shortest way on foot from where he wakes to the boxes within 450 m, counted on the land's heights: a 2 m grid, 16 directions, no step steeper than maxDeg, no water without ice he can stand on. Trees, the wreck and the depth of the snow are not in it
        static void Ways(TerrainOne t, Vector3 wake, List<BoxSite> own)
        {
            var g = t.Gen; const float C = 2f, Half = 500f; int R = Mathf.RoundToInt(Half / C), N = 2 * R + 1; var h = new float[N * N]; var wet = new bool[N * N];
            for (int j = 0; j < N; j++) for (int i = 0; i < N; i++) { float x = wake.x + (i - R) * C, z = wake.z + (j - R) * C; h[j * N + i] = g.Height(x, z); wet[j * N + i] = g.WaterLevel(x, z, out float ice, out _) > h[j * N + i] + 0.05f && ice < GroundData.MinWalkIce; }
            var near = own.OrderBy(b => Flat(b.At, wake)).Where(b => Flat(b.At, wake) < 450f).ToList(); if (near.Count == 0) { Say("  WAY: no box within 450 m of where he wakes"); return; }
            int[] dx = { 1, 1, 0, -1, -1, -1, 0, 1, 2, 1, -1, -2, -2, -1, 1, 2 }, dz = { 0, 1, 1, 1, 0, -1, -1, -1, 1, 2, 2, 1, -1, -2, -2, -1 };
            foreach (float maxDeg in new[] { 42f, 50f })
            {
                float lim = Mathf.Tan(maxDeg * Mathf.Deg2Rad); var cost = new float[N * N]; var prev = new int[N * N]; for (int k = 0; k < cost.Length; k++) { cost[k] = float.PositiveInfinity; prev[k] = -1; }
                int start = R * N + R; cost[start] = 0f; var open = new SortedSet<(float, int)> { (0f, start) };
                bool Ok(int a, int b, float flat) => !wet[b] && Mathf.Abs(h[b] - h[a]) <= lim * flat;
                while (open.Count > 0)
                {
                    var top = open.Min; open.Remove(top); int c = top.Item2; if (top.Item1 > cost[c]) continue; int ci = c % N, cj = c / N;
                    for (int d = 0; d < 16; d++)
                    {
                        int ni = ci + dx[d], nj = cj + dz[d]; if (ni < 0 || nj < 0 || ni >= N || nj >= N) continue; int n = nj * N + ni; float flat = C * Mathf.Sqrt(dx[d] * dx[d] + dz[d] * dz[d]); if (!Ok(c, n, flat)) continue;
                        if (d >= 8) { int sx = System.Math.Sign(dx[d]), sz = System.Math.Sign(dz[d]), diag = (cj + sz) * N + ci + sx, side = Mathf.Abs(dx[d]) == 2 ? cj * N + ci + sx : (cj + sz) * N + ci; if (!Ok(c, diag, C * 1.4142f) || !Ok(diag, n, C) || !Ok(c, side, C) || !Ok(side, n, C * 1.4142f)) continue; }
                        float to = cost[c] + Mathf.Sqrt(flat * flat + (h[n] - h[c]) * (h[n] - h[c])); if (to < cost[n] - 1e-3f) { cost[n] = to; prev[n] = c; open.Add((to, n)); }
                    }
                }
                Say($"  WAY with no step over {maxDeg:0} degrees ({(maxDeg < 45f ? "on his feet" : "on his feet and hands, no gear")}), counted on the land's heights without trees, wreck or snow depth:");
                foreach (var b in near.Take(5))
                {
                    int e = (R + Mathf.RoundToInt((b.At.z - wake.z) / C)) * N + R + Mathf.RoundToInt((b.At.x - wake.x) / C); float up = 0f, worst = 0f;
                    if (float.IsInfinity(cost[e])) { Say($"      box {b.Id} ({b.Biome}): {Flat(b.At, wake):0} m straight, NO WAY within {Half:0} m of him"); continue; }
                    for (int k = e; prev[k] >= 0; k = prev[k]) { int q = prev[k]; float rise = h[k] - h[q]; if (rise > 0f) up += rise; worst = Mathf.Max(worst, Mathf.Atan(Mathf.Abs(rise) / (C * new Vector2(k % N - q % N, k / N - q / N).magnitude)) * Mathf.Rad2Deg); }
                    Say($"      box {b.Id} ({b.Biome}): {cost[e]:0} m on foot, {Flat(b.At, wake):0} m straight; it lies {b.At.y - h[start]:+0;-0} m from his height, {up:0} m of climbing on the way, steepest step {worst:0} degrees");
                }
            }
        }
        static void Near(TerrainOne t, Vector3 wake)
        {
            var v = t.Gen.Valley; var w2 = new Vector2(wake.x, wake.z); var part = new Dictionary<string, int>(); int dots = 0; for (int i = -30; i <= 30; i++) for (int j = -30; j <= 30; j++) { if (i * i + j * j > 900) continue; var q = w2 + new Vector2(i, j) * 10f; string b = LandBiome.At(v, q.x, q.y); dots++; part[b] = part.TryGetValue(b, out int n) ? n + 1 : 1; }
            Say($"  NEAR: he wakes in the biome {LandBiome.At(v, wake.x, wake.z)}; the land within 300 m: {string.Join(", ", part.OrderByDescending(x => x.Value).Select(x => $"{x.Key} {x.Value * 100f / dots:0}%"))}");
            void One(string name, IReadOnlyList<TableRow> biomes, IReadOnlyList<TableRow> pools, IReadOnlyList<TableRow> things)
            {
                float Far(BoxSite b) => Flat(b.At, wake); var kinds = TableReader.Get("box_kinds").Rows; var note = new List<string>(); List<BoxSite> Lay(int s, List<string> nt) => BoxSites.Pick(t.Gen, s, w2, biomes, kinds, nt, gateWreck);
                Dictionary<string, int> Give(List<BoxSite> l, int s, float within) { var d = new Dictionary<string, int>(); foreach (var b in l) if (Far(b) <= within) foreach (var (item, n) in LootBoxes.Contents(b.Pool, s, b.Id, pools, things)) d[item] = d.TryGetValue(item, out int c) ? c + n : n; return d; }
                bool Lamp(Dictionary<string, int> d) => d.TryGetValue("lens", out int a) && a >= 1 && d.TryGetValue("wire", out int b) && b >= 2 && d.TryGetValue("power_cell", out int c) && c >= 1;
                var own = Lay(t.Seed, note); var far = own.Select(Far).OrderBy(x => x).ToList(); var g3 = Give(own, t.Seed, 300f); int In(List<BoxSite> l, float m) => l.Count(b => Far(b) <= m);
                Say($"  NEAR {name}, seed {t.Seed} itself: nearest {(far.Count > 0 ? far[0].ToString("0") : "none")} m, {In(own, 150f)} within 150 m, {In(own, 300f)} within 300 m, {own.Count} in the world; those within 300 m give {(g3.Count == 0 ? "nothing" : string.Join(", ", g3.OrderBy(x => x.Key).Select(x => $"{x.Value} {x.Key}")))}: {(Lamp(g3) ? "A WHOLE LAMP" : "no whole lamp")}");
                foreach (var n in note.Where(x => x.StartsWith("dead_tree") || x.StartsWith("burned") || x.StartsWith("side") || x.Contains("least"))) Say("      " + n); if (name == "as the tables are") Ways(t, wake, own);
                int Draws = int.Parse(Arg("-blDraws") ?? "200"); int l1 = 0, l3 = 0, l5 = 0; float c1 = 0f, c3 = 0f, all = 0f; var close = new List<float>(); for (int k = 0; k < Draws; k++) { int s = 100000 + k; var l = Lay(s, null); c1 += In(l, 150f); c3 += In(l, 300f); all += l.Count; close.Add(l.Count > 0 ? l.Min(Far) : 99999f); if (Lamp(Give(l, s, 150f))) l1++; if (Lamp(Give(l, s, 300f))) l3++; if (Lamp(Give(l, s, 500f))) l5++; } close.Sort();
                Say($"  NEAR {name}, {Draws} other draws on this land: nearest {close[0]:0} to {close[Draws - 1]:0} m, middle {close[Draws / 2]:0} m; on average {c1 / Draws:0.0} within 150 m, {c3 / Draws:0.0} within 300 m, {all / Draws:0} in the world; a whole lamp from those within 150 m {l1 * 100f / Draws:0}%, 300 m {l3 * 100f / Draws:0}%, 500 m {l5 * 100f / Draws:0}%");
            }
            IReadOnlyList<TableRow> Rows(string dir, string table) { string f = Path.Combine(dir, table + ".csv"); if (!File.Exists(f)) return TableReader.Get(table).Rows; var x = TableReader.Parse(TableReader.Spec(table), File.ReadAllText(f), Path.GetFileName(f)); Check(!x.Refused, $"{f} reads clean{(x.Refused ? ": " + x.Faults[0] : "")}"); return x.Rows; }
            One("as the tables are", TableReader.Get("box_biomes").Rows, TableReader.Get("box_pools").Rows, TableReader.Get("box_items").Rows);
            foreach (var dir in (Arg("-blTry") ?? "").Split(new[] { ';' }, System.StringSplitOptions.RemoveEmptyEntries)) One("TRY " + Path.GetFileName(dir), Rows(dir, "box_biomes"), Rows(dir, "box_pools"), Rows(dir, "box_items"));
        }

        static System.Func<Vector2, bool> gateWreck; // BOX-RULES-1: the ground no box may lie on, while box.world_rules is on
        static IEnumerator Run()
        {
            TerrainOne t = null; Expedition ex = null; OneRig one = null; ItemsRig items = null; LoopInventory inv = null;
            while (true)
            {
                t = Object.FindAnyObjectByType<TerrainOne>(); ex = Object.FindAnyObjectByType<Expedition>(); one = Object.FindAnyObjectByType<OneRig>(); items = Object.FindAnyObjectByType<ItemsRig>(); inv = Object.FindAnyObjectByType<LoopInventory>();
                if (t && t.Ready && ex && ex.MazeN > 0 && one && one.Ready && items && inv && inv.Inv != null && blackUp != null && !(bool)blackUp.GetValue(null)) break;
                // JOINT-16 (jm1: a 30-minute stop with no error): every 20 s, what it still waits for
                if (EditorApplication.timeSinceStartup - waitSaid > 20) { waitSaid = EditorApplication.timeSinceStartup; Say($"  waiting {EditorApplication.timeSinceStartup - t0:0} s: land {(t ? (t.Ready ? "ready" : "not ready") : "none")}, expedition {(ex ? $"maze {ex.MazeN}" : "none")}, rig {(one ? (one.Ready ? "ready" : "not ready") : "none")}, items {(bool)items}, pack {(inv ? (inv.Inv != null ? "there" : "no inventory") : "none")}, black {(blackUp == null ? "no rule" : (bool)blackUp.GetValue(null) ? "still up" : "lifted")}, time scale {Time.timeScale}"); }
                yield return null;
            }
            var box = ex.BoxAt; bool there = ex.HumSource; // as the black lifts, before any wait
            yield return Secs(3f); var p = t.Player.transform; var cp = Expedition.CrashPlace != null ? Expedition.CrashPlace() : (false, null); Check(LootBoxes.On == on, $"box.loot is {(LootBoxes.On ? "on" : "off")}"); Check(cp.Item1 && cp.Item2.HasValue, "the crash world tells the camp where he wakes"); if (!cp.Item2.HasValue) yield break; var wake = cp.Item2.Value;
            Say($"  world made on seed {t.Seed}; he stands {Flat(p.position, wake):0.0} m from where he wakes ({wake.x:0.00}, {wake.z:0.00})" + (on ? "" : $"; the box at ({box.x:0.00}, {box.y:0.00}, {box.z:0.00}), {Flat(box, wake):0.0} m from it"));
            if (on)
            {
                Check(!there && !ex.HumSource && !ex.BoxOpen && ex.LandmarkItems == 0 && !GameObject.Find("Expedition (PULL-1)/Buried box"), "no box is put down by hand: no hum, no cobbles, no body of the old box"); Check(ex.Boxes, "the world has its loot boxes"); Tables(); float tw = Time.time; while (!ex.World.Laid && Time.time - tw < 60f) yield return null;
                Check(ex.World.Laid && ex.World.Sites.Count > 0, $"the world's boxes are laid {Time.time - tw:0.0} s later: {ex.World.Sites.Count}, {ex.World.Bodies} with a body now"); foreach (var n in ex.World.Note) Say("  " + n); int off = 0, wrong = 0; var bi = TableReader.Get("box_biomes");
                gateWreck = BoxSites.WorldRules ? Expedition.WreckGround?.Invoke(ex.settings.boxWreckOffM) : null; if (BoxSites.WorldRules) Say($"  box.world_rules is ON from the start: the boxes keep off the wreck's own ground, not off the crash by crash_m"); foreach (var q in ex.World.Sites) { var r = bi[q.Biome]; if (r == null || q.Pool != r.Text("pool") || q.Kind != r.Text("box") || LandBiome.At(t.Gen.Valley, q.At.x, q.At.z) != q.Biome || ex.World.BoxOf(q.Id).Pool != q.Pool) wrong++; int qi = ex.World.Sites.IndexOf(q); if (!q.Forced && ((BoxSites.WorldRules ? gateWreck != null && gateWreck(new Vector2(q.At.x, q.At.z)) : Flat(q.At, wake) < r.Number("crash_m") - 0.1f) || ex.World.Sites.Take(qi).Any(x => Flat(x.At, q.At) < r.Number("apart_m") - 0.1f))) off++; }
                Check(wrong == 0, $"every box stands in the biome its row names, looks and gives as that row says ({wrong} do not)"); Check(off == 0, $"every box keeps off {(BoxSites.WorldRules ? "the wreck's own ground" : "the crash by its row's distance")} and its row's distance from the boxes laid before it ({off} do not)"); { int inTree = ex.World.Sites.Count(q => BoxSites.AtTree(t.Gen.Valley.Forest, new Vector2(q.At.x, q.At.z), TableReader.Get("box_kinds")[q.Kind].Number("tree_m"))); Check(inTree == 0, $"no box lies in a tree or under a lying trunk ({inTree} do)"); } Near(t, wake);
            }
            else { Check(there, "the box stood there as the black lifted"); Check(!ex.Boxes && !ex.World, "no loot box code runs"); foreach (var r in TableReader.Get("box_items").Rows) if (items.Table.Row(r.Text("item")) != null && r.Text("item") != null) Say($"  {r.Text("item")} has a row in the item table"); }
            if (placeOnly) yield break;
            if (WillAct.SwitchOn) LookOn();
            string dir = Path.Combine(Application.temporaryCachePath, "boxloot"); Directory.CreateDirectory(dir); string shut = Path.Combine(dir, "shut.bin"), open = Path.Combine(dir, "open.bin");
            if (on) { Say("  " + one.SaveDebug(shut) + " (box shut)"); yield return Secs(0.5f); }
            GateInput.Begin(); yield return Secs(0.5f); var dirTo = new Vector3(box.x - p.position.x, 0f, box.z - p.position.z).normalized; IEnumerator By(Vector3 at, float m) { var s2 = at - dirTo * m; one.Move.Place(new Vector3(s2.x, t.Ground.SurfaceHeight(s2.x, s2.z), s2.z), Mathf.Atan2(dirTo.x, dirTo.z) * Mathf.Rad2Deg); yield return Secs(1.5f); }
            IEnumerator OpenAt(Vector3 at, System.Func<bool> isOpen) { yield return By(at, 2f); yield return GateInput.LookAt(t.Camera, at + Vector3.up * 0.4f); float th = Time.time; bool Bare() => t.Ground.SnowDepth(at.x, at.z) - ex.settings.boxSize.y < -0.1f; for (int n = 0; n < 2 && !isOpen(); n++) { GateInput.Hold(Key.F, true); while (!isOpen() && !(n == 0 && Bare()) && Time.time - th < 60f) yield return null; if (isOpen()) yield return Secs(1.5f); GateInput.Hold(Key.F, false); yield return Secs(0.5f); if (n == 0 && !isOpen()) yield return GateInput.LookAt(t.Camera, at + Vector3.up * 0.4f); } }
            IEnumerator Open() => OpenAt(box, () => ex.BoxOpen);
            // ONE-F-1: with a stone nearer his aim F is the stone's, so he stands on a side where the box has F (a forest has stones all round it)
            IEnumerator Side(Vector3 at) { for (int k = 0; k < 8; k++) { dirTo = Quaternion.Euler(0f, k * 45f, 0f) * Vector3.left; yield return By(at, 2f); yield return GateInput.LookAt(t.Camera, at + Vector3.up * 0.4f); yield return Secs(0.3f); if (FKey.Owned) { Say($"  he stands on side {k * 45} deg, where F is the box's"); yield break; } } Check(false, "there is a side of the box where F is the box's"); }
            // FORCED: set down far off; the land's window comes to him
            // The ground far off is not made yet: until its page comes the land answers its raw height there (World/WorldStreamer.cs:394), so set down at once he stood on ground that was not there and fell when the page came (57 m on seed 1: dead, and the world started again under the check).
            // So he is held as the crash's own jump holds him (CrashWatchRig.JumpTo): until the height under him has stood still for 10 frames and a ray down finds the land. A ground that does not come in 90 s is a red line by name
            IEnumerator Far(float x, float z, System.Func<bool> there2)
            {
                var w = t.Player; float tf = Time.time, last = float.NaN; int steady = 0; bool solid = false;
                while (Time.time - tf < 90f)
                {
                    float h = w.SupportHeight(x, z); one.Move.Place(new Vector3(x, h, z), 0f); steady = !float.IsNaN(last) && Mathf.Abs(h - last) < 0.005f ? steady + 1 : 0; last = h;
                    solid = Physics.RaycastAll(new Vector3(x, h + 6f, z), Vector3.down, 12f, ~0, QueryTriggerInteraction.Ignore).Any(q => !q.collider.transform.IsChildOf(w.transform)); // not his own body
                    if (there2() && steady >= 10 && solid) break; yield return null;
                }
                if (!(steady >= 10 && solid)) Check(false, $"the ground at ({x:0}, {z:0}) came within 90 s of his being set down there (steady frames {steady}, land under him {solid})");
                yield return Secs(2f);
            }
            // ONE-F-1: one F, one prompt: looking at a stone by the box F is the stone's; looking at the box it is the box's and the bag takes nothing
            int Parts() => TableReader.Get("box_items").Rows.Select(r => r.Text("item")).Distinct().Sum(k => inv.Inv.CountOf(k));
            if (!on)
            {
            var stone = items.ByHand.Where(x => x && Flat(x.transform.position, box) < 3f).OrderBy(x => Flat(x.transform.position, box)).FirstOrDefault(); Check(stone, "a loose stone lies by the box");
            if (stone) { var sp = stone.transform.position; dirTo = Vector3.Cross(Vector3.up, sp - box).normalized; yield return By(sp, 1.2f); yield return GateInput.LookAt(t.Camera, sp); yield return Secs(0.3f); bool boxHas = FKey.Owned; int st0 = inv.Inv.Total; yield return GateInput.Tap(Key.F); yield return Secs(0.6f); Check(!boxHas && !ex.BoxAimed && inv.Inv.Total == st0 + 1, $"he looks at the stone, {Flat(sp, box):0.0} m from the box: F is the stone's ({(boxHas ? "the box says it has F" : "the box is silent")}), a tap takes it ({st0} to {inv.Inv.Total} in the pack)"); dirTo = new Vector3(box.x - p.position.x, 0f, box.z - p.position.z).normalized; }
            int byHand0 = items.ByHand.Count, pack0 = inv.Inv.Total, parts0 = Parts(); Say("  FORCED: he is put 2 m from the box; warmth and health held full"); 
            // ONE-F-1: with a stone nearer his aim F is the stone's, so he stands on a side where the box has F (a forest has stones all round it)
            var side0 = dirTo; for (int k = 0; k < 8; k++) { dirTo = Quaternion.Euler(0f, k * 45f, 0f) * side0; yield return By(box, 2f); yield return GateInput.LookAt(t.Camera, box + Vector3.up * 0.4f); yield return Secs(0.3f); bool has = FKey.Owned && ex.BoxAimed; var aimedAt = inv.ItemAimed(out float cost); Say($"  side {k * 45} deg: F is {(has ? "the box's" : "not the box's")}; the bag's aim: {(aimedAt ? $"{aimedAt.Id} {Flat(aimedAt.transform.position, box):0.0} m from the box, cost {cost:0.0}" : "nothing")}"); if (has) break; }
            Check(FKey.Owned && ex.BoxAimed, "there is a side of the box where F is the box's"); pack0 = inv.Inv.Total;
            yield return Open(); Check(inv.Inv.Total == pack0, $"F held on the box took nothing into the pack ({pack0}, {inv.Inv.Total})"); Check(ex.BoxOpen, $"dug out and opened with F held, F kept down 1.5 s more ({ex.FScoops} scoops)");
            Check(items.ByHand.Count + inv.Inv.Total == byHand0 + pack0 && items.ByHand.Count <= byHand0 && Parts() == parts0, $"off: the box is empty: ground and pack together {byHand0}+{pack0} before, {items.ByHand.Count}+{inv.Inv.Total} after (his F also lifts a loose stone at his feet); box parts in the pack {parts0}, {Parts()}"); yield break;
            }
            // the world's nearest box, a real one with its own body
            var site = ex.World.Sites.OrderBy(x => Flat(x.At, wake)).First(); int id2 = site.Id; var b2 = ex.World.BoxOf(id2); Check(!ex.World.HasBody(id2) || Flat(site.At, p.position) < 260f, $"box {id2} ({site.Biome}, {(site.Ledge ? "by a cliff" : "open ground")}, {Flat(site.At, wake):0} m from the crash) has no body while he is far");
            if (Arg("-blStill") != null)
            {
                var from = Vector3.zero; for (int k = 0; k < 36 && from == Vector3.zero; k++) { var q = site.At + Quaternion.Euler(0f, k * 10f, 0f) * Vector3.forward * 200f; q.y = t.Gen.Height(q.x, q.z) + 1.8f; var top = new Vector3(site.At.x, t.Gen.Height(site.At.x, site.At.z) + 3f, site.At.z); bool see = true; for (float m = 0.03f; m < 0.97f && see; m += 0.02f) { var o = Vector3.Lerp(q, top, m); see = t.Gen.Height(o.x, o.z) + 0.8f < o.y; } if (see) from = q; }
                if (from == Vector3.zero) Say("  no still: no open line to the box from 200 m"); else { yield return Far(from.x, from.z, () => ex.World.HasBody(id2)); float was = one.Clock.T; var ns = Object.FindAnyObjectByType<NightScene>(); if (ns) ns.enabled = false; /* it puts its own weather back within a frame */ one.Clock.Set(600f); one.Snow.SetWeatherNow(GE.Survival.Snow.WeatherKind.Clear); yield return Secs(8f); foreach (float far in new[] { 200f, 120f, 60f }) { var eye = Vector3.Lerp(site.At, from, far / 200f); eye.y = Mathf.Max(eye.y, t.Ground.SurfaceHeight(eye.x, eye.z) + 1.8f); Say($"  the steam from {far:0} m, clear day: {Steam(t.Camera.Cam, eye, site.At, Arg("-blStill").Replace(".png", $"_{far:0}.png"), out int n, out float up, out int dark)}"); if (n > 0) Check(up > 0f && dark <= n / 20, $"clear day, {far:0} m: the steam is lighter than what is behind it"); if (far < 61f) Check(n > 0, "clear day, 60 m: the steam is seen"); }
                    // the Lead's four for the director: the usual white day (Calm: fog) and the night, from 200 and 60 m, a man's height over the ground
                    var ck = one.Clock.S; foreach (var (tag, ct) in new[] { ("day", GE.Survival.One.DayClock.DayS(ck) * 0.5f), ("night", GE.Survival.One.DayClock.DayS(ck) + GE.Survival.One.DayClock.NightS(ck) * 0.25f) }) { one.Clock.Set(ct); one.Snow.SetWeatherNow(GE.Survival.Snow.WeatherKind.Calm); yield return Secs(10f); foreach (float far in new[] { 200f, 60f }) { var eye = Vector3.Lerp(site.At, from, far / 200f); eye.y = t.Ground.SurfaceHeight(eye.x, eye.z) + 2.2f; Say($"  the steam from {far:0} m, foggy {tag} {one.Clock.Face}: {Steam(t.Camera.Cam, eye, site.At, Arg("-blStill").Replace(".png", $"_{tag}_{far:0}.png"), out int n, out float up, out int dark)}"); if (n > 0) Check(up > 0f && dark <= n / 20, $"foggy {tag}, {far:0} m: the steam is lighter than what is behind it"); if (far < 61f) Check(n > 0, $"foggy {tag}, 60 m: the steam is seen"); } }
                    { // the Lead 12-30: are the pale slabs near the camera there for the player too? He stands at the 60 m place himself: his own camera, then the old still's eye again, now over near ground
                        var eye = Vector3.Lerp(site.At, from, 0.3f); eye.y = t.Ground.SurfaceHeight(eye.x, eye.z) + 1.8f; var to = new Vector3(site.At.x - eye.x, 0f, site.At.z - eye.z).normalized; float yaw = Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg; one.Clock.Set(600f); one.Snow.SetWeatherNow(GE.Survival.Snow.WeatherKind.Clear); string pf = Arg("-blStill").Replace(".png", "_player.png"), nf = Arg("-blStill").Replace(".png", "_60_he_stands_there.png");
                        Say($"  he stood {Flat(t.Player.transform.position, eye):0} m from the 60 m still's eye; now he stands at it"); var b = eye - to * 3f; one.Move.Place(new Vector3(b.x, t.Ground.SurfaceHeight(b.x, b.z), b.z), yaw); t.Camera.ResetView(yaw); yield return Secs(10f); Say($"  his own camera, {(t.Camera.Cam.transform.position - t.Player.transform.position).magnitude:0.0} m from him"); Still(t.Camera.Cam, pf); Named(t.Camera.Cam, pf);
                        eye.y = t.Ground.SurfaceHeight(eye.x, eye.z) + 1.8f; Steam(t.Camera.Cam, eye, site.At, nf, out _, out _, out _); } one.Clock.Set(was); if (ns) ns.enabled = true; }
            }
            var seenAt = new List<string>(); yield return Far(site.At.x + 25f, site.At.z, () => ex.World.HasBody(id2)); Check(ex.World.HasBody(id2) && b2 != null, $"near it, it has a body ({ex.World.Bodies} bodies in the world)"); if (!ex.World.HasBody(id2)) yield break;
            foreach (var c in Physics.OverlapSphere(b2.At + Vector3.up * 1.5f, 1.2f, ~0, QueryTriggerInteraction.Ignore)) if (c.name != "Buried box") seenAt.Add(c.name); Say($"  something solid within 1.2 m over the box: {(seenAt.Count == 0 ? "nothing" : string.Join(", ", seenAt.Take(5)))}"); int parts1 = Parts(), pack1 = inv.Inv.Total;
            Say("  FORCED: he is put 2 m from the box; warmth and health held full"); yield return Side(b2.At); yield return OpenAt(b2.At, () => b2.Open); var two = Lying(items, id2); string all1 = Words(two.Select(x => x.Id)), pick2 = Pick(site.Pool, t.Seed, id2); Check(b2.Open && two.Count > 0 && all1 == pick2, $"the box (pool {site.Pool}), dug out and opened with F, dropped {all1}; the seed's pick is {pick2}");
            Check(Parts() == parts1 && inv.Inv.Total == pack1, $"none of it went into the pack by itself ({parts1} parts before, {Parts()} after; things in the pack {pack1}, {inv.Inv.Total})"); foreach (var x in two) { float h = x.transform.position.y - t.Ground.SurfaceHeight(x.At.x, x.At.y); Check(Flat(x.transform.position, b2.At) < 2.2f && Mathf.Abs(h) < 0.25f, $"{x.Id} lies {Flat(x.transform.position, b2.At):0.0} m from the box, {h * 100f:0} cm over the snow"); }
            if (two.Count == 0) yield break;
            // one thing picked up by his own F
            var one1 = two.OrderBy(x => x.Id, System.StringComparer.Ordinal).Last(); string id1 = one1.Id; int had = inv.Inv.CountOf(id1), lay = two.Count(x => x.Id == id1); var spot = one1.transform.position; dirTo = b2.At - spot; dirTo.y = 0f; dirTo.Normalize(); yield return By(spot, 1.1f); yield return GateInput.LookAt(t.Camera, spot); yield return GateInput.Tap(Key.F); yield return Secs(0.6f);
            Check(inv.Inv.CountOf(id1) == had + 1 && Lying(items, id2).Count(x => x.Id == id1) == lay - 1, $"F picks up the {id1}: {inv.Inv.CountOf(id1)} in the pack"); string left1 = Words(Lying(items, id2).Select(x => x.Id));
            Say("  " + one.SaveDebug(open) + $" (open, on the ground: {left1})"); yield return Secs(0.5f);
            foreach (var x in Lying(items, id2)) items.Take(x); yield return Secs(0.3f); Check(Lying(items, id2).Count == 0, "FORCED: the rest of its things taken after the save");
            for (int k = 0; k < 2; k++) { Say("  " + one.LoadDebug(open)); yield return Secs(3f); string now = Words(Lying(items, id2).Select(x => x.Id)); Check(ex.Boxes.Reloads > k && b2.Open && now == left1, $"load {k + 1}: the box is open ({b2.Open}) and there lie {now}; the picked-up one is not back"); Check(ex.World.LooksOpen(id2), $"load {k + 1}: its lid is up"); }
            Say("  " + one.LoadDebug(shut)); yield return Secs(3f); Check(!b2.Open && Lying(items, id2).Count == 0, $"the save from before the opening: shut ({!b2.Open}), things on the ground {Lying(items, id2).Count}");
            yield return Far(site.At.x + 25f, site.At.z, () => ex.World.HasBody(id2)); yield return Side(b2.At); yield return OpenAt(b2.At, () => b2.Open); Check(b2.Open && Words(Lying(items, id2).Select(x => x.Id)) == pick2, $"opened again it gives the same: {Words(Lying(items, id2).Select(x => x.Id))}");
            if (!Has("-blRules")) yield break;

            // ---------------- BOX-RULES-1 (-blRules, started with box.world_rules OFF): all above ran by the rule of today. Now the land's rule beside it, and the save made above loaded into a world laid by the land's rule ----------------
            Check(!BoxSites.WorldRules, "R: box.world_rules was off so far: all above is the rule of today");
            var rb = TableReader.Get("box_biomes").Rows; var rk = TableReader.Get("box_kinds").Rows; var w2 = new Vector2(wake.x, wake.z);
            string Names(IEnumerable<BoxSite> l) => string.Join(";", l.Select(q => $"{q.Id} {q.Pool} {q.At.x:0.00} {q.At.z:0.00}")); bool Same(Vector3 a, Vector3 b) => Flat(a, b) < 0.05f;
            var offNote = new List<string>(); var offSites = ex.World.Sites.ToList(); string offNames = Names(offSites);
            Check(Names(BoxSites.Pick(t.Gen, t.Seed, w2, rb, rk, offNote)) == offNames, $"R: OFF: asked again, the rule of today lays the very boxes that stand in the world ({offSites.Count})");
            float offM = ex.settings.boxWreckOffM; var own = Expedition.WreckGround?.Invoke(offM); Check(own != null, "R: the crash tells the camp the ground it lies on"); if (own == null) yield break;
            int cells = 0; for (int x = -300; x <= 300; x += 5) for (int z = -300; z <= 300; z += 5) if (own(new Vector2(wake.x + x, wake.z + z))) cells++;
            var onNote = new List<string>(); var onSites = BoxSites.Pick(t.Gen, t.Seed, w2, rb, rk, onNote, own); foreach (var n in onNote) Say("  ON: " + n);
            Check(cells > 100 && cells < 10000 && !onSites.Any(q => own(new Vector2(q.At.x, q.At.z))), $"R: ON: no box on the wreck's own ground ({cells * 25} m2 with {offM:0} m round its pieces, fires and finds); the nearest box to where he wakes {onSites.Min(q => Flat(q.At, wake)):0} m (today {offSites.Min(q => Flat(q.At, wake)):0} m)");
            Check(onSites.All(q => q.Id >= BoxSites.LandIdBase) && onSites.Select(q => q.Id).Distinct().Count() == onSites.Count, $"R: ON: every box's number is its own square of the land ({BoxSites.LandIdBase} and up), no number twice");
            Check(Names(BoxSites.Pick(t.Gen, t.Seed, Vector2.zero, rb, rk, null, own)) == Names(onSites) && Names(BoxSites.Pick(t.Gen, t.Seed + 1, w2, rb, rk, null, own)) != Names(onSites), "R: ON: told another crash place the rule lays the same boxes; another seed's number on this land lays others");
            { int wrongR = 0, nearR = 0; for (int i = 0; i < onSites.Count; i++) { var q = onSites[i]; var r = rb.First(x => x.Id == q.Biome); if (q.Pool != r.Text("pool") || q.Kind != r.Text("box") || LandBiome.At(t.Gen.Valley, q.At.x, q.At.z) != q.Biome) wrongR++; if (!q.Forced && onSites.Take(i).Any(x => Flat(x.At, q.At) < r.Number("apart_m") - 0.1f)) nearR++; }
              int inTree = onSites.Count(q => BoxSites.AtTree(t.Gen.Valley.Forest, new Vector2(q.At.x, q.At.z), rk.First(x => x.Id == q.Kind).Number("tree_m")));
              Check(wrongR == 0 && nearR == 0 && inTree == 0, $"R: ON: every box in the biome its row names with that row's pool ({wrongR} not), its row's distance from the boxes laid before it ({nearR} not), none in a tree ({inTree})"); }
            // how many a square km: the note of each biome says its dry km2 and how many were laid
            { var rx = new System.Text.RegularExpressions.Regex(@"^(\w+): ([0-9.]+) km2 dry, ([0-9.]+) a km2, (\d+) wanted, (\d+) laid"); var ci = System.Globalization.CultureInfo.InvariantCulture;
              foreach (var (name, note) in new[] { ("OFF", offNote), ("ON", onNote) }) foreach (var r in rb)
              {
                  if (r.Number("least_km2") < 1f) continue; var m = note.Select(x => rx.Match(x)).FirstOrDefault(x => x.Success && x.Groups[1].Value == r.Id); if (m == null) { Say($"  DENSITY {name} {r.Id}: the land has none of it"); continue; }
                  float km2 = float.Parse(m.Groups[2].Value, ci), rate = float.Parse(m.Groups[3].Value, ci); int want = int.Parse(m.Groups[4].Value), laid = int.Parse(m.Groups[5].Value); float lo = r.Number("least_km2"), hi = r.Number("most_km2");
                  string line = $"DENSITY {name} {r.Id}: {km2:0.00} km2 dry, the seed asks {rate:0.00} a km2 = {want} boxes, {laid} laid = {(km2 > 0f ? laid / km2 : 0f):0.0} a km2 (the row: {lo:0} to {hi:0})";
                  if (name == "ON") Check(laid >= Mathf.FloorToInt(km2 * lo) && laid <= Mathf.CeilToInt(km2 * hi) + 1, "R: " + line); else Say("  " + line);
              } }
            { int samePlace = onSites.Count(q => offSites.Any(x => Same(x.At, q.At))), offOnly = offSites.Count(q => !onSites.Any(x => Same(x.At, q.At))); float cm = 0f; foreach (var r in rb) cm = Mathf.Max(cm, r.Number("crash_m"));
              Say($"  ON beside OFF on this seed: {onSites.Count} boxes against {offSites.Count}; {samePlace} lie at the very place of one of today's, {onSites.Count - samePlace} are new places, {offOnly} of today's places have no box; {onSites.Count(q => Flat(q.At, wake) < 60f)} lie within 60 m of where he wakes, {onSites.Count(q => Flat(q.At, wake) < 300f)} within 300 m (today {offSites.Count(q => Flat(q.At, wake) < 60f)} and {offSites.Count(q => Flat(q.At, wake) < 300f)})"); }

            // the save made above (today's rule: box {id2} open, one thing picked up) into a world laid by the land's rule. Another rule's ground (PLACE-4's footprints come in by this door) is kept free too: here a stand-in circle
            var seenOff = ex.Boxes.Seen(); var guard = onSites.Where(q => !seenOff.Any(x => Flat(new Vector3(x.Value.x, 0f, x.Value.y), q.At) < 400f)).OrderBy(q => Flat(q.At, wake)).FirstOrDefault(); var gAt = new Vector2(guard.At.x, guard.At.z);
            System.Func<Vector2, bool> other = q => (q - gAt).sqrMagnitude < 40f * 40f; if (guard.Id != 0) BoxSites.KeepOff.Add(other);
            IEnumerator Relay(bool rules) { foreach (var b in ex.Boxes.All.ToList()) ex.Boxes.Near(b, false); BoxSites.WorldRules = rules; ex.World.Clear(); ex.Boxes.Clear(); ex.World.Lay(wake); float tr = Time.time; while (!ex.World.Laid && Time.time - tr < 90f) yield return null; yield return Secs(1f); }
            Say("  FORCED: the switch is set on in the running game and the world's boxes are laid again, as a start with box.world_rules on lays them"); yield return Relay(true);
            var onWorld = ex.World.Sites.ToList(); Check(ex.World.Laid && onWorld.Count > 0 && onWorld.All(q => q.Id >= BoxSites.LandIdBase), $"R: the world laid by the land's rule: {onWorld.Count} boxes");
            if (guard.Id != 0) Check(!onWorld.Any(q => other(new Vector2(q.At.x, q.At.z))) && !onWorld.Any(q => q.Id == guard.Id), $"R: ground another placing rule holds (a stand-in circle of 40 m round box {guard.Id}'s place) has no box: {onWorld.Count} laid, {onSites.Count} without it");
            Say("  " + one.LoadDebug(open)); yield return Secs(3f); yield return Far(site.At.x + 25f, site.At.z, () => ex.World.HasBody(id2)); yield return Secs(1f);
            var seenOn = ex.Boxes.Seen(); int stand = seenOn.Count(x => ex.World.Sites.Any(q => q.Id == x.Key && Flat(q.At, new Vector3(x.Value.x, 0f, x.Value.y)) < 0.05f)); var bo = ex.World.BoxOf(id2);
            Check(seenOn.Count > 0 && stand == seenOn.Count, $"R: the old save in the ON world: each of the {seenOn.Count} boxes it knows near him (he was near them, or opened them) stands at its place under its number ({stand}); {ex.World.Renumbered} of the land's own boxes lay at such a place and took the save's number, {ex.World.KeptOld} are not the land's rule's and stay where he knew them");
            Check(bo != null && Same(bo.At, site.At) && bo.Open && ex.World.LooksOpen(id2) && Words(Lying(items, id2).Select(x => x.Id)) == left1, $"R: the box he opened (box {id2}) is where it was, open ({bo != null && bo.Open}), its lid up, and there lie {Words(Lying(items, id2).Select(x => x.Id))} (the save: {left1}); the picked-up one is not back");
            { float closest = 9999f; var l = ex.World.Sites; for (int i = 0; i < l.Count; i++) for (int j = 0; j < i; j++) closest = Mathf.Min(closest, Flat(l[i].At, l[j].At)); Check(closest > 1.5f && l.Select(q => q.Id).Distinct().Count() == l.Count, $"R: no two boxes on one place, no number twice ({l.Count} boxes, the nearest two {closest:0} m apart)"); }
            // a box of the land's own in that world: opened, saved, loaded
            // JOINT-16 (1 Jan): the save's boxes come in page by page as he walks; a land box whose page brings a save's box at its place takes the
            // save's number (the rule, line "the old save" above), so that box is not the land's own: the check then takes the next one (at most 4)
            var fresh = ex.World.Sites.Where(q => q.Id >= BoxSites.LandIdBase && !seenOn.Any(x => x.Key == q.Id)).OrderBy(q => Flat(q.At, site.At)).First(); int idF = fresh.Id;
            for (int tries = 0; tries < 4; tries++)
            {
                yield return Far(fresh.At.x + 25f, fresh.At.z, () => ex.World.HasBody(idF) || !ex.World.Sites.Any(q => q.Id == idF));
                if (ex.World.Sites.Any(q => q.Id == idF)) break;
                var took = ex.World.Sites.FirstOrDefault(q => Flat(q.At, fresh.At) < 0.05f); Say($"  box {idF} took the save's number {took.Id} when its ground came in: the next land box is taken");
                var nx = ex.World.Sites.Where(q => q.Id >= BoxSites.LandIdBase && !ex.Boxes.Seen().Any(x => x.Key == q.Id)).OrderBy(q => Flat(q.At, fresh.At)).FirstOrDefault(); if (nx.Id == 0) break; fresh = nx; idF = fresh.Id;
            } var bf = ex.World.BoxOf(idF); Check(bf != null && ex.World.HasBody(idF), $"R: a box of the land's rule (box {idF}, {fresh.Biome}, {Flat(fresh.At, wake):0} m from where he wakes) has a body near him"); if (bf == null || !ex.World.HasBody(idF)) yield break;
            yield return Side(bf.At); yield return OpenAt(bf.At, () => bf.Open); string gotF = Words(Lying(items, idF).Select(x => x.Id)); Check(bf.Open && gotF != "nothing" && gotF == Pick(fresh.Pool, t.Seed, idF), $"R: dug out and opened with F it drops its seeded pick: {gotF}");
            string onSave = Path.Combine(dir, "rules_on.bin"); Say("  " + one.SaveDebug(onSave)); yield return Secs(0.5f); foreach (var x in Lying(items, idF)) items.Take(x); yield return Secs(0.3f); Say("  " + one.LoadDebug(onSave)); yield return Secs(3f);
            bf = ex.World.BoxOf(idF); Check(bf != null && bf.Open && ex.World.LooksOpen(idF) && Words(Lying(items, idF).Select(x => x.Id)) == gotF, $"R: a save of the ON world, loaded: box {idF} is open ({bf != null && bf.Open}), its lid up ({ex.World.LooksOpen(idF)}), with {Words(Lying(items, idF).Select(x => x.Id))} (the save: {gotF})");
            // what a box holds comes in with the ground's page round him, so the old save's box is asked where he stands at it again (as above)
            yield return Far(site.At.x + 25f, site.At.z, () => ex.World.HasBody(id2)); yield return Secs(1f); bo = ex.World.BoxOf(id2);
            Check(bo != null && bo.Open && Same(bo.At, site.At) && ex.World.LooksOpen(id2) && Words(Lying(items, id2).Select(x => x.Id)) == left1, $"R: in that save the old save's box {id2} ({Flat(site.At, fresh.At):0} m from box {idF}) is still at its place ({bo != null && Same(bo.At, site.At)}), open ({bo != null && bo.Open}), its lid up ({ex.World.LooksOpen(id2)}), with {Words(Lying(items, id2).Select(x => x.Id))} (the old save: {left1})");
            // the switch off again: the same old save in today's world
            BoxSites.KeepOff.Remove(other); Say("  FORCED: the switch is set off again and the boxes are laid again"); yield return Relay(false); Check(Names(ex.World.Sites) == offNames, $"R: OFF again: the very boxes of today ({ex.World.Sites.Count})");
            Say("  " + one.LoadDebug(open)); yield return Secs(3f); yield return Far(site.At.x + 25f, site.At.z, () => ex.World.HasBody(id2)); yield return Secs(1f); bo = ex.World.BoxOf(id2);
            Check(bo != null && bo.Open && Words(Lying(items, id2).Select(x => x.Id)) == left1 && ex.World.KeptOld == 0 && ex.World.Renumbered == 0, $"R: OFF again, the old save loads as today: box {id2} open with {Words(Lying(items, id2).Select(x => x.Id))}; nothing is kept or renumbered with the switch off");
        }
    }
}
