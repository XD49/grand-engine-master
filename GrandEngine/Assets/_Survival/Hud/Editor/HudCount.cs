using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace GE.Survival.Hud.EditorTools
{
    // ONE-1's count (the checker's CHECK.md, points 1 to 6): one player and one HUD in every live scene, counted in Play after everything added at run time is there, and in a second Play.
    // The player: his input, his camera and his body, not Walker (enemies have one). The HUD: what is drawn, whoever draws it. The world is covered black and the one HUD is off,
    // so every lit point is somebody else's drawing. No file is let off by its name.
    // It sees one quiet moment: what comes up only with a gun raised, a pack open or a hit taken is not in it; the OnGUI and canvas names in the table are the list to look through for that.
    // HUD_SCENES = scene names, comma separated; left out: the live ones.
    public static partial class HudGate
    {
        static readonly string[] live = { "Survival_Playground", "Survival_Loop", "Survival_SiegePlay", "Survival_BuildPlay", "Survival_GridPlay", "Survival_GunPlay" };
        const double SettleS = 12, WaitS = 240;

        public static void Count()
        {
            string named = Environment.GetEnvironmentVariable("HUD_SCENES") ?? "";
            Begin("count.txt", RunCount(named == "" ? live : named.Split(',')));
        }
        static IEnumerator RunCount(string[] names)
        {
            Log("scene | Play | inputs | cameras of the player | new body | old body | ears | one HUD | lit by others, with test panels | without (` pressed) | where | canvases | OnGUI");
            foreach (var n in names)
            {
                string path = AssetDatabase.FindAssets($"t:Scene {n}").Select(AssetDatabase.GUIDToAssetPath).FirstOrDefault(p => Path.GetFileNameWithoutExtension(p) == n);
                if (path == null)
                {
                    Say(false, $"{n}: no such scene here");
                    continue;
                }
                EditorSceneManager.OpenScene(path);
                for (int play = 1; play <= 2; play++)
                {
                    yield return Play(true);
                    double t = EditorApplication.timeSinceStartup;
                    while (Of("WalkerInput").Count == 0 && EditorApplication.timeSinceStartup - t < WaitS) yield return null;
                    yield return Wait(SettleS);
                    // the world pauses itself when its window loses the focus, and writes that on the screen
                    if (Time.timeScale == 0f) yield return Tap(Key.P);
                    yield return CountOne(n, play);
                    yield return Play(false);
                }
            }
        }
        // by the class' name: this gate knows no other folder
        static List<MonoBehaviour> Of(string type) => UnityEngine.Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None).Where(b => b && b.isActiveAndEnabled && b.GetType().Name == type).ToList();
        static bool Draws(MonoBehaviour b)
        {
            for (var t = b.GetType(); t != null && t != typeof(MonoBehaviour); t = t.BaseType)
                if (t.GetMethod("OnGUI", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly) != null) return true;
            return false;
        }
        static IEnumerator CountOne(string scene, int play)
        {
            int inputs = Of("WalkerInput").Count, cams = Of("FollowCamera").Count, body = Of("MixBody").Count, old = Of("ColdMannequin").Count;
            int ears = UnityEngine.Object.FindObjectsByType<AudioListener>(FindObjectsSortMode.None).Count(a => a.isActiveAndEnabled);
            var huds = Of("GameHud");
            string canvases = string.Join(", ", UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None).Where(c => c.isActiveAndEnabled && c.isRootCanvas && c.renderMode != RenderMode.WorldSpace && !c.GetComponentInParent<GameHud>()).Select(c => c.name));
            string gui = string.Join(", ", UnityEngine.Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None).Where(b => b && b.isActiveAndEnabled && Draws(b)).Select(b => b.GetType().Name).Distinct().OrderBy(x => x));
            foreach (var h in huds) h.enabled = false;
            yield return OverTheWorld();
            var with = seen;
            if (play == 1) Save(with.Picture, $"count_{scene}");
            yield return Tap(Key.Backquote);
            yield return OverTheWorld();
            var less = seen.Count < with.Count ? seen : with;
            if (play == 1 && seen.Count < with.Count) Save(seen.Picture, $"count_{scene}_no_panels");
            foreach (var h in huds) h.enabled = true;
            Log($"{scene} | {play} | {inputs} | {cams} | {body} | {old} | {ears} | {huds.Count} | {with.Count} | {seen.Count} | {less.Box} | {canvases} | {gui}");
            Say(inputs == 1 && cams == 1 && ears == 1 && body == 1 && old == 0, $"{scene}, Play {play}: one player with the new body");
            Say(huds.Count == 1 && less.Count == 0 && canvases == "", $"{scene}, Play {play}: one HUD and nobody else draws over the world");
            if (play == 1 && huds.Count == 1) yield return ToSee(scene, (GameHud)huds[0]);
        }
        // for the eye: the scene as he sees it, and with the pack open by its own key; the wide and the small screen in the first two scenes
        static IEnumerator ToSee(string scene, GameHud hud)
        {
            // with the test panels as this Play began
            yield return Tap(Key.Backquote);
            yield return Frames(3);
            yield return Shot();
            Save(shot, $"see_{scene}");
            yield return Tap(Key.Tab);
            yield return Frames(6);
            Say(hud.Pack && hud.Pack.Open, $"{scene}: Tab opens the one pack screen, {(hud.Pack ? hud.Pack.TitleWritten : "none")}");
            yield return Shot();
            Save(shot, $"see_{scene}_pack");
            if (scene == live[0] || scene == live[1])
            {
                foreach (var s in new[] { new Vector2Int(2560, 1080), new Vector2Int(1280, 720) })
                {
                    Size(s.x, s.y);
                    yield return Frames(12);
                    yield return Shot();
                    Save(shot, $"see_{scene}_pack_{s.x}x{s.y}");
                }
                Size(1920, 1080);
                yield return Frames(12);
            }
            yield return WorldClicks(scene, hud);
            yield return Tap(Key.Tab);
            yield return Frames(3);
            Say(hud.Pack && !hud.Pack.Open, $"{scene}: Tab closes it");
        }
        static IEnumerator Tap(Key k)
        {
            // the key has to come through when the window is not in front, too; put back after
            var mine = InputSystem.settings;
            var hadBack = mine.backgroundBehavior;
            var hadIn = mine.editorInputBehaviorInPlayMode;
            mine.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            mine.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            var kb = Keyboard.current ?? InputSystem.AddDevice<Keyboard>();
            // Unity mutes a keyboard when its window loses the focus, and still calls it enabled: off and on again takes that away
            bool hadRun = Application.runInBackground;
            Application.runInBackground = true;
            InputSystem.DisableDevice(kb);
            InputSystem.EnableDevice(kb);
            yield return Frames(2);
            // sent and read in the game's own input updates: from the editor's update one sees, and may write, the editor's copy of the keyboard
            int step = 0, came = 0;
            void InGame()
            {
                if (UnityEngine.InputSystem.LowLevel.InputState.currentUpdateType != InputUpdateType.Dynamic) return;
                if (kb[k].wasPressedThisFrame) came++;
                step++;
                if (step == 2) InputSystem.QueueStateEvent(kb, new KeyboardState(k));
                if (step == 5) InputSystem.QueueStateEvent(kb, new KeyboardState());
            }
            InputSystem.onAfterUpdate += InGame;
            yield return Frames(12);
            InputSystem.onAfterUpdate -= InGame;
            if (came != 1) Log($"   the key came through {came} times in {step} updates");
            if (came != 1) Say(false, "the key that closes the test panels did not come through once: the count without them is not to be trusted");
            Application.runInBackground = hadRun;
            mine.backgroundBehavior = hadBack;
            mine.editorInputBehaviorInPlayMode = hadIn;
        }
    }
}
