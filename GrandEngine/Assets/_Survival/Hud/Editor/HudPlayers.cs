using System.Collections;
using System.Diagnostics;
using GE.Survival.Camp;
using GE.Survival.Core;
using GE.Survival.CrashWatch;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.Move;
using GE.Survival.One;
using GE.Survival.Rig;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Hud.EditorTools
{
    // CO-OP-BASE-1, step 1: the list of players in the game he plays. One player at the start; two restarts in a row with Alt+R, each after
    // his clothes, heater, rifle and his parts were made dirty; then a second player put into the list must turn the count red.
    // The clothes, the heater, the rifle and the fall are set by calls, not by keys.
    public static partial class HudGate
    {
        sealed class PlayersMark { public int N; }

        public static void OnePlayer()
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            System.Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            mostS = 2400;
            Begin("players.txt", RunOnePlayer());
        }

        static IEnumerator RunOnePlayer()
        {
            yield return Play(true);
            if (errors.Count > 0)
            {
                Log($"   --   {errors.Count} error(s) logged by the editor before the play began, not counted: {errors[0]}");
                errors.Clear();
            }
            yield return PlayersWorldUp();
            GateInput.Begin();
            CursorGate.Driven = Application.isBatchMode;
            yield return GateInput.Click();
            SayFresh("first start");
            for (int n = 1; n <= 2; n++)
            {
                MakeDirty($"before restart {n}");
                var was = Players.Local;
                GateInput.Hold(Key.LeftAlt, true);
                yield return Frames(3);
                yield return GateInput.Tap(Key.R);
                GateInput.Hold(Key.LeftAlt, false);
                double until = NowS + 300;
                while (CrashWatchRestart.Count < n && NowS < until)
                    yield return null;
                Say(CrashWatchRestart.Count == n, $"Alt+R loaded the world again ({CrashWatchRestart.Count} times)");
                yield return PlayersWorldUp();
                Say(!was && Players.Local, $"restart {n}: the old body's handle is gone, a new one stands in the list");
                SayFresh($"restart {n}");
            }
            yield return SecondPlayerIsRed();
            SayPlayersCost();
            Say(errors.Count == 0, $"{errors.Count} errors in the log{(errors.Count > 0 ? ": " + errors[0] : "")}");
            GateInput.End();
        }

        static IEnumerator PlayersWorldUp()
        {
            yield return Until(() =>
            {
                O = Object.FindAnyObjectByType<OneRig>();
                Wood = Object.FindAnyObjectByType<WoodFireRig>();
                H = Object.FindAnyObjectByType<GameHud>();
                Cold = Object.FindAnyObjectByType<ColdBody>();
                return !CrashWatchRestart.BlackUp && O && O.Ready && Wood && Wood.Ready && H && H.Pack && WorldPlayer.I && CrashWatchPatrol.I && CrashWatchRig.I && CrashWatchRig.I.HullNightLaid && FrozenDead.I;
            }, 400);
            yield return Wait(3);
        }

        static void SayFresh(string when)
        {
            var count = PlayerCount.Take(when, "nothing");
            Say(count.PlayerOk, $"{when}: one player everywhere: {count.Summary}{(count.Red.Count > 0 ? " RED " + string.Join("; ", count.Red) : "")}");
            var p = Players.Local;
            Say(p && p.Id == 0 && p.IsLocal && p.Body == O.Valley.Player && p.View.Cam == O.Valley.Camera && p.View.Keys.Walker == p.Body, $"{when}: player 0 has the world's walker, its camera and its keys");
            Say(p && p.Aim.origin == O.Valley.Camera.AimRay.origin && p.Aim.direction == O.Valley.Camera.AimRay.direction, $"{when}: his aim is the camera's own");
            Say(Players.Mine.Of<PlayersMark>().N == 0, $"{when}: his parts are new");
            Say(!FrozenDead.ClothesOn && FrozenDead.CoatC == 0f, $"{when}: no clothes, no coat ({FrozenDead.ClothesOn}, {FrozenDead.CoatC:0.0})");
            Say(HotCarry.InHeater.Count == 0, $"{when}: the heater is empty ({HotCarry.InHeater.Count})");
            Say(!CrashWatchPatrol.I.HasRifle, $"{when}: no rifle");
            Say(MoveAct.KnockedUntil < 0f, $"{when}: not knocked down ({MoveAct.KnockedUntil:0.0})");
        }

        static void MakeDirty(string when)
        {
            FrozenDead.I.SetClothes(true);
            foreach (var kind in HotCarry.Kinds)
                if (HotCarry.PutIn(new HotThing(kind, kind.StartC, O.Valley.Ground.PlayTime)))
                    break;
            typeof(CrashWatchPatrol).GetProperty("HasRifle").SetValue(CrashWatchPatrol.I, true);
            MoveAct.KnockedUntil = Time.time + 1f;
            Players.Mine.Of<PlayersMark>().N = 7;
            Say(FrozenDead.ClothesOn && HotCarry.InHeater.Count > 0 && CrashWatchPatrol.I.HasRifle && Players.Mine.Of<PlayersMark>().N == 7, $"{when}: clothes on, {HotCarry.InHeater.Count} in the heater, the rifle his, his parts marked");
        }

        static IEnumerator SecondPlayerIsRed()
        {
            var second = Players.Add(1, O.Valley.Player, null);
            var count = PlayerCount.Take("a second player", "nothing");
            Say(!count.PlayerOk && count.Red.Count == 1, $"a second player in the list turns the count red: {string.Join("; ", count.Red)}");
            Object.Destroy(second);
            yield return Frames(2);
            count = PlayerCount.Take("the second one gone", "nothing");
            Say(count.PlayerOk && Players.All.Count == 1, "his handle taken away, the count is right again");
        }

        static void SayPlayersCost()
        {
            const int times = 1000000;
            int sum = 0;
            var watch = Stopwatch.StartNew();
            for (int i = 0; i < times; i++)
                sum += Players.Mine.Of<PlayersMark>().N;
            Log($"   --   one look at a part of his: {watch.Elapsed.TotalMilliseconds * 1e6 / times:0} ns in the editor ({times} looks, sum {sum}); other programs may have run beside it");
        }
    }
}
