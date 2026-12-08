using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine.Feel
{
    // FEEL-1: the plain logic of the feel pass (no Unity objects, so it is tested). The feel layer changes no game rule: it only
    // WATCHES values the game already has (a raider's health, the player's health and warmth, a building's health) and reports what
    // moved. That is how it hooks in without a line in the ring 1 files.
    public static class FeelCore
    {
        static float K(string k, float d) => Knobs.Get("feel_" + k, d);
        public static bool On(string effect) => K("on", 1f) > 0.5f && K(effect, 1f) > 0.5f;

        // the game's own hit / hurt / raid-warning sound stays quiet while the feel layer plays its own for that effect (feel_mute_old)
        public static bool MuteOld(string effect) => Ring1.On && On(effect) && K("mute_old", 1f) > 0.5f;

        // watches a set of health values: what dropped since the last look, and what went away while hurt (a kill)
        public class Watch<T>
        {
            readonly Dictionary<T, float> last = new Dictionary<T, float>(); readonly List<T> gone = new List<T>();
            public readonly List<(T who, float drop)> Hits = new List<(T, float)>(); public readonly List<T> Kills = new List<T>();
            readonly HashSet<T> seen = new HashSet<T>();
            public void Begin() { Hits.Clear(); Kills.Clear(); seen.Clear(); }
            public void See(T who, float hp, bool dead)
            {
                seen.Add(who);
                if (last.TryGetValue(who, out float was)) { if (hp < was - 1e-4f) { Hits.Add((who, was - hp)); if (dead || hp <= 0f) Kills.Add(who); } }
                last[who] = hp;
            }
            public void End(System.Func<T, bool> killedWhenGone)
            {
                gone.Clear(); foreach (var k in last.Keys) if (!seen.Contains(k)) gone.Add(k);
                foreach (var k in gone) { last.Remove(k); if (killedWhenGone(k) && !Kills.Contains(k)) Kills.Add(k); }
            }
            public void Clear() { last.Clear(); Begin(); }
        }

        // hit taken: a drop of health in one frame is a hit when it is big enough; the cold's slow drain is not
        public static bool IsHit(float drop) => drop >= K("hurt_min", 2f);
        public static bool HeartOn(float hp, float max, bool down) => !down && hp > 0f && hp < max * K("heart_hp", 0.3f);

        // raid warning: where the horn sits in the speakers. dir = from the site toward where they come from; right = the camera's right.
        public static float Pan(Vector3 right, Vector3 dir)
        {
            right.y = 0f; dir.y = 0f;
            return right.sqrMagnitude < 1e-6f || dir.sqrMagnitude < 1e-6f ? 0f : Mathf.Clamp(Vector3.Dot(right.normalized, dir.normalized), -1f, 1f) * K("horn_pan", 0.9f);
        }
        // the horn comes feel_horn_before_s before they come; callS = how long before the visit the game's own call fires
        public static float HornDelay(float callS) => Mathf.Max(0f, callS - K("horn_before_s", 10f));

        // a sound in the world: full beside you, gone at feel_hear_m (a building's crash carries 60 m)
        public static float Hear(float dist) => Mathf.Clamp01(1f - dist / Mathf.Max(1f, K("hear_m", 60f)));
        // ore: the pick's pitch climbs over the last feel_ore_last swings of a rock. left = ore still in it after this swing.
        public static float OrePitch(int left) { int last = Mathf.Max(1, Mathf.RoundToInt(K("ore_last", 3f))); return 1f + Mathf.Max(0, last - Mathf.Max(0, left)) * K("ore_rise", 0.12f); }

        // cold: frost on the screen, 0..1. While you lose heat it follows the warmth that is gone (after feel_frost_from);
        // in the warm it clears in feel_frost_clear_s whatever the meter says.
        // FEEL-1c, the two screen overlays. u, v: 0 in the middle of the screen, 1 at its border. Dist is a rounded box: 1 at the
        // middle of a border, Corner in a corner; it is never under max(u, v), so "Dist < c * Corner" holds the whole middle box c.
        public const float Corner = 1.18921f; // 2^(1/4)
        public static float Dist(float u, float v) { u *= u; v *= v; return Mathf.Sqrt(Mathf.Sqrt(u * u + v * v)); }
        public static float Ramp(float a, float b, float x) { float t = Mathf.Clamp01((x - a) / Mathf.Max(1e-4f, b - a)); return t * t * (3f - 2f * t); }
        public static float FrostMax => Mathf.Clamp01(K("frost_max", 0.7f));
        public static float FrostClear => Mathf.Clamp(K("frost_clear_mid", 0.55f), 0.05f, 0.95f);
        public static float HurtMax => Mathf.Clamp01(K("hurt_max", 0.55f));
        public static float HurtClear => Mathf.Clamp(K("hurt_clear_mid", 0.6f), 0.05f, 0.95f);
        // frost: the frame is drawn LARGER than the screen while the frost is thin (so only its corners show) and exactly screen
        // size at full frost. Never smaller: the clear middle can only be bigger than feel_frost_clear_mid, never smaller.
        public static float FrostScale(float k) => Mathf.Lerp(1f / FrostClear, 1f, Mathf.Pow(Mathf.Clamp01(k), Mathf.Clamp(K("frost_ease", 0.7f), 0.2f, 3f))); // ease under 1: the first frost shows sooner
        // share (0..1) of the top alpha at a point of the screen
        public static float FrostAt(float u, float v, float k) => Ramp(FrostClear * Corner, 1f, Dist(u, v) / FrostScale(k));
        public static float HurtAt(float u, float v) => Ramp(HurtClear * Corner, Corner, Dist(u, v)); // still rising at the border: no flat band
        public static float Frost(float frost, float warmShare, bool losing, float dt)
        {
            if (!losing) return Mathf.MoveTowards(frost, 0f, dt / Mathf.Max(0.05f, K("frost_clear_s", 2f)));
            float from = Mathf.Clamp(K("frost_from", 0.15f), 0f, 0.95f), want = Mathf.Clamp01((1f - warmShare - from) / (1f - from));
            return Mathf.MoveTowards(frost, want, dt * 0.5f); // creeps: never jumps
        }
    }
}
