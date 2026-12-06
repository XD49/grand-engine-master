using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // Sound's ColdSet (ArtSource/Sound/ColdSet/README.md; mix sheet "Sound - Build A mix sheet v01" rows E4-E7, K1-K3), behind the knob
    // snd_cold_set (1 = these takes, 0 = none of them). View only: it reads Power / Players / the engine and changes nothing in the sim.
    //   lamp_off / lamp_on 0.12, 2D: the local player's lamp (L, sprint, craft, bash, back from a down), one per 400 ms. A relight by a shot
    //       is silent (mix sheet issue 6: under the gun it is only noise) unless snd_lamp_on_shot = 1.
    //   cold_fire_out 0.32, 3D at the Engine: the COLD timer runs out (Power.FireOut rises, the cold_start log); EngineVoice keeps its cough.
    //   freeze_a/b_01..03 0.16 (snd_freeze_take: 1 = a, 2 = b; the director's card is open) / thaw_01..03 0.12, 3D, full to 20 m: a building
    //       freezes as the edge passes it / thaws. Rotate (never the same twice), vol x0.85-1.0, pitch +-4%, 3 voices, the nearest 6, one per 120 ms.
    //   full_freeze 0.63, 3D at the Engine, spatialBlend 0.5, never culled: the ring reaches zero, or the engine goes dark (integrity 0).
    //   jump_start_catch 0.79, 2D: the crank catches from zero (frozen or dark); EngineVoice's rumble then plays at 0.5, 0.55 s later.
    //   cold_air_bed_loop 0.03, 2D loop: the player is outside the warm ring while COLD; in over 2 s, out over 1 s, off at once when COLD ends.
    // Factory group: ducked snd_fight_duck_db in a fight (all but full_freeze and the catch, the engine's own moments).
    public class ColdSounds : MonoBehaviour
    {
        const string Dir = "Sfx/Cold/";
        const float LampV = 0.12f, FireOutV = 0.32f, FreezeV = 0.16f, ThawV = 0.12f, FullV = 0.63f, CatchV = 0.79f, BedV = 0.03f, RumbleV = 0.5f;
        const float LampGap = 0.4f, IceGap = 0.12f, RumbleDelay = 0.55f, BedIn = 2f, BedOut = 1f, IceKeep = 0.6f;
        const int IceVoices = 3, IceNearest = 6;
        static ColdSounds I;
        AudioClip lampOff, lampOn, fireOut, full, jumpCatch, bed, rumble;
        readonly AudioClip[] freezeA = new AudioClip[3], freezeB = new AudioClip[3], thaw = new AudioClip[3];
        AudioSource lampSrc, engSrc, fullSrc, catchSrc, bedSrc; readonly AudioSource[] iceSrc = new AudioSource[IceVoices];
        EngineCore eng; float lastLamp = -9f, lastIce = -9f, rumbleAt = -1f, pollT; int lastFreeze = -1, lastThaw = -1;
        bool seen, wasCold, wasFrozen, wasDark;
        readonly Dictionary<Building, bool> iced = new Dictionary<Building, bool>();
        struct Ice { public Vector3 p; public bool freeze; public float t; }
        readonly List<Ice> queue = new List<Ice>();
        readonly List<Building> gone = new List<Building>(); readonly HashSet<Building> here = new HashSet<Building>();

        public static bool On => Knobs.GetI("snd_cold_set", 1) == 1;
        public static bool HoldRumble; // EngineVoice: skip its catch rumble once (this plays it at 0.5, 0.55 s after jump_start_catch)

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot() { if (I) return; var go = new GameObject("ColdSounds"); DontDestroyOnLoad(go); I = go.AddComponent<ColdSounds>(); }

        void Awake()
        {
            lampOff = L("lamp_off"); lampOn = L("lamp_on"); fireOut = L("cold_fire_out"); full = L("full_freeze");
            jumpCatch = L("jump_start_catch"); bed = L("cold_air_bed_loop"); rumble = Resources.Load<AudioClip>("Sfx/eng_ignite_rumble");
            for (int i = 0; i < 3; i++) { freezeA[i] = L("freeze_a_0" + (i + 1)); freezeB[i] = L("freeze_b_0" + (i + 1)); thaw[i] = L("thaw_0" + (i + 1)); }
            lampSrc = Src("ColdLamp", 0f, 15f); catchSrc = Src("ColdCatch", 0f, 15f); bedSrc = Src("ColdBed", 0f, 15f);
            engSrc = Src("ColdEngine", 1f, 20f); fullSrc = Src("ColdFull", 0.5f, 20f);
            fullSrc.maxDistance = 500f; fullSrc.priority = 0; // never culled
            bedSrc.loop = true; bedSrc.clip = bed;
            for (int i = 0; i < IceVoices; i++) iceSrc[i] = Src("ColdIce" + i, 1f, 20f);
            Players.OnLamp -= OnLamp; Players.OnLamp += OnLamp;
        }
        void OnDestroy() { Players.OnLamp -= OnLamp; if (eng != null) eng.Chuffed -= OnChuff; }

        static AudioClip L(string n) => Resources.Load<AudioClip>(Dir + n);

        AudioSource Src(string n, float blend, float full)
        {
            var go = new GameObject(n); go.transform.SetParent(transform, false);
            var s = go.AddComponent<AudioSource>();
            s.playOnAwake = false; s.spatialBlend = blend; s.rolloffMode = AudioRolloffMode.Linear; s.minDistance = full; s.maxDistance = full + 45f; s.dopplerLevel = 0f;
            return s;
        }

        static readonly Vector3 EnginePos = new Vector3(0f, 1.5f, 0f); // the Engine sits on the centre

        void Update()
        {
            var e = EngineCore.I;
            if (e != eng)
            {
                if (eng != null) eng.Chuffed -= OnChuff;
                eng = e; seen = false; iced.Clear(); queue.Clear(); rumbleAt = -1f; HoldRumble = false;
                if (eng != null) eng.Chuffed += OnChuff;
            }
            if (rumbleAt > 0f && Time.time >= rumbleAt) { rumbleAt = -1f; Play(catchSrc, rumble, RumbleV, 1f, EnginePos, false); }
            if (eng == null || !Power.RingOn) { seen = false; Bed(false, true); return; }

            bool cold = Power.FireOut, frozen = Power.Frozen, dark = Power.Dark;
            if (!seen) { seen = true; wasCold = cold; wasFrozen = frozen; wasDark = dark; } // a load or a fresh world starts silent
            if (cold && !wasCold && On) Play(engSrc, fireOut, FireOutV, 1f, EnginePos, true);
            if ((frozen && !wasFrozen || dark && !wasDark) && On) Play(fullSrc, full, FullV, 1f, EnginePos, false);
            wasCold = cold; wasFrozen = frozen; wasDark = dark;

            var me = Engineer.I;
            bool outside = false;
            if (me) { var p = me.transform.position; outside = Mathf.Max(Mathf.Abs(p.x), Mathf.Abs(p.z)) >= EngineCore.Half - 0.5f && !Power.Covers(p); }
            Bed(cold && outside && On, !cold || !On);

            pollT -= Time.deltaTime;
            if (pollT <= 0f) { pollT = 0.1f; PollIce(me ? me.transform.position : Vector3.zero, dark); }
            PlayIce();
        }

        // ---- freeze / thaw: each building's frozen state, diffed every 0.1 s
        static bool Iced(Building b) => Power.At(b) <= 0f && (Power.Frozen || !Power.Covers(b.Centre)); // Keeps -> At 1; inside the heat but idle -> not iced
        void PollIce(Vector3 me, bool dark)
        {
            var list = Grid.all; here.Clear();
            for (int i = 0; i < list.Count; i++)
            {
                var b = list[i]; if (b == null || b.wrecked) continue;
                here.Add(b);
                bool now = !dark && Iced(b); // integrity 0 stops everything, but that is the dark (full_freeze), not a freeze
                if (!iced.TryGetValue(b, out bool was)) { iced[b] = now; continue; } // new: silent
                if (dark || now == was) continue;
                iced[b] = now;
                if (On) queue.Add(new Ice { p = b.Centre, freeze = now, t = Time.time });
            }
            gone.Clear();
            foreach (var k in iced.Keys) if (!here.Contains(k)) gone.Add(k); // removed or wrecked
            for (int i = 0; i < gone.Count; i++) iced.Remove(gone[i]);
            // the nearest 6, fresh only
            queue.RemoveAll(q => Time.time - q.t > IceKeep);
            queue.Sort((a, c) => (a.p - me).sqrMagnitude.CompareTo((c.p - me).sqrMagnitude));
            if (queue.Count > IceNearest) queue.RemoveRange(IceNearest, queue.Count - IceNearest);
        }
        void PlayIce()
        {
            if (queue.Count == 0 || Time.time - lastIce < IceGap) return;
            AudioSource free = null;
            for (int i = 0; i < IceVoices; i++) if (!iceSrc[i].isPlaying) { free = iceSrc[i]; break; }
            if (free == null) return; // 3 at once
            var q = queue[0]; queue.RemoveAt(0); lastIce = Time.time;
            var set = q.freeze ? (Knobs.GetI("snd_freeze_take", 2) == 1 ? freezeA : freezeB) : thaw;
            int last = q.freeze ? lastFreeze : lastThaw;
            int n = Random.Range(0, 3);
            if (n == last) n = (n + 1 + Random.Range(0, 2)) % 3; // never the same twice in a row
            if (q.freeze) lastFreeze = n; else lastThaw = n;
            Play(free, set[n], (q.freeze ? FreezeV : ThawV) * Random.Range(0.85f, 1f), Random.Range(0.96f, 1.04f), q.p + Vector3.up, true);
        }

        // ---- the lamp (local player only)
        void OnLamp(int id, bool dark)
        {
            if (!On || !Engineer.I || id != Engineer.I.id || Time.time - lastLamp < LampGap) return;
            if (!dark && Players.LampWhy == "shoot" && Knobs.GetI("snd_lamp_on_shot", 0) == 0) return;
            lastLamp = Time.time;
            Play(lampSrc, dark ? lampOff : lampOn, LampV, 1f, Vector3.zero, true);
        }

        // ---- the catch from zero (the ring at zero, or dark): jump_start_catch, the rumble at 0.5 after 0.55 s
        void OnChuff(EngineCore e, bool caught)
        {
            if (!caught || !On || !(Power.Frozen || Power.Dark)) return;
            Play(catchSrc, jumpCatch, CatchV, 1f, EnginePos, false);
            HoldRumble = true; rumbleAt = Time.time + RumbleDelay;
        }

        // ---- the bed: fade in 2 s, out 1 s, cut at once when COLD ends
        float bedLvl;
        void Bed(bool want, bool cut)
        {
            if (!bed) return;
            if (cut && !want) { bedLvl = 0f; if (bedSrc.isPlaying) bedSrc.Stop(); return; }
            bedLvl = Mathf.MoveTowards(bedLvl, want ? 1f : 0f, Time.deltaTime / (want ? BedIn : BedOut));
            if (bedLvl <= 0f) { if (bedSrc.isPlaying) bedSrc.Stop(); return; }
            bedSrc.volume = Mathf.Clamp01(BedV * bedLvl * Duck() / Cue);
            if (!bedSrc.isPlaying) { bedSrc.Play(); LoudLog.Track(bedSrc, SoundSet.Grp.Factory); }
        }

        static float Cue => DraftOne.On ? DraftOne.CueLvl : 1f; // like Sfx.PlayB: MasterLimiter adds the cue level
        static float Duck() => Fight.On || Fight.RaidLive ? Mathf.Pow(10f, Knobs.Get("snd_fight_duck_db", -8f) / 20f) : 1f;

        void Play(AudioSource s, AudioClip c, float vol, float pitch, Vector3 at, bool duck)
        {
            if (!c) return;
            s.transform.position = at;
            s.Stop(); s.clip = c; s.pitch = pitch; s.loop = false;
            s.volume = Mathf.Clamp01(vol * (duck ? Duck() : 1f) / Cue);
            s.Play();
            LoudLog.Track(s, duck ? SoundSet.Grp.Factory : SoundSet.Grp.Engine);
        }
    }
}
