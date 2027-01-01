using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using GE.Survival.Core;
using GE.Survival.Terrain;
using UnityEngine;

namespace GE.Survival.LoopScene.EditorTools
{
    // RIGHT-START-1 (Lead 1 Jan), part of -l12kEyes on any seed: can he walk out of the hull he wakes in, by his own walking code; and is the massif's summit seen from there, and if not what stands before it.
    public static partial class Land12kStart
    {
        static bool isOut; const float EyeM = 1.6f, OutM = 10f, OutTryS = 20f;
        // the crash's own numbers, read by name: this folder does not know its assembly
        static T Crash<T>(string field) { var ty = System.Type.GetType("GE.Survival.CrashWatch.CrashLayout, GE.Survival.CrashWatch", true); var now = ty.GetField("Current").GetValue(null); return (T)ty.GetField(field).GetValue(now); }
        static IEnumerator WayOut(TerrainOne t, Vector3 wakeAt, float wakeYaw)
        {
            isOut = false; var pl = t.Player; WalkerInput keys = null; foreach (var i in Object.FindObjectsByType<WalkerInput>(FindObjectsInactive.Include)) if (i.Walker == pl) keys = i;
            var edge = Crash<Vector2>("OpenEdge"); var up = Crash<Vector2>("UpSlide"); var side = Crash<Vector2>("RightUp"); bool had = keys && keys.enabled; if (keys) keys.enabled = false; int tries = 0; string log = "";
            foreach (float off in new[] { 0f, 1.5f, -1.5f, 3f, -3f })
            {
                tries++; pl.Teleport(wakeAt, wakeYaw); for (float a = Time.time; Time.time - a < 1.5f;) yield return null;
                var pts = new[] { edge + side * off, edge + up * (OutM + 2f) + side * off }; int leg = 0; float t0 = Time.time, far = -99f; Vector2 me = Vector2.zero;
                while (pl && Time.time - t0 < OutTryS)
                {
                    var p = pl.transform.position; me = new Vector2(p.x, p.z); far = Mathf.Max(far, Vector2.Dot(me - edge, up)); if (far >= OutM) { isOut = true; break; }
                    if (leg == 0 && ((me - pts[0]).magnitude < 0.7f || Vector2.Dot(me - edge, up) > 0f)) leg = 1; var d = pts[leg] - me; pl.Yaw = Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg; pl.Move = new Vector2(0f, 1f); pl.Sprint = false; t.Camera.ResetView(pl.Yaw); yield return null;
                }
                if (pl) pl.Move = Vector2.zero; if (!pl) { log += " he died;"; break; } log += $" {off:+0.0;-0.0;0} m to the side: {(isOut ? "out" : "NOT out")} after {Time.time - t0:0.0} s, {far:0.0} m past the open edge;"; if (isOut) break;
            }
            if (pl) { pl.Move = Vector2.zero; for (float a = Time.time; Time.time - a < 1f;) yield return null; } if (keys) keys.enabled = had;
            Check(isOut, $"THE WAY OUT: from the place he wakes, by his own walking code with forward held (keys off), {OutM:0} m out through the hull's open end: try {tries}:{log}");
        }

        static IEnumerator Summit(TerrainOne t, Vector3 wakeAt)
        {
            var g = t.Gen; float top = -1e9f; var peak = Vector2.zero; for (float z = -6000f; z <= 6000f; z += 40f) for (float x = -6000f; x <= 6000f; x += 40f) { float y = g.Height(x, z); if (y > top) { top = y; peak = new Vector2(x, z); } }
            foreach (float s in new[] { 8f, 2f }) { var c = peak; for (float z = -6f; z <= 6f; z++) for (float x = -6f; x <= 6f; x++) { float y = g.Height(c.x + x * s, c.y + z * s); if (y > top) { top = y; peak = new Vector2(c.x + x * s, c.y + z * s); } } }
            var summit = new Vector3(peak.x, top, peak.y); var outAt = Crash<Vector2>("OpenEdge") + Crash<Vector2>("UpSlide") * 6f; outAt = OffTrunk(t, outAt); var outEye = new Vector3(outAt.x, t.Ground.SurfaceHeight(outAt.x, outAt.y) + EyeM, outAt.y);
            Sight(t, "where he wakes", wakeAt + Vector3.up * EyeM, summit); Sight(t, "outside the hull, 6 m from its open end", outEye, summit);
            var fc = t.Camera; var cam = fc ? fc.Cam : Camera.main; var flat = new Vector3(summit.x - outEye.x, 0f, summit.z - outEye.z).normalized; var o = Object.FindAnyObjectByType<GE.Survival.One.OneRig>(); var sn = o.Snow; int mode = t.FogMode;
            // 0 = the white day as the game draws it; 1 = the game's own land, no fog; 2 = the land drawn out past the summit (the game draws it only farRadius from the start), no fog; 3 = that land in a clear day's own fog
            var names = new[] { "approved_fog", "NO_FOG_not_an_approved_look", "WHOLE_LAND_NO_FOG_not_the_game", "WHOLE_LAND_clear_day_fog_not_the_game" }; float reach = t.Settings.farRadius, wide = 5120f;
            Say($"SUMMIT the game draws the land {Mathf.Ceil(reach / FarLand.OuterTile) * FarLand.OuterTile:0} m each way from the start (farRadius {reach:0}); the summit is {new Vector2(summit.x - t.Far.Middle.x, summit.z - t.Far.Middle.y).magnitude:0} m from the middle of that: {(Mathf.Max(Mathf.Abs(summit.x - t.Far.Middle.x), Mathf.Abs(summit.z - t.Far.Middle.y)) > Mathf.Ceil(reach / FarLand.OuterTile) * FarLand.OuterTile ? "NOT DRAWN AT ALL, in any weather" : "drawn")}");
            for (int k = 0; k < 4; k++)
            {
                bool bare = k == 1 || k == 2; var kind = k > 0 ? GE.Survival.Snow.WeatherKind.Clear : GE.Survival.Snow.WeatherKind.Snowfall; t.SetFog(bare ? 2 : mode); var back = outEye - flat * 2.5f; t.Player.Teleport(new Vector3(back.x, g.Height(back.x, back.z) + 1f, back.z), Mathf.Atan2(flat.x, flat.z) * Mathf.Rad2Deg); ClockQuiet(); sn.SetWeatherNow(kind);
                if (k == 2) { var mat = t.Far.GetComponentInChildren<MeshRenderer>(true).sharedMaterial; var look = (LookSettings)typeof(TerrainOne).GetMethod("JudgeLook", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(t, new object[] { false }); t.Settings.farRadius = wide; t.Far.Build(g, t.Settings.patchSize, wide, look, mat, t.Chunks); Say($"  FORCED for the next stills: the land drawn {wide:0} m each way, NOT the game"); }
                for (float a = Time.time; Time.time - a < 12f;) { if (sn.Weather.Kind != kind) sn.SetWeatherNow(kind); yield return null; }
                float D = (summit - outEye).magnitude, st = RenderSettings.fogStartDistance, en = RenderSettings.fogEndDistance; var p0 = cam.transform.position; var r0 = cam.transform.rotation; float fov = cam.fieldOfView, clip = cam.farClipPlane; bool was = fc && fc.enabled; if (fc) fc.enabled = false; bool fogWas = RenderSettings.fog; if (bare) RenderSettings.fog = false; /* the weather writes its own fog again once the day's fog is off (3 to 25 m), so it is taken off for the picture itself */
                cam.transform.position = outEye; cam.transform.LookAt(summit); cam.farClipPlane = Mathf.Max(clip, D + 2000f); string n = $"seed{t.Seed}_8_summit_{k}_{names[k]}"; Still(cam, n); if (k >= 2) { cam.fieldOfView = 15f; Still(cam, n + "_zoom"); }
                cam.fieldOfView = fov; cam.farClipPlane = clip; cam.transform.position = p0; cam.transform.rotation = r0; if (fc) fc.enabled = was; RenderSettings.fog = fogWas;
                Say($"  still {n}: the summit is the exact middle of the picture, {D:0} m off, field of view {fov:0}{(k >= 2 ? " (the zoom 15)" : "")}; {(!bare ? $"the fog drawn {st:0} to {en:0} m takes {100f * Mathf.Clamp01((D - st) / (en - st)):0} % of it, the near veil not counted" : "FORCED: no fog at all, NOT an approved look")}");
            }
            t.Settings.farRadius = reach; // the wide land stays drawn to the end of this run: nothing is measured after it
            t.SetFog(mode);
        }
        // from an eye to the summit: bearing, degrees up, and what stands on the line: ground, the forest's trees, and things with a body (hull pieces, trees near him)
        static void Sight(TerrainOne t, string from, Vector3 eye, Vector3 summit)
        {
            var g = t.Gen; var flat = new Vector2(summit.x - eye.x, summit.z - eye.z); float D = flat.magnitude; var dir = flat / D; var right = new Vector2(dir.y, -dir.x); float top = (summit.y - eye.y) / D, ridge = -99f, at = 0f; for (float d = 5f; d < D - 30f; d += 5f) { float k = (g.Height(eye.x + dir.x * d, eye.z + dir.y * d) - eye.y) / d; if (k > ridge) { ridge = k; at = d; } }
            var seen = new HashSet<Vector2>(); int on = 0, near = 0; float first = -1f; for (float d = 5f; d <= 600f; d += 10f) foreach (var q in g.Valley.Forest.Near(eye.x + dir.x * d, eye.z + dir.y * d, 20f))
            {
                if (!seen.Add(q.Pos)) continue; var v = q.Pos - new Vector2(eye.x, eye.z); float a = Vector2.Dot(v, dir), s = Mathf.Abs(Vector2.Dot(v, right)); if (a < 0.5f || (g.Height(q.Pos.x, q.Pos.y) + q.HeightM - eye.y) / a < top) continue;
                if (s < 1f) { on++; if (first < 0f || a < first) first = a; } if (s < a * 0.0524f) near++;
            }
            string body = "no thing with a body"; if (Physics.Raycast(eye, (summit - eye).normalized, out var hit, 400f, ~0, QueryTriggerInteraction.Ignore)) { string path = hit.collider.name; for (var p = hit.collider.transform.parent; p && path.Length < 90; p = p.parent) path = p.name + "/" + path; body = $"{path} at {hit.distance:0.0} m"; }
            Say($"SUMMIT from {from}: bearing {Mathf.Repeat(Mathf.Atan2(dir.x, dir.y) * Mathf.Rad2Deg, 360f):0}, {Mathf.Atan(top) * Mathf.Rad2Deg:0.0} degrees over level, {D:0} m off, {summit.y - eye.y:0} m above his eye. Nearer ground: {(ridge >= top ? $"HIDES it, {at:0} m off ({Mathf.Atan(ridge) * Mathf.Rad2Deg:0.0} degrees up)" : $"leaves it open; the highest on the line is {Mathf.Atan(ridge) * Mathf.Rad2Deg:0.0} degrees up at {at:0} m, {(top - ridge) * D:0} m of the mountain stand over it")}. Trees tall enough within 600 m: {on} within 1 m of the line{(on > 0 ? $", the first {first:0} m off" : "")}, {near} within 3 degrees of it. The first thing with a body on the line: {body}");
        }
    }
}
