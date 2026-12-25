using System.Collections;
using System.Collections.Generic;
using System.IO;
using GE.Survival.Core;
using GE.Survival.FireScene;
using GE.Survival.Swarm;
using Unity.Collections;
using UnityEngine;

namespace GE.Survival.CrashWatch.EditorTools
{
    // SND-PULSE-2 (Lead 12-25): the raid's sounds and the rule "the blast is the last beat", proven by a run that logs the beat times and the blast time.
    // -cw39 goes with -cw31, on the director's own start line. FORCED and said so: he is set down by a sleeper, kept alive and warm, the rifle is in his hands,
    // the warmth at the sleeper's face is held at 80 C, the thaw is set to 0.80 (part A) and 0.975 (part B) by the sleeper's gate calls, the fire is put out and lit by its gate switch,
    // the take is the sleeper's gate switch (F held). -cw39clip also writes the sound (and the frames) of part A's end to %TEMP%/cw39_clip (no video in git).
    public static partial class CwProbe
    {
        static bool Cw39 => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cw39") >= 0;
        static bool Cw39Clip => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cw39clip") >= 0;
        // the clip: the engine's own mix, offline (AudioRenderer), 30 frames a second, and the game camera's picture
        static FileStream wav39; static int wavN39, frame39; static string clipDir39; static RenderTexture rt39; static Texture2D tex39;
        static void ClipStart39()
        {
            clipDir39 = Path.Combine(Path.GetTempPath(), "cw39_clip"); if (Directory.Exists(clipDir39)) Directory.Delete(clipDir39, true); Directory.CreateDirectory(clipDir39);
            Time.captureFramerate = 30; wav39 = new FileStream(Path.Combine(clipDir39, "sound.wav"), FileMode.Create); wav39.Write(new byte[44], 0, 44); wavN39 = 0; frame39 = 0;
            bool ok = AudioRenderer.Start(); Say($"  the clip: the engine's own mix is written from here ({(ok ? "started" : "NOT started")}), {AudioSettings.outputSampleRate} Hz, speaker mode {AudioSettings.speakerMode}, to {clipDir39}");
        }
        static void ClipFrame39()
        {
            if (wav39 == null) return; int ch = AudioSettings.speakerMode == AudioSpeakerMode.Mono ? 1 : 2; int n = AudioRenderer.GetSampleCountForCaptureFrame();
            var buf = new NativeArray<float>(n * ch, Allocator.Temp); if (AudioRenderer.Render(buf)) { var b = new byte[buf.Length * 2]; for (int i = 0; i < buf.Length; i++) { short v = (short)Mathf.Clamp(buf[i] * 32767f, -32768f, 32767f); b[i * 2] = (byte)(v & 255); b[i * 2 + 1] = (byte)((v >> 8) & 255); } wav39.Write(b, 0, b.Length); wavN39 += b.Length; }
            buf.Dispose();
            var cam = Cam(); if (!cam) return; const int Wd = 960, Ht = 540; if (!rt39) { rt39 = new RenderTexture(Wd, Ht, 24); tex39 = new Texture2D(Wd, Ht, TextureFormat.RGB24, false); }
            var was = cam.targetTexture; cam.targetTexture = rt39; cam.Render(); cam.targetTexture = was; var act = RenderTexture.active; RenderTexture.active = rt39; tex39.ReadPixels(new Rect(0, 0, Wd, Ht), 0, 0); RenderTexture.active = act;
            File.WriteAllBytes(Path.Combine(clipDir39, $"f{frame39++:00000}.jpg"), tex39.EncodeToJPG(88));
        }
        static void ClipEnd39()
        {
            if (wav39 == null) return; AudioRenderer.Stop(); Time.captureFramerate = 0; int ch = AudioSettings.speakerMode == AudioSpeakerMode.Mono ? 1 : 2, hz = AudioSettings.outputSampleRate;
            wav39.Seek(0, SeekOrigin.Begin); var w = new BinaryWriter(wav39); w.Write(System.Text.Encoding.ASCII.GetBytes("RIFF")); w.Write(36 + wavN39); w.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt ")); w.Write(16); w.Write((short)1); w.Write((short)ch); w.Write(hz); w.Write(hz * ch * 2); w.Write((short)(ch * 2)); w.Write((short)16); w.Write(System.Text.Encoding.ASCII.GetBytes("data")); w.Write(wavN39);
            w.Flush(); wav39.Close(); wav39 = null; Say($"  the clip: {frame39} frames and {wavN39 / (float)(hz * ch * 2):0.0} s of sound written to {clipDir39}");
        }

        static IEnumerator Sound39()
        {
            { double w0 = UnityEditor.EditorApplication.timeSinceStartup; while (CrashWatchRestart.Lifts.Count < 1 && UnityEditor.EditorApplication.timeSinceStartup - w0 < 100) yield return null; } // the gate waits for the first black to lift before it moves him (moved during the black, no fire is beside him and the black stays its longest, 90 s)
            var r = CrashWatchRig.I; var pat = CrashWatchPatrol.I; var cb = Object.FindAnyObjectByType<ColdBody>(); var pl = T.Player; pre = $"sound_seed{seed}_";
            void Keep() { if (cb && !cb.Dying) { cb.Warmth = 100f; cb.Health = 100f; } }
            { float t = Time.time; while ((pat == null || !pat.Armed || SwarmSleeper.All.Count == 0) && Time.time - t < 90f) { pat = CrashWatchPatrol.I; yield return null; } }
            if (SwarmSleeper.All.Count == 0) { Check22(false, "a sleeper stands"); yield break; }
            SwarmSleeper sl = null; foreach (var s in SwarmSleeper.All) if (!sl || Flat(s.transform.position - pl.transform.position).sqrMagnitude < Flat(sl.transform.position - pl.transform.position).sqrMagnitude) sl = s;
            var S = sl.settings; var fwd = sl.transform.forward; var right = sl.transform.right;
            Say($"=== cw39, seed {T.Seed}: the raid's sounds (SND-PULSE-2) and the rule 'the blast is the last beat'. Thaw {S.thawS:0} s at full warmth, beats every {S.firstEveryS:0.0} to {S.lastEveryS:0.0} s, blast {(S.lastBlast ? "on" : "OFF")}, quiet after it {S.blastQuietS:0} s, stun {S.blastDownS:0} s; proposals switch {(RaidSound.Proposals ? "on" : "off")}, ringing {(RaidSound.Ringing ? "on" : "off")} ===");
            Say("  FORCED: he is set down 2.3 m from the core and kept alive and warm; the face is held at 80 C; the thaw is set by the sleeper's gate calls; the take is the gate's held F");
            var at = sl.Front + fwd * 1.9f + right * 1.2f; at.y = r.GroundY(at.x, at.z); var toCore = Flat(sl.CorePos - at); float yaw = Mathf.Atan2(toCore.x, toCore.z) * Mathf.Rad2Deg;
            pl.Teleport(at + Vector3.up * 0.2f, yaw); { float t = Time.time; while (Time.time - t < 1.5f) { Keep(); T.Camera.Yaw = yaw; yield return null; } }

            // ---- part A: the last fifth of a thaw, the blast, the silence, the beats again, the take ----
            RaidSound.Events.Clear(); sl.GateFaceC = 80f; sl.GateLit = 1; sl.GateSetThaw(0.80f); float tA = Time.time; if (Cw39Clip) ClipStart39();
            float holdS = 0f, due = -1f, dueSetAt = -1f, beatAtSet = -1f, takeHoldMax = 0f; bool takenEarly = false; int beatsAtDue = 0;
            while (!sl.Thawed && Time.time - tA < 90f)
            {
                Keep(); T.Camera.Yaw = yaw; if (sl.ThawFull) holdS += Time.deltaTime; SwarmSleeper.GateTake = true; // FORCED: F held the whole way: the core must not come out through the ice
                if (sl.BlastDue >= 0f && due < 0f) { due = sl.BlastDue; dueSetAt = Time.time; beatAtSet = sl.LastBeatT; beatsAtDue = sl.Pulses; }
                takeHoldMax = Mathf.Max(takeHoldMax, sl.TakeHold); if (sl.Taken) takenEarly = true; ClipFrame39(); yield return null;
            }
            SwarmSleeper.GateTake = false; float blastT = sl.BlastT; var gaps = new List<float>(); for (int i = 1; i < sl.PulseTimes.Count; i++) gaps.Add(sl.PulseTimes[i] - sl.PulseTimes[i - 1]);
            string gs = ""; foreach (var g in gaps) gs += $"{g:0.00} "; float lastBeat = sl.PulseTimes.Count > 0 ? sl.PulseTimes[sl.PulseTimes.Count - 1] : -1f;
            Say($"  beats at (s after the thaw was set): {string.Join(" ", sl.PulseTimes.ConvertAll(x => (x - tA).ToString("0.00")))}; gaps {gs}; the blast at {blastT - tA:0.00}, {blastT - lastBeat:0.00} s after the last beat");
            Check22(sl.Thawed && blastT > 0f, $"1: the ice came off and the blast came ({Time.time - tA:0.0} s after the thaw was set to 0.80)");
            Check22(due > 0f && Mathf.Abs(blastT - due) < 0.05f && beatsAtDue == sl.Pulses, $"1: the blast came at the time fixed at beat {beatsAtDue}: fixed {due - beatAtSet:0.00} s after that beat, came {blastT - beatAtSet:0.00} s after it; no beat between ({sl.Pulses} beats in all)");
            Check22(gaps.Count >= 2 && blastT - lastBeat <= gaps[gaps.Count - 1] + 0.05f && blastT - lastBeat >= S.lastEveryS - 0.05f, $"1: the blast is in the rhythm: the gap before it {blastT - lastBeat:0.00} s, the gap before that {(gaps.Count > 0 ? gaps[gaps.Count - 1] : 0f):0.00} s (never shorter than the last beat's {S.lastEveryS:0.0} s)");
            Say($"  the thaw was full {holdS:0.00} s before the blast: the ice held that long");
            Check22(!takenEarly && takeHoldMax <= 0f, $"2: with F held (FORCED) from the start to the blast the core did not come out through the ice (taken {takenEarly}, the take's hold reached {takeHoldMax:0.00} s)");
            // the sound's own record
            int files = 0, badLead = 0, badTurn = 0; float breathAt = -1f, hushAt = -1f; bool ringSaid = false, energySaid = false, riseSaid = false; string leads = "";
            foreach (var e in RaidSound.Events)
            {
                if (e.Contains("pulse file")) { files++; bool p3 = e.Contains("pulse_3_big"); int bi = e.IndexOf("before beat "); int beat = int.Parse(e.Substring(bi + 12)); int si = e.IndexOf("started ") + 8; float lead = float.Parse(e.Substring(si, e.IndexOf(" s before") - si), System.Globalization.CultureInfo.InvariantCulture); leads += $"{(p3 ? "3" : "1")}:{lead:0.000} ";
                    if ((beat % 2 == 1) != p3) badTurn++; float want = beat == 1 && lead <= 0f ? 0f : RaidSound.LeadS(beat); if (lead > want + 0.001f || lead < want - 0.045f) badLead++; }
                if (e.Contains("the breath starts")) { int si = e.IndexOf("starts ") + 7; breathAt = float.Parse(e.Substring(si, e.IndexOf(" s before") - si), System.Globalization.CultureInfo.InvariantCulture); }
                if (e.Contains("s before the blast: the rise")) { int si = e.IndexOf(' ') + 1; hushAt = float.Parse(e.Substring(si, e.IndexOf(" s before") - si), System.Globalization.CultureInfo.InvariantCulture); }
                if (e.Contains("BLAST") && e.Contains("ringing starts")) ringSaid = true; if (e.Contains("the energy starts")) energySaid = true; if (e.Contains("the rise loop starts")) riseSaid = true;
            }
            Check22(files == sl.Pulses && badTurn == 0 && badLead == 0, $"3: every beat has its pulse file, the two taking turns, started so the hit lands on the beat: {files} files for {sl.Pulses} beats (file:seconds before the beat: {leads}; wanted 0.12 for pulse_3, 0.25 for pulse_1, the first on the beat; a frame is 0.033 s), wrong turn {badTurn}, wrong start {badLead}");
            Check22(energySaid && riseSaid, $"3: the core's energy and the endless rise ran (energy said {energySaid}, rise said {riseSaid})");
            Check22(breathAt > RaidSound.BreathLeadS - 0.045f && breathAt <= RaidSound.BreathLeadS + 0.001f && hushAt > RaidSound.HushS - 0.045f && hushAt <= RaidSound.HushS + 0.001f, $"4: the breath started {breathAt:0.000} s before the blast (wanted 3.02); the rise, the energy and the world stopped {hushAt:0.000} s before it (wanted 0.12)");
            Check22(ringSaid, "5: at the blast the ringing starts (he is within 40 m)");
            // after the blast: 8 s silent, back by 13.5 s; the beats and the rise again after the quiet
            float w1 = -1f, w7 = -1f, w10 = -1f, hz10 = -1f, w14 = -1f; bool ring1 = false; float riseBack = 0f, firstBeatAfter = -1f; int p0 = sl.Pulses; int pvQuiet = 0, pvAll = 0; float pvOver = 0f, pvMax = 0f; // the Checker 12-25: the pulse mend itself, read at the pulse sources: no pulse source may be louder than the world factor
            while (Time.time - blastT < 16f)
            {
                { float pv = RaidSound.I ? RaidSound.I.PulseVolNow : -1f, wf = GE.Survival.Core.Sfx.World; if (pv >= 0f) { pvAll++; pvMax = Mathf.Max(pvMax, pv); if (wf < 0.5f) pvQuiet++; pvOver = Mathf.Max(pvOver, pv - wf); } }
                Keep(); T.Camera.Yaw = yaw; float t = Time.time - blastT; ClipFrame39(); if (Cw39Clip && t >= 14.5f && wav39 != null) ClipEnd39();
                if (t >= 1f && w1 < 0f) { w1 = RaidSound.World; ring1 = RaidSound.I && RaidSound.I.RingPlaying; } if (t >= 7.8f && w7 < 0f) w7 = RaidSound.World; if (t >= 10f && w10 < 0f) { w10 = RaidSound.World; hz10 = RaidSound.WorldHz; } if (t >= 14f && w14 < 0f) w14 = RaidSound.World;
                if (sl.Pulses > p0 && firstBeatAfter < 0f) firstBeatAfter = t; if (firstBeatAfter >= 0f && RaidSound.I) riseBack = Mathf.Max(riseBack, RaidSound.I.RiseNow);
                yield return null;
            }
            ClipEnd39();
            Check22(pvQuiet > 0 && pvOver <= 0.01f && pvMax > 0.02f, $"5: the pulse goes through the world factor, read at the pulse sources themselves in the 16 s after the blast: a pulse file was playing in {pvAll} frames, in {pvQuiet} of them the world factor was under 0.5; the most a pulse source stood over the world factor {pvOver:0.000} (wanted 0.01 at most); the loudest {pvMax:0.000}{(pvQuiet == 0 ? "; NOT PROVED: no pulse file played while the world was quiet" : "")}");
            Check22(Mathf.Approximately(w1, 0f) && Mathf.Approximately(w7, 0f) && ring1 == RaidSound.Ringing, $"5: the world is silent 1 s and 7.8 s after the blast (volume {w1:0.00}, {w7:0.00}); the ringing plays: {ring1}");
            Check22(w10 > 0.05f && w10 < 0.6f && hz10 > 350f && hz10 < 16000f && Mathf.Approximately(w14, 1f), $"5: it comes back muffled: at 10 s volume {w10:0.00} through {hz10:0} Hz; at 14 s volume {w14:0.00}, whole");
            Check22(firstBeatAfter >= S.blastQuietS - 0.05f && riseBack > 0.05f, $"6: the beats go on {firstBeatAfter:0.0} s after the blast (quiet {S.blastQuietS:0} s) and the rise comes back with them (it reached {riseBack:0.00} of full by 16 s)");
            SwarmSleeper.GateTake = true; { float t = Time.time; while (!sl.Taken && Time.time - t < 4f) { Keep(); T.Camera.Yaw = yaw; yield return null; } } SwarmSleeper.GateTake = false;
            Check22(sl.Taken, $"7: after the blast the take works (FORCED: F held): taken {sl.Taken}");
            Shot("1_after_the_blast", at + Vector3.up * 2.2f - toCore.normalized * 4f, sl.CorePos, "FORCED: thaw set, face 80 C. After the blast and the take"); yield return null;

            // ---- part B: the fire goes out in the last gap before the thaw is full: the blast is called off; lit again: it comes ----
            sl.Refreeze(); RaidSound.Events.Clear(); sl.GateFaceC = 80f; sl.GateLit = 1; sl.GateSetThaw(0.975f); float tB = Time.time;
            while (sl.BlastDue < 0f && !sl.Thawed && Time.time - tB < 8f) { Keep(); yield return null; }
            bool fixedB = sl.BlastDue >= 0f && sl.Thaw < 1f; float dueB = sl.BlastDue; Say($"  part B: thaw set to 0.975; the blast was fixed {Time.time - tB:0.00} s later, due in {dueB - Time.time:0.00} s, thaw {sl.Thaw:0.000}");
            if (!fixedB) Check22(false, "8: part B: the blast was fixed while the thaw was not yet full");
            else
            {
                { float t = Time.time; while (Time.time - t < 1.0f && sl.Thaw < 0.995f) { Keep(); yield return null; } }
                bool breathRan = RaidSound.I && RaidSound.I.BreathPlaying; float thawOut = sl.Thaw; sl.GateLit = 0; yield return null; yield return null; yield return null;
                Check22(sl.BlastsCalledOff == 1 && sl.BlastDue < 0f, $"8: FORCED: the fire put out {dueB - Time.time:0.00} s before the blast, thaw {thawOut:0.000}: the blast is called off ({sl.BlastsCalledOff} time, the fixed time cleared: {sl.BlastDue < 0f}); the breath was playing: {breathRan}");
                { float t = Time.time; while (Time.time - t < 6f) { Keep(); yield return null; } }
                Check22(!sl.Thawed && sl.BlastT < 0f && sl.Pulses == 1 && Mathf.Approximately(RaidSound.World, 1f) && !(RaidSound.I && RaidSound.I.BreathPlaying), $"8: 6 s with the fire out: no blast, the ice on, no beat ({sl.Pulses} beat in all), the breath silent, the world's volume {RaidSound.World:0.00}");
                sl.GateLit = 1; float tL = Time.time; while (!sl.Thawed && Time.time - tL < 30f) { Keep(); yield return null; }
                bool first3 = false; foreach (var e in RaidSound.Events) if (e.Contains("pulse_3_big started 0.000 s before beat 1") && float.Parse(e.Substring(0, e.IndexOf(' ')), System.Globalization.CultureInfo.InvariantCulture) >= tL - 0.01f) first3 = true;
                Check22(sl.Thawed && sl.BlastT > 0f && first3, $"8: FORCED: lit again: the first beat plays pulse_3_big on the beat ({first3}), and the blast comes {sl.BlastT - tL:0.0} s after the lighting ({sl.Pulses} beats in all)");
            }
            foreach (var e in RaidSound.Events) Say("    sound: " + e);
            // ---- part C: he dies in the silence: the world's sound is back at once, and whole after the restart ----
            if (sl.Thawed && sl.BlastT > 0f)
            {
                while (Time.time - sl.BlastT < 2f) { Keep(); yield return null; }
                Check22(Mathf.Approximately(Sfx.World, 0f) && Mathf.Approximately(Sfx.Group, RaidSound.Proposals ? RaidSound.GroupQuiet : 0f) && Mathf.Approximately(Sfx.LowHz, 350f) && Mathf.Approximately(AudioListener.volume, 1f), $"9: 2 s after the blast the sound player has the world at {Sfx.World:0.00}, the gun and the machines at {Sfx.Group:0.00} through {Sfx.LowHz:0} Hz; the listener itself is not touched ({AudioListener.volume:0.00}), so his gasps stay");
                Check22(Mathf.Approximately(Sfx.Vol("footstep_snow", 0.35f), 0f) && Sfx.Vol("rifle_shot_heavy", 1f) > 0.1f, $"9: a step now plays at volume {Sfx.Vol("footstep_snow", 0.35f):0.00}, a shot at {Sfx.Vol("rifle_shot_heavy", 1f):0.00} (a shot is {Mathf.Clamp01(Sfx.Master):0.00} in a whole world)");
                int n0 = CrashWatchRestart.Count; cb.Kill("FORCED: killed by the gate in the silence"); double k0 = UnityEditor.EditorApplication.timeSinceStartup; while (UnityEditor.EditorApplication.timeSinceStartup - k0 < 0.8) yield return null;
                Check22(Sfx.WorldAsEver && !(RaidSound.I && RaidSound.I.RingPlaying), $"9: FORCED death 2 s into the silence: 0.8 real s later the world's sound is whole (world {Sfx.World:0.00}, gun and machines {Sfx.Group:0.00}, low-pass {Sfx.LowHz:0}) and the ringing has stopped");
                while (CrashWatchRestart.Count == n0 && UnityEditor.EditorApplication.timeSinceStartup - k0 < 40.0) yield return null;
                { double t0 = UnityEditor.EditorApplication.timeSinceStartup; while ((CrashWatchPatrol.I == null || !CrashWatchPatrol.I.Armed) && UnityEditor.EditorApplication.timeSinceStartup - t0 < 60.0) yield return null; }
                Check22(CrashWatchRestart.Count == n0 + 1 && Sfx.WorldAsEver && Mathf.Approximately(RaidSound.World, 1f) && Mathf.Approximately(AudioListener.volume, 1f), $"9: after the restart that came by itself ({CrashWatchRestart.Count - n0} restart) the world's sound is whole: world {Sfx.World:0.00}, gun and machines {Sfx.Group:0.00}, low-pass {Sfx.LowHz:0}");
            }
            if (sl) { sl.GateFaceC = -1f; sl.GateLit = -1; }
        }
    }
}
