using GE.Survival.Core;
using GE.Survival.Inventory;
using GE.Survival.Move;
using UnityEngine;

namespace GE.Survival.Playground
{
    // The carry limit on the man. It stands in front of the walker's own rules for one step at a time and takes itself out in it: others
    // (the climb, the injector's slow walk) put their own rules there and take them back, and must never find this one.
    sealed class PackLoad : IWalkRules
    {
        public PlaygroundPack Pack;
        IWalkRules inner;

        public void Before(Walker w)
        {
            Out(w);
            if (Pack.Rule == OverLimit.Nothing || w.Rules == null) return;
            inner = w.Rules;
            w.Rules = this;
        }
        public void Out(Walker w)
        {
            if (ReferenceEquals(w.Rules, this)) w.Rules = inner;
        }
        public void Step(Walker w, Vector3 dir, bool sprint, float dt, ref WalkStep st)
        {
            Out(w);
            var rule = Pack.Rule;
            var b = Pack.Host.Body;
            float was = b ? b.Stamina : 0f;
            inner.Step(w, dir, sprint && rule == OverLimit.Nothing, dt, ref st);
            if (b && rule == OverLimit.NoRunNoRest) b.Stamina = Mathf.Min(b.Stamina, was);
            if (rule != OverLimit.Slow) return;
            // his walk costs nothing and gives nothing back, and is slower; a slope on his hands is a climb and costs more
            if (b && b.Hands && b.Stamina < was)
            {
                b.Stamina = Mathf.Max(0f, was - (was - b.Stamina) * Pack.Carry.climbTimes);
                if (b.Stamina <= 0f) b.Exhausted = true;
            }
            else if (b) b.Stamina = was;
            st.Target *= Pack.Carry.slowTimes;
        }
    }
}
