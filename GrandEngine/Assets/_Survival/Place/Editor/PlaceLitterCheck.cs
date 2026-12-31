using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using GE.Survival.Camp;
using GE.Survival.CrashWatch;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.LoopScene.EditorTools;
using GE.Survival.One;
using GE.Survival.Terrain;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.Place.EditorTools
{
    // The litter under the dead trees in a real start of the forest (LITTER-BACK-1): what he takes stays away, is kept in the save and lies there again after the days. Needs land.biomes_by_land,1 and forest.litter_back,1 (or without it: as today) in the -mySwitches file.
    //   -executeMethod GE.Survival.Place.EditorTools.PlaceLitterCheck.RunAndQuit -pbOut <file> [-pbSeed n]
    // Forced by the check: he is carried (30 m/s, without the fall's hurt) and kept in health, a piece is taken by the wood's own WoodAsk without the key, and the days pass by moving the ground's play time.
    public static class PlaceLitterCheck
    {
        static string file; static int bad, lastF, seedWas; static double t0; static readonly Stack<IEnumerator> run = new Stack<IEnumerator>(); static readonly List<string> errors = new List<string>();
        static TerrainOne T; static OneRig O; static ColdBody cold;
        static string Arg(string n) { var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, n); return i >= 0 && i + 1 < a.Length ? a[i + 1] : null; }
        static void Say(string s) { Debug.Log("PLC " + s); File.AppendAllText(file, s + "\n"); }
        static void Check(bool ok, string s) { if (!ok) bad++; Say((ok ? "PASS " : "FAIL ") + s); }
        static void Heard(string m, string st, LogType t) { if (t == LogType.Error || t == LogType.Exception || t == LogType.Assert) errors.Add(m); }
        public static void RunAndQuit()
        {
            file = Path.GetFullPath(Arg("-pbOut")); File.Delete(file); var land = LoopSceneTools.Land(); seedWas = land.seed; land.seed = int.TryParse(Arg("-pbSeed"), out int sd) ? sd : 1; land.shape.valley.land12k = land.shape.valley.deadForest = true;
            Say($"=== seed {land.seed} ==="); Application.logMessageReceived += Heard; t0 = EditorApplication.timeSinceStartup; run.Push(All()); EditorApplication.update += Step; EditorApplication.delayCall += SleeperStart.Play;
        }
        static void Done()
        {
            EditorApplication.update -= Step; Application.logMessageReceived -= Heard; var land = LoopSceneTools.Land(); land.seed = seedWas; land.shape.valley.land12k = land.shape.valley.deadForest = false; SleeperStart.Set(false);
            Check(errors.Count == 0, $"no error in the log ({errors.Count})"); for (int k = 0; k < errors.Count && k < 8; k++) Say("  " + errors[k]); Say(bad == 0 ? "PASS" : $"{bad} red"); EditorApplication.Exit(bad == 0 ? 0 : 1);
        }
        static void Step()
        {
            if (EditorApplication.timeSinceStartup - t0 > 900) { Check(false, "timeout"); Done(); return; } if (!EditorApplication.isPlaying || Time.frameCount == lastF) return; lastF = Time.frameCount;
            if (cold) { cold.Health = 100f; }
            try { if (run.Count == 0) { Done(); return; } var e = run.Peek(); if (!e.MoveNext()) run.Pop(); else if (e.Current is IEnumerator inner) run.Push(inner); } catch (System.Exception x) { Check(false, "exception " + x); Done(); }
        }
        static IEnumerator Frames(int n) { for (int k = 0; k < n; k++) yield return null; }
        static Vector3 Me => T.Player.transform.position;
        static IEnumerator GoTo(Vector2 to, float stopM)
        {
            while (true)
            {
                var d = to - new Vector2(Me.x, Me.z); if (d.magnitude <= stopM) break; var p = new Vector2(Me.x, Me.z) + d.normalized * Mathf.Min(30f * Mathf.Min(Time.deltaTime, 0.05f), d.magnitude - stopM + 0.01f);
                T.Player.Teleport(new Vector3(p.x, T.Ground.SurfaceHeight(p.x, p.y) + 0.05f, p.y), Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg); yield return null;
            }
            yield return Frames(60);
        }
        static object Lit => ForestWood.I.Litter; static IDictionary Laid => (IDictionary)Lit.GetType().GetField("laid", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(Lit);
        static WoodPiece P(System.Array l, int i) { var d = l.GetValue(i); return d == null ? null : (WoodPiece)d.GetType().GetField("P").GetValue(d); }
        static WoodPiece P(Vector2Int c, int i) => Laid.Contains(c) ? P((System.Array)Laid[c], i) : null;
        static void Ask(WoodAsk k) => typeof(ForestWood).GetMethod("Ask", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(ForestWood.I, new object[] { k });
        static int Lying(Vector2Int c) { int n = 0; if (Laid.Contains(c)) foreach (var d in (System.Array)Laid[c]) if (d != null) n++; return n; }
        // every stick and kindling that really lies round a point, whoever laid it: a double shows here
        static int Wood(Vector2 at) { int n = 0; foreach (var q in Object.FindAnyObjectByType<GE.Survival.FireScene.WoodFireRig>().W.Pieces) if (!q.Held && (q.Kind == "stick" || q.Kind == "twig") && (V(q.Mid) - at).magnitude < 12f) n++; return n; }
        static int Own, Rest; // of the last Split
        // the same count by owner: a tree's litter, and the rest (the general scatter's, a moved one, or a double), and how many lie within 5 cm of another
        static string Split(Vector2 at)
        {
            var mine = new HashSet<WoodPiece>(); int trees = 0; foreach (DictionaryEntry e in Laid) { trees++; var l = (System.Array)e.Value; for (int i = 0; i < l.Length; i++) { var q = P(l, i); if (q != null) mine.Add(q); } }
            var all = new List<WoodPiece>(); foreach (var q in Object.FindAnyObjectByType<GE.Survival.FireScene.WoodFireRig>().W.Pieces) if (!q.Held && (q.Kind == "stick" || q.Kind == "twig") && (V(q.Mid) - at).magnitude < 12f) all.Add(q);
            var sc = Object.FindAnyObjectByType<LoopRig>() ? Object.FindAnyObjectByType<LoopRig>().TheScatter : null; var scat = new HashSet<WoodPiece>(); if (sc != null) foreach (var q in sc.Pieces) scat.Add(q);
            int own = 0, twin = 0, sp = 0; string rest = ""; var other = new List<WoodPiece>(); foreach (var q in all) { if (mine.Contains(q)) own++; else { other.Add(q); if (scat.Contains(q)) sp++; } foreach (var o in all) if (o != q && (V(o.A) - V(q.A)).magnitude < 0.05f && (V(o.B) - V(q.B)).magnitude < 0.05f) { twin++; break; } }
            other.Sort((a, b) => b.Id.CompareTo(a.Id)); for (int i = 0; i < other.Count && i < 20; i++) rest += $" {(scat.Contains(other[i]) ? "S " : "")}{other[i].Kind} {other[i].Id} ({other[i].Mid.x:0.0} {other[i].Mid.z:0.0});"; Own = own; Rest = other.Count;
            return $"{all.Count} within 12 m: {own} are a tree's litter, {all.Count - own} are not ({sp} of the general scatter since the last load, {(sc != null ? sc.Cells : 0)} of its cells made), {twin} lie on another; {trees} trees laid; {Dead(at)}; the newest of the others:{rest}";
        }
        // the wreck's own dead trees (FireScene/Night/Deadfall) keep wood under them too: how much they laid again, and how much of what they call theirs is still in the world
        static string Dead(Vector2 at)
        {
            var ns = Object.FindAnyObjectByType<NightScene>(); var f = ns ? ns.Fall : null; if (f == null) return "no deadfall"; var W = Object.FindAnyObjectByType<WoodFireRig>().W.Pieces; string o = "";
            foreach (var t in f.Trees) if ((V(t.At) - at).magnitude < 14f) { int here = 0, lies = 0; foreach (var q in t.Lying) if (W.Contains(q)) here++; foreach (var q in W) if (!q.Held && (q.Kind == "stick" || q.Kind == "twig") && (V(q.Mid) - V(t.At)).magnitude < t.Radius + 1f) lies++; o += $" ({t.At.x:0.0} {t.At.z:0.0}) keeps {t.CapAll}, calls {here} its own, {lies} sticks and twigs lie within {t.Radius + 1f:0} m, owed {t.Acc:0.0};"; }
            return $"deadfall: {f.Trees.Count} trees, {f.Made} laid, {f.Refilled} of them refills; near here{o}";
        }
        static Vector2 V(Vector3 a) => new Vector2(a.x, a.z);
        static IEnumerator All()
        {
            var black = typeof(CrashWatchRig).Assembly.GetType("GE.Survival.CrashWatch.CrashWatchRestart").GetProperty("BlackUp", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            while (!T || !T.Ready || (bool)black.GetValue(null) || !ForestWood.I || Lit == null || !DeadForestView.I) { if (!T) T = Object.FindAnyObjectByType<TerrainOne>(); yield return null; }
            O = Object.FindAnyObjectByType<OneRig>(); cold = Object.FindAnyObjectByType<ColdBody>(); foreach (var f in Object.FindObjectsByType<FallHurt>(FindObjectsSortMode.None)) Object.DestroyImmediate(f); yield return Frames(60);
            var g = T.Ground; double day = DayClock.CycleS(O.DaySettings.clock); bool on = ForestLitter.Back; Say($"the switch is {(on ? "on" : "off")}; back after {ForestLitter.BackDays} days of {day:0} s"); Check(TakenThings.InUse == on && TakenThings.Count == 0, $"the list is {(TakenThings.InUse ? "in use" : "not in use")} and empty");
            // a tree with three pieces or more, near where he wakes
            Vector2Int c = default; bool found = false; var start = V(Me); var trees = new List<ForestTree>();
            for (int k = 0; k < 40 && !found; k++)
            {
                if (k > 0) yield return GoTo(start + new Vector2(Mathf.Cos(k * 2.4f), Mathf.Sin(k * 2.4f)) * (12f * Mathf.Sqrt(k)), 2f); yield return Frames(90); float best = 1e9f;
                foreach (DictionaryEntry e in Laid) { var l = (System.Array)e.Value; int n = 0; for (int i = 0; i < l.Length; i++) if (P(l, i) != null) n++; if (n < 3 || n != l.Length) continue; float d = (V(P(l, 0).A) - V(Me)).magnitude; if (d < best && d < 15f) { best = d; c = (Vector2Int)e.Key; found = true; } }
            }
            Check(found, "a tree with three pieces or more under it"); if (!found) yield break; int all = Lying(c); var p0 = P(c, 0); var p1 = P(c, 1); var a0 = p0.A; var a1 = p1.A; var home = V(a0); var away = home + (home - V(T.StartSite)).normalized * 50f; string kind = p0.Kind;
            Say($"  {all} pieces under it, the first a {p0.Kind} of {p0.Len:0.00} m, {(home - start).magnitude:0} m from where he wakes"); IEnumerator Trip() { yield return GoTo(away, 1f); yield return Frames(60); Check(!Laid.Contains(c), "50 m away nothing lies there"); yield return GoTo(home, 1.5f); yield return Frames(90); }
            string before = Path.Combine(Path.GetDirectoryName(file), "plc_before.sav"), after = Path.Combine(Path.GetDirectoryName(file), "plc_after.sav");
            yield return GoTo(home, 1.5f); yield return Frames(60); int w0 = Wood(home); Say("  start: " + Split(home)); int own0 = Own, rest0 = Rest; Say($"  {w0} sticks and twigs lie within 12 m"); Say("  " + O.SaveDebug(before)); yield return Frames(5);
            Ask(WoodAsk.Take(p0)); yield return Frames(60); Check(Lying(c) == all - 1 && TakenThings.Count == (on ? 1 : 0), $"one taken: {Lying(c)} of {all} lie, {TakenThings.Count} on the list");
            yield return Trip(); Check(Lying(c) == all - 1 && P(c, 0) == null, $"back again: {Lying(c)} lie, the taken one does not");
            var q1 = P(c, 1); if (q1 != null) { Ask(WoodAsk.Put(q1, q1.A + Vector3.right * 1.5f, q1.B + Vector3.right * 1.5f, false, false)); yield return Frames(60); Check(TakenThings.Count == (on ? 2 : 0), $"another moved 1.5 m: {TakenThings.Count} on the list"); }
            if (on)
            {
                int w1 = Wood(home), n1 = TakenThings.Count; Say("  " + O.SaveDebug(after)); yield return Frames(5);
                Say("  " + O.LoadDebug(before)); yield return Frames(120); Check(TakenThings.Count == 0 || TakenThings.Count == 1 && P(c, 0) != null, $"the save from before: {TakenThings.Count} on the list, {Lying(c)} of {all} lie"); Check(P(c, 0) != null, "the taken one lies there again"); Check(Wood(home) == w0, $"none lies double after the load: {Wood(home)} within 12 m, {w0} at the save");
                Say("  " + O.LoadDebug(after)); yield return Frames(120); Check(TakenThings.Count == n1 && P(c, 0) == null, $"the save from after: {TakenThings.Count} on the list ({n1} at the save), {Lying(c)} lie, the taken one does not"); Check(Wood(home) == w1, $"none lies double after the load: {Wood(home)} within 12 m, {w1} at the save");
                // Coder 4's find: a tree 26 to 34 m from him has its wood lying, but after a load its notes wait until he comes; a second save must keep them
                yield return GoTo(away, 20f); int w2 = Wood(home); float dc = ((new Vector2(c.x, c.y) + new Vector2(0.5f, 0.5f)) * DeadForest.CellM - V(Me)).magnitude; Check(Laid.Contains(c) && dc > 26f && dc < 34f, $"he stands {dc:0.0} m from the tree and its wood still lies"); string far1 = Path.Combine(Path.GetDirectoryName(file), "plc_far1.sav"), far2 = Path.Combine(Path.GetDirectoryName(file), "plc_far2.sav");
                Say("  " + O.SaveDebug(far1)); yield return Frames(5); Say("  " + O.LoadDebug(far1)); yield return Frames(120); Check(!Laid.Contains(c) && Wood(home) == w2, $"loaded there: its wood lies ({Wood(home)}, {w2} before) and its notes wait");
                Say("  " + O.SaveDebug(far2)); yield return Frames(5); Say("  " + O.LoadDebug(far2)); yield return Frames(120); yield return GoTo(home, 1.5f); yield return Frames(120);
                Check(Wood(home) == w1, $"save, load, save, load, then up to the tree: {Wood(home)} within 12 m, {w1} when he last stood here"); Say("  after the four: " + Split(home)); Check(P(c, 0) == null && TakenThings.Count == n1, $"the taken one is still away, {TakenThings.Count} on the list");
            }
            else
            {
                // the switch off, the same two saves and loads and the same walk: what today's game does to the wood by itself
                yield return GoTo(away, 20f); string o1 = Path.Combine(Path.GetDirectoryName(file), "plc_off.sav"); for (int k = 0; k < 2; k++) { Say("  " + O.SaveDebug(o1)); yield return Frames(5); Say("  " + O.LoadDebug(o1)); yield return Frames(120); }
                yield return GoTo(home, 1.5f); yield return Frames(120); Say("  after two saves and loads: " + Split(home)); yield return Trip(); Say("  and once away and back, no day passed: " + Split(home));
            }
            if (on) { yield return Trip(); Say("  once away and back, no day passed: " + Split(home)); }
            g = T.Ground; g.PlayTime += 19 * day; yield return Frames(30); yield return Trip(); Check(P(c, 0) == null, "after 19 days: not there"); Say("  19 days: " + Split(home));
            g.PlayTime += 1.2 * day; yield return Frames(120); Check(P(c, 0) == null, "after 20 days, while he stands there: nothing appears before his eyes"); yield return Trip(); var b0 = P(c, 0); Say("  20 days: " + Split(home));
            if (on) { Check(b0 != null && b0.Kind == kind && (V(b0.A) - V(a0)).magnitude < 0.3f, $"away and back after 20 days: it lies there, {(b0 != null ? (V(b0.A) - V(a0)).magnitude : -1f):0.00} m from its place"); Check(P(c, 1) == null, "the moved one still lies beside it: no second one is laid"); Check(Own == own0 - 1, $"the trees' litter is as at the start but for the moved one: {Own} within 12 m, {own0} then"); Say($"  wood that is not the litter's: {Rest}, {rest0} at the start and the moved one"); }
            else Check(b0 == null, "off, as today: it does not come back");
        }
    }
}
