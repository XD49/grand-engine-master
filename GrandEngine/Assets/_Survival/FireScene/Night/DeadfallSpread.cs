using System;
using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Fire;
using UnityEngine;

[assembly: GE.Survival.Core.SheetRowsFrom(typeof(GE.Survival.FireScene.DeadfallSpreadRows))]

namespace GE.Survival.FireScene
{
    // LESS-WOOD-1 (the director, 30 Dec: "someplace have like 20 sticks under 1 tree. It just too much"): the wood of the wreck's dead trees
    // lies as the forest's does. A few sticks under the trunk, the others farther out round the tree, and nothing in a trunk, in the hull, in water or on a fire.
    [Serializable]
    public sealed class DeadfallSpreadSettings
    {
        public float stock = 22f;
        public float sticksUnder = 3f;
        public float twigsUnder = 3f;
        public float nearM = 2.5f;
        public float farM = 7f;
    }

    static class DeadfallSpreadRows
    {
        static void Rows()
        {
            SheetRows.SwStatic("forest.wreck_spread", () => Deadfall.SpreadOn, v => Deadfall.SpreadOn = v); // LESS-WOOD-1, off: all of a tree's wood lies under it, as before
            SheetRows.Where<DeadfallSpreadSettings>(() => new[] { Deadfall.Spread });
            SheetRows.H<DeadfallSpreadSettings>("forest.wreck_stock", s => s.stock, (s, v) => s.stock = v);
            SheetRows.H<DeadfallSpreadSettings>("forest.wreck_sticks_under", s => s.sticksUnder, (s, v) => s.sticksUnder = v);
            SheetRows.H<DeadfallSpreadSettings>("forest.wreck_twigs_under", s => s.twigsUnder, (s, v) => s.twigsUnder = v);
            SheetRows.H<DeadfallSpreadSettings>("forest.wreck_spread_near_m", s => s.nearM, (s, v) => s.nearM = v);
            SheetRows.H<DeadfallSpreadSettings>("forest.wreck_spread_far_m", s => s.farM, (s, v) => s.farM = v);
        }
    }

    public sealed partial class Deadfall
    {
        /// <summary>The switch forest.wreck_spread, off</summary>
        public static bool SpreadOn;
        public static readonly DeadfallSpreadSettings Spread = new DeadfallSpreadSettings();

        /// <summary>A trunk on the ground plan, from A to B (the same point: it stands), R from its middle line to its outside</summary>
        public struct Trunk { public Vector2 A, B; public float R; public bool Stands; }
        public delegate bool TrunksNear(Vector2 at, float r, List<Trunk> into);
        /// <summary>The forest's own trunks round a spot. False: the forest there is not all made yet. Null: no forest</summary>
        public static TrunksNear ForestTrunks;

        const float CapM = 1.5f, FireM = 1.5f, WaitS = 1f; // the forest's own circle (litter_area_m); no piece so near a fire; the forest has this long to say what stands in it
        const int Tries = 24;
        readonly float born = Time.time;
        readonly List<Trunk> trunks = new List<Trunk>();
        readonly List<WoodPiece> round = new List<WoodPiece>();

        public static float Far => Mathf.Max(Spread.nearM, Spread.farM);
        /// <summary>How far from its tree a piece may lie and still count as the tree's</summary>
        public static float Reach(Tree t) => (SpreadOn ? Mathf.Max(t.Radius, Far) : t.Radius) + 1f;

        // the sheet's stock, in the tree's own shares of kindling and sticks
        static Vector3Int CapOf(Vector3Int own)
        {
            if (!SpreadOn) return own;
            int all = Mathf.Max(0, Mathf.RoundToInt(Spread.stock)), sum = own.x + own.y + own.z, twigs = sum > 0 ? Mathf.RoundToInt((float)all * own.x / sum) : 0;
            return new Vector3Int(twigs, all - twigs, 0);
        }

        // what stands and lies round the tree: read once for all the pieces it lays now. False: ask again later
        bool Survey(Tree t)
        {
            trunks.Clear(); round.Clear(); var c = new Vector2(t.At.x, t.At.z); float r = Reach(t) + CapM + 1f;
            if (Time.time - born < WaitS || (ForestTrunks != null && !ForestTrunks(c, r, trunks))) return false;
            foreach (var o in Trees) if (o.Stand != null && !o.Felled && Flat(o.At - t.At).magnitude < r) { var p = new Vector2(o.At.x, o.At.z); trunks.Add(new Trunk { A = p, B = p, R = o.Stand.ButtCm * 0.005f * SizeLook.Wood, Stands = true }); }
            foreach (var p in rig.W.Pieces) if (!p.Held && !p.Stone && Flat(p.Mid - t.At).magnitude < r + 1f) round.Add(p);
            return true;
        }

        // a place for one more piece of this kind, or none now
        bool Spot(Tree t, string kind, float len, bool downwind, Vector2 windToward, out Vector3 at, out Vector3 dir)
        {
            int cap = Mathf.RoundToInt(kind == "stick" ? Spread.sticksUnder : Spread.twigsUnder); bool capped = kind == "stick" || cap > 0; var r = t.Rng; int under = 0;
            foreach (var p in round) if (p.Kind == kind && Flat(p.Mid - t.At).magnitude < Spread.nearM) under++;
            bool foot = !capped || under < cap; bool found = false; int least = int.MaxValue; at = dir = default;
            for (int k = 0; k < Tries; k++)
            {
                if (k == Tries / 2 && foot && capped) foot = false; // no room under it: farther out
                float ang = (float)r.NextDouble() * Mathf.PI * 2f, u = (float)r.NextDouble(), yaw = (float)r.NextDouble() * 360f, rr = foot ? Mathf.Max(t.Radius * Mathf.Sqrt(u), t.Stand != null ? t.Stand.ButtCm * 0.006f * SizeLook.Wood + 0.15f : 0.3f) : Mathf.Sqrt(Mathf.Lerp(Spread.nearM * Spread.nearM, Far * Far, u));
                var c = t.At + new Vector3(Mathf.Cos(ang), 0f, Mathf.Sin(ang)) * rr; if (foot && downwind) c += new Vector3(windToward.x, 0f, windToward.y) * t.Radius * 0.4f;
                var d = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward; int crowd = capped && !foot ? Crowd(c, kind, cap) : 0;
                if (crowd >= least || InTrunk(c, d, len) || OnFire(c, len) || !Open(c, d, len)) continue;
                found = true; least = crowd; at = c; dir = d; if (crowd == 0) break; // else the least crowded of them
            }
            return found;
        }
        // how many pieces too many there would be, under any one trunk or in the circle round the spot
        int Crowd(Vector3 c, string kind, int cap)
        {
            var q = new Vector2(c.x, c.z); int worst = 0, n = 1;
            foreach (var p in round) if (p.Kind == kind && Flat(p.Mid - c).magnitude <= CapM) n++; worst = Mathf.Max(worst, n - cap);
            foreach (var t in trunks) if (t.Stands && (q - t.A).magnitude - t.R <= CapM) { n = 1; foreach (var p in round) if (p.Kind == kind && (new Vector2(p.Mid.x, p.Mid.z) - t.A).magnitude - t.R <= CapM) n++; worst = Mathf.Max(worst, n - cap); }
            return worst;
        }
        // a standing or fallen trunk, or a thick piece of lying wood
        bool InTrunk(Vector3 c, Vector3 d, float len)
        {
            for (int k = -2; k <= 2; k++) { var w = c + d * (len * 0.25f * k); var q = new Vector2(w.x, w.z); foreach (var t in trunks) if (FromLine(q, t.A, t.B) < t.R + 0.05f) return true; foreach (var p in round) if (p.R > 0.05f && FromLine(q, new Vector2(p.A.x, p.A.z), new Vector2(p.B.x, p.B.z)) < p.R + 0.05f) return true; }
            return false;
        }
        /// <summary>From a point to a line's piece, m. Pure</summary>
        public static float FromLine(Vector2 p, Vector2 a, Vector2 b) { var ab = b - a; float l = ab.sqrMagnitude; return (p - a - ab * (l > 1e-6f ? Mathf.Clamp01(Vector2.Dot(p - a, ab) / l) : 0f)).magnitude; }
        bool OnFire(Vector3 c, float len) { foreach (var p in round) if (p.AnyHot && FromLine(new Vector2(c.x, c.z), new Vector2(p.A.x, p.A.z), new Vector2(p.B.x, p.B.z)) < FireM + len * 0.5f) return true; return false; }
        // dry ground of the window with open sky over the whole piece: nothing solid stands on it or hangs over it (the hull, a bank, a rock)
        bool Open(Vector3 c, Vector3 d, float len)
        {
            for (int k = -1; k <= 1; k++)
            {
                var w = c + d * (len * 0.5f * k); if (g == null) continue; if (!g.Contains(w.x, w.z)) return false;
                g.Nearest(w.x, w.z, out int i, out int j); if (g.WaterAt(i, j) > GroundData.NoWater * 0.5f || g.IceAt(i, j) > 0f || g.Kind(w.x, w.z) == GroundKind.Ice) return false;
                foreach (var h in Physics.RaycastAll(new Vector3(w.x, g.SurfaceHeight(w.x, w.z) + 30.3f, w.z), Vector3.down, 30f, ~0, QueryTriggerInteraction.Ignore)) if (h.collider.name != "body keep-out" && !h.collider.GetComponentInParent<CharacterController>()) return false;
            }
            return true;
        }
    }
}
