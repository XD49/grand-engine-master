using System;
using UnityEngine;

namespace GE.Survival.Terrain
{
    // LAND-12K-HARD-1: the few UnityEngine helpers that do more than one float step, with every step rounded to float.
    // Same formulas as UnityEngine's (so the .NET result is the same bit for bit); on Mono the casts stop it keeping the
    // steps in double. The land code calls these in place of Mathf.Lerp, v.magnitude and so on (the rounding tool swaps them).
    public static class SM
    {
        public static float Clamp01(float v) => v < 0f ? 0f : v > 1f ? 1f : v;
        public static float Lerp(float a, float b, float t) => (float)(a + (float)((float)(b - a) * Clamp01(t)));
        public static float InverseLerp(float a, float b, float v) => a != b ? Clamp01((float)((float)(v - a) / (float)(b - a))) : 0f;
        public static float SmoothStep(float from, float to, float t)
        {
            t = Clamp01((float)((float)(t - from) / (float)(to - from)));
            t = (float)((float)((float)((float)(-2f * t) * t) * t) + (float)((float)(3f * t) * t));
            return (float)((float)(to * t) + (float)(from * (float)(1f - t)));
        }
        public static float Repeat(float t, float length)
        {
            float r = (float)(t - (float)((float)Math.Floor((float)(t / length)) * length));
            return r < 0f ? 0f : r > length ? length : r;
        }
        public static float Dot(Vector2 a, Vector2 b) => (float)((float)(a.x * b.x) + (float)(a.y * b.y));
        public static float Sqr(Vector2 v) => (float)((float)(v.x * v.x) + (float)(v.y * v.y));
        public static float Mag(Vector2 v) => (float)Math.Sqrt((float)((float)(v.x * v.x) + (float)(v.y * v.y)));
        public static Vector2 Norm(Vector2 v) { float m = Mag(v); return m > 1E-05f ? new Vector2((float)(v.x / m), (float)(v.y / m)) : new Vector2(0f, 0f); }
        public static Vector2 Lerp(Vector2 a, Vector2 b, float t) { t = Clamp01(t); return new Vector2((float)(a.x + (float)((float)(b.x - a.x) * t)), (float)(a.y + (float)((float)(b.y - a.y) * t))); }
        public static float Mag(Vector3 v) => (float)Math.Sqrt((float)((float)((float)(v.x * v.x) + (float)(v.y * v.y)) + (float)(v.z * v.z)));
        public static Vector3 Norm(Vector3 v) { float m = Mag(v); return m > 1E-05f ? new Vector3((float)(v.x / m), (float)(v.y / m), (float)(v.z / m)) : new Vector3(0f, 0f, 0f); }
        public static float XMax(Rect r) => (float)(r.width + r.x);
        public static float YMax(Rect r) => (float)(r.height + r.y);
        public static bool Contains(Rect r, Vector2 p) => p.x >= r.x && p.x < XMax(r) && p.y >= r.y && p.y < YMax(r);
    }
}
