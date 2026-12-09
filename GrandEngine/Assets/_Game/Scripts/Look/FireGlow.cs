using UnityEngine;

namespace GrandEngine
{
    // WX-2 (Coder 3): fire cues that beat the fog, so you can find home in a blizzard ("find home by smoke and glow").
    // Behind wx_fire_cue_on (ships 0: nothing changes).
    //   - FireGlow: a lit fire shows a warm halo that takes NO fog (Resources/Wx/FireGlow.shader), seen up to wx_glow_see_m from the
    //     player (a storm halves normal sight, not the fire's glow). It flickers, its size follows the fuel, an out fire has none.
    //     Close up it fades away (wx_glow_near_m): there the fire's own light and model do the job. By day it also tints the white
    //     air (wx_glow_cover_day), since adding orange to white air barely shows; at night it is pure additive.
    //   - FireCue.SmokeFog: the share of a smoke column the fog may take at a distance: none inside wx_smoke_see_m (clear) or
    //     wx_smoke_see_storm_m (storm); past it the fog takes it over the next 30 %. ChimneySmoke and WX-1's weather smoke take the smaller of it
    //     and their own fog fade.
    // Distances are from the player (the stills and the brief speak of "30 m facing home"); no player: from the camera.
    public static class FireCue
    {
        public static bool On => Knobs.Get("wx_fire_cue_on", 0f) > 0.5f;
        public static float Dist(Vector3 at)
        {
            var e = Engineer.I; if (e) return Vector3.Distance(e.transform.position, at);
            var cam = Camera.main; return cam ? Vector3.Distance(cam.transform.position, at) : 0f;
        }
        public static float SmokeSee(bool storm) => Mathf.Max(1f, storm ? Knobs.Get("wx_smoke_see_storm_m", 18f) : Knobs.Get("wx_smoke_see_m", 30f));
        // 0 = the fog takes nothing, 1 = all of it
        public static float SmokeFog(float d, bool storm)
        {
            float see = SmokeSee(storm); return Mathf.Clamp01((d - see) / (see * 0.3f));
        }
    }

    public class FireGlow : MonoBehaviour
    {
        public float Alpha, Size, Cover; public bool Shown; // tests: what was last set
        public MeshRenderer R; Material mat; System.Func<bool> lit; System.Func<float> fuel; float seed;
        static Mesh quad; static Shader shader;
        static readonly int idA = Shader.PropertyToID("_Alpha"), idC = Shader.PropertyToID("_Cover"), idS = Shader.PropertyToID("_Size"), idCol = Shader.PropertyToID("_BaseColor");
        static float K(string n, float d) => Knobs.Get(n, d);

        public static FireGlow Make(Transform parent, Vector3 worldAt, System.Func<bool> lit, System.Func<float> fuel)
        {
            if (!shader) shader = Resources.Load<Shader>("Wx/FireGlow");
            if (!shader) { Debug.LogWarning("WX-2: Resources/Wx/FireGlow shader missing; no fire glow"); return null; }
            if (!quad)
            {
                quad = new Mesh { name = "Fire glow quad" };
                quad.SetVertices(new[] { new Vector3(-0.5f, -0.5f), new Vector3(0.5f, -0.5f), new Vector3(0.5f, 0.5f), new Vector3(-0.5f, 0.5f) });
                quad.SetTriangles(new[] { 0, 2, 1, 0, 3, 2 }, 0); quad.bounds = new Bounds(Vector3.zero, Vector3.one * 40f); // the shader grows it
            }
            var go = new GameObject("Fire glow", typeof(MeshFilter), typeof(MeshRenderer)); go.transform.SetParent(parent, false); go.transform.position = worldAt;
            var g = go.AddComponent<FireGlow>(); g.lit = lit; g.fuel = fuel; g.seed = Random.value * 100f;
            go.GetComponent<MeshFilter>().sharedMesh = quad;
            g.R = go.GetComponent<MeshRenderer>(); g.mat = new Material(shader) { name = "Fire glow" }; g.R.sharedMaterial = g.mat;
            g.R.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; g.R.receiveShadows = false;
            g.R.enabled = false; g.Tick();
            return g;
        }

        void LateUpdate() => Tick();
        void OnDestroy() { if (mat) { if (Application.isPlaying) Destroy(mat); else DestroyImmediate(mat); } }

        public void Tick()
        {
            if (!R || !mat) return;
            bool on = FireCue.On && lit != null && lit();
            float k = fuel != null ? Mathf.Clamp01(fuel()) : 0f;
            float a = 0f;
            if (on)
            {
                float d = FireCue.Dist(transform.position), see = Mathf.Max(1f, K("wx_glow_see_m", 35f)), near = Mathf.Max(0f, K("wx_glow_near_m", 6f));
                float far = 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(see * 0.75f, see, d)); // gone past the see distance
                float close = near > 0f ? Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(near * 0.5f, near, d)) : 1f; // the fire's own light does it close up
                float fl = K("wx_glow_flicker", 0.18f), hz = K("wx_glow_flicker_hz", 3f), t = Time.realtimeSinceStartup * hz;
                float flick = 1f - fl * Mathf.PerlinNoise(t, seed); // flickers down from full, never up past it
                a = Mathf.Clamp01(K("wx_glow_alpha", 0.9f)) * far * close * flick;
                Size = Mathf.Max(0.1f, K("wx_glow_size_m", 4f)) * Mathf.Lerp(Mathf.Clamp01(K("wx_glow_size_min", 0.45f)), 1f, k) * (1f + 0.5f * fl * (Mathf.PerlinNoise(seed, t * 0.7f) - 0.5f));
                float day = Weather.On ? Weather.Light : 1f; // weather off: the game's own day
                Cover = Mathf.Lerp(K("wx_glow_cover_night", 0f), K("wx_glow_cover_day", 0.85f), day);
                mat.SetFloat(idA, a); mat.SetFloat(idC, Cover);
                mat.SetVector(idS, new Vector4(Size, K("wx_glow_min_screen", 0.035f), K("wx_glow_pull_m", 1.2f), 0f));
                mat.SetColor(idCol, new Color(K("wx_glow_r", 1f), K("wx_glow_g", 0.45f), K("wx_glow_b", 0.12f), 1f));
            }
            Alpha = a; Shown = a > 0.001f;
            if (R.enabled != Shown) R.enabled = Shown;
        }
    }
}
