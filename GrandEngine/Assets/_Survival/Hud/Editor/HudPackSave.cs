using System.Collections;
using System.Collections.Generic;
using System.IO;
using GE.Survival.Core;
using GE.Survival.CrashWatch;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Inventory;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.Loop.Grid;
using GE.Survival.One;
using GE.Survival.Snow;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Hud.EditorTools
{
    // PACK-SAVE-1: what he carries, wears and holds comes back after save, CLOSE and load. Two runs of the editor, each its own
    // start of the game: PackSaveWrite fills him, writes down what he has (a text file) and saves; PackSaveRead is a new start that
    // loads the save and compares line by line, then lets him die. Run both with the director's rows plus save.carried (-mySwitches).
    // FORCED: noon and clear, the creatures that hunt him stopped, the things given by the check (not found or made), the lamp, shoes,
    // clothes and heater put on by their own Wear calls, the rifle handed over by the save's own call, the bench set by the piece's own SetAt.
    public static partial class HudGate
    {
        public static void PackSaveWrite() => PackSaveBegin("pack_save_write.txt", true);
        public static void PackSaveRead() => PackSaveBegin("pack_save_read.txt", false);
        /// <summary>A third start: the question is answered "new world"; the save file stays as it was</summary>
        public static void PackSaveNew() { packNew = true; PackSaveBegin("pack_save_new.txt", false); }
        static bool packNew;
        static void PackSaveBegin(string file, bool write)
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            System.Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            GateRun.Begin();
            mostS = 1500;
            // the start's question reads the check's own file, never a real last save of this PC: run 1 names a file that is not there (no question), run 2 the save of run 1
            System.Environment.SetEnvironmentVariable("GE_START_SAVE", Path.Combine(PackDir, write ? "none.sav" : "carried.sav"));
            Begin(file, RunPackSave(write));
        }
        static string PackDir => Path.Combine(Application.temporaryCachePath, "pack_save_gate");

        // everything the save must bring back, one line each
        static List<string> PackLines(LoopInventory bag)
        {
            var v = bag.Inv; var l = new List<string>(); var hand = bag.HandPiece;
            l.Add($"hand: bar place {v.Selected + 1}");
            for (int i = 0; i < Moves.Places(v); i++)
            {
                var s = Moves.At(v, i); var things = new List<object>(s.Things); string id = s.Empty ? null : s.Id;
                if (hand != null && i == v.OutPlace && (id == null || id == LoopInventory.IdOf(hand))) { things.Add(hand); id = LoopInventory.IdOf(hand); hand = null; }
                if (id == null) continue;
                var t = new List<string>(); foreach (var o in things) t.Add(ThingLine(o));
                l.Add($"{(i < v.BarSlots ? "bar" : i < v.Size ? "pack" : "worn place")} {i + 1}: {id} x{things.Count}: {string.Join(" | ", t)}");
            }
            if (StorageBoxes.I) for (int b = 0; b < StorageBoxes.I.All.Count; b++)
            {
                var box = StorageBoxes.I.All[b]; var inside = new List<string>();
                for (int i = 0; i < box.Inside.Slots.Length; i++) { var s = box.Inside.Slots[i]; if (s.Empty) continue; var t = new List<string>(); foreach (var o in s.Things) t.Add(ThingLine(o)); inside.Add($"place {i + 1} {s.Id} x{s.Count}: {string.Join(" | ", t)}"); }
                l.Add($"box {b + 1}: at {box.At.x:0.00}, {box.At.z:0.00} turned {box.Root.eulerAngles.y:0}: {string.Join("; ", inside)}");
            }
            l.Add($"boxes: {(StorageBoxes.I ? StorageBoxes.I.All.Count.ToString() : "none")}");
            if (LoopHearth.I) foreach (var h in LoopHearth.I.All) l.Add($"hearth: at {h.At.x:0.00}, {h.At.z:0.00}, radius {h.R:0.00}, {h.Stones.Count} stones, {h.PaidKg:0.0} kg paid");
            l.Add($"hearths: {(LoopHearth.I ? LoopHearth.I.All.Count.ToString() : "none")}");
            // JOINT-16 (Lead, b1): the sites by KIND AND PLACE, only those thawed or emptied; with place.fill the list holds only changed and near
            // ones, so "site 3" is another site each time and the count follows where he stands: neither is what he carries back
            if (CrashWatchThaw.World != null) { var ts = new List<string>(); foreach (var s in CrashWatchThaw.World.Sites) if (s.Thaw > 0f || s.Emptied) ts.Add($"thaw site {s.Kind.Id} at {s.At.x:0.0}, {s.At.y:0.0}: thawed {s.Thaw:0.000}, emptied {s.Emptied}, holds {s.Left.Count}"); ts.Sort(System.StringComparer.Ordinal); l.AddRange(ts); }
            l.Add($"thaw world: {(CrashWatchThaw.World != null ? "there" : "none")}");
            var dead = GE.Survival.Camp.FrozenDead.I; l.Add($"frozen dead: {(dead ? dead.Bodies.FindAll(b => b.Searched).Count + " of " + dead.Bodies.Count + " searched" : "none")}");
            var hot = new List<string>(); foreach (var h in HotCarry.InHeater) hot.Add(ThingLine(h));
            l.Add($"heater: worn {(Heater.I ? Heater.I.Worn.ToString() : "none")}, in it {HotCarry.InHeater.Count}: {string.Join(" | ", hot)}");
            var lamp = GE.Survival.Rig.HeadLamp.I; l.Add(lamp ? $"head light: worn {lamp.Worn}, on {lamp.On}, cell '{lamp.Power.Kind}' {lamp.Power.Charge:0.0}" : "head light: none");
            var sh = GE.Survival.Rig.Snowshoes.I; l.Add(sh ? $"snowshoes: worn {sh.Worn}" : "snowshoes: none");
            l.Add($"clothes: made ones on {GE.Survival.Camp.FrozenDead.ClothesOn}, coat {GE.Survival.Camp.FrozenDead.CoatC:0.0}");
            var p = CrashWatchPatrol.I; l.Add(p ? $"rifle: in his hands {p.HasRifle}, rounds in it {(p.Gun ? p.Gun.Frames[3].Mag : 0)}, spare in the gun {(p.Gun ? p.Gun.RifleMags : 0)}, magazines in the pack {p.PackMags}" : "rifle: none");
            var c = Object.FindAnyObjectByType<ColdBody>(); l.Add(c ? $"body: warmth {c.Warmth:0.0}, health {c.Health:0.0}" : "body: none");
            var cs = CraftSlice.I; l.Add(cs && cs.BenchBuilt ? $"bench: stands at {cs.BenchAt.x - O.Valley.Player.transform.position.x:0.0}, {cs.BenchAt.z - O.Valley.Player.transform.position.z:0.0} from him, turned {cs.BenchYaw:0}" : "bench: none");
            return l;
        }
        static string ThingLine(object o)
        {
            if (o is WoodPiece p) { float kg = 0f, kg0 = 0f, water = 0f; foreach (var g in p.S) { kg += g.Kg; kg0 += g.Kg0; water += g.Water; } return $"wood {p.Kind} {p.Cm:0.0} cm {p.Len:0.00} m, {kg:0.000} of {kg0:0.000} kg, water {water:0.000}"; }
            if (o is HotThing h) return $"hot {h.Kind.Id} {h.C:0.0} C (first {h.FirstC:0.0}){(Contains(HotCarry.InHeater, h) ? " in the heater" : "")}";
            if (o is Worn k) return $"tool {k.Id} {k.Left}/{k.Max}";
            return o is string ? "-" : "?" + o;
        }
        static bool Contains(IReadOnlyList<HotThing> l, HotThing h) { foreach (var x in l) if (x == h) return true; return false; }

        static string askSaid = ""; static List<string> askGot;
        // run 2, first thing: the question at the start, answered "continue" by its one call: the load is the game's own, not the check's
        static IEnumerator AskAtStart()
        {
            askSaid = ""; askGot = null; float t1 = Time.realtimeSinceStartup + 600f; while (Time.realtimeSinceStartup < t1 && !GE.Survival.Hud.World.StartAsk.Holding) yield return null;
            Say(GE.Survival.Hud.World.StartAsk.Asking && GE.Survival.Hud.World.StartAsk.Holding && Time.timeScale == 0f, $"the start asks \"continue the last save\" or \"new world\" (its file is the check's own) and holds time once the world is up: time scale {Time.timeScale}");
            if (!GE.Survival.Hud.World.StartAsk.Asking) yield break;
            var one = Object.FindAnyObjectByType<OneRig>(); var cold = Object.FindAnyObjectByType<ColdBody>(); var bag = Object.FindAnyObjectByType<LoopInventory>();
            int things = bag ? bag.Inv.Total : -1; bool bench = CraftSlice.I && CraftSlice.I.BenchBuilt; int boxes = StorageBoxes.I ? StorageBoxes.I.All.Count : 0, hearths = LoopHearth.I ? LoopHearth.I.All.Count : 0;
            string wantF = Path.Combine(PackDir, "carried.txt"); var fresh = bag ? PackLines(bag) : new List<string>(); var was = File.Exists(wantF) ? new List<string>(File.ReadAllLines(wantF)) : new List<string>(); int other = 0; for (int i = 0; i < Mathf.Max(fresh.Count, was.Count); i++) if (i >= fresh.Count || i >= was.Count || fresh[i] != was[i]) other++;
            Say(things >= 0 && !bench && boxes == 0 && hearths == 0 && other >= 5, $"a new start has nothing of the save: {things} things in the pack (his rows' own start), {(bench ? "A BENCH" : "no bench")}, {boxes} boxes, {hearths} hearths; {other} lines differ from what was saved");
            float warm0 = cold ? cold.Warmth : 0f; double play0 = one.Valley.Ground.PlayTime; float r0 = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup < r0 + 3f) yield return null;
            Say(cold && cold.Warmth == warm0 && one.Valley.Ground.PlayTime == play0, $"3 real seconds under the question: his warmth {warm0:0.00} -> {(cold ? cold.Warmth : 0f):0.00}, the world's play time moved {one.Valley.Ground.PlayTime - play0:0.000} s");
            GateInput.Begin(); yield return GateInput.Tap(Key.C); // the Lead 1 Jan: answered with his real key (C), not the call
            t1 = Time.realtimeSinceStartup + 120f; while (Time.realtimeSinceStartup < t1 && GE.Survival.Hud.World.StartAsk.Said == "") yield return null;
            askSaid = GE.Survival.Hud.World.StartAsk.Said;
            O = one; if (bag) askGot = PackLines(bag); // read in the frame of the load: warm things cool and the light's cell drains as play goes on
            Say(GE.Survival.Hud.World.StartAsk.Answer == 1 && Time.timeScale > 0f && !GE.Survival.Hud.World.StartAsk.Asking, $"answered \"continue\" with C: the question is gone, time runs again (scale {Time.timeScale}); the game said \"{askSaid}\"");
        }

        // run 3: "new world" by the same one call: nothing is loaded and the save file is not touched
        static IEnumerator NewAtStart()
        {
            string sav = GE.Survival.Hud.World.StartAsk.SavePath; if (!File.Exists(sav)) { Say(false, "the save of the run before is not there"); yield break; }
            var was = File.ReadAllBytes(sav); var stamp = File.GetLastWriteTimeUtc(sav);
            float t1 = Time.realtimeSinceStartup + 600f; while (Time.realtimeSinceStartup < t1 && !GE.Survival.Hud.World.StartAsk.Holding) yield return null;
            Say(GE.Survival.Hud.World.StartAsk.Asking && GE.Survival.Hud.World.StartAsk.Holding, "the start asks again (the save of the run before is there)"); if (!GE.Survival.Hud.World.StartAsk.Asking) yield break;
            var bag = Object.FindAnyObjectByType<LoopInventory>(); int things = bag ? bag.Inv.Total : -1;
            GateInput.Begin(); yield return GateInput.Tap(Key.N); // the Lead 1 Jan: answered with his real key (N), not the call
            float r0 = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup < r0 + 4f) yield return null;
            var now = File.ReadAllBytes(sav); bool same = now.Length == was.Length && File.GetLastWriteTimeUtc(sav) == stamp; for (int i = 0; same && i < now.Length; i++) same = now[i] == was[i];
            bool bench = CraftSlice.I && CraftSlice.I.BenchBuilt; int boxes = StorageBoxes.I ? StorageBoxes.I.All.Count : 0, hearths = LoopHearth.I ? LoopHearth.I.All.Count : 0;
            Say(GE.Survival.Hud.World.StartAsk.Answer == 2 && GE.Survival.Hud.World.StartAsk.Said == "new world" && !GE.Survival.Hud.World.StartAsk.Asking && Time.timeScale > 0f, $"answered \"new world\" with N: the question is gone, time runs (scale {Time.timeScale}), the game said \"{GE.Survival.Hud.World.StartAsk.Said}\"");
            Say(SaveParts.Read == 0 && !bench && boxes == 0 && hearths == 0 && bag && bag.Inv.Total == things, $"nothing was loaded: {SaveParts.Read} blocks read, {(bench ? "A BENCH" : "no bench")}, {boxes} boxes, {hearths} hearths, the pack as the start gave it ({things} things, now {(bag ? bag.Inv.Total : -1)})");
            Say(same, $"the old save file is as it was 4 s later: {now.Length} bytes, the same bytes, the same time stamp (it changes when he next saves with ALT+F5)");
            Log("   --   NOT played here: the key N and the question's picture (no window in this run)");
        }

        static bool BodyNear(string a, string b)
        {
            var re = new System.Text.RegularExpressions.Regex(@"^body: warmth (-?[0-9.]+), health (-?[0-9.]+)$"); var ma = re.Match(a); var mb = re.Match(b);
            if (!ma.Success || !mb.Success) return false; var ci = System.Globalization.CultureInfo.InvariantCulture;
            return Mathf.Abs(float.Parse(ma.Groups[1].Value, ci) - float.Parse(mb.Groups[1].Value, ci)) <= 0.3f && Mathf.Abs(float.Parse(ma.Groups[2].Value, ci) - float.Parse(mb.Groups[2].Value, ci)) <= 0.3f;
        }
        static IEnumerator RunPackSave(bool write)
        {
            yield return Play(true);
            if (errors.Count > 0) { Log($"   --   {errors.Count} error(s) logged by the editor before the play began, not counted: {errors[0]}"); errors.Clear(); }
            if (packNew) { packNew = false; yield return NewAtStart(); yield break; }
            if (!write) yield return AskAtStart(); // time stands under the question: it is answered before anything waits in game time
            yield return Until(() =>
            {
                O = Object.FindAnyObjectByType<OneRig>();
                Wood = Object.FindAnyObjectByType<WoodFireRig>();
                H = Object.FindAnyObjectByType<GameHud>();
                Cold = Object.FindAnyObjectByType<ColdBody>();
                return O && O.Ready && Wood && Wood.Ready && H && H.Pack && WorldPlayer.I && CrashWatchPatrol.I && CrashWatchRig.I && CrashWatchRig.I.HullNightLaid;
            }, 400);
            while (CrashWatchRestart.BlackUp) yield return null;
            GateInput.Begin();
            CursorGate.Driven = Application.isBatchMode;
            yield return Wait(8);
            yield return GateInput.Click();
            keepWell = true;
            foreach (var l in Object.FindObjectsByType<GE.Survival.Swarm.SwarmLife>(FindObjectsSortMode.None)) l.enabled = false;
            foreach (var death in Object.FindObjectsByType<CrashWatchDeath>(FindObjectsSortMode.None)) death.enabled = false;
            var bag = Object.FindAnyObjectByType<LoopInventory>(); var v = bag.Inv;
            Say(SaveParts.On && GridBuild.FrameOn && OneWindow.On, $"the rows are read: save.carried {SaveParts.On}, grid.frame {GridBuild.FrameOn}, play.one_window {OneWindow.On}");
            if (!SaveParts.On) yield break;
            bool win = O.Valley is IWindowSave ws && ws.Windowed; Say(win, "the ground is the seeded world: the save is the game's own (ALT+F5 and ALT+F9)"); if (!win) yield break;
            Directory.CreateDirectory(PackDir); string sav = Path.Combine(PackDir, "carried.sav"), want = Path.Combine(PackDir, "carried.txt");
            yield return Kept(3);

            if (write)
            {
                O.Clock.Set(DayClock.DayS(O.DaySettings.clock) * 0.5f); O.Snow.SetWeatherNow(WeatherKind.Clear);
                keepWell = false; // his warmth and health are his own here: they are saved
                var hull = O.Valley.Player.transform.position; var cs = CraftSlice.I; var patrol = CrashWatchPatrol.I; double now = O.Valley.Ground.PlayTime;
                // ---- a bench, set by the piece's own call well away from the hull ----
                // JOINT-16 (the Lead 1 Jan; a3: the old line wanted 6 of 9 wreck metal): the bench's one price is 4 sticks (pieces.csv bench, his word
                // "4 stick to make bench.. that is enough"). It is set FIRST, from 4 sticks of its own, so the pack filled below is the one saved
                bag.HandBackForLoad(); v.Clear(); v.Selected = -1;
                { (float cm, float len) bs = (2f, 0.7f); foreach (var k in WoodFire.Kinds) if (k.kind == "stick") bs = (k.cm, k.len); for (int i = 0; i < 4; i++) { var p = Wood.W.MakeOf("stick", bs.cm, bs.len, 0.3f, Vector3.zero, Vector3.right * bs.len); v.Add(LoopInventory.IdOf(p), p); } }
                v.Add("metal", "metal"); int benchTotal0 = v.Total;
                var at = Ground(hull + new Vector3(45f, 0f, 20f)); O.Move.Place(Ground(at + new Vector3(2.5f, 0f, 0f)), 270f); yield return Kept(3);
                var piece = (IBuildExtraAt)cs; bool okAt = piece.OkAt(at, 90f, out string whyAt); if (okAt) piece.SetAt(at, 90f, out whyAt);
                yield return Kept(2);
                Say(okAt && cs.BenchBuilt && v.CountOf("stick") == 0 && v.CountOf("metal") == 1 && v.Total == benchTotal0 - 4, $"a bench is set 2.5 m from him ('{whyAt}'): its price, 4 sticks, paid and nothing else ({v.CountOf("stick")} sticks and {v.CountOf("metal")} of 1 wreck metal left; {benchTotal0} things -> {v.Total})");
                // ---- the pack and the bar ----
                bag.HandBackForLoad(); v.Clear(); v.Selected = -1;
                void Give(string id, int n) { for (int i = 0; i < n; i++) v.Add(id, id); }
                Give("cobble", 14); Give("scrap", 5); Give("metal", 9); Give(CrashWatchPatrol.MagId, 2); Give("axe", 1); Give(LoopInventory.Match, 3); Give(GridBuild.HammerId, 1);
                (float cm, float len) stick = (2f, 0.7f); foreach (var k in WoodFire.Kinds) if (k.kind == "stick") stick = (k.cm, k.len);
                for (int i = 0; i < 4; i++)
                {
                    var p = Wood.W.MakeOf("stick", stick.cm, stick.len, 0.3f, Vector3.zero, Vector3.right * stick.len);
                    if (i == 1) for (int g = 0; g < p.S.Length; g++) { p.S[g].Water *= 0.5f; } // half dried
                    if (i == 2) for (int g = 0; g < p.S.Length; g++) { p.S[g].Kg *= 0.6f; p.S[g].Water = 0f; p.S[g].Charred = true; } // part burnt, dry
                    v.Add(LoopInventory.IdOf(p), p);
                }
                HotKind stone = null; foreach (var k in HotCarry.Kinds) if (k.Id == "hot_stone") stone = k; stone ??= HotCarry.Kinds.Count > 0 ? HotCarry.Kinds[0] : null;
                if (stone != null) v.Add(stone.Id, new HotThing(stone, stone.StartC - 120f, now));
                // out of the order the pack gives: two bar places and two pack places change
                int stickAt = -1; for (int i = 0; i < v.Size; i++) if (v.Slots[i].Id == "stick") stickAt = i;
                v.Swap(0, 6); v.Swap(1, v.BarSlots + 11); if (stickAt >= 0 && stickAt != 3) v.Swap(stickAt, 3);
                Say(v.Slots[3].Id == "stick" && v.Slots[3].Count >= 1, $"the pack is filled: {v.Total} things, the sticks on bar place 4 ({v.Slots[3].Count})");
                // ---- worn ----
                var lamp = GE.Survival.Rig.HeadLamp.I; if (lamp) { lamp.Wear(new CellPower.Kept { kind = "power_cell", charge = CellPower.ChargeOf("power_cell") * 0.37f }); lamp.Click(); }
                var shoes = GE.Survival.Rig.Snowshoes.I; if (shoes) shoes.Wear();
                if (GE.Survival.Camp.FrozenDead.I) GE.Survival.Camp.FrozenDead.I.SetClothes(true);
                if (Heater.I) { Heater.I.Wear(); if (stone != null) HotCarry.PutIn(new HotThing(stone, stone.StartC - 60f, now)); }
                Say(lamp && lamp.Worn && shoes && shoes.Worn && GE.Survival.Camp.FrozenDead.ClothesOn && Heater.I && Heater.I.Worn && HotCarry.InHeater.Count == 1,
                    $"worn: head light {(lamp ? lamp.Worn.ToString() : "none")} (on {(lamp ? lamp.On.ToString() : "-")}), snowshoes {(shoes ? shoes.Worn.ToString() : "none")}, clothes {GE.Survival.Camp.FrozenDead.ClothesOn}, heater {(Heater.I ? Heater.I.Worn.ToString() : "none")} with {HotCarry.InHeater.Count} hot thing in it");
                // ---- the rifle, its magazine part used ----
                int size = patrol.Gun ? patrol.Gun.Frames[3].MagSize : 0; patrol.RifleFromSave(true, Mathf.Max(1, size / 2 - 1), 1);
                Say(patrol.HasRifle && patrol.Gun && patrol.Gun.Frames[3].Mag == Mathf.Max(1, size / 2 - 1), $"the rifle in his hands: {(patrol.Gun ? patrol.Gun.Frames[3].Mag : 0)} of {size} rounds in it, {patrol.PackMags} magazines in the pack");
                // ---- a storage box with things in it and a stone hearth, both beside him ----
                var me = O.Valley.Player.transform.position; StorageBox box = null; LoopHearth.Hearth hearth = null;
                if (StorageBoxes.I)
                {
                    box = StorageBoxes.I.Build(Ground(me + new Vector3(0f, 0f, 2.2f)), 40f);
                    for (int i = 0; i < 7; i++) box.Inside.Add("cobble", "cobble"); box.Inside.Add(CrashWatchPatrol.MagId, CrashWatchPatrol.MagId);
                    var wet = Wood.W.MakeOf("stick", stick.cm, stick.len, 0.45f, Vector3.zero, Vector3.right * stick.len); box.Inside.Add(LoopInventory.IdOf(wet), wet);
                    box.Inside.Swap(0, 5);
                }
                if (LoopHearth.I) { hearth = LoopHearth.I.Set(Ground(me + new Vector3(-3f, 0f, 1f)), 0.8f); hearth.PaidKg = 12.5f; }
                Say(box != null && box.Inside.Total == 9 && hearth != null, $"a storage box 2.2 m from him holds {(box != null ? box.Inside.Total : 0)} things (stones on its place 6, a magazine, a wet stick), a stone hearth of {(hearth != null ? hearth.Stones.Count : 0)} stones 3 m from him");
                // ---- the world: one thaw site part thawed, another thawed and emptied; two of the frozen dead searched ----
                // JOINT-16 (Lead): the two sites NEAREST him, not the list's first two (with place.fill those can lie anywhere)
                int sites = CrashWatchThaw.SiteCount, n0 = -1, n1 = -1;
                if (CrashWatchThaw.World != null) { var me2 = new Vector2(me.x, me.z); var tws = CrashWatchThaw.World.Sites; for (int i = 0; i < tws.Count; i++) { float d = (tws[i].At - me2).sqrMagnitude; if (n0 < 0 || d < (tws[n0].At - me2).sqrMagnitude) { n1 = n0; n0 = i; } else if (n1 < 0 || d < (tws[n1].At - me2).sqrMagnitude) n1 = i; }
                    if (n1 >= 0) Log($"   the two nearest sites: {tws[n0].Kind.Id} {(tws[n0].At - me2).magnitude:0} m, {tws[n1].Kind.Id} {(tws[n1].At - me2).magnitude:0} m from him"); }
                bool thawSet = n1 >= 0 && CrashWatchThaw.GateSet(n0, 0.42f, false) && CrashWatchThaw.GateSet(n1, 1f, true);
                var fd = GE.Survival.Camp.FrozenDead.I; int shut = 0; if (fd) for (int i = 0; i < fd.Bodies.Count && shut < 2; i++) { fd.SearchedFromSave(fd.Bodies[i]); shut++; }
                Say(thawSet && shut == 2, $"the world: {sites} thaw sites, the nearest set to 0.42 thawed and the next thawed and emptied (set by the check, not by a fire); {shut} of the {(fd ? fd.Bodies.Count : 0)} frozen dead marked searched");
                // ---- the bar's stick in the hand, his body not full ----
                bag.Select(3); yield return Kept(2);
                Cold.Warmth = 61.5f; Cold.Health = 83.25f;
                Say(bag.HandPiece != null, $"bar place 4 is in the hand: a stick is out of its place and held ({v.Slots[3].Count} left in the place)");
                // ---- two branches in his arms (picked up by the rig's own take) ----
                var feet = O.Valley.Player.transform; int inArms = 0;
                for (int i = 0; i < 2; i++) { var br = Wood.W.Make("branch", 0.2f, Vector3.zero, Vector3.right); Wood.W.Pieces.Add(br); Wood.PlaceAt(br, feet.position + feet.forward * 0.7f, feet.right); yield return Kept(1); if (Wood.TakeIntoHand(br)) inArms++; yield return Kept(1); }
                bool barStill = bag.HandPiece != null;
                Say(inArms == 2 && Wood.Hands.Count >= 2, $"two branches are in his arms ({Wood.Hands.Count} pieces in the hands{(barStill ? ", the bar's stick among them" : "; the bar's stick went back to its place")})");
                // JOINT-16 (the Lead 1 Jan): the stick by count: the bar's sticks and the one in his hands or arms are the 4 he had, and the load gives back 4
                int sticksHeld = 0; foreach (var hp in Wood.Hands) if (hp != null && hp.Kind == "stick") sticksHeld++;
                Say(v.CountOf("stick") + sticksHeld == 4, $"the sticks by count before the save: {v.CountOf("stick")} on bar place 4 + {sticksHeld} in his hands or arms = 4");
                // JOINT-16 (pack save a1 counted 5: a stick of the land lay within 3 m): the loose sticks there before the save are written too
                int looseW = 0; { var hw = O.Valley.Player.transform.position; foreach (var wp in Wood.W.Pieces) if (!wp.Held && wp.Kind == "stick" && Vector3.Distance(wp.Mid, hw) < 3f) looseW++; }
                File.WriteAllText(Path.Combine(PackDir, "sticks.txt"), $"{v.CountOf("stick") + sticksHeld} {looseW}");
                var lines = PackLines(bag); File.WriteAllLines(want, lines); int things0 = PackSave.Saved;
                File.WriteAllText(Path.Combine(PackDir, "arms.txt"), (Wood.Hands.Count - (barStill ? 1 : 0)).ToString());
                string said = O.SaveDebug(sav);
                Say(said.StartsWith("saved") && File.Exists(sav) && SaveParts.BytesWritten > 0 && SaveParts.Failed == 0, $"saved: \"{said}\"; the carried section is {SaveParts.BytesWritten} bytes, {SaveParts.Written} blocks, {PackSave.Saved - things0} things of the pack ({SaveParts.Failed} blocks failed: '{SaveParts.LastWhy}'); {StandSave.BoxesSaved} box, {StandSave.HearthsSaved} hearth, {PackSave.ArmsSaved} pieces from his arms");
                Say(PackSave.Unknown == 0, $"no thing of a kind the save does not know ({PackSave.Unknown})");
                foreach (var s in lines) Log("   --   " + s);
                // ---- the switch off: the file is today's file, byte for byte (the same moment saved again without the section) ----
                string offSav = Path.Combine(PackDir, "off.sav"); long section = SaveParts.BytesWritten; SaveParts.On = false; string saidOff = O.SaveDebug(offSav); SaveParts.On = true;
                byte[] onB = File.ReadAllBytes(sav), offB = File.ReadAllBytes(offSav); int pre = 0; while (pre < offB.Length && pre < onB.Length && onB[pre] == offB[pre]) pre++;
                int post = 0; while (post < offB.Length - pre && onB[onB.Length - 1 - post] == offB[offB.Length - 1 - post]) post++;
                Say(saidOff.StartsWith("saved") && onB.Length > offB.Length && pre + post == offB.Length, $"switch off, the same moment saved again: {offB.Length} bytes, the on file is the same bytes with one piece of {onB.Length - offB.Length} bytes put in at byte {pre} (the section said {section}); nothing else differs");
                // ---- an older save (one without the section) loads as today with the switch on ----
                int read0 = SaveParts.Read, failed0 = SaveParts.Failed; string oldLoad = O.LoadDebug(offSav); yield return Kept(2);
                var kept = PackLines(bag); int moved = 0; for (int i = 0; i < kept.Count && i < lines.Count; i++) if (!kept[i].StartsWith("body:") && !kept[i].StartsWith("bench:") && !kept[i].StartsWith("head light:") && !kept[i].Contains("hot ") && kept[i] != lines[i]) { moved++; Log($"   --   after the old save: \"{kept[i]}\" (was \"{lines[i]}\")"); }
                Say(oldLoad.StartsWith("loaded") && SaveParts.Read == read0 && SaveParts.Failed == failed0 && moved == 0, $"a save without the section loads as today with the switch on: \"{oldLoad}\", no block read, what he carries is left as it was ({moved} lines moved; his body, the light's cell and the hot things are left out: they live)");
                Log("   --   the game is closed now (this run ends); PackSaveRead is a new start");
                yield break;
            }

            // ===== a new start of the game: nothing of the last run is in memory =====
            Say(File.Exists(sav) && File.Exists(want), $"the save and the list of the run before are there ({(File.Exists(sav) ? new FileInfo(sav).Length / 1024 : 0)} KB)"); if (!File.Exists(sav) || !File.Exists(want)) yield break;
            string loaded = askSaid; var got = askGot ?? PackLines(bag); var wanted = new List<string>(File.ReadAllLines(want));
            Say(loaded.StartsWith("loaded") && SaveParts.Failed == 0, $"loaded: \"{loaded}\"; {SaveParts.Read} blocks put back, {SaveParts.Skipped} not known, {SaveParts.Failed} failed ('{SaveParts.LastWhy}')");
            yield return Frames(4); int armsWant = int.Parse(File.ReadAllText(Path.Combine(PackDir, "arms.txt"))); int near = 0, nearAll = 0; var here = O.Valley.Player.transform.position;
            foreach (var p in Wood.W.Pieces) if (!p.Held && Vector3.Distance(p.Mid, here) < 3f) { nearAll++; if (p.Kind == "branch") near++; }
            // the third piece is the stick of bar place 4: taking the branches up moved it from the hand into the arms, so it is the arms' (the bar keeps 3)
            Say(PackSave.ArmsLaid == armsWant && near == 2 && nearAll >= armsWant && armsWant >= 2, $"the wood of his arms: {armsWant} pieces saved, {PackSave.ArmsLaid} laid at his feet by the load, {near} branches and {nearAll - near} other loose pieces lie within 3 m (they are not put back into the arms)");
            { var swl = File.Exists(Path.Combine(PackDir, "sticks.txt")) ? File.ReadAllText(Path.Combine(PackDir, "sticks.txt")).Trim().Split(' ') : new[] { "-1" };
              int sw = int.Parse(swl[0]), land = swl.Length > 1 ? int.Parse(swl[1]) : 0, held = 0, loose = 0;
              foreach (var hp in Wood.Hands) if (hp != null && hp.Kind == "stick") held++;
              foreach (var p in Wood.W.Pieces) if (!p.Held && p.Kind == "stick" && Vector3.Distance(p.Mid, here) < 3f) loose++;
              Say(bag.Inv.CountOf("stick") + held + loose - land == sw, $"the sticks by count after the load: {bag.Inv.CountOf("stick")} on the bar + {held} in his hands + {loose} at his feet - {land} of the land that lay there before the save = {sw} saved (not one lost, not one doubled)"); }
            // the bench comes with its land page a moment later: its line is compared after that
            int same = 0, diff = 0;
            for (int i = 0; i < Mathf.Max(got.Count, wanted.Count); i++)
            {
                string a = i < wanted.Count ? wanted[i] : "(no line)", b = i < got.Count ? got[i] : "(no line)";
                if (a.StartsWith("bench:")) continue;
                // JOINT-16 (c1: health 85.9 saved, 86.0 read): his body lives in the frames between the load and this reading; a body line
                // counts as the same within 0.3 of warmth and of health, any more is a fault
                if (a == b || BodyNear(a, b)) same++; else { diff++; Say(false, $"saved  \"{a}\"\n        loaded \"{b}\""); }
            }
            Say(diff == 0 && same >= 10, $"every line of what he carried is the same after the load: {same} lines, {diff} differ");
            yield return Until(() => CraftSlice.I && CraftSlice.I.BenchBuilt, 60); yield return Kept(2);
            var after = PackLines(bag); string benchWant = wanted[wanted.Count - 1], benchGot = after[after.Count - 1];
            Say(benchWant == benchGot && benchWant != "bench: none", $"the bench: saved \"{benchWant}\", loaded \"{benchGot}\"");
            yield return Kept(2); after = PackLines(bag); int drift = 0; for (int i = 0; i < wanted.Count && i < after.Count; i++) if (!wanted[i].StartsWith("body:") && !wanted[i].StartsWith("bench:") && !wanted[i].StartsWith("head light:") && !wanted[i].Contains("hot ") && after[i] != wanted[i]) { drift++; Log($"   --   4 s later: \"{after[i]}\" (saved \"{wanted[i]}\")"); }
            Say(drift == 0, $"4 s of play later the pack, the bar, the box, the hearth, the worn things and the rifle still read the same ({drift} lines moved; his body, the light's cell and the hot things are left out: they live)");
            Say(bag.HandPiece != null || bag.FromBar != null, "the stick of bar place 4 is in his hand again");
            // ===== save and load twice in a row (the check's own second file): nothing doubles =====
            {
                yield return Frames(4); string two = Path.Combine(PackDir, "twice.sav"); var before = PackLines(bag); int total0 = v.Total; string said2 = "";
                System.Func<int> lying = () => { int n = 0; var me = O.Valley.Player.transform.position; foreach (var p in Wood.W.Pieces) if (p.Kind == "branch" && !p.Held && Vector3.Distance(p.Mid, me) < 3f) n++; return n; };
                int wood0 = lying(), pieces0 = Wood.W.Pieces.Count;
                for (int k = 0; k < 2; k++) { said2 += O.SaveDebug(two).Split(':')[0] + ", "; said2 += O.LoadDebug(two) + (k == 0 ? "; " : ""); yield return Frames(6); }
                var twice = PackLines(bag); int moved2 = 0; for (int i = 0; i < Mathf.Max(before.Count, twice.Count); i++) { string a = i < before.Count ? before[i] : "(no line)", b = i < twice.Count ? twice[i] : "(no line)"; if (a.StartsWith("body:") || a.StartsWith("head light:") || a.Contains("hot ") || a == b) continue; moved2++; Log($"   --   after two saves and loads: \"{b}\" (was \"{a}\")"); }
                Say(moved2 == 0 && v.Total == total0 && lying() == wood0 && Wood.W.Pieces.Count == pieces0 && PackSave.ArmsWaiting(bag) == 0, $"saved and loaded twice in a row ({said2}): {moved2} lines moved, {total0} -> {v.Total} things in pack and bar (magazines, stones, the cell among them), {wood0} -> {lying()} branches at his feet, {pieces0} -> {Wood.W.Pieces.Count} loose pieces of wood in the world");
            }
            // ===== a death: nothing is carried over it =====
            int lost = bag.LoseAllOnDeath(); yield return Kept(1);
            Say(v.Total <= 6 && v.CountOf("cobble") == 0, $"a death (the game's own call): {lost} things lost, {v.Total} left in the pack (the respawn's matches): the save is not read by a death");
            Log("   --   NOT played here: the death's whole way (dying of cold, the black screen, the respawn), ALT+F5 and ALT+F9 by the keys, the question's keys C and N and its picture (no window in this run), wood carried in the arms, a second player");
        }

        // WALK-PROOF-1 job 1 (home's yes 2 Jan): are thaw sites kept across a save and a walk, with place.fill on (the director's set)?
        // One start of the editor; every file is the check's own (PackDir), never his real save. Site A is thawed part way by the
        // world's own Warm (as a fire does: it tells the land to keep it), site B emptied by the world's own Empty. Then: save, load,
        // compare; walk 800 m away and back, compare; and his order: walk away, save there, load, walk back, compare.
        public static void ThawProof()
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            System.Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            GateRun.Begin();
            mostS = 1500;
            System.Environment.SetEnvironmentVariable("GE_START_SAVE", Path.Combine(PackDir, "thaw_none.sav"));
            Begin(thawRead ? "thaw_proof_read.txt" : "thaw_proof.txt", RunThawProof());
        }
        /// <summary>WALK-PROOF-1: a NEW start of the editor loads the save made 800 m away by ThawProof (save, close, load), then he walks back</summary>
        public static void ThawProofRead() { thawRead = true; ThawProof(); }
        static bool thawRead;
        static IEnumerator RunThawProof()
        {
            bool read = thawRead; thawRead = false;
            yield return Play(true);
            if (errors.Count > 0) { Log($"   --   {errors.Count} error(s) logged before the play began, not counted: {errors[0]}"); errors.Clear(); }
            yield return Until(() => { O = Object.FindAnyObjectByType<OneRig>(); return O && O.Ready && CrashWatchRig.I && CrashWatchRig.I.HullNightLaid; }, 400);
            while (CrashWatchRestart.BlackUp) yield return null;
            GateInput.Begin(); CursorGate.Driven = Application.isBatchMode; yield return Wait(8); yield return GateInput.Click();
            keepWell = true;
            foreach (var l in Object.FindObjectsByType<GE.Survival.Swarm.SwarmLife>(FindObjectsSortMode.None)) l.enabled = false;
            foreach (var death in Object.FindObjectsByType<CrashWatchDeath>(FindObjectsSortMode.None)) death.enabled = false;
            Say(SaveParts.On && CrashWatchThaw.Fill, $"the rows are read: save.carried {SaveParts.On}, place.fill (the sites by the land) {CrashWatchThaw.Fill}");
            if (!SaveParts.On || !CrashWatchThaw.Fill) yield break;
            Directory.CreateDirectory(PackDir); string sav1 = Path.Combine(PackDir, "thaw_1.sav"), sav2 = Path.Combine(PackDir, "thaw_2.sav");
            O.Clock.Set(DayClock.DayS(O.DaySettings.clock) * 0.5f); O.Snow.SetWeatherNow(WeatherKind.Clear); yield return Kept(3);
            Vector3 Me() => O.Valley.Player.transform.position; Vector2 Me2() { var p = Me(); return new Vector2(p.x, p.z); }
            IEnumerator Go(Vector2 at) { O.Move.Place(Ground(new Vector3(at.x, 0f, at.y)), 90f); yield return Kept(1.5); }
            // walk in 100 m steps (the ground and the places follow him as on foot, faster)
            IEnumerator Walk(Vector2 to) { var from = Me2(); int n = Mathf.Max(1, Mathf.CeilToInt((to - from).magnitude / 100f)); for (int i = 1; i <= n; i++) yield return Go(Vector2.Lerp(from, to, i / (float)n)); yield return Kept(2); }
            string LineOf(string kind, int n)
            {
                var ww = CrashWatchThaw.World; if (ww == null) return "no thaw world";
                foreach (var x in ww.Sites) if (x.Kind.Id == kind && x.N == n) return $"{kind} {n} at {x.At.x:0.0}, {x.At.y:0.0}: thawed {x.Thaw:0.000}, emptied {x.Emptied}, holds {x.Left.Count}, back at {x.BackAtS:0}";
                return $"{kind} {n}: NOT IN THE LIST (so, to the game, as it was laid)";
            }
            if (read)
            {
                string facts = Path.Combine(PackDir, "thaw_sites.txt"); if (!File.Exists(facts) || !File.Exists(sav2)) { Say(false, "ThawProof's save and notes are not there"); yield break; }
                var fl = File.ReadAllText(facts).Split('\n'); var f = fl[0].Split(' '); var ic = System.Globalization.CultureInfo.InvariantCulture;
                string rA = f[0], rB = f[4]; int rnA = int.Parse(f[1]), rnB = int.Parse(f[5]); Vector2 rAt = new Vector2(float.Parse(f[2], ic), float.Parse(f[3], ic)), rBt = new Vector2(float.Parse(f[6], ic), float.Parse(f[7], ic));
                bool Fresh(string l) => l.Contains("NOT IN THE LIST") || l.Contains("thawed 0.000, emptied False"); Say(Fresh(LineOf(rA, rnA)) && Fresh(LineOf(rB, rnB)), $"before the load a new start has both sites untouched (or not listed): A '{LineOf(rA, rnA)}', B '{LineOf(rB, rnB)}'");
                string ldr = O.LoadDebug(sav2); yield return Kept(3); Log($"   loaded the save made 800 m away in a NEW start: '{ldr}', {SaveParts.Read} blocks, {SaveParts.Failed} failed; he stands {(Me2() - rAt).magnitude:0} m from A");
                Say(ldr.StartsWith("loaded") && SaveParts.Failed == 0, "the load in a new start");
                Say(LineOf(rA, rnA) == fl[1], $"new start, loaded, still 800 m away: A kept? '{LineOf(rA, rnA)}' (was '{fl[1]}')"); Say(LineOf(rB, rnB) == fl[2], $"new start, loaded, still 800 m away: B kept? '{LineOf(rB, rnB)}' (was '{fl[2]}')");
                yield return Walk(rAt + (rAt - rBt).normalized * 6f);
                Say(LineOf(rA, rnA) == fl[1], $"new start, loaded, walked back: A kept? '{LineOf(rA, rnA)}' (was '{fl[1]}')"); Say(LineOf(rB, rnB) == fl[2], $"new start, loaded, walked back: B kept? '{LineOf(rB, rnB)}' (was '{fl[2]}')");
                Say(errors.Count == 0, errors.Count == 0 ? "no error logged" : $"{errors.Count} errors: {errors[0]}"); yield break;
            }
            // 1. two untouched sites near him: look outward until the land shows two
            var w = CrashWatchThaw.World; var home = Me2(); int tries = 0;
            while ((w = CrashWatchThaw.World) != null && w.Sites.FindAll(x => !(x.Thaw > 0f || x.Emptied)).Count < 2 && tries < 24)
            { tries++; float a = tries * 0.9f, r = 150f + 60f * tries; yield return Walk(home + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r); }
            w = CrashWatchThaw.World; var fresh = w == null ? new List<GE.Survival.Thaw.ThawSite>() : w.Sites.FindAll(x => !(x.Thaw > 0f || x.Emptied));
            Say(fresh.Count >= 2, $"two sites near him to work on: {fresh.Count} untouched in the list after {tries} moves, {(Me2() - home).magnitude:0} m from the start");
            if (fresh.Count < 2) yield break;
            var me0 = Me2(); fresh.Sort((x, y) => (x.At - me0).sqrMagnitude.CompareTo((y.At - me0).sqrMagnitude));
            var sA = fresh[0]; var sB = fresh[1]; string idA = sA.Kind.Id, idB = sB.Kind.Id; int nA = sA.N, nB = sB.N; Vector2 atA = sA.At, atB = sB.At;
            yield return Go(atA + (atA - atB).normalized * 6f); Log($"   he stands 6 m from site A ({idA} {nA} at {atA.x:0.0}, {atA.y:0.0}); site B ({idB} {nB}) is {(atB - atA).magnitude:0} m from A");
            float dayS = DayClock.DayS(O.DaySettings.clock); int steps = 0; while (sA.Thaw < 0.42f && steps < 200000) { w.Warm(sA, 20f, true, 5f, dayS); steps++; }
            w.Empty(sB, dayS); sB.Thaw = 1f;
            string Line(string kind, int n, Vector2 at)
            {
                var ww = CrashWatchThaw.World; if (ww == null) return "no thaw world";
                foreach (var x in ww.Sites) if (x.Kind.Id == kind && x.N == n) return $"{kind} {n} at {x.At.x:0.0}, {x.At.y:0.0}: thawed {x.Thaw:0.000}, emptied {x.Emptied}, holds {x.Left.Count}, back at {x.BackAtS:0}";
                return $"{kind} {n}: NOT IN THE LIST (so, to the game, as it was laid)";
            }
            string a0 = Line(idA, nA, atA), b0 = Line(idB, nB, atB);
            Say(sA.Thaw >= 0.42f && sB.Emptied, $"set by the world's own calls: A '{a0}', B '{b0}'");
            IEnumerator Compare(string when)
            {
                yield return Kept(2); string a = Line(idA, nA, atA), b = Line(idB, nB, atB);
                Say(a == a0, $"{when}: A kept? '{a}' (was '{a0}')"); Say(b == b0, $"{when}: B kept? '{b}' (was '{b0}')");
            }
            // 2. save, load, compare (beside the sites)
            string said = O.SaveDebug(sav1); string ld = O.LoadDebug(sav1); Log($"   saved: '{said}'; loaded: '{ld}', {SaveParts.Read} blocks, {SaveParts.Failed} failed");
            Say(said.StartsWith("saved") && ld.StartsWith("loaded") && SaveParts.Failed == 0, "save and load beside the sites");
            yield return Compare("after save and load beside them");
            // 3. walk 800 m away, see the untouched ones go, and back
            var away = atA + new Vector2(800f, 0f); yield return Walk(away);
            Log($"   800 m away: the list holds {CrashWatchThaw.SiteCount} sites (untouched ones leave past {140 + 20} m)");
            yield return Compare("800 m away, in the list");
            yield return Walk(atA + (atA - atB).normalized * 6f); yield return Compare("walked away 800 m and back");
            // 4. his order: walk away first, save there, load, walk back
            yield return Walk(away); said = O.SaveDebug(sav2); ld = O.LoadDebug(sav2); Log($"   saved 800 m away: '{said}'; loaded: '{ld}', {SaveParts.Read} blocks, {SaveParts.Failed} failed");
            Say(said.StartsWith("saved") && ld.StartsWith("loaded") && SaveParts.Failed == 0, "save and load 800 m away");
            yield return Compare("saved and loaded 800 m away, before walking back");
            yield return Walk(atA + (atA - atB).normalized * 6f); yield return Compare("saved 800 m away, loaded, walked back");
            File.WriteAllText(Path.Combine(PackDir, "thaw_sites.txt"), $"{idA} {nA} {atA.x} {atA.y} {idB} {nB} {atB.x} {atB.y}\n{a0}\n{b0}");
            Say(errors.Count == 0, errors.Count == 0 ? "no error logged" : $"{errors.Count} errors: {errors[0]}");
        }
    }
}
