using System.Collections;
using System.Collections.Generic;
using GE.Survival.Fire;
using GE.Survival.One;
using GE.Survival.Snow;
using Unity.Profiling;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.FireScene.EditorTools
{
    // FIRE2-REST gate (Coder 4, the Lead's proof list 12-12). Survival_Fire2 in Play, no keys (the rig's own calls), stills + results.txt:
    //   1 crib: 8 tinder pieces + 6 layers of logs + 5 of branches (30), each put down by PlaceAt (drops, settles, freezes); lit; burned
    //     until it is down (or 45 scene-min). A row every 60 scene-s: pieces, awake, woken, the worst float, the most any piece rose,
    //     what each rests on (cold wood / burning or charred wood / ground), ms a physics step. Rises over 2 cm after the crib
    //     settled are classed (RiseWatch): TIP (levered: the lower end rose under 1.5 cm and under a quarter of the higher) passes; FAIL on a POP over 3 cm. Settled pieces
    //     inside each other: a logged number (a burning pile hides it), FAIL only over 6 cm (a guard). Stills from the side (low,
    //     2 m off, the body behind the camera): built, 1, 3, 8 min, end.
    //   1b floating log (the director's): a small pile lit, a log put on it after 1 min: it must rest on wood (never over 2 cm above
    //     what holds it while settled) and sink as the pile burns down. Side stills: put on, 1 min, 5 min, end. PASS / FAIL.
    //   2 cost: 100 pieces lying about (settled, frozen): ms a physics step frozen and while all 100 settle; draw calls (60 frames)
    //     with and without the 100 (the bodies draw nothing: the count is the wood's own cylinders).
    //   3 dig: a log on deep snow, the snow under its middle scooped out (the shovel's own Scoop): it drops, settles and is frozen
    //     again on what is left. Stills before / after.
    //   4 bury: snow piled over a frozen log leaves it where it lies and covers it (scooped out after: held while under the snow);
    //     a log put down on pressed snow rests on the top, never in it (the packed-snow fall-through).
    //   6 draw (WOOD-DRAW; alone: RunDraw): 100 pieces + the camp, a fire lit, day and night, the old path then instanced:
    //     draw calls, setpass, main / render thread ms, stills 10_draw_* to compare the look.
    //   5 slope: a log (across) and a stick (along) put down on a ~20 degree snow ramp: where they stop, any creep in 30 s after.
    //   unity command --project-path . script eval "GE.Survival.FireScene.EditorTools.Fire2RestGate.Run(); 1"
    public static class Fire2RestGate
    {
        const string Dir = "../reports/playtest/2026-12-12_fire2rest/";
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static bool running; static double t0; static int errors;
        static readonly List<string> results = new List<string>(); static string still; static Grabber grab;
        static OneRig O => Object.FindAnyObjectByType<OneRig>();
        static WoodFireRig R => Object.FindAnyObjectByType<WoodFireRig>();
        static WoodFireRig rig; static float day;

        [MenuItem("Survival/FIRE2-REST gate (crib, cost, dig, bury, slope)")]
        // WOOD-DRAW leg alone (before/after draw calls and frame time, stills of both paths)
        [MenuItem("Survival/WOOD-DRAW gate (old vs instanced wood)")]
        public static void RunDraw() { drawOnly = true; Run(); }
        // the crib leg alone (never-sleeps step 0: who wakes the crib)
        [MenuItem("Survival/FIRE2-REST crib leg only")]
        public static void RunCrib() { cribOnly = true; Run(); }
        static bool drawOnly, cribOnly;
        public static bool Busy => running;
        public static void Run()
        {
            if (EditorApplication.isPlaying) { Debug.LogError("FIRE2REST: stop Play first"); return; }
            running = true; errors = 0; results.Clear(); still = null;
            System.IO.Directory.CreateDirectory(Dir); foreach (var f in System.IO.Directory.GetFiles(Dir, "*.png")) System.IO.File.Delete(f);
            System.IO.File.WriteAllText(Dir + "results.txt", $"FIRE2-REST gate {System.DateTime.Now:yyyy-MM-dd HH:mm}, {SystemInfo.processorType}, Unity {Application.unityVersion}\n");
            Application.logMessageReceived += OnLog;
            EditorSceneManager.OpenScene("Assets/_Survival/Scenes/Survival_Fire2.unity");
            jobs.Clear(); jobs.Push(Gate()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step; EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static void OnLog(string msg, string stack, LogType type) { if (type == LogType.Error || type == LogType.Exception) { errors++; if (errors < 4) Log("error: " + msg); } }
        static void Log(string s) { results.Add(s); Debug.Log("FIRE2REST " + s); try { System.IO.File.AppendAllText(Dir + "results.txt", s + "\n"); } catch (System.Exception) { } }
        static void Done(string why)
        {
            SideCam(false); running = false; EditorApplication.update -= Step; Application.logMessageReceived -= OnLog; Time.captureDeltaTime = 0f;
            foreach (var r in recs) r.Dispose(); recs.Clear();
            Log($"done ({why}), errors {errors}");
            EditorApplication.isPlaying = false;
        }
        static void Step()
        {
            if (!running) return;
            if (EditorApplication.timeSinceStartup - t0 > 5400) { Done("timeout"); return; }
            if (!EditorApplication.isPlaying) return;
            try { while (jobs.Count > 0) { var top = jobs.Peek(); if (top.MoveNext()) { if (top.Current is IEnumerator inner) { jobs.Push(inner); continue; } break; } jobs.Pop(); } if (jobs.Count == 0) Done("done"); }
            catch (System.Exception e) { Log("exception: " + e); Done("exception"); }
        }
        static void Keep() { var o = O; if (o && o.Clock != null) o.Clock.Set(day); }
        static IEnumerator Frames(int n) { int f = Time.frameCount + n; while (Time.frameCount < f) { Keep(); yield return null; } }
        // scene time at a quarter second a frame (under the physics' 1/3 s cap: every fixed step runs)
        static IEnumerator SceneSeconds(float s) { float till = rig.SceneS + s; Time.captureDeltaTime = 0.25f; while (rig.SceneS < till) { Keep(); yield return null; } Time.captureDeltaTime = 1f / 30f; }
        // until no body is awake (or the cap)
        static IEnumerator Settled(float capS = 12f) { float till = rig.SceneS + capS; Time.captureDeltaTime = 1f / 50f; yield return Frames(3); while (rig.Bodies.AwakeN > 0 && rig.SceneS < till) { Keep(); yield return null; } Time.captureDeltaTime = 1f / 30f; }

        static IEnumerator Gate()
        {
            float give = Time.realtimeSinceStartup + 120f; while ((!O || !O.Ready || !R || !R.Ready) && Time.realtimeSinceStartup < give) yield return null;
            var o = O; rig = R; if (!o || !o.Ready || !rig || !rig.Ready || rig.Bodies == null) { Log("scene not ready"); yield break; }
            if (!grab) grab = rig.gameObject.AddComponent<Grabber>();
            var ds = o.DaySettings.clock; day = DayClock.DayS(ds) * 0.3f;
            Log($"snow field on the rig's ground: {ReferenceEquals(o.Snow.Field.Data, o.Valley.Ground)}; fixed step {Time.fixedDeltaTime * 1000f:0} ms");
            rig.InputOn = false;
            if (drawOnly) { drawOnly = false; yield return DrawLeg(); rig.InputOn = true; rig.Setup(); yield break; }
            yield return Crib();
            if (cribOnly) { cribOnly = false; rig.InputOn = true; rig.Setup(); yield break; }
            yield return FloatingLog();
            yield return Cost();
            yield return Dig();
            yield return Rise();
            yield return Slope();
            yield return DrawLeg();
            rig.InputOn = true; rig.Setup();
        }

        static Vector3 Ground(Vector3 at) { at.y = O.Valley.Ground.SurfaceHeight(at.x, at.z); return at; }
        static float Len(string kind) { foreach (var k in WoodFire.Kinds) if (k.kind == kind) return k.len; return 0.5f; }
        static WoodPiece Put(string kind, Vector3 at, Vector3 dir, float wet = 0.1f)
        {
            float len = Len(kind); var p = rig.W.Make(kind, wet, at - dir * len * 0.5f, at + dir * len * 0.5f); rig.W.Pieces.Add(p); rig.PlaceAt(p, at, dir); return p;
        }
        static Vector3 Away(float m) { var d = (rig.CampAt - rig.StoreAt); d.y = 0f; return Ground(rig.CampAt + d.normalized * m); }
        static IEnumerator Look(Vector3 at, float back, float pitch)
        {
            var o = O; var d = (rig.CampAt - rig.StoreAt); d.y = 0f; d.Normalize(); var from = Ground(at - d * back); float yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
            o.Move.Place(from, yaw); o.Valley.Camera.Yaw = yaw; o.Valley.Camera.Pitch = pitch; yield return Frames(20);
        }
        // the crib's stills: a camera from the side, low (0.35 m), 2 m off, the body put behind it (out of the line); set before each render
        static Vector3 camAt, camLook; static bool camOn;
        static IEnumerator SideLook(Vector3 at)
        {
            var d = (rig.CampAt - rig.StoreAt); d.y = 0f; d.Normalize(); var side = Vector3.Cross(Vector3.up, d).normalized;
            camAt = Ground(at + side * 2f) + Vector3.up * 0.35f; camLook = at + Vector3.up * 0.3f;
            var body = Ground(at + side * 3.5f); O.Move.Place(body, Mathf.Atan2(side.x, side.z) * Mathf.Rad2Deg);
            SideCam(true); yield return Frames(10);
        }
        static void SideCam(bool on)
        {
            if (on == camOn) return; camOn = on;
            if (on) UnityEngine.Rendering.RenderPipelineManager.beginCameraRendering += AimCam; else UnityEngine.Rendering.RenderPipelineManager.beginCameraRendering -= AimCam;
        }
        static void AimCam(UnityEngine.Rendering.ScriptableRenderContext ctx, Camera cam)
        {
            if (cam != Camera.main) return; cam.transform.SetPositionAndRotation(camAt, Quaternion.LookRotation(camLook - camAt, Vector3.up));
        }
        static IEnumerator Shot(string name) { still = name; while (still != null) { Keep(); yield return null; } }

        // ---- 1: the crib ----
        static IEnumerator Crib()
        {
            rig.Setup(); yield return Frames(5); rig.Bodies.MsMax = 0f;
            var at = Away(4f); var fx = Vector3.forward; var fz = Vector3.right; var crib = new List<WoodPiece>();
            // the tinder: twigs crossed, sticks over them
            for (int k = 0; k < 4; k++) crib.Add(Put("twig", at + fx * ((k - 1.5f) * 0.03f), Quaternion.Euler(0f, k * 45f, 0f) * fz));
            yield return Settled();
            for (int k = 0; k < 4; k++) crib.Add(Put("stick", at + fz * ((k - 1.5f) * 0.04f), Quaternion.Euler(0f, 90f + k * 30f, 0f) * fz));
            yield return Settled();
            // the cabin: pairs at +-0.17 m, each layer across the last
            for (int layer = 0; layer < 11; layer++)
            {
                string kind = layer < 6 ? "log" : "branch"; var along = layer % 2 == 0 ? fx : fz; var across = layer % 2 == 0 ? fz : fx;
                crib.Add(Put(kind, at + across * 0.17f, along)); crib.Add(Put(kind, at - across * 0.17f, along));
                yield return Settled();
            }
            Log($"crib: {crib.Count} pieces put; settle ms a step worst {rig.Bodies.MsMax:0.000}; woken {rig.Bodies.Rest.Woken}; top at {Top(crib) - at.y:0.00} m over the snow");
            yield return SideLook(at); yield return Shot("01_crib_built"); SideCam(false);
            // the crib is settled here: rises from now on are classed (tip / pop); settled pieces inside each other measured
            var rw = new RiseWatch(); rw.Start(crib);
            float inside = 0f, insideAny = 0f; string insideWho = "";
            float built = rig.Bodies.Deepest(out var builtWho, true);
            foreach (var p in crib) if (p.Kind == "twig") { rig.W.Light(p, p.Mid, true); break; }
            // never-sleeps step 0 (the Lead 12-12): who wakes the crib's wood (a row of wakes by reason each minute; a pop names its
            // piece's last wakes) and how far the snow under it went down
            var ww = new WakeWatch(); ww.Attach(rig.Bodies, O.Valley.Ground); rw.Context = q => ww.Recent(q);
            float snow0 = O.Valley.Ground.SurfaceHeight(at.x, at.z);
            Log($"crib: settled pieces inside each other at the start {built:0.000} m ({builtWho})");
            Log("crib: lit a twig. t | pieces | awake | woken (total) | worst float m | most risen m | on cold wood / on burning or charred wood / on the ground | ms a step avg / worst | burning");
            rig.Bodies.MsSum = 0; rig.Bodies.MsN = 0; rig.Bodies.MsMax = 0f;
            float start = rig.SceneS, cap = 45f * 60f; var shots = new[] { 1f, 3f, 8f }; int shot = 0;
            while (rig.SceneS - start < cap)
            {
                for (int k = 0; k < 240; k++)
                {
                    Time.captureDeltaTime = 0.25f; Keep(); ww.NowMin = (rig.SceneS - start) / 60f; yield return null;
                    foreach (var p in crib)
                    {
                        if (!rig.W.Pieces.Contains(p) || p.Held) continue;
                        rw.Check(p, (rig.SceneS - start) / 60f);
                    }
                    float din = rig.Bodies.Deepest(out var dwho, true); if (din > inside) { inside = din; insideWho = $"{dwho} at {(rig.SceneS - start) / 60f:0.0} min"; }
                    insideAny = Mathf.Max(insideAny, rig.Bodies.Deepest(out _));
                }
                Time.captureDeltaTime = 1f / 30f;
                int left = 0, burning = 0; foreach (var p in crib) if (rig.W.Pieces.Contains(p)) { left++; if (p.AnyBurning) burning++; }
                Row(crib, rig.SceneS - start, Mathf.Max(rw.TipMax, rw.PopMax), burning);
                Log($"        wakes this minute: {ww.Window()}; snow top under the crib {O.Valley.Ground.SurfaceHeight(at.x, at.z) - snow0:+0.000;-0.000} m since lit; pops so far {rw.Pops} (first classing {rw.OldPops}, second {rw.BothUpPops})");
                if (shot < shots.Length && rig.SceneS - start >= shots[shot] * 60f) { yield return SideLook(at); yield return Shot($"0{shot + 2}_crib_{shots[shot]:0}min"); SideCam(false); shot++; }
                if (left == 0 || (burning == 0 && rig.SceneS - start > 120f && !AnyHot(crib))) break;
            }
            yield return Settled(); Row(crib, rig.SceneS - start, Mathf.Max(rw.TipMax, rw.PopMax), 0);
            Log($"crib: {rw.Line}");
            Log($"crib: wakes in all {ww.Total} (the per-minute rows above say by what)"); ww.Detach();
            Log($"crib: settled pieces inside each other most {inside:0.000} m ({insideWho}); while awake most {insideAny:0.000} m; ms a physics step avg {rig.Bodies.MsSum / Mathf.Max(1, rig.Bodies.MsN):0.000} worst {rig.Bodies.MsMax:0.000} over {rig.Bodies.MsN} steps; shrunk {rig.Bodies.Shrunk}, floor hits {rig.Bodies.FloorHits}, lifted {rig.Bodies.Rest.Lifted}; last wake: {rig.Bodies.Rest.LastWakeWhy}");
            Log($"crib rise: {(rw.Fail ? "FAIL" : "PASS")} (no pop over 3 cm; a tip = the lower end rose under 1.5 cm and under a quarter of the higher, passes: tips {rw.Tips}, most {rw.TipMax:0.000} m; pops {rw.Pops}, most {rw.PopMax:0.000} m {rw.PopWho}; first classing's pops {rw.OldPops}, most {rw.OldPopMax:0.000} m; second's (both ends up) {rw.BothUpPops}, most {rw.BothUpPopMax:0.000} m)");
            Log($"crib inside: {(inside > 0.06f ? "FAIL" : "logged")} {inside:0.000} m settled ({insideWho}) (guard: FAIL only over 6 cm)");
            yield return SideLook(at); yield return Shot("05_crib_end"); SideCam(false);
            yield return DrawCalls("crib end");
        }
        // ---- 1b: the director's floating log: a log put on a burning pile rests on wood and sinks as the pile burns down ----
        static IEnumerator FloatingLog()
        {
            rig.Setup(); yield return Frames(5);
            var at = Away(4f) + Vector3.right * 2.5f; at = Ground(at); var fx = Vector3.forward; var fz = Vector3.right; var pile = new List<WoodPiece>();
            for (int k = 0; k < 4; k++) pile.Add(Put("twig", at + fx * ((k - 1.5f) * 0.03f), Quaternion.Euler(0f, k * 45f, 0f) * fz));
            yield return Settled();
            for (int k = 0; k < 4; k++) pile.Add(Put("stick", at + fz * ((k - 1.5f) * 0.04f), Quaternion.Euler(0f, 90f + k * 30f, 0f) * fz));
            yield return Settled();
            for (int k = 0; k < 4; k++) { var d = k % 2 == 0 ? fx : fz; pile.Add(Put("branch", at + (k % 2 == 0 ? fz : fx) * ((k < 2 ? 1f : -1f) * 0.08f), d)); yield return Settled(); }
            foreach (var p in pile) if (p.Kind == "twig") { rig.W.Light(p, p.Mid, true); break; }
            float start = rig.SceneS; yield return SceneSeconds(60f);
            // the log put on the burning pile
            var log = Put("log", at, Vector3.Normalize(fx + fz)); yield return Settled(); var b = rig.Bodies.Of(log);
            float put = log.Mid.y, ground = Ground(log.Mid).y; float r0 = WoodFireRig.VisR(log);
            Log($"floating log: put on the pile after 1 min: its underside {put - r0 - ground:0.000} m over the snow; on {(Under(log, out float g0) != null && g0 < 0.03f ? "wood" : "the snow")}; gap {b.GapBelow(1f):0.000}");
            yield return SideLook(at); yield return Shot("f1_float_put_on"); SideCam(false);
            float worstGap = 0f; float t0 = rig.SceneS; var shots = new[] { 1f, 5f }; int shot = 0;
            while (rig.SceneS - t0 < 20f * 60f && rig.W.Pieces.Contains(log))
            {
                yield return SceneSeconds(15f);
                if (!rig.W.Pieces.Contains(log)) break;
                if (b.Frozen) worstGap = Mathf.Max(worstGap, b.GapBelow(1f));
                if (shot < shots.Length && rig.SceneS - t0 >= shots[shot] * 60f) { yield return SideLook(at); yield return Shot($"f{shot + 2}_float_{shots[shot]:0}min"); SideCam(false); shot++; }
                if (!AnyHot(pile) && rig.SceneS - t0 > 120f) break;
            }
            yield return Settled();
            bool gone = !rig.W.Pieces.Contains(log); float sank = gone ? put - ground : put - log.Mid.y;
            if (!gone && b.Frozen) worstGap = Mathf.Max(worstGap, b.GapBelow(1f));
            Log($"floating log: after {(rig.SceneS - t0) / 60f:0.0} min: {(gone ? "burned away" : $"sank {sank:0.000} m, its underside {log.Mid.y - WoodFireRig.VisR(log) - Ground(log.Mid).y:0.000} m over the snow")}; most it hung over what holds it while settled {worstGap:0.000} m; pile left {pile.FindAll(p => rig.W.Pieces.Contains(p)).Count}/{pile.Count}");
            Log($"floating log: {(worstGap <= 0.02f && sank > 0.03f ? "PASS" : "FAIL")} (rests on wood: hung at most {worstGap:0.000} m (limit 0.02); sank {sank:0.000} m (needs over 0.03))");
            yield return SideLook(at); yield return Shot("f4_float_end"); SideCam(false);
        }
        static bool AnyHot(List<WoodPiece> l) { foreach (var p in l) if (rig.W.Pieces.Contains(p) && p.AnyHot) return true; return false; }
        static float Top(List<WoodPiece> l) { float t = -1e9f; foreach (var p in l) t = Mathf.Max(t, Mathf.Max(p.A.y, p.B.y) + WoodFireRig.VisR(p)); return t; }
        static void Row(List<WoodPiece> crib, float t, float rose, int burning)
        {
            var bodies = rig.Bodies; int left = 0, awake = 0, onWood = 0, onCoals = 0, onGround = 0; float worst = 0f;
            foreach (var p in crib)
            {
                if (!rig.W.Pieces.Contains(p)) continue; left++; var b = bodies.Of(p); if (b == null) continue; if (b.Awake) awake++;
                float floorGap = 1e9f; for (int i = 0; i < p.S.Length; i++) { var c = p.S[i].At; floorGap = Mathf.Min(floorGap, c.y - WoodFireRig.VisR(p, i) - O.Valley.Ground.SurfaceHeight(c.x, c.z)); }
                var under = Under(p, out float woodGap);
                if (under != null && woodGap < floorGap) { if (under.AnyHot || Charred(under)) onCoals++; else onWood++; } else onGround++;
                if (b.Frozen) worst = Mathf.Max(worst, b.GapBelow(1f));
            }
            Log($"{t / 60f,5:0.0} min | {left,2} | {awake,2} | {bodies.Rest.Woken,4} | {worst:0.000} | {rose:0.000} | {onWood} / {onCoals} / {onGround} | {bodies.MsSum / Mathf.Max(1, bodies.MsN):0.000} / {bodies.MsMax:0.000} | {burning}");
        }
        static bool Charred(WoodPiece p) { foreach (var g in p.S) if (g.Charred) return true; return false; }
        // the piece right under this one (touching nearest), and the gap to it
        static WoodPiece Under(WoodPiece p, out float gap)
        {
            gap = 1e9f; WoodPiece best = null; float r = WoodFireRig.VisR(p);
            foreach (var o in rig.W.Pieces)
            {
                if (o == p || o.Held || o.Mid.y > p.Mid.y) continue;
                GE.Survival.Core.RestRule<WoodBody>.SegSeg(p.A, p.B, o.A, o.B, out var x, out var y); if (x.y < y.y) continue;
                float g = (x - y).magnitude - r - WoodFireRig.VisR(o); if (g < gap) { gap = g; best = o; }
            }
            return best;
        }

        // ---- 2: the cost of 100 lying pieces ----
        static IEnumerator Cost()
        {
            rig.Setup(); yield return Frames(5);
            var at = Away(6f); yield return Look(at, 6f, 35f); yield return DrawCalls("the camp, before the 100");
            var rng = new System.Random(3); var kinds = new[] { "twig", "stick", "branch", "log" }; var list = new List<WoodPiece>();
            for (int k = 0; k < 100; k++)
            {
                var off = new Vector3((float)rng.NextDouble() - 0.5f, 0f, (float)rng.NextDouble() - 0.5f) * 8f;
                list.Add(Put(kinds[k % 4], Ground(at + off), Quaternion.Euler(0f, (float)rng.NextDouble() * 360f, 0f) * Vector3.forward));
            }
            rig.Bodies.MsSum = 0; rig.Bodies.MsN = 0; rig.Bodies.MsMax = 0f;
            yield return Settled(20f);
            Log($"cost: 100 put at once and settling: ms a physics step avg {rig.Bodies.MsSum / Mathf.Max(1, rig.Bodies.MsN):0.000} worst {rig.Bodies.MsMax:0.000} over {rig.Bodies.MsN} steps; awake left {rig.Bodies.AwakeN}");
            rig.Bodies.MsSum = 0; rig.Bodies.MsN = 0; rig.Bodies.MsMax = 0f; yield return Frames(200);
            Log($"cost: 100 lying, frozen ({rig.W.Pieces.Count} pieces in all): ms a physics step avg {rig.Bodies.MsSum / Mathf.Max(1, rig.Bodies.MsN):0.000} worst {rig.Bodies.MsMax:0.000} over {rig.Bodies.MsN} steps");
            yield return DrawCalls("the camp + the 100 lying");
            yield return Shot("04_hundred_lying");
        }
        static readonly List<ProfilerRecorder> recs = new List<ProfilerRecorder>();
        // ---- 6: WOOD-DRAW: the same camp drawn the old way (a GameObject per segment) and instanced: draw calls, frame time, stills ----
        static IEnumerator DrawLeg()
        {
            rig.Setup(); yield return Frames(5);
            var at = Away(5f); var rng = new System.Random(5); var kinds = new[] { "twig", "stick", "branch", "log" };
            for (int k = 0; k < 100; k++)
            {
                var off = new Vector3((float)rng.NextDouble() - 0.5f, 0f, (float)rng.NextDouble() - 0.5f) * 7f;
                Put(kinds[k % 4], Ground(at + off), Quaternion.Euler(0f, (float)rng.NextDouble() * 360f, 0f) * Vector3.forward, 0.1f + 0.3f * (float)rng.NextDouble());
            }
            yield return Settled(20f);
            // the tinder lay lit: a fire, its lamp on the wood, glowing and charred pieces in view
            foreach (var p in rig.W.Pieces) if (p.Kind == "twig" && Vector3.Distance(p.Mid, rig.CampAt) < 0.3f) { rig.W.Light(p, p.Mid, true); break; }
            yield return SceneSeconds(60f);
            foreach (var night in new[] { false, true })
            {
                var ds = O.DaySettings.clock; float keep = day; if (night) day = DayClock.DayS(ds) + DayClock.NightS(ds) * 0.5f;
                yield return Look(rig.CampAt + (at - rig.CampAt) * 0.5f, 4f, 28f);
                foreach (var mode in new[] { 0, 1, 2 })
                {
                    // 0 the old path, 1 instanced (only what changed drawn again), 2 instanced, everything drawn again every frame
                    rig.drawInstanced = mode > 0; rig.rebuildAllWood = mode == 2; yield return Frames(10);
                    string tag = (night ? "night" : "day") + "_" + (mode == 0 ? "old" : mode == 1 ? "instanced" : "instanced_all");
                    yield return DrawCalls($"{tag} ({rig.W.Pieces.Count} pieces, {(rig.Draw != null ? rig.Draw.Instances : 0)} instances, {rig.WoodRebuilt} pieces drawn again, {(rig.Draw != null ? rig.Draw.Written : 0)} slots sent)");
                    if (mode < 2) yield return Shot("10_draw_" + tag);
                }
                day = keep;
            }
            rig.drawInstanced = true; rig.rebuildAllWood = false;
        }
        static IEnumerator DrawCalls(string what)
        {
            if (recs.Count == 0) { recs.Add(ProfilerRecorder.StartNew(ProfilerCategory.Render, "Draw Calls Count", 8)); recs.Add(ProfilerRecorder.StartNew(ProfilerCategory.Render, "SetPass Calls Count", 8)); recs.Add(ProfilerRecorder.StartNew(ProfilerCategory.Internal, "CPU Main Thread Frame Time", 8)); recs.Add(ProfilerRecorder.StartNew(ProfilerCategory.Internal, "CPU Render Thread Frame Time", 8)); }
            Time.captureDeltaTime = 0f; yield return Frames(5);
            double dc = 0, sp = 0, mt = 0, rt = 0; int n = 0;
            for (int k = 0; k < 60; k++) { Keep(); yield return null; if (recs[0].Valid && recs[0].Count > 0) { dc += recs[0].LastValue; sp += recs[1].LastValue; mt += recs[2].LastValue; rt += recs[3].LastValue; n++; } }
            Log($"draw calls, {what}: {(n > 0 ? (dc / n).ToString("0") : "n/a")} (setpass {(n > 0 ? (sp / n).ToString("0") : "n/a")}); main thread {(n > 0 ? (mt / n * 1e-6).ToString("0.00") : "n/a")} ms, render thread {(n > 0 ? (rt / n * 1e-6).ToString("0.00") : "n/a")} ms; over {n} frames");
            Time.captureDeltaTime = 1f / 30f;
        }

        // ---- 3: dig the snow out from under a lying log ----
        static IEnumerator Dig()
        {
            rig.Setup(); yield return Frames(5);
            var o = O; var f = o.Snow.Field; var at = Away(5f);
            float depth = f.DepthAt(at.x, at.z); if (depth < 0.3f) { f.Pile(at.x, at.z, 1.2f, (0.4f - depth) * 3f); yield return Frames(3); }
            at = Ground(at); depth = f.DepthAt(at.x, at.z);
            var log = Put("branch", at, Vector3.right); yield return Settled();
            var b = rig.Bodies.Of(log); float y0 = log.Mid.y; int woke0 = rig.Bodies.Rest.Woken;
            Log($"dig: a branch on {depth:0.00} m of snow, frozen {b.Frozen}, its middle {y0 - at.y:+0.000;-0.000} m over the snow top, gap {b.GapBelow(1f):0.000}");
            yield return Look(at, 1.8f, 30f); yield return Shot("05_dig_before");
            // the shovel's own scoop, three times under its middle and once under each end (PC1 run H: a hole only under the middle is
            // narrower than the 1 m branch, which then rightly lies across it on its ends)
            for (int k = 0; k < 3; k++) { f.Scoop(at.x, at.z, 0.45f, 0.7f); yield return Frames(2); }
            yield return Settled();
            Log($"dig: middle-only scoops: bridges, gap {b.GapBelow(1f):0.000} m (under the middle {log.Mid.y - WoodFireRig.VisR(log) - o.Valley.Ground.SurfaceHeight(log.Mid.x, log.Mid.z):0.000} m); dropped {y0 - log.Mid.y:0.000} m (logged, not judged)");
            for (int e = -1; e <= 1; e += 2) { f.Scoop(at.x + e * 0.4f, at.z, 0.45f, 0.7f); yield return Frames(2); }
            float floorNow = o.Valley.Ground.SurfaceHeight(at.x, at.z); bool woke = rig.Bodies.Rest.Woken > woke0;
            yield return Settled();
            Log($"dig: snow under its middle now {f.DepthAt(at.x, at.z):0.00} m (floor down {at.y - floorNow:0.000} m); woken {woke} ({rig.Bodies.Rest.LastWakeWhy}); it dropped {y0 - log.Mid.y:0.000} m; frozen again {b.Frozen}; gap {b.GapBelow(1f):0.000}");
            Log($"dig: {(woke && b.Frozen && y0 - log.Mid.y > 0.02f && b.GapBelow(1f) < 0.02f ? "PASS" : "FAIL")}");
            yield return Shot("06_dig_after");
        }

        // ---- 4: snow over a lying log buries it; a log put down on packed snow rests on top ----
        static IEnumerator Rise()
        {
            rig.Setup(); yield return Frames(5);
            var o = O; var f = o.Snow.Field; var at = Away(5f) + Vector3.right * 2f; at = Ground(at);
            var log = Put("log", at, Vector3.forward); yield return Settled();
            var b = rig.Bodies.Of(log); float y0 = log.Mid.y; int woke0 = rig.Bodies.Rest.Woken;
            // snow piled over it (as a drift or a night's fall would): it keeps its height, the snow rises over it
            for (int k = 0; k < 4; k++) { f.Pile(at.x, at.z, 0.7f, 0.08f); yield return Frames(2); }
            yield return Settled();
            float top = o.Valley.Ground.SurfaceHeight(log.Mid.x, log.Mid.z), bottom = log.Mid.y - WoodFireRig.VisR(log), lid = log.Mid.y + WoodFireRig.VisR(log);
            bool kept = Mathf.Abs(log.Mid.y - y0) < 0.002f;
            Log($"bury: snow piled over a log: it moved {log.Mid.y - y0:+0.000;-0.000} m; the snow top {top - bottom:0.000} m over its underside ({(top >= lid ? "covered" : "part covered")}); woken {rig.Bodies.Rest.Woken - woke0}, held by the snow {rig.Bodies.Rest.HeldBySnow}; frozen {b.Frozen}");
            Log($"bury: {(kept && top > bottom + 0.02f && b.Frozen ? "PASS" : "FAIL")}");
            yield return Look(at, 1.8f, 30f); yield return Shot("07_buried_log");
            // dug out: the snow scooped off it, then from under it: it stays while any part is under the snow, drops once free
            for (int k = 0; k < 6; k++) { f.Scoop(at.x, at.z, 0.5f, 0.6f); yield return Frames(2); }
            yield return Settled();
            Log($"bury: scooped out: the snow top now {o.Valley.Ground.SurfaceHeight(at.x, at.z) - bottom:+0.000;-0.000} m against its old underside; it moved {log.Mid.y - y0:+0.000;-0.000} m; frozen {b.Frozen}, gap {b.GapBelow(1f):0.000}, buried {rig.Bodies.Buried(b)}");
            yield return Shot("08_dug_out");
            // a log put down on pressed (packed) snow: it rests on the top, never in it
            var at2 = Ground(at + Vector3.right * 1.5f); f.Pile(at2.x, at2.z, 0.6f, 0.15f); yield return Frames(2);
            var tr = new TrackSettings(); for (int k = 0; k < 6; k++) { f.Press(tr, at2.x + (k - 2.5f) * 0.12f, at2.z); yield return Frames(1); }
            at2 = Ground(at2); var log2 = Put("log", at2, Vector3.forward); var b2 = rig.Bodies.Of(log2); yield return Settled();
            float t2 = o.Valley.Ground.SurfaceHeight(log2.Mid.x, log2.Mid.z), u2 = log2.Mid.y - WoodFireRig.VisR(log2);
            Log($"packed: a log put down on pressed snow: its underside {u2 - t2:+0.000;-0.000} m from the top; gap {b2.GapBelow(1f):0.000}; frozen {b2.Frozen}");
            Log($"packed: {(u2 - t2 > -0.01f && b2.GapBelow(1f) < 0.02f && b2.Frozen ? "PASS" : "FAIL")}");
        }

        // ---- 5: a log and a stick put down on a ~20 degree snow slope: where they stop, do they creep after ----
        static IEnumerator Slope()
        {
            rig.Setup(); yield return Frames(5);
            var o = O; var gd = o.Valley.Ground; var at = Ground(Away(7f));
            // a snow ramp up along +x: 3 m long, rising tan 20 = 0.36 m a metre, 2 m wide (snow added per ground point)
            float tan = Mathf.Tan(20f * Mathf.Deg2Rad), baseY = at.y;
            gd.Nearest(at.x - 1.5f, at.z - 1f, out int i0, out int j0); gd.Nearest(at.x + 1.5f, at.z + 1f, out int i1, out int j1);
            for (int j = j0; j <= j1; j++) for (int i = i0; i <= i1; i++)
            {
                float x = gd.Origin.x + i * gd.Cell; float want = baseY + (x - (at.x - 1.5f)) * tan; float now = gd.SurfaceAt(i, j);
                if (want > now) gd.AddSnow(i, j, want - now);
            }
            yield return Frames(3);
            var a = Ground(at + Vector3.left * 0.2f + Vector3.back * 0.4f); var c = Ground(at + Vector3.right * 0.2f + Vector3.forward * 0.4f);
            float slope = Mathf.Atan((Ground(at + Vector3.right * 0.5f).y - Ground(at - Vector3.right * 0.5f).y) / 1f) * Mathf.Rad2Deg;
            // the log across the slope (it can roll), the stick along it (it can slide)
            var log = Put("log", a, Vector3.forward); var stick = Put("stick", c, Vector3.right);
            Vector3 l0 = log.Mid, s0 = stick.Mid; float t0 = rig.SceneS;
            yield return Settled(15f);
            Vector3 l1 = log.Mid, s1 = stick.Mid; float took = rig.SceneS - t0;
            Log($"slope: {slope:0.0} deg of snow; settled in {took:0.0} s (awake left {rig.Bodies.AwakeN}): log moved {Vector3.Distance(l0, l1):0.00} m (down {l0.y - l1.y:0.00} m), stick {Vector3.Distance(s0, s1):0.00} m (down {s0.y - s1.y:0.00} m)");
            yield return Look(at, 2.2f, 25f); yield return Shot("09_slope_stopped");
            yield return SceneSeconds(30f);
            Log($"slope: 30 s later: log crept {Vector3.Distance(l1, log.Mid):0.000} m, stick {Vector3.Distance(s1, stick.Mid):0.000} m; frozen {rig.Bodies.Of(log).Frozen} / {rig.Bodies.Of(stick).Frozen}; floor hits {rig.Bodies.FloorHits}");
            float creep = Mathf.Max(Vector3.Distance(l1, log.Mid), Vector3.Distance(s1, stick.Mid)), sGap = Mathf.Max(rig.Bodies.Of(log).GapBelow(1f), rig.Bodies.Of(stick).GapBelow(1f));
            bool slopeOk = rig.Bodies.Of(log).Frozen && rig.Bodies.Of(stick).Frozen && creep < 0.01f && sGap < 0.02f;
            Log($"slope: {(slopeOk ? "PASS" : "FAIL")} (both stopped and frozen, crept under 1 cm in 30 s: {creep:0.000} m, resting on the snow: gap {sGap:0.000} m; how far they slid or rolled is logged, not judged)");
        }

        static void EndOfFrame()
        {
            if (!running || still == null || !Application.isPlaying) return;
            var shot = ScreenCapture.CaptureScreenshotAsTexture(); if (!shot) return;
            System.IO.File.WriteAllBytes(Dir + still + ".png", shot.EncodeToPNG()); Object.DestroyImmediate(shot); still = null;
        }
        public sealed class Grabber : MonoBehaviour
        {
            void OnEnable() => StartCoroutine(Loop());
            IEnumerator Loop() { var w = new WaitForEndOfFrame(); while (true) { yield return w; EndOfFrame(); } }
        }
    }
}
