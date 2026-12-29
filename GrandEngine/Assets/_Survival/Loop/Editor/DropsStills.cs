using System.Collections;
using System.IO;
using GE.Survival.Fire;
using GE.Survival.Playground;
using GE.Survival.Playground.EditorTools;
using UnityEngine;

namespace GE.Survival.Loop.EditorTools
{
    // SMALL-DROPS-LOOK-1: the yard's patch of sticks, kindling and hand rocks from 5, 15, 30 and 60 m, thin (0) and as it is (1) from the same
    // spots, then the frames of a walk up to it. Needs the graphics card (-batchmode WITHOUT -nographics); it opens no window.
    //   GE_DROPS_OUT = the folder the pictures go to (outside the repository)
    public static partial class LoopTools
    {
        public static void DropsStills() => GateGo(DropsStillsRun(), PlaygroundTools.ScenePath, () =>
        {
            System.Environment.SetEnvironmentVariable(HaulYard.OffKey, "on");
            PlaygroundTools.MakeScene();
        });

        static Vector3 DsEye(Vector3 at, Vector3 dir, float m)
        {
            var p = at + dir * m;
            p.y = O.Valley.Ground.SurfaceHeight(p.x, p.z) + 1.7f;
            return p;
        }
        // how much of the way to the patch is open, from 0 to 1
        static float DsOpen(Vector3 at, Vector3 dir)
        {
            float open = 0f;
            foreach (float m in new[] { 5f, 15f, 30f, 45f, 60f })
            {
                var eye = DsEye(at, dir, m);
                var to = at + Vector3.up * 0.3f;
                bool clear = !Physics.Raycast(eye, (to - eye).normalized, (to - eye).magnitude - 0.5f, ~0, QueryTriggerInteraction.Ignore);
                for (float k = 0.05f; k < 0.95f && clear; k += 0.05f)
                {
                    var p = Vector3.Lerp(eye, to, k);
                    clear = p.y > O.Valley.Ground.SurfaceHeight(p.x, p.z) + 0.05f;
                }
                if (clear) open += 0.2f;
            }
            // the eye stays on the patch's own level: no picture from a ramp or a rock, none past the land's edge
            float worst = 0f;
            for (float m = 2f; m <= 63f; m += 1f)
            {
                foreach (float side in new[] { -3f, 0f, 3f })
                {
                    var p = at + dir * m + Vector3.Cross(Vector3.up, dir) * side;
                    if (!Physics.Raycast(p + Vector3.up * 30f, Vector3.down, out var hit, 60f, ~0, QueryTriggerInteraction.Ignore)) worst = 9f;
                    else worst = Mathf.Max(worst, Mathf.Abs(hit.point.y - at.y));
                }
            }
            return open - worst;
        }
        static void DsPicture(string path, Vector3 eye, Vector3 look)
        {
            if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) return;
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
            tex.Apply();
            RenderTexture.active = null;
            RenderTexture.ReleaseTemporary(rt);
            File.WriteAllBytes(path, path.EndsWith(".jpg") ? tex.EncodeToJPG(95) : tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
        }
        // the approved look: the white day with falling snow and its fog, or the same at night
        static void DsLight(PlaygroundWorld pw, bool night)
        {
            pw.Held = false;
            var cold = Object.FindAnyObjectByType<GE.Survival.FireScene.ColdBody>();
            if (cold) cold.Hold = true;
            var c = O.Clock;
            float day = GE.Survival.One.DayClock.DayS(c.S);
            c.Paused = true;
            c.Set(night ? day + GE.Survival.One.DayClock.NightS(c.S) * 0.5f : day * 0.5f);
            O.SetWeatherNow(GE.Survival.Snow.WeatherKind.Snowfall);
        }
        // at night there is nothing to see without a light: a fire beside the patch, as he would have one
        static IEnumerator DsFire(Vector3 c)
        {
            c.y = O.Valley.Ground.SurfaceHeight(c.x, c.z) + 0.05f;
            string[] lay = { "twig", "twig", "twig", "twig", "stick", "stick", "stick", "branch", "branch", "log", "log", "log" };
            WoodPiece first = null;
            for (int k = 0; k < lay.Length; k++)
            {
                var d = Quaternion.Euler(0f, 37f * k, 0f) * Vector3.forward * (0.12f + 0.02f * k);
                var up = Vector3.up * 0.04f * k;
                var p = W.W.Make(lay[k], 0.12f, c - d + up, c + d + up);
                W.W.Pieces.Add(p);
                first ??= p;
            }
            Debug.Log($"LOOPC stills: the fire at {c}: {W.W.Light(first, first.Mid, true)}");
            yield return Seconds(45f);
        }
        static IEnumerator DropsStillsRun()
        {
            HaulYard yard = null;
            PlaygroundWorld pw = null;
            float t = Time.time;
            while (Time.time - t < 120f)
            {
                pw = Object.FindAnyObjectByType<PlaygroundWorld>();
                yard = Object.FindAnyObjectByType<HaulYard>();
                if (W != null && W.Ready && pw && pw.Started && pw.Relaid >= 3 && yard && yard.Laid && Time.time - t > 6f) break;
                yield return null;
            }
            string to = System.Environment.GetEnvironmentVariable("GE_DROPS_OUT");
            Check(yard && yard.Laid && !string.IsNullOrEmpty(to), $"stills: the yard is up, the folder is named ({to})");
            if (!yard || !yard.Laid || string.IsNullOrEmpty(to))
            {
                Done();
                yield break;
            }
            Directory.CreateDirectory(to);
            HwPumpOn();
            Time.captureFramerate = 30;
            var at = yard.Patch;
            var best = Vector3.forward;
            float open = -99f;
            for (int a = 0; a < 360; a += 10)
            {
                var dir = Quaternion.Euler(0f, a, 0f) * Vector3.forward;
                float o = DsOpen(at, dir);
                if (o <= open) continue;
                open = o;
                best = dir;
            }
            Debug.Log($"LOOPC stills: seen along {best}, score {open:0.00} (1 = open and level all the way)");
            var follow = O.Valley.Camera;
            follow.enabled = false;
            foreach (bool night in new[] { false, true })
            foreach (int step in new[] { 0, 1 })
            {
                DsLight(pw, night);
                // the fog and the falling snow come in by themselves
                if (step == 0) yield return Seconds(60f);
                if (night && step == 0) yield return DsFire(at + Vector3.Cross(Vector3.up, best) * 5.5f);
                HaulRules.Live.fatStick = step == 0 ? 1f : 1.6f;
                HaulRules.Live.fatKindling = HaulRules.Live.fatStick;
                foreach (float m in new[] { 5f, 15f, 30f, 60f })
                {
                    // he stands behind the camera, so what depends on where he is is as it would be in play
                    var eye = DsEye(at, best, m);
                    O.Move.Place(DsEye(at, best, m + 2.5f) - Vector3.up * 1.7f, 0f);
                    yield return Seconds(3f);
                    DsPicture(Path.Combine(to, $"drops_{(night ? "night" : "day")}_{m:00}m_step{step}.png"), eye, at + Vector3.up * 0.1f);
                    yield return null;
                }
                if (night) continue;
                string frames = Path.Combine(to, $"walk_step{step}");
                Directory.CreateDirectory(frames);
                int n = 0;
                for (float m = 60f; m > 4f; m -= 4.5f / 30f)
                {
                    if (n % 30 == 0) O.Move.Place(DsEye(at, best, m + 2.5f) - Vector3.up * 1.7f, 0f);
                    DsPicture(Path.Combine(frames, $"f{n:0000}.jpg"), DsEye(at, best, m), at + Vector3.up * 0.1f);
                    n++;
                    yield return null;
                }
                Debug.Log($"LOOPC stills: step {step} done, {n} frames");
            }
            Time.captureFramerate = 0;
            follow.enabled = true;
            Done();
        }
    }
}
