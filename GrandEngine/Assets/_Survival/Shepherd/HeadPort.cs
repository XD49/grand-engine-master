using UnityEngine;

namespace GE.Survival.Shepherd
{
    // THE SMALL WEAK PLACE ON ITS HEAD (the director 2 Jan: "I think it is small.. lets put it like that first and i will judge in game"): a round port on the nose of the bare head, shepherd.head_weak_m across, looking ahead and 10 degrees down.
    // It is a flat hole that looks one way, not a ball: a round counts only if its line goes in through the hole from before it. So what he can hit is just what he can see: from the side a thin slice, from behind nothing.
    // The rest of the bare head is body. Under the cowl nothing of it can be hit (HitSide and EnemyLife say that)
    public static class HeadPort
    {
        const float LeastFacing = 0.1f; // the line comes in at least 6 degrees over its rim
        /// <summary>A round flew from there and met the head at point: did its line go in through the port? centre, looks: the port's middle and the way it looks, in the world; across: m</summary>
        public static bool Meets(Vector3 from, Vector3 point, Vector3 centre, Vector3 looks, float across)
        {
            var d = point - from; float m = d.magnitude; if (across <= 0f || m < 1e-4f) return false; d /= m; float into = -Vector3.Dot(d, looks); if (into < LeastFacing) return false;
            float along = Vector3.Dot(from - centre, looks) / into; if (along < 0f) return false; return (from + d * along - centre).magnitude <= across * 0.5f;
        }
    }
}
