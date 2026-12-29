using System;
using System.Collections.Generic;
using GE.Survival.Fire;
using UnityEngine;

namespace GE.Survival.Loop
{
    // Where a thrown stick comes to lie on a pile so that it stays there: as wood that rests on wood. The place its weight hangs
    // at has a log on each side of it, and it lies as high and as tilted as those two logs hold it. Only geometry, no physics:
    // the fire's own bodies take it from there.
    public static class TorchRest
    {
        // one part of a log that can hold wood up
        public struct Log
        {
            public Vector3 A;
            public Vector3 B;
            public float R;
            public bool Hot;
        }

        public struct Lie
        {
            // the hand's end and the far end
            public Vector3 A;
            public Vector3 B;
            // how far the nearer of its two supports is from the place its weight hangs at, m
            public float MarginM;
            public float Slope;
            // logs under it: 2, or 1 with an end on the snow
            public int Logs;
        }

        // the wood's body has eight flat sides, and a body laid along the world's axes or half way between them lies on a flat.
        // Along any other line it stands on an edge first and rolls
        const int Lines = 8;
        const float StepM = 0.04f;
        const int Steps = 4;
        const float LeastMarginM = 0.02f;
        const float GoodMarginM = 0.06f;
        const float MostSlope = 0.5f;

        struct Touch
        {
            public float U;
            public float Y;
            // 0: a log across it, 1: a log beside it (it would roll off that), 2: the snow
            public int Kind;
            public bool Hot;
            public float Tilt;
        }

        static readonly List<Touch> touches = new List<Touch>();

        // how far from the hand's end its weight hangs, m: the parts turned to ash weigh nothing, a thinner part weighs less.
        // cut: that many parts more are gone at the far end
        public static float BalanceM(WoodPiece p, bool handAtA, int cut = 0)
        {
            int n = p.S.Length;
            int last = 0;
            for (int j = 0; j < n; j++) if (p.S[TorchRule.Part(p, handAtA, j)].S != SegState.Ash) last = j;
            last = Mathf.Max(0, last - cut);
            float sum = 0f;
            float weight = 0f;
            for (int j = 0; j <= last; j++)
            {
                var s = p.S[TorchRule.Part(p, handAtA, j)];
                if (s.S == SegState.Ash) continue;
                float w = Mathf.Clamp(s.Kg0 > 0f ? s.Kg / s.Kg0 : 0f, 0.2f, 1f);
                sum += w * (j + 0.5f) / n * p.Len;
                weight += w;
            }
            return weight > 0f ? sum / weight : p.Len * 0.5f;
        }

        // at: the middle of the hot wood; now: the way it flies; bodyM: how much of its length is still wood; hangM: where its weight
        // hangs now; laterM: where it will hang once its burning part is gone. False: no place on these logs would hold it
        public static bool Find(List<Log> logs, Vector3 at, Vector3 now, float len, float bodyM, float r, float hangM, float laterM, Func<float, float, float> snow, out Lie lie)
        {
            lie = default;
            now.y = 0f;
            if (now.sqrMagnitude > 1e-6f) now.Normalize();
            float best = float.MinValue;
            for (int k = 0; k < Lines; k++)
            {
                float turn = k * Mathf.PI * 2f / Lines;
                var dir = new Vector3(Mathf.Cos(turn), 0f, Mathf.Sin(turn));
                for (int x = -Steps; x <= Steps; x++)
                for (int z = -Steps; z <= Steps; z++)
                {
                    var off = new Vector3(x * StepM, 0f, z * StepM);
                    var a = new Vector3(at.x, 0f, at.z) + off - dir * hangM;
                    if (!Rests(logs, a, dir, len, bodyM, r, hangM, laterM, snow, out var found, out float later, out float tilt)) continue;
                    float good = Mathf.Min(found.MarginM, GoodMarginM) * 20f;
                    good += Mathf.Clamp(later, -0.1f, 0.04f) * 5f;
                    good += found.Logs == 2 ? 1f : 0f;
                    good -= Mathf.Abs(found.Slope) * 2f + tilt * 0.5f + off.magnitude * 2f;
                    good += 0.2f * Vector3.Dot(dir, now);
                    if (good <= best) continue;
                    best = good;
                    lie = found;
                }
            }
            return best > float.MinValue;
        }

        // A straight stick on a heap lies on two things: of all pairs with one on each side of its weight, the pair that holds it highest there
        static bool Rests(List<Log> logs, Vector3 a, Vector3 dir, float len, float bodyM, float r, float hangM, float laterM, Func<float, float, float> snow, out Lie lie, out float later, out float tilt)
        {
            lie = default;
            later = 0f;
            tilt = 0f;
            touches.Clear();
            foreach (var g in logs) Meet(g, a, dir, bodyM, r);
            if (touches.Count == 0) return false;
            if (snow != null)
            {
                for (int k = 0; k <= 4; k++)
                {
                    float u = bodyM * k / 4f;
                    var q = a + dir * u;
                    touches.Add(new Touch { U = u, Y = snow(q.x, q.z) + r, Kind = 2 });
                }
            }
            float high = float.MinValue;
            Touch left = default;
            Touch right = default;
            foreach (var one in touches)
            {
                if (one.U >= hangM) continue;
                foreach (var two in touches)
                {
                    if (two.U < hangM) continue;
                    float y = one.Y + (two.Y - one.Y) * (hangM - one.U) / (two.U - one.U);
                    if (y <= high) continue;
                    high = y;
                    left = one;
                    right = two;
                }
            }
            if (high == float.MinValue || left.Kind == 1 || right.Kind == 1) return false;
            if (!left.Hot && !right.Hot) return false;
            float margin = Mathf.Min(hangM - left.U, right.U - hangM);
            float slope = (right.Y - left.Y) / (right.U - left.U);
            if (margin < LeastMarginM || Mathf.Abs(slope) > MostSlope) return false;
            later = Mathf.Min(laterM - left.U, right.U - laterM);
            tilt = left.Tilt + right.Tilt;
            float flat = 1f / Mathf.Sqrt(1f + slope * slope);
            var along = new Vector3(dir.x, slope, dir.z) * flat;
            var hang = a + dir * hangM;
            hang.y = high;
            lie.A = hang - along * hangM;
            lie.B = lie.A + along * len;
            lie.MarginM = margin;
            lie.Slope = slope;
            lie.Logs = (left.Kind == 0 ? 1 : 0) + (right.Kind == 0 ? 1 : 0);
            return true;
        }

        // where one part of a log meets the stick's line, seen from above
        static void Meet(Log g, Vector3 a, Vector3 dir, float bodyM, float r)
        {
            var d = new Vector2(g.B.x - g.A.x, g.B.z - g.A.z);
            float l = d.magnitude;
            var to = new Vector2(g.A.x - a.x, g.A.z - a.z);
            var u = new Vector2(dir.x, dir.z);
            float cross = l > 1e-4f ? (u.x * d.y - u.y * d.x) / l : 0f;
            float lift = g.R + r;
            if (Mathf.Abs(cross) >= 0.5f)
            {
                float s = (to.x * d.y - to.y * d.x) / l / cross;
                float v = (to.x * u.y - to.y * u.x) / cross / l;
                if (v < 0f || v > 1f || s < 0f || s > bodyM) return;
                touches.Add(new Touch { U = s, Y = Mathf.Lerp(g.A.y, g.B.y, v) + lift, Hot = g.Hot, Tilt = Mathf.Abs(g.B.y - g.A.y) / l });
                return;
            }
            // it runs beside the stick: in the way where the two are nearer than their thickness
            for (int k = 0; k <= 4; k++)
            {
                var q = to + d * (k / 4f);
                float s = q.x * u.x + q.y * u.y;
                float side = Mathf.Abs(q.x * u.y - q.y * u.x);
                if (side >= lift || s < 0f || s > bodyM) continue;
                float up = Mathf.Sqrt(lift * lift - side * side);
                touches.Add(new Touch { U = s, Y = Mathf.Lerp(g.A.y, g.B.y, k / 4f) + up, Kind = 1, Hot = g.Hot });
            }
        }
    }
}
