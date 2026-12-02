using UnityEngine;

namespace GrandEngine
{
    // Playtest 1 item 7: the lab's "natural" rev curve, ported from studio-board/studio.html (naturalPts, interp, torque, rebuildCurve)
    // with Engine Draft 1's values (i6 preset: punch 1, top 1.05; Punch 0.5, Top end 0.5). Torque = how fast the needle climbs at x.
    public static class RevCurve
    {
        public const int NPts = 7;
        public const float Start = 0.12f;          // the lab measures rev time from x = 0.12; a rev starts here
        const float PresetPunch = 1f, PresetTop = 1.05f;
        static float[] pts; static float k; static Vector4 builtFor = new Vector4(-1, -1, -1, -1);
        // the inputs are knobs now (the Rev Bench tunes them live): rebuild when one changes
        static Vector4 Inputs => new Vector4(DraftOne.Punch, DraftOne.TopEnd, Tune.WinCenterLo + Tune.WinCenterHi, Tune.RevTime);
        static bool Stale() => Inputs != builtFor;

        public static float[] Points { get { if (pts == null || Stale()) Build(); return pts; } }
        // scales torque so the needle goes from Start to the middle of the green zone in 0.9 x RevTime at full throttle (lab TQK)
        public static float K { get { if (pts == null || Stale()) Build(); return k; } }

        static void Build()
        {
            builtFor = Inputs;
            float lp = DraftOne.Punch * PresetPunch, te = DraftOne.TopEnd * PresetTop;
            pts = new float[NPts]; float mx = 0f;
            for (int i = 0; i < NPts; i++)
            {
                float x = i / (float)(NPts - 1);
                pts[i] = Mathf.Max(0.12f, (1f - Mathf.Exp(-4f * (x + 0.1f) * lp)) * (1f - 0.62f * Mathf.Pow(x, 2.2f) / te));
                mx = Mathf.Max(mx, pts[i]);
            }
            for (int i = 0; i < NPts; i++) pts[i] = Mathf.Round(pts[i] / mx * 1000f) / 1000f;
            float c = (Tune.WinCenterLo + Tune.WinCenterHi) / 2f, a = Start, T = 0f; int n = 80;
            for (int i = 0; i < n; i++) T += (c - a) / n / Torque(a + (c - a) * (i + 0.5f) / n);
            k = T / (Tune.RevTime * 0.9f);
        }

        // Catmull-Rom through the points (lab interp), never below 0.05
        public static float Torque(float x)
        {
            var p = Points; int n = p.Length - 1;
            float t = Mathf.Clamp01(x) * n; int i = Mathf.Min(n - 1, Mathf.FloorToInt(t)); float u = t - i;
            float p0 = p[Mathf.Max(0, i - 1)], p1 = p[i], p2 = p[i + 1], p3 = p[Mathf.Min(n, i + 2)];
            float v = 0.5f * ((2f * p1) + (-p0 + p2) * u + (2f * p0 - 5f * p1 + 4f * p2 - p3) * u * u + (-p0 + 3f * p1 - 3f * p2 + p3) * u * u * u);
            return Mathf.Max(0.05f, v);
        }
    }
}
