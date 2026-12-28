using GE.Survival.Fire;
using UnityEngine;

namespace GE.Survival.FireScene
{
    // HANDS-1 ARMFUL (director 12-13: "need inventory so we can carry many at the same time for kindling and stick"; the Lead's
    // first try): no slots, no screen. The arms hold a load budget; each light piece costs by its kind. A piece that costs 0 goes
    // one at a time, in empty arms (a log or round of pieceMaxKg or more); a trunk is dragged. Resources/Armful.asset.
    [CreateAssetMenu(menuName = "GE/Survival/Armful settings")]
    public sealed class ArmfulSettings : ScriptableObject
    {
        [Tooltip("What the arms hold, in cost points (twig 1, stick 3, a light piece 6: 20 twigs, 10 sticks or 5 split pieces)")] public int budget = 30;
        [Tooltip("Cost of a twig")] public int twigCost = 1;
        [Tooltip("Cost of a stick")] public int stickCost = 3;
        [Tooltip("Cost of any other piece under pieceMaxKg (a branch, a split log, a small round, a thin pole length)")] public int pieceCost = 6;
        [Tooltip("A piece this heavy or more (wood + its water) is carried alone, in empty arms, kg")] public float pieceMaxKg = 2f;
        [Tooltip("HANDS-2: a piece longer than this is dragged by one end, never carried (or heavier than the rig's handsMaxKg), m")] public float dragFromLenM = 2.5f;
        [Tooltip("Q held this long drops the whole armful (or feeds it to the fire the crosshair is on), s")] public float allHoldS = 0.5f;
        [Tooltip("Hold Q with the crosshair this near a fire's middle: the armful is laid on that fire, m")] public float feedReachM = 1.6f;
        [Tooltip("Laid on a fire, the pieces cross in layers this far apart side by side, so air gets through, m")] public float feedGapM = 0.05f;

        static ArmfulSettings live;
        public static ArmfulSettings Live { get { if (!live) { live = Resources.Load<ArmfulSettings>("Armful"); if (!live) live = CreateInstance<ArmfulSettings>(); } return live; } }

        public static float KgOf(WoodPiece p) => p.Kg + p.S[0].Water * p.S.Length;
        public static System.Func<WoodPiece, int> StoneCost;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStoneCost() { StoneCost = null; }
        // 0 = not an armful piece (alone in empty arms, or dragged)
        public int CostOf(WoodPiece p)
        {
            if (p == null || p.Alone || p.Kind == "trunk") return 0; // WORLD-CW-11: a piece marked Alone is never an armful piece
            if (p.Stone || p.Kind == "plank") return StoneCost != null ? StoneCost(p) : 0; // HAUL-WEIGHT-1: by weight (null: alone in empty arms)
            if (p.Kind == "twig") return twigCost;
            if (p.Kind == "stick") return stickCost;
            return KgOf(p) < pieceMaxKg ? pieceCost : 0;
        }
    }
}
