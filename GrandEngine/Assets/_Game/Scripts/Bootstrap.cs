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
            if (SceneManager.GetActiveScene().name != "Graybox") return;
            Build();
        }

        public static void Build()
        {
            Layers.Setup();
            Random.InitState(System.Environment.TickCount);
            GameState.SessionStart = Time.time;

            var world = new GameObject("World").transform;

            // Ground: 1 m checker tiles
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            ground.transform.SetParent(world, false);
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

            var engine = EngineCore.Make(Vector3.zero);

            // Deposits: a ring far enough out that carrying by hand takes real time.
            // Close ones are poor, far ones richer.
            float[] radii = { 11f, 12f, 14f, 16f, 18f, 21f, 24f, 27f };
            for (int i = 0; i < radii.Length; i++)
            {
                float a = i * 137.5f * Mathf.Deg2Rad + 0.4f;
                var p = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)) * radii[i];
                p = new Vector3(Mathf.Round(p.x), 0, Mathf.Round(p.z));
                float rich = Mathf.Lerp(0.6f, 2.2f, i / (float)(radii.Length - 1));
                Deposit.Make(p, rich, world);
            }

            // Scatter rocks for scale
            for (int i = 0; i < 40; i++)
            {
                var p = Random.insideUnitCircle * 40f;
                if (p.magnitude < 8f) continue;
                var r = Prim.Box("Rock", world, new Vector3(Random.Range(0.5f, 1.6f), Random.Range(0.4f, 1.2f), Random.Range(0.5f, 1.6f)), new Vector3(p.x, 0, p.y), new Color(0.3f, 0.29f, 0.28f));
                r.transform.rotation = Quaternion.Euler(0, Random.Range(0, 360f), 0);
            }

            var eng = Engineer.Make(new Vector3(0, 0, -6f));
            var cam = IsoCamera.Make(eng.transform);
            PostFx(cam.GetComponent<Camera>());
            new GameObject("HUD").AddComponent<Hud>();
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
