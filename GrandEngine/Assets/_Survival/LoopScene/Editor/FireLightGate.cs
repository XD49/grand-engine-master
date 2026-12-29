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
    // FIRE-LIGHT-1 (home 12-29, 12-30): a windowed run on the card. Seed 1, the darkest night, the camp fire small (2.5 kW) then big (18 kW).
    // For each: the seen end of the light on the snow (PlayFixGate's way: a top-down still, 8 rays, 10 % / 5 % of the way from the far
    // snow to the snow at 1 m) against the warm edge, OFF and ON; ON over a sweep of fire.light_edge_share to fit the one number; then
    // OFF against ON at the fitted share: the snow's light at 0.5, 1 and 2 m (ON never brighter), the share of the picture within 3 m of
    // the fire that is burnt out (a channel at 97 % or more: from above, and from his own camera 6 m off), the night's brightness (mean
    // snow light within 12 m, the lit area over 5 %); stills OFF / ON from above, from one eye-height spot and from his own camera.
    // Lines start "FIRELIGHT"; stills go to reports/loopscene/firelight/ (not git).
    // Run: -executeMethod GE.Survival.LoopScene.EditorTools.LoopGate.FireLightRun (a window: it renders). Read only: the sheet is not written.
    public static partial class LoopGate
    {
        static readonly float[] sweep = { 0.01f, 0.02f, 0.035f, 0.05f, 0.08f, 0.13f, 0.2f };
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
            bool onWas = FireLight.On; float levelWas = FireLight.S.edgeShare;
            var fits = new List<float>();
            foreach (var (tag, kw, maxKw, n) in new[] { ("small", 2.5f, 4f, 1), ("big", 18f, 40f, 26) })
            {
                yield return FeedTo(fire, kw, maxKw, n);
                FireLight.On = false; yield return Frames(4); var off = LightEnds(fire, null);
                FL($"{tag} OFF: {off.kw:0.0} kW, warm edge {off.edge:0.0} m; light range {off.range:0.0} m, intensity {off.inten:0.00}; seen end {off.m10:0.0} m at 10 %, {off.m5:0.0} m at 5 %; mean snow light in 12 m {off.mean:0.000}, lit over 5 % {off.area:0.0} m2");
                FireLight.On = true; var pts = new List<(float lv, float m5, float edge)>();
                foreach (var lv in sweep) { FireLight.S.edgeShare = lv; yield return Frames(4); var r = LightEnds(fire, null); pts.Add((lv, r.m5, r.edge)); FL($"{tag} ON level {lv:0.000}: seen end {r.m10:0.0} m at 10 %, {r.m5:0.00} m at 5 %; warm edge {r.edge:0.00} m; range {r.range:0.0}, intensity {r.inten:0.00}"); }
                float fit = Fit(pts); fits.Add(fit); FL($"{tag} ON: the share that puts the 5 % line on the warm edge {fit:0.0000}");
            }
            // one level for every size: the mean of the two in log; then both again with it, and the check
            float one = fits.Count == 2 && fits[0] > 0f && fits[1] > 0f ? Mathf.Sqrt(fits[0] * fits[1]) : levelWas; FireLight.S.edgeShare = one;
            FL($"fitted fire.light_edge_share {one:0.0000} (small {fits[0]:0.0000}, big {fits[1]:0.0000})");
            foreach (var (tag, kw, maxKw, n) in new[] { ("big", 18f, 40f, 26), ("small", 2.5f, 4f, 1) })
            {
                if (tag == "small") { yield return Starve(fire, kw); }
                FireLight.On = true; yield return Frames(4); var on = LightEnds(fire, tag + "_on");
                Shot($"fl_{tag}_on", on.eye, on.look, $"FIRE-LIGHT-1 {tag} fire {on.kw:0.0} kW, fire.light_follows_warmth ON (share {one:0.0000}), warm edge {on.edge:0.0} m");
                float hisOn = 0f; yield return His(fire, G(fire + awayDir * 25f), $"fl_{tag}_on_his", $"FIRE-LIGHT-1 {tag} fire, ON, from his own camera 6 m off", v => hisOn = v);
                FireLight.On = false; yield return Frames(4); var off = LightEnds(fire, tag + "_off");
                Shot($"fl_{tag}_off", off.eye, off.look, $"FIRE-LIGHT-1 {tag} fire {off.kw:0.0} kW, fire.light_follows_warmth OFF, warm edge {off.edge:0.0} m");
                float hisOff = 0f; yield return His(fire, G(fire + awayDir * 25f), $"fl_{tag}_off_his", $"FIRE-LIGHT-1 {tag} fire, OFF, from his own camera 6 m off", v => hisOff = v);
                FL($"{tag} ON: {on.kw:0.0} kW, warm edge {on.edge:0.0} m; near light range {on.range:0.0} m, intensity {on.inten:0.00}, far light range {on.farRange:0.0} m, intensity {on.farInten:0.00}; seen end {on.m10:0.0} m at 10 %, {on.m5:0.0} m at 5 %; mean snow light in 12 m {on.mean:0.000}, lit over 5 % {on.area:0.0} m2");
                FL($"{tag} OFF: {off.kw:0.0} kW, warm edge {off.edge:0.0} m; light range {off.range:0.0} m, intensity {off.inten:0.00}; seen end {off.m10:0.0} / {off.m5:0.0} m; mean snow light in 12 m {off.mean:0.000}, lit over 5 % {off.area:0.0} m2; ON brighter x{(off.mean > 1e-4f ? on.mean / off.mean : 0f):0.00}, lit area x{(off.area > 1e-3f ? on.area / off.area : 0f):0.00}");
                FL($"{tag} near the fire, snow light OFF -> ON: 0.5 m {off.n05:0.000} -> {on.n05:0.000}, 1 m {off.n1:0.000} -> {on.n1:0.000}, 2 m {off.n2:0.000} -> {on.n2:0.000}");
                FL($"{tag} burnt out within 3 m, OFF -> ON: from above {100f * off.burnt:0.0} % -> {100f * on.burnt:0.0} %; his camera (whole picture) {100f * hisOff:0.00} % -> {100f * hisOn:0.00} %");
                Check(Mathf.Abs(on.m5 - on.edge) <= 0.3f, $"FIRELIGHT {tag}: with the switch on the 5 % line lies on the warm edge within 0.3 m ({on.m5:0.00} m vs {on.edge:0.00} m)");
                Check(on.n05 <= off.n05 * 1.02f + 0.002f && on.n1 <= off.n1 * 1.02f + 0.002f && on.n2 <= off.n2 * 1.02f + 0.002f, $"FIRELIGHT {tag}: near the fire ON is no brighter than OFF at 0.5 / 1 / 2 m");
                Check(on.burnt <= off.burnt + 0.002f && hisOn <= hisOff + 0.0005f, $"FIRELIGHT {tag}: no more burnt out near the fire with the switch on");
            }
            FireLight.On = onWas; FireLight.S.edgeShare = levelWas; clk.Paused = false;
            GateInput.End(); EditorApplication.update -= GateInput.Tick;
            sweepMode = false; Done();
        }
        // his own camera: he stands 6 m off facing the fire, the game's camera as it follows him; the still kept, and the share of the
        // picture burnt out (a channel at 97 % or more); then back to where he waited
        static IEnumerator His(Vector3 fire, Vector3 wait, string name, string note, System.Action<float> burnt)
        {
            var gd = O.Valley.Ground; var dir = new Vector3(-0.6f, 0f, -0.8f); var p = fire + dir * 6f; p.y = gd.SurfaceHeight(p.x, p.z);
            O.Move.Place(p, Mathf.Atan2(-dir.x, -dir.z) * Mathf.Rad2Deg); yield return Seconds(1.5f);
            var fc = O.Valley.Camera; var cam = fc ? fc.GetComponent<Camera>() : Camera.main; const int Wd = 1280, Ht = 720;
            var rt = RenderTexture.GetTemporary(Wd, Ht, 24); var old = cam.targetTexture; cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
            var tex = new Texture2D(Wd, Ht, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, Wd, Ht), 0, 0); tex.Apply(); RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt);
            int hot = 0; var px = tex.GetPixels32(); foreach (var c in px) if (Mathf.Max(c.r, Mathf.Max(c.g, c.b)) >= 247) hot++; burnt((float)hot / px.Length);
            File.WriteAllBytes(outDir + name + ".png", tex.EncodeToPNG()); Object.DestroyImmediate(tex); File.AppendAllText(outDir + "stills.txt", $"{name}.png: {note}\n");
            O.Move.Place(wait, 0f); yield return Seconds(1f);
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
        struct Ends { public float kw, edge, range, inten, farRange, farInten, m10, m5, mean, area, n05, n1, n2, burnt; public Vector3 eye, look; }
        // PlayFixGate's reading of the seen end, plus the mean snow light within 12 m and the area over 5 %; png: keep the top-down still
        static Ends LightEnds(Vector3 fire, string png)
        {
            var e = new Ends(); WoodGroup g = null; float bd = 9f; foreach (var gr in W.W.Groups) { float d = Flat(gr.At - fire).magnitude; if (!gr.Held && d < bd) { bd = d; g = gr; } }
            if (g == null) return e; var at = g.At; e.kw = g.Kw - g.CarriedKw; e.edge = W.W.WarmEdgeM(g);
            foreach (var v in Object.FindObjectsByType<FireView>(FindObjectsSortMode.None)) if (v.isActiveAndEnabled && v.Lamp && v.Lamp.enabled && Flat(v.transform.position - at).magnitude < 1.5f) { e.range = v.Lamp.range; e.inten = v.Lamp.intensity; if (v.FarLight && v.FarLight.enabled) { e.farRange = v.FarLight.range; e.farInten = v.FarLight.intensity; } break; }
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
            float NearL(float d) { float s = 0f; for (int q = 0; q < 8; q++) s += Lum(P(Quaternion.Euler(0f, 22.5f + 45f * q, 0f) * Vector3.forward, d)); return s / 8f; }
            e.n05 = NearL(0.5f); e.n1 = NearL(1f); e.n2 = NearL(2f);
            { var c0 = cam.WorldToViewportPoint(at); var c1 = cam.WorldToViewportPoint(at + Vector3.right * 3f); float rp = Mathf.Abs(c1.x - c0.x) * Wd; int cx = (int)(c0.x * Wd), cy = (int)(c0.y * Ht), all = 0, hot = 0;
              for (int y = Mathf.Max(0, cy - (int)rp); y <= Mathf.Min(Ht - 1, cy + (int)rp); y++) for (int x = Mathf.Max(0, cx - (int)rp); x <= Mathf.Min(Wd - 1, cx + (int)rp); x++) { if ((x - cx) * (x - cx) + (y - cy) * (y - cy) > rp * rp) continue; all++; var c = tex.GetPixel(x, y); if (Mathf.Max(c.r, Mathf.Max(c.g, c.b)) >= 0.97f) hot++; }
              e.burnt = all > 0 ? (float)hot / all : 0f; } // burnt out: a channel at 97 % or more, within 3 m of the fire
            if (png != null) { File.WriteAllBytes(outDir + $"fl_{png}_topdown.png", tex.EncodeToPNG()); File.AppendAllText(outDir + "stills.txt", $"fl_{png}_topdown.png: from above, {Hgt:0} m up\n"); }
            Object.DestroyImmediate(tex); fcam.enabled = true;
            var sd = Vector3.Cross(Vector3.up, Vector3.forward); e.eye = at - Vector3.forward * 11f + sd * 2f + Vector3.up * 2.6f; e.look = at + Vector3.forward * 1.5f; // the same spot for every still
            return e;
        }
    }
}
