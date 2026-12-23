using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Loop.Grid;
using GE.Survival.One;
using GE.Survival.Snow;
using GE.Survival.Terrain;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.LoopScene.EditorTools
{
    // MAT-WALL-1 (director 12-23: "trying it on one real wall in Unity"): Art's Material Maker plate (dry, frosted; 128 px over 1.6 m)
    // on the real build wall (GridWall) in the real world scene, in Play only: nothing is saved into the scene, the wall's own
    // material and GridWall itself are untouched. Make = the two URP Lit materials; RunAndQuit = the stills in reports/art/mat-wall-1/.
    public static class MatWallTools
    {
        const string Dir = "Assets/_Survival/Loop/Grid/MatTrial/"; public const float TileM = 1.6f;
        static readonly string[] States = { "Dry", "Frosted" };
        static string Out => Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/art/mat-wall-1/stills/"));

        [MenuItem("Survival/Loop/Make the trial plate materials (MAT-WALL-1)")]
        public static void Make()
        {
            foreach (var s in States)
            {
                Import($"Plate_{s}_colour", true, false); Import($"Plate_{s}_normal", false, true); Import($"Plate_{s}_mask", false, false);
                var path = $"{Dir}Plate_{s}.mat"; var m = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (!m) { m = new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(m, path); }
                m.SetTexture("_BaseMap", Tex($"Plate_{s}_colour")); m.SetColor("_BaseColor", Color.white);
                m.SetTexture("_BumpMap", Tex($"Plate_{s}_normal")); m.SetFloat("_BumpScale", 1f); m.EnableKeyword("_NORMALMAP");
                m.SetTexture("_MetallicGlossMap", Tex($"Plate_{s}_mask")); m.SetFloat("_Smoothness", 1f); m.EnableKeyword("_METALLICSPECGLOSSMAP"); // R metallic, A = 1 - roughness
                EditorUtility.SetDirty(m);
            }
            AssetDatabase.SaveAssets();
        }
        static Texture2D Tex(string n) => AssetDatabase.LoadAssetAtPath<Texture2D>(Dir + n + ".png");
        static void Import(string n, bool colour, bool normal)
        {   // as our 128 px props (BenchA_atlas): bilinear, mips, aniso 1, normal compression; the normal is OpenGL (+Y up), which is Unity's own
            var ti = (TextureImporter)AssetImporter.GetAtPath(Dir + n + ".png");
            ti.textureType = normal ? TextureImporterType.NormalMap : TextureImporterType.Default; ti.sRGBTexture = colour;
            ti.alphaSource = colour || normal ? TextureImporterAlphaSource.None : TextureImporterAlphaSource.FromInput; ti.alphaIsTransparency = false;
            ti.wrapMode = TextureWrapMode.Repeat; ti.filterMode = FilterMode.Bilinear; ti.anisoLevel = 1; ti.mipmapEnabled = true; ti.textureCompression = TextureImporterCompression.Compressed; ti.SaveAndReimport();
        }

        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static double t0; static bool running; static WeatherKind? hold;
        public static void RunAndQuit()
        {
            Make(); Directory.CreateDirectory(Out); EditorSceneManager.OpenScene(LoopSceneTools.ScenePath);
            running = true; jobs.Clear(); jobs.Push(Run()); t0 = EditorApplication.timeSinceStartup; EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static void Step()
        {
            if (!running) return; if (EditorApplication.timeSinceStartup - t0 > 900) { Log("NOT: timeout"); Done(1); return; }
            if (!EditorApplication.isPlaying || jobs.Count == 0) return;
            if (hold.HasValue && O && O.Snow && O.Snow.Weather.Kind != hold.Value) O.Snow.SetWeatherNow(hold.Value); // the scene's own weather takes it back otherwise
            var cb = Object.FindAnyObjectByType<ColdBody>(); if (cb) { cb.Hold = true; cb.Warmth = 100f; cb.Health = 100f; }
            try { var top = jobs.Peek(); if (top.MoveNext()) { if (top.Current is IEnumerator i) jobs.Push(i); } else jobs.Pop(); if (jobs.Count == 0) Done(0); }
            catch (System.Exception e) { Log("NOT: exception " + e); Done(1); }
        }
        static void Done(int code) { running = false; hold = null; EditorApplication.update -= Step; Time.timeScale = 1f; Log("DONE " + code); EditorApplication.Exit(code); } // nothing saved
        static void Log(string s) => Debug.Log("MATWALL " + s);
        static IEnumerator Frames(int n) { for (int i = 0; i < n; i++) yield return null; }
        static IEnumerator Seconds(float s) { float u = Time.time + s; while (Time.time < u) yield return null; }
        static OneRig O => Object.FindAnyObjectByType<OneRig>();
        static WoodFireRig W => Object.FindAnyObjectByType<WoodFireRig>();
        static float FlatD(Vector3 a, Vector3 b) { a.y = b.y = 0f; return Vector3.Distance(a, b); }

        const int Half = 3, Row = 3, Levels = 2; // 7 pieces long, 2 high, 3 cells from the slab
        static IEnumerator Run()
        {
            float t = Time.time; var T = Object.FindAnyObjectByType<TerrainOne>();
            while (T == null || !T.Ready || O == null || !O.Ready || W == null || !W.Ready || O.Valley.Player == null) { if (Time.time - t > 120f) { Log("NOT: the scene never got ready"); Done(1); yield break; } T = Object.FindAnyObjectByType<TerrainOne>(); yield return null; }
            yield return Seconds(4f);
            var o = O; var rig = W; var v = o.Valley; var pl = v.Player; o.InputOn = false; o.Clock.Paused = true;
            Log($"ready in {Time.time - t:0} s; colour space {QualitySettings.activeColorSpace}; pipeline {UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline.name}");
            var grid = rig.GetComponent<GridBuild>(); if (!grid) grid = rig.gameObject.AddComponent<GridBuild>(); yield return Frames(20);

            // the place: flat under the wall, open 17 m in front of it, no tree in the way or right behind
            var g = v.Ground; float G(Vector3 p) => g.SurfaceHeight(p.x, p.z); var trees = rig.GetComponent<WoodAxe>() ? rig.GetComponent<WoodAxe>().Trees.Select(x => x.At).ToList() : new List<Vector3>();
            var from = pl.transform.position; float best = 1e9f; Vector3 at = from; float yaw = 0f;
            for (float x = -60f; x <= 60f; x += 3f) for (float z = -60f; z <= 60f; z += 3f) for (int k = 0; k < 8; k++)
            {
                var c = from + new Vector3(x, 0f, z); var q = Quaternion.Euler(0f, k * 45f, 0f); Vector3 P(float a, float b) => c + q * new Vector3(a, 0f, b);
                if (T.Gen.WaterLevel(c.x, c.z) > g.GroundHeight(c.x, c.z) - 0.5f) continue;
                float lo = 1e9f, hi = -1e9f; for (int i = -5; i <= 5; i++) for (float b = Row - 3f; b <= Row + 1f; b += 1f) { float h = G(P(i, b)); lo = Mathf.Min(lo, h); hi = Mathf.Max(hi, h); }
                float cost = (hi - lo) * 10f; if (hi - lo > 0.6f || cost > best) continue;
                float h0 = G(P(0f, Row)); for (float b = -1f; b >= -13f; b -= 2f) { float d = G(P(0f, b)) - h0; cost += Mathf.Max(0f, Mathf.Abs(d) - 0.4f) * 3f; }
                foreach (var tr in trees) { var l = Quaternion.Inverse(q) * (tr - c); if (Mathf.Abs(l.x) < 6f && l.z > -14f && l.z < Row + 3f) cost += 5f; }
                cost += new Vector2(x, z).magnitude * 0.01f; if (cost < best) { best = cost; at = c; yaw = k * 45f; }
            }
            at.y = G(at); pl.Place(at + Vector3.up * 0.2f, yaw); yield return Seconds(2f);
            Log($"the place {at}, yaw {yaw}, {FlatD(at, from):0} m from the start, cost {best:0.00}, trees known {trees.Count}");
            float spread0 = grid.flatSpreadM; grid.flatSpreadM = 0.7f; var slab = grid.SetSlab(at, yaw, grid.bigSlabR); // in this Play only: the ground here may be a little less flat than a builder would accept
            var rot = Quaternion.Euler(0f, yaw, 0f); Vector3 L(float a, float up, float b) { var p = at + rot * new Vector3(a, 0f, b); p.y = at.y + up; return p; } Vector3 OnG(float a, float b, float up) { var p = L(a, 0f, b); p.y = G(p) + up; return p; }
            var walls = new List<GridWall>(); for (int lv = 0; lv < Levels; lv++) for (int i = -Half; i <= Half; i++) { var k = new Vector2Int(i, Row); if (grid.PieceOk(slab, k, lv, out var why)) walls.Add(grid.SetWall(slab, k, lv)); else Log($"NOT: piece {i},{lv}: {why}"); }
            yield return Frames(5); float baseY = walls[0].transform.position.y; Log($"the wall: {walls.Count} pieces, base heights {string.Join(" ", walls.Where(w => w.Level == 0).Select(w => (w.transform.position.y - at.y).ToString("0.00")))}");

            // the wall's drawn boxes: their own mesh and material kept, a box with the plate's metres on it for the trial
            var parts = walls.SelectMany(w => w.GetComponentsInChildren<MeshRenderer>(false)).ToList(); var own = parts.Select(p => p.sharedMaterial).ToList(); var ownMesh = parts.Select(p => p.GetComponent<MeshFilter>().sharedMesh).ToList();
            // two read-outs of the dry plate: its bumps off, and its shine off (what each picture adds under our light)
            var baseAt = L(0f, 0f, Row); baseAt.y = baseY; var boxes = parts.Select(p => Box(p.transform, baseAt, rot)).ToList();
            var mats = new Dictionary<string, Material> { ["now"] = null }; foreach (var s in States) mats[s.ToLowerInvariant()] = AssetDatabase.LoadAssetAtPath<Material>($"{Dir}Plate_{s}.mat");
            var flat = new Material(mats["dry"]) { name = "dry, no normal map" }; flat.SetFloat("_BumpScale", 0f); mats["x_nobumps"] = flat;
            var dull = new Material(mats["dry"]) { name = "dry, no shine" }; dull.SetFloat("_Smoothness", 0f); mats["x_noshine"] = dull;
            void Wear(string s) { for (int i = 0; i < parts.Count; i++) { parts[i].sharedMaterial = mats[s] ? mats[s] : own[i]; parts[i].GetComponent<MeshFilter>().sharedMesh = mats[s] ? boxes[i] : ownMesh[i]; } }
            foreach (var s in States) foreach (var tn in new[] { "colour", "normal", "mask" }) { var x = Tex($"Plate_{s}_{tn}"); Log($"texture {x.name}: {x.width}x{x.height} {x.format}, {x.mipmapCount} mips, {UnityEngine.Experimental.Rendering.GraphicsFormatUtility.ComputeMipChainSize(x.width, x.height, x.graphicsFormat, x.mipmapCount) / 1024f:0.0} KB"); }

            // he stands beside the wall, 0.8 m off its face
            pl.Place(OnG(-1.7f, Row - 1.0f, 0.1f), yaw + 25f); yield return Seconds(2f);
            var cam = v.Camera.GetComponent<Camera>(); float face = Row - GridWall.Arm * 0.5f; Log($"camera fov {cam.fieldOfView}, player {pl.transform.position - at}");
            var views = new (string n, Vector3 at, Vector3 look)[] { ("top", OnG(2.2f, face - 1.6f, 0f), L(-0.5f, 0f, Row)), ("3m", OnG(0f, face - 3f, 1.7f), L(0f, 0f, face)), ("15m", OnG(0f, face - 15f, 1.7f), L(0f, 0f, face)) };
            for (int i = 0; i < views.Length; i++) views[i].look.y = baseY + (i == 0 ? 1.9f : 1.0f); views[0].at.y = baseY + 3.0f; // the first: from above, the tops
            float dayS = DayClock.DayS(o.Clock.S), nightS = DayClock.NightS(o.Clock.S);

            IEnumerator Set(string light)
            {   // the camera at each view, the world stopped while the three materials are changed: the same fire and flakes in all three
                for (int i = 0; i < views.Length; i++)
                {
                    v.Camera.enabled = false; cam.transform.position = views[i].at; cam.transform.LookAt(views[i].look); yield return Seconds(1.5f);
                    cam.transform.position = views[i].at; cam.transform.LookAt(views[i].look); Time.timeScale = 0f; yield return Frames(3);
                    foreach (var m in mats.Keys) { Wear(m); yield return Frames(2); Still(cam, $"{light}_{views[i].n}_{m}"); }
                    Time.timeScale = 1f; v.Camera.enabled = true;
                    Log($"{light} {views[i].n}: clock light {o.Clock.Light:0.00}, weather {o.Snow.Weather.Kind}, fog {RenderSettings.fogStartDistance:0}-{RenderSettings.fogEndDistance:0} m, sun {(RenderSettings.sun ? RenderSettings.sun.intensity : 0f):0.00}, fire {Kw():0.0} kW");
                }
                // the game's own camera behind him, as he plays it, him facing the wall
                pl.Place(OnG(0.4f, Row - 2.2f, 0.1f), yaw); v.Camera.Yaw = yaw; v.Camera.Pitch = 6f; yield return Seconds(1.5f); Time.timeScale = 0f; yield return Frames(3);
                foreach (var m in mats.Keys) { Wear(m); yield return Frames(2); Still(cam, $"{light}_play_{m}"); }
                Time.timeScale = 1f; pl.Place(OnG(-1.7f, Row - 1.0f, 0.1f), yaw + 25f); yield return Seconds(0.5f);
            }
            Vector3 fireAt = OnG(4f, Row - 1.6f, 0f); // 4 m to the side of the wall's middle, 1.4 m out from its face
            float Kw() { float k = 0f; foreach (var gr in rig.W.Groups) if (FlatD(gr.At, fireAt) < 2f) k += gr.Kw; return k; }

            o.Clock.Set(dayS * 0.5f); hold = WeatherKind.Calm; yield return Seconds(8f); yield return Set("day");
            hold = WeatherKind.Blizzard; yield return Seconds(10f); yield return Set("blizzard");
            hold = WeatherKind.Calm; o.Clock.Set(dayS + nightS * 0.4f); yield return Seconds(8f);
            var side = rot * Vector3.right;
            for (int i = 0; i < 9; i++)
            {
                string kind = i < 3 ? "log" : i < 7 ? "stick" : "twig"; float len = i < 3 ? 0.5f : 0.7f; var dir = Quaternion.Euler(0f, i * 40f, 0f) * side; var p = fireAt + Vector3.up * (0.08f + 0.04f * i);
                var pc = rig.W.Make(kind, 0.02f, p - dir * len * 0.5f, p + dir * len * 0.5f); rig.W.Pieces.Add(pc); rig.PlaceAt(pc, p, dir, true); if (kind != "log") rig.W.Light(pc, pc.Mid, false);
            }
            t = Time.time; float peak = 0f; while (Time.time - t < 60f) { peak = Mathf.Max(peak, Kw()); if (Time.time - t > 12f && Kw() > 0.9f * peak && Kw() > 8f) break; yield return null; }
            Log($"the fire: {Kw():0.0} kW after {Time.time - t:0} s (peak {peak:0.0})"); if (Kw() < 1f) Log("NOT: the fire is not burning");
            foreach (var l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None)) if (l.isActiveAndEnabled) Log($"light {l.name} {l.type} I {l.intensity:0.00} range {l.range:0} shadows {l.shadows}, {FlatD(l.transform.position, L(0f, 0f, Row)):0.0} m from the wall's middle, {l.transform.position.y - baseY:0.0} m up");
            yield return Set("night"); grid.flatSpreadM = spread0;
        }

        static void Still(Camera cam, string name)
        {
            const int Wd = 1280, Ht = 720; var rt = RenderTexture.GetTemporary(Wd, Ht, 24); var old = cam.targetTexture; cam.targetTexture = rt; var words = Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None).Where(c => c.enabled).ToList(); foreach (var c in words) c.enabled = false; /* no words on it */ cam.Render(); foreach (var c in words) c.enabled = true; RenderTexture.active = rt;
            var tex = new Texture2D(Wd, Ht, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, Wd, Ht), 0, 0); tex.Apply();
            RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt); File.WriteAllBytes(Out + name + ".png", tex.EncodeToPNG()); Object.DestroyImmediate(tex);
        }
        // a unit box to go under the part's own scale, its UVs in metres / 1.6 from the wall's foot (the plate runs on over all the pieces)
        static Mesh Box(Transform part, Vector3 foot, Quaternion rot)
        {
            var vs = new List<Vector3>(); var ns = new List<Vector3>(); var ts = new List<Vector4>(); var uv = new List<Vector2>(); var ix = new List<int>(); var inv = Quaternion.Inverse(rot);
            foreach (var n in new[] { Vector3.right, Vector3.left, Vector3.up, Vector3.down, Vector3.forward, Vector3.back })
            {
                bool flat = n.y != 0f; var u = n.x != 0f ? Vector3.forward : Vector3.right; var w = flat ? Vector3.forward : Vector3.up; float sg = Mathf.Sign(Vector3.Dot(Vector3.Cross(n, u), w)); int b = vs.Count;
                for (int c = 0; c < 4; c++)
                {
                    var p = n * 0.5f + u * ((c & 1) - 0.5f) + w * ((c >> 1) - 0.5f); var m = inv * (part.TransformPoint(p) - foot);
                    vs.Add(p); ns.Add(n); ts.Add(new Vector4(u.x, u.y, u.z, sg)); uv.Add(new Vector2(Vector3.Dot(m, u), Vector3.Dot(m, w)) / TileM);
                }
                if (sg > 0f) ix.AddRange(new[] { b, b + 1, b + 3, b, b + 3, b + 2 }); else ix.AddRange(new[] { b, b + 3, b + 1, b, b + 2, b + 3 });
            }
            var mesh = new Mesh { name = "trial box (1.6 m tile)" }; mesh.SetVertices(vs); mesh.SetNormals(ns); mesh.SetTangents(ts); mesh.SetUVs(0, uv); mesh.SetTriangles(ix, 0); mesh.RecalculateBounds(); return mesh;
        }
    }
}
