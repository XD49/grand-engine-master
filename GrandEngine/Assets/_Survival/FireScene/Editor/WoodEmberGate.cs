using System.Collections;
using System.Collections.Generic;
using GE.Survival.Fire;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.FireScene.EditorTools
{
    // SHELTER-PREP 2, gate leg 13j (Lead 12-13): does the real wood fire throw its embers downwind only? The 20-piece pile burns in a
    // steady 10 m/s wind (throw power P = kW x 3, over the 200 threshold at about 67 kW). Loose dry branches lie pointing at the fire,
    // each moved until its measured gap to the nearest pile wood is 1.2, 1.5 or 1.9 m: downwind, upwind and both crosswind sides
    // (12 pieces), plus two INFO pieces downwind at 2.2 and 3 m (beyond heat reach, reachM = 2 m: they never light). 5 game minutes.
    // Checks: the fire is over the threshold for at least 30 s; the nearest downwind branch lights (B, Lead 12-13; the far two are INFO); no upwind
    // and no crosswind branch lights.
    // Every check counts reached / NOT reached; FAIL or NOT reached exits 1. Stills top-down at 0, 1, 2.5, 5 min.
    // Windowed: -executeMethod GE.Survival.FireScene.EditorTools.WoodFireGate.RunEmbersAndQuit (stills to ../reports/playtest/2026-12-12_firewood/13j_*)
    public static partial class WoodFireGate
    {
        static bool emberOnly, emberQuit, emberFail;
        public static void RunEmbers() { emberOnly = true; emberFail = false; Run(); }
        public static void RunEmbersAndQuit() { emberQuit = true; RunEmbers(); }
        static int checksReached, checksPassed; const int ChecksAll = 4;
        static void Check(bool ok, string what) { checksReached++; if (ok) checksPassed++; else emberFail = true; Log($"{(ok ? "PASS" : "FAIL")} {what}"); }

        static IEnumerator EmberLeg(WoodFireRig r)
        {
            checksReached = checksPassed = 0;
            const float WindMs = 10f, RunS = 300f; float[] gaps = { 1.2f, 1.5f, 1.9f }, infoGaps = { 2.2f, 3f };
            r.Setup(); yield return Ticks(10); Wind(WindMs); yield return Ticks(3);
            var at = Body.position + Body.forward * 6f; at.y = O.Snow.Field.Data.SurfaceHeight(at.x, at.z);
            var pile = BuildFire(r, at, "pile"); var toward = O.Snow.WindToward;
            var tw = new Vector3(toward.x, 0f, toward.y).normalized; var sd = new Vector3(-tw.z, 0f, tw.x);
            // the pile's edge: the farthest wood surface from its middle, flat
            float edge = 0f; foreach (var p in pile) foreach (var e in new[] { p.A, p.B }) edge = Mathf.Max(edge, Vector2.Distance(Xz(e), Xz(at)) + p.R);
            var sides = new (string name, Vector3 dir)[] { ("down", tw), ("up", -tw), ("cross_left", sd), ("cross_right", -sd) };
            var loose = new List<(string name, float gap, WoodPiece p)>();
            // the INFO pieces lie 1 m beside the downwind line, left and right (Lead 12-13: on the line they lay a few cm from the 1.5 m
            // branch's far end, so they caught from it, not from the fire); still well inside the 30 deg cone
            var jobs13j = new List<(string name, Vector3 dir, float gap, float side)>();
            foreach (var (name, dir) in sides) foreach (var g in gaps) jobs13j.Add((name, dir, g, 0f));
            for (int k = 0; k < infoGaps.Length; k++) jobs13j.Add(("info_down", tw, infoGaps[k], k % 2 == 0 ? 1f : -1f));
            float len = 1f; foreach (var k in WoodFire.Kinds) if (k.kind == "branch") len = k.len;
            foreach (var (name, dir, g, side) in jobs13j)
            {
                var p = r.W.Make("branch", 0.1f, at, at + dir * len); r.W.Pieces.Add(p); float off = edge + g + p.R + len * 0.5f;
                // place, measure the real gap to the nearest pile wood, move by the miss; a few rounds
                for (int k = 0; k < 6; k++)
                {
                    var mid = at + dir * off + sd * side; mid.y = O.Snow.Field.Data.SurfaceHeight(mid.x, mid.z); r.PlaceAt(p, mid, dir);
                    float miss = GapToPile(pile, p) - g; if (Mathf.Abs(miss) < 0.02f) break; off -= miss;
                }
                loose.Add((name, g, p));
            }
            Log($"embers: wind {r.WindMs:0.0} m/s toward ({toward.x:0.00}, {toward.y:0.00}); pile edge {edge:0.00} m from its middle; {loose.Count} dry branches (water {loose[0].p.Wet * 100f:0}%) pointing at it; threshold P {r.W.Set.throwP:0}, cone {ConeText(r)}, reach {r.W.Set.reachM:0.0} m");
            foreach (var (name, g, p) in loose) Log($"  {name} {g:0.0} m: measured gap to the nearest pile wood {GapToPile(pile, p):0.00} m");

            float t0 = r.SceneS, overS = 0f, maxP = 0f, last = r.SceneS; var lit = new Dictionary<WoodPiece, float>(); var maxHeat = new Dictionary<WoodPiece, float>();
            float[] marks = { 0f, 60f, 150f, 300f }; int shot = 0; var midShot = at + tw * (edge + 1.5f);
            Time.captureDeltaTime = 0.2f;
            while (true)
            {
                float el = r.SceneS - t0;
                if (shot < marks.Length && el >= marks[shot]) { yield return TopDown(r, midShot, 14f, $"13j_embers_{marks[shot] / 60f:0.0}min", $"13j: {Fires(r)}; lit {lit.Count} of {loose.Count}"); Time.captureDeltaTime = 0.2f; shot++; }
                if (el >= RunS && shot >= marks.Length) break;
                float dt = r.SceneS - last; last = r.SceneS; var big = Biggest(r);
                if (big != null) { maxP = Mathf.Max(maxP, big.P); if (big.P >= r.W.Set.throwP) overS += dt; }
                foreach (var (name, g, p) in loose)
                {
                    float h = 0f; foreach (var s in p.S) h = Mathf.Max(h, s.Heat); maxHeat[p] = Mathf.Max(maxHeat.TryGetValue(p, out var mh) ? mh : 0f, h);
                    if (!lit.ContainsKey(p) && p.AnyBurning) { lit[p] = el; Log($"  [{el:0} s] {name} {g:0.0} m caught (fire P {(big != null ? big.P : 0f):0})"); }
                }
                yield return Ticks(1);
            }
            Time.captureDeltaTime = 1f / 30f;
            foreach (var (name, g, p) in loose) Log($"{name} {g:0.0} m: {(lit.TryGetValue(p, out var w) ? $"LIT at {w:0} s" : "not lit")}, highest heat {maxHeat[p]:0.00} of ignition, water now {p.Wet * 100f:0}%");
            Log($"fire: highest P {maxP:0}, over the threshold {overS:0} s of {RunS:0}; now {Fires(r)}");
            bool Lit(string n, float g) { foreach (var x in loose) if (x.name == n && Mathf.Approximately(x.gap, g)) return lit.ContainsKey(x.p); return false; }
            int upLit = 0, crossLit = 0, downLit = 0; foreach (var x in loose) if (lit.ContainsKey(x.p)) { if (x.name == "up") upLit++; else if (x.name == "down") downLit++; else if (x.name != "info_down") crossLit++; }
            Check(overS >= 30f, $"the fire is over the throw threshold for at least 30 s ({overS:0} s, highest P {maxP:0})");
            // B (Lead 12-13): the gate checks what the rule does: thrown embers only let wood catch; the fire's own heat lights it, so the
            // nearest downwind branch lights and the far ones are INFO (igniting embers from a really big fire are a later director job)
            Check(Lit("down", 1.2f), $"the nearest downwind branch (1.2 m) lights ({(Lit("down", 1.2f) ? "lit" : "not lit")})");
            Log($"INFO farther downwind ({downLit} of 3 lit): 1.5 m {(Lit("down", 1.5f) ? "LIT" : "not lit")}, 1.9 m {(Lit("down", 1.9f) ? "LIT" : "not lit")}");
            Log($"INFO beyond heat reach (reachM {r.W.Set.reachM:0.0} m), never lights: 2.2 m {(Lit("info_down", 2.2f) ? "LIT" : "not lit")}, 3 m {(Lit("info_down", 3f) ? "LIT" : "not lit")}");
            Check(upLit == 0, $"no upwind branch lights ({upLit} of 3 lit)");
            Check(crossLit == 0, $"no crosswind branch lights ({crossLit} of 6 lit)");
            Log($"checks reached {checksReached} of {ChecksAll}{(checksReached < ChecksAll ? $", NOT reached {ChecksAll - checksReached}" : "")}; passed {checksPassed}; {(emberFail || checksReached < ChecksAll ? "FAIL" : "PASS")}");
            if (checksReached < ChecksAll) emberFail = true;
            Wind(0f); r.Setup(); yield return Ticks(5);
        }
        static float GapToPile(List<WoodPiece> pile, WoodPiece p)
        {
            float real = 1e9f; foreach (var q in pile) { WoodFire.Closest(q.A, q.B, p.A, p.B, out var c1, out var c2); real = Mathf.Min(real, Vector3.Distance(c1, c2) - q.R - p.R); }
            return real;
        }
        // the downwind rule's own knobs, read by name so this leg compiles with the rule in (A) and out (B)
        static string ConeText(WoodFireRig r)
        {
            var f = typeof(WoodFireSettings).GetField("throwConeDeg"); var sm = typeof(WoodFireSettings).GetField("throwSideM");
            return f == null ? "none (rule out: thrown embers reach any side)" : $"{f.GetValue(r.W.Set)} deg, sides {sm?.GetValue(r.W.Set)} m";
        }
        static void EmberDone(string why)
        {
            bool fail = emberFail || why != "done" || errors > 0; emberOnly = false;
            Debug.Log($"WOODGATE embers {(fail ? "FAIL" : "PASS")} ({why}, errors {errors}); exit {(fail ? 1 : 0)}");
            if (emberQuit) { emberQuit = false; EditorApplication.Exit(fail ? 1 : 0); }
        }
    }
}
