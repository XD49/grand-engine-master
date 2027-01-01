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
        /// <summary>ITEM-BASE-1 (co-op): the same hit naming who did it: the player's number (Players) and the store's number of the weapon (0: it has none).
        /// A target that does not ask takes the hit as above</summary>
        void Hit(float dmg, Vector3 point, bool weakPoint, string kind, int player, ulong weapon = 0) => Hit(dmg, point, weakPoint, kind);
        /// <summary>True: this target works out itself what a weak point is worth (a machine's core, by its material), so the gun does not double the hit</summary>
        bool OwnSums => false;
    }
}
