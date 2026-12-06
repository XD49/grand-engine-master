using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // Hit sounds v02 (Coder 2; Sound's import list: reports/Sound - Coder import list M1.md, approved card snd-m1-hits-v02).
    //   armour: a bullet bounces off armour (Knocker v2 plate/arm/head), -8 dB = 0.40.  weak: a bullet hurts, -6 dB = 0.50.
    //   5 variants each, random, never the same twice in a row; pitch +-3%; at most one per 60 ms per target;
    //   3D at the hit point, priority 0. They replace set B's hit_splat_* placeholders (Sfx.Hit stays the fallback).
    // Files: Resources/Sfx_engine/hit_armour_v02_01..05, hit_weak_v02_01..05. Each call returns false when the sound set
    // or the files are missing, so the caller keeps its old sound. (Own file so it does not clash with M1-08's FightSfx.cs.)
    public static class HitSfx
    {
        public const float ArmourVol = 0.40f, WeakVol = 0.50f, Gap = 0.06f;
        static AudioSource[] pool; static int next;
        static AudioClip[] armour, weak; static bool loaded;
        static int lastArmour = -1, lastWeak = -1;
        static readonly Dictionary<int, float> lastAt = new Dictionary<int, float>();

        public static bool Armour(Vector3 at, int who) => Ready() && Hit(armour, ref lastArmour, ArmourVol, at, who, Time.time);
        public static bool Weak(Vector3 at, int who) => Ready() && Hit(weak, ref lastWeak, WeakVol, at, who, Time.time);

        // the rules, apart from playing (tests): which variant, or -1 = this target sounded under 60 ms ago (handled, no sound)
        public static int Pick(int count, ref int last, int who, float now)
        {
            if (lastAt.TryGetValue(who, out var t) && now - t < Gap && now >= t) return -1;
            lastAt[who] = now;
            if (lastAt.Count > 256) { lastAt.Clear(); lastAt[who] = now; }
            int i = Random.Range(0, count);
            if (count > 1 && i == last) i = (i + Random.Range(1, count)) % count;
            last = i;
            return i;
        }
        public static void Reset() { lastAt.Clear(); lastArmour = lastWeak = -1; }

        static bool Hit(AudioClip[] set, ref int last, float vol, Vector3 at, int who, float now)
        {
            if (set == null) return false;
            int i = Pick(set.Length, ref last, who, now);
            if (i < 0) return true;
            var s = pool[next]; next = (next + 1) % pool.Length;
            s.transform.position = at; s.pitch = Random.Range(0.97f, 1.03f);
            s.volume = Mathf.Clamp01(vol * SoundSet.GainB(SoundSet.Grp.Combat) / (DraftOne.On ? DraftOne.CueLvl : 1f)); // set B: not scaled by Sfx.Volume
            s.clip = set[i]; s.Play();
            LoudLog.Track(s, SoundSet.Grp.Combat);
            return true;
        }

        static bool Ready()
        {
            if (!Application.isPlaying || !SoundSet.B || Sfx.Volume <= 0f) return false;
            if (!loaded) { loaded = true; armour = Many("hit_armour_v02_"); weak = Many("hit_weak_v02_"); }
            if (pool == null || !pool[0])
            {
                var go = new GameObject("HitSfx"); Object.DontDestroyOnLoad(go);
                pool = new AudioSource[8];
                for (int i = 0; i < pool.Length; i++)
                {
                    var c = new GameObject("Voice"); c.transform.SetParent(go.transform, false);
                    var a = pool[i] = c.AddComponent<AudioSource>(); a.playOnAwake = false; a.priority = 0; a.spatialBlend = 1f;
                    a.rolloffMode = AudioRolloffMode.Linear; a.minDistance = 8f; a.maxDistance = 80f;
                }
            }
            return true;
        }
        static AudioClip[] Many(string n)
        {
            var l = new List<AudioClip>();
            for (int i = 1; i <= 5; i++) { var c = Resources.Load<AudioClip>($"Sfx_engine/{n}{i:00}"); if (c) l.Add(c); }
            return l.Count > 0 ? l.ToArray() : null;
        }
    }
}
