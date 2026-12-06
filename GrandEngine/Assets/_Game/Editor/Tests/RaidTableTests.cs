using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // M1-05 (Systems - M1 on one page v03 §2, raid retune v02): the raid table for raids 1-5, the shipping formula x1.8 after,
    // 2 groups landing 20-40 s apart with the Swarf packs tied to them, no Knockers in M1 raids, no mercy, no bounty.
    public class RaidTableTests
    {
        [SetUp] public void Up() { FreshStatics.Begin(); Fight.Raids = 0; Fight.T = 700f; }
        [TearDown] public void Down()
        {
            foreach (var fx in Object.FindObjectsByType<RaidFx>()) Object.DestroyImmediate(fx.gameObject); // the raid tell's dust
            Fight.Raids = 0; FreshStatics.End();
        }
        static void Start(int points) { UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true; Fight.StartRaid(points, 0); } // edit mode: the dust's Destroy logs an error

        static readonly int[,] Spec = { { 24, 2, 16 }, { 28, 2, 24 }, { 26, 2, 40 }, { 28, 4, 32 }, { 28, 6, 40 } };

        [Test]
        public void TheTable_MatchesTheSpec_ForRaidsOneToFive_AndEndsThere()
        {
            for (int r = 1; r <= 5; r++)
            {
                Assert.IsTrue(Fight.TableRow(r, out int s, out int k, out int w), "raid " + r);
                Assert.AreEqual(Spec[r - 1, 0], s, $"raid {r} Siphons"); Assert.AreEqual(Spec[r - 1, 1], k, $"raid {r} Kindlers"); Assert.AreEqual(Spec[r - 1, 2], w, $"raid {r} Swarf");
            }
            Assert.IsFalse(Fight.TableRow(6, out _, out _, out _), "raid 6: the shipping formula");
        }

        [Test]
        public void RaidOne_IsTheTableRoster_InTwoGroups_20To40sApart_SwarfWithTheGroups_AboutEightPercentGrown()
        {
            Start(5); // the Director's points are ignored for a table raid
            Assert.AreEqual(24, Fight.RaidSize); Assert.AreEqual(2, Fight.RaidHunters); Assert.AreEqual(16, Fight.RaidSwarm);
            Assert.AreEqual(2, Fight.WaveCount, "2 groups");
            Assert.AreEqual(24, Fight.WaveSiphons(0) + Fight.WaveSiphons(1));
            Assert.That(Fight.Gap(1), Is.InRange(20f, 40f), "the second group lands 20-40 s after the first");
            Assert.AreEqual(2, Fight.SwarmPacksLeft, "one Swarf pack per group");
            Assert.AreEqual(Fight.TellUntil, Fight.SwarmPackAt(0), 1e-3f, "with the first group");
            Assert.AreEqual(Fight.TellUntil + Fight.Gap(1), Fight.SwarmPackAt(1), 1e-3f, "with the second group");
            Assert.AreEqual(16, Fight.SwarmPackN(0) + Fight.SwarmPackN(1));
            float grown = Fight.Evo * Knobs.Get("evo_grown_share_max", 0.7f);
            Assert.AreEqual(Fight.EvoOf(32), Fight.Evo, 1e-4f, "32 points (24 + 2x2 + 16x0.25)");
            Assert.That(grown, Is.InRange(0.06f, 0.10f), "~8% grown");
        }

        [Test]
        public void RaidsTwoToFive_FollowTheTable_KindlerPacksInFourAndFive()
        {
            Fight.Raids = 1; // raid 2 next
            for (int r = 2; r <= 5; r++)
            {
                Start(5);
                Assert.AreEqual(r, Fight.Raids);
                Assert.AreEqual(Spec[r - 1, 0], Fight.RaidSize, $"raid {r} Siphons"); Assert.AreEqual(Spec[r - 1, 1], Fight.RaidHunters, $"raid {r} Kindlers"); Assert.AreEqual(Spec[r - 1, 2], Fight.RaidSwarm, $"raid {r} Swarf");
                Assert.AreEqual(2, Fight.WaveCount, $"raid {r}: 2 groups");
                Assert.AreEqual(Spec[r - 1, 1], Fight.WaveKindlers(0) + Fight.WaveKindlers(1), $"raid {r}: every Kindler lands");
            }
        }

        [Test]
        public void RaidSix_UsesTheShippingFormula_TimesOnePointEight()
        {
            Fight.Raids = 5;
            Start(40);
            Assert.AreEqual(Fight.EvoOf(72), Fight.Evo, 1e-4f, "40 points x 1.8 = 72");
        }

        [Test]
        public void NoKnockersInM1Raids_EvenAfterANestIsSeen()
        {
            Nest.FirstSeenAt = 0f; Fight.T = 3600f;
            try { Assert.AreEqual(0, Director.KnockersNow()); }
            finally { Nest.FirstSeenAt = -1f; }
        }

        [Test]
        public void NoMercy_NoBounty_Knobs()
        {
            Assert.AreEqual(10f, Knobs.Get("first_raid_min", -1f), "raid 1 not before 10 min");
            Assert.GreaterOrEqual(Knobs.Get("wave_hold_strain", -1f), 999f, "no held waves");
            Assert.AreEqual(0f, Knobs.Get("wave_shrink", -1f), "no shrink");
            Assert.AreEqual(1f, Knobs.Get("first_raid_hunter_dmg_mult", -1f), "no soft first raid");
            Assert.AreEqual(0f, Knobs.Get("spiral_rest_s", -1f), "no free rest");
            Assert.AreEqual(0f, Knobs.Get("raid_bounty_min", -1f) + Knobs.Get("raid_bounty_max", -1f) + Knobs.Get("raid_bounty_x3", -1f), "no raid bounty");
            Assert.AreEqual(4f, Knobs.Get("fight_siphon_hp", -1f), "a Siphon takes 4 hits");
        }
    }
}
