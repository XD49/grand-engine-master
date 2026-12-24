using System.Collections;
using System.IO;
using System.Linq;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.One;
using GE.Survival.Snow;
using GE.Survival.Terrain;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Hud.EditorTools
{
    // UI-TOP-BUILD-1, for the board: the built top in Survival_Loop at 1920 x 1080, true size: white day, blizzard, dark night, by a fire.
    // _real: only what the world tells. _forced: the signs and the wanted line that nobody gives yet are set by hand.
    public static partial class HudGate
    {
        public static void Stills()
        {
            HudTopMake.Look();
            Begin("stills.txt", RunStills());
        }
        static OneRig O;
        static WoodFireRig Wood;
        static IEnumerator RunStills()
        {
            string to = Out + "stills/";
            Directory.CreateDirectory(to);
            EditorSceneManager.OpenScene(AssetDatabase.FindAssets("t:Scene Survival_Loop").Select(AssetDatabase.GUIDToAssetPath).First(p => p.EndsWith("/Survival_Loop.unity")));
            yield return Play(true);
            double give = EditorApplication.timeSinceStartup + WaitS;
            while (EditorApplication.timeSinceStartup < give)
            {
                O = Object.FindAnyObjectByType<OneRig>();
                Wood = Object.FindAnyObjectByType<WoodFireRig>();
                H = Object.FindAnyObjectByType<GameHud>();
                if (O && O.Ready && Wood && Wood.Ready && H && H.Top != null) break;
                yield return null;
            }
            Say(O && Wood && H && H.Top != null, "the world and its HUD are there");
            yield return Wait(8);
            yield return Tap(Key.Backquote);
            var bench = new GameObject("forced").AddComponent<HudBench>();
            bench.pack = false;
            bench.hud = H;
            bench.Nothing();
            bench.enabled = false;
            B = bench;
            var ds = O.DaySettings.clock;
            // the developer's lines are off in a human play too
            TerrainOne.DebugHud = false;
            // NightScene turns a daytime blizzard back into the mild day: it rests while that still is made
            var nights = Object.FindAnyObjectByType<NightScene>();
            float noon = DayClock.DayS(ds) * 0.5f, night = DayClock.DayS(ds) + DayClock.NightS(ds) * 0.5f;
            var body = O.Move.PlayerBody;
            var cold = Object.FindAnyObjectByType<ColdBody>();

            // the fire is made in calm air, away from where he stands
            O.Clock.Set(noon);
            O.Snow.SetWeatherNow(WeatherKind.Calm);
            var c = Wood.CampAt + Vector3.up * 0.05f;
            string[] lay = { "twig", "twig", "twig", "twig", "stick", "stick", "stick", "branch", "branch", "log", "log" };
            WoodPiece first = null;
            for (int k = 0; k < lay.Length; k++)
            {
                var d = Quaternion.Euler(0f, 37f * k, 0f) * Vector3.forward * (0.12f + 0.02f * k);
                var up = Vector3.up * 0.04f * k;
                var p = Wood.W.Make(lay[k], 0.12f, c - d + up, c + d + up);
                Wood.W.Pieces.Add(p);
                first ??= p;
            }

            var set = new (string name, WeatherKind sky, float time, float from, float stamina)[]
            {
                ("1_white_day", WeatherKind.Snowfall, noon, 25f, 60f),
                ("2_blizzard", WeatherKind.Blizzard, noon, 25f, 60f),
                ("3_dark_night", WeatherKind.Snowfall, night, 25f, 60f),
                ("4_by_a_fire", WeatherKind.Calm, night, 2f, 60f),
            };
            foreach (var s in set)
            {
                bool fire = s.from < 5f;
                bool storm = s.sky == WeatherKind.Blizzard;
                if (nights) nights.enabled = !storm;
                O.Clock.Set(s.time);
                O.Snow.SetWeatherNow(s.sky);
                if (fire)
                {
                    Log($"   the match: {Wood.W.Light(first, first.Mid, true)}");
                    yield return Wait(40);
                }
                var at = c + Vector3.back * s.from;
                at.y = O.Valley.Ground.SurfaceHeight(at.x, at.z);
                float yaw = fire ? 0f : 180f;
                O.Valley.Player.Place(at, yaw);
                O.Valley.Camera.ResetView(yaw);
                yield return Wait(storm ? 25 : 8);
                if (storm) Say(O.Snow.Weather.Kind == WeatherKind.Blizzard && O.Snow.ShownOpenMs > 8f, $"it is a blizzard: {O.Snow.ShownOpenMs:0.0} m/s");
                if (storm)
                {
                    // as the game is after 25 s of it: the frost lies over the HUD
                    yield return Shot();
                    File.WriteAllBytes(to + "6_frost_over_the_hud.png", shot.EncodeToPNG());
                }
                // the cold lowers what his stamina can be, and its frost covers the top: warm for the still
                if (cold) cold.Warmth = 100f;
                yield return Wait(2);
                body.Stamina = s.stamina;
                yield return Wait(0.6);
                Log($"   {s.name}: felt {O.Snow.ShownFeltC:0.0}, wind {O.Snow.ShownOpenMs:0.0} m/s, heat {O.Snow.Now.HeatC:0.0}, shelter {O.Snow.Now.Shelter:0.00}, light {O.Clock.Light:0.00}, warmth {(cold ? cold.Warmth : -1f):0}, stamina {body.Stamina:0} of {body.Top:0} | ring {H.Top.Number}, blocks {H.Top.Blocks}, left: {Row(false)}, right: {Row(true)}, glass {H.OnScreen.Contains(HudParts.ClimbPlate)}");
                Say(H.OnScreen.Contains(HudParts.ClimbPlate), $"{s.name}: the stamina glass stands beside him on the ground");
                yield return Shot();
                File.WriteAllBytes($"{to}{s.name}_real.png", shot.EncodeToPNG());
                bench.Nothing();
                bench.wet = bench.oiled = bench.tooHeavy = bench.fedHot = true;
                bench.frostbite = !fire;
                bench.burning = fire;
                bench.wanted = 0.6f;
                bench.lockedOn = s.name[0] != '1';
                bench.enabled = true;
                if (cold) cold.Warmth = 100f;
                yield return Wait(2);
                body.Stamina = s.stamina;
                yield return Wait(0.6);
                yield return Shot();
                File.WriteAllBytes($"{to}{s.name}_forced.png", shot.EncodeToPNG());
                // the other choice behind the wanted line, for his board
                var top = H.look.top;
                var was = top.behind;
                top.behind = BehindLine.Gutter;
                top.Touch();
                yield return Wait(0.5);
                yield return Shot();
                File.WriteAllBytes($"{to}{s.name}_gutter.png", shot.EncodeToPNG());
                top.behind = was;
                top.Touch();
                bench.enabled = false;
                yield return Wait(1);
            }
            Log("-- out of breath");
            body.Stamina = 0f;
            body.Exhausted = true;
            yield return Wait(0.4);
            Say(body.Exhausted && H.OnScreen.Contains(HudParts.ClimbMark), "out of breath: the glass has its mark");
            yield return Shot();
            File.WriteAllBytes(to + "5_out_of_breath.png", shot.EncodeToPNG());
            body.Stamina = 45f;
            yield return Wait(0.4);
            Say(!body.Exhausted && H.OnScreen.Contains(HudParts.ClimbPlate) && !H.OnScreen.Contains(HudParts.ClimbMark), "breath back: the glass without its mark");
            body.Stamina = body.Top;
            yield return Wait(0.4);
            Say(!H.OnScreen.Contains(HudParts.ClimbPlate), "stamina full: no glass");
            TerrainOne.DebugHud = true;
            yield return Play(false);
            Say(errors.Count == 0, $"errors logged: {errors.Count}{(errors.Count > 0 ? " (" + errors[0] + ")" : "")}");
        }
    }
}
