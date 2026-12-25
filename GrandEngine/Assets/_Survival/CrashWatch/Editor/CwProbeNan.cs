using System.Collections;
using System.Collections.Generic;
using GE.Survival.FireScene;
using GE.Survival.Snow;
using UnityEngine;

namespace GE.Survival.CrashWatch.EditorTools
{
    // ONE-WORLD-1 (Lead 12-25): where the NaN warmth of the director's play is born. -cw32 -cwSeed N [-cwKeepBank].
    // The suspect: Snow/SnowRig.cs Rays(), "Mathf.Sqrt(1f - hit / f.rayReach)": a wall met at the very end of a shelter ray, a hair past
    // the reach, makes the number under the root negative; the root is NaN; Max, Clamp01, the wind, the chill and the felt number all
    // pass it on; the warmth takes it and never comes back. This probe only MEASURES: it shoots the game's own shelter rays at the
    // game's own walls (the hulls' walls, the rock bank if kept, the scene's wall) from a ray's length away, and counts.
    // Nothing in the game is changed by it.
    public static partial class CwProbe
    {
        static bool Cw32 => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cw32") >= 0;
        static IEnumerator Run32()
        {
            CrashWatchRig.PlayOn = true; CrashWatchRig.DayStartHour = 12f;
            yield return Up6(); var r = CrashWatchRig.I;
            if (T == null || r == null || !r.CrashLaid) { Say("the crash world did not come up"); Done(2); yield break; }
            { float t = Time.time; while (Time.time - t < 6f) yield return null; }
            var sn = O.Snow; var f = sn.Settings.felt; float reach = f.rayReach; var g = O.Valley.Ground;
            var cols = new List<Collider>(); foreach (var c in sn.ExtraWalls) if (c && c.enabled) cols.Add(c); if (sn.WallCollider) cols.Add(sn.WallCollider);
            Say($"=== ONE-WORLD-1 the NaN's source, seed {T.Seed}: the shelter rays against the game's walls. Measured only ===");
            Say($"  the shelter rule: {f.rays} rays, spread {f.raySpreadDeg} deg, reach {reach} m; body rays at {f.bodyRayLowM} and {f.bodyRayHighM} m; walls the rays meet: {cols.Count} ({sn.ExtraWalls.Count} extra walls, the scene's wall {(sn.WallCollider ? "there" : "none")}); the rock bank {(CrashWatchRig.ProbeKeepBank ? "KEPT (FORCED, as in his play)" : "taken out")}");
            // the chain, pure: a NaN shelter gives a NaN felt number
            var chain = Felt.At(f, -10f, 6f, g.SurfaceHeight(r.SpawnAt.x, r.SpawnAt.z), float.NaN, 0f);
            Say($"  the chain, by the game's own rule: shelter NaN, air -10, wind 6 -> wind {chain.WindMs}, chill {chain.ChillC}, felt {chain.FeltC}");

            // A: one ray at one wall from a ray's length away
            var rnd = new System.Random(1); int shots = 0, over = 0, neg = 0, nan = 0; float worst = 0f; string first = "";
            var byKind = new Dictionary<string, int[]>(); var edge = new List<(Vector3 o, Vector3 dir, Collider c)>();
            float[] scales = { 1f, 1f - 1e-7f, 1f - 2e-7f, 1f - 5e-7f, 1f - 1e-6f, 1f - 2e-6f, 1f - 5e-6f };
            int ci = 0;
            foreach (var c in cols)
            {
                var b = c.bounds; string kind = c.GetType().Name; if (!byKind.TryGetValue(kind, out var cnt)) byKind[kind] = cnt = new int[3];
                for (int k = 0; k < 1500; k++)
                {
                    float yaw = (float)rnd.NextDouble() * 360f; var dir = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
                    var p = new Vector3(Mathf.Lerp(b.min.x, b.max.x, (float)rnd.NextDouble()), Mathf.Lerp(b.min.y, b.max.y, (float)rnd.NextDouble()), Mathf.Lerp(b.min.z, b.max.z, (float)rnd.NextDouble()));
                    if (!c.Raycast(new Ray(p - dir * 60f, dir), out var h0, 120f)) continue;
                    foreach (var sc in scales)
                    {
                        var o = h0.point - dir * (reach * sc);
                        if (!c.Raycast(new Ray(o, dir), out var h, reach)) continue;
                        shots++; cnt[0]++; float v = 1f - h.distance / reach;
                        if (h.distance > reach) { over++; cnt[1]++; }
                        if (v < 0f) { neg++; cnt[2]++; if (v < worst) worst = v; if (first == "") first = $"{c.name} ({kind}) under {HierPath(c.transform)}: hit at {h.distance:R} m with the reach {reach:R} m; 1 - hit / reach = {v:R}; its root = {Mathf.Sqrt(v)}"; if (edge.Count < 400) edge.Add((o, dir, c)); }
                        if (float.IsNaN(Mathf.Sqrt(v))) nan++;
                    }
                }
                if (++ci % 8 == 0) yield return null;
            }
            Say($"  A, one ray at one wall, started a ray's length (x 1 to 0.999995) before the wall: {shots} hits; the hit lies PAST the reach {over} times; the number under the root is negative {neg} times (the lowest {worst:R}); the root is NaN {nan} times");
            foreach (var kv in byKind) Say($"    {kv.Key}: {kv.Value[0]} hits, past the reach {kv.Value[1]}, negative under the root {kv.Value[2]}");
            if (first != "") Say($"    the first: {first}");

            // B: the game's own rule at those places (the body's rays; the wind set so that the middle ray is that ray)
            int ruleN = 0, ruleNan = 0; string firstB = "";
            foreach (var (o, dir, c) in edge)
            {
                var at = o - Vector3.up * f.bodyRayHighM; var toward = new Vector2(-dir.x, -dir.z);
                float sh = SnowRig.Rays(f, g, at, toward, f.bodyRayLowM, f.bodyRayHighM, sn.WallCollider, sn.ExtraWalls, sn.ExtraShare); ruleN++;
                if (float.IsNaN(sh)) { ruleNan++; if (firstB == "") { var rd = Felt.At(f, sn.AirC, sn.Weather.WindMs, at.y, sh, 0f, sn.ColdFloorY); firstB = $"feet at ({at.x:0.00}, {at.y:0.00}, {at.z:0.00}), {new Vector2(at.x - r.SpawnAt.x, at.z - r.SpawnAt.z).magnitude:0.0} m from the wake spot, the wind toward ({toward.x:0.00}, {toward.y:0.00}), the wall {c.name}: shelter {sh}, felt {rd.FeltC}"; } }
            }
            Say($"  B, the game's own shelter rule (SnowRig.Rays, the body's rays) at the places of A: {ruleN} asked, NaN {ruleNan} times" + (firstB != "" ? $"; the first: {firstB}" : ""));

            // C: plain places, as he walks: every 0.25 m within 30 m of the wake spot, 36 winds
            int plainN = 0, plainNan = 0; string firstC = ""; var sp = r.SpawnAt; int row = 0;
            for (float z = -30f; z <= 30f; z += 0.25f)
            {
                for (float x = -30f; x <= 30f; x += 0.25f)
                {
                    var at = new Vector3(sp.x + x, 0f, sp.z + z); if (!g.Contains(at.x, at.z)) continue; at.y = g.SurfaceHeight(at.x, at.z);
                    for (int w = 0; w < 36; w += 3)
                    {
                        float a = (w * 10f + (row % 3) * 10f) * Mathf.Deg2Rad; var toward = new Vector2(Mathf.Sin(a), Mathf.Cos(a));
                        float sh = SnowRig.Rays(f, g, at, toward, f.bodyRayLowM, f.bodyRayHighM, sn.WallCollider, sn.ExtraWalls, sn.ExtraShare); plainN++;
                        if (float.IsNaN(sh)) { plainNan++; if (firstC == "") firstC = $"feet at ({at.x:0.00}, {at.y:0.00}, {at.z:0.00}), the wind toward {w * 10 + (row % 3) * 10} deg"; }
                    }
                }
                row++; if (row % 4 == 0) yield return null;
            }
            Say($"  C, plain places (every 0.25 m within 30 m of the wake spot, 12 winds each, feet on the snow): {plainN} asked, NaN {plainNan} times" + (firstC != "" ? $"; the first: {firstC}" : ""));
            Say($"RESULT cw32 seed {T.Seed}: " + (neg > 0 || ruleNan > 0 || plainNan > 0 ? $"the source is SHOWN: Snow/SnowRig.cs Rays(), the root of a negative number ({neg} single rays, {ruleNan} asks of the rule, {plainNan} plain places)" : "NOT shown: no ray gave a negative number under the root; the source is still not known"));
            Done(0);
        }
        static string HierPath(Transform t) { string s = t.name; int n = 0; while (t.parent && n++ < 3) { t = t.parent; s = t.name + "/" + s; } return s; }
    }
}
