using NUnit.Framework;

namespace GE.Survival.Loop.Tests
{
    // PACK-WINDOW-1: play.one_window implies the two modes (play.two_modes); one switch in the end
    public sealed class OneWindowModesTests
    {
        [TearDown] public void Off() { GE.Survival.Inventory.OneWindow.On = false; LoopModes.Active = false; }

        [Test] public void TheWindowSwitchTurnsTheModesOnAndTheirOwnRowStaysAsWritten()
        {
            Off(); Assert.That(LoopModes.Active, Is.False, "both off: today");
            GE.Survival.Inventory.OneWindow.On = true;
            Assert.That(LoopModes.Active, Is.True, "the window's switch alone: the modes are on");
            Assert.That(LoopModes.Own, Is.False, "play.two_modes still reads as its own row says");
            Assert.That(LoopModes.PackKeyName, Is.EqualTo("E"), "the pack on E (PLAY-FIX-1)");
            GE.Survival.Inventory.OneWindow.On = false;
            Assert.That(LoopModes.Active, Is.False);
            LoopModes.Active = true; Assert.That(LoopModes.Active, Is.True, "play.two_modes alone still works");
        }

        [Test] public void TurningTheWindowSwitchTellsTheModes()
        {
            int heard = 0; var keep = GE.Survival.Inventory.OneWindow.Turned;
            GE.Survival.Inventory.OneWindow.Turned = () => heard++;
            GE.Survival.Inventory.OneWindow.On = true; GE.Survival.Inventory.OneWindow.On = true; GE.Survival.Inventory.OneWindow.On = false;
            GE.Survival.Inventory.OneWindow.Turned = keep;
            Assert.That(heard, Is.EqualTo(2), "once per change, not per write");
        }
    }
}
