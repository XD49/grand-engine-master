using GE.Survival.Core;
using GE.Survival.Hud;
using NUnit.Framework;

namespace GE.Survival.Loop.Tests
{
    // BATTERY-BAR-1: which things have a bar, how full it is, and its colour
    public class BatteryBarTests
    {
        [SetUp]
        public void Kinds()
        {
            CellPower.GateKinds["test cell"] = 100f;
            CellPower.GateKinds["log"] = 0f;
        }
        [TearDown]
        public void Clean() => CellPower.GateKinds.Clear();

        [Test]
        public void ALooseCellIsFullASpareDeviceIsEmptyWoodHasNone()
        {
            HudBatteries.Wears("test lamp", () => null);
            Assert.AreEqual(1f, HudBatteries.ShareOf("test cell"));
            Assert.AreEqual(0f, HudBatteries.ShareOf("test lamp"));
            Assert.AreEqual(-1f, HudBatteries.ShareOf("log"));
            Assert.AreEqual(-1f, HudBatteries.ShareOf(""));
        }

        [Test]
        public void TheBarTurnsRedAsItEmpties()
        {
            var full = HudBatteries.Tint(1f);
            var half = HudBatteries.Tint(0.5f);
            var low = HudBatteries.Tint(0.3f);
            var last = HudBatteries.Tint(0.1f);
            Assert.AreEqual(full, half);
            Assert.Greater(half.g, low.g);
            Assert.Greater(low.g, last.g);
            Assert.Greater(last.r, 2f * last.g);
            Assert.AreEqual(last, HudBatteries.Tint(0f));
        }

        [Test]
        public void TheLineRoundItIsRedOnlyWhenNothingIsLeft()
        {
            Assert.AreEqual(HudBatteries.Line(1f), HudBatteries.Line(0.01f));
            Assert.Less(HudBatteries.Line(0.01f).r, 0.1f);
            Assert.AreEqual(HudBatteries.Tint(0f), HudBatteries.Line(0f));
        }

        [Test]
        public void TheBarStopsBeforeTheCount()
        {
            Assert.AreEqual(HudBatteries.WideBeside(0), HudBatteries.WideBeside(1));
            Assert.AreEqual(HudBatteries.WideBeside(1), HudBatteries.WideBeside(9), "a full bar beside a count is as long as one alone");
            Assert.Less(HudBatteries.WideBeside(12), HudBatteries.WideBeside(3));
            Assert.Greater(HudBatteries.WideBeside(99999), 10f);
        }

        [Test]
        public void TheSwitchStartsOff() => Assert.IsFalse(HudBatteries.On);
    }
}
