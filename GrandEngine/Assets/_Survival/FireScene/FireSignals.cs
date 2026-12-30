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
    }
}
