using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace GrandEngine
{
    // LOOK-3 "wash" (Coder 3, 12-09): the director: "the model and the character look too off from the scene; it should be all grey
    // and washed out, like the reference images" (frontier_v01: one cool blue-grey family, close fog, mid-grey snow, only small warm lights).
    // One master knob ring1_look_wash (0 = the game exactly as before, 1 = the full wash); every part is its own knob.
    // Runs after LookV2 (10000) and WeatherLook (30000), so it washes whatever they set this frame:
    //  1. air: exponential-squared fog from the camera (~2% at 3 m, ~22% at 10 m, ~63% at 20 m, ~89% at 30 m; the Lead's plain exponential
    //     17%/46%/84% is ring1_look_wash_fog_mode 1, but 17% air at 3 m lifts black to ~85/255), never thinner than the weather's sight;
    //     the air colour (= fog, sky and the snow ground in weather) pulled down and cooled, so the white snow joins the objects' range
    //  2. grade: a global Volume (lifted blacks, softer whites, less contrast, less saturation except the fire's hues)
    //  3. ambient: shadow sides take the air colour; the sun's cast shadows lighter
    //  4. albedo: a lift on the dark textures (Art's base models, the Master, the raiders)
    //  5. flakes: smaller and fainter at the lens
    // Night keeps a dark blue-grey haze: the lift is smaller and blue, the air stays the weather's dark colour.
    [DefaultExecutionOrder(30500)]
    public class LookWash : MonoBehaviour
    {
        public static LookWash I;
        public static float Wash => Ring1.On ? Mathf.Clamp01(Knobs.Get("ring1_look_wash", 0f)) : 0f;
        static float K(string k, float d) => Knobs.Get(k, d);

        // read by tests and the stills tool
        public float Density, Night, AlbedoMul = 1f; public Color AirNow;

        Volume vol; LiftGammaGain lgg; ColorAdjustments ca; ColorCurves cc; float curveKey = -1f;
        Light sun;
        // what this script wrote last frame: if a value is still that, nobody upstream wrote it again this frame, so the base is what we kept
        Color setFog, baseFog, setAmb, baseAmb; float setShadow = -1f, baseShadow = 1f; bool had;
        FogMode fogMode0; float density0; bool fogSaved;
        MaterialPropertyBlock mpb; static readonly int idWx = Shader.PropertyToID("_GE_Wx"), idBase = Shader.PropertyToID("_BaseColor"), idSkin = Shader.PropertyToID("_Raider4Skin");
        bool raiderSet; Renderer[] masterRs; Engineer masterOf; float lastBaseMul = 1f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot() { if (Application.isPlaying) Make(); }
        public static LookWash Make()
        {
            if (I) return I;
            var g = new GameObject("LookWash"); DontDestroyOnLoad(g);
            return I = g.AddComponent<LookWash>();
        }
        void OnDestroy() { if (I == this) { Off(); I = null; } }

        void LateUpdate() => Step(Camera.main);

        public void Step(Camera cam)
        {
            float w = Wash;
            if (w <= 0f || !cam) { if (had) Off(); return; }
            had = true;
            Night = 1f - (Weather.On ? Mathf.Clamp01(Weather.Light) : K("ring1_look_wash_dusk_day", 0.5f));

            // 1. the air
            Color fog = Keep(RenderSettings.fogColor, ref setFog, ref baseFog);
            float dim = Mathf.Lerp(K("ring1_look_wash_air_dim", 0.8f), K("ring1_look_wash_air_dim_night", 1f), Night);
            var tint = new Color(K("ring1_look_wash_air_tint_r", 0.94f), K("ring1_look_wash_air_tint_g", 0.98f), K("ring1_look_wash_air_tint_b", 1.06f));
            var air = fog * tint * dim; air.a = 1f;
            air = Color.Lerp(fog, air, w);
            RenderSettings.fogColor = setFog = AirNow = air; cam.backgroundColor = air;
            // the snow ground's own air colour (WeatherLook sets _GE_Wx every frame in weather): a step darker than the sky, so the snow
            // is mid grey-blue and the far ground still fades UP into the brighter air (the reference: sky brighter than ground)
            if (Weather.On)
            {
                var gx = Shader.GetGlobalVector(idWx); float gd = Mathf.Lerp(1f, Mathf.Lerp(K("ring1_look_wash_ground_dim", 0.62f), K("ring1_look_wash_ground_dim_night", 0.9f), Night), w);
                Shader.SetGlobalVector(idWx, new Vector4(gx.x * gd, gx.y * gd, gx.z * gd, gx.w));
            }
            if (RenderSettings.fog)
            {
                if (!fogSaved) { fogMode0 = RenderSettings.fogMode; density0 = RenderSettings.fogDensity; fogSaved = true; }
                float sight = Mathf.Max(1f, RenderSettings.fogEndDistance);                    // the weather's (or the dusk's) sight: all fog here
                // 1 = exponential (thick right at the lens), 2 = exponential squared (clear at the player, a wall by 30-40 m, as the reference pictures)
                bool sq = K("ring1_look_wash_fog_mode", 2f) > 1.5f;
                float d = sq ? Mathf.Max(K("ring1_look_wash_air2", 0.05f), K("ring1_look_wash_sight_k2", 2.1f) / sight)
                             : Mathf.Max(K("ring1_look_wash_air", 0.062f), K("ring1_look_wash_sight_k", 3.9f) / sight);
                d *= w; Density = d;
                RenderSettings.fogMode = sq ? FogMode.ExponentialSquared : FogMode.Exponential; RenderSettings.fogDensity = d;
                // the ground's LOOK-1 path reads the linear numbers: start them at the camera so it gets the near air too
                RenderSettings.fogStartDistance = Mathf.Lerp(RenderSettings.fogStartDistance, 0f, w);
                cam.farClipPlane = Mathf.Max(cam.farClipPlane, (sq ? 2.15f : 4.6f) / Mathf.Max(0.001f, d) + 5f);   // 99% fog before the cull
            }

            // 2. the grade
            Grade(w);

            // 3. ambient and shadows
            Color amb = Keep(RenderSettings.ambientLight, ref setAmb, ref baseAmb);
            var amb2 = Color.Lerp(amb, Max(amb, air * K("ring1_look_wash_ambient_air", 0.55f)), w); amb2.a = 1f;
            RenderSettings.ambientLight = setAmb = amb2;
            if (!sun) sun = RenderSettings.sun;
            if (!sun) foreach (var l in FindObjectsByType<Light>(FindObjectsSortMode.None)) if (l.type == LightType.Directional) { sun = l; break; }
            if (sun)
            {
                float s0 = Mathf.Approximately(sun.shadowStrength, setShadow) ? baseShadow : (baseShadow = sun.shadowStrength);
                sun.shadowStrength = setShadow = Mathf.Lerp(s0, s0 * K("ring1_look_wash_shadow", 0.5f), w);
            }

            // 4. albedo
            AlbedoMul = Mathf.Lerp(1f, Mathf.Max(0f, K("ring1_look_wash_albedo", 1.3f)), w);
            Albedo(AlbedoMul);

            // 5. flakes (Ring1Mood and WeatherLook set them every frame, so this scales once)
            Flakes(Mathf.Lerp(1f, K("ring1_look_wash_flake_size", 0.5f), w), Mathf.Lerp(1f, K("ring1_look_wash_flake_alpha", 0.6f), w));
        }

        static Color Max(Color a, Color b) => new Color(Mathf.Max(a.r, b.r), Mathf.Max(a.g, b.g), Mathf.Max(a.b, b.b), 1f);
        static Color Keep(Color now, ref Color set, ref Color kept)
        {
            if (now == set) return kept;   // nobody wrote it since we did
            return kept = now;
        }

        void Grade(float w)
        {
            if (!vol)
            {
                vol = new GameObject("LookWash Grade").AddComponent<Volume>(); vol.transform.SetParent(transform, false);
                vol.isGlobal = true; vol.priority = 50f;
                var p = ScriptableObject.CreateInstance<VolumeProfile>();
                lgg = p.Add<LiftGammaGain>(true); ca = p.Add<ColorAdjustments>(true); cc = p.Add<ColorCurves>(true);
                vol.sharedProfile = p;
            }
            vol.weight = w;
            float n = Night;
            float lift = Mathf.Lerp(K("ring1_look_wash_lift", 0.04f), K("ring1_look_wash_lift_night", 0.015f), n);
            var lt = Color.Lerp(new Color(0.97f, 1f, 1.04f), new Color(K("ring1_look_wash_night_r", 0.85f), K("ring1_look_wash_night_g", 0.93f), K("ring1_look_wash_night_b", 1.15f)), n);
            lgg.lift.Override(new Vector4(lt.r, lt.g, lt.b, lift));
            lgg.gain.Override(new Vector4(1f, 1f, 1f, -K("ring1_look_wash_gain_down", 0.12f)));
            ca.contrast.Override(-100f * K("ring1_look_wash_contrast_down", 0.15f));
            // saturation: all hues down to ring1_look_wash_sat, the fire's orange (hue ~0.02-0.11) kept
            float sat = Mathf.Clamp01(K("ring1_look_wash_sat", 0.65f)), keep = Mathf.Clamp01(K("ring1_look_wash_sat_fire", 1f));
            float key = sat * 10f + keep;
            if (key != curveKey)
            {
                curveKey = key;
                float a = sat * 0.5f, f = keep * 0.5f; // the curve: 0.5 = as is, 0 = grey
                var curve = new AnimationCurve(new Keyframe(0f, Mathf.Lerp(a, f, 0.6f)), new Keyframe(0.06f, f), new Keyframe(0.12f, f), new Keyframe(0.2f, a), new Keyframe(0.97f, a));
                cc.hueVsSat.Override(new TextureCurve(curve, 0.5f, true, new Vector2(0f, 1f)));
            }
        }

        void Albedo(float mul)
        {
            // Art's base models: BaseArt's own knob, times this
            if (!Mathf.Approximately(mul, lastBaseMul)) { lastBaseMul = mul; BaseArt.WashMul = mul; BaseArt.Refilter(); }
            // the raiders: their skin shader's brightness (Raider4Skin sets the vector from its knobs; scale z). Off by default: their frost already reads pale
            float rk = K("ring1_look_wash_raider", 0f); if (rk > 0f || raiderSet) { raiderSet = rk > 0f; Shader.SetGlobalVector(idSkin, new Vector4(K("raider4_skin_frost", 0.5f), 1f / Mathf.Max(0.05f, K("raider4_skin_tile_m", 1f)), K("raider4_skin_bright", 1f) * Mathf.Lerp(1f, mul, rk), K("raider4_skin_frost_ny", 0.6f))); }
            // the Master: a block on its renderers
            var en = Engineer.I;
            if (en != masterOf || masterRs == null) { masterOf = en; masterRs = en ? en.GetComponentsInChildren<Renderer>(true) : null; }
            if (masterRs == null) return;
            mpb ??= new MaterialPropertyBlock();
            foreach (var r in masterRs)
            {
                if (!r || r is ParticleSystemRenderer || r is LineRenderer || r is TrailRenderer) continue;
                var m = r.sharedMaterial; if (!m || !m.HasProperty(idBase)) continue;
                var c = m.GetColor(idBase); c = new Color(c.r * mul, c.g * mul, c.b * mul, c.a);
                r.GetPropertyBlock(mpb); mpb.SetColor(idBase, c); r.SetPropertyBlock(mpb);
            }
        }
        void UnAlbedo()
        {
            if (!Mathf.Approximately(lastBaseMul, 1f)) { lastBaseMul = 1f; BaseArt.WashMul = 1f; BaseArt.Refilter(); }
            if (raiderSet) { raiderSet = false; Shader.SetGlobalVector(idSkin, new Vector4(K("raider4_skin_frost", 0.5f), 1f / Mathf.Max(0.05f, K("raider4_skin_tile_m", 1f)), K("raider4_skin_bright", 1f), K("raider4_skin_frost_ny", 0.6f))); }
            if (masterRs != null) foreach (var r in masterRs) if (r && r.HasPropertyBlock()) { r.GetPropertyBlock(mpb); mpb.Clear(); r.SetPropertyBlock(mpb); }
        }

        void Flakes(float size, float alpha)
        {
            var mood = Ring1Mood.I; if (!mood) return;
            var t = mood.transform.Find("Snow"); if (!t) return;
            var ps = t.GetComponent<ParticleSystem>(); if (!ps) return;
            var m = ps.main;
            var s = m.startSize; m.startSize = new ParticleSystem.MinMaxCurve(s.constantMin * size, s.constantMax * size);
            var c = m.startColor.color; c.a *= alpha; m.startColor = c;
            var r = t.GetComponent<ParticleSystemRenderer>(); if (r) r.maxParticleSize *= size;
        }

        void Off()
        {
            had = false;
            if (fogSaved) { RenderSettings.fogMode = fogMode0; RenderSettings.fogDensity = density0; fogSaved = false; }
            if (setFog == RenderSettings.fogColor) RenderSettings.fogColor = baseFog;
            if (setAmb == RenderSettings.ambientLight) RenderSettings.ambientLight = baseAmb;
            if (sun && Mathf.Approximately(sun.shadowStrength, setShadow)) sun.shadowStrength = baseShadow;
            setFog = setAmb = new Color(-1, -1, -1, -1); setShadow = -1f;
            if (vol) vol.weight = 0f;
            UnAlbedo(); Density = 0f; AlbedoMul = 1f;
        }
    }
}
