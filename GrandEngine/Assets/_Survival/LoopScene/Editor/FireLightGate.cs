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
using UnityEngine.Rendering.Universal;

namespace GE.Survival.LoopScene.EditorTools
{
    // FIRE-LIGHT-1 (home 12-29, 12-30; mended after the first window run, Lead 12-30): a windowed run on the card. Seed 1, the darkest
    // night, the camp fire small (about 5 kW) then big (about 18 kW and up). For each size, time stopped (the fire and its flicker held):
    // OFF, a sweep of fire.light_edge_share, ON at the sheet's share. Every reading is four top-down pictures in one frame: the fire's
    // lamps on and off, as the screen shows it and in linear light before the tone curve. Lamps on minus off is the fire's own light
    // (sky, moon and the tone curve out). The SEEN END is where that difference on the screen falls under a 1 % step (VisT): what his
    // eye picks out on the night snow; it must lie on the warm edge within 0.3 m. Also: the fire's own light near it at 0.5, 1, 2 m (ON
    // never brighter), what it adds past the edge, the burnt-out share within 3 m (from above and from his own camera), the night's
    // brightness (the screen within 12 m, the seen lit area); stills OFF / ON from above, one eye-height spot and his own camera.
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
            // the mend (Lead 12-30): a real small fire first (it only grows), then the big one. For each size the fire and its flicker are
            // held still (time stopped) for OFF, the sweep and ON: one moment, so OFF against ON is the switch alone. ON is checked at the
            // sheet's share (the number this commit sets); the sweep says which share would put the seen end on the warm edge.
            foreach (var (tag, kw, maxKw, n) in new[] { ("small", 4.5f, 7f, 2), ("big", 18f, 40f, 26) })
            {
                yield return FeedTo(fire, kw, maxKw, n);
                Time.timeScale = 0f;
                FireLight.On = false; yield return Frames(4); var off = LightEnds(fire, tag + "_off");
                Shot($"fl_{tag}_off", off.eye, off.look, $"FIRE-LIGHT-1 {tag} fire {off.kw:0.0} kW, fire.light_follows_warmth OFF, warm edge {off.edge:0.0} m");
                FL($"{tag} OFF: {Line(off)}");
                FireLight.On = true; var pts = new List<(float lv, float m5, float edge)>();
                foreach (var lv in sweep) { FireLight.S.edgeShare = lv; yield return Frames(4); var r = LightEnds(fire, null); pts.Add((lv, r.vis, r.edge)); FL($"{tag} ON share {lv:0.000}: {Line(r)}"); }
                float fit = Fit(pts); fits.Add(fit); FL($"{tag} ON: the share that puts the seen end on the warm edge {fit:0.0000}");
                FireLight.S.edgeShare = levelWas; yield return Frames(4); var on = LightEnds(fire, tag + "_on");
                Shot($"fl_{tag}_on", on.eye, on.look, $"FIRE-LIGHT-1 {tag} fire {on.kw:0.0} kW, fire.light_follows_warmth ON (share {levelWas:0.0000}), warm edge {on.edge:0.0} m");
                FL($"{tag} ON at the sheet's share {levelWas:0.0000}: {Line(on)}");
                FL($"{tag} plan: {on.plan}");
                Time.timeScale = 1f;
                float hisOn = 0f, hisOff = 0f;
                FireLight.On = true; yield return His(fire, G(fire + awayDir * 25f), $"fl_{tag}_on_his", $"FIRE-LIGHT-1 {tag} fire, ON, from his own camera 6 m off", v => hisOn = v);
                FireLight.On = false; yield return His(fire, G(fire + awayDir * 25f), $"fl_{tag}_off_his", $"FIRE-LIGHT-1 {tag} fire, OFF, from his own camera 6 m off", v => hisOff = v);
                FL($"{tag} OFF -> ON: night snow within 12 m x{(off.mean > 1e-4f ? on.mean / off.mean : 0f):0.00} brighter, seen lit area {off.area:0.0} -> {on.area:0.0} m2; the fire's own light near it 0.5 m {off.n05:0.000} -> {on.n05:0.000}, 1 m {off.n1:0.000} -> {on.n1:0.000}, 2 m {off.n2:0.000} -> {on.n2:0.000}; past the edge (seen step) +1 m {off.past1:0.0000} -> {on.past1:0.0000}, +2 m {off.past2:0.0000} -> {on.past2:0.0000}");
                FL($"{tag} burnt out within 3 m, OFF -> ON: from above {100f * off.burnt:0.0} % -> {100f * on.burnt:0.0} %; his camera (whole picture) {100f * hisOff:0.00} % -> {100f * hisOn:0.00} %");
                Check(Mathf.Abs(on.vis - on.edge) <= 0.3f, $"FIRELIGHT {tag}: with the switch on the seen end of the fire's light lies on the warm edge within 0.3 m ({on.vis:0.00} m vs {on.edge:0.00} m)");
                Check(on.n05 <= off.n05 * 1.02f + 1e-4f && on.n1 <= off.n1 * 1.02f + 1e-4f && on.n2 <= off.n2 * 1.02f + 1e-4f, $"FIRELIGHT {tag}: near the fire ON is no brighter than OFF at 0.5 / 1 / 2 m (the fire's own light, one moment)");
                Check(on.burnt <= off.burnt + 0.002f && hisOn <= hisOff + 0.0005f, $"FIRELIGHT {tag}: no more burnt out near the fire with the switch on");
            }
            float one = fits.Count == 2 && fits[0] > 0f && fits[1] > 0f ? Mathf.Sqrt(fits[0] * fits[1]) : -1f;
            FL($"fitted fire.light_edge_share {one:0.0000} (small {fits[0]:0.0000}, big {fits[1]:0.0000}); the sheet has {levelWas:0.0000}");
            FireLight.On = onWas; FireLight.S.edgeShare = levelWas; clk.Paused = false; Time.timeScale = 1f;
            GateInput.End(); EditorApplication.update -= GateInput.Tick;
            sweepMode = false; Done();
        }
        static string Line(Ends e) => $"{e.kw:0.0} kW, warm edge {e.edge:0.00} m; near lamp range {e.range:0.0} intensity {e.inten:0.00}, far lamp range {e.farRange:0.0} intensity {e.farInten:0.00}; SEEN END {e.vis:0.00} m (a {100f * VisT:0}% step on the screen; {e.vis2:0.00} m at {200f * VisT:0}%); the fire's own light at 10 % / 5 % of its 1 m light {e.m10:0.00} / {e.m5:0.00} m, at the edge {100f * e.atEdge:0.00} % of it; screen step at the edge {e.dEdge:0.0000}; night snow within 12 m {e.mean:0.000}, seen lit {e.area:0.0} m2; hdr max {e.hdrMax:0.0}";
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
        // the seen end: where the fire's light makes the snow this much brighter on the screen (0..1 of white; 0.01 = 2.5 of 255), the
        // least step the eye picks out on the night snow
        const float VisT = 0.01f;
        struct Ends { public float kw, edge, range, inten, farRange, farInten, m10, m5, vis, vis2, atEdge, dEdge, past1, past2, mean, area, n05, n1, n2, burnt, hdrMax; public string plan; public Vector3 eye, look; }
        // FIRE-LIGHT mend (Lead 12-30): four top-down pictures in one frame, the fire's lamps on and off, each as the screen shows it and
        // in linear light before the tone curve (post off, a half-float target). Lamps on minus off is the fire's own light: sky, moon and
        // the tone curve are out. The seen end is read on the screen pictures' difference; the shares on the linear one.
        static Ends LightEnds(Vector3 fire, string png)
        {
            var e = new Ends(); WoodGroup g = null; float bd = 9f; foreach (var gr in W.W.Groups) { float d = Flat(gr.At - fire).magnitude; if (!gr.Held && d < bd) { bd = d; g = gr; } }
            if (g == null) return e; var at = g.At; e.kw = g.Kw - g.CarriedKw; e.edge = W.W.WarmEdgeM(g);
            var lamps = new List<Light>(); var plan = new System.Text.StringBuilder();
            foreach (var v in Object.FindObjectsByType<FireView>(FindObjectsSortMode.None))
            {
                if (!v.isActiveAndEnabled || Flat(v.transform.position - at).magnitude > 1.5f) continue;
                if (v.Lamp && v.Lamp.enabled) { lamps.Add(v.Lamp); if (e.range == 0f) { e.range = v.Lamp.range; e.inten = v.Lamp.intensity; } }
                if (v.FarLight && v.FarLight.enabled) { lamps.Add(v.FarLight); if (e.farRange == 0f) { e.farRange = v.FarLight.range; e.farInten = v.FarLight.intensity; } }
                if (v.Lamp) { var pl = FireLight.For(v.Lamp.range, v.Lamp.transform.localPosition.y, v.PoolM); plan.Append($"[view pool {v.PoolM:0.00} m, near h {v.Lamp.transform.localPosition.y:0.00} r {v.Lamp.range:0.0} i {v.Lamp.intensity:0.00} {(v.Lamp.enabled ? "on" : "off")}, far {(v.FarLight && v.FarLight.enabled ? $"h {v.FarLight.transform.localPosition.y:0.00} r {v.FarLight.range:0.0} i {v.FarLight.intensity:0.00}" : "none")}; For: near x{pl.near:0.000}, far per near {pl.farPerNear:0.000}, far h {pl.farH:0.00} r {pl.farRange:0.0}] "); }
            }
            e.plan = plan.ToString();
            var fcam = O.Valley.Camera; var cam = fcam.GetComponent<Camera>(); fcam.enabled = false;
            const float Hgt = 2f * 7f + 6f; cam.transform.position = at + Vector3.up * Hgt; cam.transform.rotation = Quaternion.LookRotation(Vector3.down, Vector3.forward); // one height for every shot: comparable
            const int Wd = 1280, Ht = 720;
            var ad = cam.GetUniversalAdditionalCameraData(); bool postWas = ad.renderPostProcessing;
            Color[] Pic(bool lin, bool lampsOn, string keep)
            {
                var was = new List<bool>(); foreach (var l in lamps) { was.Add(l.enabled); l.enabled = lampsOn; }
                ad.renderPostProcessing = lin ? false : postWas;
                var rt = lin ? RenderTexture.GetTemporary(Wd, Ht, 24, RenderTextureFormat.ARGBHalf, RenderTextureReadWrite.Linear) : RenderTexture.GetTemporary(Wd, Ht, 24);
                var oldT = cam.targetTexture; cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
                var tex = lin ? new Texture2D(Wd, Ht, TextureFormat.RGBAHalf, false, true) : new Texture2D(Wd, Ht, TextureFormat.RGB24, false);
                tex.ReadPixels(new Rect(0, 0, Wd, Ht), 0, 0); tex.Apply(); RenderTexture.active = null; cam.targetTexture = oldT; RenderTexture.ReleaseTemporary(rt);
                ad.renderPostProcessing = postWas; for (int i = 0; i < lamps.Count; i++) lamps[i].enabled = was[i];
                var px = tex.GetPixels();
                if (keep != null) { File.WriteAllBytes(outDir + $"fl_{keep}_topdown.png", tex.EncodeToPNG()); File.AppendAllText(outDir + "stills.txt", $"fl_{keep}_topdown.png: from above, {Hgt:0} m up\n"); }
                Object.DestroyImmediate(tex); return px;
            }
            var sOn = Pic(false, true, png); var sOff = Pic(false, false, null); var lOn = Pic(true, true, null); var lOff = Pic(true, false, null);
            foreach (var c in lOn) e.hdrMax = Mathf.Max(e.hdrMax, c.r, c.g, c.b);
            float Lum(Color[] px, Vector3 w) { var vp = cam.WorldToViewportPoint(w); int x = Mathf.Clamp((int)(vp.x * Wd), 2, Wd - 3), y = Mathf.Clamp((int)(vp.y * Ht), 2, Ht - 3); float s = 0f; for (int j = -2; j <= 2; j++) for (int i = -2; i <= 2; i++) { var c = px[(y + j) * Wd + x + i]; s += 0.2126f * c.r + 0.7152f * c.g + 0.0722f * c.b; } return s / 25f; }
            float Own(Vector3 w) => Lum(lOn, w) - Lum(lOff, w);     // the fire's own light, linear
            float Step(Vector3 w) => Lum(sOn, w) - Lum(sOff, w);    // what it adds on the screen
            Vector3 P(Vector3 dir, float d) { var p = at + dir * d; p.y = O.Valley.Ground.SurfaceHeight(p.x, p.z); return p; }
            Vector3 Dir(int q) => Quaternion.Euler(0f, 22.5f + 45f * q, 0f) * Vector3.forward;
            float far = Mathf.Max(e.edge * 1.8f + 2f, 14f); var l10 = new List<float>(); var l5 = new List<float>(); var v1 = new List<float>(); var v2 = new List<float>();
            for (int q = 0; q < 8; q++)
            {
                var dir = Dir(q); float one = Mathf.Max(1e-6f, Own(P(dir, 1f))), a10 = 0f, a5 = 0f, b1 = 0f, b2 = 0f;
                for (float d = 1f; d <= far; d += 0.05f) { var p = P(dir, d); float f = Own(p) / one, st = Step(p); if (f >= 0.10f) a10 = d; if (f >= 0.05f) a5 = d; if (st >= VisT) b1 = d; if (st >= 2f * VisT) b2 = d; }
                l10.Add(a10); l5.Add(a5); v1.Add(b1); v2.Add(b2);
                e.atEdge += Own(P(dir, e.edge)) / one / 8f; e.dEdge += Step(P(dir, e.edge)) / 8f; e.past1 += Step(P(dir, e.edge + 1f)) / 8f; e.past2 += Step(P(dir, e.edge + 2f)) / 8f;
            }
            float Mid(List<float> l) { l.Sort(); return (l[3] + l[4]) * 0.5f; }
            e.m10 = Mid(l10); e.m5 = Mid(l5); e.vis = Mid(v1); e.vis2 = Mid(v2);
            // the night's brightness: the screen's mean within 12 m (lamps on), and the area the fire's light visibly lifts
            float sum = 0f; int cnt = 0, lit = 0;
            for (float x = -12f; x <= 12f; x += 0.25f) for (float z = -12f; z <= 12f; z += 0.25f) { if (x * x + z * z > 144f) continue; var p = at + new Vector3(x, 0f, z); p.y = O.Valley.Ground.SurfaceHeight(p.x, p.z); sum += Lum(sOn, p); cnt++; if (Step(p) >= VisT) lit++; }
            e.mean = cnt > 0 ? sum / cnt : 0f; e.area = lit * 0.0625f;
            float NearOwn(float d) { float s = 0f; for (int q = 0; q < 8; q++) s += Own(P(Dir(q), d)); return s / 8f; }
            e.n05 = NearOwn(0.5f); e.n1 = NearOwn(1f); e.n2 = NearOwn(2f);
            { var c0 = cam.WorldToViewportPoint(at); var c1 = cam.WorldToViewportPoint(at + Vector3.right * 3f); float rp = Mathf.Abs(c1.x - c0.x) * Wd; int cx = (int)(c0.x * Wd), cy = (int)(c0.y * Ht), all = 0, hot = 0;
              for (int y = Mathf.Max(0, cy - (int)rp); y <= Mathf.Min(Ht - 1, cy + (int)rp); y++) for (int x = Mathf.Max(0, cx - (int)rp); x <= Mathf.Min(Wd - 1, cx + (int)rp); x++) { if ((x - cx) * (x - cx) + (y - cy) * (y - cy) > rp * rp) continue; all++; var c = sOn[y * Wd + x]; if (Mathf.Max(c.r, Mathf.Max(c.g, c.b)) >= 0.97f) hot++; }
              e.burnt = all > 0 ? (float)hot / all : 0f; } // burnt out: a channel at 97 % or more, within 3 m of the fire
            fcam.enabled = true;
            var sd = Vector3.Cross(Vector3.up, Vector3.forward); e.eye = at - Vector3.forward * 11f + sd * 2f + Vector3.up * 2.6f; e.look = at + Vector3.forward * 1.5f; // the same spot for every still
            return e;
        }
    }
}
