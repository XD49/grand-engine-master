using System.Collections;
using System.Linq;
using GE.Survival.FireScene;
using GE.Survival.One;
using GE.Survival.Snow;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Hud.EditorTools
{
    // UI-TOP-BUILD-1, corrected 12-24: clear weather shows no wind block, and how often the first block comes and goes in light wind.
    // The wind is the world's own, through its own 3 s average. The gusty rows set the area's wind and gusts by hand.
    public static partial class HudGate
    {
        const float WindWatchS = 60f;
        public static void Wind()
        {
            Begin("wind.txt", RunWind());
        }
        static IEnumerator RunWind()
        {
            EditorSceneManager.OpenScene(AssetDatabase.FindAssets("t:Scene Survival_Loop").Select(AssetDatabase.GUIDToAssetPath).First(p => p.EndsWith("/Survival_Loop.unity")));
            yield return Play(true);
            double give = EditorApplication.timeSinceStartup + WaitS;
            while (EditorApplication.timeSinceStartup < give)
            {
                O = Object.FindAnyObjectByType<OneRig>();
                H = Object.FindAnyObjectByType<GameHud>();
                if (O && O.Ready && H && H.Top != null) break;
                yield return null;
            }
            var nights = Object.FindAnyObjectByType<NightScene>();
            Say(O && H && H.Top != null && nights, "the world, its HUD and its area weather are there");
            yield return Wait(8);
            yield return Watch("the game's own day, nothing set");

            // the day's own wind lights one block; then the game's own clear dusk
            int day = H.Top.Blocks;
            float dayMs = O.Snow.ShownOpenMs;
            O.Clock.Set(DayClock.DayS(O.DaySettings.clock) + 1f);
            yield return Wait(8);
            yield return Watch($"the game's own dusk ({nights.Phase}, {O.Snow.Weather.Kind}), the clock set by hand");
            Say(day == 1 && nights.Phase == "dusk" && H.Top.Blocks == 0 && flips == 0, $"day {dayMs:0.00} m/s: {day} block; clear dusk {O.Snow.ShownOpenMs:0.00} m/s: {H.Top.Blocks}");
            // the weather table's own Calm has another wind
            nights.enabled = false;
            O.Snow.Weather.WindAdd = 0f;
            O.Snow.SetWeatherNow(WeatherKind.Calm);
            yield return Wait(8);
            Log($"   the weather table's Calm (the area's weather off): {O.Snow.ShownOpenMs:0.00} m/s, blocks {H.Top.Blocks}");
            O.Clock.Set(DayClock.DayS(O.DaySettings.clock) * 0.5f);

            // light wind with gusts round the first line: by hand, on a copy of the settings
            var own = nights.settings;
            nights.settings = Object.Instantiate(own);
            O.Snow.SetWeatherNow(own.mild.kind);
            nights.enabled = true;
            foreach (var (wind, gust) in new[] { (0.5f, 0.3f), (0.7f, 0.2f), (0.7f, 0.5f), (1f, 0.5f), (1f, 1f) })
            {
                nights.settings.mild.windMs = wind;
                nights.settings.mild.gustMs = gust;
                yield return Wait(8);
                yield return Watch($"SET BY HAND wind {wind:0.0} +- {gust:0.0} m/s");
            }
            nights.settings = own;
            yield return Play(false);
            Say(errors.Count == 0, $"errors logged: {errors.Count}{(errors.Count > 0 ? " (" + errors[0] + ")" : "")}");
        }

        static int flips;
        static IEnumerator Watch(string what)
        {
            flips = 0;
            int last = H.Top.Blocks, from = last;
            float low = 999f, high = 0f, lit = 0f, shortest = 999f;
            double t0 = EditorApplication.timeSinceStartup, turned = t0, was = t0;
            while (EditorApplication.timeSinceStartup - t0 < WindWatchS)
            {
                yield return null;
                double t = EditorApplication.timeSinceStartup;
                float w = O.Snow.ShownOpenMs;
                low = Mathf.Min(low, w);
                high = Mathf.Max(high, w);
                if (H.Top.Blocks > 0) lit += (float)(t - was);
                was = t;
                if (H.Top.Blocks == last) continue;
                if (flips > 0) shortest = Mathf.Min(shortest, (float)(t - turned));
                turned = t;
                last = H.Top.Blocks;
                flips++;
            }
            Log($"   {what}: the shown wind {low:0.00} to {high:0.00} m/s in {WindWatchS:0} s; blocks {from} at the start, {last} at the end, changed {flips} times, lit {lit:0} s{(shortest < 999f ? $", shortest stay {shortest:0.0} s" : "")}");
        }
    }
}
