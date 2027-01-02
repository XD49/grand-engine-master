using System;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Shepherd
{
    // A STAND-IN, as CraneVitals: Art 2 designs the real ones.
    // HOW HURT ITS BODY IS, without a bar (the Lead's order of 2 Jan): at each stage (shepherd.hurt_1/2/3_share) one more wound opens in the body and smokes, thicker
    // as more is lost; from the second on they spit sparks. Read from the world's own state of the machine, so every player sees the same. The core has its own signs (CraneVitals).
    public sealed class CraneWounds
    {
        readonly EnemyLife life; readonly ShepherdNumbers n; readonly Transform torso; readonly Vector3[] holes; readonly ParticleSystem smoke; readonly float[] due = new float[3]; float sparkT;
        /// <summary>0 = whole, 1 to 3 wounds open</summary>
        public int Stage { get; private set; } /// <summary>One more opened: which, where</summary>
        public event Action<int, Vector3> Opened; public int Puffs, Sparks; // read-outs
        /// <summary>m about the middle of the body</summary>
        public CraneWounds(EnemyLife l, ShepherdNumbers numbers, Transform on, Bounds body, ParticleSystem s)
        {
            life = l; n = numbers; torso = on; smoke = s; var c = body.center; var e = body.extents; holes = new[] { c + new Vector3(0.7f * e.x, 0.8f * e.y, 0.4f * e.z), c + new Vector3(-0.8f * e.x, 0.9f * e.y, -0.3f * e.z), c + new Vector3(0.1f * e.x, 1f * e.y, -0.8f * e.z) };
        }
        public Vector3 Hole(int i) => torso.TransformPoint(holes[i]);
        public void Step(float dt)
        {
            int now = VitalRule.Hurt(life, n); while (Stage < now) { var at = Hole(Stage); Stage++; FightBits.Burst(FightBits.Puff.Spark, at, Vector3.up, 30, 5f, 0.055f, 0.8f, 1f); FightBits.Burst(FightBits.Puff.Iron, at, Vector3.up, 8, 3.5f, 0.09f, 0.8f, 1.2f); Puff(at, 12, 0.9f); Opened?.Invoke(Stage, at); }
            float lost = 1f - life.Health / life.Full; for (int i = 0; i < Stage; i++)
            {
                float k = Mathf.Clamp01((lost - (1f - n.HurtShare(i))) / 0.4f); // since it opened
                for (due[i] += dt * n.hurtSmokeS * (0.45f + 0.55f * k) * (life.Dead ? 0.5f : 1f); due[i] >= 1f; due[i] -= 1f) Puff(Hole(i), 1, Mathf.Lerp(0.5f, 1f, k));
            }
            if (Stage < 2 || life.Dead) return; for (sparkT += dt * (Stage - 1) * 0.9f; sparkT >= 1f; sparkT -= 1f) { Sparks++; FightBits.Burst(FightBits.Puff.Spark, Hole(UnityEngine.Random.Range(0, Stage)), Vector3.up * 0.4f + torso.forward * 0.4f, 9, 3.2f, 0.045f, 0.8f, 0.9f); }
        }
        void Puff(Vector3 at, int k, float size)
        {
            Puffs += k; for (int i = 0; i < k; i++) smoke.Emit(new ParticleSystem.EmitParams { position = at + UnityEngine.Random.insideUnitSphere * 0.1f, velocity = Vector3.up * UnityEngine.Random.Range(1.1f, 2f) + UnityEngine.Random.insideUnitSphere * 0.3f, startSize = size * UnityEngine.Random.Range(0.7f, 1.3f), startLifetime = UnityEngine.Random.Range(2.2f, 3.8f), rotation = UnityEngine.Random.Range(0f, 360f), startColor = new Color(0.05f, 0.045f, 0.04f, UnityEngine.Random.Range(0.5f, 0.8f)) }, 1);
        }
    }
}
