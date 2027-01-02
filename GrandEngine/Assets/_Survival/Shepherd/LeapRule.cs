using System;
using UnityEngine;

namespace GE.Survival.Shepherd
{
    /// <summary>The leap's numbers: the leap.* rows</summary>
    public sealed class LeapNumbers
    {
        public static readonly LeapNumbers Now = new LeapNumbers();
        public float farM = 3.5f, airS = 0.45f, upM = 0.3f, rollWindowS = 0.2f, rollS = 0.55f, speedKept = 0.7f, standS = 0.5f, lieLeastS = 0f, snowLeast = 0.35f;
    }

    // SPACE IN FIGHT MODE (the director 3 Jan 2027: "space bar always leap.. plus directional input from the player.. leaping leave the player lie on the floor ..
    // the player will lie there untill player input movement then the character will standup and start running again", "if we time it right at the momemy right before
    // landing.. we will trigger a dodge roll instead.. and we roll up to walk position with less speed lose and keeping momentum").
    // The times only: no key, no body, no clock of its own. One for each player.
    public sealed class LeapRule
    {
        public enum Phase { None, Leap, Lie, Stand, Roll }
        public Phase Now { get; private set; }
        /// <summary>s in this phase</summary>
        public float T { get; private set; }
        /// <summary>s since he pressed it: how long the whole move has run</summary>
        public float Age { get; private set; }
        /// <summary>The second press came inside the window: he will roll</summary>
        public bool WillRoll { get; private set; }
        /// <summary>A second press that came too early, s before the landing it was for (the gate's and the room's read-out)</summary>
        public float EarlyBy { get; private set; }
        public bool On => Now != Phase.None;
        /// <summary>He lies or stands up: hurt as normal, no gun</summary>
        public bool Down => Now == Phase.Lie || Now == Phase.Stand;
        readonly LeapNumbers n;
        public LeapRule(LeapNumbers numbers = null) { n = numbers ?? LeapNumbers.Now; }

        public bool Begin() { if (On) return false; To(Phase.Leap); Age = 0f; WillRoll = false; EarlyBy = 0f; return true; }
        public void Stop() { Now = Phase.None; T = 0f; }
        void To(Phase p) { Now = p; T = 0f; }

        /// <summary>One frame. again: Space pressed in it. moves: a move key is held. ground: he stands on something. True: the phase changed</summary>
        public bool Step(float dt, bool again, bool moves, bool ground)
        {
            if (!On) return false; T += dt; Age += dt;
            switch (Now)
            {
                case Phase.Leap:
                    // on a slope down he lands later than planned: the window stays open till he does
                    if (again && !WillRoll) { float left = n.airS - (T - dt); if (left <= n.rollWindowS + 1e-4f) WillRoll = true; else EarlyBy = left; }
                    // not before most of it is flown: in the first frames he still touches the ground he leaves. Over a drop: at last after twice the time
                    if ((ground && T >= n.airS * 0.8f && T >= n.airS - 0.05f) || T >= n.airS * 2f + 0.5f) { To(WillRoll ? Phase.Roll : Phase.Lie); return true; }
                    return false;
                case Phase.Lie: if (moves && T >= n.lieLeastS) { To(Phase.Stand); return true; } return false;
                case Phase.Stand: if (T >= n.standS) { Stop(); return true; } return false;
                default: if (T >= n.rollS) { Stop(); return true; } return false;
            }
        }
        /// <summary>m/s over the ground now. fullMs: the leap's own speed</summary>
        public float Speed(float fullMs)
        {
            if (Now == Phase.Leap) return T < n.airS ? fullMs : fullMs * Mathf.Max(0f, 1f - (T - n.airS) * 2f);
            if (Now == Phase.Roll) return fullMs * Mathf.Lerp(1f, n.speedKept, Mathf.Clamp01(T / Mathf.Max(0.05f, n.rollS)));
            if (Now == Phase.Lie) return fullMs * 0.35f * Mathf.Max(0f, 1f - T / 0.12f); // he slides to a stop on his belly
            return 0f;
        }
        /// <summary>The way he goes: the keys he holds; with none held, back from where he looks</summary>
        public static Vector3 Way(Vector2 keys, float lookYaw) { var k = keys.sqrMagnitude > 0.01f ? keys.normalized : new Vector2(0f, -1f); float a = lookYaw * Mathf.Deg2Rad, s = Mathf.Sin(a), c = Mathf.Cos(a); return new Vector3(k.x * c + k.y * s, 0f, k.y * c - k.x * s); }
    }
}
