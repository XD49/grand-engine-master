using System.Collections;
using System.Collections.Generic;
using GE.Survival.Camp;
using GE.Survival.Core;
using GE.Survival.FireScene;
using GE.Survival.Terrain;
using UnityEngine;

namespace GE.Survival.CrashWatch.EditorTools
{
    // CRASH-TRUNKS-1: -cwLane -cwTrunks -cwSeed N -cw12k -cwNoStills: walks to every felled trunk of the lane and reads it against the snow as it is there: does it lie on it, and does a stump stand through it
    public static partial class CwProbe
    {
        static IEnumerator Trunks(CrashWatchRig r, CrashLayout L, CrashLane lane, System.Func<float, IEnumerator> wait)
        {
            float wk = SizeLook.Wood; int through = 0, treeThrough = 0, fallen = 0, high = 0, n = 0, dug = 0; float worst = 0f, sum = 0f; var fo = T.Gen.Valley.Forest; var axe = Object.FindAnyObjectByType<WoodAxe>(); var pl = T.Player;
            LSay($"--- the felled trunks one by one: {lane.Lying.Count} laid, {lane.Skipped} left out, {lane.Stubs.Count} broken stumps, float_m {lane.R.FloatM}, snow born {T.Gen.BornSnowM:0.00} m");
            foreach (var d in lane.Lying)
            {
                var m = (d.A + d.B) * 0.5f; var flat = d.B - d.A; flat.y = 0f; var by = m + Vector3.Cross(Vector3.up, flat.normalized) * 3f; by.y = r.GroundY(by.x, by.z) + 0.5f; pl.Teleport(by, pl.Yaw); yield return wait(1.2f);
                float len = flat.magnitude, gap = -9f, least = 9f, at = 0f, air = 0f; int k = Mathf.Max(4, Mathf.CeilToInt(len / 0.5f)); bool all = true;
                for (int i = 0; i <= k; i++) { float u = i / (float)k; var p = Vector3.Lerp(d.A, d.B, u); if (!T.Ground.Contains(p.x, p.z)) { all = false; continue; } float g = p.y - Mathf.Lerp(d.ButtCm, d.TopCm, u) * 0.005f * wk - T.Ground.SurfaceHeight(p.x, p.z); if (g > gap) { gap = g; at = u; } least = Mathf.Min(least, g); if (g > 0.05f) air += 1f / (k + 1); }
                n++; sum += gap; worst = Mathf.Max(worst, gap); if (gap > 0.25f) high++; if (least > 0.02f) dug++;
                int st = 0; string own = ""; foreach (var s in lane.Stubs) { float seg = CrashLane.Seg(s.At, V2(d.A), V2(d.B)); if (seg < s.ButtM * wk + d.ButtCm * 0.005f * wk) { st++; own += $" stump {Vector2.Distance(s.At, V2(d.A)):0.0} m from its foot, {s.HighM:0.00} m high;"; } } if (st > 0) through++;
                int tt = 0; foreach (var t in axe.Trees) if (t != null && t.Go && CrashLane.Seg(V2(t.At), V2(d.A), V2(d.B)) < (t.ButtCm + d.ButtCm) * 0.005f * wk) tt++; if (tt > 0) treeThrough++;
                int fl = 0; foreach (var t in fo.Near(m.x, m.z, len * 0.5f + 15f)) if (t.Kind == ForestTreeKind.Fallen) { var a = t.Pos; var b = DeadForestView.Tip(t); Vector2 a2 = V2(d.A), b2 = V2(d.B); float X(Vector2 p, Vector2 q, Vector2 w) => (q.x - p.x) * (w.y - p.y) - (q.y - p.y) * (w.x - p.x); if (X(a, b, a2) * X(a, b, b2) < 0f && X(a2, b2, a) * X(a2, b2, b) < 0f) fl++; } if (fl > 0) fallen++;
                if (gap > 0.25f || least > 0.02f || st + tt + fl > 0) LSay($"    trunk {n}, {Vector2.Distance(V2(m), L.Stand):0} m from him, {len:0.0} m long, {d.ButtCm:0} cm: its underside {gap:0.00} m over the snow at most ({at * 100f:0} % along), {least:0.00} m at least; {air * 100f:0} % of it in the air{(all ? "" : " (not all of it read)")}; {own}{(tt > 0 ? $" {tt} standing trees or stumps through it;" : "")}{(fl > 0 ? $" crosses {fl} fallen trees of the forest" : "")}");
            }
            LSay($"TRUNKS seed {T.Seed}: {n} read; {high} hang more than 0.25 m somewhere, the worst {worst:0.00} m, mean {sum / Mathf.Max(1, n):0.00}; {dug} touch the snow nowhere");
            LGate(through == 0, $"felled trunks with a broken stump of the lane through them: {through}"); LGate(treeThrough == 0, $"felled trunks with a standing tree or stump through them: {treeThrough}"); LGate(fallen == 0, $"felled trunks across a fallen tree of the forest: {fallen}"); LGate(dug == 0 && worst <= 0.45f, $"every trunk rests on the snow and none hangs higher than 0.45 m: {dug} touch nowhere, the worst {worst:0.00} m");
        }
    }
}
