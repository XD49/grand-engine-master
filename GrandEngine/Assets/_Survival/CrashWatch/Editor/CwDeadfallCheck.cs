using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using GE.Survival.Camp;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.LoopScene.EditorTools;
using GE.Survival.One;
using GE.Survival.Terrain;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.CrashWatch.EditorTools
{
    // DEADFALL-1: the wood under the dead trees by the wreck through saves, loads and walks, in a real start. A tree keeps its cap (CapAll); nothing may be laid twice.
    //   -executeMethod GE.Survival.CrashWatch.EditorTools.CwDeadfallCheck.RunAndQuit -pbOut <file> [-pbSeed n] [-pbFill: only how far a tree fills] [-pbOld: only the save with no notes from the trees]
    // With forest.wreck_spread on (LESS-WOOD-1) a tree's wood is what the tree counts as its own, all wood round his wake place is counted beside it, and every piece's place is looked at.
    // -pbOld then lays the first wood with the switch off, as an old save has it, and turns it on for the load: what lay there may not move.
    // Forced by the check: he is carried and kept in health, the clock is moved on in steps of a minute, two pieces are taken out of the fire model as a hand does.
    public static class CwDeadfallCheck
    {
        static string file; static int bad, lastF, seedWas; static double t0; static readonly Stack<IEnumerator> run = new Stack<IEnumerator>(); static readonly List<string> errors = new List<string>();
        static TerrainOne T; static OneRig O; static ColdBody cold;
        static string Arg(string n) { var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, n); return i >= 0 && i + 1 < a.Length ? a[i + 1] : null; }
        static void Say(string s) { Debug.Log("DFC " + s); File.AppendAllText(file, s + "\n"); }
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
            if (EditorApplication.timeSinceStartup - t0 > 1500) { Check(false, "timeout"); Done(); return; } if (!EditorApplication.isPlaying || Time.frameCount == lastF) return; lastF = Time.frameCount;
            if (cold) { cold.Health = 100f; } if (spread == null && Deadfall.Spread != null) spread = Deadfall.SpreadOn; if (oldWay && spread == true && !loadedOn) Deadfall.SpreadOn = false; Watch();
            try { if (run.Count == 0) { Done(); return; } var e = run.Peek(); if (!e.MoveNext()) run.Pop(); else if (e.Current is IEnumerator inner) run.Push(inner); } catch (System.Exception x) { Check(false, "exception " + x); Done(); }
        }
        // by the piece's own number, which a load keeps: where it lay when it was first seen, the frame it was laid: afterwards it may settle or roll, and that is the wood's own way (the director, 31 Dec)
        static readonly Dictionary<int, (Vector3 A, Vector3 B)> first = new Dictionary<int, (Vector3, Vector3)>();
        static void Watch() { if (N && N.Fall != null && Wide) foreach (var t in N.Fall.Trees) foreach (var p in t.Lying) if (!first.ContainsKey(p.Id)) first[p.Id] = (p.A, p.B); }
        static IEnumerator Frames(int n) { for (int k = 0; k < n; k++) yield return null; }
        static Vector3 Me => T.Player.transform.position;
        static IEnumerator GoTo(Vector2 to, float stopM)
        {
            float left = float.MaxValue; int stuck = 0; // something solid at the spot can hold him off it: after 300 frames no nearer he stays where he is, and it is said
            while (true)
            {
                var d = to - new Vector2(Me.x, Me.z); if (d.magnitude <= stopM) break; if (d.magnitude < left - 0.02f) { left = d.magnitude; stuck = 0; } else if (++stuck > 300) { string w = $"held {d.magnitude:0.00} m from the spot he is carried to ({to.x:0.0}, {to.y:0.0})"; if (d.magnitude > 3f) Check(false, w); else Say("  " + w); break; } var p = new Vector2(Me.x, Me.z) + d.normalized * Mathf.Min(30f * Mathf.Min(Time.deltaTime, 0.05f), d.magnitude - stopM + 0.01f);
                T.Player.Teleport(new Vector3(p.x, T.Ground.SurfaceHeight(p.x, p.y) + 0.05f, p.y), Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg); yield return null;
            }
            yield return Frames(60);
        }
        static WoodFireRig W; static NightScene N; static string sav; static bool? spread; static bool loadedOn; static readonly bool oldWay = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-pbOld") >= 0; static bool Wide => spread == true;
        static float Dist(Vector3 a, Vector3 b) => new Vector2(a.x - b.x, a.z - b.z).magnitude;
        static int Lie(Deadfall.Tree t) { if (Wide) return t.Lying.FindAll(q => !q.Held && W.W.Pieces.Contains(q)).Count; return Under(t); }
        static int Under(Deadfall.Tree t) { int n = 0; foreach (var p in W.W.Pieces) if (!p.Held && (p.Kind == "twig" || p.Kind == "stick") && Dist(p.Mid, t.At) <= t.Radius + 1f) n++; return n; }
        static int Around(Vector3 at) { int n = 0; foreach (var p in W.W.Pieces) if (!p.Held && (p.Kind == "twig" || p.Kind == "stick") && Dist(p.Mid, at) <= RoundM) n++; return n; }
        static float RoundM => Wide ? 20f : 12f;
        static string Of(List<Deadfall.Tree> l) { string s = ""; foreach (var t in l) s += $" {Lie(t)}"; return s; }
        static IEnumerator Turn() { yield return Frames(200); Say("  " + O.SaveDebug(sav)); yield return Frames(5); Say("  " + O.LoadDebug(sav)); yield return Frames(200); }
        static IEnumerator Clock(float s) { float cyc = DayClock.CycleS(O.DaySettings.clock); while (s > 0f) { float d = Mathf.Min(60f, s); s -= d; O.Clock.Set(Mathf.Repeat(O.Clock.T + d, cyc)); yield return null; } }
        // a save as the game made it before the trees left notes in it: what they write is taken out again
        static void Strip(GE.Survival.Core.GroundData.Page page, int i0, int j0) { if (page.Extra != null) page.Extra.Remove(Deadfall.PageKey); }
        static IEnumerator OldTurn() { yield return Frames(200); T.Ground.PageExported += Strip; string a = O.SaveDebug(sav); T.Ground.PageExported -= Strip; Say("  no notes: " + a); yield return Frames(5); if (Wide) { loadedOn = true; Deadfall.SpreadOn = true; } Say("  " + O.LoadDebug(sav)); yield return Frames(200); }
        // an old save: a tree takes the sticks and twigs under it for its own, lays none on top, and nothing goes
        static IEnumerator Old(List<Deadfall.Tree> near, int[] was, Vector2 home, Vector2 far, float cyc)
        {
            bool Same() { for (int k = 0; k < was.Length; k++) if (Lie(near[k]) != was[k]) return false; return true; }
            if (Wide) for (int k = 0; k < was.Length; k++) was[k] = Under(near[k]); // what the old way laid under it, a neighbour's piece too: that is what a tree of an old save takes for its own
            Deadfall.Tree fresh = null; foreach (var t in N.Fall.Trees) if (!t.Real && !t.Felled && Lie(t) == 0 && T.Ground.Contains(t.At.x, t.At.z) && (fresh == null || Dist(t.At, Me) < Dist(fresh.At, Me))) fresh = t;
            var lay = new Dictionary<int, Vector3>(); foreach (var p in W.W.Pieces) if ((p.Kind == "twig" || p.Kind == "stick") && !p.Held && Dist(p.Mid, Me) < 20f) lay[p.Id] = p.Mid;
            yield return OldTurn(); if (Wide) { int gone = 0, seen = 0; float most = 0f; var now = new Dictionary<int, Vector3>(); foreach (var p in W.W.Pieces) now[p.Id] = p.Mid; foreach (var kv in lay) if (now.TryGetValue(kv.Key, out var q)) { seen++; most = Mathf.Max(most, (q - kv.Value).magnitude); } else gone++; Check(seen > 0 && most < 0.5f, $"the wood of the old save, laid with the switch off and loaded with it on: {seen} pieces within 20 m were not laid anew, the most one settled is {most * 100f:0.0} cm; {gone} have another number now"); }
            Check(Same(), $"an old save, no notes from the trees:{Of(near)} lie under them (before: {string.Join(" ", was)})");
            yield return GoTo(far, 1f); yield return Clock(cyc * 12f); yield return Frames(200); yield return GoTo(home, 1f); yield return Frames(100); Check(Same(), $"  and after 12 days 60 m away:{Of(near)}");
            var n = near[0]; int full = Lie(n), took = 0; for (int k = W.W.Pieces.Count - 1; k >= 0 && took < 2; k--) { var p = W.W.Pieces[k]; if (n.Lying.Contains(p)) { W.W.Pieces.RemoveAt(k); took++; } }
            yield return OldTurn(); Check(took == 2 && Lie(n) == full - 2, $"  two taken, then an old save again: {Lie(n)} of {full} lie there, none laid at once"); yield return GoTo(far, 1f); yield return Clock(cyc * 12f); yield return Frames(200); yield return GoTo(home, 1f); yield return Frames(100); Check(Lie(n) >= full - 1 && Lie(n) <= full, $"  and 12 days later: {Lie(n)} of {full}");
            if (fresh == null) Say("  no tree he never came near stands on the ground that is here: that case did not run");
            else { var to = new Vector2(fresh.At.x, fresh.At.z); yield return GoTo(to + (home - to).normalized * 4f, 1f); yield return Frames(100); Check(Lie(fresh) >= fresh.CapAll && Lie(fresh) <= fresh.CapAll + 4, $"  a tree he had never come near still lays its first {fresh.CapAll}: {Lie(fresh)} lie there"); yield return GoTo(home, 1f); }
        }
        // LESS-WOOD-1: where the wood of the wreck's trees lies, measured from the pieces as they lie now
        static void Places()
        {
            var bodies = new List<Deadfall.Trunk>(); int gone = 0, heaps = 0, trees = 0, all = 0, inTrunk = 0, wet = 0, roof = 0, hot = 0, far = 0, off = 0, owed = 0, over = 0, most = 0, mostT = 0; string where = ""; int rolled = 0; var g = T.Ground;
            foreach (var t in N.Fall.Trees)
            {
                if (t.Felled || t.Stand == null || t.Stand.Go == null) { gone++; heaps += t.Lying.Count; continue; } if (!t.Real) continue; trees++; owed += t.CapAll - t.Lying.Count; int sticks = 0, twigs = 0; bodies.Clear(); if (Deadfall.ForestTrunks != null) Deadfall.ForestTrunks(new Vector2(t.At.x, t.At.z), 10f, bodies);
                foreach (var o in N.Fall.Trees) if (!o.Felled && Dist(o.At, t.At) < 12f) bodies.Add(new Deadfall.Trunk { A = new Vector2(o.At.x, o.At.z), B = new Vector2(o.At.x, o.At.z), R = o.Stand.ButtCm * 0.005f * GE.Survival.Core.SizeLook.Wood });
                foreach (var p in t.Lying)
                {
                    all++; var m = new Vector2(p.Mid.x, p.Mid.z); float d = Dist(p.Mid, t.At); if (p.Kind == "stick" && d < Deadfall.Spread.nearM) sticks++; if (p.Kind == "twig" && d < Deadfall.Spread.nearM) twigs++; if (d > Deadfall.Far + 0.3f) far++;
                    bool bad = false, now = false; var laid = first.TryGetValue(p.Id, out var l0) ? l0 : (p.A, p.B); foreach (var b in bodies) for (int k = 0; k <= 4; k++) { var q = Vector3.Lerp(laid.Item1, laid.Item2, k / 4f); if (Deadfall.FromLine(new Vector2(q.x, q.z), b.A, b.B) < b.R) bad = true; q = Vector3.Lerp(p.A, p.B, k / 4f); if (Deadfall.FromLine(new Vector2(q.x, q.z), b.A, b.B) < b.R) now = true; } if (now && !bad) rolled++; if (bad) { inTrunk++; where += $" trunk({m.x:0.0},{m.y:0.0})"; }
                    if (!g.Contains(m.x, m.y)) { off++; continue; } g.Nearest(m.x, m.y, out int i, out int j); if (g.WaterAt(i, j) > GE.Survival.Core.GroundData.NoWater * 0.5f || g.IceAt(i, j) > 0f) { wet++; where += $" water({m.x:0.0},{m.y:0.0})"; }
                    foreach (var h in Physics.RaycastAll(new Vector3(m.x, g.SurfaceHeight(m.x, m.y) + 30.3f, m.y), Vector3.down, 30f, ~0, QueryTriggerInteraction.Ignore)) if (h.collider.name != "body keep-out" && !h.collider.GetComponentInParent<CharacterController>()) { roof++; where += $" {h.collider.name}({m.x:0.0},{m.y:0.0})"; break; }
                    foreach (var f in W.W.Pieces) if (f != p && f.AnyHot && !f.Held && Dist(f.Mid, p.Mid) < 1.2f) { hot++; where += $" fire({m.x:0.0},{m.y:0.0})"; break; }
                }
                if (sticks > Deadfall.Spread.sticksUnder || (Deadfall.Spread.twigsUnder > 0f && twigs > Deadfall.Spread.twigsUnder)) over++; most = Mathf.Max(most, sticks); mostT = Mathf.Max(mostT, twigs);
            }
            Check(trees > 0 && over == 0, $"{trees} trees have laid their wood, {all} pieces: at most {most} sticks and {mostT} twigs lie within {Deadfall.Spread.nearM:0.0} m of their own trunk, {over} trees have more than {Deadfall.Spread.sticksUnder:0} sticks or {Deadfall.Spread.twigsUnder:0} twigs"); Check(far == 0, $"  none farther than {Deadfall.Far:0.0} m from its tree: {far}");
            Check(inTrunk + wet + roof + hot == 0, $"  laid in a trunk {inTrunk} ({rolled} settled against one afterwards), in water or on ice {wet}, under or in something solid (the hull, a bank, a rock) {roof}, at a fire {hot}{where}"); Check(heaps == 0, $"  {gone} trees were taken away by the crash; {heaps} pieces lie at their places"); Say($"  no room was found for {owed} pieces (they come as a refill does); {off} lie on ground that is put away");
        }
        static IEnumerator All()
        {
            var black = typeof(CrashWatchRig).Assembly.GetType("GE.Survival.CrashWatch.CrashWatchRestart").GetProperty("BlackUp", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            while (!T || !T.Ready || (bool)black.GetValue(null) || !CrashWatchPatrol.I || !CrashWatchRig.I || !CrashWatchRig.I.HullNightLaid || !N || N.Fall == null) { if (!T) T = Object.FindAnyObjectByType<TerrainOne>(); if (!N) N = Object.FindAnyObjectByType<NightScene>(); yield return null; }
            O = Object.FindAnyObjectByType<OneRig>(); cold = Object.FindAnyObjectByType<ColdBody>(); foreach (var f in Object.FindObjectsByType<FallHurt>(FindObjectsSortMode.None)) Object.DestroyImmediate(f); W = N.GetComponent<WoodFireRig>(); CrashWatchPatrol.ProbeHold = true; sav = Path.ChangeExtension(file, null) + ".sav"; yield return Frames(300);
            var home = new Vector2(Me.x, Me.z); var wake = Me; var far = new Vector2(home.x, home.y - 60f); float cyc = DayClock.CycleS(O.DaySettings.clock);
            var near = new List<Deadfall.Tree>(); foreach (var t in N.Fall.Trees) if (t.Real && !t.Felled && Dist(t.At, wake) < 40f) near.Add(t); near.Sort((a, b) => Dist(a.At, wake).CompareTo(Dist(b.At, wake))); if (near.Count > 5) near.RemoveRange(5, near.Count - 5);
            Check(near.Count > 1, $"{near.Count} dead trees by the wreck are looked at, of {N.Fall.Trees.Count}; each keeps {(near.Count > 0 ? near[0].CapAll : 0)}; lying under them:{Of(near)}"); if (near.Count < 2) yield break; var was = new int[near.Count]; for (int k = 0; k < was.Length; k++) was[k] = Lie(near[k]);
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-pbFill") >= 0)
            {
                // no load at all, only so far off that the wreck's ground is put away
                yield return GoTo(home + new Vector2(0f, -400f), 1f); bool left = !T.Ground.Contains(home.x, home.y); yield return Clock(cyc * 12f); yield return GoTo(far, 1f); yield return Clock(cyc * 12f); yield return Frames(200); yield return GoTo(home, 1f); yield return Frames(100); Say($"  no load, 12 days 400 m away (the wreck's ground {(left ? "was put away" : "stayed")}) and 12 days 60 m away:{Of(near)} lie under them (at the start: {string.Join(" ", was)})");
                for (int n = 0; n <= 3; n++) { if (n > 0) yield return Turn(); yield return GoTo(far, 1f); yield return Clock(cyc * 12f); yield return Frames(200); yield return GoTo(home, 1f); yield return Frames(100); Say($"  after {n} loads, each with 12 days away from the trees:{Of(near)} lie under them (at the start: {string.Join(" ", was)})"); }
                yield break;
            }
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-pbOld") >= 0) { yield return Old(near, was, home, far, cyc); yield break; }
            bool Same(int[] want) { for (int k = 0; k < want.Length; k++) if (Lie(near[k]) != want[k]) return false; return true; }
            if (Wide) Places();
            // 1: two saves and loads, away and back
            yield return GoTo(home, 1f); int all = Around(wake); yield return Turn(); yield return Turn(); Check(Same(was), $"after save, load, save, load:{Of(near)}, {Around(wake)} pieces within {RoundM:0} m (before: {all})");
            yield return GoTo(far, 1f); yield return GoTo(home, 1f); Check(Same(was) && Around(wake) == all, $"and away 60 m and back:{Of(near)}, {Around(wake)} pieces within {RoundM:0} m");
            // 2: so far that the ground is put away
            yield return GoTo(home + new Vector2(0f, -400f), 1f); Say($"  400 m away; the window {(T.Ground.Contains(home.x, home.y) ? "still holds" : "has left")} the wreck's ground"); yield return Frames(300); yield return GoTo(home, 1f); yield return Frames(100); Check(Same(was), $"400 m away and back:{Of(near)}");
            // 3: what he takes comes back at its own pace, a load in between or not: perDay a day, one piece after a third of a day
            for (int way = 0; way < 3; way++)
            {
                var t = near[0]; int full = Lie(t); int took = 0; for (int k = W.W.Pieces.Count - 1; k >= 0 && took < 2; k--) { var p = W.W.Pieces[k]; if (t.Lying.Contains(p)) { W.W.Pieces.RemoveAt(k); took++; } }
                yield return Frames(5); string name = way == 0 ? "no load" : way == 1 ? "save and load half way to the first piece" : "400 m away for more than half of the wait"; int less = Lie(t); float one = cyc / N.Settings.deadfall.perDay, acc0 = t.Acc; float t0 = O.Clock.T, sum = 0f, last = O.Clock.T; int back = 0; float first = -1f, second = -1f;
                void Tock() { float d = Mathf.Repeat(O.Clock.T - last, cyc); last = O.Clock.T; sum += d; }
                yield return GoTo(way == 2 ? home + new Vector2(0f, -400f) : far, 1f); Tock(); bool did = false;
                while (sum < one * 2.6f && back < 2)
                {
                    if (!did && way == 1 && sum > one * 0.5f) { did = true; Tock(); string a = O.SaveDebug(sav); yield return null; yield return null; O.LoadDebug(sav); last = O.Clock.T; yield return Frames(3); }
                    if (!did && way == 2 && sum > one * 0.6f) { did = true; yield return GoTo(far, 1f); }
                    O.Clock.Set(Mathf.Repeat(O.Clock.T + one / 60f, cyc)); yield return null; yield return null; Tock(); int now = Lie(t); if (now > less + back) { back = now - less; if (first < 0f) first = sum; if (back > 1 && second < 0f) second = sum; }
                }
                Check(took == 2 && Mathf.Abs(first / one - 1f) < 0.08f && Mathf.Abs(second / one - 2f) < 0.12f, $"two of {full} taken, {name}: the first is back after {first / one:0.00} of the {one:0} s a piece takes, the second after {second / one:0.00}; {Lie(t)} lie there");
                yield return Clock(one * 0.5f); Check(Lie(t) == full, $"  and no more than before: {Lie(t)} of {full}"); yield return GoTo(home, 1f);
            }
            if (Wide) { Say("  after all the walks, loads and refills:"); Places(); }
            CrashWatchPatrol.ProbeHold = false;
        }
    }
}
