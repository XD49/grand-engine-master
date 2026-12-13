using System.Collections.Generic;
using GE.Survival.Fire;
using UnityEngine;

namespace GE.Survival.FireScene
{
    // SNOW-SMOTHER (director 12-13): hot wood buried in snow quenches over quenchS (WoodFire): this is the show of it. Where a segment
    // is being quenched, thick steam and grey smoke boil out of the snow top above it, and a loud hiss plays there; both fade with
    // the embers (1 - Quench x the heat left) and stop when it is out. The hiss is generated filtered noise (Sound is parked: a
    // placeholder). One steam system + one audio source per quench spot (spots within 0.8 m share one), at most 6 spots.
    public sealed class QuenchView : MonoBehaviour
    {
        public float Strength { get; private set; }   // the strongest spot this frame, 0..1 (the gate reads it)
        public int Spots { get; private set; }
        const int Max = 6;
        sealed class Spot { public GameObject Go; public ParticleSystem Steam, Smoke; public AudioSource Hiss; public Vector3 At; public float S, Want; }
        readonly List<Spot> spots = new List<Spot>();
        static AudioClip hissClip; static Material puffMat;

        public void Show(WoodFire w, float dt)
        {
            if (w == null) return;
            foreach (var sp in spots) sp.Want = 0f;
            foreach (var p in w.Pieces)
                foreach (var s in p.S)
                {
                    // SIZZLE (1): the hiss follows water on hot wood (a wet piece burning or glowing boils its water off), and the quench of embers under snow
                    bool hot = s.S == SegState.Burning || s.S == SegState.Ember;
                    float k = hot ? Mathf.Clamp01((s.Wet - 0.04f) / 0.3f) * Mathf.Clamp01(0.3f + 0.7f * s.Heat) : 0f;
                    if (s.S == SegState.Ember && s.Quench > 0f && s.Quench < 1f) k = Mathf.Max(k, (1f - s.Quench) * Mathf.Clamp01(0.4f + s.Heat));
                    if (k <= 0.01f) continue;
                    var xz = new Vector2(s.At.x, s.At.z); float top = w.Snow != null ? w.Snow.SurfaceAt(xz) : s.At.y;
                    var at = new Vector3(s.At.x, Mathf.Max(top, s.At.y), s.At.z);
                    Spot best = null; float bd = 0.8f * 0.8f;
                    foreach (var sp in spots) { float d = (sp.At - at).sqrMagnitude; if (d < bd) { bd = d; best = sp; } }
                    if (best == null)
                    {
                        foreach (var sp in spots) if (sp.Want <= 0f && sp.S <= 0.01f) { best = sp; break; }
                        if (best == null && spots.Count < Max) spots.Add(best = Make());
                        if (best == null) continue;
                        best.At = at;
                    }
                    best.Want = Mathf.Max(best.Want, k);
                }
            Strength = 0f; Spots = 0;
            foreach (var sp in spots)
            {
                // fast on, a short tail off (the last of the steam after the embers are dead)
                sp.S = sp.Want > sp.S ? Mathf.MoveTowards(sp.S, sp.Want, dt * 4f) : Mathf.MoveTowards(sp.S, sp.Want, dt * 0.8f);
                bool on = sp.S > 0.01f; sp.Go.transform.position = sp.At;
                var e1 = sp.Steam.emission; e1.rateOverTime = on ? 120f * sp.S : 0f;
                var e2 = sp.Smoke.emission; e2.rateOverTime = on ? 30f * sp.S : 0f;
                if (on && !sp.Hiss.isPlaying) sp.Hiss.Play();
                sp.Hiss.volume = Mathf.Clamp01(sp.S * 1.1f); sp.Hiss.pitch = 0.85f + 0.3f * sp.S;
                if (!on && sp.Hiss.isPlaying) sp.Hiss.Stop();
                if (on) { Spots++; Strength = Mathf.Max(Strength, sp.S); }
            }
        }

        Spot Make()
        {
            var go = new GameObject("Quench"); go.transform.SetParent(transform, false);
            var sp = new Spot { Go = go };
            sp.Steam = Puffs(go, "Steam", new Color(0.95f, 0.96f, 0.98f, 0.9f), 2.8f, 0.45f, 2.4f, 1.8f, 600);
            sp.Smoke = Puffs(go, "Smoke", new Color(0.42f, 0.42f, 0.44f, 0.7f), 3.2f, 0.3f, 2.2f, 0.9f, 120);
            sp.Hiss = go.AddComponent<AudioSource>(); sp.Hiss.clip = HissClip(); sp.Hiss.loop = true; sp.Hiss.spatialBlend = 1f;
            sp.Hiss.minDistance = 2f; sp.Hiss.maxDistance = 40f; sp.Hiss.rolloffMode = AudioRolloffMode.Linear; sp.Hiss.playOnAwake = false; sp.Hiss.volume = 0f;
            return sp;
        }

        static ParticleSystem Puffs(GameObject parent, string n, Color c, float life, float size0, float size1, float rise, int max)
        {
            var go = new GameObject(n); go.transform.SetParent(parent.transform, false); go.transform.localPosition = new Vector3(0f, 0.05f, 0f);
            var ps = go.AddComponent<ParticleSystem>(); ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main; main.startLifetime = new ParticleSystem.MinMaxCurve(life * 0.6f, life); main.startSpeed = new ParticleSystem.MinMaxCurve(rise * 0.5f, rise);
            main.startSize = new ParticleSystem.MinMaxCurve(size0 * 0.7f, size0 * 1.3f); main.startColor = c; main.maxParticles = max;
            main.simulationSpace = ParticleSystemSimulationSpace.World; main.startRotation = new ParticleSystem.MinMaxCurve(0f, 2f * Mathf.PI);
            var shape = ps.shape; shape.shapeType = ParticleSystemShapeType.Cone; shape.angle = 25f; shape.radius = 0.35f; shape.rotation = new Vector3(-90f, 0f, 0f);
            var sz = ps.sizeOverLifetime; sz.enabled = true; sz.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0f, 1f, 1f, size1 / size0));
            var col = ps.colorOverLifetime; col.enabled = true; var gr = new Gradient();
            gr.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                       new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.1f), new GradientAlphaKey(0.5f, 0.55f), new GradientAlphaKey(0f, 1f) });
            col.color = gr;
            var noise = ps.noise; noise.enabled = true; noise.strength = 0.4f; noise.frequency = 0.6f;
            var em = ps.emission; em.rateOverTime = 0f;
            var r = go.GetComponent<ParticleSystemRenderer>(); r.sharedMaterial = PuffMat(); r.renderMode = ParticleSystemRenderMode.Billboard;
            ps.Play(); return ps;
        }

        static Material PuffMat()
        {
            if (puffMat) return puffMat;
            const int N = 64; var t = new Texture2D(N, N, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Clamp, name = "quench puff" };
            var rng = new System.Random(7);
            for (int y = 0; y < N; y++) for (int x = 0; x < N; x++)
            {
                float dx = (x + 0.5f) / N * 2f - 1f, dy = (y + 0.5f) / N * 2f - 1f, r = Mathf.Sqrt(dx * dx + dy * dy);
                float a = Mathf.Clamp01(1f - r); a *= a * (0.75f + 0.25f * Mathf.PerlinNoise(x * 0.15f, y * 0.15f)) * 0.8f;
                t.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
            t.Apply();
            puffMat = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit"));
            puffMat.SetTexture("_BaseMap", t); puffMat.mainTexture = t;
            puffMat.SetFloat("_Surface", 1f); puffMat.SetFloat("_Blend", 0f); puffMat.SetOverrideTag("RenderType", "Transparent");
            puffMat.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha); puffMat.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            puffMat.SetFloat("_ZWrite", 0f); puffMat.SetFloat("_Cull", 0f); puffMat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); puffMat.renderQueue = 3000;
            return puffMat;
        }

        // SIZZLE (3): the placeholder hiss, 7 s so the loop is not heard: white noise high-passed (a sizzle, not a rumble), a slow uneven swell,
        // crackle pops; the last 0.5 s is crossfaded into the start so it loops clean; pops and the whole clip peak at about -6 dBFS (0.5)
        public static AudioClip HissClip()
        {
            if (hissClip) return hissClip;
            const int rate = 44100, n = rate * 7, fade = rate / 2, m = n + fade; var raw = new float[m]; var rng = new System.Random(3);
            float lp = 0f, prev = 0f, popAmp = 0f; int popLeft = 0;
            for (int i = 0; i < m; i++)
            {
                float w = (float)(rng.NextDouble() * 2.0 - 1.0);
                lp += 0.35f * (w - lp); float hp = w - lp;
                float ti = i / (float)rate;
                float swell = 0.7f + 0.18f * Mathf.Sin(2f * Mathf.PI * 0.43f * ti) + 0.12f * Mathf.Sin(2f * Mathf.PI * 1.17f * ti + 1.3f);
                if (popLeft <= 0 && rng.NextDouble() < 0.0004) { popLeft = 40 + rng.Next(80); popAmp = 0.25f + (float)rng.NextDouble() * 0.25f; }
                float pop = 0f; if (popLeft > 0) { pop = popAmp * (popLeft / 120f) * (float)(rng.NextDouble() * 2.0 - 1.0); popLeft--; }
                float v = hp * 0.32f * swell + pop; prev = 0.6f * prev + 0.4f * v; raw[i] = prev;
            }
            var d = new float[n]; System.Array.Copy(raw, d, n);
            for (int i = 0; i < fade; i++) { float t = i / (float)fade; d[i] = raw[n + i] * (1f - t) + raw[i] * t; }
            float peak = 0f; foreach (var x in d) peak = Mathf.Max(peak, Mathf.Abs(x));
            if (peak > 0.5f) { float g = 0.5f / peak; for (int i = 0; i < n; i++) d[i] *= g; }
            hissClip = AudioClip.Create("quench hiss (placeholder, 7 s loop)", n, 1, rate, false); hissClip.SetData(d, 0);
            return hissClip;
        }

        void OnDestroy() { foreach (var sp in spots) if (sp.Go) Destroy(sp.Go); }
    }
}
