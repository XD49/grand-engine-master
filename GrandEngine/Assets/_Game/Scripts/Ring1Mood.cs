using UnityEngine;

namespace GrandEngine
{
    // SNOW-1: falling snow, one particle system that follows the camera (knobs snow_*; no new art: a dot drawn in code).
    // Dusk (ring 1 mood pass, knob ring1_mood_dusk, default 1): a dark blue-grey sky and fog, one dim cold sun and a dark ambient,
    // so the heat sources, lamps and the raider's eye are the only warm things. The fog distances do not change.
    // Both are read every frame, so the tuning panel can switch them live.
    public class Ring1Mood : MonoBehaviour
    {
        public static Ring1Mood I;
        Light sun; float sunI0; Color sunC0, amb0;
        ParticleSystem snow; ParticleSystem.MainModule main; ParticleSystem.EmissionModule em; ParticleSystem.VelocityOverLifetimeModule vel;

        public static bool Dusk => Ring1.On && Knobs.Get("ring1_mood_dusk", 1f) > 0f;
        public static bool SnowOn => Knobs.Get("snow_on", 1f) > 0f;
        // the dusk sky (= the fog colour): base about 0.16, 0.19, 0.24; ring1_dusk_lift adds steps of ring1_dusk_step toward white
        public static Color DuskSky
        {
            get
            {
                var c = new Color(Knobs.Get("ring1_dusk_sky_r", 0.16f), Knobs.Get("ring1_dusk_sky_g", 0.19f), Knobs.Get("ring1_dusk_sky_b", 0.24f));
                float lift = Mathf.Max(0f, Knobs.Get("ring1_dusk_lift", 0f)) * Knobs.Get("ring1_dusk_step", 0.06f);
                return new Color(c.r + lift, c.g + lift, c.b + lift);
            }
        }

        public static Ring1Mood Make(Light sun, Renderer ground = null)
        {
            var go = new GameObject("Ring1Mood"); var m = go.AddComponent<Ring1Mood>(); I = m;
            if (ground) Skirt(go.transform, ground);
            m.sun = sun; if (sun) { m.sunI0 = sun.intensity; m.sunC0 = sun.color; }
            m.amb0 = RenderSettings.ambientLight;
            m.BuildSnow();
            return m;
        }
        void OnDestroy() { if (I == this) I = null; }

        void BuildSnow()
        {
            var g = new GameObject("Snow"); g.transform.SetParent(transform, false);
            snow = g.AddComponent<ParticleSystem>();
            snow.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            main = snow.main;
            main.loop = true; main.playOnAwake = false; main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.startLifetime = 6f; main.startSpeed = 0f; main.maxParticles = 6000;
            main.startSize = new ParticleSystem.MinMaxCurve(0.07f, 0.14f);
            main.startColor = new Color(0.92f, 0.94f, 1f, 0.85f);
            em = snow.emission;
            var sh = snow.shape; sh.shapeType = ParticleSystemShapeType.Box; sh.scale = new Vector3(40f, 1f, 40f);
            vel = snow.velocityOverLifetime; vel.enabled = true; vel.space = ParticleSystemSimulationSpace.World;
            var noise = snow.noise; noise.enabled = true; noise.strength = 0.4f; noise.frequency = 0.3f; noise.scrollSpeed = 0.2f;
            var r = g.GetComponent<ParticleSystemRenderer>();
            r.renderMode = ParticleSystemRenderMode.Stretch; r.velocityScale = 0.05f; r.lengthScale = 1f; // a short streak reads as falling, not as stars
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false; rend = r;
            var sh2 = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            var mat = new Material(sh2 ? sh2 : Shader.Find("Sprites/Default"));
            var tex = Dot(); mat.mainTexture = tex; if (mat.HasProperty("_BaseMap")) mat.SetTexture("_BaseMap", tex);
            if (mat.HasProperty("_Surface")) { mat.SetFloat("_Surface", 1f); mat.SetFloat("_Blend", 0f); mat.SetOverrideTag("RenderType", "Transparent"); mat.renderQueue = 3000;
                mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha); mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha); mat.SetInt("_ZWrite", 0);
                mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); }
            r.sharedMaterial = mat;
        }
        // the ground ends at map_half_m, inside the fog range: against the dark dusk sky its edge showed as a bright band. A flat ring
        // round it (look only, no collider), same material, out to ring1_skirt_m, so the far ground always melts into the fog.
        static void Skirt(Transform parent, Renderer ground)
        {
            var b = ground.bounds; float o = Mathf.Max(b.extents.x, Knobs.Get("ring1_skirt_m", 600f)); float y = b.max.y;
            float x0 = b.min.x, x1 = b.max.x, z0 = b.min.z, z1 = b.max.z, X0 = b.center.x - o, X1 = b.center.x + o, Z0 = b.center.z - o, Z1 = b.center.z + o;
            var v = new System.Collections.Generic.List<Vector3>(); var t = new System.Collections.Generic.List<int>();
            void Q(float ax, float az, float bx, float bz) { int i = v.Count; v.Add(new Vector3(ax, y, az)); v.Add(new Vector3(ax, y, bz)); v.Add(new Vector3(bx, y, bz)); v.Add(new Vector3(bx, y, az)); t.AddRange(new[] { i, i + 1, i + 2, i, i + 2, i + 3 }); }
            Q(X0, Z0, X1, z0); Q(X0, z1, X1, Z1); Q(X0, z0, x0, z1); Q(x1, z0, X1, z1); // south, north, west, east
            var mesh = new Mesh { name = "GroundSkirt" }; mesh.SetVertices(v); mesh.SetTriangles(t, 0); mesh.RecalculateNormals(); mesh.RecalculateBounds();
            var g = new GameObject("GroundSkirt"); g.transform.SetParent(parent, false);
            g.AddComponent<MeshFilter>().sharedMesh = mesh; var r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = ground.sharedMaterial;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }
        static Texture2D Dot()
        {
            const int n = 16; var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            for (int y = 0; y < n; y++) for (int x = 0; x < n; x++) { float d = new Vector2(x - 7.5f, y - 7.5f).magnitude / 7.5f; t.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(1f - d * d))); }
            t.Apply(); return t;
        }

        float look; ParticleSystemRenderer rend; // STORM-1, eased
        Vector3 lastBox; bool hasLast, wasThird = true; public static int Refills; // tests / the play check
        void LateUpdate()
        {
            // dusk
            bool dusk = Dusk;
            if (sun) { sun.intensity = dusk ? Knobs.Get("ring1_dusk_sun", 0.35f) : sunI0; sun.color = dusk ? new Color(0.72f, 0.8f, 1f) : sunC0; }
            RenderSettings.ambientLight = dusk ? DuskSky * Knobs.Get("ring1_dusk_ambient", 1.2f) : amb0;
            // snow: a box above the camera, falling and drifting with the wind
            var cam = Camera.main;
            bool on = SnowOn && cam;
            if (!on) { if (snow.isPlaying) snow.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear); return; }
            float fall = Knobs.Get("snow_fall_ms", 1.6f), wx = Knobs.Get("snow_wind_x_ms", 1.2f), wz = Knobs.Get("snow_wind_z_ms", 0.4f);
            look = Mathf.MoveTowards(look, Weather.On ? 0f : Storm.Look, Time.deltaTime / Mathf.Max(0.1f, Knobs.Get("ring1_storm_ease_s", 8f))); // STORM-1: the snow goes sideways
            if (look > 0f) { float sw = Knobs.Get("ring1_storm_wind_ms", 14f); var wd = new Vector2(wx, wz); wd = wd.sqrMagnitude > 1e-4f ? wd.normalized : Vector2.right; wx = Mathf.Lerp(wx, wd.x * sw, look); wz = Mathf.Lerp(wz, wd.y * sw, look); }
            float h = Knobs.Get("snow_height_m", 10f), area = Knobs.Get("snow_area_m", 40f);
            var at = cam.transform.position + Vector3.ProjectOnPlane(cam.transform.forward, Vector3.up).normalized * area * 0.3f;
            snow.transform.position = new Vector3(at.x - wx * h / fall * 0.5f, at.y + h * 0.5f, at.z - wz * h / fall * 0.5f); // upwind, so the flakes land round the view
            var sh = snow.shape; sh.scale = new Vector3(area, 1f, area);
            em.rateOverTime = Knobs.Get("snow_rate", 700f) * Mathf.Lerp(1f, Knobs.Get("ring1_storm_snow_mult", 3f), look);
            // STORM-1: in the storm the flakes are thin grey streaks driven sideways, not big white flakes
            float fs = Mathf.Lerp(1f, Knobs.Get("ring1_storm_flake_size", 0.45f), look); main.startSize = new ParticleSystem.MinMaxCurve(0.07f * fs, 0.14f * fs);
            main.startColor = Color.Lerp(new Color(0.92f, 0.94f, 1f, 0.85f), new Color(0.7f, 0.74f, 0.8f, 0.5f), look);
            if (rend) { rend.velocityScale = Mathf.Lerp(0.05f, Knobs.Get("ring1_storm_streak", 0.09f), look); rend.maxParticleSize = Knobs.Get("ring1_snow_max_screen", 0.012f); } // 12-09: a flake at the lens is never a big white blob
            main.startLifetime = h / Mathf.Max(0.1f, fall) * 1.2f;
            vel.x = new ParticleSystem.MinMaxCurve(wx * 0.8f, wx * 1.2f); vel.y = new ParticleSystem.MinMaxCurve(-fall * 1.15f, -fall * 0.85f); vel.z = new ParticleSystem.MinMaxCurve(wz * 0.8f, wz * 1.2f);
            // PLAY-0: in the build view the box rides high with the build camera, so after the glide back the flakes took seconds to
            // fall into the third-person view. When the glide settles in third person, or the box jumps (a wake, a load), fill the new
            // column at once (ring1_snow_jump_m; 0 = off)
            float jump = Knobs.Get("ring1_snow_jump_m", 12f); var boxAt = snow.transform.position; bool third = Fight.Blend >= 1f;
            if (jump > 0f && hasLast && ((third && !wasThird) || (boxAt - lastBox).sqrMagnitude > jump * jump)) { snow.Simulate(main.startLifetime.constant, true, true); snow.Play(); Refills++; }
            lastBox = boxAt; hasLast = true; wasThird = third;
            if (!snow.isPlaying) snow.Play();
            FadeFar(cam.transform.position, WeatherLook.Flake(main.startColor.color)); // WX-1: the weather's flake colour when on
        }

        // 12-09: far flakes read as stars against the sky. Past ring1_snow_fade_from_m they fade out by ring1_snow_fade_m, and flakes
        // above the eye fade sooner (they are the ones seen against the sky). The near streaks stay as they are.
        ParticleSystem.Particle[] parts;
        void FadeFar(Vector3 eye, Color baseC)
        {
            float f0 = Knobs.Get("ring1_snow_fade_from_m", 10f), f1 = Mathf.Max(f0 + 0.5f, Knobs.Get("ring1_snow_fade_m", 22f)), up = Mathf.Max(0.5f, Knobs.Get("ring1_snow_fade_up_m", 1.5f));
            if (f1 <= 0f) return;
            float nearM = Mathf.Max(0.01f, Knobs.Get("ring1_snow_near_m", 0.8f));
            if (parts == null || parts.Length < main.maxParticles) parts = new ParticleSystem.Particle[main.maxParticles];
            int n = snow.GetParticles(parts);
            for (int i = 0; i < n; i++)
            {
                var d = parts[i].position - eye; float dist = d.magnitude;
                float a = 1f - Mathf.Clamp01((dist - f0) / (f1 - f0));
                if (d.y > 0f) a *= 1f - Mathf.Clamp01(d.y / up) * Mathf.Clamp01((dist - 3f) / 4f); // high and not close: against the sky (the near streaks stay)
                a *= Mathf.Clamp01((dist - nearM) / nearM); // and the ones right at the lens fade, so none fills the view
                var c = baseC; c.a *= a; parts[i].startColor = c;
            }
            snow.SetParticles(parts, n);
        }
    }
}
