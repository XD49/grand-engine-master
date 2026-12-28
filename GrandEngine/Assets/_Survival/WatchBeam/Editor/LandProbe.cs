using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.CrashWatch;
using GE.Survival.Dig2;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Loop.EditorTools;
using GE.Survival.LoopScene.EditorTools;
using GE.Survival.One;
using GE.Survival.Terrain;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace GE.Survival.WatchBeam.EditorTools
{
    // LAND-KEEP-1's proof (the Lead 12-28): the menu's own start, then in each round he walks, digs a hole, fells a tree and burns it, and presses Alt+R: three restarts.
    // After each load the land is compared with the first start's, point by point, before any rig has touched it, and again when the black lifts; the hole, the trail,
    // the felled tree and its fire must be gone. The switch off (-ldOff) gives the times and the differences a land made again has.
    //   -executeMethod GE.Survival.WatchBeam.EditorTools.LandProbe.RunAndQuit -ldOut <folder> [-ldOff]
    public static class LandProbe
    {
        sealed class Snap { public int N; public Vector2 O; public float[][] F; public byte[] K; public ulong Far, Water; public int Trees, Pieces, Burning, Pressed; public float Clock; }
        static readonly string[] Names = { "ground", "born snow", "born crust", "ice", "water", "loose", "packed" };
        static string dir; static bool running, off, keepWas; static int seedWas, loads, lastF; static double t0; static float blackT, blackS; static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>();
        static Snap load0, lift0; static bool black; static int lifts, bad;
        static void Say(string s) { Debug.Log("LANDP " + s); File.AppendAllText(Path.Combine(dir, "land_facts.txt"), s + "\n"); }
        static void Check(bool ok, string s) { if (!ok) bad++; Say((ok ? "PASS " : "FAIL ") + s); }

        public static void RunAndQuit()
        {
            var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, "-ldOut"); dir = i >= 0 ? a[i + 1] : "land"; Directory.CreateDirectory(dir); off = System.Array.IndexOf(a, "-ldOff") >= 0;
            var land = LoopSceneTools.Land(); seedWas = land.seed; keepWas = land.keepLandOnRestart; land.seed = 1; land.keepLandOnRestart = !off;
            Say($"=== LAND-KEEP-1, seed 1, the switch {(off ? "OFF" : "ON")}, domain reload off {EditorSettings.enterPlayModeOptionsEnabled} ===");
            SceneManager.sceneLoaded += Loaded; running = true; jobs.Push(Run()); t0 = EditorApplication.timeSinceStartup; EditorApplication.update += Step; EditorApplication.delayCall += () => { blackT = Time.realtimeSinceStartup; SleeperStart.Play(); };
        }
        static void Done(int code)
        {
            running = false; EditorApplication.update -= Step; SceneManager.sceneLoaded -= Loaded; GateInput.End(); var land = LoopSceneTools.Land(); land.seed = seedWas; land.keepLandOnRestart = keepWas; SleeperStart.Set(false);
            Say($"done, code {code}, {bad} failed"); EditorApplication.Exit(code);
        }
        static void Step()
        {
            if (!running) return; if (EditorApplication.timeSinceStartup - t0 > 900) { Say("TIMEOUT"); Done(2); return; }
            if (!EditorApplication.isPlaying || Time.frameCount == lastF) return; lastF = Time.frameCount;
            bool b = CrashWatchRestart.BlackUp; float now = Time.realtimeSinceStartup;
            if (b && !black) blackT = now; if (!b && black) { blackS = now - blackT; lifts++; } black = b;
            if (GateInput.On) GateInput.Tick();
            try { if (jobs.Count == 0) return; var top = jobs.Peek(); if (top.MoveNext()) { if (top.Current is IEnumerator inner) jobs.Push(inner); } else jobs.Pop(); }
            catch (System.Exception e) { Say("EXCEPTION " + e); Done(3); }
        }

        static TerrainOne T => Object.FindAnyObjectByType<TerrainOne>();
        static ulong Mix(ulong h, float v) { h ^= (uint)System.BitConverter.SingleToInt32Bits(v); return h * 1099511628211UL; }
        static ulong MeshHash(IEnumerable<MeshFilter> fs) { ulong h = 1469598103934665603UL; foreach (var f in fs) { var m = f.sharedMesh; if (!m) { h = Mix(h, -1f); continue; } foreach (var v in m.vertices) h = Mix(Mix(Mix(h, v.x), v.y), v.z); foreach (var c in m.colors) h = Mix(Mix(Mix(h, c.r), c.g), c.b); foreach (var u in m.uv) h = Mix(h, u.x); if (f.name.StartsWith("Far") == false) foreach (var t in m.triangles) h = Mix(h, t); } return h; }
        static Snap Take(TerrainOne t)
        {
            var d = t.Ground; int n = d.Nx; var s = new Snap { N = n, O = d.Origin, F = new float[7][], K = new byte[n * n] }; for (int f = 0; f < 7; f++) s.F[f] = new float[n * n];
            for (int j = 0; j < n; j++) for (int i = 0; i < n; i++)
            {
                int k = j * n + i; s.K[k] = (byte)d.KindAt(i, j); s.F[0][k] = d.BaseGroundAt(i, j); s.F[1][k] = d.BaseSnowAt(i, j); s.F[2][k] = d.BasePackedAt(i, j); s.F[3][k] = d.BaseIceAt(i, j); s.F[4][k] = d.WaterAt(i, j); s.F[5][k] = d.LooseAt(i, j); s.F[6][k] = d.PackedAt(i, j);
            }
            var all = t.GetComponentsInChildren<MeshFilter>(true); s.Far = MeshHash(all.Where(m => m.name == "Far in" || m.name == "Far out")); s.Water = MeshHash(all.Where(m => m.name.Contains("(stand-in)")));
            return s;
        }
        static string Diff(Snap a, Snap b, out int points)
        {
            points = 0; if (a.N != b.N || a.O != b.O) { points = -1; return $"the window differs: {a.N} at {a.O}, {b.N} at {b.O}"; }
            var sb = new System.Text.StringBuilder(); for (int f = 0; f < 7; f++) { int c = 0; float w = 0f; for (int k = 0; k < a.F[f].Length; k++) { float x = Mathf.Abs(a.F[f][k] - b.F[f][k]); if (x > 0f) { c++; w = Mathf.Max(w, x); } } points += c; if (c > 0) sb.Append($"{Names[f]} {c} points, most {w * 100f:0.###} cm; "); }
            int kc = 0; for (int k = 0; k < a.K.Length; k++) if (a.K[k] != b.K[k]) kc++; points += kc; if (kc > 0) sb.Append($"kind {kc} points; ");
            return points == 0 ? "no point differs" : sb.ToString();
        }
        static void Loaded(Scene sc, LoadSceneMode m)
        {
            var t = T; if (!running || !t || !t.Ready) return; loads++;
            var s = Take(t); if (load0 == null) { load0 = s; Say($"first load: {s.N} x {s.N} points kept to compare"); return; }
            string d = Diff(load0, s, out int n); Check(n == 0, $"load {loads}, before any rig: {d} ({s.N * s.N} points, 8 values each)");
            Check(s.Far == load0.Far && s.Water == load0.Water, $"load {loads}: the far land's vertices and the water sheets are the same");
        }

        static IEnumerator Frames(int n) { for (int i = 0; i < n; i++) yield return null; }
        static IEnumerator Wait(float s) { float u = Time.realtimeSinceStartup + s; while (Time.realtimeSinceStartup < u) yield return null; }
        static int Burning(WoodFire w, Vector3 at, float r) { int c = 0; foreach (var p in w.Pieces) if ((p.Mid - at).magnitude <= r) foreach (var g in p.S) if (g.S == SegState.Burning) { c++; break; } return c; }
        static float SurfAt(TerrainOne t, Vector3 p) => t.Ground.SurfaceHeight(p.x, p.z);
        static float SnowOf(TerrainOne t, Vector3 p) { var d = t.Ground; int i = Mathf.RoundToInt((p.x - d.Origin.x) / d.Cell), j = Mathf.RoundToInt((p.z - d.Origin.y) / d.Cell); return d.SnowAt(i, j); }

        static IEnumerator Run()
        {
            Vector3 hole = default, tree = default; float holeWas = 0f, holeSnow = 0f; int treesWas = 0; bool messed = false; var seen = new List<string>();
            for (int round = 1; round <= 4; round++)
            {
                while (lifts < round) yield return null; yield return Wait(3f);
                ScreenCapture.CaptureScreenshot(Path.Combine(dir, round == 1 ? "land_cold_start.png" : $"land_restart{round - 1}.png")); yield return Wait(1f);
                var t = T; var one = Object.FindAnyObjectByType<OneRig>(); var fire = Object.FindAnyObjectByType<WoodFireRig>(); var axe = Object.FindAnyObjectByType<WoodAxe>(); var prints = Object.FindAnyObjectByType<SnowPrints>();
                var s = Take(t); s.Trees = axe.Trees.Count; s.Pieces = fire.W.Pieces.Count; s.Burning = Burning(fire.W, Vector3.zero, 1e6f); s.Pressed = prints ? prints.PressedPoints : -1; s.Clock = one.Clock.T;
                Say($"start {round}: black {blackS:0.0} s; {LandKeep.LastSaid}; clock {s.Clock:0}, trees {s.Trees}, wood {s.Pieces}, burning {s.Burning}, trodden points {s.Pressed}, his place {t.Player.transform.position:0.0}; managed {System.GC.GetTotalMemory(false) >> 20} MB, all {UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong() >> 20} MB");
                if (lift0 == null) lift0 = s;
                else
                {
                    Say($"  3 s after the lift, against start 1: {Diff(lift0, s, out _)}");
                    Check(s.Trees == lift0.Trees && s.Pieces == lift0.Pieces, $"  trees {s.Trees} of {lift0.Trees}, wood {s.Pieces} of {lift0.Pieces}"); Check(Mathf.Abs(s.Clock - lift0.Clock) < 5f, $"  the clock {s.Clock:0.0} against {lift0.Clock:0.0}");
                }
                if (messed)
                {
                    Check(Mathf.Abs(SurfAt(t, hole) - holeWas) < 0.03f && Mathf.Abs(SnowOf(t, hole) - holeSnow) < 0.03f, $"  the hole is gone: the surface there {(SurfAt(t, hole) - holeWas) * 100f:0.0} cm from before the dig, snow {(SnowOf(t, hole) - holeSnow) * 100f:0.0} cm");
                    Check(axe.Trees.Any(x => !x.Falling && x.Swings == 0 && (x.At - tree).magnitude < 0.05f), "  the felled tree stands again, uncut"); Check(Burning(fire.W, tree, 6f) == 0 || Burning(fire.W, tree, 6f) == treesWas, $"  its fire is gone: {Burning(fire.W, tree, 6f)} burning within 6 m of it ({treesWas} before)");
                }
                if (round == 4) break;
                // his mess, the same each round: a walk, a hole through the snow into the ground, a tree felled and burning
                GateInput.Begin(); yield return GateInput.HoldFor(Key.W, 2.5f); yield return Wait(0.5f);
                var me = t.Player.transform.position; var near = axe.Trees.Where(x => !x.Falling && !x.Burnt).OrderBy(x => (x.At - me).sqrMagnitude).First(); tree = near.At; treesWas = Burning(fire.W, tree, 6f);
                hole = me + new Vector3(2f, 0f, 2f); hole.x = Mathf.Round(hole.x * 2f) / 2f; hole.z = Mathf.Round(hole.z * 2f) / 2f; holeWas = SurfAt(t, hole); holeSnow = SnowOf(t, hole);
                for (int k = 0; k < 12; k++) { one.Dig.StrikeOp(new DigOp { Tool = k < 6 ? Dig2Tool.Shovel : Dig2Tool.Pick, At = new Vector2(hole.x, hole.z), Throw = Vector2.right, Depth = -1f }); yield return null; }
                one.Move.Place(new Vector3(tree.x + 0.9f, SurfAt(t, tree + Vector3.right * 0.9f), tree.z), 270f); yield return Wait(0.5f);
                axe.GateTree = near; int hits = 0; while (!near.Falling && hits < 200) { axe.Hit(tree + Vector3.up); hits++; if (hits % 4 == 0) yield return null; } axe.GateTree = null; yield return Wait(4f);
                var stem = fire.W.Pieces.Where(p => (p.Mid - tree).magnitude < 12f).OrderByDescending(p => p.Id).FirstOrDefault(); if (stem != null) fire.W.Light(stem, stem.A, false); yield return Wait(12f);
                Say($"  his mess {round}: walked {(me - t.Player.transform.position).magnitude:0.0} m away since; trodden points {(prints ? prints.PressedPoints : -1)}; the hole {(holeWas - SurfAt(t, hole)) * 100f:0} cm deep; tree felled {near.Falling || !axe.Trees.Contains(near)} after {hits} blows; burning within 6 m of it {Burning(fire.W, tree, 6f)}");
                Check(holeWas - SurfAt(t, hole) > 0.15f, "  the hole is a hole"); Check(!axe.Trees.Contains(near), "  the tree is down"); Check(Burning(fire.W, tree, 6f) > treesWas, "  its wood burns"); messed = true;
                GateInput.Hold(Key.LeftAlt, true); yield return Frames(3); GateInput.Hold(Key.R, true); yield return Frames(3); GateInput.Hold(Key.R, false); GateInput.Hold(Key.LeftAlt, false); yield return Frames(3); GateInput.End();
            }
            Check(loads == 4 && CrashWatchRestart.Count == 3, $"loads {loads}, restarts {CrashWatchRestart.Count}"); Check(off || LandKeep.Reused == 3, $"the land was kept {LandKeep.Reused} times");
            Done(bad == 0 ? 0 : 1);
        }
    }
}
