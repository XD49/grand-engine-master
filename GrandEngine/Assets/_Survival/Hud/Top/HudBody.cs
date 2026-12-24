using UnityEngine;

namespace GE.Survival.Hud
{
    // UI-TOP-BUILD-1: which states his body is in, from what the world says about it. One rule for every scene; the lines are in HudTopLook.
    // Each has two lines, so a sign never flickers. A value not given is no state.
    public sealed class HudBody
    {
        public const float None = HudState.None;
        /// <summary>0 dry to 1 soaked</summary>
        public float Wet = None;
        /// <summary>Degrees the fires add</summary>
        public float HeatC = None;
        /// <summary>How much of the wind is blocked, 0 to 1</summary>
        public float Blocked = None;
        /// <summary>0 to 1</summary>
        public float Warmth = None;
        /// <summary>A fire hurts him now</summary>
        public bool Burns;
        public bool TooHeavy;

        bool wet, heated, sheltered, frost;
        float burnT;

        static bool Held(bool on, float now, float from, float to) => on ? now > to : now >= from;

        /// <summary>Once a frame, after the values are written; it forgets them</summary>
        public void Tell(HudState s, HudTopLook look, float dt)
        {
            wet = Held(wet, Wet, look.wetOn, look.wetOff);
            heated = Held(heated, HeatC, look.heatedOnC, look.heatedOffC);
            sheltered = Held(sheltered, Blocked, look.shelteredOn, look.shelteredOff);
            frost = Warmth >= 0f && (frost ? Warmth < look.frostbiteOff : Warmth <= 0f);
            burnT = Burns ? look.burningHoldS : burnT - dt;
            if (Burns || burnT > 0f) s.Sign(HudSigns.Burning);
            if (frost) s.Sign(HudSigns.Frostbite);
            if (wet) s.Sign(HudSigns.Wet);
            if (TooHeavy) s.Sign(HudSigns.TooHeavy);
            if (heated) s.Sign(HudSigns.Heated);
            if (sheltered) s.Sign(HudSigns.Sheltered);
            Wet = HeatC = Blocked = Warmth = None;
            Burns = TooHeavy = false;
        }
    }
}
