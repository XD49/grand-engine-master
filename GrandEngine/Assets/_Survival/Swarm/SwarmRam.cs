using System.Collections.Generic;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Swarm
{
    // CHARGER-WALLS-1 (home 12-30: "mend the charger's wall fault"): the charger's one question "which wall piece is ahead of me". Asked in its own direction,
    // over its whole width and over the whole way of the frame, so neither the map's axes nor the frame rate matter. It knows every wall piece (IBreakCell),
    // whatever its colliders are called. The walk and the charge ask it; the charge asks it before it asks for rocks and trees.
    public static class SwarmRam
    {
        public const float SideM = 0.3f; // pieces met within this much of the first one lie side by side: the one dead ahead goes
        static readonly List<Collider> parts = new List<Collider>(); static readonly Vector2[] quad = new Vector2[4]; static readonly List<Vector2> poly = new List<Vector2>(), cut = new List<Vector2>();
        static readonly List<(IBreakCell C, float S, float T, float Mid, float Low)> met = new List<(IBreakCell, float, float, float, float)>();

        /// <summary>The standing wall piece a body at `at` (its feet's middle) meets within `far` m ahead of its front, going along `fwd` (flat, length 1), or null</summary>
        public static IBreakCell Ahead(Vector3 at, Vector3 fwd, Vector3 bodyM, float far)
        {
            float half = bodyM.x * 0.5f, front = bodyM.z * 0.5f, reach = front + far + SideM, low = at.y - 0.5f, high = at.y + 0.6f + bodyM.y; var side = Vector3.Cross(Vector3.up, fwd); var all = BreakCells.All; met.Clear(); float first = float.MaxValue;
            for (int i = 0; i < all.Count; i++)
            {
                var c = all[i]; if (c == null || !c.Blocking) continue; var b = c.Bounds; var d = b.center - at; float r = b.extents.x + b.extents.z, ds = Vector3.Dot(d, fwd), dt = Vector3.Dot(d, side);
                if (ds < front - r || ds > reach + r || Mathf.Abs(dt) > half + r) continue; // far off: the cheap test
                float s = float.MaxValue, t = float.MaxValue; bool any = false; parts.Clear(); if (c is Component k && k) k.GetComponentsInChildren(parts);
                foreach (var p in parts)
                {
                    if (!p.enabled || p.isTrigger) continue; any = true; var pb = p.bounds; if (pb.min.y > high || pb.max.y < low) continue; // over its back or under its feet
                    if (p is BoxCollider bc) for (int y = -1; y <= 1; y += 2) { for (int q = 0; q < 4; q++) quad[q] = Flat(p.transform.TransformPoint(bc.center + Vector3.Scale(bc.size * 0.5f, Corner(q, y))) - at, fwd, side); Meet(front, half, ref s, ref t); }
                    else { for (int q = 0; q < 4; q++) quad[q] = Flat(pb.center + Vector3.Scale(pb.extents, Corner(q, 0)) - at, fwd, side); Meet(front, half, ref s, ref t); }
                }
                if (!any && b.min.y <= high && b.max.y >= low) { for (int q = 0; q < 4; q++) quad[q] = Flat(b.center + Vector3.Scale(b.extents, Corner(q, 0)) - at, fwd, side); Meet(front, half, ref s, ref t); } // a piece with no collider: its box
                if (s > reach) continue; met.Add((c, s, t, Mathf.Abs(dt), b.min.y)); first = Mathf.Min(first, s);
            }
            if (first > front + far) return null;
            int best = -1; for (int i = 0; i < met.Count; i++) if (met[i].S <= first + SideM && (best < 0 || Before(i, best))) best = i;
            var got = met[best].C; met.Clear(); return got;
        }
        // the one its middle line meets; two on the line: the nearer middle; one on the other: the lower
        static bool Before(int a, int b)
        {
            var A = met[a]; var B = met[b]; if (Mathf.Abs(A.T - B.T) > 0.001f) return A.T < B.T; if (Mathf.Abs(A.Mid - B.Mid) > 0.001f) return A.Mid < B.Mid; return A.Low < B.Low;
        }
        static Vector3 Corner(int q, int y) => new Vector3(q == 0 || q == 3 ? -1f : 1f, y, q < 2 ? -1f : 1f);
        static Vector2 Flat(Vector3 v, Vector3 fwd, Vector3 side) => new Vector2(Vector3.Dot(v, fwd), Vector3.Dot(v, side)); // x: ahead, y: aside
        // the part of the four-sided shape that lies before its front and within its width: how far ahead it begins, how far aside its nearest point is
        static void Meet(float front, float half, ref float s, ref float t)
        {
            poly.Clear(); foreach (var v in quad) poly.Add(v); Cut(1f, 0f, front); Cut(0f, 1f, -half); Cut(0f, -1f, -half); if (poly.Count == 0) return;
            float lo = float.MaxValue, hi = float.MinValue; foreach (var v in poly) { s = Mathf.Min(s, v.x); lo = Mathf.Min(lo, v.y); hi = Mathf.Max(hi, v.y); }
            t = Mathf.Min(t, lo <= 0f && hi >= 0f ? 0f : Mathf.Min(Mathf.Abs(lo), Mathf.Abs(hi)));
        }
        // keeps what lies on the far side of the line a x + b y = c
        static void Cut(float a, float b, float c)
        {
            cut.Clear(); for (int i = 0; i < poly.Count; i++) { var p = poly[i]; var q = poly[(i + 1) % poly.Count]; float dp = a * p.x + b * p.y - c, dq = a * q.x + b * q.y - c; if (dp >= 0f) cut.Add(p); if (dp >= 0f != dq >= 0f) cut.Add(Vector2.Lerp(p, q, dp / (dp - dq))); }
            poly.Clear(); poly.AddRange(cut);
        }
    }
}
