using UnityEngine;

namespace GrandEngine
{
    // Engine Draft 1 shift sounds (lab kit "Recorded shifts", lab v34):
    //   every shift: a recorded gear shift, a semitone higher per combo step (max an octave)
    //   good:    bang + Game Bonus Bell
    //   perfect: bang + Powerful Reward 1 or 2, a semitone higher per perfect in a row (first at normal pitch, max an octave)
    //   miss:    Confirmation Fail
    //   the revs climbing toward the green zone: mechanical relay ticks, a little higher per light
    // Combo (good/perfect in a row) and perfect streak are counted here for the sound only;
    // the game's own PerfectStreak (fire tier, embers) is unchanged. A miss, shipping and igniting reset both.
    public static class ShiftSounds
    {
        public static int Combo, PerfectRun;
        static AudioSource[] pool; static int next;
        static AudioClip[] gear, bonus, bonusB; static AudioClip bell, fail, bang, bellB, failB; static AudioClip[] ticks;
        const float Gain = 1f; // cue gains below are the lab's; MasterLimiter adds the lab cue level (1.6) to the whole mix

        static void Init()
        {
            if (pool != null && pool[0]) return;
            var go = new GameObject("ShiftSounds"); Object.DontDestroyOnLoad(go);
            pool = new AudioSource[12];
            for (int i = 0; i < pool.Length; i++) { pool[i] = go.AddComponent<AudioSource>(); pool[i].playOnAwake = false; pool[i].spatialBlend = 0f; }
            gear = new[] { L("gear-1"), L("gear-2"), L("gear-3") };
            bonus = new[] { L("bonus-2"), L("bonus-3") };
            bell = L("bell"); fail = L("fail");
            // #25 set B (engine and steel), same names in Resources/Sfx_engine; SoundSet.B picks it (F8)
            bonusB = new[] { LB("bonus-2") ?? bonus[0], LB("bonus-3") ?? bonus[1] }; bellB = LB("bell") ?? bell; failB = LB("fail") ?? fail;
            bang = Bake(0.5f, BangFn);
            ticks = new AudioClip[10];
            for (int i = 0; i < 10; i++) { int k = i; ticks[i] = Bake(0.06f, (d, sr) => TickFn(d, sr, k)); }
        }
        // Locked snd-shift-rewards (2026-12-02): in set B, good and perfect (v1/v2) shifts keep set A; missed stays B (knob 0 = all B)
        static bool Picks => Knobs.GetI("snd_shift_picks", 1) == 1;
        static AudioClip LB(string n) { var c = Resources.Load<AudioClip>("Sfx_engine/" + n); return c ? c : null; }
        static AudioClip L(string n) { var c = Resources.Load<AudioClip>("Sfx/" + n); if (!c) Debug.LogWarning("ShiftSounds: missing Resources/Sfx/" + n); return c; }

        static void Play(AudioClip c, float vol, float at = 0f, float pitch = 1f)
        {
            if (!c || Sfx.Volume <= 0) return;
            var s = pool[next]; next = (next + 1) % pool.Length;
            s.Stop(); s.clip = c; s.volume = Mathf.Clamp01(vol * Gain * SoundSet.Gain(SoundSet.Grp.Engine)); s.pitch = pitch;
            if (at > 0) s.PlayScheduled(AudioSettings.dspTime + at); else s.Play();
            LoudLog.Track(s, SoundSet.Grp.Engine, LoudLog.Part.Shift);
        }

        // r: 0 short, 1 clean (good), 2 perfect, 3 over-rev
        public static void Shift(int r)
        {
            Init();
            if (r == 1 || r == 2) Combo++; else Combo = 0;
            PerfectRun = r == 2 ? PerfectRun + 1 : 0;
            if (EngineVoice.I) { EngineVoice.I.DuckFor(r == 2 ? 1.4f : 0.45f); EngineVoice.I.OnShift(r); }
            float up = Mathf.Pow(2f, Mathf.Min(Combo, 12) / 12f);
            Play(gear[Random.Range(0, gear.Length)], 0.55f, 0f, up * Random.Range(0.99f, 1.01f));
            if (r == 2)
            {
                float pu = Mathf.Pow(2f, Mathf.Min(Mathf.Max(0, PerfectRun - 1), 12) / 12f);
                Play(bang, 0.42f, 0.05f);
                var bs = SoundSet.B && !Picks ? bonusB : bonus;
                Play(bs[Random.Range(0, bs.Length)], 0.95f, 0.08f, pu);
            }
            else if (r == 1) { Play(bang, 0.42f, 0.05f); Play(SoundSet.B && !Picks ? bellB : bell, 0.6f, 0.08f); }
            else Play(SoundSet.B ? failB : fail, 0.6f, 0.05f);
        }

        public static void ResetRun() { Combo = 0; PerfectRun = 0; }
        public static void Tick(int i) { Init(); Play(ticks[Mathf.Clamp(i, 0, 9)], 1f); }

        // ---- the lab's synthesized cues, baked once (lab: bang, clunk, noiseBurst, metal)
        static AudioClip Bake(float len, System.Action<float[], int> fn)
        {
            int sr = 44100, n = Mathf.CeilToInt(len * sr); var d = new float[n]; fn(d, sr);
            var c = AudioClip.Create("shift-cue", n, 1, sr, false); c.SetData(d, 0); return c;
        }
        static uint seed = 777;
        static float Rn() { seed ^= seed << 13; seed ^= seed >> 17; seed ^= seed << 5; return (seed / 4294967296f) * 2f - 1f; }

        static void Noise(float[] d, int sr, float dur, float g, float lp, float at, float hp)
        {
            int s0 = Mathf.RoundToInt(at * sr), len = Mathf.CeilToInt(dur * sr);
            var L = Biquad.LowPass(lp, sr); var H = Biquad.HighPass(hp > 0 ? hp : 1f, sr);
            for (int i = 0; i < len && s0 + i < d.Length; i++)
            {
                float k = 1f - i / (float)len, v = Rn() * k * k;
                if (hp > 0) v = H.Do(v);
                d[s0 + i] += L.Do(v) * g;
            }
        }
        static float ExpEnv(float t, float peak, float atk, float end)
        {
            if (t < 0 || t > end) return 0f;
            if (t < atk) return 0.0001f * Mathf.Pow(peak / 0.0001f, t / atk);
            return peak * Mathf.Pow(0.0001f / peak, (t - atk) / (end - atk));
        }
        static void Clunk(float[] d, int sr, float g, float at, float f)
        {
            int s0 = Mathf.RoundToInt(at * sr); double ph = 0;
            for (int i = 0; s0 + i < d.Length && i < 0.3f * sr; i++)
            {
                float t = i / (float)sr, fq = f * Mathf.Pow(0.45f, Mathf.Min(t, 0.18f) / 0.18f);
                ph += 2 * System.Math.PI * fq / sr;
                d[s0 + i] += (float)System.Math.Sin(ph) * ExpEnv(t, g, 0.003f, 0.25f);
            }
            Noise(d, sr, 0.05f, g * 0.9f, 1100f, at, 120f);
        }
        static void Metal(float[] d, int sr, float f, float dur, float g, float at)
        {
            float[,] P = { { 1f, 1f }, { 2.32f, 0.55f }, { 4.25f, 0.3f }, { 6.63f, 0.16f } };
            int s0 = Mathf.RoundToInt(at * sr);
            for (int j = 0; j < 4; j++)
            {
                float dd = dur / (1f + j * 0.9f), fq = f * P[j, 0] * (1f + Rn() * 0.002f);
                for (int i = 0; s0 + i < d.Length && i < (dd + 0.03f) * sr; i++) { float t = i / (float)sr; d[s0 + i] += Mathf.Sin(2f * Mathf.PI * fq * t) * ExpEnv(t, g * P[j, 1], 0.002f, dd); }
            }
        }
        static void BangFn(float[] d, int sr)
        {
            Clunk(d, sr, 1f, 0f, 70f);
            Noise(d, sr, 0.03f, 0.9f, 9000f, 0f, 1800f);
            Noise(d, sr, 0.45f, 0.55f, 1400f, 0.005f, 60f);
            Noise(d, sr, 0.25f, 0.25f, 4000f, 0.01f, 700f);
        }
        static void TickFn(float[] d, int sr, int i)
        {
            Noise(d, sr, 0.007f, 0.16f + i * 0.015f, 8000f, 0f, 2600f);
            Noise(d, sr, 0.004f, 0.08f, 9000f, 0.006f, 4000f);
            Metal(d, sr, 1500f + i * 110f, 0.04f, 0.012f + i * 0.002f, 0f);
        }
    }
}
