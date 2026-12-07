using System.Collections;
using System.Collections.Generic;
using System.Text;
using Unity.Profiling;
using Unity.Profiling.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.Rendering;

namespace GrandEngine
{
    // M1-P1 horde stress test (Lead 12-06): the final battle's numbers on screen, with stand-in models at the art budget sizes,
    // on top of the factory stress map (the same map as StressRun / tools/bot/stress.cs: 1,000 belts, 200 machines, powered).
    //   3 giants x 10,000 tris (skinned), 40 raiders x 2,500 tris (skinned), 400 swarm units x 300 tris (GPU instanced).
    // It measures frame time layer by layer, then the same crowd with one cost taken away at a time (shadows, bones, instancing),
    // then the game's own sim (real Swarm + real raiders) so the advice can say what costs most.
    // Player build: "-horde [-hordeOut <file>]" (it quits when done). Editor Play mode: HordeStress.Run(path); read Done / Last.
    public class HordeStress : MonoBehaviour
    {
        // the budgets (roadmap v3 section 6)
        public const int GiantN = 3, GiantTris = 10000, GiantBones = 60;
        public const int RaiderN = 40, RaiderTris = 2500, RaiderBones = 30;
        public const int SwarmN = 400, SwarmTris = 300;
        const int ROWS = 25, LANE = 20, WARM = 90, FRAMES = 400;

        public static bool Done; public static string Last = "";
        static string outPath; static bool quitWhenDone;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            var a = System.Environment.GetCommandLineArgs();
            if (System.Array.IndexOf(a, "-horde") < 0) return;
            int o = System.Array.IndexOf(a, "-hordeOut");
            Run(o >= 0 && o + 1 < a.Length ? a[o + 1] : System.IO.Path.Combine(System.IO.Path.GetDirectoryName(Application.dataPath), "horde.txt"));
            quitWhenDone = true;
        }

        public static void Run(string path)
        {
            Done = false; Last = ""; outPath = path; quitWhenDone = false;
            DontDestroyOnLoad(new GameObject("HordeStress").AddComponent<HordeStress>().gameObject);
        }

        // ---------------- the stand-ins ----------------
        class Body { public Transform t; public float a, r, w, y; public Renderer rend; }
        readonly List<Body> giants = new List<Body>(), raiders = new List<Body>();
        readonly List<GameObject> swarmGOs = new List<GameObject>();
        Vector3 centre; Mesh swarmMesh, giantMesh, raiderMesh; Material swarmM, giantM, raiderM;
        Matrix4x4[] swarmMats = new Matrix4x4[SwarmN]; float[] swA = new float[SwarmN], swR = new float[SwarmN], swW = new float[SwarmN];
        bool swarmOn, swarmGO, hordeShadows = true;
        int giantTrisReal, raiderTrisReal, swarmTrisReal;

        // a lathe body (a closed capsule-ish tube) with about 'tris' triangles, skinned to a chain of 'bones' up its height
        static Mesh Lathe(int tris, int lon, float h, float rad, int bones, out int real)
        {
            int lat = Mathf.Max(3, Mathf.RoundToInt((tris - 2f * lon) / (2f * lon)) + 1);
            var v = new List<Vector3>(); var n = new List<Vector3>(); var idx = new List<int>(); var bw = new List<BoneWeight>();
            for (int i = 0; i < lat; i++)
            {
                float t = i / (lat - 1f), y = t * h, rr = rad * Mathf.Sqrt(Mathf.Max(0.05f, Mathf.Sin(Mathf.PI * Mathf.Lerp(0.04f, 0.96f, t))));
                for (int j = 0; j < lon; j++)
                {
                    float a = j * Mathf.PI * 2f / lon; var d = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                    v.Add(d * rr + Vector3.up * y); n.Add(d);
                    if (bones > 0) { float b = t * (bones - 1); int b0 = Mathf.Min(bones - 2, Mathf.FloorToInt(b)); float w1 = Mathf.Clamp01(b - b0); bw.Add(new BoneWeight { boneIndex0 = b0, weight0 = 1f - w1, boneIndex1 = b0 + 1, weight1 = w1 }); }
                }
            }
            for (int i = 0; i < lat - 1; i++) for (int j = 0; j < lon; j++)
                { int a = i * lon + j, b = i * lon + (j + 1) % lon, c = a + lon, d = b + lon; idx.Add(a); idx.Add(c); idx.Add(b); idx.Add(b); idx.Add(c); idx.Add(d); }
            int bot = v.Count; v.Add(Vector3.zero); n.Add(Vector3.down); int top = v.Count; v.Add(Vector3.up * h); n.Add(Vector3.up);
            if (bones > 0) { bw.Add(new BoneWeight { boneIndex0 = 0, weight0 = 1f }); bw.Add(new BoneWeight { boneIndex0 = bones - 1, weight0 = 1f }); }
            for (int j = 0; j < lon; j++) { idx.Add(bot); idx.Add(j); idx.Add((j + 1) % lon); int o = (lat - 1) * lon; idx.Add(top); idx.Add(o + (j + 1) % lon); idx.Add(o + j); }
            var m = new Mesh { indexFormat = v.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
            m.SetVertices(v); m.SetNormals(n); m.SetTriangles(idx, 0);
            if (bones > 0)
            {
                m.boneWeights = bw.ToArray();
                var bp = new Matrix4x4[bones]; for (int i = 0; i < bones; i++) bp[i] = Matrix4x4.Translate(-Vector3.up * (h * i / (bones - 1f)));
                m.bindposes = bp;
            }
            m.RecalculateBounds(); real = idx.Count / 3; return m;
        }

        // a sway on every bone (legacy Animation: a real animation system, sampled every frame like an Animator would be)
        static AnimationClip Sway(int bones, float deg)
        {
            var clip = new AnimationClip { legacy = true, wrapMode = WrapMode.Loop };
            string path = "";
            for (int i = 0; i < bones; i++)
            {
                path = i == 0 ? "b0" : path + "/b" + i;
                var qx = new AnimationCurve(); var qy = new AnimationCurve(); var qz = new AnimationCurve(); var qw = new AnimationCurve();
                for (int k = 0; k <= 4; k++)
                {
                    float t = k * 0.25f; var q = Quaternion.Euler(0f, 0f, deg * Mathf.Sin((t + i * 0.13f) * Mathf.PI * 2f));
                    qx.AddKey(t, q.x); qy.AddKey(t, q.y); qz.AddKey(t, q.z); qw.AddKey(t, q.w);
                }
                clip.SetCurve(path, typeof(Transform), "localRotation.x", qx); clip.SetCurve(path, typeof(Transform), "localRotation.y", qy);
                clip.SetCurve(path, typeof(Transform), "localRotation.z", qz); clip.SetCurve(path, typeof(Transform), "localRotation.w", qw);
            }
            clip.EnsureQuaternionContinuity(); return clip;
        }

        Body MakeSkinned(string name, Mesh mesh, Material mat, int bones, float h, AnimationClip clip, bool skinned)
        {
            var go = new GameObject(name); var b = new Body { t = go.transform };
            if (skinned)
            {
                var bt = new Transform[bones]; Transform parent = go.transform;
                for (int i = 0; i < bones; i++) { var x = new GameObject("b" + i).transform; x.SetParent(parent, false); x.localPosition = i == 0 ? Vector3.zero : Vector3.up * (h / (bones - 1f)); bt[i] = x; parent = x; }
                var smr = go.AddComponent<SkinnedMeshRenderer>(); smr.sharedMesh = mesh; smr.sharedMaterial = mat; smr.bones = bt; smr.rootBone = bt[0];
                smr.localBounds = new Bounds(Vector3.up * h * 0.5f, Vector3.one * h * 1.5f);
                var an = go.AddComponent<Animation>(); an.AddClip(clip, "sway"); an.clip = clip; an.wrapMode = WrapMode.Loop; an.cullingType = AnimationCullingType.AlwaysAnimate;
                an.Play("sway"); an["sway"].time = Random.value; an["sway"].speed = Random.Range(0.8f, 1.2f);
                b.rend = smr;
            }
            else
            {
                go.AddComponent<MeshFilter>().sharedMesh = mesh; var mr = go.AddComponent<MeshRenderer>(); mr.sharedMaterial = mat; b.rend = mr;
            }
            b.rend.shadowCastingMode = hordeShadows ? ShadowCastingMode.On : ShadowCastingMode.Off;
            return b;
        }

        void SpawnBig(bool skinned)
        {
            ClearBig();
            var gClip = Sway(GiantBones, 4f); var rClip = Sway(RaiderBones, 6f);
            for (int i = 0; i < GiantN; i++)
            {
                var b = MakeSkinned("StressGiant", giantMesh, giantM, GiantBones, 14f, gClip, skinned);
                b.a = i * Mathf.PI * 2f / GiantN; b.r = 24f; b.w = 0.06f; giants.Add(b);
            }
            for (int i = 0; i < RaiderN; i++)
            {
                var b = MakeSkinned("StressRaider", raiderMesh, raiderM, RaiderBones, 2.4f, rClip, skinned);
                b.a = Random.value * Mathf.PI * 2f; b.r = Random.Range(8f, 18f); b.w = (Random.value < 0.5f ? -1f : 1f) * 3f / b.r; raiders.Add(b);
            }
        }
        void ClearBig() { foreach (var b in giants) if (b.t) Destroy(b.t.gameObject); foreach (var b in raiders) if (b.t) Destroy(b.t.gameObject); giants.Clear(); raiders.Clear(); }

        void SpawnSwarm(bool asGameObjects)
        {
            ClearSwarm(); swarmOn = true; swarmGO = asGameObjects;
            for (int i = 0; i < SwarmN; i++) { swA[i] = Random.value * Mathf.PI * 2f; swR[i] = Random.Range(4f, 22f); swW[i] = (Random.value < 0.5f ? -1f : 1f) * 5f / swR[i]; }
            if (asGameObjects)
                for (int i = 0; i < SwarmN; i++)
                {
                    var go = new GameObject("StressSwarm"); go.AddComponent<MeshFilter>().sharedMesh = swarmMesh;
                    var mr = go.AddComponent<MeshRenderer>(); mr.sharedMaterial = swarmM; mr.shadowCastingMode = hordeShadows ? ShadowCastingMode.On : ShadowCastingMode.Off; swarmGOs.Add(go);
                }
        }
        void ClearSwarm() { swarmOn = false; foreach (var g in swarmGOs) if (g) Destroy(g); swarmGOs.Clear(); }

        void SetShadows(bool on)
        {
            hordeShadows = on; var m = on ? ShadowCastingMode.On : ShadowCastingMode.Off;
            foreach (var b in giants) b.rend.shadowCastingMode = m; foreach (var b in raiders) b.rend.shadowCastingMode = m;
            foreach (var g in swarmGOs) g.GetComponent<Renderer>().shadowCastingMode = m;
        }

        void Update()
        {
            float t = Time.time, dt = Time.deltaTime;
            foreach (var b in giants) { b.a += b.w * dt; b.t.position = centre + new Vector3(Mathf.Sin(b.a), 0f, Mathf.Cos(b.a)) * b.r; b.t.rotation = Quaternion.Euler(0f, b.a * Mathf.Rad2Deg + 90f, 0f); }
            foreach (var b in raiders) { b.a += b.w * dt; b.t.position = centre + new Vector3(Mathf.Sin(b.a), 0f, Mathf.Cos(b.a)) * b.r; b.t.rotation = Quaternion.Euler(0f, b.a * Mathf.Rad2Deg + (b.w > 0 ? 90f : -90f), 0f); }
            if (!swarmOn) return;
            for (int i = 0; i < SwarmN; i++)
            {
                swA[i] += swW[i] * dt; float a = swA[i];
                var p = centre + new Vector3(Mathf.Sin(a), 0.25f + Mathf.Abs(Mathf.Sin(t * 9f + i)) * 0.12f, Mathf.Cos(a)) * 1f;
                p.x = centre.x + Mathf.Sin(a) * swR[i]; p.z = centre.z + Mathf.Cos(a) * swR[i];
                var rot = Quaternion.Euler(90f, a * Mathf.Rad2Deg + (swW[i] > 0 ? 90f : -90f), 0f);
                if (swarmGO) swarmGOs[i].transform.SetPositionAndRotation(p, rot);
                else swarmMats[i] = Matrix4x4.TRS(p, rot, Vector3.one);
            }
            if (!swarmGO)
            {
                var rp = new RenderParams(swarmM) { shadowCastingMode = hordeShadows ? ShadowCastingMode.On : ShadowCastingMode.Off, receiveShadows = true, worldBounds = new Bounds(centre, Vector3.one * 200f) };
                Graphics.RenderMeshInstanced(rp, swarmMesh, 0, swarmMats, SwarmN, 0);
            }
        }

        // ---------------- the run ----------------
        static readonly string[] Markers =
        {
            "PlayerLoop", "Update.ScriptRunBehaviourUpdate", "PreLateUpdate.ScriptRunBehaviourLateUpdate",
            "PreLateUpdate.LegacyAnimationUpdate", "PostLateUpdate.UpdateAllSkinnedMeshes", "PostLateUpdate.UpdateAllRenderers",
            "RenderLoop.Draw", "Shadows.Draw", "Gfx.WaitForPresentOnGfxThread", "CPU Main Thread Frame Time", "GPU Frame Time",
        };
        static readonly string[] Short = { "loop", "scripts", "late", "anim", "skin", "renderers", "draw", "shadow draw", "wait-gfx", "CPU main", "GPU" };
        static readonly string[] Counters = { "Batches Count", "SetPass Calls Count", "Draw Calls Count", "Instanced Batched Draw Calls Count", "Triangles Count", "Shadow Casters Count", "Visible Skinned Meshes Count" };
        static readonly string[] CShort = { "batches", "setpass", "draws", "instanced draws", "tris", "shadow casters", "visible skinned" };

        IEnumerator Start()
        {
            float wait = 0f;
            while ((Engineer.I == null || EngineCore.I == null) && wait < 30f) { wait += Time.unscaledDeltaTime; yield return null; }
            yield return new WaitForSecondsRealtime(1.5f);
            var sb = new StringBuilder("HORDE STRESS (M1-P1)\n");
            int vs = QualitySettings.vSyncCount, fr = Application.targetFrameRate;
            QualitySettings.vSyncCount = 0; Application.targetFrameRate = -1; // measure the real cost, not the monitor's refresh
            Knobs.Set("field_shape", 1f); Knobs.Set("field_base_m", 500f);
            yield return null;
            sb.Append(BuildFactory());
            // our own fixed view (the game camera follows the player and its modes; that framed the horde out in the first try):
            // 45 degrees down from 54 m, so the whole crowd (44 m across) and the factory under it are on screen every frame
            var cam = Camera.main; bool isoWas = IsoCamera.I && IsoCamera.I.enabled; if (IsoCamera.I) IsoCamera.I.enabled = false;
            var camPos = cam.transform.position; var camRot = cam.transform.rotation; bool ortho = cam.orthographic; float fov = cam.fieldOfView;
            cam.orthographic = false; cam.fieldOfView = 60f;
            cam.transform.SetPositionAndRotation(centre + new Vector3(0f, 38f, -38f), Quaternion.Euler(45f, 0f, 0f));
            sb.Append($"  {(Application.isEditor ? "EDITOR Play mode" : "player")} {Application.unityVersion}, {Screen.width}x{Screen.height}, {SystemInfo.graphicsDeviceName} ({SystemInfo.graphicsDeviceType}), " +
                      $"{SystemInfo.processorType}, {SystemInfo.processorCount} threads, vSync off for the run (was {vs}), quality '{QualitySettings.names[QualitySettings.GetQualityLevel()]}', " +
                      $"skin weights {QualitySettings.skinWeights}, compute skinning {SystemInfo.supportsComputeShaders}\n");

            swarmMesh = Lathe(SwarmTris, 10, 0.6f, 0.35f, 0, out swarmTrisReal);
            raiderMesh = Lathe(RaiderTris, 24, 2.4f, 0.5f, RaiderBones, out raiderTrisReal);
            giantMesh = Lathe(GiantTris, 48, 14f, 2.6f, GiantBones, out giantTrisReal);
            swarmM = new Material(Prim.Lit) { color = new Color(0.30f, 0.16f, 0.12f), enableInstancing = true };
            raiderM = new Material(Prim.Lit) { color = new Color(0.45f, 0.42f, 0.36f), enableInstancing = true };
            giantM = new Material(Prim.Lit) { color = new Color(0.35f, 0.30f, 0.38f), enableInstancing = true };
            sb.Append($"  stand-ins: giant {giantTrisReal} tris / {GiantBones} bones, raider {raiderTrisReal} tris / {RaiderBones} bones, swarm {swarmTrisReal} tris (no bones); horde centred on the factory, fixed camera 45 deg down from 54 m\n");

            // a name can be listed more than once (one per category): record them all and keep the biggest value
            var handles = new Dictionary<string, List<ProfilerRecorderHandle>>();
            var all = new List<ProfilerRecorderHandle>(); ProfilerRecorderHandle.GetAvailable(all);
            foreach (var h in all) { var d = ProfilerRecorderHandle.GetDescription(h); if (!handles.TryGetValue(d.Name, out var l)) handles[d.Name] = l = new List<ProfilerRecorderHandle>(); l.Add(h); }
            System.Func<string, ProfilerRecorder[]> Rec = nm => { if (!handles.TryGetValue(nm, out var l)) return new ProfilerRecorder[0]; var r = new ProfilerRecorder[l.Count]; for (int i = 0; i < l.Count; i++) { r[i] = new ProfilerRecorder(l[i], 1, ProfilerRecorderOptions.Default); r[i].Start(); } return r; };
            System.Func<ProfilerRecorder[], long> Val = rs => { long v = 0; foreach (var r in rs) if (r.Valid && r.LastValue > v) v = r.LastValue; return v; };

            var phases = new (string name, System.Action setup)[]
            {
                ("A factory only", () => { }),
                ("B + 400 swarm (instanced)", () => SpawnSwarm(false)),
                ("C + 40 raiders (skinned)", () => { SpawnBig(true); foreach (var g in giants) Destroy(g.t.gameObject); giants.Clear(); }),
                ("D FULL: + 3 giants (skinned)", () => SpawnBig(true)),
                ("E full, horde casts no shadows", () => SetShadows(false)),
                ("F full, no bones (same meshes, static)", () => { SetShadows(true); SpawnBig(false); }),
                ("G full, swarm as 400 GameObjects", () => { SpawnBig(true); SpawnSwarm(true); }),
                ("H full, swarm not drawn (sim-free stand-ins)", () => ClearSwarm()),
                ("I game sim: 400 real Swarm + 40 real raiders, no stand-ins", () => { ClearBig(); SpawnReal(); }),
            };
            foreach (var (name, setup) in phases)
            {
                setup();
                for (int i = 0; i < WARM; i++) yield return null;
                var recs = new ProfilerRecorder[Markers.Length][]; var crec = new ProfilerRecorder[Counters.Length][];
                for (int i = 0; i < Markers.Length; i++) recs[i] = Rec(Markers[i]);
                for (int i = 0; i < Counters.Length; i++) crec[i] = Rec(Counters[i]);
                var sums = new double[Markers.Length]; var ok = new bool[Markers.Length]; var cs = new double[Counters.Length]; var cok = new bool[Counters.Length];
                var dts = new List<float>(); int gc0 = System.GC.CollectionCount(0);
                yield return null;
                for (int f = 0; f < FRAMES; f++)
                {
                    yield return null;
                    dts.Add(Time.unscaledDeltaTime * 1000f);
                    for (int i = 0; i < Markers.Length; i++) { long v = Val(recs[i]); if (v > 0) { ok[i] = true; sums[i] += v / 1e6; } }
                    for (int i = 0; i < Counters.Length; i++) { long v = Val(crec[i]); if (v > 0) { cok[i] = true; cs[i] += v; } }
                }
                foreach (var rs in recs) foreach (var r in rs) r.Dispose(); foreach (var rs in crec) foreach (var r in rs) r.Dispose();
                dts.Sort(); double mean = 0; foreach (var d in dts) mean += d; mean /= dts.Count;
                int vis = 0, tot = 0; foreach (var b in giants) { tot++; if (b.rend.isVisible) vis++; } foreach (var b in raiders) { tot++; if (b.rend.isVisible) vis++; }
                sb.Append($"  {name}: frame ms mean {mean:0.00}, p50 {dts[dts.Count / 2]:0.00}, p95 {dts[(int)(dts.Count * 0.95f)]:0.00}, max {dts[dts.Count - 1]:0.00} ({1000.0 / mean:0} fps); gen0 GCs {System.GC.CollectionCount(0) - gc0}");
                if (tot > 0) sb.Append($"; big bodies on screen {vis}/{tot}");
                if (name.StartsWith("I")) sb.Append($"; live: swarm {Swarm.Count}, raiders {Gleaner.All.Count}");
                sb.Append("\n    ms:");
                for (int i = 0; i < Markers.Length; i++) sb.Append($" {Short[i]} {(ok[i] ? (sums[i] / dts.Count).ToString("0.00") : "n/a")};");
                sb.Append("\n    per frame:");
                for (int i = 0; i < Counters.Length; i++) sb.Append($" {CShort[i]} {(cok[i] ? (cs[i] / dts.Count).ToString("0") : "n/a")};");
                sb.Append('\n');
                Last = sb.ToString();
            }
            ClearBig(); ClearSwarm(); ClearReal();
            QualitySettings.vSyncCount = vs; Application.targetFrameRate = fr; Knobs.Reload();
            if (cam) { cam.transform.SetPositionAndRotation(camPos, camRot); cam.orthographic = ortho; cam.fieldOfView = fov; }
            if (IsoCamera.I) IsoCamera.I.enabled = isoWas;
            Last = sb.ToString();
            try { System.IO.File.WriteAllText(outPath, Last); } catch (System.Exception e) { Last += "  (could not write " + outPath + ": " + e.Message + ")\n"; }
            Done = true;
            if (quitWhenDone) Application.Quit();
        }

        // the game's own units, for the sim cost: real Swarm (its tick and its instanced draw) and real raiders (Gleaner AI, primitives)
        void SpawnReal()
        {
            Swarm.SpawnBlob(SwarmN, centre + new Vector3(0f, 0f, 30f), 14f, centre, false, -1);
            for (int i = 0; i < RaiderN; i++)
            {
                float a = i * Mathf.PI * 2f / RaiderN;
                Gleaner.Make(centre + new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * 26f, i % 4, i % 4 == 0, false, i % 4 == 1, false, i % 4 == 2);
            }
        }
        void ClearReal() { Swarm.Clear(); foreach (var g in Gleaner.All.ToArray()) if (g) Destroy(g.gameObject); }

        // ---------------- the factory (keep in step with StressRun.Build / tools/bot/stress.cs) ----------------
        readonly List<BeltTile> feeds = new List<BeltTile>(), drains = new List<BeltTile>(), belts = new List<BeltTile>();
        void LateUpdate()
        {
            foreach (var bt in feeds) { var from = bt.origin - Grid.Dirs[bt.dir]; if (bt.CanTake(OreType.Iron, from)) bt.Take(OreType.Iron, from); }
            foreach (var bt in drains) if (bt.items.Count > 0) bt.Drain();
        }

        string BuildFactory()
        {
            int W = 62, H = ROWS * 3 + 2;
            var O = new Vector2Int(int.MinValue, 0);
            for (int z = 40; z < 400 && O.x == int.MinValue; z += 6)
                for (int x = -W / 2; x > -W / 2 - 60 && O.x == int.MinValue; x -= 10)
                {
                    var c = new Vector2Int(x + 30, -z - H); bool free = true;
                    for (int i = -1; i <= W && free; i++) for (int j = -1; j <= H && free; j++) if (!Grid.Free(c + new Vector2Int(i, j))) free = false;
                    if (free) O = c;
                }
            if (O.x == int.MinValue) return "  FACTORY FAIL: no free patch\n";
            System.Func<int, int, Vector2Int> T = (x, y) => O + new Vector2Int(x, y);
            var parent = new GameObject("HordeFactory").transform;
            int machines = 0;
            for (int col = 0; col < 2; col++)
                for (int r = 0; r < ROWS; r++)
                {
                    int bx = col * 31, y = r * 3;
                    if (col == 0)
                    {
                        var dep = Deposit.Make(T(bx, y), 2, OreType.Iron, 1f, parent);
                        Drill.Place(dep); machines++;
                        Inserter.Make(T(bx + 2, y), 1); machines++;
                        for (int i = 0; i < LANE - 1; i++) belts.Add(BeltTile.Make(T(bx + 3 + i, y), 1));
                        Inserter.Make(T(bx + 2 + LANE, y), 1); machines++;
                        Smelter.Make(T(bx + 3 + LANE, y - 1), 1); machines++; // PF-4: 2 x 2, its mouth is (bx+5+LANE, y)
                        belts.Add(BeltTile.Make(T(bx + 5 + LANE, y), 1));
                        Inserter.Make(T(bx + 6 + LANE, y), 1); machines++;
                        Chest.Make(T(bx + 7 + LANE, y));
                    }
                    else
                    {
                        var lane = new List<BeltTile>();
                        for (int i = 0; i < LANE - 1; i++) lane.Add(BeltTile.Make(T(bx + 3 + i, y), 1));
                        var dr = BeltTile.Make(T(bx + 2 + LANE, y), 1);
                        belts.AddRange(lane); belts.Add(dr); feeds.Add(lane[0]); drains.Add(dr);
                        for (int k = 0; k < 3; k++) { int x = bx + 7 + k * 5; Inserter.Make(T(x, y + 1), 0); machines++; Chest.Make(T(x, y + 2)); }
                    }
                }
            Belts.Ensure();
            for (int pass = 0; pass < 8; pass++)
                foreach (var bt in belts) { var from = bt.origin - Grid.Dirs[bt.dir]; while (bt.CanTake(OreType.Iron, from)) bt.Take(OreType.Iron, from); }
            int needs = 0, powered = 0;
            foreach (var b in Grid.all) if (Power.Needs(b)) { needs++; if (Power.At(b) > 0.5f) powered++; }
            var mid = Grid.ToWorld(T(W / 2, H / 2)); centre = new Vector3(mid.x, 0f, mid.z);
            return $"  factory: {belts.Count} belts, {machines} machines, {Grid.all.Count} buildings; {needs} need power, {powered} powered; the horde stands on it; the player stays at the engine\n";
        }
    }
}
