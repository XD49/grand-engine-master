using System.Collections;
using System.Collections.Generic;
using System.IO;
using GE.Survival.Core;
using GE.Survival.Items;
using GE.Survival.One;
using GE.Survival.Terrain;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Kept.EditorTools
{
    // KEPT-1: the proof list of the design page (section 6) on the real land, in batch:
    //   Unity.exe -batchmode -nographics -projectPath GrandEngine -logFile <log> -executeMethod GE.Survival.Kept.EditorTools.KeptCheck.Land
    //     the grown ids of the items on seeds 1 to 8: all unique, the same on a second run and in any order, the rows pair after a 1 mm nudge
    //   ... -executeMethod GE.Survival.Kept.EditorTools.KeptCheck.Scene [-keptSeeds 1-8]
    //     switch ON, in Play, per seed: pick things, let the pages leave and come back, save and load: 0 differences between the
    //     store and today's list; the save is today's bytes plus the section; a save of today's build loads
    //   ... -executeMethod GE.Survival.Kept.EditorTools.KeptCheck.Off
    //     switch OFF, in Play: no store, no id, no byte
    // Each writes reports/office/kept-1/<name>.txt and ends with a line KEPT <name>: PASS or FAIL.
    public static class KeptCheck
    {
        const string ScenePath = "Assets/_Survival/Scenes/Survival_Terrain1b.unity", WoodScenePath = "Assets/_Survival/Scenes/Survival_Terrain1bWood.unity", SettingsPath = "Assets/_Survival/Settings/TerrainSettings.asset";
        static string Out => Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/office/kept-1"));
        static int errors, fails; static readonly List<string> lines = new List<string>(); static string name;
        static void Log(string s) { lines.Add(s); Debug.Log("KEPT check " + s); }
        static void Check(string what, bool ok) { if (!ok) fails++; Log((ok ? "PASS " : "FAIL ") + what); }
        static void OnLog(string msg, string stack, LogType type) { if ((type == LogType.Error || type == LogType.Exception) && !(stack ?? "").Contains("UnityEditor.Search.")) { /* not the editor's own search index, which fails on a new Library */ errors++; if (errors < 8) lines.Add("error: " + msg + " | " + (stack ?? "").Split('\n')[0]); } }
        static void Begin(string n) { name = n; errors = 0; fails = 0; lines.Clear(); Application.logMessageReceived += OnLog; }
        static bool End(string why = "done")
        {
            Application.logMessageReceived -= OnLog; if (why != "done") fails++;
            bool ok = fails == 0 && errors == 0;
            Log($"KEPT {(name.StartsWith("scene") ? "scene" : name.StartsWith("long") ? "long" : name.StartsWith("made") ? "made" : name)}: {(ok ? "PASS" : "FAIL")} (fails {fails}, errors {errors}, {why})");
            Directory.CreateDirectory(Out); File.WriteAllText(Path.Combine(Out, name + ".txt"), string.Join("\n", lines) + "\n");
            return ok;
        }

        // ================= the land =================
        public static void Land()
        {
            Begin("land");
            try { LandRun(); } catch (System.Exception e) { Log("exception: " + e); fails++; }
            EditorApplication.Exit(End() ? 0 : 1);
        }
        const int Half = 8; // squares each way from the spawn: 16 x 16 placement cells, about 1 km across
        static void LandRun()
        {
            var ts = AssetDatabase.LoadAssetAtPath<TerrainSettings>(SettingsPath); var table = ItemTable.CreateDefault(); float cm = table.cellM;
            var kindName = new Dictionary<uint, string>(); foreach (var r in table.rows) kindName[KeptId.Name(r.id)] = r.id;
            Log($"the items of seeds 1 to 8, {2 * Half} x {2 * Half} placement cells of {cm:0} m round the spawn; id cell {KeptId.CellM} m; a row pairs within {KeptPair.PairM * 100f:0} cm");
            foreach (var r in table.rows) Check($"kind {r.id}: its 24-bit name today is the low part of its kind name", (KeptId.Name(r.id) & 0xFFFFFF) == (uint)ItemsRig.IdHash(r.id));
            for (int seed = 1; seed <= 8; seed++)
            {
                var sw = System.Diagnostics.Stopwatch.StartNew();
                var shape = JsonUtility.FromJson<TerrainShape>(JsonUtility.ToJson(ts.shape)); shape.valley.fromNet = true;
                var gen = new TerrainGen(seed, shape); var land = new ValleyLandFacts(gen);
                var ids = new ItemIds(new ItemPlacer(table, land, seed)); if (!ids.Ok) { Check($"seed {seed}: the placement cell is a whole number of id cells", false); continue; }
                // every thing once: from the square it is born in
                var all = new List<GrownThing>(); var byOwner = new Dictionary<(int, int, uint, int, int), ulong>(); int marginSame = 0, marginSeen = 0;
                var idAt = new Dictionary<(uint, float, float, float), ulong>();
                for (int sz = -Half; sz < Half; sz++) for (int sx = -Half; sx < Half; sx++)
                {
                    var b = ids.BornIn(sx, sz);
                    foreach (var t in b.Things)
                    {
                        ids.SquareOf(t.X, t.Z, out int ox, out int oz); var k = (t.Kind, t.X, t.Y, t.Z);
                        if (ox == sx && oz == sz) all.Add(t);
                        // a thing seen from two squares (the margin) has one id
                        if (idAt.TryGetValue(k, out ulong was)) { marginSeen++; if (was == t.Id) marginSame++; } else idAt[k] = t.Id;
                    }
                    foreach (var kv in b.ByOwner) byOwner[kv.Key] = kv.Value;
                }
                // unique; the fullest cell; the closest equal pair
                var seen = new HashSet<ulong>(); int twice = 0; foreach (var t in all) if (!seen.Add(t.Id)) twice++;
                var cellAny = new Dictionary<(int, int), int>(); var cellEq = new Dictionary<(uint, int, int), List<int>>(); int fullAny = 0, fullEq = 0; (uint, int, int) fullEqAt = default;
                for (int k = 0; k < all.Count; k++)
                {
                    var t = all[k]; int cx = KeptId.CellOf(t.X), cz = KeptId.CellOf(t.Z);
                    cellAny.TryGetValue((cx, cz), out int n); cellAny[(cx, cz)] = ++n; if (n > fullAny) fullAny = n;
                    if (!cellEq.TryGetValue((t.Kind, cx, cz), out var l)) cellEq[(t.Kind, cx, cz)] = l = new List<int>(); l.Add(k); if (l.Count > fullEq) { fullEq = l.Count; fullEqAt = (t.Kind, cx, cz); }
                }
                double best = double.MaxValue; int bi = -1, bj = -1; int ranked = 0;
                foreach (var kv in cellEq)
                {
                    if (kv.Value.Count > 1) ranked += kv.Value.Count;
                    for (int dz = -4; dz <= 4; dz++) for (int dx = -4; dx <= 4; dx++)
                    {
                        if (!cellEq.TryGetValue((kv.Key.Item1, kv.Key.Item2 + dx, kv.Key.Item3 + dz), out var o)) continue;
                        foreach (int i in kv.Value) foreach (int j in o)
                        {
                            if (j <= i) continue; double ax = all[i].X - all[j].X, az = all[i].Z - all[j].Z, ay = all[i].Y - all[j].Y, d = System.Math.Sqrt(ax * ax + az * az + ay * ay);
                            if (d < best) { best = d; bi = i; bj = j; }
                        }
                    }
                }
                string closest = bi < 0 ? "none within 1 m" : $"{kindName[all[bi].Kind]} at ({all[bi].X:0.000}, {all[bi].Z:0.000}) and ({all[bj].X:0.000}, {all[bj].Z:0.000}), {best * 100.0:0.00} cm apart";
                Log($"seed {seed}: {all.Count} things; fullest {KeptId.CellM} m cell: {fullAny} things, {fullEq} equal ones ({(fullEq > 0 ? kindName[fullEqAt.Item1] : "-")}); things that share a cell with an equal one {ranked}; closest equal pair: {closest}; {sw.Elapsed.TotalSeconds:0} s");
                Check($"seed {seed}: every grown id is its own ({all.Count} things, {twice} came twice)", twice == 0 && all.Count > 0);
                Check($"seed {seed}: a thing seen from two squares has one id ({marginSeen} seen twice)", marginSame == marginSeen);
                // a second run: a new placer, the middle squares only, asked in the other order
                var ids2 = new ItemIds(new ItemPlacer(table, new ValleyLandFacts(new TerrainGen(seed, shape)), seed)); int same = 0, asked = 0;
                for (int sz = 1; sz >= -2; sz--) for (int sx = 1; sx >= -2; sx--)
                    foreach (var kv in ids2.BornIn(sx, sz).ByOwner) { asked++; if (byOwner.TryGetValue(kv.Key, out ulong id) && id == kv.Value) same++; }
                Check($"seed {seed}: a second run gives the same ids ({asked} things of the middle squares, asked in the other order)", same == asked && asked > 0);
                // the rule's order shuffled
                var mix = new List<GrownThing>(all); var rng = new System.Random(seed); for (int k = mix.Count - 1; k > 0; k--) { int j = rng.Next(k + 1); (mix[k], mix[j]) = (mix[j], mix[k]); }
                var want = new ulong[mix.Count]; for (int k = 0; k < mix.Count; k++) { want[k] = mix[k].Id; var t = mix[k]; t.Id = 0; mix[k] = t; }
                KeptPair.Ids(ItemIds.Layer, mix); int ordered = 0; for (int k = 0; k < mix.Count; k++) if (mix[k].Id == want[k]) ordered++;
                Check($"seed {seed}: the same ids with the things in a shuffled order", ordered == mix.Count);
                // every third thing taken, saved and loaded; then every birth place nudged 1 mm: the rows pair as before
                var store = new KeptStore(); var taken = new List<int>();
                for (int k = 0; k < all.Count; k += 3) { store.MarkGone(all[k].Id, ItemIds.Layer, all[k].Kind, all[k].X, all[k].Y, all[k].Z, 1.0); taken.Add(k); }
                var ms = new MemoryStream(); KeptSave.Write(new BinaryWriter(ms), store); var bytes = ms.ToArray();
                var back = new KeptStore(); bool read = KeptSave.Read(new BinaryReader(new MemoryStream(bytes)), back, out string why);
                var ms2 = new MemoryStream(); KeptSave.Write(new BinaryWriter(ms2), back);
                Check($"seed {seed}: save, load, save gives the same bytes ({taken.Count} rows, {bytes.Length} bytes{(read ? "" : ", not read: " + why)})", read && Same(bytes, ms2.ToArray()));
                var moved = new List<GrownThing>(all);
                for (int k = 0; k < moved.Count; k++) { var t = moved[k]; double a = rng.NextDouble() * System.Math.PI * 2; t.X += (float)(System.Math.Cos(a) * 0.001); t.Z += (float)(System.Math.Sin(a) * 0.001); t.Id = 0; moved[k] = t; }
                KeptPair.Ids(ItemIds.Layer, moved); int idChanged = 0; for (int k = 0; k < all.Count; k++) if (all[k].Id != moved[k].Id) idChanged++;
                float span = (Half + 1) * cm; var res = KeptPair.Pair(back, ItemIds.Layer, -span, -span, span, span, moved);
                int right = 0; foreach (int k in taken) if (back.TryGet(moved[k].Id, out var row) && row.Paired && row.BornX == all[k].X && row.BornZ == all[k].Z) right++;
                Check($"seed {seed}: with every birth place nudged 1 mm the rows pair as before ({right} of {taken.Count} with their own thing; {idChanged} of {all.Count} things got another id, {res.NewId} rows took a new id; dropped {res.Dropped})", right == taken.Count && res.Dropped == 0 && res.CutLoose == 0 && back.Count == taken.Count);
            }
        }
        static bool Same(byte[] a, byte[] b) { if (a.Length != b.Length) return false; for (int k = 0; k < a.Length; k++) if (a[k] != b[k]) return false; return true; }
        static bool StartsWith(byte[] a, byte[] head) { if (a.Length < head.Length) return false; for (int k = 0; k < head.Length; k++) if (a[k] != head[k]) return false; return true; }

        // ================= in Play =================
        static double LimitS = 600; // a seed
        static IEnumerator run; static readonly Stack<IEnumerator> stack = new Stack<IEnumerator>(); static bool running, on; static double t0;
        static readonly Queue<int> seeds = new Queue<int>(); static int seed; static bool wasOn; static int phase; // 0 start the next seed, 1 in Play, 2 leaving Play

        public static void Scene() => Play("scene", true);
        public static void Off() => Play("off", false);
        // KEPT-1 gaps: one long run a seed: many things taken, also far out, several saves and loads in a row, the store's cost. -keptLand12k: the 12 km land
        public static void Long() { longRun = true; Play("long", true); }
        static bool longRun, land12k;
        // KEPT-2: switch kept.made ON too, in Play: things laid by hand by three makers and wood pieces get rows; taken, burnt, split, frozen with their page, saved, loaded
        public static void MadeThings() { madeRun = true; Play("made", true); }
        static bool madeRun, wasMade;
        static void Play(string n, bool switchOn)
        {
            if (EditorApplication.isPlaying) { Debug.LogError("KEPT check: stop Play first"); return; }
            Begin(n); on = switchOn; seeds.Clear(); int a = 1, b = switchOn ? 8 : 1;
            var args = System.Environment.GetCommandLineArgs();
            for (int k = 0; k < args.Length - 1; k++) if (args[k] == "-keptSeeds") { var p = args[k + 1].Split('-'); int.TryParse(p[0], out a); b = a; if (p.Length > 1) int.TryParse(p[1], out b); }
            for (int s = a; s <= b; s++) seeds.Enqueue(s);
            land12k = System.Array.IndexOf(args, "-keptLand12k") >= 0; if (longRun) { name = $"long_seeds_{a}-{b}{(land12k ? "_12k" : "")}"; LimitS = 2400; } else LimitS = 600;
            if (switchOn && !longRun) name = $"scene_seeds_{a}-{b}"; // the file; the last line still says which
            wasOn = KeptWorld.On; wasMade = KeptWorld.Made; running = true; phase = 0; if (madeRun) name = $"made_seeds_{a}-{b}";
            Log($"switch kept.store {(on ? "ON" : "OFF")}, seeds {a} to {b}");
            EditorApplication.update += Step;
        }
        static void Step()
        {
            if (!running) { if (!EditorApplication.isPlaying) { EditorApplication.update -= Step; KeptWorld.On = wasOn; KeptWorld.Made = wasMade; EditorApplication.Exit(End() ? 0 : 1); } return; }
            if (phase == 2) { if (!EditorApplication.isPlaying) phase = 0; return; }
            if (phase == 0)
            {
                if (seeds.Count == 0) { running = false; return; }
                seed = seeds.Dequeue(); EditorSceneManager.OpenScene(madeRun ? WoodScenePath : ScenePath); // the made check needs a fire for its wood: the same land with a fire rig
                var t = AssetDatabase.LoadAssetAtPath<TerrainSettings>(SettingsPath); t.newSeedEachPlay = false; t.seed = seed; t.shape.valley.fromNet = true; t.streamWindow = true; // in memory only
                if (land12k) { var f = t.shape.valley.GetType().GetField("land12k"); if (f == null) { Check("this build has the 12 km land", false); running = false; return; } object v = t.shape.valley; f.SetValue(v, true); if (t.shape.valley.GetType().IsValueType) { var sf = t.shape.GetType().GetField("valley"); object sh = t.shape; sf.SetValue(sh, v); if (t.shape.GetType().IsValueType) t.GetType().GetField("shape").SetValue(t, sh); } }
                KeptWorld.On = on; KeptWorld.Made = madeRun; run = null; stack.Clear(); T = null; R = null; t0 = EditorApplication.timeSinceStartup; phase = 1;
                EditorApplication.isPlaying = true; return;
            }
            if (EditorApplication.timeSinceStartup - t0 > LimitS) { Check($"seed {seed}: done in {LimitS:0} s", false); Leave(); return; }
            if (!EditorApplication.isPlaying) return;
            if (KeptWorld.On != on) KeptWorld.On = on; // a personal switches file must not turn the check's switch
            if (KeptWorld.Made != madeRun) KeptWorld.Made = madeRun;
            run ??= madeRun ? SeedMade() : longRun ? SeedLong() : on ? SeedOn() : SeedOff();
            try
            {
                if (stack.Count == 0) stack.Push(run);
                while (stack.Count > 0) { var top = stack.Peek(); if (top.MoveNext()) { if (top.Current is IEnumerator inner) { stack.Push(inner); continue; } return; } stack.Pop(); }
                Leave();
            }
            catch (System.Exception e) { Log("exception: " + e); fails++; Leave(); }
        }
        static void Leave() { phase = 2; EditorApplication.isPlaying = false; }

        static TerrainOne T; static ItemsRig R;
        static IEnumerator Frames(int n) { for (int k = 0; k < n; k++) yield return null; }
        static IEnumerator Settle(float maxS = 120f)
        {
            double until = EditorApplication.timeSinceStartup + maxS; int calm = 0;
            while (EditorApplication.timeSinceStartup < until) { calm = R.Settled ? calm + 1 : 0; if (calm > 20) yield break; yield return null; }
            Log($"seed {seed}: settle timed out");
        }
        static IEnumerator Ready()
        {
            while (T == null || !T.Ready) { T = Object.FindFirstObjectByType<TerrainOne>(); yield return null; }
            while (R == null) { R = T.GetComponentInChildren<ItemsRig>(); yield return null; }
            yield return Settle();
        }
        static float GroundY(Vector3 l) => T.Ground != null && T.Ground.Contains(l.x, l.z) ? T.Ground.SurfaceHeight(l.x, l.z) : T.Gen.Height(l.x, l.z);
        static IEnumerator WalkTo(Vector3 goal)
        {
            var me = T.Player.transform.position; var d = goal - me; d.y = 0f; float m = d.magnitude, yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
            for (float done = 0f; done < m;)
            {
                done = Mathf.Min(m, done + 25f); var at = me + d.normalized * done; at.y = GroundY(at) + 0.05f;
                T.Player.Teleport(at, yaw); yield return null;
            }
        }
        static List<ItemThing> Made() { var l = new List<ItemThing>(); foreach (var th in R.GetComponentsInChildren<ItemThing>()) if (th) l.Add(th); return l; }
        // the world save as the game writes it (One/OneSave.cs makes the section's two calls itself)
        static byte[] Save() { var ms = new MemoryStream(); OneSave.WriteWorld(ms, T, new OneSave.Rest { Player = T.Player.transform.position }); return ms.ToArray(); }
        static bool Load(byte[] bytes, out bool tail)
        {
            int reads = KeptWorld.TailsRead; var rest = OneSave.ReadWorld(new MemoryStream(bytes), T, out string why); tail = KeptWorld.TailsRead > reads;
            if (rest == null) Log($"seed {seed}: the save was not read: {why}");
            return rest != null;
        }
        // the store against today's list, and against the things that are made right now
        static void Compare(string when, int want, Dictionary<ulong, string> ids)
        {
            var d = R.KeptCompare(); var s = R.KeptStoreNow;
            Check($"seed {seed}, {when}: 0 differences between the store and today's list ({d})", d.Differences == 0 && d.Rows == want && d.Listed == want && d.Same == want && d.Far == 0 && d.NoLongerGrows == 0);
            if (d.Differences > 0) Log("   first: " + d.First);
            if (ids == null) return;
            int held = 0; foreach (var kv in ids) if (s.TryGet(kv.Key, out var row) && row.Is(KeptState.Gone) && row.Layer == ItemIds.Layer) held++;
            int shown = 0, hidden = 0; foreach (var th in Made()) { if (th.Grown != 0 && s.TryGet(th.Grown, out var row) && row.Is(KeptState.Gone)) shown++; if (ids.ContainsKey(th.Grown)) hidden++; }
            Check($"seed {seed}, {when}: every taken thing has its row under its own id ({held} of {ids.Count}), and no thing with a gone row is made ({shown + hidden})", held == ids.Count && shown == 0 && hidden == 0);
        }

        static IEnumerator SeedOn()
        {
            yield return Ready();
            var s = R.KeptStoreNow; var home = T.Player.transform.position;
            Check($"seed {seed}: the land is seed {T.Seed}, the ground is a window, the store is there and empty", T.Seed == seed && T.Windowed && s != null && s.Count == 0);
            if (s == null || !T.Windowed) yield break;
            var made = Made(); var seen = new HashSet<ulong>(); int noId = 0, twice = 0;
            foreach (var th in made) { if (th.Grown == 0) noId++; else if (!seen.Add(th.Grown)) twice++; }
            Check($"seed {seed}: every made thing carries its grown id ({made.Count} things, {noId} without, {twice} twice)", made.Count > 0 && noId == 0 && twice == 0);
            // pick: the nearest things, as many as the pack takes (up to 8)
            made.Sort((a, b) => (a.transform.position - home).sqrMagnitude.CompareTo((b.transform.position - home).sqrMagnitude));
            var ids = new Dictionary<ulong, string>();
            foreach (var th in made) { if (ids.Count >= 8) break; ulong id = th.Grown; string key = th.Key; if (R.Take(th)) ids[id] = key; }
            yield return Frames(3);
            float far = 0f; foreach (var kv in ids) if (s.TryGet(kv.Key, out var row)) far = Mathf.Max(far, new Vector2(row.BornX - home.x, row.BornZ - home.z).magnitude);
            Log($"seed {seed}: took {ids.Count} things, the farthest {far:0} m from the start; ids made {KeptWorld.IdsMade} (a taken grown thing needs none)");
            Check($"seed {seed}: at least three things taken", ids.Count >= 3);
            Compare("after picking", ids.Count, ids);
            // the pages leave and come back
            float win = T.Window.Page * T.Window.Pages * T.Ground.Cell, away = win + R.radiusM + 200f; int out0 = R.KeptOut;
            yield return WalkTo(home + new Vector3(away, 0f, 0f)); yield return Settle();
            Log($"seed {seed}: walked {away:0} m away; things written into leaving pages {R.KeptOut - out0}");
            Compare("away, the pages gone", ids.Count, null);
            yield return WalkTo(home); yield return Settle();
            Compare("back again", ids.Count, ids);
            // the save: today's bytes, then the section
            var withTail = Save(); long onBytes = KeptWorld.BytesWritten; KeptWorld.On = false; var plain = Save(); long offBytes = KeptWorld.BytesWritten; KeptWorld.On = true;
            Check($"seed {seed}: the save is today's bytes ({plain.Length}) plus the things section ({withTail.Length - plain.Length} bytes); the switch turned off writes nothing more", StartsWith(withTail, plain) && withTail.Length > plain.Length && onBytes == withTail.Length - plain.Length && offBytes == onBytes);
            Check($"seed {seed}: the compare ran at the save and found nothing ({R.KeptCompares} compares, {R.KeptDiffSaves} with a difference)", R.KeptCompares > 0 && R.KeptDiffSaves == 0);
            // load it
            bool ok = Load(withTail, out bool tail); yield return Settle(); yield return Frames(5);
            Check($"seed {seed}: the save with the section loads (section read: {tail})", ok && tail);
            Compare("after the load", ids.Count, ids);
            var again = Save();
            Check($"seed {seed}: save, load, save gives the same section ({again.Length - plain.Length} bytes)", again.Length - plain.Length == withTail.Length - plain.Length && SameTail(again, withTail, withTail.Length - plain.Length));
            // a save of today's build: no section; the pages' own lists fill the store
            ok = Load(plain, out tail); yield return Settle(); yield return Frames(5);
            Check($"seed {seed}: a save written with the switch off (today's file) loads with it on (section read: {tail})", ok && !tail);
            Compare("after loading today's file", ids.Count, ids);
            int paired = 0; foreach (var row in s.Rows) if (row.Paired) paired++;
            Log($"seed {seed}: rows {s.Count}, paired {paired}; rows that took a new id {R.KeptPairedNewId}, dropped {R.KeptDroppedRows}; ids made {KeptWorld.IdsMade}");
        }
        // the long run: stops ever farther out, a dozen things taken at each, a save after each, a load after every second one
        static IEnumerator SeedLong()
        {
            yield return Ready();
            var s = R.KeptStoreNow; var home = T.Player.transform.position;
            Check($"seed {seed}: the land is seed {T.Seed}, the ground is a window, the store is there and empty", T.Seed == seed && T.Windowed && s != null && s.Count == 0);
            if (s == null || !T.Windowed) yield break;
            // where the land ends (the 12 km land says so itself; today's land: stay within 400 m)
            Vector2 mid = Vector2.zero; float edge = 450f; bool big = false;
            var pm = T.GetType().GetProperty("LandMiddle"); var pe = T.GetType().GetProperty("LandEdgeM"); var po = T.GetType().GetProperty("Land12kOn");
            if (pm != null && pe != null && po != null && (bool)po.GetValue(T)) { mid = (Vector2)pm.GetValue(T); edge = (float)pe.GetValue(T); big = true; }
            Check($"seed {seed}: the land is {(big ? "the 12 km land" : "today's land")} (asked: {(land12k ? "12 km" : "today's")}); its middle {mid.x:0}, {mid.y:0} from the start, its edge {edge:0} m from the middle", big == land12k);
            float[] outM = big ? new[] { 0f, 150f, 500f, 1200f, 2200f, 3500f } : new[] { 0f, 80f, 160f, 240f, 320f, 400f };
            var ids = new Dictionary<ulong, string>(); int saves = 0, loads = 0, diffs = 0, compares = 0, frames = 0, sectionBytes = 0, saveBytes = 0, plainBytes = 0; double worstMs = 0, saveMsMax = 0; float farthest = 0f;
            double ms0 = R.KeptMs; long wt0 = ItemIds.WorkerTicks, pt0 = ItemIds.PlacerTicks; int wc0 = ItemIds.WorkerCells; double tStart = EditorApplication.timeSinceStartup;
            // every frame from here: what the store cost on the main thread in that frame
            double lastMs = R.KeptMs; void Frame() { double d = R.KeptMs - lastMs; lastMs = R.KeptMs; frames++; if (d > worstMs) worstMs = d; }
            IEnumerator Wait(IEnumerator inner) { var st = new Stack<IEnumerator>(); st.Push(inner); while (st.Count > 0) { var top = st.Peek(); if (!top.MoveNext()) { st.Pop(); continue; } if (top.Current is IEnumerator i2) { st.Push(i2); continue; } Frame(); yield return null; } }
            void Count(string when, bool withIds, bool whole = true)
            {
                var d = R.KeptCompare(); compares++; diffs += d.Differences; int held = 0; foreach (var kv in ids) if (s.TryGet(kv.Key, out var row) && row.Is(KeptState.Gone)) held++;
                int shown = 0; if (withIds) foreach (var th in Made()) if (th.Grown != 0 && ids.ContainsKey(th.Grown)) shown++;
                Check($"seed {seed}, {when}: 0 differences ({d}); rows under their own id {held} of {ids.Count}; taken things made again {shown}", d.Differences == 0 && d.NoLongerGrows == 0 && d.Same == d.Listed && (whole ? d.Rows == ids.Count && d.Same + d.Far == ids.Count : d.Rows == d.Listed) && (!withIds || held == ids.Count) && shown == 0);
                if (d.Differences > 0) Log("   first: " + d.First);
            }
            byte[] last = null;
            for (int stop = 0; stop < outM.Length; stop++)
            {
                // the way out: a new direction each stop, turned to the land's middle when it would leave the land
                float ang = stop * 67f * Mathf.Deg2Rad; var dir = new Vector3(Mathf.Sin(ang), 0f, Mathf.Cos(ang)); var goal = home + dir * outM[stop];
                if (new Vector2(goal.x - mid.x, goal.z - mid.y).magnitude > edge - 300f) { var to = new Vector3(mid.x - home.x, 0f, mid.y - home.z); goal = home + (to.sqrMagnitude > 1f ? to.normalized : dir) * Mathf.Min(outM[stop], Mathf.Max(0f, to.magnitude)); }
                yield return Wait(WalkTo(goal)); yield return Wait(Settle());
                var here = T.Player.transform.position; var made = Made(); made.Sort((a, b) => (a.transform.position - here).sqrMagnitude.CompareTo((b.transform.position - here).sqrMagnitude));
                int took = 0, can = 0, refused = 0; string refusedSay = ""; foreach (var th in made) if (th.Grown != 0) can++; foreach (var th in made) { if (took >= 12) break; ulong id = th.Grown; string key = th.Key; var at = th.transform.position; if (id == 0) continue; if (R.Take(th)) { ids[id] = key; took++; farthest = Mathf.Max(farthest, new Vector2(at.x - home.x, at.z - home.z).magnitude); } else { refused++; if (refused <= 4) refusedSay += (refusedSay == "" ? "" : ", ") + key; } }
                yield return Wait(Frames(3));
                Log($"seed {seed}, stop {stop + 1}: {new Vector2(here.x - home.x, here.z - home.z).magnitude:0} m from the start, {made.Count} things made, {can} of them with an id, took {took} (in all {ids.Count})");
                // a thing the pack itself refuses (full, or a kind it has no room for) is the game's answer, not the store's: it is counted apart and named. A stop passes with none taken only when the pack refused every thing there
                Check($"seed {seed}, stop {stop + 1}: took every thing with an id it found that the pack would hold, up to 12 ({took} of {Mathf.Min(12, can - refused)}; the pack refused {refused}{(refused > 0 ? ": " + refusedSay : "")}), and at least one unless the pack refused all", took == Mathf.Min(12, can - refused) && (took >= 1 || (can > 0 && refused == can)));
                Count($"stop {stop + 1}, after picking", true);
                // a save at every stop
                long b0 = KeptWorld.BytesWritten; double t0 = EditorApplication.timeSinceStartup, c0 = R.KeptCompareMs; last = Save(); saves++;
                sectionBytes = (int)(KeptWorld.BytesWritten - b0); saveBytes = last.Length; plainBytes = last.Length - sectionBytes; saveMsMax = System.Math.Max(saveMsMax, R.KeptCompareMs - c0);
                Log($"seed {seed}, stop {stop + 1}: save {saves}: {last.Length} bytes, of them the things section {sectionBytes} ({(ids.Count > 0 ? sectionBytes / (float)ids.Count : 0f):0.0} a row, {ids.Count} rows); the compare at the save {R.KeptCompareMs - c0:0.00} ms; the whole save {(EditorApplication.timeSinceStartup - t0) * 1000.0:0} ms");
                // a load after every second stop, and a save straight after it: the same section
                if (stop % 2 == 1)
                {
                    bool ok = Load(last, out bool tail); loads++; yield return Wait(Settle()); yield return Wait(Frames(5));
                    Check($"seed {seed}, stop {stop + 1}: load {loads} (section read: {tail})", ok && tail);
                    Count($"stop {stop + 1}, after load {loads}", true);
                    var again = Save(); saves++;
                    Check($"seed {seed}, stop {stop + 1}: save, load, save gives the same section ({sectionBytes} bytes)", SameTail(again, last, sectionBytes)); last = again;
                }
            }
            // home again, far from the last stops: their pages are gone, the first ones are back
            yield return Wait(WalkTo(home)); yield return Wait(Settle());
            Count("back at the start", true);
            // three saves and loads in a row, nothing done between
            for (int k = 0; k < 3; k++)
            {
                var a1 = Save(); saves++; bool ok = Load(a1, out bool tail); loads++; yield return Wait(Settle()); yield return Wait(Frames(5));
                var a2 = Save(); saves++;
                Check($"seed {seed}, in a row {k + 1}: save, load (section read: {tail}), save: the same section", ok && tail && SameTail(a2, a1, sectionBytes));
                Count($"in a row {k + 1}", true);
            }
            // today's file (switch off) of this whole state loads with the switch on
            KeptWorld.On = false; var plain = Save(); KeptWorld.On = true; { bool ok = Load(plain, out bool tail); loads++; yield return Wait(Settle()); yield return Wait(Frames(5)); Check($"seed {seed}: today's file of all this ({plain.Length} bytes) loads with the switch on (section read: {tail})", ok && !tail); }
            Count("after loading today's file (the store holds what the pages in the window gave)", false, false);
            int paired = 0, waiting = 0; foreach (var row in s.Rows) { if (row.Paired) paired++; else waiting++; }
            double sec = EditorApplication.timeSinceStartup - tStart, mainMs = R.KeptMs - ms0; int cells = ItemIds.WorkerCells - wc0;
            double idMs = (ItemIds.WorkerTicks - wt0) * 1000.0 / System.Diagnostics.Stopwatch.Frequency, placeMs = (ItemIds.PlacerTicks - pt0) * 1000.0 / System.Diagnostics.Stopwatch.Frequency;
            Check($"seed {seed}: {ids.Count} things taken in all, the farthest {farthest:0} m from the start (the big land: over 3000 m)", ids.Count >= outM.Length && (!big || farthest > 3000f));
            Check($"seed {seed}: differences counted over {compares} compares, {saves} saves, {loads} loads: {diffs}; compares at a save that found one: {R.KeptDiffSaves}", diffs == 0 && R.KeptDiffSaves == 0);
            Log($"seed {seed}: rows {s.Count}, paired {paired}, waiting {waiting}; rows that took a new id at a pairing {R.KeptPairedNewId}, dropped {R.KeptDroppedRows}; ids made {KeptWorld.IdsMade}");
            Log($"seed {seed}: COST main thread: {mainMs:0.00} ms over {frames} frames = {(frames > 0 ? mainMs / frames : 0):0.0000} ms a frame, the worst frame {worstMs:0.000} ms; the compare at a save, the worst {saveMsMax:0.00} ms");
            Log($"seed {seed}: COST worker thread (never the frame): {idMs + placeMs:0} ms for {cells} cells = {(cells > 0 ? (idMs + placeMs) / cells : 0):0.00} ms a cell, for the cell's things with their ids; this holds the placing of the cells round it, which the ids ask for, so it is not the ids' own share (the game off the store was not timed here)");
            Log($"seed {seed}: COST save: {saveBytes} bytes, of them the things section {sectionBytes} = {(ids.Count > 0 ? sectionBytes / (float)ids.Count : 0f):0.0} bytes a taken thing ({(saveBytes > 0 ? 100f * sectionBytes / saveBytes : 0f):0.00} % of the file); the run {sec:0} s");
        }
        // KEPT-2: made and laid things
        static IEnumerator SeedMade()
        {
            yield return Ready();
            var s = R.KeptStoreNow; var home = T.Player.transform.position;
            Check($"seed {seed}: switches kept.store and kept.made are on, the store is there", KeptWorld.MadeOn && s != null && T.Windowed);
            if (s == null || !T.Windowed) yield break;
            bool hookedByPlay = GE.Survival.Kept.Wood.KeptWood.Hooked; if (!hookedByPlay) GE.Survival.Kept.Wood.KeptWood.Hook();
            Check($"seed {seed}: Play's start hung the wood's hook on the fire by itself", hookedByPlay);
            int Laid() { int n = 0; foreach (var r in s.Rows) if (r.Has(KeptRow.PartLaid)) n++; return n; }
            int Wood() { int n = 0; foreach (var r in s.Rows) if (r.Has(KeptRow.PartWood)) n++; return n; }
            Vector3 On(float dx, float dz) { var p = home + new Vector3(dx, 0f, dz); p.y = GroundY(p) + 0.05f; return p; }
            // ---- things laid by hand, by three makers ----
            int laid0 = Laid(); var things = new List<ItemThing>(); int[] makers = { 0, 0, 0, 0, 0, 0, 1, 1, 1, 2, 2, 2 }; int right = 0;
            for (int k = 0; k < makers.Length; k++)
            {
                KeptWorld.MakerNow = makers[k]; var th = R.SetByHand("cobble", On(3f + 0.6f * k, 2f), 30f * k, 500000 + k); KeptWorld.MakerNow = 0;
                if (th && KeptId.IsMade(th.Grown) && KeptId.Maker(th.Grown) == makers[k] && s.TryGet(th.Grown, out var row) && row.Has(KeptRow.PartLaid) && row.PartInt(KeptRow.PartLaid) == 500000 + k) right++;
                things.Add(th);
            }
            var ids = new HashSet<ulong>(); foreach (var th in things) if (th) ids.Add(th.Grown);
            Check($"seed {seed}: 12 things laid by makers 0, 1 and 2: each has a made id of its maker and its row ({right} of 12), no id twice ({ids.Count}), rows {Laid() - laid0}", right == 12 && ids.Count == 12 && Laid() - laid0 == 12);
            var d = R.KeptCompare(); int before = d.Laid;
            Check($"seed {seed}: the laid things against their rows: {d}", d.Laid == d.LaidSame + d.LaidLate && d.LaidPaired == 0 && d.LaidEnded == 0 && d.Differences == 0);
            int took = 0; for (int k = 0; k < 12 && took < 3; k += 4) if (R.Take(things[k])) took++;
            yield return Frames(3); d = R.KeptCompare();
            Check($"seed {seed}: {took} laid things taken: their rows ended (rows {Laid() - laid0}); the rest: {d}", took == 3 && Laid() - laid0 == 9 && d.Laid == before - 3 && d.LaidSame == d.Laid && d.LaidEnded == 0);
            // ---- wood ----
            var rig = Object.FindFirstObjectByType<GE.Survival.FireScene.WoodFireRig>();
            Check($"seed {seed}: the scene has a fire rig with its wood", rig != null && rig.W != null);
            if (rig == null || rig.W == null) yield break;
            var W = rig.W; var first = GE.Survival.Kept.Wood.KeptWood.LookNow();
            Log($"seed {seed}: the wood that lay before the check: {first} (a late id: made before the hook, or without MakeOf)");
            int calls0 = GE.Survival.Kept.Wood.KeptWood.HookCalls; var mine = new List<GE.Survival.Fire.WoodPiece>(); string[] kinds = { "stick", "log", "stick", "twig" };
            for (int k = 0; k < 10; k++) { var a0 = On(-3f - 0.5f * k, -2f); var p = W.Make(kinds[k % 4], 0.2f, a0, a0 + new Vector3(0.4f, 0f, 0f)); W.Pieces.Add(p); mine.Add(p); }
            int withId = 0; var woodIds = new Dictionary<int, ulong>(); foreach (var p in mine) { ulong id = GE.Survival.Kept.Wood.KeptWood.IdOf(p); if (KeptId.IsMade(id) && s.TryGet(id, out var row) && row.PartInt(KeptRow.PartWood) == p.Id) withId++; woodIds[p.Id] = id; }
            Check($"seed {seed}: 10 wood pieces made: the fire's hook ran {GE.Survival.Kept.Wood.KeptWood.HookCalls - calls0} times, each piece has its made id and row ({withId} of 10)", withId == 10 && GE.Survival.Kept.Wood.KeptWood.HookCalls - calls0 == 10);
            yield return Frames(5); var w = GE.Survival.Kept.Wood.KeptWood.LookNow();
            Check($"seed {seed}: a look: {w}", w.Lost == 0 && w.Ended == 0 && w.Same >= 10 && w.Rows == w.Pieces);
            // one burns away, one is split in two
            W.Pieces.Remove(mine[0]); woodIds.Remove(mine[0].Id); ulong splitId = woodIds[mine[1].Id]; W.Pieces.Remove(mine[1]); woodIds.Remove(mine[1].Id);
            for (int k = 0; k < 2; k++) { var a0 = On(-3.5f, -2f - 0.3f * (k + 1)); var p = W.Make("log", 0.2f, a0, a0 + new Vector3(0.2f, 0f, 0f)); W.Pieces.Add(p); woodIds[p.Id] = GE.Survival.Kept.Wood.KeptWood.IdOf(p); }
            w = GE.Survival.Kept.Wood.KeptWood.LookNow();
            Check($"seed {seed}: one piece burnt away and one split in two: two rows ended, the halves have new ids: {w}", w.Ended == 2 && w.Lost == 0 && !s.TryGet(splitId, out _) && w.Rows == w.Pieces);
            // the pages leave: the wood is frozen with them, the rows wait
            float win = T.Window.Page * T.Window.Pages * T.Ground.Cell, away = win + R.radiusM + 200f; int rows0 = Wood();
            yield return WalkTo(home + new Vector3(away, 0f, 0f)); yield return Settle();
            w = GE.Survival.Kept.Wood.KeptWood.LookNow();
            Check($"seed {seed}: {away:0} m away, {rig.FrozenPieceCount} pieces frozen with their pages: every row waits: {w}", rig.FrozenPieceCount >= 10 && w.Ended == 0 && w.Lost == 0 && w.LateId == 0 && Wood() == rows0);
            yield return WalkTo(home); yield return Settle();
            w = GE.Survival.Kept.Wood.KeptWood.LookNow();
            Check($"seed {seed}: back again, {rig.FrozenPieceCount} still frozen: {w}", w.Ended == 0 && w.Lost == 0 && w.LateId == 0 && Wood() == rows0);
            // save, load, save
            long b0 = KeptWorld.BytesWritten; var bytes = Save(); int section = (int)(KeptWorld.BytesWritten - b0);
            KeptWorld.Made = false; KeptWorld.On = false; var plain = Save(); KeptWorld.On = true; KeptWorld.Made = true;
            Check($"seed {seed}: the save is today's bytes ({plain.Length}) plus the things section ({section} bytes for {s.Count} rows: {Laid()} laid, {Wood()} wood)", StartsWith(bytes, plain) && bytes.Length == plain.Length + section);
            Check($"seed {seed}: no look found a lost row ({GE.Survival.Kept.Wood.KeptWood.Looks} looks, {GE.Survival.Kept.Wood.KeptWood.DiffLooks} with one); the items' compare found nothing ({R.KeptDiffSaves})", GE.Survival.Kept.Wood.KeptWood.DiffLooks == 0 && R.KeptDiffSaves == 0);
            bool ok = Load(bytes, out bool tail); yield return Settle(); yield return Frames(5);
            w = GE.Survival.Kept.Wood.KeptWood.LookNow(); int sameId = 0, seen = 0;
            var all = new List<GE.Survival.Fire.WoodPiece>(W.Pieces); foreach (var f in rig.FrozenPagesNow) all.AddRange(f.Pieces);
            foreach (var p in all) if (woodIds.TryGetValue(p.Id, out ulong id)) { seen++; if (GE.Survival.Kept.Wood.KeptWood.IdOf(p) == id) sameId++; }
            Check($"seed {seed}: after the load (section read: {tail}) every piece took the row of its number: {w}; my pieces with the id they had {sameId} of {seen} (made {woodIds.Count})", ok && tail && w.LateId == 0 && w.Ended == 0 && w.Lost == 0 && w.ByNumber + w.Same == w.Pieces && seen == woodIds.Count && sameId == seen);
            d = R.KeptCompare();
            Check($"seed {seed}: after the load the laid things still have their rows: {d}", d.Laid == before - 3 && d.LaidSame + d.LaidPaired == d.Laid && d.LaidLate == 0 && d.LaidEnded == 0 && d.Differences == 0);
            var again = Save();
            Check($"seed {seed}: save, load, save gives the same section ({section} bytes)", SameTail(again, bytes, section));
            // today's file (both switches off) loads with them on: the wood comes back from the pages and gets rows again
            ok = Load(plain, out tail); yield return Settle(); yield return Frames(5); w = GE.Survival.Kept.Wood.KeptWood.LookNow(); d = R.KeptCompare();
            Check($"seed {seed}: today's file loads with both switches on (section read: {tail}); wood: {w}; laid: {d.Laid} with a row {d.LaidSame + d.LaidPaired + d.LaidLate}", ok && !tail && w.Lost == 0 && w.Rows == w.Pieces && d.Differences == 0);
            Log($"seed {seed}: COST the wood's looks: {GE.Survival.Kept.Wood.KeptWood.Ms:0.00} ms over {GE.Survival.Kept.Wood.KeptWood.Looks} looks (at a save, never in a frame); the hook ran {GE.Survival.Kept.Wood.KeptWood.HookCalls} times; ids made {KeptWorld.IdsMade}; counters: {string.Join(", ", System.Linq.Enumerable.Select(s.Counters, c => $"maker {c.Key}: {c.Value}"))}");
        }
        static bool SameTail(byte[] a, byte[] b, int n) { if (n <= 0 || a.Length < n || b.Length < n) return false; for (int k = 1; k <= n; k++) if (a[a.Length - k] != b[b.Length - k]) return false; return true; }

        static IEnumerator SeedOff()
        {
            yield return Ready();
            var home = T.Player.transform.position; var made = Made(); int withId = 0; foreach (var th in made) if (th.Grown != 0) withId++;
            made.Sort((a, b) => (a.transform.position - home).sqrMagnitude.CompareTo((b.transform.position - home).sqrMagnitude));
            int took = 0; foreach (var th in made) { if (took >= 8) break; if (R.Take(th)) took++; }
            yield return Frames(3);
            float win = T.Window.Page * T.Window.Pages * T.Ground.Cell, away = win + R.radiusM + 200f;
            yield return WalkTo(home + new Vector3(away, 0f, 0f)); yield return Settle();
            yield return WalkTo(home); yield return Settle();
            var plain = Save();
            bool ok = Load(plain, out bool tail); yield return Settle();
            Log($"seed {seed}: {made.Count} things made, {took} taken, walked away and back, saved {plain.Length} bytes, loaded {ok}");
            Check($"seed {seed}, switch off: no store was made", !KeptWorld.Exists && KeptWorld.Store == null && R.KeptStoreNow == null && KeptWorld.Worlds == 0);
            Check($"seed {seed}, switch off: no id was made ({KeptWorld.IdsMade} made ids, {withId} of {made.Count} things carry a grown id)", KeptWorld.IdsMade == 0 && withId == 0 && took >= 3);
            Check($"seed {seed}, switch off: no byte was written ({KeptWorld.BytesWritten}) and no section read", KeptWorld.BytesWritten == 0 && KeptWorld.TailsRead == 0 && ok && !tail);
            Check($"seed {seed}, switch off: no compare ran ({R.KeptCompares})", R.KeptCompares == 0);
        }
    }
}
