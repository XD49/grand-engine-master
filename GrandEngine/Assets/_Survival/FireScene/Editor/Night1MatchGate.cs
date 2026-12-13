using System.Collections;
using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.One;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.FireScene.EditorTools
{
    // NIGHT-1 MATCH leg (Lead 12-13): Survival_Night1 from its own start kit (the axe and ONE match), on Night1's snow, real keys only:
    // fetch three twigs and two sticks from the deadfall (crosshair + F), lay them on untouched snow 4 m to the side of the camp with Q
    // (twigs, then the sticks from a quarter turn), strike the ONE match with C on the lowest twig, watch 60 s. The fire must grow and
    // take a stick. Every check is reached / NOT reached; the verdict line counts them (read the log, not the exit code).
    public static partial class Fire2PlayGate
    {
        [MenuItem("Survival/NIGHT-1 gate (c): the one match, real keys")]
        public static void RunNight1Match()
        {
            if (EditorApplication.isPlaying) { Debug.LogError("FIRE2GATE: stop Play first"); return; }
            Dir = "../reports/playtest/2026-12-13_night1match/";
            running = true; errors = 0; reached = missed = 0; misses.Clear(); aimFights = 0; fetches = 0; firstMiss = 0; labelLies = 0; wrongTakes = 0; results.Clear(); keys.Clear(); look = Vector2.zero; recording = false; frameN = clipN = 0; sayWas = "";
            System.IO.Directory.CreateDirectory(Dir); foreach (var f in System.IO.Directory.GetFiles(Dir, "*.png")) System.IO.File.Delete(f);
            System.IO.Directory.CreateDirectory(Frames);
            editSettings = InputSystem.settings;
            Application.logMessageReceived += OnLog;
            EditorSceneManager.OpenScene(NightSceneTools.ScenePath);
            PlayModeWindow.SetViewType(PlayModeWindow.PlayModeViewTypes.GameView);
            PlayModeWindow.SetCustomRenderingResolution(1280, 720, "Fire2Gate 1280x720");
            jobs.Clear(); jobs.Push(NightMatch()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        public static void RunNight1MatchAndQuit() { RunNight1Match(); EditorApplication.update += QuitWhenDone; }

        // walk up to one lying piece, the crosshair on it, F (the same as Fetch, for a piece out in the deadfall, not the store)
        static IEnumerator FetchPiece(WoodPiece p)
        {
            var r = R;
            if (Vector2.Distance(Xz(Body.position), Xz(p.Mid)) > 1.6f) yield return Walk(p.Mid, 1.1f, 40f);
            if (Vector2.Distance(Xz(Body.position), Xz(p.Mid)) < 0.8f) { var back = Xz(Body.position) - Xz(p.Mid); back = back.sqrMagnitude > 1e-4f ? back.normalized : Vector2.down; yield return Walk(p.Mid + X0z(back, 0f) * 1.2f, 0.25f); }
            yield return AimAt(p.Mid, 1.5f); fetches++; if (r.Aimed != p) firstMiss++;
            foreach (var along in new[] { 0.3f, 0.7f, 0.15f, 0.85f }) { if (r.Aimed == p) break; yield return AimAt(Vector3.Lerp(p.A, p.B, along) + Vector3.up * p.R, 0.6f); }
            if (r.Aimed != p && (r.Aimed == null || r.Aimed.Kind != p.Kind)) { Log($"KNOW the crosshair never named the {p.Kind} (names {(r.Aimed != null ? r.Aimed.Kind : "nothing")})"); yield break; }
            int h = r.Hands.Count; yield return Tap(Key.F); if (r.Hands.Count == h) Log($"KNOW F took no {p.Kind}: the screen said \"{r.LastSay}\"");
        }
        static int Held(WoodFireRig r, string kind) { int n = 0; foreach (var p in r.Hands) if (p.Kind == kind) n++; return n; }
        static WoodPiece NearestLying(NightScene ns, string kind, Vector3 from, HashSet<WoodPiece> skip)
        {
            WoodPiece best = null; float bd = 60f;
            foreach (var t in ns.Fall.Trees) foreach (var p in t.Lying)
            {
                if (p.Kind != kind || p.Held || p.AnyHot || skip.Contains(p) || !R.W.Pieces.Contains(p)) continue;
                float d = Vector2.Distance(Xz(p.Mid), Xz(from)); if (d < bd) { bd = d; best = p; }
            }
            return best;
        }

        static IEnumerator NightMatch()
        {
            float give = Time.realtimeSinceStartup + 120f; NightScene ns = null;
            while (Time.realtimeSinceStartup < give && (!O || !O.Ready || !R || !R.Ready || (ns = R.GetComponent<NightScene>()) == null || !ns.Done || ns.Fall == null)) yield return null;
            if (ns == null || !ns.Done) { Log("STUCK Survival_Night1 not ready"); yield break; }
            var r = R; SetupKeys(); Time.captureDeltaTime = 1f / 30f;
            if (!grab) { grab = r.gameObject.AddComponent<WoodGateGrabber>(); grab.OnEnd = EndOfFrame; }
            var cb = r.GetComponent<ColdBody>(); if (cb) cb.Hold = true;
            yield return Ticks(10);
            Check("Night1 starts with no match (NIGHT1-FIX-2)", r.Matches == 0 && ns.settings.startMatches == 0);
            r.Matches = 1; // the match itself stays in the game: tested here as if the setting gave one (the asset is not touched)
            int m0 = r.Matches;
            Log($"night1 match: start {O.Clock.Face}, wind {r.WindMs:0.0} m/s, matches {m0} (given by the gate), camp {ns.Camp}, deadfall trees {ns.Fall.Trees.Count}");

            // the spot: 4 m to the side of the camp (across the wind), untouched snow, out of the camp fire's reach
            var side = Vector3.Cross(Vector3.up, ns.Upwind).normalized; var spot = ns.Camp + side * 4f; spot.y = r.RestY(spot, spot, 0.005f, null) - 0.005f;
            var skip = new HashSet<WoodPiece>(); float tF = r.SceneS;
            foreach (var kind in new[] { "stick", "stick", "twig", "twig", "twig" })
            {
                int had = Held(r, kind);
                for (int tries = 0; tries < 4 && Held(r, kind) == had; tries++)
                {
                    var p = NearestLying(ns, kind, Body.position, skip); if (p == null) { Log($"STUCK no {kind} lying in the deadfall"); yield break; }
                    skip.Add(p); yield return FetchPiece(p);
                }
            }
            Log($"fetched: {Held(r, "twig")} twigs, {Held(r, "stick")} sticks in {r.SceneS - tF:0} s; fetches {fetches}, first aim missed {firstMiss}");
            Check("fetched 3 twigs and 2 sticks from the deadfall by hand", Held(r, "twig") >= 3 && Held(r, "stick") >= 2);

            yield return Walk(StandAt(r, spot, 1.2f), 0.3f);
            Log($"MATCHDIG the hands before the lay (bottom..top): {string.Join(", ", r.Hands.ConvertAll(h => h.Kind))}; spot {spot}, wind {ns.Upwind}");
            var laid = new List<WoodPiece>();
            for (int k = 0; k < 3 && Top(r) != null && Top(r).Kind == "twig"; k++) { yield return AimAt(spot, k == 0 ? 2.5f : 1.0f); yield return SetDig(r, spot, laid); }
            yield return Walk(StandAt(r, spot, 1.2f, 90f), 0.3f);
            for (int k = 0; k < 2 && Top(r) != null && Top(r).Kind == "stick"; k++) { yield return AimAt(spot + Vector3.up * 0.03f, 1.0f); yield return SetDig(r, spot, laid); }
            // a set-down piece stays in the hold's care (Held) until it has come to rest (asleep, or laid level after 8 s): the lay is judged after that
            float tRest = r.SceneS; while (laid.Exists(q => q.Held) && r.SceneS - tRest < 10f) yield return Ticks(1);
            Log($"MATCHDIG all laid pieces at rest after {r.SceneS - tRest:0.0} s");
            for (int w = 0; w < 1; w++) { yield return Ticks(1); foreach (var q in laid) Log($"MATCHDIG +{w + 1} s {q.Kind} {q.Id}: {Vector2.Distance(new Vector2(q.Mid.x, q.Mid.z), new Vector2(spot.x, spot.z)):0.00} m from the spot, at {q.Mid}, Held {q.Held}, in W.Pieces {r.W.Pieces.Contains(q)}, R {q.R:0.000}"); }
            Log($"the lay: {Lay(r, spot)}; still in the hands {r.Hands.Count}");
            var twig = LowestTwig(r, spot); var sticks = new List<WoodPiece>(); foreach (var p in r.W.Pieces) if (p.Kind == "stick" && !p.Held && Vector3.Distance(p.Mid, spot) < 0.5f) sticks.Add(p);
            if (twig != null) { int si = twig.S.Length / 2; var g = twig.S[si]; Log($"the lowest twig on Night1 snow: cover {g.Cover:0.00} buried {g.Buried}, bottom {(g.At.y - WoodFire.SegR(twig, si) - r.W.Snow.SurfaceAt(new Vector2(g.At.x, g.At.z))) * 1000f:+0;-0} mm vs the surface"); }
            Check("the lay is down: 3 twigs and 2 sticks at the spot", twig != null && sticks.Count >= 2);
            if (twig == null) yield break;
            yield return Shot("n1m_1_lay", "the lay on Night1 snow");

            yield return Walk(StandAt(r, spot, 1.2f, 30f), 0.3f);
            for (int a = 0; a < 3 && r.Matches == m0; a++) { yield return AimAt(twig.Mid, 1.5f); yield return Tap(Key.C); }
            Log($"C: match {(r.Matches < m0 ? "struck" : "NOT struck")} (left {r.Matches}), twig {WoodFireRig.State(twig)}, crosshair named {(r.Aimed != null ? r.Aimed.Kind : "nothing")}");
            Check("C struck the ONE match", r.Matches < m0);
            yield return Ticks(15);
            // the match lights the thinnest dry piece near the crosshair line (MATCH-AIM), not always the lowest twig: any twig in the lay
            int litTwigs = 0; foreach (var p in r.W.Pieces) if (p.Kind == "twig" && !p.Held && Vector3.Distance(p.Mid, spot) < 0.6f && p.AnyHot) litTwigs++;
            Log($"twigs in the lay burning after the match: {litTwigs} (the lowest one {(twig.AnyHot ? "too" : "not")})");
            Check("the match lit a twig of the lay", litTwigs > 0);

            float t1 = r.SceneS, peak = 0f; bool stickTook = false; float stickAt = -1f;
            while (r.SceneS < t1 + 60f)
            {
                float kw = 0f; foreach (var g in r.W.Groups) if (!g.Held && Vector2.Distance(Xz(g.At), Xz(spot)) < 0.8f) kw += g.Kw; peak = Mathf.Max(peak, kw);
                if (!stickTook) foreach (var s in sticks) foreach (var sg in s.S) if (sg.S == SegState.Burning) { stickTook = true; stickAt = r.SceneS - t1; }
                if (Mathf.Abs((r.SceneS - t1) % 10f) < 0.04f) Log($"+{r.SceneS - t1:0} s: {kw:0.0} kW at the lay | {Fires(r)}");
                AimStep(spot, 2f); yield return Ticks(1);
                if (Mathf.Abs(r.SceneS - t1 - 10f) < 0.02f) yield return Shot("n1m_2_lit_10s", "10 s after the match");
            }
            float end = 0f; foreach (var g in r.W.Groups) if (!g.Held && Vector2.Distance(Xz(g.At), Xz(spot)) < 0.8f) end += g.Kw;
            yield return Shot("n1m_3_60s", "60 s after the match");
            Log($"after 60 s: peak {peak:0.0} kW, now {end:0.0} kW; a stick burning {(stickTook ? $"from +{stickAt:0} s" : "never")}");
            Check("the fire grew past 2 kW within 60 s", peak >= 2f);
            Check("the fire took a stick", stickTook);
            Check("still burning 60 s after the match", end > 0.5f);
            if (cb) cb.Hold = false;
        }
        // MATCHDIG (Lead 12-13): which pieces one Q sets down, where the crosshair hit, where each lands
        static IEnumerator SetDig(WoodFireRig r, Vector3 spot, List<WoodPiece> laid)
        {
            var before = new List<WoodPiece>(r.Hands); var top = Top(r); var hit = r.AimPoint;
            yield return Tap(Key.Q);
            var gone = before.FindAll(h => !r.Hands.Contains(h)); laid.AddRange(gone);
            foreach (var q in gone) Log($"MATCHDIG Q set {q.Kind} {q.Id} (top was {top?.Kind} {top?.Id}): aim hit {Vector2.Distance(new Vector2(hit.x, hit.z), new Vector2(spot.x, spot.z)):0.00} m from the spot; the piece {Vector2.Distance(new Vector2(q.Mid.x, q.Mid.z), new Vector2(spot.x, spot.z)):0.00} m; \"{r.LastSay}\"");
            if (gone.Count == 0) Log($"MATCHDIG Q set nothing: \"{r.LastSay}\"");
        }
    }
}
