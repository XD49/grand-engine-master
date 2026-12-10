using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.FireScene
{
    // ENV-ALL: the fire scene's share of the world at a walker: fire hurt (standing in a flame or a lit spill), for every body on
    // the fire scene's ground, by the same rule as the player's (FireRig.HurtAt). Fire heat reaches every walker already through
    // the snow rig's heat (FireRig.HeatAtChest is its ExtraHeat).
    public sealed class FireEnv : IEnvSource
    {
        readonly FireRig rig;
        public FireEnv(FireRig r) { rig = r; }
        public void Read(Walker w, Vector3 feet, ref EnvReading e)
        {
            if (!rig || !rig.Ready || !ReferenceEquals(w.Ground, rig.One.Valley.Ground)) return;
            e.HurtPerS += rig.HurtAt(new Vector2(feet.x, feet.z));
        }
    }
}
