using System;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.World
{
    // S0-SNOW-MERGE step 2 on the world: the snow is born drifted by one prevailing wind over a square around the start.
    [Serializable]
    public sealed class BornSnowSettings
    {
        [Tooltip("Start with born-drifted snow (the key J flips it while playing)")] public bool on = true;
        [Tooltip("The prevailing wind comes FROM this compass bearing, deg (0 north, 90 east, 270 west)")] public float windFromDeg = 285f;
        [Tooltip("The prevailing wind over open ground, m/s")] public float windMs = 12f;
        [Tooltip("The drifted square around the start, m (outside it the snow stays as before)")] public float size = 1000f;
        [Tooltip("Extra ground worked around the square and then thrown away, m (the drift's upwind edge is always scoured)")] public float margin = 96f;
        [Tooltip("Inside the square's edge, born snow blends into the old snow over this width, m")] public float blend = 32f;
        public BornDriftSettings drift = new BornDriftSettings { hours = 4f, calmPerHour = 6f, packedBase = new PackedBaseSettings { depth = 0.15f } }; // calm 6/h: the world drift's own (no born stripes)

        public Vector2 WindToward() { float a = windFromDeg * Mathf.Deg2Rad; return -new Vector2(Mathf.Sin(a), Mathf.Cos(a)); }
    }

    // the born depth on the world's ground points of one square (global point indices), read by WorldGen.MakePiece on any thread
    public sealed class BornSnowMap
    {
        public readonly int Gx0, Gz0, N, Inner0, Inner1, Blend; // Inner0..Inner1: the square without the margin (local indices)
        public readonly float[,] Depth;  // all the snow, m
        public float[,] Packed;            // the packed base under it (PACKED-BASE; all zero for the all-loose map), m
        public float[,] Ground;            // the ground it lay on (WORLD-DRIFT builds its coarse ground from it), m
        public bool[,] Water;              // the lake (its snow is the lake's own, not born)
        public float Cell; public Vector2 Origin; // the point grid: point (i, j) stands at Origin + (i, j) x Cell
        public BornDriftReport Report; public double HeightsMs;

        public BornSnowMap(int gx0, int gz0, int n, int inner0, int inner1, int blend, float[,] depth)
        { Gx0 = gx0; Gz0 = gz0; N = n; Inner0 = inner0; Inner1 = inner1; Blend = Mathf.Max(1, blend); Depth = depth; }

        // the born depth at a global point and how much of it to use (0 outside the square, 1 well inside)
        public bool TryGet(int gx, int gz, out float depth, out float weight)
        {
            int i = gx - Gx0, j = gz - Gz0; depth = 0f; weight = 0f;
            if (i < Inner0 || j < Inner0 || i > Inner1 || j > Inner1) return false;
            int edge = Mathf.Min(Mathf.Min(i - Inner0, Inner1 - i), Mathf.Min(j - Inner0, Inner1 - j));
            float t = Mathf.Clamp01(edge / (float)Blend); weight = t * t * (3f - 2f * t);
            depth = Depth[i, j]; return true;
        }
        // the packed base at a global point (0 outside the square or on the all-loose map)
        public float PackedAt(int gx, int gz)
        {
            int i = gx - Gx0, j = gz - Gz0;
            if (Packed == null || i < Inner0 || j < Inner0 || i > Inner1 || j > Inner1) return 0f;
            return Packed[i, j];
        }

        // WORLD-DRIFT: the slow coarse drift over the square (without its margin), cells of about `cell` m (whole points)
        public WorldDrift MakeWorldDrift(float cell)
        {
            int K = Mathf.Max(1, Mathf.RoundToInt(cell / Cell)), n = (Inner1 - Inner0 + 1) / K;
            var o = Origin + new Vector2(Inner0, Inner0) * Cell - new Vector2(Cell, Cell) * 0.5f;
            var w = new WorldDrift(o, n, n, K * Cell);
            for (int cj = 0; cj < n; cj++) for (int ci = 0; ci < n; ci++)
            {
                double g = 0, s = 0; int c = 0;
                for (int b = 0; b < K; b++) for (int a = 0; a < K; a++)
                {
                    int i = Inner0 + ci * K + a, j = Inner0 + cj * K + b; float p = Packed != null ? Packed[i, j] : 0f;
                    g += Ground[i, j] + p; c++;
                    if (Water == null || !Water[i, j]) s += Depth[i, j] - p;
                }
                int k = w.Index(ci, cj); w.Grid.Ground[k] = (float)(g / c); w.Grid.Snow[k] = (float)(s / c);
            }
            w.Ready(); return w;
        }
    }
}
