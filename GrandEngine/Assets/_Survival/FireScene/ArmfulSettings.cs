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
        [Tooltip("ONE-WEIGHT-1 ruling 1 (home 12-29): with haul.one_weight on, a piece this heavy or more is carried alone (row haul.alone_kg_real), kg")] public float pieceMaxKgReal = 3f;
        /// <summary>The carried-alone limit of the moment: pieceMaxKgReal with haul.one_weight on, else pieceMaxKg</summary>
        public float AloneKg => OneWeight ? pieceMaxKgReal : pieceMaxKg;
        [Tooltip("HANDS-2: a piece longer than this is dragged by one end, never carried (or heavier than the rig's handsMaxKg), m")] public float dragFromLenM = 2.5f;
        [Tooltip("Q held this long drops the whole armful (or feeds it to the fire the crosshair is on), s")] public float allHoldS = 0.5f;
        [Tooltip("Hold Q with the crosshair this near a fire's middle: the armful is laid on that fire, m")] public float feedReachM = 1.6f;
        [Tooltip("Laid on a fire, the pieces cross in layers this far apart side by side, so air gets through, m")] public float feedGapM = 0.05f;

        static ArmfulSettings live;
        public static ArmfulSettings Live { get { if (!live) { live = Resources.Load<ArmfulSettings>("Armful"); if (!live) live = CreateInstance<ArmfulSettings>(); } return live; } }

        // ONE-WEIGHT-1 (home 12-29, switch haul.one_weight): off, a piece weighs what the fire counts (wood + its water, as before). On, for
        // the arms, the drag and the sledge it weighs what is drawn: the fire's wood and water times (drawn thickness / the fire's thickness)
        // squared, with the same density. One function for every piece, a standard stick or an odd one (a cut log, a burnt end: what is left
        // of it counts). Stone pieces are drawn as the fire counts them, so they stay.
        // FIRE-WEIGHT-1 (the director 30 Dec, "Fire uses the drawn weight"): on, the fire itself counts each wood piece as drawn
        // (WoodFire.FireKOf), so its wood IS the drawn weight: the fire, the bodies, the arms and the pack read the one number, and DrawnK is 1.
        public static bool OneWeight
        {
            get => WoodFire.OneWeightOn;
            set { WoodFire.OneWeightOn = value; WoodFire.DrawnHook = value ? drawn : null; }
        }
        static readonly System.Func<WoodPiece, float> drawn = p => WoodFireRig.RadiusHook != null ? WoodFireRig.RadiusHook(p) : 1f;
        public static float KgOf(WoodPiece p) => OneWeight ? DrawnKg(p) : FireKg(p);
        /// <summary>What the fire counted before FIRE-WEIGHT-1 (by kind, FireK): the one-hand check's measure, today's numbers. Off it is the
        /// fire's own wood and water (KgOf with the switch off), to the bit</summary>
        public static float FireKg(WoodPiece p)
        {
            float kg = p.Kg + p.S[0].Water * p.S.Length; if (!OneWeight || p.Stone) return kg;
            float k = WoodFire.FireK(p.Kind) / WoodFire.FireKOf(p); return kg * k * k; // on, the fire holds the drawn wood: back to the old count
        }
        /// <summary>What the piece weighs as drawn, kg (wood + water)</summary>
        public static float DrawnKg(WoodPiece p)
        {
            float kg = p.Kg + p.S[0].Water * p.S.Length; if (p.Stone) return kg; // the fire's own wood and water
            float k = DrawnK(p.Kind, p); return kg * k * k;
        }
        /// <summary>How many times thicker a kind is drawn than the fire counts it (the land's wood size x the drops' look / the fire's own)</summary>
        public static float DrawnK(string kind, WoodPiece p = null) => GE.Survival.Core.SizeLook.Wood * (p != null && WoodFireRig.RadiusHook != null ? WoodFireRig.RadiusHook(p) : 1f) / (p != null ? WoodFire.FireKOf(p) : WoodFire.FireK(kind));
        public static System.Func<WoodPiece, int> StoneCost;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStoneCost() { StoneCost = null; }
        // 0 = not an armful piece (alone in empty arms, or dragged)
        public int CostOf(WoodPiece p)
        {
            if (p == null || p.Alone || p.Kind == "trunk") return 0; // WORLD-CW-11: a piece marked Alone is never an armful piece
            if (p.Stone || p.Kind == "plank") return StoneCost != null ? StoneCost(p) : 0; // HAUL-WEIGHT-1: by weight (null: alone in empty arms)
            if (p.Kind == "twig") return twigCost;
            if (p.Kind == "stick") return stickCost;
            return KgOf(p) < AloneKg ? pieceCost : 0;
        }
    }
}
