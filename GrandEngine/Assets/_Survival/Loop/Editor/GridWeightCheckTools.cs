using System.Collections;
using System.Collections.Generic;
using System.IO;
using GE.Survival.Fire;
using GE.Survival.Loop.Grid;
using GE.Survival.Terrain;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.Loop.EditorTools
{
    // The same run pays off a sledge with hauling by weight off and lays the rest of a too big piece on real ground.
    // BUILD-1 (Lead 31 Dec): with haul.one_weight on a hand-made test stick on the far pad once got a weight that is not a number.
    // This run asks whether that can happen in play: the seeded world with the director's switches (haul.one_weight on,
    // haul.by_weight off, grid.frame on), wood made in several ways, and after each way every piece is read for a number that is
    // not one, and the log for a refused body weight.
    //   Unity -batchmode -nographics -executeMethod GE.Survival.Loop.EditorTools.LoopTools.GridWeightCheck -gridSeed 1
    public static partial class LoopTools
    {
        public static void GridWeightCheck()
        {
            int seed = 1; var args = System.Environment.GetCommandLineArgs(); int ai = System.Array.IndexOf(args, "-gridSeed");
            if (ai >= 0 && ai + 1 < args.Length) int.TryParse(args[ai + 1], out seed);
            GateGo(GridWeightRun(seed), "Assets/_Survival/LoopScene/Scenes/Survival_Loop.unity", () =>
            { foreach (var id in AssetDatabase.FindAssets("t:TerrainSettings")) { var ts = AssetDatabase.LoadAssetAtPath<TerrainSettings>(AssetDatabase.GUIDToAssetPath(id)); ts.newSeedEachPlay = false; ts.seed = seed; EditorUtility.SetDirty(ts); } });
        }
        static int weightBad; static string weightFirst = "";
        static void WeightLog(string msg, string stack, LogType type) { if (type != LogType.Log && (msg.Contains("NaN") || msg.Contains("is not valid"))) { weightBad++; if (weightFirst == "") weightFirst = msg.Length > 200 ? msg.Substring(0, 200) : msg; } }
        static bool Num(float f) => !float.IsNaN(f) && !float.IsInfinity(f);
        static bool Num(Vector3 v) => Num(v.x) && Num(v.y) && Num(v.z);
        static void WeightScan(string what, bool probe = false)
        {
            var w = W.W; int bad = 0; string first = ""; var kinds = new SortedDictionary<string, int>();
            foreach (var p in w.Pieces)
            {
                kinds[p.Kind] = kinds.TryGetValue(p.Kind, out int c) ? c + 1 : 1;
                bool ok = Num(p.Cm) && Num(p.Len) && Num(p.A) && Num(p.B) && Num(p.Kg);
                foreach (var s in p.S) if (!Num(s.Kg) || !Num(s.Kg0) || !Num(s.Water)) ok = false;
                if (!ok) { bad++; if (first == "") first = $"{p.Kind} {p.Id}: cm {p.Cm}, len {p.Len}, kg {p.Kg}, A {p.A}, B {p.B}, seg0 kg {p.S[0].Kg} kg0 {p.S[0].Kg0} water {p.S[0].Water}, held {p.Held}"; }
            }
            var ks = new List<string>(); foreach (var kv in kinds) ks.Add($"{kv.Value} {kv.Key}");
            string line = $"WEIGHT {what}: {w.Pieces.Count} pieces ({string.Join(", ", ks)}); {bad} with a number that is not one{(bad > 0 ? " (first: " + first + ")" : "")}; {weightBad} such lines in the log so far{(weightFirst != "" ? " (first: " + weightFirst + ")" : "")}";
            if (probe) Debug.Log("LOOPC probe: " + line); else Check(bad == 0 && weightBad == 0, line);
        }
        static IEnumerator GridWeightRun(int seed)
        {
            float t = Time.time;
            while ((W == null || !W.Ready || I == null || I.Inv == null || O == null || O.Valley == null || O.Valley.Ground == null || !O.Valley.Player) && Time.time - t < 240f) yield return null;
            if (W == null || !W.Ready || I == null || O == null || O.Valley == null) { Check(false, $"seed {seed}: the seeded world did not come up"); Done(); yield break; }
            var o = O; var gd = o.Valley.Ground; var pl = o.Valley.Player.transform; Time.captureFramerate = 30; weightBad = 0; weightFirst = ""; Application.logMessageReceived += WeightLog;
            var one = GE.Survival.Core.SheetRows.switches.Find(x => x.Name == "haul.one_weight");
            Check(one != null, "the switch haul.one_weight is in the list"); if (one == null) { Application.logMessageReceived -= WeightLog; Done(); yield break; }
            FrameSwitchSet(true); string lookB = GridBuildHome.Look(W); Check(Object.FindAnyObjectByType<GridBuild>(), $"with grid.frame on the builder is in the seeded world (\"{lookB}\")"); one.Set(GE.Survival.Core.SheetRows.StaticSwitch.One, 1f); HaulRules.Live.byWeight = false; yield return Seconds(4f);
            var w = W.W; Vector3 At(float fwd, float side) { var p = pl.position + pl.forward * fwd + pl.right * side; p.y = gd.SurfaceHeight(p.x, p.z) + 0.15f; return p; }
            Debug.Log($"LOOPC WEIGHT seed {seed}: haul.one_weight {GE.Survival.FireScene.ArmfulSettings.OneWeight}, haul.by_weight {HaulRules.Live.byWeight}, grid.frame on; the ground under him {gd.SurfaceHeight(pl.position.x, pl.position.z):0.00}");
            WeightScan("the land's own wood as the world starts");
            one.Set(GE.Survival.Core.SheetRows.StaticSwitch.One, 0f); yield return Frames(10); one.Set(GE.Survival.Core.SheetRows.StaticSwitch.One, 1f); yield return Frames(10);
            WeightScan("the switch turned off and on again");
            // made as the game's own makers do (WoodFire.MakeOf), lying on real ground
            var made = new List<WoodPiece>(); int i = 0;
            foreach (var kind in new[] { "stick", "twig", "log", "round" })
            { var a = At(2f, -1.5f + i++); var q = w.MakeOf(kind, kind == "round" ? 22f : kind == "log" ? 12f : kind == "twig" ? 1f : 3f, 0.9f, 0.2f, a - pl.right * 0.45f, a + pl.right * 0.45f); w.Pieces.Add(q); made.Add(q); }
            yield return Seconds(2f); WeightScan("a stick, kindling, a split log and a round made on the ground");
            // a stick of the land really taken into the pack (the pack's own Store) and dropped out again
            {
                var pack = I.Inv; WoodPiece land = null; float ld = float.MaxValue;
                string no = ""; int refusedN = 0;
                foreach (var p in w.Pieces) { if (p.Kind != "stick" || p.Held || p.Carried || made.Contains(p)) continue; if (!I.OneHand(p, out string wh)) { refusedN++; if (no == "") no = wh; continue; } float d = (p.Mid - pl.position).magnitude; if (d < ld) { ld = d; land = p; } }
                Debug.Log($"LOOPC WEIGHT the pack's one-hand rule refuses {refusedN} of the land's sticks (first reason: '{no}')");
                float kg0 = land != null ? GE.Survival.FireScene.ArmfulSettings.KgOf(land) : 0f; int had = pack.CountOf("stick");
                bool stored = land != null && I.Store(land); yield return Frames(5); int inPack = pack.CountOf("stick");
                int slot = -1; for (int n = 0; n < pack.Slots.Length; n++) if (!pack.Slots[n].Empty && pack.Slots[n].Id == "stick") slot = n;
                int before = w.Pieces.Count; if (slot >= 0) I.DropOut(slot, 1); yield return Seconds(2f);
                bool sameBack = land != null && w.Pieces.Contains(land); float kg1 = sameBack ? GE.Survival.FireScene.ArmfulSettings.KgOf(land) : 0f;
                Check(stored && inPack == had + 1 && w.Pieces.Count == before + 1 && sameBack && Num(land.A) && Num(land.B) && Mathf.Abs(kg1 - kg0) < 0.01f,
                    $"WEIGHT a stick of the land ({ld:0.0} m off, {kg0:0.00} kg) taken into the pack (stored {stored}, {had} -> {inPack} sticks in it) and dropped out again ({w.Pieces.Count - before} new piece on the ground, the same stick {sameBack}, {kg1:0.00} kg)");
                WeightScan("after that stick went into the pack and out again");
            }
            // an armful put down by the rig's own call
            { var a = pl.position + Vector3.up; var st = w.MakeOf("stick", 3f, 0.9f, 0f, a, a + pl.right * 0.9f); w.Pieces.Add(st); st.Held = true; W.Hands.Add(st); yield return Frames(4); W.QAll(); yield return Seconds(2f); }
            WeightScan($"a stick in the hands, put down by the hold of Q ({W.Hands.Count} left in the hands)");
            // the game's own save and load
            string dir = Path.Combine(Path.GetTempPath(), "grid-weight-check"); Directory.CreateDirectory(dir); string sv = Path.Combine(dir, "w.sav");
            string said = o.SaveDebug(sv); yield return Seconds(1f); string back = o.LoadDebug(sv); yield return Seconds(4f);
            WeightScan($"saved and loaded (\"{said}\", \"{back}\")");
            // what the pad's check did: a stick held, then taken away as stock while the switch is turned
            { var a = pl.position + Vector3.up; var st = w.MakeOf("stick", 3f, 0.9f, 0f, a, a + pl.right * 0.9f); w.Pieces.Add(st); st.Held = true; W.Hands.Add(st); yield return Frames(4);
              W.Hands.Remove(st); st.Held = false; HaulStock.TakeCount("stick", 1, st.Mid, 1.5f); if (w.Pieces.Contains(st)) w.Pieces.Remove(st);
              one.Set(GE.Survival.Core.SheetRows.StaticSwitch.One, 0f); yield return Frames(10); one.Set(GE.Survival.Core.SheetRows.StaticSwitch.One, 1f); yield return Seconds(1f); }
            WeightScan("the pad check's own steps on real ground (a held stick taken away as stock, the switch turned)");
            // ---- pay off the sledge with hauling by weight off (the director's switches), and the rest of a too big piece laid on real ground ----
            {
                var g = Object.FindAnyObjectByType<GridBuild>(); var hl = Object.FindAnyObjectByType<LoopHaul>();
                Check(g && hl && !hl.On, $"the builder and the hauling are in the seeded world, hauling by weight is off ({(hl ? hl.On.ToString() : "no hauling")})");
                if (g && hl && !hl.On)
                {
                    // ---- a log laid by HaulStock.Put weighs what was asked: the switch on and off, wood sizes 1 and 2, on both sides of the log / trunk border ----
            {
                float woodWas = GE.Survival.Core.SizeLook.Wood; var lines = new List<string>(); bool allOk = true; var kindsSeen = new HashSet<string>();
                foreach (float size in new[] { 1f, 2f }) foreach (bool on in new[] { true, false })
                {
                    GE.Survival.Core.SizeLook.Wood = size; one.Set(GE.Survival.Core.SheetRows.StaticSwitch.One, on ? 1f : 0f); yield return Frames(6);
                    foreach (string mat in new[] { "log", "plank" }) foreach (float kg in new[] { 6f, 20f, 60f })
                    {
                        // a log: the fire holds the asked weight too. A plank: the one scale (KgOf) says the asked weight; the fire holds it plain
                        var p = HaulStock.Make(W, mat, kg, At(2f, 0f)); float got = GE.Survival.FireScene.ArmfulSettings.KgOf(p); bool okP = Mathf.Abs(got - kg) < 0.02f * kg && (mat != "log" || Mathf.Abs(p.Kg - kg) < 0.02f * kg) && HaulStock.Material(p) == mat;
                        allOk &= okP; kindsSeen.Add($"{(on ? "on" : "off")}/{size:0}/{p.Kind}"); lines.Add($"size {size:0} {(on ? "on" : "off")} {kg:0} kg of {mat} -> a {p.Kind} of {got:0.00} kg, {p.Cm:0.0} cm{(okP ? "" : " WRONG")}");
                        w.Pieces.Remove(p); yield return Frames(2);
                    }
                }
                GE.Survival.Core.SizeLook.Wood = woodWas; one.Set(GE.Survival.Core.SheetRows.StaticSwitch.One, 1f); yield return Frames(6);
                bool both = true; foreach (var st in new[] { "on/1", "off/1", "on/2", "off/2" }) both &= kindsSeen.Contains(st + "/log") && kindsSeen.Contains(st + "/trunk");
                Check(allOk && both, "P: a log and a plank laid by HaulStock.Put weigh what was asked, and each setting made both a log and a trunk: " + string.Join("; ", lines));
            }
            foreach (var q in made) w.Pieces.Remove(q); made.Clear(); yield return Frames(3);
                    bool had = hl.TheSledge != null; var sl = had ? hl.TheSledge : hl.MakeSledge(At(2.5f, 0f), 0f); yield return Frames(3);
                    var a = At(1.5f, 1.2f); var lg = w.MakeOf("log", 14f, 0.9f, 0.1f, a - pl.right * 0.45f, a + pl.right * 0.45f); w.Pieces.Add(lg); yield return Frames(3);
                    float lgKg = GE.Survival.FireScene.ArmfulSettings.KgOf(lg), stray = g.KgNearOf("log"), own = g.KgOwnOf("log");
                    bool laid = hl.LayOn(lg); yield return Frames(3); float onS = g.SledgeKgOf("log"), nearS = g.KgNearOf("log"), home = HaulStock.KgNear("log", pl.position, HammerSettings.Live.nearM);
                    Check(laid && sl.Load.Contains(lg) && Mathf.Abs(onS - lgKg) < 0.05f && Mathf.Abs(nearS - stray) < 0.05f,
                        $"S: a split log of {lgKg:0.00} kg (as a thing, haul.one_weight on) laid on the sledge {(sl.At - pl.position).magnitude:0.0} m from him: the builder counts it ({onS:0.00} kg on the sledge; near or on it {nearS:0.00} kg, {stray:0.00} before it was loaded; HaulStock alone counts {home:0.00} kg; {own:0.00} kg of log things in the pack)");
                    float owe = own + lgKg * 0.6f; var cost = new List<BuildPay.Part> { new BuildPay.Part { Id = "log", Kg = owe, Tag = true } };
                    var was = new HashSet<WoodPiece>(w.Pieces); int load0 = sl.Load.Count, shown0 = sl.Shown.Count;
                    bool ok = BuildPay.Take(cost, out string why); yield return Seconds(2f);
                    WoodPiece rest = null; foreach (var p in w.Pieces) if (!was.Contains(p) && HaulStock.Material(p) == "log") rest = p;
                    float restKg = rest != null ? GE.Survival.FireScene.ArmfulSettings.KgOf(rest) : 0f, gy = rest != null ? gd.SurfaceHeight(rest.Mid.x, rest.Mid.z) : 0f;
                    Check(ok && sl.Load.Count == load0 - 1 && sl.Shown.Count == shown0 - 1 && !sl.Load.Contains(lg),
                        $"S: {owe:0.00} kg of log is paid off the sledge with hauling by weight off: the log leaves the sledge ({load0} -> {sl.Load.Count} on it, {shown0} -> {sl.Shown.Count} drawn) '{why}'");
                    Check(ok && rest != null && Num(rest.A) && Num(rest.B) && Mathf.Abs(restKg - lgKg * 0.4f) < 0.1f && Mathf.Abs(g.RestLooseKg - lgKg * 0.4f) < 0.1f && g.RestLostKg < 0.01f && Mathf.Abs(rest.Mid.y - gy) < 0.6f && (rest.Mid - pl.position).magnitude < 2.5f,
                        $"S: the rest of the too big piece lies at his feet on real ground: {(rest != null ? $"a {rest.Kind} of {restKg:0.00} kg, {(rest.Mid - pl.position).magnitude:0.0} m from him, {rest.Mid.y - gy:0.00} m over the ground" : "NO piece was laid")} (owed back {lgKg * 0.4f:0.00} kg; the builder says {g.RestLooseKg:0.00} kg laid, {g.RestBack} things into the pack, {g.RestLostKg:0.00} kg gone)");
                    float after = g.KgNearOf("log");
                    Check(Mathf.Abs(after - home - lgKg * 0.4f) < 0.1f, $"S: what lies near is the rest and no more ({after:0.00} kg near; {home:0.00} with the log on the sledge, before the pay)");
                    if (rest != null) w.Pieces.Remove(rest); if (!had) hl.ClearSledge(); yield return Frames(5);
                    WeightScan("after the pay off the sledge and the rest laid down");
                    // ---- a real pay with a plank bigger than is owed, haul.one_weight on and wood size 2: paid + rest = the plank before, no kilo more ----
                    {
                        float woodWas2 = GE.Survival.Core.SizeLook.Wood; GE.Survival.Core.SizeLook.Wood = 2f; yield return Frames(6); float nearM = HammerSettings.Live.nearM;
                        var before = new HashSet<WoodPiece>(w.Pieces); var pp = HaulStock.Make(W, "plank", 6f, At(1.2f, -1.2f)); yield return Frames(6);
                        float pk = GE.Survival.FireScene.ArmfulSettings.KgOf(pp), near0 = HaulStock.KgNear("plank", pl.position, nearM), ownP = g.KgOwnOf("plank"), pay = 1.2f;
                        Check(Mathf.Abs(pk - 6f) < 0.02f, $"Q: a plank asked as 6 kg weighs 6 kg on the one scale ({pk:0.00} kg; {near0:0.00} kg of plank near him with it, {ownP:0.00} kg in the pack)");
                        var costP = new List<BuildPay.Part> { new BuildPay.Part { Id = "plank", Kg = ownP + pay, Tag = true } }; bool okQ = BuildPay.Take(costP, out string whyQ); yield return Seconds(2f);
                        WoodPiece restP = null; foreach (var p in w.Pieces) if (!before.Contains(p) && p != pp && HaulStock.Material(p) == "plank") restP = p;
                        float restKgP = restP != null ? GE.Survival.FireScene.ArmfulSettings.KgOf(restP) : 0f, near1 = HaulStock.KgNear("plank", pl.position, nearM);
                        Check(okQ && restP != null && Mathf.Abs(restKgP - g.RestLooseKg) < 0.05f && (w.Pieces.Contains(pp) || Mathf.Abs(restKgP - (pk - pay)) < 0.05f) && Mathf.Abs(near0 - near1 - pay) < 0.05f,
                            $"Q: {pay:0.00} kg of plank paid with {(w.Pieces.Contains(pp) ? "another plank of the land (the check's own still lies there)" : $"the {pk:0.00} kg plank")} on the ground (wood size 2, haul.one_weight on): the rest is {(restP != null ? $"a plank of {restKgP:0.00} kg" : "NOT LAID")}, paid + rest = {pay + restKgP:0.00} kg; near him {near0:0.00} -> {near1:0.00} kg, {near0 - near1:0.00} kg less (the builder says {g.RestLooseKg:0.00} kg laid, {g.RestLostKg:0.00} kg gone) '{whyQ}'");
                        if (restP != null) w.Pieces.Remove(restP); if (w.Pieces.Contains(pp)) w.Pieces.Remove(pp); GE.Survival.Core.SizeLook.Wood = woodWas2; yield return Frames(4);
                    }
                    // ---- the sawing place lays its planks through the same HaulStock.Put (Loop/Processes.cs, Run): one real go at wood size 2 with haul.one_weight on.
                    // Processes.cs is not in every tree this check runs in (it came with joint-15), so it is found by name; where it is missing the line says so and is not counted ----
                    {
                        var tSaw = typeof(HaulStock).Assembly.GetType("GE.Survival.Loop.LoopProcesses"); var tRow = typeof(HaulStock).Assembly.GetType("GE.Survival.Loop.Process");
                        const System.Reflection.BindingFlags Any = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Static;
                        if (tSaw == null || tRow == null) Debug.Log("LOOPC note: R: the sawing place (Loop/Processes.cs) is not in this tree: its go is not run here");
                        else
                        {
                            float woodWas3 = GE.Survival.Core.SizeLook.Wood; GE.Survival.Core.SizeLook.Wood = 2f; yield return Frames(6);
                            var sawWas = Object.FindAnyObjectByType(tSaw) as Component; var sawLp = sawWas ? sawWas : I.gameObject.AddComponent(tSaw); yield return Frames(2);
                            object sawRow = null; foreach (var sr in (System.Collections.IEnumerable)tRow.GetProperty("Live", Any).GetValue(null)) if ((string)tRow.GetField("At").GetValue(sr) == "sawing_place" && (bool)tRow.GetField("ByKg").GetValue(sr)) sawRow = sr;
                            Check(sawRow != null, "R: processes.csv has a row at the sawing place by weight");
                            if (sawRow != null)
                            {
                                float inA = (float)tRow.GetField("InAmount").GetValue(sawRow), outA = (float)tRow.GetField("OutAmount").GetValue(sawRow); string inId = (string)tRow.GetField("In").GetValue(sawRow), outId = (string)tRow.GetField("Out").GetValue(sawRow);
                                var sawFoot = At(3f, 2f); sawFoot.y -= 0.15f; var sawLog = HaulStock.Make(W, inId, inA * 1.2f, sawFoot + pl.forward * 0.5f + Vector3.up * 0.15f); yield return Frames(8);
                                float logKg = GE.Survival.FireScene.ArmfulSettings.KgOf(sawLog), in0 = HaulStock.KgNear(inId, sawFoot, 4f), out0 = HaulStock.KgNear(outId, sawFoot, 4f); var wasS = new HashSet<WoodPiece>(w.Pieces);
                                // he aims at a sawing place whose foot is here and one go ends: the game's own Run, in the frame the aim is set (no sawing place stands, so the next Update drops the aim)
                                tSaw.GetProperty("AimedAt", Any).SetValue(sawLp, "sawing_place"); tSaw.GetProperty("AimedPoint", Any).SetValue(sawLp, sawFoot + Vector3.up * 0.4f); tSaw.GetMethod("Run", Any).Invoke(sawLp, new[] { sawRow });
                                yield return Seconds(2f); float in1 = HaulStock.KgNear(inId, sawFoot, 4f), out1 = HaulStock.KgNear(outId, sawFoot, 4f), took = in0 - in1, madeS = out1 - out0, want = took * outA / inA;
                                var laidS = new List<WoodPiece>(); foreach (var q in w.Pieces) if (!wasS.Contains(q) && HaulStock.Material(q) == outId) laidS.Add(q);
                                Check(took > inA - 0.05f && Mathf.Abs(took - logKg) < 0.05f && laidS.Count > 0 && Mathf.Abs(madeS - want) < 0.02f * want,
                                    $"R: one go of the sawing place (wood size 2, haul.one_weight on, the row {inA:0.#} kg {inId} into {outA:0.#} kg {outId}): the {logKg:0.00} kg log is taken ({took:0.00} kg less {inId} lies there) and {laidS.Count} piece(s) of {outId} are laid weighing {madeS:0.00} kg on the one scale; {took:0.00} x {outA:0.#}/{inA:0.#} = {want:0.00} kg");
                                foreach (var q in laidS) w.Pieces.Remove(q); if (w.Pieces.Contains(sawLog)) w.Pieces.Remove(sawLog);
                            }
                            if (!sawWas) Object.Destroy(sawLp); GE.Survival.Core.SizeLook.Wood = woodWas3; yield return Frames(4);
                        }
                    }
                }
            }
            // ---- no piece through a standing trunk: the square with the trunk is refused, the square right beside it goes ----
            {
                var g = Object.FindAnyObjectByType<GridBuild>(); var trees = Object.FindAnyObjectByType<TerrainTrees>(); var near = new List<(Vector3 at, float r)>();
                if (trees) trees.StandingNear(pl.position, 80f, near);
                Check(g && trees && near.Count > 0, $"T: the land's standing trees are known near him ({near.Count} within 80 m)");
                if (g && near.Count > 0)
                {
                    near.Sort((x, y) => (x.at - pl.position).sqrMagnitude.CompareTo((y.at - pl.position).sqrMagnitude)); bool done = false; string tried = "";
                    foreach (var tr in near)
                    {
                        var c = tr.at; c.y = gd.SurfaceHeight(c.x, c.z); var sAt = c - Vector3.right * g.cellM * 2f; sAt.y = gd.SurfaceHeight(sAt.x, sAt.z); var B = g.SetSlab(sAt, 0f, g.slabR); /* the trunk two squares from the slab's own middle */ yield return Frames(3); if (B == null) { tried += " (no slab)"; continue; }
                        Vector2Int kT = default; float kd = float.MaxValue; foreach (var kv in B.Cells) { var cw = g.CellWorld(B, kv.Key); float d = new Vector2(cw.x - c.x, cw.z - c.z).magnitude; if (d < kd) { kd = d; kT = kv.Key; } }
                        bool okT = g.PieceOk(B, kT, g.Foot(B, kT), out string whyT); int beside = 0, besideGo = 0, besideTree = 0; string whyB = "";
                        foreach (var d4 in new[] { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right })
                        { if (!B.Cells.ContainsKey(kT + d4)) continue; beside++; if (g.PieceOk(B, kT + d4, g.Foot(B, kT + d4), out string w4)) besideGo++; else { if (w4 == GridBuild.InTreeWhy) besideTree++; whyB = w4; } }
                        tried += $" [trunk {(c - pl.position).magnitude:0} m off: '{whyT}', {besideGo}/{beside} beside go]";
                        if (!okT && whyT == GridBuild.InTreeWhy && besideGo > 0)
                        {
                            string whyC = ""; bool colNo = false; foreach (var pc in new[] { GridBuild.Piece.Column, GridBuild.Piece.ColumnTall }) if (!colNo && !g.ColumnOk(B, kT, pc, out _, out _, out string w5)) { whyC = w5; colNo = w5 == GridBuild.InTreeWhy; }
                            FrameSwitchSet(false); yield return Frames(2); bool offAsk = !g.PieceOk(B, kT, g.Foot(B, kT), out string whyOff) && whyOff == GridBuild.InTreeWhy; FrameSwitchSet(true); yield return Frames(2);
                            Check(true, $"T: a wall piece on the square with a standing trunk ({(c - pl.position).magnitude:0} m from him, trunk {tr.r * 2f:0.00} m thick, {kd:0.00} m from the square's middle) is refused: '{whyT}'");
                            Check(besideGo > 0, $"T: on the squares right beside it a wall piece goes ({besideGo} of {beside}; {besideTree} refused for a tree{(whyB != "" ? ", last other reason '" + whyB + "'" : "")})");
                            Check(colNo && whyC == GridBuild.InTreeWhy, $"T: a column on the trunk's square is refused too ('{whyC}')");
                            Check(!offAsk, "T: with the switch off the trunk is not asked, as before");
                            done = true; break;
                        }
                    }
                    if (!done) Check(false, "T: no trunk gave 'refused on its square, free beside it':" + tried);
                }
            }
            foreach (var q in made) w.Pieces.Remove(q);
            Application.logMessageReceived -= WeightLog; FrameSwitchSet(false); one.Set(GE.Survival.Core.SheetRows.StaticSwitch.One, 0f); yield return Frames(3);
            Done();
        }
    }
}
