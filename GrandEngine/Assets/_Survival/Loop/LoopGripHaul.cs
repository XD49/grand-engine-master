using System.Reflection;
using GE.Survival.Dig2;
using UnityEngine;

namespace GE.Survival.Loop
{
    // HAUL-WEIGHT-1, his hand and the load. Only while the haul switch is on (LoopHaul.On); off, nothing here runs.
    //   A log he drags: its end comes up to where his arm can hold it, on the side the log lies; LoopGrip's arm then goes onto it.
    //   The sledge: the same hand, the same place; the rope ends in the fist.
    //   The axe (or the shovel) that is not in his hand lies against the back he is drawn with, whatever way he leans.
    public sealed partial class LoopGrip
    {
        [Tooltip("The hand that hauls: this share of the arm's length from the shoulder")] public float haulArm = 0.9f;
        [Tooltip("...this much toward the load for each metre down")] public float haulBack = 0.55f;
        [Tooltip("...and this much out from the body")] public float haulOut = 0.16f;
        [Tooltip("The shoulder's sway and bob are left out over this long, s (the load does not nod with his steps)")] public float haulCalmS = 0.3f;

        /// <summary>His fist to the rope's end in it, cm (-1: no rope)</summary>
        public float RopeHandCm { get; private set; } = -1f;
        /// <summary>The tool on his back: the middle of its handle to the line of his spine, cm (-1: not on his back)</summary>
        public float ToolBackCm { get; private set; } = -1f;

        LoopHaul haul;
        Transform shovelT;
        static FieldInfo fShovel;
        readonly Vector3[] calm = new Vector3[2];
        bool haveCalm;
        bool haulLeft;
        float ropeW;

        bool Weighing
        {
            get
            {
                if (!haul) haul = GetComponent<LoopHaul>();
                return haul && haul.On;
            }
        }
        bool Hauling => Weighing && (haul.Roped || (rig && rig.Dragged != null));

        float ArmLen(bool left)
        {
            var a = left ? uaL : uaR;
            var b = left ? laL : laR;
            var c = left ? hL : hR;
            var mid = left ? midL : midR;
            var idx = left ? idxL : idxR;
            return Vector3.Distance(a.position, b.position) + Vector3.Distance(b.position, c.position) + Vector3.Distance(c.position, Fist(b, c, mid, idx));
        }
        // the shoulders as he is drawn, from the body's place and turned with it, the steps smoothed out
        void Shoulders()
        {
            if (!uaL || !laL || !hL) return;
            float k = haveCalm ? 1f - Mathf.Exp(-Time.deltaTime / Mathf.Max(0.01f, haulCalmS)) : 1f;
            calm[0] = Vector3.Lerp(calm[0], body.InverseTransformPoint(uaR.position), k);
            calm[1] = Vector3.Lerp(calm[1], body.InverseTransformPoint(uaL.position), k);
            haveCalm = true;
        }
        /// <summary>Where his near hand holds a load that lies at `load`</summary>
        Vector3 HoldAt(Vector3 load)
        {
            float side = body.InverseTransformPoint(load).x;
            // the other hand only when the load is well over on that side
            if (side < -0.35f) haulLeft = true;
            if (side > 0.35f) haulLeft = false;
            var s = body.TransformPoint(calm[haulLeft ? 1 : 0]);
            var way = Flat(load - s);
            way = way.sqrMagnitude > 1e-4f ? way.normalized : -body.forward;
            var line = Vector3.down + way * haulBack + body.right * (haulLeft ? -haulOut : haulOut);
            return s + line.normalized * (ArmLen(haulLeft) * haulArm);
        }
        // asked by the wood rig each frame he drags: where the middle of the held end is to be
        Vector3? DragHold(GE.Survival.Fire.WoodPiece p, Vector3 far)
        {
            if (!On || !haveCalm || !uaL || !Weighing) return null;
            return HoldAt(far) - Vector3.up * (p.R * WoodLook);
        }

        void HaulLate()
        {
            RopeHandCm = -1f;
            ToolBackCm = -1f;
            if (!Weighing)
            {
                haveCalm = false;
                ropeW = 0f;
                if (rig && rig.DragHold != null) rig.DragHold = null;
                return;
            }
            Shoulders();
            if (rig && rig.DragHold == null) rig.DragHold = DragHold;
            Rope();
            OnHisBack();
        }

        void Rope()
        {
            bool roped = haul.Roped && uaL;
            ropeW = Mathf.MoveTowards(ropeW, roped ? 1f : 0f, Time.deltaTime / Mathf.Max(0.01f, settings.woodEaseS));
            if (!roped) return;
            var s = haul.TheSledge;
            var at = HoldAt(s.Front.position);
            var a = haulLeft ? uaL : uaR;
            var b = haulLeft ? laL : laR;
            var c = haulLeft ? hL : hR;
            var mid = haulLeft ? midL : midR;
            var idx = haulLeft ? idxL : idxR;
            var elbow = a.position + body.right * (haulLeft ? -0.35f : 0.35f) - body.up * 0.45f - body.forward * 0.15f;
            Reach(a, b, c, at - (Fist(b, c, mid, idx) - c.position), elbow, Mathf.SmoothStep(0f, 1f, ropeW));
            var fist = Fist(b, c, mid, idx);
            s.Rope.SetPosition(0, s.Front.position);
            s.Rope.SetPosition(1, fist);
            RopeHandCm = Vector3.Distance(s.Rope.GetPosition(1), fist) * 100f;
        }

        // flat against his back right of the rifle, the head up behind the right shoulder
        void BackPose(out Vector3 at, out Quaternion turn)
        {
            var mid = (uaR.position + uaL.position) * 0.5f;
            var up = (mid - spine.position).normalized;
            var right = Vector3.ProjectOnPlane(uaR.position - uaL.position, up).normalized;
            var fwd = Vector3.Cross(right, up);
            var head = mid + right * 0.13f + up * 0.06f - fwd * 0.19f;
            var butt = mid + right * 0.07f - up * 0.82f - fwd * 0.17f;
            var way = (head - butt).normalized;
            at = head - way * 0.9f;
            // the bit to the right, away from the rifle
            turn = Quaternion.LookRotation(way, -right);
        }
        void OnHisBack()
        {
            var dig = one.Dig;
            if (!dig || !dig.Ready || !uaL || !spine || handW > 0f) return;
            if (!shovelT)
            {
                if (fShovel == null) fShovel = typeof(Dig2Rig).GetField("shovel", BindingFlags.NonPublic | BindingFlags.Instance);
                shovelT = fShovel != null ? fShovel.GetValue(dig) as Transform : null;
            }
            bool axe = pick && pick.gameObject.activeSelf;
            var tool = axe ? pick : shovelT;
            if (!tool || !tool.gameObject.activeSelf) return;
            // the shovel in use stays in his hands
            if (!axe && !dig.OnBack && !Hauling) return;
            BackPose(out var at, out var turn);
            tool.SetPositionAndRotation(at, turn);
            ToolBackCm = DistToSeg(at + turn * Vector3.forward * 0.45f, spine.position, (uaR.position + uaL.position) * 0.5f) * 100f;
        }
    }
}
