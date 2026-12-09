using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine.Explore
{
    // TERRAIN-2 (Coder 2): a small natural valley bench, grey and white only. Scene: Scenes/Bench_Valley.unity.
    // The ground comes from ValleyGen (seed: knob valley_seed, or SeedOverride from the stills tool). The player walks the smooth
    // visible surface (mesh collider = V); buildings stand on the hidden shelves (Ground.Y = S), each on a footing block that
    // fills the gap down to the snow. A chest, a drill, a stove and ten belt tiles are placed on the gentle side by a search for a
    // shelf that holds them all level and unburied.
    // Knob ring1_terrain_bench 2: pressing Play in Graybox opens this bench (1 = the TERRAIN-1 terraces; editor only, ships 0).
    // Bench-only workarounds (said in the report, not fixed in the game): the sledge's y and tilt (Sledge.Behind writes y 0) and
    // the drill and stove views (drawn at Building.Centre, y 0) are lifted here every frame.
    [DefaultExecutionOrder(20000)]
    public class ValleyBench : MonoBehaviour
    {
        public static ValleyBench I; public static int SeedOverride; // the stills tool sets this for seed 2
        public ValleyGen G; public Transform Root; public Camera Cam; public bool Ready; public int Seed;
        public Chest Box1; public BurnerDrill Drill; public HomeHeat Stove; public readonly List<BeltTile> Belts = new List<BeltTile>();
        public readonly List<string> Footings = new List<string>(); public string SiteNote = "";
        public Vector3 Start, FactoryAt;
        readonly List<Building> lifted = new List<Building>(); SledgeView sv;

        public float Y(float x, float z) => G.VisY(x, z);

        void Awake()
        {
            I = this;
            Knobs.Reload(); Knobs.Set("ring1_ground_on", 1f); Knobs.Set("ring1_campfire_on", 1f); Ring1.OnForTest = 1;
            Layout.BeginWorld(); GameState.Reset(); Layers.Setup(); Sim.Reset(); Sledge.Reset();
            UnityEngine.Random.InitState(1); GameState.SessionStart = Time.time; Time.timeScale = 1;
            foreach (var c in FindObjectsByType<Camera>(FindObjectsSortMode.None)) Destroy(c.gameObject);
            Seed = SeedOverride > 0 ? SeedOverride : Mathf.Max(1, Knobs.GetI("valley_seed", 1));
            float t0 = Time.realtimeSinceStartup; G = new ValleyGen(Seed); float tg = Time.realtimeSinceStartup - t0;
            Root = new GameObject("Valley").transform;
            var ground = BuildGround(); Rubble(); Walls();
            Debug.Log($"VALLEY seed {Seed}: generated in {tg * 1000f:0} ms, mesh {G.Nx}x{G.Nz} cells of {ValleyGen.Cell} m");
            Ground.Use(G.ShelfY); GrandEngine.Raider4Bench.Raider4Rig.GroundY = p => G.VisY(p.x, p.z);
            var sun = new GameObject("Sun").AddComponent<Light>(); sun.type = LightType.Directional; sun.intensity = 1.1f; sun.shadows = LightShadows.Soft; sun.transform.rotation = Quaternion.Euler(40f, -30f, 0f);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat; RenderSettings.ambientLight = new Color(0.4f, 0.42f, 0.46f);
            Ring1Mood.Make(sun, ground);
            Grid.Clear(); Deposit.All.Clear(); Heat.Points.Clear(); global::GrandEngine.Stove.Stoves.Clear(); OrePatches.Clear();
            new GameObject("Factory").AddComponent<Factory>();
            Fight.Make(); Fight.Quiet = true; Fight.On = true; Fight.Yaw = 0f; Fight.Pitch = Fight.RestPitch;
            float sz = 18f; Start = new Vector3(G.Centre(sz), 0f, sz); Start.y = Y(Start.x, Start.z) + 0.2f;
            var en = Engineer.Make(Start); Engineer.I = en;
            Tech.Reset(); Quick.Reset(); Craft.Queue.Clear(); Craft.T = 0; Tutorial.Off(); Tutorial.Line = ""; Tutorial.HintNow = "";
            Telemetry.Begin(); Power.Reset();
            IsoCamera.BuildZoom = -1f;
            var cam = IsoCamera.Make(en.transform); cam.gameObject.tag = "MainCamera"; Cam = cam.GetComponent<Camera>();
            Bootstrap.PostFx(Cam);
            Builder.Make();
            BuildFactory();
            Sledge.All.Add(new Sledge.Sled { pos = Start - Vector3.forward * Sledge.TowM, hookedBy = en.id }); Sledge.Version++; SledgeView.Make(Root);
            Ready = true;
        }

        void OnDestroy()
        {
            if (I == this) I = null;
            Knobs.Set("ring1_ground_on", 0f); Knobs.Set("ring1_campfire_on", 0f); Ring1.OnForTest = -1; Ground.Clear(); Time.timeScale = 1f;
        }

        static Material Mat(Color c) { var m = new Material(Shader.Find("Universal Render Pipeline/Lit")); m.SetColor("_BaseColor", c); m.SetFloat("_Smoothness", 0.1f); return m; }
        public static readonly Color SnowC = new(0.9f, 0.91f, 0.94f), ScreeC = new(0.42f, 0.42f, 0.44f), RockC = new(0.2f, 0.2f, 0.22f), FootC = new(0.55f, 0.53f, 0.5f);

        // one mesh, three sub-meshes by what the ground is (snow incl. the gully path, scree, rock); the collider is the same mesh
        Renderer BuildGround()
        {
            int nx = G.Nx, nz = G.Nz; var vs = new Vector3[nx * nz];
            for (int j = 0; j < nz; j++) for (int i = 0; i < nx; i++) vs[j * nx + i] = new Vector3(ValleyGen.WX(i), G.V[i, j], ValleyGen.WZ(j));
            var subs = new[] { new List<int>(), new List<int>(), new List<int>() };
            for (int j = 0; j < nz - 1; j++) for (int i = 0; i < nx - 1; i++)
            {
                int k = Mathf.Max(Kd(i, j), Kd(i + 1, j), Kd(i, j + 1), Kd(i + 1, j + 1)); var l = subs[k];
                int a = j * nx + i; l.Add(a); l.Add(a + nx); l.Add(a + 1); l.Add(a + 1); l.Add(a + nx); l.Add(a + nx + 1);
            }
            var m = new Mesh { indexFormat = UnityEngine.Rendering.IndexFormat.UInt32, vertices = vs, subMeshCount = 3 };
            for (int s = 0; s < 3; s++) m.SetTriangles(subs[s], s);
            m.RecalculateNormals(); m.RecalculateBounds();
            var g = new GameObject("Valley ground"); g.transform.SetParent(Root, false);
            g.AddComponent<MeshFilter>().sharedMesh = m; g.AddComponent<MeshCollider>().sharedMesh = m;
            var r = g.AddComponent<MeshRenderer>(); r.sharedMaterials = new[] { Mat(SnowC), Mat(ScreeC), Mat(RockC) };
            return r;
        }
        int Kd(int i, int j) { int k = G.Kind[i, j]; return k == 3 ? 0 : k; }

        Transform Box(string name, Vector3 at, Vector3 size, Color c, bool solid = true, Quaternion? rot = null, Transform parent = null)
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Cube); g.name = name; g.transform.SetParent(parent ? parent : Root, false);
            g.transform.SetPositionAndRotation(at, rot ?? Quaternion.identity); g.transform.localScale = size; g.GetComponent<Renderer>().sharedMaterial = Mat(c);
            if (!solid) Destroy(g.GetComponent<Collider>()); return g.transform;
        }

        // rubble on the scree (no colliders: the player is not snagged by pebbles; the gully is kept clear)
        void Rubble()
        {
            var rng = new System.Random(Seed * 31 + 5); var p = new GameObject("Rubble").transform; p.SetParent(Root, false);
            Material rk = Mat(RockC), sc = Mat(ScreeC); int n = 0;
            for (int tries = 0; tries < 20000 && n < 260; tries++)
            {
                float x = ValleyGen.X0 + (float)rng.NextDouble() * (G.Nx - 1) * ValleyGen.Cell, z = ValleyGen.Z0 + (float)rng.NextDouble() * (G.Nz - 1) * ValleyGen.Cell;
                if (G.KindAt(x, z) != 1 || G.InGully(x, z, 1.5f)) continue;
                float s = 0.3f + (float)(rng.NextDouble() * rng.NextDouble()) * 1.6f;
                var g = GameObject.CreatePrimitive(PrimitiveType.Cube); Destroy(g.GetComponent<Collider>()); g.name = "Boulder"; g.transform.SetParent(p, false);
                g.transform.SetPositionAndRotation(new Vector3(x, G.VisY(x, z) + s * 0.25f, z), Quaternion.Euler((float)rng.NextDouble() * 360f, (float)rng.NextDouble() * 360f, (float)rng.NextDouble() * 360f));
                g.transform.localScale = new Vector3(s, s * 0.7f, s * 0.9f); g.GetComponent<Renderer>().sharedMaterial = rng.Next(3) == 0 ? sc : rk; n++;
            }
        }

        // the world ends at the mesh edge: tall invisible walls a little inside it
        void Walls()
        {
            float x0 = ValleyGen.X0 + 3f, x1 = -ValleyGen.X0 - 3f, z0 = ValleyGen.Z0 + 3f, z1 = ValleyGen.Length - ValleyGen.Z0 - 3f, cx = (x0 + x1) / 2f, cz = (z0 + z1) / 2f;
            foreach (var (c, s) in new[] { (new Vector3(x0, 30f, cz), new Vector3(1f, 80f, z1 - z0)), (new Vector3(x1, 30f, cz), new Vector3(1f, 80f, z1 - z0)), (new Vector3(cx, 30f, z0), new Vector3(x1 - x0, 80f, 1f)), (new Vector3(cx, 30f, z1), new Vector3(x1 - x0, 80f, 1f)) })
            { var w = Box("Edge wall", c, s, Color.black); Destroy(w.GetComponent<Renderer>()); }
        }

        // ---- the factory on the gentle side ----
        // The search, all on snow (not rock, scree or the gully), on the gentle side:
        //   the belt: 10 tiles in a straight +z run on ONE shelf (a contour), the snow nowhere more than BuryM over the shelf;
        //   then the drill (2x2), the chest and the stove, each on its own nearest good spot near the belt (they may sit on other shelves).
        // A spot scores best with a visible footing (gap 0.3..1.2 m). Each footprint must lie on one shelf level.
        const int BeltN = 10; const float BuryM = 0.35f;
        void BuildFactory()
        {
            int ds = Builder.SizeOf(BKind.Drill); var taken = new HashSet<Vector2Int>();
            int bx = 0, bz = 0; float best = -1f;
            for (int z = 25; z < 170; z++) for (int x = -70; x <= 70; x++)
            {
                G.Sides(x, z, out float dg, out _); if (dg < 4f || dg > 26f || Mathf.Abs(z - G.GullyZ) < 25f) continue;
                float s0 = G.ShelfY(x, z); if (s0 < 0.5f) continue;
                float sc = 0f; bool ok = true;
                for (int i = 0; i < BeltN && ok; i++) { if (!Fits(new Vector2Int(x, z + i), 1, out float gap)) ok = false; else sc += Score(gap); if (Mathf.Abs(G.ShelfY(x, z + i) - s0) > 0.01f) ok = false; }
                if (ok && sc > best) { best = sc; bx = x; bz = z; }
            }
            if (best < 0f) { SiteNote = "NO BELT SITE FOUND: nothing placed"; Debug.Log("VALLEY factory: " + SiteNote); return; }
            float sy = G.ShelfY(bx, bz); SiteNote = $"belt run ({bx},{bz})..({bx},{bz + BeltN - 1}) on the shelf at {sy:0.00} m (gentle step {G.GentleStep:0.00})";
            for (int i = 0; i < BeltN; i++) { var t = new Vector2Int(bx, bz + i); Belts.Add(BeltTile.Make(t, 0)); Footing("belt " + i, t, 1); Take(taken, t, 1); }
            int down = G.GentleSide > 0 ? -1 : 1;
            var dro = Spot(new Vector2(bx + down * 2f, bz), ds, taken); var cho = Spot(new Vector2(bx, bz + BeltN + 1), 1, taken); var sto = Spot(new Vector2(bx + down * 4f, bz + BeltN / 2), 1, taken);
            if (dro.x != int.MinValue)
            {
                var patch = new OrePatch(OreType.Iron, dro.x, dro.y, ds, ds, 400); for (int i = 0; i < patch.amt.Length; i++) patch.amt[i] = 400; OrePatches.All.Add(patch); OrePatchView.Make(Root);
                Drill = BurnerDrill.Make(dro, 0, false); Footing("drill", dro, ds); lifted.Add(Drill);
            }
            if (cho.x != int.MinValue) { Box1 = Chest.Make(cho); Footing("chest", cho, 1); }
            if (sto.x != int.MinValue) { Stove = HomeHeat.Make(sto); Footing("stove", sto, 1); lifted.Add(Stove); }
            FactoryAt = Grid.ToWorld(new Vector2Int(bx, bz + BeltN / 2));
            Debug.Log("VALLEY factory: " + SiteNote + "; footings: " + string.Join("; ", Footings));
        }
        static float Score(float gap) => gap < 0.3f ? gap : gap <= 1.2f ? 1f : 1.2f - (gap - 1.2f);
        static void Take(HashSet<Vector2Int> t, Vector2Int o, int n) { for (int a = -1; a <= n; a++) for (int b = -1; b <= n; b++) t.Add(o + new Vector2Int(a, b)); }
        // the best spot for an n x n footprint within 9 m of `near` (score minus 0.08 a metre away)
        Vector2Int Spot(Vector2 near, int n, HashSet<Vector2Int> taken)
        {
            var bestO = new Vector2Int(int.MinValue, 0); float best = float.MinValue;
            for (int z = Mathf.RoundToInt(near.y) - 9; z <= Mathf.RoundToInt(near.y) + 9; z++) for (int x = Mathf.RoundToInt(near.x) - 9; x <= Mathf.RoundToInt(near.x) + 9; x++)
            {
                var o = new Vector2Int(x, z); bool free = true;
                for (int a = 0; a < n && free; a++) for (int b = 0; b < n && free; b++) if (taken.Contains(o + new Vector2Int(a, b))) free = false;
                if (!free || !Fits(o, n, out float gap)) continue;
                float sc = Score(gap) - 0.08f * Vector2.Distance(near, new Vector2(x, z)); if (sc > best) { best = sc; bestO = o; }
            }
            if (bestO.x != int.MinValue) Take(taken, bestO, n);
            return bestO;
        }
        // one shelf level under the whole footprint, all snow, the snow not over the shelf by more than BuryM, the gap under 1.6 m
        bool Fits(Vector2Int o, int n, out float gap)
        {
            var r = new Rect(o.x - 0.5f, o.y - 0.5f, n, n); G.Under(r, out float vMin, out float vMax, out float sMin, out float sMax, out bool bad);
            gap = sMax - vMin; return !bad && sMax - sMin < 0.01f && sMax >= 0.5f && vMax <= sMax + BuryM && gap < 1.6f;
        }
        // a block from below the snow up to the shelf, under the footprint (thin for a belt tile)
        void Footing(string what, Vector2Int o, int n)
        {
            var r = new Rect(o.x - 0.5f, o.y - 0.5f, n, n); G.Under(r, out float vMin, out float vMax, out _, out _, out _);
            float top = G.ShelfY(o.x, o.y), gap = top - vMin, bottom = vMin - 0.4f;
            Footings.Add($"{what} gap {gap:0.00} m (snow {vMin:0.00}..{vMax:0.00}, shelf {top:0.00})");
            if (gap < 0.05f) return;
            float inset = n == 1 ? 0.04f : 0.08f;
            Box("Footing " + what, new Vector3(r.center.x, (top + bottom) * 0.5f, r.center.y), new Vector3(n - 2f * inset, top - bottom, n - 2f * inset), FootC);
        }

        void LateUpdate()
        {
            // bench-only: the drill and stove views are drawn at Building.Centre (y 0); put them on their shelf
            foreach (var b in lifted) { var v = b != null ? Views.Get(b.id) : null; if (v) { var p = v.transform.position; p.y = Ground.Y(b.origin); v.transform.position = p; } }
            // bench-only: Sledge.Behind writes y 0; set the sledge on the visible snow and tilt it to the slope (Coder 3's file is not touched)
            if (!sv) sv = FindAnyObjectByType<SledgeView>();
            if (Sledge.All.Count == 0 || !sv) return;
            var s = Sledge.All[0]; s.pos.y = Y(s.pos.x, s.pos.z);
            foreach (Transform t in sv.transform)
            {
                if (t.name == "Sledge")
                {
                    t.position = s.pos; var fwd = t.forward; fwd.y = 0f; if (fwd.sqrMagnitude < 0.01f) continue; fwd.Normalize();
                    var n = Normal(s.pos.x, s.pos.z); t.rotation = Quaternion.LookRotation(Vector3.ProjectOnPlane(fwd, n).normalized, n);
                }
                else if (t.name == "TowLine" && Engineer.I) { var lr = t.GetComponent<LineRenderer>(); if (lr && lr.enabled) { lr.SetPosition(0, s.pos + Vector3.up * 0.5f); lr.SetPosition(1, Engineer.I.transform.position + Vector3.up * 0.9f); } }
            }
        }
        public Vector3 Normal(float x, float z) { const float d = 0.6f; return new Vector3(Y(x - d, z) - Y(x + d, z), 2f * d, Y(x, z - d) - Y(x, z + d)).normalized; }
    }
}
