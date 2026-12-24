using System.Collections;
using System.IO;
using GE.Survival.Playground.EditorTools;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Vehicle.EditorTools
{
    // VEH-2, job 2: VEH_ONLY=sound. Each vehicle is started, left idling, driven, sent uphill, given the sledge and switched off, with real keys.
    // It checks that the right clips play at the right moment, and writes what the game's own mixer gives into a WAV each, to be listened to. If it sounds good is for people.
    public static partial class VehicleGate
    {
        const string SoundOut = "../reports/vehicle/veh2/";
        static System.Collections.Generic.List<float> heard;
        static int chans, rate, lost;
        static bool hearing;
        // AudioRenderer gives no samples in this editor and stops the sound's clock (12-24), so it listens to what the ear gets, in real time:
        // each frame the newest samples since the last one
        static double clock;
        static readonly float[] ear = new float[8192];
        static void Hear()
        {
            double now = AudioSettings.dspTime;
            int n = Mathf.Min(ear.Length, Mathf.RoundToInt((float)((now - clock) * rate)));
            clock = now;
            if (n <= 0 || heard == null) return;
            if (n == ear.Length) lost++;
            int from = heard.Count;
            for (int c = 0; c < chans; c++)
            {
                AudioListener.GetOutputData(ear, c);
                for (int i = 0; i < n; i++)
                {
                    float v = ear[ear.Length - n + i] / chans;
                    if (c == 0) heard.Add(v); else heard[from + i] += v;
                }
            }
        }
        static IEnumerator Listen(float s) { for (float t = 0f; t < s; t += Time.deltaTime) { Watch(6f); yield return null; } }
        static string Level(int from)
        {
            double e = 0; int n = heard.Count - from; float top = 0f;
            for (int i = from; i < heard.Count; i++) { e += heard[i] * heard[i]; top = Mathf.Max(top, Mathf.Abs(heard[i])); }
            return n <= 0 || e <= 0 ? "silent" : $"{10.0 * System.Math.Log10(e / n):0.0} dB, peak {top:0.00}";
        }
        static void WriteWav(string file)
        {
            // half the samples of it: enough to judge by
            int step = rate >= 40000 ? 2 : 1, n = heard.Count / step;
            using var w = new BinaryWriter(File.Create(file));
            w.Write("RIFF".ToCharArray()); w.Write(36 + n * 2); w.Write("WAVEfmt ".ToCharArray()); w.Write(16); w.Write((short)1); w.Write((short)1);
            w.Write(rate / step); w.Write(rate / step * 2); w.Write((short)2); w.Write((short)16); w.Write("data".ToCharArray()); w.Write(n * 2);
            for (int i = 0; i < n; i++) { float s = 0f; for (int k = 0; k < step; k++) s += heard[i * step + k]; w.Write((short)(Mathf.Clamp(s / step, -1f, 1f) * 32767f)); }
        }
        static void Want(bool ok, string s) { if (!ok) Fail($"{at}: {s}"); }

        static IEnumerator Sounds()
        {
            yield return Ready();
            Directory.CreateDirectory(SoundOut);
            Time.captureFramerate = 0; // the sound runs in real time
            rate = AudioSettings.outputSampleRate;
            chans = AudioSettings.speakerMode == AudioSpeakerMode.Mono ? 1 : 2;
            clock = AudioSettings.dspTime;
            lost = 0;
            hearing = true;
            heard = new System.Collections.Generic.List<float>();
            foreach (var n in four)
            {
                at = n;
                H.SetTow(false);
                H.Use(H.Presets.Get(n));
                H.GoTo(H.Course.Lanes[0]);
                H.Engine.Switch(false);
                Keys(0f, 0f);
                var S = H.Sound;
                yield return Listen(9f);
                heard.Clear();
                string set = S.Set, want = n == four[0] ? "scout" : n == four[1] ? "hauler" : n == four[2] ? "crawler" : "truck";
                Want(set == want, $"it has the {set} sounds");
                Want(!H.Engine.On && S.Idle == 0f && S.Load == 0f && S.Once == "", "switched off it is not silent");
                yield return In();
                int m = 0;
                yield return Listen(1f);
                Want(H.Engine.On && S.Once == $"veh_{want}_start_01", $"getting in does not play the start ({S.Once})");
                yield return Listen(8f);
                string l1 = Level(m);
                Want(S.Once == "" && S.Idle > 0.05f && S.Load < 0.02f, $"after the start it does not idle (idle {S.Idle:0.00}, load {S.Load:0.00}, {S.Once})");
                Want(Mathf.Abs(S.Pitch - VehicleSound.SlowPitch) < 0.02f, $"idling at pitch {S.Pitch:0.00}");
                m = heard.Count;
                yield return Listen(3f);
                string idle = Level(m);
                m = heard.Count;
                Keys(1f, 0f);
                yield return Listen(9f);
                string flat = Level(m);
                float flatPitch = S.Pitch, flatShare = C.Speed / H.Spec.topMs, trackVol = S.Track;
                Want(S.Load > 0.05f && S.Load > S.Idle, $"driving it does not work harder (idle {S.Idle:0.00}, load {S.Load:0.00})");
                Want(flatPitch > 0.95f, $"at {C.Speed:0.0} m/s its pitch is {flatPitch:0.00}");
                Want(H.Spec.runs == Runs.Wheels ? trackVol == 0f : trackVol > 0.02f, $"the track is at {trackVol:0.00}");
                Keys(0f, 0f, true);
                yield return Listen(3f);
                m = heard.Count;
                H.GoTo(H.Course.Lanes.Find(o => o.SlopeDeg == 15f && o.Loose == 0f));
                Keys(1f, 0f);
                // two seconds on the slope itself: a fast one is over the top soon
                float onHill = 0f;
                for (float t = 0f; t < 12f && onHill < 2f; t += 0.25f)
                {
                    yield return Listen(0.25f);
                    onHill = C.SlopeDeg > 12f ? onHill + 0.25f : 0f;
                }
                string hill = Level(m);
                float hillPitch = S.Pitch, hillShare = C.Speed / H.Spec.topMs;
                Want(onHill >= 2f, $"it was not on the slope for 2 s (slope now {C.SlopeDeg:0} deg)");
                Want(hillPitch < Mathf.Lerp(VehicleSound.SlowPitch, VehicleSound.TopPitch, hillShare) - 0.05f, $"uphill it does not sound heavier (pitch {hillPitch:0.00})");
                m = heard.Count;
                H.GoTo(H.Course.Lanes[0]);
                H.SetTow(true);
                yield return Listen(7f);
                float firm = S.Firm, inLoose = S.LooseSnow;
                Want(firm > 0.05f && firm > inLoose, $"the sledge on packed snow: firm {firm:0.00}, loose {inLoose:0.00}");
                H.GoTo(H.Course.Lanes[1]);
                yield return Listen(7f);
                string tow = Level(m);
                float firm2 = S.Firm, loose2 = S.LooseSnow;
                Want(loose2 > 0.05f && loose2 > firm2, $"the sledge in loose snow: firm {firm2:0.00}, loose {loose2:0.00}");
                Keys(0f, 0f, true);
                yield return Listen(4f);
                Want(S.Firm == 0f && S.LooseSnow == 0f && S.Track == 0f, "standing still, the sledge or the track is still heard");
                // he gets out: it stays running; T stops it
                FreeClimbKeys.Tap(Key.E);
                yield return Listen(2f);
                Want(!H.Riding && H.Engine.On && S.Idle > 0.05f, "he got out and the engine does not idle on");
                m = heard.Count;
                FreeClimbKeys.Tap(Key.T);
                yield return Listen(0.6f);
                Want(!H.Engine.On && S.Idle == 0f && S.Load == 0f && S.Once == $"veh_{want}_stop_01", $"T does not stop it (on {H.Engine.On}, idle {S.Idle:0.00}, {S.Once})");
                yield return Listen(8f);
                string stop = Level(m);
                Log($"{n} ({want}): start {l1}; idle {idle}; flat {flat}, pitch {flatPitch:0.00} at {flatShare:P0} of its top speed; 15 deg {hill}, pitch {hillPitch:0.00} at {hillShare:P0}; with the sledge {tow} (packed: firm {firm:0.00}; loose snow: loose {loose2:0.00}); stop {stop}");
                if (heard.Count == 0 || l1 == "silent") Fail(n + ": nothing was recorded");
                else if (play == 1) WriteWav(SoundOut + "sound_" + want + ".wav");
                H.SetTow(false);
            }
            hearing = false;
            Log($"frames too long to hear all of: {lost}");
        }
    }
}
