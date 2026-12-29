using System.Collections;
using System.Collections.Generic;
using System.IO;
using GE.Survival.Camp;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Loop.EditorTools;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.LoopScene.EditorTools
{
    // FIRE-LIGHT-1 (home 12-29): a windowed run on the card. Seed 1, the darkest night, the camp fire small (2.5 kW) then big (18 kW).
    // For each: the seen end of the light on the snow (PlayFixGate's way: a top-down still, 8 rays, 10 % / 5 % of the way from the far
    // snow to the snow at 1 m) against the warm edge, with fire.light_follows_warmth OFF and ON; ON over a sweep of fire.light_edge_level
    // to fit the one number; the night's brightness (mean snow light within 12 m, and the lit area over 5 %), OFF against ON; a pair of
    // eye-height stills OFF / ON from the same spot. Lines start "FIRELIGHT"; stills go to reports/loopscene/firelight/ (not git).
    // Run: -executeMethod GE.Survival.LoopScene.EditorTools.LoopGate.FireLightRun (a window: it renders). Read only: the sheet is not written.
    public static partial class LoopGate
    {
        static readonly float[] sweep = { 0.005f, 0.01f, 0.02f, 0.04f, 0.08f, 0.16f, 0.32f };
        public static void FireLightRun()
        {
            seed = 1; sweepMode = true; frameN = 0;
            outDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/loopscene/firelight/")); Directory.CreateDirectory(outDir); File.Delete(outDir + "stills.txt");
            running = true; errors = 0; firstError = ""; fails.Clear();
            Application.logMessageReceived += OnLog;
            LoopSceneTools.Make(); var land = LoopSceneTools.Land(); seedWas = land.seed; land.seed = seed;
            EditorSceneManager.OpenScene(LoopSceneTools.ScenePath);
            jobs.Clear(); jobs.Push(FireLightJob()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += GateInput.Tick; EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static void FL(string s) => Debug.Log("FIRELIGHT " + s);

        static IEnumerator FireLightJob()
        {
            CampRig camp = null; Expedition ex = null;
            while (T == null || !T.Ready || O == null || !O.Ready || W == null || !W.Ready || N == null || L == null || (camp = Object.FindAnyObjectByType<CampRig>()) == null || camp.Planted == 0 || (ex = Object.FindAnyObjectByType<Expedition>()) == null || ex.MazeN == 0) yield return null;
            var cb = C; if (cb) { cb.Warmth = 100f; cb.Hold = true; }
            var gd = O.Valley.Ground; Vector3 G(Vector3 p) { p.y = gd.SurfaceHeight(p.x, p.z); return p; }
            var fire = N.Camp; yield return Seconds(2f);
            var clk = O.Clock; float bt = 0f, bl = 9f; for (float s = 0f; s < 200000f; s += 60f) { clk.Set(s); if (clk.Light < bl - 1e-4f) { bl = clk.Light; bt = s; } if (s > 0f && Mathf.Abs(clk.T - s) > 1f) break; }
            clk.Set(bt); clk.Paused = true;
            var awayDir = Flat(fire - ex.LightAt).normalized; if (awayDir.sqrMagnitude < 0.5f) awayDir = Vector3.forward;
            O.Move.Place(G(fire + awayDir * 25f), 0f); yield return Seconds(1f);
            bool onWas = FireLight.On; float levelWas = FireLight.S.edgeLevel;
            var fits = new List<float>();
            foreach (var (tag, kw, maxKw, n) in new[] { ("small", 2.5f, 4f, 1), ("big", 18f, 40f, 26) })
            {
                yield return FeedTo(fire, kw, maxKw, n);
                FireLight.On = false; yield return Frames(4); var off = LightEnds(fire, tag + "_off");
                Shot($"fl_{tag}_off", off.eye, off.look, $"FIRE-LIGHT-1 {tag} fire {off.kw:0.0} kW, fire.light_follows_warmth OFF, warm edge {off.edge:0.0} m");
                FL($"{tag} OFF: {off.kw:0.0} kW, warm edge {off.edge:0.0} m; light range {off.range:0.0} m, intensity {off.inten:0.00}; seen end {off.m10:0.0} m at 10 %, {off.m5:0.0} m at 5 %; mean snow light in 12 m {off.mean:0.000}, lit over 5 % {off.area:0.0} m2");
                FireLight.On = true; var pts = new List<(float lv, float m5, float edge)>();
                foreach (var lv in sweep) { FireLight.S.edgeLevel = lv; yield return Frames(4); var r = LightEnds(fire, null); pts.Add((lv, r.m5, r.edge)); FL($"{tag} ON level {lv:0.000}: seen end {r.m10:0.0} m at 10 %, {r.m5:0.00} m at 5 %; warm edge {r.edge:0.00} m; range {r.range:0.0}, intensity {r.inten:0.00}"); }
                float fit = Fit(pts); fits.Add(fit); FL($"{tag} ON: the level that puts the 5 % line on the warm edge {fit:0.0000}");
            }
            // one level for every size: the mean of the two in log; then both again with it, and the check
            float one = fits.Count == 2 && fits[0] > 0f && fits[1] > 0f ? Mathf.Sqrt(fits[0] * fits[1]) : levelWas; FireLight.S.edgeLevel = one;
            FL($"fitted fire.light_edge_level {one:0.0000} (small {fits[0]:0.0000}, big {fits[1]:0.0000})");
            foreach (var (tag, kw, maxKw, n) in new[] { ("big", 18f, 40f, 26), ("small", 2.5f, 4f, 1) })
            {
                if (tag == "small") { yield return Starve(fire, kw); }
                FireLight.On = true; yield return Frames(4); var on = LightEnds(fire, tag + "_on");
                Shot($"fl_{tag}_on", on.eye, on.look, $"FIRE-LIGHT-1 {tag} fire {on.kw:0.0} kW, fire.light_follows_warmth ON (level {one:0.0000}), warm edge {on.edge:0.0} m");
                FL($"{tag} ON: {on.kw:0.0} kW, warm edge {on.edge:0.0} m; light range {on.range:0.0} m, intensity {on.inten:0.00}; seen end {on.m10:0.0} m at 10 %, {on.m5:0.0} m at 5 %; mean snow light in 12 m {on.mean:0.000}, lit over 5 % {on.area:0.0} m2");
                FireLight.On = false; yield return Frames(4); var off = LightEnds(fire, null);
                FL($"{tag} OFF again: {off.kw:0.0} kW, warm edge {off.edge:0.0} m; seen end {off.m10:0.0} / {off.m5:0.0} m; mean snow light in 12 m {off.mean:0.000}, lit over 5 % {off.area:0.0} m2; ON brighter x{(off.mean > 1e-4f ? on.mean / off.mean : 0f):0.00}, lit area x{(off.area > 1e-3f ? on.area / off.area : 0f):0.00}");
                Check(Mathf.Abs(on.m5 - on.edge) <= 0.3f, $"FIRELIGHT {tag}: with the switch on the 5 % line lies on the warm edge within 0.3 m ({on.m5:0.00} m vs {on.edge:0.00} m)");
            }
            FireLight.On = onWas; FireLight.S.edgeLevel = levelWas; clk.Paused = false;
            GateInput.End(); EditorApplication.update -= GateInput.Tick;
            sweepMode = false; Done();
        }
        // let the big fire burn down to about kw (the clock stays paused at night; the fire burns on its own time)
        static IEnumerator Starve(Vector3 fire, float kw) { float t = Time.time; while (N.CampKw() > kw * 1.3f && Time.time - t < 600f) { Time.timeScale = 8f; yield return null; } Time.timeScale = 1f; yield return Seconds(3f); FL($"burned down to {N.CampKw():0.0} kW"); }
        // log-linear: the level where (m5 - edge) crosses 0
        static float Fit(List<(float lv, float m5, float edge)> p)
        {
            for (int i = 1; i < p.Count; i++)
            {
                float a = p[i - 1].m5 - p[i - 1].edge, b = p[i].m5 - p[i].edge; if (a > 0f || b < 0f) continue;
                float k = Mathf.Abs(b - a) > 1e-5f ? -a / (b - a) : 0f; return Mathf.Exp(Mathf.Lerp(Mathf.Log(p[i - 1].lv), Mathf.Log(p[i].lv), k));
            }
            return -1f;
        }
        struct Ends { public float kw, edge, range, inten, m10, m5, mean, area; public Vector3 eye, look; }
        // PlayFixGate's reading of the seen end, plus the mean snow light within 12 m and the area over 5 %; png: keep the top-down still
        static Ends LightEnds(Vector3 fire, string png)
        {
            var e = new Ends(); WoodGroup g = null; float bd = 9f; foreach (var gr in W.W.Groups) { float d = Flat(gr.At - fire).magnitude; if (!gr.Held && d < bd) { bd = d; g = gr; } }
            if (g == null) return e; var at = g.At; e.kw = g.Kw - g.CarriedKw; e.edge = W.W.WarmEdgeM(g);
            foreach (var v in Object.FindObjectsByType<FireView>(FindObjectsSortMode.None)) if (v.isActiveAndEnabled && v.Lamp && v.Lamp.enabled && Flat(v.transform.position - at).magnitude < 1.5f) { e.range = v.Lamp.range; e.inten = v.Lamp.intensity; break; }
            var fcam = O.Valley.Camera; var cam = fcam.GetComponent<Camera>(); fcam.enabled = false;
            const float Hgt = 2f * 7f + 6f; cam.transform.position = at + Vector3.up * Hgt; cam.transform.rotation = Quaternion.LookRotation(Vector3.down, Vector3.forward); // one height for every shot: comparable
            const int Wd = 1280, Ht = 720; var rt = RenderTexture.GetTemporary(Wd, Ht, 24); var oldT = cam.targetTexture; cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
            var tex = new Texture2D(Wd, Ht, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, Wd, Ht), 0, 0); tex.Apply(); RenderTexture.active = null; cam.targetTexture = oldT; RenderTexture.ReleaseTemporary(rt);
            float Lum(Vector3 w) { var vp = cam.WorldToViewportPoint(w); int x = Mathf.Clamp((int)(vp.x * Wd), 0, Wd - 1), y = Mathf.Clamp((int)(vp.y * Ht), 0, Ht - 1); float s = 0f; int n = 0; for (int j = -2; j <= 2; j++) for (int i = -2; i <= 2; i++) { var c = tex.GetPixel(Mathf.Clamp(x + i, 0, Wd - 1), Mathf.Clamp(y + j, 0, Ht - 1)); s += 0.2126f * c.r + 0.7152f * c.g + 0.0722f * c.b; n++; } return s / n; }
            Vector3 P(Vector3 dir, float d) { var p = at + dir * d; p.y = O.Valley.Ground.SurfaceHeight(p.x, p.z); return p; }
            float far = Mathf.Max(e.edge * 1.8f + 2f, 14f); var ends10 = new List<float>(); var ends5 = new List<float>(); float bgSum = 0f, nearSum = 0f;
            for (int q = 0; q < 8; q++)
            {
                var dir = Quaternion.Euler(0f, 22.5f + 45f * q, 0f) * Vector3.forward; float bg = Lum(P(dir, far)), near = Lum(P(dir, 1f)); bgSum += bg; nearSum += near; float e10 = 0f, e5 = 0f;
                for (float d = 1f; d <= far; d += 0.05f) { float f = (Lum(P(dir, d)) - bg) / Mathf.Max(1e-4f, near - bg); if (f >= 0.10f) e10 = d; if (f >= 0.05f) e5 = d; }
                ends10.Add(e10); ends5.Add(e5);
            }
            ends10.Sort(); ends5.Sort(); e.m10 = (ends10[3] + ends10[4]) * 0.5f; e.m5 = (ends5[3] + ends5[4]) * 0.5f;
            // brightness: the mean over a 0.25 m grid within 12 m, and the area whose light is 5 % of the way up from the far snow to the snow at 1 m (the OFF and ON shots share the same bg and near only roughly, so each uses its own)
            float bgM = bgSum / 8f, nearM = nearSum / 8f, sum = 0f; int cnt = 0, lit = 0;
            for (float x = -12f; x <= 12f; x += 0.25f) for (float z = -12f; z <= 12f; z += 0.25f) { if (x * x + z * z > 144f) continue; var p = at + new Vector3(x, 0f, z); p.y = O.Valley.Ground.SurfaceHeight(p.x, p.z); float l = Lum(p); sum += l; cnt++; if ((l - bgM) / Mathf.Max(1e-4f, nearM - bgM) >= 0.05f) lit++; }
            e.mean = cnt > 0 ? sum / cnt : 0f; e.area = lit * 0.0625f;
            if (png != null) { File.WriteAllBytes(outDir + $"fl_{png}_topdown.png", tex.EncodeToPNG()); File.AppendAllText(outDir + "stills.txt", $"fl_{png}_topdown.png: from above, {Hgt:0} m up\n"); }
            Object.DestroyImmediate(tex); fcam.enabled = true;
            var sd = Vector3.Cross(Vector3.up, Vector3.forward); e.eye = at - Vector3.forward * 11f + sd * 2f + Vector3.up * 2.6f; e.look = at + Vector3.forward * 1.5f; // the same spot for every still
            return e;
        }
    }
}
