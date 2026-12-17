using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Fire
{
    // MELT-REACH (director 12-13, Coder 4): a fire's pit widens with its size and its burn time. Each fire keeps a pit edge; its radiant heat
    // radShare x kW / (4 pi d^2) reaches the edge and moves it out by (heat - the cold's loss) x speed-up / (the heat to melt the snow there).
    // Fast while small, slower as it grows, it stops where the heat falls to the loss. The edge never comes back in: falling and drifting snow
    // refill a pit only once its fire is out. Snow piles in reach (a lean-to's snow wall) go the same way. Runs on play time (not the burn clock).
    // a snow grid that can clear a ring (FireScene's GridWoodSnow); without it the pit edge is kept but clears nothing
    public interface IWoodSnowRing { void ClearRing(Vector2 xz, float r0, float r1); }
    // SOFT-RIM (Lead 12-17): a snow grid that can feather the snow round a pit edge (r .. r + rimM) down toward the edge, so the 0.5 m
    // cells do not show as blocks. Only ever lowers; the slope is set against the snow just outside the band (the same call twice = no change)
    public interface IWoodSnowRim { void FeatherRim(Vector2 xz, float r, float rimM); }

    public sealed class FirePits
    {
        public sealed class Pit { public Vector2 At; public float R, Kw, BurnS; public bool Live, Inner; }
        public readonly List<Pit> Pits = new List<Pit>();
        float acc;

        public static float EdgeSpeed(WoodFireSettings s, float kw, float r)
        {
            float q = s.radShare * kw / (4f * Mathf.PI * r * r);
            return s.pitSpeedUp * Mathf.Max(0f, q - s.pitLossKwM2) / (s.snowRho * s.meltKjPerKg);
        }
        // the same rule on any snow face in reach (a lean-to's snow wall): net kW/m2 that melts it, x the speed-up
        public static float NetKwM2(WoodFireSettings s, float kw, float d) => s.pitSpeedUp * Mathf.Max(0f, s.radShare * kw / (4f * Mathf.PI * d * d) - s.pitLossKwM2);
        public static float NetKwM2(WoodFire w, Vector3 at)
        {
            var s = w.Set; float q = 0f;
            foreach (var g in w.Groups) { if (g.Held || g.Kw <= 0f) continue; float d = Mathf.Max(0.3f, Vector3.Distance(at, g.At) - g.Radius); q += s.radShare * g.Kw / (4f * Mathf.PI * d * d); }
            return s.pitSpeedUp * Mathf.Max(0f, q - s.pitLossKwM2);
        }
        public static float LimitM(WoodFireSettings s, float kw) => Mathf.Sqrt(s.radShare * Mathf.Max(0f, kw) / (4f * Mathf.PI * Mathf.Max(1e-4f, s.pitLossKwM2)));

        public void Step(WoodFire w, float dt, bool write)
        {
            var s = w.Set; acc += dt; if (!write) return; float st = acc; acc = 0f;
            if (s.pitSpeedUp <= 0f || w.Snow == null) return;
            foreach (var p in Pits) p.Live = false;
            foreach (var g in w.Groups)
            {
                if (g.Held || g.Kw <= 0f) continue;
                var xz = new Vector2(g.At.x, g.At.z); Pit best = null; float bd = float.MaxValue;
                foreach (var p in Pits) { float d = Vector2.Distance(p.At, xz); if (d <= p.R + 0.5f && d < bd) { bd = d; best = p; } }
                if (best == null) { best = new Pit { At = xz, R = s.pitStartM }; Pits.Add(best); }
                if (best.Live) { best.Kw += g.Kw; continue; }
                best.Live = true; best.Kw = g.Kw;
            }
            foreach (var p in Pits)
            {
                if (!p.Live) { p.Kw = 0f; continue; }
                // a new pit clears its middle once (Lead 12-17: a snow lump in the middle of a fire is a bug; the edge only clears
                // outward from pitStartM). Snow put on the fire later stays: the smother is the wood's own melt's business
                if (!p.Inner && w.Snow is IWoodSnowRing r00) { r00.ClearRing(p.At, -1f, p.R); p.Inner = true; }
                p.BurnS += st; float r0 = p.R; p.R += EdgeSpeed(s, p.Kw, p.R) * st;
                // the edge clears the band it moved through (hard edge: the grid is 0.5 m, so it steps). Snow inside the pit (fallen in,
                // shovelled onto the fire) is the wood's own melt's business, not the edge's: the smother still works
                if (w.Snow is IWoodSnowRing ring) ring.ClearRing(p.At, Mathf.Max(0f, r0 - 0.05f), p.R);
                if (s.pitRimM > 0f && w.Snow is IWoodSnowRim rim) rim.FeatherRim(p.At, p.R, s.pitRimM);
            }
        }
        public Pit Near(Vector2 xz) { Pit best = null; float bd = float.MaxValue; foreach (var p in Pits) { float d = Vector2.Distance(p.At, xz); if (d < bd) { bd = d; best = p; } } return best; }
    }
}
