using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // Brief 12c step 12: the raider sound hooks skipped in step 8 (Sound swap list M1, office-sound c894f28, all DECIDED). Audio only
    // (world rules 1, 2): nothing here reads back into the sim. Set B only (SoundSet.B); set A keeps today's silence.
    // - Siphon moving: siphon_move_loop, a 3D loop on each moving Siphon from a random start, rolloff out to 30 m, volume 0.16.
    //   Voice cap: only the 6 nearest to the listener play (the rest pause), re-sorted 4 times a second.
    // - Knocker footfall: knocker_step_v2_01..03, one per stride (knob knocker_step_m, 2.6 m), random pick, pitch +-3%, 0.50,
    //   3D out to 60 m with a low-pass that closes with distance; the next step cuts the last one's tail (one source per Knocker).
    // - Knocker wall break: knocker_wall_break (0.63) when a Knocker's hit will break a wall; no lead-in, so its first 0.8 s are cut
    //   and the punch lands on the hit.
    public class RaiderVoice : MonoBehaviour
    {
        static readonly List<RaiderVoice> siphons = new List<RaiderVoice>();
        static float sortT; static Transform ear;
        static AudioClip moveLoop, wallBreak; static AudioClip[] steps; static bool loaded;
        AudioSource src; bool knocker; Vector3 lastP; float stride, speed; bool capped;

        static void Load()
        {
            if (loaded) return; loaded = true;
            moveLoop = Resources.Load<AudioClip>("Sfx_engine/siphon_move_loop");
            wallBreak = Resources.Load<AudioClip>("Sfx_engine/knocker_wall_break");
            var l = new List<AudioClip>();
            for (int i = 1; i <= 3; i++) { var c = Resources.Load<AudioClip>($"Sfx_engine/knocker_step_v2_0{i}"); if (c) l.Add(c); }
            steps = l.ToArray();
        }

        // Called from Gleaner.Make for a Siphon (not a Glowplug) or a Knocker. One line there (option a).
        public static RaiderVoice Attach(GameObject go, bool brute, bool hunter)
        {
            if (hunter) return null;
            var v = go.AddComponent<RaiderVoice>(); v.knocker = brute; v.lastP = go.transform.position;
            var s = v.src = go.AddComponent<AudioSource>();
            s.playOnAwake = false; s.spatialBlend = 1f; s.dopplerLevel = 0f; s.rolloffMode = AudioRolloffMode.Custom;
            if (brute)
            {
                s.maxDistance = 60f;
                s.SetCustomCurve(AudioSourceCurveType.CustomRolloff, new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(0.25f, 0.8f), new Keyframe(1f, 0f)));
                go.AddComponent<AudioLowPassFilter>().cutoffFrequency = 22000f;
            }
            else
            {
                s.maxDistance = 30f; s.loop = true;
                s.SetCustomCurve(AudioSourceCurveType.CustomRolloff, new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 0f)));
                siphons.Add(v);
            }
            return v;
        }

        void OnDestroy() { siphons.Remove(this); }

        static float Vol(float v) => Mathf.Clamp01(v * SoundSet.GainB(SoundSet.Grp.Combat) / (DraftOne.On ? DraftOne.CueLvl : 1f)) * Sfx.Dip;

        void Update()
        {
            float dt = Time.deltaTime; if (dt <= 0f) return;
            var d = transform.position - lastP; d.y = 0f; lastP = transform.position;
            speed = Mathf.Lerp(speed, d.magnitude / dt, 1f - Mathf.Exp(-dt * 8f));
            bool on = SoundSet.B && Sfx.Volume > 0f;
            if (on) Load();
            if (knocker) { Steps(on, d.magnitude); return; }
            if (Time.unscaledTime >= sortT) Cap();
            bool play = on && moveLoop && speed > 0.3f && !capped;
            if (play)
            {
                if (src.clip != moveLoop) { src.clip = moveLoop; src.time = Random.Range(0f, moveLoop.length); } // a random start, so a swarm doesn't phase
                src.volume = Vol(0.16f);
                if (!src.isPlaying) src.Play();
            }
            else if (src.isPlaying) src.Pause();
        }

        // the 6 nearest Siphons to the listener keep their loop
        static void Cap()
        {
            sortT = Time.unscaledTime + 0.25f;
            if (!ear) { var l = FindAnyObjectByType<AudioListener>(); ear = l ? l.transform : null; }
            Vector3 e = ear ? ear.position : Vector3.zero;
            siphons.RemoveAll(s => !s);
            siphons.Sort((a, b) => (a.transform.position - e).sqrMagnitude.CompareTo((b.transform.position - e).sqrMagnitude));
            int max = Knobs.GetI("sfx_siphon_loop_voices", 6);
            for (int i = 0; i < siphons.Count; i++) siphons[i].capped = i >= max;
        }

        void Steps(bool on, float moved)
        {
            stride += moved;
            float m = Knobs.Get("knocker_step_m", 2.6f);
            if (stride < m) return;
            stride = 0f;
            if (!on || steps == null || steps.Length == 0) return;
            if (!ear) { var l = FindAnyObjectByType<AudioListener>(); ear = l ? l.transform : null; }
            float dist = ear ? Vector3.Distance(ear.position, transform.position) : 0f;
            var lp = GetComponent<AudioLowPassFilter>(); if (lp) lp.cutoffFrequency = Mathf.Lerp(22000f, 900f, Mathf.Clamp01(dist / 60f)); // far = only the thud
            src.clip = steps[Random.Range(0, steps.Length)]; src.pitch = Random.Range(0.97f, 1.03f); src.volume = Vol(0.50f);
            src.time = 0f; src.Play(); // restarting the one source cuts the last step's tail
        }

        // A Knocker's hit on a wall that will break it (the caller checks hp before the damage goes out).
        public static void WallBreak(Vector3 at)
        {
            if (!SoundSet.B || Sfx.Volume <= 0f) return;
            Load(); if (!wallBreak) return;
            var go = new GameObject("KnockerWallBreak"); go.transform.position = at;
            var s = go.AddComponent<AudioSource>(); s.spatialBlend = 1f; s.dopplerLevel = 0f; s.rolloffMode = AudioRolloffMode.Linear; s.maxDistance = 60f;
            s.clip = wallBreak; s.volume = Vol(0.63f); s.time = Mathf.Min(0.8f, wallBreak.length - 0.01f); s.Play(); // the punch is at 0.8 s: no lead-in, so cut it
            Destroy(go, wallBreak.length);
        }
    }
}
