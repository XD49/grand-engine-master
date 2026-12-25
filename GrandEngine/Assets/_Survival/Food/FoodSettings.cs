using System;
using UnityEngine;

namespace GE.Survival.Food
{
    /// <summary>One food: what it gives hot and cold (SYS-FOOD-2, the table)</summary>
    [Serializable]
    public sealed class FoodKind
    {
        public string id, name;
        [Tooltip("Hot: feels this much warmer, degrees")] public float hotC;
        [Tooltip("Hot: stamina a second")] public float hotStamina;
        [Tooltip("Hot: lasts, s from the eating")] public float hotS;
        [Tooltip("Cold: stamina a second")] public float coldStamina;
        [Tooltip("Cold: lasts, s from the eating")] public float coldS;
    }

    // FOOD-1 (the director, 12-23): food and healing, every number from SYS-FOOD-2. Nothing here is play-tested
    [Serializable]
    public sealed class FoodSettings
    {
        public FoodKind[] foods =
        {
            new FoodKind { id = "tin", name = "tin", hotC = 4f, hotStamina = 2f, hotS = 90f, coldStamina = 1f, coldS = 45f },
            new FoodKind { id = "bar", name = "ration bar", hotC = 2f, hotStamina = 1.5f, hotS = 90f, coldStamina = 1.5f, coldS = 75f },
            new FoodKind { id = "officer", name = "officer's ration", hotC = 4f, hotStamina = 2f, hotS = 240f, coldStamina = 1f, coldS = 120f },
        };
        [Tooltip("Health a second while fed")] public float fedHealth = 0.4f;
        [Tooltip("Eating takes, s, standing still")] public float eatS = 3f;
        [Tooltip("Heating at a burning fire takes, s")] public float heatS = 20f;

        [Tooltip("Health a second for each degree he feels above 0")] public float warmPerDeg = 0.04f;
        [Tooltip("... at most this much a second")] public float warmMax = 1f;
        [Tooltip("... only from this much of his warmth, 0 to 1")] public float warmFrom = 0.5f;
        [Tooltip("After any hurt, fire and food heal nothing for this long, s (the injector does not wait)")] public float hurtWaitS = 5f;

        [Tooltip("One injector gives this much health")] public float injHealth = 50f;
        [Tooltip("... over this long, s")] public float injOverS = 2.5f;
        [Tooltip("Using it takes, s: he may walk, not fire, run or climb")] public float injUseS = 1f;
        [Tooltip("Before the next one, s")] public float injWaitS = 15f;
        [Tooltip("He carries at most")] public float injCarry = 2f;
    }
}
