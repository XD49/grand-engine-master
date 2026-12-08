using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using GrandEngine.Raider4Bench;
using static GrandEngine.Explore.ExploreWorld;

namespace GrandEngine.Explore
{
    // EXP-1 bench (Scenes/Bench_Explore.unity): the seeded world as a Unity Terrain, giant trees, ring 1 fog, a third-person walker
    // (WASD, mouse look, run explore_run_v), N plants a mast, hold Tab for the radar (half speed), hold L to level the ground,
    // a nest of Raider4Body raiders. Stand-in shapes only. Everything runs through Tick, so the capture tool drives it in batch.
    public class ExploreBench : MonoBehaviour
    {
        public Shader tall; public Camera cam;
        public ExploreWorld W; public Terrain Ter; public CharacterController Walker;
        public float Yaw, Pitch = 8f, GenMs, BuildMs, SweepT;
        public bool RadarOn;
        public readonly List<RadarThing> Things = new();
        public readonly List<Blip> Blips = new();
        public readonly List<Vector3> Masts = new();
        class Foe { public Transform host; public Raider4Body body; public Vector3 nest, goal; public float yaw, pause, v; public RadarThing rt; }
        readonly List<Foe> foes = new();
        System.Random rnd; Transform skin; float baseY, span, vy, lvT, lvTarget; bool leveling;
        static Mesh cone;

        void Start() { Build(); Cursor.lockState = CursorLockMode.Locked; }
        void OnDestroy() => Raider4Rig.GroundY = p => 0f;

        public void Build(int seed = -1)
        {
            for (int i = transform.childCount - 1; i >= 0; i--) Kill(transform.GetChild(i).gameObject);
            Things.Clear(); Blips.Clear(); Masts.Clear(); foes.Clear();
            var sw = System.Diagnostics.Stopwatch.StartNew();
            W = Make(seed < 0 ? (int)K("seed") : seed); GenMs = (float)sw.Elapsed.TotalMilliseconds;
            rnd = new System.Random(W.Seed + 7);
            float dev = K("level_max_m");
            baseY = W.LakeY - dev - 2f; span = K("height_m") + K("roll_m") + dev + 2f - baseY;
            var td = new TerrainData { heightmapResolution = W.N };
            td.size = new Vector3(W.Size, span, W.Size);
            td.SetHeights(0, 0, Norm(0, 0, W.N, W.N));
            td.terrainLayers = new[] { new TerrainLayer { diffuseTexture = Tex(new Color(0.86f, 0.88f, 0.9f)), tileSize = Vector2.one * 4f } };
            Ter = Terrain.CreateTerrainGameObject(td).GetComponent<Terrain>();
            Ter.materialTemplate = new Material(Shader.Find("Universal Render Pipeline/Terrain/Lit"));
            Ter.transform.SetParent(transform); Ter.transform.position = new Vector3(0f, baseY, 0f); Ter.heightmapPixelError = 1f;
            Raider4Rig.GroundY = p => W.Sample(p.x, p.z);
            if (W.Lake.x > -1e4f)
                Prim(PrimitiveType.Cylinder, new Vector3(W.Lake.x, W.LakeY + 0.03f, W.Lake.y), new Vector3(2f * W.LakeR, 0.02f, 2f * W.LakeR), Std(new Color(0.7f, 0.82f, 0.94f)), false);
            Material trunk = Tall(new Color(0.17f, 0.14f, 0.12f)), crown = Tall(new Color(0.06f, 0.09f, 0.08f));
            float cs = K("crown_share"), cr = K("crown_r_share");
            foreach (var t in W.Trees)
            {
                Prim(PrimitiveType.Cylinder, t.p + Vector3.up * (t.h * 0.5f - 1f), new Vector3(t.w, t.h * 0.5f, t.w), trunk, true);
                var c = new GameObject("Crown", typeof(MeshFilter), typeof(MeshRenderer));
                c.GetComponent<MeshFilter>().sharedMesh = Cone(); c.GetComponent<MeshRenderer>().sharedMaterial = crown;
                c.transform.SetParent(transform); c.transform.position = t.p + Vector3.up * (t.h * (1f - cs));
                c.transform.localScale = new Vector3(2f * cr * t.h, cs * t.h, 2f * cr * t.h);
            }
            Material metal = Std(new Color(0.42f, 0.48f, 0.55f)), warm = Std(new Color(0.95f, 0.45f, 0.12f), 0.6f), nest = Std(new Color(0.2f, 0.18f, 0.17f));
            foreach (var s in W.Spots)
            {
                if (s.kind == ExploreWorld.Start) MakeMast(s.p);
                if (s.kind == Metal) { float b = K("box_m"); Prim(PrimitiveType.Cube, s.p + Vector3.up * b * 0.4f, Vector3.one * b, metal, true); }
                if (s.kind == Warm)
                {
                    var c = Prim(PrimitiveType.Cube, s.p, Vector3.one, warm, false);
                    c.GetComponent<MeshFilter>().sharedMesh = Cone(); c.transform.localScale = new Vector3(2f * K("warm_r_m"), K("warm_h_m"), 2f * K("warm_r_m"));
                }
                if (s.kind == Metal || s.kind == Warm) Things.Add(new RadarThing { pos = s.p, kind = s.kind });
                if (s.kind != ExploreWorld.Nest) continue;
                Prim(PrimitiveType.Cylinder, s.p, new Vector3(6f, 0.3f, 6f), nest, false);
                for (int i = 0; i < (int)K("nest_raiders"); i++)
                {
                    var f = new Foe { nest = s.p, yaw = (float)rnd.NextDouble() * 360f, v = K("raider_v") };
                    f.host = new GameObject("Raider " + i).transform; f.host.SetParent(transform);
                    var p = s.p + RC(K("nest_wander_m") * 0.5f); p.y = W.Sample(p.x, p.z);
                    f.host.SetPositionAndRotation(p, Quaternion.Euler(0f, f.yaw, 0f)); f.goal = p;
                    f.body = Raider4Body.Attach(f.host.gameObject); if (f.body == null) continue;
                    f.rt = new RadarThing { pos = p, kind = Metal }; Things.Add(f.rt); foes.Add(f);
                }
            }
            var wg = new GameObject("Walker"); wg.transform.SetParent(transform);
            Walker = wg.AddComponent<CharacterController>();
            Walker.height = 1.8f; Walker.radius = 0.4f; Walker.center = Vector3.up * 0.9f; Walker.slopeLimit = K("walk_slope_deg"); Walker.stepOffset = 0.4f;
            skin = Prim(PrimitiveType.Capsule, Vector3.zero, new Vector3(0.8f, 0.9f, 0.8f), Std(new Color(0.75f, 0.28f, 0.18f)), false).transform;
            skin.SetParent(wg.transform); skin.localPosition = Vector3.up * 0.9f;
            if (!cam) cam = Camera.main;
            cam.farClipPlane = K("cam_far_m"); cam.clearFlags = CameraClearFlags.SolidColor;
            var st = W.Spots.Find(s => s.kind == ExploreWorld.Start).p; Put(st + new Vector3(4f, 0f, 0f));
            Yaw = 0f; Follow();
            BuildMs = (float)sw.Elapsed.TotalMilliseconds;
        }

        void Update()
        {
            var kb = Keyboard.current; var ms = Mouse.current; if (kb == null || W == null) return;
            var mv = new Vector2((kb.dKey.isPressed ? 1 : 0) - (kb.aKey.isPressed ? 1 : 0), (kb.wKey.isPressed ? 1 : 0) - (kb.sKey.isPressed ? 1 : 0));
            if (kb.escapeKey.wasPressedThisFrame) Cursor.lockState = CursorLockMode.None;
            if (ms != null && ms.leftButton.wasPressedThisFrame) Cursor.lockState = CursorLockMode.Locked;
            var lk = ms != null && Cursor.lockState == CursorLockMode.Locked ? ms.delta.ReadValue() * K("mouse_deg") : Vector2.zero;
            Tick(Time.deltaTime, mv, lk, kb.tabKey.isPressed, kb.lKey.isPressed, kb.nKey.wasPressedThisFrame);
        }

        public void Tick(float dt, Vector2 move, Vector2 look, bool tab, bool level, bool plant)
        {
            Yaw += look.x; Pitch = Mathf.Clamp(Pitch - look.y, -30f, 60f);
            if (tab && !RadarOn) { SweepT = 0f; Sweep(); }
            RadarOn = tab;
            if (tab && (SweepT += dt) >= K("radar_sweep_s")) { SweepT -= K("radar_sweep_s"); Sweep(); }
            var v = Quaternion.Euler(0f, Yaw, 0f) * Vector3.ClampMagnitude(new Vector3(move.x, 0f, move.y), 1f) * K("run_v") * (tab ? K("radar_slow") : 1f);
            vy = Walker.isGrounded ? -1f : vy - K("gravity") * dt;
            Walker.Move((v + Vector3.up * vy) * dt);
            var f = Walker.transform.position;
            if (f.x < 1f || f.z < 1f || f.x > W.Size - 1f || f.z > W.Size - 1f || f.y < W.Sample(f.x, f.z) - 1f)
                Put(new Vector3(Mathf.Clamp(f.x, 1f, W.Size - 1f), 0f, Mathf.Clamp(f.z, 1f, W.Size - 1f)));
            if (v.sqrMagnitude > 0.01f) skin.rotation = Quaternion.LookRotation(v);
            if (plant) MakeMast(Walker.transform.position);
            if (level) LevelStep(dt); else leveling = false;
            foreach (var e in foes) Wander(e, dt);
            Follow();
        }

        public void Put(Vector3 p)
        {
            Walker.enabled = false; Walker.transform.position = new Vector3(p.x, W.Sample(p.x, p.z) + 0.05f, p.z); Walker.enabled = true; vy = 0f;
        }

        void Sweep()
        {
            var at = Walker.transform.position; float heard = K("radar_heard_m");
            Radar.Sweep(at, K("radar_range_m"), K("radar_move_m"), Things, Blips);
            if (heard > 0f) foreach (var e in foes) if (Vector2.Distance(new Vector2(e.host.position.x, e.host.position.z), new Vector2(at.x, at.z)) <= heard) { e.goal = at; e.pause = 0f; e.v = K("raider_heard_v"); }
        }

        void Wander(Foe e, float dt)
        {
            var p = e.host.position; var to = e.goal - p; to.y = 0f; float sp = 0f, turn = 0f;
            if (e.pause > 0f) e.pause -= dt;
            else if (to.magnitude < 1.5f) { e.pause = K("raider_pause_s"); e.goal = e.nest + RC(K("nest_wander_m")); e.v = K("raider_v"); }
            else
            {
                float want = Radar.Bearing(to), ny = Mathf.MoveTowardsAngle(e.yaw, want, K("raider_turn_dps") * dt);
                turn = Mathf.DeltaAngle(e.yaw, ny) / Mathf.Max(dt, 1e-4f); e.yaw = ny;
                if (Mathf.Abs(Mathf.DeltaAngle(e.yaw, want)) < 45f) { sp = e.v; p += Quaternion.Euler(0f, e.yaw, 0f) * Vector3.forward * sp * dt; }
            }
            p.y = W.Sample(p.x, p.z); e.host.SetPositionAndRotation(p, Quaternion.Euler(0f, e.yaw, 0f)); e.rt.pos = p;
            e.body.SetMove(p, e.yaw, sp, turn, null);
            if (!Application.isPlaying) e.body.Tick(dt); // in play its LateUpdate steps it
        }

        void LevelStep(float dt)
        {
            var f = Walker.transform.position;
            if (!leveling) { leveling = true; lvT = 0f; lvTarget = Snap(W.Sample(f.x, f.z), K("level_step_m")); }
            float remain = Mathf.Max(dt, K("level_s") - lvT); lvT += dt; // every cell arrives together after explore_level_s
            var b = Level(W.H, W.H0, W.Cell, new Vector2(f.x, f.z), K("level_r_m"), lvTarget, Mathf.Min(1f, dt / remain), K("level_max_m"));
            Ter.terrainData.SetHeights(b.x, b.y, Norm(b.x, b.y, b.width, b.height));
            if (f.y < W.Sample(f.x, f.z)) Put(f);
        }

        public void MakeMast(Vector3 at)
        {
            float h = K("mast_h_m"); at.y = W.Sample(at.x, at.z);
            Prim(PrimitiveType.Cylinder, at + Vector3.up * h * 0.5f, new Vector3(0.15f, h * 0.5f, 0.15f), Std(new Color(0.5f, 0.5f, 0.52f)), false);
            var top = Prim(PrimitiveType.Sphere, at + Vector3.up * h, Vector3.one * 0.5f, Std(new Color(1f, 0.85f, 0.5f), 2f), false);
            var l = top.AddComponent<Light>(); l.type = LightType.Point; l.range = K("mast_light_m"); l.color = new Color(1f, 0.85f, 0.6f); l.intensity = 2f;
            Masts.Add(at);
        }

        public void Follow()
        {
            var feet = Walker.transform.position; var q = Quaternion.Euler(Pitch, Yaw, 0f);
            var pivot = feet + Vector3.up * Knobs.Get("fight_cam_up_m", 2.1f) + Quaternion.Euler(0f, Yaw, 0f) * Vector3.right * Knobs.Get("fight_cam_right_m", 1f);
            var p = pivot - q * Vector3.forward * Knobs.Get("fight_cam_back_m", 4f);
            p.y = Mathf.Max(p.y, W.Sample(p.x, p.z) + 0.5f);
            cam.transform.SetPositionAndRotation(p, q); cam.fieldOfView = Knobs.Get("fight_cam_fov", 60f);
            IsoCamera.FogRange(Knobs.Get("fight_cam_back_m", 4f), Knobs.Get("fog_far_m", 110f), Knobs.Get("fog_start_frac", 0.1f), false, out var s, out var e);
            RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Linear; RenderSettings.fogStartDistance = s; RenderSettings.fogEndDistance = e;
            RenderSettings.fogColor = cam.backgroundColor = IsoCamera.FogColor;
            Shader.SetGlobalVector("_ExpFog", new Vector4(s, e, K("fog_tall_m"), feet.y));
        }

        // the radar screen as plain boxes, heading up: OnGUI draws them, the capture tool paints them into its stills
        public void DrawRadar(Action<Rect, Color> box, float sw)
        {
            float px = K("radar_px"), x0 = sw - px - 16f, y0 = 16f, c = px * 0.5f, range = K("radar_range_m"), T = K("radar_sweep_s"), sb = 360f * SweepT / T;
            var f = Walker.transform.position; var inv = Quaternion.Euler(0f, -Yaw, 0f);
            Vector2 Scr(Vector3 w, float clampR) { var d = inv * (w - f); var v = new Vector2(d.x, -d.z) * (c / range); if (v.magnitude > clampR) v = v.normalized * clampR; return new Vector2(x0 + c, y0 + c) + v; }
            void Dot(Vector2 at, float s, Color col) => box(new Rect(at.x - s * 0.5f, at.y - s * 0.5f, s, s), col);
            box(new Rect(x0, y0, px, px), new Color(0.04f, 0.07f, 0.06f, 0.85f));
            float a = (sb - Yaw) * Mathf.Deg2Rad;
            for (int i = 1; i <= 24; i++) Dot(new Vector2(x0 + c, y0 + c) + new Vector2(Mathf.Sin(a), -Mathf.Cos(a)) * (c * i / 24f), 2f, new Color(0.3f, 1f, 0.5f, 0.6f));
            foreach (var m in Masts)
            {
                float d = Vector2.Distance(new Vector2(m.x, m.z), new Vector2(f.x, f.z));
                if (d <= K("radar_mast_m")) Dot(Scr(m, c - 4f), 7f, d <= range ? Color.white : new Color(1f, 1f, 1f, 0.6f));
            }
            foreach (var b in Blips)
            {
                if (b.bearing > sb) continue; // the sweep has not reached it yet
                float alpha = 1f - (sb - b.bearing) / 360f;
                var col = b.kind == Warm ? new Color(1f, 0.55f, 0.15f) : b.kind == Metal ? new Color(0.55f, 0.75f, 1f) : new Color(1f, 0.2f, 0.2f);
                col.a = alpha; Dot(Scr(b.p, c), 6f, col);
            }
            Dot(new Vector2(x0 + c, y0 + c), 4f, new Color(0.3f, 1f, 0.5f));
        }

        void OnGUI()
        {
            if (W == null) return;
            GUI.Label(new Rect(12, 12, 900, 22), $"EXPLORE BENCH seed {W.Seed}  WASD walk  mouse look  hold Tab radar  N mast ({Masts.Count})  hold L level  Esc frees the mouse");
            if (RadarOn) DrawRadar((r, c) => { GUI.color = c; GUI.DrawTexture(r, Texture2D.whiteTexture); GUI.color = Color.white; }, Screen.width);
        }

        float[,] Norm(int x0, int z0, int w, int h)
        {
            var o = new float[h, w];
            for (int j = 0; j < h; j++) for (int i = 0; i < w; i++) o[j, i] = (W.H[z0 + j, x0 + i] - baseY) / span;
            return o;
        }
        Vector3 RC(float r) { float a = (float)rnd.NextDouble() * 6.2832f, d = Mathf.Sqrt((float)rnd.NextDouble()) * r; return new Vector3(Mathf.Cos(a) * d, 0f, Mathf.Sin(a) * d); }
        GameObject Prim(PrimitiveType t, Vector3 p, Vector3 s, Material m, bool collide)
        {
            var g = GameObject.CreatePrimitive(t); g.transform.SetParent(transform); g.transform.position = p; g.transform.localScale = s;
            g.GetComponent<Renderer>().sharedMaterial = m; if (!collide) Kill(g.GetComponent<Collider>());
            return g;
        }
        static Material Std(Color c, float glow = 0f)
        {
            var m = new Material(Shader.Find("Universal Render Pipeline/Lit")); m.SetColor("_BaseColor", c);
            if (glow > 0f) { m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", c * glow); }
            return m;
        }
        Material Tall(Color c) { var m = new Material(tall ? tall : Shader.Find("GrandEngine/ExploreTall")); m.SetColor("_BaseColor", c); return m; }
        static Texture2D Tex(Color c) { var t = new Texture2D(2, 2); t.SetPixels(new[] { c, c, c, c }); t.Apply(); return t; }
        static void Kill(UnityEngine.Object o) { if (Application.isPlaying) Destroy(o); else DestroyImmediate(o); }
        static Mesh Cone() // unit cone: base radius 0.5 at y 0, tip at y 1, flat shaded, with its base
        {
            if (cone) return cone;
            const int S = 16; var v = new List<Vector3>(); var t = new List<int>();
            Vector3 R(int i) { float a = i * 6.2832f / S; return new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * 0.5f; }
            for (int i = 0; i < S; i++) foreach (var p in new[] { Vector3.up, R(i + 1), R(i), Vector3.zero, R(i), R(i + 1) }) { t.Add(v.Count); v.Add(p); }
            cone = new Mesh(); cone.SetVertices(v); cone.SetTriangles(t, 0); cone.RecalculateNormals(); return cone;
        }
    }
}
