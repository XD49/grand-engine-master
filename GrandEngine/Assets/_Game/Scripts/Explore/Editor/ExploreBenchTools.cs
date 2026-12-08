using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static GrandEngine.Explore.ExploreWorld;

namespace GrandEngine.Explore
{
    // EXP-1 tools, batch-mode friendly: build the bench scene, and capture the stills, the clip and the numbers for the note.
    public static class ExploreBenchTools
    {
        public const string ScenePath = "Assets/_Game/Scenes/Bench_Explore.unity";
        const string Stem = "../reports/playtest/2026-12-09_exp1b_";

        // EXP-2: six stills of the mood: low (the lake shore), middle (rolling ground), high (the ridge flank), two looks each,
        // the character running in the CAM-1 moving framing
        public static void Exp2()
        {
            EditorSceneManager.OpenScene(ScenePath);
            var b = Object.FindAnyObjectByType<ExploreBench>(); b.Build(); var W = b.W; int Wd = 1280, Ht = 720;
            var rt = new RenderTexture(Wd, Ht, 24); var tex = new Texture2D(Wd, Ht, TextureFormat.RGBA32, false);
            void Shot(string name)
            {
                b.cam.targetTexture = rt; b.cam.Render(); RenderTexture.active = rt; tex.ReadPixels(new Rect(0, 0, Wd, Ht), 0, 0); tex.Apply(); RenderTexture.active = null; b.cam.targetTexture = null;
                if (name != null) System.IO.File.WriteAllBytes("../reports/playtest/2026-12-09_exp2_" + name + ".png", tex.EncodeToPNG());
            }
            void At(string name, Vector3 p, float yaw)
            {
                b.Put(p); b.Yaw = yaw; b.Pitch = Knobs.Get("master_cam_pitch_deg", 12f);
                for (int i = 0; i < 45; i++) b.Tick(1f / 30f, Vector2.up, Vector2.zero, false, false, false); // 1.5 s of running: the gait and the snow settle
                Shot(name); var f = b.Walker.position; Debug.Log($"EXP2 {name}: at {f}, ground {W.Sample(f.x, f.z):0.0} m");
            }
            At(null, new Vector3(W.Lake.x, 0f, W.Lake.y - W.LakeR - 30f), 0f); // warm the shaders
            float px0 = W.PassX.Count > 0 ? W.PassX[0] : W.Size * 0.5f, rx = px0 + 120f, rz = W.RidgeZ(rx);
            At("low_a", new Vector3(W.Lake.x, 0f, W.Lake.y - W.LakeR - 30f), 0f);          // toward the frozen lake
            At("low_b", new Vector3(W.Lake.x + W.LakeR * 0.5f, 0f, W.Lake.y), 90f);        // on the ice, toward the shore
            var st = W.Spots.Find(s => s.kind == ExploreWorld.Start).p;
            At("mid_a", st + new Vector3(10f, 0f, -30f), 0f);                               // rolling ground by the start
            At("mid_b", new Vector3(px0, 0f, W.RidgeZ(px0) - W.Half - 70f), 0f);           // the ridge and its pass ahead
            Vector3 top = st; float topY = -99f; // the highest rolling ground away from the ridge wall (the wall itself is too steep to stand on)
            for (float z = 40f; z < W.Size - 40f; z += 10f) for (float x = 40f; x < W.Size - 40f; x += 10f)
            { float y = W.Sample(x, z); if (y > topY && W.RidgeDist(x, z) > W.Half * 2.5f && W.Open(new Vector2(x, z), 2f)) { topY = y; top = new Vector3(x, 0f, z); } }
            At("high_a", top + new Vector3(0f, 0f, -12f), 0f);                              // up onto the highest rolling ground
            At("high_b", top + new Vector3(0f, 0f, 4f), 180f);                              // from the top, looking back down
            Debug.Log("EXP2 stills done");
        }

        // EXP-3: six stills on the new relief: in the bowl, on the big hill's slope, and from its top down onto the lake
        public static void Exp3()
        {
            EditorSceneManager.OpenScene(ScenePath);
            var b = Object.FindAnyObjectByType<ExploreBench>(); b.Build(); var W = b.W; int Wd = 1280, Ht = 720;
            var rt = new RenderTexture(Wd, Ht, 24); var tex = new Texture2D(Wd, Ht, TextureFormat.RGBA32, false);
            void At(string name, Vector2 to, float yaw, float pitch)
            {
                var fwd = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward; // start 9 m short: 1.5 s of running ends on the spot (the gait and the snow settle)
                b.Put(new Vector3(to.x, 0f, to.y) - fwd * 9f); b.Yaw = yaw; b.Pitch = pitch;
                for (int i = 0; i < 45; i++) b.Tick(1f / 30f, Vector2.up, Vector2.zero, false, false, false);
                b.cam.targetTexture = rt; b.cam.Render(); RenderTexture.active = rt; tex.ReadPixels(new Rect(0, 0, Wd, Ht), 0, 0); tex.Apply(); RenderTexture.active = null; b.cam.targetTexture = null;
                if (name != null) System.IO.File.WriteAllBytes("../reports/playtest/2026-12-09_exp3_" + name + ".png", tex.EncodeToPNG());
                var f = b.Walker.position; Debug.Log($"EXP3 {name}: at {f}, ground {W.Sample(f.x, f.z):0.0} m, slope {Mathf.Atan(W.Slope(f.x, f.z)) * Mathf.Rad2Deg:0} deg, {(new Vector2(f.x, f.z) - to).magnitude:0.0} m from the spot");
            }
            float pit = Knobs.Get("master_cam_pitch_deg", 12f), toLake = Radar.Bearing(new Vector3(W.Lake.x - W.HillTop.x, 0f, W.Lake.y - W.HillTop.y));
            var dl = (W.Lake - W.HillTop).normalized; var hill = W.Bumps[0]; var side = new Vector2(-dl.y, dl.x);
            At(null, W.Valley, 0f, pit); // warm the shaders
            At("valley_a", W.Valley, 40f, pit);                                      // the bottom of the bowl: the rim all round
            At("valley_b", W.Valley + new Vector2(0f, -hill.r * 0.25f), 200f, 4f);   // part way up its side, looking across it
            At("slope_a", W.HillTop + dl * hill.r * 0.5f, toLake + 180f, 0f);        // mid slope, facing up the hill
            At("slope_b", W.HillTop + dl * hill.r * 0.5f + side * 9f, toLake + 90f, pit); // mid slope, across the face
            At("top_a", W.View, toLake, 22f);                                        // the view point: down onto the lake
            At("top_b", W.HillTop, toLake, 14f);                                     // the very top
            float lo = float.MaxValue, hi = float.MinValue;
            for (int z = 0; z < W.N; z++) for (int x = 0; x < W.N; x++) { if (W.RidgeDist(x * W.Cell, z * W.Cell) < W.Half + 5f) continue; lo = Mathf.Min(lo, W.H[z, x]); hi = Mathf.Max(hi, W.H[z, x]); }
            Debug.Log($"EXP3 world: relief off the ridge {hi - lo:0.0} m ({lo:0.0} to {hi:0.0}); lake {W.LakeY:0.0} m; hill top {W.Sample(W.HillTop.x, W.HillTop.y):0.0} m, radius {hill.r:0} m; view point {W.Sample(W.View.x, W.View.y):0.0} m, {(W.View - W.Lake).magnitude - W.LakeR:0} m from the ice; bowl {W.Sample(W.Valley.x, W.Valley.y):0.0} m; bumps {W.Bumps.Count}; flake shader {(Resources.Load<Shader>("Explore/ExploreFlake") ? "found in Resources" : "MISSING")}");
        }

        [MenuItem("Grand Engine/Explore/Build bench scene")]
        public static void BuildScene()
        {
            var sc = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects);
            var b = new GameObject("Explore Bench").AddComponent<ExploreBench>();
            b.tall = AssetDatabase.LoadAssetAtPath<Shader>("Assets/_Game/Scripts/Explore/ExploreTall.shader"); b.cam = Camera.main;
            EditorSceneManager.SaveScene(sc, ScenePath);
            Debug.Log("EXPLORE scene saved " + ScenePath);
        }

        // EXP-1b: the downhill clip. From the steepest walkable ground the walker runs straight down the slope at full speed;
        // the log says how far the feet ever were from the ground and how much the camera's height jumped in one frame.
        static void Downhill(ExploreBench b, System.Action<string, bool> shot, Texture2D tex)
        {
            var W = b.W; var s = Steepest(W); b.Put(s); b.Pitch = 12f; b.Yaw = Radar.Bearing(Down(W, s));
            var enc = new UnityEditor.Media.MediaEncoder(Stem + "downhill.mp4", new UnityEditor.Media.VideoTrackAttributes { frameRate = new UnityEditor.Media.MediaRational(30), width = (uint)tex.width, height = (uint)tex.height });
            float off = 0f, jump = 0f, run = 0f, lastCam = b.cam.transform.position.y, lastD = 0f;
            for (int i = 0; i < 300; i++)
            {
                var p = b.Walker.position; b.Tick(1f / 30f, Vector2.up, Vector2.zero, false, false, false);
                var q = b.Walker.position; run += (q - p).magnitude; off = Mathf.Max(off, Mathf.Abs(q.y - W.Sample(q.x, q.z)));
                float dy = b.cam.transform.position.y - lastCam; if (i > 1) jump = Mathf.Max(jump, Mathf.Abs(dy - lastD)); lastD = dy; lastCam = b.cam.transform.position.y;
                shot(null, false); enc.AddFrame(tex);
            }
            enc.Dispose();
            Debug.Log($"EXPLORE downhill: from {s} (slope {Mathf.Atan(W.Slope(s.x, s.z)) * Mathf.Rad2Deg:0} deg) ran {run:0} m in 10 s; feet off the ground at most {off * 100f:0.00} cm; the camera's climb or drop changed by at most {jump * 100f:0.0} cm from one frame to the next");
        }
        public static Vector3 Down(ExploreWorld W, Vector3 p) => new Vector3(W.Sample(p.x - 1f, p.z) - W.Sample(p.x + 1f, p.z), 0f, W.Sample(p.x, p.z - 1f) - W.Sample(p.x, p.z + 1f));
        public static Vector3 Steepest(ExploreWorld W) // the steepest walkable spot with walkable, lower ground 5, 10 and 20 m straight down from it
        {
            float max = Mathf.Tan(K("walk_slope_deg") * Mathf.Deg2Rad), best = 0f; Vector3 at = default;
            for (int z = 30; z < W.N - 30; z += 3) for (int x = 30; x < W.N - 30; x += 3)
            {
                var p = new Vector3(x * W.Cell, W.H[z, x], z * W.Cell); float sl = W.Slope(p.x, p.z); if (sl > max || sl <= best) continue;
                var d = Down(W, p).normalized; bool ok = true; float last = p.y;
                foreach (float m in new[] { 5f, 10f, 20f }) { var q = p + d * m; float y = W.Sample(q.x, q.z); ok &= y < last && W.Slope(q.x, q.z) <= max; last = y; }
                if (ok) { best = sl; at = p; }
            }
            return at;
        }

        [MenuItem("Grand Engine/Explore/Capture stills")]
        public static void Capture()
        {
            EditorSceneManager.OpenScene(ScenePath);
            var b = Object.FindAnyObjectByType<ExploreBench>(); b.Build(); float cold = b.BuildMs; b.Build();
            var W = b.W; int Wd = 1280, Ht = 720;
            Debug.Log($"EXPLORE seed {W.Seed}: world {b.GenMs:0} ms, world + scene {b.BuildMs:0} ms (first build {cold:0} ms); passes {W.PassX.Count}, trees {W.Trees.Count}, spots {W.Spots.Count}");
            var rt = new RenderTexture(Wd, Ht, 24); var tex = new Texture2D(Wd, Ht, TextureFormat.RGBA32, false);
            void Shot(string name, bool radar)
            {
                b.cam.targetTexture = rt; b.cam.Render(); RenderTexture.active = rt;
                tex.ReadPixels(new Rect(0, 0, Wd, Ht), 0, 0); RenderTexture.active = null; b.cam.targetTexture = null;
                if (radar)
                {
                    var px = tex.GetPixels32();
                    b.DrawRadar((r, c) =>
                    {
                        for (int y = Mathf.Max(0, (int)r.yMin); y < Mathf.Min(Ht, (int)r.yMax); y++)
                            for (int x = Mathf.Max(0, (int)r.xMin); x < Mathf.Min(Wd, (int)r.xMax); x++)
                            { int i = (Ht - 1 - y) * Wd + x; px[i] = Color32.Lerp(px[i], c, c.a); }
                    }, Wd);
                    tex.SetPixels32(px);
                }
                tex.Apply(); if (name != null) System.IO.File.WriteAllBytes(Stem + name + ".png", tex.EncodeToPNG());
            }
            void Run(float s, Vector2 mv, bool tab, bool lv) { for (float t = 0f; t < s; t += 1f / 30f) b.Tick(1f / 30f, mv, Vector2.zero, tab, lv, false); }
            Vector3 Near(Vector3 at, float d) // an open spot d from at, the walker facing at
            {
                for (int i = 0; i < 36; i++)
                {
                    float a = i * 10f; var p = at + Quaternion.Euler(0f, a, 0f) * Vector3.back * d;
                    if (p.x > 5 && p.z > 5 && p.x < W.Size - 5 && p.z < W.Size - 5 && W.Open(new Vector2(p.x, p.z), 2f)) { b.Put(p); b.Yaw = a; return p; }
                }
                b.Put(at + Vector3.back * d); b.Yaw = 0f; return at;
            }
            // 1. a grove in the fog, from the ground, then its crowns from further off
            var grove = W.Trees[0]; int most = 0;
            foreach (var t in W.Trees) { int n = W.Trees.FindAll(u => (u.p - t.p).magnitude < K("grove_r_m")).Count; if (n > most) { most = n; grove = t; } }
            Near(grove.p, 70f); b.Pitch = -10f; Run(0.2f, Vector2.zero, false, false); Shot("grove_fog", false);
            Near(grove.p, 220f); b.Pitch = -6f; Run(0.2f, Vector2.zero, false, false); Shot("crowns_far", false);
            // 2. the ridge with a pass, from the south
            float px0 = W.PassX.Count > 0 ? W.PassX[0] : W.Size * 0.5f;
            b.Put(new Vector3(px0, 0f, W.RidgeZ(px0) - W.Half - 40f)); b.Yaw = 0f; b.Pitch = -4f; Run(0.2f, Vector2.zero, false, false); Shot("ridge_pass", false);
            // 3. the clip: walk to the nest with the radar held; raiders hear the sweeps and come; the last frame is the radar still
            var nest = W.Spots.Find(s => s.kind == ExploreWorld.Nest).p; Near(nest, 75f); b.Pitch = 2f;
            var enc = new UnityEditor.Media.MediaEncoder(Stem + "clip.mp4", new UnityEditor.Media.VideoTrackAttributes { frameRate = new UnityEditor.Media.MediaRational(30), width = (uint)Wd, height = (uint)Ht });
            var sim = new System.Diagnostics.Stopwatch(); var ren = new System.Diagnostics.Stopwatch(); int frames = 0; var from = b.Walker.transform.position;
            for (float t = 0f; t < 12f; t += 1f / 30f, frames++)
            {
                sim.Start(); b.Tick(1f / 30f, t < 9f ? Vector2.up : Vector2.zero, Vector2.zero, t > 1f, false, t < 0.04f); sim.Stop();
                ren.Start(); Shot(null, b.RadarOn); ren.Stop(); enc.AddFrame(tex);
            }
            enc.Dispose(); Shot("radar_nest", true);
            Debug.Log($"EXPLORE clip: walked {(b.Walker.transform.position - from).magnitude:0.0} m in 9 s (radar held, half speed); sim {sim.Elapsed.TotalMilliseconds / frames:0.000} ms a frame, render {ren.Elapsed.TotalMilliseconds / frames:0.00} ms a frame (batch); blips {b.Blips.Count}");
            Downhill(b, Shot, tex);
            // 4. a levelled pad on a slope near the start
            Vector3 pad = default; float bestS = 0f; // the steepest walkable spot on the ridge's lower south flank, away from the pass
            for (int i = 0; i < 400; i++)
            {
                float x = W.Size * (0.1f + 0.8f * (i % 40) / 40f), z = W.RidgeZ(x) - W.Half * (0.9f + 0.04f * (i / 40)); var p = new Vector3(x, 0f, z);
                if (Mathf.Abs(x - px0) < 80f || (new Vector2(x, z) - W.Lake).magnitude < W.LakeR + 40f) continue;
                float sl = new Vector2(W.Sample(x + 3f, z) - W.Sample(x - 3f, z), W.Sample(x, z + 3f) - W.Sample(x, z - 3f)).magnitude / 6f;
                if (sl > bestS && sl < 0.55f) { bestS = sl; pad = p; }
            }
            b.Put(pad); Run(2.5f, Vector2.zero, false, true);
            float dev = 0f; for (int z = 0; z < W.N; z++) for (int x = 0; x < W.N; x++) dev = Mathf.Max(dev, Mathf.Abs(W.H[z, x] - W.H0[z, x]));
            b.Put(pad + new Vector3(-6f, 0f, -12f)); b.Yaw = 25f; b.Pitch = 20f; Run(0.1f, Vector2.zero, false, false); Shot("level_pad", false);
            Debug.Log($"EXPLORE pad at {pad} (slope {Mathf.Atan(bestS) * Mathf.Rad2Deg:0} deg): largest ground move {dev:0.00} m");
            // 5. the whole square from above, no fog, with a marker on each thing to find
            b.Snow.gameObject.SetActive(false); RenderSettings.ambientLight = Color.white * 0.6f; // daylight for the map picture only
            RenderSettings.fog = false; Shader.SetGlobalVector("_ExpFog", new Vector4(1e5f, 1e6f, 1f, 0f));
            var top = new GameObject("Top").AddComponent<Camera>(); top.orthographic = true; top.orthographicSize = W.Size * 0.5f; top.farClipPlane = 2000f;
            top.transform.SetPositionAndRotation(new Vector3(W.Size * 0.5f, 500f, W.Size * 0.5f), Quaternion.Euler(90f, 0f, 0f));
            top.clearFlags = CameraClearFlags.SolidColor; top.backgroundColor = Color.black;
            foreach (var s in W.Spots)
            {
                var m = GameObject.CreatePrimitive(PrimitiveType.Sphere); m.transform.position = s.p; m.transform.localScale = Vector3.one * 16f;
                var mm = new Material(Shader.Find("Universal Render Pipeline/Unlit")); m.GetComponent<Renderer>().sharedMaterial = mm;
                mm.SetColor("_BaseColor", s.kind == ExploreWorld.Start ? Color.white : s.kind == ExploreWorld.Nest ? Color.red : s.kind == Metal ? Color.cyan : new Color(1f, 0.5f, 0f));
            }
            var rt2 = new RenderTexture(1024, 1024, 24); var tex2 = new Texture2D(1024, 1024, TextureFormat.RGBA32, false);
            top.targetTexture = rt2; top.Render(); RenderTexture.active = rt2; tex2.ReadPixels(new Rect(0, 0, 1024, 1024), 0, 0); tex2.Apply(); RenderTexture.active = null;
            System.IO.File.WriteAllBytes(Stem + "topdown.png", tex2.EncodeToPNG());
            // numbers: corner to corner, and how far a crown still shows
            float v = K("run_v"), pz = W.RidgeZ(px0), via = new Vector2(px0, pz).magnitude + (new Vector2(W.Size, W.Size) - new Vector2(px0, pz)).magnitude;
            Debug.Log($"EXPLORE corner to corner: straight {W.Size * 1.4142f / v:0} s, by the pass {via / v:0} s at {v} m/s; walkable {W.Walkable(Vector2.one * 2f, Vector2.one * (W.Size - 2f))}");
            IsoCamera.FogRange(Knobs.Get("fight_cam_back_m", 4f), Knobs.Get("fog_far_m", 110f), Knobs.Get("fog_start_frac", 0.1f), false, out var fs, out var fe);
            foreach (float h in new[] { K("tree_h_min"), K("tree_h_max") })
            {
                float mid = h * (1f - K("crown_share") * 0.5f), end = fe * (1f + mid / K("fog_tall_m"));
                Debug.Log($"EXPLORE fog {fs:0}-{fe:0} m on the ground; a {h:0} m tree's crown middle ({mid:0} m up) is 90% fogged at {fs + 0.9f * (end - fs):0} m, gone at {end:0} m");
            }
        }
    }
}
