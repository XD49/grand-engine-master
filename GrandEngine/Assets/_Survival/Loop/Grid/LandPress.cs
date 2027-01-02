using System;
using System.Collections.Generic;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Loop.Grid
{
    // GROUND-PRESS-1, the rule alone: no scene, no player, no clock. From the standing blocks and the seed's land it says how far the
    // land lies over or under where the seed laid it. The same blocks give the same land, in whatever order they were set, on every PC.
    //   - Under a block and "flat" m round it the land lies a lip under the block's top; from there it eases out over "blend" m.
    //   - It never moves more than "up" or "down". A block that stands deeper in the hill than "down" (it went there because its sides are
    //     foundation, see LevelBySides) cuts its own land as deep as "deep". Which block that is, is read from the seed's land, so nothing is kept of it.
    //   - Where blocks of two levels meet, the lower block sets the land and it climbs to the higher one over the blend; farther out the nearer block counts most.
    //   - A place may hold the land (hold 0 = it cannot move, 1 = free): the wreck's beds, water.
    public static class LandPress
    {
        public struct Rule
        {
            public float Up;
            public float Down;
            public float Deep;
            public float Flat;
            public float Blend;
            public float BlendDeep;
            public float Lip;
            public float Reach => Flat + Blend;
            /// <summary>How far a block that stands deep in the hill moves the land: its bank is higher, so it eases out over more land and stays one he can walk</summary>
            public float ReachDeep => Flat + Mathf.Max(Blend, BlendDeep);

            public Rule OfDeep()
            {
                var d = this;
                d.Blend = Mathf.Max(Blend, BlendDeep);
                return d;
            }
        }

        public readonly struct Block
        {
            public readonly float X;
            public readonly float Z;
            public readonly float Cos;
            public readonly float Sin;
            public readonly float Half;
            public readonly float Top;
            public readonly bool Deep;

            Block(in Block b, bool deep)
            {
                this = b;
                Deep = deep;
            }

            public Block AsDeep() => new Block(this, true);

            public Block(Vector3 middle, float yawDeg, float side, float top)
            {
                Deep = false;
                X = middle.x;
                Z = middle.z;
                Cos = Mathf.Cos(yawDeg * Mathf.Deg2Rad);
                Sin = Mathf.Sin(yawDeg * Mathf.Deg2Rad);
                Half = side * 0.5f;
                Top = top;
            }

            /// <summary>How far a point lies from the block's square, m; 0 inside it</summary>
            public float Off(float x, float z)
            {
                float dx = x - X;
                float dz = z - Z;
                float a = Mathf.Max(0f, Mathf.Abs(dx * Cos - dz * Sin) - Half);
                float b = Mathf.Max(0f, Mathf.Abs(dx * Sin + dz * Cos) - Half);
                return Mathf.Sqrt(a * a + b * b);
            }

            /// <summary>How far one goes from a point in a direction (length 1) before the block's square begins; at most far. 0: the point is in it</summary>
            public float Enter(Vector2 from, Vector2 dir, float far)
            {
                float dx = from.x - X;
                float dz = from.y - Z;
                float px = dx * Cos - dz * Sin;
                float pz = dx * Sin + dz * Cos;
                float vx = dir.x * Cos - dir.y * Sin;
                float vz = dir.x * Sin + dir.y * Cos;
                float a = 0f;
                float b = far;
                if (!Cut(px, vx, ref a, ref b) || !Cut(pz, vz, ref a, ref b))
                    return far;
                return a;
            }

            bool Cut(float p, float v, ref float a, ref float b)
            {
                if (Mathf.Abs(v) < 1e-6f)
                    return Mathf.Abs(p) <= Half;
                float t0 = (-Half - p) / v;
                float t1 = (Half - p) / v;
                a = Mathf.Max(a, Mathf.Min(t0, t1));
                b = Mathf.Min(b, Mathf.Max(t0, t1));
                return a <= b;
            }

            /// <summary>The box round everything it can move</summary>
            public Rect Box(float reach)
            {
                float r = Half * (Mathf.Abs(Cos) + Mathf.Abs(Sin)) + reach;
                return new Rect(X - r, Z - r, 2f * r, 2f * r);
            }
        }

        /// <summary>1 on the flat, eased to 0 over the blend</summary>
        public static float Share(float off, in Rule r)
        {
            if (off <= r.Flat + 1e-5f)
                return 1f;
            if (r.Blend <= 1e-4f || off >= r.Flat + r.Blend)
                return 0f;
            float t = (off - r.Flat) / r.Blend;
            return 1f - t * t * (3f - 2f * t);
        }

        /// <summary>How far the land lies from the seed's here. natural: the seed's snow top</summary>
        public static float Offset(List<Block> blocks, float x, float z, float natural, float hold, in Rule r)
        {
            float most = 0f;
            float low = float.MaxValue;
            float down = r.Down;
            var wide = r.OfDeep();
            double sum = 0;
            double weight = 0;
            for (int n = 0; n < blocks.Count; n++)
            {
                var b = blocks[n];
                float off = b.Off(x, z);
                float share = b.Deep ? Share(off, wide) : Share(off, r);
                if (share <= 0f)
                    continue;
                most = Mathf.Max(most, share);
                if (b.Deep)
                    down = Mathf.Max(down, Mathf.Lerp(r.Down, r.Deep, share));
                if (off <= r.Flat + 1e-5f)
                    low = Mathf.Min(low, b.Top - r.Lip);
                double near = off + 0.05;
                double q = share / (near * near * near * near);
                sum += q * (b.Top - r.Lip);
                weight += q;
            }
            if (most <= 0f || hold <= 0f)
                return 0f;
            float want = low < float.MaxValue ? low : (float)(sum / weight);
            // beside a lower block the land climbs to the higher one over the blend, or a lone point would stand up as a spike between the two
            float eased = want;
            for (int n = 0; n < blocks.Count; n++)
            {
                var b = blocks[n];
                float top = b.Top - r.Lip;
                if (top < want)
                    eased = Mathf.Min(eased, Mathf.Lerp(want, top, b.Deep ? Share(b.Off(x, z), wide) : Share(b.Off(x, z), r)));
            }
            want = eased;
            // a place that holds the land takes from how far it may move, the same as Level counts it
            return most * Mathf.Clamp(want - natural, -down * hold, r.Up * hold);
        }

        public static float Natural(GroundData g, int i, int j) => g.BaseGroundAt(i, j) + g.BaseSnowAt(i, j);

        // ---- on the land itself ----
        const float WetFullM = 0.75f; // a point this near water holds still, so the water's edge does not move between two points
        const float WetFadeM = 1.5f;

        /// <summary>What a write changed: a box of land points and how far each one moved</summary>
        public sealed class Change
        {
            public int I0, J0, I1, J1;
            public float X0, Z0, Cell;
            public float[] D;
            public int Points;
            public float MostUp, MostDown;
            public int W => I1 - I0 + 1;
            public int H => J1 - J0 + 1;
            public Rect Box => new Rect(X0, Z0, (W - 1) * Cell, (H - 1) * Cell);

            /// <summary>How far the land moved at this place, m</summary>
            public float At(float x, float z)
            {
                float u = (x - X0) / Cell;
                float v = (z - Z0) / Cell;
                if (u < 0f || v < 0f || u > W - 1 || v > H - 1)
                    return 0f;
                int i = Mathf.Min((int)u, W - 2);
                int j = Mathf.Min((int)v, H - 2);
                float a = Mathf.Lerp(D[j * W + i], D[j * W + i + 1], u - i);
                float b = Mathf.Lerp(D[(j + 1) * W + i], D[(j + 1) * W + i + 1], u - i);
                return Mathf.Lerp(a, b, v - j);
            }
        }

        /// <summary>Works the land out anew inside this box from every block that stands. Null: nothing moved.
        /// hold: how free the land is at a place (null: everywhere)</summary>
        public static Change Write(GroundData g, List<Block> all, Rect box, Func<float, float, float> hold, in Rule r)
        {
            int i0 = Mathf.Max(0, Mathf.FloorToInt((box.xMin - g.Origin.x) / g.Cell));
            int j0 = Mathf.Max(0, Mathf.FloorToInt((box.yMin - g.Origin.y) / g.Cell));
            int i1 = Mathf.Min(g.Nx - 1, Mathf.CeilToInt((box.xMax - g.Origin.x) / g.Cell));
            int j1 = Mathf.Min(g.Nz - 1, Mathf.CeilToInt((box.yMax - g.Origin.y) / g.Cell));
            if (i1 <= i0 || j1 <= j0)
                return null;
            var near = new List<Block>();
            foreach (var b in all)
            {
                if (!b.Box(r.ReachDeep).Overlaps(box))
                    continue;
                if (StandsDeep(g, b, hold, r))
                    near.Add(b.AsDeep());
                else if (b.Box(r.Reach).Overlaps(box))
                    near.Add(b);
            }
            var c = new Change { I0 = i0, J0 = j0, I1 = i1, J1 = j1, Cell = g.Cell, X0 = g.Origin.x + i0 * g.Cell, Z0 = g.Origin.y + j0 * g.Cell };
            c.D = new float[c.W * c.H];
            bool wet = near.Count > 0 && Wet(g, i0, j0, i1, j1);
            for (int j = j0; j <= j1; j++)
                for (int i = i0; i <= i1; i++)
                {
                    float x = g.Origin.x + i * g.Cell;
                    float z = g.Origin.y + j * g.Cell;
                    float free = 1f;
                    float now = 0f;
                    if (near.Count > 0)
                    {
                        if (hold != null)
                            free = hold(x, z);
                        if (wet)
                            free *= Dry(g, i, j);
                        now = Offset(near, x, z, Natural(g, i, j), free, r);
                    }
                    float was = g.LandAt(i, j);
                    if (now == was || (now != 0f && Mathf.Abs(now - was) < 1e-4f)) // back to the seed is back to the last bit
                        continue;
                    g.SetLand(i, j, now);
                    float d = now - was;
                    c.D[(j - j0) * c.W + i - i0] = d;
                    c.Points++;
                    c.MostUp = Mathf.Max(c.MostUp, d);
                    c.MostDown = Mathf.Min(c.MostDown, d);
                }
            if (c.Points == 0)
                return null;
            g.MarkSnowChanged(i0, j0, i1, j1);
            return c;
        }

        // does the seed's land under this block stand higher over its top than a block may cut by itself
        public static bool StandsDeep(GroundData g, in Block b, Func<float, float, float> hold, in Rule r)
        {
            if (r.Deep <= r.Down)
                return false;
            var box = b.Box(r.Flat);
            int i0 = Mathf.Max(0, Mathf.FloorToInt((box.xMin - g.Origin.x) / g.Cell));
            int j0 = Mathf.Max(0, Mathf.FloorToInt((box.yMin - g.Origin.y) / g.Cell));
            int i1 = Mathf.Min(g.Nx - 1, Mathf.CeilToInt((box.xMax - g.Origin.x) / g.Cell));
            int j1 = Mathf.Min(g.Nz - 1, Mathf.CeilToInt((box.yMax - g.Origin.y) / g.Cell));
            for (int j = j0; j <= j1; j++)
                for (int i = i0; i <= i1; i++)
                {
                    float x = g.Origin.x + i * g.Cell;
                    float z = g.Origin.y + j * g.Cell;
                    if (b.Off(x, z) > r.Flat + 1e-5f)
                        continue;
                    float cut = Natural(g, i, j) - (b.Top - r.Lip);
                    if (cut <= 0f)
                        continue;
                    float free = (hold != null ? hold(x, z) : 1f) * Dry(g, i, j);
                    if (cut > r.Down * free + 0.002f)
                        return true;
                }
            return false;
        }

        static int WetCells(GroundData g) => Mathf.CeilToInt((WetFullM + WetFadeM) / g.Cell);

        static bool Wet(GroundData g, int i0, int j0, int i1, int j1)
        {
            int m = WetCells(g);
            for (int j = Mathf.Max(0, j0 - m); j <= Mathf.Min(g.Nz - 1, j1 + m); j++)
                for (int i = Mathf.Max(0, i0 - m); i <= Mathf.Min(g.Nx - 1, i1 + m); i++)
                    if (g.WaterAt(i, j) != GroundData.NoWater)
                        return true;
            return false;
        }

        /// <summary>0 at water or ice, 1 clear of it</summary>
        public static float Dry(GroundData g, int i, int j)
        {
            int m = WetCells(g);
            float best = float.MaxValue;
            for (int b = Mathf.Max(0, j - m); b <= Mathf.Min(g.Nz - 1, j + m); b++)
                for (int a = Mathf.Max(0, i - m); a <= Mathf.Min(g.Nx - 1, i + m); a++)
                    if (g.WaterAt(a, b) != GroundData.NoWater)
                        best = Mathf.Min(best, (a - i) * (a - i) + (b - j) * (b - j));
            if (best == float.MaxValue)
                return 1f;
            float t = Mathf.Clamp01((Mathf.Sqrt(best) * g.Cell - WetFullM) / WetFadeM);
            return t * t * (3f - 2f * t);
        }

        /// <summary>The level a further block takes (the director 2 Jan). As Level says: past "down" it steps a whole metre up. But where enough of its
        /// four sides are foundation of one lower level, it goes in on that level, cut as deep as "deep". sides: the levels of the blocks it touches</summary>
        public static int LevelBySides(GroundData g, Vector3 middle, float yawDeg, float side, float level0, float letThrough, Func<float, float, float> hold, in Rule r, List<int> sides, int sidesNeeded, out float deepest)
        {
            int lv = Level(g, middle, yawDeg, side, level0, letThrough, hold, r, out deepest);
            foreach (int floor in sides)
            {
                if (floor >= lv || sides.FindAll(o => o == floor).Count < sidesNeeded)
                    continue;
                var d = r;
                d.Down = Mathf.Max(r.Down, r.Deep);
                if (Level(g, middle, yawDeg, side, level0, letThrough, hold, d, out _) > floor)
                    continue;
                deepest = Mathf.Max(0f, deepest - (lv - floor) * GridBuild.StepM);
                return floor;
            }
            return lv;
        }

        static readonly Vector2Int[] Four = { Vector2Int.right, Vector2Int.left, Vector2Int.up, Vector2Int.down };

        /// <summary>Would a deep block beside this square be left with fewer sides than it had to have. level: the block's level on a square, null = no block.
        /// deep: does that block lie lower than it might by itself. A deep block may itself always be taken up, so there is always one to begin with</summary>
        public static bool SideNeeded(Vector2Int k, Func<Vector2Int, int?> level, Func<Vector2Int, bool> deep, int sidesNeeded)
        {
            var floor = level(k);
            if (floor == null || deep(k))
                return false;
            foreach (var d in Four)
            {
                var q = k + d;
                if (level(q) != floor || !deep(q))
                    continue;
                int left = 0;
                foreach (var e in Four)
                    if (q + e != k && level(q + e) == floor)
                        left++;
                if (left < sidesNeeded)
                    return true;
            }
            return false;
        }

        /// <summary>The level (in half metres, always a whole metre) a block takes: the lowest at which the seed's land, cut as deep as it may be, nowhere
        /// stands over its top. deepest: how far its top then lies over the lowest land under it, raised as high as it may be</summary>
        public static int Level(GroundData g, Vector3 middle, float yawDeg, float side, float level0, float letThrough, Func<float, float, float> hold, in Rule r, out float deepest)
        {
            var b = new Block(middle, yawDeg, side, 0f);
            float high = float.MinValue;
            float low = float.MaxValue;
            var box = b.Box(r.Flat);
            int i0 = Mathf.Max(0, Mathf.FloorToInt((box.xMin - g.Origin.x) / g.Cell));
            int j0 = Mathf.Max(0, Mathf.FloorToInt((box.yMin - g.Origin.y) / g.Cell));
            int i1 = Mathf.Min(g.Nx - 1, Mathf.CeilToInt((box.xMax - g.Origin.x) / g.Cell));
            int j1 = Mathf.Min(g.Nz - 1, Mathf.CeilToInt((box.yMax - g.Origin.y) / g.Cell));
            for (int j = j0; j <= j1; j++)
                for (int i = i0; i <= i1; i++)
                {
                    float x = g.Origin.x + i * g.Cell;
                    float z = g.Origin.y + j * g.Cell;
                    float off = b.Off(x, z);
                    if (off > r.Flat + 1e-5f)
                        continue;
                    float free = (hold != null ? hold(x, z) : 1f) * Dry(g, i, j);
                    float n = Natural(g, i, j);
                    high = Mathf.Max(high, n - Mathf.Max(r.Down * free - r.Lip, letThrough));
                    if (off <= 0.05f)
                        low = Mathf.Min(low, n + r.Up * free);
                }
            int lv = high == float.MinValue ? 0 : Mathf.Max(0, 2 * Mathf.CeilToInt((high - level0) / (2f * GridBuild.StepM) - 1e-3f));
            deepest = low == float.MaxValue ? 0f : Mathf.Max(0f, level0 + lv * GridBuild.StepM - r.Lip - low);
            return lv;
        }
    }
}
