using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

namespace GrandEngine
{
    // Debug loudness log for Sound (the Lead's sound job 2). Off unless LoudLog.On; LoudLog.RunScript() turns it on.
    // Every 1 s window: RMS in dBFS per group (engine, combat, factory, UI) and of the final mix after the master limiter.
    //   Groups: each clip voice is followed sample by sample (clip data x its volume); the engine voice adds its own output.
    //   Group levels are taken before the limiter but include its cue-level gain (DraftOne.CueLvl), so they read as dBFS
    //   while the limiter isn't squeezing. "total" is exact: read on the AudioListener after the limiter.
    //   The engine group is also split (measure only, Lead 2026-12-02, for Sound's shift-cue pick), as extra columns at the end:
    //   eng_voice (EngineVoice's running sound), eng_oneshot (EngineVoice.PlayOne: ignition, coughs), eng_sfx (Sfx cues in the engine
    //   group: klink, ship, boom...), eng_shift (ShiftSounds' shift cues). engine_db = the sum of the four.
    // File: <project>/PlaytestLogs/loudness_<time>.csv
    // RunScript() plays one scripted pass: idle (mining), ignition, running (revs and shifts), raid with gun, strike, cold.
    public class LoudLog : MonoBehaviour
    {
        public static bool On;
        public static string Phase = "";
        public static bool ScriptDone;
        public static string PathNow = "";
        static LoudLog I;
        public enum Part { Sfx, VoiceOneShot, Shift } // where an engine-group voice comes from (the split columns)
        class Voice { public AudioSource s; public AudioClip c; public SoundSet.Grp g; public Part p; public int pos; }
        static readonly List<Voice> voices = new List<Voice>();
        static readonly Dictionary<AudioClip, float[]> data = new Dictionary<AudioClip, float[]>();
        static readonly double[] E = new double[4];
        static readonly double[] EP = new double[3]; // engine group by Part
        static double engE, totE, totT; // audio-thread sums (amplitude^2 x seconds)
        static float winT, startT; static StreamWriter w;

        static void Ensure()
        {
            if (I) return;
            I = new GameObject("LoudLog").AddComponent<LoudLog>();
        }

        public static void Track(AudioSource s, SoundSet.Grp g, Part p = Part.Sfx)
        {
            if (!On || !s || !s.clip) return;
            Ensure();
            voices.RemoveAll(v => v.s == s); // the pool reuses sources: the old voice was cut off
            voices.Add(new Voice { s = s, c = s.clip, g = g, p = p, pos = 0 });
        }

        // EngineVoice's filter, on the audio thread: one block's sum of squares (one channel), pre-limiter.
        public static void AddEngine(double sumSq, int rate) { if (On && rate > 0) engE += sumSq / rate; }
        public static void AddTotal(double e, double secs) { totE += e; totT += secs; }

        static float[] Data(AudioClip c)
        {
            if (data.TryGetValue(c, out var d)) return d;
            d = new float[c.samples * c.channels];
            if (!c.GetData(d, 0)) d = null;
            data[c] = d; return d;
        }

        void Update()
        {
            if (!On) { if (w != null) { w.Close(); w = null; } return; }
            if (w == null) Open();
            if (!FindAnyObjectByType<LoudTap>()) { var l = FindAnyObjectByType<AudioListener>(); if (l) l.gameObject.AddComponent<LoudTap>(); } // after MasterLimiter
            for (int i = voices.Count - 1; i >= 0; i--)
            {
                var v = voices[i];
                bool gone = !v.s || v.s.clip != v.c;
                if (!gone)
                {
                    int to = v.s.isPlaying ? Mathf.Clamp(v.s.timeSamples, v.pos, v.c.samples) : v.c.samples;
                    var d = Data(v.c);
                    if (d != null)
                    {
                        float vol = v.s.volume; double sum = 0; int ch = v.c.channels;
                        for (int k = v.pos; k < to; k++) { float x = d[k * ch] * vol; sum += x * x; }
                        double e = sum / v.c.frequency / Mathf.Max(0.01f, v.s.pitch);
                        E[(int)v.g] += e; if (v.g == SoundSet.Grp.Engine) EP[(int)v.p] += e;
                    }
                    v.pos = to;
                }
                if (gone || !v.s.isPlaying) voices.RemoveAt(i);
            }
            winT += Time.unscaledDeltaTime;
            if (winT >= 1f) Flush();
        }

        static string Db(double energy, double secs, float gain = 1f)
        {
            if (energy <= 1e-12 || secs <= 0) return "-inf";
            return (10.0 * System.Math.Log10(energy / secs) + 20.0 * System.Math.Log10(gain)).ToString("0.0", System.Globalization.CultureInfo.InvariantCulture);
        }

        static void Flush()
        {
            if (w == null) return;
            float cue = DraftOne.On ? DraftOne.CueLvl : 1f;
            E[(int)SoundSet.Grp.Engine] += engE;
            var sb = new StringBuilder();
            sb.Append((Time.unscaledTime - startT).ToString("0.0", System.Globalization.CultureInfo.InvariantCulture)).Append(',').Append(Phase);
            for (int g = 0; g < 4; g++) sb.Append(',').Append(Db(E[g], winT, cue));
            sb.Append(',').Append(Db(totE, totT));
            sb.Append(',').Append(Db(engE, winT, cue)).Append(',').Append(Db(EP[(int)Part.VoiceOneShot], winT, cue))
              .Append(',').Append(Db(EP[(int)Part.Sfx], winT, cue)).Append(',').Append(Db(EP[(int)Part.Shift], winT, cue));
            w.WriteLine(sb.ToString());
            for (int g = 0; g < 4; g++) E[g] = 0;
            for (int p = 0; p < 3; p++) EP[p] = 0;
            engE = 0; totE = 0; totT = 0; winT = 0;
        }

        static void Open()
        {
            string dir = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "PlaytestLogs");
            Directory.CreateDirectory(dir);
            PathNow = Path.Combine(dir, "loudness_" + System.DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss", System.Globalization.CultureInfo.InvariantCulture) + ".csv");
            w = new StreamWriter(PathNow, false, new UTF8Encoding(false)) { AutoFlush = true };
            w.WriteLine("t_s,phase,engine_db,combat_db,factory_db,ui_db,total_db,eng_voice_db,eng_oneshot_db,eng_sfx_db,eng_shift_db");
            w.WriteLine("# set " + (SoundSet.B ? "B" : "A") + ", mix " + (SoundSet.NewMix ? "new" : "old") + ", Sfx.Volume " + Sfx.Volume + ", cue level " + DraftOne.CueLvl + ". Group dB: pre-limiter x cue level. total: final mix after the limiter.");
            startT = Time.unscaledTime; winT = 0;
        }

        // ---------------- the scripted pass ----------------
        public static void RunScript() { Ensure(); On = true; ScriptDone = false; I.StartCoroutine(I.Script()); }

        static IEnumerator Wait(float s) { float t = 0f; while (t < s) { t += Time.deltaTime; yield return null; } }

        IEnumerator Script()
        {
            var e = EngineCore.I; var en = Engineer.I;
            // idle: engine cold, the Driver mining (a chip on each swing, a pick and a klink on each chunk)
            Phase = "idle"; float t = 0f, chipT = 0f, pickT = 0f;
            while (t < 8f)
            {
                chipT -= Time.deltaTime; pickT -= Time.deltaTime;
                if (chipT <= 0f) { chipT = 0.22f; Sfx.Chip(); }
                if (pickT <= 0f) { pickT = 1.1f; Sfx.Pick(); Sfx.Klink(1f, false); }
                t += Time.deltaTime; yield return null;
            }
            // ignition: a little coal in, then it catches
            Phase = "ignition";
            for (int i = 0; i < 24; i++) e.AddFuel(OreType.Coal); // enough to run through the raid and strike
            for (int i = 0; i < 4; i++) e.AddFuel(OreType.Iron); // tier 0 needs ore in the load to ignite (first-10 trial)
            e.Ignite();
            if (!e.Running) Debug.LogWarning("LoudLog: the engine did not ignite: " + e.IgniteBlock);
            yield return Wait(5f);
            // running: rev up and shift through the gears
            Phase = "running"; t = 0f;
            while (t < 10f && e.Running)
            {
                In.FakeHeld.Add(K.Gas); float r = 0f;
                while (r < 1.6f && e.Running) { r += Time.deltaTime; t += Time.deltaTime; yield return null; }
                In.FakeTap(K.ShiftUp); In.FakeHeld.Remove(K.Gas); yield return null;
            }
            In.FakeHeld.Remove(K.Gas);
            // raid with gun: a small raid; after the tell, the gun at its fire rate (5/s), hits about 60%, a death every 2 s
            Phase = "raid"; Fight.StartRaid(10, 0); t = 0f; float shotT = 0f, dieT = 0f;
            while (t < 14f)
            {
                if (t > 7f)
                {
                    shotT -= Time.deltaTime; dieT -= Time.deltaTime;
                    if (shotT <= 0f) { shotT = 0.2f; Sfx.Shot(); if (Random.value < 0.6f) Sfx.Hit(); }
                    if (dieT <= 0f) { dieT = 2f; Sfx.Die(false); }
                }
                t += Time.deltaTime; yield return null;
            }
            // strike: one perfect Power Stroke
            Phase = "strike";
            StrikeCall.Unlocked = true; StrikeCall.Stored.Add(1f); StrikeCall.LastCall = -999f;
            StrikeCall.Call(en ? en.transform.position + en.transform.forward * 8f : Vector3.forward * 20f, 2);
            yield return Wait(4f);
            // cold: the engine runs dry (or is shipped after 25 s), then sags and coughs
            Phase = "cold"; t = 0f;
            while (e.Running && t < 40f) { t += Time.deltaTime; yield return null; }
            if (e.Running) e.Ship();
            yield return Wait(5f);
            Flush();
            On = false; ScriptDone = true; Phase = "";
        }
    }

    // On the AudioListener after MasterLimiter: the final mix.
    public class LoudTap : MonoBehaviour
    {
        int rate;
        void Awake() { rate = AudioSettings.outputSampleRate; }
        void OnAudioFilterRead(float[] d, int channels)
        {
            if (!LoudLog.On || rate == 0) return;
            double s = 0; int n = d.Length / channels;
            for (int i = 0; i < d.Length; i += channels) s += d[i] * d[i];
            LoudLog.AddTotal(s / rate, (double)n / rate);
        }
    }
}
