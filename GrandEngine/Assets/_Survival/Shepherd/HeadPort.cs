using UnityEngine;

namespace GE.Survival.Shepherd
{
    // THE SMALL WEAK PLACE ON ITS HEAD (the director 2 Jan: "I think it is small.. lets put it like that first and i will judge in game"): a ball in the glass canister with its brain, shepherd.head_weak_m across.
    // A round counts if it met the canister and its line goes on through the ball. So what he can hit is just what he can see of it: whatever stands before the glass takes the round first.
    // The rest of the bare head is body, with the cowl on or off. Under the cowl the ball cannot be hit (PatrolSquad.HitShepherd says that)
    public static class HeadPort
    {
        /// <summary>A round flew from there and met the canister at point: does its line go through the ball there or further on? across: m</summary>
        public static bool Meets(Vector3 from, Vector3 point, Vector3 centre, float across)
        {
            var d = point - from; float m = d.magnitude, r = across * 0.5f; if (across <= 0f || m < 1e-4f) return false; d /= m; float along = Vector3.Dot(centre - from, d);
            return along > 0f && along + r >= m && (from + d * along - centre).magnitude <= r;
        }
    }
}
