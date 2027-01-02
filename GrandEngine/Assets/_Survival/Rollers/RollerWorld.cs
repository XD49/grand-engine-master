using System;
using GE.Survival.Core;
using GE.Survival.Shepherd;
using UnityEngine;

namespace GE.Survival.Rollers
{
    /// <summary>The one world as the rollers feel it: the room's casts (WorldFeel), and a built piece is eaten by the world's own harm rule.
    /// The wreck's steel is closed ground here: they go round it or in by its openings. Climbing steel is a later step.</summary>
    public sealed class RollerWorld : IRollerWorld
    {
        public readonly WorldFeel Feel; readonly IRollerWorld feel; readonly Func<IBreakCell, int, float, bool> eat;
        public RollerWorld(WorldFeel worldFeel, Func<IBreakCell, int, float, bool> eats) { Feel = worldFeel; feel = worldFeel; eat = eats; }
        public float Ground(Vector3 at, float over) => feel.Ground(at, over);
        public bool Ahead(Vector3 feet, Vector3 dir, float reach, float over, out Barrier b) => feel.Ahead(feet, dir, reach, over, out b);
        public bool Gnaw(int piece, float harm) { var c = Feel.Cell(piece); return c == null || !c.Blocking || eat(c, piece, harm); }
    }
}
