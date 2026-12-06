using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // M1-05 push 3 (dir-siphon-pack-v01, Systems - Siphon pack v01): anger on a Master hit, friends join (cap), down + help + drag,
    // nobody comes, fear and the rout. No Engineer here: anger is checked the moment it starts (with no Master it ends next tick).
    public class SiphonPackTests
    {
        [SetUp] public void Up()
        {
            FreshStatics.Begin(); Grid.Clear(); Raider.All.Clear(); Gleaner.All.Clear(); Raider.PackReset();
            Fight.Escaped = Fight.LeftEmpty = 0;
            if (EngineCore.I) { Object.DestroyImmediate(EngineCore.I.gameObject); EngineCore.I = null; }
            foreach (var s in Object.FindObjectsByType<Spill>()) Object.DestroyImmediate(s.gameObject);
        }
        [TearDown] public void Down()
        {
            foreach (var g in Object.FindObjectsByType<Gleaner>()) Object.DestroyImmediate(g.gameObject);
            foreach (var s in Object.FindObjectsByType<Spill>()) Object.DestroyImmediate(s.gameObject);
            Raider.All.Clear(); Gleaner.All.Clear(); Grid.Clear(); Raider.PackReset(); Fight.Escaped = Fight.LeftEmpty = 0; Knobs.Reload(); FreshStatics.End();
        }

        static Raider S(float x, float z, int loot = 0)
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true; // kills and escapes Destroy in edit mode
            var r = Gleaner.Make(new Vector3(x, 0f, z), 0, false, false).r;
            r.raider = true;
            for (int i = 0; i < loot; i++) r.loot.Add(OreType.Iron);
            return r;
        }
        static void Run(float s) { for (float t = 0f; t < s; t += 0.05f) Raider.StepAll(0.05f); }

        [Test]
        public void MasterHit_AngersIt_AndUpToFourNearestFriendsWithin12m()
        {
            var hit = S(0, 0); var f = new Raider[6];
            for (int i = 0; i < 6; i++) f[i] = S(2f + i * 1.5f, 0); // 2 .. 9.5 m
            var far = S(40f, 0);
            Knobs.Set("pack_join_max", 4); Knobs.Set("pack_call_once", 1);
            hit.Hit(1f, Vector3.forward);
            Assert.IsTrue(hit.PackAngry);
            for (int i = 0; i < 4; i++) Assert.IsTrue(f[i].PackAngry, $"friend {i} (nearest four) joins");
            Assert.IsTrue(f[4].PackAngry && f[5].PackAngry, "each joiner calls once too: the two beyond the first four come by the chain");
            Assert.IsFalse(far.PackAngry, "40 m is out of every call");
            Assert.AreEqual(7, Raider.AngryCount());
            hit.Hit(1f, Vector3.forward);
            Assert.AreEqual(7, Raider.AngryCount(), "a Siphon calls only once");
        }

        [Test]
        public void AngryCap_EightAtMost_AcrossTheRaid()
        {
            var all = new Raider[14];
            for (int i = 0; i < 14; i++) all[i] = S(Mathf.Cos(i) * 3f, Mathf.Sin(i) * 3f);
            all[0].Hit(1f, Vector3.forward); all[7].Hit(1f, Vector3.forward); all[13].Hit(1f, Vector3.forward);
            Assert.AreEqual(8, Raider.AngryCount(), "pack_angry_cap 8");
        }

        [Test]
        public void TurretHit_DoesNotAnger()
        {
            var a = S(0, 0); var b = S(2, 0);
            a.Hit(1f, Vector3.forward, false);
            Assert.IsFalse(a.PackAngry || b.PackAngry);
        }

        [Test]
        public void Kneeling_TheKneelFinishesFirst()
        {
            var a = S(0, 0); a.kneelT = 5f;
            a.Hit(1f, Vector3.forward);
            Assert.IsFalse(a.PackAngry, "a hit doesn't break the kneel");
            Assert.IsTrue(a.angerPending, "anger waits for the kneel to end");
            Assert.IsTrue(a.Kneeling);
        }

        [Test]
        public void Downed_AtOneHp_SackSpills_NextHitKills()
        {
            var a = S(0, 0, 5);
            a.Hit(1f, Vector3.forward); a.Hit(1f, Vector3.forward);
            Assert.IsFalse(a.downed);
            a.Hit(1f, Vector3.forward);
            Assert.IsTrue(a.downed, "4 -> 1 hp: down");
            Assert.AreEqual(0, a.loot.Count, "its sack spills");
            Assert.AreEqual(1, Object.FindObjectsByType<Spill>().Length);
            a.Hit(1f, Vector3.forward);
            Assert.IsTrue(a.dead, "the next hit kills");
        }

        [Test]
        public void Downed_NearestCalmFriendDropsItsSack_AndDragsItHome_BothLeaveEmpty()
        {
            var a = S(0, 0); var h = S(5, 0, 4); var far = S(30, 0, 4);
            a.hp = 1.5f; a.Hit(1f, Vector3.forward, false); // a turret downs it: no anger in the way
            Assert.IsTrue(a.downed);
            Assert.AreSame(a, h.helping, "the nearest friend within 10 m helps");
            Assert.AreEqual(0, h.loot.Count, "the helper drops its sack");
            Assert.IsNull(far.helping);
            bool sawDrag = false; float dragAt = -1f;
            for (float t = 0f; t < 8f && !h.dead; t += 0.05f) { Raider.StepAll(0.05f); if (h.dragging && !sawDrag) { sawDrag = true; dragAt = t; } }
            Assert.IsTrue(sawDrag, "it reached the downed friend");
            TestContext.WriteLine($"drag from {dragAt:0.00} s, helper hp {h.hp}, a dead {a.dead}, h dead {h.dead}");
            Assert.IsTrue(a.dead && h.dead, "both got home");
            Assert.AreEqual(2, Fight.LeftEmpty, "a dragged Siphon and its helper leave empty");
            Assert.AreEqual(0, Fight.Escaped);
            Assert.AreEqual(1, Raider.PackDragged);
        }

        [Test]
        public void Downed_NobodyComes_GetsUpAfter6s_AndRuns()
        {
            var a = S(0, 0);
            a.hp = 1.5f; a.Hit(1f, Vector3.forward, false);
            Run(5.5f);
            Assert.IsTrue(a.downed);
            Run(1f);
            Assert.IsFalse(a.downed);
            Assert.IsTrue(a.fleeing && a.scared, "up with 1 hp and home");
            Assert.AreEqual(1f, a.hp, 1e-4f);
        }

        [Test]
        public void Fear_SixDeathsSeenIn10s_ItRuns_AndDropsItsSack()
        {
            Raider.PackRaidStart(40, false); // a big raid: no rout here
            var watcher = S(0, 0, 3);
            for (int i = 0; i < 5; i++) S(10f + i, 0).Hit(99f, Vector3.forward, false);
            Assert.IsFalse(watcher.fleeing, "five is not enough");
            S(10f, 5f).Hit(99f, Vector3.forward, false);
            Assert.IsTrue(watcher.fleeing && watcher.scared, "six within 25 m and 10 s");
            Assert.AreEqual(0, watcher.loot.Count, "a frightened Siphon drops its sack");
        }

        [Test]
        public void Fear_DeathsFarAway_AreNotSeen()
        {
            Raider.PackRaidStart(40, false);
            var watcher = S(0, 0);
            for (int i = 0; i < 6; i++) S(40f + i, 0).Hit(99f, Vector3.forward, false);
            Assert.IsFalse(watcher.fleeing);
        }

        [Test]
        public void Rout_HalfTheRaidDead_EverySiphonRuns()
        {
            Raider.PackRaidStart(8, false);
            var rest = new Raider[4];
            for (int i = 0; i < 4; i++) rest[i] = S(60f + i * 20f, 0, 2); // far apart: no fear
            for (int i = 0; i < 3; i++) S(-40f - i * 30f, 0).Hit(99f, Vector3.forward, false);
            Assert.IsFalse(rest[0].fleeing, "3 of 8 dead");
            S(-200f, 0).Hit(99f, Vector3.forward, false);
            Assert.IsTrue(Raider.Routed);
            foreach (var r in rest) { Assert.IsTrue(r.fleeing, "rout"); Assert.AreEqual(0, r.loot.Count, "sacks dropped"); }
        }
    }
}
