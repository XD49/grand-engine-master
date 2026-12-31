using GE.Survival.Fire;
using GE.Survival.Core;
using GE.Survival.Hold;
using UnityEngine;

namespace GE.Survival.FireScene
{
    // HANDS-2 (Lead 12-13, the director: a whole felled pole was carried "like a stick"): a piece longer than
    // ArmfulSettings.dragFromLenM (2.5 m) or heavier than handsMaxKg is dragged by its near end, never carried. While dragged:
    // the walk is slowed by the hold bench's drag rule (HoldRules.DragPullN / DragShare: the weight left on the ground x friction
    // + loose snow ploughed, plus the slope; share = 1 / (1 + pull / dragHalfN)), and the end on the ground presses a groove into
    // the fine snow layer. The pole trails behind the hand (Drag: towed), so a turn swings it round late.
    public sealed partial class WoodFireRig
    {
        public bool DragOnly(WoodPiece p) => p != null && (ArmfulSettings.KgOf(p) > handsMaxKg || p.Len > ArmfulSettings.Live.dragFromLenM);
        public float DragPullNow { get; private set; }
        public float DragShareNow { get; private set; } = 1f;
        [System.NonSerialized] public int GrooveCalls, GroovePresses; [System.NonSerialized] public string GrooveWhy = "-"; [System.NonSerialized] public Vector3 GrooveAt; [System.NonSerialized] public float GrooveDeepest;
        GE.Survival.Move.MoveBody dragWalk; SnowPrints dragPrints; ColdMannequin dragFeet; Vector3 lastGroove; bool grooveSet;
        // SNOW-MARK (director 12-17, guesses): groove depth = base + per (kg per metre of length), capped
        [System.NonSerialized] public float GrooveBaseM = 0.01f, GroovePerKgM = 0.004f, GrooveMaxM = 0.12f;

        void DragFeel()
        {
            var w = one.Valley.Player;
            if (Dragged == null || Hold == null) { DragPullNow = 0f; DragShareNow = 1f; w.SetSpeedShare(this, 1f); grooveSet = false; return; }
            var p = Dragged; var far = dragByA ? p.B : p.A;
            float kg = ArmfulSettings.KgOf(p), groundKg = kg * (1f - dragLoad); // ONE-WEIGHT-1: on, as drawn
            float loose = bound != null ? bound.LooseDepth(far.x, far.z) : 0f, sin = 0f;
            var dir = w.FlatVelocity; dir.y = 0f;
            if (dir.sqrMagnitude > 0.01f && bound != null)
            {
                dir.Normalize(); float ah = bound.SurfaceHeight(far.x + dir.x * 0.5f, far.z + dir.z * 0.5f) - bound.SurfaceHeight(far.x - dir.x * 0.5f, far.z - dir.z * 0.5f);
                sin = ah / Mathf.Sqrt(1f + ah * ah);
            }
            DragPullNow = HoldRules.DragPullN(Hold.Hold, groundKg, loose, sin); DragShareNow = OneRule ? 1f : HoldRules.DragShare(Hold.Hold, DragPullNow);
            // PLAY-FIX-4 (haul.loss_share): the pull's loss, taken down once here; the weight his arms hold is a load of the walk, taken down once there (MoveBody)
            if (!dragWalk) dragWalk = w.GetComponent<GE.Survival.Move.MoveBody>();
            if (dragWalk && dragWalk.Settings) DragShareNow = GE.Survival.Move.MoveRules.Less(DragShareNow, dragWalk.Settings.windLoad.lossShare);
            w.SetSpeedShare(this, DragShareNow);
            Groove(p, far);
        }

        // the end on the ground ploughs a groove as wide as the wood, a few cm deep (never deeper than the loose snow there)
        void Groove(WoodPiece p, Vector3 far)
        {
            GrooveCalls++; GrooveWhy = "no prints layer or under 5 cm moved";
            if (!dragPrints) dragPrints = one.Move && one.Move.Prints ? one.Move.Prints : one.HostObject.GetComponent<SnowPrints>(); if (!dragPrints || dragPrints.Data == null) return;
            var grip = dragByA ? p.A : p.B; var along = far - grip; along.y = 0f; if (along.sqrMagnitude < 1e-4f) return; along.Normalize();
            if (grooveSet && (far - lastGroove).sqrMagnitude < 0.0025f) return;
            lastGroove = far; grooveSet = true;
            float r = VisR(p), seg = Mathf.Min(1f, p.Len * 0.3f); var c = far - along * (seg * 0.5f);
            // the loose snow as the feet read it (the fine layer's top over the sole), else the ground's own loose depth
            if (!dragFeet) dragFeet = FindAnyObjectByType<ColdMannequin>();
            float top = dragPrints.UntouchedTop(c.x, c.z);
            float loose = dragFeet && dragFeet.Rig && dragFeet.Rig.Body ? Mathf.Max(0f, top - dragFeet.Rig.Body.SoleY(c.x, c.z)) : bound != null ? bound.LooseDepth(c.x, c.z) : 0.08f;
            // SNOW-MARK (director 12-17): the groove's depth by the stem's kg per metre (18 kg x 5 m thin tree about 2.5 cm, rounds and big
            // stems deeper), never deeper than the loose snow (the crust and firm ground under it stay)
            float kgm = ArmfulSettings.KgOf(p) / Mathf.Max(0.3f, p.Len); // ONE-WEIGHT-1: on, as drawn
            float depth = Mathf.Min(Mathf.Clamp(GrooveBaseM + GroovePerKgM * kgm, 0.01f, GrooveMaxM), loose);
            GrooveWhy = $"loose {loose * 100f:0.0} cm, depth {depth * 100f:0.0} cm, top {top:0.00}, feet {(dragFeet ? "yes" : "no")}";
            if (depth <= 0.005f) return;
            if (dragPrints.PressBox(c, along, seg * 0.5f, Mathf.Max(0.05f, r), top - depth) > 0) { GroovePresses++; GrooveAt = c; GrooveDeepest = Mathf.Max(GrooveDeepest, depth); }
        }
    }
}
