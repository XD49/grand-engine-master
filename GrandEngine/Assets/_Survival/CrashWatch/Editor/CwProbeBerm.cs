using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.FireScene;
using GE.Survival.Snow;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.CrashWatch.EditorTools
{
    // The director 12-29: "the berm have two mesh overlapping each other.. and I walked right past one". Every snow surface drawn round the hull fire that is not the ground itself:
    // how high it stands over the ground, what is solid under it, and where two of them are drawn through each other.  -cwBerm -cwSeed N [-cwRebuild]
    public static partial class CwProbe
    {
        static bool CwBerm => HasArg("-cwBerm");
        // a bank or drift drawn as a mesh of its own (never the ground)
        static bool BermLike(string n) => n.StartsWith("BERM_") || n.StartsWith("PLUG_snow") || n.ToLowerInvariant().Contains("bank") || n.ToLowerInvariant().Contains("drift") || n.ToLowerInvariant().Contains("berm");
        static IEnumerator RunBerm()
        {
            outDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/world/crash-rebuild/berm/")); Directory.CreateDirectory(outDir); bool reb = HasArg("-cwRebuild"); pre = $"s{seed}_{(reb ? "rebuild" : "today")}_"; laneFile = outDir + pre + "facts.txt"; File.WriteAllText(laneFile, ""); laneBad = 0;
            /* not PlayOn: with the gates' rifle in his hands the first start waits behind the black for ever and his keys stay dead */ yield return Up6(); var r = CrashWatchRig.I; if (T == null || !r || !r.CrashLaid) { LSay("the crash world did not come up"); Done(2); yield break; }
            var cb = Object.FindAnyObjectByType<ColdBody>(); IEnumerator Wait(float s) { float t = Time.time; while (Time.time - t < s) { if (cb) { cb.Warmth = 100f; cb.Health = 100f; } yield return null; } }
            { float t = Time.time; while (!r.HullNightLaid && Time.time - t < 60f) yield return null; } yield return Wait(12f); Physics.SyncTransforms();
            var fire = r.HullFireAt; const float c = 0.1f, reach = 20f; int n = Mathf.RoundToInt(2f * reach / c) + 1; float x0 = fire.x - reach, z0 = fire.z - reach;
            LSay($"=== BERM reading, seed {T.Seed}, {(r.Lay != null ? "the REBUILD" : "TODAY's crash")}; within {reach:0} m of the hull fire ({fire.x:0.0}, {fire.z:0.0}); grid {c * 100f:0} cm");
            var ground = new float[n * n]; for (int k = 0; k < n * n; k++) { float x = x0 + (k % n) * c, z = z0 + (k / n) * c; ground[k] = r.GroundY(x, z); }
            var tops = new List<(string name, float[] top)>(); int all = 0;
            foreach (var mr in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None))
            {
                if (!mr.enabled || !BermLike(mr.name)) continue; all++; var mf = mr.GetComponent<MeshFilter>(); if (!mf || !mf.sharedMesh) continue; var b = mr.bounds; if (b.max.x < x0 || b.min.x > x0 + 2f * reach || b.max.z < z0 || b.min.z > z0 + 2f * reach) continue;
                var v = mf.sharedMesh.vertices; for (int i = 0; i < v.Length; i++) v[i] = mr.transform.TransformPoint(v[i]); var tr = mf.sharedMesh.triangles; var top = new float[n * n]; for (int k = 0; k < top.Length; k++) top[k] = -1e9f;
                for (int i = 0; i < tr.Length; i += 3)
                {
                    Vector3 p = v[tr[i]], q = v[tr[i + 1]], s = v[tr[i + 2]]; float den = (q.z - s.z) * (p.x - s.x) + (s.x - q.x) * (p.z - s.z); if (Mathf.Abs(den) < 1e-7f) continue;
                    int i0 = Mathf.Max(0, Mathf.CeilToInt((Mathf.Min(p.x, Mathf.Min(q.x, s.x)) - x0) / c)), i1 = Mathf.Min(n - 1, Mathf.FloorToInt((Mathf.Max(p.x, Mathf.Max(q.x, s.x)) - x0) / c)), j0 = Mathf.Max(0, Mathf.CeilToInt((Mathf.Min(p.z, Mathf.Min(q.z, s.z)) - z0) / c)), j1 = Mathf.Min(n - 1, Mathf.FloorToInt((Mathf.Max(p.z, Mathf.Max(q.z, s.z)) - z0) / c));
                    for (int j = j0; j <= j1; j++) for (int ii = i0; ii <= i1; ii++) { float x = x0 + ii * c, z = z0 + j * c, a = ((q.z - s.z) * (x - s.x) + (s.x - q.x) * (z - s.z)) / den, bb = ((s.z - p.z) * (x - s.x) + (p.x - s.x) * (z - s.z)) / den, cc = 1f - a - bb; if (a < -1e-4f || bb < -1e-4f || cc < -1e-4f) continue; top[j * n + ii] = Mathf.Max(top[j * n + ii], a * p.y + bb * q.y + cc * s.y); }
                }
                tops.Add((mr.name, top));
            }
            // what holds him: the highest solid under the open sky a body stands on (the ground's own collider, a bank's solid shape, a gap cell's box)
            var solid = new float[n * n]; var solidBy = new string[n * n]; var need = new bool[n * n]; foreach (var (_, top) in tops) for (int k = 0; k < n * n; k++) if (top[k] > ground[k] + 0.05f) need[k] = true;
            for (int k = 0; k < n * n; k++) { if (!need[k]) continue; float x = x0 + (k % n) * c, z = z0 + (k / n) * c; solid[k] = -1e9f; foreach (var h in Physics.RaycastAll(new Vector3(x, ground[k] + 6f, z), Vector3.down, 9f, ~0, QueryTriggerInteraction.Ignore)) { var hn = h.collider.name; if (h.collider.attachedRigidbody || h.collider is CharacterController || hn.StartsWith("HULL_") || hn.StartsWith("DEB_")) continue; if (h.point.y > solid[k]) { solid[k] = h.point.y; solidBy[k] = hn; } } }
            LSay($"snow meshes that are not the ground: {all} in the world, {tops.Count} within reach");
            foreach (var (name, top) in tops.OrderBy(q => q.name))
            {
                int area = 0, thru = 0; float hi = 0f, deep = 0f, near = 99f; int at = 0, atT = 0; float ix = 1e9f, ax = -1e9f, iz = 1e9f, az = -1e9f; var by = new Dictionary<string, int>();
                for (int k = 0; k < n * n; k++) { float up = top[k] - ground[k]; if (up < 0.05f) continue; area++; float x = x0 + (k % n) * c, z = z0 + (k / n) * c; ix = Mathf.Min(ix, x); ax = Mathf.Max(ax, x); iz = Mathf.Min(iz, z); az = Mathf.Max(az, z); near = Mathf.Min(near, new Vector2(x - fire.x, z - fire.z).magnitude); if (up > hi) { hi = up; at = k; } float gap = top[k] - solid[k]; if (gap > 0.3f) { thru++; if (gap > deep) { deep = gap; atT = k; } } string sb = solidBy[k] ?? "nothing"; by[sb] = by.TryGetValue(sb, out var bn) ? bn + 1 : 1; }
                if (area == 0) { LSay($"  {name}: all of it under the ground here"); continue; }
                LSay($"  {name}: shows over {area * c * c:0.0} m2, {ax - ix:0.0} by {az - iz:0.0} m, at most {hi:0.00} m over the drawn ground at ({x0 + (at % n) * c:0.0}, {z0 + (at / n) * c:0.0}), nearest {near:0.0} m from the fire; WALK-THROUGH (over 0.3 m of it above what holds him): {thru * c * c:0.0} m2, at most {deep:0.00} m deep at ({x0 + (atT % n) * c:0.0}, {z0 + (atT / n) * c:0.0}); under it is solid: {string.Join(", ", by.OrderByDescending(q => q.Value).Take(5).Select(q => $"{q.Key} {q.Value * 100 / area}%"))}");
            }
            for (int a = 0; a < tops.Count; a++) for (int b = a + 1; b < tops.Count; b++) { int o = 0, cr = 0; int am = 0, bm = 0; for (int k = 0; k < n * n; k++) { bool A = tops[a].top[k] > ground[k] + 0.05f, B = tops[b].top[k] > ground[k] + 0.05f; if (!A || !B) continue; o++; if (tops[a].top[k] > tops[b].top[k]) am++; else bm++; } cr = Mathf.Min(am, bm); if (o * c * c > 0.1f) LSay($"  OVERLAP {tops[a].name} with {tops[b].name}: {o * c * c:0.0} m2; the first on top over {am * c * c:0.0}, the second over {bm * c * c:0.0} m2{(cr > 0 ? " (drawn THROUGH each other)" : "")}"); }
            // the ground's own banks: how high the land stands over the land a little way out, round the wake hull
            if (r.Lay != null) foreach (var (A, B, half) in r.Lay.Banks) { var m = (A + B) * 0.5f; float d = Vector2.Distance(m, new Vector2(fire.x, fire.z)); if (d > 25f) continue; var dir = (B - A).normalized; var sd = new Vector2(dir.y, -dir.x); float top = T.Gen.Height(m.x, m.y), foot = 0.5f * (T.Gen.Height((m + sd * half).x, (m + sd * half).y) + T.Gen.Height((m - sd * half).x, (m - sd * half).y)); LSay($"  GROUND bank {d:0.0} m from the fire: {Vector2.Distance(A, B) + 2f * half:0.0} m long, {2f * half:0.0} m wide, {top - foot:0.00} m over its feet; solid (it is the land)"); }
            if (r.Lay != null) { BermGaps(r); yield return BermWalk(r, cb); }
            if (!HasArg("-cwNoStills")) { O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 12f)); O.Snow.SetWeatherNow(WeatherKind.Clear); yield return Wait(6f); O.Snow.SetWeatherNow(WeatherKind.Clear); yield return null; var tgt = fire + Vector3.up * 0.8f; for (int i = 0; i < 4; i++) { var d = Quaternion.Euler(0f, 45f + 90f * i, 0f) * Vector3.forward * 11f; var p = fire + d; p.y = Mathf.Max(r.GroundY(p.x, p.z), T.Gen.Height(p.x, p.z)) + 1.9f; Shot($"{i + 1}_day", p, tgt, $"11 m from the hull fire, bearing {45 + 90 * i}"); yield return null; } }
            Done(0);
        }
        // what stands on both sides of each narrow gap by the hull (the old rule filled these with a drawn drift)
        static void BermGaps(CrashWatchRig r)
        {
            int snowBox = 0; foreach (var bc in Object.FindObjectsByType<BoxCollider>(FindObjectsSortMode.None)) if (bc.name.StartsWith("PLUG_")) snowBox++;
            var open = r.GapsOpenNow(out int guarded); LSay($"  GAPS under 1.0 m within 15 m of his place, open now: {open.Count} cells of 0.25 m ({guarded} more beside his place, the fire or the pile, open by rule); boxes closing others: {snowBox}");
            var left = new List<Vector3>(open); while (left.Count > 0)
            {
                var run = new List<Vector3> { left[0] }; left.RemoveAt(0); for (int k = 0; k < run.Count; k++) for (int j = left.Count - 1; j >= 0; j--) if (Flat(left[j] - run[k]).sqrMagnitude <= 0.4f * 0.4f) { run.Add(left[j]); left.RemoveAt(j); }
                var nm = new SortedSet<string>(); int steel = 0; foreach (var g in run) { if (r.UnderSteel(g.x, g.y, g.z)) steel++; foreach (var c in Physics.OverlapSphere(g + Vector3.up * 0.9f, 0.75f, ~0, QueryTriggerInteraction.Ignore)) if (!c.name.StartsWith("Chunk")) nm.Add(c.name); }
                var mid = run[run.Count / 2]; LSay($"    {run.Count} cells round ({mid.x:0.0}, {mid.z:0.0}), {Flat(mid - r.HullFireAt).magnitude:0.0} m from the fire, {steel} of them under steel, between: {string.Join(", ", nm)}");
            }
        }
        // THE WALK TEST: over every berm the crash cut, from foot to foot, every 3 m along it, W held; his feet against the firm snow (the drawn surface less the loose snow he wades in anywhere). And the whole berm on a 10 cm grid: is it solid there.
        static IEnumerator BermWalk(CrashWatchRig r, ColdBody cb)
        {
            var pl = T.Player; if (!pl) { LSay("NO player: no walk"); yield break; } O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 12f)); O.Snow.SetWeatherNow(WeatherKind.Clear); yield return Seconds(1f);
            int walks = 0, through = 0, held = 0, noRoom = 0, blocked = 0; long pts = 0, ghost = 0; float worst = 0f, worstFeet = 0f, loose = 0f; int no = 0; In5.Begin();
            foreach (var (A, B, reach) in r.Lay.Banks)
            {
                no++; var dir = (B - A).normalized; var sd = new Vector2(dir.y, -dir.x); float len = Vector2.Distance(A, B); int w0 = walks, th0 = through, h0b = held, bl0 = blocked; long p0c = pts, g0 = ghost; float deepest = 0f; string bad = "";
                // stand by it first: the ground's chunks are only there near him
                { var m = (A + B) * 0.5f; pl.Teleport(new Vector3(m.x, r.GroundY(m.x, m.y) + 1f, m.y), 0f); yield return Seconds(1.5f); if (!pl || CrashWatchRig.I != r) { LSay("  the world started over: the rest is not walked"); In5.End(); yield break; } }
                Physics.SyncTransforms();
                for (float s = -reach; s <= len + reach; s += 0.1f) for (float q = -reach; q <= reach; q += 0.1f)
                {
                    var p = A + dir * s + sd * q; float y = T.Ground.FirmHeight(p.x, p.y); loose = Mathf.Max(loose, T.Ground.DrawnHeight(p.x, p.y) - y); bool hit = false; float hy = -1e9f;
                    foreach (var h in Physics.RaycastAll(new Vector3(p.x, y + 3f, p.y), Vector3.down, 6f, ~0, QueryTriggerInteraction.Ignore)) if (h.collider.name.StartsWith("Chunk")) { hit = true; hy = Mathf.Max(hy, h.point.y); }
                    pts++; float gap = hit ? y - hy : 9f; if (gap > 0.15f) { ghost++; if (gap > worst) worst = gap; }
                }
                yield return null;
                for (float s = Mathf.Min(1.5f, len * 0.5f); s <= len; s += 3f) foreach (float way in new[] { 1f, -1f })
                {
                    var c = A + dir * s; var a = c - sd * way * (reach + 1f); var b = c + sd * way * (reach + 1f); float ay = r.StandY(a.x, a.y); if (!r.BodyFree(a.x, ay, a.y, 1.8f, CrashWatchRig.BodyR, out _)) { noRoom++; continue; }
                    if (cb) { cb.Warmth = 100f; cb.Health = 100f; } var fw = new Vector3((b - a).x, 0f, (b - a).y).normalized; float yw = Mathf.Atan2(fw.x, fw.z) * Mathf.Rad2Deg; pl.Teleport(new Vector3(a.x, ay + 0.1f, a.y), yw); T.Camera.Yaw = yw; yield return Seconds(0.8f); walks++;
                    var from = pl.transform.position; float need = 2f * (reach + 1f), went = 0f, t = Time.time, lastT = Time.time, lastWent = 0f; bool stuck = false, sunk = false; In5.Hold(Key.W, true);
                    while (Time.time - t < 25f && went < need && pl && CrashWatchRig.I == r)
                    {
                        T.Camera.Yaw = yw; In5.Tick(); yield return null; if (!pl) break; var at = pl.transform.position; went = Vector3.Dot(Flat(at - from), fw); float under = T.Ground.FirmHeight(at.x, at.z) - at.y; if (under > deepest) deepest = under; if (under > 0.2f) sunk = true;
                        if (Time.time - lastT > 2f) { if (went - lastWent < 0.15f) { stuck = true; break; } lastT = Time.time; lastWent = went; }
                    }
                    In5.Hold(Key.W, false); In5.Tick(); yield return Seconds(0.2f); if (!pl || CrashWatchRig.I != r) { LSay("  the world started over: the rest is not walked"); In5.End(); yield break; }
                    if (sunk) { through++; bad += $" SUNK at {s:0} m;"; }
                    if (stuck)
                    {   // stopped by something: is he held, or does he walk back out
                        var p1 = pl.transform.position; string by = ""; foreach (var o in Physics.OverlapSphere(p1 + Vector3.up * 0.9f + fw * 0.4f, 0.7f, ~0, QueryTriggerInteraction.Ignore)) if (!o.transform.IsChildOf(pl.transform) && !(o is CharacterController)) by += " " + o.name; In5.Hold(Key.S, true); t = Time.time; while (Time.time - t < 3f && pl) { T.Camera.Yaw = yw; In5.Tick(); yield return null; } In5.Hold(Key.S, false); In5.Tick(); yield return Seconds(0.2f);
                        float back = pl ? Flat(pl.transform.position - p1).magnitude : 9f; if (back < 0.5f) { held++; bad += $" HELD at {s:0} m by{by};"; } else { blocked++; bad += $" stopped at {s:0} m, {went:0.0} m in, by{by}, walks back;"; }
                    }
                }
                LSay($"  WALK berm {no} ({(A.x + B.x) * 0.5f:0.0}, {(A.y + B.y) * 0.5f:0.0}), {len + 2f * reach:0.0} by {2f * reach:0.0} m: {walks - w0} walks across, sank in {through - th0}, held {held - h0b}, stopped and walked back {blocked - bl0}; his feet at most {deepest * 100f:0} cm under the firm snow; grid: {ghost - g0} of {pts - p0c} points with no solid at the firm snow{(bad.Length > 0 ? ";" + bad : "")}"); worstFeet = Mathf.Max(worstFeet, deepest);
            }
            int own = 0, rocks = 0; var ownN = new SortedDictionary<string, int>(); foreach (var mf in Object.FindObjectsByType<MeshFilter>(FindObjectsSortMode.None)) if (BermLike(mf.name) && r.CrashRoot && mf.transform.IsChildOf(r.CrashRoot)) { if (mf.name.StartsWith("CoverRock")) { rocks++; continue; } own++; ownN[mf.name] = ownN.TryGetValue(mf.name, out int q0) ? q0 + 1 : 1; } int onHull = 0; foreach (var pc in r.Pieces) foreach (var mf in pc.Root.GetComponentsInChildren<MeshFilter>(true)) if (BermLike(mf.name)) onHull++;
            LSay($"{(ghost == 0 && through == 0 && held == 0 && own == 0 && onHull == 0 && walks > 0 ? "PASS" : "FAIL")} the berms: {no} berms, {walks} walks over them ({noRoom} not walked, no room to stand), pass-throughs {through}, held {held}, stopped {blocked}; {pts} grid points, {ghost} with no solid at the firm snow (worst {worst:0.00} m); his feet at most {worstFeet * 100f:0} cm under the firm snow; the loose snow drawn over it, which he wades in everywhere, is at most {loose * 100f:0} cm deep here; berm meshes on the {r.Pieces.Count} hull models {onHull}, in the whole crash {own}{(own > 0 ? ": " + string.Join(", ", ownN.Select(q => q.Value + " " + q.Key)) : "")}; NOT judged here: {rocks} snow meshes at the feet of the cover rocks (the Lead's open question)");
            // the narrow gaps the rebuild leaves open: W into each, then S back out
            var gaps = r.GapsOpenNow(out _); int gw = 0, gh = 0; string gs = ""; var done = new List<Vector3>();
            foreach (var g in gaps)
            {
                bool near = false; foreach (var d in done) if (Flat(d - g).sqrMagnitude < 0.8f * 0.8f) near = true; if (near) continue; done.Add(g);
                foreach (float turn in new[] { 0f, 45f, 90f, 135f, 180f, 225f, 270f, 315f })
                {
                    var from = g + Quaternion.Euler(0f, turn, 0f) * Vector3.forward * 1.8f; from.y = r.StandY(from.x, from.z); if (Mathf.Abs(from.y - g.y) > 0.8f || !r.BodyFree(from.x, from.y, from.z, 1.8f, CrashWatchRig.BodyR, out _)) continue; if (cb) { cb.Warmth = 100f; cb.Health = 100f; }
                    float yw = turn + 180f; pl.Teleport(from + Vector3.up * 0.1f, yw); T.Camera.Yaw = yw; yield return Seconds(0.6f); if (!pl) yield break; gw++; In5.Hold(Key.W, true); float t = Time.time; while (Time.time - t < 4f && pl) { T.Camera.Yaw = yw; In5.Tick(); yield return null; } In5.Hold(Key.W, false); In5.Tick(); yield return Seconds(0.2f); if (!pl) yield break;
                    var p1 = pl.transform.position; In5.Hold(Key.S, true); t = Time.time; while (Time.time - t < 3f && pl) { T.Camera.Yaw = yw; In5.Tick(); yield return null; } In5.Hold(Key.S, false); In5.Tick(); yield return Seconds(0.2f); if (!pl) yield break;
                    if (Flat(pl.transform.position - p1).magnitude < 0.5f) { gh++; gs += $" ({p1.x:0.0}, {p1.z:0.0}) going {yw % 360f:0};"; }
                }
            }
            In5.End(); LSay($"{(gh == 0 ? "PASS" : "FAIL")} the open gaps: {gaps.Count} cells in {done.Count} places, {gw} walks in with W and out with S, held {gh}{gs}");
        }
    }
}
