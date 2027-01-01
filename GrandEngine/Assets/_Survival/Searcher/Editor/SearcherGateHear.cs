using System.Collections;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.CrashWatch;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.Loop.GunPlay;
using GE.Survival.Swarm;
using GE.Survival.WatchGaze;
using UnityEngine;

namespace GE.Survival.Searcher.EditorTools
{
    // -seaHear (with watch.searcher_hears,1): heavy shooting calls it to the place of the sound. The rifle is the real one with the trigger held.
    public static partial class SearcherGate
    {
        static SearcherEars E => sr.Ears; static LoopGun Gun => CrashWatchPatrol.I.Gun; static float Off => Flat(sr.Pool - Him.position).magnitude; static float Loudest => E.Places.Count == 0 ? 0f : E.Places.Max(n => n.Loud);

        // he stands in the live forest, far from its light, nothing of the last part is left
        static IEnumerator Fresh(string what, float m = 120f)
        {
            if (g.Found) { g.LetGo(); Say("  FORCED: let go"); } if (SwarmRig.I) SwarmRig.I.Clear();
            var p = ForestSpot(sr.Pool, m); yield return Stand(p); float u = Time.time + 240f;
            while (Time.time < u && (sr.Called.HasValue || E.Places.Count > 0 || g.Found)) { if (g.Found) g.LetGo(); Keep(); yield return null; }
            if (Off < 70f || g.Found) { if (g.Found) g.LetGo(); p = ForestSpot(sr.Pool, m); yield return Stand(p); }
            Say($"== {what}: FORCED: he is put into the live forest, {Off:0} m from its light; gaze {g.State}, noise {Loudest:0.0}, called {sr.Called.HasValue}");
        }
        // he is put there and held for 4 s, until the ground there is loaded: a far jump let him fall through the old height (hear3: 22 m, dead, woken at the camp)
        static IEnumerator Stand(Vector3 p) { float yaw = YawTo(sr.transform.position, p), u = Time.time + 4f; while (Time.time < u) { Keep(); Put(p, yaw); yield return null; } yield return Wait(1f); Check(!body.Dying && Flat(Him.position - p).magnitude < 2f, $"he stands where he was put ({Flat(Him.position - p).magnitude:0.0} m off)"); }
        // n rounds with the trigger held; the magazine is filled when it is empty (said)
        static IEnumerator Fire(int n)
        {
            int s0 = Gun.Shots, calls = E == null ? 0 : E.Calls, at = -1, fills = 0; float t0 = Time.time; Gun.GateFill(); LoopGun.GateHold = true;
            while (Gun.Shots - s0 < n && Time.time - t0 < 60f) { Keep(); if (Gun.InMag == 0) { Gun.GateFill(); fills++; } yield return null; if (at < 0 && E != null && E.Calls > calls) at = Gun.Shots - s0; }
            LoopGun.GateHold = false; yield return null; yield return null; if (at < 0 && E != null && E.Calls > calls) at = Gun.Shots - s0; Say($"  {Gun.Shots - s0} rounds in {Time.time - t0:0.0} s{(fills > 0 ? $", FORCED: {fills} magazines filled" : "")}; {(at < 0 ? "no call" : $"called at round {at}")}; noise {(E == null ? 0f : Loudest):0.0}");
            Check(Gun.Shots - s0 >= n, $"the rifle fired {n} rounds");
        }
        static IEnumerator RunOff(float m, Vector3 d)
        {
            var at = Flat(Him.position); var a = at; while (Flat(at - a).magnitude < m && !g.Found) { Keep(); at += d * runMs * Time.deltaTime; Put(at, YawTo(Vector3.zero, d)); yield return null; }
            Say($"  FORCED: moved {Flat(at - a).magnitude:0} m at {runMs:0.00} m/s, his run in this snow");
        }
        // it is called: how it comes, what he hears, whether it finds him. Ends when it goes back to its rounds or has found him
        static float cameS, nearM; static bool got;
        static IEnumerator Watch(Vector3 place, IEnumerator his)
        {
            float t0 = Time.time, say = -9f; cameS = -1f; nearM = 1e9f; got = false; float far = 0f; int goals = 0; var last = sr.Pool;
            while (Time.time - t0 < 420f)
            {
                Keep(); if (his != null && !his.MoveNext()) his = null; nearM = Mathf.Min(nearM, Off);
                if (Time.time - say > 15f) { say = Time.time; Say($"    {Time.time - t0,4:0} s: {Flat(sr.transform.position - Him.position).magnitude,4:0} m from him, sound {Ear():0.00}; its light {Flat(sr.Pool - place).magnitude:0} m from the place, {Off:0} m from him; {(sr.ThereT < 0f ? "on its way" : "searching")}"); }
                if (cameS < 0f && sr.ThereT >= 0f) { cameS = Time.time - t0; Say($"  at the place after {cameS:0} s"); } if (cameS >= 0f && sr.Called.HasValue) far = Mathf.Max(far, Flat(sr.Pool - place).magnitude);
                if (g.Found) { got = true; break; } if (!sr.Called.HasValue) break; yield return null;
            }
            Say($"  after {Time.time - t0:0} s: {(got ? "it found him" : "back to its rounds")}; its light was at most {far:0} m from the place while it searched, and never nearer to him than {nearM:0} m");
        }

        static IEnumerator Hear()
        {
            NoFalls(); var pat = CrashWatchPatrol.I; yield return Until(() => pat.Gun, 20f);
            if (LoopModes.Active) { CursorGate.Driven = true; GateInput.Begin(); yield return Wait(0.3f); } // the mode key counts only while the mouse is the game's: in a batch run nothing locks it, so the gate says so
            if (!pat.HasRifle) { Put(pat.RifleAt, 90f); yield return Wait(1f); Check(pat.TakeRifle(), "he takes the rifle at the wreck"); yield return Wait(2f); }
            if (LoopModes.Active && !LoopModes.WeaponOut) { yield return GateInput.Tap(LoopModes.SwitchKey); yield return Until(() => LoopModes.WeaponOut && !LoopModes.Changing, 4f); yield return Wait(0.5f); }
            Check(Gun.enabled, $"the rifle is in his hands (two modes {LoopModes.Active}, drawn {LoopModes.WeaponOut}, refused {LoopModes.Refusals} {LoopModes.RefusedWhy})"); if (!Gun.enabled) yield break; // no gun: the cases below would prove nothing
            Check(E != null, "it listens"); if (E == null) yield break; { var p = ForestSpot(sr.Pool, 120f); Put(p, 0f); yield return Wait(4f); Speed(); }

            yield return Fresh("1: 45 rounds, then he runs 150 m"); int c0 = E.Calls; var place = Him.position; yield return Fire(45); Check(E.Calls == c0 + 1 && sr.Called.HasValue, "45 rounds call it"); Check(Flat(E.LastAt - place).magnitude < 3f, $"to the place of the sound ({Flat(E.LastAt - place).magnitude:0.0} m from where he stood)");
            yield return Watch(place, RunOff(150f, Flat(place - sr.transform.position).normalized)); Check(cameS >= 0f, $"it came to the place, after {cameS:0} s"); Check(!got, $"he got away: it never found him, nearest {nearM:0} m");
            Check(sr.Rests, $"it rests: its rounds are {Flat(sr.RestAt - Him.position).magnitude:0} m from him"); float r0 = Time.time, nearR = 1e9f, sayT = r0; while (sr.Rests && !g.Found) { Keep(); nearR = Mathf.Min(nearR, Off); if (Time.time >= sayT) { sayT += 30f; Say($"    rest {Time.time - r0,4:0} s: its light {Off:0} m from him, sound {Ear():0.00}"); } yield return null; }
            Check(!g.Found && Time.time - r0 > SearcherRig.S.hearRestS - 2f, $"he stands still for the whole rest of {Time.time - r0:0} s and is not found; its light came no nearer than {nearR:0} m");
            r0 = Time.time; while (Off > 60f && !g.Found && Time.time - r0 < 180f) { Keep(); yield return null; } Say($"  the rest over, its light is within 60 m of him after {Time.time - r0:0} s (its ordinary rounds)");

            yield return Fresh("1b: called again in the rest"); c0 = E.Calls; place = Him.position; yield return Fire(45); yield return Watch(place, RunOff(150f, Flat(place - sr.transform.position).normalized)); Check(!got && sr.Rests, "he got away and it rests"); yield return Wait(20f); var b2 = Him.position; yield return Fire(45); Check(E.Calls == c0 + 2 && !sr.Rests && sr.Called.HasValue && Flat(sr.Called.Value - b2).magnitude < 3f, "45 new rounds in the rest call it to the new place");
            yield return Fresh("1c: too far to hear"); c0 = E.Calls; float farM = SearcherRig.S.hearFarM; SearcherRig.S.hearFarM = 40f; Say($"  FORCED: hear_far_m 40, it is {Flat(sr.transform.position - Him.position).magnitude:0} m off"); yield return Fire(45); Check(E.Calls == c0 && E.Places.Count == 0, "past that distance 45 rounds are not heard"); SearcherRig.S.hearFarM = farM;

            yield return Fresh("2: 45 rounds, he stays"); c0 = E.Calls; place = Him.position; yield return Fire(45); Check(E.Calls == c0 + 1, "45 rounds call it"); yield return Watch(place, null); Check(got && RaidClock.I && RaidClock.I.Running, $"staying, it finds him and the raid comes as today (found {got})"); yield return null; yield return null; Check(!sr.Called.HasValue && E.Places.Count == 0, "the call is over, no noise is kept");

            yield return Fresh("3: 10 spaced shots"); c0 = E.Calls; float most = 0f; int s0 = Gun.Shots, found = 0;
            for (int i = 0; i < 10; i++) { int s = Gun.Shots; Gun.GateFill(); LoopGun.GateHold = true; yield return null; while (Gun.Shots == s) yield return null; LoopGun.GateHold = false; float w = Time.time + 3f; while (Time.time < w) { Keep(); most = Mathf.Max(most, Loudest); if (g.Found) { found++; g.LetGo(); } yield return null; } }
            yield return Wait(20f); Check(E.Calls == c0 && !sr.Called.HasValue, $"{Gun.Shots - s0} shots, 3 s apart: nothing comes; the noise was {most:0.0} at the most of {SearcherRig.S.hearTrip:0}, now {Loudest:0.0}; found by its own rounds {found} times");

            yield return Fresh("4: two trees felled"); c0 = E.Calls; var axe = Object.FindAnyObjectByType<WoodAxe>(); int fell = 0, heard = 0, strokes = 0; found = 0;
            for (int k = 0; k < 2; k++)
            {
                WoodAxe.Standing tr = null; var near = new System.Collections.Generic.List<GE.Survival.Terrain.ForestTree>(); T.Gen.Valley.Forest.Near(Him.position.x, Him.position.z, 40f, near); var me = Him.position;
                foreach (var x in near.Where(x => (x.Kind == GE.Survival.Terrain.ForestTreeKind.Pole || x.Kind == GE.Survival.Terrain.ForestTreeKind.Snag) && x.ButtCm >= 12f).OrderBy(x => (x.Pos - new Vector2(me.x, me.z)).sqrMagnitude).Take(8).ToList())
                { Put(new Vector3(x.Pos.x - 1.2f, 0f, x.Pos.y), 90f); yield return Wait(2f); tr = axe.Trees.FirstOrDefault(s => s != null && s.Go && !s.Falling && new Vector2(s.At.x - x.Pos.x, s.At.z - x.Pos.y).magnitude < 0.4f); if (tr != null) break; }
                if (tr == null) { Check(false, "a tree to fell"); break; }
                axe.GateTree = tr; int n = 0; while (tr.Go && !tr.Falling && n < 100) { axe.Hit(tr.At + Vector3.up); n++; strokes++; float w = Time.time + 0.5f; while (Time.time < w) { Keep(); heard += E.Places.Count; if (g.Found) { found++; g.LetGo(); } yield return null; } } axe.GateTree = null; if (tr.Falling || !tr.Go) fell++; yield return Wait(6f); heard += E.Places.Count;
            }
            Check(fell == 2 && E.Calls == c0 && heard == 0 && !sr.Called.HasValue, $"{fell} trees felled with {strokes} strokes: no noise is counted and nothing comes; found by its own rounds {found} times");

            yield return Fresh("5: 45 rounds, he runs 150 m and fires 12 more"); c0 = E.Calls; int m0 = E.Moves; place = Him.position; yield return Fire(45); yield return RunOff(150f, Flat(place - sr.transform.position).normalized); var two = Him.position; bool under = sr.Called.HasValue; yield return Fire(12); Check(under && E.Moves == m0 + 1 && sr.Called.HasValue && Flat(sr.Called.Value - two).magnitude < 3f, $"12 more rounds while it is under way move it to the newer place, {Flat(two - place).magnitude:0} m on");
            yield return Watch(two, null); Check(got || cameS >= 0f, "and it goes there");

            yield return Fresh("6: blasts"); c0 = E.Calls; LoopGun.TellBlast(Him.position, 3f); yield return Wait(1f); Check(E.Calls == c0 && Loudest > 8f, $"FORCED (the gun's own word of a blast): one blast makes a noise of {Loudest:0.0} and calls nothing"); for (int i = 0; i < 4; i++) LoopGun.TellBlast(Him.position, 3f); yield return null; Check(E.Calls == c0 + 1, "four more at once call it");
            yield return Fresh("6b: small bursts"); c0 = E.Calls; for (int i = 0; i < 20; i++) LoopGun.TellBlast(Him.position, 1.5f); yield return null; Check(E.Calls == c0 && E.Places.Count == 0, "FORCED: twenty bursts of 1.5 m (a modded round's own) are no noise of their own");

            yield return Fresh("7: the switch off"); SearcherEars.On = false; yield return Wait(1f); Check(sr.Ears == null, "off: nothing listens"); yield return Fire(45); yield return Wait(5f); Check(!sr.Called.HasValue && sr.Ears == null, "off: 45 rounds call nothing"); if (GateInput.On) GateInput.End();
        }
    }
}
