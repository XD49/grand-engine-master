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
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static bool running; static double t0; static int errors, notReached, snapOk, snapAll;
        static readonly List<string> results = new List<string>(); static string still; static Grabber grab;
        static OneRig O => Object.FindAnyObjectByType<OneRig>();
        static WoodFireRig R => Object.FindAnyObjectByType<WoodFireRig>();

        [MenuItem("Survival/CUT-1 gate (fell, cut, split)")]
        public static void Run()
        {
            if (EditorApplication.isPlaying) { Debug.LogError("CUTGATE: stop Play first"); return; }
            running = true; errors = 0; notReached = 0; snapOk = snapAll = 0; results.Clear(); still = null;
            System.IO.Directory.CreateDirectory(Dir); foreach (var f in System.IO.Directory.GetFiles(Dir, "*.png")) System.IO.File.Delete(f);
            Application.logMessageReceived += OnLog;
            EditorSceneManager.OpenScene("Assets/_Survival/Scenes/Survival_Fire2.unity");
            jobs.Clear(); jobs.Push(Gate()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step; GE.Survival.Snow.GateRun.Begin(); EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        // CUT-1c: windowed, quits Unity when done: exit 0 = PASS (no errors, nothing NOT reached), 1 = FAIL
        public static void RunAndQuit() { Run(); EditorApplication.update += QuitWhenDone; }
        static void QuitWhenDone() { if (running || EditorApplication.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode) return; EditorApplication.update -= QuitWhenDone; EditorApplication.Exit(errors == 0 && notReached == 0 ? 0 : 1); }
        static void OnLog(string msg, string stack, LogType type) { if (type == LogType.Error || type == LogType.Exception) { errors++; if (errors < 4) results.Add("error: " + msg); } }
        static void Log(string s) { if (s.StartsWith("STUCK") || s.Contains("NOT reached")) notReached++; results.Add(s); Debug.Log("CUTGATE " + s); }
        static void Done(string why)
        {
            running = false; EditorApplication.update -= Step; Application.logMessageReceived -= OnLog; Time.captureDeltaTime = 0f; GE.Survival.Snow.GateRun.End();
            var d = O ? O.Dig : null; if (d) { d.Hold = false; d.UseInput = true; d.HasAimOverride = false; }
            Debug.Log($"CUTGATE done ({why}), errors {errors}, snap {snapOk}/{snapAll} reached, not reached {notReached}: {(errors == 0 && notReached == 0 && why == "done" ? "PASS" : "FAIL")}\n" + string.Join("\n", results));
            if (why != "done") notReached++;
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
        // CUT-1c: the crosshair (the camera's centre ray, as WoodAxe reads it) turned onto a point, as a player turns the mouse
        static IEnumerator AimAt(Vector3 at, int frames = 45, float gain = 0.7f, System.Action each = null)
        {
            var c = O.Valley.Camera;
            for (int k = 0; k < frames; k++)
            {
                var ray = c.Cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f)); var f = ray.direction; var d = (at - ray.origin).normalized;
                float yawErr = Vector3.SignedAngle(new Vector3(f.x, 0f, f.z), new Vector3(d.x, 0f, d.z), Vector3.up);
                float pitchErr = (Mathf.Asin(Mathf.Clamp(f.y, -1f, 1f)) - Mathf.Asin(Mathf.Clamp(d.y, -1f, 1f))) * Mathf.Rad2Deg; // + = look lower
                if (Mathf.Abs(yawErr) < 0.2f && Mathf.Abs(pitchErr) < 0.2f) break;
                c.Yaw += yawErr * gain; c.Pitch += pitchErr * gain; yield return null; each?.Invoke();
                // slow aim: let the camera catch up before the next nudge (it lags the command; nudging on would overshoot the mark)
                if (gain < 0.5f) for (int w = 0; w < 5; w++) { yield return null; each?.Invoke(); }
            }
            yield return Frames(3);
        }
        // CUT-1c: aim at a point `along` m from the stem's butt; the ring must snap to `want` (+ m off the butt, - m off the top)
        static IEnumerator SnapTo(WoodAxe axe, WoodPiece p, float along, float want, string what, string shot = null)
        {
            // a slow, steady turn (no overshoot past the mark, as a careful hand); the crosshair's range on the way is logged
            var ax = (p.B - p.A).normalized; float lo = float.MaxValue, hi = float.MinValue; var cam = O.Valley.Camera;
            // on the stem's axis: a point above it reads ~3 cm further along from this camera (the snap takes the axis point nearest the ray)
            yield return AimAt(p.A + ax * along, 40, 0.45f, () => { float a = WoodAxe.AlongM(cam.Cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f)), p.A, p.B); lo = Mathf.Min(lo, a); hi = Mathf.Max(hi, a); });
            var st = axe.Stems.TryGetValue(p.Id, out var s0) ? s0 : new Stem { ButtCm = p.Cm, TopCm = p.Cm, Len = p.Len };
            float landed = WoodAxe.AlongM(cam.Cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f)), p.A, p.B);
            float got = axe.CutL(p, st); bool ok = Mathf.Abs(got - want) < 0.02f; snapAll++; if (ok) snapOk++;
            Log($"SNAP {what}: crosshair {along:0.00} m along a {st.Len:0.00} m stem (landed {landed:0.00}, on the way {lo:0.00}..{hi:0.00}) -> ring {Side(got)} (want {Side(want)}): {(ok ? "reached" : "NOT reached")}");
            // the band on the stem at the cut (drawn on the next frame), against the stem's real radius there; and the lengths offered
            yield return Frames(2); float cm = WoodCut.DiaCmAt(st, WoodAxe.PosOf(st, got));
            Log($"BAND {what}: band {axe.LastBandR * 200f:0.0} cm across, stem {axe.LastRealR * 200f:0.0} cm there (table {cm:0.0} cm), piece mesh {p.Cm:0.0} cm; offered lengths {string.Join(", ", axe.Offered(st).ConvertAll(x => x.ToString("0.00")))} m on a {st.Len:0.00} m stem");
            if (shot != null) yield return Shot(shot); // the play camera, as he sees it while aiming
        }
        static string Side(float l) => l == 0f ? "none" : l > 0f ? $"{l:0.00} m off the butt" : $"{-l:0.00} m off the top";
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
            // the 2.6 m pole: 1.4 m off the butt is past its middle, so the crosshair goes on the butt half (1.2 m) to pick 1.4 off the butt
            yield return SnapTo(axe, stem, 1.2f, 1.4f, "pole, onto the ghost's 1.4 m", "cut_snap_pole_140cm_needed");
            { var st1 = axe.Stems.TryGetValue(stem.Id, out var s1) ? s1 : new Stem { ButtCm = stem.Cm, TopCm = stem.Cm, Len = stem.Len }; axe.CutM(stem, st1, out bool need1); Log($"GUIDE the snapped 1.4 m shows as needed: {need1}"); }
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
            // CUT-1c snap leg: the crosshair along the felled stem picks each length from the nearer end; a still of the ring at each
            {
                axe.GateTarget = bstem; var ax = (bstem.B - bstem.A).normalized; float len = bstem.Len;
                foreach (var L in axe.cutLengths)
                {
                    var at = bstem.A + ax * L; yield return Stand(at - bs * 1.6f - ax * 0.3f, at, 30f);
                    yield return SnapTo(axe, bstem, L, L, $"{L:0.00} off the butt", $"cut_snap_{L * 100f:0}cm_butt");
                }
                { var at = bstem.B - ax * 0.7f; yield return Stand(at - bs * 1.6f + ax * 0.3f, at, 30f); yield return SnapTo(axe, bstem, len - 0.7f, -0.7f, "0.70 off the top (nearer end)", "cut_snap_70cm_top"); }
                // hysteresis: halfway between the 0.33 and 0.7 marks the ring holds the one it has; well past it, it moves
                { var at = bstem.A + ax * 0.5f; yield return Stand(at - bs * 1.6f - ax * 0.3f, at, 30f); }
                float mid = (0.33f + 0.7f) * 0.5f;
                yield return SnapTo(axe, bstem, 0.33f, 0.33f, "hold: start on 0.33");
                yield return SnapTo(axe, bstem, mid + 0.03f, 0.33f, "hold: just past halfway, keeps 0.33");
                yield return SnapTo(axe, bstem, mid + 0.12f, 0.7f, "hold: well past halfway, moves to 0.70");
                yield return SnapTo(axe, bstem, mid - 0.03f, 0.7f, "hold: back just under halfway, keeps 0.70");
                yield return SnapTo(axe, bstem, mid - 0.12f, 0.33f, "hold: well back, moves to 0.33");
                Log($"SNAP leg: {snapOk}/{snapAll} reached");
            }
            // rounds: the body beside the stem near the butt, moved along as the butt end walks
            axe.GateTarget = bstem; int bigCut = 0; float bigCutS = 0f; r0 = axe.RoundsOff; bool ringShot = false;
            for (int guard = 0; guard < 40 && axe.GateTarget != null; guard++)
            {
                var gt = axe.GateTarget; var st = axe.Stems.TryGetValue(gt.Id, out var s1) ? s1 : new Stem { ButtCm = gt.Cm, TopCm = gt.Cm, Len = gt.Len };
                float m = WoodCut.NextCutM(axe.Cut, st); if (m < 0f) break;
                var ax = (gt.B - gt.A).normalized; var cutAt = gt.A + ax * m;
                yield return Stand(cutAt - bs * 1.1f - ax * 0.2f, cutAt, 28f);
                // CUT-1c: the ring goes where the crosshair puts it: aim at the next round's place off the butt
                // on a short last piece the round's place is past the middle: the crosshair stays on the butt half
                yield return AimAt(gt.A + ax * Mathf.Min(m, st.Len * 0.3f) + Vector3.up * gt.R * 0.8f);
                { float got = axe.CutL(gt, st); if (Mathf.Abs(got - m) > 0.02f) Log($"SNAP round {guard + 1}: ring {Side(got)}, want {m:0.00} off the butt: NOT reached"); }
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
            Log($"THICK cut: {rounds} rounds ({axe.RoundsCut.FindAll(q => WoodCut.CanSplit(axe.Cut, q.Cm * 0.01f)).Count} thick enough to split, {roundKg:0} kg) in {bigCut} swings, {bigCutS:0.0} s; the rest {(axe.LastStem != null ? axe.LastStem.Len : 0f):0.00} m");
            yield return Stand(bstem.Mid - bs * 3f - toBig * 1.5f, bstem.Mid, 22f); yield return Shot("cut_09_rounds");
            // split every round
            int bigSplit = 0; float bigSplitS = 0f; int split0 = axe.Splits, logs0 = axe.LogsMade.Count; var todo = new List<WoodPiece>(axe.RoundsCut);
            foreach (var rd in todo)
            {
                if (!rig.W.Pieces.Contains(rd)) continue;
                if (!WoodCut.CanSplit(axe.Cut, rd.Cm * 0.01f)) { Log($"a {rd.Cm:0} cm round is too thin to split: it burns as it is (skipped)"); continue; }
                axe.GateTarget = rd;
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
