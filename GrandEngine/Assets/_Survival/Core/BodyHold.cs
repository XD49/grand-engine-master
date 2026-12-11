using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Core
{
    // Something outside the walker is holding the body back this frame (a taut trunk, a rope): it marks the body here, and the
    // rules that read "the body is not getting where it wants" (the mantle) know it is held, not blocked by a wall.
    public static class BodyHold
    {
        static readonly Dictionary<Walker, int> marks = new Dictionary<Walker, int>();
        public static void Mark(Walker w) { if (w) marks[w] = Time.frameCount; }
        // held this frame or the last (the holder may step before or after the reader)
        public static bool HeldBack(Walker w) => w && marks.TryGetValue(w, out int f) && Time.frameCount - f <= 1;
    }
}
