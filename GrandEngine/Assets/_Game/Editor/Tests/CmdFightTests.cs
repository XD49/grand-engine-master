using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // M0-3 (recode audit): the gun and the Power Stroke change the sim only through commands; the hit stop never slows the host.
    public class CmdFightTests
    {
        [SetUp] public void Up() { FreshStatics.Begin(); Cmds.Reset(); Cmds.ClearFight(); StrikeCall.Reset(); }
        [TearDown] public void Down()
        {
            foreach (var b in Object.FindObjectsByType<StrikeBolt>()) Object.DestroyImmediate(b.gameObject);
            Cmds.Reset(); Cmds.ClearFight(); StrikeCall.Reset(); Time.timeScale = 1f; FreshStatics.End();
        }

        [Test]
        public void Strike_IsACommand_TheStrokeIsTakenOnlyWhenTheHostApplies()
        {
            StrikeCall.Unlocked = true; StrikeCall.Stored.Add(1.2f); StrikeCall.LastCall = -999f;
            Assert.IsTrue(StrikeCall.Call(new Vector3(5f, 0f, 7f), 2), "the caller hears it went");
            Assert.AreEqual(1, StrikeCall.Stored.Count, "nothing changes before the host applies it");
            Assert.AreEqual(1, Cmds.Pending);
            Cmds.ApplyAll();
            Assert.AreEqual(0, StrikeCall.Stored.Count, "the host took the stroke");
            Assert.AreEqual(1, StrikeCall.Called); Assert.AreEqual(1, StrikeCall.Results[2]);
            var bolt = Object.FindAnyObjectByType<StrikeBolt>();
            Assert.IsTrue(bolt, "the bolt dropped");
            Assert.AreEqual(5f, bolt.transform.position.x, 1e-4f); Assert.AreEqual(7f, bolt.transform.position.z, 1e-4f);
            Assert.AreEqual(0, Cmds.FightPending, "its point is not kept");
        }

        [Test]
        public void Strike_TwoCallsBeforeTheHostApplies_OnlyOneLands()
        {
            StrikeCall.Unlocked = true; StrikeCall.Stored.Add(1f); StrikeCall.Stored.Add(1f); StrikeCall.LastCall = -999f;
            StrikeCall.Call(Vector3.zero, 1); StrikeCall.Call(Vector3.zero, 1); // the same frame: both pass the caller's check
            Cmds.ApplyAll();
            Assert.AreEqual(1, StrikeCall.Called, "the host's recovery floor refuses the second");
            Assert.AreEqual(1, StrikeCall.Stored.Count);
        }

        [Test]
        public void Shoot_IsACommand_RefusedWithNoPlayer_TakesNoRound()
        {
            Fight.ResetAmmo(); int ammo = Fight.Ammo;
            Cmds.Shoot(Vector3.up, Vector3.forward, Vector3.up);
            Assert.AreEqual(ammo, Fight.Ammo, "the trigger takes nothing");
            Cmds.ApplyAll(); // edit mode: no engineer
            Assert.AreEqual(ammo, Fight.Ammo, "a refused shot takes no round");
            StringAssert.Contains("no player", Cmds.LastRefusal);
            Assert.AreEqual(0, Cmds.FightPending);
        }

        [Test]
        public void HitStop_IsViewOnly_NeverChangesTheTimeScale()
        {
            Time.timeScale = 1f;
            Fight.StopAt = -99f; Fight.StopLeft = 0f; Fight.HitStop(0.05f);
            Assert.AreEqual(1f, Time.timeScale, "the host's sim keeps its speed");
            Assert.Greater(Fight.StopLeft, 0f, "the impact frame runs on this screen");
            Fight.StopLeft = 0f;
        }

        [Test]
        public void HitStop_FlashCannotRestartFasterThanTheGap()
        {
            Fight.StopAt = -99f; Fight.StopLeft = 0f; Fight.HitStop(0.05f);
            Fight.StopLeft = 0f; Fight.HitStop(0.05f); // a second big kill right after: no new flash
            Assert.AreEqual(0f, Fight.StopLeft, "within fight_hitstop_flash_gap_s the flash is not restarted");
        }
    }
}
