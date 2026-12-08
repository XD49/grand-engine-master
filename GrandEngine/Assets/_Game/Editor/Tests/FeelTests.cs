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
        public void Overlays_AreClearInTheMiddle_AndCapped()
        {
            Assert.AreEqual(0.7f, FeelCore.FrostMax, 1e-4f); Assert.AreEqual(0.55f, FeelCore.FrostClear, 1e-4f);
            Assert.AreEqual(0.8f, FeelCore.HurtMax, 1e-4f); // Lead call 12-09: 0.55 -> 0.8 Assert.AreEqual(0.6f, FeelCore.HurtClear, 1e-4f);
            foreach (float k in new[] { 0.25f, 0.5f, 1f, 3f })
            {
                Assert.GreaterOrEqual(FeelCore.FrostScale(k), 1f, "the frost frame is never drawn smaller than the screen");
                for (float u = 0f; u <= 0.55f; u += 0.05f) for (float v = 0f; v <= 0.55f; v += 0.05f) Assert.AreEqual(0f, FeelCore.FrostAt(u, v, k), 1e-5f, "middle 55% clear at frost " + k);
            }
            Assert.AreEqual(0f, FeelCore.FrostAt(1f, 1f, 0f), 1e-3f, "no frost: nothing, even in the corner");
            Assert.Greater(FeelCore.FrostAt(1f, 1f, 0.25f), 0.02f, "it starts in the corners"); Assert.AreEqual(1f, FeelCore.FrostAt(1f, 0f, 1f), 1e-3f, "full frost reaches the top at the border");
            for (float u = 0f; u <= 0.6f; u += 0.05f) for (float v = 0f; v <= 0.6f; v += 0.05f) Assert.AreEqual(0f, FeelCore.HurtAt(u, v), 1e-5f, "red edge: middle 60% clear");
            float last = 0f; for (float u = 0.74f; u <= 1f; u += 0.02f) { float a = FeelCore.HurtAt(u, 0f); Assert.Greater(a, last, "red edge keeps rising to the border: no flat band"); last = a; }
            Assert.Less(FeelCore.HurtAt(1f, 0f), 1f); Assert.AreEqual(1f, FeelCore.HurtAt(1f, 1f), 1e-3f, "its peak is the corner");
            // the real textures and tints the screen is drawn with
            foreach (bool frosty in new[] { false, true })
            {
                var t = GrandEngine.Feel.Feel.EdgeTex(frosty); var px = t.GetPixels32(); int n = t.width; float top = 0f;
                foreach (var p in px) top = Mathf.Max(top, p.a / 255f);
                Assert.AreEqual(0, px[n / 2 * n + n / 2].a, "middle pixel"); Assert.AreEqual(0, px[(int)(n * 0.25f) * n + (int)(n * 0.74f)].a, "inside the clear box");
                float tint = frosty ? GrandEngine.Feel.Feel.FrostTint.a : GrandEngine.Feel.Feel.HurtTint(5f).a;
                Assert.LessOrEqual(top * tint, (frosty ? FeelCore.FrostMax : FeelCore.HurtMax) + 1e-4f, "alpha on screen never over the cap");
            }
            var r = GrandEngine.Feel.Feel.FrostRect(1280f, 720f, 1f); Assert.AreEqual(1280f, r.width, 0.01f); Assert.AreEqual(0f, r.x, 0.01f);
            Assert.Less(GrandEngine.Feel.Feel.FrostRect(1280f, 720f, 0.3f).x, 0f, "thin frost: the frame is pushed outward");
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
            Assert.IsNotNull(FeelSound.Ting, "the clips exist before the first sound"); Assert.IsTrue(FeelCore.MuteOld("hit"), "the game's own hit sound is quiet under mine");
            Knobs.Set("feel_hit", 0f); Assert.IsFalse(FeelCore.MuteOld("hit"), "but not when my hit effect is off"); Knobs.Set("feel_hit", 1f);
            Knobs.Set("feel_mute_old", 0f); Assert.IsFalse(FeelCore.MuteOld("hurt")); Knobs.Set("feel_mute_old", 1f);
            Knobs.Set("feel_on", 0f); int n2 = FeelSound.Played; Players.Get(en.id).hp -= 25f; f.Step(0.05f);
            Assert.AreEqual(n2, FeelSound.Played, "feel_on 0: silent"); Assert.AreEqual(0f, f.Red, 1e-4f);
        }

        [Test]
        public void World_SoundCarries60m_AndThePickClimbsOnTheLastThreeSwings()
        {
            Assert.AreEqual(1f, FeelCore.Hear(0f), 1e-4f); Assert.AreEqual(0.5f, FeelCore.Hear(30f), 1e-4f); Assert.AreEqual(0f, FeelCore.Hear(60f), 1e-4f, "gone at 60 m"); Assert.AreEqual(0f, FeelCore.Hear(200f), 1e-4f);
            Assert.AreEqual(1f, FeelCore.OrePitch(10), 1e-4f, "a full rock: no climb"); Assert.AreEqual(1f, FeelCore.OrePitch(3), 1e-4f);
            Assert.Less(FeelCore.OrePitch(2), FeelCore.OrePitch(1)); Assert.Less(FeelCore.OrePitch(1), FeelCore.OrePitch(0)); Assert.AreEqual(1.36f, FeelCore.OrePitch(0), 1e-3f, "the last swing: three steps up");
        }

        // the world layer on the real game: a placed building thumps, a pick-up ticks, and the game's own listeners sit beside mine
        [Test]
        public void World_AnswersAPlace_AndAPickUp_BesideTheGamesOwnListeners()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
            go = new GameObject("feel world test"); var w = go.AddComponent<FeelWorld>(); w.Hook(); en = Engineer.Make(Grid.ToWorld(new Vector2Int(60, -120)));
            w.Step(0.05f);
            w.OnResult(new Cmd { kind = CmdKind.Place, tile = new Vector2Int(61, -120) }, new CmdResult { code = 1 });
            Assert.AreEqual(1, w.Placed, "a placed building: a thump (heard only within 60 m of the camera)");
            w.OnResult(new Cmd { kind = CmdKind.Place, tile = new Vector2Int(61, -120) }, new CmdResult { code = 0 }); Assert.AreEqual(1, w.Placed, "a refused place: nothing");
            int theirs = 0, n0 = FeelSound.Played; System.Action<int, Vector3, OreType> game = (n, at, t) => theirs++; Sack.PickedUp += game; // events now: both listen
            w.Step(0.05f); Sack.RaisePicked(3, en.transform.position, OreType.Coal);
            Assert.AreEqual(1, w.Flown); Assert.AreEqual(1, theirs); Assert.AreEqual(n0 + 1, FeelSound.Played, "a pick-up: a tick");
            HandMine.RaiseStruck(en.id, "plain", 1, new Vector2Int(5000, 5000)); Assert.AreEqual(1.36f, w.LastPitch, 1e-3f, "a swing that empties the rock: the top pitch");
            Knobs.Set("feel_ore", 0f); Sack.RaisePicked(1, en.transform.position, OreType.Coal); Assert.AreEqual(1, w.Flown, "feel_ore 0: off"); Assert.AreEqual(2, theirs);
            Knobs.Set("feel_ore", 1f); Sack.PickedUp -= game; w.Unhook(); Object.DestroyImmediate(go); go = null;
            Sack.RaisePicked(1, Vector3.zero, OreType.Coal); Assert.AreEqual(1, w.Flown, "gone: it took its listeners off");
        }

        // a real building: a hit shakes, a break is a loss (told by Views.Despawn), a pick-up or a load is not; gone ones are forgotten
        [Test]
        public void World_ARealBuilding_HitThenLost_AndALoadedWorldFiresNothing()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
            go = new GameObject("feel world test"); var w = go.AddComponent<FeelWorld>(); w.Hook(); en = Engineer.Make(Grid.ToWorld(new Vector2Int(60, -120))); Engineer.I = en;
            var a = Chest.Make(new Vector2Int(62, -120)); var sm = Smelter.Make(new Vector2Int(66, -120), 0);
            w.Step(0.05f); Assert.AreEqual(0, w.Shakes + w.Lost + w.Bars, "the first look fires nothing");
            a.Damage(a.MaxHp * 0.25f); w.Step(0.05f); Assert.AreEqual(1, w.Shakes, "a hit building shakes");
            sm.outType = OreType.IronBar; sm.outN = 1; w.Step(0.05f); Assert.AreEqual(1, w.Bars, "a bar in the output slot");
            a.Damage(a.MaxHp); Assert.IsFalse(a.Alive); Assert.AreEqual(1, w.Lost, "broken: lost, told at the moment its view goes"); w.Step(0.05f); Assert.AreEqual(1, w.Lost, "once");
            Grid.Remove(sm); w.Step(0.05f); Assert.AreEqual(1, w.Lost, "picked up / removed: not a loss"); Assert.AreEqual(0, w.Watched, "gone buildings are forgotten (nothing grows)");
            // a loaded world: buildings appear already hurt, a smelter with bars already out, the player with less health
            var f = go.AddComponent<Feel.Feel>(); f.Step(0.05f); int played = FeelSound.Played; Ring1Save.Loads++;
            var b2 = Chest.Make(new Vector2Int(62, -116)); b2.hp = b2.MaxHp * 0.3f; var s2 = Smelter.Make(new Vector2Int(66, -116), 0); s2.outType = OreType.IronBar; s2.outN = 5; Players.Get(en.id).hp = 20f;
            w.Step(0.05f); f.Step(0.05f); w.Step(0.05f); f.Step(0.05f);
            Assert.AreEqual(1, w.Shakes); Assert.AreEqual(1, w.Bars); Assert.AreEqual(1, w.Lost); Assert.AreEqual(0f, f.Red, 1e-4f, "no red edge for the health a load set");
            Assert.LessOrEqual(FeelSound.Played, played + 1, "at most the heartbeat (health is under 30%)"); w.Unhook();
        }
    }
}
