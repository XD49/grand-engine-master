using System;
using UnityEngine;

namespace GE.Survival.Food
{
    /// <summary>
    /// The body the food rules work on. The rules know nothing else: the playground gives them a stand-in, the night scenes later give
    /// them the real cold body and the real health.
    /// </summary>
    public interface IFoodBody
    {
        /// <summary>What he feels, degrees: air, wind, fire, clothes. Without the meal: the rules add that (FoodRules.FeltC)</summary>
        float FeltC { get; }
        /// <summary>His warmth, 0 to 1</summary>
        float Warmth { get; }
        float Health { get; }
        float HealthMax { get; }
        void AddHealth(float v);
        void AddStamina(float v);
        /// <summary>On his feet, standing still, both hands free: he can eat</summary>
        bool CanEat { get; }
        /// <summary>On his feet, no wall, no dive: he can use an injector (walking is fine)</summary>
        bool CanInject { get; }
    }

    // FOOD-1: one meal at a time, the injector, and healing by warmth. Plain rules: no scene, no keys, no clock of their own.
    // The host calls Step once a frame and Hurt for every hurt that lands on him.
    public sealed class FoodRules
    {
        public readonly FoodSettings S;
        public readonly IFoodBody Body;
        public FoodRules(FoodSettings settings, IFoodBody body)
        {
            S = settings;
            Body = body;
        }

        // ---- the meal ----
        /// <summary>Which food he is fed by, or -1</summary>
        public int Meal { get; private set; } = -1;
        public bool Hot { get; private set; }
        public float Left { get; private set; }
        public float Total { get; private set; }
        public bool Fed => Meal >= 0 && Left > 0f;
        public bool FedHot => Fed && Hot;
        /// <summary>Degrees the meal adds to what he feels</summary>
        public float MealC => FedHot ? S.foods[Meal].hotC : 0f;
        public float MealStamina => !Fed ? 0f : Hot ? S.foods[Meal].hotStamina : S.foods[Meal].coldStamina;
        /// <summary>What he feels with the meal in him: the warmth sum reads this one</summary>
        public float FeltC => Body.FeltC + MealC;

        // ---- eating ----
        public bool Eating { get; private set; }
        public int EatFood { get; private set; }
        public bool EatHot { get; private set; }
        /// <summary>How far the eating or the injecting is, 0 to 1</summary>
        public float EatShare => Eating ? Mathf.Clamp01(eatT / Mathf.Max(0.01f, S.eatS)) : 0f;
        float eatT;

        // ---- the injector ----
        public int Injectors => InPack != null ? InPack() : own;
        /// <summary>His pack holds the injectors: how many, and one out of it. Not set: they are counted here</summary>
        public Func<int> InPack;
        public Action OutOfPack;
        int own;
        public bool Injecting { get; private set; }
        public float InjectShare => Injecting ? Mathf.Clamp01(useT / Mathf.Max(0.01f, S.injUseS)) : 0f;
        /// <summary>How much of the shot is still to come, 1 to 0</summary>
        public float FlowShare => flowLeft > 0f ? Mathf.Clamp01(flowLeft / Mathf.Max(0.01f, S.injOverS)) : 0f;
        /// <summary>Seconds before the next one</summary>
        public float Wait { get; private set; }
        float useT, flowLeft;

        // ---- healing now, health a second (read only) ----
        public float WarmHeal { get; private set; }
        public float FoodHeal { get; private set; }
        public float InjectorHeal { get; private set; }
        /// <summary>Seconds till fire and food heal again</summary>
        public float HurtWait { get; private set; }

        /// <summary>A meal is eaten: which food, hot. The host takes it out of his pack</summary>
        public event Action<int, bool> Ate;
        /// <summary>The shot goes in</summary>
        public event Action Injected;
        /// <summary>Eating or injecting was broken off; nothing is lost</summary>
        public event Action<string> BrokenOff;

        /// <summary>Why he cannot eat this now; null: he can</summary>
        public string WhyNotEat(int food, bool hot)
        {
            if (food < 0 || food >= S.foods.Length) return "no food";
            if (Body.Health <= 0f) return "dead";
            if (Eating) return "eating already";
            if (Injecting) return "using an injector";
            if (!hot && FedHot) return "a hot meal still lasts";
            if (HurtWait > 0f) return "just hurt";
            if (!Body.CanEat) return "stand still first";
            return null;
        }
        public bool Eat(int food, bool hot, out string why)
        {
            why = WhyNotEat(food, hot);
            if (why != null) return false;
            Eating = true;
            EatFood = food;
            EatHot = hot;
            eatT = 0f;
            return true;
        }

        public string WhyNotInject()
        {
            if (Body.Health <= 0f) return "dead";
            if (Injecting) return "using one already";
            if (Injectors <= 0) return "no injector";
            if (Wait > 0f) return "wait for the next one";
            if (Eating) return "eating";
            if (Body.Health >= Body.HealthMax) return "not hurt";
            if (!Body.CanInject) return "not now";
            return null;
        }
        public bool Inject(out string why)
        {
            why = WhyNotInject();
            if (why != null) return false;
            Injecting = true;
            useT = 0f;
            return true;
        }
        /// <summary>One more injector, if he can carry it</summary>
        public bool TakeInjector()
        {
            if (Injectors >= Mathf.RoundToInt(S.injCarry)) return false;
            own++;
            return true;
        }

        /// <summary>A hurt landed (a bite, a fall, a knock). Not for health the cold takes</summary>
        public void Hurt()
        {
            HurtWait = S.hurtWaitS;
            if (Eating) Break("hurt");
        }
        /// <summary>Broken off from outside (what he used is not in his pack any more); nothing is lost</summary>
        public void Stop(string why)
        {
            if (Eating || Injecting) Break(why);
        }
        void Break(string why)
        {
            Eating = Injecting = false;
            BrokenOff?.Invoke(why);
        }

        public void Step(float dt)
        {
            WarmHeal = FoodHeal = InjectorHeal = 0f;
            if (dt <= 0f) return;
            Wait = Mathf.Max(0f, Wait - dt);
            if (Body.Health <= 0f)
            {
                if (Eating || Injecting) Break("dead");
                flowLeft = 0f;
                return;
            }

            // the shot runs by itself
            if (flowLeft > 0f)
            {
                float t = Mathf.Min(dt, flowLeft), rate = S.injHealth / Mathf.Max(0.01f, S.injOverS);
                InjectorHeal = rate;
                Body.AddHealth(rate * t);
                flowLeft -= t;
                if (flowLeft < 1e-4f) flowLeft = 0f;
            }

            // warmth and food wait after a hurt
            float healDt = Mathf.Max(0f, dt - HurtWait);
            HurtWait = Mathf.Max(0f, HurtWait - dt);
            float felt = FeltC;
            if (healDt > 0f && felt > 0f && Body.Warmth >= S.warmFrom)
            {
                WarmHeal = Mathf.Min(S.warmMax, S.warmPerDeg * felt);
                Body.AddHealth(WarmHeal * healDt);
            }
            if (Fed)
            {
                float t = Mathf.Min(dt, Left);
                Body.AddStamina(MealStamina * t);
                if (healDt > 0f && Body.Warmth > 0f)
                {
                    FoodHeal = S.fedHealth;
                    Body.AddHealth(FoodHeal * Mathf.Min(healDt, t));
                }
                Left -= t;
                if (Left < 1e-4f) EndMeal();
            }

            // a new meal or shot begins with the next step, so its time is whole
            if (Eating)
            {
                if (!Body.CanEat) Break("moved");
                else if ((eatT += dt) >= S.eatS - 1e-4f)
                {
                    Eating = false;
                    Meal = EatFood;
                    Hot = EatHot;
                    Left = Total = Hot ? S.foods[Meal].hotS : S.foods[Meal].coldS;
                    Ate?.Invoke(Meal, Hot);
                }
            }
            if (Injecting)
            {
                if (!Body.CanInject) Break("knocked down, or a climb or dive");
                else if ((useT += dt) >= S.injUseS - 1e-4f)
                {
                    Injecting = false;
                    if (InPack != null) OutOfPack?.Invoke();
                    else own--;
                    flowLeft = S.injOverS;
                    Wait = S.injWaitS;
                    Injected?.Invoke();
                }
            }
        }
        void EndMeal()
        {
            Meal = -1;
            Hot = false;
            Left = Total = 0f;
        }
        /// <summary>A new life: not fed, no waits. What he carries is the host's to say</summary>
        public void Reset(int injectors = 0)
        {
            EndMeal();
            Eating = Injecting = false;
            flowLeft = Wait = HurtWait = 0f;
            own = Mathf.Max(0, injectors);
        }
    }

    /// <summary>A food set down by a fire: 0 frozen, 1 hot. It heats while the fire burns, and freezes again when it does not</summary>
    public static class FoodHeat
    {
        public static float Step(FoodSettings s, float heat, bool fireBurns, float dt) =>
            Mathf.MoveTowards(heat, fireBurns ? 1f : 0f, dt / Mathf.Max(0.01f, s.heatS));
        public static bool IsHot(float heat) => heat >= 0.999f;
    }
}
