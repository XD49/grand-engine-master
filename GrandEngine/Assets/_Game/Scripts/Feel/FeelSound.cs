using UnityEngine;

namespace GrandEngine.Feel
{
    // FEEL-1: short, dry sounds made in code (no files). Its own few voices, so it never steals one from Sfx.
    public static class FeelSound
    {
        public static AudioClip Break, FarCall, Ting, Clang, Thud, Heart, Horn, HornHard, Wind, Exhale, Crash, Clink, Tick, Tell;
        static AudioSource[] pool; static AudioSource wind; static int next; static uint seed = 2463534242;
        static float Noise() { seed ^= seed << 13; seed ^= seed >> 17; seed ^= seed << 5; return seed / 4294967296f * 2f - 1f; }
        static float Sin(float t, float f) => Mathf.Sin(2f * Mathf.PI * f * t);
        static float Env(float t, float decay) => t < 0f ? 0f : Mathf.Exp(-decay * t) * Mathf.Clamp01(t * 400f);
        static float Swell(float k) => Mathf.Clamp01(k * 8f) * Mathf.Clamp01((1f - k) * 5f); // in fast, hold, out
        static FeelSound() { Build(); } // the clips exist before the first sound names one (review: the first hit was silent)
        public static AudioClip Make(string name, float len, System.Func<float, float, float> fn)
        {
            int rate = 44100, n = Mathf.CeilToInt(len * rate); var d = new float[n];
            for (int i = 0; i < n; i++) d[i] = Mathf.Clamp(fn(i / (float)rate, i / (float)n), -1f, 1f);
            var c = AudioClip.Create(name, n, 1, rate, false); c.SetData(d, 0); return c;
        }
        public static void Build()
        {
            if (Ting) return;
            Ting = Make("feel ting", 0.12f, (t, k) => (Sin(t, 2150f) * 0.5f + Sin(t, 3380f) * 0.3f) * Env(t, 45f) + Noise() * Env(t, 160f) * 0.4f);
            Clang = Make("feel clang", 0.4f, (t, k) => (Sin(t, 410f) * 0.5f + Sin(t, 1130f) * 0.3f + Sin(t, 1790f) * 0.2f) * Env(t, 11f) + Noise() * Env(t, 60f) * 0.5f);
            Thud = Make("feel thud", 0.3f, (t, k) => Sin(t, 70f - 30f * k) * Env(t, 12f) * 0.95f + Noise() * Env(t, 70f) * 0.2f);
            Heart = Make("feel heart", 0.42f, (t, k) => Sin(t, 52f) * Env(t, 22f) * 0.9f + Sin(t - 0.2f, 46f) * Env(t - 0.2f, 24f) * 0.7f);
            float lp = 0f; Horn = Make("feel horn", 2.2f, (t, k) => { float s = 0f; for (int h = 1; h <= 5; h++) s += Sin(t, 98f * h * (1f + 0.004f * Sin(t, 5f))) / h; lp += (s - lp) * 0.12f; return lp * Swell(k) * 0.55f; });
            HornHard = Make("feel horn hard", 0.9f, (t, k) => { float s = 0f; for (int h = 1; h <= 7; h++) s += Sin(t, 147f * h) / h; return Mathf.Clamp(s * 1.6f, -1f, 1f) * Swell(k) * 0.6f; });
            float w = 0f; Wind = Make("feel wind", 3f, (t, k) => { w += (Noise() - w) * (0.02f + 0.015f * Sin(t, 1f / 3f)); return w * 2.2f * (0.75f + 0.25f * Sin(t, 2f / 3f)); }); // loops: whole cycles in 3 s
            Crash = Make("feel crash", 0.8f, (t, k) => Noise() * Env(t, 6f) * 0.7f + Sin(t, 58f - 20f * k) * Env(t, 7f) * 0.8f + Sin(t, 233f) * Env(t, 14f) * 0.25f);
            Clink = Make("feel clink", 0.25f, (t, k) => (Sin(t, 2637f) * 0.5f + Sin(t, 3951f) * 0.3f + Sin(t, 5274f) * 0.15f) * Env(t, 22f));
            Tick = Make("feel tick", 0.05f, (t, k) => Sin(t, 1500f) * Env(t, 110f) * 0.8f);
            // FUN-1e: the raider's strike tell, 0.3 s: a hard metal whine that climbs (220 to 880 Hz) and stops dead as the strike lands
            float tph = 0f; Tell = Make("feel tell", 0.3f, (t, k) => { tph += (220f + 660f * k * k) / 44100f; float s = Mathf.Sin(2f * Mathf.PI * tph) * 0.55f + Mathf.Sin(4f * Mathf.PI * tph) * 0.25f + Mathf.Sin(6f * Mathf.PI * tph) * 0.12f; return s * Mathf.Clamp01(t * 80f) * Mathf.Clamp01((1f - k) * 14f) * (0.6f + 0.4f * k); });
            // FUN-1 kill: a heavy crack (noise snap + low body) and then a clatter of pieces landing (short metal knocks, falling off)
            uint cs = 911u; float CR() { cs ^= cs << 13; cs ^= cs >> 17; cs ^= cs << 5; return cs / 4294967296f; }
            var knocks = new float[9]; var kf = new float[9]; for (int i = 0; i < 9; i++) { knocks[i] = 0.16f + 0.08f * i + 0.06f * CR(); kf[i] = 700f + 1600f * CR(); }
            Break = Make("feel break", 1.1f, (t, k) =>
            {
                float s = Noise() * Env(t, 30f) * 0.9f + Sin(t, 62f - 22f * k) * Env(t, 6f) * 0.9f + Sin(t, 171f) * Env(t, 12f) * 0.35f;
                for (int i = 0; i < 9; i++) { float u = t - knocks[i]; if (u >= 0f) s += (Sin(u, kf[i]) * 0.5f + Noise() * 0.5f) * Env(u, 55f) * (0.55f - 0.04f * i); }
                return s;
            });
            // FUN-1 far call: low and far off: a deep horn through a lot of air (heavy low-pass), slow to come in, a faint rumble under it
            float fl = 0f, fr = 0f; FarCall = Make("feel far call", 3.6f, (t, k) =>
            {
                float s = 0f; for (int h = 1; h <= 4; h++) s += Sin(t, 55f * h * (1f + 0.006f * Sin(t, 0.7f))) / (h * h);
                fl += (s - fl) * 0.035f; fr += (Noise() - fr) * 0.01f;
                return (fl * 1.4f + fr * 0.6f) * Mathf.Clamp01(k * 3.5f) * Mathf.Clamp01((1f - k) * 2.5f);
            });
            float e = 0f; Exhale = Make("feel exhale", 0.9f, (t, k) => { e += (Noise() - e) * 0.08f; return e * Mathf.Sin(k * Mathf.PI) * (1f - k) * 1.6f; });
        }
        static void Voices()
        {
            if (pool != null && pool[0]) return;
            Build(); var go = new GameObject("Feel sound"); if (Application.isPlaying) Object.DontDestroyOnLoad(go);
            pool = new AudioSource[6];
            for (int i = 0; i < pool.Length; i++) { pool[i] = go.AddComponent<AudioSource>(); pool[i].playOnAwake = false; pool[i].spatialBlend = 0f; }
            wind = go.AddComponent<AudioSource>(); wind.clip = Wind; wind.loop = true; wind.volume = 0f; wind.playOnAwake = false;
        }
        static float Vol => Sfx.Volume * Knobs.Get("feel_vol", 0.8f);
        public static int Played; public static float LastPan; // tests
        public static void Play(AudioClip c, float vol = 1f, float pitch = 1f, float pan = 0f)
        {
            Played++; LastPan = pan; if (!Application.isPlaying || Vol <= 0f) return;
            Voices(); var s = pool[next]; next = (next + 1) % pool.Length;
            s.clip = c; s.volume = Vol * vol; s.pitch = pitch; s.panStereo = pan; s.Play();
        }
        // a sound at a place in the world: quieter with distance (gone at feel_hear_m), on the side it is on
        public static void At(AudioClip c, Vector3 pos, float vol = 1f, float pitch = 1f)
        {
            var cam = Camera.main; if (!cam) { Play(c, vol, pitch); return; }
            var d = pos - cam.transform.position; float h = FeelCore.Hear(d.magnitude);
            if (h > 0f) Play(c, vol * h, pitch, FeelCore.Pan(cam.transform.right, d));
        }
        public static void WindLevel(float v)
        {
            if (!Application.isPlaying) return;
            Voices(); wind.volume = Vol * v; wind.pitch = 0.85f + 0.4f * v;
            if (v > 0.001f && !wind.isPlaying) wind.Play(); else if (v <= 0.001f && wind.isPlaying) wind.Stop();
        }
    }
}
