using System.Collections;
using System.Collections.Generic;
using GE.Survival.Fire;
using GE.Survival.Haul;
using Unity.Profiling;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.FireScene.EditorTools
{
    // FOREST-1: the camp at the edge of a dead-tree stand. GE.Survival.FireScene.EditorTools.ForestCheck.Run(): the stand as built
    // (distances, sizes, blows), stills, every tree felled (10+ trunks lying), frame cost before / after, a thin pole's numbers
    // (blows, kg, rounds, the burn of one round on a Steady fire). Every line starts FOREST; ends FOREST CHECK PASSED / FAILED.
    public static class ForestCheck
    {
        const string Stills = "../reports/playtest/2026-12-11_forest/";
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static bool running; static int errors, fails; static double t0;
        static readonly List<string> results = new List<string>();
        static FireRig R => Object.FindAnyObjectByType<FireRig>();

        public static void Run()
        {
            if (EditorApplication.isPlaying) { Debug.LogError("FOREST: stop Play first"); return; }
            running = true; errors = 0; fails = 0; results.Clear(); System.IO.Directory.CreateDirectory(Stills);
            Application.logMessageReceived += OnLog;
            EditorSceneManager.OpenScene(FireSceneTools.ScenePath);
            jobs.Clear(); jobs.Push(Take()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step; EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static void OnLog(string msg, string stack, LogType type) { if (type == LogType.Error || type == LogType.Exception) { errors++; if (errors < 4) results.Add("error: " + msg); } }
        static void Log(string s) { results.Add(s); Debug.Log("FOREST " + s); }
        static void Expect(bool ok, string what) { Log((ok ? "OK   " : "FAIL ") + what); if (!ok) fails++; }
        static void Done(bool ok)
        {
            running = false; EditorApplication.update -= Step; Application.logMessageReceived -= OnLog;
            foreach (var r in results) Debug.Log("FOREST result " + r);
            Debug.Log(ok && errors == 0 && fails == 0 ? "FOREST CHECK PASSED" : $"FOREST CHECK FAILED (errors {errors}, fails {fails})");
            EditorApplication.isPlaying = false;
        }
        static void Step()
        {
            if (!running) return;
            if (EditorApplication.timeSinceStartup - t0 > 900) { Log("timeout"); Done(false); return; }
            if (!EditorApplication.isPlaying || jobs.Count == 0) return;
            try { var top = jobs.Peek(); if (top.MoveNext()) { if (top.Current is IEnumerator inner) jobs.Push(inner); } else { jobs.Pop(); if (jobs.Count == 0) Done(true); } }
            catch (System.Exception e) { Log("exception: " + e); Done(false); }
        }
        static IEnumerator Frames(int n) { for (int k = 0; k < n; k++) yield return null; }

        static void Stand(FireRig r, Vector3 at, Vector3 face)
        {
            var g = r.One.Valley.Ground; var d = face - at; d.y = 0f;
            r.One.Move.Place(new Vector3(at.x, g.SurfaceHeight(at.x, at.z), at.z), Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg);
            var cam = r.One.Valley.Camera; if (cam) { cam.transform.position = at + Vector3.up * 1.7f - d.normalized * 0.5f; cam.transform.LookAt(face + Vector3.up * 1f); }
        }
        static void Shot(string name, Vector3 at, Vector3 lookAt)
        {
            var v = R.One.Valley; var cam = v.Camera.Cam; v.Camera.enabled = false; cam.transform.position = at; cam.transform.LookAt(lookAt);
            const int Wd = 1280, Ht = 720;
            var hide = v.Player.GetComponentsInChildren<Renderer>(); foreach (var h in hide) h.enabled = false;
            var rt = RenderTexture.GetTemporary(Wd, Ht, 24); var old = cam.targetTexture; cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
            foreach (var h in hide) h.enabled = true;
            var tex = new Texture2D(Wd, Ht, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, Wd, Ht), 0, 0); tex.Apply();
            RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt);
            System.IO.File.WriteAllBytes(Stills + name + ".png", tex.EncodeToPNG()); Object.DestroyImmediate(tex);
            v.Camera.enabled = true; Log("still " + name);
        }
        // main-thread and script time per frame, ms, over n frames
        static IEnumerator Cost(string what, int n, System.Action<double, double> got)
        {
            using var main = ProfilerRecorder.StartNew(ProfilerCategory.Internal, "Main Thread", n);
            using var scripts = ProfilerRecorder.StartNew(ProfilerCategory.Scripts, "BehaviourUpdate", n);
            yield return Frames(n + 2);
            double Avg(ProfilerRecorder p) { int c = p.Capacity < p.Count ? p.Capacity : p.Count; if (c == 0) return -1; double s = 0; var a = new List<ProfilerRecorderSample>(c); p.CopyTo(a); foreach (var x in a) s += x.Value; return s / a.Count * 1e-6; }
            double m = Avg(main), b = Avg(scripts); Log($"cost {what}: main thread {m:0.00} ms, scripts' Update {b:0.00} ms (avg of {n} frames)"); got(m, b);
        }

        static IEnumerator Take()
        {
            float give = Time.realtimeSinceStartup + 120f; while ((!R || !R.Ready || R.Trees.Count == 0) && Time.realtimeSinceStartup < give) yield return null;
            var r = R; if (!r || !r.Ready) { Log("Survival_Fire not ready"); Done(false); yield break; }
            var set = r.Settings; var fire = r.FirePos(r.Fires[0]); var fXZ = new Vector2(fire.x, fire.z);
            yield return Frames(30);

            // 1. the stand as built
            int thin = 0, thick = 0, snag = 0, lean = 0; float nearest = 1e9f, farthest = 0f;
            for (int k = 1; k < r.Trees.Count; k++)
            {
                var t = r.Trees[k]; var at = new Vector2(t.At.x, t.At.z); float d = Vector2.Distance(at, fXZ), nb = 1e9f;
                for (int j = 1; j < r.Trees.Count; j++) if (j != k) nb = Mathf.Min(nb, Vector2.Distance(at, new Vector2(r.Trees[j].At.x, r.Trees[j].At.z)));
                if (t.Snag) snag++; else if (t.Thin) thin++; else thick++; if (t.LeanDeg > 0f) lean++; nearest = Mathf.Min(nearest, d); farthest = Mathf.Max(farthest, d);
                float kg = GE.Survival.Haul.Trunk.Mass(t.Len, t.Dia * 0.5f, 360f, set.deadWet);
                Log($"tree {k}: {(t.Snag ? "snag" : t.Thin ? "thin pole" : "thick")} {t.Dia * 100f:0} cm x {t.Len:0.0} m{(t.LeanDeg > 0f ? $", leans {t.LeanDeg:0} deg" : "")}, {d:0.0} m from the fire, nearest tree {nb:0.0} m, {t.Blows} blows, about {kg:0} kg");
                Expect(nb >= set.forestGapM.x - 0.01f && nb <= set.forestGapM.y + 0.01f, $"tree {k}: its nearest neighbour {nb:0.0} m is within {set.forestGapM.x}-{set.forestGapM.y} m");
            }
            float farD = Vector2.Distance(new Vector2(r.TreeAt.x, r.TreeAt.z), fXZ);
            Expect(r.Trees.Count - 1 == set.forestTrees, $"{r.Trees.Count - 1} trees in the stand ({thin} thin, {thick} thick, {snag} snags, {lean} lean)");
            Expect(thin >= 0.6f * set.forestTrees && thick >= 1 && snag >= 1 && lean >= 2, "about 70% thin, 20% thick, 10% snags; two or three lean");
            Expect(r.Trees.Count > 1 && r.Trees[1].Thin && Mathf.Abs(Vector2.Distance(new Vector2(r.Trees[1].At.x, r.Trees[1].At.z), fXZ) - set.forestNearM) < 0.6f, $"the nearest is a thin pole {set.forestNearM} m from the fire");
            Expect(nearest >= set.forestClearM, $"none within {set.forestClearM} m of the fire (nearest {nearest:0.0} m), the farthest {farthest:0.0} m");
            Expect(farD > 35f, $"today's tree is still there, {farD:0.0} m off");

            var mid = Vector3.zero; for (int k = 1; k < r.Trees.Count; k++) mid += r.Trees[k].At; mid /= Mathf.Max(1, r.Trees.Count - 1);
            var back = (fire - mid); back.y = 0f; back.Normalize();
            Shot("01_camp_and_stand", fire + back * 6f + Vector3.up * 3f, mid + Vector3.up * 2f);
            Shot("02_stand_from_above", mid + back * 14f + Vector3.up * 16f, mid);
            // the director's two (reference: misty dead spruce): from the fire into the stand at eye height, and from inside back
            { var sd = Vector3.Cross(Vector3.up, back); Shot("04_into_the_stand_from_the_fire", fire + back * 1.5f + sd * 2.5f + Vector3.up * 1.7f, mid + Vector3.up * 2.5f);
              // inside the stand: the spot with the clearest first 8 m of sight back to the fire
              Vector3 best = mid; float bestGap = -1f;
              for (int q = 0; q < 40; q++)
              {
                  var c = mid + Quaternion.Euler(0f, q * 37f, 0f) * Vector3.forward * (0.5f + 0.1f * q); var toF = fire - c; toF.y = 0f; var dn = toF.normalized; float gap = 9f;
                  for (int k = 1; k < r.Trees.Count; k++) { var w = r.Trees[k].At - c; w.y = 0f; float al = Vector3.Dot(w, dn); if (al < 0f) { if (w.magnitude < 1f) gap = 0f; continue; } if (al > 8f) continue; gap = Mathf.Min(gap, (w - dn * al).magnitude); }
                  if (gap > bestGap) { bestGap = gap; best = c; }
              }
              Shot("05_from_inside_back_to_the_fire", best + Vector3.up * 1.7f, fire + Vector3.up * 0.8f); }

            double m0 = 0, s0 = 0; yield return Cost("all standing", 240, (a, b) => { m0 = a; s0 = b; });

            // 2. fell them all (the stand, then today's tree): every tree its own trunk
            for (int k = 1; k < r.Trees.Count; k++) yield return Fell(r, k, fire);
            yield return Fell(r, 0, fire);
            int lying = 0; foreach (var t in TrunkRig.All) if (t && t.Has) lying++;
            Expect(lying >= set.forestTrees + 1, $"{lying} trunks lying (the stand and today's)");
            yield return Frames(300); // let them settle in their grooves
            double m1 = 0, s1 = 0; yield return Cost("all felled and lying", 240, (a, b) => { m1 = a; s1 = b; });
            Log($"frame cost of {lying} lying trunks: main thread {m1 - m0:+0.00;-0.00} ms, scripts {s1 - s0:+0.00;-0.00} ms");
            Shot("03_stand_felled", mid + back * 14f + Vector3.up * 16f, mid);

            // 3. a thin pole's numbers
            var pole = r.Trees[1].Rig; var rules = pole.Rules;
            int rounds = Mathf.CeilToInt(pole.T.Length / rules.cutM - 1e-3f); float roundKg = pole.T.Kg * rules.cutM / pole.T.Length, roundDry = roundKg / (1f + pole.T.Wet);
            int logs = Mathf.Max(1, Mathf.CeilToInt(roundDry / Mathf.Max(0.1f, set.log.x) - 1e-3f));
            Log($"thin pole: {r.Trees[1].Dia * 100f:0} cm x {pole.T.Length:0.0} m, {pole.T.Kg:0.0} kg, {r.Trees[1].Blows} blows to fell; {rounds} rounds of {roundDry:0.00} kg dry ({TrunkRules.BlowsToCut(rules, pole.T.Radius)} blow(s) each = {rounds * TrunkRules.BlowsToCut(rules, pole.T.Radius)} blows), a round splits into {logs} log(s)");
            Expect(!TrunkRules.TooShortToCutInTwo(rules, pole.T.Length), "a pole can also be cut in two (lengths), not only rounds");
            // one pole round on a Steady fire (the scene's burn rules, calm, no snow under it), the fire tended (a log whenever it drops
            // under Steady), as the live start lights it: the game time until the round is gone; a split log and today's round beside it
            float dayS = Mathf.Max(1f, r.B.DayS);
            string BurnOf(string what, float kg, float cm, float wet)
            {
                var b = new Burn(Vector2.zero, true); var w = new FireWeather(1f); int m = 1;
                for (int k = 0; k < 6; k++) b.Add(FuelPiece.Wood(set.twig.x, set.twig.y, set.deadWet));
                for (int k = 0; k < set.liveLogs; k++) b.Add(FuelPiece.Wood(set.log.x, set.log.y, set.deadWet));
                var lit = b.Strike(r.B, ref m, w); for (int k = 0; k < 60; k++) b.Step(r.B, 1f, w);
                for (int k = 0; k < set.liveRounds; k++) b.Add(FuelPiece.Wood(set.round.x, set.round.y, set.deadWet));
                float tS = 0f; while (b.Size < FireSize.Steady && tS < 600f) { b.Step(r.B, 1f, w); tS += 1f; }
                float mark = cm + 0.0137f; b.Add(FuelPiece.Wood(kg, mark, wet)); float since = 0f, kw = 0f; int logs = 0;
                bool In() { foreach (var p in b.Pieces) if (Mathf.Abs(p.Cm - mark) < 0.001f && p.Kg > 0.005f) return true; return false; }
                while (In() && since < 3600f) { if (b.Size < FireSize.Steady) { b.Add(FuelPiece.Wood(set.log.x, set.log.y, set.deadWet)); logs++; for (int k = 0; k < 20 && In(); k++) { b.Step(r.B, 1f, w); since += 1f; kw += b.Kw; } continue; } b.Step(r.B, 1f, w); since += 1f; kw += b.Kw; }
                return $"{what} ({kg:0.00} kg, {cm:0} cm) on a Steady fire (lit: {lit}, Steady after {tS:0} s): gone in {since:0} s of play = {since / dayS * 24f * 60f:0} game minutes{(since >= 3600f ? " (NOT GONE in an hour)" : "")}; fire mean {kw / Mathf.Max(1f, since):0.0} kW, {logs} logs added to keep it Steady";
            }
            Log(BurnOf("one pole round", roundDry, r.Trees[1].Dia * 100f, pole.T.Wet));
            Log(BurnOf("a split log", set.log.x, set.log.y, set.deadWet));
            Log(BurnOf("a round of today's tree", set.round.x, set.round.y, set.deadWet));
            Log($"a whole pole as rounds: about {rounds * roundDry:0.0} kg dry; today's 7 m tree: {r.Trees[0].Rig.T.Kg:0} kg");
            // FOREST-1 Lead, one plain measure: a fire lit from twigs and logs only (no big rounds), fed only one whole pole: 4 rounds
            // at first, 4 more whenever it drops under Steady; real (play) seconds at Steady or above, from first Steady to the last
            // drop under it. A night is the clock's nightMin.
            {
                var b = new Burn(Vector2.zero, true); var w = new FireWeather(1f); int m = 1;
                for (int k = 0; k < 6; k++) b.Add(FuelPiece.Wood(set.twig.x, set.twig.y, set.deadWet));
                for (int k = 0; k < set.liveLogs; k++) b.Add(FuelPiece.Wood(set.log.x, set.log.y, set.deadWet));
                var lit = b.Strike(r.B, ref m, w); int left = rounds, fed = 0; float t = 0f, steadyS = 0f, firstS = -1f, lastS = 0f, kgIn = 0f;
                void Feed() { for (int k = 0; k < 4 && left > 0; k++) { b.Add(FuelPiece.Wood(roundDry, pole.T.Radius * 200f, pole.T.Wet)); left--; fed++; kgIn += roundDry; } }
                Feed();
                while (t < 7200f && (b.Alive || left > 0))
                {
                    if (b.Size < FireSize.Steady && left > 0 && firstS >= 0f) Feed();
                    b.Step(r.B, 1f, w); t += 1f;
                    if (b.Size >= FireSize.Steady) { steadyS += 1f; if (firstS < 0f) firstS = t; lastS = t; }
                    if (firstS < 0f && t > 300f && left > 0) Feed(); // never got to Steady on the first four: add the next
                    if (left == 0 && b.Size < FireSize.Steady && t > lastS + 60f) break;
                }
                var clock = Object.FindFirstObjectByType<GE.Survival.One.OneRig>(); float nightS = 600f;
                if (clock && clock.Clock != null) nightS = clock.Clock.S.nightMin * 60f;
                float poles = steadyS > 0f ? nightS / steadyS : float.PositiveInfinity;
                Log($"ONE POLE ON A FIRE (lit {lit}, {fed} rounds = {kgIn:0.0} kg dry, 4 at a time): Steady or above {steadyS / 60f:0.0} real min (first Steady at {firstS:0} s, last at {lastS:0} s); a night ({nightS / 60f:0} min) needs about {Mathf.Ceil(poles):0} poles");
            }
            yield return Frames(10);
        }
        static IEnumerator Fell(FireRig r, int k, Vector3 fire)
        {
            var t = r.Trees[k]; var v = t.At - fire; v.y = 0f; var side = Vector3.Cross(Vector3.up, v.normalized);
            // a trunk already lying in front of it takes the axe (it is looked at more): step round the tree, as he would
            for (int w = 0; w < 8 && !t.Down; w++)
            {
                var dv = Quaternion.Euler(0f, w * 45f, 0f) * -v.normalized; var at = t.At + dv * 1.4f + Vector3.Cross(Vector3.up, dv) * 0.3f;
                Stand(r, at, t.At); yield return Frames(3); int miss = 0;
                for (int q = 0; q < 60 && !t.Down && miss < 3; q++) { if (!r.Chop()) { miss++; Stand(r, at, t.At); yield return Frames(2); } yield return null; }
                if (w > 0 && t.Down) Log($"tree {k}: felled from the {w * 45} deg side (a lying trunk was in front)");
            }
            Expect(t.Down && t.Rig && t.Rig.Has, $"tree {k} felled in {t.Chops} blows ({t.Blows} by its size): {(t.Rig ? $"{t.Rig.T.Length:0.0} m, {t.Rig.T.Kg:0} kg" : "no trunk")}");
        }
    }
}
