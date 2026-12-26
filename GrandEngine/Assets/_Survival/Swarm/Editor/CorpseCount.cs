using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using GE.Survival.Core;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Profiling;
using UnityEngine.Rendering;
using Debug = UnityEngine.Debug;

namespace GE.Survival.Swarm.EditorTools
{
    // CORPSE-COUNT-1 (Lead 12-26): how many dead machines can lie in view. A measurement only: its own empty field, nothing of the raid is changed.
    //   -executeMethod GE.Survival.Swarm.EditorTools.CorpseCount.RunAndQuit [-ccOnly swarm|charger] [-ccMax n] [-ccPart count|walk|charge|real|loot]
    // Forms: a = ragdoll left live (it falls, then sleeps); b = frozen, its GameObjects kept; bi = frozen, parts drawn instanced as the game draws
    // its machines; c = frozen, one mesh for each pile of bodies within 3 m; biH / cH = the same with stand-in meshes as heavy as real models.
    // Every frozen form keeps one box collider and one entry a body, so each can be looted alone.
    public static partial class CorpseCount
    {
        const string OutDir = "../reports/swarm-corpses/corpse-count-1";
        static readonly List<string> csv = new List<string>(); static readonly List<string> log = new List<string>(); static int excs; static double born;
        static string Arg(string n, string d = "") { var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, n); return i >= 0 && i + 1 < a.Length ? a[i + 1] : d; }
        static void Say(string s) { log.Add(s); Debug.Log("CORPSE " + s); File.WriteAllLines(OutDir + "/facts" + Arg("-ccTag") + ".txt", log); if (csv.Count > 1) File.WriteAllLines(OutDir + "/count" + Arg("-ccTag") + ".csv", csv); }

        public static void RunAndQuit()
        {
            Directory.CreateDirectory(OutDir); born = EditorApplication.timeSinceStartup;
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var h = new GameObject("Corpse field").AddComponent<SwarmHost>(); h.EditorSet(AssetDatabase.LoadAssetAtPath<ValleySettings>("Assets/_Survival/Settings/ValleySettings.asset"));
            Application.logMessageReceived += (m, s, t) => { if (t == LogType.Exception) { excs++; log.Add("EXCEPTION " + m + " " + s); } };
            EditorApplication.update += Step; EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static bool begun, over;
        static void Step()
        {
            if (EditorApplication.timeSinceStartup - born > 5400) { Say("TIMEOUT"); EditorApplication.Exit(2); }
            if (over) { EditorApplication.update -= Step; Say($"RESULT done, exceptions {excs}"); EditorApplication.Exit(excs == 0 ? 0 : 1); return; }
            if (excs > 0 && begun) { over = true; return; }
            if (begun || !EditorApplication.isPlaying) return; host = Object.FindAnyObjectByType<SwarmHost>(); if (!host || !host.Ready) return;
            begun = true; host.StartCoroutine(All());
        }

        // ---------------- the field, the camera, the look ----------------
        static SwarmHost host; static Camera cam; static RenderTexture rt; static Texture2D px, shot; static Material mat; static float ground;
        const float CamX = 42f;
        static void Setup()
        {
            Physics.simulationMode = SimulationMode.Script; QualitySettings.vSyncCount = 0; Application.targetFrameRate = -1;
            host.GetComponent<WalkerInput>().enabled = false; cam = host.Camera.GetComponent<Camera>(); host.Camera.enabled = false; cam.enabled = false;
            var look = Object.FindAnyObjectByType<SurvivalLook>(); var L = look.Settings; // a white day, clear enough that every body is drawn (the crash world's fog would hide the far ones)
            L.sky = new Color(0.62f, 0.66f, 0.70f); L.fogStart = 20f; L.fogEnd = 260f; L.sunIntensity = 0.9f; L.ambient = 0.75f; L.exposure = 0f; L.bloom = 0.3f; look.Apply();
            rt = new RenderTexture(1920, 1080, 32, RenderTextureFormat.ARGB32); rt.Create(); cam.targetTexture = rt; cam.farClipPlane = 265f; cam.fieldOfView = 60f; cam.aspect = 16f / 9f;
            px = new Texture2D(1, 1, TextureFormat.RGBA32, false); shot = new Texture2D(1920, 1080, TextureFormat.RGB24, false);
            ground = host.Ground.SurfaceHeight(100f, 0f); cam.transform.SetPositionAndRotation(new Vector3(CamX, ground + 3f, 0f), Quaternion.Euler(6f, 90f, 0f));
            mat = new Material(Shader.Find("Universal Render Pipeline/Lit")) { enableInstancing = true }; mat.SetColor("_BaseColor", new Color(0.09f, 0.09f, 0.095f)); mat.SetFloat("_Smoothness", 0.15f); // the game's dead colour
            host.Player.Place(new Vector3(20f, 0f, -70f), 90f);
        }
        static void Shot(string name)
        {
            draw?.Invoke(); cam.Render(); var was = RenderTexture.active; RenderTexture.active = rt; shot.ReadPixels(new Rect(0, 0, 1920, 1080), 0, 0); shot.Apply(); RenderTexture.active = was;
            File.WriteAllBytes($"{OutDir}/{name}.png", shot.EncodeToPNG());
        }

        // ---------------- the two machines, by the game's own sizes ----------------
        sealed class Kind { public string Name; public float Grid, PileGrid, Mass, LegMass; public int PileN; public Vector3 Body, Leg; public Vector3[] Hips; public (string n, Vector3 at, Vector3 size, bool ball)[] Extra; public Mesh BodyM, LegM; public Mesh[] ExtraM; public Mesh BodyH, LegH; public Mesh[] ExtraH; }
        static Kind MakeKind(string name)
        {
            var k = new Kind { Name = name };
            if (name == "swarm")
            {
                var s = new SwarmSettings(); var b = s.bodyM * s.size; k.Body = new Vector3(b.y, b.z, b.x); k.Leg = new Vector3(0.06f, 0.65f, 0.06f); k.Grid = 2.2f; k.PileGrid = 7f; k.PileN = 25; k.Mass = 40f; k.LegMass = 3f;
                k.Hips = new[] { new Vector3(-0.5f, 0f, 0.38f), new Vector3(0.5f, 0f, 0.38f), new Vector3(-0.5f, 0f, -0.38f), new Vector3(0.5f, 0f, -0.38f) }.Select(h => new Vector3(h.x * b.y * 1.15f, -b.z * 0.3f, h.z * b.x)).ToArray(); k.Extra = new (string, Vector3, Vector3, bool)[0];
            }
            else
            {
                var b = new BreakerSettings().bodyM; k.Body = b; k.Leg = new Vector3(0.28f, 1.1f, 0.28f); k.Grid = 3.2f; k.PileGrid = 7.5f; k.PileN = 5; k.Mass = 600f; k.LegMass = 40f;
                k.Hips = Enumerable.Range(0, 4).Select(i => new Vector3((i % 2 == 0 ? -1f : 1f) * (b.x * 0.5f + 0.16f), -b.y * 0.2f, (i < 2 ? 1f : -1f) * b.z * 0.32f)).ToArray();
                k.Extra = new[] { ("ram", new Vector3(0f, -b.y * 0.08f, b.z * 0.5f + 0.18f), new Vector3(b.x * 1.1f, b.y * 0.8f, 0.36f), false), ("hump", new Vector3(0f, b.y * 0.5f + 0.2f, -0.3f), new Vector3(b.x * 0.6f, 0.4f, b.z * 0.5f), false), ("vent", new Vector3(0f, b.y * 0.4f, b.z * 0.5f + 0.2f), new Vector3(0.6f, 0.36f, 0.3f), true) };
            }
            int q = name == "swarm" ? 7 : 10; k.BodyM = BoxMesh(k.Body, 1); k.LegM = BoxMesh(k.Leg, 1); k.BodyH = BoxMesh(k.Body, q); k.LegH = BoxMesh(k.Leg, q);
            k.ExtraM = k.Extra.Select(e => e.ball ? BallMesh(e.size) : BoxMesh(e.size, 1)).ToArray(); k.ExtraH = k.Extra.Select(e => e.ball ? BallMesh(e.size) : BoxMesh(e.size, q)).ToArray();
            int T(Mesh m) => (int)(m.GetIndexCount(0) / 3); Say($"{name}: body {k.Body}, leg {k.Leg}, parts {5 + k.Extra.Length}, {T(k.BodyM) + 4 * T(k.LegM) + k.ExtraM.Sum(T)} triangles a body as now; the heavy stand-in {T(k.BodyH) + 4 * T(k.LegH) + k.ExtraH.Sum(T)}");
            return k;
        }
        static Mesh BoxMesh(Vector3 size, int q)
        {
            var v = new List<Vector3>(); var n = new List<Vector3>(); var u = new List<Vector2>(); var t = new List<int>();
            foreach (var d in new[] { Vector3.up, Vector3.down, Vector3.left, Vector3.right, Vector3.forward, Vector3.back })
            {
                var a = new Vector3(d.y, d.z, d.x); var b = Vector3.Cross(d, a); int s = v.Count;
                for (int j = 0; j <= q; j++) for (int i = 0; i <= q; i++) { float x = i / (float)q, y = j / (float)q; v.Add(Vector3.Scale(d * 0.5f + a * (x - 0.5f) + b * (y - 0.5f), size)); n.Add(d); u.Add(new Vector2(x, y)); }
                for (int j = 0; j < q; j++) for (int i = 0; i < q; i++) { int p = s + j * (q + 1) + i; t.AddRange(new[] { p, p + 1, p + q + 2, p, p + q + 2, p + q + 1 }); }
            }
            var m = new Mesh(); m.SetVertices(v); m.SetNormals(n); m.SetUVs(0, u); m.SetTriangles(t, 0); m.RecalculateTangents(); m.RecalculateBounds(); return m;
        }
        static Mesh BallMesh(Vector3 size)
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Sphere); var m = Object.Instantiate(g.GetComponent<MeshFilter>().sharedMesh); Object.DestroyImmediate(g);
            m.SetVertices(m.vertices.Select(p => Vector3.Scale(p, size)).ToList()); m.RecalculateBounds(); return m;
        }

        // ---------------- a body ----------------
        sealed class Dead { public GameObject Root; public Transform Body; public Transform[] Legs; public Matrix4x4[] M; public BoxCollider Col; public Vector3 At; }
        static Transform holder;
        static GameObject Vis(string n, Mesh m, Transform p, Vector3 at) { var g = new GameObject(n); g.transform.SetParent(p, false); g.transform.localPosition = at; g.AddComponent<MeshFilter>().sharedMesh = m; g.AddComponent<MeshRenderer>().sharedMaterial = mat; return g; }
        static Dead Ragdoll(Kind k, Vector3 at, Quaternion rot, Vector3 spin)
        {
            var d = new Dead { Root = new GameObject("dead " + k.Name) }; d.Root.transform.SetParent(holder, false); d.Root.transform.SetPositionAndRotation(at, rot);
            var b = Vis("body", k.BodyM, d.Root.transform, Vector3.zero); d.Body = b.transform; for (int i = 0; i < k.Extra.Length; i++) Vis(k.Extra[i].n, k.ExtraM[i], b.transform, k.Extra[i].at);
            d.Col = b.AddComponent<BoxCollider>(); d.Col.size = k.Body; var rb = b.AddComponent<Rigidbody>(); rb.mass = k.Mass; rb.maxDepenetrationVelocity = 2f; rb.angularVelocity = spin; d.Legs = new Transform[4];
            for (int i = 0; i < 4; i++)
            {
                var h = k.Hips[i]; float sx = Mathf.Sign(h.x); var tilt = Quaternion.Euler(0f, 0f, sx * (k.Name == "swarm" ? 25f : 3f));
                var g = Vis("leg", k.LegM, d.Root.transform, h + tilt * Vector3.down * (k.Leg.y * 0.5f)); g.transform.localRotation = tilt; d.Legs[i] = g.transform;
                g.AddComponent<BoxCollider>().size = k.Leg; var lr = g.AddComponent<Rigidbody>(); lr.mass = k.LegMass; lr.maxDepenetrationVelocity = 2f;
                var j = g.AddComponent<CharacterJoint>(); j.connectedBody = rb; j.anchor = new Vector3(0f, k.Leg.y * 0.5f, 0f); j.axis = Vector3.right; j.swingAxis = Vector3.forward;
                j.lowTwistLimit = new SoftJointLimit { limit = -50f }; j.highTwistLimit = new SoftJointLimit { limit = 50f }; j.swing1Limit = new SoftJointLimit { limit = 45f }; j.swing2Limit = new SoftJointLimit { limit = 20f };
            }
            return d;
        }
        static readonly List<Dead> all = new List<Dead>();
        static void Clear() { draw = null; if (holder) Object.DestroyImmediate(holder.gameObject); foreach (var m in made) Object.DestroyImmediate(m); made.Clear(); all.Clear(); cells.Clear(); piles.Clear(); holder = new GameObject("dead").transform; }
        static readonly List<Mesh> made = new List<Mesh>();
        static List<Vector3> Places(float grid, int n, System.Random r, float jit)
        {   // the nearest n squares inside the picture, on the flat east of the plateau
            var l = new List<Vector3>(); for (float x = 49f; x < 199f; x += grid) for (float z = -88f; z < 88f; z += grid) if (Mathf.Abs(z) < (x - CamX) * 0.97f - 1f) l.Add(new Vector3(x + ((float)r.NextDouble() - 0.5f) * jit, ground, z + ((float)r.NextDouble() - 0.5f) * jit));
            var o = new Vector3(CamX, ground, 0f); l = l.OrderBy(p => (p - o).sqrMagnitude).ToList(); if (l.Count < n) Say($"PLACES short: {l.Count} of {n}"); return l.Take(n).ToList();
        }
        static void Drop(Kind k, int n, bool heap, int seed)
        {
            var r = new System.Random(seed); float R() => (float)r.NextDouble();
            if (!heap) { foreach (var p in Places(k.Grid, n, r, k.Grid * 0.35f)) all.Add(Ragdoll(k, p + Vector3.up * (k.Name == "swarm" ? 0.9f : 1.3f), Quaternion.Euler(0f, R() * 360f, 0f), new Vector3(R() - 0.5f, R() - 0.5f, R() - 0.5f) * 8f)); return; }
            int per = k.PileN; var c = Places(k.PileGrid, Mathf.CeilToInt(n / (float)per), r, 0.6f);
            for (int i = 0; i < n; i++)
            {
                int j = i % per; Vector3 off; float up;
                if (k.Name == "swarm") { float a = j * 90f + (j / 4) * 40f; off = Quaternion.Euler(0f, a, 0f) * Vector3.forward * 0.95f; up = 0.9f + (j / 4) * 1.1f; } else { off = Quaternion.Euler(0f, j * 137f, 0f) * Vector3.forward * 0.8f; up = 1.3f + j * 2.6f; }
                all.Add(Ragdoll(k, c[i / per] + off + Vector3.up * up, Quaternion.Euler(0f, R() * 360f, 0f), new Vector3(R() - 0.5f, R() - 0.5f, R() - 0.5f) * 4f));
            }
        }
        static int Awake() => all.Count(d => d.Root && d.Root.GetComponentsInChildren<Rigidbody>().Any(b => !b.IsSleeping()));
        static float Sim() { var w = Stopwatch.StartNew(); Physics.Simulate(0.02f); return (float)w.Elapsed.TotalMilliseconds; }

        // ---------------- the frozen forms ----------------
        static System.Action draw; static readonly Dictionary<Vector2Int, (List<Matrix4x4>[] m, Bounds b)> cells = new Dictionary<Vector2Int, (List<Matrix4x4>[], Bounds)>();
        static readonly List<(GameObject go, List<Dead> who)> piles = new List<(GameObject, List<Dead>)>();
        static Mesh[] PartMeshes(Kind k, bool heavy) => new[] { heavy ? k.BodyH : k.BodyM, heavy ? k.LegH : k.LegM }.Concat(heavy ? k.ExtraH : k.ExtraM).ToArray();
        static void Freeze(Kind k)
        {
            foreach (var d in all)
            {
                foreach (var j in d.Root.GetComponentsInChildren<CharacterJoint>()) Object.DestroyImmediate(j);
                foreach (var b in d.Root.GetComponentsInChildren<Rigidbody>()) Object.DestroyImmediate(b);
                foreach (var l in d.Legs) Object.DestroyImmediate(l.GetComponent<BoxCollider>());
                d.At = d.Body.position; d.M = new[] { d.Body.localToWorldMatrix }.Concat(d.Legs.Select(l => l.localToWorldMatrix)).Concat(k.Extra.Select(e => d.Body.localToWorldMatrix * Matrix4x4.Translate(e.at))).ToArray();
            }
            Physics.SyncTransforms();
        }
        static int Kindof(int part) => part == 0 ? 0 : part < 5 ? 1 : part - 3; // the mesh a part uses: body, leg, extras
        static void Strip()
        {   // the pictures go, one empty object with the box stays a body
            foreach (var d in all) { var g = new GameObject("dead (loot)"); g.transform.SetParent(holder, false); g.transform.SetPositionAndRotation(d.Body.position, d.Body.rotation); var c = g.AddComponent<BoxCollider>(); c.size = d.Col.size; Object.DestroyImmediate(d.Root); d.Root = g; d.Body = g.transform; d.Col = c; }
            Physics.SyncTransforms();
        }
        static void Instanced(Kind k, bool heavy)
        {
            cells.Clear(); var ms = PartMeshes(k, heavy);
            foreach (var d in all)
            {
                var key = new Vector2Int(Mathf.FloorToInt(d.At.x / 32f), Mathf.FloorToInt(d.At.z / 32f)); if (!cells.TryGetValue(key, out var c)) c = (ms.Select(_ => new List<Matrix4x4>()).ToArray(), new Bounds(d.At, Vector3.zero));
                var b = c.b; b.Encapsulate(new Bounds(d.At, Vector3.one * 5f)); for (int i = 0; i < d.M.Length; i++) c.m[Kindof(i)].Add(d.M[i]); cells[key] = (c.m, b);
            }
            draw = () => { foreach (var c in cells.Values) for (int i = 0; i < ms.Length; i++) for (int s = 0; s < c.m[i].Count; s += 500) Graphics.RenderMeshInstanced(new RenderParams(mat) { worldBounds = c.b, shadowCastingMode = ShadowCastingMode.On, receiveShadows = true }, ms[i], 0, c.m[i], Mathf.Min(500, c.m[i].Count - s), s); };
        }
        static Mesh PileMesh(Kind k, List<Dead> who, Vector3 o, bool heavy)
        {
            var ms = PartMeshes(k, heavy); var back = Matrix4x4.Translate(-o); var ci = new List<CombineInstance>();
            foreach (var d in who) for (int i = 0; i < d.M.Length; i++) ci.Add(new CombineInstance { mesh = ms[Kindof(i)], transform = back * d.M[i] });
            var m = new Mesh { indexFormat = IndexFormat.UInt32 }; m.CombineMeshes(ci.ToArray(), true, true); m.UploadMeshData(true); made.Add(m); return m;
        }
        static (float mean, float worst) Merge(Kind k, bool heavy)
        {
            draw = null; foreach (var p in piles) Object.DestroyImmediate(p.go); foreach (var m in made) Object.DestroyImmediate(m); made.Clear(); piles.Clear();
            var left = new HashSet<Dead>(all); float sum = 0f, worst = 0f; var by = new Dictionary<Vector2Int, List<Dead>>(); foreach (var d in all) { var key = new Vector2Int(Mathf.FloorToInt(d.At.x / 3f), Mathf.FloorToInt(d.At.z / 3f)); if (!by.TryGetValue(key, out var l)) by[key] = l = new List<Dead>(); l.Add(d); }
            foreach (var d in all)
            {
                if (!left.Contains(d)) continue; var who = new List<Dead>(); var kx = Mathf.FloorToInt(d.At.x / 3f); var kz = Mathf.FloorToInt(d.At.z / 3f);
                for (int a = -1; a <= 1; a++) for (int b = -1; b <= 1; b++) if (by.TryGetValue(new Vector2Int(kx + a, kz + b), out var l)) foreach (var e in l) if (left.Contains(e) && new Vector2(e.At.x - d.At.x, e.At.z - d.At.z).sqrMagnitude <= 9f) who.Add(e);
                foreach (var e in who) left.Remove(e); var w = Stopwatch.StartNew(); var g = Vis("pile", PileMesh(k, who, d.At, heavy), holder, d.At); float ms = (float)w.Elapsed.TotalMilliseconds; sum += ms; worst = Mathf.Max(worst, ms); piles.Add((g, who));
            }
            return (sum / Mathf.Max(1, piles.Count), worst);
        }

        // ---------------- the clock ----------------
        struct Got { public float Cpu, Pic, P95, Step, MemMB, GfxMB; }
        static float Med(List<float> l) { l.Sort(); return l[l.Count / 2]; }
        static float memBase, gfxBase;
        static (float, float) Mem() { System.GC.Collect(); System.GC.WaitForPendingFinalizers(); return (Profiler.GetTotalAllocatedMemoryLong() / 1048576f, Profiler.GetAllocatedMemoryForGraphicsDriver() / 1048576f); }
        static Got got;
        static IEnumerator Measure()
        {
            var cpu = new List<float>(); var pic = new List<float>(); var stp = new List<float>();
            for (int i = 0; i < 160; i++)
            {
                yield return null; var w = Stopwatch.StartNew(); draw?.Invoke(); cam.Render(); float a = (float)w.Elapsed.TotalMilliseconds; // the main thread's share: lists + the picture asked for
                var was = RenderTexture.active; RenderTexture.active = rt; px.ReadPixels(new Rect(0, 0, 1, 1), 0, 0); RenderTexture.active = was; float b = (float)w.Elapsed.TotalMilliseconds; // and till the card has finished it
                float s = Sim(); if (i < 12) continue; cpu.Add(a); pic.Add(b); stp.Add(s);
            }
            var m = Mem(); got = new Got { Cpu = Med(cpu), Pic = Med(pic), Step = Med(stp), MemMB = m.Item1 - memBase, GfxMB = m.Item2 - gfxBase }; pic.Sort(); got.P95 = pic[(int)(pic.Count * 0.95f)];
        }
        static float basePic, baseCpu;
        static void Row(Kind k, string lay, int n, string form, string note)
        {
            csv.Add(string.Join(",", k.Name, lay, n, form, got.Cpu.ToString("0.00"), got.Pic.ToString("0.00"), (got.Pic - basePic).ToString("0.00"), got.P95.ToString("0.00"), got.Step.ToString("0.000"), got.MemMB.ToString("0.0"), got.GfxMB.ToString("0.0"), note));
            Say($"{k.Name,-7} {lay,-6} {n,4} {form,-4}: picture {got.Pic:0.00} ms (+{got.Pic - basePic:0.00}; main thread {got.Cpu:0.00}; 95% {got.P95:0.00}), physics step {got.Step:0.000} ms, memory +{got.MemMB:0.0} MB, card +{got.GfxMB:0.0} MB {note}");
        }

        static IEnumerator All()
        {
            Setup(); yield return null; yield return null; var part = Arg("-ccPart", "count"); var only = Arg("-ccOnly"); int max = int.Parse(Arg("-ccMax", "1600"));
            Say($"{SystemInfo.processorType} | {SystemInfo.graphicsDeviceName} | {SystemInfo.systemMemorySize / 1024} GB | {SystemInfo.graphicsDeviceType} | {rt.width}x{rt.height} | quality {QualitySettings.names[QualitySettings.GetQualityLevel()]} | editor in batch | part {part}");
            foreach (var name in new[] { "swarm", "charger" })
            {
                if (only != "" && only != name) continue; var k = MakeKind(name);
                if (part == "count") yield return Counts(k, max); else if (part == "walk") yield return Walks(k); else if (part == "real") yield return Real(k); else if (part == "loot") yield return Loot(k); else yield return Charge(k);
            }
            EndReal(); over = true;
        }
        static IEnumerator Counts(Kind k, int max)
        {
            if (csv.Count == 0) csv.Add("machine,layout,bodies,form,main_ms,picture_ms,added_ms,p95_ms,physics_step_ms,memory_mb,card_mb,note");
            Clear(); var mb = Mem(); memBase = mb.Item1; gfxBase = mb.Item2; for (int i = 0; i < 3; i++) yield return Measure(); basePic = got.Pic; baseCpu = got.Cpu; Row(k, "-", 0, "none", "");
            foreach (bool heap in new[] { false, true }) foreach (int n in new[] { 50, 100, 200, 400, 800, 1600 })
            {
                if (n > max) continue; string lay = heap ? "heaped" : "spread"; Clear(); yield return null; yield return Resources.UnloadUnusedAssets(); var m0 = Mem(); memBase = m0.Item1; gfxBase = m0.Item2;
                Drop(k, n, heap, 100 + n); Physics.SyncTransforms(); var fall = new List<float>(); int steps = 0, awake = n;
                while (steps < 750) { float s = Sim(); if (steps < 100) fall.Add(s); steps++; if (steps % 25 == 0) { awake = Awake(); if (awake == 0) break; yield return null; } }
                float fallMax = fall.Max(), fallMed = Med(fall); yield return Measure(); Row(k, lay, n, "a", $"falling: step {fallMed:0.00} ms (worst {fallMax:0.00}); {(awake == 0 ? "all asleep" : awake + " still awake")} after {steps * 0.02f:0.0} s"); if (n == 400) Shot($"{k.Name}_{lay}_{n}_a");
                Freeze(k); yield return Measure(); Row(k, lay, n, "b", ""); if (n == 400) Shot($"{k.Name}_{lay}_{n}_b");
                Strip(); Instanced(k, false); yield return Measure(); Row(k, lay, n, "bi", $"{cells.Count} squares"); if (n == 400 || n == 1600) Shot($"{k.Name}_{lay}_{n}_bi");
                Instanced(k, true); yield return Measure(); Row(k, lay, n, "biH", "");
                var t = Merge(k, false); yield return Measure(); Row(k, lay, n, "c", $"{piles.Count} piles, up to {piles.Max(p => p.who.Count)} bodies; one pile's mesh made in {t.mean:0.00} ms (worst {t.worst:0.00})"); if (n == 400) Shot($"{k.Name}_{lay}_{n}_c");
                t = Merge(k, true); yield return Measure(); Row(k, lay, n, "cH", $"one pile's mesh made in {t.mean:0.00} ms (worst {t.worst:0.00})");
            }
            Clear(); yield return Measure(); Row(k, "-", 0, "none", "again at the end");
        }

        // ---------------- walking ----------------
        static int held, stuckN, freed, jumped; static float wentS, wentM, topM; static readonly List<string> where = new List<string>();
        static readonly float[] turns = { 45f, -45f, 90f, -90f, 135f, -135f, 180f };
        static float Up(Vector3 p) => p.y - ground;
        static IEnumerator Go(float yaw, float s, bool live, bool jump)
        {
            var w = host.Player; w.Yaw = yaw; w.Move = Vector2.up; if (jump && w.Grounded) w.Jump(Mathf.Sqrt(2f * w.Settings.gravity * 0.51f));
            for (float t = 0f; t < s; t += 0.02f) { yield return null; if (live) Physics.Simulate(0.02f); wentS += 0.02f; topM = Mathf.Max(topM, Up(w.transform.position)); }
            w.Move = Vector2.zero;
        }
        static float Flat(Vector3 a, Vector3 b) { a.y = b.y = 0f; return (a - b).magnitude; }
        // straight at yaw for len metres; held = under 0.15 m in a second. Then he does what a player does: turns, and last jumps
        static IEnumerator Lane(Vector3 from, float yaw, float len, bool live, string name)
        {
            var w = host.Player; w.Place(from, yaw); yield return Go(yaw, 0.2f, live, false); var dir = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward; var a = w.transform.position; float t0 = wentS; int guard = 0;
            while (Vector3.Dot(w.transform.position - a, dir) < len && guard++ < 150)
            {
                var p = w.transform.position; yield return Go(yaw, 1f, live, false); if (Flat(p, w.transform.position) >= 0.15f) continue;
                held++; bool ok = false; foreach (var tn in turns) { p = w.transform.position; yield return Go(yaw + tn, 0.8f, live, false); if (Flat(p, w.transform.position) > 0.8f) { ok = true; break; } }
                if (ok) { freed++; continue; }
                foreach (var tn in new[] { 0f, 90f, -90f, 180f }) { p = w.transform.position; yield return Go(yaw + tn, 0.8f, live, true); if (Flat(p, w.transform.position) > 0.8f) { ok = true; break; } }
                if (ok) { jumped++; continue; }
                stuckN++; where.Add($"{name}: STUCK at {w.transform.position}, {Up(w.transform.position):0.00} m up"); w.Place(w.transform.position + dir * 3f, yaw);
            }
            wentM += len; if (guard >= 150) where.Add($"{name}: gave up after 150 tries at {w.transform.position}");
        }
        static void Settle(int most) { for (int i = 0; i < most; i++) { Physics.Simulate(0.02f); if (i % 25 == 24 && Awake() == 0) break; } }
        static IEnumerator Walks(Kind k)
        {
            Time.captureDeltaTime = 0.02f; var w = host.Player;
            foreach (var form in new[] { "live", "box", "none" }) foreach (var lay in new[] { "spread", "heaped", "fell on him" })
            {
                held = stuckN = freed = jumped = 0; wentS = wentM = topM = 0f; where.Clear(); bool live = form == "live"; w.Move = Vector2.zero; w.Place(new Vector3(20f, 0f, -70f), 90f); int free = 0, tries = 0;
                void Form() { if (live) return; Freeze(k); if (form == "none") foreach (var d in all) d.Col.enabled = false; Physics.SyncTransforms(); }
                if (lay != "fell on him")
                {
                    Clear(); Drop(k, lay == "spread" ? 200 : k.PileN * 8, lay == "heaped", 7); Physics.SyncTransforms(); Settle(500); Form(); yield return null;
                    if (lay == "spread") for (int i = 0; i < 9; i++) yield return Lane(new Vector3(47f, 0f, -16f + i * 4f), 90f, 32f, live, "lane " + i);
                    else for (int i = 0; i < 8; i++) { var c = Vector3.zero; foreach (var d in all.Skip(i * k.PileN).Take(k.PileN)) c += d.Body.position / k.PileN; for (int q = 0; q < 2; q++) { float yw = q * 90f + 20f; yield return Lane(c - Quaternion.Euler(0f, yw, 0f) * Vector3.forward * 7f, yw, 14f, live, $"pile {i}"); } }
                    // the controller's own cost: the same small steps among the bodies and on empty snow
                    float Cost(Vector3 a) { w.Place(a, 90f); var cc = w.Controller; var sw = Stopwatch.StartNew(); for (int i = 0; i < 1000; i++) cc.Move(new Vector3(0.02f, -0.02f, 0f)); return (float)sw.Elapsed.TotalMilliseconds; }
                    float c1 = Cost(new Vector3(52f, 0f, 1f)), c0 = Cost(new Vector3(52f, 0f, 75f)); Say($"{k.Name} {lay} {form}: one step of the walker {c1:0.000} us among them, {c0:0.000} us on empty snow".Replace("us", "microseconds"));
                }
                else for (int t = 0; t < 10; t++)
                {
                    Clear(); tries++; var at = new Vector3(70f, 0f, -20f + t * 4f); w.Place(at, 0f); int n = k.Name == "swarm" ? 14 : 4;
                    for (int i = 0; i < n; i++) { float ang = i * 360f / (n > 4 ? 7 : 4) + t * 13f, r = k.Name == "swarm" ? 1.1f : 2.1f; var p = w.transform.position + Quaternion.Euler(0f, ang, 0f) * Vector3.forward * r; p.y = ground + (k.Name == "swarm" ? 0.9f + i / 7 * 1.1f : 1.3f); all.Add(Ragdoll(k, p, Quaternion.Euler(0f, ang + 90f, 0f), Vector3.zero)); }
                    Physics.SyncTransforms(); Settle(300); Form(); yield return null; var a = w.transform.position; bool ok = false; int how = 0;
                    foreach (bool j in new[] { false, true }) { for (int y = 0; y < 8 && !ok; y++) { how++; yield return Go(y * 45f, 3f, live, j); ok = Flat(a, w.transform.position) > 3f; } if (ok) break; }
                    if (ok) free++; else { stuckN++; where.Add($"try {t}: STUCK among them, {Flat(a, w.transform.position):0.00} m in 48 s of trying"); } if (ok && how > 1) where.Add($"try {t}: out after {how} directions{(how > 8 ? " and a jump" : "")}");
                }
                Say($"{k.Name} {lay} {form}: " + (tries > 0 ? $"{free} of {tries} times out by himself, STUCK {stuckN}" : $"{wentM:0} m in {wentS:0} s ({wentM / wentS:0.00} m/s; walk is {w.Settings.walkSpeed:0.0}); held {held} times, out by turning {freed}, by jumping {jumped}, STUCK {stuckN}; highest he stood {topM:0.00} m"));
                foreach (var s in where.Take(12)) Say("   " + s);
                if (form == "box") { cam.transform.SetPositionAndRotation(new Vector3(CamX, ground + 3f, 0f), Quaternion.Euler(6f, 90f, 0f)); }
            }
            Time.captureDeltaTime = 0f;
        }

        // ---------------- a living charger and the dead ----------------
        static IEnumerator Charge(Kind k)
        {
            Time.captureDeltaTime = 0.02f; Physics.simulationMode = SimulationMode.Script; host.Player.Settings = JsonUtility.FromJson<WalkerSettings>(JsonUtility.ToJson(host.Player.Settings));
            foreach (var form in new[] { "nothing in the way", "box", "none" }) for (int t = 0; t < 3; t++)
            {
                Clear(); host.Player.Place(new Vector3(100f, 0f, -20f + t * 20f), -90f); host.Player.Move = Vector2.zero;
                if (form != "nothing in the way") { all.Add(Ragdoll(k, new Vector3(92f, ground + 1.3f, -20f + t * 20f), Quaternion.Euler(0f, 30f + t * 60f, 0f), Vector3.zero)); if (k.Name == "swarm") for (int i = 1; i < 25; i++) all.Add(Ragdoll(k, new Vector3(92f, ground + 0.9f + i / 4 * 1.1f, -20f + t * 20f) + Quaternion.Euler(0f, i * 90f, 0f) * Vector3.forward * 0.95f, Quaternion.Euler(0f, i * 70f, 0f), Vector3.zero)); Physics.SyncTransforms(); Settle(400); Freeze(k); if (form == "none") foreach (var d in all) d.Col.enabled = false; Physics.SyncTransforms(); }
                var b = SwarmBreaker.Make(new Vector3(82f, ground, -20f + t * 20f), Vector3.right); int hits = 0; string seen = ""; for (int i = 0; i < 600; i++) { yield return null; Physics.Simulate(0.02f); if (b.Now.ToString() != seen.Split('>').Last()) seen += (seen == "" ? "" : ">") + b.Now; hits = b.PlayerHits; if (b.Crashes > 0 || hits > 0) break; }
                Say($"charge past a dead {k.Name}{(k.Name == "swarm" ? " heap" : "")} ({form}) {t}: {(b.Crashes > 0 ? $"CRASHED into {b.LastCrash} ({b.LastCrashOn}) after {b.ChargeRan:0.0} m, stunned" : hits > 0 ? "reached the player" : "neither in 12 s")}; {seen}"); Object.DestroyImmediate(b.gameObject);
            }
            Time.captureDeltaTime = 0f;
        }
    }
}
