using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using GE.Survival.Core;
using GE.Survival.Loop;
using GE.Survival.FireScene;
using GE.Survival.Loop.EditorTools;

namespace GE.Survival.CrashWatch.EditorTools
{
    // OFFICE-RETEST-4 point 7 (the Lead 12-26): the three places close to the wreck where he was held in the first way-home pass.
    //   -cw60home with CW60_PT7=1. FORCED: the machines removed; his warmth and health held at 100 every frame. Nothing else.
    //   For each place: the first pass's own way (from its map file, 55b30b516), then the same way 0.75 m to each side, then the grid's way through the place
    //   (scanned on this build). Every STUCK within 3 m of the place is kept with what he touches and whether anything is drawn there.
    //   One still from his own camera where he is held (or at the place when nothing holds him), then a second with the light raised (FORCED).
    public static partial class CwProbe
    {
        static bool Pt7 => System.Environment.GetEnvironmentVariable("CW60_PT7") == "1";
        static bool hold7;
        static void Hold7()
        {
            if (!UnityEditor.EditorApplication.isPlaying) { UnityEditor.EditorApplication.update -= Hold7; return; }
            if (!hold7) return; var cb = cb30 ? cb30 : Object.FindAnyObjectByType<ColdBody>(); if (cb) { cb.Warmth = 100f; cb.Health = 100f; }
        }
        static List<Vector3> P7(string s) => s.Split(' ').Select(t => t.Split(',')).Select(a => new Vector3(float.Parse(a[0], System.Globalization.CultureInfo.InvariantCulture), 0f, float.Parse(a[1], System.Globalization.CultureInfo.InvariantCulture))).ToList();

        struct Place7 { public string name, way; public Vector3 at; public List<Vector3> pts; }
        static List<Place7> Places7(int seed)
        {
            var l = new List<Place7>();
            if (seed == 2)
                l.Add(new Place7 { name = "seed 2 hull middle", way = "N coming back (the reverse of the first pass's N way out)", at = new Vector3(29.6f, 0f, -124.9f),
                    pts = P7("29.6,-114.2 29.6,-115.2 29.6,-116.2 29.6,-117.2 29.6,-118.2 29.6,-119.2 29.6,-120.2 29.9,-121.2 29.9,-122.2 29.9,-123.2 29.9,-124.2 29.9,-125.2 29.1,-126.2 28.1,-126.7 27.1,-126.7 26.1,-127.4 25.1,-127.7") });
            if (seed == 3)
            {
                l.Add(new Place7 { name = "seed 3 nose A", way = "NE going out (the first pass's NE way out)", at = new Vector3(38.5f, 0f, -106.6f),
                    pts = P7("39.3,-102.2 38.5,-103.2 38.5,-104.2 38.5,-105.2 38.5,-106.2 38.0,-107.2 38.0,-108.2 39.0,-108.2 39.5,-107.2 40.0,-106.2 40.5,-105.2 41.0,-104.2 41.5,-103.2 41.8,-102.2 42.5,-101.2 43.5,-100.2 44.5,-99.2") });
                l.Add(new Place7 { name = "seed 3 nose B", way = "N coming back (the reverse of the first pass's N way out)", at = new Vector3(34.6f, 0f, -104.9f),
                    pts = P7("33.8,-96.2 33.8,-97.2 33.8,-98.2 33.8,-99.2 33.8,-100.2 33.8,-101.2 33.8,-102.2 33.8,-103.2 33.8,-104.2 33.8,-105.2 33.8,-106.2 34.5,-106.7 35.5,-106.2 36.5,-105.2 37.5,-104.2 38.5,-103.2 39.3,-102.2") });
            }
            return l;
        }

        // the colliders his body touches, each with whether anything is drawn there (an enabled renderer on it, its parent or children, whose box meets the collider's)
        static string Drawn7(Transform pl)
        {
            var cc = pl.GetComponent<CharacterController>(); Vector3 c0 = pl.position + cc.center; float hh = Mathf.Max(cc.radius, cc.height * 0.5f - cc.radius); float rr = cc.radius + cc.skinWidth + 0.06f;
            var hits = Physics.OverlapCapsule(c0 + Vector3.up * hh, c0 - Vector3.up * hh, rr, ~0, QueryTriggerInteraction.Ignore).Where(c => c != cc && !c.transform.IsChildOf(pl) && !Physics.GetIgnoreCollision(cc, c)).ToList();
            if (hits.Count == 0) return "nothing";
            var parts = new List<string>();
            foreach (var c in hits)
            {
                string path = c.transform.parent ? c.transform.parent.name + "/" + c.name : c.name;
                var rs = new List<Renderer>(); rs.AddRange(c.GetComponents<Renderer>()); rs.AddRange(c.GetComponentsInChildren<Renderer>()); if (c.transform.parent) rs.AddRange(c.transform.parent.GetComponents<Renderer>());
                var b = c.bounds; b.Expand(0.1f);
                var drawn = rs.Distinct().Where(r => r && r.enabled && r.gameObject.activeInHierarchy && r.bounds.Intersects(b)).Select(r => r.name).Distinct().ToList();
                // anything drawn by anyone within 0.5 m of where the body meets it
                var near = c.ClosestPoint(c0); var others = Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None).Where(r => r.enabled && r.gameObject.activeInHierarchy && !r.transform.IsChildOf(pl) && r.bounds.SqrDistance(near) < 0.25f).Select(r => r.name).Distinct().Take(6).ToList();
                parts.Add($"{path} ({c.GetType().Name}, layer {LayerMask.LayerToName(c.gameObject.layer)}, its box {b.size.x - 0.2f:0.0} x {b.size.y - 0.2f:0.0} x {b.size.z - 0.2f:0.0} m; drawn on it: {(drawn.Count > 0 ? string.Join(", ", drawn) : "NO renderer")}; drawn within 0.5 m of where he meets it ({near.x:0.0}, {near.y:0.0}, {near.z:0.0}): {(others.Count > 0 ? string.Join(", ", others) : "nothing")})");
            }
            return string.Join(" | ", parts);
        }

        static IEnumerator Still7(string name, Vector3 lookAt, string note)
        {
            var cam = T.Camera; var la = lookAt; la.y = CrashWatchRig.I.StandY(la.x, la.z) + 0.8f;
            yield return GateInput.LookAt(cam, la, 1.0f, 200); yield return Seconds(0.6f);
            yield return Snap55(name, $"7: {note}");
            // the same view with the light raised: FORCED (the ambient light flat and bright for one frame set, then put back)
            var mode = RenderSettings.ambientMode; var col = RenderSettings.ambientLight; var inten = RenderSettings.ambientIntensity;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat; RenderSettings.ambientLight = new Color(0.75f, 0.75f, 0.78f); RenderSettings.ambientIntensity = 1.5f;
            yield return Seconds(0.3f);
            yield return Snap55(name + "_lit_FORCED", $"7: FORCED the light raised (the ambient light flat and bright, nothing else); {note}");
            RenderSettings.ambientMode = mode; RenderSettings.ambientLight = col; RenderSettings.ambientIntensity = inten; yield return Seconds(0.2f);
        }

        static IEnumerator Point7_60(Vector3 hb)
        {
            hold7 = true; UnityEditor.EditorApplication.update -= Hold7; UnityEditor.EditorApplication.update += Hold7;
            Say("  7 FORCED from here: his warmth and health held at 100 every frame; the machines removed (as in the whole run); nothing else");
            var pl = T.Player.transform;
            foreach (var pc in Places7(T.Seed))
            {
                Say($"  7 PLACE {pc.name} at ({pc.at.x:0.0}, {pc.at.z:0.0}): the first pass's way {pc.way}; {pc.pts.Count} points from ({pc.pts[0].x:0.0}, {pc.pts[0].z:0.0}) to ({pc.pts[pc.pts.Count - 1].x:0.0}, {pc.pts[pc.pts.Count - 1].z:0.0})");
                // the way's direction at the place, and the side
                int kp = 0; float bd = 1e9f; for (int k = 0; k < pc.pts.Count; k++) { float d = Flat(pc.pts[k] - pc.at).magnitude; if (d < bd) { bd = d; kp = k; } }
                var dirAt = Flat(pc.pts[Mathf.Min(kp + 1, pc.pts.Count - 1)] - pc.pts[Mathf.Max(kp - 1, 0)]).normalized; var side = new Vector3(dirAt.z, 0f, -dirAt.x);
                var tries = new List<(string, List<Vector3>)> { ("the first pass's way", pc.pts), ("0.75 m to the right of it", pc.pts.Select(p => p + side * 0.75f).ToList()), ("0.75 m to the left of it", pc.pts.Select(p => p - side * 0.75f).ToList()) };
                { // the grid's way on this build: from the way's start to the place, then on to the way's end
                    int s = Near60(pc.pts[0], null, 2f), m = Near60(pc.at, null, 2f), e = Near60(pc.pts[pc.pts.Count - 1], null, 2f); var g = new List<Vector3>();
                    if (s >= 0 && m >= 0 && e >= 0) { Out60(s, out var d1, out var p1); if (!float.IsInfinity(d1[m])) { g.AddRange(Points60(PathOut60(m, p1), 4)); Out60(m, out var d2, out var p2); if (!float.IsInfinity(d2[e])) g.AddRange(Points60(PathOut60(e, p2), 4)); else g.Clear(); } }
                    if (g.Count > 0) tries.Add(("the grid's way through the place (this build's scan)", new List<Vector3> { pc.pts[0] }.Concat(g).ToList()));
                    else Say($"  7 {pc.name}: the grid on this build has no way from the start through the place to the end (no fourth try)");
                }
                bool stillDone = false; int n = 0;
                foreach (var (label, pts) in tries)
                {
                    n++;
                    // to the start of the way, by the grid from where he stands
                    int a = Near60(pl.position, null, 2f), b = Near60(pts[0], null, 2f);
                    if (a >= 0 && b >= 0) { Out60(a, out var dW, out var pW); if (!float.IsInfinity(dW[b])) yield return Walk60(Points60(PathOut60(b, pW)), 180f); else yield return Way55(pts[0], 0.8f, 180f); }
                    else yield return Way55(pts[0], 0.8f, 180f);
                    if (Flat(pl.position - pts[0]).magnitude > 2.5f) { Say($"  7 {pc.name} try {n} ({label}): could not get to its start ({pts[0].x:0.0}, {pts[0].z:0.0}); he is at ({pl.position.x:0.0}, {pl.position.z:0.0}); {held60}; not walked"); continue; }
                    // walk it; keep every STUCK within 3 m of the place
                    var near = new List<string>(); int st0 = stuck30; Vector3 heldAt = Vector3.zero; bool heldNear = false; int nextK = 0;
                    bool Watch()
                    {
                        if (stuck30 != st0) { st0 = stuck30; var p = pl.position; float d = Flat(p - pc.at).magnitude; if (d < 3f) { near.Add($"STUCK at ({p.x:0.0}, {p.z:0.0}), {d:0.0} m from the place: {Drawn7(pl)}; under him {Slope60(pl)}"); if (!heldNear) { heldNear = true; heldAt = p; } } else near.Add($"stuck at ({p.x:0.0}, {p.z:0.0}), {d:0.0} m from the place (not near it): touching {Touch42(pl, pl.GetComponent<CharacterController>())}"); }
                        return false;
                    }
                    var wpts = pts.Skip(1).ToList(); float closest = 1e9f;
                    yield return Walk60(wpts, 120f, () => { closest = Mathf.Min(closest, Flat(pl.position - pc.at).magnitude); return Watch(); });
                    bool through = go30Ok; var endAt = pl.position;
                    Say($"  7 {pc.name} try {n} ({label}): {(through ? "WENT THROUGH to the end of the way" : "NOT through: " + held60)}; came within {closest:0.0} m of the place; walked {walkM60:0.0} m in {walkS60:0} s; stucks on the way {near.Count}{(near.Count > 0 ? ": " + string.Join(" || ", near) : "")}");
                    if (!through) Say($"  7 {pc.name} try {n}: where he stands ({endAt.x:0.0}, {endAt.z:0.0}), {Flat(endAt - pc.at).magnitude:0.0} m from the place: {Drawn7(pl)}");
                    if (!stillDone && !through)
                    {
                        // the next point of the way from where he is held: the still looks there
                        int k1 = 0; float b1 = 1e9f; for (int k = 0; k < wpts.Count; k++) { float d = Flat(wpts[k] - endAt).magnitude; if (d < b1) { b1 = d; k1 = k; } }
                        var look = wpts[Mathf.Min(k1 + 1, wpts.Count - 1)]; if (Flat(look - endAt).magnitude < 0.5f) look = endAt + Flat(look - wpts[Mathf.Max(0, k1 - 1)]).normalized * 3f;
                        yield return Still7($"pt7_{T.Seed}_{pc.name.Split(' ').Last()}_held", look, $"{pc.name}, try {n} ({label}): his own camera where he is held, at ({endAt.x:0.0}, {endAt.z:0.0}), looking along the way to ({look.x:0.0}, {look.z:0.0})");
                        stillDone = true;
                    }
                }
                if (!stillDone)
                {   // nothing held him on any try: a still at the place, looking along the first pass's way
                    yield return Walk60(new List<Vector3> { pc.at - dirAt * 2f }, 60f);
                    yield return Still7($"pt7_{T.Seed}_{pc.name.Split(' ').Last()}_place", pc.at + dirAt * 3f, $"{pc.name}: nothing held him on any try; his own camera 2 m before the place, at ({pl.position.x:0.0}, {pl.position.z:0.0}), looking along the first pass's way through it");
                }
            }
            hold7 = false;
        }
    }
}
