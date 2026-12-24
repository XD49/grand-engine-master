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
                    if (top > -90f) { floorN++; float over = top - y; sum += over; if (over > 0f) shows++; if (over > 0.35f) high++; if (over > worst) { worst = over; worstAt = new Vector3(x, top, z); } }
                    bool free = true; foreach (var c in Physics.OverlapCapsule(new Vector3(x, y + 0.45f, z), new Vector3(x, y + 0.8f, z), 0.3f)) if (Mine(c)) free = false;
                    float d = (new Vector3(x, 0f, z) - Flat(b.center)).sqrMagnitude; if (free && head > 0.6f && d < inBest) { inBest = d; inAt = new Vector3(x, y, z); gotIn = true; }
                }
                Say($"  {name}: {roofed * cell * cell:0.0} m2 under its roof; the floor was found under {floorN * cell * cell:0.0} m2 of that; it lies {(floorN > 0 ? -sum / floorN * 100f : 0f):0} cm under the snow on average; it stands OVER the snow on {shows * cell * cell:0.0} m2, more than 35 cm over on {high * cell * cell:0.0} m2 (highest {worst * 100f:0} cm over, at {worstAt.x:0.0}, {worstAt.z:0.0})");
                Check22(floorN > 0, $"{name}: the hull floor is there under the roof");
                // the stills
                Vector3 camOut = b.center + side * (b.extents.magnitude + 9f) + ax * 5f; camOut.y = r.GroundY(camOut.x, camOut.z) + 3.2f;
                Shot(name + "_outside", camOut, b.center, $"{name} from outside, noon, the weather not forced ({O.Snow.Weather.Kind})"); yield return null;
                float half = 0f; if (m) foreach (var cnr in new[] { b.min, b.max, new Vector3(b.min.x, 0f, b.max.z), new Vector3(b.max.x, 0f, b.min.z) }) half = Mathf.Max(half, Mathf.Abs(Vector3.Dot(Flat(cnr - b.center), ax)));
                foreach (var sgn in new[] { 1f, -1f }) { var c2 = b.center + ax * sgn * (half + 2.5f); c2.y = r.GroundY(c2.x, c2.z) + 1.5f; var look = b.center; look.y = r.GroundY(look.x, look.z) + 0.3f; Shot(name + (sgn > 0f ? "_into_end_a" : "_into_end_b"), c2, look, $"{name}: looking in from 2.5 m beyond its end, eye 1.5 m, at the floor in the middle"); yield return null; }
                if (gotIn) { var eyeAt = inAt + Vector3.up * 1.5f; Shot(name + "_inside", eyeAt, inAt + ax * 4f + Vector3.up * 0.3f, $"{name} from inside, eye 1.5 m over the snow, looking along the hull and down at the floor"); yield return null; }
                else Say($"  {name}: no free place under its roof for the inside still");
                if (shows > 0) { Shot(name + "_floor_patch", worstAt + Vector3.up * 1.6f + side * 0.6f, worstAt, $"{name}: where the floor stands highest over the snow, from 1.6 m above"); yield return null; }
            }
            // ---- the snow banks: a collider he can stand on, hit from outside ----
            int banks = 0, solid = 0, topHit = 0, sideHit = 0, sideAll = 0; Collider tallest = null; float tallH = 0f; Vector3 tallTop = Vector3.zero;
            foreach (var t in r.CrashRoot.GetComponentsInChildren<Transform>())
            {
                if (!t.name.StartsWith("BERM_")) continue; banks++; var mc = t.GetComponent<MeshCollider>(); if (!mc) continue; solid++;
                var b = mc.bounds; bool th = mc.Raycast(new Ray(b.center + Vector3.up * (b.extents.y + 3f), Vector3.down), out var hTop, b.size.y + 6f); if (th) topHit++;
                for (int a = 0; a < 8; a++) { var d = Quaternion.Euler(0f, a * 45f, 0f) * Vector3.forward; var from = b.center + d * (b.extents.magnitude + 2f); from.y = b.min.y + b.size.y * 0.5f; sideAll++; if (mc.Raycast(new Ray(from, -d), out _, b.extents.magnitude * 2f + 4f)) sideHit++; }
                if (th) { float h = hTop.point.y - r.GroundY(hTop.point.x + b.extents.x + 1.5f, hTop.point.z); if (h > tallH || !tallest) { tallH = h; tallest = mc; tallTop = hTop.point; } }
            }
            Say($"  snow banks: {banks} in the model, {solid} with a collider (the others are look only)");
            Check22(solid == 0 || topHit == solid, $"a line from above hits every solid bank ({topHit} of {solid})");
            Check22(solid == 0 || sideHit >= sideAll * 0.9f, $"a shot from outside, 8 ways round at half height, hits the bank ({sideHit} of {sideAll}; a miss can be a line past a thin end)");
            if (tallest)
            {
                bool lands = Physics.CapsuleCast(tallTop + Vector3.up * 3.3f, tallTop + Vector3.up * 4.4f, 0.3f, Vector3.down, out var land, 8f, ~0, QueryTriggerInteraction.Ignore) && land.collider == tallest;
                Check22(lands, $"a body let fall from 3 m over {tallest.name} lands on it ({(lands ? "it stops on the bank" : "it does NOT stop on the bank")}; its top is {tallH:0.0} m over the snow beside it)");
                O.Move.Place(tallTop + Vector3.up * 0.05f, 0f); yield return Wait(2f); float sink = tallTop.y - pt.position.y;
                Say($"      he was set on its top with the bot's own placing and is {sink * 100f:0} cm under the top after 2 s (the placing puts him on the snow, so this may be the bot and not the bank)");
                var cam = tallTop + new Vector3(6f, 2.5f, 6f); Shot("bank_solid", cam, tallTop, sink < 0.3f ? $"he stands on the snow bank {tallest.name}" : $"the solid snow bank {tallest.name}. He is NOT on it: the bot's placing left him {sink * 100f:0} cm under its top"); yield return null;
            }
            Say("  NOT done by the bot: walking up a bank and climbing it by the keys");
            Say($"RESULT cw27 seed {T.Seed}: {(fails22 == 0 ? "PASS" : fails22 + " FAILED")}"); Done(fails22 == 0 ? 0 : 1);
        }
    }
}
