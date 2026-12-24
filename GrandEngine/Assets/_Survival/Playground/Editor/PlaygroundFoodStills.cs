using System.Collections;
using System.IO;
using GE.Survival.Core;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Playground.EditorTools
{
    // FOOD-1's stills: the state row and the injector square from the game's own camera, 1920 x 1080, in three lights. A windowed run (the squares
    // are drawn over the picture): -executeMethod GE.Survival.Playground.EditorTools.FreeClimbGate.FoodStills   (no -batchmode). Writes reports/food1/*.png
    public static partial class FreeClimbGate
    {
        public static void FoodStills()
        {
            running = true;
            errors = 0;
            firstError = "";
            log.Clear();
            fails.Clear();
            only = "foodstills";
            Directory.CreateDirectory(Out);
            Directory.CreateDirectory(FoodOut);
            if (File.Exists(FoodFile)) File.Delete(FoodFile);
            System.Environment.SetEnvironmentVariable("PLAYGROUND_FOOD_FILE", FoodFile);
            Application.logMessageReceived += OnLog;
            PlaygroundTools.MakeScene();
            EditorSceneManager.OpenScene(PlaygroundTools.ScenePath);
            PlayModeWindow.SetViewType(PlayModeWindow.PlayModeViewTypes.GameView);
            PlayModeWindow.SetCustomRenderingResolution(1920, 1080, "Food1 1920x1080");
            more = null;
            jobs.Clear();
            jobs.Push(FoodPictures());
            t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static IEnumerator Picture(string name)
        {
            yield return Frames(4);
            ScreenCapture.CaptureScreenshot(FoodOut + name + ".png");
            yield return Frames(4);
            Log($"   {name}: {Screen.width} x {Screen.height}; row {string.Join(", ", E.Hud.Tiles.ConvertAll(x => x.What.ToString()))} '{E.Hud.FedTime}'; injectors {E.Rules.Injectors}, wait '{E.Hud.WaitTime}', shot left {E.Rules.FlowShare:P0}; bright {E.Hud.Bright:0.00}");
        }
        static void Light(string what)
        {
            var l = Object.FindAnyObjectByType<SurvivalLook>().Settings;
            bool night = what == "night";
            l.sky = night ? new Color(0.032f, 0.04f, 0.058f) : new Color(0.7f, 0.72f, 0.75f);
            l.fogStart = night ? 8f : 60f;
            l.fogEnd = night ? 70f : 400f;
            l.sunIntensity = night ? 0.06f : 0.8f;
            l.sunColor = night ? new Color(0.5f, 0.6f, 1f) : Color.white;
            l.ambient = night ? 2.2f : 0.9f;
        }
        static IEnumerator FoodPictures()
        {
            yield return FoodReady();
            Row("on", 1f);
            yield return Frames(4);
            H.ShowReadout = false;
            var roof = new Vector3(CampX + PlaygroundFoodCamp.RoofX, 0f, PlaygroundFoodCamp.Z);

            // a dark night: a cold meal under the roof, hurt, the wait after an injector
            yield return Take(-1);
            yield return Take(-1);
            yield return Take(0);
            yield return Take(0);
            yield return Take(1);
            Light("night");
            yield return Stand(roof, 90f);
            Row("fire", 0f);
            Row("air", -8f);
            E.Man.SetWarmth(70f);
            yield return Hand(0);
            Tap(Key.Z);
            yield return Go(1.2f);
            yield return Picture("night_eating");
            yield return Go(5f, () => E.Rules.Fed);
            C.AddHealth(35f - C.Health);
            yield return Go(1.2f);
            Tap(Key.X);
            yield return Go(1.8f);
            yield return Picture("night_cold_meal_injector_going_in");
            yield return Go(4f);
            yield return Picture("night_cold_meal_injector_wait");

            // by the fire at night: a hot meal
            Row("fire", 1f);
            yield return Stand(ByFire, 180f);
            yield return Go(60f, () => !E.Rules.Fed);
            yield return Hand(1);
            Tap(Key.E);
            yield return Go(12f);
            yield return Picture("fire_bar_heating");
            yield return Go(14f, () => E.Camp.HotOne != null);
            Tap(Key.Z);
            yield return Go(6f, () => E.Rules.Fed);
            C.AddHealth(60f - C.Health);
            yield return Go(3f);
            yield return Picture("fire_hot_meal");
            Tap(Key.Tab);
            yield return Go(0.4f);
            yield return Picture("pack_open_state_list");
            PlayModeWindow.SetCustomRenderingResolution(1920, 1200, "Food1 1920x1200");
            yield return Go(0.4f);
            yield return Picture("pack_open_state_list_16_10");
            PlayModeWindow.SetCustomRenderingResolution(1920, 1080, "Food1 1920x1080");
            yield return Go(0.4f);
            Tap(Key.Tab);
            yield return Go(0.4f);

            // a white day, the same; then the numbers off, and Tab's panel
            Light("day");
            yield return Go(1f);
            yield return Picture("day_hot_meal");
            yield return Stand(roof, 90f);
            C.AddHealth(60f - C.Health);
            Tap(Key.X);
            yield return Go(1.6f);
            yield return Picture("day_under_roof_injector_going_in");
            Row("numbers", 0f);
            yield return Go(0.5f);
            yield return Picture("day_numbers_off");
            Row("numbers", 1f);
            H.ShowReadout = true;
            Cursor.lockState = CursorLockMode.None;
            yield return Stand(new Vector3(CampX, 0f, PlaygroundFoodCamp.Z + 6f), 180f);
            yield return Picture("tab_panel_and_camp");
        }
    }
}
