using System.Collections;
using System.IO;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.CrashWatch;
using GE.Survival.FireScene;
using GE.Survival.Loop.EditorTools;
using GE.Survival.One;
using GE.Survival.Snow;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Hud.EditorTools
{
    // SOOT-RING-1, the look: one campfire fed for one whole night (10 minutes), then pictures at noon and at dusk the way he sees it.
    // Needs snow.soot on as Play starts: -mySwitches <a file with snow.soot,1>. Pictures go to GE_SOOT_OUT, outside git.
    // game_*: the game's own picture. eyes_*: from the height of his eyes, without him in it. The number is minutes burnt, then metres away.
    // A run with no window has no game_* pictures: only his eyes.
    // FORCED: the fire is kept fed, he is kept well, the night's own snowfall and machines are off.
    public static partial class HudGate
    {
        public static void SootNight()
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            System.Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            Begin("soot_night.txt", RunSootNight());
        }

        static IEnumerator RunSootNight()
        {
            yield return Play(true);
            yield return Until(() =>
            {
                O = Object.FindAnyObjectByType<OneRig>();
                Wood = Object.FindAnyObjectByType<WoodFireRig>();
                Cold = Object.FindAnyObjectByType<ColdBody>();
                return O && O.Ready && Wood && Wood.Ready && CrashWatchRig.I && CrashWatchRig.I.HullNightLaid;
            }, 400);
            while (CrashWatchRestart.BlackUp) yield return null;
            yield return Wait(8);
            Say(SnowSoot.On && FireScene.FireSoot.I, "snow.soot is on and the fire's writer is in the scene");
            if (!SnowSoot.On) yield break;
            keepWell = true;
            foreach (var l in Object.FindObjectsByType<GE.Survival.Swarm.SwarmLife>(FindObjectsSortMode.None)) l.enabled = false;
            foreach (var death in Object.FindObjectsByType<CrashWatchDeath>(FindObjectsSortMode.None)) death.enabled = false;
            foreach (var n in Object.FindObjectsByType<NightScene>(FindObjectsSortMode.None)) n.enabled = false;
            O.Snow.SetWeatherNow(WeatherKind.Clear);
            var set = FireScene.FireSoot.S;
            Log($"rows: {set.perMin} a minute, {set.edgeM} m past the hole, darkest {SnowSoot.S.dark}, uneven {SnowSoot.S.uneven}");
            var he = Ground(O.Valley.Player.transform.position + new Vector3(60f, 0f, -30f));
            O.Move.Place(he, 90f);
            yield return Kept(4);
            var at = Ground(he + Vector3.right * 5f);
            Say(SootRing(at, 0.5f) == 0f && SootRing(at, 2f) == 0f, $"clean snow before the fire, {O.Valley.Ground.SnowDepth(at.x, at.z):0.00} m deep");
            yield return SootSights("0min", at);
            var logs = SootFire(at);
            for (int m = 1; m <= 10; m++)
            {
                double to = Time.timeAsDouble + 60;
                while (Time.timeAsDouble < to)
                {
                    Feed(logs);
                    Keep();
                    yield return null;
                }
                var pit = Wood.W.Pits.Near(new Vector2(at.x, at.z));
                Say(pit != null, $"{m} min: the fire has its hole");
                if (pit == null) yield break;
                var mid = Ground(new Vector3(pit.At.x, 0f, pit.At.y));
                Log($"   {m} min: hole {pit.R:0.00} m; soot past its edge: " + string.Join("  ", new[] { 0f, 0.5f, 1f, 1.5f, 2f, 2.5f }.Select(d => $"+{d:0.0} m {SootRing(mid, pit.R + d):0.00}")));
                if (m < 10) continue;
                yield return SootSights($"{m}min", mid);
                // the near rim: how much of its line is the black on the bare ground in the hole
                float bare = SnowSoot.S.onBare;
                foreach (float b in new[] { 0.5f, 0f })
                {
                    SnowSoot.S.onBare = b;
                    yield return SootSights($"rim_bare{b * 100f:0}", mid, false);
                }
                SnowSoot.S.onBare = bare;
            }
            Say(errors.Count == 0, $"errors logged: {errors.Count} {(errors.Count > 0 ? errors[0] : "")}");
        }

        // a white day at noon, and dusk (half the daylight gone): the fire from 6 m and from 3 m
        static IEnumerator SootSights(string name, Vector3 fire, bool all = true)
        {
            string to = System.Environment.GetEnvironmentVariable("GE_SOOT_OUT");
            if (string.IsNullOrEmpty(to)) yield break;
            Directory.CreateDirectory(to);
            float clock = O.Clock.T;
            O.Snow.SetWeatherNow(WeatherKind.Calm);
            var day = O.DaySettings.clock;
            foreach (string when in all ? new[] { "noon", "dusk" } : new[] { "noon" })
            {
                foreach (float m in all ? new[] { 6f, 3f } : new[] { 3f })
                {
                    O.Clock.Set(when == "noon" ? DayClock.DayS(day) * 0.5f : DayClock.DayS(day) - DayClock.TurnS(day) * 0.5f);
                    O.Move.Place(Ground(fire + Vector3.left * m), 90f);
                    O.Valley.Camera.ResetView(90f);
                    yield return Kept(2);
                    if (!Application.isBatchMode)
                    {
                        yield return Shot();
                        File.WriteAllBytes(Path.Combine(to, $"game_{name}_{when}_{m:0}m.png"), shot.EncodeToPNG());
                    }
                    SootEyes(Path.Combine(to, $"eyes_{name}_{when}_{m:0}m.png"), fire);
                }
            }
            O.Snow.SetWeatherNow(WeatherKind.Clear);
            O.Clock.Set(clock);
        }

        static void SootEyes(string file, Vector3 fire)
        {
            var cam = new GameObject("soot eyes").AddComponent<Camera>();
            cam.CopyFrom(Camera.main);
            LookTest.PostOn(cam);
            // a little before him, so his own body is not in it
            cam.transform.position = O.Valley.Player.transform.position + Vector3.up * 1.65f + Vector3.right * 0.4f;
            cam.transform.LookAt(fire);
            var rt = new RenderTexture(1280, 720, 24);
            cam.targetTexture = rt;
            cam.aspect = 1280f / 720f;
            cam.Render();
            RenderTexture.active = rt;
            var t = new Texture2D(1280, 720, TextureFormat.RGB24, false);
            t.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
            t.Apply();
            RenderTexture.active = null;
            File.WriteAllBytes(file, t.EncodeToPNG());
            cam.targetTexture = null;
            Object.Destroy(cam.gameObject);
            Object.Destroy(rt);
            Object.Destroy(t);
        }
    }
}
