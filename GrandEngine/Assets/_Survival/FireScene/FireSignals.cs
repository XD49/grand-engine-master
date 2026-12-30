using System.Collections.Generic;
using GE.Survival.Fire;
using GE.Survival.Signals;
using UnityEngine;
using Sig = GE.Survival.Signals.Signals;

namespace GE.Survival.FireScene
{
    // SIGNALS-1 (switch signals.list): the wood fires tell the signals list what burns, once in fireEveryS. Called by WoodFireRig after its steps
    public static class FireSignals
    {
        static object last; static float lastT;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] public static void Clear() { last = null; lastT = 0f; }

        public static void Tell(object by, List<WoodGroup> groups, float now)
        {
            float every = Mathf.Max(0.1f, Sig.Set.fireEveryS);
            if (last == by && now >= lastT && now - lastT < every) return; last = by; lastT = now;
            Sig.Begin(SignalKind.Fire, by, now);
            for (int i = 0; i < groups.Count; i++) { var g = groups[i]; if (g.Kw > 0f) Sig.Keep(SignalKind.Fire, by, g.At, g.Kw, g.Held, now, every * 2.5f); }
            Sig.End(SignalKind.Fire, by);
        }

        /// <summary>The gun's one line at each place it fires. It stands here because the gun's assembly knows this one already</summary>
        public static void Shot(object by, Vector3 at, float now) { if (Sig.On) Sig.Once(SignalKind.Shot, by, at, 1f, now, Sig.Set.shotKeepS); }

        // For a listener that already knows this assembly (the patrol)
        /// <summary>Is the list kept now (signals.list)?</summary>
        public static bool Listed => Sig.On;
        /// <summary>Does a patrol visit any fire (signals.any_fire)?</summary>
        public static bool AnyFire => Sig.AnyFire;
        /// <summary>How often the fires are written, s: a listener may be this late</summary>
        public static float FiresEveryS => Mathf.Max(0.1f, Sig.Set.fireEveryS);
        /// <summary>The shots so far: the list's count when it is on, else the gun's own. The two do not start together: begin afresh when the switch is turned</summary>
        public static int Shots(int gunShots) => Sig.On ? Sig.Made(SignalKind.Shot) : gunShots;
        /// <summary>All burning wood within m of a place, kW, measured flat, a torch in a hand too</summary>
        public static float KwNear(Vector3 at, float m, float now) => Sig.Sum(SignalKind.Fire, at, m, now);
        /// <summary>Where a fire over minKw burns that is in no hand and not within apartM of a place already in at: each is added to it, so a heap of groups is one fire</summary>
        public static void AddOthers(float minKw, float apartM, float now, List<Vector3> at)
        {
            Sig.Near(SignalKind.Fire, Vector3.zero, 1e6f, now, all);
            foreach (var s in all) if (!s.Carried && s.Strength > minKw && !Within(at, s.At, apartM)) at.Add(s.At);
        }
        static readonly List<Signal> all = new List<Signal>();
        static bool Within(List<Vector3> list, Vector3 p, float m) { foreach (var q in list) { float x = q.x - p.x, z = q.z - p.z; if (x * x + z * z < m * m) return true; } return false; }
    }
}
