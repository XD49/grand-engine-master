using System.Collections;
using System.IO;
using GE.Survival.Core;
using GE.Survival.CrashWatch;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Loop.EditorTools;
using GE.Survival.One;
using GE.Survival.Snow;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Hud.EditorTools
{
    // SMOKE-COLOUR-1: one big fire at midnight from 7 m, fire.smoke_keeps_hue off, then on. Pictures go to GE_SMOKE_OUT, outside git.
    // Each state burns 12 s first: a puff keeps the colour it was born with for its whole life.
    // FORCED: 7 branches laid alight (the forest try's fire), he is kept well, clear weather, no machines.
    public static partial class HudGate
    {
        public static void Smoke()
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            System.Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            Begin("smoke_hue.txt", RunSmoke());
        }

        static IEnumerator RunSmoke()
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
            Say(!SmokeLight.KeepsHue, "the switch is off as Play starts");
            keepWell = true;
            foreach (var l in Object.FindObjectsByType<GE.Survival.Swarm.SwarmLife>(FindObjectsSortMode.None)) l.enabled = false;
            foreach (var d in Object.FindObjectsByType<CrashWatchDeath>(FindObjectsSortMode.None)) d.enabled = false;
            O.Snow.SetWeatherNow(WeatherKind.Clear);
            var day = O.DaySettings.clock;
            O.Clock.Set(DayClock.DayS(day) + DayClock.NightS(day) * 0.5f);
            var he = Ground(O.Valley.Player.transform.position + new Vector3(60f, 0f, -30f));
            O.Move.Place(he, 90f);
            yield return Kept(4);
            var at = Ground(he + Vector3.right * 7f);
            SmokeFire(at);
            foreach (bool on in new[] { false, true })
            {
                SmokeLight.KeepsHue = on;
                yield return Kept(12);
                float kw = 0f;
                foreach (var g in Wood.W.Groups)
                {
                    if (new Vector2(g.At.x - at.x, g.At.z - at.z).magnitude < 1.5f) kw += g.Kw;
                }
                var air = RenderSettings.fogColor;
                Say(kw > 20f, $"{(on ? "on" : "off")}: the fire gives {kw:0.0} kW; night air {air.r:0.000} {air.g:0.000} {air.b:0.000}; clock {O.Clock.T:0}");
                string to = System.Environment.GetEnvironmentVariable("GE_SMOKE_OUT");
                if (string.IsNullOrEmpty(to)) continue;
                Directory.CreateDirectory(to);
                SmokeStill(Path.Combine(to, on ? "2_switch_on.png" : "1_switch_off.png"), at);
            }
            SmokeLight.KeepsHue = false;
            Say(errors.Count == 0, $"errors logged: {errors.Count} {(errors.Count > 0 ? errors[0] : "")}");
        }

        static void SmokeFire(Vector3 at)
        {
            for (int k = 0; k < 7; k++)
            {
                bool low = k < 4;
                var dir = low ? Vector3.forward : Vector3.right;
                var off = (low ? Vector3.right * (k - 1.5f) : Vector3.forward * (k - 5f)) * 0.16f;
                var w = Wood.W.MakeOf("branch", low ? 8f : 5f, 0.8f, 0.1f, at, at + dir * 0.8f);
                Wood.W.Pieces.Add(w);
                Wood.PlaceAt(w, at + off, dir, false);
                for (int i = 0; i < w.S.Length; i++)
                {
                    var g = w.S[i];
                    g.Heat = 1f;
                    g.Charred = true;
                    g.S = SegState.Burning;
                    w.S[i] = g;
                }
            }
        }

        // from beside him, so his own body is not in it
        static void SmokeStill(string file, Vector3 fire)
        {
            var cam = new GameObject("smoke still").AddComponent<Camera>();
            cam.CopyFrom(Camera.main);
            LookTest.PostOn(cam);
            cam.transform.position = O.Valley.Player.transform.position + Vector3.up * 1.65f + Vector3.right * 0.4f;
            cam.transform.LookAt(fire + Vector3.up * 1.6f);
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
