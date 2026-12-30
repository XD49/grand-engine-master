using System.Collections.Generic;
using GE.Survival.Fire;
using UnityEngine;

namespace GE.Survival.FireScene
{
    // The look of one fire, read from the fire itself (Burn.Looks + its state), no gauges, no numbers.
    // FLAME LOOK (Coder 4, 2026-12-11, after Coder 3's first pass): the size class must read from 10 m, day, night and blizzard:
    //   Dead    black coals and charred wood, no light, no glow
    //   Ember   no flame on a bed of coals: the coals glow and breathe (size and glow from the coal mass), a faint red light;
    //           a lit piece of wood on it shows small licks (<= 0.2 m: a fire catching or a last stick burning out)
    //   Small   knee-high (0.35-0.75 m), 3-4 tongues on a narrow bed
    //   Steady  waist-high (0.75-1.25 m), 5-6 tongues
    //   Big     chest-high and wide (1.25 m up), 7-9 tongues spread over a wide bed
    // Height, width, tongue count, the bed's breadth, a soft glow around the flame and the light's reach and flicker all follow the
    // output (kW) continuously; the class limits (2.5 / 8 / 22 kW) sit on the steps above. The tongues and the glow use
    // GE/Survival/Flame, which lets half the fog through: in a blizzard the fire reads at 10 m while the snow beside it is gone.
    // Wind: leans and stretches downwind with the wind AT THE FIRE (shelter keeps it upright), sparks streak away.
    // Wet: steam, tongues sputter (gaps) and redden. Drowned: a burst of steam, black wet wood, no glow. Oil: wider, yellower, sooty.
    // Each piece of wood is drawn as itself (FirePieces: size, char, glow, shrink); the tongues sit on the lit pieces.
    // Cost a fire: <= 9 tongue quads + 1 glow quad + 1 coal disc + <= 16 pieces, 3 particle systems (smoke, steam, sparks),
    // one unshadowed point light; no allocation a frame (one shared flame and glow material, colour by property block).
    public sealed class FireView : MonoBehaviour
    {
        public static Camera Eye; // the camera the tongues face (set by FireRig); null = Camera.main
        // TOP-1: seen from above (30-70 deg down) a tongue turns to face the eye instead of only turning round its upright
        // (which shows it edge-on, a flat card lying sideways), a little shorter and wider; false = the old look (sheets)
        public static bool SteepFace = true;
        public static bool TightGlow = true;   // PILE-2: a tight pool of light, the snow round it stays blue (off = PILE-1's wide light)
        public static bool BodyShader = true;   // PILE-2: the body's cards use GE/Survival/FlameBody (noise-distorted gradient + teardrop + HDR glow); off = the painted card
        public static bool OneBody = true; public static int BodyTongues = 5;   // PILE-2: one flame body + a few tongues over a lit pile (off = PILE-1's spikes)

        const int MaxTongues = 14;   // PILE-1: a wide pile takes more tongues (was 9)
        FireSceneSettings s; Transform coals, wood; Light lamp, farLamp; float farK, farRange, farH; ParticleSystem smoke, steam, sparks;
        Material coalMat, woodMat; Transform glowQ; Renderer glowR; ParticleSystem.MainModule steamMain; ParticleSystem.ColorOverLifetimeModule smokeCol, steamCol; ParticleSystem.EmissionModule smokeEm, steamEm, sparkEm; ParticleSystem.MainModule smokeMain, sparkMain;
        ParticleSystem.VelocityOverLifetimeModule smokeVel, steamVel, sparkVel;
        readonly Transform[] tongue = new Transform[MaxTongues]; readonly Renderer[] tongueR = new Renderer[MaxTongues];
        // FLAME-3: from steep above a camera-facing card is a blob: three low cards lie in the pile like a star, their tips out and
        // up 35 degrees, faded in as the view steepens (from the side they are gone)
        public static bool Crown = true; const int CrownN = 7; readonly Transform[] crown = new Transform[CrownN]; readonly Renderer[] crownR = new Renderer[CrownN];
        // FLAME-3 cost: the fires ranked by distance to the eye; past the nearest FullNear the cheap path (the pieces placed every 4th
        // call, two cards, no licks); past the nearest LightNear no light (the halo and the coals stay)
        public static int FullNear = 4, LightNear = 8;
        // FLAME-3 oil: the pool's radius (m) when the rig knows it (an oil patch, a trail patch); -1 = the old spread from the kW
        public float PoolRadius = -1f;
        static readonly List<FireView> all = new List<FireView>(); static int shows; static Vector3 rankEye;
        static readonly System.Comparison<FireView> byNear = (a, b) => (a.transform.position - rankEye).sqrMagnitude.CompareTo((b.transform.position - rankEye).sqrMagnitude);
        public int NearRank { get; private set; } int cheapTick;
        public bool Cheap => NearRank >= FullNear || PoolRadius > 0f;   // FLAME-4: an oil trail patch is always one cheap flame (an 8 m trail is ~29 patches)
        // FIRE-SHADOW-RANK-1: every fire drawn; its output, which is what its lamp shines by at night; a fire that casts keeps its lamp however far down the ranking (FireShadowPick.HasPlaceAt)
        public static IReadOnlyList<FireView> All => all;
        [System.NonSerialized] public bool Held;
        public float KwShown { get; private set; }
        static void RankAll(Vector3 eye)
        {
            if (++shows < all.Count) return; shows = 0; rankEye = eye;
            all.RemoveAll(v => !v); all.Sort(byNear); for (int i = 0; i < all.Count; i++) all[i].NearRank = i;
        }
        readonly float[] tongueSeed = new float[MaxTongues]; readonly Vector2[] tongueAt = new Vector2[MaxTongues];
        MaterialPropertyBlock mpb;
        float seed, maxKg, steamBurstWait, snowOnWas; bool wasDrowned; FirePieces piecesV; FireRig rig; int findWait;
        public FirePieces Pile => piecesV;
        // TEEPEE: licks of flame on pieces just put on, a jump in light; the draw of the pile (1 a flat heap .. 1.5 an upright
        // open teepee: its height over its breadth), the one number proposed to the rules; here it only stands the flame taller
        readonly Transform[] lick = new Transform[FirePieces.MaxLicks]; readonly Renderer[] lickR = new Renderer[FirePieces.MaxLicks];
        public void Kick(int n) { if (sparks) sparks.Emit(6 + 5 * Mathf.Clamp(n, 1, 4)); bump = 1f; } // AUDIT 12-17: wood laid on (the wood fire's view gets no pieces)
        float bump, lastT; public float Draw { get; private set; } = 1f;
        public static float DrawOf(float top, float radius) => 1f + 0.5f * Mathf.Clamp01((top / Mathf.Max(0.12f, radius) - 0.5f) / 1.5f);   // PILE-1: the pile as drawn (its extent, where each piece is)
        // the burn this view shows (each piece drawn from it); found once in FireRig.Fires by its view, or set by a tool
        public Burn Source;
        readonly System.Collections.Generic.List<FuelPiece> stand = new System.Collections.Generic.List<FuelPiece>(); int standN = -1;
        static Texture2D puff, flameTex, coalTex, noiseTex; static Material flameMat, glowMat, bodyMat, woodFlameMat;

        // FIRE-VIEW-W (wood fires, Lead 12-12): the flames stand on the burning segments themselves, the tallest = look.FlameM
        // (the model's 0.235 x flaming kW^0.4), not one blob at the centre from the old kW table; no coal disc (embers are the
        // glowing wood). The caller fills Feet (world) every frame and sets OnWood.
        public struct Foot { public Vector3 At, Axis; public float Kw, R, Len; }
        public readonly System.Collections.Generic.List<Foot> Feet = new System.Collections.Generic.List<Foot>();
        public bool OnWood; bool woodSparks;
        void WoodSparks()
        {
            woodSparks = true; sparkMain.startLifetime = new ParticleSystem.MinMaxCurve(0.25f, 0.6f); sparkMain.startSpeed = new ParticleSystem.MinMaxCurve(0.6f, 1.6f); sparkMain.maxParticles = 40;
            var n = sparks.noise; n.enabled = true; n.strength = 1.2f; n.frequency = 1.6f; n.scrollSpeed = 0.8f; n.quality = ParticleSystemNoiseQuality.Low;
            var r = sparks.GetComponent<ParticleSystemRenderer>(); r.velocityScale = 0.015f; r.lengthScale = 1.3f;
        }
        readonly System.Collections.Generic.List<Foot> feetTop = new System.Collections.Generic.List<Foot>(); readonly float[] nearK = new float[MaxTongues];

        public static FireView Make(Transform parent, FireSceneSettings s, string name)
        {
            var go = new GameObject(name); go.transform.SetParent(parent, false);
            var v = go.AddComponent<FireView>(); v.Build(s); return v;
        }

        void Build(FireSceneSettings set)
        {
            s = set; seed = Random.value * 10f; mpb = new MaterialPropertyBlock();
            var unlit = Shader.Find("Universal Render Pipeline/Unlit"); var lit = Shader.Find("Universal Render Pipeline/Lit");
            if (!flameMat) flameMat = FlameMat(flameTex = MakeFlame(), false, 0.65f);
            if (!woodFlameMat) woodFlameMat = FlameMat(MakeFlame(0.8f), false, 0.65f);
            if (!bodyMat) { var bs = Shader.Find("GE/Survival/FlameBody"); if (bs) { bodyMat = new Material(bs) { renderQueue = 3000 }; bodyMat.SetTexture("_Noise", noiseTex = MakeNoise()); bodyMat.SetFloat("_Pierce", 0.65f); } }
            if (!puff) puff = MakePuff();
            if (!glowMat) glowMat = FlameMat(puff, true, 0.85f);
            for (int k = 0; k < MaxTongues; k++)
            {
                var q = GameObject.CreatePrimitive(PrimitiveType.Quad); q.name = "Tongue"; Destroy(q.GetComponent<Collider>());
                q.transform.SetParent(transform, false); tongue[k] = q.transform; tongueR[k] = q.GetComponent<Renderer>();
                tongueR[k].sharedMaterial = flameMat; tongueR[k].shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; tongueR[k].receiveShadows = false;
                tongueSeed[k] = Random.value * 100f;
                float a = k * 2.39996f, r = k == 0 ? 0f : 0.06f + 0.05f * Mathf.Sqrt(k); tongueAt[k] = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r; // a sunflower spread
                q.SetActive(false);
            }
            for (int k = 0; k < CrownN; k++)
            {
                var q = GameObject.CreatePrimitive(PrimitiveType.Quad); q.name = "Crown"; Destroy(q.GetComponent<Collider>());
                q.transform.SetParent(transform, false); crown[k] = q.transform; crownR[k] = q.GetComponent<Renderer>();
                crownR[k].sharedMaterial = bodyMat ? bodyMat : flameMat; crownR[k].shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; crownR[k].receiveShadows = false; q.SetActive(false);
            }
            all.Add(this);
            for (int k = 0; k < FirePieces.MaxLicks; k++)
            {
                var q = GameObject.CreatePrimitive(PrimitiveType.Quad); q.name = "Lick"; Destroy(q.GetComponent<Collider>());
                q.transform.SetParent(transform, false); lick[k] = q.transform; lickR[k] = q.GetComponent<Renderer>();
                lickR[k].sharedMaterial = flameMat; lickR[k].shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; lickR[k].receiveShadows = false; q.SetActive(false);
            }
            var gq = GameObject.CreatePrimitive(PrimitiveType.Quad); gq.name = "Glow"; Destroy(gq.GetComponent<Collider>());
            gq.transform.SetParent(transform, false); glowQ = gq.transform; glowR = gq.GetComponent<Renderer>(); glowR.sharedMaterial = glowMat;
            glowR.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; glowR.receiveShadows = false; gq.SetActive(false);
            // the ember bed: a low disc (not a ball), its glow and size from the coals and what is left
            var d = GameObject.CreatePrimitive(PrimitiveType.Sphere); d.name = "Coals"; Destroy(d.GetComponent<Collider>());
            d.transform.SetParent(transform, false); coals = d.transform; d.GetComponent<Renderer>().sharedMaterial = coalMat = new Material(unlit) { color = s.coalCold };
            if (!coalTex) coalTex = MakeCoals(); coalMat.SetTexture("_BaseMap", coalTex); coalMat.mainTexture = coalTex;
            d.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            woodMat = new Material(lit) { color = s.wetWood };
            wood = new GameObject("Wood").transform; wood.SetParent(transform, false);
            piecesV = new FirePieces(wood, woodMat, s, seed);
            lamp = new GameObject("Firelight").AddComponent<Light>(); lamp.transform.SetParent(transform, false);
            lamp.type = LightType.Point; lamp.range = 3f; lamp.color = s.emberLightColor; lamp.shadows = LightShadows.None;
            lamp.renderMode = LightRenderMode.ForcePixel; // URP: never dropped to vertex/off by the per-object limit
            lamp.transform.localPosition = new Vector3(0f, 0.6f, 0f);
            smoke = Puffs("Smoke", s.smokeColor, 6f, 0.5f, 2.4f, 1.2f, 400, out smokeEm, out smokeVel); smokeMain = smoke.main;
            steam = Puffs("Steam", s.steamColor, 2.2f, 0.25f, 1.1f, 2.2f, 300, out steamEm, out steamVel); steamMain = steam.main;
            smokeCol = smoke.colorOverLifetime; steamCol = steam.colorOverLifetime;
            sparks = Sparks(out sparkEm, out sparkVel); sparkMain = sparks.main;
        }

        static Material FlameMat(Texture2D tex, bool additive, float pierce)
        {
            var sh = Shader.Find("GE/Survival/Flame"); if (!sh) return ParticleMat(tex, additive);
            var m = new Material(sh) { mainTexture = tex, renderQueue = 3000 + (additive ? 1 : 0) };
            m.SetFloat("_Pierce", pierce); m.SetFloat("_Add", additive ? 1f : 0f);
            m.SetFloat("_SrcBlend", (float)(additive ? UnityEngine.Rendering.BlendMode.One : UnityEngine.Rendering.BlendMode.SrcAlpha));
            m.SetFloat("_DstBlend", (float)(additive ? UnityEngine.Rendering.BlendMode.One : UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha));
            return m;
        }

        // coals: dark lumps with glowing seams (white = glows; the tint carries the heat colour)
        static Texture2D MakeCoals()
        {
            const int N = 64; var t = new Texture2D(N, N, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, name = "coals" };
            for (int y = 0; y < N; y++) for (int x = 0; x < N; x++)
            {
                float u = x / (float)N, v = y / (float)N, dx = u * 2f - 1f, dy = v * 2f - 1f, r = Mathf.Sqrt(dx * dx + dy * dy);
                float lumps = Mathf.PerlinNoise(u * 9f, v * 9f), seams = 1f - Mathf.Abs(Mathf.PerlinNoise(u * 14f + 3f, v * 14f + 7f) - 0.5f) * 4f;
                float g = Mathf.Clamp01(0.25f + 0.55f * Mathf.Clamp01(seams) + 0.35f * lumps) * Mathf.Clamp01((1.05f - r) * 3f); // hotter in the middle
                g = Mathf.Lerp(g, 1f, Mathf.Clamp01(1f - r * 1.6f) * 0.5f);
                t.SetPixel(x, y, new Color(g, g, g, 1f));
            }
            t.Apply(); return t;
        }

        static Material ParticleMat(Texture2D tex, bool additive)
        {
            // DAY-VEIL (Lead 12-17): alpha-blended puffs (the smoke) take the day fog's near fade (GE/ParticleVeil: the stock shader at night);
            // additive ones (sparks, the glow) stay stock
            var veil = additive ? null : Shader.Find("GE/ParticleVeil");
            var mat = new Material(veil ? veil : Shader.Find("Universal Render Pipeline/Particles/Unlit"));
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
            var shape = ps.shape; shape.shapeType = ParticleSystemShapeType.Cone; shape.angle = 12f; shape.radius = 0.2f;
            shape.rotation = new Vector3(-90f, 0f, 0f);
            // SMOKE (PC1: "white balls"): many faint, ragged puffs at random turns that overlap; each widens and stretches upward as it
            // rises (taller than wide), so the column reads as one soft plume, not a string of round sprites
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, 2f * Mathf.PI);
            var rot = ps.rotationOverLifetime; rot.enabled = true; rot.z = new ParticleSystem.MinMaxCurve(-0.35f, 0.35f);
            var sz = ps.sizeOverLifetime; sz.enabled = true; sz.separateAxes = true;
            sz.x = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0f, 1f, 1f, size1 / size0));
            sz.y = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0f, 1f, 1f, 1.6f * size1 / size0));
            sz.z = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 1f));
            var col = ps.colorOverLifetime; col.enabled = true;
            var gr = new Gradient(); gr.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                                                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.15f), new GradientAlphaKey(0.55f, 0.5f), new GradientAlphaKey(0f, 1f) });
            col.color = gr;
            vel = ps.velocityOverLifetime; vel.enabled = true; vel.space = ParticleSystemSimulationSpace.World;
            vel.x = 0f; vel.y = 0f; vel.z = 0f;
            em = ps.emission; em.rateOverTime = 0f;
            var r = go.GetComponent<ParticleSystemRenderer>();
            if (!smokeTex) smokeTex = MakeSmoke();
            r.sharedMaterial = ParticleMat(smokeTex, false); r.renderMode = ParticleSystemRenderMode.Billboard;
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

        // a ragged smoke wisp: soft noise inside a soft falloff (no round edge), faint at most; many overlap into one plume
        static Texture2D smokeTex;
        static Texture2D MakeSmoke()
        {
            const int N = 64; var t = new Texture2D(N, N, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Clamp, name = "smoke" };
            for (int y = 0; y < N; y++) for (int x = 0; x < N; x++)
            {
                float u = (x + 0.5f) / N, v = (y + 0.5f) / N, dx = u * 2f - 1f, dy = v * 2f - 1f;
                float n = 0.55f * Mathf.PerlinNoise(u * 3f + 11.3f, v * 3f + 4.1f) + 0.3f * Mathf.PerlinNoise(u * 7f + 2.7f, v * 7f + 8.9f) + 0.15f * Mathf.PerlinNoise(u * 15f + 5.5f, v * 15f + 1.3f);
                float r = Mathf.Sqrt(dx * dx + dy * dy) + (n - 0.5f) * 0.55f;      // the edge wanders with the noise
                float fall = Mathf.Clamp01(1f - r); fall = fall * fall * (3f - 2f * fall);
                float a = fall * Mathf.Clamp01(0.25f + 1.1f * n) * 0.8f;
                t.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
            t.Apply(true); return t;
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
        // FLAME LOOK (Lead's note: no cartoon teardrop): a soft tongue that breaks into wisps toward the tip; the base thin and
        // see-through (the wood shows through it), the hottest colour low and inside, the tips thin dark orange fading to nothing.
        // PILE-2: a tiling smooth noise (two channels) for the flame body's distortion
        static Texture2D MakeNoise()
        {
            const int N = 64; var t = new Texture2D(N, N, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Repeat, name = "flame noise" };
            float Tile(float x, float y, float f, float o)
            {   // a periodic value noise: blend four samples so it wraps at N
                float u = x / N, v = y / N;
                return (Mathf.PerlinNoise(u * f + o, v * f + o) * (1 - u) * (1 - v) + Mathf.PerlinNoise((u - 1) * f + o + 50, v * f + o) * u * (1 - v)
                      + Mathf.PerlinNoise(u * f + o, (v - 1) * f + o + 50) * (1 - u) * v + Mathf.PerlinNoise((u - 1) * f + o + 50, (v - 1) * f + o + 50) * u * v);
            }
            for (int y = 0; y < N; y++) for (int x = 0; x < N; x++) t.SetPixel(x, y, new Color(Tile(x, y, 4f, 3.1f), Tile(x, y, 4f, 17.7f), 0f, 1f));
            t.Apply(); return t;
        }
        static Texture2D MakeFlame() => MakeFlame(0.4f);
        // baseA: how see-through the flame is at the wood (0.4 = the S0 fires; wood fires 0.8: the base reads against grey by day)
        static Texture2D MakeFlame(float baseA)
        {
            const int W = 48, H = 128; var t = new Texture2D(W, H, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Clamp, name = "flame" };
            for (int y = 0; y < H; y++) for (int x = 0; x < W; x++)
            {
                float v = (y + 0.5f) / H, ux = (x + 0.5f) / W * 2f - 1f;
                // the body sways sideways as it rises (a lick, not a cone), and narrows to a thin tip
                float mid = 0.18f * Mathf.Sin(v * 5.5f) * v + 0.1f * (Mathf.PerlinNoise(v * 4f, 3.1f) - 0.5f) * v;
                float u = Mathf.Abs(ux - mid);
                float half = 0.78f * Mathf.Pow(Mathf.Sin(Mathf.PI * Mathf.Min(1f, 0.25f + 0.85f * Mathf.Pow(v, 0.7f))), 1.2f) * (1f - 0.55f * v) + 0.04f;
                float edge = Mathf.Clamp01((half - u) / (0.15f + 0.65f * half));                        // FLAME-5: a long soft edge, no outline
                edge = edge * edge * (3f - 2f * edge);
                // breaks up toward the tip: noise eats the upper half into wisps
                float n = Mathf.PerlinNoise(ux * 3.5f + 7f, v * 6f) * 0.65f + Mathf.PerlinNoise(ux * 9f, v * 15f + 2f) * 0.35f;
                float breakUp = Mathf.Clamp01((n - (1.3f - v * 0.85f)) * 3.5f);
                float fadeTop = Mathf.Clamp01((1f - v) / 0.3f);
                float fadeBase = baseA + (1f - baseA) * Mathf.Clamp01((v - 0.02f) / 0.16f);                     // thin, see-through at the wood
                float a = Mathf.Clamp01(edge * edge * fadeTop * fadeBase * (1f - breakUp) * 0.85f);   // FLAME-5: alpha falls off as a gradient
                // the hot core low and inside, yellow-white; orange body; thin dark red-orange tips
                float core = Mathf.Clamp01(1f - u / Mathf.Max(0.05f, half * 0.5f)) * Mathf.Clamp01(1f - Mathf.Abs(v - 0.22f) * 3.2f);
                var body = Color.Lerp(new Color(1f, 0.62f, 0.18f), new Color(0.75f, 0.16f, 0.03f), Mathf.Clamp01((v - 0.15f) * 1.4f));
                var c = Color.Lerp(body, new Color(1f, 0.93f, 0.7f), core * 0.85f);
                t.SetPixel(x, y, new Color(c.r, c.g, c.b, a));
            }
            t.Apply(); return t;
        }

        // FIRE-VIEW-W: one tongue per burning segment (the strongest MaxTongues), its foot on the wood's top. The tallest stands
        // H = look.FlameM over the fire's middle; toward the edge of the fire they stand lower (down to 0.55 H), never under the
        // segment's own flame (the same law on its own kW). Wider along a lying segment, never wider than 0.55 of its height.
        static readonly int SoftId = Shader.PropertyToID("_Soft");
        void WoodTongues(float dayness, float H, float t, Vector3 down, float lean, Vector3 eyePos, Vector3 eyeUp, Color tint, float sputter)
        {
            feetTop.Clear(); feetTop.AddRange(Feet);
            if (feetTop.Count > MaxTongues) { feetTop.Sort((a, b) => b.Kw.CompareTo(a.Kw)); feetTop.RemoveRange(MaxTongues, feetTop.Count - MaxTongues); }
            int n = feetTop.Count; var mid = Vector3.zero; float kwSum = 0f;
            for (int i = 0; i < n; i++) { mid += feetTop[i].At * feetTop[i].Kw; kwSum += feetTop[i].Kw; }
            mid = kwSum > 0f ? mid / kwSum : n > 0 ? feetTop[0].At : transform.position;
            float reach = 0.15f; for (int i = 0; i < n; i++) { var d = feetTop[i].At - mid; reach = Mathf.Max(reach, new Vector2(d.x, d.z).magnitude + 0.15f); }
            float best = 0f; var near = nearK;
            for (int i = 0; i < n; i++) { var d = feetTop[i].At - mid; near[i] = 0.68f + 0.32f * (1f - Mathf.Clamp01(new Vector2(d.x, d.z).magnitude / reach)); best = Mathf.Max(best, near[i]); }
            int tallest = 0; for (int i = 1; i < n; i++) if (near[i] > near[tallest]) tallest = i;
            for (int k = 0; k < MaxTongues; k++)
            {
                bool on = k < n && H > 0.03f;
                if (tongue[k].gameObject.activeSelf != on) tongue[k].gameObject.SetActive(on); if (!on) continue;
                var f = feetTop[k];
                // wind: harder, faster flicker
                float n1 = Mathf.PerlinNoise(t * 3.1f * (1f + 1.5f * lean), tongueSeed[k]), n2 = Mathf.PerlinNoise(t * 9f * (1f + lean), tongueSeed[k] + 7f);
                float own = 0.235f * Mathf.Pow(Mathf.Max(0f, f.Kw), 0.4f);
                // the length along its axis: in wind longer along the wind (laid over ~54 deg, so it stands lower)
                float h = Mathf.Max(own, H * near[k] / Mathf.Max(0.01f, best)) * (0.94f + 0.2f * n1) * (1f + 0.1f * (n2 - 0.5f) * (1f + 3f * lean)) * (1f + 0.25f * lean);
                h *= Mathf.Sqrt(GE.Survival.Core.SizeLook.Wood); // SIZE-C: the tongues drawn up with the wood (sqrt: x1.4 at x2 wood; the heat, the light and the kW as they are)
                // across the view: a lying segment shows its length, a standing one only its thickness
                var ax = f.Axis.sqrMagnitude > 1e-6f ? f.Axis.normalized : Vector3.right; var toEye0 = eyePos - f.At; toEye0.y = 0f;
                float lying = 1f - Mathf.Abs(ax.y), across = toEye0.sqrMagnitude > 1e-6f ? Mathf.Abs(Vector3.Dot(Vector3.Cross(Vector3.up, toEye0.normalized), ax)) : 1f;
                float w = Mathf.Min((2.5f * f.R + 0.06f + 0.8f * f.Len * lying * across) * (0.85f + 0.3f * n2), 0.55f * h) / (1f + 0.35f * lean);
                var sway = new Vector3(Mathf.PerlinNoise(t * 2f, tongueSeed[k] + 3f) - 0.5f, 0f, Mathf.PerlinNoise(t * 2f, tongueSeed[k] + 5f) - 0.5f) * 0.35f;
                var up = (Vector3.up + down * (lean * 1.4f) + sway * (1f - lean)).normalized;   // in wind the tongue lies over downwind (~54 deg at 8 m/s)
                var world = f.At + Vector3.up * (f.R * 0.6f) + new Vector3(n2 - 0.5f, 0f, n1 - 0.5f) * 0.02f;   // its foot in the top of the wood
                var toEye = eyePos - world; var side = Vector3.Cross(up, toEye).normalized; if (side.sqrMagnitude < 1e-4f) side = Vector3.right;
                var fwd = Vector3.Cross(side, up); var rot = Quaternion.LookRotation(-fwd, up); float steep = 0f;
                if (SteepFace) { var te = toEye.normalized; steep = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.5f, 0.94f, te.y)); if (steep > 0f) rot = Quaternion.Slerp(rot, Quaternion.LookRotation(-te, Vector3.Lerp(up, eyeUp, steep)), steep); }
                float along;
                {   // seen along its axis (the wind blowing at the eye or away): the card turns to face the eye standing up, low and
                    // wide (a flame laid toward you looks squat), so no view makes it vanish and the tongues do not fan out like a burst
                    var te = toEye.normalized; along = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.45f, 0.85f, Mathf.Abs(Vector3.Dot(up, te))));
                    if (along > 0f) rot = Quaternion.Slerp(rot, Quaternion.LookRotation(-te, eyeUp), along);
                }
                bool isBody = k == tallest && n >= 3 && BodyShader && bodyMat;   // the merged column over the middle: the flame body; the rest painted tongues
                float qh = h * 1.4f * (1f - 0.45f * steep) * (1f - 0.45f * along), qw = w * 1.9f * (isBody ? 1.5f : 1f) * (1f - 0.55f * steep) * (1f + 0.35f * along);   // x1.9: the painted flame fills about half its card; from above: thin (the wood shows)
                tongue[k].SetPositionAndRotation(world + rot * Vector3.up * (qh * (isBody ? 0.47f : 0.42f)), rot); tongue[k].localScale = new Vector3(qw, qh, 1f);
                var mk = isBody ? bodyMat : woodFlameMat; if (tongueR[k].sharedMaterial != mk) tongueR[k].sharedMaterial = mk;
                // by day: saturated orange with a yellow core (the white of the painted core tinted), opaque; at dusk as painted
                var c = tint * Color.Lerp(Color.white, new Color(1f, 0.75f, 0.45f), dayness); c.a = Mathf.Lerp(0.97f, 0.6f, sputter) * (0.88f + 0.12f * n2) * (1f - 0.35f * steep);
                mpb.SetFloat(SoftId, 0.12f); mpb.SetFloat(AddShareId, Mathf.Lerp(0.6f, 0.1f, dayness));
                float acrossW = Vector3.Dot(down, rot * Vector3.right) * lean;
                mpb.SetFloat(SeedId, tongueSeed[k] * 0.37f); mpb.SetVector(WindId, new Vector4(acrossW * 0.2f, 1f + 1.5f * lean, acrossW, lean));
                mpb.SetColor(ColorId, c); mpb.SetColor(BaseColorId, c); tongueR[k].SetPropertyBlock(mpb);
            }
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

            // ---- the wood: each piece as itself (FirePieces) ----
            if (Source == null && !oil && --findWait <= 0)
            {
                findWait = 30; if (!rig) rig = FindAnyObjectByType<FireRig>();
                if (rig) foreach (var f in rig.Fires) if (f.V == this) { Source = f.B; break; }
            }
            var list = Source != null ? Source.Pieces : StandIn(pieces, woodKg, wet, lit);
            { var e0 = Eye ? Eye : Camera.main; RankAll(e0 ? e0.transform.position : at); }
            if (!Cheap || (++cheapTick & 3) == 0 || piecesV.Shown == 0) piecesV.Show(list, look.Glow, drowned, t); else piecesV.Landed = 0;   // FLAME-3: far fires place their wood every 4th call

            bool few = !oil && piecesV.LitN > 0 && piecesV.LitN <= 2;
            var litMid = Vector3.zero;
            if (!oil && piecesV.LitN > 2) { for (int i = 0; i < piecesV.LitN; i++) litMid += piecesV.LitAt[i]; litMid /= piecesV.LitN; float top = 0f; for (int i = 0; i < piecesV.LitN; i++) top = Mathf.Max(top, piecesV.LitAt[i].y); float ly = piecesV.RoundLit ? Mathf.Min(top, 0.45f) : Mathf.Min(top * 0.8f, 0.3f); ly = Mathf.Max(ly, Mathf.Min(piecesV.PileTop * 0.55f, 0.9f)); litMid *= 0.6f; litMid.y = ly; }   // PILE-1: a tall pile lifts the flame's foot into it   // the flame stands on the wood (a round lifts it)

            // ---- the flame: height, breadth and tongue count from the output; the size class sits on the steps (FLAME LOOK) ----
            float kwp = Mathf.Max(0f, kw); litNow = lit < 0 ? Mathf.Max(1, pieces) : lit;
            float H = OnWood ? (Feet.Count > 0 ? look.FlameM : 0f) : oil ? Mathf.Min(look.FlameM, 2.5f) * 1.25f : FlameHeight(look.Size, kwp, litNow);   // a pool of oil burns about 2 m tall
            // TEEPEE: the flame stands on the lit pile: 1.4x its top x the draw (an open teepee ~2x) when enough wood burns in it
            Draw = look.Draw > 0f ? look.Draw : DrawOf(piecesV.LitTop, piecesV.LitRadius);   // PILE-2: the rules' draw (the same number the burn uses)
            bool body = !oil && OneBody && H > 0.03f && piecesV.LitN > 2;   // PILE-2: a lit pile burns as one flame body wrapping it
            if (body) H = Mathf.Max(0.35f, piecesV.LitTop * (1f + 2f * (Draw - 1f)) * (0.6f + 0.4f * Mathf.Sqrt(Mathf.Clamp01(piecesV.LitKg / 10f))));   // 1x the pile (a heap) to 2x (an open teepee, the director's bonfire)
            else if (!oil && H > 0.03f) H = Mathf.Min(2.6f, Mathf.Max(H, 1.4f * Draw * piecesV.LitTop * Mathf.Sqrt(Mathf.Clamp01(piecesV.LitKg / 10f))));
            int want = H < 0.03f ? 0 : oil ? (PoolRadius > 0f ? 1 : Cheap ? 4 : MaxTongues) : Mathf.Clamp(Mathf.Max(Mathf.RoundToInt(TongueCount(kwp)), PileTongues(piecesV.LitRadius)), 1, Mathf.Max(1, Mathf.Min(MaxTongues, litNow + 2)));
            if (body) want = Mathf.Min(want, Cheap ? 2 : BodyTongues);
            float spread = oil ? (PoolRadius > 0f ? PoolRadius * 0.8f : piecesV.Shown > 0 ? 0.3f + 1.2f * piecesV.PileRadius : 1.6f + 0.25f * Mathf.Sqrt(kwp)) :   /* FLAME-3: oil on a fire flares over the pile, not a wall */ Mathf.Max(BedRadius(kwp) * 0.55f / 0.2f, PileSpread(piecesV.LitRadius));   // the tongues over the inner half of the bed (one flame body); PILE-1: over the lit pile
            float dying = Mathf.Clamp01(1f - H / 0.25f);                                // small flames waver and drop out
            float sputter = Mathf.Clamp01((steam - 0.2f) / 0.6f);                        // water fights it: gaps
            var tint = oil ? new Color(0.95f, 0.6f, 0.4f) :   // FLAME-3: oil burns sooty: darker, redder tongues under heavy smoke
                       Color.Lerp(Color.white, new Color(0.9f, 0.45f, 0.3f), Mathf.Max(sputter * 0.8f, dying * 0.5f));
            var eye = Eye ? Eye : Camera.main; var eyePos = eye ? eye.transform.position : at + Vector3.back * 5f; var eyeUp = eye ? eye.transform.up : Vector3.up;
            // NIGHT-GLOW: how much the air (snowfall, fog) eats at 40 m; the flame shader then stops letting the fog through past 12 m
            float dayness = Dayness(), scatter = Mathf.Clamp01((0.56f - Fog40()) / 0.43f) * (1f - dayness); mpb.SetFloat(ScatterId, scatter); mpb.SetFloat(AddShareId, Mathf.Lerp(0.8f, 0.35f, dayness));   // calm 0, snowfall and blizzard 1; by day 0 (as before)
            if (OnWood) WoodTongues(WoodDay(), H, t, down, lean, eyePos, eyeUp, tint, sputter);
            else
            for (int k = 0; k < MaxTongues; k++)
            {
                bool on = k < want;
                float n1 = Mathf.PerlinNoise(t * 3.1f, tongueSeed[k]), n2 = Mathf.PerlinNoise(t * 9f, tongueSeed[k] + 7f);
                float gate = Mathf.Max(dying * 0.6f, sputter * 0.5f);                     // share of the time a tongue is out
                if (on && k > 0 && gate > 0f && Mathf.PerlinNoise(t * 6f, tongueSeed[k] + 31f) < gate) on = false;
                if (tongue[k].gameObject.activeSelf != on) tongue[k].gameObject.SetActive(on); if (!on) continue;
                float rank = k == 0 ? 1f : 0.62f + 0.3f * Mathf.PerlinNoise(tongueSeed[k], 1.3f);    // the middle one is the tallest
                // one or two pieces lit (a fire catching, the last stick): the tongues sit on them, small while they catch;
                // more: one flame body over the lit pieces (the ring, centred on them)
                bool onPiece = few && k < piecesV.LitN; float caughtK = onPiece ? piecesV.LitCaught[k] : 1f;
                float h = H * rank * (0.55f + 0.45f * caughtK) * (0.82f + 0.3f * n1) * (1f + 0.18f * (n2 - 0.5f)) * (1f + 0.35f * lean);
                float w = Mathf.Max(0.07f, h * (oil ? 0.6f : 0.46f) / (1f + 0.35f * lean) * (0.75f + 0.5f * n2) + 0.05f);   // tall, thin and uneven
                if (!oil && piecesV.LitN > 2) w = Mathf.Min(w, (0.15f + 0.8f * piecesV.LitRadius) * (0.75f + 0.5f * n2));   // TEEPEE: no wider than the lit pile's base (one column, the wood shows round it)
                if (body)
                {   // PILE-2: tongue 0 is the body, as wide as the pile, the full height; the others narrower and lower round it: the tips
                    float rk = k == 0 ? 1f : 0.7f + 0.35f * Mathf.PerlinNoise(tongueSeed[k], 1.3f);   // FLAME-3: the side tongues lick up past the body
                    h = H * rk * (0.9f + 0.15f * n1) * (k == 0 ? 1f - 0.45f * lean : 1f + 0.25f * lean);   /* FLAME-4: the body low and hot on the wood in wind, the tongues long */ w = (k == 0 ? 0.25f + 1.6f * Mathf.Max(piecesV.PileRadius, piecesV.LitRadius) :   /* FLAME-4: fuller at the foot */ (0.08f + 0.8f * piecesV.LitRadius)) * (0.9f + 0.2f * n2) * (1f - 0.2f * lean * lean);   // FLAME-3 WIND: long and narrow, lying downwind (not a ball)   // WIND: shorter and flatter   // the texture's flame fills about half the quad
                }
                // the base: spread over the bed (oil: over the pool), sways a little
                var b = (onPiece && !body ? piecesV.LitAt[k] - Vector3.up * 0.02f : litMid + new Vector3(tongueAt[k].x, 0f, tongueAt[k].y) * (body ? 2.2f * piecesV.LitRadius : spread)) + new Vector3(n2 - 0.5f, 0f, n1 - 0.5f) * 0.03f;
                if (body) b.y = Mathf.Min(b.y, 0.05f);
                if (body && k > 0) b += down * (lean * 0.6f * piecesV.LitRadius);   // FLAME-4: the streaming tongues leave from the lee half of the pile   // FLAME-3: the body starts inside the pile, at its foot (no gap under the flame)
                // the axis: up, bent downwind by the wind (plus a little sway of its own)
                var sway = new Vector3(Mathf.PerlinNoise(t * 2f, tongueSeed[k] + 3f) - 0.5f, 0f, Mathf.PerlinNoise(t * 2f, tongueSeed[k] + 5f) - 0.5f) * 0.35f;
                var up = (Vector3.up + down * (lean * (body ? (k == 0 ? 0.4f : 0.75f + 1.1f * lean) : 0.75f)) + sway * (1f - lean)).normalized;   // FLAME-4: the body bends ~29 deg and stays on the wood; the tongues lie over ~62 deg   // FLAME-3: the body lies over ~59 deg at 8 m/s, low over the wood  // full wind: ~37 deg over (its height still reads)
                var world = at + b + Vector3.up * 0.02f;
                // face the camera around the bent axis
                var toEye = eyePos - world; var side = Vector3.Cross(up, toEye).normalized; if (side.sqrMagnitude < 1e-4f) side = Vector3.right;
                var fwd = Vector3.Cross(side, up);
                var rot = Quaternion.LookRotation(-fwd, up); float steep = 0f;
                if (SteepFace) { var te = toEye.normalized; steep = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.5f, 0.94f, te.y)); if (steep > 0f) rot = Quaternion.Slerp(rot, Quaternion.LookRotation(-te, Vector3.Lerp(up, eyeUp, steep)), steep); }   // the eye's up: steady even straight above
                float qh = h * 1.4f * (1f - 0.3f * steep), qw = w * (1f + 0.35f * steep);
                if (body) { qh *= 1.15f * (1f - 0.35f * steep); qw *= 1f - 0.4f * steep; }   // FLAME-3: x1.15: the tips reach the draw's height from the foot   // PILE-2: from above the body must not cover the wood
                tongue[k].SetPositionAndRotation(world + rot * Vector3.up * (qh * (body && BodyShader ? 0.47f : piecesV.RoundLit && !few ? 0.5f : 0.42f) / 1f),   // on a round: the quad's foot at the round's top, the round shows under it
                     rot);
                tongue[k].localScale = new Vector3(qw, qh, 1f);   // the quad 1.4x the flame: its base is see-through, its top third wisps
                var c = tint; c.a = Mathf.Lerp(0.97f, 0.6f, sputter) * (0.88f + 0.12f * n2);
                var mk = (body || oil) && BodyShader && bodyMat ? bodyMat : flameMat; if (tongueR[k].sharedMaterial != mk) tongueR[k].sharedMaterial = mk;   // PILE-2: the tutorial-2 flame body
                mpb.SetFloat(SeedId, tongueSeed[k] * 0.37f);
                // WIND (director 12-12): the body's top sheared downwind (in the card: the wind's share across it; along the view the
                // bent axis above already moves the card's top downwind in the world), the noise panning sideways with it, faster
                // flicker as the wind rises (gusts come in through the wind at the fire)
                float across = Vector3.Dot(down, rot * Vector3.right) * lean;
                mpb.SetVector(WindId, new Vector4(across * (body && k == 0 ? 0.1f : 0.2f), 1f + 1.5f * lean, across, body && k == 0 ? 0f : lean));   // FLAME-4: the body over the wood stays whole; only the tongues tear   // w: the wind's strength: torn, streaked tongues
                mpb.SetColor(ColorId, c); mpb.SetColor(BaseColorId, c); tongueR[k].SetPropertyBlock(mpb);
            }

            { // FLAME-3 crown (see Crown)
              float st = 0f; var cAt = at + new Vector3(litMid.x, 0.04f, litMid.z);
              if (Crown && body && BodyShader && bodyMat && !Cheap) { var te = (eyePos - cAt).normalized; st = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.55f, 0.9f, te.y)); }
              for (int k = 0; k < CrownN; k++)
              {
                  float cs = seed * 7.3f + k * 13.1f, fl = Mathf.PerlinNoise(t * (2.5f + 0.4f * k), cs);   // FLAME-4: each card its own phase
                  bool on = st > 0.02f && fl > 0.3f; if (crown[k].gameObject.activeSelf != on) crown[k].gameObject.SetActive(on); if (!on) continue;
                  float ang = (cs * 47f % 360f + (8f + 5f * (k % 3)) * t * (k % 2 == 0 ? 1f : -1f) + 40f * (Mathf.PerlinNoise(t * 0.3f, cs + 2f) - 0.5f)) * Mathf.Deg2Rad;
                  var outDir = new Vector3(Mathf.Cos(ang), 0f, Mathf.Sin(ang)) + down * lean * 0.8f;
                  var ax = (outDir.normalized * 0.82f + Vector3.up * 0.57f).normalized;   // 35 degrees up
                  float len = (0.15f + 0.7f * piecesV.LitRadius + 0.15f * H) * (0.5f + 0.6f * Mathf.PerlinNoise(cs, 4.2f)) * (0.8f + 0.4f * fl);   // smaller, uneven
                  var sd = Vector3.Cross(Vector3.up, outDir).normalized; var nrm = Vector3.Cross(sd, ax);
                  crown[k].SetPositionAndRotation(cAt + ax * len * 0.45f, Quaternion.LookRotation(nrm, ax)); crown[k].localScale = new Vector3(len * 0.7f, len, 1f);   // FLAME-5: wider (the soft edge eats the outer third)
                  var cc = tint; cc.a = 1.0f * st * Mathf.Clamp01((fl - 0.3f) * 4f); mpb.SetColor(ColorId, cc); mpb.SetColor(BaseColorId, cc); mpb.SetFloat(SeedId, seed + k * 13.7f);
                  mpb.SetVector(WindId, new Vector4(0f, 1f + 1.5f * lean, 0f, lean)); crownR[k].SetPropertyBlock(mpb);
              } }

            // ---- the glow round the flame (and over an ember bed): additive, lets the fog through, so the fire is found from afar ----
            float glowSize = H > 0.03f ? Mathf.Max(0.9f + 1.6f * H, 0.8f + 0.15f * Mathf.Min(kwp, 40f), 1.2f + 2.5f * piecesV.LitRadius) : 0.5f + 0.9f * look.Glow;   // PILE-1: at least the lit pile's breadth   // kW sets it: laid over by wind, the glow still tells Steady from Big
            if (TightGlow && H > 0.03f) glowSize = Mathf.Min(glowSize, 0.6f + 1.2f * H + 1.5f * piecesV.LitRadius);
            float glowCut = TightGlow ? 0.6f : 1f;   // PILE-2: the halo hugs the flame
            float glowI = drowned ? 0f : H > 0.03f ? 0.22f + 0.28f * Mathf.Sqrt(Mathf.Min(kwp, 40f) / 40f) : 0.28f * look.Glow;
            glowI *= (0.9f + 0.1f * Mathf.PerlinNoise(t * 6f, seed + 11f)) * glowCut;
            if (OnWood) glowI *= Mathf.Lerp(1f, 0.08f, WoodDay());   // FIRE-VIEW-W 2: a fire barely lights snow at noon; the glow follows the ambient light
            bool glowOn = glowI > 0.01f; if (glowQ.gameObject.activeSelf != glowOn) glowQ.gameObject.SetActive(glowOn);
            if (glowOn)
            {
                var gc = at + Vector3.up * (H > 0.03f ? 0.4f * H : 0.08f) + down * (lean * 0.35f * H);
                // NIGHT-GLOW air glow: past 15 m the halo widens (to 1.5x at 40 m) so a fire stays a soft dot, not a point; in snowfall
                // or fog it spreads wider and dimmer (the light scattered in the air) and the shader lets the fog eat it with distance
                float far = Mathf.Clamp01((Vector3.Distance(gc, eyePos) - 15f) / 25f);
                float gs = glowSize * (1f + 0.5f * far) * (1f + 0.6f * scatter), gi = glowI * (1f - 0.3f * scatter);
                glowQ.SetPositionAndRotation(gc, Quaternion.LookRotation(gc - eyePos, Vector3.up)); glowQ.localScale = new Vector3(gs, gs, 1f);
                var gcol = H > 0.03f ? new Color(1f, 0.5f, 0.15f, gi) : new Color(1f, 0.25f, 0.05f, gi);
                mpb.SetColor(ColorId, gcol); mpb.SetColor(BaseColorId, gcol); glowR.SetPropertyBlock(mpb);
            }

            // ---- the bed of coals: lumps with glowing seams; breadth from the coals and the fire, glow breathes; dead = black ----
            float breathe = 0.8f + 0.2f * Mathf.Sin(t * 1.7f + seed) * Mathf.PerlinNoise(t * 0.7f, seed + 5f) + 0.15f * (Mathf.PerlinNoise(t * 7f, seed) - 0.5f);
            float glow = drowned ? 0f : Mathf.Clamp01(Mathf.Max(look.Glow, H > 0.03f && !oil ? 0.55f : 0f) * breathe * (1f + 0.3f * dying));   // flames over it light the bed even before coals build up
            var hot = Color.Lerp(s.coalCold, s.coalHot * 1.6f, glow);
            if (drowned || (look.Size == FireSize.Dead && !oil)) hot = new Color(0.05f, 0.045f, 0.045f);
            coalMat.color = hot; bool bedOn = !OnWood && (look.Glow > 0.01f || pieces > 0 || drowned || woodKg > 0f);
            if (coals.gameObject.activeSelf != bedOn) coals.gameObject.SetActive(bedOn);
            float bed = Mathf.Max(0.22f + 0.5f * Mathf.Sqrt(look.Glow), 2f * BedRadius(kwp) * (H > 0.03f ? Mathf.Clamp01(0.3f + 1.4f * look.Glow) : 0f), 0.2f + 0.4f * Mathf.Sqrt(left), 1.9f * piecesV.LitRadius);   // PILE-1: the coals under the lit pile
            if (piecesV.Shown > 0 && !oil) bed = Mathf.Min(bed, Mathf.Max(0.3f, (OneBody ? 1.3f : 2.4f) * piecesV.PileRadius));   // PILE-2: inside the teepee's foot   // TEEPEE: the coals lie under the wood, not as a plate round it
            coals.localScale = new Vector3(bed, 0.05f, bed); coals.localPosition = new Vector3(0f, 0.01f, 0f);
            KwShown = kwp;
            if (NearRank < LightNear || FireShadowPick.HasPlaceAt(transform.position)) { ShowLight(look, kwp, H, drowned ? 0f : dying, sputter, look.Size == FireSize.Dead && !oil); if (OnWood) lamp.intensity *= Mathf.Lerp(1f, 0.12f, WoodDay()) / DayBoost(); }
            else if (lamp.enabled) lamp.enabled = false;   // FLAME-3: far fires: no light (the halo and the coals still glow)
            // TEEPEE: a piece put on answers at once: sparks, a jump in light, a lick of flame climbing it (look only: the rules light it in their own time)
            { float dtv = Mathf.Clamp(t - lastT, 0f, 0.1f); lastT = t; bump = Mathf.Max(0f, bump - dtv / 0.8f);
              bool alive = !drowned && !oil && (H > 0.03f || look.Glow > 0.15f);
              if (alive && piecesV.Landed > 0) { sparks.Emit(6 + 5 * Mathf.Min(4, piecesV.Landed)); bump = 1f; }
              if (lamp) lamp.intensity *= 1f + 0.35f * bump * bump;
              if (farK > 0f || farLamp) FarLamp();
              for (int k = 0; k < FirePieces.MaxLicks; k++)
              {
                  bool on = alive && !Cheap && k < piecesV.LickN; if (lick[k].gameObject.activeSelf != on) lick[k].gameObject.SetActive(on); if (!on) continue;
                  float age = piecesV.LickAge[k] / FirePieces.LickS, climb = Mathf.Clamp01(age / 0.35f), fade = 1f - Mathf.Clamp01((age - 0.45f) / 0.55f);
                  Vector3 f0 = at + piecesV.LickFoot[k], f1 = at + piecesV.LickTop[k];
                  var axis = Vector3.Lerp((f1 - f0).normalized, Vector3.up, 0.5f).normalized;
                  float lh = (0.12f + 0.4f * climb) * (0.5f + 0.5f * fade), lw = 0.07f + 0.07f * climb;
                  var b0 = Vector3.Lerp(f0, f1, 0.1f + 0.45f * climb);
                  var toE = eyePos - b0; var sd = Vector3.Cross(axis, toE).normalized; if (sd.sqrMagnitude < 1e-4f) sd = Vector3.right; var fw = Vector3.Cross(sd, axis);
                  lick[k].SetPositionAndRotation(b0 + axis * lh * 0.42f, Quaternion.LookRotation(-fw, axis)); lick[k].localScale = new Vector3(lw, lh, 1f);
                  var lc = tint; lc.a = 0.95f * fade; mpb.SetColor(ColorId, lc); mpb.SetColor(BaseColorId, lc); lickR[k].SetPropertyBlock(mpb);
              } }

            // ---- smoke, steam, sparks: all lean with the wind ----
            var wind = new Vector3(windToward.x, 0f, windToward.y) * windMs * 0.6f;
            // FLAME LOOK item 3: wet wood smokes more and paler (steam in it); snow thrown on: a burst of steam and smoke, then steam
            // while it boils off (Burn.SnowOnKg)
            float wetSmoke = look.Size == FireSize.Dead ? 0f : Mathf.Clamp01((wet - 0.1f) / 0.4f);
            float snowOn = Source != null ? Source.SnowOnKg : 0f;
            if (snowOn > snowOnWas + 0.2f && !oil) { this.steam.Emit(Mathf.Clamp(Mathf.RoundToInt(snowOn * 12f), 10, 60)); smoke.Emit(12); }
            snowOnWas = snowOn;
            smokeEm.rateOverTime = 2.6f * s.smokeRate * (look.Smoke + 0.9f * wetSmoke) * (oil ? 1.6f : 1f);   // many faint puffs, not a few strong ones
            // FIRE-VIEW-W 2: a wood fire's smoke follows its flaming wood (and the wet in it); embers alone give a thin pale wisp
            if (OnWood) smokeEm.rateOverTime = 2.6f * s.smokeRate * (H > 0.03f ? (look.Smoke + 0.9f * wetSmoke) * Mathf.Clamp(H / 0.7f, 0.3f, 1.6f) : 0.03f + 0.3f * wetSmoke);
            float colK = Mathf.Sqrt(Mathf.Min(kwp, 40f) / 14f);                                    // the column: taller and thicker with kW (1 at Steady)
            smokeMain.startSpeed = new ParticleSystem.MinMaxCurve(1.0f * (0.55f + 0.6f * colK), 1.4f * (0.55f + 0.6f * colK)); { float sz0 = 0.5f * (0.6f + 0.55f * colK); smokeMain.startSize = new ParticleSystem.MinMaxCurve(0.7f * sz0, 1.3f * sz0); }
            { var sc = Color.Lerp(Color.Lerp(s.smokeColor, s.steamColor, 0.45f * wetSmoke), s.sootColor, look.Soot);
              var sun = RenderSettings.sun; float day = sun && sun.enabled ? Mathf.Clamp01(sun.intensity) : 0f;   // by day the smoke reads grey against the white
              sc = Color.Lerp(sc, new Color(0.36f, 0.36f, 0.37f, sc.a), 0.6f * day * (1f - 0.6f * wetSmoke)); sc.a *= 0.42f + 0.2f * day;
              Honest(ref sc, s.steamColor, OnWood ? WoodDay() : dayness, kwp, H, colK);   // a wood fire: the firelit foot only when it is dark
              if (OnWood) { float wd = WoodDay(); var grey = new Color(0.3f, 0.3f, 0.31f, sc.a * 0.45f); sc = Color.Lerp(sc, grey, 0.85f * wd); }   // day smoke: thin grey, mostly see-through
              if (OnWood && H <= 0.03f) { var pale = Color.Lerp(sc, s.steamColor, 0.75f); pale.a = sc.a * 0.3f; sc = pale; }
              smokeMain.startColor = sc; steamMain.startColor = steamLit; }
            smokeVel.x = wind.x; smokeVel.z = wind.z;
            if (drowned && !wasDrowned && steamBurstWait <= 0f) { this.steam.Emit(60); steamBurstWait = 3f; } // the hiss: a burst of steam
            wasDrowned = drowned; steamBurstWait -= dt;
            steamEm.rateOverTime = 1.5f * s.steamRate * Mathf.Max(Mathf.Max(steam, Mathf.Clamp01(snowOn * 0.5f)), drowned && look.Glow > 0f ? 0.5f : 0f);
            if (OnWood && H <= 0.03f && !drowned && snowOn <= 0f) steamEm.rateOverTime = 0.3f * s.steamRate * steam;   // embers: a thin wisp of steam at most
            steamVel.x = wind.x * 0.5f; steamVel.z = wind.z * 0.5f;
            float sparkRate = H > 0.03f ? (4f + 2.5f * Mathf.Sqrt(Mathf.Max(0f, kw))) * (1f + 3f * lean) * (1f - sputter) : 0f;
            sparkEm.rateOverTime = sparkRate;
            sparkVel.x = down.x * windMs * 0.9f; sparkVel.z = down.z * windMs * 0.9f;
            if (OnWood)
            {   // FIRE-VIEW-W 2: short streaks, fewer, curled by the turbulence, gone within about 1.5 m (no laser lines)
                if (!woodSparks) WoodSparks();
                sparkEm.rateOverTime = sparkRate * 0.4f; sparkVel.x = down.x * windMs * 0.3f; sparkVel.z = down.z * windMs * 0.3f;
            }
        }

        // ---- NIGHT-GLOW: honest smoke. The puffs are unlit: by night their grey used to glow by itself, a pale column with no light
        // on it. Now their brightness follows the ambient light (by day: as before), plus the firelight on the column's foot, which
        // fades with height (a half at about 0.4 m + the flame's height, a fifth at twice that) and grows with the output. Steam the same.
        static readonly GradientAlphaKey[] puffAlpha = { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.15f), new GradientAlphaKey(0.55f, 0.5f), new GradientAlphaKey(0f, 1f) };
        readonly GradientColorKey[] smokeKeys = new GradientColorKey[5], steamKeys = new GradientColorKey[5];
        readonly Gradient smokeGrad = new Gradient(), steamGrad = new Gradient();
        Color steamLit; Vector4 honestWas = new Vector4(-1f, 0f, 0f, 0f);
        static readonly Color FireOnSmoke = new Color(1f, 0.55f, 0.25f);
        void Honest(ref Color sc, Color steamC, float day, float kw, float H, float colK)
        {
            // the night grey: smoke lit only by the night sky is a shade darker than the sky behind it (steam about the same);
            // by day (the white air) the colours as they were
            var air = RenderSettings.fogColor; float lum = 0.2126f * air.r + 0.7152f * air.g + 0.0722f * air.b;
            var baseS = Color.Lerp(air * 0.85f, sc, day); var baseT = Color.Lerp(air * 1.0f, steamC, day); baseS.a = sc.a; baseT.a = steamC.a;
            float fire = (1f - day) * (H > 0.03f ? 0.9f * Mathf.Sqrt(Mathf.Min(kw, 40f) / 14f) : 0f);   // the firelight on the foot
            float v = 1.2f * (0.55f + 0.6f * colK) * 6f;                                                   // about how high a puff gets in its life, m
            float t0 = Mathf.Clamp((0.4f + 1.0f * H) / v, 0.04f, 0.35f);
            sc = Lit(baseS, fire); steamLit = Lit(baseT, fire);
            var key = new Vector4(fire, t0, lum, day);
            if ((key - honestWas).sqrMagnitude < 1e-5f) return;   // the gradients only when the light changes
            honestWas = key;
            Keys(smokeKeys, baseS, sc, fire, t0); smokeGrad.SetKeys(smokeKeys, puffAlpha); smokeCol.color = smokeGrad;
            Keys(steamKeys, baseT, steamLit, fire, t0); steamGrad.SetKeys(steamKeys, puffAlpha); steamCol.color = steamGrad;
        }
        static readonly float[] keyAt = new float[5];
        static Color Lit(Color b, float fire) => new Color(Mathf.Min(1f, b.r + FireOnSmoke.r * fire), Mathf.Min(1f, b.g + FireOnSmoke.g * fire), Mathf.Min(1f, b.b + FireOnSmoke.b * fire), b.a);
        static void Keys(GradientColorKey[] k, Color b, Color top, float fire, float t0)
        {
            var at = keyAt; at[0] = 0f; at[1] = t0; at[2] = 2f * t0; at[3] = 4f * t0; at[4] = 1f;
            for (int n = 0; n < 5; n++)
            {
                float u = at[n] / t0, g = 1f / (1f + u * u);
                var c = Lit(new Color(b.r, b.g, b.b), fire * g);
                k[n] = new GradientColorKey(new Color(top.r > 1e-4f ? c.r / top.r : 1f, top.g > 1e-4f ? c.g / top.g : 1f, top.b > 1e-4f ? c.b / top.b : 1f), at[n]);
            }
        }
        // 1 by day, 0 by night, from the air colour (the white day's air 0.82, the night's 0.19; the sun is no guide here: the
        // valley's moon (0.35) is stronger than its white-day sun (0.25))
        // FIRE-VIEW-W 2: how much daylight a wood fire competes with: the fog colour (Dayness) or the ambient light, whichever is brighter
        public static float WoodDay() { var a = RenderSettings.ambientLight; return Mathf.Max(Dayness(), Mathf.Clamp01((0.2126f * a.r + 0.7152f * a.g + 0.0722f * a.b - 0.1f) / 0.3f)); }
        public static float Dayness() { var a = RenderSettings.fogColor; return Mathf.Clamp01((0.2126f * a.r + 0.7152f * a.g + 0.0722f * a.b - 0.19f) / 0.6f); }
        // how much of a thing 40 m away still shows through the scene's fog (1 = clear air)
        static float Fog40()
        {
            if (!RenderSettings.fog) return 1f;
            switch (RenderSettings.fogMode)
            {
                case FogMode.Linear: { float a = RenderSettings.fogStartDistance, b = RenderSettings.fogEndDistance; return b > a ? Mathf.Clamp01((b - 40f) / (b - a)) : 1f; }
                case FogMode.Exponential: return Mathf.Exp(-RenderSettings.fogDensity * 40f);
                default: { float x = RenderSettings.fogDensity * 40f; return Mathf.Exp(-x * x); }
            }
        }

        // firelight: a warm light that follows the fire's output; it flickers more as the fire dies or sputters; a faint red at ember.
        public Light Lamp => lamp;
        // PLAY-FIX (director 12-19): over 0, the flame light's pool ends here on the snow (m from the fire): the warm zone's edge.
        // PLAY-FIX 12-19: the warm edge of this fire, m (info for gates; the warm edge is fitted to where this light on the snow fades out)
        [System.NonSerialized] public float PoolM = -1f;
        // by day the pool on the snow is lost in the sun: brighten it with the sun (Lead: the pool must show a little by day too)
        float DayBoost() { var sun = RenderSettings.sun; return sun && sun.enabled ? 1f + 1.6f * Mathf.Clamp01(sun.intensity) : 1f; }
        void ShowLight(Burn.Look look, float kw, float H, float dying, float sputter, bool dead)
        {
            float rootKw = Mathf.Sqrt(kw), flameShare = Mathf.Clamp01(H / Mathf.Max(0.01f, s.lightFullFlameM));
            float wave = (Mathf.PerlinNoise(Time.time * 5f, seed + 3f) - 0.5f) * 2f;   // -1..1, slow-ish
            float fast = (Mathf.PerlinNoise(Time.time * 17f, seed + 9f) - 0.5f) * 2f;
            float flicker = 1f + s.lightFlicker * wave * (0.3f + 0.7f * flameShare) + (0.25f * dying + 0.3f * sputter) * fast * flameShare;
            // coals alone: a red glow on the snow round them, brighter the more coals (FLAME LOOK: was 0.35 at most, unseen past 2 m)
            float ember = Mathf.Max(s.emberLightIntensity, 0.9f) * Mathf.Clamp01(look.Glow), flame = s.lightPerSqrtKw * rootKw;
            float i = dead ? 0f : Mathf.Max(0f, Mathf.Lerp(ember, flame, flameShare) * flicker);
            if (lamp.enabled != i > 0.01f) lamp.enabled = i > 0.01f;
            lamp.intensity = i * DayBoost();
            lamp.range = Mathf.Lerp(Mathf.Max(s.emberLightRange, 2f + 2f * look.Glow), s.lightRange.x + s.lightRange.y * rootKw, flameShare);
            lamp.color = Color.Lerp(s.emberLightColor, s.lightColor, flameShare);
            lamp.transform.localPosition = new Vector3(0f, Mathf.Lerp(0.15f, Mathf.Clamp(0.5f * H, 0.3f, 0.9f), flameShare), 0f);
            if (TightGlow && !dead)
            {   // PILE-2: a tight warm pool with a fast falloff: the snow a metre or two out stays blue-white (the reference); the light
                // low in the pile (the wood shades it), its reach from the pile, not the kW; a little brighter near to keep the pool hot
                lamp.range = Mathf.Min(lamp.range, 1.8f + 2.2f * piecesV.PileRadius + 0.6f * H);
                lamp.intensity = Mathf.Min(lamp.intensity, 5f * DayBoost());
                lamp.color = Color.Lerp(lamp.color, new Color(1f, 0.45f, 0.16f), 0.6f * flameShare);
                lamp.transform.localPosition = new Vector3(0f, Mathf.Clamp(0.3f * H, 0.15f, 0.5f), 0f);
            }
            farK = 0f;
            float fs = OnWood ? 1f : flameShare;   // a wood fire's whole light comes through the glow (its flame share is near 0): all of it follows
            if (FireLight.On && PoolM > 0f && !dead && fs > 0f && lamp.enabled)
            {   // FIRE-LIGHT-1: the near lamp turned down (never brighter than today at 0.5 / 1 / 2 m) and a high far lamp, so the light at
                // the warm edge is the least he sees and falls off past it (FireLight.For); by the flame share on a fire without wood, so
                // the coals' own glow below the flame is left as it is. Planned on the lamp without its flicker: both lamps keep it
                var pl = FireLight.For(lamp.intensity / Mathf.Max(0.05f, flicker), lamp.range, lamp.transform.localPosition.y, PoolM, DayBoost()); LastPlan = pl;
                lamp.intensity *= Mathf.Lerp(1f, pl.near, fs); farK = pl.farPerNear * fs; farRange = pl.farRange; farH = pl.farH;
            }
        }

        // FIRE-LIGHT-1: the far lamp follows the near one (its flicker, the day, a piece put on) at farK of its intensity; made only when
        // the switch is first used, so with it off nothing changes
        void FarLamp()
        {
            bool on = FireLight.On && farK > 0f && lamp && lamp.enabled;
            if (on && !farLamp)
            {
                farLamp = new GameObject("Firelight far").AddComponent<Light>(); farLamp.transform.SetParent(transform, false);
                farLamp.type = LightType.Point; farLamp.shadows = LightShadows.None; farLamp.renderMode = LightRenderMode.ForcePixel;
            }
            if (!farLamp) return; if (farLamp.enabled != on) farLamp.enabled = on; if (!on) return;
            farLamp.intensity = Mathf.Min(FireLight.S.maxIntensity, lamp.intensity * farK); farLamp.range = farRange; farLamp.color = lamp.color;
            farLamp.transform.localPosition = new Vector3(0f, farH, 0f);
        }
        public Light FarLight => farLamp;
        [System.NonSerialized] public FireLight.Plan LastPlan;   // FIRE-LIGHT-1: the plan last used (for gates)

        // FLAME LOOK: the flame's height for the output. The class limits (2.5 / 8 / 22 kW) land on knee / waist / chest steps:
        // Small 0.35 -> 0.75 m, Steady 0.75 -> 1.25 m, Big 1.25 m up to 1.8 m; Ember shows no flame unless wood on it is lit
        // (licks <= 0.2 m); Dead none.
        static readonly float[] kwAt = { 2.5f, 8f, 22f, 60f }, hAt = { 0.35f, 0.75f, 1.25f, 1.8f };
        public static float FlameHeight(FireSize size, float kw, int litPieces)
        {
            if (size == FireSize.Dead) return 0f;
            if (size == FireSize.Ember || kw < kwAt[0]) return litPieces > 0 ? Mathf.Lerp(0.08f, 0.2f, Mathf.Clamp01(kw / kwAt[0])) : 0f;
            for (int k = 1; k < kwAt.Length; k++) if (kw < kwAt[k]) return Mathf.Lerp(hAt[k - 1], hAt[k], Mathf.Sqrt((kw - kwAt[k - 1]) / (kwAt[k] - kwAt[k - 1])));
            return hAt[hAt.Length - 1];
        }
        public static float TongueCount(float kw) => kw < kwAt[0] ? 2f : 2.6f + 1.25f * Mathf.Sqrt(kw);          // 5 kW 5, 14 kW 7, 30 kW 9
        // PILE-1: the tongues over a lit pile of this radius (m): the outer ones at about 3/4 of it (tongueAt reaches ~0.24 at 14)
        public static float PileSpread(float litRadius) => litRadius * 0.75f / 0.24f;
        // PILE-1: one tongue per 0.06 m of lit pile radius beyond the first 0.2 m, on top of the output's own count
        public static int PileTongues(float litRadius) => 2 + Mathf.RoundToInt(Mathf.Max(0f, litRadius - 0.2f) / 0.06f);
        public static float BedRadius(float kw) => Mathf.Min(0.8f, 0.12f + 0.0165f * Mathf.Max(0f, kw));          // 5 kW 0.2 m, 14 kW 0.35 m, 30 kW 0.62 m
        static readonly int SeedId = Shader.PropertyToID("_Seed"), WindId = Shader.PropertyToID("_Wind");
        static readonly int ColorId = Shader.PropertyToID("_Color"), BaseColorId = Shader.PropertyToID("_BaseColor"), ScatterId = Shader.PropertyToID("_Scatter"), AddShareId = Shader.PropertyToID("_AddShare");
        int litNow;

        // no burn to read (a tool's fire): stand-in pieces from the totals (rebuilt only when the count changes)
        System.Collections.Generic.List<FuelPiece> StandIn(int pieces, float woodKg, float wet, int lit)
        {
            if (pieces != standN)
            {
                stand.Clear(); standN = pieces;
                for (int k = 0; k < pieces; k++) stand.Add(new FuelPiece { Kg = woodKg / Mathf.Max(1, pieces), Cm = 5f, Water = wet * woodKg / Mathf.Max(1, pieces), Lit = lit < 0 || k < lit });
            }
            for (int k = 0; k < stand.Count; k++) { var p = stand[k]; p.Kg = woodKg / Mathf.Max(1, pieces); p.Water = wet * p.Kg; stand[k] = p; }
            return stand;
        }

        void OnDestroy()
        {
            all.Remove(this);
            foreach (var m in new[] { coalMat, woodMat }) if (m) Destroy(m);
            foreach (var ps in new[] { smoke, steam, sparks }) if (ps) { var r = ps.GetComponent<ParticleSystemRenderer>(); if (r && r.sharedMaterial) Destroy(r.sharedMaterial); }
        }
    }
}
