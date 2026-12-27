using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Core
{
    // CORE-F-1c (Lead 12-27): the one rule of the F key, where every part of the game can reach it.
    //  - whoever does something on a press or a hold of F calls Acted(): that hold is used and never goes on to the core
    //  - whoever has a thing to take or use puts a test into CrossHas: under the crosshair and in reach, it wins over the core
    //  - whoever answers F asks CoreOwns first: true = this F is the core's
    public static class FKey
    {
        public static System.Func<bool> CoreClaim; public static bool CoreOwns => NoHands || (CoreClaim != null && CoreClaim());
        /// <summary>WATER-1 step B: he swims, his hands are at the stroke: nobody answers F, pressed or held (the walker sets it; the core and the wood ask Walker.Swimming themselves)</summary>
        public static bool NoHands;
        // CORE-WORDS-1 (Lead 12-27): while F is the core's, the line over the bar says what the hold does to the core, never what F would do to
        // another thing. The sleeper writes it here; whoever says "F: ..." or "hold F ..." over the bar shows this one while CoreOwns
        public static string CoreWord { get => NoHands ? "" : coreWord; set => coreWord = value; } static string coreWord = ""; // swimming: F is nobody's, no words
        // is it in his reach and usable now, with the aim line passing this near it (pad, m)?
        public static readonly List<System.Func<Ray, float, bool>> CrossHas = new List<System.Func<Ray, float, bool>>();
        public static int ActedFrame = -9; // the last frame a press or hold of F did something
        public static void Acted() => ActedFrame = Time.frameCount;
        public static bool Passes(Ray ray, Vector3 at, float within) { float t = Vector3.Dot(at - ray.origin, ray.direction); return t > 0f && Vector3.Distance(ray.GetPoint(t), at) <= within; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() { CoreClaim = null; NoHands = false; CoreWord = ""; ActedFrame = -9; CrossHas.Clear(); }
    }
}
