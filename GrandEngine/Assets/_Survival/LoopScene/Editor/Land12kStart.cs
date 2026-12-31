using System.Collections.Generic;
using System.IO;
using GE.Survival.Loop.EditorTools;
using GE.Survival.Terrain;
using UnityEditor;
using UnityEditor.Profiling;
using UnityEditorInternal;
using UnityEngine;

namespace GE.Survival.LoopScene.EditorTools
{
    // LAND-12K-1: the menu's own start on the 12 km land (or today's, without -l12kOn): seconds of black, where they went, where he stands, the errors, one picture.
    // The land asset is changed in memory for this run only.
    //   -executeMethod GE.Survival.LoopScene.EditorTools.Land12kStart.RunAndQuit -l12kOut <folder> [-l12kOn] [-l12kSeed n] [-l12kForest [-l12kProfile]] [-l12kQuick] [-l12kDie: at the end he falls 14 m, dies, and the world must come back whole] [-l12kSecond: this start must read its net]
    public static partial class Land12kStart
    {
        static float waterAt = -1f; static bool waterDark; static readonly bool quick = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-l12kQuick") >= 0; // quick: the start's seconds alone
        static string dir, tag; static bool on, forest; static bool geoWas; static int seedWas, bad, step, lastF; static double t0; static float black0, liftAt; static readonly List<string> errors = new List<string>(); static System.Reflection.PropertyInfo blackUp;
        static void Say(string s) { Debug.Log("L12S " + s); File.AppendAllText(Path.Combine(dir, $"start_{tag}.txt"), s + "\n"); }
        static void Check(bool ok, string s) { if (!ok) bad++; Say((ok ? "PASS " : "FAIL ") + s); }
        static string Arg(string n) { var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, n); return i >= 0 && i + 1 < a.Length ? a[i + 1] : null; }
        public static void RunAndQuit()
        {
            on = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-l12kOn") >= 0; forest = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-l12kForest") >= 0; dir = Path.GetFullPath(Arg("-l12kOut")); Directory.CreateDirectory(dir); var land = LoopSceneTools.Land(); seedWas = land.seed; land.seed = int.TryParse(Arg("-l12kSeed"), out int sd) ? sd : 1;
            geoWas = LandGeo.On; LandGeo.On = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-l12kGeo") >= 0; bool file = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-l12kFile") >= 0; /* -l12kFile: the settings stay off, -mySwitches alone must bring the land and its forest */ if (file) on = forest = true; // FOREST-GEO-1: the forest and the start by the land's own rule
            tag = $"{(on ? "12km" : "today")}{(forest ? "_forest" : "")}{(file ? "_file" : LandGeo.On ? "_geo" : "")}_seed{land.seed}"; File.Delete(Path.Combine(dir, $"start_{tag}.txt"));
            land.shape.valley.land12k = on && !file; land.shape.valley.deadForest = forest && !file; Say($"=== {tag} ===");
            foreach (var a in System.AppDomain.CurrentDomain.GetAssemblies()) { var t = a.GetType("GE.Survival.CrashWatch.CrashWatchRestart", false); if (t != null) blackUp = t.GetProperty("BlackUp"); }
            Application.logMessageReceived += Heard; t0 = EditorApplication.timeSinceStartup; EditorApplication.update += Step; EditorApplication.delayCall += () => { black0 = Time.realtimeSinceStartup; SleeperStart.Play(); };
        }
        // where the black goes: every silence over 1.5 s before the picture, with the line before it, the line that ended it and how many frames it took (1 = one long step)
        static float gapAt; static int gapFrame; static string gapWas = "the press"; static bool gapEnd;
        static void Gap(string s)
        {
            if (gapEnd || s.StartsWith("L12S")) return; float now = Time.realtimeSinceStartup; int f = Time.frameCount; string Cut(string q) { q = q.Replace('\n', ' '); return q.Length > 90 ? q.Substring(0, 90) : q; }
            string was = gapWas; float at = gapAt; int fr = gapFrame; gapAt = now; gapFrame = f; gapWas = s; if (at > 0f && now - at > 1.5f) Say($"  GAP {now - at:0.0} s, {f - fr} frames, to [{now - black0:0.0} s]: after \"{Cut(was)}\", ended by \"{Cut(s)}\"");
        }
        static void Heard(string s, string st, LogType t)
        {
            Gap(s);
            if (t == LogType.Exception || t == LogType.Error || t == LogType.Assert) errors.Add(s + " | " + (st ?? "").Split('\n')[0]);
            if (s.StartsWith("TERRAIN seed") || s.StartsWith("BIOME ") || s.StartsWith("CW ") && s.Contains(" ms")) Say($"  [{Time.realtimeSinceStartup - black0:0.0} s] {(s.Length > 900 ? s.Substring(0, 900) : s)}");
        }
        static void ClockTo(bool night)
        {
            var o = Object.FindAnyObjectByType<GE.Survival.One.OneRig>(); if (!o || o.Clock == null) { Check(false, "a clock to set"); return; }
            var c = o.Clock; float day = GE.Survival.One.DayClock.DayS(c.S); c.Set(night ? day + 0.5f * GE.Survival.One.DayClock.NightS(c.S) : 0.4f * day); Say($"  FORCED for the stills: the clock set to {c.Face}");
        }
        // where he wakes, as the game itself answers it (the cold reads the same): the crash's own place when it names one, the start place else (Lead 29 Dec)
        static Vector2 Wake(TerrainOne t) { var z = t.ZeroSite; return new Vector2(z.x, z.z); }
        static void Stills(TerrainOne t, string when)
        {
            var fc = t.Camera; var cam = fc ? fc.Cam : Camera.main; if (!cam) { Check(false, "a camera"); return; }
            Still(cam, $"{tag}_{when}_1_his_view"); bool was = fc && fc.enabled; if (fc) fc.enabled = false; var p0 = cam.transform.position; var r0 = cam.transform.rotation;
            var c = t.ZeroSite; c.y = t.Ground.SurfaceHeight(c.x, c.z); var v = t.Gen.Valley; var crown = new Vector3(0f, 0f, 0f); float top = -1e9f;
            for (float z = -5000f; z <= 5000f; z += 100f) for (float x = -5000f; x <= 5000f; x += 100f) { float h = t.Gen.Height(x, z); if (h > top) { top = h; crown = new Vector3(x, h, z); } }
            var to = new Vector3(crown.x - c.x, 0f, crown.z - c.z).normalized; var side = new Vector3(to.z, 0f, -to.x);
            Vector3 Over(Vector3 q, float up) { q.y = Mathf.Max(t.Gen.Height(q.x, q.z), c.y) + up; return q; }
            cam.transform.position = Over(c - to * 55f, 14f); cam.transform.LookAt(c + to * 20f); Still(cam, $"{tag}_{when}_2_circle_towards_massif");
            cam.transform.position = Over(c + side * 55f, 14f); cam.transform.LookAt(c - side * 20f); Still(cam, $"{tag}_{when}_3_circle_from_side");
            if (when == "day" && System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-l12kAbove") >= 0) Above(cam, t.StartSite); cam.transform.position = p0; cam.transform.rotation = r0; if (fc) fc.enabled = was; Say($"  the land's top {top:0} m, {new Vector2(crown.x - c.x, crown.z - c.z).magnitude:0} m from where he wakes, {top - c.y:0} m over it");
        }
        // -l12kAbove: the start place from 45 m up, looking straight down, up = +z, the fog off for this one picture
        static void Above(Camera cam, Vector3 q)
        {
            bool fogWas = RenderSettings.fog; RenderSettings.fog = false; cam.transform.position = q + Vector3.up * 45f; cam.transform.rotation = Quaternion.LookRotation(Vector3.down, Vector3.forward); Still(cam, $"{tag}_start_from_above"); RenderSettings.fog = fogWas; Say("  FORCED for the still from above: Unity's own fog off");
        }
        static void Still(Camera cam, string name)
        {
            var rt = RenderTexture.GetTemporary(1280, 720, 24); var old = cam.targetTexture; cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt; var tex = new Texture2D(1280, 720, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0); tex.Apply(); RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt); File.WriteAllBytes(Path.Combine(dir, name + ".png"), tex.EncodeToPNG()); Object.DestroyImmediate(tex);
        }
        // the gate's walk: 1 m steps towards the forest's middle and on, each the straightest that does not go over a step or a steep place (over 0.7 m of height in the next metre, 1.6 m in the next three) or into water.
        // He is moved, not walked, so a bank he would climb down or go round would else be a drop. The straight line's own worst steps are said beside it: the way must not hide a cliff from the reader
        static readonly List<Vector2> way = new List<Vector2>(); static bool dieWanted = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-l12kDie") >= 0; static bool sawBlack; static Vector2 woke; static GE.Survival.FireScene.ColdBody cold;
        static void LayWay(TerrainOne t, Vector2 from, Vector2 to, int metres)
        {
            way.Clear(); way.Add(from); var g = t.Gen; float H(Vector2 q) => g.Height(q.x, q.y); bool Wet(Vector2 q) => g.WaterLevel(q.x, q.y) > g.Height(q.x, q.y); var d0 = (to - from).normalized; var p = from; int bent = 0, stuck = 0; float worst1 = 0f, worst3 = 0f, line1 = 0f, line3 = 0f, lineAt = 0f, last = 0f;
            for (int k = 0; k < metres; k++) { float s1 = Mathf.Abs(H(from + d0 * (k + 1)) - H(from + d0 * k)), s3 = H(from + d0 * k) - H(from + d0 * (k + 3)); if (s1 > line1) { line1 = s1; lineAt = k; } line3 = Mathf.Max(line3, s3); }
            var goal = from + d0 * metres * 1.5f;
            for (int k = 0; k < metres; k++)
            {
                var d = (goal - p).normalized; float bestC = 1e9f; var bestD = d; float bestA = 0f;
                for (int a = -12; a <= 12; a++) { float r = a * 12.5f * Mathf.Deg2Rad, ca = Mathf.Cos(r), sa = Mathf.Sin(r); var v = new Vector2(d.x * ca - d.y * sa, d.x * sa + d.y * ca); float h = H(p), s1 = Mathf.Abs(H(p + v) - h), s3 = Mathf.Abs(H(p + v * 3f) - h); bool no = s1 > 0.7f || s3 > 1.6f || Wet(p + v) || Wet(p + v * 3f); float c = Mathf.Abs(a) + 0.5f * Mathf.Abs(a - last) + s3 * 2f + (no ? 1000f + 100f * s1 : 0f); if (c < bestC) { bestC = c; bestD = v; bestA = a; } }
                if (bestC >= 1000f) stuck++; if (bestA != 0f) bent++; last = bestA; var n = p + bestD; worst1 = Mathf.Max(worst1, Mathf.Abs(H(n) - H(p))); if (way.Count > 2) worst3 = Mathf.Max(worst3, H(way[way.Count - 3]) - H(n)); p = n; way.Add(p);
            }
            Say($"  the gate's way: {metres} m, {bent} steps bent off the straight line, ends {(p - from).magnitude:0} m from its start; its worst step {worst1:0.00} m in 1 m, {worst3:0.00} m down in 3 m; the straight line's worst {line1:0.00} m in 1 m ({lineAt:0} m on), {line3:0.00} m down in 3 m; land {H(from):0.0} m at its start, {H(p):0.0} m at its end"); Check(stuck == 0, $"a way without a drop or water was found ({stuck} steps had none)");
        }
        static Vector2 WayAt(float m) { int i = Mathf.Clamp(Mathf.FloorToInt(m), 0, way.Count - 2); return Vector2.Lerp(way[i], way[i + 1], Mathf.Clamp01(m - i)); }
        // -l12kDie: a true fall, the game's own death and restart; then the world must be whole again
        static void DieStep(TerrainOne t, float now, bool black)
        {
            if (step == 20) { cold = Object.FindAnyObjectByType<GE.Survival.FireScene.ColdBody>(); var p = t.Player.transform.position; t.Player.Teleport(p + Vector3.up * 14f, 0f); sawBlack = false; step = 21; stepAt = now; Say($"  FORCED for the restart: he is let go 14 m over the ground at {p.x:0}, {p.z:0}"); return; }
            if (step == 21) { if (black) { sawBlack = true; step = 22; stepAt = now; Say($"  the restart's black came; errors so far {errors.Count}"); } else if (now - stepAt > 30f) { Check(false, $"he died and a restart began (health {(cold ? cold.Health : -1f):0}, dying {(cold && cold.Dying)})"); dieWanted = false; step = 5; } return; }
            if (step == 22) { if (t && t.Ready && !black) { step = 23; stepAt = now; } else if (now - stepAt > 300f) { Check(false, "the world came back within 300 s"); dieWanted = false; step = 5; } return; }
            if (step == 23 && now - stepAt > 6f)
            {
                var p = t.Player.transform.position; cold = Object.FindAnyObjectByType<GE.Survival.FireScene.ColdBody>(); float off = (new Vector2(p.x, p.z) - woke).magnitude, g = t.Ground.SurfaceHeight(p.x, p.z); Check(cold && !cold.Dying && cold.Health > 90f, $"after the restart he lives: health {(cold ? cold.Health : -1f):0}"); Check(off < 5f && Mathf.Abs(p.y - g) < 3f, $"he wakes where he first woke, on the ground: {off:0.0} m from it, {p.y - g:0.00} m over it");
                if (forest) { var f = t.Gen.Valley.Forest; fw = GE.Survival.Camp.ForestWood.I; var v = t.ForestView; Check(f != null && fw && v && v.TreesUp > 100, $"the forest stands again: {(v ? v.TreesUp : 0)} trees drawn or held; felled ones forgotten: {(fw ? fw.Felled : -1)}"); }
                dieWanted = false; step = 5;
            }
        }
        // the forest: he is put in the middle of the live trees; they are the axe's own there; one is felled with the axe's own strikes
        static GE.Survival.Camp.ForestWood fw; static GE.Survival.FireScene.WoodAxe axe; static GE.Survival.FireScene.WoodAxe.Standing tree; static float stepAt; static int wood0, felled0, frames; static float slow, sum; static float nextHit;
        static void IntoForest(TerrainOne t, float now)
        {
            var f = t.Gen.Valley.Forest; Check(f != null, "a forest on the land"); if (f == null) { step = 5; return; }
            var wake = Wake(t); var to = (f.Centre - wake).normalized; var q = wake + to * 190f; float best = 1e9f; for (int a = -6; a <= 6; a++) { float r = Mathf.Atan2(to.x, to.y) + a * 0.12f; var c = wake + new Vector2(Mathf.Sin(r), Mathf.Cos(r)) * 190f; float sl = t.Gen.SlopeDeg(c.x, c.y) + (t.Gen.WaterLevel(c.x, c.y) > t.Gen.Height(c.x, c.y) ? 90f : 0f); if (sl < best) { best = sl; q = c; } }
            foreach (var tr in f.Near(q.x, q.y, 3f)) { var d = q - tr.Pos; if (d.magnitude < 1f) q = tr.Pos + (d.sqrMagnitude > 0.001f ? d.normalized : Vector2.right) * 1.2f; }
            t.Player.Teleport(new Vector3(q.x, t.Gen.Height(q.x, q.y) + 1.2f, q.y), Mathf.Atan2(to.x, to.y) * Mathf.Rad2Deg); Say($"  FORCED for the forest: he is put at {q.x:0}, {q.y:0}, {(q - wake).magnitude:0} m from where he wakes ({wake.x:0}, {wake.y:0})"); ClockTo(false); stepAt = now; step = 6;
        }
        static void ForestStep(TerrainOne t, float now)
        {
            var f = t.Gen.Valley.Forest; var p = t.Player.transform.position; var v = t.ForestView;
            if (step == 6 && now - stepAt > 8f)
            {
                fw = GE.Survival.Camp.ForestWood.I; axe = Object.FindAnyObjectByType<GE.Survival.FireScene.WoodAxe>(); int want = 0, lies = 0; foreach (var q in f.Near(p.x, p.z, 17f)) if (q.Kind == ForestTreeKind.Fallen) lies++; else want++; Say($"  fallen trunks within 17 m: {lies}; lying as the game's own wood: {fw?.LyingNear}"); Check(fw && fw.Real >= want && want > 20, $"the trees near him are the axe's own: {(fw ? fw.Real : 0)} real, {want} within 17 m; {v.TreesUp} drawn or held in {v.TilesUp} tiles");
                var sn = Object.FindAnyObjectByType<GE.Survival.One.OneRig>()?.Snow; if (sn) { float sIn = sn.ShelterAt(p, 1f), sStart = f.Alive(Wake(t).x, Wake(t).y); var r = sn.ReadingAt(p); var hook = sn.StandShelter; sn.StandShelter = null; var r0 = sn.ReadingAt(p); sn.StandShelter = hook; Check(sIn >= f.K.FullShelter - 0.01f && sStart == 0f, $"sheltered among the trees: {sIn:0.00}; where he wakes gets none from them ({sStart:0.00})"); if ((Wake(t) - f.Start).magnitude > 1f) Say($"  control: he wakes at {Wake(t).x:0}, {Wake(t).y:0}; the old start ({f.Start.x:0}, {f.Start.y:0}) is {(f.Alive(f.Start.x, f.Start.y) >= 1f ? "whole forest" : "NOT whole forest")} (alive {f.Alive(f.Start.x, f.Start.y):0.00}, {f.Near(f.Start.x, f.Start.y, 14f).Count} trees within 14 m)"); Say($"  he feels {r.FeltC:0.0} C in the forest at midday, {r0.FeltC:0.0} C on the same spot without the trees' shelter; wind {r.WindMs:0.0} of {r.OpenWindMs:0.0} m/s; snow {t.Ground.SurfaceHeight(p.x, p.z) - t.Gen.Height(p.x, p.z):0.00} m deep here"); WindTest(sn, p, sIn); } else Check(false, "a snow rig");
                int off = 0; if (fw) foreach (var s in fw.Standing) if (!axe.Trees.Contains(s) || !s.Go) off++; Check(off == 0, $"{off} of them unknown to the axe"); frames = 0; sum = slow = 0f; Ends(t, "where he is put"); BigRocks(t); ForestStills(t, "day"); step = 7; stepAt = now;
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
            if (step == 10 && now - stepAt > 2f) { Check(fw.Felled == 1, $"{fw.Felled} tree felled, by the forest's own count"); felledAt = new Vector2(tree.At.x, tree.At.z); back = p; var c = Wake(t); t.Player.Teleport(new Vector3(c.x, t.Gen.Height(c.x, c.y) + 1.2f, c.y), 0f); step = 11; stepAt = now; }
            if (step == 11 && now - stepAt > 6f) { int live = 0; foreach (var q in f.Near(p.x, p.z, fw.dropM + 1f)) if (!q.Burnt) live++; Check(fw.Real <= live + 1, $"away from them they are drawn again: {fw.Real} real, {live} live trees stand within {fw.dropM + 1f:0} m of where he wakes (one more may be the stand's first), {fw.BurntNear} burnt ones with a body there"); t.Player.Teleport(back + Vector3.up, 0f); step = 12; stepAt = now; }
            if (step == 12 && now - stepAt > 8f)
            {
                bool again = false; foreach (var s in axe.Trees) if ((new Vector2(s.At.x, s.At.z) - felledAt).magnitude < 0.2f) again = true; Check(!again && fw.Felled == 1 && fw.Real > 20, $"back again: {fw.Real} real, the felled one {(again ? "stands again" : "stays felled")}");
                step = 13; walkFrom = t.Player.transform.position; LayWay(t, new Vector2(walkFrom.x, walkFrom.z), f.Centre, 200); stepAt = now; ProfileOn(); Cpu(true); frames = longF = 0; sum = slow = 0f;
            }
            // a walk of 40 s at 5 m/s from tree to tree towards the middle and on: what a frame costs while new trees come up round him
            if (step == 13)
            {
                float s = now - stepAt; if (s > 2f) { float dt = Time.unscaledDeltaTime; frames++; sum += dt; slow = Mathf.Max(slow, dt); if (dt > 0.1f) longF++; float ours = fw.WorkMs + v.WorkMs; oursMax = Mathf.Max(oursMax, ours); if (ours > 20f) oursLong++; mostReal = Mathf.Max(mostReal, fw.Real); }
                if (s > 42f) { Say($"  walking through it, 200 m at 5 m/s (FORCED: moved, no key): {1000f * sum / Mathf.Max(1, frames):0.0} ms a frame, slowest {1000f * slow:0} ms, {longF} frames over 100 ms of {frames}; the forest's own work {oursMax:0} ms at the most, over 20 ms in {oursLong} frames; most real trees at once {mostReal} (batch, home PC; no pass mark)"); Say($"  this gate's own step in the walk: {ownMax:0} ms at the most"); ProfileOff(); CpuSum(); ToSlope(t); step = 14; stepAt = now; return; }
                float go = Mathf.Min(way.Count - 1.01f, Mathf.Max(0f, s - 2f) * 5f); var at = WayAt(go); var d = (WayAt(go + 1f) - WayAt(go - 1f)).normalized; long own0 = System.Diagnostics.Stopwatch.GetTimestamp();
                t.Player.Teleport(new Vector3(at.x, t.Player.SupportHeight(at.x, at.y) + 0.1f, at.y), Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg); t.Player.Controller.Move(Vector3.down * 0.3f); /* onto the ground every frame: held 0.1 m over it he never stood, and a way downhill added up to one long fall */ ownMax = Mathf.Max(ownMax, (System.Diagnostics.Stopwatch.GetTimestamp() - own0) * 1000f / System.Diagnostics.Stopwatch.Frequency);
                Cpu(false); ProfileRead(false);
            }
            if (step == 14 && now - stepAt > 10f) { Ends(t, $"on a slope of {t.Gen.SlopeDeg(p.x, p.z):0} degrees"); SlopeStill(t); ToOpen(t); step = 18; stepAt = now; }
            if (step == 18 && now - stepAt > 12f) { if (!BareSpot(t)) { ToOpen(t); stepAt = now; return; } ClearSnow(); LayFire(t); FireSnow("just laid"); ClockTo(true); step = 15; stepAt = now; }
            if (step == 15 && now - stepAt > 12f) { FireSnow("burning 12 s, before the blizzard"); FireStills(t); snow = Object.FindAnyObjectByType<GE.Survival.One.OneRig>().Snow; nightRig = Object.FindAnyObjectByType<GE.Survival.FireScene.NightScene>(); if (nightRig) nightRig.enabled = false; snow.SetWeatherNow(GE.Survival.Snow.WeatherKind.Blizzard); snow.Weather.WindAdd = 0f; Say("  FORCED for the fire's wind: a blizzard, the night scene that sets the weather switched off"); step = 16; stepAt = now; kgFrom = -1f; }
            // the fire's own wind in a blizzard, 10 s with the forest's shelter, 10 s with that shelter taken away (the same fire, the same place)
            if (step == 16 || step == 17)
            {
                float s = now - stepAt; if (s > 5f) { if (kgFrom < 0f) { kgFrom = FireKg(); kgAt = Time.time; windSum = openSum = 0f; windN = 0; } var g = FireGroup(); if (g != null) { windSum += g.WindMs; openSum += snow.Weather.WindMs; windN++; } }
                if (s > 15f)
                {
                    FireSnow(step == 16 ? "after 15 s of blizzard" : "after 30 s of blizzard");
                    float w = windSum / Mathf.Max(1, windN), o = openSum / Mathf.Max(1, windN), eat = (kgFrom - FireKg()) / Mathf.Max(0.1f, Time.time - kgAt) * 60f; Check(windN > 20 && o > 5f, $"a fire burns in a real wind: {windN} readings, {o:0.0} m/s in the open");
                    if (step == 16) { windIn = w / Mathf.Max(0.1f, o); eatIn = eat; Say($"  the fire's own wind {w:0.0} m/s with the forest's shelter, it eats {eat:0.000} kg a minute"); hookWas = snow.StandShelter; snow.StandShelter = null; Say($"  what else shelters the fire there: the land and walls {snow.FireShelterAt(fireAt):0.00}, the forest {Mathf.Clamp01(hookWas != null ? hookWas(fireAt) : 0f):0.00}, the drifted snow and a ring of stones {DriftShelter():0.00}"); step = 17; stepAt = now; kgFrom = -1f; }
                    else { snow.StandShelter = hookWas; float bare = w / Mathf.Max(0.1f, o); Say($"  the fire's own wind {w:0.0} m/s with that shelter taken away (FORCED), it eats {eat:0.000} kg a minute"); Check(windIn < 0.05f && bare > 0.2f, $"the forest shelters a fire: {100f * windIn:0} % of the open wind reaches it, {100f * bare:0} % without the forest's shelter"); snow.SetWeatherNow(GE.Survival.Snow.WeatherKind.Calm); if (nightRig) nightRig.enabled = true; step = 5; }
                }
            }
        }
        // every trunk's lower rim, drawn and real, against the land under it: 0.1 m into the ground at least, so no end shows in any snow
        static void Ends(TerrainOne t, string where)
        {
            var l = new List<Vector3>(); t.ForestView.Ends(l); int drawn = l.Count; fw.Ends(l); int bad0 = 0; float least = 1e9f; foreach (var q in l) { float under = Mathf.Min(t.Gen.Height(q.x, q.z), t.GroundTopAt(q)) - q.y; least = Mathf.Min(least, under); if (under < 0.1f) bad0++; }
            Check(l.Count > 1000 && l.Count > drawn && bad0 == 0, $"no trunk's end shows {where}: {l.Count} rim points ({l.Count - drawn} of real trees), {bad0} less than 10 cm under the snow and the ground, the least {100f * least:0} cm"); t.ForestView.Feet(out int feet, out int wrong); Check(feet > 500 && wrong <= feet / 50, $"snow is piled round the trunks: {feet} piles, {wrong} of {feet * 16} points not lying on the snow as they should (red over {feet / 50})");
        }
        // big rocks standing in the forest away from the river: by name, as their owners' code calls them (a number, no pass mark until both rules ask the forest)
        static void BigRocks(TerrainOne t)
        {
            var f = t.Gen.Valley.Forest; int c = 0, cBad = 0, b = 0, bBad = 0; foreach (var x in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None))
            { bool cover = x.name.StartsWith("CoverRock_") && !x.name.Contains("drift") && x.parent && x.parent.name == "CW cover rocks", bould = x.name.ToLowerInvariant().StartsWith("boulder") || x.name.StartsWith("Lone boulder"); if (!cover && !bould) continue; var q = x.position; if (f.Share(q.x, q.z) <= 0f) continue; bool no = !f.BigRockMayLie(q.x, q.z); if (cover) { c++; if (no) cBad++; } else { b++; if (no) bBad++; } }
            Say($"  big rocks in the forest: {c} cover rocks, {cBad} of them away from the river; {b} lone boulders near him, {bBad} away from the river");
        }
        // was a long frame this thread's own work? its processor time against the clock, and how busy the whole PC was (Windows' own counters, 16 ms steps)
        [System.Runtime.InteropServices.DllImport("kernel32.dll")] static extern System.IntPtr GetCurrentThread();
        [System.Runtime.InteropServices.DllImport("kernel32.dll")] static extern bool GetThreadTimes(System.IntPtr h, out long made, out long ended, out long kernel, out long user);
        [System.Runtime.InteropServices.DllImport("kernel32.dll")] static extern bool GetSystemTimes(out long idle, out long kernel, out long user);
        static long cpuT, cpuMain, cpuIdle, cpuAll, cpuOwn; static int cpuLong, cpuStarved, cpuFrames; static double cpuWallAll, cpuIdleSum, cpuAllSum, cpuOwnSum;
        static int OtherUnity() { int n = 0; foreach (var q in System.Diagnostics.Process.GetProcessesByName("Unity")) n++; return n; }
        static void Cpu(bool start)
        {
            long t = System.Diagnostics.Stopwatch.GetTimestamp(); GetThreadTimes(GetCurrentThread(), out _, out _, out long k, out long u); GetSystemTimes(out long idle, out long sk, out long su); long own = System.Diagnostics.Process.GetCurrentProcess().TotalProcessorTime.Ticks;
            if (start) { cpuLong = cpuStarved = cpuFrames = 0; cpuWallAll = cpuIdleSum = cpuAllSum = cpuOwnSum = 0; Say($"  Unity programs running as the walk starts, this one and its helpers too: {OtherUnity()}"); }
            else
            {
                double wall = (t - cpuT) * 1000.0 / System.Diagnostics.Stopwatch.Frequency, main = (k + u - cpuMain) / 1e4, id = (idle - cpuIdle) / 1e4, all = (sk + su - cpuAll) / 1e4, mine = (own - cpuOwn) / 1e4; cpuFrames++; cpuWallAll += wall; cpuIdleSum += id; cpuAllSum += all; cpuOwnSum += mine;
                if (wall > 100.0) { cpuLong++; if (main < 0.5 * wall) cpuStarved++; Say($"  CPU long frame {wall:0} ms: this thread ran {main:0} ms of it; the PC {(all > 0 ? 100 * (1 - id / all) : 0):0} % busy, {(all > 0 ? 100 * mine / all : 0):0} % of it all this game"); }
            }
            cpuT = System.Diagnostics.Stopwatch.GetTimestamp(); cpuMain = k + u; cpuIdle = idle; cpuAll = sk + su; cpuOwn = own;
        }
        static void CpuSum() => Say($"  CPU over the walk: {cpuFrames} frames, {cpuLong} over 100 ms, in {cpuStarved} of them this thread ran less than half the time; the PC {(cpuAllSum > 0 ? 100 * (1 - cpuIdleSum / cpuAllSum) : 0):0} % busy, this game {(cpuAllSum > 0 ? 100 * cpuOwnSum / cpuAllSum : 0):0} % of all it has; Unity programs as it ends {OtherUnity()}");
        static float GroundTopAt(this TerrainOne t, Vector3 q) => t.Ground.Contains(q.x, q.z) ? t.Ground.SurfaceHeight(q.x, q.z) : 1e9f;
        static void ToSlope(TerrainOne t)
        {
            var f = t.Gen.Valley.Forest; float best = -1f; var at = f.Centre; for (float z = -280f; z <= 280f; z += 8f) for (float x = -280f; x <= 280f; x += 8f) { var c = f.Centre + new Vector2(x, z); if (f.Alive(c.x, c.y) < 1f || t.Gen.WaterLevel(c.x, c.y) > t.Gen.Height(c.x, c.y)) continue; float d = t.Gen.SlopeDeg(c.x, c.y); if (d > 28f || d < best) continue; if (f.Near(c.x, c.y, 14f).Count < 14) continue; best = d; at = c; }
            t.Player.Teleport(new Vector3(at.x, t.Gen.Height(at.x, at.y) + 1.2f, at.y), 0f); ClockTo(false); Say($"  FORCED for the slope: he is put at {at.x:0}, {at.y:0}, {best:0} degrees");
        }
        // the fire's place: level ground deep in the forest with the least land rising upwind, so what shelters the fire there is the trees (the slope of the picture before stops the wind by itself)
        static void ToOpen(TerrainOne t)
        {
            var f = t.Gen.Valley.Forest; var w = Object.FindAnyObjectByType<GE.Survival.One.OneRig>().Snow.WindToward.normalized; float best = 1e9f; var at = f.Centre;
            for (float z = -280f; z <= 280f; z += 8f) for (float x = -280f; x <= 280f; x += 8f)
            {
                var c = f.Centre + new Vector2(x, z); if (f.Alive(c.x, c.y) < 1f || t.Gen.WaterLevel(c.x, c.y) > t.Gen.Height(c.x, c.y) || t.Gen.SlopeDeg(c.x, c.y) > 8f || f.Near(c.x, c.y, 14f).Count < 14) continue; bool had = false; foreach (var q in tried) if ((q - c).sqrMagnitude < 70f * 70f) had = true; if (had) continue;
                float h = t.Gen.Height(c.x, c.y), up = -1f; for (float d = 2f; d <= 60f; d += 2f) up = Mathf.Max(up, (t.Gen.Height(c.x - w.x * d, c.y - w.y * d) - h) / d); if (up < best) { best = up; at = c; }
            }
            tried.Add(at); t.Player.Teleport(new Vector3(at.x, t.Gen.Height(at.x, at.y) + 1.2f, at.y), 0f); Say($"  FORCED for the fire: he is put at {at.x:0}, {at.y:0}, level ground among the trees; the land upwind rises {best * 100f:0} in 100 at the most");
        }
        // SHELTER-CHECK-1: a fire takes the best of its shelters, so where drifted snow, stones or the land already stop the wind the forest has nothing left to show (seeds 1, 2, 4, 19 on 31 Dec: 55 to 100 % stopped
        // without it). The fire is laid at the spot near him, among the trees, where everything BUT the forest shelters least; over MostOther he is put in another part of the forest, Parts times at the most
        const float MostOther = 0.5f; const int Parts = 5; static readonly List<Vector2> tried = new List<Vector2>(); static bool spotKnown; static Vector3 bestSpot; static float bestOther = 9f;
        static float OtherShelter(Vector3 at)
        {
            var sn = Object.FindAnyObjectByType<GE.Survival.One.OneRig>().Snow; var hook = sn.StandShelter; sn.StandShelter = null; float land = sn.FireShelterAt(at); sn.StandShelter = hook; var was = fireAt; fireAt = at; float drift = DriftShelter(); fireAt = was; return Mathf.Max(land, drift);
        }
        static bool BareSpot(TerrainOne t)
        {
            var f = t.Gen.Valley.Forest; var p = t.Player.transform.position; float least = 9f, most = 0f; int n = 0; var at = p;
            for (float z = -24f; z <= 24f; z += 2f) for (float x = -24f; x <= 24f; x += 2f)
            {
                var c = new Vector2(p.x + x, p.z + z); if (f.Alive(c.x, c.y) < 1f || t.Gen.WaterLevel(c.x, c.y) > t.Gen.Height(c.x, c.y) || t.Gen.SlopeDeg(c.x, c.y) > 10f || f.Near(c.x, c.y, 1.2f).Count > 0 || f.Near(c.x, c.y, 14f).Count < 14) continue;
                var q = new Vector3(c.x, t.Ground.SurfaceHeight(c.x, c.y), c.y); float o = OtherShelter(q); n++; most = Mathf.Max(most, o); if (o < least) { least = o; at = q; }
            }
            Say($"  a spot for the fire: {n} asked within 24 m of him, what is not the forest shelters {least:0.00} at the least, {most:0.00} at the most, at {at.x:0}, {at.z:0}"); if (n > 0 && least < bestOther) { bestOther = least; bestSpot = at; }
            if (least > MostOther && tried.Count < Parts) return false; if (bestOther > 8f) return true; // no spot at all: the fire is laid beside him as before, and the check says what it finds
            spotKnown = true; var stand = bestSpot + Vector3.back * 3f; float sl = 1e9f; for (int a = 0; a < 24; a++) { var q = bestSpot + Quaternion.Euler(0f, 15f * a, 0f) * Vector3.forward * 3f; float s = t.Gen.SlopeDeg(q.x, q.z) + (f.Near(q.x, q.z, 0.8f).Count > 0 ? 90f : 0f); if (s < sl) { sl = s; stand = q; } }
            t.Player.Teleport(new Vector3(stand.x, t.Gen.Height(stand.x, stand.z) + 1.2f, stand.z), 0f); return true;
        }
        // the drift's shelter is the angle up to the snow upwind, so the hollow a fire melts for itself shelters it. That is the game's own and right, but it hides what the forest does: the snow is taken away round the fire first
        // (FORCED), wide enough that its edge is under the least angle that shelters. -l12kPit leaves the snow, to see the hollow at work
        const float ClearM = 12f;
        static void ClearSnow()
        {
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-l12kPit") >= 0) { Say("  the snow round the fire is left (-l12kPit)"); return; }
            var d = Object.FindAnyObjectByType<GE.Survival.One.OneRig>().Snow.Field.Data; var c = spotKnown ? bestSpot : fireAt; int n = 0, a0 = int.MaxValue, b0 = int.MaxValue, a1 = -1, b1 = -1;
            for (int j = 0; j < d.Nz; j++) for (int i = 0; i < d.Nx; i++)
            {
                float x = d.Origin.x + i * d.Cell - c.x, z = d.Origin.y + j * d.Cell - c.z; if (x * x + z * z > ClearM * ClearM) continue; float s = d.SnowAt(i, j); if (s <= 0f) continue;
                d.AddSnowQuiet(i, j, -s); n++; a0 = Mathf.Min(a0, i); b0 = Mathf.Min(b0, j); a1 = Mathf.Max(a1, i); b1 = Mathf.Max(b1, j);
            }
            if (a1 >= 0) d.MarkSnowChanged(a0, b0, a1, b1); Say($"  FORCED for the fire: the snow taken away within {ClearM:0} m of it, {n} points");
        }
        static void FireSnow(string when)
        {
            var sn = Object.FindAnyObjectByType<GE.Survival.One.OneRig>().Snow; var w = sn.WindToward.normalized; string up = ""; foreach (float m in new[] { 1f, 2f, 4f }) up += $" {sn.Field.DepthAt(fireAt.x - w.x * m, fireAt.z - w.y * m):0.00}";
            Say($"  the snow at the fire, {when}: {sn.Field.DepthAt(fireAt.x, fireAt.z):0.00} m deep, 1, 2 and 4 m upwind{up}; the drift and stones shelter {DriftShelter():0.00}; wind toward {sn.WindToward.x:0.00}, {sn.WindToward.y:0.00}");
        }
        static void SlopeStill(TerrainOne t)
        {
            var fc = t.Camera; var cam = fc ? fc.Cam : Camera.main; if (!cam) return; bool was = fc && fc.enabled; if (fc) fc.enabled = false; var p0 = cam.transform.position; var r0 = cam.transform.rotation; var p = t.Player.transform.position;
            float gx = t.Gen.Height(p.x + 3f, p.z) - t.Gen.Height(p.x - 3f, p.z), gz = t.Gen.Height(p.x, p.z + 3f) - t.Gen.Height(p.x, p.z - 3f); var across = new Vector3(-gz, 0f, gx).normalized; var e = p + across * 3f; e.y = t.Ground.SurfaceHeight(e.x, e.z) + 1.7f; cam.transform.position = e; cam.transform.LookAt(e + across * 10f - Vector3.up * 1.2f); Still(cam, $"{tag}_day_7_on_a_slope");
            cam.transform.position = p0; cam.transform.rotation = r0; if (fc) fc.enabled = was;
        }
        // a real fire of the game's own wood, lit, 3 m from him on the trees' side: only its laying is forced
        static readonly List<GE.Survival.Fire.WoodPiece> laid = new List<GE.Survival.Fire.WoodPiece>(); static Vector3 fireAt; static GE.Survival.Snow.SnowRig snow; static GE.Survival.FireScene.NightScene nightRig; static System.Func<Vector3, float> hookWas; static float kgFrom, kgAt, windSum, openSum, windIn, eatIn; static int windN;
        static void LayFire(TerrainOne t)
        {
            var rig = Object.FindAnyObjectByType<GE.Survival.FireScene.WoodFireRig>(); var p = t.Player.transform.position; var f = t.Gen.Valley.Forest; float best = 1e9f; fireAt = p + Vector3.forward * 3f; laid.Clear();
            for (int a = 0; a < 24; a++) { var q = p + Quaternion.Euler(0f, 15f * a, 0f) * Vector3.forward * 3f; float sl = t.Gen.SlopeDeg(q.x, q.z) + (f.Near(q.x, q.z, 1.2f).Count > 0 ? 90f : 0f); if (sl < best) { best = sl; fireAt = q; } } if (spotKnown) fireAt = bestSpot; fireAt.y = t.Ground.SurfaceHeight(fireAt.x, fireAt.z);
            for (int k = 0; k < 7; k++)
            {
                var dir = Quaternion.Euler(0f, k < 4 ? 0f : 90f, 0f) * Vector3.forward; var off = Quaternion.Euler(0f, k < 4 ? 90f : 0f, 0f) * Vector3.forward * ((k < 4 ? k - 1.5f : k - 5f) * 0.16f); var w = rig.W.MakeOf("branch", k < 4 ? 8f : 5f, 0.8f, 0.1f, fireAt, fireAt + dir * 0.8f); rig.W.Pieces.Add(w); rig.PlaceAt(w, fireAt + off, dir, false);
                for (int i = 0; i < w.S.Length; i++) { var g = w.S[i]; g.Heat = 1f; g.Charred = true; g.S = GE.Survival.Fire.SegState.Burning; w.S[i] = g; } laid.Add(w);
            }
            Say($"  FORCED for the fire: 7 branches laid alight at {fireAt.x:0}, {fireAt.z:0}, {FireKg():0.0} kg");
        }
        // the part of the fire's own shelter the rays above do not know: the drift window's horizon and the cobble ring
        static float DriftShelter() { var g = Object.FindAnyObjectByType<GE.Survival.FireScene.WoodFireRig>().W.Snow as GE.Survival.FireScene.GridWoodSnow; if (g == null) return -1f; var was = g.RayShelter; g.RayShelter = null; float v = g.ShelterAt(new Vector2(fireAt.x, fireAt.z)); g.RayShelter = was; return v; }
        static float FireKg() { float k = 0f; foreach (var w in laid) k += w.Kg; return k; }
        static GE.Survival.Fire.WoodGroup FireGroup() { var rig = Object.FindAnyObjectByType<GE.Survival.FireScene.WoodFireRig>(); foreach (var g in rig.W.Groups) if ((new Vector2(g.At.x - fireAt.x, g.At.z - fireAt.z)).magnitude < 1.5f) return g; return null; }
        static void FireStills(TerrainOne t)
        {
            var g = FireGroup(); Check(g != null && g.Burning > 0, $"the fire burns in the forest: {(g != null ? g.Kw : 0f):0.0} kW"); var fc = t.Camera; var cam = fc ? fc.Cam : Camera.main; if (!cam) return; bool was = fc && fc.enabled; if (fc) fc.enabled = false; var p0 = cam.transform.position; var r0 = cam.transform.rotation;
            var to = fireAt - t.Player.transform.position; to.y = 0f; var side = Quaternion.Euler(0f, 60f, 0f) * -to.normalized; var e = fireAt + side * 7f; e.y = t.Ground.SurfaceHeight(e.x, e.z) + 1.7f; cam.transform.position = e; cam.transform.LookAt(fireAt + Vector3.up * 0.9f); Still(cam, $"{tag}_night_8_a_fire_in_the_forest");
            cam.transform.position = p0; cam.transform.rotation = r0; if (fc) fc.enabled = was;
        }
        // -l12kProfile: the editor's own profiler over the walk; every frame over 100 ms is written out with the code that took it
        static bool prof; static int profSeen, profLong;
        static void ProfileOn() { prof = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-l12kProfile") >= 0; if (!prof) return; ProfilerDriver.ClearAllFrames(); ProfilerDriver.profileEditor = false; ProfilerDriver.enabled = true; UnityEngine.Profiling.Profiler.enabled = true; profSeen = -1; profLong = 0; Say("  the profiler is on for the walk (its own cost is in these numbers)"); }
        static void ProfileOff() { if (!prof) return; ProfileRead(true); ProfilerDriver.enabled = false; Say($"  profiled: {profLong} frames over 100 ms"); prof = false; }
        static void ProfileRead(bool last)
        {
            if (!prof) return; int to = ProfilerDriver.lastFrameIndex; for (int i = Mathf.Max(profSeen + 1, ProfilerDriver.firstFrameIndex); i >= 0 && i <= to; i++)
            {
                profSeen = i; using (var v = ProfilerDriver.GetHierarchyFrameDataView(i, 0, HierarchyFrameDataView.ViewModes.MergeSamplesWithTheSameName, HierarchyFrameDataView.columnTotalTime, false))
                { if (v == null || !v.valid || v.frameTimeMs <= 100f) continue; profLong++; Say($"  PROF frame {i}: {v.frameTimeMs:0} ms, s {Time.realtimeSinceStartup - stepAt:0.0}"); Tree(v, v.GetRootItemID(), 1); }
            }
        }
        static void Tree(HierarchyFrameDataView v, int id, int depth)
        {
            if (depth > 14) return; var kids = new List<int>(); v.GetItemChildren(id, kids); foreach (int k in kids) { float ms = v.GetItemColumnDataAsFloat(k, HierarchyFrameDataView.columnTotalTime); if (ms < 10f) continue; Say($"  PROF {new string(' ', depth * 2)}{v.GetItemName(k)}: {ms:0.0} ms, self {v.GetItemColumnDataAsFloat(k, HierarchyFrameDataView.columnSelfTime):0.0}, x{v.GetItemColumnData(k, HierarchyFrameDataView.columnCalls)}, garbage {v.GetItemColumnData(k, HierarchyFrameDataView.columnGcMemory)}"); Tree(v, k, depth + 1); }
        }
        static Vector3 walkFrom; static float ownMax; static int longF, mostReal, oursLong; static float oursMax;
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
            var fc = t.Camera; var cam = fc ? fc.Cam : Camera.main; if (!cam) return; Still(cam, $"{tag}_{when}_4_in_the_forest"); bool was = fc && fc.enabled; if (fc) fc.enabled = false; var p0 = cam.transform.position; var r0 = cam.transform.rotation; var p = t.Player.transform.position; var f = t.Gen.Valley.Forest; var wake = Wake(t);
            var side = Quaternion.Euler(0f, 90f, 0f) * new Vector3(f.Centre.x - wake.x, 0f, f.Centre.y - wake.y).normalized;
            cam.transform.position = p + side * 5f + Vector3.up * 1.7f; cam.transform.LookAt(p + side * 40f + Vector3.up * 3f); Still(cam, $"{tag}_{when}_5_eye_height");
            var e = new Vector3(wake.x, 0f, wake.y) + new Vector3(f.Centre.x - wake.x, 0f, f.Centre.y - wake.y).normalized * 60f; e.y = t.Gen.Height(e.x, e.z) + 2.2f; var on2 = e + (e - new Vector3(wake.x, e.y, wake.y)); on2.y = e.y; cam.transform.position = e; cam.transform.LookAt(on2 + Vector3.up * 2f); Still(cam, $"{tag}_{when}_6_burnt_to_live");
            cam.transform.position = p0; cam.transform.rotation = r0; if (fc) fc.enabled = was;
        }
        static void Done() { LandGeo.On = geoWas; EditorApplication.update -= Step; Application.logMessageReceived -= Heard; var land = LoopSceneTools.Land(); land.seed = seedWas; land.shape.valley.land12k = false; land.shape.valley.deadForest = false; SleeperStart.Set(false); if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-l12kDie") >= 0) Check(sawBlack, "the death and restart asked for did run"); Say(bad == 0 ? "PASS" : $"{bad} red"); EditorApplication.Exit(bad == 0 ? 0 : 1); }
        static void Step()
        {
            if (EditorApplication.timeSinceStartup - t0 > (framesOnly ? 1500 : 900)) { Check(false, "timeout"); Done(); return; }
            if (!EditorApplication.isPlaying || Time.frameCount == lastF) return; lastF = Time.frameCount; float now = Time.realtimeSinceStartup;
            try
            {
                var t = Object.FindAnyObjectByType<TerrainOne>(); bool black = blackUp != null && (bool)blackUp.GetValue(null);
                if (t && t.Ready && waterAt < 0f && t.WaterOnTheWay == null) { waterAt = now; waterDark = black; }
                if (step == 0 && t && t.Ready && !black)
                {
                    step = 1; liftAt = now; var p = t.Player.transform.position; woke = new Vector2(p.x, p.z); var v = t.Gen.Valley; float g = t.Ground.SurfaceHeight(p.x, p.z);
                    gapEnd = true; Say($"BLACK {now - black0:0.0} s from the press; the net {v.Net.BuildMs / 1000f:0.0} s, the land and its first window {t.GenerateMs / 1000f:0.0} s, near ground {t.RingMs / 1000f:0.0} s, far land {t.Far.BuildMs / 1000f:0.0} s; memory {System.GC.GetTotalMemory(false) / 1048576} MB managed, {UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong() / 1048576} MB in all");
                    Check(waterAt >= 0f && waterDark, waterAt < 0f ? $"the water's sheets are still on their way at the first picture ({t.WaterBodies} hang)" : $"every water sheet hung before the first picture: {t.WaterBodies} sheets, the last {waterAt - black0:0.0} s from the press"); { bool again = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-l12kSecond") >= 0, read = NetKeep.LastSaid.StartsWith("read"), kept = read || NetKeep.LastSaid.StartsWith("made:"); Check(NetKeep.Never || (!on ? NetKeep.LastSaid == "made, not kept" : again ? read : kept), (!on ? "today's land makes its net and keeps no file: " : again ? "a second start reads its net: " : "a start keeps its net: ") + NetKeep.LastSaid); } if (t.Gen.Valley?.Net != null) { var nn = t.Gen.Valley.Net; Say($"  net size: {nn.N} by {nn.N} cells of {nn.Cell:0.0} m, {nn.Rivers.Count} river lines, {(nn.N * (long)nn.N * 20L + 65536L) / 1048576f:0} MB of numbers; {nn.Tries} looks for a start, asked seed {nn.Seed}, used {nn.UsedSeed}; made or read in {nn.BuildMs / 1000.0:0.0} s, its erosion {nn.ErodeMs / 1000.0:0.0} s"); } Say($"  the net: {NetKeep.LastSaid}; Unity programs on the PC now: {System.Diagnostics.Process.GetProcessesByName("Unity").Length}");
                    Check(t.Land12kOn == on, $"the switch is {(on ? "on" : "off")}"); if (LandGeo.On) Check(LandGeo.Made == 1, $"the land's biomes and start are worked out once a start: {LandGeo.Made} times");
                    // the crash carries him off the start place, so the wood is counted where he wakes, not where the start is (seed 2, 12-31: he woke outside the forest)
                    if (LandGeo.On && t.Gen.Valley.Forest != null) { var fr = t.Gen.Valley.Forest; var at = new Vector2(p.x, p.z); int[] n = { 0, 0, 0 }; foreach (var q in fr.Near(at.x, at.y, 300f)) if (!q.Burnt) { float d = (q.Pos - at).magnitude; for (int k = 0; k < 3; k++) if (d <= 100f * (k + 1)) n[k]++; } Check(fr.Share(at.x, at.y) > 0.99f, $"he wakes inside the forest (share {fr.Share(at.x, at.y):0.00}): {n[0]} trees he can fell within 100 m, {n[1]} within 200, {n[2]} within 300"); }
                    Say($"  he is at {p}, the start place {t.StartSite}, the land's middle {t.LandMiddle}, its edge {t.LandEdgeM:0} m from there");
                    Check(t.InsideEdge(p), "he is inside the edge"); Check(Mathf.Abs(p.y - g) < 3f, $"he stands on the ground: {p.y - g:0.00} m over it"); { var wk = Wake(t); float shift = (wk - new Vector2(t.StartSite.x, t.StartSite.z)).magnitude; Check(new Vector2(p.x - wk.x, p.z - wk.y).magnitude < 210f, "he is within 210 m of the wreck's place"); Check(shift <= 230f + 1f, $"the wreck moved {shift:0.0} m from the start site, within the clear-ground search (CrashLayout SearchM 200 + SearchPastM 30 = 230 m)"); } { float off = (new Vector2(p.x, p.z) - Wake(t)).magnitude; if (t.Gen.CrashAt.HasValue) Check(off < 5f, $"he wakes where the game says the crash is: {off:0.0} m from it"); else Say($"  no crash place named by the land: the start place stands for it, {off:0} m from him"); } Check(!(v.WaterLevel(p.x, p.z) > g + 0.1f), "he is not in water");
                }
                // the stills: the clock is set to midday, then to midnight, nothing else is forced; 6 s each for the light to settle
                if (step == 1 && eyes && forest && now - liftAt > 8f) step = 40; if (step == 40) { EyesStep(t); return; }
                if (step == 1 && framesOnly && forest && now - liftAt > 8f) step = 19; if (step == 19 && t && t.Ready && !black) { FramesStep(t, now); return; } // FOREST-GEO-1: what a frame costs, Land12kFrames.cs
                if (step == 1 && feet && now - liftAt > 6f) { FeetStep(t); Done(); return; } // FAR-LAND-1: tree feet against the drawn far land
                if (step == 1 && rocks && now - liftAt > 6f) step = 50; if (step == 50) { RocksStep(t, now); return; } // FOREST-ROCKS-1
                if (step == 1 && quick && now - liftAt > 4f) { step = 5; liftAt -= 100f; }
                if (step == 1 && now - liftAt > 10f) { step = 2; ClockTo(false); }
                if (step == 2 && now - liftAt > 16f) { step = 4; Stills(t, "day"); ClockTo(true); }
                if (step == 4 && now - liftAt > 22f) { step = forest ? 6 : 5; Stills(t, "night"); if (forest) IntoForest(t, now); }
                // he died where the gate did not want it, or the scene is being loaded anew: said in words and ended, never read on
                if (step >= 1 && step < 20) { if (!cold) cold = Object.FindAnyObjectByType<GE.Survival.FireScene.ColdBody>(); if (!t || !t.Ready || black || (cold && cold.Dying)) { Check(false, $"he died or the world was loaded anew at the gate's step {step}: a fault of the gate's own walk, or something killed him (health {(cold ? cold.Health : -1f):0}, warmth {(cold ? cold.Warmth : -1f):0}, the land there {(bool)t}, black {black}); the FALL or death line is in the log"); for (int k = 0; k < errors.Count && k < 12; k++) Say("  " + errors[k]); Done(); return; } }
                if (step == 5 && dieWanted && now - liftAt > 23f) step = 20;
                if (step >= 20) { DieStep(t, now, black); return; }
                if (step >= 6) ForestStep(t, now);
                if (step == 5 && !dieWanted && now - liftAt > 23f) { step = 3; if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-l12kSleepers") >= 0) SleeperWhy.Run(t, Say); Say($"errors in the start: {errors.Count}"); for (int k = 0; k < errors.Count && k < 12; k++) Say("  " + (errors[k].Length > 400 ? errors[k].Substring(0, 400) : errors[k])); Check(errors.Count == 0, "no error"); Done(); }
            }
            catch (System.Exception e) { Check(false, "exception " + e); Done(); }
        }
    }
}
