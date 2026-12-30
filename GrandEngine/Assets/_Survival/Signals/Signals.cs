using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Signals
{
    public enum SignalKind { Fire, Shot }

    [System.Serializable]
    public sealed class SignalSettings
    {
        [Tooltip("s: how often the fires are written to the list")] public float fireEveryS = 1f;
        [Tooltip("s: how long a shot stays on the list for a listener that looks now and then")] public float shotKeepS = 3f;
    }

    /// <summary>One thing in the world that can be noticed. A fire is the same signal (Id) as long as it burns; every shot is a new one</summary>
    public struct Signal
    {
        public int Id; public SignalKind Kind; public Vector3 At;
        public float Strength;   // a fire: its heat, kW; a shot: 1
        public bool Carried;     // in a hand
        public object By;        // who wrote it
        public float From, Until; // s, on the clock the writer gave
    }

    /// <summary>
    /// SIGNALS-1 (switch signals.list, off): the one list of what there is to see and hear. A source writes, anyone reads.
    /// The list knows nothing of enemies: how far something is noticed is the listener's own number.
    /// A new source: Once(...) for a moment (a shot), or Begin / Keep / End once in a while for things that last (fires)
    /// </summary>
    public static class Signals
    {
        /// <summary>The switch signals.list (my-switches.csv), off by default: nobody writes and nobody reads</summary>
        public static bool On;
        /// <summary>The switch signals.any_fire, off by default: the old patrol also visits a fire that is not the crash's. Its own switch, with the list on or off</summary>
        public static bool AnyFire;
        public static readonly SignalSettings Set = new SignalSettings();

        const float SameM = 1f; // a lasting thing found again within this is the same one
        static readonly List<Signal> list = new List<Signal>();
        static readonly List<bool> kept = new List<bool>(); // in step with the list: found again since Begin
        static readonly int[] made = new int[System.Enum.GetValues(typeof(SignalKind)).Length];
        static int nextId = 1;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Clear() { list.Clear(); kept.Clear(); System.Array.Clear(made, 0, made.Length); nextId = 1; }

        public static int Live => list.Count;
        /// <summary>How many of this kind were ever made: a listener that keeps the number it last saw misses none, however seldom it looks</summary>
        public static int Made(SignalKind kind) => made[(int)kind];

        /// <summary>A moment, such as a shot: always a new signal</summary>
        public static void Once(SignalKind kind, object by, Vector3 at, float strength, float now, float keepS) { Prune(now); Add(kind, by, at, strength, false, now, keepS); }

        /// <summary>Things that last: Begin, Keep each one that is there now, End. What was not kept is gone at once</summary>
        public static void Begin(SignalKind kind, object by, float now) { Prune(now); for (int i = 0; i < list.Count; i++) if (list[i].Kind == kind && list[i].By == by) kept[i] = false; }
        public static void Keep(SignalKind kind, object by, Vector3 at, float strength, bool carried, float now, float keepS)
        {
            int best = -1; float bd = SameM * SameM;
            for (int i = 0; i < list.Count; i++)
            {
                if (kept[i] || list[i].Kind != kind || list[i].By != by) continue;
                float d = (list[i].At - at).sqrMagnitude; if (d <= bd) { bd = d; best = i; }
            }
            if (best < 0) { Add(kind, by, at, strength, carried, now, keepS); return; }
            var s = list[best]; s.At = at; s.Strength = strength; s.Carried = carried; s.Until = now + keepS; list[best] = s; kept[best] = true;
        }
        public static void End(SignalKind kind, object by) { for (int i = list.Count - 1; i >= 0; i--) if (!kept[i] && list[i].Kind == kind && list[i].By == by) Remove(i); }

        /// <summary>All live signals of a kind within m of here, measured flat; into is emptied first</summary>
        public static void Near(SignalKind kind, Vector3 here, float m, float now, List<Signal> into)
        {
            into.Clear();
            for (int i = 0; i < list.Count; i++)
            {
                var s = list[i]; if (s.Kind != kind || now > s.Until) continue;
                float x = s.At.x - here.x, z = s.At.z - here.z; if (x * x + z * z < m * m) into.Add(s);
            }
        }
        /// <summary>The summed strength of a kind within m of here, measured flat (a fire is often several groups of burning wood)</summary>
        public static float Sum(SignalKind kind, Vector3 here, float m, float now)
        {
            float q = 0f;
            for (int i = 0; i < list.Count; i++)
            {
                var s = list[i]; if (s.Kind != kind || now > s.Until) continue;
                float x = s.At.x - here.x, z = s.At.z - here.z; if (x * x + z * z < m * m) q += s.Strength;
            }
            return q;
        }

        static void Add(SignalKind kind, object by, Vector3 at, float strength, bool carried, float now, float keepS)
        {
            list.Add(new Signal { Id = nextId++, Kind = kind, At = at, Strength = strength, Carried = carried, By = by, From = now, Until = now + keepS }); kept.Add(true); made[(int)kind]++;
        }
        static void Prune(float now) { for (int i = list.Count - 1; i >= 0; i--) if (now > list[i].Until) Remove(i); }
        static void Remove(int i) { list.RemoveAt(i); kept.RemoveAt(i); }
    }
}
