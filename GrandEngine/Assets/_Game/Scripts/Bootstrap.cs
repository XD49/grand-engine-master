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
            Start1.Saved = Ring1Save.PeekZero(); Craft.Reload(); // START-1: likewise for the zero start (the pick and bench rows follow it)
            Ring1.SavedPlain = Ring1Save.PeekPlain(); // BASE-0b: a saved world says itself whether the engine stands, whatever the knob
            Layout.BeginWorld(); // Z2 tray upgrades start shut
            EngineCore.R = Mathf.FloorToInt(15 * Layout.Scale + 0.5f); // layout test bed: 23 at 1.5x
            GameState.Reset();
            Builder.ClearAim(); // PF-3 review: no hover, crosshair point or cursor item left from the last game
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
            var holes = Ring1.Plain ? new System.Collections.Generic.List<Rect>() : LayoutModels.GroundHoles(); // BASE-0: plain ground, no tray pits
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
            Ring1Mood.Make(sun, ground.GetComponent<Renderer>()); // SNOW-1 falling snow + the ring 1 dusk (ring1_mood_dusk)

            Grid.Clear();
            Deposit.All.Clear();
            new GameObject("Factory").AddComponent<Factory>();
            Fight.Make(); // v8 slice 2: before the engine, which reads which sides are open
            EngineCore.Make();

            Gasket.Make(world); // L2: the old forecourt footing with one port per face (ld-buildline A, Art v04)
            { // M1 v2 C1-2: four seeded starting patches (ore_seed, else world_seed, else a fresh one, logged). DEL-1: the old spots are gone
                int os = Knobs.GetI("ore_seed", 0); if (os == 0) os = Knobs.GetI("world_seed", 0); if (os == 0) os = Random.Range(1, int.MaxValue);
                if (Ring1Save.SavedSeed(out int ss)) os = ss; // SAVE-1: a saved world keeps its ore layout
                OrePatches.Build(os); OrePatchView.Make(world);
            }
            Storm.Reset(); Weather.Reset(); // STORM-1, WX-1
            Ring1.Build(world); // Ring 1 R1 (ring1_on): the bunk, the home heat source and the scrap pile at the pod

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

            if (!Ring1.Plain) Engineer.MakePod(); // BASE-0: no pod on a plain start (you wake at the bunk)
            var eng = Engineer.Make(Ring1.Plain ? Ring1.PlainStartPos : Engineer.PodPos + new Vector3(0, 0, 1f)); // BASE-0b: beside the fire
            if (Layout.OreOn && !Start1.On) GameState.Stock[(int)BKind.Belt] += Mathf.RoundToInt(Layout.P("start_belts")); // the starting belt pile
            Tech.Reset(); Quick.Reset(); Craft.Queue.Clear(); Craft.T = 0;
            StartItems(eng); // PF-1: Factorio's start (a pistol, 10 clips, a burner drill, a stone furnace, 8 iron plates)
            Telemetry.Begin();
            Pacing.Begin(); // tiers and the pace clock (Resources/Data/tiers.csv)
            // v6.6: hand first. No starting buildings: mine, hand-craft, research.
            Shift.Make();
            Power.Reset(); Power.Make();
            Builder.Make();
            HeatView.Make(); // PF-4 item 14: the heat layer
            IsoCamera.BuildZoom = -1f; // PF-1 review: the zoom is a static (play mode keeps statics): a new game starts at build_zoom_start_m
            var cam = IsoCamera.Make(eng.transform);
            if (Ring1.Plain) { Fight.Yaw = Ring1.PlainStartYaw; eng.transform.rotation = Quaternion.Euler(0f, Ring1.PlainStartYaw, 0f); } // BASE-0b: facing the fire
            PostFx(cam.GetComponent<Camera>());
            { var al = cam.GetComponent<AudioListener>(); if (al && !al.GetComponent<MasterLimiter>()) al.gameObject.AddComponent<MasterLimiter>(); } // after a restart the engine voice found the old (dying) listener
            { var hud = new GameObject("HUD"); hud.AddComponent<Hud>(); hud.AddComponent<RevGauge>(); hud.AddComponent<RevScreen>(); } // RevGauge: the Lab's tachometer (director 2026-12-02)
            DevStage.Apply(); // PF-7 item 8: dev_start_stage / F1 > Stage 2
            if (Ring1Save.WillLoad) Ring1Save.Load(); // SAVE-1: wake at the bunk in the saved world
        }

        // PF-1 (director's first play): the start items, knobs. The gun and start_clips come from Fight.ResetAmmo.
        public static void StartItems(Engineer en)
        {
            if (Start1.On) return; // START-1: nothing but the pistol and one clip (Fight.ResetAmmo)
            GameState.Stock[(int)BKind.Drill] += Mathf.Max(0, Knobs.GetI("start_burner_drills", 1));
            GameState.Stock[(int)BKind.Smelter] += Mathf.Max(0, Knobs.GetI("start_smelters", 1));
            if (en) for (int i = Mathf.Max(0, Knobs.GetI("start_iron_bars", 8)); i > 0; i--) en.Add(OreType.IronBar);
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
