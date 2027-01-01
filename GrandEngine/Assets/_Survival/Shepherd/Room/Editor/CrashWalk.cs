using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.CrashWatch;
using GE.Survival.FireScene;
using GE.Survival.Loop.EditorTools;
using GE.Survival.LoopScene.EditorTools;
using GE.Survival.One;
using GE.Survival.Terrain;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.Shepherd.Room.EditorTools
{
    // SHEPHERD-FIGHT-1, the terrain step on the REAL land: the menu's own start of the crash world, then one Shepherd put down in the forest by this check alone (the game itself makes none here yet). It wanders, crosses a natural step,
    // stands at a cliff, and at water. Env: ROOM_OUT = folder, WALK_SEED, WALK_FILM=1.   -executeMethod GE.Survival.Shepherd.Room.EditorTools.CrashWalk.RunAndQuit      needs GE_PLAYLOG_TEST=1
    public static partial class CrashWalk
    {
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static bool wasBig, wasWood; static int seedWas, lastF, fails, errors; static double t0; static string outDir; static ColdBody cb; static TerrainOne T; static OneRig one; static WorldFeel feel; static LandFeel land; static ShepherdDriver F; static WalkFilm film; static Camera shot;
        static void Say(string s) => Debug.Log("CRASHWALK " + s); static void Check(bool ok, string s) { if (!ok) fails++; Say((ok ? "pass: " : "FAIL: ") + s); }
        public static void RunAndQuit()
        {
            outDir = Environment.GetEnvironmentVariable("ROOM_OUT") ?? "Logs/crashwalk"; Directory.CreateDirectory(outDir); var l = LoopSceneTools.Land(); seedWas = l.seed; l.seed = int.Parse(Environment.GetEnvironmentVariable("WALK_SEED") ?? "1"); t0 = EditorApplication.timeSinceStartup; wasBig = l.shape.valley.land12k; wasWood = l.shape.valley.deadForest; if (Environment.GetEnvironmentVariable("WALK_FOREST") == "1") l.shape.valley.deadForest = true; // its dead forest; put back at the end
            Application.logMessageReceived += Heard; jobs.Push(All()); EditorApplication.update += Step; EditorApplication.delayCall += SleeperStart.Play;
        }
        static void Heard(string s, string st, LogType t) { if (t == LogType.Exception || t == LogType.Error || t == LogType.Assert) { if (st != null && st.Contains("UnityEditor.Search")) return; errors++; } }
        static void Step()
        {
            if (EditorApplication.timeSinceStartup - t0 > 4500 || errors > 200) { Check(false, errors > 200 ? "a flood of errors" : "out of time"); Done(); return; } if (!EditorApplication.isPlaying || Time.frameCount == lastF) return; lastF = Time.frameCount; GateInput.Tick(); if (!cb) cb = UnityEngine.Object.FindAnyObjectByType<ColdBody>(); if (cb) cb.Warmth = cb.Health = 100f;
            try { var j = jobs.Peek(); if (j.MoveNext()) { if (j.Current is IEnumerator k) jobs.Push(k); } else { jobs.Pop(); if (jobs.Count == 0) Done(); } } catch (Exception e) { Debug.LogException(e); fails++; Done(); }
        }
        static void Done() { EditorApplication.update -= Step; Application.logMessageReceived -= Heard; { var l = LoopSceneTools.Land(); l.seed = seedWas; l.shape.valley.land12k = wasBig; l.shape.valley.deadForest = wasWood; } Say($"done: {fails} failed, {errors} errors in the log"); EditorApplication.Exit(fails > 0 ? 1 : 0); }
        static IEnumerator Secs(float s) { float t = Time.time + s; while (Time.time < t) yield return null; }
        static float Dist(Vector3 a, Vector3 b) => new Vector2(a.x - b.x, a.z - b.z).magnitude; static float H(float x, float z) => T.Ground.SurfaceHeight(x, z); static Vector3 On(float x, float z) => new Vector3(x, H(x, z), z);
        static IEnumerator Look(string name, Vector3 off, float up = 2f)
        {
            if (!shot) shot = new GameObject("walk camera").AddComponent<Camera>(); shot.CopyFrom(Camera.main); var a = shot.GetComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>() ?? shot.gameObject.AddComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>(); a.renderPostProcessing = true; shot.depth = 50; shot.fieldOfView = 50f; var p = F.Squad.At + off; p.y = Mathf.Max(p.y, H(p.x, p.z) + 1.2f); shot.transform.position = p; shot.transform.LookAt(F.Squad.At + Vector3.up * up); shot.enabled = true; yield return null; ScreenCapture.CaptureScreenshot(Path.GetFullPath(Path.Combine(outDir, name + ".png"))); yield return null; yield return null; shot.enabled = false;
        }
        static void Him(Vector3 p) { p = On(p.x, p.z); one.Move.Place(p, 0f); }
        static IEnumerator New(Vector3 at, int seed) { if (F) UnityEngine.Object.Destroy(F.gameObject); yield return null; F = OnLand.Make(7, seed, at, 1, T, feel, 110f, 1f, out land); land.Built = c => c.GetComponentInParent<GE.Survival.Hold.HoldPiece>(); F.Players = () => Array.Empty<Seen>(); yield return null; }
        static IEnumerator Walk(Vector3 to, float s, WalkWatch w, string pic, Func<bool> when, bool filmed)
        {
            float end = Time.time + s; bool did = false, closed = false; while (Time.time < end && F.Squad.Path.Walks && Dist(F.Squad.At, to) > 0.6f) { w.Tick(Time.deltaTime); closed |= land.Closed(F.Squad.At); Film(filmed); if (!did && when != null && when()) { did = true; yield return Look(pic, Side(6.5f)); } yield return null; } if (closed) Check(false, "it stood where the land closes (water, thin ice, the edge)");
        }
        static Vector3 Side(float m) { var q = Quaternion.Euler(0f, F.Crane.Yaw, 0f); Vector3 best = q * new Vector3(-m, 2.2f, m * 0.4f); foreach (float a in new[] { -90f, 90f, -50f, 50f, -130f, 130f }) { var o = q * Quaternion.Euler(0f, a, 0f) * Vector3.forward * m + Vector3.up * 2.2f; if (!Physics.Linecast(F.Squad.At + o, F.Squad.At + Vector3.up * 2f, FightBits.World, QueryTriggerInteraction.Ignore)) return o; } return best; }
        static Vector3 filmOff; static float filmT; static void Film(bool on) { if (film == null || !on) return; if ((filmT -= Time.deltaTime) <= 0f) { filmT = 3f; filmOff = Side(8.5f); } var p = F.Squad.At + filmOff; p.y = Mathf.Max(p.y, H(p.x, p.z) + 1.2f); film.Tick(p, F.Squad.At + Vector3.up * 2f); }

        static IEnumerator All()
        {
            Time.captureFramerate = 30; while (true) { T = UnityEngine.Object.FindAnyObjectByType<TerrainOne>(); one = UnityEngine.Object.FindAnyObjectByType<OneRig>(); var r = CrashWatchRig.I; if (T && T.Ready && one && one.Ready && r && r.StartSettled) break; yield return null; } yield return Secs(4f); var wake = T.Player.transform.position; Say($"the crash world stands at {EditorApplication.timeSinceStartup - t0:0} s, seed {T.Seed}; he at ({wake.x:0}, {wake.z:0})"); GateInput.Begin();
            var mine = T.Player.GetComponentsInChildren<Collider>(true); var wood = UnityEngine.Object.FindAnyObjectByType<WoodFireRig>(); feel = new WorldFeel(H, c => Array.IndexOf(mine, c) >= 0 || c == (wood && wood.Hold != null ? wood.Hold.KeepOut : null)); var ask = new LandFeel(T, feel, ShepherdNumbers.Now); if (Environment.GetEnvironmentVariable("WALK_FILM") == "1") film = new WalkFilm(Path.Combine(outDir, "film"));
            yield return Hull(wake); if (Environment.GetEnvironmentVariable("WALK_HULL") == "1") { GateInput.End(); yield break; }
            WalkWatch w;
            // 1. natural steps of 0.7 to 1.1 m, and a cliff, near him first
            var steps = new List<(Vector3 a, Vector3 b, float up)>(); var cliffs = new List<(Vector3 foot, Vector3 top, float up)>();
            for (int i = 0; i < 9000; i++) { float ang = i * 2.399f, m = 12f + Mathf.Sqrt(i) * 2.2f; var p = On(wake.x + Mathf.Sin(ang) * m, wake.z + Mathf.Cos(ang) * m); for (int k = 0; k < 4; k++) { var d = Quaternion.Euler(0f, k * 90f + i, 0f) * Vector3.forward; float rise = H(p.x + d.x * 2f, p.z + d.z * 2f) - p.y; if (rise > 3f && cliffs.Count < 400) cliffs.Add((On(p.x - d.x * 5f, p.z - d.z * 5f), On(p.x + d.x * 9f, p.z + d.z * 9f), rise)); if (steps.Count < 60 && m < 120f) { float y0 = feel.Ground(p, 1.4f), y1 = feel.Ground(p + d * 0.7f, 1.4f); if (y1 - y0 > 0.7f && y1 - y0 < 1.08f && Mathf.Abs(y0 - p.y) < 0.2f) steps.Add((On(p.x - d.x * 4f, p.z - d.z * 4f), On(p.x + d.x * 3.6f, p.z + d.z * 3.6f), y1 - y0)); } } if (i % 300 == 0) yield return null; }
            Say($"{steps.Count} natural steps of 0.7 to 1.1 m within 120 m, {cliffs.Count} cliff feet"); int over = 0, tried = 0;
            foreach (var s in steps) { if (tried >= 4) break; if (ask.Closed(s.a) || !feel.Room(s.a, 1f, 1.2f, 4.2f)) continue; Him(s.a + new Vector3(9f, 0f, 3f)); yield return Secs(1.5f); yield return New(s.a, 21 + tried); if (!F.Squad.Path.Go(s.a, s.b, 160f)) continue; if (F.Walk.LengthM > 10f) continue; tried++; w = new WalkWatch(F, H) { Sink = land.Sink }; float y0 = F.Squad.At.y; yield return Walk(s.b, 160f, w, "c2_step_" + tried, () => F.Squad.At.y > y0 + s.up * 0.5f, true); bool top = w.HighStep >= s.up * 0.9f && Dist(F.Squad.At, s.b) < ShepherdNumbers.Now.wanderArriveM + 0.3f; /* a foot stood on its top beside the other at its foot, and it came past: on a single block the body itself rises only half */ if (top) over++; Say($"step of {s.up:0.00} m at ({s.b.x:0}, {s.b.z:0}): {(top ? "walked" : "NOT walked")}, {Dist(F.Squad.At, s.b):0.0} m from its goal, {w.Say}"); }
            Check(tried == 0 || over == tried, $"natural steps: {over} of {tried} walked up (0 tried = no natural step in reach that it has room for)");
            int cl = 0; foreach (var c in cliffs.OrderBy(c => Dist(c.foot, wake))) { if (cl >= 3) break; if (ask.Closed(c.foot) || !feel.Room(c.foot, 1f, 1.2f, 4.2f)) continue; cl++; Him(c.foot + (c.foot - c.top).normalized * 9f); yield return Secs(2f); yield return New(c.foot, 31 + cl); bool way = F.Squad.Path.Go(c.foot, c.top, 600f); float len = F.Walk.LengthM; w = new WalkWatch(F, H) { Sink = land.Sink }; if (way) yield return Walk(c.top, 600f, w, "c3_cliff_" + cl, () => F.Squad.At.y > c.foot.y + 1.5f, true); else { ShepherdNumbers.Now.wanderHomeM = 25f; float e2 = Time.time + 150f; while (Time.time < e2) { w.Tick(Time.deltaTime); yield return null; } yield return Look("c3_cliff_" + cl, Side(8f)); } Check(w.StuckS < 9f, $"cliff of {c.up:0.0} m at ({c.foot.x:0}, {c.foot.z:0}), straight {Dist(c.foot, c.top):0} m: {(way ? $"a way round of {len:0} m, {(Dist(F.Squad.At, c.top) < 2.2f ? "walked" : "NOT walked to its end")}" : "no way up in reach: it wandered elsewhere")}; {w.Say}"); }
            // 3. water
            var g = T.Ground; var wet = Vector3.zero; bool hasWet = false; for (int i = 0; i < 20000 && !hasWet; i++) { float ang = i * 2.399f, m = 10f + Mathf.Sqrt(i) * 2.5f, x = wake.x + Mathf.Sin(ang) * m, z = wake.z + Mathf.Cos(ang) * m; if (g.Contains(x, z) && ask.Closed(new Vector3(x, 0f, z)) && g.Contains(x + 20f, z) && g.Contains(x - 20f, z)) { wet = On(x, z); hasWet = true; } } Say(hasWet ? $"water it may not enter at ({wet.x:0}, {wet.z:0}), {Dist(wet, wake):0} m off" : "no closed water in the land's window"); if (hasWet) { var d = (wake - wet); d.y = 0f; d.Normalize(); var a = wet; for (int i = 0; i < 40 && (ask.Closed(a) || !feel.Room(a, 1f, 1.2f, 4.2f)); i++) a = On(a.x + d.x, a.z + d.z); var b = wet; for (int i = 0; i < 60 && ask.Closed(b); i++) b = On(b.x - d.x, b.z - d.z); Him(a + d * 8f); yield return Secs(2f); yield return New(a, 41); bool way = F.Squad.Path.Go(a, b, 200f); Say($"from one shore to the other, {Dist(a, b):0} m straight: {(way ? $"round, {F.Walk.LengthM:0} m" : "no way in reach, it does not set out")}"); w = new WalkWatch(F, H) { Sink = land.Sink }; if (way) yield return Walk(b, 200f, w, "c4_water", () => w.M > 5f, false); else yield return Look("c4_water", Side(8f)); Say(w.Say); }
            // 1. the crash forest: it wanders by its own rule about a place 60 m from the wreck
            var spot = Vector3.zero; bool found = false; for (int i = 0; i < 400 && !found; i++) { float a = i * 2.399f, m = 50f + i * 0.15f; var p = On(wake.x + Mathf.Sin(a) * m, wake.z + Mathf.Cos(a) * m); if (!ask.Closed(p) && feel.Room(p, 1.5f, 1.2f, 4.2f) && T.Gen.InForest(p.x, p.z)) { spot = p; found = true; } } if (!found) { int c0 = 0, c1 = 0, c2 = 0; var names = new Dictionary<string, int>(); for (int i = 0; i < 400; i++) { float a = i * 2.399f, m = 50f + i * 0.15f; var p = On(wake.x + Mathf.Sin(a) * m, wake.z + Mathf.Cos(a) * m); if (ask.Closed(p)) c0++; if (!T.Gen.InForest(p.x, p.z)) c2++; var s = feel.What(p, 1.5f, 1.2f, 4.2f); if (s != "") { c1++; names.TryGetValue(s, out int k); names[s] = k + 1; } } Say($"400 places: {c0} on closed land, {c1} with something in the way, {c2} outside the forest; {string.Join("; ", names.OrderByDescending(x => x.Value).Take(6).Select(x => x.Value + " " + x.Key))}"); for (int i = 0; i < 1500 && !found; i++) { float a = i * 2.399f, m = 40f + i * 0.06f; var p = On(wake.x + Mathf.Sin(a) * m, wake.z + Mathf.Cos(a) * m); if (!ask.Closed(p) && feel.Room(p, 1f, 1.2f, 4.2f)) { spot = p; found = true; } } }
            Check(found, $"a place in the forest at ({spot.x:0}, {spot.z:0}), {Dist(spot, wake):0} m from him"); if (!found) yield break;
            { var dc = one.DaySettings.clock; float cyc = DayClock.CycleS(dc), best = -1f; for (float t = 0f; t < cyc; t += 5f) { float l = DayClock.Daylight(dc, t); if (l > best) { best = l; one.Clock.Set(t); } } } yield return Secs(6f); Say($"it is day: {!one.Clock.Night}"); yield return Wander1("crash", spot, 240f, true, ask);
            // a real forest: the nearest the land's own map names
            var wood1 = Vector3.zero; for (int i = 0; i < 40000 && wood1 == Vector3.zero; i++) { float a = i * 2.399f, m = 60f + Mathf.Sqrt(i) * 8f, x = wake.x + Mathf.Sin(a) * m, z = wake.z + Mathf.Cos(a) * m; int inn = 0; for (int k = 0; k < 8; k++) if (T.Gen.InForest(x + Mathf.Sin(k * 0.785f) * 35f, z + Mathf.Cos(k * 0.785f) * 35f)) inn++; if (inn == 8) wood1 = new Vector3(x, 0f, z); }
            Say($"the nearest forest by the land's map: ({wood1.x:0}, {wood1.z:0}), {Dist(wood1, wake):0} m off"); if (wood1 != Vector3.zero) { Him(wood1); yield return Secs(12f); Him(wood1); yield return Secs(4f); bool ok = false; for (int i = 0; i < 400 && !ok; i++) { float a = i * 2.399f, m = 6f + i * 0.08f; var p = On(wood1.x + Mathf.Sin(a) * m, wood1.z + Mathf.Cos(a) * m); if (!ask.Closed(p) && feel.Room(p, 1f, 1.2f, 4.2f)) { spot = p; ok = true; } } Check(ok, "room for it among the trees"); if (ok) yield return Wander1("forest", spot, 240f, true, ask); }
            film?.End(); if (film != null) Say($"film {film.Frames} frames"); GateInput.End();
        }
        static IEnumerator Wander1(string name, Vector3 spot, float secs, bool filmed, LandFeel ask)
        {
            Him(spot + new Vector3(12f, 0f, 0f)); yield return Secs(4f); ShepherdNumbers.Now.wanderHomeM = 40f; yield return New(spot, 11); var w = new WalkWatch(F, H) { Sink = land.Sink }; float end = Time.time + secs, next = 0f, far = 0f, rough = 0f; int legs = 0; bool was = false; int pics = 0; double ms = 0, most = 0; int lines = F.Feel.Casts;
            while (Time.time < end) { w.Tick(Time.deltaTime); Film(filmed && Time.time > end - 60f); var q = F.Squad; far = Mathf.Max(far, Dist(q.At, spot)); rough = Mathf.Max(rough, Mathf.Abs(H(q.At.x + 1f, q.At.z) - q.At.y)); if (q.Path.Walks && !was) legs++; was = q.Path.Walks; if (ask.Closed(q.At)) { Check(false, "stood on closed land"); break; } if (Dist(q.At, T.Player.transform.position) > 30f) Him(q.At + new Vector3(10f, 0f, 4f)); if (Time.time > next) { next = Time.time + 60f; yield return Look("c1_" + name + pics++, Side(6.5f)); } yield return null; }
            Check(legs > 1 && w.M > secs * 0.15f, name + $": {legs} legs, at most {far:0} m from home, {w.Say}"); Check(w.StuckS < 9f, name + ": never on the spot"); Check(w.WorstOff < 0.15f, name + ": soles on the ground"); Check(w.EndHigh < 0.15f && w.EndLow > -0.2f, name + " " + w.Staff); { var m = land.Marks.Metres; Say($"staff over snow {m[0]:0} m, soil {m[1]:0}, ice {m[2]:0}, rock {m[3]:0}, floor {m[4]:0}"); } Say($"looked {F.Walk.Plans} times for a way, {F.Walk.NoWay} without one, again {F.Walk.Again}, held {F.HeldUp}; {(F.Feel.Casts - lines) / (secs * 30f):0.0} casts a frame; sight here: day {new SightAir().Range(false, true):0} m, night {new SightAir().Range(true, true):0} m; the fog hides {new SightAir().Hides(35f):0.00} at 35 m, the patrol's own sum {CrashWatchRig.I.FogShare(35f):0.00}");
        }
    }
}
