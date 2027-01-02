using UnityEngine;

namespace GE.Survival.Rig
{
    // Where the head light sits while he wears goggles (the Lead 2 Jan): on the forehead above the goggle band, tipped back with the brow.
    // Only the whole lamp's place under the head bone is changed, never a part of it; without goggles it is back at the place HeadLamp gave it.
    public sealed class LampSeat
    {
        readonly Transform gear; readonly Vector3 at0; readonly Quaternion turn0;
        /// <summary>The whole lamp, strap and all; null: he has none</summary>
        public Transform Gear => gear;
        public bool Up { get; private set; }

        /// <summary>This player's own lamp; null: he has none</summary>
        public LampSeat(HeadLamp lamp)
        {
            if (!lamp || !lamp.Lens || !lamp.Head) return;
            gear = lamp.Lens; while (gear.parent && gear.parent != lamp.Head) gear = gear.parent;
            at0 = gear.localPosition; turn0 = gear.localRotation;
        }

        public void Set(bool goggles)
        {
            if (!gear) return; Up = goggles; var s = BodyLookSettings.Live;
            var (at, turn) = goggles ? Place(turn0, gear.localScale, s.lampUpM, s.lampAheadM, s.lampTiltDeg) : (at0, turn0);
            gear.localPosition = at; gear.localRotation = turn;
        }

        /// <summary>The place under the bone: so far over the joint and ahead of it in his own axes, the front tipped up by so many degrees. `own` = his axes seen from the bone</summary>
        public static (Vector3 at, Quaternion turn) Place(Quaternion own, Vector3 perM, float up, float ahead, float tiltDeg)
            => (Vector3.Scale(own * new Vector3(0f, up, ahead), perM), own * Quaternion.Euler(-tiltDeg, 0f, 0f));
    }
}
