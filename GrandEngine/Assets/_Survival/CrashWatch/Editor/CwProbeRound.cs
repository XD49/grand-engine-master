using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.FireScene;
using GE.Survival.Snow;
using GE.Survival.Swarm;
using UnityEngine;

namespace GE.Survival.CrashWatch.EditorTools
{
    // The Lead 12-29 (the office's find: one of six machines stood 75 s at a wing piece): machines sent round each piece of the wreck; none may stay within 1 m of one spot for more than 10 s.
    // -cwRound -cwSeed N -cwRebuild [-cwOldBand: the map's old height band]. Without -cwRebuild: today's wreck (a reading; its bands are left as they are).
    // They run on a swarm of the gate's own with the patrol's map, floors and body rule. No biting, no hunting: they only run to the far side. Then the same number run to him by the hull fire.
    public static partial class CwProbe
    {
        static bool CwRound => HasArg("-cwRound"); static bool NoFan => HasArg("-cwNoFan");
        static IEnumerator RunRound()
        {
            outDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/world/crash-rebuild/round/")); Directory.CreateDirectory(outDir); bool reb = HasArg("-cwRebuild"); CrashWatchPatrol.ProbeOldBand = HasArg("-cwOldBand"); CrashWatchPatrol.ProbeHold = true;
            pre = $"s{seed}_{(reb ? "rebuild" : "today")}{(CrashWatchPatrol.ProbeOldBand ? "_oldband" : "")}{(System.Environment.GetCommandLineArgs().Any(a => a.Contains("steady_on")) ? "_steady" : "")}_"; laneFile = outDir + pre + "facts.txt"; File.WriteAllText(laneFile, ""); laneBad = 0; yield return Up6(); var r = CrashWatchRig.I; if (T == null || !r || !r.CrashLaid) { LSay("the crash world did not come up"); Done(2); yield break; }
            var cb = Object.FindAnyObjectByType<ColdBody>(); void Keep() { if (cb) { cb.Warmth = 100f; cb.Health = 100f; } } IEnumerator Wait(float s) { float t = Time.time; while (Time.time - t < s) { Keep(); yield return null; } }
            { float t = Time.time; while (!r.HullNightLaid && Time.time - t < 60f) { Keep(); yield return null; } } yield return Wait(6f); var pat = CrashWatchPatrol.I; { float t = Time.time; while (Time.time - t < 30f && !(pat && pat.EnsureSwarm() && pat.WreckOnMap > 0)) { Keep(); yield return null; pat = CrashWatchPatrol.I; } }
            if (!pat || !pat.Swarm || pat.WreckOnMap <= 0) { LSay("the patrol's map did not come up"); Done(2); yield break; } yield return Wait(6f);
            var parts = new List<(string name, Bounds b)>(); if (r.Lay != null) foreach (var p in r.Pieces) parts.Add((p.Solid.name, p.Solid.bounds)); else foreach (var c in r.CrashRoot.GetComponentsInChildren<Collider>()) if (!c.isTrigger && !c.attachedRigidbody && (c.name.StartsWith("HULL_") || c.name.StartsWith("WING_") || c.name.StartsWith("ENG_")) && c.name != "HULL_floor_fill" && Mathf.Max(c.bounds.size.x, c.bounds.size.z) > 2f) parts.Add((c.name, c.bounds));
            LSay($"=== MACHINES round the wreck, seed {T.Seed}, {(r.Lay != null ? "the REBUILD" : "TODAY's crash")}, {(CrashWatchPatrol.ProbeOldBand || r.Lay == null ? "the map's old band 0.35 to 0.95 m" : $"one band {CrashWatchPatrol.BodyLoM:0.00} to {CrashWatchPatrol.BodyHiM:0.00} m")}; {parts.Count} pieces, {pat.WreckOnMap} solids on their map");
            bool steady = pat.Swarm.settings.steadyWay; int roundsAll = 0, circAll = 0, circHere = 0, roundsHere = 0, worstR = 0; LSay($"  enemy.steady_way is {(steady ? "ON" : "OFF")} (read from the patrol's own swarm)"); int sent = 0, home = 0, stuckAll = 0, late = 0, noStart = 0; const int N = 12;
            // what the swarm's own rule asks of a stuck one: its fan-out's direction, and which cells round it may be stepped into (north at the top)
            string FanNote(SwarmRig w, int k, Vector3 target)
            {
                try
                {
                    const System.Reflection.BindingFlags F = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public; var ty = typeof(SwarmRig); var p = w.Pos[k]; var to = Flat(target - p); float d = to.magnitude;
                    var hold = (float[])ty.GetField("fanHold", F).GetValue(w); float was = hold[k]; var fan = (Vector2)ty.GetMethod("Fan", F).Invoke(w, new object[] { k, p, w.FlowAt(p), new Vector2(to.x, to.z) / Mathf.Max(0.01f, d), d, w.settings }); hold[k] = was;
                    var idx = ty.GetMethod("Idx", F); var cost = ty.GetMethod("StepCost", F); var fo = (Vector2)ty.GetField("fo", F).GetValue(w); float fc = w.settings.flowCellM; int a = (int)idx.Invoke(w, new object[] { p }); string s = "";
                    for (int z = 1; z >= -1; z--) { for (int x = -1; x <= 1; x++) { int c = (int)idx.Invoke(w, new object[] { p + new Vector3(x * fc, 0f, z * fc) }); s += x == 0 && z == 0 ? "o" : (int)cost.Invoke(w, new object[] { a, c }) < 0 ? "#" : "."; } s += z > -1 ? "/" : ""; }
                    return $"fan-out sends it ({fan.x:0.00}, {fan.y:0.00}), {Mathf.Repeat((p.x - fo.x) / fc, 1f):0.000} {Mathf.Repeat((p.z - fo.y) / fc, 1f):0.000} into its cell, round it {s}";
                }
                catch (System.Exception e) { return "fan-out not read: " + e.GetType().Name; }
            }
            IEnumerator Leg(string what, Vector3 mid, Vector3 target, float from0, float from1, float radius, float arrive, System.Action<int, int> said)
            {
                var g0 = SwarmRig.I; var go = new GameObject("SwarmRig (crash round gate)"); var w = go.AddComponent<SwarmRig>(); typeof(SwarmRig).GetProperty("I").GetSetMethod(true).Invoke(null, new object[] { g0 });
                JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(pat.Swarm.settings), w.settings); if (NoFan) w.settings.fanShare = 0f; w.Host = pat.Swarm.Host; w.Blocked = pat.Swarm.Blocked; w.FloorOver = pat.Swarm.FloorOver; w.BodyRule = pat.Swarm.BodyRule; w.FollowPlayer = false; w.SetSite(mid); w.Target = target;
                { float t = Time.time; while (!w.FlowReady && Time.time - t < 30f) { Keep(); yield return null; } } yield return Wait(1f);
                var ks = new List<int>(); for (int k = 0; k < N; k++) for (float more = 0f; more <= 9f; more += 1.5f) { var q = mid + Quaternion.Euler(0f, Mathf.Lerp(from0, from1, k / (N - 1f)), 0f) * Vector3.forward * (radius + more); q.y = r.GroundY(q.x, q.z); if (!w.Reachable(q) || w.Blocked(q.x, q.z)) { if (more > 8.9f) noStart++; continue; } ks.Add(w.Spawn(q, 0f)); break; }
                var spot = new Vector3[SwarmRig.Max]; var since = new float[SwarmRig.Max]; var stuck = new HashSet<int>(); foreach (int k in ks) { spot[k] = w.Pos[k]; since[k] = Time.time; } sent += ks.Count; var cells = new Dictionary<int, int>[SwarmRig.Max]; var lastC = new int[SwarmRig.Max]; var stepN = new int[SwarmRig.Max]; var rnd = new int[SwarmRig.Max]; float fcl = w.settings.flowCellM; int CellOf(Vector3 q) => Mathf.FloorToInt((q.x + 9000f) / fcl) * 20000 + Mathf.FloorToInt((q.z + 9000f) / fcl); foreach (int k in ks) { cells[k] = new Dictionary<int, int>(); lastC[k] = CellOf(w.Pos[k]); cells[k][lastC[k]] = 0; }
                int here = 0, traced = -1, tr0 = 0; float t0 = Time.time;
                while (here < ks.Count && Time.time - t0 < 60f)
                {
                    Keep(); foreach (int k in ks) { if (!w.IsAlive(k)) continue; { int c = CellOf(w.Pos[k]); if (c != lastC[k]) { stepN[k]++; if (cells[k].TryGetValue(c, out int was) && stepN[k] - was >= 3) { rnd[k]++; if (rnd[k] == 3) LSay($"    CIRCLES {what}: machine {k} at ({w.Pos[k].x:0.0}, {w.Pos[k].z:0.0}), {Flat(w.Pos[k] - target).magnitude:0.0} m short"); } cells[k][c] = stepN[k]; lastC[k] = c; } } if (Flat(w.Pos[k] - target).magnitude < arrive) { here++; w.Remove(k); continue; } if (Flat(w.Pos[k] - spot[k]).magnitude > 1f) { spot[k] = w.Pos[k]; since[k] = Time.time; } else if (Time.time - since[k] > 10f && stuck.Add(k)) { string by = ""; foreach (var o in Physics.OverlapSphere(w.Pos[k] + Vector3.up * 0.7f, 0.8f, ~0, QueryTriggerInteraction.Ignore)) if (!o.name.StartsWith("Chunk")) by += " " + o.name; LSay($"    STUCK {what}: at ({w.Pos[k].x:0.0}, {w.Pos[k].z:0.0}), {Flat(w.Pos[k] - target).magnitude:0.0} m short, by{(by == "" ? " nothing" : by)}; {w.FlowNote(k)}; its way {Mathf.Atan2(w.FlowAt(w.Pos[k]).x, w.FlowAt(w.Pos[k]).y) * Mathf.Rad2Deg:0}, speed {w.Vel[k].magnitude:0.00}; {pat.BodyNote(w.Pos[k])}; {FanNote(w, k, target)}"); if (traced < 0) { traced = k; tr0 = Time.frameCount; } } }
                    if (traced >= 0 && w.IsAlive(traced) && Time.frameCount - tr0 is > 0 and <= 24) { var q = w.Pos[traced]; LSay($"      trace {Time.frameCount - tr0}: ({q.x:0.000}, {q.z:0.000}) v ({w.Vel[traced].x:0.00}, {w.Vel[traced].z:0.00}) way ({w.FlowAt(q).x:0.0}, {w.FlowAt(q).y:0.0}) {w.FlowNote(traced)}; body rule slid {pat.BodyPushes} held {pat.BodyHeld}, swarm slid {w.Slides}"); }
                    yield return null;
                }
                foreach (int k in ks) { roundsHere += rnd[k]; if (rnd[k] >= 3) circHere++; worstR = Mathf.Max(worstR, rnd[k]); } int left = ks.Count - here; home += here; stuckAll += stuck.Count; late += Mathf.Max(0, left - stuck.Count); said(ks.Count, here); if (left > 0) LSay($"    {what}: {here} of {ks.Count} arrived in {Time.time - t0:0} s, {stuck.Count} stuck"); Object.Destroy(go); yield return null;
            }
            foreach (var (name, b) in parts)
            {
                float rad = Mathf.Max(b.extents.x, b.extents.z) + 5f; var mid = new Vector3(b.center.x, 0f, b.center.z); roundsHere = circHere = 0; int a0 = sent, h0 = home, s0 = stuckAll, n0 = noStart;
                foreach (float side in new[] { 0f, 90f, 180f, 270f })
                {
                    Vector3 tg = default; bool ok = false; for (float more = 0f; more < 9f && !ok; more += 1f) { tg = mid + Quaternion.Euler(0f, side, 0f) * Vector3.forward * (rad + more); tg.y = r.GroundY(tg.x, tg.z); ok = !pat.Swarm.Blocked(tg.x, tg.z); } if (!ok) { LSay($"    {name}: no open ground to run to at {side:0}"); continue; }
                    yield return Leg($"{name} to its side {side:0}", mid, tg, side + 110f, side + 250f, rad, 2.5f, (x, y) => { });
                }
                LSay($"  {name} ({mid.x:0.0}, {mid.z:0.0}): sent {sent - a0}, arrived {home - h0}, stuck {stuckAll - s0}, starts not found {noStart - n0}; rounds {roundsHere}, circling {circHere}"); roundsAll += roundsHere; circAll += circHere;
            }
            roundsHere = circHere = 0; int hs = 0, hh = 0; yield return Leg("to him by the hull fire", r.HullFireAt, r.HullBodyAt, 0f, 330f, 30f, 3f, (x, y) => { hs = x; hh = y; });
            roundsAll += roundsHere; circAll += circHere; LSay($"  ROUNDS (the office's count: back in a cell left 3 or more cells before; circling = 3 rounds or more), enemy.steady_way {(steady ? "ON" : "OFF")}: {roundsAll} rounds, {circAll} of {sent} machines circle, the worst {worstR}; {stuckAll} stuck, {late} still on their way");
            LSay($"  the body rule turned a step {pat.BodyPushes} times, {pat.BodyBrushed} of them with a shoulder at a steel tip, and held one {pat.BodyHeld} times");
            LGate(hs > 0 && hh == hs, $"their way to his place by the hull fire is open: {hh} of {hs} came within 3 m of it from 30 m round");
            LGate(sent > 0 && stuckAll == 0, $"none stays within 1 m of one spot for more than 10 s: {sent} sent round {parts.Count} pieces and to him, {home} arrived, {stuckAll} stuck{(NoFan ? " (FAN-OUT OFF, a probe)" : "")}, {late} still on their way after 60 s; {noStart} starts not found");
            CrashWatchPatrol.ProbeOldBand = false; Done(laneBad == 0 ? 0 : 1);
        }
    }
}
