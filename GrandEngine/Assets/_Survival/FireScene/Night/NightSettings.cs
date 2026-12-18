using System.Collections.Generic;
using GE.Survival.Fire;
using UnityEngine;

namespace GE.Survival.FireScene
{
    // NIGHT-1 (director 12-13): every number of the first-night scene in one asset: the start kit, the start, the forest and the
    // deadfall, the lighthouse, the body's cold. No number of the scene lives in code.
    [CreateAssetMenu(menuName = "Survival/Night1 settings")]
    public sealed class NightSettings : ScriptableObject
    {
        [Header("Start kit (director: \"start with a match and an axe\")")]
        [Tooltip("Tool ids the player has at the start (the tool bar's ids: axe, shovel, pick, level, matches, kindling, sticks)")] public List<string> startKit = new List<string> { "axe", "matches" };
        [Tooltip("Matches at the start")] public int startMatches = 1;
        [Tooltip("Placeholder death with the camp fire out: you wake at the camp with this many matches")] public int wakeMatches = 3;

        [Header("The start")]
        [Tooltip("The scene seed: the forest, the deadfall and its refills (R restarts with the same seed)")] public int seed = 1;
        [Tooltip("The clock starts this many minutes after the dawn turn")] public float startMinAfterDawn = 3f;
        [Tooltip("HARD-1: wind added on top of the start weather's own, m/s (snowfall 5 + 3 = 8) until the weather sim drives it")] public float startWindMs = 3f;
        [Header("COLD-ZERO-1 (director 12-13): the starter area's own fixed weather, mild; wilder weather belongs to farther areas")]
        [Tooltip("Off: the starter area's mild weather below. On: HARD-1's weather (start wind, gusts, snowfall, air shift: kept for a later area)")] public bool hardWeather;
        public AreaWeather mild = new AreaWeather();
        [Header("FREE-DAY-1 (director 12-17: no rope by day; the night is the thing to survive; height is the cold gate)")]
        [Tooltip("On: the day is the mild weather above; dusk is calm and clear for duskCalmMin; then the night weather with its wind rising")] public bool freeDay = true;
        [Tooltip("Dusk: minutes of calm, clear air after the light turns, so the far light is seen (guess)")] public float duskCalmMin = 3f;
        [Tooltip("Dusk's weather kind and wind, m/s")] public GE.Survival.Snow.WeatherKind duskKind = GE.Survival.Snow.WeatherKind.Clear; public float duskWindMs = 0.5f;
        [Tooltip("Night's weather kind, its wind (m/s) and how long the wind takes to rise, s (guesses)")] public GE.Survival.Snow.WeatherKind nightKind = GE.Survival.Snow.WeatherKind.Blizzard; public float nightWindMs = 6f, windRiseS = 32f; // Lead 12-17: the open night bar lasts ~2 min (felt ~-8 at air -2); the rise = the wind_rise_night sound
        [Tooltip("Night's snowfall, cm per game hour (the blizzard preset's 8 would bury the camp each night; guess)")] public float nightFallCmH = 1.5f;
        [Tooltip("Death: what the hands carry is lost (off: it drops where he fell)")] public bool deathLosesCarried = true;
        [Header("HARD-1 start weather, OFF by default since COLD-ZERO-1 (director 12-13: \"no wind, no snowfall, the visibility is clear... it is just too easy\")")]
        [Tooltip("The weather from the first second (until Coder 3's weather sim drives it)")] public GE.Survival.Snow.WeatherKind startWeather = GE.Survival.Snow.WeatherKind.Snowfall;
        [Tooltip("Gusts: up to this many m/s over and under the wind")] public float gustMs = 3f;
        [Tooltip("Gusts: about one every this many s")] public float gustPeriodS = 7f;
        [Tooltip("Fog clear to / full at, m: the forest (41-52 m) is NOT seen from the fire (0,0 = the weather's own)")] public Vector2 fog = new Vector2(4f, 38f);
        [Tooltip("Air colder than the day clock's by this, deg C (the clock gives -12 day / -24 night; snowfall -3; this -5: about -20 day, -32 at the night's end)")] public float airShiftC = -5f;
        [Tooltip("The fire's felt heat x (1 - this x the wind at the body after its shelter, m/s): the lean-to's lee keeps it, the windward side strips it")] public float fireWindStripPerMs = 0.07f;
        [Tooltip("... but never under this share")] [Range(0f, 1f)] public float fireWindKeepMin = 0.3f;
        [Tooltip("C10: the track is the feet's prints (each landing foot its own), no body-wide trench")] public bool footPrints = true;
        [Tooltip("Lead 12-13: snow always falls, so the ground carries a thin fresh loose layer over the crust from this far out of the fire, m (inside: the melt ring, bare)")] public float freshFromM = 2.5f;
        [Tooltip("The fresh layer thins to nothing over this width at the melt ring, m (a soft edge: 0 loose shows the packed crust's look, 4 cm hides it)")] public float freshFadeM = 1.5f;
        [Tooltip("Lead 12-13: a landing foot prints where it lands on this much loose snow or more, m (the print only; what slows the body stays)")] public float printMinLooseM = 0.01f;
        [Tooltip("...out to this far, m (the play area)")] public float freshToM = 60f;
        [Tooltip("The fresh layer's least loose depth there, m (topped up to this, never more; 0 = off)")] public float freshLooseM = 0.035f;
        [Tooltip("The dying fire: one branch burnt down to embers (share of its wood left)")] [Range(0.05f, 1f)] public float emberKgShare = 0.35f;
        [Tooltip("The ember branch's heat (0 cold .. 1 ignition)")] [Range(0f, 1f)] public float emberHeat = 0.7f;
        [Tooltip("The torch: one stick lying in the embers, its inner end burning")] public string torchKind = "stick";
        [Tooltip("The torch stick's thickness, cm (0 = its kind's own): thicker flames longer once taken out (Lead 12-13: it should outlast a trip to the first snag and back)")] public float torchCm = 0f;

        [Header("Forest (director: about 40 m; the player works out moving the camp to the wood)")]
        [Tooltip("The thick dead stand starts this far from the camp, m (upwind)")] public float forestM = 40f;
        [Tooltip("And reaches this much deeper, m")] public float forestDepthM = 12f;
        [Tooltip("The arc it spans, deg, centred upwind of the camp")] public float forestArcDeg = 110f;
        [Tooltip("Dead stand trees")] public int standTrees = 22;
        [Tooltip("Their butt and top thickness, cm (min, max)")] public Vector2 standButtCm = new Vector2(24f, 40f), standTopCm = new Vector2(8f, 12f);
        [Tooltip("Their height, m (min, max)")] public Vector2 standH = new Vector2(6f, 9f);
        [Tooltip("Thin snags on the way out, m from the camp (each one tree)")] public float[] snagM = { 8f, 14f, 21f, 28f };
        [Tooltip("Snag thickness at the butt / top, cm and height, m")] public float snagCm = 15f, snagTopCm = 6f, snagH = 4f;
        [Tooltip("Snags stand this far either side of the line to the forest, deg (alternating)")] public float snagSpreadDeg = 25f;

        [Header("Lighthouse (the way-back mark)")]
        [Tooltip("From the camp, m")] public float lighthouseM = 70f;
        [Tooltip("Its bearing from the camp, deg from upwind (the forest is at 0)")] public float lighthouseDeg = 120f;

        public DeadfallSettings deadfall = new DeadfallSettings();

        [Header("NIGHT1-FIX-2 (4): the health bar and the fire's burn")]
        [Tooltip("A plain health bar on screen, always shown")] public bool healthBar = true;
        [Tooltip("Off by default: a plain warmth bar beside it (the warmth reads on the pack's tube)")] public bool warmthBar;
        [Header("LIFE-BAR-1 (director 12-14): the ice life bar v05")]
        [Tooltip("The ice life bar: red = health; ice over it from the left = warmth lost (warmth 100 = no ice, 0 = all of it + the ice cap). Draws only, no rule")] public bool lifeBar = true;
        [Tooltip("Its size, live: 1 = small (the bar's steel 328 x 22 px at 720p, scaled with the screen height); 1.27 = 418 x 28; 1.45 = 477 x 32")] [Range(0.5f, 3f)] public float lifeBarScale = 1f;
        [Tooltip("To compare: the old plain health bar (and the warmth bar if warmthBar is on) come back above the life bar")] public bool oldBars;
        [Tooltip("The hand-off's fade: the life bar fades out after 3 s at full health and warmth, back at once on any change (not tuned)")] public bool lifeBarFade;
        [Tooltip("Health lost per second while the feet stand inside a burning fire's footprint, at fireBurnFullKw and over")] public float fireBurnHpPerS = 10f;
        [Tooltip("BURN-KW (director 12-14): a fire under this many kW never hurts (a single twig or stick)")] public float fireBurnMinKw = 3f;
        [Tooltip("...and the burn grows in a line from fireBurnMinKw to the full fireBurnHpPerS at this many kW")] public float fireBurnFullKw = 8f;
        [Tooltip("BURN-2 (director 12-14): the feet burn only within this of a FLAMING segment's surface, m (embers and hot wood never burn at a distance)")] public float fireBurnTouchM = 0.3f;
        [Tooltip("BURN-2: the kW for the line above = the flaming segments within this of the feet, m (the flames round the feet, not the whole fire's kW)")] public float fireBurnNearM = 1f;
        [Tooltip("EMBER-BURN (director 12-14, \"ember hurt a little\"): health lost per second while the feet touch an EMBER segment (the same fireBurnTouchM touch); embers never burn at a distance. Live")] public float emberBurnHpPerS = 1f;
        [Header("The body (two-stage cold: warmth like oxygen, then health)")]
        public ColdSettings cold = new ColdSettings
        {
            neutralC = 10f, k = 0.046f, pow = 0.9f, gainX = 5f, walkC = 5f, workC = 0f, sunC = 2f, legsBackPerS = 10f,
            healthOn = true, healthDrainX = 2f, healthBackPerS = 0.67f, healthBackFromW = 50f, workDrainX = 0.5f,
            rewarmPerS = 10f, fullRewarmC = 20f, insulation = 1f, carriedHeatC = 0f, firstFrostAt = 83f, wakeHealth = 50f,
        };
    }

    // COLD-ZERO-1: an area's fixed weather (no weather sim): the wind, the snowfall, the air by day and by night, gusts, the near snow
    [System.Serializable]
    public sealed class AreaWeather
    {
        [Tooltip("The weather kind under it (its fog and flakes; the numbers below replace its wind, snowfall and air)")] public GE.Survival.Snow.WeatherKind kind = GE.Survival.Snow.WeatherKind.Snowfall;
        [Tooltip("Wind in the open, m/s")] public float windMs = 2f;
        [Tooltip("Snowfall, cm per game hour (0.2 = the snow ladder's step 1, floor snow)")] public float fallCmH = 0.2f;
        [Tooltip("Air at its warmest (mid-afternoon), deg C")] public float dayAirC = -4.7f;
        [Tooltip("Air at its coldest (the end of the night), deg C; between the two it follows the day clock's warmth curve")] public float nightAirC = -17.6f;
        [Tooltip("WIND-1 night arc (director 12-18): with flat air on, the night air falls from nightDuskC at dusk to nightDawnC at the night's end (the coldest hour), instead of nightAirC all night")] public bool nightArc;
        [Tooltip("WIND-1 night arc: the air at dusk and at the night's end, deg C (guesses)")] public float nightDuskC = -4f, nightDawnC = -14f;
        [Tooltip("PLAY-FIX (director 12-19): the night arc's shape: 1 = a straight line dusk -> night's end; 3 = cold soon (about half way from the day to the coldest by 20:00), then deepening slowly to the coldest hour")] [Min(1f)] public float nightArcPow = 3f;
        [Tooltip("Gusts: up to this many m/s over and under the wind (0 = none)")] public float gustMs = 0f;
        [Tooltip("Gusts: about one every this many s")] public float gustPeriodS = 7f;
        [Tooltip("The snow look's near layer (fast streaks and soft flakes close to the camera)")] public bool nearSnow = false;
        [Tooltip("The fog (distance fog and night haze) as the snow look gives it at this snowfall and wind, not the area's own (0 snowfall = the area's own): HARD-1's 3 cm/h at 8 m/s keeps the start's short sight")] public float fogFallCmH = 3f, fogWindMs = 8f;
        [Tooltip("Flat air: dayAirC all day, nightAirC all night, blended only across the dusk and dawn light turn (the director: a predictable mild day). Off = the day clock's warmth curve between the two")] public bool flatAir = true;
    }

    // NIGHT-1 deadfall (director 12-13): dead wood that falls under the trees and comes back over time. Stock = cap; pieces are made
    // real only near the player; refills land out of view.
    [System.Serializable]
    public sealed class DeadfallSettings
    {
        [Tooltip("Pieces under a snag: twigs, sticks, branches (stock = cap)")] public Vector3Int snagPieces = new Vector3Int(5, 4, 2);
        [Tooltip("Pieces under a stand tree: twigs, sticks, branches")] public Vector3Int standPieces = new Vector3Int(6, 6, 4);
        [Tooltip("They lie within this of a snag / a stand tree, m")] public float snagRadius = 2f, standRadius = 3.5f;
        [Tooltip("Dead wood's water share at the start")] public float wet = 0.12f;
        [Tooltip("Refill: pieces a tree a game day (a full day+night cycle)")] public float perDay = 3f;
        [Tooltip("Wind refill: over this wind, m/s ...")] public float windFromMs = 6f;
        [Tooltip("... 1 piece a tree a game minute x (wind - windFromMs) / windPerMs")] public float windPerMs = 6f;
        [Tooltip("A refill lands only this far from the player, m, and out of view")] public float landAwayM = 15f;
        [Tooltip("A tree's stock is made real only within this of the player, m")] public float realM = 30f;
    }
}
