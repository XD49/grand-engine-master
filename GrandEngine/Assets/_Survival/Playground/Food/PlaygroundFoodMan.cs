using GE.Survival.AnimMix;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.Food;
using GE.Survival.Move;
using UnityEngine;

namespace GE.Survival.Playground
{
    // FOOD-1: the body the food rules work on, in the playground. The real ColdBody needs the one-world rig and the wood fire rig, and
    // the playground has neither, so his warmth is summed here, with the same rule (Cold.ZeroRate) and today's harm at no warmth
    // (Cold.HealthRate). In the night scenes ColdBody takes this class's place; FoodRules stays as it is.
    public sealed class PlaygroundFoodMan : IFoodBody
    {
        readonly PlaygroundHost host;
        readonly PlaygroundFreeClimb climb;
        // 1.5: as NightSettings.asset and LoopNight.asset have it
        public readonly ColdSettings Cold = new ColdSettings { healthDrainX = 1.5f };
        /// <summary>The air as he feels it in his clothes, degrees (a row)</summary>
        public float AirC;
        /// <summary>The camp's fire on him, degrees</summary>
        public float FireC;
        /// <summary>A meal gives stamina also while he carries too much (a row)</summary>
        public bool HeavyToo = true;
        public float Warmth100 { get; private set; } = 100f;

        public PlaygroundFoodMan(PlaygroundHost h, PlaygroundFreeClimb c)
        {
            host = h;
            climb = c;
        }
        public float FeltC => AirC + FireC;
        public float Warmth => Warmth100 / 100f;
        public float Health => climb.Health;
        public float HealthMax => 100f;
        public void AddHealth(float v) => climb.AddHealth(v);
        public void AddStamina(float v)
        {
            var b = host.Body;
            if (!HeavyToo && climb.Climb && climb.Climb.NoRest) return;
            if (b) b.Stamina = Mathf.Min(b.Top, b.Stamina + v);
        }
        public bool OnWall
        {
            get
            {
                var m = host.Mix;
                var f = climb.Climb;
                return m && (m.Climbing || m.ClimbExiting) || f && f.OnWall;
            }
        }
        bool Free
        {
            get
            {
                var f = climb.Climb;
                return !(host.Mix && host.Mix.Dead) && !OnWall && !(f && f.IsDown) && !MoveAct.Busy;
            }
        }
        public bool CanEat
        {
            get
            {
                Walker w = host.Player;
                return Free && w.Grounded && w.Move.sqrMagnitude < 0.01f && w.Speed < 0.6f;
            }
        }
        public bool CanInject => Free && !(host.Climber && host.Climber.Act && host.Climber.Act.InJump);

        /// <summary>His warmth, and what the cold takes when it is empty. felt: with the meal</summary>
        public void WarmthStep(float felt, float dt)
        {
            float rate = GE.Survival.Fire.Cold.ZeroRate(Cold, felt);
            Warmth100 = Mathf.Clamp(Warmth100 + rate * dt, 0f, 100f);
            if (Warmth100 > 0f || rate >= 0f) return;
            AddHealth(GE.Survival.Fire.Cold.HealthRate(Cold, Warmth100, rate) * dt);
        }
        public void SetWarmth(float v) => Warmth100 = Mathf.Clamp(v, 0f, 100f);
    }

    /// <summary>The second an injector takes: he walks, whatever the run key says</summary>
    sealed class WalkOnly : IWalkRules
    {
        public IWalkRules Inner;
        public void Step(Walker w, Vector3 dir, bool sprint, float dt, ref WalkStep st)
        {
            if (st.Sprinting && w.Settings != null) st.Target *= w.Settings.walkSpeed / Mathf.Max(0.01f, w.Settings.sprintSpeed);
            st.Sprinting = false;
            Inner?.Step(w, dir, false, dt, ref st);
        }
    }
}
