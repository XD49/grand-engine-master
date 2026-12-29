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
    // -egOff: the red run: groundRules (and the snow slowing) OFF on the gate's rig and on the patrol's (so banks are open to them). A and B must go red.
    // Bots prove no bugs only; how it looks needs a window.
    [InitializeOnLoad]
    public static class EnemyGroundGate
    {
        static readonly bool on = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-enemyGround1") >= 0;
        static readonly bool off = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-egOff") >= 0;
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
            try { var dir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/office/enemy-ground-1")); Directory.CreateDirectory(dir); File.WriteAllLines(Path.Combine(dir, off ? "gate_red_ground_off.txt" : "gate.txt"), lines); } catch { }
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
            if (off) { pat.settings.slopeEveryFrame = true; Debug.Log("SHEET REFUSED (planted by the gate's red run)"); Say("FORCED (red run): one new switch ON and one SHEET REFUSED line planted"); }
            Say($"the patrol's swarm stands: groundRules {pat.settings.groundRules}, snow share {pat.settings.snowSlowShare}, slope share {pat.settings.slopeSlowShare}; slope every frame {pat.settings.slopeEveryFrame}, stretch {pat.settings.slopeStretch}, trail re-read {pat.settings.trailReread}, water closed {pat.settings.waterCloses} (the sheet's values: all new switches must be off)");
            Check(!pat.settings.slopeEveryFrame && !pat.settings.slopeStretch && !pat.settings.trailReread && !pat.settings.waterCloses, "every new switch is OFF in his game (the behaviour from before)");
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
            Say($"FORCED: the gate's rig: the patrol's settings, snow share {Share} (so the share shows), one speed {v0:0.00} m/s for both lanes, no fan-out, groundRules {rig.settings.groundRules}");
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
