using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.CrashWatch.EditorTools
{
    // ART-HAULER-PIECES-1 (the Lead 12-28): import check of Art's eight hauler pieces in an EMPTY TEST SCENE. Nothing of the play
    // branch's crash is read or changed and no layout code is here. Batch: -executeMethod ...CwProbeHauler.Run
    // The files are copied from ArtSource/Vehicles/HaulerPieces/v01/fbx into Assets/_Survival/CrashWatch/HaulerTest/ (a test copy).
    // The walk test is this probe's own: the game body's numbers (CrashWatchRig.BodyR 0.39 m, 1.8 m high, step 0.30 m; Art's page
    // says the step is 0.40 m, so both are tried) on a flat floor at y = 0, on a 0.2 m grid. It is not the walker in Play.
    public static class CwProbeHauler
    {
        const string Dir = "Assets/_Survival/CrashWatch/HaulerTest";
        static readonly string[] Names = { "Hauler_Nose", "Hauler_Mid", "Hauler_Tail", "Hauler_Engine", "Hauler_HullSlice", "Hauler_Propeller", "Hauler_Fin", "Hauler_WingEnd" };
        static readonly string[] Empties = { "PLACE_SlideTo", "PLACE_DugA", "PLACE_DugB", "PLACE_Fire", "PLACE_Stand" };
        static void Say(string s) => Debug.Log("CW hauler: " + s);
        static Transform Find(Transform root, string n) { foreach (var t in root.GetComponentsInChildren<Transform>(true)) if (t.name == n || t.name.StartsWith(n)) return t; return null; }

        public static void Run()
        {
            try { RunIn(); } catch (System.Exception e) { Debug.LogError("CW hauler: EXCEPTION " + e); }
            EditorApplication.Exit(0);
        }
        static void RunIn()
        {
            string src = Path.GetFullPath(Path.Combine(Application.dataPath, "../../ArtSource/Vehicles/HaulerPieces/v01/fbx"));
            Directory.CreateDirectory(Dir); int copied = 0;
            foreach (var n in Names) { string a = Path.Combine(src, n + ".fbx"), b = Dir + "/" + n + ".fbx"; if (!File.Exists(a)) { Say($"MISSING source file {a}"); continue; } if (!File.Exists(b) || new FileInfo(a).Length != new FileInfo(b).Length || !BytesSame(a, b)) { File.Copy(a, b, true); copied++; } }
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            Say($"{copied} of {Names.Length} files copied from ArtSource into {Dir} (the rest were the same bytes already)");
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var ground = GameObject.CreatePrimitive(PrimitiveType.Cube); ground.name = "TestGround (flat, top at y = 0)"; ground.transform.position = new Vector3(0f, -0.5f, 0f); ground.transform.localScale = new Vector3(400f, 1f, 400f);
            var gcol = ground.GetComponent<Collider>();
            float xAt = 0f;
            foreach (var n in Names)
            {
                var asset = AssetDatabase.LoadAssetAtPath<GameObject>(Dir + "/" + n + ".fbx"); if (!asset) { Say($"{n}: NOT IMPORTED"); continue; }
                var imp = AssetImporter.GetAtPath(Dir + "/" + n + ".fbx") as ModelImporter;
                var go = (GameObject)PrefabUtility.InstantiatePrefab(asset); go.name = n; go.transform.position = new Vector3(xAt, 0f, 0f); xAt += 40f;
                // ---- import facts
                int drawn = 0, drawnMeshes = 0, colTris = 0, colSub = 0; MeshFilter col = null; bool colReadable = false, colDrawn = false; var mats = new SortedSet<string>(); var b = new Bounds(); bool first = true; string scales = ""; var odd = new List<string>();
                foreach (var t in go.GetComponentsInChildren<Transform>(true)) { var ls = t.lossyScale; if (Mathf.Abs(ls.x - 1f) > 0.001f || Mathf.Abs(ls.y - 1f) > 0.001f || Mathf.Abs(ls.z - 1f) > 0.001f) odd.Add($"{t.name} {ls.x:0.###},{ls.y:0.###},{ls.z:0.###}"); }
                foreach (var mf in go.GetComponentsInChildren<MeshFilter>(true))
                {
                    var m = mf.sharedMesh; if (!m) continue; var mr = mf.GetComponent<MeshRenderer>();
                    if (mf.name.StartsWith("COL_")) { col = mf; colTris += m.triangles.Length / 3; colSub = m.subMeshCount; colReadable = m.isReadable; colDrawn = mr && mr.enabled; continue; }
                    drawn += m.triangles.Length / 3; drawnMeshes++; if (mr) { foreach (var mt in mr.sharedMaterials) mats.Add(mt ? mt.name : "(none)"); if (first) { b = mr.bounds; first = false; } else b.Encapsulate(mr.bounds); }
                }
                string emp = ""; int found = 0; foreach (var e in Empties) { var t = Find(go.transform, e); if (t) { found++; var lp = go.transform.InverseTransformPoint(t.position); emp += $" {e} ({lp.x:0.00}, {lp.y:0.00}, {lp.z:0.00});"; } else emp += $" {e} NOT FOUND;"; }
                var rs = go.transform.localScale; var re = go.transform.localEulerAngles;
                Say($"{n} IMPORT: root scale {rs.x:0.###},{rs.y:0.###},{rs.z:0.###}, root turn {re.x:0},{re.y:0},{re.z:0}; importer scale factor {(imp ? imp.globalScale : -1f):0.###}, file scale used {(imp ? imp.useFileScale : false)} ({(imp ? imp.fileScale : -1f):0.###}), colliders made by the import {(imp ? imp.addCollider : false)}, meshes readable {(imp ? imp.isReadable : false)}; children not at scale 1: {(odd.Count == 0 ? "none" : string.Join(" | ", odd))}; drawn: {drawnMeshes} mesh(es), {drawn} triangles, box {b.size.x:0.0} x {b.size.z:0.0} m, {b.size.y:0.0} m high, lowest point {b.min.y:0.00} m and highest {b.max.y:0.00} m against the pivot; materials: {string.Join(", ", mats)}; solid: {(col ? $"'{col.name}' {colTris} triangles in {colSub} part(s), readable {colReadable}, has a renderer that would DRAW it: {colDrawn}" : "NO COL_ MESH")}; empties {found} of {Empties.Length}:{emp}");
                if (!col) continue;
                var mc = col.gameObject.AddComponent<MeshCollider>(); mc.sharedMesh = col.sharedMesh; { var mr = col.GetComponent<MeshRenderer>(); if (mr) mr.enabled = false; }
                Transform slide = Find(go.transform, "PLACE_SlideTo"), da = Find(go.transform, "PLACE_DugA"), db = Find(go.transform, "PLACE_DugB"), stand = Find(go.transform, "PLACE_Stand"), fireP = Find(go.transform, "PLACE_Fire");
                if (slide && da && db) { var s = slide.position - go.transform.position; var e = db.position - da.position; var mid = (da.position + db.position) / 2f - go.transform.position; Say($"{n} PLACE: the slide runs {new Vector2(s.x, s.z).magnitude:0.0} m flat (rise {s.y:0.00} m) at bearing {Bear(s):0}; the dug-in edge is {e.magnitude:0.0} m long at bearing {Bear(e):0}, its middle {new Vector2(mid.x, mid.z).magnitude:0.0} m from the pivot at bearing {Bear(mid):0} and {mid.y:0.00} m over it; the edge lies {Mathf.Abs(Mathf.DeltaAngle(Bear(s), Bear(e))):0} degrees off the slide line (90 = square across it)"); }
                // ---- the walk-in test and the machines' map, at each sink
                bool hull = n == "Hauler_Nose" || n == "Hauler_Mid" || n == "Hauler_Tail" || n == "Hauler_HullSlice";
                foreach (float sink in new[] { 0.10f, 0.25f, n == "Hauler_Mid" ? 0.35f : 0.40f })
                {
                    go.transform.position = new Vector3(go.transform.position.x, -sink, go.transform.position.z); Physics.SyncTransforms();
                    if (hull) foreach (float step in new[] { 0.30f }) Walk(n, go, mc, gcol, sink, step, stand, fireP);
                    if (sink == 0.25f) foreach (float yaw in new[] { 0f, 37f }) { go.transform.rotation = Quaternion.Euler(0f, yaw, 0f); Physics.SyncTransforms(); Map(n, go, mc, sink, yaw, stand, hull); }
                    go.transform.rotation = Quaternion.identity;
                }
                // Art's corrected limits (main 594c98867): Nose and Tail 4 degrees any way, Mid 4 along the slide and 2 across (one oval), sink 10 to 40 cm (Mid 35).
                // Eight directions of "this side down", at the shallowest and the deepest sink, the 30 cm step. The hull slice keeps 3 degrees, its edge down.
                bool big = n == "Hauler_Nose" || n == "Hauler_Mid" || n == "Hauler_Tail";
                if (big && slide)
                {
                    go.transform.rotation = Quaternion.identity; var sd = slide.position - go.transform.position; sd.y = 0f; sd.Normalize(); float along = 4f, across = n == "Hauler_Mid" ? 2f : 4f, deep = n == "Hauler_Mid" ? 0.35f : 0.40f;
                    foreach (float sink in new[] { 0.10f, 0.25f, deep })
                    {
                        int inN = 0, standN = 0; string worst = ""; float worstShare = 2f, steepest = 0f, highest = 0f; string fails = "";
                        for (int d = 0; d < 8; d++)
                        {
                            float th = d * 45f * Mathf.Deg2Rad, c = Mathf.Cos(th), si = Mathf.Sin(th), lim = 1f / Mathf.Sqrt(c * c / (along * along) + si * si / (across * across)); var down = Quaternion.Euler(0f, d * 45f, 0f) * sd; var ax = Vector3.Cross(Vector3.up, down);
                            go.transform.rotation = Quaternion.identity; go.transform.position = new Vector3(go.transform.position.x, -sink, go.transform.position.z); go.transform.RotateAround(go.transform.position, ax, lim); Physics.SyncTransforms();
                            Quiet = true; Walk(n, go, mc, gcol, sink, 0.30f, stand, fireP); Quiet = false; float share = lastAll > 0f ? lastGot / lastAll : 0f;
                            if (lastGot > 1f) inN++; else fails += $" [{d * 45} degrees off the slide, {lim:0.0} degrees]"; if (lastStand && lastGot > 1f) standN++; steepest = Mathf.Max(steepest, lastSteep); highest = Mathf.Max(highest, lastHigh);
                            if (share < worstShare) { worstShare = share; worst = $"{d * 45} degrees off the slide down by {lim:0.0} degrees: {lastGot:0.0} of {lastAll:0.0} m2"; }
                        }
                        Say($"{n} TILT sunk {sink * 100f:0} cm, step 30 cm, tilted to Art's limit with each of 8 sides down: entered in {inN} of 8, PLACE_Stand reached in {standN} of 8; the least floor reached: {worst}; the steepest floor he walked {steepest:0} degrees (the body's limit is 45); the highest step from the ground onto the piece {highest * 100f:0} cm{(fails.Length > 0 ? "; NOT entered with this side down:" + fails : "")}");
                    }
                }
                else if (hull && da && db) foreach (float sink in new[] { 0.25f, 0.40f })
                {
                    float tilt = 3f; go.transform.rotation = Quaternion.identity; go.transform.position = new Vector3(go.transform.position.x, -sink, go.transform.position.z); var ax = db.position - da.position; ax.y = 0f; ax.Normalize(); var piv = go.transform.position; float y0 = (da.position.y + db.position.y) / 2f;
                    go.transform.RotateAround(piv, ax, tilt); if ((da.position.y + db.position.y) / 2f > y0) go.transform.RotateAround(piv, ax, -2f * tilt); Physics.SyncTransforms();
                    Walk(n, go, mc, gcol, sink, 0.30f, stand, fireP, $" TILTED {tilt:0.#} degrees (the dug-in edge {(y0 - (da.position.y + db.position.y) / 2f) * 100f:0} cm lower)");
                }
                go.transform.rotation = Quaternion.identity; go.transform.position = new Vector3(go.transform.position.x, -0.25f, go.transform.position.z); Physics.SyncTransforms();
            }
            EditorSceneManager.SaveScene(scene, Dir + "/HaulerTest.unity");
            Say("DONE: the test scene is saved as " + Dir + "/HaulerTest.unity (eight pieces 40 m apart, each sunk 25 cm on a flat floor)");
        }
        static bool BytesSame(string a, string b) { var x = File.ReadAllBytes(a); var y = File.ReadAllBytes(b); if (x.Length != y.Length) return false; for (int i = 0; i < x.Length; i++) if (x[i] != y[i]) return false; return true; }
        static float Bear(Vector3 v) => Mathf.Repeat(Mathf.Atan2(v.x, v.z) * Mathf.Rad2Deg, 360f);

        // every near-level top face under (x, z), from above down: the ray is started again under each hit
        static float lastSlope; static readonly Dictionary<long, float> slopeAt = new Dictionary<long, float>();
        static void Floors(float x, float z, float top, List<(float y, Collider c)> into, List<float> slopes = null)
        {
            into.Clear(); slopes?.Clear(); float y = top;
            for (int i = 0; i < 12; i++) { if (!Physics.Raycast(new Vector3(x, y, z), Vector3.down, out var h, y + 2f, ~0, QueryTriggerInteraction.Ignore)) break; if (h.normal.y > 0.7f) { into.Add((h.point.y, h.collider)); slopes?.Add(Mathf.Acos(Mathf.Clamp01(h.normal.y)) * Mathf.Rad2Deg); } y = h.point.y - 0.03f; if (y < -1f) break; }
        }
        static float lastAll, lastGot, lastSteep, lastHigh; static bool lastStand; public static bool Quiet;
        static void Walk(string n, GameObject go, MeshCollider mc, Collider ground, float sink, float step, Transform stand, Transform fireP, string tag = "")
        {
            const float cell = 0.2f, R = CrashWatchRig.BodyR, head = 1.8f; var bb = mc.bounds; bb.Expand(new Vector3(4f, 0f, 4f));
            int nx = Mathf.CeilToInt(bb.size.x / cell), nz = Mathf.CeilToInt(bb.size.z / cell); var nodes = new List<(float y, bool onPiece, bool ok)>[nx * nz]; var tmp = new List<(float y, Collider c)>(); var sl = new List<float>(); slopeAt.Clear();
            for (int z = 0; z < nz; z++) for (int x = 0; x < nx; x++)
            {
                float wx = bb.min.x + (x + 0.5f) * cell, wz = bb.min.z + (z + 0.5f) * cell; Floors(wx, wz, bb.max.y + 1f, tmp, sl); var l = new List<(float, bool, bool)>(); for (int k = 0; k < sl.Count; k++) slopeAt[((long)(x + z * nx) << 8) | (long)k] = sl[k];
                foreach (var (y, c) in tmp) { float lo = y + step + R, hi = Mathf.Max(lo, y + head - R); bool free = !Physics.CheckCapsule(new Vector3(wx, lo, wz), new Vector3(wx, hi, wz), R, ~0, QueryTriggerInteraction.Ignore); l.Add((y, c == mc, free)); }
                nodes[x + z * nx] = l;
            }
            var seen = new HashSet<long>(); var q = new Queue<(int x, int z, int k)>();
            void Push(int x, int z, int k) { long key = ((long)(x + z * nx) << 8) | (long)k; if (seen.Add(key)) q.Enqueue((x, z, k)); }
            for (int z = 0; z < nz; z++) for (int x = 0; x < nx; x++) { if (x != 0 && z != 0 && x != nx - 1 && z != nz - 1) continue; var l = nodes[x + z * nx]; for (int k = 0; k < l.Count; k++) if (l[k].ok && !l[k].onPiece) Push(x, z, k); }
            float highStep = 0f; 
            while (q.Count > 0)
            {
                var (x, z, k) = q.Dequeue(); var me = nodes[x + z * nx][k];
                foreach (var (dx, dz) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
                {
                    int ax = x + dx, az = z + dz; if (ax < 0 || az < 0 || ax >= nx || az >= nz) continue; var l = nodes[ax + az * nx];
                    for (int j = 0; j < l.Count; j++) { if (!l[j].ok) continue; float up = l[j].y - me.y; if (up > step + 0.005f || up < -1.5f) continue; long key = ((long)(ax + az * nx) << 8) | (long)j; if (!seen.Contains(key) && !me.onPiece && l[j].onPiece) highStep = Mathf.Max(highStep, up); Push(ax, az, j); }
                }
            }
            int all = 0, got = 0; float fLo = 1e9f, fHi = -1e9f, uLo = 1e9f, steep = 0f; 
            for (int i = 0; i < nodes.Length; i++) for (int k = 0; k < nodes[i].Count; k++) { var nd = nodes[i][k]; if (!nd.onPiece || !nd.ok || nd.y > 1.2f) continue; all++; if (seen.Contains(((long)i << 8) | (long)k)) { got++; fLo = Mathf.Min(fLo, nd.y); fHi = Mathf.Max(fHi, nd.y); steep = Mathf.Max(steep, slopeAt[((long)i << 8) | (long)k]); } else uLo = Mathf.Min(uLo, nd.y); }
            string At(Transform t, string what) { if (!t) return ""; int x = Mathf.FloorToInt((t.position.x - bb.min.x) / cell), z = Mathf.FloorToInt((t.position.z - bb.min.z) / cell); bool r = false, any = false; for (int dz = -2; dz <= 2; dz++) for (int dx = -2; dx <= 2; dx++) { int ax = x + dx, az = z + dz; if (ax < 0 || az < 0 || ax >= nx || az >= nz) continue; var l = nodes[ax + az * nx]; for (int k = 0; k < l.Count; k++) if (l[k].onPiece && l[k].ok && l[k].y < 1.2f) { any = true; if (seen.Contains(((long)(ax + az * nx) << 8) | (long)k)) r = true; } } return $"; {what}: {(r ? "reached" : any ? "NOT reached (he could stand there)" : "NO standing floor within 0.4 m of it")}"; }
            lastAll = all * cell * cell; lastGot = got * cell * cell; lastSteep = steep; lastHigh = highStep; lastStand = !stand || At(stand, "s").Contains(": reached");
            if (!Quiet) Say($"{n} WALK{tag} sunk {sink * 100f:0} cm, step {step * 100f:0} cm: floor of the piece he can stand on (under 1.2 m) {all * cell * cell:0.0} m2, reached on foot from outside {got * cell * cell:0.0} m2{(got > 0 ? $" (floor {fLo * 100f:0} to {fHi * 100f:0} cm over the ground; the highest single step from the ground onto the piece that was used: {highStep * 100f:0} cm; the steepest floor of the piece he walked: {steep:0} degrees)" : $" (NOT ONE spot; the lowest floor he could stand on is {uLo * 100f:0} cm over the ground)")}{At(stand, "PLACE_Stand")}{At(fireP, "PLACE_Fire")}");
        }
        // the machines' map as the patrol makes it (1 m cells at whole metres; a cell is closed if a box 0.9 x 0.6 x 0.9 m at 0.65 m over the ground touches the solid)
        static void Map(string n, GameObject go, MeshCollider mc, float sink, float yaw, Transform stand, bool hull)
        {
            var bb = mc.bounds; int x0 = Mathf.FloorToInt(bb.min.x) - 14, z0 = Mathf.FloorToInt(bb.min.z) - 14, nx = Mathf.CeilToInt(bb.max.x) + 14 - x0 + 1, nz = Mathf.CeilToInt(bb.max.z) + 14 - z0 + 1;
            var open = new bool[nx * nz]; var floor = new bool[nx * nz]; var hits = new Collider[8]; var tmp = new List<(float y, Collider c)>(); int closed = 0, floorCells = 0, floorOpen = 0;
            for (int z = 0; z < nz; z++) for (int x = 0; x < nx; x++)
            {
                float wx = x0 + x, wz = z0 + z; int c = x + z * nx; int k = Physics.OverlapBoxNonAlloc(new Vector3(wx, 0.65f, wz), new Vector3(0.45f, 0.3f, 0.45f), hits, Quaternion.identity, ~0, QueryTriggerInteraction.Ignore); bool cl = false; for (int i = 0; i < k; i++) if (hits[i] == mc) cl = true;
                open[c] = !cl; if (cl) closed++;
                Floors(wx, wz, bb.max.y + 1f, tmp); foreach (var (y, col) in tmp) if (col == mc && y < 1.2f && Physics.Raycast(new Vector3(wx, y + 0.1f, wz), Vector3.up, 8f, ~0, QueryTriggerInteraction.Ignore)) floor[c] = true; // a floor of the piece with steel over it: inside
                if (floor[c]) { floorCells++; if (open[c]) floorOpen++; }
            }
            // clearance (8 neighbours) and the widest lane from the box edge
            var cl2 = new int[nx * nz]; var q = new Queue<int>(); for (int i = 0; i < cl2.Length; i++) { cl2[i] = open[i] ? 99 : 0; if (!open[i]) q.Enqueue(i); }
            while (q.Count > 0) { int c = q.Dequeue(); int x = c % nx, z = c / nx; for (int dz = -1; dz <= 1; dz++) for (int dx = -1; dx <= 1; dx++) { int ax = x + dx, az = z + dz; if (ax < 0 || az < 0 || ax >= nx || az >= nz) continue; int a = ax + az * nx; if (cl2[a] > cl2[c] + 1) { cl2[a] = cl2[c] + 1; q.Enqueue(a); } } }
            int[] best = new int[nx * nz];
            for (int w = 8; w >= 1; w--)
            {
                var seen = new bool[nx * nz]; q.Clear(); for (int z = 0; z < nz; z++) for (int x = 0; x < nx; x++) if ((x == 0 || z == 0 || x == nx - 1 || z == nz - 1) && cl2[x + z * nx] >= w) { seen[x + z * nx] = true; q.Enqueue(x + z * nx); }
                while (q.Count > 0) { int c = q.Dequeue(); if (best[c] == 0) best[c] = w; int x = c % nx, z = c / nx; foreach (var (dx, dz) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) }) { int ax = x + dx, az = z + dz; if (ax < 0 || az < 0 || ax >= nx || az >= nz) continue; int a = ax + az * nx; if (!seen[a] && cl2[a] >= w) { seen[a] = true; q.Enqueue(a); } } }
            }
            int inReach = 0, widest = 0; for (int i = 0; i < best.Length; i++) if (floor[i] && open[i] && best[i] > 0) { inReach++; widest = Mathf.Max(widest, best[i]); }
            string st = ""; if (stand) { int w = 0; for (int z = 0; z < nz; z++) for (int x = 0; x < nx; x++) { float dx = x0 + x - stand.position.x, dz = z0 + z - stand.position.z; if (dx * dx + dz * dz <= 2.25f) w = Mathf.Max(w, best[x + z * nx]); } st = w > 0 ? $"; to within 1.5 m of PLACE_Stand the narrowest lane is {2 * w - 1} m" : "; NO lane on the map comes within 1.5 m of PLACE_Stand"; }
            Say($"{n} MAP sunk {sink * 100f:0} cm, turned {yaw:0} degrees: the solid closes {closed} cells of 1 m; {(hull ? $"cells with the piece's floor under steel {floorCells}, of them open on the map {floorOpen}, of them reached from outside {inReach}{(inReach > 0 ? $" (the widest lane that reaches an inside cell: {2 * widest - 1} m)" : "")}{st}" : "not a walk-in piece")}");
        }
    }
}
