using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using GE.Survival.Camp;
using GE.Survival.CrashWatch;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.LoopScene.EditorTools;
using GE.Survival.One;
using GE.Survival.Terrain;
using GE.Survival.Thaw;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.Place.EditorTools
{
    // PLACE-4 in a real start of the forest.
    //   -executeMethod GE.Survival.Place.EditorTools.PlaceLandCheck.RunAndQuit -pbOut <file> [-pbSeed n] -plMode off|on|run|tuned [-plSave <file>] -mySwitches <file with land.biomes_by_land,1 and, but for off, place.fill,1>
    //   off    the switch does nothing: no object, no byte in the save, the forest has the crash's own answer. Saves the world to -plSave
    //   on     the calls, a page asked too early, take and come back, save and load. Saves the world to -plSave and what he saw beside it
    //   tuned  a start with ANOTHER places_fill.csv (the caller changed the file) that loads the save of "on" (or of "off"): what he had seen stands as it stood
    //   run    2 km over the land, 10 m/s, every frame timed. With the switch off it is the measure to compare with
    //   felled a tree he felled and one the axe holds, beside a place another sheet has not: to that sheet's world and back by a load, neither is there twice and the felled one stays gone
    //   thaw   with thaw.sites on too: the frozen things lie at the land's places; a real fire on one, one half thawed, one emptied; save, load; its days (given by hand), and it is back elsewhere
    // Forced by the check: he is carried and kept in health; days pass by nothing here.
    public static class PlaceLandCheck
    {
        static string file, mode, save; static int bad, lastF, seedWas; static double t0; static readonly Stack<IEnumerator> run = new Stack<IEnumerator>(); static readonly List<string> errors = new List<string>(); static TerrainOne T; static OneRig O; static ColdBody cold;
        static string Arg(string n) { var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, n); return i >= 0 && i + 1 < a.Length ? a[i + 1] : null; }
        static void Say(string s) { Debug.Log("PLC " + s); File.AppendAllText(file, s + "\n"); }
        static void Check(bool ok, string s) { if (!ok) bad++; Say((ok ? "PASS " : "FAIL ") + s); }
        static void Heard(string m, string st, LogType t) { if (t == LogType.Error || t == LogType.Exception || t == LogType.Assert) errors.Add(m); }
        public static void RunAndQuit()
        {
            file = Path.GetFullPath(Arg("-pbOut")); File.Delete(file); mode = Arg("-plMode"); save = Arg("-plSave"); var land = LoopSceneTools.Land(); seedWas = land.seed; land.seed = int.TryParse(Arg("-pbSeed"), out int sd) ? sd : 1; land.shape.valley.land12k = land.shape.valley.deadForest = true;
            Say($"=== {mode}, seed {land.seed} ==="); Application.logMessageReceived += Heard; t0 = EditorApplication.timeSinceStartup; run.Push(All()); EditorApplication.update += Step; EditorApplication.delayCall += SleeperStart.Play;
        }
        static void Done()
        {
            EditorApplication.update -= Step; Application.logMessageReceived -= Heard; var land = LoopSceneTools.Land(); land.seed = seedWas; land.shape.valley.land12k = land.shape.valley.deadForest = false; SleeperStart.Set(false);
            Check(errors.Count == 0, $"no error in the log ({errors.Count})"); foreach (var e in errors.Take(8)) Say("  " + e); Say(bad == 0 ? "PASS" : $"{bad} red"); EditorApplication.Exit(bad == 0 ? 0 : 1);
        }
        static void Step()
        {
            if (EditorApplication.timeSinceStartup - t0 > 1200) { Check(false, "timeout"); Done(); return; } if (!EditorApplication.isPlaying || Time.frameCount == lastF) return; lastF = Time.frameCount; if (cold) cold.Health = 100f;
            try { if (run.Count == 0) { Done(); return; } var e = run.Peek(); if (!e.MoveNext()) run.Pop(); else if (e.Current is IEnumerator inner) run.Push(inner); } catch (System.Exception x) { Check(false, "exception " + x); Done(); }
        }
        static IEnumerator Frames(int n) { for (int k = 0; k < n; k++) yield return null; }
        static Vector2 Me { get { var p = T.Player.transform.position; return new Vector2(p.x, p.z); } }
        static void To(Vector2 p) { var d = p - Me; T.Player.Teleport(new Vector3(p.x, T.Ground.SurfaceHeight(p.x, p.y) + 0.05f, p.y), Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg); }
        static IEnumerator GoTo(Vector2 to, float ms) { while ((to - Me).magnitude > 1f) { var d = to - Me; To(Me + d.normalized * Mathf.Min(ms * Mathf.Min(Time.deltaTime, 0.05f), d.magnitude)); yield return null; } yield return Trees(); }
        static readonly List<ForestTree> near = new List<ForestTree>();
        static bool Seen(float m) { near.Clear(); var V = DeadForestView.I; return V && V.Near(Me.x, Me.y, m, near); }
        static IEnumerator Trees() { yield return Frames(20); int k = 0; while (!Seen(130f) && k++ < 3000) yield return null; Check(k < 3000, $"the trees round him stand: {near.Count} within 130 m"); }
        static string Cells() => string.Join("\n", near.Select(t => $"{t.Cell.x} {t.Cell.y}").OrderBy(s => s));
        static readonly string[] Kinds = { "machine", "soldier", "crate", "berry_bush" };
        static List<PlaceSpot> Near(string kind, float m) { var l = new List<PlaceSpot>(); return PlaceLand.Laid(kind, new Rect(Me.x - m, Me.y - m, 2f * m, 2f * m), l) ? l : null; }
        static string Laid(float m) => string.Join("\n", Kinds.SelectMany(k => Near(k, m).Where(s => (s.At - Me).magnitude < m).Select(s => $"{k} {s.Id}")).OrderBy(s => s));
        static float Room(string kind) { var r = GE.Survival.Core.TableReader.Get("places_fill"); foreach (var q in r.Rows) if (q.Id == kind) return q.Number("foot_m") + q.Number("walk_m"); return 0f; }
        static void Clear(string where) { int n = 0, in_ = 0; foreach (var k in Kinds) foreach (var s in Near(k, 130f)) if ((s.At - Me).magnitude < 125f) { n++; foreach (var t in near) if ((t.Pos - s.At).magnitude < Room(k)) in_++; } Check(in_ == 0, $"{where}: {n} places within 125 m, {in_} trees drawn in them"); }
        static bool InSave(string path) { var b = File.ReadAllBytes(path); var k = System.Text.Encoding.UTF8.GetBytes("places"); for (int i = 0; i + k.Length < b.Length; i++) { int j = 0; while (j < k.Length && b[i + j] == k[j]) j++; if (j == k.Length && b[i - 1] == k.Length) return true; } return false; }
        static IEnumerator All()
        {
            var black = typeof(CrashWatchRig).Assembly.GetType("GE.Survival.CrashWatch.CrashWatchRestart").GetProperty("BlackUp", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            while (!T || !T.Ready || (bool)black.GetValue(null)) { if (!T) T = Object.FindAnyObjectByType<TerrainOne>(); yield return null; }
            O = Object.FindAnyObjectByType<OneRig>(); cold = Object.FindAnyObjectByType<ColdBody>(); foreach (var f in Object.FindObjectsByType<FallHurt>(FindObjectsSortMode.None)) Object.DestroyImmediate(f); yield return Trees(); bool on = PlaceSwitch.Fill; Check(on == PlaceLand.On, $"the switch is {(on ? "on" : "off")}, the places are {(PlaceLand.On ? "there" : "not there")}"); if (on) Say("  " + PlaceLand.Said);
            if (mode == "off") yield return Off(); else if (mode == "on") yield return On(); else if (mode == "tuned") yield return Tuned(); else if (mode == "felled") yield return Felled(); else if (mode == "thaw") yield return Thaw(); else yield return Run();
        }
        static IEnumerator Off()
        {
            Check(!Object.FindAnyObjectByType<PlaceLandRig>(), "no object of it in the world"); var c = CrashLayout.Current; var keep = T.Gen.Valley.Forest.KeepFree; Check(keep == null || keep.Target == null || !(keep.Target.GetType().FullName ?? "").Contains("PlaceLand"), "the forest asks the crash alone"); Check(PlaceLand.Laid("soldier", new Rect(0, 0, 1, 1), new List<PlaceSpot>()) == false, "a call says no");
            Say("  " + O.SaveDebug(save)); Check(!InSave(save), "nothing of it in the save"); File.WriteAllText(save + ".trees", Cells()); File.WriteAllText(save + ".laid", ""); yield break;
        }
        static System.Func<float, float, bool> PlaceShadowForest() => PlaceShadow.Forest(T.Gen);
        static IEnumerator On()
        {
            int k = 0; while (Near("soldier", 100f) == null && k++ < 600) yield return null; Check(k < 600, $"the first call is answered after {k} frames"); Clear("at the start");
            // a page asked before it is made
            var land = LandBiome.Box(T.Gen.Valley); object Own(string n) => typeof(PlaceLand).GetField(n, BindingFlags.Static | BindingFlags.NonPublic).GetValue(null);
            // what must lie there, worked out here by a fill of its own, never by the pages: at the ground 1800 m towards the land's middle, and at the first ground 1800 m away that has soldiers
            var own = ((System.Func<string, List<PlaceFill>>)Own("make"))((string)Own("sheet")).Find(q => q.Rule.Id == "soldier"); var lost = (System.Func<PlaceFill, Vector2, bool>)Own("lost"); var onGround = PlaceShadowForest(); HashSet<int> Must(Rect q) => new HashSet<int>(own.In(q).Where(o => own.Laid(o) && !lost(own, o.At)).Select(o => o.Id));
            Rect Round(Vector2 q) => new Rect(q.x - 100f, q.y - 100f, 200f, 200f); int Wood(Rect q) { int n = 0; for (int i = 0; i < 100; i++) if (onGround(q.x + 10f + 20f * (i % 10), q.y + 10f + 20f * (i / 10))) n++; return n; } var to0 = (land.center - Me).normalized; var area0 = Round(Me + to0 * 1800f); var area = area0;
            for (int i = 0; i < 24 && Must(area).Count == 0; i++) { float an = (i + 1) * 15f * Mathf.Deg2Rad; var q = Me + new Vector2(to0.x * Mathf.Cos(an) - to0.y * Mathf.Sin(an), to0.x * Mathf.Sin(an) + to0.y * Mathf.Cos(an)) * 1800f; if (land.Contains(q)) area = Round(q); } Say($"  towards the middle, 1800 m: {Wood(area0)} % forest, {Must(area0).Count} soldiers by the fill; asked at {area.center.x:0}, {area.center.y:0}: {Wood(area)} % forest, {Must(area).Count} soldiers"); var l = new List<PlaceSpot>(); long t = System.Diagnostics.Stopwatch.GetTimestamp(); bool at0 = PlaceLand.Laid("soldier", area, l); double ms = (System.Diagnostics.Stopwatch.GetTimestamp() - t) * 1000.0 / System.Diagnostics.Stopwatch.Frequency;
            Check(!at0 && l.Count == 0 && ms < 5.0, $"ground 1800 m away, not made: the call says \"not yet\" in {ms:0.00} ms"); float worst = 0f; int f = 0; while (!PlaceLand.Laid("soldier", area, l) && f++ < 5000) { worst = Mathf.Max(worst, Time.unscaledDeltaTime); yield return null; } Check(f < 5000 && l.Count > 0 && Must(area).SetEquals(l.Select(q => q.Id)), $"  {f} frames later it is there, just what the fill says ({l.Count} soldiers); the longest frame meanwhile {worst * 1000f:0} ms");
            // nearer: the first soldier, taken, saved, loaded, back elsewhere
            var all = Near("soldier", 400f); int g = 0; while (all == null && g++ < 3000) { yield return null; all = Near("soldier", 400f); } var s = all.OrderBy(q => (q.At - Me).magnitude).First(); yield return GoTo(s.At + new Vector2(3f, 0f), 20f); Clear("beside a soldier's place"); Seen(130f); string trees = Cells(), laid = Laid(125f);
            Say("  " + O.SaveDebug(save)); Check(InSave(save), "the save holds it"); File.WriteAllText(save + ".trees", trees); File.WriteAllText(save + ".laid", laid); File.WriteAllText(save + ".mine", $"soldier {s.Id}");
            PlaceLand.Take("soldier", s.Id); Check(!Laid(125f).Contains($"soldier {s.Id}"), "emptied, it is gone from the list"); var a = PlaceAnswer.NotYet; PlaceSpot to = default; int w = 0; while ((a = PlaceLand.NextSpare("soldier", s.Id, Me, 150f, out to)) == PlaceAnswer.NotYet && w++ < 5000) yield return null;
            Check(a == PlaceAnswer.Found && (to.At - Me).magnitude > 150f && to.Id != s.Id, $"it comes back {(to.At - s.At).magnitude:0} m away, after {w} frames"); PlaceLand.Settle("soldier", s.Id, to); string second = save + ".2"; Say("  " + O.SaveDebug(second)); yield return Frames(5);
            Say("  " + O.LoadDebug(save)); yield return Frames(5); yield return Trees(); Say("  " + PlaceLand.Said); Check(Laid(125f) == laid, "the first save: it lies there again"); Check(Cells() == trees, "  and the same trees stand");
            Say("  " + O.LoadDebug(second)); yield return Frames(5); yield return Trees(); Say("  " + PlaceLand.Said); Check(!Laid(125f).Contains($"soldier {s.Id}"), "the second save: gone here"); int m = 0; bool there = false; while (m++ < 5000 && !there) { l.Clear(); there = PlaceLand.Laid("soldier", new Rect(to.At.x - 1f, to.At.y - 1f, 2f, 2f), l); yield return null; } Check(l.Any(q => q.Id == to.Id), "  and there it lies"); Check(Cells() == trees, "  and the same trees stand");
            File.Copy(second, save + ".used", true);
        }
        static IEnumerator Tuned()
        {
            Say("  " + O.LoadDebug(save)); yield return Frames(5); yield return Trees(); Say("  " + PlaceLand.Said); Check(PlaceLand.I.Sheets == 2, $"the world knows {PlaceLand.I.Sheets} sheets"); string was = File.ReadAllText(save + ".trees"), laid = File.ReadAllText(save + ".laid"); Check(Cells() == was, $"the same {near.Count} trees stand as when it was saved"); int k = 0; while (Near("soldier", 130f) == null && k++ < 3000) yield return null;
            var now = Laid(125f).Split('\n').Where(s => s.Length > 0).ToList(); var old = laid.Split('\n').Where(s => s.Length > 0).ToList(); Check(old.All(now.Contains), $"all {old.Count} things he saw lie where they lay"); Say($"  new between them: {now.Count - old.Count(now.Contains)}");
            foreach (var s in now.Where(q => !old.Contains(q))) { var p = s.Split(' '); var at = PlaceFill.Where(int.Parse(p[1]), T.Gen.Valley.SpawnM); Check(!near.Any(t => (t.Pos - at).magnitude < Room(p[0])), $"  {p[0]} at {at.x:0}, {at.y:0}: no tree in it"); }
            // to ground he had not seen: the new numbers in full, no tree in a place
            var land = LandBiome.Box(T.Gen.Valley); yield return GoTo(Me + (land.center - Me).normalized * 600f, 20f); Clear("600 m on, ground he had not seen");
        }
        static object Priv(object o, string f) => o.GetType().GetField(f, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(o);
        static IEnumerator Felled()
        {
            var axe = Object.FindAnyObjectByType<WoodAxe>(); var wood = ForestWood.I; var V = DeadForestView.I; var real = (Dictionary<Vector2Int, WoodAxe.Standing>)Priv(wood, "real"); var hidden = (HashSet<Vector2Int>)Priv(V, "hidden"); var fallen = (HashSet<Vector2Int>)Priv(wood, "felled");
            int g = 0; List<PlaceSpot> all; while ((all = Near("soldier", 400f)) == null && g++ < 3000) yield return null; string mine = PlaceLand.I.SheetNow, other = mine.Replace("\nsoldier,-1,90,", "\nsoldier,-1,60,").Replace("\nsoldier,0,90,", "\nsoldier,0,60,"); Check(other != mine, "another sheet: soldiers 60 m apart"); if (other == mine) { Say(mine); yield break; }
            WoodAxe.Standing Up(PlaceSpot s, Vector2Int not) { WoodAxe.Standing b = null; float best = 9f; foreach (var kv in real) { float d = (new Vector2(kv.Value.At.x, kv.Value.At.z) - s.At).magnitude; if (kv.Key != not && !kv.Value.Falling && kv.Value.H > 2f && axe.Trees[0] != kv.Value && d < best) { best = d; b = kv.Value; } } return b; }
            Vector2Int CellOf(WoodAxe.Standing t) { foreach (var kv in real) if (kv.Value == t) return kv.Key; return new Vector2Int(int.MinValue, 0); }
            PlaceSpot at = default; WoodAxe.Standing cut = null, stay = null; Vector2Int cutC = default, stayC = default; var none = new Vector2Int(int.MinValue, 0);
            foreach (var s in all.OrderBy(q => (q.At - Me).magnitude).Take(8)) { yield return GoTo(s.At + new Vector2(2f, 0f), 20f); yield return Frames(120); cut = Up(s, none); if (cut == null) continue; cutC = CellOf(cut); stay = Up(s, cutC); if (stay == null) continue; stayC = CellOf(stay); at = s; break; }
            Check(stay != null, $"beside the soldier's place at {at.At.x:0}, {at.At.y:0} the axe holds two trees"); if (stay == null) yield break;
            axe.GateTree = cut; int k = 0; while (cut.Go && !cut.Falling && k++ < 80) { axe.Hit(cut.At + Vector3.up); float w = Time.time + 0.2f; while (Time.time < w) yield return null; } axe.GateTree = null; float till = Time.time + 6f; while (Time.time < till) yield return null; Check(fallen.Contains(cutC), $"one is felled, {k} blows");
            string Say2() { int a = 0; foreach (var t in axe.Trees) if (t.Go && (t.At - stay.At).sqrMagnitude < 0.04f) a++; near.Clear(); V.Near(Me.x, Me.y, 40f, near); int drawn = near.Count(t => t.Cell == stayC && !hidden.Contains(t.Cell)), stump = near.Count(t => t.Cell == cutC && !hidden.Contains(t.Cell)), held = axe.Trees.Count(t => t.Go && (t.At - cut.At).sqrMagnitude < 0.04f); return $"standing {a + drawn}, felled {stump + held}"; }
            var stayAt = stay.At; stay = new WoodAxe.Standing { At = stayAt }; Seen(130f); string trees = Cells(); Say("  before: " + Say2()); Check(Say2() == "standing 1, felled 0", "the standing one is there once, the felled one is gone"); Say("  " + O.SaveDebug(save)); yield return Frames(5); int was = V.TilesUp;
            PlaceLand.AsIf(other, Me); int left = V.TilesUp; yield return Trees(); yield return Frames(120); Seen(130f); int differ = Cells().Split('\n').Except(trees.Split('\n')).Count() + trees.Split('\n').Except(Cells().Split('\n')).Count(); Say($"  the other sheet's world: {was - left} of {was} tiles made again, {differ} trees differ; {Say2()}"); Check(differ > 0 && left > 0, "other trees stand there, and not every tile was made again"); Check(Say2().EndsWith("felled 0") && !Say2().StartsWith("standing 2"), "none twice, the felled one stays gone"); int inside = 0; foreach (var t in axe.Trees) if (t.Go && real.ContainsValue(t) && axe.Trees[0] != t && !t.Falling && PlaceLand.I.TreesOff(t.At.x, t.At.z)) inside++; Check(inside == 0, $"the axe holds no tree of the forest in a place ({inside})"); Clear("there");
            Say("  " + O.LoadDebug(save)); yield return Frames(5); yield return Trees(); yield return Frames(120); Seen(130f); Say("  " + PlaceLand.Said); Check(Cells() == trees, "loaded: the same trees as when it was saved"); Check(Say2() == "standing 1, felled 0", "  " + Say2() + ": neither is there twice, the felled one stays gone"); Clear("after the load");
        }
        static ThawWorld TW => CrashWatchThaw.World; static string Sites() => string.Join("\n", TW.Sites.Where(s => s.Thaw > 0f || s.Emptied).Select(s => $"{s.Kind.Id} {s.N} {s.Thaw:0.000} {s.Emptied} {string.Join(",", s.Left.Select(x => $"{x.word}:{x.n}"))}").OrderBy(s => s));
        static IEnumerator Wait(float sec) { float till = Time.time + sec; while (Time.time < till) yield return null; }
        static IEnumerator Beside(ThawSite s) { yield return GoTo(s.At + (Me - s.At).normalized * 4f, 20f); int k = 0; while (!CrashWatchThaw.Shown.Any(l => l.Site == s) && k++ < 1500) yield return null; yield return Wait(2f); To(s.At + (Me - s.At).normalized * 4f); yield return Wait(1f); }
        static IEnumerator Thaw()
        {
            var r = CrashWatchRig.I; int g = 0; while ((TW == null || CrashWatchSearch.I == null || !CrashWatchSearch.I.Laid || Near("soldier", 100f) == null) && g++ < 3000) yield return null; Check(CrashWatchThaw.On && TW != null && CrashWatchThaw.Fill, "the thaw world is up and asks the land"); if (TW == null) yield break; yield return Wait(1.5f);
            string Same() { int miss = 0, more = 0, hang = 0, tree = 0; foreach (var k in CrashWatchThaw.Kinds.Where(x => x.Model != "none")) { var lie = Near(k.Id, 139f).Where(q => (q.At - Me).magnitude < 135f).ToList(); miss += lie.Count(q => TW.Of(k, q.Id) == null); more += TW.Sites.Count(q => q.Kind == k && !q.Emptied && (q.At - Me).magnitude < 135f && !lie.Any(o => o.Id == q.N)); } Seen(130f);
                foreach (var l in CrashWatchThaw.Shown) { var z = l.Site.Kind.Size; for (int i = 0; i < 4; i++) { var c = l.Root.TransformPoint(new Vector3((i & 1) == 0 ? 0.5f * z.x : -0.5f * z.x, 0f, (i & 2) == 0 ? 0.5f * z.z : -0.5f * z.z)); if (c.y - 0.4f > r.GroundY(c.x, c.z)) hang++; } tree += near.Count(t => (t.Pos - l.Site.At).magnitude < Room(l.Site.Kind.Id)); } Check(miss == 0 && more == 0 && hang == 0 && tree == 0, $"round {Me.x:0}, {Me.y:0}: {TW.Sites.Count} sites are the land's own ({miss} missing, {more} too many), {CrashWatchThaw.Shown.Count} drawn, {hang} corners of ice hang, {tree} trees in them"); return ""; }
            Same(); var way = (LandBiome.Box(T.Gen.Valley).center - Me).normalized; yield return GoTo(Me + way * 250f, 20f); yield return Wait(1.5f); Same();
            // two of them that lie near each other, wherever the land has them: one gets a fire and is emptied, one is half thawed
            List<PlaceSpot> so = null, cr = null; g = 0; while (((so = Near("soldier", 600f)) == null || (cr = Near("crate", 600f)) == null) && g++ < 3000) yield return null; Check(so != null && cr != null, "the land 600 m round him is worked out"); if (so == null || cr == null) yield break;
            var two = so.Select(q => ("soldier", q)).Concat(cr.Select(q => ("crate", q))).ToList(); (string K, PlaceSpot S) pa = default, pb = default; float best = 110f; foreach (var x in two) foreach (var y in two) { if (x.Item1 == y.Item1 && x.Item2.Id == y.Item2.Id) continue; float d = (x.Item2.At - y.Item2.At).magnitude; if (d < best) { best = d; pa = x; pb = y; } }
            Check(best < 110f, $"of {so.Count} soldiers and {cr.Count} crates two lie {best:0} m apart: {pa.K} at {pa.S.At.x:0}, {pa.S.At.y:0} and {pb.K} at {pb.S.At.x:0}, {pb.S.At.y:0}"); if (best >= 110f) yield break;
            yield return GoTo(pa.S.At + (Me - pa.S.At).normalized * 4f, 20f); yield return Wait(1.5f); Same(); var a = TW.Sites.FirstOrDefault(q => q.Kind.Id == pa.K && q.N == pa.S.Id); var half = TW.Sites.FirstOrDefault(q => q.Kind.Id == pb.K && q.N == pb.S.Id); Check(a != null && half != null, "the thaw world has both"); if (a == null || half == null) yield break; var W = r.Fire.W;
            yield return Beside(a); var look = CrashWatchThaw.Shown.FirstOrDefault(l => l.Site == a); Check(look != null, $"{a.Kind.Id} at {a.At.x:0}, {a.At.y:0} stands before him"); if (look == null) yield break; var side = look.Root.right; var fs = look.Root.position + side * (0.5f * a.Kind.Size.x + 0.9f); fs.y = r.GroundY(fs.x, fs.z); var mine = new List<WoodPiece>();
            void Lay(string kind, float len, float deg, float off, float up) { var dir = new Vector3(Mathf.Cos(deg * Mathf.Deg2Rad), 0f, Mathf.Sin(deg * Mathf.Deg2Rad)); var p0 = fs + dir * off + Vector3.up * up; var p = W.Make(kind, 0.02f, p0 - dir * len * 0.5f, p0 + dir * len * 0.5f); W.Pieces.Add(p); r.Fire.PlaceAt(p, p0, dir, true); mine.Add(p); }
            for (int i = 0; i < 6; i++) Lay("twig", 0.5f, i * 60f + 20f, 0.12f, 0.05f); for (int i = 0; i < 6; i++) Lay("stick", 0.7f, i * 60f + 50f, 0.18f, 0.1f); for (int i = 0; i < 4; i++) Lay("log", 0.45f, i * 90f, 0.3f, 0.14f); foreach (var p in mine.Take(6)) W.Light(p, p.A, false);
            float till = Time.time + 60f; while (Time.time < till && a.Thaw < 0.02f) yield return null; Check(a.Thaw > 0f, $"a real fire melts it ({100f * a.Thaw:0.0} %)"); a.Thaw = 0.995f; till = Time.time + 60f; while (Time.time < till && !a.Thawed) yield return null; Check(a.Thawed && a.Left.Count > 0, $"thawed; in it {string.Join(", ", a.Left.Select(x => $"{x.word} x{x.n}"))}");
            float down = 0f; foreach (var p in mine) down = Mathf.Max(down, (new Vector2(p.Mid.x - fs.x, p.Mid.z - fs.z)).magnitude); Say($"  the ground there {T.Gen.SlopeDeg(a.At.x, a.At.y):0.0} degrees; the fire's farthest piece lies {down:0.0} m from its middle"); foreach (var p in mine) W.Pieces.Remove(p); yield return Wait(1.5f);
            Same(); var find = CrashWatchSearch.I; var spot = find.Spots.FirstOrDefault(x => x == look.Spot); Check(spot != null, "it is a place to search"); if (spot == null) yield break; a.Left.Clear(); find.Search(spot); yield return Wait(1.5f); Check(a.Emptied && !Near("soldier", 139f).Concat(Near("crate", 139f)).Any(q => q.Id == a.N) && CrashWatchThaw.Shown.Any(l => l.Site == a), "searched and emptied: the land counts it as taken, the empty one still stands there");
            yield return Beside(half); W.Pieces.Clear(); Check(TW.Warm(half, 9999f, true, 5f, 600f) == false && half.Thaw > 0f, "a second one is begun"); half.Thaw = 0.4f; Seen(130f); string trees = Cells(), sites = Sites(); double due = a.BackAtS, now = TW.NowS; Say("  " + sites.Replace("\n", " | ")); Check(sites.Split('\n').Length == 2, "two of them are changed"); Say("  " + O.SaveDebug(save)); yield return Frames(5);
            // its days pass; near him nothing changes, far from him it is gone and lies elsewhere
            TW.Step(due - now + 1.0, a.At, 140f); yield return Wait(1.5f); Check(TW.Of(a.Kind, a.N) == a && a.Emptied, "its days are over, he is near: it stays as it is"); var old = a.At; yield return GoTo(old + way * 200f, 20f); till = Time.time + 60f; while (Time.time < till && TW.Of(a.Kind, a.N) != null) yield return null;
            Check(TW.Of(a.Kind, a.N) == null && TW.Returned == 1, "he is 200 m off: the empty one is gone, one has come back"); var e = new List<(int Id, double AtS)>(); PlaceLand.Emptied(a.Kind.Id, e); Check(e.Count == 0, "the land has none waiting"); Same();
            // the save: the empty one and the half thawed one are there again as they were, its days go on
            yield return GoTo(half.At + way * 4f, 20f); yield return Wait(1f); half.Thaw = 0.8f; Say("  " + O.LoadDebug(save)); yield return Frames(5); yield return Trees(); yield return Wait(2f); Say("  " + PlaceLand.Said); Check(TW != null && Sites() == sites, "loaded: " + (TW == null ? "no thaw world" : Sites().Replace("\n", " | "))); Check(Cells() == trees, "  and the same trees stand"); if (TW == null) yield break;
            var b = TW.Sites.FirstOrDefault(q => q.Kind.Id == a.Kind.Id && q.N == a.N); /* by name: a load makes the kinds anew */ Check(b != null && System.Math.Abs(b.BackAtS - due) < 1.0 && TW.NowS >= now - 1.0 && TW.NowS < now + 600.0, $"  its days go on from where they were: due at {(b == null ? -1.0 : b.BackAtS):0} s of the thaw clock, {due:0} when saved; the clock reads {TW.NowS:0}, {now:0} when saved"); Same(); Check(CrashWatchThaw.Shown.GroupBy(l => (l.Site.Kind, l.Site.N)).All(q => q.Count() == 1) && GameObject.Find("Thaw: soldier 1") == null, "none is drawn twice, none of the old rows");
        }
        static IEnumerator Run()
        {
            const float Ms = 10f, LongM = 2000f; bool on = PlaceLand.On; var from = Me; var land = LandBiome.Box(T.Gen.Valley); var way = (land.center - from).normalized; yield return Frames(300); // the start's own work is over
            int late0 = on ? PlaceLand.I.LateMain : 0; var ms = new List<float>(); var stood = new Dictionary<Vector2Int, Vector2>(); int gone = 0, looks = 0, inPlace = 0, notReady = 0; float next = 0f, atM = 0f; string worst = "";
            while (atM < LongM)
            {
                float dt = Time.unscaledDeltaTime; ms.Add(dt * 1000f); if (dt * 1000f > 60f) worst += $" {dt * 1000f:0} ms at {atM:0} m;"; atM += Ms * Mathf.Min(dt, 0.1f); To(from + way * atM);
                if (atM >= next)
                {
                    next = atM + 25f; looks++; if (!Seen(120f)) { notReady++; stood.Clear(); }
                    else { var me = Me; var now = new HashSet<Vector2Int>(near.Select(t => t.Cell)); foreach (var q in stood) if ((q.Value - me).magnitude < 110f && !now.Contains(q.Key)) gone++; stood.Clear(); foreach (var t in near) stood[t.Cell] = t.Pos; if (on) foreach (var k in Kinds) { var l = Near(k, 120f); if (l == null) { notReady++; break; } foreach (var s in l) foreach (var t in near) if ((t.Pos - s.At).magnitude < Room(k)) inPlace++; } }
                    yield return null; // the look's own cost is not a frame of the run
                }
                yield return null;
            }
            ms.Sort(); float P(float q) => ms[Mathf.Min(ms.Count - 1, (int)(q * ms.Count))]; Say($"  {ms.Count} frames over {LongM:0} m at {Ms:0} m/s: middle {P(0.5f):0.0} ms, 99 of 100 under {P(0.99f):0.0}, the longest {ms[ms.Count - 1]:0} ms; over 60 ms:{(worst == "" ? " none" : worst)}");
            Check(gone == 0, $"no tree within 110 m went away ({looks} looks, {gone} gone)"); if (!on) yield break;
            Check(inPlace == 0, $"no tree in a place ({inPlace})"); Check(notReady == 0, $"the pages were always ahead of him ({notReady} looks too early)"); Say($"  {PlaceLand.PagesMade} pages made on the worker, the slowest {PlaceLand.SlowestPageMs:0} ms there"); Check(PlaceLand.I.LateMain == late0, $"the game itself never asked for ground not worked out ({PlaceLand.I.LateMain - late0} questions, the longest {PlaceLand.I.LateMainMs:0.0} ms; {late0} before the run)");
        }
    }
}
