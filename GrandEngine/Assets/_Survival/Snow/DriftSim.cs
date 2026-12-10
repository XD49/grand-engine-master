using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Snow
{
    // The live drift (pure data; the tests drive it by hand). The rules themselves are in Core (DriftGrid, see Core/DriftRules.cs)
    // so that the generator's born-drifted snow (Core/BornDrift.cs) runs the same maths; this class keeps the Snow-side names and
    // settings. The arrays are the grid's own, so writing d.Snow[k] writes the grid.
    public sealed class DriftSim
    {
        public readonly DriftGrid Grid;
        public readonly int Nx, Nz; public readonly float Cell;
        public readonly float[] Ground, Snow, Shelter, Carry, Flow;
        public readonly bool[] Blocked;      // the wall stands here: no snow, no flow
        public readonly float[] ObstacleTop; // the wall's top (used for shelter), NaN elsewhere
        public readonly float[] GroundSlope; // tan of the ground's slope
        public float LostOffEdge { get => Grid.LostOffEdge; set => Grid.LostOffEdge = value; } // snow blown off the grid, for the checks

        public DriftSim(int nx, int nz, float cell)
        {
            Grid = new DriftGrid(nx, nz, cell);
            Nx = nx; Nz = nz; Cell = cell;
            Ground = Grid.Ground; Snow = Grid.Snow; Shelter = Grid.Shelter; Carry = Grid.Carry; Flow = Grid.Flow;
            Blocked = Grid.Blocked; ObstacleTop = Grid.ObstacleTop; GroundSlope = Grid.GroundSlope;
        }

        public int Index(int i, int j) => j * Nx + i;
        public float Top(int k) => Grid.Top(k);
        public double TotalSnow() => Grid.TotalSnow();

        // call once the ground is filled in
        public void FinishGround() => Grid.FinishGround();

        // dt: game seconds. windToward: unit xz direction the wind blows to. windMs: open-ground wind. fallMs: new snow, m per s.
        public void Step(DriftSettings s, float dt, Vector2 windToward, float windMs, float fallMs) => Grid.Step(Params(s), dt, windToward, windMs, fallMs);

        public static DriftParams Params(DriftSettings s) => new DriftParams
        {
            thresholdMs = s.thresholdMs, carryPerMs3 = s.carryPerMs3, shelterReach = s.shelterReach, shelterFullDeg = s.shelterFullDeg,
            windwardBoost = s.windwardBoost, reposeDeg = s.reposeDeg, fallHoldDeg = s.fallHoldDeg, wallStayShare = s.wallStayShare
        };
    }
}
