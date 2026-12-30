using System;
using UnityEngine;

namespace GE.Survival.Fire
{
    // TORCH-1: the three places the torch rule (Loop/LoopTorch.cs) hands over to the fire. Empty hooks: the fire is as it was.
    public static class TorchHook
    {
        public delegate void FootCall(WoodPiece p, int part, ref Vector3 at, ref float len);
        public delegate void LookCall(WoodPiece p, int part, ref Vector3 at, ref Vector3 scale, ref Color col, ref Color glow);

        // true: the torch rule has burnt this piece for this step, the usual burning leaves it alone
        public static Func<WoodFire, WoodPiece, float, float, bool> Step;
        // where a burning part's flame stands and how long it is
        public static FootCall Foot;
        // a part as it is drawn
        public static LookCall Look;

        public static bool Burns(WoodFire w, WoodPiece p, float dt, float windMs)
        {
            return Step != null && Step(w, p, dt, windMs);
        }

        public static void Flame(WoodPiece p, int part, ref Vector3 at, ref float len)
        {
            Foot?.Invoke(p, part, ref at, ref len);
        }

        public static void Draw(WoodPiece p, int part, ref Vector3 at, ref Vector3 scale, ref Color col, ref Color glow)
        {
            Look?.Invoke(p, part, ref at, ref scale, ref col, ref glow);
        }
    }
}
