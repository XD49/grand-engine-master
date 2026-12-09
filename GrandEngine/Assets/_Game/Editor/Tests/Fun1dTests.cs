using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // FUN-1d: wake at ring1_wake_hp after a death, the bunk heals out to ring1_bunk_heal_m (the home fire's side), the J hint.
    public class Fun1dTests
    {
        const float Dt = 0.1f;
        Engineer en; System.Collections.Generic.List<Heat.Point> points;

        [SetUp] public void Up()
        {
            points = new System.Collections.Generic.List<Heat.Point>(Heat.Points);
            FreshStatics.Begin(); Grid.Clear(); Knobs.Reload(); Ring1.OnForTest = 1;
            Cmds.Reset(); Players.Reset(); Sack.Reset(); Heat.Points.Clear(); Ruin.ClearAll(); Raider.All.Clear(); Raider.PackReset();
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
        }
        [TearDown] public void Down()
        {
            if (en) Object.DestroyImmediate(en.gameObject);
            Engineer.I = null; en = null; Fight.ResetAmmo();
            Ruin.ClearAll(); Raider.All.Clear(); Raider.PackReset(); Grid.Clear(); Knobs.Reload(); Cmds.Reset(); Players.Reset(); Sack.Reset();
            Ring1.OnForTest = -1; FreshStatics.End(); Heat.Points.Clear(); Heat.Points.AddRange(points);
        }
        Engineer Player(Vector3 at) { en = Engineer.Make(at); Engineer.I = en; return en; }

        [TestCase(50f)] [TestCase(100f)]
        public void Wake_AfterADeath_WithRing1WakeHp(float wakeHp)
        {
            Knobs.Set("ring1_wake_hp", wakeHp);
            Ring1.SetHeat(); Player(Ring1.BunkPos + new Vector3(0f, 0f, 30f)); var ps = Players.Get(0); int life = ps.life;
            Players.Hurt(0, 500f); Assert.IsTrue(ps.Dead, "down");
            for (int i = 0; i < 200 && ps.life == life; i++) Players.Tick(Dt);
            Assert.AreEqual(life + 1, ps.life, "woke");
            Assert.AreEqual(wakeHp, ps.hp, 0.6f, "wakes at ring1_wake_hp, not full (one tick of bunk heal at most)");
        }

        [Test]
        public void BunkHeal_ReachesTheHomeFiresSide_NotTheFarSide()
        {
            Assert.AreEqual(0.5f, Ring1Hold.BunkHeal, 1e-4f, "ring1_bunk_heal_hps 0.5");
            var home = Ring1.HomeHeatPos; var toBunk = Ring1.BunkPos - home; toBunk.y = 0f; toBunk.Normalize();
            var side = home + toBunk * 0.3f + Vector3.Cross(Vector3.up, toBunk) * 1.5f; // warming at the fire, on the bunk's side
            Assert.IsFalse(Ring1Hold.AtBunk(side), "outside the bunk's warm spot (sleep there, not here)");
            Assert.IsTrue(Ring1Hold.AtBunkHeal(side), "but inside its heal ring");
            Assert.IsFalse(Ring1Hold.AtBunkHeal(home - toBunk * 2.5f), "the far side of the fire: no heal");
            Knobs.Set("ring1_bunk_heal_m", 0f); Assert.IsFalse(Ring1Hold.AtBunkHeal(side), "0 = the warm spot only");
        }

        [Test]
        public void ClipHint_UnderOneSpareClip_WithTheBars_Only()
        {
            Player(new Vector3(500f, 0f, 500f)); int bars = Mathf.Max(1, Fight.ClipBars);
            Fight.Clips = 0; Fight.Loose = 0; Fight.ClipQueue = 0;
            for (int i = 0; i < bars - 1; i++) en.Add(OreType.IronBar);
            Assert.IsFalse(en.ClipHint(), "one bar short: nothing to say");
            en.Add(OreType.IronBar); Assert.IsTrue(en.ClipHint(), "the bars for a clip and no spare clip");
            Fight.Clips = 1; Assert.IsFalse(en.ClipHint(), "a spare clip left");
            Fight.Clips = 0; Knobs.Set("ring1_clip_hint", 0); Assert.IsFalse(en.ClipHint(), "knob 0");
        }
    }
}
