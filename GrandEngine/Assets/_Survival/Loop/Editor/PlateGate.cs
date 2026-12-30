using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.Move;
using GE.Survival.One;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Loop.EditorTools
{
    // SNOW-PLATE (Coder 2): he walks by real keys against the foot of two steep faces in the crash world. Before he treads there and after, seen
    // through his own camera, and in numbers: how far the drawn trodden snow stands off the ground's own two triangles of each cell (its untouched
    // top, so a print is never above it). Red if a snow point stands 12 cm or more above them (beside packed snow it stood up to 6 cm, which the Lead let stay on 12-25, and 9 cm in one run),
    // if the sheet's edge shades unlike the ground (bend 0.08 or more apart), or if snow is pressed on ground he cannot stand on.
    // Windowed:  -executeMethod GE.Survival.Loop.EditorTools.LoopTools.PlateGate
    public static partial class LoopTools
    {
        public static void PlateGate() => GateGo(PlateRun(), SleeperStart.LoopScene, () => { sleeperOn = SleeperStart.Set(true); });
        // the height of the ground's own triangles over ground point values q
        static float OnTriangles(System.Func<int, int, float> q, float u, float v, int nx, int nz)
        {
            int i = Mathf.Clamp(Mathf.FloorToInt(u), 0, nx - 2), j = Mathf.Clamp(Mathf.FloorToInt(v), 0, nz - 2); float x = u - i, z = v - j, a = q(i, j), b = q(i + 1, j), c = q(i, j + 1), d = q(i + 1, j + 1);
            if (Mathf.Abs(a - d) < Mathf.Abs(b - c) - 1e-4f) return x > z ? a + (b - a) * x + (d - b) * z : a + (c - a) * z + (d - c) * x;
            return x + z <= 1f ? a + (b - a) * x + (c - a) * z : d + (c - d) * (1f - x) + (b - d) * (1f - z);
        }
        static IEnumerator PlateRun()
        {
            float t = Time.time; WorldPlayer wp = null;
            while (((wp = WorldPlayer.I) == null || !wp.Rig || !wp.Rig.Mix || wp.Gun == null || !wp.Gun.Ready) && Time.time - t < 240f) yield return null;
            if (wp == null || !wp.Rig || !wp.Rig.Mix) { Check(false, "0: the one player did not come up in the crash world"); SleeperStart.Set(false); Done(); yield break; }
            var rig = wp.Rig; var pl = rig.Player.transform; var cam = rig.Cam; var one = Object.FindAnyObjectByType<OneRig>(); Time.captureFramerate = 30; yield return Seconds(6f);
            // no raid and no cold death while he treads (forced, said on the stills): a run in which he died at the face proves nothing
            var swarm = Object.FindAnyObjectByType<GE.Survival.Swarm.SwarmRig>(); var cold = Object.FindAnyObjectByType<GE.Survival.FireScene.ColdBody>();
            UnityEditor.EditorApplication.CallbackFunction hold = () => { if (swarm && swarm.Count > 0) swarm.Clear(); if (cold) { cold.Health = 100f; cold.Warmth = 100f; } }; UnityEditor.EditorApplication.update += hold;
            GateInput.Begin(); yield return null; yield return null; yield return GateInput.Click(); yield return null; var body = rig.Player.GetComponent<MoveBody>(); var pr = body.Prints; var d = pr.Data;
            // the limit follows the move rules' number, up and back down (set in memory for two moments, then put back)
            { var cl = body.Settings.climb; float was0 = cl.handsToDeg, lim0 = pr.SteepDeg, want = Mathf.Max(body.Settings.slope.walkCapDeg, was0); cl.handsToDeg = 60f; yield return null; yield return null; float lim1 = pr.SteepDeg; cl.handsToDeg = was0; yield return null; yield return null; Check(lim0 == want && lim1 == 60f && pr.SteepDeg == want, $"the prints' steepest ground follows the move rules: {lim0:0} deg, {lim1:0} with the hands' top at 60, {pr.SteepDeg:0} after"); }
            foreach (var (nm, face) in new[] { ("a", new Vector2(22.5f, -154.9f)), ("b", new Vector2(20f, -133f)) })
            {
                one.Move.Place(new Vector3(face.x + 12f, d.SurfaceHeight(face.x + 12f, face.y), face.y), 0f); yield return Seconds(3f);
                float SurfT(float x, float z) => OnTriangles(d.SurfaceAt, (x - d.Origin.x) / d.Cell, (z - d.Origin.y) / d.Cell, d.Nx, d.Nz);
                // where he can stand near the face, and the way up it
                Vector2 up = default; float steep = 0f; for (float r = 0f; r <= 1.5f; r += 0.5f) for (int a = 0; a < 12; a++) { var p = face + new Vector2(Mathf.Cos(a * 0.5236f), Mathf.Sin(a * 0.5236f)) * r; var g = new Vector2(d.SurfaceHeight(p.x + 0.5f, p.y) - d.SurfaceHeight(p.x - 0.5f, p.y), d.SurfaceHeight(p.x, p.y + 0.5f) - d.SurfaceHeight(p.x, p.y - 0.5f)); if (g.magnitude > steep) { steep = g.magnitude; up = g.normalized; } }
                var foot = face; for (float m = 0f; m <= 6f; m += 0.25f) { var p = face - up * m; if (Mathf.Abs(d.SurfaceHeight(p.x, p.y) - d.SurfaceHeight(p.x - up.x, p.y - up.y)) < 0.35f) { foot = p; break; } }
                var from = foot - up * 2.5f; float yaw = Mathf.Atan2(up.x, up.y) * Mathf.Rad2Deg; one.Move.Place(new Vector3(from.x, d.SurfaceHeight(from.x, from.y), from.y), yaw); cam.ResetView(yaw); yield return Seconds(2f);
                Debug.Log($"LOOPC PLATE {nm}: the face at ({face.x:0.0}, {face.y:0.0}), steepest {Mathf.Atan(steep) * Mathf.Rad2Deg:0} deg over 1 m toward {yaw:0} deg; its foot ({foot.x:0.0}, {foot.y:0.0}); he starts at ({from.x:0.0}, {from.y:0.0}), packing asks footprints only {body.FootPrintsOnly}");
                Shot($"plate_{nm}_1_untrodden", null, null, $"SNOW-PLATE {nm}: before he treads there, his own camera, day (forced: no raid, warmth and health held)"); yield return null; cam.enabled = true;
                // the ground as it stood before anyone trod there: its points within 10 m
                var was = new Dictionary<int, float>(); { int fi = Mathf.RoundToInt((face.x - d.Origin.x) / d.Cell), fj = Mathf.RoundToInt((face.y - d.Origin.y) / d.Cell); for (int b = -20; b <= 20; b++) for (int a = -20; a <= 20; a++) if (d.InRange(fi + a, fj + b)) was[d.Index(fi + a, fj + b)] = d.SurfaceAt(fi + a, fj + b); }
                var org = d.Origin;
                foreach (string how in new[] { "2_walked", "3_pushed" }) {
                if (how == "3_pushed") // as the tester: against the face for 115 s, W with sideways, Shift and Space
                {
                    float t0 = Time.time; int step = 0; GateInput.Hold(Key.W, true);
                    while (Time.time - t0 < 115f)
                    {
                        cam.ResetView(yaw); var sk = step % 4 == 1 ? Key.A : Key.D; bool sd = step % 2 == 1; if (sd) GateInput.Hold(sk, true); GateInput.Hold(Key.LeftShift, step % 3 == 2); yield return Seconds(1.6f); yield return GateInput.Tap(Key.Space); yield return Seconds(0.8f); if (sd) GateInput.Hold(sk, false); step++;
                        var o = new Vector2(pl.position.x, pl.position.z) - foot; if (o.magnitude > 5f) { GateInput.Hold(Key.W, false); one.Move.Place(new Vector3(from.x, d.SurfaceHeight(from.x, from.y), from.y), yaw); yield return Seconds(0.3f); GateInput.Hold(Key.W, true); }
                    }
                    GateInput.Hold(Key.LeftShift, false); GateInput.Hold(Key.W, false); yield return Seconds(1f);
                }
                else foreach (var side in new[] { 0f, 1f, -1f }) // against the face, then along its foot both ways
                {
                    cam.ResetView(yaw + side * 55f); GateInput.Hold(Key.W, true); yield return Seconds(side == 0f ? 3.5f : 2.5f); GateInput.Hold(Key.W, false); yield return Seconds(0.5f);
                }
                Vector2 end = new Vector2(pl.position.x, pl.position.z); one.Move.Place(new Vector3(from.x, d.SurfaceHeight(from.x, from.y), from.y), yaw); cam.ResetView(yaw); yield return Seconds(2f); pr.Flush(); yield return Seconds(1.5f);
                Shot($"plate_{nm}_{how}", null, null, $"SNOW-PLATE {nm}: after he {(how[0] == '2' ? "walked to the foot of the face and along it" : "pushed against the face for 115 s")}, his own camera, day (forced: no raid, warmth and health held)"); yield return null; cam.enabled = true;
                pr.SetDrawn(false); yield return Seconds(0.3f); Shot($"plate_{nm}_{how}_sheets_off", null, null, $"SNOW-PLATE {nm}: the same view with the trodden sheets switched off (forced), day"); yield return null; cam.enabled = true;
                // the ground's own mesh as it is drawn with no sheets: what each of its points holds
                var own = new Dictionary<int, (Vector3 n, Vector2 c, Vector2 b, Color k, float y)>();
                foreach (var mf in Object.FindObjectsByType<MeshFilter>(FindObjectsSortMode.None))
                {
                    if (!mf.sharedMesh || !mf.GetComponentInParent<GroundChunks>() || mf.GetComponentInParent<SnowPrints>() || !mf.sharedMesh.isReadable) continue; var bo = mf.GetComponent<MeshRenderer>(); if (!bo || !bo.enabled || bo.bounds.SqrDistance(new Vector3(face.x, bo.bounds.center.y, face.y)) > 64f) continue;
                    var vs = mf.sharedMesh.vertices; var ns = mf.sharedMesh.normals; var cs = mf.sharedMesh.colors; var u0 = new List<Vector2>(); var u1 = new List<Vector2>(); mf.sharedMesh.GetUVs(0, u0); mf.sharedMesh.GetUVs(1, u1);
                    for (int q = 0; q < vs.Length && u0.Count == vs.Length && ns.Length == vs.Length; q++) { var v = mf.transform.TransformPoint(vs[q]); float u = (v.x - d.Origin.x) / d.Cell, w = (v.z - d.Origin.y) / d.Cell; int i = Mathf.RoundToInt(u), j = Mathf.RoundToInt(w); if (Mathf.Abs(u - i) > 0.02f || Mathf.Abs(w - j) > 0.02f || !d.InRange(i, j)) continue; if (Mathf.Abs(v.y - d.SurfaceAt(i, j)) > 0.01f) continue; own[d.Index(i, j)] = (ns[q], u0[q], u1.Count == vs.Length ? u1[q] : default, cs.Length == vs.Length ? cs[q] : default, v.y); }
                }
                pr.SetDrawn(true); yield return Seconds(0.3f);
                {
                    int m = 0, edge = 0; float de = 0f, dn = 0f, dc = 0f, dp = 0f, db = 0f, dk = 0f, dy = 0f; string at = "", atY = "";
                    foreach (var mf in pr.GetComponentsInChildren<MeshFilter>())
                    {
                        var mr = mf.GetComponent<MeshRenderer>(); if (!mr || !mr.enabled || !mf.sharedMesh || (new Vector2(mf.sharedMesh.bounds.center.x, mf.sharedMesh.bounds.center.z) - face).magnitude > 16f) continue;
                        var vs = mf.sharedMesh.vertices; var ns = mf.sharedMesh.normals; var cs = mf.sharedMesh.colors; var u0 = new List<Vector2>(); var u1 = new List<Vector2>(); mf.sharedMesh.GetUVs(0, u0); mf.sharedMesh.GetUVs(1, u1);
                        foreach (int q in new HashSet<int>(mf.sharedMesh.triangles))
                        {
                            var v = mf.transform.TransformPoint(vs[q]); if ((new Vector2(v.x, v.z) - face).magnitude > 8f) continue; float u = (v.x - d.Origin.x) / d.Cell, w = (v.z - d.Origin.y) / d.Cell; int i = Mathf.RoundToInt(u), j = Mathf.RoundToInt(w);
                            if (Mathf.Abs(u - i) > 0.02f || Mathf.Abs(w - j) > 0.02f || !own.TryGetValue(d.Index(i, j), out var o) || pr.PressAt(i * pr.Div, j * pr.Div) > 0f) continue; m++; // an untrodden point: the sheet should look as the ground does
                            dn = Mathf.Max(dn, Vector3.Angle(ns[q], o.n)); dc = Mathf.Max(dc, Mathf.Abs(u0[q].x - o.c.x)); dp = Mathf.Max(dp, Mathf.Abs(u0[q].y - o.c.y)); if (cs.Length == vs.Length) dk = Mathf.Max(dk, Mathf.Abs(cs[q].r - o.k.r));
                            float y = v.y - o.y; if (Mathf.Abs(y) > Mathf.Abs(dy)) { dy = y; atY = $"({v.x:0.0}, {v.z:0.0}) pressed {d.PressedAt(i, j):0.00}"; }
                            float bb = Mathf.Abs((u1.Count == vs.Length ? u1[q].x : 0f) - o.b.x); if (!pr.IsHidden(i, j)) { edge++; de = Mathf.Max(de, bb); } if (bb > db) { db = bb; at = $"({v.x:0.0}, {v.z:0.0}): the ground's bend {o.b.x:0.00}"; }
                        }
                    }
                    Debug.Log($"LOOPC PLATE {nm} {how}: {own.Count} points of the ground's own mesh; at {m} untrodden points the sheet shares with it the most apart: height {dy * 100f:0.0} cm {atY}, normal {dn:0.0} deg, snow cover {dc:0.00}, packed look {dp:0.00}, ground colour {dk:0.000}, bend {db:0.00} {at}");
                    Check(edge > 20 && de < 0.08f, $"{nm} {how}: along its edge the sheet carries the ground's own bend ({edge} points, most {de:0.00} apart), so it shows no straight edge");
                }
                // the numbers: every drawn fine point within 8 m
                int n = 0, over = 0, below = 0; float most = 0f, least = 0f, lo = 1e9f, hi = -1e9f, deep = 0f, slope = 0f; var worst = new List<(float up, Vector3 v, string who)>(); var cells = new HashSet<Vector2Int>();
                foreach (var mr in pr.GetComponentsInChildren<MeshRenderer>())
                {
                    if (!mr.enabled) continue; var mf = mr.GetComponent<MeshFilter>(); if (!mf || !mf.sharedMesh) continue; var c = mf.sharedMesh.bounds.center; if ((new Vector2(c.x, c.z) - face).magnitude > 16f) continue;
                    var vs = mf.sharedMesh.vertices; foreach (int q in new HashSet<int>(mf.sharedMesh.triangles))
                    {
                        var v = vs[q]; if ((new Vector2(v.x, v.z) - face).magnitude > 8f) continue; n++; float u = (v.x - d.Origin.x) / d.Cell, w = (v.z - d.Origin.y) / d.Cell; float top = OnTriangles((i, j) => was.TryGetValue(d.Index(i, j), out var h0) ? h0 : d.SurfaceAt(i, j), u, w, d.Nx, d.Nz), e = v.y - top; lo = Mathf.Min(lo, v.y); hi = Mathf.Max(hi, v.y); float pp = pr.PressAt(Mathf.RoundToInt(u * pr.Div), Mathf.RoundToInt(w * pr.Div)); if (pp > 0.005f) { int ci = Mathf.FloorToInt(u), cj = Mathf.FloorToInt(w); float W0(int a, int b) => was.TryGetValue(d.Index(a, b), out var h2) ? h2 : d.SurfaceAt(a, b); if (Mathf.Abs(u - Mathf.Round(u)) < 0.05f || Mathf.Abs(w - Mathf.Round(w)) < 0.05f) continue; var g = 0.5f * new Vector2(W0(ci + 1, cj) - W0(ci, cj) + W0(ci + 1, cj + 1) - W0(ci, cj + 1), W0(ci, cj + 1) - W0(ci, cj) + W0(ci + 1, cj + 1) - W0(ci + 1, cj)) / d.Cell; slope = Mathf.Max(slope, Mathf.Atan(g.magnitude) * Mathf.Rad2Deg); if (g.magnitude > Mathf.Tan((pr.SteepDeg + 0.2f) * Mathf.Deg2Rad)) deep = Mathf.Max(deep, pp); } most = Mathf.Max(most, e); least = Mathf.Min(least, e); if (e > 0.03f) { over++; worst.Add((e, v, mr.name)); cells.Add(new Vector2Int(Mathf.FloorToInt(u), Mathf.FloorToInt(w))); } if (e < -0.6f) below++;
                    }
                }
                Check(org == d.Origin, $"{nm} {how}: the window stood still while he trod"); Debug.Log($"LOOPC PLATE {nm} {how}: he ended at ({end.x:0.0}, {end.y:0.0}); {n} drawn points of trodden snow within 8 m; {over} stand more than 3 cm above the ground as it was, most {most * 100f:0} cm, in {cells.Count} cells of 0.5 m; lowest {least * 100f:0} cm; {below} lower than 60 cm; the drawn snow is {hi - lo:0.00} m tall; steepest pressed cell {slope:0} deg, deepest press on a cell over {pr.SteepDeg:0} deg {deep * 100f:0} cm");
                foreach (var x in worst.OrderByDescending(x => x.up).GroupBy(x => new Vector2Int(Mathf.FloorToInt((x.v.x - d.Origin.x) / d.Cell), Mathf.FloorToInt((x.v.z - d.Origin.y) / d.Cell))).Take(8).Select(g => (g.First(), g.Key)))
                {
                    int i = x.Key.x, j = x.Key.y; string P(int a, int b) => $"surface {d.SurfaceAt(a, b):0.00} was {(was.TryGetValue(d.Index(a, b), out var h1) ? h1 : 0f):0.00} loose {d.LooseAt(a, b):0.00} packed {d.PackedAt(a, b):0.00} pressed {d.PressedAt(a, b):0.00} hidden {pr.IsHidden(a, b)}"; var v = x.Item1.v; Physics.Raycast(v + Vector3.up * 5f, Vector3.down, out var hit, 20f, ~0, QueryTriggerInteraction.Ignore);
                    Debug.Log($"LOOPC PLATE {nm}: {x.Item1.up * 100f:0} cm over at ({v.x:0.0}, {v.y:0.00}, {v.z:0.0}) in '{x.Item1.who}', {(v.y - hit.point.y) * 100f:0} cm over the collider {(hit.collider ? hit.collider.name : "none")}; corners: [{P(i, j)}] [{P(i + 1, j)}] [{P(i, j + 1)}] [{P(i + 1, j + 1)}]");
                }
                Check(slope < pr.SteepDeg + 3f && deep < 0.02f, $"{nm} {how}: nothing is pressed on ground steeper than he can stand on (deepest there {deep * 100f:0} cm, steepest pressed cell {slope:0} deg)");
                Check(n > 200, $"{nm} {how}: he trod there ({n} drawn points)"); Check(most < 0.12f, $"{nm} {how}: the trodden snow lies on the ground as it was ({over} points stand off, most {most * 100f:0} cm)");
                }
            }
            UnityEditor.EditorApplication.update -= hold; GateInput.End(); SleeperStart.Set(false); Done();
        }
    }
}
