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
    // with F it drops 1 power cell + 1 lens on the ground and nothing into the pack; a second box (placed by this check only, no body) drops its seeded pick; a picked-up
    // thing stays gone and the rest lies there after a save and load; a save from before the opening has the box shut again. Without -blOn: the box lies where it did, opens
    // and is empty, and no part of the new code runs. -blWant "power_cell:1;lens:1" is what the first box must give; a run on tables with a row less must fail.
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
            if (EditorApplication.timeSinceStartup - t0 > 600) { Check(false, "timeout"); Done(); return; }
            if (!EditorApplication.isPlaying || Time.frameCount == lastF) return; lastF = Time.frameCount; GateInput.Tick(); if (!cb) cb = Object.FindAnyObjectByType<ColdBody>(); if (cb) { cb.Warmth = 100f; cb.Health = 100f; }
            try { var j = jobs.Peek(); if (j.MoveNext()) { if (j.Current is IEnumerator k) jobs.Push(k); } else { jobs.Pop(); if (jobs.Count == 0) Done(); } }
            catch (System.Exception e) { Check(false, "exception " + e); Done(); }
        }
        static void Done()
        {
            EditorApplication.update -= Step; Application.logMessageReceived -= Heard; GateInput.End(); LoopSceneTools.Land().seed = seedWas; Check(errors.Count == 0, $"no error in the log ({errors.Count})"); foreach (var e in errors.Take(6)) Say("  " + e); foreach (var w in warns.Take(6)) Say("  warning: " + w);
            Say(bad == 0 ? "BOX LOOT GATE PASS" : $"BOX LOOT GATE FAIL {bad}"); EditorApplication.Exit(bad == 0 ? 0 : 1);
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
            foreach (var p in pools.Rows) { int n = rows.Rows.Count(r => r.Text("box") == p.Text("box") && r.Text("pool") == p.Text("pool")); Check(p.Whole("least") <= p.Whole("most") && n >= p.Whole("most"), $"pool {p.Id}: gives {p.Whole("least")} to {p.Whole("most")} of its {n} rows"); }
            foreach (var r in rows.Rows) if (r.Whole("least") > r.Whole("most") || !pools.Rows.Any(p => p.Text("box") == r.Text("box") && p.Text("pool") == r.Text("pool"))) Check(false, $"thing row {r.Id}: its pool is in no row of box_pools, or its least is over its most");
            var firsts = Enumerable.Range(1, 300).Select(s => Pick(first, s, 0)).Distinct().ToArray(); Say($"  the first box on seeds 1 to 300 gives: {string.Join(" | ", firsts)}");
            foreach (var kind in pools.Rows.Select(p => p.Text("box")).Distinct().Where(k => k != first))
            {
                var all = Enumerable.Range(1, 3000).Select(i => LootBoxes.Contents(kind, 1, i)).ToList(); bool rule = true;
                foreach (var c in all) foreach (var p in pools.Rows.Where(p => p.Text("box") == kind)) { var ids = rows.Rows.Where(r => r.Text("box") == kind && r.Text("pool") == p.Text("pool")).ToDictionary(r => r.Text("item")); var got = c.Where(x => ids.ContainsKey(x.item)).ToList(); if (got.Count < p.Whole("least") || got.Count > p.Whole("most") || got.Any(x => x.n < ids[x.item].Whole("least") || x.n > ids[x.item].Whole("most"))) rule = false; }
                Check(rule, $"kind {kind}: 3000 boxes of seed 1 all keep the tables' counts"); Say($"  a box of kind {kind} holds on average: {string.Join(", ", all.SelectMany(c => c).GroupBy(x => x.item).OrderBy(g => g.Key).Select(g => $"{g.Sum(x => x.n) / 3000f:0.00} {g.Key}"))}");
                Check(all.Select(c => Words(c.SelectMany(x => Enumerable.Repeat(x.item, x.n)))).Distinct().Count() > 5, "different boxes give different things"); Check(Enumerable.Range(1, 200).All(i => Pick(kind, 1, i) == Pick(kind, 1, i)) && Enumerable.Range(1, 200).Any(s => Pick(kind, s, 1) != Pick(kind, 1, 1)), "asked twice the same box gives the same; another seed gives another");
            }
        }

        static IEnumerator Run()
        {
            TerrainOne t = null; Expedition ex = null; OneRig one = null; ItemsRig items = null; LoopInventory inv = null;
            while (true)
            {
                t = Object.FindAnyObjectByType<TerrainOne>(); ex = Object.FindAnyObjectByType<Expedition>(); one = Object.FindAnyObjectByType<OneRig>(); items = Object.FindAnyObjectByType<ItemsRig>(); inv = Object.FindAnyObjectByType<LoopInventory>();
                if (t && t.Ready && ex && ex.MazeN > 0 && one && one.Ready && items && inv && inv.Inv != null && blackUp != null && !(bool)blackUp.GetValue(null)) break; yield return null;
            }
            var box = ex.BoxAt; bool there = ex.HumSource; // as the black lifts, before any wait
            yield return Secs(3f); var p = t.Player.transform; var cp = Expedition.CrashPlace != null ? Expedition.CrashPlace() : (false, null); Check(LootBoxes.On == on, $"box.loot is {(LootBoxes.On ? "on" : "off")}"); Check(cp.Item1 && cp.Item2.HasValue, "the crash world tells the camp where he wakes"); if (!cp.Item2.HasValue) yield break; var wake = cp.Item2.Value; float d = Flat(box, wake);
            Say($"  world made on seed {t.Seed}; he stands {Flat(p.position, wake):0.0} m from where he wakes ({wake.x:0.00}, {wake.z:0.00}); the box at ({box.x:0.00}, {box.y:0.00}, {box.z:0.00}), {d:0.0} m from it. {ex.BoxSpotNote}"); Check(there, "the box stood there as the black lifted");
            if (on) { Check(d >= 59.9f && (d <= 100.1f || warns.Any(w => w.Contains("widened"))), $"{d:0.0} m from where he wakes: in the 60 to 100 m ring, or further out with a warning ({warns.Count})"); Check(ex.Boxes && ex.Loot != null, "the box is one of the world's loot boxes"); Say($"  stand-ins (no row in the item table): {string.Join(", ", ex.Boxes.StandIns)}"); Tables(ex.settings.boxKind); }
            else { Check(!ex.Boxes && ex.Loot == null, "no loot box code runs"); foreach (var r in TableReader.Get("box_items").Rows) if (items.Table.Row(r.Text("item")) != null && r.Text("item") != null) Say($"  {r.Text("item")} has a row in the item table"); }
            if (placeOnly) yield break;
            string dir = Path.Combine(Application.temporaryCachePath, "boxloot"); Directory.CreateDirectory(dir); string shut = Path.Combine(dir, "shut.bin"), open = Path.Combine(dir, "open.bin"); int Free() => inv.Inv.Slots.Count(s => s.Empty);
            if (on) { Say("  " + one.SaveDebug(shut) + " (box shut)"); yield return Secs(0.5f); }
            GateInput.Begin(); yield return Secs(0.5f); var dirTo = new Vector3(box.x - p.position.x, 0f, box.z - p.position.z).normalized; IEnumerator By(Vector3 at, float m) { var s2 = at - dirTo * m; one.Move.Place(new Vector3(s2.x, t.Ground.SurfaceHeight(s2.x, s2.z), s2.z), Mathf.Atan2(dirTo.x, dirTo.z) * Mathf.Rad2Deg); yield return Secs(1.5f); }
            IEnumerator Open() { yield return By(box, 2f); yield return GateInput.LookAt(t.Camera, box + Vector3.up * 0.4f); float th = Time.time; for (int n = 0; n < 2 && !ex.BoxOpen; n++) { GateInput.Hold(Key.F, true); while (!ex.BoxOpen && !(n == 0 && ex.Uncovered) && Time.time - th < 60f) yield return null; if (ex.BoxOpen) yield return Secs(1.5f); GateInput.Hold(Key.F, false); yield return Secs(0.5f); if (n == 0 && !ex.BoxOpen) yield return GateInput.LookAt(t.Camera, box + Vector3.up * 0.4f); } }
            int byHand0 = items.ByHand.Count, free0 = Free(); Say("  FORCED: he is put 2 m from the box; warmth and health held full"); yield return Open(); Check(ex.BoxOpen, $"dug out and opened with F held, F kept down 1.5 s more ({ex.FScoops} scoops)");
            if (!on) { Check(items.ByHand.Count == byHand0 && Free() == free0, $"off: the box is empty: things on the ground {byHand0} before, {items.ByHand.Count} after; free pack places {free0}, {Free()}"); yield break; }
            var a = Lying(items, 0); string got = Words(a.Select(x => x.Id)), want = Arg("-blWant") ?? "lens:1;power_cell:1"; Check(got == want, $"the first box dropped {got}; wanted {want}"); Check(Free() == free0, $"nothing went into the pack by itself (free places {free0}, {Free()})");
            foreach (var x in a) { float h = x.transform.position.y - t.Ground.SurfaceHeight(x.At.x, x.At.y); Check(Flat(x.transform.position, box) < 2.2f && Mathf.Abs(h) < 0.25f, $"{x.Id} lies {Flat(x.transform.position, box):0.0} m from the box, {h * 100f:0} cm over the snow"); }
            // the second box: this check's own, laid by the tables' other kind; it has no body
            string kind2 = TableReader.Get("box_pools").Rows.Select(r => r.Text("box")).First(k => k != ex.settings.boxKind); var at2 = box + Quaternion.Euler(0f, 90f, 0f) * dirTo * 6f; at2.y = t.Ground.SurfaceHeight(at2.x, at2.z); var b2 = ex.Boxes.Add(1, kind2, at2, 1.2f, null); ex.Boxes.OpenBox(b2); yield return Secs(0.5f);
            var two = Lying(items, 1); string got2 = Words(two.Select(x => x.Id)), pick2 = Pick(kind2, t.Seed, 1); Check(two.Count > 0 && got2 == pick2, $"FORCED second box ({kind2}, 6 m off): it dropped {got2}; the seed's pick is {pick2}");
            // one thing picked up by his own F
            if (a.Count > 0)
            {
                var one1 = a.OrderBy(x => x.Id, System.StringComparer.Ordinal).Last(); string id1 = one1.Id; int had = inv.Inv.CountOf(id1); var spot = one1.transform.position; dirTo = (spot - box); dirTo.y = 0f; dirTo = -dirTo.normalized; yield return By(spot, 1.1f); yield return GateInput.LookAt(t.Camera, spot); yield return GateInput.Tap(Key.F); yield return Secs(0.6f);
                Check(inv.Inv.CountOf(id1) == had + 1 && !Lying(items, 0).Any(x => x.Id == id1), $"F picks up the {id1}: {inv.Inv.CountOf(id1)} in the pack; still on the ground: {Words(Lying(items, 0).Select(x => x.Id))}");
            }
            string left0 = Words(Lying(items, 0).Select(x => x.Id)), left1 = Words(Lying(items, 1).Select(x => x.Id)); Say("  " + one.SaveDebug(open) + $" (box open, on the ground: {left0} and {left1})"); yield return Secs(0.5f);
            // take the rest away after the save, then load it: they must lie again, the picked-up one not
            foreach (var x in Lying(items, 0).Concat(Lying(items, 1))) items.Take(x); yield return Secs(0.3f); Check(Lying(items, 0).Count + Lying(items, 1).Count == 0, "FORCED: every other thing taken after the save");
            Say("  " + one.LoadDebug(open)); yield return Secs(2f); Check(ex.Boxes.Reloads > 0 && ex.BoxOpen && b2.Open, $"after the load both boxes are open ({ex.BoxOpen}, {b2.Open}; loads seen {ex.Boxes.Reloads})");
            Check(Words(Lying(items, 0).Select(x => x.Id)) == left0 && Words(Lying(items, 1).Select(x => x.Id)) == left1, $"after the load there lie {Words(Lying(items, 0).Select(x => x.Id))} and {Words(Lying(items, 1).Select(x => x.Id))}; saved were {left0} and {left1}");
            Say("  " + one.LoadDebug(open)); yield return Secs(2f); Check(Words(Lying(items, 0).Select(x => x.Id)) == left0 && Words(Lying(items, 1).Select(x => x.Id)) == left1, "loaded a second time: the same things, none twice");
            Say("  " + one.LoadDebug(shut)); yield return Secs(2f); Check(!ex.BoxOpen && !b2.Open && Lying(items, 0).Count + Lying(items, 1).Count == 0, $"the save from before the opening: the box is shut ({!ex.BoxOpen}), things on the ground {Lying(items, 0).Count + Lying(items, 1).Count}");
            dirTo = new Vector3(box.x - p.position.x, 0f, box.z - p.position.z).normalized; yield return Open(); Check(ex.BoxOpen && Words(Lying(items, 0).Select(x => x.Id)) == want, $"opened again it gives the same: {Words(Lying(items, 0).Select(x => x.Id))}");
        }
    }
}
