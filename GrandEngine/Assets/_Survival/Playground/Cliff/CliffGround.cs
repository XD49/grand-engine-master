using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Playground
{
    /// <summary>
    /// CLIFF-PG-1: the ground under the test wall, m over the wall's foot. A copy of the Level Designer's rule
    /// (tools/level/ld_gen8/test1.py, shape) on flat land and without the 2 m step.
    /// u = along the wall, to the right as he faces it, from its middle. y = metres behind the front of row 1.
    /// </summary>
    public static class CliffGround
    {
        // left to right as he faces the wall: LD's East wall, its step column (10) left out
        public static readonly string[] Rows =
        {
            "End_L B A HA C A Ledge_6 B C A B HB C A B End_R",
            "End_L A C B HA A B C A Ledge_4 B C HB A B C A End_R",
            "End_L D A E C HA B D A E C D A HB E B A C D End_R",
        };
        public const int Columns = 16;
        public const float Wide = 8f, RowUp = 8f, RowBack = 2f, Top = 24f;
        const float Bank = 9f, Crest = 3f, Steep = 1.05f;

        public struct Hand
        {
            public float U;
            public bool A;
            public float Dip => U + (A ? -0.5f : 0.8f);
        }
        static List<Hand> hands;
        public static List<Hand> Hands
        {
            get
            {
                if (hands != null) return hands;
                hands = new List<Hand>();
                var row = Rows[0].Split(' ');
                for (int i = 0; i < row.Length; i++)
                    if (row[i] == "HA" || row[i] == "HB")
                        hands.Add(new Hand { U = Col(i, 0), A = row[i] == "HA" });
                return hands;
            }
        }

        /// <summary>u of piece i (0 = first) of row r (0, 1, 2): every row is one piece longer at both ends</summary>
        public static float Col(int i, int r) => Wide * (i - r - (Columns - 1) * 0.5f);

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
        public static float Cut(float u)
        {
            float c = 6.9f;
            foreach (var h in Hands) c = Mathf.Max(c, 6.9f + 1.2f * Ss(2f, 0f, Mathf.Abs(u - h.Dip) - 1.5f));
            return c;
        }

        public static float Height(float u, float y)
        {
            float h = 4f * Columns;
            float au = Mathf.Abs(u);
            float n = 0.5f * Mathf.Sin(0.11f * u + 0.07f * y + 1f) + 0.35f * Mathf.Sin(0.23f * u - 0.17f * y + 2f) + 0.18f * Mathf.Sin(0.47f * u + 0.39f * y);
            float t = Top + 0.07f * Mathf.Max(y - 10f, 0f);
            float a = au + 0.25f * n * Ss(h - 14f, h - 6f, au);
            float up = h - Bank + Top / Steep;
            if (y > Cut(u))
            {
                float behind = t - Steep * Mathf.Max(0f, a - (up + Crest)) - 0.6f * Mathf.Max(0f, y - 65f);
                foreach (var hd in Hands)
                {
                    float w = hd.A ? 2.2f : 2.5f;
                    float c = hd.A ? 5f : 4.5f;
                    float half = w * 0.5f + (c - w) * 0.5f;
                    behind -= 2.05f * Ss(half + 0.4f, w * 0.5f, Mathf.Abs(u - hd.Dip)) * Ss(20f, 12f, y);
                }
                return Smax(0f, behind, 2.5f);
            }
            float side = Mathf.Max(0f, Mathf.Max(up - a, a - (up + Crest)));
            float front = Mathf.Max(-6f - y + 0.25f * n, 0f);
            float bank = t - Steep * Mathf.Sqrt(side * side + front * front);
            return Smax(0f, bank, 1.2f);
        }
    }
}
