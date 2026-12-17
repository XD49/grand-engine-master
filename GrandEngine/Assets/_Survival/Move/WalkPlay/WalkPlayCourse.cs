using System.Collections.Generic;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.WalkPlay
{
    // WALK-PLAY (Lead 12-17): the playground's ground, built by hand like Survival_Playground (no TerrainOne). Lanes side by side
    // along x, each 9 m wide, walked along +z from a firm run-up (z < 0):
    //   flat loose snow 10 / 35 / 70 cm, a wind-packed ridge (crust, fast), a drift (loose, up to 90 cm, slow),
    //   downhill 15 / 25 / 35 deg (you start on top), ledges 0.6 / 0.9 / 1.2 m (boxes, the host makes them), two x2.5 boulders.
    // Snow: the total depth and the packed (crust) share; loose = total - packed. Only loose snow slows (CRUSTWALK).
    public sealed class WalkPlayCourse
    {
        public enum Kind { Flat, Ridge, Drift, Down, Ledges, Boulders }
        public sealed class Lane { public Kind K; public string Big, Small; public float X, Loose, Deg; }

        public const float Pitch = 12f, Half = 4.5f, Cell = 0.5f, Z0 = -12f, Len = 48f, DownRun = 30f, Base = 0.05f;
        public const float RidgeHigh = 1.4f, RidgeCrust = 0.35f, DriftTop = 0.9f, DriftLow = 0.25f, DownLoose = 0.2f, DownPacked = 0.1f;
        public static readonly float[] Ledges = { 0.6f, 0.9f, 1.2f };
        public static readonly float[] LedgeZ = { 8f, 20f, 32f };
        public const float LedgeDepth = 3f;
        public static readonly float[] BoulderZ = { 10f, 26f };

        public readonly List<Lane> Lanes = new List<Lane>();
        public GroundData Data { get; private set; }

        public WalkPlayCourse()
        {
            void Add(Kind k, string big, string small, float loose = 0f, float deg = 0f) => Lanes.Add(new Lane { K = k, Big = big, Small = small, Loose = loose, Deg = deg, X = Lanes.Count * Pitch });
            Add(Kind.Flat, "10 cm", "loose snow", 0.10f);
            Add(Kind.Flat, "35 cm", "loose snow", 0.35f);
            Add(Kind.Flat, "70 cm", "loose snow", 0.70f);
            Add(Kind.Ridge, "ridge", "wind-packed");
            Add(Kind.Drift, "drift", "to 90 cm");
            Add(Kind.Down, "15°", "downhill", DownLoose, 15f);
            Add(Kind.Down, "25°", "downhill", DownLoose, 25f);
            Add(Kind.Down, "35°", "downhill", DownLoose, 35f);
            Add(Kind.Ledges, "ledges", "0.6  0.9  1.2 m", 0.03f);
            Add(Kind.Boulders, "boulders", "x2.5", 0.2f);
        }

        public static float Top(Lane l) => l.K == Kind.Down ? DownRun * Mathf.Tan(l.Deg * Mathf.Deg2Rad) : 0f;

        // the firm ground, the total snow and its packed part at (dx across the lane, z along it)
        public static void At(Lane l, float dx, float z, out float g, out float snow, out float packed)
        {
            g = 0f; packed = Base; snow = Base + l.Loose;
            if (Mathf.Abs(dx) > Half) { snow = Base; return; } // the gutter between lanes: a firm path
            switch (l.K)
            {
                case Kind.Ridge:
                {
                    float across = Mathf.Clamp01(1f - (dx / Half) * (dx / Half)), along = 1f; // the crest runs the whole lane, the run-up too: you start on it
                    g = RidgeHigh * across * along; packed = Base + RidgeCrust * along; snow = packed + 0.02f; return;
                }
                case Kind.Drift:
                {
                    float t = Mathf.InverseLerp(4f, Len - 8f, z), bump = t <= 0f || t >= 1f ? 0f : Mathf.Sin(t * Mathf.PI);
                    float edge = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(Half, Half - 1.5f, Mathf.Abs(dx)));
                    float loose = z < 0f ? 0f : Mathf.Lerp(DriftLow, DriftTop, bump) * Mathf.Max(edge, 0.4f);
                    packed = 0f; snow = loose; break;
                }
                case Kind.Down:
                {
                    float H = Top(l), tn = Mathf.Tan(l.Deg * Mathf.Deg2Rad);
                    g = z < 0f ? H : z < DownRun ? H - z * tn : 0f;
                    packed = DownPacked; snow = DownPacked + DownLoose; break;
                }
            }
            if (z < 0f && l.K != Kind.Down) { snow = Base; packed = Base; } // the run-up is firm
        }

        public GroundData Build()
        {
            var origin = new Vector2(-Pitch * 0.5f, Z0);
            int nx = Mathf.CeilToInt(Lanes.Count * Pitch / Cell) + 1, nz = Mathf.CeilToInt((Len + 8f - Z0) / Cell) + 1;
            var d = new GroundData(origin, nx, nz, Cell);
            for (int j = 0; j < nz; j++)
            {
                float z = origin.y + j * Cell;
                for (int i = 0; i < nx; i++)
                {
                    float x = origin.x + i * Cell; int k = Mathf.Clamp(Mathf.RoundToInt(x / Pitch), 0, Lanes.Count - 1);
                    At(Lanes[k], x - k * Pitch, z, out float g, out float snow, out float packed);
                    d.SetGenerated(i, j, g, snow, GroundKind.FrozenSoil);
                    if (packed > 0f) d.SetGeneratedPacked(i, j, Mathf.Min(packed, snow));
                }
            }
            Data = d; return d;
        }

        public Vector3 Start(int lane) { var l = Lanes[Mathf.Clamp(lane, 0, Lanes.Count - 1)]; return new Vector3(l.X, Data.SurfaceHeight(l.X, -6f), -6f); }
        public int LaneOf(float x) => Mathf.Clamp(Mathf.RoundToInt(x / Pitch), 0, Lanes.Count - 1);
    }
}
