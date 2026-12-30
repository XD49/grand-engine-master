using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using GE.Survival.FireScene;
using GE.Survival.Loop.GunPlay;
using UnityEditor;
using UnityEngine;
using Interest = GE.Survival.CrashWatch.CrashWatchPatrol.Interest;

namespace GE.Survival.CrashWatch.EditorTools
{
    // SIGNALS-1: -cwSignals beside any other run (such as -cw38 -cwPSearch steel), with signals.list on by -mySwitches. It asks two things while that run goes on:
    //   fires  what the patrol holds for burning, against its rule before the list, asked of the wood itself in the same frame. A fire lit or dying may differ
    //          for as long as both beats last (the patrol's look and the list's writing); only what differs longer is counted
    //   shots  FORCED: the rifle in his hand and four shots: before machines are out, with them out, with the list turned off during play, and on again; then off once more. Each is
    //          taken once; turning the switch is never a shot
    public static partial class CwProbe
    {
        const BindingFlags HidSg = BindingFlags.NonPublic | BindingFlags.Instance;
        static readonly FieldInfo burningF = typeof(CrashWatchPatrol).GetField("burning", HidSg), burnTF = typeof(CrashWatchPatrol).GetField("burnT", HidSg), shotsWasF = typeof(CrashWatchPatrol).GetField("shotsWas", HidSg), pointsF = typeof(CrashWatchPatrol).GetField("points", HidSg), ringKindF = typeof(CrashWatchPatrol).GetField("ringKind", HidSg), ringTF = typeof(CrashWatchPatrol).GetField("ringT", HidSg), squadTF = typeof(CrashWatchPatrol).GetField("squadT", HidSg);
        static readonly List<(Vector3 at, float since, bool said)> differs = new List<(Vector3, float, bool)>();
        static int askedSg, firesSg, mostSg, longSg, raisedSg, shotsSg, wrongSg; static float shotUntilSg, saidSg, worstSg; static bool doneSg; static IEnumerator scriptSg; static float waitSg;

        static void SignalsWatch()
        {
            if (HasArg("-cwAnyFire")) AnyFireWatch(); if (!HasArg("-cwSignals")) return;
            differs.Clear(); askedSg = firesSg = mostSg = longSg = raisedSg = shotsSg = wrongSg = 0; shotUntilSg = saidSg = worstSg = waitSg = 0f; doneSg = false; scriptSg = ShotsSg();
            if (burningF == null || burnTF == null || shotsWasF == null || pointsF == null || ringKindF == null || ringTF == null || squadTF == null || curF == null || squadF == null) { Say("SIGNALS FAIL: a field of the patrol has another name now"); return; }
            EditorApplication.update += TickSg; EditorApplication.quitting += () => SumSg("RESULT SIGNALS");
        }

        static void SumSg(string head) => Say($"{head}: {(longSg == 0 && wrongSg == 0 && doneSg && askedSg > 0 && mostSg > 0 ? "PASS" : "FAIL")}; fires: asked {askedSg} times, up to {mostSg} fires at once, {longSg} differed longer than both beats (the longest {worstSg:0.0} s); shots: {shotsSg} fired, {wrongSg} wrong, the four {(doneSg ? "all done" : "NOT all done")}");

        static void TickSg()
        {
            var pat = CrashWatchPatrol.I; if (!EditorApplication.isPlaying || !pat || !W || W.W == null || CrashWatchRig.I == null) return;
            foreach (var x in (List<(Interest kind, Vector3 at, float until, bool said)>)pointsF.GetValue(pat)) if (x.kind == CrashWatchPatrol.Shot && x.until > shotUntilSg + 0.001f) { shotUntilSg = x.until; raisedSg++; }
            if (Time.time >= waitSg && !doneSg) { try { if (!scriptSg.MoveNext()) doneSg = true; else waitSg = Time.time + (scriptSg.Current is float s ? s : 0f); } catch (System.Exception e) { wrongSg++; doneSg = true; Say("SIGNALS FAIL: EXCEPTION " + e); } }
            FiresSg(pat); if (Time.time - saidSg > 60f) { saidSg = Time.time; SumSg("SIGNALS so far"); }
        }

        // the patrol's rule as it stood before the list: more than half a kW within 2 m of a crash fire; with crash.patrol_search on, any other fire that is in no hand
        static void FiresSg(CrashWatchPatrol pat)
        {
            float now = Time.time; if (!FireSignals.Listed || now - (float)burnTF.GetValue(pat) > 1.5f) { differs.Clear(); return; }
            var groups = W.W.Groups; var want = new List<Vector3>(); bool In(List<Vector3> l, Vector3 p) { foreach (var q in l) if (Flat(q - p).magnitude < 2f) return true; return false; }
            foreach (var p in CrashWatchRig.I.Places) if (p.Kind == PlaceKind.CrashFire || p.Kind == PlaceKind.HullFire) { float kw = 0f; foreach (var g in groups) if (Flat(g.At - p.At).magnitude < 2f) kw += g.Kw; if (kw > 0.5f) want.Add(p.At); }
            if (CrashWatchPatrol.SearchOn) foreach (var g in groups) if (!g.Held && g.Kw > 0.5f && !In(want, g.At)) want.Add(g.At);
            var has = (List<Vector3>)burningF.GetValue(pat); askedSg++; mostSg = Mathf.Max(mostSg, want.Count); float beats = 1f + FireSignals.FiresEveryS + 0.5f;
            var off = new List<Vector3>(); foreach (var p in want) if (!In(has, p)) off.Add(p); foreach (var p in has) if (!In(want, p)) off.Add(p);
            differs.RemoveAll(d => !In(off, d.at));
            foreach (var p in off)
            {
                int i = differs.FindIndex(d => Flat(d.at - p).magnitude < 2f); if (i < 0) { differs.Add((p, now, false)); continue; }
                var x = differs[i]; float t = now - x.since; worstSg = Mathf.Max(worstSg, t); if (t <= beats || x.said) continue;
                longSg++; differs[i] = (x.at, x.since, true); Say($"SIGNALS FAIL: a fire at ({p.x:0.0}, {p.z:0.0}) differs for {t:0.0} s: by the wood {(In(want, p) ? "burning" : "not")}, by the patrol {(In(has, p) ? "burning" : "not")}");
            }
        }

        static bool OutSg(CrashWatchPatrol pat) { var sw = pat.Swarm; if (sw) for (int k = 0; k < sw.Count; k++) if (sw.IsAlive(k) && !sw.FromRaid[k]) return true; return false; }
        static void CheckSg(bool ok, string w) { if (!ok) wrongSg++; Say($"  SIGNALS {(ok ? "PASS" : "FAIL")}: {w}"); }
        static IEnumerator ShotsSg()
        {
            while (!CrashWatchRig.I.HullNightLaid || !FireSignals.Listed && Time.time < 60f) yield return 0.5f; yield return 5f;
            var pat = CrashWatchPatrol.I; CheckSg(FireSignals.Listed, "signals.list is on (by -mySwitches)");
            // the gun's script is on him from the start, off and with empty hands: the rifle lies at the hull. Having it is what turns it on
            float tg = Time.time; while ((!pat.Gun || !pat.Gun.Ready || !pat.Armed) && Time.time - tg < 30f) yield return 0.5f; var gun = pat.Gun;
            if (gun && !pat.HasRifle) { typeof(CrashWatchPatrol).GetProperty("HasRifle").SetValue(pat, true); yield return 1f; }
            if (!gun || !pat.HasRifle) { CheckSg(false, "FORCED: he has the rifle"); yield break; }
            Say("  SIGNALS FORCED: the rifle is in his hand, his shots are the check's");
            string[] what = { "the list on, no machine out", "the list on, machines out", "the list turned off during play", "the list turned on again", "the list turned off a second time, when the gun has counted one shot more than the list" };
            for (int i = 0; i < 5; i++)
            {
                if (i == 1) { while (!OutSg(pat)) yield return 0.5f; yield return 3f; }
                if (i >= 2)
                {
                    // the shot before this is a real one and they may set off for it only seconds later: wait for that, so it is not taken for a shot the turning made.
                    // Once they walk to it a second shot from the same place stays in the list of places, and is counted there
                    for (int k = 0; k < 30 && WaitsSg(pat); k++) yield return 0.5f;
                    bool waits = WaitsSg(pat); int r0 = raisedSg; float at0 = Time.time; ringFromSg = KindSg(pat); ListSg(i == 3); yield return 3f; bool set = !waits && SetOffSg(pat, at0);
                    CheckSg(FireSignals.Listed == (i == 3) && raisedSg == r0 && !set, $"{what[i]}: turning it is not heard as a shot ({raisedSg - r0} raised, {(set ? "they set off for one" : "none set off for one")}{(waits ? "; the shot before still waits in the list" : "")})");
                    if (i == 4) { ListSg(true); yield break; }
                }
                int s0 = gun.Shots, was = (int)shotsWasF.GetValue(pat), up = raisedSg; bool outNow = OutSg(pat); float t = Time.time; gun.GateFill(); for (int k = 0; k < 40 && !gun.isActiveAndEnabled; k++) yield return 0.5f; // his hands may be busy with wood for a while
                yield return 0.5f;
                for (int k = 0; k < 20 && gun.Shots == s0; k++) { LoopGun.GateTrigger = true; yield return 0.1f; } LoopGun.GateTrigger = false; yield return 1f;
                int fired = gun.Shots - s0, took = (int)shotsWasF.GetValue(pat) - was, raised = raisedSg - up; shotsSg += fired; bool ring = RingShotSg(pat, t);
                bool asleep = !CrashWatchPatrol.SearchOn && !outNow && was < 0 && took == 0; /* the old patrol counts no shot before its first machines are made, list or no list */
                CheckSg(fired > 0 && (took == fired || asleep) && (!outNow || raised == fired || ring), $"{what[i]}: {fired} fired, the patrol took {took}, raised as a place to search {raised}{(ring ? ", and they walk to it" : "")}; machines {(outNow ? "out" : "not out")}{(asleep ? ", the old patrol does not count yet" : "")}{(fired > 0 ? "" : $"; the gun's script {(gun.isActiveAndEnabled ? "on" : "off")}, {gun.InMag} rounds, reloading {gun.Reloading}")}");
                yield return 3f;
            }
        }
        // a shot raised and not yet walked to
        // what they walk to now: the new patrol keeps it in its ring, the old one (crash.patrol_search off) in its squad's job
        static object KindSg(CrashWatchPatrol pat) => CrashWatchPatrol.SearchOn ? ringKindF.GetValue(pat) : squadF.GetValue(pat).ToString() != "Route" ? curF.GetValue(pat) : null;
        static bool WaitsSg(CrashWatchPatrol pat) { if (KindSg(pat) == (object)CrashWatchPatrol.Shot) return false; foreach (var x in (List<(Interest kind, Vector3 at, float until, bool said)>)pointsF.GetValue(pat)) if (x.kind == CrashWatchPatrol.Shot && x.until > Time.time) return true; return false; }
        static bool SetOffSg(CrashWatchPatrol pat, float after) => RingShotSg(pat, after) && ringFromSg != (object)CrashWatchPatrol.Shot;
        static object ringFromSg;
        static bool RingShotSg(CrashWatchPatrol pat, float after) => KindSg(pat) == (object)CrashWatchPatrol.Shot && (float)(CrashWatchPatrol.SearchOn ? ringTF : squadTF).GetValue(pat) >= after;
        // the switch itself: its assembly is not one of this gate's, so by name
        static void ListSg(bool on) { foreach (var a in System.AppDomain.CurrentDomain.GetAssemblies()) { var t = a.GetType("GE.Survival.Signals.Signals"); if (t != null) t.GetField("On").SetValue(null, on); } }
    }
}
