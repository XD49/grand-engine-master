using System;
using UnityEngine;

namespace GE.Survival.Fire
{
    // CHARCOAL-1 (the director 30 Dec): how many times the heat of the same weight of wood a kind gives. Null: every kind 1.
    // The fire asks it at one line in WoodFire.Step. Static, so a forecast's copy of the fire counts the same.
    public static class FuelHeat
    {
        public static Func<string, float> Of;
        // how many times its own thickness the fire counts a kind as while it burns: thicker burns slower. Not its size, its weight, nor how it catches. Null: every kind 1.
        public static Func<string, float> Thick;
        public static float HeatOf(string kind) => Of == null ? 1f : Of(kind);
        public static float ThickOf(string kind) => Thick == null ? 1f : Thick(kind);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            Of = null;
            Thick = null;
        }
    }
}
