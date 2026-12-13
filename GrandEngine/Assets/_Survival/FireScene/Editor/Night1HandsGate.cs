using System.Collections;
using System.Collections.Generic;
using GE.Survival.Dig2;
using GE.Survival.Fire;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.FireScene.EditorTools
{
    // HANDS-1 gate (Lead 12-13, the director's two notes: "I can't cut the small log" = the thin snag's log; "need inventory so we
    // can carry many at the same time"): Survival_Night1 from its own start. (a) fell the snag nearest the camp with the axe and
    // cut its fallen pole into lengths; log every piece it gave (kind, length, thickness, kg) and how it is carried (armful cost,
    // alone in empty arms, dragged). (b) an armful from the deadfall by real keys (F, then F again adds), the load and the screen
    // line logged after each; (c) carried to the camp fire, hold Q lays it on as a crib; the fire 60 s later. A clip of (b)+(c).
    // Every check is reached / NOT reached; the verdict line counts them.
    public static partial class Fire2PlayGate
    {
        [MenuItem("Survival/HANDS-1 gate: the snag cut + the armful (Night1)")]
        public static void RunNight1Hands()
        {
            if (EditorApplication.isPlaying) { Debug.LogError("FIRE2GATE: stop Play first"); return; }
            Dir = "../reports/playtest/2026-12-13_hands1/";
            running = true; errors = 0; reached = missed = 0; misses.Clear(); aimFights = 0; fetches = 0; firstMiss = 0; labelLies = 0; wrongTakes = 0; results.Clear(); keys.Clear(); look = Vector2.zero; recording = false; frameN = 0; clipN = 0;
            System.IO.Directory.CreateDirectory(Dir); foreach (var f in System.IO.Directory.GetFiles(Dir, "*.png")) System.IO.File.Delete(f);
            System.IO.Directory.CreateDirectory(Frames); foreach (var f in System.IO.Directory.GetFiles(Frames, "*.png")) System.IO.File.Delete(f);
            editSettings = InputSystem.settings;
            Application.logMessageReceived += OnLog;
            EditorSceneManager.OpenScene(NightSceneTools.ScenePath);
            PlayModeWindow.SetViewType(PlayModeWindow.PlayModeViewTypes.GameView);
            PlayModeWindow.SetCustomRenderingResolution(1280, 720, "Fire2Gate 1280x720");
            jobs.Clear(); jobs.Push(NightHands()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        public static void RunNight1HandsAndQuit() { RunNight1Hands(); EditorApplication.update += QuitWhenDone; }

        static string CarryOf(WoodFireRig r, WoodPiece p)
        {
            int c = ArmfulSettings.Live.CostOf(p); float kg = ArmfulSettings.KgOf(p);
            return c > 0 ? $"armful (cost {c})" : kg > r.handsMaxKg ? "dragged" : "alone in empty arms";
        }
        static IEnumerator ChopUntil(WoodAxe axe, System.Func<bool> done, System.Func<Vector3> aim, int budget, System.Action<int> took)
        {
            var d = O.Dig; d.UseInput = false; d.SelectTool(Dig2Tool.Axe); int s0 = d.Swings;
            while (!done() && d.Swings - s0 < budget) { d.HasAimOverride = true; d.AimOverride = aim(); d.Hold = true; yield return null; }
            d.Hold = false; yield return Ticks(20); d.HasAimOverride = false; d.UseInput = true; took(d.Swings - s0);
        }

        static IEnumerator NightHands()
        {
            float give = Time.realtimeSinceStartup + 120f; NightScene ns = null;
            while (Time.realtimeSinceStartup < give && (!O || !O.Ready || !R || !R.Ready || (ns = R.GetComponent<NightScene>()) == null || !ns.Done || ns.Fall == null)) yield return null;
            if (ns == null || !ns.Done) { Log("STUCK Survival_Night1 not ready"); yield break; }
            var r = R; var axe = r.GetComponent<WoodAxe>(); SetupKeys(); Time.captureDeltaTime = 1f / 30f;
            if (!grab) { grab = r.gameObject.AddComponent<WoodGateGrabber>(); grab.OnEnd = EndOfFrame; }
            var cb = r.GetComponent<ColdBody>(); if (cb) cb.Hold = true;
            yield return Ticks(10);
            var A = ArmfulSettings.Live;
            Log($"hands-1: start {O.Clock.Face}, camp {ns.Camp}, snags {ns.Snags.Count}; armful budget {A.budget} (twig {A.twigCost}, stick {A.stickCost}, a light piece {A.pieceCost} under {A.pieceMaxKg} kg); hands carry up to {r.handsMaxKg} kg");

            // (a) the nearest snag: felled, its pole cut into lengths
            WoodAxe.Standing snag = null; float sd = 1e9f;
            foreach (var t in ns.Snags) { if (t == null || !axe.Trees.Contains(t)) continue; float d = Vector2.Distance(Xz(t.At), Xz(ns.Camp)); if (d < sd) { sd = d; snag = t; } }
            if (snag == null) { Log("STUCK no snag standing"); yield break; }
            Log($"(a) the snag {sd:0.0} m from the camp: butt {snag.ButtCm:0} cm, top {snag.TopCm:0} cm, {snag.H:0.0} m, {snag.Need} swings to fell");
            int maxId = 0; foreach (var p in r.W.Pieces) maxId = Mathf.Max(maxId, p.Id);
            yield return Walk(snag.At + (Body.position - snag.At).normalized * 1.1f, 0.3f);
            int fellN = 0, felled0 = axe.Felled; axe.GateTree = snag;
            yield return ChopUntil(axe, () => axe.Felled > felled0, () => snag.At + Vector3.up * 0.4f, 40, n => fellN = n);
            axe.GateTree = null; yield return Ticks(30);
            Check("the snag fell", axe.Felled > felled0);
            if (axe.Felled == felled0) yield break;
            var pole = axe.LastStem; var zero = new List<WoodPiece>(); foreach (var p in r.W.Pieces) if (p.Id > maxId && p.Len < 0.05f) zero.Add(p);
            Log($"(a) felled in {fellN} swings; the fallen pole: {(pole != null ? $"{pole.Kind} {pole.Len:0.00} m, {pole.Cm:0.0} cm, {pole.Kg:0.0} kg" : "NONE")}; zero-length pieces {zero.Count}");
            Check("no zero-length piece from the fall", zero.Count == 0);
            if (pole == null) yield break;
            yield return Walk(pole.Mid + Vector3.Cross(Vector3.up, pole.B - pole.A).normalized * 1.0f, 0.3f);
            yield return AimAt(pole.Mid, 1.0f); Log($"(a) the crosshair on the pole: \"{r.Aimed?.Kind}\", the axe would cut at {(axe.CutM(pole, axe.Stems.TryGetValue(pole.Id, out var ps) ? ps : new Stem { ButtCm = pole.Cm, TopCm = pole.Cm, Len = pole.Len }) is float cm ? $"{cm:0.00} m" : "?")}");
            int cutN = 0, r0 = axe.RoundsOff; axe.GateTarget = pole;
            yield return ChopUntil(axe, () => axe.GateTarget == null || WoodCut.NextCutM(axe.Cut, axe.Stems.TryGetValue(axe.GateTarget.Id, out var st) ? st : new Stem { ButtCm = axe.GateTarget.Cm, TopCm = axe.GateTarget.Cm, Len = axe.GateTarget.Len }) < 0f,
                () => axe.GateTarget != null ? axe.GateTarget.A + (axe.GateTarget.B - axe.GateTarget.A).normalized * 0.35f : pole.Mid, 40, n => cutN = n);
            axe.GateTarget = null;
            int pieces = 0, armful = 0, alone = 0, dragged = 0; float kgAll = 0f;
            foreach (var p in r.W.Pieces)
            {
                if (p.Id <= maxId || p.Kind == "twig" || p.Kind == "stick" || (p.Kind == "branch" && Mathf.Abs(p.Len - 1f) < 0.01f)) continue; // the crown's own snapped twigs, sticks, branches
                pieces++; kgAll += ArmfulSettings.KgOf(p); string c = CarryOf(r, p); if (c.StartsWith("armful")) armful++; else if (c == "dragged") dragged++; else alone++;
                Log($"(a) piece: {p.Kind} {p.Len:0.00} m, {p.Cm:0.0} cm, {ArmfulSettings.KgOf(p):0.00} kg -> {c}");
            }
            Log($"(a) the snag's pole gave {pieces} pieces ({kgAll:0.0} kg) in {cutN} swings ({axe.RoundsOff - r0} cuts): armful {armful}, alone {alone}, dragged {dragged}");
            Check("the thin snag's pole was cut (3 or more pieces)", pieces >= 3);
            Check("every piece of the snag is carried by hand (none dragged)", pieces > 0 && dragged == 0);
            yield return Shot("h1_a_snag_cut", "the snag felled and cut");

            // (b) an armful from the deadfall: sticks and twigs by F; the load after each
            var skip = new HashSet<WoodPiece>(); float tF = r.SceneS; recording = true;
            foreach (var kind in new[] { "stick", "stick", "stick", "stick", "twig", "twig", "twig", "twig" })
            {
                int had = r.Hands.Count;
                for (int tries = 0; tries < 3 && r.Hands.Count == had; tries++)
                {
                    var p = NearestLying(ns, kind, Body.position, skip); if (p == null) { Log($"KNOW no {kind} lying in the deadfall"); break; }
                    skip.Add(p); yield return FetchPiece(p);
                }
                Log($"(b) {kind}: arms {r.ArmLoad}/{A.budget}, {r.Hands.Count} pieces, {HandsKg(r):0.00} kg; arms \"{r.ArmWords()}\"");
            }
            int sticks = Held(r, "stick"), twigs = Held(r, "twig");
            Log($"(b) fetched {sticks} sticks + {twigs} twigs in {r.SceneS - tF:0} s; load {r.ArmLoad}/{A.budget}; fetches {fetches}, first aim missed {firstMiss}");
            Check("an armful of 6 or more light pieces in one go", r.Hands.Count >= 6);
            Check("the load counts by kind", r.ArmLoad == sticks * A.stickCost + twigs * A.twigCost);
            // a snag length that goes alone: refused onto the armful, with the reason said
            WoodPiece heavy = null; foreach (var p in r.W.Pieces) if (p.Id > maxId && !p.Held && ArmfulSettings.Live.CostOf(p) == 0 && ArmfulSettings.KgOf(p) <= r.handsMaxKg) { heavy = p; break; }
            if (heavy != null)
            {
                yield return Walk(heavy.Mid + (Body.position - heavy.Mid).normalized * 1.2f, 0.3f, 40f); yield return AimAt(heavy.Mid, 1.2f);
                int h = r.Hands.Count; yield return Tap(Key.F);
                Log($"(b) F on the {heavy.Kind} ({ArmfulSettings.KgOf(heavy):0.0} kg) with the armful: hands {h} -> {r.Hands.Count}; said \"{r.LastSay}\"");
                Check("a piece carried alone is refused onto the armful, with the reason said", r.Hands.Count == h && r.LastSay.Contains("alone"));
            }

            // (c) to the camp fire: hold Q lays the armful on it
            var fire = Biggest(r); var fm = fire != null ? fire.At : ns.Camp;
            Log($"(c) the camp fire before: {Fires(r)}");
            yield return Walk(StandAt(r, fm, 1.0f), 0.3f); yield return AimAt(fm, 1.0f);
            int n0 = r.Hands.Count, fed0 = r.Fed; keys.Add(Key.Q); yield return Ticks(Mathf.CeilToInt(A.allHoldS * 30f) + 6); keys.Remove(Key.Q); yield return Ticks(30);
            Log($"(c) hold Q with {n0} in the arms on the fire: fed {r.Fed - fed0}, left in the hands {r.Hands.Count}; said \"{r.LastSay}\"; {Lay(r, fm)}");
            Check("hold Q laid the whole armful on the fire", r.Fed - fed0 == n0 && r.Hands.Count == 0);
            yield return Shot("h1_c_laid", "the armful laid on the fire");
            float t1 = r.SceneS, peak = 0f; while (r.SceneS < t1 + 60f) { peak = Mathf.Max(peak, Biggest(r)?.Kw ?? 0f); AimStep(fm, 2f); yield return Ticks(1); if (Mathf.Abs(r.SceneS - t1 - 8f) < 0.02f) recording = false; }
            recording = false;
            Log($"(c) 60 s later: peak {peak:0.0} kW | {Fires(r)}");
            Check("the fire burns on after the armful (over 2 kW in 60 s)", peak > 2f);
            yield return Shot("h1_c_60s", "60 s after");
            Log($"clip: {clipN} frames in {Frames}");
            if (cb) cb.Hold = false;
        }
    }
}
