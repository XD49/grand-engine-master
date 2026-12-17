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
            root = new GameObject("Sfx").transform; pool.Clear(); loops.Clear();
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
            var s = pool[next]; next = (next + 1) % pool.Count; if (!s) return;
            s.transform.position = at; s.spatialBlend = blend; s.pitch = pitch * Random.Range(0.94f, 1.06f); s.volume = Mathf.Clamp01(vol * Master);
            s.clip = a[Random.Range(0, a.Length)]; s.loop = false; s.Play();
        }
        // a looping source by key (made once); the caller moves it (3D) and sets its volume each frame; vol 0 pauses it
        public static AudioSource Loop(string id, string key, bool place = true)
        {
            Root(); if (loops.TryGetValue(key, out var s) && s) return s;
            var a = Get(id); s = Source(root, "loop " + key); s.spatialBlend = place ? 1f : 0f; s.loop = true; s.clip = a.Length > 0 ? a[0] : null; s.volume = 0f;
            return loops[key] = s;
        }
        public static void SetLoop(AudioSource s, float vol, Vector3 at)
        {
            if (!s || !s.clip) return; s.transform.position = at; s.volume = Mathf.Clamp01(vol * Master);
            if (s.volume > 0.005f) { if (!s.isPlaying) { s.time = Random.Range(0f, s.clip.length * 0.9f); s.Play(); } } else if (s.isPlaying) s.Pause();
        }
    }
}
