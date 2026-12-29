using System.Collections;
using System.Collections.Generic;
using System.IO;
using GE.Survival.Core;
using GE.Survival.Move;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.Swarm.EditorTools
{
    // ENEMY-GROUND-1 office gate (29 Dec), batch, in the crash world as he plays it. It rides on the cw probe's quiet start and touches
    // no crash code: add -enemyGround1 to
    //   -executeMethod GE.Survival.CrashWatch.EditorTools.CwProbe.RunAndQuit -cwSeed 1 -cw38 -cwQuiet15 -cwQuietStand -cwQuietMin 12 -enemyGround1
    // Once the start has lifted and the patrol's swarm stands, the gate makes its OWN swarm rig (the patrol's settings, its closed-ground
    // rule, the same ground and the same player) and proves, by one machine walking:
    //   A. a machine crossing deep snow is slower than on his packed trail, by the snow share (FORCED: share 0.5, so the share is seen; the
    //      trail is packed by his own pack rule, by code, 8 passes; one fixed speed for both lanes).
    //   B. a machine sent across a closed drift bank does not pass through it (it goes round or stops; never inside the bank).
    //   C. the sheet: no SHEET REFUSED line in the whole run.
    //   D. OFF = today: every cell of the patrol's whole map, and every slope, by the formulas from before (kept in this gate only) and by the
    //      shared ground call (SwarmGround): exactly equal. Each comparison is run once more with a planted fault and must then differ.
    //   E. the crash site's solids handed over (SwarmSolids) close exactly the cells its own rule closes today (read through reflection, taken back at once).
    //   F. read-outs, no judge: open water in reach (G4), the charger's time over deep snow (G5), the run-in to him with the new switches off and on.
    //   G. each new switch alone, the other three off, does what it says ; enemy.water_closes in its own run (-egWater) on a seed with open water.
    // -egOff: the red run: groundRules (and the snow slowing) OFF on the gate's rig and on the patrol's (so banks are open to them). A and B must go red.
    // Bots prove no bugs only; how it looks needs a window.
    [InitializeOnLoad]
    public static class EnemyGroundGate
    {
        static readonly bool on = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-enemyGround1") >= 0;
        static readonly bool off = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-egOff") >= 0;
        static readonly bool water = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-egWater") >= 0, lane = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-egLane") >= 0; static string Seed { get { var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, "-cwSeed"); return i >= 0 && i + 1 < a.Length ? a[i + 1] : "?"; } }
        const float Share = 0.5f;
        static readonly Stack<IEnumerator> job = new Stack<IEnumerator>(); static bool began; static int refused, fails; static readonly List<string> lines = new List<string>(); static bool done;
        static EnemyGroundGate()
        {
            if (!on) return; Application.logMessageReceived += (m, st, t) => { if (m.StartsWith("SHEET REFUSED")) refused++; };
            EditorApplication.update += Step;
        }
        static void Say(string s) { lines.Add(s); Debug.Log("ENEMYGROUND " + s); }
        static void Check(bool ok, string s) { if (!ok) fails++; Say($"{(ok ? "ok    " : "FAILED")} {s}"); }
        static void Step()
        {
            if (done || !EditorApplication.isPlaying) return; if (!began) { began = true; job.Push(Run()); }
            // a routine that yields another one runs it to its end first (before 29 Dec the inner ones, the walks and the waits, were handed back and never ran: 'both walks -1')
            try { var j = job.Peek(); if (j.MoveNext()) { if (j.Current is IEnumerator inner) job.Push(inner); } else { job.Pop(); if (job.Count == 0) Finish(fails == 0 ? 0 : 1); } }
            catch (System.Exception e) { Say("EXCEPTION " + e); Finish(3); }
        }
        static void Finish(int code)
        {
            done = true; Say($"RESULT ENEMY-GROUND-1 gate{(off ? " (RED RUN: groundRules OFF)" : "")}: {(code == 0 ? "PASSED" : code == 1 ? $"{fails} FAILED" : "EXCEPTION")}");
            try { var dir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/office/enemy-ground-1")); Directory.CreateDirectory(dir); File.WriteAllLines(Path.Combine(dir, lane ? $"gate_lane_seed{Seed}.txt" : water ? $"gate_water_seed{Seed}.txt" : off ? "gate_red_ground_off.txt" : "gate.txt"), lines); } catch { }
            EditorApplication.update -= Step; EditorApplication.Exit(code);
        }
        static float T0; static bool Waited(float s) => Time.realtimeSinceStartup - T0 >= s;
        static IEnumerator Wait(float s) { float t = Time.time + s; while (Time.time < t) yield return null; }

        static IEnumerator Run()
        {
            Say($"=== ENEMY-GROUND-1 gate, batch {Application.isBatchMode}{(off ? ", RED RUN: groundRules OFF (gate rig and patrol)" : "")}");
            // the patrol's swarm and the player, up
            SwarmRig pat = null; MoveBody mb = null; T0 = Time.realtimeSinceStartup;
            while (true)
            {
                foreach (var r in Object.FindObjectsByType<SwarmRig>(FindObjectsSortMode.None)) if (r.name.Contains("CW-17 patrol") && r.Host != null && r.Host.Ready && r.Host.Player) pat = r;
                if (pat) mb = pat.Host.Player.GetComponent<MoveBody>();
                if (pat && mb && mb.Pack != null && mb.Settings && mb.Spec != null && pat.FlowReady) break;
                if (Waited(900f)) { Check(false, "the patrol's swarm and his mover came up (waited 900 s)"); yield break; }
                yield return null;
            }
            yield return Wait(4f);
            var g = pat.Host.Ground; var me = pat.Host.Player.transform.position;
            if (lane) { yield return LaneRun(pat, mb); Check(refused == 0, $"no SHEET REFUSED line in the run ({refused})"); yield break; }
            if (water) { yield return WaterSeed(pat, mb); Check(refused == 0, $"no SHEET REFUSED line in the run ({refused})"); yield break; }
            if (off) { pat.settings.slopeEveryFrame = true; Debug.Log("SHEET REFUSED (planted by the gate's red run)"); Say("FORCED (red run): one new switch ON and one SHEET REFUSED line planted"); }
            Say($"the patrol's swarm stands: groundRules {pat.settings.groundRules}, snow share {pat.settings.snowSlowShare}, slope share {pat.settings.slopeSlowShare}; slope every frame {pat.settings.slopeEveryFrame}, stretch {pat.settings.slopeStretch}, trail re-read {pat.settings.trailReread}, water closed {pat.settings.waterCloses} (the sheet's values: all new switches must be off)");
            Check(!pat.settings.slopeEveryFrame && !pat.settings.slopeStretch && !pat.settings.trailReread && !pat.settings.waterCloses && !pat.settings.packsSnow, "every new switch is OFF in his game (the behaviour from before)");
            if (off) pat.settings.slopeEveryFrame = false;
            else { Same(pat, mb); Handed(pat); Water(pat); }
            // the places first (with the rules as he plays them), then the red run's switch
            bool lanes = FindLanes(g, pat, me, out Vector3 a0, out Vector3 dir, out Vector3 side), banked = FindBank(g, pat, me, out Collider bank, out Vector3 s1, out Vector3 s2);
            if (off) { pat.settings.groundRules = false; Say("FORCED (red run): the patrol's groundRules OFF, so drift banks read open"); }

            // ---- A. deep snow against his packed trail ----
            if (!lanes) { Check(false, "a flat open strip of deep snow 25 to 70 m from him (none found)"); yield break; }
            a0.y = g.SurfaceHeight(a0.x, a0.z);
            const float L = 16f; var b0 = a0 + side * 3.5f;
            Say($"lanes: deep {P(a0)} to {P(a0 + dir * L)}, trail 3.5 m beside it; loose snow at the deep lane's middle {g.LooseDepth(a0.x + dir.x * 8f, a0.z + dir.z * 8f) * 100f:0} cm");
            var rig = MakeRig(pat, a0 + dir * (L * 0.5f) + side * 1.75f); // its map is read now: the trail is packed AFTER, so the way does not prefer it (trail re-read off)
            while (!rig.FlowReady || rig.WalkMs <= 0f) yield return null;
            float v0 = rig.WalkMs; rig.settings.speedMs = new Vector2(v0, v0);
            var rt = MakeRig(pat, a0 + dir * (L * 0.5f) + side * 1.75f); One(rt, ""); while (!rt.FlowReady || rt.WalkMs <= 0f) yield return null; rt.settings.speedMs = new Vector2(v0, v0); // for the trail switch alone (G): its map too is read before the trail
            Say($"FORCED: the gate's rig: the patrol's settings, snow share {Share} (so the share shows), one speed {v0:0.00} m/s for both lanes, no fan-out, groundRules {rig.settings.groundRules}");
            bare.Clear(); Strip(mb, b0, dir, side, L, (pg, i, j) => bare[((long)i << 32) | (uint)j] = pg.PointEdit(i, j));
            int passes = 8; float now = 1e6f; for (int n = 0; n < passes; n++) { now += 500f; for (float s = -2f; s <= L + 2f; s += 0.4f) { var q = b0 + dir * s; mb.Pack.Pass(mb.Settings.pack, 7777, q.x, q.z, 1.4f, now, 1f); } }
            yield return null;
            float spA = Predict(g, mb, a0, dir, L, out float dA), spB = Predict(g, mb, b0, dir, L, out float dB);
            Say($"FORCED: his trail packed by his own pack rule, by code ({passes} passes, 1.4 m wide). Loose snow along the lanes: deep {dA * 100f:0} cm, trail {dB * 100f:0} cm");
            float tA = -1f, tB = -1f, offA = 0f, offB = 0f;
            yield return Walk(rig, a0, dir, L, (t, o) => { tA = t; offA = o; });
            yield return Walk(rig, b0, dir, L, (t, o) => { tB = t; offB = o; });
            if (tA <= 0f || tB <= 0f) { Check(false, $"both walks ended (deep {tA:0.00} s, trail {tB:0.00} s)"); }
            else
            {
                float mA = 12f / tA, mB = 12f / tB, ratioM = mA / mB, ratioP = spA / spB, full = Predict(g, mb, a0, dir, L, out _, 1f) / Predict(g, mb, b0, dir, L, out _, 1f);
                Say($"timed over the middle 12 m: deep {tA:0.00} s ({mA:0.00} m/s, {offA:0.0} m off its line at most), trail {tB:0.00} s ({mB:0.00} m/s, {offB:0.0} m off at most)");
                Say($"deep / trail speed: measured {ratioM:0.000}; his rule at share {Share}: {ratioP:0.000}; his rule at share 1 (as if the share were ignored): {full:0.000}");
                Check(mA < mB * 0.97f, "the machine is slower in deep snow than on his packed trail");
                Check(Mathf.Abs(ratioM - ratioP) <= 0.05f, $"slower by the share: the measured ratio is within 0.05 of the share's ({Mathf.Abs(ratioM - ratioP):0.000} off)");
            }

            // ---- G. each switch alone (the red run leaves the switch off, so these go red) ----
            yield return TrailAlone(rt, pat, a0, dir, side, L); Object.Destroy(rt.gameObject); RestoreI(pat); yield return HillsAlone(pat, mb, me, v0);
            if (!off) { yield return Charger(a0, dir, L); yield return RunIn(pat, v0, me); }

            // ---- B. a closed drift bank ----
            if (!banked) Check(false, "a closed drift bank with open ground on two sides, 8 to 90 m from him (none found)");
            else
            {
                Object.Destroy(rig.gameObject); yield return null; rig = MakeRig(pat, (s1 + s2) * 0.5f); while (!rig.FlowReady || rig.WalkMs <= 0f) yield return null;
                Say($"bank '{bank.name}' at {P(bank.bounds.center)}, {bank.bounds.size.x:0.0} x {bank.bounds.size.z:0.0} m; sent from {P(s1)} to {P(s2)} (a straight line crosses it)");
                rig.Target = s2; int k = rig.Spawn(s1, 0f); int inside = 0; float t = 0f, near = 999f, aside = 0f; var ln = s2 - s1; ln.y = 0f; ln.Normalize(); Vector3 deepest = Vector3.zero;
                while (t < 45f && rig.IsAlive(k))
                {
                    var p = rig.Pos[k]; var dl = p - s1; dl.y = 0f; aside = Mathf.Max(aside, (dl - ln * Vector3.Dot(dl, ln)).magnitude); if (InBank(bank, pat, p)) { inside++; deepest = p; }
                    near = Mathf.Min(near, Flat(p - s2)); if (near < 1.5f) break; t += Time.deltaTime; yield return null;
                }
                Say($"after {t:0.0} s: {(near < 1.5f ? "it reached the far side" : $"it did not reach the far side ({near:0.0} m short)")}; at most {aside:0.0} m off the straight line; frames inside the bank's closed ground: {inside}{(inside > 0 ? $" (e.g. at {P(deepest)})" : "")}");
                Check(inside == 0, "the machine never stood inside the drift bank");
            }
            Object.Destroy(rig.gameObject); RestoreI(pat);
            // ---- C. the sheet ----
            Check(refused == 0, $"no SHEET REFUSED line in the run ({refused})");
        }

        static string P(Vector3 v) => $"({v.x:0.0}, {v.z:0.0})";
        static float Flat(Vector3 v) { v.y = 0f; return v.magnitude; }
        static void RestoreI(SwarmRig pat) { var pi = typeof(SwarmRig).GetProperty("I"); pi?.GetSetMethod(true)?.Invoke(null, new object[] { pat }); }
        static SwarmRig MakeRig(SwarmRig pat, Vector3 site)
        {
            var go = new GameObject("SwarmRig (ENEMY-GROUND-1 gate)"); var r = go.AddComponent<SwarmRig>(); RestoreI(pat); // the patrol stays SwarmRig.I
            JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(pat.settings), r.settings);
            r.settings.snowSlowShare = Share; r.settings.fanShare = 0f; r.settings.walkShare = Vector2.one; if (off) r.settings.groundRules = r.settings.snowSlows = false;
            r.Host = pat.Host; r.Blocked = pat.Blocked; r.FloorOver = pat.FloorOver; r.BodyRule = pat.BodyRule; r.FollowPlayer = false; r.SetSite(site); r.Target = site;
            return r;
        }
        // the share's speed along a lane by his own rule (the gate's own sum, not the rig's)
        static float Predict(GroundData g, MoveBody mb, Vector3 a, Vector3 dir, float L, out float depth, float share = Share)
        {
            float sum = 0f, dsum = 0f; int n = 0; for (float s = 2f; s <= L - 2f; s += 0.5f, n++) { var q = a + dir * s; float d = mb.Pack.LooseDepth(q.x, q.z); dsum += d; sum += Mathf.Lerp(1f, Mathf.Clamp(MoveRules.Ground(mb.Settings.ground, mb.Spec, d, GroundKind.FrozenSoil).Speed, 0.1f, 1f), share); }
            depth = dsum / n; return sum / n;
        }
        static IEnumerator Walk(SwarmRig rig, Vector3 a, Vector3 dir, float L, System.Action<float, float> got)
        {
            rig.Clear(); rig.Target = a + dir * (L + 6f); yield return Wait(2f); /* the way to the new target is made first */ int k = rig.Spawn(a - dir * 1.5f, Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg); float t0 = -1f, t = 0f, offM = 0f;
            while (t < 60f && rig.IsAlive(k))
            {
                var p = rig.Pos[k] - a; p.y = 0f; float along = Vector3.Dot(p, dir); offM = Mathf.Max(offM, (p - dir * along).magnitude);
                if (t0 < 0f && along >= 2f) t0 = t; if (along >= 14f) { got(t0 >= 0f ? t - t0 : -1f, offM); rig.Clear(); yield break; }
                t += Time.deltaTime; yield return null;
            }
            got(-1f, offM); rig.Clear();
        }
        // ---------------- G. each switch ALONE does what it says (29 Dec, Office Lead): one switch on the gate's rig, the other three off ----------------
        // the planted fault: the red run leaves the switch off (the ground rules stay on for these rigs, so nothing else is missing); in the green run each
        // "it works" question is also asked of the walk with the switch off, and must then say no
        static void One(SwarmRig r, string which) { if (off) { which = ""; r.settings.groundRules = r.settings.snowSlows = true; } var s = r.settings; s.slopeEveryFrame = which == "slope_every_frame"; s.slopeStretch = which == "slope_stretch"; s.trailReread = which == "trail_reread"; s.waterCloses = which == "water_closes"; }
        // trail_reread: this rig (rt) read its map BEFORE the trail was packed
        // it has a trail of his packed step by step (1, 3 and 6 passes) while the switch is on, and asks for the price each time and walks beside it
        static readonly Dictionary<long, CellEdit> bare = new Dictionary<long, CellEdit>(); // the trail's strip before the first pass
        static void Strip(MoveBody mb, Vector3 b, Vector3 dir, Vector3 side, float L, System.Action<GE.Survival.Core.IPointGround, int, int> each)
        {
            var pg = mb.Pack.Ground; var seen = new HashSet<long>(); for (float s = -5f; s <= L + 5f; s += pg.PointCell * 0.5f) for (float q = -3f; q <= 3f; q += pg.PointCell * 0.5f) { var p = b + dir * s + side * q; if (pg.NearestPoint(p.x, p.z, out int i, out int j) && seen.Add(((long)i << 32) | (uint)j)) each(pg, i, j); }
        }
        static float packNow = 2e6f;
        static void PackLane(MoveBody mb, Vector3 b, Vector3 dir, float L, int passes) { for (int n = 0; n < passes; n++) { packNow += 500f; for (float s = -2f; s <= L + 2f; s += 0.4f) { var q = b + dir * s; mb.Pack.Pass(mb.Settings.pack, 7777, q.x, q.z, 1.4f, packNow, 1f); } } }
        static IEnumerator TrailAlone(SwarmRig rt, SwarmRig pat, Vector3 a, Vector3 dir, Vector3 side, float L)
        {
            var mb = pat.Host.Player.GetComponent<MoveBody>(); var trail = a + side * 3.5f; var me = pat.Host.Player.transform.position; var mid = trail + dir * (L * 0.5f); float half = Mathf.Max(Mathf.Abs(mid.x - me.x), Mathf.Abs(mid.z - me.z)), keep = rt.settings.trailRereadM; rt.settings.trailRereadM = half; rt.settings.snowSlowShare = pat.settings.snowSlowShare; // the real share, not the gate's own
            var fo = (Vector2)Get(rt, "fo"); float fc = (float)Get(rt, "fc"); var open = (byte[])Get(rt, "open"); int r = Mathf.CeilToInt(half / fc), cx = Mathf.FloorToInt((me.x - fo.x) / fc), cz = Mathf.FloorToInt((me.z - fo.y) / fc); byte[] before = null;
            float Sh(int c) => rt.GroundCall.Snow(fo.x + (c % rt.Nx + 0.5f) * fc, fo.y + (c / rt.Nx + 0.5f) * fc, rt.Feet); byte Fresh(float sh, int parts) => (byte)Mathf.Clamp(Mathf.RoundToInt(rt.settings.snowCostShare * (1f / Mathf.Max(0.1f, sh) - 1f) * 2f * parts), 0, 20 * parts);
            void Snap() => before = (byte[])((byte[])Get(rt, "snowC")).Clone();
            var oddC = new List<int>();
            bool Map(out string say)
            {
                var now = (byte[])Get(rt, "snowC"); int inCh = 0, outCh = 0, stale = 0, outStale = 0; oddC.Clear(); string odd = ""; var hm = pat.Host.Player.transform.position; cx = Mathf.FloorToInt((hm.x - fo.x) / fc); cz = Mathf.FloorToInt((hm.z - fo.y) / fc); // where he stands now, as the rig reads it
                for (int c = 0; c < now.Length; c++) { if (open[c] == 0) continue; bool near = Mathf.Abs(c % rt.Nx - cx) <= r && Mathf.Abs(c / rt.Nx - cz) <= r; if (now[c] != before[c]) { if (near) inCh++; else outCh++; } if (now[c] != Fresh(Sh(c), rt.PointParts)) { if (near) { stale++; oddC.Add(c); if (stale <= 6) odd += $" ({c % rt.Nx - cx}, {c / rt.Nx - cz}) holds {now[c]}, the snow now gives {Fresh(Sh(c), rt.PointParts)};"; } else outStale++; } }
                say = $"{inCh} cells inside its reach took the packed snow's cost, {stale} there still old; outside it {outCh} changed, {outStale} still old; he moved {Flat(hm - me):0.00} m since the test began, reach {r} cells{(odd.Length > 0 ? "; still old, cells from him:" + odd : "")}"; return inCh > 0 && stale == 0 && outCh == 0 && outStale > 0;
            }
            // the squares whose middle lies on the trail (0.7 m of its middle line): the price the map holds, and the whole-number price of the same snow
            void Prices(out float held, out float whole) { var now = (byte[])Get(rt, "snowC"); held = whole = 0f; int n = 0; for (int c = 0; c < now.Length; c++) { var p = new Vector3(fo.x + (c % rt.Nx + 0.5f) * fc, 0f, fo.y + (c / rt.Nx + 0.5f) * fc) - trail; p.y = 0f; float al = Vector3.Dot(p, dir); if (al < 1f || al > L - 1f || Mathf.Abs(Vector3.Dot(p, side)) > 0.7f) continue; n++; held += now[c] / (float)rt.PointParts; whole += Fresh(Sh(c), 1); } held /= Mathf.Max(1, n); whole /= Mathf.Max(1, n); }
            IEnumerator Cost(System.Action<float, float> got) { float sum = 0f, most = 0f; int n = 0; var t0 = rt.Target; for (int i = 0; i < 12; i++) { rt.Target = a + dir * (2f + i); yield return Wait(1f); if (i < 2) continue; sum += rt.FlowMs; most = Mathf.Max(most, rt.FlowMs); n++; } rt.Target = t0; got(sum / n, most); }
            // the switch off, the 8-pass trail packed after its map was read: the game as it is
            One(rt, ""); yield return Wait(4f); Snap(); float off2 = -1f, off35 = -1f, o = 0f, ms0 = 0f, mx0 = 0f, ms1 = 0f, mx1 = 0f; Vector3 w2 = a + side * 1.5f, w35 = a;
            yield return Walk(rt, w2, dir, L, (x, y) => { off2 = x; }); yield return Walk(rt, w35, dir, L, (x, y) => { off35 = x; }); rt.ReadGround(); yield return Wait(2f); float offRead = -1f; yield return Walk(rt, w2, dir, L, (x, y) => { offRead = x; }); yield return Cost((x, y) => { ms0 = x; mx0 = y; });
            // the snow put back as it was, the switch on, and his passes one after another
            foreach (var e in bare) mb.Pack.Ground.SetPointEdit((int)(e.Key >> 32), (int)(e.Key & 0xFFFFFFFF), e.Value); yield return null; rt.ReadGround();
            One(rt, "trail_reread"); Say($"FORCED: enemy.trail_reread alone; the trail's snow put back, then packed again by his own pack rule while the switch is on; its reach set to {half:0} m in place of {keep:0} (the lane is that far from him), so its edge cuts the trail in two; then 30 m more for the walks"); yield return Wait(4f); Snap();
            int[] at = { 0, 1, 3, 6 }; var held = new float[4]; var whole = new float[4]; var t2 = new float[4]; var t35 = new float[4]; bool m1 = false; string s1 = "";
            for (int i = 0; i < 4; i++)
            {
                if (i > 0) PackLane(mb, trail, dir, L, at[i] - at[i - 1]); yield return Wait(4f);
                if (i == 1)
                {
                    // up to trailRereadS after a reading the snow itself may have changed (first the read-out); the question is asked right after a reading: the map must then hold the snow as it is
                    Map(out string late); Say($"read-out, up to {rt.settings.trailRereadS:0} s after its last reading: {late}"); var watch = oddC.GetRange(0, Mathf.Min(6, oddC.Count)); var hist = new string[watch.Count]; var pk = mb.Pack;
                    for (int t = 0; t < 5 && watch.Count > 0; t++) { for (int k = 0; k < watch.Count; k++) { float x = fo.x + (watch[k] % rt.Nx + 0.5f) * fc, z = fo.y + (watch[k] / rt.Nx + 0.5f) * fc; if (t == 0) hist[k] = $"({x:0.0}, {z:0.0})"; hist[k] += $" {rt.GroundCall.LooseDepth(x, z) * 100f:0.00}/{pk.PackedDepth(x, z) * 100f:0.00}"; } yield return Wait(1f); }
                    foreach (var h in hist) Say($"  such a square, loose/packed cm at its middle, once a second: {h}");
                    typeof(SwarmRig).GetField("trailT", Any).SetValue(rt, 0f); yield return null; m1 = Map(out s1); rt.settings.trailRereadM = half + 30f; yield return Wait(4f); } while (!rt.FlowReady) yield return null;
                Prices(out held[i], out whole[i]); float ob = 0f; int n = i; yield return Walk(rt, w2, dir, L, (x, y) => { t2[n] = x; o = y; }); yield return Walk(rt, w35, dir, L, (x, y) => { t35[n] = x; ob = y; }); var q = trail + dir * 8f;
                Say($"  after {at[i]} passes: {rt.GroundCall.LooseDepth(q.x, q.z) * 100f:0.0} cm loose on the trail; its map asks {held[i]:0.000} snow points a metre there (in whole points: {whole[i]:0.000}); 12 m from 2 m beside it {t2[i]:0.00} s ({o:0.0} m off its line), from 3.5 m {t35[i]:0.00} s ({ob:0.0} m off)");
            }
            yield return Cost((x, y) => { ms1 = x; mx1 = y; });
            // one source: bodies told to feel no snow must have a map without snow prices
            int Priced() { int n = 0; foreach (var b in (byte[])Get(rt, "snowC")) if (b != 0) n++; return n; }
            float sk = rt.settings.snowSlowShare; int p1 = Priced(); rt.settings.snowSlowShare = 0f; rt.ReadGround(); int p0 = Priced(); One(rt, ""); yield return Wait(1f); rt.ReadGround(); int pOff = Priced(); rt.settings.snowSlowShare = sk; One(rt, "trail_reread"); yield return Wait(2f);
            Check(p1 > 0 && p0 == 0, $"enemy.trail_reread alone, one source: {p1} squares carry a snow price; with the bodies' own snow share at 0 the map has {p0}"); Check(pOff > 0, $"  planted fault: the switch left off fails that same question ({pOff} squares still priced)");
            Check(m1, $"enemy.trail_reread alone, the map: {s1}");
            bool Easier(float[] p) => p[0] > p[1] && p[1] > p[2] && p[2] >= p[3]; // 3 to 6 passes may be equal where the steps run out (Office Lead 29 Dec)
            Check(Easier(held), $"enemy.trail_reread alone, easier each pass: the price its map holds falls from 0 to 1 and from 1 to 3 passes and never rises after ({held[0]:0.000}, {held[1]:0.000}, {held[2]:0.000}, {held[3]:0.000}; from 3 to 6 it {(held[2] > held[3] ? "falls too" : "stays: the steps run out")})"); Check(!Easier(whole), "  planted fault: the same snow priced in whole points, as today, fails that same question");
            bool Sooner(float t) => t > 0f && t < t2[0] * 0.97f; float gain = (t2[0] - t2[3]) / t2[0];
            Check(Sooner(t2[3]), $"enemy.trail_reread alone, the way: beside a 6-pass trail it goes over to it and arrives sooner ({t2[0]:0.00} s with no trail, {t2[3]:0.00} s: {t2[0] - t2[3]:0.00} s, {gain * 100f:0} % of 12 m)"); Check(!Sooner(off2), $"  planted fault: the switch left off fails that same question ({off2:0.00} s from 2 m, {off35:0.00} s from 3.5 m, 8 passes)");
            Say($"read-out: the switch off but its map read again by hand after 8 passes: {offRead:0.00} s from 2 m (what re-reading alone gives, in whole points)");
            Say($"read-out, the way map's own work for one whole rebuild (spread over frames, {rt.settings.flowBudgetMs:0.0} ms a frame at most): switch off {ms0:0.00} ms (most {mx0:0.00}), on {ms1:0.00} ms (most {mx1:0.00}); 10 rebuilds each, {rt.Nx * rt.Nz} squares");
        }
        // water_closes on a seed with open water on the patrol's map (-egWater, its own run)
        static IEnumerator WaterSeed(SwarmRig pat, MoveBody mb)
        {
            Water(pat); var g = pat.Host.Ground; var S = pat.settings; var fo = (Vector2)Get(pat, "fo"); float fc = (float)Get(pat, "fc"); var open = (byte[])Get(pat, "open"); var hgt = (float[])Get(pat, "hgt"); int nx = pat.Nx, nz = pat.Nz; float belly = pat.BellyM;
            var wd = new float[nx * nz]; for (int c = 0; c < wd.Length; c++) wd[c] = g.WaterDepth(fo.x + (c % nx + 0.5f) * fc, fo.y + (c / nx + 0.5f) * fc); Vector3 Mid(int c) { var q = new Vector3(fo.x + (c % nx + 0.5f) * fc, 0f, fo.y + (c / nx + 0.5f) * fc); q.y = g.SurfaceHeight(q.x, q.z); return q; }
            // straight lines of cells: dry, open ground at both ends, water deeper than its belly between, no step too steep on the way (today a machine walks it)
            var found = new List<(int a, int b, int wet)>();
            foreach (var d in new[] { new Vector2Int(1, 0), new Vector2Int(0, 1), new Vector2Int(1, 1), new Vector2Int(1, -1) }) for (int z = 2; z < nz - 2; z++) for (int x = 2; x < nx - 2; x++)
                    {
                        int a = z * nx + x; if (open[a] == 0 || wd[a] > 0.01f) continue; int px = x, pz = z, wet = 0, dry = 0, last = a; bool deep = false;
                        for (int n = 1; n <= 30; n++)
                        {
                            px += d.x; pz += d.y; if (px < 2 || pz < 2 || px >= nx - 2 || pz >= nz - 2) break; int c = pz * nx + px; float run = fc * (d.x != 0 && d.y != 0 ? 1.41f : 1f), rise = hgt[c] - hgt[last]; if (open[c] == 0 || rise > S.maxStepM * fc || rise < -S.dropM || (n == 1 && wd[c] > 0.01f) || (n == 3 && !deep && wd[c] <= 0.01f)) break;
                            last = c; if (wd[c] > belly) { deep = true; wet++; dry = 0; } else if (wd[c] <= 0.01f) dry++; if (deep && dry >= 2) { if (wet >= 2) found.Add((a, c, wet)); break; }
                        }
                    }
            found.Sort((p, q) => q.wet.CompareTo(p.wet)); Say($"straight lines over water deeper than a belly that a machine can walk today: {found.Count}"); if (found.Count == 0) { Check(false, "a place where a machine walks through deep water today"); yield break; }
            // the first one (spread over the list) with a way round once the water is closed
            var rig = MakeRig(pat, pat.Site); One(rig, "water_closes"); while (!rig.FlowReady || rig.WalkMs <= 0f) yield return null; float v0 = rig.WalkMs; int hit = -1, tries = Mathf.Min(24, found.Count);
            for (int n = 0; n < tries && hit < 0; n++) { int i = n * found.Count / tries; rig.Target = Mid(found[i].b); yield return Wait(1.5f); while (!rig.FlowReady) yield return null; if (rig.Reachable(Mid(found[i].a))) hit = i; }
            Object.Destroy(rig.gameObject); RestoreI(pat); yield return null; if (hit < 0) { Check(false, $"a way round the water once it is closed (none at {tries} places)"); yield break; }
            var from = Mid(found[hit].a); var to = Mid(found[hit].b); var way = to - from; way.y = 0f; float len = way.magnitude; way /= len; Say($"the place: from {P(from)} to {P(to)}, {len:0} m apart, {found[hit].wet} cells of deep water between; the gate's own rig, one speed {v0:0.00} m/s; every other new switch off");
            var res = new (bool In, float T, float Off, float Deep, int Frames)[2];
            for (int n = 0; n < 2; n++)
            {
                rig = MakeRig(pat, pat.Site); One(rig, n == 0 ? "" : "water_closes"); rig.Target = to; while (!rig.FlowReady || rig.WalkMs <= 0f) yield return null; rig.settings.speedMs = new Vector2(v0, v0); yield return Wait(1.5f); int k = rig.Spawn(from, 0f); var w = res[n];
                while (w.T < 120f && rig.IsAlive(k)) { var p = rig.Pos[k]; float dp = g.WaterDepth(p.x, p.z); w.Deep = Mathf.Max(w.Deep, dp); if (wd[Mathf.FloorToInt((p.z - fo.y) / fc) * nx + Mathf.FloorToInt((p.x - fo.x) / fc)] > belly) w.Frames++; var q = p - from; q.y = 0f; w.Off = Mathf.Max(w.Off, (q - way * Vector3.Dot(q, way)).magnitude); if (Flat(p - to) < 1.5f) { w.In = true; break; } w.T += Time.deltaTime; yield return null; }
                res[n] = w; Object.Destroy(rig.gameObject); RestoreI(pat); yield return null; Say($"  enemy.water_closes {(n == 0 ? "OFF" : "ON")}: {(w.In ? "got there" : "did NOT get there")} in {w.T:0.0} s, {w.Off:0.0} m off the straight line at most, the deepest water it stood in {w.Deep:0.00} m, {w.Frames} frames in a map square whose middle is deeper than its belly ({belly:0.00} m)");
            }
            Check(res[0].In && res[0].Frames > 0, "switch OFF: it goes through the deep water, as today"); Check(res[1].In && res[1].Frames == 0, "switch ON, alone: it goes round and arrives, never in a square whose middle is deeper than its belly");
            Check(!(res[0].In && res[0].Frames == 0), "  planted fault: the switch left off fails that same question");
            yield return ChargerWater(pat, from, to, way, len);
        }
        // the charger and deep water (home 12-29): the same switch (the patrol's), its own depth; every part with the switch OFF, then ON
        sealed class FakeWall : IBreakCell { public Bounds B; public bool Up = true; public void Damage(float d) { Up = false; BreakCells.Changed(); } public bool Blocking => Up; public Bounds Bounds => B; }
        struct Big { public bool In; public float T, Deep, Turn, Near; public int Frames, Flips, Stops, Walls; }
        static void Launch(SwarmBreaker b, Vector3 way) { var t = typeof(SwarmBreaker); t.GetField("yaw", Any).SetValue(b, Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg); t.GetMethod("Go", Any).Invoke(b, new object[] { SwarmBreaker.State.Charge }); } // FORCED: a charge along way, no wind-up
        static IEnumerator Drive(SwarmBreaker b, GroundData g, Vector3 to, float secs, bool untilStop, System.Action<Big> got)
        {
            var r = new Big { Near = 999f }; float lim = b.settings.waterCloseM, y0 = b.transform.eulerAngles.y, sgn = 0f; int frame = Time.frameCount;
            while (r.T < secs && b)
            {
                if (Time.frameCount == frame) { yield return null; continue; } frame = Time.frameCount; r.T += Time.deltaTime; var p = b.transform.position; float d = g.WaterDepth(p.x, p.z), y = b.transform.eulerAngles.y, dy = Mathf.DeltaAngle(y0, y); y0 = y; r.Deep = Mathf.Max(r.Deep, d); if (d > lim) r.Frames++;
                r.Turn += Mathf.Abs(dy); if (Mathf.Abs(dy) > 0.05f) { if (sgn != 0f && Mathf.Sign(dy) != sgn) r.Flips++; sgn = Mathf.Sign(dy); } r.Near = Mathf.Min(r.Near, Flat(p - to)); r.Stops = b.EdgeStops; r.Walls = b.Smashed; if (r.Near < 2.5f) { r.In = true; break; } if (untilStop && b.Now != SwarmBreaker.State.Charge) break; yield return null;
            }
            got(r);
        }
        static IEnumerator ChargerWater(SwarmRig pat, Vector3 from, Vector3 to, Vector3 way, float len)
        {
            var g = pat.Host.Ground; var walk = new Big[2]; var run = new Big[2]; var wall = new Big[2]; float lim = new BreakerSettings().waterCloseM; var gc = pat.GroundCall;
            // the spot in the deep water on the line where it is deepest, and a dry line for the wall
            Vector3 deep = from; float dm = 0f; for (float s = 0f; s < len; s += 0.5f) { var q = from + way * s; float d = g.WaterDepth(q.x, q.z); if (d > dm) { dm = d; deep = q; } } deep.y = g.SurfaceHeight(deep.x, deep.z);
            Check(dm > lim, $"the line's deepest water ({dm:0.00} m) is over the charger's own depth ({lim:0.00} m, the row enemy.charger_wade_m)");
            Vector3 shore = from; for (float s = 0f; s < len; s += 0.25f) { var q = from + way * s; if (g.WaterDepth(q.x, q.z) > lim) { shore = q - way * 9f; break; } } shore.y = g.SurfaceHeight(shore.x, shore.z);
            Vector3 dry = Vector3.zero, dway = Vector3.forward; bool gotDry = false; for (int i = 0; i < 400 && !gotDry; i++) { var c = pat.Site + Quaternion.Euler(0f, i * 37f, 0f) * Vector3.forward * (10f + i * 0.1f); for (int j = 0; j < 8 && !gotDry; j++) { dway = Quaternion.Euler(0f, j * 45f, 0f) * Vector3.forward; if (LaneOk(g, pat, c, dway, 6f, false)) { dry = c; gotDry = true; } } } dry.y = g.SurfaceHeight(dry.x, dry.z);
            for (int n = 0; n < 2; n++)
            {
                pat.settings.waterCloses = n == 1; string sw = n == 0 ? "OFF" : "ON"; SwarmBreaker b;
                b = SwarmBreaker.Make(from, way); b.LeaveTo = to; yield return Drive(b, g, to, 100f, false, r => walk[n] = r); Object.Destroy(b.gameObject); yield return null;
                Say($"  charger, switch {sw}, walking to the far side: {(walk[n].In ? "got there" : $"not there ({walk[n].Near:0.0} m short at its nearest)")} in {walk[n].T:0.0} s, deepest under its middle {walk[n].Deep:0.00} m, {walk[n].Frames} frames deeper than its depth; it changed its turning side {walk[n].Flips} times, turned {walk[n].Turn:0} deg in all");
                b = SwarmBreaker.Make(shore, way); yield return null; yield return null; b.LeaveTo = to; Launch(b, way); yield return Drive(b, g, to, 8f, true, r => run[n] = r); var stop = b.transform.position; string ended = $"{b.Now}, ran {b.ChargeRan:0.0} m{(b.LastCrash.Length > 0 ? ", crashed into " + b.LastCrash : "")}"; Object.Destroy(b.gameObject); yield return null;
                Say($"  charger, switch {sw}, a charge at the water from 9 m off (FORCED): {ended}, deepest under its middle {run[n].Deep:0.00} m, stops at an edge {run[n].Stops}, came to rest in {g.WaterDepth(stop.x, stop.z):0.00} m");
                if (gotDry) { var fw = new FakeWall { B = new Bounds(dry + dway * 6f + Vector3.up, new Vector3(1.2f, 2f, 1.2f)) }; BreakCells.Register(fw); b = SwarmBreaker.Make(dry, dway); yield return null; yield return null; Launch(b, dway); yield return Drive(b, g, dry + dway * 60f, 6f, true, r => wall[n] = r); string on = b.LastCrash; Object.Destroy(b.gameObject); BreakCells.Unregister(fw); yield return null; Say($"  charger, switch {sw}, a wall piece 6 m ahead on dry ground (made up): smashed {wall[n].Walls}, crashed into {on}"); }
            }
            bool Holds(Big r) => r.Frames == 0;
            Check(walk[0].Frames > 0 && run[0].Frames > 0, "charger, switch OFF: it walks and charges into the deep water, as today");
            Check(Holds(walk[1]) && Holds(run[1]) && run[1].Stops == 1, "charger, switch ON: walking or charging, its middle never stands in water deeper than its own depth; the charge stops at the edge"); Check(!Holds(walk[0]) && !Holds(run[0]), "  planted fault: the switch left off fails that same question");
            Check(walk[1].Flips <= (walk[1].In ? walk[1].T * 0.2f : 2f), $"charger, switch ON, to the far side: no shaking ({walk[1].Flips} changes of turning side in {walk[1].T:0} s; {(walk[1].In ? "on its way round, at most one in 5 s" : "no way found, at most 2")})");
            yield return Waits(pat, from, way, deep, lim);
            Check(gotDry && wall[0].Walls == 1 && wall[1].Walls == 1, "charger: it smashes a wall the same with the switch OFF and ON");
            // the switch comes on while it stands in the deep
            pat.settings.waterCloses = false; var t = SwarmBreaker.Make(deep, way); yield return null; yield return null; t.LeaveTo = to; pat.settings.waterCloses = true; float tt = 0f; while (tt < 60f && gc.Host.Ground.WaterDepth(t.transform.position.x, t.transform.position.z) > lim) { tt += Time.deltaTime; yield return null; }
            Check(tt < 60f, $"charger, the switch turned on while it stands in {dm:0.00} m: not trapped, its middle is out of the deep after {tt:0.0} s"); Object.Destroy(t.gameObject); pat.settings.waterCloses = false; yield return null;
        }
        // he stands still where no dry way leads (in the deep itself): it goes to the edge, turns to him once and waits; he comes round to its side: it charges
        static IEnumerator Waits(SwarmRig pat, Vector3 from, Vector3 way, Vector3 deep, float lim)
        {
            var g = pat.Host.Ground; var pl = pat.Host.Player; var keep = pl.transform.position; float yaw0 = pl.transform.eulerAngles.y; var hunt = typeof(SwarmBreaker).GetField("huntTo", Any); var got = new Big[2]; var still = new float[2]; SwarmBreaker b = null;
            Say($"FORCED: he is set down in the deep at {P(deep)} and stands still; the charger, made at {P(from)}, is told to hunt him");
            for (int n = 0; n < 2; n++)
            {
                pat.settings.waterCloses = n == 1; b = SwarmBreaker.Make(from, way); yield return null; yield return null; float t = 0f, y0 = b.transform.eulerAngles.y, sgn = 0f, st = 0f; var r = new Big { Near = 999f }; var last = b.transform.position;
                while (t < 45f && !r.In)
                {
                    pl.Teleport(deep + Vector3.up * 0.05f, yaw0); hunt.SetValue(b, Time.time + 5f); yield return null; float dt = Time.deltaTime; t += dt; var p = b.transform.position; float y = b.transform.eulerAngles.y, dy = Mathf.DeltaAngle(y0, y); y0 = y; if (g.WaterDepth(p.x, p.z) > lim) r.Frames++;
                    if (Mathf.Abs(dy) > 0.02f) { if (sgn != 0f && Mathf.Sign(dy) != sgn) r.Flips++; sgn = Mathf.Sign(dy); } if (Flat(p - last) > 0.02f || Mathf.Abs(dy) > 0.02f) st = 0f; else st += dt; last = p; r.Near = Mathf.Min(r.Near, Flat(p - deep)); r.In = r.Near < 3f || b.Now == SwarmBreaker.State.Charge;
                }
                r.T = t; got[n] = r; still[n] = st; var face = deep - b.transform.position; float offDeg = Mathf.Abs(Mathf.DeltaAngle(b.transform.eulerAngles.y, Mathf.Atan2(face.x, face.z) * Mathf.Rad2Deg));
                Say($"  charger, switch {(n == 0 ? "OFF" : "ON")}, he stands still in the deep: {(r.In ? $"it came at him after {t:0.0} s" : $"after {t:0} s it stands {Flat(face):0.0} m from him, {offDeg:0} deg off facing him, still for the last {st:0.0} s")}; changes of turning side {r.Flips}, frames too deep {r.Frames}; looks for a way {b.WaySearches}, the dearest {b.WayMs:0.00} ms"); if (n == 0) { Object.Destroy(b.gameObject); yield return null; }
            }
            bool Stood(int n) => !got[n].In && got[n].Frames == 0 && got[n].Flips <= 2 && still[n] > 10f;
            Check(Stood(1), $"charger, switch ON: barred from him it stands at the edge and waits ({got[1].Flips} changes of turning side; at most 2)"); Check(!Stood(0), "  planted fault: the switch left off fails that same question");
            // he comes round: a dry spot on its side, 12 m from it, a dry line between
            var c = b.transform.position; Vector3 spot = default; bool ok = false; for (int i = 0; i < 24 && !ok; i++) { var d = Quaternion.Euler(0f, 180f + (i % 2 == 0 ? 1 : -1) * (i / 2) * 15f, 0f) * way; ok = true; for (float s = 1f; s <= 13f && ok; s += 0.5f) { var q = c + d * s; ok = g.Contains(q.x, q.z) && g.WaterDepth(q.x, q.z) < 0.2f && (pat.Blocked == null || !pat.Blocked(q.x, q.z)); } spot = c + d * 12f; }
            spot.y = g.SurfaceHeight(spot.x, spot.z); float tc = 0f; while (ok && tc < 25f && b.Now != SwarmBreaker.State.Charge) { pl.Teleport(spot + Vector3.up * 0.05f, yaw0); hunt.SetValue(b, Time.time + 5f); tc += Time.deltaTime; yield return null; }
            Check(ok && b.Now == SwarmBreaker.State.Charge, $"charger, switch ON: he comes round to its side (12 m from it) and it charges again, after {tc:0.0} s"); Object.Destroy(b.gameObject); pl.Teleport(keep, yaw0); pat.settings.waterCloses = false; yield return null;
        }
        // the charger's lane (director 29 Dec; -egLane, its own run): one charge through 60 cm of loose snow with enemy.packs_snow OFF, then ON
        static IEnumerator LaneRun(SwarmRig pat, MoveBody mb)
        {
            var g = pat.Host.Ground; var gc = pat.GroundCall; var pg = mb.Pack.Ground; var me = pat.Host.Player.transform.position; const float L = 30f; Vector3 a = default, dir = default, side = default; bool got = false; int tried = 0;
            for (float rr = 20f; rr <= 90f && !got; rr += 6f) for (int i = 0; i < 24 && !got; i++) for (int j = 0; j < 8 && !got; j++)
                    {
                        a = me + Quaternion.Euler(0f, i * 15f, 0f) * Vector3.forward * rr; dir = Quaternion.Euler(0f, j * 45f, 0f) * Vector3.forward; side = new Vector3(dir.z, 0f, -dir.x); bool ok = true;
                        for (float q = -2f; q <= 5f && ok; q += 1f) for (float s = -3f; s <= L + 6f && ok; s += 1f) { var p = a + dir * s + side * q; ok = pat.InWindowPub(p) && g.Contains(p.x, p.z) && g.WaterDepth(p.x, p.z) < 0.01f && (pat.Blocked == null || !pat.Blocked(p.x, p.z)); }
                        if (!ok || tried >= 8) continue; tried++; a.y = g.SurfaceHeight(a.x, a.z); var t0 = SwarmBreaker.Make(a, dir); yield return null; yield return null; Launch(t0, dir); yield return Drive(t0, g, a + dir * 99f, 6f, true, r => { }); got = t0.ChargeRan >= L; Object.Destroy(t0.gameObject); yield return null; // a free run first
                    }
            if (!got) { Check(false, $"a free 30 m lane for a charge ({tried} tried)"); yield break; }
            float own = g.LooseDepth(a.x + dir.x * 15f, a.z + dir.z * 15f); int pts = 0;
            for (float s = -4f; s <= L + 8f; s += pg.PointCell * 0.5f) for (float q = -6f; q <= 9f; q += pg.PointCell * 0.5f) { var p = a + dir * s + side * q; if (!pg.NearestPoint(p.x, p.z, out int i, out int j) || Mathf.Abs(pg.PointLoose(i, j) - 0.6f) < 0.001f) continue; var e = pg.PointEdit(i, j); e.Packed = pg.PointPacked(i, j); e.Snow += 0.6f - pg.PointLoose(i, j); pg.SetPointEdit(i, j, e); pts++; }
            yield return Wait(1f); Say($"the lane: from {P(a)} along ({dir.x:0.00}, {dir.z:0.00}), {L:0} m; its own loose snow {own * 100f:0} cm; FORCED: {pts} snow points set to 60 cm of loose snow");
            const float Held = 18f; // measured only here: from about 22 m on the forced depth did not hold (0 to 158 cm lay there before any charge; the cause was not looked for)
            float Mean(float q, out float most) { float sum = 0f; int n = 0; most = 0f; for (float s = 2f; s <= Held; s += 1f, n++) { var p = a + dir * s + side * q; float d = gc.LooseDepth(p.x, p.z); sum += d; most = Mathf.Max(most, d); } return sum / n; }
            float Rule(float q) { float sum = 0f; int n = 0; for (float s = 2f; s <= Held; s += 1f, n++) { var p = a + dir * s + side * q; sum += gc.SnowRule(p.x, p.z); } return sum / n; }
            var rt = MakeRig(pat, a + dir * 10f); rt.settings.snowSlowShare = pat.settings.snowSlowShare; rt.settings.trailRereadM = 200f; One(rt, "trail_reread"); while (!rt.FlowReady || rt.WalkMs <= 0f) yield return null; float v0 = rt.WalkMs; rt.settings.speedMs = new Vector2(v0, v0); yield return Wait(4f); float w0 = -1f, w1 = -1f, o0 = 0f, o1 = 0f; yield return Walk(rt, a + side * 3f, dir, 16f, (x, y) => { w0 = x; o0 = y; }); RestoreI(pat);
            string Line() { string t = ""; for (float s = 0f; s <= L; s += 1f) { var p = a + dir * s; pg.NearestPoint(p.x, p.z, out int i, out int j); t += $" {gc.LooseDepth(p.x, p.z) * 100f:0}({pg.PointLoose(i, j) * 100f:0})"; } return t; }
            Say($"  along the line, every metre, loose cm (its nearest snow point): before{Line()}");
            var one = Object.FindAnyObjectByType<GE.Survival.One.OneRig>(); string fresh = Path.Combine(Application.temporaryCachePath, "enemyground_fresh.sav"), lane = Path.Combine(Application.temporaryCachePath, "enemyground_lane.sav"); if (one) Say($"  the snow before any charge, by the game's own F5 save: {one.SaveDebug(fresh)}");
            var after = new float[2]; var fAvg = new float[2]; var fMax = new float[2]; float pAvg = 0f, pMax = 0f; int frames = 0; float before = Mean(0f, out _), h0 = 0f, h1 = 0f; { var m = a + dir * 15f; h0 = g.SurfaceHeight(m.x, m.z); }
            for (int n = 0; n < 2; n++)
            {
                pat.settings.packsSnow = n == 1; var b = SwarmBreaker.Make(a, dir); yield return null; yield return null; Launch(b, dir); var sw = System.Diagnostics.Stopwatch.StartNew(); float sum = 0f; int k = 0; yield return null; sw.Restart();
                while (b.Now == SwarmBreaker.State.Charge && k < 5000) { yield return null; float ms = (float)sw.Elapsed.TotalMilliseconds; sw.Restart(); sum += ms; k++; fMax[n] = Mathf.Max(fMax[n], ms); if (n == 1) { pAvg += b.PressMs; pMax = Mathf.Max(pMax, b.PressMs); frames++; } }
                fAvg[n] = sum / Mathf.Max(1, k); after[n] = Mean(0f, out float deepest); Say($"  one charge, enemy.packs_snow {(n == 0 ? "OFF" : "ON")}: ran {b.ChargeRan:0.0} m, {b.PointsPressed} snow points pressed; loose snow along its line {before * 100f:0.0} cm before, {after[n] * 100f:0.0} cm after (deepest {deepest * 100f:0.0}); a frame {fAvg[n]:0.0} ms on average, {fMax[n]:0.0} at most ({k} frames, no window)"); Object.Destroy(b.gameObject); yield return Wait(1f);
            }
            Say($"  along the line: after{Line()}"); pat.settings.packsSnow = false; { var m = a + dir * 15f; h1 = g.SurfaceHeight(m.x, m.z); }
            bool Lane(float d) => d < before * 0.3f; Check(Mathf.Abs(before - 0.6f) < 0.02f && Lane(after[1]), $"enemy.packs_snow ON: one charge leaves a lane ({before * 100f:0} cm loose to {after[1] * 100f:0.0} cm; the surface {(h0 - h1) * 100f:0} cm lower at its middle)"); Check(!Lane(after[0]) && Mathf.Abs(after[0] - before) < 0.0001f, "  planted fault: the switch left off fails that same question, and the snow is as it was");
            float walk = rt.WalkMs, on = Rule(0f), beside = Rule(3f); Check(on > beside * 1.2f, $"he walks the lane faster: by his own snow rule {on * walk:0.00} m/s on it, {beside * walk:0.00} beside it (his walk {walk:0.00}; computed, not walked)");
            var mid = a + dir * 15f; bool drawn = mb.Prints && mb.Prints.Data != null; Say($"read-out, wide: loose snow across the lane at its middle:{Cross(gc, mid, side)}; the drawn cut {(drawn ? $"{mb.Prints.PressDepth(mid.x, mid.z) * 100f:0} cm deep at its middle, {mb.Prints.PressDepth(mid.x + side.x * 3f, mid.z + side.z * 3f) * 100f:0} cm 3 m beside it" : "is not made in this run (no print layer)")}");
            Say($"read-out, the pressing itself: {pAvg / Mathf.Max(1, frames):0.00} ms a frame on average, {pMax:0.00} at most");
            yield return Wait(4f); while (!rt.FlowReady) yield return null; yield return Walk(rt, a + side * 3f, dir, 16f, (x, y) => { w1 = x; o1 = y; });
            Check(w0 > 0f && w1 > 0f && w1 < w0 * 0.97f, $"with enemy.trail_reread on too, a swarm machine sent 3 m beside the lane goes over to it: 12 m in {w0:0.00} s before it, {w1:0.00} s with it ({o1:0.0} m off its line; {o0:0.0} before)"); Object.Destroy(rt.gameObject); RestoreI(pat); yield return null;
            if (!one) { Check(false, "the world's F5 save is there"); yield break; }
            // the lane through the game's own save: F5, the snow put back to 60 cm by hand, F9
            float[] Depths() { var d = new float[(int)L + 1]; for (int s = 0; s <= (int)L; s++) { var p = a + dir * s; d[s] = gc.LooseDepth(p.x, p.z); } return d; }
            float Off(float[] x, float[] y) { float o = 0f; for (int i = 0; i < x.Length; i++) o = Mathf.Max(o, Mathf.Abs(x[i] - y[i])); return o; }
            float Cut() => drawn ? mb.Prints.PressDepth(mid.x, mid.z) : 0f; float Top() => g.SurfaceHeight(mid.x, mid.z);
            var d0 = Depths(); float c0 = Cut(), t0s = Top(); string sv = one.SaveDebug(lane); for (float s = -2f; s <= L + 2f; s += pg.PointCell * 0.5f) for (float q = -2f; q <= 2f; q += pg.PointCell * 0.5f) { var p = a + dir * s + side * q; if (!pg.NearestPoint(p.x, p.z, out int i, out int j) || Mathf.Abs(pg.PointLoose(i, j) - 0.6f) < 0.001f) continue; var e = pg.PointEdit(i, j); e.Snow += 0.6f - pg.PointLoose(i, j); pg.SetPointEdit(i, j, e); }
            var d1 = Depths(); string ld = one.LoadDebug(lane); var d2 = Depths(); float c2 = Cut(), t2 = Top(); Say($"save and load: {sv}; {ld}"); Check(d1[15] > 0.5f && Off(d0, d1) > 0.3f, $"  planted fault: with 60 cm put back on the lane it is not the same (up to {Off(d0, d1) * 100f:0.0} cm apart)");
            Check(ld.StartsWith("loaded") && Off(d0, d2) < 0.002f && Mathf.Abs(t2 - t0s) < 0.002f && Mathf.Abs(c2 - c0) < 0.01f, $"the lane is there after F5 and F9: loose snow within {Off(d0, d2) * 1000f:0.0} mm along {L:0} m, its surface within {Mathf.Abs(t2 - t0s) * 1000f:0.0} mm, the drawn cut {c0 * 100f:0} cm and {c2 * 100f:0} cm");
            // what a charge costs, by the length of its press step; every one on the same fresh snow (loaded)
            var names = new[] { "GE.Chunks.Flush", "GE.Chunks.Bake", "GE.Prints.Late" }; var recs = new List<Unity.Profiling.ProfilerRecorder>(); foreach (var x in names) recs.Add(Unity.Profiling.ProfilerRecorder.StartNew(Unity.Profiling.ProfilerCategory.Scripts, x, 1));
            var ch = one.Valley.Chunks; var still = new double[names.Length]; float baseMs = 0f, cost = -1f, cost0 = -1f; var tries = new[] { -1f, 0f, 0.4f, 1f, 1.5f, 1.5f };
            for (int n = 0; n < tries.Length; n++)
            {
                string l = one.LoadDebug(fresh); yield return Wait(8f); pat.settings.packsSnow = tries[n] >= 0f; var b = SwarmBreaker.Make(a, dir); float own1 = b.settings.packEveryM; if (tries[n] >= 0f) b.settings.packEveryM = tries[n]; yield return null; yield return null; Launch(b, dir); yield return null;
                var sum = new double[names.Length]; double pass = 0, disc = 0, fr = 0, topPress = 0, topDraw = 0, topAll = 0; int k = 0; float secs = 0f; int r0 = ch.Rebuilds, b0 = ch.Bakes, p0 = mb.Prints ? mb.Prints.Rebuilds : 0; var sw = System.Diagnostics.Stopwatch.StartNew(); float tail = 0f;
                while (tail < 0.5f && k < 9000)
                {
                    float was = b.PressMs, wasD = was > 0f ? b.PressDiscMs : 0f; yield return null; double ms = sw.Elapsed.TotalMilliseconds; sw.Restart(); bool run = b.Now == SwarmBreaker.State.Charge; if (run) { fr += ms; k++; secs += Time.deltaTime; topAll = System.Math.Max(topAll, ms); } else tail += Time.deltaTime;
                    double dr = 0; for (int x = 0; x < names.Length; x++) { double v = recs[x].Valid ? recs[x].LastValue * 1e-6 : 0; sum[x] += v; dr += v; } topDraw = System.Math.Max(topDraw, dr); disc += wasD; pass += was - wasD; topPress = System.Math.Max(topPress, was);
                }
                double all = pass + disc; for (int x = 0; x < names.Length; x++) all += sum[x]; float perM = (float)all / Mathf.Max(1f, b.ChargeRan); if (n == 0) baseMs = perM; float at60 = (perM - baseMs) * 12f / 60f; if (tries[n] == 0f) cost0 = at60; if (tries[n] == own1) cost = at60;
                Say($"  cost, {(tries[n] < 0f ? "enemy.packs_snow OFF" : $"a press step of {tries[n]:0.0} m")}: a frame {fr / System.Math.Max(1, k):0.00} ms on average, {topAll:0.0} at most ({k} frames, {b.ChargeRan:0.0} m, {secs:0.0} s). The whole charge, ms: pressing {pass:0}, prints pressed {disc:0}, prints drawn {sum[2]:0} ({(mb.Prints ? mb.Prints.Rebuilds : 0) - p0} tiles), ground drawn {sum[0]:0} ({ch.Rebuilds - r0} chunks), colliders {sum[1]:0} ({ch.Bakes - b0}); most in one frame: pressing {topPress:0.0}, drawing {topDraw:0.0}. More than OFF: {perM - baseMs:0.00} ms a metre, {at60:0.00} ms a frame at 60 frames a second"); Object.Destroy(b.gameObject); yield return null;
            }
            foreach (var x in recs) x.Dispose(); pat.settings.packsSnow = false; Check(cost >= 0f && cost < 1f, $"the lane costs under 1 ms a frame at 60 frames a second ({cost:0.00}; pressed every frame, as before, {cost0:0.00})"); File.Delete(fresh); File.Delete(lane);
        }
        static string Cross(SwarmGround gc, Vector3 m, Vector3 side) { string s = ""; for (float q = -2f; q <= 2f; q += 0.5f) { var p = m + side * q; s += $" {q:0.0} m {gc.LooseDepth(p.x, p.z) * 100f:0} cm;"; } return s; }
        // the two slope switches: one machine up a hill, watched frame by frame against the gate's own copy of the slope rule
        struct Climb { public float T, Went, Rule; public int With, Plain, Cross; }
        static IEnumerator HillsAlone(SwarmRig pat, MoveBody mb, Vector3 me, float v0)
        {
            var g = pat.Host.Ground; Vector3 a = default, dir = default; float best = 1f, bestDeg = 0f; const float L = 12f;
            for (float rr = 10f; rr <= 160f; rr += 5f) for (int i = 0; i < 24; i++) for (int j = 0; j < 8; j++)
                    {
                        var c = me + Quaternion.Euler(0f, i * 15f, 0f) * Vector3.forward * rr; var d = Quaternion.Euler(0f, j * 45f, 0f) * Vector3.forward; float k = 0f, h0 = 0f, h1 = 0f; bool ok = true;
                        for (float s = -2f; s <= L + 6f && ok; s += 1f)
                        {
                            var q = c + d * s; if (!g.Contains(q.x, q.z) || (pat.Blocked != null && pat.Blocked(q.x, q.z)) || g.WaterDepth(q.x, q.z) > 0.01f) { ok = false; break; }
                            if (s < 0f || s >= L) continue; float r = g.SurfaceHeight(q.x + d.x, q.z + d.z) - g.SurfaceHeight(q.x, q.z); if (r < 0.1f || r > 0.45f) ok = false; if (s == 0f) h0 = g.SurfaceHeight(q.x, q.z); h1 = g.SurfaceHeight(q.x + d.x, q.z + d.z); k += OldSlope(pat.settings, mb, r, 1f, false) / L;
                        }
                        if (ok && k < best) { best = k; a = c; dir = d; bestDeg = Mathf.Atan2(h1 - h0, L) * Mathf.Rad2Deg; }
                    }
            if (best > 0.92f) { Check(false, $"a steady open hill 10 to 160 m from him that slows him by 8 % or more (the best leaves {best:0.00})"); yield break; }
            Say($"the hill: {P(a)}, {L:0} m up at {bestDeg:0} deg on average; his slope rule leaves {best:0.00} of the speed; no snow slowing (share 0), one speed {v0:0.00} m/s, his slope stretch {mb.Stretch:0.00}");
            var res = new Climb[3]; var names = new[] { "all switches OFF", "enemy.slope_every_frame alone", "enemy.slope_stretch alone" };
            for (int n = 0; n < 3; n++)
            {
                var rig = MakeRig(pat, a + dir * (L * 0.5f)); rig.settings.snowSlowShare = 0f; One(rig, n == 0 ? "" : n == 1 ? "slope_every_frame" : "slope_stretch"); rig.Target = a + dir * (L + 5f); while (!rig.FlowReady || rig.WalkMs <= 0f) yield return null; rig.settings.speedMs = new Vector2(v0, v0); yield return Wait(1f);
                var hgt = (float[])Get(rig, "hgt"); var fo = (Vector2)Get(rig, "fo"); float fc = (float)Get(rig, "fc"); int Cell(Vector3 p) => Mathf.FloorToInt((p.z - fo.y) / fc) * rig.Nx + Mathf.FloorToInt((p.x - fo.x) / fc);
                int k = rig.Spawn(a - dir * 1.5f, Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg); var c = new Climb { T = -1f }; float t = 0f, t0 = -1f; var was = rig.Pos[k]; float vWas = 0f; int frame = Time.frameCount; yield return null;
                while (t < 60f && rig.IsAlive(k))
                {
                    if (Time.frameCount == frame) { yield return null; continue; } bool next = Time.frameCount == frame + 1; frame = Time.frameCount; float dt = Mathf.Min(Time.deltaTime, 0.05f); t += dt; var p = rig.Pos[k]; float v = Flat(rig.Vel[k]), along = Vector3.Dot(p - a, dir);
                    if (t0 < 0f && along >= 1f) t0 = t;
                    if (t0 >= 0f && next && v > 0.05f)
                    {
                        var f = rig.Vel[k]; f.y = 0f; f.Normalize(); float rs = g.SurfaceHeight(was.x + f.x * fc, was.z + f.z * fc) - g.SurfaceHeight(was.x, was.z); c.Went += Flat(p - was); c.Rule += v0 * (rs > 0f ? OldSlope(pat.settings, mb, rs, fc, false) : 1f) * dt;
                        int i0 = Cell(was), i1 = Cell(p); float rise = hgt[i1] - hgt[i0];
                        if (i0 != i1 && rise > 0f) { float plain = OldSlope(pat.settings, mb, rise, fc, false), with = OldSlope(pat.settings, mb, rise, fc, true), top = Mathf.Min(v0, vWas + 18f * dt); if (with - plain > 0.02f) { c.Cross++; if (Mathf.Abs(v / top - with) < 0.008f) c.With++; if (Mathf.Abs(v / top - plain) < 0.008f) c.Plain++; } }
                    }
                    was = p; vWas = v; if (along >= L - 1f) { c.T = t - t0; break; } yield return null;
                }
                res[n] = c; Object.Destroy(rig.gameObject); RestoreI(pat); yield return null;
                Say($"  {names[n]}: the middle 10 m in {c.T:0.00} s; it went {c.Went:0.00} m where the rule on every frame gives {c.Rule:0.00} m; at {c.Cross} cell edges where the stretch matters its speed fitted the plain slope {c.Plain} times, the stretched slope {c.With} times");
            }
            bool Every(Climb c) => c.T > 0f && Mathf.Abs(c.Went / c.Rule - 1f) <= 0.03f; bool Stretched(Climb c) => c.Cross >= 4 && c.With >= 0.8f * c.Cross; float Of(Climb c) => c.Went / Mathf.Max(0.01f, c.Rule);
            Check(Every(res[1]), $"enemy.slope_every_frame alone: up the hill it keeps to his slope rule all the way ({Of(res[1]):0.000} of it)"); Check(res[0].T > 0f && !Every(res[0]), $"  planted fault: the switch left off is seen ({Of(res[0]):0.000} of the rule: faster than it)");
            Check(Stretched(res[2]), $"enemy.slope_stretch alone: at the cell edges the hill counts as less steep, by his stretch ({res[2].With} of {res[2].Cross})"); Check(res[0].T > 0f && !Stretched(res[0]), $"  planted fault: the switch left off is seen ({res[0].With} of {res[0].Cross}; the plain slope fits {res[0].Plain})");
        }
        // ---------------- D. the formulas from before (commit 4d1455807), against the shared call ----------------
        const System.Reflection.BindingFlags Any = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic;
        static object Get(object o, string n) { for (var t = o.GetType(); t != null; t = t.BaseType) { var f = t.GetField(n, Any); if (f != null) return f.GetValue(o); var p = t.GetProperty(n, Any); if (p != null) return p.GetValue(o); } throw new System.Exception($"no '{n}' in {o.GetType().Name}"); }
        static float OldSnow(GroundData g, MoveBody mb, float x, float z, float more)
        {
            float depth = (mb && mb.Pack != null ? mb.Pack.LooseDepth(x, z) : g.LooseDepth(x, z)) + more;
            return Mathf.Clamp(MoveRules.Ground(mb.Settings.ground, mb.Spec, depth, GroundKind.FrozenSoil).Speed, 0.1f, 1f);
        }
        static float OldSlope(SwarmSettings S, MoveBody mb, float rise, float fc, bool stretch)
        {
            float deg = Mathf.Atan2(rise, fc) * Mathf.Rad2Deg; if (stretch) deg /= Mathf.Max(0.1f, mb.Stretch); MoveRules.Slope(mb.Settings.slope, mb.Spec, deg, out float sp, out _, out bool refused, out _);
            if (refused) sp = Mathf.Min(0.25f, mb.Settings.slope.scrambleSpeed); return Mathf.Lerp(1f, Mathf.Clamp(sp, 0.25f, 1f), Mathf.Clamp01(S.slopeSlowShare));
        }
        static void Differ(SwarmRig pat, MoveBody mb, float more, out int cells, out int closed, out int height, out int cost)
        {
            var S = pat.settings; var g = pat.Host.Ground; pat.ReadGround(); var open = (byte[])Get(pat, "open"); var hgt = (float[])Get(pat, "hgt"); var snowC = (byte[])Get(pat, "snowC"); var fo = (Vector2)Get(pat, "fo"); float fc = (float)Get(pat, "fc");
            cells = closed = height = cost = 0;
            for (int z = 0; z < pat.Nz; z++)
                for (int x = 0; x < pat.Nx; x++, cells++)
                {
                    float wx = fo.x + (x + 0.5f) * fc, wz = fo.y + (z + 0.5f) * fc; int c = z * pat.Nx + x;
                    bool on = g.Contains(wx, wz) && (pat.Blocked == null || !pat.Blocked(wx, wz)) && !(S.groundRules && S.waterCloses && g.WaterDepth(wx, wz) > pat.BellyM);
                    if ((open[c] != 0) != on) { closed++; continue; } if (hgt[c] != (on ? g.SurfaceHeight(wx, wz) : 0f)) height++;
                    float sh = on ? OldSnow(g, mb, wx, wz, more) : 1f; if (snowC[c] != (byte)Mathf.Clamp(Mathf.RoundToInt(S.snowCostShare * (1f / Mathf.Max(0.1f, sh) - 1f) * 2f), 0, 20)) cost++;
                }
        }
        static void Same(SwarmRig pat, MoveBody mb)
        {
            var S = pat.settings; Check(SwarmSolids.Count == 0, $"no scene hands over solids yet ({SwarmSolids.Count}): only the older hook closes ground, as before");
            Differ(pat, mb, 0f, out int n, out int c0, out int h0, out int k0); Check(c0 == 0 && h0 == 0 && k0 == 0, $"OFF = today, the map: {n} cells, the shared call against the formulas from before: {c0} differ in closed or open, {h0} in height, {k0} in snow cost");
            var fo = (Vector2)Get(pat, "fo"); float fc = (float)Get(pat, "fc"); var open = (byte[])Get(pat, "open"); int o = System.Array.IndexOf(open, (byte)1); var at = new Vector3(fo.x + (o % pat.Nx + 0.5f) * fc, 0f, fo.y + (o / pat.Nx + 0.5f) * fc);
            SwarmSolids.HandCell(pat, "planted", at, 0.4f); Differ(pat, mb, 0f, out _, out int c1, out _, out _); SwarmSolids.Drop(pat); Check(c1 == 1, $"  planted fault: one more closed cell is seen ({c1})");
            Differ(pat, mb, 0.1f, out _, out _, out _, out int k1); Check(k1 > 0, $"  planted fault: 10 cm more snow in the old formula is seen ({k1} cells)");
            // speeds: snow at the feet at every 7th cell, uphill for rises 0 to 2 m a cell
            var gc = pat.GroundCall; var feet = pat.Feet; var g = pat.Host.Ground; int ns = 0, ds = 0, nr = 0, dr = 0, pr = 0, nb = 0, db = 0, pb = 0; float most = 0f; string where = "";
            for (int c = 0; c < open.Length; c += 7) { if (open[c] == 0) continue; float x = fo.x + (c % pat.Nx + 0.5f) * fc, z = fo.y + (c / pat.Nx + 0.5f) * fc; ns++; if (Mathf.Lerp(1f, OldSnow(g, mb, x, z, 0f), Mathf.Clamp01(S.snowSlowShare)) != gc.Snow(x, z, feet)) ds++;
                // the charger's own, at both shares 1: the formula from before against the shared call
                var cf = new GroundFeet { SnowShare = 1f, SlopeShare = 1f, Stretch = true }; float rise = g.SurfaceHeight(x + 1f, z) - g.SurfaceHeight(x, z), was = Mathf.Lerp(1f, OldSnow(g, mb, x, z, 0f), 1f);
                if (rise > 0f) { MoveRules.Slope(mb.Settings.slope, mb.Spec, Mathf.Atan2(rise, 1f) * Mathf.Rad2Deg / Mathf.Max(0.1f, mb.Stretch), out float sp, out _, out bool refused, out _); if (refused) sp = 0.25f; was *= Mathf.Lerp(1f, Mathf.Clamp(sp, 0.25f, 1f), 1f); }
                nb++; float nw = gc.Speed(x, z, 1f, 0f, 1f, cf); if (was != nw) { db++; if (Mathf.Abs(was - nw) > most) { most = Mathf.Abs(was - nw); where = $"rise {rise:0.000} m, was {was:R}, now {nw:R}"; } } cf.SnowShare = 0.9f; if (was != gc.Speed(x, z, 1f, 0f, 1f, cf)) pb++; }
            var half = feet; half.SlopeShare *= 0.9f; for (float r = 0.01f; r <= 2f; r += 0.01f) { nr++; float was = OldSlope(S, mb, r, fc, S.slopeStretch); if (was != gc.Uphill(r, fc, feet)) dr++; if (was != gc.Uphill(r, fc, half)) pr++; }
            Check(ds == 0 && dr == 0 && most < 1e-6f, $"OFF = today, the speeds: snow {ds} of {ns} differ, uphill {dr} of {nr} rises differ, the charger's rule (shares 1) {db} of {nb} differ, by {most:0.0000000} at most (under a millionth is rounding){(where.Length > 0 ? ": " + where : "")} (his slope stretch now {mb.Stretch:0.00})");
            Check(pr > 0 && pb > 0, $"  planted fault: shares 0.9 in place of 1 are seen (uphill {pr}, charger {pb})");
            var br = new GameObject("breaker (numbers only)"); br.SetActive(false); var bs = br.AddComponent<SwarmBreaker>().settings; CrashSheet(bs); Object.DestroyImmediate(br);
        }
        static void CrashSheet(BreakerSettings s) => Check(s.snowShare == 0f && s.slopeShare == 0f, $"the charger's two shares are 0: the ground does not slow it, as before ({s.snowShare}, {s.slopeShare})");
        // ---------------- E. the crash site's solids, handed over, against its own rule ----------------
        static void Handed(SwarmRig pat)
        {
            MonoBehaviour who = null; foreach (var m in Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None)) if (m.GetType().Name == "CrashWatchPatrol") who = m; // by its owner: a sleeper wraps the hook
            var rule = who ? who.GetType().GetMethod("RockAt", Any) : null; if (rule == null) { Check(false, "the crash site's own closed-ground rule was found"); return; } var its = (System.Func<float, float, bool>)System.Delegate.CreateDelegate(typeof(System.Func<float, float, bool>), who, rule);
            var r = Get(who, "r"); var root = (Transform)Get(r, "CrashRoot"); var rocks = (List<Collider>)Get(who, "rockCols"); var bankOpen = (System.Func<Collider, bool>)System.Delegate.CreateDelegate(typeof(System.Func<Collider, bool>), who, who.GetType().GetMethod("BankOpen", Any));
            // these are the lines the page gives for the crash site's file
            SwarmSolids.Hand(who, "wreck", root, null, SolidRule.Body, c => bankOpen(c) || c.name == "HULL_floor_fill"); SwarmSolids.Hand(who, "rocks", null, rocks.ToArray(), SolidRule.Rock); if ((bool)Get(r, "BenchSpotSet")) SwarmSolids.HandCell(who, "bench", (Vector3)Get(r, "BenchSpotAt"), 0.5f);
            int Count(out int n, out int shut, out string first)
            {
                var g = pat.Host.Ground; var fo = (Vector2)Get(pat, "fo"); float fc = (float)Get(pat, "fc"); int d = 0; n = shut = 0; first = "";
                for (int z = 0; z < pat.Nz; z++) for (int x = 0; x < pat.Nx; x++) { float wx = fo.x + (x + 0.5f) * fc, wz = fo.y + (z + 0.5f) * fc; if (!g.Contains(wx, wz)) continue; n++; bool was = its(wx, wz), now = SwarmSolids.At(wx, wz, g); if (was) shut++; if (was != now) { d++; if (first.Length < 160) first += $" ({wx:0.0}, {wz:0.0}) {(was ? "closed" : "open")} by its rule;"; } }
                return d;
            }
            { int inW = 0, tall = 0, shutR = 0; var g = pat.Host.Ground; var fo = (Vector2)Get(pat, "fo"); float fc = (float)Get(pat, "fc"); var under = (System.Func<float, float, bool>)System.Delegate.CreateDelegate(typeof(System.Func<float, float, bool>), who, who.GetType().GetMethod("UnderRock", Any));
              foreach (var c in rocks) if (c && pat.InWindowPub(c.bounds.center)) { inW++; if (c.bounds.max.y > g.SurfaceHeight(c.bounds.center.x, c.bounds.center.z) + 0.5f) tall++; }
              for (int z = 0; z < pat.Nz; z++) for (int x = 0; x < pat.Nx; x++) if (under(fo.x + (x + 0.5f) * fc, fo.y + (z + 0.5f) * fc)) shutR++;
              // the rock rule on every rock shape itself, wherever it stands (its middle and 8 places round it)
              int asked = 0, shut = 0, dif = 0; foreach (var c in rocks) if (c) for (int i = 0; i < 9; i++) { var q = c.bounds.center + (i == 0 ? Vector3.zero : Quaternion.Euler(0f, i * 45f, 0f) * Vector3.forward * (Mathf.Max(c.bounds.extents.x, c.bounds.extents.z) * 0.8f)); if (!g.Contains(q.x, q.z)) continue; asked++; bool was = its(q.x, q.z), now = SwarmSolids.At(q.x, q.z, g); if (was) shut++; if (was != now) dif++; }
              Say($"rocks: {rocks.Count} shapes, {inW} on the patrol's map, {tall} of them over 0.5 m high; {shutR} cells there have a rock over their middle by its rule"); Check(dif == 0 && shut > 0, $"at the rocks themselves: {asked} places asked, {shut} closed by its rule, {dif} differ from the handed-over solids");
            }
            int diff = Count(out int all, out int closed, out string f0); SwarmSolids.Drop(who, "wreck"); int planted = Count(out _, out _, out _); SwarmSolids.Drop(who);
            Check(diff == 0 && closed > 0, $"the crash site's solids handed over ({rocks.Count} rock shapes, the wreck, the bench spot) close the same cells as its own rule: {diff} of {all} differ, {closed} closed{f0}");
            Check(planted > 0, $"  planted fault: the wreck left out is seen ({planted} cells)"); Check(SwarmSolids.Count == 0, "all handed solids taken back"); pat.ReadGround();
        }
        static void Water(SwarmRig pat)
        {
            var g = pat.Host.Ground; var fo = (Vector2)Get(pat, "fo"); float fc = (float)Get(pat, "fc"), most = 0f; int wet = 0, deep = 0;
            for (int z = 0; z < pat.Nz; z++) for (int x = 0; x < pat.Nx; x++) { float d = g.WaterDepth(fo.x + (x + 0.5f) * fc, fo.y + (z + 0.5f) * fc); if (d > 0.01f) wet++; if (d > pat.BellyM) deep++; most = Mathf.Max(most, d); }
            Say($"read-out, open water on the patrol's map: {wet} of {pat.Nx * pat.Nz} cells, {deep} deeper than a machine's belly ({pat.BellyM * 100f:0} cm; those close with enemy.water_closes on); the deepest {most:0.00} m");
        }
        static IEnumerator Charger(Vector3 a, Vector3 dir, float L)
        {
            var tm = new float[2];
            for (int i = 0; i < 2; i++)
            {
                var b = SwarmBreaker.Make(a - dir * 2f, dir); b.settings.snowShare = b.settings.slopeShare = i; b.LeaveTo = a + dir * (L + 8f); float t = 0f, t0 = -1f; tm[i] = -1f;
                while (t < 60f && b && b.Now != SwarmBreaker.State.Dead) { var p = b.transform.position - a; p.y = 0f; float s = Vector3.Dot(p, dir); if (t0 < 0f && s >= 2f) t0 = t; if (s >= 14f) { tm[i] = t - t0; break; } t += Time.deltaTime; yield return null; }
                if (b) Object.Destroy(b.gameObject); yield return null;
            }
            Say($"read-out, the charger walking 12 m of the deep lane: {tm[0]:0.0} s with its shares at 0 (today), {tm[1]:0.0} s at 1 (-1 = it did not get there)");
        }
        // what holds one still: the scene's body rule (its last held step) and the solids within half a metre, at the heights that rule reads
        static string Holds(SwarmRig pat, Vector3 p)
        {
            MonoBehaviour who = null; foreach (var m in Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None)) if (m.GetType().Name == "CrashWatchPatrol") who = m; string s = who ? $"the crash site's body rule held {Get(who, "BodyHeld")} steps, slid {Get(who, "BodyPushes")}, the last held at {P((Vector3)Get(who, "LastHeldAt"))}; solids there:" : "solids there:";
            foreach (float up in new[] { 0.45f, 0.9f }) { int n = Physics.OverlapSphereNonAlloc(p + Vector3.up * up, 0.5f, hits, ~0, QueryTriggerInteraction.Ignore); for (int i = 0; i < n; i++) s += $" '{hits[i].name}' at {up:0.00} m;"; } return s;
        }
        static IEnumerator RunIn(SwarmRig pat, float v0, Vector3 me)
        {
            var from = new List<Vector3>(); var g = pat.Host.Ground; var res = new string[2];
            for (int i = 0; i < 2; i++)
            {
                var r = MakeRig(pat, me); r.settings.snowSlowShare = pat.settings.snowSlowShare; r.settings.slopeEveryFrame = r.settings.slopeStretch = r.settings.trailReread = r.settings.waterCloses = i == 1; r.Target = me;
                while (!r.FlowReady || r.WalkMs <= 0f) yield return null; r.settings.speedMs = new Vector2(v0, v0); yield return Wait(1f);
                if (i == 0) for (int k = 0; k < 24 && from.Count < 6; k++) { var q = me + Quaternion.Euler(0f, k * 15f, 0f) * Vector3.forward * 45f; if (!g.Contains(q.x, q.z)) continue; q.y = g.SurfaceHeight(q.x, q.z); if (r.Reachable(q) && (from.Count == 0 || Flat(from[from.Count - 1] - q) > 20f)) from.Add(q); }
                var at = new float[from.Count]; var ks = new int[from.Count]; for (int k = 0; k < ks.Length; k++) { ks[k] = r.Spawn(from[k], 0f); at[k] = -1f; }
                float t = 0f; int inN = 0; while (t < 75f && inN < ks.Length) { for (int k = 0; k < ks.Length; k++) if (at[k] < 0f && Flat(r.Pos[ks[k]] - me) < 3f) { at[k] = t; inN++; } t += Time.deltaTime; yield return null; }
                for (int k = 0; k < ks.Length; k++) if (at[k] < 0f) { var p = r.Pos[ks[k]]; Say($"  one did not arrive in 75 s: sent from {P(from[k])}, stands at {P(p)}, {Flat(p - me):0.0} m from him; {r.FlowNote(ks[k])}, moving {r.Vel[ks[k]].magnitude:0.00} m/s; {Holds(pat, p)}"); }
                float sum = 0f; foreach (var x in at) if (x >= 0f) sum += x; res[i] = $"{inN} of {ks.Length} came within 3 m, {(inN > 0 ? sum / inN : -1f):0.0} s on average ({string.Join(", ", System.Array.ConvertAll(at, x => x.ToString("0.0")))})"; Object.Destroy(r.gameObject); RestoreI(pat); yield return null;
            }
            Say($"read-out, the run-in to him from 45 m (one speed; no bites: the gate's machines only run): new switches OFF: {res[0]}; all four ON: {res[1]}");
        }
        static float DeepM = 0.22f; static int flatSeen; static float deepestFlat;
        static bool LaneOk(GroundData g, SwarmRig pat, Vector3 a, Vector3 dir, float L, bool deep)
        {
            float h0 = g.SurfaceHeight(a.x, a.z);
            for (float s = -3f; s <= L + 8f; s += 1f)
            {
                var q = a + dir * s; if (!g.Contains(q.x, q.z) || (pat.Blocked != null && pat.Blocked(q.x, q.z)) || g.WaterDepth(q.x, q.z) > 0.01f) return false;
                if (Mathf.Abs(g.SurfaceHeight(q.x, q.z) - h0) > 0.07f * Mathf.Abs(s) + 0.3f) return false; // under about 4 deg
                if (deep && s >= 0f && s <= L && g.LooseDepth(q.x, q.z) < DeepM) return false;
            }
            return true;
        }
        static bool FindLanes(GroundData g, SwarmRig pat, Vector3 me, out Vector3 a0, out Vector3 dir, out Vector3 side)
        {
            flatSeen = 0; deepestFlat = 0f; a0 = dir = side = Vector3.zero;
            foreach (float want in new[] { 0.22f, 0.15f, 0.1f })
            {
                DeepM = want;
                if (Find(g, pat, me, out a0, out dir, out side)) { if (want < 0.22f) Say($"(no flat strip with 22 cm of loose snow; this one has at least {want * 100f:0} cm)"); return true; }
            }
            Say($"no strip: {flatSeen} flat open strips seen 20 to 160 m from him; the most loose snow on any of them {deepestFlat * 100f:0} cm"); return false;
        }
        static bool Find(GroundData g, SwarmRig pat, Vector3 me, out Vector3 a0, out Vector3 dir, out Vector3 side)
        {
            for (float rr = 20f; rr <= 160f; rr += 5f)
                for (int i = 0; i < 24; i++)
                {
                    float ang = i * 15f * Mathf.Deg2Rad; var c = me + new Vector3(Mathf.Sin(ang), 0f, Mathf.Cos(ang)) * rr;
                    for (int j = 0; j < 4; j++)
                    {
                        dir = Quaternion.Euler(0f, j * 45f, 0f) * Vector3.forward; side = Vector3.Cross(Vector3.up, dir); a0 = c - dir * 8f;
                        if (DeepM == 0.22f && LaneOk(g, pat, a0, dir, 16f, false)) { flatSeen++; float mn = 9f; for (float s = 0f; s <= 16f; s += 1f) { var q = a0 + dir * s; mn = Mathf.Min(mn, g.LooseDepth(q.x, q.z)); } deepestFlat = Mathf.Max(deepestFlat, mn); }
                        if (LaneOk(g, pat, a0, dir, 16f, true) && LaneOk(g, pat, a0 + side * 3.5f, dir, 16f, false) && LaneOk(g, pat, a0 + side * 1.75f, dir, 16f, false)) return true;
                    }
                }
            a0 = dir = side = Vector3.zero; return false;
        }
        static readonly Collider[] hits = new Collider[32];
        static bool InBank(Collider c, SwarmRig pat, Vector3 p)
        {
            var b = c.bounds; if (p.x < b.min.x || p.x > b.max.x || p.z < b.min.z || p.z > b.max.z) return false;
            int n = Physics.OverlapBoxNonAlloc(new Vector3(p.x, pat.Host.Ground.SurfaceHeight(p.x, p.z) + 0.65f, p.z), new Vector3(0.2f, 0.25f, 0.2f), hits, Quaternion.identity, ~0, QueryTriggerInteraction.Ignore); // its body band (as the patrol's closed-ground test reads it)
            for (int i = 0; i < n; i++) if (hits[i] == c) return true; return false;
        }
        static bool FindBank(GroundData g, SwarmRig pat, Vector3 me, out Collider bank, out Vector3 s1, out Vector3 s2)
        {
            var best = new List<Collider>();
            foreach (var c in Object.FindObjectsByType<Collider>(FindObjectsSortMode.None))
            {
                if (!c || c.isTrigger || !(c.name.StartsWith("COL_") || c.name.StartsWith("BERM_"))) continue; var ctr = c.bounds.center; float d = Flat(ctr - me);
                if (d < 8f || d > 90f || pat.Blocked == null || !pat.Blocked(ctr.x, ctr.z)) continue; best.Add(c);
            }
            best.Sort((x, y) => Flat(x.bounds.center - me).CompareTo(Flat(y.bounds.center - me)));
            foreach (var c in best)
            {
                var b = c.bounds; bool alongX = b.size.x < b.size.z; var ax = alongX ? Vector3.right : Vector3.forward; float half = (alongX ? b.size.x : b.size.z) * 0.5f + 3f;
                var p1 = b.center - ax * half; var p2 = b.center + ax * half;
                if (!g.Contains(p1.x, p1.z) || !g.Contains(p2.x, p2.z) || pat.Blocked(p1.x, p1.z) || pat.Blocked(p2.x, p2.z)) continue;
                p1.y = g.SurfaceHeight(p1.x, p1.z); p2.y = g.SurfaceHeight(p2.x, p2.z); bank = c; s1 = p1; s2 = p2; return true;
            }
            bank = null; s1 = s2 = Vector3.zero; return false;
        }
    }
}
