using GE.Survival.Core;
using GE.Survival.Move;
using UnityEngine;

namespace GE.Survival.Vehicle
{
    // VEH-1: the towed sledge: the same body on runners with no engine, on a stiff bar that turns freely at the hitch. A STAND-IN: the game's own sledge (LoopHaul) has no solid body and cannot be towed yet.
    public sealed class VehicleTow
    {
        public VehicleBody Sled { get; private set; }
        public ConfigurableJoint Joint { get; private set; }
        public VehicleTracks Tracks { get; private set; }
        VehicleBody front;

        public static VehicleTow Make(VehicleBody front, GroundData ground, MoveRig rig, Transform parent, VehicleLook.Kit kit)
        {
            var t = new VehicleTow { front = front };
            var go = new GameObject("Towed sledge (stand-in)");
            go.transform.SetParent(parent, false);
            t.Sled = go.AddComponent<VehicleBody>();
            t.Sled.Ground = ground;
            t.Sled.Free = true;
            t.Sled.Parked = false;
            t.Sled.Set(front.S.Towed());
            t.Tracks = go.AddComponent<VehicleTracks>();
            t.Tracks.Rig = rig;
            t.Tracks.Who = 41;
            var look = go.AddComponent<VehicleLook>();
            look.Bar = front.S.hitchM;
            look.Build(t.Sled, kit);
            t.Behind();
            return t;
        }
        public Vector3 Eye => new Vector3(0f, 0.3f, Sled.S.lengthM * 0.5f + front.S.hitchM);
        /// <summary>Straight behind the vehicle, hitched, standing still</summary>
        public void Behind()
        {
            if (Joint) Object.DestroyImmediate(Joint);
            var at = front.transform.TransformPoint(front.HitchBack) - front.transform.forward * Eye.z;
            Sled.Put(at, front.transform.eulerAngles.y);
            // the bar must meet the hitch before it is locked, or the first step pulls hard
            var off = front.transform.TransformPoint(front.HitchBack) - Sled.transform.TransformPoint(Eye);
            Sled.transform.position += off;
            Sled.Rb.position = Sled.transform.position;
            Physics.SyncTransforms();
            Joint = Sled.gameObject.AddComponent<ConfigurableJoint>();
            Joint.autoConfigureConnectedAnchor = false;
            Joint.connectedBody = front.Rb;
            Joint.anchor = Eye;
            Joint.connectedAnchor = front.HitchBack;
            Joint.xMotion = Joint.yMotion = Joint.zMotion = ConfigurableJointMotion.Locked;
            Joint.enableCollision = true;
            Joint.projectionMode = JointProjectionMode.PositionAndRotation;
            Joint.projectionDistance = 0.1f;
            Joint.projectionAngle = 180f;
            Sled.Still();
            Tracks.Forget();
        }
        /// <summary>How far the bar's eye is from the hitch, m</summary>
        public float Gap => Vector3.Distance(front.Rb.position + front.Rb.rotation * front.HitchBack, Sled.Rb.position + Sled.Rb.rotation * Eye);
        public void Drop() { if (Sled) Object.Destroy(Sled.gameObject); }
    }
}
