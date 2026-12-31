using UnityEngine;

namespace GE.Survival.Core
{
    // SWARM-1 (Lead 12-19): anything a weapon can hurt. The gun (Coder 2) finds it on the collider it hit (GetComponentInParent<IHit>())
    // and calls Hit; weakPoint = the shot landed on the glowing eye (the hit collider is the eye's). The enemy answers with something seen + heard.
    public interface IHit
    {
        void Hit(float dmg, Vector3 point, bool weakPoint);
        /// <summary>HARM-1 (home 30 Dec): the same hit naming its kind (a column of Tables/materials.csv: "bullet", "blast"); a target that knows its material takes its share (harm.materials). A target without one, or no kind: the hit as above</summary>
        void Hit(float dmg, Vector3 point, bool weakPoint, string kind) => Hit(dmg, point, weakPoint);
    }
}
