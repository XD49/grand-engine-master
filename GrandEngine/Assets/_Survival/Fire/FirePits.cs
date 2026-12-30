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

    // SMALL-HOLLOW-1: a snow layer that can hold a small round hollow finer than its 0.5 m grid (FireScene's GridWoodSnow, home's
    // SnowPrints.PressBowl). Without it a small fire melts today's pit, whatever the switch says
    public interface IWoodSnowBowl
    {
        /// <summary>The loose snow standing here, m</summary>
        float LooseAt(Vector2 xz);
        /// <summary>A hollow pressed here earlier (a load, a page that came back): its depth, m, 0 = none</summary>
        float BowlAt(Vector2 xz, out float radiusM);
        /// <summary>Press the hollow: depthM is the whole depth under the snow top. False: the snow takes none here (too steep)</summary>
        bool Bowl(Vector2 xz, float radiusM, float depthM, float edgeM);
        /// <summary>Take the grid's snow down from share k0 of the way to a pit of radius r0 to share k1 of one of r1, both with a rim of rimM, the floor of
        /// what is pressed there staying where it is. Returns the loose snow taken in the middle, m</summary>
        float Sink(Vector2 xz, float r0, float r1, float rimM, float k0, float k1);
    }

    public sealed class FirePits
    {
        public sealed class Pit { public Vector2 At; public float R, Kw, BurnS; public bool Live, Inner;
            // SMALL-HOLLOW-1: Hollow = still a small fire's hollow, not a pit; Depth = its floor under the snow top; Fresh = snow that
            // fell into it and has not melted; Turn = how far it has gone over into a pit (0..1); Edge = its soft edge, m
            public bool Hollow; public float Depth, Fresh, Turn, Edge; internal float Top; internal bool Seen, Want;
            // how far its burnt wood reaches from its middle, m, and how far those pieces do, whole
            internal float Hot, Wood;
        }
        public readonly List<Pit> Pits = new List<Pit>();
        float acc; readonly List<Pit> wait = new List<Pit>(); int aStep; // SMALL-HOLLOW-1: the hollows still to press, and how many a step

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
            var s = w.Set; acc += dt; if (!write) { Press(w, aStep); return; } Press(w, wait.Count); float st = acc; acc = 0f;
            if (s.pitSpeedUp <= 0f || w.Snow == null) return;
            foreach (var p in Pits) p.Live = false;
            var bowl = SmallOn ? w.Snow as IWoodSnowBowl : null;
            foreach (var g in w.Groups)
            {
                if (g.Held || g.Kw <= 0f) continue;
                var xz = new Vector2(g.At.x, g.At.z); Pit best = null; float bd = float.MaxValue;
                foreach (var p in Pits) { float d = Vector2.Distance(p.At, xz); if (d <= Reach(s, p, g.Kw) && d < bd) { bd = d; best = p; } }
                if (best == null) { best = new Pit { At = xz, R = s.pitStartM }; Pits.Add(best); if (bowl != null && g.Kw < s.hollowKw) { best.Hollow = true; best.R = StartM(s, g.Kw); Born(w, best); } }
                if (best.Live) { best.Kw += g.Kw; continue; }
                best.Live = true; best.Kw = g.Kw;
            }
            foreach (var p in Pits)
            {
                if (!p.Live) { p.Kw = 0f; continue; }
                if (p.Hollow) { Span(w, p); if (StepHollow(w, bowl, p, st, p.Turn > 0f)) continue; }
                // a new pit clears its middle once (Lead 12-17: a snow lump in the middle of a fire is a bug; the edge only clears
                // outward from pitStartM). Snow put on the fire later stays: the smother is the wood's own melt's business
                if (!p.Inner && w.Snow is IWoodSnowRing r00) { r00.ClearRing(p.At, -1f, p.R); p.Inner = true; }
                p.BurnS += st; float r0 = p.R; p.R += EdgeSpeed(s, p.Kw, p.R) * st;
                // the edge clears the band it moved through (hard edge: the grid is 0.5 m, so it steps). Snow inside the pit (fallen in,
                // shovelled onto the fire) is the wood's own melt's business, not the edge's: the smother still works
                if (w.Snow is IWoodSnowRing ring) ring.ClearRing(p.At, Mathf.Max(0f, r0 - 0.05f), p.R);
                if (s.pitRimM > 0f && w.Snow is IWoodSnowRim rim) rim.FeatherRim(p.At, p.R, s.pitRimM);
            }
            aStep = Mathf.CeilToInt(wait.Count * dt / Mathf.Max(dt, s.snowEveryS) - 0.001f); Press(w, aStep);
        }
        // every press draws the snow's fine tiles round it again in that frame, so many fires do not press in the same one: they take
        // turns over the steps until the next write, each at its own beat
        void Press(WoodFire w, int most)
        {
            var bowl = SmallOn ? w.Snow as IWoodSnowBowl : null; int n = Mathf.Min(most, wait.Count);
            for (int i = 0; i < n; i++) { var p = wait[i]; if (!p.Want) continue; p.Want = false; if (bowl != null && p.Hollow) Press(bowl, p); }
            wait.RemoveRange(0, n);
        }
        static void Press(IWoodSnowBowl bowl, Pit p) { if (p.Depth > 0.005f && !bowl.Bowl(p.At, p.R, p.Depth, p.Edge)) p.Depth = 0f; }

        // ---- SMALL-HOLLOW-1 (home's order 29 Dec, point 2; home's PressBowl 2b14c9700) ----
        // One dropped burning stick melted a hole 1 m wide at once. With the switch on, a fire under hollowKw starts a small round
        // hollow in the loose snow, as wide as its heat says, that sinks and widens slowly and leaves the 0.5 m grid alone. Once the
        // fire is hotter the grid's snow goes down little by little until it is today's pit, and today's rule takes over.
        /// <summary>The switch fire.small_hollow (my-switches.csv), off by default</summary>
        public static bool SmallOn;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetSmall() { SmallOn = false; }
        public const float LeastEdgeM = 0.15f; // the drawn points are 0.1 m apart: PressBowl draws no sharper edge

        static float Hot(WoodFireSettings s, float kw) => Mathf.InverseLerp(Mathf.Min(1f, 0.5f * s.hollowKw), s.hollowKw, kw);
        /// <summary>How wide a small fire's hollow starts, by its heat</summary>
        public static float StartM(WoodFireSettings s, float kw) => Mathf.Lerp(s.hollowStartM, s.pitStartM, Hot(s, kw));
        /// <summary>How wide it gets at that heat</summary>
        public static float MostM(WoodFireSettings s, float kw) => Mathf.Lerp(s.hollowM, s.pitStartM, Hot(s, kw));
        // a small fire that has left its hollow melts another; anything else keeps today's reach
        static float Reach(WoodFireSettings s, Pit p, float kw) => p.Hollow && kw < s.hollowKw ? Mathf.Max(p.R, 0.15f) + 0.1f : p.R + 0.5f;

        // a new hollow lies under the middle of its wood, not under the end that burns, and is as wide as the wood burns
        const float MiddleM = 0.25f;
        static void Born(WoodFire w, Pit p)
        {
            float x0 = float.MaxValue, z0 = float.MaxValue, x1 = float.MinValue, z1 = float.MinValue;
            foreach (var q in w.Pieces)
            {
                if (q.Held || q.Carried || q.S.Length == 0 || Vector2.Distance(new Vector2(q.Mid.x, q.Mid.z), p.At) > 0.5f + q.Len) continue; bool his = false;
                foreach (var g in q.S) if (g.S != SegState.Ash && (g.Charred || g.S != SegState.Cold) && Vector2.Distance(new Vector2(g.At.x, g.At.z), p.At) < 0.3f) his = true;
                if (!his) continue; var h = 0.5f * q.Len / q.S.Length * (q.B - q.A).normalized;
                foreach (var g in q.S) if (g.S != SegState.Ash) { x0 = Mathf.Min(x0, g.At.x - Mathf.Abs(h.x)); x1 = Mathf.Max(x1, g.At.x + Mathf.Abs(h.x)); z0 = Mathf.Min(z0, g.At.z - Mathf.Abs(h.z)); z1 = Mathf.Max(z1, g.At.z + Mathf.Abs(h.z)); }
            }
            if (x0 <= x1) p.At += Vector2.ClampMagnitude(new Vector2(0.5f * (x0 + x1), 0.5f * (z0 + z1)) - p.At, MiddleM);
            Span(w, p); p.R = Mathf.Max(p.R, Mathf.Min(p.Hot, w.Set.pitStartM));
        }

        // the wood of a small fire: a stick longer than its hollow would hang over it by its ends
        static void Span(WoodFire w, Pit p)
        {
            p.Hot = p.Wood = 0f; float near = p.R + 0.5f;
            foreach (var q in w.Pieces)
            {
                if (q.Held || q.Carried || q.S.Length == 0) continue; float hs = 0.5f * q.Len / q.S.Length, hot = 0f, all = 0f;
                if (Vector2.Distance(new Vector2(q.Mid.x, q.Mid.z), p.At) > near + q.Len) continue;
                foreach (var g in q.S) { if (g.S == SegState.Ash) continue; float d = Vector2.Distance(new Vector2(g.At.x, g.At.z), p.At); all = Mathf.Max(all, d + hs); if (d < near && (g.Charred || g.S != SegState.Cold)) hot = Mathf.Max(hot, d + hs); }
                if (hot > 0f) { p.Hot = Mathf.Max(p.Hot, hot); p.Wood = Mathf.Max(p.Wood, all); }
            }
        }

        // one step of a hollow; false: it is a pit now (or the snow layer cannot hold one), so today's rule does this step
        bool StepHollow(WoodFire w, IWoodSnowBowl bowl, Pit p, float st, bool atOnce)
        {
            if (bowl == null) { p.Hollow = false; p.R = Mathf.Max(p.R, w.Set.pitStartM); return false; }
            var s = w.Set; float top = w.Snow.SurfaceAt(p.At); p.Edge = Mathf.Max(LeastEdgeM, s.hollowEdgeM);
            if (!p.Seen) { p.Seen = true; p.Top = top; if (p.Depth <= 0f) { p.Depth = bowl.BowlAt(p.At, out float r); if (p.Depth > 0f) p.R = Mathf.Clamp(r, p.R, s.pitStartM); } }
            p.BurnS += st; p.Fresh += Mathf.Max(0f, top - p.Top); // snow that fell or was thrown in: the wood's own melt takes it (Took), not the sinking
            float loose = bowl.LooseAt(p.At); p.Fresh = Mathf.Min(p.Fresh, loose);
            // wood longer than the hollow lies over its edge: the snow under it melts a little way down and no further
            float most = p.Wood > p.R + 0.05f && p.Turn <= 0f ? Mathf.Min(loose, s.hollowHangM) : loose;
            p.Depth = Mathf.Min(loose, Mathf.Max(p.Depth, Mathf.Min(most - p.Fresh, p.Depth + loose * st / Mathf.Max(0.1f, s.hollowSinkS))));
            // as wide as the wood burns, at the pace it sinks
            p.R = Mathf.Max(p.R, Mathf.Min(Mathf.Min(p.Hot, s.pitStartM), p.R + s.hollowM * st / Mathf.Max(0.1f, s.hollowSinkS)));
            if (p.Kw < s.hollowKw) p.R = Mathf.Max(p.R, Mathf.Min(MostM(s, p.Kw), p.R + (s.hollowM - s.hollowStartM) / Mathf.Max(0.1f, s.hollowGrowS) * Mathf.Max(1f, p.Kw) * st));
            else
            {
                float k = Mathf.Min(1f, p.Turn + st / Mathf.Max(0.1f, s.hollowToPitS)), r0 = p.R; p.R += (s.pitStartM - p.R) * (k - p.Turn) / Mathf.Max(1e-4f, 1f - p.Turn);
                p.Depth = Mathf.Max(0f, p.Depth - bowl.Sink(p.At, r0, p.R, s.pitRimM, p.Turn, k)); p.Turn = k; top = w.Snow.SurfaceAt(p.At);
            }
            p.Top = top; if (p.Turn >= 1f - 1e-4f) { p.Hollow = false; p.R = s.pitStartM; p.Depth = 0f; return false; }
            // going over into a pit the grid's snow sinks in this step, so the floor is pressed in it too
            if (atOnce || p.Turn > 0f) { p.Want = false; Press(bowl, p); } else if (!p.Want) { p.Want = true; wait.Add(p); }
            return true;
        }
        /// <summary>How far a small fire's hollow lies under the snow top here, m (0: none)</summary>
        public float Drop(WoodFire w, Vector2 xz)
        {
            if (!SmallOn || !(w.Snow is IWoodSnowBowl bowl)) return 0f; float most = 0f;
            foreach (var p in Pits)
            {
                if (!p.Hollow || p.Depth <= most) continue; float d2 = (p.At - xz).sqrMagnitude, reach = p.R + p.Edge; if (d2 >= reach * reach) continue;
                most = Mathf.Max(most, p.Depth * (1f - Mathf.SmoothStep(0f, 1f, (Mathf.Sqrt(d2) - p.R) / p.Edge)));
            }
            return most > 0f ? Mathf.Min(most, bowl.LooseAt(xz)) : 0f;
        }
        /// <summary>The wood's own melt over a small hollow: it takes the fresh snow in it and leaves the grid alone. False: no hollow here</summary>
        public bool Took(Vector2 xz, float metres)
        {
            if (!SmallOn) return false; Pit at = null; float bd = float.MaxValue;
            foreach (var p in Pits) { if (!p.Live || !p.Hollow || p.Turn > 0f) continue; float d = Vector2.Distance(p.At, xz); if (d < p.R + 0.5f && d < bd) { bd = d; at = p; } }
            if (at == null) return false; float m = Mathf.Min(metres, at.Fresh); at.Fresh -= m; at.Depth += m; return true;
        }
        /// <summary>A fire that burned for this long while its page was away: its hollow as it would be had he stayed</summary>
        public void Away(WoodFire w, Vector2 xz, float kw, float burnedS)
        {
            var s = w.Set; if (!SmallOn || !(w.Snow is IWoodSnowBowl bowl) || kw <= 0f || kw >= s.hollowKw || s.pitSpeedUp <= 0f) return;
            Pit at = null; float bd = float.MaxValue;
            foreach (var p in Pits) { float d = Vector2.Distance(p.At, xz); if (d <= Reach(s, p, kw) && d < bd) { bd = d; at = p; } }
            if (at == null) { at = new Pit { At = xz, R = StartM(s, kw), Hollow = true }; Pits.Add(at); Born(w, at); }
            if (!at.Hollow) return; Span(w, at); at.Kw = kw; at.Live = true; float r = Mathf.Max(s.meltRadiusM, 0.1f), a = Mathf.PI * r * r;
            for (float left = Mathf.Min(burnedS, 3600f); left > 0f; left -= 2f) { float st = Mathf.Min(2f, left); if (!StepHollow(w, bowl, at, st, true)) return; Took(at.At, kw * s.meltShare * st / (s.meltKjPerKg * s.snowRho * a)); }
        }
        /// <summary>Burnt wood that came back (a load) lies in the hollow its fire had: read it from the snow, so it is not under snow</summary>
        public void Found(WoodFire w, Vector2 xz)
        {
            if (!SmallOn || !(w.Snow is IWoodSnowBowl bowl)) return; foreach (var p in Pits) if (Vector2.Distance(p.At, xz) <= p.R + 0.5f) return;
            float d = bowl.BowlAt(xz, out float r); if (d <= 0f) return;
            Pits.Add(new Pit { At = xz, R = r, Hollow = true, Depth = d, Edge = Mathf.Max(LeastEdgeM, w.Set.hollowEdgeM), Top = w.Snow.SurfaceAt(xz), Seen = true });
        }
        public Pit Near(Vector2 xz) { Pit best = null; float bd = float.MaxValue; foreach (var p in Pits) { float d = Vector2.Distance(p.At, xz); if (d < bd) { bd = d; best = p; } } return best; }
    }
}
