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
                    if (built) { typeof(LoopCraft).GetMethod("Build", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(k, new object[] { k.TheBench }); yield return Frames(4); }
                    yield return Walk(stand, 0.25f, 60f); yield return Aim(log.Mid, 0.4f); yield return Frames(4);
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
                    yield return Aim(log.Mid, 0.4f); yield return Frames(4); inv.BenchWhy = "(not asked)";
                    yield return GateInput.Tap(Key.F); yield return Frames(6);
                    Check(Has(rig, log), $"1 {b}: and the log once more ({Flat(log.Mid - benchAt).magnitude:0.0} m from the bench, aimed {(rig.Aimed == log ? $"the log, direct {rig.AimedDirect}" : rig.Aimed != null ? rig.Aimed.Name : "nothing")}): F on it, it is {Held(rig, log)}, why '{inv.BenchWhy}', the list {(k.ListShown ? "open" : "shut")}, said '{rig.LastSay}'");
                    yield return EmptyHands(); yield return Frames(6);
                    if (k.ListShown) { yield return GateInput.Tap(Key.F); yield return Frames(4); } if (!CursorGate.Locked) { yield return GateInput.Click(); yield return Frames(3); }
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

            Debug.Log($"LOOPC FIX axe times: {string.Join("; ", times)}");
            yield return Seconds(1f);
            Done();
        }
    }
}
