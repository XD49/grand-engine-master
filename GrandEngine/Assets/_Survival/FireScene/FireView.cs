using GE.Survival.Fire;
using UnityEngine;

namespace GE.Survival.FireScene
{
    // The grey-box look of one fire, read from the fire itself (Burn.Looks + its state), no gauges, no numbers.
    // JOB 4 (flame look): the orange egg is gone. The flame is a few camera-facing "tongue" quads with a made-in-code flame
    // texture, moved by noise; their count, height, width, lean, colour and gaps all come from the fire's real values:
    //   catching   - thin small tongues, one per lit piece (few), much grey smoke while it is still drying wood
    //   steady     - height and width follow the output (kW), upright
    //   wind-torn  - leans and stretches downwind with the wind AT THE FIRE (a sheltered fire stands upright), sparks streak away
    //   dying      - tongues drop out and flicker, then only the ember bed: a low glowing disc whose size follows what is left
    //   wet        - white steam, tongues sputter (gaps), colour dulls toward red
    //   drowned    - a burst of steam, black wet wood, no glow
    //   oil        - wider, taller, yellower, black smoke
    // The wood chars (darkens toward black) and shrinks as it burns; the firelight's strength, reach and flicker follow the output.
    // Cost a fire: <= 7 quads + 1 disc + <= 9 wood sticks, 3 particle systems (smoke, steam, sparks; <= ~500 particles together),
    // one unshadowed point light; ~20 transform writes a frame. One shared flame material (per-renderer colour by property block).
    public sealed class FireView : MonoBehaviour
    {
        public static Camera Eye; // the camera the tongues face (set by FireRig); null = Camera.main

        const int MaxTongues = 7;
        FireSceneSettings s; Transform coals, wood; Light lamp; ParticleSystem smoke, steam, sparks;
        Material coalMat, woodMat; ParticleSystem.EmissionModule smokeEm, steamEm, sparkEm; ParticleSystem.MainModule smokeMain, sparkMain;
        ParticleSystem.VelocityOverLifetimeModule smokeVel, steamVel, sparkVel;
        readonly Transform[] tongue = new Transform[MaxTongues]; readonly Renderer[] tongueR = new Renderer[MaxTongues];
        readonly float[] tongueSeed = new float[MaxTongues]; readonly Vector2[] tongueAt = new Vector2[MaxTongues];
        MaterialPropertyBlock mpb;
        int shownPieces = -1; float seed, maxKg, steamBurstWait; bool wasDrowned;
        static Texture2D puff, flameTex; static Material flameMat;

        public static FireView Make(Transform parent, FireSceneSettings s, string name)
        {
            var go = new GameObject(name); go.transform.SetParent(parent, false);
            var v = go.AddComponent<FireView>(); v.Build(s); return v;
        }

        void Build(FireSceneSettings set)
        {
            s = set; seed = Random.value * 10f; mpb = new MaterialPropertyBlock();
            var unlit = Shader.Find("Universal Render Pipeline/Unlit"); var lit = Shader.Find("Universal Render Pipeline/Lit");
            if (!flameMat) flameMat = ParticleMat(flameTex = MakeFlame(), false);
            for (int k = 0; k < MaxTongues; k++)
            {
                var q = GameObject.CreatePrimitive(PrimitiveType.Quad); q.name = "Tongue"; Destroy(q.GetComponent<Collider>());
                q.transform.SetParent(transform, false); tongue[k] = q.transform; tongueR[k] = q.GetComponent<Renderer>();
                tongueR[k].sharedMaterial = flameMat; tongueR[k].shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; tongueR[k].receiveShadows = false;
                tongueSeed[k] = Random.value * 100f;
                float a = k * 2.39996f, r = k == 0 ? 0f : 0.06f + 0.05f * Mathf.Sqrt(k); tongueAt[k] = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r; // a sunflower spread
                q.SetActive(false);
            }
            // the ember bed: a low disc (not a ball), its glow and size from the coals and what is left
            var d = GameObject.CreatePrimitive(PrimitiveType.Sphere); d.name = "Coals"; Destroy(d.GetComponent<Collider>());
            d.transform.SetParent(transform, false); coals = d.transform; d.GetComponent<Renderer>().sharedMaterial = coalMat = new Material(unlit) { color = s.coalCold };
            d.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            woodMat = new Material(lit) { color = s.wetWood };
            wood = new GameObject("Wood").transform; wood.SetParent(transform, false);
            lamp = new GameObject("Firelight").AddComponent<Light>(); lamp.transform.SetParent(transform, false);
            lamp.type = LightType.Point; lamp.range = 3f; lamp.color = s.emberLightColor; lamp.shadows = LightShadows.None;
            lamp.renderMode = LightRenderMode.ForcePixel; // URP: never dropped to vertex/off by the per-object limit
            lamp.transform.localPosition = new Vector3(0f, 0.6f, 0f);
            smoke = Puffs("Smoke", s.smokeColor, 6f, 0.5f, 2.4f, 1.2f, 400, out smokeEm, out smokeVel); smokeMain = smoke.main;
            steam = Puffs("Steam", s.steamColor, 2.2f, 0.25f, 1.1f, 2.2f, 300, out steamEm, out steamVel);
            sparks = Sparks(out sparkEm, out sparkVel); sparkMain = sparks.main;
        }

        static Material ParticleMat(Texture2D tex, bool additive)
        {
            var mat = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit"));
            mat.SetTexture("_BaseMap", tex); mat.mainTexture = tex;
            mat.SetFloat("_Surface", 1f); mat.SetFloat("_Blend", 0f); mat.SetOverrideTag("RenderType", "Transparent");
            mat.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetFloat("_DstBlend", (float)(additive ? UnityEngine.Rendering.BlendMode.One : UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha));
            mat.SetFloat("_ZWrite", 0f); mat.SetFloat("_Cull", 0f); mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); mat.renderQueue = 3000;
            return mat;
        }

        ParticleSystem Puffs(string n, Color c, float life, float size0, float size1, float rise, int max, out ParticleSystem.EmissionModule em, out ParticleSystem.VelocityOverLifetimeModule vel)
        {
            var go = new GameObject(n); go.transform.SetParent(transform, false); go.transform.localPosition = new Vector3(0f, 0.3f, 0f);
            var ps = go.AddComponent<ParticleSystem>(); ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main; main.startLifetime = life; main.startSpeed = rise; main.startSize = size0; main.startColor = c;
            main.simulationSpace = ParticleSystemSimulationSpace.World; main.maxParticles = max; main.gravityModifier = 0f;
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
            if (!puff) puff = MakePuff();
            r.sharedMaterial = ParticleMat(puff, false); r.renderMode = ParticleSystemRenderMode.Billboard;
            ps.Play();
            return ps;
        }

        // sparks: small bright streaks thrown up out of the flame; the wind carries them off (wind-torn = many, streaking)
        ParticleSystem Sparks(out ParticleSystem.EmissionModule em, out ParticleSystem.VelocityOverLifetimeModule vel)
        {
            var go = new GameObject("Sparks"); go.transform.SetParent(transform, false); go.transform.localPosition = new Vector3(0f, 0.25f, 0f);
            var ps = go.AddComponent<ParticleSystem>(); ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main; main.startLifetime = new ParticleSystem.MinMaxCurve(0.5f, 1.3f); main.startSpeed = new ParticleSystem.MinMaxCurve(0.8f, 2.2f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.015f, 0.03f); main.startColor = new Color(1f, 0.75f, 0.3f, 1f);
            main.simulationSpace = ParticleSystemSimulationSpace.World; main.maxParticles = 80; main.gravityModifier = -0.05f;
            var shape = ps.shape; shape.shapeType = ParticleSystemShapeType.Cone; shape.angle = 20f; shape.radius = 0.12f; shape.rotation = new Vector3(-90f, 0f, 0f);
            var col = ps.colorOverLifetime; col.enabled = true;
            var gr = new Gradient(); gr.SetKeys(new[] { new GradientColorKey(new Color(1f, 0.85f, 0.4f), 0f), new GradientColorKey(new Color(1f, 0.3f, 0.05f), 1f) },
                                                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0.9f, 0.6f), new GradientAlphaKey(0f, 1f) });
            col.color = gr;
            vel = ps.velocityOverLifetime; vel.enabled = true; vel.space = ParticleSystemSimulationSpace.World; vel.x = 0f; vel.y = 0f; vel.z = 0f;
            em = ps.emission; em.rateOverTime = 0f;
            var r = go.GetComponent<ParticleSystemRenderer>();
            if (!puff) puff = MakePuff();
            r.sharedMaterial = ParticleMat(puff, true); r.renderMode = ParticleSystemRenderMode.Stretch; r.velocityScale = 0.06f; r.lengthScale = 2f;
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

        // one flame tongue, white: a teardrop that is widest low and tapers to a ragged tip, a brighter core; the colour comes from
        // the renderer's _BaseColor (multiplied). Alpha-blended, not additive, so it still reads on white snow in daylight.
        static Texture2D MakeFlame()
        {
            const int W = 32, H = 64; var t = new Texture2D(W, H, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, name = "flame" };
            for (int y = 0; y < H; y++) for (int x = 0; x < W; x++)
            {
                float v = (y + 0.5f) / H, u = Mathf.Abs((x + 0.5f) / W * 2f - 1f);
                float half = Mathf.Pow(Mathf.Sin(Mathf.PI * Mathf.Pow(v, 0.55f)), 0.9f) * (1f - 0.35f * v) * (0.92f + 0.08f * Mathf.Sin(v * 23f)); // ragged edge
                float edge = Mathf.Clamp01((half - u) / 0.18f), fadeTop = Mathf.Clamp01((1f - v) / 0.25f), fadeBase = Mathf.Clamp01(v / 0.06f);
                float a = edge * fadeTop * fadeBase;
                float core = Mathf.Clamp01(1f - u / Mathf.Max(0.05f, half * 0.55f)) * Mathf.Clamp01(1f - v * 1.4f);
                // white-yellow core -> the tint at the edge (the tint is applied by _BaseColor; the core lifts it toward white)
                var c = Color.Lerp(new Color(1f, 0.78f, 0.55f), Color.white, core);
                t.SetPixel(x, y, new Color(c.r, c.g, c.b, a));
            }
            t.Apply(); return t;
        }

        // pieces: the wood in the fire (count, how wet on average, how much); lit = pieces burning (-1 = unknown: all);
        // fading = what the fire is losing to (Drowning = water around the coals); waterKg = water in the wood
        public void Show(Burn.Look look, float kw, int pieces, float wet, float woodKg, Vector3 at, Vector2 windToward, float windMs, float dt,
                         int lit = -1, Fading fading = Fading.None, float waterKg = 0f)
        {
            transform.position = at;
            float t = Time.time;
            bool oil = look.Soot > 0.05f;
            bool drowned = fading == Fading.Drowning || (look.Size == FireSize.Dead && (waterKg > 0.05f || look.Steam > 0.3f));
            if (woodKg > maxKg) maxKg = woodKg; if (pieces == 0 && woodKg <= 0f) maxKg = 0f;
            float left = maxKg > 0f ? Mathf.Clamp01(woodKg / maxKg) : 0f;               // the share of the wood still there
            float steam = Mathf.Clamp01(look.Steam);
            float lean = Mathf.Clamp01(windMs / 8f);                                     // the wind AT THE FIRE: shelter keeps it upright
            var down = new Vector3(windToward.x, 0f, windToward.y); if (down.sqrMagnitude > 1e-6f) down.Normalize(); else lean = 0f;

            // ---- the flame tongues ----
            float H = Mathf.Min(look.FlameM, 2.5f) * (oil ? 1.25f : 1f);                 // a pool of oil burns about 2 m tall, whatever its kW
            int litN = lit < 0 ? Mathf.Max(1, pieces) : lit;
            int want = H < 0.03f ? 0 : oil ? MaxTongues : Mathf.Clamp(Mathf.Min(litN, 1 + Mathf.RoundToInt(Mathf.Sqrt(Mathf.Max(0f, kw)) * 0.9f)), 1, MaxTongues);
            float spread = oil ? 1.6f + 0.25f * Mathf.Sqrt(Mathf.Max(0f, kw)) : 1f + 0.08f * Mathf.Sqrt(Mathf.Max(0f, kw));
            float dying = Mathf.Clamp01(1f - H / 0.25f);                                // small flames waver and drop out
            float sputter = Mathf.Clamp01((steam - 0.2f) / 0.6f);                        // water fights it: gaps
            var tint = oil ? new Color(1f, 0.72f, 0.25f) : Color.Lerp(s.flameColor, new Color(0.85f, 0.28f, 0.1f), Mathf.Max(sputter * 0.8f, dying * 0.5f));
            var eye = Eye ? Eye : Camera.main; var eyePos = eye ? eye.transform.position : at + Vector3.back * 5f;
            for (int k = 0; k < MaxTongues; k++)
            {
                bool on = k < want;
                float n1 = Mathf.PerlinNoise(t * 3.1f, tongueSeed[k]), n2 = Mathf.PerlinNoise(t * 9f, tongueSeed[k] + 7f);
                float gate = Mathf.Max(dying * 0.6f, sputter * 0.5f);                     // share of the time a tongue is out
                if (on && gate > 0f && Mathf.PerlinNoise(t * 6f, tongueSeed[k] + 31f) < gate) on = false;
                tongue[k].gameObject.SetActive(on); if (!on) continue;
                float rank = 1f - 0.45f * k / MaxTongues;                                  // the middle is tallest
                float h = H * rank * (0.75f + 0.45f * n1) * (1f + 0.25f * (n2 - 0.5f)) * (1f + 0.8f * lean);
                float w = Mathf.Max(0.07f, h * (oil ? 0.6f : 0.55f) / (1f + 0.8f * lean) * (0.85f + 0.3f * n2) + 0.04f);
                // the base: spread over the fire (oil: over the pool), sways a little
                var b = (!oil && k < stickN ? stickAt[k] : new Vector3(tongueAt[k].x, 0f, tongueAt[k].y) * spread) + new Vector3(n2 - 0.5f, 0f, n1 - 0.5f) * 0.03f; // a lit piece burns where it lies (outside the teepee)
                // the axis: up, bent downwind by the wind (plus a little sway of its own)
                var sway = new Vector3(Mathf.PerlinNoise(t * 2f, tongueSeed[k] + 3f) - 0.5f, 0f, Mathf.PerlinNoise(t * 2f, tongueSeed[k] + 5f) - 0.5f) * 0.35f;
                var up = (Vector3.up + down * (lean * 1.1f) + sway * (1f - lean)).normalized;   // full wind: ~48 deg over
                var world = at + b + Vector3.up * 0.03f;
                // face the camera around the bent axis
                var toEye = eyePos - world; var side = Vector3.Cross(up, toEye).normalized; if (side.sqrMagnitude < 1e-4f) side = Vector3.right;
                var fwd = Vector3.Cross(side, up);
                tongue[k].SetPositionAndRotation(world + up * (h * 0.5f), Quaternion.LookRotation(-fwd, up));
                tongue[k].localScale = new Vector3(w, h, 1f);
                var c = tint; c.a = Mathf.Lerp(0.95f, 0.6f, sputter) * (0.85f + 0.15f * n2);
                mpb.SetColor("_BaseColor", c); tongueR[k].SetPropertyBlock(mpb);
            }

            // ---- the ember bed: a low disc, glow from the coals (drowned: none), size from what is left ----
            float flick = 0.85f + 0.3f * Mathf.PerlinNoise(t * 7f, seed);
            float glow = drowned ? 0f : look.Glow * (0.8f + 0.2f * flick * (1f + dying));
            var hot = Color.Lerp(s.coalCold, s.coalHot * 0.8f, glow * glow);
            if (drowned) hot = new Color(0.06f, 0.06f, 0.07f);
            coalMat.color = hot; coals.gameObject.SetActive(look.Glow > 0.01f || pieces > 0 || drowned);
            float bed = 0.2f + 0.4f * Mathf.Sqrt(Mathf.Max(left, look.Glow * 0.5f));
            coals.localScale = new Vector3(bed, 0.07f, bed); coals.localPosition = new Vector3(0f, 0.005f, 0f);
            ShowLight(look, kw, drowned ? 0f : dying, sputter);

            // ---- the wood: wet = dark, dry = brown, burnt = charred toward black; shrinks as it burns; drowned = black and wet ----
            if (pieces != shownPieces) { Restack(pieces); shownPieces = pieces; }
            var wc = Color.Lerp(s.dryWood, s.wetWood, Mathf.Clamp01(wet / 0.6f));
            wc = Color.Lerp(wc, new Color(0.07f, 0.06f, 0.055f), drowned ? 1f : Mathf.Clamp01((1f - left) * 1.3f) * (look.Glow > 0.05f || H > 0.03f ? 1f : 0.6f));
            woodMat.color = wc;
            if (woodMat.HasProperty("_Smoothness")) woodMat.SetFloat("_Smoothness", drowned ? 0.65f : 0.15f);   // wet sheen
            float len = Mathf.Lerp(0.12f, 1f, Mathf.Sqrt(left));
            for (int k = 0; k < wood.childCount; k++) { var c = wood.GetChild(k); var sc = c.localScale; c.localScale = new Vector3(sc.x, baseLen * len, sc.z); }

            // ---- smoke, steam, sparks: all lean with the wind ----
            var wind = new Vector3(windToward.x, 0f, windToward.y) * windMs * 0.6f;
            smokeEm.rateOverTime = s.smokeRate * look.Smoke * (oil ? 1.6f : 1f);
            smokeMain.startColor = Color.Lerp(s.smokeColor, s.sootColor, look.Soot);
            smokeVel.x = wind.x; smokeVel.z = wind.z;
            if (drowned && !wasDrowned && steamBurstWait <= 0f) { this.steam.Emit(60); steamBurstWait = 3f; } // the hiss: a burst of steam
            wasDrowned = drowned; steamBurstWait -= dt;
            steamEm.rateOverTime = s.steamRate * Mathf.Max(steam, drowned && look.Glow > 0f ? 0.5f : 0f);
            steamVel.x = wind.x * 0.5f; steamVel.z = wind.z * 0.5f;
            float sparkRate = H > 0.03f ? (4f + 2.5f * Mathf.Sqrt(Mathf.Max(0f, kw))) * (1f + 3f * lean) * (1f - sputter) : 0f;
            sparkEm.rateOverTime = sparkRate;
            sparkVel.x = down.x * windMs * 0.9f; sparkVel.z = down.z * windMs * 0.9f;
        }

        // firelight: a warm light that follows the fire's output; it flickers more as the fire dies or sputters; a faint red at ember.
        public Light Lamp => lamp;
        void ShowLight(Burn.Look look, float kw, float dying, float sputter)
        {
            float rootKw = Mathf.Sqrt(Mathf.Max(0f, kw)), flameShare = Mathf.Clamp01(look.FlameM / Mathf.Max(0.01f, s.lightFullFlameM));
            float wave = (Mathf.PerlinNoise(Time.time * 5f, seed + 3f) - 0.5f) * 2f;   // -1..1, slow-ish
            float fast = (Mathf.PerlinNoise(Time.time * 17f, seed + 9f) - 0.5f) * 2f;
            float flicker = 1f + s.lightFlicker * wave * (0.3f + 0.7f * flameShare) + (0.25f * dying + 0.3f * sputter) * fast * flameShare;
            float ember = s.emberLightIntensity * Mathf.Clamp01(look.Glow), flame = s.lightPerSqrtKw * rootKw;
            float i = Mathf.Max(0f, Mathf.Lerp(ember, flame, flameShare) * flicker);
            lamp.enabled = i > 0.01f;
            lamp.intensity = i;
            lamp.range = Mathf.Lerp(s.emberLightRange, s.lightRange.x + s.lightRange.y * rootKw, flameShare);
            lamp.color = Color.Lerp(s.emberLightColor, s.lightColor, flameShare);
            lamp.transform.localPosition = new Vector3(0f, Mathf.Lerp(0.15f, 0.6f, flameShare), 0f);
        }

        float baseLen = 0.4f; int stickN; readonly Vector3[] stickAt = new Vector3[MaxTongues];
        void Restack(int pieces)
        {
            for (int k = wood.childCount - 1; k >= 0; k--) Destroy(wood.GetChild(k).gameObject);
            int n = Mathf.Min(pieces, 9); baseLen = 0.24f; stickN = Mathf.Min(n, MaxTongues);
            for (int k = 0; k < n; k++)
            {
                var g = GameObject.CreatePrimitive(PrimitiveType.Cylinder); g.name = "Wood"; Destroy(g.GetComponent<Collider>());
                g.transform.SetParent(wood, false); g.GetComponent<Renderer>().sharedMaterial = woodMat;
                g.transform.localScale = new Vector3(0.065f, baseLen, 0.065f);
                // a teepee: each stick leans in, its foot out on the ring, its top over the middle
                float yaw = k * 360f / Mathf.Max(3, n) + (k / 3) * 20f, tilt = 38f + 6f * (k % 2);
                var rot = Quaternion.Euler(0f, yaw, 0f) * Quaternion.Euler(tilt, 0f, 0f);
                g.transform.localRotation = rot;
                var foot = Quaternion.Euler(0f, yaw, 0f) * Vector3.back * (2f * baseLen * Mathf.Sin(tilt * Mathf.Deg2Rad) * 0.9f); // the top leans in over the middle
                g.transform.localPosition = foot + rot * Vector3.up * baseLen;
                if (k < MaxTongues) stickAt[k] = foot * 1.05f + rot * Vector3.up * baseLen * 0.7f;          // where its flame sits: on its outer side
            }
        }

        void OnDestroy()
        {
            foreach (var m in new[] { coalMat, woodMat }) if (m) Destroy(m);
            foreach (var ps in new[] { smoke, steam, sparks }) if (ps) { var r = ps.GetComponent<ParticleSystemRenderer>(); if (r && r.sharedMaterial) Destroy(r.sharedMaterial); }
        }
    }
}
