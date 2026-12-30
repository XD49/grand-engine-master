using GE.Survival.Rig;
using UnityEngine;

namespace GE.Survival.Hud
{
    // BATTERY-BAR-1: the devices with a battery he can wear, told to the HUD. The next one is one more line.
    static class WornDevices
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Tell()
        {
            HudBatteries.Wears(HeadLamp.ThingId, () => HeadLamp.I && HeadLamp.I.Worn ? HeadLamp.I.Power : null);
        }
    }
}
