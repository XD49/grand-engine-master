using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Terrain;
using UnityEngine;

namespace GE.Survival.CrashWatch
{
    // SOOT-1, the crash's side (the director, 12-29: the wreck's dark patch and the ash are one effect on the snow, not a mesh). It only decides WHERE a burn lies and calls the one
    // call, SnowSoot.Add; how it looks, fades and is saved is the snow's. For any wreck: a burn along a line (Lane), or one shaped like a sheet that was modelled for it (Sheet).
    // Amount 4 = black, and still there after a week of calm. At that amount a call is black to about 0.9 of its radius (at 0.9 it still adds 0.4), so 0.9 is what the lines below count with.
    public static class CrashSoot
    {
        public const float Lasting = 4f, BlackShare = 0.9f, StepM = 2f;

        /// <summary>a burn along a line: black to `half` each side of it, gone at half + rim. Gives back how many calls it took</summary>
        public static int Lane(Vector2 a, Vector2 b, float half, float rim, float amount = Lasting)
        {
            float r = Mathf.Max(1f, Mathf.Min(rim, half + rim)), side = Mathf.Max(0f, half + rim * 0.5f - BlackShare * r); var ab = b - a; float len = ab.magnitude; var d = len > 1e-3f ? ab / len : Vector2.up; var n = new Vector2(d.y, -d.x);
            float step = Mathf.Min(StepM, r * 0.5f); int along = Mathf.CeilToInt(len / step), across = Mathf.CeilToInt(2f * side / (r * 0.75f)), calls = 0;
            for (int i = 0; i <= along; i++) for (int j = 0; j <= across; j++)
            {
                var p = a + ab * (along > 0 ? (float)i / along : 0f) + n * (across > 0 ? Mathf.Lerp(-side, side, (float)j / across) : 0f); if (SnowSoot.Add(new Vector3(p.x, 0f, p.y), r, amount)) calls++;
            }
            // the lane's outline is a ruled line and read as one (stills of 12-30): outside it thinner soot of uneven reach, 0.5 to 2.5 m, the same for the same place
            for (int k = -1; k <= 1; k += 2) for (float m = 0f; m <= len; m += 1.5f)
            {
                var q = a + d * m; float h = Mathf.Repeat(Mathf.Sin(Mathf.Floor(q.x * 0.5f) * 12.9898f + Mathf.Floor(q.y * 0.5f) * 78.233f + k) * 43758.547f, 1f); float reach = 1f + 2.5f * h * h; var p = q + n * (k * (half + rim * 0.5f - 0.3f * reach));
                if (SnowSoot.Add(new Vector3(p.x, 0f, p.y), 1.3f * reach, 0.8f)) calls++;
            }
            return calls;
        }

        /// <summary>every burnt stamp a crash cut into the land gets its soot: the lane behind the wake hull and each fallen hull's own</summary>
        public static int Stamps(IReadOnlyList<LandStamp> list)
        {
            int calls = 0; foreach (var s in list) if (s.Tint > 0.5f) calls += Lane(s.A, s.B, s.HalfWidth, s.Rim); return calls;
        }

        /// <summary>a burn in the shape of a sheet (corners in the world, three to a face): the soot keeps inside its outline. Laid a little at a time: every step is a small piece of the
        /// work, so the caller can spread it over frames; calls[0] counts the calls. The soot is the same however it is spread</summary>
        public static IEnumerable<bool> Sheet(List<Vector3> v, int[] calls, float most = 2.5f)
        {
            // the outline: the edges only one face has (corners meet when they lie within 2 cm)
            (int, int) K(Vector3 p) => (Mathf.RoundToInt(p.x * 50f), Mathf.RoundToInt(p.z * 50f)); var edge = new Dictionary<((int, int), (int, int)), (int n, Vector2 a, Vector2 b)>();
            for (int i = 0; i + 2 < v.Count; i += 3) { if (i % 768 == 0) yield return true; for (int e = 0; e < 3; e++) { Vector3 p = v[i + e], q = v[i + (e + 1) % 3]; var kp = K(p); var kq = K(q); var k = kp.CompareTo(kq) < 0 ? (kp, kq) : (kq, kp); edge[k] = (edge.TryGetValue(k, out var o) ? o.n + 1 : 1, new Vector2(p.x, p.z), new Vector2(q.x, q.z)); } }
            var rim = new List<(Vector2 a, Vector2 b)>(); foreach (var x in edge.Values) if (x.n == 1) rim.Add((x.a, x.b)); if (rim.Count == 0) yield break; yield return true;
            // only the outline near a place counts (further off the radius is `most` anyway): each outline edge is kept in every `cellM` box it comes within `far` of
            float far = most * BlackShare + 0.01f; const float cellM = 2.5f; var near = new Dictionary<(int, int), List<int>>();
            for (int k = 0; k < rim.Count; k++) { var (ra, rb) = rim[k]; for (int z = Mathf.FloorToInt((Mathf.Min(ra.y, rb.y) - far) / cellM); z <= Mathf.FloorToInt((Mathf.Max(ra.y, rb.y) + far) / cellM); z++) for (int x = Mathf.FloorToInt((Mathf.Min(ra.x, rb.x) - far) / cellM); x <= Mathf.FloorToInt((Mathf.Max(ra.x, rb.x) + far) / cellM); x++) { if (!near.TryGetValue((x, z), out var l)) near[(x, z)] = l = new List<int>(); l.Add(k); } if (k % 256 == 255) yield return true; }
            const float grid = 0.5f; var done = new HashSet<(int, int)>();
            for (int i = 0; i + 2 < v.Count; i += 3)
            {
                if (i % 768 == 0) yield return true; Vector2 a = new Vector2(v[i].x, v[i].z), b = new Vector2(v[i + 1].x, v[i + 1].z), c = new Vector2(v[i + 2].x, v[i + 2].z); float area = (b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x); if (Mathf.Abs(area) < 1e-6f) continue;
                for (int gz = Mathf.CeilToInt(Mathf.Min(a.y, Mathf.Min(b.y, c.y)) / grid); gz * grid <= Mathf.Max(a.y, Mathf.Max(b.y, c.y)); gz++) for (int gx = Mathf.CeilToInt(Mathf.Min(a.x, Mathf.Min(b.x, c.x)) / grid); gx * grid <= Mathf.Max(a.x, Mathf.Max(b.x, c.x)); gx++)
                {
                    var p = new Vector2(gx * grid, gz * grid); float u = ((b.x - p.x) * (c.y - p.y) - (b.y - p.y) * (c.x - p.x)) / area, w = ((c.x - p.x) * (a.y - p.y) - (c.y - p.y) * (a.x - p.x)) / area; if (u < 0f || w < 0f || u + w > 1f || !done.Add((gx, gz))) continue;
                    float best = 1e9f; if (near.TryGetValue((Mathf.FloorToInt(p.x / cellM), Mathf.FloorToInt(p.y / cellM)), out var by)) foreach (int k in by) { var (ra, rb) = rim[k]; var ab = rb - ra; float t = ab.sqrMagnitude > 1e-6f ? Mathf.Clamp01(Vector2.Dot(p - ra, ab) / ab.sqrMagnitude) : 0f; best = Mathf.Min(best, (p - (ra + ab * t)).sqrMagnitude); }
                    float r = Mathf.Min(most, Mathf.Sqrt(best) / BlackShare); if (r < 0.3f) continue; if (SnowSoot.Add(new Vector3(p.x, 0f, p.y), r, Lasting)) calls[0]++; yield return true;
                }
            }
        }
    }
}
