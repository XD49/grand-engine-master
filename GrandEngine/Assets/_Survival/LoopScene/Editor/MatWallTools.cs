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
    // MAT-WALL-1 and 2 (director 12-23: "trying it on one real wall", then "not too contrast by day, check the scale, the column its own
    // texture"): Art's plate on the real build wall (GridWall, its own stretched cubes) in the real world scene, in Play only: nothing is
    // saved into the scene and the default wall is untouched. Shader GE/Survival/WallPlate maps it in world metres; panels and posts wear
    // their own material (GridBuild.WallPanelMat / WallPostMat). Make = the materials; RunAndQuit = the stills in reports/art/mat-wall-2/.
    public static class MatWallTools
    {
        const string Dir = "Assets/_Survival/Loop/Grid/MatTrial/"; public const float TileM = 1.6f;
        static readonly string[] States = { "Dry", "Frosted" };
        static string Out => Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/art/mat-wall-2/stills/"));

        [MenuItem("Survival/Loop/Make the trial wall materials (MAT-WALL-2)")]
        public static void Make()
        {
            Import("Wall_macro", false, false, false);
            foreach (var s in States) foreach (var kind in new[] { "Plate", "Post" })
            {
                Import($"{kind}_{s}_colour", true, false); Import($"{kind}_{s}_normal", false, true); Import($"{kind}_{s}_mask", false, false);
                var path = $"{Dir}{(kind == "Plate" ? "WallPanel" : "WallPost")}_{s}.mat"; var m = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (!m) { m = new Material(Shader.Find("GE/Survival/WallPlate")); AssetDatabase.CreateAsset(m, path); }
                m.SetTexture("_Colour", Tex($"{kind}_{s}_colour")); m.SetTexture("_Bump", Tex($"{kind}_{s}_normal")); m.SetTexture("_Mask", Tex($"{kind}_{s}_mask")); m.SetTexture("_Macro", Tex("Wall_macro"));
                m.SetFloat("_Snow", s == "Frosted" ? 1f : 0f); m.SetFloat("_DayAir", 0.7f); m.SetColor("_Tint", Color.white); m.SetFloat("_Post", kind == "Post" ? 1f : 0f); m.SetFloat("_MacroK", kind == "Post" ? 0f : 1f); // the wall rule is the plate's only
                EditorUtility.SetDirty(m);
            }
            AssetDatabase.SaveAssets();
        }
        static Texture2D Tex(string n) => AssetDatabase.LoadAssetAtPath<Texture2D>(Dir + n + ".png");
        static void Import(string n, bool colour, bool normal, bool alpha = true)
        {   // as our 128 px props (BenchA_atlas): bilinear, mips, aniso 1, normal compression; the normal is OpenGL (+Y up), which is Unity's own
            var ti = (TextureImporter)AssetImporter.GetAtPath(Dir + n + ".png");
            ti.textureType = normal ? TextureImporterType.NormalMap : TextureImporterType.Default; ti.sRGBTexture = colour;
            ti.alphaSource = colour || normal || !alpha ? TextureImporterAlphaSource.None : TextureImporterAlphaSource.FromInput; ti.alphaIsTransparency = false;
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
            yield return Seconds(4f); if (ShaderUtil.ShaderHasError(Shader.Find("GE/Survival/WallPlate"))) Log("NOT: the shader has errors");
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
            float spread0 = grid.flatSpreadM; grid.flatSpreadM = 0.7f; grid.WallPanelMat = AssetDatabase.LoadAssetAtPath<Material>(Dir + "WallPanel_Dry.mat"); grid.WallPostMat = AssetDatabase.LoadAssetAtPath<Material>(Dir + "WallPost_Dry.mat"); var slab = grid.SetSlab(at, yaw, grid.bigSlabR); // in this Play only: the ground here may be a little less flat than a builder would accept
            var rot = Quaternion.Euler(0f, yaw, 0f); Vector3 L(float a, float up, float b) { var p = at + rot * new Vector3(a, 0f, b); p.y = at.y + up; return p; } Vector3 OnG(float a, float b, float up) { var p = L(a, 0f, b); p.y = G(p) + up; return p; }
            var walls = new List<GridWall>(); for (int lv = 0; lv < Levels; lv++) for (int i = -Half; i <= Half; i++) { var k = new Vector2Int(i, Row); if (grid.PieceOk(slab, k, lv, out var why)) walls.Add(grid.SetWall(slab, k, lv)); else Log($"NOT: piece {i},{lv}: {why}"); }
            yield return Frames(5); float baseY = walls[0].transform.position.y; Log($"the wall: {walls.Count} pieces, base heights {string.Join(" ", walls.Where(w => w.Level == 0).Select(w => (w.transform.position.y - at.y).ToString("0.00")))}");

            // the wall's own parts, as built: stretched cubes, the posts and the panels each with their slot
            var parts = walls.SelectMany(w => w.GetComponentsInChildren<MeshRenderer>(false)).ToList(); var post = parts.Select(p => p.name == "pole").ToList();
            Log($"parts: {parts.Count(p => p.name == "pole")} posts wearing {string.Join(",", parts.Where(p => p.name == "pole").Select(p => p.sharedMaterial.name).Distinct())}; {post.Count(b => !b)} panels wearing {string.Join(",", parts.Where(p => p.name != "pole").Select(p => p.sharedMaterial.name).Distinct())}; meshes {string.Join(",", parts.Select(p => p.GetComponent<MeshFilter>().sharedMesh.name).Distinct())}; scales {string.Join(" ", parts.Select(p => p.transform.lossyScale.ToString("0.00")).Distinct())}");
            var foot = L(0f, 0f, Row); foot.y = baseY; var temp = new List<Material>();
            Material New(string from2, System.Action<Material> f) { var m = new Material(AssetDatabase.LoadAssetAtPath<Material>(Dir + from2 + ".mat")); m.SetVector("_Origin", foot); f?.Invoke(m); temp.Add(m); return m; }
            (Material, Material) Pair(string s, System.Action<Material> f = null) => (New("WallPanel_" + s, f), New("WallPost_" + s, f));
            Material Lit(Color c, float gloss) { var m = new Material(Shader.Find("Universal Render Pipeline/Lit")); m.SetColor("_BaseColor", c); m.SetFloat("_Smoothness", gloss); return m; }
            var wood = Lit(new Color(0.55f, 0.42f, 0.26f), 0.1f); var grey = Lit(new Color(0.46f, 0.46f, 0.46f), 0.1f); // the wall as shipped (GridBuild.Make); a plain grey, 18 % (mid) grey, no metal
            void Plain(Material m) { foreach (var x in new[] { "_Colour", "_Bump", "_Mask", "_Macro" }) m.SetTexture(x, null); m.SetFloat("_MacroK", 0f); m.SetColor("_Tint", new Color(0.46f, 0.46f, 0.46f)); }
            var mats = new Dictionary<string, (Material panel, Material post)> { ["now"] = (wood, wood), ["dry"] = Pair("Dry"), ["frosted"] = Pair("Frosted"),
                ["x_dry_noair"] = Pair("Dry", m => m.SetFloat("_DayAir", 0f)), ["x_grey"] = (grey, grey), ["x_grey_air"] = Pair("Dry", Plain), ["x_snow50"] = Pair("Frosted", m => m.SetFloat("_Snow", 0.5f)) };
            void Wear(string s) { for (int i = 0; i < parts.Count; i++) parts[i].sharedMaterial = post[i] ? mats[s].post : mats[s].panel; }
            long bytes = 0; foreach (var x in AssetDatabase.FindAssets("t:Texture2D", new[] { Dir.TrimEnd('/') }).Select(q => AssetDatabase.LoadAssetAtPath<Texture2D>(AssetDatabase.GUIDToAssetPath(q)))) { long b = UnityEngine.Experimental.Rendering.GraphicsFormatUtility.ComputeMipChainSize(x.width, x.height, x.graphicsFormat, x.mipmapCount); bytes += b; Log($"texture {x.name}: {x.width} {x.format} {b / 1024f:0.0} KB"); }
            Log($"textures in all {bytes / 1024f:0} KB");

            // he stands beside the wall, 0.8 m off its face
            pl.Place(OnG(-1.7f, Row - 1.0f, 0.1f), yaw + 25f); yield return Seconds(2f);
            var cam = v.Camera.GetComponent<Camera>(); float face = Row - GridWall.Arm * 0.5f; Log($"camera fov {cam.fieldOfView}, player {pl.transform.position - at}");
            var views = new (string n, Vector3 at, Vector3 look)[] { ("top", OnG(2.2f, face - 1.6f, 0f), L(-0.5f, 0f, Row)), ("3m", OnG(0f, face - 3f, 1.7f), L(0f, 0f, face)), ("15m", OnG(0f, face - 15f, 1.7f), L(0f, 0f, face)) };
            for (int i = 0; i < views.Length; i++) views[i].look.y = baseY + (i == 0 ? 1.9f : 1.0f); views[0].at.y = baseY + 3.0f; // the first: from above, the tops
            float dayS = DayClock.DayS(o.Clock.S), nightS = DayClock.NightS(o.Clock.S);

            IEnumerator Set(string light, bool all = false)
            {   // the camera at each view, the world stopped while the three materials are changed: the same fire and flakes in all three
                for (int i = 0; i < views.Length; i++)
                {
                    v.Camera.enabled = false; cam.transform.position = views[i].at; cam.transform.LookAt(views[i].look); yield return Seconds(1.5f);
                    cam.transform.position = views[i].at; cam.transform.LookAt(views[i].look); Time.timeScale = 0f; yield return Frames(3);
                    foreach (var m in mats.Keys) if (all || !m.StartsWith("x_")) { Wear(m); yield return Frames(2); Still(cam, $"{light}_{views[i].n}_{m}"); }
                    Time.timeScale = 1f; v.Camera.enabled = true;
                    Log($"{light} {views[i].n}: clock light {o.Clock.Light:0.00}, weather {o.Snow.Weather.Kind}, fog {RenderSettings.fogStartDistance:0}-{RenderSettings.fogEndDistance:0} m, sun {(RenderSettings.sun ? RenderSettings.sun.intensity : 0f):0.00}, fire {Kw():0.0} kW");
                }
                // the game's own camera behind him, as he plays it, him facing the wall
                pl.Place(OnG(0.4f, Row - 2.2f, 0.1f), yaw); v.Camera.Yaw = yaw; v.Camera.Pitch = 6f; yield return Seconds(1.5f); Time.timeScale = 0f; yield return Frames(3);
                foreach (var m in mats.Keys) if (all || !m.StartsWith("x_")) { Wear(m); yield return Frames(2); Still(cam, $"{light}_play_{m}"); }
                Time.timeScale = 1f; pl.Place(OnG(-1.7f, Row - 1.0f, 0.1f), yaw + 25f); yield return Seconds(0.5f);
            }
            IEnumerator Why()
            {   // what makes the wall dark by day: the plain grey and the plate with the film curve off, and with twice the sky light
                v.Camera.enabled = false; cam.transform.position = views[1].at; cam.transform.LookAt(views[1].look); yield return Seconds(1f); Time.timeScale = 0f; yield return Frames(3);
                UnityEngine.Rendering.Universal.Tonemapping tone = null; foreach (var vo in Object.FindObjectsByType<UnityEngine.Rendering.Volume>(FindObjectsSortMode.None)) if (vo.sharedProfile) { if (vo.sharedProfile.TryGet(out UnityEngine.Rendering.Universal.Tonemapping tm)) { tone = tm; Log($"film curve {tm.mode.value} on {vo.name}"); } if (vo.sharedProfile.TryGet(out UnityEngine.Rendering.Universal.ColorAdjustments ca)) Log($"grade on {vo.name} (weight {vo.weight:0.00}): exposure {ca.postExposure.value:0.00}, contrast {ca.contrast.value:0}, filter {ca.colorFilter.value}"); }
                foreach (var m in new[] { "x_grey", "x_dry_noair" })
                {
                    Wear(m); if (tone) { var was = tone.mode.value; tone.mode.value = UnityEngine.Rendering.Universal.TonemappingMode.None; yield return Frames(2); tone.mode.value = UnityEngine.Rendering.Universal.TonemappingMode.None; Still(cam, "why_nocurve_" + m); tone.mode.value = was; }
                    yield return Frames(2); var amb = RenderSettings.ambientLight; RenderSettings.ambientLight = amb * 2f; Still(cam, "why_sky2_" + m); RenderSettings.ambientLight = amb; yield return Frames(2);
                }
                Time.timeScale = 1f; v.Camera.enabled = true;
            }
            IEnumerator Scale()
            {   // a 1 m ruler standing at the wall and one lying on it (10 cm bands), him upright beside it
                var bar = new GameObject("ruler").transform; var bk = Lit(new Color(0.05f, 0.05f, 0.05f), 0f); var yl = Lit(new Color(1f, 0.8f, 0.1f), 0f);
                for (int i = 0; i < 20; i++)
                {
                    var c = GameObject.CreatePrimitive(PrimitiveType.Cube); Object.Destroy(c.GetComponent<Collider>()); c.transform.SetParent(bar); c.GetComponent<MeshRenderer>().sharedMaterial = i % 2 == 0 ? yl : bk; float a = i % 10 * 0.1f + 0.05f;
                    var p = i < 10 ? L(0.1f, 0f, face - 0.03f) : L(0.1f + a, 0f, face - 0.03f); p.y = baseY + (i < 10 ? a : 1.03f); c.transform.SetPositionAndRotation(p, rot); c.transform.localScale = i < 10 ? new Vector3(0.05f, 0.1f, 0.03f) : new Vector3(0.1f, 0.05f, 0.03f);
                }
                pl.Place(OnG(-0.7f, face - 0.5f, 0.1f), yaw + 180f); yield return Seconds(2.5f);
                float lo = 1e9f, hi = -1e9f; foreach (var sm in pl.GetComponentsInChildren<SkinnedMeshRenderer>()) if (sm.enabled) { var bk2 = new Mesh(); sm.BakeMesh(bk2, true); foreach (var q in bk2.vertices) { float y = sm.transform.TransformPoint(q).y; lo = Mathf.Min(lo, y); hi = Mathf.Max(hi, y); } Object.Destroy(bk2); }
                Log($"scale: the body drawn {hi - lo:0.00} m high, its foot {lo - baseY:0.00} m from the wall's; the wall {walls.Max(w => w.Top.y) - baseY:0.00} m high; the plate repeats every {mats["dry"].panel.GetFloat("_TileM"):0.00} m");
                v.Camera.enabled = false; var from3 = OnG(0f, face - 3.4f, 1.3f); cam.transform.position = from3; cam.transform.LookAt(new Vector3(L(0f, 0f, face).x, baseY + 1f, L(0f, 0f, face).z)); yield return Seconds(1f); Time.timeScale = 0f; yield return Frames(3);
                foreach (var m in new[] { "dry", "frosted" }) { Wear(m); yield return Frames(2); Still(cam, "scale_" + m); }
                Time.timeScale = 1f; v.Camera.enabled = true; Object.Destroy(bar.gameObject); pl.Place(OnG(-1.7f, Row - 1.0f, 0.1f), yaw + 25f); yield return Seconds(0.5f);
            }
            IEnumerator Cost()
            {   // frame time by turns (now, dry, frosted, eight rounds), the world stopped: at 3 m, and 1 m off so the wall fills the picture
                int vs = QualitySettings.vSyncCount; QualitySettings.vSyncCount = 0; Application.targetFrameRate = -1; v.Camera.enabled = false; var ft = new FrameTiming[1];
                foreach (float dist in new[] { 3f, 1f })
                {
                    cam.transform.position = OnG(0f, face - dist, 1.2f); cam.transform.LookAt(new Vector3(L(0f, 0f, face).x, baseY + 1f, L(0f, 0f, face).z)); yield return Seconds(1f); Time.timeScale = 0f;
                    var gpu = new Dictionary<string, List<double>>(); var cpu = new Dictionary<string, List<double>>(); var bat = new Dictionary<string, int>(); var keys = new[] { "now", "dry", "frosted" }; foreach (var m in keys) { gpu[m] = new List<double>(); cpu[m] = new List<double>(); }
                    for (int round = 0; round < 8; round++) foreach (var m in keys) { Wear(m); yield return Frames(12); for (int i = 0; i < 60; i++) { FrameTimingManager.CaptureFrameTimings(); yield return null; if (FrameTimingManager.GetLatestTimings(1, ft) > 0) { if (ft[0].gpuFrameTime > 0) gpu[m].Add(ft[0].gpuFrameTime); cpu[m].Add(ft[0].cpuFrameTime); } } bat[m] = UnityStats.setPassCalls; }
                    double Mid(List<double> a) { if (a.Count == 0) return -1; a.Sort(); return a[a.Count / 2]; }
                    foreach (var m in keys) Log($"cost at {dist:0} m, {m}: GPU {Mid(gpu[m]):0.000} ms, CPU frame {Mid(cpu[m]):0.000} ms (middle of {gpu[m].Count}/{cpu[m].Count}), set-pass {bat[m]}, screen {Screen.width}x{Screen.height}");
                    Time.timeScale = 1f;
                }
                QualitySettings.vSyncCount = vs; v.Camera.enabled = true;
            }
            Vector3 fireAt = OnG(4f, Row - 1.6f, 0f); // 4 m to the side of the wall's middle, 1.4 m out from its face
            float Kw() { float k = 0f; foreach (var gr in rig.W.Groups) if (FlatD(gr.At, fireAt) < 2f) k += gr.Kw; return k; }

            o.Clock.Set(dayS * 0.5f); hold = WeatherKind.Calm; yield return Seconds(8f); yield return Set("day", true);
            { var wx = Shader.GetGlobalVector("_GE_Wx"); var sun = RenderSettings.sun; Log($"day light: sun {(sun ? sun.intensity : 0f):0.00} {(sun ? sun.color.ToString() : "-")} from {(sun ? (-sun.transform.forward).ToString("0.00") : "-")}, ambient {RenderSettings.ambientMode} {RenderSettings.ambientLight} x{RenderSettings.ambientIntensity:0.00}, reflections {RenderSettings.defaultReflectionMode} x{RenderSettings.reflectionIntensity:0.00}, day air {wx}, bare day {Shader.GetGlobalFloat("_GE_BareDay"):0.00}"); }
            yield return Why(); yield return Scale(); yield return Cost();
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
    }
}
