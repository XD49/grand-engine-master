using UnityEngine;

namespace GE.Survival.Core
{
    // A drawn piece of loose snow that gives way: a lump on a body, a churned patch. It has no collider on purpose: his feet go on through the snow
    // to the firm ground as they do beside it. Whoever checks that drawn snow is solid passes over what carries this; a drift or bank he should
    // stand on or be stopped by never carries it. Marks only: it does nothing in the game.
    public sealed class SoftSnow : MonoBehaviour { }
}
