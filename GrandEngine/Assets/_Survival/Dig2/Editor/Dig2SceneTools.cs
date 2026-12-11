using System.Collections;
using System.Collections.Generic;
using System.IO;
using GE.Survival.Core;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Dig2.EditorTools
{
    // S0-DIG-2 tools. Batch (call Unity.exe directly, no -quit; the check exits by itself):
    //   -executeMethod GE.Survival.Dig2.EditorTools.Dig2SceneTools.MakeAssets   settings + scene Survival_Dig2
    //   -executeMethod GE.Survival.Dig2.EditorTools.Dig2SceneTools.Check        A/B/C measures, stills, video frames, Play twice
    // Every line logged starts DIG2.
    public static class Dig2SceneTools
    {
        const string Root = "Assets/_Survival";
        public const string ScenePath = Root + "/Scenes/Survival_Dig2.unity";
        const string Dir = Root + "/Dig2/Settings";
        const string SettingsPath = Dir + "/Dig2Settings.asset", ValleyPath = Dir + "/Dig2ValleySettings.asset";
        const string CoreValley = Root + "/Settings/ValleySettings.asset";
        const string GhostMat = Root + "/Dig/Settings/DigGhost.mat", ToolMat = Root + "/Dig/Settings/DigPiece.mat";
        const string Stills = "../reports/playtest/2026-12-10_s0dig2/";
        const string Frames = "../reports/playtest/2026-12-10_s0dig2/frames/";

        [MenuItem("Survival/Make S0-DIG-2 assets and scene")]
        public static void MakeAssets()
        {
            var s = AssetDatabase.LoadAssetAtPath<Dig2Settings>(SettingsPath);
            if (!s) { s = ScriptableObject.CreateInstance<Dig2Settings>(); AssetDatabase.CreateAsset(s, SettingsPath); }
            s.ghostMaterial = AssetDatabase.LoadAssetAtPath<Material>(GhostMat); s.toolMaterial = AssetDatabase.LoadAssetAtPath<Material>(ToolMat);
            EditorUtility.SetDirty(s);
            var vs = AssetDatabase.LoadAssetAtPath<ValleySettings>(ValleyPath);
            if (!vs) { vs = Object.Instantiate(AssetDatabase.LoadAssetAtPath<ValleySettings>(CoreValley)); AssetDatabase.CreateAsset(vs, ValleyPath); }
            AssetDatabase.SaveAssets();
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var valley = new GameObject("SurvivalValley").AddComponent<SurvivalValley>(); valley.EditorSetSettings(vs);
            var rig = new GameObject("Dig2Rig").AddComponent<Dig2Rig>(); rig.EditorSet(s, valley);
            EditorUtility.SetDirty(valley); EditorUtility.SetDirty(rig); EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            Debug.Log("DIG2 assets and scene written: " + ScenePath);
        }

        // ---------------- the batch Play check ----------------
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static bool running, replay; static int errors; static string firstError = "", firstHash;
        static double t0; static readonly List<string> results = new List<string>();
        static bool video;

        public static void Check() { video = System.Environment.GetCommandLineArgs().Length > 0 && System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-dig2video") >= 0; Begin(); }
        static void Begin()
        {
            running = true; errors = 0; firstError = ""; firstHash = null; replay = false; results.Clear();
            Directory.CreateDirectory(Stills);
            Application.logMessageReceived += OnLog;
            EditorSceneManager.OpenScene(ScenePath);
            jobs.Clear(); jobs.Push(Run()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static void OnLog(string msg, string stack, LogType type)
        {
            if (type != LogType.Error && type != LogType.Exception && type != LogType.Assert) return;
            errors++; if (firstError == "") firstError = msg + " | " + (stack ?? "").Split('\n')[0];
        }
        static void Done(int code)
        {
            running = false; EditorApplication.update -= Step; Application.logMessageReceived -= OnLog;
            Time.captureFramerate = 0; Time.timeScale = 1f;
            foreach (var r in results) Debug.Log("DIG2 result " + r);
            Debug.Log($"DIG2 errors logged: {errors}" + (errors > 0 ? " (first: " + firstError + ")" : ""));
            Debug.Log(code == 0 ? "DIG2 CHECK PASSED" : "DIG2 CHECK FAILED");
            EditorApplication.Exit(code);
        }
        static void Fail(string why) { Debug.Log("DIG2 FAILED: " + why); Done(1); }
        static void Log(string s) { results.Add(s); Debug.Log("DIG2 " + s); }

        static void Step()
        {
            if (!running) return;
            if (EditorApplication.timeSinceStartup - t0 > 2400) { Fail("timeout"); return; }
            if (!EditorApplication.isPlaying) { if (replay) { replay = false; EditorApplication.isPlaying = true; } return; }
            if (jobs.Count == 0) return;
            try { var top = jobs.Peek(); if (top.MoveNext()) { if (top.Current is IEnumerator inner) jobs.Push(inner); } else jobs.Pop(); }
            catch (System.Exception e) { Fail("exception: " + e); }
        }

        static SurvivalValley V => Object.FindAnyObjectByType<SurvivalValley>();
        static Dig2Rig R => Object.FindAnyObjectByType<Dig2Rig>();
        internal static IEnumerator Wait(int n) { for (int k = 0; k < n; k++) yield return null; }
        internal static IEnumerator WaitSec(float s) { float t = Time.realtimeSinceStartup + s; while (Time.realtimeSinceStartup < t) yield return null; }

        static IEnumerator Switch(GroundOption o, bool keepOps = false)
        {
            var rig = R; if (!keepOps) rig.Ops.Clear();
            float before = rig.BoundAt; rig.SetOption(o);
            float give = Time.realtimeSinceStartup + 60f;
            while ((!rig.Ready || rig.BoundAt == before) && Time.realtimeSinceStartup < give) yield return null;
            yield return Wait(3);
        }

        // test prep only (not an op): no snow within r of c
        internal static void Bare(Dig2Rig rig, Vector2 c, float r)
        {
            var f = rig.Fine.SnowField; var pts = new List<FieldPoint>(); f.Near(c, r, pts);
            foreach (var p in pts) { float s = f.Snow(p.Key); if (s > 0f) f.AddSnow(p.Key, -s - 0.01f); }
            rig.Fine.Commit(); rig.Valley.Chunks.Flush(); rig.FineMesh.Flush(); Physics.SyncTransforms();
        }

        static void Shot(string name, Vector3 at, Vector3 lookAt) => Shot(name, at, lookAt, Stills);
        internal static void Shot(string name, Vector3 at, Vector3 lookAt, string dir)
        {
            var v = V; var cam = v.Camera.Cam;
            v.Camera.enabled = false; cam.transform.position = at; cam.transform.LookAt(lookAt);
            var rig = R; if (rig) rig.SendMessage("LateUpdate"); // the review sun follows the camera
            foreach (var l in Object.FindObjectsByType<SurvivalLook>()) l.Apply();
            const int Wd = 1280, Ht = 720;
            var rt = RenderTexture.GetTemporary(Wd, Ht, 24); var old = cam.targetTexture; cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
            var tex = new Texture2D(Wd, Ht, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, Wd, Ht), 0, 0); tex.Apply();
            RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt);
            File.WriteAllBytes(dir + name + ".png", tex.EncodeToPNG()); Object.DestroyImmediate(tex);
            v.Camera.enabled = true;
            Debug.Log($"DIG2 still {name}");
        }

        internal static string Hash(SurvivalValley v)
        {
            var g = v.Ground; unchecked
            {
                int h = 17; for (int j = 0; j < g.Nz; j += 7) for (int i = 0; i < g.Nx; i += 7) h = h * 31 + Mathf.RoundToInt(g.SurfaceAt(i, j) * 1000f) + (int)g.KindAt(i, j);
                return $"{h:X8}";
            }
        }

        internal static Vector2? Find(GroundData g, float r, float minSlope, float maxSlope, Vector2? awayFrom = null, float minAway = 0f, float zFrom = 20f)
        {
            for (float z = zFrom; z < 180f; z += 2f) for (float x = g.Origin.x + 10f; x < g.Origin.x + g.SizeX - 10f; x += 2f)
            {
                if (awayFrom.HasValue && Vector2.Distance(awayFrom.Value, new Vector2(x, z)) < minAway) continue;
                float sl = g.Slope(x, z); if (sl < minSlope || sl > maxSlope) continue;
                bool ok = true;
                for (float dz = -r; dz <= r && ok; dz += 0.5f) for (float dx = -r; dx <= r && ok; dx += 0.5f)
                    if (g.Kind(x + dx, z + dz) != GroundKind.FrozenSoil || g.Slope(x + dx, z + dz) > maxSlope + 8f || g.SnowDepth(x + dx, z + dz) > 0.6f) ok = false;
                if (ok) return new Vector2(x, z);
            }
            return null;
        }

        // the ground's profile along x through c: centre depth below the made ground, and the width where it is 5 cm or more dug
        internal static void Profile(Dig2Rig rig, Vector2 c, out float depth, out float width)
        {
            var f = rig.Fine; depth = 0f; float x0 = float.MaxValue, x1 = float.MinValue;
            for (float dx = -1.2f; dx <= 1.2f; dx += 0.02f)
            {
                float x = c.x + dx, made = MadeGround(rig, x, c.y), now = f.GroundHeight(x, c.y), d = made - now;
                depth = Mathf.Max(depth, d); if (d >= 0.05f) { x0 = Mathf.Min(x0, dx); x1 = Mathf.Max(x1, dx); }
            }
            width = x1 > x0 ? x1 - x0 : 0f;
        }
        internal static float MadeGround(Dig2Rig rig, float x, float z)
        {
            var d = rig.Fine.Data; float fx = Mathf.Clamp((x - d.Origin.x) / d.Cell, 0f, d.Nx - 1.0001f), fz = Mathf.Clamp((z - d.Origin.y) / d.Cell, 0f, d.Nz - 1.0001f);
            int i = (int)fx, j = (int)fz; float u = fx - i, v = fz - j;
            return Mathf.Lerp(Mathf.Lerp(d.BaseGroundAt(i, j), d.BaseGroundAt(i + 1, j), u), Mathf.Lerp(d.BaseGroundAt(i, j + 1), d.BaseGroundAt(i + 1, j + 1), u), v);
        }

        // colliders vs the drawn fine surface: points where the top collider is not the fine surface (a land triangle poking through)
        static int Pokes(Dig2Rig rig, Vector2 c, float r, out float worst, out int samples, out float meshOff, out float fineOff)
        {
            int n = 0; worst = 0f; samples = 0; meshOff = 0f; fineOff = 0f; var d0 = rig.Fine.Data; var fineRoot = rig.FineMesh.transform;
            for (float dz = -r; dz <= r; dz += 0.05f) for (float dx = -r; dx <= r; dx += 0.05f)
            {
                float x = c.x + dx, z = c.y + dz;
                if (!Physics.Raycast(new Vector3(x, 500f, z), Vector3.down, out var hit, 1000f, ~0, QueryTriggerInteraction.Ignore)) continue;
                if (hit.collider.GetComponentInParent<CharacterController>()) continue;
                samples++;
                int ci = Mathf.FloorToInt((x - d0.Origin.x) / d0.Cell), cj = Mathf.FloorToInt((z - d0.Origin.y) / d0.Cell);
                bool fineCell = rig.Fine.CellDrawn(ci, cj), byFine = hit.collider.transform.IsChildOf(fineRoot);
                float d = hit.point.y - rig.Fine.SurfaceHeight(x, z);
                if (fineCell && !byFine && d > 0.01f) { n++; worst = Mathf.Max(worst, d); }   // a land triangle above the fine surface
                else if (!byFine) meshOff = Mathf.Max(meshOff, Mathf.Abs(d));
                else fineOff = Mathf.Max(fineOff, Mathf.Abs(d));             // land triangles vs the smooth height query
            }
            return n;
        }

        static long ChunkBytes(SurvivalValley v, out int tris)
        {
            long b = 0; tris = 0;
            foreach (var mf in v.Chunks.GetComponentsInChildren<MeshFilter>(true)) if (mf.sharedMesh) { b += UnityEngine.Profiling.Profiler.GetRuntimeMemorySizeLong(mf.sharedMesh); tris += mf.sharedMesh.triangles.Length / 3; }
            return b;
        }

        // ground and snow written as separate lists: land points (A, B: int key + float), fine ground points (C: 2 ints + float),
        // fine snow points (all: 2 ints + float). Returns the ground part alone and the whole.
        static void SaveSize(Dig2Rig rig, out int groundRaw, out int groundGz, out int raw, out int gz, out int groundN, out int snowN, out int opsRaw)
        {
            var g = rig.Fine.Data; var ms = new MemoryStream(); var w = new BinaryWriter(ms);
            int c = 0; bool owns = rig.Fine.OwnsGround;
            if (!owns) foreach (var kv in g.Edits) if (kv.Value.Ground != 0f) { w.Write(kv.Key); w.Write(kv.Value.Ground); c++; }
            if (owns) rig.Fine.ForEach((k, G, S) => { if (G != 0f) { w.Write(FieldKey.A(k)); w.Write(FieldKey.B(k)); w.Write(G); c++; } });
            w.Flush(); groundRaw = (int)ms.Length; groundGz = Gz(ms.ToArray());
            int sN = 0; rig.Fine.ForEach((k, G, S) => { if (S != 0f) { w.Write(FieldKey.A(k)); w.Write(FieldKey.B(k)); w.Write(S); sN++; } });
            w.Flush(); raw = (int)ms.Length; groundN = c; snowN = sN;
            gz = Gz(ms.ToArray());
            opsRaw = rig.Ops.Count * (1 + 8 + 8 + 4 + 4 + 4);
        }
        static int Gz(byte[] b)
        {
            var zs = new MemoryStream(); using (var z = new System.IO.Compression.GZipStream(zs, System.IO.Compression.CompressionLevel.Optimal, true)) z.Write(b, 0, b.Length);
            return (int)zs.Length;
        }

        static IEnumerator Run()
        {
            yield return Wait(30);
            var v = V; var rig = R;
            float give = Time.realtimeSinceStartup + 60f; while ((!rig || !rig.Ready) && Time.realtimeSinceStartup < give) { yield return null; rig = R; }
            if (!v || !rig || !rig.Ready) { Fail("valley or rig not ready"); yield break; }
            rig.UseInput = false; v.Input.enabled = false; rig.ShowHelp = false;
            var s = rig.Settings;
            Log($"swing times: pick {rig.SwingSeconds(Dig2Tool.Pick):0.00} s, shovel {rig.SwingSeconds(Dig2Tool.Shovel):0.00} s, raise/level {rig.SwingSeconds(Dig2Tool.Raise):0.00} s");

            // the spots, found once on the 0.5 m grid (same world positions in every option)
            yield return Switch(GroundOption.A);
            var g0 = rig.Fine.Data;
            var P = Find(g0, 3f, 0f, 5f); var S = P.HasValue ? Find(g0, 2.5f, 9f, 16f, P, 14f) : null;
            if (!P.HasValue || !S.HasValue) { Fail("test spots not found"); yield break; }
            var p = P.Value; var sp = S.Value; var p2 = p + new Vector2(0f, 4f); var rp = p + new Vector2(-4f, 1f);
            Log($"spots: hole {p} (slope {g0.Slope(p.x, p.y):0} deg, snow {g0.SnowDepth(p.x, p.y):0.00} m), floor {sp} (slope {g0.Slope(sp.x, sp.y):0} deg), swings {p2}, ramp {rp}");
            float yP = g0.GroundHeight(p.x, p.y), yS = g0.GroundHeight(sp.x, sp.y), g0Slope = g0.Slope(sp.x, sp.y);
            var dirS = new Vector2(g0.SurfaceNormal(sp.x, sp.y).x, g0.SurfaceNormal(sp.x, sp.y).z).normalized; // downhill
            var sideS = new Vector2(-dirS.y, dirS.x);
            var cams = new Dictionary<string, (Vector3 at, Vector3 look)>
            {
                ["hole_side"] = (new Vector3(p.x + 2.4f, yP + 0.55f, p.y), new Vector3(p.x, yP - 0.25f, p.y)),
                ["hole_eye"] = (new Vector3(p.x, yP + 1.6f, p.y - 2.0f), new Vector3(p.x, yP - 0.2f, p.y)),
                ["floor_side"] = (new Vector3(sp.x + sideS.x * 3.6f, yS + 0.9f, sp.y + sideS.y * 3.6f), new Vector3(sp.x, yS - 0.1f, sp.y)),
                ["floor_eye"] = (new Vector3(sp.x + dirS.x * 2.6f, yS + 1.3f, sp.y + dirS.y * 2.6f), new Vector3(sp.x, yS - 0.2f, sp.y)),
            };
            var bodyPark = new Vector3(p.x - 25f, 0f, p.y - 20f);

            foreach (var o in new[] { GroundOption.A, GroundOption.B, GroundOption.C })
            {
                yield return Switch(o); v = V;
                var g = rig.Fine.Data; v.Player.Place(new Vector3(bodyPark.x, 0f, bodyPark.z), 45f);
                int chunkTris; long chunkBytes = ChunkBytes(v, out chunkTris);
                float area = g.SizeX * g.SizeZ;
                long dataBytes = (long)g.Nx * g.Nz * 17;
                Log($"{o}: grid {g.Cell} m ({g.Nx}x{g.Nz} points), fine {rig.Fine.Fine:0.000} m; land meshes {chunkTris} tris; per km2: grid data {dataBytes / area * 1e6 / 1048576f:0.0} MB, land meshes {chunkBytes / area * 1e6 / 1048576f:0.0} MB (+ colliders about the same again); generate+mesh {v.GenerateMs + v.MeshMs:0} ms");

                // 1. the hole: one pick swing, set to 0.4 m deep, on bare frozen soil
                Bare(rig, p, 2.2f); Bare(rig, p2, 2.5f);
                var hp = rig.StrikeOp(new DigOp { Tool = Dig2Tool.Pick, At = p, Throw = Vector2.right, Depth = -1f });
                Profile(rig, p, out float hd1, out float hw1);
                Log($"{o} one ordinary pick swing on bare soil: {hd1:0.00} m deep, {hw1:0.00} m wide at 5 cm, {hp.SoilGained:0.000} m3; strike frame {rig.LastStrikeMs:0.0} ms (rules+slump {rig.LastRulesMs:0.0}, land {rig.LastChunkMs:0.0} for {rig.LastChunksRebuilt} chunks, fine {rig.LastFineMs:0.0}), {rig.LastTris} tris rebuilt");
                // the 0.4 m hole: swing at the same spot until the centre is 0.4 m deep
                int holeSwings = 1; float hd = hd1, hw = hw1;
                while (hd < 0.4f && holeSwings < 15) { rig.StrikeOp(new DigOp { Tool = Dig2Tool.Pick, At = p, Throw = Vector2.right, Depth = -1f }); holeSwings++; Profile(rig, p, out hd, out hw); }
                float steep = Dig2Rules.SteepestDeg(rig.Fine.GroundField, p, 1.2f);
                Log($"{o} hole: {holeSwings} swings at one spot -> {hd:0.00} m deep, {hw:0.00} m wide at 5 cm, {rig.Soil:0.000} m3 dug, steepest wall {steep:0} deg");
                // 2. ordinary pick swings (worst frame)
                float worst = 0f; int worstTris = 0; float soil0 = rig.Soil;
                foreach (var d in new[] { new Vector2(0f, 0f), new Vector2(0.6f, 0f), new Vector2(-0.6f, 0.3f), new Vector2(0.2f, 0.7f), new Vector2(0f, 0f), new Vector2(-0.3f, -0.5f) })
                {
                    rig.StrikeOp(new DigOp { Tool = Dig2Tool.Pick, At = p2 + d, Throw = Vector2.right, Depth = -1f });
                    if (rig.LastStrikeMs > worst) { worst = rig.LastStrikeMs; worstTris = rig.LastTris; }
                    yield return null;
                }
                Profile(rig, p2, out float d6, out float w6);
                Log($"{o} 6 pick swings: {rig.Soil - soil0:0.000} m3 dug, centre {d6:0.00} m deep, {w6:0.00} m wide; worst strike frame {worst:0.0} ms ({worstTris} tris rebuilt)");
                foreach (var k in new[] { "hole_side", "hole_eye" }) Shot($"{o}_{k}", cams[k].at, cams[k].look);

                // 3. a 2 m wide flat floor on the slope (level, brush 2 m), with soil in the bag
                Bare(rig, sp, 2.6f); rig.Soil += 3f; rig.ShapeRadius = 1.0f; rig.LevelSet = true; rig.LevelTarget = yS;
                var ringPts = new[] { Vector2.zero, new Vector2(0.5f, 0f), new Vector2(0.35f, 0.35f), new Vector2(0f, 0.5f), new Vector2(-0.35f, 0.35f), new Vector2(-0.5f, 0f), new Vector2(-0.35f, -0.35f), new Vector2(0f, -0.5f), new Vector2(0.35f, -0.35f) };
                float worstL = 0f; int nL = 0;
                for (int pass = 0; pass < 6; pass++) foreach (var d in ringPts)
                {
                    rig.StrikeOp(new DigOp { Tool = Dig2Tool.Level, At = sp + d, Throw = sideS, Radius = 1.0f, Target = yS, Depth = -1f }); nL++;
                    worstL = Mathf.Max(worstL, rig.LastStrikeMs);
                }
                float off = 0f, offIn = 0f;
                for (float dz = -1f; dz <= 1f; dz += 0.05f) for (float dx = -1f; dx <= 1f; dx += 0.05f)
                {
                    float r = Mathf.Sqrt(dx * dx + dz * dz); if (r > 1f) continue;
                    float e = Mathf.Abs(rig.Fine.GroundHeight(sp.x + dx, sp.y + dz) - yS);
                    off = Mathf.Max(off, e); if (r <= 0.8f) offIn = Mathf.Max(offIn, e);
                }
                Log($"{o} floor on the {g0Slope:0} deg slope, {nL} level swings: ground off the target by at most {offIn:0.000} m within 0.8 m and {off:0.000} m within 1.0 m; worst strike frame {worstL:0.0} ms");
                foreach (var k in new[] { "floor_side", "floor_eye" }) Shot($"{o}_{k}", cams[k].at, cams[k].look);

                // 4. a ramp: raise 3 heaps in a row (soil from the bag), then walk over it
                Bare(rig, rp, 2.5f);
                for (int n = 0; n < 6; n++) foreach (var d in new[] { new Vector2(0f, -0.8f), new Vector2(0f, 0f), new Vector2(0f, 0.8f) })
                    if (n < 2 + (int)(d.y * 2.5f + 2f)) rig.StrikeOp(new DigOp { Tool = Dig2Tool.Raise, At = rp + d, Radius = 0.8f, Throw = Vector2.right, Depth = -1f });
                float top = 0f; for (float dz = -1.5f; dz <= 1.5f; dz += 0.1f) top = Mathf.Max(top, rig.Fine.GroundHeight(rp.x, rp.y + dz) - MadeGround(rig, rp.x, rp.y + dz));
                var start = new Vector3(rp.x, 0f, rp.y - 3f); v.Player.Place(start, 0f); yield return Wait(3);
                float peak = float.MinValue, maxSink = 0f; v.Player.Yaw = 0f;
                float tEnd = Time.time + 3.2f; while (Time.time < tEnd) { v.Player.Move = Vector2.up; v.Player.Yaw = 0f; var q = v.Player.transform.position; peak = Mathf.Max(peak, q.y - MadeGround(rig, q.x, q.z)); maxSink = Mathf.Max(maxSink, rig.Fine.SurfaceHeight(q.x, q.z) - q.y); yield return null; }
                v.Player.Move = Vector2.zero; var end = v.Player.transform.position;
                Log($"{o} ramp: top {top:0.00} m over the made ground; walker went {end.z - start.z:0.0} m in 3.2 s, highest {peak:0.00} m over the made ground, feet at most {maxSink:0.00} m under the drawn surface");

                // 5. walk out of the hole
                v.Player.Place(new Vector3(p.x, 0f, p.y), 0f); yield return Wait(5);
                float y0 = v.Player.transform.position.y, under = rig.Fine.SurfaceHeight(p.x, p.y) - y0; bool mantled = false;
                tEnd = Time.time + 3f; while (Time.time < tEnd || rig.Mantling) { if (rig.Mantling) mantled = true; v.Player.Move = Vector2.up; v.Player.Yaw = 0f; yield return null; }
                v.Player.Move = Vector2.zero; var outP = v.Player.transform.position;
                Log($"{o} walker in the hole: stood {-under:+0.00;-0.00} m from the drawn floor, walked out {Vector2.Distance(new Vector2(outP.x, outP.z), p):0.0} m, rose {outP.y - y0:0.00} m, climbed over a lip {mantled}");

                // 5b. DIG2-MANTLE: a real wall still climbs. A 0.6 m block with sheer sides (written straight into the fine ground: a dug
                // wall slumps to a walkable slope), walked into head on: the walker must climb over its lip, not stand stuck
                if (!rig.Fine.OnGrid && rig.Fine.OwnsGround)
                {
                    var wc = p + new Vector2(-6f, 0f); float fs = rig.Fine.Data.Cell / rig.Fine.Div;
                    float wTop = rig.Fine.SurfaceHeight(wc.x, wc.y - 1.6f) + 0.6f; // 0.6 m over the snow the walker stands on
                    int wi0 = Mathf.RoundToInt((wc.x - 1f - rig.Fine.Data.Origin.x) / fs), wj0 = Mathf.RoundToInt((wc.y - rig.Fine.Data.Origin.y) / fs);
                    for (int fj = wj0; fj <= wj0 + Mathf.RoundToInt(2f / fs); fj++) for (int fi = wi0; fi <= wi0 + Mathf.RoundToInt(2f / fs); fi++) rig.Fine.AddG(fi, fj, wTop - rig.Fine.SurfaceF(fi, fj));
                    float gBefore = rig.Fine.GroundHeight(wc.x, wc.y + 1f); rig.Fine.Commit(); float gAfter = rig.Fine.GroundHeight(wc.x, wc.y + 1f); yield return Wait(5);
                    Log($"{o} wall block: fine step {fs:0.00} m, ground at its centre {gBefore:0.00} -> {gAfter:0.00} -> {rig.Fine.GroundHeight(wc.x, wc.y + 1f):0.00} after 5 frames, outside {rig.Fine.GroundHeight(wc.x, wc.y - 1f):0.00}");
                    var wFrom = new Vector3(wc.x, 0f, wc.y - 1.6f); v.Player.Place(wFrom, 0f); yield return Wait(5);
                    float wy0 = v.Player.transform.position.y; bool wallMantled = false; float wPeak = -9f, wPeakZ = 0f, wStuck = 0f;
                    tEnd = Time.time + 3f; while (Time.time < tEnd || rig.Mantling) { if (rig.Mantling) wallMantled = true; v.Player.Move = Vector2.up; v.Player.Yaw = 0f; var wq = v.Player.transform.position; if (wq.y - wy0 > wPeak) { wPeak = wq.y - wy0; wPeakZ = wq.z - wc.y; } if (wq.z < wc.y + 0.2f) wStuck = wq.z - wc.y; yield return null; }
                    v.Player.Move = Vector2.zero; var wEnd = v.Player.transform.position;
                    Log($"{o} walker at a 0.6 m sheer wall: climbed over its lip {wallMantled}, rose {wEnd.y - wy0:0.00} m, stopped {wc.y - wEnd.z:0.00} m before the face, wall top {v.Player.SupportHeight(wc.x, wc.y + 0.5f) - wy0:0.00} m, wanted {v.Player.FlatVelocity.z:0.00} m/s, rules {(v.Player.Rules != null)}, peak {wPeak:0.00} m at {wPeakZ:0.00} m past the face, last z before the face {wStuck:0.00}");
                    if (!wallMantled) { Fail($"{o}: the walker did not climb a 0.6 m sheer wall"); yield break; }
                }

                // 6. fine snow on edited ground: shovel a trench that crosses the swing pit and the ramp's foot; then check the colliders
                var tq = p + new Vector2(5f, 0f); float snow0 = rig.SnowMoved, soilT = rig.Soil;
                for (int n = 0; n < 3; n++) rig.StrikeOp(new DigOp { Tool = Dig2Tool.Pick, At = tq + new Vector2(0.5f * n, 0f), Throw = Vector2.right, Depth = -1f });
                float pickSoil = rig.Soil - soilT, pickSnow = rig.SnowMoved - snow0;
                var lineA = tq + new Vector2(-2f, 0.3f); float snow1 = rig.SnowMoved;
                for (int n = 0; n < 16; n++) rig.StrikeOp(new DigOp { Tool = Dig2Tool.Shovel, At = lineA + new Vector2(n * 0.3f, 0f), Throw = Vector2.up, Depth = -1f });
                float trenchSnow = rig.SnowMoved - snow1, trenchDepth = rig.Fine.SnowDepth(tq.x - 1.5f, tq.y + 0.3f);
                int pk = 0, smp = 0; float pw = 0f, mo = 0f, fo = 0f;
                foreach (var (cc, rr) in new[] { (tq, 2.5f), (p, 1.5f), (p2, 2.5f), (sp, 1.5f), (rp, 1.8f) })
                { pk += Pokes(rig, cc, rr, out float w1, out int s1, out float m1, out float f1); smp += s1; pw = Mathf.Max(pw, w1); mo = Mathf.Max(mo, m1); fo = Mathf.Max(fo, f1); }
                Log($"{o} through the snow (0.4 m) at a fresh spot: 3 pick swings took {pickSoil:0.000} m3 of ground and threw {pickSnow:0.00} m3 of snow; then 16 shovel scoops across them moved {trenchSnow:0.00} m3 (snow left in the trench {trenchDepth:0.00} m)");
                Log($"{o} colliders: land poking above the fine surface at {pk} of {smp} samples (worst {pw:0.000} m); the drawn surface off the height query the Walker and camera read: land mesh up to {mo:0.000} m, fine tiles up to {fo:0.000} m");
                int ft = rig.FineMesh.TotalTris(); long fb = rig.FineMesh.MeshBytes();
                Log($"{o} after all: fine layer {rig.Fine.Points} points, {rig.FineMesh.Tiles} tiles, {ft} tris, {fb / 1024f:0} KB meshes; land edits {g.Edits.Count}; ops {rig.Ops.Count}; worst strike {rig.WorstStrikeMs:0.0} ms");
                Shot($"{o}_overview", new Vector3(p.x + 4.5f, yP + 4.5f, p.y - 5.5f), new Vector3(p.x - 0.5f, yP, p.y + 2f));

                // 7. the same work done again from the op log (what a switch does)
                yield return Switch(o, true);
                Log($"{o} replay of {rig.Ops.Count} ops on a fresh grid: {rig.ReplayMs:0} ms");

                // 8. save size for 200 edits: 200 pick swings through the snow on a 1.4 m grid
                yield return Switch(o);
                var basePt = p + new Vector2(-9f, 6f); float worst200 = 0f;
                for (int n = 0; n < 200; n++) { rig.StrikeOp(new DigOp { Tool = Dig2Tool.Pick, At = basePt + new Vector2((n % 14) * 1.4f, (n / 14) * 1.4f), Throw = Vector2.right, Depth = -1f }); worst200 = Mathf.Max(worst200, rig.LastStrikeMs); if (n % 20 == 0) yield return null; }
                SaveSize(rig, out int gRaw, out int gGz, out int raw, out int gz, out int gN, out int sN, out int opsRaw);
                // and 200 on bare ground (snow cleared first; only the ground part counts here)
                yield return Switch(o); var bareC = p + new Vector2(0f, 30f); Bare(rig, bareC, 11f); float worstBare = 0f;
                for (int n = 0; n < 200; n++) { rig.StrikeOp(new DigOp { Tool = Dig2Tool.Pick, At = bareC + new Vector2(-9.1f + (n % 14) * 1.4f, -9.1f + (n / 14) * 1.4f), Throw = Vector2.right, Depth = -1f }); worstBare = Mathf.Max(worstBare, rig.LastStrikeMs); if (n % 20 == 0) yield return null; }
                SaveSize(rig, out int bRaw, out int bGz, out _, out _, out int bN, out _, out _);
                Log($"{o} save for 200 pick swings on bare ground: ground {bRaw / 1024f:0.0} KB raw / {bGz / 1024f:0.0} KB gzip ({bN} points, {rig.Soil:0.0} m3 dug); worst strike {worstBare:0.0} ms");
                Log($"{o} save for 200 pick swings through the snow: ground {gRaw / 1024f:0.0} KB raw / {gGz / 1024f:0.0} KB gzip ({gN} points); with the snow {raw / 1024f:0.0} KB / {gz / 1024f:0.0} KB ({sN} fine snow points); as an op log {opsRaw / 1024f:0.0} KB; worst strike {worst200:0.0} ms");
            }

            // the video: C, shovel then pick, then the same work on A and B
            if (video) yield return Video(p, yP);

            // Play twice: a fresh valley, nothing dug
            Log($"first Play totals: strikes {rig.Strikes}");
            replay = true; EditorApplication.isPlaying = false;
            yield return null;
            yield return Wait(60);
            rig = R; give = Time.realtimeSinceStartup + 60f; while ((!rig || !rig.Ready) && Time.realtimeSinceStartup < give) { yield return null; rig = R; }
            Log($"second Play: option {rig.Option}, soil {rig.Soil:0.00}, ops {rig.Ops.Count}, land edits {V.Ground.Edits.Count}, fine points {rig.Fine.Points}, valley hash {Hash(V)}");
            if (rig.Soil != 0f || rig.Ops.Count != 0 || V.Ground.Edits.Count != 0 || rig.Fine.Points != 0) { Fail("Play twice did not start clean"); yield break; }
            Done(errors > 0 ? 1 : 0);
        }

        // ---------------- video ----------------
        static IEnumerator Video(Vector2 p, float yP)
        {
            var v = V; var rig = R;
            yield return Switch(GroundOption.C);
            var spot = p + new Vector2(0f, 9f); float y = rig.Fine.GroundHeight(spot.x, spot.y);
            var grab = new GameObject("Grabber").AddComponent<Anim.FrameGrabber>(); grab.Cam = v.Camera.Cam;
            var captions = new List<string>();
            v.Player.Place(new Vector3(spot.x - 1.5f, 0f, spot.y - 1.9f), 15f); v.Camera.ResetView(10f); v.Camera.Pitch = 30f;
            Time.captureFramerate = 30; grab.Begin(Frames);
            void Cap(string t) => captions.Add($"{grab.Count}\t{t}");
            rig.HasAimOverride = true;
            IEnumerator Hold(Dig2Tool t, Vector2 at, int n)
            {
                rig.SelectTool(t); int target = rig.Strikes + n; rig.Hold = true; float stop = Time.time + n * 2f + 1f;
                while (rig.Strikes < target && Time.time < stop) { rig.AimOverride = new Vector3(at.x, rig.Fine.SurfaceHeight(at.x, at.y), at.y); yield return null; }
                rig.Hold = false; float t2 = Time.time + 0.4f; while (Time.time < t2) yield return null;
            }
            Cap("C: 0.5 m land + 0.125 m fine layer.  1 SHOVEL: fast scoops, the snow goes to a heap on the right");
            for (int n = 0; n < 5; n++) yield return Hold(Dig2Tool.Shovel, spot + new Vector2(-0.3f + 0.15f * n, 0.2f * (n % 2)), 2);
            Cap("2 PICK: a slow heavy swing (1.4 s), hit-stop, a round chunk ~1 m wide, ~0.3 m deep");
            yield return Hold(Dig2Tool.Pick, spot, 2);
            yield return Hold(Dig2Tool.Pick, spot + new Vector2(0.5f, 0.3f), 2);
            Cap("pick into the snow next to it: the snow eats part of the swing and is thrown aside");
            yield return Hold(Dig2Tool.Pick, spot + new Vector2(-1.4f, 0.6f), 2);
            float tw = Time.time + 1.2f; while (Time.time < tw) yield return null;
            foreach (var o in new[] { GroundOption.A, GroundOption.B, GroundOption.C })
            {
                grab.End(); yield return Switch(o, true); v.Player.Place(new Vector3(spot.x - 1.5f, 0f, spot.y - 1.9f), 15f); v.Camera.Yaw = 10f; v.Camera.Pitch = 34f; grab.Recording = true;
                Cap($"the same work on {Dig2Rig.OptionName(o)}");
                tw = Time.time + 2.5f; while (Time.time < tw) yield return null;
            }
            grab.End(); rig.HasAimOverride = false; Time.captureFramerate = 0;
            File.WriteAllLines(Frames + "captions.txt", captions);
            Log($"video: {grab.Count} frames at 30 fps to {Frames}");
            Object.Destroy(grab.gameObject);
        }
    }
}
