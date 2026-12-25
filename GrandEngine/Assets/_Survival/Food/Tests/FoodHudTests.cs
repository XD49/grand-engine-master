using GE.Survival.Food;
using NUnit.Framework;

namespace GE.Survival.Food.Tests
{
    public class FoodHudTests
    {
        const float Dt = 1f / 60f;
        static void Run(FoodHud h, FoodHud.State s, float t)
        {
            for (float k = 0f; k < t; k += Dt) h.Step(s, Dt);
        }
        [Test]
        public void TheClockRoundsUp()
        {
            Assert.AreEqual("1:30", FoodHud.Clock(90f));
            Assert.AreEqual("1:12", FoodHud.Clock(71.2f));
            Assert.AreEqual("0:01", FoodHud.Clock(0.05f));
        }
        [Test]
        public void TilesKeepTheirOrderAndCloseUp()
        {
            var h = new FoodHud();
            Run(h, new FoodHud.State { Heated = true, Sheltered = true }, 0.9f);
            Assert.AreEqual(0, h.Tiles.Count, "a fire or a roof counts after 1 s");
            Run(h, new FoodHud.State { Heated = true, Sheltered = true }, 0.4f);
            Assert.AreEqual(2, h.Tiles.Count);
            var fed = new FoodHud.State { Heated = true, Sheltered = true, FedHot = true, Left = 60f, Total = 90f };
            Run(h, fed, 0.3f);
            Assert.AreEqual(FoodHud.Tile.FedHot, h.Tiles[0].What);
            Assert.AreEqual(1f, h.Tiles[0].Alpha);
            Assert.AreEqual(40f, h.Tiles[0].X);
            Assert.AreEqual(116f, h.Tiles[1].X);
            fed.Heated = false;
            Run(h, fed, 1.5f);
            Assert.AreEqual(2, h.Tiles.Count);
            Assert.AreEqual(FoodHud.Tile.Sheltered, h.Tiles[1].What);
            Assert.AreEqual(116f, h.Tiles[1].X);
        }
        [Test]
        public void HotAndColdShareOnePlace()
        {
            var h = new FoodHud();
            Run(h, new FoodHud.State { FedCold = true, Left = 30f, Total = 45f }, 0.5f);
            h.Step(new FoodHud.State { FedHot = true, Left = 90f, Total = 90f }, Dt);
            Assert.AreEqual(1, h.Tiles.Count);
            Assert.AreEqual(FoodHud.Tile.FedHot, h.Tiles[0].What);
        }
        [Test]
        public void NumbersOffWritesNoTime()
        {
            var h = new FoodHud { Numbers = false };
            Run(h, new FoodHud.State { FedHot = true, Left = 30f, Total = 90f }, 0.5f);
            Assert.AreEqual("", h.FedTime);
        }
    }
}
