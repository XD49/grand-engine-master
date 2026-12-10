using GE.Survival.Core;
using GE.Survival.Move;
using UnityEngine;

namespace GE.Survival.Anim
{
    // A stand-in, only until Core's walker slows in deep snow itself (Coder 4, survival/move4). In the ANIM-1 scene the walker
    // has no movement rules, so it walks almost full speed through thigh-deep snow and the plough plays at the cadence cap.
    // This gives it S0-MOVE's own snow speed: the speed share from MoveSettings.ground.snow at the loose depth (the deeper of
    // here and the next step, as MoveBody reads it) over the player's leg. Nothing typed here: every number is MoveSettings'.
    // The mover still decides the position; this only scales the speed it is asked for. AnimRig installs it only when the
    // walker has no rules of its own and AnimSettings.snow.dragStandIn is on.
    public sealed class SnowDragStandIn : IWalkRules
    {
        public MoveSettings Move;
        public IFirmGround Ground;
        public float Share { get; private set; } = 1f;   // read only: the speed share applied now
        public float Loose { get; private set; }         // read only: the loose depth it was read at, m

        // the speed share at this loose depth for the player (pure; tested)
        public static float ShareAt(MoveSettings m, float looseDepth)
        {
            if (!m) return 1f;
            float ratio = Mathf.Max(0f, looseDepth) / Mathf.Max(0.05f, m.player.leg);
            MoveRules.SnowCurve(m.ground.snow, ratio, out float speed, out _);
            return speed;
        }

        public void Step(Walker w, Vector3 wantDir, bool sprintAsked, float dt, ref WalkStep step)
        {
            if (!Move || Ground == null) { Share = 1f; return; }
            var p = w.transform.position; var g = Move.ground; var spec = Move.player;
            var dir = wantDir.sqrMagnitude > 0.01f ? wantDir.normalized : w.FlatVelocity.sqrMagnitude > 0.01f ? w.FlatVelocity.normalized : w.transform.forward;
            float lead = spec.radius * spec.trackShare + g.stepAhead;
            float here = Ground.LooseDepth(p.x, p.z), next = Ground.LooseDepth(p.x + dir.x * lead, p.z + dir.z * lead);
            Loose = Mathf.Max(here, next); Share = ShareAt(Move, Loose);
            // the walker already applied its own (knee-to-waist) snow slow: take that out, put S0-MOVE's in
            step.Target *= Share / Mathf.Max(0.01f, w.SpeedFactor);
            // pushing through snow is slow to get going (S0-MOVE's deep-snow acceleration) once running is no longer possible
            if (Loose / Mathf.Max(0.05f, spec.leg) >= g.runMaxRatio * 0.5f) step.Rate = Mathf.Min(step.Rate, w.Settings.walkSpeed / Mathf.Max(0.05f, g.deepAccelTime));
            if (Loose / Mathf.Max(0.05f, spec.leg) >= g.runMaxRatio && step.Sprinting)
            {   // too deep to run (S0-MOVE's run limit): a walk, whatever was asked
                step.Target *= w.Settings.walkSpeed / Mathf.Max(0.05f, w.Settings.sprintSpeed); step.Sprinting = false;
            }
        }
    }
}
