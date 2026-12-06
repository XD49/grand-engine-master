using UnityEngine;

namespace GrandEngine
{
    // Sound's CrankSet (ArtSource/Sound/CrankSet/README.md), behind the knob snd_crank_set (1 = these takes, 0 = what plays
    // today: no pull sounds, the cough on cold from EngineVoice). View only: it listens to EngineCore.CrankTapped / Chuffed and
    // reads the crank's spin; nothing here changes the sim.
    //   pull: crank_tap_01..04 at random, never the same twice, pitch +-3%, 0.32; on the beat crank_tap_good 0.40; late crank_slip 0.25
    //   at most one pull sound per 150 ms; each chuff that doesn't catch: crank_catch_1..4 (more chuffs = a higher one; past 4, 4) 0.50
    //   the restart dies (the spin runs out after a chuff): crank_die 0.40, then eng_cold_cough. The catch keeps EngineVoice's rumble.
    //   Factory group (ducked in a fight), 3D at the lever (spatialBlend 1, full volume to 15 m).
    // Not wired: the first Hand's crank in F3 replaying the player's saved pull times (no Hand crank exists yet).
    public class CrankSounds : MonoBehaviour
    {
        const string Dir = "Sfx/Crank/";
        const float Tap = 0.32f, Good = 0.40f, Slip = 0.25f, Catch = 0.50f, Die = 0.40f, Gap = 0.15f;
        static CrankSounds I;
        AudioClip[] taps = new AudioClip[4], catches = new AudioClip[4]; AudioClip good, slip, die, cough;
        AudioSource tapSrc, oneSrc;
        EngineCore eng; int lastTap = -1, chuffs; float lastTapT = -9f, coughAt = -1f, spinWas; bool caught;

        public static bool On => Knobs.GetI("snd_crank_set", 1) == 1;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot() { if (I) return; var go = new GameObject("CrankSounds"); DontDestroyOnLoad(go); I = go.AddComponent<CrankSounds>(); }

        void Awake()
        {
            for (int i = 0; i < 4; i++) { taps[i] = Resources.Load<AudioClip>(Dir + "crank_tap_0" + (i + 1)); catches[i] = Resources.Load<AudioClip>(Dir + "crank_catch_0" + (i + 1)); }
            good = Resources.Load<AudioClip>(Dir + "crank_tap_good"); slip = Resources.Load<AudioClip>(Dir + "crank_slip");
            die = Resources.Load<AudioClip>(Dir + "crank_die"); cough = Resources.Load<AudioClip>("Sfx/eng_cold_cough");
            tapSrc = Src("CrankTap"); oneSrc = Src("CrankOne");
        }

        AudioSource Src(string n)
        {
            var go = new GameObject(n); go.transform.SetParent(transform, false);
            var s = go.AddComponent<AudioSource>();
            s.playOnAwake = false; s.spatialBlend = 1f; s.rolloffMode = AudioRolloffMode.Linear; s.minDistance = 15f; s.maxDistance = 60f; s.dopplerLevel = 0f;
            return s;
        }

        void Update()
        {
            var e = EngineCore.I;
            if (e != eng)
            {
                if (eng != null) { eng.CrankTapped -= OnTap; eng.Chuffed -= OnChuff; }
                eng = e; chuffs = 0; caught = false; spinWas = 0f;
                if (eng != null) { eng.CrankTapped += OnTap; eng.Chuffed += OnChuff; }
            }
            if (eng == null) return;
            // the restart died: the spin ran out after at least one chuff, and it never caught
            float spin = eng.Crank.Spin;
            if (spinWas > 0f && spin <= 0f)
            {
                if (chuffs > 0 && !caught && eng.NeedsCrank && On)
                {
                    Play(oneSrc, die, Die, 1f);
                    coughAt = Time.time + (die ? die.length : 1.1f);
                }
                chuffs = 0; caught = false;
            }
            spinWas = spin;
            if (coughAt > 0f && Time.time >= coughAt)
            {
                coughAt = -1f;
                if (cough) Play(oneSrc, cough, 1f, 1f); else Sfx.Cough(); // EngineSet README: eng_cold_cough at 1.0
            }
        }

        void OnTap(EngineCore e, int kind)
        {
            if (!On || Time.time - lastTapT < Gap) return;
            lastTapT = Time.time;
            if (kind == 1) { Play(tapSrc, good, Good, 1f); return; }
            if (kind == 2) { Play(tapSrc, slip, Slip, 1f); return; }
            int n = Random.Range(0, 4);
            if (n == lastTap) n = (n + 1 + Random.Range(0, 3)) % 4; // never the same twice in a row
            lastTap = n;
            Play(tapSrc, taps[n], Tap, Random.Range(0.97f, 1.03f));
        }

        void OnChuff(EngineCore e, bool caughtNow)
        {
            if (caughtNow) { caught = true; coughAt = -1f; return; } // EngineVoice plays eng_ignite_rumble on the catch
            chuffs++;
            if (On) Play(oneSrc, catches[Mathf.Min(chuffs, 4) - 1], Catch, 1f);
        }

        void Play(AudioSource s, AudioClip c, float vol, float pitch)
        {
            if (!c) return;
            s.transform.position = LeverNear();
            bool fight = Fight.On || Fight.RaidLive;
            float duck = fight ? Mathf.Pow(10f, Knobs.Get("snd_fight_duck_db", -8f) / 20f) : 1f;
            s.Stop(); s.clip = c; s.pitch = pitch;
            s.volume = Mathf.Clamp01(vol * duck / (DraftOne.On ? DraftOne.CueLvl : 1f)); // like Sfx.PlayB: MasterLimiter adds the cue level
            s.Play();
            LoudLog.Track(s, SoundSet.Grp.Factory);
        }

        // the lever on the side nearest the Driver
        static Vector3 LeverNear()
        {
            var ls = Layout.LeverSouth; var p = Engineer.I ? Engineer.I.transform.position : Vector3.zero;
            Vector3 best = ls; float bd = float.MaxValue;
            for (int s = 0; s < 4; s++) { var w = LayoutModels.FaceRot(s) * ls; float d = (w - p).sqrMagnitude; if (d < bd) { bd = d; best = w; } }
            return best;
        }
    }
}
