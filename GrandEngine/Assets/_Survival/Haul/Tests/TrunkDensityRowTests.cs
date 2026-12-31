using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Haul.Tests
{
    // ONE-WEIGHT remainder (home 12-30): the trunk's dry density moved from TrunkSettings into Tables/materials.csv, its own row
    // wood_dry_trunk 360 (not wood's 500). Every reader weighs a trunk the same to the bit.
    public class TrunkDensityRowTests
    {
        [Test]
        public void TheTrunksDryDensityIsItsOwnRowAndATrunkWeighsAsBefore()
        {
            var s = new TrunkSettings();
            Assert.AreEqual(360f, s.dryKgM3, "the row wood_dry_trunk in Tables/materials.csv");
            foreach (var (len, r, wet) in new[] { (7f, 0.2f, 0.12f), (0.33f, 0.2f, 0.3f), (2.1f, 0.14f, 0f), (1f, 0.012f, 0.5f) })
            {
                float old = Mathf.PI * r * r * len * 360f * (1f + Mathf.Max(0f, wet));
                Assert.AreEqual(old, Trunk.Mass(len, r, s.dryKgM3, wet), $"a trunk {len} m, r {r}, wet {wet}"); // TrunkRig, FireRig and FireRigTrunksAndOil all weigh by this
            }
        }
    }
}
