using System.Collections.Generic;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Dig2
{
    public struct FieldDelta { public IDigField F; public long K; public float G, S; }

    // What one swing will do, worked out first (the aim ring and the tests read it), then applied.
    public sealed class Plan
    {
        public readonly List<FieldDelta> Deltas = new List<FieldDelta>();
        public float SoilGained, SoilSpent;   // m3 of ground taken / put down
        public float SnowTaken, SnowPiled;    // m3 of snow
        public float CentreCut;               // metres taken at the deepest point
        public float GroundShare = 1f;        // share of the pick's bite left for the ground after the snow (1 = no snow)
        public int Blocked, Limited;
        public bool HitRock, NoSoil, SnowOnly;
        public GroundKind Softest = GroundKind.Rock;
        public Vector2 PileAt;
        public bool Empty => Deltas.Count == 0;
        public float NetSoil => SoilGained - SoilSpent;
        public void Add(IDigField f, long k, float g, float s) { if (g != 0f || s != 0f) Deltas.Add(new FieldDelta { F = f, K = k, G = g, S = s }); }
        public void Apply() { foreach (var d in Deltas) { if (d.G != 0f) d.F.AddGround(d.K, d.G); if (d.S != 0f) d.F.AddSnow(d.K, d.S); } }
    }

    // The S0-DIG-2 tools as pure rules on fields (EditMode tested). Every bite has a set VOLUME (what the shape would hold on an
    // infinitely fine grid): each grid takes that volume with the shape it can draw. On the 0.5 m grid the bowl is sampled a half
    // cell wider (option A: "a rounded brush with sloped edges"); on the fine grid it is the bowl itself.
    public static class Dig2Rules
    {
        // the bowl at distance r from the centre, radius R: (1 - (r/R)^2)^p (p 0.5 = a round bite)
        public static float Bowl(float r, float R, float p) => r >= R ? 0f : Mathf.Pow(1f - (r / R) * (r / R), p);
        // the volume of a bowl of unit depth: integral of 2 pi r (1 - (r/R)^2)^p dr = pi R^2 / (p + 1)
        public static float BowlVolume(float R, float p) => Mathf.PI * R * R / (p + 1f);
        // sample radius on a grid: half a spacing wider, so a coarse grid still sees a sloped edge
        public static float SampleRadius(float R, float spacing) => R + 0.5f * spacing;

        static readonly List<FieldPoint> near = new List<FieldPoint>(), near2 = new List<FieldPoint>();

        // snow at the field point nearest c
        public static float SnowAt(IDigField f, Vector2 c)
        {
            f.Near(c, f.Spacing * 0.75f, near); float best = float.MaxValue, s = 0f;
            foreach (var p in near) { float d = (new Vector2(p.X, p.Z) - c).sqrMagnitude; if (d < best) { best = d; s = f.Snow(p.Key); } }
            return s;
        }
        public static float GroundAt(IDigField f, Vector2 c)
        {
            f.Near(c, f.Spacing * 0.75f, near); float best = float.MaxValue, g = 0f;
            foreach (var p in near) { float d = (new Vector2(p.X, p.Z) - c).sqrMagnitude; if (d < best) { best = d; g = f.Ground(p.Key); } }
            return g;
        }

        // ---------------- SNOW: the shovel ----------------
        // One scoop: takes up to `depth` of snow at the centre (bowl `bowl`, volume-true), throws it to `throwDir` (a heap).
        public static Plan Shovel(IDigField snow, Vector2 c, Vector2 throwDir, ShovelSettings s)
        {
            var p = new Plan();
            TakeSnow(snow, c, s.radius, s.depth, s.bowl, p);
            p.PileAt = c + throwDir.normalized * s.throwDistance;
            Pile(snow, p.PileAt, s.pileRadius, p.SnowTaken, p);
            return p;
        }

        // takes snow under a bowl of the given radius/depth, volume-true; adds to p.SnowTaken
        static void TakeSnow(IDigField f, Vector2 c, float R, float depth, float bowl, Plan p)
        {
            float a = f.Spacing * f.Spacing, Rs = SampleRadius(R, f.Spacing);
            f.Near(c, Rs, near); float sum = 0f;
            foreach (var q in near) sum += Bowl(Vector2.Distance(new Vector2(q.X, q.Z), c), Rs, bowl);
            if (sum <= 0f) return;
            float scale = depth * BowlVolume(R, bowl) / (sum * a);
            foreach (var q in near)
            {
                float w = Bowl(Vector2.Distance(new Vector2(q.X, q.Z), c), Rs, bowl); if (w <= 0f) continue;
                float take = Mathf.Min(f.Snow(q.Key), Mathf.Min(depth * 1.25f, w * scale));
                if (take <= 1e-5f) continue;
                p.Add(f, q.Key, 0f, -take); p.SnowTaken += take * a;
            }
        }

        // lays `volume` m3 of snow as a heap (a dome) at `at`
        public static void Pile(IDigField f, Vector2 at, float R, float volume, Plan p)
        {
            if (volume <= 0f) return;
            float a = f.Spacing * f.Spacing, Rs = SampleRadius(R, f.Spacing);
            f.Near(at, Rs, near2); float sum = 0f;
            foreach (var q in near2) sum += Bowl(Vector2.Distance(new Vector2(q.X, q.Z), at), Rs, 1f);
            if (sum <= 0f) return;
            foreach (var q in near2)
            {
                float w = Bowl(Vector2.Distance(new Vector2(q.X, q.Z), at), Rs, 1f); if (w <= 0f) continue;
                float add = w * volume / (sum * a);
                p.Add(f, q.Key, 0f, add); p.SnowPiled += add * a;
            }
        }

        // ---------------- GROUND: the pick ----------------
        // One heavy swing. The snow at the aim takes its share of the swing first (thrown aside, a heap); what is left bites the
        // ground: a rounded chunk of `depth` x hardness at the centre, volume-true on any grid. depthOverride > 0 replaces depth.
        public static Plan Pick(IDigField ground, IDigField snow, Vector2 c, Vector2 throwDir, PickSettings s, float depthOverride = -1f)
        {
            var p = new Plan();
            float snowHere = SnowAt(snow, c);
            p.GroundShare = Mathf.Clamp01(1f - snowHere / Mathf.Max(0.01f, s.snowEatsBite));
            if (snowHere > 0.005f)
            {
                // the swing bursts the snow over the whole bite (up to what it can move) and throws it aside
                TakeSnow(snow, c, s.radius + 0.1f, Mathf.Min(s.snowEatsBite, snowHere + 0.05f), 0.35f, p);
                p.PileAt = c + throwDir.normalized * (s.radius + 0.75f);
                Pile(snow, p.PileAt, 0.6f, p.SnowTaken, p);
            }
            if (p.GroundShare <= 0.02f) { p.SnowOnly = true; return p; }

            float depth = (depthOverride > 0f ? depthOverride : s.depth) * p.GroundShare;
            float a = ground.Spacing * ground.Spacing, Rs = SampleRadius(s.radius, ground.Spacing);
            ground.Near(c, Rs, near); float sum = 0f, wRock = 0f;
            foreach (var q in near)
            {
                float w = Bowl(Vector2.Distance(new Vector2(q.X, q.Z), c), Rs, s.bowl); sum += w;
                if (s.Hardness(ground.Kind(q.Key)) <= 0f) wRock += w;
            }
            if (sum <= 0f) return p;
            float scale = BowlVolume(s.radius, s.bowl) / (sum * a);
            foreach (var q in near)
            {
                float w = Bowl(Vector2.Distance(new Vector2(q.X, q.Z), c), Rs, s.bowl); if (w <= 0f) continue;
                var k = ground.Kind(q.Key); float h = s.Hardness(k);
                if (h <= 0f) { p.Blocked++; continue; }
                float g = ground.Ground(q.Key), floor = ground.BaseGround(q.Key) - s.maxDepth;
                float cut = Mathf.Min(depth * h * w * scale, depth * h * 1.3f, g - floor);
                if (cut <= 1e-5f) { p.Limited++; continue; }
                p.Add(ground, q.Key, -cut, 0f); p.SoilGained += cut * a; p.CentreCut = Mathf.Max(p.CentreCut, cut);
                if (p.Softest == GroundKind.Rock || k == GroundKind.Rubble) p.Softest = k;
            }
            p.HitRock = wRock > 0.5f * sum;
            return p;
        }

        // ---------------- RAISE and LEVEL (with the carried soil) ----------------
        public static Plan Raise(IDigField ground, Vector2 c, float R, ShapeSettings s, PickSettings lim, float soil)
        {
            var p = new Plan();
            float a = ground.Spacing * ground.Spacing, Rs = SampleRadius(R, ground.Spacing), want = Mathf.Min(s.raiseVolume, soil);
            if (soil <= 1e-6f) { p.NoSoil = true; return p; }
            ground.Near(c, Rs, near); float sum = 0f;
            foreach (var q in near) if (lim.Hardness(ground.Kind(q.Key)) > 0f) sum += Bowl(Vector2.Distance(new Vector2(q.X, q.Z), c), Rs, 1f);
            if (sum <= 0f) return p;
            foreach (var q in near)
            {
                if (lim.Hardness(ground.Kind(q.Key)) <= 0f) { p.Blocked++; continue; } // nothing is piled on bare rock
                float w = Bowl(Vector2.Distance(new Vector2(q.X, q.Z), c), Rs, 1f); if (w <= 0f) continue;
                float add = Mathf.Min(w * want / (sum * a), ground.BaseGround(q.Key) + lim.maxRaise - ground.Ground(q.Key));
                if (add <= 1e-5f) { p.Limited++; continue; }
                p.Add(ground, q.Key, add, 0f); p.SoilSpent += add * a;
            }
            p.NoSoil = soil < s.raiseVolume;
            return p;
        }

        // moves the ground toward `target` (cut and fill), clears the snow off the patch first (thrown aside)
        public static Plan Level(IDigField ground, IDigField snow, Vector2 c, float R, float target, Vector2 throwDir, ShapeSettings s, PickSettings lim, float soil)
        {
            var p = new Plan();
            if (SnowAt(snow, c) > 0.005f || SnowAt(snow, c + new Vector2(R * 0.7f, 0f)) > 0.005f)
            {
                TakeSnow(snow, c, R + 0.1f, 1.5f, 0.15f, p);
                p.PileAt = c + throwDir.normalized * (R + 0.9f);
                Pile(snow, p.PileAt, 0.7f, p.SnowTaken, p);
            }
            float a = ground.Spacing * ground.Spacing, Rs = SampleRadius(R, ground.Spacing), fillTotal = 0f;
            var fills = new List<(long k, float v)>();
            ground.Near(c, Rs, near);
            foreach (var q in near)
            {
                float r = Vector2.Distance(new Vector2(q.X, q.Z), c);
                float w = Dig.DigRules.Weight(r, Rs, s.levelFlatCore); if (w <= 0f) continue;
                var k = ground.Kind(q.Key); float h = lim.Hardness(k);
                if (h <= 0f) { p.Blocked++; continue; }
                float g = ground.Ground(q.Key), diff = target - g;
                if (Mathf.Abs(diff) < 0.003f) continue;
                if (diff < 0f)
                {
                    float cut = Mathf.Min(-diff, s.levelPerSwing * Mathf.Min(1f, h) * w, g - (ground.BaseGround(q.Key) - lim.maxDepth));
                    if (cut <= 1e-5f) { p.Limited++; continue; }
                    p.Add(ground, q.Key, -cut, 0f); p.SoilGained += cut * a;
                }
                else
                {
                    float fill = Mathf.Min(diff, s.levelPerSwing * w, ground.BaseGround(q.Key) + lim.maxRaise - g);
                    if (fill <= 1e-5f) { p.Limited++; continue; }
                    fills.Add((q.Key, fill)); fillTotal += fill * a;
                }
            }
            if (fillTotal > 0f)
            {
                float have = soil + p.SoilGained, k = have <= 0f ? 0f : Mathf.Min(1f, have / fillTotal);
                foreach (var x in fills) p.Add(ground, x.k, x.v * k, 0f);
                p.SoilSpent = fillTotal * k; p.NoSoil = k < 1f;
            }
            return p;
        }

        // ---------------- slump: dug or piled ground steeper than slumpDeg slides down (volume kept) ----------------
        // Only pairs where at least one point was edited take part, so the world as made is never touched. Returns m3 moved.
        public static float Slump(IDigField ground, Vector2 c, float r, PickSettings s)
        {
            float a = ground.Spacing * ground.Spacing, maxG = ground.Spacing * Mathf.Tan(s.slumpDeg * Mathf.Deg2Rad), moved = 0f;
            ground.Near(c, r, near);
            foreach (var q in near)
            {
                moved += Pair(ground, q.Key, ground.Step(q.Key, 1, 0), maxG, s);
                moved += Pair(ground, q.Key, ground.Step(q.Key, 0, 1), maxG, s);
            }
            return moved * a;
        }
        public static int SlumpUntilStable(IDigField ground, Vector2 c, float r, PickSettings s, int maxPasses = 200)
        {
            for (int n = 1; n <= maxPasses; n++) if (Slump(ground, c, r, s) < 1e-7f) return n;
            return maxPasses;
        }
        static float Pair(IDigField f, long ka, long kb, float maxG, PickSettings s)
        {
            if (!f.Valid(kb)) return 0f;
            if (!f.Edited(ka) && !f.Edited(kb)) return 0f;
            if (s.Hardness(f.Kind(ka)) <= 0f || s.Hardness(f.Kind(kb)) <= 0f) return 0f;
            float ga = f.Ground(ka), gb = f.Ground(kb), diff = ga - gb;
            if (Mathf.Abs(diff) <= maxG) return 0f;
            long hi = diff > 0f ? ka : kb, lo = diff > 0f ? kb : ka;
            float amt = (Mathf.Abs(diff) - maxG) * 0.5f * s.slumpRate;
            amt = Mathf.Min(amt, f.Ground(hi) - (f.BaseGround(hi) - s.maxDepth));
            amt = Mathf.Min(amt, f.BaseGround(lo) + s.maxRaise - f.Ground(lo));
            if (amt <= 1e-6f) return 0f;
            f.AddGround(hi, -amt); f.AddGround(lo, amt);
            return amt;
        }

        // steepest ground step between edited neighbours within r of c, degrees
        public static float SteepestDeg(IDigField f, Vector2 c, float r)
        {
            f.Near(c, r, near); float best = 0f;
            foreach (var q in near) foreach (var k2 in new[] { f.Step(q.Key, 1, 0), f.Step(q.Key, 0, 1) })
            {
                if (!f.Valid(k2) || (!f.Edited(q.Key) && !f.Edited(k2))) continue;
                best = Mathf.Max(best, Mathf.Atan(Mathf.Abs(f.Ground(q.Key) - f.Ground(k2)) / f.Spacing) * Mathf.Rad2Deg);
            }
            return best;
        }

        // ground volume removed below the made ground within r of c, m3 (positive = dug)
        public static float DugVolume(IDigField f, Vector2 c, float r)
        {
            f.Near(c, r, near); float v = 0f;
            foreach (var q in near) v += (f.BaseGround(q.Key) - f.Ground(q.Key)) * f.Spacing * f.Spacing;
            return v;
        }
        public static float SnowVolume(IDigField f, Vector2 c, float r)
        {
            f.Near(c, r, near); float v = 0f;
            foreach (var q in near) v += f.Snow(q.Key) * f.Spacing * f.Spacing;
            return v;
        }
    }
}
