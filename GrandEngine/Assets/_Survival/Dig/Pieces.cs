using System.Collections.Generic;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Dig
{
    public enum PieceKind { Wall, Floor, Roof }

    // Which snap points may join: a wall end to a wall end, an edge to an edge, a "stand" (a bottom onto a top).
    public enum SnapTag { WallEnd, Edge, Stand }

    public struct SnapPoint
    {
        public Vector3 Local; public Vector3 Dir; public SnapTag Tag;
        public SnapPoint(Vector3 local, Vector3 dir, SnapTag tag) { Local = local; Dir = dir; Tag = tag; }
    }

    // The shape of one building piece: a box, its pivot, its snap points and where its posts stand.
    //   Wall:  pivot at the bottom centre, 2 m along local x; posts under both ends.
    //   Floor: pivot at the TOP centre (you stand on it); posts under the four corners.
    //   Roof:  pivot at the bottom centre; no posts (it rests on what is under its edges: snow banks, a wall top).
    public sealed class PieceShape
    {
        public PieceKind Kind; public Vector3 Size; public Vector3 BoxCentre; public SnapPoint[] Snaps; public Vector2[] Posts; public float PostTop;

        public static PieceShape Make(PieceKind k, PieceSettings s)
        {
            var p = new PieceShape { Kind = k };
            if (k == PieceKind.Wall)
            {
                var z = s.wallSize; p.Size = z; p.BoxCentre = new Vector3(0f, z.y * 0.5f, 0f); float hx = z.x * 0.5f;
                p.Snaps = new[]
                {
                    new SnapPoint(new Vector3(hx, 0f, 0f), Vector3.right, SnapTag.WallEnd), new SnapPoint(new Vector3(-hx, 0f, 0f), Vector3.left, SnapTag.WallEnd),
                    new SnapPoint(Vector3.zero, Vector3.down, SnapTag.Stand), new SnapPoint(new Vector3(0f, z.y, 0f), Vector3.up, SnapTag.Stand),
                };
                p.Posts = new[] { new Vector2(hx - 0.06f, 0f), new Vector2(-hx + 0.06f, 0f) }; p.PostTop = 0f;
            }
            else if (k == PieceKind.Floor)
            {
                var z = s.floorSize; p.Size = z; p.BoxCentre = new Vector3(0f, -z.y * 0.5f, 0f); float hx = z.x * 0.5f, hz = z.z * 0.5f;
                p.Snaps = Edges(hx, hz, 0f, Vector3.up);
                p.Posts = new[] { new Vector2(hx - 0.1f, hz - 0.1f), new Vector2(-hx + 0.1f, hz - 0.1f), new Vector2(hx - 0.1f, -hz + 0.1f), new Vector2(-hx + 0.1f, -hz + 0.1f) };
                p.PostTop = -z.y;
            }
            else
            {
                var z = s.roofSize; p.Size = z; p.BoxCentre = new Vector3(0f, z.y * 0.5f, 0f);
                p.Snaps = Edges(z.x * 0.5f, z.z * 0.5f, 0f, Vector3.down);
                p.Posts = new Vector2[0]; p.PostTop = 0f;
            }
            return p;
        }

        // four edge midpoints facing out (Edge), plus the same points facing up or down (Stand: a wall stands on a floor edge,
        // a roof edge rests on a wall top)
        static SnapPoint[] Edges(float hx, float hz, float y, Vector3 stand) => new[]
        {
            new SnapPoint(new Vector3(hx, y, 0f), Vector3.right, SnapTag.Edge), new SnapPoint(new Vector3(-hx, y, 0f), Vector3.left, SnapTag.Edge),
            new SnapPoint(new Vector3(0f, y, hz), Vector3.forward, SnapTag.Edge), new SnapPoint(new Vector3(0f, y, -hz), Vector3.back, SnapTag.Edge),
            new SnapPoint(new Vector3(hx, y, 0f), stand, SnapTag.Stand), new SnapPoint(new Vector3(-hx, y, 0f), stand, SnapTag.Stand),
            new SnapPoint(new Vector3(0f, y, hz), stand, SnapTag.Stand), new SnapPoint(new Vector3(0f, y, -hz), stand, SnapTag.Stand),
        };

        public Vector3 World(Vector3 pos, float yaw, Vector3 local) => pos + Quaternion.Euler(0f, yaw, 0f) * local;
    }

    // A piece as the rules see it (placed or ghost).
    public struct PiecePose { public PieceShape Shape; public Vector3 Pos; public float Yaw; }

    public static class PieceRules
    {
        // Free placement height from the ground under the piece (real height: surface = ground + snow).
        //   floor top = highest surface under its corners and centre + clearance (posts reach down from there)
        //   wall bottom = lowest surface along it (it is set into the higher snow, never floats)
        //   roof bottom = highest surface around its edges (it rests on the banks of a trench)
        public static float RestHeight(GroundData d, PieceShape s, Vector2 xz, float yaw, PieceSettings set)
        {
            var q = Quaternion.Euler(0f, yaw, 0f); float hx = s.Size.x * 0.5f, hz = s.Size.z * 0.5f;
            float Surf(float lx, float lz) { var w = q * new Vector3(lx, 0f, lz); return d.SurfaceHeight(xz.x + w.x, xz.y + w.z); }
            if (s.Kind == PieceKind.Floor)
            {
                float m = Surf(0f, 0f);
                foreach (var c in new[] { new Vector2(hx, hz), new Vector2(-hx, hz), new Vector2(hx, -hz), new Vector2(-hx, -hz) }) m = Mathf.Max(m, Surf(c.x, c.y));
                return m + set.floorClearance;
            }
            if (s.Kind == PieceKind.Wall)
            {
                float m = float.MaxValue; for (int k = 0; k <= 4; k++) m = Mathf.Min(m, Surf(Mathf.Lerp(-hx, hx, k / 4f), 0f));
                return m - 0.05f;
            }
            float r = float.MinValue;
            for (int k = 0; k < 8; k++)
            {
                float a = k * Mathf.PI / 4f; float lx = Mathf.Clamp(Mathf.Cos(a) * hx * 1.5f, -hx, hx), lz = Mathf.Clamp(Mathf.Sin(a) * hz * 1.5f, -hz, hz);
                r = Mathf.Max(r, Surf(lx, lz));
            }
            return r;
        }

        // length of each post from the piece down to the HARD ground (through the snow), never below 0
        public static float[] PostLengths(GroundData d, PiecePose p)
        {
            var s = p.Shape; var res = new float[s.Posts.Length]; var q = Quaternion.Euler(0f, p.Yaw, 0f);
            for (int k = 0; k < res.Length; k++)
            {
                var w = p.Pos + q * new Vector3(s.Posts[k].x, s.PostTop, s.Posts[k].y);
                res[k] = Mathf.Max(0f, w.y - d.GroundHeight(w.x, w.z));
            }
            return res;
        }

        // Find the nearest pair of matching snap points (same tag, facing each other) between the ghost and any placed piece,
        // trying the ghost turned to the placed piece's yaw + a multiple of 90 nearest its own. Returns the placed index or -1.
        public static int Snap(PiecePose ghost, IList<PiecePose> placed, float maxDist, out Vector3 pos, out float yaw)
        {
            pos = ghost.Pos; yaw = ghost.Yaw; int found = -1; float best = maxDist;
            for (int n = 0; n < placed.Count; n++)
            {
                var t = placed[n];
                float y = t.Yaw + Mathf.Round(Mathf.DeltaAngle(t.Yaw, ghost.Yaw) / 90f) * 90f;
                var qg = Quaternion.Euler(0f, y, 0f); var qt = Quaternion.Euler(0f, t.Yaw, 0f);
                foreach (var a in ghost.Shape.Snaps)
                {
                    var wa = ghost.Pos + qg * a.Local; var da = qg * a.Dir;
                    foreach (var b in t.Shape.Snaps)
                    {
                        if (a.Tag != b.Tag) continue;
                        var db = qt * b.Dir; if (Vector3.Dot(da, db) > -0.7f) continue;
                        // height counts for less than the distance across: a ghost resting on the ground beside a raised floor still finds its edge
                        var wb = t.Pos + qt * b.Local; var dv = wb - wa; float dist = Mathf.Sqrt(dv.x * dv.x + dv.z * dv.z + 0.12f * dv.y * dv.y);
                        if (dist < best) { best = dist; found = n; pos = ghost.Pos + (wb - wa); yaw = y; }
                    }
                }
            }
            return found;
        }

        // world-space box of a piece (centre, half size, rotation) for overlap checks
        public static void Box(PiecePose p, out Vector3 centre, out Vector3 half, out Quaternion rot)
        {
            rot = Quaternion.Euler(0f, p.Yaw, 0f); centre = p.Pos + rot * p.Shape.BoxCentre; half = p.Shape.Size * 0.5f;
        }
    }
}
