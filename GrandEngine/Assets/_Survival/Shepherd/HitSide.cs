using UnityEngine;

namespace GE.Survival.Shepherd
{
    // WHAT A ROUND MEETS ON THE SHEPHERD (the director 1 Jan: four plates cover the core; breaking one opens the core on that side only). The scene says which
    // piece the round struck and from where; here the side is found in the BODY's own axes, so the opening turns with the machine.
    public static class HitSide
    {
        public const string Top = "top", Under = "under"; // no plate lies there: closed for ever

        /// <summary>The face of the box round the core by which this line comes in. All in the body's axes: x = the machine's right, y up, z forward. A line that
        /// begins inside, or passes the box by, is judged by the way it comes</summary>
        public static string Of(Vector3 from, Vector3 dir, Vector3 middle, Vector3 half)
        {
            float best = float.NegativeInfinity, far = float.PositiveInfinity; int axis = -1;
            for (int i = 0; i < 3; i++)
            {
                float o = from[i] - middle[i], d = dir[i]; if (Mathf.Abs(d) < 1e-6f) { if (Mathf.Abs(o) > half[i]) axis = -2; continue; }
                float a = (-half[i] * Mathf.Sign(d) - o) / d, b = (half[i] * Mathf.Sign(d) - o) / d; if (a > best) { best = a; if (axis != -2) axis = i; } far = Mathf.Min(far, b);
            }
            if (axis < 0 || best > far || best < 0f) { axis = 0; for (int i = 1; i < 3; i++) if (Mathf.Abs(dir[i]) / half[i] > Mathf.Abs(dir[axis]) / half[axis]) axis = i; }
            return axis == 0 ? (dir.x < 0f ? EnemyPart.Right : EnemyPart.Left) : axis == 1 ? (dir.y < 0f ? Top : Under) : dir.z < 0f ? EnemyPart.Front : EnemyPart.Back;
        }

        /// <summary>struck: the piece the round met. side: where the line comes in. Answers the part that takes it; null = iron, nothing.
        /// The core and the cage behind a whole plate: the plate takes it. Through an open side: what was struck, also the inside of a far plate (that is the body)</summary>
        public static string Part(EnemyLife life, string struck, string side)
        {
            const string core = "shepherd_core", body = "shepherd_body"; var p = life.Kind[struck];
            if (p.Kind == EnemyPart.Solid) return null; if (p.Kind == EnemyPart.Lamp) return life.Lost(struck) ? null : struck; // shot out, its cage is iron like the rest
            if (p.Kind == EnemyPart.Component || p.Kind == EnemyPart.Head) return life.PlateOver(struck) ?? struck;
            bool plate = p.Kind == EnemyPart.Plate; if (plate && (p.Side.Length == 0 || p.Side == side)) return struck;
            if (side == Top || side == Under) return plate ? struck : null;
            return life.Open(core, side) ? (plate ? body : struck) : plate ? struck : life.PlateOver(core, side);
        }
    }
}
