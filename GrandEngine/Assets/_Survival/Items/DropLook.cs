using UnityEngine;

namespace GE.Survival.Items
{
    // SMALL-DROPS-LOOK-1 (the director, 29 Dec): "I think we need to make it fatter (opposite of thin)". How much thicker the small
    // things that lie about are drawn and grabbed: sticks, kindling, hand stones. Only the shape: length, kg, burning and stacks stay.
    // 1 everywhere is the look he has played. The numbers are the rows drops.stick, drops.kindling and drops.stone; the loop's haul rules set them.
    public static class DropLook
    {
        public static float Stick = 1f;
        public static float Kindling = 1f;
        public static float Stone = 1f;
        /// <summary>How tall a hand stone is for its width once it is fat (today 0.61: flat)</summary>
        public const float StoneRound = 0.78f;
        public static bool On => Stick != 1f || Kindling != 1f || Stone != 1f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => Set(1f, 1f, 1f);
        public static void Set(float stick, float kindling, float stone)
        {
            Stick = stick;
            Kindling = kindling;
            Stone = stone;
        }

        /// <summary>The scale of a thing that lies on the land, over its row's size</summary>
        public static Vector3 Of(ItemRule row)
        {
            if (row.shape == GreyShape.TwigBundle) return new Vector3(1f, Kindling, Kindling);
            if (row.shape != GreyShape.Pebble || Stone == 1f) return Vector3.one;
            float tall = Mathf.Max(1f, StoneRound * row.size.x / Mathf.Max(0.01f, row.size.y));
            return new Vector3(Stone, Stone * tall, Stone);
        }
    }
}
