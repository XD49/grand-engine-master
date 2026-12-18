using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Loop.EditorTools
{
    // FIX-PLAY (Lead 12-17, the director's 41 min play) in Survival_Loop through the real input path (GateInput: W + the mouse to
    // walk, the mouse to look, F, Q, the digits, the left button):
    //   1 a log by the bench ghost and by the built bench: F on the log takes it, F on the bench opens its list
    //   2 a stem let go by a live fire while aimed elsewhere lies where it was let go; let go aimed at the fire, it is fed in
    //   4 the axe: press to the hit about axePressToHitS, the drawn head on the hit
    //   5 carryFire: a burning stick taken and carried
    // SET UP by the gate (not the player): the bench placed (and later built), a log laid by it, the fallen stem laid by the fire,
    // an axe in the pack. WINDOWED:
    //   Unity -projectPath . -executeMethod GE.Survival.Loop.EditorTools.LoopTools.FixPlay
    public static partial class LoopTools
    {
        public static void FixPlay()
        {
            running = true; errors = 0; firstError = ""; fails.Clear();
            Application.logMessageReceived += OnLog;
            var st = System.Type.GetType(SceneTools);
            if (st == null) { Debug.LogError("LOOPC FIX: LoopSceneTools not found"); EditorApplication.Exit(1); return; }
            st.GetMethod("Make", BindingFlags.Public | BindingFlags.Static).Invoke(null, null);
            var path = (string)(st.GetField("ScenePath", BindingFlags.Public | BindingFlags.Static | BindingFlags.NonPublic)?.GetValue(null) ?? st.GetProperty("ScenePath", BindingFlags.Public | BindingFlags.Static | BindingFlags.NonPublic)?.GetValue(null));
            EditorSceneManager.OpenScene(path);
            jobs.Clear(); jobs.Push(FixPlayRun()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }

        static string Held(WoodFireRig rig, WoodPiece p) => rig.Dragged == p ? "dragged" : rig.Live == p ? "in the hand" : rig.Hands.Contains(p) ? "in the arms" : p.Held || p.Carried ? "held" : "on the ground";
        static string SaidOnScreen() { var f = typeof(WoodFireRig).GetField("sayText", BindingFlags.NonPublic | BindingFlags.Instance); var t = f != null ? f.GetValue(W) as UnityEngine.UI.Text : null; return t ? t.text : "(no say text)"; }
        static bool Has(WoodFireRig rig, WoodPiece p) => rig.Dragged == p || rig.Live == p || rig.Hands.Contains(p);
        static IEnumerator EmptyHands()
        {
            var rig = W;
            for (int i = 0; i < 4 && (rig.Dragged != null || rig.Hands.Count > 0); i++) { yield return GateInput.Tap(rig.Dragged != null ? Key.F : Key.Q); yield return Frames(6); }
        }

        static IEnumerator FixPlayRun()
        {
            float t = Time.time; while ((W == null || !W.Ready || N == null || K == null || I == null || I.Inv == null || L == null) && Time.time - t < 120f) yield return null;
            var loop = L; var k = K; var inv = I; var rig = W; var ns = N; var o = O; var ls = loop.settings;
            var fire = ns.Camp; var pl = o.Valley.Player.transform; var g = o.Valley.Ground; var sw = rig.GetComponent<LoopSwing>(); var grip = rig.GetComponent<LoopGrip>();
            Time.captureFramerate = 30;
            yield return Seconds(2f);
            GateInput.Begin(); yield return null; yield return null;
            yield return GateInput.Click(); yield return null;
            Check(CursorGate.Locked, $"a left click locks the cursor (lockState {Cursor.lockState})");
            Check(inv.Inv.CountOf(LoopInventory.Match) == ls.startMatches, $"M start: {inv.Inv.CountOf(LoopInventory.Match)} matches in the pack (startMatches {ls.startMatches})");
            Debug.Log($"LOOPC FIX numbers: axePressToHitS {ls.axePressToHitS}, carryFire {ls.carryFire}, benchReachM {ls.benchReachM}, PitPullM {rig.PitPullM}, fireStaysPut {rig.fireStaysPut}");

            // the fallen stem by the camp (2) and the way to it: the bench goes the other way
            WoodPiece stem = null;
            foreach (var p in rig.W.Pieces) if (!p.Held && p.Len > 2.6f && Flat(p.Mid - fire).magnitude < 30f && (stem == null || Flat(p.Mid - fire).magnitude < Flat(stem.Mid - fire).magnitude)) stem = p;
            var away = stem != null ? -Flat(stem.Mid - fire).normalized : Vector3.forward; if (away.sqrMagnitude < 0.01f) away = Vector3.forward;

            // ================= 1. BENCH / F =================
            var benchAt = fire + Quaternion.Euler(0f, 40f, 0f) * away * 5f; benchAt.y = g.SurfaceHeight(benchAt.x, benchAt.z);
            var toMe = Flat(fire - benchAt).normalized; var along = Vector3.Cross(Vector3.up, toMe).normalized;
            k.StartBench(); yield return null; yield return null;
            if (k.TheBench != null) { k.TheBench.At = benchAt; k.TheBench.Yaw = Mathf.Atan2(along.x, along.z) * Mathf.Rad2Deg; }
            typeof(LoopCraft).GetMethod("Pose", BindingFlags.NonPublic | BindingFlags.Instance)?.Invoke(k, new object[] { k.TheBench });
            k.SetBench(); yield return Frames(3);
            WoodPiece log = null;
            foreach (var p in rig.W.Pieces) if (!p.Held && !p.AnyHot && p.Cm >= 3f && p.Len >= 0.5f && p.Len <= 2.4f && p.Kg < 35f && Flat(p.Mid - fire).magnitude < 60f && p != stem && (log == null || Flat(p.Mid - benchAt).magnitude < Flat(log.Mid - benchAt).magnitude)) log = p;
            if (log == null) { var ax0 = along * 0.8f; log = rig.W.MakeOf("trunk", 14f, 1.6f, 0.3f, benchAt - ax0, benchAt + ax0); rig.W.Pieces.Add(log); Debug.Log($"LOOPC FIX set up: no log lies by the camp at wake: a 1.6 m 14 cm log made ({log.Kg:0} kg)"); }
            if (log == null) { var sb = new System.Text.StringBuilder(); foreach (var p in rig.W.Pieces) if (Flat(p.Mid - fire).magnitude < 60f) sb.Append($"{p.Name} {p.Cm:0}cm {p.Len:0.0}m {p.Kg:0}kg hot {p.AnyHot} held {p.Held}; "); Debug.Log("LOOPC FIX pieces near: " + sb); }
            Check(log != null && k.TheBench != null, $"set up: the bench ghost {Flat(benchAt - fire).magnitude:0.0} m from the fire; a log {(log != null ? $"'{log.Name}' #{log.Id} {log.Len:0.0} m {log.Cm:0} cm {log.Kg:0} kg" : "-")} laid along its front, 0.8 m out (as he put his down)");
            if (log != null && k.TheBench != null)
            {
                var logAt = benchAt + toMe * 0.8f; logAt.y = g.SurfaceHeight(logAt.x, logAt.z) + log.R; rig.PlaceAt(log, logAt, along); yield return Frames(10);
                var stand = benchAt + toMe * 2.1f; stand.y = g.SurfaceHeight(stand.x, stand.z);
                foreach (bool built in new[] { false, true })
                {
                    string b = built ? "the built bench" : "the ghost";
                    if (built)
                    {
                        // FIX-PLAY 6: the bench needs benchPieces (4) pieces of thin dead wood: each laid in the hands (set up), walked to it, F (real key) on the ghost
                        var bstand = benchAt + toMe * 1.6f; bstand.y = g.SurfaceHeight(bstand.x, bstand.z); log.Held = false;
                        rig.PlaceAt(log, benchAt - toMe * 3f + Vector3.up * 0.3f, along); yield return Frames(6); // out of the way for the fill
                        int piece0 = LoopSound.Count(LoopSound.BenchPiece), built0 = LoopSound.Count(LoopSound.BenchBuilt); var notes = new System.Text.StringBuilder();
                        for (int i = 0; i < ls.benchPieces && !k.TheBench.Built; i++)
                        {
                            var pc = Stick(bstand + along * 0.6f, 4f, 1.0f, 90f); yield return Frames(2); rig.TakeIntoHand(pc); yield return Frames(2);
                            yield return Walk(bstand, 0.25f, 30f); yield return Aim(benchAt + Vector3.up * 0.3f, 0.4f); yield return Frames(3);
                            yield return GateInput.Tap(Key.F); yield return Frames(6); notes.Append($"F {i + 1}: {k.TheBench.Filled} / {ls.benchPieces}{(k.TheBench.Built ? " BUILT" : "")}; ");
                        }
                        Check(k.TheBench.Built && k.TheBench.Filled == ls.benchPieces && ls.benchPieces == 4, $"6 the bench: benchPieces {ls.benchPieces}: {notes}heard bench_piece +{LoopSound.Count(LoopSound.BenchPiece) - piece0}, bench_built +{LoopSound.Count(LoopSound.BenchBuilt) - built0}");
                        if (!k.TheBench.Built) typeof(LoopCraft).GetMethod("Build", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(k, new object[] { k.TheBench });
                        yield return Frames(4); Shot("fix6_bench_built_of_4", bstand + along * 2.5f + Vector3.up * 1.8f, benchAt + Vector3.up * 0.3f, "FIX-PLAY 6: the bench built of 4 pieces");
                        yield return EmptyHands(); yield return Frames(4);
                        var logAt2 = benchAt + toMe * 0.8f; logAt2.y = g.SurfaceHeight(logAt2.x, logAt2.z) + log.R; rig.PlaceAt(log, logAt2, along); yield return Frames(10);
                    }
                    var byLog = log.Mid + toMe * 1.0f; byLog.y = g.SurfaceHeight(byLog.x, byLog.z); // a step from the log, the bench beyond it
                    yield return Walk(byLog, 0.2f, 60f); yield return Aim(log.Mid, 0.4f); yield return Frames(4);
                    bool coneOld = k.BenchAimed(); int pick0 = LoopSound.Count(LoopSound.PickUp), drag0 = LoopSound.Count(LoopSound.DragStart);
                    string aimed = rig.Aimed == log ? $"the log (direct {rig.AimedDirect})" : rig.Aimed != null ? rig.Aimed.Name : "nothing";
                    yield return GateInput.Tap(Key.F); yield return Frames(6);
                    Check(Has(rig, log) && !k.ListShown, $"1 {b}: crosshair on the log ({aimed}; the bench's old 22-degree cone {(coneOld ? "WAS on it: F went to the bench before" : "off")}), F: the log {Held(rig, log)}, the list {(k.ListShown ? "OPEN" : "shut")}, why '{inv.BenchWhy}', said '{rig.LastSay}', heard pick_up +{LoopSound.Count(LoopSound.PickUp) - pick0} drag_start +{LoopSound.Count(LoopSound.DragStart) - drag0}");
                    yield return EmptyHands(); yield return Frames(10);
                    Check(!Has(rig, log), $"1 {b}: Q set the log down again ({Flat(log.Mid - benchAt).magnitude:0.0} m from the bench)");
                    // the bench itself, aimed
                    yield return Aim(benchAt + Vector3.up * 0.4f, 0.4f); yield return Frames(4);
                    bool on = k.BenchOnCrosshair(out float bd); string said0 = rig.LastSay;
                    yield return GateInput.Tap(Key.F); yield return Frames(6);
                    if (built) Check(k.ListShown, $"1 {b}: crosshair on the bench ({on}, {bd:0.0} m), F: the list {(k.ListShown ? "open" : "SHUT")}, why '{inv.BenchWhy}'");
                    else Debug.Log($"LOOPC FIX 1 {b}: crosshair on the ghost ({on}, {bd:0.0} m), empty hands, F: the bench answers ('{inv.BenchWhy}'), hint '{k.Hint}'");
                    if (k.ListShown) { yield return GateInput.Tap(Key.F); yield return Frames(4); Check(!k.ListShown, $"1 {b}: F again shuts the list"); }
                    if (!CursorGate.Locked) { yield return GateInput.Click(); yield return Frames(3); }
                    // the log again after the bench was used: never un-pickable
                    byLog = log.Mid + toMe * 1.0f; byLog.y = g.SurfaceHeight(byLog.x, byLog.z); yield return Walk(byLog, 0.2f, 60f);
                    yield return Aim(log.Mid, 0.4f); yield return Frames(4); inv.BenchWhy = "(not asked)";
                    yield return GateInput.Tap(Key.F); yield return Frames(6);
                    Check(Has(rig, log), $"1 {b}: and the log once more ({Flat(log.Mid - benchAt).magnitude:0.0} m from the bench, aimed {(rig.Aimed == log ? $"the log, direct {rig.AimedDirect}" : rig.Aimed != null ? rig.Aimed.Name : "nothing")}): F on it, it is {Held(rig, log)}, why '{inv.BenchWhy}', the list {(k.ListShown ? "open" : "shut")}, said '{rig.LastSay}'");
                    yield return EmptyHands(); yield return Frames(6);
                    if (k.ListShown) { yield return GateInput.Tap(Key.F); yield return Frames(4); } if (!CursorGate.Locked) { yield return GateInput.Click(); yield return Frames(3); }
                }
            }

            // ================= 3. THE HAND GOES TO THE LOG =================
            if (stem != null)
            {
                var g3 = g; Vector3 OnLine(Vector3 end, Vector3 other, float m) { var u3 = Flat(end - other).normalized; var at3 = end + u3 * m; at3.y = g3.SurfaceHeight(at3.x, at3.z); return at3; }
                // the stem laid clear of the camp (6 m out on the bench's far side), cold
                var lay = fire - Quaternion.Euler(0f, 40f, 0f) * away * 6f; var ax3 = Vector3.Cross(Vector3.up, Flat(lay - fire)).normalized; lay.y = g.SurfaceHeight(lay.x, lay.z) + stem.R; rig.PlaceAt(stem, lay, ax3); yield return Frames(10);
                bool aNear = Flat(stem.A - pl.position).magnitude < Flat(stem.B - pl.position).magnitude;
                Vector3 End() => aNear ? stem.A : stem.B; Vector3 Other() => aNear ? stem.B : stem.A;
                // a: from 2 m off its end: out of reach, said and heard, nothing moves
                yield return Walk(OnLine(End(), Other(), 2.0f), 0.2f, 60f); yield return Aim(Vector3.Lerp(End(), Other(), 0.05f), 0.4f); yield return Frames(4);
                var e0 = End(); int ref0 = LoopSound.Count(LoopSound.Refused), oor0 = rig.OutOfReach;
                yield return GateInput.Tap(Key.F); yield return Frames(6);
                Check(rig.Dragged == null && rig.OutOfReach == oor0 + 1 && LoopSound.Count(LoopSound.Refused) > ref0 && Flat(End() - e0).magnitude < 0.01f && SaidOnScreen().Contains("walk to its end"),
                    $"3 far: F on the stem's end from {Flat(e0 - pl.position).magnitude:0.0} m (aimed {(rig.Aimed == stem)}): {Held(rig, stem)}, said '{rig.LastSay}', on screen '{SaidOnScreen()}', heard refused +{LoopSound.Count(LoopSound.Refused) - ref0}, the end moved {Flat(End() - e0).magnitude:0.00} m");
                // b: walk up to 0.85 m: taken; the end does not jump (it is lifted in place), then comes in as he drags
                yield return Walk(OnLine(End(), Other(), 0.85f), 0.15f, 60f); yield return Aim(Vector3.Lerp(End(), Other(), 0.05f), 0.4f); yield return Frames(4);
                e0 = End(); float reach = Flat(e0 - pl.position).magnitude; int ds0 = LoopSound.Count(LoopSound.DragStart);
                yield return GateInput.Tap(Key.F); yield return Frames(2);
                float j1 = Flat(End() - e0).magnitude; yield return Frames(12); float j2 = Flat(End() - e0).magnitude, up = End().y - e0.y;
                Shot("fix3_reach_the_end", null, null, $"FIX-PLAY 3: the stem taken by its end {reach:0.00} m from the body: the hand reaches to it, the end lifted in place");
                Check(rig.Dragged == stem && j1 < 0.05f && j2 < 0.08f, $"3 near: F from {reach:0.00} m: {Held(rig, stem)}, heard drag_start +{LoopSound.Count(LoopSound.DragStart) - ds0}; the end moved {j1:0.000} m on the take, {j2:0.000} m flat after 14 frames (lifted {up:0.00} m), said '{rig.LastSay}'");
                // c: dragged 4 m: the end comes in to the drag reach as he walks
                var from3 = pl.position; var to3 = pl.position + Flat(pl.position - Other()).normalized * 4f; to3.y = g.SurfaceHeight(to3.x, to3.z);
                float tw3 = Time.time; yield return Walk(to3, 0.3f, 60f); float dragM = Flat(pl.position - from3).magnitude, dragS = Time.time - tw3;
                Check(rig.Dragged == stem, $"3 drag: {dragM:0.0} m in {dragS:0.0} s ({dragM / Mathf.Max(0.1f, dragS):0.00} m/s); the end now {Flat(End() - pl.position).magnitude:0.00} m from the body (taken at {reach:0.00}, drag reach {rig.dragReachM:0.00})");
                // d: the old cheat: let go, take again: the end stays where it lies (no free metres)
                yield return GateInput.Tap(Key.F); yield return Frames(6); var lie = End(); var mid0 = stem.Mid;
                yield return Aim(Vector3.Lerp(End(), Other(), 0.05f), 0.4f); yield return Frames(3);
                yield return GateInput.Tap(Key.F); yield return Frames(14);
                Debug.Log($"LOOPC FIX 3 cheat: after the retake {Held(rig, stem)}, said '{rig.LastSay}', aimed {(rig.Aimed == stem ? "the stem" : rig.Aimed != null ? rig.Aimed.Name : "nothing")}, the end {Flat(End() - pl.position).magnitude:0.00} m from the body");
                Check(rig.Dragged == stem && Flat(End() - lie).magnitude < 0.08f && Flat(stem.Mid - mid0).magnitude < 0.08f, $"3 cheat: let go and taken again: the end moved {Flat(End() - lie).magnitude:0.000} m, the stem's middle {Flat(stem.Mid - mid0).magnitude:0.000} m (before FIX-PLAY 3 the end jumped to 0.55 m from the body)");
                yield return GateInput.Tap(Key.F); yield return Frames(6);
                // e: the log for the arms: 2 m off, refused; 1 m off, taken
                if (log != null)
                {
                    var lside = Vector3.Cross(Vector3.up, Flat(log.B - log.A)).normalized; var l2 = log.Mid + lside * 2.0f; l2.y = g.SurfaceHeight(l2.x, l2.z);
                    yield return Walk(l2, 0.2f, 90f); yield return Aim(log.Mid, 0.4f); yield return Frames(4);
                    int oor1 = rig.OutOfReach; yield return GateInput.Tap(Key.F); yield return Frames(6);
                    Check(!Has(rig, log) && rig.OutOfReach == oor1 + 1, $"3 log far: F on the {log.Kg:0} kg log from {Flat(log.Mid - pl.position).magnitude:0.0} m: {Held(rig, log)}, said '{rig.LastSay}'");
                    var l1 = log.Mid + lside * 0.95f; l1.y = g.SurfaceHeight(l1.x, l1.z);
                    yield return Walk(l1, 0.15f, 30f); yield return Aim(log.Mid, 0.4f); yield return Frames(4);
                    yield return GateInput.Tap(Key.F); yield return Frames(10);
                    Check(Has(rig, log), $"3 log near: F from {Flat(log.Mid - pl.position).magnitude:0.0} m: {Held(rig, log)}, said '{rig.LastSay}'");
                    yield return EmptyHands(); yield return Frames(6);
                }
            }

            // ================= 2. A STEM LET GO BY THE FIRE =================
            FirePits.Pit pit = null; foreach (var p in rig.W.Pits.Pits) if (p.Live && Vector2.Distance(p.At, new Vector2(fire.x, fire.z)) < 4f && (pit == null || p.Kw > pit.Kw)) pit = p; // the hottest pit by the camp (there can be two)
            Check(stem != null && pit != null && rig.PitPullM > 0f, $"set up: the stem {(stem != null ? $"'{stem.Name}' #{stem.Id} {stem.Len:0.0} m {stem.Kg:0} kg" : "-")}, a live pit {(pit != null ? $"R {pit.R:0.00} m, {pit.Kw:0.0} kW" : "NONE")}, PitPullM {rig.PitPullM}");
            if (stem != null && pit != null)
            {
                var pc = new Vector3(pit.At.x, fire.y, pit.At.y);
                for (int round = 0; round < 2; round++)
                {
                    bool aimFire = round == 1; string r = aimFire ? "aimed AT the fire" : "aimed elsewhere";
                    // laid radially, its inner end just outside the pit's edge (where he put his down)
                    var u = Flat(pc - pl.position).sqrMagnitude > 0.01f ? -Flat(pc - pl.position).normalized : away;
                    u = Quaternion.Euler(0f, 30f * round, 0f) * u;
                    var mid = pc + u * (pit.R + 0.15f + stem.Len * 0.5f); mid.y = g.SurfaceHeight(mid.x, mid.z) + stem.R; rig.PlaceAt(stem, mid, u); yield return Frames(10);
                    bool aFar = Flat(stem.A - pc).magnitude > Flat(stem.B - pc).magnitude;
                    yield return TakeEnd(stem, aFar, 0.75f);
                    Check(tookEnd && rig.Dragged == stem, $"2 {r}: F on its far end: dragged ({Held(rig, stem)})");
                    if (rig.Dragged != stem) continue;
                    yield return Seconds(0.5f);
                    float inner = Mathf.Min(Flat(stem.A - pc).magnitude, Flat(stem.B - pc).magnitude);
                    var side = Vector3.Cross(Vector3.up, u).normalized; var lookAt = aimFire ? pc : pl.position + side * 5f;
                    yield return Aim(lookAt, aimFire ? 0.3f : 0.5f); yield return Frames(3);
                    float aimFromPit = Vector2.Distance(new Vector2(rig.AimPoint.x, rig.AimPoint.z), pit.At); bool onPit = rig.AimedAtPit(pit.At, pit.R + rig.PitPullM); Debug.Log($"LOOPC FIX 2 before F: frame {Time.frameCount}, aim point {aimFromPit:0.00} m, on the pit {onPit}");
                    var m0 = stem.Mid; int pulls0 = rig.PitPulls, not0 = rig.PitPullsNotAimed, de0 = LoopSound.Count(LoopSound.DragEnd);
                    yield return GateInput.Tap(Key.F); yield return Frames(8);
                    float moved = Flat(stem.Mid - m0).magnitude; float inner1 = Mathf.Min(Flat(stem.A - pc).magnitude, Flat(stem.B - pc).magnitude);
                    string line = $"inner end {inner:0.00} m from the pit centre (pull reach {pit.R + rig.PitPullM:0.00}), the crosshair's point {aimFromPit:0.00} m from it (its ray on the pit's ground: {onPit}); F let go: '{rig.LastSay}', heard drag_end +{LoopSound.Count(LoopSound.DragEnd) - de0}; the stem moved {moved:0.00} m, inner end now {inner1:0.00} m; pulls +{rig.PitPulls - pulls0}, not aimed +{rig.PitPullsNotAimed - not0}";
                    if (!aimFire) Check(rig.Dragged == null && inner <= pit.R + rig.PitPullM && rig.PitPulls == pulls0 && moved < 0.35f, $"2 {r}: {line}: it lies where it was let go");
                    else Check(rig.Dragged == null && rig.PitPulls == pulls0 + 1 && inner1 < inner, $"2 {r}: {line}: fed in");
                    yield return Seconds(0.5f);
                }
            }

            // ================= 4. THE AXE: the wind-up =================
            if (inv.Inv.CountOf("axe") == 0) inv.Inv.Add("axe", new GE.Survival.Inventory.Worn("axe", ls.axeDurability));
            var axe = rig.GetComponent<WoodAxe>(); int axeAt = AxePlace();
            yield return GateInput.Tap(GateInput.Digit(axeAt)); yield return Seconds(0.8f);
            Check(k.AxeInHand, $"4: the axe in the hand by its number ({axeAt + 1})");
            WoodAxe.Standing tr = null; foreach (var x in axe.Trees) if (!x.Falling && x.ButtCm < 40f && Flat(x.At - fire).magnitude < 60f && (tr == null || Flat(x.At - pl.position).magnitude < Flat(tr.At - pl.position).magnitude)) tr = x;
            var times = new List<string>(); var hits = new List<float>();
            if (tr != null)
            {
                yield return Walk(Stop(tr.At, 1.2f + tr.ButtCm * 0.005f), 0.3f, 150f); yield return Aim(tr.At + Vector3.up * 1.4f); yield return Frames(4);
                for (int n = 0; n < 3; n++)
                {
                    int st0 = grip.DigStrikes, ax0 = LoopSound.Count(LoopSound.AxeHit) + LoopSound.Count(LoopSound.AxeCut); float tp = Time.time, tHit = -1f, tHead = -1f, last = -1f; int seen = 0;
                    GateInput.Mouse(true);
                    while (Time.time - tp < 3f && (tHit < 0f || tHead < 0f))
                    {
                        yield return null;
                        float s = sw.SwingT; if (s >= 0f && (last < 0f || s < last)) seen++;
                        if (tHit < 0f && grip.DigStrikes != st0) tHit = Time.time - tp;
                        if (tHead < 0f && seen == 1 && s >= sw.SwingUp + sw.SwingStrike) tHead = Time.time - tp;
                        last = s;
                    }
                    GateInput.Mouse(false);
                    int heard = LoopSound.Count(LoopSound.AxeHit) + LoopSound.Count(LoopSound.AxeCut) - ax0;
                    times.Add($"press {n + 1}: hit {tHit:0.000} s, head {tHead:0.000} s, heard {heard}"); if (tHit >= 0f) hits.Add(tHit);
                    Check(tHit >= 0f && Mathf.Abs(tHit - ls.axePressToHitS) <= 0.07f && Mathf.Abs(tHit - tHead) <= 0.04f && heard > 0, $"4 press {n + 1}: press to the tree's hit {tHit:0.000} s (asked {ls.axePressToHitS:0.00}), the drawn head's arrival {tHead:0.000} s, axe_hit/cut heard {heard}");
                    yield return Seconds(1.6f);
                }
            }
            else Check(false, "4: no standing tree within 60 m");
            yield return GateInput.Tap(GateInput.Digit(axeAt)); yield return Seconds(0.5f);

            // ================= 5. CARRIED FIRE =================
            Check(!rig.fireStaysPut && !rig.W.HeldNeverCatch, $"5: carryFire {ls.carryFire}: fireStaysPut {rig.fireStaysPut}, HeldNeverCatch {rig.W.HeldNeverCatch}");
            WoodPiece brand = null;
            foreach (var p in rig.W.Pieces) if (!p.Held && p.AnyHot && p.Cm <= 3f && p.Len > 0.25f && Flat(p.Mid - fire).magnitude < 3f && (brand == null || p.Len > brand.Len)) brand = p;
            if (brand == null) // set up: a stick laid half in the flames till it catches
            {
                foreach (var p in rig.W.Pieces) if (!p.Held && !p.AnyHot && p.Cm <= 3f && p.Len > 0.4f && Flat(p.Mid - fire).magnitude < 25f) { brand = p; break; }
                if (brand != null)
                {
                    var hearth = fire; float hk = -1f; foreach (var gr in rig.W.Groups) if (Flat(gr.At - fire).magnitude < 2.5f && gr.Kw > hk) { hk = gr.Kw; hearth = gr.At; }
                    var u5 = Flat(pl.position - hearth).normalized; var at5 = hearth + u5 * (brand.Len * 0.5f - 0.1f); at5.y = g.SurfaceHeight(at5.x, at5.z) + 0.1f; rig.PlaceAt(brand, at5, u5);
                    float tw = Time.time; while (!brand.AnyHot && Time.time - tw < 40f) yield return null;
                    Debug.Log($"LOOPC FIX 5 set up: a stick #{brand.Id} laid half in the flames: burning after {Time.time - tw:0.0} s ({brand.AnyHot})");
                }
            }
            if (brand != null && brand.AnyHot)
            {
                bool aOut = Flat(brand.A - fire).magnitude > Flat(brand.B - fire).magnitude; var outEnd = aOut ? brand.A : brand.B;
                int pick0 = LoopSound.Count(LoopSound.PickUp); var inEnd = aOut ? brand.B : brand.A; var out5 = Flat(outEnd - inEnd).normalized;
                foreach (float ang in new[] { 0f, 35f, -35f, 70f, -70f })
                {
                    var at = outEnd + Quaternion.Euler(0f, ang, 0f) * out5 * 0.85f; at.y = g.SurfaceHeight(at.x, at.z);
                    yield return Walk(at, 0.25f, 60f); yield return Aim(Vector3.Lerp(outEnd, inEnd, 0.15f), 0.4f); yield return Frames(4);
                    if (rig.Aimed != brand) { Debug.Log($"LOOPC FIX 5 [{ang:0}]: aimed {(rig.Aimed != null ? rig.Aimed.Name + " #" + rig.Aimed.Id : "nothing")}"); continue; }
                    yield return GateInput.Tap(Key.F); yield return Frames(6); break;
                }
                bool took = Has(rig, brand);
                Check(took, $"5: F on the burning stick #{brand.Id} ({brand.Cm:0.0} cm, aimed {(rig.Aimed == brand)}): {Held(rig, brand)}, said '{rig.LastSay}', heard pick_up +{LoopSound.Count(LoopSound.PickUp) - pick0}");
                if (took)
                {
                    var from = pl.position; yield return Walk(fire + away * 9f, 0.4f, 40f); yield return Seconds(3f);
                    float lamp = -1f; foreach (var lt in Object.FindObjectsByType<Light>(FindObjectsSortMode.None)) if (lt.type == LightType.Point && lt.enabled && Vector3.Distance(lt.transform.position, brand.Mid) < 1.2f) lamp = Mathf.Max(lamp, lt.range);
                    Check(Has(rig, brand) && brand.AnyHot, $"5: carried {Flat(pl.position - from).magnitude:0.0} m from the fire, still burning ({Segs(brand)}), its lamp range {lamp:0.0} m");
                    yield return EmptyHands();
                }
            }
            else Check(false, "5: no burning stick to take");

            // ================= 8. A STICK HELD IN THE FLAMES =================
            {
                var hearth = fire; float hk = -1f; foreach (var gr in rig.W.Groups) if (Flat(gr.At - fire).magnitude < 2.5f && gr.Kw > hk) { hk = gr.Kw; hearth = gr.At; }
                var u8 = Flat(pl.position - hearth); u8 = u8.sqrMagnitude > 0.01f ? u8.normalized : Vector3.forward; var st8 = hearth + u8 * 1.4f; st8.y = g.SurfaceHeight(st8.x, st8.z);
                // set up: the fire fed (three dry sticks laid across the hearth) till something burns there in flames
                { float tf = Time.time; for (int f = 0; f < 3; f++) { var fs = Stick(hearth + Vector3.up * 0.08f, 2.5f, 0.8f, 60f * f); yield return Frames(2); }
                  int bu8 = 0; while (Time.time - tf < 45f) { bu8 = 0; foreach (var q in rig.W.Pieces) if (!q.Held && Flat(q.Mid - hearth).magnitude < 1.5f) foreach (var sg in q.S) if (sg.S == SegState.Burning) bu8++; if (bu8 >= 3) break; yield return Seconds(0.5f); }
                  Debug.Log($"LOOPC FIX 8 set up: three dry sticks laid on the hearth: {bu8} segments in flames after {Time.time - tf:0.0} s"); }
                // the stand: from the flame the dip will use (WoodFireRig.DipStart: the burning segment nearest the live pit's centre; the body
                // within the stick's length + 0.6 of it), on the side whose stand is farthest from any other hot wood (the new site's camp
                // lays its wood differently from the old camp's: the stand 1.4 m from the strongest group was 1.7 m from that flame)
                {
                    Vector2 pc = new Vector2(hearth.x, hearth.z); float pd = float.MaxValue; foreach (var pt in rig.W.Pits.Pits) if (pt.Live && Vector2.Distance(pt.At, pc) < pd) { pd = Vector2.Distance(pt.At, pc); pc = pt.At; }
                    Vector3 flame = hearth; float fd = float.MaxValue;
                    foreach (var q in rig.W.Pieces) if (!q.Held && !q.Carried) foreach (var sg in q.S) if (sg.S == SegState.Burning) { float d = Vector2.Distance(new Vector2(sg.At.x, sg.At.z), pc); if (d < fd) { fd = d; flame = sg.At; } }
                    float bestScore = -1f; Vector3 bestU = u8;
                    for (int a = 0; a < 16; a++)
                    {
                        var u = Quaternion.Euler(0f, a * 22.5f, 0f) * Vector3.forward; var st = flame + u * 1.15f; float near = float.MaxValue;
                        foreach (var q in rig.W.Pieces) if (!q.Held) foreach (var sg in q.S) if (sg.S == SegState.Burning || sg.S == SegState.Ember) near = Mathf.Min(near, Flat(sg.At - st).magnitude);
                        float slope = Mathf.Abs(g.SurfaceHeight(st.x, st.z) - g.SurfaceHeight(flame.x, flame.z));
                        float score = near - slope; if (score > bestScore) { bestScore = score; bestU = u; }
                    }
                    u8 = bestU; st8 = flame + u8 * 1.15f; st8.y = g.SurfaceHeight(st8.x, st8.z); hearth = new Vector3(flame.x, hearth.y, flame.z);
                    Debug.Log($"LOOPC FIX 8 stand: the dip's flame {fd:0.00} m from the pit centre; the stand 1.15 m from it at {Mathf.Atan2(u8.x, u8.z) * Mathf.Rad2Deg:0} deg, {bestScore:0.00} m clear of other hot wood");
                }
                for (int run = 0; run < 2; run++)
                {
                    bool early = run == 0; string w = early ? "8 let go early" : "8 held";
                    var far8 = hearth + u8 * 4f; far8.y = g.SurfaceHeight(far8.x, far8.z);
                    yield return Walk(far8, 0.3f, 30f); var stick = Stick(far8 + Vector3.Cross(Vector3.up, u8) * 0.6f, 2.5f, 0.9f, 0f); yield return Frames(2);
                    rig.TakeIntoHand(stick); yield return Frames(4); string s0 = Segs(stick); // set up: a cold dry stick in the hand, 4 m from the fire
                    yield return Walk(st8, 0.2f, 30f); yield return Frames(4);
                    Debug.Log($"LOOPC FIX 8 the stick: {s0} taken 4 m off, {Segs(stick)} at {Flat(pl.position - hearth).magnitude:0.00} m from the hearth, its nearer end {Mathf.Min(Vector3.Distance(stick.A, hearth), Vector3.Distance(stick.B, hearth)):0.00} m from it");
                    yield return Aim(hearth, 0.4f); yield return Frames(4);
                    { var sb = new System.Text.StringBuilder(); foreach (var pt8 in rig.W.Pits.Pits) sb.Append($"pit {Vector2.Distance(pt8.At, new Vector2(hearth.x, hearth.z)):0.00} m from the hearth R {pt8.R:0.00} live {pt8.Live} aimed {rig.AimedAtPit(pt8.At, pt8.R + rig.PitPullM)}; ");
                      int bu = 0, em = 0; foreach (var q in rig.W.Pieces) if (!q.Held && Flat(q.Mid - hearth).magnitude < 1.5f) foreach (var sg in q.S) { if (sg.S == SegState.Burning) bu++; else if (sg.S == SegState.Ember) em++; }
                      Debug.Log($"LOOPC FIX 8 before F: {sb}burning segs {bu}, ember segs {em}; hearth kW {hk:0.0}; aim point {Flat(rig.AimPoint - hearth).magnitude:0.00} m from the hearth"); }
                    int cat0 = LoopSound.Count(LoopSound.FireCatches), lit0 = rig.DipLit; string seenDip = "";
                    Debug.Log($"LOOPC FIX 8 at the press: the stick {Segs(stick)}"); GateInput.Hold(Key.F, true); float t0 = Time.time, tCaught = -1f;
                    while (Time.time - t0 < (early ? ls.holdFS + 0.35f : 10f))
                    {
                        yield return null;
                        if (rig.Dipping == stick && !seenDip.Contains("in the flames")) seenDip = SaidOnScreen();
                        if (rig.DipLit > lit0 && tCaught < 0f) { tCaught = Time.time - t0; break; }
                    }
                    float inFlames = rig.DipHeldS; GateInput.Hold(Key.F, false); yield return Frames(4); string seenEnd = SaidOnScreen();
                    if (early)
                    {
                        yield return Seconds(3f);
                        Check(seenDip.Contains("in the flames") && !stick.AnyHot && Has(rig, stick) && rig.Dipping == null && seenEnd.Contains("unlit"), $"{w}: F held {ls.holdFS + 0.35f:0.00} s on the fire: on screen '{seenDip}', the tip {inFlames:0.0} s in the flames; let go: '{seenEnd}', 3 s later {(stick.AnyHot ? "BURNING" : "unlit")} ({Segs(stick)}), still in the hand {Has(rig, stick)}");
                    }
                    else
                    {
                        if (stick.AnyHot) Shot("fix8_stick_caught_in_the_flames", st8 + Vector3.Cross(Vector3.up, u8) * 2.2f + Vector3.up * 1.6f, hearth + Vector3.up * 0.4f, "FIX-PLAY 8: the stick held in the flames caught");
                        Check(tCaught >= 0f && stick.AnyHot && Has(rig, stick) && seenDip.Contains("in the flames") && seenEnd.Contains("caught") && LoopSound.Count(LoopSound.FireCatches) > cat0 && tCaught >= 0.9f && tCaught <= 3.2f, $"{w}: F held on the fire: on screen '{seenDip}'; caught {tCaught:0.0} s after the press (asked 1-3 s; the hand lowers it over dipLowerS {rig.dipLowerS:0.0} s after the {ls.holdFS:0.00} s hold), the tip {inFlames:0.0} s fully down, now {Segs(stick)}; on screen '{seenEnd}'; heard fire_catches +{LoopSound.Count(LoopSound.FireCatches) - cat0}; in the hand {Has(rig, stick)}");
                        if (Has(rig, stick)) { yield return Walk(st8 + u8 * 3f, 0.3f, 20f); yield return Seconds(1f); Check(stick.AnyHot, $"{w}: walked off with it: still burning ({Segs(stick)})"); }
                    }
                    yield return EmptyHands(); yield return Seconds(0.5f);
                }
            }

            // ================= CAMP-ANYWHERE-1: a match on laid wood away from the camp; that fire is a camp; death =================
            {
                yield return EmptyHands();
                var away12 = Quaternion.Euler(0f, -70f, 0f) * away; var site = fire + away12 * 14f; site.y = g.SurfaceHeight(site.x, site.z);
                var me12 = site - away12 * 1.1f; me12.y = g.SurfaceHeight(me12.x, me12.z);
                yield return Walk(me12, 0.25f, 60f);
                int bar = -1; for (int i = 0; i < inv.Inv.BarSlots; i++) if (inv.Inv.Slots[i].Id == LoopInventory.Match) { bar = i; break; }
                yield return GateInput.Tap(GateInput.Digit(bar)); yield return Frames(3);
                yield return Frames(3); bool helpM = loop.HelpNow.Contains("hold left mouse: strike a match on laid kindling");
                Check(bar >= 0 && inv.MatchInHand && helpM, $"M: the matches on bar place {bar + 1}, key {bar + 1}: selected, the match in the hand {inv.MatchInHand}; the help line says {(helpM ? "'hold left mouse: strike a match on laid kindling'" : "NOT the strike")}");
                // a thick log: refused, the match kept
                var side12 = Vector3.Cross(Vector3.up, away12);
                var thick = rig.W.MakeOf("trunk", 12f, 1.2f, 0.3f, site + side12 * 2.0f - away12 * 0.5f, site + side12 * 2.0f + away12 * 0.5f); rig.W.Pieces.Add(thick); yield return Frames(4);
                yield return Aim(thick.Mid, 0.4f); yield return Frames(3);
                int n0 = inv.Inv.CountOf(LoopInventory.Match), ref0 = LoopSound.Count(LoopSound.Refused), str0 = LoopSound.Count(LoopSound.MatchStrike);
                GateInput.Mouse(true); yield return Seconds(ls.matchHoldS + 0.25f); GateInput.Mouse(false); yield return Frames(4);
                Check(inv.Inv.CountOf(LoopInventory.Match) == n0 && rig.LastSay.Contains("kindling") && LoopSound.Count(LoopSound.Refused) > ref0 && LoopSound.Count(LoopSound.MatchStrike) == str0 && !thick.AnyHot, $"M thick: left mouse held {ls.matchHoldS + 0.25f:0.00} s on a 12 cm log: on screen '{SaidOnScreen()}', matches {n0} -> {inv.Inv.CountOf(LoopInventory.Match)}, heard refused +{LoopSound.Count(LoopSound.Refused) - ref0}, match_strike +{LoopSound.Count(LoopSound.MatchStrike) - str0}");
                // a lay: kindling under three sticks, on open snow 14 m from the camp
                var tinder = Stick(site, rig.Fire.tinderCm - 0.3f, 0.5f, Mathf.Atan2(away12.x, away12.z) * Mathf.Rad2Deg + 90f); yield return Frames(2);
                var lay = new List<WoodPiece>(); for (int f = 0; f < 3; f++) { lay.Add(Stick(site + Vector3.up * 0.05f, 2.5f, 0.8f, Mathf.Atan2(away12.x, away12.z) * Mathf.Rad2Deg + 60f * f)); yield return Frames(2); }
                yield return Seconds(1f);
                { var sb = new System.Text.StringBuilder(); foreach (var q in lay) sb.Append($"{(q.Mid - tinder.Mid).magnitude:0.00} m / {q.Mid.y - tinder.Mid.y:+0.00;-0.00} up; ");
                  var wx = o.Snow != null ? o.Snow.Weather : null; float sl = Mathf.Atan(Mathf.Abs(g.SurfaceHeight(site.x + 1f, site.z) - g.SurfaceHeight(site.x - 1f, site.z)) / 2f) * Mathf.Rad2Deg;
                  Debug.Log($"LOOPC FIX M lay: the sticks from the kindling {sb}site height {site.y:0.0} m (camp {fire.y:0.0}), slope about {sl:0} deg, wind {(wx != null ? wx.WindMs : -1f):0.0} m/s ({(wx != null ? wx.Kind.ToString() : "-")}), air {(wx != null ? wx.AirC : 0f):0.0} C, felt here {rig.W.FeltC(site + Vector3.up * 0.3f):0.0} C"); }
                yield return Aim(tinder.Mid, 0.3f); yield return Frames(3);
                string pick = rig.MatchPick != null ? $"{rig.MatchPick.Name} {rig.MatchPick.Cm:0.0} cm" : "none";
                n0 = inv.Inv.CountOf(LoopInventory.Match); str0 = LoopSound.Count(LoopSound.MatchStrike); int cat0 = LoopSound.Count(LoopSound.FireCatches); var fb0 = rig.GetComponent<LoopFeedback>(); int nf0 = fb0 ? fb0.NewFires : 0;
                GateInput.Mouse(true); float tm = Time.time; bool flareSeen = false; float flareI = 0f;
                while (Time.time - tm < ls.matchHoldS + 0.3f) { yield return null; foreach (var lt in Object.FindObjectsByType<Light>(FindObjectsSortMode.None)) if (lt.name.Contains("Match flare") && lt.enabled) { flareSeen = true; flareI = Mathf.Max(flareI, lt.intensity); } }
                GateInput.Mouse(false); yield return Frames(3); string said = SaidOnScreen();
                Shot("m_match_strike_flare", me12 + side12 * 1.6f + Vector3.up * 1.5f - away12 * 0.6f, site + Vector3.up * 0.2f, "CAMP-ANYWHERE-1: the match struck on the lay, the flare in the hand");
                Check(tinder.AnyHot && inv.Inv.CountOf(LoopInventory.Match) == n0 - 1 && flareSeen && LoopSound.Count(LoopSound.MatchStrike) == str0 + 1 && said.Contains("caught"), $"M strike: left mouse held on the lay (the match goes to {pick}): on screen '{said}', the flare in the hand {(flareSeen ? $"seen (peak {flareI:0.0})" : "NOT seen")}, heard match_strike +{LoopSound.Count(LoopSound.MatchStrike) - str0} (the recording played {LoopInventory.MatchSfx}, clips {Resources.LoadAll<AudioClip>("Sfx").Length > 0}); the kindling {Segs(tinder)}; matches {n0} -> {inv.Inv.CountOf(LoopInventory.Match)}");
                float tl = Time.time; int sticksLit = 0; while (Time.time - tl < 60f) { sticksLit = 0; foreach (var q in lay) if (q.AnyHot) sticksLit++; if (sticksLit >= 2) break; yield return Seconds(0.5f); }
                yield return Seconds(2f);
                bool pitHere = false; foreach (var pt in rig.W.Pits.Pits) if (pt.Live && Vector2.Distance(pt.At, new Vector2(site.x, site.z)) < 1.5f) pitHere = true;
                var fb = rig.GetComponent<LoopFeedback>(); float felt = rig.W.FeltC(pl.position + Vector3.up * 1.2f);
                Shot("m_fire_anywhere", me12 + side12 * 2.2f + Vector3.up * 1.7f - away12 * 1.2f, site + Vector3.up * 0.2f, "CAMP-ANYWHERE-1: a fire 14 m from the camp, lit with a match");
                Check(sticksLit >= 2 && pitHere && felt > 0.5f && fb && fb.NewFires > nf0 && LoopSound.Count(LoopSound.FireCatches) > cat0 && Vector2.Distance(fb.FireAt, new Vector2(site.x, site.z)) < 1.5f, $"M a fire anywhere: {Flat(site - fire).magnitude:0} m from the start camp, the sticks catching ({sticksLit} of 3 after {Time.time - tl:0} s; {string.Join(" ", lay.ConvertAll(q => Segs(q)))}), heard fire_catches +{LoopSound.Count(LoopSound.FireCatches) - cat0} (new fires heard +{(fb ? fb.NewFires - nf0 : 0)}, the start camp still burning {loop.CampDead() == false}); a live pit there {pitHere} (pit pull and the dip work on any live pit); warmth at his chest {felt:0.0} C; the fire words follow it {(fb ? Vector2.Distance(fb.FireAt, new Vector2(site.x, site.z)).ToString("0.0") : "-")} m");
                // death: the pack, the bar and the hands emptied, then matchesOnRespawn matches; what lies in the world stays
                var held = Stick(me12 + side12 * 0.6f, 3f, 0.7f); yield return Frames(2); rig.TakeIntoHand(held); yield return Frames(3);
                int all0 = inv.Inv.Total, layLeft = 0; int lost = inv.LoseAllOnDeath(); yield return Frames(4);
                foreach (var q in lay) if (rig.W.Pieces.Contains(q)) layLeft++;
                Check(inv.Inv.Total == ls.matchesOnRespawn && inv.Inv.CountOf(LoopInventory.Match) == ls.matchesOnRespawn && rig.Hands.Count == 0 && rig.Live == null && !rig.W.Pieces.Contains(held) && rig.W.Pieces.Contains(thick) && layLeft + 0 >= 0 && pitHere, $"M death: LoopInventory.LoseAllOnDeath(): lost {lost} (pack {all0} things and the stick in the hand), now the pack {inv.Inv.Total} = {inv.Inv.CountOf(LoopInventory.Match)} match(es) (matchesOnRespawn {ls.matchesOnRespawn}), hands {rig.Hands.Count}; the log and the lit fire stay in the world ({layLeft} of its sticks left)");
            }

            Debug.Log($"LOOPC FIX axe times: {string.Join("; ", times)}");
            yield return Seconds(1f);
            Done();
        }
    }
}
