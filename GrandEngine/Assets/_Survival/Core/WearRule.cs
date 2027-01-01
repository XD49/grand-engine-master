using System;
using UnityEngine;

namespace GE.Survival.Core
{
    // WORN-BY-HAND-1: the one rule every maker, finder and device asks, whatever assembly it lives in. A made or found thing goes into the
    // pack; it is worn only after his own click there. The pack's side (Loop/Wear/WornLife) fills in the calls.
    public static class WearRule
    {
        /// <summary>gear.worn_by_hand, off: each thing is worn its own old way</summary>
        public static bool ByHand;
        /// <summary>He has one: in the bar, in the pack or worn</summary>
        public static Func<string, bool> Has = _ => false;
        /// <summary>He has one he does not wear</summary>
        public static Func<string, bool> Carries = _ => false;
        /// <summary>One new thing for him, into the pack; false: no room, so it lies before him</summary>
        public static Func<string, bool> Gain = _ => false;

        public const string How = "right click it in the pack to wear it";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            Has = _ => false;
            Carries = _ => false;
            Gain = _ => false;
        }

        /// <summary>A maker gives the thing; what is said about it comes back</summary>
        public static string Made(string id, string name) => $"made the {name}: " + (Gain(id) ? How : "no room in the pack, so it lies before you");
    }
}
