using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using GE.Survival.Terrain;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Items.EditorTools
{
    // ITEMS-1 step 3 check, batch Play (no keys, no window): Survival_Terrain1b on the net (or -itemsValley: the hand-built valley),
    // seed 1 (-itemsSeed N). Waits for the items round the spawn, then:
    //   trees: TerrainTrees' standing trees against the stand-in, cell by cell; tree things whose tree does not stand in the scene
    //   rocks: mass from volume (kinematic Rigidbody), colliders
    //   stills: from the game camera at eye height (1.7 m over the walked surface), one per thing, plus a wide one at the spawn
    // Lines start ITEMS scene. Pictures + scene.html in reports/playtest/2026-12-15_items1/step3/.
    //   Unity.exe -batchmode -projectPath GrandEngine -logFile <log> -executeMethod GE.Survival.Items.EditorTools.ItemsScene.RunAndQuit
    public static class ItemsScene
    {
        const string ScenePath = "Assets/_Survival/Scenes/Survival_Terrain1b.unity", SettingsPath = "Assets/_Survival/Settings/TerrainSettings.asset";
        const double LimitS = 900; const float Eye = 1.7f;
        static string Out => Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/playtest/2026-12-15_items1/step3"));
        static IEnumerator run; static readonly Stack<IEnumerator> stack = new Stack<IEnumerator>();
        static int errors, fails; static readonly List<string> lines = new List<string>(); static bool running; static double t0;
        static int seed = 1; static bool valley, keep; static string Tag => (valley ? "valley" : "net") + "_seed" + seed + (keep ? "_keep" : "");
        static readonly List<(string file, string what)> shots = new List<(string, string)>();

        static void Log(string s) { lines.Add(s); Debug.Log("ITEMS scene " + s); }
        static void Check(string what, bool ok) { if (!ok) fails++; Log((ok ? "PASS " : "FAIL ") + what); }
        static void OnLog(string msg, string stack, LogType type) { if (type == LogType.Error || type == LogType.Exception) { errors++; if (errors < 8) lines.Add("error: " + msg + " | " + (stack ?? "").Split('\n')[0]); } }

        public static void RunAndQuit()
        {
            if (EditorApplication.isPlaying) { Debug.LogError("ITEMS scene: stop Play first"); return; }
            errors = 0; fails = 0; lines.Clear(); shots.Clear(); running = true;
            var args = System.Environment.GetCommandLineArgs(); for (int k = 0; k < args.Length - 1; k++) if (args[k] == "-itemsSeed") int.TryParse(args[k + 1], out seed);
            valley = System.Array.IndexOf(args, "-itemsValley") >= 0; keep = System.Array.IndexOf(args, "-itemsKeep") >= 0;
            Application.logMessageReceived += OnLog;
            EditorSceneManager.OpenScene(ScenePath);
            var t = AssetDatabase.LoadAssetAtPath<TerrainSettings>(SettingsPath); t.newSeedEachPlay = false; t.seed = seed; t.shape.valley.fromNet = !valley; // in memory only
            if (keep) t.streamWindow = true; // step 5's proof: the ground is the window that follows the player (in memory only)
            run = null; stack.Clear(); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static void Step()
        {
            if (!running) { if (!EditorApplication.isPlaying) { EditorApplication.update -= Step; EditorApplication.Exit(fails == 0 && errors == 0 ? 0 : 1); } return; }
            if (EditorApplication.timeSinceStartup - t0 > LimitS) { Done("timeout"); return; }
            if (!EditorApplication.isPlaying) return;
            run ??= Gate();
            try
            {
                if (stack.Count == 0) stack.Push(run);
                while (stack.Count > 0) { var top = stack.Peek(); if (top.MoveNext()) { if (top.Current is IEnumerator inner) { stack.Push(inner); continue; } return; } stack.Pop(); }
                Done("done");
            }
            catch (System.Exception e) { Log("exception: " + e); Done("exception"); }
        }
        static void Done(string why)
        {
            running = false; Application.logMessageReceived -= OnLog;
            if (why != "done") fails++;
            Log($"VERDICT {(fails == 0 && errors == 0 ? "PASS" : "FAIL")}: fails {fails}, errors {errors} ({why})");
            Directory.CreateDirectory(Out); File.WriteAllText(Path.Combine(Out, $"scene_{Tag}_log.txt"), string.Join("\n", lines));
            Page();
            EditorApplication.isPlaying = false;
        }
        static IEnumerator Frames(int n) { for (int k = 0; k < n; k++) yield return null; }
        static IEnumerator Settle(ItemsRig rig, float maxS = 60f)
        {
            double until = EditorApplication.timeSinceStartup + maxS; int calm = 0;
            while (EditorApplication.timeSinceStartup < until) { calm = rig.Settled ? calm + 1 : 0; if (calm > 20) yield break; yield return null; }
            Log("settle: timed out");
        }

        static TerrainOne T; static ItemsRig R;
        static IEnumerator Gate()
        {
            while (T == null || !T.Ready) { T = Object.FindFirstObjectByType<TerrainOne>(); yield return null; }
            while (R == null) { R = T.GetComponentInChildren<ItemsRig>(); yield return null; }
            Check($"the land is the {(valley ? "hand-built valley" : "river net")}, seed {T.Seed}", T.Gen.Valley != null && T.Seed == seed);
            yield return Settle(R, 120f);
            // TerrainTrees fills 24 cells a frame: wait until its count holds
            int last = -1, same = 0; while (same < 30) { same = T.Trees.Count == last ? same + 1 : 0; last = T.Trees.Count; yield return null; }
            Log($"items: {R.Things} things in {R.Cells} cells (asked {R.Asked}); worker slowest cell {R.WorkerMsMax:0.0} ms; point calls {R.CallsAll} (most in one cell {R.CallsMax}); main thread most in a frame {R.MaxFrameNote}");
            Log($"main thread: busy frames {R.BusyFrames}, over 1 ms {R.FramesOver1Ms}");
            Check("main thread under 2.5 ms a frame for the items", R.BuildMsMax < 2.5f);
            Log($"slowest single step (a thing's root, one part, or its body): {R.StepMaxNote}");
            Check("no single step over 2 ms (a thing is made across frames, part by part)", R.StepMsMax < 2f);

            var land = new ValleyLandFacts(T.Gen); var table = R.Table; var placer = new ItemPlacer(table, land, T.Seed);
            yield return Trees(land, placer, table);
            Counts(table);
            Mass(table);
            yield return PickUp(table);
            if (keep) { yield return Keep(); yield break; }
            yield return Stills(placer, table);
        }

        // ---- trees: the scene's against the stand-in ----
        static IEnumerator Trees(ValleyLandFacts land, ItemPlacer placer, ItemTable table)
        {
            var scene = new Dictionary<Vector2Int, Vector2>(); int startTrees = 0, onIce = 0;
            foreach (Transform holder in T.Trees.transform)
            {
                if (!holder.name.StartsWith("trees ")) { startTrees += holder.childCount; continue; }
                var parts = holder.name.Substring(6).Split(','); var c = new Vector2Int(int.Parse(parts[0]), int.Parse(parts[1]));
                foreach (Transform tr in holder) { var w = T.WorldPos(tr.position); scene[c] = new Vector2(w.x, w.z); }
            }
            // the cells TerrainTrees has made (with or without a tree)
            var cells = new HashSet<Vector2Int>(); foreach (Transform holder in T.Trees.transform) if (holder.name.StartsWith("trees ")) { var p = holder.name.Substring(6).Split(','); cells.Add(new Vector2Int(int.Parse(p[0]), int.Parse(p[1]))); }
            int match = 0, sceneOnly = 0, standOnly = 0, moved = 0, standInWin = 0; var standOnlyAt = new List<Vector2>();
            foreach (var c in cells)
            {
                bool hasS = scene.TryGetValue(c, out var sp), hasL = land.TreeInCell(c.x, c.y, out var lt);
                if (hasS && hasL) { if ((sp - lt.At).magnitude < 0.05f) match++; else moved++; }
                else if (hasS) { sceneOnly++; float wl = T.Gen.WaterLevel(sp.x, sp.y); if (wl != GE.Survival.Core.GroundData.NoWater && wl > T.Gen.Height(sp.x, sp.y)) onIce++; }
                else if (hasL)
                {
                    standOnly++; standOnlyAt.Add(lt.At); var l = T.LocalPos(new Vector3(lt.At.x, 0f, lt.At.y)); bool inWin = T.Ground.Contains(l.x, l.z);
                    float wl = T.Gen.WaterLevel(lt.At.x, lt.At.y, out float ice, out _), gh = T.Gen.Height(lt.At.x, lt.At.y), sy = inWin ? T.Ground.SurfaceHeight(l.x, l.z) : float.NaN;
                    Log($"  stand-in only: cell {c.x},{c.y} at ({lt.At.x:0.0}, {lt.At.y:0.0}), {lt.At.magnitude:0} m out, in the ground window {inWin}; water {(wl == GE.Survival.Core.GroundData.NoWater ? "none" : wl.ToString("0.00"))} ice {ice:0.00}, ground {gh:0.00}, surface {sy:0.00}, slope {T.Gen.SlopeDeg(lt.At.x, lt.At.y):0}");
                    if (inWin) standInWin++;
                }
            }
            Log($"trees in {cells.Count} TerrainTrees cells (radius {T.Trees.radiusM:0} m): both {match}, moved {moved}, scene only {sceneOnly} (on frozen water {onIce}), stand-in only {standOnly}; the start's own ruler trees (not in the stand-in) {startTrees}");
            Check("no stand-in tree where the scene has none, inside the ground window (where the items are)", standInWin == 0 && moved == 0);
            // tree things whose tree is not standing: every tree row within the items' reach
            var area = new Rect(-R.radiusM, -R.radiusM, 2f * R.radiusM, 2f * R.radiusM); var items = placer.Area(area);
            int treeThings = 0, orphan = 0;
            foreach (var it in items)
            {
                var row = table.rows[it.Row]; if (!row.TreeRow) continue; treeThings++;
                float reach = row.place == Place.TreeItself ? 0.05f : row.maxM + 0.05f; bool ok = false; var p = new Vector2(it.At.x, it.At.z);
                foreach (var sp in scene.Values) if ((sp - p).magnitude <= reach) { ok = true; break; }
                if (!ok) orphan++;
            }
            Log($"tree things within {R.radiusM:0} m of the spawn: {treeThings}, with no scene tree at them {orphan}");
            Check("every tree thing sits at a standing tree", orphan == 0);
            yield break;
        }

        static void Counts(ItemTable table)
        {
            var n = new int[table.rows.Count]; foreach (var th in R.GetComponentsInChildren<ItemThing>()) { int r = table.rows.FindIndex(x => x.id == th.Id); if (r >= 0) n[r]++; }
            var sb = new StringBuilder("made round the spawn:"); for (int r = 0; r < n.Length; r++) sb.Append($" {table.rows[r].id} {n[r]}"); sb.Append(" (dead trees are TerrainTrees' own)");
            Log(sb.ToString());
        }
        static void Mass(ItemTable table)
        {
            int rocks = 0, bad = 0; float lo = float.MaxValue, hi = 0f;
            foreach (var th in R.GetComponentsInChildren<ItemThing>())
            {
                var row = table.Row(th.Id); if (row.shape != GreyShape.Boulder && row.shape != GreyShape.HalfSunkRock && row.shape != GreyShape.LogPile) continue; rocks++;
                var rb = th.GetComponent<Rigidbody>(); var col = th.GetComponent<Collider>();
                if (!rb || !rb.isKinematic || !col || Mathf.Abs(rb.mass - ItemShapes.MassKg(row)) > 1f) bad++;
                if (rb) { lo = Mathf.Min(lo, rb.mass); hi = Mathf.Max(hi, rb.mass); }
            }
            Log($"real objects (boulder, edge rock, log jam): {rocks}, mass {lo:0}..{hi:0} kg (boulder {ItemShapes.MassKg(table.Row("boulder")):0} kg, edge rock {ItemShapes.MassKg(table.Row("edge_rock")):0} kg, log jam {ItemShapes.MassKg(table.Row("log_jam")):0} kg); wrong {bad}");
            Check("rocks and the jam: kinematic Rigidbody, collider, mass from volume", bad == 0);
        }

        // ---- step 4: pick-up through FireRig's F-tap hook (the same calls TapF makes) ----
        static IEnumerator PickUp(ItemTable table)
        {
            Check("the items hook is on FireRig's F tap while the rig runs", GE.Survival.FireScene.FireRig.ItemsCost != null && GE.Survival.FireScene.FireRig.ItemsTake != null);
            var me = T.Player.transform.position; var all = R.GetComponentsInChildren<ItemThing>();
            foreach (var id in new[] { "twigs", "reeds", "cobble", "log_jam" })
            {
                ItemThing best = null; float bd = float.MaxValue;
                foreach (var th in all) { if (!th || th.Id != id) continue; float d = (th.transform.position - me).sqrMagnitude; if (d < bd) { bd = d; best = th; } }
                if (!best) { Log($"pick-up {id}: none made"); continue; }
                var at = new Vector2(best.transform.position.x, best.transform.position.z);
                var body = at + new Vector2(0.6f, 0f); var aim = (at - body).normalized; var eye = body - aim * 2f; // standing beside it, looking at it
                string into = ItemsPack.Into(table.rows[best.Row]); int before = into != null ? R.Pack.Count(into) : 0; string key = best.Key;
                float cost = GE.Survival.FireScene.FireRig.ItemsCost(aim, eye, body);
                bool took = GE.Survival.FireScene.FireRig.TapTakesItem(cost, float.MaxValue, float.MaxValue) && GE.Survival.FireScene.FireRig.ItemsTake();
                yield return null;
                if (into == null) { Check($"pick-up {id}: stays in the world (physical), not taken", !R.Taken.Contains(key) && best); continue; }
                Log($"pick-up {id}: aim cost {cost:0.0}, took {took}, pack now: {R.Pack}");
                Check($"pick-up {id}: into \"{into}\" (+{Mathf.Max(1, table.Row(id).count)}), gone from the world, kept as taken", took && R.Pack.Count(into) == before + Mathf.Max(1, table.Row(id).count) && !best && R.Taken.Contains(key));
            }
        }

        // ---- step 5: picked up stays picked up (leave the window and come back; a save and a load) ----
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
        static int StillMade(HashSet<string> keys) { int n = 0; foreach (var th in R.GetComponentsInChildren<ItemThing>()) if (th && keys.Contains(th.Key)) n++; return n; }
        static IEnumerator Keep()
        {
            if (!T.Windowed) { Check("step 5: the ground is a window", false); yield break; }
            var keys = new HashSet<string>(R.Taken); var home = T.Player.transform.position;
            float win = T.Window.Page * T.Window.Pages * T.Ground.Cell;
            Log($"step 5: {keys.Count} things taken ({string.Join(", ", keys)}); the window is {win:0} m, items made within {R.radiusM:0} m");
            Check("step 5: three things taken before leaving", keys.Count >= 3);
            // leave: far enough that the window and the items' cells both leave the spot
            int out0 = R.KeptOut; float away = win + R.radiusM + 200f;
            yield return WalkTo(home + new Vector3(away, 0f, 0f)); yield return Settle(R, 120f);
            Log($"step 5: walked {away:0} m away; things written into leaving pages {R.KeptOut - out0}; made near the spot now {StillMade(keys)}");
            Check("step 5: the taken things went with their pages when the window left", R.KeptOut - out0 >= keys.Count);
            yield return WalkTo(home); yield return Settle(R, 120f);
            int near = 0; foreach (var th in R.GetComponentsInChildren<ItemThing>()) if (th && (th.transform.position - home).sqrMagnitude < 60f * 60f) near++;
            Log($"step 5: back at the spot: {near} things made within 60 m, taken ones made again {StillMade(keys)}");
            Check("step 5: back again, the taken things stay gone (and the rest are made again)", StillMade(keys) == 0 && near > 0);
            // save, then a load: the load empties the rig's memory, the loaded pages give it back
            var ms = new MemoryStream(); int pages = T.WriteWindow(new BinaryWriter(ms)); ms.Position = 0;
            int in0 = R.KeptIn, reloads = R.Reloads;
            bool loaded = T.ReadWindow(new BinaryReader(ms), out string why);
            Log($"step 5: saved {pages} pages ({ms.Length / 1024} KB), loaded: {loaded} {why}; things read back from pages {R.KeptIn - in0}, Taken now {R.Taken.Count}");
            yield return Settle(R, 120f);
            bool allBack = true; foreach (var k in keys) allBack &= R.Taken.Contains(k);
            Check("step 5: the load emptied the rig's memory and its pages gave every taken thing back", loaded && R.Reloads == reloads + 1 && allBack && R.KeptIn - in0 >= keys.Count);
            near = 0; foreach (var th in R.GetComponentsInChildren<ItemThing>()) if (th && (th.transform.position - home).sqrMagnitude < 60f * 60f) near++;
            Check($"step 5: after the load the taken things stay gone ({near} others made within 60 m)", StillMade(keys) == 0 && near > 0);
        }

        // ---- stills ----
        static IEnumerator Stills(ItemPlacer placer, ItemTable table)
        {
            Directory.CreateDirectory(Out);
            var spawn = Vector2.zero; float axisYaw = Mathf.Atan2(T.Gen.Axis.x, T.Gen.Axis.y) * Mathf.Rad2Deg;
            var near = placer.Area(new Rect(-500f, -500f, 1000f, 1000f));
            for (int r = 0; r < table.rows.Count; r++)
            {
                var row = table.rows[r]; PlacedItem best = default; float bd = float.MaxValue;
                foreach (var it in near) { if (it.Row != r || it.Member != 0) continue; float d = new Vector2(it.At.x, it.At.z).magnitude; if (d < bd) { bd = d; best = it; } }
                if (bd == float.MaxValue) { Log($"still {row.id}: none within 500 m of the spawn"); continue; }
                // the camera: back from the thing toward the spawn, far enough to frame it; the walker stands there (its body is round the lens)
                var at = new Vector2(best.At.x, best.At.z); var dir = (spawn - at).sqrMagnitude > 1f ? (spawn - at).normalized : Vector2.right;
                float dist = Mathf.Clamp(row.size.magnitude * 2.2f, 2.2f, 14f); if (row.TreeRow) dist = Mathf.Max(dist, 4f);
                var cam2 = at + dir * dist; float cy = Surface(cam2) + Eye;
                for (int k = 0; k < 12 && T.Gen.WaterLevel(cam2.x, cam2.y) > T.Gen.Height(cam2.x, cam2.y); k++) { dir = Quaternion.Euler(0f, 0f, 30f) * dir; cam2 = at + dir * dist; cy = Surface(cam2) + Eye; } // stand on land
                T.Player.Place(new Vector3(cam2.x, Surface(cam2), cam2.y), 0f);
                yield return Frames(90); // the window, the ground ring and the trees catch up yield return Settle(R);
                float ty = Surface(at) + (row.place == Place.OnTree ? 1.2f : row.place == Place.TreeItself ? 2.5f : Mathf.Min(row.size.y * 0.5f, 1.2f));
                var eye = new Vector3(cam2.x, cy, cam2.y); var target = new Vector3(at.x, ty, at.y);
                string file = $"{Tag}_{r + 1:00}_{row.id}.png";
                yield return Shot(eye, Quaternion.LookRotation(target - eye), 60f, file);
                shots.Add((file, $"{row.thing}: {bd:0} m from the spawn at ({at.x:0}, {at.y:0}), camera {dist:0.0} m back at eye height ({row.place}; {row.seen})"));
            }
            // the wide still at the spawn, up the valley
            T.Player.Place(new Vector3(0f, Surface(spawn), 0f), axisYaw); yield return Frames(90); yield return Settle(R);
            var e0 = new Vector3(0f, Surface(spawn) + Eye, 0f);
            yield return Shot(e0, Quaternion.Euler(4f, axisYaw, 0f), 75f, $"{Tag}_00_spawn_wide.png");
            shots.Insert(0, ($"{Tag}_00_spawn_wide.png", $"wide, from the spawn at eye height up the valley (75 deg view; the game's fog: Night1's 4-38 m); {R.Things} things made round here"));
        }
        static float Surface(Vector2 p) { var l = T.LocalPos(new Vector3(p.x, 0f, p.y)); return T.Ground.Contains(l.x, l.z) ? T.Ground.SurfaceHeight(l.x, l.z) : T.Gen.Height(p.x, p.y); }

        static IEnumerator Shot(Vector3 eye, Quaternion rot, float fov, string file)
        {
            var src = T.Camera.GetComponent<Camera>(); var go = new GameObject("ITEMS still"); var cam = go.AddComponent<Camera>(); cam.CopyFrom(src);
            cam.fieldOfView = fov; cam.enabled = false; go.transform.SetPositionAndRotation(T.LocalPos(eye), rot);
            yield return Frames(2);
            var body = T.Player.GetComponentsInChildren<Renderer>(); foreach (var b in body) b.enabled = false; // the lens is inside the walker
            var rt = new RenderTexture(1600, 900, 24, RenderTextureFormat.ARGB32) { antiAliasing = 4 }; cam.targetTexture = rt; cam.Render();
            foreach (var b in body) b.enabled = true;
            var was = RenderTexture.active; RenderTexture.active = rt; var tex = new Texture2D(1600, 900, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, 1600, 900), 0, 0); tex.Apply(); RenderTexture.active = was;
            File.WriteAllBytes(Path.Combine(Out, file), tex.EncodeToPNG());
            cam.targetTexture = null; Object.Destroy(rt); Object.Destroy(tex); Object.Destroy(go);
            Log("still " + file);
        }

        static void Page()
        {
            var h = new StringBuilder();
            h.Append("<!DOCTYPE html><html><head><meta charset='utf-8'><title>ITEMS-1 step 3 stills</title><style>body{font:14px sans-serif;background:#222;color:#ddd;margin:20px}img{width:800px;border:1px solid #555;display:block;margin:4px 0 18px}pre{white-space:pre-wrap}</style></head><body>");
            h.Append($"<h2>ITEMS-1 step 3: grey shapes in the world, {Tag}</h2><p>From the game camera at eye height ({Eye} m over the walked surface), batch Play, no keys. Survival_Terrain1b.</p>");
            foreach (var (file, what) in shots) h.Append($"<h3>{System.Net.WebUtility.HtmlEncode(what)}</h3><img src='{file}'>");
            h.Append("<h3>log</h3><pre>").Append(System.Net.WebUtility.HtmlEncode(string.Join("\n", lines))).Append("</pre></body></html>");
            File.WriteAllText(Path.Combine(Out, $"scene_{Tag}.html"), h.ToString());
        }
    }
}
