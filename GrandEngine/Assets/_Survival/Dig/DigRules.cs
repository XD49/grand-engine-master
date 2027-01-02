using System;
using System.Collections.Generic;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Dig
{
    // One cell's change in a plan.
    public struct CellDelta { public int I, J; public float Ground, Snow; }

    // What one swing will do, worked out before it is done: the ghost draws it, the strike applies it (eased over the crumble
    // time), the tests apply it at once. Volumes are m^3.
    public sealed class DigPlan
    {
        public readonly List<CellDelta> Cells = new List<CellDelta>();
        readonly Dictionary<int, int> at = new Dictionary<int, int>();
        public float SoilGained, SoilSpent, SnowMoved;
        public int Blocked;           // cells the tool could not change (rock)
        public int Limited;           // cells already at the depth or height limit
        public bool NoSoil;           // wanted to fill but had nothing to fill with
        public bool HitRock;          // most of the brush was rock (the tool rings off it)
        public GroundKind Softest = GroundKind.Rock; // the easiest ground the tool bit (crumbs colour, sound)
        public bool HitSnowOnly = true;
        public float NetSoil => SoilGained - SoilSpent;
        public bool Empty => Cells.Count == 0;
        public int MinI = int.MaxValue, MinJ = int.MaxValue, MaxI = int.MinValue, MaxJ = int.MinValue;

        public void Add(GroundData d, int i, int j, float ground, float snow)
        {
            if (ground == 0f && snow == 0f) return;
            int n = d.Index(i, j);
            if (at.TryGetValue(n, out int k)) { var c = Cells[k]; c.Ground += ground; c.Snow += snow; Cells[k] = c; }
            else { at[n] = Cells.Count; Cells.Add(new CellDelta { I = i, J = j, Ground = ground, Snow = snow }); }
            MinI = Mathf.Min(MinI, i); MinJ = Mathf.Min(MinJ, j); MaxI = Mathf.Max(MaxI, i); MaxJ = Mathf.Max(MaxJ, j);
        }

        public float DeltaAt(GroundData d, int i, int j, bool surface)
        {
            if (!at.TryGetValue(d.Index(i, j), out int k)) return 0f;
            return surface ? Cells[k].Ground + Cells[k].Snow : Cells[k].Ground;
        }

        // apply this share (0..1) of every change
        public void Apply(GroundData d, float share = 1f)
        {
            if (share <= 0f) return;
            foreach (var c in Cells)
            {
                if (c.Ground != 0f) d.ChangeGround(c.I, c.J, c.Ground * share);
                if (c.Snow != 0f) d.ChangeSnow(c.I, c.J, c.Snow * share);
            }
        }
    }

    // The ground tools as pure rules on a GroundData (no Unity objects; tested in EditMode).
    // Dig: snow first (piled on a ring just outside the brush), then the ground by its hardness; rock does not give.
    // Raise: puts dug soil back, limited by what you carry. Level: cuts and fills toward one height.
    // Slump: dug or piled ground steeper than the slump angle slides down (volume kept), so pits and piles never go vertical.
    public static class DigRules
    {
        // brush strength at distance r: 1 inside the flat core, a smooth cosine to 0 at the radius
        public static float Weight(float r, float radius, float flatCore)
        {
            if (r >= radius) return 0f;
            float t = (r / radius - flatCore) / Mathf.Max(0.0001f, 1f - flatCore);
            return t <= 0f ? 1f : 0.5f * (1f + Mathf.Cos(Mathf.PI * t));
        }

        static void ForCells(GroundData d, Vector2 c, float radius, Action<int, int, float, float> f)
        {
            int i0 = Mathf.FloorToInt((c.x - radius - d.Origin.x) / d.Cell), i1 = Mathf.CeilToInt((c.x + radius - d.Origin.x) / d.Cell);
            int j0 = Mathf.FloorToInt((c.y - radius - d.Origin.y) / d.Cell), j1 = Mathf.CeilToInt((c.y + radius - d.Origin.y) / d.Cell);
            for (int j = j0; j <= j1; j++) for (int i = i0; i <= i1; i++)
            {
                if (!d.InRange(i, j)) continue;
                float r = Vector2.Distance(c, new Vector2(d.Origin.x + i * d.Cell, d.Origin.y + j * d.Cell));
                if (r < radius) f(i, j, r, 0f);
            }
        }

        // the snow part of a swing at one cell; returns the share of the swing's effort left for the ground
        static float TakeSnow(GroundData d, DigPlan p, int i, int j, float effort, GroundToolSettings s)
        {
            float sn = d.SnowAt(i, j); if (sn <= 0f || effort <= 0f) return effort;
            float take = Mathf.Min(sn, s.snowPerSwing * effort);
            p.Add(d, i, j, 0f, -take); p.SnowMoved += take * d.Cell * d.Cell;
            return effort - take / Mathf.Max(0.0001f, s.snowPerSwing);
        }

        static void NoteBite(DigPlan p, GroundKind k)
        {
            p.HitSnowOnly = false;
            if (p.Softest == GroundKind.Rock || (k == GroundKind.Rubble) || ((k == GroundKind.FrozenSoil || k == GroundKind.TornEarth) && p.Softest == GroundKind.Ice)) p.Softest = k;
        }

        public static DigPlan Dig(GroundData d, Vector2 c, float radius, GroundToolSettings s)
        {
            var p = new DigPlan(); float area = d.Cell * d.Cell, wAll = 0f, wRock = 0f;
            ForCells(d, c, radius, (i, j, r, _) =>
            {
                float w = Weight(r, radius, s.flatCore); if (w <= 0f) return; wAll += w;
                float effort = TakeSnow(d, p, i, j, w, s);
                if (effort <= 1e-4f) return;
                var k = d.KindAt(i, j); float h = s.Hardness(k);
                if (h <= 0f) { p.Blocked++; wRock += w; return; }
                float floor = d.LandGroundAt(i, j) - s.maxDepth;
                float take = Mathf.Min(s.digPerSwing * h * effort, d.GroundAt(i, j) - floor);
                if (take <= 1e-5f) { p.Limited++; return; }
                p.Add(d, i, j, -take, 0f); p.SoilGained += take * area; NoteBite(p, k);
            });
            p.HitRock = wAll > 0f && wRock > 0.5f * wAll;
            PileSnowOnRim(d, c, radius, s, p);
            return p;
        }

        public static DigPlan Raise(GroundData d, Vector2 c, float radius, GroundToolSettings s, float soil)
        {
            var p = new DigPlan(); float area = d.Cell * d.Cell, total = 0f;
            var want = new List<(int i, int j, float v)>();
            ForCells(d, c, radius, (i, j, r, _) =>
            {
                float w = Weight(r, radius, s.flatCore); if (w <= 0f) return;
                if (s.Hardness(d.KindAt(i, j)) <= 0f) { p.Blocked++; return; } // nothing is piled on bare rock (it could never be dug back)
                float v = Mathf.Min(s.raisePerSwing * w, d.LandGroundAt(i, j) + s.maxRaise - d.GroundAt(i, j));
                if (v <= 1e-5f) { p.Limited++; return; }
                want.Add((i, j, v)); total += v * area;
            });
            if (total <= 0f) return p;
            if (soil <= 1e-6f) { p.NoSoil = true; return p; }
            float scale = Mathf.Min(1f, soil / total);
            foreach (var x in want) p.Add(d, x.i, x.j, x.v * scale, 0f);
            p.SoilSpent = total * scale; p.NoSoil = scale < 1f;
            return p;
        }

        public static DigPlan Level(GroundData d, Vector2 c, float radius, float target, GroundToolSettings s, float soil)
        {
            var p = new DigPlan(); float area = d.Cell * d.Cell, fillTotal = 0f;
            var fills = new List<(int i, int j, float v)>();
            ForCells(d, c, radius, (i, j, r, _) =>
            {
                float w = Weight(r, radius, s.flatCore); if (w <= 0f) return;
                float effort = TakeSnow(d, p, i, j, w, s);
                if (effort <= 1e-4f) return;
                float g = d.GroundAt(i, j), diff = target - g;
                if (Mathf.Abs(diff) < 0.005f) return;
                var k = d.KindAt(i, j); float h = s.Hardness(k);
                if (h <= 0f) { p.Blocked++; return; }
                if (diff < 0f)
                {
                    float cut = Mathf.Min(-diff, s.levelPerSwing * h * effort, g - (d.LandGroundAt(i, j) - s.maxDepth));
                    if (cut <= 1e-5f) { p.Limited++; return; }
                    p.Add(d, i, j, -cut, 0f); p.SoilGained += cut * area; NoteBite(p, k);
                }
                else
                {
                    float fill = Mathf.Min(diff, s.levelPerSwing * effort, d.LandGroundAt(i, j) + s.maxRaise - g);
                    if (fill <= 1e-5f) { p.Limited++; return; }
                    fills.Add((i, j, fill)); fillTotal += fill * area;
                }
            });
            if (fillTotal > 0f)
            {
                float have = soil + p.SoilGained;
                float scale = have <= 0f ? 0f : Mathf.Min(1f, have / fillTotal);
                foreach (var x in fills) p.Add(d, x.i, x.j, x.v * scale, 0f);
                p.SoilSpent = fillTotal * scale; p.NoSoil = scale < 1f;
            }
            PileSnowOnRim(d, c, radius, s, p);
            return p;
        }

        // the snow a swing moved lands evenly on the ring just outside the brush (volume kept)
        static void PileSnowOnRim(GroundData d, Vector2 c, float radius, GroundToolSettings s, DigPlan p)
        {
            if (p.SnowMoved <= 0f) return;
            var ring = new List<(int, int)>();
            float outer = radius + Mathf.Max(d.Cell, s.snowRimWidth);
            ForCells(d, c, outer, (i, j, r, _) => { if (r >= radius) ring.Add((i, j)); });
            if (ring.Count == 0) { p.SnowMoved = 0f; return; }
            float each = p.SnowMoved / (ring.Count * d.Cell * d.Cell);
            foreach (var (i, j) in ring) p.Add(d, i, j, 0f, each);
        }

        // One pass of slumping over the cells [i0..i1] x [j0..j1]. Only pairs where the player changed at least one cell take part,
        // so the world as made is never touched by it. Returns the volume moved, m^3.
        public static float Slump(GroundData d, int i0, int j0, int i1, int j1, GroundToolSettings s)
        {
            i0 = Mathf.Max(0, i0); j0 = Mathf.Max(0, j0); i1 = Mathf.Min(d.Nx - 1, i1); j1 = Mathf.Min(d.Nz - 1, j1);
            float maxG = d.Cell * Mathf.Tan(s.slumpDeg * Mathf.Deg2Rad), maxS = d.Cell * Mathf.Tan(s.snowSlumpDeg * Mathf.Deg2Rad);
            float moved = 0f;
            for (int j = j0; j <= j1; j++) for (int i = i0; i <= i1; i++)
            {
                if (i < i1) moved += SlumpPair(d, i, j, i + 1, j, maxG, maxS, s);
                if (j < j1) moved += SlumpPair(d, i, j, i, j + 1, maxG, maxS, s);
            }
            return moved * d.Cell * d.Cell;
        }

        public static int SlumpUntilStable(GroundData d, int i0, int j0, int i1, int j1, GroundToolSettings s, int maxPasses = 400)
        {
            for (int n = 1; n <= maxPasses; n++) if (Slump(d, i0, j0, i1, j1, s) < 1e-6f) return n;
            return maxPasses;
        }

        static float SlumpPair(GroundData d, int ai, int aj, int bi, int bj, float maxG, float maxS, GroundToolSettings s)
        {
            if (!d.Edits.ContainsKey(d.Index(ai, aj)) && !d.Edits.ContainsKey(d.Index(bi, bj))) return 0f;
            float moved = 0f;
            // the ground (rock neither gives nor takes)
            if (d.KindAt(ai, aj) != GroundKind.Rock && d.KindAt(bi, bj) != GroundKind.Rock)
            {
                float ga = d.GroundAt(ai, aj), gb = d.GroundAt(bi, bj), diff = ga - gb;
                if (Mathf.Abs(diff) > maxG)
                {
                    bool aHigh = diff > 0f; int hi = aHigh ? ai : bi, hj = aHigh ? aj : bj, li = aHigh ? bi : ai, lj = aHigh ? bj : aj;
                    float amt = (Mathf.Abs(diff) - maxG) * 0.5f * s.slumpRate;
                    amt = Mathf.Min(amt, d.GroundAt(hi, hj) - (d.LandGroundAt(hi, hj) - s.maxDepth));
                    amt = Mathf.Min(amt, d.LandGroundAt(li, lj) + s.maxRaise - d.GroundAt(li, lj));
                    if (amt > 1e-5f) { d.ChangeGround(hi, hj, -amt); d.ChangeGround(li, lj, amt); moved += amt; }
                }
            }
            // the snow on top slides off a wall steeper than packed snow holds
            {
                float sa = d.SurfaceAt(ai, aj), sb = d.SurfaceAt(bi, bj), diff = sa - sb;
                if (Mathf.Abs(diff) > maxS)
                {
                    bool aHigh = diff > 0f; int hi = aHigh ? ai : bi, hj = aHigh ? aj : bj, li = aHigh ? bi : ai, lj = aHigh ? bj : aj;
                    float amt = Mathf.Min((Mathf.Abs(diff) - maxS) * 0.5f * s.slumpRate, d.SnowAt(hi, hj));
                    if (amt > 1e-5f) { d.ChangeSnow(hi, hj, -amt); d.ChangeSnow(li, lj, amt); moved += amt; }
                }
            }
            return moved;
        }

        // steepest ground step between neighbouring cells in a box, degrees (the checks and tests read it)
        public static float SteepestDeg(GroundData d, int i0, int j0, int i1, int j1, bool onlyEdited)
        {
            float best = 0f;
            for (int j = Mathf.Max(0, j0); j <= Mathf.Min(d.Nz - 1, j1); j++) for (int i = Mathf.Max(0, i0); i <= Mathf.Min(d.Nx - 1, i1); i++)
            {
                if (i + 1 < d.Nx && i + 1 <= i1) best = Mathf.Max(best, Pair(i, j, i + 1, j));
                if (j + 1 < d.Nz && j + 1 <= j1) best = Mathf.Max(best, Pair(i, j, i, j + 1));
            }
            return best;
            float Pair(int a, int b, int c, int e)
            {
                if (d.KindAt(a, b) == GroundKind.Rock || d.KindAt(c, e) == GroundKind.Rock) return 0f;
                if (onlyEdited && !d.Edits.ContainsKey(d.Index(a, b)) && !d.Edits.ContainsKey(d.Index(c, e))) return 0f;
                return Mathf.Atan(Mathf.Abs(d.GroundAt(a, b) - d.GroundAt(c, e)) / d.Cell) * Mathf.Rad2Deg;
            }
        }

        // total ground volume above a datum and total snow volume in a box, m^3 (volume checks)
        public static void Volumes(GroundData d, int i0, int j0, int i1, int j1, out float ground, out float snow)
        {
            ground = 0f; snow = 0f; float a = d.Cell * d.Cell;
            for (int j = Mathf.Max(0, j0); j <= Mathf.Min(d.Nz - 1, j1); j++) for (int i = Mathf.Max(0, i0); i <= Mathf.Min(d.Nx - 1, i1); i++)
            { ground += d.GroundAt(i, j) * a; snow += d.SnowAt(i, j) * a; }
        }
    }
}
