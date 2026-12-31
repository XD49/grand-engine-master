using System.Collections;
using System.Collections.Generic;
using System.IO;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.CrashWatch.EditorTools
{
    // CRASH-LOGS-1: the crash's trees as real wood. -cwLogs -cwSeed N [-cw12k -cwForest]: the time a frame takes at the wake place and in the lane (run it with crash.real_logs on and off),
    // and with it on: near ones real and far ones drawn, never both; one cut, one tree felled; a save before the cut and one after it, each loaded.
    public static partial class CwProbe
    {
        static bool CwLogs => HasArg("-cwLogs"); static int logsBad;
        static void GSay(string s) => Say(s); static void GGate(bool ok, string s) { if (!ok) logsBad++; Say($"  {(ok ? "PASS" : "FAIL")} {s}"); }
        static IEnumerator RunLogs()
        {
            logsBad = 0; CrashWatchRig.PlayOn = true; CrashWatchPatrol.ProbeOff = false; CrashWatchPatrol.ProbeHold = true; /* the rifle is handed out (the start's black waits for it), no machine comes */ yield return Up6(); var r = CrashWatchRig.I; var L = r ? r.Lay : null; if (T == null || !r || !r.CrashLaid || L == null || L.Lane == null) { Say("FAIL the crash world with its lane did not come up"); Done(2); yield break; }
            var cb = Object.FindAnyObjectByType<ColdBody>(); var axe = Object.FindAnyObjectByType<WoodAxe>(); var fire = Object.FindAnyObjectByType<WoodFireRig>(); var lane = L.Lane;
            IEnumerator Wait(float s) { float t = Time.time; while (Time.time - t < s) { if (cb) { cb.Warmth = 100f; cb.Health = 100f; } yield return null; } }
            { float t = Time.time; while (!r.HullNightLaid && Time.time - t < 60f) yield return Wait(0.5f); } yield return Wait(20f);
            { float t = Time.realtimeSinceStartup; while (CrashWatchRestart.KeysDead && Time.realtimeSinceStartup - t < 240f) yield return Wait(0.5f); GGate(!CrashWatchRestart.KeysDead, $"the start's black has lifted and his keys live"); var pt = CrashWatchPatrol.I; if (pt && pt.Swarm) pt.Swarm.Clear(); }
            var pl = T.Player.transform; var logs = r.LogsNow; string on = CrashLogs.On ? "ON" : "OFF"; Vector2 mid = L.PathAt(35f, 0f);
            { float best = -1f; for (float s = 10f; s < lane.LongM; s += 5f) { var c = L.PathAt(s, 0f); int n = 0; foreach (var d in lane.Lying) if (CrashLane.Seg(c, V2(d.A), V2(d.B)) < 18f) n++; if (n > best) { best = n; mid = c; } } Say($"  the fullest place of the lane is {Vector2.Distance(mid, L.Stand):0} m from him, {best} felled trunks within 18 m"); }
            GGate(CrashLogs.On == (logs != null), $"seed {T.Seed}: crash.real_logs is {on}, the logs' own script is {(logs ? "there" : "not there")}");
            if (logs) { float kg = 0f, kgB = 0f; int nb = 0; foreach (var l in logs.Logs) { float k = WoodCut.FrustumKg(axe.Cut, l.ButtCm, l.TopCm, Vector3.Distance(l.A, l.B)); if (l.Name == "burnt trunk") { kgB += k; nb++; } else kg += k; } Say($"  {logs.Logs.Count - nb} felled trunks of the lane hold {kg:0} kg of wood, {nb} burnt trunks {kgB:0} kg; {logs.Snags.Count} burnt trees stand and can be felled; {lane.Stubs.Count} broken stumps and {r.CharredStumps} burnt stumps stay pictures"); }
            // 1 the time of a frame, the same places on and off
            Time.captureFramerate = 0; float worstWork = 0f;
            foreach (var (name, at) in new[] { ("the wake place", L.Stand), ("the lane", mid) })
            {
                O.Move.Place(new Vector3(at.x, r.GroundY(at.x, at.y), at.y), CrashLayout.Bearing(L.UpSlide)); float peak = 0f; { float t = Time.time; while (Time.time - t < 12f) { if (cb) { cb.Warmth = 100f; cb.Health = 100f; } if (logs) peak = Mathf.Max(peak, logs.WorkMs); yield return null; } } worstWork = Mathf.Max(worstWork, peak);
                var ms = new List<float>(); for (float t = Time.realtimeSinceStartup; Time.realtimeSinceStartup - t < 15f;) { if (cb) { cb.Warmth = 100f; cb.Health = 100f; } yield return null; ms.Add(Time.unscaledDeltaTime * 1000f); } ms.Sort(); float sum = 0f; foreach (var x in ms) sum += x;
                Say($"  frame {on} at {name}: mean {sum / ms.Count:0.00} ms, middle {ms[ms.Count / 2]:0.00}, slowest in a hundred {ms[(int)(ms.Count * 0.99f)]:0.00}, {ms.Count} frames; {fire.W.Pieces.Count} pieces of wood{(logs ? $", {logs.RealNow} trunks real; laying them took {peak:0.00} ms in the worst frame" : "")}");
            }
            if (!logs) { Say($"RESULT logs seed {T.Seed} OFF: {logsBad} FAIL"); Done(logsBad == 0 ? 0 : 1); yield break; }

            int drawn = 0; System.Action<UnityEngine.Rendering.ScriptableRenderContext, Camera> onCam = (c, m) => { if (m.cameraType == CameraType.Game && m.targetTexture == null) drawn++; };
            if (!Application.isBatchMode) { var gv = UnityEditor.EditorWindow.GetWindow(typeof(UnityEditor.Editor).Assembly.GetType("UnityEditor.GameView")); gv.Show(); gv.maximized = true; gv.Focus(); Application.runInBackground = true; QualitySettings.vSyncCount = 0; Application.targetFrameRate = -1; yield return Wait(3f); }
            UnityEngine.Rendering.RenderPipelineManager.endCameraRendering += onCam;
            // 1b the same places in the same run, real and drawn by turns: what the real ones cost, the drawing with it when there is a window
            foreach (var (name, at) in new[] { ("the wake place", L.Stand), ("the lane", mid) })
            {
                O.Move.Place(new Vector3(at.x, r.GroundY(at.x, at.y), at.y), CrashLayout.Bearing(L.UpSlide)); var sums = new float[2]; var ns = new int[2]; var all = new[] { new List<float>(), new List<float>() }; int real = 0; drawn = 0; int f0a = Time.frameCount;
                for (int turn = 0; turn < 6; turn++)
                {
                    int k = turn % 2; logs.Paused = k == 1; yield return Wait(8f); if (k == 0) real = Mathf.Max(real, logs.RealNow);
                    for (float t = Time.realtimeSinceStartup; Time.realtimeSinceStartup - t < 8f;) { if (cb) { cb.Warmth = 100f; cb.Health = 100f; } yield return null; float x = Time.unscaledDeltaTime * 1000f; sums[k] += x; ns[k]++; all[k].Add(x); }
                }
                int fr = Time.frameCount - f0a, dr = drawn; logs.Paused = false; foreach (var a in all) a.Sort();
                Say($"  frame by turns at {name} ({(Application.isBatchMode ? "no window" : $"with a window, {Screen.width} x {Screen.height}")}; the game's camera drew {dr} times in {fr} frames): {real} trunks real mean {sums[0] / ns[0]:0.00} ms, middle {all[0][ns[0] / 2]:0.00}, slowest in a hundred {all[0][(int)(ns[0] * 0.99f)]:0.00}; all drawn mean {sums[1] / ns[1]:0.00}, middle {all[1][ns[1] / 2]:0.00}, slowest in a hundred {all[1][(int)(ns[1] * 0.99f)]:0.00}");
            }
            UnityEngine.Rendering.RenderPipelineManager.endCameraRendering -= onCam;
            if (!Application.isBatchMode) GGate(drawn > 0, "the game view was really drawn, so the times hold the drawing");
            if (HasArg("-cwFrameOnly")) { Say($"RESULT logs seed {T.Seed} ON, the frame time only: {logsBad} FAIL"); Done(logsBad == 0 ? 0 : 1); yield break; }

            yield return Wait(8f);
            // 2 near ones real, far ones drawn, none both, none lost
            string Both() { int two = 0, none = 0; foreach (var l in logs.Logs) { if (l.His) continue; bool real = l.P != null && fire.W.Pieces.Contains(l.P); bool drawn = false; foreach (var d in lane.Lying) if ((d.A - l.A).sqrMagnitude < 1e-4f) drawn = d.Shown && d.Col.enabled; if (l.Name == "burnt trunk") continue; if (real && drawn) two++; if (!real && !drawn) none++; } return two + none == 0 ? "" : $"{two} both real and drawn, {none} neither"; }
            GGate(logs.RealNow > 0 && Both() == "", $"in the lane {logs.RealNow} trunks are real, {logs.HisNow} his; {(Both() == "" ? "each trunk is real or drawn, never both" : Both())}");
            { float far = 0f, mean = 0f; int n = 0, burnt = 0; foreach (var l in logs.Logs) if (l.P != null) { far = Mathf.Max(far, l.SettledM); mean += l.SettledM; n++; if (l.P.S[0].Charred) burnt++; } GGate(logs.HisNow == 0 && burnt == n, $"laid real they settle {mean / Mathf.Max(1, n):0.00} m from the picture on average, {far:0.00} m at most; {burnt} of {n} have burnt bark; {logs.HisNow} rolled off by themselves and count as his"); }
            var away = mid + (mid - L.Stand).normalized * 5f + new Vector2(L.RightUp.x, L.RightUp.y) * 90f; O.Move.Place(new Vector3(away.x, r.GroundY(away.x, away.y), away.y), 0f); yield return Wait(8f);
            { int near = 0; foreach (var l in logs.Logs) if (l.P != null && CrashLane.Seg(V2(pl.position), V2(l.A), V2(l.B)) > logs.dropM + 1f) near++; GGate(near == 0 && Both() == "", $"90 m to the side: {logs.RealNow} real, {near} of them past {logs.dropM:0} m; {(Both() == "" ? "the rest is drawn again" : Both())}"); }
            O.Move.Place(new Vector3(mid.x, r.GroundY(mid.x, mid.y), mid.y), 0f); yield return Wait(10f);

            // 3 a save before he touches anything; then a trunk cut and a burnt tree felled; a save after
            string dir = Application.temporaryCachePath, f0 = Path.Combine(dir, "cwlogs0.sav"), f1 = Path.Combine(dir, "cwlogs1.sav"); int real0 = logs.RealNow; Say("  " + O.SaveDebug(f0));
            CrashLogs.Log cut = null; foreach (var l in logs.Logs) if (l.P != null && l.ButtCm >= 15f && (cut == null || CrashLane.Seg(V2(pl.position), V2(l.A), V2(l.B)) < CrashLane.Seg(V2(pl.position), V2(cut.A), V2(cut.B)))) cut = l;
            if (cut == null) { GGate(false, "no trunk thick enough to cut is real here"); Done(1); yield break; }
            var P = cut.P; float kg0 = P.Kg; int off0 = axe.RoundsOff, sw = 0; axe.GateTarget = P; while (axe.RoundsOff == off0 && sw < 60) { axe.Hit(P.Mid); sw++; yield return Wait(0.2f); } axe.GateTarget = null; yield return Wait(2f);
            GGate(axe.RoundsOff == off0 + 1 && cut.His, $"a felled trunk of {cut.ButtCm:0} cm, {kg0:0} kg is cut: a length off after {sw} strikes, it is his now ({cut.His})");
            CrashLogs.Snag tree = null; foreach (var s in logs.Snags) if (!s.His && s.S != null && s.S.Go && (tree == null || Flat(s.At - pl.position).magnitude < Flat(tree.At - pl.position).magnitude)) tree = s;
            if (tree != null)
            {
                var by = tree.At + new Vector3(1.2f, 0f, 0f); by.y = r.GroundY(by.x, by.z); O.Move.Place(by, 0f); yield return Wait(1f); GGate(axe.Trees.Contains(tree.S), $"a burnt tree stands as the axe's own ({tree.S.ButtCm:0} cm, {tree.S.H:0.0} m, needs {tree.S.Need} strikes)");
                axe.GateTree = tree.S; int k = 0; while (tree.S.Go && !tree.S.Falling && k < 60) { axe.Hit(tree.At + Vector3.up); k++; yield return Wait(0.2f); } axe.GateTree = null; yield return Wait(6f);
                int stems = 0, black = 0; foreach (var p in fire.W.Pieces) if (axe.Stems.ContainsKey(p.Id) && CrashLane.Seg(V2(p.Mid), V2(tree.At), V2(tree.At) + V2(tree.S.FallDir) * (tree.S.H + 1f)) < 1.5f) { stems++; if (p.S[0].Charred) black++; } GGate(tree.His && stems > 0 && black > 0, $"it falls after {k} strikes and leaves {stems} stem(s) of wood, {black} with burnt bark");
                O.Move.Place(new Vector3(mid.x, r.GroundY(mid.x, mid.y), mid.y), 0f); yield return Wait(3f);
            }
            else Say("  no burnt tree stands on this seed: not tried");
            // with the real keys: one dragged by its end (F, W), one cut (the axe from the bar, the left mouse)
            CrashLogs.Log dragged = null, keyCut = null; Vector3 dragAt = default; int dragId = -1; string dragKind = ""; float dragRoll = 0f; WoodPiece dragP = null;
            {
                var cam = T.Camera; var inv = Object.FindAnyObjectByType<LoopInventory>(); var craft = Object.FindAnyObjectByType<LoopCraft>(); Time.captureFramerate = 30; Pump32(true); GateInput.Begin(); yield return null; yield return GateInput.Click(); yield return Wait(0.5f);
                bool keep = true; IEnumerator Alive() { while (keep) { cb.Warmth = 100f; cb.Health = 100f; yield return null; } } r.StartCoroutine(Alive());
                var near = new List<CrashLogs.Log>(); foreach (var l in logs.Logs) if (l.P != null && !l.His) near.Add(l); near.Sort((a, b) => Flat(a.P.Mid - pl.position).sqrMagnitude.CompareTo(Flat(b.P.Mid - pl.position).sqrMagnitude)); string whyD = "", whyC = "";
                foreach (var l in near)
                {
                    if (dragged != null || l.P == null || l.P.Len < 2.6f) continue; var p = l.P; var ax = Flat(p.B - p.A).normalized; var by = p.A - ax * 0.7f; by.y = r.GroundY(by.x, by.z); O.Move.Place(by, CrashLayout.Bearing(V2(ax))); yield return Wait(0.6f);
                    yield return GateInput.LookAt(cam, Vector3.Lerp(p.A, p.B, 0.06f), 1.5f, 200); yield return Wait(0.2f); var was = p.Mid; yield return GateInput.Tap(Key.F); yield return Wait(0.4f); bool got = fire.Dragged == p || p.Held || p.Carried; if (!got) { whyD += $" [{l.ButtCm:0} cm: '{fire.LastSay}']"; continue; }
                    var to = pl.position - ax * 6f; yield return GateInput.LookAt(cam, to + Vector3.up * 1.2f, 4f, 200); yield return GateInput.HoldFor(Key.W, 5f); yield return GateInput.Tap(Key.F); yield return Wait(0.4f); if (fire.Dragged == p || p.Held || p.Carried) { yield return GateInput.Tap(Key.Q); yield return Wait(0.4f); }
                    yield return Wait(3f); float moved = Flat(p.Mid - was).magnitude; bool loose = !(fire.Dragged == p || p.Held || p.Carried); if (moved > 1f && loose) { dragged = l; dragAt = p.Mid; dragId = p.Id; dragP = p; GGate(l.His, $"F takes a trunk of {l.ButtCm:0} cm, {p.Kg:0} kg by its end and W drags it {moved:0.0} m; let go it lies there and is his ({l.His})"); } else whyD += $" [{l.ButtCm:0} cm: taken, moved {moved:0.0} m, let go {loose}]";
                }
                if (dragged == null) GGate(false, $"no trunk could be dragged with the keys:{whyD}");
                if (inv.Inv.CountOf("axe") == 0) { inv.Inv.Add("axe", new GE.Survival.Inventory.Worn("axe", 999)); Say("  FORCED: an axe put into his pack"); } yield return Wait(0.3f); int slot = -1; for (int i = 0; i < inv.Inv.BarSlots; i++) if (inv.Inv.Slots[i].Id == "axe") slot = i;
                foreach (var l in near)
                {
                    if (keyCut != null || slot < 0 || l.P == null || l.His || l.ButtCm < 15f || (dragP != null && Flat(l.P.Mid - dragP.Mid).magnitude < 5f)) continue; var p = l.P; var ax = Flat(p.B - p.A).normalized; var side = new Vector3(ax.z, 0f, -ax.x); var spot = Vector3.Lerp(p.A, p.B, 0.3f); var by = spot + side * 1.1f; by.y = r.GroundY(by.x, by.z); O.Move.Place(by, CrashLayout.Bearing(V2(-side))); yield return Wait(0.6f);
                    if (!craft.AxeInHand) { yield return GateInput.Tap(GateInput.Digit(slot)); yield return Wait(1.2f); } yield return GateInput.LookAt(cam, spot, 1.2f, 200); yield return Wait(0.3f); int o0 = axe.RoundsOff, s0 = axe.SwingsCut; bool aimed = axe.OnPiece == p;
                    GateInput.Mouse(true); float tc = Time.time; while (axe.RoundsOff == o0 && Time.time - tc < 25f && !(Time.time - tc > 6f && axe.SwingsCut == s0)) yield return null; GateInput.Mouse(false); yield return Wait(1f);
                    if (axe.RoundsOff > o0 && l.His) { keyCut = l; GGate(true, $"the axe from the bar and the left mouse cut a trunk of {l.ButtCm:0} cm: a length off after {axe.SwingsCut - s0} strikes in {Time.time - tc - 1f:0} s, it is his"); } else whyC += $" [{l.ButtCm:0} cm: axe in hand {craft.AxeInHand}, aimed at it {aimed}, {axe.SwingsCut - s0} strikes, his {l.His}]";
                }
                if (keyCut == null) GGate(false, $"no trunk could be cut with the keys (axe in bar place {slot}):{whyC}");
                keep = false; GateInput.End(); Pump32(false); Time.captureFramerate = 0; O.Move.Place(new Vector3(mid.x, r.GroundY(mid.x, mid.y), mid.y), 0f); yield return Wait(9f);
            }
            // what lies within 30 m of him, by kind: the same before the save and after the load
            string Near() { var n = new SortedDictionary<string, (int n, float kg)>(); foreach (var p in fire.W.Pieces) { if (p.Held || p.Carried || Flat(p.Mid - pl.position).magnitude > 30f || (p.Kind != "trunk" && p.Kind != "log" && p.Kind != "round")) continue; n.TryGetValue(p.Kind, out var a); n[p.Kind] = (a.n + 1, a.kg + p.Kg); } string s = ""; foreach (var kv in n) s += $" {kv.Value.n} {kv.Key} {kv.Value.kg:0} kg;"; return s; }
            int Twice() { int n = 0; var ps = fire.W.Pieces; for (int i = 0; i < ps.Count; i++) if (ps[i].Kind == "trunk") for (int j = i + 1; j < ps.Count; j++) if (ps[j].Kind == "trunk" && (ps[i].Mid - ps[j].Mid).magnitude < 0.3f && Mathf.Abs(ps[i].Len - ps[j].Len) < 0.1f) n++; return n; }
            if (dragP != null) { dragRoll = (dragP.Mid - dragAt).magnitude; dragAt = dragP.Mid; dragKind = $"{dragP.Kind}, {dragP.Kg:0} kg, {(fire.W.Pieces.Contains(dragP) ? "whole at the save" : "NO LONGER THERE at the save")}"; } string n1 = Near(); int his1 = logs.HisNow, real1 = logs.RealNow; Say("  " + O.SaveDebug(f1)); yield return Wait(2f);
            Say("  " + O.LoadDebug(f1)); yield return Wait(10f); string n2 = Near();
            GGate(cut.His && cut.P == null && !Shown(lane, cut) && Twice() == 0, $"loaded after the cut: the cut trunk is still his ({cut.His}) and not drawn again ({!Shown(lane, cut)}); {Twice()} trunks lie twice; his {his1} before, {logs.HisNow} now");
            GGate(logs.HisNow == his1 && logs.WaitingNow == 0 && logs.RealNow == real1, $"the untouched ones are matched with their wood again: {real1} real at the save, {logs.RealNow} now, {logs.WaitingNow} not found");
            if (dragged != null) { WoodPiece at = null; foreach (var p in fire.W.Pieces) if (p.Id == dragId) at = p; GGate(at != null && (at.Mid - dragAt).magnitude < 0.3f && dragged.His && !Shown(lane, dragged), $"the dragged trunk ({dragKind}) lies where it lay at the save ({(at != null ? $"{(at.Mid - dragAt).magnitude:0.00} m off" : "its piece is not there")}), his {dragged.His}, its old picture shown {Shown(lane, dragged)}; from the let go to the save it moved {dragRoll:0.00} m"); }
            GGate(n1 == n2, $"the wood within 30 m, before:{n1} after:{n2}"); GGate(Both() == "", $"after the load {(Both() == "" ? "each trunk is real or drawn, never both" : Both())}");
            if (tree != null) GGate(tree.His && (tree.S == null || !tree.S.Go), "the felled burnt tree does not stand again");
            O.Move.Place(new Vector3(away.x, r.GroundY(away.x, away.y), away.y), 0f); yield return Wait(12f); { int still = 0; foreach (var l in logs.Logs) if (!l.His && (l.P != null || l.Waits)) still++; GGate(still == 0 && Both() == "", $"90 m to the side after the load: {still} untouched ones still real; {(Both() == "" ? "all drawn again" : Both())}"); }
            Say("  " + O.LoadDebug(f0)); yield return Wait(10f);
            GGate(logs.HisNow == 0 && logs.WaitingNow == 0 && !(tree != null && (tree.His || tree.S == null || !tree.S.Go || !axe.Trees.Contains(tree.S))) && Twice() == 0 && Both() == "", $"the save from before the cut: the burnt tree stands again, {Twice()} trunks lie twice, {(Both() == "" ? "none both real and drawn" : Both())}; {logs.HisNow} his, {logs.RealNow} real ({real0} at that save)");
            Say($"RESULT logs seed {T.Seed} ON: {logsBad} FAIL; the worst frame of laying and lifting {worstWork:0.00} ms"); Done(logsBad == 0 ? 0 : 1);
        }
        static bool Shown(CrashLane lane, CrashLogs.Log l) { foreach (var d in lane.Lying) if ((d.A - l.A).sqrMagnitude < 1e-4f) return d.Shown; return false; }
    }
}
