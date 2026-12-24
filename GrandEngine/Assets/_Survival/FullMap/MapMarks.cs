using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace GE.Survival.FullMap
{
    /// <summary>The sharp marks over the dots: discs, lines and shapes with a soft edge of one pixel. px from the middle of the glass, y up.</summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class MapMarks : MaskableGraphic
    {
        readonly List<UIVertex> v = new List<UIVertex>();
        readonly List<int> t = new List<int>();
        const float Soft = 0.7f;

        public void Begin() { v.Clear(); t.Clear(); }
        public void Send() => SetVerticesDirty();
        protected override void OnPopulateMesh(VertexHelper h)
        {
            h.Clear();
            h.AddUIVertexStream(v, t);
        }
        int V(Vector2 p, Color c)
        {
            var x = UIVertex.simpleVert;
            x.position = p;
            x.color = c;
            v.Add(x);
            return v.Count - 1;
        }
        void Quad(int a, int b, int c, int d) { t.Add(a); t.Add(b); t.Add(c); t.Add(a); t.Add(c); t.Add(d); }
        static Color Clear(Color c) => new Color(c.r, c.g, c.b, 0f);

        public void Disc(Vector2 at, float r, Color c, float soft = Soft)
        {
            const int N = 36;
            int mid = V(at, c), first = v.Count;
            for (int i = 0; i < N; i++)
            {
                float a = i * Mathf.PI * 2f / N;
                var d = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                V(at + d * Mathf.Max(0f, r - soft), c);
                V(at + d * (r + soft), Clear(c));
            }
            for (int i = 0; i < N; i++)
            {
                int a = first + i * 2, b = first + (i + 1) % N * 2;
                t.Add(mid); t.Add(a); t.Add(b);
                Quad(a, a + 1, b + 1, b);
            }
        }
        public void Line(Vector2 a, Vector2 b, float wide, Color c)
        {
            var d = b - a;
            if (d.sqrMagnitude < 1e-4f) return;
            d.Normalize();
            var n = new Vector2(-d.y, d.x);
            float i = Mathf.Max(0f, wide * 0.5f - Soft * 0.5f), o = wide * 0.5f + Soft;
            int k = v.Count;
            foreach (var p in new[] { a, b })
            {
                V(p + n * o, Clear(c));
                V(p + n * i, c);
                V(p - n * i, c);
                V(p - n * o, Clear(c));
            }
            for (int q = 0; q < 3; q++) Quad(k + q, k + q + 4, k + q + 5, k + q + 1);
        }
        public void Ring(Vector2 at, float r, int sides, float turnDeg, float wide, Color c)
        {
            for (int i = 0; i < sides; i++) Line(On(at, r, turnDeg + i * 360f / sides), On(at, r, turnDeg + (i + 1) * 360f / sides), wide, c);
        }
        static Vector2 On(Vector2 at, float r, float deg) => at + new Vector2(Mathf.Cos(deg * Mathf.Deg2Rad), Mathf.Sin(deg * Mathf.Deg2Rad)) * r;
        /// <summary>His mark: tip, two heels and a notch, turned by the compass</summary>
        public void Arrow(Vector2 at, float r, float yawDeg, Color c)
        {
            Vector2 P(float x, float y)
            {
                float a = -yawDeg * Mathf.Deg2Rad;
                return at + new Vector2(x * Mathf.Cos(a) - y * Mathf.Sin(a), x * Mathf.Sin(a) + y * Mathf.Cos(a)) * r;
            }
            Vector2 tip = P(0f, 1f), left = P(-.8f, -.85f), notch = P(0f, -.45f), right = P(.8f, -.85f);
            int k = V(tip, c);
            V(left, c); V(notch, c); V(right, c);
            Quad(k, k + 1, k + 2, k + 3);
            Line(tip, left, 1.2f, c);
            Line(left, notch, 1.2f, c);
            Line(notch, right, 1.2f, c);
            Line(right, tip, 1.2f, c);
        }
        /// <summary>Four corners of a square</summary>
        public void Corners(Vector2 at, float half, float arm, float wide, Color c)
        {
            for (int x = -1; x <= 1; x += 2)
                for (int y = -1; y <= 1; y += 2)
                {
                    var p = at + new Vector2(x, y) * half;
                    Line(p + new Vector2(x * wide * .5f, 0f), p - new Vector2(x * arm, 0f), wide, c);
                    Line(p, p - new Vector2(0f, y * arm), wide, c);
                }
        }
        /// <summary>Two discs whose edges are nearer than two fillets run into one shape: the skin between them</summary>
        public bool Neck(Vector2 a, float ra, Vector2 b, float rb, float fillet, Color c)
        {
            float d = Vector2.Distance(a, b);
            if (d >= ra + rb + 2f * fillet || d <= Mathf.Abs(ra - rb) + 1f) return false;
            var x = (b - a) / d;
            var y = new Vector2(-x.y, x.x);
            float A = ra + fillet, B = rb + fillet, m = (d * d + A * A - B * B) / (2f * d), h = Mathf.Sqrt(Mathf.Max(0f, A * A - m * m));
            if (h <= fillet + .5f) return false;
            float from = m * ra / A, to = d - (d - m) * rb / B;
            if (to - from < .5f) return false;
            const int N = 10;
            int k = v.Count;
            for (int i = 0; i <= N; i++)
            {
                float s = Mathf.Lerp(from, to, i / (float)N), w = h - Mathf.Sqrt(Mathf.Max(0f, fillet * fillet - (s - m) * (s - m)));
                var p = a + x * s;
                V(p + y * (w + Soft), Clear(c));
                V(p + y * Mathf.Max(0f, w - Soft), c);
                V(p - y * Mathf.Max(0f, w - Soft), c);
                V(p - y * (w + Soft), Clear(c));
            }
            for (int i = 0; i < N; i++)
                for (int q = 0; q < 3; q++) Quad(k + i * 4 + q, k + i * 4 + q + 4, k + i * 4 + q + 5, k + i * 4 + q + 1);
            return true;
        }
    }
}
