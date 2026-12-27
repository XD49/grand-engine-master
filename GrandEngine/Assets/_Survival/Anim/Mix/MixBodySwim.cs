using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.AnimMix
{
    // WATER-1 step B: the two swim clips Coder 5 brought (SWIM-CLIPS-1): treading water and swimming on, one state with a blend between them. The clips
    // stand in place and the walker moves him; here only the pose, the lift that goes with it (his hips lie 0.3 m lower in the second clip) and the way he
    // faces. Every number is in WaterSettings ("The swim clips"). There is no clip yet for wading, walking in, going under or climbing out.
    public sealed partial class MixBody
    {
        public const string SwimState = "Swim", SwimParam = "SwimGo", SwimTreadClip = "swim tread", SwimForwardClip = "swim forward";
        static readonly int pSwim = Animator.StringToHash(SwimParam);
        int swimHas = -1; float swimYaw;
        /// <summary>How much of him is in the swim pose now (0 to 1), and how far it is from treading (0) to swimming on (1)</summary>
        public float SwimW { get; private set; } public float SwimGo { get; private set; }
        /// <summary>The lift of the drawn body over the walker's feet, m</summary>
        public float SwimUp { get; private set; }
        bool Swims => swimHas > 0 && Walker.Swimming && !Dead && climb == null && !exiting && !rolling && WaterSettings.Live.swimClips;

        void SwimTick(float dt)
        {
            if (swimHas < 0)
            {
                swimHas = 0; bool param = false; foreach (var p in Anim.parameters) if (p.nameHash == pSwim) param = true;
                if (param && Anim.HasState(0, Animator.StringToHash("Base Layer." + SwimState))) swimHas = 1;
            }
            if (swimHas == 0) return;
            var ws = WaterSettings.Live; bool on = Swims; var own = Walker.FlatVelocity; own.y = 0f; float sp = own.magnitude; /* his own stroke, not the current: drifting he treads water */
            if (on && SwimW <= 0f) { swimYaw = BodyYaw; SwimGo = 0f; }
            if (on) landUntil = -1f;
            SwimW = Mathf.MoveTowards(SwimW, on ? 1f : 0f, dt / Mathf.Max(0.02f, ws.swimFadeS));
            SwimGo = Mathf.MoveTowards(SwimGo, on ? Mathf.Clamp01(sp / Mathf.Max(0.05f, ws.swimMs * 0.6f)) : SwimGo, dt / Mathf.Max(0.02f, ws.swimBlendS));
            if (on && sp > 0.1f) swimYaw = Mathf.Atan2(own.x, own.z) * Mathf.Rad2Deg;
            float go = Mathf.SmoothStep(0f, 1f, SwimGo); Anim.SetFloat(pSwim, go); SwimUp = Mathf.Lerp(ws.swimTreadUp, ws.swimForwardUp, go) * Mathf.SmoothStep(0f, 1f, SwimW);
        }
    }
}
