using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.Loop.EditorTools;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.CrashWatch.EditorTools
{
    // office plate-2 (Lead 12-25): the print plate at two places, seed 1: walk there and back, still; push 115 s, back, still.
    // Three heights per snow-prints sheet near the place: (a) over the ground collider straight down, (b) over the DRAWN snow
    // beside it (the ground chunks' drawn points not hidden under the sheet), square to the slope fitted through them, (c) the bounding box.
    public static partial class CwProbe
    {
        static bool Cw57 => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cw57plate") >= 0;
        static string Tag57 => System.Environment.GetCommandLineArgs().SkipWhile(a => a != "-cw57tag").Skip(1).FirstOrDefault() ?? "build";

        static IEnumerator Run57()
        {
            yield return Up6(); yield return Settle55(240f);   // as Run55: the director's start, the world settled before any key
            { float tw = Time.time; while ((CrashWatchSleepers.Made.Count == 0 || !CrashWatchRig.I.AxeLaid) && Time.time - tw < 120f) yield return null; }
            var r = CrashWatchRig.I; if (r == null || T == null) { Say("the world did not come up"); Done(2); yield break; }
            var dir = System.IO.Path.GetFullPath(System.IO.Path.Combine(Application.dataPath, $"../../reports/office/plate-2/stills-{Tag57}/")); System.IO.Directory.CreateDirectory(dir); System.IO.File.WriteAllText(dir + "stills.txt", "");
            Say($"=== OFFICE-PLATE-2 seed {T.Seed}, {Tag57}: the print plate at the foot of the face and on the slope; FORCED noon and held machines (a look test, as the panel run) ===");
            GateInput.Begin(); yield return Seconds(1f); yield return GateInput.Click(); yield return Seconds(0.5f);
            var pl = T.Player.transform; var cam = T.Camera; int shot = 0;
            {   // he must move under W before anything is forced: tap W 1 s, up to 120 s
                float tm = Time.time; bool moved = false;
                while (!moved && Time.time - tm < 120f) { var p0 = pl.position; GateInput.Hold(Key.W, true); yield return Seconds(1f); GateInput.Hold(Key.W, false); yield return Seconds(0.3f); moved = Flat(pl.position - p0).magnitude > 0.3f; if (!moved) { yield return GateInput.Click(); yield return Seconds(2f); } }
                Say($"  W moves him: {moved}, {Time.time - tm:0} s after the world settled (time scale {Time.timeScale:0.00}); at {P42(pl.position)}");
                if (!moved) { Say("RESULT cw57plate: he never moved under W at the start; nothing measured"); GateInput.End(); Done(2); yield break; }
            }
            Noon42();
            System.Func<Vector3, Vector3, List<Vector3>> Line = (a, b) => { var l = new List<Vector3>(); var d = Flat(b - a); for (float m = 0.75f; m < d.magnitude; m += 0.75f) { var q = a + d.normalized * m; l.Add(new Vector3(q.x, r.GroundY(q.x, q.z), q.z)); } l.Add(new Vector3(b.x, r.GroundY(b.x, b.z), b.z)); return l; };
            IEnumerator Shot(string name, string note) { float t = Time.time; while (Time.time - t < 1.2f) { Aim30(cam, pl.position + Vector3.left * 20f + Vector3.up * 1.6f, 2f); yield return null; } yield return null; yield return null; var fn = $"{++shot:00}_{name}.png"; ScreenCapture.CaptureScreenshot(dir + fn); yield return null; yield return null; Say($"  still {fn}: {note}; at {P42(pl.position)}"); System.IO.File.AppendAllText(dir + "stills.txt", $"{fn}: {note}; at {P42(pl.position)}\n"); }
            IEnumerator Push(string where, Vector3 foot)
            {   // as the rise run and cw42push: 3 tries of walking west into the face, then W 25 deg either side, Shift+W, Space+W, 4 s each, then 10 m back east
                var west = Vector3.left; float pushS = 0f;
                for (int tr = 1; tr <= 3; tr++)
                {
                    var pts = new List<Vector3>(); for (float m = 0.75f; m <= 12f; m += 0.75f) { var q = pl.position + west * m; if (Flat(q - foot).magnitude > 4f && q.x < foot.x) break; pts.Add(new Vector3(q.x, r.GroundY(q.x, q.z), q.z)); }
                    float tw = Time.time; yield return Walk42(pts, 20f, $"{where} push try {tr}: west into the face", false); pushS += Time.time - tw;
                    foreach (var (pdir, shift, jump) in new[] { (Quaternion.Euler(0, -25, 0) * west, false, false), (Quaternion.Euler(0, 25, 0) * west, false, false), (west, true, false), (west, false, true) })
                    {
                        float t = Time.time, jt = -9f; GateInput.Hold(Key.W, true); if (shift) GateInput.Hold(Key.LeftShift, true);
                        while (Time.time - t < 4f) { var dd = Flat(pl.position - foot).magnitude > 4f ? Flat(foot - pl.position).normalized : pdir; Aim30(cam, pl.position + dd * 20f + Vector3.up * 1.2f, 30f); if (jump && Time.time - jt > 1.2f) { jt = Time.time; yield return GateInput.Tap(Key.Space); } yield return null; }
                        GateInput.Hold(Key.W, false); GateInput.Hold(Key.LeftShift, false); pushS += 4f; yield return Seconds(0.4f);
                    }
                    Say($"  {where} push try {tr}: now at {P42(pl.position)}");
                    var back = new List<Vector3>(); for (float m = 0.75f; m <= 10f; m += 0.75f) { var q = pl.position - west * m; back.Add(new Vector3(q.x, r.GroundY(q.x, q.z), q.z)); }
                    yield return Walk42(back, 20f, $"{where} push try {tr}: back east", false);
                }
                Say($"  {where}: pushed at the face for about {pushS:0} s in all");
            }
            var places = new[] { ("a", "the foot of the face", new Vector3(22.6f, 0f, -154.9f), new Vector3(37.33f, 0f, -154.88f)), ("b", "the slope", new Vector3(22.0f, 0f, -133.0f), new Vector3(36.7f, 0f, -133.0f)) };
            yield return Walk42(Line(pl.position, new Vector3(40f, 0f, -138f)), 60f, "to the north-east", false);
            Say($"  warmth at the start of the measuring: {(cb30 ? cb30.Warmth : -1f):0}");
            { int ai = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cw57at"); if (ai >= 0) { var only = System.Environment.GetCommandLineArgs()[ai + 1]; places = places.Where(x => x.Item1 == only).ToArray(); Say($"  this run measures place {only} only (one life each: he freezes in about 4.5 min even at noon)"); } }
            foreach (var (key, what, foot, spot) in places)
            {
                yield return Walk42(Line(pl.position, new Vector3(40f, 0f, spot.z)), 40f, $"{key}: east of it", false);
                yield return Walk42(Line(pl.position, spot), 40f, $"{key}: to the camera spot", false);
                yield return Shot($"{key}_1_before", $"{key}, {what}: the camera spot, BEFORE he has walked there this Play");
                yield return Walk42(Line(pl.position, foot), 30f, $"{key}: to {what}", false);
                yield return Walk42(Line(pl.position, spot), 30f, $"{key}: back to the camera spot", false);
                yield return Shot($"{key}_2_walked", $"{key}, {what}: the camera spot, AFTER he walked there and back");
                Heights57(key + " walked", foot);
                yield return Walk42(Line(pl.position, foot), 30f, $"{key}: to {what} again", false);
                yield return Push(key, foot);
                yield return Walk42(Line(pl.position, spot), 90f, $"{key}: back to the camera spot", false);
                yield return Shot($"{key}_3_pushed", $"{key}, {what}: the camera spot, AFTER he pushed at the face for about 115 s");
                Heights57(key + " pushed", foot);
            }
            GateInput.End(); Say($"RESULT cw57plate seed {T.Seed} {Tag57}: {shot} stills"); Done(0);
        }

        static void Heights57(string when, Vector3 foot)
        {
            {   // the limit in force: SnowPrints.SteepDeg if this build has it (read by name, so the old build compiles)
                var sp = System.AppDomain.CurrentDomain.GetAssemblies().Select(a => { try { return a.GetTypes().FirstOrDefault(t => t.Name == "SnowPrints"); } catch { return null; } }).FirstOrDefault(t => t != null);
                var f = sp?.GetField("SteepDeg", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Instance);
                var pr = sp?.GetProperty("SteepDeg", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Instance);
                string v = "this build has no SteepDeg";
                if (f != null || pr != null) { object inst = null; bool st = f != null ? f.IsStatic : pr.GetGetMethod(true).IsStatic; if (!st) inst = Object.FindAnyObjectByType(sp); v = inst == null && !st ? "SteepDeg is per piece, and no SnowPrints is in the scene" : $"{(f != null ? f.GetValue(inst) : pr.GetValue(inst))} deg ({sp.FullName}.SteepDeg{(st ? ", static" : "")})"; }
                Say($"  STEEP {when}: the steepest ground that takes a print: {v}");
            }
            var gc = Object.FindAnyObjectByType<GroundChunks>(); var D = gc ? gc.Data : null;
            if (D == null) { Say($"  {when}: no ground chunks"); return; }
            float AOff(Vector3 v) { foreach (var h in Physics.RaycastAll(v + Vector3.up * 3f, Vector3.down, 8f, ~0, QueryTriggerInteraction.Ignore).OrderBy(h => h.distance)) if (h.collider.name.EndsWith(" ground")) return v.y - h.point.y; return float.NaN; }
            bool Hidden(Vector3 w) { int gi = Mathf.RoundToInt((w.x - D.Origin.x) / D.Cell), gj = Mathf.RoundToInt((w.z - D.Origin.y) / D.Cell); return gc.HideUnder != null && gi >= 0 && gj >= 0 && gi < D.Nx && gj < D.Nz && gc.HideUnder(gi, gj); }
            // the drawn snow: every vertex of the drawn ground chunks within 8 m of the place, not hidden under the fine layer
            var drawn = new List<Vector3>(); int hid = 0;
            foreach (var mf in Object.FindObjectsByType<MeshFilter>(FindObjectsSortMode.None))
            {
                if (!mf || !mf.name.StartsWith("Chunk ") || mf.name.EndsWith(" ground") || !mf.sharedMesh || !mf.sharedMesh.isReadable) continue;
                var rd = mf.GetComponent<Renderer>(); if (!rd || !rd.enabled) continue;
                if (Flat(rd.bounds.ClosestPoint(foot) - foot).magnitude > 8f) continue;
                foreach (var v in mf.sharedMesh.vertices) { var w = mf.transform.TransformPoint(v); if (Flat(w - foot).magnitude > 8f) continue; if (Hidden(w)) { hid++; continue; } drawn.Add(w); }
            }
            // (b) exact: the drawn snow triangle straight under (or over) a sheet point, its gap measured square to that triangle; triangles with a corner hidden under the fine layer are not drawn and are left out
            var tris = new Dictionary<long, List<(Vector3, Vector3, Vector3)>>(); long Bk(int x, int z) => ((long)x << 32) ^ (uint)z;
            foreach (var mf in Object.FindObjectsByType<MeshFilter>(FindObjectsSortMode.None))
            {
                if (!mf || !mf.name.StartsWith("Chunk ") || mf.name.EndsWith(" ground") || !mf.sharedMesh || !mf.sharedMesh.isReadable) continue;
                var rd = mf.GetComponent<Renderer>(); if (!rd || !rd.enabled) continue;
                if (Flat(rd.bounds.ClosestPoint(foot) - foot).magnitude > 9f) continue;
                var vs = mf.sharedMesh.vertices; var ts = mf.sharedMesh.triangles;
                for (int t = 0; t + 2 < ts.Length; t += 3)
                {
                    var p0 = mf.transform.TransformPoint(vs[ts[t]]); var p1 = mf.transform.TransformPoint(vs[ts[t + 1]]); var p2 = mf.transform.TransformPoint(vs[ts[t + 2]]);
                    if (Flat(p0 - foot).magnitude > 9f) continue; if (Hidden(p0) || Hidden(p1) || Hidden(p2)) continue;
                    int x0 = Mathf.FloorToInt(Mathf.Min(p0.x, Mathf.Min(p1.x, p2.x))), x1 = Mathf.FloorToInt(Mathf.Max(p0.x, Mathf.Max(p1.x, p2.x))), z0 = Mathf.FloorToInt(Mathf.Min(p0.z, Mathf.Min(p1.z, p2.z))), z1 = Mathf.FloorToInt(Mathf.Max(p0.z, Mathf.Max(p1.z, p2.z)));
                    for (int x = x0; x <= x1; x++) for (int z = z0; z <= z1; z++) { var k = Bk(x, z); if (!tris.TryGetValue(k, out var l)) tris[k] = l = new List<(Vector3, Vector3, Vector3)>(); l.Add((p0, p1, p2)); }
                }
            }
            float BTri(Vector3 v, out float slope)
            {
                slope = 0f; if (!tris.TryGetValue(Bk(Mathf.FloorToInt(v.x), Mathf.FloorToInt(v.z)), out var l)) return float.NaN;
                float best = float.NaN;
                foreach (var (p0, p1, p2) in l)
                {
                    float d = (p1.z - p2.z) * (p0.x - p2.x) + (p2.x - p1.x) * (p0.z - p2.z); if (Mathf.Abs(d) < 1e-8f) continue;
                    float l0 = ((p1.z - p2.z) * (v.x - p2.x) + (p2.x - p1.x) * (v.z - p2.z)) / d, l1 = ((p2.z - p0.z) * (v.x - p2.x) + (p0.x - p2.x) * (v.z - p2.z)) / d, l2 = 1f - l0 - l1;
                    if (l0 < -1e-4f || l1 < -1e-4f || l2 < -1e-4f) continue;
                    var nrm = Vector3.Cross(p1 - p0, p2 - p0).normalized; if (nrm.y < 0f) nrm = -nrm;
                    float y = l0 * p0.y + l1 * p1.y + l2 * p2.y; float g = (v.y - y) * nrm.y;
                    if (float.IsNaN(best) || g > best) { best = g; slope = Vector3.Angle(nrm, Vector3.up); }
                }
                return best;
            }
            float BOff(Vector3 v, out float slope, out int n)
            {
                slope = 0f; n = 0; List<Vector3> near = null;
                foreach (float rad in new[] { 1.0f, 1.6f, 2.5f }) { near = drawn.Where(p => Flat(p - v).magnitude < rad).ToList(); if (near.Count >= 8) break; }
                n = near.Count; if (n < 4) return float.NaN;
                // least squares y = ax + bz + c about the mean
                var m = Vector3.zero; foreach (var p in near) m += p; m /= n; double sxx = 0, sxz = 0, szz = 0, sxy = 0, szy = 0;
                foreach (var p in near) { double dx = p.x - m.x, dz = p.z - m.z, dy = p.y - m.y; sxx += dx * dx; sxz += dx * dz; szz += dz * dz; sxy += dx * dy; szy += dz * dy; }
                double det = sxx * szz - sxz * sxz; if (System.Math.Abs(det) < 1e-9) return float.NaN;
                float a = (float)((sxy * szz - szy * sxz) / det), b = (float)((szy * sxx - sxy * sxz) / det);
                var nrm = new Vector3(-a, 1f, -b).normalized; slope = Vector3.Angle(nrm, Vector3.up);
                return Vector3.Dot(v - m, nrm);
            }
            var sheets = Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None).Where(x => x && x.enabled && x.gameObject.activeInHierarchy && x.name.StartsWith("Snow prints") && Flat(x.bounds.ClosestPoint(foot) - foot).magnitude < 4f).OrderBy(x => Flat(x.bounds.ClosestPoint(foot) - foot).magnitude).ToList();
            Say($"  HEIGHTS {when} near ({foot.x:0.0}, {foot.z:0.0}): {sheets.Count} snow-prints pieces within 4 m; drawn snow points within 8 m: {drawn.Count} (and {hid} hidden under the fine layer, left out)");
            foreach (var rd in sheets.Take(8))
            {
                var mf = rd.GetComponent<MeshFilter>(); var mesh = mf ? mf.sharedMesh : null; if (!mesh || !mesh.isReadable) { Say($"    '{rd.name}': mesh not readable"); continue; }
                float aMax = float.NegativeInfinity, bMax = float.NegativeInfinity, bSlope = 0f; Vector3 aAt = default, bAt = default; int bN = 0, bNo = 0;
                var used = new HashSet<int>(mesh.triangles); var mv = mesh.vertices;
                float tMax = float.NegativeInfinity, tSl = 0f; Vector3 tAt = default; int tN = 0, t6 = 0, t9 = 0, tLow = 0;
                foreach (int vi in used)
                {
                    var tw = rd.transform.TransformPoint(mv[vi]); float tg = BTri(tw, out float tsl); if (float.IsNaN(tg)) continue;
                    tN++; if (tg > 0.06f) t6++; if (tg > 0.09f) t9++; if (tg < -0.02f) tLow++; if (tg > tMax) { tMax = tg; tAt = tw; tSl = tsl; }
                }
                Say($"    '{rd.name}': (b) over the drawn snow, exact: of {used.Count} drawn sheet points, {tN} lie over drawn snow (the rest over ground hidden under the fine layer, where the sheet is the snow); highest {(tN > 0 ? tMax : 0f):0.000} m square to the slope at ({tAt.x:0.0}, {tAt.y:0.00}, {tAt.z:0.0}) (that triangle {tSl:0} deg); over 6 cm: {t6}, over 9 cm: {t9}; more than 2 cm under it: {tLow}");
                {   // (d) the sheet over the untouched snow top (SnowPrints.UntouchedTop, where the snow was before any tread), straight down: a print only presses down, so above 0 is a plate standing up
                    var sp = rd.GetComponentInParent<SnowPrints>(); if (!sp) sp = Object.FindAnyObjectByType<SnowPrints>();
                    if (sp) { float dMax = float.NegativeInfinity; Vector3 dAt = default; int d6 = 0, d9 = 0, d30 = 0, dN = 0; float dMin = float.PositiveInfinity;
                        foreach (int vi in used) { var w = rd.transform.TransformPoint(mv[vi]); float d = w.y - sp.UntouchedTop(w.x, w.z); dN++; if (d > 0.06f) d6++; if (d > 0.09f) d9++; if (d > 0.30f) d30++; if (d > dMax) { dMax = d; dAt = w; } if (d < dMin) dMin = d; }
                        Say($"    '{rd.name}': (d) over the untouched snow top, straight down: of {dN} drawn sheet points, highest {dMax:0.000} m at ({dAt.x:0.0}, {dAt.y:0.00}, {dAt.z:0.0}); over 6 cm: {d6}, over 9 cm: {d9}, over 30 cm: {d30}; deepest press {-dMin:0.00} m"); }
                    else Say($"    '{rd.name}': (d) no SnowPrints found");
                }
                foreach (var v0 in mesh.vertices)
                {
                    var w = rd.transform.TransformPoint(v0);
                    float a = AOff(w); if (!float.IsNaN(a) && a > aMax) { aMax = a; aAt = w; }
                    float b = BOff(w, out float sl, out int n); if (float.IsNaN(b)) { bNo++; continue; } if (b > bMax) { bMax = b; bAt = w; bSlope = sl; bN = n; }
                }
                var bb = rd.bounds;
                Say($"    '{rd.name}': (a) over the ground collider, straight down: {aMax:0.00} m at ({aAt.x:0.0}, {aAt.y:0.00}, {aAt.z:0.0}); (b, rough: a plane fitted to nearby drawn points) over the drawn snow beside it, square to the slope: {bMax:0.00} m at ({bAt.x:0.0}, {bAt.y:0.00}, {bAt.z:0.0}) (slope {bSlope:0} deg from {bN} drawn points{(bNo > 0 ? $"; {bNo} of {mesh.vertexCount} vertices had no drawn snow within 2.5 m" : "")}); (c) the bounding box: {bb.size.x:0.00} x {bb.size.y:0.00} x {bb.size.z:0.00} m, y {bb.min.y:0.00} to {bb.max.y:0.00}");
            }
        }
    }
}
