using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.AnimMix
{
    // STEP-OVER-1 (the director, 12-28: "just have it as slow walk. and anything steeper need climbing gear"): he walks, slowed, up to one angle on every
    // surface (the sheet's climb.from_deg); over it only the gear climbs. The slowing: on the land by the move rules, on a solid (a drift by the hull, a stair) here.
    public sealed partial class FreeClimber
    {
        // where the walk used to end
        const float SteepFrom = 42f;
        /// <summary>The climb begins above 42 deg: he walks everything under it, and over it bare hands hold nothing (climbing needs the gear)</summary>
        public bool WalksSlopes => S && S.slope && SlopeFrom > SteepFrom;
        /// <summary>He is on his feet on a solid steeper than 42 deg this frame, slowed</summary>
        public bool SteepWalk { get; private set; }
        readonly object steepKey = new object();
        // the ground under him as a whole: a steep patch smaller than this is walked over
        const float SteepPatchM = 0.4f;
        bool patchHeld;

        /// <summary>Each frame: by this climb, or by the player's rig while his full arms turn the climb off</summary>
        public void SteepWalkStep()
        {
            bool on = false;
            float deg = 0f;
            if (WalksSlopes && bound && Now == Mode.Off && !taking && Player.Grounded && !Mix.Climbing && LedgeFind.Ray(Q, Player.transform.position + Vector3.up * 0.6f, Vector3.down, 1.1f, out var h) && !LedgeFind.IsTerrain(h.collider))
            {
                deg = Deg(h.normal);
                on = deg > SteepFrom && deg < 89f;
            }
            PatchStep(on);
            if (on)
            {
                // full at 42, steepWalk of his walk at the climb's angle; the run comes down to the same
                var spec = Body ? Body.Spec : null;
                float run = spec != null && Body.Sprinting ? spec.walkSpeed / Mathf.Max(0.1f, spec.sprintSpeed) : 1f;
                Player.SetSpeedShare(steepKey, Mathf.Lerp(1f, S.steepWalk * run, Mathf.InverseLerp(SteepFrom, SlopeFrom, deg)));
            }
            else if (SteepWalk) Player.SetSpeedShare(steepKey, 1f);
            SteepWalk = on;
        }
        // a drift's crest has facets steeper than the number: he slid back off a hand's breadth of them for seconds. What holds him is the slope over a step, not one facet
        void PatchStep(bool on)
        {
            if (Now != Mode.Off || taking) { patchHeld = false; return; }
            bool ask = WalksSlopes && bound && Player.Grounded && !Mix.Climbing && (on || patchHeld || Climber.SteepSliding);
            bool walk = ask && MeanSlope(SteepPatchM) <= SlopeFrom;
            if (walk == patchHeld) return;
            patchHeld = walk;
            SteepSlide(!walk);
        }
        /// <summary>The slope of the ground round him as one plane, deg; 90 where any side of it has no ground near his feet (an edge)</summary>
        public float MeanSlope(float r)
        {
            var p = Player.transform.position;
            float gx = 0f, gz = 0f;
            for (int i = 0; i < 8; i++)
            {
                float a = i * Mathf.PI / 4f;
                var o = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                if (!LedgeFind.Ray(Q, p + o * r + Vector3.up * 1f, Vector3.down, 2f, out var h)) return 90f;
                gx += h.point.y * o.x;
                gz += h.point.y * o.z;
            }
            // least squares over a circle: the sum of height x direction, over 4 r
            return Mathf.Atan(new Vector2(gx, gz).magnitude / (4f * r)) * Mathf.Rad2Deg;
        }
        void SteepWalkEnd()
        {
            if (patchHeld && Climber) SteepSlide(true);
            patchHeld = false;
            if (SteepWalk && Climber && Player) Player.SetSpeedShare(steepKey, 1f);
            SteepWalk = false;
        }
    }
}
