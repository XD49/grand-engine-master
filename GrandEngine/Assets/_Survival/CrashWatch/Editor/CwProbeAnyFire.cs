using System.Collections.Generic;
using System.Reflection;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using UnityEditor;
using UnityEngine;
using Interest = GE.Survival.CrashWatch.CrashWatchPatrol.Interest;

namespace GE.Survival.CrashWatch.EditorTools
{
    // SIGNALS-1: -cwAnyFire beside a run with the old patrol out (-cw38 -cwFireNight -cwAtHull -cwOwnJob), signals.any_fire as -mySwitches says. FORCED, two things: a fire of three logs is held burning
    // at the point of their route farthest from the crash; and every fire of the crash is held out. They look for a fire at every second point of the route and go to the NEAREST, and while the crash
    // burns one of its nine fires is always nearer (three runs, 30 Dec). Asked: with the switch on they visit the laid fire, with it off never, though they looked as often; and beside it
    // he is seen from no farther than far from any fire, on or off
    public static partial class CwProbe
    {
        static readonly FieldInfo beatF = typeof(CrashWatchPatrol).GetField("beat", HidSg), curF = typeof(CrashWatchPatrol).GetField("cur", HidSg), watchFireF = typeof(CrashWatchPatrol).GetField("watchFire", HidSg), squadF = typeof(CrashWatchPatrol).GetField("squad", HidSg), beatAtF = typeof(CrashWatchPatrol).GetField("beatAt", HidSg);
        static readonly List<WoodPiece> logsAf = new List<WoodPiece>(); static readonly List<WoodSeg[]> fullAf = new List<WoodSeg[]>();
        static readonly List<Vector3> firesAf = new List<Vector3>(); static bool laidAf, inAf; static float nextAf, kwSumAf, kwLowAf, nearestAf, layT; static int looksAf, beatWasAf, raisedAf, kwNAf, visitsAf, crashVisitsAf, sightAskedAf, sightOffAf; static Vector3 lastWatchAf; static bool wasOnAf;

        static void AnyFireWatch()
        {
            logsAf.Clear(); fullAf.Clear(); firesAf.Clear(); laidAf = inAf = wasOnAf = false; nextAf = kwSumAf = layT = 0f; kwLowAf = nearestAf = 1e9f; beatWasAf = -1; looksAf = raisedAf = kwNAf = visitsAf = crashVisitsAf = sightAskedAf = sightOffAf = 0;
            if (beatF == null || curF == null || watchFireF == null || squadF == null || beatAtF == null || pointsF == null || burningF == null) { Say("ANYFIRE FAIL: a field of the patrol has another name now"); return; }
            EditorApplication.update += TickAf; EditorApplication.quitting += SumAf;
        }
        static void SumAf()
        {
            bool on = FireSignals.AnyFire, fire = kwNAf > 0 && kwLowAf > 0.5f, near = nearestAf < 60f, ok = laidAf && fire && near && sightAskedAf > 0 && sightOffAf == 0 && looksAf >= 4 && (on ? visitsAf > 0 && raisedAf > 0 : visitsAf == 0 && raisedAf == 0);
            Say($"RESULT ANYFIRE: {(ok ? "PASS" : "FAIL")}; signals.any_fire {(on ? "ON" : "OFF")}, signals.list {(FireSignals.Listed ? "ON" : "OFF")}, the old patrol {(CrashWatchPatrol.SearchOn ? "NO: crash.patrol_search is on" : "yes")}; laid {firesAf.Count}, the heat of the weakest {(kwNAf > 0 ? kwSumAf / kwNAf : 0f):0.0} kW on the mean, {(kwNAf > 0 ? kwLowAf : 0f):0.0} at the least; machines came to one within {nearestAf:0.0} m; route points passed {looksAf}; the fire was among the places to visit {raisedAf} of {kwNAf} times asked; visits to it {visitsAf}, to a fire of the crash {crashVisitsAf}; his sight distance beside them asked {sightAskedAf} times, {sightOffAf} not the same as far from any fire");
        }
        static void TickAf()
        {
            var pat = CrashWatchPatrol.I; if (!EditorApplication.isPlaying || !pat || !W || W.W == null || T == null || Time.time < nextAf) return; nextAf = Time.time + 0.25f;
            var known = (List<Vector3>)burningF.GetValue(pat);
            if (!laidAf)
            {
                var beat = (List<Vector3>)beatF.GetValue(pat); if (beat.Count < 2 || known.Count == 0) return; float len = 0.45f; foreach (var k in WoodFire.Kinds) if (k.kind == "log") len = k.len; string said = "";
                var at = beat[0]; var mid = CrashWatchRig.I.SiteAt; foreach (var b in beat) if (Flat(b - mid).magnitude > Flat(at - mid).magnitude) at = b; at.y = T.Gen.Height(at.x, at.z); float d = 1e9f; foreach (var f in known) d = Mathf.Min(d, Flat(f - at).magnitude);
                for (int i = 0; i < 3; i++) { var a = at + new Vector3(-len * 0.5f, 0.1f, (i - 1) * 0.13f); a.y = W.RestY(a, a, 0f, null) + 0.06f; var p = W.W.Make("log", 0.1f, a, a + Vector3.right * len); W.W.Pieces.Add(p); logsAf.Add(p); fullAf.Add((WoodSeg[])p.S.Clone()); }
                firesAf.Add(at); said = $" ({at.x:0.0}, {at.z:0.0}), {Flat(at - mid).magnitude:0} m from the crash's middle and {d:0} m from the nearest fire they know; the crash's {known.Count} fires are held out from now";
                laidAf = true; layT = Time.time; HoldAf(); Say($"  ANYFIRE FORCED: three logs held burning at a point of their route:{said}"); return;
            }
            HoldAf(); if (Time.time - layT < 5f || firesAf.Count == 0) return;
            float kw = 1e9f; foreach (var f in firesAf) { float q = 0f; foreach (var g in W.W.Groups) if (Flat(g.At - f).magnitude < 2f) q += g.Kw; kw = Mathf.Min(kw, q); } kwSumAf += kw; kwNAf++; kwLowAf = Mathf.Min(kwLowAf, kw);
            var sw = pat.Swarm; if (sw) for (int k = 0; k < sw.Count; k++) if (sw.IsAlive(k) && !sw.FromRaid[k]) foreach (var f in firesAf) nearestAf = Mathf.Min(nearestAf, Flat(sw.Pos[k] - f).magnitude);
            int bt = (int)beatAtF.GetValue(pat); if (sw && pat.PatrolAlive > 0 && beatWasAf >= 0 && bt != beatWasAf) looksAf++; beatWasAf = bt;
            foreach (var x in (List<(Interest kind, Vector3 at, float until, bool said)>)pointsF.GetValue(pat)) if (x.kind == CrashWatchPatrol.Fire && x.until > Time.time && firesAf.Exists(f => Flat(x.at - f).magnitude < 2f)) { raisedAf++; break; }
            // a visit: the group walks up to a fire (its job is the fire's), counted once each time it sets off
            bool onFire = ReferenceEquals(curF.GetValue(pat), CrashWatchPatrol.Fire) && squadF.GetValue(pat).ToString() != "Route" && sw && pat.PatrolAlive > 0; var wf = (Vector3)watchFireF.GetValue(pat);
            if (onFire && (!wasOnAf || Flat(wf - lastWatchAf).magnitude > 1f)) { bool mine = firesAf.Exists(f => Flat(wf - f).magnitude < 2f); if (mine) visitsAf++; else crashVisitsAf++; if (visitsAf + crashVisitsAf <= 12) Say($"  ANYFIRE {O.Clock.Face}: they walk up to {(mine ? "the forced fire" : "a fire of the crash")} at ({wf.x:0.0}, {wf.z:0.0})"); }
            wasOnAf = onFire; lastWatchAf = wf;
            float litM = Resources.Load<CrashWatchSettings>("CrashWatch/CrashWatchSettings").sightFireNearM + 2f; foreach (var f in firesAf) { bool knownNear = false; foreach (var q in known) if (Flat(q - f).magnitude < litM && !firesAf.Exists(l => Flat(l - q).magnitude < 2f)) knownNear = true; if (knownNear) continue; /* there a fire of the crash lights him, switch or no switch. A laid fire among the known ones is the fault asked for: never left out */ float by = pat.OwnSightM(f + Vector3.right), far = pat.OwnSightM(f + Vector3.right * 5000f); sightAskedAf++; if (Mathf.Abs(by - far) <= 0.01f) continue; sightOffAf++; if (sightOffAf == 1) Say($"  ANYFIRE FAIL: beside the fire he is seen from {by:0} m, far from any from {far:0} m"); }
        }
        static void HoldAf()
        {
            foreach (var p in W.W.Pieces) { if (logsAf.Contains(p)) continue; var m = (p.A + p.B) * 0.5f; bool crash = false; foreach (var q in CrashWatchRig.I.Places) if ((q.Kind == PlaceKind.CrashFire || q.Kind == PlaceKind.HullFire) && Flat(q.At - m).magnitude < 3f) { crash = true; break; } if (!crash) continue; for (int i = 0; i < p.S.Length; i++) { var s = p.S[i]; if (s.S == SegState.Cold || s.S == SegState.Ash) continue; s.S = SegState.Cold; s.Heat = 0f; p.S[i] = s; } }
            for (int n = 0; n < logsAf.Count; n++) { var p = logsAf[n]; for (int i = 0; i < p.S.Length; i++) { var s = p.S[i]; s.S = SegState.Burning; s.Heat = 1f; s.Charred = true; s.Kg = fullAf[n][i].Kg; p.S[i] = s; } }
        }
    }
}
