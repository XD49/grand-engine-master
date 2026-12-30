using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.One;
using GE.Survival.Snow;
using GE.Survival.Terrain;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.LoopScene.EditorTools
{
    // SNOW-SQUARE in the crash world, from the menu's own start, seed 1: one footprint at noon on a clear day, 3 m and 8 m off, the same picture with both faults as they were (OldSquare) and mended;
    // a fed fire that grows into a pit, once each way, with the gaps along the drawn pieces' edges once a second; and whether he leaves footprints where he walks.
    //   -executeMethod GE.Survival.LoopScene.EditorTools.SnowSquareGate.RunAndQuit -soOut <file> -soStill <folder>      needs GE_PLAYLOG_TEST=1
    public static class SnowSquareGate
    {
        static string file; static bool on; static int bad, lastF; static double t0; static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static System.Reflection.PropertyInfo blackUp; static readonly List<string> errors = new List<string>();
        static void Say(string s) { Debug.Log("SQUARE " + s); File.AppendAllText(file, s + "\n"); }
        static void Check(bool ok, string s) { if (!ok) bad++; Say((ok ? "PASS " : "FAIL ") + s); }
        static bool Has(string n) => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), n) >= 0;
        static string Arg(string n) { var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, n); return i >= 0 && i + 1 < a.Length ? a[i + 1] : null; }
        public static void RunAndQuit()
        {
            on = Has("-soOn"); { var L = LoopSceneTools.Land(); seedWas = L.seed; if (int.TryParse(Arg("-soSeed"), out int sd)) L.seed = sd; } file = Path.GetFullPath(Arg("-soOut")); Directory.CreateDirectory(Path.GetDirectoryName(file)); File.Delete(file); Say($"=== seed {LoopSceneTools.Land().seed}{(on ? "" : " its default")} ===");
            foreach (var a in System.AppDomain.CurrentDomain.GetAssemblies()) { var t = a.GetType("GE.Survival.CrashWatch.CrashWatchRestart", false); if (t != null) blackUp = t.GetProperty("BlackUp"); }
            Application.logMessageReceived += Heard; t0 = EditorApplication.timeSinceStartup; jobs.Push(Run()); EditorApplication.update += Step; EditorApplication.delayCall += SleeperStart.Play;
        }
        static void Heard(string s, string st, LogType t) { if (t == LogType.Exception || t == LogType.Error || t == LogType.Assert) errors.Add(s); }
        static void Step()
        {
            if (EditorApplication.timeSinceStartup - t0 > 1500) { Check(false, "timeout"); Done(); return; }
            if (!EditorApplication.isPlaying || Time.frameCount == lastF) return; lastF = Time.frameCount; var cb = Object.FindAnyObjectByType<ColdBody>(); if (cb) { cb.Warmth = 100f; cb.Health = 100f; }
            try { var j = jobs.Peek(); if (j.MoveNext()) { if (j.Current is IEnumerator k) jobs.Push(k); } else { jobs.Pop(); if (jobs.Count == 0) Done(); } }
            catch (System.Exception e) { Check(false, "exception " + e); Done(); }
        }
        static int seedWas;
        static void Done()
        {
            EditorApplication.update -= Step; Application.logMessageReceived -= Heard; LoopSceneTools.Land().seed = seedWas; Check(errors.Count == 0, $"no error in the log ({errors.Count})"); foreach (var e in errors.Take(6)) Say("  " + e);
            Say(bad == 0 ? "SQUARE GATE PASS" : $"SQUARE GATE FAIL {bad}"); EditorApplication.Exit(bad == 0 ? 0 : 1);
        }
        static IEnumerator Secs(float s) { float t = Time.time; while (Time.time - t < s) yield return null; }
        static void Still(Camera cam, Vector3 eye, Vector3 at, string path)
        {
            var p0 = cam.transform.position; var q0 = cam.transform.rotation; cam.transform.SetPositionAndRotation(eye, Quaternion.LookRotation(at - eye)); var rt = new RenderTexture(1600, 900, 24); var was = cam.targetTexture; cam.targetTexture = rt; cam.Render(); cam.targetTexture = was; cam.transform.SetPositionAndRotation(p0, q0);
            var a = RenderTexture.active; RenderTexture.active = rt; var tx = new Texture2D(1600, 900, TextureFormat.RGB24, false); tx.ReadPixels(new Rect(0, 0, 1600, 900), 0, 0); RenderTexture.active = a; File.WriteAllBytes(path, tx.EncodeToPNG()); Object.DestroyImmediate(tx); rt.Release(); Object.DestroyImmediate(rt); Say("  still " + Path.GetFileName(path));
        }

        static void Both(OneRig o, SnowPrints pr, bool old)
        {
            GroundChunks.OldSquare = old; var ch = o.Valley.Chunks; var p = o.Valley.Player.transform.position; var d = pr.Data; d.Nearest(p.x, p.z, out int ci, out int cj); for (int j = cj - 60; j <= cj + 60; j += 2) for (int i = ci - 60; i <= ci + 60; i += 2) if (d.InRange(i, j)) ch.Touch(i, j); ch.Flush(); pr.Flush();
        }
        static IEnumerator Run()
        {
            OneRig o = null; WoodFireRig wood = null; float t0s = Time.realtimeSinceStartup;
            while (Time.realtimeSinceStartup - t0s < 400f) { o = Object.FindAnyObjectByType<OneRig>(); wood = Object.FindAnyObjectByType<WoodFireRig>(); if (o && o.Ready && wood && wood.Ready && !(blackUp != null && (bool)blackUp.GetValue(null))) break; yield return null; }
            yield return Secs(6f); string dir = Path.GetFullPath(Arg("-soStill")); Directory.CreateDirectory(dir); var pl = o.Valley.Player; var ch = o.Valley.Chunks; var pr = o.Move && o.Move.Prints ? o.Move.Prints : o.HostObject.GetComponent<SnowPrints>(); var d = pr.Data; var cam = Camera.main; var home = pl.transform.position;
            foreach (var n in Object.FindObjectsByType<NightScene>(FindObjectsSortMode.None)) n.enabled = false; Say("FORCED: warmth and health full, the night scene off, noon, the weather clear, no new machines, no death");
            foreach (var m in Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None)) if (m.GetType().Name == "SwarmLife" || m.GetType().Name == "CrashWatchDeath") m.enabled = false;
            void Noon() { o.Clock.Set(0.5f * DayClock.DayS(o.DaySettings.clock)); if (o.Snow.Weather.Kind != WeatherKind.Clear) o.Snow.SetWeatherNow(WeatherKind.Clear); }
            IEnumerator Hold(float s) { float t = Time.time; while (Time.time - t < s) { Noon(); yield return null; } }
            // the flattest untrodden snow near him with nothing standing on it
            var used = new List<Vector2>(); Vector3 Flat()
            {
                float best = 1e9f; var at = home; for (float z = -90f; z <= 90f; z += 2f) for (float x = -90f; x <= 90f; x += 2f)
                {
                    float r = Mathf.Sqrt(x * x + z * z); if (r < 25f || r > 90f) continue; var q = new Vector2(home.x + x, home.z + z); bool no = false; foreach (var u in used) if ((u - q).magnitude < 14f) no = true; if (no) continue; float lo = 1e9f, hi = -1e9f, least = 1e9f;
                    for (int b = -5; b <= 5; b++) for (int a = -5; a <= 5; a++) { float X = q.x + a, Z = q.y + b; if (!d.Contains(X, Z)) { no = true; continue; } float h = d.SurfaceHeight(X, Z); lo = Mathf.Min(lo, h); hi = Mathf.Max(hi, h); least = Mathf.Min(least, d.LooseDepth(X, Z)); d.Nearest(X, Z, out int gi, out int gj); if (pr.IsHidden(gi, gj)) no = true; }
                    if (no || least < 0.08f || Physics.CheckSphere(new Vector3(q.x, d.SurfaceHeight(q.x, q.y) + 2.7f, q.y), 2.4f)) continue; float c = hi - lo + 0.002f * r; if (c < best) { best = c; at = new Vector3(q.x, d.SurfaceHeight(q.x, q.y), q.y); }
                }
                used.Add(new Vector2(at.x, at.z)); Check(best < 1e8f, $"a flat open place at {at.x:0}, {at.z:0}: {best * 100f:0} cm of height in 10 m, {d.LooseDepth(at.x, at.z) * 100f:0} cm loose snow"); return at;
            }
            void Shots(Vector3 at, string name) { foreach (float m in new[] { 3f, 8f }) { var way = new Vector3(0.6f, 0f, 0.8f); var eye = at - way * m; eye.y = d.SurfaceHeight(eye.x, eye.z) + 1.7f; Still(cam, eye, at, Path.Combine(dir, $"{name}_{m:0}m.png")); } }
            // 1. one footprint
            {
                var at = Flat(); pl.Teleport(at + new Vector3(-4f, 0.3f, -9f), 30f); yield return Hold(4f); at.y = d.SurfaceHeight(at.x, at.z); int n = pr.PressSole(at, new Vector3(0.3f, 0f, 0.95f).normalized, 0.16f, 0.07f, d.FirmHeight(at.x, at.z)); Say($"one footprint pressed: {n} fine points"); yield return Hold(1.5f);
                foreach (bool old in new[] { true, false }) { Both(o, pr, old); yield return null; Noon(); yield return null; Both(o, pr, old); Say($"{(old ? "as it was" : "mended")}: {SnowJoints.Measure(pr, ch, at, 5f)}"); Shots(at, $"1_footprint_{(old ? "was" : "now")}"); }
            }
            // 2. does he leave footprints where he walks: the W key held (a body pushed by its collider has no walking speed, and the feet print only at a walk)
            {
                var at = Flat(); var from = at + new Vector3(-4f, 0f, 0f); from.y = d.SurfaceHeight(from.x, from.z) + 0.2f; pl.Teleport(from, 90f); yield return Hold(3f); int n0 = pr.PressedPoints; float t = Time.time; var p0 = pl.transform.position; GateInput.Begin(); GateInput.Hold(UnityEngine.InputSystem.Key.W, true); float fast = 0f; while (Time.time - t < 4f) { Noon(); GateInput.Tick(); fast = Mathf.Max(fast, pl.Speed); yield return null; } GateInput.Hold(UnityEngine.InputSystem.Key.W, false); GateInput.Tick(); yield return null; GateInput.End(); Say($"the W key held 4 s: {fast:0.0} m/s at most"); at = (p0 + pl.transform.position) * 0.5f; at.y = d.SurfaceHeight(at.x, at.z);
                yield return Hold(1f); int n1 = pr.PressedPoints; float went = (pl.transform.position - p0).magnitude; Check(n1 > n0, $"he walked {went:0.0} m over {d.LooseDepth(at.x, at.z) * 100f:0} cm loose snow and left {n1 - n0} pressed fine points"); Shots(at, "2_walked");
                float deep = 0f; for (float x = -4f; x < 4f; x += 0.1f) for (float z = -0.5f; z <= 0.5f; z += 0.1f) deep = Mathf.Max(deep, pr.PressDepth(at.x + x, at.z + z)); Say($"the deepest print there {deep * 100f:0.0} cm");
            }
            // 3. a fed fire grown into a pit, once each way
            foreach (bool old in new[] { true, false })
            {
                GroundChunks.OldSquare = old; string w = old ? "was" : "now"; var at = Flat(); pl.Teleport(at + new Vector3(-4f, 0.3f, -6f), 30f); yield return Hold(4f); at.y = d.SurfaceHeight(at.x, at.z); var fire = new List<GE.Survival.Fire.WoodPiece>(); float t = Time.time, next = 0f, look = 0f; int looks = 0, open = 0; var most = new SnowJoints.Apart(); int ms0 = pr.Rebuilds + ch.Rebuilds;
                for (int k = 0; k < 6; k++) { float an = k * 1.05f; var p = at + new Vector3(Mathf.Cos(an), 0f, Mathf.Sin(an)) * 1.6f; pr.PressSole(p, new Vector3(-Mathf.Sin(an), 0f, Mathf.Cos(an)), 0.16f, 0.07f, d.FirmHeight(p.x, p.z)); }
                while (Time.time - t < 200f)
                {
                    float s = Time.time - t; Noon(); if (s >= next && fire.Count < 10) { next = s + 12f; var half = Quaternion.Euler(0f, fire.Count * 50f, 0f) * Vector3.right * 0.35f; var on = at + Vector3.up * (0.04f + 0.03f * fire.Count); var q = wood.W.MakeOf(fire.Count < 5 ? "stick" : "log", fire.Count < 5 ? 2f : 8f, fire.Count < 5 ? 0.7f : 0.45f, 0f, on - half, on + half); wood.W.Pieces.Add(q); fire.Add(q); }
                    foreach (var q in fire) for (int i = 0; i < q.S.Length; i++) { q.S[i].Kg = q.S[i].Kg0; if (q.S[i].S != GE.Survival.Fire.SegState.Burning) { q.S[i].S = GE.Survival.Fire.SegState.Burning; q.S[i].Heat = 1f; } }
                    if (s >= look) { look = s + 1f; var g = SnowJoints.Measure(pr, ch, at, 6f); looks++; if (g.Fine > 5e-4f || g.Ground > 5e-4f) open++; if (g.Fine > most.Fine) { most.Fine = g.Fine; most.FineAt = g.FineAt; } if (g.Ground > most.Ground) { most.Ground = g.Ground; most.GroundAt = g.GroundAt; } most.FineN = Mathf.Max(most.FineN, g.FineN); most.GroundN = Mathf.Max(most.GroundN, g.GroundN); if ((int)s % 40 == 0) Say($"   {w}, {s:0} s, {fire.Count} pieces: {g}"); }
                    yield return null;
                }
                Say($"{w}: an open edge in {open} of {looks} looks; the widest in 200 s: {most}; {pr.Rebuilds + ch.Rebuilds - ms0} redraws"); if (!old) Check(most.Fine < 5e-4f && most.Ground < 5e-4f, "mended: no gap of half a millimetre between any two pieces while the fire grew");
                Shots(at, $"3_fire_pit_{w}"); foreach (var q in fire) wood.W.Pieces.Remove(q);
            }
            GroundChunks.OldSquare = false;
        }
    }
}
