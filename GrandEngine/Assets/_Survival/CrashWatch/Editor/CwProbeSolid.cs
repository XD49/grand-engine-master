using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GE.Survival.FireScene;
using GE.Survival.Snow;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.CrashWatch.EditorTools
{
    // The Lead 12-29, after the director walked through a drawn drift: nothing that looks like ground or snow is drawn without being solid.
    // Part of -cwBerm: SolidCheck (every snow or ground mesh in the crash field), GapWalk (every gap under 1.0 m by the hull), NightStill.
    public static partial class CwProbe
    {
        static readonly string[] groundWords = { "snow", "ground", "earth", "soil", "dirt", "drift", "bank", "berm", "mound", "land", "plug" };
        // -cwPlantGhost: a planted fault (a drawn drift with no collider): the check must go red and name it
        static void SolidCheck(CrashWatchRig r)
        {
            const float c = 0.1f; bool names = HasArg("-cwNames"); float reach = 60f; var mid = r.HullFireAt; if (r.Lay != null) foreach (var p in r.Lay.Puts) reach = Mathf.Max(reach, Flat(new Vector3(p.At.x, 0f, p.At.y) - mid).magnitude + 15f);
            if (HasArg("-cwPlantGhost")) { var gh = GameObject.CreatePrimitive(PrimitiveType.Cube); Object.DestroyImmediate(gh.GetComponent<Collider>()); gh.name = "PLANTED drift"; gh.transform.localScale = new Vector3(2f, 1.2f, 2f); gh.transform.position = new Vector3(mid.x + 12f, r.GroundY(mid.x + 12f, mid.z) + 0.4f, mid.z); LSay($"  PLANTED FAULT: a drawn drift of 2 x 2 m with no collider at ({gh.transform.position.x:0.0}, {gh.transform.position.z:0.0})"); }
            var gr = new Dictionary<long, float>(); float Gr(int i, int j) { long k = ((long)i << 32) ^ (uint)j; if (!gr.TryGetValue(k, out float y)) gr[k] = y = r.GroundY(i * c, j * c); return y; } // only what shows over the drawn ground
            Physics.SyncTransforms(); var kinds = new SortedDictionary<string, int>(); var tops = new List<(string name, Dictionary<long, float> top)>(); int unread = 0, seen = 0, notUp = 0, soft = 0; double ghostAll = 0; var ghosts = new List<string>();
            foreach (var mr in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None))
            {
                bool big = Mathf.Max(mr.bounds.size.x, mr.bounds.size.z) > 40f; float far = big ? reach : 300f; if (!mr.enabled || (Flat(mr.bounds.center - mid).magnitude > far && !(big && mr.bounds.SqrDistance(mid) < reach * reach)) || mr.name.StartsWith("Chunk")) continue; var mf = mr.GetComponent<MeshFilter>(); if (!mf || !mf.sharedMesh) continue;
                string mat = mr.sharedMaterial ? mr.sharedMaterial.name : "none", key = System.Text.RegularExpressions.Regex.Replace(mr.name, "[0-9]+", "#") + " | " + mat; string low = (mr.name + " " + mf.sharedMesh.name + " " + mat).ToLowerInvariant(); bool like = false; foreach (var w in groundWords) if (low.Contains(w)) like = true;
                key = (like ? "ASKED " : "      ") + key; kinds[key] = kinds.TryGetValue(key, out int kn) ? kn + 1 : 1; if (!like) continue; if (mr.GetComponent("SoftSnow")) { soft++; continue; } /* Coder 4's mark (Core/SoftSnow.cs) on the object itself: loose snow that gives way. Asked by name, so this file also compiles where the mark has not arrived */ seen++; if (!mf.sharedMesh.isReadable) { unread++; ghosts.Add($"{mr.name}: its mesh cannot be read"); continue; }
                if (names) { LSay($"      asked: {mr.name} | {mat}, {mr.bounds.size.x:0} x {mr.bounds.size.z:0} m, {mf.sharedMesh.triangles.Length / 3} triangles"); }
                var top = new Dictionary<long, float>(); var v = mf.sharedMesh.vertices; for (int i = 0; i < v.Length; i++) v[i] = mr.transform.TransformPoint(v[i]); var tr = mf.sharedMesh.triangles;
                for (int i = 0; i < tr.Length; i += 3)
                {
                    Vector3 p = v[tr[i]], q = v[tr[i + 1]], s = v[tr[i + 2]]; float den = (q.z - s.z) * (p.x - s.x) + (s.x - q.x) * (p.z - s.z); if (Mathf.Abs(den) < 1e-7f) continue;
                    int i0 = Mathf.CeilToInt(Mathf.Min(p.x, Mathf.Min(q.x, s.x)) / c), i1 = Mathf.FloorToInt(Mathf.Max(p.x, Mathf.Max(q.x, s.x)) / c), j0 = Mathf.CeilToInt(Mathf.Min(p.z, Mathf.Min(q.z, s.z)) / c), j1 = Mathf.FloorToInt(Mathf.Max(p.z, Mathf.Max(q.z, s.z)) / c); i0 = Mathf.Max(i0, Mathf.CeilToInt((mid.x - far) / c)); i1 = Mathf.Min(i1, Mathf.FloorToInt((mid.x + far) / c)); j0 = Mathf.Max(j0, Mathf.CeilToInt((mid.z - far) / c)); j1 = Mathf.Min(j1, Mathf.FloorToInt((mid.z + far) / c));
                    for (int j = j0; j <= j1; j++) for (int ii = i0; ii <= i1; ii++) { float x = ii * c, z = j * c, a = ((q.z - s.z) * (x - s.x) + (s.x - q.x) * (z - s.z)) / den, b = ((s.z - p.z) * (x - s.x) + (p.x - s.x) * (z - s.z)) / den, e = 1f - a - b; if (a < -1e-4f || b < -1e-4f || e < -1e-4f) continue; float y = a * p.y + b * q.y + e * s.y; if (y < Gr(ii, j) + 0.05f) continue; long k = ((long)ii << 32) ^ (uint)j; if (!top.TryGetValue(k, out float o) || y > o) top[k] = y; }
                }
                int thru = 0, noLand = 0; float deep = 0f; foreach (var kv in top) { float x = (int)(kv.Key >> 32) * c, z = (int)(kv.Key & 0xffffffff) * c, best = -1e9f; foreach (var h in Physics.RaycastAll(new Vector3(x, kv.Value + 0.6f, z), Vector3.down, 6f, ~0, QueryTriggerInteraction.Ignore)) if (!h.collider.attachedRigidbody && !(h.collider is CharacterController)) best = Mathf.Max(best, h.point.y); if (best < -1e8f) { noLand++; continue; } float gap = kv.Value - best; if (gap > 0.3f) { thru++; deep = Mathf.Max(deep, gap); } }
                if (noLand > 0) { notUp++; } if (thru * c * c > 0.1f) { ghosts.Add($"{mr.name} ({mat}) at ({mr.bounds.center.x:0.0}, {mr.bounds.center.z:0.0}): {thru * c * c:0.0} of {top.Count * c * c:0.0} m2 not solid, at most {deep:0.00} m"); ghostAll += thru * c * c; }
                if (top.Count > 0) tops.Add((mr.name + $" ({mr.bounds.center.x:0.0}, {mr.bounds.center.z:0.0})", top));
            }
            LSay($"  every kind of thing drawn within 300 m of the hull fire (a mesh over 40 m wide only where it lies within {reach:0} m) (ASKED = its name or material says snow or ground):"); foreach (var kv in kinds) LSay($"      {kv.Value,4} {kv.Key}");
            LGate(ghosts.Count == 0, $"nothing that looks like snow or ground is drawn without being solid: {seen} meshes asked, {ghosts.Count} not solid somewhere, {ghostAll:0.0} m2 in all, {soft} marked SoftSnow and left out, {unread} could not be read, {notUp} lie where the land has no solid laid out yet (not judged there){(ghosts.Count > 0 ? ": " + string.Join("; ", ghosts.OrderBy(q => q.StartsWith("snow on it") ? 1 : 0).Take(12)) : "")}");
            int pairs = 0; var by = new Dictionary<long, List<int>>(); for (int a = 0; a < tops.Count; a++) foreach (var k in tops[a].top.Keys) { if (!by.TryGetValue(k, out var l)) by[k] = l = new List<int>(1); l.Add(a); }
            var over = new Dictionary<(int, int), (int a, int b)>(); foreach (var kv in by) { var l = kv.Value; for (int i = 0; i < l.Count; i++) for (int j = i + 1; j < l.Count; j++) { over.TryGetValue((l[i], l[j]), out var o); if (tops[l[i]].top[kv.Key] > tops[l[j]].top[kv.Key]) o.a++; else o.b++; over[(l[i], l[j])] = o; } }
            foreach (var kv in over.OrderByDescending(q => Mathf.Min(q.Value.a, q.Value.b))) { float all = (kv.Value.a + kv.Value.b) * c * c, cut = Mathf.Min(kv.Value.a, kv.Value.b) * c * c; if (all <= 2f) continue; pairs++; if (pairs <= 25) LSay($"    CUT THROUGH: {tops[kv.Key.Item1].name} with {tops[kv.Key.Item2].name}: they share {all:0.0} m2; the lower one of the two comes out on top over {cut:0.0} m2"); }
            LSay($"  REPORT two snow or ground meshes over the same more than 2 m2: {pairs} pairs of {tops.Count} meshes");
        }
        // EVERY gap under 1.0 m within 15 m of his place, the ones left open by rule too: W in, S out, from all round. Held = no key of the four moves him half a metre.
        // Under the hull = steel over his head lower than he is tall, or a roof of a piece he cannot walk into, where he was not under one before
        static IEnumerator GapWalk(CrashWatchRig r, ColdBody cb)
        {
            var pl = T.Player; var gaps = r.NarrowGaps(); foreach (var g in r.GapsOpenNow(out _)) if (!gaps.Exists(q => Flat(q - g).sqrMagnitude < 0.01f)) gaps.Add(g); In5.Begin();
            int walks = 0, held = 0, under = 0, tight = 0, sBlocked = 0, inPlace = 0; string notes = ""; var roofs = new SortedDictionary<string, int>(); var done = new List<Vector3>();
            string Roof(Vector3 at, out float head) { head = 99f; string n = null; foreach (var h in Physics.RaycastAll(at + Vector3.up * 0.3f, Vector3.up, 9f, ~0, QueryTriggerInteraction.Ignore)) if (r.WalkHit(h.collider) && h.distance + 0.3f < head) { head = h.distance + 0.3f; n = h.collider.name; } return n; }
            IEnumerator Push(Key k, float s, float yw) { In5.Hold(k, true); float t = Time.time; while (Time.time - t < s && pl) { if (cb) { cb.Warmth = 100f; cb.Health = 100f; } T.Camera.Yaw = yw; In5.Tick(); yield return null; } In5.Hold(k, false); In5.Tick(); yield return Seconds(0.15f); }
            foreach (var g in gaps)
            {
                bool near = false; foreach (var d in done) if (Flat(d - g).sqrMagnitude < 0.6f * 0.6f) near = true; if (near) continue; done.Add(g); int w0 = walks; bool fits = r.BodyFree(g.x, g.y, g.z, 1.8f, CrashWatchRig.BodyR, out _);
                foreach (float turn in new[] { 0f, 45f, 90f, 135f, 180f, 225f, 270f, 315f })
                {
                    Vector3 from = default; bool ok = false; foreach (float off in new[] { 1.8f, 1.3f, 2.5f }) { from = g + Quaternion.Euler(0f, turn, 0f) * Vector3.forward * off; from.y = r.StandY(from.x, from.z); if (Mathf.Abs(from.y - g.y) <= 1.0f && r.BodyFree(from.x, from.y, from.z, 1.8f, CrashWatchRig.BodyR, out _)) { ok = true; break; } }
                    if (!ok) continue; float yw = turn + 180f; pl.Teleport(from + Vector3.up * 0.1f, yw); T.Camera.Yaw = yw; yield return Seconds(0.5f); if (!pl) { LSay("  the world started over"); laneBad++; In5.End(); yield break; }
                    string roof0 = Roof(pl.transform.position, out _); walks++; yield return Push(Key.W, 4f, yw); if (!pl) { laneBad++; In5.End(); yield break; }
                    var p1 = pl.transform.position; string roof = Roof(p1, out float head); if (roof != null && roof != roof0) { roofs[roof] = roofs.TryGetValue(roof, out int rn) ? rn + 1 : 1; if (head < 1.75f || !roof.StartsWith("HULL_")) { under++; notes += $" UNDER {roof} at ({p1.x:0.0}, {p1.z:0.0}), {head:0.00} m over his feet;"; } }
                    yield return Push(Key.S, 3f, yw); if (!pl) { laneBad++; In5.End(); yield break; }
                    if (Flat(pl.transform.position - p1).magnitude < 0.5f) { sBlocked++; bool free = false; foreach (var k in new[] { Key.A, Key.D, Key.W }) { yield return Push(k, 2f, yw); if (!pl) { laneBad++; In5.End(); yield break; } if (Flat(pl.transform.position - p1).magnitude >= 0.5f) { free = true; break; } } if (!free) { held++; notes += $" HELD at ({p1.x:0.0}, {p1.z:0.0}) going {yw % 360f:0};"; } }
                }
                if (walks > w0) continue;
                if (!fits) { tight++; continue; }
                // he fits but no start round it: set down in it, he must walk out
                pl.Teleport(g + Vector3.up * 0.1f, 0f); yield return Seconds(0.5f); if (!pl) { laneBad++; In5.End(); yield break; } var s0 = pl.transform.position; bool got = false; foreach (var k in new[] { Key.W, Key.S, Key.A, Key.D }) { yield return Push(k, 2f, 0f); if (!pl) { laneBad++; In5.End(); yield break; } if (Flat(pl.transform.position - s0).magnitude >= 0.5f) { got = true; break; } }
                walks++; inPlace++; if (!got) { held++; notes += $" HELD in ({g.x:0.0}, {g.z:0.0}), set down there;"; }
            }
            In5.End(); LGate(held == 0 && under == 0, $"every gap under 1.0 m within 15 m of his place: {gaps.Count} cells in {done.Count} places (those left open by rule too), {walks} walks ({inPlace} set down in it), held {held}, slipped under a hull {under}; S alone did not free him {sBlocked} times; {tight} places are narrower than he is and have no ground to walk in from; roofs he came under: {(roofs.Count == 0 ? "none" : string.Join(", ", roofs.Select(q => q.Value + " " + q.Key)))};{notes}");
        }
        // his own view at night by the hull fire: 8 m from it, the fire on his right, the nearest berm ahead
        static IEnumerator NightStill(CrashWatchRig r, Vector3 fire, System.Func<float, IEnumerator> wait)
        {
            if (r.Lay == null) yield break; float best = 1e9f; Vector3 at = default, look = default; string told = "";
            for (int k = 0; k < 72; k++)
            {
                var p = fire + Quaternion.Euler(0f, k * 5f, 0f) * Vector3.forward * 8f; p.y = r.StandY(p.x, p.z); if (!r.BodyFree(p.x, p.y, p.z, 1.8f, CrashWatchRig.BodyR, out _) || r.UnderSteel(p.x, p.y, p.z)) continue; bool roof = false; foreach (var h in Physics.RaycastAll(p + Vector3.up * 0.3f, Vector3.up, 15f, ~0, QueryTriggerInteraction.Ignore)) if (r.WalkHit(h.collider)) roof = true; if (roof) continue;
                var eye = p + Vector3.up * 1.7f; var df = fire + Vector3.up * 0.5f - eye; bool shut = false; foreach (var h in Physics.RaycastAll(eye, df.normalized, df.magnitude - 0.8f, ~0, QueryTriggerInteraction.Ignore)) if (!h.collider.attachedRigidbody && !(h.collider is CharacterController)) shut = true; if (shut) continue;
                var toFire = Flat(df).normalized; foreach (var (A, B, half) in r.Lay.Banks) for (int s = 0; s <= 8; s++) { var b2 = Vector2.Lerp(A, B, s / 8f); var to = new Vector3(b2.x, 0f, b2.y) - Flat(p); float d = to.magnitude; if (d < 5f || d > 16f) continue; var top = new Vector3(b2.x, r.GroundY(b2.x, b2.y) + 0.3f, b2.y); bool hid = false; foreach (var h in Physics.RaycastAll(eye, (top - eye).normalized, (top - eye).magnitude, ~0, QueryTriggerInteraction.Ignore)) if (r.WalkHit(h.collider)) hid = true; if (hid) continue; float left = -Vector3.SignedAngle(toFire, to, Vector3.up); if (left < 20f || left > 70f) continue; float turn = Mathf.Min(left, 32f); var fw = Quaternion.Euler(0f, -turn, 0f) * toFire; float score = Mathf.Abs(left - 35f) + 2f * Mathf.Abs(d - 8f); if (score < best) { best = score; at = eye; look = eye + fw * 8f; look.y = r.GroundY(look.x, look.z) + 0.9f; told = $"the berm {left:0} degrees left of the fire; he stands at ({p.x:0.0}, {p.z:0.0}), the berm {d:0.0} m ahead"; } }
            }
            if (best > 1e8f) { LSay("  NO night still: no place 8 m from the fire with a berm ahead"); yield break; }
            O.Snow.SetWeatherNow(WeatherKind.Clear); yield return wait(6f); /* the clock as the crash starts him, the fire as it was laid */ O.Snow.SetWeatherNow(WeatherKind.Clear); yield return null; Shot("5_night", at, look, $"clock {O.Clock.Face}, 8 m from the hull fire, the fire on his right; {told}"); yield return null;
        }
    }
}
