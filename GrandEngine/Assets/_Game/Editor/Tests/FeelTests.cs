using GrandEngine.Feel;
using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // FEEL-1: the feel layer's logic (what counts as a hit, the horn's side and time, the frost), and that it reads the real game.
    public class FeelTests
    {
        Engineer en; GameObject go;
        [SetUp] public void Up()
        {
            FreshStatics.Begin(); Grid.Clear(); Raider.All.Clear(); Gleaner.All.Clear(); Raider.PackReset(); Ring1.OnForTest = 1;
            Cmds.Reset(); Players.Reset(); Heat.Points.Clear(); Ruin.ClearAll(); Knobs.Reload(); FeelSound.Played = 0;
        }
        [TearDown] public void Down()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
            foreach (var g in Gleaner.All.ToArray()) if (g) Object.DestroyImmediate(g.gameObject);
            if (en) Object.DestroyImmediate(en.gameObject); if (go) Object.DestroyImmediate(go);
            Engineer.I = null; en = null;
            Ruin.ClearAll(); Raider.All.Clear(); Gleaner.All.Clear(); Raider.PackReset(); Grid.Clear(); Cmds.Reset(); Players.Reset(); Heat.Points.Clear();
            Knobs.Reload(); FreshStatics.End();
        }

        [Test]
        public void Watch_SeesAHit_AKill_AndAKillThatVanished()
        {
            var w = new FeelCore.Watch<string>();
            w.Begin(); w.See("a", 5f, false); w.See("b", 5f, false); w.End(_ => true);
            Assert.AreEqual(0, w.Hits.Count, "the first look is not a hit");
            w.Begin(); w.See("a", 4f, false); w.See("b", 5f, false); w.End(_ => true);
            Assert.AreEqual(1, w.Hits.Count); Assert.AreEqual("a", w.Hits[0].who); Assert.AreEqual(1f, w.Hits[0].drop, 1e-4f); Assert.AreEqual(0, w.Kills.Count);
            w.Begin(); w.See("a", 0f, true); w.End(_ => true);
            Assert.Contains("a", w.Kills, "health to 0 = a kill"); Assert.Contains("b", w.Kills, "gone from the list = a kill"); Assert.AreEqual(2, w.Kills.Count);
        }

        [Test]
        public void Horn_SitsOnTheRaidSide_AndComes10sBeforeThem()
        {
            Assert.Greater(FeelCore.Pan(Vector3.right, Vector3.right), 0.8f, "raid to the right = right speaker");
            Assert.Less(FeelCore.Pan(Vector3.right, Vector3.left), -0.8f, "left");
            Assert.AreEqual(0f, FeelCore.Pan(Vector3.right, Vector3.forward), 1e-4f, "dead ahead = centre");
            Assert.AreEqual(10f, FeelCore.HornDelay(20f), 1e-4f, "the game calls 20 s ahead; the horn waits 10"); Assert.AreEqual(0f, FeelCore.HornDelay(5f), 1e-4f);
        }

        [Test]
        public void Frost_CreepsInWithTheLostWarmth_AndClearsIn2s()
        {
            float f = 0f; for (float t = 0f; t < 5f; t += 0.05f) f = FeelCore.Frost(f, 0.95f, true, 0.05f);
            Assert.AreEqual(0f, f, 1e-3f, "nearly full warmth: no frost yet");
            for (float t = 0f; t < 5f; t += 0.05f) f = FeelCore.Frost(f, 0.5f, true, 0.05f);
            float half = f; Assert.That(half, Is.InRange(0.3f, 0.5f), "half the warmth gone");
            for (float t = 0f; t < 5f; t += 0.05f) f = FeelCore.Frost(f, 0f, true, 0.05f);
            Assert.AreEqual(1f, f, 1e-3f, "empty: full frost"); Assert.Less(FeelCore.Frost(0f, 0f, true, 0.05f), 0.1f, "it creeps, never jumps");
            for (float t = 0f; t < 2f - 1e-4f; t += 0.05f) f = FeelCore.Frost(f, 0f, false, 0.05f);
            Assert.AreEqual(0f, f, 0.03f, "back in the warm: clear in 2 s, whatever the meter says");
        }

        [Test]
        public void HitTaken_IsABigDrop_NotTheColdDrain_AndTheHeartStartsUnder30Percent()
        {
            Assert.IsTrue(FeelCore.IsHit(25f), "an enemy hit"); Assert.IsFalse(FeelCore.IsHit(Fight.DiverHp / WarmthMeter.DeadS * 0.05f), "one frame of cold");
            Assert.IsTrue(FeelCore.HeartOn(Fight.DiverHp * 0.2f, Fight.DiverHp, false)); Assert.IsFalse(FeelCore.HeartOn(Fight.DiverHp * 0.5f, Fight.DiverHp, false)); Assert.IsFalse(FeelCore.HeartOn(0f, Fight.DiverHp, true), "not while down");
        }

        // the whole layer on the real game objects: a raider shot, the player hit, a raid's horn, and the knob that turns it off
        [Test]
        public void TheLayer_AnswersARealHit_ARealHurt_AndARaid_AndTheKnobSilencesIt()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
            go = new GameObject("feel test"); var f = go.AddComponent<Feel.Feel>(); en = Engineer.Make(Grid.ToWorld(new Vector2Int(60, -120)));
            var r = Ring1Enemy.Spawn(1, en.transform.position + Vector3.forward * 30f)[0];
            f.Step(0.05f); int n0 = FeelSound.Played;
            r.hp -= Fight.GunDamage; f.Step(0.05f);
            Assert.AreEqual(n0 + 1, FeelSound.Played, "a hit on a raider: one sound"); Assert.AreEqual(1, f.Raiders.Hits.Count);
            Players.Get(en.id).hp -= 25f; f.Step(0.05f);
            Assert.Greater(f.Red, 0.4f, "the red edge after a hit on the player"); Assert.AreEqual(n0 + 2, FeelSound.Played, "and a thud");
            for (int i = 0; i < 20; i++) f.Step(0.05f); Assert.AreEqual(0f, f.Red, 1e-3f, "the red edge fades");
            var site = new Ring1Visits.Site { at = en.transform.position, dir = Vector3.right }; f.OnCalled(site);
            int n1 = FeelSound.Played; for (float t = 0f; t < 9.5f; t += 0.05f) f.Step(0.05f); Assert.AreEqual(n1, FeelSound.Played, "no horn yet at 9.5 s");
            for (float t = 0f; t < 1f; t += 0.05f) f.Step(0.05f); Assert.AreEqual(n1 + 1, FeelSound.Played, "the horn, 10 s after the game's call (10 s before they come)");
            Knobs.Set("feel_on", 0f); int n2 = FeelSound.Played; Players.Get(en.id).hp -= 25f; f.Step(0.05f);
            Assert.AreEqual(n2, FeelSound.Played, "feel_on 0: silent"); Assert.AreEqual(0f, f.Red, 1e-4f);
        }
    }
}
