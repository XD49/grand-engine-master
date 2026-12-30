using System.Collections.Generic;
using System.Reflection;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using UnityEditor;
using UnityEngine;
using Interest = GE.Survival.CrashWatch.CrashWatchPatrol.Interest;

namespace GE.Survival.CrashWatch.EditorTools
{
    // SIGNALS-1: -cwAnyFire beside a run with the old patrol out (-cw38 -cwFireNight -cwAtHull -cwOwnJob), signals.any_fire as -mySwitches says. FORCED: a fire of three logs, held burning,
    // at the point of their route that lies farthest from every fire they know. Asked: with the switch on they visit it, with it off never; and beside it he is seen
    // from no farther than far from any fire, on or off
    public static partial class CwProbe
    {
        static readonly FieldInfo beatF = typeof(CrashWatchPatrol).GetField("beat", HidSg), curF = typeof(CrashWatchPatrol).GetField("cur", HidSg), watchFireF = typeof(CrashWatchPatrol).GetField("watchFire", HidSg), squadF = typeof(CrashWatchPatrol).GetField("squad", HidSg);
        static readonly List<WoodPiece> logsAf = new List<WoodPiece>(); static readonly List<WoodSeg[]> fullAf = new List<WoodSeg[]>();
        static Vector3 fireAf; static bool laidAf, inAf; static float nextAf, kwSumAf, kwLowAf, nearestAf, layT; static int kwNAf, visitsAf, crashVisitsAf, sightAskedAf, sightOffAf; static Vector3 lastWatchAf; static bool wasOnAf;

        static void AnyFireWatch()
        {
            logsAf.Clear(); fullAf.Clear(); laidAf = inAf = wasOnAf = false; nextAf = kwSumAf = layT = 0f; kwLowAf = nearestAf = 1e9f; kwNAf = visitsAf = crashVisitsAf = sightAskedAf = sightOffAf = 0;
            if (beatF == null || curF == null || watchFireF == null || squadF == null || burningF == null) { Say("ANYFIRE FAIL: a field of the patrol has another name now"); return; }
            EditorApplication.update += TickAf; EditorApplication.quitting += SumAf;
        }
        static void SumAf()
        {
            bool on = FireSignals.AnyFire, fire = kwNAf > 0 && kwLowAf > 0.5f, near = nearestAf < 60f, ok = laidAf && fire && near && sightAskedAf > 0 && sightOffAf == 0 && (on ? visitsAf > 0 : visitsAf == 0 && crashVisitsAf > 0);
            Say($"RESULT ANYFIRE: {(ok ? "PASS" : "FAIL")}; signals.any_fire {(on ? "ON" : "OFF")}, signals.list {(FireSignals.Listed ? "ON" : "OFF")}, the old patrol {(CrashWatchPatrol.SearchOn ? "NO: crash.patrol_search is on" : "yes")}; laid {laidAf}, its heat {(kwNAf > 0 ? kwSumAf / kwNAf : 0f):0.0} kW on the mean, {(kwNAf > 0 ? kwLowAf : 0f):0.0} at the least; machines came within {nearestAf:0.0} m; visits to it {visitsAf}, to the crash's fires {crashVisitsAf}; his sight distance beside it asked {sightAskedAf} times, {sightOffAf} not the same as far from any fire");
        }
        static void TickAf()
        {
            var pat = CrashWatchPatrol.I; if (!EditorApplication.isPlaying || !pat || !W || W.W == null || T == null || Time.time < nextAf) return; nextAf = Time.time + 0.25f;
            var known = (List<Vector3>)burningF.GetValue(pat);
            if (!laidAf)
            {
                var beat = (List<Vector3>)beatF.GetValue(pat); if (beat.Count < 2 || known.Count == 0) return; float best = -1f; var at = Vector3.zero;
                foreach (var b in beat) { float d = 1e9f; foreach (var f in known) d = Mathf.Min(d, Flat(f - b).magnitude); foreach (var g in W.W.Groups) d = Mathf.Min(d, Flat(g.At - b).magnitude); if (d > best) { best = d; at = b; } }
                float len = 0.45f; foreach (var k in WoodFire.Kinds) if (k.kind == "log") len = k.len; at.y = T.Gen.Height(at.x, at.z);
                for (int i = 0; i < 3; i++) { var a = at + new Vector3(-len * 0.5f, 0.1f, (i - 1) * 0.13f); a.y = W.RestY(a, a, 0f, null) + 0.06f; var p = W.W.Make("log", 0.1f, a, a + Vector3.right * len); W.W.Pieces.Add(p); logsAf.Add(p); fullAf.Add((WoodSeg[])p.S.Clone()); }
                fireAf = at; laidAf = true; layT = Time.time; HoldAf(); Say($"  ANYFIRE FORCED: three logs held burning at ({at.x:0.0}, {at.z:0.0}), a point of their route, {best:0} m from the nearest other fire"); return;
            }
            HoldAf(); if (Time.time - layT < 5f) return;
            float kw = 0f; foreach (var g in W.W.Groups) if (Flat(g.At - fireAf).magnitude < 2f) kw += g.Kw; kwSumAf += kw; kwNAf++; kwLowAf = Mathf.Min(kwLowAf, kw);
            var sw = pat.Swarm; if (sw) for (int k = 0; k < sw.Count; k++) if (sw.IsAlive(k) && !sw.FromRaid[k]) nearestAf = Mathf.Min(nearestAf, Flat(sw.Pos[k] - fireAf).magnitude);
            // a visit: the group walks up to a fire (its job is the fire's), counted once each time it sets off
            bool onFire = ReferenceEquals(curF.GetValue(pat), CrashWatchPatrol.Fire) && squadF.GetValue(pat).ToString() != "Route" && sw && pat.PatrolAlive > 0; var wf = (Vector3)watchFireF.GetValue(pat);
            if (onFire && (!wasOnAf || Flat(wf - lastWatchAf).magnitude > 1f)) { bool mine = Flat(wf - fireAf).magnitude < 2f; if (mine) visitsAf++; else crashVisitsAf++; if (visitsAf + crashVisitsAf <= 12) Say($"  ANYFIRE {O.Clock.Face}: they walk up to {(mine ? "the forced fire" : "a fire of the crash")} at ({wf.x:0.0}, {wf.z:0.0})"); }
            wasOnAf = onFire; lastWatchAf = wf;
            float by = pat.OwnSightM(fireAf + Vector3.right), far = pat.OwnSightM(fireAf + Vector3.right * 5000f); sightAskedAf++; if (Mathf.Abs(by - far) > 0.01f) { sightOffAf++; if (sightOffAf == 1) Say($"  ANYFIRE FAIL: beside the fire he is seen from {by:0} m, far from any from {far:0} m"); }
        }
        static void HoldAf() { for (int n = 0; n < logsAf.Count; n++) { var p = logsAf[n]; for (int i = 0; i < p.S.Length; i++) { var s = p.S[i]; s.S = SegState.Burning; s.Heat = 1f; s.Charred = true; s.Kg = fullAf[n][i].Kg; p.S[i] = s; } } }
    }
}
