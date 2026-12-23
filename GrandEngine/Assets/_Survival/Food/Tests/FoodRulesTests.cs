using GE.Survival.Food;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Food.Tests
{
    public class FoodRulesTests
    {
        sealed class Man : IFoodBody
        {
            public float FeltC { get; set; }
            public float Warmth { get; set; } = 1f;
            public float Health { get; set; } = 30f;
            public float HealthMax => 100f;
            public bool CanEat { get; set; } = true;
            public bool CanInject { get; set; } = true;
            public float Stamina, Healed;
            public void AddHealth(float v)
            {
                Healed += v;
                Health = Mathf.Min(100f, Health + v);
            }
            public void AddStamina(float v) => Stamina += v;
        }
        const float Dt = 1f / 60f;
        static void Run(FoodRules r, float s)
        {
            for (int i = 0; i < Mathf.RoundToInt(s / Dt); i++) r.Step(Dt);
        }
        static (FoodRules, Man) New(float felt = 0f)
        {
            var m = new Man { FeltC = felt };
            return (new FoodRules(new FoodSettings(), m), m);
        }
        static void EatNow(FoodRules r, int food, bool hot)
        {
            Assert.IsTrue(r.Eat(food, hot, out string why), why);
            Run(r, 3.02f);
            Assert.IsFalse(r.Eating);
        }

        [TestCase(0, true, 4f, 2f, 90f)]
        [TestCase(0, false, 0f, 1f, 45f)]
        [TestCase(1, true, 2f, 1.5f, 90f)]
        [TestCase(1, false, 0f, 1.5f, 75f)]
        [TestCase(2, true, 4f, 2f, 240f)]
        [TestCase(2, false, 0f, 1f, 120f)]
        public void EachFoodGivesItsTable(int food, bool hot, float degrees, float stamina, float seconds)
        {
            // so cold that only the food itself heals
            var (r, m) = New(-20f);
            EatNow(r, food, hot);
            Assert.AreEqual(degrees, r.MealC, 1e-4f);
            Assert.AreEqual(-20f + degrees, r.FeltC, 1e-4f);
            Assert.AreEqual(seconds, r.Left, 0.05f);
            Run(r, seconds + 5f);
            Assert.IsFalse(r.Fed);
            Assert.AreEqual(0f, r.MealC);
            Assert.AreEqual(stamina * seconds, m.Stamina, 0.05f);
            Assert.AreEqual(0.4f * seconds, m.Healed, 0.05f);
        }

        [Test]
        public void ColdNeverGoesOverHot_HotReplacesCold_ANewMealStartsAgain()
        {
            var (r, _) = New();
            EatNow(r, 0, false);
            EatNow(r, 0, true);
            Assert.IsTrue(r.FedHot);
            Run(r, 40f);
            Assert.IsFalse(r.Eat(1, false, out string why));
            Assert.AreEqual("a hot meal still lasts", why);
            Assert.IsFalse(r.Eating);
            EatNow(r, 0, true);
            // not 50 + 90
            Assert.AreEqual(90f, r.Left, 0.05f);
            Run(r, 91f);
            Assert.IsTrue(r.Eat(1, false, out _));
        }

        [Test]
        public void AMoveOrAHurtBreaksTheEatingOffAndNothingIsEaten()
        {
            var (r, m) = New();
            int ate = 0, broke = 0;
            r.Ate += (f, h) => ate++;
            r.BrokenOff += w => broke++;
            r.Eat(0, false, out _);
            Run(r, 2.5f);
            m.CanEat = false;
            Run(r, 1f);
            m.CanEat = true;
            r.Eat(0, false, out _);
            Run(r, 1f);
            r.Hurt();
            Run(r, 1f);
            Assert.AreEqual(0, ate);
            Assert.AreEqual(2, broke);
            Assert.IsFalse(r.Fed);
        }

        [Test]
        public void InjectorGives50In2AndAHalfSecondsAndWaits15()
        {
            var (r, m) = New(-5f);
            Assert.IsFalse(r.Inject(out _));
            Assert.IsTrue(r.TakeInjector());
            Assert.IsTrue(r.TakeInjector());
            Assert.IsFalse(r.TakeInjector());
            // right after a hurt it works all the same
            r.Hurt();
            Assert.IsTrue(r.Inject(out string why), why);
            Run(r, 0.95f);
            Assert.AreEqual(2, r.Injectors);
            Assert.AreEqual(0f, m.Healed);
            Run(r, 0.05f);
            Assert.AreEqual(1, r.Injectors);
            Run(r, 1.25f);
            Assert.AreEqual(25f, m.Healed, 0.5f);
            Run(r, 1.3f);
            Assert.AreEqual(50f, m.Healed, 0.01f);
            Assert.IsFalse(r.Inject(out why));
            Assert.AreEqual("wait for the next one", why);
            Run(r, 12.3f);
            Assert.IsFalse(r.Inject(out _));
            Run(r, 0.3f);
            Assert.IsTrue(r.Inject(out why), why);
        }

        [Test]
        public void TheInjectorComesOutOfHisPackAtTheEndOnly()
        {
            var (r, m) = New(-5f);
            int pack = 0;
            r.InPack = () => pack;
            r.OutOfPack = () => pack--;
            Assert.IsFalse(r.Inject(out string why));
            Assert.AreEqual("no injector", why);
            pack = 2;
            Assert.IsTrue(r.Inject(out why), why);
            Run(r, 0.5f);
            // he drops them in the middle of it
            r.Stop("dropped");
            Run(r, 2f);
            Assert.AreEqual(2, pack);
            Assert.AreEqual(0f, m.Healed);
            Assert.IsTrue(r.Inject(out why), why);
            Run(r, 1.05f);
            Assert.AreEqual(1, pack);
            Assert.AreEqual(1, r.Injectors);
        }

        [Test]
        public void AKnockDownStopsTheUseAndTheInjectorIsKept()
        {
            var (r, m) = New();
            r.TakeInjector();
            r.Inject(out _);
            Run(r, 0.5f);
            m.CanInject = false;
            Run(r, 2f);
            Assert.AreEqual(1, r.Injectors);
            Assert.AreEqual(0f, m.Healed);
            Assert.AreEqual(0f, r.Wait);
        }

        [TestCase(-3f, 0f)]
        [TestCase(0f, 0f)]
        [TestCase(8f, 0.32f)]
        [TestCase(17f, 0.68f)]
        [TestCase(20f, 0.8f)]
        [TestCase(40f, 1f)]
        public void WarmthHeals(float felt, float perS)
        {
            var (r, m) = New(felt);
            Run(r, 10f);
            Assert.AreEqual(perS * 10f, m.Healed, 0.01f);
        }

        [Test]
        public void AFrozenManWarmsUpFirst()
        {
            var (r, m) = New(17f);
            m.Warmth = 0.49f;
            Run(r, 5f);
            Assert.AreEqual(0f, m.Healed);
            m.Warmth = 0.5f;
            Run(r, 1f);
            Assert.Greater(m.Healed, 0.6f);
        }

        [Test]
        public void AfterAHurtFireAndFoodWait5Seconds()
        {
            var (r, m) = New(17f);
            EatNow(r, 0, true);
            m.Healed = 0f;
            float stamina = m.Stamina;
            r.Hurt();
            Run(r, 4.98f);
            Assert.AreEqual(0f, m.Healed);
            // the stamina does not wait
            Assert.AreEqual(2f * 4.98f, m.Stamina - stamina, 0.05f);
            Run(r, 1.02f);
            // 17 + 4 degrees, and the food
            Assert.AreEqual(0.04f * 21f + 0.4f, m.Healed, 0.03f);
        }

        [Test]
        public void FoodHealsNothingWhileHisWarmthIsEmpty()
        {
            var (r, m) = New(-10f);
            EatNow(r, 0, false);
            m.Warmth = 0f;
            m.Healed = 0f;
            Run(r, 5f);
            Assert.AreEqual(0f, m.Healed);
        }

        [Test]
        public void TheDeadAreNotHealed()
        {
            var (r, m) = New(30f);
            m.Health = 0f;
            r.TakeInjector();
            Assert.IsFalse(r.Inject(out _));
            Run(r, 5f);
            Assert.AreEqual(0f, m.Healed);
        }

        [Test]
        public void ATinIsHotAfter20SecondsAndFreezesAgain()
        {
            var s = new FoodSettings();
            float h = 0f;
            for (float t = 0f; t < 19.5f; t += Dt) h = FoodHeat.Step(s, h, true, Dt);
            Assert.IsFalse(FoodHeat.IsHot(h));
            for (float t = 0f; t < 0.7f; t += Dt) h = FoodHeat.Step(s, h, true, Dt);
            Assert.IsTrue(FoodHeat.IsHot(h));
            for (float t = 0f; t < 1f; t += Dt) h = FoodHeat.Step(s, h, false, Dt);
            Assert.IsFalse(FoodHeat.IsHot(h));
        }
    }
}
