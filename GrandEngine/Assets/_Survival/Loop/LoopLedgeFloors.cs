using GE.Survival.AnimMix;
using GE.Survival.Loop.Grid;
using UnityEngine;

namespace GE.Survival.Loop
{
    // climb.ledge_on_built: the climb cannot see the builder's floors by their class (they are no wall cells).
    // This tells it which colliders are one. A floor that falls has its collider off: what he can touch is standing.
    static class LoopLedgeFloors
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Tell() => LedgeOnBuilt.Floor = c => c.GetComponentInParent<GridFloor>();
    }
}
