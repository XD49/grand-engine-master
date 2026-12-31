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
    // BOX-LOOT-1: the menu's own start. With box.loot on (a -mySwitches file and -blOn): the tables are whole, the first box lies 60 to 100 m from where he wakes, opened
    // with F it drops 1 power cell + 1 lens on the ground and nothing into the pack; a second box, the world's nearest one (box_biomes.csv), dug out and opened the same way, drops its seeded pick; a picked-up
    // thing stays gone and the rest lies there after a save and load; a save from before the opening has the box shut again. Without -blOn: the box lies where it did, opens
    // and is empty, and no part of the new code runs. -blWant "lens:1;power_cell:2" is what the first box must give; a run on tables with a row less must fail.
    //   -executeMethod GE.Survival.LoopScene.EditorTools.BoxLootGate.RunAndQuit -blOut <file> [-blOn -mySwitches <file>] [-blSeed n] [-blPlaceOnly]      needs GE_PLAYLOG_TEST=1
    public static class BoxLootGate
    {
        static string file; static bool on, placeOnly; static int bad, seedWas, seed, lastF; static double t0; static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static System.Reflection.PropertyInfo blackUp; static readonly List<string> errors = new List<string>(), warns = new List<string>(); static ColdBody cb;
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
            if (EditorApplication.timeSinceStartup - t0 > 900) { Check(false, "timeout"); Done(); return; }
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

        static void Tables(string first)
        {
            var pools = TableReader.Get("box_pools"); var rows = TableReader.Get("box_items"); Check(!pools.Refused && !rows.Refused && pools.Rows.Count > 0 && rows.Rows.Count > 0, $"both tables read clean: {pools.Rows.Count} pools, {rows.Rows.Count} things");
            foreach (var p in pools.Rows) { int n = rows.Rows.Count(r => r.Text("source") == p.Text("source")); Check(p.Whole("least") <= p.Whole("most") && n >= p.Whole("most"), $"pool {p.Id}: gives {p.Whole("least")} to {p.Whole("most")} of its {n} rows"); }
            foreach (var r in rows.Rows) if (!pools.Rows.Any(p => p.Text("source") == r.Text("source"))) Check(false, $"thing row {r.Id}: no box gives from {r.Text("source")}");
            var firsts = Enumerable.Range(1, 300).Select(s => Pick(first, s, 0)).Distinct().ToArray(); Say($"  the first box on seeds 1 to 300 gives: {string.Join(" | ", firsts)}");
            foreach (var kind in pools.Rows.Select(p => p.Text("box")).Distinct().Where(k => k != first))
            {
                var all = Enumerable.Range(1, 3000).Select(i => LootBoxes.Contents(kind, 1, i)).ToList(); bool rule = true;
                foreach (var c in all) foreach (var p in pools.Rows.Where(p => p.Text("box") == kind)) { var ids = rows.Rows.Where(r => r.Text("source") == p.Text("source")).ToDictionary(r => r.Text("item")); var got = c.Where(x => ids.ContainsKey(x.item)).ToList(); if (got.Count < p.Whole("least") || got.Count > p.Whole("most") || got.Any(x => x.n < LootBoxes.CountOf(ids[x.item]).x || x.n > LootBoxes.CountOf(ids[x.item]).y)) rule = false; }
                Check(rule, $"kind {kind}: 3000 boxes of seed 1 all keep the tables' counts"); Say($"  a box of kind {kind} holds on average: {string.Join(", ", all.SelectMany(c => c).GroupBy(x => x.item).OrderBy(g => g.Key).Select(g => $"{g.Sum(x => x.n) / 3000f:0.00} {g.Key}"))}");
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

        // BOX-RULES-1 (box.world_rules on): nothing is laid for the crash. No first box round him; every box off the ground the wreck lies on; the same boxes wherever the crash is said to be; one of the start biome's own holds the first box's things
        // and gives them; a biome's fewest are met by the land alone; open after a load
        static IEnumerator Rules(TerrainOne t, Expedition ex, OneRig one, ItemsRig items, LoopInventory inv)
        {
            var cp = Expedition.CrashPlace != null ? Expedition.CrashPlace() : (false, null); Check(cp.Item1 && cp.Item2.HasValue, "the crash world tells the camp where he wakes"); if (!cp.Item2.HasValue) yield break; var wake = cp.Item2.Value; float tw = Time.time; while (!ex.World.Laid && Time.time - tw < 90f) yield return null; yield return Secs(3f);
            var sites = ex.World.Sites.ToList(); Check(ex.World.Laid && sites.Count > 0, $"the world's boxes are laid: {sites.Count}"); foreach (var n in ex.World.Note) Say("  " + n); if (sites.Count == 0) yield break;
            Check(ex.Loot == null && !ex.HumSource && !Object.FindObjectsByType<Transform>(FindObjectsSortMode.None).Any(x => x.name == "Buried box" && Flat(x.position, wake) < 200f), "no first box is laid round the crash"); Check(Expedition.WreckGround != null, "the crash tells the camp the ground it lies on");
            float off = ex.settings.boxWreckOffM; var wreck = Expedition.WreckGround(off); int cells = 0; for (int x = -300; x <= 300; x += 5) for (int z = -300; z <= 300; z += 5) if (wreck(new Vector2(wake.x + x, wake.z + z))) cells++; Say($"  the wreck's ground with {off:0} m round it: {cells * 25} m2; the nearest box to where he wakes: {sites.Min(q => Flat(q.At, wake)):0} m");
            Check(cells > 100 && cells < 10000 && !sites.Any(q => wreck(new Vector2(q.At.x, q.At.z))), "every box is off it"); float close = sites.Where(q => !q.Forced).SelectMany(q => sites.Where(o => o.Id < q.Id && !o.Forced).Select(o => Flat(o.At, q.At))).DefaultIfEmpty(9999f).Min(); Check(close >= 599f, $"no two boxes nearer than the row's 600 m ({close:0} m)");
            string kind = ex.settings.boxKind, start = BoxSites.StartBiome; var first = sites.Where(q => q.Kind == kind).ToList(); Check(first.Count == 1 && first[0].Biome == start, $"one box holds the first box's things, in {start}: {string.Join(", ", first.Select(q => $"box {q.Id} in {q.Biome}, {Flat(q.At, wake):0} m from where he wakes"))}"); if (first.Count != 1) yield break;
            var bi = TableReader.Get("box_biomes").Rows; var ki = TableReader.Get("box_kinds").Rows; string Names(List<BoxSite> l) => string.Join(";", l.Select(q => $"{q.Id} {q.Kind} {q.At.x:0.0} {q.At.z:0.0}")); string now = Names(sites);
            Check(Names(BoxSites.Pick(t.Gen, t.Seed, Vector2.zero, bi, ki, null, wreck, kind, start)) == now, "told another crash place, the rule lays the same boxes"); Check(Names(BoxSites.Pick(t.Gen, t.Seed + 1, Vector2.zero, bi, ki, null, wreck, kind, start)) != now, "another seed's number on this land lays others");
            var spec = TableReader.Spec("box_biomes"); var lines = File.ReadAllLines(Path.Combine(TableReader.Dir, "box_biomes.csv")).Select(s => { var c = s.Split(','); if (c[0] == start) { c[2] = "12"; c[6] = "4000"; } return string.Join(",", c); }); var tb = TableReader.Parse(spec, string.Join("\n", lines), "box_biomes.csv"); var many = BoxSites.Pick(t.Gen, t.Seed, Vector2.zero, tb.Rows, ki, null, wreck, kind, start);
            int inStart = many.Count(q => q.Biome == start), forced = many.Count(q => q.Forced); Check(!tb.Refused && inStart >= 12 && forced > 0 && !many.Any(q => wreck(new Vector2(q.At.x, q.At.z))), $"FORCED table, at least 12 in {start} and 4000 m apart, so the distance leaves no room: {inStart} laid, {forced} of them by the fewest rule, all off the wreck, the nearest two {many.SelectMany(q => many.Where(o => o.Id < q.Id).Select(o => Flat(o.At, q.At))).Min():0} m apart");
            // only said: what of the old camp still stands in the crash world, 15 s and more after the start (the Lead's list, 31 Dec)
            { while (Time.timeSinceLevelLoad < 20f) yield return null; var camp = Object.FindAnyObjectByType<CampRig>(); var axe = Object.FindAnyObjectByType<WoodAxe>(); var light = GameObject.Find("Far light"); int Left(List<WoodAxe.Standing> l) => l.Count(x => x != null && x.Go && axe && axe.Trees.Contains(x));
              if (camp) Say($"  the old camp, {Flat(camp.HomeAt, wake):0} m from where he wakes: burnt trees standing {Left(camp.Burnt)} of {camp.Burnt.Count}, big trees {Left(camp.Bigs)} of {camp.Bigs.Count}, its lying tree {(camp.Lying != null ? "is there" : "is gone")}, stones {camp.Stones.Count(x => x && x.gameObject.activeInHierarchy)} of {camp.Stones.Count}"); Say($"  the far light {(light && light.activeInHierarchy ? $"stands {Flat(light.transform.position, wake):0} m from where he wakes" : "is not there")}; the maze's boulders: {Object.FindObjectsByType<Transform>(FindObjectsSortMode.None).Count(x => x.name.ToLower().Contains("maze"))} things with that name; dead soldiers: {(FrozenDead.I ? FrozenDead.I.Bodies.Count : 0)}, the nearest {(FrozenDead.I && FrozenDead.I.Bodies.Count > 0 ? FrozenDead.I.Bodies.Min(x => Flat(x.At, wake)) : -1f):0} m from where he wakes"); }
            // he goes to it and opens it with F
            GateInput.Begin(); yield return Secs(0.5f); var site = first[0]; IEnumerator Far(Vector3 at, System.Func<bool> there) { float tf = Time.time, okT = -1f; while ((okT < 0f || Time.time - okT < 3f) && Time.time - tf < 90f) { one.Move.Place(new Vector3(at.x, t.Gen.Height(at.x, at.z) + 1.5f, at.z), 0f); if (okT < 0f && there()) okT = Time.time; yield return null; } one.Move.Place(new Vector3(at.x, t.Ground.SurfaceHeight(at.x, at.z), at.z), 0f); yield return Secs(1f); } // FORCED: held in the air until the ground is under him; let go at once he fell 22 m and died
            yield return Far(site.At + Vector3.right * 6f, () => ex.World.HasBody(site.Id)); var b = ex.World.BoxOf(site.Id); Check(b != null && ex.World.HasBody(site.Id), "near it, it has a body"); if (b == null) yield break;
            for (int k = 0; k < 8 && !b.Open; k++)
            { // ONE-F-1: a side where F is the box's
                var dir = Quaternion.Euler(0f, k * 45f, 0f) * Vector3.left; var s2 = b.At - dir * 2f; one.Move.Place(new Vector3(s2.x, t.Ground.SurfaceHeight(s2.x, s2.z), s2.z), Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg); yield return Secs(1.5f); yield return GateInput.LookAt(t.Camera, b.At + Vector3.up * 0.4f); yield return Secs(0.3f); if (!FKey.Owned) continue;
                for (int n = 0; n < 2 && !b.Open; n++) { float th = Time.time; GateInput.Hold(Key.F, true); while (!b.Open && Time.time - th < 20f) yield return null; GateInput.Hold(Key.F, false); yield return Secs(1.5f); if (!b.Open) yield return GateInput.LookAt(t.Camera, b.At + Vector3.up * 0.4f); }
            }
            string got = Words(Lying(items, site.Id).Select(x => x.Id)), want = Arg("-blWant") ?? "lens:1;power_cell:2;wire:2"; Check(b.Open && got == want, $"dug out and opened with F it dropped {got}; wanted {want}");
            string dir2 = Path.Combine(Application.temporaryCachePath, "boxloot"); Directory.CreateDirectory(dir2); string open = Path.Combine(dir2, "rules.bin"); Say("  " + one.SaveDebug(open)); yield return Secs(0.5f); foreach (var x in Lying(items, site.Id)) items.Take(x); yield return Secs(0.3f); Say("  " + one.LoadDebug(open)); yield return Secs(3f);
            Check(b.Open && Words(Lying(items, site.Id).Select(x => x.Id)) == got && Names(ex.World.Sites.ToList()) == now, $"after a load it is open, there lie {Words(Lying(items, site.Id).Select(x => x.Id))}, and the boxes are the same");
        }

        static IEnumerator Run()
        {
            TerrainOne t = null; Expedition ex = null; OneRig one = null; ItemsRig items = null; LoopInventory inv = null;
            while (true)
            {
                t = Object.FindAnyObjectByType<TerrainOne>(); ex = Object.FindAnyObjectByType<Expedition>(); one = Object.FindAnyObjectByType<OneRig>(); items = Object.FindAnyObjectByType<ItemsRig>(); inv = Object.FindAnyObjectByType<LoopInventory>();
                if (t && t.Ready && ex && ex.MazeN > 0 && one && one.Ready && items && inv && inv.Inv != null && blackUp != null && !(bool)blackUp.GetValue(null)) break; yield return null;
            }
            if (Has("-blRules") || BoxSites.WorldRules) { Check(BoxSites.WorldRules && LootBoxes.On, "box.world_rules and box.loot are on"); yield return Rules(t, ex, one, items, inv); yield break; }
            var box = ex.BoxAt; bool there = ex.HumSource; // as the black lifts, before any wait
            yield return Secs(3f); var p = t.Player.transform; var cp = Expedition.CrashPlace != null ? Expedition.CrashPlace() : (false, null); Check(LootBoxes.On == on, $"box.loot is {(LootBoxes.On ? "on" : "off")}"); Check(cp.Item1 && cp.Item2.HasValue, "the crash world tells the camp where he wakes"); if (!cp.Item2.HasValue) yield break; var wake = cp.Item2.Value; float d = Flat(box, wake);
            Say($"  world made on seed {t.Seed}; he stands {Flat(p.position, wake):0.0} m from where he wakes ({wake.x:0.00}, {wake.z:0.00}); the box at ({box.x:0.00}, {box.y:0.00}, {box.z:0.00}), {d:0.0} m from it. {ex.BoxSpotNote}"); Check(there, "the box stood there as the black lifted");
            if (on) { Check(d >= 59.9f && (d <= 100.1f || warns.Any(w => w.Contains("widened"))), $"{d:0.0} m from where he wakes: in the 60 to 100 m ring, or further out with a warning ({warns.Count})"); Check(ex.Boxes && ex.Loot != null, "the box is one of the world's loot boxes"); Tables(ex.settings.boxKind); float tw = Time.time; while (!ex.World.Laid && Time.time - tw < 60f) yield return null; Check(ex.World.Laid && ex.World.Sites.Count > 0, $"the world's boxes are laid {Time.time - tw:0.0} s later: {ex.World.Sites.Count}, {ex.World.Bodies} with a body now"); foreach (var n in ex.World.Note) Say("  " + n);
                foreach (var q in ex.World.Sites) { float c = Flat(q.At, wake), o = ex.World.Sites.Where(x => x.Id != q.Id).Select(x => Flat(x.At, q.At)).DefaultIfEmpty(9999f).Min(); if (!q.Forced && (c < 300f || o < 600f) && !ex.World.Sites.Any(x => x.Forced && Flat(x.At, q.At) < 600f)) Check(false, $"box {q.Id} is {c:0} m from the crash, {o:0} m from the next"); } if (ex.World.Sites.Count > 0) Say($"  the nearest to the crash: {ex.World.Sites.Min(x => Flat(x.At, wake)):0} m"); }
            else { Check(!ex.Boxes && ex.Loot == null, "no loot box code runs"); foreach (var r in TableReader.Get("box_items").Rows) if (items.Table.Row(r.Text("item")) != null && r.Text("item") != null) Say($"  {r.Text("item")} has a row in the item table"); }
            if (placeOnly) yield break;
            string dir = Path.Combine(Application.temporaryCachePath, "boxloot"); Directory.CreateDirectory(dir); string shut = Path.Combine(dir, "shut.bin"), open = Path.Combine(dir, "open.bin"); int Free() => inv.Inv.Slots.Count(s => s.Empty);
            if (on) { Say("  " + one.SaveDebug(shut) + " (box shut)"); yield return Secs(0.5f); }
            if (Arg("-blFind") != null)
            { // how a new player could notice the first box: its steam from where he wakes and nearer on the straight line, and from 60 and 30 m in twelve directions; calm (foggy) noon, dusk and night. Only said, nothing is demanded
                var ck = one.Clock.S; float was = one.Clock.T; var cam = t.Camera.Cam; Vector3 Eye(Vector3 q) { q.y = t.Ground.SurfaceHeight(q.x, q.z) + 2.2f; return q; } bool Sees(Vector3 e) { for (float m = 0.03f; m < 0.98f; m += 0.02f) { var o = Vector3.Lerp(e, box + Vector3.up * 1.5f, m); if (t.Gen.Height(o.x, o.z) > o.y) return false; } return true; }
                Say($"  FORCED: calm weather, three hours; the hum is heard to {ex.settings.humHeardM:0} m; the ground lets him see 1.5 m over the box from where he wakes: {Sees(Eye(wake))}");
                foreach (var (tag, ct) in new[] { ("noon", GE.Survival.One.DayClock.DayS(ck) * 0.5f), ("dusk", GE.Survival.One.DayClock.DayS(ck) - GE.Survival.One.DayClock.TurnS(ck) * 0.5f), ("night", GE.Survival.One.DayClock.DayS(ck) + GE.Survival.One.DayClock.NightS(ck) * 0.25f) })
                {
                    one.Clock.Set(ct); one.Snow.SetWeatherNow(GE.Survival.Snow.WeatherKind.Calm); yield return Secs(10f);
                    foreach (float m in new[] { d, 60f, 40f, 25f }) { if (m > d) continue; var e = Eye(Vector3.Lerp(box, wake, m / d)); Say($"  first box, {tag} {one.Clock.Face}, {m:0} m on the way from where he wakes, open line {Sees(e)}: {Steam(cam, e, box, Arg("-blFind").Replace(".png", $"_{tag}_{m:0}.png"), out _, out _, out _)}"); }
                    foreach (float m in new[] { 60f, 30f }) { int line = 0, seen = 0; for (int k = 0; k < 12; k++) { var e = Eye(box + Quaternion.Euler(0f, k * 30f, 0f) * Vector3.forward * m); if (Sees(e)) line++; Steam(cam, e, box, Path.Combine(Application.temporaryCachePath, "boxfind.png"), out int n2, out _, out _); if (n2 >= 100) seen++; } Say($"  first box, {tag}, {m:0} m off in 12 directions: the ground leaves the line open in {line}, its steam changes 100 picture points or more in {seen}"); }
                }
                one.Clock.Set(was); yield return Secs(3f);
            }
            if (WillAct.SwitchOn) LookOn();
            GateInput.Begin(); yield return Secs(0.5f); var dirTo = new Vector3(box.x - p.position.x, 0f, box.z - p.position.z).normalized; IEnumerator By(Vector3 at, float m) { var s2 = at - dirTo * m; one.Move.Place(new Vector3(s2.x, t.Ground.SurfaceHeight(s2.x, s2.z), s2.z), Mathf.Atan2(dirTo.x, dirTo.z) * Mathf.Rad2Deg); yield return Secs(1.5f); }
            IEnumerator OpenAt(Vector3 at, System.Func<bool> isOpen) { yield return By(at, 2f); yield return GateInput.LookAt(t.Camera, at + Vector3.up * 0.4f); float th = Time.time; bool Bare() => t.Ground.SnowDepth(at.x, at.z) - ex.settings.boxSize.y < -0.1f; for (int n = 0; n < 2 && !isOpen(); n++) { GateInput.Hold(Key.F, true); while (!isOpen() && !(n == 0 && Bare()) && Time.time - th < 60f) yield return null; if (isOpen()) yield return Secs(1.5f); GateInput.Hold(Key.F, false); yield return Secs(0.5f); if (n == 0 && !isOpen()) yield return GateInput.LookAt(t.Camera, at + Vector3.up * 0.4f); } }
            IEnumerator Open() => OpenAt(box, () => ex.BoxOpen);
            // FORCED: set down far off; the land's window comes to him
            IEnumerator Far(float x, float z, System.Func<bool> there2) { one.Move.Place(new Vector3(x, t.Gen.Height(x, z) + 1.5f, z), 0f); float tf = Time.time; while (!there2() && Time.time - tf < 90f) yield return null; yield return Secs(2f); }
            // ONE-F-1: one F, one prompt: looking at a stone by the box F is the stone's; looking at the box it is the box's and the bag takes nothing
            var stone = items.ByHand.Where(x => x && Flat(x.transform.position, box) < 3f).OrderBy(x => Flat(x.transform.position, box)).FirstOrDefault(); Check(stone, "a loose stone lies by the box");
            if (stone) { var sp = stone.transform.position; dirTo = Vector3.Cross(Vector3.up, sp - box).normalized; yield return By(sp, 1.2f); yield return GateInput.LookAt(t.Camera, sp); yield return Secs(0.3f); bool boxHas = FKey.Owned; int st0 = inv.Inv.Total; yield return GateInput.Tap(Key.F); yield return Secs(0.6f); Check(!boxHas && !ex.BoxAimed && inv.Inv.Total == st0 + 1, $"he looks at the stone, {Flat(sp, box):0.0} m from the box: F is the stone's ({(boxHas ? "the box says it has F" : "the box is silent")}), a tap takes it ({st0} to {inv.Inv.Total} in the pack)"); dirTo = new Vector3(box.x - p.position.x, 0f, box.z - p.position.z).normalized; }
            int byHand0 = items.ByHand.Count, free0 = Free(), pack0 = inv.Inv.Total; int Parts() => TableReader.Get("box_items").Rows.Select(r => r.Text("item")).Distinct().Sum(k => inv.Inv.CountOf(k)); int parts0 = Parts(); Say("  FORCED: he is put 2 m from the box; warmth and health held full");
            // ONE-F-1: with a stone nearer his aim F is the stone's, so he stands on a side where the box has F (a forest has stones all round it)
            var side0 = dirTo; for (int k = 0; k < 8; k++) { dirTo = Quaternion.Euler(0f, k * 45f, 0f) * side0; yield return By(box, 2f); yield return GateInput.LookAt(t.Camera, box + Vector3.up * 0.4f); yield return Secs(0.3f); bool has = FKey.Owned && ex.BoxAimed; var aimedAt = inv.ItemAimed(out float cost); Say($"  side {k * 45} deg: F is {(has ? "the box's" : "not the box's")}; the bag's aim: {(aimedAt ? $"{aimedAt.Id} {Flat(aimedAt.transform.position, box):0.0} m from the box, cost {cost:0.0}" : "nothing")}"); if (has) break; }
            Check(FKey.Owned && ex.BoxAimed, "there is a side of the box where F is the box's"); pack0 = inv.Inv.Total;
            yield return Open(); Check(inv.Inv.Total == pack0, $"F held on the box took nothing into the pack ({pack0}, {inv.Inv.Total})"); Check(ex.BoxOpen, $"dug out and opened with F held, F kept down 1.5 s more ({ex.FScoops} scoops)");
            if (!on) { Check(items.ByHand.Count + inv.Inv.Total == byHand0 + pack0 && items.ByHand.Count <= byHand0 && Parts() == parts0, $"off: the box is empty: ground and pack together {byHand0}+{pack0} before, {items.ByHand.Count}+{inv.Inv.Total} after (his F also lifts a loose stone at his feet); box parts in the pack {parts0}, {Parts()}"); yield break; }
            var a = Lying(items, 0); string got = Words(a.Select(x => x.Id)), want = Arg("-blWant") ?? "lens:1;power_cell:2;wire:2"; Check(got == want, $"the first box dropped {got}; wanted {want}"); Check(Parts() == parts0, $"none of the box's things went into the pack by itself ({parts0} parts before, {Parts()} after; free places {free0}, {Free()}: his F also lifts a loose stone at his feet)");
            foreach (var x in a) { float h = x.transform.position.y - t.Ground.SurfaceHeight(x.At.x, x.At.y); Check(Flat(x.transform.position, box) < 2.2f && Mathf.Abs(h) < 0.25f, $"{x.Id} lies {Flat(x.transform.position, box):0.0} m from the box, {h * 100f:0} cm over the snow"); }
            // one thing picked up by his own F
            if (a.Count > 0)
            {
                var one1 = a.OrderBy(x => x.Id, System.StringComparer.Ordinal).Last(); string id1 = one1.Id; int had = inv.Inv.CountOf(id1), lay = a.Count(x => x.Id == id1); var spot = one1.transform.position; dirTo = (spot - box); dirTo.y = 0f; dirTo = -dirTo.normalized; yield return By(spot, 1.1f); yield return GateInput.LookAt(t.Camera, spot); yield return GateInput.Tap(Key.F); yield return Secs(0.6f);
                Check(inv.Inv.CountOf(id1) == had + 1 && Lying(items, 0).Count(x => x.Id == id1) == lay - 1, $"F picks up the {id1}: {inv.Inv.CountOf(id1)} in the pack; still on the ground: {Words(Lying(items, 0).Select(x => x.Id))}");
            }
            if (ex.Loot == null) yield break; // no first box: said above
            string left0 = Words(Lying(items, 0).Select(x => x.Id));
            // the second box: the world's nearest, a real one with its own body, kilometres from any set-up of this check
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
            yield return Far(site.At.x + 25f, site.At.z, () => ex.World.HasBody(id2)); Check(ex.World.HasBody(id2) && b2 != null, $"near it, it has a body ({ex.World.Bodies} bodies in the world)"); if (!ex.World.HasBody(id2)) yield break; Say($"  the first box's things while its ground is away: {Lying(items, 0).Count} objects");
            dirTo = Vector3.left; yield return OpenAt(b2.At, () => b2.Open); var two = Lying(items, id2); string left1 = Words(two.Select(x => x.Id)), pick2 = Pick(site.Kind, t.Seed, id2); Check(b2.Open && two.Count > 0 && left1 == pick2, $"the second box ({site.Kind}), dug out and opened with F, dropped {left1}; the seed's pick is {pick2}");
            Say("  " + one.SaveDebug(open) + $" (both open, on the ground: {left0} and {left1})"); yield return Secs(0.5f);
            foreach (var x in Lying(items, id2)) items.Take(x); yield return Secs(0.3f); Check(Lying(items, id2).Count == 0, "FORCED: the second box's things taken after the save");
            for (int k = 0; k < 2; k++) { Say("  " + one.LoadDebug(open)); yield return Secs(3f); Check(ex.Boxes.Reloads > k && b2.Open && Words(Lying(items, id2).Select(x => x.Id)) == left1, $"load {k + 1}: the second box is open ({b2.Open}) and there lie {Words(Lying(items, id2).Select(x => x.Id))}"); Check(ex.World.LooksOpen(id2), $"load {k + 1}: its lid is up, {Time.time:0} s into the run"); }
            yield return Far(box.x + 20f, box.z, () => ex.Loot.Here); Check(ex.BoxOpen && Words(Lying(items, 0).Select(x => x.Id)) == left0, $"back at the first box after the load: open ({ex.BoxOpen}), there lie {Words(Lying(items, 0).Select(x => x.Id))}; left were {left0}, the picked-up one is not back");
            Say("  " + one.LoadDebug(shut)); yield return Secs(3f); Check(!ex.BoxOpen && !b2.Open && Lying(items, 0).Count + Lying(items, id2).Count == 0, $"the save from before the opening: both shut ({!ex.BoxOpen}, {!b2.Open}), things on the ground {Lying(items, 0).Count + Lying(items, id2).Count}");
            dirTo = new Vector3(box.x - p.position.x, 0f, box.z - p.position.z).normalized; yield return Open(); Check(ex.BoxOpen && Words(Lying(items, 0).Select(x => x.Id)) == want, $"opened again it gives the same: {Words(Lying(items, 0).Select(x => x.Id))}");
            if (WillAct.SwitchOn) { yield return LookSoldier(t, Far, (at, m) => { dirTo = lookSide; return By(at, m); }); LookEnd(); }
        }
    }
}
