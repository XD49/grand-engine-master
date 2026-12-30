using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using UnityEngine;

namespace GE.Survival.CrashWatch.EditorTools
{
    // PATROL-SEARCH-1: the first night, with crash.patrol_search on by -mySwitches. -cw38 -cwPSearch <fire|steel|break> -cwSeed N -cwOut dir/
    //   fire   he sits at his place by the hull fire, which is fed: they must find him, and he must have been in sight for the noticing time before the first attack
    //   steel  he sits at the best hidden place under the hull's steel, the fire fed: a reading of bites and of whether he was seen; they must circle, stop and leave
    //   break  he stands in the open in the dark; when a machine is a third of the way to noticing him he is put behind steel (FORCED): that noticing must drain with no attack. Then he stands in the open again and stays: they must attack
    // FORCED in all: he is placed and held; health and warmth held at 100 (bites are counted); the probe feeds the fire
    public static partial class CwProbe
    {
        static string CwPSearch { get { var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, "-cwPSearch"); return i >= 0 && i + 1 < a.Length ? a[i + 1] : null; } }
        static IEnumerator RunPSearch()
        {
            string mode = CwPSearch; CrashWatchRestart.ProbeFocus = true; var L = CrashWatchRestart.Lifts; { double w0 = UnityEditor.EditorApplication.timeSinceStartup; while (L.Count < 1 && UnityEditor.EditorApplication.timeSinceStartup - w0 < 600) yield return null; }
            if (L.Count < 1 || T == null || !T.Player) { Say("RESULT cwPSearch: 1 FAILED (the world did not come up)"); Done(1); yield break; }
            var r = CrashWatchRig.I; var cb = Object.FindAnyObjectByType<ColdBody>(); { float t = Time.time; while ((!r.HullNightLaid || CrashWatchPatrol.I == null) && Time.time - t < 60f) yield return null; }
            var pat = CrashWatchPatrol.I; if (!pat || !r.HullNightLaid) { Say("RESULT cwPSearch: 1 FAILED (no patrol or no hull night)"); Done(1); yield break; }
            var fire = r.HullFireAt; float eyeUp = 0.6f; bool Clear(Vector3 a, Vector3 b) { var d = b - a; foreach (var h in Physics.RaycastAll(a, d.normalized, d.magnitude, ~0, QueryTriggerInteraction.Ignore)) { var c = h.collider; if (c.transform.IsChildOf(T.Player.transform) || c.name == "body keep-out" || c.bounds.size.y < 0.5f || (pat.Swarm && c.transform.IsChildOf(pat.Swarm.transform))) continue; return false; } return true; }
            // the most hidden standing place within 9 m of his hull place that has steel over it, and the most open one 12 to 20 m out, away from every fire
            Vector3 hide = r.HullBodyAt, open = default; int hideSees = 99, openSees = -1; int SeenFrom(Vector3 p) { int n = 0; for (int a = 0; a < 36; a++) { var q = fire + Quaternion.Euler(0f, a * 10f, 0f) * Vector3.forward * r.S.searchCircleM; q.y = T.Ground.SurfaceHeight(q.x, q.z) + eyeUp; if (Clear(q, p + Vector3.up * 1.1f)) n++; } return n; }
            bool Free(Vector3 p) => !Physics.CheckCapsule(p + Vector3.up * 0.5f, p + Vector3.up * 1.5f, 0.32f, ~0, QueryTriggerInteraction.Ignore);
            for (float x = -9f; x <= 9f; x += 0.75f) for (float z = -9f; z <= 9f; z += 0.75f)
            {
                var top = r.HullBodyAt + new Vector3(x, 2.2f, z); if (!Physics.Raycast(top, Vector3.down, out var fl, 4f, ~0, QueryTriggerInteraction.Ignore)) continue; var p = fl.point + Vector3.up * 0.05f; if (!Free(p) || !Physics.Raycast(p + Vector3.up * 1.6f, Vector3.up, out var roof, 9f, ~0, QueryTriggerInteraction.Ignore)) continue;
                int n = SeenFrom(p); if (n < hideSees) { hideSees = n; hide = p; }
            }
            for (int a = 0; a < 72; a++) for (float m = 13f; m <= 21f; m += 4f)
            {
                var p = fire + Quaternion.Euler(0f, a * 5f, 0f) * Vector3.forward * m; p.y = T.Ground.SurfaceHeight(p.x, p.z) + 0.05f; if (!Free(p)) continue; bool lit = false; if (W != null) foreach (var g in W.W.Groups) if (g.Kw > 1f && Flat(g.At - p).magnitude < r.S.sightFireNearM + 2f) lit = true; if (lit) continue; int n = SeenFrom(p); if (n > openSees) { openSees = n; open = p; }
            }
            Vector3 at = mode == "steel" ? hide : mode == "break" ? open : r.HullBodyAt; Say($"=== PATROL-SEARCH-1 {mode}, seed {seed}, the switch {(CrashWatchPatrol.SearchOn ? "ON" : "OFF")}: he is held at ({at.x:0.0}, {at.y:0.0}, {at.z:0.0}), {Flat(at - fire).magnitude:0.0} m from the hull fire; the hidden place is seen from {hideSees} of 36 places on their circle, the open one from {openSees}; a bite takes {r.S.patrolBiteHurt:0} ===");
            float t0 = Time.time, lastFeed = -99f, firstAt = -1f, circleAt = -1f, attackAt = -1f, attackAt2 = -1f, seenT = 0f, worst = 0f, line = -99f; int fed = 0, noCause = 0, broke0 = 0, stage = 0, bites0 = -1, shots = 0; string end = "the time ran out"; var stood = new HashSet<int>(); var stopAt = new List<float>(); var wasStand = new bool[GE.Survival.Swarm.SwarmRig.Max]; var was = new bool[GE.Survival.Swarm.SwarmRig.Max]; var peak = new float[GE.Survival.Swarm.SwarmRig.Max]; float stageT = 0f; bool bad = false;
            var still = new Vector3[GE.Survival.Swarm.SwarmRig.Max]; var stillT = new float[GE.Survival.Swarm.SwarmRig.Max]; int stuck = 0; float limit = 460f, eyesAt = -99f; int eyes = 0;
            while (Time.time - t0 < limit)
            {
                if (cb) { cb.Health = 100f; cb.Warmth = 100f; } if (Flat(T.Player.transform.position - at).magnitude > 0.4f) O.Move.Place(at, 0f);
                float kw = 0f; if (W != null) foreach (var g in W.W.Groups) if (Flat(g.At - fire).magnitude < 2f) kw += g.Kw;
                if (W != null && kw < 25f && Time.time - lastFeed > 12f) { lastFeed = Time.time; float len = 0.5f; foreach (var x in WoodFire.Kinds) if (x.kind == "log") len = x.len; var f = fire; f.y = W.RestY(f, f, 0f, null); var p = W.W.Make("log", 0.1f, f, f + Vector3.forward * len); W.W.Pieces.Add(p); W.PlaceAt(p, f + Vector3.up * 0.3f, Quaternion.Euler(0f, fed++ % 2 == 0 ? 90f : 0f, 0f) * Vector3.forward); }
                var sw = pat.Swarm; if (sw && pat.Life && bites0 < 0) bites0 = pat.Life.Bites; bool any = false, hot = false; string say = "";
                if (sw) for (int k = 0; k < sw.Count; k++)
                {
                    if (!sw.IsAlive(k) || sw.FromRaid[k]) { was[k] = wasStand[k] = false; continue; } any = true; var p = sw.Pos[k]; float fl = pat.FillOf(k); if (fl > 0.33f && !pat.Attacks(k)) hot = true; if (fl > 0f) seenT += Time.deltaTime;
                    say += $" m{k} {Flat(p - fire).magnitude:0} m {(pat.Attacks(k) ? "ATTACK" : fl > 0f ? $"notices {fl * 100f:0}%" : pat.Stands(k) ? "stands" : "walks")};";
                    if (pat.Attacks(k) && !was[k]) { bool cl = Clear(p + Vector3.up * eyeUp, at + Vector3.up * 1.1f) || Clear(p + Vector3.up * 0.9f, at + Vector3.up * 1.4f); if (!cl) noCause++; if (attackAt < 0f) attackAt = Time.time - t0; if (stage == 3 && attackAt2 < 0f) attackAt2 = Time.time - t0; Say($"  {O.Clock.Face} t {Time.time - t0:0.0}: machine {k} attacks from {Flat(p - at).magnitude:0.0} m; a clear line to him: {cl}"); }
                    was[k] = pat.Attacks(k); if (pat.Stands(k) && !wasStand[k]) stopAt.Add(Mathf.Atan2(p.x - pat.RingAt.x, p.z - pat.RingAt.z) * Mathf.Rad2Deg); wasStand[k] = pat.Stands(k);
                    if (Flat(p - still[k]).magnitude > 0.8f || pat.Stands(k) || fl > 0f || pat.Attacks(k)) { still[k] = p; stillT[k] = Time.time; } else if (Time.time - stillT[k] > 10f) { stuck++; stillT[k] = Time.time; Say($"  STUCK: machine {k} stays at ({p.x:0.0}, {p.z:0.0}), {Flat(p - fire).magnitude:0} m from the fire, state {pat.HuntNow}"); }
                }
                if (any && firstAt < 0f) firstAt = Time.time - t0; if (pat.HuntNow == "Ring" && circleAt < 0f) circleAt = Time.time - t0;
                // from his own eyes: the nearest machine with a clear line to him, as it comes on, sweeps or notices him
                if (sw && eyes < 6 && Time.time - eyesAt > 6f) { int nk = -1; float nd = 26f; for (int k = 0; k < sw.Count; k++) if (sw.IsAlive(k) && !sw.FromRaid[k]) { float q = Flat(sw.Pos[k] - at).magnitude; if (q > 2f && q < nd && Clear(sw.Pos[k] + Vector3.up * eyeUp, at + Vector3.up * 1.6f)) { nd = q; nk = k; } } if (nk >= 0) { eyes++; eyesAt = Time.time; Shot($"psearch_{mode}_s{seed}_eyes{eyes}", at + Vector3.up * 1.6f, sw.Pos[nk] + Vector3.up * 0.8f, $"FORCED: his eyes, machine {nd:0} m off, noticing {pat.FillOf(nk) * 100f:0} %"); } }
                if (circleAt >= 0f && shots < 3 && Time.time - t0 > circleAt + 4f + shots * 9f) { shots++; var m = fire + Quaternion.Euler(0f, 140f * shots, 0f) * Vector3.forward * 26f; m.y = T.Ground.SurfaceHeight(m.x, m.z) + 5f; Shot($"psearch_{mode}_s{seed}_{shots}", m, fire + Vector3.up, "FORCED camera: the circle, from 26 m"); }
                if (Time.time - line > 15f) { line = Time.time; Say($"  {O.Clock.Face} t {Time.time - t0:0}: {pat.HuntNow}; fire {kw:0} kW; bites {(pat.Life ? pat.Life.Bites - Mathf.Max(0, bites0) : 0)};{say}"); }
                if (mode == "break")
                {
                    if (stage == 0 && hot) { stage = 1; stageT = Time.time; broke0 = pat.SearchBroken; at = hide; O.Move.Place(at, 0f); Say($"  t {Time.time - t0:0.0}: a machine is a third of the way: he is put behind steel (FORCED)"); if (attackAt >= 0f) bad = true; }
                    else if (stage == 1 && Time.time - stageT > 6f) { stage = 2; Say($"  t {Time.time - t0:0.0}: 6 s later: {pat.SearchBroken - broke0} drained, attacks {pat.SearchFound}"); if (attackAt >= 0f) bad = true; }
                    else if (stage == 2) { stage = 3; at = open; O.Move.Place(at, 0f); }
                    else if (stage == 3 && attackAt2 >= 0f && Time.time - t0 > attackAt2 + 3f) { end = "found the second time"; break; }
                }
                else if (mode == "fire" && attackAt >= 0f && Time.time - t0 > attackAt + 20f) { end = "found"; break; }
                if (circleAt >= 0f && pat.SearchEnds > 0 && !any) { end = "they left and are gone"; break; }
                worst = Mathf.Max(worst, Time.deltaTime); yield return null;
            }
            stopAt.Sort(); float gap = 360f; if (stopAt.Count > 1) { gap = 0f; for (int i = 0; i < stopAt.Count; i++) gap = Mathf.Max(gap, i + 1 < stopAt.Count ? stopAt[i + 1] - stopAt[i] : stopAt[0] + 360f - stopAt[i]); }
            int bites = pat.Life ? pat.Life.Bites - Mathf.Max(0, bites0) : 0; Say($"  END ({end}) after {Time.time - t0:0} s: seen first at {firstAt:0} s, circled from {circleAt:0} s, {pat.SearchStops} stops ({pat.SearchMouth} at the hull's mouth), the widest arc without a stop {gap:0} deg, {pat.SearchSkips} places passed over; found {pat.SearchFound}, drained {pat.SearchBroken}, lost {pat.SearchLost}, searches ended {pat.SearchEnds} (the last {pat.SearchLastS:0} s); noticing time in all {seenT:0.0} s; bites {bites}; stuck {stuck}; the first attack {attackAt:0} s, {pat.SeenBeforeS:0.00} s after its first look; worst frame {worst * 1000f:0} ms");
            int f2 = 0; void G(bool ok, string w) { if (!ok) f2++; Say($"  {(ok ? "PASS" : "FAIL")}: {w}"); }
            G(CrashWatchPatrol.SearchOn, "the switch is on"); G(circleAt >= 0f, "they come and circle the wreck"); G(stuck == 0, "none stands stuck on its way"); G(noCause == 0, "no attack begins without a clear line to him");
            if (mode == "fire") { G(attackAt >= 0f, "by the fire they find him and attack"); G(attackAt < 0f || pat.SeenBeforeS >= r.S.noticeLitS * 0.9f, "he was in sight for the noticing time first"); }
            if (mode == "steel") { G(pat.SearchStops >= 6, "they stop and look, 6 times or more"); G(attackAt >= 0f || pat.SearchEnds > 0, "with nothing found they leave"); Say($"  READING under steel: {(attackAt < 0f ? "never found" : $"FOUND at {attackAt:0} s")}, {bites} bites"); }
            if (mode == "break") { G(stage >= 2 && !bad, "out of the line before the noticing is full: no attack"); G(stage >= 2 && pat.SearchBroken > 0, "the noticing drained"); G(attackAt2 >= 0f, "in the open and staying there: they attack"); }
            Say($"RESULT cwPSearch {mode} seed {seed}: {(f2 == 0 ? "PASS" : f2 + " FAILED")}"); CrashWatchRestart.ProbeFocus = false; Done(f2 == 0 ? 0 : 1);
        }
    }
}
