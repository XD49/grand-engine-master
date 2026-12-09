using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // WX-1 part 2 (Coder 3): what the weather does to the base's lights, owned by WeatherLook (it calls Step and Off).
    // Lead call: smoke by day, fire by night. A fire's light pool reads at night; by day in white air it doesn't, so a lit
    // fire shows a grey smoke column instead (the table's `smoke` column: day 1, the others blank = none).
    // And the small lights that must read by day (mast lamps, a raider's lit eye) glow the table's `glow` column times
    // brighter (day 3, the others blank = as today).
    // Nothing in the fire, burner, mast, bowl or raider files is edited: their views are found by type and child name
    // once a second, and their own numbers are kept and given back on Off.
    public class WeatherLights
    {
        // a fire that smokes: where, and whether it burns now
        class Fire { public Transform at; public System.Func<bool> lit; public Vector3 off; public ParticleSystem ps; }
        readonly List<Fire> fires = new List<Fire>();
        readonly Dictionary<Material, Color> glow0 = new Dictionary<Material, Color>();
        static readonly int idEm = Shader.PropertyToID("_EmissionColor");
        float scanT; Transform root; static Material smokeMat;
        public int Fires => fires.Count; public int Glows => glow0.Count; // tests
        public float Smoke, Glow; // tests: the blended values last set
        public ParticleSystem SmokeOf(Transform at) { foreach (var f in fires) if (f.at == at) return f.ps; return null; } // tests

        public WeatherLights(Transform root) { this.root = root; }

        static float K(string n, float d) => Knobs.Get(n, d);

        public void Step(float smoke, float glow, Vector2 wind, float dt)
        {
            Smoke = Mathf.Clamp01(smoke); Glow = Mathf.Max(0f, glow);
            scanT -= dt; if (scanT <= 0f) { scanT = 1f; Scan(); }
            foreach (var f in fires) Puff(f, Smoke, wind);
            foreach (var kv in glow0) if (kv.Key) kv.Key.SetColor(idEm, kv.Value * Glow);
        }

        public void Off()
        {
            foreach (var f in fires) if (f.ps) { var em = f.ps.emission; em.rateOverTime = 0f; }
            foreach (var kv in glow0) if (kv.Key) kv.Key.SetColor(idEm, kv.Value);
            glow0.Clear(); scanT = 0f;
        }

        // ---- find the fires and the glows (views come and go: built, burnt, raiders spawned and killed) ----
        void Scan()
        {
            fires.RemoveAll(f => !f.at);
            foreach (var v in Object.FindObjectsByType<HomeHeatView>(FindObjectsSortMode.None)) if (!v.Art) Add(v.transform, "HomeHeatEmber", v.SmokeOff); // ART-IN-2: the model has its own ChimneySmoke
            foreach (var v in Object.FindObjectsByType<FieldBurnerView>(FindObjectsSortMode.None)) Add(v.transform, "Ember", Vector3.up * 1f);
            var bench = Object.FindAnyObjectByType<Explore.ExploreBench>();
            if (bench != null) foreach (var b in bench.Bowls) { var bb = b; if (bb.ember) AddAt(bb.ember, () => bb.on, Vector3.up * 0.3f); }
            // glows: mast lamps and lit raider eyes (an eye's flare is made the first time it lights, and its material is
            // remade when the knobs change, so new ones are picked up here)
            var dead = new List<Material>(); foreach (var m in glow0.Keys) if (!m) dead.Add(m); foreach (var m in dead) glow0.Remove(m);
            foreach (var v in Object.FindObjectsByType<FieldMastView>(FindObjectsSortMode.None)) { var l = v.transform.Find("Lamp"); if (l) Take(l.GetComponent<Renderer>(), true); }
            foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None)) if (r.name == "Eye flare") Take(r, false);
        }
        void Add(Transform view, string ember, Vector3 off)
        {
            var e = view.Find(ember); if (!e) return; var go = e.gameObject;
            AddAt(view, () => go && go.activeSelf, off);
        }
        public void AddAt(Transform at, System.Func<bool> lit, Vector3 off)
        {
            foreach (var f in fires) if (f.at == at) return;
            fires.Add(new Fire { at = at, lit = lit, off = off });
        }
        public void Take(Renderer r, bool own)
        {
            if (!r) return; var m = own ? r.material : r.sharedMaterial; // the mast's lamp already has its own material (View made it with .material)
            if (!m || !m.HasProperty(idEm) || glow0.ContainsKey(m)) return;
            glow0[m] = m.GetColor(idEm);
        }

        // ---- the smoke column ----
        void Puff(Fire f, float smoke, Vector2 wind)
        {
            bool on = smoke > 0.01f && f.lit();
            if (!f.ps) { if (!on) return; f.ps = Make(f.at, f.off); }
            var em = f.ps.emission; em.rateOverTime = on ? K("ring1_wx_smoke_rate", 5f) * smoke : 0f;
            var v = f.ps.velocityOverLifetime; float lean = K("ring1_wx_smoke_wind", 0.35f);
            v.x = new ParticleSystem.MinMaxCurve(wind.x * lean * 0.8f, wind.x * lean * 1.2f); v.z = new ParticleSystem.MinMaxCurve(wind.y * lean * 0.8f, wind.y * lean * 1.2f);
            v.y = new ParticleSystem.MinMaxCurve(0f, 0f);
            // the smoke's material takes no fog, so fade it here by the fog at the fire's distance: in a blizzard a fire past the
            // sight is gone, smoke and all (it showed through as dark blobs in the first stills)
            float fogK = 0f; var cam = Camera.main;
            if (cam && RenderSettings.fog)
            {
                float d = Vector3.Distance(cam.transform.position, f.at.position + f.off), s0 = RenderSettings.fogStartDistance, e0 = Mathf.Max(s0 + 0.1f, RenderSettings.fogEndDistance);
                fogK = Mathf.Clamp01((d - s0) / (e0 - s0));
                if (FireCue.On) fogK = Mathf.Min(fogK, FireCue.SmokeFog(FireCue.Dist(f.at.position + f.off), Storm.On)); // WX-2: the fire cue's see distance
            }
            var m = f.ps.main; float g = K("ring1_wx_smoke_grey", 0.38f);
            var sc = Color.Lerp(new Color(g, g, g * 1.03f), RenderSettings.fogColor, fogK); sc.a = Mathf.Clamp01(K("ring1_wx_smoke_alpha", 0.45f)) * (1f - fogK);
            m.startColor = sc;
            if (!f.ps.isPlaying) f.ps.Play();
        }
        static ParticleSystem Make(Transform at, Vector3 off)
        {
            var go = new GameObject("Wx smoke"); go.transform.SetParent(at, false); go.transform.localPosition = off;
            go.transform.rotation = Quaternion.Euler(-90f, 0f, 0f); // the cone points up
            var ps = go.AddComponent<ParticleSystem>(); ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var m = ps.main; m.loop = true; m.simulationSpace = ParticleSystemSimulationSpace.World; m.maxParticles = 200;
            m.startLifetime = K("ring1_wx_smoke_life_s", 8f); m.startSpeed = new ParticleSystem.MinMaxCurve(0.9f, 1.4f);
            m.startSize = new ParticleSystem.MinMaxCurve(0.5f, 0.8f); m.startRotation = new ParticleSystem.MinMaxCurve(0f, 6.28f);
            var sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Cone; sh.angle = 6f; sh.radius = 0.15f;
            var v = ps.velocityOverLifetime; v.enabled = true; v.space = ParticleSystemSimulationSpace.World;
            var sz = ps.sizeOverLifetime; sz.enabled = true; sz.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, K("ring1_wx_smoke_grow", 5f)));
            var col = ps.colorOverLifetime; col.enabled = true;
            var gr = new Gradient(); gr.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.12f), new GradientAlphaKey(0.6f, 0.5f), new GradientAlphaKey(0f, 1f) });
            col.color = gr;
            var em = ps.emission; em.rateOverTime = 0f;
            var r = go.GetComponent<ParticleSystemRenderer>(); r.sharedMaterial = SmokeMat(); r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false;
            r.sortingFudge = 10f;
            return ps;
        }
        public static Material SmokeMat()
        {
            if (smokeMat) return smokeMat;
            const int n = 32; var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            for (int y = 0; y < n; y++) for (int x = 0; x < n; x++)
            {
                float dx = (x + 0.5f) / n * 2f - 1f, dy = (y + 0.5f) / n * 2f - 1f, d = Mathf.Sqrt(dx * dx + dy * dy);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.SmoothStep(1f, 0f, d) * 0.8f));
            }
            tex.Apply();
            smokeMat = new Material(Shader.Find("Sprites/Default")) { mainTexture = tex, name = "Wx smoke" }; // vertex colour x texture, alpha blended; the fog does not touch it (fine: it stands near the fires)
            return smokeMat;
        }
    }
}
