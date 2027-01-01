using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using GE.Survival.FireScene;
using GE.Survival.Loop.EditorTools;
using GE.Survival.LoopScene.EditorTools;
using GE.Survival.Swarm;
using GE.Survival.Terrain;
using UnityEditor;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace GE.Survival.CrashWatch.EditorTools
{
    // WRECK-SIDES-1 (the Office Lead 2 Jan), a reading, not a gate: could a small machine climb the wreck's steel? In a real start, round every steel part on a 1 m grid, the game's own question
    // (SwarmFace.Climbable) from the ground to the top of the steel, set up as SwarmClimb sets it up. Beside it the overhang itself, in m, by rays that begin further out. The wreck is read from the game; no place is named here.
    //   -executeMethod GE.Survival.CrashWatch.EditorTools.CwWreckSides.RunAndQuit -wsOut <file> [-wsSeed n]. Batch, no graphics. Red only if a control, the log or the reading itself fails
    // Forced by the check: the patrol's tick is held, his health is kept; two control boxes stand 300 m up for a moment.
    public static class CwWreckSides
    {
        static string file; static int bad, lastF, seedWas; static double t0; static IEnumerator run; static readonly List<string> errors = new List<string>(); static ColdBody cold;
        static System.Func<Collider, bool> steel; // the patrol's own BodyWall: the wreck's solids, without snow banks, trunks and the floor fill
        static string Arg(string n) { var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, n); return i >= 0 && i + 1 < a.Length ? a[i + 1] : null; }
        static void Say(string s) { Debug.Log("WSIDES " + s); File.AppendAllText(file, s + "\n"); }
        static void Check(bool ok, string s) { if (!ok) bad++; Say((ok ? "PASS " : "FAIL ") + s); }
        static void Heard(string m, string st, LogType t) { if (t == LogType.Error || t == LogType.Exception || t == LogType.Assert) errors.Add(m); }
        public static void RunAndQuit()
        {
            file = Path.GetFullPath(Arg("-wsOut")); File.Delete(file); var land = LoopSceneTools.Land(); seedWas = land.seed; land.seed = int.TryParse(Arg("-wsSeed"), out int sd) ? sd : 1; land.shape.valley.land12k = land.shape.valley.deadForest = true;
            Say($"=== the wreck's sides, seed {land.seed} ==="); Application.logMessageReceived += Heard; t0 = EditorApplication.timeSinceStartup; run = All(); EditorApplication.update += Step; EditorApplication.delayCall += SleeperStart.Play;
        }
        static void Done()
        {
            EditorApplication.update -= Step; Application.logMessageReceived -= Heard; CrashWatchPatrol.ProbeHold = false; var land = LoopSceneTools.Land(); land.seed = seedWas; land.shape.valley.land12k = land.shape.valley.deadForest = false; SleeperStart.Set(false);
            Check(errors.Count == 0, $"no error in the log ({errors.Count})"); for (int k = 0; k < errors.Count && k < 8; k++) Say("  " + errors[k]); Say(bad == 0 ? "READ" : $"{bad} red"); EditorApplication.Exit(bad == 0 ? 0 : 1);
        }
        static void Step()
        {
            if (EditorApplication.timeSinceStartup - t0 > 900) { Check(false, "timeout"); Done(); return; } if (!EditorApplication.isPlaying || Time.frameCount == lastF) return; lastF = Time.frameCount; if (cold) cold.Health = 100f;
            try { if (!run.MoveNext()) Done(); } catch (System.Exception x) { Check(false, "exception " + x); Done(); }
        }

        static readonly RaycastHit[] hits = new RaycastHit[64]; static readonly Collider[] near = new Collider[64];
        const float LenM = 1.7f, FootM = 0.6f, BackM = 2f; // LenM and FootM: as SwarmClimb asks; BackM: how much further out the overhang's rays begin
        static bool Steel(Vector3 from, Vector3 dir, float len, out RaycastHit hit)
        {
            int n = Physics.RaycastNonAlloc(from, dir, hits, len, ~0, QueryTriggerInteraction.Ignore), b = -1; for (int i = 0; i < n; i++) if ((b < 0 || hits[i].distance < hits[b].distance) && steel(hits[i].collider)) b = i;
            hit = b >= 0 ? hits[b] : default; return b >= 0;
        }
        /// <summary>How far anything on the way up stands out over the deepest part of the face below it, m. The rays begin BackM further out, so a belly over the foot is seen; something else standing there: they begin at the foot</summary>
        static float Overhang(Vector3 foot, Vector3 inward, float top)
        {
            float back = Steel(foot + Vector3.up, -inward, BackM, out _) ? 0f : BackM, deep = -99f, over = 0f;
            for (float y = 0.2f; y < top - foot.y; y += 0.25f) if (Steel(foot + Vector3.up * y - inward * back, inward, LenM + back, out var h)) { float d = h.distance - back; if (deep > -99f) over = Mathf.Max(over, deep - d); deep = Mathf.Max(deep, d); }
            return over;
        }
        static void Control(float lip)
        {
            var at = new Vector3(0f, CrashWatchRig.I.SpawnAt.y + 300f, 0f); var real = steel; var made = new List<GameObject>(); steel = c => made.Contains(c.gameObject);
            void Box(Vector3 mid, Vector3 size) { var g = GameObject.CreatePrimitive(PrimitiveType.Cube); g.transform.position = at + mid; g.transform.localScale = size; made.Add(g); Physics.SyncTransforms(); }
            var foot = at + Vector3.back * FootM; Box(new Vector3(0f, 1.5f, 2f), new Vector3(4f, 3f, 4f)); bool ok = SwarmFace.Climbable(foot, Vector3.forward, LenM, at.y + 3f, lip, out _); float o = Overhang(foot, Vector3.forward, at.y + 3f); Check(ok && o < 0.01f, $"control, a plain box 3 m high: climbable {ok}, overhang {o:0.00} m");
            Box(new Vector3(0f, 2.5f, -0.5f), new Vector3(4f, 1f, 1f)); ok = SwarmFace.Climbable(foot, Vector3.forward, LenM, at.y + 3f, lip, out _); o = Overhang(foot, Vector3.forward, at.y + 3f); Check(!ok && Mathf.Abs(o - 1f) < 0.01f, $"control, the same with a ledge 1 m out at its top: climbable {ok}, overhang {o:0.00} m");
            foreach (var g in made) Object.DestroyImmediate(g); steel = real; Physics.SyncTransforms();
        }
        sealed class Tally { public int N, Yes; }
        static IEnumerator All()
        {
            TerrainOne T = null; while (!T || !T.Ready || CrashWatchRestart.BlackUp || !CrashWatchPatrol.I || !CrashWatchRig.I || !CrashWatchRig.I.CrashLaid || !CrashWatchRig.I.CrashRoot) { if (!T) T = Object.FindAnyObjectByType<TerrainOne>(); yield return null; }
            CrashWatchPatrol.ProbeHold = true; cold = Object.FindAnyObjectByType<ColdBody>(); for (int i = 0; i < 120; i++) yield return null;
            var r = CrashWatchRig.I; var P = CrashWatchPatrol.I; steel = (System.Func<Collider, bool>)System.Delegate.CreateDelegate(typeof(System.Func<Collider, bool>), P, typeof(CrashWatchPatrol).GetMethod("BodyWall", BindingFlags.Instance | BindingFlags.NonPublic));
            float lip = new SwarmSettings().climbLipM; var swarm = Object.FindAnyObjectByType<SwarmRig>(); if (swarm) lip = swarm.settings.climbLipM; Physics.SyncTransforms(); Control(lip);
            var parts = r.CrashRoot.GetComponentsInChildren<Collider>().Where(c => c.enabled && steel(c)).ToList(); var cells = new HashSet<Vector2Int>(); int away = 0;
            foreach (var c in parts) { var b = c.bounds; for (int x = Mathf.FloorToInt(b.min.x) - 1; x <= Mathf.FloorToInt(b.max.x) + 1; x++) for (int z = Mathf.FloorToInt(b.min.z) - 1; z <= Mathf.FloorToInt(b.max.z) + 1; z++) cells.Add(new Vector2Int(x, z)); }
            float Y(float x, float z) => Mathf.Max(T.Ground.SurfaceHeight(x, z), r.FloorTop(x, z));
            bool In(Vector2Int c) { float x = c.x + 0.5f, z = c.y + 0.5f; int n = Physics.OverlapBoxNonAlloc(new Vector3(x, Y(x, z) + 0.8f, z), new Vector3(0.5f, 0.6f, 0.5f), near, Quaternion.identity, ~0, QueryTriggerInteraction.Ignore); for (int i = 0; i < n; i++) if (steel(near[i])) return true; return false; }
            var full = new HashSet<Vector2Int>(); int k = 0; foreach (var c in cells) { if (!T.Ground.Contains(c.x + 0.5f, c.y + 0.5f)) { away++; continue; } if (In(c)) full.Add(c); if (++k % 500 == 0) yield return null; }
            int low = 0, none = 0, asked = 0, yes = 0, inside = 0, insideYes = 0; var overN = new int[5]; var highN = new int[4]; var highYes = new int[4]; var byPart = new SortedDictionary<string, Tally>(); var w = new Stopwatch(); k = 0;
            foreach (var c in full) foreach (var d in new[] { Vector2Int.right, Vector2Int.left, Vector2Int.up, Vector2Int.down })
            {
                if (++k % 500 == 0) yield return null; var o = c - d; if (full.Contains(o) || !T.Ground.Contains(o.x + 0.5f, o.y + 0.5f)) continue; // from the free cell o into the steel's cell c
                var foot = new Vector3(o.x + 0.5f, 0f, o.y + 0.5f); foot.y = Y(foot.x, foot.z); var to = new Vector3(d.x, 0f, d.y); RaycastHit h = default; bool got = false; Vector3 inward = to;
                foreach (float up in new[] { 1f, 0.5f, 0.25f, 1.35f }) if (Steel(foot + Vector3.up * up, to, LenM, out h)) { inward = -h.normal; inward.y = 0f; if (inward.magnitude >= 0.5f) { got = true; break; } } if (!got) { none++; continue; }
                inward.Normalize(); var f = new Vector3(h.point.x, 0f, h.point.z) - inward * FootM; f.y = Y(f.x, f.z); float top = float.MinValue; for (float m = FootM + 0.15f; m <= FootM + 2.5f; m += 0.3f) if (Steel(new Vector3(f.x, f.y + 20f, f.z) + inward * m, Vector3.down, 20f, out var t)) top = Mathf.Max(top, t.point.y);
                float high = top - f.y; if (high < 0.9f) { low++; continue; } // one step up, no climb
                w.Start(); bool ok = SwarmFace.Climbable(f, inward, LenM, top, lip, out _); w.Stop();
                if (Steel(f + Vector3.up, Vector3.up, 20f, out _) && Steel(f + Vector3.up, -inward, 8f, out _)) { inside++; if (ok) insideYes++; continue; } // steel over it and steel behind it: a room in the wreck
                asked++; if (ok) yes++; float over = Overhang(f, inward, top); int hi = high < 1.5f ? 0 : high < 3f ? 1 : high < 6f ? 2 : 3; highN[hi]++; if (ok) highYes[hi]++; else overN[over < 0.5f ? 0 : over < 1f ? 1 : over < 1.5f ? 2 : over < 2f ? 3 : 4]++;
                if (!byPart.TryGetValue(h.collider.name, out var b)) byPart[h.collider.name] = b = new Tally(); b.N++; if (ok) b.Yes++;
            }
            Say($"{parts.Count} steel solids, {full.Count} cells of 1 m with steel at a machine's height; {away} cells lie off the loaded ground and were not asked"); Check(parts.Count > 0 && asked > 0, $"{asked} sides outside asked, {yes} climbable with a lip of {lip:0.0#} m ({100f * yes / Mathf.Max(1, asked):0} %)");
            Say($"  climbable by height: under 1.5 m {highYes[0]} of {highN[0]}; 1.5 to 3 m {highYes[1]} of {highN[1]}; 3 to 6 m {highYes[2]} of {highN[2]}; over 6 m {highYes[3]} of {highN[3]}");
            Say($"  refused, by overhang: under 0.5 m {overN[0]} (open at the foot, or a thin plate); 0.5 to 1 m {overN[1]}; 1 to 1.5 m {overN[2]}; 1.5 to 2 m {overN[3]}; 2 m and more {overN[4]}");
            Say($"  not in these: {inside} sides inside the wreck ({insideYes} climbable), {low} lower than 0.9 m, {none} with no upright face from the next cell"); Say($"  the game's question took {w.Elapsed.TotalMilliseconds:0.0} ms for {asked + inside} sides");
            foreach (var p in byPart.OrderByDescending(p => p.Value.N).Take(25)) Say($"    {p.Key}: {p.Value.Yes} of {p.Value.N}");
        }
    }
}
