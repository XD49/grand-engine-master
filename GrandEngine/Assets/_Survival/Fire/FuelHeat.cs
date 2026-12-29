using System;
using UnityEngine;

namespace GE.Survival.Fire
{
    // CHARCOAL-1 (the director 30 Dec): how many times the heat of the same weight of wood a kind gives. Null: every kind 1.
    // The fire asks it at one line in WoodFire.Step. Static, so a forecast's copy of the fire counts the same.
    public static class FuelHeat
    {
        public static Func<string, float> Of;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => Of = null;
    }
}
