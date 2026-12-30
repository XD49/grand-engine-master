using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using GE.Survival.FireScene;
using GE.Survival.Loop.Grid;
using GE.Survival.Loop.GunPlay;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Swarm.EditorTools
{
    // CHARGER-WALLS-1: the charger against a wall of the grid's own pieces. A count: ten charges along each world axis at a wall square to the map and
    // at one turned 30 degrees, and at one post alone that its shoulder meets, at 30, 60 and 120 frames a second; the standing pieces are counted before and after each charge.
    // Beside it, the same before and after a mend: ten charges at a rock and ten at a thick tree, and a walk at the wall (a walk breaks nothing).
    //   -batchmode -nographics -executeMethod GE.Survival.Swarm.EditorTools.SwarmChargeGrid.Go -chargeOut <file> [-chargeCount: only counts, never fails on them]
    public static class SwarmChargeGrid
    {
        const string Scene = "Assets/_Survival/Loop/Siege/Scenes/Survival_SiegePlay.unity"; const BindingFlags Any = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public; const int Charges = 10, HalfRow = 4;
        static bool countOnly; static string file; static int fails, seen, exc, fps; static string exc1; static double t0; static readonly List<string> lines = new List<string>(); static readonly Stack<IEnumerator> job = new Stack<IEnumerator>();
        static SwarmRig rig; static GridBuild g; static LoopGun gun; static Vector3 spot;
        static void Say(string s) { lines.Add(s); Debug.Log("CHARGEGRID " + s); } static void Check(bool ok, string s) { if (!ok) fails++; Say($"{(ok ? "ok    " : "FAILED")} {s}"); }
        public static void Go()
        {
            var a = System.Environment.GetCommandLineArgs(); countOnly = System.Array.IndexOf(a, "-chargeCount") >= 0; int i = System.Array.IndexOf(a, "-chargeOut"); file = i < 0 ? null : a[i + 1]; EditorSceneManager.OpenScene(Scene); t0 = EditorApplication.timeSinceStartup; fails = exc = 0; fps = 30; seen = -1; exc1 = ""; lines.Clear(); job.Clear(); job.Push(Run());
            Application.logMessageReceived += (m, s, t) => { if (t == LogType.Exception && exc++ == 0) exc1 = m + " " + s; };
            EditorApplication.update += Step; EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static void Step()
        {
            if (EditorApplication.timeSinceStartup - t0 > 2400) { Check(false, "in time"); End(); return; } if (!EditorApplication.isPlaying || Time.frameCount == seen) return; seen = Time.frameCount; Time.captureFramerate = fps;
            var cb = Object.FindAnyObjectByType<ColdBody>(); if (cb) { cb.Hold = true; cb.Warmth = cb.Health = 100f; } if (gun) gun.GateHeal();
            try { while (job.Count > 0) { var j = job.Peek(); if (!j.MoveNext()) { job.Pop(); continue; } if (j.Current is IEnumerator i) { job.Push(i); continue; } return; } End(); } catch (System.Exception e) { Check(false, "EXCEPTION " + e); End(); }
        }
        static void End()
        {
            EditorApplication.update -= Step; Check(exc == 0, $"no exception while it played: {exc} {exc1}"); Say($"RESULT the charger at the grid's walls: {(fails == 0 ? "PASSED" : fails + " FAILED")}");
            if (file != null) { Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(file))); File.WriteAllLines(file, lines); } Time.captureFramerate = 0; EditorApplication.Exit(fails == 0 ? 0 : 1);
        }
        static IEnumerator Frames(int n) { while (n-- > 0) yield return null; }

        static GridBuild.Slab slab;
        static void Down()
        {
            rig.Clear(); if (slab == null) return; foreach (var f in slab.Floors) if (f) Object.DestroyImmediate(f.gameObject); foreach (var w in slab.Walls) if (w) Object.DestroyImmediate(w.gameObject); g.Slabs.Remove(slab); if (slab.View) Object.DestroyImmediate(slab.View.gameObject); if (slab.Root) Object.DestroyImmediate(slab.Root.gameObject); slab = null;
        }
        // a row of nine pieces, three cells out from the middle (no piece may stand on the slab stone itself) on the side it comes from, across the way of the charge, by the grid's own calls and its own rule
        static int Row(bool alongX, float yaw, int cell, bool post)
        {
            Down(); slab = g.SetSlab(new Vector3(Mathf.Floor(spot.x) + 0.5f, spot.y, Mathf.Floor(spot.z) + 0.5f), yaw, g.bigSlabR); int put = 0;
            int half = post ? 0 : HalfRow; for (int i = -half; i <= half; i++) { var k = alongX ? new Vector2Int(cell, i) : new Vector2Int(i, cell); if (!g.PieceOk(slab, k, 0, out string why)) { Say($"note     the grid refuses a piece at {k}: {why}"); continue; } g.SetWall(slab, k, 0); put++; }
            Physics.SyncTransforms(); return put;
        }
        static int Standing() => slab.Walls.Count(w => w && w.Blocking);

        static IEnumerator Run()
        {
            float w0 = Time.realtimeSinceStartup; while (!(rig = Object.FindAnyObjectByType<SwarmRig>()) || rig.Host == null || !rig.Host.Ready || !rig.Host.Player || !(g = Object.FindAnyObjectByType<GridBuild>()) || !(gun = Object.FindAnyObjectByType<LoopGun>()) || !gun.Ready) { if (Time.realtimeSinceStartup - w0 > 300f) { Check(false, "the siege scene came up"); yield break; } yield return null; }
            yield return Frames(150); foreach (var o in SwarmBreaker.All.ToArray()) Object.Destroy(o.gameObject); rig.Clear(); yield return null;
            // the flattest 28 x 28 m near the start: the charge has to end at the wall and at nothing else
            var G = rig.Host.Ground; float best = 1e9f; var st = rig.Host.Player.transform.position;
            for (int i = -4; i <= 4; i++) for (int j = -4; j <= 4; j++) { var c = st + new Vector3(i * 8f, 0f, j * 8f); float lo = 1e9f, hi = -1e9f; for (int a = -14; a <= 14; a += 2) for (int b = -14; b <= 14; b += 2) { if (!G.Contains(c.x + a, c.z + b)) { hi = 1e9f; continue; } float h = G.SurfaceHeight(c.x + a, c.z + b); lo = Mathf.Min(lo, h); hi = Mathf.Max(hi, h); } if (hi - lo < best - 0.01f) { best = hi - lo; spot = c; } }
            spot.y = G.SurfaceHeight(spot.x, spot.z); rig.Host.Player.Place(spot + new Vector3(16f, G.SurfaceHeight(spot.x + 16f, spot.z + 16f) - spot.y + 0.15f, 16f), 225f);
            var axe = Object.FindAnyObjectByType<WoodAxe>(); int cut = 0; if (axe) foreach (var tr in axe.Trees) if (tr.Go) { var d = tr.Go.transform.position - spot; d.y = 0f; if (d.magnitude < 16f) { tr.Go.gameObject.SetActive(false); cut++; } }
            Say($"=== the siege scene, the spot {spot:0.0} (level to {best:0.00} m). FORCED: the pieces are free, his health is held, he stands 23 m off to the side, {cut} trees within 16 m are taken away, each charge is started by code along the axis, with no wind-up; a new wall for every charge");
            foreach (int f in new[] { 30, 60, 120 }) foreach (var (yaw, post) in new[] { (0f, false), (30f, false), (0f, true) }) foreach (bool alongX in new[] { true, false }) yield return Ten(f, yaw, alongX, post);
            foreach (int f in new[] { 30, 60, 120 }) foreach (bool tree in new[] { false, true }) yield return Hard(f, tree);
            foreach (int f in new[] { 30, 120 }) foreach (bool alongX in new[] { true, false }) yield return Walks(f, alongX);
            Down();
        }
        static void Send(SwarmBreaker b, Vector3 way) { var t = typeof(SwarmBreaker); t.GetField("yaw", Any).SetValue(b, Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg); t.GetMethod("Go", Any).Invoke(b, new object[] { SwarmBreaker.State.Charge }); }
        // ten charges, five along each axis, at a rock (a round stone 1.6 m across, a collider like any) or at one of the land's own trees thicker than the row treeSmashCm, stood on the spot
        static IEnumerator Hard(int f, bool tree)
        {
            fps = f; Down(); GameObject o; string want = tree ? "a tree" : "a rock", on = ""; int stopped = 0; float lo = 99f, hi = 0f; var axe = Object.FindAnyObjectByType<WoodAxe>(); Vector3 was = default; float cm = 0f;
            if (tree) { var tr = axe ? axe.Trees.Where(x => x.Go && !x.Falling && x.ButtCm >= 15f).OrderBy(x => x.ButtCm).FirstOrDefault() : null; if (tr == null) { Check(false, "a tree of 15 cm or more is there to charge at"); yield break; } o = tr.Go.gameObject; cm = tr.ButtCm; was = o.transform.position; o.transform.position = new Vector3(spot.x, spot.y, spot.z); }
            else { o = GameObject.CreatePrimitive(PrimitiveType.Sphere); o.name = "stone"; o.transform.localScale = Vector3.one * 1.6f; o.transform.position = spot + Vector3.up * 0.6f; }
            bool act = o.activeSelf; o.SetActive(true); Physics.SyncTransforms(); yield return Frames(3);
            for (int n = 0; n < Charges; n++)
            {
                var way = (n % 2 == 0 ? Vector3.right : Vector3.forward) * (n / 2 % 2 == 0 ? 1f : -1f); var at = spot - way * (8f + 0.05f * n) + Vector3.Cross(Vector3.up, way) * (-0.45f + 0.1f * n); at.y = rig.Host.Ground.SurfaceHeight(at.x, at.z);
                var b = SwarmBreaker.Make(at, way); yield return Frames(2); b.transform.position = at; Send(b, way); for (float s = 0f; s < 4f && b && b.Now == SwarmBreaker.State.Charge; s += Time.deltaTime) yield return null;
                if (b && b.LastCrash == want && b.Now == SwarmBreaker.State.Stunned) { stopped++; float gap = Vector3.Dot(spot - b.transform.position, way); lo = Mathf.Min(lo, gap); hi = Mathf.Max(hi, gap); } else on += $" [{n + 1}: {(b ? b.Now + " '" + b.LastCrash + "' " + b.LastCrashOn : "gone")}]"; if (b) Object.Destroy(b.gameObject); yield return null;
            }
            string name = $"{(tree ? $"a thick tree ({cm:0} cm)" : "a rock")}, {f} frames a second"; Say($"ROW | {name} | charges {Charges} | stopped by it {stopped} | its middle then {lo:0.00} to {hi:0.00} m before the thing's middle{on}"); Check(stopped == Charges, $"{name}: every charge ends on it as {want} ({stopped} of {Charges})");
            if (tree) { o.transform.position = was; o.SetActive(act); } else Object.Destroy(o); Physics.SyncTransforms(); yield return null;
        }
        // it is told to walk to a place behind the wall: whatever it does next, no piece may go while it walks
        static IEnumerator Walks(int f, bool alongX)
        {
            fps = f; int cell = -3; Row(alongX, 0f, cell, false); yield return Frames(3); var way = alongX ? Vector3.right : Vector3.forward; var mid = g.CellWorld(slab, alongX ? new Vector2(cell, 0f) : new Vector2(0f, cell)); var at = mid - way * 5f; at.y = rig.Host.Ground.SurfaceHeight(at.x, at.z);
            var b = SwarmBreaker.Make(at, way); yield return Frames(2); b.LeaveTo = mid + way * 8f; int walked = 0, s0 = Standing(), lost = 0; float past = -99f, first = -1f;
            for (float s = 0f; s < 8f && b; s += Time.deltaTime) { bool w = b.Now == SwarmBreaker.State.Walk; int a = Standing(); yield return null; if (!b) break; past = Mathf.Max(past, Vector3.Dot(b.transform.position - mid, way)); if (w && b.Now == SwarmBreaker.State.Walk) { walked++; lost += a - Standing(); } else if (first < 0f) first = Vector3.Dot(mid - b.transform.position, way); }
            string name = $"walking at the wall {(alongX ? "east-west (x)" : "north-south (z)")}, {f} frames a second"; Say($"ROW | {name} | frames walked {walked} | pieces that went while it walked {lost} | pieces {s0} -> {Standing()} in all | its middle at most {past:0.00} m past the wall's line | it stopped walking {(first < 0f ? "never" : $"{first:0.00} m before the wall")} | smashed by a charge {(b ? b.Smashed : -1)}"); Check(walked > 30 && lost == 0, $"{name}: a walk breaks no piece");
            if (b) Object.Destroy(b.gameObject); yield return null;
        }

        static IEnumerator Ten(int f, float yaw, bool alongX, bool post)
        {
            fps = f; int before = 0, after = 0, broke = 0, rock = 0, other = 0, none = 0, ran = 0; float aside = 0f; var on = new List<string>(); string name = $"{(alongX ? "east-west (x)" : "north-south (z)")}, {(post ? "one post, 0.60 to 0.80 m off its middle" : yaw == 0f ? "wall square" : $"wall turned {yaw:0}")}, {f} frames a second";
            for (int n = 0; n < Charges; n++)
            {
                float side = n % 2 == 0 ? 1f : -1f; int cell = side > 0f ? -3 : 3, put = Row(alongX, yaw, cell, post), want = post ? 1 : HalfRow * 2 + 1; if (put != want) { Check(false, $"{name}: the wall of {want} pieces stands ({put})"); yield break; } yield return Frames(3);
                // one side then the other; 0.45 m left of the middle to 0.45 m right of it; a little further back each time, so the steps fall differently
                float off = post ? (n / 2 % 2 == 0 ? 1f : -1f) * (0.6f + 0.2f * n / (Charges - 1)) : -0.45f + 0.1f * n, back = 8f + 0.05f * n; var way = (alongX ? Vector3.right : Vector3.forward) * side; var mid = g.CellWorld(slab, alongX ? new Vector2(cell, 0f) : new Vector2(0f, cell));
                var at = mid - way * back + (alongX ? Vector3.forward : Vector3.right) * off; at.y = rig.Host.Ground.SurfaceHeight(at.x, at.z);
                var b = SwarmBreaker.Make(at, way); yield return Frames(2); b.transform.position = at; int s0 = Standing(); var stood = slab.Walls.Where(w => w && w.Blocking).ToArray();
                Send(b, way);
                for (float s = 0f; s < 4f && b && b.Now == SwarmBreaker.State.Charge; s += Time.deltaTime) yield return null; yield return Frames(2);
                int s1 = Standing(); foreach (var w in stood) if (!w || !w.Blocking) { var d = w.transform.position - at; aside = Mathf.Max(aside, Mathf.Abs(alongX ? d.z : d.x)); } before += s0; after += s1; ran++; string what = !b ? "gone" : b.LastCrash;
                if (s1 < s0) broke++; else if (what == "a rock" && b.LastCrashOn.StartsWith("col ")) { rock++; on.Add(b.LastCrashOn); } else if (what == "") none++; else { other++; on.Add($"{what} ({b.LastCrashOn})"); }
                if (n < 2 || (s1 == s0 && what != "a rock")) Say($"note     {name}, charge {n + 1}: {off:0.00} m off the middle, ran {(b ? b.ChargeRan : -1f):0.00} m, ended on '{what}' {(b ? b.LastCrashOn : "")}, pieces {s0} -> {s1}");
                if (b) Object.Destroy(b.gameObject); yield return null;
            }
            Say($"ROW | {name} | charges {ran} | pieces before {before}, after {after}, broken {before - after} | charges that broke a piece {broke} | the broken piece's middle at most {aside:0.00} m beside its line | stopped at a piece as at a rock {rock} | went through or ended before {none} | ended on something else {other} | on: {string.Join(", ", on.GroupBy(x => x).Select(x => $"{x.Key} x{x.Count()}"))}");
            Check(ran == Charges && other == 0 && (countOnly || none == 0), $"{name}: every charge met the wall and nothing else"); if (!countOnly) Check(broke == Charges, $"{name}: every charge breaks a piece ({broke} of {Charges})"); if (!countOnly) Check(before - after == broke && (post || yaw != 0f || aside <= 0.51f), $"{name}: one charge, one piece{(post || yaw != 0f ? "" : ", the one dead ahead")}");
        }
    }
}
