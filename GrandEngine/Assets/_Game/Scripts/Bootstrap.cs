using UnityEngine;
using UnityEngine.SceneManagement;

namespace GrandEngine
{
    // Builds the whole graybox in code when the Graybox scene plays, so the scene file stays empty
    // and nothing needs hand wiring.
    public static class Bootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Init()
        {
            if (SceneManager.GetActiveScene().name == "Graybox") Build(); // F1 Test maps (TestMapsMenu) swaps to the Gym in place
        }

        public static void Build()
        {
            Knobs.Reload(); // the layout knobs are read below, before Pacing.Begin
            Layout.BeginWorld(); // Z2 tray upgrades start shut
            EngineCore.R = Mathf.FloorToInt(15 * Layout.Scale + 0.5f); // layout test bed: 23 at 1.5x
            GameState.Reset();
            Layers.Setup();
            { int sd = Knobs.GetI("world_seed", 0); Random.InitState(sd != 0 ? sd : System.Environment.TickCount); } // R1c: a fixed seed for paired bot runs
            GameState.SessionStart = Time.time;
            Time.timeScale = 1;

            var world = new GameObject("World").transform;

            // Ground: 1 m checker tiles, centred so tile centres sit on whole metres
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            ground.transform.SetParent(world, false);
            ground.transform.position = new Vector3(0.5f, 0, 0.5f);
            float mh = Layout.MapHalf; // layout test bed: map_half_m (60 on today's map)
            ground.transform.localScale = new Vector3(mh / 5f, 1f, mh / 5f);
            var tex = new Texture2D(2, 2) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Repeat };
            tex.SetPixels(new[] { new Color(0.2f, 0.21f, 0.22f), new Color(0.23f, 0.24f, 0.25f), new Color(0.23f, 0.24f, 0.25f), new Color(0.2f, 0.21f, 0.22f) });
            tex.Apply();
            var gm = new Material(Prim.Lit) { mainTexture = tex };
            gm.SetTexture("_BaseMap", tex);
            gm.SetTextureScale("_BaseMap", new Vector2(mh, mh));
            gm.SetFloat("_Smoothness", 0.1f);
            ground.GetComponent<Renderer>().sharedMaterial = gm;
            // rule 17: the trays' basin pits sink below the ground (to -0.55), so the ground gets holes cut under them
            var holes = LayoutModels.GroundHoles();
            if (holes.Count > 0)
            {
                var cut = LayoutModels.GroundMesh(new Vector2(0.5f - mh, 0.5f - mh), new Vector2(0.5f + mh, 0.5f + mh), holes);
                ground.transform.position = Vector3.zero; ground.transform.localScale = Vector3.one;
                ground.GetComponent<MeshFilter>().sharedMesh = cut;
                ground.GetComponent<MeshCollider>().sharedMesh = cut;
                gm.SetTextureScale("_BaseMap", Vector2.one);
            }
            Power.UseFrostGround(ground.GetComponent<Renderer>()); // radial heat: Art's frost ground (world-space, so the hole cut and scale don't matter)

            // Sun
            var sun = new GameObject("Sun").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 1.1f;
            sun.shadows = LightShadows.Soft;
            sun.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.4f, 0.42f, 0.46f);

            Grid.Clear();
            Deposit.All.Clear();
            new GameObject("Factory").AddComponent<Factory>();
            Fight.Make(); // v8 slice 2: before the engine, which reads which sides are open
            EngineCore.Make();

            // v7.1: every vein sits on the south side, the one side that is open and powered at stage 1.
            // Starter veins (2x2, small drill) a few steps from the engine wall; big veins (3x3) at the back of the field;
            // a last row further out that the field only reaches at later stages. Veins never run dry.
            int wall = -EngineCore.R - 1;
            Gasket.Make(world); // L2: the old forecourt footing with one port per face (ld-buildline A, Art v04); before the veins (the tray rows' Blocked check is unaffected)
            if (OrePatches.On) // M1 v2 C1-2: four seeded starting patches (ore_seed, else world_seed, else a fresh one, logged)
            {
                int os = Knobs.GetI("ore_seed", 0); if (os == 0) os = Knobs.GetI("world_seed", 0); if (os == 0) os = Random.Range(1, int.MaxValue);
                OrePatches.Build(os); OrePatchView.Make(world);
            }
            else if (Layout.OreOn) { Layout.PlaceVeins(world, PlaceAt); Layout.MakePatchLooks(world); }
            else {
            (int x, int z, OreType t, float rate)[] starter = {
                (-3, wall - 5, OreType.Coal, 0.6f), (-12, wall - 6, OreType.Iron, 0.6f), (8, wall - 5, OreType.Copper, 0.5f),
                (15, wall - 11, OreType.Iron, 0.6f), (-18, wall - 12, OreType.Copper, 0.5f), (3, wall - 12, OreType.Coal, 0.6f), (-7, wall - 15, OreType.Aurite, 0.3f),
                (-8, wall - 9, OreType.Iron, 0.6f) }; // retune 4: a third small iron vein inside the early field (raid side)
            foreach (var v in starter) PlaceAt(v.x + Random.Range(-1, 2), v.z + Random.Range(-1, 2), 2, v.t, v.rate, world, 0);
            (int x, int z, OreType t)[] big = { (-15, wall - 21, OreType.Iron), (10, wall - 20, OreType.Copper), (-2, wall - 22, OreType.Coal), (18, wall - 21, OreType.Aurite) };
            foreach (var v in big) PlaceAt(v.x + Random.Range(-1, 2), v.z + Random.Range(-1, 2), 3, v.t, Random.Range(0.9f, 1.3f), world, 1);
            (int x, int z, OreType t)[] far = { (-10, wall - 30, OreType.Iron), (6, wall - 31, OreType.Copper), (16, wall - 34, OreType.Coal), (-19, wall - 35, OreType.Aurite) };
            foreach (var v in far) PlaceAt(v.x + Random.Range(-1, 2), v.z + Random.Range(-1, 2), 3, v.t, Random.Range(1.3f, 1.7f), world, 2);

            // v8 slice 2: veins behind the sealed sides (rich ones), the reward for a breach raid
            int[] closed = { 0, 1, 3 };
            OreType[][] sideOre = { new[] { OreType.Iron, OreType.Coal, OreType.Copper, OreType.Iron }, new[] { OreType.Copper, OreType.Coal, OreType.Aurite, OreType.Copper }, new[] { OreType.Iron, OreType.Copper, OreType.Coal, OreType.Aurite } };
            (int o, int a)[] spots = { (5, -9), (9, 6), (14, -2), (19, 8) };
            for (int c = 0; c < 3; c++)
            {
                var d = Grid.Dirs[closed[c]]; var ac = new Vector2Int(-d.y, d.x);
                for (int k = 0; k < 4; k++)
                {
                    var t = d * (EngineCore.R + 1 + spots[k].o) + ac * (spots[k].a + Random.Range(-1, 2));
                    PlaceAt(t.x, t.y, k == 3 ? 3 : 2, sideOre[c][k], k == 3 ? 1.1f : 0.6f, world, 1);
                }
            }
            }

            // Ancient craters at the map's edge: the old civilisation's stakes, written on the land
            for (int i = 0; i < 3; i++)
            {
                float a = Random.Range(0, Mathf.PI * 2);
                var c = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)) * Random.Range(mh * 0.83f, mh * 0.93f);
                var crater = Prim.Shape(PrimitiveType.Cylinder, "AncientCrater", world, new Vector3(16f, 0.01f, 16f), c, new Color(0.11f, 0.1f, 0.1f));
                crater.transform.position = c + Vector3.up * 0.01f;
            }

            // Rocks for scale, out at the edge (not on the build grid)
            for (int i = 0; i < 40; i++)
            {
                var p = Random.insideUnitCircle.normalized * Random.Range(mh * 0.8f, mh * 0.97f);
                var r = Prim.Box("Rock", world, new Vector3(Random.Range(0.5f, 1.6f), Random.Range(0.4f, 1.2f), Random.Range(0.5f, 1.6f)), new Vector3(p.x, 0, p.y), new Color(0.3f, 0.29f, 0.28f));
                r.transform.rotation = Quaternion.Euler(0, Random.Range(0, 360f), 0);
            }

            Engineer.MakePod();
            var eng = Engineer.Make(Engineer.PodPos + new Vector3(0, 0, 1f));
            if (Layout.OreOn) GameState.Stock[(int)BKind.Belt] += Mathf.RoundToInt(Layout.P("start_belts")); // the starting belt pile
            Tech.Reset(); Quick.Reset(); Craft.Queue.Clear(); Craft.T = 0;
            Telemetry.Begin();
            Pacing.Begin(); // tiers and the pace clock (Resources/Data/tiers.csv)
            // v6.6: hand first. No starting buildings: mine, hand-craft, research.
            Shift.Make();
            Power.Reset(); Power.Make();
            Builder.Make();
            var cam = IsoCamera.Make(eng.transform);
            PostFx(cam.GetComponent<Camera>());
            { var al = cam.GetComponent<AudioListener>(); if (al && !al.GetComponent<MasterLimiter>()) al.gameObject.AddComponent<MasterLimiter>(); } // after a restart the engine voice found the old (dying) listener
            { var hud = new GameObject("HUD"); hud.AddComponent<Hud>(); hud.AddComponent<RevGauge>(); hud.AddComponent<RevScreen>(); } // RevGauge: the Lab's tachometer (director 2026-12-02)
            Tutorial.Begin(world); // tutorial_on: the rigged start, the objective line and the hints
        }

        static void PlaceAt(int x, int z, int size, OreType type, float rate, Transform parent, int ring)
        {
            for (int tries = 0; tries < 8; tries++)
            {
                var o = new Vector2Int(x + (tries % 3 - 1) * tries, z - tries / 2);
                bool free = true;
                for (int i = -1; i <= size; i++) for (int j = -1; j <= size; j++) if (!Grid.Free(o + new Vector2Int(i, j))) free = false;
                if (!free) continue;
                Deposit.Make(o, size, type, rate, parent).ring = ring; // v8: ring 0 starter, 1 big, 2 far (richer surges)
                return;
            }
        }

        static void PlaceVein(float angle, float radius, int size, OreType type, float rate, Transform parent)
        {
            for (int tries = 0; tries < 8; tries++, angle += 0.35f)
            {
                var o = new Vector2Int(Mathf.RoundToInt(Mathf.Cos(angle) * radius), Mathf.RoundToInt(Mathf.Sin(angle) * radius));
                bool free = true;
                for (int x = -1; x <= size; x++) for (int y = -1; y <= size; y++) if (!Grid.Free(o + new Vector2Int(x, y))) free = false;
                if (!free) continue;
                Deposit.Make(o, size, type, rate, parent);
                return;
            }
        }

        // Bloom + ACES so the engine's glow blooms instead of clipping to flat white.
        public static void PostFx(Camera cam) // also the Gym (GymScene)
        {
            var data = cam.GetComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>();
            if (data == null) data = cam.gameObject.AddComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>();
            data.renderPostProcessing = true;
            var vol = new GameObject("PostFx").AddComponent<UnityEngine.Rendering.Volume>();
            vol.isGlobal = true;
            var profile = ScriptableObject.CreateInstance<UnityEngine.Rendering.VolumeProfile>();
            var bloom = profile.Add<UnityEngine.Rendering.Universal.Bloom>(true);
            bloom.intensity.Override(1.2f);
            bloom.threshold.Override(0.95f);
            bloom.scatter.Override(0.7f);
            var tone = profile.Add<UnityEngine.Rendering.Universal.Tonemapping>(true);
            tone.mode.Override(UnityEngine.Rendering.Universal.TonemappingMode.ACES);
            var ca = profile.Add<UnityEngine.Rendering.Universal.ColorAdjustments>(true);
            ca.postExposure.Override(0.55f);
            vol.sharedProfile = profile;
        }
    }
}
