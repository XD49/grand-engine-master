using GE.Survival.Loop;
using GE.Survival.One;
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
            // gear.heater_2: a hot thing's time left on its place, and the heater's clock beside the open pack
            HudBatteries.Heat = o => HotCarry.Two && o is HotThing t ? HotClock.Share(t, Air) : -1f;
            HudBatteries.HeaterId = Heater.ThingId;
            HudBatteries.HeaterRing = () => HotCarry.Two && Heater.I && Heater.I.Worn ? HotCarry.HeaterRing(Air) : -1f;
        }

        static OneRig one;
        static float Air
        {
            get
            {
                if (!one) one = Object.FindAnyObjectByType<OneRig>();
                return one && one.Snow ? one.Snow.AirC : HotClock.RowAirC;
            }
        }
    }
}
