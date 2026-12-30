using GE.Survival.Core;
using GE.Survival.Food;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Loop.Tests
{
    // FOREST-ITEMS-B: eating as the game runs it, no scene. The table here is the test's own: his numbers may change freely
    public class EatTests
    {
        const string Head = "id,name,stamina_s,health_s,lasts_s,leaves,note\n";
        const string Two = "tin,cold tin,1,0.4,45,empty_tin,\nberries,frozen berries,0.5,0.2,30,,\n";

        static TableSpec Spec() => new TableSpec("foods")
            .Text("name", 30)
            .Number("stamina_s", 0f, 20f)
            .Number("health_s", 0f, 10f)
            .Number("lasts_s", 1f, 3600f)
            .OptionalText("leaves", 40)
            .OptionalText("note", 200);

        static Meals Menu(EatSettings set) => new Meals(TableReader.Parse(Spec(), Head + Two, "t.csv"), set);

        sealed class Man : IFoodBody
        {
            public Meals Menu;
            public FoodRules Rules;
            public float Hp = 40f;
            public float Legs;
            public bool Still = true;
            public float FeltC => 20f;
            public float Warmth => 1f;
            public float Health => Hp;
            public float HealthMax => 100f;
            public void AddHealth(float v) => Hp += v * Menu.HealthS(Rules.Meal);
            public void AddStamina(float v) => Legs += v;
            public bool CanEat => Still;
            public bool CanInject => false;
        }

        static Man Fresh()
        {
            var set = new EatSettings();
            var man = new Man { Menu = Menu(set) };
            man.Rules = new FoodRules(man.Menu.Rules, man);
            return man;
        }

        static void Run(Man m, float s)
        {
            for (float t = 0f; t < s; t += 0.02f) m.Rules.Step(0.02f);
        }

        [Test]
        public void AFoodIsFoundByItsIdAndNothingElseIsFood()
        {
            var menu = Menu(new EatSettings());
            Assert.AreEqual(1, menu.Of("berries"));
            Assert.AreEqual(-1, menu.Of("cobble"));
            Assert.AreEqual(-1, menu.Of(null));
        }

        [Test]
        public void ATinLeavesAnEmptyTinAndBerriesLeaveNothing()
        {
            var menu = Menu(new EatSettings());
            Assert.AreEqual("empty_tin", menu.Leaves(menu.Of("tin")));
            Assert.IsNull(menu.Leaves(menu.Of("berries")));
        }

        [TestCase("tin", 45f, 0.4f)]
        [TestCase("berries", 30f, 0.2f)]
        public void AMealGivesItsRowsHealthAndStaminaAndNoMore(string id, float lasts, float healthS)
        {
            var m = Fresh();
            int food = m.Menu.Of(id);
            Assert.IsTrue(m.Rules.Eat(food, false, out _));
            Run(m, 3.1f);
            Assert.IsTrue(m.Rules.Fed);
            Run(m, 200f);
            Assert.IsFalse(m.Rules.Fed);
            Assert.AreEqual(40f + lasts * healthS, m.Hp, 0.1f);
            Assert.AreEqual(lasts * m.Menu.Rules.foods[food].coldStamina, m.Legs, 0.1f);
        }

        [Test]
        public void WithoutAMealStandingWarmHealsNothingHere()
        {
            var m = Fresh();
            Run(m, 60f);
            Assert.AreEqual(40f, m.Hp);
        }

        [Test]
        public void AColdMealAddsNoWarmth()
        {
            var m = Fresh();
            m.Rules.Eat(0, false, out _);
            Run(m, 4f);
            Assert.AreEqual(0f, m.Rules.MealC);
        }

        [Test]
        public void MovingBreaksOffAndTheFoodIsNotEaten()
        {
            var m = Fresh();
            int ate = 0;
            m.Rules.Ate += (f, hot) => ate++;
            m.Rules.Eat(0, false, out _);
            Run(m, 1f);
            m.Still = false;
            Run(m, 5f);
            Assert.AreEqual(0, ate);
            Assert.IsFalse(m.Rules.Fed);
        }

        [Test]
        public void TheColdTakingHealthIsNoHurt()
        {
            var w = new HurtWatch();
            float hp = 80f;
            for (int k = 0; k < 200; k++)
            {
                Assert.IsFalse(w.Look(hp, -2f, 0.02f));
                hp -= 2f * 0.02f;
            }
        }

        [Test]
        public void ABiteIsAHurtAndTheFirstLookIsNot()
        {
            var w = new HurtWatch();
            Assert.IsFalse(w.Look(80f, 0f, 0.02f));
            Assert.IsTrue(w.Look(70f, -1f, 0.02f));
            Assert.IsFalse(w.Look(70f, -1f, 0.02f));
        }

        [Test]
        public void HealingIsNoHurt()
        {
            var w = new HurtWatch();
            w.Look(50f, 0f, 0.02f);
            Assert.IsFalse(w.Look(51f, 0f, 0.02f));
        }
    }
}
