using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.CrashWatch
{
    // RIFLE-IN-SIGHT-1 (the Lead, 12-30: on waking he must have the beam or the rifle in sight without a step). The rifle's place was read on his way in from the OLD wake spot, out in the snow; he wakes
    // inside the hull now, and its walls and roof hid all 24 m of the beam at every one of 24 facings (seeds 1, 4, 19). With the switch crash.rifle_in_sight on, as the black lifts the rifle goes to the
    // nearest place that his own wake picture shows, that is free, and that he can walk to: outside in a fire's light first, then outside, then on the hull's floor. None: it stays where it lay
    public sealed partial class CrashWatchPatrol
    {
        public static bool RifleInSight; public string RifleSightNote { get; private set; } = "";
        // the wreck under him or over him
        bool RifleInside(Vector3 q)
        {
            float gy = r.GroundY(q.x, q.z), sy = r.StandY(q.x, q.z);
            if (sy - gy > 0.05f && Physics.Raycast(new Vector3(q.x, sy + 0.5f, q.z), Vector3.down, out var fl, 0.8f, ~0, QueryTriggerInteraction.Ignore) && r.WalkHit(fl.collider)) return true;
            foreach (var h in Physics.RaycastAll(new Vector3(q.x, sy + 0.4f, q.z), Vector3.up, 8f, ~0, QueryTriggerInteraction.Ignore)) if (r.WalkHit(h.collider)) return true; return false;
        }
        // the whole of the rifle lies level and free, its middle at `at`
        bool RifleFits(Vector3 at, Vector3 along)
        {
            along.Normalize(); for (int k = -1; k <= 1; k++) { var q = at + along * (k * RifleLieLongM * 0.5f); float y = r.StandY(q.x, q.z); if (Mathf.Abs(y - at.y) > 0.12f || !r.StandFree(q.x, y, q.z, 1.0f, out _)) return false; } return true;
        }
        readonly System.Collections.Generic.Dictionary<string, int> sightBy = new System.Collections.Generic.Dictionary<string, int>(); // what stood between, for the log
        /// <summary>a clear line as the picture has it: it begins at the camera's near plane. Seed 4: the bulkhead he wakes against stands 0.0 to 0.3 m before his camera, so it is not drawn and he sees through it</summary>
        public static Vector3 NearPoint(Camera cm, Vector3 q, float least = 0f) { var e = cm.transform.position; var d = (q - e).normalized; float c = Vector3.Dot(d, cm.transform.forward); return c > 0.05f ? e + d * Mathf.Max(least, cm.nearClipPlane / c) : e; }
        bool SightClear(Vector3 eye, Vector3 q)
        {
            var d = q - eye; float len = d.magnitude; foreach (var h in Physics.RaycastAll(eye, d / len, len - 0.05f, ~0, QueryTriggerInteraction.Ignore)) if (h.collider.name != "body keep-out") { sightBy.TryGetValue(h.collider.name, out int n); sightBy[h.collider.name] = n + 1; return false; } return true;
        }
        /// <summary>as the black lifts, before the beam's height is set; only when he stands where he woke in the hull</summary>
        public void RifleToSight(Camera cm)
        {
            if (!RifleInSight || !rifleLie || HasRifle || !r || !r.WokeAtHull || !one || one.Valley == null || !one.Valley.Player || Flat(one.Valley.Player.transform.position - r.HullBodyAt).magnitude > 1.5f) return;
            sightBy.Clear(); var sw = System.Diagnostics.Stopwatch.StartNew(); Physics.SyncTransforms(); var body = r.HullBodyAt; var eye = cm.transform.position; int asked = 0, seen = 0, free = 0, nearN = 0, unlevel = 0;
            float skip = 0f; bool InView(Vector3 q) { var v = cm.WorldToViewportPoint(q); return v.z > 0f && v.x > 0.12f && v.x < 0.88f && v.y > 0.08f && v.y < 0.95f && SightClear(NearPoint(cm, q, skip), q); }
            Vector3 to = default, line = default; int bestKind = 9; float far = 0f; var ahead = Flat(cm.transform.forward).normalized;
            // half a metre and 5 degrees apart; nothing found: once more, twice as fine (a small hull with a fire in it has little free floor: seed 4)
            // still nothing: a third look, for the nearest place outside whose BEAM shows over the bank or the wall for 1.5 m or more (seed 4)
            for (int pass = 1, fine = 1; pass <= 3 && bestKind > 2; pass++, fine = 2, skip = 0.7f /* the hull's own wall right at his camera is solid but drawn from its other side only: he sees through it (seed 7) */) for (float d = 1.5f; d <= 12.01f && bestKind > (pass == 3 ? 3 : 0); d += 0.5f / fine) for (int k = 0; k < 22 * fine + 1 && bestKind > (pass == 3 ? 3 : 0); k++)
            {
                var dir = Quaternion.Euler(0f, (k % 2 == 0 ? 1 : -1) * ((k + 1) / 2) * 5f / fine, 0f) * ahead; var q = body + dir * d; q.y = r.StandY(q.x, q.z); asked++;
                // the rifle itself and the foot of its beam, where he looks; not only a tip over a bank
                if (Mathf.Abs(q.y - body.y) > 2.5f) continue;
                if (pass < 3) { if (!InView(q + Vector3.up * 0.15f) || !InView(q + Vector3.up * 0.7f) || !InView(q + Vector3.up * 1.2f)) continue; }
                else { int on = 0; for (float h = 1.5f; h < 10f && on < 4; h += 0.5f) on = InView(q + Vector3.up * h) ? on + 1 : 0; if (on < 4) continue; }
                seen++;
                bool near = Flat(q - r.HullFireAt).magnitude < 1.2f || Flat(q - r.PileAt).magnitude < 1.2f || (r.AxeLaid && Flat(r.AxeAt - q).magnitude < 1.2f); foreach (var f in r.FirePoints) if (Flat(f - q).magnitude < 1.5f) near = true; foreach (var p in r.PlugAt) if (Flat(p - q).magnitude < 1.5f) near = true; if (near) { nearN++; continue; }
                bool inside = RifleInside(q); if (pass == 3 && inside) continue; int kind = pass == 3 ? 3 : inside ? 2 : FireReaches(q) ? 0 : 1; if (kind >= bestKind) continue;
                var side = Vector3.Cross(Vector3.up, dir); Vector3 al; if (RifleFits(q, side)) al = side; else if (RifleFits(q, dir)) al = dir; else { unlevel++; continue; } free++;
                var way = r.WayOnFoot(body, q); if (way == null) continue; float run = 0f; for (int i = 1; i < way.Count; i++) run += Flat(way[i] - way[i - 1]).magnitude; if (run > 1.6f * d + 3f) continue;
                bestKind = kind; to = q; line = al; far = d;
            }
            string by = ""; foreach (var kv in sightBy) by += $" {kv.Key} x{kv.Value}";
            if (bestKind > 3) { RifleSightNote = $"no free place in his wake picture ({asked} asked, {seen} seen, {nearN} by a fire or a thing, {unlevel} not level or not free, {free} free): it stays where it lay"; Debug.Log($"CW rifle in sight: {RifleSightNote}; in the way:{by}; his camera at {eye}, he at {body}"); return; }
            RifleFireLit = FireReaches(to); RifleOutside = bestKind != 2; RifleOnWayIn = false; RifleMouthM = 0f; var was = RifleAt; MoveRifle(to, line);
            RifleSightNote = $"{(bestKind == 3 ? "outside, only its beam in sight" : RifleOutside ? "outside" : "on the hull's floor")}, {(RifleFireLit ? "in a fire's light" : "not in a fire's light")}, {far:0.0} m from where he wakes at ({to.x:0.0}, {to.z:0.0}); it lay {Flat(to - was).magnitude:0.0} m from there"; Debug.Log($"CW rifle in sight: {RifleSightNote} ({asked} asked, {seen} seen, {nearN} by a fire or a thing, {unlevel} not level or not free, {free} free, {sw.Elapsed.TotalMilliseconds:0} ms)");
        }
        Vector3 rifleAlong = Vector3.forward;
        // the rifle, its plate, its beam and its name go as one
        void MoveRifle(Vector3 to, Vector3 along)
        {
            var d = to - RifleAt; rifleLie.RotateAround(RifleAt, Vector3.up, Vector3.SignedAngle(Flat(rifleAlong), Flat(along), Vector3.up)); rifleLie.position += d; rifleAlong = along;
            foreach (var l in new[] { dropBeam, dropGlow, dropEdge }) if (l) for (int i = 0; i < l.positionCount; i++) l.SetPosition(i, l.GetPosition(i) + d); RifleAt = to;
        }
    }
}
