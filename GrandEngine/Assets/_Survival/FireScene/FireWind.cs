using System;
using UnityEngine;

namespace GE.Survival.FireScene
{
    // WIND-1 (the Lead 12-29, for home's WEATHER-WORLD-1 living wind): the ONE call the fire's wind parts read the wind through, at a place:
    //   FireWind.At(place) -> (toward: the way the wind blows, flat and of length 1; ms: its strength, m/s, in the open).
    // Today it gives the one wind of the world (the snow's direction, the weather's strength) wherever it is asked. The living wind sets
    // Source (a place in, the wind there now out) and every reader follows whatever it returns at that moment: the cobble ring's shield
    // (FireRocks.WithRing, which the wood's shelter and the warmth near the fire both use) and the away fire's wind kept at the freeze
    // (fire.away_wind).
    // The HOME wind (home's order 12-29) comes through the same call: FireWind.At(place, home: true), its own source HomeSource. It is the
    // wind without its swings and short turns. Unset, it answers the same as At(place). Read with it: the away fire's wind kept at the
    // freeze, and the fire's words ("Lasts the night", WoodFireLast: the open wind, its way, and the ring's shield in that count).
    // The live shield keeps the live wind. The live fire's own step reads its wind through WoodFire.WindHook (Fire/WoodFire.cs).
    public static class FireWind
    {
        /// <summary>The living wind (home's WEATHER-WORLD-1): set it to give the wind at a place; null: the world's one wind</summary>
        public static Func<Vector3, (Vector2 toward, float ms)> Source;
        /// <summary>The home wind (no swings, no short turns): set it to give the home wind at a place; null: At(place, home: true) answers as At(place)</summary>
        public static Func<Vector3, (Vector2 toward, float ms)> HomeSource;
        /// <summary>The world's one wind, given by the fire rig while it runs</summary>
        internal static Func<Vector3, (Vector2 toward, float ms)> World;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Reset() { Source = null; HomeSource = null; World = null; }

        /// <summary>The wind at a place now: the way it blows (flat, length 1) and its strength in the open, m/s. home: the home wind (unset: the same as the live one)</summary>
        public static (Vector2 toward, float ms) At(Vector3 place, bool home = false)
        {
            (Vector2 toward, float ms) w = home && HomeSource != null ? HomeSource(place) : Source != null ? Source(place) : World != null ? World(place) : (Vector2.right, 0f);
            if (w.toward.sqrMagnitude < 1e-8f) w.toward = Vector2.right; else w.toward.Normalize();
            w.ms = Mathf.Max(0f, w.ms); return w;
        }
    }
}
