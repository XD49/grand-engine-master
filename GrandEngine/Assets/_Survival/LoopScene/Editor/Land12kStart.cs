using System.Collections.Generic;
using System.IO;
using GE.Survival.Loop.EditorTools;
using GE.Survival.Terrain;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.LoopScene.EditorTools
{
    // LAND-12K-1: the menu's own start on the 12 km land (or today's, without -l12kOn): seconds of black, where they went, where he stands, the errors, one picture.
    // The land asset is changed in memory for this run only.
    //   -executeMethod GE.Survival.LoopScene.EditorTools.Land12kStart.RunAndQuit -l12kOut <folder> [-l12kOn] [-l12kSeed n]
    public static class Land12kStart
    {
        static string dir, tag; static bool on, forest; static int seedWas, bad, step, lastF; static double t0; static float black0, liftAt; static readonly List<string> errors = new List<string>(); static System.Reflection.PropertyInfo blackUp;
        static void Say(string s) { Debug.Log("L12S " + s); File.AppendAllText(Path.Combine(dir, $"start_{tag}.txt"), s + "\n"); }
        static void Check(bool ok, string s) { if (!ok) bad++; Say((ok ? "PASS " : "FAIL ") + s); }
        static string Arg(string n) { var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, n); return i >= 0 && i + 1 < a.Length ? a[i + 1] : null; }
        public static void RunAndQuit()
        {
            on = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-l12kOn") >= 0; forest = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-l12kForest") >= 0; dir = Path.GetFullPath(Arg("-l12kOut")); Directory.CreateDirectory(dir); var land = LoopSceneTools.Land(); seedWas = land.seed; land.seed = int.TryParse(Arg("-l12kSeed"), out int sd) ? sd : 1;
            tag = $"{(on ? "12km" : "today")}{(forest ? "_forest" : "")}_seed{land.seed}"; File.Delete(Path.Combine(dir, $"start_{tag}.txt"));
            land.shape.valley.land12k = on; land.shape.valley.deadForest = forest; Say($"=== {tag} ===");
            foreach (var a in System.AppDomain.CurrentDomain.GetAssemblies()) { var t = a.GetType("GE.Survival.CrashWatch.CrashWatchRestart", false); if (t != null) blackUp = t.GetProperty("BlackUp"); }
            Application.logMessageReceived += Heard; t0 = EditorApplication.timeSinceStartup; EditorApplication.update += Step; EditorApplication.delayCall += () => { black0 = Time.realtimeSinceStartup; SleeperStart.Play(); };
        }
        static void Heard(string s, string st, LogType t)
        {
            if (t == LogType.Exception || t == LogType.Error || t == LogType.Assert) errors.Add(s + " | " + (st ?? "").Split('\n')[0]);
            if (s.StartsWith("TERRAIN seed") || s.StartsWith("BIOME ") || s.StartsWith("CW ") && s.Contains(" ms")) Say($"  [{Time.realtimeSinceStartup - black0:0.0} s] {(s.Length > 900 ? s.Substring(0, 900) : s)}");
        }
        static void ClockTo(bool night)
        {
            var o = Object.FindAnyObjectByType<GE.Survival.One.OneRig>(); if (!o || o.Clock == null) { Check(false, "a clock to set"); return; }
            var c = o.Clock; float day = GE.Survival.One.DayClock.DayS(c.S); c.Set(night ? day + 0.5f * GE.Survival.One.DayClock.NightS(c.S) : 0.4f * day); Say($"  FORCED for the stills: the clock set to {c.Face}");
        }
        static void Stills(TerrainOne t, string when)
        {
            var fc = t.Camera; var cam = fc ? fc.Cam : Camera.main; if (!cam) { Check(false, "a camera"); return; }
            Still(cam, $"{tag}_{when}_1_his_view"); bool was = fc && fc.enabled; if (fc) fc.enabled = false; var p0 = cam.transform.position; var r0 = cam.transform.rotation;
            var c = t.StartSite; c.y = t.Ground.SurfaceHeight(c.x, c.z); var v = t.Gen.Valley; var crown = new Vector3(0f, 0f, 0f); float top = -1e9f;
            for (float z = -5000f; z <= 5000f; z += 100f) for (float x = -5000f; x <= 5000f; x += 100f) { float h = t.Gen.Height(x, z); if (h > top) { top = h; crown = new Vector3(x, h, z); } }
            var to = new Vector3(crown.x - c.x, 0f, crown.z - c.z).normalized; var side = new Vector3(to.z, 0f, -to.x);
            Vector3 Over(Vector3 q, float up) { q.y = Mathf.Max(t.Gen.Height(q.x, q.z), c.y) + up; return q; }
            cam.transform.position = Over(c - to * 55f, 14f); cam.transform.LookAt(c + to * 20f); Still(cam, $"{tag}_{when}_2_circle_towards_massif");
            cam.transform.position = Over(c + side * 55f, 14f); cam.transform.LookAt(c - side * 20f); Still(cam, $"{tag}_{when}_3_circle_from_side");
            cam.transform.position = p0; cam.transform.rotation = r0; if (fc) fc.enabled = was; Say($"  the land's top {top:0} m, {new Vector2(crown.x - c.x, crown.z - c.z).magnitude:0} m from the start, {top - c.y:0} m over it");
        }
        static void Still(Camera cam, string name)
        {
            var rt = RenderTexture.GetTemporary(1280, 720, 24); var old = cam.targetTexture; cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt; var tex = new Texture2D(1280, 720, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0); tex.Apply(); RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt); File.WriteAllBytes(Path.Combine(dir, name + ".png"), tex.EncodeToPNG()); Object.DestroyImmediate(tex);
        }
        // the forest: he is put in the middle of the live trees; they are the axe's own there; one is felled with the axe's own strikes
        static GE.Survival.Camp.ForestWood fw; static GE.Survival.FireScene.WoodAxe axe; static GE.Survival.FireScene.WoodAxe.Standing tree; static float stepAt; static int wood0, felled0, frames; static float slow, sum; static float nextHit;
        static void IntoForest(TerrainOne t, float now)
        {
            var f = t.Gen.Valley.Forest; Check(f != null, "a forest on the land"); if (f == null) { step = 5; return; }
            var to = (f.Centre - f.Start).normalized; var q = f.Start + to * 190f; float best = 1e9f; for (int a = -6; a <= 6; a++) { float r = Mathf.Atan2(to.x, to.y) + a * 0.12f; var c = f.Start + new Vector2(Mathf.Sin(r), Mathf.Cos(r)) * 190f; float sl = t.Gen.SlopeDeg(c.x, c.y) + (t.Gen.WaterLevel(c.x, c.y) > t.Gen.Height(c.x, c.y) ? 90f : 0f); if (sl < best) { best = sl; q = c; } }
            foreach (var tr in f.Near(q.x, q.y, 3f)) { var d = q - tr.Pos; if (d.magnitude < 1f) q = tr.Pos + (d.sqrMagnitude > 0.001f ? d.normalized : Vector2.right) * 1.2f; }
            t.Player.Teleport(new Vector3(q.x, t.Gen.Height(q.x, q.y) + 1.2f, q.y), Mathf.Atan2(to.x, to.y) * Mathf.Rad2Deg); Say($"  FORCED for the forest: he is put at {q.x:0}, {q.y:0}, {(q - f.Start).magnitude:0} m from the start"); ClockTo(false); stepAt = now; step = 6;
        }
        static void ForestStep(TerrainOne t, float now)
        {
            var f = t.Gen.Valley.Forest; var p = t.Player.transform.position; var v = t.ForestView;
            if (step == 6 && now - stepAt > 8f)
            {
                fw = GE.Survival.Camp.ForestWood.I; axe = Object.FindAnyObjectByType<GE.Survival.FireScene.WoodAxe>(); int want = f.Near(p.x, p.z, 17f).Count; Check(fw && fw.Real >= want && want > 20, $"the trees near him are the axe's own: {(fw ? fw.Real : 0)} real, {want} within 17 m; {v.TreesUp} drawn or held in {v.TilesUp} tiles");
                var sn = Object.FindAnyObjectByType<GE.Survival.One.OneRig>()?.Snow; if (sn) { float sIn = sn.ShelterAt(p, 1f), sStart = f.Alive(f.Start.x, f.Start.y); var r = sn.ReadingAt(p); var hook = sn.StandShelter; sn.StandShelter = null; var r0 = sn.ReadingAt(p); sn.StandShelter = hook; Check(sIn >= DeadForest.FullShelter - 0.01f && sStart == 0f, $"sheltered among the trees: {sIn:0.00}; the start gets none from them ({sStart:0.00})"); Say($"  he feels {r.FeltC:0.0} C in the forest at midday, {r0.FeltC:0.0} C on the same spot without the trees' shelter; wind {r.WindMs:0.0} of {r.OpenWindMs:0.0} m/s; snow {t.Ground.SurfaceHeight(p.x, p.z) - t.Gen.Height(p.x, p.z):0.00} m deep here"); WindTest(sn, p, sIn); } else Check(false, "a snow rig");
                int off = 0; if (fw) foreach (var s in fw.Standing) if (!axe.Trees.Contains(s) || !s.Go) off++; Check(off == 0, $"{off} of them unknown to the axe"); frames = 0; sum = slow = 0f; ForestStills(t, "day"); step = 7; stepAt = now;
            }
            if (step == 7) { if (now - stepAt > 2f) { frames++; sum += Time.unscaledDeltaTime; slow = Mathf.Max(slow, Time.unscaledDeltaTime); } if (now - stepAt > 7f) { Say($"  standing in it: {1000f * sum / Mathf.Max(1, frames):0.0} ms a frame, slowest {1000f * slow:0} ms (batch, home PC; no pass mark)"); ClockTo(true); step = 8; stepAt = now; } }
            if (step == 8 && now - stepAt > 6f)
            {
                ForestStills(t, "night"); ClockTo(false); float bd = 1e9f; tree = null; foreach (var s in fw.Standing) { float d = new Vector2(s.At.x - p.x, s.At.z - p.z).magnitude; if (s.H > 6f && d < bd) { bd = d; tree = s; } }
                Check(tree != null, "a pole to fell"); if (tree == null) { step = 5; return; } felled0 = axe.Felled; wood0 = Pieces(); axe.GateTree = tree; nextHit = now; stepAt = now; step = 9; Say($"  the axe goes to a pole {tree.ButtCm:0.0} cm, {tree.H:0.0} m, {tree.Need} swings, {bd:0.0} m off (FORCED: the strike is called, no key)");
            }
            if (step == 9)
            {
                if (!tree.Falling && axe.Felled == felled0 && now > nextHit) { nextHit = now + 0.3f; axe.Hit(tree.At + Vector3.up); }
                if (axe.Felled > felled0 && now - stepAt > 1f) { axe.GateTree = null; Check(Pieces() > wood0, $"the felled pole lies as wood: {Pieces() - wood0} pieces more after {tree.Swings} swings"); step = 10; stepAt = now; }
                else if (now - stepAt > 60f) { axe.GateTree = null; Check(false, $"the pole fell ({tree.Swings} of {tree.Need} swings)"); step = 10; stepAt = now; }
            }
            if (step == 10 && now - stepAt > 2f) { Check(fw.Felled == 1, $"{fw.Felled} tree felled, by the forest's own count"); felledAt = new Vector2(tree.At.x, tree.At.z); back = p; var c = f.Start; t.Player.Teleport(new Vector3(c.x, t.Gen.Height(c.x, c.y) + 1.2f, c.y), 0f); step = 11; stepAt = now; }
            if (step == 11 && now - stepAt > 6f) { Check(fw.Real <= 1, $"away from them they are drawn again: {fw.Real} real, {fw.BurntNear} burnt ones with a body by the start"); t.Player.Teleport(back + Vector3.up, 0f); step = 12; stepAt = now; }
            if (step == 12 && now - stepAt > 8f)
            {
                bool again = false; foreach (var s in axe.Trees) if ((new Vector2(s.At.x, s.At.z) - felledAt).magnitude < 0.2f) again = true; Check(!again && fw.Felled == 1 && fw.Real > 20, $"back again: {fw.Real} real, the felled one {(again ? "stands again" : "stays felled")}");
                step = 13; stepAt = now; walkFrom = t.Player.transform.position; frames = longF = 0; sum = slow = 0f;
            }
            // a walk of 40 s at 5 m/s from tree to tree towards the middle and on: what a frame costs while new trees come up round him
            if (step == 13)
            {
                float s = now - stepAt; if (s > 2f) { float dt = Time.unscaledDeltaTime; frames++; sum += dt; slow = Mathf.Max(slow, dt); if (dt > 0.1f) longF++; float ours = fw.WorkMs + v.WorkMs; oursMax = Mathf.Max(oursMax, ours); if (ours > 20f) oursLong++; mostReal = Mathf.Max(mostReal, fw.Real); }
                if (s > 42f) { Say($"  walking through it, 200 m at 5 m/s (FORCED: moved, no key): {1000f * sum / Mathf.Max(1, frames):0.0} ms a frame, slowest {1000f * slow:0} ms, {longF} frames over 100 ms of {frames}; the forest's own work {oursMax:0} ms at the most, over 20 ms in {oursLong} frames; most real trees at once {mostReal} (batch, home PC; no pass mark)"); step = 5; return; }
                var d = new Vector2(f.Centre.x - walkFrom.x, f.Centre.y - walkFrom.z).normalized; float go = Mathf.Max(0f, s - 2f) * 5f; float x = walkFrom.x + d.x * go, z = walkFrom.z + d.y * go; t.Player.Teleport(new Vector3(x, t.Ground.SurfaceHeight(x, z) + 0.1f, z), Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg);
            }
        }
        static Vector3 walkFrom; static int longF, mostReal, oursLong; static float oursMax;
        // the rule: always wind-sheltered, so its feels-like is steady. The cold's own formula at this spot in calm, wind and storm, with the forest's shelter and in the open
        static void WindTest(GE.Survival.Snow.SnowRig sn, Vector3 p, float shelter)
        {
            var fs = sn.Settings.felt; float F(float w, float sh) => GE.Survival.Snow.Felt.At(fs, -6f, w, p.y, sh, 0f, sn.ColdFloorY).FeltC;
            float inS = F(1f, shelter) - F(12f, shelter), outS = F(1f, 0f) - F(12f, 0f);
            Say($"  felt at -6 C air in 1, 5 and 12 m/s of wind: in the forest {F(1f, shelter):0.0}, {F(5f, shelter):0.0}, {F(12f, shelter):0.0} C; in the open {F(1f, 0f):0.0}, {F(5f, 0f):0.0}, {F(12f, 0f):0.0} C (computed by the cold's own formula, the weather not forced)");
            Check(inS < 0.5f * outS, $"steadier in the forest: a storm takes {inS:0.0} C there, {outS:0.0} C in the open");
        }
        static Vector2 felledAt; static Vector3 back; static int Pieces() { var r = Object.FindAnyObjectByType<GE.Survival.FireScene.WoodFireRig>(); return r && r.W != null ? r.W.Pieces.Count : 0; }
        static void ForestStills(TerrainOne t, string when)
        {
            var fc = t.Camera; var cam = fc ? fc.Cam : Camera.main; if (!cam) return; Still(cam, $"{tag}_{when}_4_in_the_forest"); bool was = fc && fc.enabled; if (fc) fc.enabled = false; var p0 = cam.transform.position; var r0 = cam.transform.rotation; var p = t.Player.transform.position; var f = t.Gen.Valley.Forest;
            var side = Quaternion.Euler(0f, 90f, 0f) * new Vector3(f.Centre.x - f.Start.x, 0f, f.Centre.y - f.Start.y).normalized;
            cam.transform.position = p + side * 5f + Vector3.up * 1.7f; cam.transform.LookAt(p + side * 40f + Vector3.up * 3f); Still(cam, $"{tag}_{when}_5_eye_height");
            var e = new Vector3(f.Start.x, 0f, f.Start.y) + new Vector3(f.Centre.x - f.Start.x, 0f, f.Centre.y - f.Start.y).normalized * 60f; e.y = t.Gen.Height(e.x, e.z) + 2.2f; var on2 = e + (e - new Vector3(f.Start.x, e.y, f.Start.y)); on2.y = e.y; cam.transform.position = e; cam.transform.LookAt(on2 + Vector3.up * 2f); Still(cam, $"{tag}_{when}_6_burnt_to_live");
            cam.transform.position = p0; cam.transform.rotation = r0; if (fc) fc.enabled = was;
        }
        static void Done() { EditorApplication.update -= Step; Application.logMessageReceived -= Heard; var land = LoopSceneTools.Land(); land.seed = seedWas; land.shape.valley.land12k = false; land.shape.valley.deadForest = false; SleeperStart.Set(false); Say(bad == 0 ? "PASS" : $"{bad} red"); EditorApplication.Exit(bad == 0 ? 0 : 1); }
        static void Step()
        {
            if (EditorApplication.timeSinceStartup - t0 > 900) { Check(false, "timeout"); Done(); return; }
            if (!EditorApplication.isPlaying || Time.frameCount == lastF) return; lastF = Time.frameCount; float now = Time.realtimeSinceStartup;
            try
            {
                var t = Object.FindAnyObjectByType<TerrainOne>(); bool black = blackUp != null && (bool)blackUp.GetValue(null);
                if (step == 0 && t && t.Ready && !black)
                {
                    step = 1; liftAt = now; var p = t.Player.transform.position; var v = t.Gen.Valley; float g = t.Ground.SurfaceHeight(p.x, p.z);
                    Say($"BLACK {now - black0:0.0} s from the press; the net {v.Net.BuildMs / 1000f:0.0} s, the land and its first window {t.GenerateMs / 1000f:0.0} s, near ground {t.RingMs / 1000f:0.0} s, far land {t.Far.BuildMs / 1000f:0.0} s; memory {System.GC.GetTotalMemory(false) / 1048576} MB managed, {UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong() / 1048576} MB in all");
                    Check(t.Land12kOn == on, $"the switch is {(on ? "on" : "off")}"); Say($"  he is at {p}, the start place {t.StartSite}, the land's middle {t.LandMiddle}, its edge {t.LandEdgeM:0} m from there");
                    Check(t.InsideEdge(p), "he is inside the edge"); Check(Mathf.Abs(p.y - g) < 3f, $"he stands on the ground: {p.y - g:0.00} m over it"); Check(new Vector2(p.x - t.StartSite.x, p.z - t.StartSite.z).magnitude < 210f, "he is within 210 m of the start place"); Check(!(v.WaterLevel(p.x, p.z) > g + 0.1f), "he is not in water");
                }
                // the stills: the clock is set to midday, then to midnight, nothing else is forced; 6 s each for the light to settle
                if (step == 1 && now - liftAt > 10f) { step = 2; ClockTo(false); }
                if (step == 2 && now - liftAt > 16f) { step = 4; Stills(t, "day"); ClockTo(true); }
                if (step == 4 && now - liftAt > 22f) { step = forest ? 6 : 5; Stills(t, "night"); if (forest) IntoForest(t, now); }
                if (step >= 6) ForestStep(t, now);
                if (step == 5 && now - liftAt > 23f) { step = 3; Say($"errors in the start: {errors.Count}"); for (int k = 0; k < errors.Count && k < 12; k++) Say("  " + (errors[k].Length > 400 ? errors[k].Substring(0, 400) : errors[k])); Check(errors.Count == 0, "no error"); Done(); }
            }
            catch (System.Exception e) { Check(false, "exception " + e); Done(); }
        }
    }
}
