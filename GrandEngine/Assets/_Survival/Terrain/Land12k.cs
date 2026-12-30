using GE.Survival.World;
using UnityEngine;

namespace GE.Survival.Terrain
{
    // LAND-12K-1 (the director 12-29): the whole game's land, 12 km across: the Level Designer's round land with the one massif
    // (reports/level/ld-handover-1, his 13 steps). Everything from the seed alone. Used only with ValleyShape.land12k on.
    public static class Land12k
    {
        public const float WorldM = 12000f;
        /// <summary>He is stopped this far from the land's own middle, m: the whole square but its last 100 m</summary>
        public const float EdgeM = 5900f;
        const float MassifOutM = 1700f; // the massif stands this far from the middle

        /// <summary>The river net's settings for a seed. The massif's side of the land is the seed's, so these cannot be one fixed text</summary>
        public static ValleyNetSettings Net(int seed)
        {
            double a = Noise.Hash01(seed, 5, 7, 3) * System.Math.PI * 2; float r = MassifOutM / WorldM;
            var s = new ValleyNetSettings
            {
                worldM = WorldM, cells = 1224, pad = 42, mend = true, roundR = 5200f, deepenK = 0.5f, form = 1, formScale = 1.5f, formOpen = 2, crownForm = 1,
                startGiantMinM = 2500f, startGiantMaxM = 3500f, startRefuse = true, maxTries = 5, startFrontTan = 0.2f, startSeesM = 300f, startSeesPocket = 0.15f, startLevelM = 17f, startWetShare = 0f, startRiverM = 85f, startBankM = 1.5f,
            };
            s.giants.Clear(); s.giants.Add(new ValleyNetSettings.Giant { x = (float)(0.5 + r * System.Math.Cos(a)), z = (float)(0.5 + r * System.Math.Sin(a)), heightM = 750f, radiusM = 1410f });
            return s;
        }

        /// <summary>The start place for a seed, world metres: home, the net's own level start circle</summary>
        public static Vector2 StartM(int seed) => Vector2.zero;
    }
}
