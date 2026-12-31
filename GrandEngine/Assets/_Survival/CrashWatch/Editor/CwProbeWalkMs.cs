using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GE.Survival.Snow;
using UnityEngine;

namespace GE.Survival.CrashWatch.EditorTools
{
    // WALK-MS-1 (Coder 5): what a frame costs while he goes through the forest, with a drawn 1920x1080 picture: -cw31 -cw38 -cwWalkMs -cwSeed 1.
    // The same line at the same speed each time, so runs with different -mySwitches files can be laid side by side. No pass mark.
    // FORCED: midday, calm, no machines, he is moved along the line (no key), kept warm.
    public static partial class CwProbe
    {
        static bool CwWalkMs => Arg("-cwWalkMs");

        static IEnumerator WalkMsRun()
        {
            Say($"=== WALK-MS-1, seed {T.Seed} ===");
            float tw = Time.realtimeSinceStartup;
            while (CrashWatchRestart.KeysDead && Time.realtimeSinceStartup - tw < 180f) yield return null;
            CrashWatchPatrol.ProbeHold = true;
            O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 12f)); O.Clock.Paused = true;
            O.Snow.SetWeatherNow(WeatherKind.Calm);
            QualitySettings.vSyncCount = 0; Application.targetFrameRate = -1; Time.captureFramerate = 0;
            var cold = Object.FindAnyObjectByType<GE.Survival.FireScene.ColdBody>();
            var cam = Cam(); var old = cam.targetTexture;
            var rt = new RenderTexture(1920, 1080, 24, RenderTextureFormat.RGB111110Float); cam.targetTexture = rt;
            var forest = T.Gen.Valley.Forest;
            var from = new Vector2(T.Player.transform.position.x, T.Player.transform.position.z);
            var way = ((forest != null ? forest.Centre : from + Vector2.up * 300f) - from).normalized;
            Check22(forest != null, $"a forest on this land; the line goes from {from} along {way}, {rt.width}x{rt.height} drawn on {SystemInfo.graphicsDeviceName}");
            float yaw = Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg;
            void Put(float m)
            {
                var at = from + way * m;
                T.Player.Teleport(new Vector3(at.x, T.Player.SupportHeight(at.x, at.y) + 0.1f, at.y), yaw);
                T.Player.Controller.Move(Vector3.down * 0.3f);
                T.Camera.Yaw = yaw; T.Camera.Pitch = 8f;
                if (cold) cold.Warmth = 100f;
                if (CrashWatchPatrol.I && CrashWatchPatrol.I.Swarm && CrashWatchPatrol.I.Swarm.Alive > 0) CrashWatchPatrol.I.Swarm.Clear();
            }
            IEnumerator Leg(string name, float seconds, float start, float speed)
            {
                Put(start);
                float settle = Time.realtimeSinceStartup + 8f; while (Time.realtimeSinceStartup < settle) { Put(start); yield return null; }
                var ms = new List<float>(); float t0 = Time.realtimeSinceStartup, s;
                while ((s = Time.realtimeSinceStartup - t0) < seconds) { Put(start + s * speed); yield return null; ms.Add(Time.unscaledDeltaTime * 1000f); }
                ms.Sort();
                Say($"  WALKMS {name}: mean {ms.Average():0.00} ms, middle {ms[ms.Count / 2]:0.00}, 95 of 100 under {ms[(int)(ms.Count * 0.95f)]:0.0}, slowest {ms[ms.Count - 1]:0}, frames {ms.Count}, over 50 ms {ms.Count(m => m > 50f)}");
            }
            yield return Leg("standing", 10f, 40f, 0f);
            yield return Leg("walk first time", 40f, 40f, 5f);
            yield return Leg("walk again", 40f, 40f, 5f);
            // proof that the picture was really drawn
            RenderTexture.active = rt; var tex = new Texture2D(1920, 1080, TextureFormat.RGBAFloat, false); tex.ReadPixels(new Rect(0, 0, 1920, 1080), 0, 0); RenderTexture.active = null;
            float lo = 9f, hi = 0f; foreach (var c in tex.GetPixels32()) { float g = c.g / 255f; lo = Mathf.Min(lo, g); hi = Mathf.Max(hi, g); }
            Check22(hi - lo > 0.2f, $"the picture is drawn: from {lo:0.00} to {hi:0.00} bright");
            Object.DestroyImmediate(tex); cam.targetTexture = old; rt.Release();
        }
    }
}
