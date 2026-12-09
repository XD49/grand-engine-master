using System;
using UnityEngine;

namespace GrandEngine
{
    // TERR-1 (Coder 3): the ONE place that answers "how high is the ground at x, z".
    // The flat game: no source, or the knob ring1_ground_on at 0, and Y is 0 exactly, so nothing in ring 1 moves by one number.
    // A world with hills (the explore terrain) calls Use(height) at start and Clear() when it goes away.
    public static class Ground
    {
        static Func<float, float, float> src; static int knobVer = -1; static bool knobOn;
        static bool KnobOn { get { if (knobVer != Knobs.Version) { knobVer = Knobs.Version; knobOn = Knobs.Get("ring1_ground_on", 0f) > 0.5f; } return knobOn; } }

        public static bool On => src != null && KnobOn;           // false = the flat game
        public static void Use(Func<float, float, float> height) => src = height;
        public static void Clear() { src = null; SpeedSrc = null; }
        // how fast you walk here in this direction, 1 = full (the terrain's uphill rule); always 1 on the flat game
        public static Func<Vector3, Vector3, float> SpeedSrc;
        public static float Speed(Vector3 p, Vector3 dir) => On && SpeedSrc != null ? SpeedSrc(p, dir) : 1f;

        public static float Y(float x, float z) => src != null && KnobOn ? src(x, z) : 0f;
        public static float Y(Vector3 p) => Y(p.x, p.z);
        public static float Y(Vector2Int tile) => Y(tile.x, tile.y);

        // p with its height measured from the ground under it (the flat game wrote heights from 0: Lift keeps them as they are)
        public static Vector3 Lift(Vector3 p) { if (On) p.y += src(p.x, p.z); return p; }
        // p put on the ground, plus up metres
        public static Vector3 Snap(Vector3 p, float up = 0f) { p.y = Y(p.x, p.z) + up; return p; }

        // the ground's normal from the heights 0.5 m to each side (straight up on the flat game)
        public static Vector3 Normal(float x, float z)
        {
            if (!On) return Vector3.up;
            const float d = 0.5f;
            return new Vector3(src(x - d, z) - src(x + d, z), 2f * d, src(x, z - d) - src(x, z + d)).normalized;
        }
        // the slope in degrees (0 on the flat game)
        public static float SlopeDeg(float x, float z) => On ? Vector3.Angle(Vector3.up, Normal(x, z)) : 0f;
    }
}
