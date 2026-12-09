using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // UI-TRIM-1 (ring1_hud_lean, ships 0): the lean HUD. It ships off and knob 0 changes nothing; the short prompts; the sleep lines.
    public class HudLeanTests
    {
        [SetUp] public void Up() { FreshStatics.Begin(); Knobs.Reload(); }
        [TearDown] public void Down() { Knobs.Reload(); FreshStatics.End(); }

        [Test]
        public void ItShipsOff()
        {
            Knobs.Reload();
            Assert.AreEqual(0f, Knobs.Get("ring1_hud_lean", -1f), "knobs.csv has the row, value 0");
            Assert.IsFalse(HudLean.On);
            Knobs.Set("ring1_hud_lean", 1); Assert.IsTrue(HudLean.On);
            Knobs.Set("ring1_hud_lean", 0); Assert.IsFalse(HudLean.On);
        }

        // knob 0: every line the lean HUD touches stays exactly as it was (the band, bars, hotbar and windows are gated on HudLean.On:
        // the before/after stills check those)
        [Test]
        public void Knob0_ChangesNothing()
        {
            Knobs.Set("ring1_hud_lean", 0);
            Assert.IsFalse(HudLean.On);
            foreach (WeatherSleep.Woke w in System.Enum.GetValues(typeof(WeatherSleep.Woke)))
            {
                Assert.AreEqual(SleepFade.LineFor(w), SleepFade.LineNow(w), "knob 0 keeps the old sleep line");
                StringAssert.EndsWith("The world is kept.", SleepFade.LineNow(w));
            }
            Assert.AreEqual(Ring1Save.CanSleep ? "Hold E: sleep (the world is kept)" : "Not while they are out there", Ring1Save.Hint(), "the source prompt is untouched");
        }

        [Test]
        public void Knob1_SleepLines_NoWorldIsKept()
        {
            Knobs.Set("ring1_hud_lean", 1);
            Assert.AreEqual("Dawn.", HudLean.SleepLine(WeatherSleep.Woke.Dawn));
            Assert.AreEqual("Something woke you.", HudLean.SleepLine(WeatherSleep.Woke.Raid));
            Assert.AreEqual("Something woke you.", HudLean.SleepLine(WeatherSleep.Woke.Warning));
            Assert.AreEqual("The fire is out.", HudLean.SleepLine(WeatherSleep.Woke.FireOut));
            foreach (WeatherSleep.Woke w in System.Enum.GetValues(typeof(WeatherSleep.Woke)))
                StringAssert.DoesNotContain("kept", HudLean.SleepLine(w));
            foreach (WeatherSleep.Woke w in System.Enum.GetValues(typeof(WeatherSleep.Woke)))
                Assert.AreEqual(HudLean.SleepLine(w), SleepFade.LineNow(w));
        }

        [Test]
        public void Prompts_KeyCapAndAtMostTwoWords()
        {
            Assert.AreEqual("E: Break", HudLean.Prompt("Hold E: break the snag"));
            Assert.AreEqual("E: Open", HudLean.Prompt("Hold E: open the crate"));
            Assert.AreEqual("E: Take", HudLean.Prompt("Hold E: take wood"));
            Assert.AreEqual("E: Sleep", HudLean.Prompt("Hold E: sleep (the world is kept)"));
            Assert.AreEqual("E: Eat", HudLean.Prompt("Hold E: eat a ration"));
            Assert.AreEqual("E: Relight", HudLean.Prompt("Hold E: relight it"));
            Assert.AreEqual("E: Store", HudLean.Prompt("Hold E: store what this chest accepts (14 inside).   Click the chest to open it"));
            Assert.AreEqual("E: Repair", HudLean.Prompt("Hold E: repair the home heat source (10 scrap, you have 12)"));
            Assert.AreEqual("E: Repair", HudLean.Prompt("Ruined home heat source: 10 scrap to repair, you have 0"));
            Assert.AreEqual("Not now", HudLean.Prompt("Not while they are out there"));
            Assert.AreEqual("No coal", HudLean.Prompt("Out. It needs coal to relight (in it or in your sack)"));
            Assert.AreEqual("Click: Open", HudLean.Prompt("Chest: 3 inside. Click the chest to open it"));
            Assert.AreEqual("J: Make", HudLean.Prompt("J: make a clip"));
            Assert.AreEqual("Sack full", HudLean.Prompt("Sack full (10)"));
            Assert.AreEqual("", HudLean.Prompt(""));
            // the live strings, through the same function
            Assert.AreEqual("E: Break", HudLean.Prompt("Hold E: break the snag"));
            Assert.AreEqual(Ring1Save.CanSleep ? "E: Sleep" : "Not now", HudLean.Prompt(Ring1Save.Hint()));
            foreach (var p in new[] { "Hold E: break the snag", "Hold E: sleep (the world is kept)", "Ruined home heat source: 10 scrap to repair, you have 0", "Hold E: store what this chest accepts (14 inside).   Click the chest to open it" })
            {
                string sp = HudLean.Prompt(p); int colon = sp.IndexOf(':');
                string body = colon >= 0 ? sp.Substring(colon + 1).Trim() : sp;
                Assert.LessOrEqual(body.Split(' ').Length, 2, sp);
                StringAssert.DoesNotContain("(", sp); StringAssert.DoesNotContain(".", sp);
            }
        }

        [Test]
        public void Fight_HidesGatherRepairStore_KeepsTheRest()
        {
            Assert.IsTrue(HudLean.HiddenInFight("E: Break")); Assert.IsTrue(HudLean.HiddenInFight("E: Take")); Assert.IsTrue(HudLean.HiddenInFight("E: Open"));
            Assert.IsTrue(HudLean.HiddenInFight("E: Repair")); Assert.IsTrue(HudLean.HiddenInFight("E: Store"));
            Assert.IsFalse(HudLean.HiddenInFight("Not now")); Assert.IsFalse(HudLean.HiddenInFight("J: Make")); Assert.IsFalse(HudLean.HiddenInFight("E: Load"));
            Assert.IsFalse(HudLean.HiddenInFight(""));
        }
    }
}
