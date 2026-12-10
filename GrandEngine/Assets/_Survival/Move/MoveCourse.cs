using System.Collections.Generic;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Move
{
    // The S0-MOVE test course, stamped into the valley's base layer (the valley stays the S0-CORE valley around it):
    //   - 6 graded lanes of 100 m on the floor (z 57.5..157.5): firm, bare rock, ankle 15 cm, knee 45 cm, thigh 75 cm, bare ice
    //   - 5 ramps after them (z 163..193): 10, 20, 30, 40 deg with 10 cm snow, and a 10 deg bare-ice ramp; up 12 m, 3 m top, down 12 m
    //   - a deep patch across the floor (z 22..47, 75 cm) the three movers cross, with the gentle side next to it scoured to 5 cm
    //   - two routes over it: A straight through the patch, B round over the scoured gentle side
    // Lanes follow the floor's meander (x = centre(z) + u).
    public sealed class MoveCourse
    {
        public struct Lane { public string Name; public float U, Depth; public GroundKind Kind; }
        public struct Ramp { public float U, Deg; public bool Ice; }

        public const float LaneZ0 = 57.5f, LaneZ1 = 157.5f, LaneHalf = 1.5f, Shoulder = 1f;
        public const float RampZ0 = 165f, RampUp = 12f, RampTop = 3f, RampSnow = 0.1f;
        public const float PatchZ0 = 22f, PatchZ1 = 47f, PatchDepth = 0.75f, ScourDepth = 0.05f, EdgeRamp = 3f;
        public static readonly Lane[] Lanes =
        {
            new Lane { Name = "firm", U = -12.5f, Depth = 0f, Kind = GroundKind.FrozenSoil },
            new Lane { Name = "rock", U = -7.5f, Depth = 0f, Kind = GroundKind.Rock },
            new Lane { Name = "ankle 15 cm", U = -2.5f, Depth = 0.15f, Kind = GroundKind.FrozenSoil },
            new Lane { Name = "knee 45 cm", U = 2.5f, Depth = 0.45f, Kind = GroundKind.FrozenSoil },
            new Lane { Name = "thigh 75 cm", U = 7.5f, Depth = 0.75f, Kind = GroundKind.FrozenSoil },
            new Lane { Name = "ice", U = 12.5f, Depth = 0f, Kind = GroundKind.Ice },
        };
        public static readonly Ramp[] Ramps =
        {
            new Ramp { U = -12.5f, Deg = 10f }, new Ramp { U = -7.5f, Deg = 20f }, new Ramp { U = -2.5f, Deg = 30f },
            new Ramp { U = 2.5f, Deg = 40f }, new Ramp { U = 7.5f, Deg = 10f, Ice = true },
        };
        // the movers' lines across the patch (u), and the player's own crossing line
        public const float TallU = -12f, BoxU = -6f, PlayerPatchU = 6f, RouteU = 0f;

        public readonly ValleyGen Gen; public readonly GroundData Data;
        public MoveCourse(ValleyGen gen, GroundData data) { Gen = gen; Data = data; }

        public float X(float u, float z) => Gen.Centre(z) + u;
        public Vector3 At(float u, float z) => new Vector3(X(u, z), Data.SurfaceHeight(X(u, z), z), z);
        public float RampHeight(float deg) => RampUp * Mathf.Tan(deg * Mathf.Deg2Rad);
        public float RampEndZ => RampZ0 + 2f * RampUp + RampTop;

        // the floor's own height at z: the mean of the non-rock floor points (outcrops left out)
        public float FloorRef(float z)
        {
            Data.Nearest(Gen.Centre(z), z, out _, out int j); double s = 0; int c = 0;
            float half = Gen.FloorHalf(z) - 4f;
            for (int i = 0; i < Data.Nx; i++)
            {
                float x = Data.Origin.x + i * Data.Cell; if (Mathf.Abs(x - Gen.Centre(z)) > half) continue;
                if (Data.KindAt(i, j) == GroundKind.Rock) continue;
                s += Data.BaseGroundAt(i, j); c++;
            }
            return c > 0 ? (float)(s / c) : 0f;
        }

        // route A: straight through the deep patch; route B: round over the scoured gentle side
        public Vector3[] RouteA()
        {
            var l = new List<Vector3>(); for (float z = 12f; z <= 57.01f; z += 3f) l.Add(At(RouteU, z)); return l.ToArray();
        }
        public Vector3[] RouteB()
        {
            var pts = new List<Vector2> { new Vector2(X(RouteU, 12f), 12f) };
            for (float z = 16f; z <= 53.01f; z += 3f) pts.Add(Gen.AtGentle(ScourLine(z), z));
            pts.Add(new Vector2(X(RouteU, 57f), 57f));
            var l = new List<Vector3>(); foreach (var p in pts) l.Add(new Vector3(p.x, Data.SurfaceHeight(p.x, p.y), p.y)); return l.ToArray();
        }
        // how far up the gentle side route B runs: out to 4 m past the floor edge at the ends, 8 m beside the patch
        public static float ScourLine(float z) => Mathf.Lerp(4f, 8f, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(14f, 24f, z)) * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(55f, 45f, z)));

        // stamp it all into the base layer; returns a hash of what was written (Play twice must give the same)
        public uint Stamp()
        {
            float r0 = FloorRef(LaneZ0 - 3f), r1 = FloorRef(LaneZ1 + 3f), rr = FloorRef(RampZ0 - 2f), p0 = FloorRef(PatchZ0 - 3f), p1 = FloorRef(PatchZ1 + 3f);
            uint h = 2166136261u;
            for (int j = 0; j < Data.Nz; j++)
            {
                float z = Data.Origin.y + j * Data.Cell;
                for (int i = 0; i < Data.Nx; i++)
                {
                    float x = Data.Origin.x + i * Data.Cell, u = x - Gen.Centre(z);
                    float g = Data.BaseGroundAt(i, j), sn = Data.BaseSnowAt(i, j); var k = Data.KindAt(i, j); bool hit = false;

                    // lanes (with graded shoulders)
                    if (z >= LaneZ0 - 3f && z <= LaneZ1 + 3f)
                        foreach (var L in Lanes)
                        {
                            float d = Mathf.Abs(u - L.U); if (d > LaneHalf + Shoulder) continue;
                            g = Mathf.Lerp(r0, r1, Mathf.InverseLerp(LaneZ0 - 3f, LaneZ1 + 3f, z)); hit = true;
                            if (d <= LaneHalf) { sn = L.Depth; k = L.Kind; } else if (k == GroundKind.Rock || k == GroundKind.Ice) k = GroundKind.FrozenSoil;
                        }
                    // ramps
                    if (z >= RampZ0 - 2f && z <= RampEndZ + 2f)
                        foreach (var R in Ramps)
                        {
                            float d = Mathf.Abs(u - R.U); if (d > LaneHalf + Shoulder) continue;
                            float t = z - RampZ0, rise = RampHeight(R.Deg);
                            float y = t <= 0f ? 0f : t <= RampUp ? t / RampUp * rise : t <= RampUp + RampTop ? rise : t <= 2f * RampUp + RampTop ? rise * (1f - (t - RampUp - RampTop) / RampUp) : 0f;
                            g = rr + y; hit = true;
                            if (d <= LaneHalf) { sn = R.Ice ? 0f : RampSnow; k = R.Ice ? GroundKind.Ice : GroundKind.FrozenSoil; } else { sn = RampSnow; k = GroundKind.FrozenSoil; }
                        }
                    // the deep patch across the floor, the scoured gentle side beside it
                    if (z >= PatchZ0 - 3f && z <= PatchZ1 + 3f && Mathf.Abs(u) <= Gen.FloorHalf(z) + 1f)
                    {
                        g = Mathf.Lerp(p0, p1, Mathf.InverseLerp(PatchZ0 - 3f, PatchZ1 + 3f, z)); hit = true;
                        if (k == GroundKind.Rock) k = GroundKind.FrozenSoil;
                        // a drift: full depth over the patch, its edges ramped over EdgeRamp m (you wade in; a wall of snow would stop the capsule)
                        sn = Mathf.Max(sn, PatchDepth * Mathf.SmoothStep(0f, 1f, Mathf.Min(Mathf.InverseLerp(PatchZ0 - EdgeRamp, PatchZ0, z), Mathf.InverseLerp(PatchZ1 + EdgeRamp, PatchZ1, z))));
                    }
                    if (z >= 8f && z <= 62f)
                    {
                        Gen.Sides(x, z, out float dg, out _);
                        if (dg >= -1f && dg <= 20f) { sn = Mathf.Min(sn, ScourDepth); hit = true; }
                    }
                    if (!hit) continue;
                    Data.SetGenerated(i, j, g, sn, k, 0f);
                    unchecked { h = (h ^ (uint)Mathf.RoundToInt(g * 1000f)) * 16777619u; h = (h ^ (uint)Mathf.RoundToInt(sn * 1000f)) * 16777619u; h = (h ^ (uint)k) * 16777619u; }
                }
            }
            return h;
        }
    }
}
