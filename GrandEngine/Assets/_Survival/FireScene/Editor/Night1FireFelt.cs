using System.Collections;
using System.Collections.Generic;
using System.Text;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.Move;
using GE.Survival.One;
using GE.Survival.Snow;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.FireScene.EditorTools
{
    // COLD-ZERO-1 item 4 (Lead 12-13): the feels-like number at 1 / 1.5 / 2 / 3 m from fires of 3 / 5 / 8 / 12 kW, lee and windward,
    // by day (the area's warmest air) and by night (its coldest), under the start area's mild weather. A real fire: a dry pile laid at
    // the camp and lit; while it grows and burns down, every 0.5 s the felt reading (SnowRig.ReadingAt: air, wind chill with shelter,
    // the fire's heat after the wind strip) is taken at the 8 points and kept in the kW bin it is near (+-8 %). The clock is held at
    // the warmest moment; the night column adds the open-ground felt difference night - day (the fire's heat does not depend on the air).
    // Not a pass/fail table: FAIL only if a kW bin is never reached. The player stands 20 m off to the side.
    //   Unity -batchmode -projectPath . -executeMethod GE.Survival.FireScene.EditorTools.Night1Gate.RunFireFeltAndQuit -logFile Logs/firefelt.log
    public static partial class Night1Gate
    {
        public static void RunFireFeltAndQuit()
        {
            if (EditorApplication.isPlaying) { Debug.LogError("NIGHT1GATE: stop Play first"); return; }
            running = true; errors = 0; fails = 0; ended = null; results.Clear(); still = null;
            System.IO.Directory.CreateDirectory(Dir);
            Application.logMessageReceived += OnLog;
            EditorSceneManager.OpenScene(NightSceneTools.ScenePath);
            limitS = 1500; jobs.Clear(); jobs.Push(FireFelt()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step; GateRun.Begin(); EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
            EditorApplication.update += QuitWhenDone;
        }

        static IEnumerator FireFelt()
        {
            float give = Time.realtimeSinceStartup + 120f; NightScene ns = null;
            while (Time.realtimeSinceStartup < give && (!O || !O.Ready || !R || !R.Ready || (ns = R.GetComponent<NightScene>()) == null || !ns.Done || ns.Fall == null)) yield return null;
            if (ns == null || !ns.Done) { Log("STUCK scene not ready"); yield break; }
            var input = Object.FindAnyObjectByType<WalkerInput>(); if (input) input.enabled = false;
            var o = O; var rig = R; var sn = o.Snow; var ds = o.DaySettings.clock; var st = ns.settings;
            yield return Fresh(ns);
            var up = ns.Upwind; var side = Vector3.Cross(Vector3.up, up); var camp = ns.Camp;
            o.Move.Place(OnGround(camp + side * 20f), 0f); yield return Frames(10);

            // the warmest and the coldest moment of the area's air
            float warmT = 0f, best = -1f; for (float x = 0f; x < DayClock.DayS(ds); x += 10f) if (DayClock.Warmth(ds, x) > best) { best = DayClock.Warmth(ds, x); warmT = x; }
            float coldT = DayClock.CycleS(ds) - 30f; var openAt = OnGround(camp + up * 25f - side * 4f);
            o.Clock.Set(coldT); o.Clock.Paused = true; yield return Frames(20); var rn = sn.ReadingAt(openAt); string nightFace = o.Clock.Face; float nightAir = sn.AirC;
            o.Clock.Set(warmT); o.Clock.Paused = true; yield return Frames(20); var rd = sn.ReadingAt(openAt); string dayFace = o.Clock.Face; float dayAir = sn.AirC;
            float nightShift = rn.FeltC - rd.FeltC;
            Log($"FELT open ground: day {dayFace} air {dayAir:0.0} C, felt {rd.FeltC:0.0} C (wind {rd.WindMs:0.0} m/s of {rd.OpenWindMs:0.0} open, shelter {rd.Shelter:0.00}, chill {rd.ChillC:0.0}); night {nightFace} air {nightAir:0.0} C, felt {rn.FeltC:0.0} C (wind {rn.WindMs:0.0}, chill {rn.ChillC:0.0}); night column = day + {nightShift:0.0}");

            // the pile: dry sticks and branches under logs, lit at the sticks
            rig.W.Pieces.RemoveAll(p => p == ns.EmberBed || p == ns.Torch);
            var lit = new List<WoodPiece>();
            void Lay(string kind, int n, float r, float y)
            {
                float cm = 2f, len = 0.5f; foreach (var k in WoodFire.Kinds) if (k.kind == kind) { cm = k.cm; len = k.len; }
                for (int i = 0; i < n; i++)
                {
                    var d = Quaternion.Euler(0f, i * 180f / n + (y > 0.1f ? 45f : 0f), 0f) * Vector3.forward;
                    var at = OnGround(camp + Quaternion.Euler(0f, i * 360f / n, 0f) * Vector3.forward * r) + Vector3.up * y;
                    var pc = rig.W.MakeOf(kind, cm, len, 0.02f, at - d * (len * 0.5f), at + d * (len * 0.5f)); rig.W.Pieces.Add(pc); rig.PlaceAt(pc, at, d);
                    if (kind != "log") lit.Add(pc);
                }
            }
            bool small = System.Environment.GetEnvironmentVariable("FELT_SMALL") == "1";
            if (small) { Lay("stick", 5, 0.1f, 0.05f); Lay("branch", 2, 0.12f, 0.1f); } else { Lay("stick", 12, 0.15f, 0.05f); Lay("branch", 8, 0.2f, 0.1f); Lay("log", 8, 0.18f, 0.2f); }
            yield return Frames(30);
            int caught = 0; foreach (var p in lit) { rig.W.Light(p, camp, false); caught++; }
            Log($"FELT pile: {(small ? "5 sticks, 2 branches" : "12 sticks, 8 branches, 8 logs")}, dry (2 % water); {caught} small pieces lit");

            var dists = new[] { 1f, 1.5f, 2f, 3f }; var kws = new[] { 3f, 5f, 8f, 12f };
            var sum = new float[kws.Length, 2, dists.Length]; var cnt = new int[kws.Length]; var kwSum = new float[kws.Length];
            float peak = 0f, tEnd = Time.time + 1500f, next = 0f; bool wentDown = false;
            while (Time.time < tEnd)
            {
                yield return null; if (Time.time < next) continue; next = Time.time + (small ? 0.1f : 0.5f);
                float kw = ns.CampKw(); peak = Mathf.Max(peak, kw); if (peak > 4f && kw < 1.5f) { wentDown = true; break; }
                for (int b = 0; b < kws.Length; b++)
                {
                    if (Mathf.Abs(kw - kws[b]) > 0.08f * kws[b]) continue;
                    cnt[b]++; kwSum[b] += kw;
                    for (int s2 = 0; s2 < 2; s2++) for (int k = 0; k < dists.Length; k++)
                    {
                        // lee = downwind of the fire, windward = upwind of it; the distance from the fire's centre
                        var at = OnGround(camp + (s2 == 0 ? -up : up) * dists[k]);
                        sum[b, s2, k] += sn.ReadingAt(at).FeltC;
                    }
                }
            }
            Log($"FELT the fire peaked at {peak:0.0} kW; {(wentDown ? "burnt down under 1.5 kW" : "still burning at the time limit")} after {Time.time - (tEnd - 1500f):0} s");
            var t = new StringBuilder("FIRE FELT TABLE (feels like, C; centre of the fire to the chest's feet; day = the area's warmest, night = its coldest)\n");
            t.Append("  kW (samples)        | side      | day 1 m | 1.5 m | 2 m | 3 m | night 1 m | 1.5 m | 2 m | 3 m\n");
            for (int b = 0; b < kws.Length; b++)
            {
                if (cnt[b] == 0) { t.Append($"  {kws[b],4:0} kW: not reached FAIL\n"); fails++; continue; }
                for (int s2 = 0; s2 < 2; s2++)
                {
                    t.Append($"  {kws[b],4:0} kW (avg {kwSum[b] / cnt[b]:0.0}, n {cnt[b],3}) | {(s2 == 0 ? "lee     " : "windward")} |");
                    for (int k = 0; k < dists.Length; k++) t.Append($" {sum[b, s2, k] / cnt[b],5:0.0} |");
                    for (int k = 0; k < dists.Length; k++) t.Append($" {sum[b, s2, k] / cnt[b] + nightShift,5:0.0} |");
                    t.Append('\n');
                }
            }
            Log(t.ToString());
            o.Clock.Paused = false;
        }

        // COLD-ZERO-1 minimum check (Lead 12-13): Night1 from a fresh start, Play 60 s untouched, then three numbers: the felt on the
        // open ground by the camp (at the start time and at the day's warmest), the bar's rate there, the felt 1.5 m from the start fire
        public static void RunPlay60AndQuit()
        {
            if (EditorApplication.isPlaying) { Debug.LogError("NIGHT1GATE: stop Play first"); return; }
            running = true; errors = 0; fails = 0; ended = null; results.Clear(); still = null;
            System.IO.Directory.CreateDirectory(Dir);
            Application.logMessageReceived += OnLog;
            EditorSceneManager.OpenScene(NightSceneTools.ScenePath);
            limitS = 400; jobs.Clear(); jobs.Push(Play60()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step; GateRun.Begin(); EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
            EditorApplication.update += QuitWhenDone;
        }

        static IEnumerator Play60()
        {
            float give = Time.realtimeSinceStartup + 120f; NightScene ns = null;
            while (Time.realtimeSinceStartup < give && (!O || !O.Ready || !R || !R.Ready || (ns = R.GetComponent<NightScene>()) == null || !ns.Done || ns.Fall == null)) yield return null;
            if (ns == null || !ns.Done) { Log("STUCK scene not ready"); yield break; }
            var o = O; var sn = o.Snow; var cb = R.GetComponent<ColdBody>(); var ds = o.DaySettings.clock;
            var up = ns.Upwind; var side = Vector3.Cross(Vector3.up, up); var camp = ns.Camp; var open0 = OnGround(camp + up * 25f - side * 4f);
            { var r0 = sn.ReadingAt(open0); Log($"PLAY60 at the start {o.Clock.Face}: air {r0.AirC:0.0}, open ground by the camp felt {r0.FeltC:0.0} C (bar rate there {GE.Survival.Fire.Cold.ZeroRate(cb.Cold, r0.FeltC):+0.00;-0.00}/s); the player's felt {cb.FeltNow:0.0}, rate {cb.RateNow:+0.00;-0.00}/s; start fire {ns.CampKw():0.0} kW: 1 m {sn.ReadingAt(OnGround(camp + side * 1f)).FeltC:0.0} / downwind {sn.ReadingAt(OnGround(camp - up * 1f)).FeltC:0.0}, 1.5 m {sn.ReadingAt(OnGround(camp + side * 1.5f)).FeltC:0.0} / downwind {sn.ReadingAt(OnGround(camp - up * 1.5f)).FeltC:0.0} C"); }
            float tEnd = Time.time + 60f; while (Time.time < tEnd) yield return null;
            Log($"PLAY60 60 s played from the start ({o.Clock.Face}), errors so far {errors}; matches {R.Matches}, kit [{string.Join(",", ns.settings.startKit)}]; the player's felt {cb.FeltNow:0.0} C, bar rate {cb.RateNow:+0.00;-0.00}/s, warmth {cb.Warmth:0}");
            var input = Object.FindAnyObjectByType<WalkerInput>(); if (input) input.enabled = false;
            float fireR = sn.ReadingAt(OnGround(camp + side * 1.5f)).FeltC, fireL = sn.ReadingAt(OnGround(camp - up * 1.5f)).FeltC;
            Log($"PLAY60 felt from the start fire ({ns.CampKw():0.0} kW): 1 m beside {sn.ReadingAt(OnGround(camp + side * 1f)).FeltC:0.0} / downwind {sn.ReadingAt(OnGround(camp - up * 1f)).FeltC:0.0}; 1.5 m beside {fireR:0.0} / downwind {fireL:0.0} C");
            var openAt = OnGround(camp + up * 25f - side * 4f); o.Move.Place(openAt, 0f); yield return Frames(30);
            var r = sn.ReadingAt(openAt);
            Log($"PLAY60 open ground by the camp at {o.Clock.Face}: air {r.AirC:0.0}, felt {cb.FeltNow:0.0} C (reading {r.FeltC:0.0}, wind {r.WindMs:0.0} of {r.OpenWindMs:0.0}, shelter {r.Shelter:0.00}), bar rate {cb.RateNow:+0.00;-0.00}/s");
            float warmT = 0f, best = -1f; for (float x = 0f; x < DayClock.DayS(ds); x += 10f) if (DayClock.Warmth(ds, x) > best) { best = DayClock.Warmth(ds, x); warmT = x; }
            o.Clock.Set(warmT); yield return Frames(30); r = sn.ReadingAt(openAt);
            Log($"PLAY60 open ground by the camp at the day's warmest {o.Clock.Face}: air {r.AirC:0.0}, felt {cb.FeltNow:0.0} C (reading {r.FeltC:0.0}), bar rate {cb.RateNow:+0.00;-0.00}/s; fully open wind {r.OpenWindMs:0.0} m/s would read {Felt.WindChill(r.AirC, r.OpenWindMs):0.0}");
            Log($"PLAY60 errors {errors}");
        }
    }
}
