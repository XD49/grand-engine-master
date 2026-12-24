using System.Collections.Generic;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Playground
{
    // PLAY-1: the climbing + locomotion bench, as one ground grid (the same GroundData the game's land is).
    // Lanes side by side along x (pitch 7 m, 4 m wide), each starting from a flat run-up (z < 0) at height 0:
    //   - straight ramps 30 m long (along the ground) at 0..70 deg, in packed snow, knee-deep loose snow and bare rock
    //   - bare ice ramps at 10 and 20, a rubble (scree) slope at 36
    //   - a ledge row: steps of 0.5, 1, 1.5, 2, 3 m (one grid cell wide: as sharp as the game's land can make a step)
    //   - one long slope of 300 m at 30 deg in packed snow (stamina over time)
    // Each ramp ends in a flat top 8 m long, then drops back to the floor.
    public enum Footing { Packed, Deep, Rock, Ice, Scree, Ledge }

    public sealed class PlaygroundCourse
    {
        public struct Lane
        {
            public string Name; public Footing Ground; public float Deg, LengthM, LedgeM, X, SnowM; // SnowM: loose snow of a Deep lane
            public float Run => Ground == Footing.Ledge ? 0f : LengthM * Mathf.Cos(Deg * Mathf.Deg2Rad);   // horizontal, m
            public float Rise => Ground == Footing.Ledge ? LedgeM : LengthM * Mathf.Sin(Deg * Mathf.Deg2Rad);
            public float TopZ => Run;                                                                    // where the top starts
            public float EndZ => Run + TopM;
        }

        public const float Pitch = 7f, HalfWidth = 2f, RunUpM = 15f, TopM = 8f, Cell = 0.5f;
        public const float PackedM = 0.3f, KneeM = 0.45f, FloorSnowM = 0.1f;
        public static readonly float[] DeepM = { 0.2f, 0.45f, 0.8f }; // shin, knee, thigh (loose)
        public const int PerAngle = 5; // packed, deep 20/45/80, rock
        public static readonly float[] Angles = { 0f, 10f, 20f, 30f, 35f, 40f, 45f, 50f, 55f, 60f, 70f };
        public static readonly float[] LongAngles = { 10f, 20f, 30f };
        public static readonly float[] Ledges = { 0.5f, 1f, 1.5f, 2f, 3f };

        public readonly List<Lane> Lanes = new List<Lane>();
        public GroundData Data { get; private set; }

        public PlaygroundCourse()
        {
            void Add(string n, Footing g, float deg, float len = 30f, float ledge = 0f, float snow = 0f) =>
                Lanes.Add(new Lane { Name = n, Ground = g, Deg = deg, LengthM = len, LedgeM = ledge, SnowM = snow, X = Lanes.Count * Pitch });
            foreach (var a in Angles)
            {
                Add($"{a:0} packed", Footing.Packed, a);
                foreach (var dm in DeepM) Add($"{a:0} deep {dm * 100f:0}", Footing.Deep, a, 30f, 0f, dm);
                Add($"{a:0} rock", Footing.Rock, a);
            }
            Add("10 ice", Footing.Ice, 10f); Add("20 ice", Footing.Ice, 20f);
            Add("36 scree", Footing.Scree, 36f);
            foreach (var h in Ledges) Add($"ledge {h:0.0} m", Footing.Ledge, 90f, 0f, h);
            foreach (var a in LongAngles) Add($"{a:0} packed long 300 m", Footing.Packed, a, 300f); // director 12-16: free, part cost, full cost
        }

        public static string GroundName(Lane l) => l.Ground == Footing.Deep ? $"deep snow {l.SnowM * 100f:0} cm loose" : GroundName(l.Ground);
        public static string GroundName(Footing f) => f switch
        {
            Footing.Packed => "packed snow", Footing.Deep => "deep snow", Footing.Rock => "bare rock",
            Footing.Ice => "bare ice", Footing.Scree => "scree (rubble)", _ => "ledge (rock step)",
        };

        // the firm ground of a lane at z (the snow lies on it)
        public static float LaneGround(Lane l, float z)
        {
            if (z < 0f) return 0f;
            if (l.Ground == Footing.Ledge) return z <= l.EndZ ? l.LedgeM : 0f;
            if (z <= l.Run) return z * Mathf.Tan(l.Deg * Mathf.Deg2Rad);
            return z <= l.EndZ ? l.Rise : 0f;
        }

        // ANIM-2: the generated land square laid into the yard's ground (its edge eased down to the floor), and how its area splits by the move rules' angles
        public PlaygroundPatch Patch; public const float PatchEdgeM = 5f;
        public float PatchGround(float x, float z)
        {
            if (!Patch) return 0f; float u = x - PlaygroundYard.PatchX, v = z - PlaygroundYard.PatchZ, s = Patch.Size; if (u < 0f || v < 0f || u > s || v > s) return 0f;
            float e = Mathf.Min(Mathf.Min(u, s - u), Mathf.Min(v, s - v)); return Patch.Sample(u, v) * Mathf.SmoothStep(0f, 1f, e / PatchEdgeM);
        }
        public float PatchSlopeDeg(float x, float z) { float dx = PatchGround(x + Cell, z) - PatchGround(x - Cell, z), dz = PatchGround(x, z + Cell) - PatchGround(x, z - Cell); return Mathf.Atan(Mathf.Sqrt(dx * dx + dz * dz) / (2f * Cell)) * Mathf.Rad2Deg; }
        public void PatchShares(float handsFromDeg, float handsToDeg, out float walk, out float hands, out float refused)
        {
            walk = hands = refused = 0f; if (!Patch) return; int n = 0; float s = Patch.Size;
            for (float v = Cell; v < s; v += Cell) for (float u = Cell; u < s; u += Cell) { float deg = PatchSlopeDeg(PlaygroundYard.PatchX + u, PlaygroundYard.PatchZ + v); n++; if (deg < handsFromDeg) walk++; else if (deg < handsToDeg) hands++; else refused++; }
            if (n > 0) { walk /= n; hands /= n; refused /= n; }
        }

        public GroundData Build()
        {
            float maxEnd = 0f; foreach (var l in Lanes) maxEnd = Mathf.Max(maxEnd, l.EndZ);
            var origin = new Vector2(-Pitch, PlaygroundYard.ZMin);
            int nx = Mathf.CeilToInt((Lanes.Count * Pitch + Pitch) / Cell) + 1, nz = Mathf.CeilToInt((maxEnd + 6f - origin.y) / Cell) + 1;
            var d = new GroundData(origin, nx, nz, Cell);
            for (int j = 0; j < nz; j++)
            {
                float z = origin.y + j * Cell;
                for (int i = 0; i < nx; i++)
                {
                    float x = origin.x + i * Cell; int k = Mathf.RoundToInt(x / Pitch);
                    bool inLane = k >= 0 && k < Lanes.Count && Mathf.Abs(x - k * Pitch) <= HalfWidth + 0.01f;
                    if (z < -RunUpM - 8f)
                    {   // the climb yard: bare frozen floor (the blocks' heights are exact over it); the generated land carries rock on its steep parts and snow on its gentle ones
                        float pg = PatchGround(x, z); if (pg <= 0.001f || !Patch) { d.SetGenerated(i, j, 0f, 0f, GroundKind.FrozenSoil); continue; }
                        float deg = PatchSlopeDeg(x, z);
                        if (deg > 35f) d.SetGenerated(i, j, pg, 0f, GroundKind.Rock);
                        else if (deg > 20f) { d.SetGenerated(i, j, pg, 0.1f, GroundKind.FrozenSoil); d.SetGeneratedPacked(i, j, 0.1f); }
                        else { d.SetGenerated(i, j, pg, 0.35f, GroundKind.FrozenSoil); d.SetGeneratedPacked(i, j, 0.1f); } // 10 cm packed under 25 cm loose: a snow top on the banks
                        continue;
                    }
                    // CLIFF-PG-1: the cliff wall's own flat snow and the hill behind it
                    if (PlaygroundCliff.GroundAt(x, z, out float cliff))
                    {
                        d.SetGenerated(i, j, cliff, PlaygroundCliff.SnowM, GroundKind.FrozenSoil);
                        d.SetGeneratedPacked(i, j, PlaygroundCliff.SnowM);
                        continue;
                    }
                    if (!inLane) { d.SetGenerated(i, j, 0f, FloorSnowM, GroundKind.FrozenSoil); d.SetGeneratedPacked(i, j, FloorSnowM); continue; }
                    var l = Lanes[k]; float g = LaneGround(l, z);
                    switch (l.Ground)
                    {
                        case Footing.Packed: d.SetGenerated(i, j, g, PackedM, GroundKind.FrozenSoil); d.SetGeneratedPacked(i, j, PackedM); break;
                        case Footing.Deep: d.SetGenerated(i, j, g, l.SnowM, GroundKind.FrozenSoil); break;
                        case Footing.Rock: d.SetGenerated(i, j, g, 0f, GroundKind.Rock); break;
                        case Footing.Ice: d.SetGenerated(i, j, g, 0f, GroundKind.Ice); break;
                        case Footing.Scree: d.SetGenerated(i, j, g, 0f, GroundKind.Rubble); break;
                        default: d.SetGenerated(i, j, g, 0f, GroundKind.Rock); break;
                    }
                }
            }
            Data = d; return d;
        }

        public Vector3 At(Lane l, float z) => new Vector3(l.X, Data.SurfaceHeight(l.X, z), z);
    }
}
