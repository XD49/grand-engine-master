using System.Collections;
using System.Collections.Generic;
using GE.Survival.Dig2;
using GE.Survival.Fire;
using GE.Survival.One;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.FireScene.EditorTools
{
    // CUT-1 checkpoint (Survival_Fire2, day): the stand, then a thin pole felled and cut into lengths, then a thick 40 cm tree felled,
    // cut into rounds and every round split. The dig rig swings the axe for real (tool 5 held, its own swing time); the gate only
    // says which tree / piece each strike goes to (WoodAxe.GateTree / GateTarget) instead of steering the crosshair. Swings and game
    // seconds per stage, what the tree gave (pieces, kg), stills into reports/playtest/2026-12-12_cut1/.
    //   unity command --project-path . script eval "GE.Survival.FireScene.EditorTools.WoodCutGate.Run(); 1"
    public static class WoodCutGate
    {
        static readonly string Dir = System.Environment.GetEnvironmentVariable("PROBE_OUT") ?? "../reports/playtest/2026-12-12_cut1/";
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static bool running; static double t0; static int errors;
        static readonly List<string> results = new List<string>(); static string still; static Grabber grab;
        static OneRig O => Object.FindAnyObjectByType<OneRig>();
        static WoodFireRig R => Object.FindAnyObjectByType<WoodFireRig>();

        [MenuItem("Survival/CUT-1 gate (fell, cut, split)")]
        public static void Run()
        {
            if (EditorApplication.isPlaying) { Debug.LogError("CUTGATE: stop Play first"); return; }
            running = true; errors = 0; results.Clear(); still = null;
            System.IO.Directory.CreateDirectory(Dir); foreach (var f in System.IO.Directory.GetFiles(Dir, "*.png")) System.IO.File.Delete(f);
            Application.logMessageReceived += OnLog;
            EditorSceneManager.OpenScene("Assets/_Survival/Scenes/Survival_Fire2.unity");
            jobs.Clear(); jobs.Push(Gate()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step; EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static void OnLog(string msg, string stack, LogType type) { if (type == LogType.Error || type == LogType.Exception) { errors++; if (errors < 4) results.Add("error: " + msg); } }
        static void Log(string s) { results.Add(s); Debug.Log("CUTGATE " + s); }
        static void Done(string why)
        {
            running = false; EditorApplication.update -= Step; Application.logMessageReceived -= OnLog; Time.captureDeltaTime = 0f;
            var d = O ? O.Dig : null; if (d) { d.Hold = false; d.UseInput = true; d.HasAimOverride = false; }
            Debug.Log($"CUTGATE done ({why}), errors {errors}\n" + string.Join("\n", results));
            EditorApplication.isPlaying = false;
        }
        static void Step()
        {
            if (!running) return;
            if (EditorApplication.timeSinceStartup - t0 > 1500) { Done("timeout"); return; }
            if (!EditorApplication.isPlaying) return;
            try { while (jobs.Count > 0) { var top = jobs.Peek(); if (top.MoveNext()) { if (top.Current is IEnumerator inner) { jobs.Push(inner); continue; } break; } jobs.Pop(); } if (jobs.Count == 0) Done("done"); }
            catch (System.Exception e) { Debug.LogException(e); Done("exception"); }
        }
        static IEnumerator Frames(int n) { int f = Time.frameCount + n; while (Time.frameCount < f) yield return null; }
        static IEnumerator Shot(string name) { if (Application.isBatchMode) { Log($"still {name} skipped (batch: no screen)"); yield break; } yield return Frames(3); still = name; while (still != null && !Application.isBatchMode) yield return null; still = null; Log($"still {name}"); }
        static void EndOfFrame()
        {
            if (!running || still == null || !Application.isPlaying) return;
            var shot = ScreenCapture.CaptureScreenshotAsTexture(); if (!shot) return;
            System.IO.File.WriteAllBytes(Dir + still + ".png", shot.EncodeToPNG()); Object.DestroyImmediate(shot); still = null;
        }
        public sealed class Grabber : MonoBehaviour
        {
            void OnEnable() => StartCoroutine(Loop());
            IEnumerator Loop() { var w = new WaitForEndOfFrame(); while (true) { yield return w; EndOfFrame(); } }
        }
        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
        static float YawTo(Vector3 from, Vector3 to) { var d = Flat(to - from); return Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; }
        static Vector3 OnGround(Vector3 p) { p.y = O.Valley.Ground.SurfaceHeight(p.x, p.z); return p; }
        // the body at `from`, the camera turned to look at `at`
        static IEnumerator Stand(Vector3 from, Vector3 at, float pitch)
        {
            from = OnGround(from); float yaw = YawTo(from, at); O.Move.Place(from, yaw); var c = O.Valley.Camera; c.Yaw = yaw; c.Pitch = pitch; yield return Frames(6);
        }
        // the axe held down on what the gate names until `done` (or the swing budget runs out); swings and game seconds
        static int swings; static float secs;
        sealed class StandInGuide : ICutGuide { public void Needed(Vector3 near, float radiusM, List<NeededPiece> into) { if (into.Count == 0) into.Add(new NeededPiece(1.4f, 4f)); } }
        static IEnumerator Chop(WoodAxe axe, System.Func<bool> done, System.Func<Vector3> aim, int budget, System.Action<int, float> took = null)
        {
            var d = O.Dig; d.UseInput = false; d.SelectTool(Dig2Tool.Axe); int s0 = d.Swings; float g0 = Time.time;
            while (!done() && d.Swings - s0 < budget) { d.HasAimOverride = true; d.AimOverride = aim(); d.Hold = true; yield return null; }
            // counted when the job is done: the swing already wound up when the key lets go lands after it, wasted (not the rule's)
            int n = d.Swings - s0; float s = Time.time - g0;
            d.Hold = false; yield return Frames(30); d.HasAimOverride = false;
            swings += n; secs += s; took?.Invoke(n, s);
        }

        static IEnumerator Gate()
        {
            float give = Time.realtimeSinceStartup + 120f; while ((!O || !O.Ready || !R || !R.Ready) && Time.realtimeSinceStartup < give) yield return null;
            var o = O; var rig = R; if (!o || !o.Ready || !rig || !rig.Ready) { Log("scene not ready"); yield break; }
            if (!grab) grab = rig.gameObject.AddComponent<Grabber>();
            WoodAxe axe = null; give = Time.realtimeSinceStartup + 20f; while ((axe = rig.GetComponent<WoodAxe>()) == null || axe.Trees.Count == 0) { if (Time.realtimeSinceStartup > give) { Log("STUCK no axe stand"); yield break; } yield return null; }
            Time.captureDeltaTime = 1f / 30f; var feel = o.Dig.Settings.feel;
            Log($"stand: {axe.Trees.Count} trees ({axe.Trees.FindAll(t => t.Name == "pole").Count} poles, {axe.Trees.FindAll(t => t.Name == "snag").Count} snags, {axe.Trees.FindAll(t => t.Name == "thick").Count} thick); axe swing {o.Dig.SwingSeconds(Dig2Tool.Axe):0.00} s");
            var c = rig.CampAt;
            yield return Stand(c - Flat(rig.StoreAt - c).normalized * 2f, c + Flat(c - rig.StoreAt).normalized * 10f, 8f); yield return Shot("cut_00_stand");

            // 1: the nearest pole: felled, then cut into lengths
            WoodAxe.Standing pole = null; foreach (var t in axe.Trees) if (t.Name == "pole" && (pole == null || Flat(t.At - c).magnitude < Flat(pole.At - c).magnitude)) pole = t;
            if (pole == null) { Log("STUCK no pole"); yield break; }
            var toPole = Flat(pole.At - c).normalized; var side = Vector3.Cross(Vector3.up, toPole);
            yield return Stand(pole.At - toPole * 1.0f, pole.At, 12f); yield return Shot("cut_01_pole_standing");
            int fallN = 0; float fallS = 0f; axe.GateTree = pole; int felled0 = axe.Felled;
            yield return Chop(axe, () => pole.Falling || axe.Felled > felled0, () => pole.At + Vector3.up * 0.6f, 60, (n, s) => { fallN = n; fallS = s; });
            give = Time.realtimeSinceStartup + 20f; while (axe.Felled == felled0 && Time.realtimeSinceStartup < give) yield return null;
            var stem = axe.LastStem; if (stem == null) { Log("STUCK the pole did not fall"); yield break; }
            Log($"POLE {pole.ButtCm:0} cm x {pole.H:0.0} m: felled in {fallN} swings, {fallS:0.0} s; stem {stem.Len:0.00} m {stem.Kg:0.0} kg ({stem.Kind}); pieces now {rig.W.Pieces.Count}");
            yield return Stand(stem.Mid - side * 1.6f - toPole * 0.5f, stem.Mid, 22f); yield return Shot("cut_02_pole_down");
            int cutN = 0; float cutS = 0f; axe.GateTarget = stem; int r0 = axe.RoundsOff;
            yield return Stand(stem.Mid - side * 1.0f, stem.Mid, 25f);
            // CUT-1b guide leg: a stand-in ghost near needs one 1.4 m piece at least 4 cm thick: the ring starts there and shows it
            var guide = new StandInGuide(); WoodAxe.Guides.Add(guide); yield return Frames(3);
            { var st0 = axe.Stems.TryGetValue(stem.Id, out var s0) ? s0 : new Stem { ButtCm = stem.Cm, TopCm = stem.Cm, Len = stem.Len }; float gm = axe.CutM(stem, st0, out bool gneed); Log($"GUIDE a ghost near needs 1.4 m: the ring starts at {gm:0.00} m from the butt, shown as needed: {gneed}"); }
            int idBefore = 0; foreach (var q in rig.W.Pieces) idBefore = Mathf.Max(idBefore, q.Id);
            yield return Chop(axe, () => axe.GateTarget == null || WoodCut.NextCutM(axe.Cut, axe.Stems.TryGetValue(axe.GateTarget.Id, out var st) ? st : new Stem { ButtCm = axe.GateTarget.Cm, TopCm = axe.GateTarget.Cm, Len = axe.GateTarget.Len }) < 0f,
                () => axe.GateTarget != null ? axe.GateTarget.A + (axe.GateTarget.B - axe.GateTarget.A).normalized * 0.5f : stem.Mid, 60, (n, s) => { cutN = n; cutS = s; });
            WoodAxe.Guides.Remove(guide); { var lens = new System.Text.StringBuilder(); foreach (var q in rig.W.Pieces) if (q.Id > idBefore) lens.Append($"{q.Len:0.00} ({q.Kind}) "); Log($"GUIDE pieces from the pole cut, m: {lens}"); }
            Log($"POLE cut: {axe.RoundsOff - r0} lengths in {cutN} swings, {cutS:0.0} s; the pole in all {fallN + cutN} swings, {fallS + cutS:0.0} s");
            yield return Shot("cut_03_pole_lengths");
            axe.GateTarget = null;

            // 2: the nearest thick tree: felled, cut into rounds, every round split
            WoodAxe.Standing big = null; foreach (var t in axe.Trees) if (t.Name == "thick" && (big == null || Flat(t.At - c).magnitude < Flat(big.At - c).magnitude)) big = t;
            if (big == null) { Log("STUCK no thick tree"); yield break; }
            var toBig = Flat(big.At - c).normalized; var bs = Vector3.Cross(Vector3.up, toBig);
            yield return Stand(big.At - toBig * 1.2f, big.At + Vector3.up * 3f, 8f); yield return Shot("cut_04_thick_standing");
            { var cam = o.Valley.Camera; cam.Yaw = YawTo(o.Valley.Player.transform.position, big.At) + 55f; cam.Pitch = 22f; yield return Frames(6); yield return Shot("cut_04b_thick_guide_line"); }
            float kg0 = 0f; foreach (var p in rig.W.Pieces) kg0 += p.Kg;
            int bigFell = 0; float bigFellS = 0f; axe.GateTree = big; felled0 = axe.Felled; bool fallShot = false;
            var d0 = o.Dig; d0.UseInput = false; d0.SelectTool(Dig2Tool.Axe); int sw0 = d0.Swings; float tg0 = Time.time;
            while (axe.Felled == felled0 && d0.Swings - sw0 < 120)
            {
                d0.HasAimOverride = true; d0.AimOverride = big.At + Vector3.up * 0.6f; d0.Hold = !big.Falling; yield return null;
                if (big.Swings == big.Need / 2 && !fallShot && !d0.Throwing) { fallShot = true; var cam = o.Valley.Camera; cam.Yaw = YawTo(o.Valley.Player.transform.position, big.At) + 55f; cam.Pitch = 22f; still = "cut_05_thick_notch"; while (still != null && !Application.isBatchMode) yield return null; still = null; }
                if (big.Falling && big.FallT > 0.9f && still == null && !results.Contains("still cut_06_thick_falling")) { var cam = o.Valley.Camera; cam.Yaw = YawTo(o.Valley.Player.transform.position, big.At) + 50f; still = "cut_06_thick_falling"; while (still != null && !Application.isBatchMode) yield return null; still = null; Log("still cut_06_thick_falling"); }
            }
            d0.Hold = false; yield return Frames(30); d0.HasAimOverride = false; bigFell = d0.Swings - sw0; bigFellS = Time.time - tg0; swings += bigFell; secs += bigFellS;
            var bstem = axe.LastStem; if (bstem == null || axe.Felled == felled0) { Log("STUCK the thick tree did not fall"); yield break; }
            float crownKg = 0f; int crownN = 0; foreach (var p in rig.W.Pieces) if (p != bstem && Flat(p.Mid - big.At).magnitude < big.H + 2f && (p.Kind == "twig" || p.Kind == "stick" || p.Kind == "branch")) { crownKg += p.Kg; crownN++; }
            Log($"THICK {big.ButtCm:0} -> {big.TopCm:0} cm x {big.H:0.0} m: felled in {bigFell} swings, {bigFellS:0.0} s; stem {bstem.Len:0.00} m {bstem.Kg:0} kg; crown {crownN} pieces {crownKg:0.0} kg");
            yield return Stand(bstem.Mid - bs * 2.6f - toBig * 1.5f, bstem.Mid, 18f); yield return Shot("cut_07_thick_down");
            // rounds: the body beside the stem near the butt, moved along as the butt end walks
            axe.GateTarget = bstem; int bigCut = 0; float bigCutS = 0f; r0 = axe.RoundsOff; bool ringShot = false;
            for (int guard = 0; guard < 40 && axe.GateTarget != null; guard++)
            {
                var gt = axe.GateTarget; var st = axe.Stems.TryGetValue(gt.Id, out var s1) ? s1 : new Stem { ButtCm = gt.Cm, TopCm = gt.Cm, Len = gt.Len };
                float m = WoodCut.NextCutM(axe.Cut, st); if (m < 0f) break;
                var ax = (gt.B - gt.A).normalized; var cutAt = gt.A + ax * m;
                yield return Stand(cutAt - bs * 1.1f - ax * 0.2f, cutAt, 28f);
                int before = axe.RoundsOff;
                if (guard == 0) yield return Shot("cut_07b_next_cut_line");
                if (!ringShot && axe.RoundsOff - r0 == 3)
                {
                    ringShot = true; yield return Chop(axe, () => axe.Progress.TryGetValue(gt.Id, out var pg) && pg >= 4, () => cutAt + Vector3.up * gt.R, 6, (n, s) => { bigCut += n; bigCutS += s; });
                    yield return Shot("cut_08_ring_half");
                }
                yield return Chop(axe, () => axe.RoundsOff > before, () => cutAt + Vector3.up * gt.R, 40, (n, s) => { bigCut += n; bigCutS += s; });
                if (axe.RoundsOff == before) { Log($"STUCK a cut did not go through at {m:0.00} m"); break; }
            }
            int rounds = axe.RoundsOff - r0; float roundKg = 0f; foreach (var p in axe.RoundsCut) roundKg += p.Kg;
            Log($"THICK cut: {rounds} rounds ({axe.RoundsCut.Count} thick enough to split, {roundKg:0} kg) in {bigCut} swings, {bigCutS:0.0} s; the rest {(axe.LastStem != null ? axe.LastStem.Len : 0f):0.00} m");
            yield return Stand(bstem.Mid - bs * 3f - toBig * 1.5f, bstem.Mid, 22f); yield return Shot("cut_09_rounds");
            // split every round
            int bigSplit = 0; float bigSplitS = 0f; int split0 = axe.Splits, logs0 = axe.LogsMade.Count; var todo = new List<WoodPiece>(axe.RoundsCut);
            foreach (var rd in todo)
            {
                if (!rig.W.Pieces.Contains(rd)) continue; axe.GateTarget = rd;
                yield return Stand(rd.Mid - bs * 1.0f, rd.Mid, 35f);
                if (axe.Splits == split0) yield return Shot("cut_09b_split_line");
                int before = axe.Splits;
                if (axe.Splits == split0) { yield return Chop(axe, () => axe.Progress.TryGetValue(rd.Id, out var pg) && pg >= 2 || axe.Splits > before, () => rd.Mid + Vector3.up * rd.R, 4, (n, s) => { bigSplit += n; bigSplitS += s; }); yield return Shot("cut_09c_split_half"); } yield return Chop(axe, () => axe.Splits > before, () => rd.Mid + Vector3.up * rd.R, 40, (n, s) => { bigSplit += n; bigSplitS += s; });
            }
            axe.GateTarget = null; float logKg = 0f; for (int i = logs0; i < axe.LogsMade.Count; i++) logKg += axe.LogsMade[i].Kg;
            Log($"THICK split: {axe.Splits - split0} rounds into {axe.LogsMade.Count - logs0} logs ({logKg:0} kg, {(axe.LogsMade.Count > logs0 ? logKg / (axe.LogsMade.Count - logs0) : 0f):0.0} kg each) in {bigSplit} swings, {bigSplitS:0.0} s");
            Log($"axe counters (strikes that landed on wood, the whole run incl. the pole): fell {axe.SwingsFell}, cut {axe.SwingsCut}, split {axe.SwingsSplit}; all strikes {axe.SwingsAll}");
            Log($"THICK in all: {bigFell + bigCut + bigSplit} swings (fell {bigFell} + cut {bigCut} + split {bigSplit}), {bigFellS + bigCutS + bigSplitS:0} s = {(bigFellS + bigCutS + bigSplitS) / 60f:0.0} min of swinging (no walking)");
            yield return Stand(bstem.Mid - bs * 3f - toBig * 1.5f, bstem.Mid, 24f); yield return Shot("cut_10_logs");
            float kg1 = 0f; foreach (var p in rig.W.Pieces) kg1 += p.Kg;
            Log($"wood on the ground went {kg0:0} -> {kg1:0} kg (the thick tree's wood: +{kg1 - kg0:0} kg); pieces {rig.W.Pieces.Count}; worst wood step {rig.CostWorstMs:0.00} ms");
        }
    }
}
