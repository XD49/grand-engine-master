using System;
using System.Collections;
using System.Linq;
using GE.Survival.CrashWatch;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.One;
using GE.Survival.Terrain;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace GE.Survival.Hud.EditorTools
{
    // The rifle where it lies, in the sleeper world as the director starts it: the HUD offers it in every frame in which F would take it, and in no other.
    // Env: HUD_SEED (1)
    public static partial class HudGate
    {
        const string rifleWords = "take the rifle";
        static int rifleSeed;

        public static void Rifle()
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            if (!int.TryParse(Environment.GetEnvironmentVariable("HUD_SEED"), out rifleSeed)) rifleSeed = 1;
            AssetDatabase.LoadAssetAtPath<TerrainSettings>("Assets/_Survival/LoopScene/Settings/LoopTerrainSettings.asset").seed = rifleSeed;
            Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            Begin($"rifle_s{rifleSeed}.txt", RunRifle());
        }
        // read from what is drawn, not from the HUD's state
        static bool RifleOffered() => H.GetComponentsInChildren<Text>().Any(t => t.isActiveAndEnabled && t.text == rifleWords) && H.GetComponentsInChildren<Text>().Any(t => t.isActiveAndEnabled && t.text == "F");
        static string PromptDrawn() => string.Join(" | ", H.GetComponentsInChildren<Text>().Where(t => t.isActiveAndEnabled && t.text != "").Select(t => t.text));

        static IEnumerator RunRifle()
        {
            sleeperTo = Out + "rifle/";
            System.IO.Directory.CreateDirectory(sleeperTo);
            yield return Play(true);
            yield return Until(() =>
            {
                O = Object.FindAnyObjectByType<OneRig>();
                Wood = Object.FindAnyObjectByType<WoodFireRig>();
                H = Object.FindAnyObjectByType<GameHud>();
                Cold = Object.FindAnyObjectByType<ColdBody>();
                return O && O.Ready && Wood && Wood.Ready && H && H.Top != null && WorldPlayer.I && CrashWatchRig.I && CrashWatchRig.I.CrashLaid && CrashWatchSleepers.Made.Count > 0;
            }, 300);
            TerrainOne.DebugHud = false;
            keepWell = true;
            GateInput.Begin();
            yield return Kept(10);
            yield return GateInput.Click();
            var patrol = Object.FindAnyObjectByType<CrashWatchPatrol>();
            bool lies = patrol && patrol.RifleLies && !patrol.HasRifle;
            Say(lies, $"seed {rifleSeed}: his hands are empty and the rifle lies on the ground");
            if (!lies) yield break;
            var him = O.Valley.Player;
            Say(!RifleOffered(), $"where he wakes, {(him.transform.position - patrol.RifleAt).magnitude:0} m off, it is not offered");

            // to it and past it on foot from eight sides, W held: every frame the words against the game's own test
            int inReach = 0, missing = 0, wrong = 0, ways = 0;
            float nearest = 99f;
            string first = "";
            for (int k = 0; k < 8; k++)
            {
                var from = patrol.RifleAt + Quaternion.Euler(0f, k * 45f, 0f) * Vector3.forward * 2.6f;
                from.y = CrashWatchRig.I.StandY(from.x, from.z) + 0.1f;
                float yaw = k * 45f + 180f;
                O.Move.Place(from, yaw);
                O.Valley.Camera.ResetView(yaw);
                yield return Kept(1);
                GateInput.Hold(Key.W, true);
                int here = 0;
                for (int i = 0; i < 240 && !patrol.HasRifle; i++)
                {
                    yield return null;
                    Keep();
                    // this runs between two frames: he has not moved since the HUD read them
                    bool take = patrol.RifleInReach();
                    bool said = RifleOffered();
                    var d = him.transform.position - patrol.RifleAt;
                    d.y = 0f;
                    nearest = Mathf.Min(nearest, d.magnitude);
                    if (take) here++;
                    if (take && !said) missing++;
                    if (!take && said) wrong++;
                    if (take != said && first == "") first = $"from side {k}, {d.magnitude:0.00} m off: F would take it {take}, on the screen: {PromptDrawn()}";
                }
                GateInput.Hold(Key.W, false);
                inReach += here;
                if (here > 0) ways++;
            }
            Log($"   walked at it from 8 sides, in reach on {ways} of them, {inReach} frames in reach, nearest {nearest:0.00} m");
            Say(ways > 0 && inReach > 60, "he came in reach of it on foot");
            Say(missing == 0, $"in reach the HUD says 'F take the rifle': {missing} of {inReach} frames without it {first}");
            Say(wrong == 0, $"out of reach it does not: {wrong} frames with it {(missing == 0 ? first : "")}");

            // beside it and still: the picture, then the key itself
            // the first side of eight on which he stays in reach (on seed 3 he slides off the nearest one)
            var side = Vector3.ProjectOnPlane(CrashWatchRig.I.SpawnAt - patrol.RifleAt, Vector3.up).normalized;
            for (int k = 0; k < 8; k++)
            {
                var way = Quaternion.Euler(0f, k * 45f, 0f) * side;
                var by = patrol.RifleAt + way * 1f;
                by.y = CrashWatchRig.I.StandY(by.x, by.z) + 0.1f;
                float to = Quaternion.LookRotation(-way).eulerAngles.y;
                O.Move.Place(by, to);
                O.Valley.Camera.ResetView(to);
                yield return Kept(1.5);
                if (patrol.RifleInReach()) break;
                Log($"   set down on side {k} he slid out of reach; offered there: {RifleOffered()}");
            }
            Say(patrol.RifleInReach() && RifleOffered(), $"beside it it is offered; on the screen: {PromptDrawn()}");
            yield return Shot();
            System.IO.File.WriteAllBytes(sleeperTo + $"beside_s{rifleSeed}.png", shot.EncodeToPNG());
            yield return GateInput.Tap(Key.F);
            yield return Frames(3);
            Say(patrol.HasRifle && !RifleOffered(), $"one tap of F: he has it ({patrol.HasRifle}) and it is offered no more; on the screen: {PromptDrawn()}");
            yield return Kept(1);
            Say(!RifleOffered(), "nor a second later");
            keepWell = false;
        }
    }
}
