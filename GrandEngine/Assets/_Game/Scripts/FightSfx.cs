using UnityEngine;

namespace GrandEngine
{
    // M1-08 (Coder 2): the fight's set-B sounds from Sound's M1 import list (reports/Sound - Coder import list M1.md):
    //   gun B (shot, the last 5 rounds' thin shot, the empty click), the Kindler's tell / second tell / pounce / death.
    // Files live in Resources/Sfx_engine. Gun and death are 3D at the source (M1Set README); the tell and pounce are 2D (never ducked).
    // Each call returns false when the sound set or the file is missing, so the caller keeps its old placeholder.
    public static class FightSfx
    {
        static AudioSource[] pool; static int next;
        static AudioClip[] shot, shotLow; static AudioClip empty, tell, tellB, pounce, death; static bool loaded;
        static int lastShot = -1;
        public static float LastTellAt = -99f;

        static void Load()
        {
            if (loaded) return; loaded = true;
            shot = Many("gun_b_shot_", 3); shotLow = Many("gun_b_shot_low_", 3);
            empty = One("gun_b_empty"); tell = One("glowplug_tell_v2"); tellB = One("glowplug_tell_b_v2");
            pounce = One("glowplug_pounce"); death = One("kindler_death_b");
        }
        static AudioClip One(string n) => Resources.Load<AudioClip>("Sfx_engine/" + n);
        static AudioClip[] Many(string n, int count)
        {
            var l = new System.Collections.Generic.List<AudioClip>();
            for (int i = 1; i <= count; i++) { var c = One($"{n}{i:00}"); if (c) l.Add(c); }
            return l.Count > 0 ? l.ToArray() : null;
        }

        static bool Ready()
        {
            if (!Application.isPlaying || !SoundSet.B || Sfx.Volume <= 0f) return false;
            Load();
            if (pool == null || !pool[0])
            {
                var go = new GameObject("FightSfx"); Object.DontDestroyOnLoad(go);
                pool = new AudioSource[8];
                for (int i = 0; i < pool.Length; i++)
                {
                    var c = new GameObject("Voice"); c.transform.SetParent(go.transform, false);
                    pool[i] = c.AddComponent<AudioSource>(); pool[i].playOnAwake = false;
                    pool[i].rolloffMode = AudioRolloffMode.Linear; pool[i].minDistance = 8f; pool[i].maxDistance = 80f;
                }
            }
            return true;
        }

        // like Sfx's set B: README volumes on the ignition rumble's scale, not scaled by Sfx.Volume
        static bool Play(AudioClip c, float vol, Vector3? at)
        {
            if (!c) return false;
            var s = pool[next]; next = (next + 1) % pool.Length;
            s.spatialBlend = at.HasValue ? 1f : 0f;
            if (at.HasValue) s.transform.position = at.Value;
            s.pitch = 1f; s.volume = Mathf.Clamp01(vol * SoundSet.GainB(SoundSet.Grp.Combat) / (DraftOne.On ? DraftOne.CueLvl : 1f));
            s.clip = c; s.Play();
            LoudLog.Track(s, SoundSet.Grp.Combat);
            return true;
        }

        // one shot; rotate, never the same twice in a row. The last 5 rounds of the magazine use the thin "low" shots.
        public static bool Shot(Vector3 at, bool low)
        {
            if (!Ready()) return false;
            var set = low && shotLow != null ? shotLow : shot;
            if (set == null) return false;
            int i = Random.Range(0, set.Length);
            if (set.Length > 1 && i == lastShot) i = (i + 1) % set.Length;
            lastShot = i;
            return Play(set[i], 0.40f, at);
        }
        public static bool Empty(Vector3 at) => Ready() && Play(empty, 0.25f, at);
        // the tell: 0.53 s, its click at 0.5 s = the dodge cue. A second tell within 0.35 s of another plays the +3 st twin.
        public static bool KindlerTell()
        {
            if (!Ready()) return false;
            bool second = Time.time - LastTellAt < 0.35f;
            LastTellAt = Time.time;
            return Play(second && tellB ? tellB : tell, 0.50f, null);
        }
        public static bool KindlerPounce() => Ready() && Play(pounce, 0.63f, null);
        public static bool KindlerDie(Vector3 at) => Ready() && Play(death, 0.40f, at);
    }
}
