using GE.Survival.AnimMix;
using GE.Survival.Core;
using GE.Survival.Move;
using UnityEngine;

namespace GE.Survival.Vehicle
{
    /// <summary>What the one player body gives a vehicle (Coder 5, ONE-1). The host takes whatever stands behind this.</summary>
    public interface IRideBody
    {
        bool Riding { get; }
        /// <summary>He sits in `seat` in this pose and follows it; walking, climbing, the gun and the pack keys are off</summary>
        void Ride(Transform seat, string pose);
        /// <summary>He stands at `place`, facing `yaw`, and has his keys back</summary>
        void EndRide(Vector3 place, float yaw);
    }

    // VEH-1: a STAND-IN for that, on the present body: he is carried by the seat, crouched (the sitting poses come with ONE-1).
    [DefaultExecutionOrder(-40)]
    public sealed class VehicleStandInRider : MonoBehaviour, IRideBody
    {
        public Walker Player;
        public WalkerInput Input;
        public MixBody Mix;
        public bool Riding => seat;
        Transform seat;
        MoveAct act;
        System.Func<float, float, float> ground;
        bool faceAim;

        public void Ride(Transform at, string pose)
        {
            seat = at;
            Input.enabled = false;
            Player.Move = Vector2.zero;
            Player.Sprint = false;
            Player.SprintShare = 0f;
            Player.Held = true;
            Player.Controller.enabled = false;
            act = Player.GetComponent<MoveAct>();
            if (act) act.enabled = false;
            if (Mix)
            {
                ground = Mix.Ground;
                faceAim = Mix.FaceAim;
                Mix.FaceAim = false;
                Mix.Aiming = false;
                Mix.Ground = (x, z) => seat ? seat.position.y : 0f;
                Mix.Study("CrouchIdle"); // held till he is out: left alone he stands, through a roof, or hangs in the fall pose if he got in off the ground
            }
            Follow();
        }
        public void EndRide(Vector3 place, float yaw)
        {
            Straighten();
            seat = null;
            if (Mix)
            {
                Mix.Ground = ground;
                Mix.EndStudy();
                Mix.FaceAim = faceAim;
            }
            Player.Held = false;
            if (act) act.enabled = true;
            Player.Teleport(place, yaw); // it turns his controller on again
            Input.enabled = true;
        }
        void Follow()
        {
            float yaw = seat.eulerAngles.y;
            Player.transform.SetPositionAndRotation(seat.position, Quaternion.Euler(0f, yaw, 0f));
            Player.Yaw = yaw;
        }
        void Update()
        {
            Straighten();
            if (seat) Follow();
        }

        // MixBody stands him upright in every frame. Upright in a vehicle that leans or rolls over, his head comes out through the roof: so the finished pose is
        // turned about the seat, and turned back before MixBody's next step
        Vector3 wasAt;
        Quaternion wasTurned;
        bool leaned;
        public void Lean()
        {
            if (!seat || !Mix || leaned) return;
            var t = Mix.transform;
            wasAt = t.localPosition;
            wasTurned = t.localRotation;
            leaned = true;
            var q = seat.rotation * Quaternion.Inverse(Quaternion.Euler(0f, seat.eulerAngles.y, 0f));
            // on the seat exactly: MixBody eases his height, and in a fall that left him up to 17 cm behind it, through the roof
            t.SetPositionAndRotation(seat.position + q * (Vector3.up * Mix.Lift), q * t.rotation);
        }
        void Straighten()
        {
            if (!leaned) return;
            leaned = false;
            if (Mix) { Mix.transform.localPosition = wasAt; Mix.transform.localRotation = wasTurned; }
        }
    }

    // the last thing in the frame, after MixBody has posed him
    [DefaultExecutionOrder(900)]
    public sealed class VehicleRiderLean : MonoBehaviour
    {
        public VehicleStandInRider Rider;
        public System.Action Then;
        void LateUpdate()
        {
            if (Rider) Rider.Lean();
            Then?.Invoke();
        }
    }
}
