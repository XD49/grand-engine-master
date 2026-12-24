using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Playground
{
    /// <summary>
    /// CLIFF-PG-1: a test wall and the ground under it, m over the wall's foot. A copy of the Level Designer's rules
    /// (tools/level/ld_gen8/test1.py and test2.py: shape, dip, bend, cutline) on flat land and without the 2 m step.
    /// u = along the wall, to the right as he faces it, from its middle. y = metres behind the front of row 1.
    /// </summary>
    public sealed class CliffLine
    {
        public const float Wide = 8f, RowUp = 8f, RowBack = 2f, Top = 24f;
        const float Bank = 9f, Crest = 3f, Steep = 1.05f;

        public struct Hand
        {
            public float U;
            public bool A;
            /// <summary>ART-CLIFF-1f: the notch's middle is 0.2 m left of the piece's middle, for A and B</summary>
            public float Dip => U - 0.2f;
        }
        /// <summary>A straight run of the front line: from u From to u To, through At at u Mid, looking into the hill along Yaw degrees</summary>
        struct Run
        {
            public float From, To, Mid, Yaw;
            public Vector2 At;
        }

        /// <summary>Three rows of piece letters from left to right; each row is one piece longer at both ends than the one under it</summary>
        public readonly string[][] Rows;
        public readonly int Columns;
        public readonly List<Hand> Hands = new List<Hand>();
        /// <summary>u of every crease where the wall turns 15 degrees</summary>
        public readonly List<float> Creases = new List<float>();
        readonly float backFrom, backSlope;
        readonly List<Run> runs = new List<Run>();
        readonly float[] yaws;
        readonly Vector2[] ats;

        public CliffLine(string[] rows, float yawLeft, float backFrom, float backSlope)
        {
            this.backFrom = backFrom;
            this.backSlope = backSlope;
            Rows = new[] { rows[0].Split(' '), rows[1].Split(' '), rows[2].Split(' ') };
            Columns = Rows[0].Length;
            for (int c = 0; c < Columns; c++)
            {
                string n = Rows[0][c];
                if (n == "HA" || n == "HB") Hands.Add(new Hand { U = Col(c), A = n == "HA" });
                if (Turn(n) != 0f) Creases.Add(Col(c));
            }
            // columns -2 to Columns + 1: rows 2 and 3 stick out at both ends
            yaws = new float[Columns + 4];
            ats = new Vector2[Columns + 4];
            yaws[0] = yawLeft;
            for (int k = 1; k < yaws.Length; k++)
            {
                int before = k - 3;
                yaws[k] = yaws[k - 1] + (before >= 0 && before < Columns ? Turn(Rows[0][before]) : 0f);
                ats[k] = ats[k - 1] + Right(yaws[k - 1]) * (Wide * 0.5f) + Right(yaws[k]) * (Wide * 0.5f);
            }
            // the middle between the two ends of row 1 is the wall's own zero
            var mid = (ats[2] - Right(yaws[2]) * (Wide * 0.5f) + ats[Columns + 1] + Right(yaws[Columns + 1]) * (Wide * 0.5f)) * 0.5f;
            for (int k = 0; k < ats.Length; k++) ats[k] -= mid;
            float from = -9999f;
            for (int c = 0; c < Columns; c++)
            {
                bool last = c == Columns - 1;
                if (Turn(Rows[0][c]) == 0f && !last) continue;
                float to = last ? 9999f : Col(c);
                runs.Add(new Run { From = from, To = to, Mid = Col(c), Yaw = yaws[c + 2], At = ats[c + 2] });
                from = to;
            }
        }

        /// <summary>ART-CLIFF-7: past an Out piece the wall turns away from him (into the hill 15 degrees to the left), past an In piece towards him</summary>
        public static float Turn(string n) => n.StartsWith("Out") ? -15f : n.StartsWith("In") ? 15f : 0f;
        static Vector2 Right(float yaw) => new Vector2(Mathf.Cos(yaw * Mathf.Deg2Rad), -Mathf.Sin(yaw * Mathf.Deg2Rad));
        static Vector2 Into(float yaw) => new Vector2(Mathf.Sin(yaw * Mathf.Deg2Rad), Mathf.Cos(yaw * Mathf.Deg2Rad));

        /// <summary>u of column c (0 = the first of row 1, -1 and -2 stand left of it)</summary>
        public float Col(int c) => Wide * (c - (Columns - 1) * 0.5f);
        public float HalfM => Columns * Wide * 0.5f;
        public float Yaw(int c) => yaws[c + 2];
        /// <summary>Where a piece of column c and row r (0, 1, 2) stands, x and z from the wall's middle</summary>
        public Vector3 Place(int c, int r)
        {
            var p = ats[c + 2] + Into(yaws[c + 2]) * (RowBack * r);
            return new Vector3(p.x, RowUp * r, p.y);
        }
        /// <summary>The place y m behind the front at u, x and z from the wall's middle</summary>
        public Vector3 World(float u, float y, out float yaw)
        {
            foreach (var r in runs)
            {
                if (u > r.To) continue;
                yaw = r.Yaw;
                var p = r.At + Right(r.Yaw) * (u - r.Mid) + Into(r.Yaw) * y;
                return new Vector3(p.x, 0f, p.y);
            }
            yaw = 0f;
            return Vector3.zero;
        }
        void Local(float x, float z, out float u, out float y)
        {
            float best = float.MaxValue;
            u = y = 0f;
            foreach (var r in runs)
            {
                var d = new Vector2(x, z) - r.At;
                var right = Right(r.Yaw);
                float v = Mathf.Clamp(r.Mid + Vector2.Dot(d, right), r.From, r.To);
                var off = d - right * (v - r.Mid);
                float m = off.magnitude;
                if (m >= best - 1e-4f) continue;
                best = m;
                u = v;
                y = Vector2.Dot(off, Into(r.Yaw)) < 0f ? -m : m;
            }
        }

        static float Ss(float a, float b, float x)
        {
            float t = Mathf.Clamp01((x - a) / (b - a));
            return t * t * (3f - 2f * t);
        }
        static float Smax(float a, float b, float k)
        {
            float d = Mathf.Abs(a - b);
            float m = Mathf.Max(a, b);
            return d < k ? m + (k - d) * (k - d) / (4f * k) : m;
        }

        /// <summary>Where the ground jumps from the foot to the top, m behind the front: hidden inside the rock</summary>
        public float Cut(float u)
        {
            float c = 6.9f;
            foreach (var h in Hands) c = Mathf.Max(c, 6.9f + 1.2f * Ss(3.6f, 2.4f, Mathf.Abs(u - h.Dip)));
            // thin rock at a turn: 0.7 m further back (LD-CLIFF-TEST-2)
            foreach (float k in Creases) c = Mathf.Max(c, 6.9f + 0.7f * Ss(4.6f, 3.4f, Mathf.Abs(u - k)));
            return c;
        }

        /// <summary>The ground's height at x, z from the wall's middle</summary>
        public float Height(float x, float z)
        {
            Local(x, z, out float u, out float y);
            float h = HalfM;
            float au = Mathf.Abs(u);
            float n = 0.5f * Mathf.Sin(0.11f * u + 0.07f * y + 1f) + 0.35f * Mathf.Sin(0.23f * u - 0.17f * y + 2f) + 0.18f * Mathf.Sin(0.47f * u + 0.39f * y);
            float t = Top + 0.07f * Mathf.Max(y - 10f, 0f);
            float a = au + 0.25f * n * Ss(h - 14f, h - 6f, au);
            float up = h - Bank + Top / Steep;
            if (y > Cut(u))
            {
                float behind = t - Steep * Mathf.Max(0f, a - (up + Crest)) - backSlope * Mathf.Max(0f, y - backFrom);
                // ART-CLIFF-1f: 4 m deep, 4.8 m wide at the bottom, 7 m at the top, full to y 11, gone at y 25
                foreach (var hd in Hands) behind -= 4f * Ss(3.5f, 2.4f, Mathf.Abs(u - hd.Dip)) * Ss(25f, 11f, y);
                return Smax(0f, behind, 2.5f);
            }
            float side = Mathf.Max(0f, Mathf.Max(up - a, a - (up + Crest)));
            float front = Mathf.Max(-6f - y + 0.25f * n, 0f);
            float bank = t - Steep * Mathf.Sqrt(side * side + front * front);
            return Smax(0f, bank, 1.2f);
        }
    }

    /// <summary>CLIFF-PG-1: the two test walls</summary>
    public static class CliffGround
    {
        // left to right as he faces the wall: LD's East wall of test 1, its step column (10) left out
        public static readonly CliffLine Main = new CliffLine(new[]
        {
            "End_L B A HA C A Ledge_6 B C A B HB C A B End_R",
            "End_L A C B HA A B C A Ledge_4 B C HB A B C A End_R",
            "End_L D A E C HA B D A E C D A HB E B A C D End_R",
        }, 0f, 65f, 0.6f);
        // four turns away from him, then four towards him, the two looks in turn; no letter beside or over itself
        public static readonly CliffLine Bend = new CliffLine(new[]
        {
            "End_L B Out OutB Out OutB C In InB In InB B End_R",
            "End_L A C Out OutB Out OutB A In InB In InB C B End_R",
            "End_L B C E Out OutB Out OutB D In InB In InB D A B End_R",
        }, 30f, 25f, 0.7f);
        public const float Wide = CliffLine.Wide, Top = CliffLine.Top;
    }
}
