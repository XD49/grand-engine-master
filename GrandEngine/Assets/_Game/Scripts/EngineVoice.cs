using UnityEngine;

namespace GrandEngine
{
    // Engine Draft 1 (director-locked 2026-11-30, lab save "1st DRAFT", tag engine-draft-1-final).
    // Every value below is copied from reports/Engine draft 1.md. Change them there first.
    public static class DraftOne
    {
        public const bool On = true;           // false = old placeholder hum (EngineHum)

        // engine
        public const float Size = 30f, Fast = 0.7f;
        // sound
        public const float Pipe = 2.2f, Muffle = 750f, Rough = 0.1f, Misfire = 0f, Blast = 0.6f, BoomLvl = 0.1f;
        public const float CarLayer = 1f, RevFade = 0.9f, CarBy = 0.45f, Chamber = 0.25f, Open = 0.15f, Shell = 0.5f;
        public const float Verb = 0.3f, Space = 0.75f, AutoLvl = 1f;
        // mix
        public const float EngLvl = 0.85f, EqBass = -2f, EqTreble = -6f, Duck = 0.2f, CueLvl = 1.6f;
        // feel
        public const float Weight = 0.8f, GearDrop = 0.62f;
        // rev and shift feel (Engine draft 1.md): the needle's speed follows the natural torque curve (Playtest 1 item 7)
        // Rev Bench: knobs (rev_punch, rev_top_end, rev_speed, rev_gear_slow) so the tuning panel can change them live; defaults = Draft 1
        public static float Punch => Knobs.Get("rev_punch", 0.5f);
        public static float TopEnd => Knobs.Get("rev_top_end", 0.5f);
        public static float RevSpeed => Knobs.Get("rev_speed", 0.5f);
        public static float GearSlow => Knobs.Get("rev_gear_slow", 0.15f);
        public const int Gears = 8;
    }

    // The lab's engine preset after scaling to size (lab: preset()).
    public class EnginePreset
    {
        public float[] fire; public int[] bank;
        public float idle, red, pipe, tau, muf = 1f, k = 1f, clank, blower, boom;

        public static EnginePreset I6() => new EnginePreset { fire = Even(6), bank = new int[6], idle = 700, red = 6800, pipe = 2f, tau = 1f };
        static float[] Even(int n) { var a = new float[n]; for (int i = 0; i < n; i++) a[i] = i * 720f / n; return a; }

        public EnginePreset Scaled(float sizeM, float fast)
        {
            float m = Mathf.Max(0.5f, sizeM), k = m / 0.5f;
            if (k <= 1f) return this;
            float big = Mathf.Min(1f, Mathf.Log(k) / Mathf.Log(60f)), rk = Mathf.Pow(k, 1f - Mathf.Clamp01(fast));
            return new EnginePreset { fire = fire, bank = bank, idle = idle / rk, red = red / rk, pipe = pipe * k, tau = tau * Mathf.Sqrt(k), muf = Mathf.Pow(k, -0.25f), k = k, clank = big, blower = big, boom = big };
        }
    }

    // Procedural engine voice, ported 1:1 from the Mechanic Lab (studio.html synthVoice + synthBlock),
    // plus the lab's engine channel: level, duck under shift sounds, low and high shelf EQ.
    // The rpm comes from EngineCore: the rev bar while you hold the gas, a drop after each shift,
    // a starter whine while you hold F to ignite, and a wind-down after the burn ends.
    [RequireComponent(typeof(AudioSource))]
    public class EngineVoice : MonoBehaviour
    {
        public static EngineVoice I;
        public EngineCore engine;

        EngineSynth syn; EnginePreset P;
        volatile float duckUntil = -1f; // audio-time seconds
        double audioTime;

        // main-thread sim (lab soundTick)
        int simState; float x, thr, crankSim, lim; bool wasRunning, dying, wasRevving, wasAlive;
        int lightN;
        // Playtest 1 items 9 + 10 (Sound - Engine and weapon spec v0, sections 1-2): hot idle floor, start rumble, cold cough
        float xIdle = 0.18f;                       // the floor the revs settle to: 0.18 + 0.2 x heat, smoothed over ~1.5 s
        volatile float subT, rattleT;              // targets for the audio thread
        float subLvl, rattleLvl, catchT = 99f;    // audio-thread levels; seconds since the catch
        volatile bool caughtFlag;
        double subPh, rattlePh; uint nz = 0x1234567u; float nlp;
        AudioClip rumbleClip, coughClip; AudioSource oneShot;
        public const float SubRun = 0.08f, SubBurst = 0.45f, RattleMax = 0.18f; // about -14 dB under the 0 dB catch burst

        float engGain = DraftOne.EngLvl;
        // Playtest 3 item 1 (director 2026-12-03): after the ship the voice is ambient (voice_after_gain), full in the F view
        // (voice_f_gain); the hot pitch is only a little above the idle (voice_hot_rise), held voice_hot_hold_s, then eases
        // down over voice_come_down_s. The idle pitch is the gauge's idle (EngineCore.IdleRpm), the same rpm the needle shows.
        volatile float ambG = 1f; float vHot, vHoldT;
        public float AmbGain => ambG;
        public float VoiceRpm => syn != null ? syn.rpmT : 0f;
        float[] mono = new float[4096];
        Biquad lo, hi;
        int rate;

        void Start()
        {
            I = this;
            rate = AudioSettings.outputSampleRate;
            syn = new EngineSynth(); P = syn.P;
            lo = Biquad.LowShelf(140f, DraftOne.EqBass, rate); hi = Biquad.HighShelf(3200f, DraftOne.EqTreble, rate);
            var src = GetComponent<AudioSource>();
            src.clip = AudioClip.Create("engine-carrier", rate, 1, rate, false);
            src.loop = true; src.spatialBlend = 0f; src.volume = 1f; src.Play();
            // Sound's baked clips when they arrive (Resources/Sfx/eng_ignite_rumble, eng_cold_cough); synth placeholders until then
            rumbleClip = Resources.Load<AudioClip>("Sfx/eng_ignite_rumble");
            coughClip = Resources.Load<AudioClip>("Sfx/eng_cold_cough");
            // on a child: a second AudioSource next to this script's OnAudioFilterRead made Unity log a warning + stack trace on every Play
            var osGo = new GameObject("EngineOneShot"); osGo.transform.SetParent(transform, false);
            oneShot = osGo.AddComponent<AudioSource>(); oneShot.playOnAwake = false; oneShot.spatialBlend = 0f;
            MasterLimiter.Ensure();
        }

        // ---- called by EngineCore / ShiftSounds
        public void OnShift(int r)
        {
            float rpm = P.idle + x * (P.red - P.idle);
            x = Mathf.Max(0f, (rpm * DraftOne.GearDrop - P.idle) / (P.red - P.idle));
            if (r == 3) lim = 0.3f;
        }
        public void DuckFor(float seconds) { duckUntil = (float)audioTime + seconds; }
        public float RpmNorm => x;

        void PlayOne(AudioClip c, float vol) { oneShot.Stop(); oneShot.clip = c; oneShot.volume = vol; oneShot.Play(); LoudLog.Track(oneShot, SoundSet.Grp.Engine, LoudLog.Part.VoiceOneShot); } // a plain Play so LoudLog can follow it

        void Update()
        {
            var e = engine; if (e == null) return;
            float dt = Time.deltaTime;
            bool running = e.Running;
            // Heat carry-over step 1 (director 2026-12-03): after a ship the voice keeps running on the heat H (hot = higher idle,
            // base = idle, cooling = a sagging idle) and only goes quiet, with the cough, when the engine goes cold (H = 0).
            bool alive = running || (e.EverLit && e.H > 0f);
            float hb = EngineCore.HeatBase, cool = running ? 1f : Mathf.Clamp01(e.H / Mathf.Max(1f, hb));
            bool startHeld = e.State == EngineState.Idle && Engineer.I != null && Engineer.I.HoldingIgnite;

            if (running && !wasRunning) // caught: the one loud moment, then it settles to a steady rumble
            {
                simState = 2; x = 0.18f; thr = 0.6f; dying = false; caughtFlag = true;
                if (rumbleClip && !ColdSounds.HoldRumble) PlayOne(rumbleClip, 1f / DraftOne.CueLvl);
                ColdSounds.HoldRumble = false; // a catch from zero: ColdSounds plays the rumble at 0.5, 0.55 s after jump_start_catch
            }
            if (!alive && wasAlive) // going cold: a quick sag (0.3 s), the rumble fades, then a cough
            {
                simState = 1; crankSim = 1f; dying = true;
                if (coughClip) PlayOne(coughClip, 1f / DraftOne.CueLvl); else Sfx.Cough(); // EngineSet README: baked at -6 dB, play at 1.0
            }
            float heat = Mathf.Clamp01(e.Tell);
            xIdle += (0.18f + 0.2f * heat - xIdle) * Mathf.Min(1f, dt / 1.5f);
            subT = alive ? SubRun * (0.8f + 0.4f * thr) * Mathf.Lerp(0.4f, 1f, cool) : 0f;
            rattleT = running ? Mathf.Clamp01((Mathf.Clamp(e.Tell, 0f, 1.2f) - 0.7f) / 0.4f) * RattleMax : 0f;
            bool shipEdge = !running && wasRunning && alive;
            float ambWant = !running && alive ? (RelicView.ActiveSide >= 0 ? Knobs.Get("voice_f_gain", 1f) : Knobs.Get("voice_after_gain", 0.45f)) : 1f;
            ambG += (ambWant - ambG) * Mathf.Min(1f, dt / Mathf.Max(0.05f, Knobs.Get("voice_gain_glide_s", 1.5f)));
            wasRunning = running; wasAlive = alive;

            if (!running && alive)
            {
                // after the ship: settle from the needle to the heat's idle (up to 45% of the revs when hot, idle at base)
                simState = 2; dying = false;
                thr += (0f - thr) * Mathf.Min(1f, dt * 9f / DraftOne.Weight);
                float span = Mathf.Max(1f, e.RedStart - hb), fNow = Mathf.Clamp01((e.H - hb) / span);
                if (shipEdge) { vHot = Mathf.Clamp01((e.HeatShip - hb) / span); vHoldT = 0f; }
                vHoldT += dt;
                if (vHoldT >= Knobs.Get("voice_hot_hold_s", 6f)) vHot += (fNow - vHot) * Mathf.Min(1f, dt / Mathf.Max(0.05f, Knobs.Get("voice_come_down_s", 8f)));
                float idleRpm = EngineCore.IdleRpm > 0f ? EngineCore.IdleRpm : P.idle;
                float xh = EngineCore.IdleRpm > 0f
                    ? (idleRpm * (1f + Knobs.Get("voice_hot_rise", 0.15f) * vHot) - P.idle) / (P.red - P.idle)
                    : 0.45f * vHot; // idle_rpm off: the old 45% of the revs at the red
                x += (xh - x) * Mathf.Min(1f, dt * 1.5f);
                if (lim > 0) lim -= dt;
            }
            else if (!running)
            {
                if (startHeld && !dying) { simState = 1; crankSim = Mathf.Min(0.5f, crankSim + dt * 1.4f); }
                else if (simState == 1) { crankSim = Mathf.Max(0f, crankSim - dt * (dying ? 3.5f : 0.22f + 0.45f * crankSim)); if (crankSim <= 0.02f) { simState = 0; crankSim = 0; dying = false; } }
                thr = 0;
            }
            else
            {
                bool gas = e.Revving;
                thr += ((gas ? 1f : 0f) - thr) * Mathf.Min(1f, dt * 9f / DraftOne.Weight);
                if (gas && !wasRevving) lightN = 0;
                // Rev Bench: EngineCore.Rev is now the lab's continuous x (gas climbs, a shift drops it, off the gas it falls),
                // so the voice follows it 1:1. Playtest 2026-12-02 bug 1: the hot-idle floor (0.18 + 0.2 x heat, up to ~0.38 = 7-8 on
                // the gauge) held the pitch flat until the needle passed it; Rev 0 already sounds as idle rpm, so no floor.
                x = Mathf.Clamp01(e.Rev);
                if (lim > 0) lim -= dt;
                // the light ticks as the revs climb toward the green zone (lab tickCue)
                if (gas)
                {
                    float c = e.WinCenter, h = e.WinHalf;
                    if (e.Rev < c - h) { int n = Mathf.Clamp(Mathf.FloorToInt((e.Rev - (c - h - 0.3f)) / 0.3f * 10f), 0, 10); for (int i = lightN; i < n; i++) ShiftSounds.Tick(i); lightN = Mathf.Max(lightN, n); }
                    else lightN = 10;
                }
            }
            wasRevving = running && e.Revving;

            syn.state = simState;
            syn.crank = crankSim; syn.limT = lim;
            syn.whine = simState == 1 && startHeld && !dying;
            syn.thrT01 = thr;
            syn.rpmT = simState == 2 ? (P.idle + x * (P.red - P.idle)) * Mathf.Lerp(0.55f, 1f, cool) : simState == 1 ? crankSim * P.idle : 0f; // cooling: the idle sags
        }

        // ---- audio thread
        void OnAudioFilterRead(float[] data, int channels)
        {
            if (rate == 0 || syn == null) return;
            int n = data.Length / channels;
            if (mono.Length < n) mono = new float[n];
            syn.Block(mono, n, rate);
            float dd = Mathf.Clamp(DraftOne.Duck, 0f, 0.95f);
            float aDuck = 1f - Mathf.Exp(-1f / (0.012f * rate)), aBack = 1f - Mathf.Exp(-1f / (0.18f * rate));
            if (caughtFlag) { caughtFlag = false; catchT = 0f; if (!rumbleClip) subLvl = SubBurst; }
            float aFall = 1f - Mathf.Exp(-1f / (0.3f * rate / 3f)), aSub = 1f - Mathf.Exp(-1f / (0.25f * rate));
            double ls = 0; // LoudLog: this block's energy
            for (int i = 0; i < n; i++)
            {
                audioTime += 1.0 / rate;
                // sub rumble layer: never silent while running; after the catch the burst decays to the running level over ~4 s
                catchT += 1f / rate;
                float want = subT;
                if (want > 0f && catchT < 4f && !rumbleClip) want = Mathf.Lerp(SubBurst, want, Mathf.SmoothStep(0f, 1f, catchT / 4f));
                subLvl += (want > subLvl ? aSub : (subT <= 0f ? aFall : aSub)) * (want - subLvl);
                rattleLvl += aSub * (rattleT - rattleLvl);
                subPh += 38.0 / rate; if (subPh > 1) subPh -= 1;
                rattlePh += (syn.P.idle / 60f * 3f) / rate; if (rattlePh > 1) rattlePh -= 1;
                nz ^= nz << 13; nz ^= nz >> 17; nz ^= nz << 5; float nn = nz / 4294967296f * 2f - 1f;
                nlp += 0.02f * (nn - nlp);
                float layer = subLvl * (0.75f * Mathf.Sin((float)(subPh * 6.2831853)) + 2.5f * nlp) + rattleLvl * nn * (rattlePh < 0.5 ? 1f : 0.2f);
                bool ducked = audioTime < duckUntil;
                float wantG = DraftOne.EngLvl * (ducked ? 1f - dd : 1f) * SoundSet.EngineGain * ambG; // #25 mix; ambG: playtest 3 after-ship level
                if (catchT < 4f) wantG *= Mathf.Lerp(SoundSet.CatchGain, 1f, catchT / 4f); // round 2: the catch keeps its weight, fading to the running level
                engGain += (ducked ? aDuck : aBack) * (wantG - engGain);
                float v = (hi.Do(lo.Do(mono[i])) + layer) * engGain / DraftOne.CueLvl; // MasterLimiter adds the cue level back to the whole mix
                for (int c = 0; c < channels; c++) data[i * channels + c] = v;
                ls += v * v;
            }
            if (LoudLog.On) LoudLog.AddEngine(ls, rate);
        }

    }

    // The lab synth itself (synthVoice + synthBlock), no Unity objects, so it can also be rendered offline for tests.
    public class EngineSynth
    {
        class VS
        {
            public double th; public float[] e1 = new float[2], e2 = new float[2]; public float[][] buf = { new float[16384], new float[16384] }; public int bi;
            public float lp1, lp2, prev, nlp, rpm, thr, wp, ck, cn, cp, bp, bn, bA, bB, bo, brn, brl, cx1, cx2, cy1, cy2, dcK = 0.995f, xA, xE, xS, xC, r1, r2, hpp;
        }
        public readonly EnginePreset P = EnginePreset.I6().Scaled(DraftOne.Size, DraftOne.Fast), C = EnginePreset.I6();
        readonly VS SY = new VS(), SY2 = new VS();
        uint rng = 0x9E3779B9u;
        float Rand() { rng ^= rng << 13; rng ^= rng >> 17; rng ^= rng << 5; return rng / 4294967296f; }
        float Rn() => Rand() * 2f - 1f;
        public volatile int state;           // 0 off, 1 crank, 2 run
        public volatile float rpmT, thrT01, crank, limT;
        public volatile bool whine;
        float fr, lv = 0.1f, ag = 1f, dcp, dc;
        readonly float[] rc0 = new float[8192], rc1 = new float[8192], rc2 = new float[8192], rc3 = new float[8192], ra0 = new float[4096], ra1 = new float[4096], rcf = new float[4]; int ri;

        // offline render for tests: x = 0 idle .. 1 redline, thr = gas 0..1, mono at sr
        public static float[] Render(float x, float thr, float seconds, int sr)
        {
            var s = new EngineSynth(); s.state = 2; s.thrT01 = thr; s.rpmT = s.P.idle + x * (s.P.red - s.P.idle);
            int n = Mathf.CeilToInt(seconds * sr), blk = 1024; var o = new float[n]; var b = new float[blk];
            for (int i = 0; i < n; i += blk) { s.Block(b, blk, sr); System.Array.Copy(b, 0, o, i, Mathf.Min(blk, n - i)); }
            return o;
        }

        public void Block(float[] o, int n, int sr)
        {
            System.Array.Clear(o, 0, n);
            float rT = rpmT; int st = state; bool run = st == 2, cr = st == 1;
            float frNow = rT > 0 ? Mathf.Clamp01((rT - P.idle) / (P.red - P.idle)) : 0f; fr += (frNow - fr) * 0.35f;
            float xf = P.k > 1 ? DraftOne.RevFade : 0f, g = Mathf.Min(1f, fr / Mathf.Max(0.05f, DraftOne.CarBy));
            float eG = (1 - xf) + xf * (0.04f + 1.36f * Mathf.Cos(g * Mathf.PI / 2)), cG = (1 - xf) + xf * (0.3f + 1.1f * Mathf.Sin(g * Mathf.PI / 2));
            Voice(o, n, sr, P, SY, rT, 1f, true, eG, run, cr);
            float CL = P.k > 1 ? DraftOne.CarLayer * cG : 0f;
            if (CL > 0.001f)
            {
                float rc = rT <= 0 ? 0 : rT < P.idle ? rT * C.idle / P.idle : C.idle + (rT - P.idle) / (P.red - P.idle) * (C.red - C.idle);
                Voice(o, n, sr, C, SY2, rc, CL * 2.6f, false, 1f, run, cr);
            }
            float sp = DraftOne.Space, RV = DraftOne.Verb, rsc = (0.35f + 1.65f * sp) * sr / 44100f;
            int d0 = Mathf.RoundToInt(1116 * rsc), d1 = Mathf.RoundToInt(1188 * rsc), d2 = Mathf.RoundToInt(1277 * rsc), d3 = Mathf.RoundToInt(1356 * rsc);
            int a0 = Mathf.RoundToInt(556 * rsc), a1 = Mathf.RoundToInt(441 * rsc);
            float rfb = 0.72f + 0.26f * sp, damp = 0.35f - 0.15f * sp;
            float AL = DraftOne.AutoLvl, aT = 1f - Mathf.Exp(-1f / (1.2f * sr)), gT = 1f - Mathf.Exp(-1f / (0.4f * sr));
            bool live = run || cr;
            for (int i = 0; i < n; i++)
            {
                float sig = o[i];
                if (RV > 0.001f)
                {
                    float inp = sig * 0.03f, wet = 0f;
                    wet += Comb(rc0, d0, 0, inp, rfb, damp); wet += Comb(rc1, d1, 1, inp, rfb, damp); wet += Comb(rc2, d2, 2, inp, rfb, damp); wet += Comb(rc3, d3, 3, inp, rfb, damp);
                    { float bo = ra0[(ri - a0) & 4095], oo = -wet + bo; ra0[ri & 4095] = wet + bo * 0.5f; wet = oo; }
                    { float bo = ra1[(ri - a1) & 4095], oo = -wet + bo; ra1[ri & 4095] = wet + bo * 0.5f; wet = oo; }
                    ri = (ri + 1) & 8191; sig += wet * RV * 3f;
                }
                float y = sig - dcp + SY.dcK * dc; dcp = sig; dc = y;
                float yy = y * 1.6f; lv += aT * (yy * yy - lv);
                if (lv > 4e-4f) { float want = Mathf.Clamp(Mathf.Pow(0.42f / Mathf.Sqrt(lv), AL), 0.3f, 4f); ag += gT * (want - ag); }
                o[i] = live ? (float)System.Math.Tanh(yy * ag) * 0.6f : 0f;
            }
        }

        float Comb(float[] R, int d, int j, float inp, float fb, float damp)
        {
            float y = R[(ri - d) & 8191];
            rcf[j] = y * (1 - damp) + rcf[j] * damp; R[ri] = inp + rcf[j] * fb; return y;
        }

        // one engine voice (pulses, pipe, muffler, body); adds its raw signal into o (lab synthVoice)
        void Voice(float[] o, int n, int sr, EnginePreset p, VS S, float rT, float lvl, bool main, float eG, bool run, bool cr)
        {
            int N = p.fire.Length;
            float thrT = run ? 0.22f + 0.78f * thrT01 : 0.14f, XL = DraftOne.BoomLvl * eG;
            float r0 = S.rpm, t0 = S.thr; S.rpm = rT; S.thr = thrT;
            float K = p.k, BM = p.boom;
            float tauS = Mathf.Max(2f, p.tau * sr / 1000f), dd1 = Mathf.Exp(-1f / (tauS * 0.3f)), dd2 = Mathf.Exp(-1f / tauS);
            float bps = Mathf.Max(1f, rT / 120f * N), gapCap = Mathf.Max(0.012f, 2.2f / bps), bG = 1f / (1f + bps / 20f);
            float bT = Mathf.Min(0.04f + 0.2f * BM, gapCap) * sr, bDa = Mathf.Exp(-1f / (0.006f * sr)), bDb = Mathf.Exp(-1f / bT), bF = 48f - 18f * BM, rnA = 1f - Mathf.Exp(-2f * Mathf.PI * 140f / sr);
            float BL = DraftOne.Blast, xT = Mathf.Min(0.05f + 0.35f * BM, gapCap * 1.3f) * sr, xDa = Mathf.Exp(-1f / (0.014f * sr)), xDe = Mathf.Exp(-1f / xT), xDs = Mathf.Exp(-1f / (xT * 0.45f)), xDc = Mathf.Exp(-1f / (xT * 0.7f)), hpA = Mathf.Exp(-2f * Mathf.PI * 900f / sr);
            int D0 = Mathf.Max(8, Mathf.Min(14000, Mathf.RoundToInt(p.pipe * DraftOne.Pipe * sr / 1000f))), D1 = Mathf.Max(8, Mathf.Min(16000, Mathf.RoundToInt(D0 * 1.13f)));
            float a = 1f - Mathf.Exp(-2f * Mathf.PI * DraftOne.Muffle * p.muf / sr);
            float fCh = Mathf.Max(16f, 330f / Mathf.Pow(K, 0.6f)), Q = 0.8f + 7f * DraftOne.Chamber, w = 2f * Mathf.PI * Mathf.Min(fCh, sr / 4f) / sr, al = Mathf.Sin(w) / (2f * Q), cw = Mathf.Cos(w), A0 = 1f + al;
            float cb0 = al / A0, cb2 = -al / A0, ca1 = -2f * cw / A0, ca2 = (1f - al) / A0, chG = DraftOne.Chamber * 1.5f, open = DraftOne.Open, shell = DraftOne.Shell;
            float ckD = Mathf.Exp(-1f / (0.018f * sr));
            bool wh = main && cr && whine; float crk = crank, lm = limT;
            S.dcK += ((0.995f + 0.0045f * BM) - S.dcK) * 0.2f;
            var buf = S.buf;
            for (int i = 0; i < n; i++)
            {
                float u = i / (float)n, rpm = r0 + (rT - r0) * u, thr = t0 + (thrT - t0) * u, dth = rpm / 60f * 360f / sr;
                if (dth > 0)
                {
                    for (int c = 0; c < N; c++)
                    {
                        double rel = ((S.th - p.fire[c]) % 720 + 720) % 720;
                        if (rel + dth >= 720)
                        {
                            float amp;
                            if (run) { bool miss = Rand() < DraftOne.Misfire || (lm > 0 && Rand() < 0.6f); amp = miss ? 0.06f : thr * (1f + DraftOne.Rough * Rn()); }
                            else amp = c == 0 ? 0.22f : 0.12f;
                            int b = p.bank[c]; S.e1[b] += amp; S.e2[b] += amp;
                            if (p.clank > 0) S.ck += p.clank * amp * (0.6f + 0.4f * Rand());
                            if (BM > 0) { float e = amp * (0.85f + 0.3f * Rand()); S.bA += e; S.bB += e; S.xA += e; S.xE += e; S.xS = 1; S.xC += e; }
                        }
                    }
                    S.th = (S.th + dth) % 720;
                }
                float X = 0, XB = 0;
                if (BM > 0)
                {
                    S.bA *= bDa; S.bB *= bDb; S.xA *= xDa; S.xE *= xDe; S.xS *= xDs; S.xC *= xDc;
                    float env = Mathf.Max(0f, S.bB - S.bA * 0.9f);
                    S.bo += 2f * Mathf.PI * bF * (1f + 1.6f * Mathf.Min(1f, S.bA)) / sr; if (S.bo > 1000f) S.bo -= 2f * Mathf.PI * 150f;
                    S.brn += rnA * (Rn() - S.brn); S.brl += rnA * (S.brn - S.brl);
                    float wn = Rn(), fc = 120f + 7000f * S.xS * S.xS, gg = 1f - Mathf.Exp(-2f * Mathf.PI * fc / sr); S.r1 += gg * (wn - S.r1); S.r2 += gg * (S.r1 - S.r2);
                    float hiN = wn - S.hpp * hpA; S.hpp = wn;
                    float crackle = Rand() < S.xC * 260f / sr ? Rn() * Mathf.Min(1f, S.xC) * 1.4f : 0f;
                    XB = XL * bG * BM * BL * (S.xA * 1.8f * hiN + crackle + S.xE * 1.2f * S.r2);
                    X = XL * bG * BM * (env * (0.8f * Mathf.Sin(S.bo) + 0.9f * S.brl) + BL * (S.xA * 1.8f * hiN + crackle + S.xE * 2.6f * S.r2) + S.xE * 0.8f * S.r2);
                }
                float pipe = 0;
                for (int b = 0; b < 2; b++)
                {
                    S.e1[b] *= dd1; S.e2[b] *= dd2; float pp = S.e2[b] - S.e1[b] + X * 0.5f; var B = buf[b];
                    float y = pp - 0.55f * B[(S.bi - (b == 1 ? D1 : D0)) & 16383]; B[S.bi] = y; pipe += y;
                }
                S.bi = (S.bi + 1) & 16383;
                S.lp1 += a * (pipe - S.lp1); S.lp2 += a * (S.lp1 - S.lp2);
                float ch = cb0 * pipe + cb2 * S.cx2 - ca1 * S.cy1 - ca2 * S.cy2; S.cx2 = S.cx1; S.cx1 = pipe; S.cy2 = S.cy1; S.cy1 = ch;
                float muff = S.lp2 + ch * chG;
                float dv = muff - S.prev; S.prev = muff;
                float sig = dv * 28f * (1f - 0.75f * BM) + muff * (0.35f + 0.9f * BM) + open * pipe * (0.35f + 0.9f * BM);
                S.nlp += 0.15f * (Rn() - S.nlp); if (rpm > 0) sig += S.nlp * 0.05f * thr * (0.3f + rpm / 8000f);
                sig += shell * XB * 2.4f;
                if (p.clank > 0 && S.ck > 1e-4f) { S.ck *= ckD; S.cn += 0.6f * (Rn() - S.cn); S.cp += 2f * Mathf.PI * (310f + 40f * Rand()) / sr; if (S.cp > 1000f) S.cp -= 2f * Mathf.PI * 100f; sig += S.ck * (0.22f * Mathf.Sin(S.cp) * Rn() + 0.12f * (Rn() - S.cn)); }
                if (p.blower > 0 && rpm > 0) { float f = rpm / p.red; S.bp += 2f * Mathf.PI * (90f + 520f * f) / sr; if (S.bp > 1000f) S.bp -= 2f * Mathf.PI * 100f; S.bn += 0.02f * (Rn() - S.bn); sig += p.blower * thr * (0.035f * f * Mathf.Sin(S.bp) + 0.25f * S.bn * (0.3f + f)); }
                if (wh) { S.wp += 2f * Mathf.PI * (160f + crk * 900f) / sr; if (S.wp > 1000f) S.wp -= 2f * Mathf.PI * 100f; sig += 0.05f * Mathf.Sin(S.wp); }
                o[i] += sig * lvl;
            }
        }
    }

    // RBJ biquad (shelves for the engine EQ, low/high pass for the baked shift sounds)
    public struct Biquad
    {
        float b0, b1, b2, a1, a2, x1, x2, y1, y2;
        public float Do(float x) { float y = b0 * x + b1 * x1 + b2 * x2 - a1 * y1 - a2 * y2; x2 = x1; x1 = x; y2 = y1; y1 = y; return y; }
        static Biquad Norm(float B0, float B1, float B2, float A0, float A1, float A2) => new Biquad { b0 = B0 / A0, b1 = B1 / A0, b2 = B2 / A0, a1 = A1 / A0, a2 = A2 / A0 };
        public static Biquad LowShelf(float f, float dB, int sr) { float A = Mathf.Pow(10f, dB / 40f), w = 2f * Mathf.PI * f / sr, cs = Mathf.Cos(w), al = Mathf.Sin(w) / 2f * Mathf.Sqrt(2f), sq = 2f * Mathf.Sqrt(A) * al;
            return Norm(A * ((A + 1) - (A - 1) * cs + sq), 2 * A * ((A - 1) - (A + 1) * cs), A * ((A + 1) - (A - 1) * cs - sq), (A + 1) + (A - 1) * cs + sq, -2 * ((A - 1) + (A + 1) * cs), (A + 1) + (A - 1) * cs - sq); }
        public static Biquad HighShelf(float f, float dB, int sr) { float A = Mathf.Pow(10f, dB / 40f), w = 2f * Mathf.PI * f / sr, cs = Mathf.Cos(w), al = Mathf.Sin(w) / 2f * Mathf.Sqrt(2f), sq = 2f * Mathf.Sqrt(A) * al;
            return Norm(A * ((A + 1) + (A - 1) * cs + sq), -2 * A * ((A - 1) + (A + 1) * cs), A * ((A + 1) + (A - 1) * cs - sq), (A + 1) - (A - 1) * cs + sq, 2 * ((A - 1) - (A + 1) * cs), (A + 1) - (A - 1) * cs - sq); }
        public static Biquad LowPass(float f, int sr) { float w = 2f * Mathf.PI * Mathf.Min(f, sr * 0.45f) / sr, cs = Mathf.Cos(w), al = Mathf.Sin(w) / (2f * 0.7071f);
            return Norm((1 - cs) / 2, 1 - cs, (1 - cs) / 2, 1 + al, -2 * cs, 1 - al); }
        public static Biquad HighPass(float f, int sr) { float w = 2f * Mathf.PI * Mathf.Min(f, sr * 0.45f) / sr, cs = Mathf.Cos(w), al = Mathf.Sin(w) / (2f * 0.7071f);
            return Norm((1 + cs) / 2, -(1 + cs), (1 + cs) / 2, 1 + al, -2 * cs, 1 - al); }
    }

    // The lab's output stage for the whole game mix: the cue level back on, then a fast limiter
    // (threshold -4 dB, ratio 20, attack 2 ms, release 120 ms). Lives on the AudioListener.
    public class MasterLimiter : MonoBehaviour
    {
        float env = 0f, gain = 1f; int rate;
        public static void Ensure()
        {
            var l = Object.FindAnyObjectByType<AudioListener>();
            if (l && !l.GetComponent<MasterLimiter>()) l.gameObject.AddComponent<MasterLimiter>();
        }
        void Awake() { rate = AudioSettings.outputSampleRate; }
        void OnAudioFilterRead(float[] data, int channels)
        {
            if (rate == 0) return;
            float th = Mathf.Pow(10f, -4f / 20f), ratio = 20f, knee = 2f;
            float aA = 1f - Mathf.Exp(-1f / (0.002f * rate)), aR = 1f - Mathf.Exp(-1f / (0.12f * rate));
            for (int i = 0; i < data.Length; i += channels)
            {
                float pk = 0f;
                for (int c = 0; c < channels; c++) { data[i + c] *= DraftOne.CueLvl * SoundSet.MasterGain; pk = Mathf.Max(pk, Mathf.Abs(data[i + c])); }
                env += (pk > env ? aA : aR) * (pk - env);
                float over = env > 1e-6f ? 20f * Mathf.Log10(env) - 20f * Mathf.Log10(th) : -99f, red = 0f;
                if (over > knee / 2) red = over * (1f - 1f / ratio);
                else if (over > -knee / 2) { float z = over + knee / 2; red = (1f - 1f / ratio) * z * z / (2f * knee); }
                float want = Mathf.Pow(10f, -red / 20f);
                gain += (want < gain ? aA : aR) * (want - gain);
                for (int c = 0; c < channels; c++) data[i + c] = Mathf.Clamp(data[i + c] * gain, -1f, 1f);
            }
        }
    }
}
