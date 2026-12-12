using NUnit.Framework;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Dig2.Tests
{
    // SHOVEL-FIX: a thrown load lands part packed (thrownPacked of it) on a field that knows packed snow; the volume is the
    // same and so is the heap's height; a field without packed snow (the old fine benches) gets it all loose as before.
    public class ShovelHeapTests
    {
        const float Cell = 0.5f;
        static GroundData Flat(int n)
        {
            var g = new GroundData(Vector2.zero, n, n, Cell);
            for (int j = 0; j < n; j++) for (int i = 0; i < n; i++) g.SetGenerated(i, j, 0f, 0f, GroundKind.FrozenSoil);
            return g;
        }
        static void Sum(GroundData g, int n, out float loose, out float packed, out float top)
        {
            loose = packed = top = 0f;
            for (int j = 0; j < n; j++) for (int i = 0; i < n; i++) { loose += g.LooseAt(i, j) * Cell * Cell; packed += g.PackedAt(i, j) * Cell * Cell; top = Mathf.Max(top, g.SurfaceAt(i, j)); }
        }

        [Test] public void ThrownLoadLandsHalfPackedSameVolumeSameHeight()
        {
            float share = new ShovelSettings().thrownPacked; Assert.AreEqual(0.5f, share, 1e-6f, "starts at 0.5");
            var a = Flat(21); var fa = new CoarseField(a); var b = Flat(21); var fb = new CoarseField(b); var c = new Vector2(5f, 5f);
            var pa = Dig2Rules.Throw(fa, c, 0.06f, 0.55f, share); pa.Apply();
            Dig2Rules.Throw(fb, c, 0.06f, 0.55f).Apply();
            Sum(a, 21, out float la, out float ka, out float ta); Sum(b, 21, out float lb, out float kb, out float tb);
            Assert.AreEqual(0.06f, la + ka, 1e-4f, "all of the load lands"); Assert.AreEqual(0.06f * share, ka, 1e-4f, "half of it packed");
            Assert.AreEqual(0.06f, pa.SnowPiled, 1e-4f); Assert.AreEqual(0f, kb, 1e-6f, "no share = all loose, as before");
            Assert.AreEqual(tb, ta, 1e-5f, "the heap stands as high");
        }

        [Test] public void ThrownLoadPressesThePowderUnderIt()
        {
            float keep = new ShapeSettings().levelPackKeep, share = 0.5f;
            var g = Flat(21); for (int j = 0; j < 21; j++) for (int i = 0; i < 21; i++) g.SetSnow(i, j, 0.3f, 0f); // 0.3 m of powder
            var f = new CoarseField(g); var c = new Vector2(5f, 5f);
            var p = Dig2Rules.Throw(f, c, 0.06f, 0.55f, share, keep); float added = 0f;
            foreach (var d in p.Packs) if (d.K == FieldKey.Of(10, 10)) added = d.Loose + 0.3f + d.Packed - 0.3f * keep; // the load at the middle
            p.Apply();
            Assert.Greater(p.SnowPacked, 0f, "powder was pressed"); Assert.AreEqual(p.SnowPacked * keep, p.PackedGained, 1e-5f, "pressed to keep x its depth");
            Assert.AreEqual(added * (1f - share), g.LooseAt(10, 10), 1e-4f, "at the middle only the load's loose half is left to wade");
            Assert.AreEqual(0.3f * keep + added * share, g.PackedAt(10, 10), 1e-4f, "the powder under it is packed");
            Assert.AreEqual(0.3f, g.LooseAt(0, 0), 1e-6f, "powder outside the footprint is untouched");
        }
    }
}
