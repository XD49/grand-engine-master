using System.Collections;
using System.IO;
using GE.Survival.Playground;
using GE.Survival.Playground.EditorTools;
using UnityEngine;

namespace GE.Survival.Loop.EditorTools
{
    // SMALL-DROPS-LOOK-1: the yard's patch of sticks, kindling and hand rocks from 5, 15, 30 and 60 m, at step 0, 1 and 2 from the same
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
            return open;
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
            float open = -1f;
            for (int a = 0; a < 360; a += 10)
            {
                var dir = Quaternion.Euler(0f, a, 0f) * Vector3.forward;
                float o = DsOpen(at, dir);
                if (o <= open) continue;
                open = o;
                best = dir;
            }
            Debug.Log($"LOOPC stills: seen along {best}, {open * 100f:0} of 100 of the way open");
            var follow = O.Valley.Camera;
            follow.enabled = false;
            foreach (int step in new[] { 0, 1, 2 })
            {
                HaulRules.Live.dropStep = step;
                foreach (float m in new[] { 5f, 15f, 30f, 60f })
                {
                    // he stands behind the camera, so what depends on where he is is as it would be in play
                    var eye = DsEye(at, best, m);
                    O.Move.Place(DsEye(at, best, m + 2.5f) - Vector3.up * 1.7f, 0f);
                    yield return Seconds(3f);
                    DsPicture(Path.Combine(to, $"drops_{m:00}m_step{step}.png"), eye, at + Vector3.up * 0.1f);
                    yield return null;
                }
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
