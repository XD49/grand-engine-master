using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // Knocker v2 knockdown (spec §3.4, Lead call: knocked down means down): Raider.SetKnockdown is the hook (the charge hit uses it),
    // Engineer.Move reads Raider.KnockedDown. A knocked-down player holding forward doesn't walk; the same input walks once it's cleared.
    public class KnockdownTests
    {
        [SetUp] public void Up() => FreshStatics.Begin();
        [TearDown] public void Down() { Raider.ClearKnockdowns(); FreshStatics.End(); }

        // Edit-mode tests have no frame time and no Time.time, so Engineer.Move can't show a walk here (the CharacterController,
        // the turn and the step-bob all need them). "A knocked-down player doesn't move" is checked in Play mode instead
        // (real frames, In.FakeMove held forward): see reports/Coder 2 - Push drill v01.md.

        [Test]
        public void Knockdown_Hook_SetsClears_IsSimTime_AndAStaleOneNeverCounts()
        {
            Raider.SetKnockdown(7, 1.2f);
            Assert.IsTrue(Raider.KnockedDown(7));
            Assert.IsFalse(Raider.KnockedDown(8), "only that player");
            Raider.SetKnockdown(7, 1000f); // further off than knocker_knockdown_s allows: left over from an earlier world's clock
            Assert.IsFalse(Raider.KnockedDown(7), "a stale entry never counts");
            Raider.SetKnockdown(7, 1.2f); Raider.SetKnockdown(7, 0f);
            Assert.IsFalse(Raider.KnockedDown(7), "s <= 0 clears it");
        }
    }
}
