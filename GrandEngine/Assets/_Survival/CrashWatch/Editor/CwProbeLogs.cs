using System.Collections;
using System.Collections.Generic;
using System.IO;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using UnityEngine;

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
            logsBad = 0; CrashWatchRig.PlayOn = true; yield return Up6(); var r = CrashWatchRig.I; var L = r ? r.Lay : null; if (T == null || !r || !r.CrashLaid || L == null || L.Lane == null) { Say("FAIL the crash world with its lane did not come up"); Done(2); yield break; }
            CrashWatchPatrol.ProbeOff = true; if (CrashWatchPatrol.I) CrashWatchPatrol.Lay(r); var cb = Object.FindAnyObjectByType<ColdBody>(); var axe = Object.FindAnyObjectByType<WoodAxe>(); var fire = Object.FindAnyObjectByType<WoodFireRig>(); var lane = L.Lane;
            IEnumerator Wait(float s) { float t = Time.time; while (Time.time - t < s) { if (cb) { cb.Warmth = 100f; cb.Health = 100f; } yield return null; } }
            { float t = Time.time; while (!r.HullNightLaid && Time.time - t < 60f) yield return Wait(0.5f); } yield return Wait(20f);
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
            // what lies within 30 m of him, by kind: the same before the save and after the load
            string Near() { var n = new SortedDictionary<string, (int n, float kg)>(); foreach (var p in fire.W.Pieces) { if (p.Held || p.Carried || Flat(p.Mid - pl.position).magnitude > 30f || (p.Kind != "trunk" && p.Kind != "log" && p.Kind != "round")) continue; n.TryGetValue(p.Kind, out var a); n[p.Kind] = (a.n + 1, a.kg + p.Kg); } string s = ""; foreach (var kv in n) s += $" {kv.Value.n} {kv.Key} {kv.Value.kg:0} kg;"; return s; }
            int Twice() { int n = 0; var ps = fire.W.Pieces; for (int i = 0; i < ps.Count; i++) if (ps[i].Kind == "trunk") for (int j = i + 1; j < ps.Count; j++) if (ps[j].Kind == "trunk" && (ps[i].Mid - ps[j].Mid).magnitude < 0.3f && Mathf.Abs(ps[i].Len - ps[j].Len) < 0.1f) n++; return n; }
            string n1 = Near(); int his1 = logs.HisNow, real1 = logs.RealNow; Say("  " + O.SaveDebug(f1)); yield return Wait(2f);
            Say("  " + O.LoadDebug(f1)); yield return Wait(10f); string n2 = Near();
            GGate(cut.His && cut.P == null && !Shown(lane, cut) && Twice() == 0, $"loaded after the cut: the cut trunk is still his ({cut.His}) and not drawn again ({!Shown(lane, cut)}); {Twice()} trunks lie twice; his {his1} before, {logs.HisNow} now (the {real1} that were real at the save stay real wood)");
            GGate(n1 == n2, $"the wood within 30 m, before:{n1} after:{n2}"); GGate(Both() == "", $"after the load {(Both() == "" ? "each trunk is real or drawn, never both" : Both())}");
            if (tree != null) GGate(tree.His && (tree.S == null || !tree.S.Go), "the felled burnt tree does not stand again");
            Say("  " + O.LoadDebug(f0)); yield return Wait(10f);
            GGate(!(tree != null && (tree.His || tree.S == null || !tree.S.Go || !axe.Trees.Contains(tree.S))) && Twice() == 0 && Both() == "", $"the save from before the cut: the burnt tree stands again, {Twice()} trunks lie twice, {(Both() == "" ? "none both real and drawn" : Both())}; {logs.HisNow} trunks real for good ({real0} were real at that save)");
            Say($"RESULT logs seed {T.Seed} ON: {logsBad} FAIL; the worst frame of laying and lifting {worstWork:0.00} ms"); Done(logsBad == 0 ? 0 : 1);
        }
        static bool Shown(CrashLane lane, CrashLogs.Log l) { foreach (var d in lane.Lying) if ((d.A - l.A).sqrMagnitude < 1e-4f) return d.Shown; return false; }
    }
}
