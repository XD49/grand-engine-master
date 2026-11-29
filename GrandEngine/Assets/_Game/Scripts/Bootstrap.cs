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
            if (SceneManager.GetActiveScene().name == "Graybox") Build();
        }

        public static void Build()
        {
            GameState.Reset();
            Omens.Clear();
            Layers.Setup();
            Random.InitState(System.Environment.TickCount);
            GameState.SessionStart = Time.time;
            Time.timeScale = 1;

            var world = new GameObject("World").transform;

            // Ground: 1 m checker tiles, centred so tile centres sit on whole metres
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            ground.transform.SetParent(world, false);
            ground.transform.position = new Vector3(0.5f, 0, 0.5f);
            ground.transform.localScale = new Vector3(12f, 1f, 12f); // 120 x 120 m
            var tex = new Texture2D(2, 2) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Repeat };
            tex.SetPixels(new[] { new Color(0.2f, 0.21f, 0.22f), new Color(0.23f, 0.24f, 0.25f), new Color(0.23f, 0.24f, 0.25f), new Color(0.2f, 0.21f, 0.22f) });
            tex.Apply();
            var gm = new Material(Prim.Lit) { mainTexture = tex };
            gm.SetTexture("_BaseMap", tex);
            gm.SetTextureScale("_BaseMap", new Vector2(60f, 60f));
            gm.SetFloat("_Smoothness", 0.1f);
            ground.GetComponent<Renderer>().sharedMaterial = gm;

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
            EngineCore.Make();

            // Starter veins: close, small and slow (2x2, small drill). Big veins: far out, fast (3x3, big drill).
            // Veins never run dry; later quotas simply outgrow the starter veins.
            OreType[] starter = { OreType.Iron, OreType.Copper, OreType.Iron, OreType.Copper, OreType.Aurite };
            for (int i = 0; i < starter.Length; i++)
            {
                float a = i * 137.5f * Mathf.Deg2Rad + 0.4f;
                float rate = starter[i] == OreType.Aurite ? 0.3f : starter[i] == OreType.Copper ? 0.5f : 0.6f;
                PlaceVein(a, Random.Range(9f, 14f), 2, starter[i], rate, world);
            }
            for (int i = 0; i < 6; i++)
            {
                float a = i * 60f * Mathf.Deg2Rad + Random.Range(-0.3f, 0.3f);
                PlaceVein(a, Random.Range(28f, 42f), 3, (OreType)(i % 3), Random.Range(0.9f, 1.3f), world);
            }

            // Ancient craters at the map's edge: the old civilisation's stakes, written on the land
            for (int i = 0; i < 3; i++)
            {
                float a = Random.Range(0, Mathf.PI * 2);
                var c = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)) * Random.Range(50f, 56f);
                var crater = Prim.Shape(PrimitiveType.Cylinder, "AncientCrater", world, new Vector3(16f, 0.01f, 16f), c, new Color(0.11f, 0.1f, 0.1f));
                crater.transform.position = c + Vector3.up * 0.01f;
            }

            // Rocks for scale, out at the edge (not on the build grid)
            for (int i = 0; i < 40; i++)
            {
                var p = Random.insideUnitCircle.normalized * Random.Range(48f, 58f);
                var r = Prim.Box("Rock", world, new Vector3(Random.Range(0.5f, 1.6f), Random.Range(0.4f, 1.2f), Random.Range(0.5f, 1.6f)), new Vector3(p.x, 0, p.y), new Color(0.3f, 0.29f, 0.28f));
                r.transform.rotation = Quaternion.Euler(0, Random.Range(0, 360f), 0);
            }

            Engineer.MakePod();
            var eng = Engineer.Make(new Vector3(0, 0, -6f));
            Tech.Reset(); Quick.Reset(); Craft.Queue.Clear(); Craft.T = 0;
            Telemetry.Begin();
            GameState.Stock[(int)BKind.Belt] = 30;  // a first handful of belts
            GameState.Stock[(int)BKind.Drill] = 1;  // and one starter drill, like Factorio
            GameState.Stock[(int)BKind.Rack] = 1;   // v6.2: a stoking rack, so the factory can deal your hand
            GameState.Stock[(int)BKind.Inserter] = 2;
            GameState.Stock[(int)BKind.Arm] = 1;    // v6.3: one combo arm to try
            Shift.Make();
            Builder.Make();
            var cam = IsoCamera.Make(eng.transform);
            PostFx(cam.GetComponent<Camera>());
            new GameObject("HUD").AddComponent<Hud>();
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
        static void PostFx(Camera cam)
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
