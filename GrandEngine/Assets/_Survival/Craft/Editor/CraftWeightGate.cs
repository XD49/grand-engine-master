using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using GE.Survival.Core;

namespace GE.Survival.Craft.EditorTools
{
    // CRAFT-WEIGHT-1 gate: the rules alone, on a data-only stand-in for hauling (no scene, no pieces). It can fail.
    // Unity -batchmode -executeMethod GE.Survival.Craft.EditorTools.CraftWeightGate.Run
    public static class CraftWeightGate
    {
        // the stand-in: bulk pieces as (id, kg, place), counted items as (id, place). The same six calls hauling answers in the game
        public sealed class FakeStock : ICraftStock
        {
            public sealed class P { public string Id; public float Kg; public Vector3 At; }
            public readonly List<P> Bulk = new List<P>(), Loot = new List<P>();
            public void Lay(string id, float kg, Vector3 at) => Bulk.Add(new P { Id = id, Kg = kg, At = at });
            public void LayItem(string id, Vector3 at) => Loot.Add(new P { Id = id, At = at });
            static bool In(P p, string id, Vector3 at, float r) { var d = p.At - at; d.y = 0f; return p.Id == id && d.magnitude <= r; }
            public float KgNear(string m, Vector3 at, float r) { float kg = 0f; foreach (var p in Bulk) if (In(p, m, at, r)) kg += p.Kg; return kg; }
            public int PiecesNear(string m, Vector3 at, float r) { int n = 0; foreach (var p in Bulk) if (In(p, m, at, r)) n++; return n; }
            public int CountNear(string i, Vector3 at, float r) { int n = 0; foreach (var p in Loot) if (In(p, i, at, r)) n++; return n; }
            public float TakeKg(string m, float kg, Vector3 at, float r)
            {
                if (KgNear(m, at, r) + 1e-4f < kg) return 0f; var near = Bulk.FindAll(p => In(p, m, at, r)); near.Sort((a, b) => (a.At - at).sqrMagnitude.CompareTo((b.At - at).sqrMagnitude));
                float got = 0f; foreach (var p in near) { if (got + 1e-4f >= kg) break; got += p.Kg; Bulk.Remove(p); } return got;
            }
            public int TakeCount(string i, int n, Vector3 at, float r)
            {
                if (CountNear(i, at, r) < n) return 0; var near = Loot.FindAll(p => In(p, i, at, r)); near.Sort((a, b) => (a.At - at).sqrMagnitude.CompareTo((b.At - at).sqrMagnitude));
                for (int k = 0; k < n; k++) Loot.Remove(near[k]); return n;
            }
            public void Put(string m, float kg, Vector3 at) => Lay(m, kg, at);
            public void PutItem(string i, int n, Vector3 at) { for (int k = 0; k < n; k++) LayItem(i, at); }
        }

        static int fails; static readonly List<string> lines = new List<string>();
        static void Say(string s) { lines.Add(s); Debug.Log("CRAFTGATE " + s); }
        static void Check(bool ok, string what) { if (!ok) fails++; Say((ok ? "  ok   " : "  FAIL ") + what); }
        static bool Near(float a, float b) => Mathf.Abs(a - b) < 0.01f;

        public static void Run()
        {
            fails = 0; lines.Clear(); int code = 1;
            try { Body(); code = fails == 0 ? 0 : 3; } catch (System.Exception e) { Say("EXCEPTION " + e); code = 2; }
            Say($"RESULT craft by weight, the rules: {(fails == 0 ? "PASS" : fails + " FAILED")}");
            string dir = Path.Combine(Directory.GetParent(Application.dataPath).Parent.FullName, "reports/world/craft-weight-1"); Directory.CreateDirectory(dir); File.WriteAllLines(Path.Combine(dir, "gate_rules.txt"), lines);
            if (Application.isBatchMode) EditorApplication.Exit(code);
        }

        static void Body()
        {
            Say("=== CRAFT-WEIGHT-1, the rules on a stand-in for hauling ===");
            // ---- the numbers: the file, not the code
            string csv = File.ReadAllText(Path.Combine(Application.streamingAssetsPath, "Balance/numbers.csv")); var faults = new List<string>();
            CraftNumbers.Defaults(); int took = CraftNumbers.ReadCsv(csv, faults);
            Check(took == CraftNumbers.Names.Count && faults.Count == 0, $"numbers.csv gives every crafting number: {took} of {CraftNumbers.Names.Count} rows read, {faults.Count} faults {string.Join("; ", faults)}");
            foreach (var raw in csv.Replace("\r", "").Split('\n')) if (raw.StartsWith("craftw.") && raw.Split(',').Length != 5) Check(false, "a crafting row has not 5 cells: " + raw);
            CraftNumbers.Set("craftw.bench.log_kg", 31f); var probe = new CraftBook(new FakeStock()); Check(Near(probe.Find("bench").Lines[0].Need, 31f), "a changed number changes the recipe (bench logs 31 kg when the number says 31)");
            CraftNumbers.Defaults(); CraftNumbers.ReadCsv(csv);
            Say($"  the numbers as read: reach {CraftNumbers.Get("craftw.reach_m")} m; bench {CraftNumbers.Get("craftw.bench.log_kg")} kg logs + {CraftNumbers.Get("craftw.bench.metal_kg")} kg metal; clothes {CraftNumbers.Get("craftw.clothes.coat_n")} coat + {CraftNumbers.Get("craftw.clothes.cloth_n")} cloth; level 2 {CraftNumbers.Get("craftw.bench2.plank_kg")} kg planks; ammo {CraftNumbers.Get("craftw.ammo.plate_kg")} kg plate; sawing share {CraftNumbers.Get("craftw.sawing.share")}; plate share {CraftNumbers.Get("craftw.hammering.share")}");

            var st = new FakeStock(); var book = new CraftBook(st); var proc = new CraftProcess(st); var B = new Vector3(100f, 0f, 100f); var BOut = B + new Vector3(0f, 0f, -0.8f); float R = book.Reach; float now = 0f;
            var shown = new List<string>(); int levels = 0; book.Shown = r => shown.Add(r.Id); book.LevelRaised = l => levels = l; string why, said;

            // ---- 1 order of making: by hand only the axe, the bench and (Lead's ruling) the sawing place, which needs the axe
            int hand = 0; foreach (var r in book.Recipes) if (r.Where == CraftWhere.Hand) hand++;
            Check(hand == 3 && book.Find("axe").Where == CraftWhere.Hand && book.Find("bench").Where == CraftWhere.Hand && book.Find("saw").Where == CraftWhere.Hand, $"by hand: the axe, the bench and the sawing place, nothing else ({hand} recipes)");
            var axe = book.Find("axe"); Check(!book.CanMake(axe, B, out why), $"the axe with nothing near is refused: '{why}'");
            st.LayItem("stick", B + Vector3.right); st.LayItem("cobble", B + Vector3.forward); st.Lay("rock", 12f, B + Vector3.back);
            Check(book.Make(axe, B, B, "hands", out said) && st.CountNear("stick", B, R) == 0 && st.CountNear("cobble", B, R) == 0 && Near(st.KgNear("rock", B, R), 12f), $"the axe from 1 stick + 1 hand rock: '{said}'; the 12 kg rock beside it is not touched"); st.Bulk.RemoveAll(p => p.Id == "rock");

            // ---- 2 the bench: refuses at 29 kg of logs, makes at 30
            var bench = book.Find("bench"); st.Lay("metal", 6f, B + new Vector3(1f, 0f, 1f)); st.Lay("metal", 5f, B + new Vector3(-1f, 0f, 1f));
            st.Lay("log", 14f, B + new Vector3(2f, 0f, 0f)); st.Lay("log", 15f, B + new Vector3(0f, 0f, 2f));
            Check(!book.CanMake(bench, B, out why) && Near(st.KgNear("log", B, R), 29f), $"29 kg of logs near: the bench is refused: '{why}'; its lines read '{book.Text(bench.Lines[0], B)}' and '{book.Text(bench.Lines[1], B)}'");
            Check(!book.Make(bench, B, B, "hands", out said) && Near(st.KgNear("log", B, R), 29f) && Near(st.KgNear("metal", B, R), 11f), "a refused make takes nothing (29 kg logs and 11 kg metal still lie there)");
            st.Lay("log", 1f, B + new Vector3(-2f, 0f, 0f));
            Check(book.CanMake(bench, B, out why) && book.Text(bench.Lines[0], B) == "30 / 30 kg logs", $"30 kg of logs near: the bench can be made; the line reads '{book.Text(bench.Lines[0], B)}'");
            // ---- 3 reach: 5 m counts, 5.5 m does not (a sledge standing there is the same call to crafting)
            st.Lay("log", 40f, B + new Vector3(5.5f, 0f, 0f)); Check(Near(st.KgNear("log", B, R), 30f), $"a 40 kg log 5.5 m away does not count (within {R} m: {st.KgNear("log", B, R)} kg)");
            Check(book.Make(bench, B, B, "hands", out said), $"the bench is made: '{said}'");
            Check(Near(st.KgNear("log", B, R), 0f) && Near(st.KgNear("metal", B, R), 1f) && st.PiecesNear("metal", B, R) == 1, $"taking: 30 kg of logs taken as 3 whole pieces; 10 kg of metal needed, 2 whole pieces of 11 kg taken and 1 kg set down again as one off-cut (left: {st.KgNear("log", B, R)} kg logs, {st.KgNear("metal", B, R)} kg metal)"); st.Bulk.RemoveAll(p => p.Id == "metal" && (p.At - B).magnitude < R);
            Check(!book.CanMake(bench, B, out why) && why == "made", $"a second bench is refused: '{why}'");
            {
                var s2 = new FakeStock(); s2.Lay("log", 10f, B + Vector3.right); s2.Lay("log", 25f, B + Vector3.right * 3f); s2.Lay("log", 8f, B + Vector3.right * 2f);
                float got = s2.TakeKg("log", 15f, B, R); Check(Near(got, 18f) && Near(s2.KgNear("log", B, R), 25f), $"take 15 kg of logs from 10, 8, 25 kg at 1, 2, 3 m: {got} kg returned (the 10 and the 8, nearest first), {s2.KgNear("log", B, R)} kg left");
                Check(s2.TakeKg("log", 26f, B, R) == 0f && Near(s2.KgNear("log", B, R), 25f), "take 26 kg where 25 kg lie: nothing taken, 0 returned");
            }

            // ---- 4 unlocks: hidden until the key first comes within the bench's reach
            Check(!book.IsShown(book.Find("clothes")) && !book.IsShown(book.Find("ammo")) && !book.IsShown(book.Find("bench2")) && !book.IsShown(book.Find("pickaxe")), "at a new bench every bench recipe is hidden");
            Check(book.Look(B) == 0 && shown.Count == 0, "nothing near: nothing appears");
            st.LayItem("cloth", B + new Vector3(8f, 0f, 0f)); Check(book.Look(B) == 0 && !book.IsShown(book.Find("clothes")), "cloth 8 m from the bench: warm clothes stay hidden");
            st.Loot[st.Loot.Count - 1].At = B + new Vector3(3f, 0f, 0f); int ap = book.Look(B);
            Check(ap == 1 && book.IsShown(book.Find("clothes")) && shown.Count == 1 && shown[0] == "clothes", $"cloth brought to 3 m: warm clothes appear, with one sign ({ap} appeared: {string.Join(", ", shown)})");
            Check(book.Look(B) == 0 && shown.Count == 1, "the sign comes once, not again each second");
            st.Loot.Clear(); Check(book.IsShown(book.Find("clothes")), "the cloth carried away again: warm clothes stay known");
            // a big hauled THING is a key too (a stolen machine later): the same rule, no machine in this test
            book.Add("press_part", "A part the machine teaches", CraftWhere.Bench, 1, "stolen_press").Line("plate", "plate", true, 1f).Gives("press_part");
            Check(!book.IsShown(book.Find("press_part")), "a recipe keyed to a hauled thing is hidden"); st.LayItem("stolen_press", B + Vector3.right * 4f); shown.Clear(); book.Look(B);
            Check(book.IsShown(book.Find("press_part")) && shown.Contains("press_part"), "the thing hauled to 4 m from the bench: its recipe appears"); st.Loot.Clear();
            // clothes: the coat + 4 cloth, no metal; they come out as an item at the bench's output point
            var clothes = book.Find("clothes"); bool noMetal = true; foreach (var l in clothes.Lines) if (l.Id == "metal") noMetal = false;
            for (int k = 0; k < 3; k++) st.LayItem("cloth", B + Vector3.right * (1f + k)); st.LayItem("coat", B + Vector3.back * 2f);
            Check(noMetal && !book.CanMake(clothes, B, out why) && book.Text(clothes.Lines[1], B) == "3 / 4 cloth", $"warm clothes cost the coat + 4 cloth and no metal; with 3 cloth: refused, '{why}'");
            st.LayItem("cloth", B + Vector3.left);
            Check(book.Make(clothes, B, BOut, "hands", out said) && st.CountNear("cloth", B, R) == 0 && st.CountNear("coat", B, R) == 0, $"with 4 cloth and the coat: '{said}'");
            Check(st.CountNear("clothes", BOut, 0.1f) == 1, "the warm clothes lie as one item at the bench's output point (he picks them up; nothing went onto his body)");

            // ---- 5 processing, one rule. a: the sawing place (by hand, needs the axe), planks out = logs in x share
            var sawR = book.Find("saw"); st.Lay("log", 12f, B + new Vector3(2f, 0f, 2f)); st.Lay("log", 10f, B + new Vector3(1f, 0f, 2f)); st.Lay("metal", 5f, B + Vector3.right);
            Check(!book.CanMake(sawR, B, out why), $"the sawing place with logs and metal but no axe is refused: '{why}'");
            st.LayItem("axe", B); Check(book.Make(sawR, B, B, "hands", out said) && st.CountNear("axe", B, R) == 1, $"with the axe: '{said}'; the axe is not used up");
            st.Loot.Clear(); st.Bulk.RemoveAll(p => (p.Id == "log" || p.Id == "metal") && (p.At - B).magnitude < R);
            var S = B + new Vector3(30f, 0f, 0f); var saw = proc.AddPlace(proc.Find("sawing"), "the sawing place", S + Vector3.left, S + Vector3.right); float outKg = 0f; int done = 0, stopped = 0; string who = ""; proc.Done = (run, kg) => { outKg = kg; done++; who = run.Worker; }; proc.Stopped = run => stopped++;
            float sr = saw.Row.Reach(R);
            Check(!proc.CanStart(saw, out why), $"sawing with no logs at the saw's input point is refused: '{why}'");
            st.Lay("log", 12f, saw.InAt + Vector3.forward); st.Lay("log", 7f, saw.InAt + Vector3.back * 1.5f); st.Lay("log", 50f, saw.InAt + Vector3.left * 3f);
            Check(!proc.CanStart(saw, out why), $"19 kg of logs within {sr} m of the input point (50 kg more lie 3 m away and do not count): refused, '{why}'");
            st.Lay("log", 3f, saw.InAt + Vector3.left); string row0 = proc.Text(saw);
            Check(proc.Start(saw, "hands", now, out said) && row0 == "22 / 20 kg logs  gives 16 kg planks", $"22 kg within reach: the row reads '{row0}' and sawing starts: '{said}'");
            float inKg = saw.Run != null ? saw.Run.InKg : -1f; Check(Near(inKg, 22f) && Near(st.KgNear("log", saw.InAt, sr), 0f), $"the saw took whole pieces: {inKg} kg (12 + 7 + 3)");
            float need = saw.Row.Seconds(inKg); now += need - 0.5f; proc.Tick(now);
            Check(done == 0 && st.KgNear("plank", saw.OutAt, 1f) == 0f, $"before its time ({need} s for {inKg} kg) no plank lies there");
            now += 1f; proc.Tick(now);
            Check(done == 1 && Near(outKg, inKg * CraftNumbers.Get("craftw.sawing.share")) && Near(st.KgNear("plank", saw.OutAt, 0.1f), outKg) && st.PiecesNear("plank", saw.OutAt, 0.1f) == 1 && st.KgNear("plank", saw.InAt, 0.5f) == 0f, $"planks out = logs in x share: {inKg} kg x {CraftNumbers.Get("craftw.sawing.share")} = {outKg} kg, one bulk piece at the output point (2 m from the input point), worker '{who}'");
            // the same place, another worker: nothing in the place changes
            st.Lay("log", 20f, saw.InAt); done = 0; Check(proc.Start(saw, "a machine", now, out said), "a second batch started by another worker ('a machine') with the same call"); now += 11f; proc.Tick(now);
            Check(done == 1 && who == "a machine" && Near(outKg, 16f), $"it gives the same: 20 kg in, {outKg} kg out, worker '{who}'");
            // sleeping: idle places cost nothing
            for (int k = 0; k < 500; k++) proc.AddPlace(proc.Find("sawing"), "idle", S + Vector3.forward * (10f + k), S); int t0 = proc.Ticks; for (int k = 0; k < 100; k++) { now += 0.02f; proc.Tick(now); }
            Check(proc.Ticks == t0 && proc.Running == 0, $"501 idle places, 100 ticks: {proc.Ticks - t0} runs looked at (idle places sleep)");
            // the planks come home: level 2 appears; 40 kg needed
            foreach (var p in st.Bulk) if (p.Id == "plank") p.At = B + Vector3.right * 2f; shown.Clear(); book.Look(B); float pk = st.KgNear("plank", B, R);
            Check(shown.Contains("bench2") && !book.CanMake(book.Find("bench2"), B, out why), $"planks brought home ({pk} kg): 'Bench, level 2' appears and is refused: '{why}'");
            st.Lay("plank", 40f - pk, B + Vector3.right); st.LayItem("machine_part", B + Vector3.right); shown.Clear(); book.Look(B); Check(!book.IsShown(book.Find("pickaxe")) && shown.Count == 0, "a machine part at the bench at level 1: the pickaxe stays hidden, no sign");
            shown.Clear();
            Check(book.Make(book.Find("bench2"), B, BOut, "hands", out said) && book.BenchLevel == 2 && levels == 2 && st.KgNear("plank", B, R) == 0f, $"40 kg of planks: '{said}'; the bench is level {book.BenchLevel}"); Check(shown.Contains("pickaxe") && book.IsShown(book.Find("pickaxe")), "at level 2 the pickaxe appears at once, its machine part was already home");

            // ---- b: scrap into plate. Heated at a burning fire (the place works by itself), then hammered at the bench
            var F = B + new Vector3(0f, 0f, 20f); bool burns = false; proc.FireBurnsNear = (at, r) => burns && (at - F).magnitude <= r; done = 0; stopped = 0;
            var heat = proc.AddPlace(proc.Find("heating"), "the fire", F, F); var hammer = proc.AddPlace(proc.Find("hammering"), "the bench", B, BOut); float hr = heat.Row.Reach(R);
            st.Lay("metal", 6f, F + Vector3.right); st.Lay("metal", 5f, F + Vector3.left);
            Check(!proc.SelfLook(heat, now) && proc.Running == 0, "11 kg of scrap by a dead fire: nothing heats");
            burns = true; Check(proc.SelfLook(heat, now) && proc.Running == 1 && Near(st.KgNear("metal", F, hr), 11f), "the fire burns: the heating starts by itself and the scrap stays lying there");
            now += 5f; proc.Tick(now); burns = false; now += 0.25f; proc.Tick(now);
            Check(stopped == 1 && proc.Running == 0 && Near(st.KgNear("metal", F, hr), 11f) && st.KgNear("glow_scrap", F, hr) == 0f, "the fire dies after 5 s: the heating stops, the scrap is still scrap");
            burns = true; proc.SelfLook(heat, now); float hneed = heat.Run != null ? heat.Run.Ends - heat.Run.Began : -1f; now += hneed + 0.5f; proc.Tick(now);
            Check(done == 1 && Near(st.KgNear("glow_scrap", F, hr), 11f) && Near(st.KgNear("metal", F, hr), 0f), $"after {hneed} s by the burning fire the scrap is glowing scrap, whole pieces: {st.KgNear("glow_scrap", F, hr)} kg glowing, {st.KgNear("metal", F, hr)} kg still scrap");
            Check(!proc.CanStart(hammer, out why), $"hammering with the glowing scrap still at the fire, 20 m from the bench: refused, '{why}'");
            foreach (var p in st.Bulk) if (p.Id == "glow_scrap") p.At = B + Vector3.forward; done = 0;
            Check(proc.Start(hammer, "hands", now, out said), $"the glowing scrap brought to the bench: '{said}'"); float hin = hammer.Run != null ? hammer.Run.InKg : -1f;
            now += hammer.Row.Seconds(hin) + 0.5f; proc.Tick(now);
            Check(done == 1 && Near(outKg, hin * CraftNumbers.Get("craftw.hammering.share")) && Near(st.KgNear("plate", BOut, 0.1f), outKg), $"plate out = scrap in x share: {hin} kg x {CraftNumbers.Get("craftw.hammering.share")} = {outKg} kg of plate at the bench's output point");
            Check(Near(hammer.Row.OutKg(10f), 7f) && Near(saw.Row.OutKg(50f), 40f), "the stand-ins hold as numbers: 10 kg scrap gives 7 kg plate; 50 kg logs give the 40 kg of planks of level 2");
            // plate home: the level 2 recipe, and ammo from plate, out as an item
            Check(book.Make(book.Find("pickaxe"), B, BOut, "hands", out said) && st.CountNear("pickaxe", BOut, 0.1f) == 1, $"'{said}'");
            shown.Clear(); st.LayItem("glass", B + Vector3.left); st.LayItem("core", B + Vector3.left); book.Look(B); Check(shown.Contains("binoculars") && shown.Contains("flashbang"), "glass and a core brought home: binoculars and flashbang appear");
            Check(book.Make(book.Find("flashbang"), B, BOut, "hands", out said) && st.CountNear("flashbang", BOut, 0.1f) == 4 && st.CountNear("core", B, R) == 0, $"one core gives 4 flashbangs: '{said}'");
            {   // the approved list, whole: ring, where it is made, what it costs
                string want = "fire1E: axe1H:stick+cobble rockring1E:rock bench1H:log+metal clothes1B:coat+cloth hotfood1E:tin_can sledge2E:log+stick saw2H:axe+log+metal shelter2E:log+stick+plank ammo2B:powder+plate bench22B:plank flashbang3B:core pickaxe3B:machine_part binoculars3B:glass+plate";
                int hit = 0; var miss = new List<string>(); foreach (var w in want.Split(' ')) { bool ok = false; foreach (var r in book.Recipes) { var ids = new List<string>(); foreach (var l in r.Lines) ids.Add(l.Id); if (r.Id + r.Ring + r.Where.ToString()[0] + ":" + string.Join("+", ids) == w) ok = true; } if (ok) hit++; else miss.Add(w); }
                Check(hit == 14 && book.Recipes.Count == 15, $"the approved tier 1 list: {hit} of 14 rows match in ring, place and materials (plate is a processing step, tested above){(miss.Count > 0 ? "; not: " + string.Join(" ", miss) : "")}; {book.Recipes.Count} recipes with this gate's own test recipe");
                Check(!book.CanMake(book.Find("sledge"), B, out why), $"a row that is only a row is never made here: '{why}'");
            }
            st.LayItem("powder", B + Vector3.left); book.Look(B); var ammo = book.Find("ammo"); bool usesPlate = ammo.Lines.Exists(l => l.Id == "plate" && Near(l.Need, 2f));
            Check(usesPlate && book.IsShown(ammo) && book.Make(ammo, B, BOut, "hands", out said) && st.CountNear("ammo_box", BOut, 0.1f) == 1 && Near(st.KgNear("plate", B, R), 5.7f), $"({st.KgNear("plate", B, R)} kg of plate left) a powder tin brought home: rifle ammo appears, costs 2 kg plate and a powder tin, and comes out as one ammo box at the output point: '{said}'");
            // a later smelter is one more row, not new code
            proc.Rows.Add(new ProcessRow { Id = "sawing", Name = "A later place", In = "plank", Out = "charcoal", InWord = "planks", OutWord = "charcoal" });
            var kiln = proc.AddPlace(proc.Rows[proc.Rows.Count - 1], "a later place", S + Vector3.back * 20f, S + Vector3.back * 22f); st.Lay("plank", 20f, kiln.InAt); done = 0; proc.Start(kiln, "hands", now, out said); now += 30f; proc.Tick(now);
            Check(done == 1 && Near(st.KgNear("charcoal", kiln.OutAt, 0.1f), 16f), $"one more row (planks into charcoal, on the sawing numbers) works with no new code: {st.KgNear("charcoal", kiln.OutAt, 0.1f)} kg out of 20");

            // ---- 6 saved: what is unlocked stays unlocked
            string save = book.Save(); var book2 = new CraftBook(st); Check(book2.BenchLevel == 1 && !book2.IsShown(book2.Find("clothes")), "a new game knows nothing");
            book2.Load(save); Check(book2.BenchLevel == 2 && book2.IsShown(book2.Find("clothes")) && book2.IsShown(book2.Find("pickaxe")) && book2.IsShown(book2.Find("ammo")) && !book2.CanMake(book2.Find("bench"), B, out _), $"loaded: level 2, the recipes shown and the bench made, as saved ({save})");

            // ---- 7 the play world: craft.on = 0 gives today's numbers
            float on = Row(csv, "craft.on"), cloth = Row(csv, "clothes.cloth");
            Check(on > 0.5f || Near(cloth, 3f), $"numbers.csv: craft.on is {on} and clothes.cloth is {cloth} (with craft.on 0 it must be 3, the number he played)");
            if (on > 0.5f) Say("  NOT PROVED here: this branch's file still has craft.on 1 (the slice's value); the office sets 0 and 3 on the trunk");
        }
        static float Row(string csv, string name) { foreach (var raw in csv.Replace("\r", "").Split('\n')) { var c = raw.Split(','); if (c.Length == 5 && c[0].Trim() == name && float.TryParse(c[1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float x)) return x; } return -1f; }
    }
}
