using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Core
{
    // SFX-1 (Lead 12-17): the one sound player. Placeholder recordings in Camp/Resources/Sfx/ (CC0, see ArtSource/Sound/placeholder_12-18/sources.md).
    // One call per event: Sfx.Play("log_drop_snow", at) plays at a place (3D); Sfx.Play2D("cloth_pack_open") for the body and UI.
    // An id is a file name without its number: "footstep_snow" picks one of footstep_snow_01..04 at random.
    // Loops: Sfx.Loop("fire_small_loop", key) gives a looping source the caller moves and sets the volume of.
    public static class Sfx
    {
        public static float Master = 0.6f;   // modest: placeholders
        static readonly Dictionary<string, AudioClip[]> clips = new Dictionary<string, AudioClip[]>();
        static readonly Dictionary<string, AudioSource> loops = new Dictionary<string, AudioSource>();
        static readonly List<AudioSource> pool = new List<AudioSource>(); static int next; static Transform root;
        // SND-PULSE-2 (Lead 12-25, a shared-file change by Coder 3): the world goes silent round a raid's blast and comes back muffled.
        // World: every id's volume factor. Group: the factor of the gun's and the machines' ids, in place of World. LowHz: a low-pass on every player (0 = none).
        // All three at their defaults (1, 1, 0) change nothing: a volume is vol * Master as before, and no filter is made.
        public static float World = 1f, Group = 1f, LowHz = 0f;
        static readonly string[] groupIds = { "rifle_", "reload_", "bullet_", "blast_small", "swarm_", "breaker_", "machine_", "wave_cue", "bite", "core_", "body_thrown_land" };
        public static bool InGroup(string id) { if (id == null) return false; foreach (var g in groupIds) if (id.StartsWith(g, System.StringComparison.Ordinal)) return true; return false; }
        public static float Factor(string id) => InGroup(id) ? Group : World;
        public static float Vol(string id, float vol) => Mathf.Clamp01(vol * Master * Factor(id));
        public static bool WorldAsEver => World == 1f && Group == 1f && LowHz == 0f;
        static readonly float[] shotVol = new float[16]; static readonly string[] shotId = new string[16];
        sealed class LoopFact { public string Id; public float Vol; public float Raw, Last = -1f; }
        // 12-25 (the Checker, 044c93a59): a looping player whose owner writes its volume directly (the gun's held fire, the breaker's whine) had no volume on record here, so the silence set it to 0 and paused it.
        // Such a player is read: a volume other than the one written here last is its owner's new wish. Own() puts a player of another script on record.
        public static void Own(AudioSource s, string id) { if (s && !loopFacts.ContainsKey(s)) loopFacts[s] = new LoopFact { Id = id, Vol = 0f }; }
        static readonly Dictionary<AudioSource, LoopFact> loopFacts = new Dictionary<AudioSource, LoopFact>(); static readonly Dictionary<AudioSource, AudioLowPassFilter> lows = new Dictionary<AudioSource, AudioLowPassFilter>(); static bool applied;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void NewPlay() { World = 1f; Group = 1f; LowHz = 0f; applied = false; loopFacts.Clear(); lows.Clear(); }
        public static void WorldBack() { World = 1f; Group = 1f; LowHz = 0f; Apply(); }
        // the factors onto the sounds already playing (a new sound takes them by itself); the caller runs it each frame while a factor is off its default, and once after
        public static void Apply()
        {
            if (WorldAsEver && !applied) return; applied = !WorldAsEver; if (!root) return;
            for (int k = 0; k < pool.Count && k < shotVol.Length; k++) { var s = pool[k]; if (!s || shotId[k] == null) continue; if (s.isPlaying) s.volume = Mathf.Clamp01(shotVol[k] * Factor(shotId[k])); Low(s); }
            foreach (var kv in loopFacts) { var s = kv.Key; if (!s) continue; if (s.isPlaying) { var lf = kv.Value; if (lf.Vol > 0f) { s.volume = Mathf.Clamp01(lf.Vol * Factor(lf.Id)); if (s.volume <= 0.005f) s.Pause(); } else { if (lf.Last < 0f || Mathf.Abs(s.volume - lf.Last) > 0.0005f) lf.Raw = s.volume; s.volume = lf.Last = Mathf.Clamp01(lf.Raw * Factor(lf.Id)); if (WorldAsEver) lf.Last = -1f; } } if (!s.name.StartsWith("loop swarm far", System.StringComparison.Ordinal)) Low(s); } // the far swarm loops carry their own low-pass
        }
        static void Low(AudioSource s)
        {
            lows.TryGetValue(s, out var lp); if (LowHz <= 0f) { if (lp) lp.enabled = false; return; }
            if (!lp) { lp = s.gameObject.AddComponent<AudioLowPassFilter>(); lows[s] = lp; } lp.enabled = true; lp.cutoffFrequency = LowHz;
        }

        static AudioClip[] Get(string id)
        {
            if (clips.TryGetValue(id, out var a)) return a;
            var l = new List<AudioClip>(); var one = Resources.Load<AudioClip>("Sfx/" + id); if (one) l.Add(one);
            for (int k = 1; k <= 9; k++) { var c = Resources.Load<AudioClip>($"Sfx/{id}_{k:00}"); if (c) l.Add(c); }
            if (l.Count == 0) Debug.LogWarning("SFX no clip " + id);
            return clips[id] = l.ToArray();
        }
        static Transform Root()
        {
            if (root) return root;
            root = new GameObject("Sfx").transform; pool.Clear(); loops.Clear(); loopFacts.Clear(); lows.Clear(); for (int k = 0; k < shotId.Length; k++) shotId[k] = null;
            for (int k = 0; k < 16; k++) pool.Add(Source(root, "one"));
            if (!Object.FindAnyObjectByType<AudioListener>()) { var cam = Camera.main ? Camera.main : Object.FindAnyObjectByType<Camera>(); if (cam) cam.gameObject.AddComponent<AudioListener>(); }
            return root;
        }
        static AudioSource Source(Transform parent, string name)
        {
            var s = new GameObject(name).AddComponent<AudioSource>(); s.transform.SetParent(parent, false);
            s.playOnAwake = false; s.rolloffMode = AudioRolloffMode.Linear; s.minDistance = 2f; s.maxDistance = 45f; s.dopplerLevel = 0f; return s;
        }
        public static void Play(string id, Vector3 at, float vol = 1f, float pitch = 1f) => Shot(id, at, vol, 1f, pitch);
        public static void Play2D(string id, float vol = 1f, float pitch = 1f) => Shot(id, Vector3.zero, vol, 0f, pitch);
        static void Shot(string id, Vector3 at, float vol, float blend, float pitch = 1f)
        {
            var a = Get(id); if (a.Length == 0) return; Root();
            int slot = next; var s = pool[next]; next = (next + 1) % pool.Count; if (!s) return;
            if (slot < shotVol.Length) { shotVol[slot] = vol * Master; shotId[slot] = id; if (LowHz > 0f || lows.ContainsKey(s)) Low(s); }
            s.transform.position = at; s.spatialBlend = blend; s.pitch = pitch * Random.Range(0.94f, 1.06f); s.volume = Vol(id, vol);
            s.clip = a[Random.Range(0, a.Length)]; s.loop = false; s.Play();
        }
        // a looping source by key (made once); the caller moves it (3D) and sets its volume each frame; vol 0 pauses it
        public static AudioSource Loop(string id, string key, bool place = true)
        {
            Root(); if (loops.TryGetValue(key, out var s) && s) return s;
            var a = Get(id); s = Source(root, "loop " + key); s.spatialBlend = place ? 1f : 0f; s.loop = true; s.clip = a.Length > 0 ? a[0] : null; s.volume = 0f;
            loopFacts[s] = new LoopFact { Id = id, Vol = 0f }; return loops[key] = s;
        }
        public static void SetLoop(AudioSource s, float vol, Vector3 at)
        {
            if (!s || !s.clip) return; s.transform.position = at; float f = 1f; if (loopFacts.TryGetValue(s, out var lf)) { lf.Vol = vol * Master; f = Factor(lf.Id); } s.volume = Mathf.Clamp01(vol * Master * f);
            if (s.volume > 0.005f) { if (!s.isPlaying) { s.time = Random.Range(0f, s.clip.length * 0.9f); s.Play(); } } else if (s.isPlaying) s.Pause();
        }
    }
}
