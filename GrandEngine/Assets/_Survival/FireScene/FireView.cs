using GE.Survival.Fire;
using UnityEngine;

namespace GE.Survival.FireScene
{
    // The grey-box look of one fire, read from the fire itself (Burn.Looks): the flame's height, the coals' glow, grey smoke when it
    // dries wood, white steam when water takes its heat, black soot when oil burns. The wood in it shows dark while wet. No gauges.
    public sealed class FireView : MonoBehaviour
    {
        FireSceneSettings s; Transform flame, coals, wood; Light lamp; ParticleSystem smoke, steam;
        Material flameMat, coalMat, woodMat; ParticleSystem.EmissionModule smokeEm, steamEm; ParticleSystem.MainModule smokeMain;
        ParticleSystem.VelocityOverLifetimeModule smokeVel, steamVel;
        int shownPieces = -1; float seed;
        static Texture2D puff;

        public static FireView Make(Transform parent, FireSceneSettings s, string name)
        {
            var go = new GameObject(name); go.transform.SetParent(parent, false);
            var v = go.AddComponent<FireView>(); v.Build(s); return v;
        }

        void Build(FireSceneSettings set)
        {
            s = set; seed = Random.value * 10f;
            var unlit = Shader.Find("Universal Render Pipeline/Unlit"); var lit = Shader.Find("Universal Render Pipeline/Lit");
            flame = Prim(PrimitiveType.Sphere, "Flame", flameMat = new Material(unlit) { color = s.flameColor });
            coals = Prim(PrimitiveType.Sphere, "Coals", coalMat = new Material(unlit) { color = s.coalCold });
            coals.localScale = new Vector3(0.8f, 0.1f, 0.8f); coals.localPosition = new Vector3(0f, 0.03f, 0f);
            woodMat = new Material(lit) { color = s.wetWood };
            wood = new GameObject("Wood").transform; wood.SetParent(transform, false);
            lamp = new GameObject("Firelight").AddComponent<Light>(); lamp.transform.SetParent(transform, false);
            lamp.type = LightType.Point; lamp.range = 3f; lamp.color = s.emberLightColor; lamp.shadows = LightShadows.None;
            lamp.renderMode = LightRenderMode.ForcePixel; // URP: never dropped to vertex/off by the per-object limit
            lamp.transform.localPosition = new Vector3(0f, 0.6f, 0f);
            smoke = Puffs("Smoke", s.smokeColor, 6f, 0.5f, 2.4f, 1.2f, out smokeEm, out smokeVel); smokeMain = smoke.main;
            steam = Puffs("Steam", s.steamColor, 2.2f, 0.25f, 1.1f, 2.2f, out steamEm, out steamVel);
        }

        Transform Prim(PrimitiveType t, string n, Material m)
        {
            var g = GameObject.CreatePrimitive(t); g.name = n; Destroy(g.GetComponent<Collider>());
            g.transform.SetParent(transform, false); g.GetComponent<Renderer>().sharedMaterial = m;
            g.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; return g.transform;
        }

        ParticleSystem Puffs(string n, Color c, float life, float size0, float size1, float rise, out ParticleSystem.EmissionModule em, out ParticleSystem.VelocityOverLifetimeModule vel)
        {
            var go = new GameObject(n); go.transform.SetParent(transform, false); go.transform.localPosition = new Vector3(0f, 0.3f, 0f);
            var ps = go.AddComponent<ParticleSystem>(); ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main; main.startLifetime = life; main.startSpeed = rise; main.startSize = size0; main.startColor = c;
            main.simulationSpace = ParticleSystemSimulationSpace.World; main.maxParticles = 400; main.gravityModifier = 0f;
            var shape = ps.shape; shape.shapeType = ParticleSystemShapeType.Cone; shape.angle = 8f; shape.radius = 0.2f;
            shape.rotation = new Vector3(-90f, 0f, 0f);
            var sz = ps.sizeOverLifetime; sz.enabled = true; sz.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, size1 / size0));
            var col = ps.colorOverLifetime; col.enabled = true;
            var gr = new Gradient(); gr.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                                                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.12f), new GradientAlphaKey(0f, 1f) });
            col.color = gr;
            vel = ps.velocityOverLifetime; vel.enabled = true; vel.space = ParticleSystemSimulationSpace.World;
            vel.x = 0f; vel.y = 0f; vel.z = 0f;
            em = ps.emission; em.rateOverTime = 0f;
            var r = go.GetComponent<ParticleSystemRenderer>();
            var mat = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit"));
            if (!puff) puff = MakePuff();
            mat.SetTexture("_BaseMap", puff); mat.mainTexture = puff;
            mat.SetFloat("_Surface", 1f); mat.SetFloat("_Blend", 0f); mat.SetOverrideTag("RenderType", "Transparent");
            mat.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha); mat.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetFloat("_ZWrite", 0f); mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); mat.renderQueue = 3000;
            r.sharedMaterial = mat; r.renderMode = ParticleSystemRenderMode.Billboard;
            ps.Play();
            return ps;
        }

        static Texture2D MakePuff()
        {
            const int N = 32; var t = new Texture2D(N, N, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, name = "puff" };
            for (int y = 0; y < N; y++) for (int x = 0; x < N; x++)
            {
                float dx = (x + 0.5f) / N * 2f - 1f, dy = (y + 0.5f) / N * 2f - 1f, a = Mathf.Clamp01(1f - Mathf.Sqrt(dx * dx + dy * dy));
                t.SetPixel(x, y, new Color(1f, 1f, 1f, a * a));
            }
            t.Apply(); return t;
        }

        // pieces: the wood in the fire (count, how wet on average, how much)
        public void Show(Burn.Look look, float kw, int pieces, float wet, float woodKg, Vector3 at, Vector2 windToward, float windMs, float dt)
        {
            transform.position = at;
            float flick = 0.85f + 0.3f * Mathf.PerlinNoise(Time.time * 7f, seed);
            float h = Mathf.Min(look.FlameM, 2.5f) * flick; // a pool of oil burns about 2 m tall, whatever its kW: the grey-box egg must not fill the sky
            flame.gameObject.SetActive(h > 0.03f);
            if (h > 0.03f) { flame.localScale = new Vector3(Mathf.Max(0.08f, h * 0.55f), h, Mathf.Max(0.08f, h * 0.55f)); flame.localPosition = new Vector3(0f, 0.1f + h * 0.45f, 0f); }
            var hot = Color.Lerp(s.coalCold, s.coalHot, look.Glow * (0.85f + 0.15f * flick));
            coalMat.color = hot; coals.gameObject.SetActive(look.Glow > 0.01f || pieces > 0);
            ShowLight(look, kw);

            if (pieces != shownPieces) { Restack(pieces, woodKg); shownPieces = pieces; }
            woodMat.color = Color.Lerp(s.dryWood, s.wetWood, Mathf.Clamp01(wet / 0.6f));

            var wind = new Vector3(windToward.x, 0f, windToward.y) * windMs * 0.6f;
            smokeEm.rateOverTime = s.smokeRate * look.Smoke;
            smokeMain.startColor = Color.Lerp(s.smokeColor, s.sootColor, look.Soot);
            smokeVel.x = wind.x; smokeVel.z = wind.z;
            steamEm.rateOverTime = s.steamRate * look.Steam;
            steamVel.x = wind.x * 0.5f; steamVel.z = wind.z * 0.5f;
        }

        // firelight: a warm light that follows the fire's output, a gentle flicker, a faint red glow at ember. One point light, no shadows.
        public Light Lamp => lamp;
        void ShowLight(Burn.Look look, float kw)
        {
            float rootKw = Mathf.Sqrt(Mathf.Max(0f, kw)), flameShare = Mathf.Clamp01(look.FlameM / Mathf.Max(0.01f, s.lightFullFlameM));
            float wave = (Mathf.PerlinNoise(Time.time * 5f, seed + 3f) - 0.5f) * 2f;   // -1..1, slow-ish
            float flicker = 1f + s.lightFlicker * wave * (0.3f + 0.7f * flameShare);   // the embers barely waver
            float ember = s.emberLightIntensity * Mathf.Clamp01(look.Glow), flame = s.lightPerSqrtKw * rootKw;
            float i = Mathf.Lerp(ember, flame, flameShare) * flicker;
            lamp.enabled = i > 0.01f;
            lamp.intensity = i;
            lamp.range = Mathf.Lerp(s.emberLightRange, s.lightRange.x + s.lightRange.y * rootKw, flameShare);
            lamp.color = Color.Lerp(s.emberLightColor, s.lightColor, flameShare);
            lamp.transform.localPosition = new Vector3(0f, Mathf.Lerp(0.15f, 0.6f, flameShare), 0f);
        }

        void Restack(int pieces, float kg)
        {
            for (int k = wood.childCount - 1; k >= 0; k--) Destroy(wood.GetChild(k).gameObject);
            int n = Mathf.Min(pieces, 9); float len = Mathf.Clamp(0.25f + 0.08f * kg / Mathf.Max(1, pieces), 0.25f, 0.7f);
            for (int k = 0; k < n; k++)
            {
                var g = GameObject.CreatePrimitive(PrimitiveType.Cylinder); g.name = "Wood"; Destroy(g.GetComponent<Collider>());
                g.transform.SetParent(wood, false); g.GetComponent<Renderer>().sharedMaterial = woodMat;
                g.transform.localScale = new Vector3(0.07f, len, 0.07f);
                g.transform.localRotation = Quaternion.Euler(62f, k * 360f / Mathf.Max(3, n) + (k / 3) * 20f, 0f);
                g.transform.localPosition = new Vector3(0f, 0.15f + 0.02f * k, 0f);
            }
        }

        void OnDestroy()
        {
            foreach (var m in new[] { flameMat, coalMat, woodMat }) if (m) Destroy(m);
            foreach (var ps in new[] { smoke, steam }) if (ps) { var r = ps.GetComponent<ParticleSystemRenderer>(); if (r && r.sharedMaterial) Destroy(r.sharedMaterial); }
        }
    }
}
