using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Core.Tests
{
    // SNOW-BOWL: SnowPrints.PressBowl, the soft round hollow of a small fire
    public class SnowBowlTests
    {
        const float Snow = 0.6f;
        static GroundData Flat()
        {
            var d = new GroundData(Vector2.zero, 21, 21, 0.5f);
            for (int j = 0; j < 21; j++) for (int i = 0; i < 21; i++) d.SetGenerated(i, j, 0f, Snow, GroundKind.FrozenSoil);
            return d;
        }
        static void With(System.Action<GroundData, SnowPrints> run)
        {
            var d = Flat(); var go = new GameObject("prints");
            try { var pr = go.AddComponent<SnowPrints>(); pr.Bind(d, null, null, null, 5, 1.5f); run(d, pr); } finally { Object.DestroyImmediate(go); }
        }
        static readonly Vector3 At = new Vector3(5f, 0f, 5f);

        [Test] public void ItIsRoundSoftAndLeavesTheGridAlone() => With((d, pr) =>
        {
            var was = new float[21 * 21]; for (int k = 0; k < was.Length; k++) was[k] = d.SnowAt(k % 21, k / 21) + 10f * d.PackedAt(k % 21, k / 21);
            Assert.Greater(pr.PressBowl(At, 0.2f, 0.1f, 0.3f), 0);
            Assert.AreEqual(Snow - 0.1f, pr.TopHeight(5f, 5f), 1e-4f, "the floor");
            float last = 0f; for (int k = 0; k <= 7; k++)
            {
                float e = pr.TopHeight(5f + k * 0.1f, 5f); Assert.GreaterOrEqual(e, last - 1e-5f, "it only rises outwards"); if (k > 0) Assert.Less(e - last, 0.06f, "no wall"); last = e;
                Assert.AreEqual(e, pr.TopHeight(5f - k * 0.1f, 5f), 1e-4f, "round: west"); Assert.AreEqual(e, pr.TopHeight(5f, 5f + k * 0.1f), 1e-4f, "round: north"); Assert.AreEqual(e, pr.TopHeight(5f, 5f - k * 0.1f), 1e-4f, "round: south");
            }
            Assert.AreEqual(Snow, last, 1e-4f, "past the edge: the untouched top");
            Assert.AreEqual(pr.TopHeight(5.4f, 5f), pr.TopHeight(5.24f, 5.32f), 0.02f, "round: slantwise");
            for (int k = 0; k < was.Length; k++) Assert.AreEqual(was[k], d.SnowAt(k % 21, k / 21) + 10f * d.PackedAt(k % 21, k / 21), 0f, "the grid's snow is untouched");
            Assert.AreEqual(0f, pr.PressDepth(5f, 5f), 0f, "not trail for the walk"); pr.Flush(); Assert.Greater(pr.Tiles, 0, "it is drawn");
        });

        [Test] public void ItDeepensAndNeverFillsItself() => With((d, pr) =>
        {
            float depth = 0f; while (depth < 0.2f) { depth += 0.0005f; pr.PressBowl(At, 0.2f, depth, 0.3f); }
            Assert.AreEqual(Snow - 0.2f, pr.TopHeight(5f, 5f), 0.0026f, "half a millimetre at a time adds up");
            Assert.AreEqual(0, pr.PressBowl(At, 0.2f, 0.1f, 0.3f), "a shallower call changes nothing"); Assert.AreEqual(Snow - 0.2f, pr.TopHeight(5f, 5f), 0.0026f);
            pr.PressBowl(At, 0.2f, 5f, 0.3f); Assert.AreEqual(d.FirmHeight(5f, 5f), pr.TopHeight(5f, 5f), 1e-3f, "never below the firm ground");
        });

        [Test] public void SnowfallLiftsItAndAFixedFloorCanBeHeld() => With((d, pr) =>
        {
            pr.PressBowl(At, 0.2f, 0.1f, 0.3f); float floor = Snow - 0.1f;
            for (int j = 0; j < 21; j++) for (int i = 0; i < 21; i++) d.AddSnow(i, j, 0.05f);
            Assert.AreEqual(floor + 0.05f, pr.TopHeight(5f, 5f), 1e-3f, "fresh snow: as deep as before, the floor 5 cm up");
            pr.PressBowl(At, 0.2f, pr.UntouchedTop(5f, 5f) - floor, 0.3f); Assert.AreEqual(floor, pr.TopHeight(5f, 5f), 1e-3f, "pressed to its floor again");
        });

        [Test] public void AFootprintInItStaysTrail() => With((d, pr) =>
        {
            pr.PressDisc(5f, 5f, 0.12f, Snow - 0.05f); Assert.Greater(pr.PressDepth(5f, 5f), 0.04f);
            pr.PressBowl(At, 0.2f, 0.15f, 0.3f); Assert.AreEqual(0.15f, pr.PressDepth(5f, 5f), 1e-3f, "still trail, now as deep as the bowl");
        });
    }
}
