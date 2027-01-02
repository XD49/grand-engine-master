using UnityEngine;

namespace GE.Survival.Fire
{
    // WOOD-SPLIT-1 (the director 2 Jan: "every stick have the same weight and length... so it is a common item"), on with wood.split_lengthwise:
    // the one standard stick, the row "stick" of WoodFire.Kinds (2 cm x 0.7 m; drawn as thick as before). All that makes sticks asks here.
    // What the fire makes of it (how thick it counts one, a torch's time) is not decided here.
    public static class OneStick
    {
        public static bool On;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Fresh() => On = false;

        static (float cm, float len) Row { get { foreach (var k in WoodFire.Kinds) if (k.kind == "stick") return (k.cm, k.len); return (2f, 0.7f); } }
        public static float Cm => Row.cm;
        public static float LenM => Row.len;
        /// <summary>the standard's size with the rule on, else the size that place always used</summary>
        public static float CmOr(float old) => On ? Cm : old;
        public static float LenOr(float old) => On ? LenM : old;

        /// <summary>what one dry stick weighs, kg: as the fire, the arms and the ground weigh it (WoodFire.MakeOf)</summary>
        public static float Kg
        {
            get
            {
                float r = Cm / 200f * WoodFire.FireKOf(new WoodPiece { Kind = "stick", Cm = Cm, Len = LenM });
                return Mathf.PI * r * r * LenM * Materials.KgM3("wood", 500f);
            }
        }
        public static bool IsOdd(WoodPiece p) => p != null && p.Kind == "stick" && (Mathf.Abs(p.Cm - Cm) > 0.01f || Mathf.Abs(p.Len - LenM) > 0.005f);
        /// <summary>never lit, nothing burned off it: a stub of a burnt stick stays what it is</summary>
        public static bool Whole(WoodPiece p)
        {
            foreach (var s in p.S) if (s.S != SegState.Cold || s.Charred || s.Kg < s.Kg0 - 1e-6f) return false;
            return true;
        }
        /// <summary>the piece as the standard stick (a new one, as wet, not yet in the world), or the piece itself: the rule off, no stick, standard already, or burnt</summary>
        public static WoodPiece Of(WoodFire w, WoodPiece p)
        {
            if (!On || w == null || !IsOdd(p) || !Whole(p)) return p;
            var half = (p.B - p.A).normalized * (LenM * 0.5f);
            return w.MakeOf("stick", Cm, LenM, p.Wet, p.Mid - half, p.Mid + half);
        }
    }
}
