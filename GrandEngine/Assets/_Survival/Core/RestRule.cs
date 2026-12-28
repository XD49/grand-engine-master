using System;
using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Core
{
    // A piece of wood the rest rule looks after: the hold bench's HoldPiece, Fire2's WoodBody.
    public interface IRestPiece
    {
        string Kind { get; }
        Vector3 A { get; }
        Vector3 B { get; }
        float RadiusM { get; }       // the thickest part's radius
        bool Frozen { get; }         // kinematic in a rest pose, not simulated
        bool Held { get; }           // in the hands (or dragged): the rule leaves it alone
        Vector3 Pos { get; }         // its centre
        void Settle();               // thaw: it settles by physics and is frozen again where it lies
        void Lift(float dy);         // moved straight up (out of ground that rose into it), before it is woken
        float GapBelow(float max);   // how far it is above what holds it (the ground, the snow, other wood), m
    }

    // HOLD-FEEL 7 + FIRE2-REST (shared by the bench and Fire2, 12-12): the support rule. When what holds a frozen piece changes, it
    // wakes to physics, falls, settles and is frozen again where it lies; pieces resting on a woken piece wake once it has moved
    // 1 cm, so a pile slumps. One rule for every cause: the ground (or snow) under it dug, levelled or melted (the ground grid's
    // change events, checked once a step over the changed box), a piece under it taken, burned thinner or moved. Nothing is
    // checked every frame: a frozen piece keeps the gaps under it (7 points along it) from when it froze; a change re-measures
    // only the pieces over the box. Ground that rose into a frozen piece (snow put or packed under it) lifts it out first: woken
    // inside the ground's collider, it would fall through.
    public sealed class RestRule<T> where T : class, IRestPiece
    {
        public const float SupportGapM = 0.02f;
        public const int GapN = 7;
        readonly IList<T> pieces;
        // the height a piece rests on at a point (the firm ground on the bench; the snow top in Fire2)
        public Func<float, float, float> Floor;
        // Fire2 (the Lead 12-12): snow that builds up buries a frozen piece: ground risen under or over it leaves it where it lies
        // (and a piece with any point buried is held by the snow: it wakes only once dug free). false (the bench): ground risen into
        // it wakes it (the bench's own bake lift puts it on top)
        public bool Bury;
        // HULL-NIGHT-BUGS-1 (the Lead 12-28): what "buried" is measured against: the SNOW top alone. Not set = the Floor, as before.
        // A scene whose Floor also names solid floors over the ground (a wreck plate) sets this to the snow, so a piece at a plate's
        // rim is never held back as "buried by snow" by the plate
        public Func<float, float, float> Snow;
        float SnowGap(T p, int k) { var q = Vector3.Lerp(p.A, p.B, k / (GapN - 1f)); return q.y - p.RadiusM - Snow(q.x, q.z); }
        // a woken piece (the owner drops its own records of it: a glide, a pose)
        public Action<T> OnWake;
        // every wake with its reason (a gate's tally of who wakes what; null: none)
        public Action<T, string> OnWakeWhy;
        public RestRule(IList<T> pieces, Func<float, float, float> floor) { this.pieces = pieces; Floor = floor; }

        readonly Dictionary<T, float[]> restGaps = new Dictionary<T, float[]>();
        readonly Dictionary<T, (Vector3 a, Vector3 b)> watching = new Dictionary<T, (Vector3 a, Vector3 b)>();
        // the cascade (Fire2, the Lead 12-12, the support rule read strictly): a change wakes only what touches the changed piece
        // (gap under TouchM); a woken piece wakes what rests on it only once either end has moved MovedM (a tilt counts too).
        // The bench keeps the old reach (4 cm, the centre moved 1 cm)
        public float TouchM = 0.04f, MovedM = 0.01f; public bool ByEnds;
        readonly List<T> watchDone = new List<T>();
        bool boxDirty; float bx0, bz0, bx1, bz1;
        public int Woken { get; private set; }
        public int Checked { get; private set; }
        public int Lifted { get; private set; }
        public int HeldBySnow { get; private set; }    // Bury: wakes the snow over a piece held back
        public const float BuriedM = 0.01f;
        public void CountLift() => Lifted++;
        public float Ms { get; private set; }
        public float MsMax { get; set; }
        public string LastWakeWhy { get; private set; } = "";
        public List<string> WakeLog;   // a test's trace of every wake (null: none kept)
        public int Records => restGaps.Count;
        readonly System.Diagnostics.Stopwatch sw = new System.Diagnostics.Stopwatch();

        // ---- the ground's change events ----
        GroundData data;
        public void Hook(GroundData d)
        {
            Unhook(); data = d; if (d == null) return;
            d.CellChanged += OnCell; d.RegionChanged += OnRegion;
        }
        public void Unhook() { if (data != null) { data.CellChanged -= OnCell; data.RegionChanged -= OnRegion; } data = null; }
        void OnCell(int i, int j) { var d = data; if (d == null || d.InRegionMark) return; MarkBox(d.Origin.x + (i - 1) * d.Cell, d.Origin.y + (j - 1) * d.Cell, d.Origin.x + (i + 1) * d.Cell, d.Origin.y + (j + 1) * d.Cell); }
        void OnRegion(int i0, int j0, int i1, int j1) { var d = data; if (d == null) return; MarkBox(d.Origin.x + (i0 - 1) * d.Cell, d.Origin.y + (j0 - 1) * d.Cell, d.Origin.x + (i1 + 1) * d.Cell, d.Origin.y + (j1 + 1) * d.Cell); }
        // a world xz box whose ground changed (checked at the next step)
        public void MarkBox(float x0, float z0, float x1, float z1)
        {
            if (!boxDirty) { bx0 = x0; bz0 = z0; bx1 = x1; bz1 = z1; boxDirty = true; return; }
            bx0 = Mathf.Min(bx0, x0); bz0 = Mathf.Min(bz0, z0); bx1 = Mathf.Max(bx1, x1); bz1 = Mathf.Max(bz1, z1);
        }

        void GapsUnder(T p, float[] g)
        {
            var a = p.A; var b = p.B; float r = p.RadiusM;
            for (int k = 0; k < GapN; k++) { var q = Vector3.Lerp(a, b, k / (GapN - 1f)); g[k] = q.y - r - Floor(q.x, q.z); }
        }
        readonly float[] gapNow = new float[GapN];

        // once a physics step
        public void Step()
        {
            sw.Restart();
            // what each frozen piece stands on, kept from when it froze (dropped when it thaws)
            for (int n = 0; n < pieces.Count; n++)
            {
                var p = pieces[n]; if (p == null) continue;
                if (p.Frozen && !p.Held) { if (!restGaps.ContainsKey(p)) { var g = new float[GapN]; GapsUnder(p, g); restGaps[p] = g; } }
                else if (restGaps.Count > 0) restGaps.Remove(p);
            }
            // the ground changed under a box: the frozen pieces over it measure again; ground gone from under a point it stood on
            // wakes it; ground risen into it lifts it out, then wakes it
            if (boxDirty)
            {
                boxDirty = false;
                for (int n = 0; n < pieces.Count; n++)
                {
                    var p = pieces[n]; if (p == null || !p.Frozen || p.Held || !restGaps.TryGetValue(p, out var was)) continue;
                    float r = p.RadiusM + 0.05f; var a = p.A; var b = p.B;
                    if (Mathf.Max(a.x, b.x) + r < bx0 || Mathf.Min(a.x, b.x) - r > bx1 || Mathf.Max(a.z, b.z) + r < bz0 || Mathf.Min(a.z, b.z) - r > bz1) continue;
                    Checked++; GapsUnder(p, gapNow);
                    bool wake = false, buried = false; float down = 0f;
                    for (int k = 0; k < GapN; k++)
                    {
                        if (was[k] < 0.03f && gapNow[k] > was[k] + SupportGapM) { wake = true; down = Mathf.Max(down, gapNow[k] - was[k]); }
                        if (gapNow[k] < was[k] - SupportGapM) { if (Bury) buried = true; else wake = true; }
                        if (Bury && (Snow != null ? SnowGap(p, k) : gapNow[k]) < -BuriedM) buried = true;
                    }
                    if (!wake) continue;
                    if (buried) { HeldBySnow++; continue; }
                    Wake(p, down > 0f ? $"the ground under it changed ({down:0.000} m down under a point it stood on)" : "the ground under it changed");
                }
            }
            // a woken piece that has moved 1 cm wakes what rests on it (again for every further cm), until it is frozen again
            if (watching.Count > 0)
            {
                watchDone.Clear();
                foreach (var kv in watching)
                {
                    var m = kv.Key; if (m == null || m.Held || m.Frozen) { watchDone.Add(m); continue; }
                    bool moved = ByEnds ? Vector3.Distance(m.A, kv.Value.a) > MovedM || Vector3.Distance(m.B, kv.Value.b) > MovedM
                                        : Vector3.Distance(m.Pos, (kv.Value.a + kv.Value.b) * 0.5f) > MovedM;
                    if (moved) watchDone.Add(m);
                }
                foreach (var m in watchDone)
                {
                    if (m == null || m.Held || m.Frozen) { watching.Remove(m); continue; }
                    WakeAbove(m, $"the {m.Kind}@{m.Pos.y:0.000} under it moved"); watching[m] = (m.A, m.B);
                }
            }
            sw.Stop(); Ms = (float)sw.Elapsed.TotalMilliseconds; MsMax = Mathf.Max(MsMax, Ms);
        }

        public void Watch(T p) { if (p != null) watching[p] = (p.A, p.B); }
        public void Wake(T p, string why)
        {
            restGaps.Remove(p); OnWake?.Invoke(p); p.Settle(); Watch(p); Woken++; LastWakeWhy = $"{p.Kind}: {why}";
            WakeLog?.Add($"{p.Kind}@{p.Pos.y:0.000}: {why}"); OnWakeWhy?.Invoke(p, why);
        }
        // the frozen pieces resting on this one (touching it, their centre not below its centre) wake
        public void WakeAbove(T m, string why, List<T> woke = null)
        {
            var ma = m.A; var mb = m.B; float mr = m.RadiusM; float my = m.Pos.y;
            for (int n = 0; n < pieces.Count; n++)
            {
                var q = pieces[n];
                if (q == null || q == m || !q.Frozen || q.Held || q.Pos.y < my - 0.01f) continue;
                SegSeg(ma, mb, q.A, q.B, out var x, out var y);
                if ((x - y).magnitude < mr + q.RadiusM + TouchM && y.y >= x.y - 0.01f) { Wake(q, why); woke?.Add(q); }
            }
        }
        // a piece gone (taken away, burned to nothing, removed)
        public void Forget(T p) { if (p == null) return; restGaps.Remove(p); watching.Remove(p); }

        // the worst gap under any frozen piece (a gap = it floats)
        public static float WorstFloat(IEnumerable<T> list, out T worst)
        {
            float m = 0f; worst = null;
            foreach (var p in list) { if (p == null || !p.Frozen) continue; float g = p.GapBelow(1f); if (g > m) { m = g; worst = p; } }
            return m;
        }

        // the closest points of two segments (pure)
        public static void SegSeg(Vector3 p1, Vector3 q1, Vector3 p2, Vector3 q2, out Vector3 c1, out Vector3 c2)
        {
            Vector3 d1 = q1 - p1, d2 = q2 - p2, r = p1 - p2; float a = Vector3.Dot(d1, d1), e = Vector3.Dot(d2, d2), f = Vector3.Dot(d2, r), s, t;
            if (a <= 1e-8f && e <= 1e-8f) { c1 = p1; c2 = p2; return; }
            if (a <= 1e-8f) { s = 0f; t = Mathf.Clamp01(f / e); }
            else
            {
                float c = Vector3.Dot(d1, r);
                if (e <= 1e-8f) { t = 0f; s = Mathf.Clamp01(-c / a); }
                else
                {
                    float b = Vector3.Dot(d1, d2), den = a * e - b * b;
                    s = den != 0f ? Mathf.Clamp01((b * f - c * e) / den) : 0f;
                    t = (b * s + f) / e;
                    if (t < 0f) { t = 0f; s = Mathf.Clamp01(-c / a); } else if (t > 1f) { t = 1f; s = Mathf.Clamp01((b - c) / a); }
                }
            }
            c1 = p1 + d1 * s; c2 = p2 + d2 * t;
        }
    }
}
