using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using GE.Survival.Camp;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Kept;
using GE.Survival.Loop.EditorTools;
using GE.Survival.LoopScene.EditorTools;
using GE.Survival.One;
using GE.Survival.Terrain;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.CrashWatch.EditorTools
{
    // TREE-HARM-1 part 1: a felled forest tree and a notched one through a save, a RESTART of the game's scene and a load, in the real start.
    //   -executeMethod GE.Survival.CrashWatch.EditorTools.CwTreeKeptCheck.RunAndQuit -pbOut <file> [-pbSeed n] -mySwitches <file with kept.store,1 and tree.kept,1; or with both 0>
    // With tree.kept off it is the PROOF OF THE FAULT: it passes when the felled tree stands again beside its own wood. With it on, that must not happen.
    // Forced by the check: he is carried (30 m/s) and kept in health; the axe's strokes are given to the tree by the axe's own Hit, without the key.
    public static class CwTreeKeptCheck
    {
        static string file; static int bad, lastF, seedWas; static double t0; static readonly Stack<IEnumerator> run = new Stack<IEnumerator>(); static readonly List<string> errors = new List<string>();
        static TerrainOne T; static OneRig O; static ColdBody cold; static WoodAxe axe; static WoodFireRig W;
        static string Arg(string n) { var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, n); return i >= 0 && i + 1 < a.Length ? a[i + 1] : null; }
        static void Say(string s) { Debug.Log("TKC " + s); File.AppendAllText(file, s + "\n"); }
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
            if (EditorApplication.timeSinceStartup - t0 > 2400) { Check(false, "timeout"); Done(); return; } if (!EditorApplication.isPlaying || Time.frameCount == lastF) return; lastF = Time.frameCount;
            if (cold) cold.Health = 100f;
            try { if (run.Count == 0) { Done(); return; } var e = run.Peek(); if (!e.MoveNext()) run.Pop(); else if (e.Current is IEnumerator inner) run.Push(inner); } catch (System.Exception x) { Check(false, "exception " + x); Done(); }
        }
        static IEnumerator Frames(int n) { for (int k = 0; k < n; k++) yield return null; }
        static Vector3 Me => T.Player.transform.position; static Vector2 V(Vector3 a) => new Vector2(a.x, a.z);
        static IEnumerator GoTo(Vector2 to, float stopM)
        {
            float left = float.MaxValue; int stuck = 0;
            while (true)
            {
                var d = to - V(Me); if (d.magnitude <= stopM) break; if (d.magnitude < left - 0.02f) { left = d.magnitude; stuck = 0; } else if (++stuck > 300) { Say($"  held {d.magnitude:0.0} m from ({to.x:0.0}, {to.y:0.0})"); break; }
                var p = V(Me) + d.normalized * Mathf.Min(30f * Mathf.Min(Time.deltaTime, 0.05f), d.magnitude - stopM + 0.01f); T.Player.Teleport(new Vector3(p.x, T.Ground.SurfaceHeight(p.x, p.y) + 0.05f, p.y), Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg); yield return null;
            }
            yield return Frames(90);
        }
        // the world is up: the first start, or after a restart (everything of the old scene is gone)
        static IEnumerator Up()
        {
            T = null; double w0 = EditorApplication.timeSinceStartup; yield return Frames(10);
            while (!T || !T.Ready || CrashWatchRestart.BlackUp || !ForestWood.I || !DeadForestView.I || DeadForestView.I.Forest == null || !CrashWatchRig.I || !CrashWatchRig.I.HullNightLaid || !CrashWatchPatrol.I) { if (!T) T = Object.FindAnyObjectByType<TerrainOne>(); if (EditorApplication.timeSinceStartup - w0 > 500) { Check(false, "the world did not come up"); Done(); yield break; } yield return null; }
            O = Object.FindAnyObjectByType<OneRig>(); cold = Object.FindAnyObjectByType<ColdBody>(); axe = Object.FindAnyObjectByType<WoodAxe>(); W = Object.FindAnyObjectByType<WoodFireRig>(); foreach (var f in Object.FindObjectsByType<FallHurt>(FindObjectsSortMode.None)) Object.DestroyImmediate(f); CrashWatchPatrol.ProbeHold = true; yield return Frames(120);
        }
        static IEnumerator Restart() { int n = CrashWatchRestart.Count; Check(CrashWatchRestart.Go("the tree check"), "the game's scene is loaded again (as Alt+R)"); while (CrashWatchRestart.Count == n || CrashWatchRestart.Busy) yield return null; yield return Up(); }
        static WoodAxe.Standing Stands(Vector2 at) { foreach (var s in ForestWood.I.Standing) if (s.Go && (V(s.At) - at).magnitude < 0.05f) return s; return null; }
        static bool Drawn(Vector2 at) { var h = (HashSet<Vector2Int>)typeof(DeadForestView).GetField("hidden", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(DeadForestView.I); return !h.Contains(DeadForest.CellOf(at.x, at.y)); }
        static int Trunks(Vector2 at, float r) { int n = 0; foreach (var q in W.W.Pieces) if (!q.Held && q.Kind != "stick" && q.Kind != "twig" && (V(q.Mid) - at).magnitude < r) n++; return n; }
        // the heavy wood only: the sticks under a tree are laid again after a load by a rule of their own (forest.litter_back)
        static float Kg(Vector2 at, float r) { float n = 0; foreach (var q in W.W.Pieces) if (!q.Held && q.Kind != "stick" && q.Kind != "twig" && (V(q.Mid) - at).magnitude < r) n += q.Kg; return n; }
        static void Hit(WoodAxe.Standing t) { axe.GateTree = t; axe.Hit(t.At + Vector3.up); axe.GateTree = null; }
        static string Is(Vector2 at) { var s = Stands(at); return s != null ? $"stands as the axe's tree with {s.Swings} of {s.Need} strokes" : Drawn(at) ? "is drawn in the forest" : "is gone"; }

        static IEnumerator All()
        {
            yield return Up(); bool on = KeptTrees.On; Say($"tree.kept is {(on ? "on" : "off")}, kept.store is {(KeptWorld.On ? "on" : "off")}"); if (on) Check(KeptWorld.On, "tree.kept has its store");
            string dir = Path.GetDirectoryName(file), before = Path.Combine(dir, "tkc_before.sav"), after = Path.Combine(dir, "tkc_after.sav"), again = Path.Combine(dir, "tkc_again.sav");
            // two whole trees of the forest near each other, thick enough for a notch
            WoodAxe.Standing a = null, b = null; var start = V(Me);
            for (int k = 0; k < 60 && b == null; k++)
            {
                if (k > 0) yield return GoTo(start + new Vector2(Mathf.Cos(k * 2.4f), Mathf.Sin(k * 2.4f)) * (12f * Mathf.Sqrt(k)), 2f); a = b = null;
                foreach (var s in ForestWood.I.Standing) if (s.Go && !s.Falling && s.Swings == 0 && s.Need >= 4 && s.H > 2f && (V(s.At) - V(Me)).magnitude < 14f) { if (a == null) a = s; else if ((V(s.At) - V(a.At)).magnitude > 3f) { b = s; break; } }
            }
            Check(b != null, "two whole trees of the forest near each other"); if (b == null) yield break; var A = V(a.At); var B = V(b.At); int needB = b.Need; Say($"  A: {a.ButtCm:0.0} cm, {a.Need} strokes, at ({A.x:0.0}, {A.y:0.0}); B: {b.ButtCm:0.0} cm, {needB} strokes, at ({B.x:0.0}, {B.y:0.0})");
            // a fallen trunk of the forest that lies by him, if there is one
            ForestTree fallen = default; bool haveF = false; foreach (var t in DeadForestView.I.Forest.Near(Me.x, Me.z, 14f)) if (t.Kind == ForestTreeKind.Fallen && !t.Burnt) { fallen = t; haveF = true; break; }
            yield return GoTo((A + B) * 0.5f, 2f); var here = V(Me); float rA = a.H + 2f; float kg0 = Kg(A, rA); int fall0 = haveF ? Trunks(fallen.Pos, fallen.HeightM) : 0; Say($"  {kg0:0} kg of wood lie round A; {(haveF ? $"a fallen trunk of the forest lies near, {fall0} heavy pieces round it" : "no fallen trunk of the forest near")}"); Say("  " + O.SaveDebug(before)); yield return Frames(10);

            int half = needB / 2; for (int k = 0; k < half; k++) Hit(b); int hits = 0; while (!a.Falling && hits < 200) { Hit(a); hits++; } { float w = Time.time; while (axe.Trees.Contains(a) && Time.time - w < 20f) yield return null; } yield return Frames(200);
            float kg1 = Kg(A, rA); Check(hits == a.Need && Stands(A) == null && !Drawn(A) && kg1 > kg0 + 5f, $"A is felled with {hits} strokes ({a.Need}) and {kg1 - kg0:0} kg of its wood lie there"); Check(b.Swings == half, $"B has {b.Swings} strokes in it"); var face = b.Face; Say("  " + O.SaveDebug(after)); yield return Frames(10);

            yield return Restart(); Say("  " + O.LoadDebug(after)); yield return Frames(200); yield return GoTo(here, 1.5f); float kg2 = Kg(A, rA); var b2 = Stands(B); int sw = b2 != null ? b2.Swings : -1;
            Say($"  after the restart and the load: A {Is(A)}, {kg2 - kg0:0} kg of its wood lie there; B {Is(B)}"); bool stands = Stands(A) != null || Drawn(A), wood = kg2 > kg0 + 5f; if (haveF) Say($"  round the fallen trunk {Trunks(fallen.Pos, fallen.HeightM)} heavy pieces (at the save: {fall0})");
            if (!on)
            {
                Check(stands && wood, "THE FAULT, off: A stands again AND its wood lies beside it"); Check(sw == 0, "THE FAULT, off: B's strokes are forgotten");
                // the same Play, no restart: today a load does not touch what is felled
                a = Stands(A); if (a != null) { hits = 0; while (!a.Falling && hits < 200) { Hit(a); hits++; } float w = Time.time; while (axe.Trees.Contains(a) && Time.time - w < 20f) yield return null; yield return Frames(120); Say("  " + O.LoadDebug(before)); yield return Frames(200); yield return GoTo(here, 1.5f); Say($"  a reading, off: felled again, then the save from BEFORE loaded in the same Play: A {Is(A)}, {Kg(A, rA) - kg0:0} kg of its wood lie there"); }
                yield break;
            }
            Check(!stands && Mathf.Abs(kg2 - kg1) < 3f, $"A stays felled, and its wood lies there once ({kg2:0} kg, {kg1:0} at the save)"); Check(sw == half && Vector3.Angle(b2.Face, face) < 0.5f, $"B has its {half} strokes and its notch on the same side ({sw})"); if (haveF) Check(Trunks(fallen.Pos, fallen.HeightM) == fall0, "the forest's fallen trunk does not lie there twice");
            // saved again without a stroke, the game started anew, loaded: nothing drifts
            Say("  " + O.SaveDebug(again)); yield return Frames(10); yield return Restart(); yield return GoTo(here, 1.5f); Check((Stands(A) != null || Drawn(A)) && Stands(B) != null && Stands(B).Swings == 0, $"a new game, nothing loaded: A {Is(A)}; B {Is(B)}: every tree is whole");
            Say("  " + O.LoadDebug(again)); yield return Frames(200); yield return GoTo(here, 1.5f); Check(Stands(A) == null && !Drawn(A) && Stands(B) != null && Stands(B).Swings == half && Mathf.Abs(Kg(A, rA) - kg1) < 3f, $"save, new game, load: A {Is(A)}, {Kg(A, rA):0} kg; B {Is(B)}");
            // the rest of the strokes, not the whole tree again
            b = Stands(B); if (b != null) { hits = 0; while (!b.Falling && hits < 200) { Hit(b); hits++; } Check(hits == needB - half, $"B falls after {hits} more strokes ({needB} - {half})"); float w = Time.time; while (axe.Trees.Contains(b) && Time.time - w < 20f) yield return null; yield return Frames(60); }
            // the older save in the same Play: both stand whole, without the wood
            Say("  " + O.LoadDebug(before)); yield return Frames(200); yield return GoTo(here, 1.5f); Check((Stands(A) != null || Drawn(A)) && Stands(B) != null && Stands(B).Swings == 0 && Mathf.Abs(Kg(A, rA) - kg0) < 3f, $"the save from before, same Play: A {Is(A)}; B {Is(B)}; {Kg(A, rA):0} kg lie round A ({kg0:0} then)");
            // so far away that the ground is put away, and back
            Say("  " + O.LoadDebug(after)); yield return Frames(200); yield return GoTo(here + new Vector2(0f, -400f), 2f); yield return GoTo(here, 1.5f); Check(Stands(A) == null && !Drawn(A) && Stands(B) != null && Stands(B).Swings == half, $"400 m away and back: A {Is(A)}; B {Is(B)}");
            foreach (var f in new[] { before, after, again }) if (File.Exists(f)) File.Delete(f);
        }
    }
}
