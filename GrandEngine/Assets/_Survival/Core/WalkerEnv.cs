using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Core
{
    // ENV-ALL (the director's standing rule): every environmental effect reaches every walker in the world: the player, enemies,
    // animals later. No walker is fed by hand and none is skipped: each Walker, every frame, asks the world's sources what the air,
    // the wind (with shelter), the heat and the fire are where it stands, and keeps the answer in Walker.Env. The rules that read it
    // (MoveBody's wind and load, the cold later) then treat every body the same; bodies differ only by their own settings (height,
    // leg, mass), never by an exemption.
    // The snow rig is the source of air, wind, shelter, chill and heat; the fire scene adds fire hurt. Snow depth and crust are read
    // by the Walker itself from its ground (also every walker). What a body carries is its own (Walker.SetLoad).
    public struct EnvReading
    {
        public bool Fed;          // a source answered this frame (false = no world around it: nothing changes)
        public Vector2 Wind;      // m/s toward where the air at this body blows (shelter counted)
        public float WindMs;      // its speed
        public float OpenWindMs;  // the wind at this height with no shelter
        public float Shelter;     // 0..1 of the wind blocked upwind of this body
        public float AirC;        // air temperature at the body, deg C
        public float ChillC;      // how much colder the wind makes it feel, deg C
        public float HeatC;       // heat from fires and other warm things at the chest, deg C
        public float FeltC;       // what the body feels: air - chill + heat - wet
        public float WetC;        // ICE-WET-1: how much colder its wet clothes make it feel, deg C
        public float HurtPerS;    // fire hurt at the body (standing in a flame or a burning spill), per second
    }

    public interface IEnvSource
    {
        // add what this source knows about the place a walker stands (the walker's own height is w.Settings.height)
        void Read(Walker w, Vector3 feet, ref EnvReading env);
    }

    public static class WalkerEnv
    {
        static readonly List<IEnvSource> sources = new List<IEnvSource>();
        static readonly List<Walker> walkers = new List<Walker>();
        public static IReadOnlyList<Walker> All => walkers;
        public static int SourceCount => sources.Count;

        public static void Add(IEnvSource s) { if (s != null && !sources.Contains(s)) sources.Add(s); }
        public static void Remove(IEnvSource s) { sources.Remove(s); }
        internal static void Join(Walker w) { if (!walkers.Contains(w)) walkers.Add(w); }
        internal static void Leave(Walker w) { walkers.Remove(w); }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Clear() { sources.Clear(); walkers.Clear(); }

        static readonly System.Diagnostics.Stopwatch sw = new System.Diagnostics.Stopwatch();
        // what feeding cost, ms: the last walker's, and the worst one seen (the checks reset it)
        public static float LastFeedMs, WorstFeedMs;

        // read the world at this walker into w.Env, and the wind into w.Wind (what MoveBody reads). With no sources nothing is
        // written, so a bare test walker keeps the wind and env its test gave it.
        public static void Feed(Walker w)
        {
            if (w == null || sources.Count == 0) return;
            sw.Restart();
            var e = new EnvReading();
            var feet = w.transform.position;
            for (int i = 0; i < sources.Count; i++) sources[i].Read(w, feet, ref e);
            w.Env = e;
            if (e.Fed) w.Wind = e.Wind;
            LastFeedMs = (float)sw.Elapsed.TotalMilliseconds; if (LastFeedMs > WorstFeedMs) WorstFeedMs = LastFeedMs;
        }
    }
}
