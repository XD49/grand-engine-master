using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Hold.Tests
{
    // ONE-WEIGHT remainder (home 12-30): the hold's wood density is the row wood in Tables/materials.csv (500, as before). It is read-only,
    // so the 500 once saved in Survival_Hold.unity cannot win over the row. A piece's radius comes out the same to the bit.
    public sealed class HoldDensityRowTests
    {
        [Test]
        public void TheHoldsWoodIsTheTablesWoodAndAPieceIsAsThickAsBefore()
        {
            var go = new GameObject("hold density test"); go.SetActive(false);
            try
            {
                var rig = go.AddComponent<HoldRig>();
                Assert.AreEqual(500f, rig.WoodKgM3, "the row wood in Tables/materials.csv");
                Assert.IsNull(typeof(HoldRig).GetField("WoodKgM3"), "no saved field left for a scene to override the row");
                foreach (var (len, kg) in new[] { (1.6f, 20f), (0.5f, 0.11f), (1.2f, 2.14f), (2.5f, 39.27f) })
                    Assert.AreEqual(HoldPiece.RadiusFor(len, kg, 500f), HoldPiece.RadiusFor(len, kg, rig.WoodKgM3), $"{len} m, {kg} kg");
            }
            finally { Object.DestroyImmediate(go); }
        }
    }
}
