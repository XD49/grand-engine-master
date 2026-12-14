using System.Collections;
using GE.Survival.Fire;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.FireScene.EditorTools
{
    // NIGHT1-FIX-2 (4) try: walk into the camp fire and stand 2 s: health falls about fireBurnHpPerS x 2; out of it, it stops.
    //   Unity -batchmode -projectPath . -executeMethod GE.Survival.FireScene.EditorTools.Fire2PlayGate.RunNight1BurnAndQuit -logFile Logs/burn.log
    public static partial class Fire2PlayGate
    {
        public static void RunNight1BurnAndQuit()
        {
            if (EditorApplication.isPlaying) { Debug.LogError("FIRE2GATE: stop Play first"); return; }
            Dir = "../reports/playtest/2026-12-14_fix2/";
            running = true; errors = 0; reached = missed = 0; misses.Clear(); aimFights = 0; fetches = 0; firstMiss = 0; labelLies = 0; wrongTakes = 0; results.Clear(); keys.Clear(); look = Vector2.zero; recording = false; frameN = 0; clipN = 0;
            System.IO.Directory.CreateDirectory(Dir); System.IO.Directory.CreateDirectory(Frames);
            editSettings = InputSystem.settings;
            Application.logMessageReceived += OnLog;
            EditorSceneManager.OpenScene(NightSceneTools.ScenePath);
            jobs.Clear(); jobs.Push(NightBurn()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
            EditorApplication.update += QuitWhenDone;
        }

        static IEnumerator NightBurn()
        {
            float give = Time.realtimeSinceStartup + 120f; NightScene ns = null;
            while (Time.realtimeSinceStartup < give && (!O || !O.Ready || !R || !R.Ready || (ns = R.GetComponent<NightScene>()) == null || !ns.Done || ns.Fall == null)) yield return null;
            if (ns == null || !ns.Done) { Log("STUCK Survival_Night1 not ready"); yield break; }
            var r = R; SetupKeys(); Time.captureDeltaTime = 1f / 30f;
            var cb = r.GetComponent<ColdBody>(); var nh = r.GetComponent<NightHealth>(); cb.Hold = false; cb.Health = 100f;
            yield return Ticks(10);
            Check("the health bar is on", nh != null && ns.settings.healthBar);
            // BURN-KW (director 12-14): one burning piece, alone (nothing within 0.8 m), away from the camp: what it gives, and no harm under the threshold
            var st = ns.settings; var away = ns.StartAt - ns.Camp; away.y = 0f; away.Normalize();
            var usedP = new System.Collections.Generic.List<WoodPiece>();
            foreach (var kind in new[] { "twig", "stick" })
            {
                WoodPiece one = null;
                foreach (var p in r.W.Pieces)
                {
                    if (p.Kind != kind || p.AnyHot || p.Held || Vector3.Distance(p.Mid, ns.Camp) < 4f) continue;
                    bool alone = true; foreach (var q in r.W.Pieces) if (q != p && Vector3.Distance(q.Mid, p.Mid) < 0.8f + q.Len * 0.5f + p.Len * 0.5f) { alone = false; break; }
                    if (alone) { one = p; break; }
                }
                if (one == null) { foreach (var p in r.W.Pieces) if (p.Kind == kind && !p.AnyHot && !p.Held && Vector3.Distance(p.Mid, ns.Camp) > 4f) { one = p; break; } if (one == null) { Log($"burn-kw: no loose {kind}"); continue; } var spot = ns.Camp + Quaternion.Euler(0f, usedP.Count * 90f + 45f, 0f) * away * 6f; r.PlaceAt(one, spot + Vector3.up * 0.05f, Vector3.right); yield return Ticks(20); }
                usedP.Add(one); var lr = r.W.Light(one, one.Mid, true);
                if (!one.AnyHot)
                {
                    // too thick for a match: caught in the camp fire first, then laid alone where it was (as a burning kindling stick kicked out)
                    var back = one.Mid; var dirP = one.B - one.A; r.PlaceAt(one, ns.Camp + Vector3.up * 0.15f, dirP);
                    float until = Time.realtimeSinceStartup + 40f; while (!one.AnyHot && Time.realtimeSinceStartup < until) yield return Ticks(5);
                    yield return Ticks(60); r.PlaceAt(one, back + Vector3.up * 0.05f, dirP); lr = one.AnyHot ? WoodFire.LightResult.Lit : lr;
                }
                yield return Walk(one.Mid + away * 1.5f, 0.3f); cb.Health = 100f;
                float peakKw = 0f; for (int i = 0; i < 300; i++) { foreach (var g in r.W.Groups) if (!g.Held && Vector3.Distance(g.At, one.Mid) < 0.6f) peakKw = Mathf.Max(peakKw, g.Kw); yield return Ticks(1); }
                yield return Walk(one.Mid, 0.12f); float hb = cb.Health, peakRate = 0f, under = 0f;
                for (int i = 0; i < 150; i++) { cb.Warmth = 100f; peakRate = Mathf.Max(peakRate, nh.BurnPerS); under = Mathf.Max(under, nh.UnderKw); yield return Ticks(1); }
                Log($"burn-kw: one burning {kind} alone ({lr}): peaks at {peakKw:0.00} kW in its first 10 s; standing on it 5 s: up to {under:0.00} kW under the feet, health {hb:0.0} -> {cb.Health:0.0} (burn up to {peakRate:0.0}/s; none under {st.fireBurnMinKw} kW)");
                if (under < st.fireBurnMinKw) Check($"one burning {kind} under the feet for 5 s does no harm", cb.Health >= hb - 0.01f);
                else Log($"burn-kw: NOTE one {kind} alone gives {under:0.00} kW, over the {st.fireBurnMinKw} kW threshold: it hurts ({peakRate:0.0}/s)");
                yield return Walk(ns.Camp + away * 2.5f, 0.3f);
            }
            yield return Walk(ns.Camp, 0.15f); cb.Warmth = 100f; cb.Health = 100f; float h0 = cb.Health; bool inF = nh.InFire;
            yield return Ticks(60); float h1 = cb.Health; float kw = nh.UnderKw, rate = nh.BurnPerS;
            float want = kw <= st.fireBurnMinKw ? 0f : st.fireBurnHpPerS * Mathf.Clamp01((kw - st.fireBurnMinKw) / Mathf.Max(0.01f, st.fireBurnFullKw - st.fireBurnMinKw));
            Log($"fix4: in the fire {inF}/{nh.InFire}, health {h0:0.0} -> {h1:0.0} in 2 s; the fire under the feet {kw:0.0} kW -> {rate:0.0}/s (full {st.fireBurnHpPerS}/s at {st.fireBurnFullKw} kW); the camp's total {ns.CampKw():0.0} kW");
            Check("standing in the fire burns by its kW (the line between min and full)", nh.InFire && Mathf.Abs(rate - want) < 0.05f && (want < 1f || h0 - h1 > 0.5f)); // BURN-2: a fire just over the threshold burns under 1/s (the cold's regain can hide it over 2 s); the full rate is checked below
            // the full rate: the camp fire fed (dry sticks laid on it by the gate's hand) until it is over fireBurnFullKw
            if (kw < st.fireBurnFullKw)
            {
                yield return Walk(ns.Camp + away * 2.5f, 0.3f); int fed = 0;
                foreach (var p in r.W.Pieces.ToArray()) { if (fed >= 10) break; if ((p.Kind == "stick" || p.Kind == "branch") && !p.AnyHot && !p.Held && Vector3.Distance(p.Mid, ns.Camp) > 2f) { r.PlaceAt(p, ns.Camp + Vector3.up * (0.1f + 0.06f * fed), Quaternion.Euler(0f, fed * 37f, 0f) * Vector3.forward); fed++; } }
                float until = Time.realtimeSinceStartup + 60f; while (ns.CampKw() < st.fireBurnFullKw + 0.5f && Time.realtimeSinceStartup < until) { cb.Warmth = 100f; yield return Ticks(15); }
                Log($"burn-kw: fed {fed} sticks; the camp now {ns.CampKw():0.0} kW");
                yield return Walk(ns.Camp, 0.15f); cb.Health = 100f; yield return Ticks(30);
            }
            Log($"burn-kw: at {nh.UnderKw:0.0} kW under the feet: {nh.BurnPerS:0.0}/s");
            Check("a fire at fireBurnFullKw+ burns at the full rate", nh.UnderKw < st.fireBurnFullKw || Mathf.Abs(nh.BurnPerS - st.fireBurnHpPerS) < 0.05f);
            Check("the fed camp fire reached fireBurnFullKw", nh.UnderKw >= st.fireBurnFullKw);
            yield return Walk(ns.Camp + (ns.StartAt - ns.Camp).normalized * 2.5f, 0.3f); float h2 = cb.Health; yield return Ticks(30);
            Log($"fix4: out of it: in the fire {nh.InFire}, health {h2:0.0} -> {cb.Health:0.0} in 1 s");
            Check("out of the fire it stops", !nh.InFire && cb.Health >= h2 - 0.5f);
            Shot("fix4_health_bar", "the health bar after 2 s in the fire");
            // bug 1: stand in the fire to 0: a death, then the wake at the start place
            int d0 = cb.Deaths; yield return Walk(ns.Camp, 0.15f);
            float end = Time.realtimeSinceStartup + 40f; while (cb.Deaths == d0 && Time.realtimeSinceStartup < end) { cb.Warmth = 100f; yield return Ticks(1); }
            yield return Ticks(60);
            Log($"bug1: deaths {cb.Deaths - d0}, said \"{r.LastSay}\", woke {Vector2.Distance(Xz(Body.position), Xz(ns.StartAt)):0.00} m from the start place, health {cb.Health:0}");
            Check("health 0 in the fire is a death, and you wake at the start", cb.Deaths > d0 && Vector2.Distance(Xz(Body.position), Xz(ns.StartAt)) < 0.6f && cb.Health > 99f);
            cb.Hold = true;
        }
    }
}
