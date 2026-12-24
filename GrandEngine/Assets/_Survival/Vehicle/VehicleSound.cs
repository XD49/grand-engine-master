using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Vehicle
{
    // VEH-2: the engine, its track and the towed sledge, heard. Sound's own clips and wiring (SND-VEH-1). Nobody has judged them yet, so they are made to be replaced:
    // a clip is a file in Vehicle/Resources/Sfx by its name, and a vehicle's set is one word in its preset ("scout", "hauler", "crawler", "truck").
    // Own sources, not Sfx.Loop: the engine's pitch follows its speed, and Sfx shifts every single sound's pitch a little, so a start would not meet its loop.
    public sealed class VehicleSound : MonoBehaviour
    {
        public const float StartFadeS = 0.7f, StopFadeS = 0.3f, SmoothS = 0.4f, SlowPitch = 0.9f, TopPitch = 1.15f, HeavyPitch = 0.1f, SpinPitch = 0.15f, HeavyDeg = 12f, IdleShare = 0.8f;
        VehicleBody body;
        VehicleEngine engine;
        /// <summary>The sledge behind it, if there is one</summary>
        public System.Func<VehicleBody> Towed;

        AudioSource idle, load, once, track, firm, loose;
        string set = "";
        bool was;
        float up, spin, looseK, startT = -99f;
        // read-outs (the gate)
        public string Set => set;
        public float Work { get; private set; }
        public float Pitch { get; private set; }
        public float Idle => Vol(idle);
        public float Load => Vol(load);
        public float Track => Vol(track);
        public float Firm => Vol(firm);
        public float LooseSnow => Vol(loose);
        public string Once => once && once.isPlaying ? once.clip.name : "";
        static float Vol(AudioSource s) => s && s.isPlaying ? s.volume : 0f;

        AudioSource Source(string n, bool loops)
        {
            var g = new GameObject("Sound " + n);
            g.transform.SetParent(transform, false);
            var s = g.AddComponent<AudioSource>();
            s.playOnAwake = false;
            s.loop = loops;
            s.spatialBlend = 1f;
            s.rolloffMode = AudioRolloffMode.Linear;
            s.minDistance = 2f;
            s.dopplerLevel = 0f;
            return s;
        }
        static AudioClip Clip(string id)
        {
            var c = Resources.Load<AudioClip>("Sfx/" + id + "_01");
            if (!c) Debug.LogWarning("VEH no clip " + id);
            return c;
        }
        void Awake()
        {
            body = GetComponent<VehicleBody>();
            engine = GetComponent<VehicleEngine>();
            idle = Source("idle", true);
            load = Source("load", true);
            once = Source("start and stop", false);
            track = Source("track", true);
            firm = Source("sledge on firm", true);
            loose = Source("sledge in loose", true);
            track.clip = Clip("veh_tracks_loop");
            firm.clip = Clip("sledge_drag_firm_loop");
            loose.clip = Clip("sledge_drag_loose_loop");
        }
        /// <summary>The preset's own word, or a guess by what it runs on</summary>
        public static string SetOf(VehicleSpec s) => !string.IsNullOrEmpty(s.sound) ? s.sound : s.runs == Runs.Tracks ? "crawler" : s.runs == Runs.Wheels ? "truck" : "scout";

        static void Put(AudioSource s, float vol, float pitch, float far)
        {
            if (!s.clip) return;
            s.volume = Mathf.Clamp01(vol * Sfx.Master);
            s.pitch = pitch;
            s.maxDistance = Mathf.Max(3f, far);
            if (s.volume > 0.003f) { if (!s.isPlaying) s.Play(); }
            else if (s.isPlaying) s.Stop();
        }
        void Shot(string id, float vol, float far)
        {
            once.clip = Clip(id);
            if (!once.clip) return;
            once.pitch = SlowPitch;
            once.volume = Mathf.Clamp01(vol * Sfx.Master);
            once.maxDistance = Mathf.Max(3f, far);
            once.Play();
        }
        static float Share(float a, float b, float v) => Mathf.Clamp01(Mathf.InverseLerp(a, b, v));

        void LateUpdate()
        {
            var S = body.S;
            if (S == null) return;
            float dt = Time.deltaTime, k = 1f - Mathf.Exp(-dt * 3f / SmoothS), v = Mathf.Abs(body.Speed), share = Mathf.Clamp01(v / Mathf.Max(0.5f, S.topMs));
            if (SetOf(S) != set)
            {
                set = SetOf(S);
                idle.Stop();
                load.Stop();
                once.Stop();
                idle.clip = Clip($"veh_{set}_idle_loop");
                load.clip = Clip($"veh_{set}_load_loop");
            }
            float gas = body.Parked || !engine.On ? 0f : Mathf.Abs(body.Throttle);
            var sled = Towed?.Invoke();
            // it pulls hard: uphill or with the sledge behind it
            float heavy = gas * Mathf.Max(Share(0f, HeavyDeg, body.SlopeDeg * Mathf.Sign(body.Throttle)), sled ? 1f : 0f);
            Work = Mathf.Lerp(Work, engine.On ? Mathf.Max(gas, share * 0.5f) : 0f, k);
            spin = Mathf.MoveTowards(spin, body.Spinning && gas > 0f ? 1f : 0f, dt / 0.3f);
            Pitch = Mathf.Lerp(Pitch, Mathf.Lerp(SlowPitch, TopPitch, share) - HeavyPitch * heavy, k) ;
            if (Pitch < 0.5f) Pitch = SlowPitch;

            if (engine.On != was)
            {
                was = engine.On;
                startT = Time.time;
                Shot(was ? $"veh_{set}_start" : $"veh_{set}_stop", S.engineVol, S.heardM);
            }
            // the idle comes in over the start clip's last moment. If he drives off sooner, it comes in at once and the start clip goes
            float left = once.clip && once.isPlaying ? (once.clip.length - once.time) / Mathf.Max(0.1f, once.pitch) : 0f;
            bool go = engine.On && (left <= StartFadeS || Time.time - startT > 0.2f && gas > 0f);
            up = Mathf.MoveTowards(up, go ? 1f : 0f, dt / (engine.On ? StartFadeS : StopFadeS));
            if (engine.On && once.isPlaying && gas > 0f) once.volume = Mathf.MoveTowards(once.volume, 0f, dt / StartFadeS * S.engineVol * Sfx.Master);
            float a = Work * Mathf.PI * 0.5f;
            Put(idle, up * S.engineVol * IdleShare * Mathf.Cos(a), Pitch + SpinPitch * spin, S.heardM);
            Put(load, up * S.engineVol * Mathf.Sin(a), Pitch + SpinPitch * spin, S.heardM);

            bool hasTrack = S.runs == Runs.Tracks || S.runs == Runs.SkisAndTrack;
            Put(track, hasTrack && v > 0.3f && body.DownShare > 0f ? S.trackVol * share : 0f, Mathf.Lerp(0.6f, 1.1f, share) - (S.runs == Runs.Tracks ? 0.2f : 0f), S.heardM);

            float sv = sled ? Mathf.Abs(sled.Speed) : 0f, vol = 0f;
            if (sled)
            {
                firm.transform.position = loose.transform.position = sled.transform.position;
                looseK = Mathf.MoveTowards(looseK, Share(0.02f, 0.1f, sled.LooseNow), dt / 0.3f);
                bool snow = false;
                foreach (var c in sled.Places) snow |= c.Down && c.OnSnow;
                // no clip for ice and rock yet: the firm one, half as loud
                vol = sv > 0.2f && sled.DownShare > 0f ? S.sledgeVol * Share(0f, 4f, sv) * (snow ? 1f : 0.5f) : 0f;
            }
            float sp = Mathf.Lerp(0.8f, 1.05f, Share(0f, 4f, sv)), b = looseK * Mathf.PI * 0.5f;
            Put(firm, vol * Mathf.Cos(b), sp, S.heardM);
            Put(loose, vol * Mathf.Sin(b), sp, S.heardM);
        }
    }
}
