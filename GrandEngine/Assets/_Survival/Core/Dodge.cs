using System;
using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Core
{
    // THE ROLL'S SAFE WINDOW (the director 2 Jan 2027: "Roll usually give invincibility frames. Where if we did it perfectly enough. It dodge even tho the
    // attack goes right through us."). From safe_from_s after he presses his leap or roll (0 since 3 Jan: from its very start), for safe_s seconds, no ATTACK hurts or pushes him, whatever goes through
    // his body. Timing is the test, not how low he lies. A rule of the player's roll: every enemy asks it, at the moment its attack first meets him:
    //     if (!Dodge.Lands(player, at, "bite")) return;
    // Cold, fire and falls do not ask. One window for each player; it reads no key: whoever moves the body says Rolled.
    public static class Dodge
    {
        public sealed class Numbers { public static readonly Numbers Now = new Numbers(); public float safeFromS = 0f, safeS = 0.2f; }
        /// <summary>What Since says of one who has not rolled, s</summary>
        public const float Never = 9999f;
        static readonly Dictionary<int, float> pressed = new Dictionary<int, float>();
        /// <summary>An attack met a player in his window: who, where, by what. The signs hang on this</summary>
        public static event Action<int, Vector3, string> Dodged; public static int Count { get; private set; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() { pressed.Clear(); Dodged = null; Count = 0; }

        /// <summary>His roll began at this time of the world's clock, s</summary>
        public static void Rolled(int player, float now) => pressed[player] = now;
        /// <summary>s since his roll began</summary>
        public static float Since(int player, float now) => pressed.TryGetValue(player, out float t) ? now - t : Never;
        /// <summary>Does the window cover this moment, so many seconds after the press? (pure)</summary>
        public static bool Covers(float sinceS, Numbers n = null) { n ??= Numbers.Now; return n.safeS > 0f && sinceS >= n.safeFromS - 1e-4f && sinceS < n.safeFromS + n.safeS - 1e-4f; }
        /// <summary>For an enemy: an attack meets him now. True: it lands. False: he dodged it, and the sign is given</summary>
        public static bool Lands(int player, Vector3 at, string by) { if (!Covers(Since(player, Time.time))) return true; Tell(player, at, by); return false; }
        /// <summary>He dodged it (for rules that asked Covers themselves)</summary>
        public static void Tell(int player, Vector3 at, string by) { Count++; Dodged?.Invoke(player, at, by); }
    }
}
