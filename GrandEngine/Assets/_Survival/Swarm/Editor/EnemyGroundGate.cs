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
    // -egOff: the red run: groundRules OFF on the gate's rig and on the patrol's (so banks are open to them). A and B must go red.
    // Bots prove no bugs only; how it looks needs a window.
    [InitializeOnLoad]
    public static class EnemyGroundGate
    {
        static readonly bool on = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-enemyGround1") >= 0;
        static readonly bool off = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-egOff") >= 0;
        const float Share = 0.5f;
        static IEnumerator job; static int refused, swarmSheet, fails; static readonly List<string> lines = new List<string>(); static bool done;
        static EnemyGroundGate()
        {
            if (!on) return; Application.logMessageReceived += (m, st, t) => { if (m.StartsWith("SHEET REFUSED")) refused++; if (m.StartsWith("SWARM SHEET")) swarmSheet++; };
            EditorApplication.update += Step;
        }
        static void Say(string s) { lines.Add(s); Debug.Log("ENEMYGROUND " + s); }
        static void Check(bool ok, string s) { if (!ok) fails++; Say($"{(ok ? "ok    " : "FAILED")} {s}"); }
        static void Step()
        {
            if (done || !EditorApplication.isPlaying) return; job ??= Run();
            try { if (!job.MoveNext()) Finish(fails == 0 ? 0 : 1); }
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
            Say($"the patrol's swarm stands: groundRules {pat.settings.groundRules}, snow share {pat.settings.snowSlowShare}, slope share {pat.settings.slopeSlowShare}; slope every frame {pat.settings.slopeEveryFrame}, stretch {pat.settings.slopeStretch}, trail re-read {pat.settings.trailRereadS} s, water closed {pat.settings.waterCloses} (the sheet's values: all new switches must be off)");
            Check(!pat.settings.slopeEveryFrame && !pat.settings.slopeStretch && pat.settings.trailRereadS == 0f && !pat.settings.waterCloses, "every new switch is OFF in his game (the behaviour from before)");
            // the places first (with the rules as he plays them), then the red run's switch
            bool lanes = FindLanes(g, pat, me, out Vector3 a0, out Vector3 dir, out Vector3 side), banked = FindBank(g, pat, me, out Collider bank, out Vector3 s1, out Vector3 s2);
            if (off) { pat.settings.groundRules = false; Say("FORCED (red run): the patrol's groundRules OFF, so drift banks read open"); }

            // ---- A. deep snow against his packed trail ----
            if (!lanes) { Check(false, "a flat open strip of deep snow 25 to 70 m from him (none found)"); yield break; }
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

            // ---- B. a closed drift bank ----
            if (!banked) Check(false, "a closed drift bank with open ground on two sides, 8 to 90 m from him (none found)");
            else
            {
                Object.Destroy(rig.gameObject); yield return null; rig = MakeRig(pat, (s1 + s2) * 0.5f); while (!rig.FlowReady || rig.WalkMs <= 0f) yield return null;
                Say($"bank '{bank.name}' at {P(bank.bounds.center)}, {bank.bounds.size.x:0.0} x {bank.bounds.size.z:0.0} m; sent from {P(s1)} to {P(s2)} (a straight line crosses it)");
                rig.Target = s2; int k = rig.Spawn(s1, 0f); int inside = 0; float t = 0f, near = 999f; Vector3 deepest = Vector3.zero;
                while (t < 45f && rig.IsAlive(k))
                {
                    var p = rig.Pos[k]; if (InBank(bank, pat, p)) { inside++; deepest = p; }
                    near = Mathf.Min(near, Flat(p - s2)); if (near < 1.5f) break; t += Time.deltaTime; yield return null;
                }
                Say($"after {t:0.0} s: {(near < 1.5f ? "it reached the far side (went round)" : $"it did not reach the far side ({near:0.0} m short)")}; frames inside the bank's closed ground: {inside}{(inside > 0 ? $" (e.g. at {P(deepest)})" : "")}");
                Check(inside == 0, "the machine never stood inside the drift bank");
            }
            Object.Destroy(rig.gameObject); RestoreI(pat);
            // ---- C. the sheet ----
            Check(refused == 0, $"no SHEET REFUSED line in the run ({refused})");
            Say($"SWARM SHEET lines (the machines' own new rows): {swarmSheet}");
        }

        static string P(Vector3 v) => $"({v.x:0.0}, {v.z:0.0})";
        static float Flat(Vector3 v) { v.y = 0f; return v.magnitude; }
        static void RestoreI(SwarmRig pat) { var pi = typeof(SwarmRig).GetProperty("I"); pi?.GetSetMethod(true)?.Invoke(null, new object[] { pat }); }
        static SwarmRig MakeRig(SwarmRig pat, Vector3 site)
        {
            var go = new GameObject("SwarmRig (ENEMY-GROUND-1 gate)"); var r = go.AddComponent<SwarmRig>(); RestoreI(pat); // the patrol stays SwarmRig.I
            JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(pat.settings), r.settings);
            r.settings.snowSlowShare = Share; r.settings.fanShare = 0f; r.settings.walkShare = Vector2.one; if (off) r.settings.groundRules = false;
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
            rig.Clear(); rig.Target = a + dir * (L + 6f); int k = rig.Spawn(a - dir * 1.5f, Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg); float t0 = -1f, t = 0f, offM = 0f;
            while (t < 60f && rig.IsAlive(k))
            {
                var p = rig.Pos[k] - a; p.y = 0f; float along = Vector3.Dot(p, dir); offM = Mathf.Max(offM, (p - dir * along).magnitude);
                if (t0 < 0f && along >= 2f) t0 = t; if (along >= 14f) { got(t0 >= 0f ? t - t0 : -1f, offM); rig.Clear(); yield break; }
                t += Time.deltaTime; yield return null;
            }
            got(-1f, offM); rig.Clear();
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
            int n = Physics.OverlapBoxNonAlloc(new Vector3(p.x, p.y + 0.65f, p.z), new Vector3(0.2f, 0.25f, 0.2f), hits, Quaternion.identity, ~0, QueryTriggerInteraction.Ignore); // its body band (as the patrol's closed-ground test reads it)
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
