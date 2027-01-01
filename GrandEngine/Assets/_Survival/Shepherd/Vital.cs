using UnityEngine;

namespace GE.Survival.Shepherd
{
    public enum Vital { Alive, Damaged, Dead, Kept } // Kept: the machine is dead and its core is whole: there to take

    /// <summary>How a module shows itself, from the world's own state of it (EnemyLife): the same for every player</summary>
    public static class VitalRule
    {
        public static Vital Of(EnemyLife life, string part, float damagedShare)
        {
            if (life.Lost(part)) return Vital.Dead; if (life.Dead) return life.Kind[part].Kind == EnemyPart.Core ? Vital.Kept : Vital.Dead; float whole = life.Most(part), left = life.Left(part);
            return whole > 0f && left < whole * damagedShare ? Vital.Damaged : Vital.Alive;
        }
        /// <summary>The heart's light, 0..1, at t seconds: two knocks close together, then dark. Hurt: twice as fast, and no beat as strong as the last</summary>
        public static float Heart(float t, bool hurt)
        {
            float every = hurt ? 0.75f : 1.5f, u = Mathf.Repeat(t, every), k = hurt ? 0.6f : 1f; int beat = Mathf.FloorToInt(t / every); float a = Bump(u, 0.12f * k, 0.07f * k) + 0.6f * Bump(u, 0.38f * k, 0.1f * k);
            return Mathf.Clamp01(a * (hurt ? 0.65f + 0.35f * Mathf.Abs(Mathf.Sin(beat * 2.4f)) : 1f));
        }
        static float Bump(float u, float at, float wide) { float d = (u - at) / wide; return Mathf.Exp(-d * d); }
    }
}
