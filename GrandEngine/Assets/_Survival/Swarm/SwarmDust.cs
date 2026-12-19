using UnityEngine;

namespace GE.Survival.Swarm
{
    // SWARM-1e (Lead 12-19): kicked-up snow. Every runner throws low grey-white snow dust from its feet; one shared particle system for
    // the whole swarm, emitted by hand (no GameObject per agent). More bodies running together = a bigger, denser cloud, so a wave is
    // seen as a moving pale smudge before its dark bodies come out of the fog. The puffs take the day fog's near fade like the fire's
    // smoke (GE/ParticleVeil), so the look stays the director's. Grey box: every number is a start value.
    [System.Serializable]
    public sealed class SwarmDustSettings
    {
        [Tooltip("Snow dust: puffs a second per runner at full amount (0 = none)")] [Range(0f, 3f)] public float amount = 1f;
        [Tooltip("Share of the amount by day (0 = none by day, Lead 12-20: it does not read in the day fog); full by night")] [Range(0f, 1f)] public float byDay = 0f;
        [Tooltip("Puffs a second per runner at amount 1")] public float perS = 5f;
        [Tooltip("Only when running faster than this, m/s")] public float fromMs = 1.5f;
        [Tooltip("A puff lives this long, s (min, max)")] public Vector2 lifeS = new Vector2(2f, 3.2f);
        [Tooltip("A puff's size at the start, m (min, max); it grows this many times over its life")] public Vector2 sizeM = new Vector2(0.9f, 1.6f); public float growX = 3.5f;
        [Tooltip("Rises at this, m/s (min, max); takes this share of the runner's speed backward")] public Vector2 riseMs = new Vector2(0.7f, 1.6f); public float backX = 0.25f;
        [Tooltip("Colour; its alpha is the puff's strength")] public Color colour = new Color(0.93f, 0.94f, 0.96f, 0.42f);
        [Tooltip("Most puffs alive at once; most emitted in one frame")] public int max = 6000, perFrameMax = 500;
    }

    public sealed class SwarmDust : MonoBehaviour
    {
        public SwarmDustSettings settings = new SwarmDustSettings();
        SwarmRig rig; ParticleSystem ps; readonly float[] acc = new float[SwarmRig.Max];
        public int Emitted { get; private set; }  // read-outs (gates)
        public int Live => ps ? ps.particleCount : 0;
        public float Ms { get; private set; }     // this frame's CPU for the dust, ms
        public float Share { get; private set; } = 1f; // the amount now: byDay by day, 1 by night (no day clock in the scene = 1)
        GE.Survival.One.OneRig one; float lookT = -9f;

        void Awake() { rig = GetComponent<SwarmRig>(); }
        // PULSE-1: the blast throws the snow up: n puffs on a ring from r0 to r1 round c, flung out and up (day or night)
        public void Burst(Vector3 c, float r0, float r1, int n, float outMs, float upMs)
        {
            if (!rig || rig.Host == null || !rig.Host.Ready) return; if (!ps) Make(); var g = rig.Host.Ground;
            var ep = new ParticleSystem.EmitParams { applyShapeToPosition = false }; var col = settings.colour; col.a = Mathf.Min(1f, col.a * 1.8f);
            for (int i = 0; i < n; i++)
            {
                float ang = Random.value * Mathf.PI * 2f, r = Mathf.Lerp(r0, r1, Mathf.Sqrt(Random.value)); var d = new Vector3(Mathf.Cos(ang), 0f, Mathf.Sin(ang));
                var p = c + d * r; p.y = (g != null ? g.SurfaceHeight(p.x, p.z) : c.y) + 0.15f;
                ep.position = p; ep.velocity = d * outMs * Random.Range(0.6f, 1.2f) + Vector3.up * upMs * Random.Range(0.5f, 1.3f);
                ep.startSize = Random.Range(settings.sizeM.x, settings.sizeM.y) * 1.4f; ep.startLifetime = Random.Range(settings.lifeS.x, settings.lifeS.y) * 1.3f;
                ep.startColor = col; ps.Emit(ep, 1); Emitted++;
            }
        }
        public void Remake() { if (ps) Destroy(ps.gameObject); ps = null; } // after a size or life change (gates, tuning)

        void Make()
        {
            var S = settings; var go = new GameObject("swarm snow dust"); go.transform.SetParent(transform, false);
            ps = go.AddComponent<ParticleSystem>(); ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main; main.simulationSpace = ParticleSystemSimulationSpace.World; main.maxParticles = S.max; main.playOnAwake = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(S.lifeS.x, S.lifeS.y); main.startSize = new ParticleSystem.MinMaxCurve(S.sizeM.x, S.sizeM.y);
            main.startSpeed = 0f; main.gravityModifier = 0f; main.startRotation = new ParticleSystem.MinMaxCurve(0f, 2f * Mathf.PI);
            var em = ps.emission; em.enabled = false; var sh = ps.shape; sh.enabled = false;
            var sz = ps.sizeOverLifetime; sz.enabled = true; sz.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0f, 1f, 1f, S.growX));
            var col = ps.colorOverLifetime; col.enabled = true; var gr = new Gradient();
            gr.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                       new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.12f), new GradientAlphaKey(0.5f, 0.55f), new GradientAlphaKey(0f, 1f) });
            col.color = gr;
            var drag = ps.limitVelocityOverLifetime; drag.enabled = true; drag.drag = 1.6f; drag.limit = 99f;
            var r = go.GetComponent<ParticleSystemRenderer>(); r.renderMode = ParticleSystemRenderMode.Billboard; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false;
            r.sharedMaterial = Mat(); ps.Play();
        }

        // the fire smoke's material (FireView.ParticleMat): GE/ParticleVeil = the stock particle shader plus the day fog's near fade
        static Material Mat()
        {
            var veil = Shader.Find("GE/ParticleVeil"); var m = new Material(veil ? veil : Shader.Find("Universal Render Pipeline/Particles/Unlit")) { name = "swarm snow dust" };
            var tex = Soft(); m.SetTexture("_BaseMap", tex); m.mainTexture = tex;
            m.SetFloat("_Surface", 1f); m.SetFloat("_Blend", 0f); m.SetOverrideTag("RenderType", "Transparent");
            m.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha); m.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_ZWrite", 0f); m.SetFloat("_Cull", 0f); m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); m.renderQueue = 3000; return m;
        }
        // a soft ragged round puff, 64 px
        static Texture2D Soft()
        {
            const int n = 64; var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, name = "dust puff" };
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float u = (x + 0.5f) / n * 2f - 1f, v = (y + 0.5f) / n * 2f - 1f, d = Mathf.Sqrt(u * u + v * v);
                    float lump = Mathf.PerlinNoise(x * 0.11f + 3.1f, y * 0.11f + 7.7f) * 0.5f + 0.75f;
                    float a = Mathf.Clamp01((1f - d) * 1.6f) * lump; a *= a;
                    t.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(a)));
                }
            t.Apply(); return t;
        }

        void LateUpdate()
        {
            if (!rig || rig.Host == null || !rig.Host.Ready) return; var S = settings;
            if (S.amount <= 0f) { Ms = 0f; return; }
            var sw = System.Diagnostics.Stopwatch.StartNew();
            if (!ps) Make();
            if (!one && Time.unscaledTime - lookT > 1f) { lookT = Time.unscaledTime; one = FindAnyObjectByType<GE.Survival.One.OneRig>(); }
            Share = one && one.Clock != null ? Mathf.Lerp(S.byDay, 1f, Mathf.InverseLerp(0.65f, 0.35f, one.Clock.Light)) : 1f;
            if (Share <= 0f) { Ms = (float)sw.Elapsed.TotalMilliseconds; return; } // by day: none new; the last puffs fade out
            float dt = Time.deltaTime, rate = S.perS * S.amount * Share, from2 = S.fromMs * S.fromMs; int left = S.perFrameMax;
            var ep = new ParticleSystem.EmitParams { applyShapeToPosition = false };
            for (int k = 0; k < rig.Count && left > 0; k++)
            {
                if (!rig.IsAlive(k)) { acc[k] = 0f; continue; }
                var v = rig.Vel[k]; v.y = 0f; if (v.sqrMagnitude < from2) continue;
                acc[k] += dt * rate * Mathf.Clamp01(v.magnitude / 5f);
                while (acc[k] >= 1f && left > 0)
                {
                    acc[k] -= 1f; left--; Emitted++;
                    var p = rig.Pos[k]; p.x += Random.Range(-0.3f, 0.3f); p.z += Random.Range(-0.3f, 0.3f); p.y += 0.1f;
                    ep.position = p; ep.velocity = -v * S.backX + new Vector3(Random.Range(-0.4f, 0.4f), Random.Range(S.riseMs.x, S.riseMs.y), Random.Range(-0.4f, 0.4f));
                    ep.startColor = S.colour; ps.Emit(ep, 1);
                }
            }
            Ms = (float)sw.Elapsed.TotalMilliseconds;
        }
    }
}
