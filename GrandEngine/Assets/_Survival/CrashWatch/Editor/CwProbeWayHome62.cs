using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.CrashWatch.EditorTools
{
    // -cw60home with CW62=1: OFFICE-WAY-HOME-1 rework (the Lead 12-26). Test code only; no game code changed.
    //   CW62_HOLD=1 (default) / 0: the one switch for the hold. With it, his warmth and health are set to 100 every frame during the lines and the seed 1 extras
    //   (FORCED, printed on every line). The scan, the map and the 20:00 still are always WITHOUT the hold.
    //   Seed 1 extras: the E way home by the grid (slanting across the face) and by the gap open straight up (z -108..-110); the two steps E and W
    //   (what they are, heights, W and Space); the face followed north and south row by row (1 m rows, 0.25 m steps, westward).
    public static partial class CwProbe
    {
        static bool Rw62 => System.Environment.GetEnvironmentVariable("CW62") == "1";
        static bool Hold62on => System.Environment.GetEnvironmentVariable("CW62_HOLD") != "0";
        static bool hold62;
        // the mended step rule (the Lead 12-26, d): he walked over both steps the grid refused (seed 1 E and W, W alone, 3 of 3 with Space too), so the grid
        // keeps only the game's own refusal: MoveBody's slope reading over 0.75 m at the 50 deg cap. CW62_STEP=old keeps the one-cell step test as well.
        static bool StepMend62 => Rw62 && System.Environment.GetEnvironmentVariable("CW62_STEP") != "old";
        static bool GridOnly62 => Rw62 && (System.Environment.GetEnvironmentVariable("CW62_GRIDONLY") == "1" || Sample62);
        // CW62_SAMPLE=1 (the Lead 12-26, option b): grid only, then WITH the hold: the back-out at every place he was held in the rework runs, and on seed 1
        // the face rows named in CW62_ROWS (z list) only. After every stop: S held 2 s, then W (the mouse turned) back the way he came; 3 m away = came free.
        static bool Sample62 => Rw62 && System.Environment.GetEnvironmentVariable("CW62_SAMPLE") == "1";
        static bool free62;
        // after a stop: S held 2 s facing the way he was going, then W (the mouse turned) back the way he came, toward a point 8 m back from the stop;
        // the furthest he gets from the stop counts; 3 m or more = he came free. `back` is a point on the way he came.
        static IEnumerator Free62(string what, Vector3 back)
        {
            var pl = T.Player.transform; var p0 = pl.position; var dir = Flat(back - p0).normalized; var away = p0 + dir * 8f; float far = 0f;
            yield return GateInput.LookAt(T.Camera, pl.position - dir * 5f + Vector3.up * 1.2f, 0.6f, 200);
            GateInput.Hold(Key.S, true); float t = Time.time; while (Time.time - t < 2f) { far = Mathf.Max(far, Flat(pl.position - p0).magnitude); yield return null; }
            GateInput.Hold(Key.S, false); yield return Seconds(0.3f);
            float sBack = Flat(pl.position - p0).magnitude;
            t = Time.time; go30Ok = false; var cam = T.Camera;
            while (Time.time - t < 10f && Flat(away - pl.position).magnitude > 0.6f)
            {
                Aim30(cam, new Vector3(away.x, pl.position.y + 1.2f, away.z), 30f); GateInput.Hold(Key.W, true);
                far = Mathf.Max(far, Flat(pl.position - p0).magnitude); yield return null;
            }
            GateInput.Hold(Key.W, false); yield return Seconds(0.3f); far = Mathf.Max(far, Flat(pl.position - p0).magnitude);
            free62 = far >= 3f;
            Say($"  {what} BACK OUT: S held 2 s (facing the way he was going): {sBack:0.00} m from where he stopped; then W toward ({away.x:0.0}, {away.z:0.0}) (8 m back the way he came), the mouse turned to it, no jump, up to 10 s: now at ({pl.position.x:0.0}, {pl.position.z:0.0}), {Flat(pl.position - p0).magnitude:0.00} m; the furthest from where he stopped {far:0.00} m -> {(free62 ? "dead end, came free" : "HELD, did not come free")}");
        }
        // the places he was held in the rework runs (591b02bac): (what, where he was held, the point he was going to)
        static IEnumerator BackOut62(int seed)
        {
            var list = seed == 1 ? new[] { ("seed 1 E back (the face)", new Vector3(22.4f, 0, -157.9f), new Vector3(20.2f, 0, -157.6f)), ("seed 1 NW back (the nose pinch)", new Vector3(-23.3f, 0, -151.6f), new Vector3(-22.8f, 0, -152.8f)), ("seed 1 W back (the nose pinch)", new Vector3(-24.1f, 0, -152.7f), new Vector3(-22.8f, 0, -153.6f)) }
                     : seed == 2 ? new[] { ("seed 2 SE out", new Vector3(50.0f, 0, -132.3f), new Vector3(50.9f, 0, -131.7f)) }
                     : new[] { ("seed 3 NE out (the nose)", new Vector3(38.5f, 0, -106.6f), new Vector3(39.5f, 0, -107.2f)), ("seed 3 N back (the nose)", new Vector3(34.8f, 0, -104.6f), new Vector3(36.0f, 0, -105.7f)) };
            var pl = T.Player.transform; int k = 0;
            foreach (var (what, held, to) in list)
            {
                k++; var dir = Flat(to - held).normalized; var start = held - dir * 3f; var far = to + dir * 1.5f;
                yield return Place62(start, $"{what}: 3 m before where he was held, on the way he came"); pl = T.Player.transform;
                yield return GateInput.LookAt(T.Camera, far + Vector3.up * (CrashWatchRig.I.StandY(far.x, far.z) + 1.2f), 0.8f, 200);
                yield return Straight62(far, 0.5f, 10f); bool past = go30Ok || Vector3.Dot(Flat(pl.position - held), dir) > 1.0f;
                var st = pl.position;
                Say($"  HOLD {what}: held there in the rework at ({held.x:0.0}, {held.z:0.0}); now W held toward ({far.x:0.0}, {far.z:0.0}) for up to 10 s: {(past ? "GOT PAST this time" : "stopped")} at ({st.x:0.0}, {st.z:0.0}), {Flat(st - held).magnitude:0.0} m from the place in the rework; {Slope60(pl)}");
                yield return Snap55($"hold{k}_stop", $"{what}: where he stopped (W held toward ({far.x:0.0}, {far.z:0.0})); FORCED: placed, warmth and health held");
                if (!past) { yield return Free62($"HOLD {what}", start); yield return Snap55($"hold{k}_after", $"{what}: after S 2 s and W back the way he came ({(free62 ? "came free" : "HELD")}); FORCED: placed, warmth and health held"); }
            }
        }
        static void SetHold62(bool on)
        {
            hold62 = on; UnityEditor.EditorApplication.update -= Hold62; if (on) UnityEditor.EditorApplication.update += Hold62;
            sayPre = on ? "[FORCED (machines removed, warmth and health held)] " : "[FORCED: machines removed; warmth and health NOT held] ";
            Say(on ? "  THE HOLD ON from here: FORCED (machines removed, warmth and health held at 100 every frame)" : "  the hold OFF: only the machines removed");
        }
        static void Hold62()
        {
            if (!UnityEditor.EditorApplication.isPlaying) { UnityEditor.EditorApplication.update -= Hold62; return; }
            if (!hold62) return; var cb = cb30 ? cb30 : Object.FindAnyObjectByType<ColdBody>(); if (cb) { cb.Warmth = 100f; cb.Health = 100f; }
        }
        static string Cap62(float deg) => deg >= Cap60 ? $" (AT OR OVER the {Cap60:0} deg cap)" : deg >= 45f ? " (close to the cap: 45-50 deg)" : "";

        // the steepest reading along a grid way (the game's reading in the step's direction), and the steepest fall line of the cells it crosses
        static string Steepest62(List<int> p)
        {
            if (p == null || p.Count < 2) return "no way";
            float along = -90f, fall = 0f; Vector3 aAt = Vector3.zero, fAt = Vector3.zero;
            for (int k = 1; k < p.Count; k++)
            {
                int a = p[k - 1], i = a % N60, j = a / N60, d = Dir8(a, p[k]);
                float s = Steep60(i, j, d); if (s > along) { along = s; aAt = W60(a); }
                for (int q = 0; q < 8; q++) { float f = Steep60(i, j, q); if (f > fall) { fall = f; fAt = W60(a); } }
            }
            string slant = fall >= Cap60 && along < Cap60 ? " -> GRID ONLY, SLANTING ACROSS THE FACE (the cells it crosses hold a face of the cap; the way goes across it under the cap)" : "";
            return $"{along:0} deg along the way at ({aAt.x:0.0}, {aAt.z:0.0}){Cap62(along)}; the steepest fall line it crosses {fall:0} deg at ({fAt.x:0.0}, {fAt.z:0.0}){slant}; {Len60(p):0.0} m";
        }

        // what is in his view at the still: lights, and things named like a fire, a beam or a light, and anything drawn more than 8 m over the ground under it
        static void Sky62(Camera cam)
        {
            if (!cam) { Say("  SKY: no camera"); return; }
            var r = CrashWatchRig.I; var eye = cam.transform.position; var planes = GeometryUtility.CalculateFrustumPlanes(cam); int n = 0;
            var sun = RenderSettings.sun; Say($"  SKY at the still: the sun light {(sun ? $"'{sun.name}' on {sun.enabled && sun.gameObject.activeInHierarchy}, intensity {sun.intensity:0.00}, pointing {sun.transform.forward}" : "none")}; ambient {RenderSettings.ambientLight}; fog {RenderSettings.fog} {RenderSettings.fogDensity:0.0000}");
            foreach (var l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
            {
                if (!l.enabled || !l.gameObject.activeInHierarchy) continue; var sp = cam.WorldToViewportPoint(l.transform.position); bool inV = sp.z > 0 && sp.x >= 0 && sp.x <= 1 && sp.y >= 0 && sp.y <= 1;
                if (!inV && l.type != LightType.Directional) continue; if (n++ > 30) break;
                float gy = r ? r.StandY(l.transform.position.x, l.transform.position.z) : 0f;
                Say($"  SKY light '{l.name}' (parent '{(l.transform.parent ? l.transform.parent.name : "-")}'), {l.type}, intensity {l.intensity:0.00}, range {l.range:0}; at ({l.transform.position.x:0.0}, {l.transform.position.y:0.0}, {l.transform.position.z:0.0}), {l.transform.position.y - gy:0.0} m over the ground under it; on screen ({sp.x:0.00}, {sp.y:0.00}) {(inV ? "IN VIEW" : "not in view")}, {(l.transform.position - eye).magnitude:0} m from his eye");
            }
            string[] keys = { "fire", "flame", "beam", "glow", "flare", "light", "sun", "moon", "star", "ember", "spark", "smoke", "sky", "drop" };
            foreach (var rd in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None))
            {
                if (!rd.enabled || !rd.gameObject.activeInHierarchy || !GeometryUtility.TestPlanesAABB(planes, rd.bounds)) continue;
                var b = rd.bounds; float gy = r ? r.StandY(b.center.x, b.center.z) : 0f; string nm = rd.name.ToLowerInvariant();
                bool named = keys.Any(k => nm.Contains(k)) || (rd.sharedMaterial && keys.Any(k => rd.sharedMaterial.name.ToLowerInvariant().Contains(k)));
                bool high = b.min.y - gy > 8f;
                if (!named && !high) continue; if (n++ > 60) { Say("  SKY: more than 60; the rest not listed"); break; }
                var sp = cam.WorldToViewportPoint(b.center);
                Say($"  SKY drawn '{rd.name}' (parent '{(rd.transform.parent ? rd.transform.parent.name : "-")}', {rd.GetType().Name}, material '{(rd.sharedMaterial ? rd.sharedMaterial.name : "-")}'): middle ({b.center.x:0.0}, {b.center.y:0.0}, {b.center.z:0.0}), size ({b.size.x:0.0}, {b.size.y:0.0}, {b.size.z:0.0}); its bottom {b.min.y - gy:0.0} m over the ground under its middle; on screen ({sp.x:0.00}, {sp.y:0.00}), {(b.center - eye).magnitude:0} m from his eye{(high ? "; HIGH" : "")}");
            }
        }

        static IEnumerator Place62(Vector3 at, string why)
        {
            var pl = T.Player.transform; var cc = pl.GetComponent<CharacterController>(); var r = CrashWatchRig.I;
            var p = new Vector3(at.x, r.StandY(at.x, at.z) + 0.1f, at.z); if (cc) cc.enabled = false; pl.position = p; if (cc) cc.enabled = true;
            Say($"  FORCED: placed at ({p.x:0.0}, {p.y:0.00}, {p.z:0.0}) ({why})"); yield return Seconds(0.6f);
        }
        // W held toward a point, the mouse turned to it every 0.25 s; no way round, no jump. true = he got there
        static IEnumerator Straight62(Vector3 to, float within, float maxS, bool spaceNear = false)
        {
            var pl = T.Player.transform; var cam = T.Camera; float t0 = Time.time; bool spaced = false; go30Ok = false;
            while (Time.time - t0 < maxS)
            {
                var me = pl.position; float dist = Flat(to - me).magnitude; if (dist < within) { go30Ok = true; break; }
                Aim30(cam, new Vector3(to.x, me.y + 1.2f, to.z), 30f); GateInput.Hold(Key.W, true);
                if (spaceNear && !spaced && dist < 2.7f) { spaced = true; yield return GateInput.Tap(Key.Space); }
                yield return null;
            }
            GateInput.Hold(Key.W, false); yield return Seconds(0.3f);
        }

        static IEnumerator Extras62(List<(string name, List<int> outP, List<int> homeP)> lines, Vector3 hb)
        {
            var r = CrashWatchRig.I; var pl = T.Player.transform;
            Say("  ===== SEED 1 EXTRAS (with the hold) =====");
            // ---- c) the E way home: the grid's way (slanting across the face) and the way through the gap open straight up ----
            var E = lines[0]; if (E.outP == null) { Say("  E: no way out on the grid"); }
            else
            {
                int end = E.outP[E.outP.Count - 1]; var ew = W60(end);
                Say($"  EXTRA E GRID WAY HOME from the E end ({ew.x:0.0}, {ew.z:0.0}): {Steepest62(E.homeP)}");
                // the gap: rows z -106..-112 (0.25 m) whose straight crossing westward from x 30 to x 14 the grid lets
                var open = new List<float>();
                for (float z = -106f; z >= -112.01f; z -= C60)
                {
                    int a = Cell60(new Vector3(30f, 0f, z)); bool ok = a >= 0 && k60[a] == 0; float worst = 0f;
                    for (float x = 30f; ok && x > 14f; x -= C60) { int c = Cell60(new Vector3(x, 0f, z)); if (!Step60(c, 4, out int b, out _)) ok = false; worst = Mathf.Max(worst, Steep60(c % N60, c / N60, 4)); }
                    Say($"  EXTRA E GAP row z {z:0.00}: straight west from x 30 to 14 {(ok ? "OPEN" : "refused")}; the steepest reading going west {worst:0} deg{Cap62(worst)}");
                    if (ok) open.Add(z);
                }
                if (open.Count == 0) Say("  EXTRA E GAP: NO row in z -106..-112 is open straight west on the grid");
                else
                {
                    float gz = open.OrderBy(z => Mathf.Abs(z + 109f)).First(); int gE = Cell60(new Vector3(30f, 0f, gz)), gW = Cell60(new Vector3(14f, 0f, gz));
                    Out60(end, out var dE, out var pE);
                    if (float.IsInfinity(dE[gE]) || float.IsInfinity(dHome60[gW])) Say($"  EXTRA E GAP z {gz:0.00}: the grid has no way from the E end to the gap ({!float.IsInfinity(dE[gE])}) or from the gap home ({!float.IsInfinity(dHome60[gW])})");
                    else
                    {
                        var way = PathOut60(gE, pE); for (float x = 30f - C60; x >= 14f - 0.01f; x -= C60) way.Add(Cell60(new Vector3(x, 0f, gz)));
                        var hm = PathHome60(gW, nHome60); way.AddRange(hm.Skip(1));
                        Say($"  EXTRA E GAP WAY HOME: from the E end to the gap at z {gz:0.00} ({dE[gE]:0.0} m), straight west through it (16.0 m), then the grid home ({dHome60[gW]:0.0} m): {Steepest62(way)}");
                        foreach (var (nm, w) in new[] { ("the grid's way (slanting across the face)", E.homeP), ($"the gap at z {gz:0.00}", way) })
                        {
                            if (w == null) continue;
                            yield return Fresh60($"E way home: {nm}"); pl = T.Player.transform;
                            int c0 = Near60(pl.position, dHome60, 2f); if (Flat(pl.position - hb).magnitude > 1.5f && c0 >= 0) yield return Walk60(Points60(PathHome60(c0, nHome60)), 240f);
                            yield return Walk60(Points60(E.outP), 150f); Say($"  EXTRA E ({nm}) OUT to the E end: {(go30Ok ? "there" : "NOT there: " + held60)}, {walkM60:0.0} m in {walkS60:0} s");
                            int k0 = 0; float bd = 1e9f; for (int k = 0; k < w.Count; k++) { float dd = Flat(W60(w[k]) - pl.position).magnitude; if (dd < bd) { bd = dd; k0 = k; } }
                            yield return Walk60(Points60(w.Skip(k0).ToList()), 300f);
                            Say($"  EXTRA E ({nm}) HOME: {(go30Ok ? "HOME" : "NOT home: " + held60)}; walked {walkM60:0.0} m in {walkS60:0} s; the steepest by his walk {upMax60:0.0} deg at ({upAt60.x:0.0}, {upAt60.z:0.0}){Cap62(upMax60)}; now {Flat(pl.position - hb).magnitude:0.0} m from his hull place");
                            yield return Snap55($"extra_E_{(w == E.homeP ? "grid" : "gap")}_end", $"seed 1 E way home, {nm}: where the walk ended ({(go30Ok ? "home" : "not home")}); FORCED (machines removed, warmth and health held)");
                        }
                    }
                }
            }
            // ---- the two steps (E: the grid refuses (24.4, -157.6); W: (-34.3, -155.8)) ----
            foreach (var (nm, at) in new[] { ("E", new Vector3(24.4f, 0f, -157.6f)), ("W", new Vector3(-34.3f, 0f, -155.8f)) })
            {
                float hW = r.StandY(at.x - 0.5f, at.z), hE = r.StandY(at.x + 0.5f, at.z); var up = hW > hE ? Vector3.left : Vector3.right;
                string Col(Vector3 p) { var o = new Vector3(p.x, r.StandY(p.x, p.z) + 3f, p.z); return Physics.Raycast(o, Vector3.down, out var h, 8f, ~0, QueryTriggerInteraction.Ignore) ? $"'{h.collider.name}' (parent '{(h.collider.transform.parent ? h.collider.transform.parent.name : "-")}', {h.collider.GetType().Name}) at {h.point.y:0.00}" : "nothing"; }
                var hs = string.Join(", ", new[] { -1.5f, -1f, -0.5f, -0.25f, 0f, 0.25f, 0.5f, 1f, 1.5f }.Select(s => $"{s:+0.00;-0.00;0} m {r.StandY(at.x + up.x * s, at.z):0.00}"));
                Say($"  EXTRA STEP {nm} at ({at.x:0.0}, {at.z:0.0}): going {(up.x < 0 ? "west" : "east")} is up; the ground (StandY) along that way: {hs}; under the low side (-0.5 m): {Col(at - up * 0.5f)}; under the step: {Col(at)}; under the high side (+0.5 m): {Col(at + up * 0.5f)}");
                Say($"  EXTRA STEP {nm}: the grid's reading here going up: one cell {r.StandY(at.x + up.x * 0.125f, at.z) - r.StandY(at.x - up.x * 0.125f, at.z):0.00} m in 0.25 m; the game's slope reading (0.75 m) {Steep60(Cell60(at) % N60, Cell60(at) / N60, up.x < 0 ? 4 : 0):0} deg");
                var low = at - up * 2.5f; var high = at + up * 1.5f;
                yield return Place62(low, $"step {nm}: 2.5 m on the low side"); yield return GateInput.LookAt(T.Camera, high + Vector3.up * 1.2f, 1.0f, 200);
                yield return Straight62(high, 0.6f, 6f);
                bool over = Vector3.Dot(Flat(pl.position - at), up) > 0.5f;
                Say($"  EXTRA STEP {nm} W ONLY (6 s): {(over ? "WALKED OVER" : "NOT over")}; he is at ({pl.position.x:0.0}, {pl.position.z:0.0}), {Vector3.Dot(Flat(pl.position - at), up):+0.00;-0.00} m past the step; {Slope60(pl)}");
                yield return Snap55($"step_{nm}", $"seed 1 the step {nm} at ({at.x:0.0}, {at.z:0.0}): after W held 6 s toward it from 2.5 m on the low side ({(over ? "walked over" : "not over")}); FORCED: placed, warmth and health held");
                for (int k = 1; k <= 3; k++)
                {
                    yield return Place62(low, $"step {nm}, Space try {k}"); yield return GateInput.LookAt(T.Camera, high + Vector3.up * 1.2f, 1.0f, 200);
                    yield return Straight62(high, 0.6f, 6f, true);
                    bool ov = Vector3.Dot(Flat(pl.position - at), up) > 0.5f;
                    Say($"  EXTRA STEP {nm} W + SPACE try {k} (Space at 2.7 m from the far point, about 1.2 m before the step): {(ov ? "OVER" : "NOT over")}; {Vector3.Dot(Flat(pl.position - at), up):+0.00;-0.00} m past the step");
                    if (k == 1) yield return Snap55($"step_{nm}_space", $"seed 1 the step {nm}: W held and Space, try 1 ({(ov ? "over" : "not over")}); FORCED: placed, warmth and health held");
                }
            }
            yield return FaceRows62();
        }

        // ---- the face east of camp, row by row (1 m), followed north and south until it ends ----
        static IEnumerator FaceRows62()
        {
            var r = CrashWatchRig.I; var rows = new List<(float z, float xf, float steep, bool open, string why, float top)>();
            Say($"  FACE: the step rule {(StepMend62 ? "MENDED (the game's slope reading over 0.75 m only)" : "old (with the one-cell step test)")}");
            float H(float x, float z) => r.StandY(x, z);
            float SteepW(float x, float z) => Mathf.Max(Mathf.Atan2(H(x - 0.75f, z) - H(x + 0.75f, z), 1.5f), Mathf.Atan2(H(x - 0.75f, z) - H(x, z), 0.75f)) * Mathf.Rad2Deg;
            (float xf, float st) Find(float z, float xc)
            {
                float best = -90f, bx = xc; for (float x = xc - 12f; x <= xc + 12f; x += C60) { float s = SteepW(x, z); if (s > best) { best = s; bx = x; } }
                return (bx, best);
            }
            (bool open, string why) Row(float z, float xf)
            {
                for (float x = xf + 6f; x > xf - 6f; x -= C60)
                {
                    float rise = H(x - C60, z) - H(x, z), s = SteepW(x, z);
                    if (!StepMend62 && rise > 0.30f && Mathf.Atan2(rise, C60) * Mathf.Rad2Deg >= Cap60) return (false, $"a step up of {rise:0.00} m at x {x:0.00}");
                    if (rise > -0.02f && s >= Cap60) return (false, $"{s:0} deg going up at x {x:0.00}");
                }
                return (true, "");
            }
            int t = 0;
            foreach (int dirZ in new[] { +1, -1 })
            {
                float xc = 21.5f, z = -150f; int weak = 0;
                for (int k = 0; k < 400; k++, z += dirZ)
                {
                    var (xf, st) = Find(z, xc); if (st >= 35f) { xc = xf; weak = 0; } else weak++;
                    var (op, why) = Row(z, xf);
                    if (dirZ < 0 || k > 0) rows.Add((z, xf, st, op, why, H(xf - 4f, z) - H(xf + 4f, z)));
                    if (weak >= 5) { Say($"  FACE {(dirZ > 0 ? "NORTH" : "SOUTH")}: the face ENDS: no reading of 35 deg or more for 5 rows to z {z:0}"); break; }
                    if (++t % 20 == 0) yield return null;
                }
            }
            rows = rows.OrderByDescending(q => q.z).ToList();
            foreach (var q in rows) Say($"  FACE ROW z {q.z:0}: the face at x {q.xf:0.00}, the steepest reading going west {q.steep:0} deg{Cap62(q.steep)}; it rises {q.top:0.0} m over 8 m; straight west {(q.open ? "OPEN" : "refused: " + q.why)}");
            var openRows = rows.Where(q => q.open && q.steep >= 35f).ToList();
            var outside = openRows.Where(q => q.z > -100f || q.z < -200f).ToList();
            Say($"  FACE: rows {rows.Count} from z {rows.First().z:0} to z {rows.Last().z:0}; open rows (a reading of 35 deg or more and straight west open) {openRows.Count}: {string.Join(", ", openRows.Select(q => q.z.ToString("0")))}; of them north of -100 or south of -200: {outside.Count}");
            var only = (System.Environment.GetEnvironmentVariable("CW62_ROWS") ?? "").Split(new[] { ',', ' ' }, System.StringSplitOptions.RemoveEmptyEntries).Select(float.Parse).ToList();
            if (only.Count > 0) foreach (var z in only.Where(z => !openRows.Any(q => Mathf.Approximately(q.z, z)))) Say($"  FACE: the named row z {z:0} is NOT open by the grid");
            var walk = only.Count > 0 ? openRows.Where(q => only.Any(z => Mathf.Approximately(q.z, z))).ToList() : openRows.Count <= 40 ? openRows : outside.Count <= 40 ? outside : null;
            if (only.Count > 0) Say($"  FACE: the Lead's sample: {walk.Count} rows: {string.Join(", ", walk.Select(q => q.z.ToString("0")))}; the other {openRows.Count - walk.Count} open rows: open by the grid, not walked");
            if (walk == null) { Say("  FACE: more than 40 open rows: NOT walked (the count and the list go to the Lead first)"); yield break; }
            var pl = T.Player.transform; int over = 0;
            var done = new HashSet<float>();
            for (int wi = 0; wi < walk.Count; wi++)
            {
                var q = walk[wi]; if (!done.Add(q.z)) continue;
                yield return Place62(new Vector3(q.xf + 6f, 0f, q.z), $"the foot of face row z {q.z:0}, 6 m east of the face");
                var to = new Vector3(q.xf - 6f, 0f, q.z); yield return GateInput.LookAt(T.Camera, to + Vector3.up * (H(to.x, to.z) + 1.2f - pl.position.y + pl.position.y), 1.0f, 200);
                float y0 = pl.position.y; yield return Straight62(to, 0.6f, 25f); bool ok = go30Ok; if (ok) over++;
                Say($"  FACE WALK z {q.z:0} (the grid's steepest reading going west {q.steep:0} deg{Cap62(q.steep)}): W held west (the mouse on the row's far point, no way round, no jump): {(ok ? "OVER the face" : $"NOT over: stopped at ({pl.position.x:0.00}, {pl.position.z:0.00}), {pl.position.x - q.xf:+0.00;-0.00} m from the face")}; {pl.position.y - y0:+0.00;-0.00} m up; off the row by {pl.position.z - q.z:+0.00;-0.00} m; {Slope60(pl)}");
                if (!ok && Sample62)
                {
                    yield return Free62($"FACE WALK z {q.z:0}", new Vector3(q.xf + 6f, 0f, q.z));
                    if (!free62) foreach (var nz in new[] { q.z + 1f, q.z - 1f }) { var nb = openRows.FirstOrDefault(o => Mathf.Approximately(o.z, nz)); if (nb.xf != 0f && !done.Contains(nz) && !walk.Any(o => Mathf.Approximately(o.z, nz))) { walk.Add(nb); Say($"  FACE: HELD at z {q.z:0}, so the open row beside it z {nz:0} is walked too"); } }
                }
            }
            Say($"  FACE WALKS: {walk.Count} rows walked, {over} over the face");
            yield return Fresh60("after the face rows: back to the start (the rows end outside the grid)");
        }
    }
}
