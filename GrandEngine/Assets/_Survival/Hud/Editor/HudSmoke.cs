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
    // SMOKE-COLOUR-1: one big fire at midnight from 7 m, one frozen moment, taken two ways. Pictures go to GE_SMOKE_OUT, outside git.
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
            yield return Kept(12);
            float kw = 0f;
            foreach (var g in Wood.W.Groups)
            {
                if (new Vector2(g.At.x - at.x, g.At.z - at.z).magnitude < 1.5f) kw += g.Kw;
            }
            Say(kw > 20f, $"the fire gives {kw:0.0} kW; clock {O.Clock.T:0}; the game's camera has HDR {Camera.main.allowHDR}");
            string to = System.Environment.GetEnvironmentVariable("GE_SMOKE_OUT");
            if (string.IsNullOrEmpty(to)) yield break;
            Directory.CreateDirectory(to);
            Time.timeScale = 0f;
            yield return null;
            SmokeStill(Path.Combine(to, "1_as_our_stills_are_taken.png"), at, false);
            SmokeStill(Path.Combine(to, "2_as_the_game_draws_it.png"), at, true);
            Time.timeScale = 1f;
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

        // from beside him, so his own body is not in it.
        // The camera's own buffer takes the target's format (URP, CreateRenderTextureDescriptor): into a plain picture every light is cut at 1
        // before the smoke is blended, which the game's screen does not do. asGame: the screen's HDR format, turned into a plain picture last
        static void SmokeStill(string file, Vector3 fire, bool asGame)
        {
            var cam = new GameObject("smoke still").AddComponent<Camera>();
            cam.CopyFrom(Camera.main);
            LookTest.PostOn(cam);
            cam.transform.position = O.Valley.Player.transform.position + Vector3.up * 1.65f + Vector3.right * 0.4f;
            cam.transform.LookAt(fire + Vector3.up * 1.6f);
            var plain = new RenderTexture(1280, 720, 24);
            var rt = asGame ? new RenderTexture(1280, 720, 24, RenderTextureFormat.RGB111110Float) : plain;
            cam.targetTexture = rt;
            cam.aspect = 1280f / 720f;
            cam.Render();
            if (asGame) Graphics.Blit(rt, plain);
            RenderTexture.active = plain;
            var t = new Texture2D(1280, 720, TextureFormat.RGB24, false);
            t.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
            t.Apply();
            RenderTexture.active = null;
            File.WriteAllBytes(file, t.EncodeToPNG());
            cam.targetTexture = null;
            Object.Destroy(cam.gameObject);
            if (asGame) Object.Destroy(rt);
            Object.Destroy(plain);
            Object.Destroy(t);
        }
    }
}
