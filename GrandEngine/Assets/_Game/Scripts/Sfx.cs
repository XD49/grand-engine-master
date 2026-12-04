using UnityEngine;

namespace GrandEngine
{
    // v7.4.1: small procedural sound effects (placeholders for real audio, like EngineHum).
    // Every clip is made once from sine/square/noise at startup; a pool of sources plays them with pitch.
    public static class Sfx
    {
        public static float Volume = 0.5f;
        static AudioSource[] pool; static int next;
        // brief 12c step 12: while an attack tell plays, the gun and other enemy sounds dip 4 dB (10 ms down, 150 ms back up; RaiderSet
        // README 3D rule). The tells have their own sources, so they never dip. Dip is read by RaiderVoice too.
        public static float Dip { get; private set; } = 1f;
        static float tellUntil = -9f; static float[] poolBase; static bool[] poolCombat;
        static void Track(int i, bool combat) { poolBase[i] = pool[i].volume; poolCombat[i] = combat; if (combat) pool[i].volume *= Dip; }
        class Dipper : MonoBehaviour
        {
            void Update()
            {
                float want = Time.time < tellUntil ? 0.631f : 1f, dt = Time.unscaledDeltaTime;
                Dip = Mathf.MoveTowards(Dip, want, dt * 0.369f / (want < Dip ? 0.01f : 0.15f));
                if (pool == null) return;
                for (int i = 0; i < pool.Length; i++) if (poolCombat[i] && pool[i] && pool[i].isPlaying) pool[i].volume = poolBase[i] * Dip;
            }
        }
        static AudioClip klink, surge, perfect, clean, shortS, over, bar, ignite, ship, boom, milestone, stage, research, place, craft, pick, chip, cough, shot, tick, hurt, bite, squeal;
        static float barT; static int barRun;

        // day 14 speed pass: the clips are synthesised once (about 190 ms); do it while the scene loads, not on the first klink in play
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)] static void WarmAtLoad() => Init();
        static void Init()
        {
            if (pool != null && pool[0]) return;
            var go = new GameObject("Sfx"); Object.DontDestroyOnLoad(go);
            pool = new AudioSource[10]; poolBase = new float[10]; poolCombat = new bool[10]; go.AddComponent<Dipper>();
            for (int i = 0; i < pool.Length; i++) { pool[i] = go.AddComponent<AudioSource>(); pool[i].playOnAwake = false; pool[i].spatialBlend = 0f; }
            perfect = Make(0.45f, (t, k) => Bell(t, 1046.5f, 7f) * 0.6f + Bell(t - 0.07f, 1568f, 6f) * 0.5f);
            clean = Make(0.18f, (t, k) => Sin(t, 330f) * Env(t, 18f) * 0.7f + Noise() * Env(t, 60f) * 0.25f);
            shortS = Make(0.22f, (t, k) => Sin(t, 110f - 60f * k) * Env(t, 14f) * 0.8f);
            over = Make(0.35f, (t, k) => (Square(t, 82f) * 0.5f + Noise() * 0.4f) * Env(t, 7f) * 0.7f);
            bar = Make(0.12f, (t, k) => Bell(t, 1760f, 30f) * 0.45f + Bell(t, 2637f, 40f) * 0.2f);
            ignite = Make(0.8f, (t, k) => Noise() * Mathf.Sin(k * Mathf.PI) * 0.45f + Sin(t, 55f + 40f * k) * Mathf.Sin(k * Mathf.PI) * 0.5f);
            ship = Make(0.9f, (t, k) => (Bell(t, 196f, 3.5f) * 0.6f + Bell(t, 293.7f, 4f) * 0.35f + Noise() * Env(t, 40f) * 0.3f));
            boom = Make(1.6f, (t, k) => (Noise() * 0.8f + Sin(t, 45f - 20f * k) * 0.8f) * Env(t, 2.2f));
            milestone = Make(0.9f, (t, k) => Bell(t, 523.3f, 6f) * 0.4f + Bell(t - 0.1f, 659.3f, 6f) * 0.4f + Bell(t - 0.2f, 784f, 6f) * 0.4f + Bell(t - 0.3f, 1046.5f, 4f) * 0.5f);
            stage = Make(1.6f, (t, k) => Bell(t, 261.6f, 2f) * 0.4f + Bell(t - 0.18f, 392f, 2f) * 0.4f + Bell(t - 0.36f, 523.3f, 1.6f) * 0.45f + Bell(t - 0.36f, 659.3f, 1.6f) * 0.3f);
            research = Make(0.6f, (t, k) => Bell(t, 880f, 6f) * 0.4f + Bell(t - 0.12f, 1318.5f, 5f) * 0.4f);
            place = Make(0.14f, (t, k) => Sin(t, 150f) * Env(t, 30f) * 0.7f + Noise() * Env(t, 80f) * 0.3f);
            craft = Make(0.08f, (t, k) => Bell(t, 1200f, 50f) * 0.3f);
            klink = Make(0.16f, (t, k) => Bell(t, 1318.5f, 22f) * 0.5f + Bell(t, 2637f, 35f) * 0.15f);
            surge = Make(2.2f, (t, k) => { float a = 0; for (int i = 0; i < 14; i++) { float st = i * 0.11f; a += Bell(t - st, 1046.5f * Mathf.Pow(1.0595f, (i * 5) % 17), 9f) * 0.22f; } return a + Bell(t, 523.3f, 1.5f) * 0.3f + Noise() * Env(t, 3f) * 0.08f; });
            shot = Make(0.32f, (t, k) => Noise() * Env(t, 25f) * 0.9f + Sin(t, 80f - 40f * k) * Env(t, 14f) * 0.9f + Noise() * Env(t, 8f) * 0.2f);
            tick = Make(0.05f, (t, k) => Bell(t, 2400f, 80f) * 0.45f);
            hurt = Make(0.28f, (t, k) => Sin(t, 120f - 55f * k) * Env(t, 11f) * 0.8f + Noise() * Env(t, 30f) * 0.3f);
            bite = Make(0.1f, (t, k) => Noise() * Env(t, 50f) * 0.5f + Square(t, 180f) * Env(t, 40f) * 0.2f);
            squeal = Make(0.32f, (t, k) => Sin(t, 950f - 550f * k) * Env(t, 9f) * 0.4f + Noise() * Env(t, 40f) * 0.2f);
            // Playtest 1 item 11: the old pick and shot were 0.07-0.14 s clicks, lost under the engine. Louder, longer placeholders until Sound's clips.
            pick = Make(0.2f, (t, k) => Noise() * Env(t, 35f) * 0.8f + Bell(t, 520f, 20f) * 0.5f + Sin(t, 140f) * Env(t, 25f) * 0.5f);
            // placeholder for Sound's eng_cold_cough.wav: one low cough, then three cooling ticks
            cough = Make(2.5f, (t, k) => (Noise() * 0.6f + Sin(t, 60f) * 0.8f) * Env(t, 9f) * 0.7f + Bell(t - 0.9f, 2100f, 60f) * 0.25f + Bell(t - 1.5f, 1900f, 60f) * 0.2f + Bell(t - 2.1f, 1700f, 60f) * 0.15f);
            chip = Make(0.07f, (t, k) => Noise() * Env(t, 90f) * 0.6f + Bell(t, 1100f, 70f) * 0.3f);
        }

        // ---- synthesis helpers
        static uint seed = 12345;
        static float Noise() { seed ^= seed << 13; seed ^= seed >> 17; seed ^= seed << 5; return (seed / 4294967296f) * 2f - 1f; }
        static float Sin(float t, float f) => Mathf.Sin(2f * Mathf.PI * f * t);
        static float Square(float t, float f) => Mathf.Sin(2f * Mathf.PI * f * t) >= 0 ? 1f : -1f;
        static float Env(float t, float decay) => t < 0 ? 0 : Mathf.Exp(-decay * t) * Mathf.Clamp01(t * 400f);
        static float Bell(float t, float f, float decay) => t < 0 ? 0 : (Sin(t, f) * 0.8f + Sin(t, f * 2.01f) * 0.2f) * Env(t, decay);
        static AudioClip Make(float len, System.Func<float, float, float> fn)
        {
            int rate = 44100, n = Mathf.CeilToInt(len * rate);
            var d = new float[n];
            for (int i = 0; i < n; i++) { float t = i / (float)rate; d[i] = Mathf.Clamp(fn(t, t / len), -1f, 1f) * Mathf.Clamp01((len - t) * 30f); }
            var c = AudioClip.Create("sfx", n, 1, rate, false); c.SetData(d, 0); return c;
        }

        // #25 mix groups (Sound's loudness ladder): which group each cue belongs to
        static SoundSet.Grp GroupOf(AudioClip c)
        {
            if (c == shot || c == tick || c == hurt || c == bite || c == squeal) return SoundSet.Grp.Combat;
            if (c == place || c == craft || c == pick || c == chip || c == bar) return SoundSet.Grp.Factory; // klink (strikes) stays with the engine
            if (c == milestone || c == stage || c == research || c == surge) return SoundSet.Grp.UI;
            return SoundSet.Grp.Engine;
        }

        static void Play(AudioClip c, float vol = 1f, float pitch = 1f)
        {
            if (Volume <= 0) return;
            Init();
            int pi = next; var s = pool[next]; next = (next + 1) % pool.Length;
            s.pitch = pitch; s.volume = Volume * vol * SoundSet.Gain(GroupOf(c)) * SoundSet.GainOld(GroupOf(c)) * (c == boom ? SoundSet.StrikeGain * SoundSet.StrikeB : 1f) / (DraftOne.On ? DraftOne.CueLvl : 1f); // MasterLimiter adds the Draft 1 cue level to the whole mix
            Track(pi, GroupOf(c) == SoundSet.Grp.Combat);
            s.clip = c; s.Play(); // was inside the comment above since 9fdc973, so no Sfx cue played
            LoudLog.Track(s, GroupOf(c));
        }

        // ---- the game's moments
        // r: 0 short, 1 clean, 2 perfect, 3 over-rev. Perfect rises in pitch with the streak.
        public static void Shift(int r, int streak) { Init(); Play(r == 2 ? perfect : r == 1 ? clean : r == 0 ? shortS : over, r == 2 ? 0.9f : 0.8f, r == 2 ? 1f + 0.06f * Mathf.Min(streak, 10) : 1f); }
        // bars come in fast: a run of clinks climbs a little in pitch, capped so it never gets shrill
        public static void Bar()
        {
            if (Time.time - barT < 0.06f) return;
            barRun = Time.time - barT < 0.6f ? barRun + 1 : 0; barT = Time.time;
            Init(); Play(bar, 0.45f, 1f + 0.03f * Mathf.Min(barRun, 12) + Random.Range(-0.02f, 0.02f));
        }
        public static void Ignite() { Init(); Play(ignite, 0.8f); }
        public static void Ship() { Init(); Play(ship, 0.8f); }
        public static void Boom() { Init(); Play(boom, 1f); }
        public static void Milestone() { Init(); Play(milestone, 0.8f); }
        public static void Stage() { Init(); Play(stage, 0.9f); }
        public static void Research() { Init(); Play(research, 0.7f); }
        public static void Place() { Init(); Play(place, 0.6f, Random.Range(0.95f, 1.05f)); }
        // a refused build (too cold): a dull clunk, the place sound pitched well down (placeholder until Sound makes one)
        public static void Deny() { Init(); Play(place, 0.55f, 0.5f); }
        public static void Craft() { Init(); Play(craft, 0.5f, Random.Range(0.97f, 1.03f)); }
        // v8: a drill's klink (its own note), brighter on a twin; the surge's spark shower
        static float klinkT; static int klinkN;
        public static void Klink(float note, bool dbl)
        {
            if (Time.unscaledTime - klinkT > 0.1f) { klinkT = Time.unscaledTime; klinkN = 0; }
            if (++klinkN > 3 && !dbl) return; // never more than a few at once
            Init(); Play(klink, dbl ? 0.5f : 0.22f, note * (dbl ? 1.5f : 1f));
            if (dbl) Play(klink, 0.35f, note * 2f);
        }
        public static void Surge(bool deep) { Init(); Play(surge, 1f); Play(stage, 0.5f); if (deep) { Play(surge, 0.9f, 1.26f); Play(milestone, 0.8f); Play(boom, 0.4f); } }
        // #25 set B (Sound's EngineSet, F8): baked near full scale, so these play at the README volumes
        // on the same scale as the ignition rumble (EngineVoice: 1.0 / CueLvl, no Sfx.Volume): gun 0.40, hit 0.25, die 0.32, pick 0.25.
        static AudioClip[] gunB, hitB, dieB, pickB; static bool loadedB;
        static AudioClip[] LoadB(string n, int count)
        {
            var l = new System.Collections.Generic.List<AudioClip>();
            for (int i = 1; i <= count; i++) { var c = Resources.Load<AudioClip>($"Sfx_engine/{n}_{i:00}"); if (c) l.Add(c); }
            return l.Count > 0 ? l.ToArray() : null;
        }
        static bool B(ref AudioClip[] set)
        {
            if (!SoundSet.B) return false;
            if (!loadedB) { loadedB = true; gunB = LoadB("gun_shot", 4); hitB = LoadB("hit_splat", 3); dieB = LoadB("enemy_die", 2); pickB = LoadB("mine_pick", 3); }
            return set != null;
        }
        const float Ign = 1f; // the ignition rumble = 0 dB on Sound's ladder
        static int hitsLive; static float hitsT; static float dieWindow; static int diesInWindow;
        static AudioClip Any(AudioClip[] a) => a[Random.Range(0, a.Length)];
        public static void Shot()
        {
            Init();
            if (B(ref gunB)) { PlayB(gunB == null ? null : Any(gunB), SoundSet.Grp.Combat, Ign * 0.40f, Random.Range(0.97f, 1.03f)); return; }
            Play(shot, 1f, Random.Range(0.92f, 1.08f));
        }
        public static void Hit() // a bullet hits a raider or a nest
        {
            Init();
            if (B(ref hitB))
            {
                if (Time.time > hitsT) { hitsLive = 0; hitsT = Time.time + 0.3f; }
                if (hitsLive >= 8) return; // max 8 at once
                hitsLive++; PlayB(Any(hitB), SoundSet.Grp.Combat, Ign * 0.25f, Random.Range(0.95f, 1.05f)); return;
            }
            Tick();
        }
        public static void Die(bool big) // a raider dies
        {
            Init();
            if (B(ref dieB))
            {
                if (Time.time - dieWindow > 1f) { dieWindow = Time.time; diesInWindow = 0; }
                if (diesInWindow >= 4) return; // at most 4 per second
                diesInWindow++; PlayB(Any(dieB), SoundSet.Grp.Combat, Ign * 0.32f, big ? 0.8f : Random.Range(0.95f, 1.05f)); return;
            }
            Squeal(big);
        }
        // set-B clips skip the old cue-group offsets: their README volumes are already Sound's ladder
        static void PlayB(AudioClip c, SoundSet.Grp g, float vol, float pitch)
        {
            if (!c || Volume <= 0) return;
            int pi = next; var s = pool[next]; next = (next + 1) % pool.Length;
            s.pitch = pitch; s.volume = Mathf.Clamp01(vol * SoundSet.GainB(g) / (DraftOne.On ? DraftOne.CueLvl : 1f)); // like the rumble: not scaled by Sfx.Volume
            Track(pi, g == SoundSet.Grp.Combat);
            s.clip = c; s.Play();
            LoudLog.Track(s, g);
        }
        public static void Tick() { Init(); Play(tick, 0.5f, Random.Range(0.95f, 1.1f)); }
        public static void Hurt() { Init(); Play(hurt, 0.8f); }
        // Knocker charge tell (Locked fight-knocker-charge-tell): Sound's clip, 0.6 s, three knocks at 0 / 0.2 / 0.4 s; play once at tell start.
        // M1 = size B (the 5 m Knocker): the DECIDED raider-redo tell knocker_charge_tell_v2 (Sound swap list M1 item 1, same 0.6 s and
        // knocks); knocker_charge_tell_1p9m is the old 1.9 m Knocker's, kept only for A/B.
        public const string KnockerTellClip = "Sfx_engine/knocker_charge_tell_v2";
        const float KnockerTellVol = 0.63f; // -4 dB on Sound's ladder (RaiderSet README)
        static AudioClip knockerTell;
        // 3D on the Knocker (RaiderSet 3D rule): spatialBlend 1, spread 0, no doppler, priority 0 (never culled), full to 15 m, -12 dB at 40 m.
        // Never ducked: no fight duck, not in the voice pool.
        public static void KnockerTell(GameObject on)
        {
            if (Volume <= 0 || !on) return;
            if (!knockerTell) knockerTell = Resources.Load<AudioClip>(KnockerTellClip);
            if (!knockerTell) return;
            TellPlay(on, knockerTell, KnockerTellVol);
        }
        static void TellPlay(GameObject on, AudioClip c, float vol)
        {
            var s = on.GetComponent<AudioSource>();
            if (!s)
            {
                s = on.AddComponent<AudioSource>(); s.playOnAwake = false; s.spatialBlend = 1f; s.spread = 0f; s.dopplerLevel = 0f; s.priority = 0;
                s.rolloffMode = AudioRolloffMode.Custom; s.maxDistance = 40f;
                s.SetCustomCurve(AudioSourceCurveType.CustomRolloff, new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(15f / 40f, 1f), new Keyframe(1f, 0.251f)));
            }
            s.volume = Mathf.Clamp01(vol * SoundSet.GainB(SoundSet.Grp.Combat) / (DraftOne.On ? DraftOne.CueLvl : 1f)); // like the set-B combat clips
            s.clip = c; s.Play();
            tellUntil = Mathf.Max(tellUntil, Time.time + c.length); // the dip lasts while the tell plays
            LoudLog.Track(s, SoundSet.Grp.Combat);
        }
        // Glowplug pounce tell (Sound swap list M1 item 2, DECIDED glowplug_tell_v2): -6 dB (0.50), started on the tell event; the click at
        // 0.500 s is the dodge cue. A second pouncer within 0.5 s gets the baked +3 semitone twin (never a pitched source). The same 3D
        // setup as the Knocker's tell: never ducked, not in the voice pool. Returns false when the clip is missing (the caller keeps its old cue).
        static AudioClip glowTell, glowTellB; static float glowTellAt = -9f;
        public static bool GlowplugTell(GameObject on)
        {
            if (Volume <= 0 || !on) return true;
            if (!glowTell) { glowTell = Resources.Load<AudioClip>("Sfx_engine/glowplug_tell_v2"); glowTellB = Resources.Load<AudioClip>("Sfx_engine/glowplug_tell_b_v2"); }
            if (!glowTell) return false;
            bool second = Time.time - glowTellAt < 0.5f && glowTellB; glowTellAt = Time.time;
            TellPlay(on, second ? glowTellB : glowTell, 0.5f);
            return true;
        }
        // The raider redo one-shots (Sound swap list M1 item 3): set-B combat clips through PlayB at the README volumes. Set A keeps the old cues.
        static AudioClip[] rB; static bool rLoaded; // 0 glowplug_pounce, 1 siphon_strike, 2 siphon_steal, 3 knocker_charge_hit, 4 knocker_death_v2, 5-6 siphon_death_01/02
        static readonly string[] rNames = { "glowplug_pounce", "siphon_strike", "siphon_steal", "knocker_charge_hit", "knocker_death_v2", "siphon_death_01", "siphon_death_02" };
        static AudioClip R(int i)
        {
            if (!SoundSet.B) return null;
            if (!rLoaded) { rLoaded = true; rB = new AudioClip[rNames.Length]; for (int k = 0; k < rNames.Length; k++) rB[k] = Resources.Load<AudioClip>("Sfx_engine/" + rNames[k]); }
            return rB[i];
        }
        public static void GlowplugPounce() { Init(); var c = R(0); if (c) PlayB(c, SoundSet.Grp.Combat, Ign * 0.63f, 1f); else Bite(); }
        public static void SiphonStrike() { Init(); var c = R(1); if (c) PlayB(c, SoundSet.Grp.Combat, Ign * 0.40f, 1f); else Bite(); }
        public static bool SiphonSteal() { Init(); var c = R(2); if (!c) return false; PlayB(c, SoundSet.Grp.Combat, Ign * 0.32f, 1f); return true; } // the caller repeats it with a 0.3 s gap
        public static float SiphonStealLen => R(2) ? R(2).length : 0f;
        public static void KnockerChargeHit() { Init(); var c = R(3); if (c) PlayB(c, SoundSet.Grp.Combat, Ign * 0.79f, 1f); else Bite(); }
        // A raider dies, by kind: Siphon = siphon_death_01/02 (random, pitch +-3%, 0.40, at most 3 a second), Knocker = knocker_death_v2
        // (0.71, no pitch), Glowplug = the old enemy_die until its death is picked (Die(true) as before).
        public static void DieRaider(bool knocker, bool glowplug)
        {
            Init();
            if (!glowplug)
            {
                var c = knocker ? R(4) : (Random.value < 0.5f ? R(5) : R(6));
                if (c)
                {
                    if (Time.time - dieWindow > 1f) { dieWindow = Time.time; diesInWindow = 0; }
                    if (diesInWindow >= (knocker ? 4 : 3)) return;
                    diesInWindow++; PlayB(c, SoundSet.Grp.Combat, Ign * (knocker ? 0.71f : 0.40f), knocker ? 1f : Random.Range(0.97f, 1.03f)); return;
                }
            }
            Die(knocker || glowplug);
        }
        public static void Bite() { Init(); Play(bite, 0.35f, Random.Range(0.85f, 1.15f)); }
        public static void Squeal(bool big) { Init(); Play(squeal, big ? 0.8f : 0.5f, big ? 0.55f : Random.Range(0.9f, 1.2f)); }
        // Raid warning (Sound RaiderSet, DECIDED 12-03): replaces the retired horn Sfx.Alarm at every call site.
        // -6 dB (0.50), 3D on the raid side at the edge of the warm ground: spatialBlend 1, spread 0, no doppler, priority 0,
        // flat rolloff (full level everywhere, so the ear hears which side). Never ducked, not in the voice pool, no countdown.
        // The clip's first 2.3 s are silent on purpose: the game dips its wind instead (WindDip below).
        public const string RaidWarningClip = "Sfx_engine/raid_warning";
        const float RaidWarningVol = 0.5f;
        static AudioClip raidWarning; static AudioSource raidSrc;
        public static float RaidWarnedAt = -999f;
        public static void RaidWarning(int side)
        {
            RaidWarnedAt = Time.time;
            if (Volume <= 0) return;
            if (!raidWarning) raidWarning = Resources.Load<AudioClip>(RaidWarningClip);
            if (!raidWarning) return;
            if (!raidSrc)
            {
                raidSrc = new GameObject("RaidWarning").AddComponent<AudioSource>(); raidSrc.playOnAwake = false;
                raidSrc.spatialBlend = 1f; raidSrc.spread = 0f; raidSrc.dopplerLevel = 0f; raidSrc.priority = 0;
                raidSrc.rolloffMode = AudioRolloffMode.Custom; raidSrc.maxDistance = 500f;
                raidSrc.SetCustomCurve(AudioSourceCurveType.CustomRolloff, new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f)));
            }
            var o = Fight.Out(side);
            raidSrc.transform.position = o * (EngineCore.Half + Power.Radius) + Vector3.up * 2f; // the edge of the warm ground, raid side
            raidSrc.volume = Mathf.Clamp01(RaidWarningVol * SoundSet.GainB(SoundSet.Grp.Combat) / (DraftOne.On ? DraftOne.CueLvl : 1f)); // like the set-B combat clips
            raidSrc.clip = raidWarning; raidSrc.Play();
            LoudLog.Track(raidSrc, SoundSet.Grp.Combat);
            Telemetry.Log("raid_warning", "side", Fight.SideName(side));
        }
        // The wind drop that goes with it (play rule): -16 dB over 0.6 s from 0.1 s, held, back over 0.8 s from 4.5 s to 5.3 s.
        // A gain (0.158..1) for the wind bed to multiply in. There is no wind bed in the build yet: this is its hook.
        public static float WindDip
        {
            get
            {
                float t = Time.time - RaidWarnedAt, low = 0.1585f; // -16 dB
                if (t < 0.1f || t >= 5.3f) return 1f;
                if (t < 0.7f) return Mathf.Lerp(1f, low, (t - 0.1f) / 0.6f);
                if (t < 4.5f) return low;
                return Mathf.Lerp(low, 1f, (t - 4.5f) / 0.8f);
            }
        }
        public static void Pick(float rise = 1f) { Init(); if (B(ref pickB)) { PlayB(Any(pickB), SoundSet.Grp.Factory, Ign * 0.25f, rise * Random.Range(0.97f, 1.03f)); return; } Play(pick, 1f, Random.Range(0.9f, 1.1f)); }
        public static void Cough() { Init(); Play(cough, 0.8f); }
        public static void Chip() { Init(); Play(chip, 0.6f, Random.Range(0.85f, 1.15f)); } // each pick swing
    }
}
