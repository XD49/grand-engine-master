using System;
using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Shepherd
{
    /// <summary>The land as a big walker feels it. The game answers with casts and the land's own calls, a test with sums</summary>
    public interface IWalkLand
    {
        /// <summary>The height a foot stands on here: the highest floor not more than `over` above at.y</summary>
        float Ground(Vector3 at, float over);
        /// <summary>The height of the land itself, without what stands on it</summary>
        float Bare(Vector3 at);
        /// <summary>Nothing solid within r m of the line from `low` to `high` m over the feet (the land itself does not count)</summary>
        bool Room(Vector3 feet, float r, float low, float high);
        /// <summary>No place for it: off the land, water too deep, ice too thin</summary>
        bool Closed(Vector3 at);
        /// <summary>The part of its speed the snow, the slope and the wind leave it, 0..1</summary>
        float Share(Vector3 at, Vector3 dir);
    }

    // HOW THE SHEPHERD GETS ABOUT (the director 1 Jan: "Make sure the shepherd can walk on terrain and walk up 1 meter step").
    // It looks for a way on a 1 m net over the real land: up and down steps to shepherd.step_up_m and step_down_m, no long slope over shepherd.slope_deg,
    // no water or thin ice, and room for its body between trunks, rocks and walls. Where there is none it goes round, and where it cannot go round it
    // does not set out. Held up on the way it looks again, then gives the walk up: it never walks on the spot.
    // World state: its place. The same land and the same numbers give the same way on every machine.
    public sealed class ShepherdWalk
    {
        sealed class Node { public int X, Z; public Vector3 At; public float G, F; public Node From; public bool Done; }
        const float SlopeOverM = 3f, HeadM = 4.2f; const int PerPlan = 7000, PerStep = 9000; const float Lean = 1.5f; // it looks toward its goal first: the way found may be half as long again as the best, for a tenth of the looking
        readonly ShepherdNumbers n; readonly IWalkLand land; readonly List<Node> heap = new List<Node>(); readonly Dictionary<long, Node> nodes = new Dictionary<long, Node>(); readonly List<Vector3> line = new List<Vector3>();
        bool again; int budget = PerStep, at; float checkT, stuckT; Vector3 mark;
        public readonly List<Vector3> Points = new List<Vector3>();
        /// <summary>m of the way it has found</summary>
        public float LengthM { get; private set; }
        /// <summary>It gave the walk up: the way closed and there is no other</summary>
        public bool Held { get; private set; }
        /// <summary>The way it wants to face to go on</summary>
        public Vector3 Heading { get; private set; }
        public float Share { get; private set; } = 1f; public int Plans, NoWay, Again, Helds, Looked; // read-outs
        public ShepherdWalk(ShepherdNumbers numbers, IWalkLand walkLand) { n = numbers; land = walkLand; }

        /// <summary>May it stand at b, coming from a? y of b comes back on the ground</summary>
        bool Fits(Vector3 a, ref Vector3 b, float room)
        {
            Looked++; if (land.Closed(b)) return false; b.y = a.y; b.y = land.Ground(b, n.stepUpM + 0.3f); float d = b.y - a.y; if (d > n.stepUpM || -d > n.stepDownM) return false;
            float gx = land.Bare(b + Vector3.right * (SlopeOverM * 0.5f)) - land.Bare(b - Vector3.right * (SlopeOverM * 0.5f)), gz = land.Bare(b + Vector3.forward * (SlopeOverM * 0.5f)) - land.Bare(b - Vector3.forward * (SlopeOverM * 0.5f)), tan = Mathf.Tan(n.slopeDeg * Mathf.Deg2Rad) * SlopeOverM; if (gx * gx + gz * gz > tan * tan) return false; // no zigzag up a wall of snow either
            for (int i = 0; i < 4; i++) { var p = b + new Vector3(i == 0 ? 0.65f : i == 1 ? -0.65f : 0f, 0f, i == 2 ? 0.65f : i == 3 ? -0.65f : 0f); if (land.Closed(p)) return false; float s = land.Ground(p, n.stepUpM + 0.3f) - b.y; if (s > n.stepUpM + 0.05f || -s > n.stepDownM + 0.05f) return false; } // a foot to each side finds ground too
            return land.Room(b, room, n.stepUpM + 0.1f, HeadM);
        }
        bool TooSteep(float rise, float over) => over >= 2f && Mathf.Abs(rise) > Mathf.Tan(n.slopeDeg * Mathf.Deg2Rad) * over;
        static long Key(int x, int z) => ((long)x << 32) ^ (uint)z;

        /// <summary>Once a step of the game: how much it may look</summary>
        public void Begin() => budget = PerStep;
        /// <summary>A way from a to b. False: there is none (or not enough looking left in this step: ask again in the next)</summary>
        public bool Plan(Vector3 a, Vector3 b)
        {
            Plans++; Points.Clear(); at = 0; Held = false; LengthM = 0f; if (budget <= 0) { NoWay++; return false; }
            var end = b; end.y = land.Ground(new Vector3(b.x, a.y, b.z), 60f); var e0 = end; if (!Fits(end, ref e0, n.bodyHalfM)) { NoWay++; return false; }
            heap.Clear(); nodes.Clear(); int gx = Mathf.RoundToInt(b.x - a.x), gz = Mathf.RoundToInt(b.z - a.z), looked = 0; var s = new Node { At = a }; s.F = Left(0, 0, gx, gz); nodes[0] = s; Push(s); Node last = null;
            while (heap.Count > 0 && looked < PerPlan && budget > 0)
            {
                var c = Pop(); if (c.Done) continue; c.Done = true; if (c.X == gx && c.Z == gz) { last = c; break; }
                for (int dx = -1; dx <= 1; dx++) for (int dz = -1; dz <= 1; dz++)
                {
                    if (dx == 0 && dz == 0) continue; int x = c.X + dx, z = c.Z + dz; long k = Key(x, z); nodes.TryGetValue(k, out var o); if (o != null && o.Done) continue; float m = dx != 0 && dz != 0 ? 1.4142f : 1f;
                    var p = new Vector3(a.x + x, c.At.y, a.z + z); looked++; budget--; if (!Fits(c.At, ref p, Flat.Dist(a, p) < 1.6f ? Mathf.Min(0.6f, n.bodyHalfM) : n.bodyHalfM)) continue; // it may stand close beside a trunk already: then it can step away
                    var back = c; float run = m; while (run < SlopeOverM && back.From != null) { run += Flat.Dist(back.At, back.From.At); back = back.From; } if (TooSteep(p.y - back.At.y, run)) continue;
                    float g = c.G + m * (1f + 0.7f * Mathf.Abs(p.y - c.At.y)); if (o != null && g >= o.G) continue; o = o ?? new Node { X = x, Z = z }; if (o.From != null) { o = new Node { X = x, Z = z }; } // an older copy may still lie in the heap
                    o.At = p; o.G = g; o.F = g + Lean * Left(x, z, gx, gz); o.From = c; nodes[k] = o; Push(o);
                }
            }
            if (last == null) { NoWay++; return false; }
            line.Clear(); for (var c = last; c != null; c = c.From) line.Add(c.At); line.Reverse(); line[line.Count - 1] = e0; int i = 0; while (i < line.Count - 1) { int j = Mathf.Min(i + 14, line.Count - 1); while (j > i + 1 && !Straight(line[i], line[j])) j -= j - i > 6 ? 3 : 1; LengthM += Flat.Dist(line[i], line[j]); Points.Add(line[j]); i = j; } // pulled straight where the straight line is as good
            mark = a; stuckT = checkT = 0f; Heading = Flat.Dir(a, Points[0]); return true;
        }
        static float Left(int x, int z, int gx, int gz) { int dx = Mathf.Abs(gx - x), dz = Mathf.Abs(gz - z); return Mathf.Max(dx, dz) + 0.4142f * Mathf.Min(dx, dz); }
        bool Straight(Vector3 a, Vector3 b, float most = float.MaxValue)
        {
            float m = Flat.Dist(a, b), to = Mathf.Min(m, most); var d = Flat.Dir(a, b); int k = Mathf.Max(1, Mathf.CeilToInt(to / 0.5f)); var was = a; float y3 = a.y; int from = 0; var ys = new float[k + 1]; ys[0] = a.y;
            for (int i = 1; i <= k; i++) { var p = a + d * (to * i / k); p.y = was.y; if (!Fits(was, ref p, Flat.Dist(a, p) < 1.6f ? Mathf.Min(0.6f, n.bodyHalfM) : n.bodyHalfM * 0.95f)) return false; ys[i] = p.y; while ((i - from) * to / k > SlopeOverM + 0.01f) from++; y3 = ys[from]; if (TooSteep(p.y - y3, (i - from) * to / k)) return false; was = p; }
            return most < m || Mathf.Abs(was.y - b.y) < 0.3f;
        }

        /// <summary>One step along the way. yaw: how its body stands now: it turns first, then walks. What comes back is its new place</summary>
        public Vector3 Step(float dt, Vector3 from, float ms, float yaw)
        {
            if (at >= Points.Count && !Held) { Held = true; Helds++; } if (Held || ms <= 0f) return from; while (at < Points.Count - 1 && Flat.Dist(from, Points[at]) < 0.5f) at++; var to = Points[at]; float left = Flat.Dist(from, to); if (left < 0.05f) return from;
            var d = Heading = Flat.Dir(from, to); float off = Mathf.Abs(Mathf.DeltaAngle(yaw, Flat.Yaw(d)));
            if ((checkT -= dt) <= 0f) { checkT = 0.5f; if (!Straight(from, to, 2.5f) && !Re(from)) return from; }
            Share = land.Share(from, d); var near = from + d * 0.9f; if (Mathf.Abs(land.Ground(near, n.stepUpM + 0.3f) - from.y) > 0.4f || Mathf.Abs(land.Ground(from - d * 0.5f, n.stepUpM + 0.3f) - from.y) > 0.4f) Share *= n.stepSlow; // a high step is heavy work
            float go = off > 50f ? 0f : ms * Share * Mathf.Cos(off * Mathf.Deg2Rad); if (off <= 50f) stuckT += dt; if (Flat.Dist(from, mark) > 0.4f) { mark = from; stuckT = 0f; again = false; } else if (stuckT > Mathf.Max(4f, 2f / ms)) { if (again) { Held = true; Helds++; return from; } if (!Re(from)) return from; again = true; } // looked again once and still no step further: it gives this walk up
            var p = from + d * Mathf.Min(go * dt, left); float y = land.Ground(p, n.stepUpM + 0.3f); p.y = Mathf.MoveTowards(from.y, y, Mathf.Max(1f, Mathf.Abs(y - from.y) * 4f) * dt); return p;
        }
        bool Re(Vector3 from) { Again++; var goal = Points[Points.Count - 1]; from.y = land.Ground(from, n.stepUpM + 0.3f); Begin(); if (Plan(from, goal)) return true; Held = true; Helds++; return false; }

        void Push(Node x) { heap.Add(x); int i = heap.Count - 1; while (i > 0) { int p = (i - 1) / 2; if (heap[p].F <= heap[i].F) break; (heap[p], heap[i]) = (heap[i], heap[p]); i = p; } }
        Node Pop() { var r = heap[0]; int k = heap.Count - 1; heap[0] = heap[k]; heap.RemoveAt(k); int i = 0; while (true) { int a = i * 2 + 1, b = a + 1, m = i; if (a < k && heap[a].F < heap[m].F) m = a; if (b < k && heap[b].F < heap[m].F) m = b; if (m == i) break; (heap[m], heap[i]) = (heap[i], heap[m]); i = m; } return r; }
    }

    /// <summary>From how far a machine sees somebody, by the patrol's own rows: night and thick snowfall or fog shorten it, so does a forest he stands in</summary>
    public struct SightRows
    {
        public float DayM, NightM, ForestDayM, ForestNightM, FogShare;
        /// <summary>fogAtDayM: how much the air hides at DayM, 0..1</summary>
        public float Range(bool night, float fogAtDayM, bool inForest) { bool dark = night || fogAtDayM >= FogShare; float m = dark ? NightM : DayM; return inForest ? Mathf.Min(m, dark ? ForestNightM : ForestDayM) : m; }
    }
}
