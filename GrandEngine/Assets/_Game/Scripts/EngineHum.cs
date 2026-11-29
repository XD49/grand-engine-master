using UnityEngine;

namespace GrandEngine
{
    // Procedural engine voice. Pitch rises with heat against the hidden ceiling; tolerance
    // upgrades let it climb higher. A rattle comes in near the limit. Placeholder for real audio.
    [RequireComponent(typeof(AudioSource))]
    public class EngineHum : MonoBehaviour
    {
        public EngineCore engine;
        volatile float freq = 55f, amp, rattle;
        double phase, phase2, sub;
        uint noise = 22222;
        int rate;

        void Start()
        {
            rate = AudioSettings.outputSampleRate;
            var src = GetComponent<AudioSource>();
            src.clip = AudioClip.Create("hum-carrier", rate, 1, rate, false);
            src.loop = true;
            src.spatialBlend = 0f;
            src.volume = 0.6f;
            src.Play();
        }

        void Update()
        {
            if (engine == null) return;
            float r = Mathf.Clamp(engine.Tell, 0f, 1.2f);
            float top = 3.2f + 0.6f * GameState.Tolerance; // upgrades = higher voice at the limit
            freq = engine.Running ? 55f * (1f + (top - 1f) * Mathf.Pow(r, 1.6f)) : 40f;
            if (engine.Revving) freq *= 1f + 1.3f * engine.Rev;
            amp = engine.Running ? 0.12f + 0.2f * r : (engine.Count > 0 ? 0.04f : 0.015f);
            rattle = engine.Running ? Mathf.Clamp01((r - 0.7f) / 0.4f) * 0.18f : 0f;
        }

        void OnAudioFilterRead(float[] data, int channels)
        {
            if (rate == 0) return;
            double f = freq, inc = f / rate, inc2 = f * 2.003 / rate, incSub = f * 0.5 / rate;
            float a = amp, rt = rattle;
            for (int i = 0; i < data.Length; i += channels)
            {
                phase += inc; if (phase > 1) phase -= 1;
                phase2 += inc2; if (phase2 > 1) phase2 -= 1;
                sub += incSub; if (sub > 1) sub -= 1;
                float saw = (float)(phase * 2 - 1);
                float s = 0.5f * saw + 0.3f * Mathf.Sin((float)(phase2 * 6.2831853)) + 0.4f * Mathf.Sin((float)(sub * 6.2831853));
                noise ^= noise << 13; noise ^= noise >> 17; noise ^= noise << 5;
                float n = (noise / 4294967296f) * 2f - 1f;
                float gate = phase < 0.5 ? 1f : 0.2f; // rattle pulses with the cycle
                float v = a * s + rt * n * gate;
                for (int c = 0; c < channels; c++) data[i + c] = v;
            }
        }
    }
}
