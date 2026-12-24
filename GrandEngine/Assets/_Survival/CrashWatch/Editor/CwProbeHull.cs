using System.Collections;
using System.Collections.Generic;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using UnityEngine;

namespace GE.Survival.CrashWatch.EditorTools
{
    // ART-CRASH-FIX: Art's hulls with the faces turned outward. -cw27 -cwSeed N: one still per hull from outside and one from
    // inside at noon in the weather the game gives (not forced), the hull floor against the snow, and the snow banks' colliders.
    public static partial class CwProbe
    {
        static bool Cw27 => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cw27") >= 0;
        static IEnumerator Run27()
        {
            fails22 = 0; yield return Up6(); var r = CrashWatchRig.I;
            if (T == null || r == null || !r.CrashLaid) { Say("the crash site did not come up"); Done(2); yield break; }
            var cb = Object.FindAnyObjectByType<ColdBody>(); var pt = O.Valley.Player.transform; pre = $"hull_seed{seed}_";
            IEnumerator Wait(float s) { float until = Time.time + s; while (Time.time < until) { if (cb) { cb.Warmth = 100f; cb.Health = 100f; } yield return null; } }
            string forced = "FORCED: the hour is set to 12:00. "; void Sh(string n, Vector3 c, Vector3 l, string note) => Shot(n, c, l, forced + note);
            var axOf = new Dictionary<string, Vector3>(); var midOf = new Dictionary<string, Vector3>(); var halfOf = new Dictionary<string, float>();
            O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 12f)); yield return Wait(6f);
            Say($"=== ART-CRASH-FIX, seed {T.Seed}: the hour is SET to 12:00, the weather is the game's own ({O.Snow.Weather.Kind}, wind {O.Snow.Weather.WindMs:0.0} m/s) ===");
            bool Mine(Collider c) => c && r.CrashRoot && c.transform.IsChildOf(r.CrashRoot);
            foreach (var name in new[] { "HULL_Nose", "HULL_Mid", "HULL_Tail" })
            {
                Renderer rr = null; foreach (var c in r.HullWalls) if (c && c.name == name) rr = c.GetComponent<Renderer>();
                if (!rr) { Check22(false, $"{name}: not found among the hull parts"); continue; }
                var b = rr.bounds; var mf = rr.GetComponent<MeshFilter>(); var m = mf ? mf.sharedMesh : null;
                // the long way of the hull, flat
                var ax = rr.transform.right; { float best = 0f; foreach (var a in new[] { rr.transform.right, rr.transform.up, rr.transform.forward }) { var f = Flat(a); if (m) { var loc = rr.transform.InverseTransformDirection(a); float len = Mathf.Abs(loc.x) * m.bounds.size.x + Mathf.Abs(loc.y) * m.bounds.size.y + Mathf.Abs(loc.z) * m.bounds.size.z; len *= f.magnitude; if (len > best) { best = len; ax = f.normalized; } } } }
                var side = new Vector3(-ax.z, 0f, ax.x);
                // the floor against the snow, and a place to stand inside
                const float cell = 0.25f; int roofed = 0, floorN = 0, shows = 0, high = 0; float sum = 0f, worst = -9f; Vector3 worstAt = b.center, inAt = b.center; float inBest = 1e9f; bool gotIn = false;
                var ends = new List<Vector2>(); // each floor cell: how far along the hull, how far over the snow
                for (float x = b.min.x; x <= b.max.x; x += cell) for (float z = b.min.z; z <= b.max.z; z += cell)
                {
                    float y = r.GroundY(x, z); float head = -1f;
                    foreach (var hit in Physics.RaycastAll(new Vector3(x, y + 0.7f, z), Vector3.up, 12f)) if (hit.collider.name == name && (head < 0f || hit.distance < head)) head = hit.distance;
                    if (head < 0f) continue; roofed++;
                    // the floor: the lowest up-facing face of this hull that has the hull over it, at ANY height (Checker: the 0.35 m limit hid floor in the air)
                    float top = -99f; var from = new Vector3(x, b.max.y + 1f, z); float left = b.size.y + 4f;
                    for (int k = 0; k < 16 && left > 0f && Physics.Raycast(from, Vector3.down, out var fh, left, ~0, QueryTriggerInteraction.Ignore); k++)
                    {
                        if (fh.collider.name == name && fh.normal.y > 0.8f) { bool under = false; foreach (var up in Physics.RaycastAll(fh.point + Vector3.up * 0.1f, Vector3.up, 12f)) if (up.collider.name == name) under = true; if (under) top = fh.point.y; }
                        left -= fh.distance + 0.02f; from = fh.point + Vector3.down * 0.02f;
                    }
                    if (top > -90f) { floorN++; float over = top - y; sum += over; ends.Add(new Vector2(Vector3.Dot(new Vector3(x, 0f, z) - Flat(b.center), ax), over)); if (over > 0f) shows++; if (over > 0.35f) high++; if (over > worst) { worst = over; worstAt = new Vector3(x, top, z); } }
                    bool free = true; foreach (var c in Physics.OverlapCapsule(new Vector3(x, y + 0.45f, z), new Vector3(x, y + 0.8f, z), 0.3f)) if (Mine(c)) free = false;
                    float d = (new Vector3(x, 0f, z) - Flat(b.center)).sqrMagnitude; if (free && head > 0.6f && d < inBest) { inBest = d; inAt = new Vector3(x, y, z); gotIn = true; }
                }
                { string key = name.Substring(5); Say($"  {name} leans {(r.HullTiltDeg.TryGetValue(key, out float td) ? td : 0f):0.0} degrees with the ground (the ground under it slopes {(r.HullSlopeDeg.TryGetValue(key, out float sd) ? sd : 0f):0.0}); the fit: {(r.HullFitNote.TryGetValue(key, out var fn) ? fn : "none")}"); }
                if (ends.Count > 0)
                {
                    float sMin = 1e9f, sMax = -1e9f; foreach (var v in ends) { sMin = Mathf.Min(sMin, v.x); sMax = Mathf.Max(sMax, v.x); }
                    float[] su = new float[2], hi = { -9f, -9f }; int[] n = new int[2];
                    foreach (var v in ends) { int k = v.x < sMin + 1.5f ? 0 : v.x > sMax - 1.5f ? 1 : -1; if (k < 0 || v.y > 1.0f) continue; su[k] += v.y; n[k]++; hi[k] = Mathf.Max(hi[k], v.y); }
                    float a0 = n[0] > 0 ? -su[0] / n[0] * 100f : 0f, a1 = n[1] > 0 ? -su[1] / n[1] * 100f : 0f;
                    Say($"  {name}: the floor's last 1.5 m at each end lies {a0:0} cm and {a1:0} cm under the snow on average (its highest bit there {-hi[0] * 100f:0} and {-hi[1] * 100f:0} cm under; ledges over 1 m left out)");
                    Check22(Mathf.Max(a0, a1) >= 10f && Mathf.Min(a0, a1) >= 0f, $"{name}: no end of the floor lies over the snow, and the lower end is 10 cm or more under it (the Lead: 10 to 30 cm)");
                }
                Say($"  {name}: {roofed * cell * cell:0.0} m2 under its roof; the floor was found under {floorN * cell * cell:0.0} m2 of that; it lies {(floorN > 0 ? -sum / floorN * 100f : 0f):0} cm under the snow on average; it stands OVER the snow on {shows * cell * cell:0.0} m2, more than 35 cm over on {high * cell * cell:0.0} m2 (highest {worst * 100f:0} cm over, at {worstAt.x:0.0}, {worstAt.z:0.0})");
                Check22(floorN > 0, $"{name}: the hull floor is there under the roof");
                // the stills
                Vector3 camOut = b.center + side * (b.extents.magnitude + 9f) + ax * 5f; camOut.y = r.GroundY(camOut.x, camOut.z) + 3.2f;
                Sh(name + "_outside", camOut, b.center, $"{name} from outside, noon, the weather not forced ({O.Snow.Weather.Kind})"); yield return null;
                float half = 0f; if (m) foreach (var cnr in new[] { b.min, b.max, new Vector3(b.min.x, 0f, b.max.z), new Vector3(b.max.x, 0f, b.min.z) }) half = Mathf.Max(half, Mathf.Abs(Vector3.Dot(Flat(cnr - b.center), ax)));
                foreach (var sgn in new[] { 1f, -1f }) { var c2 = b.center + ax * sgn * (half + 2.5f); c2.y = r.GroundY(c2.x, c2.z) + 1.5f; var look = b.center; look.y = r.GroundY(look.x, look.z) + 0.3f; Sh(name + (sgn > 0f ? "_into_end_a" : "_into_end_b"), c2, look, $"{name}: looking in from 2.5 m beyond its end, eye 1.5 m, at the floor in the middle"); yield return null; }
                axOf[name] = ax; midOf[name] = b.center; halfOf[name] = half;
                foreach (var sgn in new[] { 1f, -1f }) { var c3 = b.center + ax * sgn * (half + 25f); c3.y = r.GroundY(c3.x, c3.z) + 1.6f; Sh(name + (sgn > 0f ? "_end_a_25m" : "_end_b_25m"), c3, b.center, $"{name}: its end and the drift wedge from 25 m, eye 1.6 m (the Checker: do steep snow faces draw as grey rock?)"); yield return null; }
                if (gotIn) { var eyeAt = inAt + Vector3.up * 1.5f; Sh(name + "_inside", eyeAt, inAt + ax * 4f + Vector3.up * 0.3f, $"{name} from inside, eye 1.5 m over the snow, looking along the hull and down at the floor"); yield return null; }
                else Say($"  {name}: no free place under its roof for the inside still");
                if (shows > 0) { Sh(name + "_floor_patch", worstAt + Vector3.up * 1.6f + side * 0.6f, worstAt, $"{name}: where the floor stands highest over the snow, from 1.6 m above"); yield return null; }
            }
            // ---- the snow banks: a collider he can stand on, hit from outside ----
            int lowN = 0, banks = 0, solid = 0, topHit = 0, sideHit = 0, sideAll = 0; Collider tallest = null; float tallH = 0f; Vector3 tallTop = Vector3.zero;
            foreach (var t in r.CrashRoot.GetComponentsInChildren<Transform>())
            {
                if (t.name.StartsWith("BERM_")) banks++; var mc = t.GetComponent<MeshCollider>(); if (!mc || !(t.name.StartsWith("BERM_") || t.name.StartsWith("COL_"))) continue; solid++;
                // its highest point: lines from above on a 7 x 7 grid over its bounds
                var b = mc.bounds; bool th = false; RaycastHit hTop = default;
                for (int ix = 0; ix < 7; ix++) for (int iz = 0; iz < 7; iz++) { var from0 = new Vector3(Mathf.Lerp(b.min.x, b.max.x, (ix + 0.5f) / 7f), b.max.y + 3f, Mathf.Lerp(b.min.z, b.max.z, (iz + 0.5f) / 7f)); if (mc.Raycast(new Ray(from0, Vector3.down), out var hh, b.size.y + 6f) && (!th || hh.point.y - r.GroundY(hh.point.x, hh.point.z) > hTop.point.y - r.GroundY(hTop.point.x, hTop.point.z))) { th = true; hTop = hh; } }
                if (th) topHit++; else Say($"      {t.name}: no line from above hits it");
                float hOver = th ? hTop.point.y - r.GroundY(hTop.point.x, hTop.point.z) : 0f; // over the snow right under its top
                if (th && hOver > 0.3f) for (int a = 0; a < 8; a++) { var d = Quaternion.Euler(0f, a * 45f, 0f) * Vector3.forward; var from = hTop.point + d * (b.extents.magnitude + 2f); from.y = hTop.point.y - hOver * 0.6f; sideAll++; if (mc.Raycast(new Ray(from, -d), out _, b.extents.magnitude * 2f + 4f)) sideHit++; }
                bool roofed = false; if (th) foreach (var up in Physics.RaycastAll(hTop.point + Vector3.up * 0.1f, Vector3.up, 12f)) if (up.collider.name.StartsWith("HULL_")) roofed = true;
                if (th && !roofed && (hOver > tallH || !tallest)) { tallH = hOver; tallest = mc; tallTop = hTop.point; }
                if (th) lowN += hOver < 0.15f ? 1 : 0;
            }
            Say($"  snow banks: {banks} in the model, {solid} solid shapes; {lowN} of them rise less than 15 cm over the snow under their top (buried)");
            Check22(solid == 0 || topHit == solid, $"a line from above hits every solid bank ({topHit} of {solid})");
            Check22(solid == 0 || sideHit >= sideAll * 0.9f, $"a shot from outside, 8 ways round at 0.4 of its height, aimed under its top, hits the bank ({sideHit} of {sideAll}; a miss can be a line past a thin end)");
            if (tallest)
            {
                bool lands = Physics.CapsuleCast(tallTop + Vector3.up * 3.3f, tallTop + Vector3.up * 4.4f, 0.3f, Vector3.down, out var land, 8f, ~0, QueryTriggerInteraction.Ignore) && land.collider == tallest;
                Check22(lands, $"a body let fall from 3 m over {tallest.name} lands on it ({(lands ? "it stops on the bank" : "it does NOT stop on the bank")}; its top is {tallH:0.0} m over the snow beside it)");
                T.Player.Teleport(tallTop + Vector3.up * 0.3f, T.Player.Yaw); yield return Wait(2f); float sink = tallTop.y - pt.position.y;
                Check22(sink < 0.3f, $"set 0.3 m over the top of {tallest.name} and let go, he stands on it ({sink * 100f:0} cm under its top after 2 s; the top is {tallH:0.0} m over the snow)");
                var cam = tallTop + new Vector3(5f, 2.2f, 5f); Sh("bank_he_stands", cam, tallTop + Vector3.up * 0.8f, sink < 0.3f ? $"he stands on the snow bank {tallest.name}, {tallH:0.0} m over the snow" : $"the snow bank {tallest.name}. He is NOT on it: he fell {sink * 100f:0} cm under its top"); yield return null;
            }
            // ---- ART-BANK-1: steep snow faces (the ground's paint turns rock-grey from 36 degrees, seen beyond 8 to 22 m) ----
            {
                float all36 = 0f; var worst = new List<KeyValuePair<float, string>>();
                foreach (var mf in r.CrashRoot.GetComponentsInChildren<MeshFilter>()) { if (!mf.name.StartsWith("BERM_") || !mf.sharedMesh) continue; var v = mf.sharedMesh.vertices; var tr = mf.sharedMesh.triangles; var M = mf.transform.localToWorldMatrix; float a36 = 0f, steepest = 0f;
                    for (int k = 0; k < tr.Length; k += 3) { var n = Vector3.Cross(M.MultiplyPoint3x4(v[tr[k + 1]]) - M.MultiplyPoint3x4(v[tr[k]]), M.MultiplyPoint3x4(v[tr[k + 2]]) - M.MultiplyPoint3x4(v[tr[k]])); float ang = Vector3.Angle(n, Vector3.up); if (ang > 90f) ang = 180f - ang; if (ang > 36f) a36 += n.magnitude * 0.5f; steepest = Mathf.Max(steepest, ang); }
                    all36 += a36; if (a36 > 0.3f) worst.Add(new KeyValuePair<float, string>(a36, $"{mf.name} {a36:0.0} m2 (steepest {steepest:0} deg)")); }
                worst.Sort((a, b2) => b2.Key.CompareTo(a.Key)); string list = ""; for (int k = 0; k < worst.Count && k < 8; k++) list += (k > 0 ? "; " : "") + worst[k].Value;
                Say($"  FOR ART: snow faces steeper than 36 degrees after laying on the ground: {all36:0.0} m2 in all. {(list == "" ? "No bank has more than 0.3 m2" : "Most: " + list)}");
                Transform nb = null; foreach (var t in r.CrashRoot.GetComponentsInChildren<Transform>()) if (t.name == "BERM_NoseBank") nb = t;
                if (nb && nb.GetComponent<Renderer>() && midOf.ContainsKey("HULL_Nose")) { var c = nb.GetComponent<Renderer>().bounds.center; var d = Flat(c - midOf["HULL_Nose"]).normalized; var c3 = c + d * 25f; c3.y = r.GroundY(c3.x, c3.z) + 1.6f; Sh("nose_bank_25m", c3, c, "the nose bank from 25 m on its outer side, eye 1.6 m"); yield return null; }
            }
            // ---- the nose wedges against the game's own fire, his place and the wood pile ----
            if (r.HullNightLaid)
            {
                foreach (var kv in new[] { new KeyValuePair<string, Vector3>("the hull fire", r.HullFireAt), new KeyValuePair<string, Vector3>("his place by it", r.HullBodyAt), new KeyValuePair<string, Vector3>("the wood pile", r.PileAt) })
                {
                    float cover = 0f; string by = ""; foreach (var hit in Physics.RaycastAll(kv.Value + Vector3.up * 5f, Vector3.down, 12f, ~0, QueryTriggerInteraction.Ignore)) { string cn = hit.collider.name; if (!(cn.StartsWith("BERM_") || cn.StartsWith("COL_"))) continue; float c = hit.point.y - r.GroundY(kv.Value.x, kv.Value.z); if (c > cover) { cover = c; by = cn; } }
                    Check22(cover < 0.05f, $"{kv.Key} (in {r.HullPart}) is not under a snow bank or wedge ({(cover < 0.05f ? "free" : $"{cover * 100f:0} cm of {by} over it")})");
                }
                var body = r.HullBodyAt; var fAt = r.HullFireAt; var back = Flat(body - fAt).normalized;
                Sh("inside_by_fire", body + back * 0.5f + Vector3.up * 1.6f, fAt + Vector3.up * 0.3f, $"inside {r.HullPart} by the game's own fire, noon"); yield return null;
                if (midOf.TryGetValue(r.HullPart, out var hm)) { var c = hm + new Vector3(-axOf[r.HullPart].z, 0f, axOf[r.HullPart].x) * 30f; c.y = r.GroundY(c.x, c.z) + 5f; Sh("site_outside", c, hm, $"the crash site from 30 m, {r.HullPart} in the middle, noon, the weather not forced ({O.Snow.Weather.Kind})"); yield return null; }
                // the Lead: dark inside is wanted; one fire inside must light the walls enough to see the door ends
                O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 23f)); yield return Wait(6f); forced = "FORCED: the hour is set to 23:00. ";
                int lit = 0; foreach (var w in r.HullFireWood) if (w != null && w.AnyBurning) lit++;
                Say($"  night, 23:00 SET: {lit} of {r.HullFireWood.Count} pieces of the hull fire burn. Whether the door ends can be seen is judged by eye on the three night stills, not measured");
                Sh("night_by_fire", body + back * 0.5f + Vector3.up * 1.6f, fAt + Vector3.up * 0.3f, $"inside {r.HullPart} by its fire at night"); yield return null;
                if (axOf.TryGetValue(r.HullPart, out var hax)) foreach (var sgn in new[] { 1f, -1f }) { Sh(sgn > 0f ? "night_to_end_a" : "night_to_end_b", body + Vector3.up * 1.5f, new Vector3(hm.x, body.y + 1.2f, hm.z) + hax * sgn * halfOf[r.HullPart], $"from his place by the fire toward the hull's end, night: can the door end be seen?"); yield return null; }
            }
            else Say("  the hull fire is not laid (" + r.HullNightNote + "): no fire stills");
            Say("  NOT done by the bot: walking up a bank and climbing it by the keys");
            Say($"RESULT cw27 seed {T.Seed}: {(fails22 == 0 ? "PASS" : fails22 + " FAILED")}"); Done(fails22 == 0 ? 0 : 1);
        }
    }
}
