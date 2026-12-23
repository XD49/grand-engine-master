using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Core.EditorTools
{
    // PART-REDRAW, looks: plays a world, and over real frames walks footprints, digs, packs and snows ahead of the camera. Then, in ONE editor step (no frame of drift or
    // light between them), a picture as drawn in parts, a picture with every piece drawn whole again, and the pixels that differ.
    //   -batchmode -executeMethod GE.Survival.Core.EditorTools.GroundLookGate.Run   (no -quit, no -nographics)   LOOK_SCENE=<scene path>  LOOK_OUT=<folder>
    public static class GroundLookGate
    {
        static string outDir, name; static double t0; static int step, ready; static Vector3 at, along; static GroundChunks ch; static SnowPrints pr; static int parts0;

        public static void Run()
        {
            string scene = System.Environment.GetEnvironmentVariable("LOOK_SCENE"); outDir = System.Environment.GetEnvironmentVariable("LOOK_OUT");
            Directory.CreateDirectory(outDir); name = Path.GetFileNameWithoutExtension(scene); step = ready = 0; t0 = EditorApplication.timeSinceStartup;
            EditorSceneManager.OpenScene(scene); EditorApplication.update += Tick; EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static void Say(string s) { Debug.Log("GROUNDLOOK " + s); File.AppendAllText(outDir + "/looks.txt", s + "\n"); }
        static void End(int code) { EditorApplication.update -= Tick; EditorApplication.Exit(code); }
        static void Tick()
        {
            if (EditorApplication.timeSinceStartup - t0 > 500) { Say(name + ": FAILED, timed out"); End(2); return; }
            if (!EditorApplication.isPlaying) return;
            try { Work(); } catch (System.Exception e) { Say(name + ": FAILED " + e); End(3); }
        }
        static void Work()
        {
            var cam = Camera.main;
            if (!ch || !pr) { foreach (var c in Object.FindObjectsByType<GroundChunks>()) if (c.Data != null) ch = c; foreach (var p in Object.FindObjectsByType<SnowPrints>()) if (p.Data != null && ch && p.Data == ch.Data) pr = p; }
            if (!ch || !pr || !cam || Time.timeSinceLevelLoad < 6f || ready++ < 120) return;
            var g = ch.Data;
            if (step == 0)
            {
                // the nearest place round the camera with snow to mark: a 6 x 5 m patch
                float best = -1f; var o = cam.transform.position;
                for (float r = 2f; r < 30f && best < 0.2f; r += 2f) for (int k = 0; k < 16; k++)
                {
                    float x = o.x + Mathf.Cos(k * 0.3927f) * r, z = o.z + Mathf.Sin(k * 0.3927f) * r; if (!g.Contains(x - 5f, z - 5f) || !g.Contains(x + 5f, z + 5f)) continue;
                    float least = 9f; for (int a = -3; a <= 3; a += 3) for (int b = -3; b <= 3; b += 3) { g.Nearest(x + a, z + b, out int i, out int j); least = Mathf.Min(least, g.SnowAt(i, j)); }
                    if (least > best) { best = least; at = new Vector3(x, 0f, z); }
                }
                along = Vector3.right; parts0 = ch.PartRebuilds; Say($"{name}: at {at.x:0},{at.z:0}, least snow {best * 100f:0} cm");
            }
            if (step < 90)
            {
                // a print every third frame, as MovePack and the feet write them; a hole dug scoop by scoop; a packed patch; snow thrown on a heap
                float t = step / 90f; var p = at + along * (t * 6f - 3f) + Vector3.forward * (step / 3 % 2 == 0 ? 0.15f : -0.15f);
                if (step % 3 == 0) { float s = g.SurfaceHeight(p.x, p.z); pr.PressSole(p, along, 0.16f, 0.07f, s - 0.15f); g.Nearest(p.x, p.z, out int i, out int j); g.PackSnow(i, j, g.LooseAt(i, j) * 0.5f, 0.5f); }
                if (step % 6 == 1) { g.Nearest(at.x - 1f + step % 5 * 0.4f, at.z + 1.8f + step % 7 * 0.15f, out int i, out int j); g.ChangeGround(i, j, -0.12f); g.AddSnow(i, j, -0.1f); }
                if (step % 6 == 3) { g.Nearest(at.x + 1.5f + step % 4 * 0.4f, at.z + 1.5f + step % 5 * 0.3f, out int i, out int j); g.AddSnow(i, j, 0.12f); }
                if (step % 6 == 5) { g.Nearest(at.x - 2f + step % 5 * 0.5f, at.z - 1.5f, out int i, out int j); g.ShiftSnow(i, j, -g.LooseAt(i, j), g.LooseAt(i, j) * 0.5f); }
                step++; return;
            }
            if (step++ < 100) return;
            int made = ch.PartRebuilds - parts0; ch.Flush(); pr.Flush();
            var eye = new GameObject("look").AddComponent<Camera>(); eye.CopyFrom(cam); eye.enabled = false;
            float y = g.SurfaceHeight(at.x, at.z); int bad = 0;
            foreach (var (tag, from, to) in new[] { ("near", new Vector3(-1f, 2.2f, -4f), new Vector3(0f, 0f, 0.4f)), ("top", new Vector3(0f, 7f, -1f), Vector3.zero), ("low", new Vector3(-6f, 0.9f, 0.5f), new Vector3(0f, 0f, 0.6f)) })
            {
                eye.transform.position = at + new Vector3(0f, y, 0f) + from; eye.transform.LookAt(at + new Vector3(0f, y, 0f) + to);
                Shot(eye, null); var again = Shot(eye, null); var part = Shot(eye, tag + "_part");
                GroundChunks.WholePieces = true;
                float eps = ch.RedrawEps; ch.RedrawEps = 0f; g.MarkSnowChanged(0, 0, g.Nx - 1, g.Nz - 1); ch.Flush(); pr.Flush(); ch.RedrawEps = eps;
                var whole = Shot(eye, tag + "_whole"); GroundChunks.WholePieces = false;
                Count(again, part, out int n0, out int w0); Count(part, whole, out int n1, out int w1); if (w1 > w0 + 4) bad++;
                Say($"   {tag}: {n1} pixels differ, by {w1}/255 at most (the same picture taken twice: {n0}, {w0}/255)");
            }
            Say($"{name}: {(bad == 0 && made > 0 ? "same" : "DIFFERENT or nothing redrawn in part")}, {made} part redraws"); End(bad == 0 && made > 0 ? 0 : 1);
        }
        static Color32[] Shot(Camera c, string tag)
        {
            var rt = RenderTexture.GetTemporary(1280, 720, 24); c.targetTexture = rt; c.Render(); RenderTexture.active = rt;
            var t = new Texture2D(1280, 720, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0); t.Apply(); RenderTexture.active = null; c.targetTexture = null; RenderTexture.ReleaseTemporary(rt);
            if (tag != null) File.WriteAllBytes($"{outDir}/{name}_{tag}.png", t.EncodeToPNG());
            var px = t.GetPixels32(); Object.DestroyImmediate(t); return px;
        }
        static void Count(Color32[] a, Color32[] b, out int n, out int worst)
        {
            n = worst = 0;
            for (int k = 0; k < a.Length; k++) { int d = Mathf.Max(Mathf.Abs(a[k].r - b[k].r), Mathf.Max(Mathf.Abs(a[k].g - b[k].g), Mathf.Abs(a[k].b - b[k].b))); if (d > 0) n++; worst = Mathf.Max(worst, d); }
        }
    }
}
