using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using GE.Survival.Camp;
using GE.Survival.FireScene;
using GE.Survival.One;
using GE.Survival.Snow;
using GE.Survival.Terrain;
using GE.Survival.WeatherLook;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.LoopScene.EditorTools
{
    // FOG-CLEAR-1 (Lead 12-24): does the snow ladder's fog (2352dc6b6) hide the far light at dusk in Survival_Loop?
    // Plays Survival_Loop as he gets it, stands by the start fire and looks at the far light. At moments through dusk it stops
    // time and takes the same picture twice: the ladder's fog on (today) and off (the weather's own fog, as before that commit).
    // Then the debug key's clear midday. In a window:
    //   Unity -projectPath . -executeMethod GE.Survival.LoopScene.EditorTools.DuskFogProbe.Run -logFile <log>
    public static class DuskFogProbe
    {
        const int Wide = 1280, High = 720;
        const float PatchPx = 6f, RingPx = 45f;
        static readonly Stack<IEnumerator> jobs = new();
        static readonly StringBuilder text = new();
        static string dir;
        static double t0;

        static OneRig O => Object.FindAnyObjectByType<OneRig>();

        public static void Run()
        {
            dir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/fogclear1/"));
            Directory.CreateDirectory(dir);
            text.Clear();
            jobs.Clear();
            EditorSceneManager.OpenScene(LoopSceneTools.ScenePath);
            jobs.Push(Probe());
            t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }

        static void Step()
        {
            if (EditorApplication.timeSinceStartup - t0 > 900) { Say("STOPPED: over 900 s"); Done(1); return; }
            if (!EditorApplication.isPlaying) return;
            if (jobs.Count == 0) { Done(0); return; }
            try
            {
                var top = jobs.Peek();
                if (!top.MoveNext()) jobs.Pop();
                else if (top.Current is IEnumerator inner) jobs.Push(inner);
            }
            catch (System.Exception e) { Say("STOPPED: " + e); Done(1); }
        }

        static void Done(int code)
        {
            EditorApplication.update -= Step;
            Time.timeScale = 1f;
            File.WriteAllText(dir + "dusk_probe.txt", text.ToString());
            EditorApplication.Exit(code);
        }

        static void Say(string s) { text.AppendLine(s); Debug.Log("DUSKFOG " + s); }
        static IEnumerator Frames(int n) { for (int i = 0; i < n; i++) yield return null; }
        static IEnumerator Seconds(float s) { float until = Time.time + s; while (Time.time < until) yield return null; }

        static IEnumerator Probe()
        {
            Expedition ex = null;
            NightScene night = null;
            while (O == null || !O.Ready || (night = Object.FindAnyObjectByType<NightScene>()) == null
                   || (ex = Object.FindAnyObjectByType<Expedition>()) == null || ex.LightAt == Vector3.zero) yield return null;
            var ladder = Object.FindAnyObjectByType<SnowIntensity>();
            var day = Object.FindAnyObjectByType<DayLook>();
            var veil = Object.FindAnyObjectByType<DayFog>();
            var cold = Object.FindAnyObjectByType<ColdBody>();
            // he would freeze while the probe waits
            if (cold) cold.enabled = false;
            yield return Seconds(4f);

            var view = O.Valley.Camera;
            var cam = view.Cam;
            view.enabled = false;
            var fire = night.Camp;
            var to = ex.LightAt - fire;
            to.y = 0f;
            var eye = fire + to.normalized * 2.5f;
            eye.y = O.Valley.Ground.SurfaceHeight(eye.x, eye.z) + 1.7f;
            cam.transform.position = eye;
            cam.transform.LookAt(ex.LightAt + Vector3.up * 3f);
            Say($"Survival_Loop, from the start fire to the far light {to.magnitude:0} m away. ladder fog on = today, off = the weather's own fog, as before 2352dc6b6");

            var clock = O.Clock;
            float dayS = DayClock.DayS(clock.S), turnS = DayClock.TurnS(clock.S);
            // the light turns over turnS and his dusk begins half way through it
            float duskAt = dayS - turnS * 0.5f;
            clock.Set(duskAt - 15f);
            yield return Seconds(1f);
            foreach (float into in new[] { -12f, 3f, 10f, 20f, 60f, 120f, 170f, 230f })
            {
                while (clock.T < duskAt + into) yield return null;
                yield return LightIsOn(ex);
                yield return Pair($"dusk_{into:+000;-000}s", $"{into:+0;-0} s from the start of dusk", ex, night, ladder, day, veil, cam);
            }

            // the debug key's clear midday
            clock.Set(dayS * 0.5f);
            yield return Seconds(8f);
            O.Snow.SetWeatherNow(WeatherKind.Clear);
            yield return Frames(3);
            Say($"clear midday by the debug key: 3 frames after the key the weather is {O.Snow.Weather.Kind}");
            yield return Pair("midday_clear_at_once", "clear midday, at once after the key", ex, night, ladder, day, veil, cam);
            yield return Seconds(20f);
            Say($"20 s after the key the weather is {O.Snow.Weather.Kind}");
            yield return Pair("midday_clear_20s", "clear midday, 20 s after the key", ex, night, ladder, day, veil, cam);
        }

        // it blinks: wait for its bright part (by day it is off: go on after one blink)
        static IEnumerator LightIsOn(Expedition ex)
        {
            float give = Time.time + 6f, best = 0f;
            while (Time.time < give)
            {
                best = Mathf.Max(best, ex.GlowA);
                if (Time.time > give - 3f && ex.GlowA > 0.02f && ex.GlowA > best * 0.97f) yield break;
                yield return null;
            }
        }

        static IEnumerator Pair(string file, string what, Expedition ex, NightScene night, SnowIntensity ladder, DayLook day, DayFog veil, Camera cam)
        {
            float speed = Time.timeScale;
            Time.timeScale = 0f;
            Say("");
            Say($"{what}: clock {O.Clock.Face}, {night.Phase}, weather {O.Snow.Weather.Kind}, night look {(LookTest.I ? LookTest.I.Weight : -1f):0.00}, far light {ex.GlowA:0.00} of full, ladder {ladder.Value:0.00}");
            var shots = new Color32[2][];
            for (int i = 0; i < 2; i++)
            {
                ladder.FogOn = i == 0;
                yield return Frames(3);
                string name = i == 0 ? "today" : "before";
                shots[i] = Shoot(cam, dir + file + "_" + name + ".png");
                string fog = RenderSettings.fogMode == FogMode.Linear
                    ? $"{RenderSettings.fogStartDistance:0}-{RenderSettings.fogEndDistance:0} m"
                    : $"{RenderSettings.fogMode} {RenderSettings.fogDensity:0.0000} (half gone at {Mathf.Sqrt(Mathf.Log(2f)) / Mathf.Max(1e-5f, RenderSettings.fogDensity):0} m)";
                var (light, round) = LightOver(cam, ex.LightAt, shots[i]);
                Say($"  {name,-6} ladder asks {(i == 0 ? $"{ladder.FogEnd:0} m" : "nothing")}; drawn fog {fog}, far clip {cam.farClipPlane:0} m, veil {(veil && veil.On ? $"on, scale {veil.Scale:0.00}" : "off")}; the far light {light:0} of 255 over {round:0} round it");
            }
            ladder.FogOn = true;
            int most = 0;
            long sum = 0;
            for (int p = 0; p < shots[0].Length; p++)
            {
                int d = Mathf.Abs(Grey(shots[0][p]) - Grey(shots[1][p]));
                most = Mathf.Max(most, d);
                sum += d;
            }
            Say($"  the two pictures differ by {(double)sum / shots[0].Length:0.00} of 255 on average, {most} at most");
            yield return null;
            Time.timeScale = speed;
        }

        static int Grey(Color32 c) => (c.r * 54 + c.g * 183 + c.b * 19) >> 8;

        // the brightest spot at the light, and the mean of the ring round it
        static (float light, float round) LightOver(Camera cam, Vector3 foot, Color32[] px)
        {
            var glow = GameObject.Find("glow (no fog)");
            var at = cam.WorldToViewportPoint(glow ? glow.transform.position : foot + Vector3.up * 3f);
            int cx = Mathf.RoundToInt(at.x * Wide), cy = Mathf.RoundToInt(at.y * High), most = 0, n = 0;
            float ring = 0f;
            int r = Mathf.CeilToInt(RingPx);
            for (int y = -r; y <= r; y++)
                for (int x = -r; x <= r; x++)
                {
                    int px0 = cx + x, py0 = cy + y;
                    if (px0 < 0 || py0 < 0 || px0 >= Wide || py0 >= High) continue;
                    float d = Mathf.Sqrt(x * x + y * y);
                    int g = Grey(px[py0 * Wide + px0]);
                    if (d <= PatchPx) most = Mathf.Max(most, g);
                    else if (d > RingPx * 0.7f && d <= RingPx) { ring += g; n++; }
                }
            return (most, n > 0 ? ring / n : 0f);
        }

        static Color32[] Shoot(Camera cam, string path)
        {
            var rt = RenderTexture.GetTemporary(Wide, High, 24);
            var old = cam.targetTexture;
            cam.targetTexture = rt;
            cam.Render();
            RenderTexture.active = rt;
            var tex = new Texture2D(Wide, High, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, Wide, High), 0, 0);
            tex.Apply();
            RenderTexture.active = null;
            cam.targetTexture = old;
            RenderTexture.ReleaseTemporary(rt);
            File.WriteAllBytes(path, tex.EncodeToPNG());
            var px = tex.GetPixels32();
            Object.DestroyImmediate(tex);
            return px;
        }
    }
}
