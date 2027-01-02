using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.AnimMix
{
    // ANIM-2: what is in front of him, read off the real ground by casts (colliders and the height grid; nothing is placed for it).
    // Up: the wall face ahead, its normal at every height, the crest (where the surface turns from too steep to somewhere the walker may be), the crest's height
    // over his feet, the top's slope and depth, room over it. Down: the drop edge ahead, the floor under it, the face under the edge.
    // A top is a top when the walker may be there (walking or on his hands: the move rules' own angles, given in the Query); flat is not asked for.
    public static class LedgeFind
    {
        public sealed class Query
        {
            public LedgeRules R; public Transform Ignore, Ignore2;          // his own colliders
            public Collider Body; // his own body: what physics lets it pass through is no rock to the climb
            public System.Func<float, float, float> Support;      // over the height grid: what the walker stands on (firm snow), m
            public System.Func<float, float, float> HandY;        // over the height grid: where a hand comes to rest (firm, or so deep in loose snow), m
            public float TopMaxDeg = 50f, WallFromDeg = 50f, HandsFromDeg = 42f;
        }
        public struct Ledge
        {
            public string Verdict;                    // "ledge", or why not: "nothing", "step", "steep slope", "too high", "too thin", "blocked", "not facing"
            public bool Ok => Verdict == "ledge";
            public Vector3 Feet, Into, WallPoint, WallNormal, Crest, TopNormal, Stand;
            public float Height, TopDeg, Depth, FaceDeg, WallDist; public bool HandsTop, Terrain;
            /// <summary>climb.ledge_on_built: a built piece with a top thinner than the old rule takes. Stand is the middle of it</summary>
            public bool Thin;
            public int FaceCount; public Vector3[] FaceP, FaceN; // the face at every height looked at (the whole face, for a climb that is not built yet)
        }
        public struct Drop
        {
            public string Verdict;                    // "climb down", "hang", or why not: "nothing", "too high"
            public bool Ok => Verdict == "climb down" || Verdict == "hang"; /// <summary>ANIM-3: too high to climb down to the ground, not too high to see: he turns round on the edge, hangs and lets go</summary>
            public bool Fall => Verdict == "hang and fall";
            public Vector3 Feet, Out, Edge, FacePoint, FaceNormal, Floor; public float Height, FaceDeg;
        }
        /// <summary>ONE-1 sha 3: colliders that follow him without being his children (the hold's body keep-out capsule): no ledge, no wall, no ground for the climbs. The player rig fills it and empties it with each new player</summary>
        public static readonly System.Collections.Generic.HashSet<Collider> Skip = new System.Collections.Generic.HashSet<Collider>();
        static readonly RaycastHit[] buf = new RaycastHit[24];
        public static bool Ray(Query q, Vector3 o, Vector3 d, float len, out RaycastHit hit)
        {
            int n = Physics.RaycastNonAlloc(o, d, buf, len, ~0, QueryTriggerInteraction.Ignore); hit = default; float best = float.MaxValue;
            for (int i = 0; i < n; i++) { var h = buf[i]; if (!h.collider || Mine(q, h.collider) || h.distance >= best) continue; best = h.distance; hit = h; }
            return best < float.MaxValue;
        }
        public static bool Own(Query q, Collider c) => (q.Ignore && c.transform.IsChildOf(q.Ignore)) || (q.Ignore2 && c.transform.IsChildOf(q.Ignore2)) || (Skip.Count > 0 && Skip.Contains(c));
        public static bool IsTerrain(Collider c) => c && c.GetComponentInParent<GroundChunks>();
        /// <summary>The surface under a point: a collider, or over the height grid what the walker stands on (hand: where a hand rests)</summary>
        public static bool Down(Query q, Vector3 from, float len, out Vector3 p, out Vector3 n, out bool terrain, bool hand = false)
        {
            p = from; n = Vector3.up; terrain = false; if (!Ray(q, from, Vector3.down, len, out var h)) return false;
            p = h.point; n = h.normal; terrain = IsTerrain(h.collider);
            if (terrain) { var f = hand ? q.HandY : q.Support; if (f != null) p.y = f(p.x, p.z); }
            return true;
        }
        // CLIMB-LEG-1 (the director, 12-24: "The leg keep shooting up when climb"). The hold keeps an unseen capsule round him, and the enemies carry boxes for the gun:
        // physics lets him walk through both, but to the climb's rays they were rock over his own foot, and the leg was pushed up out of it.
        // So what he passes through is no rock, whoever made it.
        /// <summary>The gate's before-stills only: false is the climb as it was</summary>
        public static bool PassOn = true;
        public static bool Passes(Query q, Collider c) => PassOn && q.Body && c != q.Body && Physics.GetIgnoreCollision(c, q.Body);
        /// <summary>His own, or a thing he walks through: nothing to climb, to stand on or to keep a foot out of</summary>
        public static bool Mine(Query q, Collider c) => Own(q, c) || Passes(q, c);
        static Vector3 Flat(Vector3 v) { v.y = 0f; return v; }
        static float Deg(Vector3 n) => Vector3.Angle(n, Vector3.up);

        /// <summary>From a point on the wall's line: the crest further in. The first place, going in, where the surface is one the walker may be on.</summary>
        public static bool CrestFrom(Query q, Vector3 faceFlat, Vector3 into, float fromY, float lowY, out Vector3 crest, out Vector3 normal, out bool terrain, bool hand = false)
        {
            crest = faceFlat; normal = Vector3.up; terrain = false; bool laidBack = false;
            for (int i = 0; i < 18; i++)
            {
                var x = faceFlat + into * (-0.03f + 0.04f * i); x.y = fromY;
                if (!Down(q, x, fromY - lowY, out var p, out var n, out bool t, hand)) continue;
                if (Deg(n) <= q.TopMaxDeg) { crest = p; normal = n; terrain = t; return true; }
                laidBack = true;
            }
            return false && laidBack;
        }

        public static Ledge Find(Query q, Vector3 feet, Vector3 fwd)
        {
            var l = FindFrom(q, feet, fwd, 0.2f);
            // climb.ledge_on_built: a floor's edge is thinner than the rays stand apart
            return LedgeOnBuilt.On ? LedgeOnBuilt.Between(q, l, FindFrom(q, feet, fwd, 0.26f)) : l;
        }

        static Ledge FindFrom(Query q, Vector3 feet, Vector3 fwd, float h0)
        {
            var r = q.R; var l = new Ledge { Verdict = "nothing", Feet = feet }; fwd = Flat(fwd); if (fwd.sqrMagnitude < 1e-4f) return l; fwd.Normalize();
            const float dh = 0.12f, back = 0.15f; int n = Mathf.CeilToInt((r.maxHeight + 0.5f - h0) / dh) + 1;
            l.FaceP = new Vector3[n]; l.FaceN = new Vector3[n]; var has = new bool[n]; var wall = new bool[n]; float len = r.reach + back; int low = -1; float d0 = float.MaxValue; bool slope = false;
            for (int k = 0; k < n; k++)
            {
                if (!Ray(q, feet + Vector3.up * (h0 + k * dh) - fwd * back, fwd, len + 0.4f, out var h)) continue;
                has[k] = true; l.FaceP[k] = h.point; l.FaceN[k] = h.normal; l.FaceCount++;
                float deg = Deg(h.normal); if (deg >= q.WallFromDeg && h.distance <= len) { wall[k] = true; if (low < 0) low = k; d0 = Mathf.Min(d0, h.distance); }
                else if (deg > q.HandsFromDeg && h.distance <= len) slope = true;
            }
            if (low < 0) { if (slope) l.Verdict = "steep slope"; return l; }
            // up the face from its lowest wall hit: the first height where nothing that steep is within the wall's distance (a top's own slope may be there: that is no wall)
            int free = -1, top = low;
            for (int k = low + 1; k < n; k++) { bool w = has[k] && Deg(l.FaceN[k]) >= q.WallFromDeg && Vector3.Dot(l.FaceP[k] - feet, fwd) <= d0 - back + 0.35f; if (w) top = k; else { free = k; break; } }
            if (free < 0) { l.Verdict = "too high"; l.Height = h0 + top * dh; return l; }
            Vector3 nrm = Vector3.zero; for (int k = Mathf.Max(low, top - 2); k <= top; k++) if (wall[k] || has[k]) nrm += l.FaceN[k];
            var into = -Flat(nrm); if (into.sqrMagnitude < 1e-4f) return l; into.Normalize();
            if (Vector3.Angle(into, fwd) > r.faceTurnDeg) { l.Verdict = "not facing"; return l; }
            l.Into = into; l.WallPoint = l.FaceP[top]; l.WallNormal = l.FaceN[top]; l.FaceDeg = Deg(l.FaceN[top]); l.WallDist = Vector3.Dot(l.WallPoint - feet, into);
            float fromY = feet.y + h0 + free * dh + 0.55f, lowY = l.WallPoint.y - 0.05f;
            if (!CrestFrom(q, Flat(l.WallPoint), into, fromY, lowY, out l.Crest, out l.TopNormal, out l.Terrain)) { l.Verdict = "steep slope"; return l; }
            l.Height = l.Crest.y - feet.y;
            if (l.Height > r.maxHeight) { l.Verdict = "too high"; return l; }
            // the top past the crest: how far it goes on as somewhere the walker may be, and its slope over the first half metre
            Vector3 sum = l.TopNormal, prev = l.Crest; float step = 0.1f, maxStep = step * Mathf.Tan(q.TopMaxDeg * Mathf.Deg2Rad) + 0.08f; int cnt = 1;
            for (int i = 1; i <= 10; i++)
            {
                var x = Flat(l.Crest) + into * (step * i); x.y = Mathf.Max(fromY, prev.y + 0.6f);
                if (!Down(q, x, x.y - prev.y + 0.6f, out var p, out var pn, out _) || Deg(pn) > q.TopMaxDeg || Mathf.Abs(p.y - prev.y) > maxStep) break;
                l.Depth = step * i; prev = p; if (i <= 5) { sum += pn; cnt++; }
                if (Mathf.Abs(step * i - 0.3f) < 0.01f) l.Stand = p;
            }
            l.TopNormal = sum.normalized; l.TopDeg = Deg(l.TopNormal); l.HandsTop = l.TopDeg >= q.HandsFromDeg;
            bool thin = LedgeOnBuilt.Thin(q, ref l);
            if (l.Depth < r.minDepth && !thin) { l.Verdict = "too thin"; return l; }
            if (l.Height < r.minHeight) { l.Verdict = "step"; return l; }
            // a place for each hand: the top is there to both sides of the middle
            if (r.handRoom > 0f && !thin)
            {
                var side = Vector3.Cross(Vector3.up, into);
                for (int sg = -1; sg <= 1; sg += 2)
                {
                    var x = l.Crest + into * 0.08f + side * (sg * r.handRoom); x.y = l.Crest.y + 0.35f;
                    if (!Down(q, x, 0.7f, out _, out _, out _)) { l.Verdict = "too narrow"; return l; }
                }
            }
            // room for him crouched on the top
            int hits = Physics.OverlapCapsuleNonAlloc(l.Stand + Vector3.up * 0.5f, l.Stand + Vector3.up * Mathf.Max(0.55f, r.headroom - 0.2f), 0.2f, cols, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < hits; i++) if (cols[i] && !Mine(q, cols[i])) { l.Verdict = "blocked"; return l; }
            l.Verdict = "ledge"; return l;
        }
        static readonly Collider[] cols = new Collider[16];

        /// <summary>The real edge near a point the clip wants a hand at: this hand's own crest, and the face under it. Each hand has its own (the edge is not level, not straight).</summary>
        public static bool CrestNear(Query q, Vector3 near, Vector3 into, out Vector3 crest, out Vector3 face, bool hand = true)
        {
            face = near; var o = near - into * 0.45f; o.y = near.y - 0.14f;
            if (Ray(q, o, into, 0.9f, out var h) && Deg(h.normal) >= q.WallFromDeg - 15f) face = h.point;
            return CrestFrom(q, Flat(face), into, near.y + 0.6f, near.y - 0.6f, out crest, out _, out _, hand);
        }

        public static Drop FindDrop(Query q, Vector3 feet, Vector3 fwd)
        {
            var r = q.R; var d = new Drop { Verdict = "nothing", Feet = feet }; fwd = Flat(fwd); if (fwd.sqrMagnitude < 1e-4f) return d; fwd.Normalize(); d.Out = fwd;
            float edge = -1f, lastY = feet.y; Vector3 last = feet;
            for (int i = 1; i <= 9; i++)
            {
                float at = 0.1f * i + 0.1f; var x = feet + fwd * at + Vector3.up * 0.5f;
                bool hit = Down(q, x, 0.5f + r.downMin, out var p, out _, out _);
                if (!hit) { edge = at; break; }
                last = p; lastY = p.y;
            }
            if (edge < 0f) return d;
            d.Edge = last;
            var beyond = feet + fwd * (edge + 0.45f) + Vector3.up * 0.3f;
            if (!Down(q, beyond, 0.3f + Mathf.Max(r.downMax, r.downSeeM) + 0.6f, out d.Floor, out _, out _)) { d.Verdict = "too high"; d.Height = r.downMax + 1f; return d; }
            d.Height = lastY - d.Floor.y; if (d.Height < r.downMin) return d;
            // the face under the edge, looked at from out in front of it
            var o = feet + fwd * (edge + 0.6f); o.y = lastY - Mathf.Min(0.3f, d.Height * 0.5f);
            if (Ray(q, o, -fwd, 1.2f, out var fh)) { d.FacePoint = fh.point; d.FaceNormal = fh.normal; d.FaceDeg = Deg(fh.normal); var o2 = Flat(fh.normal); if (o2.sqrMagnitude > 1e-4f && Vector3.Angle(o2, fwd) < 60f) d.Out = o2.normalized; }
            else { d.FacePoint = last + fwd * 0.05f; d.FaceNormal = fwd; d.FaceDeg = 90f; }
            if (d.FaceDeg < q.WallFromDeg) { d.Verdict = "steep slope"; return d; }
            if (CrestFrom(q, Flat(d.FacePoint), -d.Out, lastY + 0.5f, lastY - 0.4f, out var c, out _, out _)) d.Edge = c;
            float topDeg = Mathf.Atan2(Mathf.Abs(lastY - feet.y), Mathf.Max(0.05f, Vector3.Dot(last - feet, fwd))) * Mathf.Rad2Deg; // ANIM-3 (Lead 12-23): the hang and fall only from a real edge: the top near level (the face is 75 deg or steeper by the line above)
            d.Verdict = d.Height > r.downMax ? (d.Height <= r.downSeeM && topDeg <= r.downFallTopDeg ? "hang and fall" : "too high") : d.Height <= r.downClimbTo ? "climb down" : "hang"; return d;
        }
    }
}
