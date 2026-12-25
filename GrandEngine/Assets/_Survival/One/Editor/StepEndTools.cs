using System.Collections;
using System.Collections.Generic;
using System.IO;
using GE.Survival.Core;
using GE.Survival.Snow;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.One.EditorTools
{
    // GATES-3: one drift step's end, drawn with no mark sent, some of them, all of them (the same step, camera and frozen clock).
    // The marks kept for the step's end are only the band outside the drift window (30-120 m from the player): the window's own cells
    // are marked row by row while the snow is put back, as they always were. So the picture looks at the band.
    // The old way went none -> all in one frame; the new way passes through "part". Lines start STEPEND.
    //   -batchmode -executeMethod GE.Survival.One.EditorTools.StepEndTools.Run
    public static class StepEndTools
    {
        static IEnumerator job, inner; static double t0; static string dir; static readonly List<string> errs = new List<string>();
        public static void Run()
        {
            dir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/gates3/")); Directory.CreateDirectory(dir);
            errs.Clear(); inner = null; EditorSceneManager.OpenScene(OneSceneTools.ScenePath); job = Go(); t0 = EditorApplication.timeSinceStartup;
            Application.logMessageReceived += OnLog; EditorApplication.update += Step; EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static void OnLog(string m, string s, LogType t) { if (t == LogType.Error || t == LogType.Exception || t == LogType.Assert) errs.Add(m); }
        static void End(int code)
        {
            EditorApplication.update -= Step; Application.logMessageReceived -= OnLog; Time.timeScale = 1f;
            Debug.Log($"STEPEND errors {errs.Count}{(errs.Count > 0 ? ": " + errs[0] : "")}; {(code == 0 ? "DONE" : "FAILED")}"); EditorApplication.Exit(code);
        }
        static void Step()
        {
            if (EditorApplication.timeSinceStartup - t0 > 600) { Debug.Log("STEPEND timeout"); End(1); return; }
            if (!EditorApplication.isPlaying) return;
            try
            {
                if (inner != null) { if (inner.MoveNext()) return; inner = null; }
                if (job.MoveNext()) inner = job.Current as IEnumerator; else End(errs.Count == 0 ? 0 : 1);
            }
            catch (System.Exception e) { Debug.Log("STEPEND exception " + e); End(1); }
        }
        static IEnumerator Until(System.Func<bool> ok, float maxS) { double u = EditorApplication.timeSinceStartup + maxS; while (!ok() && EditorApplication.timeSinceStartup < u) yield return null; }
        static IEnumerator Frames(int n) { int f = Time.frameCount + n; while (Time.frameCount < f) yield return null; }

        static Color32[] Shot(Camera cam, string name)
        {
            // forced for the picture only: no fog, no flakes, no text (the first set showed a grey nothing); a low side light, so 1 cm shows
            bool fog = RenderSettings.fog; RenderSettings.fog = false; var hid = new List<Behaviour>(); var hidR = new List<Renderer>();
            foreach (var c in Object.FindObjectsByType<Canvas>(FindObjectsInactive.Exclude)) if (c.enabled) { c.enabled = false; hid.Add(c); }
            foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsInactive.Exclude)) if (r.enabled && (r is ParticleSystemRenderer || r.name.ToLower().Contains("flake") || (r.sharedMaterial && r.sharedMaterial.name.ToLower().Contains("flake")))) { r.enabled = false; hidR.Add(r); }
            var rt = RenderTexture.GetTemporary(1280, 720, 24); var old = cam.targetTexture; cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
            var tex = new Texture2D(1280, 720, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0); tex.Apply();
            RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt); RenderSettings.fog = fog; foreach (var c in hid) c.enabled = true; foreach (var r in hidR) r.enabled = true;
            if (name != null) File.WriteAllBytes(dir + name + ".png", tex.EncodeToPNG()); var px = tex.GetPixels32(); Object.DestroyImmediate(tex); return px;
        }
        static string Diff(Color32[] a, Color32[] b)
        {
            int most = 0, over3 = 0, over10 = 0; double sum = 0;
            for (int k = 0; k < a.Length; k++) { int d = Mathf.Max(Mathf.Abs(a[k].r - b[k].r), Mathf.Max(Mathf.Abs(a[k].g - b[k].g), Mathf.Abs(a[k].b - b[k].b))); most = Mathf.Max(most, d); sum += d; if (d > 3) over3++; if (d > 10) over10++; }
            return $"biggest {most} of 255, mean {sum / a.Length:0.000}, {over3 * 100.0 / a.Length:0.00} % of pixels over 3, {over10 * 100.0 / a.Length:0.000} % over 10";
        }
        // the drawn chunks' shared edges: how far the two sides stand apart (a crack), by the meshes as drawn
        static string Cracks(GroundChunks ch, Vector3 at)
        {
            var side = new Dictionary<(int, int), float>(); float worst = 0f; int n = 0, over = 0; Vector3 w = default;
            for (int cz = 0; cz < ch.ChunksZ; cz++) for (int cx = 0; cx < ch.ChunksX; cx++)
            {
                var mf = ch.ChunkFilter(cx, cz); if (!mf || !mf.sharedMesh) continue; var b = mf.GetComponent<Renderer>().bounds; if ((b.ClosestPoint(at) - at).magnitude > 130f) continue;
                var vs = mf.sharedMesh.vertices; var o = mf.transform.position; float c = ch.Data.Cell; int q = ch.CellsPerChunk;
                foreach (var v in vs)
                {
                    var p = v + o; int i = Mathf.RoundToInt((p.x - ch.Data.Origin.x) / c), j = Mathf.RoundToInt((p.z - ch.Data.Origin.y) / c); if (i % q != 0 && j % q != 0) continue;
                    if (!side.TryGetValue((i, j), out float y)) { side[(i, j)] = p.y; continue; }
                    n++; float d = Mathf.Abs(y - p.y); if (d > 0.003f) over++; if (d > worst) { worst = d; w = p; }
                }
            }
            return $"edge points compared {n}, biggest gap {worst * 1000f:0.0} mm ({(w - at).magnitude:0} m away), {over} over 3 mm";
        }

        // how far the drawn chunks stand from the snow as it is now, within `r` m of `at` (points hidden under the fine trail mesh left out)
        static string Behind(GroundChunks ch, Vector3 at, float r, out Vector3 where)
        {
            float worst = 0f; int over = 0, n = 0; where = at; var d = ch.Data;
            for (int cz = 0; cz < ch.ChunksZ; cz++) for (int cx = 0; cx < ch.ChunksX; cx++)
            {
                var mf = ch.ChunkFilter(cx, cz); if (!mf || !mf.sharedMesh) continue; var b = mf.GetComponent<Renderer>().bounds; if ((b.ClosestPoint(at) - at).magnitude > r) continue; var o = mf.transform.position;
                foreach (var v in mf.sharedMesh.vertices)
                {
                    var p = v + o; var fl = p - at; fl.y = 0f; if (fl.magnitude > r) continue; int i = Mathf.RoundToInt((p.x - d.Origin.x) / d.Cell), j = Mathf.RoundToInt((p.z - d.Origin.y) / d.Cell);
                    if (!d.InRange(i, j) || (ch.HideUnder != null && ch.HideUnder(i, j))) continue; n++; float e = Mathf.Abs(p.y - d.SurfaceHeight(p.x, p.z)); if (e > 0.003f) over++; if (e > worst) { worst = e; where = p; }
                }
            }
            return $"{n} points within {r:0} m, the drawn snow at most {worst * 1000f:0.0} mm from the snow, {over} over 3 mm";
        }

        static IEnumerator Go()
        {
            OneRig o = null; yield return Until(() => (o = Object.FindAnyObjectByType<OneRig>()) != null && o.Ready, 120f);
            if (o == null || !o.Ready) { Debug.Log("STEPEND never ready"); errs.Add("not ready"); yield break; }
            yield return Frames(10); var v = o.FixedValley; var g = v.Ground; var snow = o.Snow; var f = snow.Field; var ch = v.Chunks; o.InputOn = false; o.Dig.UseInput = false; v.Input.enabled = false;
            // a trodden trail, 20 m, then a blizzard at x60 over it
            var p0 = v.Player.transform.position; Vector3 On(float x, float z) => new Vector3(x, g.SurfaceHeight(x, z), z);
            var a = On(p0.x, p0.z + 4f); var b = On(p0.x, p0.z + 24f); snow.SetWeatherNow(WeatherKind.Calm); snow.TimeScale = 1f;
            v.Player.Place(a, 0f); yield return Frames(5); o.Move.Drive("trail", new[] { a, b }, false, 60f); yield return Until(() => !o.Move.Driving, 60f); o.Move.StopDriving(); v.Input.enabled = false;
            var cam = v.Camera.Cam; v.Camera.enabled = false;
            foreach (var (kind, sc, tag) in new[] { (WeatherKind.Blizzard, 60f, "x60"), (WeatherKind.Blizzard, 1f, "x1"), (WeatherKind.Blizzard, 60f, "forced") })
            {
                Time.timeScale = 1f; snow.enabled = true; snow.SetWeatherNow(kind); snow.TimeScale = sc; float g0 = snow.GameSeconds; int s0 = snow.StepsDone; int showing = 0, frames = 0, most = 0, run = 0, seen = -1;
                double u = EditorApplication.timeSinceStartup + 8.0;
                while (EditorApplication.timeSinceStartup < u) { if (Time.frameCount != seen) { seen = Time.frameCount; frames++; if (f.Showing) { showing++; run++; most = Mathf.Max(most, run); } else run = 0; } yield return null; }
                float stepS = (snow.GameSeconds - g0) / Mathf.Max(1, snow.StepsDone - s0);
                Debug.Log($"STEPEND {tag}: {frames} frames, {snow.StepsDone - s0} steps of {stepS:0.00} game s; frames ending with marks still to send {showing}, at most {most} in a row (budget {snow.Settings.drift.sliceBudgetMs:0.0} ms)");
                yield return Until(() => !f.Stepping, 20f); snow.enabled = false; Time.timeScale = 0f; /* the clock, the flakes and the wind stand still */
                f.CatchUpSome(f.LatticeX * f.LatticeZ, 0f); yield return Until(() => ch.Waiting == 0, 30f); yield return Frames(20);
                var mid = v.Player.transform.position; int re0 = ch.RecheckPerFrame; ch.RecheckPerFrame = 0; /* forced: the chunks' own slow re-look off, so only the marks redraw */
                float dt = sc * 0.17f; if (sc > 1f) dt = Mathf.Max(dt, stepS); float fe0 = ch.RedrawFarEps;
                if (tag == "forced") { dt = 600f; ch.RedrawFarEps = ch.RedrawEps; } /* forced: ten minutes of blizzard in one step, and every chunk drawn as sharp as the ones at the player's feet */
                f.BeginStep(snow.Settings.drift, dt, snow.WindToward, snow.Weather.WindMs, snow.Weather.FallCmPerHour / 100f / 3600f, snow.Settings.drift.writeStep);
                while (!f.Showing) f.WorkStep(1); int all = f.MarksWaiting, inWin = ch.Waiting; yield return Until(() => ch.Waiting == 0, 30f); yield return Frames(20); int r0 = ch.Rebuilds; /* the window's own redraws done: what is left is the marks' */
                string near1 = Behind(ch, mid, 28f, out _), b1 = Behind(ch, mid, 130f, out var spot); var side = Vector3.Cross(Vector3.up, spot - mid); side.y = 0f; side = side.sqrMagnitude > 0.01f ? side.normalized : Vector3.right;
                cam.transform.position = On(spot.x + side.x * 10f, spot.z + side.z * 10f) + Vector3.up * 1.7f; cam.transform.LookAt(On(spot.x, spot.z));
                yield return Frames(3); Shot(cam, null); var none = Shot(cam, $"step_end_{tag}_1_none_sent"); var again = Shot(cam, null); string c1 = Cracks(ch, mid);
                /* the worst moment of the new way: some of the chunks this step moves are drawn new, their neighbours still old */
                while (f.Showing && f.MarksWaiting > all / 2 && ch.Waiting < 5) f.WorkStep(1); int left = f.MarksWaiting;
                yield return Until(() => ch.Waiting == 0, 20f); yield return Frames(20); int r1 = ch.Rebuilds; var half = Shot(cam, $"step_end_{tag}_2_part_sent"); string c2 = Cracks(ch, mid), b2 = Behind(ch, mid, 130f, out _);
                while (!f.WorkStep(1)) { }
                yield return Until(() => ch.Waiting == 0, 20f); yield return Frames(20); int r2 = ch.Rebuilds; var full = Shot(cam, $"step_end_{tag}_3_all_sent"); string c3 = Cracks(ch, mid), b3 = Behind(ch, mid, 130f, out _); ch.RecheckPerFrame = re0; ch.RedrawFarEps = fe0;
                Debug.Log($"STEPEND {tag}: one step of {dt:0.00} game s, wind {snow.Weather.WindMs:0.0} m/s: {all} marks kept for the end ({inWin} chunks of the window had been marked while the snow was put back); part = {all - left} sent, {r1 - r0} chunks redrawn; all: {r2 - r1} more");
                Debug.Log($"STEPEND {tag} picture, nothing changed (the camera's own noise): {Diff(none, again)}");
                Debug.Log($"STEPEND {tag} picture, none -> all (the old way, one frame): {Diff(none, full)}");
                Debug.Log($"STEPEND {tag} picture, none -> part: {Diff(none, half)}");
                Debug.Log($"STEPEND {tag} picture, part -> all: {Diff(half, full)}");
                Debug.Log($"STEPEND {tag} none sent, near the player: {near1}"); Debug.Log($"STEPEND {tag} none sent: {b1} (the picture looks at that place, {(spot - mid).magnitude:0} m from the player)"); Debug.Log($"STEPEND {tag} part sent: {b2}"); Debug.Log($"STEPEND {tag} all sent: {b3}");
                Debug.Log($"STEPEND {tag} chunk edges, none sent: {c1}"); Debug.Log($"STEPEND {tag} chunk edges, part sent: {c2}"); Debug.Log($"STEPEND {tag} chunk edges, all sent: {c3}");
            }
        }
    }
}
