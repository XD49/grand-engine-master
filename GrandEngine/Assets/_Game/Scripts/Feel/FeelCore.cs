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

        // cold: frost on the screen, 0..1. While you lose heat it follows the warmth that is gone (after feel_frost_from);
        // in the warm it clears in feel_frost_clear_s whatever the meter says.
        public static float Frost(float frost, float warmShare, bool losing, float dt)
        {
            if (!losing) return Mathf.MoveTowards(frost, 0f, dt / Mathf.Max(0.05f, K("frost_clear_s", 2f)));
            float from = Mathf.Clamp(K("frost_from", 0.15f), 0f, 0.95f), want = Mathf.Clamp01((1f - warmShare - from) / (1f - from));
            return Mathf.MoveTowards(frost, want, dt * 0.5f); // creeps: never jumps
        }
    }
}
