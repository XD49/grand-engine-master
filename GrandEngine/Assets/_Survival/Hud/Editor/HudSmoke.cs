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
    // SMOKE-COLOUR-1: the proof of StillShot: a big fire at midnight and two days, each one frozen moment, the old way and the new. Pictures go to GE_SMOKE_OUT, outside git.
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
            yield return SmokePair("night_fire", at);
            // by day, no fire near: 200 m on, first a clear noon, then the white day with its falling snow
            O.Clock.Set(DayClock.DayS(day) * 0.5f);
            var on = Ground(he + new Vector3(-120f, 0f, 160f));
            O.Move.Place(on, 90f);
            yield return Kept(6);
            yield return SmokePair("day_clear", on + Vector3.right * 7f);
            O.Snow.SetWeatherNow(WeatherKind.Snowfall);
            yield return Kept(8);
            yield return SmokePair("day_snowfall", on + Vector3.right * 7f);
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

        // one frozen moment: twice straight into a plain picture (the second says what differs by itself), once by StillShot, once in a finer format.
        // From beside him, so his own body is not in it
        static IEnumerator SmokePair(string name, Vector3 look)
        {
            string to = System.Environment.GetEnvironmentVariable("GE_SMOKE_OUT");
            if (string.IsNullOrEmpty(to)) yield break;
            Directory.CreateDirectory(to);
            Time.timeScale = 0f;
            yield return null;
            var cam = new GameObject("smoke still").AddComponent<Camera>();
            cam.CopyFrom(Camera.main);
            LookTest.PostOn(cam);
            cam.transform.position = O.Valley.Player.transform.position + Vector3.up * 1.65f + Vector3.right * 0.4f;
            cam.transform.LookAt(look + Vector3.up * 1.6f);
            var plain = new RenderTexture(1280, 720, 24);
            cam.targetTexture = plain;
            cam.aspect = 1280f / 720f;
            cam.Render();
            SmokeSave(plain, Path.Combine(to, name + "_1_old_way.png"));
            cam.Render();
            SmokeSave(plain, Path.Combine(to, name + "_2_old_way_again.png"));
            StillShot.Save(cam, 1280, 720, Path.Combine(to, name + "_3_still_shot.png"));
            // a finer HDR format than the screen's: what differs from the picture before is the screen format's own rounding
            StillShot.Draw(cam, plain, RenderTextureFormat.ARGBHalf);
            SmokeSave(plain, Path.Combine(to, name + "_4_finer_hdr.png"));
            cam.targetTexture = null;
            Object.Destroy(cam.gameObject);
            Object.Destroy(plain);
            Time.timeScale = 1f;
        }
        static void SmokeSave(RenderTexture from, string file)
        {
            RenderTexture.active = from;
            var t = new Texture2D(from.width, from.height, TextureFormat.RGB24, false);
            t.ReadPixels(new Rect(0, 0, from.width, from.height), 0, 0);
            t.Apply();
            RenderTexture.active = null;
            File.WriteAllBytes(file, t.EncodeToPNG());
            Object.Destroy(t);
        }
    }
}
