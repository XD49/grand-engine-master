using UnityEngine;

namespace GrandEngine
{
    // ART-IN-2 (director 12-09: "smoke come out of the top chimney too"). With the home heat model on (ring1_art_base), a lit home
    // heat always smokes from HH_Smoke, weather or not: a soft grey column of billboard puffs (WX-1's round puff texture, no hard
    // squares) that rises ring1_art_smoke_height_m above the chimney, so it reads from ~30 m on a clear day (a find-home cue).
    //   - thicker with more fuel; thin wisps when only the bottom vent is lit; none when the fire is out;
    //   - a short puff when coal goes in (the fuel share jumps);
    //   - with the weather on it leans with the weather's wind, and a blizzard tears it flat and short.
    // WX-1's weather smoke (WeatherLights) leaves a home heat with this column alone, so there is never a double column.
    // The puffs take no fog themselves; they fade by the fog at their distance like WX-1's (a blizzard glow is WX-2's job).
    public class ChimneySmoke : MonoBehaviour
    {
        public ParticleSystem Ps; ParticleSystemRenderer Rend; // tests
        public float Rate, LastK = -1f; public int Puffs; // tests: the rate last set, the fuel share last seen, coal puffs so far
        System.Func<bool> lit; System.Func<float> fuel;

        static float K(string n, float d) => Knobs.Get(n, d);

        public static ChimneySmoke Make(Transform at, System.Func<bool> lit, System.Func<float> fuel)
        {
            var go = new GameObject("Chimney smoke"); go.transform.SetParent(at, false);
            go.transform.rotation = Quaternion.Euler(-90f, 0f, 0f); // the cone points up
            var c = go.AddComponent<ChimneySmoke>(); c.lit = lit; c.fuel = fuel;
            var ps = c.Ps = go.AddComponent<ParticleSystem>(); ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var m = ps.main; m.loop = true; m.simulationSpace = ParticleSystemSimulationSpace.World; m.maxParticles = 300;
            m.startRotation = new ParticleSystem.MinMaxCurve(0f, 6.28f);
            var sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Cone; sh.angle = 5f; sh.radius = 0.08f;
            var v = ps.velocityOverLifetime; v.enabled = true; v.space = ParticleSystemSimulationSpace.World;
            var col = ps.colorOverLifetime; col.enabled = true;
            var gr = new Gradient(); gr.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.1f), new GradientAlphaKey(0.7f, 0.55f), new GradientAlphaKey(0f, 1f) });
            col.color = gr;
            var em = ps.emission; em.rateOverTime = 0f;
            var r = go.GetComponent<ParticleSystemRenderer>(); r.sharedMaterial = WeatherLights.SmokeMat();
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false; r.sortingFudge = 10f;
            ps.Play();
            return c;
        }

        void LateUpdate() => Tick();

        public void Tick()
        {
            if (!Ps) return;
            bool on = lit != null && lit(); float k = fuel != null ? Mathf.Clamp01(fuel()) : 0f;
            bool storm = Weather.On && Storm.On, cue = FireCue.On;
            Vector2 wind = Weather.On && WeatherLook.I ? WeatherLook.I.Wind : Vector2.zero;
            float life = Mathf.Max(1f, K("ring1_art_smoke_life_s", 7f)), height = Mathf.Max(0.5f, K("ring1_art_smoke_height_m", 7f));
            float thick = 0.2f + 0.8f * k; // thin wisps on a near-empty fire, a full column on a full one
            var m = Ps.main;
            // WX-2 (cue on): in a storm the column is wx_smoke_storm_height of the way from ART-IN-2's torn flat one (0) to the full column (1)
            float sl = storm ? (cue ? Mathf.Lerp(0.35f, 1f, Mathf.Clamp01(K("wx_smoke_storm_height", 0.5f))) : 0.35f) : 1f;
            float su = storm ? (cue ? Mathf.Lerp(0.25f, 1f, Mathf.Clamp01(K("wx_smoke_storm_height", 0.5f))) : 0.25f) : 1f;
            m.startLifetime = life * sl;
            float up = height / life * su;
            m.startSpeed = new ParticleSystem.MinMaxCurve(up * 0.85f, up * 1.15f);
            m.startSize = new ParticleSystem.MinMaxCurve(0.35f * (0.5f + 0.5f * thick), 0.6f * (0.5f + 0.5f * thick));
            var sz = Ps.sizeOverLifetime; sz.enabled = true; sz.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, K("ring1_art_smoke_grow", 5f)));
            var v = Ps.velocityOverLifetime; float lean = storm ? K("ring1_art_smoke_storm_lean", 2.5f) : K("ring1_art_smoke_wind", 0.35f);
            v.x = new ParticleSystem.MinMaxCurve(wind.x * lean * 0.8f, wind.x * lean * 1.2f); v.z = new ParticleSystem.MinMaxCurve(wind.y * lean * 0.8f, wind.y * lean * 1.2f);
            v.y = new ParticleSystem.MinMaxCurve(0f, 0f);
            Rate = on ? K("ring1_art_smoke_rate", 6f) * thick : 0f;
            var em = Ps.emission; em.rateOverTime = Rate;
            // fade by the fog at the column's distance (the puff material takes no fog: past the sight it would show as dark blobs)
            float fogK = 0f; var cam = Camera.main;
            if (cam && RenderSettings.fog)
            {
                float d = Vector3.Distance(cam.transform.position, transform.position), s0 = RenderSettings.fogStartDistance, e0 = Mathf.Max(s0 + 0.1f, RenderSettings.fogEndDistance);
                fogK = Mathf.Clamp01((d - s0) / (e0 - s0)) * Mathf.Clamp01(K("ring1_art_smoke_fog", 0.6f)); // a find-home cue: the fog takes only part of it
                if (FireCue.On) fogK = Mathf.Min(fogK, FireCue.SmokeFog(FireCue.Dist(transform.position), storm)); // WX-2: none inside the fire cue's see distance
            }
            float g = cue ? K("wx_smoke_grey", 0.1f) : K("ring1_art_smoke_grey", 0.3f); // WX-2: darker, so it reads against the grey sky
            var pr = Rend ? Rend : (Rend = Ps.GetComponent<ParticleSystemRenderer>()); if (pr) pr.minParticleSize = cue ? K("wx_smoke_min_screen", 0.02f) : 0f; // a far column keeps a size on screen
            var sc = Color.Lerp(new Color(g, g, g * 1.03f), RenderSettings.fogColor, fogK);
            sc.a = Mathf.Clamp01((cue ? K("wx_smoke_alpha", 0.85f) : K("ring1_art_smoke_alpha", 0.6f)) * (0.5f + 0.5f * thick)) * (1f - fogK); // WX-2: denser, sooty coal smoke
            m.startColor = sc;
            // coal in: the fuel share jumps -> a short thick puff
            if (on && LastK >= 0f && k > LastK + 0.02f) { Ps.Emit(Mathf.RoundToInt(K("ring1_art_smoke_puff", 8f))); Puffs++; }
            LastK = k;
        }
    }
}
