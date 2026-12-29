using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.CrashWatch;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.One;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Hud.EditorTools
{
    // SMALL-DROPS-LOOK-1 in the play world, seed 1: sticks that lie there by themselves, by day, from 15 m; as the sheet has them and thin.
    // Pictures go to the folder in GE_DROPS_OUT, outside the repository.
    public static partial class HudGate
    {
        public static void Sticks()
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            System.Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            Begin("sticks_play_world.txt", RunSticks());
        }

        static bool Loose(WoodPiece p) => (p.Kind == "stick" || p.Kind == "twig") && !p.AnyHot;
        static IEnumerator RunSticks()
        {
            yield return Play(true);
            yield return Until(() =>
            {
                O = Object.FindAnyObjectByType<OneRig>();
                Wood = Object.FindAnyObjectByType<WoodFireRig>();
                Cold = Object.FindAnyObjectByType<ColdBody>();
                return O && O.Ready && Wood && Wood.Ready && CrashWatchRig.I && CrashWatchRig.I.HullNightLaid;
            }, 400);
            GateInput.Begin();
            while (CrashWatchRestart.BlackUp) yield return null;
            yield return Wait(12);
            keepWell = true;
            foreach (var l in Object.FindObjectsByType<GE.Survival.Swarm.SwarmLife>(FindObjectsSortMode.None)) l.enabled = false;
            foreach (var d in Object.FindObjectsByType<CrashWatchDeath>(FindObjectsSortMode.None)) d.enabled = false;
            var rules = HaulRules.Live;
            Say(rules.fatStick == 1.6f && rules.fatKindling == 1.6f && rules.fatStone == 1f, $"the play world's sheet: sticks x{rules.fatStick}, kindling x{rules.fatKindling}, hand stones x{rules.fatStone}");
            O.Clock.Paused = true;
            O.Clock.Set(DayClock.DayS(O.Clock.S) * 0.5f);
            O.SetWeatherNow(GE.Survival.Snow.WeatherKind.Snowfall);
            var hull = CrashWatchRig.I.HullFireAt;
            var all = Wood.W.Pieces.Where(Loose).ToList();
            Log($"{all.Count} cold sticks and kindling pieces lie in the world");
            var one = all.First(p => p.Kind == "stick");
            float cmFat = WoodFireRig.VisR(one) * 200f;
            var views = new List<(Vector3 at, Vector3 eye, int n, float score)>();
            foreach (var p in all)
            {
                var at = p.Mid;
                float far = new Vector2(at.x - hull.x, at.z - hull.z).magnitude;
                if (far > 300f || views.Any(v => (v.at - at).magnitude < 15f)) continue;
                int n = all.Count(q => (q.Mid - at).magnitude < 4f);
                float bestS = 1e9f;
                Vector3 best = default;
                for (int a = 0; a < 360; a += 20)
                {
                    var eye = Ground(at + Quaternion.Euler(0f, a, 0f) * Vector3.forward * 15f) + Vector3.up * 1.7f;
                    if (Physics.Linecast(eye, at + Vector3.up * 0.4f, ~0, QueryTriggerInteraction.Ignore)) continue;
                    float s = Mathf.Abs(eye.y - 1.7f - at.y);
                    if (s >= bestS) continue;
                    bestS = s;
                    best = eye;
                }
                if (bestS < 3f) views.Add((at, best, n, n - bestS));
            }
            var follow = O.Valley.Camera;
            int k = 0;
            rules.fatStick = 1f;
            yield return Wait(1);
            float cmThin = WoodFireRig.VisR(one) * 200f;
            rules.fatStick = 1.6f;
            yield return Wait(1);
            Say(Mathf.Abs(cmFat / cmThin - 1.6f) < 0.01f, $"a stick in the play world is drawn {cmFat:0.0} cm thick, {cmThin:0.0} cm at x1");
            foreach (var v in views.OrderByDescending(v => v.score).Take(4))
            {
                var back = v.eye + (v.eye - v.at).normalized * 6f;
                O.Move.Place(Ground(back), 0f);
                yield return Wait(k == 0 ? 60 : 12);
                follow.enabled = false;
                foreach (float fat in new[] { 1.6f, 1f })
                {
                    rules.fatStick = fat;
                    rules.fatKindling = fat;
                    yield return Wait(4);
                    DropsShot($"play_day_15m_{k}_x{fat:0.0}.png", v.eye, v.at);
                }
                rules.fatStick = 1.6f;
                rules.fatKindling = 1.6f;
                follow.enabled = true;
                Log($"view {k}: {v.n} pieces within 4 m of {v.at}, seen from {v.eye}");
                k++;
            }
            keepWell = false;
            Say(k > 0, $"{k} views taken");
            Say(errors.Count == 0, $"errors logged: {errors.Count} {(errors.Count > 0 ? errors[0] : "")}");
        }
        static void DropsShot(string name, Vector3 eye, Vector3 look)
        {
            string to = System.Environment.GetEnvironmentVariable("GE_DROPS_OUT");
            if (string.IsNullOrEmpty(to) || SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) return;
            Directory.CreateDirectory(to);
            var cam = O.Valley.Camera.Cam;
            cam.transform.position = eye;
            cam.transform.LookAt(look);
            var rt = RenderTexture.GetTemporary(1920, 1080, 24);
            var was = cam.targetTexture;
            cam.targetTexture = rt;
            cam.Render();
            cam.targetTexture = was;
            RenderTexture.active = rt;
            var tex = new Texture2D(1920, 1080, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, 1920, 1080), 0, 0);
            RenderTexture.active = null;
            RenderTexture.ReleaseTemporary(rt);
            File.WriteAllBytes(Path.Combine(to, name), tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
        }
    }
}
