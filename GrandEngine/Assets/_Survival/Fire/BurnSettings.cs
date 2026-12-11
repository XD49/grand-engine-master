using System;
using UnityEngine;

namespace GE.Survival.Fire
{
    // S0-FIRE: every number of the fire rules, in one place. Units: kW, kg, m, s (game seconds), deg C.
    // A campfire is about 10-15 kW (2-3 kg of wood an hour). "Heat" below is the one heat-field number: deg C felt at 1 m,
    // the same unit as the Snow scene's FireSettings.heatAt1m, so the fire can feed the cold's "feels like" directly.
    [Serializable]
    public sealed class BurnSettings
    {
        [Header("Size (by the fire's output, kW)")]
        [Tooltip("Under this, with no live coals, the fire is dead")] public float deadKw = 0.15f;
        [Tooltip("Ember below this, small above")] public float smallKw = 2.5f;
        [Tooltip("Small below this, steady above")] public float steadyKw = 8f;
        [Tooltip("Steady below this, big above")] public float bigKw = 22f;
        [Tooltip("The output follows the burning with this lag, s (on the burn clock: game s = lagS / clock)")] public float lagS = 15f;
        [Tooltip("Longest inner step, s (big dt is cut into these)")] public float maxStepS = 1f;

        [Header("Burn clock (director 12-11: wood burns on the day clock)")]
        [Tooltip("Wood and coal MASS burns this many times faster than game seconds; the heat out (kW) at a given fire is unchanged. 0 = from the day clock: 24 h / the game day's length (x48 for the 30 min day)")] [Min(0f)] public float burnClock = 0f;
        [NonSerialized] public float DayS = 86400f; // the game day's length in game seconds, set by the world (FireRig) from the day clock; 86400 = no day clock = x1
        public float Clock => burnClock > 0f ? burnClock : 86400f / Mathf.Max(1f, DayS);

        [Header("Wood")]
        [Tooltip("Heat in dry wood, kJ/kg")] public float woodKjPerKg = 16000f;
        [Tooltip("Burn speed: kg/s per kg of wood for a 1 cm thick piece at the reference output or above (thicker burns slower)")] public float burnPerS = 0.0017f;
        [Tooltip("The reference output for burn speed, kW")] public float refKw = 12f;
        [Tooltip("Burn speed share a lit piece keeps even in a weak fire (its own flame)")] public float burnFloor = 0.5f;
        [Tooltip("Burns only when water / dry wood is at or below this")] public float burnWet = 0.25f;
        [Tooltip("A lit piece is smothered (stops burning) at this water / wood")] public float smotherWet = 0.7f;
        [Tooltip("Lights when the fire's output reaches this per cm of thickness, kW/cm (a twig lights from embers, a log needs a steady fire)")] public float igniteKwPerCm = 0.6f;
        [Tooltip("The keep test's need stops here (a thick lit piece is kept by an established fire), kW")] public float thickCatchKw = 8f;
        [Tooltip("FIRE-PLAY-3: real burn-seconds a dry 1 cm piece takes to catch in a catchRefKw fire (twig 0.4 cm: 2 s, split log 8 cm: 3 min, 40 cm round: 34 min real; on the burn clock x48: 0.04 s, 3.8 s, 42 s)")] public float catchS = 8f;
        [Tooltip("FIRE-PLAY-3: the output the catch time is given at, kW (the time goes as catchRefKw / the fire's output)")] public float catchRefKw = 10f;
        [Tooltip("FIRE-PLAY-3: the catch time grows as thickness to this power")] public float catchThickPow = 1.5f;
        [Tooltip("FIRE-PLAY-3: a living fire heats a piece in it at least like this, kW (a flame touching it: a brand on a lay, a bed of embers)")] public float catchFloorKw = 4f;
        [Tooltip("A lit piece goes out (charred, can be relit) when the fire + coals fall under this share of its need")] [Range(0f, 1f)] public float keepShare = 0.3f;
        [Tooltip("Share of burned wood left as glowing coals")] public float charShare = 0.15f;
        [Tooltip("A piece lighter than this is gone (the rest drops into the coals), kg")] public float goneKg = 0.005f;

        [Header("Drying (rule 1: wet wood dries before it burns, and drying takes the fire's heat)")]
        [Tooltip("Heat to dry 1 kg of water out of wood (warm + boil), kJ/kg")] public float dryKjPerKg = 2600f;
        [Tooltip("Share of the fire's output that goes into drying the wet wood in it, at most")] public float dryShare = 0.35f;
        [Tooltip("Beside the fire: water dried per second per deg C of felt heat, per kg of wood")] public float besideDryPerC = 0.000016f;

        [Header("Coals (embers)")]
        [Tooltip("Heat in charcoal, kJ/kg")] public float coalKjPerKg = 28000f;
        [Tooltip("Coals burned per second per kg of coal")] public float coalBurnPerS = 0.0001f;
        [Tooltip("Air through the coals per m/s of wind at the fire (blowing on embers)")] public float coalAirPerMs = 0.15f;
        [Tooltip("With no flame, coals die (cool to ash) at this share per second, plus the wind share below")] public float coalCoolPerS = 0.0007f;
        [Tooltip("Extra coal cooling per m/s of wind when there is no flame")] public float coalWindCool = 0.08f;
        [Tooltip("Coals under this are ash, kg")] public float deadCoalsKg = 0.01f;

        [Header("Wind (rule 4: blows out a small fire, feeds a big one)")]
        [Tooltip("Heat the wind carries away per m/s at the fire, kW")] public float windLossKwPerMs = 0.45f;
        [Tooltip("The wind starts to feed the fire from this output, kW")] public float feedFromKw = 8f;
        [Tooltip("...and feeds it fully from this output, kW")] public float feedFullKw = 22f;
        [Tooltip("Extra burn speed per m/s of wind on a fed fire")] public float windFeedPerMs = 0.06f;
        [Tooltip("PILE-2: an open upright pile's draw: burn speed x this at most (with the wind: the larger of the two); 1 = off")] public float drawMax = 1.5f;
        [Tooltip("PILE-2: pieces thinner than this (cm) stand in the pile (rounds lie flat)")] public float drawStandBelowCm = 12f;
        [Tooltip("A pit this deep shelters the fire as much as pitShelter")] public float pitFullM = 0.6f;
        [Tooltip("Shelter a full-depth pit gives")] [Range(0f, 1f)] public float pitShelter = 0.6f;

        [Header("Snow under the fire (rule 5)")]
        [Tooltip("Radius of the fire's base, m")] public float baseRadius = 0.5f;
        [Tooltip("Share of the output that goes down into the snow under it")] public float groundShare = 0.2f;
        [Tooltip("...with a base of stones or green logs")] public float baseGroundShare = 0.12f;
        [Tooltip("Heat to warm and melt 1 kg of snow, kJ/kg")] public float meltKjPerKg = 360f;
        [Tooltip("Snow density, kg/m3")] public float snowDensity = 150f;
        [Tooltip("Meltwater soaks away into the snow below at this share per second")] public float drainPerS = 0.004f;
        [Tooltip("...and into bare ground at this share per second")] public float drainGroundPerS = 0.03f;
        [Tooltip("Snow under this depth counts as bare ground, m")] public float bareM = 0.03f;
        [Tooltip("Meltwater pool that fully soaks the fuel, kg")] public float poolFullKg = 8f;
        [Tooltip("Water the pool soaks into the fuel, per second per kg of wood at a full pool")] public float poolWetPerS = 0.002f;
        [Tooltip("Heat the pool takes from the fire per kg of water in it, kW")] public float poolKwPerKg = 0.4f;
        [Tooltip("Coals quenched per second at a full pool (share)")] public float poolQuenchPerS = 0.01f;

        [Header("Snowfall and thrown snow")]
        [Tooltip("Heat to melt and boil off 1 kg of snow, kJ/kg")] public float snowOffKjPerKg = 3000f;
        [Tooltip("Thrown snow is this share water that soaks the fuel (the rest lies on the fire and boils off)")] [Range(0f, 1f)] public float thrownSoak = 0.5f;
        [Tooltip("Thrown snow lying on the fire takes up to this share of the output to boil off; a fire that goes out melts the rest into its wood")] [Range(0f, 1f)] public float thrownBoilShare = 0.8f;

        [Header("Heat out (rule 2: one heat field)")]
        [Tooltip("Felt heat at 1 m per kW of output, deg C")] public float heatCPerKw = 2.5f;
        [Tooltip("Felt heat at 1 m never above this, deg C")] public float heatMaxC = 70f;
        [Tooltip("Heat reach per square root kW, m (12 kW reaches about 7 m)")] public float reachPerSqrtKw = 2f;
        [Tooltip("Extra heat on the lee side in full wind")] public float leeBoost = 0.5f;
        [Tooltip("Heat cut on the windward side in full wind")] public float windwardCut = 0.5f;
        [Tooltip("Wind at which the lee/windward difference is full, m/s")] public float leeFullMs = 8f;
        [Tooltip("Extra heat with a wall right behind you (it reflects)")] public float wallReflect = 0.4f;

        [Header("Spread (rule 6: dry neighbours only)")]
        [Tooltip("Distance at which a neighbour gets half the fire's output, m")] public float spreadHalfM = 0.6f;

        [Header("Oil (rule 7)")]
        [Tooltip("Heat in oil, kJ/litre")] public float oilKjPerL = 36000f;
        [Tooltip("Spill area per litre, m2")] public float oilM2PerL = 0.5f;
        [Tooltip("Burn of a lit pool, litres/s per m2")] public float oilBurnLpsPerM2 = 0.04f;
        [Tooltip("Oil soaking into snow, share per second")] public float oilSoakPerS = 0.01f;
        [Tooltip("Soaked oil burns this much slower (a wick)")] public float soakedBurnShare = 0.25f;
        [Tooltip("A spark lights a spill only with this much oil on top, litres")] public float sparkMinL = 0.05f;
        [Tooltip("Chance a shot that strikes metal makes a spark")] [Range(0f, 1f)] public float sparkMetal = 0.35f;
        [Tooltip("Chance a shot that strikes stone makes a spark")] [Range(0f, 1f)] public float sparkStone = 0.15f;
        [Tooltip("FIRE-PLAY-3: oil poured on a fire burns as one soaked bed (oilM2PerL a litre, at most the fire's base) at the pool rate times this (soaked in wood and coals: a wick)")] [Range(0f, 1f)] public float oilOnFireShare = 0.5f;
        [Tooltip("FIRE-PLAY-3: share of the oil's output that widens the flame (the rest makes it taller)")] [Range(0f, 1f)] public float oilFlameWidthShare = 0.25f;
        [Tooltip("FIRE-PLAY-2: oil on snow burns at this share of its rate (meltwater under it): weak and smoky; once the oil on top is gone it sputters out and the soaked oil stays")] [Range(0f, 1f)] public float oilSnowBurnShare = 0.5f;

        [Header("Lighting (matches you can count)")]
        [Tooltip("Matches at the start")] public int startMatches = 4;
        [Tooltip("Tinder: at most this thick, cm")] public float tinderMaxCm = 0.6f;
        [Tooltip("Output a match gives the tinder it lights, kW")] public float matchKw = 1f;

        [Header("It burns you (rule 8)")]
        [Tooltip("Flame radius per square root kW, m")] public float flameRPerSqrtKw = 0.15f;
        [Tooltip("Damage per second per kW standing in the flame or on the embers (the hurt follows the heat)")] public float hurtPerKw = 0.8f;
        [Tooltip("Radius of the glowing bed that burns underfoot even with no flame, m")] public float emberBedR = 0.35f;

        [Header("Looks (read from the fire, no gauges)")]
        [Tooltip("Flame height per square root kW, m")] public float flameHPerSqrtKw = 0.3f;
    }
}
